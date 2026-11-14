using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminMoveRegionToZoneCommand"/>.</summary>
public sealed class AdminMoveRegionToZoneCommandValidator : AbstractValidator<AdminMoveRegionToZoneCommand>
{
    /// <summary>A state, and a real zone or none.</summary>
    public AdminMoveRegionToZoneCommandValidator()
    {
        RuleFor(x => x.RegionId).NotEmpty();
        RuleFor(x => x.ZoneId).NotEqual(Guid.Empty).When(x => x.ZoneId is not null);
    }
}
