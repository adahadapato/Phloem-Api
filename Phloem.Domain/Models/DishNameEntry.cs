namespace Phloem.Domain.Models;

/// <summary>
/// One approved dish name with its other spellings, as search compares them (<see cref="Search.SoundsLike"/>), and
/// how it's said (the 🔊 on dish cards). Built from <see cref="Entities.DishCatalog"/> and cached
/// (<see cref="Interfaces.IDishNameIndex"/>), so lists of dishes don't load the dish-name table each time.
/// </summary>
/// <param name="Id">The DishCatalog Id (dishes point at it).</param>
/// <param name="Name">"Waakye".</param>
/// <param name="Aliases">Other spellings / mishearings ("waache", "whatchy").</param>
/// <param name="PronunciationGuide">"WAH-chay" (for the dish cards); null when not set.</param>
/// <param name="PronunciationAudioPath">Where the recording is stored (public); null when there isn't one.</param>
public sealed record DishNameEntry(
    Guid Id, string Name, IReadOnlyList<string> Aliases,
    string? PronunciationGuide = null, string? PronunciationAudioPath = null);
