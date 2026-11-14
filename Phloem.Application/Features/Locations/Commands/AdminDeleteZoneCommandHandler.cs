using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminDeleteZoneCommand"/>.</summary>
public sealed class AdminDeleteZoneCommandHandler(
    IDeliveryZoneRepository zones,
    IRegionRepository regions,
    IShipmentRouteRepository routes,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AdminDeleteZoneCommand, Result>
{
    /// <summary>Success; or <see cref="LocationErrors.ZoneNotFound"/>, <see cref="LocationErrors.ZoneNotEmpty"/>.</summary>
    public async Task<Result> Handle(AdminDeleteZoneCommand command, CancellationToken ct)
    {
        var zone = await zones.GetByIdAsync(command.ZoneId, ct);
        if (zone is null) return LocationErrors.ZoneNotFound;
        if (await regions.CountInZoneAsync(zone.Id, ct) > 0) return LocationErrors.ZoneNotEmpty;

        foreach (var route in await routes.GetAllForUpdateAsync(ct))
            route.RemoveZoneCharge(zone.Id);

        zones.Remove(zone);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
