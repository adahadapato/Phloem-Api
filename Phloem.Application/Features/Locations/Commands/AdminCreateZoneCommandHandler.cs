using MediatR;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminCreateZoneCommand"/>.</summary>
public sealed class AdminCreateZoneCommandHandler(IDeliveryZoneRepository zones, IUnitOfWork unitOfWork)
    : IRequestHandler<AdminCreateZoneCommand, Result<Guid>>
{
    /// <summary>The new zone's Id; or <see cref="LocationErrors.ZoneNameTaken"/>.</summary>
    public async Task<Result<Guid>> Handle(AdminCreateZoneCommand command, CancellationToken ct)
    {
        if (await zones.NameExistsAsync(command.Country, command.Name.Trim(), null, ct)) return LocationErrors.ZoneNameTaken;

        var existing = await zones.GetByCountryAsync(command.Country, ct);
        var zone = DeliveryZone.Create(command.Country, command.Name, existing.Count == 0 ? 1 : existing.Max(z => z.SortOrder) + 1);
        zones.Add(zone);
        await unitOfWork.SaveChangesAsync(ct);
        return zone.Id;
    }
}
