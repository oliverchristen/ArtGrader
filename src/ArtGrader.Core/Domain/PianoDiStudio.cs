namespace ArtGrader.Core.Domain;

/// <summary>
/// The goals (traguardi di competenza) of the Ticino curriculum at the end of cycle 3, scuola media, in Educazione
/// visiva (EV) and Educazione alle arti plastiche (EAP). Codes as in the Piano di studio della scuola dell'obbligo
/// ticinese, version of 2022, chapter 21.4. The summaries and descriptions are our own words; each goal links to the
/// official page, which names the source as the terms of use ask.
/// </summary>
public static class PianoDiStudio
{
    private const string Visual = "Educazione visiva";
    private const string Plastic = "Educazione alle arti plastiche";

    private static readonly Uri VisualGoals = new(
        "https://pianodistudio.edu.ti.ch/piani-disciplinari/aree-disciplinari/area-arti/educazione-visiva-traguardi-di-competenza/"
    );

    private static readonly Uri PlasticGoals = new(
        "https://pianodistudio.edu.ti.ch/piani-disciplinari/aree-disciplinari/area-arti/ed-alle-arti-plastiche-traguardi-di-competenza/"
    );

    private static readonly IReadOnlyList<Competence> Items =
    [
        new(
            "EV.III.G1",
            Visual,
            "Analizzare la percezione visiva di un oggetto",
            "Si tratta di guardare con attenzione un oggetto o un'immagine e di descriverne forma, colore, luce e materia, anche nel suo valore estetico e storico. Nell'opera si vede in dettagli osservati con cura e non disegnati a memoria.",
            VisualGoals
        ),
        new(
            "EV.III.G2",
            Visual,
            "Riconoscere i codici del linguaggio visivo",
            "Si tratta di capire come comunicano le immagini: inquadratura, composizione, contrasti, segni e simboli, nell'arte come nella pubblicità. Nell'opera si vede quando questi codici sono usati in modo voluto per trasmettere un messaggio.",
            VisualGoals
        ),
        new(
            "EV.III.G3",
            Visual,
            "Usare la struttura di soggetti naturali e artificiali in un progetto personale",
            "Si tratta di studiare come sono costruiti piante, animali, oggetti o edifici e di partire da questa struttura per un'idea propria. Nell'opera si vede in una soluzione personale che nasce da un'osservazione e non da uno schema.",
            VisualGoals
        ),
        new(
            "EV.III.G4",
            Visual,
            "Rappresentare volume e spazio",
            "Si tratta delle regole della rappresentazione tridimensionale: prospettiva, scorci, sovrapposizioni, chiaroscuro e ombre. Nell'opera si vede in linee di fuga coerenti, proporzioni credibili e corpi che sembrano avere volume.",
            VisualGoals
        ),
        new(
            "EV.III.G5",
            Visual,
            "Usare le tecniche grafico-pittoriche in modo efficace",
            "Si tratta di matita, china, pastelli, acquerello, tempera e altre tecniche, scelte e usate con padronanza. Nell'opera si vede in un tratto sicuro, in stesure di colore curate e in una tecnica che sostiene l'idea del lavoro.",
            VisualGoals
        ),
        new(
            "EV.III.G6",
            Visual,
            "Distinguere i tipi di immagine in una ricerca personale (opzione IV media)",
            "Riguarda l'opzione di IV media: distinguere immagini artistiche, documentarie e commerciali e usarne i codici in una ricerca propria. Nell'opera si vede in un lavoro autonomo che sceglie consapevolmente un tipo di immagine e il suo linguaggio.",
            VisualGoals
        ),
        new(
            "EAP.III.G1",
            Plastic,
            "Analizzare il linguaggio visivo e plastico",
            "Si tratta di leggere gli elementi di immagini, filmati e oggetti tridimensionali: forma, volume, materia, superficie e spazio. Nell'opera si vede quando questi elementi sono scelti e combinati in modo consapevole per ottenere un effetto.",
            PlasticGoals
        ),
        new(
            "EAP.III.G2",
            Plastic,
            "Analizzare opere d'arte e oggetti artigianali del patrimonio",
            "Si tratta di conoscere opere d'arte e oggetti artigianali del patrimonio culturale e del territorio e di confrontarli. Nell'opera si vede quando il compito parte da un modello e ne riprende in modo riconoscibile caratteristiche, stile o tecnica.",
            PlasticGoals
        ),
        new(
            "EAP.III.G3",
            Plastic,
            "Realizzare elaborati da un'ideazione e un progetto propri",
            "Si tratta di sviluppare un'idea propria, progettarla con schizzi e prove e realizzarla fino alla fine. Nell'opera si vede in una soluzione originale, in un progetto riconoscibile e in un'esecuzione che resta fedele all'idea di partenza.",
            PlasticGoals
        ),
        new(
            "EAP.III.G4",
            Plastic,
            "Ideare e disegnare un progetto tecnico (opzione IV media)",
            "Riguarda l'opzione di IV media: raccogliere informazioni da dati e vincoli e trasformarle in un progetto disegnato, con il disegno tecnico tradizionale o digitale. Si valuta la chiarezza, la precisione e la completezza del disegno.",
            PlasticGoals
        ),
        new(
            "EAP.III.G5",
            Plastic,
            "Realizzare un progetto in un prodotto tridimensionale (opzione IV media)",
            "Riguarda l'opzione di IV media: costruire un oggetto tridimensionale a partire dal proprio progetto, con tecniche di costruzione adatte. Nell'opera si vede nella solidità, nella precisione delle misure e nella cura dei materiali.",
            PlasticGoals
        ),
    ];

    // After the list: static members are initialised in the order of the text.
    public static Curriculum Curriculum { get; } =
        new(
            CurriculumKind.PianoDiStudio,
            "Piano di studio della scuola dell'obbligo ticinese",
            "Educazione visiva and Educazione alle arti plastiche",
            "Italian",
            Items
        );
}
