using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminRenameZoneCommand"/>.</summary>
public sealed class AdminRenameZoneCommandHandler(IDeliveryZoneRepository zones, IUnitOfWork unitOfWork)
    : IRequestHandler<AdminRenameZoneCommand, Result>
{
    /// <summary>Success; or <see cref="LocationErrors.ZoneNotFound"/>, <see cref="LocationErrors.ZoneNameTaken"/>.</summary>
    public async Task<Result> Handle(AdminRenameZoneCommand command, CancellationToken ct)
    {
        var zone = await zones.GetByIdAsync(command.ZoneId, ct);
        if (zone is null) return LocationErrors.ZoneNotFound;
        if (await zones.NameExistsAsync(zone.Country, command.Name.Trim(), zone.Id, ct)) return LocationErrors.ZoneNameTaken;

        zone.Rename(command.Name);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
