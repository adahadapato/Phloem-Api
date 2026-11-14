using FluentValidation;
using Phloem.Application.Features.Reviews.Commands;
using Phloem.Application.Features.Reviews.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Reviews.Validators;

/// <summary>Input checks for <see cref="ReviewOrderCommand"/>.</summary>
public sealed class ReviewOrderCommandValidator : AbstractValidator<ReviewOrderCommand>
{
    /// <summary>An order, 1–5 stars, a comment within the limit.</summary>
    public ReviewOrderCommandValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Stars).InclusiveBetween(1, 5).WithMessage("Please choose 1 to 5 stars.");
        RuleFor(x => x.Comment).MaximumLength(Review.CommentMaxLength);
    }
}

/// <summary>Input checks for <see cref="ReviewParcelCommand"/>.</summary>
public sealed class ReviewParcelCommandValidator : AbstractValidator<ReviewParcelCommand>
{
    /// <summary>A parcel, 1–5 stars, a comment within the limit.</summary>
    public ReviewParcelCommandValidator()
    {
        RuleFor(x => x.TrackingNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Stars).InclusiveBetween(1, 5).WithMessage("Please choose 1 to 5 stars.");
        RuleFor(x => x.Comment).MaximumLength(Review.CommentMaxLength);
    }
}

/// <summary>Input checks for <see cref="HideReviewCommand"/>.</summary>
public sealed class HideReviewCommandValidator : AbstractValidator<HideReviewCommand>
{
    /// <summary>A review and a reason.</summary>
    public HideReviewCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Note).NotEmpty().WithMessage("Please say why it's being hidden.").MaximumLength(Review.StaffNoteMaxLength);
    }
}

/// <summary>Input checks for <see cref="GetPublicReviewsQuery"/>.</summary>
public sealed class GetPublicReviewsQueryValidator : AbstractValidator<GetPublicReviewsQuery>
{
    /// <summary>A real kind and a sensible number.</summary>
    public GetPublicReviewsQueryValidator()
    {
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.Take).InclusiveBetween(1, 20);
    }
}

/// <summary>Input checks for <see cref="GetAdminReviewsQuery"/>.</summary>
public sealed class GetAdminReviewsQueryValidator : AbstractValidator<GetAdminReviewsQuery>
{
    /// <summary>A real status, a page and a sensible page size.</summary>
    public GetAdminReviewsQueryValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
