using System.Text.RegularExpressions;

namespace ArtGrader.Core.Domain;

/// <summary>
/// The optional list of pupils of an assignment, one name per line. It stays on this computer and only serves as
/// suggestions when the teacher names the works.
/// </summary>
public static partial class ClassList
{
    public const int MaxNames = 80;
    private const int MaxNameLength = 80;

    // Headings that class lists from school software or Excel often start with.
    private static readonly HashSet<string> Headings =
    [
        with(StringComparer.OrdinalIgnoreCase),
        "Name",
        "Namen",
        "Vorname",
        "Nachname",
        "Vorname Nachname",
        "Nachname Vorname",
        "Klasse",
        "Klassenliste",
        "Schüler",
        "Schülerin",
        "Schülerinnen",
        "Schülerinnen und Schüler",
        "Liste",
        "Nom",
        "Prénom",
        "Nom Prénom",
        "Prénom Nom",
        "Classe",
        "Nome",
        "Cognome",
        "Nome Cognome",
        "Cognome Nome",
        "Num",
    ];

    /// <summary>The names in a pasted or typed list, cleaned up: no numbering, headings or doubles.</summary>
    public static IReadOnlyList<string> Parse(string? text)
    {
        var names = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in (text ?? "").Split('\n'))
        {
            var name = Clean(line);
            if (name.Length == 0 || !seen.Add(name))
            {
                continue;
            }
            names.Add(name);
            if (names.Count == MaxNames)
            {
                break;
            }
        }
        return names;
    }

    /// <summary>The list with the new names added at the end, each name once.</summary>
    public static string Merge(string? text, IEnumerable<string> added) =>
        string.Join("\n", Parse((text ?? "") + "\n" + string.Join("\n", added)));

    /// <summary>The names to suggest for one work: those no other work has yet, the best match for the typed text first.</summary>
    public static IReadOnlyList<string> Suggestions(
        IReadOnlyList<string> names,
        IEnumerable<string> taken,
        string? typed
    )
    {
        var used = taken.Select(t => t.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var open = names.Where(n => !used.Contains(n));
        var search = typed?.Trim() ?? "";
        if (search.Length == 0)
        {
            return [.. open];
        }
        return
        [
            .. open.Select((name, index) => (name, index, rank: Rank(name, search)))
                .Where(m => m.rank >= 0)
                .OrderBy(m => m.rank)
                .ThenBy(m => m.index)
                .Select(m => m.name),
        ];
    }

    private static int Rank(string name, string search) =>
        name.StartsWith(search, StringComparison.OrdinalIgnoreCase) ? 0
        : name.Split(' ').Any(word => word.StartsWith(search, StringComparison.OrdinalIgnoreCase))
            ? 1
        // Inside a word only from three letters on; «Le» would also find «Keller».
        : search.Length >= 3 && name.Contains(search, StringComparison.OrdinalIgnoreCase) ? 2
        : -1;

    private static string Clean(string line)
    {
        // Columns from Excel or a table (tab or semicolon), without columns that only hold a number.
        var columns = line.Split(
                ['\t', ';'],
                StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries
            )
            .Where(c => !c.All(char.IsDigit));
        var name = Bullet().Replace(string.Join(' ', columns), "");
        name = Spaces().Replace(name, " ").Trim();
        // Names have letters and no digits; a line like «Klassenliste 2b» is a heading.
        if (
            !name.Any(char.IsLetter)
            || name.Any(char.IsDigit)
            || name.Length > MaxNameLength
            || Headings.Contains(name)
        )
        {
            return "";
        }
        return name;
    }

    [GeneratedRegex(@"^\s*(\d+\s*[.)]|[-–•*·])\s*")]
    private static partial Regex Bullet();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
