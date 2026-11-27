using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>Staff remove a dish name's recording (the 🔊 button disappears).</summary>
/// <param name="DishCatalogId">The dish name.</param>
[InvalidatesCache(CacheTags.DishCatalog, CacheTags.Dishes)]
public sealed record RemoveDishPronunciationAudioCommand(Guid DishCatalogId) : IRequest<Result>;
