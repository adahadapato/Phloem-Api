using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Interfaces;

/// <summary>"This isn't my courier" alerts.</summary>
public interface ICourierConcernRepository : IRepository<CourierConcern>
{
    /// <summary>Alerts, open ones oldest first (or closed ones newest first), read-only.</summary>
    /// <param name="open">True = still open.</param>
    /// <param name="countries">Only these countries; null = all.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<PagedResult<CourierConcern>> GetForStaffAsync(bool open, IReadOnlyCollection<Country>? countries,
                                                       PageRequest page, CancellationToken cancellationToken = default);

    /// <summary>How many are open.</summary>
    Task<int> CountOpenAsync(IReadOnlyCollection<Country>? countries, CancellationToken cancellationToken = default);
}
