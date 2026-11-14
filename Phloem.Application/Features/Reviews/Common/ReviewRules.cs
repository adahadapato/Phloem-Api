using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Reviews.Common;

/// <summary>Shared review rules for the handlers.</summary>
public static class ReviewRules
{
    /// <summary>"What our customers say" on Home / Send a parcel stays hidden until there are this many public reviews.</summary>
    public const int MinimumToShow = 3;

    /// <summary>The text the AI checks: the stars, the comment and what it's about.</summary>
    public static string ModerationText(Review review, string about) =>
        $"{review.Stars} stars · {about}\n{review.Comment}";

    /// <summary>"Chioma A. · Manchester → Lagos": how the review would show publicly.</summary>
    public static string ShowAs(string displayName, string place) => $"{displayName} · {place}";

    /// <summary>Why the Rate card isn't offered (null when it is).</summary>
    public static string? WhyNot(bool delivered, DateTime? deliveredAt, DateTime utcNow) =>
        !delivered || deliveredAt is null ? "You can leave a review once it has been delivered."
        : utcNow - deliveredAt.Value > TimeSpan.FromDays(Review.DaysToReview) ? $"Reviews can be left up to {Review.DaysToReview} days after delivery."
        : null;

    /// <summary>Where a parcel came from, for "Manchester → Lagos": pickup city, else the sender's home city.</summary>
    public static string FromPlace(Shipment s, UserProfile sender) =>
        s.PickupCity ?? sender.ResidentialAddress?.City ?? (s.FromCountry == Country.UnitedKingdom ? "United Kingdom" : s.FromCountry.ToString());
}
