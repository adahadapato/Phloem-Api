using Phloem.Domain.Enums;

namespace Phloem.Application.Features.Locations.Common;

/// <summary>What each country calls its location levels on forms ("State" / "LGA" in Nigeria).</summary>
public static class LocationLabels
{
    /// <summary>First level: "State" (Nigeria), "Region" (Ghana), "County" (UK).</summary>
    public static string Region(Country country) => country switch
    {
        Country.Nigeria => "State",
        Country.Ghana => "Region",
        _ => "County"
    };

    /// <summary>Second level: "LGA" (Nigeria), "District" (Ghana and others).</summary>
    public static string District(Country country) => country == Country.Nigeria ? "LGA" : "District";
}
