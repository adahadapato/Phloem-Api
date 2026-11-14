using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>A state / region in a picker.</summary>
/// <param name="Id">Its Id.</param>
/// <param name="Name">e.g. "Lagos".</param>
/// <param name="Code">Short code, e.g. "LA".</param>
public sealed record RegionDto(Guid Id, string Name, string Code)
{
    /// <summary>Maps a region.</summary>
    public static RegionDto From(Region region) => new(region.Id, region.Name, region.Code);
}
