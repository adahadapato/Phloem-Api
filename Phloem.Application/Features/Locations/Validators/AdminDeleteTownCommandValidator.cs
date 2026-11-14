using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminDeleteTownCommand"/>.</summary>
public sealed class AdminDeleteTownCommandValidator : AbstractValidator<AdminDeleteTownCommand>
{
    /// <summary>A town.</summary>
    public AdminDeleteTownCommandValidator()
    {
        RuleFor(x => x.TownId).NotEmpty();
    }
}
