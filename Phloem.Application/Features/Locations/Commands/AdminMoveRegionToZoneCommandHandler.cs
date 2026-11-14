using MediatR;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminMoveRegionToZoneCommand"/>.</summary>
public sealed class AdminMoveRegionToZoneCommandHandler(
    IRegionRepository regions,
    IDeliveryZoneRepository zones,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AdminMoveRegionToZoneCommand, Result>
{
    /// <summary>
    /// Success; or <see cref="LocationErrors.RegionNotFound"/>, <see cref="LocationErrors.ZoneNotFound"/>,
    /// <see cref="LocationErrors.ZoneInOtherCountry"/>.
    /// </summary>
    public async Task<Result> Handle(AdminMoveRegionToZoneCommand command, CancellationToken ct)
    {
        var region = await regions.GetByIdAsync(command.RegionId, ct);
        if (region is null) return LocationErrors.RegionNotFound;

        DeliveryZone? zone = null;
        if (command.ZoneId is not null)
        {
            zone = await zones.GetByIdAsync(command.ZoneId.Value, ct);
            if (zone is null) return LocationErrors.ZoneNotFound;
        }

        var moved = region.MoveToZone(zone);
        if (moved.IsFailure) return moved;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
