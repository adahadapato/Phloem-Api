using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>Admin → Routes: this route's door delivery charge for one zone of the destination country.</summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="ZoneId">A zone in the destination country.</param>
/// <param name="DoorDeliveryCharge">0 or more, in the route's currency.</param>
[InvalidatesCache(CacheTags.ShipmentRoutes)]
public sealed record SetShipmentZoneChargeCommand(Country FromCountry, Country ToCountry, Guid ZoneId,
                                                  decimal DoorDeliveryCharge) : IRequest<Result>;
