using FluentValidation;
using Phloem.Application.Features.DishCatalogs.Commands;
using Phloem.Domain.Entities;

namespace Phloem.Application.Features.DishCatalogs.Validators;

/// <summary>Checks <see cref="SetDishPronunciationCommand"/> before the Domain sees it.</summary>
public sealed class SetDishPronunciationCommandValidator : AbstractValidator<SetDishPronunciationCommand>
{
    /// <summary>The rules.</summary>
    public SetDishPronunciationCommandValidator()
    {
        RuleFor(x => x.DishCatalogId).NotEmpty();
        RuleFor(x => x.PronunciationGuide).MaximumLength(DishCatalog.PronunciationGuideMaxLength);
        RuleFor(x => x.Aliases)
            .Must(a => a is null || a.Count(s => !string.IsNullOrWhiteSpace(s)) <= DishCatalog.MaxAliases)
            .WithMessage($"Please give at most {DishCatalog.MaxAliases} other spellings.");
        RuleForEach(x => x.Aliases)
            .Must(a => a is null || a.Trim().Length <= DishCatalog.AliasMaxLength)
            .WithMessage($"Each spelling can be at most {DishCatalog.AliasMaxLength} characters.");
    }
}
