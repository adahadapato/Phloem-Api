using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Couriers.Dtos;

/// <summary>The courier's own vehicle details, as the app's "My vehicle" page shows them.</summary>
/// <param name="Id">These details.</param>
/// <param name="Mobility">How they get around.</param>
/// <param name="MobilityName">E.g. "Keke (tricycle)".</param>
/// <param name="RegistrationNumber">The plate (capitals and digits), or null.</param>
/// <param name="Make">Make / model.</param>
/// <param name="Colour">Colour.</param>
/// <param name="FrontPhotoUrl">Short-lived link to the front photo (15 minutes), or null.</param>
/// <param name="SidePhotoUrl">Short-lived link to the side photo, or null.</param>
/// <param name="Status">Waiting for staff, approved or rejected.</param>
/// <param name="Message">One sentence for the courier about where things stand.</param>
/// <param name="Hints">Things the courier can fix now (wrong type chosen, plate not readable…); empty when all is well.</param>
/// <param name="StaffNote">Why staff rejected it (or their note on approval).</param>
/// <param name="SubmittedAtUtc">When it was sent.</param>
public sealed record MyVehicleDto(
    Guid Id,
    MobilityType Mobility,
    string MobilityName,
    string? RegistrationNumber,
    string? Make,
    string? Colour,
    string? FrontPhotoUrl,
    string? SidePhotoUrl,
    VehicleCheckStatus Status,
    string Message,
    IReadOnlyList<string> Hints,
    string? StaffNote,
    DateTime SubmittedAtUtc);

/// <summary>One row on Admin → Couriers.</summary>
/// <param name="Id">The vehicle details.</param>
/// <param name="UserId">The courier.</param>
/// <param name="CourierName">Their full name.</param>
/// <param name="Country">Their country.</param>
/// <param name="Mobility">How they get around.</param>
/// <param name="MobilityName">E.g. "Motorbike".</param>
/// <param name="RegistrationNumber">The plate, or null.</param>
/// <param name="Status">Where it is.</param>
/// <param name="Finding">The automatic check's finding (green tick = LooksRight).</param>
/// <param name="FindingText">The finding in words, e.g. "Looks right" / "Needs a close look".</param>
/// <param name="SubmittedAtUtc">When it was sent.</param>
public sealed record CourierVehicleSummaryDto(
    Guid Id,
    Guid UserId,
    string CourierName,
    Country Country,
    MobilityType Mobility,
    string MobilityName,
    string? RegistrationNumber,
    VehicleCheckStatus Status,
    VehicleAiFinding Finding,
    string FindingText,
    DateTime SubmittedAtUtc);

/// <summary>One vehicle on Admin → Couriers, with photos and everything the check found (opening it is audited).</summary>
/// <param name="Summary">The list row.</param>
/// <param name="Make">Make / model.</param>
/// <param name="Colour">Colour.</param>
/// <param name="FrontPhotoUrl">Short-lived link to the front photo, or null.</param>
/// <param name="SidePhotoUrl">Short-lived link to the side photo, or null.</param>
/// <param name="AiVehicleType">What the AI saw ("motorbike", "car", "other"…), or null.</param>
/// <param name="AiPlateText">The plate as the AI read it, or null.</param>
/// <param name="TypeMatches">The vehicle fits the chosen type.</param>
/// <param name="PlateMatches">The plate read matches the typed number (null: nothing to compare).</param>
/// <param name="LooksLikeRealPhoto">False: maybe a photo of a screen, a printout or a downloaded picture.</param>
/// <param name="AiReason">The AI's sentence, or why it couldn't check.</param>
/// <param name="AiCallId">The AI call (Admin → AI → Request log), or null.</param>
/// <param name="Problems">Each thing that didn't fit, in words, for staff.</param>
/// <param name="PhotoAlsoUsedBy">Another courier who sent the very same photo (Id and name), or null.</param>
/// <param name="RegistrationAlsoUsedBy">Another courier with the same plate (Id and name), or null.</param>
/// <param name="DecidedByName">Who decided.</param>
/// <param name="DecidedAtUtc">When.</param>
/// <param name="StaffNote">The reason / note.</param>
public sealed record CourierVehicleDetailsDto(
    CourierVehicleSummaryDto Summary,
    string? Make,
    string? Colour,
    string? FrontPhotoUrl,
    string? SidePhotoUrl,
    string? AiVehicleType,
    string? AiPlateText,
    bool? TypeMatches,
    bool? PlateMatches,
    bool? LooksLikeRealPhoto,
    string? AiReason,
    Guid? AiCallId,
    IReadOnlyList<string> Problems,
    PersonRefDto? PhotoAlsoUsedBy,
    PersonRefDto? RegistrationAlsoUsedBy,
    string? DecidedByName,
    DateTime? DecidedAtUtc,
    string? StaffNote);

/// <summary>A person, by Id and name.</summary>
/// <param name="UserId">Their Id.</param>
/// <param name="Name">Their full name ("Unknown user" when not found).</param>
public sealed record PersonRefDto(Guid UserId, string Name);
