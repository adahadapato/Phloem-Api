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

    /// <summary>One vehicle for staff, with photos and everything the check found.</summary>
    /// <param name="v">The vehicle details.</param>
    /// <param name="names">Names of the courier, anyone sharing the photo / plate, and who decided (Id → name).</param>
    /// <param name="photos">For the short-lived photo links.</param>
    /// <param name="ct">Cancels the calls.</param>
    public static async Task<CourierVehicleDetailsDto> ToDetailsAsync(CourierVehicle v,
                                                                     IReadOnlyDictionary<Guid, string> names,
                                                                     VehiclePhotos photos, CancellationToken ct)
    {
        string? Name(Guid? id) => id is { } x ? names.GetValueOrDefault(x, "Unknown user") : null;
        PersonRefDto? Person(Guid? id) => id is { } x ? new PersonRefDto(x, Name(x)!) : null;

        return new CourierVehicleDetailsDto(
            ToSummary(v, Name(v.UserId)), v.Make, v.Colour,
            await photos.LinkAsync(v.FrontPhoto, ct), await photos.LinkAsync(v.SidePhoto, ct),
            v.AiVehicleType, v.AiPlateText, v.TypeMatches, v.PlateMatches, v.LooksLikeRealPhoto, v.AiReason, v.AiCallId,
            VehicleWording.ProblemsForStaff(v, Name(v.PhotoAlsoUsedBy), Name(v.RegistrationAlsoUsedBy)),
            Person(v.PhotoAlsoUsedBy), Person(v.RegistrationAlsoUsedBy),
            Name(v.DecidedBy), v.DecidedAtUtc, v.StaffNote);
    }

    /// <summary>The people a vehicle mentions (courier, duplicates, who decided), for one name lookup.</summary>
    public static IEnumerable<Guid> PeopleIn(CourierVehicle v) =>
        new[] { v.UserId, v.PhotoAlsoUsedBy, v.RegistrationAlsoUsedBy, v.DecidedBy }.OfType<Guid>();

    /// <summary>A row on Admin → Couriers.</summary>
    public static CourierVehicleSummaryDto ToSummary(CourierVehicle v, string? courierName) =>
        new(v.Id, v.UserId, courierName ?? "Unknown user", v.Country, v.Mobility, v.Mobility.DisplayName(),
            v.RegistrationNumber, v.Status, v.AiFinding, VehicleWording.FindingText(v.AiFinding), v.SubmittedAtUtc);
}
