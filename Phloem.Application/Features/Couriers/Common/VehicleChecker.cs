using System.Text.Json;
using Phloem.Domain.Constants;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Models;
using Phloem.Domain.Shared.Errors;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>
/// Asks the AI (job <c>courier.vehicle</c>) what's in a courier's vehicle photos and records it on the vehicle.
/// </summary>
/// <remarks>
/// <para>The AI is sent only the country and the photos, NOT what the courier chose or typed; the Domain does the
/// comparing (<see cref="CourierVehicle.RecordAiReading"/>), so a green tick means the photos really fit.</para>
/// <para>Never fails the courier's request: when the AI is off, over this month's limit or doesn't answer properly,
/// the details simply go to staff marked "not checked" (same fail-safe as moderation).</para>
/// </remarks>
public sealed class VehicleChecker(IAiJsonClient ai)
{
    /// <summary>Checks the photos and records the result.</summary>
    /// <param name="vehicle">The new details (photos already saved).</param>
    /// <param name="photos">Front, then side.</param>
    /// <param name="courierName">For the AI log's subject.</param>
    /// <param name="ct">Cancels the call.</param>
    public async Task CheckAsync(CourierVehicle vehicle, IReadOnlyList<AiImage> photos, string courierName,
                                 CancellationToken ct)
    {
        if (!vehicle.Mobility.NeedsPhotos() || photos.Count == 0) return;

        var input = JsonSerializer.Serialize(new
        {
            country = vehicle.Country.DisplayName(),
            photos = photos.Select(p => p.Label).ToList()
        });
        var answer = await ai.AskAsync(
            new AiJsonRequest(AiPrompts.CourierVehicleCheck, input, $"Courier vehicle: {courierName}", photos), ct);

        if (answer.IsFailure)
        {
            vehicle.NotCheckedByAi(answer.Error == AiErrors.Disabled ? "Not checked: AI is off."
                                 : answer.Error == AiErrors.SpendCapReached ? "Not checked: this month's AI limit was reached."
                                 : "Not checked: the AI didn't give a usable answer.");
            return;
        }

        var json = answer.Value.Json;
        var reading = new VehicleAiReading(
            answer.Value.Text("vehicleType") ?? "none",
            answer.Value.Text("plateText"),
            Bool(json, "plateVisible", whenMissing: false),
            Bool(json, "realPhoto", whenMissing: false),   // unsure = not a green tick
            answer.Value.Text("reason"));
        vehicle.RecordAiReading(reading, answer.Value.CallId);
    }

    private static bool Bool(JsonElement json, string name, bool whenMissing)
    {
        if (!json.TryGetProperty(name, out var value)) return whenMissing;
        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String => bool.TryParse(value.GetString(), out var b) ? b : whenMissing,
            _ => whenMissing
        };
    }
}
