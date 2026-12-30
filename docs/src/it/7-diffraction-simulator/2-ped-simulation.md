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
| **Passo** | Numero di direzioni di fascio parallelo campionate sul cono di precessione (2–1080, predefinito 36). Il tempo di calcolo cresce linearmente con esso. I campioni spessi richiedono più direzioni: in prove su Si e GaAs (200 kV, angolo di precessione 17.5 mrad), passare da 32 a 64 direzioni ha cambiato le intensità di meno dello 0.05 % a 20 nm, ma del 7–8 % a 100 nm (differenza L2 relativa) | 36–72 |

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
