using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>Admin → Routes: removes a zone's door delivery charge (door delivery there then costs nothing extra).</summary>
/// <param name="FromCountry">Origin.</param>
/// <param name="ToCountry">Destination.</param>
/// <param name="ZoneId">The zone.</param>
[InvalidatesCache(CacheTags.ShipmentRoutes)]
public sealed record RemoveShipmentZoneChargeCommand(Country FromCountry, Country ToCountry, Guid ZoneId) : IRequest<Result>;
