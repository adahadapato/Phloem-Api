using MediatR;
using Phloem.Application.Features.DishCatalogs.Commands;
using Phloem.Application.Features.DishCatalogs.Dtos;
using Phloem.Application.Features.DishCatalogs.Queries;
using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Presentation.Extensions;
using Phloem.Presentation.Settings.Authorization;

namespace Phloem.Presentation.Endpoints.DishCatalogs;

/// <summary>
/// The dish catalog: the admin-controlled list of dish names sellers can sell, each with a price range per country.
/// Two groups:
/// <list type="number">
///   <item><description><b>Sellers</b> (<c>/api/dish-catalog</c>): the name picker and "Can't find your dish?".</description></item>
///   <item><description><b>Admin</b> (<c>/api/admin/dish-catalog</c>): review suggested names and set price ranges.
///   Needs permission <c>catalog.manage</c>. Price ranges: only in the person's countries. Approving or
///   rejecting a dish NAME affects every country, so that needs every country.</description></item>
/// </list>
/// </summary>
public static class DishCatalogEndpoints
{
    /// <summary>Maps the dish catalog endpoints under the given group.</summary>
    /// <param name="api">The <c>/api</c> group.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IEndpointRouteBuilder MapDishCatalogEndpoints(this IEndpointRouteBuilder api)
    {
        MapSellers(api);
        MapAdmin(api);
        return api;
    }

    // ═════════════════════════════ A. Sellers ═════════════════════════════

    private static void MapSellers(IEndpointRouteBuilder api)
    {
        var catalog = api.MapGroup("/dish-catalog")
                         .WithTags("Dish catalog")
                         .RequireAuthorization();

        catalog.MapGet("/", async ([AsParameters] GetDishCatalogQuery query, ISender sender, CancellationToken ct) =>
                (await sender.Send(query, ct)).ToHttp())
            .WithName("GetDishCatalog")
            .WithSummary("Dish names for the picker, with the price range in a country (use your shop's country)")
            .WithDescription("Names with hasPriceRange = false can't be sold yet: an admin hasn't set their range.")
            .Produces<IReadOnlyList<DishCatalogItemDto>>()
            .ProducesValidationProblem();

        catalog.MapPost("/suggestions", async (SuggestDishNameCommand command, ISender sender,
                                               CancellationToken ct) =>
                (await sender.Send(command, ct)).ToHttp())
            .WithName("SuggestDishName")
            .WithSummary("\"Can't find your dish?\": suggest a name for an admin to approve; returns its Id")
            .Produces<Guid>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    // ═════════════════════════════ B. Admin ═════════════════════════════

    private static void MapAdmin(IEndpointRouteBuilder api)
    {
        var admin = api.MapGroup("/admin/dish-catalog")
                       .WithTags("Admin: Dish catalog")
                       .RequirePermission(Permissions.Catalog.Manage, CountryRule.RecordCountry);

        // ───────────────────────────── 1. Lists ─────────────────────────────

        admin.MapGet("/", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetAdminDishCatalogQuery(), ct)).ToHttp())
            .WithName("GetAdminDishCatalog")
            .WithSummary("All dish names with their price range in every country")
            .Produces<IReadOnlyList<AdminDishCatalogDto>>();

        admin.MapGet("/suggestions", async (ISender sender, CancellationToken ct) =>
                (await sender.Send(new GetAdminDishSuggestionsQuery(), ct)).ToHttp())
            .WithName("GetDishNameSuggestions")
            .WithSummary("Names sellers suggested, waiting for review (oldest first)")
            .Produces<IReadOnlyList<AdminDishSuggestionDto>>();

        // ───────────────────────────── 2. Decisions ─────────────────────────────

        admin.MapPost("/{dishCatalogId:guid}/approve", async (Guid dishCatalogId, ISender sender,
                                                              CancellationToken ct) =>
                (await sender.Send(new ApproveDishNameCommand(dishCatalogId), ct)).ToHttp())
            .RequirePermission(Permissions.Catalog.Manage)   // a dish name is shared by every country
            .WithName("ApproveDishName")
            .WithSummary("Approve a suggested name (sellers can use it once it has a price range)")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPost("/{dishCatalogId:guid}/reject", async (Guid dishCatalogId, ISender sender,
                                                             CancellationToken ct) =>
                (await sender.Send(new RejectDishNameCommand(dishCatalogId), ct)).ToHttp())
            .RequirePermission(Permissions.Catalog.Manage)   // a dish name is shared by every country
            .WithName("RejectDishName")
            .WithSummary("Reject a suggested name")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPut("/{dishCatalogId:guid}/price-ranges/{country}",
                async (Guid dishCatalogId, Country country, PriceRangeRequest body, ISender sender,
                       CancellationToken ct) =>
                    (await sender.Send(new SetDishPriceRangeCommand(dishCatalogId, country, body.MinPrice,
                                                                    body.MaxPrice), ct)).ToHttp())
            .WithName("SetDishPriceRange")
            .WithSummary("Set a name's price range in one country; returns how many dishes now need a new price")
            .WithDescription("Sellers whose dishes fall outside the new range are emailed and must change the price.")
            .Produces<int>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        // ───────────────────────────── 3. Pronunciation (27 Nov 2026) ─────────────────────────────
        // A dish name is shared by every country, so these need the permission without a country.

        admin.MapPut("/{dishCatalogId:guid}/pronunciation",
                async (Guid dishCatalogId, PronunciationRequest body, ISender sender, CancellationToken ct) =>
                    (await sender.Send(new SetDishPronunciationCommand(dishCatalogId, body.PronunciationGuide,
                                                                      body.Aliases), ct)).ToHttp())
            .RequirePermission(Permissions.Catalog.Manage)
            .WithName("SetDishPronunciation")
            .WithSummary("Set how a dish name sounds (\"WAH-chay\") and its other spellings, used by search")
            .WithDescription("Replaces both. Other spellings: at most 10, each up to 60 characters; the name itself " +
                             "and repeats are dropped. They let typed and voice search find the dish from a " +
                             "misspelling or what a phone heard (\"kelly wally\" → Kelewele).")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        admin.MapPost("/{dishCatalogId:guid}/pronunciation/audio",
                async (Guid dishCatalogId, IFormFile file, ISender sender, CancellationToken ct) =>
                {
                    await using var content = file.OpenReadStream();
                    var command = new UploadDishPronunciationAudioCommand(dishCatalogId, content, file.Length);
                    return (await sender.Send(command, ct)).ToHttp();
                })
            .RequirePermission(Permissions.Catalog.Manage)
            .WithName("UploadDishPronunciationAudio")
            .WithSummary("Upload the dish name said properly (m4a, mp3 or wav, max 2 MB); returns its link")
            .WithDescription("Replaces any earlier recording. WebM / Ogg aren't accepted: iPhones can't play them.")
            .Produces<string>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .DisableAntiforgery();

        admin.MapDelete("/{dishCatalogId:guid}/pronunciation/audio",
                async (Guid dishCatalogId, ISender sender, CancellationToken ct) =>
                    (await sender.Send(new RemoveDishPronunciationAudioCommand(dishCatalogId), ct)).ToHttp())
            .RequirePermission(Permissions.Catalog.Manage)
            .WithName("RemoveDishPronunciationAudio")
            .WithSummary("Remove the dish name's recording")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    // ═════════════════════════════ Request bodies ═════════════════════════════

    /// <summary>Body of "set a price range" (the name and country come from the URL). Both ends are allowed.</summary>
    public sealed record PriceRangeRequest(decimal MinPrice, decimal MaxPrice);

    /// <summary>Body of "set pronunciation": how a dish name sounds and its other spellings.</summary>
    /// <param name="PronunciationGuide">"WAH-chay"; blank = none.</param>
    /// <param name="Aliases">Other spellings / mishearings; null or empty = none.</param>
    public sealed record PronunciationRequest(string? PronunciationGuide, IReadOnlyList<string>? Aliases);
}
