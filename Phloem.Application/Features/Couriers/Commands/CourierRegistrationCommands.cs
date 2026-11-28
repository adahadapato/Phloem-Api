using MediatR;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Commands;

/// <summary>
/// "Become a courier": gives one document (passport photo, national ID or driving licence) with its number. A photo
/// from the app's camera or a PDF; replaces a document of the same type. Allowed until approved.
/// </summary>
/// <param name="Type">Which document.</param>
/// <param name="Number">The ID / licence number (not for the passport photo).</param>
/// <param name="File">The file.</param>
/// <param name="FileName">Its name on the device.</param>
/// <param name="SizeBytes">Its size, checked before reading it.</param>
public sealed record UploadMyCourierDocumentCommand(
    CourierDocumentType Type,
    string? Number,
    Stream File,
    string? FileName,
    long SizeBytes) : IRequest<Result<MyCourierRegistrationDto>>;

/// <summary>"Become a courier": sends the registration to Phloem staff (vehicle + every document needed, 18+).</summary>
public sealed record SubmitMyCourierRegistrationCommand : IRequest<Result<MyCourierRegistrationDto>>;

/// <summary>
/// Admin → Couriers: approve a registration (the person gets the Courier role; their waiting vehicle is approved too),
/// or reject it with a reason, marking which documents (and whether the vehicle) must be given again.
/// </summary>
/// <param name="Id">The registration.</param>
/// <param name="Approve">True = approve.</param>
/// <param name="Note">Why (required to reject: the person sees it); optional when approving.</param>
/// <param name="RedoDocuments">When rejecting: the documents to give again.</param>
/// <param name="RedoVehicle">When rejecting: the vehicle details must be sent again too.</param>
public sealed record DecideCourierRegistrationCommand(
    Guid Id,
    bool Approve,
    string? Note,
    IReadOnlyList<CourierDocumentType>? RedoDocuments,
    bool RedoVehicle) : IRequest<Result>;
