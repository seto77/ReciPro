# Simulazione STEM

La simulazione **STEM (Scanning Transmission Electron Microscopy)** calcola immagini di microscopia elettronica a trasmissione a scansione con il metodo delle onde di Bloch.

![Simulatore in modalità STEM](../../assets/cap-it-auto/FormImageSimulator-stem.png)

> Questa pagina elenca tutte le impostazioni che compaiono a destra quando **Modalità immagine = STEM**. Per i controlli di visualizzazione del risultato, luminosità e normalizzazione a sinistra, vedere la [pagina panoramica](index.md). Solo il **bersaglio di visualizzazione** specifico dello STEM è ripetuto di seguito.

---

## Panoramica

Un fascio elettronico convergente viene fatto scansionare sul campione, e gli elettroni trasmessi e diffusi in ciascuna posizione di scansione vengono raccolti da rivelatori anulari. ReciPro calcola l'immagine STEM con il metodo delle onde di Bloch (calcolo dinamico).

### Flusso di calcolo

1. Risolvere la diffrazione dinamica per le direzioni di incidenza della sonda convergente, con uno dei due [metodi di calcolo](#calculation-methods).
2. Integra l'intensità diffusa sull'intervallo angolare del rivelatore.
3. È possibile calcolare sia il contributo elastico sia quello della diffusione termica diffusa (TDS).

Vedere [Appendice A3.4 — Calcolo STEM](../appendix/a3-bloch-wave/stem.md) per la teoria.

---

## Tipi di rivelatore

| Rivelatore | Intervallo angolare | Contributo principale | Contrasto |
|----------|-------------|-------------------|----------|
| **BF** (campo chiaro) | 0 – angolo di convergenza | Elastico | Contrasto di fase |
| **ABF** (campo chiaro anulare) | Parte interna dell'angolo di convergenza | Elastico | Sensibile agli elementi leggeri |
| **LAADF** (campo scuro anulare a basso angolo) | Appena oltre l'angolo di convergenza | Elastico + TDS | Sensibile alla deformazione |
| **HAADF** (campo scuro anulare ad alto angolo) | Ben oltre l'angolo di convergenza | TDS (anelastico) | Contrasto-Z ($\propto Z^2$) |

> **Impostazioni tipiche del rivelatore** (ciascuna disponibile con un clic dal menu contestuale delle opzioni STEM, tutte con angolo di convergenza α = 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## Parametri del campione

![Parametri del campione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Spessore** : spessore del campione (nm). Questo valore viene ignorato nella modalità **Immagine seriale**.

---

## Condizioni TEM

![Condizioni TEM](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parametro | Descrizione | Predefinito / tipico |
|-----------|-------------|-------------------|
| **Tensione di accel.** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Tensione di accelerazione (kV). La lunghezza d'onda dell'elettrone corretta relativisticamente è mostrata accanto | 200 kV |
| **Defocus Δf** | Defocalizzazione della lente obiettivo (che forma la sonda) (nm) | −57.8 nm |
| **Cs** | Coefficiente di aberrazione sferica (mm). Influenza la dimensione della sonda | 0.5–1.0 mm |
| **Cc** | Coefficiente di aberrazione cromatica (mm) | 1.0–2.0 mm |
| **ΔV** | Larghezza a metà altezza della dispersione di energia degli elettroni (eV) | 0.5–2.0 eV |

> **β (semiangolo di illuminazione) è disabilitato in modalità STEM**, perché l'angolo di convergenza α ne assume il ruolo. Defocus e Cs entrano nella sonda attraverso la stessa funzione di aberrazione $\chi$ dell'HRTEM (Δf negativo = sottofocalizzazione; vedere [Simulazione HRTEM](1-hrtem-simulation.md#tem-conditions)). Anche qui funziona il menu contestuale di **Condizioni TEM** (azzeramento delle aberrazioni, defocus di Scherzer, preimpostazioni di microscopio).

---

## Opzioni STEM (ottiche)

![Opzioni STEM (ottiche)](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Imposta la geometria della sonda convergente e del rivelatore anulare. Ogni angolo è anche mostrato a destra convertito in un raggio nello spazio reciproco $\sin\theta/\lambda$ (nm⁻¹).

| Parametro | Descrizione | Predefinito / tipico |
|-----------|-------------|-------------------|
| **Semiang. conv. α** | Semiangolo della sonda convergente (mrad). Valori maggiori danno una sonda più fine e modificano il contrasto di diffrazione | 25 mrad (predefinito); 15–25 mrad |
| **Rivelatore anulare — Interno** | Semiangolo di raccolta interno del rivelatore anulare (mrad). Il segnale all'interno di questo angolo è escluso | 0 (predefinito); BF: 0, HAADF: 80 |
| **Rivelatore anulare — Esterno** | Semiangolo di raccolta esterno del rivelatore anulare (mrad). Il segnale all'esterno di questo angolo è escluso | 20 (predefinito); BF: 5, HAADF: 250 |
| **Dim. efficace della sorgente (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Dimensione effettiva della sorgente di elettroni (pm). Viene applicata dopo il calcolo come convoluzione gaussiana di ogni immagine Elastico / TDS / EDX. Valori maggiori sfocano l'immagine e riducono il contrasto dei dettagli fini | 20 pm (predefinito) |

Gli angoli del rivelatore si applicano solo all'immagine STEM di riferimento (Elastico / TDS / Elastico & TDS); le mappe STEM-EDX non li utilizzano. I valori predefiniti valgono solo al primo avvio; successivamente vengono ripristinati gli ultimi valori utilizzati.

---

## Opzioni STEM (simulazione)

![Opzioni STEM (simulazione)](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Metodo** : come viene calcolata l'immagine: **Auto** (predefinito), **Matrice comune** o **Per direzione**. Vedere [Metodi di calcolo](#calculation-methods). La riga che inizia con «→» mostra il metodo per le condizioni attuali: per Matrice comune, il numero di matrici (prima che la simmetria del cristallo lo riduca) e la loro dimensione (il numero di fasci in una matrice); per Per direzione, il motivo per cui Matrice comune non può essere usata, se c'è. I campi che il metodo non usa sono nascosti; le impostazioni la cui modifica potrebbe rendere possibile Matrice comune restano visibili.
- **Strati HOLZ** (solo Matrice comune) : numero di zone di Laue di ordine superiore incluse su ciascun lato della zona di ordine zero, **Auto** (predefinito) o da 0 a 3. Vedere [Strati HOLZ](#holz-layers).
- **Limite diffusione elastica** (solo Matrice comune) : massimo angolo di diffusione elastica incluso nel calcolo (mrad). Prende il posto di **Onde**: un limite più grande mette più fasci in ogni matrice e allunga il calcolo. È indipendente dall'angolo esterno del rivelatore. **Auto** include i vettori d'onda trasversali fino al bordo della sonda, $\sin\alpha/\lambda$, più 20 nm⁻¹, e almeno fino a 30 nm⁻¹; a 200 kV e α = 25 mrad corrisponde a circa 75 mrad. Quando l'anello della prima zona di Laue deve essere incluso, Auto estende il limite, se possibile. La diffusione elastica oltre il limite non è nell'immagine: con un limite di 75 mrad, l'immagine di un rivelatore da 80–250 mrad contiene solo TDS, ed è nulla per un reticolo statico. Il TDS è calcolato su tutto il rivelatore.
- **Risoluzione angolare** : passo tra le direzioni di incidenza della sonda (mrad, predefinito 0.4). Valori più piccoli campionano la sonda più finemente ma sono più lenti. Matrice comune divide i vettori del reticolo reciproco in passi uguali non più grandi di questo valore, e la riga sotto il campo mostra il risultato (per esempio `13,053 direzioni incidenti, passo 0.388 mrad`). Per direzione usa una griglia quadrata $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, di cui si calcolano solo le direzioni dentro un disco circa il 5 % più grande dell'angolo di convergenza (margine per l'interpolazione), e la riga mostra la griglia (per esempio `Griglia: 132²`). In entrambi, il numero di direzioni cresce come il quadrato di $\alpha/\Delta\alpha$. Per la convergenza misurata, vedere [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Spessore della fetta (TDS)** (solo Per direzione) : spessore della fetta del campione (nm, predefinito 1, intervallo 0.1–10) utilizzato nel calcolo dell'intensità TDS (termica diffusa, anelastica). Valori più piccoli sono più accurati ma più lenti.
- **Usato** (**Base usata** per Per direzione) : le righe in fondo al riquadro descrivono il calcolo dell'immagine visualizzata. Per Matrice comune danno il numero di matrici risolte, la loro dimensione massima, gli strati HOLZ e il limite di diffusione elastica. Una riga arancione significa che manca tutto o parte dell'anello della prima zona di Laue, anche se il suo smorzamento termico stimato è debole; le intensità in campo chiaro dei campioni spessi possono allora risultare troppo alte di diversi punti percentuali. Per Per direzione, vedere [Fasci di Per direzione](#per-direction-basis). Per i dettagli, puntare la barra di stato o usare la macro `STEM.BasisSummary()`.

---

## Metodi di calcolo {#calculation-methods}

!!! tip "Per un primo calcolo"
    Lasciare **Metodo**, **Strati HOLZ** e **Limite diffusione elastica** su **Auto**. La riga «→» mostra il metodo prima del calcolo, e le righe in fondo al riquadro mostrano che cosa è stato usato per l'immagine visualizzata. Prima di confrontare le intensità in modo quantitativo, verificare la convergenza come descritto in [Accuratezza e limiti](#method-accuracy).

| | Matrice comune | Per direzione |
|---|---|---|
| Matrici da risolvere | Una matrice condivisa da molte direzioni di incidenza | Una matrice per ogni direzione di incidenza |
| Griglia delle direzioni di incidenza | Allineata con il reticolo reciproco | Quadrata |
| Tra le direzioni | Nessuna interpolazione | Le ampiezze sono interpolate |
| Fasci in una matrice | Tutti i fasci entro **Limite diffusione elastica**, nelle zone di Laue date da **Strati HOLZ** | Circa il numero richiesto in **Onde** |
| TDS (predefinito) | Usa gli impulsi individuali delle due onde che interferiscono; integrazione numerica sulla profondità (Gauss–Legendre) | Approssimazione locale del nucleo del rivelatore; integrazione per fette |
| Si applica a | Fascio lungo un asse di zona a indici bassi e perpendicolare alla superficie del campione; parametri di spostamento isotropi o reticolo statico | Qualsiasi orientazione, parametri di spostamento anisotropi, STEM-EDX |

**Auto** usa Matrice comune quando è possibile, altrimenti Per direzione. Oltre alle condizioni della tabella, Auto richiede memoria sufficiente e una dimensione stimata delle matrici di 20 000 al massimo (con la TDS, anche un numero stimato di non più di 5000 vettori d'onda trasversali alla superficie di uscita). Se anche **Strati HOLZ** è su Auto, la zona di Laue del primo ordine è inclusa solo quando si prevede che il suo anello sia visibile. Se in questo modo le matrici diventano troppo grandi, ReciPro torna prima al limite abituale dell'angolo di diffusione elastica e poi prova con 0 strati. Se si sceglie Matrice comune e questa non può essere usata, ReciPro mostra il motivo e non calcola. La macro `STEM.RunInfo()` indica quale metodo è stato usato per l'immagine visualizzata.

**Perché molte direzioni possono condividere una matrice.** In un cristallo perfetto, le onde incidenti i cui vettori d'onda trasversali differiscono di un vettore del reticolo reciproco perpendicolare al fascio si mescolano con lo stesso insieme di onde diffratte. Le loro soluzioni sono colonne diverse di un'unica matrice di diffusione e possono essere calcolate insieme. Questo è noto come diagonalizzazione a blocchi del problema mediante la simmetria di traslazione. ReciPro ricava solo le colonne necessarie della matrice di diffusione, propagando le onde attraverso il cristallo con trasformate di Fourier veloci (FFT). Non costruisce la matrice di struttura completa e non la diagonalizza. Quando la griglia delle direzioni di incidenza è allineata con il reticolo reciproco, ogni ampiezza necessaria all'immagine è calcolata direttamente, senza interpolazione. Per la teoria e la bibliografia, vedere l'[Appendice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Esempio.** Spinello (MgAl₂O₄) lungo [001] a 200 kV, con α = 25 mrad e una risoluzione angolare di 0,4 mrad: il passo diventa 0,388 mrad e la sonda contiene 13 053 direzioni di incidenza. Con 0 strati HOLZ esse condividono 256 matrici, circa 51 direzioni ciascuna, e la simmetria del cristallo lascia 45 matrici da risolvere. Ogni matrice contiene circa 460 fasci; questa è la sua dimensione.

Con il limite automatico ogni matrice è più grande degli 80 fasci di Per direzione, ma le matrici sono molte meno e non occorre diagonalizzarle. Per questo esempio con $B$ = 0,5 Å², uno spessore di 20 nm e un'immagine in campo chiaro di 512 × 512 pixel, Matrice comune ha richiesto 2 s su un PC con processore a 16 core (AMD Ryzen 9 9950X); Per direzione ha richiesto 2 s con 80 fasci e 22 s con 300 fasci. Il rapporto dipende dal cristallo e dalle condizioni, e anche l'accuratezza delle immagini varia con il metodo e il numero di fasci.

### Accuratezza e limiti {#method-accuracy}

- Per direzione interpola le ampiezze tra le direzioni di incidenza. Questo può cambiare le intensità locali e il contrasto, soprattutto nei campioni spessi. Matrice comune non ha questo errore.
- In entrambi i metodi, una **Risoluzione angolare** grossolana rappresenta male i bordi del diaframma e del rivelatore. Questo conta soprattutto per i rivelatori in campo chiaro stretti e le grandi aberrazioni.
- Per verificare un risultato, ridurre **Risoluzione angolare** e confrontare sia la media sia il contrasto dell'immagine. Poi cambiare **Limite diffusione elastica** e **Strati HOLZ** (Matrice comune) oppure **Onde** (Per direzione).
- Nessuno dei due metodi calcola la diffrazione degli elettroni dopo la diffusione diffusa, quindi la distribuzione del TDS sull'angolo di diffusione ha un errore. La tabella confronta Matrice comune con un calcolo multislice a fononi congelati (abTEM) per Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² e 40 nm, in media su 16 posizioni della sonda. La parte elastica concordava entro l'1 % dal rivelatore in campo chiaro a quello anulare a basso angolo. Nel campo chiaro stretto (0–5 mrad), il TDS calcolato è solo il 39 % dell'intensità diffusa del riferimento; la parte diffusa vi costituisce circa il 2 % dell'intensità totale.

    | Rivelatore (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensità diffusa con fononi congelati | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

### Strati HOLZ {#holz-layers}

Con 0, il potenziale del cristallo è proiettato lungo il fascio e si calcola solo la zona di Laue di ordine zero. Con 1, la prima zona di Laue è inclusa su entrambi i lati; a parità di limite di diffusione elastica, la dimensione delle matrici diventa circa tripla e, nelle nostre prove, il calcolo ha richiesto da 2 a 11 volte più tempo. La tabella dà il rapporto tra la media dell'immagine con 0 e quella con 1 per otto cristalli lungo [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quarzo e spinello; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, fasci fino a 30 nm⁻¹ in entrambi). Mostra l'effetto degli strati, non l'errore rispetto a un esperimento.

| Rivelatore (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Media dell'immagine, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Quando le vibrazioni termiche sono deboli, più elettroni sono diffusi nell'anello HOLZ e persi dal campo chiaro. Per Al₂O₃ con $B$ = 0,2 Å², la media in campo chiaro con 0 era più alta che con 1, con una differenza che cresceva con lo spessore fino all'1,7 % a 40 nm.

**Auto** usa normalmente 0. Stima con $\exp(-B p^2/2)$ quanto resta del primo anello dopo lo smorzamento termico, dove $p$ è il raggio dell'anello per un fascio lungo l'asse di zona (nm⁻¹) e $B$ il più piccolo parametro di spostamento degli atomi (nm²; 1 Å² = 0,01 nm²). Se questo valore è 0,2 o più, prova 1 e, se anche il limite di diffusione elastica è automatico, lo estende oltre l'anello quando è possibile. Se le matrici diventassero troppo grandi o l'asse di zona non lo consente, si usa 0. Per intensità assolute ad alto angolo, confrontare con 1 e un limite di diffusione elastica più grande.

### Fasci di Per direzione {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usata** / **Fasci elastici nell’anello** : due righe in fondo al riquadro che descrivono la base di fasci dell’immagine STEM visualizzata; mostrano «—» fino al primo calcolo. La prima riga dà il numero di fasci e, in asse di zona, il numero in ogni strato *l* della zona di Laue: `l=0` è la zona di Laue di ordine zero, e *l* positivo il lato della sfera di Ewald, dove compare l’anello HOLZ (per esempio `Base usata: 305 fasci (l=-1/0/1: 92/121/92)`); fuori da un asse di zona mostra «fuori asse di zona». La seconda riga conta i fasci elastici il cui centro cade nell’anello del rivelatore, e quanti di essi sono fasci HOLZ. Su un asse di zona, una terza riga sotto indica l’anello HOLZ più basso i cui fasci possono raggiungere il rivelatore e quanti fasci della sua banda sono nella base (per esempio `Anello HOLZ 111–114 mrad (l=1): 44 di 228 fasci della banda`). La banda è l’insieme dei fasci di quello strato che una direzione di incidenza del cono della sonda eccita esattamente ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, una stima parassiale); escono tra i due angoli mostrati (dal centro al bordo del cono, per l’asse di zona esatto), quindi l’intensità elastica dell’anello raggiunge l’immagine solo attraverso di essi. Uno strato le cui riflessioni hanno tutte fattore di struttura nullo (per esempio *l* = 2 lungo Si [111]) viene saltato, anche se la diffusione multipla può ancora dargli un po’ di intensità; per celle elementari grandi la banda è stimata da un campione e marcata con «~». La seconda e la terza riga sono arancioni finché meno di metà della banda è inclusa. L’arancione è un promemoria per verificare il risultato aumentando il numero di fasci; non significa che il risultato sia sbagliato. La base predefinita prende per primi i fasci di maggiore importanza stimata e, in prove a 200 kV (convergenza di 25 mrad, rivelatore di 80–200 mrad, spessore 20–80 nm), lo scarto della media dell’immagine da un calcolo di riferimento era già piccolo prima che metà della banda fosse inclusa. Si [001] (anello a 96–99 mrad, 352 fasci di banda): 1,5 % con 300 fasci, di cui 68 della banda, e 1,0 % con 600 e 128. Au [001] (111–114 mrad, 228 fasci di banda): 2,9 % con 300 e 44, e 1,1 % con 600 e 108. Si [111] (*l* = 3, 126–129 mrad): 1,6 % con 300 e nessuno. I fasci HOLZ (*l* ≠ 0) sono presi anch’essi a coppie (g, −g) ed entrano solo quando la coppia è abbastanza importante: a 200 kV con 80 fasci, Si [001] ne prende 24 e Si [111] 36, mentre Au [001] e SrTiO₃ [001] non ne prendono nessuno. La base contiene entrambi i lati dello strato zero: i fasci candidati sono chiusi rispetto a g → −g, così lo strato −l ha tanti fasci quanti lo strato +l. Ogni coppia è ordinata secondo la somma della sua importanza al primo ordine, $\min(1, |U_g/Q_g|)$ mediata sul cerchio di convergenza, dove $Q_g$ include la variazione con la direzione di incidenza. Questo ordinamento fissa il numero di fasci in ogni strato di Laue. Lo strato zero viene poi riempito in ordine di $|g|$ per gusci interi, comprese le riflessioni proibite che la diffusione multipla nello strato zero può eccitare, quindi il totale può differire un poco dal numero richiesto. La proprietà di macro `STEM.HolzBothSides = false` torna alla base su un solo lato (soprattutto il lato della sfera di Ewald, che nelle prove dava un TDS troppo basso di qualche percento anche con molti fasci), e la proprietà sperimentale `STEM.TdsKernel` sceglie il nucleo del rivelatore del calcolo TDS. La prima riga indica queste opzioni quando sono attive. Dopo il calcolo, puntare sulla barra di stato per vedere l’intervallo di ogni strato nel piano; la funzione di macro `STEM.BasisSummary()` restituisce lo stesso dettaglio.

---

## Modalità singola/seriale

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modalità singola/seriale](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Immagine singola** : calcola una sola immagine STEM allo spessore corrente.
- **Immagine seriale** : genera una serie di immagini con spessore / defocalizzazione variati a passi (impostati con **Inizio / Passo / Num**; l'elenco sottostante può anche essere modificato direttamente).

---

## Proprietà dell'immagine

![Proprietà dell'immagine](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Dimensione (L×A)** : numero di pixel nell'immagine scansionata (predefinito 512×512). La soluzione agli autovalori e il calcolo di $I(Q)$ (fasi 1–4 nella barra di stato) non ne dipendono; interviene solo nella sintesi finale dell'immagine nello spazio reale a partire dai coefficienti $I(Q)$, il cui costo è proporzionale a pixel × numero di vettori $Q$.
- **Risoluzione** : risoluzione di campionamento (pm/px).

---

## Onde

![Onde](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Usato solo da Per direzione**; il campo è nascosto quando si applica Matrice comune. Numero di onde di Bloch richiesto per il metodo di Bethe (predefinito 80). Il costo del problema agli autovalori cresce con il cubo di questo numero. **Il valore predefinito serve per uno sguardo rapido; verificare il risultato aumentando il numero.** La tabella riporta lo scarto della media dell'immagine (TDS e totale, il maggiore tra 20 e 80 nm) rispetto a un calcolo di riferimento con 600–2000 fasci, a 200 kV con semiangolo di convergenza di 25 mrad, rivelatore di 80–200 mrad e $B$ = 0,5 Å². I singoli pixel possono scostarsi di più (33 % del massimo dell'immagine per SrTiO₃ con 80 fasci). Il riferimento stesso è incerto di circa l'1 % per Fe₃O₄. Gli scarti non diminuiscono sempre in modo regolare, quindi confrontare più di due numeri. I cristalli con cella elementare grande (ad es. ortopirosseno) possono richiederne 1000 o più. Per le immagini BF e ABF (0–10 e 11–22 mrad), i massimi errori sui pixel erano dell'1–2 % per Si e del 6–11 % per SrTiO₃ con 300 fasci, e dell'1 % e del 2–4 % con 600. Per le mappe EDX di SrTiO₃ (fino a 39 nm di spessore) erano del 3–6 % con 128 fasci e di circa l'1 % con 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Cristallo e direzione | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## Funzione di trasferimento del contrasto (STEM) {#ctf-stem}

La casella **Funzione di trasferimento del contrasto (CTF)** in **Condizioni TEM** apre la stessa finestra CTF della modalità HRTEM. In modalità STEM offre due scelte:

- **Imaging coerente** : traccia $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF e ACTF come in HRTEM, ma $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ è ricavata dalla dimensione effettiva della sorgente ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), e PCTF / ACTF sono troncate all'angolo di convergenza.
- **Imaging incoerente** : traccia la funzione di trasferimento incoerente, calcolata integrando la funzione della lente sulla sovrapposizione di due aperture formatrici della sonda (campionamento dell'apertura 192 × 192) e moltiplicando per $\exp(-2\pi^2\sigma_s^2u^2)$.

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## Bersaglio di visualizzazione STEM (lato risultato) {#stem-display-target}

![Immagine STEM](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

L'interruttore di visualizzazione in basso a sinistra della finestra seleziona quale componente di diffusione dell'immagine STEM già calcolata mostrare (commutabile senza ricalcolare).

| Bersaglio di visualizzazione | Descrizione |
|----------------|-------------|
| **Elastico** | Immagine della sola diffusione elastica |
| **TDS** | Immagine della sola diffusione termica diffusa |
| **Elastico & TDS** | Somma di elastico + TDS |
| **EDX** | Mappa dei raggi X caratteristici. La riga da mostrare (ad esempio `O-K`) si sceglie nella casella combinata sottostante, e **EDX comune** in *Normalizz.* pone i canali della stessa grandezza (canali di shell: lacune; serie di righe: fotoni X) su un unico intervallo di visualizzazione condiviso, così che passando dall'uno all'altro l'immagine non venga riscalata |

!!! note
    Tutte e tre le immagini sono ricostruite dalla parte reale della somma di Fourier, quindi **Elastico & TDS** è esattamente la somma delle altre due. Fino alla versione 4.944 veniva preso il modulo, il che rompeva questa identità e schiariva leggermente i pixel scuri. Vedi [Ricostruzione di un'immagine reale](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valori dei pixel"
    **Elastico**, **TDS** ed **Elastico & TDS** danno la frazione di elettroni incidenti che raggiunge il rivelatore, quindi un rivelatore che copre tutti gli angoli dà 1 a spessore 0. Questi valori vengono scritti nel TIFF quando **Min** / **Max** in *Normalizz.* sono deselezionati, e sono restituiti dalla funzione di macro `STEM.GetImageValues()`. Fino alla versione 4.956 si divideva per (div/2)², dove div è il numero di direzioni della sonda lungo un lato della griglia (`Grid: div²` in **Risoluzione angolare**), invece che per il numero di direzioni incidenti, per cui i valori erano circa 2,7 volte più grandi, con un fattore che dipende leggermente da div; le immagini visualizzate non cambiano. L'intervallo del rivelatore include l'angolo interno ed esclude quello esterno, così rivelatori anulari adiacenti non contano due volte un fascio elastico che cade sul loro confine.

---

## Mappe elementari STEM-EDX {#stem-edx}

![Mappe elementari STEM-EDX](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Spuntare **Calcola le mappe EDX** per calcolare le mappe dei raggi X caratteristici insieme all'immagine di tipo ADF. Non si tratta di una modalità separata: i segnali elastico, TDS ed EDX provengono tutti dalla stessa esecuzione STEM, e in seguito si passa dall'uno all'altro in [Immagine STEM](#stem-display-target) senza ricalcolare.

Non c'è un selettore di elementi. Quando la casella è spuntata viene calcolato **ogni canale elemento/guscio calcolabile per questo cristallo a questa tensione di accelerazione**, e la riga sotto la casella li elenca (ad esempio `3 mappa/e: O-K, Mg-K, Al-K`). Un canale è disponibile quando la tensione di accelerazione è nell'intervallo 30–400 kV (quello della tabella fornita), la soglia di ionizzazione si trova al di sotto di essa e il guscio è coperto dai dati forniti — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); i canali L e M sommano i sottogusci presenti. La tabella fornita memorizza per ogni canale fattori di forma di ionizzazione completamente relativistici fino a un vettore di diffusione di 16 Å⁻¹, o meno a basse tensioni di accelerazione. Non si estrapola nulla: dove il calcolo richiede un vettore di diffusione più grande di quello coperto da una riga della tabella, il fattore di forma è posto a zero e il canale è contrassegnato con ⚠ nella casella combinata EDX. Se nessun canale è disponibile, il calcolo viene rifiutato con un messaggio esplicativo invece di produrre una mappa vuota.

La griglia delle direzioni della sonda è riportata sotto **Risoluzione angolare** in *Opzioni STEM (simulazione)*; mentre **Calcola le mappe EDX** è spuntata vi si aggiunge la suddivisione consigliata, ad esempio `Griglia: 132² (consigliato: ≥48²)`. Questa griglia è determinata da **Risoluzione angolare** e dall'angolo di convergenza; vedi [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Al di sotto della suddivisione consigliata il residuo hermitiano ±q può superare la tolleranza e interrompere il calcolo, per cui il valore diventa arancione e prima dell'avvio del calcolo compare una finestra di conferma.

!!! warning "Che cosa rappresentano i valori"
    Per un canale di shell (K, L, M) la mappa è il **numero di lacune nei gusci interni generate per elettrone incidente**; non si applica alcuna resa di fluorescenza. Per una serie di righe (Kα, Kβ, Lα, Lβ, Mα), calcolata quando **Serie di righe (Kα, Lα…)** è spuntata, è il **numero di fotoni X generati per elettrone incidente**, in tutte le direzioni e prima della rivelazione: resa di fluorescenza, cascate Coster–Kronig e radiative e ramificazione delle righe (xraylib 4.2.1) sono applicate, la cascata Auger no. Entrambe sono grandezze di modello, non conteggi previsti di raggi X: l'autoassorbimento nel campione, l'angolo solido del rivelatore e l'efficienza del rivelatore **non** sono applicati. Usare le mappe per la distribuzione spaziale e per confrontare spessori o orientazioni, non per una quantificazione assoluta.

### Parametri del rivelatore (riservati)

**Autoassorbimento**, **Angolo di uscita** e **Rivelatore** sono presenti nel pannello ma disabilitati: appartengono al modello del rivelatore non ancora implementato. Sono mostrati perché il pannello non cambi disposizione quando il modello verrà introdotto. Il loro effetto futuro differisce per natura:

| Fattore | Contrasto pixel per pixel in una mappa | Rapporto tra le mappe degli elementi |
|---|---|---|
| Autoassorbimento (angolo di uscita) | **lo modifica** | **lo modifica** |
| Finestra del rivelatore / strato morto / efficienza | nessun effetto | **lo modifica fortemente** |
| Angolo solido del rivelatore, corrente del fascio, tempo di permanenza | nessun effetto | nessun effetto |

L'ultima riga spiega perché ReciPro non espone affatto la corrente del fascio né il tempo di permanenza: moltiplicano ogni pixel di ogni mappa per lo stesso numero, si cancellano in qualunque rapporto e sono invisibili dopo la normalizzazione di visualizzazione.

### Accuratezza e costo

Lo STEM-EDX usa [Per direzione](#calculation-methods) e non impone limiti aggiuntivi al numero di fasci né allo spessore della fetta. Con **Metodo** su Auto, attivare **Calcola le mappe EDX** fa quindi passare a Per direzione anche l'immagine STEM dello stesso calcolo. Per confrontare immagini con e senza EDX, usare lo stesso metodo e lo stesso numero di **Onde**.

L'accuratezza è lasciata all'utente, esattamente come per il numero di onde o la risoluzione angolare. Come riferimento, l'errore di integrazione in profondità cresce all'incirca in proporzione a **Spessore della fetta (TDS)** — circa 2–3 % a 1 nm, 4–8 % a 2 nm e 12–23 % a 4 nm (relativo al picco, SrTiO₃ a 39 nm). Dimezzare lo spessore della fetta dimezza all'incirca l'errore e raddoppia all'incirca il lavoro di integrazione in profondità.

Con aberrazioni impostate (per esempio Cs = 1 mm con defocus di Scherzer a α = 25 mrad), la fase di aberrazione oscilla rapidamente sulla griglia delle direzioni della sonda, e STEM-EDX può rifiutare il calcolo con un errore *non-Hermitian residual* anche con una griglia fine — questo rifiuto protegge la mappa da artefatti di griglia di alcuni punti percentuali. Ridurre Cs e il defocus (la media di scansione di una mappa EDX non dipende affatto dalle aberrazioni), oppure rendere la **Risoluzione angolare** decisamente più fine accettando un calcolo più lungo.

---

## Costo computazionale

La simulazione STEM è computazionalmente onerosa, quindi impostare i seguenti parametri in modo appropriato.

| Fattore | Impatto |
|--------|--------|
| **Angolo di convergenza** | Maggiore → più sovrapposizione dei dischi CBED → costo più elevato |
| **Onde di Bloch** (Per direzione) | Il costo del problema agli autovalori scala come N³ |
| **Limite diffusione elastica** (Matrice comune) | La dimensione delle matrici cresce come il suo quadrato; aumentano anche il tempo e la memoria |
| **Strati HOLZ** (Matrice comune) | Nelle nostre prove, 1 ha richiesto da 2 a 11 volte più tempo di 0 |
| **Spessore** (Matrice comune) | Maggiore → le onde si propagano per una distanza più lunga → più tempo |
| **Risoluzione angolare** | Più fine → più accurata ma il costo scala come N² |
| **Pixel dell'immagine (Dimensione)** | Solo la sintesi finale nello spazio reale (pixel × numero di vettori $Q$); le fasi 1–4 non ne dipendono |

---

## Importanza del fattore di temperatura

Per la simulazione HAADF-STEM, gli atomi devono avere un fattore di temperatura isotropo non nullo (fattore di Debye–Waller). Usare i valori noti, per esempio quelli riportati in letteratura. Se il valore è sconosciuto, per un calcolo di prova si può usare $B \approx 0.5\ \text{Å}^2$. Con un fattore di temperatura pari a zero, l'intensità TDS è nulla e l'immagine HAADF non viene calcolata correttamente.

Il modo in cui si calcola il segnale TDS dipende dal [metodo](#calculation-methods): per impostazione predefinita, Matrice comune usa gli impulsi individuali delle due onde che interferiscono, e Per direzione un'approssimazione locale del nucleo del rivelatore, meno accurata per rivelatori stretti, elementi pesanti e basse tensioni di accelerazione. Nessuno dei due metodi calcola la diffrazione dopo la diffusione diffusa. Consultare [Accuratezza e limiti](#method-accuracy) prima di usare intensità assolute.

| Rivelatore | Intervallo | Contributo principale |
|----------|-------|-------------------|
| BF, ABF | All'interno dell'angolo di convergenza | Elastico |
| LAADF, HAADF | All'esterno dell'angolo di convergenza | Anelastico (TDS) |

---

## Confronto con Dr. Probe

È stato confermato che le simulazioni STEM di ReciPro concordano strettamente con la diffusa GUI Dr. Probe (v1.10). La figura seguente confronta le due per i rivelatori BF, ABF, LAADF e HAADF su una serie di spessori (2.96–60.05 nm), sia in assenza di aberrazioni (a sinistra) sia con Cs = 0.2 mm, defocalizzazione = −25.9 nm (a destra). I due codici concordano per tutti i tipi di rivelatore e tutti gli spessori. Il confronto è stato eseguito con ReciPro v4.854, prima di modifiche successive alla base di fasci e alla normalizzazione.

![Confronto delle simulazioni STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Un rapporto più dettagliato è disponibile come PDF: [Confronto delle simulazioni STEM con la GUI Dr. Probe (v1.10) e ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Confronto con py_multislice

Le mappe STEM-EDX di ReciPro sono state verificate anche con [py_multislice](https://github.com/HamishGBrown/py_multislice), un codice multislice / fonone congelato indipendente. La figura confronta le mappe O-K, Ti-K e Sr-L di SrTiO₃ [001] a 200 kV su una serie di spessori (3,91–62,48 nm), senza aberrazioni (a sinistra) e con Cs = 0,2 mm, defocus = −25,9 nm (a destra).

![Confronto di simulazioni STEM-EDX: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Le forme normalizzate delle mappe concordano entro 1–2 % per Ti-K e Sr-L nel limite sottile. I **totali** differiscono del ±10–17 % perché i due codici prendono le sezioni d'urto di ionizzazione da fonti diverse (Bote–Salvat in ReciPro, tabelle del gruppo Allen in py_multislice). Il rapporto ReciPro / py_multislice cala inoltre con lo spessore, perché il modello assorbitivo di ReciPro rimuove gli elettroni diffusi termicamente mentre il fonone congelato continua a farli ionizzare — il che quantifica l'errore pratico dell'approssimazione assorbitiva per l'EDX.

Il rapporto completo, con le curve quantitative e l'analisi in frequenza spaziale, è disponibile in PDF: [Confronto di simulazioni STEM-EDX con py_multislice e ReciPro (v4.945, set di dati di ionizzazione v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Vedere anche

- [Simulatore HRTEM/STEM (panoramica)](index.md)
- [Simulazione HRTEM](1-hrtem-simulation.md)
- [Simulazione del potenziale](3-potential-simulation.md)
- [Appendice A3.4 — Calcolo STEM](../appendix/a3-bloch-wave/stem.md)
