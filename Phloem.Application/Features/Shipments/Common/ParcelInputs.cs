using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Common;

/// <summary>Turns the form's box lines into Domain <see cref="ParcelBox"/>es.</summary>
public static class ParcelInputs
{
    /// <summary>
    /// The box lines; or, for older apps that send one total weight, a single box of that weight without a size.
    /// </summary>
    /// <param name="boxes">The box lines (may be null or empty for older apps).</param>
    /// <param name="totalWeightKg">The older apps' single weight.</param>
    public static List<ParcelBox> ToBoxes(IReadOnlyList<ParcelBoxInputDto>? boxes, decimal? totalWeightKg)
    {
        if (boxes is { Count: > 0 })
            return boxes.Select(b => new ParcelBox(b.WeightKg, b.LengthCm, b.WidthCm, b.HeightCm, b.Quantity)).ToList();

        return totalWeightKg is null ? [] : [new ParcelBox(totalWeightKg.Value, null, null, null)];
    }
}
