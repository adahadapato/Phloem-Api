using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>Turns vehicle details into what the app and website show.</summary>
public static class VehicleMapping
{
    /// <summary>The courier's own view (with short-lived photo links).</summary>
    public static async Task<MyVehicleDto> ToMyDtoAsync(CourierVehicle v, VehiclePhotos photos, CancellationToken ct) =>
        new(v.Id, v.Mobility, v.Mobility.DisplayName(), v.RegistrationNumber, v.Make, v.Colour,
            await photos.LinkAsync(v.FrontPhoto, ct), await photos.LinkAsync(v.SidePhoto, ct),
            v.Status, VehicleWording.MessageForCourier(v), VehicleWording.HintsForCourier(v), v.StaffNote,
            v.SubmittedAtUtc);

    /// <summary>A row on Admin → Couriers.</summary>
    public static CourierVehicleSummaryDto ToSummary(CourierVehicle v, string? courierName) =>
        new(v.Id, v.UserId, courierName ?? "Unknown user", v.Country, v.Mobility, v.Mobility.DisplayName(),
            v.RegistrationNumber, v.Status, v.AiFinding, VehicleWording.FindingText(v.AiFinding), v.SubmittedAtUtc);
}
