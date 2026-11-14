using MediatR;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminCheckTownCommand"/>.</summary>
public sealed class AdminCheckTownCommandHandler(ITownRepository towns, IDistrictRepository districts, IUnitOfWork unitOfWork)
    : IRequestHandler<AdminCheckTownCommand, Result>
{
    /// <summary>
    /// Success; or <see cref="LocationErrors.TownNotFound"/>, <see cref="LocationErrors.DistrictNotFound"/>,
    /// <see cref="LocationErrors.DistrictNotInRegion"/>.
    /// </summary>
    public async Task<Result> Handle(AdminCheckTownCommand command, CancellationToken ct)
    {
        var town = await towns.GetByIdAsync(command.TownId, ct);
        if (town is null) return LocationErrors.TownNotFound;

        var noChange = (command.DistrictId is null || command.DistrictId == town.DistrictId) && string.IsNullOrWhiteSpace(command.Name);
        if (noChange)
        {
            town.Verify();
        }
        else
        {
            var district = await districts.GetByIdAsync(command.DistrictId ?? town.DistrictId, ct);
            if (district is null) return LocationErrors.DistrictNotFound;
            if (district.RegionId != town.RegionId) return LocationErrors.DistrictNotInRegion;
            town.Correct(district, command.Name);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
