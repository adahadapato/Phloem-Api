using FluentValidation;
using Phloem.Application.Features.ShipmentRoutes.Commands;

namespace Phloem.Application.Features.ShipmentRoutes.Validators;

/// <summary>Input checks for <see cref="RemoveShipmentZoneChargeCommand"/>.</summary>
public sealed class RemoveShipmentZoneChargeCommandValidator : AbstractValidator<RemoveShipmentZoneChargeCommand>
{
    /// <summary>A route and a zone.</summary>
    public RemoveShipmentZoneChargeCommandValidator()
    {
        RuleFor(x => x.FromCountry).IsInEnum();
        RuleFor(x => x.ToCountry).IsInEnum();
        RuleFor(x => x.ZoneId).NotEmpty();
    }
}
