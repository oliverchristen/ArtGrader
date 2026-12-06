namespace ArtGrader.Core.Domain;

/// <summary>
/// The competences of Lehrplan 21 in Bildnerisches Gestalten (BG.1 to BG.3). Codes and aspects as on so.lehrplan.ch
/// (Fachbereich Gestalten, Bildnerisches Gestalten); the summaries and descriptions are our own words, because
/// lehrplan.ch grants no rights to its texts. Each competence links to its official page.
/// </summary>
public static class Lehrplan21
{
    private static readonly IReadOnlyList<Competence> Items =
    [
        C(
            "BG.1.A.1",
            "Wahrnehmung und Reflexion",
            "Vorstellungsbilder entwickeln und darüber sprechen",
            "Es geht um innere Bilder: Ideen, Erinnerungen und Fantasien, die vor dem Zeichnen im Kopf entstehen. Im Werk zeigt sich das in einer eigenen, anschaulichen Vorstellung des Themas, die über das Abzeichnen einer Vorlage hinausgeht."
        ),
        C(
            "BG.1.A.2",
            "Wahrnehmung und Reflexion",
            "Bilder wahrnehmen, beobachten und reflektieren",
            "Es geht um genaues Hinschauen, bei der Umgebung wie bei Bildern. Im Werk zeigt sich das in beobachteten Details, Proportionen, Licht und Schatten oder Oberflächen, die nicht schematisch, sondern gesehen wirken."
        ),
        C(
            "BG.1.A.3",
            "Wahrnehmung und Reflexion",
            "Ästhetische Urteile bilden und begründen",
            "Es geht darum, über die Wirkung eigener und fremder Bilder zu urteilen und das Urteil zu begründen. Das zeigt sich weniger im Werk selbst als in Besprechungen, Reflexionen oder einem Kommentar zum eigenen Bild."
        ),
        C(
            "BG.1.B.1",
            "Präsentation und Dokumentation",
            "Bildnerische Prozesse und Produkte dokumentieren und präsentieren",
            "Es geht darum, den Weg zum Bild festzuhalten und das Ergebnis zu zeigen: Skizzen, Zwischenstände, ein Arbeitsjournal, eine Ausstellung oder eine kurze Präsentation. Bewerten lässt sich das an Vollständigkeit, Ordnung und Nachvollziehbarkeit."
        ),
        C(
            "BG.2.A.1",
            "Bildnerischer Prozess",
            "Eigene Bildideen entwickeln",
            "Es geht um die eigene Idee zu einer Aufgabe: Varianten suchen, auswählen und weiterentwickeln. Im Werk zeigt sich das in einer persönlichen, überraschenden oder gut durchdachten Lösung statt einer naheliegenden Standardlösung."
        ),
        C(
            "BG.2.A.2",
            "Bildnerischer Prozess",
            "Bildnerische Prozesse durchführen und die Bildsprache erweitern",
            "Es geht darum, ein Bild vom Anfang bis zum Ende zu entwickeln, dabei Neues auszuprobieren und auf Zwischenergebnisse zu reagieren. Im Werk zeigt sich das in einem durchgehaltenen Arbeitsprozess und in Mitteln, die über das Gewohnte hinausgehen."
        ),
        C(
            "BG.2.B.1",
            "Bildnerische Grundelemente",
            "Wirkung bildnerischer Grundelemente untersuchen und für die Bildidee nutzen",
            "Grundelemente sind Punkt, Linie, Fläche, Form, Farbe, Hell-Dunkel, Raum und Komposition. Im Werk zeigt sich die Kompetenz darin, dass diese Mittel bewusst und passend zur Bildidee eingesetzt sind, zum Beispiel Perspektive für Tiefe oder Kontraste für Spannung."
        ),
        C(
            "BG.2.C.1",
            "Bildnerische Verfahren und kunstorientierte Methoden",
            "Wirkung bildnerischer Verfahren untersuchen und für die Bildidee nutzen",
            "Verfahren sind zum Beispiel Zeichnen, Malen, Drucken, Collage, Plastik oder Fotografie. Im Werk zeigt sich die Kompetenz darin, dass ein Verfahren sicher beherrscht und so gewählt ist, dass seine Wirkung die Bildidee unterstützt."
        ),
        C(
            "BG.2.C.2",
            "Bildnerische Verfahren und kunstorientierte Methoden",
            "Kunstorientierte Methoden anwenden",
            "Es geht um Arbeitsweisen aus der Kunst, etwa Verfremden, Sammeln und Ordnen, Zufall nutzen oder Serien bilden. Im Werk zeigt sich das darin, dass eine solche Methode erkennbar und sinnvoll angewendet ist."
        ),
        C(
            "BG.2.D.1",
            "Materialien und Werkzeuge",
            "Eigenschaften von Material und Werkzeug erproben und gezielt einsetzen",
            "Es geht um den Umgang mit Stiften, Pinseln, Farben, Papier und anderen Materialien. Im Werk zeigt sich das in einem sachgerechten, sorgfältigen und gezielten Einsatz, etwa im Strich, im Farbauftrag oder in sauberen Übergängen."
        ),
        C(
            "BG.3.A.1",
            "Kultur und Geschichte",
            "Kunstwerke und Alltagsbilder verschiedener Kulturen und Zeiten lesen, einordnen und vergleichen",
            "Es geht um Wissen über Kunst und Bilder aus anderen Zeiten und Kulturen. Im Werk zeigt sich das, wenn die Aufgabe sich auf ein Vorbild bezieht und dessen Merkmale, etwa ein Stil oder eine Epoche, erkennbar aufgenommen sind."
        ),
        C(
            "BG.3.B.1",
            "Kunst- und Bildverständnis",
            "Wirkung und Funktion von Kunstwerken und Bildern erkennen",
            "Es geht darum zu verstehen, wozu Bilder dienen und wie sie wirken, etwa in Kunst, Werbung oder Medien. Im Werk zeigt sich das, wenn ein Bild eine bestimmte Wirkung oder Botschaft beabsichtigt und diese beim Betrachten auch erreicht."
        ),
    ];

    // After the list: static members are initialised in the order of the text.
    public static Curriculum Curriculum { get; } =
        new(CurriculumKind.Lehrplan21, "Lehrplan 21", "Bildnerisches Gestalten", "German", Items);

    public static IReadOnlyList<Competence> Competences => Curriculum.Competences;

    public static Competence? Find(string? code) => Curriculum.Find(code);

    private static Competence C(string code, string aspect, string summary, string description) =>
        new(code, aspect, summary, description, Url(code));

    /// <summary>
    /// The page of the competence in the D-EDK version of Lehrplan 21. BG.2.B.1 is code a|7|1|2|2|1 there: subject 7|1,
    /// then area, aspect (A = 1) and number.
    /// </summary>
    private static Uri Url(string code)
    {
        var parts = code.Split('.');
        var page = $"a|7|1|{parts[1]}|{parts[2][0] - 'A' + 1}|{parts[3]}";
        return new Uri("https://v-fe.lehrplan.ch/index.php?code=" + Uri.EscapeDataString(page));
    }
}
