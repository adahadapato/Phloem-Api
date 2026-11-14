using System.Net;
using MediatR;
using Microsoft.Extensions.Logging;
using Phloem.Application.Common.Authorization;
using Phloem.Application.Features.Reviews.Common;
using Phloem.Application.Features.Reviews.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Reviews.Commands;

/// <summary>Handles <see cref="ReviewOrderCommand"/>.</summary>
public sealed class ReviewOrderCommandHandler(
    ICurrentUser currentUser,
    IOrderRepository orders,
    IUserProfileRepository profiles,
    IVendorRepository vendors,
    IReviewRepository reviews,
    IModerationCheckRepository checks,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<ReviewOrderCommand, Result<MyReviewDto>>
{
    /// <summary>
    /// Saves the review, adds the stars to the shop's rating, and queues the comment for the AI check.
    /// </summary>
    /// <returns>The review; or <see cref="ReviewErrors.NotFound"/>, <see cref="ReviewErrors.NotDelivered"/>,
    /// <see cref="ReviewErrors.TooLate"/>, <see cref="ReviewErrors.AlreadyReviewed"/>.</returns>
    public async Task<Result<MyReviewDto>> Handle(ReviewOrderCommand command, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var order = await orders.GetByOrderNumberAsync(command.OrderNumber.Trim(), ct);
        var author = await profiles.GetByIdAsync(userId, ct);
        if (order is null || author is null || order.CustomerId != userId) return ReviewErrors.NotFound;
        if (await reviews.GetForOrderAsync(order.Id, ct) is not null) return ReviewErrors.AlreadyReviewed;

        var written = Review.ForOrder(order, author, command.Stars, command.Comment, command.ShowPublicly,
                                      time.GetUtcNow().UtcDateTime);
        if (written.IsFailure) return written.Error;
        var review = written.Value;

        reviews.Add(review);
        if (await vendors.GetByIdAsync(order.VendorId, ct) is { } shop) shop.AddRating(review.Stars);
        if (review.Comment is not null)
            checks.Add(ModerationCheck.Queue(ModerationKind.Review, review.Id,
                ReviewRules.ModerationText(review, $"food order from {order.VendorName}"), review.Country));

        order.MarkReviewInvited(time.GetUtcNow().UtcDateTime);   // no invitation email after reviewing
        await unitOfWork.SaveChangesAsync(ct);
        return MyReviewDto.From(review);
    }
}

/// <summary>Handles <see cref="ReviewParcelCommand"/>.</summary>
public sealed class ReviewParcelCommandHandler(
    ICurrentUser currentUser,
    IShipmentRepository shipments,
    IUserProfileRepository profiles,
    IReviewRepository reviews,
    IModerationCheckRepository checks,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<ReviewParcelCommand, Result<MyReviewDto>>
{
    /// <summary>Saves the review and queues the comment for the AI check.</summary>
    /// <returns>The review; or <see cref="ReviewErrors.NotFound"/>, <see cref="ReviewErrors.NotDelivered"/>,
    /// <see cref="ReviewErrors.TooLate"/>, <see cref="ReviewErrors.AlreadyReviewed"/>.</returns>
    public async Task<Result<MyReviewDto>> Handle(ReviewParcelCommand command, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var shipment = await shipments.GetByTrackingNumberAsync(command.TrackingNumber.Trim(), ct);
        var author = await profiles.GetByIdAsync(userId, ct);
        if (shipment is null || author is null || shipment.SenderId != userId) return ReviewErrors.NotFound;
        if (await reviews.GetForShipmentAsync(shipment.Id, ct) is not null) return ReviewErrors.AlreadyReviewed;

        var written = Review.ForParcel(shipment, author, ReviewRules.FromPlace(shipment, author), command.Stars,
                                       command.Comment, command.ShowPublicly, time.GetUtcNow().UtcDateTime);
        if (written.IsFailure) return written.Error;
        var review = written.Value;

        reviews.Add(review);
        if (review.Comment is not null)
            checks.Add(ModerationCheck.Queue(ModerationKind.Review, review.Id,
                ReviewRules.ModerationText(review, "parcel"), review.Country));

        shipment.MarkReviewInvited(time.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(ct);
        return MyReviewDto.From(review);
    }
}

/// <summary>Handles <see cref="HideReviewCommand"/>.</summary>
public sealed class HideReviewCommandHandler(
    ICurrentUser currentUser,
    IReviewRepository reviews,
    IStaffAuditRepository audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<HideReviewCommand, Result>
{
    /// <summary>Success; or <see cref="ReviewErrors.ReviewNotFound"/>, <see cref="ReviewErrors.InvalidChange"/>.</summary>
    public async Task<Result> Handle(HideReviewCommand command, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var review = await reviews.GetByIdAsync(command.Id, ct);
        if (review is null || !currentUser.CoversCountry(review.Country)) return ReviewErrors.ReviewNotFound;

        var hidden = review.Hide(command.Note);
        if (hidden.IsFailure) return hidden;

        audit.Add(StaffAuditEntry.Create(staffId, StaffAction.ReviewHidden,
                                         $"Review by {review.DisplayName} · {review.PlaceText}", review.Country, command.Note));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}

/// <summary>Handles <see cref="ShowReviewCommand"/>.</summary>
public sealed class ShowReviewCommandHandler(
    ICurrentUser currentUser,
    IReviewRepository reviews,
    IStaffAuditRepository audit,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<ShowReviewCommand, Result>
{
    /// <summary>Success; or <see cref="ReviewErrors.ReviewNotFound"/>, <see cref="ReviewErrors.InvalidChange"/>.</summary>
    public async Task<Result> Handle(ShowReviewCommand command, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var review = await reviews.GetByIdAsync(command.Id, ct);
        if (review is null || !currentUser.CoversCountry(review.Country)) return ReviewErrors.ReviewNotFound;

        var shown = review.Show(time.GetUtcNow().UtcDateTime);
        if (shown.IsFailure) return shown;

        audit.Add(StaffAuditEntry.Create(staffId, StaffAction.ReviewShown,
                                         $"Review by {review.DisplayName} · {review.PlaceText}", review.Country, null));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}

/// <summary>Handles <see cref="SendReviewInvitationsCommand"/>.</summary>
/// <remarks>
/// Each order and parcel is invited once (marked even when the person doesn't want emails, so it isn't looked at
/// again). Respects "Order updates". Already reviewed → no email.
/// </remarks>
public sealed class SendReviewInvitationsCommandHandler(
    IOrderRepository orders,
    IShipmentRepository shipments,
    IReviewRepository reviews,
    IUserProfileRepository profiles,
    IAccountService accounts,
    IEmailSender email,
    ISiteAddresses site,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    ILogger<SendReviewInvitationsCommandHandler> logger)
    : IRequestHandler<SendReviewInvitationsCommand, Result<int>>
{
    /// <summary>Wait this long after delivery (the food has been eaten, the box unpacked).</summary>
    public static readonly TimeSpan Delay = TimeSpan.FromHours(3);

    /// <summary>Don't invite for anything delivered longer ago than this (e.g. right after this feature goes live).</summary>
    public static readonly TimeSpan MaxAge = TimeSpan.FromDays(14);

    private const int BatchSize = 50;

    /// <returns>How many emails were sent.</returns>
    public async Task<Result<int>> Handle(SendReviewInvitationsCommand command, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var sent = 0;

        var dueOrders = await orders.GetToInviteForReviewAsync(now - MaxAge, now - Delay, BatchSize, ct);
        var reviewedOrders = await reviews.GetReviewedOrderIdsAsync(dueOrders.Select(o => o.Id), ct);
        foreach (var order in dueOrders)
        {
            order.MarkReviewInvited(now);
            if (reviewedOrders.Contains(order.Id)) continue;
            var link = $"{site.Website}/orders/{Uri.EscapeDataString(order.OrderNumber)}?review=1";
            if (await SendAsync(order.CustomerId, $"How was your order from {order.VendorName}?",
                    $"<p>Your order <b>{WebUtility.HtmlEncode(order.OrderNumber)}</b> from " +
                    $"<b>{WebUtility.HtmlEncode(order.VendorName)}</b> was delivered. How was it?</p>", link, ct))
                sent++;
        }

        var dueParcels = await shipments.GetToInviteForReviewAsync(now - MaxAge, now - Delay, BatchSize, ct);
        var reviewedParcels = await reviews.GetReviewedShipmentIdsAsync(dueParcels.Select(s => s.Id), ct);
        foreach (var parcel in dueParcels)
        {
            parcel.MarkReviewInvited(now);
            if (reviewedParcels.Contains(parcel.Id)) continue;
            var link = $"{site.Website}/shipments/{Uri.EscapeDataString(parcel.TrackingNumber)}?review=1";
            if (await SendAsync(parcel.SenderId, "How did we do with your parcel?",
                    $"<p>Your parcel <b>{WebUtility.HtmlEncode(parcel.TrackingNumber)}</b> was delivered to " +
                    $"{WebUtility.HtmlEncode(parcel.RecipientName)}. How did we do?</p>", link, ct))
                sent++;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return sent;
    }

    private async Task<bool> SendAsync(Guid userId, string subject, string intro, string link, CancellationToken ct)
    {
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (profile is null || !profile.NotifyOrderUpdates) return false;
        var contact = await accounts.GetContactAsync(userId, ct);
        if (contact.IsFailure) return false;

        try
        {
            await email.SendAsync(contact.Value.Email, subject,
                intro +
                "<p>Tap a star to rate it. It takes ten seconds and helps other customers (and the cooks!).</p>" +
                $"<p><a href=\"{WebUtility.HtmlEncode(link)}\">Leave a review</a></p>" +
                "<p style=\"color:#666\">You can switch these emails off in your account's notification settings.</p>",
                EmailReplyTo.Support, ct);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Couldn't send a review invitation to {UserId}.", userId);
            return false;
        }
    }
}
