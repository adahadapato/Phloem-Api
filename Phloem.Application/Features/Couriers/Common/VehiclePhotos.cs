using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>
/// Couriers' vehicle photos: processes and saves them in PRIVATE storage (they show a number plate), keeps the bytes
/// for the AI check, removes them again if the details are refused, and makes short-lived links to show them.
/// </summary>
public sealed class VehiclePhotos(IImageProcessor images, IFileStorage storage, TimeProvider time)
{
    /// <summary>How long a photo link works.</summary>
    public static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(15);

    /// <summary>One saved photo: what the database keeps, and the bytes the AI looks at.</summary>
    /// <param name="File">The stored image (path, size, hash).</param>
    /// <param name="ForAi">The same picture for the AI check.</param>
    public sealed record Saved(ImageFile File, AiImage ForAi);

    /// <summary>
    /// Processes the upload (upright, ALL metadata incl. GPS removed, ≤ 1600 px so the plate stays readable, WebP)
    /// and saves it.
    /// </summary>
    /// <param name="upload">The photo from the courier's camera.</param>
    /// <param name="userId">The courier (part of the path, to make support easier).</param>
    /// <param name="label">"front" or "side".</param>
    /// <param name="ct">Cancels processing and saving.</param>
    /// <returns>The saved photo; or an <c>ImageErrors</c> error the courier can fix (not a photo, too large).</returns>
    public async Task<Result<Saved>> SaveAsync(Stream upload, Guid userId, string label, CancellationToken ct)
    {
        var processed = await images.ProcessDeliveryPhotoAsync(upload, ct);
        if (processed.IsFailure) return processed.Error;

        await using var image = processed.Value;
        using var copy = new MemoryStream();
        await image.FullSize.CopyToAsync(copy, ct);
        var bytes = copy.ToArray();

        var now = time.GetUtcNow().UtcDateTime;
        var path = $"couriers/vehicles/{userId:N}/{now:yyyy}/{now:MM}/{label}-{Guid.CreateVersion7():N}.webp";
        await using (var content = new MemoryStream(bytes, writable: false))
            await storage.SaveAsync(content, path, image.ContentType, StorageContainer.Private, ct);

        var file = ImageFile.Create(path, null, image.ContentType, bytes.LongLength, image.Dimensions, image.Hash);
        return new Saved(file, new AiImage(label, bytes, image.ContentType));
    }

    /// <summary>Removes photos saved for details that were then refused.</summary>
    /// <param name="files">The saved photos.</param>
    /// <param name="ct">Cancels the calls.</param>
    public async Task DeleteAsync(IEnumerable<ImageFile?> files, CancellationToken ct)
    {
        foreach (var file in files)
            if (file is not null) await storage.DeleteAsync(file.Path, StorageContainer.Private, ct);
    }

    /// <summary>A link to a photo that stops working after <see cref="LinkLifetime"/>; null when there's no photo.</summary>
    /// <param name="file">The photo.</param>
    /// <param name="ct">Cancels the call.</param>
    public async Task<string?> LinkAsync(ImageFile? file, CancellationToken ct) =>
        file is null ? null : (await storage.GetTemporaryUrlAsync(file.Path, LinkLifetime, ct)).ToString();
}
