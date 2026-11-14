using System.Text;
using Phloem.Domain.Enums;

namespace Phloem.Domain.Entities;

/// <summary>
/// A town, city or area people type in an address (e.g. "Lekki", "Ajah", "Wuse 2"), linked to its
/// <see cref="District"/> (LGA). Several towns can point to the same LGA, which is how other names and spellings
/// work ("Lekki Phase 1" and "Lekki" → Eti-Osa).
/// </summary>
/// <remarks>
/// <para><b>Finding the LGA:</b> a known town fills the LGA in for the customer. For an UNKNOWN town the AI suggests
/// the LGA; once the customer confirms it, it is saved here (<see cref="TownSource.AiSuggested"/>, not yet
/// <see cref="IsVerified"/>) so the AI is never asked about it again. Staff can check and correct those.</para>
/// <para>Unique per district by <see cref="SearchName"/>.</para>
/// </remarks>
public class Town : Entity<Guid>
{
    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 80;

    /// <summary>Required by EF Core.</summary>
    protected Town() { }

    private Town(Guid id, Country country, Guid regionId, Guid districtId, string name, TownSource source) : base(id)
    {
        if (regionId == Guid.Empty) throw new ArgumentException("A region is required.", nameof(regionId));
        if (districtId == Guid.Empty) throw new ArgumentException("A district is required.", nameof(districtId));

        Country = country;
        Source = source;
        IsVerified = source != TownSource.AiSuggested;
        Place(regionId, districtId);
        SetName(name);
    }

    /// <summary>The country.</summary>
    public Country Country { get; private set; }

    /// <summary>The state / region (copied from the district, for searching).</summary>
    public Guid RegionId { get; private set; }

    /// <summary>The LGA / district.</summary>
    public Guid DistrictId { get; private set; }

    /// <summary>As people write it, e.g. "Lekki Phase 1".</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>The name made easy to match: lower case, letters and digits only, single spaces ("lekki phase 1").</summary>
    public string SearchName { get; private set; } = string.Empty;

    /// <summary>Where it came from.</summary>
    public TownSource Source { get; private set; }

    /// <summary>False for an AI suggestion staff haven't checked yet. Still used: the customer confirmed it.</summary>
    public bool IsVerified { get; private set; }

    /// <summary>Adds a town from the starter list or by staff.</summary>
    /// <exception cref="ArgumentException">Empty Ids or blank name.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Name too long.</exception>
    public static Town Create(Country country, Guid regionId, Guid districtId, string name, TownSource source) =>
        new(Guid.CreateVersion7(), country, regionId, districtId, name, source);

    /// <summary>Staff confirm the town and its LGA are right.</summary>
    public void Verify() => IsVerified = true;

    /// <summary>Staff move the town to the right LGA (and mark it checked).</summary>
    /// <param name="district">The correct LGA.</param>
    /// <param name="name">Optionally a corrected spelling.</param>
    /// <exception cref="ArgumentException">Blank name.</exception>
    public void Correct(District district, string? name = null)
    {
        ArgumentNullException.ThrowIfNull(district);
        Place(district.RegionId, district.Id);
        if (!string.IsNullOrWhiteSpace(name)) SetName(name);
        Source = TownSource.Staff;
        IsVerified = true;
    }

    /// <summary>
    /// "  Lekki-Phase 1. " → "lekki phase 1": lower case, letters and digits only, single spaces, accents removed.
    /// Used for <see cref="SearchName"/> and for matching what customers type.
    /// </summary>
    public static string Normalise(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        var lastWasSpace = true;

        foreach (var c in decomposed)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) ==
                System.Globalization.UnicodeCategory.NonSpacingMark) continue;

            if (char.IsLetterOrDigit(c))
            {
                sb.Append(char.ToLowerInvariant(c));
                lastWasSpace = false;
            }
            else if (!lastWasSpace)
            {
                sb.Append(' ');
                lastWasSpace = true;
            }
        }

        return sb.ToString().TrimEnd();
    }

    private void Place(Guid regionId, Guid districtId)
    {
        RegionId = regionId;
        DistrictId = districtId;
    }

    private void SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmed = string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trimmed.Length, NameMaxLength, nameof(name));
        var search = Normalise(trimmed);
        if (search.Length == 0) throw new ArgumentException("A town name needs letters or numbers.", nameof(name));

        Name = trimmed;
        SearchName = search;
    }
}
