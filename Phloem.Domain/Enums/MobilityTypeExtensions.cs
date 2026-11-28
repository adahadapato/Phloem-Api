namespace Phloem.Domain.Enums;

/// <summary>What each <see cref="MobilityType"/> needs at registration, and how the AI's word for a vehicle maps to it.</summary>
public static class MobilityTypeExtensions
{
    /// <summary>The words the vehicle check's AI answers with (<c>vehicleType</c>).</summary>
    public static readonly IReadOnlyList<string> AiVehicleWords =
        ["bicycle", "ebike", "motorbike", "keke", "car", "van", "other", "none"];

    /// <summary>True for vehicles with a number plate: the registration number is required and checked.</summary>
    public static bool NeedsRegistration(this MobilityType mobility) =>
        mobility is MobilityType.Motorbike or MobilityType.Keke or MobilityType.Car or MobilityType.Van;

    /// <summary>True for everything except walking: a front and a side photo are required.</summary>
    public static bool NeedsPhotos(this MobilityType mobility) => mobility != MobilityType.OnFoot;

    /// <summary>What couriers and staff read, e.g. Keke → "Keke (tricycle)".</summary>
    public static string DisplayName(this MobilityType mobility) => mobility switch
    {
        MobilityType.OnFoot => "On foot",
        MobilityType.Bicycle => "Bicycle",
        MobilityType.EBike => "E-bike",
        MobilityType.Motorbike => "Motorbike",
        MobilityType.Keke => "Keke (tricycle)",
        MobilityType.Car => "Car",
        MobilityType.Van => "Van",
        _ => mobility.ToString()
    };

    /// <summary>
    /// True when the AI's word for what's in the photo fits the type the courier chose. Bicycles and e-bikes count
    /// as each other (they look alike in a photo); everything else must match exactly.
    /// </summary>
    /// <param name="mobility">What the courier chose.</param>
    /// <param name="aiWord">The AI's <c>vehicleType</c> (one of <see cref="AiVehicleWords"/>), any case.</param>
    public static bool Matches(this MobilityType mobility, string? aiWord) =>
        (mobility, aiWord?.Trim().ToLowerInvariant()) switch
        {
            (MobilityType.Bicycle, "bicycle" or "ebike") => true,
            (MobilityType.EBike, "bicycle" or "ebike") => true,
            (MobilityType.Motorbike, "motorbike") => true,
            (MobilityType.Keke, "keke") => true,
            (MobilityType.Car, "car") => true,
            (MobilityType.Van, "van") => true,
            _ => false
        };
}
