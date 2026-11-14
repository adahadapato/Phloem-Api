using FluentValidation;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>
/// Checks one box line against the Domain's limits (<see cref="ParcelBox"/>). Abstract, so the start-up scan that
/// registers validators skips it (its constructor takes a setting, not a service); use
/// <see cref="ParcelBoxInputValidator"/> (booking: size optional) or <see cref="MeasuredParcelBoxInputValidator"/>
/// (hub: size required).
/// </summary>
public abstract class ParcelBoxRules : AbstractValidator<ParcelBoxInputDto>
{
    /// <summary>Weight, quantity and, when given (or required), all three sides.</summary>
    /// <param name="requireSize">True at the hub: staff always measure the box.</param>
    protected ParcelBoxRules(bool requireSize)
    {
        RuleFor(b => b.WeightKg)
            .InclusiveBetween(ParcelBox.MinWeightKg, ParcelBox.MaxWeightKg)
            .WithMessage($"Each box must weigh between {ParcelBox.MinWeightKg} kg and {ParcelBox.MaxWeightKg:0} kg.");
        RuleFor(b => b.Quantity)
            .InclusiveBetween(1, ParcelBox.MaxQuantity)
            .WithMessage($"The number of boxes must be between 1 and {ParcelBox.MaxQuantity}.");

        RuleFor(b => b)
            .Must(b => (b.LengthCm is null) == (b.WidthCm is null) && (b.WidthCm is null) == (b.HeightCm is null))
            .WithMessage("Please give the box's length, width AND height, or leave all three empty.");

        if (requireSize)
            RuleFor(b => b.LengthCm).NotNull().WithMessage("Please measure the box: length, width and height.");

        RuleFor(b => b.LengthCm).InclusiveBetween(ParcelBox.MinSideCm, ParcelBox.MaxSideCm).When(b => b.LengthCm is not null)
            .WithMessage(SideMessage);
        RuleFor(b => b.WidthCm).InclusiveBetween(ParcelBox.MinSideCm, ParcelBox.MaxSideCm).When(b => b.WidthCm is not null)
            .WithMessage(SideMessage);
        RuleFor(b => b.HeightCm).InclusiveBetween(ParcelBox.MinSideCm, ParcelBox.MaxSideCm).When(b => b.HeightCm is not null)
            .WithMessage(SideMessage);
    }

    private static readonly string SideMessage =
        $"Each side of a box must be between {ParcelBox.MinSideCm:0} cm and {ParcelBox.MaxSideCm:0} cm.";
}
