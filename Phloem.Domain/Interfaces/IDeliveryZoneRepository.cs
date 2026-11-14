using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Domain.Interfaces;

/// <summary>Delivery zones.</summary>
public interface IDeliveryZoneRepository : IRepository<DeliveryZone>
{
    /// <summary>A country's zones by sort order (read-only).</summary>
    Task<IReadOnlyList<DeliveryZone>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default);

    /// <summary>All zones (read-only), for names on admin pages.</summary>
    Task<IReadOnlyList<DeliveryZone>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Is the name used by another zone in the country?</summary>
    Task<bool> NameExistsAsync(Country country, string name, Guid? exceptId, CancellationToken cancellationToken = default);
}
