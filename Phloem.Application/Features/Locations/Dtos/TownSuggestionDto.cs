namespace Phloem.Application.Features.Locations.Dtos;

/// <summary>"Is Sangotedo in Eti-Osa LGA?": which LGA a typed town is in, for the customer to confirm.</summary>
/// <param name="TownName">The town's spelling to use, e.g. "Sangotedo".</param>
/// <param name="TownId">The known town, when it was already on the list.</param>
/// <param name="DistrictId">The suggested LGA, or null when nobody knows (the customer then picks it).</param>
/// <param name="DistrictName">Its name, or null.</param>
/// <param name="Confidence">"known" (on our list), "high", "low" (AI guesses) or "none".</param>
/// <param name="FromAi">True when the AI made the suggestion (the page says "Suggested: please check").</param>
public sealed record TownSuggestionDto(
    string TownName,
    Guid? TownId,
    Guid? DistrictId,
    string? DistrictName,
    string Confidence,
    bool FromAi);
