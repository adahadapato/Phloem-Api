namespace Phloem.Domain.Enums;

/// <summary>What a review is about.</summary>
public enum ReviewKind
{
    /// <summary>A delivered food order (rates the shop).</summary>
    Order = 1,

    /// <summary>A delivered parcel (rates Phloem's parcel service).</summary>
    Parcel = 2
}
