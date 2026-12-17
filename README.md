**English** · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Rumantsch](README.rm.md)

# ArtGrader

A local tool for art teachers: based on the assessment sheet, an AI suggests an assessment for photographed student
works. The teacher checks every suggestion, corrects it and decides on the grade. The AI is meant as a second
opinion, so that the assessment becomes more objective.

The AI is Claude by Anthropic (cloud) or a model on your own computer (Ollama). Runs on **Windows** and **macOS**
(Intel and Apple Silicon). All data stays on your own computer.

![Checking a work: the photo on the left, the AI's suggestions per criterion with reasons on the right](docs/screenshots/en/review.webp)

<sub>All images in this README: sample drawings made with a program, not real student works. The suggestions come
from Claude Opus 5.5.</sub>

**Built for Swiss compulsory school.** ArtGrader assumes lower secondary school under Lehrplan 21, the Plan d'études
romand or the Ticino Piano di studio, grades from 1 to 6
(grade = points ÷ maximum × 5 + 1), semesters starting on 1 August and 1 February, and the data protection rules of
the Volksschulamt Solothurn. The instructions to the AI follow them too. For other countries, cantons, school levels
or grading systems, ArtGrader may therefore not fit without changes.

For the school leadership: an overview describes without technical terms
which data goes where, why the teacher decides and what the school should clarify. It opens in ArtGrader under
**Settings → Data protection → Overview for school leadership**. It is also on the [website](https://oliverchristen.github.io/ArtGrader/), so the school
leadership and the ICT officers can read it without ArtGrader.

## How it works

1. **Create an assignment** – title, class, date. On the start page, ⋮ on an assignment duplicates it, or
   deletes it after a confirmation. The copy gets the task, the documents, the criteria, the class list and the
   settings; if you choose, also the photos and names of the works, which are then assessed anew.
2. **Task & criteria**
   - Upload the task sheet (Word, PowerPoint, PDF or text) or type it. Optionally add the teaching material, for
     example the PowerPoint presentation on the topic; this tells the AI what was covered. As long as it is empty, it
     is a single line «Add teaching material», so that the step leads straight on to the criteria.
   - ArtGrader shows every document as the AI reads it. Anything that points to the school (school building, town,
     names of teachers, logo) can be removed: delete it in the text, crop PDF pages or cover them with bars. ArtGrader
     suggests places, see «Redacting» below.
   - As long as there are no assessment criteria yet, there are three ways to start:
     - **Criteria from the AI:** the AI suggests criteria that fit the task. With the local model it starts by
       itself as soon as a task is there as a file or photo. With Claude, a click starts the AI after the teacher has
       checked and redacted the task.
     - **Upload an assessment sheet:** the sheet opens right at the criteria. Check and redact it, then «Read
       criteria». The AI transfers categories and criteria.
     - **Enter yourself:** start with an empty category.

     Criteria that cannot be seen on a photo (for example «Process and commitment») are marked «teacher only». For
     each criterion the AI names the matching competence from the curriculum chosen in the settings: **Lehrplan 21**
     (Bildnerisches Gestalten, for example «BG.2.B.1 Bildnerische Grundelemente»), the **Plan d'études romand** (Arts
     visuels, for example «A 33 AV») or the Ticino **Piano di studio** (Educazione visiva and Educazione alle arti
     plastiche, for example «EV.III.G4»). Without a choice, the curriculum follows the language of the app. The AI
     chooses only from the competences of the curriculum and cannot make up a code. A click on the competence explains
     it in our own words and links to the official text (ArtGrader may not copy the texts of the curricula). Everything can be changed: wording, order,
     weight, competence. If the teaching material is added after the AI criteria, ArtGrader offers to have them
     suggested again. If the criteria are replaced (by the AI or an assessment sheet), ArtGrader resets all
     assessments of the assignment after a warning: levels, comments and grades belong to the old criteria. Photos
     and names stay. Changing single criteria by hand keeps the assessments.
   - «Local only – nothing to the cloud» makes sure that nothing from this assignment goes to the cloud. If a local model is
     selected in the settings, everything stays local anyway; ArtGrader then only says so and offers to keep the
     assignment local even after a later change to Claude.

   ![Criteria from the assessment sheet, each with «AI suggests» or «teacher only» and a weight](docs/screenshots/en/criteria.webp)
3. **Add works** – drag in photos. Each photo becomes a work with a random name such as «Fox Indigo»; the
   teacher enters real names, and they stay on the computer. Several photos of one work can be merged, and single
   photos can be split off again as a work of their own. A name or signature on the work can be covered with a bar,
   and the photo can be cropped; the AI only sees the edited photo. With «Take photos with the phone» the photos go
   straight from the phone into the assignment, see «Photos with the phone». Optionally a **class list**: type the
   names, paste them from Excel or have a photo of the list read. Only the local model reads the photo, even if
   Claude is chosen for the assessment; the photo is not saved. When naming the works, ArtGrader suggests the names
   that do not have a work yet.

   ![Capturing works: drag in photos, each work gets a random name](docs/screenshots/en/capture.webp)
4. **Assess works** – with «Assess … works» the AI suggests a level with a reason for each criterion (Claude: about
   30–60 s per work, three at a time). Then check each work: photo on the left, criteria on the right. Everything
   from the AI is marked blue with «✦ AI», filled with colour = counts. A click overrides the suggestion. If a work lies between two levels, click the narrow button between them: it counts the points in the middle of both levels. The AI also suggests a level between two levels where neither level fits. With **Assess without AI** (a switch when you create the assignment and in step 1) the AI does not assess the works: you set every level yourself, and the AI only reads data such as criteria and class lists; where it runs is set under «AI» in step 1. With **Do not generate feedback with AI** (a switch in step 1) the AI only suggests the levels and writes no feedback: you write it yourself, and you can always change it. Without AI this switch is always on. Under «Self-assessment» you can enter the grade the student gives themselves; it never counts for the grade. Uncertain
   assessments are marked yellow. The main button says what it does: «Accept 5 AI levels & next» completes the work and so accepts every AI
   level you did not change, then jumps to the next open work; while a criterion is still open, it reads «Rate the
   open criterion» and leads there. Keys: 1–4 set the level, ↑ ↓ choose the criterion, ← → the work, Enter
   completes. Long AI justifications are folded to two lines. Below the suggestion it says which
   model made it and whether it was Claude (cloud) or a local model. If the works of an assignment were assessed by
   different models, ArtGrader warns when assessing, and in the grades; for comparable grades,
   assess the works again with one model. If Claude is busy, Anthropic may answer with another Claude model; the
   warning shows that too.
5. **Grades & export** – results, distribution and the grade list with all criteria. Each level has a colour and a
   sign (++, +, −, −−), so it can be told apart without colour vision. Below, the grade calculation: points per level
   and rounding; every change applies to all grades at once. Export: grade list as Excel, assessment sheets as PDF with
   a photo of the work, grade and feedback (one by one or for the whole class). If you did not write any feedback, the
   PDF shows the AI's feedback, if the AI may write feedback; ArtGrader does not copy it into your feedback. The PDF
   notes that the assessment was made with AI support and with which model. Neither the PDF nor the Excel list says
   whether an assessment is completed.
   Name and self-assessment can also be changed in the grade list. «✦ AI» below a criterion in the head of the grade
   list has the AI assess this criterion again for all works with a photo, with a new justification. If you have
   already set levels for it, ArtGrader asks first: the levels of the AI replace yours. A level between two levels is a dot in both
   colours, the higher level on the left, as in the PDF; the Excel export shows both signs, for example ++/+. For the self-assessment, export the assessment sheet without levels and grade:
   one blank sheet, or one per work with name and photo.

   ![Grades & export: results, the grade list with a sign per level, and the grade calculation](docs/screenshots/en/grades.webp)

ArtGrader is available in German, French, Italian, Romansh (Rumantsch Grischun) and English (**language icon** at the
top right). The language also applies to the assessment sheets and to the texts the AI writes. Dates and numbers appear
in the Swiss format of each language. The French, Italian and Romansh translations are machine-made and should be
checked by a native speaker.

Under **Settings → Theme** there are four designs: «Atelier» with strong colours on white paper, «Spray»
with black spray lines on grey concrete, «Marker» with violet, salmon, mint and
green like pastel markers on brushed steel, and «Riso» with fluorescent pink and riso blue on grainy paper, printed a
little out of register like a school print. The design changes how ArtGrader and the assessment sheets (PDF) look,
not the assessments or the grades.

All input is saved automatically about one second after the last change. Each step leads from top to bottom; at the
bottom, a button leads to the next step.

After the end of the semester (from 1 February and from 1 August) the start page reminds you of assignments that still
contain photos of student works, and deletes the photos at the press of a button. Grades and assessments stay.

### Grade calculation

Exceeded = 6, Met = 5, Partly met = 4, Not met = 3 points (adjustable), each criterion with its weight.
**Grade = points / maximum × 5 + 1**, rounded to quarter grades (or half grades/tenths). The program calculates the
grade, not the AI. A grade can also be set by hand for each work.

### Redacting

ArtGrader suggests places to redact in the task, the assessment sheet and the teaching material. Nothing is redacted
until the teacher confirms.

- **Own list:** under Settings «Always redact», enter the school building, town, your own name and initials once.
- **Contact details:** ArtGrader detects e-mail addresses, phone numbers and web addresses by itself.
- **Check with the local model:** if Ollama is installed with a local model, it looks for more names and places, even
  if Claude is chosen for the assessment. The text does not leave the computer for this.

The suggestions are for text. The teacher covers PDF pages by hand.

### Photos with the phone

Under «Add works», «Take photos with the phone» shows a QR code. The phone camera scans it, and a page of
ArtGrader opens, with no app and no sign-in.

<p>
  <img src="docs/screenshots/en/phone-panel.webp" alt="On the computer: QR code, number of photos received and the works that have arrived" width="70%">
  <img src="docs/screenshots/en/phone-page.webp" alt="On the phone: take a photo, choose from photos, next work" width="24%">
</p>

- «Take photo» or «Choose from photos». When a work is complete: «Next work». All photos up to then become one work.
  The photos appear on the computer after a few seconds.
- «Finish» on the computer closes the access. After 30 minutes without a photo, ArtGrader closes it by itself.
- This also works for the task, the teaching material and the assessment sheet: each photo becomes a page, and the
  first photo replaces the previous document. The pages can be cropped and redacted like a PDF. And for the class
  list, if a local model is there: it reads the names, and the photo is not saved.
- Phone and computer must be in the same Wi-Fi. In school networks this often does not work: some Wi-Fi networks do
  not connect devices with each other. At home or in your own network it usually works.
- **Windows** blocks incoming connections, and on many computers it does not even ask. ArtGrader therefore checks the
  firewall before it shows the QR code. If the permission is missing, it shows «Allow»: Windows asks for a
  confirmation as administrator, then a rule «ArtGrader» allows the program in private and public networks (many
  home Wi-Fi networks count as public in Windows). On school laptops without administrator rights, the IT support
  must allow it.
- **Browser on the phone:** some browsers send pages through their own VPN, for example Edge with «Secure network».
  Then the phone cannot reach ArtGrader. If the page does not load, try another browser (Chrome, Safari).
- **Mac:** the firewall is usually off. If it is on, macOS itself asks whether ArtGrader may accept incoming
  connections: «Allow». After an update the question can come again, because the Mac version is not signed with an
  Apple Developer ID. If the Mac blocks all incoming connections: System Settings › Network › Firewall › Options.
- The phone shows «Not secure», because the connection is local and has no certificate. The photos are encrypted
  anyway (ChaCha20-Poly1305). The key is in the QR code after the `#`; the browser never sends this part over the
  network. Someone who listens in on the Wi-Fi sees neither photos nor the key. Someone who can change the traffic
  could change the page itself. With the key, one can only add photos to this one assignment, not read anything.
- Do not project the QR code on the wall: anyone who scans it can add photos while the access is open.
- On the iPhone, photos taken with «Take photo» do not go into the photo library.

## Installation (no programming knowledge needed)

The simplest way is one command. It downloads the newest version, installs it for your user account without
administrator rights and starts ArtGrader.

- **Windows:** open PowerShell (Start menu → type «PowerShell»), paste this line and press Enter. ArtGrader is then
  in the Start menu and can be removed under Settings → Apps.

  ```powershell
  irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
  ```

- **Mac:** open the Terminal (Applications → Utilities), paste this line and press Enter. ArtGrader is then in
  «Applications» in your home folder and in the Dock.

  ```sh
  curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
  ```

Or by hand with the ZIP file:

1. Under [Releases](https://github.com/oliverchristen/ArtGrader/releases), download the ZIP file for your system from
   the top, newest version and unpack it:
   - Windows: `ArtGrader-win-x64.zip`
   - Mac with Apple chip (M1/M2/M3/…): `ArtGrader-osx-arm64.zip`
   - Mac with Intel processor: `ArtGrader-osx-x64.zip`
2. Start:
   - **Windows:** before unpacking, right-click the ZIP file → *Properties* → tick *Unblock* at the bottom → *OK*.
     Otherwise «Windows protected your PC» appears at the start, because ArtGrader is not signed. Then double-click
     `ArtGrader.exe`. If the message appears anyway: *More info* → *Run anyway*. If this button is missing (often on
     managed school or company computers), the IT support must allow ArtGrader.
   - **Mac:** once, type `bash ` (with a space) in the program «Terminal», drag the file `install.sh` from the
     unpacked folder into the Terminal window and press Enter. The script copies `ArtGrader.app` to «Applications» in
     the user folder, clears it for macOS, adds it to the Dock and starts it. With administrator rights it also puts
     a link into the general «Applications»; without them this link is missing, and ArtGrader is only in the
     «Applications» of the user folder. There ArtGrader can always update itself. After that, ArtGrader starts with a
     click in the Dock or a double-click on `ArtGrader.app`.
3. The browser opens with http://localhost:5080. No other window appears. A second double-click opens ArtGrader in
   the browser, even if it is already running.
4. **Quit:** in ArtGrader, ⏻ at the top right. If no ArtGrader tab is open for 30 minutes and no assessment is
   running, ArtGrader quits by itself.
5. Under **Settings**, choose Claude or a local model (see below). For Claude, enter an API key.

Package managers can also do steps 1 and 2. On Windows with winget, which is part of Windows 10 and 11 (in
PowerShell or the Terminal):

```powershell
winget install OliverChristen.ArtGrader
```

Then start ArtGrader with the command `artgrader`. winget makes no entry in the Start menu.

On the Mac with Homebrew, if it is installed (in the program «Terminal»):

```sh
brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
brew install --cask artgrader
```

### Updating

At the start and then every hour, ArtGrader asks GitHub whether there is a new version. If there is one, a notice
appears at the top:

- **Update now** downloads the matching version for Windows or Mac (Apple chip or Intel), checks the file, replaces
  ArtGrader and restarts it. The open tab then reloads by itself.
- **Later** hides the notice until the next start. If an even newer version appears before then, ArtGrader shows the
  notice again.
- **Skip this version** hides the notice until an even newer version appears.

Under **Settings → Updates**, *Check for updates* looks for a new version at any time, also for a skipped one. The
automatic check can be switched off there. No names, photos or grades go to GitHub, only the version number of
ArtGrader.

Only the ZIP file from the releases updates itself. A build of your own (for example from the development
environment) shows the new version but offers neither an update nor a download: then build again after `git pull`
or install the release.

If ArtGrader may not change its folder (for example under «Applications» on a managed computer), the notice offers the
download instead. Then update by hand: quit ArtGrader (⏻ at the top right) and install the new version as above – on
the Mac again with `install.sh`, which quits a running version by itself. Assignments, photos, grades and the API key
are in the data folder and are kept, as are the local models of Ollama. ArtGrader makes the necessary changes to the
database at the first start by itself. Copying the data folder before never hurts.

### Claude (cloud) and costs

ArtGrader needs an API key of the Claude Developer Platform (platform.claude.com → API Keys). Use is billed there by
consumption; a Claude subscription (Pro, Max) does not cover it. With Claude Opus 5.5 and thoroughness «High», one
work costs about 7–10 centimes. The cheaper Claude Sonnet 5.5 can be chosen in the settings.

Step by step, with an example of the costs for a class: [docs/api-key.md](docs/api-key.md). To try ArtGrader without a key, click **Try the demo assignment** on the start page.

### Local model instead of the cloud (Ollama)

Under **Settings → Local (Ollama)** a model on your own computer assesses the works. Then nothing leaves the
computer, and there are no costs. In return it is slower and less accurate.

1. Install and start [Ollama](https://ollama.com/download).
2. In ArtGrader, choose «Local (Ollama)» under Settings and download a model. Recommended is `gemma4:31b` (20 GB, from
   32 GB of memory) in the mode «Fast». About four times faster, but less close to Claude, is `gemma4:26b` (19 GB). Other image models can be loaded in the terminal with
   `ollama pull <name>`.
3. Choose the model. Settings are saved automatically.

![Settings: Claude or local, below the local models with time per work and memory needed](docs/screenshots/en/ai-choice.webp)

The models are only downloaded at the press of a button and are kept in the folder of Ollama. The works are assessed
one after the other. PDF pages go to the model as images. ArtGrader hides cloud models of Ollama (names with
`cloud`) and never uses them, because they run on other people's servers.

### Data protection

- Updates: at the start and then every hour, ArtGrader asks `api.github.com` for the newest version (can be switched
  off under Settings → Updates). The request only contains the version number of ArtGrader.
- Data is stored locally: Windows `%LOCALAPPDATA%\ArtGrader`, macOS `~/Library/Application Support/ArtGrader`. The
  subfolder `logs` holds logs of the last 14 days, in case something does not work.
- With Claude, only the task, teaching material, criteria and photos go to Anthropic – **no names** and no file
  names. Photos are saved again, so metadata (camera, place, date) is dropped. With the local model nothing leaves
  the computer.
- Cover names or signatures on the works (or have the students sign on the back), and redact references to the
  school in the documents.
- The API key is stored encrypted. The key for it is bound to the user account (Windows: user account, macOS:
  keychain). A copy of the data folder does not reveal the API key; on a new computer it must be entered again.
- The class list stays on the computer and never goes to the AI. Only the local model (Ollama) reads a photo of the
  list; without a local model the names can only be typed or pasted.
- Photos from the phone only go through the local Wi-Fi, not through the internet, and are encrypted on the way. See
  «Photos with the phone».
- The database and the photos are not encrypted separately. Encrypt the computer with BitLocker (Windows) or
  FileVault (macOS).
- Basis in the canton of Solothurn:
  [Handreichung zu KI-Anwendungen](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Schulbetrieb_und_Unterricht/Informatische_Bildung/Handreichung_KI-Anwendungen_und_Kriterienkatalog/Handreichung_KI-Anwendungen.pdf)
  (chapter 4.4: AI as support in assessment) and
  [Merkblatt Datenschutz](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Rechtsetzende_Erlasse/Merkblatt_Datenschutz_VSA_August_2019.pdf)
  of the Volksschulamt. Clarify the use with the school management.

### Limits

- The AI only sees the photo. The teacher assesses process, sketches and working attitude.
- Take photos as straight, well lit and frame-filling as possible; details as extra photos.
- On Macs with an Intel processor, HEIC photos (iPhone) are not accepted when dragged in (camera setting «Most
  Compatible», or export as JPEG). With «Take photos with the phone» the iPhone converts them to JPEG by itself.
- PDFs with fonts that are not embedded appear as empty pages. Exports from Word and PowerPoint are fine; what
  ArtGrader shows is what the AI sees.
- The suggestions are an aid. Two assessments of the same work can differ by one level.

## Licence and liability

ArtGrader is free and its source code is open. It is under the
[GNU Affero General Public License 3.0](LICENSE) (AGPL-3.0): everyone may use, change and pass on ArtGrader, also
for commercial purposes. Anyone who passes on a changed version, or offers it to others over a network, must also give
them the source code of that version under the same licence. The versions up to 0.20.3 were under the PolyForm
Noncommercial License 1.0.0.

Copyright © 2026 Oliver Christen

ArtGrader is offered as it is, without warranty and without liability, as far as the law allows. This also applies
to data protection: the school and the teacher decide themselves whether and how they use ArtGrader, and are
responsible for following the data protection rules when they do (see the overview for school leadership in
ArtGrader under **Settings → Data protection**). The AI's suggestions can be wrong; the assessment remains the
teacher's task.

<!-- developers: the part below is in English only. The translations link here. -->

## For developers

- .NET 11, Blazor Web App (Interactive Server), MudBlazor, EF Core + SQLite, Anthropic C# SDK, SkiaSharp with
  HarfBuzz, PDFtoImage (PDFium), DocumentFormat.OpenXml, ClosedXML, QRCoder.
- `src/ArtGrader.Core` – domain, grade calculation, preparation of documents and images, redaction, AI connection
  (`IModelGateway` with `AnthropicClaudeGateway` and `OllamaGateway`, chosen through `RoutingModelGateway`;
  `LocalRedactionFinder` always uses Ollama).
- `src/ArtGrader.Web` – user interface, storage, queue, exports.
- Fonts: DM Sans is in `wwwroot/fonts` (SIL Open Font License), so that the app runs offline. The PDF sheets use Lato
  from `src/ArtGrader.Web/Export/Fonts` (SIL Open Font License).
- PDF sheets: `Export/FeedbackPdf.cs` composes the sheet with a small layout kit in `Export/Pdf` (boxes, rows,
  columns, text, a table that breaks between rows) and SkiaSharp writes the PDF. HarfBuzz shapes the text (kerning).
  Because SkiaSharp embeds whole font files, `FontSubset` keeps only the glyphs that the document uses.
- `test/` – xUnit tests (without real API calls).
- README: `README.md` is the main version. `README.de.md`, `README.fr.md`, `README.it.md` and `README.rm.md`
  translate the part above the marker `<!-- developers -->`; this part stays in English only. The screenshots are in
  `docs/screenshots/<language>/`. `ReadmeTests` checks that all versions have the same sections, links and
  screenshots. Change all five files together.

```shell
dotnet tool restore
dotnet test ArtGrader.slnx
dotnet run --project src/ArtGrader.Web            # http://localhost:5080
./publish.sh osx-arm64 osx-x64 win-x64             # macOS/Linux: ZIPs in artifacts/
./publish.ps1                                      # Windows; then set up the Mac folders on the Mac with install.sh
```

- `ANTHROPIC_API_KEY` overrides the saved key, `ARTGRADER_DATA` the data folder, `ARTGRADER_NO_BROWSER=1` stops the
  browser from opening. `ArtGrader:IdleMinutes` (default 30, in Development 0 = off) controls the automatic quit.
- The Windows version is a Windows app without a console window (`WinExe`). The Mac version is an app bundle without
  a Dock icon (`LSUIElement`): `Contents/MacOS/ArtGrader` is a start script that starts the program from
  `Contents/Resources/app` in the background. If ArtGrader is already running (`/api/ping`), a second start only
  opens the browser. Quit with `POST /quit`.
- Access: ArtGrader has no login, but only lets in a browser that it opened itself (`AccessGate`). The access key is
  in `access-key` in the data folder, which only your own user account can read. At the start, ArtGrader opens the
  browser with a ticket (valid once, for one minute); in return the browser gets a cookie. Everything except
  `/api/ping`, `/api/hello` and `/api/ticket` needs the cookie or the header `X-ArtGrader-Key`. With `dotnet run` the
  link to open is in the console.
- Second start (`SingleInstance.HandOverAsync`): another user account may hold the port, so a second start never
  sends the key. It sends a nonce to `POST /api/hello`; the running ArtGrader answers with its own nonce and
  HMAC-SHA256(key, `artgrader-server|<nonce>`). Only if that is right does the second start send
  HMAC-SHA256(key, `artgrader-client|<server nonce>`) to `POST /api/ticket` and get a ticket. A server nonce is valid
  once and for one minute. If the proof fails, ArtGrader does not start, opens no browser (the cookie would go to the
  other program) and writes the reason to the log.
- Photos from the phone (`PhoneUpload`): `PhoneUploadServer` starts a second Kestrel server only when the teacher
  chooses «Take photos with the phone» (port `ArtGrader:PhonePort`, default 5081, otherwise a free one;
  `ArtGrader:PhoneListenAddress`, default `0.0.0.0`, for tests `127.0.0.1`, then no firewall asks). In Development
  the link for the phone is in the console. It only knows `GET /m/{id}` (the page) and `POST /m/{id}/photo?work=…`
  and runs without `AccessGate`, without configuration files and without the routes of the app. The page encrypts
  each photo with ChaCha20-Poly1305 (`phone-crypto.js`, an implementation of our own, because `crypto.subtle` is
  missing over HTTP; checked with the test vectors from RFC 8439 and against Node). The server decrypts with
  `System.Security.Cryptography.ChaCha20Poly1305`. The additional data binds the photo to the session and the work;
  each nonce is valid only once (`PhoneSession`). `WindowsFirewall` reads the firewall without administrator rights
  through PowerShell (`Get-NetFirewallProfile`, `Get-NetConnectionProfile`, rules for its own program path) and
  decides in `FirewallRules.Evaluate`. «Allow» starts PowerShell with `runas` (UAC): it deletes inbound rules for the
  program path (Windows creates block rules when someone cancelled its question) and creates the rule `ArtGrader`.
  If the firewall cannot be read, ArtGrader goes on without the check.
- Local models: the Ollama address must point to this computer (`localhost`, `127.0.0.1`, `::1`). ArtGrader does
  not save other addresses and does not call them.
- Updates (`Services/Updates`): `Updater` reads the releases from GitHub (pre-releases included) and chooses the
  package `ArtGrader-<rid>.zip` for `win-x64`, `osx-arm64` or `osx-x64`. It only downloads packages from the release
  downloads of the repository and checks size and SHA-256 (`digest` of the GitHub API). Then ArtGrader replaces
  itself, without a script (`AppReplacer`): Windows allows renaming the running `ArtGrader.exe`, so each replaced file
  becomes `*.old` and the new one is copied in; on the Mac, `ArtGrader.app` becomes `ArtGrader.app.old` and the new
  bundle takes its place. If a step fails, ArtGrader restores the old version and keeps running. Only when the web
  server has stopped does ArtGrader start the new version with `--after-update <pid>`; it waits until the old process
  has ended and deletes the `*.old` leftovers at the start. On the Mac, at each start ArtGrader puts a link into
  `/Applications` like `build/install.sh` (if writable) and once a Dock entry (marker `dock-added` in the data
  folder, `MacSetUp` and `MacIntegration`). A plain build (for example `dotnet run`) cannot replace itself; the
  notice then says that it is a development build.
- App icon for the Mac: `build/mac/AppIcon.icns`, made from `build/mac/AppIcon.svg` (the palette of `favicon.svg`
  with the border of Mac icons). After a change to the SVG, render the PNG at 1024 × 1024 pixels and save it with
  Pillow: `Image.open("icon.png").save("AppIcon.icns")`.
- Release: a tag `v0.3` builds the packages and attaches them to the GitHub release `v0.3` (job `release` in
  `build.yml`). The tag must match `<Version>` in `ArtGrader.Web.csproj`, or the job stops. Update the version in
  `build/mac/Info.plist` by hand. After the release, the job `packages` sets the version and the SHA-256 values in
  the Homebrew cask (`Casks/artgrader.rb`) and the winget manifests (`build/winget/manifest`) with
  `build/update-packages.py`, commits them to `main` and starts `homebrew.yml`. Pull `main` after a release. Then
  submit the winget manifests to microsoft/winget-pkgs with `python build/winget/submit.py` (see
  `build/winget/README.md`). The workflow cannot do this step: Microsoft refuses long-lived personal access tokens.
- Website: `site/build.py` builds it from `site/` (template, texts in `texts.json`, CSS), the screenshots and the
  overview for school management in `docs/`. The workflow `pages.yml` publishes it on GitHub Pages after each change
  on `main`. Local preview: `python site/build.py` and `python -m http.server -d _site`. The one-line install
  scripts `site/install.ps1` and `site/install.sh` are served from the website; `install-scripts.yml` runs them on
  Windows and macOS with the newest release.
- Schema changes: `dotnet ef migrations add <Name> --project src/ArtGrader.Web --output-dir Data/Migrations`.
  Migrations are applied automatically at the start.
- The keys for the API key (ASP.NET Data Protection) are bound to the user with DPAPI on Windows, and through a key
  in the keychain on macOS (`KeyLock`). At the first start ArtGrader replaces unprotected key files.
- Mac versions built on Windows are neither marked as executable nor signed; `build/install.sh` does this on the Mac
  (execute permission, removing the quarantine, ad-hoc signature of the program in `Resources/app`). The ZIPs from
  the CI job `macos-latest` are already signed.

### Licences of the libraries

All libraries are under MIT, Apache-2.0 or BSD licences; SQLite is in the public domain. All of them can be used in
an AGPL-3.0 program. The fonts DM Sans and Lato are under the SIL Open Font License 1.1; the app ships the licence of
Lato as `Licenses/Lato-OFL.txt`.
