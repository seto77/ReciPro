---
title: Diffraction Simulator
---

# Simulatore di diffrazione

Il **Simulatore di diffrazione** simula i pattern di diffrazione di raggi X, neutroni ed elettroni da cristallo singolo.

![Simulatore di diffrazione](../../assets/cap-it-auto/FormDiffractionSimulator.png)

L'area di disegno del pattern di diffrazione è a sinistra e il pannello **Impostazioni di simulazione** a destra. La combinazione di sorgente d'onda e ottica determina la modalità (diffrazione di raggi X, diffrazione di neutroni, SAED, PED, CBED), e i pannelli di destra cambiano di conseguenza.

---

## Come questa pagina e le pagine delle modalità si suddividono il lavoro

Questa pagina tratta le operazioni comuni a ogni modalità. Per le voci delle **Impostazioni di simulazione**, vedi la pagina di ciascuna modalità nel [Riferimento rapido alle modalità](#riferimento-rapido-alle-modalità).

Il **Simulatore ALCHEMI** non è una modalità ma una finestra figlia che si apre dal menu **Opzioni** ([Simulazione ALCHEMI](4-alchemi-simulation.md)).

Nascondendo il Simulatore di diffrazione si nascondono anche tutte le sue finestre figlie. Quando viene mostrato di nuovo, si riapre da sola solo la finestra CBED (in modalità convergenza).

---

## Riferimento rapido alle modalità

| Sorgente d'onda | Ottica | Modalità | Pagina |
|------------|--------------------|------|------|
| Elettroni | Fascio parallelo | SAED (diffrazione elettronica di area selezionata) | [Simulazione SAED](1-saed-simulation.md) |
| Elettroni | Precessione (elettroni) | PED (diffrazione elettronica a precessione) | [Simulazione PED](2-ped-simulation.md) |
| Elettroni | Convergenza (elettroni) | CBED (diffrazione elettronica a fascio convergente) | [Simulazione CBED](3-cbed-simulation.md) |
| Raggi X | Fascio parallelo | Diffrazione di raggi X | [Simulazione di diffrazione di raggi X](5-x-ray-neutron-diffraction.md) |
| Raggi X | Precessione (raggi X, ZOLZ) | Raggi X a precessione (camera di precessione) | [Simulazione di diffrazione di raggi X](5-x-ray-neutron-diffraction.md) |
| Raggi X | Back Laue (raggi X) | Laue in retrodiffusione | [Simulazione di diffrazione di raggi X](5-x-ray-neutron-diffraction.md) |
| Neutroni | Fascio parallelo | Diffrazione di neutroni | [sezione neutroni della Simulazione di diffrazione di raggi X](5-x-ray-neutron-diffraction.md) |

> **Nota**: Ogni cambio della sorgente d'onda riporta sempre l'ottica a **Fascio parallelo**. La selezione di **Precessione (elettroni)** o **Convergenza (elettroni)** commuta automaticamente il calcolo dell'intensità su **Teoria dinamica**. **Teoria dinamica** è disponibile solo per gli elettroni (selezionando raggi X o neutroni si torna a **Cinematica & err. ecc.**).

---

## Scorciatoie da tastiera e mouse

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Aprire questa pagina del manuale online |
| Trascinamento sinistro vicino al centro | Inclinare il cristallo |
| Trascinamento sinistro nell'area esterna | Far ruotare il cristallo attorno all'asse del fascio |
| Doppio clic sinistro su un riflesso | Mostrare i dettagli del riflesso (indice, *d*, fattore di struttura, errore di eccitazione) |
| Trascinamento centrale | Spostare il pattern |
| <kbd>CTRL</kbd> + Trascinamento centrale | Spostare il centro del rivelatore (quando l'area del rivelatore è mostrata) |
| Rotellina del mouse | Zoom avanti / indietro di ×2 per scatto; il punto sotto il cursore viene portato al centro della vista (con **Fissa** spuntata viene mantenuto il centro fissato) |
| Clic destro | Zoom indietro (×1/1.2) |
| Trascinamento destro di un riquadro | Zoom avanti sulla regione selezionata |
| Doppio clic destro sulla barra di stato | Copiare un riepilogo testuale delle impostazioni correnti (cristallo e angoli di Eulero, sorgente, ottica, calcolo dell'intensità, geometria del rivelatore e così via) |
| Doppio clic destro su un pulsante di livello acceso (**Riflessi** / **Linee di Kikuchi** / **Anelli di Debye** / **Scala**) | Far lampeggiare quel livello accendendolo e spegnendolo |

Questo elenco si trova anche nel menu **Suggerimenti scorciatoie** della finestra. Funzionano anche qui le scorciatoie della finestra principale per ruotare il cristallo (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + tasti freccia).

→ Vedi **[21. Scorciatoie da tastiera e mouse](../21-shortcuts.md)** per tutte le finestre, comprese le finestre figlie.

---

## Area principale

### Posizione del mouse

La riga **Posizione mouse:** sopra il pattern mostra, per la posizione del cursore, *d* e *d*⁻¹ (in nm e nm⁻¹ oppure in Å e Å⁻¹, secondo l'unità di lunghezza della finestra principale) e 2θ (in gradi e in rad, oppure in mrad sotto 0.1 rad). Spuntare **Dettagli** aggiunge le coordinate del rivelatore (mm, origine = piede della perpendicolare dal campione), le coordinate nello spazio reale (mm, origine = cristallo) e le coordinate nello spazio reciproco (nm⁻¹). In modalità Back Laue i valori di *d* e dello spazio reciproco sono mostrati come "-", e 2θ è l'angolo di diffusione, che vale 180° in corrispondenza del foro del fascio al centro e diminuisce verso l'esterno.

---

## Menu "File"

![Menu File](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Voce di menu | Descrizione |
|-----------|-------------|
| **Salva immagine** | Salvare il pattern di diffrazione visualizzato, **Come immagine (formato PNG)** o **Come metafile (EMF/SVG/PDF)**. Il tipo di file scelto nella finestra di salvataggio decide il formato del metafile. Riflessi, indici ed etichette restano vettoriali; nel PDF parte del testo può essere convertita in tracciati. I file PNG contengono anche le condizioni del calcolo come testo in inglese (*Description*). |
| **Salva area rivelatore** | Salvare solo l'area del rivelatore (PNG / EMF / SVG / PDF) sulla griglia di pixel del rivelatore. Visibile solo mentre l'area del rivelatore è mostrata. Se è caricata un'immagine sovrapposta, viene chiesto se includerla. |
| **Salva dischi CBED** | Solo in modalità CBED: salvare i dischi calcolati **come immagini singole (formato PNG / TIFF)** o **come immagine collettiva (formato PNG / TIFF)**. Sempre i dischi CBED, anche mentre è mostrata l'area del rivelatore. Il TIFF contiene l'intensità calcolata (fascio incidente = 1), indipendente dalla luminosità e da γ; il PNG contiene i colori visualizzati. Entrambi contengono le condizioni del calcolo come testo in inglese. |
| **Copia** | Copiare l'immagine visualizzata negli appunti (**come immagine** / **come metafile (EMF)**). |
| **Copia area rivelatore** | Copiare negli appunti la stessa area di **Salva area rivelatore**. |
| **Copia dischi CBED** | Solo in modalità CBED: copiare i dischi **come immagine collettiva**. |
| **Salva video** | Registrare un video del **Pattern di diffrazione** o della vista dello **Spazio reciproco**. |
| **Imposta pagina / Anteprima di stampa / Stampa** | Stampare il pattern visualizzato. |

### Preimpostazioni {#preset}

![Menu Preimpostazioni](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Impostano solo la radiazione e la sua energia: **Elettroni 300 kV**, **Elettroni 200 kV**, **Elettroni 120 kV**, **Raggi X 30 keV**, **Raggi X 20 keV**, **Raggi X 17.48 keV (MoKα₁)** e **Raggi X 8.048 keV (CuKα₁)** (le ultime due selezionano la riga Kα₁ di Mo e di Cu, rispettivamente).

### Menu Opzioni e Guida

| Voce di menu | Descrizione |
|-----------|-------------|
| **Opzioni > Compressione dinamica** | Apre la finestra [Compressione dinamica](#dynamic-compression) (insieme alla finestra della geometria del rivelatore). |
| **Opzioni > Simulatore ALCHEMI...** | Apre il [Simulatore ALCHEMI](4-alchemi-simulation.md). |
| **Guida > Concetto base del metodo di Bethe** | Apre nel browser l'[appendice sulle onde di Bloch](../appendix/a3-bloch-wave/index.md) del manuale online. |

---

## Barra degli strumenti {#toolbar}

![Barra degli strumenti](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Pulsante | Descrizione |
|--------|-------------|
| Riflessi / Linee di Kikuchi / Anelli di Debye / Scala | Mostrare / nascondere ciascun livello |
| Index / d / 1/d / Distanza / 2θ / χ / Err. eccit. / Intensità | Scelta dell'etichetta associata a ciascun riflesso (indice, *d*, 1/*d*, distanza, 2θ, χ, errore di eccitazione, intensità) |

---

## Informazioni su schermo e rivelatore

### Schermo

![Schermo](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Elemento | Descrizione |
|------|-------------|
| **Risoluzione** | La dimensione di un pixel dello schermo, in **mm/px** (sul piano del rivelatore) o in **nm⁻¹/px** (selezionabile; predefinito 0.08 mm/px). È una scala di visualizzazione, quindi non deve corrispondere alla dimensione effettiva del pixel del rivelatore, e cambia quando esegui lo zoom con il mouse. |
| **Dimensione (L×A)** | Larghezza e altezza in pixel dell'area di disegno. Il limite superiore dipende dalla risoluzione del display. |
| **Imposta il centro su / Fissa** | Porta il centro dell'area di disegno sul piede della perpendicolare (**piede**), sullo **spot diretto** o sul centro del **rivelatore** (quest'ultimo solo quando è definita un'area del rivelatore). Con **Fissa** spuntata (predefinito) il centro resta lì e lo spostamento con il mouse è disabilitato. |
| **Ribalta orizzontale / Ribalta verticale / Immagine negativa** | Ribaltamento orizzontale e verticale e inversione dei colori, per far corrispondere l'orientazione o il contrasto di un'immagine sperimentale. **Immagine negativa** non inverte i colori dei cristalli, le scale di colore della visualizzazione gaussiana, la vista 3D e un'immagine sovrapposta. |
| **Spazio reciproco** | Apre accanto al pattern una vista 3D della sfera di Ewald e dei punti del reticolo reciproco, mostrando quali riflessi sono eccitati. Il suo pannello **Opzioni** imposta i colori (riflessi vicini / lontani dalla sfera di Ewald, sfera di Ewald, origine, guida di direzione), il raggio dei riflessi in 3D (nm⁻¹), la soglia di intensità relativa (%), la trasparenza dei riflessi lontani dalla sfera di Ewald, le etichette e la direzione di vista (pulsanti freccia con un **Passo** angolare, **Azzera vista**). |

### Rivelatore (lunghezza di camera)

![Rivelatore (lunghezza di camera)](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Lungh. camera 2** : Distanza (mm) dal campione al piede della perpendicolare condotta sul piano del rivelatore (predefinita 1000 mm). Coincide con la consueta lunghezza di camera quando il rivelatore non è inclinato (τ = 0).
- **Dettagli** : Apre la finestra delle impostazioni della [Geometria del rivelatore](#detector-geometry).

### Varie {#misc}

![Varie](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Sensibilità di rotazione** : Quantità di rotazione del cristallo per pixel di trascinamento del mouse.
- **Simulazione portacampioni TEM** : Apre la finestra descritta nella sezione seguente.

---

## Simulazione del portacampioni TEM

![Simulazione del portacampioni TEM](../../assets/cap-it-auto/FormDiffractionSimulatorHolder.png)

Impostando gli angoli di inclinazione di un **portacampioni TEM** a doppia inclinazione (**Inclinazione X** = rotazione primaria, **Inclinazione Y** = rotazione secondaria) si aggiornano il pattern di diffrazione e l'orientazione del cristallo. Le orientazioni raggiungibili possono essere mostrate su uno stereogramma.

- **Collega alla direzione corrente** : assume l'orientazione attuale del cristallo come riferimento del portacampioni ai valori indicati di Inclinazione X / Inclinazione Y.
- **Impostazioni TEM** : la direzione sullo stereogramma verso cui un'Inclinazione X positiva sposta il marcatore del portacampioni (predefinita −29°; l'asse di rotazione dell'Inclinazione X è a 90° da essa) e la polarità di Inclinazione Y (+: un'Inclinazione Y positiva sposta il marcatore a 90° in senso antiorario da quella direzione).
- **↻ ruota 180°** : ruota il cristallo di 180° attorno al fascio, anche quando un asse o un piano è fissato nella finestra principale.
- **Doppio clic sinistro sullo stereogramma** : imposta l'inclinazione del portacampioni su quel punto.
- **Abilita tasti freccia** : se spuntata, ←/→ fanno avanzare a passi Inclinazione X e ↑/↓ Inclinazione Y mentre questa finestra è attiva (passo 0.1–2°, predefinito 0.2°).

Se il cristallo o la sua orientazione sono stati cambiati in un'altra finestra, l'orientazione e l'inclinazione di quel momento diventano il nuovo riferimento quando questa finestra viene mostrata di nuovo o quando si modifica Inclinazione X / Inclinazione Y.

---

## Schede di overlay del disegno {#drawing-overlay-tabs}

Le schede delle linee di Kikuchi, degli anelli di Debye e della scala sono attive quando il rispettivo livello è abilitato nella barra degli strumenti.

### Generale {#general}

![Scheda Generale](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Imposta la dimensione del testo delle etichette (**Dim. testo**) e i colori del **Testo** delle etichette, del marcatore **Piede perpendicolare dal campione**, del marcatore **Posizione diretta** e dello **Sfondo** (i due marcatori possono essere disattivati). I colori dei riflessi si impostano in **Aspetto** di ciascuna modalità.

### Linee di Kikuchi

![Scheda Kikuchi](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Scheda Kikuchi (modalità Dinamico)](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- **Selezione dei riflessi** : Scegli quali riflessi generano le linee di Kikuchi. O **Fattore di struttura** (i primi *N* riflessi per $\lvert F_{hkl}\rvert$, incluse le eventuali riflessioni consecutive equivalenti per simmetria all'ultima selezionata, campo **Max**; 1–1000, predefinito 100) oppure **Soglia 1/d** (tutti i riflessi il cui 1/d è inferiore alla soglia; 0–100 nm⁻¹, predefinito 10).
- **Modalità** : Come vengono disegnate le linee di Kikuchi (predefinito **Cinematico**).
    - **Geometrico** : tutte le linee selezionate in un colore fisso.
    - **Cinematico** : la scurezza della linea segue l'intensità relativa cinematica di ogni riflessione.
    - **Dinamico** : profili di banda dinamici a due onde con la diffusione termica diffusa come sorgente. Le linee chiare di eccesso compaiono sul lato degli angoli alti e le linee scure deficienti verso il fascio diretto. Lo spessore del campione è condiviso con le impostazioni di intensità. Sono significative solo le forme relative dei profili; considera l'asimmetria eccesso/deficiente delle bande deboli solo come indicazione. Durante il calcolo, e per raggi X e neutroni, vengono disegnate linee geometriche (in quest'ultimo caso l'avviso indica *Solo elettroni: come linee*).
- **Impostazioni Geometrico / Cinematico** : **Colore delle linee di Kikuchi** e **Spessore linea**.
- **Impostazioni Dinamico** :
    - **Eccesso** / **Deficiente** : colori del lato chiaro (contrasto positivo) e scuro (contrasto negativo) delle bande.
    - **Bande** : Numero di bande disegnate (le *N* migliori per contrasto dinamico; 1–50, predefinito 30).
    - **Qualità** : Punti di campionamento attraverso ogni banda (Veloce 65 / Standard 129 / Alta 257; predefinito Standard).
    - **Contrasto** : Guadagno di visualizzazione applicato al contrasto di banda prima della compressione.
    - **Scala** : Curva di compressione della luminosità (Linear / Log / Tanh; predefinito Tanh). È una trasformazione di visualizzazione, non una risposta fisica della camera.
    - **Luminosità fissa** : Blocca la normalizzazione della luminosità, ad es. per confrontare orientazioni o spessori diversi.
    - La riga grigia mostra gli avvisi e il numero di bande disegnate. *source-loss unbalanced* significa che la generazione della diffusione diffusa e l'assorbimento dell'onda elettronica sono calcolati con modelli diversi. *B→0.5 Å²* significa che si usa *B* = 0.5 Å² per gli atomi il cui *B* non è impostato o è praticamente nullo (i dati del cristallo non vengono modificati).

### Anelli di Debye

![Scheda Debye](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Ignora intensità di diffrazione** : Disegna tutti gli anelli di Debye con lo stesso colore e la stessa intensità, ignorando il fattore di struttura del cristallo. Usala per un confronto puramente geometrico.
- **Mostra etichette indici** : Mostra gli indici {*hkl*} vicino a ciascun anello (quattro indici {*hkil*} quando nella finestra principale è attiva **Opzioni ▸ Usa indici di Miller-Bravais (hkil)** e il cristallo usa assi esagonali).

### Scala {#scale}

![Scheda Scala](../../assets/cap-it-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **Linea scala 2θ / Linea scala azimutale** : **2θ** rappresenta un angolo di diffusione costante (cerchi concentrici; in modalità Back Laue il centro è a 180°), l'azimut rappresenta un angolo di azimut costante (linee radiali dal centro). I colori sono configurabili in modo indipendente.
- **Spessore linea** : Spessore delle linee di scala.
- **Suddivisione** : Densità delle linee di scala, **Fine** / **Media** (predefinito) / **Grossolana**.
- **Mostra etichette scala** : Se disegnare etichette numeriche sulle linee di scala.

---

## Informazioni sui riflessi di diffrazione {#diffraction-spot-information}

Elenca le grandezze calcolate per ogni riflessione. Si apre con **Dettagli riflessi** nel riquadro **Calcolo intensità**. Le colonne Φ, intensità e intensità cumulativa sono significative per la SAED dinamica e la PED. Le ampiezze e le intensità all'interno dei dischi CBED non sono elencate. Per raggi X e neutroni, $S_g$, $P_g$ e $Q_g$ sono calcolati con la lunghezza d'onda effettiva (senza correzione di rifrazione) e le colonne del potenziale sono nascoste.

![Informazioni sui riflessi di diffrazione](../../assets/cap-it-auto/FormDiffractionSpotInfo.png)

### Schema e definizioni

Lo schema (in alto a sinistra) mostra i vettori sulla sfera di Ewald e definisce le grandezze usate nella tabella ($\hat{\mathbf{n}}$ è il versore normale alla superficie del campione, $\mathbf{k}$ è il vettore d'onda incidente, $\mathbf{g}$ è il vettore del reticolo reciproco).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Errore di eccitazione:** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Funzione di valutazione:** $R = |\mathbf{g}|\, Q_g^2$ — le riflessioni con valori più bassi vengono incluse per prime nel calcolo dinamico. Per il fascio trasmesso $g=0$ si ha $R=0$. Nella SAED dinamica e nella PED le riflessioni sono normalmente elencate in ordine crescente di $R$.

### Colonne della tabella

| Colonna | Significato |
|--------|---------|
| **R** | funzione di valutazione (sopra) |
| **h, k, (i,) l** | Indici di Miller (*i* compare solo per i cristalli descritti con assi esagonali quando sono attivi gli indici di Miller-Bravais) |
| **d** | distanza interplanare (nm) |
| **gX, gY, gZ** | componenti del vettore del reticolo reciproco *g* (1/nm) |
| **\|g\|** | modulo di *g* (1/nm) |
| **Vg re / Vg im** | coefficiente di Fourier del potenziale del cristallo per la diffusione elastica, $V_g$ (reale / immaginario) |
| **V'g re / V'g im** | potenziale immaginario (di assorbimento) per la diffusione termica diffusa (TDS), $V'_g$ (reale / immaginario) |
| **Sg** | errore di eccitazione (sopra; 1/nm) |
| **Pg, Qg** | grandezze ausiliarie (sopra) |
| **Φ re / Φ im** | Ampiezza complessa $\Phi$ alla superficie di uscita nella SAED dinamica (parte reale e immaginaria). Nella PED la parte reale è la radice quadrata dell'intensità mediata sulle orientazioni e quella immaginaria è zero. Non si conserva alcuna informazione sulla fase |
| **\|Φ\|^2** | intensità diffratta $\lvert\Phi\rvert^2$ di quel riflesso |
| **Σ\|Φ\|^2** | somma cumulativa di $\lvert\Phi\rvert^2$ fino alla riga corrente. Se l'assorbimento è trascurabile e i fasci sono quasi paralleli, la somma finale consente una verifica approssimativa della conservazione dell'intensità |

### Unità di potenziale e altri controlli

- **Unità di potenziale:** commuta il potenziale visualizzato tra **Vg [eV]** (energia potenziale dell'elettrone, eV) e **Ug [nm⁻²]** (la grandezza scalata $U_g = (2 m_0/h^2)\, V_g$ che entra nelle equazioni delle onde di Bloch). Le intestazioni delle colonne cambiano di conseguenza tra *Vg / V'g* e *Ug / U'g*. Mostrata solo per gli elettroni.
- Sopra la tabella sono mostrati la tensione di accelerazione, la lunghezza d'onda ($\lambda = 1/k_\text{vac}$), il rapporto di massa relativistico $m/m_0$, il rapporto di velocità $v/c$, il volume del reticolo, lo spessore del campione (calcolo dinamico; in CBED, lo spessore selezionato nella finestra CBED) e il semiangolo di convergenza α (CBED). Le voci non applicabili vengono mostrate come "-".
- **Nota 1:** l'unità di lunghezza è **nm**, non Å. **Nota 2:** l'unità di numero d'onda è **1/nm**, non 2π/nm.
- **Cifra significativa** : numero di cifre significative mostrate nella tabella (1–16, predefinito 4). **Adatta larghezza colonna automaticamente** regola la larghezza delle colonne in base al contenuto.
- **Copia negli appunti** / **Salva come CSV** : esporta le colonne visibili come testo che può essere incollato in un foglio di calcolo, oppure come file CSV. Entrambi iniziano con righe `# key: value` che riportano le condizioni di calcolo. Il separatore decimale nel file CSV è sempre il punto. La copia riunisce gli indici in una cella; il CSV usa colonne distinte.

---

## Geometria del rivelatore {#detector-geometry}

Una finestra per impostare la geometria del rivelatore (lunghezza di camera, inclinazione) e sovrapporre un'immagine sperimentale. Aprila da **Dettagli** nel gruppo **Geometria rivelatore & immagine sovrapp.**. Per le definizioni del sistema di coordinate, vedi [Sistema di coordinate del rivelatore](../appendix/a1-coordinate-system/2-diffraction.md).

![Geometria del rivelatore](../../assets/cap-it-auto/FormDiffractionSimulatorGeometry.png)

### Impostazioni della geometria del rivelatore

![Impostazioni della geometria del rivelatore](../../assets/cap-it-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Specifica **Lunghezza camera 2** (mm, 1–10000, predefinita 1000) e l'inclinazione del rivelatore **τ** (da −200 a 200°) attorno a un asse nel piano con azimut **φ**. Per [Back Laue](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue) si usa solo **Lunghezza camera 2**.

Rilasciando un file `.prm` se ne caricano le voci memorizzate (sorgente e lunghezza d'onda, lunghezza di camera 2, τ, φ, posizione del piede, dimensione del pixel e dimensione del rivelatore) e si attiva l'area del rivelatore. Le voci non presenti nel file restano invariate.

### Area del rivelatore e immagine sovrapposta

![Area del rivelatore e immagine sovrapposta](../../assets/cap-it-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Spunta **Imposta area del rivelatore & immagine sovrapposta.** per specificare la dimensione del rivelatore in pixel (predefinita 1024 × 1024), **Dim. pixel** (mm, predefinita 0.1) e la posizione del piede **fx, fy** (**Piede:**, px, predefinita 512, 512). Si tratta del piede della perpendicolare dal campione al piano del rivelatore, che coincide con la posizione del fascio diretto solo quando il rivelatore non è inclinato (τ = 0).

Carica un'immagine sperimentale (**Carica** o trascinamento) e regola la geometria del rivelatore finché i suoi riflessi coincidono con la simulazione. La sovrapposizione si controlla con **Opacità**, **Gradiente** (pellicola positiva/negativa), **Scala 1** (log/lineare), **Scala 2** (Gray / Cold-warm / Spectrum / Fire), **Int. max / Int. min**, **Ruota 90°** e **Cancella**. Il caricamento di un'immagine `.ipa` imposta τ = 0 (il file non contiene inclinazione), porta il piede al centro dell'immagine e imposta la lunghezza di camera 2 alla distanza della pellicola. **Schema** mostra uno schizzo della geometria.

---

## Compressione dinamica {#dynamic-compression}

![Compressione dinamica](../../assets/cap-it-auto/FormDiffractionSimulatorDynamicCompression.png)

Una finestra per simulare la diffrazione da un campione compresso da onda d'urto (compressione dinamica).

1. Trascina sulla finestra un file `.txt` separato da tabulazioni con tre colonne (profondità in µm, tempo in ns, pressione in MBar). Il cursore **Tempo** (ns) seleziona il profilo mostrato nel grafico (asse orizzontale: profondità).
2. Trascina le due linee verticali nel grafico (**Fronte** / **Retro**) per impostare il fronte e il retro della compressione.
3. Imposta il modello di compressione (**2018 model** / **2019 model**), la velocità dell'onda d'urto **Us** e quella dell'onda di rilascio **Ur** (km/s), l'**EOS** (K0, K'0), il **Piano d'urto** / **Piano scorrim.**, le distribuzioni di rotazione delle aree compressa e rilasciata e il coefficiente di assorbimento di massa. Se l'ampiezza di rotazione σ (o **Div. angolari**) è 0, per quell'asse di rotazione viene calcolato un solo angolo.
4. Se necessario, imposta l'incremento di Ω e **Salva pattern** (`#.tif`), quindi premi **Simula**. Al termine il cristallo e la sua orientazione vengono ripristinati.

---

## Simulatore ALCHEMI

Una finestra figlia che calcola **curve di rocking di ionizzazione risolte per sito**. Si apre dal menu **Opzioni**. Per le impostazioni e l'ambito di validità, vedi **[Simulazione ALCHEMI](4-alchemi-simulation.md)**.

---

## Argomenti correlati

- [Calcolo dinamico (nucleo condiviso)](../appendix/a3-bloch-wave/calculation.md)
- [Sistema di coordinate del rivelatore](../appendix/a1-coordinate-system/2-diffraction.md)
