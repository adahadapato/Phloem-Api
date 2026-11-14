using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Persistence.Repositories;

/// <summary>Known towns / areas.</summary>
internal sealed class TownRepository(PhloemDbContext context) : Repository<Town>(context), ITownRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Town>> SearchAsync(Country country, string searchName, Guid? regionId, int take,
                                                       CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking().Where(t => t.Country == country && t.SearchName.Contains(searchName));
        if (regionId is not null) query = query.Where(t => t.RegionId == regionId);

        return await query
            .OrderBy(t => t.SearchName.StartsWith(searchName) ? 0 : 1)
            .ThenBy(t => t.Name)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Town>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().Where(t => t.Country == country).ToListAsync(cancellationToken);

    /// <inheritdoc />
    /// <remarks>Checked towns first when an LGA border splits a name.</remarks>
    public Task<Town?> FindAsync(Guid regionId, string searchName, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking()
           .Where(t => t.RegionId == regionId && t.SearchName == searchName)
           .OrderByDescending(t => t.IsVerified)
           .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<(IReadOnlyList<Town> Items, int Total)> GetUnverifiedAsync(int page, int pageSize,
                                                                                 CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking().Where(t => !t.IsVerified);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(t => t.CreatedAt)
                               .Skip((Math.Max(page, 1) - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync(cancellationToken);
        return (items, total);
    }
}
