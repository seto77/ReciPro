# Simulazione CBED

La **simulazione CBED (Convergent-Beam Electron Diffraction)** calcola e visualizza i pattern di diffrazione a fascio convergente utilizzando il metodo delle onde di Bloch (Bethe). I pattern CBED mostrano dischi di diffrazione anziché spot e contengono informazioni ricche sulla simmetria del cristallo, sullo spessore e sulla struttura.

> Questa finestra delle impostazioni si apre quando si seleziona **Ottica** = **Convergenza (elettroni)** nel [Simulatore di diffrazione](index.md). Chiudendola con il pulsante × l'**Ottica** torna a **Fascio parallelo**. I dischi calcolati possono essere salvati o copiati con **File > Salva dischi CBED** / **Copia dischi CBED** della finestra principale.

Condizioni GUI: Sorgente d'onda = Elettroni · Ottica = Convergenza (elettroni) · Calcolo intensità = Teoria dinamica (automatico)

![Simulazione CBED](../../assets/cap-it-auto/FormDiffractionSimulatorCBED.png)

---

## Parametri di input

![Parametri di input](../../assets/cap-it-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Finché questa finestra è aperta, i pannelli **Impostazioni onde di Bloch** e **Aspetto** della finestra principale sono disabilitati; il numero di onde e gli spessori vengono presi da qui.

| Parametro | Descrizione | Predefinito / Tipico |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: pattern standard in cui ogni disco corrisponde a una riflessione, con il disco trasmesso (000) al centro. **LACBED** (Large-Angle CBED): LACBED in campo chiaro che mostra solo il disco trasmesso (000). I dischi vicini non vengono sommati, per cui si può usare un semiangolo maggiore degli angoli di Bragg (la modalità non cambia di per sé il semiangolo). Utile per osservare le linee HOLZ (higher-order Laue zone) e la simmetria | CBED |
| **Semiang. conv. α (mrad)** | Semiangolo del cono del fascio convergente (0–2000 mrad). Determina la dimensione di ciascun disco di diffrazione (il suo diametro angolare è $2\alpha$, quello nello spazio reciproco è $2\sin\alpha/\lambda$) | predefinito 6 mrad; tipicamente 5–30 mrad |
| **Risoluzione disco** (mrad/px) | Passo angolare all'interno di ciascun disco. Il disco è campionato su una griglia $N\times N$ con $N = \lceil 2\alpha / \text{resolution} \rceil$ ($N \ge 2$), e ogni punto interno al cerchio (direzione del fascio incidente) richiede un calcolo con le onde di Bloch. Il loro numero è mostrato come **Pixel totali:**. Dimezzando il passo il calcolo richiede circa quattro volte più tempo | predefinito 0.1 mrad/px |
| **Onde diffratte** | Numero richiesto di fasci da includere nel calcolo delle onde di Bloch per ciascuna direzione del fascio incidente (1–2048). Aumentare il numero di fasci può migliorare l'accuratezza, ma il costo del problema agli autovalori cresce come $O(N^3)$ | predefinito 64; tipicamente 100–500 |
| **Correzione dei fasci deboli** | Include l'effetto dei fasci diffratti deboli che il calcolo convenzionale trascura e delle riflessioni HOLZ fino a 60 nm⁻¹ (per la ricerca). **Onde diffratte** diventa allora il numero di fasci di base (predefinito 300). Per Si a 100 e 200 kV, l'errore massimo delle intensità dei dischi (intensità incidente = 1) è sceso da 0,05–0,15 con 64 fasci convenzionali a circa 0,0003, con un tempo da 4,5 a circa 40 volte maggiore. Con l'assorbimento non locale o se la memoria non basta, si usa il calcolo convenzionale e la barra di stato lo indica | disattivato |
| **Spessore da / a / con passo di** | Valori iniziale, finale e di passo dello spessore del campione (nm, ciascuno 1–1000). Più spessori vengono calcolati insieme | predefinito da 20 a 200 nm, passo 20 nm |
| **Risolutore** | Motore di calcolo: **Auto**, **Eigenproblem** (diagonalizzazione) o **Matrix exponential** (esponenziale di matrice). **Auto** usa il metodo dell'esponenziale di matrice quando la libreria nativa è disponibile, altrimenti il problema agli autovalori. Passa al problema agli autovalori anche quando gli spessori non sono equispaziati. **Eigenproblem** e **Matrix exponential** sono nascoste quando la libreria nativa non è disponibile | Auto |
| **Thread** | Numero di thread paralleli (1–128). Disabilitato con **Auto**; selezionando un risolutore viene impostato al numero di processori logici | — |
| **Disegna cerchi guida** | Quando selezionato, disegna sul pattern principale cerchi gialli che indicano il contorno di ciascun disco di diffrazione (in LACBED, un cerchio per 000 e croci per le altre riflessioni) | attivo |

---

## Simula / Arresta {#run-stop}

- **Simula** : avvia la simulazione CBED con i parametri di input correnti.
- **Arresta** : annulla il calcolo in corso. Il risultato dell'ultimo calcolo completato resta visualizzato (anche quando un calcolo non riesce).

---

## Parametri di output

![Parametri di output](../../assets/cap-it-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Una volta completato il calcolo, i parametri di output diventano disponibili. Tutti modificano solo la visualizzazione senza ricalcolare.

| Parametro | Descrizione |
|-----------|-------------|
| **Spessore** | Il cursore seleziona lo spessore da visualizzare fra quelli dell'ultimo calcolo completato. Le modifiche ai campi di input dello spessore non hanno effetto finché non si ripete il calcolo |
| **Regola luminosità** | **per tutti i dischi**: un'unica scala di luminosità, normalizzata al massimo su tutti i dischi. **per dischi singoli**: ogni disco è normalizzato al proprio massimo (γ viene azzerato a 0 e disabilitato) |
| **Luminosità (Max / Min)** | Limite superiore e inferiore dell'intensità visualizzata, come frazioni del massimo (alla posizione del cursore viene applicata la 4ª potenza). Da regolare quando si desidera enfatizzare caratteristiche deboli |
| **Gamma (Accentua dischi esterni)** | Moltiplica ogni pixel per $\exp(\gamma\,r)$, dove $r$ è la sua distanza dal centro del pattern, per rendere più visibili i dischi esterni scuri ad ampio angolo rispetto al disco trasmesso centrale. Attivo solo con **per tutti i dischi** |
| **Gradiente** | Seleziona la gradazione di intensità tra **Positive** / **Negative** (bianco-nero invertito) |
| **Colore** | Mappa di colori utilizzata per la visualizzazione: **Gray**, **Cold-warm**, **Spectrum** o **Fire** |

---

## Contesto fisico

Nel CBED il fascio convergente è trattato come un insieme di molte onde piane con direzioni diverse. Per ciascuna direzione le intensità di diffrazione sono calcolate con il metodo delle onde di Bloch e collocate nella posizione corrispondente dei dischi. Le linee HOLZ (higher-order Laue zone) appaiono come linee scure/chiare sottili all'interno dei dischi. Per incidenza lungo un asse di zona sono sensibili alla periodicità del cristallo lungo il fascio incidente e sono utili per l'analisi strutturale tridimensionale.

Dove i dischi si sovrappongono, le loro intensità vengono sommate in modo incoerente; l'interferenza tra di essi non viene calcolata.

Per i dettagli teorici, vedere [Calcolo CBED](../appendix/a3-bloch-wave/cbed.md).

---

## Vedere anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Simulazione SAED](1-saed-simulation.md)
- [Simulazione PED](2-ped-simulation.md)
- [Calcolo CBED](../appendix/a3-bloch-wave/cbed.md)
