namespace Phloem.Domain.Enums;

/// <summary>What the automatic check made of a courier's vehicle photos (advice for staff, never a decision).</summary>
public enum VehicleAiFinding
{
    /// <summary>Green tick: the right kind of vehicle, a real photo, the plate matches, not used by anyone else.</summary>
    LooksRight = 1,

    /// <summary>Something didn't fit (wrong type, plate, photo of a screen, used by someone else): staff look closely.</summary>
    NeedsLook = 2,

    /// <summary>The AI couldn't check (off, over this month's limit, failed): staff check by eye.</summary>
    NotChecked = 3,

    /// <summary>Nothing to check (on foot: no vehicle).</summary>
    NothingToCheck = 4
}
