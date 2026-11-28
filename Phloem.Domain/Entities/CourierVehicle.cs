using Phloem.Domain.Enums;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;
using Phloem.Domain.ValueObjects;

namespace Phloem.Domain.Entities;

/// <summary>
/// The vehicle details a courier sent: how they get around, the registration number and two live-camera photos
/// (front with the number plate, and side), with what the automatic check found and the staff decision.
/// </summary>
/// <remarks>
/// <para><b>Flow:</b> the courier sends details → the AI describes the photos WITHOUT being told what the courier
/// typed, and this class compares (type, plate, real photo) → <see cref="VehicleAiFinding.LooksRight"/> (green tick)
/// or <see cref="VehicleAiFinding.NeedsLook"/> → a person approves or rejects on Admin → Couriers. The AI never
/// rejects anyone.</para>
/// <para><b>History:</b> every sending is its own row. Sending new details marks the previous one
/// <see cref="VehicleCheckStatus.Replaced"/>; old rows and photos are kept, so Phloem can always say which vehicle a
/// courier had on a given day.</para>
/// <para>Photos live in PRIVATE storage (they show a number plate).</para>
/// </remarks>
public class CourierVehicle : Entity<Guid>
{
    /// <summary>Longest registration number kept (letters and digits only, after tidying).</summary>
    public const int RegistrationMaxLength = 15;

    /// <summary>Longest make / model, e.g. "Bajaj Boxer".</summary>
    public const int MakeMaxLength = 50;

    /// <summary>Longest colour.</summary>
    public const int ColourMaxLength = 30;

    /// <summary>Longest reason or note.</summary>
    public const int ReasonMaxLength = 500;

    /// <summary>Longest short AI field (vehicle word, plate as read).</summary>
    public const int LabelMaxLength = 40;

    /// <summary>For EF Core.</summary>
    protected CourierVehicle() { }

    private CourierVehicle(Guid id) : base(id) { }

    /// <summary>The courier (their user / profile Id).</summary>
    public Guid UserId { get; private set; }

    /// <summary>Where they deliver (their profile's country when they sent it).</summary>
    public Country Country { get; private set; }

    /// <summary>How they get around.</summary>
    public MobilityType Mobility { get; private set; }

    /// <summary>Number plate, tidied: capitals and digits only (e.g. "LND123AB"); null when there's no plate.</summary>
    public string? RegistrationNumber { get; private set; }

    /// <summary>Make / model, e.g. "Bajaj Boxer" (optional).</summary>
    public string? Make { get; private set; }

    /// <summary>Colour, shown to the customer later ("Red motorbike, LND 123 AB").</summary>
    public string? Colour { get; private set; }

    /// <summary>Front, with the number plate (private).</summary>
    public ImageFile? FrontPhoto { get; private set; }

    /// <summary>Side (private).</summary>
    public ImageFile? SidePhoto { get; private set; }

    /// <summary>When the courier sent it (UTC).</summary>
    public DateTime SubmittedAtUtc { get; private set; }

    /// <summary>Where it is.</summary>
    public VehicleCheckStatus Status { get; private set; }

    /// <summary>What the automatic check concluded.</summary>
    public VehicleAiFinding AiFinding { get; private set; }

    /// <summary>The AI's word for what's in the photos ("motorbike", "car", "other"…).</summary>
    public string? AiVehicleType { get; private set; }

    /// <summary>The number plate as the AI read it (raw).</summary>
    public string? AiPlateText { get; private set; }

    /// <summary>The AI's vehicle fits the chosen type.</summary>
    public bool? TypeMatches { get; private set; }

    /// <summary>The plate read matches the typed number; null when there's no plate to check.</summary>
    public bool? PlateMatches { get; private set; }

    /// <summary>False when the AI thinks it's a photo of a screen, a printout or a downloaded picture.</summary>
    public bool? LooksLikeRealPhoto { get; private set; }

    /// <summary>The AI's sentence for staff, or why it couldn't check.</summary>
    public string? AiReason { get; private set; }

    /// <summary>The AI call (in the AI log).</summary>
    public Guid? AiCallId { get; private set; }

    /// <summary>Another courier sent the very same photo (same file hash).</summary>
    public Guid? PhotoAlsoUsedBy { get; private set; }

    /// <summary>Another courier's current vehicle has the same registration number.</summary>
    public Guid? RegistrationAlsoUsedBy { get; private set; }

    /// <summary>Who decided.</summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>When (UTC).</summary>
    public DateTime? DecidedAtUtc { get; private set; }

    /// <summary>Why it was rejected (the courier sees it), or an optional note on approval.</summary>
    public string? StaffNote { get; private set; }

    /// <summary>True unless newer details replaced it.</summary>
    public bool IsCurrent => Status != VehicleCheckStatus.Replaced;

    /// <summary>The courier sends their vehicle details.</summary>
    /// <param name="userId">The courier.</param>
    /// <param name="country">Their country.</param>
    /// <param name="mobility">How they get around.</param>
    /// <param name="registrationNumber">As typed; required for motorbikes, keke, cars and vans, ignored otherwise.</param>
    /// <param name="make">Optional make / model.</param>
    /// <param name="colour">Optional colour.</param>
    /// <param name="frontPhoto">Front with the plate; required unless on foot.</param>
    /// <param name="sidePhoto">Side; required unless on foot.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <returns>The details, waiting for the check; or <see cref="CourierErrors.RegistrationRequired"/>,
    /// <see cref="CourierErrors.RegistrationInvalid"/>, <see cref="CourierErrors.PhotosRequired"/>.</returns>
    public static Result<CourierVehicle> Submit(Guid userId, Country country, MobilityType mobility,
                                                string? registrationNumber, string? make, string? colour,
                                                ImageFile? frontPhoto, ImageFile? sidePhoto, DateTime utcNow)
    {
        if (userId == Guid.Empty) throw new ArgumentException("A courier is required.", nameof(userId));
        if (!Enum.IsDefined(mobility)) throw new ArgumentOutOfRangeException(nameof(mobility));

        string? plate = null;
        if (mobility.NeedsRegistration())
        {
            if (string.IsNullOrWhiteSpace(registrationNumber)) return CourierErrors.RegistrationRequired;
            plate = TidyPlate(registrationNumber);
            if (plate.Length is < 2 or > RegistrationMaxLength) return CourierErrors.RegistrationInvalid;
        }

        if (mobility.NeedsPhotos() && (frontPhoto is null || sidePhoto is null)) return CourierErrors.PhotosRequired;

        var vehicle = new CourierVehicle(Guid.CreateVersion7())
        {
            UserId = userId,
            Country = country,
            Mobility = mobility,
            RegistrationNumber = plate,
            Make = Tidy(make, MakeMaxLength),
            Colour = Tidy(colour, ColourMaxLength),
            FrontPhoto = mobility.NeedsPhotos() ? frontPhoto : null,
            SidePhoto = mobility.NeedsPhotos() ? sidePhoto : null,
            SubmittedAtUtc = utcNow,
            Status = VehicleCheckStatus.WaitingForStaff,
            AiFinding = mobility.NeedsPhotos() ? VehicleAiFinding.NotChecked : VehicleAiFinding.NothingToCheck
        };
        return vehicle;
    }

    /// <summary>
    /// Records another courier using the same photo or the same number plate (call before
    /// <see cref="RecordAiReading"/> or <see cref="NotCheckedByAi"/>; either one turns the green tick off).
    /// </summary>
    /// <param name="photoUser">Who else sent the same photo, or null.</param>
    /// <param name="registrationUser">Who else has this plate on their current vehicle, or null.</param>
    public void RecordDuplicates(Guid? photoUser, Guid? registrationUser)
    {
        PhotoAlsoUsedBy = photoUser;
        RegistrationAlsoUsedBy = registrationUser;
        if (HasDuplicates && AiFinding == VehicleAiFinding.LooksRight) AiFinding = VehicleAiFinding.NeedsLook;
    }

    /// <summary>True when the photo or plate is also someone else's.</summary>
    public bool HasDuplicates => PhotoAlsoUsedBy is not null || RegistrationAlsoUsedBy is not null;

    /// <summary>
    /// The AI described the photos; compares them with what the courier chose and typed. Green tick only when
    /// everything fits: the right kind of vehicle, a real photo, the plate matches (vehicles with plates), and nobody
    /// else uses the photo or plate.
    /// </summary>
    /// <param name="reading">What the AI saw.</param>
    /// <param name="aiCallId">The AI call.</param>
    public void RecordAiReading(VehicleAiReading reading, Guid aiCallId)
    {
        ArgumentNullException.ThrowIfNull(reading);

        AiVehicleType = Tidy(reading.VehicleType?.ToLowerInvariant(), LabelMaxLength);
        AiPlateText = Tidy(reading.PlateText, LabelMaxLength);
        AiReason = Tidy(reading.Reason, ReasonMaxLength);
        AiCallId = aiCallId;

        TypeMatches = Mobility.Matches(reading.VehicleType);
        LooksLikeRealPhoto = reading.RealPhoto;
        PlateMatches = Mobility.NeedsRegistration()
            ? reading.PlateVisible && SamePlate(reading.PlateText, RegistrationNumber)
            : null;

        var fits = TypeMatches == true && LooksLikeRealPhoto == true && PlateMatches != false && !HasDuplicates;
        AiFinding = fits ? VehicleAiFinding.LooksRight : VehicleAiFinding.NeedsLook;
    }

    /// <summary>The AI couldn't check (off, over the limit, failed): staff check by eye.</summary>
    /// <param name="why">Shown to staff, e.g. "Not checked: AI is off."</param>
    public void NotCheckedByAi(string why)
    {
        AiReason = Tidy(why, ReasonMaxLength);
        AiFinding = VehicleAiFinding.NotChecked;
    }

    /// <summary>Staff approve the vehicle.</summary>
    /// <param name="staffId">Who.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <param name="note">Optional note.</param>
    /// <returns>Success; or <see cref="CourierErrors.VehicleNoLongerWaiting"/>.</returns>
    public Result Approve(Guid staffId, DateTime utcNow, string? note = null) =>
        Decide(VehicleCheckStatus.Approved, staffId, utcNow, note);

    /// <summary>Staff reject the vehicle; the courier sees the reason and can send new details.</summary>
    /// <param name="staffId">Who.</param>
    /// <param name="utcNow">Now (UTC).</param>
    /// <param name="reason">Why (required).</param>
    /// <returns>Success; or <see cref="CourierErrors.ReasonRequired"/>, <see cref="CourierErrors.VehicleNoLongerWaiting"/>.</returns>
    public Result Reject(Guid staffId, DateTime utcNow, string reason) =>
        string.IsNullOrWhiteSpace(reason)
            ? CourierErrors.ReasonRequired
            : Decide(VehicleCheckStatus.Rejected, staffId, utcNow, reason);

    /// <summary>Newer details replace these (kept for the record).</summary>
    public void Replace() => Status = VehicleCheckStatus.Replaced;

    /// <summary>
    /// A number plate tidied for storing and comparing: capitals and digits only ("lnd-123 ab" → "LND123AB").
    /// </summary>
    /// <param name="text">The plate as typed or read.</param>
    public static string TidyPlate(string? text) =>
        new((text ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());

    /// <summary>
    /// True when two plates are the same, allowing the usual reading mix-ups (O/0, I/1/L… are read alike).
    /// </summary>
    /// <param name="read">The plate as read from the photo.</param>
    /// <param name="typed">The stored (tidied) registration number.</param>
    public static bool SamePlate(string? read, string? typed)
    {
        var a = Loose(TidyPlate(read));
        var b = Loose(TidyPlate(typed));
        return a.Length > 0 && a == b;

        static string Loose(string plate) => new(plate.Select(c => c switch
        {
            'O' or 'Q' or 'D' => '0',
            'I' or 'L' => '1',
            'Z' => '2',
            'S' => '5',
            'B' => '8',
            _ => c
        }).ToArray());
    }

    private Result Decide(VehicleCheckStatus outcome, Guid staffId, DateTime utcNow, string? note)
    {
        if (Status != VehicleCheckStatus.WaitingForStaff) return CourierErrors.VehicleNoLongerWaiting;
        if (staffId == Guid.Empty) throw new ArgumentException("Who decided is required.", nameof(staffId));

        Status = outcome;
        DecidedBy = staffId;
        DecidedAtUtc = utcNow;
        StaffNote = Tidy(note, ReasonMaxLength);
        return Result.Success();
    }

    private static string? Tidy(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var text = value.Trim();
        return text.Length <= max ? text : text[..max];
    }
}
