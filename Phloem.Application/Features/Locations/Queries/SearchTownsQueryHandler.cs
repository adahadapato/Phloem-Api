using MediatR;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="SearchTownsQuery"/>.</summary>
/// <remarks>
/// A country has a few thousand towns and under a thousand LGAs, so they are matched in memory (the query result is
/// cached). Best first: exact, starts with, a word starts with, contains, then names one or two typing mistakes away.
/// </remarks>
public sealed class SearchTownsQueryHandler(ITownRepository towns, IRegionRepository regions, IDistrictRepository districts)
    : IRequestHandler<SearchTownsQuery, Result<IReadOnlyList<TownDto>>>
{
    /// <summary>The best matching towns and LGAs.</summary>
    public async Task<Result<IReadOnlyList<TownDto>>> Handle(SearchTownsQuery query, CancellationToken ct)
    {
        var search = Town.Normalise(query.Text);
        if (search.Length < 2) return Result<IReadOnlyList<TownDto>>.Success([]);

        var regionList = await regions.GetByCountryAsync(query.Country, ct);
        var regionNames = regionList.ToDictionary(r => r.Id, r => r.Name);
        if (query.RegionId is not null && !regionNames.ContainsKey(query.RegionId.Value))
            return Result<IReadOnlyList<TownDto>>.Success([]);

        var inScope = query.RegionId is null
            ? regionList.Select(r => r.Id).ToList()
            : [query.RegionId.Value];

        var districtList = await districts.GetByRegionsAsync(inScope, ct);
        var districtById = districtList.ToDictionary(d => d.Id);

        var candidates = new List<(int Score, TownDto Town)>();

        foreach (var town in await towns.GetByCountryAsync(query.Country, ct))
        {
            if (!districtById.TryGetValue(town.DistrictId, out var district)) continue;   // other state
            var score = TownMatching.Score(town.SearchName, search);
            if (score is null) continue;
            candidates.Add((score.Value, new TownDto(town.Id, town.Name, town.RegionId, regionNames[town.RegionId],
                                                     district.Id, district.Name)));
        }

        foreach (var district in districtList)
        {
            var score = TownMatching.Score(Town.Normalise(district.Name), search);
            if (score is null) continue;
            candidates.Add((score.Value + 1, new TownDto(null, district.Name, district.RegionId,
                                                         regionNames[district.RegionId], district.Id, district.Name)));
        }

        IReadOnlyList<TownDto> best = candidates
            .OrderBy(c => c.Score).ThenBy(c => c.Town.Name.Length).ThenBy(c => c.Town.Name)
            .Select(c => c.Town)
            .DistinctBy(t => (Town.Normalise(t.Name), t.DistrictId))
            .Take(query.Take)
            .ToList();

        return Result<IReadOnlyList<TownDto>>.Success(best);
    }
}
