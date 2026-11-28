using Phloem.Application.Features.Deliveries.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>The FULL shipment page, for the sender and for staff. Never used for public tracking.</summary>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="Status">Where it is.</param>
/// <param name="Speed">The chosen speed.</param>
/// <param name="SenderName">Sender's name.</param>
/// <param name="SenderPhone">Sender's contact phone.</param>
/// <param name="RecipientName">Recipient's name.</param>
/// <param name="RecipientPhone">Recipient's phone.</param>
/// <param name="RecipientAddressLine">Street.</param>
/// <param name="RecipientCity">City / town.</param>
/// <param name="RecipientRegionOrPostcode">Region / postcode.</param>
/// <param name="Items">Declared items.</param>
/// <param name="TotalDeclaredValue">Sum of declared values.</param>
/// <param name="EstimatedWeightKg">Weight entered at booking.</param>
/// <param name="WeighedWeightKg">Weight measured at the hub; null until weighed.</param>
/// <param name="EstimatedPrice">Price at booking.</param>
/// <param name="FinalPrice">Price after weighing; null until weighed.</param>
/// <param name="Currency">Origin currency.</param>
/// <param name="DropOffAddress">Where to drop it off; null if the route no longer exists.</param>
/// <param name="DropOffHours">The hub's opening hours; null if the route no longer exists.</param>
/// <param name="EstimatedArrivalFrom">Earliest expected arrival; null until it's in transit.</param>
/// <param name="EstimatedArrivalTo">Latest expected arrival; null until it's in transit.</param>
/// <param name="DeliveredAt">When delivered (UTC); null until then.</param>
/// <param name="Timeline">Tracking steps, oldest first, with notes.</param>
/// <param name="CanCancel">Whether Cancel should show.</param>
/// <param name="CanPay">Weighed and waiting for payment ("Pay now").</param>
/// <param name="NeedsRefund">Paid, then cancelled.</param>
/// <param name="CourierName">Who is delivering it (or delivered it); null until it's out for delivery.</param>
/// <param name="DeliveryProof">The photo and handover details; null until delivered.</param>
/// <param name="DeclaredBoxes">The boxes as the sender described them.</param>
/// <param name="MeasuredBoxes">The boxes as weighed and measured at the hub (empty until then).</param>
/// <param name="EstimatedChargeableWeightKg">What the declared boxes are charged as.</param>
/// <param name="ChargeableWeightKg">What the measured boxes are charged as; null until weighed.</param>
/// <param name="VolumeDivisor">The route's size divisor.</param>
/// <param name="IsFragile">"Fragile: handle with care".</param>
/// <param name="HandOver">Hub drop-off or home pickup.</param>
/// <param name="PickupAddressLine">Home pickup street, or null.</param>
/// <param name="PickupCity">Home pickup city, or null.</param>
/// <param name="PickupRegionOrPostcode">Home pickup postcode, or null.</param>
/// <param name="PickupNotes">Notes for the pickup driver, or null.</param>
/// <param name="Delivery">To the door or collect from our hub.</param>
/// <param name="CollectionHubAddress">Where to collect it (hub collection only).</param>
/// <param name="CollectionHubHours">The collection hub's hours (hub collection only).</param>
/// <param name="IsReadyToCollect">Waiting at our hub for the recipient.</param>
/// <param name="RecipientDistrictName">The recipient's LGA, e.g. "Eti-Osa", or null.</param>
/// <param name="FreightCharge">Base charge + price per kg × chargeable weight.</param>
/// <param name="FragileCharge">Fragile charge.</param>
/// <param name="HomePickupCharge">Home pickup charge.</param>
/// <param name="DoorDeliveryCharge">Door delivery charge.</param>
public sealed record ShipmentDetailsDto(
    string TrackingNumber,
    Country FromCountry,
    Country ToCountry,
    ShipmentStatus Status,
    DeliverySpeed Speed,
    string SenderName,
    string SenderPhone,
    string RecipientName,
    string RecipientPhone,
    string RecipientAddressLine,
    string RecipientCity,
    string RecipientRegionOrPostcode,
    IReadOnlyList<ShipmentItemDto> Items,
    decimal TotalDeclaredValue,
    decimal EstimatedWeightKg,
    decimal? WeighedWeightKg,
    decimal EstimatedPrice,
    decimal? FinalPrice,
    Currency Currency,
    string? DropOffAddress,
    string? DropOffHours,
    DateOnly? EstimatedArrivalFrom,
    DateOnly? EstimatedArrivalTo,
    DateTime? DeliveredAt,
    IReadOnlyList<ShipmentEventDto> Timeline,
    bool CanCancel,
    bool CanPay,
    bool NeedsRefund,
    string? CourierName,
    DeliveryProofDto? DeliveryProof,
    IReadOnlyList<ShipmentBoxDto> DeclaredBoxes,
    IReadOnlyList<ShipmentBoxDto> MeasuredBoxes,
    decimal EstimatedChargeableWeightKg,
    decimal? ChargeableWeightKg,
    int VolumeDivisor,
    bool IsFragile,
    ParcelHandOver HandOver,
    string? PickupAddressLine,
    string? PickupCity,
    string? PickupRegionOrPostcode,
    string? PickupNotes,
    ParcelDelivery Delivery,
    string? CollectionHubAddress,
    string? CollectionHubHours,
    bool IsReadyToCollect,
    string? RecipientDistrictName,
    decimal FreightCharge,
    decimal FragileCharge,
    decimal HomePickupCharge,
    decimal DoorDeliveryCharge,
    DoorCheckDto? DoorCheck = null)
{
    /// <summary>Maps a shipment (with items and timeline).</summary>
    /// <param name="s">The shipment.</param>
    /// <param name="route">Its route, for the drop-off hub; null if the route no longer exists.</param>
    /// <param name="proof">The proof of delivery with a fresh photo link (DeliveryPhotos.ToDtoAsync); null if none.</param>
    /// <returns>The DTO.</returns>
    public static ShipmentDetailsDto From(Shipment s, ShipmentRoute? route, DeliveryProofDto? proof) => new(
        s.TrackingNumber,
        s.FromCountry,
        s.ToCountry,
        s.Status,
        s.Speed,
        s.SenderName,
        s.SenderPhone.Value,
        s.RecipientName,
        s.RecipientPhone.Value,
        s.RecipientAddressLine,
        s.RecipientCity,
        s.RecipientRegionOrPostcode,
        s.Items.Select(ShipmentItemDto.From).ToList(),
        s.TotalDeclaredValue,
        s.EstimatedWeightKg,
        s.WeighedWeightKg,
        s.EstimatedPrice,
        s.FinalPrice,
        s.Currency,
        route?.DropOffAddress,
        route?.DropOffHours,
        s.EstimatedArrival?.From,
        s.EstimatedArrival?.To,
        s.DeliveredAtUtc,
        s.Timeline.Select(ShipmentEventDto.WithNote).ToList(),
        s.CanCancel,
        CanPay: s.Status == ShipmentStatus.ReceivedAtHub,
        s.NeedsRefund,
        s.CourierName,
        proof,
        s.DeclaredBoxes.Select(b => ShipmentBoxDto.From(b, route?.VolumeDivisor ?? ShipmentRoute.DefaultVolumeDivisor)).ToList(),
        s.MeasuredBoxes.Select(b => ShipmentBoxDto.From(b, route?.VolumeDivisor ?? ShipmentRoute.DefaultVolumeDivisor)).ToList(),
        s.EstimatedChargeableWeightKg,
        s.ChargeableWeightKg,
        route?.VolumeDivisor ?? ShipmentRoute.DefaultVolumeDivisor,
        s.IsFragile,
        s.HandOver,
        s.PickupAddressLine,
        s.PickupCity,
        s.PickupRegionOrPostcode,
        s.PickupNotes,
        s.Delivery,
        s.Delivery == ParcelDelivery.CollectFromHub ? route?.CollectionHubAddress : null,
        s.Delivery == ParcelDelivery.CollectFromHub ? route?.CollectionHubHours : null,
        s.IsReadyToCollect,
        s.RecipientDistrictName,
        s.FreightCharge,
        s.FragileCharge,
        s.HomePickupCharge,
        s.DoorDeliveryCharge);
}
