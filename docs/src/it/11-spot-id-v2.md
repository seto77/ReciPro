# Spot ID v2

**Spot ID v2** rileva, esegue il fitting e indicizza gli spot di diffrazione su un'immagine di diffrazione sperimentale. Per cercare gli assi di zona da distanze e angoli tra gli spot inseriti come numeri, usa [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-it-auto/FormSpotIDV2.png)

---

## Scorciatoie da tastiera e mouse

Spostamento e zoom usano la [navigazione standard della vista immagine](21-shortcuts.md#image) di ReciPro. A essa si aggiungono le operazioni seguenti, elencate anche nel menu **Suggerimenti scorciatoie** della finestra.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| Doppio clic sinistro sull'immagine | Aggiunge uno spot in quel punto (con fitting del picco) |
| <kbd>CTRL</kbd> + doppio clic sinistro | Aggiunge uno spot e lo contrassegna come fascio diretto (000) |
| Clic sinistro su uno spot | Seleziona lo spot più vicino |
| <kbd>CTRL</kbd> + clic destro su uno spot | Elimina lo spot più vicino |
| <kbd>CTRL</kbd> + tasti freccia | Sposta lo spot selezionato di un pixel sullo schermo |
| Tenere premuto <kbd>SHIFT</kbd> e fare clic sinistro su tre spot in sequenza | Misura l'angolo sull'immagine: estremo → vertice → estremo (ad es. ∠6–0–8 = 89.73°). Il valore compare sull'immagine e nella barra di stato. <kbd>SHIFT</kbd> + clic sinistro fuori dagli spot, oppure <kbd>ESC</kbd>, lo cancella |
| Doppio clic sul numero di uno spot nella tabella | Zoom su quello spot (×2) |

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di ogni finestra.

---

## Menu File

Apre un'immagine di diffrazione (anche trascinandola sulla finestra). Sono ammessi file TIFF non compressi o con compressione LZW, Deflate (zip) o PackBits. Per un file Gatan DM3/DM4 calibrato in nm⁻¹, ReciPro seleziona gli elettroni e legge dal file la tensione di accelerazione e la dimensione del pixel (nm⁻¹).

**Salva** salva l'immagine visualizzata in formato PNG o Enhanced Metafile (EMF); **Copia** la inserisce negli appunti come bitmap o Enhanced Metafile.

**Salva ▸ Elenco dei candidati (CSV)...** esporta i candidati di orientazione trovati dall'indicizzazione e **Copia ▸ Elenco dei candidati (TSV)** copia la stessa tabella negli appunti: una riga per candidato × grano, con il rango, l'indice del grano, il nome del cristallo, gli angoli di Eulero ZXZ (°), i nove elementi della matrice di rotazione, il residuo quadratico medio (nm⁻²), il numero di spot assegnati e le assegnazioni spot → (hkl). Il CSV usa sempre il punto come separatore decimale.

---

## Ottica

![Ottica](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Sorgente incidente

Selezionare il tipo di radiazione (raggi X / elettroni / neutroni) e impostare l'energia o la lunghezza d'onda.

### Lunghezza camera / Dimensione pixel

La lunghezza di camera (mm) e la dimensione del pixel del rivelatore (mm o nm⁻¹). Con l'unità nm⁻¹ la lunghezza di camera non viene usata e la sua casella è disabilitata. Cambiando la lunghezza d'onda, la lunghezza di camera o la dimensione del pixel, le posizioni degli spot (pixel) restano invariate e le loro distanze *d* vengono ricalcolate.

La posizione della finestra e la calibrazione (sorgente, energia, lunghezza di camera, unità e valore della dimensione del pixel) vengono mantenute al prossimo avvio; l'apertura di un file immagine che contiene una calibrazione le sovrascrive.

**Mostra anelli di Debye** (disattivato per impostazione predefinita) disegna gli anelli di Debye dei cristalli selezionati nella finestra principale (più cristalli in colori diversi), centrati sullo spot diretto e con la calibrazione corrente; gli anelli delle riflessioni proibite dalle regole di estinzione non vengono disegnati. **Mostra cerchi guida** (attivato per impostazione predefinita) disegna dei cerchi guida sul pattern.

---

## Informazioni sullo spot

![Informazioni spot](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Rileva & adatta spot** individua gli spot candidati nei minimi locali negativi del laplaciano dell'immagine, quindi esegue il fit di ciascun picco.
- **Numero**: Il numero massimo di spot da rilevare.
- **Primo vicino  >** : gli spot a distanza inferiore a questo valore (px) vengono scartati come duplicati.
- **Raggio adattam.** indica il raggio (px) della regione circolare in cui si adatta una funzione pseudo-Voigt alle intensità dei pixel di ciascun picco.
- **Applica a tutti**: Imposta il raggio di fitting di ogni spot al valore corrente di **Raggio adattam.**.
- **Elimina / Cancella tutto**: Rimuove lo spot selezionato oppure tutti gli spot rilevati.
- **Salva** / **Copia**: Salva la tabella degli spot in un file CSV (sempre con il punto come separatore decimale) oppure la copia negli appunti come testo separato da tabulazioni. Per rileggere un CSV, carica prima un'immagine e usa **File ▸ Carica**; gli spot vengono aggiunti a quelli già elencati. La prima riga del CSV inizia con `Direct_v2` (`Direct_v2_mixed` se la tabella contiene spot letti da un file più vecchio). I CSV precedenti alla v.4.955 (prima riga `Direct,`) si possono ancora caricare, ma i loro A ed η mantengono la vecchia definizione; riadattare gli spot per confrontare le intensità.
- **Riadatta tutto**: Esegue di nuovo il fitting delle posizioni e delle intensità di tutti gli spot rilevati.
- **Simboli** / **Numeri**: Mostra simboli di marcatura / numeri sugli spot osservati (entrambi attivi per impostazione predefinita).
- **Adattamento globale**: Adatta il fondo dell'intera immagine, lo sottrae e ricalcola le intensità integrate degli spot. Lo spot diretto (000) deve essere assegnato. Posizioni e forme degli spot restano invariate (sperimentale).
- **Donut**: Sottrae come fondo locale la media di un anello attorno a ciascuno spot e ricalcola le intensità integrate (sperimentale); la casella adiacente imposta la larghezza (px) dell'anello.
- **Dettagli spot**: Apre una finestra con i dettagli dello spot attualmente selezionato.
- **Dettagli funzione** (disattivato all'apertura della finestra): Mostra una figura della funzione pseudo-Voigt bidimensionale e dei suoi parametri (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y) usati nella tabella degli spot. A è l'integrale su tutto il piano della pseudo-Voigt al netto del fondo; **Adattamento globale** e **Donut** lo sostituiscono con la somma delle intensità dei pixel nella regione circolare dopo la sottrazione del fondo. η è la frazione della componente lorentziana nell'intensità integrata (0–1).

![Details of the spot](../assets/cap-it-auto/FormSpotIDv2Details.png)

---

## Indicizzazione

![Index](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identifica spot**: Trova il cristallo e l'asse di zona che meglio corrispondono. Durante la ricerca al suo posto compare un pulsante **Arresta**. Richiede un'immagine caricata, almeno due spot e almeno un cristallo selezionato nell'elenco dei cristalli della finestra principale (la selezione multipla è abilitata mentre Spot ID v2 è aperto). Il cristallo selezionato nella finestra principale è usato con i valori in corso di modifica.
- **Errore accettabile**: Tolleranza relativa sulla distanza interplanare in % (0,1–10, predefinito 2). Per un valore inserito di *p* %, la tolleranza sull'angolo tra gli spot è pari a ½ arcsin(*p*/100) rad (circa 0,573° per il valore predefinito del 2 %).
- **Ignora riflessioni proibite** (disattivato per impostazione predefinita; solo diffrazione elettronica): Se selezionato, tutte le riflessioni proibite dalla centratura del reticolo, da assi elicoidali e da piani di scorrimento vengono escluse dalle candidate. Se non selezionato, vengono escluse solo le estinzioni dovute alla centratura del reticolo (I, F, A, B, C, R), per cui le riflessioni proibite da assi elicoidali o piani di scorrimento, che possono comparire per diffrazione multipla, restano candidate. Per i raggi X e i neutroni tutte le riflessioni estinte vengono sempre escluse e la casella non può essere modificata.
- **Grano singolo / Grani multipli**: Cerca un singolo orientamento (monocristallo) oppure più orientamenti (una regione policristallina / multigrano). Per più grani, **N. max. di grani** imposta il limite superiore al numero di grani da cercare.
- **Mostra asse di zona** / **Mostra simbolo** / **Mostra etichetta**: Sovrappone l'asse di zona e i simboli / le etichette degli indici degli spot calcolati.
- **Affina spessore & direzione (solo per SAED)**: Affina lo spessore del campione (nm) e la direzione del fascio del grano selezionato confrontando le intensità osservate degli spot con calcoli dinamici (onde di Bloch). Richiede **Elettroni** come sorgente e il grano selezionato deve corrispondere al cristallo della finestra principale. Non si può interrompere e la finestra resta disabilitata fino al termine.
    - **Onde diffratte** (1–2048, predefinito 400): il numero di fasci richiesto.
    - **Intervallo angolo di ricerca** (mrad, 1–10, predefinito 2): il raggio angolare nominale della ricerca attorno all'orientazione attuale. Il passo è 1/15 di questo valore.
    - Si provano spessori da 50 a 549 nm a passi di 1 nm. Si sceglie la coppia che minimizza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a: fattore di scala ottimale) sugli spot associabili a un'unica riflessione calcolata.
    - Il grano viene inclinato fino alla direzione ottimale del fascio, conservando la rotazione nel piano. Se al termine è ancora selezionato lo stesso cristallo, la sua orientazione viene aggiornata nella finestra principale e lo spessore viene trasmesso al Simulatore di diffrazione. Modificare la struttura cristallina o le opzioni dei fattori di diffusione e dell'assorbimento durante il calcolo invalida il risultato.
    - La barra di stato riporta lo spessore, l'inclinazione in mrad, il residuo e, se l'orientazione è stata applicata alla finestra principale, l'asse di zona. Avvisa inoltre quando l'inclinazione ottimale raggiunge o supera l'angolo specificato, perché l'ottimo potrebbe trovarsi all'esterno: ripetere l'affinamento (centrato sull'orientazione affinata) oppure ampliare l'intervallo.
- **Results**: Le migliori corrispondenze vengono visualizzate con il nome del cristallo, l'asse di zona [uvw] e gli indici dei singoli spot (hkl). Selezionando una sola riga di grano si impostano anche il suo cristallo e la sua orientazione nella finestra principale. Finché la finestra principale contiene modifiche non registrate nell'elenco, il cristallo non viene cambiato e l'orientazione viene impostata solo se il cristallo presente è lo stesso di quello identificato. Se tutti gli spot appartengono a una sola zona, l'orientazione ruotata di 180° attorno all'asse di zona (indici di segno opposto) corrisponde altrettanto bene; vengono elencate entrambe, a meno che non siano equivalenti per simmetria.

---

## Vedi anche

- [Spot ID v1](10-spot-id.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Finestra principale](0-main-window.md)
- [Scorciatoie da tastiera e mouse](21-shortcuts.md)
