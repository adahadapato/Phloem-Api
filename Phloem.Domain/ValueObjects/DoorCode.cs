using System.Security.Cryptography;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Domain.ValueObjects;

/// <summary>
/// Door safety for one delivery (owners' decision, 28 Nov 2026): a <b>door word</b> that the customer's app AND the
/// courier's app show, so the customer can check who is at the door before opening; and a 4-digit <b>handover PIN</b>
/// only the customer sees, which the courier types to confirm a hand-over in person.
/// </summary>
/// <remarks>
/// <para>Made when the order / parcel goes out for delivery and kept if the courier changes. Stored as columns on the
/// order or shipment (<c>DoorCode_Word</c>, <c>DoorCode_Pin</c>, <c>DoorCode_WrongPins</c>); null on deliveries sent
/// out before this existed (then no PIN is asked).</para>
/// <para>After <see cref="MaxWrongPins"/> wrong PINs the PIN stops working (no guessing); the courier can still leave it
/// at the door with a photo, which shows as "PIN not confirmed".</para>
/// </remarks>
public sealed class DoorCode : ValueObject
{
    /// <summary>Wrong PINs allowed before the PIN stops working.</summary>
    public const int MaxWrongPins = 5;

    /// <summary>Longest stored word, e.g. "MANGO 47".</summary>
    public const int WordMaxLength = 20;

    /// <summary>PIN length.</summary>
    public const int PinLength = 4;

    /// <summary>Simple words people say easily in English, Pidgin and Twi/Yoruba accents (no rude or confusable words).</summary>
    private static readonly string[] Words =
    [
        "MANGO", "PAPAYA", "COCOA", "PALM", "RIVER", "SUNNY", "TIGER", "EAGLE", "ZEBRA", "LION", "COCONUT", "PEPPER",
        "GINGER", "BANANA", "ORANGE", "LEMON", "MOON", "STAR", "CLOUD", "DRUM", "GUITAR", "PIANO", "ROSE", "TULIP",
        "HONEY", "OCEAN", "FOREST", "DIAMOND", "GOLD", "SILVER", "PARROT", "DOLPHIN"
    ];

    /// <summary>Required by EF Core; never call from code.</summary>
    private DoorCode()
    {
        Word = string.Empty;
        Pin = string.Empty;
    }

    private DoorCode(string word, string pin, int wrongPins)
    {
        Word = word;
        Pin = pin;
        WrongPins = wrongPins;
    }

    /// <summary>The door word, e.g. "MANGO 47": both apps show it.</summary>
    public string Word { get; }

    /// <summary>The 4-digit handover PIN: only the customer (or parcel sender) sees it.</summary>
    public string Pin { get; }

    /// <summary>Wrong PINs typed so far.</summary>
    public int WrongPins { get; }

    /// <summary>True after <see cref="MaxWrongPins"/> wrong PINs.</summary>
    public bool IsLocked => WrongPins >= MaxWrongPins;

    /// <summary>A fresh word and PIN (cryptographically random).</summary>
    public static DoorCode New() =>
        new($"{Words[RandomNumberGenerator.GetInt32(Words.Length)]} {RandomNumberGenerator.GetInt32(10, 100)}",
            RandomNumberGenerator.GetInt32(0, 10_000).ToString("D4"), 0);

    /// <summary>
    /// Checks the PIN the courier typed at hand-over.
    /// </summary>
    /// <param name="code">The delivery's code; null for deliveries sent out before door safety (no PIN asked).</param>
    /// <param name="pin">What the courier typed (spaces ignored); null / blank = not given.</param>
    /// <param name="handover">How it's handed over: in person needs the PIN; other ways may skip it.</param>
    /// <returns>
    /// Result: true = PIN confirmed, false = no PIN (allowed); or <see cref="DeliveryErrors.PinRequired"/>,
    /// <see cref="DeliveryErrors.WrongPin"/>, <see cref="DeliveryErrors.PinLocked"/>.
    /// Updated: the code with the wrong-PIN count raised (save it even though the delivery failed), or null when
    /// nothing changed.
    /// </returns>
    public static (Result<bool> Result, DoorCode? Updated) CheckPin(DoorCode? code, string? pin, HandoverMethod handover)
    {
        if (code is null) return (false, null);

        var typed = new string((pin ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (typed.Length == 0)
            return handover == HandoverMethod.InPerson ? (DeliveryErrors.PinRequired, null) : (false, null);

        if (code.IsLocked) return (DeliveryErrors.PinLocked, null);
        if (typed == code.Pin) return (true, null);

        var updated = new DoorCode(code.Word, code.Pin, code.WrongPins + 1);
        return (updated.IsLocked ? DeliveryErrors.PinLocked : DeliveryErrors.WrongPin(MaxWrongPins - updated.WrongPins),
                updated);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetAtomicValues()
    {
        yield return Word;
        yield return Pin;
        yield return WrongPins;
    }
}
