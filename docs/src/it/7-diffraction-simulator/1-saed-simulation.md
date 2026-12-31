# Simulazione SAED (Selected Area Electron Diffraction)

La simulazione **SAED (Selected Area Electron Diffraction)** calcola i pattern di diffrazione elettronica di un monocristallo prodotti da un fascio elettronico parallelo. Questa è la modalità predefinita del [simulatore di diffrazione](index.md).

> Per le operazioni comuni a tutte le modalità, come i menu, le informazioni sul rivelatore, la visualizzazione dello spazio reciproco, le linee di Kikuchi e il salvataggio, vedere la [pagina panoramica](index.md).

Condizioni GUI: Sorgente d'onda = Elettroni, Ottica = Fascio parallelo, Calcolo intensità = Solo errore di ecc. / Cinematica & err. ecc. / Teoria dinamica.

![Simulatore di diffrazione in modalità SAED](../../assets/cap-it-auto/FormDiffractionSimulator-saed.png)

---

## Panoramica

Le posizioni degli spot derivano dalla relazione geometrica tra la sfera di Ewald e i punti del reticolo reciproco, e la luminosità è calcolata secondo la modalità di calcolo dell'intensità selezionata.

---

## Sorgente d'onda {#wave-length}

![Sorgente d'onda](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Impostare la sorgente di radiazione su **Elettroni**. Inserire l'**Energia** (keV) o la **Lungh. d'onda** (Å o nm, commutabile; predefinito Å) e ReciPro calcola l'altra grandezza con la relazione relativistica fra energia e lunghezza d'onda. Il valore iniziale è 200 keV.

---

## Ottica (fascio incidente) {#incident-beam-mode}

![Ottica](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Impostare **Ottica** (la geometria del fascio incidente) su **Fascio parallelo**. Per le altre scelte, vedere il [Riferimento rapido alle modalità](index.md#riferimento-rapido-alle-modalità).

---

## Calcolo intensità {#intensity-calculation}

![Calcolo intensità](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Seleziona come vengono calcolate le intensità degli spot.

### Solo errore di eccitazione

La dimensione o la luminosità dello spot dipende dalla distanza radiale del punto del reticolo reciproco dalla sfera di Ewald. Con **Sfera piena** si omettono gli spot a distanza maggiore o uguale a **Raggio riflesso**. Con **Gaussiana** la soglia di esclusione è tre volte **Raggio riflesso**. Questa modalità trascura il fattore di struttura del cristallo. È la più rapida ed è adatta a verificare le posizioni degli spot.

Solo in questa modalità compaiono le seguenti opzioni:

| Opzione | Descrizione |
|--------|-------------|
| **Escludi tutte le riflessioni proibite** | Nasconde ogni riflessione proibita dal gruppo spaziale (centratura reticolare, assi elicoidali e piani di slittamento). Spuntarla spunta e blocca anche l'opzione successiva. |
| **Escludi le riflessioni proibite dalla centratura reticolare** | Nasconde solo le riflessioni proibite dalla centratura reticolare (attiva per impostazione predefinita). |
| **Disegna tutti i riflessi con lo stesso raggio** | Disegna ciascuno spot incluso con le dimensioni e la luminosità che avrebbe sulla sfera di Ewald. La soglia di esclusione resta invariata. |

Le riflessioni proibite che restano visibili sono disegnate nei colori **Spot estinti** (vedere [Aspetto degli spot](#spot-appearance)).

### Cinematica

Oltre all'errore di eccitazione, nel calcolo dell'intensità viene incluso il quadrato del modulo del fattore di struttura $\lvert F_{hkl} \rvert^2$. Le regole di estinzione vengono riprodotte correttamente, rendendo questa modalità adatta a campioni sottili o a diffrazione debole.

### Dinamica (metodo delle onde di Bloch, solo elettroni)

Il metodo delle onde di Bloch (metodo di Bethe) tiene conto della diffusione multipla. È utile per campioni spessi o riflessioni fortemente eccitate. Per la teoria, vedere [Appendice A3. Metodo delle onde di Bloch](../appendix/a3-bloch-wave/calculation.md).

---

## Impostazioni onde di Bloch (teoria dinamica) {#bloch-wave-settings-dynamical-theory}

![Impostazioni onde di Bloch](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Mostrato solo quando **Calcolo intensità = Teoria dinamica**.

| Parametro | Descrizione |
|-----------|-------------|
| **Onde diffratte** | Numero richiesto di fasci diffratti (8–1000, valore predefinito 240). In caso di parità alla soglia di selezione, il numero effettivo può essere maggiore. Verificare la convergenza aumentando il numero di fasci. Il costo del calcolo degli autovalori cresce come $O(N^3)$ |
| **Spessore** | Spessore del campione (nm) usato nel calcolo dinamico (0.01–10000 nm, predefinito 50 nm) |

---

## Aspetto degli spot {#spot-appearance}

![Aspetto](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

- **Sfera piena / Gaussiana** : il modello geometrico del punto del reticolo reciproco (predefinito **Sfera piena**).
    - **Sfera piena** : disegna la sezione (un cerchio) tra una sfera e la sfera di Ewald. Il raggio della sfera è $R\,I^{1/3}$ per **Cinematica & err. ecc.** (volume della sfera ∝ intensità) ed $R$ per **Solo errore di ecc.**. Per **Teoria dinamica** viene disegnato un disco di raggio $R\,I_\text{dyn}^{1/2}$ (area ∝ intensità) senza il taglio con la sfera di Ewald.
    - **Gaussiana** : disegna una gaussiana bidimensionale con $\sigma = R$. Nelle modalità **Solo errore di ecc.** e **Cinematica & err. ecc.** è una sezione di una gaussiana tridimensionale. In modalità dinamica, su scala lineare, il suo integrale è proporzionale all'intensità di diffrazione.
- **Opacità** : opacità degli spot (0–100 %; 100 % è opaco). Con **Gaussiana**, il cursore modifica l'opacità, che dipende dall'intensità, solo se la scala dei colori è **Gray**.
- **Raggio riflesso (R)** : raggio virtuale del punto del reticolo reciproco (nm⁻¹; 0.01–1, predefinito 0.2).
- **Luminosità**, **Scala colori**, **Scala log** : mostrati solo in modalità **Gaussiana**. **Luminosità** scala l'intensità integrata della gaussiana disegnata; **Scala colori** è **Gray** (spot nei colori degli spot indicati sotto), **Cold-warm**, **Spectrum** o **Fire**; **Scala log** visualizza le intensità su scala logaritmica (utile per pattern con grande contrasto di intensità).
- **Colore riflesso** : mostrato finché la **Scala colori** è **Gray** (impostazione iniziale). **Spot generali**, **Spot estinti (vite/slitt.)** e **Spot estinti (centratura)** impostano i colori delle riflessioni permesse e proibite.
- **Colore per cristallo** : se selezionato, gli spot vengono disegnati nel colore assegnato a ciascun cristallo (anche con un solo cristallo).

---

## Etichette degli spot {#spot-labels}

Le etichette sovrapposte agli spot vengono selezionate dalla [barra degli strumenti](index.md#toolbar). Le unità di $d$, $1/d$ e dell'errore di eccitazione seguono l'unità di lunghezza della finestra principale (Å o nm).

| Etichetta | Contenuto |
|-------|---------|
| **Indici** | indici di Miller $(hkl)$; quattro indici $(hkil)$ quando nella finestra principale è attiva **Opzioni ▸ Usa indici di Miller-Bravais (hkil)** e il cristallo usa assi esagonali (le etichette delle linee di Kikuchi, degli anelli di Debye e della vista 3D seguono la stessa impostazione) |
| **d** | distanza interplanare $d$ |
| **1/d** | reciproco della distanza interplanare $1/d$ |
| **Distanza** | distanza sul rivelatore tra lo spot e lo spot trasmesso (diretto) (mm). Vale anche per un rivelatore inclinato e per la camera di precessione a raggi X. In Back Laue è misurata dal foro del fascio. Non viene mostrata quando il fascio trasmesso non cade sul rivelatore |
| **2θ** | angolo di diffusione $2\theta$ |
| **χ** | angolo azimutale $\chi$, misurato dalla direzione verso l'alto (ore 12), positivo in senso orario |
| **Err. eccit.** | errore di eccitazione $S_g$ in modalità dinamica o scostamento radiale con segno dalla sfera di Ewald nelle altre modalità |
| **Intensità** | intensità relativa (%) in modalità **Cinematica & err. ecc.**; in modalità **Teoria dinamica** l'intensità relativa (% del fascio diffratto più intenso, escluso 000) e l'ampiezza complessa sulla superficie di uscita. Con **Solo errore di ecc.** non viene mostrato nulla |

---

## Vedere anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Informazioni sui riflessi di diffrazione](index.md#diffraction-spot-information) — elenco dei valori per riflessione ottenuti dal calcolo dinamico
- [Calcolo SAED con fascio parallelo](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [Simulazione di diffrazione a raggi X](5-x-ray-neutron-diffraction.md)
- [Simulazione della diffrazione elettronica per precessione (PED)](2-ped-simulation.md)
- [Definizione del sistema di coordinate](../appendix/a1-coordinate-system/1-orientation.md)
