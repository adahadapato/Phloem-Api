using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Domain.Interfaces;

/// <summary>Known towns / areas.</summary>
public interface ITownRepository : IRepository<Town>
{
    /// <summary>
    /// Towns in a country whose <see cref="Town.SearchName"/> starts with or contains <paramref name="searchName"/>
    /// (already normalised), optionally inside one region; starts-with first, then A–Z (read-only).
    /// </summary>
    Task<IReadOnlyList<Town>> SearchAsync(Country country, string searchName, Guid? regionId, int take,
                                          CancellationToken cancellationToken = default);

    /// <summary>All of a country's town names (read-only), for typo-tolerant matching in memory (a few thousand rows).</summary>
    Task<IReadOnlyList<Town>> GetByCountryAsync(Country country, CancellationToken cancellationToken = default);

    /// <summary>The town with exactly this search name in this region, if known.</summary>
    Task<Town?> FindAsync(Guid regionId, string searchName, CancellationToken cancellationToken = default);

    /// <summary>Admin → Towns: AI-suggested towns not checked yet, newest first, paged (read-only).</summary>
    Task<(IReadOnlyList<Town> Items, int Total)> GetUnverifiedAsync(int page, int pageSize,
                                                                    CancellationToken cancellationToken = default);
}
