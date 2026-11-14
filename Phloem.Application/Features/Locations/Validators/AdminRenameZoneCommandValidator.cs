using FluentValidation;
using Phloem.Application.Features.Locations.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.Locations.Validators;

/// <summary>Input checks for <see cref="AdminRenameZoneCommand"/>.</summary>
public sealed class AdminRenameZoneCommandValidator : AbstractValidator<AdminRenameZoneCommand>
{
    /// <summary>A zone and its new name.</summary>
    public AdminRenameZoneCommandValidator()
    {
        RuleFor(x => x.ZoneId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(DeliveryZone.NameMaxLength);
    }
}
