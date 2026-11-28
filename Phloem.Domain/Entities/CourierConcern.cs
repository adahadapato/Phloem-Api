using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.Entities;

/// <summary>
/// "This isn't my courier": a customer (or parcel sender) says the person at the door doesn't match the courier
/// their app shows. Phloem staff are alerted at once; a person closes it with a note once dealt with.
/// </summary>
/// <remarks>Door safety (owners' decision, 28 Nov 2026). Kept as a record: which delivery, who raised it, which
/// courier was assigned, what staff found.</remarks>
public class CourierConcern : Entity<Guid>
{
    /// <summary>Longest note.</summary>
    public const int NoteMaxLength = 500;

    /// <summary>Longest reference (order or tracking number).</summary>
    public const int ReferenceMaxLength = 30;

    /// <summary>For EF Core.</summary>
    protected CourierConcern() { }

    private CourierConcern(Guid id) : base(id) { }

    /// <summary>Food order or parcel.</summary>
    public CourierConcernKind Kind { get; private set; }

    /// <summary>The order number or tracking number.</summary>
    public string Reference { get; private set; } = string.Empty;

    /// <summary>Who raised it (the customer or parcel sender).</summary>
    public Guid RaisedBy { get; private set; }

    /// <summary>The courier the delivery was given to at the time.</summary>
    public Guid? CourierId { get; private set; }

    /// <summary>The courier's name at the time (snapshot).</summary>
    public string? CourierName { get; private set; }

    /// <summary>The delivery's country (staff see their countries).</summary>
    public Country Country { get; private set; }

    /// <summary>What the customer said, e.g. "Different person, no Phloem bag".</summary>
    public string? Note { get; private set; }

    /// <summary>When it was raised (UTC).</summary>
    public DateTime RaisedAtUtc { get; private set; }

    /// <summary>True once staff have dealt with it.</summary>
    public bool IsClosed { get; private set; }

    /// <summary>Who closed it.</summary>
    public Guid? ClosedBy { get; private set; }

    /// <summary>When (UTC).</summary>
    public DateTime? ClosedAtUtc { get; private set; }

    /// <summary>What staff found / did.</summary>
    public string? StaffNote { get; private set; }

    /// <summary>A new alert.</summary>
    public static CourierConcern Raise(CourierConcernKind kind, string reference, Guid raisedBy, Guid? courierId,
                                       string? courierName, Country country, string? note, DateTime utcNow)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        ArgumentException.ThrowIfNullOrWhiteSpace(reference);
        if (raisedBy == Guid.Empty) throw new ArgumentException("Who raised it is required.", nameof(raisedBy));

        return new CourierConcern(Guid.CreateVersion7())
        {
            Kind = kind,
            Reference = Cut(reference.Trim(), ReferenceMaxLength)!,
            RaisedBy = raisedBy,
            CourierId = courierId,
            CourierName = courierName,
            Country = country,
            Note = Cut(note?.Trim(), NoteMaxLength),
            RaisedAtUtc = utcNow
        };
    }

    /// <summary>Staff dealt with it.</summary>
    /// <returns>Success; or <see cref="DeliveryErrors.ConcernAlreadyClosed"/>.</returns>
    public Result Close(Guid staffId, string? note, DateTime utcNow)
    {
        if (IsClosed) return DeliveryErrors.ConcernAlreadyClosed;
        IsClosed = true;
        ClosedBy = staffId;
        ClosedAtUtc = utcNow;
        StaffNote = Cut(note?.Trim(), NoteMaxLength);
        return Result.Success();
    }

    private static string? Cut(string? value, int max) =>
        string.IsNullOrEmpty(value) ? null : value.Length <= max ? value : value[..max];
}
