using System.Globalization;
using System.Text;
using Phloem.Domain.Models;

namespace Phloem.Domain.Search;

/// <summary>
/// "Sounds-like" matching of what someone typed or SAID against the dish names (27 Nov 2026). Phones' speech
/// recognition is trained on everyday English, so "kelewele" may arrive as "kelly wally" and "waakye" as "whatchy";
/// plain "contains" search finds nothing. This finds the dish anyway. It also forgives typing mistakes ("jolof").
/// </summary>
/// <remarks>
/// <para>Each name and each of its other spellings (<see cref="DishNameEntry.Aliases"/>) is compared with the text in
/// three ways, best first:</para>
/// <list type="number">
///   <item><description><b>Contains</b> (after removing accents, punctuation and case): "jollof" ↔ "Jollof Rice".</description></item>
///   <item><description><b>Spelling</b>: a few letters different (1 for 5–7 letters, 2 for longer): "jolof rice".</description></item>
///   <item><description><b>Sound</b>: both turned into a sound key (<see cref="Key"/>) that keeps how the
///   consonants sound and drops the vowels: "kelly wally" and "Kelewele" are both <c>klwl</c>; "whatchy" and
///   "Waakye" are both <c>wch</c>. Keys of 4+ letters may also differ by one.</description></item>
/// </list>
/// <para>Only the best kind of match found is returned (plus the next kind), so "jollof" doesn't also bring back
/// dishes that merely sound a bit alike. Pure C#, no packages; a few hundred names take well under a millisecond.</para>
/// </remarks>
public static class SoundsLike
{
    /// <summary>Most names returned.</summary>
    public const int DefaultMax = 5;

    private const int Contains = 0;
    private const int Spelling = 1;
    private const int SoundSame = 2;
    private const int SoundClose = 3;
    private const int NoMatch = int.MaxValue;

    /// <summary>
    /// The dish names the text matches, best first.
    /// </summary>
    /// <param name="text">What was typed or heard ("kelly wally").</param>
    /// <param name="names">The approved names (<see cref="Interfaces.IDishNameIndex"/>).</param>
    /// <param name="max">Most names returned.</param>
    /// <returns>The matching names' Ids; empty when nothing matches or the text is under 3 letters.</returns>
    public static IReadOnlyList<Guid> FindNames(string? text, IEnumerable<DishNameEntry> names, int max = DefaultMax)
    {
        var heard = Normalize(text);
        if (heard.Replace(" ", string.Empty, StringComparison.Ordinal).Length < 3) return [];

        var heardWords = Words(heard);
        var heardKey = Key(heard);
        var heardWordKeys = heardWords.Select(Key).ToArray();

        var scored = names
            .Select(entry => (entry, score: Score(entry, heard, heardWords, heardKey, heardWordKeys)))
            .Where(x => x.score != NoMatch)
            .ToList();
        if (scored.Count == 0) return [];

        var best = scored.Min(x => x.score);
        return scored.Where(x => x.score <= best + 1)
                     .OrderBy(x => x.score)
                     .ThenBy(x => x.entry.Name.Length)
                     .ThenBy(x => x.entry.Name, StringComparer.OrdinalIgnoreCase)
                     .Take(max)
                     .Select(x => x.entry.Id)
                     .ToList();
    }

    /// <summary>Lower case, accents removed ("Ẹ̀fọ́" → "efo"), anything but letters and digits turned into single spaces.</summary>
    /// <param name="text">Any text.</param>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var decomposed = text.Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(decomposed.Length);
        var lastWasSpace = true;
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(c))
            {
                result.Append(char.ToLowerInvariant(c));
                lastWasSpace = false;
            }
            else if (!lastWasSpace)
            {
                result.Append(' ');
                lastWasSpace = true;
            }
        }
        return result.ToString().Trim();
    }

    /// <summary>
    /// The sound key: spaces removed, sound-alike spellings made the same ("ph" → f, "c" → k or s, "ky" / "tch" → ch,
    /// "z" → s, "v" → f, "x" → ks, "gh" → g…), a silent "h" dropped, then vowels dropped (a vowel at the start
    /// becomes "a") and doubled letters ("ll", "pp") made single.
    /// </summary>
    /// <param name="normalized">Text from <see cref="Normalize"/>.</param>
    public static string Key(string normalized)
    {
        var s = normalized.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (s.Length == 0) return string.Empty;

        // Same sound, different spelling (order matters: longer patterns first)
        s = s.Replace("tch", "ch", StringComparison.Ordinal)
             .Replace("ph", "f", StringComparison.Ordinal)
             .Replace("gh", "g", StringComparison.Ordinal)
             .Replace("ck", "k", StringComparison.Ordinal)
             .Replace("qu", "kw", StringComparison.Ordinal)
             .Replace("dj", "j", StringComparison.Ordinal)
             .Replace("dg", "j", StringComparison.Ordinal)
             .Replace("ky", "ch", StringComparison.Ordinal)   // "waakye" sounds "waa-chay"
             .Replace("q", "k", StringComparison.Ordinal)
             .Replace("x", "ks", StringComparison.Ordinal)
             .Replace("z", "s", StringComparison.Ordinal)
             .Replace("v", "f", StringComparison.Ordinal);

        var key = new StringBuilder(s.Length);
        var previous = '\0';   // the sound just before (vowels included), so only real doubles merge: "ll", not "f-u-f"
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            var next = i + 1 < s.Length ? s[i + 1] : '\0';

            if (c == 'c') c = next is 'e' or 'i' or 'y' ? 's' : (next == 'h' ? 'C' : 'k');   // 'C' = the "ch" sound
            else if (c == 's' && next == 'h') c = 'S';                                          // 'S' = the "sh" sound
            else if (c == 'h') continue;                                                         // silent / already used

            var same = c == previous;
            previous = c;

            if (IsVowel(c))
            {
                if (i == 0) key.Append('a');   // a word starting with a vowel keeps one
                continue;
            }

            if (same) continue;   // "ll" → "l", but "fufu" stays "ff"
            key.Append(c);
        }

        return key.ToString().Replace("C", "ch", StringComparison.Ordinal).Replace("S", "sh", StringComparison.Ordinal);
    }

    // ───────────────────────────── Helpers ─────────────────────────────

    /// <summary>The best (lowest) kind of match between the text and a name or any of its other spellings.</summary>
    private static int Score(DishNameEntry entry, string heard, string[] heardWords, string heardKey,
                             string[] heardWordKeys)
    {
        var best = NoMatch;
        foreach (var candidate in entry.Aliases.Prepend(entry.Name))
        {
            var name = Normalize(candidate);
            if (name.Length == 0) continue;

            // 1. Contains (either way, so "jollof rice please" finds "Jollof Rice" and "jol" finds it too)
            if (name.Contains(heard, StringComparison.Ordinal) ||
                (name.Length >= 3 && heard.Contains(name, StringComparison.Ordinal)))
                return Contains;

            var nameWords = Words(name);

            // 2. Spelling: the whole text against the whole name, and word against word
            if (CloseSpelling(heard, name) ||
                heardWords.Any(h => nameWords.Any(n => CloseSpelling(h, n))))
            {
                best = Math.Min(best, Spelling);
                continue;
            }

            // 3. Sound: whole against whole (spaces don't matter: "kelly wally" = "kelewele"), and word against word
            var nameKey = Key(name);
            var nameWordKeys = nameWords.Select(Key).ToArray();
            var keys = nameWordKeys.Prepend(nameKey).ToArray();
            var heardKeys = heardWordKeys.Prepend(heardKey).ToArray();

            if (heardKeys.Any(h => h.Length >= 2 && keys.Contains(h, StringComparer.Ordinal)))
                best = Math.Min(best, SoundSame);
            else if (heardKeys.Any(h => h.Length >= 4 && keys.Any(k => k.Length >= 4 && Distance(h, k) <= 1)))
                best = Math.Min(best, SoundClose);
        }
        return best;
    }

    /// <summary>A few letters apart, allowing more for longer words; short words must match exactly.</summary>
    private static bool CloseSpelling(string a, string b)
    {
        var length = Math.Min(a.Length, b.Length);
        var allowed = length switch
        {
            < 5 => 0,
            < 8 => 1,
            _ => 2
        };
        return allowed > 0 && Math.Abs(a.Length - b.Length) <= allowed && Distance(a, b) <= allowed;
    }

    /// <summary>Optimal string alignment distance: letters added, removed, changed or swapped with a neighbour.</summary>
    private static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;

        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                    d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
            }
        }
        return d[a.Length, b.Length];
    }

    private static string[] Words(string normalized) =>
        normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    private static bool IsVowel(char c) => c is 'a' or 'e' or 'i' or 'o' or 'u' or 'y';
}
