using MediatR;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="GetAdminTownsToCheckQuery"/>.</summary>
public sealed class GetAdminTownsToCheckQueryHandler(ITownRepository towns, IRegionRepository regions, IDistrictRepository districts)
    : IRequestHandler<GetAdminTownsToCheckQuery, Result<PagedResult<AdminTownDto>>>
{
    /// <summary>One page, with state and LGA names (fetched once for the page).</summary>
    public async Task<Result<PagedResult<AdminTownDto>>> Handle(GetAdminTownsToCheckQuery query, CancellationToken ct)
    {
        var (items, total) = await towns.GetUnverifiedAsync(query.Page, query.PageSize, ct);

        var districtNames = (await districts.GetByIdsAsync(items.Select(t => t.DistrictId).Distinct(), ct))
            .ToDictionary(d => d.Id, d => d.Name);
        var regionNames = new Dictionary<Guid, string>();
        foreach (var country in items.Select(t => t.Country).Distinct())
            foreach (var region in await regions.GetByCountryAsync(country, ct))
                regionNames[region.Id] = region.Name;

        var dtos = items.Select(t => new AdminTownDto(
                t.Id, t.Name, t.Country, t.RegionId, regionNames.GetValueOrDefault(t.RegionId, ""),
                t.DistrictId, districtNames.GetValueOrDefault(t.DistrictId, ""), t.Source, t.IsVerified, t.CreatedAt))
            .ToList();

        return new PagedResult<AdminTownDto>(dtos, total, query.Page, query.PageSize);
    }
}
