using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>An LGA / district in a picker.</summary>
/// <param name="Id">Its Id.</param>
/// <param name="Name">e.g. "Eti-Osa".</param>
public sealed record DistrictDto(Guid Id, string Name)
{
    /// <summary>Maps a district.</summary>
    public static DistrictDto From(District district) => new(district.Id, district.Name);
}
