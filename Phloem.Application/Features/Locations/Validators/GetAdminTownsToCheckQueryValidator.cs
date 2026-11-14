using FluentValidation;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="GetAdminTownsToCheckQuery"/>.</summary>
public sealed class GetAdminTownsToCheckQueryValidator : AbstractValidator<GetAdminTownsToCheckQuery>
{
    /// <summary>A page and a sensible page size.</summary>
    public GetAdminTownsToCheckQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
