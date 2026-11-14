using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>
/// Admin → Routes → Parcel options: the size divisor, the fragile charge, home pickup (on/off + charge) and the
/// destination collection hub (address + hours, or none). Amounts in the route's (origin) currency.
/// </summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="VolumeDivisor">Usually 5000.</param>
/// <param name="FragileCharge">0 or more.</param>
/// <param name="HomePickupCharge">0 or more; null = home pickup off.</param>
/// <param name="CollectionHubAddress">Destination hub address; blank = collection off.</param>
/// <param name="CollectionHubHours">Its opening hours; blank = collection off.</param>
[InvalidatesCache(CacheTags.ShipmentRoutes)]
public sealed record UpdateShipmentRouteParcelOptionsCommand(
    Country FromCountry,
    Country ToCountry,
    int VolumeDivisor,
    decimal FragileCharge,
    decimal? HomePickupCharge,
    string? CollectionHubAddress,
    string? CollectionHubHours) : IRequest<Result>;
