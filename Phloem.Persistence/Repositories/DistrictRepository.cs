using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;

namespace Phloem.Persistence.Repositories;

/// <summary>LGAs / districts.</summary>
internal sealed class DistrictRepository(PhloemDbContext context) : Repository<District>(context), IDistrictRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<District>> GetByRegionAsync(Guid regionId, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().Where(d => d.RegionId == regionId).OrderBy(d => d.Name).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<District>> GetByRegionsAsync(IEnumerable<Guid> regionIds,
                                                                 CancellationToken cancellationToken = default)
    {
        var list = regionIds.Distinct().ToList();
        if (list.Count == 0) return [];
        return await Set.AsNoTracking().Where(d => list.Contains(d.RegionId)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<District>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return [];
        return await Set.AsNoTracking().Where(d => list.Contains(d.Id)).ToListAsync(cancellationToken);
    }
}
