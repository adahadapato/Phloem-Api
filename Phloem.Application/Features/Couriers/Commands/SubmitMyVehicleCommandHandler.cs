using MediatR;
using Phloem.Application.Features.Couriers.Common;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Commands;

/// <summary>Handles <see cref="SubmitMyVehicleCommand"/>.</summary>
public sealed class SubmitMyVehicleCommandHandler(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    ICourierVehicleRepository vehicles,
    VehiclePhotos photos,
    VehicleChecker checker,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<SubmitMyVehicleCommand, Result<MyVehicleDto>>
{
    /// <summary>
    /// Saves the photos (private), records the details, flags a photo or plate someone else already uses, asks the AI
    /// what the photos show, replaces the previous details and saves once. If anything is refused, the photos are
    /// removed again.
    /// </summary>
    /// <returns>The details as the courier sees them (with hints for anything they can fix); or
    /// <see cref="UserProfileErrors.NotFound"/>, a <see cref="CourierErrors"/> or <c>ImageErrors</c> error.</returns>
    /// <exception cref="InvalidOperationException">Called without a signed-in user (endpoint misconfigured).</exception>
    public async Task<Result<MyVehicleDto>> Handle(SubmitMyVehicleCommand command, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (profile is null) return UserProfileErrors.NotFound;

        // 1. Photos (vehicles only), checked before anything changes
        VehiclePhotos.Saved? front = null, side = null;
        if (command.Mobility.NeedsPhotos())
        {
            if (command.FrontPhotoSizeBytes <= 0 || command.SidePhotoSizeBytes <= 0) return CourierErrors.PhotosRequired;

            var savedFront = await photos.SaveAsync(command.FrontPhoto, userId, "front", ct);
            if (savedFront.IsFailure) return savedFront.Error;
            front = savedFront.Value;

            var savedSide = await photos.SaveAsync(command.SidePhoto, userId, "side", ct);
            if (savedSide.IsFailure)
            {
                await photos.DeleteAsync([front.File], ct);
                return savedSide.Error;
            }
            side = savedSide.Value;
        }

        // 2. The details (the Domain checks the number and the photos are there)
        var now = time.GetUtcNow().UtcDateTime;
        var submitted = CourierVehicle.Submit(userId, profile.Country, command.Mobility, command.RegistrationNumber,
                                              command.Make, command.Colour, front?.File, side?.File, now);
        if (submitted.IsFailure)
        {
            await photos.DeleteAsync([front?.File, side?.File], ct);
            return submitted.Error;
        }
        var vehicle = submitted.Value;

        // 3. Someone else's photo or plate? (staff see who; the courier isn't told)
        var hashes = new[] { front?.File.Hash, side?.File.Hash }.OfType<string>().ToList();
        var photoUser = hashes.Count == 0 ? null : await vehicles.FindOtherUserWithPhotoAsync(hashes, userId, ct);
        var plateUser = vehicle.RegistrationNumber is { } plate
            ? await vehicles.FindOtherUserWithRegistrationAsync(plate, userId, ct)
            : null;
        vehicle.RecordDuplicates(photoUser, plateUser);

        // 4. What the photos show (never fails the request: no answer = staff check by eye)
        if (front is not null && side is not null)
            await checker.CheckAsync(vehicle, [front.ForAi, side.ForAi], profile.GetFullName(), ct);

        // 5. Replace the previous details (kept on record) and save once
        if (await vehicles.GetCurrentAsync(userId, ct) is { } previous) previous.Replace();
        vehicles.Add(vehicle);
        await unitOfWork.SaveChangesAsync(ct);

        return await VehicleMapping.ToMyDtoAsync(vehicle, photos, ct);
    }
}
