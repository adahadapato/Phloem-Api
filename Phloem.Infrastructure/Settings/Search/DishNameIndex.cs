using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;

namespace Phloem.Infrastructure.Settings.Search;

/// <summary>
/// Every approved dish name with its other spellings and pronunciation, cached for "sounds-like" search
/// (<see cref="Phloem.Domain.Search.SoundsLike"/>) and the 🔊 on dish cards.
/// </summary>
/// <remarks>
/// <para>Cached for 60 minutes under the tag <see cref="CacheTags.DishCatalog"/>, so it's emptied the moment the list
/// changes (approving a name, changing its pronunciation or spellings…: those commands invalidate that tag).</para>
/// <para>If the cache or the database fails, search simply works without "sounds-like" (an empty list), never fails.</para>
/// </remarks>
internal sealed class DishNameIndex(HybridCache cache, IDishCatalogRepository catalog, ILogger<DishNameIndex> logger)
    : IDishNameIndex
{
    private const string CacheKey = "dish-name-index";
    private static readonly string[] Tags = [CacheTags.DishCatalog];

    private static readonly HybridCacheEntryOptions CacheFor = new()
    {
        Expiration = TimeSpan.FromMinutes(60),
        LocalCacheExpiration = TimeSpan.FromMinutes(60)
    };

    /// <inheritdoc />
    public async Task<IReadOnlyList<DishNameEntry>> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var entries = await cache.GetOrCreateAsync(CacheKey, async ct =>
            {
                var approved = await catalog.GetApprovedAsync(ct);
                return approved.Select(c => new DishNameEntry(c.Id, c.Name, c.Aliases.ToList(),
                                                              c.PronunciationGuide, c.PronunciationAudio?.Path))
                               .ToList();
            }, CacheFor, Tags, cancellationToken);
            return entries;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Couldn't load the dish name index; searching without \"sounds-like\".");
            return [];
        }
    }
}
