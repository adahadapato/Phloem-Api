using Phloem.Domain.Entities;
using Phloem.Domain.ValueObjects;

namespace Phloem.Domain.Models;

/// <summary>
/// Step 3 of the "Send a parcel" form: who receives the parcel and where. An INPUT for
/// <see cref="Shipment.Book"/>; the values are copied onto the shipment. The country is the route's
/// destination, so it isn't asked for.
/// </summary>
/// <param name="FullName">The recipient's full name.</param>
/// <param name="Phone">The recipient's phone (the courier calls it).</param>
/// <param name="AddressLine">Street and house number. May be blank when the recipient collects from our hub.</param>
/// <param name="City">City, town or area (e.g. "Lekki").</param>
/// <param name="RegionOrPostcode">Region/state (Ghana / Nigeria, e.g. "Lagos") or postcode (UK).</param>
/// <param name="Location">
/// The state, LGA and town picked from Phloem's location lists; null where a country has no lists (the UK).
/// </param>
public sealed record ShipmentRecipient(
    string FullName,
    PhoneNumber Phone,
    string AddressLine,
    string City,
    string RegionOrPostcode,
    RecipientLocation? Location = null);
