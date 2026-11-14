using MediatR;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="GetAdminZonesQuery"/>.</summary>
public sealed class GetAdminZonesQueryHandler(IDeliveryZoneRepository zones, IRegionRepository regions)
    : IRequestHandler<GetAdminZonesQuery, Result<AdminZonesDto>>
{
    /// <summary>Zones by sort order with their states A–Z, and the states in no zone.</summary>
    public async Task<Result<AdminZonesDto>> Handle(GetAdminZonesQuery query, CancellationToken ct)
    {
        var zoneList = await zones.GetByCountryAsync(query.Country, ct);
        var regionList = (await regions.GetByCountryAsync(query.Country, ct)).OrderBy(r => r.Name).ToList();
        var zoneIds = zoneList.Select(z => z.Id).ToHashSet();

        var items = zoneList
            .OrderBy(z => z.SortOrder).ThenBy(z => z.Name)
            .Select(z => new AdminZoneDto(z.Id, z.Name, z.SortOrder,
                regionList.Where(r => r.DeliveryZoneId == z.Id).Select(RegionDto.From).ToList()))
            .ToList();

        var withoutZone = regionList
            .Where(r => r.DeliveryZoneId is null || !zoneIds.Contains(r.DeliveryZoneId.Value))
            .Select(RegionDto.From)
            .ToList();

        return new AdminZonesDto(query.Country, LocationLabels.Region(query.Country), items, withoutZone);
    }
}
