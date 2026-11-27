using Phloem.Domain.Models;

namespace Phloem.Domain.Interfaces;

/// <summary>
/// Every approved dish name with its other spellings, for "sounds-like" search (<see cref="Search.SoundsLike"/>).
/// </summary>
/// <remarks>Implemented in Infrastructure with a cache that is emptied whenever the dish-name list changes (cache
/// tag <c>dish-catalog</c>), so search doesn't read the table on every keystroke.</remarks>
public interface IDishNameIndex
{
    /// <summary>The approved names (a few hundred at most).</summary>
    /// <param name="cancellationToken">Cancels the read.</param>
    Task<IReadOnlyList<DishNameEntry>> GetAsync(CancellationToken cancellationToken = default);
}
