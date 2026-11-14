namespace Phloem.Application.Features.Shipments.Dtos;

/// <summary>Where to collect the parcel for home pickup.</summary>
/// <param name="AddressLine">Street and house number.</param>
/// <param name="City">City or town.</param>
/// <param name="RegionOrPostcode">Postcode (UK) or region.</param>
/// <param name="Notes">Optional notes for the driver.</param>
public sealed record ShipmentPickupInputDto(string AddressLine, string City, string RegionOrPostcode, string? Notes);
