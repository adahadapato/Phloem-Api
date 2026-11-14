namespace Phloem.Application.Features.ShipmentRoutes.Dtos;

/// <summary>Admin → Routes: a destination zone and this route's door delivery charge for it.</summary>
/// <param name="ZoneId">The zone.</param>
/// <param name="ZoneName">e.g. "South-West".</param>
/// <param name="DoorDeliveryCharge">The charge, or null when none is set (door delivery there costs nothing extra).</param>
public sealed record AdminZoneChargeDto(Guid ZoneId, string ZoneName, decimal? DoorDeliveryCharge);
