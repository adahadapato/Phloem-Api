using FluentValidation;
using Phloem.Application.Features.ShipmentRoutes.Commands;

namespace Phloem.Application.Features.ShipmentRoutes.Validators;

/// <summary>Input checks for <see cref="SetShipmentZoneChargeCommand"/>.</summary>
public sealed class SetShipmentZoneChargeCommandValidator : AbstractValidator<SetShipmentZoneChargeCommand>
{
    /// <summary>A route, a zone and a charge of 0 or more.</summary>
    public SetShipmentZoneChargeCommandValidator()
    {
        RuleFor(x => x.FromCountry).IsInEnum();
        RuleFor(x => x.ToCountry).IsInEnum();
        RuleFor(x => x.ZoneId).NotEmpty();
        RuleFor(x => x.DoorDeliveryCharge).GreaterThanOrEqualTo(0);
    }
}
