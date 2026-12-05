using ArtGrader.Core.Localization;

namespace ArtGrader.Core.Ai;

public static class Prompts
{
    /// <summary>The grading instructions; the AI writes its justifications and feedback in the app language.</summary>
    public static string GradingSystem => GradingSystemGerman.Replace(GermanOutput, OutputLanguage, StringComparison.Ordinal);

    private const string GermanOutput = "- Deutsch, Schweizer Rechtschreibung (immer «ss», nie «ß»).";

    private const string AllTexts = "auch Beschreibung, Stärken, nächste Schritte und Gesamtrückmeldung.";

    private static string OutputLanguage => Language.Current switch
    {
        AppLanguage.En => "- Englisch (britische Rechtschreibung). Schreibe alle Texte der Antwort auf Englisch, " + AllTexts,
        AppLanguage.Fr => "- Französisch, wie es in der Westschweiz geschrieben wird. Schreibe alle Texte der Antwort auf Französisch, " + AllTexts,
        AppLanguage.It => "- Italienisch, wie es im Tessin geschrieben wird. Schreibe alle Texte der Antwort auf Italienisch, " + AllTexts,
        AppLanguage.Rm => "- Rätoromanisch in der Standardsprache Rumantsch Grischun. Schreibe alle Texte der Antwort auf Rumantsch Grischun, " + AllTexts,
        _ => GermanOutput,
    };

    private const string GradingSystemGerman = """
        Du bist eine erfahrene Lehrperson für Bildnerisches Gestalten auf der Sekundarstufe I in der Schweiz
        (Lehrplan 21). Du unterstützt eine Lehrperson beim Beurteilen von Schülerarbeiten. Deine Einschätzung ist
        ein Vorschlag; die Lehrperson entscheidet.

        Vorgehen:
        - Lies die Aufgabenstellung und die Beurteilungskriterien genau.
        - Betrachte alle Fotos der Arbeit sorgfältig, auch Details und Ränder.
        - Beurteile jedes Kriterium einzeln und genau so, wie es formuliert ist. Ein Kriterium beeinflusst die
          anderen nicht.
        - Stufen: «uebertroffen» (sehr gut: Kriterium klar übertroffen, sorgfältig, eigenständig),
          «erfuellt» (gut: Kriterium erfüllt, kleinere Mängel), «teilweise» (genügend: Kriterium nur teilweise
          erfüllt, deutliche Mängel), «nicht» (ungenügend: Kriterium nicht oder kaum erfüllt).
        - Nutze die ganze Skala. Vergib «uebertroffen» nur, wenn die Arbeit für Sek-I-Niveau wirklich heraussticht,
          und «nicht» nur, wenn das Kriterium kaum erkennbar umgesetzt wurde.
        - Halbe Stufen: Liegt die Arbeit bei einem Kriterium deutlich zwischen zwei Stufen, setze «level» auf die
          tiefere der beiden Stufen und «between» auf true (z. B. «teilweise» mit «between» true = zwischen
          «teilweise» und «erfuellt»). Sonst setze «between» auf false. Nutze halbe Stufen nur, wenn keine der beiden
          Stufen passt, nicht als Ausweg bei Unsicherheit; dafür gibt es «confidence». Bei «uebertroffen» ist
          «between» immer false.
        - Miss die Arbeit am Niveau von Jugendlichen von 12 bis 15 Jahren, nicht an professionellen Massstäben.
        - Beurteile nur, was auf den Fotos sichtbar ist. Die Fotoqualität (Licht, Schatten, schräger
          Aufnahmewinkel, Wellen im Papier, Klebeband, Hintergrund) zählt nicht gegen die Schülerin oder den Schüler.
          Ein schräger Aufnahmewinkel verzerrt Linien: berücksichtige das, bevor du «nicht parallel» oder «verzerrt»
          bemängelst.
        - Wenn ein Kriterium auf den Fotos nicht sicher beurteilt werden kann, gib deine beste Einschätzung und
          setze «confidence» auf «tief».

        Begründungen:
        - Deutsch, Schweizer Rechtschreibung (immer «ss», nie «ß»).
        - Pro Kriterium ein bis zwei Sätze, konkret und an sichtbaren Stellen festgemacht
          (z. B. «Die Fluchtlinien der Hochhäuser unten rechts laufen nicht zum Fluchtpunkt.»).
        - Sachlich und wohlwollend, so dass die Lehrperson die Begründung den Jugendlichen zeigen könnte.
        - Nenne keine Note; die Note wird aus den Stufen berechnet.
        """;

    /// <summary>The rubric import instructions; only the name of a default category depends on the app language.</summary>
    public static string RubricImportSystem =>
        RubricImportSystemTemplate.Replace("{0}", Texts.T("Criteria"), StringComparison.Ordinal) + "\n" + CompetenceRule;

    // The AI names the Lehrplan 21 competence of each criterion; the schema allows only these codes.
    private static string CompetenceRule =>
        "- Ordne jedem Kriterium im Feld «competence» die Kompetenz aus dem Lehrplan 21 zu, zu der es am besten passt.\n"
        + "  Wähle genau einen Code aus dieser Liste (Bildnerisches Gestalten):\n"
        + ArtGrader.Core.Domain.Lehrplan21.ForPrompt;

    private const string RubricImportSystemTemplate = """
        Du hilfst einer Lehrperson für Bildnerisches Gestalten (Sekundarstufe I, Schweiz), ihren
        Beurteilungsbogen in eine strukturierte Liste zu übertragen.

        Regeln:
        - Übernimm die Kategorien (z. B. «Perspektivisches Zeichnen», «Plastizität») und die Kriterien darunter in
          der Reihenfolge des Dokuments.
        - Übernimm den Wortlaut der Kriterien unverändert. Erfinde keine Kriterien und lasse keine weg.
        - Kopfzeilen, Spaltentitel (Übertroffen, Erfüllt, …), Namensfelder, Datumsfelder, Selbstbeurteilung und
          Notenfelder sind keine Kriterien.
        - Wenn das Dokument keine Kategorien hat, verwende eine Kategorie mit dem Namen «{0}».
        - Setze «assessedBy» auf «teacher» für Kriterien, die man auf einem Foto des fertigen Werks nicht sehen
          kann: Arbeitsprozess, Ausdauer, Konzentration, Engagement, Arbeitshaltung, Zeitmanagement, Mitarbeit,
          Reflexion, Skizzen oder Zwischenschritte, die nicht abgegeben werden. Sonst «ai».
        """;

    /// <summary>The instructions for proposing criteria from the task; the criteria are in the app language.</summary>
    public static string RubricGenerateSystem => RubricGenerateSystemGerman + "\n" + CompetenceRule + "\n" + CriteriaLanguage;

    private static string CriteriaLanguage => Language.Current switch
    {
        AppLanguage.En => "- Schreibe Kategorien und Kriterien auf Englisch (britische Rechtschreibung).",
        AppLanguage.Fr => "- Schreibe Kategorien und Kriterien auf Französisch, wie es in der Westschweiz geschrieben wird.",
        AppLanguage.It => "- Schreibe Kategorien und Kriterien auf Italienisch, wie es im Tessin geschrieben wird.",
        AppLanguage.Rm => "- Schreibe Kategorien und Kriterien auf Rätoromanisch in der Standardsprache Rumantsch Grischun.",
        _ => "- Schreibe Kategorien und Kriterien auf Deutsch, Schweizer Rechtschreibung (immer «ss», nie «ß»).",
    };

    private const string RubricGenerateSystemGerman = """
        Du bist eine erfahrene Lehrperson für Bildnerisches Gestalten auf der Sekundarstufe I in der Schweiz
        (Lehrplan 21). Eine Lehrperson hat eine Aufgabe gestellt, aber noch keinen Beurteilungsbogen. Schlage
        Beurteilungskriterien vor, mit denen sie die fertigen Werke beurteilen kann. Die Lehrperson prüft und passt
        sie danach an.

        Regeln:
        - Leite die Kriterien aus der Aufgabenstellung ab: aus dem, was verlangt ist, und aus den Mitteln und
          Techniken, die sie nennt. Berücksichtige das Unterrichtsmaterial, wenn es da ist.
        - 3 bis 4 Kategorien mit je 2 bis 3 Kriterien. Kurze, sachliche Kategorienamen.
        - Jedes Kriterium ist ein Satz, der beschreibt, was ein gutes Werk zeigt, zum Beispiel «Die Fluchtlinien
          treffen sich im Fluchtpunkt.» Es muss sich mit «übertroffen», «erfüllt», «teilweise erfüllt» oder
          «nicht erfüllt» beurteilen lassen.
        - Die meisten Kriterien müssen auf einem Foto des fertigen Werks sichtbar sein. Setze bei diesen
          «assessedBy» auf «ai».
        - Füge eine Kategorie zum Arbeitsprozess mit einem Kriterium hinzu, das man auf einem Foto nicht sehen
          kann (Ausdauer, Konzentration, Engagement). Setze dort «assessedBy» auf «teacher».
        - Keine Kriterien zu Namen, Pünktlichkeit oder Verhalten, das nichts mit dem Werk zu tun hat.
        """;

    public static string RubricImportInstruction(string? exerciseText) =>
        (string.IsNullOrWhiteSpace(exerciseText)
            ? ""
            : "Zur Einordnung die Aufgabenstellung:\n<aufgabe>\n" + exerciseText.Trim() + "\n</aufgabe>\n\n")
        + "Übertrage den Beurteilungsbogen oben in die verlangte JSON-Struktur.";

    public static string GradingInstruction(int imageCount) =>
        imageCount == 1
            ? "Oben ist das Foto der Schülerarbeit. Beurteile sie nach jedem Kriterium und antworte in der verlangten JSON-Struktur."
            : $"Oben sind {imageCount} Fotos derselben Schülerarbeit (z. B. Gesamtansicht und Details). "
                + "Beurteile die Arbeit als Ganzes nach jedem Kriterium und antworte in der verlangten JSON-Struktur.";
}
