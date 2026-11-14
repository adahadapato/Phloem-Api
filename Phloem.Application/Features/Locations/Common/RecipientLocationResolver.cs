using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Common;

/// <summary>The recipient's place, checked against Phloem's lists, and the zone used for the door delivery charge.</summary>
/// <param name="Location">State + LGA (+ town) when the customer picked them; otherwise null.</param>
/// <param name="ZoneId">The delivery zone, or null.</param>
public sealed record ResolvedLocation(RecipientLocation? Location, Guid? ZoneId);

/// <summary>
/// Turns the Ids from "Send a parcel" into a checked <see cref="RecipientLocation"/>. Older apps send only the state
/// as text ("Lagos"): then the state is matched by name, just to find its zone.
/// </summary>
public sealed class RecipientLocationResolver(IRegionRepository regions, IDistrictRepository districts, ITownRepository towns)
{
    /// <summary>Checks and resolves the recipient's location.</summary>
    /// <param name="country">The route's destination.</param>
    /// <param name="regionId">The chosen state, or null.</param>
    /// <param name="districtId">The chosen LGA (required with a state).</param>
    /// <param name="townId">The chosen known town, or null (ignored if it isn't in the LGA).</param>
    /// <param name="regionText">The state typed as text (older apps), used only when no state Id is given.</param>
    /// <param name="ct">Cancels the database calls.</param>
    /// <returns>
    /// The location; or <see cref="LocationErrors.RegionNotFound"/>, <see cref="ShipmentErrors.LocationInOtherCountry"/>,
    /// <see cref="ShipmentErrors.LocationRequired"/>, <see cref="LocationErrors.DistrictNotFound"/>,
    /// <see cref="LocationErrors.DistrictNotInRegion"/>.
    /// </returns>
    public async Task<Result<ResolvedLocation>> ResolveAsync(Country country, Guid? regionId, Guid? districtId,
                                                             Guid? townId, string? regionText, CancellationToken ct)
    {
        if (regionId is null)
        {
            if (districtId is not null) return ShipmentErrors.LocationRequired;
            return new ResolvedLocation(null, await ZoneFromTextAsync(country, regionText, ct));
        }

        var region = await regions.GetByIdAsync(regionId.Value, ct);
        if (region is null) return LocationErrors.RegionNotFound;
        if (region.Country != country) return ShipmentErrors.LocationInOtherCountry;

        if (districtId is null) return ShipmentErrors.LocationRequired;
        var district = await districts.GetByIdAsync(districtId.Value, ct);
        if (district is null) return LocationErrors.DistrictNotFound;
        if (district.RegionId != region.Id) return LocationErrors.DistrictNotInRegion;

        Guid? knownTown = null;
        if (townId is not null)
        {
            var town = await towns.GetByIdAsync(townId.Value, ct);
            if (town is not null && town.DistrictId == district.Id) knownTown = town.Id;
        }

        var location = new RecipientLocation(region.Id, region.Name, district.Id, district.Name, knownTown, region.DeliveryZoneId);
        return new ResolvedLocation(location, region.DeliveryZoneId);
    }

    /// <summary>Only the zone of a chosen state (for quotes).</summary>
    /// <returns>The zone or null; or <see cref="LocationErrors.RegionNotFound"/>, <see cref="ShipmentErrors.LocationInOtherCountry"/>.</returns>
    public async Task<Result<Guid?>> ZoneAsync(Country country, Guid? regionId, string? regionText, CancellationToken ct)
    {
        if (regionId is null) return await ZoneFromTextAsync(country, regionText, ct);

        var region = await regions.GetByIdAsync(regionId.Value, ct);
        if (region is null) return LocationErrors.RegionNotFound;
        if (region.Country != country) return ShipmentErrors.LocationInOtherCountry;
        return region.DeliveryZoneId;
    }

    /// <summary>"Lagos" / "Lagos State" / "FCT" → that state's zone; null if nothing matches.</summary>
    private async Task<Guid?> ZoneFromTextAsync(Country country, string? regionText, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(regionText)) return null;

        var search = Town.Normalise(regionText);
        if (search.EndsWith(" state", StringComparison.Ordinal)) search = search[..^" state".Length];
        if (search.Length == 0) return null;

        var list = await regions.GetByCountryAsync(country, ct);
        var match = list.FirstOrDefault(r => Town.Normalise(r.Name) == search || Town.Normalise(r.Code) == search)
                    ?? (search is "fct" or "abuja" ? list.FirstOrDefault(r => r.Code == "FC") : null);
        return match?.DeliveryZoneId;
    }
}
