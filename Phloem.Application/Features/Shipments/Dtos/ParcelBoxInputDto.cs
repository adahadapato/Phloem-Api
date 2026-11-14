namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>
/// One box line on "Send a parcel" (or as measured at the hub): the weight of ONE box, its outside size and how many
/// identical boxes. Size is optional when booking (all three sides or none) and required at the hub.
/// </summary>
/// <param name="WeightKg">Weight of one box (kg).</param>
/// <param name="LengthCm">Outside length (cm), or null.</param>
/// <param name="WidthCm">Outside width (cm), or null.</param>
/// <param name="HeightCm">Outside height (cm), or null.</param>
/// <param name="Quantity">How many identical boxes (default 1).</param>
public sealed record ParcelBoxInputDto(
    decimal WeightKg,
    decimal? LengthCm,
    decimal? WidthCm,
    decimal? HeightCm,
    int Quantity = 1);
