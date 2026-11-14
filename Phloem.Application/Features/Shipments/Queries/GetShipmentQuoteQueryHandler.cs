using MediatR;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Shipments.Common;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Shipments.Queries;

/// <summary>Handles <see cref="GetShipmentQuoteQuery"/>.</summary>
public sealed class GetShipmentQuoteQueryHandler(
    IShipmentRouteRepository routes,
    IDeliveryZoneRepository zones,
    RecipientLocationResolver locations)
    : IRequestHandler<GetShipmentQuoteQuery, Result<ShipmentQuoteDto>>
{
    /// <summary>Prices the parcel with the route's current charges (the Domain does the maths).</summary>
    /// <param name="query">The query.</param>
    /// <param name="ct">Cancels the database calls.</param>
    /// <returns>
    /// The quote; or <see cref="ShipmentErrors.RouteNotAvailable"/>, <see cref="ShipmentErrors.SpeedNotOffered"/>,
    /// <see cref="ShipmentErrors.NoBoxes"/>, <see cref="ShipmentErrors.TooHeavy"/>,
    /// <see cref="ShipmentErrors.HomePickupNotOffered"/>, <see cref="ShipmentErrors.HubCollectionNotOffered"/>,
    /// <see cref="LocationErrors.RegionNotFound"/>, <see cref="ShipmentErrors.LocationInOtherCountry"/>.
    /// </returns>
    public async Task<Result<ShipmentQuoteDto>> Handle(GetShipmentQuoteQuery query, CancellationToken ct)
    {
        var route = await routes.GetByCountriesAsync(query.FromCountry, query.ToCountry, ct);
        if (route is null) return ShipmentErrors.RouteNotAvailable;

        var zone = await locations.ZoneAsync(query.ToCountry, query.RecipientRegionId, query.RecipientRegionOrPostcode, ct);
        if (zone.IsFailure) return zone.Error;

        var options = new ParcelOptions(query.Speed, query.IsFragile, query.HandOver, query.Delivery, zone.Value);
        var price = route.Quote(ParcelInputs.ToBoxes(query.Boxes, query.EstimatedWeightKg), options);
        if (price.IsFailure) return price.Error;

        string? zoneName = null;
        if (zone.Value is not null && price.Value.DoorDeliveryCharge > 0)
            zoneName = (await zones.GetByIdAsync(zone.Value.Value, ct))?.Name;

        return ShipmentQuoteDto.From(query.Speed, price.Value, route.VolumeDivisor, zoneName);
    }
}
