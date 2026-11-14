using Phloem.Domain.Enums;

namespace Phloem.Domain.Entities;

/// <summary>
/// A group of states/regions in one country that cost the same to deliver to the door, e.g. "Lagos",
/// "South-West", "North-East". Admins group the <see cref="Region"/>s; each route sets a door delivery charge per
/// zone (<see cref="ShipmentZoneCharge"/>).
/// </summary>
public class DeliveryZone : Entity<Guid>
{
    /// <summary>Longest zone name.</summary>
    public const int NameMaxLength = 60;

    /// <summary>Required by EF Core.</summary>
    protected DeliveryZone() { }

    private DeliveryZone(Guid id, Country country, string name, int sortOrder) : base(id)
    {
        Country = country;
        SortOrder = sortOrder;
        Rename(name);
    }

    /// <summary>The country the zone is in.</summary>
    public Country Country { get; private set; }

    /// <summary>Shown to admins and on the price breakdown, e.g. "South-West".</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Order on admin pages (smallest first).</summary>
    public int SortOrder { get; private set; }

    /// <summary>Creates a zone.</summary>
    /// <exception cref="ArgumentException">Blank name.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Name too long.</exception>
    public static DeliveryZone Create(Country country, string name, int sortOrder) =>
        new(Guid.CreateVersion7(), country, name, sortOrder);

    /// <summary>Changes the name.</summary>
    /// <exception cref="ArgumentException">Blank name.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Name too long.</exception>
    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(name.Trim().Length, NameMaxLength, nameof(name));
        Name = name.Trim();
    }

    /// <summary>Changes the position on admin pages.</summary>
    public void MoveTo(int sortOrder) => SortOrder = sortOrder;
}
