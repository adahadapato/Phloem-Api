using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminCreateZoneCommand"/>.</summary>
public sealed class AdminCreateZoneCommandValidator : AbstractValidator<AdminCreateZoneCommand>
{
    /// <summary>A real country and a zone name.</summary>
    public AdminCreateZoneCommandValidator()
    {
        RuleFor(x => x.Country).IsInEnum();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(DeliveryZone.NameMaxLength);
    }
}
