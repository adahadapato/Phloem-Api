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

    // ---------- Registration ----------

    /// <summary>Changing documents or sending again after approval.</summary>
    public static readonly Error AlreadyApproved = Error.Conflict(
        "Courier.AlreadyApproved",
        "You're already an approved courier. To change a document, please contact Phloem through Contact us.");

    /// <summary>Sending again while staff are checking it.</summary>
    public static readonly Error AlreadyWaiting = Error.Conflict(
        "Courier.AlreadyWaiting", "Your registration is already with Phloem staff. We'll email you when it's checked.");

    /// <summary>No date of birth on the profile.</summary>
    public static readonly Error DateOfBirthRequired = Error.Validation(
        "Courier.DateOfBirthRequired", "Please add your date of birth on My account → Edit profile first.");

    /// <summary>Under 18.</summary>
    public static readonly Error TooYoung = Error.Validation(
        "Courier.TooYoung", "Couriers must be 18 or over.");

    /// <summary>No vehicle details yet.</summary>
    public static readonly Error VehicleRequired = Error.Validation(
        "Courier.VehicleRequired", "Please add how you get around (your vehicle details) first.");

    /// <summary>The vehicle details were rejected and not sent again.</summary>
    public static readonly Error VehicleRejected = Error.Validation(
        "Courier.VehicleRejected", "Your vehicle details weren't approved. Please send them again first.");

    /// <summary>A passport photo sent as a PDF.</summary>
    public static readonly Error PhotoMustBeImage = Error.Validation(
        "Courier.PhotoMustBeImage", "Your passport photograph must be a photo, not a PDF.");

    /// <summary>The file isn't a photo or PDF we can read.</summary>
    public static readonly Error DocumentFormat = Error.Validation(
        "Courier.DocumentFormat", "Please take a photo of the document, or upload a PDF, JPEG or PNG file.");

    /// <summary>No registration (staff side), or in a country the person doesn't cover.</summary>
    public static readonly Error RegistrationNotFound = Error.NotFound(
        "Courier.RegistrationNotFound", "That courier registration wasn't found.");

    /// <summary>Already decided, or not sent.</summary>
    public static readonly Error RegistrationNoLongerWaiting = Error.Conflict(
        "Courier.RegistrationNoLongerWaiting", "This registration has already been decided, or hasn't been sent.");

    /// <summary>A seller choosing "I'll deliver it myself" without an approved courier registration.</summary>
    public static readonly Error SellerNotApprovedCourier = Error.Validation(
        "Courier.SellerNotApproved",
        "To deliver orders yourself, register as a courier first (in the app: My account → Become a courier). " +
        "Until you're approved, please choose a courier.");

    /// <summary>A document number is missing.</summary>
    /// <param name="type">The document.</param>
    /// <param name="country">The country.</param>
    public static Error NumberRequired(Enums.CourierDocumentType type, Enums.Country country) => Error.Validation(
        "Courier.NumberRequired",
        $"Please type the number of your {Rules.CourierRequirements.DocumentName(type, country)}.");

    /// <summary>A document number doesn't fit the country's format.</summary>
    /// <param name="type">The document.</param>
    /// <param name="country">The country.</param>
    public static Error NumberInvalid(Enums.CourierDocumentType type, Enums.Country country) => Error.Validation(
        "Courier.NumberInvalid", $"That number doesn't look right. {Rules.CourierRequirements.NumberHelp(type, country)}");

    /// <summary>Sending with documents still missing.</summary>
    /// <param name="names">What's missing, in words.</param>
    public static Error DocumentsMissing(IEnumerable<string> names) => Error.Validation(
        "Courier.DocumentsMissing", $"Please add: {string.Join(", ", names)}.");
}
