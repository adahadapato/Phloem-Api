using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Persistence.Repositories;

/// <summary>Delivery zones.</summary>
internal sealed class DeliveryZoneRepository(PhloemDbContext context) : Repository<DeliveryZone>(context), IDeliveryZoneRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<DeliveryZone>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().Where(z => z.Country == country)
                 .OrderBy(z => z.SortOrder).ThenBy(z => z.Name)
                 .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<DeliveryZone>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().OrderBy(z => z.Country).ThenBy(z => z.SortOrder).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> NameExistsAsync(Country country, string name, Guid? exceptId, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(z => z.Country == country && z.Name == name && (exceptId == null || z.Id != exceptId), cancellationToken);
}
