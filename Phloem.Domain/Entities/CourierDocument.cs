using Phloem.Domain.Enums;
using Phloem.Domain.ValueObjects;

namespace Phloem.Domain.Entities;

/// <summary>
/// A document a courier gave when registering (passport photo, national ID, driving licence), with its number.
/// Belongs to a <see cref="CourierRegistration"/> and is only created / changed through it. One per type.
/// </summary>
/// <remarks>Files are in PRIVATE storage; staff open them through short-lived links (audited).</remarks>
public class CourierDocument : Entity<Guid>
{
    /// <summary>Longest stored number (tidied: capitals and digits).</summary>
    public const int NumberMaxLength = 20;

    /// <summary>Longest rejection reason.</summary>
    public const int ReasonMaxLength = 500;

    /// <summary>For EF Core.</summary>
    protected CourierDocument() { }

    internal CourierDocument(Guid registrationId, CourierDocumentType type, DocumentFile file, string? number,
                             DateTime utcNow)
        : base(Guid.CreateVersion7())
    {
        RegistrationId = registrationId;
        Type = type;
        File = file;
        Number = number;
        UploadedAtUtc = utcNow;
        Status = DocumentStatus.Pending;
    }

    /// <summary>The registration it belongs to.</summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>Which document.</summary>
    public CourierDocumentType Type { get; private set; }

    /// <summary>The file (private).</summary>
    public DocumentFile File { get; private set; } = null!;

    /// <summary>The ID / licence number, tidied (capitals and digits); null for the passport photo.</summary>
    public string? Number { get; private set; }

    /// <summary>When it was given (UTC).</summary>
    public DateTime UploadedAtUtc { get; private set; }

    /// <summary>Pending, Accepted or Rejected.</summary>
    public DocumentStatus Status { get; private set; }

    /// <summary>Why it was rejected (the courier sees it).</summary>
    public string? RejectionReason { get; private set; }

    /// <summary>Who reviewed it.</summary>
    public Guid? ReviewedBy { get; private set; }

    /// <summary>When (UTC).</summary>
    public DateTime? ReviewedAtUtc { get; private set; }

    internal void Accept(Guid staffId, DateTime utcNow)
    {
        Status = DocumentStatus.Accepted;
        RejectionReason = null;
        ReviewedBy = staffId;
        ReviewedAtUtc = utcNow;
    }

    internal void Reject(Guid staffId, string reason, DateTime utcNow)
    {
        Status = DocumentStatus.Rejected;
        RejectionReason = reason.Length <= ReasonMaxLength ? reason : reason[..ReasonMaxLength];
        ReviewedBy = staffId;
        ReviewedAtUtc = utcNow;
    }
}
