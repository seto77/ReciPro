# Spot ID v1

**Spot ID v1** (il precedente **TEM ID**) cerca assi di zona candidati a partire da una geometria dei riflessi inserita numericamente, relativa a uno, due o tre pattern di diffrazione. Il rilevamento, il fit e l'indicizzazione dei riflessi su un'immagine si eseguono in [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-it-auto/FormSpotIDv1.png)

---

## Scorciatoie da tastiera e mouse

Spot ID v1 richiede i **valori numerici** che descrivono la geometria dei riflessi (come nel precedente *TEM ID*). La finestra non dispone di un’area di visualizzazione delle immagini. Per caricare e ingrandire un'immagine, rilevare i riflessi o selezionarli a mano, usa [Spot ID v2](11-spot-id-v2.md). Nella v1, F1 apre la guida sia nella finestra di immissione dei dati sia in quella dei risultati. In quest'ultima è disponibile anche l'azione con doppio clic descritta di seguito.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apri questa pagina del manuale online |
| Doppio clic su una riga nell'elenco dei risultati | Seleziona quel cristallo e ruotalo verso l'asse di zona corrispondente |

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per un colpo d'occhio su ogni finestra.

---

## Ricerca dell'asse di zona dalla geometria dei riflessi (precedente TEM ID)

Quando non disponi di un'immagine da caricare, puoi comunque cercare assi di zona candidati inserendo manualmente la geometria di un pattern di diffrazione elettronica ad area selezionata (SAED). Inserisci le condizioni di osservazione TEM e la geometria dei riflessi, quindi premi **Trova asse di zona** di una foto (oppure **Trova assi di zona da due pattern** / **da tre pattern** per usare più foto insieme) per trovare le orientazioni del cristallo candidate.

### Condizioni TEM

Inserisci **Tens. accel.** (kV, predefinito 200) e **Lunghezza di camera** (mm, predefinito 1000). La **Lunghezza d'onda** (nm) viene calcolata dalla tensione e mostrata in sola lettura.

### Foto 1, 2, 3

Inserisci la geometria dei riflessi di diffrazione.

- Per inserire la distanza tra due riflessi sul rivelatore, usa la casella **mm**.
- Inserisci la distanza interplanare *d* nella casella **Å**, oppure il modulo del vettore del reticolo reciproco 1/*d* nella casella **nm⁻¹** (per esempio *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹).

Modalità **Tre lati** : Inserisci le lunghezze dei tre lati di un triangolo che ha come uno dei vertici il direct spot.

Modalità **Due lati e un angolo** : Inserisci le lunghezze di due lati (incluso il direct spot) e l'angolo tra di essi.

- Tolleranze (le caselle **±**) : ogni lunghezza ha una tolleranza in % (0–50, predefinito 5) e θ una tolleranza in gradi (0–30, predefinito 3). Il valore non inserito (θ in modalità Tre lati, l3 in modalità Due lati e un angolo) viene calcolato e mostrato, e accanto ai campi di immissione viene disegnato uno schizzo del pattern risultante.
- **Condizioni portacampione** : **Tilt 1** / **Tilt 2** (°) del portacampione goniometrico con cui è stata acquisita la foto, ciascuno con una tolleranza (0–10°, predefinito 3°). Gli angoli tra le impostazioni del portacampione delle varie foto vengono calcolati e mostrati.
- **Foto 2** e **Foto 3** abilitano la seconda e la terza foto. Le caselle fra due foto copiano la lunghezza l1 (o l2) dalla foto precedente alla successiva e bloccano il campo corrispondente. La ricerca non richiede che le riflessioni abbiano gli stessi indici.
- **Trova asse di zona** esegue la ricerca su una sola foto. Con **Trova assi di zona da due pattern** o **Trova assi di zona da tre pattern** si cercano le combinazioni compatibili con le foto e con gli angoli di inclinazione del portacampione tra di esse. La foto 3 viene usata solo quando **Foto 3** è spuntata e tutti i suoi valori sono stati inseriti, altrimenti si usano due foto. Nella tabella dei risultati di una sola foto (**Trova asse di zona**) sono sempre mostrati g1, d1, g2 e d2, più g3 e d3 in modalità Tre lati oppure θ in modalità Due lati e un angolo. <!-- 261105Cl 監査: buttonSearchAll_Click (afd65e0)、FormSpotIDv1Results.SetDataSet (46d91db) --> La ricerca viene eseguita su tutti i cristalli selezionati nell'elenco della finestra principale (la selezione multipla è abilitata mentre Spot ID v1 è aperto). Se vengono trovati più di 1000 candidati, non viene elencato nulla e ti viene chiesto di restringere i criteri di ricerca. Con 1–1000 candidati si apre la finestra dei risultati. Se non ci sono candidati, compare un messaggio. Fai doppio clic su una riga per selezionare il cristallo e ruotarlo in quell'orientazione. Il segno di ciascun asse di zona candidato segue la convenzione dei libri di testo **g**₁ × **g**₂, quindi è invertito rispetto alle versioni precedenti a 2026-11 (l'orientazione è la stessa). <!-- 261106Cl 作者の決定 B16 -->

---

## Vedi anche

- [Spot ID v2](11-spot-id-v2.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Finestra principale](0-main-window.md)
- [Database dei cristalli](1-crystal-database.md)
- [Simulazione EBSD](12-ebsd-simulation.md)
