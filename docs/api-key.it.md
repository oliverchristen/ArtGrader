# Una chiave API per Claude

ArtGrader usa Claude, l'IA di Anthropic, per fare proposte di valutazione. Per questo ArtGrader ha bisogno di una
**chiave API**: una lunga password che comincia con `sk-ant-`. Con questa chiave Anthropic sa chi paga l'uso. Questa
guida mostra come ottenere una chiave in circa 10 minuti.

**Prova prima ArtGrader senza chiave.** Sulla pagina iniziale, clicca su **Prova la prova dimostrativa**. ArtGrader
apre allora una prova con cinque disegni d'esempio e proposte dell'IA già pronte. Puoi controllare le proposte,
modificare i livelli, concludere i lavori ed esportare il PDF, tutto senza chiave.

![La pagina iniziale con il pulsante «Prova la prova dimostrativa»](screenshots/it/demo-start.webp)

## Quanto costa

Anthropic fattura secondo l'uso. Un abbonamento Claude (Pro, Max) non copre questo uso; l'API è un conto separato.

| | Con Claude Opus 5.5, accuratezza «Alta» |
|---|---|
| Un lavoro | circa 8 centesimi |
| Una classe con 25 lavori | circa CHF 2 |
| 25 allievi, 6 prove in un anno scolastico | circa CHF 12 |

Anthropic mostra i prezzi in dollari americani. I valori sopra sono approssimativi, perché il costo dipende dalla
grandezza delle foto e dalla lunghezza della griglia. **Claude Sonnet 5.5** (Impostazioni → Modello) costa meno.

Paghi in anticipo: compri un credito, e ArtGrader lo usa. Quando il credito è finito, ArtGrader si ferma e mostra un
errore. Non c'è nessuna fattura dopo l'uso, se non attivi la ricarica automatica.

## Passo per passo

1. **Aprire un conto.** Apri [platform.claude.com](https://platform.claude.com) e registrati con il tuo indirizzo
   e-mail. Conferma l'e-mail di Anthropic. Se paga la scuola, chiedi prima se ha già un conto.
2. **Comprare un credito.** Nelle impostazioni del conto apri **Billing**, inserisci una carta di credito e compra un
   piccolo importo, per esempio USD 10. Basta per diverse classi. Lascia disattivata la ricarica automatica.
3. **Fissare un limite (facoltativo).** In **Limits** puoi fissare un importo massimo al mese. Allora i costi non
   possono superare questo importo.
4. **Creare la chiave.** Apri **API Keys** e clicca su **Create Key**. Inserisci il nome «ArtGrader». Copia subito la
   chiave: Anthropic la mostra una sola volta.
5. **Inserire la chiave in ArtGrader.** In ArtGrader apri le **Impostazioni**, scegli **Claude** e incolla la chiave
   nel campo **Chiave API**. ArtGrader la salva automaticamente.

![Le impostazioni di ArtGrader: Claude scelto, sotto il campo per la chiave API](screenshots/it/api-key.webp)

## Sicurezza

- Tieni segreta la chiave, come una password. Chi la conosce può usare il tuo credito.
- ArtGrader salva la chiave cifrata su questo computer. Una copia della cartella dei dati non la rivela.
- Se un'altra persona conosce la chiave o se hai perso il computer: cancella la chiave su platform.claude.com in
  **API Keys** e creane una nuova.
- Secondo le sue indicazioni, Anthropic non usa i dati dell'API per l'addestramento. I nomi degli allievi non vanno mai
  ad Anthropic. La panoramica per la direzione scolastica (ArtGrader → Impostazioni → Protezione dei dati) spiega i
  dettagli.

## Senza Claude

Se non vuoi una chiave, un modello locale può valutare i lavori sul tuo computer, senza costi e senza Internet. È più
lento e meno preciso e richiede un computer con 32 GB di memoria o più. Vedi «Modello locale invece del cloud» nel
[README](../README.it.md).
