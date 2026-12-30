# Database dei cristalli

Il **Database dei cristalli** cerca e importa strutture cristalline da due sorgenti, selezionabili (anche insieme) tramite le caselle di controllo **AMCSD** e **COD**:

- **AMCSD** : l'[American Mineralogist Crystal Structure Database](https://www.rruff.net/) incluso (più di 20.000 strutture).
- **COD** : il [Crystallography Open Database](https://www.crystallography.net/cod/). Non è incluso nel programma di installazione; il file viene scaricato automaticamente al primo utilizzo e di nuovo ogni volta che il file sul server è più recente.

Si prega di citare i seguenti riferimenti quando si utilizzano.

Quando si utilizza **AMCSD**:

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

Quando si utilizza **COD**:

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Database dei cristalli](../assets/cap-it-auto/FormCrystalDatabase.png)

---

## Scorciatoie da tastiera e mouse

<kbd>F1</kbd> apre questa pagina. <kbd>ENTER</kbd> in un qualsiasi campo di ricerca esegue la ricerca, come il pulsante **Cerca**.

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per una panoramica di ogni finestra.

---

## Tabella

![Tabella del Database dei cristalli](../assets/cap-it-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Mostra i cristalli che corrispondono ai criteri di ricerca. Fai clic su una riga per caricare il cristallo nelle **Informazioni sul cristallo** della finestra principale. Lì premi **↑ Aggiungi ↑** per inserirlo in fondo all'**Elenco cristalli** o **↑ Sostituisci ↑** per sovrascrivere la voce selezionata.

---

## Opzioni di ricerca

![Opzioni di ricerca](../assets/cap-it-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Inserisci i criteri e premi il pulsante **Cerca** o il tasto <kbd>ENTER</kbd>. Vengono elencati solo i cristalli che soddisfano tutti i criteri spuntati.

### Name

Corrispondenza a testo libero rispetto al nome del cristallo (parziale, senza distinzione tra maiuscole e minuscole).

### Elementi {#element}

Premi il pulsante **Tavola periodica** per aprire il selettore degli elementi. Ogni clic su un pulsante di elemento passa allo stato successivo:

- **può includere o meno** (predefinito – giallo)
- **deve includere** (blu)
- **deve escludere** (rosso)

Un cristallo deve contenere tutti gli elementi *deve includere* e nessuno degli elementi *deve escludere*; finché il criterio **Elementi** è attivo, le voci prive di dati atomici vengono escluse. I tre pulsanti in alto impostano con un clic tutti gli elementi sullo stesso stato.

### Riferimento {#reference}

Corrispondenza a testo libero (parziale, senza distinzione tra maiuscole e minuscole) rispetto ai metadati della pubblicazione: titolo dell'articolo, nome della rivista ed elenco degli autori.

### Sistema cristallino {#crystal-system}

Limita la ricerca a un sistema cristallino specifico (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). La prima voce, *Unknown*, non applica alcuna restrizione.

### Ricerca per parametri di cella

![Ricerca per parametri di cella](../assets/cap-it-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Inserisci le costanti reticolari desiderate *a*, *b*, *c* (Å) e *α*, *β*, *γ* (°) e gli errori accettabili: una tolleranza relativa (±%) comune ad *a*, *b*, *c* e una tolleranza assoluta (±°) comune agli angoli. Il valore 0 significa che quel parametro viene ignorato.

### Distanza interpl. {#d-spacing}

Inserisci fino a tre distanze interplanari *d* (Å; spunta ciascuna per usarla), ognuna con una tolleranza relativa (±%). Un cristallo corrisponde quando ogni valore immesso coincide con una delle sue riflessioni più intense (fino a 16, ordinate per intensità di diffrazione X da polveri a λ = 1.54 Å). Con **Ignora fattore di diffusione** spuntato, i valori vengono invece confrontati con tutte le distanze *d* geometricamente possibili della cella elementare (incluse le riflessioni sistematicamente estinte); è utile quando sono note solo le posizioni dei picchi.

### Densità {#density}

Filtra per densità di massa (g/cm³) entro una tolleranza relativa (±%).

---

## Vedi anche

- [Finestra principale](0-main-window.md)
- [Informazioni di simmetria](2-symmetry-information.md)
- [Interazione del fascio](3-beam-interaction.md)
- [Visualizzatore struttura](5-structure-viewer.md)
