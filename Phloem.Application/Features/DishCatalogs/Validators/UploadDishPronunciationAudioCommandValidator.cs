using FluentValidation;
using Phloem.Application.Features.DishCatalogs.Commands;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.DishCatalogs.Validators;

/// <summary>Checks <see cref="UploadDishPronunciationAudioCommand"/> (the handler checks the real type).</summary>
public sealed class UploadDishPronunciationAudioCommandValidator : AbstractValidator<UploadDishPronunciationAudioCommand>
{
    /// <summary>The rules.</summary>
    public UploadDishPronunciationAudioCommandValidator()
    {
        RuleFor(x => x.DishCatalogId).NotEmpty();
        RuleFor(x => x.SizeBytes)
            .GreaterThan(0).WithMessage("Please choose a recording.")
            .LessThanOrEqualTo(AudioFile.MaxFileSizeBytes).WithMessage(AudioFile.TooLargeMessage);
    }
}
