using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;

namespace Phloem.Persistence.Seeding;

/// <summary>
/// Seeds each country's location list from <c>locations/&lt;country&gt;.json</c> next to <c>starter-data.json</c>
/// (e.g. <c>locations/nigeria.json</c>): states / regions, LGAs / districts, starter delivery zones and a starter list
/// of well-known towns.
/// </summary>
/// <remarks>
/// <para><b>Runs per country, only if that country has no regions yet</b> (deleted rows included), so changes admins
/// make (zones, towns) are never undone by a restart. Adding Ghana later is just a <c>locations/ghana.json</c>.</para>
/// <para>A bad entry (an LGA a town points to that doesn't exist, a zone naming an unknown state) stops start-up with
/// a message naming it.</para>
/// </remarks>
internal static class LocationSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Seeds every <c>locations/*.json</c> file whose country has no regions yet.</summary>
    /// <param name="context">The database.</param>
    /// <param name="dataFolder">The folder holding <c>starter-data.json</c>.</param>
    /// <param name="logger">Start-up log.</param>
    /// <param name="cancellationToken">Stops seeding.</param>
    public static async Task SeedAsync(PhloemDbContext context, string dataFolder, ILogger logger,
                                       CancellationToken cancellationToken = default)
    {
        var folder = Path.Combine(dataFolder, "locations");
        if (!Directory.Exists(folder)) return;

        foreach (var file in Directory.GetFiles(folder, "*.json").OrderBy(f => f))
        {
            await using var stream = File.OpenRead(file);
            var data = await JsonSerializer.DeserializeAsync<LocationFile>(stream, JsonOptions, cancellationToken)
                       ?? throw new InvalidOperationException($"{Path.GetFileName(file)} is empty.");

            if (await context.Regions.IgnoreQueryFilters().AnyAsync(r => r.Country == data.Country, cancellationToken))
                continue;

            Seed(context, data, Path.GetFileName(file));
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Seeded {Country} locations: {Regions} regions, {Districts} districts, {Zones} zones, {Towns} towns",
                data.Country, data.States.Count, data.States.Sum(s => s.Lgas.Count), data.Zones.Count,
                data.Towns.Sum(t => t.Names.Count));
        }
    }

    private static void Seed(PhloemDbContext context, LocationFile data, string file)
    {
        var regions = new Dictionary<string, Region>(StringComparer.OrdinalIgnoreCase);
        var districts = new Dictionary<(string Region, string District), District>();

        foreach (var s in data.States)
        {
            var region = Run(file, $"state {s.Name}", () => Region.Create(data.Country, s.Name, s.Code));
            regions.Add(region.Code, region);
            context.Regions.Add(region);

            foreach (var name in s.Lgas)
            {
                var district = Run(file, $"LGA {s.Name}/{name}", () => District.Create(region.Id, name));
                districts.Add((region.Code, Town.Normalise(name)), district);
                context.Districts.Add(district);
            }
        }

        var order = 1;
        foreach (var z in data.Zones)
        {
            var zone = Run(file, $"zone {z.Name}", () => DeliveryZone.Create(data.Country, z.Name, order++));
            context.DeliveryZones.Add(zone);

            foreach (var code in z.States)
            {
                if (!regions.TryGetValue(code, out var region))
                    throw new InvalidOperationException($"{file}: zone '{z.Name}' names unknown state code '{code}'.");
                var moved = region.MoveToZone(zone);
                if (moved.IsFailure) throw new InvalidOperationException($"{file}: zone '{z.Name}': {moved.Error.Message}");
            }
        }

        foreach (var t in data.Towns)
        {
            if (!regions.TryGetValue(t.State, out var region))
                throw new InvalidOperationException($"{file}: towns name unknown state code '{t.State}'.");
            if (!districts.TryGetValue((region.Code, Town.Normalise(t.Lga)), out var district))
                throw new InvalidOperationException($"{file}: towns name unknown LGA '{t.Lga}' in {region.Name}.");

            foreach (var name in t.Names.DistinctBy(Town.Normalise))
                context.Towns.Add(Run(file, $"town {name}",
                    () => Town.Create(data.Country, region.Id, district.Id, name, TownSource.Seeded)));
        }
    }

    /// <summary>Runs a Domain factory, naming the entry if the file has a bad value.</summary>
    private static T Run<T>(string file, string what, Func<T> create)
    {
        try { return create(); }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"{file}: {what} is invalid: {ex.Message}", ex);
        }
    }

    // ---------- File shape ----------

    private sealed record LocationFile(Country Country, List<ZoneEntry> Zones, List<StateEntry> States, List<TownEntry> Towns);

    private sealed record ZoneEntry(string Name, List<string> States);

    private sealed record StateEntry(string Code, string Name, List<string> Lgas);

    private sealed record TownEntry(string State, string Lga, List<string> Names);
}
