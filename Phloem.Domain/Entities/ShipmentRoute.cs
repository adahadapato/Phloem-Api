using Phloem.Domain.Enums;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Entities;

/// <summary>
/// One shipping direction set up by an admin, e.g. Ghana → United Kingdom, with its drop-off hub,
/// an on/off switch, and a price per <see cref="DeliverySpeed"/>.
/// </summary>
/// <remarks>
/// <para><b>Routes are data:</b> adding Ghana ⇄ Nigeria later is just a new route, no code change.
/// UK → Ghana and Ghana → UK are two separate routes (prices and hubs differ).</para>
/// <para><b>Price</b> (see <see cref="Quote"/>) = base charge + price per kg × chargeable weight, plus the
/// fragile charge, the home pickup charge and the destination zone's door delivery charge when they apply.
/// Each box is charged as the HIGHER of its real weight and its volume weight (L × W × H ÷ <see cref="VolumeDivisor"/>),
/// ROUNDED UP to the next <see cref="WeightStepKg"/> (7.2 kg → 7.5 kg). All amounts are in the
/// ORIGIN country's currency, because the sender pays where the parcel is handed over.</para>
/// <para>A new route starts switched OFF, so the admin can add rates before customers see it.
/// A speed with no rate isn't offered on the route.</para>
/// <para>Bad input (same country twice, blank hub address, negative amounts) is checked by validators
/// first, so it THROWS here.</para>
/// </remarks>
public class ShipmentRoute : Entity<Guid>
{
    /// <summary>Weights are rounded UP to a multiple of this before pricing (courier practice).</summary>
    public const decimal WeightStepKg = ParcelBox.WeightStepKg;

    /// <summary>Longest drop-off hub address.</summary>
    public const int DropOffAddressMaxLength = 300;

    /// <summary>Longest opening-hours text, e.g. "Mon–Sat, 9am–6pm".</summary>
    public const int DropOffHoursMaxLength = 200;

    /// <summary>The usual air-freight divisor: L × W × H (cm) ÷ 5000 = volume weight (kg).</summary>
    public const int DefaultVolumeDivisor = 5000;

    /// <summary>Smallest divisor an admin can set (smaller = big boxes cost more).</summary>
    public const int MinVolumeDivisor = 1000;

    /// <summary>Largest divisor an admin can set.</summary>
    public const int MaxVolumeDivisor = 10000;

    private readonly List<ShipmentRate> _rates = new();
    private readonly List<ShipmentZoneCharge> _zoneCharges = new();

    /// <summary>Required by EF Core.</summary>
    protected ShipmentRoute() { }

    private ShipmentRoute(Guid id, Country fromCountry, Country toCountry, string dropOffAddress, string dropOffHours)
        : base(id)
    {
        FromCountry = fromCountry;
        ToCountry = toCountry;
        IsActive = false;
        VolumeDivisor = DefaultVolumeDivisor;
        SetDropOff(dropOffAddress, dropOffHours);
    }

    /// <summary>Where parcels are sent FROM (and where the sender drops them off and pays).</summary>
    public Country FromCountry { get; private set; }

    /// <summary>Where parcels are sent TO.</summary>
    public Country ToCountry { get; private set; }

    /// <summary>The origin country's currency; all prices are in it.</summary>
    public Currency Currency => FromCountry.ToCurrency();

    /// <summary>The hub address where senders drop parcels off (shown in the app after booking).</summary>
    public string DropOffAddress { get; private set; } = string.Empty;

    /// <summary>The hub's opening hours, e.g. "Mon–Sat, 9am–6pm".</summary>
    public string DropOffHours { get; private set; } = string.Empty;

    /// <summary>True = customers can book on this route.</summary>
    public bool IsActive { get; private set; }

    /// <summary>The price for each offered speed.</summary>
    public virtual IReadOnlyCollection<ShipmentRate> Rates => _rates.AsReadOnly();

    // ---------- Parcel options (admin) ----------

    /// <summary>L × W × H (cm) ÷ this = a box's volume weight (kg). Usually 5000.</summary>
    public int VolumeDivisor { get; private set; }

    /// <summary>Added when the sender ticks "Fragile: handle with care" (0 = free).</summary>
    public decimal FragileCharge { get; private set; }

    /// <summary>Added for home pickup; null = home pickup isn't offered on this route.</summary>
    public decimal? HomePickupCharge { get; private set; }

    /// <summary>Destination hub where recipients can collect parcels; null = collection isn't offered.</summary>
    public string? CollectionHubAddress { get; private set; }

    /// <summary>The collection hub's opening hours; null when there is no collection hub.</summary>
    public string? CollectionHubHours { get; private set; }

    /// <summary>Door delivery charge per zone of the destination country.</summary>
    public virtual IReadOnlyCollection<ShipmentZoneCharge> ZoneCharges => _zoneCharges.AsReadOnly();

    /// <summary>Can senders ask us to collect from their home?</summary>
    public bool OffersHomePickup => HomePickupCharge is not null;

    /// <summary>Can recipients collect from our destination hub?</summary>
    public bool OffersHubCollection => CollectionHubAddress is not null;

    // =====================================================================
    // Admin
    // =====================================================================

    /// <summary>Creates a route, switched OFF until the admin activates it.</summary>
    /// <param name="fromCountry">Origin country.</param>
    /// <param name="toCountry">Destination country; must differ from the origin.</param>
    /// <param name="dropOffAddress">The origin hub's address.</param>
    /// <param name="dropOffHours">The origin hub's opening hours.</param>
    /// <exception cref="ArgumentException">Same country twice, or blank text.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Text too long.</exception>
    public static ShipmentRoute Create(Country fromCountry, Country toCountry, string dropOffAddress, string dropOffHours)
    {
        if (fromCountry == toCountry)
            throw new ArgumentException("A route must go between two different countries.", nameof(toCountry));

        return new ShipmentRoute(Guid.CreateVersion7(), fromCountry, toCountry, dropOffAddress, dropOffHours);
    }

    /// <summary>Changes the drop-off hub details.</summary>
    /// <param name="dropOffAddress">The hub's address.</param>
    /// <param name="dropOffHours">The hub's opening hours.</param>
    /// <exception cref="ArgumentException">Blank text.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Text too long.</exception>
    public void UpdateDropOff(string dropOffAddress, string dropOffHours) => SetDropOff(dropOffAddress, dropOffHours);

    /// <summary>Sets (or changes) the price and transit time for one speed.</summary>
    /// <param name="speed">The speed.</param>
    /// <param name="baseCharge">Fixed amount per parcel; 0 or more.</param>
    /// <param name="pricePerKg">Amount per chargeable kg; 0 or more.</param>
    /// <param name="minTransitDays">Fewest days in transit; at least 1.</param>
    /// <param name="maxTransitDays">Most days in transit; at least the minimum, at most 90.</param>
    /// <exception cref="ArgumentOutOfRangeException">Bad amounts or days (the validator checks first).</exception>
    public void SetRate(DeliverySpeed speed, decimal baseCharge, decimal pricePerKg, int minTransitDays, int maxTransitDays)
    {
        var existing = _rates.FirstOrDefault(r => r.Speed == speed);
        if (existing is null) _rates.Add(new ShipmentRate(Id, speed, baseCharge, pricePerKg, minTransitDays, maxTransitDays));
        else existing.Update(baseCharge, pricePerKg, minTransitDays, maxTransitDays);
    }

    /// <summary>Stops offering a speed on this route. Removing one that isn't offered is fine.</summary>
    /// <param name="speed">The speed.</param>
    public void RemoveRate(DeliverySpeed speed)
    {
        var existing = _rates.FirstOrDefault(r => r.Speed == speed);
        if (existing is not null) _rates.Remove(existing);
    }

    /// <summary>Switches the route on so customers can book.</summary>
    /// <returns>Success; or <see cref="ShipmentErrors.RouteHasNoRates"/> if no speed has a price yet.</returns>
    public Result Activate()
    {
        if (_rates.Count == 0) return ShipmentErrors.RouteHasNoRates;
        IsActive = true;
        return Result.Success();
    }

    /// <summary>Switches the route off. Existing shipments carry on; no new bookings.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Admin → Routes: size divisor, fragile charge and home pickup.</summary>
    /// <param name="volumeDivisor"><see cref="MinVolumeDivisor"/>–<see cref="MaxVolumeDivisor"/> (usually 5000).</param>
    /// <param name="fragileCharge">0 or more.</param>
    /// <param name="homePickupCharge">0 or more; null switches home pickup off.</param>
    /// <exception cref="ArgumentOutOfRangeException">A figure outside its limits.</exception>
    public void SetParcelOptions(int volumeDivisor, decimal fragileCharge, decimal? homePickupCharge)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(volumeDivisor, MinVolumeDivisor);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(volumeDivisor, MaxVolumeDivisor);
        ArgumentOutOfRangeException.ThrowIfNegative(fragileCharge);
        if (homePickupCharge is not null) ArgumentOutOfRangeException.ThrowIfNegative(homePickupCharge.Value);

        VolumeDivisor = volumeDivisor;
        FragileCharge = decimal.Round(fragileCharge, 2, MidpointRounding.AwayFromZero);
        HomePickupCharge = homePickupCharge is null ? null : decimal.Round(homePickupCharge.Value, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Admin → Routes: the destination hub where recipients can collect. Both blank = no collection.</summary>
    /// <param name="address">The hub's address, or null/blank.</param>
    /// <param name="hours">Its opening hours, or null/blank.</param>
    /// <exception cref="ArgumentException">Only one of the two given.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Text too long.</exception>
    public void SetCollectionHub(string? address, string? hours)
    {
        var noAddress = string.IsNullOrWhiteSpace(address);
        var noHours = string.IsNullOrWhiteSpace(hours);
        if (noAddress && noHours)
        {
            CollectionHubAddress = null;
            CollectionHubHours = null;
            return;
        }
        if (noAddress || noHours)
            throw new ArgumentException("Give the collection hub's address AND opening hours, or neither.", nameof(address));

        ArgumentOutOfRangeException.ThrowIfGreaterThan(address!.Trim().Length, DropOffAddressMaxLength, nameof(address));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hours!.Trim().Length, DropOffHoursMaxLength, nameof(hours));
        CollectionHubAddress = address.Trim();
        CollectionHubHours = hours.Trim();
    }

    /// <summary>Admin → Routes: the door delivery charge for a zone of the destination country.</summary>
    /// <param name="zone">A zone in <see cref="ToCountry"/>.</param>
    /// <param name="doorDeliveryCharge">0 or more.</param>
    /// <returns>Success; or <see cref="LocationErrors.ZoneNotOnRoute"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Negative charge.</exception>
    public Result SetZoneCharge(DeliveryZone zone, decimal doorDeliveryCharge)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentOutOfRangeException.ThrowIfNegative(doorDeliveryCharge);
        if (zone.Country != ToCountry) return LocationErrors.ZoneNotOnRoute;

        var existing = _zoneCharges.FirstOrDefault(c => c.DeliveryZoneId == zone.Id);
        if (existing is null) _zoneCharges.Add(new ShipmentZoneCharge(Id, zone.Id, doorDeliveryCharge));
        else existing.Update(doorDeliveryCharge);
        return Result.Success();
    }

    /// <summary>Admin → Routes: removes a zone's charge (door delivery there then costs nothing extra).</summary>
    public void RemoveZoneCharge(Guid deliveryZoneId)
    {
        var existing = _zoneCharges.FirstOrDefault(c => c.DeliveryZoneId == deliveryZoneId);
        if (existing is not null) _zoneCharges.Remove(existing);
    }

    // =====================================================================
    // Pricing
    // =====================================================================

    /// <summary>Is this speed offered on this route?</summary>
    /// <param name="speed">The speed.</param>
    public bool Offers(DeliverySpeed speed) => _rates.Any(r => r.Speed == speed);

    /// <summary>A weight ROUNDED UP to the next <see cref="WeightStepKg"/>.</summary>
    /// <param name="weightKg">A weight in kg.</param>
    public static decimal ChargeableWeight(decimal weightKg) => ParcelBox.RoundUp(weightKg);

    /// <summary>The door delivery charge for a zone (0 for no zone, or a zone without a charge).</summary>
    public decimal DoorDeliveryChargeFor(Guid? deliveryZoneId) =>
        deliveryZoneId is null ? 0m
            : _zoneCharges.FirstOrDefault(c => c.DeliveryZoneId == deliveryZoneId)?.DoorDeliveryCharge ?? 0m;

    /// <summary>"Send a parcel" → the price, part by part, for these boxes and choices. The route must be ON.</summary>
    /// <param name="boxes">1 to <see cref="ParcelBox.MaxLines"/> box lines.</param>
    /// <param name="options">Speed, fragile, hand-over, delivery and zone.</param>
    /// <returns>
    /// The breakdown; or <see cref="ShipmentErrors.RouteNotAvailable"/>, <see cref="ShipmentErrors.SpeedNotOffered"/>,
    /// <see cref="ShipmentErrors.NoBoxes"/>, <see cref="ShipmentErrors.TooHeavy"/>,
    /// <see cref="ShipmentErrors.HomePickupNotOffered"/>, <see cref="ShipmentErrors.HubCollectionNotOffered"/>.
    /// </returns>
    /// <exception cref="ArgumentException">A box outside its limits, or too many lines (validators check first).</exception>
    public Result<ParcelPriceBreakdown> Quote(IEnumerable<ParcelBox> boxes, ParcelOptions options)
    {
        if (!IsActive) return ShipmentErrors.RouteNotAvailable;
        return Price(boxes, options);
    }

    /// <summary>
    /// The price with today's charges, whether or not the route is ON (used at the hub: the parcel is already there).
    /// </summary>
    /// <inheritdoc cref="Quote"/>
    internal Result<ParcelPriceBreakdown> Price(IEnumerable<ParcelBox> boxes, ParcelOptions options)
    {
        ArgumentNullException.ThrowIfNull(boxes);
        ArgumentNullException.ThrowIfNull(options);

        var lines = boxes.ToList();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(lines.Count, ParcelBox.MaxLines, nameof(boxes));
        foreach (var box in lines) box.EnsureValid();

        if (lines.Count == 0) return ShipmentErrors.NoBoxes;

        var rate = _rates.FirstOrDefault(r => r.Speed == options.Speed);
        if (rate is null) return ShipmentErrors.SpeedNotOffered(options.Speed);

        if (options.HandOver == ParcelHandOver.HomePickup && !OffersHomePickup) return ShipmentErrors.HomePickupNotOffered;
        if (options.Delivery == ParcelDelivery.CollectFromHub && !OffersHubCollection) return ShipmentErrors.HubCollectionNotOffered;

        var totalWeight = lines.Sum(b => b.TotalWeightKg);
        if (totalWeight > Shipment.MaxWeightKg) return ShipmentErrors.TooHeavy;

        var charges = lines
            .Select(b => new ParcelBoxCharge(b.WeightKg, b.VolumeWeightKg(VolumeDivisor), b.ChargeableWeightKgEach(VolumeDivisor),
                                             b.Quantity, b.ChargeableWeightKg(VolumeDivisor)))
            .ToList();
        var chargeable = charges.Sum(c => c.ChargeableWeightKg);

        var freight = decimal.Round(rate.BaseCharge + rate.PricePerKg * chargeable, 2, MidpointRounding.AwayFromZero);
        var fragile = options.IsFragile ? FragileCharge : 0m;
        var pickup = options.HandOver == ParcelHandOver.HomePickup ? HomePickupCharge!.Value : 0m;
        var door = options.Delivery == ParcelDelivery.ToDoor ? DoorDeliveryChargeFor(options.DeliveryZoneId) : 0m;

        return new ParcelPriceBreakdown(Currency, charges, totalWeight, chargeable, rate.BaseCharge, rate.PricePerKg,
                                        freight, fragile, pickup, door, rate.MinTransitDays, rate.MaxTransitDays);
    }

    /// <exception cref="ArgumentException">Blank text.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Text too long.</exception>
    private void SetDropOff(string dropOffAddress, string dropOffHours)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dropOffAddress);
        ArgumentException.ThrowIfNullOrWhiteSpace(dropOffHours);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dropOffAddress.Trim().Length, DropOffAddressMaxLength, nameof(dropOffAddress));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dropOffHours.Trim().Length, DropOffHoursMaxLength, nameof(dropOffHours));

        DropOffAddress = dropOffAddress.Trim();
        DropOffHours = dropOffHours.Trim();
    }
}