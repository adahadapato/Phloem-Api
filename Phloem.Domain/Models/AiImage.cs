namespace Phloem.Domain.Models;

/// <summary>A photo sent to the AI together with a job's input (e.g. a courier's vehicle).</summary>
/// <param name="Label">What the photo is, e.g. "front"; written into the AI log (the photo itself is not logged).</param>
/// <param name="Content">The image bytes (already processed: upright, metadata removed, at most ~1600 px).</param>
/// <param name="MediaType">"image/webp", "image/jpeg" or "image/png".</param>
public sealed record AiImage(string Label, ReadOnlyMemory<byte> Content, string MediaType)
{
    /// <summary>Most photos one call may carry (keeps cost and time predictable).</summary>
    public const int MaxPerCall = 4;

    /// <summary>Formats the AI providers accept.</summary>
    public static readonly IReadOnlyList<string> AllowedMediaTypes = ["image/webp", "image/jpeg", "image/png"];

    /// <summary>One line for the AI log, e.g. "front (image/webp, 182 KB)".</summary>
    public string Describe() => $"{Label} ({MediaType}, {Math.Max(1, Content.Length / 1024)} KB)";
}
