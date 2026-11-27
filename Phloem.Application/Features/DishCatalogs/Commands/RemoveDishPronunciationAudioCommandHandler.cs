using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>Handles <see cref="RemoveDishPronunciationAudioCommand"/>: the file is deleted after saving.</summary>
public sealed class RemoveDishPronunciationAudioCommandHandler(
    IDishCatalogRepository catalog,
    IFileStorage storage,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveDishPronunciationAudioCommand, Result>
{
    /// <summary>Removes the recording (nothing to do when there is none).</summary>
    /// <param name="command">Which dish name.</param>
    /// <param name="ct">Cancels the work.</param>
    /// <returns>Success or <see cref="DishCatalogErrors.NotFound"/>.</returns>
    public async Task<Result> Handle(RemoveDishPronunciationAudioCommand command, CancellationToken ct)
    {
        var item = await catalog.GetByIdAsync(command.DishCatalogId, ct);
        if (item is null) return DishCatalogErrors.NotFound;

        var removed = item.RemovePronunciationAudio();
        if (removed is null) return Result.Success();

        await unitOfWork.SaveChangesAsync(ct);
        await storage.DeleteAsync(removed.Path, StorageContainer.Public, ct);
        return Result.Success();
    }
}
