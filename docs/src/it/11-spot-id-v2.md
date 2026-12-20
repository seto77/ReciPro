# Spot ID v2

**Spot ID v2** rileva, esegue il fitting e indicizza gli spot di diffrazione su un'immagine di diffrazione sperimentale. [Spot ID v1](10-spot-id.md) (il precedente TEM ID) acquisisce invece la geometria degli spot come input numerico.

![Spot ID v2](../assets/cap-it-auto/FormSpotIDV2.png)

---

## Scorciatoie da tastiera e mouse

L'elenco degli spot si costruisce direttamente sull'immagine caricata. Il riquadro dell'immagine usa la [navigazione standard della vista immagine](21-shortcuts.md) di ReciPro per spostare/zoomare; per la modifica degli spot si aggiungono le combinazioni seguenti.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| Doppio clic sinistro sull'immagine | Aggiunge uno spot in quel punto (con fitting del picco) |
| <kbd>CTRL</kbd> + doppio clic sinistro | Aggiunge uno spot e lo contrassegna come fascio diretto (000) |
| Clic sinistro su uno spot | Seleziona lo spot più vicino |
| <kbd>CTRL</kbd> + clic destro su uno spot | Elimina lo spot più vicino |
| <kbd>CTRL</kbd> + tasti freccia | Sposta lo spot selezionato di un pixel sullo schermo |
| Tenere premuto <kbd>SHIFT</kbd> e fare clic sinistro su tre spot in sequenza | Misura l'angolo sull'immagine: estremo → vertice → estremo (ad es. ∠6–0–8). Linee, un arco e il valore vengono disegnati sull'immagine e il valore (∠6–0–8 = 89.73°) compare nella barra di stato. <kbd>SHIFT</kbd> + clic sinistro su un altro spot avvia una nuova misura. Per cancellarla, tenere premuto <kbd>SHIFT</kbd> e fare clic con il tasto sinistro fuori dagli spot oppure premere <kbd>ESC</kbd> |
| Trascinamento sinistro / centrale (area vuota) | Sposta l'immagine |
| Rotellina del mouse | Zoom avanti / indietro alla posizione del cursore |
| Trascinamento destro di un riquadro | Zoom avanti sulla regione selezionata |
| Clic destro / doppio clic destro | Zoom indietro (×1/1.2, il doppio clic vale due clic) |
| Doppio clic sull'intestazione di riga di uno spot (tabella) | Zoom su quello spot (×2) |

Il menu **Suggerimenti scorciatoie** della finestra elenca anche queste combinazioni.

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di ogni finestra.

---

## Menu File

**Carica...** apre un'immagine di diffrazione. **Salva** salva l'immagine visualizzata in formato PNG o Enhanced Metafile (EMF). **Copia** la inserisce negli appunti come bitmap o Enhanced Metafile. Puoi anche trascinare l'immagine sulla finestra. Sono ammessi file TIFF non compressi o con compressione LZW, Deflate (zip) o PackBits. Per un file Gatan DM3/DM4 calibrato in nm⁻¹, ReciPro seleziona gli elettroni e legge dal file la tensione di accelerazione e la dimensione del pixel (nm⁻¹). In questo caso non serve la lunghezza di camera.

**Salva ▸ Candidate list (CSV)...** esporta i candidati di orientazione trovati dall'indicizzazione e **Copia ▸ Candidate list (TSV)** copia la stessa tabella negli appunti: una riga per candidato × grano, con il rango, l'indice del grano, il nome del cristallo, gli angoli di Eulero ZXZ (°), i nove elementi della matrice di rotazione, il residuo quadratico medio (nm⁻²), il numero di spot assegnati e le assegnazioni spot → (hkl). Il CSV usa sempre il punto come separatore decimale; il TSV si incolla direttamente in un foglio di calcolo.

---

## Ottica

![Ottica](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Sorgente incidente

Selezionare il tipo di radiazione (raggi X / elettroni / neutroni) e impostare l'energia o la lunghezza d'onda.

### Lunghezza camera / Dimensione pixel

La lunghezza di camera (mm) e la dimensione del pixel del rivelatore (mm o nm⁻¹). Quando viene caricato un file Gatan DM calibrato in nm⁻¹, la dimensione del pixel (nm⁻¹) viene letta dall'intestazione del file e la lunghezza di camera non viene usata (la casella della lunghezza di camera è disabilitata finché l'unità è nm⁻¹). Cambiando la lunghezza d'onda, la lunghezza di camera o l'unità della dimensione del pixel, le posizioni degli spot (pixel) restano invariate e le loro distanze *d* vengono ricalcolate con la nuova calibrazione.

La posizione della finestra e la calibrazione (sorgente, energia, lunghezza di camera, unità e valore della dimensione del pixel) vengono mantenute al prossimo avvio; l'apertura di un file immagine che contiene una calibrazione le sovrascrive. <!-- 261105Cl 監査: NumericBoxPixelSize_ValueChanged (8860d40)、FormMain.cs の保存・復元 (dc42de3) -->

**Mostra anelli di Debye** (disattivato per impostazione predefinita) disegna gli anelli di Debye di tutti i cristalli selezionati nella finestra principale — ciascun cristallo con il proprio colore quando ne sono selezionati più d'uno — centrati sullo spot diretto e con la calibrazione corrente (lunghezza d'onda, lunghezza di camera, dimensione del pixel); gli anelli delle riflessioni proibite dalle regole di estinzione non vengono disegnati. **Mostra cerchi guida** (attivato per impostazione predefinita) disegna dei cerchi guida sul pattern. <!-- 261106Cl 作者の決定 I10 -->

---

## Informazioni sullo spot

![Informazioni spot](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Rileva & adatta spot** individua gli spot candidati nei minimi locali negativi del laplaciano dell'immagine, quindi esegue il fit di ciascun picco.
- **Numero**: Il numero massimo di spot da rilevare.
- **Primo vicino  >** imposta la soglia di distanza in pixel per eliminare i duplicati. Durante il rilevamento si scartano i candidati a distanza minore o uguale alla soglia. Dopo il fit si eliminano i duplicati a distanza strettamente inferiore alla soglia.
- **Raggio adattam.** indica il raggio (px) della regione circolare in cui si adatta una funzione pseudo-Voigt alle intensità dei pixel di ciascun picco.
- **Applica a tutti**: Imposta il raggio di fitting di ogni spot al valore corrente di **Raggio adattam.**.
- **Elimina / Cancella tutto**: Rimuove lo spot selezionato oppure tutti gli spot rilevati.
- **Salva** / **Copia**: Salva la tabella degli spot in un file CSV oppure la copia negli appunti come testo separato da tabulazioni. Entrambi funzionano anche con un solo spot. Il CSV usa sempre il punto come separatore decimale e può essere riletto con **File ▸ Carica** (prima deve essere caricata un'immagine; gli spot vengono aggiunti a quelli già elencati). Dalla v.4.955 la prima riga del CSV inizia con `Direct_v2` (`Direct_v2_mixed` se la tabella contiene spot letti da un file più vecchio); le versioni precedenti di ReciPro non possono leggere questi file. I CSV delle versioni precedenti (prima riga `Direct,`) si possono ancora caricare, ma i loro A ed η mantengono la vecchia definizione (non vengono convertiti; riadattare gli spot per confrontare le intensità). <!-- 261126Cl 作者の決定 11-26 (CSV の識別子) --> <!-- 261105Cl 監査: GetSpotListText / readCSV (7f65908) -->
- **Riadatta tutto**: Esegue di nuovo il fitting delle posizioni e delle intensità di tutti gli spot rilevati.
- **Simboli** / **Numeri**: Mostra simboli di marcatura / numeri sugli spot osservati (entrambi attivi per impostazione predefinita).
- **Adattamento globale** (sperimentale) adatta un modello del fondo all'intera immagine prendendo come riferimento lo spot diretto (000), che deve già essere assegnato. Sottrae il fondo e ricalcola le intensità integrate senza modificare posizioni e forme degli spot.
- **Donut**: Applica una sottrazione del fondo a forma di ciambella (sperimentale); la casella adiacente imposta la larghezza (px) dell'anello attorno a ciascuno spot la cui media viene sottratta come fondo locale.
- **Dettagli spot**: Se selezionato, apre una finestra che mostra informazioni dettagliate sullo spot attualmente selezionato.
- **Dettagli funzione** (disattivato all'apertura della finestra): Mostra una figura della funzione pseudo-Voigt bidimensionale e dei suoi parametri (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y) usati nella tabella degli spot. Per un picco ottenuto con il fit, A è l'intensità integrata totale, ossia l'integrale su tutto il piano della pseudo-Voigt al netto del fondo, ed η è la frazione dell'area dovuta alla componente lorentziana (0–1). **Adattamento globale** e **Donut** sostituiscono A con la somma delle intensità dei pixel in una regione circolare dopo la sottrazione del fondo. Questa normalizzazione risale alla v.4.955. Le versioni precedenti usavano scale diverse per A ed η. <!-- 261126Cl 作者の決定 11-26 (2D 擬 Voigt の正規化) -->

![Details of the spot](../assets/cap-it-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-it-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identifica spot**: Esegue l'algoritmo di indicizzazione per trovare il cristallo e l'asse di zona che meglio corrispondono. Durante l'esecuzione al suo posto compare un pulsante **Arresta** che interrompe la ricerca. Richiede un'immagine caricata, almeno due spot e almeno un cristallo selezionato nell'elenco dei cristalli della finestra principale; altrimenti un messaggio indica cosa manca. Mentre Spot ID v2 è aperto, l'elenco dei cristalli della finestra principale consente la selezione multipla. Il cristallo selezionato nella finestra principale è usato con i valori in corso di modifica (come nel simulatore di diffrazione). <!-- 261105Cl 監査: buttonIdentifySpots_Click (494ef52)、FormMain.cs の複数選択 (4020433) -->
- **Errore accettabile**: Tolleranza relativa sulla distanza interplanare in % (0,1–10, predefinito 2). Per un valore inserito di *p* %, la tolleranza sull'angolo tra gli spot è pari a ½ arcsin(*p*/100) rad (circa 0,573° per il valore predefinito del 2 %).
- **Ignora riflessioni proibite** (disattivato per impostazione predefinita; solo diffrazione elettronica): Se selezionato, tutte le riflessioni sistematicamente estinte, comprese quelle proibite da assi elicoidali e piani di scorrimento, vengono escluse dalle riflessioni candidate. Se non selezionato, vengono escluse solo le estinzioni dovute alla centratura del reticolo (I, F, A, B, C, R), per cui le riflessioni proibite da assi elicoidali o piani di scorrimento, che possono comparire per diffrazione multipla, restano candidate. Per i raggi X e i neutroni tutte le riflessioni estinte vengono sempre escluse (trattazione cinematica); la casella appare allora spuntata e disattivata, e torna allo stato precedente quando la sorgente viene reimpostata su elettroni. <!-- 261106Cl 作者の決定 I4 -->
- **Grano singolo / Grani multipli**: Cerca un singolo orientamento (monocristallo) oppure più orientamenti (una regione policristallina / multigrano). Per più grani, **N. max. di grani** imposta il limite superiore al numero di grani da cercare.
- **Mostra asse di zona** / **Mostra simbolo** / **Mostra etichetta**: Sovrappone l'asse di zona e i simboli / le etichette degli indici degli spot calcolati.
- **Affina spessore & direzione (solo per SAED)**: Funziona solo con **Elettroni** come sorgente (altrimenti la barra di stato lo segnala e non viene calcolato nulla). <!-- 261105Cl 監査: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted (ed018ca) --> Affina lo spessore del campione (nm) e la direzione del fascio del grano selezionato confrontando le intensità osservate degli spot con calcoli dinamici (onde di Bloch). **Onde diffratte** imposta il numero di fasci richiesto (1–2048, valore predefinito 400) e **Intervallo angolo di ricerca** il raggio angolare nominale della ricerca (1–10 mrad, valore predefinito 2 mrad). Non si può interrompere l'affinamento. **Arresta** vale solo per **Identifica spot** e la finestra resta disabilitata fino al termine. Si provano spessori da 50 a 549 nm a passi di 1 nm e direzioni incidenti nella regione circolare di una griglia quadrata centrata sull'orientazione attuale del grano (passo pari a 1/15 dell'intervallo di ricerca). Si sceglie la coppia che minimizza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² sugli spot indicizzati associabili a un'unica riflessione calcolata, con a fattore di scala ottimale. All'avvio il grano selezionato deve corrispondere al cristallo della finestra principale. Il grano viene inclinato fino alla direzione ottimale del fascio, conservando la rotazione nel piano. Se al termine è ancora selezionato lo stesso cristallo, ReciPro ne aggiorna l'orientazione nella finestra principale e trasmette lo spessore al Simulatore di diffrazione. Modifiche alla struttura cristallina o all'opzione di assorbimento durante il calcolo invalidano il risultato. La barra di stato riporta lo spessore, l'inclinazione in mrad, il residuo e, se l'orientazione è stata applicata alla finestra principale, l'asse di zona. Se l'inclinazione ottimale raggiunge o supera l'angolo specificato, la barra lo segnala perché l'ottimo potrebbe essere fuori dall'intervallo. Premere di nuovo il pulsante per centrare la ricerca sull'orientazione affinata oppure ampliare l'intervallo. <!-- 261105Cl 方位の精密化の実装に合わせて追記 (根拠: FormSpotIDV2.cs: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted) -->
- **Results**: Le migliori corrispondenze vengono visualizzate con il nome del cristallo, l'asse di zona [uvw] e gli indici dei singoli spot (hkl). Selezionando una sola riga di grano si seleziona anche il suo cristallo nella finestra principale e si imposta quell'orientazione. Il cristallo non viene cambiato finché la finestra principale contiene modifiche non registrate nell'elenco, e l'orientazione viene impostata solo se il cristallo della finestra principale è lo stesso di quello identificato. <!-- 261105Cl 監査: bindingSourceGrains_CurrentChanged (I11) -->

---

## Vedi anche

- [Spot ID v1](10-spot-id.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Finestra principale](0-main-window.md)
- [Scorciatoie da tastiera e mouse](21-shortcuts.md)
