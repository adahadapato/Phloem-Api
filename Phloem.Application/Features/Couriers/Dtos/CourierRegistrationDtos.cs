using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Couriers.Dtos;

/// <summary>"Become a courier" as the person sees it: vehicle, documents, what's still needed, where it stands.</summary>
/// <param name="Status">Draft (also when nothing has been started), WaitingForStaff, Approved or Rejected.</param>
/// <param name="Message">One sentence about where things stand.</param>
/// <param name="Country">The person's country (decides the documents).</param>
/// <param name="Vehicle">Their current vehicle details, or null (step 1).</param>
/// <param name="Documents">The documents needed for their country and vehicle, given or not (step 2).</param>
/// <param name="StillNeeded">What's still missing or must be redone, in words.</param>
/// <param name="CanSubmit">True when everything is there and it can be sent (step 3).</param>
/// <param name="DecisionNote">Why it was rejected (or the approval note).</param>
/// <param name="SubmittedAtUtc">When it was last sent.</param>
public sealed record MyCourierRegistrationDto(
    CourierRegistrationStatus Status,
    string Message,
    Country Country,
    MyVehicleDto? Vehicle,
    IReadOnlyList<MyCourierDocumentDto> Documents,
    IReadOnlyList<string> StillNeeded,
    bool CanSubmit,
    string? DecisionNote,
    DateTime? SubmittedAtUtc);

/// <summary>One document on "Become a courier".</summary>
/// <param name="Type">Which document.</param>
/// <param name="Name">E.g. "NIN (slip or National ID card)", "Ghana Card", "UK driving licence".</param>
/// <param name="NeedsNumber">True when a number must be typed with it.</param>
/// <param name="NumberHelp">How the number looks, e.g. "Your NIN has 11 digits."</param>
/// <param name="Given">True when a file has been given.</param>
/// <param name="Number">The number given (as people read it), or null.</param>
/// <param name="Status">Pending, Accepted or Rejected; null when not given.</param>
/// <param name="RejectionReason">Why staff asked for it again.</param>
/// <param name="FileUrl">A 10-minute link to the person's own file, or null.</param>
public sealed record MyCourierDocumentDto(
    CourierDocumentType Type,
    string Name,
    bool NeedsNumber,
    string NumberHelp,
    bool Given,
    string? Number,
    DocumentStatus? Status,
    string? RejectionReason,
    string? FileUrl);

/// <summary>One row on Admin → Couriers → Registrations.</summary>
/// <param name="Id">The registration.</param>
/// <param name="UserId">The person.</param>
/// <param name="Name">Their full name.</param>
/// <param name="Country">Their country.</param>
/// <param name="Status">Where it stands.</param>
/// <param name="Mobility">How they get around (current vehicle), or null.</param>
/// <param name="MobilityName">E.g. "Motorbike".</param>
/// <param name="VehicleFinding">The AI vehicle check's finding, or null.</param>
/// <param name="VehicleFindingText">The finding in words.</param>
/// <param name="SubmittedAtUtc">When it was sent.</param>
/// <param name="DecidedAtUtc">When it was decided.</param>
public sealed record CourierRegistrationSummaryDto(
    Guid Id,
    Guid UserId,
    string Name,
    Country Country,
    CourierRegistrationStatus Status,
    MobilityType? Mobility,
    string? MobilityName,
    VehicleAiFinding? VehicleFinding,
    string? VehicleFindingText,
    DateTime? SubmittedAtUtc,
    DateTime? DecidedAtUtc);

/// <summary>One registration for staff: the person, their vehicle (with the AI check), documents and problems.
/// Opening it is audited.</summary>
/// <param name="Summary">The list row.</param>
/// <param name="Email">Their email.</param>
/// <param name="Phone">Their phone, if given.</param>
/// <param name="DateOfBirth">Their date of birth.</param>
/// <param name="Age">Their age today.</param>
/// <param name="Vehicle">Their current vehicle details, or null.</param>
/// <param name="Documents">The documents given, with 10-minute links.</param>
/// <param name="Problems">Everything that needs a careful look, in words (vehicle check, duplicates, missing).</param>
/// <param name="DecidedByName">Who decided last.</param>
/// <param name="DecisionNote">The reason / note.</param>
public sealed record CourierRegistrationDetailsDto(
    CourierRegistrationSummaryDto Summary,
    string? Email,
    string? Phone,
    DateOnly? DateOfBirth,
    int? Age,
    CourierVehicleDetailsDto? Vehicle,
    IReadOnlyList<StaffCourierDocumentDto> Documents,
    IReadOnlyList<string> Problems,
    string? DecidedByName,
    string? DecisionNote);

/// <summary>One document for staff.</summary>
/// <param name="Type">Which document.</param>
/// <param name="Name">Its name for the country.</param>
/// <param name="Number">The number as people read it, or null.</param>
/// <param name="FileUrl">A 10-minute link to the file.</param>
/// <param name="ContentType">"image/webp" (photographed) or "application/pdf".</param>
/// <param name="Status">Pending, Accepted or Rejected.</param>
/// <param name="RejectionReason">Why it was rejected.</param>
/// <param name="UploadedAtUtc">When it was given.</param>
/// <param name="NumberAlsoUsedBy">Another person who gave the same number, or null.</param>
public sealed record StaffCourierDocumentDto(
    CourierDocumentType Type,
    string Name,
    string? Number,
    string FileUrl,
    string ContentType,
    DocumentStatus Status,
    string? RejectionReason,
    DateTime UploadedAtUtc,
    PersonRefDto? NumberAlsoUsedBy);
