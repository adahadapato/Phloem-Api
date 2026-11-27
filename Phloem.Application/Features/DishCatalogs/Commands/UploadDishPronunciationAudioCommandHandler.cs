using System.Security.Cryptography;
using MediatR;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.DishCatalogs.Commands;

/// <summary>Handles <see cref="UploadDishPronunciationAudioCommand"/>.</summary>
/// <remarks>
/// Stored in PUBLIC storage (anyone may hear how a dish is said) under a random name, so a new recording gets a new
/// link and phones never play an old cached one. The replaced file is deleted after saving.
/// </remarks>
public sealed class UploadDishPronunciationAudioCommandHandler(
    IDishCatalogRepository catalog,
    IFileStorage storage,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadDishPronunciationAudioCommand, Result<string>>
{
    private static readonly Dictionary<string, string> Extensions = new()
    {
        ["audio/mp4"] = "m4a",
        ["audio/mpeg"] = "mp3",
        ["audio/wav"] = "wav"
    };

    /// <summary>Checks, stores and records the clip.</summary>
    /// <param name="command">The upload.</param>
    /// <param name="ct">Cancels the work.</param>
    /// <returns>The clip's public link, or an error (not found, wrong format, too large).</returns>
    public async Task<Result<string>> Handle(UploadDishPronunciationAudioCommand command, CancellationToken ct)
    {
        var item = await catalog.GetByIdAsync(command.DishCatalogId, ct);
        if (item is null) return DishCatalogErrors.NotFound;
        if (command.SizeBytes > AudioFile.MaxFileSizeBytes) return DishCatalogErrors.AudioTooLarge;

        // 1. Read it (max 2 MB) to check its real type and work out its hash
        await using var buffer = new MemoryStream();
        await command.Content.CopyToAsync(buffer, ct);
        if (buffer.Length == 0) return DishCatalogErrors.AudioFormat;
        if (buffer.Length > AudioFile.MaxFileSizeBytes) return DishCatalogErrors.AudioTooLarge;

        var contentType = DetectContentType(buffer);
        if (contentType is null) return DishCatalogErrors.AudioFormat;

        buffer.Position = 0;
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(buffer, ct));

        // 2. Store it (public)
        var path = $"dish-pronunciations/{item.Id:N}-{Guid.CreateVersion7():N}.{Extensions[contentType]}";
        buffer.Position = 0;
        await storage.SaveAsync(buffer, path, contentType, StorageContainer.Public, ct);

        // 3. Record it, then remove the old file
        var replaced = item.SetPronunciationAudio(AudioFile.Create(path, contentType, buffer.Length, hash));
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            await storage.DeleteAsync(path, StorageContainer.Public, CancellationToken.None);
            throw;
        }

        if (replaced is not null) await storage.DeleteAsync(replaced.Path, StorageContainer.Public, ct);
        return storage.GetPublicUrl(path);
    }

    /// <summary>The real type from the first bytes: m4a ("ftyp" at byte 4), mp3 ("ID3" or a frame header), wav
    /// ("RIFF"…"WAVE"). Anything else (WebM, Ogg, video…) → null.</summary>
    private static string? DetectContentType(MemoryStream file)
    {
        var bytes = file.GetBuffer().AsSpan(0, (int)Math.Min(file.Length, 12));

        if (bytes.Length >= 12 && bytes[4..8].SequenceEqual("ftyp"u8))
        {
            // m4a / mp4 audio ("M4A ", "isom", "mp42"…); a video file would also pass here, but it'd be over 2 MB
            return "audio/mp4";
        }
        if (bytes.StartsWith("ID3"u8)) return "audio/mpeg";
        if (bytes.Length >= 2 && bytes[0] == 0xFF && (bytes[1] & 0xE0) == 0xE0) return "audio/mpeg";
        if (bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes[8..12].SequenceEqual("WAVE"u8)) return "audio/wav";
        return null;
    }
}
