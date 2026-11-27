namespace Phloem.Domain.Models;

/// <summary>
/// One approved dish name with its other spellings, as search compares them (<see cref="Search.SoundsLike"/>).
/// Built from <see cref="Entities.DishCatalog"/> and cached (<see cref="Interfaces.IDishNameIndex"/>).
/// </summary>
/// <param name="Id">The DishCatalog Id (dishes point at it).</param>
/// <param name="Name">"Waakye".</param>
/// <param name="Aliases">Other spellings / mishearings ("waache", "whatchy").</param>
public sealed record DishNameEntry(Guid Id, string Name, IReadOnlyList<string> Aliases);
