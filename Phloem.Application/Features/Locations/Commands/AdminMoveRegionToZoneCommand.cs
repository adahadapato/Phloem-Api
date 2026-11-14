using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Admin → Zones: puts a state in a zone, or takes it out (null). New quotes use it at once.</summary>
/// <param name="RegionId">The state.</param>
/// <param name="ZoneId">The zone, or null for none.</param>
[InvalidatesCache(CacheTags.Locations)]
public sealed record AdminMoveRegionToZoneCommand(Guid RegionId, Guid? ZoneId) : IRequest<Result>;
