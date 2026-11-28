namespace Phloem.Domain.Models;

/// <summary>What the AI saw in a courier's vehicle photos (job <c>courier.vehicle</c>).</summary>
/// <remarks>The AI is NOT told what the courier chose or typed: it describes the photos, and the Domain compares
/// (<see cref="Entities.CourierVehicle.RecordAiReading"/>). So the AI can't simply agree with the courier.</remarks>
/// <param name="VehicleType">One of <see cref="Enums.MobilityTypeExtensions.AiVehicleWords"/>.</param>
/// <param name="PlateText">The number plate as read (empty when none can be read).</param>
/// <param name="PlateVisible">True when a number plate can be seen.</param>
/// <param name="RealPhoto">False for a photo of a screen, a printout, a drawing or a stock / downloaded image.</param>
/// <param name="Reason">One short sentence for staff.</param>
public sealed record VehicleAiReading(string VehicleType, string? PlateText, bool PlateVisible, bool RealPhoto,
                                      string? Reason);
