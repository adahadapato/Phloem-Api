namespace Phloem.Domain.Models;

/// <summary>
/// One line of a parcel: a box's weight, its outside size (optional when booking) and how many identical boxes.
/// Used to work out the price; stored as a <see cref="Entities.ShipmentBox"/>.
/// </summary>
/// <remarks>
/// <para><b>Why the size matters:</b> planes charge for space as well as weight. A box's <b>volume weight</b> is
/// L × W × H (cm) ÷ the route's divisor (usually 5000). Phloem charges the HIGHER of the real weight and the volume
/// weight, rounded UP to the next 0.5 kg, for each box, times the quantity.</para>
/// <para><b>Size is all or nothing:</b> give all three sides or none. Without a size only the real weight counts
/// (the hub measures every box anyway).</para>
/// </remarks>
/// <param name="WeightKg">Real weight of ONE box (kg).</param>
/// <param name="LengthCm">Outside length of one box (cm), or null.</param>
/// <param name="WidthCm">Outside width of one box (cm), or null.</param>
/// <param name="HeightCm">Outside height of one box (cm), or null.</param>
/// <param name="Quantity">How many identical boxes.</param>
public sealed record ParcelBox(decimal WeightKg, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, int Quantity = 1)
{
    /// <summary>Lightest box (kg).</summary>
    public const decimal MinWeightKg = 0.1m;

    /// <summary>Heaviest single box (kg).</summary>
    public const decimal MaxWeightKg = 500m;

    /// <summary>Shortest side (cm).</summary>
    public const decimal MinSideCm = 1m;

    /// <summary>Longest side (cm).</summary>
    public const decimal MaxSideCm = 300m;

    /// <summary>Most identical boxes on one line.</summary>
    public const int MaxQuantity = 50;

    /// <summary>Most lines (different boxes) in one parcel.</summary>
    public const int MaxLines = 20;

    /// <summary>Chargeable weight is rounded UP to this step (kg).</summary>
    public const decimal WeightStepKg = 0.5m;

    /// <summary>True when all three sides were given.</summary>
    public bool HasSize => LengthCm is not null && WidthCm is not null && HeightCm is not null;

    /// <summary>Real weight of all the boxes on this line (kg).</summary>
    public decimal TotalWeightKg => WeightKg * Quantity;

    /// <summary>Volume weight of ONE box (kg, 2 decimals), or null without a size.</summary>
    /// <param name="volumeDivisor">The route's divisor (e.g. 5000).</param>
    public decimal? VolumeWeightKg(int volumeDivisor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(volumeDivisor);
        if (!HasSize) return null;
        return decimal.Round(LengthCm!.Value * WidthCm!.Value * HeightCm!.Value / volumeDivisor, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>What ONE box is charged as: the higher of real and volume weight, rounded up to 0.5 kg.</summary>
    /// <param name="volumeDivisor">The route's divisor (e.g. 5000).</param>
    public decimal ChargeableWeightKgEach(int volumeDivisor)
    {
        var heavier = Math.Max(WeightKg, VolumeWeightKg(volumeDivisor) ?? 0m);
        return RoundUp(heavier);
    }

    /// <summary>What the whole line is charged as (one box × quantity).</summary>
    /// <param name="volumeDivisor">The route's divisor (e.g. 5000).</param>
    public decimal ChargeableWeightKg(int volumeDivisor) => ChargeableWeightKgEach(volumeDivisor) * Quantity;

    /// <summary>Rounds a weight UP to the next <see cref="WeightStepKg"/>.</summary>
    public static decimal RoundUp(decimal weightKg) => Math.Ceiling(weightKg / WeightStepKg) * WeightStepKg;

    /// <summary>Checks the limits (programmer mistakes: validators check first).</summary>
    /// <exception cref="ArgumentOutOfRangeException">A figure outside its limits.</exception>
    /// <exception cref="ArgumentException">Only some of the sides were given.</exception>
    public void EnsureValid()
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(WeightKg, MinWeightKg, nameof(WeightKg));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(WeightKg, MaxWeightKg, nameof(WeightKg));
        ArgumentOutOfRangeException.ThrowIfLessThan(Quantity, 1, nameof(Quantity));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Quantity, MaxQuantity, nameof(Quantity));

        var given = new[] { LengthCm, WidthCm, HeightCm }.Count(s => s is not null);
        if (given is not (0 or 3))
            throw new ArgumentException("Give all three sides of the box, or none.", nameof(LengthCm));

        foreach (var side in new[] { LengthCm, WidthCm, HeightCm })
        {
            if (side is null) continue;
            ArgumentOutOfRangeException.ThrowIfLessThan(side.Value, MinSideCm, nameof(LengthCm));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(side.Value, MaxSideCm, nameof(LengthCm));
        }
    }
}
