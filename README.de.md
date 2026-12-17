[English](README.md) · **Deutsch** · [Français](README.fr.md) · [Italiano](README.it.md) · [Rumantsch](README.rm.md)

# ArtGrader

Ein lokales Werkzeug für Lehrpersonen im Bildnerischen Gestalten: Eine KI schlägt anhand des Beurteilungsbogens eine
Bewertung für fotografierte Schülerarbeiten vor. Die Lehrperson prüft jeden Vorschlag, korrigiert ihn und entscheidet
über die Note. Die KI ist als zweite Meinung gedacht, damit die Beurteilung objektiver wird.

Als KI dient Claude von Anthropic (Cloud) oder ein Modell auf dem eigenen Computer (Ollama). Läuft auf **Windows**
und **macOS** (Intel und Apple Silicon). Alle Daten bleiben auf dem eigenen Computer.

![Eine Arbeit prüfen: links das Foto, rechts die Vorschläge der KI pro Kriterium mit Begründung](docs/screenshots/de/review.webp)

<sub>Alle Bilder in diesem README: Beispielzeichnungen, mit dem Programm erzeugt, keine echten Schülerarbeiten. Die
Vorschläge stammen von Claude Opus 5.5.</sub>

**Gebaut für die Schweizer Volksschule.** ArtGrader geht von der Sekundarstufe I nach Lehrplan 21, Plan d'études
romand oder Tessiner Piano di studio aus, von Noten
1 bis 6 (Note = Punkte ÷ Maximum × 5 + 1), von Semestern ab 1. August und 1. Februar und von den Vorgaben zum
Datenschutz des Volksschulamts Solothurn. Auch die Anweisungen an die KI sind darauf ausgerichtet. Für andere
Länder, Kantone, Schulstufen oder Notensysteme passt ArtGrader deshalb möglicherweise nicht ohne Anpassungen.

Für die Schulleitung: Die Übersicht «ArtGrader für die Schulleitung» beschreibt ohne Technik, welche Daten wohin
gehen, warum die Lehrperson entscheidet und was die Schule klären sollte. Sie öffnet sich in ArtGrader unter
**Einstellungen → Datenschutz → Übersicht für die Schulleitung**. Sie steht auch auf der [Website](https://oliverchristen.github.io/ArtGrader/), damit
Schulleitung und ICT-Verantwortliche sie ohne ArtGrader lesen können.

## So funktioniert es

1. **Prüfung erstellen** – Titel, Klasse, Datum. Auf der Startseite dupliziert ⋮ bei einer Prüfung diese oder
   löscht sie nach einer Bestätigung. Die Kopie erhält Aufgabe, Dokumente, Kriterien, Klassenliste und
   Einstellungen; auf Wunsch auch Fotos und Namen der Arbeiten, die dann neu bewertet werden.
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
     Lehrperson» markiert. Zu jedem Kriterium nennt die KI die passende Kompetenz aus dem Lehrplan, der in den
     Einstellungen gewählt ist: **Lehrplan 21** (Bildnerisches Gestalten, zum Beispiel «BG.2.B.1 Bildnerische
     Grundelemente»), **Plan d'études romand** (Arts visuels, zum Beispiel «A 33 AV») oder Tessiner **Piano di
     studio** (Educazione visiva und Educazione alle arti plastiche, zum Beispiel «EV.III.G4»). Ohne Wahl richtet sich
     der Lehrplan nach der Sprache der App. Die KI wählt nur aus den Kompetenzen des Lehrplans und kann keinen Code
     erfinden. Ein Klick auf die Kompetenz erklärt sie in eigenen Worten und verlinkt den offiziellen Text (die Texte
     der Lehrpläne darf ArtGrader nicht übernehmen). Alles lässt sich anpassen: Wortlaut, Reihenfolge,
     Gewicht, Kompetenz. Kommt das Unterrichtsmaterial erst nach den KI-Kriterien dazu, bietet ArtGrader an, sie neu
     vorschlagen zu lassen. Ersetzt man die Kriterien (durch die KI oder einen Beurteilungsbogen), setzt ArtGrader
     nach einer Warnung alle Bewertungen der Prüfung zurück: Stufen, Kommentare und Noten gehören zu den alten
     Kriterien. Fotos und Namen bleiben. Einzelne Kriterien von Hand ändern lässt die Bewertungen stehen.
   - «Nur lokal – nichts in die Cloud» legt fest, dass für diese Prüfung nichts in die Cloud geht. Ist in den Einstellungen ein lokales
     Modell gewählt, bleibt ohnehin alles lokal; dann zeigt ArtGrader das nur an und bietet an, die Prüfung auch
     nach einem späteren Wechsel zu Claude lokal zu halten.

   ![Kriterien aus dem Beurteilungsbogen, je mit «KI schlägt vor» oder «nur Lehrperson» und Gewicht](docs/screenshots/de/criteria.webp)
3. **Arbeiten erfassen** – Fotos hineinziehen. Jedes Foto wird eine Arbeit mit einem Zufallsnamen wie «Fuchs
   Indigo»; echte Namen trägt die Lehrperson selbst ein, sie bleiben auf dem Computer. Mehrere Fotos einer Arbeit
   lassen sich zusammenführen und einzelne Fotos wieder als eigene Arbeit abtrennen. Name oder Signatur auf dem Werk
   lassen sich mit einem Balken abdecken, das Foto lässt sich zuschneiden; die KI sieht nur das bearbeitete Foto.
   Mit «Mit dem Handy fotografieren» gehen die Fotos direkt vom Handy in die Prüfung, siehe «Fotos mit dem Handy».
   Optional eine **Klassenliste**: Namen eintippen, aus Excel einfügen oder ein Foto der Liste lesen lassen. Das Foto
   liest nur das lokale Modell, auch wenn für die Bewertung Claude gewählt ist; es wird nicht gespeichert. Beim
   Benennen der Arbeiten schlägt ArtGrader die Namen vor, die noch keine Arbeit haben.

   ![Arbeiten erfassen: Fotos hineinziehen, jede Arbeit bekommt einen Zufallsnamen](docs/screenshots/de/capture.webp)
4. **Arbeiten bewerten** – Mit «… Arbeiten bewerten» schlägt die KI pro Kriterium eine Stufe mit Begründung vor
   (Claude: ca. 30–60 s pro Arbeit, drei gleichzeitig). Dann jede Arbeit prüfen: Foto links, Kriterien rechts. Alles
   von der KI ist blau mit «✦ KI» markiert, farbig gefüllt = gilt. Ein Klick übersteuert den Vorschlag. Liegt eine Arbeit zwischen zwei Stufen, den schmalen Knopf dazwischen klicken: er zählt die Punkte in der Mitte beider Stufen. Auch die KI schlägt eine Stufe dazwischen vor, wenn keine der beiden Stufen passt. Mit **Ohne KI bewerten** (ein Schalter beim Erstellen der Prüfung und in Schritt 1) bewertet die KI die Arbeiten nicht: Du setzt jede Stufe selbst, und die KI liest nur Daten wie Kriterien und Klassenlisten; wo sie läuft, legst du in Schritt 1 unter «KI» fest. Mit **Rückmeldung nicht mit KI generieren** (ein Schalter in Schritt 1) schlägt die KI nur die Stufen vor und schreibt keine Rückmeldung: Du schreibst sie selbst und kannst sie immer anpassen. Ohne KI ist dieser Schalter immer eingeschaltet. Unter «Selbsteinschätzung» trägst du die Note ein, die sich die Schülerin oder der Schüler selbst gibt; sie zählt nie für die Note. Unsichere
   Einschätzungen sind gelb markiert. Der Hauptknopf sagt, was er tut: «5 KI-Stufen übernehmen & weiter» schliesst die Arbeit ab und übernimmt so
   jede KI-Stufe, die du nicht geändert hast, dann springt er zur nächsten offenen Arbeit; ist noch ein Kriterium
   offen, heisst er «Offenes Kriterium bewerten» und führt dorthin. Tasten: 1–4 setzen die Stufe, ↑ ↓ wählen das
   Kriterium, ← → die Arbeit, Enter schliesst ab. Lange Begründungen der KI sind auf zwei Zeilen gekürzt. Unter dem
   Vorschlag steht, welches Modell ihn gemacht hat und ob es Claude (Cloud) oder ein lokales Modell war. Wurden die
   Arbeiten einer Prüfung von verschiedenen Modellen bewertet, warnt ArtGrader beim Bewerten, und bei den
   Noten; für vergleichbare Noten die Arbeiten dann mit einem Modell neu bewerten. Ist Claude ausgelastet,
   kann Anthropic mit einem anderen Claude-Modell antworten; auch das zeigt die Warnung.
5. **Noten & Export** – Ergebnisse, Verteilung und die Notenliste mit allen Kriterien. Jede Stufe hat eine Farbe und
   ein Zeichen (++, +, −, −−), so ist sie auch ohne Farbsehen erkennbar. Darunter die Notenberechnung: Punkte pro
   Stufe und Rundung; jede Änderung gilt sofort für alle Noten. Export: Notenliste als Excel, Beurteilungsbögen als
   PDF mit Foto der Arbeit, Note und Rückmeldung (einzeln oder für die ganze Klasse). Hast du keine Rückmeldung
   geschrieben, zeigt das PDF die Rückmeldung der KI, wenn die KI Rückmeldungen schreiben darf; ArtGrader kopiert
   sie nicht in deine Rückmeldung. Das PDF vermerkt, dass die Einschätzung mit KI-Unterstützung entstand, und mit
   welchem Modell. Weder PDF noch Excel-Liste zeigen, ob eine Beurteilung abgeschlossen ist.
   Name und Selbsteinschätzung lassen sich auch in der Notenliste ändern. «✦ KI» unter einem Kriterium im Kopf der
   Notenliste lässt die KI dieses Kriterium für alle Arbeiten mit Foto neu bewerten, mit neuer Begründung. Hast du
   dafür schon Stufen gesetzt, fragt ArtGrader zuerst nach: Die Stufen der KI ersetzen deine. Eine Stufe zwischen zwei Stufen ist ein Punkt in
   beiden Farben, die höhere Stufe links, wie im PDF; der Excel-Export zeigt beide Zeichen, zum Beispiel ++/+. Für die Selbsteinschätzung den Beurteilungsbogen ohne Stufen und
   Note exportieren: ein leerer Bogen, oder einer pro Arbeit mit Name und Foto.

   ![Noten & Export: Ergebnisse, Notenliste mit einem Zeichen pro Stufe und die Notenberechnung](docs/screenshots/de/grades.webp)

ArtGrader gibt es auf Deutsch, Französisch, Italienisch, Rätoromanisch (Rumantsch Grischun) und Englisch
(**Sprachsymbol** oben rechts). Die Sprache gilt auch für die Beurteilungsbögen und für die Texte, die die KI schreibt.
Daten und Zahlen erscheinen im Schweizer Format der jeweiligen Sprache. Die französische, italienische und
rätoromanische Übersetzung ist maschinell erstellt und sollte von jemandem mit der Sprache als Muttersprache geprüft
werden.

Unter **Einstellungen → Design** gibt es vier Designs: «Atelier» mit kräftigen Farben auf weissem Papier,
«Spray» mit schwarzen Spraylinien auf grauem Beton, «Marker» mit
Violett, Lachs, Mint und Grün wie Pastellmarker auf gebürstetem Stahl, und «Riso» mit Leuchtpink und Riso-Blau auf
körnigem Papier, leicht versetzt gedruckt wie ein Schuldruck. Das Design ändert das Aussehen von ArtGrader und den
Beurteilungsbögen (PDF), nicht die Beurteilungen oder die Noten.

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
  <img src="docs/screenshots/de/phone-panel.webp" alt="Auf dem Computer: QR-Code, Anzahl empfangener Fotos und die Arbeiten, die schon angekommen sind" width="70%">
  <img src="docs/screenshots/de/phone-page.webp" alt="Auf dem Handy: Foto aufnehmen, aus Fotos wählen, nächste Arbeit" width="24%">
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
- Fotos mit «Foto aufnehmen» landen auf dem iPhone nicht in der Fotomediathek.

## Installation (ohne Programmierkenntnisse)

Am einfachsten geht es mit einem Befehl. Er lädt die neuste Version herunter, installiert sie für Ihr Benutzerkonto
ohne Administratorrechte und startet ArtGrader.

- **Windows:** PowerShell öffnen (Startmenü → «PowerShell» eingeben), diese Zeile einfügen und Enter drücken.
  ArtGrader ist danach im Startmenü und lässt sich unter Einstellungen → Apps entfernen.

  ```powershell
  irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
  ```

- **Mac:** das Terminal öffnen (Programme → Dienstprogramme), diese Zeile einfügen und Enter drücken. ArtGrader ist
  danach unter «Programme» im Benutzerordner und im Dock.

  ```sh
  curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
  ```

Oder von Hand mit der ZIP-Datei:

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

Auch Paketmanager können die Schritte 1 und 2 machen. Unter Windows mit winget, das in Windows 10 und 11 eingebaut
ist (in PowerShell oder im Terminal):

```powershell
winget install OliverChristen.ArtGrader
```

Danach startet der Befehl `artgrader` ArtGrader. winget macht keinen Eintrag im Startmenü.

Auf dem Mac mit Homebrew, wenn es installiert ist (im Programm «Terminal»):

```sh
brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
brew install --cask artgrader
```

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

Schritt für Schritt, mit einem Beispiel der Kosten für eine Klasse: [docs/api-key.de.md](docs/api-key.de.md). Um ArtGrader ohne Schlüssel auszuprobieren, auf der Startseite **Demo-Prüfung ausprobieren** klicken.

### Lokales Modell statt Cloud (Ollama)

Unter **Einstellungen → Lokal (Ollama)** bewertet ein Modell auf dem eigenen Computer. Dann verlässt nichts den
Computer, und es entstehen keine Kosten. Dafür ist es langsamer und weniger genau.

1. [Ollama](https://ollama.com/download) installieren und starten.
2. In ArtGrader unter Einstellungen «Lokal (Ollama)» wählen und ein Modell herunterladen. Empfohlen ist `gemma4:31b`
   (20 GB, ab 32 GB Arbeitsspeicher) im Modus «Schnell». Etwa viermal schneller, aber weniger nahe an Claude, ist
   `gemma4:26b` (19 GB). Andere Bildmodelle lassen sich im Terminal
   mit `ollama pull <name>` laden.
3. Das Modell auswählen. Einstellungen werden automatisch gespeichert.

![Einstellungen: Claude oder lokal, darunter die lokalen Modelle mit Zeit pro Arbeit und Speicherbedarf](docs/screenshots/de/ai-choice.webp)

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
- Auf Macs mit Intel-Prozessor werden HEIC-Fotos (iPhone) beim Hineinziehen nicht angenommen (Kamera-Einstellung
  «Maximale Kompatibilität» oder als JPEG exportieren). Über «Mit dem Handy fotografieren» wandelt das iPhone sie
  selbst in JPEG um.
- PDFs mit nicht eingebetteten Schriften erscheinen als leere Seiten. Exporte aus Word und PowerPoint sind in
  Ordnung; was ArtGrader anzeigt, sieht auch die KI.
- Die Vorschläge sind ein Hilfsmittel. Zwei Bewertungen derselben Arbeit können um eine Stufe abweichen.

## Lizenz und Haftung

ArtGrader ist kostenlos und der Quellcode ist offen. Er steht unter der
[GNU Affero General Public License 3.0](LICENSE) (AGPL-3.0): Alle dürfen ArtGrader nutzen, verändern und
weitergeben, auch für kommerzielle Zwecke. Wer eine veränderte Fassung weitergibt oder anderen über ein Netzwerk zur
Verfügung stellt, muss ihnen auch den Quellcode dieser Fassung unter derselben Lizenz geben. Die Versionen bis 0.20.3
standen unter der PolyForm Noncommercial License 1.0.0.

Copyright © 2026 Oliver Christen

ArtGrader wird so angeboten, wie es ist, ohne Gewährleistung und ohne Haftung, soweit das Gesetz es zulässt. Das gilt
auch für den Datenschutz: Die Schule und die Lehrperson entscheiden selbst, ob und wie sie ArtGrader einsetzen, und
sind dafür verantwortlich, dass dabei die Vorgaben zum Datenschutz eingehalten werden (siehe die Übersicht für die
Schulleitung in ArtGrader unter **Einstellungen → Datenschutz**). Die Vorschläge der KI können falsch sein; die
Beurteilung bleibt Sache der Lehrperson.

<!-- developers: the part below is in English only. The translations link here. -->

## Für Entwickler

Der Teil für Entwickler steht nur auf Englisch: [For developers](README.md#for-developers).
