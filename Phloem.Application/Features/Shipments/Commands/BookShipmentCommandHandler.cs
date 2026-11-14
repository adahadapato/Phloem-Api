using Phloem.Domain.Enums;
using Phloem.Application.Common.Terms;
using MediatR;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Shipments.Common;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Shipments.Commands;

/// <summary>Handles <see cref="BookShipmentCommand"/>.</summary>
/// <remarks>The sender must have their date of birth and home address on their profile, and be 18 or older
/// (<see cref="UserProfile.CheckCanTrade"/>).</remarks>
public sealed class BookShipmentCommandHandler(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    IShipmentRouteRepository routes,
    IShipmentRepository shipments,
    ITownRepository towns,
    RecipientLocationResolver locations,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    TermsGate terms)
    : IRequestHandler<BookShipmentCommand, Result<BookedShipmentDto>>
{
    /// <summary>How many times to try for an unused tracking number before giving up (a bug if reached).</summary>
    private const int MaxTrackingNumberAttempts = 10;

    /// <summary>
    /// 1. Load the sender and check they can send parcels. 2. Load the route. 3. Check the recipient's state and LGA.
    /// 4. Make a tracking number. 5. <see cref="Shipment.Book"/> (all rules in Domain). 6. Save a town we didn't know
    /// (so the AI is never asked about it again). 7. Save.
    /// </summary>
    /// <param name="command">The booking form.</param>
    /// <param name="ct">Cancels the database calls.</param>
    /// <returns>
    /// The booking; or <see cref="UserProfileErrors.NotFound"/>, <see cref="UserProfileErrors.PersonalDetailsRequired"/>,
    /// <see cref="UserProfileErrors.TooYoung"/>, <see cref="ShipmentErrors.RouteNotAvailable"/>, a location error from
    /// <see cref="RecipientLocationResolver"/>, or any booking error from <see cref="Shipment.Book"/>.
    /// </returns>
    /// <exception cref="InvalidOperationException">Called without a signed-in user, or no free tracking number.</exception>
    public async Task<Result<BookedShipmentDto>> Handle(BookShipmentCommand command, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new InvalidOperationException("This action requires a signed-in user.");

        var now = time.GetUtcNow().UtcDateTime;                              // NEW: moved up

        var sender = await profiles.GetByIdAsync(userId, ct);
        if (sender is null) return UserProfileErrors.NotFound;

        // NEW: date of birth + home address filled in, and 18 or older
        var canTrade = sender.CheckCanTrade(DateOnly.FromDateTime(now));
        if (canTrade.IsFailure) return canTrade.Error;

        var route = await routes.GetByCountriesAsync(command.FromCountry, command.ToCountry, ct);
        if (route is null) return ShipmentErrors.RouteNotAvailable;

        var place = await locations.ResolveAsync(command.ToCountry, command.RecipientRegionId, command.RecipientDistrictId,
                                                 command.RecipientTownId, command.RecipientRegionOrPostcode, ct);
        if (place.IsFailure) return place.Error;

        var trackingNumber = await NewTrackingNumberAsync(now, ct);

        var recipient = new ShipmentRecipient(
            command.RecipientName,
            PhoneNumber.Create(command.RecipientPhone),
            command.RecipientAddressLine ?? string.Empty,
            command.RecipientCity,
            // With a state from the list, store its proper name ("Lagos"), not what was typed
            place.Value.Location?.RegionName ?? command.RecipientRegionOrPostcode,
            place.Value.Location);

        var items = command.Items.Select(i =>
            new ShipmentItemDetails(i.Category, i.Description, i.Quantity, i.UnitDeclaredValue));

        var options = new ParcelOptions(command.Speed, command.IsFragile, command.HandOver, command.Delivery, place.Value.ZoneId);
        var pickup = command.Pickup is null
            ? null
            : new ShipmentPickup(command.Pickup.AddressLine, command.Pickup.City, command.Pickup.RegionOrPostcode, command.Pickup.Notes);

        var booked = Shipment.Book(trackingNumber, sender, PhoneNumber.Create(command.SenderPhone), route,
                                   recipient, items, ParcelInputs.ToBoxes(command.Boxes, command.EstimatedWeightKg),
                                   options, pickup, command.ConfirmedNoProhibitedItems, now);
        if (booked.IsFailure) return booked.Error;

        await RememberTownAsync(place.Value.Location, command.ToCountry, command.RecipientCity, ct);

        shipments.Add(booked.Value);

        // Proof of "I accept the shipping terms" (ticked: the validator requires it), with the tracking number
        await terms.RecordAsync(userId, LegalDocumentType.Terms, AcceptanceContext.SendParcel, trackingNumber, ct);

        await unitOfWork.SaveChangesAsync(ct);

        return BookedShipmentDto.From(booked.Value, route);
    }

    /// <summary>
    /// A town the customer typed (with the LGA they confirmed) that isn't on our list yet: save it, unchecked, so the
    /// next customer gets it as a suggestion and the AI isn't asked again. Staff check it on Admin → Zones.
    /// </summary>
    private async Task RememberTownAsync(RecipientLocation? location, Country country, string city, CancellationToken ct)
    {
        if (location is null || location.TownId is not null) return;

        var name = string.Join(' ', city.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var search = Town.Normalise(name);
        if (search.Length < 2 || name.Length > Town.NameMaxLength) return;
        if (search == Town.Normalise(location.DistrictName)) return;              // the LGA's own name
        if (await towns.FindAsync(location.RegionId, search, ct) is not null) return;

        towns.Add(Town.Create(country, location.RegionId, location.DistrictId, name, TownSource.AiSuggested));
    }

    /// <summary>
    /// "PHS-yyMMdd-######" (date + 6 random digits), unused in the database.
    /// The database's unique index is the final guard.
    /// </summary>
    /// <param name="utcNow">The current time (for the date part).</param>
    /// <param name="ct">Cancels the database calls.</param>
    /// <returns>An unused tracking number.</returns>
    /// <exception cref="InvalidOperationException">No free number after several tries.</exception>
    private async Task<string> NewTrackingNumberAsync(DateTime utcNow, CancellationToken ct)
    {
        for (var attempt = 0; attempt < MaxTrackingNumberAttempts; attempt++)
        {
            var number = $"PHS-{utcNow:yyMMdd}-{Random.Shared.Next(100_000, 1_000_000)}";
            if (!await shipments.TrackingNumberExistsAsync(number, ct)) return number;
        }

        throw new InvalidOperationException("Couldn't generate a unique tracking number.");
    }
}