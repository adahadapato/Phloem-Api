using Phloem.Application.Features.Couriers.Common;
using Phloem.Application.Features.Deliveries.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Deliveries.Common;

/// <summary>
/// Door safety for the customer's view (owners' decision, 28 Nov 2026): the courier's photo, first name and vehicle,
/// the door word and the handover PIN, while the delivery is on its way.
/// </summary>
public sealed class DoorSafety(
    IUserProfileRepository profiles,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    CourierDocumentFiles files)
{
    /// <summary>The country's emergency number.</summary>
    public static string EmergencyNumber(Country country) => country == Country.UnitedKingdom ? "999" : "112";

    /// <summary>The door check, or null when there's no code (deliveries sent out before door safety).</summary>
    /// <param name="courierId">Who is delivering it.</param>
    /// <param name="code">The delivery's door word and PIN.</param>
    /// <param name="country">The delivery's country.</param>
    /// <param name="ct">Cancels the calls.</param>
    public async Task<DoorCheckDto?> BuildAsync(Guid? courierId, DoorCode? code, Country country, CancellationToken ct)
    {
        if (code is null) return null;
        return new DoorCheckDto(code.Word, code.Pin, courierId is { } id ? await CardAsync(id, ct) : null,
                                EmergencyNumber(country));
    }

    private async Task<CourierCardDto?> CardAsync(Guid courierId, CancellationToken ct)
    {
        var profile = await profiles.GetByIdAsync(courierId, ct);
        if (profile is null) return null;

        var photo = (await registrations.GetByUserIdAsync(courierId, ct))?.Document(CourierDocumentType.PassportPhoto);
        var vehicle = await vehicles.GetCurrentAsync(courierId, ct);
        return new CourierCardDto(
            profile.FirstName,
            photo is null ? null : await files.LinkAsync(photo.File, ct),
            vehicle?.Mobility.DisplayName(),
            vehicle?.Colour,
            vehicle?.Make,
            vehicle?.RegistrationNumber);
    }
}
