using FluentValidation;
using Phloem.Application.Features.Shipments.Queries;
using Phloem.Domain.Entities;
using Phloem.Domain.Models;

namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>Input checks for <see cref="GetShipmentQuoteQuery"/>.</summary>
public sealed class GetShipmentQuoteQueryValidator : AbstractValidator<GetShipmentQuoteQuery>
{
    /// <summary>Two different real countries, a real speed and choices, and boxes (or an older app's weight) within the limits.</summary>
    public GetShipmentQuoteQueryValidator()
    {
        RuleFor(x => x.FromCountry).IsInEnum();
        RuleFor(x => x.ToCountry).IsInEnum()
            .NotEqual(x => x.FromCountry).WithMessage("Please choose two different countries.");
        RuleFor(x => x.Speed).IsInEnum();
        RuleFor(x => x.HandOver).IsInEnum();
        RuleFor(x => x.Delivery).IsInEnum();

        RuleFor(x => x)
            .Must(x => x.Boxes is { Count: > 0 } || x.EstimatedWeightKg is not null)
            .WithMessage("Please add at least one box.");
        RuleFor(x => x.Boxes)
            .Must(b => b is null || b.Count <= ParcelBox.MaxLines)
            .WithMessage($"A parcel can have at most {ParcelBox.MaxLines} different boxes.");
        RuleForEach(x => x.Boxes).SetValidator(new ParcelBoxInputValidator());

        RuleFor(x => x.EstimatedWeightKg)
            .InclusiveBetween(Shipment.MinWeightKg, Shipment.MaxWeightKg)
            .When(x => x.Boxes is not { Count: > 0 })
            .WithMessage($"The weight must be between {Shipment.MinWeightKg} kg and {Shipment.MaxWeightKg} kg.");

        RuleFor(x => x.RecipientRegionId).NotEqual(Guid.Empty).When(x => x.RecipientRegionId is not null);
        RuleFor(x => x.RecipientRegionOrPostcode).MaximumLength(Shipment.RegionOrPostcodeMaxLength);
    }
}
