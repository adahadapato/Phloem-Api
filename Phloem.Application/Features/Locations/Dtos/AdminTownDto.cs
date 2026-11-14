using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>Admin → Towns: a town added by a customer (with the AI's help) waiting for a check.</summary>
/// <param name="Id">The town.</param>
/// <param name="Name">As saved, e.g. "Sangotedo".</param>
/// <param name="Country">The country.</param>
/// <param name="RegionId">Its state.</param>
/// <param name="RegionName">e.g. "Lagos".</param>
/// <param name="DistrictId">Its LGA.</param>
/// <param name="DistrictName">e.g. "Eti-Osa".</param>
/// <param name="Source">Where it came from.</param>
/// <param name="IsVerified">Checked by staff.</param>
/// <param name="AddedAt">When it was added (UTC).</param>
public sealed record AdminTownDto(
    Guid Id,
    string Name,
    Country Country,
    Guid RegionId,
    string RegionName,
    Guid DistrictId,
    string DistrictName,
    TownSource Source,
    bool IsVerified,
    DateTime AddedAt);
