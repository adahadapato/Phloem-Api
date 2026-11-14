namespace Phloem.Domain.Entities;

/// <summary>
/// The second level of a country's location list: a Local Government Area (LGA) in Nigeria (774), a district in Ghana.
/// Seeded, not typed by customers.
/// </summary>
public class District : Entity<Guid>
{
    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 80;

    /// <summary>Required by EF Core.</summary>
    protected District() { }

    private District(Guid id, Guid regionId, string name) : base(id)
    {
        if (regionId == Guid.Empty) throw new ArgumentException("A region is required.", nameof(regionId));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, NameMaxLength, nameof(name));

        RegionId = regionId;
        Name = name.Trim();
    }

    /// <summary>The state / region it is in.</summary>
    public Guid RegionId { get; private set; }

    /// <summary>e.g. "Eti-Osa".</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Creates a district (seeding).</summary>
    /// <exception cref="ArgumentException">Empty region or blank name.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Name too long.</exception>
    public static District Create(Guid regionId, string name) => new(Guid.CreateVersion7(), regionId, name);
}
