using Phloem.Domain.Entities;

namespace Phloem.Domain.Interfaces;

/// <summary>LGAs / districts (seeded).</summary>
public interface IDistrictRepository : IRepository<District>
{
    /// <summary>A region's LGAs, A–Z (read-only).</summary>
    Task<IReadOnlyList<District>> GetByRegionAsync(Guid regionId, CancellationToken cancellationToken = default);

    /// <summary>The LGAs of several regions in one call (read-only), e.g. a whole country for town suggestions.</summary>
    Task<IReadOnlyList<District>> GetByRegionsAsync(IEnumerable<Guid> regionIds, CancellationToken cancellationToken = default);

    /// <summary>Several LGAs by Id (read-only), for names.</summary>
    Task<IReadOnlyList<District>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
