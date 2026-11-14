using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>A country's first-level list and what the levels are called on forms.</summary>
/// <param name="Country">The country.</param>
/// <param name="RegionLabel">"State" (Nigeria), "Region" (Ghana).</param>
/// <param name="DistrictLabel">"LGA" (Nigeria), "District" (Ghana).</param>
/// <param name="Regions">The states / regions, A–Z. Empty = no list for this country (type the address freely).</param>
public sealed record CountryLocationsDto(
    Country Country,
    string RegionLabel,
    string DistrictLabel,
    IReadOnlyList<RegionDto> Regions);
