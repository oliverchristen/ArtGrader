# Ina clav API per Claude

ArtGrader dovra Claude, la IA dad Anthropic, per far propostas per la valitaziun. Per quai dovra ArtGrader ina
**clav API**: in lung pled-clav che cumenza cun `sk-ant-`. Cun ella sa Anthropic tgi che paja l'utilisaziun. Questa
instrucziun mussa co che ti survegns ina clav en var 10 minutas.

**Emprova l'emprim ArtGrader senza clav.** Clicca sin la pagina da partenza sin **Empruvar la prova da
demonstraziun**. ArtGrader avra lura ina prova cun tschintg dissegns d'exempel e propostas finidas da la IA. Ti pos
controllar las propostas, midar nivels, terminar lavurs ed exportar il PDF, tut senza clav.

![La pagina da partenza cun il buttun «Empruvar la prova da demonstraziun»](screenshots/rm/demo-start.webp)

## Quant che quai custa

Anthropic quinta tenor l'utilisaziun. In abunament da Claude (Pro, Max) na cuvra betg questa utilisaziun; l'API è in
agen conto.

| | Cun Claude Opus 5.5, profunditad «Aut» |
|---|---|
| Ina lavur | var 8 raps |
| Ina classa cun 25 lavurs | var CHF 2 |
| 25 scolaras e scolars, 6 provas en in onn da scola | var CHF 12 |

Anthropic mussa ils pretschs en dollars americans. Las valurs survart èn approximativas, perquai ch'ils custs
dependan da la grondezza da las fotografias e da la lunghezza dal fegl da valitaziun. **Claude Sonnet 5.5**
(Parameters → Model) custa main.

Ti pajas ordavant: ti cumpras in credit, ed ArtGrader al dovra. Cura ch'il credit è vid, sa ferma ArtGrader e mussa
ina errur. I na dat nagin quint suenter l'utilisaziun, uschè ditg che ti n'activeschas betg la chargiada automatica.

## Pass per pass

1. **Avrir in conto.** Avra [platform.claude.com](https://platform.claude.com) e t'annunzia cun tia adressa dad
   e-mail. Confirma l'e-mail dad Anthropic. Sche la scola paja, dumonda l'emprim sch'ella ha gia in conto.
2. **Cumprar credit.** Avra en ils parameters dal conto **Billing**, endatescha ina carta da credit e cumpra in
   pitschen import, per exempel USD 10. Quai tanscha per pliras classas. Lascha deactivada la chargiada automatica.
3. **Fixar in limit (opziunal).** Sut **Limits** pos ti fixar in import maximal per mais. Lura na pon ils custs betg
   daventar pli auts che quest import.
4. **Far la clav.** Avra **API Keys** e clicca sin **Create Key**. Endatescha il num «ArtGrader». Copiescha
   immediatamain la clav: Anthropic la mussa mo ina giada.
5. **Endatar la clav en ArtGrader.** Avra en ArtGrader ils **Parameters**, tscherna **Claude** e fa entrar la clav en
   il champ **Clav API**. ArtGrader la memorisescha automaticamain.

![Ils parameters en ArtGrader: Claude tschernì, sutvart il champ per la clav API](screenshots/rm/api-key.webp)

## Segirezza

- Tegna secreta la clav sco in pled-clav. Mintgin che la ha po duvrar tes credit.
- ArtGrader memorisescha la clav criptada sin quest computer. Ina copia da l'ordinatur da datas na la palesa betg.
- Sch'insatgi auter enconuscha la clav u sch'il computer è perdì: stizza la clav sin platform.claude.com sut
  **API Keys** e fa ina nova.
- Tenor atgnas indicaziuns na dovra Anthropic betg datas da l'API per il trenament. Nums da scolaras e scolars na van
  mai ad Anthropic. La survista per la direcziun da scola (ArtGrader → Parameters → Protecziun da datas) explitga ils
  detagls.

## Senza Claude

Sche ti na vuls nagina clav, po in model local valitar las lavurs sin tes agen computer, senza custs e senza
internet. El è pli plaun e main exact e dovra in computer cun 32 GB memoria u dapli. Vesair «Model local empè dal
cloud» en il [README](../README.rm.md).
