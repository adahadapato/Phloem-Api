using FluentValidation;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="SearchTownsQuery"/>.</summary>
public sealed class SearchTownsQueryValidator : AbstractValidator<SearchTownsQuery>
{
    /// <summary>A real country, some text, and a sensible number of suggestions.</summary>
    public SearchTownsQueryValidator()
    {
        RuleFor(x => x.Country).IsInEnum();
        RuleFor(x => x.Text).NotEmpty().MaximumLength(Town.NameMaxLength);
        RuleFor(x => x.Take).InclusiveBetween(1, 20);
    }
}
