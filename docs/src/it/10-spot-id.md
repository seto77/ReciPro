# Spot ID v1

**Spot ID v1** (il precedente **TEM ID**) cerca assi di zona candidati a partire da distanze e angoli tra i riflessi di uno, due o tre pattern di diffrazione, inseriti come numeri. Il rilevamento, il fit e l'indicizzazione dei riflessi su un'immagine si eseguono in [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-it-auto/FormSpotIDv1.png)

---

## Scorciatoie da tastiera e mouse

<kbd>F1</kbd> apre questa pagina. Fai doppio clic su una riga dell'elenco dei risultati per selezionare quel cristallo e ruotarlo verso l'asse di zona corrispondente.

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per un colpo d'occhio su ogni finestra.

---

## Ricerca dell'asse di zona dalla geometria dei riflessi (precedente TEM ID)

Inserisci le condizioni di osservazione TEM e la geometria dei riflessi, quindi premi **Trova asse di zona** di una foto, oppure **Trova assi di zona da due pattern** / **da tre pattern** per usare più foto insieme.

### Condizioni TEM

Inserisci **Tens. accel.** (kV, predefinito 200) e **Lunghezza di camera** (mm, predefinito 1000). La **Lunghezza d'onda** (nm) viene calcolata dalla tensione e mostrata in sola lettura.

### Foto 1, 2, 3

Specifica in uno dei due modi seguenti il triangolo formato dallo spot diretto (000) e da due riflessi di diffrazione.

- Modalità **Tre lati** : inserisci le lunghezze dei tre lati. L'angolo θ viene calcolato.
- Modalità **Due lati e un angolo** : inserisci le distanze dallo spot diretto ai due riflessi e l'angolo tra di essi. Il terzo lato l3 viene calcolato.

Inserisci una lunghezza nella casella **mm** (distanza tra due riflessi sul rivelatore), nella casella **Å** (distanza interplanare *d*) o nella casella **nm⁻¹** (lunghezza reciproca 1/*d*), ad esempio *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹.

- Tolleranze (le caselle **±**) : in % per ogni lunghezza (0–50, predefinito 5) e in gradi per θ (0–30, predefinito 3).
- **Condizioni portacampione** : **Tilt 1** / **Tilt 2** (°) del portacampione goniometrico con cui è stata acquisita la foto, ciascuno con una tolleranza (0–10°, predefinito 3°). Gli angoli tra le impostazioni del portacampione delle varie foto vengono calcolati e mostrati.
- **Foto 2** e **Foto 3** abilitano la seconda e la terza foto. Le caselle fra due foto copiano la lunghezza l1 (o l2) dalla foto precedente alla successiva e bloccano il campo corrispondente. La ricerca non richiede che le due riflessioni abbiano gli stessi indici.
- **Trova asse di zona** usa solo i valori di una foto. Con **Trova assi di zona da due pattern** / **da tre pattern** si cercano le combinazioni compatibili con le foto e con gli angoli di inclinazione del portacampione tra di esse. La foto 3 viene usata solo quando **Foto 3** è spuntata e tutti i suoi valori sono stati inseriti.
- La ricerca viene eseguita su tutti i cristalli selezionati nell'elenco della finestra principale (la selezione multipla è abilitata mentre Spot ID v1 è aperto). Se vengono trovati più di 1000 candidati, non viene elencato nulla e ti viene chiesto di restringere i criteri di ricerca.
- Il segno di ciascun asse di zona segue **g**₁ × **g**₂.

---

## Vedi anche

- [Spot ID v2](11-spot-id-v2.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Finestra principale](0-main-window.md)
- [Database dei cristalli](1-crystal-database.md)
- [Simulazione EBSD](12-ebsd-simulation.md)
