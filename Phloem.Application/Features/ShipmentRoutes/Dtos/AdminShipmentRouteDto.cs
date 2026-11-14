using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.ShipmentRoutes.Dtos;

/// <summary>Admin → Shipping routes: one route, on or off, with its hub and rates.</summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="Currency">Origin currency (all prices).</param>
/// <param name="DropOffAddress">Origin hub address.</param>
/// <param name="DropOffHours">Origin hub opening hours.</param>
/// <param name="IsActive">True = customers can book.</param>
/// <param name="Rates">Price and transit time per speed, in speed order.</param>
/// <param name="VolumeDivisor">L × W × H (cm) ÷ this = a box's volume weight (kg).</param>
/// <param name="FragileCharge">Added for "Fragile: handle with care".</param>
/// <param name="HomePickupCharge">Added for home pickup; null = not offered.</param>
/// <param name="CollectionHubAddress">Destination hub for collection; null = not offered.</param>
/// <param name="CollectionHubHours">Its opening hours.</param>
/// <param name="ZoneCharges">Every zone of the destination country, with this route's charge (or none).</param>
public sealed record AdminShipmentRouteDto(
    Country FromCountry,
    Country ToCountry,
    Currency Currency,
    string DropOffAddress,
    string DropOffHours,
    bool IsActive,
    IReadOnlyList<ShipmentRateDto> Rates,
    int VolumeDivisor,
    decimal FragileCharge,
    decimal? HomePickupCharge,
    string? CollectionHubAddress,
    string? CollectionHubHours,
    IReadOnlyList<AdminZoneChargeDto> ZoneCharges)
{
    /// <summary>Maps a route (with rates).</summary>
    /// <param name="route">The route.</param>
    /// <returns>The DTO.</returns>
    /// <param name="route">The route.</param>
    /// <param name="destinationZones">The destination country's zones, in order.</param>
    public static AdminShipmentRouteDto From(ShipmentRoute route, IReadOnlyList<DeliveryZone> destinationZones) => new(
        route.FromCountry,
        route.ToCountry,
        route.Currency,
        route.DropOffAddress,
        route.DropOffHours,
        route.IsActive,
        route.Rates.OrderBy(r => r.Speed).Select(ShipmentRateDto.From).ToList(),
        route.VolumeDivisor,
        route.FragileCharge,
        route.HomePickupCharge,
        route.CollectionHubAddress,
        route.CollectionHubHours,
        destinationZones
            .Select(z => new AdminZoneChargeDto(z.Id, z.Name,
                route.ZoneCharges.FirstOrDefault(c => c.DeliveryZoneId == z.Id)?.DoorDeliveryCharge))
            .ToList());
}
