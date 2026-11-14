using MediatR;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Shipments.Commands;

/// <summary>
/// "Send a parcel" → Book. The sender is the signed-in user (never taken from the form).
/// The price is an ESTIMATE; the final price is set when the parcel is weighed at the hub.
/// </summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="SenderPhone">The sender's contact phone for this parcel.</param>
/// <param name="RecipientName">Recipient's full name.</param>
/// <param name="RecipientPhone">Recipient's phone.</param>
/// <param name="RecipientAddressLine">Street and house number (may be blank when collecting from our hub).</param>
/// <param name="RecipientCity">City, town or area, e.g. "Lekki".</param>
/// <param name="RecipientRegionOrPostcode">State / region name (Ghana / Nigeria) or postcode (UK).</param>
/// <param name="Items">What's in the parcel (at least one).</param>
/// <param name="Speed">The chosen speed.</param>
/// <param name="EstimatedWeightKg">OLDER APPS ONLY: one total weight (a single box without a size). Ignored with <paramref name="Boxes"/>.</param>
/// <param name="ConfirmedNoProhibitedItems">"My parcel contains no prohibited items" ticked.</param>
/// <param name="AcceptedTerms">"I accept the shipping terms" ticked.</param>
/// <param name="Boxes">The box lines (weight of one box, optional size, quantity).</param>
/// <param name="IsFragile">"Fragile: handle with care".</param>
/// <param name="HandOver">Hub drop-off (default) or home pickup.</param>
/// <param name="Pickup">Where to collect it; required for home pickup.</param>
/// <param name="Delivery">To the door (default) or collect from our hub.</param>
/// <param name="RecipientRegionId">The recipient's state from the list (countries with a list).</param>
/// <param name="RecipientDistrictId">The recipient's LGA (required with a state).</param>
/// <param name="RecipientTownId">The known town picked from the suggestions, or null when typed.</param>
public sealed record BookShipmentCommand(
    Country FromCountry,
    Country ToCountry,
    string SenderPhone,
    string RecipientName,
    string RecipientPhone,
    string RecipientAddressLine,
    string RecipientCity,
    string RecipientRegionOrPostcode,
    IReadOnlyList<ShipmentItemInputDto> Items,
    DeliverySpeed Speed,
    decimal? EstimatedWeightKg,
    bool ConfirmedNoProhibitedItems,
    bool AcceptedTerms,
    IReadOnlyList<ParcelBoxInputDto>? Boxes = null,
    bool IsFragile = false,
    ParcelHandOver HandOver = ParcelHandOver.HubDropOff,
    ShipmentPickupInputDto? Pickup = null,
    ParcelDelivery Delivery = ParcelDelivery.ToDoor,
    Guid? RecipientRegionId = null,
    Guid? RecipientDistrictId = null,
    Guid? RecipientTownId = null) : IRequest<Result<BookedShipmentDto>>;
