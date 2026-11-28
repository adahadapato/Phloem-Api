using MediatR;
using Microsoft.Extensions.Logging;
using Phloem.Application.Features.Couriers.Common;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Constants;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Commands;

/// <summary>Handles <see cref="UploadMyCourierDocumentCommand"/>.</summary>
public sealed class UploadMyCourierDocumentCommandHandler(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    CourierDocumentFiles files,
    VehiclePhotos photos,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<UploadMyCourierDocumentCommand, Result<MyCourierRegistrationDto>>
{
    /// <summary>
    /// Saves the file (private), records it on the registration (started now if needed), saves, then deletes the
    /// replaced file. If the registration refuses it (wrong number, already approved), the new file is deleted.
    /// </summary>
    /// <returns>The updated "Become a courier" view; or a <see cref="CourierErrors"/> / <c>ImageErrors</c> error.</returns>
    /// <exception cref="InvalidOperationException">Called without a signed-in user (endpoint misconfigured).</exception>
    public async Task<Result<MyCourierRegistrationDto>> Handle(UploadMyCourierDocumentCommand command,
                                                               CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (profile is null) return UserProfileErrors.NotFound;

        var registration = await registrations.GetByUserIdAsync(userId, ct);
        if (registration?.Status == CourierRegistrationStatus.Approved) return CourierErrors.AlreadyApproved;

        var saved = await files.SaveAsync(command.File, command.FileName, userId, command.Type, ct);
        if (saved.IsFailure) return saved.Error;

        if (registration is null)
        {
            registration = CourierRegistration.Start(userId, profile.Country);
            registrations.Add(registration);
        }

        var added = registration.AddDocument(command.Type, saved.Value, command.Number, profile.Country,
                                             time.GetUtcNow().UtcDateTime);
        if (added.IsFailure)
        {
            await files.DeleteAsync(saved.Value, ct);
            return added.Error;
        }

        await unitOfWork.SaveChangesAsync(ct);
        if (added.Value is { } replaced) await files.DeleteAsync(replaced, ct);

        var vehicle = await vehicles.GetCurrentAsync(userId, ct);
        return await RegistrationMapping.ToMyDtoAsync(registration, profile.Country, vehicle, files, photos, ct);
    }
}

/// <summary>Handles <see cref="SubmitMyCourierRegistrationCommand"/>.</summary>
public sealed class SubmitMyCourierRegistrationCommandHandler(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    CourierDocumentFiles files,
    VehiclePhotos photos,
    CourierEmails emails,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<SubmitMyCourierRegistrationCommand, Result<MyCourierRegistrationDto>>
{
    /// <summary>Checks the vehicle details are there (and not rejected), then lets the registration check age and
    /// documents; saves and tells the team.</summary>
    /// <returns>The updated view; or a <see cref="CourierErrors"/> error saying what's missing.</returns>
    public async Task<Result<MyCourierRegistrationDto>> Handle(SubmitMyCourierRegistrationCommand command,
                                                               CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (profile is null) return UserProfileErrors.NotFound;

        var vehicle = await vehicles.GetCurrentAsync(userId, ct);
        if (vehicle is null) return CourierErrors.VehicleRequired;
        if (vehicle.Status == VehicleCheckStatus.Rejected) return CourierErrors.VehicleRejected;

        var registration = await registrations.GetByUserIdAsync(userId, ct);
        if (registration is null)
        {
            registration = CourierRegistration.Start(userId, profile.Country);
            registrations.Add(registration);
        }

        var now = time.GetUtcNow().UtcDateTime;
        var sent = registration.Submit(vehicle.Mobility, profile.AgeOn(DateOnly.FromDateTime(now)), profile.Country, now);
        if (sent.IsFailure) return sent.Error;

        await unitOfWork.SaveChangesAsync(ct);
        await emails.SubmittedAsync(profile.GetFullName(), profile.Country, ct);

        return await RegistrationMapping.ToMyDtoAsync(registration, profile.Country, vehicle, files, photos, ct);
    }
}

/// <summary>Handles <see cref="DecideCourierRegistrationCommand"/>.</summary>
public sealed class DecideCourierRegistrationCommandHandler(
    ICurrentUser currentUser,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    IUserProfileRepository profiles,
    IUserRoleService roles,
    IAiCallLogRepository aiCalls,
    IStaffAuditRepository audit,
    CourierEmails emails,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    ILogger<DecideCourierRegistrationCommandHandler> logger)
    : IRequestHandler<DecideCourierRegistrationCommand, Result>
{
    /// <summary>
    /// Approve: the registration, its documents and the waiting vehicle are approved and the Courier role is given,
    /// in ONE transaction (if the role can't be given, nothing is saved). Reject: marked documents (and the vehicle,
    /// if asked) must be given again. Both are audited, written against the vehicle's AI call, and emailed.
    /// </summary>
    /// <returns>Success; or <see cref="CourierErrors.RegistrationNotFound"/> (also outside the person's countries),
    /// <see cref="CourierErrors.RegistrationNoLongerWaiting"/>, <see cref="CourierErrors.VehicleRequired"/>,
    /// <see cref="CourierErrors.VehicleRejected"/>, <see cref="CourierErrors.ReasonRequired"/>, or the role's error.</returns>
    public async Task<Result> Handle(DecideCourierRegistrationCommand command, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");

        var registration = await registrations.GetByIdAsync(command.Id, ct);
        if (registration is null || !currentUser.CoversCountry(registration.Country))
            return CourierErrors.RegistrationNotFound;
        if (registration.Status != CourierRegistrationStatus.WaitingForStaff)
            return CourierErrors.RegistrationNoLongerWaiting;

        var vehicle = await vehicles.GetCurrentAsync(registration.UserId, ct);
        var now = time.GetUtcNow().UtcDateTime;
        var names = await profiles.GetFullNamesAsync([registration.UserId], ct);
        var name = names.GetValueOrDefault(registration.UserId, "Unknown user");

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        if (command.Approve)
        {
            if (vehicle is null) return CourierErrors.VehicleRequired;
            if (vehicle.Status == VehicleCheckStatus.Rejected) return CourierErrors.VehicleRejected;

            var approved = registration.Approve(staffId, now, command.Note);
            if (approved.IsFailure) return approved;
            if (vehicle.Status == VehicleCheckStatus.WaitingForStaff)
            {
                vehicle.Approve(staffId, now);
                await RecordOnAiCallAsync(vehicle, "Approved by staff (with the courier registration)", staffId, now, ct);
            }
        }
        else
        {
            var reason = command.Note?.Trim() ?? string.Empty;
            var rejected = registration.Reject(staffId, now, reason, command.RedoDocuments ?? []);
            if (rejected.IsFailure) return rejected;
            if (command.RedoVehicle && vehicle?.Status == VehicleCheckStatus.WaitingForStaff)
            {
                vehicle.Reject(staffId, now, reason);
                await RecordOnAiCallAsync(vehicle, $"Rejected by staff: {reason}", staffId, now, ct);
            }
        }

        audit.Add(StaffAuditEntry.Create(staffId,
                                         command.Approve ? StaffAction.CourierApproved : StaffAction.CourierRejected,
                                         $"Courier {name}", registration.Country, command.Note));
        await unitOfWork.SaveChangesAsync(ct);

        if (command.Approve)
        {
            var role = await roles.AddToRoleAsync(registration.UserId, Roles.Courier, ct);
            if (role.IsFailure)
            {
                logger.LogError("Couldn't give {UserId} the Courier role: {Error}", registration.UserId, role.Error.Message);
                return role;   // no commit = nothing saved
            }
        }

        await transaction.CommitAsync(ct);
        await emails.DecidedAsync(registration.UserId, command.Approve, command.Note, ct);
        return Result.Success();
    }

    private async Task RecordOnAiCallAsync(CourierVehicle vehicle, string decision, Guid staffId, DateTime now,
                                           CancellationToken ct)
    {
        if (vehicle.AiCallId is { } callId && await aiCalls.GetByIdAsync(callId, ct) is { } call)
            call.RecordDecision(decision, staffId, now);
    }
}
