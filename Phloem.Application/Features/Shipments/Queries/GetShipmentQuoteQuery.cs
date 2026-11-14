using MediatR;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Shipments.Queries;

/// <summary>
/// "Send a parcel" live price preview as the customer fills in the form. Public (no sign-in needed),
/// not cached (cheap, and the inputs vary endlessly).
/// </summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="Speed">The chosen speed.</param>
/// <param name="EstimatedWeightKg">
/// OLDER APPS ONLY: one total weight, priced as a single box without a size. Ignored when <paramref name="Boxes"/> are given.
/// </param>
/// <param name="Boxes">The box lines (weight of one box, optional size, quantity).</param>
/// <param name="IsFragile">"Fragile: handle with care".</param>
/// <param name="HandOver">Hub drop-off (default) or home pickup.</param>
/// <param name="Delivery">To the door (default) or collect from our hub.</param>
/// <param name="RecipientRegionId">The recipient's state, once chosen (for the door delivery charge).</param>
/// <param name="RecipientRegionOrPostcode">OLDER APPS ONLY: the state typed as text, matched by name.</param>
public sealed record GetShipmentQuoteQuery(
    Country FromCountry,
    Country ToCountry,
    DeliverySpeed Speed,
    decimal? EstimatedWeightKg = null,
    IReadOnlyList<ParcelBoxInputDto>? Boxes = null,
    bool IsFragile = false,
    ParcelHandOver HandOver = ParcelHandOver.HubDropOff,
    ParcelDelivery Delivery = ParcelDelivery.ToDoor,
    Guid? RecipientRegionId = null,
    string? RecipientRegionOrPostcode = null) : IRequest<Result<ShipmentQuoteDto>>;
