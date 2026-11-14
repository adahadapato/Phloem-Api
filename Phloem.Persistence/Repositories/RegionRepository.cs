using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Persistence.Repositories;

/// <summary>States / regions.</summary>
internal sealed class RegionRepository(PhloemDbContext context) : Repository<Region>(context), IRegionRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Region>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().Where(r => r.Country == country).OrderBy(r => r.Name).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Region>> GetByCountryForUpdateAsync(Country country, CancellationToken cancellationToken = default) =>
        await Set.Where(r => r.Country == country).OrderBy(r => r.Name).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<int> CountInZoneAsync(Guid deliveryZoneId, CancellationToken cancellationToken = default) =>
        Set.CountAsync(r => r.DeliveryZoneId == deliveryZoneId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> CountryHasRegionsAsync(Country country, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(r => r.Country == country, cancellationToken);
}
