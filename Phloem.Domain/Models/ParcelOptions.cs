using Phloem.Domain.Enums;

namespace Phloem.Domain.Models;

/// <summary>Everything about a parcel, apart from its boxes, that changes the price.</summary>
/// <param name="Speed">Standard / Express / Bulk.</param>
/// <param name="IsFragile">"Handle with care": adds the route's fragile charge.</param>
/// <param name="HandOver">Drop off at the hub, or home pickup (adds the route's pickup charge).</param>
/// <param name="Delivery">To the door (adds the zone's charge), or collect from our hub.</param>
/// <param name="DeliveryZoneId">The zone of the recipient's state/region; null when the destination has no zones.</param>
public sealed record ParcelOptions(
    DeliverySpeed Speed,
    bool IsFragile,
    ParcelHandOver HandOver,
    ParcelDelivery Delivery,
    Guid? DeliveryZoneId);
