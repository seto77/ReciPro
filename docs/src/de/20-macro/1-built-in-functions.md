# Integrierte Funktionen

Vollständige Referenz der in ReciPro-Makros verfügbaren Klassen und Funktionen.

---

## File-Klasse

Ohne `filename` öffnet sich ein Dialog.

| Funktion | Beschreibung |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Ordnerauswahldialog anzeigen, gewählten Pfad zurückgeben; mit `filename` wird stattdessen der Ordner zurückgegeben, der diese Datei enthält |
| `File.GetFileName()` | Dateiauswahldialog anzeigen, gewählten Pfad zurückgeben |
| `File.GetFileNames()` | Mehrfachdateiauswahldialog anzeigen, Liste der Pfade zurückgeben |
| `File.ReadCrystalList(filename)` | Eine Kristalllistendatei (*.xml) laden |
| `File.ReadCrystal(filename)` | Eine CIF-/AMC-Kristalldatei laden. Kann die angegebene Datei nicht gelesen werden, bricht das Makro mit einem Fehler ab |
| `File.ExportAsCIF(filename)` | Den aktuellen Kristall als CIF exportieren |
| `File.ReadText(filename)` | Textdatei als UTF-8 lesen und als Zeichenkette zurückgeben |
| `File.SaveText(textData, filename)` | `textData` in eine Datei speichern (UTF-8) |

---

## Crystal-Klasse

Liest den aktuell gewählten Kristall und erzeugt bzw. bearbeitet Kristalle.

### Lesen

| Eigenschaft / Funktion | Beschreibung |
|---|---|
| `Crystal.Name` | Kristallname |
| `Crystal.ChemicalFormula` | Chemische Formel |
| `Crystal.Density` | Dichte (g/cm³) |
| `Crystal.GetCellInAng()` | Zellkonstanten als `[a, b, c, alpha, beta, gamma]` (Å, Grad) |
| `Crystal.SpaceGroupName` | Hermann-Mauguin-Symbol der Raumgruppe, ggf. mit Einstellungssuffix (`:2`, `:H`, …) |
| `Crystal.SpaceGroupNumber` | Raumgruppennummer der International Tables (1–230) |
| `Crystal.HasPending` | Ob ein Entwurf offen ist |
| `Crystal.GetDSpacingInAng(h, k, l)` | Netzebenenabstand von (hkl) in Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Winkel zwischen den Normalen zweier Ebenen (Grad; 180 = antiparallel) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Winkel zwischen zwei Richtungen (Grad) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Winkel zwischen einer Ebenennormalen und einer Richtung (Grad; 90 = die Richtung liegt in der Ebene) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Zonenachse `[u, v, w]` zweier Ebenen (kleinste ganze Zahlen; `[0, 0, 0]`, wenn parallel) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Ebene `[h, k, l]`, die zwei Richtungen enthält |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Äquivalente Ebenen / Richtungen der Laue-Klasse; ihre Anzahl ist die Multiplizität |
| `Crystal.GetExtinctionRule(h, k, l)` | Die Auslöschungsregel, die (hkl) verbietet, oder `''`, wenn erlaubt |
| `Crystal.GetStructureFactor(h, k, l, source)` | Kinematischer Strukturfaktor `[Betrag, Phase (Grad)]` mit Auslenkungsparametern; `source` = `'electron'` (Å, Standard) oder `'xray'` (Elektronen) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indiziert ein gemessenes Reflexmuster: Aus den Netzebenenabständen (Å) zweier Reflexe und dem Winkel (Grad) zwischen ihnen, mit dem Primärstrahl als Scheitel, werden die möglichen Zonenachsen innerhalb der Toleranzen, der beste `score` zuerst, als Zeilen `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` zurückgegeben (berechnete Werte). Standard: 2 %, 2°, 10 Ergebnisse; `d3` (der Abstand zwischen den Reflexen als Netzebenenabstand) ist eine optionale Prüfung; verbotene Reflexe werden ohne `includeForbidden` ausgeschlossen |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Pulverbeugungspeaks, eine Zeile je Reflex: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in Grad, stärkster Peak = 100), nach abnehmendem d geordnet; Reflexe mit gleichem d teilen die Peaknummer. `radiation` ist `'xray'` (Standard), `'neutron'` oder `'electron'`; `wavelengthInAng` 0 bedeutet Cu Kα1 für Röntgenstrahlen und 200 kV für Elektronen (für Neutronen erforderlich); der Bereich ist 2θ ≤ `twoThetaMaxDeg` (Standard 120°) und d ≥ `dMinInAng` (Standard 0,8 Å für Elektronen). Kinematische Intensitäten; für Röntgenstrahlen mit dem Lorentz-Polarisationsfaktor und, wenn `anomalousDispersion` `True` ist (Standard), f′ und f″; durch die Raumgruppe verbotene Reflexe entfallen |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Monte-Carlo-Elektronenbahnen (Modell des Fensters für Elektronenbahnen) in einer ebenen, dicken Probe mit Zusammensetzung und Dichte des aktuellen Kristalls, bei `voltageKv` (5 bis 30 kV, Standard 20), Kippung `tiltDeg` (0 bis 80°, Standard 0) und `electrons` Elektronen (100 bis 20000, Standard 5000). Gibt `[Eindringtiefe p50, p90, p95, Verlusttiefe p50, p90, p95, Verlustradius p50, p90, p95, Rückstreukoeffizient, dessen 95-%-Intervall unten, oben, mittlere Energie der Rückstreuelektronen (keV), Kanaya–Okayama-Reichweite]` zurück (Längen in nm, p50 usw. sind Perzentile). Die Eindringtiefe ist der tiefste Punkt jedes Elektrons; p90 des Energieverlusts ist die Tiefe (bzw. der Abstand vom Eintrittspunkt), innerhalb derer 90 % der in der Probe deponierten Energie liegen. Die Werte schwanken von Lauf zu Lauf leicht |
| `Crystal.GetAtoms()` | Atome des aktuellen Kristalls als Array von Objekten in der Reihenfolge der Atomliste, mit `Label`, `Element`, `X`, `Y`, `Z` (Bruchkoordinaten), `Occ` (Besetzung), `BIso` (B in Å²; bei anisotropen Atomen der äquivalente Wert; 0 = nicht angegeben), `UAniso` (`[U11, U22, U33, U12, U13, U23]` in Å²; `None` bei isotropen Atomen), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` und `EquivalentPositions` (alle äquivalenten Lagen `[x, y, z]` in der Elementarzelle). B = 8π²U. Ist B nicht angegeben, verwenden die Berechnungen von EBSD und dynamischen Kikuchi-Linien 0,5 Å², die übrigen 0 |

### Erzeugen und Bearbeiten (Entwurf → Commit)

Starten Sie einen **schwebenden Entwurf**, füllen Sie ihn mit den Settern und rufen Sie `Commit()` auf: Es validiert alles und übernimmt den Entwurf als aktuellen Kristall (Hauptfenster und alle offenen Simulatoren aktualisieren sich). Ein fehlgeschlagenes `Commit()` meldet alle Validierungsfehler gesammelt, ändert nichts und behält den Entwurf, sodass er korrigiert und erneut committet werden kann.

| Funktion | Beschreibung |
|---|---|
| `Crystal.BeginCreate(name)` | Entwurf für einen neuen Kristall starten |
| `Crystal.BeginEdit()` | Entwurf vom aktuellen Kristall starten (Zelle, Raumgruppe, Atome und Orientierung werden übernommen) |
| `Crystal.LoadCifText(cifText)` | Entwurf aus CIF-Text starten (der Inhalt einer .cif-Datei, kein Pfad) |
| `Crystal.SetName(name)` | Entwurf umbenennen |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Zellkonstanten in **Å und Grad**. Ausgelassene Argumente behalten nicht ihre bisherigen Werte, sondern werden aus den Raumgruppen-Constraints abgeleitet (für kubische Kristalle genügt `a`); explizite Werte, die ihnen widersprechen, lösen einen Fehler aus |
| `Crystal.SetSpaceGroup(symbol)` | Raumgruppe per Symbol (HM kurz/voll oder Hall; Leerzeichen und `_` werden ignoriert). Bei mehreren Einstellungen die Einstellung anhängen (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) — mehrdeutige Symbole lösen einen Fehler mit Kandidatenliste aus |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Raumgruppe per IT-Nummer (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) wählt unter mehreren Einstellungen |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Atom der asymmetrischen Einheit hinzufügen: Elementsymbol, Bruchkoordinaten, Besetzung (0 < occ ≤ 1, Standard 1) und isotropes B in Å² (Standard 0). Äquivalente Lagen, Wyckoff-Buchstaben und Multiplizitäten werden automatisch abgeleitet |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Ein Atom des Entwurfs ändern. `index` ist seine Nummer (ab 0) in `GetAtoms()` direkt nach `BeginEdit()`; mit `AddAtom` hinzugefügte Atome folgen danach. Nur die angegebenen Argumente werden geändert; Einheiten und Bereiche sind die von `AddAtom`. Mit `bIso` wird das Atom isotrop. Andere Atome auf demselben Platz bleiben unverändert; passen Sie sie mit an, damit die Summe der Besetzungen höchstens 1 beträgt. Rufen Sie bei einem Entwurf aus `LoadCifText` zuerst `Commit()` und `BeginEdit()` auf |
| `Crystal.ClearAtoms()` | Alle Atome aus dem Entwurf entfernen |
| `Crystal.Commit()` | Entwurf validieren und als aktuellen Kristall übernehmen |
| `Crystal.Cancel()` | Entwurf verwerfen |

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

Das nächste `BeginEdit()` startet vom **aktualisierten** Kristall — Änderungen akkumulieren sich; für absolute Scans die Basiswerte wie oben vor der Schleife lesen. Um den committeten Kristall in die Kristallliste einzutragen, `CrystalList.Add()` aufrufen. Wenn Sie `CrystalList.SelectedIndex` erneut setzen, kehren Sie zum Kristall in der Liste zurück.

---

## CrystalList-Klasse

| Funktion / Eigenschaft | Beschreibung |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Index des gewählten Kristalls abrufen/setzen |
| `CrystalList.SelectByName(name)` | Nur den ersten exakten Treffer auswählen (Groß- und Kleinschreibung wird beachtet, Leerzeichen am Anfang und am Ende nicht) und True zurückgeben. Bei leerem Namen oder ohne Treffer ist das Ergebnis False und die Auswahl bleibt unverändert |
| `CrystalList.Count` | Anzahl der Kristalle in der Liste |
| `CrystalList.Add()` | Aktuellen Kristall an die Liste anhängen |
| `CrystalList.Replace()` | Gewählten Kristall ersetzen |
| `CrystalList.Delete()` | Gewählten Kristall löschen |
| `CrystalList.ClearAll()` | Alle Kristalle leeren |
| `CrystalList.MoveUp()` | Gewählten Kristall nach oben verschieben |
| `CrystalList.MoveDown()` | Gewählten Kristall nach unten verschieben |

---

## Dir-Klasse

| Funktion | Beschreibung |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Orientierung über Euler-Winkel festlegen (Bogenmaß / Grad). `Dir.EulerInDegree` ist dasselbe wie `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Um eine beliebige Achse drehen (Bogenmaß / Grad) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Um die Zonenachse [uvw] drehen (Bogenmaß / Grad) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Um die Ebenennormale (hkl) drehen (Bogenmaß / Grad) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Ebenennormale senkrecht zum Bildschirm setzen (zum Betrachter gerichtet). `upAxis`: die Richtung `[u, v, w]` in dieser Ebene, die auf dem Bildschirm nach oben zeigt. Ohne Angabe wird die im Hauptfenster angezeigte Achse verwendet, wenn sie in der Ebene liegt, sonst eine automatisch gewählte. Geben Sie für eine EBSD-Probe die Oberfläche als Ebene und die Richtung des Gefälles als `upAxis` an |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Zonenachse senkrecht zum Bildschirm setzen. `upPlaneNormal`: die Ebene `[h, k, l]`, deren Normale auf dem Bildschirm nach oben zeigt. Ohne Angabe wird die im Hauptfenster angezeigte Ebene verwendet, wenn sie die Achse enthält, sonst eine automatisch gewählte |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Aktuelle Orientierung als Z-X-Z-Eulerwinkel `[phi, theta, psi]` (Bogenmaß / Grad) abrufen |
| `Dir.GetRotationMatrix()` | Aktuelle Rotationsmatrix als neunelementiges Array `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` abrufen — dieselbe Konvention wie `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Orientierung aus neun Matrixelementen setzen (vor der Anwendung geprüft und reorthonormalisiert) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Berechnet die Werte von Kippung X und Kippung Y, bei denen die Zonenachse [uvw] in Strahlrichtung liegt. Als Ausgangspunkt dient die aktuelle Orientierung bei den Kippwinkeln `tiltX` und `tiltY` (Grad) eines Doppelkipphalters. Mit `includeEquivalent` werden auch die äquivalenten Achsen einschließlich der Gegenrichtung berücksichtigt. Jede Zeile hat die Form `[u, v, w, tiltX, tiltY, angle, reachable]` (Winkel in Grad, `reachable` gleich 1 oder 0). Erreichbare Achsen stehen vor nicht erreichbaren, jeweils nach zunehmendem Winkelabstand geordnet. Die Einstellungen entsprechen denen im Fenster TEM-Halter-Simulation. `tiltXDirection` gibt die Richtung auf dem Bildschirm an, in die sich der Strahl bei zunehmender Kippung X über den Kristall bewegt (Standard −29°, die Drehachse steht dazu im Winkel von 90°). `tiltYPlus` legt das Vorzeichen der Kippung Y fest. Als Richtwert für die Kippgrenzen sind ±30° voreingestellt. |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Die innerhalb der Kippgrenzen erreichbaren Zonenachsen mit Indizes bis `maxIndex` (1–6), die nächste zuerst, in denselben Zeilen wie `HolderTilts` (Standard 20 Ergebnisse) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Lage des Pols der Ebene (i1 i2 i3) (`isPlane` True, Standard) oder der Richtung [i1 i2 i3] des aktuellen Kristalls in einer stereographischen Projektion mit dem Zentrum [`centerU` `centerV` `centerW`] (Standard [001]), als `[x, y, Winkel zum Zentrum, Azimut, obere Halbkugel]`. x und y beziehen sich auf den Einheitskreis der Projektion (rechts und oben positiv), Winkel in Grad, Azimut gegen den Uhrzeigersinn von rechts (NaN im Zentrum), obere Halbkugel 1 (Betrachterseite) oder 0 (abgewandt, an der Spiegelposition). Standard Wulff (winkeltreu), Schmidt (flächentreu), wenn `schmidt` True ist. Oben ist die auf das Bild projizierte c-Achse (b-Achse, wenn das Zentrum entlang c liegt), unabhängig von der Orientierung im Hauptfenster |

Eulerwinkel sind bei θ = 0 oder 180° nicht eindeutig: `GetEuler()` kann für dieselbe Orientierung andere Zahlen liefern als die an `Euler()` übergebenen. Zum exakten Speichern und Wiederherstellen der Orientierung `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` verwenden. Die vollständige Konvention ist in [4. Rotationsgeometrie](../4-rotation-geometry.md) beschrieben.

---

## DifSim-Klasse

### Fenstersteuerung

`DifSim.Open()` / `DifSim.Close()`

### Wellenquelle

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Eigenschaften

| Eigenschaft | Typ | Beschreibung |
|----------|------|-------------|
| `Energy` | double | Energie (keV für Röntgen und Elektronen, meV für Neutronen) |
| `Wavelength` | double | Wellenlänge (nm) |
| `Thickness` | double | Probendicke (nm) |
| `NumberOfDiffractedWaves` | int | Anzahl der Bloch-Wellen |
| `PrecessionAngle` | double | Halber Öffnungswinkel des Präzessionskegels im Modus Präzession (Elektron) (mrad) |
| `PrecessionSteps` | int | Anzahl der Strahlrichtungen auf dem Präzessionskegel. 0 = automatisch (Standard), aus Präzessionswinkel und Dicke bestimmt |
| `CameraLength2` | double | Kameralänge (mm) |
| `ExcitationError` | double | Reflexradius (nm⁻¹): im kinematischen/Anregungsmodus exportiert `SpotInfo()` die Reflexe mit \|Sg\| innerhalb dieses Wertes |
| `SkipRendering` | bool | Wirkt nur im dynamischen Modus (`Calc_Dynamical()`): Die Rechnung läuft weiterhin (`SpotInfo()` ist gültig), aber die Reflexe werden nicht auf dem Bildschirm gezeichnet. Gespeicherte Bilder enthalten sie |

### Strahlmodus

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Berechnungsmodus

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Bildeinstellungen

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `ImageResolutionInMM` | Auflösung (mm/Pixel) |
| `ImageResolutionInNMinv` | Auflösung (nm⁻¹/Pixel) |
| `ImageWidth` / `ImageHeight` | Bildgröße (Pixel) |
| `ImageSize(w, h)` | Bildgröße festlegen |

### Detektor

| Eigenschaft | Beschreibung |
|----------|-------------|
| `Tau` / `TauInDeg` | Detektor-Kippwinkel τ (rad / Grad) |
| `Phi` / `PhiInDeg` | Detektor-Rotationsachse φ (rad / Grad) |
| `Foot(x, y)` | Position (mm) des Fußpunkts des Lots von der Probe auf den Detektor, gemessen von der Bildmitte; die Bildmitte selbst liegt bei den Detektorkoordinaten (−x, −y). Schaltet **Fest** aus |

### Halterneigung und CBED

| Funktion | Beschreibung |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Stellt die absoluten Neigungswinkel X und Y in Grad ein und gibt das angewandte Wertepaar zurück. Richtung und Polarität wie bei Dir.HolderTilts. Mit `linkOnly=True` wird die aktuelle Orientierung diesen Werten ohne Drehung zugeordnet. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Dasselbe, mit allen Winkeln im Bogenmaß. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Konvergenzhalbwinkel und Schrittweite (mrad), erste Dicke (nm) und Strahlzahl einstellen. Ohne endNm gilt eine Dicke. Für eine Serie muss stepNm den Bereich gleichmäßig teilen. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Öffnet die Elektronenbeugung und wartet auf die CBED-Berechnung. Gibt die Anzahl der Dicken zurück und zeigt die erste an |
| `SelectCBEDThickness(index)` | Zeigt die Dicke am angegebenen Index (ab 0) an und gibt sie in nm zurück |
| `CBEDDiskInfo()` | Gibt die mittlere und die maximale Intensität jeder Scheibe bei jeder Dicke als CSV-Text zurück, dazu die Indizes, `d(nm)` (`Infinity` beim Primärstrahl) und die Komponenten von **g**. `ThicknessIndex` ist die Nummer für `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Anzahl n der Pixel über den Scheibendurchmesser (2 × `convergenceMrad` / `angularStepMrad`, aufgerundet) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Gibt die Intensitäten einer Scheibe als Array von n × n Werten zurück, zeilenweise von oben und von links nach rechts: `values[row * n + column]`. Pixel außerhalb des Kreises sind NaN. In sin θ beträgt der Pixelabstand 2 sin α/(n − 1) (α: Konvergenzhalbwinkel), und der Mittelpunkt liegt bei (n − 1)/2; die äußersten Pixel liegen daher etwas außerhalb von α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixel über den Scheibendurchmesser 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

Die letzten drei geben die Ergebnisse von `SimulateCBED()` zurück; rufen Sie sie auf, solange das CBED-Fenster geöffnet ist. Die Intensitäten gelten für eine einfallende Welle der Intensität 1 in jeder Richtung, bevor überlappende Scheiben addiert werden. Bei LACBED ist nur die 000-Scheibe verfügbar. Rufen Sie `Source_Electron()` auf, bevor Sie `Energy` setzen. Die Einstellung **Korrektur schwacher Strahlen** im CBED-Fenster gilt auch für Makros.

Das folgende Makro ersetzt einen Teil des Mg auf dem M1-Platz von Forsterit durch Fe und speichert die Intensitäten der Scheiben für jede Zusammensetzung.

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

### Ausgabe

Ohne `filename` öffnet sich ein Dialog.

| Funktion | Beschreibung |
|----------|-------------|
| `SaveAsTif(filename)` | Die angezeigten Farben und Überlagerungen als TIFF-Bild speichern |
| `SaveAsEmf(filename)` | Das angezeigte Muster mit Überlagerungen als Enhanced Metafile speichern (SVG bzw. PDF, wenn der Dateiname auf `.svg` oder `.pdf` endet) |
| `SaveAsPng(filename)` | Aktuelles Muster als PNG speichern |
| `RunInfo()` | Gibt die Bedingungen des aktuellen Musters als englischen Text zurück: Kristall, Spannung oder Wellenlänge, Dicke, Anzahl der Strahlen, Kristallorientierung, Modelle und Detektorgeometrie. `SaveAsPng` und `SaveAsTif` speichern dieselben Bedingungen in der Datei. Im CBED-Modus sind es die Bedingungen der berechneten Scheiben |
| `SpotInfo()` | Reflexdaten als CSV-String abrufen. Bei dynamischer SAED ist φ die komplexe Amplitude an der Austrittsfläche. Bei PED ist `φ_re` die Quadratwurzel der über die Orientierungen gemittelten Intensität und `φ_im` ist null |

Beispiel: für den aktuellen Kristall TIFF-Bilder bei 10, 20 und 30 nm speichern.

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

## SpotID-Klasse

Steuert [Spot ID v2](../11-spot-id-v2.md) aus einem Makro heraus, ohne das Fenster anzufassen. `FindSpots()` und `Identify()` kehren erst zurück, wenn die Arbeit erledigt ist.

### Fenstersteuerung

`SpotID.Open()` / `SpotID.Close()`

### Wellenquelle

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Arbeitsablauf

| Funktion | Beschreibung |
|----------|--------------|
| `SpotID.LoadFile(filename)` | Lädt eine Datei wie über **Datei → Laden...**. `.csv` wird als Reflexliste gelesen (ein Bild muss zuvor geladen sein), jede andere Endung als Beugungsbild (dm3, dm4, mrc, ipa, tif und weitere unterstützte Formate). Ohne `filename` öffnet sich ein Dateidialog |
| `SpotID.FindSpots()` | Die Reflexe im geladenen Bild detektieren und anpassen, wie es die Schaltfläche **Reflexe finden & anpassen** tut |
| `SpotID.Identify()` | Nach Orientierungen suchen, die die detektierten Reflexe erklären, wie es die Schaltfläche **Reflexe identifizieren** tut, und die Anzahl der Kandidaten zurückgeben. Geprüft werden die in der Kristallliste des Hauptfensters ausgewählten Kristalle. Gibt ohne Suche 0 zurück, wenn kein Bild geladen ist, weniger als zwei Reflexe registriert sind oder kein Kristall ausgewählt ist |
| `SpotID.CandidateList()` | Die Liste der Orientierungskandidaten als CSV-Text zurückgeben |
| `SpotID.SpotList()` | Die beobachteten Reflexe als CSV-Text zurückgeben, mit denselben Spalten wie die Schaltfläche **Speichern** der **Reflexinformation**. Zusammen mit `File.SaveText()` entsteht eine Datei, die `LoadFile()` wieder einlesen kann |

`CandidateList()` liefert je Kandidat: Kristallname, die Z-X-Z-Eulerwinkel (Grad), die neun Elemente R11–R33 der Rotationsmatrix (Kristall- zu Laborsystem, auf Spaltenvektoren angewandt), das mittlere Residuenquadrat (nm⁻²) und die Zuordnung der beobachteten Reflexe zu *hkl*-Indizes. Die Kandidaten sind nach der Anzahl zugeordneter Reflexe (absteigend) und danach nach dem Residuum (aufsteigend) sortiert. Das Dezimaltrennzeichen ist immer ein Punkt.

### Eigenschaften

| Eigenschaft | Typ | Beschreibung |
|-------------|-----|--------------|
| `Energy` | double | Strahlenergie (keV für Röntgen und Elektronen, meV für Neutronen) |
| `CameraLength` | double | Kameralänge (mm) |
| `PixelSizeInMM` | double | Pixelgröße (mm). Schreiben stellt die Einheit der Pixelgröße auf mm um; Lesen nicht |
| `PixelSizeInNMinv` | double | Pixelgröße (nm⁻¹). Schreiben stellt die Einheit auf nm⁻¹ um; Lesen nicht |
| `MaxNumberOfSpots` | int | Höchstzahl der Reflexe, die `FindSpots()` detektieren darf |
| `NearestNeighbor` | int | Kleinster zwischen detektierten Reflexen erlaubter Abstand (Pixel) |
| `FittingRange` | double | Radius des Bereichs um jeden Reflex, der zur Peak-Anpassung dient (Pixel) |
| `AcceptableError` | double | Toleranz der relativen Netzebenenabstandsdifferenz beim Zuordnen von Reflexen (%) |
| `IgnoreProhibitedReflections` | bool | Kinematisch verbotene Reflexe ignorieren, die über Mehrfachbeugung dennoch auftreten können. Für Röntgenstrahlen und Neutronen immer `true`; ein gesetzter Wert wird wirksam, wenn die Quelle wieder auf Elektronen gestellt wird |
| `MultiGrain` | bool | Nach mehreren Körnern suchen; `False` bedeutet ein einzelnes Korn |
| `MaxNumberOfGrains` | int | Höchstzahl der gesuchten Kornorientierungen, wenn `MultiGrain` `True` ist |
| `NumberOfDetectedSpots` | int | Anzahl der detektierten Reflexe (nur lesend) |
| `NumberOfCandidates` | int | Anzahl der Kandidaten des letzten `Identify()` (nur lesend) |
| `SearchIncomplete` | bool | Ob das letzte `Identify()` nur einen Teil der passenden Orientierungen geprüft hat, weil es zu viele waren (große Elementarzellen oder ein großer `AcceptableError`), sodass andere ebenso gut passen können (nur lesend) |

---

## StructureViewer-Klasse

`SaveImage()` und `Export3DModel()` öffnen das Fenster bei Bedarf zuerst.

| Funktion | Beschreibung |
|---|---|
| `StructureViewer.Open()` | Das Strukturansicht-Fenster öffnen |
| `StructureViewer.Close()` | Das Strukturansicht-Fenster schließen |
| `StructureViewer.SaveImage(filename)` | Die gerenderte Hauptansicht als PNG speichern, in der Pixelgröße des Felds **Größe (B×H)**; ohne `filename` öffnet sich ein Dialog |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Die dargestellte Struktur als 3D-Modell exportieren, wie mit **3D-Modell exportieren (3MF/STL/GLB)...** im Datei-Menü. Nur `filename` ist erforderlich; die Endung bestimmt das Format (`.stl` einfarbig / `.3mf` nach Element gefärbt / `.glb` zur Bildschirmdarstellung; es öffnet sich kein Dialog). GLB behält die aktuelle Orientierung bei und ignoriert die Verdickung der Bindungen. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (für jedes Format; für die Werte im GLB-Dialog verwenden Sie `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Mit `fixedScaleInMMperNm` > 0 entstehen mehrere Modelle im selben Maßstab. Gibt eine Zeichenkette mit der Dreieckszahl und den Ausgabeabmessungen zurück |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM-/STEM-/Potential-Klassen

Diese Klassen teilen sich viele Mitglieder; daher verwenden die folgenden Tabellen Platzhalter:

- **`#`** : gemeinsam für **HRTEM**, **STEM** und **Potential**. Ersetzen Sie `#` durch den Klassennamen (z. B. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : nur gemeinsam für **HRTEM** und **STEM**.
- Mit einem expliziten Klassennamen geschriebene Mitglieder (`STEM.…` / `HRTEM.…`) gehören nur zu dieser Klasse. **Potential** hat keine eigenen Mitglieder.

### Fenstersteuerung

| Funktion | Beschreibung |
|----------|-------------|
| `#.Open()` | Das Fenster des Bildsimulators öffnen |
| `#.Close()` | Das Fenster des Bildsimulators schließen |
| `#.Simulate()` | Die Simulation mit den aktuellen Einstellungen ausführen; löst einen Fehler aus, solange noch eine STEM-Berechnung läuft |

### Mikroskop / Optik

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `#.AccVol` | Beschleunigungsspannung (kV) |
| `$.Thickness` | Probendicke (nm) |
| `$.Defocus` | Defokus (nm) |
| `$.Cs` | Sphärische Aberration Cs (mm) |
| `$.Cc` | Chromatische Aberration Cc (mm) |
| `$.DeltaV` | Energiebreite ΔV, FWHM (eV) |
| `$.Scherzer` | Scherzer-Defokus (nm, nur lesen) |
| `STEM.ConvergenceAngle` | Konvergenz-Halbwinkel (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Innerer/äußerer Halbwinkel des Ringdetektors (mrad) |
| `STEM.EffectiveSourceSize` | Effektive Quellgröße, FWHM (pm) |
| `HRTEM.Beta` | Beleuchtungs-Halbwinkel β (Bogenmaß) |
| `HRTEM.ApertureSemiangle` | Objektivblenden-Halbwinkel (Bogenmaß) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Objektivblenden-Verschiebung (Bogenmaß) |
| `HRTEM.OpenAperture` | Objektivblende offen (true/false) |
| `HRTEM.PointResolution` | Punktauflösung 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, nur lesen; NaN bei Cs = 0) |
| `HRTEM.InformationLimit` | Informationslimit √(πλΔ/2), wo die Einhüllende der zeitlichen Kohärenz auf e<sup>−2</sup> fällt (nm, nur lesen; Δ ist die Fokusverbreiterung aus Cc und ΔV; NaN, wenn eines davon 0 ist) |

### Simulationseigenschaften

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Angeforderte Anzahl der gebeugten (Bloch-)Wellen (von `"shared_matrix"` bei STEM nicht verwendet) |
| `#.ImageWidth` / `#.ImageHeight` | Bildgröße (Pixel) |
| `#.ImageSize(width, height)` | Die Bildgröße festlegen (Pixel) |
| `#.ImageResolution` | Bildauflösung (nm/Pixel) |
| `STEM.AngularResolution` | Winkelauflösung des konvergenten Strahls (mrad). 0 (Standard) bedeutet automatisch; ein angegebener Wert muss 0,001–1 betragen und kleiner als `STEM.ConvergenceAngle` sein. Zur jeweiligen Wirkung siehe **Winkelauflösung** in der [STEM-Simulation](../9-hrtem-stem-simulator/2-stem-simulation.md) |
| `STEM.SliceThickness` | Schichtdicke für die TDS-Berechnung in nm (nur bei „Je Richtung“) |
| `STEM.Method` | Berechnungsmethode: `"auto"` (Standard; verwendet `"shared_matrix"`, oder `"per_direction"`, wenn eine Option gesetzt ist, die es nur dort gibt), `"shared_matrix"` („Gemeinsame Matrix“) oder `"per_direction"` („Je Richtung“). Siehe [Berechnungsmethoden](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Legen Sie die Methode zuerst fest. ReciPro setzt `TdsKernel` und `HolzBothSides` auf die Standardwerte zurück, wenn die gewählte Methode diese Einstellungen nicht unterstützt. Bei `"auto"` geschieht dies immer. |
| `STEM.HolzBothSides` | Nur für die Methode „Je Richtung“. Nimmt die Laue-Zonen höherer Ordnung auf beiden Seiten der nullten Schicht in die Strahlbasis auf (true/false; Standard true). Siehe [Strahlauswahl bei „Je Richtung“](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = vorwiegend nur die Seite der Ewald-Kugel, was in Tests auch mit vielen Strahlen eine um einige Prozent zu niedrige TDS-Intensität ergab. Wird nicht gespeichert |
| `STEM.TdsKernel` | Nur „Je Richtung“. Detektorkern der TDS-Berechnung: `"default"` (dasselbe wie `"local"`), `"local"` (lokale Näherung; kann in einem engen Hellfelddetektor eine negative diffuse Intensität ergeben) oder `"midpoint"` (experimentell; der Detektorring wird um den mittleren Impuls jedes Strahlpaars verschoben). Bei anisotropen Auslenkungsparametern folgt `"local"` der Option **Vollen Auslenkungstensor für die Absorption verwenden**, und `"midpoint"` verwendet den B-Wert in Richtung jedes Reflexes. Wird nicht gespeichert |
| `STEM.Threads` | Obergrenze für die Zahl der Threads bei der STEM-Berechnung (0, der Standard, = Anzahl der verfügbaren logischen Prozessoren). Verwenden Sie einen positiven Wert zum Beispiel, wenn gleichzeitig andere rechenintensive Programme laufen; das Bild bleibt bis auf Rundungsfehler gleich. Wird nicht gespeichert |
| `HRTEM.Mode_LinearImage()` | Das Modell des linearen Bildes (quasi-kohärent) verwenden |
| `HRTEM.Mode_TCC()` | Das TCC-Modell (Transmissions-Kreuzkoeffizient) verwenden |

### Einzel-/Serienbildmodus

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `$.SingleImageMode()` | In den Einzelbildmodus wechseln |
| `$.SerialImageMode(withThickness, withDefocus)` | In den Serienbildmodus wechseln |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Serien-Dicke: Start (nm) / Schritt (nm) / Anzahl |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Serien-Defokus: Start (nm) / Schritt (nm) / Anzahl |

### Bildeigenschaften

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `#.UnitCellVisible` | Die Elementarzelle anzeigen (true/false) |
| `#.LabelVisible` | Die Bildbeschriftung anzeigen (true/false) |
| `#.LabelSize` | Schriftgröße der Beschriftung |
| `#.ScaleBarVisible` | Den Maßstabsbalken anzeigen (true/false) |
| `#.ScaleBarLength` | Länge des Maßstabsbalkens (nm) |
| `#.GaussianBlurEnabled` | Gaußsche Unschärfe anwenden (true/false) |
| `#.GaussianBlurFWHM` | FWHM der Gaußschen Unschärfe (pm) |
| `STEM.DisplayBoth()` | Sowohl elastische als auch TDS-Komponente anzeigen |
| `STEM.DisplayElastic()` | Nur die elastische Komponente anzeigen |
| `STEM.DisplayTDS()` | Nur die TDS-(inelastische) Komponente anzeigen |
| `STEM.EdxEnabled` | EDX-Karten berechnen (in jeder inneren Schale erzeugte Vakanzen). Für zusätzliche Karten der charakteristischen Röntgenphotonen im STEM-Fenster **Linienserien (Kα, Lα…)** aktivieren |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Gibt die Werte des angezeigten STEM-Signals (Both, Elastic, TDS oder die gewählte EDX-Karte) der letzten Berechnung als eindimensionales Array in Zeilenreihenfolge zurück (Breite × Höhe Elemente, Zeile 0 oben), vor der Normierung und Weichzeichnung der Anzeige. Both, Elastic und TDS geben jeweils den Anteil der einfallenden Elektronen an, der den Detektor erreicht. `thicknessIndex` und `defocusIndex` (ab 0) folgen der Reihenfolge der Serienbilder. Lassen Sie beide bei einem Einzelbild weg |
| `STEM.BasisSummary()` | Gibt eine Zusammenfassung der Strahlbasis der letzten STEM-Berechnung zurück. „Je Richtung“: die Strahlzahl (angefordert und tatsächlich), die Zonenachse und ihre Abweichung vom einfallenden Strahl, die Strahlen je Laue-Zonen-Schicht l mit ihrem Bereich in der Ebene, die elastischen Strahlen, deren Mitte im Detektorring liegt, der HOLZ-Ring niedrigster Ordnung im Detektor mit der Anzahl seiner Strahlen in der Basis und die verwendeten Optionen. „Gemeinsame Matrix“: die Anzahl und die Periode der Atomschichten, die Anzahl und der Abstand der Einfallsrichtungen, für die die Wellen im Kristall berechnet wurden, und die Atome, deren thermische Schwingung begrenzt wurde |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Gibt die Werte des letzten HRTEM-Bildes (Intensität mit dem einfallenden Strahl = 1) in derselben Form wie `STEM.GetImageValues` zurück. Der Aufruf schlägt fehl, wenn die letzte Berechnung kein HRTEM-Bild war oder nicht abgeschlossen wurde |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Gibt die in der letzten STEM- bzw. HRTEM-Berechnung verwendeten Bedingungen (nicht die aktuellen Einstellungen) als Text zurück: Kristall (mit einer Kennung seiner Struktur), Spannung, angeforderte und tatsächliche Anzahl der Strahlen (nicht bei „Gemeinsame Matrix“), Optik, Dicken und Defokuswerte, Kristallorientierung, Streufaktor- und Absorptionsmodelle, Löser und die vom Standard abweichenden Modelleinstellungen. Der Aufruf schlägt fehl, wenn die letzte Berechnung von der anderen Art war oder nicht beendet wurde |

### Bild speichern

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Als PNG speichern (Dialog, falls filename weggelassen) |
| `#.SaveImageAsTif(filename)` | Als TIFF speichern (Dialog, falls filename weggelassen) |
| `#.SaveImageAsEmf(filename)` | Bei Angabe eines Dateinamens wird immer EMF gespeichert; fehlt die Endung `.emf`, wird sie angehängt, auch nach `.svg` oder `.pdf`. Ohne Dateinamen stehen im Dialog EMF, SVG und PDF zur Wahl |
| `#.SaveIndividually` | Im Serienmodus jedes Bild einzeln speichern (true/false) |
| `#.OverprintSymbols` | Elementarzelle / Beschriftungen / Maßstabsbalken auf gespeicherte Bilder aufdrucken (true/false) |

---

## EBSD-Klasse

Bestimmt die Orientierung des aktuellen Kristalls, die am besten zu einem gemessenen EBSD-Muster passt, und berechnet das Muster der aktuellen Orientierung. Die Orientierung wird auf dieselbe Weise bestimmt wie unter [Orientierung aus einem gemessenen EBSD-Muster](4-ai-mcp.md#ebsd-image). Dort finden Sie die geeigneten Bilder, die Bedeutung der Ergebnisse und die Fehler, die sich an einem einzelnen Muster nicht immer erkennen lassen (Phase, Kippungen, seitenverkehrtes Bild).

| Funktion | Beschreibung |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Gibt die zum Muster passenden Orientierungen zurück. Die Argumente ab `voltageKv` können entfallen. Unterscheiden sich Kristall, Spannung oder Probenkippung vom vorherigen Aufruf, wird zuerst das Master-Pattern berechnet (ein bis zwei Minuten). Legen Sie daher beim Vergleich mehrerer Phasen an vielen Bildern die Schleife über die Phasen nach außen |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Berechnet das Muster des aktuellen Kristalls in seiner aktuellen Orientierung und speichert es als `.tif` (32-Bit-Werte), `.csv` (Werte) oder `.png` (zum Ansehen; der glatte Untergrund wird abgezogen, und die Graustufen werden für jedes Bild gespreizt). Die Orientierung ist die des Kristalls gegenüber der Probe; rechnen Sie die Probenkippung nicht hinein. `width` und `height` sind die Pixelzahlen des Detektors (32 bis 2048). Die Werte enthalten den glatten Untergrund und haben willkürliche Einheiten: Vergleichen Sie sie nur zwischen Orientierungen desselben Kristalls, die mit denselben Argumenten berechnet wurden. Pixel, die kein Elektron erreicht, sind 0. Die übrigen Argumente und die Zeit für das Master-Pattern sind wie bei `FitOrientation` |

| Argument | Beschreibung |
|----------|-------------|
| `filename` | Bilddatei des Musters |
| `pixelSizeInMM` | Größe eines Pixels auf dem Detektor (mm): Detektorbreite ÷ Bildbreite. Bei gebinnten Bildern ist sie größer |
| `patternCenterX`, `patternCenterY` | Musterzentrum vom linken und vom **oberen** Bildrand aus, als Bruchteil der Bildbreite und Bildhöhe. Zählt Ihr EBSD-Programm vom unteren Rand, geben Sie 1 − y an |
| `distanceInMM` | Abstand zwischen Probe und Detektor (mm) |
| `voltageKv` | Beschleunigungsspannung (kV, Standard 20) |
| `sampleTiltDeg` | Probenkippung (Grad, Standard −70). Die übliche Kippung um 70° zum Detektor hin ist −70 |
| `detectorTiltDeg` | Detektorneigung gegen die Waagerechte (Grad, Standard 90 = senkrecht) |
| `flipLeftRight` | `True`, wenn das Bild gegenüber der Ansicht vom Detektor zur Probe seitenverkehrt ist (Standard `False`) |
| `refineDetector` | Auch die Detektorposition anpassen (Standard `True`). Das dauert etwa zehnmal so lange: Bei mehreren Bildern mit derselben Geometrie passen Sie sie an einem Bild an und übergeben die Ergebnisse den übrigen mit `False` |
| `maskRadius`, `maskColumn`, `maskRow` | Um nur das Innere eines Kreises zu verwenden: Radius und Mittelpunkt (Pixel; das Pixel oben links ist 0, 0). Radius 0 (Standard) verwendet das ganze Bild. Ohne Angabe liegt der Mittelpunkt in der Bildmitte |
| `figureFilename` | PNG-Datei für eine Abbildung mit dem gemessenen und dem angepassten Muster nebeneinander. Ab dem zweiten Kandidaten wird `_2`, `_3`, … vor der Dateiendung eingefügt; Dateien eines früheren Aufrufs werden nicht gelöscht, beachten Sie daher `FigurePaths`. Ohne Angabe wird keine Abbildung gespeichert |

| Ergebnis | Beschreibung |
|----------|-------------|
| `Status` | Ergebnis: `"found"`, `"ambiguous"` oder `"not_found"` |
| `Warning` | Warncodes als eine Zeichenkette, getrennt durch `"; "` (leer, wenn es keine gibt): `"EBSD_ORIENTATION_AMBIGUOUS"` = eine andere Orientierung passt fast ebenso gut, `"EBSD_FIT_NOT_CLEAR"` = die Übereinstimmung ist nicht deutlich genug, `"EBSD_DETECTOR_AT_LIMIT"` = die Detektorposition hat die Grenze ihres Bereichs erreicht, `"IMAGE_SATURATED"` = das Bild ist möglicherweise gesättigt |
| `PatternWidth`, `PatternHeight` | Breite und Höhe des Bildes (Pixel) |
| `FigurePaths` | Dateien der gespeicherten Abbildungen in der Reihenfolge von `Candidates` |
| `Candidates` | Array der möglichen Orientierungen, die beste zuerst (leer bei `"not_found"`). Jeder Eintrag enthält die folgenden Werte |
| `Rotation` | Neun Elemente der Rotationsmatrix (Kristall- zu Probensystem). Übergeben Sie sie an `Dir.SetRotationMatrix()`, zeichnet der EBSD-Simulator das Muster dieser Orientierung, sofern dort ein Master-Pattern des Kristalls berechnet ist; stellen Sie dort dieselbe Probenkippung und denselben Detektor ein. Im Hauptfenster zeigt die Oberflächennormale der Probe dann zum Betrachter |
| `Rmse`, `Correlation` | Abweichung zwischen gemessenem und berechnetem Muster (in Graustufen des Bildes) und ihr Korrelationskoeffizient |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Musterzentrum und Abstand nach der Anpassung, in derselben Form wie die Argumente |
| `DetectorX`, `DetectorY`, `DetectorZ` | Position der Detektormitte nach der Anpassung (mm): X, Y und Z des EBSD-Simulators |

Das folgende Makro passt den aktuellen Kristall an die ausgewählten Bilder an und speichert nach jedem Bild die Ergebnisse und das berechnete Muster.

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

## Globale Funktionen

| Funktion | Beschreibung |
|----------|-------------|
| `ReciPro.ApiVersion` | Version der Makro-API (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → `STEM.HolzLayers`, `STEM.ElasticLimit` und die Auswahl `"momentum"` von `STEM.TdsKernel` wurden entfernt; `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` und `EBSD.FitOrientation` hinzugefügt |
| `ReciPro.Sleep(ms)` | Die angegebene Anzahl Millisekunden warten |

---

## Siehe auch

- [20. Makro](index.md)
- [20.2. Beispiele](2-examples.md)
