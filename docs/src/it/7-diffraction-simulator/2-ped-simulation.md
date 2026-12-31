# Simulazione della diffrazione elettronica per precessione (PED)

La simulazione della **PED (Precession Electron Diffraction)** calcola i pattern di diffrazione elettronica ottenuti facendo precessare il fascio incidente lungo un cono attorno all'asse ottico.

> Per le operazioni comuni a tutte le modalità, come il disegno e il salvataggio, vedere la [pagina panoramica](index.md).

Condizioni GUI: **Sorgente d'onda = Elettroni, Ottica = Precessione (elettroni), Calcolo intensità = Teoria dinamica (automatico)**

![Simulatore di diffrazione in modalità PED](../../assets/cap-it-auto/FormDiffractionSimulator-ped.png)

---

## Panoramica

Nella PED il fascio elettronico descrive un cono di precessione intorno all'asse ottico, e per ogni riflessione si calcola la media delle intensità diffratte sulle direzioni del fascio lungo il cono. La media può ridurre gli effetti dinamici ma non li elimina: le intensità dipendono ancora dallo spessore e non sono intensità cinematiche.

---

## Sorgente d'onda {#wavelength-setup}

![Sorgente d'onda](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Selezionare **Elettroni** come **Sorgente d'onda** e inserire l'energia o la lunghezza d'onda (come in [SAED](1-saed-simulation.md#wave-length)).

---

## Ottica {#incident-beam}

![Ottica](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

In **Ottica** (la geometria del fascio incidente), selezionare **Precessione (elettroni)**. Il **Calcolo intensità** viene allora fissato su **Teoria dinamica**, e compaiono il pannello delle impostazioni del metodo delle onde di Bloch e il pannello delle impostazioni della precessione.

---

## Impostazioni della precessione

![Parametri di precessione](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Parametro | Descrizione | Consigliato |
|-----------|-------------|-------------|
| **Ang. prec.** | Semiapertura del cono di precessione (mrad; 0.1–500, predefinito 50). Il valore predefinito di 50 mrad è superiore all'intervallo consigliato; inserire l'angolo del proprio esperimento | 10–40 mrad |
| **Passo** | Numero di direzioni di fascio parallelo calcolate a intervalli uguali lungo il cono di precessione (2–1080). Il tempo di calcolo è proporzionale a esso | **Auto** |
| **Auto** | Imposta **Passo** in base all'angolo di precessione e allo spessore (attivo per impostazione predefinita). Disattivarlo per immettere un numero | Attivo |
| **Confronta passi** | Apre una finestra che confronta le intensità calcolate con numeri di passi diversi ([vedi sotto](#compare-steps)) | — |

### Numero di passi {#precession-steps}

Quanto più grande è l'angolo di precessione e più spesso il campione, tanto più l'intensità varia lungo il cono e tante più direzioni servono. **Auto** usa 0.16 × angolo di precessione (mrad) × spessore (nm), arrotondato al multiplo di 36 superiore, con un minimo di 36 e un massimo di 1080. Mentre il cristallo viene ruotato (con il mouse o con la rotazione automatica della finestra principale), il pattern è disegnato con 36 passi; quando la rotazione si ferma, viene ridisegnato con il numero automatico.

La tabella mostra di quanto le intensità differiscono da un calcolo con almeno quattro volte i passi di **Auto**: la somma delle differenze assolute su tutte le riflessioni tranne 000, divisa per l'intensità totale (Si e GaAs, 200 kV, 240 onde diffratte, a 0.5° da [001]).

| Angolo di precessione | Spessore | 36 passi | 72 passi | Auto |
|---|---|---:|---:|---:|
| 17.5 mrad | 20 nm | 0.05–0.13 % | 0.01–0.04 % | 0.01–0.04 % (72) |
| 17.5 mrad | 50 nm | 6.9–11.0 % | 0.30–0.68 % | 0.02–0.05 % (144) |
| 17.5 mrad | 100 nm | 20–26 % | 8.4–11.5 % | 0.04–0.08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2.6–5.7 % | 0.03–0.05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0.04–0.09 % (432) |

Questa differenza dipende solo dal numero di passi. Le riflessioni deboli e quelle delle zone di Laue di ordine superiore possono differire di più; verificare con **Confronta passi** le riflessioni che si usano.

### Confronto dei passi di precessione {#compare-steps}

La finestra calcola una sola volta con il numero in **N. max. di passi** ed elenca, per ciascuna riflessione, l'intensità ottenuta con 1/4, 1/2 e tutti i passi, insieme alle differenze rispetto al massimo (ΔI, %). **Differenza totale** è la grandezza definita sopra. Anche se la differenza con 1/2 è piccola, aumentare ancora una volta **N. max. di passi** e verificare che le riflessioni utilizzate non cambino. Cristallo, orientazione, angolo di precessione, spessore e numero di onde diffratte sono quelli del simulatore di diffrazione, il cui pattern non cambia. La tabella può essere salvata in CSV o copiata negli appunti.

---

## Calcolo dell'intensità e impostazioni del metodo delle onde di Bloch

Le intensità di diffrazione per ciascuna direzione del fascio sono calcolate con il metodo delle onde di Bloch. Il pattern PED si ottiene mediando, per ciascuna riflessione, le intensità su tutte le direzioni.

![Parametri delle onde di Bloch](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parametro | Descrizione | Consigliato |
|-----------|-------------|-------------|
| **Onde diffratte** | Numero richiesto di fasci diffratti per ciascuna direzione di incidenza (8–1000, valore predefinito 240). In caso di parità alla soglia di selezione, il numero effettivo può essere maggiore. Il costo del calcolo degli autovalori cresce come $O(N^3)$ | Partire dal valore predefinito e verificare la convergenza aumentandolo |
| **Spessore** | Spessore del campione usato nel calcolo dinamico (nm; 0.01–10000, predefinito 50) | — |

Per i dettagli del calcolo dinamico, vedere [Calcolo dinamico (metodo delle onde di Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aspetto degli spot

![Aspetto](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Le voci sono le stesse di [Aspetto degli spot della SAED](1-saed-simulation.md#spot-appearance) per **Teoria dinamica**, con le intensità mediate su tutte le direzioni del fascio.

---

## Confronto con la SAED

| Caratteristica | SAED | PED |
|---------|------|-----|
| Fascio | Parallelo, fisso | In precessione (scansione conica) |
| Effetti dinamici | Possono essere rilevanti | La media sulle orientazioni può ridurli |
| Riflessioni HOLZ | Possono essere difficili da osservare | Possono risultare più visibili |
| Affidabilità dell'intensità | Può essere insufficiente per l'analisi strutturale | Spesso più adatta all'analisi strutturale di quella SAED |
| Tempo di calcolo | Breve | Lungo |

---

## Vedi anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Simulazione della diffrazione dei raggi X](5-x-ray-neutron-diffraction.md)
- [Simulazione SAED](1-saed-simulation.md)
- [Calcolo dinamico (metodo delle onde di Bloch)](../appendix/a3-bloch-wave/calculation.md)
