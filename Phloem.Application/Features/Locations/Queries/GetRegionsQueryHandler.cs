using MediatR;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="GetRegionsQuery"/>.</summary>
public sealed class GetRegionsQueryHandler(IRegionRepository regions)
    : IRequestHandler<GetRegionsQuery, Result<CountryLocationsDto>>
{
    /// <summary>The country's regions A–Z with the labels for its forms (an empty list for countries without one).</summary>
    public async Task<Result<CountryLocationsDto>> Handle(GetRegionsQuery query, CancellationToken ct)
    {
        var list = await regions.GetByCountryAsync(query.Country, ct);
        return new CountryLocationsDto(
            query.Country,
            LocationLabels.Region(query.Country),
            LocationLabels.District(query.Country),
            list.OrderBy(r => r.Name).Select(RegionDto.From).ToList());
    }
}
