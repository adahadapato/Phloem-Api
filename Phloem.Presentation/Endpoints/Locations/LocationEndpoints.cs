using MediatR;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;
using Phloem.Presentation.Extensions;
using Phloem.Presentation.Settings.Authorization;
using Phloem.Presentation.Settings.RateLimiting;

namespace Phloem.Presentation.Endpoints.Locations;

/// <summary>
/// States / regions, LGAs / districts, towns and delivery zones, in two groups:
/// <list type="number">
///   <item><description><b>Anyone</b> (<c>/api/locations</c>): the State and LGA pickers and town suggestions on
///   "Send a parcel", and "which LGA is this town in?" (asks the AI for towns we don't know; rate-limited).</description></item>
///   <item><description><b>Admins</b> (<c>/api/admin/locations</c>, permission <c>parcels.settings</c>): delivery
///   zones (which states cost the same to deliver to) and the towns customers added, to check.</description></item>
/// </list>
/// </summary>
/// <remarks>Each route's door delivery charge per zone is set on <c>/api/admin/shipment-routes</c>.</remarks>
public static class LocationEndpoints
{
    /// <summary>Maps the location endpoints under the given group.</summary>
    /// <param name="api">The <c>/api</c> group.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapLocationEndpoints(this IEndpointRouteBuilder api)
    {
        MapAnyone(api);
        MapAdmin(api);
        return api;
    }

    // ═════════════════════════════ A. Anyone ═════════════════════════════

    private static void MapAnyone(IEndpointRouteBuilder api)
    {
        var locations = api.MapGroup("/locations").WithTags("Locations");

        locations.MapGet("/{country}/regions", async (Country country, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetRegionsQuery(country), ct)).ToHttp())
            .WithName("GetRegions")
            .WithSummary("A country's states / regions (empty when the country has no list) and what to call them")
            .Produces<CountryLocationsDto>()
            .ProducesValidationProblem();

        locations.MapGet("/regions/{regionId:guid}/districts", async (Guid regionId, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetDistrictsQuery(regionId), ct)).ToHttp())
            .WithName("GetDistricts")
            .WithSummary("A state's LGAs / districts, A–Z")
            .Produces<IReadOnlyList<DistrictDto>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        locations.MapGet("/{country}/towns",
                async (Country country, string text, Guid? regionId, int? take, ISender sender, CancellationToken ct) =>
                    (await sender.Send(new SearchTownsQuery(country, text, regionId, take ?? 8), ct)).ToHttp())
            .WithName("SearchTowns")
            .WithSummary("Town suggestions as the customer types (known towns and LGA names; small typos forgiven)")
            .Produces<IReadOnlyList<TownDto>>()
            .ProducesValidationProblem();

        locations.MapPost("/towns/suggest", async (SuggestTownDistrictQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("SuggestTownDistrict")
            .WithSummary("Which LGA of the chosen state is this town in? (our list first, then the AI)")
            .WithDescription("The customer confirms or picks another LGA. Nothing is saved here: a new town is saved " +
                             "when the parcel is booked.")
            .RequireRateLimiting(RateLimitingSetup.TownSuggestionPolicy)
            .Produces<TownSuggestionDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
    }

    // ═════════════════════════════ B. Admins ═════════════════════════════

    private static void MapAdmin(IEndpointRouteBuilder api)
    {
        var admin = api.MapGroup("/admin/locations")
                       .WithTags("Admin: Locations")
                       .RequirePermission(Permissions.Parcels.Settings);

        // ───────────────────────────── 1. Zones ─────────────────────────────

        admin.MapGet("/{country}/zones", async (Country country, ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetAdminZonesQuery(country), ct)).ToHttp())
            .WithName("GetAdminZones")
            .WithSummary("A country's delivery zones with their states, and states in no zone")
            .Produces<AdminZonesDto>()
            .ProducesValidationProblem();

        admin.MapPost("/{country}/zones", async (Country country, ZoneNameRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminCreateZoneCommand(country, body.Name), ct)).ToHttp())
            .WithName("CreateZone")
            .WithSummary("Add a delivery zone (returns its Id)")
            .Produces<Guid>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPut("/zones/{zoneId:guid}", async (Guid zoneId, ZoneNameRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminRenameZoneCommand(zoneId, body.Name), ct)).ToHttp())
            .WithName("RenameZone")
            .WithSummary("Rename a delivery zone")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapDelete("/zones/{zoneId:guid}", async (Guid zoneId, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminDeleteZoneCommand(zoneId), ct)).ToHttp())
            .WithName("DeleteZone")
            .WithSummary("Delete an empty delivery zone (its door delivery charges go too)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPut("/regions/{regionId:guid}/zone", async (Guid regionId, RegionZoneRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminMoveRegionToZoneCommand(regionId, body.ZoneId), ct)).ToHttp())
            .WithName("MoveRegionToZone")
            .WithSummary("Put a state in a zone (zoneId null = no zone)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // ───────────────────────────── 2. Towns customers added ─────────────────────────────

        admin.MapGet("/towns-to-check", async ([AsParameters] GetAdminTownsToCheckQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetTownsToCheck")
            .WithSummary("Towns customers added (the AI suggested the LGA), newest first")
            .Produces<PagedResult<AdminTownDto>>()
            .ProducesValidationProblem();

        admin.MapPut("/towns/{townId:guid}/check", async (Guid townId, CheckTownRequest body, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminCheckTownCommand(townId, body.DistrictId, body.Name), ct)).ToHttp())
            .WithName("CheckTown")
            .WithSummary("Mark a town as checked, optionally moving it to the right LGA or fixing the spelling")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        admin.MapDelete("/towns/{townId:guid}", async (Guid townId, ISender sender, CancellationToken ct) =>
                (await sender.Send(new AdminDeleteTownCommand(townId), ct)).ToHttp())
            .WithName("DeleteTown")
            .WithSummary("Delete a wrong town (booked parcels keep their address)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    // ═════════════════════════════ Request bodies ═════════════════════════════

    /// <summary>Body of "add / rename a zone".</summary>
    public sealed record ZoneNameRequest(string Name);

    /// <summary>Body of "put a state in a zone"; null = no zone.</summary>
    public sealed record RegionZoneRequest(Guid? ZoneId);

    /// <summary>Body of "check a town": a different LGA and/or spelling, both optional.</summary>
    public sealed record CheckTownRequest(Guid? DistrictId, string? Name);
}
