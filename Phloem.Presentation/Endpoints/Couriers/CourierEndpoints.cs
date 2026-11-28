using MediatR;
using Microsoft.AspNetCore.Mvc;
using Phloem.Application.Features.Couriers.Commands;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Application.Features.Couriers.Queries;
using Phloem.Application.Features.Deliveries;
using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;
using Phloem.Presentation.Extensions;
using Phloem.Presentation.Settings.Authorization;
using Phloem.Presentation.Settings.RateLimiting;

namespace Phloem.Presentation.Endpoints.Couriers;

/// <summary>
/// Courier registration:
/// <list type="bullet">
///   <item><description><b>The courier</b> (<c>/api/couriers/me/vehicle</c>, any signed-in person, because this is how
///   someone becomes a courier): see their details, or send new ones with two live-camera photos. The AI looks at the
///   photos at once; the answer comes back with hints the courier can fix.</description></item>
///   <item><description><b>The person's registration</b> (<c>/api/couriers/me/registration</c>,
///   <c>/api/couriers/me/documents</c>): documents for their country and vehicle (passport photo, NIN / Ghana Card /
///   photo ID, driving licence), then send it to staff.</description></item>
///   <item><description><b>Staff</b> (<c>/api/admin/couriers/registrations</c> and <c>/vehicles</c>, permission
///   <c>couriers.manage</c>, the person's countries): lists, details (audited), approve (gives the Courier role) or
///   reject with a reason.</description></item>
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
        MapStaffRegistrations(api);
        MapConcerns(api);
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

        mine.MapGet("/registration", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetMyCourierRegistrationQuery(), ct)).ToHttp())
            .WithName("GetMyCourierRegistration")
            .WithSummary("Become a courier: my vehicle, the documents my country and vehicle need, and where it stands")
            .Produces<MyCourierRegistrationDto>();

        mine.MapPost("/documents",
                async ([FromForm] CourierDocumentType? type, [FromForm] string? number, IFormFile? file,
                       ISender sender, CancellationToken ct) =>
                {
                    await using var content = file?.OpenReadStream() ?? Stream.Null;
                    var command = new UploadMyCourierDocumentCommand(type ?? default, number, content, file?.FileName,
                                                                     file?.Length ?? 0);
                    return (await sender.Send(command, ct)).ToHttp();
                })
            .WithName("UploadMyCourierDocument")
            .WithSummary("Give one document (photo or PDF, max 10 MB) with its number; replaces the same type")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<MyCourierRegistrationDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict)
            .DisableAntiforgery();

        mine.MapPost("/registration/submit", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new SubmitMyCourierRegistrationCommand(), ct)).ToHttp())
            .WithName("SubmitMyCourierRegistration")
            .WithSummary("Send my registration to Phloem staff (vehicle + every document needed, 18+)")
            .Produces<MyCourierRegistrationDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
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

    // ═════════════════════════════ C. Staff: registrations ═════════════════════════════

    private static void MapStaffRegistrations(IEndpointRouteBuilder api)
    {
        var registrations = api.MapGroup("/admin/couriers/registrations")
                               .WithTags("Admin: Couriers")
                               .RequirePermission(Permissions.Couriers.Manage, CountryRule.RecordCountry);

        registrations.MapGet("/", async ([AsParameters] GetCourierRegistrationsQuery query, ISender sender,
                                         CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetCourierRegistrations")
            .WithSummary("Registrations: waiting ones (default) oldest first, or status=Approved / Rejected / Draft")
            .Produces<PagedResult<CourierRegistrationSummaryDto>>()
            .ProducesValidationProblem();

        registrations.MapGet("/count", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetCourierRegistrationCountQuery(), ct)).ToHttp())
            .WithName("GetCourierRegistrationCount")
            .WithSummary("How many registrations wait for staff (the number in the menu)")
            .Produces<int>();

        registrations.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetCourierRegistrationQuery(id), ct)).ToHttp())
            .WithName("GetCourierRegistration")
            .WithSummary("One registration: person, vehicle + AI check, documents (10-minute links), problems (audited)")
            .Produces<CourierRegistrationDetailsDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        registrations.MapPost("/{id:guid}/approve", async (Guid id, DecisionRequest? body, ISender sender,
                                                           CancellationToken ct) =>
                (await sender.Send(new DecideCourierRegistrationCommand(id, true, body?.Note, null, false), ct)).ToHttp())
            .WithName("ApproveCourierRegistration")
            .WithSummary("Approve: the person gets the Courier role; their waiting vehicle is approved too")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        registrations.MapPost("/{id:guid}/reject", async (Guid id, RejectRegistrationRequest body, ISender sender,
                                                          CancellationToken ct) =>
                (await sender.Send(new DecideCourierRegistrationCommand(id, false, body.Note, body.RedoDocuments,
                                                                        body.RedoVehicle), ct)).ToHttp())
            .WithName("RejectCourierRegistration")
            .WithSummary("Reject with a reason the person sees, marking the documents (and vehicle) to give again")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    // ═════════════════════════════ D. Door safety: "This isn't my courier" ═════════════════════════════

    private static void MapConcerns(IEndpointRouteBuilder api)
    {
        api.MapPost("/couriers/concerns", async (RaiseCourierConcernCommand command, ISender sender, CancellationToken ct) =>
                (await sender.Send(command, ct)).ToHttp())
            .RequireAuthorization()
            .WithTags("Couriers")
            .WithName("RaiseCourierConcern")
            .WithSummary("\"This isn't my courier\": alerts Phloem staff at once (own delivery, while on its way)")
            .Produces<CourierConcernRaisedDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        var concerns = api.MapGroup("/admin/couriers/concerns")
                          .WithTags("Admin: Couriers")
                          .RequirePermission(Permissions.Couriers.Manage, CountryRule.RecordCountry);

        concerns.MapGet("/", async ([AsParameters] GetCourierConcernsQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetCourierConcerns")
            .WithSummary("Alerts: open ones oldest first (closed=true for dealt-with ones)")
            .Produces<PagedResult<CourierConcernDto>>();

        concerns.MapGet("/count", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetCourierConcernCountQuery(), ct)).ToHttp())
            .WithName("GetCourierConcernCount")
            .WithSummary("How many alerts are open")
            .Produces<int>();

        concerns.MapPost("/{id:guid}/close", async (Guid id, DecisionRequest? body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new CloseCourierConcernCommand(id, body?.Note), ct)).ToHttp())
            .WithName("CloseCourierConcern")
            .WithSummary("Dealt with (what you found / did)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    /// <summary>Body of reject (registration).</summary>
    /// <param name="Note">Why (the person sees it).</param>
    /// <param name="RedoDocuments">Documents to give again.</param>
    /// <param name="RedoVehicle">The vehicle details must be sent again too.</param>
    public sealed record RejectRegistrationRequest(string? Note, IReadOnlyList<CourierDocumentType>? RedoDocuments,
                                                   bool RedoVehicle);

    /// <summary>Body of approve / reject.</summary>
    /// <param name="Note">Why (required to reject: the courier sees it); optional when approving.</param>
    public sealed record DecisionRequest(string? Note);
}
