namespace Phloem.Application.Features.Locations.Common;

/// <summary>
/// Typo-tolerant matching for town and LGA names ("port harcort" finds "Port Harcourt"). Works on names already
/// normalised with <see cref="Domain.Entities.Town.Normalise"/>.
/// </summary>
public static class TownMatching
{
    /// <summary>How many typing mistakes are forgiven for a search of this length (0 below 4 letters).</summary>
    public static int AllowedMistakes(int length) => length switch
    {
        < 4 => 0,
        < 7 => 1,
        _ => 2
    };

    /// <summary>
    /// 0 = exact, 1 = starts with, 2 = a word starts with, 3 = contains, 10 + n = n typing mistakes away;
    /// null = no match.
    /// </summary>
    /// <param name="candidate">A normalised name from the list.</param>
    /// <param name="search">What the customer typed, normalised.</param>
    public static int? Score(string candidate, string search)
    {
        if (search.Length == 0) return null;
        if (candidate == search) return 0;
        if (candidate.StartsWith(search, StringComparison.Ordinal)) return 1;
        if (candidate.Contains(' ' + search, StringComparison.Ordinal)) return 2;
        if (candidate.Contains(search, StringComparison.Ordinal)) return 3;

        var allowed = AllowedMistakes(search.Length);
        if (allowed == 0) return null;

        // Compare with the whole name, and with its start (the customer may still be typing)
        var whole = Distance(candidate, search, allowed);
        var start = candidate.Length > search.Length ? Distance(candidate[..search.Length], search, allowed) : int.MaxValue;
        var best = Math.Min(whole, start);
        return best <= allowed ? 10 + best : null;
    }

    /// <summary>
    /// Edit distance where swapping two neighbouring letters ("lagso" → "lagos") counts as one mistake, stopping early
    /// once it is above <paramref name="max"/> (returns <see cref="int.MaxValue"/> then).
    /// </summary>
    public static int Distance(string a, string b, int max)
    {
        if (Math.Abs(a.Length - b.Length) > max) return int.MaxValue;

        var d = new int[a.Length + 1, b.Length + 1];
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;

        for (var i = 1; i <= a.Length; i++)
        {
            d[i, 0] = i;
            var rowBest = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                var value = Math.Min(Math.Min(d[i, j - 1] + 1, d[i - 1, j] + 1), d[i - 1, j - 1] + cost);
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                    value = Math.Min(value, d[i - 2, j - 2] + 1);
                d[i, j] = value;
                rowBest = Math.Min(rowBest, value);
            }
            if (rowBest > max) return int.MaxValue;
        }

        return d[a.Length, b.Length];
    }
}
