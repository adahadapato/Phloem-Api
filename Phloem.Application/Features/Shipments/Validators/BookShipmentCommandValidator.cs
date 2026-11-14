using FluentValidation;
using Phloem.Application.Features.Shipments.Commands;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Models;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>Input checks for <see cref="BookShipmentCommand"/>. Limits come from the Domain.</summary>
public sealed class BookShipmentCommandValidator : AbstractValidator<BookShipmentCommand>
{
    /// <summary>Route, phones, recipient and location, items, boxes, pickup and delivery choices, and both tick boxes.</summary>
    public BookShipmentCommandValidator()
    {
        RuleFor(x => x.FromCountry).IsInEnum();
        RuleFor(x => x.ToCountry).IsInEnum()
            .NotEqual(x => x.FromCountry).WithMessage("Please choose two different countries.");

        RuleFor(x => x.SenderPhone).NotEmpty()
            .Must(PhoneNumber.IsValid).WithMessage(PhoneNumber.InvalidMessage);

        RuleFor(x => x.RecipientName).NotEmpty().MaximumLength(Shipment.RecipientNameMaxLength);
        RuleFor(x => x.RecipientPhone).NotEmpty()
            .Must(PhoneNumber.IsValid).WithMessage(PhoneNumber.InvalidMessage);
        RuleFor(x => x.RecipientAddressLine).NotEmpty().When(x => x.Delivery == ParcelDelivery.ToDoor)
            .WithMessage("Please give the recipient's street address for delivery to the door.");
        RuleFor(x => x.RecipientAddressLine).MaximumLength(Shipment.AddressLineMaxLength);
        RuleFor(x => x.RecipientCity).NotEmpty().MaximumLength(Shipment.CityMaxLength);
        RuleFor(x => x.RecipientRegionOrPostcode).NotEmpty().MaximumLength(Shipment.RegionOrPostcodeMaxLength);

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Please add at least one item to your parcel.")
            .Must(items => items.Count <= Shipment.MaxItems)
            .WithMessage($"A parcel can have at most {Shipment.MaxItems} items.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Category).IsInEnum();
            item.RuleFor(i => i.Description).NotEmpty().MaximumLength(ShipmentItem.DescriptionMaxLength);
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, ShipmentItem.MaxQuantity);
            item.RuleFor(i => i.UnitDeclaredValue).GreaterThanOrEqualTo(0);
        });

        RuleFor(x => x.RecipientRegionId).NotEqual(Guid.Empty).When(x => x.RecipientRegionId is not null);
        RuleFor(x => x.RecipientDistrictId).NotNull().When(x => x.RecipientRegionId is not null)
            .WithMessage("Please choose the recipient's LGA.");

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

        RuleFor(x => x.Pickup).NotNull().When(x => x.HandOver == ParcelHandOver.HomePickup)
            .WithMessage("Please give the address where we should collect your parcel.");
        RuleFor(x => x.Pickup!).SetValidator(new ShipmentPickupInputValidator())
            .When(x => x.HandOver == ParcelHandOver.HomePickup && x.Pickup is not null);

        RuleFor(x => x.ConfirmedNoProhibitedItems).Equal(true)
            .WithMessage("Please confirm your parcel contains no prohibited items.");
        RuleFor(x => x.AcceptedTerms).Equal(true)
            .WithMessage("Please accept the shipping terms.");
    }
}
