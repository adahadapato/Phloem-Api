using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.ShipmentRoutes.Commands;

/// <summary>Handles <see cref="UpdateShipmentRouteParcelOptionsCommand"/>.</summary>
public sealed class UpdateShipmentRouteParcelOptionsCommandHandler(IShipmentRouteRepository routes, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateShipmentRouteParcelOptionsCommand, Result>
{
    /// <summary>Success; or <see cref="ShipmentErrors.RouteNotFound"/>. New quotes use the options at once.</summary>
    public async Task<Result> Handle(UpdateShipmentRouteParcelOptionsCommand command, CancellationToken ct)
    {
        var route = await routes.GetByCountriesAsync(command.FromCountry, command.ToCountry, ct);
        if (route is null) return ShipmentErrors.RouteNotFound;

        route.SetParcelOptions(command.VolumeDivisor, command.FragileCharge, command.HomePickupCharge);
        route.SetCollectionHub(command.CollectionHubAddress, command.CollectionHubHours);

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
