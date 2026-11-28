using Phloem.Domain.Enums;
using Phloem.Domain.Rules;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Domain.Entities;

/// <summary>
/// Someone's registration as a courier: their documents, where it stands, and the staff decision. One per person.
/// Their vehicle is a separate record (<see cref="CourierVehicle"/>, with its AI photo check).
/// </summary>
/// <remarks>
/// <para><b>Flow:</b> <see cref="CourierRegistrationStatus.Draft"/> (adding vehicle + documents) → <see cref="Submit"/>
/// → <see cref="CourierRegistrationStatus.WaitingForStaff"/> → an Admin, or the country's Country Manager, approves
/// (the person gets the Courier role) or rejects with a reason, marking which documents to redo → fixed and sent
/// again.</para>
/// <para><b>Same checks for every courier</b> (owners, 28 Nov 2026): independent couriers, Phloem's own, those a shop
/// brings, and sellers who deliver their own orders. Nobody can be given deliveries without an approved
/// registration.</para>
/// <para>What's required depends on the country and vehicle: <see cref="CourierRequirements"/>.</para>
/// </remarks>
public class CourierRegistration : Entity<Guid>
{
    /// <summary>Longest decision note / reason.</summary>
    public const int NoteMaxLength = 500;

    private readonly List<CourierDocument> _documents = [];

    /// <summary>For EF Core.</summary>
    protected CourierRegistration() { }

    private CourierRegistration(Guid id) : base(id) { }

    /// <summary>The person (user / profile Id).</summary>
    public Guid UserId { get; private set; }

    /// <summary>Where they deliver (their profile's country; updated each time they send it).</summary>
    public Country Country { get; private set; }

    /// <summary>Where it stands.</summary>
    public CourierRegistrationStatus Status { get; private set; }

    /// <summary>When it was last sent (UTC).</summary>
    public DateTime? SubmittedAtUtc { get; private set; }

    /// <summary>Who decided last.</summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>When (UTC).</summary>
    public DateTime? DecidedAtUtc { get; private set; }

    /// <summary>Why it was rejected (the person sees it), or a note on approval.</summary>
    public string? DecisionNote { get; private set; }

    /// <summary>The documents (one per type).</summary>
    public virtual IReadOnlyCollection<CourierDocument> Documents => _documents.AsReadOnly();

    /// <summary>True once approved: can be given deliveries.</summary>
    public bool IsApproved => Status == CourierRegistrationStatus.Approved;

    /// <summary>Starts a registration.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="country">Their country.</param>
    public static CourierRegistration Start(Guid userId, Country country)
    {
        if (userId == Guid.Empty) throw new ArgumentException("A person is required.", nameof(userId));
        return new CourierRegistration(Guid.CreateVersion7())
        {
            UserId = userId,
            Country = country,
            Status = CourierRegistrationStatus.Draft
        };
    }

    /// <summary>The document of a type, or null.</summary>
    public CourierDocument? Document(CourierDocumentType type) => _documents.FirstOrDefault(d => d.Type == type);

    /// <summary>
    /// Adds a document, replacing one of the same type. Allowed until approved (an approved courier who needs to
    /// change a document contacts Phloem). The person's country is used for the number's format.
    /// </summary>
    /// <param name="type">Which document.</param>
    /// <param name="file">The saved file.</param>
    /// <param name="number">The ID / licence number as typed (required except for the passport photo).</param>
    /// <param name="country">The person's country now.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <returns>The file it replaced (to delete), or null; or <see cref="CourierErrors.AlreadyApproved"/>,
    /// <see cref="CourierErrors.NumberRequired"/>, <see cref="CourierErrors.NumberInvalid"/>,
    /// <see cref="CourierErrors.PhotoMustBeImage"/>.</returns>
    public Result<DocumentFile?> AddDocument(CourierDocumentType type, DocumentFile file, string? number,
                                             Country country, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(file);
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        if (Status == CourierRegistrationStatus.Approved) return CourierErrors.AlreadyApproved;
        if (type == CourierDocumentType.PassportPhoto && file.ContentType == "application/pdf")
            return CourierErrors.PhotoMustBeImage;

        string? tidy = null;
        if (CourierRequirements.NeedsNumber(type))
        {
            if (string.IsNullOrWhiteSpace(number)) return CourierErrors.NumberRequired(type, country);
            tidy = CourierRequirements.TidyNumber(type, country, number);
            if (tidy is null) return CourierErrors.NumberInvalid(type, country);
        }

        Country = country;
        var old = Document(type);
        if (old is not null) _documents.Remove(old);
        _documents.Add(new CourierDocument(Id, type, file, tidy, utcNow));
        return Result.Success(old?.File);
    }

    /// <summary>The required documents that are missing or were rejected (still to give).</summary>
    /// <param name="mobility">How they get around (from their vehicle details).</param>
    public IReadOnlyList<CourierDocumentType> StillNeeded(MobilityType mobility) =>
        CourierRequirements.RequiredDocuments(Country, mobility)
                           .Where(t => Document(t) is not { Status: not DocumentStatus.Rejected })
                           .ToList();

    /// <summary>Sends the registration to staff.</summary>
    /// <param name="mobility">How they get around (their current vehicle details must exist).</param>
    /// <param name="age">Their age today (from their profile), or null when not given.</param>
    /// <param name="country">Their country now.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <returns>Success; or <see cref="CourierErrors.AlreadyApproved"/>, <see cref="CourierErrors.AlreadyWaiting"/>,
    /// <see cref="CourierErrors.DateOfBirthRequired"/>, <see cref="CourierErrors.TooYoung"/>,
    /// <see cref="CourierErrors.DocumentsMissing"/>.</returns>
    public Result Submit(MobilityType mobility, int? age, Country country, DateTime utcNow)
    {
        if (Status == CourierRegistrationStatus.Approved) return CourierErrors.AlreadyApproved;
        if (Status == CourierRegistrationStatus.WaitingForStaff) return CourierErrors.AlreadyWaiting;
        if (age is null) return CourierErrors.DateOfBirthRequired;
        if (age < CourierRequirements.MinimumAge) return CourierErrors.TooYoung;

        Country = country;
        var missing = StillNeeded(mobility);
        if (missing.Count > 0)
            return CourierErrors.DocumentsMissing(missing.Select(t => CourierRequirements.DocumentName(t, country)));

        Status = CourierRegistrationStatus.WaitingForStaff;
        SubmittedAtUtc = utcNow;
        return Result.Success();
    }

    /// <summary>Staff approve: every document is accepted.</summary>
    /// <param name="staffId">Who.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <param name="note">Optional note.</param>
    /// <returns>Success; or <see cref="CourierErrors.RegistrationNoLongerWaiting"/>.</returns>
    public Result Approve(Guid staffId, DateTime utcNow, string? note = null)
    {
        if (Status != CourierRegistrationStatus.WaitingForStaff) return CourierErrors.RegistrationNoLongerWaiting;

        foreach (var document in _documents) document.Accept(staffId, utcNow);
        Decide(CourierRegistrationStatus.Approved, staffId, utcNow, note);
        return Result.Success();
    }

    /// <summary>
    /// Staff reject with a reason the person sees; the documents to redo are marked rejected, the others are kept.
    /// </summary>
    /// <param name="staffId">Who.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <param name="reason">Why (required).</param>
    /// <param name="redo">Documents to give again (may be empty, e.g. when only the vehicle is wrong).</param>
    /// <returns>Success; or <see cref="CourierErrors.ReasonRequired"/>,
    /// <see cref="CourierErrors.RegistrationNoLongerWaiting"/>.</returns>
    public Result Reject(Guid staffId, DateTime utcNow, string reason, IReadOnlyCollection<CourierDocumentType> redo)
    {
        if (string.IsNullOrWhiteSpace(reason)) return CourierErrors.ReasonRequired;
        if (Status != CourierRegistrationStatus.WaitingForStaff) return CourierErrors.RegistrationNoLongerWaiting;

        foreach (var document in _documents.Where(d => redo.Contains(d.Type)))
            document.Reject(staffId, reason.Trim(), utcNow);
        Decide(CourierRegistrationStatus.Rejected, staffId, utcNow, reason);
        return Result.Success();
    }

    private void Decide(CourierRegistrationStatus outcome, Guid staffId, DateTime utcNow, string? note)
    {
        if (staffId == Guid.Empty) throw new ArgumentException("Who decided is required.", nameof(staffId));
        Status = outcome;
        DecidedBy = staffId;
        DecidedAtUtc = utcNow;
        var text = note?.Trim();
        DecisionNote = string.IsNullOrEmpty(text) ? null : text.Length <= NoteMaxLength ? text : text[..NoteMaxLength];
    }
}
