[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · **Rumantsch**

*Questa translaziun è vegnida fatga a maschina; correcturas da persunas da lingua materna rumantscha èn bainvegnidas.*

# ArtGrader

In utensil local per persunas d'instrucziun da creaziun figurativa: sin basa dal fegl da valitaziun propona in'IA ina
valitaziun per lavurs da scolaras e scolars ch'èn vegnidas fotografadas. La persuna d'instrucziun controllescha mintga
proposta, la curregia e decida davart la nota. L'IA è pensada sco segunda opiniun, per che la valitaziun daventia pli
objectiva.

Sco IA serva Claude dad Anthropic (cloud) u in model sin l'agen computer (Ollama). Funcziuna sin **Windows** e
**macOS** (Intel ed Apple Silicon). Tut las datas restan sin l'agen computer.

![Controllar ina lavur: a sanestra la foto, a dretga las propostas da l'IA per criteri cun motivaziun](docs/screenshots/rm/review.webp)

<sub>Tut ils maletgs en quest README: dissegns d'exempel, fatgs cun in program, naginas lavurs vairas da scolaras e
scolars. Las propostas derivan da Claude Opus 5.5.</sub>

**Fatg per la scola populara svizra.** ArtGrader parta dal stgalim secundar I tenor il Lehrplan 21, il Plan d'études
romand u il Piano di studio dal Tessin, da notas da 1 fin 6
(nota = puncts ÷ maximum × 5 + 1), da semesters che cumenzan il 1. d'avust ed il 1. da favrer e da las prescripziuns da
protecziun da datas dal Volksschulamt Solothurn. Er las instrucziuns a l'IA sa drizzan tenor quai. Per auters pajais,
chantuns, stgalims da scola u sistems da notas na correspunda ArtGrader forsa betg senza adattaziuns.

Per la direcziun da scola: ina survista descriva senza expressiuns tecnicas tge datas che van nua, pertge che la
persuna d'instrucziun decida e tge che la scola duess sclerir. Ella s'avra en ArtGrader sut
**Parameters → Protecziun da datas → Survista per la direcziun da scola**. Ella è er sin la [website](https://oliverchristen.github.io/ArtGrader/),
per che la direcziun da scola e las persunas responsablas per l'ICT la possian leger senza ArtGrader.

## Co che quai funcziuna

1. **Crear la prova** – titel, classa, data. Sin la pagina iniziala duplitgescha ⋮ tar ina prova questa, u la
   stizza suenter ina confirmaziun. La copia survegn l'incumbensa, ils documents, ils criteris, la glista da la
   classa ed ils parameters; sin giavisch er las fotos ed ils nums da las lavurs, che vegnan lura valitadas da nov.
2. **Incumbensa & criteris**
   - Chargiar si il fegl d'incumbensa (Word, PowerPoint, PDF u text) u al tippar. Facultativamain il material
     d'instrucziun, per exempel la preschentaziun PowerPoint davart il tema; uschia sa l'IA tge ch'è vegnì tractà.
     Uschè ditg ch'el è vid, è el mo ina lingia «Agiuntar: Material d'instrucziun», per ch'il pass mainia directamain
     vinavant als criteris.
   - ArtGrader mussa mintga document uschia sco che l'IA al legia. Quai che renviescha a la scola (chasa da scola,
     lieu, nums da persunas d'instrucziun, logo) sa lascha allontanar: stizzar directamain en il text, tagliar paginas
     da PDF u cuvrir cun barras. ArtGrader propona lieus, guarda «Far nair» sutvart.
   - Uschè ditg ch'i na dat anc nagins criteris da valitaziun, datti trais vias per cumenzar:
     - **Criteris da la IA:** l'IA propona criteris che correspundan a l'incumbensa. Cun il model local cumenza ella
       sezza, uschespert ch'ina incumbensa è avant maun sco datoteca u foto. Cun Claude avia in clic l'IA, suenter che
       la persuna d'instrucziun ha controllà l'incumbensa e fatg nair ils lieus.
     - **Chargiar si il fegl da valitaziun:** il fegl s'avra directamain tar ils criteris. Controllar e far nair, lura
       «Leger ora ils criteris». L'IA surpiglia categorias e criteris.
     - **Endatar sez:** cumenzar cun ina categoria vida.

     Criteris che na sa laschan betg vesair sin ina foto (per exempel «Process ed engaschament») vegnan marcads cun
     «mo persuna d'instrucziun». Per mintga criteri numna l'IA la cumpetenza correspundenta ord il plan d'instrucziun
     tschernì en las configuraziuns: **Lehrplan 21** (Bildnerisches Gestalten, per exempel «BG.2.B.1 Bildnerische
     Grundelemente»), **Plan d'études romand** (Arts visuels, per exempel «A 33 AV») u **Piano di studio** dal Tessin
     (Educazione visiva ed Educazione alle arti plastiche, per exempel «EV.III.G4»). Senza tscherna sa drizza il plan
     d'instrucziun tenor la lingua da l'app. L'IA tscherna mo ord las cumpetenzas dal plan d'instrucziun e na po betg
     inventar in code. In clic sin la cumpetenza l'explitgescha cun agens pleds e maina al text uffizial (ArtGrader na
     dastga betg copiar ils texts dals plans d'instrucziun). Tut sa
     lascha adattar: formulaziun, urden, pais, cumpetenza. Sch'il material d'instrucziun vegn agiuntà pir suenter ils
     criteris da l'IA, porscha ArtGrader da laschar proponer els da nov. Sch'ils criteris vegnan remplazzads (tras l'IA
     u tras in fegl da valitaziun), resetta ArtGrader suenter in avertiment tut las valitaziuns da la prova: nivels,
     commentaris e notas appartegnan als vegls criteris. Fotos e nums restan. Sche singuls criteris vegnan midads a
     maun, restan las valitaziuns.
   - «Mo local – nagut en il cloud» fixescha che nagut da questa prova na va en il cloud. Sch'i è tschernì en ils parameters
     in model local, resta tut tuttina local; lura mussa ArtGrader quai mo e porscha da tegnair la prova locala er
     suenter ina midada posteriura a Claude.

   ![Criteris ord il fegl da valitaziun, mintgamai cun «L'IA propona» u «mo persuna d'instrucziun» e pais](docs/screenshots/rm/criteria.webp)
3. **Registrar lavurs** – trair las fotos en la fanestra. Mintga foto daventa ina lavur cun in num casual sco «Vulp
   Indigo»; ils nums vairs endatescha la persuna d'instrucziun sezza, ed els restan sin il computer. Pliras fotos da
   la medema lavur sa laschan unir, e singulas fotos sa laschan separar puspè sco atgna lavur. In num u ina signatura
   sin l'ovra sa lascha cuvrir cun ina barra, e la foto sa lascha tagliar; l'IA vesa mo la foto elavurada. Cun
   «Fotografar cun il telefonin» van las fotos directamain dal telefonin en la prova, guarda «Fotos cun il
   telefonin». Facultativamain ina **glista da la classa**: tippar ils nums, ils encollar ord Excel u laschar leger
   ina foto da la glista. La foto legia mo il model local, er sche Claude è tschernì per la valitaziun; la foto na
   vegn betg memorisada. Cura ch'ins dat nums a las lavurs, propona ArtGrader ils nums che n'han anc nagina lavur.

   ![Registrar lavurs: trair las fotos en la fanestra, mintga lavur survegn in num casual](docs/screenshots/rm/capture.webp)
4. **Valitar lavurs** – cun «Valitar … lavurs» propona l'IA per mintga criteri in nivel cun motivaziun (Claude: circa
   30–60 s per lavur, trais a la giada). Lura controllar mintga lavur: foto a sanestra, criteris a dretga. Tut quai che
   vegn da l'IA è marcà blau cun «✦ IA», emplenì cun colur = vala. In clic remplazza la proposta. Sche ina lavur è tranter dus nivels, cliccar il buttun stretg tranter els: el quinta ils puncts en il mez dals dus nivels. Er la IA propona in nivel tranteren, sche nagin dals dus nivels na cunvegn. Cun **Valitar senza IA** (in cumutader cun crear la prova ed en il pass 1) na valitescha l'IA betg las lavurs: ti fixeschas mintga nivel sez, e l'IA legia mo datas sco criteris e glistas da la classa; nua ch'ella lavura, fixeschas ti en il pass 1 sut «IA». Cun **Betg generar il feedback cun IA** (in cumutader en il pass 1) propona l'IA mo ils nivels e na scriva nagin feedback: ti al scrivas sez e pos adina l'adattar. Senza IA è quest cumutader adina activà. Sut «Autovalitaziun» endatas ti la nota che l'scolar u la scolara sa dat sez; ella na quinta mai per la nota. Valitaziuns
   malseguras èn marcadas mellen. Il buttun principal di tge ch'el fa:
   «Acceptar 5 nivels da l'IA & vinavant» termina la lavur ed accepta uschia mintga nivel da l'IA che ti n'has betg
   midà, lura siglia el a la proxima lavur averta; uschè ditg ch'in criteri è avert, ha el num «Valitar il criteri
   avert» e maina là. Tastas: 1–4 fixeschan il nivel, ↑ ↓ tschernan il criteri, ← → la lavur, Enter termina.
   Motivaziuns lungas da l'IA èn scursanidas sin duas lingias. Sut la proposta stat tge
   model che l'ha fatga e sch'i era Claude (cloud) u in model local. Sche las lavurs d'ina prova èn vegnidas valitadas
   da differents models, avertescha ArtGrader tar la valitaziun e tar las notas; per notas
   cumparegliablas valitar danovamain las lavurs cun in model. Sche Claude è surchargià, po Anthropic respunder cun in
   auter model da Claude; er quai mussa l'avertiment.
5. **Notas & export** – resultats, distribuziun e glista da notas cun tut ils criteris. Mintga nivel ha ina colur ed
   in segn (++, +, −, −−), uschia è el er renconuschibel senza vesair las colurs. Sutvart la calculaziun da la nota:
   puncts per nivel ed arrundaziun; mintga midada vala immediatamain per tut las notas. Export: glista da notas sco
   Excel, fegls da valitaziun sco PDF cun foto da la lavur, nota e feedback (singulamain u per l'entira classa). Sche
   ti n'has scrit nagin feedback, mussa il PDF il feedback da l'IA, sche l'IA dastga scriver feedbacks; ArtGrader
   na copiescha betg quel en tes feedback. Il PDF nota che la valitaziun è vegnida fatga cun il sustegn d'in'IA, e
   cun tge model. Ni il PDF ni la glista Excel na mussan, sch'ina valitaziun è terminada.
   Num ed autovalitaziun sa laschan er midar en la glista da notas. «✦ IA» sut in criteri en il chau da la glista da
   notas lascha valitar danovamain quest criteri da l'IA per tut las lavurs cun foto, cun ina nova motivaziun. Sche
   ti has gia fixà nivels per el, dumonda ArtGrader avant: ils nivels da l'IA remplazzan ils tes. In nivel tranter dus nivels è in punct en omaduas
   colurs, il nivel pli aut a sanestra, sco en il PDF; l'export Excel mussa omadus segns, per exempel ++/+. Per l'autovalitaziun exportar il fegl da valitaziun senza nivels e nota: in
   fegl vid, u in per lavur cun num e foto.

   ![Notas & export: resultats, glista da notas cun in segn per nivel e la calculaziun da la nota](docs/screenshots/rm/grades.webp)

ArtGrader exista per tudestg, franzos, talian, rumantsch (Rumantsch Grischun) ed englais (**simbol da lingua** sura a
dretga). La lingua vala er per ils fegls da valitaziun e per ils texts che l'IA scriva. Datas e cifras cumparan en il
format svizzer da la lingua respectiva. Las translaziuns franzosa, taliana e rumantscha èn fatgas a maschina e duessan
vegnir controlladas d'ina persuna da lingua materna.

Sut **Parameters → Design** datti quatter designs: «Atelier» cun colurs vivas sin palpiri alv, «Spray» cun
lingias nairas spraiadas sin betun grisch, «Marcaturs» cun violet, salmun, menta e
verd sco marcaturs pastel sin atschal sfruscha, e «Riso» cun rosa fluorescent e blau riso sin palpiri granulus, stampà
in pau spustà sco in stampa da scola. Il design mida l'apparientscha dad ArtGrader e dals fegls da valitaziun (PDF),
betg las valitaziuns u las notas.

Tut las endataziuns vegnan memorisadas automaticamain circa ina secunda suenter l'ultima midada. Mintga pass maina da
sura engiu; sutvart maina in buttun al proxim pass.

Suenter la fin dal semester (a partir dal 1. da favrer ed a partir dal 1. d'avust) regorda la pagina da partenza a
provas che cuntegnan anc fotos da lavurs da scolaras e scolars, e stizza las fotos cun in clic. Notas e valitaziuns
restan.

### Calculaziun da la nota

Surpassà = 6, Cuntanschì = 5, Parzialmain cuntanschì = 4, Betg cuntanschì = 3 puncts (adattabel), mintga criteri cun
ses pais. **Nota = puncts / maximum × 5 + 1**, arrundada a quarts da nota (u mesas notas/decims). La nota calculescha
il program, betg l'IA. Per mintga lavur po la nota er vegnir fixada a maun.

### Far nair

ArtGrader propona en l'incumbensa, en il fegl da valitaziun ed en il material d'instrucziun lieus per far nair. Nagut
na vegn fatg nair, avant che la persuna d'instrucziun conferma.

- **Atgna glista:** sut Parameters «Adina far nair» endatar ina giada la chasa da scola, il lieu, l'agen num e las
  inizialas.
- **Datas da contact:** adressas dad e-mail, numers da telefon ed adressas web reconuscha ArtGrader sez.
- **Controllar cun il model local:** sch'Ollama è installà cun in model local, tschertga quel ulteriurs nums e lieus,
  er sche Claude è tschernì per la valitaziun. Il text na banduna betg il computer per quai.

Las propostas valan per text. Paginas da PDF cuvra la persuna d'instrucziun a maun.

### Fotos cun il telefonin

Sut «Registrar lavurs» mussa «Fotografar cun il telefonin» in code QR. La camera dal telefonin al scanna, e lura s'avra
ina pagina dad ArtGrader, senza app e senza annunzia.

<p>
  <img src="docs/screenshots/rm/phone-panel.webp" alt="Sin il computer: code QR, dumber da fotos retschavidas e las lavurs ch'èn gia arrivadas" width="70%">
  <img src="docs/screenshots/rm/phone-page.webp" alt="Sin il telefonin: far ina foto, tscherner da las fotos, proxima lavur" width="24%">
</p>

- «Far ina foto» u «Tscherner da las fotos». Sch'ina lavur è finida: «Proxima lavur». Tut las fotos fin lura daventan
  ina lavur. Las fotos cumparan suenter paucas secundas sin il computer.
- «Terminar» sin il computer serra l'access. Suenter 30 minutas senza foto al serra ArtGrader sez.
- Quai funcziuna er per l'incumbensa, il material d'instrucziun ed il fegl da valitaziun: mintga foto daventa ina
  pagina, e l'emprima foto remplazza il document precedent. Las paginas sa laschan tagliar e far nair sco tar in PDF.
  Ed er per la glista da la classa, sch'i dat in model local: el legia ils nums, e la foto na vegn betg memorisada.
- Il telefonin ed il computer ston esser en il medem WLAN. En raits da scola na funcziuna quai savens betg: tscherts
  WLANs na collian betg ils apparats tranter els. A chasa u en l'atgna rait funcziuna quai per ordinari.
- **Windows** blocca colliaziuns entrantas, e sin blers computers na dumonda el gnanc. Perquai controllescha
  ArtGrader il firewall avant ch'el mussa il code QR. Sche la permissiun maunca, mussa el «Permetter»: Windows dumonda
  ina conferma sco administratur, lura permetta ina regla «ArtGrader» il program en raits privatas e publicas (blers
  WLANs da chasa valan en Windows sco publics). Sin laptops da scola senza dretgs d'administratur sto il servetsch
  d'informatica permetter quai.
- **Navigatur sin il telefonin:** tscherts navigaturs tramettan las paginas tras lur agen VPN, per exempel Edge cun
  «Rait segira». Lura na cuntanscha il telefonin betg ArtGrader. Sche la pagina na chargia betg, empruvar in auter
  navigatur (Chrome, Safari).
- **Mac:** il firewall è per ordinari deactivà. Sch'el è activà, dumonda macOS sez sch'ArtGrader dastga acceptar
  colliaziuns entrantas: «Permetter». Suenter in'actualisaziun po la dumonda vegnir puspè, perquai che la versiun per
  Mac n'è betg signada cun in Apple Developer ID. Sch'il Mac blocca tut las colliaziuns entrantas: Parameters dal
  sistem › Rait › Firewall › Opziuns.
- Il telefonin mussa «Betg segir», perquai che la colliaziun è locala e n'ha nagin certificat. Las fotos èn tuttina
  criptadas (ChaCha20-Poly1305). La clav stat en il code QR suenter il `#`; questa part na trametta il navigatur mai
  en la rait. Tgi che taidla en il WLAN na vesa ni fotos ni la clav. Tgi che po midar il traffic da datas, pudess midar
  la pagina sezza. Cun la clav pon ins mo agiuntar fotos a questa ina prova, betg leger insatge.
- Betg projectar il code QR a la paraid: tgi che al scanna, po agiuntar fotos uschè ditg che l'access è avert.
- Sin l'iPhone na van las fotos fatgas cun «Far ina foto» betg en la fototeca.

## Installaziun (senza enconuschientschas da programmaziun)

Il pli simpel è in cumond. El telechargia la versiun la pli nova, l'installescha per Voss conto d'utilisader senza
dretgs d'administratur ed avra ArtGrader.

- **Windows:** avrir PowerShell (menu da start → endatar «PowerShell»), encollar questa lingia e smatgar Enter.
  ArtGrader è lura en il menu da start e sa lascha allontanar sut Parameters → Apps.

  ```powershell
  irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
  ```

- **Mac:** avrir il Terminal (Programme → Dienstprogramme), encollar questa lingia e smatgar Enter. ArtGrader è lura
  sut «Programme» en l'ordinatur d'utilisader ed en il Dock.

  ```sh
  curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
  ```

U a maun cun la datoteca ZIP:

1. Sut [Releases](https://github.com/oliverchristen/ArtGrader/releases) telechargiar tar la versiun la pli nova
   survart la datoteca ZIP per tes sistem e la decumprimer:
   - Windows: `ArtGrader-win-x64.zip`
   - Mac cun chip dad Apple (M1/M2/M3/…): `ArtGrader-osx-arm64.zip`
   - Mac cun processur dad Intel: `ArtGrader-osx-x64.zip`
2. Aviar:
   - **Windows:** avant la decumpressiun cliccar cun la tasta dretga da la mieur sin la datoteca ZIP →
     *Eigenschaften* → sutvart marcar *Zulassen* → *OK*. Uschiglio cumpara a l'aviada «Der Computer wurde durch
     Windows geschützt», perquai che ArtGrader n'è betg signà. Lura far in clic dubel sin `ArtGrader.exe`. Sche
     l'avis cumpara tuttina: *Weitere Informationen* → *Trotzdem ausführen*. Sche quest buttun maunca (savens sin
     computers administrads da scolas u da firmas), sto il servetsch d'informatica permetter ArtGrader.
   - **Mac:** ina giada tippar `bash ` (cun in spazi) en il program «Terminal», trair la datoteca `install.sh` ord
     l'ordinatur decumprimì en la fanestra dal Terminal e smatgar Enter. Il script copiescha `ArtGrader.app` en
     «Programme» en l'ordinatur da l'utilisader, al permetta per macOS, al metta en il Dock e l'avia. Cun dretgs
     d'administratur metta el ultra da quai ina colliaziun en las «Programme» generalas; senza mancan quella
     colliaziun, ed ArtGrader è mo en las «Programme» da l'ordinatur da l'utilisader. Là po ArtGrader adina
     s'actualisar sez. Suenter quai s'avia ArtGrader cun in clic en il Dock u cun in clic dubel sin `ArtGrader.app`.
3. Il navigatur s'avra cun http://localhost:5080. Nagina autra fanestra na cumpara. In segund clic dubel avra
   ArtGrader en il navigatur, er sch'el funcziuna gia.
4. **Terminar:** en ArtGrader sisum a dretga ⏻. Sch'i n'è avert durant 30 minutas nagin tab dad ArtGrader e sch'i na
   cursa nagina valitaziun, terminescha ArtGrader sez.
5. Sut **Parameters** tscherner Claude u in model local (guarda sutvart). Per Claude endatar ina clav API.

Er administraturs da pachets pon far ils pass 1 e 2. Sin Windows cun winget, che fa part da Windows 10 ed 11 (en
PowerShell u en il Terminal):

```powershell
winget install OliverChristen.ArtGrader
```

Lura avra il cumond `artgrader` ArtGrader. winget na fa nagina endataziun en il menu da start.

Sin il Mac cun Homebrew, sch'el è installà (en il program «Terminal»):

```sh
brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
brew install --cask artgrader
```

### Actualisar

A l'aviada e lura mintga ura dumonda ArtGrader GitHub, sch'i dat ina nova versiun. Sch'i dat ina, cumpara survart in
avis:

- **Actualisar ussa** telechargia la versiun adattada per Windows u Mac (chip dad Apple u Intel), controllescha la
  datoteca, remplazza ArtGrader e l'avia da nov. Il tab avert chargia lura sez da nov.
- **Pli tard** zuppenta l'avis fin a la proxima aviada. Sch'i cumpara avant ina versiun anc pli nova, mussa ArtGrader
  puspè l'avis.
- **Sursiglir questa versiun** zuppenta l'avis, fin ch'i cumpara ina versiun anc pli nova.

Sut **Parameters → Actualisaziuns** tschertga *Tschertgar actualisaziuns* da tut temp ina nova versiun, er ina che è
vegnida sursiglida. Là sa lascha deactivar la controlla automatica. A GitHub na van nagins nums, fotos u notas, mo il
numer da versiun dad ArtGrader.

Mo la datoteca ZIP ord ils releases s'actualisescha sezza. In agen build (per exempel ord l'ambient da svilup) mussa
la nova versiun, ma na porscha ni ina actualisaziun ni ina telechargiada: lura construir da nov suenter `git pull` u
installar il release.

Sch'ArtGrader na dastga betg midar ses ordinatur (per exempel sut «Programme» sin in computer administrà), porscha
l'avis empè la telechargiada. Lura actualisar a maun: terminar ArtGrader (⏻ sisum a dretga) ed installar la nova
versiun sco survart – sin il Mac puspè cun `install.sh`, che terminescha sez ina versiun che funcziuna. Provas, fotos,
notas e la clav API èn en l'ordinatur da datas e restan, sco er ils models locals dad Ollama. Las midadas necessarias
en la banca da datas fa ArtGrader sez a l'emprima aviada. Copiar avant l'ordinatur da datas na donnegia mai.

### Claude (cloud) e custs

ArtGrader dovra ina clav API da la Claude Developer Platform (platform.claude.com → API Keys). L'utilisaziun vegn
quintada là tenor il consum; in abunament da Claude (Pro, Max) na vala betg per quai. Cun Claude Opus 5.5 e la
profunditad «Aut» custa ina lavur circa 7–10 raps. En ils parameters po ins tscherner il pli bunmartgà Claude
Sonnet 5.5.

Pass per pass, cun in exempel dals custs per ina classa: [docs/api-key.rm.md](docs/api-key.rm.md). Per empruvar ArtGrader senza clav, clicca sin la pagina da partenza sin **Empruvar la prova da demonstraziun**.

### Model local empè dal cloud (Ollama)

Sut **Parameters → Local (Ollama)** valitescha in model sin l'agen computer las lavurs. Lura na banduna nagut il
computer, e n'i na dat nagins custs. En cumpensaziun è el pli plaun e main precis.

1. Installar ed aviar [Ollama](https://ollama.com/download).
2. En ArtGrader tscherner sut Parameters «Local (Ollama)» e telechargiar in model. Recumandà è `gemma4:31b` (20 GB, a
   partir da 32 GB memoria da lavur) en il modus «Rapid». Var quatter giadas pli svelt, ma main datiers da Claude, è
   `gemma4:26b` (19 GB). Auters models da maletgs sa laschan chargiar en il
   terminal cun `ollama pull <name>`.
3. Tscherner il model. Ils parameters vegnan memorisads automaticamain.

![Parameters: Claude u local, sutvart ils models locals cun temp per lavur e memoria necessaria](docs/screenshots/rm/ai-choice.webp)

Ils models vegnan telechargiads mo cun in clic e restan en l'ordinatur dad Ollama. Las lavurs vegnan valitadas ina
suenter l'autra. Paginas da PDF van sco maletgs al model. Models da cloud dad Ollama (nums cun `cloud`) zuppenta
ArtGrader e n'als dovra mai, perquai ch'els quintan sin servers externs.

### Protecziun da datas

- Actualisaziuns: a l'aviada e lura mintga ura dumonda ArtGrader `api.github.com` suenter la versiun la pli nova (sa
  lascha deactivar sut Parameters → Actualisaziuns). La dumonda cuntegna mo il numer da versiun dad ArtGrader.
- Las datas vegnan memorisadas localmain: Windows `%LOCALAPPDATA%\ArtGrader`, macOS
  `~/Library/Application Support/ArtGrader`. En il sutordinatur `logs` èn protocols dals ultims 14 dis, per il cas
  che insatge na funcziuna betg.
- Cun Claude van mo l'incumbensa, il material d'instrucziun, ils criteris e las fotos tar Anthropic – **nagins nums**
  e nagins nums da datotecas. Las fotos vegnan memorisadas da nov, uschia crodan las metadatas (camera, lieu, data)
  davent. Cun il model local na banduna nagut il computer.
- Cuvrir nums u signaturas sin las ovras (u laschar signar las scolaras ed ils scolars sin il dies), e far nair en ils
  documents las indicaziuns sin la scola.
- La clav API vegn memorisada criptada. La clav per quai è liada al conto d'utilisader (Windows: conto d'utilisader,
  macOS: Schlüsselbund/Keychain). Ina copia da l'ordinatur da datas na revelescha betg la clav API; sin in nov
  computer sto ella vegnir endatada da nov.
- La glista da la classa resta sin il computer e na va mai a l'IA. Mo il model local (Ollama) legia ina foto da la
  glista; senza model local pon ils nums mo vegnir tippads u encollads.
- Fotos dal telefonin van mo tras il WLAN local, betg tras l'internet, e vegnan criptadas sin la via. Guarda «Fotos
  cun il telefonin».
- La banca da datas e las fotos n'èn betg criptadas separadamain. Criptar il computer cun BitLocker (Windows) u
  FileVault (macOS).
- Basa en il chantun Solothurn:
  [Handreichung zu KI-Anwendungen](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Schulbetrieb_und_Unterricht/Informatische_Bildung/Handreichung_KI-Anwendungen_und_Kriterienkatalog/Handreichung_KI-Anwendungen.pdf)
  (chapitel 4.4: IA sco sustegn tar la valitaziun) e
  [Merkblatt Datenschutz](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Rechtsetzende_Erlasse/Merkblatt_Datenschutz_VSA_August_2019.pdf)
  dal Volksschulamt. Sclerir l'utilisaziun cun la direcziun da scola.

### Limitas

- L'IA vesa mo la foto. Process, skizzas e cumportament da lavur valitescha la persuna d'instrucziun.
- Far las fotos uschè dretgas, bain illuminadas ed emplenind il format sco pussaivel; detagls sco fotos supplementaras.
- Sin Macs cun processur Intel na vegnan fotos HEIC (iPhone) betg acceptadas, sch'ellas vegnan tratgas en la
  fanestra (parameter da la camera «Maximale Kompatibilität» u exportar sco JPEG). Cun «Fotografar cun il telefonin»
  converta l'iPhone sez las fotos en JPEG.
- PDFs cun scrittiras betg integradas cumparan sco paginas vidas. Exports da Word e PowerPoint èn en urden; quai che
  ArtGrader mussa, vesa er l'IA.
- Las propostas èn in agid. Duas valitaziuns da la medema lavur pon divergiar per in nivel.

## Licenza e responsabladad

ArtGrader è gratuit ed il code da funtauna è avert. El stat sut la
[GNU Affero General Public License 3.0](LICENSE) (AGPL-3.0): tuts dastgan utilisar, midar e dar vinavant
ArtGrader, er per intents commerzials. Tgi che dat vinavant ina versiun midada u la metta a disposiziun ad auters via
ina rait, sto dar ad els er il code da funtauna da questa versiun sut la medema licenza. Las versiuns fin a 0.20.3
stevan sut la PolyForm Noncommercial License 1.0.0.

Copyright © 2026 Oliver Christen

ArtGrader vegn purschì uschia sco ch'el è, senza garanzia e senza responsabladad, uschè lunsch che la lescha permetta
quai. Quai vala er per la protecziun da datas: la scola e la persuna d'instrucziun decidan sezzas, sch'ellas
utiliseschan ArtGrader e co, ed èn responsablas ch'ellas observan qua tras las prescripziuns da protecziun da datas
(guarda la survista per la direcziun da scola en ArtGrader sut **Parameters → Protecziun da datas**). Las propostas da
l'IA pon esser fallidas; la valitaziun resta l'incumbensa da la persuna d'instrucziun.

<!-- developers: the part below is in English only. The translations link here. -->

## Per sviluppaders

Questa part exista mo per englais: [For developers](README.md#for-developers).
