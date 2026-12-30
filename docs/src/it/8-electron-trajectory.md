# Traiettorie elettroniche

Il **Simulatore di traiettorie (metodo Monte Carlo)** calcola con il **metodo Monte-Carlo** le traiettorie degli elettroni che subiscono diffusione elastica e anelastica all'interno di un campione. Per gli elettroni retrodiffusi (BSE) fornisce le distribuzioni di direzione, energia all'uscita, profondità di penetrazione ed estensione laterale.

La [12. Simulazione EBSD](12-ebsd-simulation.md) utilizza lo stesso motore Monte-Carlo ma lo esegue con impostazioni proprie; i risultati di questa finestra non le vengono trasmessi.

![Electron Trajectory](../assets/cap-it-auto/FormTrajectory.png)

La finestra è divisa in tre colonne: la **vista 3-D delle traiettorie** a sinistra, le **Statistiche** e lo stereogramma della **Distribuzione direzionale BSE** al centro, e tre **istogrammi** a destra. La composizione e la densità del campione sono quelle del cristallo selezionato nella finestra principale.

---

## Scorciatoie da tastiera e mouse

La vista 3-D utilizza la [navigazione della vista](21-shortcuts.md) standard di ReciPro, ma **lo spostamento è disattivato**.

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| Trascinamento sinistro | Ruota il modello |
| Trascinamento destro su/giù, o rotellina del mouse | Zoom |
| <kbd>CTRL</kbd> + doppio clic destro | Commuta tra proiezione ortografica / prospettica |

→ Vedere **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di tutte le finestre.

---

## Condizioni di calcolo

- **Simula traiettorie** : avvia la simulazione Monte-Carlo. La barra di stato riporta i tempi trascorsi per il calcolo delle traiettorie, per il disegno dei grafici e per il rendering 3-D.
- **Number of trajectories** (100–1.000.000, predefinito 100.000) : quanti elettroni incidenti seguire. Un numero maggiore di elettroni riduce il rumore statistico delle distribuzioni, con un tempo di esecuzione che cresce linearmente.
- **Inclinazione campione** (°, da −90 a 0, predefinito 0) : inclinazione della superficie del campione attorno all'asse *X*. Lasciarla a 0 per l'incidenza normale; usare **−70°** per riprodurre la geometria del [simulatore EBSD](12-ebsd-simulation.md), dove la forte inclinazione aumenta la resa di retrodiffusione.
- **Energia** (keV) / **Lungh. d'onda** / **Unit** : l'energia cinetica degli elettroni incidenti e la corrispondente lunghezza d'onda relativistica; modificando l'una si aggiorna l'altra. Durante il tracciamento, i parametri della diffusione elastica e anelastica sono valutati all'energia che l'elettrone ha in quel momento.

Modificare **Inclinazione campione** o **Energia** dopo un'esecuzione non cambia il risultato mostrato finché non si preme di nuovo **Simula traiettorie**.

Un elettrone viene seguito finché non lascia il campione o finché la sua energia non scende a **2 keV** (soglia fissa). Gli elettroni che escono con più di 2 keV sono contati come elettroni retrodiffusi; l'energia media BSE, lo stereogramma e gli istogrammi sono calcolati solo da questi elettroni.

I modelli di diffusione non sono selezionabili dall'utente: le sezioni d'urto elastiche provengono dalla tabella NIST Mott (Rutherford schermato al di fuori del suo intervallo), e il potere frenante dalla formula relativistica di Bethe con la correzione di Joy–Luo. Vedere [Attenuazione e trasporto](appendix/a2-beam-interaction/attenuation-transport.md) per le formule e i loro intervalli di validità.

### Vista 3-D delle traiettorie

Le traiettorie degli elettroni retrodiffusi sono disegnate in **rosso**, quelle degli elettroni il cui tracciamento termina all'interno del campione in **blu**; il colore sfuma verso il bianco/trasparente in 16 passi man mano che l'elettrone perde energia. Il percorso dopo l'uscita è un breve segmento **arancione** di lunghezza proporzionale all'energia di uscita. I cerchi guida concentrici sono etichettati in nm (o µm), e **+X**, **+Y**, **+Z (=beam)** indicano gli assi.

- **Dall'asse Z (=direzione del fascio)** / **Dall'asse X (asse di rotazione)** / **Normale alla superficie** : allineano la vista alle direzioni standard.
- **Numero di traiettorie da disegnare** (1–100.000, predefinito 500) : il numero massimo di traiettorie mostrate. Numeri grandi rendono il disegno lento e poco leggibile. Vengono prese le prime in ordine di calcolo, contando solo gli elettroni retrodiffusi quando le traiettorie che terminano nel campione sono nascoste.
- **Disegna assi** / **Disegna cerchi guida** : le frecce degli assi e la scala delle distanze.
- **Disegna le traiettorie che terminano nel campione** : disegna anche gli elettroni la cui energia scende a 2 keV o meno all'interno del campione.
- **Disegna il percorso dopo l'uscita** : continua a disegnare il percorso di un elettrone retrodiffuso dopo che ha lasciato la superficie.

---

## Statistiche

![Statistiche](../assets/cap-it-auto/FormTrajectory.panel2.groupBoxStatistics.png)

La sezione d'urto, il libero cammino medio elastico e il potere frenante sono valori del modello all'energia incidente dell'ultimo calcolo. La sezione d'urto e il potere frenante riportano tra parentesi il nome del modello usato.

- **Sezione d'urto elastica (σ_E)** (nm²) : sezione d'urto elastica totale per atomo.
- **Libero cammino medio elastico (λ)** (nm) : distanza media tra eventi di diffusione elastica.
- **Potere frenante (dE/ds)** (eV/nm, negativo) : variazione dell'energia dell'elettrone per unità di cammino.
- **Coefficiente di elettroni retrodiffusi, η** (%) : la frazione di elettroni incidenti che escono dalla superficie di ingresso con energia superiore a 2 keV. Su questa grandezza si basa il contrasto delle immagini BSE.
- **Energia media BSE** (keV) : energia media degli elettroni retrodiffusi nel momento in cui escono. Viene mostrato «-» quando nessun elettrone è retrodiffuso.

---

## Distribuzione direzionale BSE

![Distribuzione direzionale BSE](../assets/cap-it-auto/FormTrajectory.panel2.groupBoxDirectionDistribution.png)

Distribuzione angolare degli elettroni retrodiffusi, tracciata su uno stereogramma il cui centro corrisponde alla direzione della normale alla superficie.

- **Frequenza** / **Energia media** / **Deviazione standard dell'energia** : la grandezza rappresentata dal colore — il numero di elettroni in ciascuna classe di direzioni diviso per l'area proiettata della classe, la loro energia media o la dispersione di tale energia.
- **Disegna assi** : sovrappone le direzioni +X / ±Y / ±Z.
- **Min** / **Max**, **Risoluz.** e **Colore** regolano rispettivamente i limiti della scala dei colori, la risoluzione angolare della proiezione (in gradi) e la mappa dei colori.

---

## Istogrammi

![Istogrammi](../assets/cap-it-auto/FormTrajectory.flowLayoutPanelProfiles.png)

Tre distribuzioni degli elettroni retrodiffusi. Ogni classe contiene la frazione di tutti gli elettroni retrodiffusi che vi ricade (la somma dei valori è 1; non sono divisi per l'ampiezza della classe).

### Distribuzione energetica BSE all'uscita

Istogramma dell'**energia che gli elettroni retrodiffusi possiedono ancora quando lasciano il campione** (keV) — non della loro perdita di energia.

### Massima distanza BSE parallela alla superficie

Istogramma della massima distanza **laterale** (nm) raggiunta da ciascun elettrone retrodiffuso rispetto al punto di ingresso, misurata lungo la superficie del campione. Mostra la dispersione laterale degli elettroni, che influisce sulla risoluzione spaziale delle immagini BSE e dell'EBSD.

### Massima profondità di penetrazione BSE

Istogramma della massima profondità **perpendicolare alla superficie** (nm) raggiunta da ciascun elettrone retrodiffuso prima di uscire.

---

## Vedere anche

- [Simulazione EBSD](12-ebsd-simulation.md)
- [Calcolo EBSD](appendix/a3-bloch-wave/ebsd.md)
- [Attenuazione e trasporto](appendix/a2-beam-interaction/attenuation-transport.md)
- [Diffrazione dinamica (onda di Bloch)](appendix/a3-bloch-wave/index.md)
- [Simulatore HRTEM/STEM](9-hrtem-stem-simulator/index.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
