using System.Security.Cryptography;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>
/// Courier documents (passport photo, ID, licence) in PRIVATE storage: saves them, removes replaced ones, and makes
/// short-lived links.
/// </summary>
/// <remarks>
/// <para><b>Photos</b> (JPEG, PNG, WebP, HEIC from the app's camera) go through the image pipeline: upright, ALL
/// metadata incl. GPS removed, at most ~1600 px so the text stays readable, WebP. <b>PDFs</b> are kept as they are.
/// The real type is read from the file's first bytes, never from its name.</para>
/// </remarks>
public sealed class CourierDocumentFiles(IImageProcessor images, IFileStorage storage, TimeProvider time)
{
    /// <summary>How long a document link works.</summary>
    public static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(10);

    /// <summary>Saves an upload.</summary>
    /// <param name="upload">The file.</param>
    /// <param name="fileName">Its name on the device (kept for staff).</param>
    /// <param name="userId">The courier.</param>
    /// <param name="type">Which document.</param>
    /// <param name="ct">Cancels the work.</param>
    /// <returns>The saved file; or <see cref="CourierErrors.DocumentFormat"/>, an <c>ImageErrors</c> error.</returns>
    public async Task<Result<DocumentFile>> SaveAsync(Stream upload, string? fileName, Guid userId,
                                                      CourierDocumentType type, CancellationToken ct)
    {
        await using var buffer = new MemoryStream();
        await upload.CopyToAsync(buffer, ct);
        if (buffer.Length == 0 || buffer.Length > DocumentFile.MaxFileSizeBytes) return CourierErrors.DocumentFormat;

        var now = time.GetUtcNow().UtcDateTime;
        var folder = $"couriers/documents/{userId:N}/{now:yyyy}";
        var name = $"{type.ToString().ToLowerInvariant()}-{Guid.CreateVersion7():N}";

        // PDF: kept as it is
        if (buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, 4)).StartsWith("%PDF"u8))
        {
            buffer.Position = 0;
            var pdfHash = Convert.ToHexString(await SHA256.HashDataAsync(buffer, ct));
            var pdfPath = $"{folder}/{name}.pdf";
            buffer.Position = 0;
            await storage.SaveAsync(buffer, pdfPath, "application/pdf", StorageContainer.Private, ct);
            return DocumentFile.Create(pdfPath, OriginalName(fileName, type, "pdf"), "application/pdf",
                                       buffer.Length, pdfHash);
        }

        // Photo: through the image pipeline (fails with ImageErrors.NotAnImage for anything else)
        buffer.Position = 0;
        var processed = await images.ProcessDeliveryPhotoAsync(buffer, ct);
        if (processed.IsFailure) return processed.Error;

        await using var image = processed.Value;
        var path = $"{folder}/{name}.webp";
        await storage.SaveAsync(image.FullSize, path, image.ContentType, StorageContainer.Private, ct);
        return DocumentFile.Create(path, OriginalName(fileName, type, "webp"), image.ContentType,
                                   image.FileSizeBytes, image.Hash);
    }

    /// <summary>Removes a file (a replaced document, or one saved for a refused upload).</summary>
    public Task DeleteAsync(DocumentFile file, CancellationToken ct) =>
        storage.DeleteAsync(file.Path, StorageContainer.Private, ct);

    /// <summary>A link that stops working after <see cref="LinkLifetime"/>.</summary>
    public async Task<string> LinkAsync(DocumentFile file, CancellationToken ct) =>
        (await storage.GetTemporaryUrlAsync(file.Path, LinkLifetime, ct)).ToString();

    private static string OriginalName(string? fileName, CourierDocumentType type, string extension)
    {
        var name = Path.GetFileNameWithoutExtension(Path.GetFileName(fileName ?? string.Empty)).Trim();
        if (string.IsNullOrWhiteSpace(name)) name = type.ToString();
        var max = DocumentFile.OriginalFileNameMaxLength - extension.Length - 1;
        if (name.Length > max) name = name[..max];
        return $"{name}.{extension}";
    }
}
