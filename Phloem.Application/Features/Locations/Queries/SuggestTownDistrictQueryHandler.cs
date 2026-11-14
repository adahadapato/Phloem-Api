using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;
using Phloem.Application.Features.Locations.Common;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Constants;
using Phloem.Domain.Entities;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Handles <see cref="SuggestTownDistrictQuery"/>.</summary>
/// <remarks>
/// The AI only ever chooses from the state's own LGA list: an answer that isn't on it counts as "don't know". When the
/// AI is off, over its spending cap or fails, the answer is "don't know" too, and the customer picks the LGA.
/// </remarks>
public sealed class SuggestTownDistrictQueryHandler(
    IRegionRepository regions,
    IDistrictRepository districts,
    ITownRepository towns,
    IAiJsonClient ai,
    ILogger<SuggestTownDistrictQueryHandler> logger)
    : IRequestHandler<SuggestTownDistrictQuery, Result<TownSuggestionDto>>
{
    /// <summary>The suggestion; or <see cref="LocationErrors.RegionNotFound"/>.</summary>
    public async Task<Result<TownSuggestionDto>> Handle(SuggestTownDistrictQuery query, CancellationToken ct)
    {
        var region = await regions.GetByIdAsync(query.RegionId, ct);
        if (region is null) return LocationErrors.RegionNotFound;

        var typed = string.Join(' ', query.TownName.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var search = Town.Normalise(typed);

        // 1. Already on our list
        var known = await towns.FindAsync(region.Id, search, ct);
        var list = await districts.GetByRegionAsync(region.Id, ct);
        if (known is not null)
        {
            var district = list.First(d => d.Id == known.DistrictId);
            return new TownSuggestionDto(known.Name, known.Id, district.Id, district.Name, "known", FromAi: false);
        }

        // 2. The town has an LGA's name (e.g. "Ikeja")
        var sameName = list.FirstOrDefault(d => Town.Normalise(d.Name) == search);
        if (sameName is not null)
            return new TownSuggestionDto(typed, null, sameName.Id, sameName.Name, "known", FromAi: false);

        // 3. Ask the AI, choosing only from this state's LGAs
        var input = JsonSerializer.Serialize(new
        {
            country = region.Country.ToString(),
            state = region.Name,
            lgas = list.Select(d => d.Name).OrderBy(n => n).ToList(),
            town = typed
        });

        var answer = await ai.AskAsync(new AiJsonRequest(AiPrompts.TownDistrict, input, $"Town {typed}, {region.Name}"), ct);
        if (answer.IsFailure)
        {
            logger.LogInformation("Town → LGA suggestion unavailable ({Code}) for {Town}, {Region}",
                                  answer.Error.Code, typed, region.Name);
            return new TownSuggestionDto(typed, null, null, null, "none", FromAi: false);
        }

        var name = answer.Value.Text("district")?.Trim() ?? string.Empty;
        var confidence = answer.Value.Text("confidence")?.Trim().ToLowerInvariant() is "high" ? "high" : "low";
        var townName = CleanTownName(answer.Value.Text("townName"), typed);

        var match = name.Length == 0 ? null : list.FirstOrDefault(d => Town.Normalise(d.Name) == Town.Normalise(name));
        return match is null
            ? new TownSuggestionDto(townName, null, null, null, "none", FromAi: true)
            : new TownSuggestionDto(townName, null, match.Id, match.Name, confidence, FromAi: true);
    }

    /// <summary>The AI's spelling only if it is the same town (same letters apart from case and punctuation).</summary>
    private static string CleanTownName(string? fromAi, string typed)
    {
        if (string.IsNullOrWhiteSpace(fromAi)) return typed;
        var cleaned = fromAi.Trim();
        return cleaned.Length <= Town.NameMaxLength &&
               Town.Normalise(cleaned).Replace(" ", "") == Town.Normalise(typed).Replace(" ", "")
            ? cleaned
            : typed;
    }
}
