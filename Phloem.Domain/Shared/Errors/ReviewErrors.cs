namespace Phloem.Domain.Shared.Errors;

/// <summary>Errors about reviews.</summary>
public static class ReviewErrors
{
    /// <summary>The order or parcel isn't the author's (answered as not found, like other ownership checks).</summary>
    public static readonly Error NotFound = Error.NotFound(
        "Review.NotFound", "That order or parcel wasn't found.");

    /// <summary>Only delivered orders and parcels can be reviewed.</summary>
    public static readonly Error NotDelivered = Error.Validation(
        "Review.NotDelivered", "You can leave a review once it has been delivered.");

    /// <summary>Reviews are open for a limited time after delivery.</summary>
    public static readonly Error TooLate = Error.Validation(
        "Review.TooLate", $"Reviews can be left up to {Entities.Review.DaysToReview} days after delivery.");

    /// <summary>One review per order or parcel.</summary>
    public static readonly Error AlreadyReviewed = Error.Conflict(
        "Review.AlreadyReviewed", "You've already reviewed this. Thank you!");

    /// <summary>No such review (admin).</summary>
    public static readonly Error ReviewNotFound = Error.NotFound(
        "Review.ReviewNotFound", "That review wasn't found.");

    /// <summary>Only a published review can be hidden; only a hidden one shown again.</summary>
    public static readonly Error InvalidChange = Error.Conflict(
        "Review.InvalidChange", "That review can't be changed like that now.");
}
