using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Entities;

/// <summary>
/// A customer's review of a DELIVERED food order (rates the shop) or a sender's review of a DELIVERED parcel: 1–5
/// stars and an optional short comment. One per order / parcel, within <see cref="DaysToReview"/> days of delivery.
/// </summary>
/// <remarks>
/// <para><b>Stars count at once</b> (the shop's rating for orders). <b>Comments</b> are checked by the AI first: clean
/// ones are published straight away, doubtful ones (or when the AI can't check) wait for staff on Admin → Moderation
/// (user's decision, 14 Nov 2026). Staff can hide a published review later.</para>
/// <para><b>Shown publicly</b> only when the author ticked <see cref="ShowPublicly"/>, and only as
/// <see cref="DisplayName"/> ("Chioma A.") and <see cref="PlaceText"/> ("Manchester → Lagos"): never an address,
/// phone or what was sent. Both are snapshots taken when the review is written.</para>
/// </remarks>
public class Review : Entity<Guid>
{
    /// <summary>Longest comment.</summary>
    public const int CommentMaxLength = 500;

    /// <summary>Longest display name ("Chioma A.").</summary>
    public const int DisplayNameMaxLength = 60;

    /// <summary>Longest place text ("Manchester → Lagos").</summary>
    public const int PlaceTextMaxLength = 150;

    /// <summary>Longest staff note.</summary>
    public const int StaffNoteMaxLength = 300;

    /// <summary>How long after delivery a review can be written.</summary>
    public const int DaysToReview = 60;

    /// <summary>Required by EF Core.</summary>
    protected Review() { }

    private Review(Guid id) : base(id) { }

    /// <summary>Order or parcel.</summary>
    public ReviewKind Kind { get; private set; }

    /// <summary>The order (order reviews).</summary>
    public Guid? OrderId { get; private set; }

    /// <summary>The parcel (parcel reviews).</summary>
    public Guid? ShipmentId { get; private set; }

    /// <summary>The shop (order reviews), for its page and rating.</summary>
    public Guid? VendorId { get; private set; }

    /// <summary>Who wrote it (the customer or sender).</summary>
    public Guid AuthorId { get; private set; }

    /// <summary>The country it belongs to (order's country; parcel's origin), for staff who cover countries.</summary>
    public Country Country { get; private set; }

    /// <summary>1–5.</summary>
    public int Stars { get; private set; }

    /// <summary>The comment, or null for stars only.</summary>
    public string? Comment { get; private set; }

    /// <summary>The author agreed to show it on Phloem (name as <see cref="DisplayName"/>).</summary>
    public bool ShowPublicly { get; private set; }

    /// <summary>"Chioma A.": first name + initial (snapshot).</summary>
    public string DisplayName { get; private set; } = string.Empty;

    /// <summary>"Manchester → Lagos" (parcels) or "Order from Mama's Kitchen" (orders), snapshot.</summary>
    public string PlaceText { get; private set; } = string.Empty;

    /// <summary>Where the comment is.</summary>
    public ReviewStatus Status { get; private set; }

    /// <summary>Why staff rejected or hid it.</summary>
    public string? StaffNote { get; private set; }

    /// <summary>When it went live (UTC).</summary>
    public DateTime? PublishedAtUtc { get; private set; }

    /// <summary>Can appear on Home, Send a parcel and the shop page.</summary>
    public bool IsPublic => Status == ReviewStatus.Published && ShowPublicly && Comment is not null;

    // ═════════════════════════════ Writing ═════════════════════════════

    /// <summary>A customer reviews their delivered order (the caller adds the stars to the shop's rating).</summary>
    /// <param name="order">The order.</param>
    /// <param name="author">The signed-in customer.</param>
    /// <param name="stars">1–5.</param>
    /// <param name="comment">Optional, up to <see cref="CommentMaxLength"/>.</param>
    /// <param name="showPublicly">"Show my review on Phloem".</param>
    /// <param name="utcNow">The current time.</param>
    /// <returns>The review; or <see cref="ReviewErrors.NotFound"/>, <see cref="ReviewErrors.NotDelivered"/>,
    /// <see cref="ReviewErrors.TooLate"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Stars outside 1–5 or comment too long.</exception>
    public static Result<Review> ForOrder(Order order, UserProfile author, int stars, string? comment, bool showPublicly,
                                          DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(author);
        if (order.CustomerId != author.Id) return ReviewErrors.NotFound;
        var open = CheckOpen(order.Status == OrderStatus.Delivered, order.DeliveredAtUtc, utcNow);
        if (open.IsFailure) return open.Error;

        var review = Create(ReviewKind.Order, author, stars, comment, showPublicly, order.DeliveryCountry,
                            $"Order from {order.VendorName}", utcNow);
        review.OrderId = order.Id;
        review.VendorId = order.VendorId;
        return review;
    }

    /// <summary>A sender reviews their delivered parcel.</summary>
    /// <param name="shipment">The parcel.</param>
    /// <param name="author">The signed-in sender.</param>
    /// <param name="fromPlace">Where it came from, e.g. "Manchester" (pickup city, else the sender's home city).</param>
    /// <param name="stars">1–5.</param>
    /// <param name="comment">Optional, up to <see cref="CommentMaxLength"/>.</param>
    /// <param name="showPublicly">"Show my review on Phloem".</param>
    /// <param name="utcNow">The current time.</param>
    /// <returns>The review; or <see cref="ReviewErrors.NotFound"/>, <see cref="ReviewErrors.NotDelivered"/>,
    /// <see cref="ReviewErrors.TooLate"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Stars outside 1–5 or comment too long.</exception>
    public static Result<Review> ForParcel(Shipment shipment, UserProfile author, string fromPlace, int stars,
                                           string? comment, bool showPublicly, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(author);
        if (shipment.SenderId != author.Id) return ReviewErrors.NotFound;
        var open = CheckOpen(shipment.Status == ShipmentStatus.Delivered, shipment.DeliveredAtUtc, utcNow);
        if (open.IsFailure) return open.Error;

        var from = string.IsNullOrWhiteSpace(fromPlace) ? shipment.FromCountry.ToString() : fromPlace.Trim();
        var review = Create(ReviewKind.Parcel, author, stars, comment, showPublicly, shipment.FromCountry,
                            $"{from} → {shipment.RecipientCity}", utcNow);
        review.ShipmentId = shipment.Id;
        return review;
    }

    private static Result CheckOpen(bool delivered, DateTime? deliveredAt, DateTime utcNow)
    {
        if (!delivered || deliveredAt is null) return ReviewErrors.NotDelivered;
        if (utcNow - deliveredAt.Value > TimeSpan.FromDays(DaysToReview)) return ReviewErrors.TooLate;
        return Result.Success();
    }

    private static Review Create(ReviewKind kind, UserProfile author, int stars, string? comment, bool showPublicly,
                                 Country country, string place, DateTime utcNow)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(stars, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(stars, 5);
        var text = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (text is not null) ArgumentOutOfRangeException.ThrowIfGreaterThan(text.Length, CommentMaxLength, nameof(comment));

        var review = new Review(Guid.CreateVersion7())
        {
            Kind = kind,
            AuthorId = author.Id,
            Country = country,
            Stars = stars,
            Comment = text,
            ShowPublicly = showPublicly,
            DisplayName = Cut(NameFor(author.FirstName, author.LastName), DisplayNameMaxLength),
            PlaceText = Cut(place, PlaceTextMaxLength),
            Status = text is null ? ReviewStatus.Published : ReviewStatus.Checking
        };
        if (text is null) review.PublishedAtUtc = utcNow;   // stars only: nothing to check
        return review;
    }

    // ═════════════════════════════ Checking and staff ═════════════════════════════

    /// <summary>The AI passed the comment (or staff approved it): it goes live.</summary>
    public void Publish(DateTime utcNow)
    {
        if (Status is ReviewStatus.Published or ReviewStatus.Hidden) return;
        Status = ReviewStatus.Published;
        PublishedAtUtc ??= utcNow;
        StaffNote = null;
    }

    /// <summary>The AI wasn't happy or couldn't check: staff decide on Admin → Moderation.</summary>
    public void SendToStaff()
    {
        if (Status == ReviewStatus.Checking) Status = ReviewStatus.WaitingForStaff;
    }

    /// <summary>Staff turned the comment down (it is never shown; the stars still count).</summary>
    public void Reject(string note)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(note);
        Status = ReviewStatus.Rejected;
        StaffNote = Cut(note.Trim(), StaffNoteMaxLength);
    }

    /// <summary>Admin → Reviews: takes a published review down.</summary>
    /// <returns>Success; or <see cref="ReviewErrors.InvalidChange"/>.</returns>
    public Result Hide(string note)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(note);
        if (Status != ReviewStatus.Published) return ReviewErrors.InvalidChange;
        Status = ReviewStatus.Hidden;
        StaffNote = Cut(note.Trim(), StaffNoteMaxLength);
        return Result.Success();
    }

    /// <summary>Admin → Reviews: puts a hidden (or earlier rejected) review back up.</summary>
    /// <returns>Success; or <see cref="ReviewErrors.InvalidChange"/>.</returns>
    public Result Show(DateTime utcNow)
    {
        if (Status is not (ReviewStatus.Hidden or ReviewStatus.Rejected)) return ReviewErrors.InvalidChange;
        Status = ReviewStatus.Published;
        PublishedAtUtc ??= utcNow;
        StaffNote = null;
        return Result.Success();
    }

    /// <summary>"Chioma Adeyemi" → "Chioma A."; a missing last name → just the first name.</summary>
    public static string NameFor(string firstName, string? lastName)
    {
        var first = (firstName ?? string.Empty).Trim();
        var last = (lastName ?? string.Empty).Trim();
        if (first.Length == 0) first = "A customer";
        else first = char.ToUpperInvariant(first[0]) + first[1..];   // "chioma" typed at sign-up → "Chioma"
        return last.Length == 0 ? first : $"{first} {char.ToUpperInvariant(last[0])}.";
    }

    private static string Cut(string text, int max) => text.Length <= max ? text : text[..max];
}
