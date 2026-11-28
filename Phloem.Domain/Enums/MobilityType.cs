namespace Phloem.Domain.Enums;

/// <summary>How a courier gets around.</summary>
/// <remarks>Decides which documents and photos registration asks for, and later which jobs a courier is offered
/// (a bicycle isn't offered a 20 kg box) and how arrival times are estimated.</remarks>
public enum MobilityType
{
    /// <summary>Walks (short food runs only). No vehicle photos.</summary>
    OnFoot = 1,

    /// <summary>Pedal bicycle.</summary>
    Bicycle = 2,

    /// <summary>Electric bicycle (pedal-assisted; no number plate).</summary>
    EBike = 3,

    /// <summary>Motorbike or scooter (okada).</summary>
    Motorbike = 4,

    /// <summary>Keke / tricycle (auto rickshaw).</summary>
    Keke = 5,

    /// <summary>Car.</summary>
    Car = 6,

    /// <summary>Van.</summary>
    Van = 7
}
