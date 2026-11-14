namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>
/// A suggestion under the Town box: a known town, or an LGA whose name matches (then <see cref="TownId"/> is null).
/// Picking it fills in the state and LGA.
/// </summary>
/// <param name="TownId">The known town, or null when the match is an LGA's name.</param>
/// <param name="Name">What to put in the Town box, e.g. "Lekki".</param>
/// <param name="RegionId">Its state.</param>
/// <param name="RegionName">e.g. "Lagos".</param>
/// <param name="DistrictId">Its LGA.</param>
/// <param name="DistrictName">e.g. "Eti-Osa".</param>
public sealed record TownDto(Guid? TownId, string Name, Guid RegionId, string RegionName, Guid DistrictId, string DistrictName);
