---
title: Macro
---

# Macro

ReciPro include un sistema di macro basato su **IronPython** per automatizzare operazioni sui cristalli, simulazioni di diffrazione e simulazioni di immagini tramite scripting.

![Editor delle macro](../../assets/cap-it-auto/FormMacro.png)

Nello screenshot qui sopra è attivata l'opzione **Mostra esempi**, che mostra le macro di esempio integrate.

---

## Scorciatoie da tastiera e mouse

| Scorciatoia | Azione |
|----------|--------|
| <kbd>F1</kbd> | Apre questa pagina del manuale online |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salva il testo dell'editor nella voce selezionata solo se il campo del nome coincide con il nome della macro selezionata |
| <kbd>F10</kbd> | Avanza di un passo (durante l'esecuzione passo-passo) |
| Doppio clic su una riga nell'elenco di aiuto delle funzioni | Inserisce la firma di quella funzione in corrispondenza del cursore |
| Trascina un file `.mcr` sulla finestra | Lo carica nell'editor e lo aggiunge all'elenco delle macro (il nome del file diventa il nome della macro) |

→ Vedi **[21. Scorciatoie da tastiera e mouse](../21-shortcuts.md)** per uno sguardo d'insieme su ogni finestra.

---

## Panoramica

- **Linguaggio**: Python 3 (IronPython 3.4)
- **Archiviazione**: Registro di sistema di Windows (persiste tra le sessioni)
- **Accesso**: **Macro > Editor** nel menu della finestra principale apre l'editor delle macro. Ogni macro dell'elenco è anche una voce del menu **Macro**; selezionandola, quella macro viene eseguita direttamente

---

## Finestra dell'editor

| Area | Scopo |
|------|---------|
| **Elenco delle macro** (a sinistra) | Macro memorizzate. `Add` aggiunge una nuova macro, `Replace` sovrascrive quella selezionata, `Delete` la rimuove. I pulsanti ↑ e ↓ cambiano l'ordine delle macro. |
| **Campo nome** (in alto) | Identificatore della macro in fase di modifica. |
| **Menu File** | **Load file** legge un file `.mcr` (UTF-8) e lo aggiunge all'elenco; **Save file** scrive il testo dell'editor in un file `.mcr`. |
| **Area del codice** (a destra) | Editor di codice Python con barra dei numeri di riga, indentazione automatica e popup di aiuto sulla sintassi. |
| **Tabella delle funzioni integrate** (in basso) | Le funzioni/proprietà integrate di ReciPro, ciascuna con una descrizione di aiuto. |
| **Barra di stato** (in fondo) | Mostra la posizione corrente del cursore come `Line N, Col M`. |
| **Pannello di debug** (visibile durante l'esecuzione Step) | Elenca le variabili locali alla riga corrente. |

La barra del titolo mostra **`Macro*`** (con un asterisco) finché vi sono modifiche non salvate.

### Macro di esempio

Attivando **Mostra esempi** (in alto a sinistra) il proprio elenco di macro viene temporaneamente sostituito dalle macro di esempio integrate (cicli e condizioni, rotazione e orientazione, scansione dell'elenco cristalli, simulazione di diffrazione/immagini, serie di inclinazioni/energie e altro); disattivandolo si ripristinano le proprie. Gli esempi sono di sola lettura, ma si possono copiare.

---

## Funzioni di modifica

- **Indentazione automatica**: <kbd>ENTER</kbd> inizia la riga successiva con l'indentazione della riga corrente. Dopo una riga che termina con `:` (`def`/`if`/`for`/ecc.) viene aggiunto un ulteriore livello (4 spazi).
- **Backspace intelligente**: all'interno degli spazi iniziali, <kbd>BACKSPACE</kbd> rimuove un intero livello di indentazione (4 spazi).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: inserisce / rimuove un livello di indentazione in corrispondenza del cursore, oppure su tutte le righe selezionate.
- **Completamento automatico**: durante la digitazione, un popup elenca i nomi di funzione e le parole chiave del linguaggio corrispondenti, con un tooltip che descrive la voce evidenziata. I tasti freccia navigano, <kbd>ENTER</kbd> o <kbd>TAB</kbd> accetta, <kbd>ESC</kbd> annulla.

---

## Esecuzione delle macro

- **Run macro**: esegue il codice fino alla fine. Non può essere interrotta.
- **Step by step**: mette in pausa prima di ogni riga, con le variabili locali nel pannello di debug. Usa <kbd>F10</kbd> o il pulsante **Next step (F10)** per avanzare, oppure **Stop** per interrompere.

---

## Supporto del linguaggio Python

Le macro vengono eseguite in **IronPython 3.4**, quindi non tutte le funzionalità di Python sono disponibili.

### Pre-importati

- **`math`** : usa `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, ecc. senza `import`.

### Utilizzabili

- Controllo di flusso: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Letterali: `True`, `False`, `None`
- Funzioni integrate: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- La disponibilità dei moduli della libreria standard diversi da `math` dipende dall'ambiente di esecuzione.

### Output e file

- **`print()`** produce un output che l'editor delle macro non visualizza. Per esaminare i valori, usa **Step by step** e il pannello di debug. L'output si può acquisire eseguendo la macro con l'opzione `/o` della riga di comando, tramite la [named pipe](3-external-control.md) o con un [assistente IA](4-ai-mcp.md#own-macros).
- **I/O su file** (`open`, `with open`) : usa invece le funzioni `ReciPro.File.*`.

### Funzioni e pacchetti non disponibili

- **`input()`** non è utilizzabile perché manca lo standard input.
- **Pacchetti con estensioni C**: `numpy`, `scipy`, `pandas`, `matplotlib` — non compatibili con IronPython.

---

## Accesso all'API

Le classi integrate dell'API delle macro sono campi di **`ReciPro`**:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristallo corrente: lettura, creazione, modifica
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): rilevamento spot e ricerca dell'orientazione
ReciPro.StructureViewer.*  # Esportazione di immagini e modelli 3D (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: orientazione da un pattern misurato, pattern calcolati
ReciPro.ApiVersion     # Versione dell’API delle macro (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

Il popup di completamento automatico inserisce la forma completa `ReciPro.Class.Member`, quindi raramente è necessario digitare il prefisso a mano.

Vedi [20.1. Funzioni integrate](1-built-in-functions.md) per il riferimento completo dell'API.

---

## Messaggi di errore

Quando una macro fallisce, una finestra di dialogo mostra il traceback di Python:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

L'editor seleziona automaticamente la riga segnalata nel traceback (il frame più interno). Gli errori di sintassi vengono segnalati con i numeri di riga prima che inizi l'esecuzione.

---

## Vedi anche

- [20.1. Funzioni integrate](1-built-in-functions.md)
- [20.2. Esempi](2-examples.md)
- [20.3. Controllo esterno (riga di comando e named pipe)](3-external-control.md)
- [20.4. Usare ReciPro con gli assistenti IA (MCP)](4-ai-mcp.md)
