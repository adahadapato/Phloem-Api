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
