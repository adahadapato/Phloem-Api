using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>"Send a parcel" → the LGA / District picker for a chosen state. Public, cached for a day.</summary>
/// <param name="RegionId">The chosen state / region.</param>
[Cacheable(CacheTags.Locations, Minutes = 1440)]
public sealed record GetDistrictsQuery(Guid RegionId) : IRequest<Result<IReadOnlyList<DistrictDto>>>;
