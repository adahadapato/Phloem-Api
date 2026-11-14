using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Interfaces;

/// <summary>Reviews of delivered orders and parcels.</summary>
public interface IReviewRepository : IRepository<Review>
{
    /// <summary>The review of an order, if written (read-only).</summary>
    Task<Review?> GetForOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>The review of a parcel, if written (read-only).</summary>
    Task<Review?> GetForShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default);

    /// <summary>Which of these orders already have a review.</summary>
    Task<IReadOnlySet<Guid>> GetReviewedOrderIdsAsync(IEnumerable<Guid> orderIds, CancellationToken cancellationToken = default);

    /// <summary>Which of these parcels already have a review.</summary>
    Task<IReadOnlySet<Guid>> GetReviewedShipmentIdsAsync(IEnumerable<Guid> shipmentIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Public reviews (published, agreed to show, with a comment), newest first: of one kind and/or one shop (read-only).
    /// </summary>
    Task<IReadOnlyList<Review>> GetPublicAsync(ReviewKind? kind, Guid? vendorId, int take, CancellationToken cancellationToken = default);

    /// <summary>How many public reviews there are, and their average stars, for the same filter.</summary>
    Task<(int Count, double AverageStars)> CountPublicAsync(ReviewKind? kind, Guid? vendorId, CancellationToken cancellationToken = default);

    /// <summary>Admin → Reviews: newest first, optionally one status, in the staff member's countries (read-only).</summary>
    Task<PagedResult<Review>> GetPagedAsync(ReviewStatus? status, IReadOnlyCollection<Country>? coveredCountries,
                                            PageRequest page, CancellationToken cancellationToken = default);
}
