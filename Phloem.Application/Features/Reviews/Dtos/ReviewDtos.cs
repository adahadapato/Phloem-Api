using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Reviews.Dtos;

/// <summary>The customer's own review, as shown in the Rate card after sending it.</summary>
/// <param name="Stars">1–5.</param>
/// <param name="Comment">The comment, or null.</param>
/// <param name="ShowPublicly">Agreed to show it on Phloem.</param>
/// <param name="Status">Checking / Published / WaitingForStaff / Rejected / Hidden.</param>
/// <param name="DisplayName">How it shows publicly, e.g. "Chioma A.".</param>
/// <param name="PlaceText">e.g. "Manchester → Lagos".</param>
/// <param name="WrittenAt">When it was written (UTC).</param>
public sealed record MyReviewDto(int Stars, string? Comment, bool ShowPublicly, ReviewStatus Status, string DisplayName,
                                 string PlaceText, DateTime WrittenAt)
{
    /// <summary>Maps a review.</summary>
    public static MyReviewDto From(Review r) =>
        new(r.Stars, r.Comment, r.ShowPublicly, r.Status, r.DisplayName, r.PlaceText, r.CreatedAt);
}

/// <summary>"Rate this" for one order or parcel: can it be reviewed, and the review if written.</summary>
/// <param name="CanReview">True: show the Rate card.</param>
/// <param name="Reason">Why not, when it can't (not delivered yet, too late); null otherwise.</param>
/// <param name="Review">The review already written, or null.</param>
/// <param name="ShowAs">How the name would show publicly, e.g. "Chioma A. · Manchester → Lagos".</param>
public sealed record ReviewStateDto(bool CanReview, string? Reason, MyReviewDto? Review, string ShowAs);

/// <summary>One review on Home, Send a parcel or a shop page.</summary>
/// <param name="Stars">1–5.</param>
/// <param name="Comment">The comment.</param>
/// <param name="DisplayName">"Chioma A.".</param>
/// <param name="PlaceText">"Manchester → Lagos" or "Order from Mama's Kitchen".</param>
/// <param name="Kind">Order or parcel.</param>
/// <param name="PublishedAt">When it went live (UTC).</param>
public sealed record PublicReviewDto(int Stars, string Comment, string DisplayName, string PlaceText, ReviewKind Kind,
                                     DateTime PublishedAt)
{
    /// <summary>Maps a public review.</summary>
    public static PublicReviewDto From(Review r) =>
        new(r.Stars, r.Comment!, r.DisplayName, r.PlaceText, r.Kind, r.PublishedAtUtc ?? r.CreatedAt);
}

/// <summary>"What our customers say": the reviews and a summary. Empty when there aren't enough to show yet.</summary>
/// <param name="Items">Newest first.</param>
/// <param name="Count">How many public reviews there are.</param>
/// <param name="AverageStars">Their average, 1 decimal.</param>
public sealed record PublicReviewsDto(IReadOnlyList<PublicReviewDto> Items, int Count, double AverageStars);

/// <summary>Admin → Reviews: one review with what staff need.</summary>
/// <param name="Id">The review.</param>
/// <param name="Kind">Order or parcel.</param>
/// <param name="Reference">Order number or tracking number.</param>
/// <param name="AuthorName">Full name (staff only).</param>
/// <param name="DisplayName">How it shows publicly.</param>
/// <param name="PlaceText">e.g. "Manchester → Lagos".</param>
/// <param name="Country">The country it belongs to.</param>
/// <param name="Stars">1–5.</param>
/// <param name="Comment">The comment, or null.</param>
/// <param name="ShowPublicly">The customer agreed to show it.</param>
/// <param name="Status">Its status.</param>
/// <param name="StaffNote">Why it was rejected or hidden.</param>
/// <param name="WrittenAt">When (UTC).</param>
public sealed record AdminReviewDto(Guid Id, ReviewKind Kind, string Reference, string AuthorName, string DisplayName,
                                    string PlaceText, Country Country, int Stars, string? Comment, bool ShowPublicly,
                                    ReviewStatus Status, string? StaffNote, DateTime WrittenAt);
