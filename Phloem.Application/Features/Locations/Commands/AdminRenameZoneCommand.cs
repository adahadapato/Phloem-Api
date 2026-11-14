using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Admin → Zones → Rename.</summary>
/// <param name="ZoneId">The zone.</param>
/// <param name="Name">The new name.</param>
[InvalidatesCache(CacheTags.Locations, CacheTags.ShipmentRoutes)]
public sealed record AdminRenameZoneCommand(Guid ZoneId, string Name) : IRequest<Result>;
