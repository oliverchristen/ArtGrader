# Ein API-Schlüssel für Claude

ArtGrader nutzt Claude, die KI von Anthropic, für Vorschläge zur Beurteilung. Dafür braucht ArtGrader einen
**API-Schlüssel**: ein langes Passwort, das mit `sk-ant-` beginnt. Daran erkennt Anthropic, wer die Nutzung bezahlt.
Diese Anleitung zeigt, wie du in etwa 10 Minuten zu einem Schlüssel kommst.

**Probiere ArtGrader zuerst ohne Schlüssel aus.** Klicke auf der Startseite auf **Demo-Prüfung ausprobieren**.
ArtGrader öffnet dann eine Prüfung mit fünf Beispielzeichnungen und fertigen Vorschlägen der KI. Du kannst die
Vorschläge prüfen, Stufen ändern, Arbeiten abschliessen und das PDF exportieren, alles ohne Schlüssel.

![Die Startseite mit dem Knopf «Demo-Prüfung ausprobieren»](screenshots/de/demo-start.webp)

## Was es kostet

Anthropic rechnet nach Verbrauch ab. Ein Claude-Abo (Pro, Max) deckt diese Nutzung nicht ab; die API ist ein eigenes
Konto.

| | Mit Claude Opus 5.5, Gründlichkeit «Hoch» |
|---|---|
| Eine Arbeit | etwa 8 Rappen |
| Eine Klasse mit 25 Arbeiten | etwa CHF 2 |
| 25 Schülerinnen und Schüler, 6 Prüfungen in einem Schuljahr | etwa CHF 12 |

Anthropic zeigt die Preise in US-Dollar. Die Werte oben sind ungefähr, denn die Kosten hängen von der Grösse der
Fotos und der Länge des Rasters ab. **Claude Sonnet 5.5** (Einstellungen → Modell) kostet weniger.

Du bezahlst im Voraus: Du kaufst Guthaben, und ArtGrader braucht es auf. Ist das Guthaben leer, hält ArtGrader an und
zeigt einen Fehler. Eine Rechnung im Nachhinein gibt es nicht, solange du das automatische Aufladen nicht einschaltest.

## Schritt für Schritt

1. **Konto eröffnen.** Öffne [platform.claude.com](https://platform.claude.com) und registriere dich mit deiner
   E-Mail-Adresse. Bestätige die E-Mail von Anthropic. Bezahlt die Schule, frage zuerst, ob sie schon ein Konto hat.
2. **Guthaben kaufen.** Öffne in den Einstellungen des Kontos **Billing**, gib eine Kreditkarte ein und kaufe einen
   kleinen Betrag, zum Beispiel USD 10. Das reicht für mehrere Klassen. Lass das automatische Aufladen ausgeschaltet.
3. **Grenze setzen (optional).** Unter **Limits** kannst du einen Höchstbetrag pro Monat festlegen. Dann können die
   Kosten nicht höher werden als dieser Betrag.
4. **Schlüssel erstellen.** Öffne **API Keys** und klicke auf **Create Key**. Gib den Namen «ArtGrader» ein. Kopiere
   den Schlüssel sofort: Anthropic zeigt ihn nur ein Mal.
5. **Schlüssel in ArtGrader eintragen.** Öffne in ArtGrader die **Einstellungen**, wähle **Claude** und füge den
   Schlüssel in das Feld **API-Schlüssel** ein. ArtGrader speichert ihn automatisch.

![Die Einstellungen in ArtGrader: Claude gewählt, darunter das Feld für den API-Schlüssel](screenshots/de/api-key.webp)

## Sicherheit

- Halte den Schlüssel geheim wie ein Passwort. Wer ihn hat, kann dein Guthaben brauchen.
- ArtGrader speichert den Schlüssel verschlüsselt auf diesem Computer. Eine Kopie des Datenordners verrät ihn nicht.
- Kennt jemand anderes den Schlüssel oder ist der Computer verloren: Lösche den Schlüssel auf platform.claude.com
  unter **API Keys** und erstelle einen neuen.
- Anthropic verwendet Daten aus der API gemäss eigenen Angaben nicht fürs Training. Namen von Schülerinnen und
  Schülern gehen nie an Anthropic. Die Übersicht für die Schulleitung (ArtGrader → Einstellungen → Datenschutz)
  erklärt die Einzelheiten.

## Ohne Claude

Willst du keinen Schlüssel, kann ein lokales Modell die Arbeiten auf deinem eigenen Computer einschätzen, ohne Kosten
und ohne Internet. Es ist langsamer und weniger genau und braucht einen Computer mit 32 GB Arbeitsspeicher oder mehr.
Siehe «Lokales Modell statt Cloud» im [README](../README.de.md).
