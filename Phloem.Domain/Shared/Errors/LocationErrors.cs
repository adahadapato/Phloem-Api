namespace Phloem.Domain.Shared.Errors;

/// <summary>Errors about states/regions, LGAs/districts, towns and delivery zones.</summary>
public static class LocationErrors
{
    /// <summary>No such state / region.</summary>
    public static readonly Error RegionNotFound = Error.NotFound(
        "Location.RegionNotFound", "That state or region wasn't found.");

    /// <summary>No such LGA / district.</summary>
    public static readonly Error DistrictNotFound = Error.NotFound(
        "Location.DistrictNotFound", "That LGA or district wasn't found.");

    /// <summary>The LGA isn't in the chosen state.</summary>
    public static readonly Error DistrictNotInRegion = Error.Validation(
        "Location.DistrictNotInRegion", "That LGA isn't in the chosen state. Please choose the LGA again.");

    /// <summary>No such town.</summary>
    public static readonly Error TownNotFound = Error.NotFound(
        "Location.TownNotFound", "That town wasn't found.");

    /// <summary>No such zone.</summary>
    public static readonly Error ZoneNotFound = Error.NotFound(
        "Location.ZoneNotFound", "That delivery zone wasn't found.");

    /// <summary>A zone with this name already exists in the country.</summary>
    public static readonly Error ZoneNameTaken = Error.Conflict(
        "Location.ZoneNameTaken", "A delivery zone with this name already exists in this country.");

    /// <summary>Zones still holding states can't be deleted.</summary>
    public static readonly Error ZoneNotEmpty = Error.Conflict(
        "Location.ZoneNotEmpty", "Move the states out of this zone before deleting it.");

    /// <summary>A region can only join a zone in its own country.</summary>
    public static readonly Error ZoneInOtherCountry = Error.Validation(
        "Location.ZoneInOtherCountry", "A state can only be in a zone of its own country.");

    /// <summary>A route's zone charge must be for its destination country.</summary>
    public static readonly Error ZoneNotOnRoute = Error.Validation(
        "Location.ZoneNotOnRoute", "This zone isn't in the country this route goes to.");

    /// <summary>The AI couldn't place the town (or AI is off).</summary>
    public static readonly Error TownNotRecognised = Error.NotFound(
        "Location.TownNotRecognised", "We couldn't find that town. Please choose the LGA yourself.");
}
