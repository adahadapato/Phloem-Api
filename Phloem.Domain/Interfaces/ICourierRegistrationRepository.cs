using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Interfaces;

/// <summary>Courier registrations (with their documents).</summary>
public interface ICourierRegistrationRepository : IRepository<CourierRegistration>
{
    /// <summary>A person's registration with its documents (tracked), or null.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<CourierRegistration?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Which of these people have an APPROVED registration (the courier pickers and checks).</summary>
    /// <param name="userIds">The candidates.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<IReadOnlySet<Guid>> GetApprovedAsync(IReadOnlyCollection<Guid> userIds,
                                              CancellationToken cancellationToken = default);

    /// <summary>True when the person's registration is approved.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<bool> IsApprovedAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Another person who gave the same ID / licence number, or null.</summary>
    /// <param name="type">The document.</param>
    /// <param name="number">Tidied number.</param>
    /// <param name="exceptUserId">The person giving it.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<Guid?> FindOtherUserWithNumberAsync(CourierDocumentType type, string number, Guid exceptUserId,
                                             CancellationToken cancellationToken = default);

    /// <summary>Admin → Couriers: registrations with a status (waiting: oldest first; others: newest first), read-only,
    /// with documents.</summary>
    /// <param name="status">The status (default waiting).</param>
    /// <param name="countries">Only these countries; null = all.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<PagedResult<CourierRegistration>> GetForStaffAsync(CourierRegistrationStatus? status,
                                                            IReadOnlyCollection<Country>? countries,
                                                            PageRequest page,
                                                            CancellationToken cancellationToken = default);

    /// <summary>How many wait for staff.</summary>
    /// <param name="countries">Only these countries; null = all.</param>
    /// <param name="cancellationToken">Stops the query.</param>
    Task<int> CountWaitingAsync(IReadOnlyCollection<Country>? countries, CancellationToken cancellationToken = default);
}
