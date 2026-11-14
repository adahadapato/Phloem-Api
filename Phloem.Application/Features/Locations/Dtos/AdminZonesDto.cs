using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>Admin → Zones for one country.</summary>
/// <param name="Country">The country.</param>
/// <param name="RegionLabel">"State" / "Region".</param>
/// <param name="Zones">The zones by sort order.</param>
/// <param name="RegionsWithoutZone">States not in any zone yet (door delivery there costs nothing extra).</param>
public sealed record AdminZonesDto(
    Country Country,
    string RegionLabel,
    IReadOnlyList<AdminZoneDto> Zones,
    IReadOnlyList<RegionDto> RegionsWithoutZone);
