[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · **Italiano** · [Rumantsch](README.rm.md)

*Questa traduzione è stata fatta automaticamente; le correzioni sono benvenute.*

# ArtGrader

Uno strumento locale per docenti di arti visive: in base alla griglia di valutazione, un'IA propone una valutazione per
lavori degli allievi fotografati. Il/la docente controlla ogni proposta, la corregge e decide la nota. L'IA è pensata
come seconda opinione, perché la valutazione diventi più oggettiva.

Come IA si usa Claude di Anthropic (cloud) oppure un modello sul tuo computer (Ollama). Funziona su **Windows** e
**macOS** (Intel e Apple Silicon). Tutti i dati restano sul tuo computer.

![Controllare un lavoro: a sinistra la foto, a destra le proposte dell'IA per ogni criterio con la motivazione](docs/screenshots/it/review.webp)

<sub>Tutte le immagini di questo README: disegni di esempio creati con un programma, non veri lavori di allievi. Le
proposte vengono da Claude Opus 5.5.</sub>

**Fatto per la scuola dell'obbligo svizzera.** ArtGrader parte dal livello secondario I secondo il Piano di studio
ticinese, il Lehrplan 21 o il Plan d'études romand, da
note da 1 a 6 (nota = punti ÷ massimo × 5 + 1), da semestri che iniziano il 1° agosto e il 1° febbraio e dalle regole
sulla protezione dei dati del Volksschulamt Solothurn. Anche le istruzioni all'IA seguono queste regole. Per altri
paesi, cantoni, livelli scolastici o sistemi di note, ArtGrader quindi può non andare bene senza modifiche.

Per la direzione scolastica: una panoramica descrive senza termini tecnici quali dati vanno dove, perché decide il/la
docente e che cosa la scuola dovrebbe chiarire. Si apre in ArtGrader in
**Impostazioni → Protezione dei dati → Panoramica per la direzione scolastica**. È anche sul [sito web](https://oliverchristen.github.io/ArtGrader/),
perché la direzione scolastica e i responsabili ICT la possano leggere senza ArtGrader.

## Come funziona

1. **Crea prova** – titolo, classe, data. Nella pagina iniziale, ⋮ su una prova la duplica, o la elimina dopo
   una conferma. La copia riceve il compito, i documenti, i criteri, l'elenco della classe e le impostazioni; se
   vuoi, anche le foto e i nomi dei lavori, che vengono poi valutati di nuovo.
2. **Consegna e criteri**
   - Carica il foglio della consegna (Word, PowerPoint, PDF o testo) oppure scrivilo. Se vuoi, aggiungi il materiale
     didattico, per esempio la presentazione PowerPoint sul tema; così l'IA sa che cosa è stato trattato. Finché è
     vuoto, compare come una sola riga «Aggiungi: Materiale didattico», così il passo porta direttamente ai criteri.
   - ArtGrader mostra ogni documento come lo legge l'IA. Tutto ciò che rimanda alla scuola (sede scolastica, località,
     nomi di docenti, logo) si può togliere: cancellalo nel testo, ritaglia le pagine PDF o coprile con delle barre.
     ArtGrader propone dei punti, vedi «Oscurare» qui sotto.
   - Finché non ci sono ancora criteri di valutazione, ci sono tre modi per iniziare:
     - **Criteri dall'IA:** l'IA propone criteri adatti alla consegna. Con il modello locale parte da sola appena c'è
       una consegna come file o foto. Con Claude, un clic avvia l'IA dopo che hai controllato e oscurato la
       consegna.
     - **Carica la griglia di valutazione:** la griglia si apre direttamente sui criteri. Controllala e oscurala, poi
       «Estrai criteri». L'IA riprende categorie e criteri.
     - **Inserire da sé:** inizia con una categoria vuota.

     I criteri che non si vedono su una foto (per esempio «Processo e impegno») sono segnati «solo docente». Per ogni
     criterio l'IA indica la competenza corrispondente del piano di studio scelto nelle impostazioni: **Piano di
     studio** ticinese (Educazione visiva ed Educazione alle arti plastiche, per esempio «EV.III.G4»), **Lehrplan 21**
     (Bildnerisches Gestalten, per esempio «BG.2.B.1 Bildnerische Grundelemente») o **Plan d'études romand** (Arts
     visuels, per esempio «A 33 AV»). Senza una scelta, il piano di studio segue la lingua dell'app. L'IA sceglie solo
     tra le competenze del piano di studio e non può inventare un codice. Un clic sulla competenza la spiega con
     parole nostre e porta al testo ufficiale (ArtGrader non può riprendere i testi dei piani di studio). Tutto si può cambiare: formulazione, ordine, peso, competenza. Se
     il materiale didattico arriva dopo i criteri dell'IA, ArtGrader propone di farli suggerire di nuovo. Se sostituisci
     i criteri (con l'IA o con una griglia di valutazione), ArtGrader, dopo un avviso, azzera tutte le valutazioni
     della prova: livelli, commenti e note appartengono ai vecchi criteri. Foto e nomi restano. Se cambi a mano
     singoli criteri, le valutazioni restano.
   - «Solo in locale – niente nel cloud» fa in modo che niente di questa prova vada nel cloud. Se nelle impostazioni è scelto un
     modello locale, tutto resta comunque in locale; ArtGrader allora lo indica soltanto e propone di tenere la prova
     in locale anche dopo un passaggio successivo a Claude.

   ![Criteri dalla griglia di valutazione, ognuno con «L'IA propone» o «solo docente» e un peso](docs/screenshots/it/criteria.webp)
3. **Aggiungi lavori** – trascina dentro le foto. Ogni foto diventa un lavoro con un nome casuale come «Volpe Indaco»;
   i nomi veri li inserisci tu, e restano sul computer. Più foto di un lavoro si possono unire, e singole foto si
   possono di nuovo separare come lavoro a sé. Un nome o una firma sul lavoro si possono coprire con una barra, e la
   foto si può ritagliare; l'IA vede solo la foto modificata. Con «Fotografa con il telefono» le foto vanno
   direttamente dal telefono nella prova, vedi «Foto con il telefono». Se vuoi, un **elenco della classe**: scrivi i
   nomi, incollali da Excel o fai leggere una foto dell'elenco. La foto la legge solo il modello locale, anche se per
   la valutazione è scelto Claude; la foto non viene salvata. Quando dai un nome ai lavori, ArtGrader propone i nomi
   che non hanno ancora un lavoro.

   ![Aggiungere lavori: trascinare dentro le foto, ogni lavoro riceve un nome casuale](docs/screenshots/it/capture.webp)
4. **Valuta lavori** – con «Valuta … lavori» l'IA propone per ogni criterio un livello con una motivazione (Claude:
   circa 30–60 s per lavoro, tre alla volta). Poi controlla ogni lavoro: foto a sinistra, criteri a destra. Tutto ciò
   che viene dall'IA è segnato in blu con «✦ IA», riempito di colore = vale. Un clic sostituisce la proposta. Se un lavoro sta tra due livelli, clicca il pulsante stretto tra di essi: conta i punti a metà dei due livelli. Anche l’IA propone un livello intermedio quando nessuno dei due livelli è adatto. Con **Valutare senza IA** (un interruttore alla creazione della prova e al passo 1) l'IA non valuta i lavori: imposti tu ogni livello, e l'IA legge solo dati come criteri ed elenchi della classe; dove gira lo stabilisci al passo 1 sotto «IA». Con **Non generare il feedback con l'IA** (un interruttore al passo 1) l'IA propone solo i livelli e non scrive feedback: lo scrivi tu e puoi sempre modificarlo. Senza IA questo interruttore è sempre attivo. Sotto «Autovalutazione» inserisci il voto che l'allievo si dà; non conta mai per il voto. Le
   valutazioni incerte sono segnate in giallo. Il pulsante principale dice cosa fa: «Accetta 5 livelli dell'IA e avanti» conclude il lavoro e accetta così ogni
   livello dell'IA che non hai modificato, poi passa al prossimo lavoro aperto; finché un criterio è aperto si
   chiama «Valuta il criterio aperto» e porta lì. Tasti: 1–4 impostano il livello, ↑ ↓ scelgono il criterio, ← →
   il lavoro, Invio conclude. Le motivazioni lunghe dell'IA sono ridotte a due righe. Sotto la proposta
   c'è scritto quale modello l'ha fatta e se era Claude (cloud) o un modello locale. Se i lavori di una prova sono
   stati valutati da modelli diversi, ArtGrader avvisa durante la valutazione, e nelle note; per note
   confrontabili, valuta di nuovo i lavori con un solo modello. Se Claude è sovraccarico, Anthropic può rispondere con
   un altro modello Claude; anche questo lo mostra l'avviso.
5. **Note ed esportazione** – risultati, distribuzione ed elenco delle note con tutti i criteri. Ogni livello ha un
   colore e un segno (++, +, −, −−), così si riconosce anche senza vedere i colori. Sotto, il calcolo delle note: punti
   per livello e arrotondamento; ogni modifica vale subito per tutte le note. Esportazione: elenco delle note in Excel,
   griglie di valutazione in PDF con una foto del lavoro, nota e feedback (una per una o per tutta la classe). Se non
   hai scritto un feedback, il PDF mostra quello dell'IA, se l'IA può scrivere feedback; ArtGrader non lo copia nel
   tuo feedback. Il PDF indica che la valutazione è stata fatta con il supporto dell'IA, e con quale modello. Né il
   PDF né l'elenco Excel indicano se una valutazione è conclusa.
   Nome e autovalutazione si possono cambiare anche nell'elenco delle note. «✦ IA» sotto un criterio nell'intestazione
   dell'elenco delle note fa valutare di nuovo dall'IA questo criterio per tutti i lavori con foto, con una nuova
   motivazione. Se hai già impostato dei livelli per esso, ArtGrader chiede prima: i livelli dell'IA sostituiscono
   i tuoi. Un livello tra due livelli è un punto nei due
   colori, il livello superiore a sinistra, come nel PDF; l'esportazione Excel mostra i due segni, per esempio ++/+. Per l'autovalutazione esporta la griglia senza livelli né
   voto: una griglia vuota, o una per lavoro con nome e foto.

   ![Note ed esportazione: risultati, elenco delle note con un segno per livello e il calcolo delle note](docs/screenshots/it/grades.webp)

ArtGrader è disponibile in tedesco, francese, italiano, romancio (Rumantsch Grischun) e inglese (**icona della lingua**
in alto a destra). La lingua vale anche per le griglie di valutazione e per i testi che scrive l'IA. Date e numeri
compaiono nel formato svizzero di ogni lingua. Le traduzioni in francese, italiano e romancio sono fatte automaticamente
e dovrebbero essere controllate da una persona di madrelingua.

In **Impostazioni → Tema** ci sono quattro temi: «Atelier» con colori forti su carta bianca, «Spray» con
linee nere a spray su cemento grigio, «Marcatori» con viola, salmone, menta e verde
come marcatori pastello su acciaio spazzolato, e «Riso» con rosa fluo e blu riso su carta granulosa, stampati un po'
fuori registro come una stampa scolastica. Il tema cambia l'aspetto di ArtGrader e delle griglie di valutazione (PDF),
non le valutazioni né le note.

Tutto ciò che inserisci viene salvato automaticamente circa un secondo dopo l'ultima modifica. Ogni passo va
dall'alto verso il basso; in fondo, un pulsante porta al passo successivo.

Dopo la fine del semestre (dal 1° febbraio e dal 1° agosto) la pagina iniziale ti ricorda le prove che contengono
ancora foto di lavori degli allievi, e cancella le foto con un clic. Note e valutazioni restano.

### Calcolo delle note

Superato = 6, Raggiunto = 5, Parzialmente = 4, Non raggiunto = 3 punti (modificabili), ogni criterio con il suo peso.
**Nota = punti / massimo × 5 + 1**, arrotondata ai quarti di nota (oppure a mezze note/decimi). La nota la calcola il
programma, non l'IA. Per ogni lavoro si può anche mettere una nota a mano.

### Oscurare

ArtGrader propone dei punti da oscurare nella consegna, nella griglia di valutazione e nel materiale didattico. Non
viene oscurato niente finché non confermi.

- **Lista propria:** nelle Impostazioni, alla voce «Oscura sempre», inserisci una volta la sede scolastica, la
  località, il tuo nome e la tua sigla.
- **Dati di contatto:** ArtGrader riconosce da solo indirizzi e-mail, numeri di telefono e indirizzi web.
- **Controllo con il modello locale:** se Ollama è installato con un modello locale, questo cerca altri nomi e luoghi,
  anche se per la valutazione è scelto Claude. Per questo il testo non lascia il computer.

Le proposte valgono per il testo. Le pagine PDF le copri tu a mano.

### Foto con il telefono

In «Aggiungi lavori», «Fotografa con il telefono» mostra un codice QR. La fotocamera del telefono lo scansiona, e si
apre una pagina di ArtGrader, senza app e senza login.

<p>
  <img src="docs/screenshots/it/phone-panel.webp" alt="Sul computer: codice QR, numero di foto ricevute e i lavori già arrivati" width="70%">
  <img src="docs/screenshots/it/phone-page.webp" alt="Sul telefono: scattare una foto, scegliere dalle foto, lavoro successivo" width="24%">
</p>

- «Scatta foto» o «Scegli dalle foto». Quando un lavoro è completo: «Lavoro successivo». Tutte le foto fino a quel
  momento diventano un lavoro. Le foto compaiono sul computer dopo pochi secondi.
- «Termina» sul computer chiude l'accesso. Dopo 30 minuti senza foto, ArtGrader lo chiude da solo.
- Funziona anche per la consegna, il materiale didattico e la griglia di valutazione: ogni foto diventa una pagina, e
  la prima foto sostituisce il documento precedente. Le pagine si possono ritagliare e oscurare come in un PDF. E per
  l'elenco della classe, se c'è un modello locale: legge i nomi, e la foto non viene salvata.
- Telefono e computer devono essere nella stessa rete Wi-Fi. Nelle reti scolastiche spesso non funziona: alcune reti
  Wi-Fi non collegano i dispositivi tra loro. A casa o nella tua rete di solito funziona.
- **Windows** blocca le connessioni in entrata, e su molti computer non lo chiede nemmeno. ArtGrader quindi controlla
  il firewall prima di mostrare il codice QR. Se manca il permesso, mostra «Consenti»: Windows chiede una conferma
  come amministratore, poi una regola «ArtGrader» consente il programma nelle reti private e pubbliche (molte reti
  Wi-Fi di casa valgono come pubbliche in Windows). Sui portatili della scuola senza diritti di amministratore, deve
  consentirlo il supporto informatico.
- **Browser sul telefono:** alcuni browser mandano le pagine attraverso la loro VPN, per esempio Edge con «Rete
  sicura». Allora il telefono non raggiunge ArtGrader. Se la pagina non si carica, prova un altro browser (Chrome,
  Safari).
- **Mac:** di solito il firewall è spento. Se è acceso, macOS stesso chiede se ArtGrader può accettare connessioni in
  entrata: «Consenti». Dopo un aggiornamento la domanda può tornare, perché la versione per Mac non è firmata con un
  Apple Developer ID. Se il Mac blocca tutte le connessioni in entrata: Impostazioni di Sistema › Rete › Firewall ›
  Opzioni.
- Il telefono mostra «Non sicuro», perché la connessione è locale e non ha un certificato. Le foto sono comunque
  cifrate (ChaCha20-Poly1305). La chiave è nel codice QR dopo il `#`; questa parte il browser non la manda mai in rete.
  Chi ascolta nella rete Wi-Fi non vede né le foto né la chiave. Chi può modificare il traffico potrebbe modificare la
  pagina stessa. Con la chiave si possono solo aggiungere foto a questa sola prova, non leggere niente.
- Non proiettare il codice QR sulla parete: chiunque lo scansiona può aggiungere foto finché l'accesso è aperto.
- Sull'iPhone, le foto fatte con «Scatta foto» non finiscono nella libreria foto.

## Installazione (senza conoscenze di programmazione)

Il modo più semplice è un comando. Scarica la versione più recente, la installa per il tuo account utente senza
diritti di amministratore e avvia ArtGrader.

- **Windows:** apri PowerShell (menu Start → digita «PowerShell»), incolla questa riga e premi Invio. ArtGrader è poi
  nel menu Start e si può rimuovere in Impostazioni → App.

  ```powershell
  irm https://oliverchristen.github.io/ArtGrader/install.ps1 | iex
  ```

- **Mac:** apri il Terminale (Applicazioni → Utility), incolla questa riga e premi Invio. ArtGrader è poi in
  «Applicazioni» nella tua cartella Inizio e nel Dock.

  ```sh
  curl -fsSL https://oliverchristen.github.io/ArtGrader/install.sh | bash
  ```

Oppure a mano con il file ZIP:

1. In [Releases](https://github.com/oliverchristen/ArtGrader/releases), scarica dalla versione in alto, la più
   recente, il file ZIP per il tuo sistema e decomprimilo:
   - Windows: `ArtGrader-win-x64.zip`
   - Mac con chip Apple (M1/M2/M3/…): `ArtGrader-osx-arm64.zip`
   - Mac con processore Intel: `ArtGrader-osx-x64.zip`
2. Avvio:
   - **Windows:** prima di decomprimere, clic destro sul file ZIP → *Proprietà* → in basso spunta *Annulla blocco* →
     *OK*. Altrimenti all'avvio compare «PC protetto da Windows», perché ArtGrader non è firmato. Poi doppio clic su
     `ArtGrader.exe`. Se il messaggio compare lo stesso: *Ulteriori informazioni* → *Esegui comunque*. Se questo
     pulsante manca (spesso sui computer gestiti di scuole o aziende), deve consentire ArtGrader il supporto
     informatico.
   - **Mac:** una volta sola, nel programma «Terminale» scrivi `bash ` (con uno spazio), trascina il file `install.sh`
     dalla cartella decompressa nella finestra del Terminale e premi Invio. Lo script copia `ArtGrader.app` in
     «Applicazioni» nella cartella utente, lo sblocca per macOS, lo mette nel Dock e lo avvia. Con i diritti di
     amministratore mette anche un collegamento nelle «Applicazioni» generali; senza, questo collegamento manca, e
     ArtGrader è solo nelle «Applicazioni» della cartella utente. Lì ArtGrader può sempre aggiornarsi da solo. Dopo,
     ArtGrader si avvia con un clic nel Dock o con un doppio clic su `ArtGrader.app`.
3. Il browser si apre con http://localhost:5080. Non compare nessun'altra finestra. Un secondo doppio clic apre
   ArtGrader nel browser, anche se è già in esecuzione.
4. **Chiudere:** in ArtGrader, ⏻ in alto a destra. Se per 30 minuti non è aperta nessuna scheda di ArtGrader e non è
   in corso nessuna valutazione, ArtGrader si chiude da solo.
5. In **Impostazioni**, scegli Claude o un modello locale (vedi sotto). Per Claude, inserisci una chiave API.

Anche i gestori di pacchetti possono fare i passi 1 e 2. Su Windows con winget, integrato in Windows 10 e 11 (in
PowerShell o nel Terminale):

```powershell
winget install OliverChristen.ArtGrader
```

Poi il comando `artgrader` avvia ArtGrader. winget non crea una voce nel menu Start.

Sul Mac con Homebrew, se è installato (nel programma «Terminale»):

```sh
brew tap oliverchristen/artgrader https://github.com/oliverchristen/ArtGrader
brew install --cask artgrader
```

### Aggiornare

All'avvio e poi ogni ora, ArtGrader chiede a GitHub se c'è una nuova versione. Se c'è, in alto compare un avviso:

- **Aggiorna ora** scarica la versione adatta per Windows o Mac (chip Apple o Intel), controlla il file, sostituisce
  ArtGrader e lo riavvia. La scheda aperta poi si ricarica da sola.
- **Più tardi** nasconde l'avviso fino al prossimo avvio. Se prima compare una versione ancora più recente, ArtGrader
  mostra di nuovo l'avviso.
- **Salta questa versione** nasconde l'avviso finché non compare una versione ancora più recente.

In **Impostazioni → Aggiornamenti**, *Cerca aggiornamenti* cerca in ogni momento una nuova versione, anche una
saltata. Lì si può spegnere il controllo automatico. A GitHub non vanno nomi, foto o note, solo il numero di versione
di ArtGrader.

Si aggiorna da solo solo il file ZIP delle release. Una build propria (per esempio dall'ambiente di sviluppo) mostra
la nuova versione, ma non offre né l'aggiornamento né il download: in quel caso rifai la build dopo `git pull` o
installa la release.

Se ArtGrader non può modificare la sua cartella (per esempio in «Applicazioni» su un computer gestito), l'avviso offre
invece il download. Allora aggiorna a mano: chiudi ArtGrader (⏻ in alto a destra) e installa la nuova versione come
sopra – sul Mac di nuovo con `install.sh`, che chiude da solo una versione in esecuzione. Prove, foto, note e la chiave
API sono nella cartella dei dati e restano, come anche i modelli locali di Ollama. Le modifiche necessarie al database
ArtGrader le fa da solo al primo avvio. Copiare prima la cartella dei dati non fa mai male.

### Claude (cloud) e costi

ArtGrader ha bisogno di una chiave API della Claude Developer Platform (platform.claude.com → API Keys). L'uso viene
fatturato lì in base al consumo; un abbonamento Claude (Pro, Max) non lo copre. Con Claude Opus 5.5 e accuratezza
«Alta», un lavoro costa circa 7–10 centesimi. Nelle impostazioni si può scegliere il più economico Claude Sonnet 5.5.

Passo per passo, con un esempio dei costi per una classe: [docs/api-key.it.md](docs/api-key.it.md). Per provare ArtGrader senza chiave, clicca su **Prova la prova dimostrativa** nella pagina iniziale.

### Modello locale invece del cloud (Ollama)

In **Impostazioni → Locale (Ollama)** un modello sul tuo computer valuta i lavori. Allora niente lascia il computer, e
non ci sono costi. In cambio è più lento e meno preciso.

1. Installa e avvia [Ollama](https://ollama.com/download).
2. In ArtGrader, nelle Impostazioni scegli «Locale (Ollama)» e scarica un modello. È consigliato `gemma4:31b` (20 GB,
   da 32 GB di memoria) in modalità «Veloce». Circa quattro volte più veloce, ma meno vicino a Claude, è `gemma4:26b`
   (19 GB). Altri modelli per immagini si possono caricare nel terminale
   con `ollama pull <name>`.
3. Scegli il modello. Le impostazioni vengono salvate automaticamente.

![Impostazioni: Claude o locale, sotto i modelli locali con il tempo per lavoro e la memoria necessaria](docs/screenshots/it/ai-choice.webp)

I modelli vengono scaricati solo con un clic e restano nella cartella di Ollama. I lavori vengono valutati uno dopo
l'altro. Le pagine PDF vanno al modello come immagini. ArtGrader nasconde i modelli cloud di Ollama (nomi con
`cloud`) e non li usa mai, perché girano su server di altri.

### Protezione dei dati

- Aggiornamenti: all'avvio e poi ogni ora, ArtGrader chiede a `api.github.com` la versione più recente (si può
  spegnere in Impostazioni → Aggiornamenti). La richiesta contiene solo il numero di versione di ArtGrader.
- I dati vengono salvati in locale: Windows `%LOCALAPPDATA%\ArtGrader`, macOS
  `~/Library/Application Support/ArtGrader`. La sottocartella `logs` contiene i log degli ultimi 14 giorni, nel caso
  qualcosa non funzioni.
- Con Claude vanno ad Anthropic solo consegna, materiale didattico, criteri e foto – **nessun nome** e nessun nome di
  file. Le foto vengono salvate di nuovo, così i metadati (fotocamera, luogo, data) spariscono. Con il modello locale
  niente lascia il computer.
- Copri nomi o firme sui lavori (oppure fai firmare gli allievi sul retro), e oscura i riferimenti alla scuola nei
  documenti.
- La chiave API viene salvata cifrata. La chiave per cifrarla è legata all'account utente (Windows: account utente,
  macOS: portachiavi). Una copia della cartella dei dati non rivela la chiave API; su un nuovo computer va inserita di
  nuovo.
- L'elenco della classe resta sul computer e non va mai all'IA. Una foto dell'elenco la legge solo il modello locale
  (Ollama); senza modello locale i nomi si possono solo scrivere o incollare.
- Le foto dal telefono passano solo per la rete Wi-Fi locale, non per internet, e lungo il percorso sono cifrate. Vedi
  «Foto con il telefono».
- Il database e le foto non sono cifrati a parte. Cifra il computer con BitLocker (Windows) o FileVault (macOS).
- Basi nel Canton Soletta:
  [Handreichung zu KI-Anwendungen](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Schulbetrieb_und_Unterricht/Informatische_Bildung/Handreichung_KI-Anwendungen_und_Kriterienkatalog/Handreichung_KI-Anwendungen.pdf)
  (capitolo 4.4: l'IA come supporto nella valutazione) e
  [Merkblatt Datenschutz](https://so.ch/fileadmin/internet/dbk/dbk-vsa/Rechtsetzende_Erlasse/Merkblatt_Datenschutz_VSA_August_2019.pdf)
  del Volksschulamt. Chiarisci l'uso con la direzione scolastica.

### Limiti

- L'IA vede solo la foto. Il processo, gli schizzi e l'atteggiamento di lavoro li valuta il/la docente.
- Scatta le foto il più possibile diritte, ben illuminate e a tutto formato; i dettagli come foto aggiuntive.
- Sui Mac con processore Intel, le foto HEIC (iPhone) non vengono accettate quando le trascini dentro (impostazione
  della fotocamera «Più compatibile», oppure esportale come JPEG). Con «Fotografa con il telefono» l'iPhone le converte
  da solo in JPEG.
- I PDF con caratteri non incorporati compaiono come pagine vuote. Le esportazioni da Word e PowerPoint vanno bene;
  ciò che ArtGrader mostra è ciò che vede l'IA.
- Le proposte sono un aiuto. Due valutazioni dello stesso lavoro possono differire di un livello.

## Licenza e responsabilità

ArtGrader è gratuito e il suo codice sorgente è aperto. È sotto la
[GNU Affero General Public License 3.0](LICENSE) (AGPL-3.0): tutti possono usare, modificare e passare ad altri
ArtGrader, anche per scopi commerciali. Chi passa ad altri una versione modificata o la mette a disposizione di altri
tramite una rete deve fornire anche il codice sorgente di questa versione con la stessa licenza. Le versioni fino alla
0.20.3 erano sotto la PolyForm Noncommercial License 1.0.0.

Copyright © 2026 Oliver Christen

ArtGrader è offerto così com'è, senza garanzia e senza responsabilità, nella misura consentita dalla legge. Questo vale
anche per la protezione dei dati: la scuola e il/la docente decidono da soli se e come usare ArtGrader, e sono
responsabili di rispettare le regole sulla protezione dei dati quando lo fanno (vedi la panoramica per la direzione
scolastica in ArtGrader in **Impostazioni → Protezione dei dati**). Le proposte dell'IA possono essere sbagliate; la
valutazione resta compito del/della docente.

<!-- developers: the part below is in English only. The translations link here. -->

## Per sviluppatori

Questa parte esiste solo in inglese: [For developers](README.md#for-developers).
