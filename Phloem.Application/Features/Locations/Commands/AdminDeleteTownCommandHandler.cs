using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>Handles <see cref="AdminDeleteTownCommand"/>.</summary>
public sealed class AdminDeleteTownCommandHandler(ITownRepository towns, IUnitOfWork unitOfWork)
    : IRequestHandler<AdminDeleteTownCommand, Result>
{
    /// <summary>Success; or <see cref="LocationErrors.TownNotFound"/>.</summary>
    public async Task<Result> Handle(AdminDeleteTownCommand command, CancellationToken ct)
    {
        var town = await towns.GetByIdAsync(command.TownId, ct);
        if (town is null) return LocationErrors.TownNotFound;

        towns.Remove(town);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
