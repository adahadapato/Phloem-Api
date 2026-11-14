using FluentValidation;
using Phloem.Application.Features.ShipmentRoutes.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.ShipmentRoutes.Validators;

/// <summary>Input checks for <see cref="UpdateShipmentRouteParcelOptionsCommand"/>. Limits come from the Domain.</summary>
public sealed class UpdateShipmentRouteParcelOptionsCommandValidator : AbstractValidator<UpdateShipmentRouteParcelOptionsCommand>
{
    /// <summary>A route, a divisor in range, no negative charges, and the collection hub's address and hours together.</summary>
    public UpdateShipmentRouteParcelOptionsCommandValidator()
    {
        RuleFor(x => x.FromCountry).IsInEnum();
        RuleFor(x => x.ToCountry).IsInEnum();
        RuleFor(x => x.VolumeDivisor).InclusiveBetween(ShipmentRoute.MinVolumeDivisor, ShipmentRoute.MaxVolumeDivisor);
        RuleFor(x => x.FragileCharge).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HomePickupCharge).GreaterThanOrEqualTo(0).When(x => x.HomePickupCharge is not null);
        RuleFor(x => x.CollectionHubAddress).MaximumLength(ShipmentRoute.DropOffAddressMaxLength);
        RuleFor(x => x.CollectionHubHours).MaximumLength(ShipmentRoute.DropOffHoursMaxLength);
        RuleFor(x => x)
            .Must(x => string.IsNullOrWhiteSpace(x.CollectionHubAddress) == string.IsNullOrWhiteSpace(x.CollectionHubHours))
            .WithMessage("Give the collection hub's address AND opening hours, or leave both empty.");
    }
}
