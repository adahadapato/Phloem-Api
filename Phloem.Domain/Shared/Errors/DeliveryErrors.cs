namespace Phloem.Domain.Shared.Errors;

/// <summary>
/// Business-rule failures for couriers and proof of delivery (food orders and parcels). Nothing here is thrown.
/// </summary>
/// <remarks>ErrorType decides the HTTP status: Validation 400, Forbidden 403, NotFound 404, Conflict 409.</remarks>
public static class DeliveryErrors
{
    // ---------- Choosing a courier ----------

    /// <summary>The chosen person isn't a courier (any more), or their account is suspended or deleted.</summary>
    public static readonly Error CourierNotFound = Error.NotFound(
        "Delivery.CourierNotFound", "That courier wasn't found. Please choose another one.");

    /// <summary>The courier works in a different country from the delivery address.</summary>
    public static readonly Error CourierInAnotherCountry = Error.Validation(
        "Delivery.CourierInAnotherCountry", "That courier doesn't deliver in this country. Please choose another one.");

    /// <summary>Changing the courier of something that isn't out for delivery.</summary>
    public static readonly Error NotOutForDelivery = Error.Conflict(
        "Delivery.NotOutForDelivery", "The courier can only be changed while it's out for delivery.");

    // ---------- Delivering ----------

    /// <summary>
    /// Marking delivered something that isn't assigned to the caller. Same answer as "not found" in the handlers, so
    /// couriers can't learn about other people's deliveries; used by the Domain as a safety net.
    /// </summary>
    public static readonly Error NotYourDelivery = Error.NotFound(
        "Delivery.NotFound", "That delivery wasn't found in your deliveries.");

    /// <summary>Left with a neighbour without saying which one.</summary>
    public static readonly Error SayWhichNeighbour = Error.Validation(
        "Delivery.SayWhichNeighbour", "Please say which neighbour took it, e.g. \"Mrs Ade at No. 14\".");

    // ---------- Door safety ----------

    /// <summary>Handing over in person without the customer's PIN.</summary>
    public static readonly Error PinRequired = Error.Validation(
        "Delivery.PinRequired",
        "Ask the customer for their 4-digit handover PIN (it's in their Phloem app) and type it in. If nobody can give " +
        "it, choose another way you left it (e.g. front door) and take the photo.");

    /// <summary>The PIN didn't match.</summary>
    /// <param name="triesLeft">Tries left before the PIN stops working.</param>
    public static Error WrongPin(int triesLeft) => Error.Validation(
        "Delivery.WrongPin",
        $"That PIN isn't right. Please check it with the customer ({triesLeft} {(triesLeft == 1 ? "try" : "tries")} left).");

    /// <summary>Too many wrong PINs.</summary>
    public static readonly Error PinLocked = Error.Validation(
        "Delivery.PinLocked",
        "Too many wrong PINs, so the PIN no longer works for this delivery. Leave it safely (e.g. front door) with a " +
        "photo, or contact Phloem.");

    /// <summary>Raising a concern about a delivery that isn't yours, or isn't out for delivery.</summary>
    public static readonly Error ConcernNotPossible = Error.NotFound(
        "Delivery.ConcernNotPossible", "That delivery wasn't found among your deliveries on their way.");

    /// <summary>A concern that doesn't exist (or another country's).</summary>
    public static readonly Error ConcernNotFound = Error.NotFound(
        "Delivery.ConcernNotFound", "That alert wasn't found.");

    /// <summary>Closing a closed concern.</summary>
    public static readonly Error ConcernAlreadyClosed = Error.Conflict(
        "Delivery.ConcernAlreadyClosed", "This alert has already been dealt with.");
}
