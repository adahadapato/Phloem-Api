using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Persistence.Repositories;

/// <summary><see cref="ICourierRegistrationRepository"/> with EF Core (registrations always come with their documents).</summary>
internal sealed class CourierRegistrationRepository(PhloemDbContext context)
    : Repository<CourierRegistration>(context), ICourierRegistrationRepository
{
    /// <inheritdoc />
    protected override IQueryable<CourierRegistration> WithChildren(IQueryable<CourierRegistration> query) =>
        query.Include(r => r.Documents);

    /// <inheritdoc />
    public Task<CourierRegistration?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        WithChildren(Set).FirstOrDefaultAsync(r => r.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlySet<Guid>> GetApprovedAsync(IReadOnlyCollection<Guid> userIds,
                                                           CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0) return new HashSet<Guid>();
        var ids = userIds.ToList();
        var approved = await Set.AsNoTracking()
                                .Where(r => ids.Contains(r.UserId) && r.Status == CourierRegistrationStatus.Approved)
                                .Select(r => r.UserId)
                                .ToListAsync(cancellationToken);
        return approved.ToHashSet();
    }

    /// <inheritdoc />
    public Task<bool> IsApprovedAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(r => r.UserId == userId && r.Status == CourierRegistrationStatus.Approved, cancellationToken);

    /// <inheritdoc />
    public Task<Guid?> FindOtherUserWithNumberAsync(CourierDocumentType type, string number, Guid exceptUserId,
                                                    CancellationToken cancellationToken = default) =>
        Set.AsNoTracking()
           .Where(r => r.UserId != exceptUserId && r.Documents.Any(d => d.Type == type && d.Number == number))
           .Select(r => (Guid?)r.UserId)
           .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<PagedResult<CourierRegistration>> GetForStaffAsync(CourierRegistrationStatus? status,
                                                                   IReadOnlyCollection<Country>? countries,
                                                                   PageRequest page,
                                                                   CancellationToken cancellationToken = default)
    {
        var wanted = status ?? CourierRegistrationStatus.WaitingForStaff;
        var query = InCountries(countries).Where(r => r.Status == wanted);
        query = wanted == CourierRegistrationStatus.WaitingForStaff
            ? query.OrderBy(r => r.SubmittedAtUtc)
            : query.OrderByDescending(r => r.DecidedAtUtc ?? r.SubmittedAtUtc ?? r.CreatedAt);
        return ToPagedAsync(query, page, cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountWaitingAsync(IReadOnlyCollection<Country>? countries,
                                       CancellationToken cancellationToken = default) =>
        InCountries(countries).CountAsync(r => r.Status == CourierRegistrationStatus.WaitingForStaff, cancellationToken);

    private IQueryable<CourierRegistration> InCountries(IReadOnlyCollection<Country>? countries)
    {
        IQueryable<CourierRegistration> query = Set.AsNoTracking();
        if (countries is not null)
        {
            var covered = countries.ToList();
            query = query.Where(r => covered.Contains(r.Country));
        }
        return query;
    }
}
