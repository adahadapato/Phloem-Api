using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Reviews.Dtos;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Reviews.Commands;

/// <summary>
/// A customer reviews their delivered food order: stars (count towards the shop's rating at once) and an optional
/// comment (the AI checks it; clean ones go live at once).
/// </summary>
/// <param name="OrderNumber">The order.</param>
/// <param name="Stars">1–5.</param>
/// <param name="Comment">Optional, up to 500 characters.</param>
/// <param name="ShowPublicly">"Show my review on Phloem as Chioma A."</param>
[InvalidatesCache(CacheTags.Reviews, CacheTags.Vendors, CacheTags.Dishes)]
public sealed record ReviewOrderCommand(string OrderNumber, int Stars, string? Comment, bool ShowPublicly)
    : IRequest<Result<MyReviewDto>>;

/// <summary>A sender reviews their delivered parcel (same rules as <see cref="ReviewOrderCommand"/>).</summary>
/// <param name="TrackingNumber">The parcel.</param>
/// <param name="Stars">1–5.</param>
/// <param name="Comment">Optional, up to 500 characters.</param>
/// <param name="ShowPublicly">"Show my review on Phloem as Chioma A. · Manchester → Lagos"</param>
[InvalidatesCache(CacheTags.Reviews)]
public sealed record ReviewParcelCommand(string TrackingNumber, int Stars, string? Comment, bool ShowPublicly)
    : IRequest<Result<MyReviewDto>>;

/// <summary>Admin → Reviews: takes a published review down, with a reason.</summary>
/// <param name="Id">The review.</param>
/// <param name="Note">Why (staff only).</param>
[InvalidatesCache(CacheTags.Reviews)]
public sealed record HideReviewCommand(Guid Id, string Note) : IRequest<Result>;

/// <summary>Admin → Reviews: puts a hidden review back up.</summary>
/// <param name="Id">The review.</param>
[InvalidatesCache(CacheTags.Reviews)]
public sealed record ShowReviewCommand(Guid Id) : IRequest<Result>;

/// <summary>
/// Background (every 30 minutes): emails "How did we do?" once for orders and parcels delivered 3 hours to 14 days
/// ago, respecting "Order updates". Returns how many emails were sent.
/// </summary>
public sealed record SendReviewInvitationsCommand : IRequest<Result<int>>;
