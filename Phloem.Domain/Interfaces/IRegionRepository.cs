using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Domain.Interfaces;

/// <summary>States / regions (seeded).</summary>
public interface IRegionRepository : IRepository<Region>
{
    /// <summary>A country's states / regions, A–Z (read-only).</summary>
    Task<IReadOnlyList<Region>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default);

    /// <summary>A country's states / regions, tracked for changes (Admin → Zones).</summary>
    Task<IReadOnlyList<Region>> GetByCountryForUpdateAsync(Country country, CancellationToken cancellationToken = default);

    /// <summary>How many regions are in a zone.</summary>
    Task<int> CountInZoneAsync(Guid deliveryZoneId, CancellationToken cancellationToken = default);

    /// <summary>Does this country have a location list? (Nigeria yes, the UK no.)</summary>
    Task<bool> CountryHasRegionsAsync(Country country, CancellationToken cancellationToken = default);
}
