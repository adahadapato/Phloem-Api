using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>
/// Admin → Towns to check → Delete a wrong or made-up town. Parcels already booked keep their address text.
/// </summary>
/// <param name="TownId">The town.</param>
[InvalidatesCache(CacheTags.Locations)]
public sealed record AdminDeleteTownCommand(Guid TownId) : IRequest<Result>;
