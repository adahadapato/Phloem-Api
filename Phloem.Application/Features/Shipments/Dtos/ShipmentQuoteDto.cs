using Phloem.Domain.Enums;
using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>
/// "Send a parcel" price preview: "2 boxes · 14.2 kg → charged as 18 kg · £157.00 · usually 5–7 days", with each part
/// of the price.
/// </summary>
/// <param name="Speed">The chosen speed.</param>
/// <param name="EstimatedWeightKg">Real weight of all boxes.</param>
/// <param name="ChargeableWeightKg">What all boxes are charged as (higher of weight and size, rounded up to 0.5 kg per box).</param>
/// <param name="EstimatedPrice">Total. The final price is set when the parcel is weighed and measured.</param>
/// <param name="Currency">Origin currency.</param>
/// <param name="MinTransitDays">Fewest days usually in transit.</param>
/// <param name="MaxTransitDays">Most days usually in transit.</param>
/// <param name="Boxes">How each box line is charged.</param>
/// <param name="FreightCharge">Base charge + price per kg × chargeable weight.</param>
/// <param name="FragileCharge">Handle-with-care charge (0 if not fragile).</param>
/// <param name="HomePickupCharge">Home pickup charge (0 for hub drop-off).</param>
/// <param name="DoorDeliveryCharge">Door delivery charge for the recipient's zone (0 for hub collection).</param>
/// <param name="DeliveryZoneName">The zone charged for, e.g. "North-East", or null.</param>
/// <param name="VolumeDivisor">The route's size divisor (L × W × H ÷ this = volume weight).</param>
/// <param name="BaseCharge">The speed's fixed charge.</param>
/// <param name="PricePerKg">The speed's price per chargeable kg.</param>
public sealed record ShipmentQuoteDto(
    DeliverySpeed Speed,
    decimal EstimatedWeightKg,
    decimal ChargeableWeightKg,
    decimal EstimatedPrice,
    Currency Currency,
    int MinTransitDays,
    int MaxTransitDays,
    IReadOnlyList<ParcelBoxChargeDto> Boxes,
    decimal FreightCharge,
    decimal FragileCharge,
    decimal HomePickupCharge,
    decimal DoorDeliveryCharge,
    string? DeliveryZoneName,
    int VolumeDivisor,
    decimal BaseCharge,
    decimal PricePerKg)
{
    /// <summary>Maps a price breakdown.</summary>
    public static ShipmentQuoteDto From(DeliverySpeed speed, ParcelPriceBreakdown p, int volumeDivisor, string? zoneName) => new(
        speed,
        p.TotalWeightKg,
        p.ChargeableWeightKg,
        p.Total,
        p.Currency,
        p.MinTransitDays,
        p.MaxTransitDays,
        p.Boxes.Select(ParcelBoxChargeDto.From).ToList(),
        p.FreightCharge,
        p.FragileCharge,
        p.HomePickupCharge,
        p.DoorDeliveryCharge,
        zoneName,
        volumeDivisor,
        p.BaseCharge,
        p.PricePerKg);
}
