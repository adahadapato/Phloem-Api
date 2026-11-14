using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>Handles <see cref="SetShipmentZoneChargeCommand"/>.</summary>
public sealed class SetShipmentZoneChargeCommandHandler(
    IShipmentRouteRepository routes,
    IDeliveryZoneRepository zones,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetShipmentZoneChargeCommand, Result>
{
    /// <summary>
    /// Success; or <see cref="ShipmentErrors.RouteNotFound"/>, <see cref="LocationErrors.ZoneNotFound"/>,
    /// <see cref="LocationErrors.ZoneNotOnRoute"/>.
    /// </summary>
    public async Task<Result> Handle(SetShipmentZoneChargeCommand command, CancellationToken ct)
    {
        var route = await routes.GetByCountriesAsync(command.FromCountry, command.ToCountry, ct);
        if (route is null) return ShipmentErrors.RouteNotFound;

        var zone = await zones.GetByIdAsync(command.ZoneId, ct);
        if (zone is null) return LocationErrors.ZoneNotFound;

        var set = route.SetZoneCharge(zone, command.DoorDeliveryCharge);
        if (set.IsFailure) return set;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
