using MediatR;
using Phloem.Application.Common.Caching;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>
/// "Send a parcel": the customer typed a town that isn't in the suggestions. Which LGA of the chosen state is it in?
/// Known towns and LGA names are answered from the list; anything else asks the AI (cached for a day, so the same
/// town isn't asked twice). The customer always confirms; the town is saved when they book.
/// </summary>
/// <param name="RegionId">The chosen state.</param>
/// <param name="TownName">What the customer typed.</param>
[Cacheable(CacheTags.Locations, Minutes = 1440)]
public sealed record SuggestTownDistrictQuery(Guid RegionId, string TownName) : IRequest<Result<TownSuggestionDto>>;
