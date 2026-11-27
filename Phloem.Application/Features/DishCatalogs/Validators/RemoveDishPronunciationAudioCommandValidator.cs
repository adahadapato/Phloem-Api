using FluentValidation;
using Phloem.Application.Features.DishCatalogs.Commands;

namespace Phloem.Application.Features.DishCatalogs.Validators;

/// <summary>Checks <see cref="RemoveDishPronunciationAudioCommand"/>.</summary>
public sealed class RemoveDishPronunciationAudioCommandValidator : AbstractValidator<RemoveDishPronunciationAudioCommand>
{
    /// <summary>The rules.</summary>
    public RemoveDishPronunciationAudioCommandValidator()
    {
        RuleFor(x => x.DishCatalogId).NotEmpty();
    }
}
