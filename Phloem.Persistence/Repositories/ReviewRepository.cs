using Microsoft.EntityFrameworkCore;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Results;

namespace Phloem.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IReviewRepository"/>.</summary>
/// <remarks>"Public" = published, the author agreed to show it, and it has a comment (same as <see cref="Review.IsPublic"/>,
/// written out because EF can't translate a C# property).</remarks>
internal sealed class ReviewRepository(PhloemDbContext context) : Repository<Review>(context), IReviewRepository
{
    /// <inheritdoc />
    public Task<Review?> GetForOrderAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(r => r.OrderId == orderId, cancellationToken);

    /// <inheritdoc />
    public Task<Review?> GetForShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(r => r.ShipmentId == shipmentId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlySet<Guid>> GetReviewedOrderIdsAsync(IEnumerable<Guid> orderIds,
                                                                   CancellationToken cancellationToken = default)
    {
        var ids = orderIds.ToList();
        if (ids.Count == 0) return new HashSet<Guid>();
        var found = await Set.AsNoTracking().Where(r => r.OrderId != null && ids.Contains(r.OrderId.Value))
                             .Select(r => r.OrderId!.Value).ToListAsync(cancellationToken);
        return found.ToHashSet();
    }

    /// <inheritdoc />
    public async Task<IReadOnlySet<Guid>> GetReviewedShipmentIdsAsync(IEnumerable<Guid> shipmentIds,
                                                                      CancellationToken cancellationToken = default)
    {
        var ids = shipmentIds.ToList();
        if (ids.Count == 0) return new HashSet<Guid>();
        var found = await Set.AsNoTracking().Where(r => r.ShipmentId != null && ids.Contains(r.ShipmentId.Value))
                             .Select(r => r.ShipmentId!.Value).ToListAsync(cancellationToken);
        return found.ToHashSet();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Review>> GetPublicAsync(ReviewKind? kind, Guid? vendorId, int take,
                                                           CancellationToken cancellationToken = default) =>
        await Public(kind, vendorId).OrderByDescending(r => r.PublishedAtUtc).Take(take).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<(int Count, double AverageStars)> CountPublicAsync(ReviewKind? kind, Guid? vendorId,
                                                                        CancellationToken cancellationToken = default)
    {
        var summary = await Public(kind, vendorId)
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.Count(), Average = g.Average(r => (double)r.Stars) })
            .FirstOrDefaultAsync(cancellationToken);
        return summary is null ? (0, 0) : (summary.Count, summary.Average);
    }

    /// <inheritdoc />
    public Task<PagedResult<Review>> GetPagedAsync(ReviewStatus? status, IReadOnlyCollection<Country>? coveredCountries,
                                                   PageRequest page, CancellationToken cancellationToken = default)
    {
        IQueryable<Review> query = Set.AsNoTracking();
        if (coveredCountries is not null)
        {
            var covered = coveredCountries.ToList();
            query = query.Where(r => covered.Contains(r.Country));
        }
        if (status is { } s) query = query.Where(r => r.Status == s);
        return ToPagedAsync(query.OrderByDescending(r => r.CreatedAt), page, cancellationToken);
    }

    private IQueryable<Review> Public(ReviewKind? kind, Guid? vendorId)
    {
        var query = Set.AsNoTracking()
                       .Where(r => r.Status == ReviewStatus.Published && r.ShowPublicly && r.Comment != null);
        if (kind is { } k) query = query.Where(r => r.Kind == k);
        if (vendorId is { } v) query = query.Where(r => r.VendorId == v);
        return query;
    }
}
