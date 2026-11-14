using MediatR;
using Phloem.Application.Features.Reviews.Commands;
using Phloem.Application.Features.Reviews.Dtos;
using Phloem.Application.Features.Reviews.Queries;
using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;
using Phloem.Presentation.Extensions;
using Phloem.Presentation.Settings.Authorization;

namespace Phloem.Presentation.Endpoints.Reviews;

/// <summary>
/// Reviews after delivery:
/// <list type="bullet">
///   <item><description><c>/api/orders/{n}/review</c> and <c>/api/shipments/{t}/review</c>: the customer's Rate card
///   (signed in, own order / parcel only).</description></item>
///   <item><description><c>GET /api/reviews</c>: "What our customers say" (anyone).</description></item>
///   <item><description><c>/api/admin/reviews</c>: Admin → Reviews, hide / show (permission <c>shops.manage</c>).</description></item>
/// </list>
/// <para>Stars count at once; a comment is published when the AI rates it clean, otherwise it waits in Moderation.</para>
/// </summary>
public static class ReviewEndpoints
{
    /// <summary>Maps the review endpoints.</summary>
    /// <param name="api">The <c>/api</c> group.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapReviewEndpoints(this IEndpointRouteBuilder api)
    {
        MapCustomer(api);
        MapPublic(api);
        MapAdmin(api);
        return api;
    }

    private static void MapCustomer(IEndpointRouteBuilder api)
    {
        var order = api.MapGroup("/orders/{orderNumber}/review").WithTags("Reviews").RequireAuthorization();

        order.MapGet("/", async (string orderNumber, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetOrderReviewStateQuery(orderNumber), ct)).ToHttp())
            .WithName("GetOrderReview")
            .WithSummary("Can I rate this order, and my review if I have")
            .Produces<ReviewStateDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        order.MapPost("/", async (string orderNumber, ReviewRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new ReviewOrderCommand(orderNumber, body.Stars, body.Comment, body.ShowPublicly), ct)).ToHttp())
            .WithName("ReviewOrder")
            .WithSummary("Rate a delivered order (once, within 60 days)")
            .Produces<MyReviewDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        var parcel = api.MapGroup("/shipments/{trackingNumber}/review").WithTags("Reviews").RequireAuthorization();

        parcel.MapGet("/", async (string trackingNumber, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetParcelReviewStateQuery(trackingNumber), ct)).ToHttp())
            .WithName("GetParcelReview")
            .WithSummary("Can I rate this parcel, and my review if I have")
            .Produces<ReviewStateDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        parcel.MapPost("/", async (string trackingNumber, ReviewRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new ReviewParcelCommand(trackingNumber, body.Stars, body.Comment, body.ShowPublicly), ct)).ToHttp())
            .WithName("ReviewParcel")
            .WithSummary("Rate a delivered parcel (once, within 60 days)")
            .Produces<MyReviewDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static void MapPublic(IEndpointRouteBuilder api)
    {
        api.MapGet("/reviews", async (ReviewKind? kind, Guid? vendorId, int? take, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetPublicReviewsQuery(kind, vendorId, take ?? 6), ct)).ToHttp())
            .WithTags("Reviews")
            .AllowAnonymous()
            .WithName("GetPublicReviews")
            .WithSummary("What our customers say (Home / parcels show nothing until there are 3)")
            .Produces<PublicReviewsDto>()
            .ProducesValidationProblem();
    }

    private static void MapAdmin(IEndpointRouteBuilder api)
    {
        var admin = api.MapGroup("/admin/reviews")
                       .WithTags("Admin: Reviews")
                       .RequirePermission(Permissions.Shops.Manage, CountryRule.RecordCountry);

        admin.MapGet("/", async ([AsParameters] GetAdminReviewsQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetAdminReviews")
            .WithSummary("Every review, newest first (status = Checking | Published | WaitingForStaff | Rejected | Hidden)")
            .Produces<PagedResult<AdminReviewDto>>()
            .ProducesValidationProblem();

        admin.MapPost("/{id:guid}/hide", async (Guid id, HideRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new HideReviewCommand(id, body.Note), ct)).ToHttp())
            .WithName("HideReview")
            .WithSummary("Take a published review off the site (the stars still count)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPost("/{id:guid}/show", async (Guid id, ISender sender, CancellationToken ct) =>
                (await sender.Send(new ShowReviewCommand(id), ct)).ToHttp())
            .WithName("ShowReview")
            .WithSummary("Put a hidden or rejected review back on the site")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    /// <summary>Body of "rate".</summary>
    /// <param name="Stars">1–5.</param>
    /// <param name="Comment">Optional, up to 500 characters.</param>
    /// <param name="ShowPublicly">May we show the comment on the site (first name and initial only)?</param>
    public sealed record ReviewRequest(int Stars, string? Comment, bool ShowPublicly = true);

    /// <summary>Body of "hide".</summary>
    /// <param name="Note">Why (staff only).</param>
    public sealed record HideRequest(string Note);
}
