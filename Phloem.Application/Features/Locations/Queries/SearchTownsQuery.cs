using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>
/// "Send a parcel" → suggestions as the customer types a town: known towns and LGA names, forgiving small typing
/// mistakes ("port harcort" → Port Harcourt). Public, cached for an hour per search.
/// </summary>
/// <param name="Country">The destination country.</param>
/// <param name="Text">What the customer typed (2+ letters).</param>
/// <param name="RegionId">Only inside this state, once chosen; null = the whole country.</param>
/// <param name="Take">How many suggestions (1–20).</param>
[Cacheable(CacheTags.Locations, Minutes = 60)]
public sealed record SearchTownsQuery(Country Country, string Text, Guid? RegionId = null, int Take = 8)
    : IRequest<Result<IReadOnlyList<TownDto>>>;
