namespace Phloem.Domain.Enums;

/// <summary>Whose figures a <see cref="Entities.ShipmentBox"/> holds.</summary>
public enum ParcelBoxKind
{
    /// <summary>What the sender entered when booking (used for the ESTIMATED price).</summary>
    Declared = 1,

    /// <summary>What staff weighed and measured at the hub (used for the FINAL price).</summary>
    Measured = 2
}
