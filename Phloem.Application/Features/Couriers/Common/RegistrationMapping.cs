using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Rules;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>Turns a courier registration into what the app ("Become a courier") and Admin → Couriers show.</summary>
public static class RegistrationMapping
{
    /// <summary>The documents to show: the ones needed for the country and vehicle (before the vehicle is known:
    /// the passport photo, plus the NIN in Nigeria).</summary>
    public static IReadOnlyList<CourierDocumentType> DocumentsFor(Country country, CourierVehicle? vehicle) =>
        vehicle is not null
            ? CourierRequirements.RequiredDocuments(country, vehicle.Mobility)
            : country == Country.Nigeria
                ? new[] { CourierDocumentType.PassportPhoto, CourierDocumentType.NationalId }
                : new[] { CourierDocumentType.PassportPhoto };

    /// <summary>What's still missing or to redo, in words (vehicle first).</summary>
    public static IReadOnlyList<string> StillNeeded(CourierRegistration? registration, Country country,
                                                    CourierVehicle? vehicle)
    {
        var list = new List<string>();
        if (vehicle is null) list.Add("Your vehicle details (how you get around)");
        else if (vehicle.Status == VehicleCheckStatus.Rejected) list.Add("Your vehicle details, sent again");

        foreach (var type in DocumentsFor(country, vehicle))
        {
            var document = registration?.Document(type);
            if (document is null || document.Status == DocumentStatus.Rejected)
                list.Add(CourierRequirements.DocumentName(type, country));
        }
        return list;
    }

    /// <summary>The person's own view.</summary>
    public static async Task<MyCourierRegistrationDto> ToMyDtoAsync(CourierRegistration? registration, Country country,
                                                                    CourierVehicle? vehicle, CourierDocumentFiles files,
                                                                    VehiclePhotos photos, CancellationToken ct)
    {
        var status = registration?.Status ?? CourierRegistrationStatus.Draft;
        var shownCountry = status == CourierRegistrationStatus.Draft ? country : registration!.Country;

        var documents = new List<MyCourierDocumentDto>();
        foreach (var type in DocumentsFor(shownCountry, vehicle))
        {
            var d = registration?.Document(type);
            documents.Add(new MyCourierDocumentDto(
                type, CourierRequirements.DocumentName(type, shownCountry), CourierRequirements.NeedsNumber(type),
                CourierRequirements.NumberHelp(type, shownCountry), d is not null,
                d?.Number is { } n ? CourierRequirements.ShowNumber(type, shownCountry, n) : null,
                d?.Status, d?.RejectionReason, d is null ? null : await files.LinkAsync(d.File, ct)));
        }

        var stillNeeded = status is CourierRegistrationStatus.Draft or CourierRegistrationStatus.Rejected
            ? StillNeeded(registration, shownCountry, vehicle)
            : [];
        var canSubmit = status is CourierRegistrationStatus.Draft or CourierRegistrationStatus.Rejected
                        && stillNeeded.Count == 0;

        var message = status switch
        {
            CourierRegistrationStatus.WaitingForStaff =>
                "Thank you. Phloem staff are checking your details; we'll email you when it's done.",
            CourierRegistrationStatus.Approved => "You're an approved Phloem courier.",
            CourierRegistrationStatus.Rejected =>
                "Phloem couldn't approve your registration yet. Please fix what's marked and send it again.",
            _ => canSubmit
                ? "Everything is ready. Send it to Phloem to be checked."
                : "Add your vehicle and documents, then send them to Phloem to be checked."
        };

        return new MyCourierRegistrationDto(
            status, message, shownCountry,
            vehicle is null ? null : await VehicleMapping.ToMyDtoAsync(vehicle, photos, ct),
            documents, stillNeeded, canSubmit, registration?.DecisionNote, registration?.SubmittedAtUtc);
    }

    /// <summary>A row on Admin → Couriers.</summary>
    public static CourierRegistrationSummaryDto ToSummary(CourierRegistration r, string? name, CourierVehicle? vehicle) =>
        new(r.Id, r.UserId, name ?? "Unknown user", r.Country, r.Status,
            vehicle?.Mobility, vehicle?.Mobility.DisplayName(),
            vehicle?.AiFinding, vehicle is null ? null : VehicleWording.FindingText(vehicle.AiFinding),
            r.SubmittedAtUtc, r.DecidedAtUtc);
}
