using FluentValidation;
using Phloem.Application.Features.Locations.Queries;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="GetDistrictsQuery"/>.</summary>
public sealed class GetDistrictsQueryValidator : AbstractValidator<GetDistrictsQuery>
{
    /// <summary>A state Id.</summary>
    public GetDistrictsQueryValidator() => RuleFor(x => x.RegionId).NotEmpty();
}
