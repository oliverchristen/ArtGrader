# ArtGrader

Ein lokales Werkzeug für Lehrpersonen im Bildnerischen Gestalten: Eine KI schlägt anhand des Beurteilungsbogens eine
Bewertung für fotografierte Schülerarbeiten vor. Die Lehrperson prüft jeden Vorschlag, korrigiert ihn und entscheidet
über die Note. Die KI ist als zweite Meinung gedacht, damit die Beurteilung objektiver wird.

Als KI dient Claude von Anthropic (Cloud) oder ein Modell auf dem eigenen Computer (Ollama). Läuft auf **Windows**
und **macOS** (Intel und Apple Silicon). Alle Daten bleiben auf dem eigenen Computer.

![Eine Arbeit prüfen: links das Foto, rechts die Vorschläge der KI pro Kriterium mit Begründung](docs/screenshots/pruefen.webp)

<sub>Alle Bilder in diesem README: Beispielzeichnungen, mit dem Programm erzeugt, keine echten Schülerarbeiten. Die
Vorschläge stammen vom lokalen Modell `qwen3.8:27b`.</sub>

**Gebaut für die Schweizer Volksschule.** ArtGrader geht von der Sekundarstufe I nach Lehrplan 21 aus, von Noten
1 bis 6 (Note = Punkte ÷ Maximum × 5 + 1), von Semestern ab 1. August und 1. Februar und von den Vorgaben zum
Datenschutz des Volksschulamts Solothurn. Auch die Anweisungen an die KI sind darauf ausgerichtet. Für andere
Länder, Kantone, Schulstufen oder Notensysteme passt ArtGrader deshalb möglicherweise nicht ohne Anpassungen.

Für die Schulleitung: Die Übersicht «ArtGrader für die Schulleitung» beschreibt ohne Technik, welche Daten wohin
gehen, warum die Lehrperson entscheidet und was die Schule klären sollte. Sie öffnet sich in ArtGrader unter
**Einstellungen → Datenschutz → Übersicht für die Schulleitung**.

## So funktioniert es

1. **Prüfung erstellen** – Titel, Klasse, Datum.
2. **Aufgabe & Kriterien**
   - Aufgabenblatt hochladen (Word, PowerPoint, PDF oder Text) oder eintippen. Optional das Unterrichtsmaterial
     dazu, zum Beispiel die PowerPoint-Präsentation zum Thema; so weiss die KI, was behandelt wurde. Solange es leer
     ist, steht es als eine Zeile «Unterrichtsmaterial hinzufügen» da, damit es direkt zu den Kriterien weitergeht.
   - ArtGrader zeigt jedes Dokument so, wie die KI es liest. Was auf die Schule hinweist (Schulhaus, Ort, Namen von
     Lehrpersonen, Logo), lässt sich entfernen: im Text direkt löschen, PDF-Seiten zuschneiden oder mit Balken
     abdecken. ArtGrader schlägt Stellen vor, siehe «Schwärzen» unten.
   - Für die Beurteilungskriterien gibt es drei Wege, solange noch keine da sind:
     - **Kriterien von der KI:** Die KI schlägt Kriterien vor, die zur Aufgabenstellung passen. Mit dem lokalen Modell
       beginnt sie von selbst, sobald eine Aufgabenstellung als Datei oder Foto da ist. Mit Claude startet ein Klick
       die KI, nachdem die Lehrperson die Aufgabenstellung geprüft und geschwärzt hat.
     - **Beurteilungsbogen hochladen:** Der Bogen öffnet sich direkt bei den Kriterien. Prüfen und schwärzen, dann
       «Kriterien auslesen». Die KI überträgt Kategorien und Kriterien.
     - **Selbst erfassen:** mit einer leeren Kategorie beginnen.

     Kriterien, die man auf einem Foto nicht sehen kann (z. B. «Prozess und Engagement»), werden als «nur
     Lehrperson» markiert. Zu jedem Kriterium nennt die KI die passende Kompetenz aus dem **Lehrplan 21**
     (Bildnerisches Gestalten, zum Beispiel «BG.2.B.1 Bildnerische Grundelemente»). Sie wählt nur aus den
     12 Kompetenzen des Fachs und kann keinen Code erfinden. Ein Klick auf die Kompetenz erklärt sie in eigenen
     Worten und verlinkt den offiziellen Text auf lehrplan.ch (die Texte des Lehrplans darf ArtGrader nicht
     übernehmen). Alles lässt sich anpassen: Wortlaut, Reihenfolge,
     Gewicht, Kompetenz. Kommt das Unterrichtsmaterial erst nach den KI-Kriterien dazu, bietet ArtGrader an, sie neu
     vorschlagen zu lassen. Ersetzt man die Kriterien (durch die KI oder einen Beurteilungsbogen), setzt ArtGrader
     nach einer Warnung alle Bewertungen der Prüfung zurück: Stufen, Kommentare und Noten gehören zu den alten
     Kriterien. Fotos und Namen bleiben. Einzelne Kriterien von Hand ändern lässt die Bewertungen stehen.
   - «Nur lokal bewerten» legt fest, dass für diese Prüfung nichts in die Cloud geht. Ist in den Einstellungen ein lokales
     Modell gewählt, bleibt ohnehin alles lokal; dann zeigt ArtGrader das nur an und bietet an, die Prüfung auch
     nach einem späteren Wechsel zu Claude lokal zu halten.

   ![Kriterien aus dem Beurteilungsbogen, je mit «KI schlägt vor» oder «nur Lehrperson» und Gewicht](docs/screenshots/kriterien.webp)
3. **Arbeiten erfassen** – Fotos hineinziehen. Jedes Foto wird eine Arbeit mit einem Zufallsnamen wie «Fuchs
   Indigo»; echte Namen trägt die Lehrperson selbst ein, sie bleiben auf dem Computer. Mehrere Fotos einer Arbeit
   lassen sich zusammenführen und einzelne Fotos wieder als eigene Arbeit abtrennen. Name oder Signatur auf dem Werk
   lassen sich mit einem Balken abdecken, das Foto lässt sich zuschneiden; die KI sieht nur das bearbeitete Foto.
   Mit «Mit dem Handy fotografieren» gehen die Fotos direkt vom Handy in die Prüfung, siehe «Fotos mit dem Handy».
   Optional eine **Klassenliste**: Namen eintippen, aus Excel einfügen oder ein Foto der Liste lesen lassen. Das Foto
   liest nur das lokale Modell, auch wenn für die Bewertung Claude gewählt ist; es wird nicht gespeichert. Beim
   Benennen der Arbeiten schlägt ArtGrader die Namen vor, die noch keine Arbeit haben.

   ![Arbeiten erfassen: Fotos hineinziehen, jede Arbeit bekommt einen Zufallsnamen](docs/screenshots/erfassen.webp)
4. **Arbeiten bewerten** – Mit «… Arbeiten bewerten» schlägt die KI pro Kriterium eine Stufe mit Begründung vor
   (Claude: ca. 30–60 s pro Arbeit, drei gleichzeitig). Dann jede Arbeit prüfen: Foto links, Kriterien rechts. Alles
   von der KI ist blau mit «✦ KI» markiert, farbig gefüllt = gilt. Ein Klick übersteuert den Vorschlag. Unsichere
   Einschätzungen sind gelb markiert. «Abschliessen & weiter» springt zur nächsten offenen Arbeit. Unter dem
   Vorschlag steht, welches Modell ihn gemacht hat und ob es Claude (Cloud) oder ein lokales Modell war. Wurden die
   Arbeiten einer Prüfung von verschiedenen Modellen bewertet, warnt ArtGrader beim Bewerten, bei den Noten und in
   der Übersicht; für vergleichbare Noten die Arbeiten dann mit einem Modell neu bewerten. Ist Claude ausgelastet,
   kann Anthropic mit einem anderen Claude-Modell antworten; auch das zeigt die Warnung.
5. **Noten** – Alle Arbeiten mit ihrer Note auf einen Blick. Oben die Notenberechnung: Punkte pro Stufe und
   Rundung; jede Änderung gilt sofort für alle Noten.

   ![Noten: Notenberechnung oben, darunter alle Arbeiten mit fester oder vorläufiger Note](docs/screenshots/noten.webp)
6. **Übersicht & Export** – Notenliste als Excel, Beurteilungsbögen als PDF mit Foto der Arbeit, Note und
   Rückmeldung (einzeln oder für die ganze Klasse). Das PDF vermerkt, dass die Einschätzung mit KI-Unterstützung
   entstand, mit welchem Modell, und ob die Lehrperson sie abgeschlossen hat.

   ![Übersicht: Durchschnitt, Verteilung, Notenliste mit allen Kriterien und Export](docs/screenshots/uebersicht.webp)

ArtGrader gibt es auf Deutsch, Französisch, Italienisch, Rätoromanisch (Rumantsch Grischun) und Englisch
(**Einstellungen → Sprache**). Die Sprache gilt auch für die Beurteilungsbögen und für die Texte, die die KI schreibt.
Daten und Zahlen erscheinen im Schweizer Format der jeweiligen Sprache. Die französische, italienische und
rätoromanische Übersetzung ist maschinell erstellt und sollte von jemandem mit der Sprache als Muttersprache
geprüft werden.

Unter **Einstellungen → Design** gibt es drei Designs: «Atelier» mit kräftigen Farben auf weissem Papier,
«Harald Naegeli» mit schwarzen Spraylinien auf grauem Beton, eine Hommage an den Sprayer von Zürich, und «Marker»
mit Violett, Apricot, Mint und Grün wie Pastellmarker auf gebürstetem Stahl. Das Design ändert nur das Aussehen von
ArtGrader, nicht die Beurteilungen oder die Exporte.

Alle Eingaben werden etwa eine Sekunde nach der letzten Änderung automatisch gespeichert. Jeder Schritt führt
von oben nach unten; unten geht es mit einem Knopf zum nächsten Schritt.

Nach Ende des Semesters (ab 1. Februar und ab 1. August) erinnert die Startseite an Prüfungen, die noch Fotos von Schülerarbeiten
enthalten, und löscht die Fotos auf Knopfdruck. Noten und Beurteilungen bleiben.

### Notenberechnung

Übertroffen = 6, Erfüllt = 5, Teilweise = 4, Nicht erfüllt = 3 Punkte (anpassbar), jedes Kriterium mit seinem
Gewicht. **Note = Punkte / Maximum × 5 + 1**, gerundet auf Viertelnoten (oder halbe Noten/Zehntel). Die Note berechnet das
Programm, nicht die KI. Eine Note kann pro Arbeit auch manuell gesetzt werden.

### Schwärzen

ArtGrader schlägt in Aufgabe, Beurteilungsbogen und Unterrichtsmaterial Stellen zum Schwärzen vor. Geschwärzt wird
erst, wenn die Lehrperson bestätigt.

- **Eigene Liste:** Unter Einstellungen «Immer schwärzen» einmal Schulhaus, Ort, eigenen Namen und Kürzel eintragen.
- **Kontaktangaben:** E-Mail-Adressen, Telefonnummern und Webadressen erkennt ArtGrader selbst.
- **Mit lokalem Modell prüfen:** Ist Ollama mit einem lokalen Modell installiert, sucht dieses weitere Namen und
  Orte, auch wenn für die Bewertung Claude gewählt ist. Der Text verlässt dafür den Computer nicht.

Die Vorschläge gelten für Text. PDF-Seiten deckt die Lehrperson von Hand ab.

### Fotos mit dem Handy

Unter «Arbeiten erfassen» zeigt «Mit dem Handy fotografieren» einen QR-Code. Die Handykamera scannt ihn, und es öffnet
sich eine Seite von ArtGrader, ohne App und ohne Anmeldung.

<p>
  <img src="docs/screenshots/handy-panel.webp" alt="Auf dem Computer: QR-Code, Anzahl empfangener Fotos und die Arbeiten, die schon angekommen sind" width="70%">
  <img src="docs/screenshots/handy-seite.webp" alt="Auf dem Handy: Foto aufnehmen, aus Fotos wählen, nächste Arbeit" width="24%">
</p>

- «Foto aufnehmen» oder «Aus Fotos wählen». Ist eine Arbeit fertig: «Nächste Arbeit». Alle Fotos bis dahin werden
  eine Arbeit. Die Fotos erscheinen nach wenigen Sekunden auf dem Computer.
- «Beenden» auf dem Computer schliesst den Zugang. Nach 30 Minuten ohne Foto schliesst ArtGrader ihn selbst.
- Das geht auch für Aufgabenstellung, Unterrichtsmaterial und Beurteilungsbogen: Jedes Foto wird eine Seite, das
  erste Foto ersetzt das bisherige Dokument. Die Seiten lassen sich wie bei einem PDF zuschneiden und schwärzen.
  Und für die Klassenliste, wenn ein lokales Modell da ist: Es liest die Namen, das Foto wird nicht gespeichert.
- Handy und Computer müssen im selben WLAN sein. In Schulnetzen geht das oft nicht: Manche WLANs verbinden Geräte
  nicht miteinander. Zu Hause oder im eigenen Netz klappt es in der Regel.
- **Windows** sperrt eingehende Verbindungen, und auf vielen Computern fragt es nicht einmal. ArtGrader prüft deshalb
  vor dem QR-Code die Firewall. Fehlt die Erlaubnis, zeigt es «Erlauben»: Windows fragt nach einer Bestätigung als
  Administrator, dann erlaubt eine Regel «ArtGrader» das Programm in privaten und öffentlichen Netzwerken (viele
  WLANs zu Hause gelten in Windows als öffentlich). Auf Schul-Laptops ohne Administratorrechte muss die Informatik
  das freigeben.
- **Browser auf dem Handy:** Manche Browser schicken Seiten durch ihr eigenes VPN, zum Beispiel Edge mit «Sicheres
  Netzwerk». Dann erreicht das Handy ArtGrader nicht. Lädt die Seite nicht, einen anderen Browser versuchen (Chrome,
  Safari).
- **Mac:** Die Firewall ist meist aus. Ist sie an, fragt macOS selbst, ob ArtGrader eingehende Verbindungen annehmen
  darf: «Erlauben». Nach einem Update kann die Frage wiederkommen, weil die Mac-Version nicht mit einer Apple
  Developer ID signiert ist. Blockiert der Mac alle eingehenden Verbindungen: Systemeinstellungen › Netzwerk ›
  Firewall › Optionen.
- Das Handy zeigt «Nicht sicher», weil die Verbindung lokal ist und kein Zertifikat hat. Die Fotos sind trotzdem
  verschlüsselt (ChaCha20-Poly1305). Der Schlüssel steht im QR-Code nach dem `#`; diesen Teil schickt der Browser nie
  ins Netz. Wer im WLAN mitliest, sieht weder Fotos noch Schlüssel. Wer den Datenverkehr verändern kann, könnte die
  Seite selbst verändern. Mit dem Schlüssel lassen sich nur Fotos zu dieser einen Prüfung hinzufügen, nichts lesen.
- Den QR-Code nicht an die Wand projizieren: Wer ihn scannt, kann Fotos hinzufügen, solange der Zugang offen ist.
- Fotos mit «Foto aufnehmen» landen auf dem iPhone nicht in der Fotomediathek. HEIC wandelt das iPhone selbst in JPEG
  um. Android-Handys mit eingeschaltetem HEIF-Format senden Fotos, die ArtGrader nicht annimmt.

## Installation (ohne Programmierkenntnisse)

1. Unter [Releases](https://github.com/oliverchristen/ArtGrader/releases) bei der obersten, neusten Version die
   ZIP-Datei für dein System herunterladen und entpacken:
   - Windows: `ArtGrader-win-x64.zip`
   - Mac mit Apple-Chip (M1/M2/M3/…): `ArtGrader-osx-arm64.zip`
   - Mac mit Intel-Prozessor: `ArtGrader-osx-x64.zip`
2. Starten:
   - **Windows:** Vor dem Entpacken die ZIP-Datei mit der rechten Maustaste anklicken → *Eigenschaften* → unten
     *Zulassen* ankreuzen → *OK*. Sonst erscheint beim Start «Der Computer wurde durch Windows geschützt», weil
     ArtGrader nicht signiert ist. Dann `ArtGrader.exe` doppelklicken. Erscheint die Meldung trotzdem:
     *Weitere Informationen* → *Trotzdem ausführen*. Fehlt diese Schaltfläche (oft auf verwalteten Schul- oder
     Firmencomputern), muss die Informatik ArtGrader freigeben.
   - **Mac:** Einmalig im Programm «Terminal» `bash ` eintippen (mit Leerzeichen), die Datei `install.sh` aus dem
     entpackten Ordner ins Terminalfenster ziehen und Enter drücken. Das Skript kopiert `ArtGrader.app` nach
     «Programme» im Benutzerordner, gibt es für macOS frei, legt es ins Dock und startet es. Mit Administratorrechten
     legt es zusätzlich einen Verweis in die allgemeinen «Programme»; ohne fehlt dieser Verweis, und ArtGrader liegt
     nur in den «Programmen» im Benutzerordner. Dort kann sich ArtGrader immer selbst aktualisieren. Danach startet
     ArtGrader per Klick im Dock oder per Doppelklick auf `ArtGrader.app`.
3. Der Browser öffnet sich mit http://localhost:5080. Es erscheint kein weiteres Fenster. Ein zweiter Doppelklick
   öffnet ArtGrader im Browser, auch wenn es schon läuft.
4. **Beenden:** in ArtGrader oben rechts auf ⏻. Ist 30 Minuten lang kein ArtGrader-Tab offen und läuft keine
   Bewertung, beendet sich ArtGrader von selbst.
5. Unter **Einstellungen** Claude oder ein lokales Modell wählen (siehe unten). Für Claude einen API-Schlüssel
   eintragen.

### Aktualisieren

Beim Start und danach jede Stunde fragt ArtGrader bei GitHub nach, ob es eine neue Version gibt. Gibt es eine, erscheint oben ein Hinweis:

- **Jetzt aktualisieren** lädt die passende Version für Windows oder Mac (Apple-Chip oder Intel) herunter, prüft die
  Datei, ersetzt ArtGrader und startet es neu. Der offene Tab lädt danach von selbst neu.
- **Später** blendet den Hinweis bis zum nächsten Start aus. Erscheint vorher eine noch neuere Version, zeigt
  ArtGrader den Hinweis wieder.
- **Diese Version überspringen** blendet den Hinweis aus, bis eine noch neuere Version erscheint.

Unter **Einstellungen → Updates** sucht *Nach Updates suchen* jederzeit nach einer neuen Version, auch nach einer
übersprungenen. Dort lässt sich die automatische Suche ausschalten. An GitHub gehen keine Namen, Fotos oder Noten, nur
die Versionsnummer von ArtGrader.

Nur die ZIP-Datei aus den Releases aktualisiert sich selbst. Ein eigener Build (zum Beispiel aus der
Entwicklungsumgebung) zeigt die neue Version an, bietet aber weder Aktualisieren noch Download an: dann mit `git pull`
neu bauen oder das Release installieren.

Darf ArtGrader seinen Ordner nicht ändern (zum Beispiel unter «Programme» auf einem verwalteten Computer), bietet der
Hinweis stattdessen den Download an. Dann von Hand aktualisieren: ArtGrader beenden (⏻ oben rechts), die neue Version wie oben installieren – auf dem Mac wieder mit `install.sh`, das
eine laufende Version selbst beendet. Prüfungen, Fotos, Noten und der API-Schlüssel liegen im Datenordner und bleiben erhalten, ebenso die
lokalen Modelle von Ollama. Nötige Änderungen an der Datenbank macht ArtGrader beim ersten Start selbst. Vorher den
Datenordner zu kopieren schadet nie.

### Claude (Cloud) und Kosten

ArtGrader braucht einen API-Schlüssel der Claude Developer Platform (platform.claude.com → API Keys). Die Nutzung
wird dort nach Verbrauch abgerechnet; ein Claude-Abo (Pro, Max) gilt dafür nicht. Mit Claude Opus 5.5 und
Gründlichkeit «Hoch» kostet eine Arbeit etwa 7–10 Rappen. In den Einstellungen kann das günstigere Claude Sonnet 5.5
gewählt werden.

### Lokales Modell statt Cloud (Ollama)

Unter **Einstellungen → Lokal (Ollama)** bewertet ein Modell auf dem eigenen Computer. Dann verlässt nichts den
Computer, und es entstehen keine Kosten. Dafür ist es langsamer und weniger genau.

1. [Ollama](https://ollama.com/download) installieren und starten.
2. In ArtGrader unter Einstellungen «Lokal (Ollama)» wählen und ein Modell herunterladen. Empfohlen ist
   `qwen3.8:27b` (18 GB, ab 32 GB Arbeitsspeicher) im Modus «Schnell». Andere Bildmodelle lassen sich im Terminal
   mit `ollama pull <name>` laden.
3. Das Modell auswählen. Einstellungen werden automatisch gespeichert.

![Einstellungen: Claude oder lokal, darunter die lokalen Modelle mit Zeit pro Arbeit und Speicherbedarf](docs/screenshots/ki-wahl.webp)

Die Modelle werden nur auf Knopfdruck heruntergeladen und liegen im Ordner von Ollama. Die Arbeiten werden
nacheinander bewertet. PDF-Seiten gehen als Bilder an das Modell. Cloud-Modelle von Ollama (Namen mit `cloud`)
blendet ArtGrader aus und verwendet sie nie, weil sie auf fremden Servern rechnen.

### Datenschutz

- Updates: Beim Start und danach stündlich fragt ArtGrader `api.github.com` nach der neusten Version (abschaltbar
  unter Einstellungen → Updates). Die Anfrage enthält nur die Versionsnummer von ArtGrader.
- Gespeichert wird lokal: Windows `%LOCALAPPDATA%\ArtGrader`, macOS `~/Library/Application Support/ArtGrader`.
  Im Unterordner `logs` liegen Protokolle der letzten 14 Tage, falls etwas nicht funktioniert.
- Mit Claude gehen nur Aufgabe, Unterrichtsmaterial, Kriterien und Fotos an Anthropic – **keine Namen** und keine
  Dateinamen. Fotos werden neu gespeichert, Metadaten (Kamera, Ort, Datum) fallen weg. Mit dem lokalen Modell
  verlässt nichts den Computer.
- Namen oder Signaturen auf den Werken abdecken (oder auf der Rückseite signieren lassen), Hinweise auf die Schule in
  den Dokumenten schwärzen.
- Der API-Schlüssel wird verschlüsselt gespeichert. Der Schlüssel dazu ist an das Benutzerkonto gebunden (Windows:
  Benutzerkonto, macOS: Schlüsselbund). Eine Kopie des Datenordners verrät den API-Schlüssel nicht; auf einem neuen
  Computer muss er neu eingetragen werden.
- Die Klassenliste bleibt auf dem Computer und geht nie an die KI. Ein Foto der Liste liest nur das lokale Modell
  (Ollama); ohne lokales Modell lassen sich die Namen nur eintippen oder einfügen.
- Fotos mit dem Handy gehen nur durch das lokale WLAN, nicht über das Internet, und sind dabei verschlüsselt. Siehe
  «Fotos mit dem Handy».
- Datenbank und Fotos sind nicht separat verschlüsselt. Den Computer mit BitLocker (Windows) bzw. FileVault (macOS)
  verschlüsseln.
- Grundlagen im Kanton Solothurn:
  [Handreichung zu KI-Anwendungen](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Schulbetrieb_und_Unterricht/Informatische_Bildung/Handreichung_KI-Anwendungen_und_Kriterienkatalog/Handreichung_KI-Anwendungen.pdf)
  (Kapitel 4.4: KI als Unterstützung bei der Beurteilung) und
  [Merkblatt Datenschutz](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Rechtsetzende_Erlasse/Merkblatt_Datenschutz_VSA_August_2019.pdf)
  des Volksschulamts. Die Nutzung mit der Schulleitung abklären.

### Grenzen

- Die KI sieht nur das Foto. Prozess, Skizzen und Arbeitshaltung beurteilt die Lehrperson.
- Fotos möglichst gerade, gut beleuchtet und formatfüllend aufnehmen; Details als zusätzliche Fotos.
- iPhone-Fotos im HEIC-Format werden beim Hineinziehen nicht angenommen (Kamera-Einstellung «Maximale
  Kompatibilität» oder als JPEG exportieren). Über «Mit dem Handy fotografieren» wandelt das iPhone sie selbst in JPEG
  um.
- PDFs mit nicht eingebetteten Schriften erscheinen als leere Seiten. Exporte aus Word und PowerPoint sind in
  Ordnung; was ArtGrader anzeigt, sieht auch die KI.
- Die Vorschläge sind ein Hilfsmittel. Zwei Bewertungen derselben Arbeit können um eine Stufe abweichen.

## Für Entwickler

- .NET 11, Blazor Web App (Interactive Server), MudBlazor, EF Core + SQLite, Anthropic C# SDK, SkiaSharp,
  PDFtoImage (PDFium), DocumentFormat.OpenXml, ClosedXML, QuestPDF, QRCoder.
- `src/ArtGrader.Core` – Domäne, Notenberechnung, Dokument- und Bildaufbereitung, Schwärzen, KI-Anbindung
  (`IModelGateway` mit `AnthropicClaudeGateway` und `OllamaGateway`, Auswahl über `RoutingModelGateway`;
  `LocalRedactionFinder` nutzt immer Ollama).
- `src/ArtGrader.Web` – Oberfläche, Speicherung, Warteschlange, Exporte.
- Schrift: DM Sans liegt unter `wwwroot/fonts` (SIL Open Font License), damit die App offline läuft.
- `test/` – xUnit-Tests (ohne echte API-Aufrufe).

```shell
dotnet tool restore
dotnet test ArtGrader.slnx
dotnet run --project src/ArtGrader.Web            # http://localhost:5080
./publish.sh osx-arm64 osx-x64 win-x64             # macOS/Linux: ZIPs in artifacts/
./publish.ps1                                      # Windows; Mac-Ordner danach auf dem Mac mit install.sh einrichten
```

- `ANTHROPIC_API_KEY` übersteuert den gespeicherten Schlüssel, `ARTGRADER_DATA` den Datenordner,
  `ARTGRADER_NO_BROWSER=1` verhindert das Öffnen des Browsers. `ArtGrader:IdleMinutes` (Standard 30, in Development
  0 = aus) steuert das automatische Beenden.
- Die Windows-Version ist eine Windows-App ohne Konsolenfenster (`WinExe`). Die Mac-Version ist ein App-Bundle ohne
  Dock-Symbol (`LSUIElement`): `Contents/MacOS/ArtGrader` ist ein Startskript, das das Programm aus
  `Contents/Resources/app` im Hintergrund startet. Läuft ArtGrader schon (`/api/ping`), öffnet ein zweiter Start nur
  den Browser. Beenden über `POST /beenden`.
- Zugang: ArtGrader hat kein Login, lässt aber nur einen Browser herein, den es selbst geöffnet hat (`AccessGate`).
  Der Zugangsschlüssel liegt in `access-key` im Datenordner, den nur das eigene Benutzerkonto lesen kann. Beim Start
  öffnet ArtGrader den Browser mit einem Ticket (einmal gültig, eine Minute); der Browser bekommt dafür ein Cookie.
  Alles ausser `/api/ping` verlangt das Cookie oder den Header `X-ArtGrader-Key`. Mit `dotnet run` steht der Link
  zum Öffnen in der Konsole.
- Fotos vom Handy (`PhoneUpload`): `PhoneUploadServer` startet einen zweiten Kestrel-Server erst, wenn die
  Lehrperson «Mit dem Handy fotografieren» wählt (Port `ArtGrader:PhonePort`, Standard 5081, sonst ein freier;
  `ArtGrader:PhoneListenAddress`, Standard `0.0.0.0`, zum Testen `127.0.0.1`, dann fragt keine Firewall). In
  Development steht der Link zum Handy in der Konsole. Er
  kennt nur `GET /m/{id}` (die Seite) und `POST /m/{id}/foto?work=…` und läuft ohne `AccessGate`, ohne
  Konfigurationsdateien und ohne die Routen der App. Die Seite verschlüsselt jedes Foto mit ChaCha20-Poly1305
  (`phone-crypto.js`, eigene Umsetzung, weil `crypto.subtle` über HTTP fehlt; geprüft mit den Testvektoren aus
  RFC 8439 und gegen Node). Der Server entschlüsselt mit `System.Security.Cryptography.ChaCha20Poly1305`. Die
  zusätzlichen Daten binden das Foto an Sitzung und Arbeit; jede Nonce gilt nur einmal (`PhoneSession`).
  `WindowsFirewall` liest die Firewall ohne Administratorrechte über PowerShell (`Get-NetFirewallProfile`,
  `Get-NetConnectionProfile`, Regeln für den eigenen Programmpfad) und entscheidet in `FirewallRules.Evaluate`.
  «Erlauben» startet PowerShell mit `runas` (UAC): Es löscht eingehende Regeln für den Programmpfad (Windows legt
  Sperrregeln an, wenn jemand seine Frage abgebrochen hat) und legt die Regel `ArtGrader` an. Lässt sich die Firewall
  nicht lesen, macht ArtGrader ohne Prüfung weiter.
- Lokale Modelle: Die Ollama-Adresse muss auf diesen Computer zeigen (`localhost`, `127.0.0.1`, `::1`). Andere
  Adressen speichert ArtGrader nicht und ruft sie nicht auf.
- Updates (`Services/Updates`): `Updater` liest die Releases von GitHub (auch Pre-Releases) und wählt das Paket
  `ArtGrader-<rid>.zip` für `win-x64`, `osx-arm64` oder `osx-x64`. Es lädt nur Pakete aus den Release-Downloads des
  Repositorys und prüft Grösse und SHA-256 (`digest` der GitHub-API). Danach ersetzt ArtGrader sich selbst, ohne
  Skript (`AppReplacer`): Windows erlaubt, die laufende `ArtGrader.exe` umzubenennen, also wird jede ersetzte Datei
  zu `*.old` und die neue hineinkopiert; auf dem Mac wird `ArtGrader.app` zu `ArtGrader.app.old` und das neue Bundle
  rückt nach. Schlägt ein Schritt fehl, stellt ArtGrader die alte Version wieder her und läuft weiter. Erst wenn der
  Webserver gestoppt ist, startet ArtGrader die neue Version mit `--after-update <pid>`; sie wartet, bis der alte
  Prozess beendet ist, und löscht beim Start die `*.old`-Reste. Auf dem Mac legt ArtGrader bei jedem Start wie
  `build/install.sh` einen Verweis in `/Applications` an (wenn schreibbar) und einmalig einen Dock-Eintrag (Marker
  `dock-added` im Datenordner, `MacSetUp` und `MacIntegration`). Aus der IDE (`dotnet run`) bietet der Hinweis nur den
  Download an.
- App-Icon für den Mac: `build/mac/AppIcon.icns`, erstellt aus `build/mac/AppIcon.svg` (die Palette von
  `favicon.svg` mit dem Rand von Mac-Icons). Nach einer Änderung am SVG das PNG in 1024 × 1024 Pixel rendern und mit
  Pillow speichern: `Image.open("icon.png").save("AppIcon.icns")`.
- Release: Ein Tag `v0.3` baut die Pakete und hängt sie an das GitHub-Release `v0.3` (Job `release` in
  `build.yml`). Der Tag muss zu `<Version>` in `ArtGrader.Web.csproj` passen, sonst bricht der Job ab. Die Version in
  `build/mac/Info.plist` von Hand mitziehen.
- Schemaänderungen: `dotnet ef migrations add <Name> --project src/ArtGrader.Web --output-dir Data/Migrations`.
  Beim Start werden Migrationen automatisch angewendet.
- Die Schlüssel für den API-Schlüssel (ASP.NET Data Protection) sind unter Windows mit DPAPI an den Benutzer
  gebunden, unter macOS über einen Schlüssel im Schlüsselbund (`KeyLock`). Beim ersten Start ersetzt ArtGrader
  ungeschützte Schlüsseldateien.
- Unter Windows gebaute Mac-Versionen sind weder ausführbar markiert noch signiert; `build/install.sh` holt das auf
  dem Mac nach (Ausführungsrecht, Quarantäne entfernen, Ad-hoc-Signatur des Programms in `Resources/app`). Die ZIPs aus dem CI-Job `macos-latest`
  sind bereits signiert.

### Lizenzen

QuestPDF läuft unter der Community-Lizenz (gratis für Einzelpersonen, Non-Profits und Organisationen unter
1 Mio. USD Jahresumsatz). Alle anderen Bibliotheken stehen unter MIT-, Apache- oder BSD-Lizenzen.

## Lizenz und Haftung

ArtGrader ist kostenlos und der Quellcode ist offen. Er steht unter der
[PolyForm Noncommercial License 1.0.0](LICENSE.md): Alle dürfen ArtGrader für nicht-kommerzielle Zwecke nutzen,
verändern und weitergeben, auch Schulen und andere öffentliche Einrichtungen. Wer ArtGrader verkauft, in ein
kostenpflichtiges Produkt einbaut oder sonst damit Geld verdient, braucht eine eigene Erlaubnis.

ArtGrader wird so angeboten, wie es ist, ohne Gewährleistung und ohne Haftung, soweit das Gesetz es zulässt. Das gilt
auch für den Datenschutz: Die Schule und die Lehrperson entscheiden selbst, ob und wie sie ArtGrader einsetzen, und
sind dafür verantwortlich, dass dabei die Vorgaben zum Datenschutz eingehalten werden (siehe die Übersicht für die
Schulleitung in ArtGrader unter **Einstellungen → Datenschutz**). Die Vorschläge der KI können falsch sein; die
Beurteilung bleibt Sache der Lehrperson.
