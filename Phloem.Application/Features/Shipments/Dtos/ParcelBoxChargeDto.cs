using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>How one box line is charged: "This box counts as 12 kg (it weighs 8 kg; its size counts as 12 kg)".</summary>
/// <param name="WeightKg">Real weight of one box.</param>
/// <param name="VolumeWeightKg">Volume weight of one box, or null without a size.</param>
/// <param name="ChargeableWeightKgEach">What one box is charged as (rounded up to 0.5 kg).</param>
/// <param name="Quantity">How many identical boxes.</param>
/// <param name="ChargeableWeightKg">What the whole line is charged as.</param>
/// <param name="ChargedBySize">True when the size, not the weight, set the price.</param>
public sealed record ParcelBoxChargeDto(
    decimal WeightKg,
    decimal? VolumeWeightKg,
    decimal ChargeableWeightKgEach,
    int Quantity,
    decimal ChargeableWeightKg,
    bool ChargedBySize)
{
    /// <summary>Maps a box charge.</summary>
    public static ParcelBoxChargeDto From(ParcelBoxCharge c) =>
        new(c.WeightKg, c.VolumeWeightKg, c.ChargeableWeightKgEach, c.Quantity, c.ChargeableWeightKg, c.ChargedBySize);
}
