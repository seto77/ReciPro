# Simulazione EBSD

Il **Simulatore EBSD** simula i pattern di diffrazione da retrodiffusione elettronica (EBSD) — pattern di Kikuchi — ottenuti in un microscopio elettronico a scansione (SEM). Calcola la distribuzione angolare/energetica/in profondità degli elettroni retrodiffusi (BSE) tramite una simulazione Monte-Carlo, costruisce un **master pattern** dinamico (a onde di Bloch) del cristallo e lo proietta sul rivelatore per l'orientazione corrente del cristallo. È anche possibile caricare un'immagine EBSD sperimentale e **indicizzarla**: l'orientazione che la spiega meglio viene cercata automaticamente ([Immagine sperimentale](#immagine-sperimentale)).

![Simulatore EBSD](../assets/cap-it-auto/FormEBSD.png)

La finestra è composta da tre colonne.

- **Sinistra** : condizioni di simulazione. Le schede selezionano **Geometria** (geometria campione/rivelatore e una vista 3D), **Distribuzione BSE** (distribuzioni degli elettroni retrodiffusi) e **Overlay** (linee di Kikuchi e altre annotazioni).
- **Centro** : il pattern EBSD (di Kikuchi) per l'orientazione corrente del cristallo. Sotto di esso, le schede selezionano **Immagine simulata** e **Immagine sperimentale**.
- **Destra** : il master pattern indipendente dall'orientazione, nelle schede **2D** e **3D**.

La barra di stato in basso mostra l'avanzamento del calcolo e un riepilogo del risultato. Passando il mouse su un messaggio troncato lo si vede per intero.

---

## Menu File

![Menu File](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Voce | Azione |
|------|--------|
| **Carica immagine sperimentale...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Carica un'immagine TIFF, PNG, BMP o JPEG come immagine EBSD sperimentale. Equivale a trascinare il file sulla finestra (vedi [Immagine sperimentale](#immagine-sperimentale)) |
| **Carica master pattern...** / **Salva master pattern...** | Equivalgono a **Carica** e **Salva** sotto il master pattern (vedi [Master pattern](#master-pattern)) |
| **Salva video del master pattern...** | Equivale a **Salva video** nella scheda **3D** del master pattern |
| **Salva pattern EBSD...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copia pattern EBSD** | Equivalgono a **Salva** e **Copia** sopra il pattern EBSD |
| **Chiudi** | Chiude la finestra |

---

## Scorciatoie da tastiera e mouse

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| Trascinare con il tasto sinistro il pattern vicino al centro | Inclina il cristallo |
| Trascinare con il tasto sinistro l'area esterna del pattern | Ruota il cristallo |
| Rotellina del mouse su / giù sulla figura | Ingrandisci (×2) / Riduci (×1/2) in corrispondenza del cursore |
| Clic destro / trascinamento di un rettangolo con il tasto destro sulla figura | Riduci lo zoom (×1/1.2) / ingrandisci il rettangolo |
| Doppio clic sul pattern | Seleziona la sottocella del rivelatore sotto il cursore e mostra le sue statistiche (fuori dal rivelatore: annulla la selezione; quando la selezione **Asse di zona** è attiva: aggiunge un asse di zona; vedi [Selezione degli assi di zona](#selezione-degli-assi-di-zona)) |
| Trascinare un file immagine sulla finestra o premere <kbd>CTRL</kbd>+<kbd>O</kbd> | Carica l'immagine EBSD sperimentale |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salva il pattern EBSD. Equivale a premere **Salva** sopra il pattern |
| Trascinare con il tasto sinistro una vista 3D (geometria / sfera master) | Ruotala |
| Trascinare con il tasto destro, o rotellina del mouse, su una vista 3D | Zoom |
| <kbd>CTRL</kbd> + doppio clic destro su una vista 3D | Commuta tra ortografica / prospettica |
| Trascinamento / rotellina sul master pattern 2D | Sposta l'immagine / cambia l'ingrandimento |

Il menu **Suggerimenti scorciatoie** della finestra mostra lo stesso elenco. Le viste 3D utilizzano la [navigazione della vista](21-shortcuts.md) standard di ReciPro (spostamento disabilitato).

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di tutte le finestre.

---

## Flusso di lavoro

La pressione di **Crea master pattern** esegue in ordine i passaggi seguenti.

1. **Simulazione Monte Carlo dei BSE** : utilizzando la composizione del cristallo corrente, la densità, la tensione di accelerazione e l'inclinazione del campione, 5 milioni di elettroni incidenti vengono tracciati all'interno del campione (diffusione elastica: sezioni d'urto di Mott/NIST; diffusione anelastica: modello di risposta dielettrica). Ciò produce la distribuzione congiunta di *profondità della sorgente di retrodiffusione × direzione di uscita × energia di uscita* degli elettroni retrodiffusi.
2. **Selezione automatica degli intervalli** : gli intervalli di energia e di profondità del calcolo dinamico vengono impostati a partire da tale distribuzione. L'intervallo di energia va dall'energia incidente fino a un valore pari circa all'energia incidente meno il 95° percentile della perdita di energia. La profondità è la lunghezza del percorso dalla sorgente alla superficie misurata lungo la direzione di uscita (profondità della sorgente ÷ cos χ, dove χ è l'angolo tra la direzione di uscita e la normale alla superficie del campione). Arriva fino al 99,9° percentile di tale lunghezza del percorso per gli elettroni che raggiungono il rivelatore (arrotondato per eccesso a due cifre significative) ed è divisa in 40 intervalli non uniformi, più fitti vicino alla superficie.
3. **Costruzione del master pattern** : per ogni energia e profondità, il metodo delle onde di Bloch calcola l'intensità di diffrazione degli elettroni retrodiffusi in ogni direzione e la memorizza su una griglia di Roşca–Lambert a celle di uguale area.
4. **Proiezione sul rivelatore e ponderazione** : per l'orientazione corrente del cristallo, l'intensità nella direzione di ciascun pixel del rivelatore si legge nel master pattern. Se è attiva la ponderazione BSE, i contributi si combinano secondo la distribuzione di direzione di uscita, energia e profondità della sorgente.

Per la teoria vedi [Calcolo EBSD](appendix/a3-bloch-wave/ebsd.md). Gli intervalli di energia e profondità si possono anche digitare a mano (**Intervalli di energia e profondità automatici (MC)** in [Parametri di simulazione dinamica](#parametri-di-simulazione-dinamica)).

---

## Geometria

### Condizioni SEM & campione

![Condizioni SEM & campione](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energia** : energia degli elettroni incidenti (keV). Il valore viene mantenuto al prossimo avvio.
- **Lungh. d'onda** : lunghezza d'onda dell'elettrone, collegata a Energia. **Unit** seleziona Å o nm.
- **Inclinazione campione** : angolo di inclinazione del campione (tipicamente −70°). La forte inclinazione aumenta la resa degli elettroni retrodiffusi. Modificarla scarta i risultati Monte-Carlo (le distribuzioni BSE e i relativi pesi; eseguire di nuovo **Simula**); il master pattern non dipende dall'inclinazione e viene mantenuto.

### Geometria EBSD

![Geometria EBSD](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Il rivelatore (schermo a fosfori) è un rettangolo definito da un numero di pixel e da una dimensione di pixel.

- **Dimensioni e inclinazione** : **Inclinazione** è l'inclinazione dello schermo del rivelatore (°), misurata dal piano orizzontale (perpendicolare al fascio): 0° = schermo orizzontale, 90° = schermo verticale (impostazione predefinita). **Larghezza** e **Altezza** sono il numero di pixel.
- **Risoluzione** : la dimensione fisica di un pixel del rivelatore (mm/px).
- **Coord. centro rivelatore** : posizione **X**, **Y**, **Z** del centro del rivelatore rispetto al punto di impatto del fascio (mm), nel sistema di riferimento del microscopio (di laboratorio). **Y** è lo scostamento orizzontale perpendicolare sia al fascio (Z) sia all'asse di inclinazione del campione (X), non una direzione sulla superficie inclinata del campione. Y e Z, insieme all'inclinazione, determinano la lunghezza di camera; X è lo scostamento sinistra-destra.

![Geometria 3D](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La vista 3D mostra questa geometria. La piastra grigia è il campione, la lastra rettangolare verde è il rivelatore e il **+Z (=beam)** viola è il fascio incidente. Sono mostrati anche gli assi cristallini **a / b / c** (fissi al campione). I pulsanti **Vista a volo d'uccello**, **Normale alla superficie**, **Asse X (rotazione)** e **Asse Z (fascio)** allineano la vista alle direzioni standard. Vedi [Appendice A1. Sistemi di coordinate](appendix/a1-coordinate-system/2-diffraction.md) per le definizioni dei sistemi di coordinate.

---

## Distribuzione dei BSE

![Distribuzione dei BSE](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

Le distribuzioni degli elettroni retrodiffusi ottenute con il Monte Carlo. **Simula** le ricalcola. Mentre un Monte Carlo è in corso (compreso il primo passaggio di **Crea master pattern**) non se ne può avviare un altro; attendere o premere **Arresta**.

- Lo **stereogramma** mostra la distribuzione angolare degli elettroni retrodiffusi come istogramma delle direzioni di uscita. Il centro corrisponde alla normale alla superficie e il contorno giallo delimita la regione sottesa dal rivelatore. **Disegna assi** sovrappone gli assi cristallini. Si possono regolare la scala dei colori (**Min** / **Max**, **Colore**) e la risoluzione angolare nominale dell'istogramma (**Risoluz.**). Il raggio della proiezione equivalente è diviso in parti uguali, quindi l'ampiezza angolare varia con la posizione.
- **ΔE (keV)** : distribuzione della perdita di energia degli elettroni retrodiffusi.
- **Profondità (nm)** : distribuzione della profondità della sorgente degli elettroni retrodiffusi rivelati, secondo la definizione di **Profondità della sorgente (MC)** (predefinita: l'ultimo evento di diffusione anelastica). La stessa definizione pesa il master pattern.

Queste distribuzioni sono calcolate dallo stesso motore Monte-Carlo di [Traiettorie elettroniche](8-electron-trajectory.md) e sono utilizzate per pesare il master pattern. Cambiando il cristallo o la tensione di accelerazione vengono scartate insieme al master pattern (una modifica fatta a finestra chiusa ha effetto alla riapertura). Un doppio clic sul grafico **ΔE** o **Profondità** ne copia i valori negli appunti come testo (x e y, separati da tabulazione).

---

## Overlay

![Overlay](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Imposta le annotazioni disegnate sul pattern EBSD.

- **Colore di sfondo** : colore di sfondo.
- **Contorno del rivelatore** : il contorno del rivelatore. **Mostra riquadro** (il rettangolo giallo al bordo del rivelatore) / **Mostra griglia** (griglia di suddivisione).
- **Mostra linee di Kikuchi** : disegna le linee di Kikuchi. **Spessore linea** / **Colore** e **Applica fattori di struttura all'intensità delle linee di Kikuchi** (più debole è la riflessione, più il colore della linea si avvicina a quello dello sfondo).
- **Criteri linee di Kikuchi** determina quali linee tracciare. **Fattore di struttura** seleziona le prime *N* riflessioni in ordine decrescente di modulo del fattore di struttura (*N* si imposta in **Max**), includendo anche le eventuali riflessioni consecutive equivalenti per simmetria all'ultima selezionata. **Soglia 1/d** seleziona le riflessioni con 1/d inferiore alla soglia (nm⁻¹).
- **Mostra indici linee di Kikuchi** : mostra gli indici delle linee di Kikuchi (bande).
- **Mostra indici asse di zona** : mostra gli indici degli assi di zona.
- **Impostazioni testo** : **Dimensione testo** / **Colore** delle etichette degli indici.

---

## Master pattern

![Master pattern](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Il master pattern è l'intensità di diffrazione retrodiffusa su tutte le direzioni, calcolata in anticipo con **Crea master pattern** (**Arresta** interrompe il calcolo e mantiene il master pattern precedente, a meno che la memoria non basti per entrambi).

Se un sito atomico non ha il parametro di spostamento atomico (B non impostato o praticamente nullo), il calcolo Monte Carlo e il master pattern usano per quel sito un B isotropo di 0,5 Å² (i siti con parametri anisotropi (Bij) restano invariati). Con B = 0 questi siti non contribuirebbero all'assorbimento dovuto alla diffusione termica diffusa e, se tutti i siti avessero B = 0, il master pattern con **Sorgente non locale** sarebbe vuoto. Il cristallo non viene modificato. La barra di stato mostra una nota come *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, e i nomi dei siti vengono conservati nel file di master pattern salvato. Se si conoscono i valori reali, inserirli nella finestra principale.

**Completa B** scrive B = 0,5 Å² nel cristallo stesso, così che anche gli altri calcoli lo usino (visibile solo se esistono siti di questo tipo). Per la sola EBSD non serve. Confermando con **OK** si cancellano il master pattern corrente e i risultati Monte Carlo, quindi **se serve, salvare prima il master pattern.**

**Salva** scrive il master pattern corrente in un file (`*.rpmp`, ReciPro master pattern) e **Carica** lo legge senza ricalcolare il pattern. Il file contiene anche il cristallo e, se disponibili, gli elettroni del Monte Carlo (circa 0,6–0,8 GB per una griglia di 512). Deve essere stato creato per lo stesso cristallo (cella, atomi e B) e la stessa tensione di accelerazione. In caso contrario viene mostrato il motivo e si può scegliere di aggiungere all'elenco dei cristalli il cristallo contenuto nel file, impostare la tensione di accelerazione e caricare il file. Se coincidono anche l'inclinazione del campione, la soglia di energia, le condizioni del trasporto degli elettroni e il numero di elettroni incidenti, il risultato Monte Carlo viene riutilizzato.

I file salvati con versioni precedenti si possono ancora caricare, con questi limiti. Dai file salvati con la v.4.954 o precedenti non si può recuperare il cristallo; selezionare lo stesso cristallo prima di caricarli. Per i file salvati con la v.4.957 o precedenti il Monte Carlo viene ripetuto. Un file calcolato con una versione precedente del modello fisico conserva i suoi valori (ad esempio, i file salvati prima della v.4.955 usano i fattori di diffusione elastica di Peng invece di quelli di Kirkland) e la barra di stato mostra un avviso; per usare il modello attuale, ricalcolare il master pattern.

- Scheda **2D** : proiezione equiareale (di Lambert) di un emisfero. **Emisfero** seleziona l'emisfero proiettato (+Z / −Z).
- Scheda **3D** : una sfera con l'intensità mappata su di essa. Può essere ruotata con il mouse e un riquadro in alto a sinistra mostra gli assi cristallini sincronizzati (a/b/c). **Etichette assi** / **Frecce assi** commutano le etichette/frecce e **Vista lungo** guarda lungo l'asse di zona [u v w] inserito accanto.
- Cursori **Energia / Profondità** : selezionano la sezione di energia/profondità da visualizzare in anteprima.
- Ciascuna vista può essere inviata negli appunti con **Copia**.
- **Salva video** (scheda **3D**) : salva un video (MP4) del master pattern sferico in rotazione. Direzione di rotazione, velocità, durata ecc. si impostano nella stessa finestra di dialogo «Movie setting» del [Visualizzatore struttura](5-structure-viewer.md#menu-file). L'orientazione del cristallo non cambia.

![Master pattern, scheda 3D](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parametri di simulazione dinamica

![Parametri di simulazione dinamica](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Numero di onde diffratte** : numero di fasci diffratti richiesto per il calcolo a onde di Bloch (predefinito 32). Le posizioni e le larghezze delle bande derivano dalla geometria e si vedono già con poche onde. Le intensità delle bande ne richiedono molte di più: in una prova su Si a 20 keV, le intensità calcolate con 32 fasci si discostavano fino al 27 % da quelle ottenute con la **Correzione dei fasci deboli** dettagliata, e con 64 fasci ancora fino al 26 %. Per confrontare le intensità, aumentare il numero ad alcune centinaia e verificare che il risultato non cambi più.
- **Griglia** : risoluzione della griglia del master pattern (pixel per lato, 64–8192; predefinito 384). Una griglia più fine mostra linee più sottili e bordi delle bande più netti, ma il tempo e la memoria del master pattern crescono con il quadrato di questo valore. Per i cristalli a bassa simmetria o quando la memoria è scarsa, usare 256, che richiede circa metà del tempo di 384. Con le 16 energie × 40 profondità predefinite servono circa 31 GB a 2048, 118 GB a 4096 e 466 GB a 8192; per queste griglie ridurre il numero di passi in energia e profondità. Se la memoria non basta, la barra di stato mostra «MasterPattern failed».
- **Intervalli di energia e profondità automatici (MC)** (attivo per impostazione predefinita) : se selezionato, il Monte Carlo imposta i due intervalli sottostanti (vedi [Flusso di lavoro](#flusso-di-lavoro)) e le loro caselle sono di sola lettura. Se deselezionato, il master pattern viene costruito con gli intervalli digitati nelle caselle. Gli intervalli non utilizzabili non vengono calcolati e un messaggio indica il motivo e i valori: un limite inferiore non minore di quello superiore, un'energia superiore a quella incidente, un limite superiore di energia sotto il limite inferiore automatico, o un limite inferiore di profondità pari o superiore al limite superiore automatico. L'impostazione e gli intervalli digitati vengono mantenuti al prossimo avvio.
- **Energia da … a … passo …** : intervallo di energia e passo su cui si integra (keV).
- **Profondità da … a … passo …** : intervallo di profondità e passo su cui si integra (nm), misurato come lunghezza del percorso lungo la direzione di uscita. Le profondità automatiche non sono equispaziate, quindi le caselle mostrano come riferimento il punto meno profondo, l'estremo superiore e il primo intervallo. Gli intervalli digitati danno profondità equidistanti con il passo specificato.
- **Assorbimento non locale** : calcola separatamente per ogni direzione come la diffusione termica diffusa attenua le onde elettroniche nel cristallo. L'intensità del master pattern cambia di solito al massimo dello 0,5 %, ma il calcolo richiede molto più tempo (vedi [Modelli della sorgente di retrodiffusione e dell'assorbimento](appendix/a3-bloch-wave/ebsd.md#modelli-della-sorgente-di-retrodiffusione-e-dellassorbimento)).
- **Sorgente non locale** (attivo per impostazione predefinita) : sostituisce la sorgente di retrodiffusione localizzata sui siti atomici con la forma non locale del potenziale assorbente (U'_back integrato sull'emisfero posteriore). Entrambe usano la stessa sezione d'urto fisica; non viene aggiunto alcun fondo.
- **Correzione dei fasci deboli** (per la ricerca; predefinito **Nessuna**) : include l'effetto dei fasci diffratti deboli che il calcolo convenzionale trascura. La tabella riporta l'errore massimo dell'intensità e il tempo rispetto a **Nessuna** con 32 onde (Si, 20 keV).

    | Impostazione | Numero di onde di base | Errore | Tempo |
    |---|---|---|---|
    | Nessuna | 32 | 27 % | 1 |
    | Leggera | 32 (fisso) | 3 % | circa 25× |
    | Dettagliata | 300 (modificabile con **Numero di onde diffratte**) | 0,3 % | circa 400× |

    - I cristalli che diffondono fortemente richiedono più onde. Per MnAl a 14 keV, l'errore in alcune direzioni arrivava al 13 % con 300 onde e all'1 % con 600.
    - Per Si l'intero pattern diventa più luminoso di circa il 12 %; il contrasto delle bande di Kikuchi cambia pochissimo.
    - Non è disponibile con **Assorbimento non locale** attivo o con **Sorgente non locale** disattivata. Se la memoria non basta per una cella grande, si usa il calcolo convenzionale e la barra di stato lo indica. Il file del master pattern registra il metodo usato.
    - I risultati differiscono fino allo 0,07 % secondo il tipo di CPU.
- **Profondità della sorgente (MC)** : quale evento Monte Carlo definisce la profondità della sorgente coerente di retrodiffusione usata nella pesatura (energia × profondità): l'ultimo evento anelastico (predefinito), l'ultimo evento di trasporto di qualsiasi tipo, o l'ultima decoerenza. In quest'ultimo caso un evento azzera la sorgente solo se è abbastanza localizzato da lasciare nel campione l'informazione su quale atomo ha diffuso: gli elastici con la probabilità termico-diffusa 1 − exp(−2B s²) del fattore di Debye–Waller (la diffusione di Bragg coerente, già contenuta nelle onde di Bloch, no), gli anelastici sempre per eccitazioni di core o ad alta perdita e, per eccitazioni di valenza, solo con la frazione il cui trasferimento di impulso supera il taglio plasmonico q_c = ω_p/v_F. Sorgenti più superficiali portano una modulazione di Kikuchi più debole, quindi questa opzione fissa il fondo diffuso con il solo trasporto, senza parametri liberi.
- **Il contrasto cala con la perdita di energia** (attivo per impostazione predefinita) : gli elettroni che hanno perso molta energia contribuiscono poco al contrasto di Kikuchi nitido. Per rappresentarlo, il contrasto di Kikuchi di ogni intervallo di energia viene moltiplicato per $A(E) = \exp[-(E_0 - E)/E_c]$, dove $E_0$ è l'energia del fascio ed $E$ quella di uscita, e la parte persa confluisce in un fondo uniforme, così che l'intensità mediata sulle direzioni resti invariata. In una prova su Si004 a 20 kV senza questa correzione, le bande erano circa il 12 % più larghe che per elettroni monocromatici a $E_0$.
    - $E_c$ è un parametro efficace, non una costante del materiale; valori più piccoli danno un'attenuazione più forte. Il valore predefinito è 0,8 keV con la distribuzione gaussiana delle energie e 0,9 keV (provvisorio) con l'istogramma, entrambi basati sulle larghezze delle bande di un pattern del Si misurato a 20 kV (Si004).
    - I valori calibrati dipendono dal materiale e dalle riflessioni usate (circa 0,43–0,71 keV per la botallackite). Per confronti quantitativi delle larghezze di banda, ricalibrare $E_c$ ogni volta che cambia la griglia di energia e profondità, il metodo di sintesi o la metrica di valutazione.
    - La casella viene mantenuta al prossimo avvio, il valore di $E_c$ no.
- **Strato amorfo superficiale** : spessore (nm; 0 lo disattiva) di uno strato superficiale non cristallino (ossido nativo, contaminazione, danno da lucidatura o da assottigliamento ionico). Si assume che gli elettroni la cui sorgente si trova nello strato non formino bande di Kikuchi e aggiungano un fondo uniforme. La profondità delle sorgenti sotto lo strato si misura dall'interfaccia fra cristallo e strato. Per approssimare il trasporto degli elettroni attraverso lo strato si usano la composizione e la densità del cristallo.
- **Pesare con la risposta del fosforo** (attivo per default, E_dead = 2 keV) : pesa ogni elettrone Monte Carlo con la resa luminosa di uno schermo al fosforo, φ(E) = max(0, E − E_dead), invece di contare ogni elettrone una volta. Gli elettroni di energia più alta lasciano il campione inclinato più in avanti, quindi la pesatura riduce il gradiente di intensità dall'alto in basso del pattern (per Si a 20 kV da circa 2,5 a 1,7 sul rivelatore) e attenua leggermente gli assi di zona. Disattivare per un rivelatore diretto che conta gli elettroni. E_dead è l'energia dello strato morto (soglia) del fosforo; valori tipici 0–3 keV per uno schermo P43 con rivestimento di alluminio.
- **Filtro di energia  E >** (keV; predefinito 0 = disattivato) : un filtro passa-alto ideale davanti al rivelatore. Gli elettroni con energia di uscita minore o uguale alla soglia vengono esclusi. Una soglia pari o superiore all'energia incidente disattiva il filtro.
- **Distribuzione di energia da istogramma MC** (disattivato per impostazione predefinita) : usa l'istogramma Monte Carlo grezzo dell'energia di uscita in ogni bin di direzione. Se disattivato, si usa invece una gaussiana asimmetrica, che può sottostimare il picco vicino all'energia del fascio di un fattore 2–3 e far apparire le bande più larghe. Se attivato, anche l'A(E) di **Il contrasto cala con la perdita di energia** viene valutato all'energia di uscita di ciascun elettrone, ed E_c passa a 0,9 keV a meno che non sia stato modificato.

Le sei impostazioni da **Profondità della sorgente (MC)** a **Distribuzione di energia da istogramma MC** si possono modificare senza ripetere il Monte Carlo né ricostruire il master pattern.

---

## Pattern EBSD

![Pattern EBSD](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

Il pattern EBSD (a bande di Kikuchi) per l'orientazione corrente del cristallo. La barra sopra di esso controlla che cosa viene disegnato e come viene copiato.

- **EBSD dinamico** : proietta sul rivelatore il master pattern costruito; deselezionata resta solo lo sfondo.
- **Overlay** : disegna le linee di Kikuchi, gli indici e il contorno del rivelatore configurati nella scheda **Overlay**.
- **Immagine sperimentale** : sovrappone l'immagine sperimentale caricata (vedi sotto).
- **Inverti S-D** : specchia il pattern e tutti i suoi overlay da sinistra a destra. Deselezionata (impostazione predefinita) è la vista dal rivelatore verso il campione; selezionala solo se la tua immagine sperimentale ha la chiralità opposta.
- **Risoluzione** (mm/px) e **Dimensioni (L×A)** (px) : risoluzione e dimensioni della vista visualizzata.
- **Salva** : salva il pattern in un file, con l'intervallo e la risoluzione selezionati accanto. Il formato (PNG / TIFF / EMF / SVG / PDF) si sceglie nella finestra di salvataggio. EMF, SVG e PDF mantengono le linee di Kikuchi e le etichette degli indici come vettori.
    - **Pattern values (\*.csv)** scrive le intensità grezze sulla griglia di pixel del rivelatore. Le sue righe di intestazione `#` registrano le condizioni (cristallo, griglia e dimensione dei pixel del rivelatore, tensione, inclinazioni del rivelatore e del campione in gradi, X/Y/Z del rivelatore, …) e il minimo e il massimo.
    - Un TIFF viene scritto in scala di grigi a 16 bit quando l'intervallo è **Rivelatore**, **EBSD dinamico** è visualizzato e nessuna immagine sperimentale è sovrapposta. Il pattern viene mappato linearmente dal proprio minimo–massimo su 0–65535 (la barra di stato riporta i due valori) e gli **Overlay** vengono omessi. Usare l'esportazione csv se servono valori assoluti.
- **Copia** : copia il pattern negli appunti, con l'intervallo e il formato selezionati accanto.
    - **Vista corrente** copia l'area attualmente visualizzata (con spostamento e zoom correnti); **Rivelatore** copia solo l'area del rivelatore, senza il riquadro giallo.
    - **emf** mantiene vettoriali le linee di Kikuchi e le etichette degli indici; **bmp** rasterizza tutto.
    - **Adatta alla risoluzione del rivelatore** copia un pixel dell'immagine per ogni pixel del rivelatore. Se l'opzione è disattivata, usa la risoluzione dello schermo. In entrambi i casi, se il lato maggiore supera 4096 px, l'immagine viene ridotta fino a tale limite.

### Immagine simulata

Finché non viene costruito il primo master pattern, la ponderazione BSE, la selezione di energia e profondità e le impostazioni di luminosità, contrasto e colore sono disattivate.

- **Con distribuzioni angolari/energetiche BSE** (attivo per impostazione predefinita) : compone il pattern pesando con la distribuzione dei BSE (energia, profondità, direzione) anziché mostrare una singola sezione.
- **Energia** / **Profondità** : quando l'opzione precedente è disattivata, seleziona la sezione di energia/profondità da visualizzare.
- **Luminosità** (**Min** / **Max**), **Contrasto**, **Polarità**, **Colore** : la luminosità imposta i punti di nero e di bianco come percentuale dell'intervallo di visualizzazione. Il contrasto imposta l'ampiezza di tale intervallo mantenendo fisso il centro: 0 è l'intervallo di intensità del pattern stesso, −1 è dieci volte più ampio e +1 un decimo. Si possono scegliere anche la polarità e la scala dei colori.
- **Appiattire il fondo** (**FWHM**, px; disattivo per default, 100 px) : sottrae al pattern una sua copia sfocata con una gaussiana, rimuovendo il fondo a variazione lenta così da confrontare bande e assi di zona con un pattern sperimentale corretto per il fondo. La larghezza a metà altezza è in pixel del rivelatore e non dipende dallo zoom. Agisce sull'immagine visualizzata e sull'export PNG/TIFF; l'export CSV mantiene i valori grezzi.

### Immagine sperimentale

![Immagine sperimentale](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Rilascia un file immagine EBSD (TIFF, PNG, BMP o JPEG; i TIFF a 16 bit sono letti a piena profondità) in un punto qualsiasi della finestra per caricarlo come pattern sperimentale. Viene disegnato sull'area del rivelatore, sopra il pattern simulato e sotto le linee di Kikuchi. **Larghezza** e **Altezza** del rivelatore vengono portate alle dimensioni dell'immagine, così che un pixel del rivelatore corrisponda a un pixel dell'immagine (la **Risoluzione** resta invariata).

- **Luminosità** (**Min** / **Max**), **Contrasto** : le stesse impostazioni dell'[immagine simulata](#immagine-simulata), ma agiscono solo sull'immagine sperimentale.
- **Appiattire il fondo** (**FWHM**, px; disattivo per default, 100 px) : la stessa correzione del fondo del pattern simulato, applicata all'immagine sperimentale. I cursori di luminosità agiscono quindi sui valori appiattiti.
- **Adatta all'immagine** regola **Min**, **Max** e **Contrasto** del pattern simulato in modo che il 2° e il 98° percentile della sua distribuzione delle intensità siano visualizzati con gli stessi livelli di grigio di quelli dell'immagine sperimentale. Non occorre che l'orientazione coincida, e pochi pixel luminosi sugli assi di zona o valori anomali hanno scarso effetto. Polarità, Colore e le due opzioni **Appiattire il fondo** restano invariati. Prima di premere il pulsante, appiattire il fondo di entrambe le immagini o di nessuna delle due.
- **Opacità** : opacità dell'immagine sovrapposta, da 0 (invisibile) a 100 % (opaca).

L'orientazione si può cercare con uno dei due motori.

- **Ricerca Radon** : confronta modelli cinematici di bande di Kikuchi con la mappa di Radon (rilevazione di rette) dell'immagine sperimentale. Funziona senza master pattern; se ne esiste uno, i candidati vengono ordinati combinando il punteggio di Radon con la ZNCC robusta (correlazione incrociata normalizzata a media nulla) rispetto al pattern simulato.
- **Ricerca a dizionario** : genera dal master pattern i pattern per una griglia di orientazioni, li confronta con l'immagine sperimentale mediante ZNCC robusta e ordina i candidati in base sia al punteggio di Radon sia alla ZNCC. Occorre un master pattern.

**Trova candidati di orientazione** avvia la ricerca con il metodo selezionato ed elenca fino a 10 candidati, a partire dal migliore. Se è disponibile un master pattern, l'orientazione del primo candidato viene ulteriormente affinata per correlazione tra immagini. L'immagine non richiede una correzione del fondo: prima della ricerca e di **Calibra geometria** viene divisa per il suo fondo regolare. L'impostazione **Appiattire il fondo** non influisce sul risultato.

Con **+ geometria** attivo si cerca anche la posizione del rivelatore: X entro ±3 mm e Z entro ±12 mm; Y viene regolata per i candidati migliori. È utile quando la posizione del rivelatore può essere errata di alcuni mm. Richiede un master pattern e dura molto di più. Selezionando un candidato si applica, oltre all'orientazione, anche la sua posizione del rivelatore.

| Colonna | Significato |
|---------|-------------|
| **#** | Posizione (0 = migliore) |
| **Score** | Valore *z* dell'evidenza di bande Radon |
| **Bands** | Bande associate / bande previste nel campo visivo (solo per la ricerca Radon, 0/0 per la ricerca a dizionario) |
| **ZNCC** | Correlazione con il pattern simulato |
| **Strong bands (hkl)** | Indici delle bande accoppiate (solo ricerca Radon) |

**Un clic su una riga applica l'orientazione all'intero programma**, compresi il pattern simulato e tutte le altre finestre.

### Selezione degli assi di zona

L'orientazione si può trovare anche dalle intersezioni di bande (assi di zona) selezionate a mano sull'immagine sperimentale.

- **Asse di zona** : attiva la selezione. Un doppio clic sinistro sul pattern aggiunge un punto. Un clic sinistro seleziona, e <kbd>CTRL</kbd> + clic destro rimuove, il punto entro 5 pixel dello schermo. Il punto selezionato è giallo, gli altri sono in ciano, e tutti sono numerati.
- **[u v w]** : l'indice dell'asse di zona del punto selezionato. Lasciare 0 0 0 perché sia la ricerca ad assegnarlo; digitare un indice vincola la ricerca (utile per cristalli a bassa simmetria e assi ad alti indici).
- **+ geometria** : ottimizza il centro del rivelatore (X, Y, Z, mm) insieme all'orientazione, minimizzando il residuo in pixel tra le posizioni previste e quelle selezionate degli assi di zona. Richiede almeno 4 punti assegnati; selezionando poi un candidato viene applicato anche il centro del rivelatore.
- **Trova** : cerca le orientazioni che spiegano gli assi di zona selezionati. Servono almeno 2 punti, ma due possono lasciare più candidati; tre di solito bastano. La tolleranza angolare è di 2°, riprovata a 5° se non si trova nulla. Fino a 10 candidati vengono scritti nella stessa tabella dei candidati.
- **Cancella** : rimuove tutti i punti selezionati, gli indici digitati e i candidati dell'ultima ricerca per assi di zona (senza annullamento). Caricare una nuova immagine sperimentale ha lo stesso effetto.

**Calibra geometria** raffina la geometria del rivelatore — centro del pattern (PC) e distanza del rivelatore (DD) — alternandola con l'orientazione, massimizzando la ZNCC tra pattern simulato e sperimentale. Richiede il master pattern. L'inclinazione e il lato (+Y o −Y) del rivelatore restano invariati e il risultato viene scritto nei campi **Coord. centro rivelatore** X/Y/Z. Se durante la scansione al SEM lo spostamento del centro del pattern è sufficientemente piccolo, si può usare per tutta la serie di immagini la calibrazione ottenuta all'inizio dell'esperimento.

---

## Vedi anche

- [Traiettorie elettroniche](8-electron-trajectory.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Appendice A1. Sistemi di coordinate](appendix/a1-coordinate-system/2-diffraction.md)
