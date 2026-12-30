# Simulazione EBSD

Il **Simulatore EBSD** simula i pattern di diffrazione da retrodiffusione elettronica (EBSD) — pattern di Kikuchi — ottenuti in un microscopio elettronico a scansione (SEM), mediante calcoli di teoria dinamica. Calcola la distribuzione angolare/energetica/in profondità degli elettroni retrodiffusi (BSE) tramite una simulazione Monte-Carlo, costruisce un **master pattern** dinamico (a onde di Bloch) del cristallo e lo proietta sul rivelatore per l'orientazione corrente del cristallo. È anche possibile caricare un'immagine EBSD sperimentale e **indicizzarla**: l'orientazione che la spiega meglio viene cercata automaticamente ([Immagine sperimentale](#immagine-sperimentale)).

![Simulatore EBSD](../assets/cap-it-auto/FormEBSD.png)

La finestra è composta da tre colonne.

- **Sinistra** : condizioni di simulazione. Le schede selezionano **Geometria** (geometria campione/rivelatore e una vista 3D), **Distribuzione BSE** (distribuzioni degli elettroni retrodiffusi) e **Overlay** (linee di Kikuchi e altre annotazioni).
- **Centro** : il pattern EBSD (di Kikuchi) per l'orientazione corrente del cristallo. Sotto di esso, le schede selezionano **Immagine simulata** e **Immagine sperimentale**.
- **Destra** : il master pattern indipendente dall'orientazione, nelle schede **2D** e **3D**.

La barra di stato in basso mostra l'avanzamento del calcolo in corso e un riepilogo del risultato. Se la finestra è stretta, un messaggio lungo viene troncato sul bordo destro; passandoci sopra il mouse si vede il messaggio completo.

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

La vista centrale del pattern EBSD (di Kikuchi) e le viste del master pattern sulla destra rispondono ad azioni del mouse differenti.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| Trascinare con il tasto sinistro il pattern vicino al centro | Inclina il cristallo |
| Trascinare con il tasto sinistro l'area esterna del pattern | Ruota il cristallo |
| Rotellina del mouse su / giù sulla figura | Ingrandisci (×2) / Riduci (×1/2) in corrispondenza del cursore |
| Clic destro / trascinamento di un rettangolo con il tasto destro sulla figura | Riduci lo zoom (×1/1.2) / ingrandisci il rettangolo |
| Doppio clic sul pattern | Seleziona la sottocella del rivelatore sotto il cursore e mostra le sue statistiche (quando la selezione **Zone axis** è attiva: aggiunge un asse di zona; vedi [Selezione degli assi di zona](#selezione-degli-assi-di-zona)) |
| Trascinare un file immagine sulla finestra o premere <kbd>CTRL</kbd>+<kbd>O</kbd> | Carica l'immagine EBSD sperimentale |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salva il pattern EBSD. Equivale a premere **Salva** sopra il pattern |
| Trascinare con il tasto sinistro una vista 3D (geometria / sfera master) | Ruotala |
| Trascinare con il tasto destro, o rotellina del mouse, su una vista 3D | Zoom |
| <kbd>CTRL</kbd> + doppio clic destro su una vista 3D | Commuta tra ortografica / prospettica |
| Trascinamento / rotellina sul master pattern 2D | Sposta l'immagine / cambia l'ingrandimento |

Il menu **Suggerimenti scorciatoie** della finestra elenca anche queste combinazioni.

Le viste 3D utilizzano la [navigazione della vista](21-shortcuts.md) standard di ReciPro (spostamento disabilitato).

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di tutte le finestre.

---

## Flusso di lavoro

La pressione di **Crea master pattern** esegue in ordine i passaggi seguenti.

1. **Simulazione Monte Carlo dei BSE** : utilizzando la composizione del cristallo corrente, la densità, la tensione di accelerazione e l'inclinazione del campione, 5 milioni di elettroni incidenti vengono tracciati all'interno del campione (diffusione elastica: sezioni d'urto di Mott/NIST; diffusione anelastica: modello di risposta dielettrica). Ciò produce la distribuzione congiunta di *profondità della sorgente di retrodiffusione × direzione di uscita × energia di uscita* degli elettroni retrodiffusi. Se dall'ultimo calcolo non è cambiata nessuna condizione che influisce sul trasporto degli elettroni, il risultato precedente viene riutilizzato.
2. **Selezione automatica degli intervalli** : da tale distribuzione, l'intervallo di energia (dall'energia incidente fino a un valore pari circa all'energia incidente meno il 95° percentile della perdita di energia) e l'intervallo di profondità usati nel calcolo dinamico vengono impostati automaticamente. La profondità è qui lo spessore del master pattern, cioè la lunghezza del percorso misurata lungo la direzione di uscita (profondità della sorgente ÷ cos χ, dove χ è l'angolo tra la direzione di uscita e la normale alla superficie del campione). L'intervallo di profondità arriva fino al 99,9° percentile di tale lunghezza del percorso per gli elettroni che raggiungono il rivelatore (arrotondato per eccesso a due cifre significative) ed è diviso in 40 intervalli non uniformi, più fitti vicino alla superficie.
3. **Costruzione del master pattern**. Per ogni coppia di valori di energia e profondità, il metodo delle onde di Bloch calcola l'intensità di diffrazione degli elettroni retrodiffusi in ogni direzione. Il risultato è memorizzato su una griglia di Roşca–Lambert a celle di uguale area.
4. **Proiezione sul rivelatore e ponderazione**. Fissata l'orientazione del cristallo, per ciascun pixel del rivelatore si legge nel master pattern l'intensità nella direzione corrispondente, a ogni energia e profondità. Se è attiva la ponderazione BSE, questi contributi si combinano secondo la distribuzione congiunta di direzione di uscita, energia e profondità della sorgente per formare il pattern di Kikuchi.

Gli intervalli di energia e profondità vengono impostati automaticamente nei passaggi 1–2 finché **Intervalli di energia e profondità automatici (MC)** è selezionato (impostazione predefinita; le caselle degli intervalli sono allora di sola lettura). Deselezionare l'opzione per impostare manualmente gli intervalli. La simulazione Monte Carlo lascia invariati i valori inseriti, che vengono salvati e ripristinati all'avvio successivo. <!-- 261106Cl 作者の決定 C11 --> Il calcolo viene rifiutato se il limite inferiore è maggiore o uguale a quello superiore, se l'energia supera quella degli elettroni incidenti (verifica precedente alla simulazione Monte Carlo), se il massimo di energia è inferiore al minimo automatico o se il minimo di profondità è maggiore o uguale al massimo automatico. Un messaggio indica il motivo e i valori. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Geometria

### Condizioni SEM & campione

![Condizioni SEM & campione](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energia** : energia degli elettroni incidenti (keV). Il valore viene mantenuto al prossimo avvio. <!-- 261106Cl 作者の決定 D4 -->
- **Lungh. d'onda** : lunghezza d'onda dell'elettrone, collegata a Energia. **Unit** seleziona Å o nm.
- **Inclinazione campione** : angolo di inclinazione del campione (tipicamente −70°). La forte inclinazione nell'EBSD aumenta la resa degli elettroni retrodiffusi. Modificarla scarta i risultati Monte-Carlo (le distribuzioni BSE e i relativi pesi; eseguire di nuovo **Simula**); il master pattern non dipende dall'inclinazione e viene mantenuto. <!-- 261106Cl 作者の決定 F17 -->

### Geometria EBSD

![Geometria EBSD](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Il rivelatore (schermo a fosfori) è un rettangolo definito da un numero di pixel e da una dimensione di pixel.

- **Dimensioni e inclinazione** : **Inclinazione** è l'inclinazione dello schermo del rivelatore (°), misurata dal piano orizzontale (perpendicolare al fascio): 0° = schermo orizzontale, 90° = schermo verticale (impostazione predefinita). **Larghezza** e **Altezza** sono il numero di pixel del rivelatore. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Risoluzione** : la dimensione fisica di un pixel del rivelatore (mm/px). La dimensione fisica del rivelatore è quindi Larghezza × Risoluzione per Altezza × Risoluzione.
- **Coord. centro rivelatore** : posizione **X**, **Y**, **Z** del centro del rivelatore rispetto al punto di impatto del fascio (mm), nel sistema di riferimento del microscopio (di laboratorio). **Y** è lo scostamento orizzontale perpendicolare sia al fascio (Z) sia all'asse di inclinazione del campione (X), non una direzione sulla superficie inclinata del campione. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y e Z, insieme all'inclinazione, determinano la lunghezza di camera; X è lo scostamento sinistra-destra.

Caricando un'immagine sperimentale, **Larghezza** e **Altezza** vengono portati alle dimensioni dell'immagine, così che un pixel del rivelatore corrisponda a un pixel dell'immagine (la **Risoluzione** resta invariata).

La geometria può essere esaminata nella vista 3D della scheda **Geometria**.

![Geometria 3D](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La piastra grigia è il campione, la lastra rettangolare verde è il rivelatore e il **+Z (=beam)** viola è il fascio incidente. Sono mostrati anche gli assi cristallini **a / b / c** (fissi al campione). I pulsanti **Vista a volo d'uccello**, **Normale alla superficie**, **Asse X (rotazione)** e **Asse Z (fascio)** allineano la vista alle direzioni standard. Vedi [Appendice A1. Sistemi di coordinate](appendix/a1-coordinate-system/2-diffraction.md) per le definizioni dei sistemi di coordinate.

---

## Distribuzione dei BSE

![Distribuzione dei BSE](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

La scheda **Distribuzione BSE** mostra le distribuzioni Monte-Carlo degli elettroni retrodiffusi. Usa **Simula** per ricalcolarle. Si esegue un solo Monte Carlo alla volta: mentre uno è in corso (avviato da **Simula** o dal primo passaggio di **Crea master pattern**), **Simula** non ne avvia un altro e la barra di stato chiede di attendere o di premere **Arresta**. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- Lo **stereogramma** mostra la distribuzione angolare degli elettroni retrodiffusi come istogramma delle direzioni di uscita. Il centro corrisponde alla normale alla superficie e il contorno giallo delimita la regione rettangolare sottesa dal rivelatore. **Disegna assi** sovrappone gli assi cristallini. Si possono regolare la scala dei colori (**Min** / **Max**, **Colore**) e la risoluzione angolare nominale dell'istogramma (**Risoluz.**). Il raggio della proiezione equivalente è diviso in parti uguali, quindi l'ampiezza angolare varia con la posizione.
- **ΔE (keV)** : distribuzione della perdita di energia degli elettroni retrodiffusi.
- **Profondità (nm)** : distribuzione della profondità della sorgente degli elettroni retrodiffusi rivelati, secondo la definizione di **Profondità della sorgente (MC)** (predefinita: l'ultimo evento di diffusione anelastica) — la stessa definizione di profondità che pesa il master pattern.

Queste distribuzioni sono calcolate dallo stesso motore Monte-Carlo di [Traiettorie elettroniche](8-electron-trajectory.md) e sono utilizzate per pesare il master pattern. Cambiando il cristallo o la tensione di accelerazione questi risultati vengono scartati insieme al master pattern (una modifica fatta a finestra chiusa ha effetto alla riapertura); la barra di stato indica che cosa è stato scartato. Un doppio clic sul grafico **ΔE** o **Profondità** ne copia i valori negli appunti come testo (x e y, separati da tabulazione). <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Overlay

![Overlay](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

La scheda **Overlay** configura le annotazioni disegnate sul pattern EBSD.

- **Colore di sfondo** : colore di sfondo.
- **Contorno del rivelatore** : il contorno del rivelatore. **Mostra riquadro** (il rettangolo giallo al bordo del rivelatore) / **Mostra griglia** (griglia di suddivisione).
- **Mostra linee di Kikuchi** : disegna le linee di Kikuchi. **Spessore linea** / **Colore** e **Applica fattori di struttura all'intensità delle linee di Kikuchi** (più debole è la riflessione, più il colore della linea si avvicina a quello dello sfondo).
- **Criteri linee di Kikuchi** determina quali linee tracciare. **Fattore di struttura** seleziona le prime *N* riflessioni in ordine decrescente di modulo del fattore di struttura (*N* si imposta in **Max**), includendo anche le eventuali riflessioni consecutive equivalenti per simmetria all'ultima selezionata. **Soglia 1/d** seleziona le riflessioni con 1/d inferiore alla soglia (nm⁻¹). Le linee si aggiornano subito al cambio di criterio. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Mostra indici linee di Kikuchi** : mostra gli indici delle linee di Kikuchi (bande).
- **Mostra indici asse di zona** : mostra gli indici degli assi di zona.
- **Impostazioni testo** : **Dimensione testo** / **Colore** delle etichette degli indici.

---

## Master pattern

![Master pattern](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Il master pattern è l'intensità di diffrazione retrodiffusa su tutte le direzioni, calcolata in anticipo con la teoria dinamica tramite **Crea master pattern** (**Arresta** interrompe il calcolo in corso).

Se un sito atomico non ha il parametro di spostamento atomico (B non impostato o praticamente nullo), il calcolo Monte Carlo e il master pattern usano per quel sito un B isotropo di 0,5 Å². Non compare alcuna finestra di dialogo e il cristallo non viene modificato. La barra di stato mostra una nota come *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, e i nomi dei siti vengono conservati nel file di master pattern salvato (`*.rpmp`). Con B = 0 questi siti non contribuirebbero all'assorbimento dovuto alla diffusione termica diffusa e, se tutti i siti avessero B = 0, il master pattern con **Sorgente non locale** sarebbe vuoto. I siti con parametri anisotropi (Bij) restano invariati. Se si conoscono i valori reali, inserirli nella finestra principale. Per scrivere B = 0,5 Å² nel cristallo stesso, così che anche gli altri calcoli lo usino, premere **Completa B** (visibile solo se esistono siti di questo tipo).

Per la sola EBSD non serve modificare il cristallo. **Se vuoi conservare il pattern master, salvalo prima.** Confermando **Completa B** con **OK** modifichi il cristallo e cancelli il pattern master corrente e i risultati Monte Carlo.

**Salva** scrive il master pattern corrente in un file (`*.rpmp`, ReciPro master pattern). Se disponibili, salva anche gli elettroni simulati con il metodo Monte Carlo. Con **Carica** si può leggere il file senza ricalcolare il master pattern. Il cristallo (cella, atomi e B) e la tensione di accelerazione devono coincidere con quelli usati per creare il file. In caso contrario, ReciPro segnala la differenza. I file salvati con questa versione contengono anche il cristallo. Si può quindi scegliere di aggiungerlo all'elenco dei cristalli, impostare la tensione di accelerazione e caricare il file. Dai file salvati con la v.4.954 non si può recuperare il cristallo, perciò occorre selezionare lo stesso cristallo prima di caricarli. Se il file contiene gli elettroni della simulazione Monte Carlo e l'inclinazione del campione e la soglia di energia coincidono con i valori attuali, ReciPro non ripete la simulazione Monte Carlo. Devono coincidere anche le condizioni del trasporto degli elettroni e il numero di elettroni incidenti. In tal caso, ogni volta che si carica il file si ottiene esattamente lo stesso risultato. I file salvati con la v.4.957 o versioni precedenti non contengono le condizioni del trasporto, quindi la simulazione Monte Carlo viene ripetuta. Se il file è stato calcolato con una versione precedente del modello fisico, ReciPro lo carica comunque e mostra un avviso nella barra di stato. Per applicare il modello attuale occorre ricalcolare il master pattern. Con una griglia di 512, il file occupa circa 0,6–0,8 GB e si carica in circa un secondo. I file salvati prima della v.4.954 occupano circa 1,3 GB e sono ancora leggibili. Per esempio, dalla v.4.955 ReciPro usa i fattori di diffusione elastica di Kirkland per gli atomi neutri al posto di quelli di Peng. Quando si carica un file precedente, i valori di Peng vengono mantenuti senza ricalcolarli.

- Scheda **2D** : proiezione equiareale (di Lambert) di un emisfero. **Emisfero** seleziona l'emisfero proiettato (+Z / −Z).
- Scheda **3D** : una sfera con l'intensità mappata su di essa. Può essere ruotata con il mouse e un riquadro in alto a sinistra mostra gli assi cristallini sincronizzati (a/b/c). **Etichette assi** / **Frecce assi** commutano le etichette/frecce e **Vista lungo** guarda lungo l'asse di zona [u v w] inserito accanto.
- Cursori **Energia / Profondità** : selezionano la sezione di energia/profondità da visualizzare in anteprima.
- Ciascuna vista può essere inviata negli appunti con **Copia**.
- **Salva video** (scheda **3D**) : salva un video (MP4) del master pattern sferico in rotazione. Direzione di rotazione, velocità, durata, fps e qualità si impostano nella stessa finestra di dialogo «Movie setting» del [Visualizzatore struttura](5-structure-viewer.md). Ruota solo questa vista 3D; l'orientazione del cristallo (gli angoli di Eulero della finestra principale) non cambia.

![Master pattern, scheda 3D](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parametri di simulazione dinamica

![Parametri di simulazione dinamica](../assets/cap-it-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Numero di onde diffratte** : numero di fasci diffratti richiesto per il calcolo a onde di Bloch. Aumentarlo può migliorare l'accuratezza e comporta un maggior costo di calcolo. Il valore predefinito è 32. Le posizioni e le larghezze delle bande derivano dalla geometria e si vedono già con poche onde. Le intensità delle bande ne richiedono molte di più: in una prova su Si a 20 keV (una sola energia, resa pesata in profondità), le intensità calcolate con 32 fasci si discostavano fino al 27 % da quelle ottenute con 300 fasci e il metodo più accurato *dressed tail*. Con 64 fasci lo scarto arrivava ancora al 26 %. Per confrontare le intensità, aumentare il numero ad alcune centinaia e verificare che il risultato non cambi più.
- **Griglia** : risoluzione della griglia del master pattern (pixel per lato, 64–8192; predefinito 384). Una griglia più fine mostra linee più sottili e bordi delle bande più netti, ma il tempo e la memoria del master pattern crescono con il quadrato di questo valore: il master pattern da 256 richiede circa metà del tempo di quello da 384 ed è utile per i cristalli a bassa simmetria o quando la memoria è scarsa. Le griglie molto fini richiedono un'enorme quantità di memoria (con le 16 energie × 40 profondità predefinite, circa 31 GB a 2048, 118 GB a 4096 e 466 GB a 8192; circa il 70 % è il master pattern finito stesso), quindi il numero di passi in energia e profondità va ridotto drasticamente perché diventino utilizzabili. Se la memoria non basta, la barra di stato mostra «MasterPattern failed» e consiglia una griglia più piccola.
- **Intervalli di energia e profondità automatici (MC)** (attivo per impostazione predefinita) : se selezionato, il Monte Carlo imposta i due intervalli sottostanti e le loro caselle sono di sola lettura; se deselezionato, il master pattern viene costruito con gli intervalli digitati nelle caselle (vedi [Flusso di lavoro](#flusso-di-lavoro)), e tali intervalli vengono mantenuti al prossimo avvio. L'impostazione viene mantenuta al prossimo avvio. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Energia da … a … passo …** : intervallo di energia e passo su cui si integra (keV); impostato automaticamente dal risultato Monte-Carlo finché la casella precedente è selezionata.
- **Profondità da … a … passo …** : intervallo di profondità e passo su cui si integra (nm), misurato come lunghezza del percorso lungo la direzione di uscita; impostato anch'esso automaticamente. Le profondità automatiche non sono equispaziate, quindi le caselle mostrano come riferimento il punto meno profondo, l'estremo superiore e il primo intervallo. Per ottenere profondità equidistanti con il passo specificato, disattivare la selezione automatica degli intervalli e inserire i valori.
- **Assorbimento non locale** : calcola separatamente per ogni direzione come la diffusione termica diffusa attenua le onde elettroniche nel cristallo. Il risultato può essere più accurato, ma il calcolo del master pattern richiede molto più tempo.
- **Sorgente non locale** (attivo per impostazione predefinita) : sostituisce la sorgente di retrodiffusione localizzata sui siti atomici con la forma non locale del potenziale assorbente (U'_back integrato sull'emisfero posteriore). Entrambe usano la stessa sezione d'urto fisica: è un cambio di modello, non un fondo additivo.
- **Profondità della sorgente (MC)** : quale evento Monte Carlo definisce la profondità della sorgente coerente di retrodiffusione usata nella pesatura (energia × profondità): l'ultimo evento anelastico (predefinito), l'ultimo evento di trasporto di qualsiasi tipo, o l'ultima decoerenza. In quest'ultimo caso un evento azzera la sorgente solo se è abbastanza localizzato da lasciare nel campione l'informazione su quale atomo ha diffuso: gli elastici con la probabilità termico-diffusa 1 − exp(−2B s²) del fattore di Debye–Waller (la diffusione di Bragg coerente no), gli anelastici sempre per eccitazioni di core o ad alta perdita e, per eccitazioni di valenza, solo con la frazione il cui trasferimento di impulso supera il taglio plasmonico q_c = ω_p/v_F (plasmoni e coppie elettrone–lacuna delocalizzate conservano lo stato di Bloch). Sorgenti più superficiali portano una modulazione di Kikuchi più debole: l'ultima opzione fissa il fondo diffuso con il solo trasporto, senza parametri liberi. Il cambio ricampiona solo gli elettroni salvati, senza ripetere il Monte Carlo.
- **Il contrasto cala con la perdita di energia** è attivo per impostazione predefinita. La scelta viene conservata al riavvio, il valore di $E_c$ no. $E_c$ vale 0,8 keV con la gaussiana asimmetrica e 0,9 keV con l'istogramma e A per singolo elettrone. Per ogni intervallo di energia il contrasto di Kikuchi viene moltiplicato per $A(E) = \exp[-(E_0 - E)/E_c]$, dove $E_0$ è l'energia del fascio ed $E$ quella di uscita. La parte persa confluisce in un fondo uniforme mediato sulle direzioni, lasciando invariata la luminosità in assenza di contrasto delle bande. Gli elettroni che hanno perso molta energia contribuiscono poco al contrasto delle bande di Kikuchi più nitide. Senza la correzione, ogni intervallo di energia conserva il pieno contrasto. In una prova su Si004 a 20 kV, con distribuzione gaussiana delle energie e pesi mediati sul rivelatore, la mediana fra le riflessioni del rapporto fra la larghezza di banda calcolata e quella per elettroni monocromatici a $E_0$ era circa 1,12. $E_c$ è un parametro efficace che regola l'attenuazione, più forte per valori più piccoli, e non una costante del materiale. Il valore predefinito di 0,8 keV per la gaussiana asimmetrica deriva da una calibrazione, nelle condizioni di calcolo originali, sulle larghezze delle bande di un pattern del Si misurato a 20 kV (dati Si004, rapporto fra lunghezze d'onda effettive α ≈ 1,017). I valori calibrati dipendono dal materiale e dalle riflessioni scelte. Per la botallackite si sono ottenuti circa 0,43–0,71 keV a seconda delle riflessioni. Per confronti quantitativi delle larghezze di banda, ricalibrare $E_c$ ogni volta che cambia la griglia di energia e profondità, il metodo di sintesi o la metrica di valutazione. Modificando $E_c$ si aggiornano solo i pesi degli intervalli esistenti, senza ricalcolare il master pattern né ripetere la simulazione Monte Carlo.
- **Strato amorfo superficiale** : spessore (nm) di uno strato superficiale non cristallino (ossido nativo, contaminazione, danno da lucidatura o da assottigliamento ionico). Gli elettroni la cui sorgente coerente di retrodiffusione si trova nello strato non portano modulazione di Kikuchi e sono aggiunti come contributo uniforme mediato in direzione, con la ponderazione in energia selezionata. La profondità delle sorgenti sotto lo strato si misura dall'interfaccia fra cristallo e strato. Per approssimare il trasporto degli elettroni attraverso lo strato si usano la composizione e la densità del cristallo. Il valore 0 disattiva l'opzione. La modifica ridistribuisce in classi gli elettroni salvati senza ripetere la simulazione Monte Carlo.
- **Pesare con la risposta del fosforo** (attivo per default, E_dead = 2 keV) : pesa ogni elettrone Monte Carlo con la resa luminosa di uno schermo al fosforo, φ(E) = max(0, E − E_dead), invece di contare ogni elettrone una volta. Gli elettroni di energia più alta lasciano il campione inclinato più in avanti, quindi la pesatura riduce il gradiente di intensità dall'alto in basso del pattern (per Si a 20 kV da circa 2,5 a 1,7 sul rivelatore) e attenua leggermente gli assi di zona. Si applica al binning sul piano del rivelatore e alla distribuzione di energia per bin; la modifica ri-raggruppa gli elettroni salvati senza rieseguire il Monte Carlo. Disattivare per un rivelatore diretto che conta gli elettroni. E_dead è l'energia dello strato morto (soglia) del fosforo; valori tipici 0–3 keV per uno schermo P43 con rivestimento di alluminio.
- **Energy filter  E >** (keV, valore predefinito 0, filtro disattivato) simula un filtro passa-alto ideale davanti al rivelatore. Se la soglia è positiva e inferiore all'energia incidente, il filtro esclude gli elettroni con energia di uscita minore o uguale alla soglia. Una soglia pari o superiore all'energia incidente disattiva il filtro. La modifica ridistribuisce in classi gli elettroni salvati senza ripetere la simulazione Monte Carlo né ricostruire il master pattern.
- **Distribuzione di energia da istogramma MC** (disattivato per impostazione predefinita) : costruisce la distribuzione dell'energia di uscita di ogni bin di direzione dall'istogramma Monte Carlo grezzo (pesato con φ, ripartito linearmente tra le due fette di energia vicine del master pattern) invece che da una gaussiana asimmetrica adattata alla media e alle dispersioni dei due lati. L'approssimazione gaussiana può sottostimare il picco vicino all'energia del fascio di un fattore 2–3, e far apparire le bande più larghe. Attivandolo, anche l'A(E) di **Il contrasto cala con la perdita di energia** viene applicato a ogni elettrone alla sua energia di uscita prima di ripartirlo tra le fette di energia, invece di essere valutato alle energie delle fette. In modalità istogramma + A per elettrone, finché E_c non viene modificato passa al valore provvisorio di 0,9 keV ricavato dalla mediana delle larghezze di 18 bande fisse Si004 a 20 kV; altre misure (ad esempio la correlazione dell’intera immagine) danno valori diversi. Dopo aver modificato E_c, il valore inserito viene mantenuto quando si cambia distribuzione. La modifica ridistribuisce in classi gli elettroni memorizzati senza ripetere il Monte Carlo.

---

## Pattern EBSD

![Pattern EBSD](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

Il pannello centrale mostra il pattern EBSD (a bande di Kikuchi) per l'orientazione corrente del cristallo. La barra sopra il pattern controlla che cosa viene disegnato e come viene copiato.

- **EBSD dinamico** : proietta sul rivelatore il master pattern costruito; deselezionata resta solo lo sfondo.
- **Overlay** : disegna le linee di Kikuchi, gli indici e il contorno del rivelatore configurati nella scheda **Overlay**.
- **Immagine sperimentale** : sovrappone l'immagine sperimentale caricata (vedi sotto).
- **Inverti S-D** : specchia il pattern e tutti i suoi overlay da sinistra a destra. Deselezionata (impostazione predefinita) è la vista dal rivelatore verso il campione, cioè il pattern come lo registra una telecamera EBSD; selezionala solo se la tua immagine sperimentale ha la chiralità opposta.
- **Risoluzione** (mm/px) e **Dimensioni (L×A)** (px) : risoluzione e dimensioni della vista visualizzata.
- **Salva** : salva il pattern in un file, con l'intervallo e la risoluzione selezionati accanto. Il formato (PNG / TIFF / EMF / SVG / PDF) si sceglie nella finestra di salvataggio. EMF, SVG e PDF mantengono le linee di Kikuchi e le etichette degli indici come vettori. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** scrive, invece di un'immagine, le intensità grezze sulla griglia di pixel del rivelatore. Le sue righe di intestazione `#` registrano le condizioni (cristallo, griglia e dimensione dei pixel del rivelatore, tensione, inclinazioni del rivelatore e del campione in gradi, X/Y/Z del rivelatore, …) e il minimo e il massimo. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - Un TIFF viene scritto in scala di grigi a 16 bit (non quantizzato a 256 livelli) quando l'intervallo è **Rivelatore**, **EBSD dinamico** è visualizzato e nessuna immagine sperimentale è sovrapposta (nessuna è caricata, oppure **Immagine sperimentale** è deselezionata). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> In tal caso gli **Overlay** vengono omessi qualunque sia la loro casella, e i valori dei pixel sono il pattern mappato linearmente dal proprio minimo–massimo su 0–65535 (il minimo e il massimo usati sono riportati nella barra di stato; usare l'esportazione csv se servono valori assoluti).
- **Copia** : copia il pattern negli appunti, con l'intervallo e il formato selezionati accanto.
  - **Vista corrente** copia l'area attualmente visualizzata (con spostamento e zoom correnti); **Rivelatore** copia solo l'area del rivelatore, nel qual caso il riquadro giallo viene omesso così che l'immagine termini esattamente al bordo del rivelatore.
  - **emf** copia un Enhanced Metafile mantenendo vettoriali le linee di Kikuchi e le etichette degli indici; **bmp** rasterizza tutto.
  - **Adatta alla risoluzione del rivelatore** copia di norma un pixel dell'immagine per ogni pixel del rivelatore. Se l'opzione è disattivata, usa la risoluzione dello schermo. In entrambi i casi, se il lato maggiore supera 4096 px, l'immagine viene ridotta in proporzione fino a tale limite.

### Immagine simulata

Prima che venga costruito il primo master pattern, sono disattivate solo le righe di visualizzazione sottostanti (distribuzioni BSE e sezione, luminosità e contrasto, colore); le impostazioni del Monte Carlo (**Profondità della sorgente (MC)**, **Il contrasto cala con la perdita di energia**, **Strato amorfo superficiale**, **Pesare con la risposta del fosforo**, **Energy filter E >**, **Distribuzione di energia da istogramma MC**) si possono modificare fin dall'inizio. <!-- 261106Cl 作者の決定 F16 -->

- **Con distribuzioni angolari/energetiche BSE** (attivo per impostazione predefinita) : se selezionata, il pattern viene composto pesando con la distribuzione dei BSE (energia, profondità, direzione) anziché con una singola sezione.
- **Energia** / **Profondità** : quando l'opzione precedente è disattivata, seleziona la sezione di energia/profondità da visualizzare.
- **Luminosità** (**Min** / **Max**), **Contrasto**, **Polarità**, **Colore** : i punti di nero e di bianco del pattern simulato come percentuale dell'intervallo di visualizzazione (cursori lineari), l'ampiezza di tale intervallo, la sua polarità e la scala dei colori. Con Contrasto 0 l'intervallo di visualizzazione coincide con l'intervallo di intensità del pattern stesso; -1 lo allarga di dieci volte (contrasto dieci volte più debole) e +1 lo restringe a un decimo, mantenendo fisso il centro.
- **Appiattire il fondo** (**FWHM**, px; disattivo per default, 100 px) : sottrae al pattern simulato una copia sfocata con una gaussiana, rimuovendo la distribuzione di luminosità a variazione lenta così da confrontare bande e assi di zona con un pattern sperimentale corretto per il fondo. La larghezza a metà altezza è in pixel del rivelatore e non dipende dallo zoom. Agisce sull'immagine visualizzata e sull'export PNG/TIFF; l'export CSV mantiene i valori grezzi.

### Immagine sperimentale

![Immagine sperimentale](../assets/cap-it-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Rilascia un file immagine EBSD (TIFF, PNG, BMP o JPEG; i TIFF a 16 bit sono letti a piena profondità) in un punto qualsiasi della finestra per caricarlo come pattern sperimentale. Viene disegnato sull'area del rivelatore — sopra il pattern simulato e sotto gli overlay delle linee di Kikuchi — così da poter confrontare direttamente simulazione e misura. Il caricamento porta inoltre **Width** e **Height** del rivelatore alle dimensioni dell'immagine.

- **Luminosità** (**Min** / **Max**), **Contrasto** : i punti di nero e di bianco dell'immagine sovrapposta come percentuale del suo intervallo di visualizzazione, e l'ampiezza di tale intervallo (cursori lineari, stessa convenzione del pattern simulato). Agiscono solo sull'immagine sperimentale.
- **Appiattire il fondo** (**FWHM**, px; disattivo per default, 100 px) : sottrae all'immagine sperimentale una sua copia sfocata con una gaussiana, rimuovendone la distribuzione di luminosità a variazione lenta. I cursori di intensità agiscono quindi sui valori appiattiti.
- **Adatta all'immagine** regola **Min**, **Max** e **Contrasto** del pattern simulato in modo che al 2° e al 98° percentile della distribuzione delle intensità corrispondano gli stessi livelli di grigio dei rispettivi percentili dell'immagine sperimentale. L'uso dei percentili rende l'adattamento indipendente dall'orientazione trovata e poco sensibile a un fondo uniforme o a pochi pixel luminosi sugli assi di zona. Polarità, Colore e le due opzioni **Appiattire il fondo** restano invariati. Prima di premere il pulsante, appiattire il fondo di entrambe le immagini o di nessuna delle due.
- **Opacità** : opacità dell'immagine sovrapposta, da 0 (invisibile) a 100 % (opaca). Riducila per vedere il pattern simulato sottostante.

L'orientazione che spiega l'immagine viene poi cercata con uno dei due motori.

- **Ricerca Radon** : confronta modelli cinematici di bande di Kikuchi con la mappa di Radon (rilevazione di rette) dell'immagine sperimentale. Funziona senza master pattern; se ne esiste uno, i candidati vengono riordinati combinando il punteggio di Radon con la ZNCC robusta (correlazione incrociata normalizzata a media nulla) rispetto al pattern simulato.
- **Ricerca a dizionario** genera dal master pattern dinamico i pattern per una griglia di orientazioni e li confronta con l'immagine sperimentale mediante ZNCC robusta. L'ordinamento dei candidati tiene conto sia del punteggio di Radon sia della ZNCC. Occorre un master pattern. Il tempo di ricerca dipende dalle impostazioni e dal computer.

**Trova candidati di orientazione** avvia la ricerca con il metodo selezionato ed elenca fino a 10 candidati, a partire dal migliore. Se è disponibile un master pattern, l'orientazione del primo candidato viene ulteriormente affinata per correlazione tra immagini. La tabella riporta le colonne seguenti.

| Colonna | Significato |
|---------|-------------|
| **#** | Posizione (0 = migliore) |
| **Score** | Valore *z* dell'evidenza di bande Radon |
| **Bands** | Bande associate / bande previste nel campo visivo (solo per la ricerca Radon, 0/0 per la ricerca a dizionario) |
| **ZNCC** | Correlazione con il pattern simulato |
| **Strong bands (hkl)** | Indici delle bande accoppiate (solo ricerca Radon) |

**Un clic su una riga applica l'orientazione all'intero programma**. Il pattern simulato viene ridisegnato sotto l'immagine sperimentale e l'orientazione del cristallo si aggiorna in tutte le altre finestre.

### Selezione degli assi di zona

Invece di confrontare l'intera immagine, l'orientazione si può trovare anche dalle intersezioni di bande (assi di zona) selezionate a mano sull'immagine sperimentale.

- **Zone axis** : attiva la selezione. Quando è attiva, un doppio clic sinistro sul pattern aggiunge un punto, <kbd>CTRL</kbd> + clic destro rimuove il punto entro 5 pixel dello schermo e un clic sinistro seleziona il punto entro 5 pixel dello schermo (disegnato in giallo; gli altri sono in ciano, numerati). Quando è disattivata, il doppio clic seleziona come di consueto una cella del rivelatore.
- **[u v w]** : l'indice dell'asse di zona del punto selezionato. Lasciare 0 0 0 perché sia la ricerca ad assegnarlo; digitare un indice vincola la ricerca (utile per cristalli a bassa simmetria e assi ad alti indici).
- **+ geometry** : ottimizza anche il centro del rivelatore (X, Y, Z, mm) insieme all'orientazione, minimizzando il residuo in pixel tra le posizioni previste e quelle selezionate degli assi di zona. Richiede almeno 4 punti assegnati; selezionando poi un candidato viene applicata anche la geometria raffinata.
- **Find** : cerca le orientazioni che spiegano gli assi di zona selezionati (almeno 2 punti; tre di solito bastano, due sono ambigui). La tolleranza angolare è di 2°, riprovata a 5° se non si trova nulla. Fino a 10 candidati vengono scritti nella stessa tabella dei candidati e, facendo clic su una riga, vengono applicati come sopra.
- **Clear** : rimuove tutti i punti selezionati, gli indici digitati e i candidati dell'ultima ricerca per assi di zona (senza annullamento). Caricare una nuova immagine sperimentale ha lo stesso effetto.

**Calibra geometria** raffina la geometria del rivelatore — centro del pattern (PC) e distanza del rivelatore (DD) — alternandola con l'orientazione, massimizzando la ZNCC tra pattern simulato e sperimentale. Richiede il master pattern, mantiene fissa l'inclinazione del rivelatore e riscrive il risultato nei campi **Coord. centro rivelatore** X/Y/Z, mantenendo il rivelatore sul lato (+Y o −Y) in cui era stato posto. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> Se durante la scansione al SEM lo spostamento del centro del pattern è sufficientemente piccolo, si può usare per tutta la serie di immagini la calibrazione ottenuta all'inizio dell'esperimento.

---

## Vedi anche

- [Traiettorie elettroniche](8-electron-trajectory.md) — Simulazione Monte-Carlo delle traiettorie elettroniche / dei BSE usata per la pesatura angolare/energetica/in profondità.
- [Simulatore di diffrazione](7-diffraction-simulator/index.md) — diffrazione elettronica dinamica (a onde di Bloch).
- [Appendice A1. Sistemi di coordinate](appendix/a1-coordinate-system/2-diffraction.md) — definizioni dei sistemi di coordinate del campione/rivelatore.
