using MediatR;
using Phloem.Application.Common.Authorization;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Reviews.Common;
using Phloem.Application.Features.Reviews.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Reviews.Queries;

/// <summary>The order page's "Rate this" card: can the signed-in customer review it, and their review if written.</summary>
/// <param name="OrderNumber">The order.</param>
public sealed record GetOrderReviewStateQuery(string OrderNumber) : IRequest<Result<ReviewStateDto>>;

/// <summary>The parcel page's "Rate this" card (same as <see cref="GetOrderReviewStateQuery"/>).</summary>
/// <param name="TrackingNumber">The parcel.</param>
public sealed record GetParcelReviewStateQuery(string TrackingNumber) : IRequest<Result<ReviewStateDto>>;

/// <summary>
/// "What our customers say": public reviews, newest first. For Home and Send a parcel (no shop) the list stays EMPTY
/// until there are at least <see cref="ReviewRules.MinimumToShow"/> public reviews; a shop page shows any it has.
/// Anyone may call it; cached for 10 minutes.
/// </summary>
/// <param name="Kind">Only order or only parcel reviews; null = both.</param>
/// <param name="VendorId">Only this shop's reviews.</param>
/// <param name="Take">How many (1–20).</param>
[Cacheable(CacheTags.Reviews, Minutes = 10)]
public sealed record GetPublicReviewsQuery(ReviewKind? Kind = null, Guid? VendorId = null, int Take = 6)
    : IRequest<Result<PublicReviewsDto>>;

/// <summary>Admin → Reviews: every review, newest first, optionally one status; in the staff member's countries.</summary>
/// <param name="Status">Only this status; null = all.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">1–100.</param>
public sealed record GetAdminReviewsQuery(ReviewStatus? Status = null, int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<AdminReviewDto>>>;

/// <summary>Handles <see cref="GetOrderReviewStateQuery"/>.</summary>
public sealed class GetOrderReviewStateQueryHandler(
    ICurrentUser currentUser, IOrderRepository orders, IUserProfileRepository profiles, IReviewRepository reviews,
    TimeProvider time)
    : IRequestHandler<GetOrderReviewStateQuery, Result<ReviewStateDto>>
{
    /// <summary>The state; or <see cref="ReviewErrors.NotFound"/> for someone else's order.</summary>
    public async Task<Result<ReviewStateDto>> Handle(GetOrderReviewStateQuery query, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var order = await orders.GetByOrderNumberAsync(query.OrderNumber.Trim(), ct);
        if (order is null || order.CustomerId != userId) return ReviewErrors.NotFound;

        var review = await reviews.GetForOrderAsync(order.Id, ct);
        var profile = await profiles.GetByIdAsync(userId, ct);
        var showAs = ReviewRules.ShowAs(Review.NameFor(profile?.FirstName ?? "", profile?.LastName), $"Order from {order.VendorName}");
        if (review is not null) return new ReviewStateDto(false, null, MyReviewDto.From(review), showAs);

        var why = ReviewRules.WhyNot(order.Status == OrderStatus.Delivered, order.DeliveredAtUtc, time.GetUtcNow().UtcDateTime);
        return new ReviewStateDto(why is null, why, null, showAs);
    }
}

/// <summary>Handles <see cref="GetParcelReviewStateQuery"/>.</summary>
public sealed class GetParcelReviewStateQueryHandler(
    ICurrentUser currentUser, IShipmentRepository shipments, IUserProfileRepository profiles, IReviewRepository reviews,
    TimeProvider time)
    : IRequestHandler<GetParcelReviewStateQuery, Result<ReviewStateDto>>
{
    /// <summary>The state; or <see cref="ReviewErrors.NotFound"/> for someone else's parcel.</summary>
    public async Task<Result<ReviewStateDto>> Handle(GetParcelReviewStateQuery query, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var shipment = await shipments.GetByTrackingNumberAsync(query.TrackingNumber.Trim(), ct);
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (shipment is null || profile is null || shipment.SenderId != userId) return ReviewErrors.NotFound;

        var review = await reviews.GetForShipmentAsync(shipment.Id, ct);
        var showAs = ReviewRules.ShowAs(Review.NameFor(profile.FirstName, profile.LastName),
                                        $"{ReviewRules.FromPlace(shipment, profile)} → {shipment.RecipientCity}");
        if (review is not null) return new ReviewStateDto(false, null, MyReviewDto.From(review), showAs);

        var why = ReviewRules.WhyNot(shipment.Status == ShipmentStatus.Delivered, shipment.DeliveredAtUtc, time.GetUtcNow().UtcDateTime);
        return new ReviewStateDto(why is null, why, null, showAs);
    }
}

/// <summary>Handles <see cref="GetPublicReviewsQuery"/>.</summary>
public sealed class GetPublicReviewsQueryHandler(IReviewRepository reviews)
    : IRequestHandler<GetPublicReviewsQuery, Result<PublicReviewsDto>>
{
    /// <summary>The reviews and a summary (empty for Home / parcels below the minimum).</summary>
    public async Task<Result<PublicReviewsDto>> Handle(GetPublicReviewsQuery query, CancellationToken ct)
    {
        var (count, average) = await reviews.CountPublicAsync(query.Kind, query.VendorId, ct);
        if (count == 0 || (query.VendorId is null && count < ReviewRules.MinimumToShow))
            return new PublicReviewsDto([], count, 0);

        var items = await reviews.GetPublicAsync(query.Kind, query.VendorId, query.Take, ct);
        return new PublicReviewsDto(items.Select(PublicReviewDto.From).ToList(), count, Math.Round(average, 1));
    }
}

/// <summary>Handles <see cref="GetAdminReviewsQuery"/>.</summary>
public sealed class GetAdminReviewsQueryHandler(
    ICurrentUser currentUser, IReviewRepository reviews, IUserProfileRepository profiles, IOrderRepository orders,
    IShipmentRepository shipments)
    : IRequestHandler<GetAdminReviewsQuery, Result<PagedResult<AdminReviewDto>>>
{
    /// <summary>One page, with full author names and order / tracking numbers.</summary>
    public async Task<Result<PagedResult<AdminReviewDto>>> Handle(GetAdminReviewsQuery query, CancellationToken ct)
    {
        var paged = await reviews.GetPagedAsync(query.Status, currentUser.CountryLimit(),
                                                new PageRequest { Page = query.Page, PageSize = query.PageSize }, ct);
        var names = await profiles.GetFullNamesAsync(paged.Items.Select(r => r.AuthorId).Distinct().ToList(), ct);

        var items = new List<AdminReviewDto>();
        foreach (var r in paged.Items)
        {
            var reference = r.OrderId is { } orderId ? (await orders.GetByIdAsync(orderId, ct))?.OrderNumber
                          : r.ShipmentId is { } shipmentId ? (await shipments.GetByIdAsync(shipmentId, ct))?.TrackingNumber
                          : null;
            items.Add(new AdminReviewDto(r.Id, r.Kind, reference ?? "—", names.GetValueOrDefault(r.AuthorId, r.DisplayName),
                                         r.DisplayName, r.PlaceText, r.Country, r.Stars, r.Comment, r.ShowPublicly,
                                         r.Status, r.StaffNote, r.CreatedAt));
        }

        return new PagedResult<AdminReviewDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }
}
