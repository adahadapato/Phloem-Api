namespace Phloem.Domain.Enums;

/// <summary>Where a <see cref="Entities.Town"/> on the town list came from.</summary>
public enum TownSource
{
    /// <summary>Phloem's starter list (seeded).</summary>
    Seeded = 1,

    /// <summary>A customer typed a town we didn't know; the AI suggested its LGA and the customer confirmed it.</summary>
    AiSuggested = 2,

    /// <summary>Added or corrected by staff.</summary>
    Staff = 3
}
