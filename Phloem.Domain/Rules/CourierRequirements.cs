using Phloem.Domain.Enums;

namespace Phloem.Domain.Rules;

/// <summary>
/// What a courier must give, by country and vehicle (owners' decision, 28 Nov 2026). The ONE place these rules live.
/// </summary>
/// <remarks>
/// <list type="bullet">
///   <item><description><b>Everyone:</b> a passport-style photo.</description></item>
///   <item><description><b>Nigeria:</b> NIN, always.</description></item>
///   <item><description><b>Motorbike, keke, car, van:</b> a driving licence (UK: UK driving licence).</description></item>
///   <item><description><b>On foot, bicycle, e-bike (no licence):</b> national ID instead: NIN (Nigeria), Ghana Card
///   (Ghana), passport or photo ID card (UK).</description></item>
/// </list>
/// </remarks>
public static class CourierRequirements
{
    /// <summary>Youngest age to register.</summary>
    public const int MinimumAge = 18;

    /// <summary>The documents needed, in the order the app asks for them.</summary>
    /// <param name="country">Where they deliver.</param>
    /// <param name="mobility">How they get around.</param>
    public static IReadOnlyList<CourierDocumentType> RequiredDocuments(Country country, MobilityType mobility)
    {
        var list = new List<CourierDocumentType> { CourierDocumentType.PassportPhoto };
        if (country == Country.Nigeria || !mobility.NeedsRegistration()) list.Add(CourierDocumentType.NationalId);
        if (mobility.NeedsRegistration()) list.Add(CourierDocumentType.DrivingLicence);
        return list;
    }

    /// <summary>True when the document comes with a number to type (ID and licence numbers).</summary>
    public static bool NeedsNumber(CourierDocumentType type) => type != CourierDocumentType.PassportPhoto;

    /// <summary>What people read, e.g. NationalId in Ghana → "Ghana Card".</summary>
    public static string DocumentName(CourierDocumentType type, Country country) => (type, country) switch
    {
        (CourierDocumentType.PassportPhoto, _) => "Passport photograph",
        (CourierDocumentType.NationalId, Country.Nigeria) => "NIN (slip or National ID card)",
        (CourierDocumentType.NationalId, Country.Ghana) => "Ghana Card",
        (CourierDocumentType.NationalId, _) => "Passport or photo ID card",
        (CourierDocumentType.DrivingLicence, Country.UnitedKingdom) => "UK driving licence",
        (CourierDocumentType.DrivingLicence, _) => "Driver's licence",
        _ => type.ToString()
    };

    /// <summary>
    /// Tidies and checks a document number: capitals and digits only, then the country's format.
    /// </summary>
    /// <param name="type">The document.</param>
    /// <param name="country">The country.</param>
    /// <param name="number">As typed.</param>
    /// <returns>The tidied number, or null when it isn't valid.</returns>
    public static string? TidyNumber(CourierDocumentType type, Country country, string? number)
    {
        var tidy = new string((number ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
        return (type, country) switch
        {
            // NIN: exactly 11 digits
            (CourierDocumentType.NationalId, Country.Nigeria) =>
                tidy.Length == 11 && tidy.All(char.IsAsciiDigit) ? tidy : null,

            // Ghana Card: GHA-123456789-0 (stored as GHA1234567890, shown with dashes)
            (CourierDocumentType.NationalId, Country.Ghana) =>
                tidy.Length == 13 && tidy.StartsWith("GHA", StringComparison.Ordinal) && tidy[3..].All(char.IsAsciiDigit)
                    ? tidy : null,

            // Other IDs and licences: 5–20 letters / digits (UK licence 16, passports 9, Nigerian licences ~12)
            _ => tidy.Length is >= 5 and <= 20 ? tidy : null
        };
    }

    /// <summary>A number as people read it, e.g. "GHA-123456789-0".</summary>
    public static string ShowNumber(CourierDocumentType type, Country country, string number) =>
        type == CourierDocumentType.NationalId && country == Country.Ghana && number.Length == 13
            ? $"{number[..3]}-{number[3..12]}-{number[12..]}"
            : number;

    /// <summary>What the courier is told when the number isn't valid.</summary>
    public static string NumberHelp(CourierDocumentType type, Country country) => (type, country) switch
    {
        (CourierDocumentType.NationalId, Country.Nigeria) => "Your NIN has 11 digits.",
        (CourierDocumentType.NationalId, Country.Ghana) => "Your Ghana Card number looks like GHA-123456789-0.",
        (CourierDocumentType.DrivingLicence, _) => "Please type the licence number as printed on the licence.",
        _ => "Please type the document number as printed on it."
    };
}
