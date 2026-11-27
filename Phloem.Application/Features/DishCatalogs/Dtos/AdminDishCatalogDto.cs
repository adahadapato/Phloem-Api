using Phloem.Application.Features.PriceRanges.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Application.Features.DishCatalogs.Dtos;

/// <summary>Admin → dish names list: each name with its price range in every country.</summary>
public sealed record AdminDishCatalogDto(
    Guid Id,
    string Name,
    DishCategory Category,
    CatalogGroup Group,
    IReadOnlyList<DishPriceRangeDto> PriceRanges,
    string? PronunciationGuide = null,
    IReadOnlyList<string>? Aliases = null,
    string? PronunciationAudioUrl = null)
{
    /// <summary>One name for the admin list, with every range, how it's said and its other spellings
    /// (pronunciation added 27 Nov 2026, at the end).</summary>
    public static AdminDishCatalogDto From(DishCatalog item, IFileStorage storage) => new(
        item.Id,
        item.Name,
        item.Category,
        item.Group,
        item.PriceRanges
            .OrderBy(r => r.Country)
            .Select(DishPriceRangeDto.From)
            .ToList(),
        item.PronunciationGuide,
        item.Aliases,
        item.PronunciationAudio is null ? null : storage.GetPublicUrl(item.PronunciationAudio.Path));
}