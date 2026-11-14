using FluentValidation;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>Checks a home pickup address.</summary>
public sealed class ShipmentPickupInputValidator : AbstractValidator<ShipmentPickupInputDto>
{
    /// <summary>Street, city and postcode required; notes optional.</summary>
    public ShipmentPickupInputValidator()
    {
        RuleFor(p => p.AddressLine).NotEmpty().MaximumLength(Shipment.AddressLineMaxLength);
        RuleFor(p => p.City).NotEmpty().MaximumLength(Shipment.CityMaxLength);
        RuleFor(p => p.RegionOrPostcode).NotEmpty().MaximumLength(Shipment.RegionOrPostcodeMaxLength);
        RuleFor(p => p.Notes).MaximumLength(Shipment.PickupNotesMaxLength);
    }
}
