namespace Phloem.Domain.Shared.Errors;

/// <summary>Business-rule failures for courier registration (vehicle details so far). Nothing here is thrown.</summary>
/// <remarks>ErrorType decides the HTTP status: Validation 400, NotFound 404, Conflict 409.</remarks>
public static class CourierErrors
{
    /// <summary>A motorbike, keke, car or van without its number.</summary>
    public static readonly Error RegistrationRequired = Error.Validation(
        "Courier.RegistrationRequired", "Please enter the vehicle's registration number (as on the number plate).");

    /// <summary>The number has no letters or digits, or is too long.</summary>
    public static readonly Error RegistrationInvalid = Error.Validation(
        "Courier.RegistrationInvalid", "That registration number doesn't look right. Please type it as on the number plate.");

    /// <summary>A vehicle without both photos.</summary>
    public static readonly Error PhotosRequired = Error.Validation(
        "Courier.PhotosRequired", "Please take two photos: the front (with the number plate showing) and the side.");

    /// <summary>No such vehicle details, or in a country the staff member doesn't cover.</summary>
    public static readonly Error VehicleNotFound = Error.NotFound(
        "Courier.VehicleNotFound", "Those vehicle details weren't found.");

    /// <summary>Already decided, or the courier has sent newer details since.</summary>
    public static readonly Error VehicleNoLongerWaiting = Error.Conflict(
        "Courier.VehicleNoLongerWaiting", "This has already been decided, or the courier has sent newer details since.");

    /// <summary>Rejecting without saying why (the courier sees the reason).</summary>
    public static readonly Error ReasonRequired = Error.Validation(
        "Courier.ReasonRequired", "Please say why, so the courier knows what to fix.");
}
