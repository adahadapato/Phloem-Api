using FluentValidation;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="GetRegionsQuery"/>.</summary>
public sealed class GetRegionsQueryValidator : AbstractValidator<GetRegionsQuery>
{
    /// <summary>A real country.</summary>
    public GetRegionsQueryValidator() => RuleFor(x => x.Country).IsInEnum();
}
