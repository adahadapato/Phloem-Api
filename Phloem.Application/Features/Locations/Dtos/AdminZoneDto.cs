namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>Admin → Zones: one zone and the states in it.</summary>
/// <param name="Id">The zone.</param>
/// <param name="Name">e.g. "South-West".</param>
/// <param name="SortOrder">Position on the page.</param>
/// <param name="Regions">Its states, A–Z.</param>
public sealed record AdminZoneDto(Guid Id, string Name, int SortOrder, IReadOnlyList<RegionDto> Regions);
