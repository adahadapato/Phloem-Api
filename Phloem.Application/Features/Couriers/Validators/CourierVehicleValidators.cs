using FluentValidation;
using Phloem.Application.Features.Couriers.Commands;
using Phloem.Application.Features.Couriers.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Couriers.Validators;

/// <summary>Input checks for <see cref="SubmitMyVehicleCommand"/> (the Domain checks the number and photos are there).</summary>
public sealed class SubmitMyVehicleCommandValidator : AbstractValidator<SubmitMyVehicleCommand>
{
    /// <summary>Largest photo (phones take big ones; it's shrunk to ≤ 1600 px when saved).</summary>
    public const long MaxPhotoBytes = 10 * 1024 * 1024;

    /// <summary>A known type, photos ≤ 10 MB, short texts.</summary>
    public SubmitMyVehicleCommandValidator()
    {
        RuleFor(x => x.Mobility).IsInEnum().WithMessage("Please choose how you get around.");
        RuleFor(x => x.RegistrationNumber).MaximumLength(30)
                                          .WithMessage("That registration number is too long.");
        RuleFor(x => x.Make).MaximumLength(CourierVehicle.MakeMaxLength);
        RuleFor(x => x.Colour).MaximumLength(CourierVehicle.ColourMaxLength);
        RuleFor(x => x.FrontPhotoSizeBytes).LessThanOrEqualTo(MaxPhotoBytes).WithMessage("Photos must be 10 MB or smaller.");
        RuleFor(x => x.SidePhotoSizeBytes).LessThanOrEqualTo(MaxPhotoBytes).WithMessage("Photos must be 10 MB or smaller.");
    }
}

/// <summary>Input checks for <see cref="DecideCourierVehicleCommand"/>.</summary>
public sealed class DecideCourierVehicleCommandValidator : AbstractValidator<DecideCourierVehicleCommand>
{
    /// <summary>A reason to reject (the courier sees it), kept short.</summary>
    public DecideCourierVehicleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Note).NotEmpty().When(x => !x.Approve)
                            .WithMessage("Please say why, so the courier knows what to fix.");
        RuleFor(x => x.Note).MaximumLength(CourierVehicle.ReasonMaxLength);
    }
}

/// <summary>Input checks for <see cref="GetCourierVehiclesQuery"/>.</summary>
public sealed class GetCourierVehiclesQueryValidator : AbstractValidator<GetCourierVehiclesQuery>
{
    /// <summary>The status must be real when given.</summary>
    public GetCourierVehiclesQueryValidator() => RuleFor(x => x.Status).IsInEnum();
}

/// <summary>Input checks for <see cref="UploadMyCourierDocumentCommand"/> (the file's real type and the number's
/// format are checked in the handler and the Domain).</summary>
public sealed class UploadMyCourierDocumentCommandValidator : AbstractValidator<UploadMyCourierDocumentCommand>
{
    /// <summary>A known document, a file of at most 10 MB, a short number.</summary>
    public UploadMyCourierDocumentCommandValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage("Please choose which document this is.");
        RuleFor(x => x.SizeBytes)
            .GreaterThan(0).WithMessage("Please take a photo of the document, or choose a file.")
            .LessThanOrEqualTo(Phloem.Domain.ValueObjects.DocumentFile.MaxFileSizeBytes)
            .WithMessage(Phloem.Domain.ValueObjects.DocumentFile.TooLargeMessage);
        RuleFor(x => x.Number).MaximumLength(40).WithMessage("That number is too long.");
    }
}

/// <summary>Input checks for <see cref="DecideCourierRegistrationCommand"/>.</summary>
public sealed class DecideCourierRegistrationCommandValidator : AbstractValidator<DecideCourierRegistrationCommand>
{
    /// <summary>A reason to reject (the person sees it), kept short; real document types.</summary>
    public DecideCourierRegistrationCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Note).NotEmpty().When(x => !x.Approve)
                            .WithMessage("Please say why, so the person knows what to fix.");
        RuleFor(x => x.Note).MaximumLength(CourierRegistration.NoteMaxLength);
        RuleForEach(x => x.RedoDocuments).IsInEnum();
    }
}

/// <summary>Input checks for <see cref="GetCourierRegistrationsQuery"/>.</summary>
public sealed class GetCourierRegistrationsQueryValidator : AbstractValidator<GetCourierRegistrationsQuery>
{
    /// <summary>The status must be real when given.</summary>
    public GetCourierRegistrationsQueryValidator() => RuleFor(x => x.Status).IsInEnum();
}

/// <summary>Input checks for <see cref="Phloem.Application.Features.Deliveries.RaiseCourierConcernCommand"/>.</summary>
public sealed class RaiseCourierConcernCommandValidator
    : AbstractValidator<Phloem.Application.Features.Deliveries.RaiseCourierConcernCommand>
{
    /// <summary>A real kind, a reference, a short note.</summary>
    public RaiseCourierConcernCommandValidator()
    {
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.Reference).NotEmpty().MaximumLength(CourierConcern.ReferenceMaxLength);
        RuleFor(x => x.Note).MaximumLength(CourierConcern.NoteMaxLength);
    }
}

/// <summary>Input checks for <see cref="Phloem.Application.Features.Deliveries.CloseCourierConcernCommand"/>.</summary>
public sealed class CloseCourierConcernCommandValidator
    : AbstractValidator<Phloem.Application.Features.Deliveries.CloseCourierConcernCommand>
{
    /// <summary>A short note.</summary>
    public CloseCourierConcernCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(CourierConcern.NoteMaxLength);
    }
}
