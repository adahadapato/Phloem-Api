namespace Phloem.Domain.Enums;

/// <summary>How the parcel gets from the sender to Phloem in the ORIGIN country.</summary>
public enum ParcelHandOver
{
    /// <summary>The sender brings it to the route's drop-off hub (no extra charge).</summary>
    HubDropOff = 1,

    /// <summary>Phloem collects it from the sender's address (the route's home pickup charge).</summary>
    HomePickup = 2
}
