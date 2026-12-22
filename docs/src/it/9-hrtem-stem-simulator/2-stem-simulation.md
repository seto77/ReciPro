# Simulazione STEM

La simulazione **STEM (Scanning Transmission Electron Microscopy)** calcola immagini di microscopia elettronica a trasmissione a scansione con il metodo delle onde di Bloch.

![Simulatore in modalità STEM](../../assets/cap-it-auto/FormImageSimulator-stem.png)

> Questa pagina elenca tutte le impostazioni che compaiono a destra quando **Modalità immagine = STEM**. Per i controlli di visualizzazione del risultato, luminosità e normalizzazione a sinistra, vedere la [pagina panoramica](index.md). Solo il **bersaglio di visualizzazione** specifico dello STEM è ripetuto di seguito.

!!! tip "Per un primo calcolo"
    1. Nella finestra principale scegli il cristallo e la direzione del fascio. Seleziona **STEM**.
    2. Imposta la tensione di accelerazione, il semiangolo di convergenza, gli angoli interno ed esterno del rivelatore e lo spessore del campione.
    3. Lascia il metodo, gli strati HOLZ e il limite di diffusione elastica su **Auto**. Per l’EDX seleziona **Calcola le mappe EDX**.
    4. Verifica il metodo previsto nella riga sotto le impostazioni del metodo e premi **Simula**.
    5. Controlla le impostazioni usate sotto i comandi e gli avvisi nella barra di stato. Prima di confrontare le intensità, verifica la convergenza come indicato in [Accuratezza e limiti](#method-accuracy).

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

> **Impostazioni tipiche del rivelatore** (ciascuna disponibile con un clic dal menu contestuale delle opzioni STEM; i valori sono per un semiangolo di convergenza α di circa 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Queste impostazioni cambiano solo gli angoli del rivelatore; α non viene modificato. L’ABF (12–24 mrad) cade dentro il disco di campo chiaro solo se α è di 24 mrad o più, come per una sonda con correzione delle aberrazioni (Cs ≈ 0). Se si aumenta α con il valore predefinito Cs = 1 mm, la barra di stato può avvertire che la **Risoluzione angolare** è troppo grossolana; vedere [Accuratezza e limiti](#method-accuracy).

---

## Parametri del campione

![Parametri del campione](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Spessore** : spessore del campione (nm). Questo valore viene ignorato solo se in modalità **Immagine seriale** è selezionato **Spessore (nm)**.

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
| **Semiang. conv. α** | Semiangolo della sonda convergente (mrad). Se le aberrazioni sono piccole, un semiangolo maggiore rende la sonda più fine. Variare l'angolo modifica anche il contrasto di diffrazione. Vedere [Semiangolo di convergenza consigliato](#recommended-alpha) | 10 mrad (predefinito); circa 10 mrad senza correttore di aberrazioni (Cs ≈ 1 mm), 20–30 mrad con correttore |
| **Rivelatore anulare — Interno** | Semiangolo di raccolta interno del rivelatore anulare (mrad). Il segnale all'interno di questo angolo è escluso | 80 (predefinito, HAADF); BF: 0 |
| **Rivelatore anulare — Esterno** | Semiangolo di raccolta esterno del rivelatore anulare (mrad). Sono esclusi i segnali ad angoli pari o superiori a questo valore | 250 (predefinito, HAADF); BF: 5 |
| **Dim. efficace della sorgente (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Dimensione effettiva della sorgente di elettroni (pm). Ogni immagine elastica, TDS o EDX viene convoluta con una gaussiana di questa larghezza, anche se inferiore a un pixel. Valori maggiori sfocano l'immagine e riducono il contrasto dei dettagli fini | 20 pm (predefinito) |

Gli angoli del rivelatore si applicano solo all'immagine STEM di riferimento (Elastico / TDS / Elastico &TDS); le mappe STEM-EDX non li utilizzano. I valori predefiniti valgono solo al primo avvio; successivamente vengono ripristinati gli ultimi valori utilizzati. In un microscopio, gli angoli interno ed esterno di un rivelatore anulare non si possono cambiare in modo indipendente: entrambi variano con la lunghezza di camera, e il loro rapporto è fissato dal rivelatore. Inserire la coppia di angoli corrispondente alla lunghezza di camera usata nell'esperimento.

### Semiangolo di convergenza consigliato {#recommended-alpha}

Cs è una proprietà della lente obiettivo e non si può cambiare in un esperimento, mentre il semiangolo di convergenza α è scelto dallo sperimentatore (con il diaframma del condensatore e le impostazioni delle lenti). Un α maggiore non dà sempre una sonda più fine: oltre un certo angolo, l'aberrazione sferica allarga la sonda. Una scelta comune è la condizione di Scherzer per lo STEM (Kirkland), che dà la sonda più fine per un dato Cs e una data lunghezza d'onda λ:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Ogni cella riporta α_opt (mrad) / Δf_opt (nm; negativo: sottofuoco).

- Con queste impostazioni, la **Risoluzione angolare** predefinita di 0,4 mrad impedisce alle sonde ripetute di sovrapporsi (vedere [Accuratezza e limiti](#method-accuracy)) fino a uno spessore di circa 200 nm o più. Il defocus predefinito, −57,8 nm, è il defocus di Scherzer in HRTEM per 200 kV e Cs = 1 mm ed è vicino a Δf_opt.
- Con un α maggiore, la sonda è più larga anche nell'esperimento, e il calcolo richiede una risoluzione angolare più fine.
- Con un correttore di aberrazioni (Cs di pochi µm o meno), la formula dà 50 mrad o più, ma in pratica le aberrazioni di ordine superiore (come C5), che ReciPro non include, limitano α a circa 20–30 mrad. Con Cs ≈ 0, la sonda si allarga soprattutto nello spessore ($R \approx t\alpha$); a 200 kV e α = 25 mrad, 0,4 mrad bastano fino a circa 120 nm.
- Il miglior α in un esperimento dipende anche dalla dimensione della sorgente, dall'aberrazione cromatica e dallo scopo; in ABF, ad esempio, α deve essere almeno pari all'angolo esterno del rivelatore.

---

## Opzioni STEM (simulazione)

![Opzioni STEM (simulazione)](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Metodo** consente di scegliere fra **Auto** (predefinito), **Matrice comune** e **Per direzione**. Vedere [Metodi di calcolo](#calculation-methods). La riga sotto le impostazioni del metodo indica il metodo usato nelle condizioni attuali. Con **Matrice comune** mostra il numero di matrici prima della riduzione per simmetria e le loro dimensioni (numero di fasci per matrice). Con **Per direzione** segnala l'eventuale motivo per cui non si può usare **Matrice comune**. I campi inutilizzati sono nascosti, tranne quelli che consentono di modificare le condizioni per poter usare **Matrice comune**.
- **Strati HOLZ** (solo Matrice comune) : numero di zone di Laue di ordine superiore incluse su ciascun lato della zona di ordine zero, **Auto** (predefinito) o da 0 a 8. Vedere [Strati HOLZ](#holz-layers).
- **Limite diffusione elastica** (solo Matrice comune) indica l'angolo massimo di diffusione elastica incluso nel calcolo (mrad). Sostituisce **Onde**. Un limite più alto include più fasci in ciascuna matrice e allunga i tempi di calcolo. Il limite è indipendente dall'angolo esterno del rivelatore. Con **Auto** si includono i vettori d'onda trasversali fino a 20 nm⁻¹ oltre il bordo della sonda, $\sin\alpha/\lambda$, e comunque almeno fino a 30 nm⁻¹. A 200 kV e α = 25 mrad il limite è di circa 75 mrad. Se si calcolano anche le mappe EDX, il limite aumenta di 10–30 nm⁻¹ a seconda dell'ampiezza delle vibrazioni termiche degli atomi (in questo esempio si arriva a circa 100–150 mrad, vedere [Accuratezza e costo](#edx-accuracy)). Se la memoria è insufficiente, il limite effettivo può essere inferiore. Se occorre includere l'anello di una zona di Laue di ordine superiore, **Auto** estende il limite quando possibile (vedere [Strati HOLZ](#holz-layers)). La diffusione elastica oltre il limite non contribuisce all'immagine. Con un limite di 75 mrad, l'immagine ottenuta con un rivelatore da 80–250 mrad è dovuta alla sola TDS ed è nulla per un reticolo statico. La TDS si calcola su tutto il rivelatore.
- **Risoluzione angolare** : passo tra le direzioni di incidenza della sonda (mrad, predefinito 0.4). Valori più piccoli campionano la sonda più finemente ma sono più lenti. Con **Matrice comune** i vettori del reticolo reciproco vengono suddivisi in passi uguali, al massimo pari a questo valore. La riga sotto il campo mostra il risultato (per esempio `13,289 direzioni incidenti, passo 0.388 mrad`). Lungo un asse di zona normale alla superficie del campione, **Per direzione** usa una griglia allineata dello stesso tipo, purché tutte le riflessioni usate, comprese quelle HOLZ, cadano su di essa; altrimenti usa una griglia quadrata $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, di cui si calcolano solo le direzioni dentro un disco circa il 5 % più grande dell'angolo di convergenza (margine per l'interpolazione). La riga mostra allora la suddivisione della griglia quadrata (per esempio `Griglia: 132²`). In entrambi i metodi, il numero di direzioni cresce come il quadrato di $\alpha/\Delta\alpha$. Per la convergenza misurata, vedere [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Spessore della fetta (TDS)** (solo Per direzione) : spessore della fetta del campione (nm, predefinito 1, intervallo 0.1–10) utilizzato nel calcolo dell'intensità TDS (termica diffusa, anelastica). Valori più piccoli rendono più fine l'integrazione in profondità e aumentano il tempo di calcolo.
- **Matrici usate** (**Base usata** con **Per direzione**). Le righe in fondo al riquadro descrivono il calcolo dell'immagine visualizzata. Con **Matrice comune** indicano il numero di matrici risolte, la loro dimensione massima, gli strati HOLZ e il limite di diffusione elastica. Una riga arancione segnala che manca in tutto o in parte l'anello della zona di Laue che la selezione automatica ha individuato come significativa (di solito quella del primo ordine), sebbene lo smorzamento termico stimato sia debole. Nei campioni spessi le intensità in campo chiaro possono allora risultare sovrastimate di alcuni punti percentuali. Per l'altro metodo vedere [Selezione dei fasci con il metodo Per direzione](#per-direction-basis). Per i dettagli, portare il puntatore sulla barra di stato o usare la macro `STEM.BasisSummary()`.

---

## Metodi di calcolo {#calculation-methods}

| | Matrice comune | Per direzione |
|---|---|---|
| Matrici da risolvere | Una matrice condivisa da molte direzioni di incidenza | Una matrice per ogni direzione di incidenza |
| Griglia delle direzioni di incidenza | Allineata con il reticolo reciproco | Allineata con il reticolo reciproco con incidenza lungo un asse di zona normale alla superficie, se tutte le riflessioni usate cadono su di essa; altrimenti quadrata |
| Tra le direzioni | Nessuna interpolazione | Nessuna interpolazione sulla griglia allineata; sulla griglia quadrata le ampiezze sono interpolate |
| Fasci in una matrice | Tutti i fasci entro **Limite diffusione elastica**, nelle zone di Laue date da **Strati HOLZ** | Circa il numero richiesto in **Onde** |
| TDS (predefinito) | Usa gli impulsi individuali delle due onde che interferiscono; integrazione numerica sulla profondità (Gauss–Legendre) | Approssimazione locale del nucleo del rivelatore; integrazione per fette |
| Si applica a | Fascio lungo un asse di zona a indici bassi e perpendicolare alla superficie del campione. Richiede la libreria di calcolo nativa di ReciPro | Qualsiasi orientazione |
| Spostamenti atomici | Isotropi, anisotropi (tensori completi senza valori principali negativi) o assenti (reticolo statico) | Isotropi, anisotropi o assenti (reticolo statico) |

**Auto** sceglie **Matrice comune** se sono soddisfatte le condizioni seguenti, altrimenti usa **Per direzione**. Oltre ai requisiti della tabella, occorrono memoria sufficiente e una dimensione stimata delle matrici non superiore a 20 000. Con la TDS o l'EDX, il numero stimato di vettori d'onda trasversali sul piano di uscita del campione non deve superare 5 000. Se anche **Strati HOLZ** è su **Auto**, le zone di Laue di ordine superiore sono incluse solo quando si prevede che il loro anello sia visibile. Se così le matrici risultano troppo grandi e il limite di diffusione elastica era stato esteso automaticamente per coprire l'anello, ReciPro riprova prima con il limite abituale. Se necessario prova poi con 0 strati. Un limite impostato manualmente resta invariato. Se si sceglie esplicitamente **Matrice comune** e il metodo non è utilizzabile, ReciPro ne indica il motivo e non esegue il calcolo. La macro `STEM.RunInfo()` indica quale metodo è stato usato per l'immagine visualizzata.

**Perché molte direzioni possono condividere una matrice.** In un cristallo perfetto, le onde incidenti i cui vettori d'onda trasversali differiscono di un vettore del reticolo reciproco perpendicolare al fascio si mescolano con lo stesso insieme di onde diffratte. Le loro soluzioni sono colonne diverse di un'unica matrice di diffusione e possono essere calcolate insieme. Questo è noto come diagonalizzazione a blocchi del problema mediante la simmetria di traslazione. ReciPro ricava solo le colonne necessarie della matrice di diffusione, propagando le onde attraverso il cristallo con trasformate di Fourier veloci (FFT). Non costruisce la matrice di struttura completa e non la diagonalizza. Quando la griglia delle direzioni di incidenza è allineata con il reticolo reciproco, ogni ampiezza necessaria all'immagine è calcolata direttamente, senza interpolazione. Per la teoria e la bibliografia, vedere l'[Appendice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Esempio.** Spinello (MgAl₂O₄) lungo [001] a 200 kV, con α = 25 mrad e una risoluzione angolare di 0,4 mrad: il passo diventa 0,388 mrad e la sonda contiene 13 289 direzioni di incidenza, comprese quelle sul bordo la cui cella della griglia è solo in parte dentro il diaframma. Con 0 strati HOLZ esse condividono 256 matrici, circa 52 direzioni ciascuna, e la simmetria del cristallo lascia 45 matrici da risolvere. Ogni matrice contiene circa 460 fasci; questa è la sua dimensione.

In questo esempio dello spinello, il limite automatico di diffusione elastica include in ogni matrice più degli 80 fasci predefiniti di **Per direzione**. Con **Matrice comune** occorrono molte meno matrici e si evita la diagonalizzazione. Per questo esempio con $B$ = 0,5 Å², uno spessore di 20 nm e un'immagine in campo chiaro di 512 × 512 pixel, Matrice comune ha richiesto 2 s su un PC con processore a 16 core (AMD Ryzen 9 9950X). **Per direzione** ha richiesto 2 s con 80 fasci e 22 s con 300 fasci. Il rapporto dipende dal cristallo e dalle condizioni, e anche l'accuratezza delle immagini varia con il metodo e il numero di fasci.

### Accuratezza e limiti {#method-accuracy}

!!! warning "Prima di confrontare quantitativamente le intensità"
    **Auto** sceglie i parametri di calcolo in base alle stime delle dimensioni delle matrici, della memoria necessaria e dello smorzamento termico della diffusione nelle zone di Laue di ordine basso. Non verifica la convergenza dell'immagine allo spessore specificato. Controllare sia l'intensità media sia le intensità locali, soprattutto per campioni spessi, semiangoli di convergenza grandi, spostamenti atomici piccoli e periodi di ripetizione lunghi nella direzione del fascio.

- Sulla griglia quadrata le ampiezze sono interpolate fra le direzioni di incidenza. L'interpolazione può alterare le intensità locali e il contrasto, soprattutto nei campioni spessi. Sulla griglia allineata con il reticolo reciproco non c'è interpolazione e i bordi del diaframma e del rivelatore sono inclusi in base all'area: ogni coppia di direzioni di incidenza è pesata con la frazione della sua cella in cui entrambe le direzioni cadono dentro il diaframma e, per l'immagine elastica, la direzione di uscita cade dentro il rivelatore. Per Au [001] con **Per direzione** (200 kV, α = 20 mrad, 10 nm, rivelatore 30–100 mrad, Cs = 0), l'errore di contrasto a parità di **Risoluzione angolare** era meno di un quinto di quello sulla griglia quadrata. Per Si [001] con **Matrice comune** (200 kV, α = 10 mrad, 10 nm, Cs = 0, passo 0,9 mrad), questi pesi hanno ridotto l'errore di contrasto dell'immagine HAADF dal 3 % allo 0,1 % e l'errore della media ABF (5–10 mrad) dallo 0,8 % allo 0,01 %.
- Sulla griglia quadrata, una **Risoluzione angolare** grossolana rappresenta male i bordi del diaframma e del rivelatore. Sulla griglia allineata i bordi sono inclusi in base all'area, ma le ampiezze sono comunque considerate costanti all'interno di ogni cella. In entrambi i casi, un passo grossolano conta soprattutto per i rivelatori in campo chiaro stretti, i campioni spessi e le grandi aberrazioni.
- Campionare le direzioni di incidenza con un passo Δθ fa ripetere la sonda calcolata con un periodo λ/Δθ (6,3 nm per 0,4 mrad a 200 kV), così come un calcolo multislice ripete la sonda con la dimensione della sua cella periodica (supercella). Se l'aberrazione sferica, il defocus e lo spessore del campione allargano la sonda fino a un raggio $R$ maggiore di metà di questo periodo, le sonde ripetute si sovrappongono e interferiscono. In entrambi i metodi il contrasto può allora essere errato di decine di punti percentuali. ReciPro stima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ per angoli θ fino ad α e profondità z fino allo spessore (Δf < 0: sottofuoco). Se il passo è troppo grossolano, la barra di stato mostra un avviso; il tooltip riporta $R$ e il passo necessario $\lambda/(2R)$. L'immagine in sé non viene modificata. Ad esempio, a 200 kV con Cs = 1 mm, defocus di Scherzer e α = 25 mrad, $R$ è di circa 14 nm e il passo deve essere inferiore a circa 0,09 mrad. Con α = 10 mrad (predefinito), $R$ è di circa 1 nm e 0,4 mrad bastano. Che cosa cambiare dipende da che cosa si può cambiare:

    - La **Risoluzione angolare** è solo un'impostazione di calcolo. Un valore di $\lambda/(2R)$ o inferiore elimina la sovrapposizione senza cambiare le condizioni; solo il calcolo richiede più tempo.
    - Il semiangolo di convergenza α si può cambiare nell'esperimento. Se α supera l'angolo che dà la sonda più fine per quel Cs (vedere [Semiangolo di convergenza consigliato](#recommended-alpha)), la sonda è larga anche nell'esperimento, e il tooltip lo segnala. Verificare che α corrisponda all'esperimento.
    - Cs e il rapporto tra gli angoli interno ed esterno del rivelatore sono fissati dallo strumento. Inserire i valori dello strumento invece di modificarli per evitare l'avviso.
- Per verificare un risultato, mantenere fisso il metodo, ridurre il valore di **Risoluzione angolare** e confrontare intensità media, intensità locali e contrasto. Con **Matrice comune** variare un parametro alla volta fra **Limite diffusione elastica** e **Strati HOLZ**. Tenere fisso il limite di diffusione elastica quando si confrontano numeri di strati diversi. Con **Per direzione** aumentare gradualmente **Onde**. Confrontare sia la media dell'immagine sia le intensità nei punti di interesse. In una supercella, la prima zona di Laue con un contributo apprezzabile può essere quella di ordine 2 o superiore. Provare anche con 2 e 3 strati HOLZ.
- Con **Matrice comune** e rivelatori ad alto angolo, prestare attenzione a **Limite diffusione elastica**. La diffusione elastica oltre questo limite è esclusa. Se il limite è inferiore all'angolo interno del rivelatore, l'immagine calcolata contiene solo TDS. In questo caso una frazione TDS del 100 % non dimostra che nel campione reale la diffusione elastica sia trascurabile.
- Come criterio orientativo, scegliere una dimensione del pixel (**Risoluzione**) inferiore a $\lambda/(4\sin\alpha)$. Il limite è di 25 pm a 200 kV con α = 25 mrad e di 6,3 pm con α = 100 mrad. Pixel più grandi non risolvono i dettagli più fini prodotti dalla sonda e possono alterare la media dell'immagine.
- Il troncamento della serie di strati HOLZ o le approssimazioni nel modello di rivelazione della TDS possono produrre intensità negative, fisicamente impossibili. Dopo la sfocatura dovuta alle dimensioni della sorgente, ReciPro porta a 0 i pixel negativi separatamente nell'immagine elastica e in quella TDS, poi somma le due immagini. Per ciascuna componente, la barra di stato mostra un avviso se il minimo prima della correzione è inferiore a −10⁻⁸ e si verifica almeno una delle due condizioni seguenti. Il valore assoluto del minimo supera il 5 % del massimo prima della correzione oppure l'aumento della media supera l'1 % della media corretta. Il suggerimento sulla barra di stato riporta i valori. Anche dove la TDS è stata azzerata può esserci un contributo diffuso.
- Con **Matrice comune**, un numero limitato di strati HOLZ può alterare anche l'intensità elastica totale. Per un reticolo statico ReciPro controlla lo scarto assoluto rispetto all'intensità incidente. In presenza di vibrazioni termiche controlla solo l'eccesso rispetto a tale intensità. Compare un avviso se lo scarto supera lo 0,5 % anche per una sola combinazione di direzione di incidenza e spessore. Il controllo non stima l'errore sull'intensità al rivelatore e l'assenza dell'avviso non garantisce la convergenza. Se il suggerimento sulla barra di stato segnala il problema, variare il numero di strati HOLZ e il limite di diffusione elastica e verificare la convergenza dell'intensità al rivelatore.
- Nessuno dei due metodi calcola la diffrazione che gli elettroni possono subire dopo un evento di diffusione termica diffusa. Questa approssimazione può alterare la distribuzione angolare della TDS. Aumentare il numero di fasci o di strati HOLZ o infittire il campionamento angolare non elimina questo errore del modello. La tabella confronta **Matrice comune** con un calcolo multislice a fononi congelati (abTEM) per Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² e spessore di 40 nm, con medie su 16 posizioni della sonda. In queste condizioni le intensità elastiche medie concordavano entro l'1 % per i rivelatori in campo chiaro e a basso angolo. L'accordo può variare nelle singole posizioni della sonda o per campioni e spessori diversi. Per il rivelatore in campo chiaro ad apertura stretta (0–5 mrad), la TDS calcolata era il 39 % dell'intensità diffusa ottenuta con i fononi congelati. In quel calcolo di riferimento la componente diffusa rappresenta circa il 2 % dell'intensità totale in campo chiaro.

    | Rivelatore (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensità diffusa con fononi congelati | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

- Con «Per direzione», le intensità delle immagini in campo scuro possono differire di alcune decine di per cento da quelle di «Matrice comune». Le cause sono l’approssimazione locale del nucleo del rivelatore e il numero limitato di onde diffratte. Aumentare le onde riduce solo una parte della differenza in HAADF. In LAADF non sempre la riduce e può persino aumentarla. La tabella riporta l’intervallo della differenza relativa della media dell’immagine rispetto a «Matrice comune» (lungo [001], 200 kV, α = 10 mrad, $B$ = 0,4–0,7 Å², 10–40 nm, 80–400 onde diffratte). Non confrontare le intensità assolute di immagini calcolate con metodi diversi.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Rivelatore (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### Strati HOLZ {#holz-layers}

Con 0, il potenziale del cristallo è proiettato lungo il fascio e si calcola solo la zona di Laue di ordine zero. Con 1, la prima zona di Laue è inclusa su entrambi i lati. **Matrice comune** conta gli strati usando la minima spaziatura consentita dalla centratura del reticolo. Per esempio, nel Si a facce centrate lungo [110], uno strato per lato corrisponde a `l=±2` nella visualizzazione di **Per direzione**. A parità di limite di diffusione elastica, la dimensione delle matrici diventa circa tripla e, nelle nostre prove, il calcolo ha richiesto da 2 a 11 volte più tempo. La tabella dà il rapporto tra la media dell'immagine con 0 e quella con 1 per otto cristalli lungo [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quarzo e spinello; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, fasci fino a 30 nm⁻¹ in entrambi). Questi rapporti misurano la sensibilità al numero di strati e non quantificano l'accordo con l'esperimento. In questo confronto il limite di diffusione elastica era di circa 75 mrad. La colonna 80–250 mrad confronta quindi la sola TDS sia con 0 sia con 1 strato. Da questi dati non si può dedurre l'effetto dell'aggiunta di strati sulle immagini HAADF che includono anche la diffusione elastica ad alto angolo.

| Rivelatore (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Media dell'immagine, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Quando gli spostamenti atomici sono piccoli, trascurare la diffusione nelle HOLZ può portare a sovrastimare l'intensità in campo chiaro. Per Al₂O₃ con $B$ = 0,2 Å² e spessore di 40 nm, l'intensità media in campo chiaro con 0 strati superava dell'1,7 % quella con 1 strato.

Con vibrazioni termiche deboli e atomi pesanti uno strato può non bastare. Per reticoli statici lungo [001] a 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm), passando da 1 a 3 strati la media dell'immagine è variata fino allo 0,3 % per Si, all'1 % per GaAs, al 4 % per SrTiO₃ e al 7 % per Au.

**Auto** stima sia il potere diffondente di ogni zona di Laue sia lo smorzamento termico della diffusione nel relativo anello. Per stimare il primo, somma i quadrati dei moduli dei coefficienti di Fourier del potenziale di diffusione elastica per le riflessioni vicine all'origine dello spazio reciproco. Di solito il contributo principale viene dalla zona del primo ordine. Quando la cella elementare contiene più copie identiche o quasi identiche della stessa struttura lungo il fascio, come in una supercella o in una struttura ordinata, le zone di ordine più basso diffondono debolmente e **Auto** si spinge fino alla zona che dà il contributo principale.

Per ogni zona ReciPro stima la frazione di intensità diffusa nell'anello che rimane dopo lo smorzamento termico, mediando $\exp(-B G^2/2)$ lungo l'anello. Qui $G$ è il modulo del vettore di diffusione dal fascio incidente all'anello (nm⁻¹) e $B$ è il più piccolo parametro di spostamento isotropo fra i siti atomici occupati (nm², 1 Å² = 0,01 nm²). Si calcola la media sia per incidenza lungo l'asse di zona sia al bordo del cono di convergenza e si usa la maggiore delle due. Per i siti con parametri di spostamento anisotropi, $B G^2$ è sostituito da $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$, dove $\mathbf B = 8\pi^2\mathbf U$ è il tensore di spostamento del sito, e si usa la media più grande fra tutti i siti.

Una frazione residua pari o superiore a 0,2 da sola non garantisce l'inclusione. ReciPro riduce la stima per le zone debolmente diffondenti e considera le zone per cui il valore corretto è almeno 0,2. Se una zona di ordine superiore contribuisce molto più di tutte le precedenti insieme, ReciPro può tentare di includere gli strati fino a quell'ordine. Se nessuna zona soddisfa il criterio, usa 0 strati. Se anche il limite di diffusione elastica è automatico, lo estende ove possibile fino a coprire l'anello. ReciPro torna a 0 strati se il calcolo sarebbe troppo oneroso o se per l'asse di zona non esiste una griglia adatta delle direzioni di incidenza. Per molti cristalli a temperatura ambiente la scelta finale è 0. La selezione è empirica. Per confronti quantitativi variare sia il numero di strati sia il limite di diffusione elastica.

### Selezione dei fasci con il metodo Per direzione {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usata** e **Fasci elastici nell'anello** descrivono i fasci usati per calcolare l'immagine STEM visualizzata. Prima del primo calcolo mostrano «—». La prima riga indica il numero di fasci e, per incidenza lungo un asse di zona, il numero in ciascuno strato di Laue *l*. `l=0` è la zona di Laue di ordine zero. I valori positivi di *l* corrispondono al lato della sfera di Ewald, dove compare l'anello HOLZ (per esempio `Base usata: 305 fasci (l=-1/0/1: 92/121/92)`). Per le altre orientazioni compare «fuori asse di zona». La seconda riga conta i fasci elastici il cui centro cade nell'anello del rivelatore e indica quanti di questi sono fasci HOLZ.

- **Anello HOLZ** compare su una terza riga quando il fascio è allineato con un asse di zona e un anello HOLZ interseca l'intervallo angolare del rivelatore. La riga identifica l'anello di ordine più basso che soddisfa questa condizione e indica quanti dei fasci candidati sono inclusi nel calcolo (per esempio `Anello HOLZ a 111–114 mrad (l=1): 44/228 fasci della banda`). La banda comprende i fasci di quello strato con fattore di struttura elastico non trascurabile che possono soddisfare la condizione di Bragg per almeno una direzione nel cono di convergenza ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, stima parassiale). Gli angoli di uscita sono compresi fra i due valori indicati (dal centro al bordo del cono, per incidenza esattamente lungo l'asse di zona). Solo questi fasci portano nell'immagine l'intensità elastica dell'anello. Si salta uno strato se tutte le sue riflessioni hanno fattore di struttura nullo (per esempio *l* = 2 lungo Si [111]), anche se la diffusione multipla può comunque conferirgli una certa intensità. Per celle elementari grandi la banda è stimata per campionamento e contrassegnata da «~». La seconda e la terza riga diventano arancioni se il calcolo include meno della metà dei fasci candidati. Il colore invita a ripetere il calcolo con più fasci. Da solo non permette di giudicare l'accuratezza o la convergenza del risultato.

**Numero di fasci e intensità media**

Il criterio predefinito determina quanti fasci includere da ciascuna zona di Laue in base alla loro importanza stimata. In prove a 200 kV (sonda da 25 mrad, rivelatore da 80–200 mrad, spessore 20–80 nm), l'intensità media dell'immagine era vicina a quella di un calcolo di riferimento anche con meno della metà dei fasci candidati. Per Si [001] (anello a 96–99 mrad, 352 fasci nella banda) lo scarto era dell'1,5 % con 300 fasci, di cui 68 della banda, e dell'1,0 % con 600, di cui 128 della banda. Per Au [001] (111–114 mrad, 228 fasci nella banda) era del 2,9 % con 300 fasci, di cui 44 della banda, e dell'1,1 % con 600, di cui 108 della banda. Per Si [111] (*l* = 3, 126–129 mrad) era dell'1,6 % con 300 fasci, nessuno della banda.

**Criteri di selezione dei fasci**

I fasci HOLZ (*l* ≠ 0) sono selezionati a coppie (g, −g) solo se la coppia ha un'importanza sufficiente. A 200 kV con 80 fasci, se ne includono 24 per Si [001] e 36 per Si [111], nessuno per Au [001] e SrTiO₃ [001]. La base comprende entrambi i lati dello strato zero. L'insieme dei candidati è chiuso rispetto a g → −g, quindi lo strato −l contiene tanti fasci quanti lo strato +l. Le coppie sono ordinate in base alla somma delle importanze dei due fasci al primo ordine. Per ciascun fascio si media $\min(1, |U_g/Q_g|)$ sul disco di convergenza, tenendo conto della variazione di $Q_g$ con la direzione di incidenza. L'ordinamento determina il numero di fasci in ogni strato di Laue. Lo strato zero viene poi completato in ordine di $|g|$ per gusci interi, comprese le riflessioni proibite che la diffusione multipla nello strato zero può eccitare. Il totale può quindi differire leggermente dal numero richiesto. Nelle macro `STEM.HolzBothSides = false` ripristina la base su un solo lato (soprattutto quello della sfera di Ewald, che nelle prove sottostimava la TDS di qualche punto percentuale anche con molti fasci). La proprietà sperimentale `STEM.TdsKernel` seleziona il nucleo del rivelatore per il calcolo della TDS. La prima riga indica queste opzioni quando sono attive. Dopo il calcolo, portare il puntatore sulla barra di stato per vedere l'intervallo coperto nel piano da ogni strato. La funzione `STEM.BasisSummary()` restituisce lo stesso dettaglio.

---

## Modalità singola/seriale

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modalità singola/seriale](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Immagine singola** : calcola una sola immagine STEM allo spessore corrente.
- **Immagine seriale** : genera una serie di immagini con spessore / defocalizzazione variati a passi (impostati con **Inizio / Passo / Num**; l'elenco sottostante può anche essere modificato direttamente).

---

## Proprietà dell'immagine

![Proprietà dell'immagine](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Dimensione (L×A)** : numero di pixel nell'immagine scansionata (predefinito 512×512). Con **Per direzione**, la soluzione del problema agli autovalori e il calcolo di $I(Q)$ (fasi 1–4 nella barra di stato) non ne dipendono; interviene solo nella sintesi finale dell'immagine nello spazio reale a partire dai coefficienti $I(Q)$, il cui costo è proporzionale a pixel × numero di vettori $Q$.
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
| **Elastico &TDS** | Somma della componente elastica e della TDS |
| **EDX** | Mappa dei raggi X caratteristici. La riga da mostrare (ad esempio `O-K`) si sceglie nella casella combinata sottostante, e **EDX comune** in *Normalizz.* pone i canali della stessa grandezza (canali di shell: lacune; serie di righe: fotoni X) su un unico intervallo di visualizzazione condiviso, così che passando dall'uno all'altro l'immagine non venga riscalata |

!!! note
    Tutte e tre le immagini sono ricostruite dalla parte reale della somma di Fourier, quindi **Elastico &TDS** è esattamente la somma delle altre due. Fino alla versione 4.944 veniva preso il modulo, il che rompeva questa identità e schiariva leggermente i pixel scuri. Vedi [Ricostruzione di un'immagine reale](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valori dei pixel"
    **Elastico**, **TDS** ed **Elastico &TDS** indicano la frazione calcolata di elettroni incidenti che raggiunge il rivelatore. Se il rivelatore copre tutti gli angoli, al limite di spessore nullo si ottiene 1 per **Elastico** ed **Elastico &TDS** e 0 per **TDS**. I valori negativi vengono portati a 0 (vedere [Accuratezza e limiti](#method-accuracy)). Per salvare questi valori nel TIFF, disattivare **Min** e **Max** in *Normalizz.* e **Sfocatura gaussiana (FWHM)** in *Regolazione*. Li restituisce anche la funzione `STEM.GetImageValues()`. Fino alla versione 4.956 si divideva per (div/2)², dove div è il numero di direzioni della sonda lungo un lato della griglia (`Griglia: div²` in **Risoluzione angolare**), invece che per il numero di direzioni incidenti (sulla griglia allineata, la somma dei loro pesi), per cui i valori erano circa 2,7 volte più grandi, con un fattore che dipende leggermente da div; le immagini visualizzate non cambiano. Sulla griglia quadrata, l'intervallo del rivelatore include l'angolo interno ed esclude quello esterno; sulla griglia allineata, i fasci sul bordo sono contati in base all'area. In entrambi i casi, rivelatori anulari adiacenti non contano due volte un fascio elastico che cade sul loro confine.

---

## Mappe elementari STEM-EDX {#stem-edx}

![Mappe elementari STEM-EDX](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Spuntare **Calcola le mappe EDX** per calcolare le mappe dei raggi X caratteristici insieme all'immagine STEM. I segnali elastico, TDS ed EDX provengono tutti dalla stessa esecuzione STEM, e in seguito si passa dall'uno all'altro in [Immagine STEM](#stem-display-target) senza ricalcolare.

Non c'è un selettore di elementi. Quando la casella è spuntata viene calcolato **ogni canale elemento/guscio calcolabile per questo cristallo a questa tensione di accelerazione**, e la riga sotto la casella li elenca (ad esempio `Mappe (3): O-K, Mg-K, Al-K`). Un canale è disponibile quando la tensione di accelerazione è nell'intervallo 30–400 kV (quello della tabella fornita), la soglia di ionizzazione si trova al di sotto di essa e il guscio è coperto dai dati forniti — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); i canali L e M sommano i sottogusci presenti. La tabella fornita memorizza per ogni canale fattori di forma di ionizzazione completamente relativistici fino a un vettore di diffusione di 16 Å⁻¹, o meno a basse tensioni di accelerazione. Non si estrapola nulla: dove il calcolo richiede un vettore di diffusione più grande di quello coperto da una riga della tabella, il fattore di forma è posto a zero e il canale è contrassegnato con ⚠ nella casella combinata EDX. Se nessun canale è disponibile, il calcolo viene rifiutato con un messaggio esplicativo invece di produrre una mappa vuota.

Con **Matrice comune**, sotto **Risoluzione angolare** nel riquadro *Opzioni STEM* delle *Impostazioni di simulazione* compaiono il numero di direzioni di incidenza della sonda e il passo angolare, ad esempio `13,289 direzioni incidenti, passo 0.388 mrad`.

Con **Per direzione**, nello stesso punto compaiono il numero di direzioni incidenti e il loro passo quando tutte le riflessioni, comprese quelle HOLZ, possono cadere sulla griglia allineata. Altrimenti compare la suddivisione della griglia quadrata e, se è selezionata la casella **Calcola le mappe EDX**, anche quella consigliata, ad esempio `Griglia: 132² (consigliata: ≥48²)`. La griglia dipende da **Risoluzione angolare** e dal semiangolo di convergenza (vedere [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Se il numero di suddivisioni è inferiore a quello consigliato, il valore appare in arancione e ReciPro chiede conferma prima di avviare il calcolo. Una griglia troppo rada può infatti causare uno scarto dalla simmetria hermitiana dei coefficienti di Fourier a ±q superiore alla tolleranza, con conseguente interruzione del calcolo.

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

### Accuratezza e costo {#edx-accuracy}

ReciPro calcola le mappe EDX insieme all'immagine STEM, con lo stesso [metodo](#calculation-methods). Entrambi i metodi integrano sull'intero spessore del campione la ionizzazione dei gusci interni prodotta a ciascuna profondità dalle onde diffuse elasticamente. La ionizzazione dovuta agli elettroni che hanno subito diffusione termica diffusa viene aggiunta come $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Qui $C(\mathbf R,z)$ è la frazione di elettroni che, con la sonda in $\mathbf R$, non hanno subito diffusione termica diffusa fino alla profondità $z$, e $\mu_{00}$ è la ionizzazione per unità di profondità mediata sulla cella unitaria. Si assume che gli elettroni diffusi si distribuiscano uniformemente nella cella unitaria. In realtà una parte di essi resta vicino alle colonne atomiche, quindi le intensità restano troppo basse per campioni spessi con elementi pesanti (vedere [Confronto con py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Matrice comune**

- La ionizzazione dei gusci interni si concentra in prossimità dei nuclei. Le onde diffuse ad alto angolo influiscono quindi sull'intensità EDX, soprattutto quando le vibrazioni termiche sono deboli. Per questo, con **Limite diffusione elastica** su **Auto**, ReciPro aumenta il limite abituale in funzione del valore minimo di $B$ fra i siti atomici occupati (per spostamenti anisotropi, il valore principale minimo nel piano perpendicolare al fascio). L'ultima colonna riporta esempi di scarti dell'intensità media rispetto a un calcolo con un limite ancora più alto (incidenza lungo [001], 200 kV, α = 25 mrad, spessore di 5–30 nm, valore di **Strati HOLZ** fissato a 0). Lo scarto dipende dall'elemento, dal guscio, dallo spessore e dalle condizioni di illuminazione. Lo scarto nei singoli pixel può superare quello dell'intensità media.

    | Valore minimo di $B$ | Aumento del limite per l'EDX | Limite tipico a 200 kV e α = 25 mrad | Scarto dell'intensità media (segnale, raggio di riferimento) |
    |---|---|---|---|
    | 0,3 Å² o più | 10 nm⁻¹ | circa 100 mrad (40 nm⁻¹) | Con $B$ = 0,5 Å², 0,2 % (SrTiO₃, Sr-K, 50 nm⁻¹) e 0,7 % (Au-L, 65 nm⁻¹) |
    | Maggiore di 0 e minore di 0,3 Å² | 20 nm⁻¹ | circa 126 mrad (50 nm⁻¹) | Con $B$ = 0,2 Å², 0,3 % (SrTiO₃, Sr-K, 80 nm⁻¹) e 0,8 % (Au-L, 80 nm⁻¹) |
    | 0 (nessuna vibrazione termica) | 30 nm⁻¹ | circa 151 mrad (60 nm⁻¹) | 2,4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- Con $B$ = 0 le intensità EDX convergono lentamente. Per Au [001] a 200 kV e α = 25 mrad, **Auto** ha selezionato 1 strato HOLZ e un limite di circa 151 mrad (60 nm⁻¹). Abbiamo confrontato le mappe Au-L e Au-M per spessori di 5 e 20 nm con mappe di riferimento calcolate con 3 strati HOLZ e un limite di circa 228 mrad (90 nm⁻¹). Con **Auto** le intensità medie erano superiori del 9,1–24,5 %. A seconda della mappa, la massima differenza assoluta tra pixel corrispondenti era pari al 29,1–64,4 % dell'intensità massima della mappa di riferimento. Prima di calcolare le mappe EDX, assegnare agli atomi valori realistici di $B$.
- Anche le riflessioni HOLZ influiscono sull'intensità EDX, soprattutto quando le vibrazioni termiche sono deboli. Per SrTiO₃ [001] con $B$ = 0 e spessore di 20 nm (200 kV, α = 25 mrad, limite di circa 151 mrad), l'intensità media di Sr-K con 0 strati era superiore di circa il 35 % a quella con 1 strato. Per i calcoli di routine lasciare **Strati HOLZ** su **Auto**. Per l'analisi EDX quantitativa controllare le impostazioni selezionate e verificare la convergenza variando separatamente il numero di strati HOLZ e il limite di diffusione elastica.
- Se la memoria non basta o le matrici sono troppo grandi, ReciPro riprova riducendo il limite automatico di 10 nm⁻¹ alla volta. Il suggerimento sulla barra di stato elenca i motivi delle riduzioni. Nei dati del calcolo (macro `STEM.RunInfo()` e file TIFF salvati) sono riportati il limite usato e il motivo per cui è stato scartato il valore immediatamente superiore. Se il limite scende al valore usato senza EDX, in alcuni cristalli l'errore sull'intensità media EDX può superare il 10 %.
- Lo stesso limite vale per l'immagine STEM calcolata insieme alle mappe. Ad esempio, con un limite di circa 75 mrad l'immagine calcolata per un rivelatore da 80–250 mrad contiene solo la TDS. Se il calcolo delle mappe EDX porta il limite a circa 100 mrad, all'immagine contribuisce anche la diffusione elastica fra 80 e 100 mrad. Per confrontare le immagini STEM calcolate con e senza EDX, fissare **Metodo**, **Strati HOLZ**, **Limite diffusione elastica** e **Risoluzione angolare**. Con l'EDX, **Auto** può scegliere impostazioni diverse.
- La distribuzione della probabilità di ionizzazione viene mediata su un periodo del cristallo lungo il fascio. Si perde così in parte la correlazione fra la posizione di un atomo lungo il fascio e l'intensità dell'onda elettronica a quella profondità. Rispetto a un calcolo che conserva più componenti di Fourier della distribuzione lungo il fascio, lo scarto dell'intensità media era di circa l'1–2 % per Sr-K in SrTiO₃ [001] e di circa l'1 % o meno per Sr-L in Sr₂TiO₄ [001], il cui periodo è di 1,26 nm. Lo scarto aumenta quando il periodo è lungo e gli atomi pesanti ne occupano solo una parte. In una struttura di prova con un solo strato di Pb in un periodo di 1,56 nm, lo scarto per Pb-L era di circa l'8–12 %. Ogni valore è la media su quattro immagini ottenute variando lo spessore di un quarto di periodo alla volta, a partire da 5 o 30 nm. A un singolo spessore o su una singola colonna atomica lo scarto può essere maggiore. Se il periodo della cella elementare lungo il fascio supera 1 nm, compare una nota nel suggerimento sulla barra di stato.

**Per direzione**

- Se il numero di onde diffratte impostato in **Onde** è troppo basso, si rischia di sottostimare la ionizzazione dei gusci interni, che avviene vicino ai nuclei. Le mappe EDX richiedono più onde diffratte dell'immagine STEM. Per SrTiO₃ [001] con $B$ = 0,5 Å² (200 kV, α = 25 mrad, spessore di 5 nm), le intensità medie di Ti-K erano inferiori a quelle ottenute con **Matrice comune** di circa il 20 % con 80 fasci e il 10 % con 160 fasci. Per O-K gli scarti erano rispettivamente di circa il 6 % e il 2 %, sempre per difetto. Poiché gli scarti dipendono dall'elemento, dal guscio e dallo spessore, non usare questi valori come fattori di correzione. Aumentare il numero di onde diffratte finché le intensità si stabilizzano.
- Il valore di **Spessore della fetta (TDS)** determina il passo di integrazione in profondità. L'errore di integrazione cresce all'incirca in proporzione al passo. A titolo indicativo, per SrTiO₃ di spessore pari a 39 nm l'errore rispetto al picco è di circa il 2–3 % a 1 nm, il 4–8 % a 2 nm e il 12–23 % a 4 nm. Dimezzando lo spessore della fetta si dimezza all'incirca l'errore e si raddoppia circa il costo dell'integrazione in profondità. Con **Matrice comune** i passi di integrazione sono scelti automaticamente.

Con **Per direzione** sulla griglia quadrata, in presenza di aberrazioni (ad esempio Cs = 1 mm con defocus di Scherzer e α = 25 mrad), la fase di aberrazione oscilla rapidamente sulla griglia delle direzioni della sonda. Anche con una griglia fine, il calcolo STEM-EDX può interrompersi con l'errore *non-Hermitian residual* per evitare artefatti di campionamento di alcuni punti percentuali nella mappa. Ridurre sensibilmente il valore di **Risoluzione angolare**, accettando tempi di calcolo più lunghi. In teoria, l'intensità media di una mappa EDX su un intero periodo del cristallo è indipendente dalle aberrazioni. Ne dipendono invece le intensità delle singole colonne atomiche e la media su un campo di vista limitato. Sulla griglia allineata con il reticolo reciproco (vedere **Risoluzione angolare**) non si interpola, quindi di norma questo errore non si presenta. Se il passo è troppo grossolano per la sonda, la mappa resta comunque errata (vedere la sonda ripetuta in [Accuratezza e limiti](#method-accuracy)). Verificare che riducendo il valore di **Risoluzione angolare** il risultato non cambi.

Con entrambi i metodi, i valori negativi dei pixel delle mappe EDX vengono portati a 0. La barra di stato mostra un avviso se il valore minimo prima della correzione è negativo e il suo valore assoluto supera il 5 % dell'intensità massima o se l'aumento dell'intensità media dovuto alla correzione supera l'1 % della media corretta. Il suggerimento riporta i dettagli per ciascun canale interessato.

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
| **Risoluzione angolare** | Riducendo il passo angolare, il numero di direzioni incidenti cresce all'incirca come l'inverso del quadrato del passo. L'effetto sul tempo di calcolo dipende dal metodo |
| **Pixel dell'immagine (Dimensione)** | Con **Per direzione** influisce solo sulla sintesi finale nello spazio reale (pixel × numero di vettori $Q$); le fasi 1–4 non ne dipendono |

---

## Importanza del fattore di temperatura

Per simulare la diffusione termica diffusa in HAADF-STEM, specificare per ogni sito parametri di spostamento atomico appropriati (B isotropo o parametri anisotropi). Questi parametri determinano il fattore di Debye–Waller. Usare valori noti, per esempio di letteratura. Se il valore è ignoto, per una prova si può usare $B \approx 0.5\ \text{Å}^2$. I siti con spostamento nullo non contribuiscono alla TDS. Se lo spostamento è nullo per tutti i siti, l'intensità TDS è zero e l'immagine HAADF non viene calcolata correttamente. In questo caso nel riquadro delle opzioni STEM compare in arancione **Nessun parametro di spostamento atomico efficace: calcolo senza vibrazione termica (TDS = 0). Le immagini in campo scuro possono essere molto più deboli che in un esperimento.** Il calcolo resta possibile. L'avviso scompare appena si assegna un parametro di spostamento efficace positivo ad almeno un sito con occupazione non nulla. Verificare quindi tutti i siti.

Il modo in cui si calcola il segnale TDS dipende dal [metodo](#calculation-methods): per impostazione predefinita, Matrice comune usa gli impulsi individuali delle due onde che interferiscono, e Per direzione un'approssimazione locale del nucleo del rivelatore, meno accurata per rivelatori stretti, elementi pesanti e basse tensioni di accelerazione. Nessuno dei due metodi calcola la diffrazione dopo la diffusione diffusa. Consultare [Accuratezza e limiti](#method-accuracy) prima di usare intensità assolute.

| Rivelatore | Intervallo | Contributo principale |
|----------|-------|-------------------|
| BF, ABF | All'interno dell'angolo di convergenza | Elastico |
| LAADF, HAADF | All'esterno dell'angolo di convergenza | Anelastico (TDS) |

---

## Confronto con Dr. Probe

È stato confermato che le simulazioni STEM di ReciPro concordano strettamente con la diffusa GUI Dr. Probe (v1.10). La figura seguente confronta le due per i rivelatori BF, ABF, LAADF e HAADF su una serie di spessori (2.96–60.05 nm), sia in assenza di aberrazioni (a sinistra) sia con Cs = 0.2 mm, defocalizzazione = −25.9 nm (a destra). I due codici concordano per tutti i tipi di rivelatore e tutti gli spessori. Il confronto è stato eseguito con ReciPro v4.854, prima delle successive modifiche alla base di fasci e alla normalizzazione e prima dell'introduzione del metodo **Matrice comune**. Per il confronto fra **Matrice comune** e un altro programma, vedere [Accuratezza e limiti](#method-accuracy).

![Confronto delle simulazioni STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Un rapporto più dettagliato è disponibile come PDF: [Confronto delle simulazioni STEM con la GUI Dr. Probe (v1.10) e ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Confronto con py_multislice {#py-multislice}

Le mappe STEM-EDX di ReciPro sono state verificate anche con [py_multislice](https://github.com/HamishGBrown/py_multislice), un codice indipendente che usa il metodo multislice a fononi congelati. La figura confronta le mappe O-K, Ti-K e Sr-L di SrTiO₃ [001] a 200 kV su una serie di spessori (3,91–62,48 nm), senza aberrazioni (a sinistra) e con Cs = 0,2 mm, defocus = −25,9 nm (a destra). Le mappe di ReciPro sono state calcolate con il metodo **Per direzione** della versione 4.945.

![Confronto di simulazioni STEM-EDX: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Le forme normalizzate delle mappe concordano entro 1–2 % per Ti-K e Sr-L nel limite sottile. I **totali** differiscono del ±10–17 % perché i due codici prendono le sezioni d'urto di ionizzazione da fonti diverse (Bote–Salvat in ReciPro, tabelle del gruppo Allen in py_multislice). In queste figure (v4.945) il rapporto ReciPro / py_multislice cala inoltre con lo spessore, perché quella versione non contava la ionizzazione dovuta agli elettroni diffusi termicamente. Le versioni successive alla v4.957 la aggiungono come contributo uniforme. Senza aberrazioni e con «Matrice comune», il rapporto dei totali tra 3,91 e 62,48 nm passa da 1,09–0,90 a 1,10–1,06 per O-K, da 0,94–0,71 a 0,95–0,80 per Ti-K e da 0,93–0,69 a 0,94–0,82 per Sr-L. L’accordo sul rapporto Ti-K / O-K peggiora leggermente (a 62,48 nm, 0,75 volte il rapporto di py_multislice invece di 0,78), perché gli elettroni che restano vicino alle colonne di Ti non sono descritti. Per Au [001] a 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L è 0,71 volte il valore di un calcolo a fononi congelati (0,51 senza questo contributo). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

Il rapporto completo, con le curve quantitative e l'analisi in frequenza spaziale, è disponibile in PDF: [Confronto di simulazioni STEM-EDX con py_multislice e ReciPro (v4.945, set di dati di ionizzazione v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Vedere anche

- [Simulatore HRTEM/STEM (panoramica)](index.md)
- [Simulazione HRTEM](1-hrtem-simulation.md)
- [Simulazione del potenziale](3-potential-simulation.md)
- [Appendice A3.4 — Calcolo STEM](../appendix/a3-bloch-wave/stem.md)
