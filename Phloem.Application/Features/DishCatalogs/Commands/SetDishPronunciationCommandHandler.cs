using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>Handles <see cref="SetDishPronunciationCommand"/>.</summary>
public sealed class SetDishPronunciationCommandHandler(IDishCatalogRepository catalog, IUnitOfWork unitOfWork)
    : IRequestHandler<SetDishPronunciationCommand, Result>
{
    /// <summary>Saves the written pronunciation and other spellings.</summary>
    /// <param name="command">What to save.</param>
    /// <param name="ct">Cancels the work.</param>
    /// <returns>Success, <see cref="DishCatalogErrors.NotFound"/> or <see cref="DishCatalogErrors.TooManyAliases"/>.</returns>
    public async Task<Result> Handle(SetDishPronunciationCommand command, CancellationToken ct)
    {
        var item = await catalog.GetByIdAsync(command.DishCatalogId, ct);
        if (item is null) return DishCatalogErrors.NotFound;

        var set = item.SetPronunciation(command.PronunciationGuide, command.Aliases);
        if (set.IsFailure) return set;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
