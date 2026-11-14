using FluentValidation;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="SuggestTownDistrictQuery"/>.</summary>
public sealed class SuggestTownDistrictQueryValidator : AbstractValidator<SuggestTownDistrictQuery>
{
    /// <summary>A state and a town name with letters in it.</summary>
    public SuggestTownDistrictQueryValidator()
    {
        RuleFor(x => x.RegionId).NotEmpty();
        RuleFor(x => x.TownName).NotEmpty().MaximumLength(Town.NameMaxLength)
            .Must(t => Town.Normalise(t ?? string.Empty).Length >= 2)
            .WithMessage("Please type the name of the town or area.");
    }
}
