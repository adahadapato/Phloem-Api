using MediatR;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Commands;

/// <summary>Admin → Couriers: approve a courier's vehicle, or reject it with a reason the courier sees.</summary>
/// <param name="Id">The vehicle details.</param>
/// <param name="Approve">True = approve.</param>
/// <param name="Note">Why (required to reject); an optional note when approving.</param>
public sealed record DecideCourierVehicleCommand(Guid Id, bool Approve, string? Note) : IRequest<Result>;

/// <summary>Handles <see cref="DecideCourierVehicleCommand"/>.</summary>
public sealed class DecideCourierVehicleCommandHandler(
    ICurrentUser currentUser,
    ICourierVehicleRepository vehicles,
    IUserProfileRepository profiles,
    IAiCallLogRepository aiCalls,
    IStaffAuditRepository audit,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<DecideCourierVehicleCommand, Result>
{
    /// <summary>
    /// Records the decision, writes it against the AI's answer (so Phloem learns where the AI was right or wrong) and
    /// in the audit log, in one save.
    /// </summary>
    /// <returns>Success; or <see cref="CourierErrors.VehicleNotFound"/> (also outside the person's countries),
    /// <see cref="CourierErrors.VehicleNoLongerWaiting"/>, <see cref="CourierErrors.ReasonRequired"/>.</returns>
    public async Task<Result> Handle(DecideCourierVehicleCommand command, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");

        var vehicle = await vehicles.GetByIdAsync(command.Id, ct);
        if (vehicle is null || !currentUser.CoversCountry(vehicle.Country)) return CourierErrors.VehicleNotFound;

        var now = time.GetUtcNow().UtcDateTime;
        var decided = command.Approve
            ? vehicle.Approve(staffId, now, command.Note)
            : vehicle.Reject(staffId, now, command.Note ?? string.Empty);
        if (decided.IsFailure) return decided;

        if (vehicle.AiCallId is { } callId && await aiCalls.GetByIdAsync(callId, ct) is { } call)
        {
            var agreed = vehicle.AiFinding == VehicleAiFinding.LooksRight;
            call.RecordDecision(
                command.Approve
                    ? $"Approved by staff ({(agreed ? "AI said it looked right" : "AI had doubts")})"
                    : $"Rejected by staff: {command.Note}",
                staffId, now);
        }

        var names = await profiles.GetFullNamesAsync([vehicle.UserId], ct);
        var target = $"Vehicle of {names.GetValueOrDefault(vehicle.UserId, "Unknown user")}: " +
                     $"{vehicle.Mobility.DisplayName()}{(vehicle.RegistrationNumber is { } plate ? $" {plate}" : "")}";
        audit.Add(StaffAuditEntry.Create(staffId,
                                         command.Approve ? StaffAction.CourierVehicleApproved : StaffAction.CourierVehicleRejected,
                                         target, vehicle.Country, command.Note));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
