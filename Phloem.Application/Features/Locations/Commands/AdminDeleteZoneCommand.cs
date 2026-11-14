using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Admin → Zones → Delete an EMPTY zone. Its door delivery charges on routes are removed too.</summary>
/// <param name="ZoneId">The zone.</param>
[InvalidatesCache(CacheTags.Locations, CacheTags.ShipmentRoutes)]
public sealed record AdminDeleteZoneCommand(Guid ZoneId) : IRequest<Result>;
