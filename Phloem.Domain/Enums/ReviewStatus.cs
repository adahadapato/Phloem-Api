namespace Phloem.Domain.Enums;

/// <summary>Where a review's comment is. The stars count from the start whatever the status.</summary>
public enum ReviewStatus
{
    /// <summary>The AI is checking the comment (usually about a minute); not shown yet.</summary>
    Checking = 1,

    /// <summary>Shown (stars only, or a comment the AI or staff passed).</summary>
    Published = 2,

    /// <summary>The AI wasn't happy (or couldn't check): waits on Admin → Moderation.</summary>
    WaitingForStaff = 3,

    /// <summary>Staff turned the comment down (spam, rude, personal details). Never shown.</summary>
    Rejected = 4,

    /// <summary>Staff took a published review down.</summary>
    Hidden = 5
}
