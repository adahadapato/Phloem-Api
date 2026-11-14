using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminCheckTownCommand"/>.</summary>
public sealed class AdminCheckTownCommandValidator : AbstractValidator<AdminCheckTownCommand>
{
    /// <summary>A town; optionally an LGA and a spelling.</summary>
    public AdminCheckTownCommandValidator()
    {
        RuleFor(x => x.TownId).NotEmpty();
        RuleFor(x => x.DistrictId).NotEqual(Guid.Empty).When(x => x.DistrictId is not null);
        RuleFor(x => x.Name).MaximumLength(Town.NameMaxLength);
    }
}
