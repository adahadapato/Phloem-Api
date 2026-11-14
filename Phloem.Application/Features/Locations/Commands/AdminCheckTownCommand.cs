using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Commands;

/// <summary>
/// Admin → Towns to check: "Correct" (keeps the LGA) or moves the town to the right LGA in the same state, optionally
/// fixing the spelling. Either way it becomes checked.
/// </summary>
/// <param name="TownId">The town.</param>
/// <param name="DistrictId">The right LGA, or null to keep the current one.</param>
/// <param name="Name">A corrected spelling, or null.</param>
[InvalidatesCache(CacheTags.Locations)]
public sealed record AdminCheckTownCommand(Guid TownId, Guid? DistrictId, string? Name) : IRequest<Result>;
