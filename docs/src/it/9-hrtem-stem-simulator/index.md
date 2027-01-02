---
title: HRTEM / STEM Simulator
---

# Simulatore HRTEM/STEM

Il **Simulatore HRTEM/STEM** simula immagini di frange reticolari TEM (HRTEM), immagini STEM e potenziali cristallini proiettati per il cristallo e l'orientazione selezionati. Fare clic su **Simula** per avviare il calcolo.

![Simulatore HRTEM/STEM](../../assets/cap-it-auto/FormImageSimulator.png)

La finestra è divisa in due metà. Il **lato sinistro** mostra il risultato della simulazione e ne controlla l'aspetto (riquadri immagine, luminosità, colori, barra di scala e così via); il **lato destro** contiene le condizioni di calcolo (**Proprietà ottiche** e **Impostazioni di simulazione**).

---

## Questa pagina e le pagine delle modalità

Questa pagina tratta le operazioni comuni a tutte le modalità e i **controlli di visualizzazione e regolazione del risultato sul lato sinistro**. Per le impostazioni che compaiono sul **lato destro**, vedere la pagina di ciascuna modalità.

| Modalità | Contenuto | Pagina |
|------|----------|------|
| **HRTEM** | Immagini TEM ad alta risoluzione con frange reticolari | [Simulazione HRTEM](1-hrtem-simulation.md) |
| **STEM** | Immagini di microscopia elettronica a trasmissione a scansione (BF / ABF / LAADF / HAADF) | [Simulazione STEM](2-stem-simulation.md) |
| **Potenziale** | Potenziale cristallino proiettato ($U_g$ / $U'_g$) | [Simulazione del potenziale](3-potential-simulation.md) |

---

## Scorciatoie da tastiera e mouse

I risultati vengono mostrati come uno o più riquadri immagine, che si spostano e si ingrandiscono insieme.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (griglia immagini attiva) | Copia l'immagine o le immagini negli appunti come metafile |
| Trascinamento sinistro / centrale | Sposta l'immagine (tutti i riquadri si muovono insieme) |
| Rotellina del mouse su / giù | Zoom avanti (×2) / indietro (×1/2) in corrispondenza del cursore |
| Trascinamento di un rettangolo con il tasto destro | Zoom avanti nella regione selezionata |
| Clic destro / doppio clic destro | Zoom indietro (×1/1.2, il doppio clic vale due clic) |
| <kbd>CTRL</kbd> + trascinamento di un rettangolo con il tasto destro | Seleziona un'area rettangolare |
| Doppio clic sinistro su un riquadro | Ingrandisce quel riquadro / ripristina la griglia (layout a più riquadri) |
| Movimento del mouse (senza tasto) | Legge la posizione (pm) e il valore del pixel in corrispondenza del cursore |

Il menu **Suggerimenti scorciatoie** della finestra elenca anche queste combinazioni.

→ Vedere **[21. Scorciatoie da tastiera e mouse](../21-shortcuts.md)** per una panoramica di ogni finestra.

---

## Percorsi rapidi per obiettivo

| Obiettivo | Punto di partenza | Riferimento |
|------|------------|-----------|
| Calcolare una singola immagine HRTEM | Impostare **Modalità immagine** su **HRTEM**, quindi impostare la tensione di accelerazione e il defocus in **Condizioni TEM** | [Simulazione HRTEM](1-hrtem-simulation.md), [Formazione dell'immagine HRTEM](../appendix/a3-bloch-wave/hrtem.md) |
| Calcolare un'immagine STEM | Impostare **Modalità immagine** su **STEM**, quindi impostare l'angolo di convergenza e il rivelatore in **Opzioni STEM** | [Simulazione STEM](2-stem-simulation.md), [Calcolo STEM](../appendix/a3-bloch-wave/stem.md) |
| Visualizzare il potenziale proiettato | Impostare **Modalità immagine** su **Potenziale** | [Simulazione del potenziale](3-potential-simulation.md) |
| Generare una serie di spessore / defocus | In HRTEM, configurare **Modalità singola/seriale** e le condizioni dell'immagine | [Simulazione HRTEM](1-hrtem-simulation.md) |
| Usare HAADF-STEM con TDS | Impostare fattori di temperatura atomici diversi da zero e portare il rivelatore STEM su LAADF / HAADF | [Calcolo STEM](../appendix/a3-bloch-wave/stem.md) |

---

## Flusso di lavoro di base

1. Selezionare il cristallo e l'orientazione nella finestra principale, quindi aprire questa finestra.
2. Scegliere HRTEM, STEM o Potential in **Modalità immagine**.
3. Impostare tensione di accelerazione, defocus, aberrazioni, apertura, angolo di convergenza STEM e così via in **Proprietà ottiche** (vedere le pagine delle modalità).
4. Impostare spessore, dimensione dell'immagine, risoluzione, numero di onde di Bloch, modello di coerenza parziale e così via in **Impostazioni di simulazione** (vedere le pagine delle modalità).
5. Fare clic su **Simula**, quindi regolare l'aspetto con **Regolazione**, **Normalizz.** e **Visualizzazione** a sinistra secondo necessità.

---

## Selezione della modalità immagine

![Modalità immagine](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

**Modalità immagine**, in alto a destra, seleziona il tipo di calcolo. I pannelli di destra (**Proprietà ottiche** e **Impostazioni di simulazione**) cambiano in base alla modalità scelta.<div style="clear: both;"></div>

---

## Area immagine (lato sinistro)

La metà sinistra della finestra mostra l'immagine simulata. La barra di stato nella parte superiore riporta la posizione del cursore (**X:**, **Y:**) e il **Valore:** dell'immagine (intensità) sotto il cursore, accanto a una scala di intensità **Basso → Alto** che riflette la mappa di colori e l'intervallo di luminosità correnti.

Quando vengono prodotte più immagini (un'immagine seriale, oppure modulo/fase di un potenziale) esse sono affiancate in una griglia.

---

## Visualizzazione e regolazione dei risultati (pannello sinistro) {#display-settings}

Il pannello in basso a sinistra regola l'aspetto del risultato. Le impostazioni valgono per tutte le modalità e hanno effetto senza ricalcolare.

### Regolazione

![Regolazione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : estremo inferiore (nero) e superiore (bianco) dell'intervallo di intensità visualizzato. Usare i cursori per regolare il contrasto.
- **Colore** : scala di colori dell'immagine — **Gray scale** oppure **Cold-warm** (dal blu al rosso).
- **Sfocatura gaussiana (FWHM)** : se spuntata, applica una sfocatura gaussiana con la larghezza a metà altezza (pm) indicata a destra, approssimando una risoluzione finita (funzione di allargamento del punto). Anche le immagini calcolate in seguito vengono sfocate. La FWHM viene convertita in pixel con la **Risoluzione** (pm/px) con cui è stata calcolata ciascuna immagine.

### Normalizzazione

![Normalizzazione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **Per immagine** : se spuntata, normalizza ciascuna immagine separatamente (se non spuntata, l'intera serie condivide una scala comune).
- **Min** / **Max** : fissa l'estremo inferiore / superiore della normalizzazione al valore indicato a destra, invece del minimo / massimo dell'immagine.
- **EDX comune** : visibile solo mentre è visualizzata una [mappa EDX](2-stem-simulation.md#stem-edx) e il calcolo ha prodotto più di un canale. Porta i canali della stessa grandezza (lacune di guscio interno o fotoni X) su un unico intervallo di visualizzazione. L'estremo inferiore dell'intervallo di visualizzazione delle mappe EDX è sempre 0, e quello superiore segue **Per immagine** / **EDX comune** (**Min** / **Max** non si applicano).
- Questo gruppo è nascosto in modalità Potential.

### Immagine STEM

![Immagine STEM](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Visibile solo in modalità STEM. Seleziona quale componente di diffusione dell'immagine STEM calcolata viene visualizzata (**Elastico**, **TDS** o **Elastico &TDS**, e **EDX** quando nello stesso calcolo sono state calcolate anche le [mappe STEM-EDX](2-stem-simulation.md#stem-edx)). Per i dettagli, vedere [Simulazione STEM](2-stem-simulation.md#stem-display-target).

### Visualizzazione

![Visualizzazione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Imposta gli elementi sovrapposti all'immagine.

- **Cella** : sovrappone il contorno della cella elementare proiettata al centro dell'immagine. Gli spigoli paralleli ad **a**, **b** e **c** sono disegnati in rosso, verde e blu.
- **Testo** : sovrappone l'etichetta di ciascun riquadro — lo spessore `t=` e il defocus `f=` (nm) in HRTEM / STEM, oppure il nome del riquadro (per esempio *Ug magnitude*) in modalità Potential. Si possono specificare **Dim.** (dimensione del carattere) e **Colore**.
- **Scala** : sovrappone una barra di scala. Si possono specificare **Lungh.** (nm) e **Colore**.

---

## Esecuzione della simulazione

![Azioni di simulazione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simula** : esegue il calcolo con il cristallo, le condizioni del microscopio, lo spessore, il defocus e le impostazioni di visualizzazione correnti.
- **Arresta** : interrompe il calcolo in corso (visibile solo durante il calcolo).
- **Tempo reale** : se spuntata, ricalcola immediatamente quando il cristallo viene ruotato (nascosta in modalità STEM).
- **Preimpostazioni** : mostra o nasconde la finestra [Elenco dei preset](#preset-list).

### Elenco dei preset {#preset-list}

Questa finestra conserva istantanee con nome delle impostazioni del simulatore. L'elenco viene salvato con le impostazioni di ReciPro e si conserva dopo un riavvio. Un'istantanea memorizza:

- modalità immagine, tensione di accelerazione, Cs, Cc, ΔV, defocus, β, apertura obiettivo (dimensione e scostamento), modello di coerenza parziale HRTEM, spessore, dimensione e risoluzione dell'immagine e numero di onde di Bloch
- modalità singola/seriale, grandezze su cui varia una serie (spessore / defocus), con i loro **Inizio / Passo / Num** e gli elenchi dei valori
- per le immagini di potenziale, le scelte di visualizzazione (**Ug** / **U′g**, modulo e fase oppure parte reale e immaginaria, e quali di essi mostrare)
- per STEM, angolo di convergenza, angoli del rivelatore, dimensione della sorgente, spessore della fetta, risoluzione angolare (**Auto** o un valore), metodo di calcolo, **Calcola le mappe EDX** e **Serie di righe (Kα, Lα…)**

Quando si caricano preset o file `.rpis` salvati con la v.4.957 o precedenti, la risoluzione angolare STEM passa ad **Auto**; i file della v.4.956 o precedenti lasciano inoltre invariato il metodo STEM corrente. Verificare queste due impostazioni prima di confrontare i risultati. I file della v.4.957 o precedenti lasciano invariate anche le scelte di visualizzazione del potenziale. I preset senza le impostazioni singola/seriale lasciano invariate quelle correnti. Gli altri campi mancanti assumono i valori iniziali della finestra.

- Un clic su una voce la applica immediatamente.
- **OK** chiude la finestra mantenendo le impostazioni correnti; **Annulla** (o <kbd>Esc</kbd>) la chiude e ripristina le impostazioni in vigore al momento dell'apertura della finestra.
- **Gestisci l'elenco dei preset** : se spuntata, un clic su una voce si limita a selezionarla (senza applicarla) e compaiono la casella **Nome** e i pulsanti **Aggiungi** / **Sostituisci** / **Rinomina** / **Elimina**. **Aggiungi** aggiunge le impostazioni correnti con il nome indicato, **Sostituisci** sovrascrive la voce selezionata con le impostazioni correnti e il nome della casella **Nome**, e **Rinomina** ne cambia solo il nome.

Le preimpostazioni dei microscopi (ARM300F, 2100F, …) si trovano nel menu contestuale di **Condizioni TEM** (vedere [Simulazione HRTEM](1-hrtem-simulation.md#tem-conditions)).

---

## Menu File

![Menu File](../../assets/cap-it-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Salva immagine** : salva **Come immagine (formato PNG)...**, **Come immagine (formato TIFF)...** oppure **Come metafile (EMF/SVG/PDF)...**. **Salva singolarmente in modalità immagine seriale** (attiva per impostazione predefinita) scrive ciascun riquadro in un file separato invece di un'unica immagine affiancata.
    - PNG e il metafile (EMF, SVG o PDF, secondo il tipo di file scelto nella finestra di salvataggio) salvano ciò che è visualizzato (intervallo di visualizzazione e scala di colori).
    - TIFF scrive sempre un file in virgola mobile per riquadro. I valori dei pixel riflettono **Normalizz.** (solo HRTEM e STEM) e **Sfocatura gaussiana (FWHM)** (tranne nelle immagini di fase), ma non l'intervallo di visualizzazione di **Regolazione**; con le impostazioni predefinite (**Min** 0, **Max** 1, **Per immagine**) tutte le immagini tranne le mappe EDX sono riscalate nell'intervallo 0–1. Per esportare i valori originali del calcolo, disattivare **Min**, **Max** e **Sfocatura gaussiana (FWHM)**.
    - Il tag TIFF *ImageDescription* indica in inglese che cosa rappresentano i valori dei pixel (grandezza, eventuale riscalatura per la visualizzazione, sfocatura), insieme a spessore, defocus e dimensione del pixel. Riporta inoltre le condizioni del calcolo e la versione di ReciPro. I file PNG contengono lo stesso testo in *Description*. Le funzioni macro `STEM.RunInfo()` e `HRTEM.RunInfo()` restituiscono queste condizioni come testo.
- **Copia immagine** : copia negli appunti **come immagine** oppure **come metafile (EMF)**.
- **Sovrastampa simboli** (attiva per impostazione predefinita) : Sovrappone cella, etichette e barra di scala ai file PNG, EMF, SVG e PDF e alle immagini negli appunti. Il TIFF conserva i valori senza sovrapposizioni.
- **Carica parametri TEM...** / **Salva parametri TEM...** : legge o scrive le stesse voci di un [preset](#preset-list) come file XML (`*.rpis`), così le condizioni possono essere conservate o condivise tra computer. Le voci sconosciute vengono ignorate. Il caricamento non ricalcola l'immagine.

## Menu Guida

![Menu Guida](../../assets/cap-it-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Concetto base della simulazione HRTEM** : apre la spiegazione della formazione dell'immagine HRTEM ([Appendice A3.2](../appendix/a3-bloch-wave/hrtem.md)).

La sintesi dell'immagine HRTEM usa automaticamente la libreria nativa (C++/Eigen) quando è disponibile. Per non usarla, attivare **Opzioni ▸ Disabilita la libreria Crystallography.Native (richiede il riavvio)** nella [finestra principale](../0-main-window.md).

---

## Vedere anche

- [Simulazione HRTEM](1-hrtem-simulation.md)
- [Simulazione STEM](2-stem-simulation.md)
- [Simulazione del potenziale](3-potential-simulation.md)
- [Diffrazione dinamica (onda di Bloch)](../appendix/a3-bloch-wave/index.md)
- [Simulatore di diffrazione](../7-diffraction-simulator/index.md)
- [Traiettorie elettroniche](../8-electron-trajectory.md)
