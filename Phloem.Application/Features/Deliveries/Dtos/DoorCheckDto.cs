namespace Phloem.Application.Features.Deliveries.Dtos;

/// <summary>
/// Door safety, for the customer (or parcel sender) while their delivery is on its way: who is coming, the word
/// to ask for at the door, and the PIN to give only once they've checked.
/// </summary>
/// <param name="DoorWord">The courier's app shows the same word, e.g. "MANGO 47". Ask for it before opening.</param>
/// <param name="HandoverPin">The 4-digit PIN to give the courier when you take it from them (never before).</param>
/// <param name="Courier">Who is coming (photo, first name, vehicle), or null when not known.</param>
/// <param name="EmergencyNumber">The country's emergency number (999 UK, 112 Nigeria and Ghana).</param>
public sealed record DoorCheckDto(string DoorWord, string HandoverPin, CourierCardDto? Courier, string EmergencyNumber);

/// <summary>The courier as the customer sees them before opening the door.</summary>
/// <param name="FirstName">Their first name.</param>
/// <param name="PhotoUrl">Their passport photograph (a 10-minute link), or null.</param>
/// <param name="MobilityName">E.g. "Motorbike".</param>
/// <param name="Colour">Vehicle colour.</param>
/// <param name="Make">Vehicle make / model.</param>
/// <param name="RegistrationNumber">Number plate.</param>
public sealed record CourierCardDto(string FirstName, string? PhotoUrl, string? MobilityName, string? Colour,
                                    string? Make, string? RegistrationNumber);
