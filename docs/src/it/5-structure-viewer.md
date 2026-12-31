# Visualizzatore struttura

Il **Visualizzatore struttura** disegna la struttura del cristallo selezionato come immagine tridimensionale utilizzando OpenGL.

![Visualizzatore struttura](../assets/cap-it-auto/FormStructureViewer.png)

---

## Scorciatoie da tastiera e mouse

La vista 3D principale utilizza la [navigazione della vista OpenGL](21-shortcuts.md) standard di ReciPro. Il trascinamento con il tasto sinistro agisce in modo diverso sui due piccoli gizmo: il riquadro degli **assi cristallografici** (in basso a sinistra) e il riquadro della **direzione della luce** (in alto a sinistra).

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copia l'immagine renderizzata negli appunti |
| Trascinamento con il tasto sinistro nella vista principale | Ruota il modello |
| Doppio clic sinistro su un atomo | Mostra le coordinate dell'atomo cliccato e le distanze e gli angoli di legame dei vicini attorno a esso (si possono selezionare solo gli atomi visualizzati) |
| Trascinamento con il tasto destro su/giù, o rotellina del mouse | Zoom |
| Trascinamento con il tasto centrale | Spostamento |
| <kbd>CTRL</kbd> + trascinamento con il tasto destro su/giù | Cambia la distanza della camera (solo in modalità prospettica) |
| <kbd>CTRL</kbd> + doppio clic destro | Alterna la proiezione ortografica / prospettica |
| Trascinamento con il tasto sinistro sul gizmo degli **assi cristallografici** | Ruota il modello (senza rotazione nel piano) |
| Trascinamento con il tasto sinistro sul gizmo della **luce** | Cambia la direzione dell'illuminazione |

Anche <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + tasti freccia ruotano il cristallo (vedi la [finestra principale](0-main-window.md#keyboard-mouse-shortcuts)).

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di tutte le finestre.

---

## Area principale

La struttura cristallina 3-D, disegnata insieme al gizmo della direzione della luce (in alto a sinistra), al gizmo degli assi cristallografici (in basso a sinistra) e alla legenda degli atomi (a destra).

- **Dimensione (L×A)** (in alto a destra nella finestra): la dimensione in pixel della vista 3-D. La finestra viene ridimensionata di conseguenza; le immagini salvate e copiate hanno questa dimensione.
- **ProjWidth**: la larghezza della vista proiettata in nm. Un valore più piccolo ingrandisce; resta sincronizzato con lo zoom tramite trascinamento con il tasto destro / rotellina.

---

## Barra dei menu

![Barra dei menu](../assets/cap-it-auto/FormStructureViewer.panelTop.menuStrip1.png)

### Menu File

| Voce di menu | Descrizione |
|--------------|-------------|
| Salva immagine ▸ Immagine principale / Legenda / Assi cristallini / Direzione luce | Salvare in PNG la vista principale, la legenda degli atomi o uno dei gizmo |
| Copia immagine negli appunti ▸ Immagine principale / Legenda / Assi cristallini / Direzione luce | Copiare l'immagine (Ctrl+Shift+C copia la vista principale) |
| Salva video ▸ Immagine principale / Assi cristallini | Salvare in MP4 un filmato di rotazione/traslazione della vista principale o del gizmo degli assi cristallini (velocità, durata, fps, qualità e così via) |
| Esporta modello 3D (3MF/STL/GLB)... | Esporta la struttura visualizzata per la stampa 3D o per la visualizzazione a schermo |

Menu **Strumenti**: **Mi piace VESTA** (equivale al pulsante *Come Vesta* della barra degli strumenti) ed **Enable DDP** (mostra/nasconde la voce *Dual Depth Peeling* in [Modalità di trasparenza](#modalità-di-trasparenza)).

Menu **Suggerimenti scorciatoie**: un elenco delle scorciatoie da tastiera e mouse.

**Salva video** apre la finestra di dialogo delle impostazioni del filmato mostrata sotto. Un filmato può ruotare la vista, traslare il centro di proiezione o fare entrambe le cose contemporaneamente — seleziona **Rotazione** e/o **Traslazione**:

- **Rotazione**: ruota la vista alla **Velocità** (°/s; i valori negativi invertono il senso di rotazione) attorno alla **Proiezione corrente** (direzione di inclinazione scelta con i pulsanti freccia), a un **Indice di direzione** [uvw] o alla normale di un **Piano reticolare** (hkl). L'asse viene ricavato dall'orientazione del cristallo nel momento in cui si preme **OK**. Con gli indici di Miller-Bravais attivi, i quattro indici si usano solo per **Piano reticolare**.
- **Traslazione**: sposta il centro di proiezione lungo l'**Indice di direzione** [uvw] alla **Velocità** (periodi reticolari al secondo). Compare solo quando la finestra di dialogo viene aperta dal Visualizzatore struttura e, finché è attiva, **Indice di direzione** è l'unica modalità di direzione disponibile.

Imposta la lunghezza del filmato (**Durata**), la frequenza dei fotogrammi (**FPS**, 1–120), la qualità di codifica (**Qualità**, 1–100; valori più alti producono un file più grande) e il codec (**H264** / **H265**), quindi premi **OK** per generare un file MP4. **Includi ultimo fotogramma** aggiunge un fotogramma extra a t = Durata. L'elenco della velocità di codifica attualmente non influisce sulla codifica.

![Finestra di dialogo delle impostazioni del filmato](../assets/cap-it-auto/FormMovie.png)

#### Esporta modello 3D (3MF/STL/GLB)

Esporta la struttura visualizzata per la stampa 3D (3MF o STL) o per la visualizzazione a schermo (GLB). Vengono esportati solo solidi chiusi: atomi (sfere ed ellissoidi), legami (cilindri) e poliedri di coordinazione. Le etichette degli atomi, i piani di delimitazione, i piani reticolari e i simboli degli elementi di simmetria non vengono esportati. Il telaio della cella elementare viene esportato come cilindri (con sfere ai vertici) solo se selezioni l'opzione qui sotto. **Ritaglia oggetti ai piani di delimitazione** non viene applicato: gli oggetti che attraversano i piani di delimitazione vengono esportati per intero.

![Finestra di dialogo Esporta modello 3D](../assets/cap-it-auto/FormExport3DModel.png)

In alto nella finestra di dialogo sono riportati il numero di oggetti e di triangoli e la dimensione reale del modello (**Dimensioni modello**, nm).

**Scala** : come si stabilisce la dimensione di uscita

- **Dimensione max.** : scala il modello automaticamente in modo che il suo spigolo più lungo (compresi i cilindri dei telai della cella elementare e dei poliedri) raggiunga la lunghezza indicata (5–500 mm, 80 mm per impostazione predefinita).
- **Scala fissa** : indica direttamente la scala (mm/nm). Serve per costruire più cristalli alla stessa scala e affiancarli.
- La riga sottostante mostra la scala risultante e le dimensioni dell'output (**Dim. output**, mm).

**Includi** permette di scegliere gli elementi da includere nel modello esportato.

- **Atomi** / **Legami** / **Poliedri** : si possono selezionare solo i tipi attualmente visualizzati; un tipo senza spunta è escluso dall'esportazione ma resta a schermo.
- **Poliedri: facce** / **spigoli, Ø** : esporta i poliedri di coordinazione come corpi pieni con facce oppure come telaio di spigoli (cilindri più sfere ai vertici, 2.0 mm (3MF/STL) per impostazione predefinita) che lascia visibili gli atomi all'interno.
- **griglia traforata: Ø barra / passo** : il telaio di spigoli più una griglia di barre sottili su ciascuna faccia (diametro della barra 0.8–5.0 mm, 1.2 mm per impostazione predefinita; passo 1.5–20 mm, 5.0 mm per impostazione predefinita).
- **Spigoli di cella (cil.), Ø** : include il telaio della cella elementare, sostituito da cilindri del diametro indicato (2.4 mm (3MF/STL) per impostazione predefinita). Questa casella è selezionata per impostazione predefinita ogni volta che il telaio della cella è visualizzato.

**Stampabilità** : idoneità alla stampa

- **Ispessisci legami sotto** : i legami che nell'output sarebbero più sottili del diametro indicato (1.2 mm per impostazione predefinita) vengono ispessiti fino a quel diametro, così non si spezzano. Se l'opzione è disattivata e un legame è troppo sottile, compare un avviso in rosso.

**Formato** : formato del file

- **STL (colore unico)** : un STL binario a colore singolo.
- **3MF (colorato per elemento)** : 3MF con le parti colorate per elemento; i nomi dei colori riportano i nomi degli elementi.
- **GLB** : modello glTF con colori e trasparenza, esportato nell'orientazione corrente per PowerPoint, il web o la realtà aumentata (AR). Le opzioni di **Stampabilità** sono disabilitate. Scegliendo GLB, i diametri predefiniti degli spigoli della cella e dei poliedri passano entrambi a 0.6 mm; i valori inseriti da te vengono mantenuti.

**Salva...** chiede il nome del file. Dopo l'esportazione, il numero di triangoli, le dimensioni dell'output e la scala vengono registrati nel riquadro delle informazioni in basso a sinistra.

---

## Menu a schede

### Limiti definiti dalla cella

Specifica l'intervallo di disegno del cristallo. I pulsanti di opzione in alto commutano tra due modalità.

![Scheda Limiti](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

L'intervallo di disegno è espresso in coordinate frazionarie lungo *a*, *b* e *c* (1 = una cella elementare).

- **Centro**: scostamento del centro dell'intervallo di disegno dal [Centro di proiezione](#centro-di-proiezione) (i valori positivi lo spostano verso +*a*, +*b*, +*c*). L'intervallo disegnato è (centro di proiezione + Centro) ± Intervallo.
- **Intervallo (±)**: semiampiezza dell'intervallo di disegno. Ad esempio, 0.5 disegna una cella elementare lungo quell'asse.
- **Pulsanti preimpostati** a destra forniscono valori usati di frequente (ad esempio, cella 1×1×1, cella 2×2×2).

### Limiti definiti dai piani cristallini

![Limiti dai piani cristallini](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

L'area di disegno è delimitata da un insieme di piani cristallini. Se i piani non definiscono una regione chiusa, ReciPro aggiunge, per chiuderla, un poliedro quasi sferico centrato sul [centro di proiezione](#centro-di-proiezione).

#### Elenco dei limiti

Tutti i piani di delimitazione registrati per il cristallo corrente. Usa **Aggiungi / Sostituisci / Elimina** per gestire l'elenco; la casella di controllo più a sinistra disabilita temporaneamente un piano.

> Per salvare le modifiche nell'elenco cristalli, devi anche premere **Aggiungi** o **Sostituisci** nella **Finestra principale**. Altrimenti vanno perse quando selezioni di nuovo un cristallo nella finestra principale. Lo stesso vale per le modifiche ad atomi e legami.

#### Indici H k l

Imposta il piano di delimitazione tramite il suo indice di Miller. La casella di controllo include i piani cristallograficamente equivalenti generati a partire da (*hkl*) selezionato.

#### Distanza dal centro di proiez.

La distanza dal [centro di proiezione](#centro-di-proiezione) (non dall'origine della cella) al piano di delimitazione, inserita come multiplo della distanza interplanare *d* di (*hkl*) selezionato (casella **d×**) oppure in Å (la casella tra parentesi); le due caselle sono collegate. Ogni piano si trova dal lato +**g** del centro di proiezione (nel verso della normale di (*hkl*)), e viene disegnato il lato che contiene il centro.

- **Traslazione** (Å): sposta l'intera regione delimitata dai piani di questa quantità lungo la normale del (*hkl*) indicato (valori positivi verso +**g**). Funziona anche con un solo piano.
- **Dist. max (c. proiez.)** (Å): raggio del poliedro aggiunto quando i piani non racchiudono una regione (vedi sopra).
- **Aggiorna subito**: applica le modifiche al piano selezionato senza premere **Sostituisci**.

#### Mostra piani di delimitazione / Opacità

Mostra o nasconde i piani di delimitazione stessi e ne imposta l'**Opacità** da 0 (completamente trasparente) a 1 (completamente opaco).

#### Ritaglia oggetti ai piani di delimitazione

Se selezionato, viene renderizzata solo la parte interna ai limiti; gli atomi, i legami e i poliedri che intersecano i limiti vengono tagliati.

#### Nascondere gli atomi

Disattiva il pulsante **Atomi** della barra degli strumenti. Spariscono anche i legami e i poliedri, il che è utile quando occorre mostrare solo la cella o i piani reticolari.

### Atomi

![Scheda Atomi](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Imposta gli atomi e il modo in cui vengono disegnati.

#### Elenco degli atomi

L'elenco degli atomi nel cristallo. Usa **Aggiungi / Sostituisci / Elimina** per gestire l'elenco; la casella di controllo più a sinistra nasconde temporaneamente un atomo. Salva le modifiche come descritto in [Elenco dei limiti](#elenco-dei-limiti).

#### Elemento e posizione

- **Etichetta**: etichetta a testo libero per l'atomo (usata nelle legende e nei tooltip).
- **Elemento**: elemento chimico / stato di ionizzazione.
- **X, Y, Z**: coordinate frazionarie. Numeri reali in 0–1, oppure frazioni come `1/2` o `2/3`.
- **Occ**: occupazione, un numero reale 0–1.

#### Traslazione origine

![Traslazione origine](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Sposta ogni atomo dello stesso scostamento frazionario. Premi un pulsante preimpostato (ad esempio, per scambiare la scelta dell'origine 1 / 2 per lo stesso gruppo spaziale), oppure inserisci (Δx, Δy, Δz) e premi **Applica traslazione personalizzata**.

#### Aspetto

![Aspetto](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Raggio, colore e materiale per ciascun atomo.

- **Raggio**: raggio atomico disegnato.
- **Colore**: colore della superficie.
- **Material**: proprietà di texture / materiale usate dallo shader OpenGL.
- **Applica allo stesso elemento** copia il raggio, il colore, il materiale e lo stato di visibilità dell'etichetta su tutti gli atomi dello stesso elemento.

### Legami e poliedri

![Scheda Legami](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Definisce i legami e i poliedri di coordinazione.

#### Elenco dei legami

Tutte le regole di legame/poliedro registrate per il cristallo. Usa **Aggiungi / Sostituisci / Elimina**; la casella di controllo più a sinistra disabilita temporaneamente una voce. Salva le modifiche come descritto in [Elenco dei limiti](#elenco-dei-limiti).

#### Proprietà del legame

- **Mostra legami**: disegna i legami di questa regola (la casella di controllo sopra le impostazioni del legame).
- **Atomi del legame** **(centro)** - **(vertice)**: specie elementari alle due estremità del legame; per un poliedro, l'atomo centrale e gli atomi ai vertici.
- **Lunghezza tra** … **-** … (Å): limiti inferiore e superiore della lunghezza del legame.
- **Raggio** (Å): spessore disegnato del legame (raggio del cilindro).
- **Opacità**: opacità del legame (0 = trasparente, 1 = opaco).

#### Proprietà del poliedro

- **Mostra poliedro**: se selezionato, viene disegnato il poliedro definito dal legame corrente (solo se l'insieme centro/vertice è geometricamente valido).
- **Mostra legami interni**: con **Mostra poliedro** attivo, disegna i legami dal centro ai vertici (richiedono anche **Mostra legami**).
- **Mostra atomo centrale**: mostra/nasconde l'atomo centrale.
- **Mostra atomi al vertice**: mostra/nasconde gli atomi ai vertici. Un atomo centrale o di vertice nascosto viene comunque disegnato quando un altro poliedro visualizzato lo mostra, oppure quando è l'estremità di un legame di una definizione senza poliedro.
- **Opacità**: opacità delle facce (0 = trasparente, 1 = opaco).
- **Mostra spigoli**: disegna gli spigoli che collegano i vertici.
- **Larghezza**: spessore della linea degli spigoli in pixel (1–5). I valori inferiori a 1 salvati da versioni precedenti vengono disegnati con 1 px.
- I legami assumono i colori degli atomi alle due estremità e i poliedri il colore del loro atomo centrale (i colori degli atomi si impostano nella scheda [Atomi](#atomi)).

### Cella elementare

![Scheda Cella elementare](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Traslazione

Sposta l'origine della cella elementare disegnata rispetto all'origine del cristallo, in coordinate frazionarie; i valori positivi la spostano verso +*a*, +*b*, +*c*. Impostare il [Centro di proiezione](#centro-di-proiezione) a $(x, y, z)$ imposta la traslazione a $(x-0.5,\ y-0.5,\ z-0.5)$.

#### Mostra piano della cella

Disegna le sei facce che delimitano la cella elementare.

#### Mostra spigoli

Disegna gli spigoli della cella elementare.

**Mostra cella elementare** (= il pulsante *Cella elementare* della barra degli strumenti) attiva/disattiva l'intera cella. I colori delle facce e degli spigoli si possono impostare per **Tutti i piani** / **Tutti gli spigoli** in una volta sola oppure per **Ogni piano** / **Ogni spigolo** (*a*, *b*, *c* separatamente); **Larghezza spigolo** imposta lo spessore della linea e **Opacità** l'opacità delle facce.

#### Mostra sottocella

Disegna linee di griglia che dividono la cella nel numero di parti indicato nelle caselle **a**, **b**, **c** (1–10 ciascuna), sulle facce e all'interno della cella. Le linee assumono il colore degli spigoli, metà della larghezza degli spigoli (almeno 1 px) e opacità 0.5, e vengono mostrate indipendentemente da **Mostra spigolo cella**. Non sono incluse nell'esportazione del modello 3D.

### Piani reticolari

![Scheda Piano reticolare](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Disegna piani reticolari dati dal loro indice di Miller.

#### Indici H k l

Specifica il piano reticolare tramite il suo indice di Miller. La casella di controllo include i piani cristallograficamente equivalenti.

#### Traslazione

Sposta i piani reticolari disegnati lungo la loro normale di una frazione della distanza interplanare *d* (**× d**, da −0.5 a 0.5); i valori positivi li spostano lungo la normale unitaria **g** (i piani si trovano a **g**·**r** = (*m* + T)*d*). I valori salvati negli elenchi dei cristalli da versioni precedenti vengono disegnati dal lato opposto (0 e ±0.5 appaiono uguali). Entro l'intervallo di disegno viene disegnato un piano per ogni *d*. I piani sono fissati al reticolo cristallino: a 0 passano per i punti reticolari e si spostano con la struttura quando cambia il [Centro di proiezione](#centro-di-proiezione).

### Coordinazione

![Scheda Coordinazione](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Mostra gli atomi che coordinano un atomo scelto.

#### Tabella (lato sinistro)

La specie e la distanza degli atomi attorno all'atomo bersaglio, che si seleziona dal menu a discesa sopra la tabella.

#### Grafico (lato destro)

Istogramma dei dati della tabella. Regola **Semilarghezza** (la semilarghezza *w* di ciascuna barra, che copre *d* ± *w*) finché le barre non separano i gusci di coordinazione; questo fornisce una stima visiva del numero di coordinazione.

### Informazioni

![Scheda Informazioni](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Registro di rendering (tempo per fotogramma, informazioni sulla GPU) e informazioni di base sull'atomo selezionato.

### Proiezione

![Scheda Proiezione](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Proiezione

- **Orthographic**: proiezione parallela (punto di vista all'infinito).
- **Perspective**: la distanza del punto di vista si imposta con il cursore.

#### Dissolvenza in profondità

Dissolve gli oggetti distanti verso il **colore di sfondo** (**Dissolvenza profondità**). Gli oggetti più vicini di **Vicino** mantengono il proprio colore, quelli più lontani di **Lontano** assumono il colore di sfondo e quelli intermedi vengono interpolati linearmente (l'opacità non cambia). **Vicino** e **Lontano** sono espressi in Å.

#### Centro di proiezione

Imposta il centro della proiezione sulle coordinate specificate. Attiva **Personalizzato** per inserire coordinate arbitrarie (da −1 a 1). Un filmato **Traslazione** (vedi il [Menu File](#menu-file)) controlla automaticamente questi valori e riconduce ogni coordinata all'intervallo da −0.5 a +0.5.

#### Qualità di rendering

Suddivisione della mesh e anti-aliasing. Una qualità più alta è più lenta.

#### Modalità di trasparenza

Algoritmo usato per gli atomi e i poliedri traslucidi.

- **Approssimata (Z depth sorting, OpenGL 4.1+)**: veloce ma può essere impreciso quando molti oggetti traslucidi si sovrappongono.
- **Alta qualità (dual depth peeling, OpenGL 4.1+)**: trasparenza indipendente dall'ordine. Compare solo quando **Strumenti ▸ Enable DDP** è attivo (attivo per impostazione predefinita quando PPLL non è disponibile). Il numero di passate di peeling segue l'impostazione di [Qualità di rendering](#qualità-di-rendering).
- **Alta qualità (per-pixel linked list, OpenGL 4.3+)**: trasparenza esatta indipendente dall'ordine, calcolata per ogni pixel. Compare solo quando la GPU supporta OpenGL 4.3. Lenta; si consiglia una GPU dedicata.

### Elementi di simmetria

Disegna gli elementi di simmetria del gruppo spaziale sul modello 3D. Ogni classe può essere mostrata/nascosta in modo indipendente:

- **Assi di simmetria**: **Rotazioni**, **Eliche**, **Rotoinversioni**
- **Piani**: **Specchi**, **Scorrimenti**
- **Centri di inversione**

**Mostra elementi di simmetria** (= il pulsante **Elem. sim.** della barra degli strumenti) li attiva/disattiva tutti. Per ciascun gruppo puoi regolare la dimensione del simbolo (%) e il colore e, per gli assi e i piani, anche lo spessore della linea.

### Varie

![Scheda Varie](../assets/cap-it-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Controlli accessori**: le dimensioni di visualizzazione della sfera della luce, degli assi e della legenda. **Raggruppa per elemento** commuta la visualizzazione della legenda.
- **Atomi legati**: **Mostra atomi legati anche se sono fuori dai limiti** disegna anche gli atomi esterni all'intervallo di disegno quando sono legati ad atomi al suo interno.
- **Etichetta**: impostazioni delle etichette degli atomi nella vista 3D — **Mostra etichetta**, **Dim. carattere**, **Bordo bianco** e il colore delle etichette (**Usa colore materiale** o **Usa colore fisso**). Facendo clic su una voce della legenda degli atomi si attivano/disattivano singolarmente le etichette di quell'atomo (o elemento, con **Raggruppa per elemento**).

---

## Barra degli strumenti

![Barra degli strumenti](../assets/cap-it-auto/FormStructureViewer.toolStrip1.png)

| Pulsante | Descrizione |
|--------|-------------|
| Assi | Mostra l'orientamento degli assi (dimensione = costante reticolare) |
| Luce | Imposta la direzione della luce |
| Legenda | Legenda degli atomi |
| Atomi | Mostra/nasconde gli atomi; nascondendoli si nascondono anche legami, poliedri ed etichette |
| Etichette | Commuta le etichette degli atomi |
| Cella elementare | Mostra o nasconde l'intera cella elementare, comprese facce, spigoli e sottocelle |
| Elem. sim. | Mostra/nasconde gli elementi di simmetria |
| Reimposta rotazione | Torna all'orientamento iniziale |
| Come Vesta | Passa a un aspetto in stile VESTA: i colori e i raggi degli atomi vengono reimpostati e l'elenco dei legami viene **sostituito** dai legami predefiniti |

---

## Vedi anche

- [Finestra principale](0-main-window.md)
- [Database dei cristalli](1-crystal-database.md)
- [Informazioni di simmetria](2-symmetry-information.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Scorciatoie da tastiera e mouse](21-shortcuts.md)
