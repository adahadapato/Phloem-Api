using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>
/// Staff record or upload a dish name said properly (the 🔊 button): m4a, mp3 or wav, max 2 MB (about 10 seconds).
/// Replaces any earlier recording. Returns the clip's public link.
/// </summary>
/// <param name="DishCatalogId">The dish name.</param>
/// <param name="Content">The file (read once; the type is checked from its bytes).</param>
/// <param name="SizeBytes">Its size, as uploaded.</param>
[InvalidatesCache(CacheTags.DishCatalog, CacheTags.Dishes)]
public sealed record UploadDishPronunciationAudioCommand(Guid DishCatalogId, Stream Content, long SizeBytes)
    : IRequest<Result<string>>;
