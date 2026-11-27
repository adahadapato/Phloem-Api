using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Application.Features.DishCatalogs.Dtos;

/// <summary>
/// One name in the Add / Edit dish picker, with the allowed price range for the seller's country.
/// HasPriceRange = false → the app shows it greyed out ("price not set yet"): it can't be sold yet.
/// </summary>
public sealed record DishCatalogItemDto(
    Guid Id,
    string Name,
    DishCategory Category,
    CatalogGroup Group,
    bool HasPriceRange,
    decimal? MinPrice,
    decimal? MaxPrice,
    Currency? Currency,
    string? PronunciationGuide = null,
    string? PronunciationAudioUrl = null)
{
    /// <summary>One name for the seller's picker, with its range in <paramref name="country"/> and how it's said
    /// (pronunciation added 27 Nov 2026, at the end).</summary>
    public static DishCatalogItemDto From(DishCatalog item, Country country, IFileStorage storage)
    {
        var range = item.PriceRangeFor(country);

        return new DishCatalogItemDto(
            item.Id,
            item.Name,
            item.Category,
            item.Group,
            range is not null,
            range?.MinPrice,
            range?.MaxPrice,
            range?.Currency,
            item.PronunciationGuide,
            item.PronunciationAudio is null ? null : storage.GetPublicUrl(item.PronunciationAudio.Path));
    }
}