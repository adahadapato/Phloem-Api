using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>The words couriers and staff see about vehicle details (one place, so the app and website agree).</summary>
public static class VehicleWording
{
    /// <summary>One sentence for the courier about where things stand.</summary>
    public static string MessageForCourier(CourierVehicle v) => v.Status switch
    {
        VehicleCheckStatus.Approved => "Your vehicle details have been approved.",
        VehicleCheckStatus.Rejected => "Phloem couldn't approve these vehicle details. Please see the reason and send them again.",
        _ => "Thank you. Phloem staff will check your vehicle details."
    };

    /// <summary>
    /// What the courier can fix now, while the details wait for staff. Says nothing about duplicate checks (those are
    /// for staff only).
    /// </summary>
    public static IReadOnlyList<string> HintsForCourier(CourierVehicle v)
    {
        if (v.Status != VehicleCheckStatus.WaitingForStaff) return [];

        var hints = new List<string>();
        if (v.TypeMatches == false)
            hints.Add($"The photos don't look like a {v.Mobility.DisplayName().ToLowerInvariant()}. If you chose the wrong " +
                      "type, change it; otherwise take the photos again in good light, with the whole vehicle in view.");
        if (v.PlateMatches == false)
            hints.Add($"We couldn't match the number plate in the front photo with {v.RegistrationNumber}. Check the " +
                      "number you typed, and take the front photo again with the plate clean and clearly visible.");
        if (v.LooksLikeRealPhoto == false)
            hints.Add("Please photograph the vehicle itself with your phone's camera (not a screen, a printout or a " +
                      "picture from the internet).");
        return hints;
    }

    /// <summary>The automatic check's finding in words, for the staff list.</summary>
    public static string FindingText(VehicleAiFinding finding) => finding switch
    {
        VehicleAiFinding.LooksRight => "Looks right",
        VehicleAiFinding.NeedsLook => "Needs a close look",
        VehicleAiFinding.NotChecked => "Not checked by the AI",
        _ => "Nothing to check (on foot)"
    };

    /// <summary>Everything that didn't fit, in words, for staff.</summary>
    public static IReadOnlyList<string> ProblemsForStaff(CourierVehicle v, string? photoUserName, string? plateUserName)
    {
        var problems = new List<string>();
        if (v.TypeMatches == false)
            problems.Add($"Chose {v.Mobility.DisplayName()}, but the AI sees: {v.AiVehicleType ?? "nothing"}.");
        if (v.PlateMatches == false)
            problems.Add(string.IsNullOrWhiteSpace(v.AiPlateText)
                ? $"The AI couldn't read a number plate (typed: {v.RegistrationNumber})."
                : $"Plate read as {v.AiPlateText}, but typed as {v.RegistrationNumber}.");
        if (v.LooksLikeRealPhoto == false)
            problems.Add("May be a photo of a screen, a printout or a downloaded picture.");
        if (v.PhotoAlsoUsedBy is not null)
            problems.Add($"The very same photo was sent by another courier: {photoUserName ?? "Unknown user"}.");
        if (v.RegistrationAlsoUsedBy is not null)
            problems.Add($"Another courier has this number plate: {plateUserName ?? "Unknown user"}.");
        if (v.AiFinding == VehicleAiFinding.NotChecked)
            problems.Add(v.AiReason ?? "Not checked by the AI: please check the photos by eye.");
        return problems;
    }
}
