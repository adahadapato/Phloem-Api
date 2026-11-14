using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>A box line on a shipment's page.</summary>
/// <param name="Kind">Declared by the sender, or measured at the hub.</param>
/// <param name="WeightKg">Weight of one box.</param>
/// <param name="LengthCm">Length (cm), or null.</param>
/// <param name="WidthCm">Width (cm), or null.</param>
/// <param name="HeightCm">Height (cm), or null.</param>
/// <param name="Quantity">How many identical boxes.</param>
/// <param name="ChargeableWeightKg">What the line is charged as with the route's divisor.</param>
public sealed record ShipmentBoxDto(
    ParcelBoxKind Kind,
    decimal WeightKg,
    decimal? LengthCm,
    decimal? WidthCm,
    decimal? HeightCm,
    int Quantity,
    decimal ChargeableWeightKg)
{
    /// <summary>Maps a box line.</summary>
    /// <param name="box">The box.</param>
    /// <param name="volumeDivisor">The route's divisor (5000 when the route is unknown).</param>
    public static ShipmentBoxDto From(ShipmentBox box, int volumeDivisor) => new(
        box.Kind, box.WeightKg, box.LengthCm, box.WidthCm, box.HeightCm, box.Quantity,
        box.ToParcelBox().ChargeableWeightKg(volumeDivisor));
}
