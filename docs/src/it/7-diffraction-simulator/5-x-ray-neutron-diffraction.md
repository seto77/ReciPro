# Simulazione della diffrazione di raggi X / neutroni

La **simulazione della diffrazione di raggi X / neutroni** calcola i pattern di diffrazione di raggi X e neutroni da monocristallo. È una delle modalità principali del [simulatore di diffrazione](index.md).

> Per le operazioni comuni a tutte le modalità, come il disegno e il salvataggio, consultare la [pagina panoramica](index.md).

Condizioni della GUI: Sorgente d'onda = Raggi X / Neutroni · Ottica = Fascio parallelo / Precessione (raggi X, ZOLZ) / Back Laue (raggi X) · Calcolo intensità = Solo errore di ecc. / Cinematica & err. ecc.

![Simulatore di diffrazione in modalità raggi X / neutroni](../../assets/cap-it-auto/FormDiffractionSimulator-xray.png)

---

## Panoramica

I raggi X comunemente usati in diffrattometria hanno lunghezze d'onda maggiori di quelle degli elettroni in un tipico microscopio elettronico in trasmissione. La sfera di Ewald ha quindi una curvatura maggiore e, in genere, meno punti del reticolo reciproco soddisfano simultaneamente la condizione di diffrazione. Se la diffusione multipla è debole, la teoria cinematica può fornire una stima delle intensità. ReciPro supporta il calcolo dinamico solo per gli elettroni.

---

## Sorgente d'onda {#wave-length}

![Sorgente d'onda](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Selezionare **Raggi X** come **Sorgente d'onda**. I raggi X possono essere specificati in due modi: raggi X caratteristici e radiazione di sincrotrone.

### Raggi X caratteristici

La scelta di un **elemento** e di una **transizione** fissa la lunghezza d'onda dei raggi X caratteristici. La transizione è specificata nella notazione di Siegbahn (Kα₁ / Kα₂ / Kβ, ecc.). Lunghezze d'onda Kα₁ di elementi rappresentativi:

| Elemento | Linea | Lunghezza d'onda (Å) | Energia (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Radiazione di sincrotrone

Impostare **Elemento** su **0: Custom** e inserire direttamente l'energia (keV) o la lunghezza d'onda (Å). È possibile utilizzare qualsiasi lunghezza d'onda.

---

## Ottica {#incident-beam-mode}

![Ottica](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Per i raggi X sono disponibili tre modalità.

### Fascio parallelo {#parallel}

Sul cristallo incide un'onda piana.

### Precessione (raggi X, ZOLZ) — camera di precessione {#precession-x-ray--precession-camera}

Simula una fotografia di precessione a raggi X, che registra solo lo strato della zona di Laue di ordine zero (ZOLZ) del reticolo reciproco. Gli anelli di Debye sono disegnati come cerchi di raggio $2L_2\sin\theta$ ($L_2$ = lunghezza di camera 2), come i cerchi della scala 2θ.

### Back Laue (raggi X) — Laue in retroriflessione {#back-laue-back-reflection-laue}

Simula un pattern di Laue in retroriflessione con raggi X bianchi (policromatici). Le caselle di energia / lunghezza d'onda e il selettore dell'elemento del controllo **Sorgente d'onda** vengono nascosti e al loro posto compare **Flat white**. Gli spot sono proiettati su un rivelatore piano **perpendicolare al fascio**, posto alla lunghezza di camera sul lato della sorgente. L'inclinazione del rivelatore **Tau / Phi** della [geometria del rivelatore](index.md#detector-geometry) non viene usata.

- Lo spettro bianco è troncato a **50 keV**: le riflessioni vengono raccolte fino a $d = \lambda(50\ \text{keV})/2$ e non si applica alcuna pesatura spettrale.
- Le armoniche $n\mathbf{g}$ che giacciono sulla stessa retta passante per l'origine cadono sullo stesso spot; i loro $\lvert F\rvert^2$ vengono sommati e normalizzati allo spot più intenso.
- **Dispersione anomala (f', f'')** è disabilitata (l'energia non ha un valore unico) e **Raggio riflesso** non ha unità in questa modalità.
- 2θ (posizione del mouse, etichette degli spot e scala 2θ) è l'angolo di diffusione: 180° in corrispondenza del foro del fascio al centro, decrescente verso l'esterno.
- Con più di un cristallo (o con **Colore per cristallo** attivo) gli spot di ciascun cristallo assumono il colore di quel cristallo.

---

## Calcolo dell'intensità

![Intensity](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Le descrizioni seguenti valgono per la diffrazione di raggi X a fascio parallelo e in precessione. In modalità Back Laue entrambe le opzioni usano il quadrato del modulo del fattore di struttura e sommano le intensità delle armoniche sovrapposte.

### Solo errore di ecc.

Le dimensioni o la luminosità dello spot dipendono dalla distanza radiale dalla sfera di Ewald per il fascio parallelo e dalla distanza dal piano della zona di Laue di ordine zero per la precessione. La soglia di esclusione e le opzioni che compaiono solo in questa modalità (riflessioni proibite e così via) sono le stesse della [SAED](1-saed-simulation.md#solo-errore-di-eccitazione).

### Cinematica & err. ecc.

Oltre all'errore di eccitazione, il quadrato del modulo del fattore di struttura $\lvert F_{hkl} \rvert^2$ viene incorporato nell'intensità. I fattori di Lorentz e di polarizzazione non sono inclusi.

- **Dispersione anomala (f', f'')** (solo raggi X, attiva per impostazione predefinita) aggiunge le correzioni f′ e f″ all'energia corrente dei raggi X ai fattori di diffusione atomici, compresi quelli usati per gli anelli di Debye. In un cristallo non centrosimmetrico ciò può violare la legge di Friedel e dare intensità diverse per $hkl$ e $\bar h\bar k\bar l$ (coppia di Bijvoet). Vedere [Fattore di struttura](../appendix/a2-beam-interaction/structure-factor.md).

---

## Aspetto degli spot

![Appearance](../../assets/cap-it-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Le voci sono le stesse di [Aspetto degli spot della SAED](1-saed-simulation.md#spot-appearance).

---

## Anelli di Debye (policristallino)

Abilitare **Anelli di Debye** sulla barra degli strumenti per visualizzare gli anelli di Debye di un campione policristallino. Le impostazioni si trovano nella scheda Anelli di Debye delle [schede di overlay del disegno](index.md#drawing-overlay-tabs).

---

## Diffrazione di neutroni

La selezione di **Neutroni** in **Sorgente d'onda** calcola un pattern di diffrazione di neutroni.
Inserire l'energia (meV) o la lunghezza d'onda (Å o nm, commutabile; predefinito Å). L'**Ottica** può essere solo **Fascio parallelo** e il calcolo dell'intensità è **Solo errore di ecc.** o **Cinematica & err. ecc.**. L'intensità cinematica utilizza la lunghezza di diffusione del neutrone al posto del fattore di diffusione atomico.

---

## Differenze tra diffrazione di raggi X ed elettronica

| Caratteristica | Diffrazione di raggi X | Diffrazione elettronica |
|---------|-------------------|----------------------|
| Lunghezza d'onda | Lunga (0.5–2.5 Å) | Corta (0.02–0.04 Å) |
| Curvatura della sfera di Ewald | Grande | Piccola (quasi piatta) |
| Riflessioni simultanee | Poche | Molte |
| Fattore di diffusione | Fattore di diffusione atomico $f(s)$ | Fattore di diffusione elettronico $f_e(s)$ |
| Effetti dinamici | Solitamente piccoli | Grandi |
| Regole di estinzione | Rispettate nei calcoli cinematici. Negli esperimenti la diffrazione multipla può produrre riflessioni proibite | Possono essere violate dalla diffusione multipla |

---

## Operazioni comuni

La geometria del rivelatore si imposta nella finestra seguente (vedere [Geometria del rivelatore](index.md#detector-geometry)).

![Impostazioni della geometria del rivelatore](../../assets/cap-it-auto/FormDiffractionSimulatorGeometry.png)

---

## Vedere anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Simulazione SAED](1-saed-simulation.md)
- [Simulazione di diffrazione elettronica in precessione (PED)](2-ped-simulation.md)
- [Simulazione di diffrazione elettronica a fascio convergente (CBED)](3-cbed-simulation.md)
- [Sistema di coordinate — orientazione del cristallo](../appendix/a1-coordinate-system/1-orientation.md)
