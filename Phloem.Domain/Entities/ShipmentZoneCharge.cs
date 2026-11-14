namespace Phloem.Domain.Entities;

/// <summary>
/// A route's door delivery charge for one <see cref="DeliveryZone"/> in the destination country, in the route's
/// (origin) currency. Child of <see cref="ShipmentRoute"/>. A zone without a charge costs nothing extra.
/// </summary>
public class ShipmentZoneCharge : Entity<Guid>
{
    /// <summary>Required by EF Core.</summary>
    protected ShipmentZoneCharge() { }

    internal ShipmentZoneCharge(Guid shipmentRouteId, Guid deliveryZoneId, decimal doorDeliveryCharge)
        : base(Guid.CreateVersion7())
    {
        ShipmentRouteId = shipmentRouteId;
        DeliveryZoneId = deliveryZoneId;
        Update(doorDeliveryCharge);
    }

    /// <summary>The route.</summary>
    public Guid ShipmentRouteId { get; private set; }

    /// <summary>The zone.</summary>
    public Guid DeliveryZoneId { get; private set; }

    /// <summary>Added to the price when the parcel goes to a door in this zone.</summary>
    public decimal DoorDeliveryCharge { get; private set; }

    internal void Update(decimal doorDeliveryCharge)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(doorDeliveryCharge);
        DoorDeliveryCharge = decimal.Round(doorDeliveryCharge, 2, MidpointRounding.AwayFromZero);
    }
}
