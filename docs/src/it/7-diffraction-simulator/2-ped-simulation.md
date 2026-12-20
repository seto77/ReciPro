# Simulazione della diffrazione elettronica per precessione (PED)

La simulazione della **PED (Precession Electron Diffraction)** calcola i pattern di diffrazione elettronica ottenuti facendo precessare il fascio incidente lungo un cono attorno all'asse ottico.

> Questa pagina elenca tutte le impostazioni che compaiono sul lato destro quando si seleziona **Sorgente d'onda = Elettroni, Ottica = Precessione (elettroni), Calcolo intensità = Teoria dinamica (automatico)**. Si noti che **la selezione di Precessione (elettroni) in Ottica commuta automaticamente il calcolo dell'intensità su Teoria dinamica**. Per le operazioni a livello dell'intera finestra, come il disegno e il salvataggio, vedere la [pagina panoramica](index.md).

Condizioni GUI: **Sorgente d'onda = Elettroni, Ottica = Precessione (elettroni), Calcolo intensità = Teoria dinamica (automatico)**

![Simulatore di diffrazione in modalità PED](../../assets/cap-it-auto/FormDiffractionSimulator-ped.png)

---

## Panoramica

Nella PED il fascio elettronico descrive un cono di precessione intorno all'asse ottico. Per ogni riflessione si calcola la media delle intensità diffratte sulle direzioni del fascio lungo il cono. Rispetto alla SAED convenzionale si possono ottenere i seguenti vantaggi.

- Gli effetti dinamici possono essere ridotti dalla media sulle direzioni del fascio, ma non eliminati. Le intensità dipendono ancora dallo spessore e non sono intensità cinematiche
- Le riflessioni delle zone di Laue di ordine superiore (HOLZ) possono risultare più visibili
- Le intensità sono spesso più adatte all'analisi strutturale di quelle SAED

---

## Sorgente d'onda {#wavelength-setup}

![Sorgente d'onda](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Poiché la PED è una diffrazione elettronica, selezionare **Elettroni** come **Sorgente d'onda**. Inserendo l'energia degli elettroni (keV) o la lunghezza d'onda (Å o nm, commutabile; predefinito Å) si ricava l'altra grandezza con la relazione relativistica fra energia e lunghezza d'onda.

---

## Ottica {#incident-beam}

![Ottica](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

In **Ottica** (la geometria del fascio incidente), selezionare **Precessione (elettroni)** (disponibile solo quando è selezionato **Elettroni**).

> **Nota** : la selezione di **Precessione (elettroni)** **commuta automaticamente il calcolo dell'intensità su Teoria dinamica**, e compaiono il pannello delle impostazioni del metodo delle onde di Bloch e il pannello delle impostazioni della precessione. **Solo errore di ecc.** / **Cinematica & err. ecc.** non possono più essere selezionati.

---

## Impostazioni della precessione

![Parametri di precessione](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Impostare la forma e il campionamento del cono di precessione (gruppo **Proprietà di precessione**).

| Parametro | Descrizione | Consigliato |
|-----------|-------------|-------------|
| **Ang. prec.** | Angolo di precessione = semiapertura del cono di precessione (mrad; 0.1–500, predefinito 50) <!-- 261106Cl 作者の決定 D1 -->. Il valore predefinito di 50 mrad è superiore all'intervallo consigliato; inserire l'angolo del proprio esperimento | 10–40 mrad |
| **Passo** | Numero di direzioni di fascio parallelo campionate sul cono di precessione (2–1080, predefinito 36). Valori maggiori danno un'integrazione più regolare ma aumentano linearmente il tempo di calcolo. I campioni spessi richiedono più direzioni: in prove su Si e GaAs a 200 kV e 17,5 mrad con 64 e 128 onde, passare da 32 a 64 direzioni ha cambiato l'insieme delle intensità di meno dello 0,05 % a 20 nm, ma del 7–8 % a 100 nm (differenza L2 relativa, fascio diretto incluso) | 36–72 |

---

## Calcolo dell'intensità e impostazioni del metodo delle onde di Bloch

Nel momento in cui si seleziona **Precessione (elettroni)**, **Calcolo intensità** viene fissato su **Teoria dinamica** (automatico). Per il fascio parallelo in ciascuna direzione di precessione, l'intensità di diffrazione viene calcolata con il metodo delle onde di Bloch (calcolo dinamico). Il pattern PED si ottiene mediando, per ciascuna riflessione, le intensità calcolate a tutti i passi di precessione.

![Parametri delle onde di Bloch](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parametro | Descrizione | Consigliato |
|-----------|-------------|-------------|
| **Onde diffratte** | Numero richiesto di fasci diffratti per ciascuna direzione di incidenza (8–1000, valore predefinito 240). In caso di parità alla soglia di selezione, il numero effettivo può essere maggiore. Il costo del calcolo degli autovalori cresce come $O(N^3)$ | Partire dal valore predefinito e verificare la convergenza aumentandolo |
| **Spessore** | Spessore del campione usato nel calcolo dinamico (nm; 0.01–10000, predefinito 50) | — |

Il costo computazionale è all'incirca "numero di passi × calcolo delle onde di Bloch per direzione". Per i dettagli del calcolo dinamico, vedere [Calcolo dinamico (metodo delle onde di Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aspetto degli spot

![Aspetto](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controlla il modo in cui viene disegnato ciascuno spot di diffrazione (gruppo **Aspetto**).

- **Sfera piena / Gaussiana**. In PED **Sfera piena** disegna un disco di area proporzionale all'intensità di diffrazione mediata sulle orientazioni. **Gaussiana** disegna una gaussiana bidimensionale con $\sigma = R$.
- **Opacità** regola l'opacità degli spot da 0 a 100 %. Con **Sfera piena**, 0 % indica uno spot trasparente e 100 % uno opaco. Con **Gaussiana**, il cursore modifica l'opacità, che dipende dall'intensità, solo se la scala dei colori è **Gray**.
- **Raggio riflesso (R)** : raggio dei punti del reticolo reciproco. Su una scala lineare delle intensità, l'integrale della gaussiana $=$ Luminosità $\times I_\text{dyn}$, e Sfera piena usa il raggio $R \times I_\text{dyn}^{1/2}$ (in modo che l'area sia proporzionale all'intensità dinamica).
- **Luminosità**, **Scala colori**, **Scala log** : mostrati solo nella modalità **Gaussiana**. **Luminosità** scala l'intensità integrata della gaussiana disegnata; **Scala colori** è **Gray** (spot nei colori degli spot indicati sotto), **Cold-warm**, **Spectrum** o **Fire**; **Scala log** visualizza l'intensità in scala logaritmica.
- **Colore riflesso** : mostrato finché la **Scala colori** è **Gray** (impostazione iniziale): **Spot generali** / **Spot estinti (vite/slitt.)** / **Spot estinti (centratura)**.
- **Colore per cristallo** : disegna gli spot nel colore assegnato a ciascun cristallo.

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
