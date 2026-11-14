using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Entities;

/// <summary>
/// The first level of a country's location list: a STATE in Nigeria (36 + FCT), a REGION in Ghana. Seeded, not typed
/// by customers. Belongs to one <see cref="DeliveryZone"/> (or none yet).
/// </summary>
public class Region : Entity<Guid>
{
    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 60;

    /// <summary>Longest short code.</summary>
    public const int CodeMaxLength = 10;

    /// <summary>Required by EF Core.</summary>
    protected Region() { }

    private Region(Guid id, Country country, string name, string code) : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, NameMaxLength, nameof(name));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(code.Trim().Length, CodeMaxLength, nameof(code));

        Country = country;
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
    }

    /// <summary>The country.</summary>
    public Country Country { get; private set; }

    /// <summary>e.g. "Lagos", "Federal Capital Territory".</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Short code, unique per country, e.g. "LA", "FC" (used by the seed file).</summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>The delivery zone; null until an admin puts the region in one (door delivery then costs nothing extra).</summary>
    public Guid? DeliveryZoneId { get; private set; }

    /// <summary>Creates a region (seeding).</summary>
    /// <exception cref="ArgumentException">Blank name or code.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Name or code too long.</exception>
    public static Region Create(Country country, string name, string code) =>
        new(Guid.CreateVersion7(), country, name, code);

    /// <summary>Admin → Zones: puts the region in a zone (or takes it out with null).</summary>
    /// <returns>Success; or <see cref="LocationErrors.ZoneInOtherCountry"/>.</returns>
    public Result MoveToZone(DeliveryZone? zone)
    {
        if (zone is not null && zone.Country != Country) return LocationErrors.ZoneInOtherCountry;
        DeliveryZoneId = zone?.Id;
        return Result.Success();
    }
}
