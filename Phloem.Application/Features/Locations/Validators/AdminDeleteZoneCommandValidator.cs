using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminDeleteZoneCommand"/>.</summary>
public sealed class AdminDeleteZoneCommandValidator : AbstractValidator<AdminDeleteZoneCommand>
{
    /// <summary>A zone.</summary>
    public AdminDeleteZoneCommandValidator()
    {
        RuleFor(x => x.ZoneId).NotEmpty();
    }
}
