namespace Phloem.Domain.Models;

/// <summary>Where Phloem collects a parcel for home pickup (in the ORIGIN country).</summary>
/// <param name="AddressLine">Street and house number.</param>
/// <param name="City">City or town.</param>
/// <param name="RegionOrPostcode">Postcode (UK) or region/state.</param>
/// <param name="Notes">Optional: "Ring the top bell", best days or times.</param>
public sealed record ShipmentPickup(string AddressLine, string City, string RegionOrPostcode, string? Notes);
