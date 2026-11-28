using MediatR;
using Microsoft.AspNetCore.Mvc;
using Phloem.Application.Features.Couriers.Commands;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Application.Features.Couriers.Queries;
using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;
using Phloem.Presentation.Extensions;
using Phloem.Presentation.Settings.Authorization;
using Phloem.Presentation.Settings.RateLimiting;

namespace Phloem.Presentation.Endpoints.Couriers;

/// <summary>
/// Courier registration (first part: vehicle details):
/// <list type="bullet">
///   <item><description><b>The courier</b> (<c>/api/couriers/me/vehicle</c>, any signed-in person, because this is how
///   someone becomes a courier): see their details, or send new ones with two live-camera photos. The AI looks at the
///   photos at once; the answer comes back with hints the courier can fix.</description></item>
///   <item><description><b>Staff</b> (<c>/api/admin/couriers/vehicles</c>, permission <c>couriers.manage</c>, the
///   person's countries): the list with the AI's finding, one vehicle with photos (audited), approve / reject.</description></item>
/// </list>
/// </summary>
/// <remarks>"Send" is a multipart form: <c>mobility</c> (OnFoot, Bicycle, EBike, Motorbike, Keke, Car, Van),
/// <c>registrationNumber</c>, <c>make</c>, <c>colour</c>, <c>frontPhoto</c> and <c>sidePhoto</c> (files; not needed on
/// foot). Limited to <see cref="RateLimitingSetup.CourierVehiclePermitLimit"/> per hour per person (each one calls the
/// AI).</remarks>
public static class CourierEndpoints
{
    /// <summary>Maps the courier endpoints.</summary>
    /// <param name="api">The <c>/api</c> group.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapCourierEndpoints(this IEndpointRouteBuilder api)
    {
        MapCourier(api);
        MapStaff(api);
        return api;
    }

    // ═════════════════════════════ A. The courier ═════════════════════════════

    private static void MapCourier(IEndpointRouteBuilder api)
    {
        var mine = api.MapGroup("/couriers/me")
                      .WithTags("Couriers")
                      .RequireAuthorization();

        mine.MapGet("/vehicle", async (ISender sender, CancellationToken ct) =>
                {
                    var result = await sender.Send(new GetMyVehicleQuery(), ct);
                    return result.IsSuccess && result.Value is null ? Results.NoContent() : result.ToHttp();
                })
            .WithName("GetMyVehicle")
            .WithSummary("My vehicle details (204 when none sent yet), with short-lived photo links")
            .Produces<MyVehicleDto>()
            .Produces(StatusCodes.Status204NoContent);

        mine.MapPost("/vehicle",
                async ([FromForm] MobilityType? mobility, [FromForm] string? registrationNumber,
                       [FromForm] string? make, [FromForm] string? colour,
                       IFormFile? frontPhoto, IFormFile? sidePhoto, ISender sender, CancellationToken ct) =>
                {
                    // Missing type / photos reach the validator and the Domain, which explain them
                    await using var front = frontPhoto?.OpenReadStream() ?? Stream.Null;
                    await using var side = sidePhoto?.OpenReadStream() ?? Stream.Null;
                    var command = new SubmitMyVehicleCommand(mobility ?? default, registrationNumber, make, colour,
                                                             front, frontPhoto?.Length ?? 0,
                                                             side, sidePhoto?.Length ?? 0);
                    return (await sender.Send(command, ct)).ToHttp();
                })
            .WithName("SubmitMyVehicle")
            .WithSummary("Send vehicle details with two photos: checked by the AI at once, then by staff")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<MyVehicleDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(RateLimitingSetup.CourierVehiclePolicy)
            .DisableAntiforgery();   // JWT API: no cookies, so no cross-site form risk
    }

    // ═════════════════════════════ B. Staff ═════════════════════════════

    private static void MapStaff(IEndpointRouteBuilder api)
    {
        var vehicles = api.MapGroup("/admin/couriers/vehicles")
                          .WithTags("Admin: Couriers")
                          .RequirePermission(Permissions.Couriers.Manage, CountryRule.RecordCountry);

        vehicles.MapGet("/", async ([AsParameters] GetCourierVehiclesQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetCourierVehicles")
            .WithSummary("Vehicle details: waiting ones (default) oldest first, or status=Approved / Rejected")
            .Produces<PagedResult<CourierVehicleSummaryDto>>()
            .ProducesValidationProblem();

        vehicles.MapGet("/count", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetCourierVehicleCountQuery(), ct)).ToHttp())
            .WithName("GetCourierVehicleCount")
            .WithSummary("How many vehicle details wait for staff (the number in the menu)")
            .Produces<int>();

        vehicles.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetCourierVehicleQuery(id), ct)).ToHttp())
            .WithName("GetCourierVehicle")
            .WithSummary("One vehicle with photos and what the AI found (opening it is recorded in the audit log)")
            .Produces<CourierVehicleDetailsDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        vehicles.MapPost("/{id:guid}/approve", async (Guid id, DecisionRequest? body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new DecideCourierVehicleCommand(id, true, body?.Note), ct)).ToHttp())
            .WithName("ApproveCourierVehicle")
            .WithSummary("Approve the vehicle (optional note)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        vehicles.MapPost("/{id:guid}/reject", async (Guid id, DecisionRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new DecideCourierVehicleCommand(id, false, body.Note), ct)).ToHttp())
            .WithName("RejectCourierVehicle")
            .WithSummary("Reject with a reason the courier sees (they can send new details)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    /// <summary>Body of approve / reject.</summary>
    /// <param name="Note">Why (required to reject: the courier sees it); optional when approving.</param>
    public sealed record DecisionRequest(string? Note);
}
