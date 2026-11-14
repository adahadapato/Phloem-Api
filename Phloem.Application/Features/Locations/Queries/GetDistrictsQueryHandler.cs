using MediatR;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="GetDistrictsQuery"/>.</summary>
public sealed class GetDistrictsQueryHandler(IRegionRepository regions, IDistrictRepository districts)
    : IRequestHandler<GetDistrictsQuery, Result<IReadOnlyList<DistrictDto>>>
{
    /// <summary>The state's LGAs A–Z; or <see cref="LocationErrors.RegionNotFound"/>.</summary>
    public async Task<Result<IReadOnlyList<DistrictDto>>> Handle(GetDistrictsQuery query, CancellationToken ct)
    {
        if (await regions.GetByIdAsync(query.RegionId, ct) is null) return LocationErrors.RegionNotFound;

        var list = await districts.GetByRegionAsync(query.RegionId, ct);
        IReadOnlyList<DistrictDto> items = list.OrderBy(d => d.Name).Select(DistrictDto.From).ToList();
        return Result<IReadOnlyList<DistrictDto>>.Success(items);
    }
}
