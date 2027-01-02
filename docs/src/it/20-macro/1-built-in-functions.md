# Funzioni integrate

Riferimento completo delle classi e delle funzioni disponibili nelle macro di ReciPro.

---

## Classe File

Omettendo `filename` si apre una finestra di dialogo.

| Funzione | Descrizione |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Mostra la finestra di selezione cartella, restituisce il percorso selezionato; passando `filename` restituisce invece la cartella che lo contiene |
| `File.GetFileName()` | Mostra la finestra di selezione file, restituisce il percorso selezionato |
| `File.GetFileNames()` | Mostra la finestra di selezione multipla di file, restituisce l'elenco dei percorsi |
| `File.ReadCrystalList(filename)` | Carica un file di elenco cristalli (*.xml) |
| `File.ReadCrystal(filename)` | Carica un file di cristallo CIF/AMC. Se il file indicato non può essere letto, la macro si arresta con un errore |
| `File.ExportAsCIF(filename)` | Esporta il cristallo corrente come CIF |
| `File.ReadText(filename)` | Legge un file di testo (UTF-8) e lo restituisce come stringa |
| `File.SaveText(textData, filename)` | Salva `textData` in un file (UTF-8) |

---

## Classe Crystal

Legge il cristallo selezionato, e crea e modifica cristalli.

### Lettura

| Proprietà / Funzione | Descrizione |
|---|---|
| `Crystal.Name` | Nome del cristallo |
| `Crystal.ChemicalFormula` | Formula chimica |
| `Crystal.Density` | Densità (g/cm³) |
| `Crystal.GetCellInAng()` | Costanti di cella come `[a, b, c, alpha, beta, gamma]` (Å, gradi) |
| `Crystal.SpaceGroupName` | Simbolo Hermann–Mauguin del gruppo spaziale, con il suffisso di impostazione (`:2`, `:H`, …) dove applicabile |
| `Crystal.SpaceGroupNumber` | Numero del gruppo spaziale delle International Tables (1–230) |
| `Crystal.HasPending` | Se è aperta una bozza |
| `Crystal.GetDSpacingInAng(h, k, l)` | Distanza interplanare di (hkl) in Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Angolo tra le normali di due piani (gradi; 180 = antiparallele) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Angolo tra due direzioni (gradi) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Angolo tra la normale di un piano e una direzione (gradi; 90 = la direzione giace nel piano) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Asse di zona `[u, v, w]` di due piani (interi minimi; `[0, 0, 0]` se paralleli) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Piano `[h, k, l]` che contiene due direzioni |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Piani / direzioni equivalenti nella classe di Laue; il loro numero è la molteplicità |
| `Crystal.GetExtinctionRule(h, k, l)` | La regola di estinzione che vieta (hkl), oppure `''` se è permessa |
| `Crystal.GetStructureFactor(h, k, l, source)` | Fattore di struttura cinematico `[ampiezza, fase (gradi)]` con i parametri di spostamento; `source` = `'electron'` (Å, predefinito) o `'xray'` (elettroni) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indicizza un pattern di spot misurato: dalle distanze interplanari (Å) di due spot e dall'angolo (gradi) tra loro, con il fascio diretto come vertice, restituisce gli assi di zona candidati entro le tolleranze, dal migliore `score`, come righe `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valori calcolati). Predefiniti: 2 %, 2°, 10 risultati; `d3` (la distanza tra gli spot come distanza interplanare) è un controllo facoltativo; gli spot proibiti sono esclusi salvo con `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picchi di diffrazione da polveri, una riga per riflesso: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in gradi, picco più forte = 100), per d decrescente; i riflessi con lo stesso d condividono il numero di picco. `radiation` è `'xray'` (predefinito), `'neutron'` o `'electron'`; `wavelengthInAng` 0 indica Cu Kα1 per i raggi X e 200 kV per gli elettroni (obbligatorio per i neutroni); l'intervallo è 2θ ≤ `twoThetaMaxDeg` (predefinito 120°) e d ≥ `dMinInAng` (0,8 Å predefinito per gli elettroni). Intensità cinematiche; per i raggi X con il fattore di Lorentz-polarizzazione e, se `anomalousDispersion` è `True` (predefinito), con f′ e f″; i riflessi proibiti dal gruppo spaziale sono omessi |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Traiettorie degli elettroni con Monte Carlo (il modello della finestra delle traiettorie degli elettroni) in un campione piano e spesso con composizione e densità del cristallo corrente, a `voltageKv` (da 5 a 30 kV, predefinito 20), inclinazione `tiltDeg` (da 0 a 80°, predefinito 0) e `electrons` elettroni (da 100 a 20000, predefinito 5000). Restituisce `[profondità di penetrazione p50, p90, p95, profondità di perdita p50, p90, p95, raggio di perdita p50, p90, p95, coefficiente di retrodiffusione, suo intervallo al 95 % inferiore, superiore, energia media dei retrodiffusi (keV), portata di Kanaya–Okayama]` (lunghezze in nm; p50 ecc. sono percentili). La profondità di penetrazione è il punto più profondo di ogni elettrone; il p90 della perdita è la profondità (o distanza dal punto d'ingresso) entro cui si trova il 90 % dell'energia depositata. I valori variano leggermente da un'esecuzione all'altra |
| `Crystal.GetAtoms()` | Atomi del cristallo corrente come array di oggetti nell’ordine dell’elenco degli atomi, con `Label`, `Element`, `X`, `Y`, `Z` (coordinate frazionarie), `Occ` (occupazione), `BIso` (B in Å²; il valore equivalente per un atomo anisotropo; 0 = non indicato), `UAniso` (`[U11, U22, U33, U12, U13, U23]` in Å²; `None` per un atomo isotropo), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` e `EquivalentPositions` (tutte le posizioni equivalenti `[x, y, z]` nella cella elementare). B = 8π²U. Se B non è indicato, i calcoli dell’EBSD e delle linee di Kikuchi dinamiche usano 0,5 Å², gli altri 0 |

### Creazione e modifica (bozza → Commit)

Si avvia una **bozza pendente**, la si riempie con i setter e si chiama `Commit()`, che valida tutto e applica la bozza come cristallo corrente (la finestra principale e tutti i simulatori aperti si aggiornano). Un `Commit()` fallito riporta tutti gli errori di validazione insieme, non cambia nulla e conserva la bozza, che può quindi essere corretta e ricommittata.

| Funzione | Descrizione |
|---|---|
| `Crystal.BeginCreate(name)` | Avviare una bozza per un nuovo cristallo |
| `Crystal.BeginEdit()` | Avviare una bozza dal cristallo corrente (cella, gruppo spaziale, atomi e orientazione vengono ereditati) |
| `Crystal.LoadCifText(cifText)` | Avviare una bozza da testo CIF (il contenuto di un file .cif, non un percorso) |
| `Crystal.SetName(name)` | Rinominare la bozza |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Costanti di cella in **Å e gradi**. Gli argomenti omessi non mantengono i valori precedenti, ma sono derivati dai vincoli del gruppo spaziale (per un cristallo cubico basta `a`); i valori espliciti che li contraddicono generano un errore |
| `Crystal.SetSpaceGroup(symbol)` | Gruppo spaziale per simbolo (HM breve/completo o Hall; spazi e `_` ignorati). Aggiungete l'impostazione (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quando il gruppo ne ha più d'una — i simboli ambigui generano un errore che elenca i candidati |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Gruppo spaziale per numero IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) sceglie tra più impostazioni |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Aggiungere un atomo dell'unità asimmetrica: simbolo dell'elemento, coordinate frazionarie, occupazione (0 < occ ≤ 1, default 1) e B isotropo in Å² (default 0). Posizioni equivalenti, lettere di Wyckoff e molteplicità sono derivate automaticamente |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Modificare un atomo della bozza. `index` è il suo numero (da 0) in `GetAtoms()` subito dopo `BeginEdit()`; gli atomi aggiunti con `AddAtom` seguono. Cambiano solo gli argomenti indicati; unità e intervalli sono quelli di `AddAtom`. Con `bIso` l’atomo diventa isotropo. Gli altri atomi sullo stesso sito non cambiano: modifica anche quelli, in modo che la somma delle occupazioni non superi 1. Per una bozza creata con `LoadCifText`, chiama prima `Commit()` e `BeginEdit()` |
| `Crystal.ClearAtoms()` | Rimuovere tutti gli atomi dalla bozza |
| `Crystal.Commit()` | Valida la bozza e la applica come cristallo corrente |
| `Crystal.Cancel()` | Scartare la bozza |

```python
ReciPro.Crystal.BeginCreate('NaCl')
ReciPro.Crystal.SetSpaceGroup('Fm-3m')
ReciPro.Crystal.SetCellInAng(5.6402)
ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
ReciPro.Crystal.Commit()

base = ReciPro.Crystal.GetCellInAng()
for k in range(-2, 3):
    ReciPro.Crystal.BeginEdit()
    ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
    ReciPro.Crystal.Commit()
```

Il `BeginEdit()` successivo parte dal cristallo **aggiornato**: le modifiche si accumulano — per scansioni in valori assoluti, leggete i valori di base prima del ciclo, come sopra. Per registrare il cristallo nell'elenco dei cristalli, chiamate `CrystalList.Add()`. Impostando di nuovo `CrystalList.SelectedIndex` si torna al cristallo dell’elenco.

---

## Classe CrystalList

| Funzione / Proprietà | Descrizione |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Ottieni/imposta l'indice del cristallo selezionato |
| `CrystalList.SelectByName(name)` | Seleziona la prima corrispondenza esatta (distinguendo maiuscole e minuscole e ignorando gli spazi all’inizio e alla fine) e restituisce True. Se il nome è vuoto o assente, restituisce False senza cambiare la selezione |
| `CrystalList.Count` | Numero di cristalli presenti nell'elenco |
| `CrystalList.Add()` | Aggiungi il cristallo corrente all'elenco |
| `CrystalList.Replace()` | Sostituisci il cristallo selezionato |
| `CrystalList.Delete()` | Elimina il cristallo selezionato |
| `CrystalList.ClearAll()` | Svuota tutti i cristalli |
| `CrystalList.MoveUp()` | Sposta il cristallo selezionato in alto |
| `CrystalList.MoveDown()` | Sposta il cristallo selezionato in basso |

---

## Classe Dir

| Funzione | Descrizione |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Imposta l'orientazione tramite angoli di Eulero (radianti / gradi). `Dir.EulerInDegree` equivale a `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Ruota attorno a un asse arbitrario (radianti / gradi) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Ruota attorno all'asse di zona [uvw] (radianti / gradi) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Ruota attorno alla normale al piano (hkl) (radianti / gradi) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Imposta la normale al piano perpendicolare allo schermo, rivolta verso di te. `upAxis`: la direzione `[u, v, w]` di questo piano che punta verso l’alto dello schermo. Se omessa, si usa l’asse mostrato nella finestra principale quando giace nel piano; altrimenti la scelta è automatica. Per un campione EBSD, indica la superficie come piano e la direzione di massima pendenza verso il basso come `upAxis` |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Imposta l'asse di zona perpendicolare allo schermo. `upPlaneNormal`: il piano `[h, k, l]` la cui normale punta verso l’alto dello schermo. Se omesso, si usa il piano mostrato nella finestra principale quando contiene l’asse; altrimenti la scelta è automatica |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Ottieni l'orientazione corrente come angoli di Eulero Z-X-Z `[phi, theta, psi]` (radianti / gradi) |
| `Dir.GetRotationMatrix()` | Ottieni la matrice di rotazione corrente come array di nove elementi `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — la stessa convenzione di `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Imposta l'orientazione da nove elementi della matrice di rotazione (validati e riortonormalizzati prima dell'applicazione) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Considerando l'orientazione attuale come quella alle inclinazioni `tiltX`, `tiltY` (gradi) di un portacampioni a doppia inclinazione, restituisce Inclinazione X e Inclinazione Y che portano l'asse di zona [uvw] (e, con `includeEquivalent`, i suoi assi equivalenti, inversione inclusa) lungo il fascio, come righe `[u, v, w, tiltX, tiltY, angle, reachable]` (angoli in gradi, `reachable` 1 o 0), prima i raggiungibili e i più vicini. Le impostazioni sono quelle della finestra Simulazione portacampioni TEM: `tiltXDirection` è la direzione dello schermo verso cui un'Inclinazione X positiva sposta il fascio sul cristallo (predefinita −29°; l'asse di rotazione è a 90° da essa), `tiltYPlus` la polarità di Inclinazione Y, e i limiti sono ±30° per impostazione predefinita (valore indicativo) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Gli assi di zona con indici fino a `maxIndex` (1–6) raggiungibili entro i limiti di inclinazione, il più vicino per primo, nelle stesse righe di `HolderTilts` (predefinito 20 risultati) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posizione del polo del piano (i1 i2 i3) (`isPlane` True, predefinito) o della direzione [i1 i2 i3] del cristallo corrente in una proiezione stereografica centrata sulla direzione [`centerU` `centerV` `centerW`] (predefinito [001]), come `[x, y, angolo dal centro, azimut, superiore]`. x e y sono sul cerchio unitario della proiezione (destra e alto positivi), angoli in gradi, azimut antiorario da destra (NaN al centro), superiore 1 (lato dell'osservatore) o 0 (lato opposto, nella posizione speculare). Wulff (conforme) per impostazione predefinita, Schmidt (equivalente) se `schmidt` è True. L'alto è l'asse c proiettato sulla figura (l'asse b se il centro è lungo c), indipendentemente dall'orientazione della finestra principale |

Gli angoli di Eulero non sono unici per θ = 0 o 180°: `GetEuler()` può restituire numeri diversi da quelli dati a `Euler()`, per la stessa orientazione. Per salvare e ripristinare esattamente l'orientazione, usa `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convenzione completa è descritta in [4. Geometria di rotazione](../4-rotation-geometry.md).

---

## Classe DifSim

### Controllo finestra

`DifSim.Open()` / `DifSim.Close()`

### Sorgente d'onda

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Proprietà

| Proprietà | Tipo | Descrizione |
|----------|------|-------------|
| `Energy` | double | Energia (keV per raggi X ed elettroni, meV per neutroni) |
| `Wavelength` | double | Lunghezza d'onda (nm) |
| `Thickness` | double | Spessore del campione (nm) |
| `NumberOfDiffractedWaves` | int | Numero di onde di Bloch |
| `PrecessionAngle` | double | Semiapertura del cono di precessione in modalità precessione (elettroni) (mrad) |
| `PrecessionSteps` | int | Numero di direzioni del fascio sul cono di precessione. 0 = automatico (predefinito), in base all'angolo di precessione e allo spessore |
| `CameraLength2` | double | Lunghezza di camera (mm) |
| `ExcitationError` | double | Raggio degli spot (nm⁻¹): in modalità cinematica/di eccitazione, `SpotInfo()` esporta le riflessioni con \|Sg\| entro questo valore |
| `SkipRendering` | bool | Efficace solo in modalità dinamica (`Calc_Dynamical()`): il calcolo viene comunque eseguito (`SpotInfo()` è valido), ma gli spot non vengono disegnati sullo schermo. Le immagini salvate li contengono |

### Modalità del fascio

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Modalità di calcolo

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Impostazioni dell'immagine

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `ImageResolutionInMM` | Risoluzione (mm/pixel) |
| `ImageResolutionInNMinv` | Risoluzione (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | Dimensione dell'immagine (pixel) |
| `ImageSize(w, h)` | Imposta la dimensione dell'immagine |

### Rivelatore

| Proprietà | Descrizione |
|----------|-------------|
| `Tau` / `TauInDeg` | Angolo di inclinazione del rivelatore τ (rad / gradi) |
| `Phi` / `PhiInDeg` | Asse di rotazione del rivelatore φ (rad / gradi) |
| `Foot(x, y)` | Posizione (mm) del piede della perpendicolare dal campione al rivelatore, misurata dal centro dell'immagine; il centro dell'immagine stesso si trova alle coordinate del rivelatore (−x, −y). Disattiva **Fissa** |

### Inclinazione del portacampioni e CBED

| Funzione | Descrizione |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Imposta le inclinazioni assolute X e Y in gradi e restituisce la coppia applicata. Direzione e polarità come in Dir.HolderTilts. Con `linkOnly=True` associa l’orientazione corrente a tali valori senza ruotare il cristallo. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Come sopra, con tutti gli angoli in radianti. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Imposta il semiangolo di convergenza e il passo (mrad), lo spessore iniziale (nm) e il numero di fasci. Senza endNm si usa un solo spessore. Per una serie, stepNm deve dividere esattamente l’intervallo. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Apre la finestra di diffrazione elettronica e attende il calcolo CBED. Restituisce il numero di spessori e mostra il primo |
| `SelectCBEDThickness(index)` | Mostra lo spessore all’indice indicato (da 0) e ne restituisce il valore in nm |
| `CBEDDiskInfo()` | Restituisce l’intensità media e massima di ogni disco a ogni spessore come testo CSV, con gli indici, `d(nm)` (`Infinity` per il fascio diretto) e le componenti di **g**. `ThicknessIndex` è il numero da passare a `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Numero n di pixel lungo il diametro di un disco (2 × `convergenceMrad` / `angularStepMrad`, arrotondato per eccesso) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Restituisce le intensità di un disco come array di n × n valori, riga per riga dall’alto e da sinistra a destra: `values[row * n + column]`. I pixel fuori dal cerchio sono NaN. In sin θ, la distanza tra i pixel è 2 sin α/(n − 1) (α: semiangolo di convergenza) e il centro è in (n − 1)/2, quindi i pixel più esterni superano leggermente α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixel lungo il diametro del disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

Le ultime tre restituiscono i risultati di `SimulateCBED()`; chiamale mentre la finestra CBED è aperta. Le intensità valgono per un’onda incidente di intensità 1 in ogni direzione, prima di sommare i dischi sovrapposti. Con LACBED è disponibile solo il disco 000. Chiama `Source_Electron()` prima di impostare `Energy`. L’impostazione **Correzione dei fasci deboli** della finestra CBED vale anche per le macro.

La macro seguente sostituisce con Fe parte del Mg nel sito M1 della forsterite e salva le intensità dei dischi per ogni composizione.

```python
if not ReciPro.CrystalList.SelectByName("Mg2SiO4 (forsterite)"):
    raise ValueError("forsterite is not in the crystal list")
c, d = ReciPro.Crystal, ReciPro.DifSim
atoms = c.GetAtoms()
m1 = [a.Label for a in atoms].index("Mg1")
c.BeginEdit()
c.UpdateAtom(m1, occ=0.999)
c.AddAtom("Fe1", "Fe", atoms[m1].X, atoms[m1].Y, atoms[m1].Z, 0.001, atoms[m1].BIso)
c.Commit()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
d.Source_Electron()
d.Energy = 200
d.SetCBED(3, 0.5, 50, 64)
text = ""
for x in [0.1, 0.2, 0.3]:
    c.BeginEdit()
    c.UpdateAtom(m1, occ=1 - x)
    c.UpdateAtom(len(atoms), occ=x)
    c.Commit()
    d.SimulateCBED()
    text += "# Fe on M1 = %g\n" % x + d.CBEDDiskInfo()
ReciPro.File.SaveText(text)
```

### Output

Omettendo `filename` si apre una finestra di dialogo.

| Funzione | Descrizione |
|----------|-------------|
| `SaveAsTif(filename)` | Salva il diffrattogramma con le sovrapposizioni e i colori visualizzati come immagine TIFF |
| `SaveAsEmf(filename)` | Salva il diffrattogramma con le sovrapposizioni come enhanced metafile (SVG o PDF se il nome file termina con `.svg` o `.pdf`) |
| `SaveAsPng(filename)` | Salva il pattern corrente come PNG |
| `RunInfo()` | Restituisce come testo in inglese le condizioni del diffrattogramma corrente: cristallo, tensione o lunghezza d'onda, spessore, numero di fasci, orientazione del cristallo, modelli e geometria del rivelatore. `SaveAsPng` e `SaveAsTif` registrano le stesse condizioni nel file. In modalità CBED sono le condizioni dei dischi calcolati |
| `SpotInfo()` | Ottieni i dati degli spot come stringa CSV. Nella SAED dinamica, φ è l’ampiezza complessa alla superficie di uscita. Nella PED, `φ_re` è la radice quadrata dell’intensità mediata sulle orientazioni e `φ_im` è zero |

Esempio: salvare immagini TIFF a 10, 20 e 30 nm per il cristallo corrente.

```python
d = ReciPro.DifSim
d.Source_Electron()
d.Energy = 200
d.SetCBED(2, 0.5, 10, 64, 30, 10)
for i in range(d.SimulateCBED()):
    nm = d.SelectCBEDThickness(i)
    d.SaveAsTif("cbed_%g_nm.tif" % nm)
```

---

## Classe SpotID

Pilota [Spot ID v2](../11-spot-id-v2.md) da una macro, senza toccare la finestra. `FindSpots()` e `Identify()` tornano solo a lavoro concluso.

### Controllo della finestra

`SpotID.Open()` / `SpotID.Close()`

### Sorgente dell'onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Flusso di lavoro

| Funzione | Descrizione |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Caricare un file come fa **File > Load**: un `.csv` viene letto come elenco di spot (occorre aver caricato prima un'immagine), qualsiasi altra estensione come immagine di figura di diffrazione (dm3, dm4, mrc, ipa, tif e altri formati supportati). Omettendo `filename` si apre una finestra di selezione |
| `SpotID.FindSpots()` | Rilevare gli spot nell'immagine caricata e adattarli, come fa il pulsante **Rileva & adatta spot** |
| `SpotID.Identify()` | Cercare le orientazioni che spiegano gli spot rilevati, come fa il pulsante **Identifica spot**, e restituire il numero di candidati. I cristalli provati sono quelli selezionati nell'elenco cristalli della finestra principale. Restituisce 0 senza cercare quando non è caricata alcuna immagine, sono registrati meno di due spot o non è selezionato alcun cristallo |
| `SpotID.CandidateList()` | Restituire l'elenco delle orientazioni candidate come testo CSV |
| `SpotID.SpotList()` | Restituire gli spot osservati come testo CSV, con le stesse colonne del pulsante **Salva** di **Informazioni spot**. Insieme a `File.SaveText()` produce un file che `LoadFile()` sa rileggere |

`CandidateList()` fornisce, per ciascun candidato: nome del cristallo, gli angoli di Eulero Z-X-Z (gradi), i nove elementi R11–R33 della matrice di rotazione (dal riferimento del cristallo a quello del laboratorio, applicata a vettori colonna), il residuo quadratico medio (nm⁻²) e l'assegnazione degli spot osservati agli indici *hkl*. I candidati sono ordinati per numero di spot assegnati (decrescente) e poi per residuo (crescente). Il separatore decimale è sempre il punto.

### Proprietà

| Proprietà | Tipo | Descrizione |
|-----------|------|-------------|
| `Energy` | double | Energia del fascio (keV per raggi X ed elettroni, meV per neutroni) |
| `CameraLength` | double | Lunghezza di camera (mm) |
| `PixelSizeInMM` | double | Dimensione del pixel (mm). Scriverla porta l'unità della dimensione del pixel a mm; leggerla no |
| `PixelSizeInNMinv` | double | Dimensione del pixel (nm⁻¹). Scriverla porta l'unità a nm⁻¹; leggerla no |
| `MaxNumberOfSpots` | int | Numero massimo di spot che `FindSpots()` può rilevare |
| `NearestNeighbor` | int | Distanza minima consentita tra spot rilevati (pixel) |
| `FittingRange` | double | Raggio della regione attorno a ogni spot usata per il fit del picco (pixel) |
| `AcceptableError` | double | Tolleranza della differenza relativa di distanza *d* nell'associare spot e riflessi (%) |
| `IgnoreProhibitedReflections` | bool | Ignorare i riflessi cinematicamente proibiti, che possono comunque comparire per diffrazione multipla. Sempre `true` per i raggi X e i neutroni; un valore impostato in quel caso ha effetto quando la sorgente torna agli elettroni |
| `MultiGrain` | bool | Cercare più grani; `False` significa grano singolo |
| `MaxNumberOfGrains` | int | Numero massimo di orientazioni di grano cercate quando `MultiGrain` è `True` |
| `NumberOfDetectedSpots` | int | Numero di spot rilevati (sola lettura) |
| `NumberOfCandidates` | int | Numero di candidati trovati dall'ultimo `Identify()` (sola lettura) |
| `SearchIncomplete` | bool | Indica se l'ultimo `Identify()` ha esaminato solo una parte delle orientazioni compatibili perché troppo numerose (celle grandi o un `AcceptableError` ampio), per cui altre possono adattarsi altrettanto bene (sola lettura) |

---

## Classe StructureViewer

`SaveImage()` ed `Export3DModel()` aprono prima la finestra se necessario.

| Funzione | Descrizione |
|---|---|
| `StructureViewer.Open()` | Aprire la finestra del visualizzatore di struttura |
| `StructureViewer.Close()` | Chiudere la finestra del visualizzatore di struttura |
| `StructureViewer.SaveImage(filename)` | Salvare la vista principale renderizzata come PNG, alla dimensione in pixel del campo **Dimensione (L×A)**; omettendo `filename` si apre una finestra di dialogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Esporta la struttura visualizzata come modello 3D, come il comando **Esporta modello 3D (3MF/STL/GLB)...** del menu File. Solo `filename` è obbligatorio; la sua estensione decide il formato (`.stl` monocolore / `.3mf` colorato per elemento / `.glb` per la visualizzazione a schermo; non si apre alcuna finestra di dialogo). Il formato GLB conserva l'orientazione attuale e ignora l'ispessimento dei legami. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (per tutti i formati; per ottenere i valori della finestra GLB, specifica `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Con `fixedScaleInMMperNm` > 0 si costruiscono più modelli alla stessa scala. Restituisce una stringa con il numero di triangoli e le dimensioni del modello esportato |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classi HRTEM / STEM / Potential

Queste classi condividono molti membri, quindi le tabelle seguenti usano dei segnaposto:

- **`#`** : comune a **HRTEM**, **STEM** e **Potential**. Sostituisci `#` con il nome della classe (ad es. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : comune solo a **HRTEM** e **STEM**.
- I membri scritti con un nome di classe esplicito (`STEM.…` / `HRTEM.…`) appartengono solo a quella classe. **Potential** non ha membri propri.

### Controllo finestra

| Funzione | Descrizione |
|----------|-------------|
| `#.Open()` | Apre la finestra del Simulatore HRTEM/STEM |
| `#.Close()` | Chiude la finestra del Simulatore HRTEM/STEM |
| `#.Simulate()` | Esegue la simulazione con le impostazioni correnti; genera un errore mentre è ancora in corso un calcolo STEM |

### Microscopio / ottica

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `#.AccVol` | Tensione di accelerazione (kV) |
| `$.Thickness` | Spessore del campione (nm) |
| `$.Defocus` | Defocalizzazione (nm) |
| `$.Cs` | Aberrazione sferica Cs (mm) |
| `$.Cc` | Aberrazione cromatica Cc (mm) |
| `$.DeltaV` | Dispersione energetica ΔV, FWHM (eV) |
| `$.Scherzer` | Defocalizzazione di Scherzer (nm, sola lettura) |
| `STEM.ConvergenceAngle` | Semiangolo di convergenza (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Semiangolo interno/esterno del rivelatore anulare (mrad) |
| `STEM.EffectiveSourceSize` | Dimensione effettiva della sorgente, FWHM (pm) |
| `HRTEM.Beta` | Semiangolo di illuminazione β (radianti) |
| `HRTEM.ApertureSemiangle` | Semiangolo dell'apertura obiettivo (radianti) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Spostamento dell'apertura obiettivo (radianti) |
| `HRTEM.OpenAperture` | Apertura obiettivo aperta (true/false) |
| `HRTEM.PointResolution` | Risoluzione puntuale 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, sola lettura; NaN se Cs = 0) |
| `HRTEM.InformationLimit` | Limite di informazione √(πλΔ/2), dove l'inviluppo di coerenza temporale scende a e<sup>−2</sup> (nm, sola lettura; Δ è la dispersione di fuoco da Cc e ΔV; NaN se uno dei due è 0) |

### Proprietà di simulazione

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Numero richiesto di onde diffratte (di Bloch) (non usato da `"shared_matrix"` dello STEM) |
| `#.ImageWidth` / `#.ImageHeight` | Dimensione dell'immagine (pixel) |
| `#.ImageSize(width, height)` | Imposta la dimensione dell'immagine (pixel) |
| `#.ImageResolution` | Risoluzione dell'immagine (nm/pixel) |
| `STEM.AngularResolution` | Risoluzione angolare del fascio convergente (mrad). 0 (valore predefinito) è automatico; un valore specificato deve essere 0,001–1 e minore di `STEM.ConvergenceAngle`. Per il significato di ciascuno vedi **Risoluzione angolare** in [Simulazione STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) |
| `STEM.SliceThickness` | Spessore della fetta per il calcolo TDS (nm); usato solo dal metodo Per direzione |
| `STEM.Method` | Metodo di calcolo: `"auto"` (predefinito; usa `"shared_matrix"`, oppure `"per_direction"` se è impostata un'opzione disponibile solo in `"per_direction"`), `"shared_matrix"` (Matrice comune) o `"per_direction"` (Per direzione). Vedere [Metodi di calcolo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Impostarlo per primo: riporta `TdsKernel` e `HolzBothSides` ai valori predefiniti quando il metodo non può usarli (sempre con `"auto"`) |
| `STEM.HolzBothSides` | Solo per il metodo Per direzione. Include nella base di fasci le zone di Laue di ordine superiore su entrambi i lati dello strato zero (true/false; predefinito true). Vedi [Selezione dei fasci con il metodo Per direzione](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = soprattutto il solo lato della sfera di Ewald, che nelle prove dava un TDS troppo basso di qualche percento anche con molti fasci. Non salvato |
| `STEM.TdsKernel` | Solo per il metodo Per direzione. Nucleo del rivelatore del calcolo TDS: `"default"` (uguale a `"local"`), `"local"` (approssimazione locale; può dare un'intensità diffusa negativa in un rivelatore in campo chiaro stretto) o `"midpoint"` (sperimentale; l’anello del rivelatore è spostato dell’impulso medio di ogni coppia di fasci). Con parametri di spostamento anisotropi, `"local"` segue l'opzione **Usa il tensore di spostamento completo per l'assorbimento** e `"midpoint"` usa il valore B lungo ogni riflessione. Non salvato |
| `STEM.Threads` | Numero massimo di thread del calcolo STEM (0, predefinito = numero di processori logici disponibili). Usa un valore positivo, ad esempio, quando altri programmi pesanti girano contemporaneamente; l’immagine non cambia (a meno degli errori di arrotondamento). Non salvato |
| `HRTEM.Mode_LinearImage()` | Usa il modello a immagine lineare (quasi coerente) |
| `HRTEM.Mode_TCC()` | Usa il modello TCC (transmission cross coefficient) |

### Modalità immagine singola / seriale

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `$.SingleImageMode()` | Passa alla modalità a immagine singola |
| `$.SerialImageMode(withThickness, withDefocus)` | Passa alla modalità a immagini seriali |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Spessore seriale: inizio (nm) / passo (nm) / conteggio |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Defocalizzazione seriale: inizio (nm) / passo (nm) / conteggio |

### Proprietà dell'immagine

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `#.UnitCellVisible` | Mostra la cella elementare (true/false) |
| `#.LabelVisible` | Mostra l'etichetta dell'immagine (true/false) |
| `#.LabelSize` | Dimensione del carattere dell'etichetta |
| `#.ScaleBarVisible` | Mostra la barra di scala (true/false) |
| `#.ScaleBarLength` | Lunghezza della barra di scala (nm) |
| `#.GaussianBlurEnabled` | Applica la sfocatura gaussiana (true/false) |
| `#.GaussianBlurFWHM` | FWHM della sfocatura gaussiana (pm) |
| `STEM.DisplayBoth()` | Mostra sia la componente elastica sia quella TDS |
| `STEM.DisplayElastic()` | Mostra solo la componente elastica |
| `STEM.DisplayTDS()` | Mostra solo la componente TDS (anelastica) |
| `STEM.EdxEnabled` | Calcola le mappe EDX (lacune create in ciascun livello interno). Per calcolare anche le mappe dei fotoni X caratteristici, seleziona **Serie di righe (Kα, Lα…)** nella finestra STEM |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Restituisce i valori del segnale STEM visualizzato (Both, Elastic, TDS o la mappa EDX selezionata) dell’ultimo calcolo in un array monodimensionale ordinato per righe (larghezza × altezza elementi, riga 0 in alto), prima della normalizzazione e della sfocatura della visualizzazione. I segnali Both, Elastic e TDS esprimono la frazione di elettroni incidenti che raggiunge il rivelatore. `thicknessIndex` e `defocusIndex` (da 0) seguono l’ordine delle immagini seriali; ometterli per un’immagine singola |
| `STEM.BasisSummary()` | Restituisce un riepilogo della base di fasci dell’ultimo calcolo STEM. Per direzione: numero di fasci (richiesto ed effettivo), asse di zona e sua deviazione dal fascio incidente, fasci di ogni strato l della zona di Laue con il loro intervallo nel piano, fasci elastici centrati nell’anello del rivelatore, anello HOLZ più basso nel rivelatore con il numero dei suoi fasci nella base, e opzioni usate. Matrice comune: il numero e il periodo degli strati di atomi, il numero e la distanza delle direzioni di incidenza per cui sono state calcolate le onde nel cristallo, e gli atomi la cui vibrazione termica è stata limitata |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Restituisce i valori dell'ultima immagine HRTEM (intensità con il fascio incidente = 1) nella stessa forma di `STEM.GetImageValues`. La chiamata non riesce se l'ultimo calcolo non era un'immagine HRTEM o non è terminato |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Restituisce come testo le condizioni usate nell'ultimo calcolo STEM o HRTEM (non le impostazioni attuali): cristallo (con un identificatore della sua struttura), tensione, numero di fasci richiesto ed effettivo (non per Matrice comune), ottica, spessori e valori di defocus, orientazione del cristallo, modelli dei fattori di diffusione e di assorbimento, solutore e le impostazioni del modello diverse da quelle predefinite. La chiamata fallisce se l'ultimo calcolo era dell'altro tipo o non è terminato |

### Salva immagine

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Salva come PNG (finestra di dialogo se filename è omesso) |
| `#.SaveImageAsTif(filename)` | Salva come TIFF (finestra di dialogo se filename è omesso) |
| `#.SaveImageAsEmf(filename)` | Un nome file esplicito salva sempre in EMF; se manca, viene aggiunto `.emf`, anche dopo `.svg` o `.pdf`. Ometti il nome per scegliere EMF, SVG o PDF nella finestra di dialogo |
| `#.SaveIndividually` | In modalità seriale, salva ogni immagine separatamente (true/false) |
| `#.OverprintSymbols` | Sovrastampa cella elementare / etichette / barra di scala sulle immagini salvate (true/false) |

---

## Classe EBSD

Trova l’orientazione del cristallo corrente che spiega meglio un pattern EBSD misurato e calcola il pattern dell’orientazione corrente. L’orientazione si cerca nello stesso modo di [Orientazione da un pattern EBSD misurato](4-ai-mcp.md#ebsd-image). Lì trovi le immagini utilizzabili, il significato dei risultati e gli errori che un solo pattern non sempre rivela (fase, inclinazioni, inversione destra-sinistra).

| Funzione | Descrizione |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Restituisce le orientazioni che si adattano al pattern. Gli argomenti da `voltageKv` in poi si possono omettere. Se il cristallo, la tensione o l’inclinazione del campione sono diversi dalla chiamata precedente, viene prima calcolato il master pattern (uno o due minuti); per confrontare più fasi su molte immagini, metti quindi il ciclo sulle fasi all’esterno |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Calcola il pattern del cristallo corrente nella sua orientazione corrente e lo salva come `.tif` (valori a 32 bit), `.csv` (valori) o `.png` (per la visualizzazione; il fondo regolare viene sottratto e la scala di grigi è adattata a ogni immagine). L’orientazione è quella del cristallo rispetto al campione: non aggiungervi l’inclinazione del campione. `width` e `height` sono i numeri di pixel del rivelatore (da 32 a 2048). I valori comprendono il fondo regolare e sono in unità arbitrarie: confrontali solo tra orientazioni dello stesso cristallo calcolate con gli stessi argomenti. I pixel non raggiunti da alcun elettrone sono 0. Gli altri argomenti e il tempo per il master pattern sono quelli di `FitOrientation` |

| Argomento | Descrizione |
|----------|-------------|
| `filename` | File immagine del pattern |
| `pixelSizeInMM` | Dimensione di un pixel sul rivelatore (mm): larghezza del rivelatore ÷ larghezza dell’immagine. È maggiore per un’immagine con binning |
| `patternCenterX`, `patternCenterY` | Centro del pattern dai bordi sinistro e **superiore**, come frazione della larghezza e dell’altezza dell’immagine. Se il tuo programma EBSD conta dal basso, indica 1 − y |
| `distanceInMM` | Distanza tra campione e rivelatore (mm) |
| `voltageKv` | Tensione di accelerazione (kV, predefinito 20) |
| `sampleTiltDeg` | Inclinazione del campione (gradi, predefinito −70). La solita inclinazione di 70° verso il rivelatore è −70 |
| `detectorTiltDeg` | Inclinazione del rivelatore dall’orizzontale (gradi, predefinito 90 = verticale) |
| `flipLeftRight` | `True` se l’immagine è invertita da destra a sinistra rispetto alla vista dal rivelatore verso il campione (predefinito `False`) |
| `refineDetector` | Affina anche la posizione del rivelatore (predefinito `True`). Richiede circa dieci volte più tempo: per più immagini con la stessa geometria, affina la posizione su un’immagine e usa i valori ottenuti per le altre con `False` |
| `maskRadius`, `maskColumn`, `maskRow` | Per usare solo l’interno di un cerchio: raggio e centro (pixel; il pixel in alto a sinistra è 0, 0). Con raggio 0 (predefinito) si usa tutta l’immagine. Se il centro è omesso, è quello dell’immagine |
| `figureFilename` | File PNG per una figura con il pattern misurato e quello adattato affiancati. Dalla seconda candidata in poi si aggiunge `_2`, `_3`, … prima dell’estensione; i file di una chiamata precedente non vengono eliminati, quindi consulta `FigurePaths`. Se omesso, non si salva alcuna figura |

| Risultato | Descrizione |
|----------|-------------|
| `Status` | Esito: `"found"`, `"ambiguous"` o `"not_found"` |
| `Warning` | Codici di avviso in un’unica stringa, separati da `"; "` (vuota se non ce ne sono): `"EBSD_ORIENTATION_AMBIGUOUS"` = un’altra orientazione si adatta quasi altrettanto bene, `"EBSD_FIT_NOT_CLEAR"` = l’adattamento non è abbastanza netto, `"EBSD_DETECTOR_AT_LIMIT"` = la posizione del rivelatore ha raggiunto il limite dell’intervallo, `"IMAGE_SATURATED"` = l’immagine potrebbe essere satura |
| `PatternWidth`, `PatternHeight` | Larghezza e altezza dell’immagine (pixel) |
| `FigurePaths` | File delle figure salvate, nell’ordine di `Candidates` |
| `Candidates` | Array delle orientazioni candidate, la migliore per prima (vuoto con `"not_found"`). Ogni candidata ha i valori seguenti |
| `Rotation` | Nove elementi della matrice di rotazione (dal sistema del cristallo a quello del campione). Se li passi a `Dir.SetRotationMatrix()`, il simulatore EBSD disegna il pattern di questa orientazione, purché vi sia calcolato un master pattern del cristallo; imposta lì la stessa inclinazione del campione e le stesse condizioni del rivelatore. Nella finestra principale la normale alla superficie del campione punta allora verso l’osservatore |
| `Rmse`, `Correlation` | Scarto tra il pattern misurato e quello calcolato (in livelli di grigio dell’immagine) e loro coefficiente di correlazione |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Centro del pattern e distanza dopo l’affinamento, nella stessa forma degli argomenti |
| `DetectorX`, `DetectorY`, `DetectorZ` | Posizione del centro del rivelatore dopo l’affinamento (mm): X, Y e Z del simulatore EBSD |

La macro seguente adatta il cristallo corrente alle immagini scelte e salva i risultati e il pattern calcolato dopo ogni immagine.

```python
files = [f for f in ReciPro.File.GetFileNames() if not f.endswith("_calc.tif")]
csv = "file,status,warning,rmse,R11,R12,R13,R21,R22,R23,R31,R32,R33\n"
for f in files:
    r = ReciPro.EBSD.FitOrientation(f, pixelSizeInMM=0.05, patternCenterX=0.5, patternCenterY=0.3, distanceInMM=15)
    row = ['"%s"' % f, r.Status, r.Warning] + [""] * 10
    if len(r.Candidates) > 0:
        c = r.Candidates[0]
        ReciPro.Dir.SetRotationMatrix(*c.Rotation)
        ReciPro.EBSD.SimulatePattern(f + "_calc.tif", 0.05, c.PatternCenterX, c.PatternCenterY, c.DistanceInMM, r.PatternWidth, r.PatternHeight)
        row[3:] = [c.Rmse] + list(c.Rotation)
    csv += ",".join(str(v) for v in row) + "\n"
    ReciPro.File.SaveText(csv, files[0] + ".csv")
```

---

## Funzioni globali

| Funzione | Descrizione |
|----------|-------------|
| `ReciPro.ApiVersion` | Versione dell’API delle macro (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → rimossi `STEM.HolzLayers`, `STEM.ElasticLimit` e la scelta `"momentum"` di `STEM.TdsKernel`; aggiunti `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` e `EBSD.FitOrientation` |
| `ReciPro.Sleep(ms)` | Attendi il numero di millisecondi specificato. |

---

## Vedi anche

- [20. Macro](index.md)
- [20.2. Esempi](2-examples.md)
