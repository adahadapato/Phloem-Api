using FluentValidation;
using Phloem.Application.Features.Locations.Queries;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="GetAdminZonesQuery"/>.</summary>
public sealed class GetAdminZonesQueryValidator : AbstractValidator<GetAdminZonesQuery>
{
    /// <summary>A real country.</summary>
    public GetAdminZonesQueryValidator()
    {
        RuleFor(x => x.Country).IsInEnum();
    }
}
