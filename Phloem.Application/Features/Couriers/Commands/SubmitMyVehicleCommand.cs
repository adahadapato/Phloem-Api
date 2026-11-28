using MediatR;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Commands;

/// <summary>
/// A courier (or someone registering as one) sends their vehicle details: how they get around, the registration
/// number and two live-camera photos. The photos are checked by the AI at once and the details wait for staff.
/// Sending again replaces the previous details (they stay on record).
/// </summary>
/// <param name="Mobility">How they get around.</param>
/// <param name="RegistrationNumber">As on the number plate (motorbike, keke, car, van).</param>
/// <param name="Make">Make / model (optional).</param>
/// <param name="Colour">Colour (optional).</param>
/// <param name="FrontPhoto">Front, with the number plate (not needed on foot).</param>
/// <param name="FrontPhotoSizeBytes">Its size, checked before reading it.</param>
/// <param name="SidePhoto">Side (not needed on foot).</param>
/// <param name="SidePhotoSizeBytes">Its size.</param>
public sealed record SubmitMyVehicleCommand(
    MobilityType Mobility,
    string? RegistrationNumber,
    string? Make,
    string? Colour,
    Stream FrontPhoto,
    long FrontPhotoSizeBytes,
    Stream SidePhoto,
    long SidePhotoSizeBytes) : IRequest<Result<MyVehicleDto>>;
