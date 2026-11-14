namespace Phloem.Domain.Enums;

/// <summary>How the parcel reaches the recipient in the DESTINATION country.</summary>
public enum ParcelDelivery
{
    /// <summary>A courier takes it to the recipient's door (the zone's door delivery charge).</summary>
    ToDoor = 1,

    /// <summary>The recipient collects it from the route's collection hub (no delivery charge).</summary>
    CollectFromHub = 2
}
