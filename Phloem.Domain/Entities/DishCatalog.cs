using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Domain.Entities;

/// <summary>
/// A name in the fixed dish list sellers pick from ("Jollof Rice", "Waakye"…), so there are no typos.
/// Sellers can suggest a missing name; an admin approves or rejects it.
/// Admins also set the allowed PRICE RANGE per country; sellers price their dish inside it.
///
/// Errors: business-rule failures are RETURNED as a Result (see DishCatalogErrors);
/// a blank name or an invalid range (the validator checks first) still THROWS.
/// Duplicate names are checked by the Application layer with IDishCatalogRepository.NameExistsAsync.
///
/// PRONUNCIATION (27 Nov 2026), set by staff, shared by every shop selling the name:
/// - <see cref="PronunciationGuide"/>: how it sounds, written out ("WAH-chay"), shown under the name.
/// - <see cref="Aliases"/>: other spellings / what people say or a phone mishears ("jolof", "jellof rice"), used by
///   search (Search/SoundsLike) so voice and typed search still find the dish.
/// - <see cref="PronunciationAudio"/>: a short recording of the name said properly (the 🔊 button).
/// </summary>
public class DishCatalog : Entity<Guid>
{
    public const int NameMaxLength = 60;

    /// <summary>Longest written pronunciation ("WAH-chay").</summary>
    public const int PronunciationGuideMaxLength = 60;

    /// <summary>Longest other spelling.</summary>
    public const int AliasMaxLength = 60;

    /// <summary>Most other spellings per name.</summary>
    public const int MaxAliases = 10;

    private readonly List<DishPriceRange> _priceRanges = new();

    protected DishCatalog() { }

    private DishCatalog(Guid id, string name, DishCategory category, CatalogGroup group,
                        DishCatalogStatus status, Guid? suggestedByUserId)
        : base(id)
    {
        Name = name;
        Category = category;
        Group = group;
        Status = status;
        SuggestedByUserId = suggestedByUserId;
    }

    public string Name { get; private set; } = string.Empty;      // unique (case-insensitive)
    public DishCategory Category { get; private set; }
    public CatalogGroup Group { get; private set; }
    public DishCatalogStatus Status { get; private set; }

    public Guid? SuggestedByUserId { get; private set; }            // null for the starter list
    public DateTime? ReviewedAtUtc { get; private set; }

    public bool CanBeUsed => Status == DishCatalogStatus.Approved;

    /// <summary>How the name sounds, written out ("WAH-chay"); null when not set.</summary>
    public string? PronunciationGuide { get; private set; }

    /// <summary>Other spellings and common mishearings, for search; never the name itself.</summary>
    public string[] Aliases { get; private set; } = [];

    /// <summary>The name said properly (public storage); null when not recorded yet.</summary>
    public AudioFile? PronunciationAudio { get; private set; }

    /// <summary>
    /// Staff set the written pronunciation and the other spellings (replacing both). Spellings are trimmed, blanks,
    /// repeats and the name itself are dropped (case doesn't matter).
    /// </summary>
    /// <param name="guide">"WAH-chay"; blank = none.</param>
    /// <param name="aliases">Other spellings; at most <see cref="MaxAliases"/> after clean-up.</param>
    /// <returns>Success, or <see cref="DishCatalogErrors.TooManyAliases"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A guide or spelling too long (the validator checks first).</exception>
    public Result SetPronunciation(string? guide, IEnumerable<string>? aliases)
    {
        var cleanGuide = string.IsNullOrWhiteSpace(guide) ? null : guide.Trim();
        if (cleanGuide is not null)
            ArgumentOutOfRangeException.ThrowIfGreaterThan(cleanGuide.Length, PronunciationGuideMaxLength, nameof(guide));

        var cleanAliases = (aliases ?? [])
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Select(a => a.Trim())
            .Where(a => !string.Equals(a, Name, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (cleanAliases.Length > MaxAliases) return DishCatalogErrors.TooManyAliases;
        foreach (var alias in cleanAliases)
            ArgumentOutOfRangeException.ThrowIfGreaterThan(alias.Length, AliasMaxLength, nameof(aliases));

        PronunciationGuide = cleanGuide;
        Aliases = cleanAliases;
        return Result.Success();
    }

    /// <summary>Staff record or upload the name said properly.</summary>
    /// <param name="audio">The stored clip.</param>
    /// <returns>The clip it replaces (delete its file after saving), or null.</returns>
    public AudioFile? SetPronunciationAudio(AudioFile audio)
    {
        ArgumentNullException.ThrowIfNull(audio);
        var replaced = PronunciationAudio;
        PronunciationAudio = audio;
        return replaced;
    }

    /// <summary>Staff remove the recording.</summary>
    /// <returns>The removed clip (delete its file after saving), or null when there was none.</returns>
    public AudioFile? RemovePronunciationAudio()
    {
        var removed = PronunciationAudio;
        PronunciationAudio = null;
        return removed;
    }

    // NEW ---------- Price ranges (one per country) ----------
    public virtual IReadOnlyCollection<DishPriceRange> PriceRanges => _priceRanges.AsReadOnly();

    /// <summary>The range for one country, or null if an admin hasn't set one (→ can't be sold there).</summary>
    public DishPriceRange? PriceRangeFor(Country country) =>
        _priceRanges.FirstOrDefault(r => r.Country == country);

    /// <summary>Starter list / admin-added names: approved straight away.</summary>
    public static DishCatalog Create(string name, DishCategory category, CatalogGroup group)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, NameMaxLength, nameof(name));
        return new(Guid.CreateVersion7(), name.Trim(), category, group, DishCatalogStatus.Approved, null);
    }

    /// <summary>"Can't find your dish?" — waits for an admin.</summary>
    public static DishCatalog Suggest(string name, DishCategory category, CatalogGroup group, Guid suggestedByUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, NameMaxLength, nameof(name));
        return new(Guid.CreateVersion7(), name.Trim(), category, group, DishCatalogStatus.Suggested, suggestedByUserId);
    }

    /// <summary>Admin approves a suggestion: it joins the list every seller picks from.</summary>
    public Result Approve(DateTime utcNow)
    {
        if (Status != DishCatalogStatus.Suggested) return DishCatalogErrors.AlreadyReviewed;

        Status = DishCatalogStatus.Approved;
        ReviewedAtUtc = utcNow;
        return Result.Success();
    }

    /// <summary>Admin rejects a suggestion. It can be suggested again later.</summary>
    public Result Reject(DateTime utcNow)
    {
        if (Status != DishCatalogStatus.Suggested) return DishCatalogErrors.AlreadyReviewed;

        Status = DishCatalogStatus.Rejected;
        ReviewedAtUtc = utcNow;
        return Result.Success();
    }

    /// <summary>
    /// NEW: admin sets (or changes) the allowed price range for one country.
    /// Returns the range so the Application layer can re-check that country's dishes
    /// (Dish.ApplyPriceRange) and email the sellers whose dishes became unsellable.
    /// </summary>
    public Result<DishPriceRange> SetPriceRange(Country country, decimal minPrice, decimal maxPrice)
    {
        if (!CanBeUsed) return DishCatalogErrors.NotApproved;

        var range = PriceRangeFor(country);
        if (range is null)
        {
            range = new DishPriceRange(Id, country, minPrice, maxPrice);
            _priceRanges.Add(range);
        }
        else
        {
            range.Update(minPrice, maxPrice);
        }

        return range;
    }
}