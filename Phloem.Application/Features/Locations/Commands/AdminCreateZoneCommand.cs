using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Admin → Zones → Add zone. New zones go to the end of the list.</summary>
/// <param name="Country">The country.</param>
/// <param name="Name">e.g. "South-South".</param>
[InvalidatesCache(CacheTags.Locations)]
public sealed record AdminCreateZoneCommand(Country Country, string Name) : IRequest<Result<Guid>>;
