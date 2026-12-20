# Simulazione del potenziale

La **simulazione del potenziale** calcola e visualizza la distribuzione 2D del potenziale del cristallo. Non viene applicato alcun effetto di trasferimento dell'immagine (aberrazioni delle lenti, rivelatore): visualizza il potenziale proiettato del cristallo stesso.

![Potential mode of the simulator](../../assets/cap-it-auto/FormImageSimulator-potential.png)

> Questa pagina copre tutte le impostazioni che compaiono sul lato destro quando **Modalità immagine = Potential**. Per la visualizzazione del risultato, la regolazione della luminosità e gli altri controlli sul lato sinistro, vedere la [pagina panoramica](index.md#display-settings).

---

## Panoramica

Gli elettroni all'interno di un cristallo vengono diffusi dal potenziale del cristallo. La sua distribuzione è alla base di tutti i fenomeni di diffrazione e di formazione dell'immagine ed è un'informazione chiave per comprendere la struttura del cristallo. Poiché questa modalità non include né aberrazioni delle lenti né effetti dinamici dipendenti dallo spessore, è particolarmente adatta all'esame della struttura stessa.

> **In modalità potenziale i pannelli per lo spessore del campione, la normalizzazione dell'intensità e la modalità singola/seriale non vengono visualizzati.** Tra le condizioni TEM è attiva solo la tensione di accelerazione.

---

## Condizioni TEM

![Condizioni TEM](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **Tensione di accel.** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> — tensione di accelerazione (kV). Determina la lunghezza d'onda dell'elettrone ed è usata per calcolare i coefficienti di Fourier $U_g$ del potenziale.

> **Defocus, Cs, Cc, β, ΔV e la PCTF sono inattivi in modalità potenziale** (non viene applicata alcuna ottica di formazione dell'immagine) e appaiono in grigio.

---

## Opzioni del potenziale

![Opzioni del potenziale](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

Seleziona quale potenziale visualizzare e come visualizzarlo.

### Potenziale target

| Tipo | Descrizione |
|------|-------------|
| **$U_g$: potenziale cristallino per la diffusione elastica** | Il potenziale (elettrostatico) del cristallo responsabile della diffusione elastica. Rappresenta l'intensità di diffusione |
| **$U'_g$: potenziale immaginario (di assorbimento) per TDS** | Il potenziale immaginario (di assorbimento) che deriva dalla diffusione termica diffusa (TDS). Rappresenta la perdita dal canale elastico |

$U_g$ e $U'_g$ possono essere mostrati contemporaneamente (per ciascuno selezionato viene aggiunto un riquadro).

### Metodo di visualizzazione

| Modalità | Opzioni |
|------|---------|
| **Modulo e fase** | **Entrambi** / **Solo modulo** / **Solo fase** (la fase è rappresentata con una ruota di colori e una scala di fase è mostrata sotto) |
| **Parte reale e immaginaria** | **Entrambe** / **Solo parte reale** / **Solo parte immaginaria** |

---

## Proprietà dell'immagine

![Proprietà dell'immagine](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Dimensione (L×A)** — dimensioni in pixel dell'immagine generata (predefinito 512×512).
- **Risoluzione** — risoluzione di campionamento (pm/px).

---

## Onde

![Onde](../../assets/cap-it-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Numero richiesto di fasci diffratti i cui coefficienti di Fourier del potenziale entrano nella sintesi di Fourier (predefinito 80). Valori più grandi includono frequenze spaziali più elevate e riproducono dettagli più fini del potenziale.

---

## Regolazione dell'immagine (lato sinistro)

La luminosità (Min / Max), la scala dei colori e la sovrapposizione del reticolo della cella elementare si impostano sul lato sinistro in **Regolazione** e **Visualizzazione** (vedere la [pagina panoramica](index.md#display-settings)).

---

## Vedere anche

- [Simulatore HRTEM/STEM (panoramica)](index.md)
- [Simulazione HRTEM](1-hrtem-simulation.md)
- [Simulazione STEM](2-stem-simulation.md)
