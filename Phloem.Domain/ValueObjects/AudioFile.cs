namespace Phloem.Domain.ValueObjects;

/// <summary>
/// A short audio clip kept in storage: today the pronunciation of a dish name (<see cref="Entities.DishCatalog"/>).
/// </summary>
/// <remarks>
/// <para><b>Formats:</b> only those every phone and browser can PLAY: m4a (AAC), mp3 and wav. WebM / Ogg (what some
/// browsers record) aren't accepted because iPhones can't play them; the server can't convert audio on the current
/// hosting.</para>
/// <para><b>Size:</b> up to <see cref="MaxFileSizeBytes"/> (2 MB): about 10 seconds of wav, the biggest of the three,
/// and far more than a name needs. The real type is checked from the file's first bytes by the Application layer.</para>
/// </remarks>
public sealed class AudioFile : ValueObject
{
    /// <summary>Largest clip accepted: 2 MB.</summary>
    public const long MaxFileSizeBytes = 2 * 1024 * 1024;

    /// <summary>The formats accepted (checked from the file's bytes, not its name).</summary>
    public static readonly IReadOnlyList<string> AllowedContentTypes = ["audio/mp4", "audio/mpeg", "audio/wav"];

    /// <summary>Message for a file that isn't one of <see cref="AllowedContentTypes"/>.</summary>
    public const string InvalidFormatMessage = "Please upload an m4a, mp3 or wav recording.";

    /// <summary>Message for a file over <see cref="MaxFileSizeBytes"/>.</summary>
    public const string TooLargeMessage = "The recording is too long. Please keep it under 10 seconds (2 MB).";

    /// <summary>Column length for <see cref="Path"/>.</summary>
    public const int PathMaxLength = 500;

    /// <summary>Column length for <see cref="ContentType"/>.</summary>
    public const int ContentTypeMaxLength = 50;

    /// <summary>Column length for <see cref="Hash"/> (SHA-256 as hex).</summary>
    public const int HashMaxLength = 64;

    /// <summary>For EF Core.</summary>
    private AudioFile()
    {
        Path = string.Empty;
        ContentType = string.Empty;
        Hash = string.Empty;
    }

    private AudioFile(string path, string contentType, long fileSizeBytes, string hash)
    {
        Path = path;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        Hash = hash;
    }

    /// <summary>Where it is stored (public storage).</summary>
    public string Path { get; }

    /// <summary>One of <see cref="AllowedContentTypes"/>.</summary>
    public string ContentType { get; }

    /// <summary>Size in bytes.</summary>
    public long FileSizeBytes { get; }

    /// <summary>SHA-256 of the file, upper-case hex.</summary>
    public string Hash { get; }

    /// <summary>Describes a clip that has been checked and stored.</summary>
    /// <param name="path">Where it is stored.</param>
    /// <param name="contentType">One of <see cref="AllowedContentTypes"/>.</param>
    /// <param name="fileSizeBytes">Size in bytes (1 – <see cref="MaxFileSizeBytes"/>).</param>
    /// <param name="hash">SHA-256 as hex.</param>
    /// <returns>The clip.</returns>
    /// <exception cref="ArgumentException">Blank values, a type not allowed, or a file too large.</exception>
    public static AudioFile Create(string path, string contentType, long fileSizeBytes, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fileSizeBytes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(path.Trim().Length, PathMaxLength, nameof(path));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hash.Trim().Length, HashMaxLength, nameof(hash));

        var type = contentType.Trim().ToLowerInvariant();
        if (!AllowedContentTypes.Contains(type))
            throw new ArgumentException(InvalidFormatMessage, nameof(contentType));
        if (fileSizeBytes > MaxFileSizeBytes)
            throw new ArgumentException(TooLargeMessage, nameof(fileSizeBytes));

        return new AudioFile(path.Trim(), type, fileSizeBytes, hash.Trim().ToUpperInvariant());
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetAtomicValues()
    {
        yield return Path;
        yield return ContentType;
        yield return FileSizeBytes;
        yield return Hash;
    }
}
