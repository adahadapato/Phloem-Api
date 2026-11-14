using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>"Send a parcel" → the State / Region picker for a country. Public, cached for a day.</summary>
/// <param name="Country">The destination country.</param>
[Cacheable(CacheTags.Locations, Minutes = 1440)]
public sealed record GetRegionsQuery(Country Country) : IRequest<Result<CountryLocationsDto>>;
