# Funzioni integrate

Riferimento completo delle classi e delle funzioni disponibili nelle macro di ReciPro.

---

## Classe File

| Funzione | Descrizione |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Mostra la finestra di selezione cartella, restituisce il percorso selezionato; passando `filename` restituisce invece la cartella che lo contiene |
| `File.GetFileName()` | Mostra la finestra di selezione file, restituisce il percorso selezionato |
| `File.GetFileNames()` | Mostra la finestra di selezione multipla di file, restituisce l'elenco dei percorsi |
| `File.ReadCrystalList(filename)` | Carica un file di elenco cristalli (*.xml); omettendo `filename` si apre una finestra di dialogo |
| `File.ReadCrystal(filename)` | Carica un file di cristallo CIF/AMC; omettendo `filename` si apre una finestra di dialogo. Se il file indicato non può essere letto, la macro si arresta con un errore e il cristallo corrente resta invariato |
| `File.ExportAsCIF(filename)` | Esporta il cristallo corrente come CIF; omettendo `filename` si apre una finestra di dialogo |
| `File.ReadText(filename)` | Leggere un file di testo come UTF-8 e restituirlo come stringa; omettendo `filename` si apre una finestra di dialogo. Da abbinare a `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Salva dati di testo in un file; scrive `textData` in UTF-8 e, omettendo `filename`, apre una finestra di salvataggio |

---

## Classe Crystal

Legge il cristallo selezionato e, tramite una bozza pendente, crea e modifica cristalli.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indicizza un pattern di spot misurato: dalle distanze interplanari (Å) di due spot e dall'angolo (gradi) tra loro, con il fascio diretto come vertice, restituisce gli assi di zona candidati, il migliore per primo, come righe `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valori calcolati). Ogni candidato ha tutti gli errori entro le tolleranze; `score` li ordina. Predefiniti: 2 %, 2°, 10 risultati; `d3` (la distanza tra gli spot come distanza interplanare) è un controllo facoltativo; gli spot proibiti sono esclusi salvo con `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picchi di diffrazione da polveri del cristallo attuale, una riga per riflesso: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in gradi, intensità relative con il picco più forte = 100), per d decrescente; i riflessi con lo stesso d condividono il numero di picco. `radiation` è `'xray'` (predefinito), `'neutron'` o `'electron'`; `wavelengthInAng` 0 indica Cu Kα1 per i raggi X e 200 kV per gli elettroni (obbligatorio per i neutroni); l'intervallo è 2θ ≤ `twoThetaMaxDeg` (predefinito 120°) e d ≥ `dMinInAng` (0,8 Å predefinito per gli elettroni). Intensità cinematiche con il fattore di Lorentz-polarizzazione per i raggi X; i riflessi proibiti dal gruppo spaziale sono omessi |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Traiettorie degli elettroni con Monte Carlo (il modello della finestra delle traiettorie degli elettroni) in un campione piano e spesso con composizione e densità del cristallo corrente, a `voltageKv` (da 5 a 30 kV, predefinito 20), inclinazione `tiltDeg` (da 0 a 80°, predefinito 0) e `electrons` elettroni (da 100 a 20000, predefinito 5000). Restituisce `[profondità di penetrazione p50, p90, p95, profondità di perdita p50, p90, p95, raggio di perdita p50, p90, p95, coefficiente di retrodiffusione, suo intervallo al 95 % inferiore, superiore, energia media dei retrodiffusi (keV), portata di Kanaya–Okayama]`, lunghezze in nm. La profondità di penetrazione è il punto più profondo di ogni elettrone; il p90 della perdita è la profondità (o distanza dal punto d'ingresso) entro cui si trova il 90 % dell'energia depositata. Campionamento casuale: i valori variano leggermente. Lo stesso calcolo dello strumento MCP `electron_trajectory` |

### Creazione e modifica (bozza → Commit)

Un cristallo si costruisce in una **bozza pendente**: la si avvia, la si riempie con i setter, e `Commit()` valida tutto, costruisce il cristallo e lo applica come cristallo corrente in un solo passo (la GUI e tutti i simulatori aperti si aggiornano, come al caricamento di un file CIF). Un `Commit()` fallito riporta tutti gli errori di validazione insieme, non cambia nulla e conserva la bozza, che può quindi essere corretta e ricommittata.

| Funzione | Descrizione |
|---|---|
| `Crystal.BeginCreate(name)` | Avviare una bozza per un nuovo cristallo |
| `Crystal.BeginEdit()` | Avviare una bozza dal cristallo corrente (cella, gruppo spaziale, atomi e orientazione vengono ereditati) |
| `Crystal.LoadCifText(cifText)` | Avviare una bozza da testo CIF (il contenuto di un file .cif, non un percorso) |
| `Crystal.SetName(name)` | Rinominare la bozza |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Costanti di cella in **Å e gradi**. Ogni chiamata sostituisce l'intera cella; gli argomenti omessi sono derivati dai vincoli del gruppo spaziale (per un cristallo cubico basta `a`), e i valori espliciti che li contraddicono generano un errore |
| `Crystal.SetSpaceGroup(symbol)` | Gruppo spaziale per simbolo (HM breve/completo o Hall; spazi e `_` ignorati). Aggiungete l'impostazione (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quando il gruppo ne ha più d'una — i simboli ambigui generano un errore che elenca i candidati |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Gruppo spaziale per numero IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) sceglie tra più impostazioni |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Aggiungere un atomo dell'unità asimmetrica: simbolo dell'elemento, coordinate frazionarie, occupazione (0 < occ ≤ 1, default 1) e B isotropo in Å² (default 0). Posizioni equivalenti, lettere di Wyckoff e molteplicità sono derivate automaticamente |
| `Crystal.ClearAtoms()` | Rimuovere tutti gli atomi dalla bozza |
| `Crystal.Commit()` | Validare, costruire e applicare la bozza |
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

Dopo un `Commit()` riuscito, il `BeginEdit()` successivo parte dal cristallo **aggiornato**: le modifiche si accumulano — per scansioni in valori assoluti, leggete i valori di base prima del ciclo, come sopra. Per registrare il cristallo nell'elenco dei cristalli, chiamate `CrystalList.Add()`.

---

## Classe CrystalList

| Funzione / Proprietà | Descrizione |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Ottieni/imposta l'indice del cristallo selezionato |
| `CrystalList.SelectByName(name)` | Seleziona solo la prima corrispondenza esatta, distinguendo maiuscole e minuscole, e restituisce True. Se il nome è vuoto o assente, restituisce False senza cambiare la selezione. |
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
| `Dir.Euler(phi, theta, psi)` | Imposta l'orientazione tramite angoli di Eulero (radianti) |
| `Dir.EulerInDegree(phi, theta, psi)` | Imposta l'orientazione tramite angoli di Eulero (gradi) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias di `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Ruota attorno a un asse arbitrario (radianti) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Ruota attorno a un asse arbitrario (gradi) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Ruota attorno all'asse di zona [uvw] (radianti) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Ruota attorno all'asse di zona [uvw] (gradi) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Ruota attorno alla normale al piano (hkl) (radianti) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Ruota attorno alla normale al piano (hkl) (gradi) |
| `Dir.ProjectAlongPlane(h, k, l)` | Imposta la normale al piano perpendicolare allo schermo |
| `Dir.ProjectAlongAxis(u, v, w)` | Imposta l'asse di zona perpendicolare allo schermo |
| `Dir.GetEuler()` | Ottieni l'orientazione corrente come angoli di Eulero Z-X-Z `[phi, theta, psi]` (radianti) |
| `Dir.GetEulerInDeg()` | Ottieni l'orientazione corrente come angoli di Eulero Z-X-Z `[phi, theta, psi]` (gradi) |
| `Dir.GetRotationMatrix()` | Ottieni la matrice di rotazione corrente come array di nove elementi `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — la stessa convenzione di `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Imposta l'orientazione da nove elementi della matrice di rotazione (validati e riortonormalizzati prima dell'applicazione) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Guida per il portacampioni a doppia inclinazione: considerando l'orientazione attuale come quella alle inclinazioni `tiltX`, `tiltY` (gradi), restituisce i Tilt X e Tilt Y che portano l'asse di zona [uvw] (e, con `includeEquivalent`, i suoi assi equivalenti, inversione inclusa) lungo il fascio, come righe `[u, v, w, tiltX, tiltY, angle, reachable]` (angoli in gradi, `reachable` 1 o 0), prima i raggiungibili e i più vicini. Le impostazioni sono quelle della finestra Simulazione del portacampioni TEM: `tiltXDirection` è la direzione dello schermo verso cui un'Inclinazione X positiva sposta il fascio sul cristallo (predefinita −29°; l'asse di rotazione è a 90° da essa), `tiltYPlus` la polarità di Tilt Y, e i limiti sono ±30° per impostazione predefinita (valore indicativo) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Gli assi di zona con indici fino a `maxIndex` (1–6) raggiungibili entro i limiti di inclinazione, il più vicino per primo, nelle stesse righe di `HolderTilts` (predefinito 20 risultati) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posizione del polo del piano (i1 i2 i3) (`isPlane` True, predefinito) o della direzione [i1 i2 i3] del cristallo corrente in una proiezione stereografica centrata sulla direzione [`centerU` `centerV` `centerW`] (predefinito [001]), come `[x, y, angolo dal centro, azimut, superiore]`. x e y sono sul cerchio unitario della proiezione (destra e alto positivi), angoli in gradi, azimut antiorario da destra (NaN al centro), superiore 1 (lato dell'osservatore) o 0 (lato opposto, nella posizione speculare). Wulff (conforme) per impostazione predefinita, Schmidt (equivalente) se `schmidt` è True. L'alto è l'asse c proiettato sulla figura (l'asse b se il centro è lungo c), indipendentemente dall'orientamento della finestra principale. Lo stesso calcolo dello strumento MCP `stereonet` |

Gli angoli di Eulero non sono unici nelle posizioni di blocco cardanico (θ = 0 o 180°): `GetEuler()` dopo `Euler()` riproduce lo stesso assetto, ma non necessariamente gli stessi numeri. Per salvare e ripristinare esattamente l'orientazione, usa `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convenzione completa è descritta in [4. Geometria di rotazione](../4-rotation-geometry.md).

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
| `CameraLength2` | double | Lunghezza di camera (mm) |
| `ExcitationError` | double | Raggio degli spot (nm⁻¹): in modalità cinematica/di eccitazione, `SpotInfo()` esporta le riflessioni con \|Sg\| entro questo valore |
| `SkipRendering` | bool | Efficace solo in modalità dinamica (`Calc_Dynamical()`): il calcolo a onde di Bloch viene comunque eseguito (quindi `SpotInfo()` resta valido), ma non viene disegnato alcuno spot — le immagini salvate nel frattempo non contengono spot. Nessun effetto in modalità cinematica/di eccitazione |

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
| `Foot(x, y)` | Posizione (mm) del piede della perpendicolare dal campione al rivelatore, misurata dal centro dell'immagine; il centro dell'immagine stesso si trova alle coordinate del rivelatore (−x, −y). `Foot(0, 0)` porta il piede al centro dell'immagine |

### Inclinazione del portacampioni e CBED

| Funzione | Descrizione |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Imposta le inclinazioni assolute X e Y in gradi e restituisce la coppia applicata. Direzione e polarità come in Dir.HolderTilts. Con `linkOnly=True` associa l’orientazione corrente a tali valori senza ruotare il cristallo. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Stessa operazione con tutti gli angoli in radianti. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Imposta il semiangolo di convergenza e il passo (mrad), lo spessore iniziale (nm) e il numero di fasci. Senza endNm si usa un solo spessore. Per una serie, stepNm deve dividere esattamente l’intervallo. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Apre la finestra di diffrazione elettronica e attende il calcolo CBED. Restituisce il numero di spessori e mostra il primo. |
| `SelectCBEDThickness(index)` | Mostra lo spessore all’indice indicato (da 0) e ne restituisce il valore in nm. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixel lungo il diametro del disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Output

| Funzione | Descrizione |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. Salva il diffrattogramma con le sovrapposizioni e i colori visualizzati. Senza nome file si apre una finestra di dialogo. |
| `SaveAsEmf(filename)` | EMF. Salva il diffrattogramma con le sovrapposizioni e i colori visualizzati. Se il nome file termina con `.svg` o `.pdf`, salva in SVG o PDF. Senza nome file si apre una finestra di dialogo. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Salva il pattern corrente come PNG; omettendo `filename` si apre una finestra di dialogo |
| `SpotInfo()` | Ottieni i dati degli spot come stringa CSV. Nella SAED dinamica, φ è l’ampiezza complessa alla superficie di uscita. Nella PED, `φ_re` è la radice quadrata dell’intensità mediata sulle orientazioni e `φ_im` è zero. |

Questo esempio salva un’immagine TIFF del cristallo corrente per ciascuno spessore di 10, 20 e 30 nm.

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

Pilota [Spot ID v2](../11-spot-id-v2.md) da una macro: caricare un'immagine o un elenco di spot, rilevare gli spot, cercare le orientazioni e rileggere i candidati, senza toccare la finestra. `FindSpots()` e `Identify()` tornano solo a lavoro concluso, quindi si possono concatenare direttamente.

### Controllo della finestra

`SpotID.Open()` / `SpotID.Close()`

### Sorgente dell'onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Flusso di lavoro

| Funzione | Descrizione |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Caricare un file come fa **File > Load**: un `.csv` viene letto come elenco di spot (occorre aver caricato prima un'immagine), qualsiasi altra estensione come immagine di figura di diffrazione (dm3, dm4, mrc, ipa, tif e altri formati supportati). Omettendo `filename` si apre una finestra di selezione |
| `SpotID.FindSpots()` | Rilevare gli spot nell'immagine caricata e adattarli, come fa il pulsante **Rileva & adatta spot** <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Cercare le orientazioni che spiegano gli spot rilevati, come fa il pulsante **Identifica spot**, e restituire il numero di candidati. I cristalli provati sono quelli selezionati nell'elenco cristalli della finestra principale. Restituisce 0 senza cercare quando non è caricata alcuna immagine, sono registrati meno di due spot o non è selezionato alcun cristallo |
| `SpotID.CandidateList()` | Restituire l'elenco delle orientazioni candidate come testo CSV |
| `SpotID.SpotList()` | Restituire gli spot osservati come testo CSV, con le stesse colonne del pulsante **Salva** di **Informazioni spot**. Insieme a `File.SaveText()` produce un file che `LoadFile()` sa rileggere |

`CandidateList()` fornisce, per ciascun candidato: nome del cristallo, gli angoli di Eulero Z-X-Z (gradi), i nove elementi R11–R33 della matrice di rotazione (dal riferimento del cristallo a quello del laboratorio, applicata a vettori colonna), il residuo quadratico medio (nm⁻²) e l'assegnazione degli spot osservati agli indici *hkl*. I candidati sono ordinati per numero di spot assegnati (decrescente) e poi per residuo (crescente). I numeri sono scritti in invariant culture, quindi il separatore decimale è sempre il punto.

### Proprietà

| Proprietà | Tipo | Descrizione |
|-----------|------|-------------|
| `Energy` | double | Energia del fascio (keV per raggi X ed elettroni, meV per neutroni) |
| `CameraLength` | double | Lunghezza di camera (mm) |
| `PixelSizeInMM` | double | Dimensione del pixel (mm). Scriverla porta l'unità della dimensione del pixel a mm; leggerla restituisce il valore convertito in mm senza cambiare l'unità <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Dimensione del pixel (nm⁻¹). Scriverla porta l'unità a nm⁻¹; leggerla restituisce il valore convertito in nm⁻¹ senza cambiare l'unità |
| `MaxNumberOfSpots` | int | Numero massimo di spot che `FindSpots()` può rilevare |
| `NearestNeighbor` | int | Distanza minima consentita tra spot rilevati (pixel) |
| `FittingRange` | double | Raggio della regione attorno a ogni spot usata per il fit del picco (pixel) |
| `AcceptableError` | double | Tolleranza della differenza relativa di distanza *d* nell'associare spot e riflessi (%) |
| `IgnoreProhibitedReflections` | bool | Ignorare i riflessi cinematicamente proibiti, che possono comunque comparire per diffrazione multipla. Sempre `true` per i raggi X e i neutroni; un valore impostato in quel caso ha effetto quando la sorgente torna agli elettroni <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Cercare più grani; `False` significa grano singolo |
| `MaxNumberOfGrains` | int | Numero massimo di orientazioni di grano cercate quando `MultiGrain` è `True` |
| `NumberOfDetectedSpots` | int | Numero di spot rilevati (sola lettura) |
| `NumberOfCandidates` | int | Numero di candidati trovati dall'ultimo `Identify()` (sola lettura) |

---

## Classe StructureViewer

Pilota il visualizzatore di struttura da una macro. `SaveImage()` ed `Export3DModel()` aprono prima la finestra se necessario, perché il modello 3D viene costruito quando la finestra è mostrata.

| Funzione | Descrizione |
|---|---|
| `StructureViewer.Open()` | Aprire la finestra del visualizzatore di struttura |
| `StructureViewer.Close()` | Chiudere la finestra del visualizzatore di struttura |
| `StructureViewer.SaveImage(filename)` | Salvare la vista principale renderizzata come PNG, alla dimensione in pixel del campo **Dimensione (L×A)**; omettendo `filename` si apre una finestra di dialogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Esporta la struttura visualizzata come modello 3D, come il comando **Export 3D model (3MF/STL/GLB)...** del menu File. L'estensione decide il formato (`.stl` monocolore / `.3mf` colorato per elemento / `.glb` per la visualizzazione a schermo). Il formato GLB conserva l'orientazione attuale e ignora l'ispessimento dei legami. Solo `filename` è obbligatorio. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. La macro usa i valori di stampa. Per ottenere quelli della finestra GLB, specifica `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Con `fixedScaleInMMperNm` > 0 si costruiscono più modelli alla stessa scala. `filename` deve terminare con `.stl`, `.3mf` o `.glb` (non si apre alcuna finestra di dialogo); restituisce una stringa informativa con il numero di triangoli e le dimensioni del modello esportato |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classi HRTEM / STEM / Potential

Queste tre classi di simulazione delle immagini condividono molti membri. Per evitare ripetizioni, le tabelle seguenti usano dei segnaposto:

- **`#`** : comune a **HRTEM**, **STEM** e **Potential**. Sostituisci `#` con `HRTEM`, `STEM` o `Potential` (ad es. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : comune solo a **HRTEM** e **STEM**. Sostituisci `$` con `HRTEM` o `STEM`.
- I membri scritti con un nome di classe esplicito (`STEM.…` / `HRTEM.…`) appartengono solo a quella classe. La classe **Potential** non aggiunge membri propri; usa solo i membri `#`.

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
| `#.NumberOfDiffractedWaves` | Numero richiesto di onde diffratte (di Bloch) |
| `#.ImageWidth` / `#.ImageHeight` | Dimensione dell'immagine (pixel) |
| `#.ImageSize(width, height)` | Imposta la dimensione dell'immagine (pixel) |
| `#.ImageResolution` | Risoluzione dell'immagine (nm/pixel) |
| `STEM.AngularResolution` | Risoluzione angolare del fascio convergente (mrad). Il valore deve essere positivo e minore di `STEM.ConvergenceAngle`. |
| `STEM.SliceThickness` | Spessore della fetta per il calcolo TDS (nm); usato solo dal metodo Per direzione |
| `STEM.Method` | Metodo di calcolo: `"auto"` (predefinito; `"shared_matrix"` quando è possibile, altrimenti `"per_direction"`), `"shared_matrix"` (Matrice comune) o `"per_direction"` (Per direzione). Vedere [Metodi di calcolo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Impostarlo per primo: riporta `TdsKernel` e `HolzBothSides` ai valori predefiniti quando il metodo non può usarli (sempre con `"auto"`) |
| `STEM.HolzLayers` | Metodo Matrice comune: numero di zone di Laue di ordine superiore incluse su ciascun lato della zona di ordine zero, 0–8. Il valore −1 (predefinito) attiva la selezione automatica |
| `STEM.ElasticLimit` | Con Matrice comune, angolo massimo di diffusione elastica (mrad), dal semiangolo di convergenza a 523. Con 0 (valore predefinito) ReciPro sceglie automaticamente il limite e lo aumenta se si calcolano anche le mappe EDX |
| `STEM.HolzBothSides` | Solo per il metodo Per direzione. Include nella base di fasci le zone di Laue di ordine superiore su entrambi i lati dello strato zero (true/false; predefinito true). I fasci candidati sono chiusi rispetto a g → −g e ogni coppia (g, −g) è ordinata secondo la somma dell’importanza stimata dei suoi due fasci; questo ordinamento fissa il numero di fasci in ogni strato di Laue, fino a circa il numero richiesto. A parità di numero di fasci, il calcolo può richiedere più tempo che con la base su un solo lato. false = base su un solo lato (soprattutto il lato della sfera di Ewald), che nelle prove dava un TDS troppo basso di qualche percento anche con molti fasci. Non salvato |
| `STEM.TdsKernel` | Nucleo del rivelatore del calcolo TDS: `"default"` (`"momentum"` con Matrice comune, `"local"` con Per direzione), `"momentum"` (solo Matrice comune; usa gli impulsi individuali delle due onde che interferiscono), `"local"` (approssimazione locale; può dare un'intensità diffusa negativa in un rivelatore in campo chiaro stretto) o `"midpoint"` (solo Per direzione, sperimentale; l’anello del rivelatore è spostato dell’impulso medio di ogni coppia di fasci). Con parametri di spostamento anisotropi, `"momentum"` usa sempre i tensori di spostamento, `"local"` segue l'opzione **Usa il tensore di spostamento completo per l'assorbimento** e `"midpoint"` usa il valore B lungo ogni riflessione. Non salvato |
| `STEM.Threads` | Numero massimo di thread del calcolo STEM (con il valore predefinito 0 il limite superiore è il numero di processori logici disponibili). Un valore positivo limita il lavoro in parallelo, ad esempio quando altri programmi pesanti girano contemporaneamente; il calcolo richiede più tempo, ma l’immagine non cambia (a meno degli errori di arrotondamento). Non salvato |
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
| `STEM.EdxEnabled` | Attiva le mappe EDX delle lacune create in ciascun livello interno. Per calcolare anche le mappe dei fotoni X caratteristici, seleziona **Serie di righe (Kα, Lα…)** nella finestra STEM. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Restituisce i valori grezzi del segnale STEM visualizzato (Both, Elastic, TDS o la mappa EDX selezionata) dell’ultimo calcolo in un array monodimensionale `double[]` ordinato per righe (larghezza × altezza elementi, riga 0 in alto), prima della normalizzazione e della sfocatura della visualizzazione. I segnali Both, Elastic e TDS esprimono la frazione di elettroni incidenti che raggiunge il rivelatore. `thicknessIndex` e `defocusIndex` (da 0) seguono l’ordine delle immagini seriali; ometterli per un’immagine singola |
| `STEM.BasisSummary()` | Restituisce un riepilogo della base di fasci dell’ultimo calcolo STEM (l’immagine letta da `STEM.GetImageValues`): numero di fasci (e numero richiesto), asse di zona e sua deviazione dal fascio incidente, fasci di ogni strato l della zona di Laue con il loro intervallo nel piano, fasci elastici centrati nell’anello del rivelatore, anello HOLZ più basso nel rivelatore con il numero di fasci della sua banda nella base, e opzioni usate. Per Matrice comune: il numero di direzioni di incidenza, il numero e la dimensione delle matrici risolte, il limite di diffusione elastica, le zone di Laue, l'anello della prima zona di Laue e il nucleo TDS |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Restituisce i valori grezzi dell'ultima immagine HRTEM in un array monodimensionale `double[]` ordinato per righe (larghezza × altezza elementi, riga 0 in alto), prima della normalizzazione di visualizzazione e della sfocatura: l'intensità con il fascio incidente = 1. `thicknessIndex` e `defocusIndex` (da 0) seguono l'ordine della serie di immagini; omettili per un'immagine singola; è l'ultima immagine HRTEM calcolata nel simulatore di immagini, e la chiamata non riesce se l'ultimo calcolo non era un'immagine HRTEM o non è terminato |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Restituisce come testo in inglese le condizioni dell'ultimo calcolo STEM o HRTEM: cristallo (con un identificatore della sua struttura), tensione, numero di fasci richiesto ed effettivo (per Matrice comune, il massimo numero di fasci in una matrice), ottica, spessori e valori di defocus, orientazione del cristallo, modelli dei fattori di diffusione e di assorbimento, solutore e le impostazioni del modello diverse da quelle predefinite. Sono le condizioni usate in quel calcolo, non quelle attuali; la chiamata fallisce se l'ultimo calcolo era dell'altro tipo o non è terminato. |

### Salva immagine

| Proprietà / Funzione | Descrizione |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Salva come PNG (finestra di dialogo se filename è omesso) |
| `#.SaveImageAsTif(filename)` | Salva come TIFF (finestra di dialogo se filename è omesso) |
| `#.SaveImageAsEmf(filename)` | Se specifichi il nome, salva in EMF. Aggiunge `.emf` se manca, anche dopo `.svg` o `.pdf`. Ometti il nome per scegliere EMF, SVG o PDF nella finestra di dialogo. |
| `#.SaveIndividually` | In modalità seriale, salva ogni immagine separatamente (true/false) |
| `#.OverprintSymbols` | Sovrastampa cella elementare / etichette / barra di scala sulle immagini salvate (true/false) |

---

## Funzioni globali

| Funzione | Descrizione |
|----------|-------------|
| `ReciPro.ApiVersion` | Versione dell’API delle macro (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | Attendi il numero di millisecondi specificato. Si richiama come `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## Vedi anche

- [20. Macro](index.md)
- [20.2. Esempi](2-examples.md)
