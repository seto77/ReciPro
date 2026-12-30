# Informazioni di simmetria

**Informazioni di simmetria** visualizza i dettagli del gruppo spaziale del cristallo selezionato, con diagrammi degli elementi di simmetria e delle posizioni generali nello stile delle *International Tables for Crystallography* Vol. A.

![Informazioni di simmetria](../assets/cap-it-auto/FormSymmetryInformation.png)

La finestra è suddivisa in un'area di identità del gruppo spaziale (in alto a sinistra), un'area di calcolo/tabella con schede (in alto a destra) e due diagrammi schematici (in basso).

!!! tip "Teoria della simmetria (Appendice A4)"
    Come leggere i simboli dei gruppi spaziali e i diagrammi, i termini della scheda **Proprietà** e le relazioni gruppo–sottogruppo mostrate da **Relazioni di gruppo…** sono spiegati nell'**[Appendice A4. Simmetria e gruppi spaziali](appendix/a4-symmetry-space-groups/index.md)**.

---

## Scorciatoie da tastiera e mouse

Questa finestra non ha combinazioni speciali di tasti o di mouse. <kbd>F1</kbd> apre questa pagina del manuale.

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per tutte le finestre a colpo d'occhio.

---

## Identità del gruppo spaziale

Il pannello in alto a sinistra elenca, per il gruppo spaziale corrente:

- **Numero** (1–230) e l'indice del setting
- **Sistema cristallino**
- **Gruppo puntuale** : simboli di Hermann–Mauguin (HM) e di Schoenflies (SF)
- **Gruppo spaziale** : simbolo HM corto, simbolo HM completo, simbolo SF e **simbolo Hall**

---

## Calcoli geometrici

![Calcoli geometrici](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageGeometrics.png)

Inserisci due piani cristallini \((h_1, k_1, l_1)\), \((h_2, k_2, l_2)\) oppure due indici di direzione \([u_1, v_1, w_1]\), \([u_2, v_2, w_2]\) per ottenere (lunghezze in Å, angoli in gradi):

- la distanza interplanare di ciascun piano / la lunghezza del vettore reticolare di ciascuna direzione,
- l'angolo tra i due piani (o i due assi),
- l'angolo tra la normale del piano 1 e l'asse 1, e tra la normale del piano 2 e l'asse 2 (90° quando l'asse giace nel piano),
- **L'asse parallelo a entrambi i piani** (l'asse di zona [*uvw*] dei due piani) e **Il piano contenente entrambi gli assi** (il piano (*hkl*) che contiene i due assi). I segni seguono [*uvw*] = (*h*₁*k*₁*l*₁) × (*h*₂*k*₂*l*₂) e (*hkl*) = [*u*₁*v*₁*w*₁] × [*u*₂*v*₂*w*₂].

---

## Posizioni di Wyckoff

![Posizioni di Wyckoff](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageWyckoff.png)

Elenca ogni posizione di Wyckoff con la sua molteplicità (**Mult.**), la lettera di Wyckoff (**Let. Wyck.**), la simmetria del sito (**Simm. sito**) e le **Coordinate** (fino a quattro per riga; gli elenchi più lunghi proseguono nelle righe successive). La prima voce (molteplicità massima) è la posizione generale. Per i reticoli centrati, le traslazioni di centratura sono mostrate nella riga di intestazione; per i gruppi R in assi esagonali sono quelle dell'impostazione diretta (obverse), (0,0,0)+, (2/3,1/3,1/3)+ e (1/3,2/3,2/3)+.

---

## Condizioni

![Condizioni](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageConditions.png)

Le condizioni di riflessione dovute alla centratura del reticolo, agli assi elicoidali e ai piani di slittamento. Ogni riga ha tre colonne: **Indici** (la classe di riflessioni, ad es. $hkl$, $h0l$, $00l$), **Condizione** (ad es. $h+k=2n$) ed **Elemento** (la centratura del reticolo o l'elemento di simmetria responsabile). Quando non ce n'è alcuna viene mostrato *No Condition*.

---

## Operazioni

![Operazioni](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageOperations.png)

Elenca ogni operazione di simmetria della posizione generale (comprese le traslazioni di centratura del reticolo) come tripletta di coordinate, simbolo di Seitz e tipo geometrico (ad es. *"3-fold rotation"*, *"c-glide plane"*, *"screw axis"*). **Copia (CIF)** copia l'elenco completo negli appunti come loop CIF `_space_group_symop_operation_xyz`.

→ Vedi l'**[Appendice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#operazioni-di-simmetria-scheda-operazioni)** per come leggere queste tre notazioni.

---

## Proprietà

![Proprietà](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageProperties.png)

Mostra la classificazione secondo la teoria dei gruppi del gruppo spaziale corrente (molteplicità della posizione generale, ordine del gruppo puntuale, centrosimmetrico, Sohncke, simmorfico, direzione polare, coppia enantiomorfa, famiglia cristallina/sistema reticolare/tipo di Bravais, classe cristallina aritmetica, simmetria di Patterson) e le proprietà fisiche permesse dalla sua simmetria (piroelettricità/ferroelettricità, piezoelettricità, generazione di seconda armonica, attività ottica).

→ Vedi l'**[Appendice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#classificazione-secondo-la-teoria-dei-gruppi-scheda-proprietà)** per il significato di ciascun termine.

---

## Impostazioni

![Impostazioni](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageSettings.png)

Elenca tutti i setting di origine e di assi con lo stesso numero IT del gruppo spaziale corrente, con i rispettivi simboli HM e Hall; il setting corrente è contrassegnato. Selezionare una riga non modifica il cristallo.

---

## Diagrammi degli elementi di simmetria e delle posizioni generali

![Diagrammi degli elementi di simmetria e delle posizioni generali](../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

- **Elementi di simmetria (a sinistra)**: assi di rotazione/elicoidali, piani di riflessione/slittamento e centri di inversione/punti di rotoinversione sono disegnati con i simboli grafici convenzionali.
    - Per il reticolo \(F\) del sistema cubico viene mostrato solo il quarto in alto a sinistra della cella proiettata (vedere l'[Appendice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-element-diagram)).
    - Gli elementi di simmetria possono anche essere disegnati sul modello 3D nel [Visualizzatore struttura](5-structure-viewer.md).
- **Posizioni generali (a destra)**: le posizioni equivalenti generali sono rappresentate come cerchi (una virgola indica un'immagine speculare), ciascuno annotato con la sua altezza lungo l'asse di proiezione (`+`, `−`, `½+`, …; vedi l'[Appendice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)).
    - Il punto di prova $(x,y,z)$ si imposta con le caselle **a** / **b** / **c** accanto al pulsante **Copia** (intervallo da −1 a 1, passo 0.01). Torna al valore predefinito del gruppo puntuale ogni volta che il gruppo puntuale cambia.
    - Per il sistema cubico, linee ausiliarie collegano i tre cerchi correlati da un asse di rotazione ternario.

Controlli (il pannello **Opzioni** in basso nella finestra e il pulsante **Copia** sopra ciascun diagramma):

- **Direzione** (`a` / `b` / `c`) : l'asse cristallino lungo cui proiettare. È selezionabile solo per i gruppi spaziali ortorombici (predefinito `c`); i gruppi monoclini usano l'asse unico, e tutti gli altri sistemi cristallini `c`.
- **Copia** : copia ciascun diagramma negli appunti nel formato selezionato con **Formato di copia** (**emf** vettoriale / **bmp** raster); l'emf può essere separato nei suoi componenti e modificato in PowerPoint.
- **Relazioni di gruppo…** apre un browser per i sottogruppi massimali e i supergruppi minimali del gruppo spaziale corrente ([Appendice A4.2](appendix/a4-symmetry-space-groups/group-subgroup-relations.md)).

---

## Vedi anche

- [Database dei cristalli](1-crystal-database.md)
- [Visualizzatore struttura](5-structure-viewer.md)
- [Stereogramma](6-stereonet.md)
- [Geometria di rotazione](4-rotation-geometry.md)
- [Finestra principale](0-main-window.md)
- [Appendice A4. Simmetria e gruppi spaziali](appendix/a4-symmetry-space-groups/index.md)
