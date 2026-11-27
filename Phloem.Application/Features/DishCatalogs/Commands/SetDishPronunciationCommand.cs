using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>
/// Staff set how a dish name sounds, written out ("WAH-chay"), and its other spellings / common mishearings
/// ("waache", "whatchy"), which search uses to find the dish from what a phone heard. Replaces both.
/// </summary>
/// <param name="DishCatalogId">The dish name.</param>
/// <param name="PronunciationGuide">"WAH-chay"; blank = none.</param>
/// <param name="Aliases">Other spellings (max 10, each max 60 characters); null or empty = none.</param>
[InvalidatesCache(CacheTags.DishCatalog, CacheTags.Dishes)]
public sealed record SetDishPronunciationCommand(
    Guid DishCatalogId,
    string? PronunciationGuide,
    IReadOnlyList<string>? Aliases) : IRequest<Result>;
