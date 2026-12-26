# Simulazione STEM

La simulazione **STEM (Scanning Transmission Electron Microscopy)** calcola immagini di microscopia elettronica a trasmissione a scansione.

![Simulatore in modalità STEM](../../assets/cap-it-auto/FormImageSimulator-stem.png)

> Questa pagina elenca tutte le impostazioni che compaiono a destra quando **Modalità immagine = STEM**. Per i controlli di visualizzazione del risultato, luminosità e normalizzazione a sinistra, vedere la [pagina panoramica](index.md). Solo il **bersaglio di visualizzazione** specifico dello STEM è ripetuto di seguito.

!!! tip "Per un primo calcolo"
    1. Nella finestra principale scegli il cristallo e la direzione del fascio. Seleziona **STEM**.
    2. Imposta la tensione di accelerazione, il semiangolo di convergenza, gli angoli interno ed esterno del rivelatore e lo spessore del campione.
    3. Lascia **Metodo** e **Risoluzione angolare** su **Auto**. Per l’EDX seleziona **Calcola le mappe EDX**.
    4. Verifica il metodo previsto nella riga sotto le impostazioni del metodo e premi **Simula**.
    5. Controlla le impostazioni usate sotto i comandi e gli avvisi nella barra di stato. Prima di confrontare le intensità, verifica la convergenza come indicato in [Accuratezza e limiti](#method-accuracy).

---

## Panoramica

Un fascio elettronico convergente viene fatto scansionare sul campione, e gli elettroni trasmessi e diffusi in ciascuna posizione di scansione vengono raccolti da rivelatori anulari. ReciPro simula l'immagine STEM con un calcolo di diffrazione dinamica.

### Flusso di calcolo

1. Calcolare, con la teoria dinamica della diffrazione, come le onde elettroniche si propagano nel cristallo per le direzioni di incidenza della sonda convergente. Sono disponibili due [metodi di calcolo](#calculation-methods). Il metodo predefinito, **Matrice comune**, tratta insieme molte direzioni di incidenza.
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
> Queste impostazioni cambiano solo gli angoli del rivelatore; α non viene modificato. L’ABF (12–24 mrad) cade dentro il disco di campo chiaro solo se α è di 24 mrad o più, come per una sonda con correzione delle aberrazioni (Cs ≈ 0). Se si aumenta α con il valore predefinito Cs = 1 mm, la sonda diventa larga, anche nell'esperimento; vedere [Semiangolo di convergenza consigliato](#recommended-alpha).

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

- In queste condizioni, anche la **Risoluzione angolare** automatica di «Per direzione» (0,4 mrad) impedisce alle sonde ripetute di sovrapporsi (vedere [Accuratezza e limiti](#method-accuracy)) fino a uno spessore di circa 200 nm o più. Il defocus predefinito, −57,8 nm, è il defocus di Scherzer in HRTEM per 200 kV e Cs = 1 mm ed è vicino a Δf_opt.
- Con un α maggiore, la sonda è più larga anche nell'esperimento, e il calcolo richiede una risoluzione angolare più fine. Con «Matrice comune» e **Risoluzione angolare** su **Auto**, il passo diventa più fine man mano che la sonda si allarga.
- Con un correttore di aberrazioni (Cs di pochi µm o meno), la formula dà 50 mrad o più, ma in pratica le aberrazioni di ordine superiore (come C5), che ReciPro non include, limitano α a circa 20–30 mrad. Con Cs ≈ 0, la sonda si allarga soprattutto nello spessore ($R \approx t\alpha$); a 200 kV e α = 25 mrad, gli 0,4 mrad di «Per direzione» bastano ancora fino a circa 120 nm.
- Il miglior α in un esperimento dipende anche dalla dimensione della sorgente, dall'aberrazione cromatica e dallo scopo; in ABF, ad esempio, α deve essere almeno pari all'angolo esterno del rivelatore.

---

## Opzioni STEM (simulazione)

![Opzioni STEM (simulazione)](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Metodo** : modo in cui si calcola l'immagine: **Auto** (predefinito), **Matrice comune** o **Per direzione**. **Auto** usa «Matrice comune», salvo che una macro abbia impostato un'opzione disponibile solo in «Per direzione» (come `STEM.HolzBothSides` o `STEM.TdsKernel`). La riga sottostante indica il metodo per le condizioni attuali, e i campi che il metodo non usa sono nascosti. «Matrice comune» non usa né **Onde** né **Spessore della fetta (TDS)**. Vedere [Metodi di calcolo](#calculation-methods).
- **Risoluzione angolare** : passo tra le direzioni di incidenza della sonda (mrad). Scegliere **Auto** (predefinito) o inserire un valore.
    - **Auto** : «Matrice comune» sceglie i passi in base alle aberrazioni della lente, allo spessore del campione e al cristallo. Le onde nel cristallo sono calcolate solo per direzioni di incidenza distanziate di un passo grossolano e interpolate fra queste (quando l'interpolazione non farebbe risparmiare tempo, si calcolano tutte le direzioni). Le aberrazioni della lente e il diaframma sono inclusi con un passo fine. I passi vengono scelti durante il calcolo, perciò il campo mostra «—»; dopo il calcolo, la riga **Calcolato** indica il passo grossolano. «Per direzione» usa 0,4 mrad, o un passo più fine se il semiangolo di convergenza è piccolo.
    - **Valore fisso** : deselezionare **Auto** per inserire il passo. Valori più piccoli campionano la sonda più finemente, ma il calcolo richiede più tempo; il numero di direzioni cresce come il quadrato di $\alpha/\Delta\alpha$. «Matrice comune» suddivide i vettori del reticolo reciproco in passi uguali, non maggiori di questo valore, e calcola tutte le direzioni, senza interpolazione. La riga sotto il campo mostra il numero di direzioni e il passo (per esempio `12,597 direzioni incidenti, passo 0.399 mrad`). Usare questa impostazione per verificare il risultato di **Auto**.
    - Lungo un asse di zona normale alla superficie del campione, anche «Per direzione» usa una griglia allineata con il reticolo reciproco, purché tutte le riflessioni usate, comprese quelle HOLZ, cadano su di essa. Altrimenti usa una griglia quadrata $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, di cui si calcolano solo le direzioni dentro un disco circa il 5 % più grande dell'angolo di convergenza (margine per l'interpolazione). La riga sotto il campo mostra allora la suddivisione della griglia quadrata (per esempio `Griglia: 132²`). Per la convergenza misurata sulla griglia quadrata, vedere [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Spessore della fetta (TDS)** (solo Per direzione) : spessore della fetta del campione (nm, predefinito 1, intervallo 0.1–10) utilizzato nel calcolo dell'intensità TDS (termica diffusa, anelastica). Valori più piccoli rendono più fine l'integrazione in profondità e aumentano il tempo di calcolo.
- **Calcolato** (**Base usata** con «Per direzione») : condizioni usate per l'immagine visualizzata. Per «Matrice comune» con la risoluzione angolare automatica, questa riga indica il numero di direzioni di incidenza per cui sono state effettivamente calcolate le onde nel cristallo e la loro distanza, per esempio `Calcolato: 517 direzioni, passo 2.19 mrad`. Una riga arancione `Vibrazione termica limitata a B = 20 Å²` elenca gli atomi con parametri di spostamento troppo grandi, che nel calcolo sono stati limitati a questo valore (vedere [Accuratezza e limiti](#method-accuracy)). Per «Per direzione» vedere [Selezione dei fasci con il metodo Per direzione](#per-direction-basis). Per i dettagli, portare il puntatore sulla barra di stato o usare la macro `STEM.BasisSummary()`.

---

## Metodi di calcolo {#calculation-methods}

| | Matrice comune | Per direzione |
|---|---|---|
| Procedimento di calcolo | Il cristallo è suddiviso in strati di atomi, che le onde attraversano uno dopo l'altro. Molte direzioni di incidenza condividono una sola matrice di diffusione | Per ogni direzione di incidenza si risolve il problema agli autovalori delle onde di Bloch |
| Onde incluse | Scelte automaticamente in base al rivelatore e al cristallo, comprese la diffusione nelle zone di Laue di ordine superiore (HOLZ) e la diffusione elastica ad alto angolo | Circa il numero impostato in **Onde** |
| Diffusione termica diffusa (TDS) | Gli elettroni diffusi sono seguiti fino alla superficie di uscita, comprese la loro diffrazione successiva e le ulteriori diffusioni termiche diffuse | Solo la prima diffusione termica diffusa, con un'approssimazione locale del nucleo del rivelatore. La diffrazione successiva non è inclusa |
| EDX | È inclusa la ionizzazione dovuta agli elettroni diffusi termicamente, compreso il modo in cui questi elettroni si concentrano lungo le colonne atomiche | Si assume che gli elettroni diffusi termicamente si distribuiscano uniformemente nella cella unitaria |
| Griglia delle direzioni di incidenza | Allineata con il reticolo reciproco. Con la risoluzione angolare automatica, calcolata con un passo grossolano e interpolata | Allineata con il reticolo reciproco per un fascio lungo un asse di zona normale alla superficie del campione, se tutte le riflessioni usate cadono su di essa; altrimenti quadrata con interpolazione |
| Orientazione del cristallo | Qualsiasi | Qualsiasi |
| Spostamenti atomici | Isotropi, anisotropi o assenti (reticolo statico) | Isotropi, anisotropi o assenti (reticolo statico) |

Normalmente lasciare **Metodo** su **Auto**: ReciPro calcola allora con «Matrice comune». Usare «Per direzione» per confrontare con i risultati di versioni precedenti, oppure per scegliere le onde diffratte e studiarne il contributo all'immagine. Anche la macro `STEM.RunInfo()` indica il metodo usato per l'immagine visualizzata.

**Perché molte direzioni possono condividere una matrice di diffusione.** In un cristallo perfetto, le onde incidenti i cui vettori d'onda trasversali differiscono di un vettore del reticolo reciproco si accoppiano con lo stesso insieme di onde diffratte. Le loro soluzioni sono colonne diverse della stessa matrice di diffusione e possono quindi essere calcolate insieme. ReciPro suddivide il cristallo in strati di atomi e calcola in successione la diffusione in ogni strato e la propagazione fino al successivo. Le altezze degli atomi sono conservate; la diffusione nelle zone di Laue di ordine superiore è quindi inclusa senza doverne scegliere il numero. Per la teoria e la bibliografia, vedere l'[Appendice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Elettroni diffusi dalle vibrazioni termiche.** «Matrice comune» segue gli elettroni diffusi termicamente da ogni atomo fino alla superficie di uscita. Sono compresi il loro concentrarsi lungo le colonne atomiche e le ulteriori diffusioni termiche. Il modello fisico è quello del metodo dei fononi congelati: gli atomi vibrano indipendentemente l'uno dall'altro. Non si usano numeri casuali, quindi non c'è il rumore statistico del metodo dei fononi congelati.

**Superfici del campione.** «Matrice comune» assume che entrambe le superfici del campione siano perpendicolari al fascio. In un campione reale non si conosce l'altezza alla quale la superficie taglia ciascuna colonna atomica. Si calcola quindi la media delle immagini relative a diverse altezze di taglio. Le colonne che differiscono solo per questa altezza (quelle legate da una traslazione del reticolo, oppure da un asse elicoidale o da un piano di scorrimento paralleli al fascio) hanno la stessa luminosità. In un campione sottile reale, colonne dello stesso tipo possono avere luminosità diverse, perché la superficie le taglia ad altezze diverse. Per l'egirina (NaFeSi₂O₆) lungo [011], ad esempio (200 kV, α = 20 mrad, rivelatore 80–250 mrad), la luminosità delle colonne di Fe può variare dall'83 al 107 % della media a uno spessore di 5 nm, e dal 95 al 105 % a 20 nm. Non si possono calcolare gli effetti di una struttura superficiale nota in un campione sottile o della forma di una nanoparticella.

**Esempi di tempi di calcolo.** Sono state calcolate immagini HAADF con 8 thread su un PC a 16 core (AMD Ryzen 9 9950X), lungo [001] ([110] per GaAs e Si), a 200 kV con α = 10 mrad, un rivelatore da 80–250 mrad, uno spessore di 20 nm, 64 × 64 pixel e la risoluzione angolare automatica. SrTiO₃, Au, GaAs, Si e il quarzo hanno richiesto 2–4 s, l'olivina 5 s, l'albite 6 s, il piropo 9–10 s e l'enstatite 15–16 s. Le celle unitarie grandi a bassa simmetria, gli assi di zona a indici alti, i semiangoli di convergenza grandi e le mappe EDX richiedono più tempo.

### Accuratezza e limiti {#method-accuracy}

!!! warning "Prima di confrontare le intensità con un esperimento"
    Le accuratezze indicate qui derivano da confronti con calcoli più rigorosi che usano lo stesso modello degli atomi. Le differenze rispetto a un esperimento comprendono anche effetti esterni a questo calcolo, come gli errori sui parametri di spostamento atomico e sullo spessore del campione, la risposta del rivelatore, gli strati superficiali amorfi e la diffusione per eccitazione di plasmoni.

**Matrice comune**

- **Confronto con il metodo dei fononi congelati.** Le immagini sono state confrontate con calcoli multislice eseguiti da un altro programma con il metodo dei fononi congelati. Per 81 punti in 24 condizioni, comprendenti SrTiO₃, Au, WC e soluzioni solide (30–1000 kV, spessore 0,8–41 nm, rivelatore 80–250 mrad), lo scarto quadratico medio (RMS) dell'intensità media era dello 0,5 %. Lo scarto massimo era del 2,6 %, per Au a 1000 kV.
- **Risoluzione angolare automatica.** Le immagini sono state confrontate con calcoli di tutte le direzioni con un passo fine in 27 condizioni, comprendenti assi di zona a indici alti, rivelatori a basso angolo e semiangoli di convergenza grandi. Le medie delle immagini differivano di meno dello 0,3 %, e i singoli pixel di meno dell'1 % circa della media dell'immagine.
- **Condizioni con errori maggiori.** Nei campioni spessi che contengono elementi pesanti (come 60 nm di PbTe o Pt), l'intensità ad alto angolo è troppo bassa di circa l'1 %. I rivelatori con un intervallo angolare stretto, di circa 10 mrad, possono dare errori dell'1–2 %, gli elementi pesanti a 1000 kV errori dell'1–3 %. Nelle strutture in cui un atomo pesante con occupazione inferiore a 1 è ripartito su due siti distanti 0,03–0,1 nm, l'intensità ad alto angolo può essere errata di diversi punti percentuali.
- **Vibrazioni termiche ampie.** Gli atomi il cui spostamento equivale a un $B$ isotropo superiore a 20 Å² sono calcolati con 20 Å². La riga arancione nel riquadro *Opzioni STEM* delle *Impostazioni di simulazione* e il suggerimento sulla barra di stato elencano questi atomi e i loro valori originali. Verificare che i valori siano corretti.
- Per verificare un risultato, deselezionare **Auto** in **Risoluzione angolare** e confrontare con immagini calcolate per tutte le direzioni con passi via via più piccoli.

**Per direzione**

- **Trattamento della diffusione termica diffusa.** La diffrazione successiva degli elettroni diffusi e le loro ulteriori diffusioni termiche diffuse non sono calcolate, e il nucleo del rivelatore usa un'approssimazione locale. Anche il numero di onde diffratte è limitato. Le intensità delle immagini in campo scuro possono quindi differire di alcune decine di punti percentuali da quelle di «Matrice comune», e aumentare le onde diffratte non elimina la differenza. La tabella riporta l'intervallo della differenza relativa della media dell'immagine rispetto a «Matrice comune» (lungo [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² per Au), 10–40 nm, 80–400 onde diffratte). Non confrontare le intensità assolute di immagini calcolate con metodi diversi.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Rivelatore (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Numero di onde diffratte.** Aumentare gradualmente **Onde** finché non cambiano più né le intensità nei punti di interesse né la media dell'immagine.
- **Griglia quadrata.** Sulla griglia quadrata le ampiezze sono interpolate fra le direzioni di incidenza, e un passo grossolano rappresenta male i bordi del diaframma e del rivelatore. Le intensità locali e il contrasto possono cambiare per campioni spessi, rivelatori in campo chiaro stretti e grandi aberrazioni; verificare con un valore più piccolo di **Risoluzione angolare**. Sulla griglia allineata con il reticolo reciproco non si interpola nulla, e i bordi del diaframma e del rivelatore sono inclusi in base all'area. Per Au [001] (200 kV, α = 20 mrad, 10 nm, rivelatore 30–100 mrad, Cs = 0), l'errore di contrasto a parità di **Risoluzione angolare** era meno di un quinto di quello sulla griglia quadrata.
- **Intensità negative.** Le approssimazioni nella rivelazione della TDS possono produrre intensità negative, fisicamente impossibili.

**Entrambi i metodi**

- **Sonde ripetute.** Campionare le direzioni di incidenza con un passo Δθ fa ripetere la sonda calcolata con un periodo λ/Δθ (6,3 nm per 0,4 mrad a 200 kV), così come un calcolo multislice ripete la sonda con la dimensione della sua cella periodica (supercella). Se l'aberrazione sferica, il defocus e lo spessore del campione allargano la sonda fino a un raggio $R$ maggiore di metà di questo periodo, le sonde ripetute si sovrappongono e interferiscono, e il contrasto può essere errato di decine di punti percentuali. Con «Matrice comune» e **Risoluzione angolare** su **Auto**, il passo è scelto in modo che non si sovrappongano, e normalmente il problema non si presenta. Con un passo fisso, e con «Per direzione», ReciPro stima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ per angoli θ fino ad α e profondità z fino allo spessore (Δf < 0: sottofuoco). Se il passo è troppo grossolano, la barra di stato mostra un avviso, e il tooltip riporta $R$ e il passo necessario, $\lambda/(2R)$. L'immagine in sé non viene modificata. Ad esempio, a 200 kV con Cs = 1 mm, defocus di Scherzer e α = 25 mrad, $R$ è di circa 14 nm e il passo deve essere inferiore a circa 0,09 mrad. Con α = 10 mrad (predefinito), $R$ è di circa 1 nm e 0,4 mrad bastano. Che cosa cambiare dipende da che cosa si può cambiare:

    - La **Risoluzione angolare** è solo un'impostazione di calcolo. Un valore di $\lambda/(2R)$ o inferiore elimina la sovrapposizione con entrambi i metodi, senza cambiare le condizioni. Con «Matrice comune» basta anche **Auto**.
    - Il semiangolo di convergenza α si può cambiare nell'esperimento. Se α supera l'angolo che dà la sonda più fine per quel Cs (vedere [Semiangolo di convergenza consigliato](#recommended-alpha)), la sonda è larga anche nell'esperimento, e il tooltip lo segnala. Verificare che α corrisponda all'esperimento.
    - Cs e il rapporto tra gli angoli interno ed esterno del rivelatore sono fissati dallo strumento. Inserire i valori dello strumento invece di modificarli per evitare l'avviso.
- **Dimensione del pixel.** Scegliere una dimensione del pixel (**Risoluzione**) inferiore a $\lambda/(4\sin\alpha)$: 25 pm a 200 kV con α = 25 mrad, 6,3 pm con α = 100 mrad. Pixel più grandi non mostrano i dettagli più fini che la sonda può produrre, e la media dell'immagine può risultare alterata.
- **Correzione dei pixel negativi.** Dopo la sfocatura dovuta alle dimensioni della sorgente, ReciPro porta a 0 i pixel negativi separatamente nell'immagine elastica e in quella TDS, poi somma le due immagini. Per ciascuna delle due immagini, la barra di stato mostra un avviso se il minimo prima della correzione è inferiore a −10⁻⁸ e si verifica almeno una delle due condizioni seguenti: il suo valore assoluto supera il 5 % del massimo prima della correzione, oppure l'aumento della media supera l'1 % della media corretta. Il suggerimento sulla barra di stato riporta i valori. Con «Matrice comune», nelle condizioni usate per verificare l'accuratezza nessun pixel era negativo prima di questa correzione.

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

Con «Matrice comune» non occorre preoccuparsi della suddivisione della griglia. Con «Per direzione», sotto **Risoluzione angolare** nel riquadro *Opzioni STEM* delle *Impostazioni di simulazione* compaiono il numero di direzioni di incidenza e il loro passo quando tutte le riflessioni, comprese quelle HOLZ, possono cadere sulla griglia allineata. Altrimenti compare la suddivisione della griglia quadrata e, se è selezionata la casella **Calcola le mappe EDX**, anche quella consigliata, ad esempio `Griglia: 132² (consigliata: ≥48²)`. Questa griglia è determinata da **Risoluzione angolare** e dall'angolo di convergenza (vedere [Campionamento angolare della sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Al di sotto della suddivisione consigliata, il residuo hermitiano a ±q può superare la tolleranza e causare l'interruzione del calcolo; il valore appare perciò in arancione e ReciPro chiede conferma prima di avviare il calcolo.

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

ReciPro calcola le mappe EDX insieme all'immagine STEM, con lo stesso [metodo](#calculation-methods). Entrambi i metodi sommano, sullo spessore del campione, la ionizzazione dei gusci interni causata dagli elettroni nel campione.

**Matrice comune**

- La ionizzazione dovuta alle onde diffuse elasticamente e agli elettroni diffusi termicamente è calcolata dall'intensità elettronica in corrispondenza degli atomi. È compreso il concentrarsi degli elettroni diffusi vicino alle colonne atomiche. Le altezze degli atomi sono conservate, quindi si possono calcolare anche cristalli con un periodo lungo nella direzione del fascio.
- Rispetto al metodo dei fononi congelati, le intensità medie differivano di meno dello 0,6 % per le righe K di SrTiO₃ e forsterite e per la riga Sr L₃ di SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), e di meno dello 0,9 % per le righe L₃ e M₅ di Au.
- Il debole segnale di un elemento leggero che appare su una colonna pesante vicina può avere un errore di diversi punti percentuali. In cristalli contenenti Pb, l'intensità O-K sulle colonne di Pb (da 1/7 a 1/35 di quella sulle posizioni di O) era troppo alta dell'1–7 %.
- Con $B$ = 0 anche le intensità EDX possono discostarsi molto dalla realtà. Assegnare agli atomi valori di $B$ appropriati.

**Per direzione**

- La ionizzazione dovuta agli elettroni che hanno subito diffusione termica diffusa viene aggiunta come $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Qui $C(\mathbf R,z)$ è la frazione di elettroni che, con la sonda in $\mathbf R$, non sono stati diffusi termicamente fino alla profondità $z$, e $\mu_{00}$ è la ionizzazione per unità di profondità mediata sulla cella unitaria. Si assume così che gli elettroni diffusi si distribuiscano uniformemente nella cella unitaria. In realtà una parte di essi resta vicino alle colonne atomiche, quindi le intensità sono troppo basse per campioni spessi con elementi pesanti.
- Se il numero di onde diffratte impostato in **Onde** è troppo basso, si rischia di sottostimare la ionizzazione dei gusci interni, che avviene vicino ai nuclei. Le mappe EDX richiedono più onde diffratte dell'immagine STEM. Per SrTiO₃ [001] con $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), le intensità medie erano inferiori a quelle di «Matrice comune». La differenza era di circa 21 % (80 fasci) e 12 % (160 fasci) per Ti-K, e di circa 6 % e 1 % rispettivamente per O-K. Poiché la differenza dipende dall'elemento, dal guscio e dallo spessore, non usare questi valori come fattori di correzione; aumentare il numero di onde diffratte finché le intensità non cambiano più.
- Il valore di **Spessore della fetta (TDS)** determina il passo di integrazione in profondità. A titolo indicativo, l'errore di integrazione cresce all'incirca in proporzione a **Spessore della fetta (TDS)**: circa il 2–3 % a 1 nm, il 4–8 % a 2 nm e il 12–23 % a 4 nm (rispetto al picco, SrTiO₃ di 39 nm di spessore). Dimezzando lo spessore della fetta si dimezza all'incirca l'errore e si raddoppia circa il costo dell'integrazione in profondità.

Con **Per direzione** sulla griglia quadrata, in presenza di aberrazioni (ad esempio Cs = 1 mm con defocus di Scherzer e α = 25 mrad), la fase di aberrazione oscilla rapidamente sulla griglia delle direzioni della sonda. Anche con una griglia fine, il calcolo STEM-EDX può interrompersi con l'errore *non-Hermitian residual* per evitare artefatti di campionamento di alcuni punti percentuali nella mappa. Ridurre sensibilmente il valore di **Risoluzione angolare**, accettando tempi di calcolo più lunghi. In teoria, l'intensità media di una mappa EDX su un intero periodo del cristallo è indipendente dalle aberrazioni. Ne dipendono invece le intensità delle singole colonne atomiche e la media su un campo di vista limitato. Sulla griglia allineata con il reticolo reciproco (vedere **Risoluzione angolare**) non si interpola, quindi di norma questo errore non si presenta. Se il passo è troppo grossolano per la sonda, la mappa resta comunque errata (vedere la sonda ripetuta in [Accuratezza e limiti](#method-accuracy)). Verificare che riducendo il valore di **Risoluzione angolare** il risultato non cambi.

Con entrambi i metodi, i valori negativi dei pixel delle mappe EDX vengono portati a 0. La barra di stato mostra un avviso se il valore minimo prima della correzione è negativo e il suo valore assoluto supera il 5 % dell'intensità massima o se l'aumento dell'intensità media dovuto alla correzione supera l'1 % della media corretta. Il suggerimento riporta i dettagli per ciascun canale interessato.

---

## Costo computazionale

La simulazione STEM è computazionalmente onerosa, quindi impostare i seguenti parametri in modo appropriato.

| Fattore | Impatto |
|--------|--------|
| **Angolo di convergenza** | Maggiore → più sovrapposizione dei dischi CBED → costo più elevato |
| **Onde di Bloch** (Per direzione) | Il costo del problema agli autovalori scala come N³ |
| **Cristallo e direzione del fascio** (Matrice comune) | Cella unitaria più grande, simmetria più bassa o indici dell'asse di zona più alti → più tempo e più memoria |
| **Parametri di spostamento atomico** (Matrice comune) | Assenti o molto piccoli → servono molte più direzioni di incidenza → molto più tempo, soprattutto per le mappe EDX |
| **Spessore** (Matrice comune) | Maggiore → le onde si propagano per una distanza più lunga → più tempo |
| **Mappe EDX** | Più canali elemento/guscio → più tempo e più memoria |
| **Risoluzione angolare** | Con «Matrice comune», **Auto** è di solito l'impostazione più veloce. Con un passo fisso, il numero di direzioni di incidenza cresce come l'inverso del quadrato del passo |
| **Pixel dell'immagine (Dimensione)** | Con **Per direzione** influisce solo sulla sintesi finale nello spazio reale (pixel × numero di vettori $Q$); le fasi 1–4 non ne dipendono |

---

## Importanza del fattore di temperatura

Per simulare la diffusione termica diffusa in HAADF-STEM, specificare per ogni sito parametri di spostamento atomico appropriati (B isotropo o parametri anisotropi). Questi parametri determinano il fattore di Debye–Waller. Usare valori noti, per esempio di letteratura. Se il valore è ignoto, per una prova si può usare $B \approx 0.5\ \text{Å}^2$. I siti con spostamento nullo non contribuiscono alla TDS. Se lo spostamento è nullo per tutti i siti, l'intensità TDS è zero e l'immagine HAADF non viene calcolata correttamente. In questo caso nel riquadro delle opzioni STEM compare in arancione **Nessun parametro di spostamento atomico efficace: calcolo senza vibrazione termica (TDS = 0). Le immagini in campo scuro possono differire molto da quelle sperimentali.** Il calcolo resta possibile. L'avviso scompare appena si assegna un parametro di spostamento efficace positivo ad almeno un sito con occupazione non nulla. Verificare quindi tutti i siti.

Il modo in cui si calcola il segnale TDS dipende dal [metodo](#calculation-methods). «Matrice comune» segue gli elettroni diffusi termicamente fino alla superficie di uscita. «Per direzione» usa un'approssimazione locale del nucleo del rivelatore e non calcola la diffrazione dopo la diffusione diffusa. L'approssimazione locale è meno accurata per rivelatori stretti, elementi pesanti e basse tensioni di accelerazione. Consultare [Accuratezza e limiti](#method-accuracy) prima di usare intensità assolute.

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

Le forme normalizzate delle mappe concordano entro 1–2 % per Ti-K e Sr-L nel limite sottile. I **totali** differiscono del ±10–17 % perché i due codici prendono le sezioni d'urto di ionizzazione da fonti diverse (Bote–Salvat in ReciPro, tabelle del gruppo Allen in py_multislice). In questa figura (v4.945) il rapporto ReciPro / py_multislice cala inoltre con lo spessore, perché quella versione non contava la ionizzazione dovuta agli elettroni diffusi termicamente. Le versioni successive la includono. Senza aberrazioni e con «Matrice comune», il rapporto dei totali tra 3,91 e 62,48 nm è 1,10–1,09 per O-K, 0,97–0,94 per Ti-K e 1,00–0,99 per Sr-L (senza questa ionizzazione 1,09–0,90, 0,94–0,71 e 0,93–0,69). A 62,48 nm il rapporto Ti-K / O-K è 0,86 volte quello di py_multislice. Per Au [001] a 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L è 1,02 volte il valore di un calcolo a fononi congelati. <!-- 261226Cl 測り直し: 新しい行列共有 -->

Il rapporto completo, con le curve quantitative e l'analisi in frequenza spaziale, è disponibile in PDF: [Confronto di simulazioni STEM-EDX con py_multislice e ReciPro (v4.945, set di dati di ionizzazione v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Vedere anche

- [Simulatore HRTEM/STEM (panoramica)](index.md)
- [Simulazione HRTEM](1-hrtem-simulation.md)
- [Simulazione del potenziale](3-potential-simulation.md)
- [Appendice A3.4 — Calcolo STEM](../appendix/a3-bloch-wave/stem.md)
