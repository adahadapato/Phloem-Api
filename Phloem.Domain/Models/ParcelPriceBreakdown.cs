using Phloem.Domain.Enums;

namespace Phloem.Domain.Models;

/// <summary>How one box line was charged (for "This box counts as 12 kg").</summary>
/// <param name="WeightKg">Real weight of one box.</param>
/// <param name="VolumeWeightKg">Volume weight of one box, or null without a size.</param>
/// <param name="ChargeableWeightKgEach">What one box is charged as (rounded up to 0.5 kg).</param>
/// <param name="Quantity">How many identical boxes.</param>
/// <param name="ChargeableWeightKg">What the whole line is charged as.</param>
public sealed record ParcelBoxCharge(
    decimal WeightKg,
    decimal? VolumeWeightKg,
    decimal ChargeableWeightKgEach,
    int Quantity,
    decimal ChargeableWeightKg)
{
    /// <summary>True when the box's size, not its weight, set the price.</summary>
    public bool ChargedBySize => VolumeWeightKg is not null && VolumeWeightKg > WeightKg;
}

/// <summary>A parcel's price, part by part, in the route's (origin) currency.</summary>
/// <param name="Currency">The origin country's currency.</param>
/// <param name="Boxes">Each box line.</param>
/// <param name="TotalWeightKg">Real weight of all boxes.</param>
/// <param name="ChargeableWeightKg">What all boxes are charged as.</param>
/// <param name="BaseCharge">The speed's fixed charge.</param>
/// <param name="PricePerKg">The speed's price per chargeable kg.</param>
/// <param name="FreightCharge">Base charge + price per kg × chargeable kg.</param>
/// <param name="FragileCharge">Handle-with-care charge (0 if not fragile).</param>
/// <param name="HomePickupCharge">Home pickup charge (0 for hub drop-off).</param>
/// <param name="DoorDeliveryCharge">The zone's door delivery charge (0 for hub collection).</param>
/// <param name="MinTransitDays">Fewest transit days for the speed.</param>
/// <param name="MaxTransitDays">Most transit days for the speed.</param>
public sealed record ParcelPriceBreakdown(
    Currency Currency,
    IReadOnlyList<ParcelBoxCharge> Boxes,
    decimal TotalWeightKg,
    decimal ChargeableWeightKg,
    decimal BaseCharge,
    decimal PricePerKg,
    decimal FreightCharge,
    decimal FragileCharge,
    decimal HomePickupCharge,
    decimal DoorDeliveryCharge,
    int MinTransitDays,
    int MaxTransitDays)
{
    /// <summary>Everything added up: what the sender pays.</summary>
    public decimal Total => FreightCharge + FragileCharge + HomePickupCharge + DoorDeliveryCharge;
}
