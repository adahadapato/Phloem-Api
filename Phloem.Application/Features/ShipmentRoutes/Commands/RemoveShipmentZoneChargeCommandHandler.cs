using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>Handles <see cref="RemoveShipmentZoneChargeCommand"/>.</summary>
public sealed class RemoveShipmentZoneChargeCommandHandler(IShipmentRouteRepository routes, IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveShipmentZoneChargeCommand, Result>
{
    /// <summary>Success (also when there was no charge); or <see cref="ShipmentErrors.RouteNotFound"/>.</summary>
    public async Task<Result> Handle(RemoveShipmentZoneChargeCommand command, CancellationToken ct)
    {
        var route = await routes.GetByCountriesAsync(command.FromCountry, command.ToCountry, ct);
        if (route is null) return ShipmentErrors.RouteNotFound;

        route.RemoveZoneCharge(command.ZoneId);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
