using FluentValidation;
using Phloem.Application.Features.Shipments.Commands;
using Phloem.Domain.Entities;
using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>Input checks for <see cref="ReceiveShipmentAtHubCommand"/>.</summary>
public sealed class ReceiveShipmentAtHubCommandValidator : AbstractValidator<ReceiveShipmentAtHubCommand>
{
    /// <summary>Tracking number and measured boxes (or an older app's single weight) inside the Domain's limits.</summary>
    public ReceiveShipmentAtHubCommandValidator()
    {
        TrackingNumberRules.Apply(RuleFor(x => x.TrackingNumber));
        RuleFor(x => x)
            .Must(x => x.Boxes is { Count: > 0 } || x.WeighedWeightKg is not null)
            .WithMessage("Please weigh and measure at least one box.");
        RuleFor(x => x.Boxes)
            .Must(b => b is null || b.Count <= ParcelBox.MaxLines)
            .WithMessage($"A parcel can have at most {ParcelBox.MaxLines} different boxes.");
        RuleForEach(x => x.Boxes).SetValidator(new MeasuredParcelBoxInputValidator());
        RuleFor(x => x.WeighedWeightKg)
            .InclusiveBetween(Shipment.MinWeightKg, Shipment.MaxWeightKg)
            .When(x => x.Boxes is not { Count: > 0 })
            .WithMessage($"The weight must be between {Shipment.MinWeightKg} kg and {Shipment.MaxWeightKg} kg.");
    }
}
