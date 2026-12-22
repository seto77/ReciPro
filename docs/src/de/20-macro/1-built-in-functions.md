# Integrierte Funktionen

Vollständige Referenz der in ReciPro-Makros verfügbaren Klassen und Funktionen.

---

## File-Klasse

| Funktion | Beschreibung |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Ordnerauswahldialog anzeigen, gewählten Pfad zurückgeben; mit `filename` wird stattdessen der Ordner zurückgegeben, der diese Datei enthält |
| `File.GetFileName()` | Dateiauswahldialog anzeigen, gewählten Pfad zurückgeben |
| `File.GetFileNames()` | Mehrfachdateiauswahldialog anzeigen, Liste der Pfade zurückgeben |
| `File.ReadCrystalList(filename)` | Eine Kristalllistendatei (*.xml) laden; ohne `filename` öffnet sich ein Dialog |
| `File.ReadCrystal(filename)` | Eine CIF-/AMC-Kristalldatei laden; ohne `filename` öffnet sich ein Dialog. Kann die angegebene Datei nicht gelesen werden, bricht das Makro mit einem Fehler ab und der aktuelle Kristall bleibt unverändert |
| `File.ExportAsCIF(filename)` | Den aktuellen Kristall als CIF exportieren; ohne `filename` öffnet sich ein Dialog |
| `File.ReadText(filename)` | Textdatei als UTF-8 lesen und als Zeichenkette zurückgeben; ohne `filename` öffnet sich ein Dialog. Passt zu `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Textdaten in eine Datei speichern; schreibt `textData` als UTF-8, ohne `filename` öffnet sich ein Speicherdialog |

---

## Crystal-Klasse

Liest den aktuell gewählten Kristall und erzeugt bzw. bearbeitet Kristalle über einen schwebenden Entwurf.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indiziert ein gemessenes Reflexmuster: Aus den Netzebenenabständen (Å) zweier Reflexe und dem Winkel (Grad) zwischen ihnen, mit dem Primärstrahl als Scheitel, werden mögliche Zonenachsen, die beste zuerst, als Zeilen `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` zurückgegeben (berechnete Werte). Jeder Kandidat liegt in allen Fehlern innerhalb der Toleranzen; `score` ordnet sie. Standard: 2 %, 2°, 10 Ergebnisse; `d3` (der Abstand zwischen den Reflexen als Netzebenenabstand) ist eine optionale Prüfung; verbotene Reflexe werden ohne `includeForbidden` ausgeschlossen |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Pulverbeugungspeaks des aktuellen Kristalls, eine Zeile je Reflex: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in Grad, Intensitäten relativ mit dem stärksten Peak = 100), nach abnehmendem d geordnet; Reflexe mit gleichem d teilen die Peaknummer. `radiation` ist `'xray'` (Standard), `'neutron'` oder `'electron'`; `wavelengthInAng` 0 bedeutet Cu Kα1 für Röntgenstrahlen und 200 kV für Elektronen (für Neutronen erforderlich); der Bereich ist 2θ ≤ `twoThetaMaxDeg` (Standard 120°) und d ≥ `dMinInAng` (Standard 0,8 Å für Elektronen). Kinematische Intensitäten mit dem Lorentz-Polarisationsfaktor für Röntgenstrahlen; durch die Raumgruppe verbotene Reflexe entfallen |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Monte-Carlo-Elektronenbahnen (Modell des Fensters für Elektronenbahnen) in einer ebenen, dicken Probe mit Zusammensetzung und Dichte des aktuellen Kristalls, bei `voltageKv` (5 bis 30 kV, Standard 20), Kippung `tiltDeg` (0 bis 80°, Standard 0) und `electrons` Elektronen (100 bis 20000, Standard 5000). Gibt `[Eindringtiefe p50, p90, p95, Verlusttiefe p50, p90, p95, Verlustradius p50, p90, p95, Rückstreukoeffizient, dessen 95-%-Intervall unten, oben, mittlere Energie der Rückstreuelektronen (keV), Kanaya–Okayama-Reichweite]` zurück, Längen in nm. Die Eindringtiefe ist der tiefste Punkt jedes Elektrons; p90 des Energieverlusts ist die Tiefe (bzw. der Abstand vom Eintrittspunkt), innerhalb derer 90 % der in der Probe deponierten Energie liegen. Zufallsstichprobe: Die Werte schwanken leicht. Dieselbe Berechnung wie das MCP-Werkzeug `electron_trajectory` |

### Erzeugen und Bearbeiten (Entwurf → Commit)

Ein Kristall wird in einem **schwebenden Entwurf** aufgebaut: Entwurf starten, mit den Settern füllen, dann validiert `Commit()` alles, baut den Kristall und übernimmt ihn in einem Schritt als aktuellen Kristall (GUI und alle offenen Simulatoren aktualisieren sich wie beim Laden einer CIF-Datei). Ein fehlgeschlagenes `Commit()` meldet alle Validierungsfehler gesammelt, ändert nichts und behält den Entwurf, sodass er korrigiert und erneut committet werden kann.

| Funktion | Beschreibung |
|---|---|
| `Crystal.BeginCreate(name)` | Entwurf für einen neuen Kristall starten |
| `Crystal.BeginEdit()` | Entwurf vom aktuellen Kristall starten (Zelle, Raumgruppe, Atome und Orientierung werden übernommen) |
| `Crystal.LoadCifText(cifText)` | Entwurf aus CIF-Text starten (der Inhalt einer .cif-Datei, kein Pfad) |
| `Crystal.SetName(name)` | Entwurf umbenennen |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Zellkonstanten in **Å und Grad**. Jeder Aufruf ersetzt die ganze Zelle; ausgelassene Argumente werden aus den Raumgruppen-Constraints abgeleitet (für kubische Kristalle genügt `a`), und explizite Werte, die ihnen widersprechen, lösen einen Fehler aus |
| `Crystal.SetSpaceGroup(symbol)` | Raumgruppe per Symbol (HM kurz/voll oder Hall; Leerzeichen und `_` werden ignoriert). Bei mehreren Einstellungen die Einstellung anhängen (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) — mehrdeutige Symbole lösen einen Fehler mit Kandidatenliste aus |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Raumgruppe per IT-Nummer (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) wählt unter mehreren Einstellungen |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Atom der asymmetrischen Einheit hinzufügen: Elementsymbol, Bruchkoordinaten, Besetzung (0 < occ ≤ 1, Standard 1) und isotropes B in Å² (Standard 0). Äquivalente Lagen, Wyckoff-Buchstaben und Multiplizitäten werden automatisch abgeleitet |
| `Crystal.ClearAtoms()` | Alle Atome aus dem Entwurf entfernen |
| `Crystal.Commit()` | Entwurf validieren, bauen und übernehmen |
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

Nach einem erfolgreichen `Commit()` startet das nächste `BeginEdit()` vom **aktualisierten** Kristall — Änderungen akkumulieren sich; für absolute Scans die Basiswerte wie oben vor der Schleife lesen. Um den committeten Kristall in die Kristallliste einzutragen, `CrystalList.Add()` aufrufen.

---

## CrystalList-Klasse

| Funktion / Eigenschaft | Beschreibung |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Index des gewählten Kristalls abrufen/setzen |
| `CrystalList.SelectByName(name)` | Wählt nur den ersten exakten Treffer unter Beachtung der Groß- und Kleinschreibung und gibt True zurück. Bei leerem Namen oder ohne Treffer bleibt die Auswahl unverändert und das Ergebnis ist False. |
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
| `Dir.Euler(phi, theta, psi)` | Orientierung über Euler-Winkel festlegen (Bogenmaß) |
| `Dir.EulerInDegree(phi, theta, psi)` | Orientierung über Euler-Winkel festlegen (Grad) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias für `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Um eine beliebige Achse drehen (Bogenmaß) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Um eine beliebige Achse drehen (Grad) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Um die Zonenachse [uvw] drehen (Bogenmaß) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Um die Zonenachse [uvw] drehen (Grad) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Um die Ebenennormale (hkl) drehen (Bogenmaß) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Um die Ebenennormale (hkl) drehen (Grad) |
| `Dir.ProjectAlongPlane(h, k, l)` | Ebenennormale senkrecht zum Bildschirm setzen |
| `Dir.ProjectAlongAxis(u, v, w)` | Zonenachse senkrecht zum Bildschirm setzen |
| `Dir.GetEuler()` | Aktuelle Orientierung als Z-X-Z-Eulerwinkel `[phi, theta, psi]` (Bogenmaß) abrufen |
| `Dir.GetEulerInDeg()` | Aktuelle Orientierung als Z-X-Z-Eulerwinkel `[phi, theta, psi]` (Grad) abrufen |
| `Dir.GetRotationMatrix()` | Aktuelle Rotationsmatrix als neunelementiges Array `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` abrufen — dieselbe Konvention wie `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Orientierung aus neun Matrixelementen setzen (vor der Anwendung geprüft und reorthonormalisiert) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Berechnet für einen Doppelkipphalter die Werte von Kippung X und Kippung Y, bei denen die Zonenachse [uvw] in Strahlrichtung liegt. Als Ausgangspunkt dient die aktuelle Orientierung bei den Kippwinkeln `tiltX` und `tiltY` (Grad). Mit `includeEquivalent` werden auch die äquivalenten Achsen einschließlich der Gegenrichtung berücksichtigt. Jede Zeile hat die Form `[u, v, w, tiltX, tiltY, angle, reachable]` (Winkel in Grad, `reachable` gleich 1 oder 0). Erreichbare Achsen stehen vor nicht erreichbaren, jeweils nach zunehmendem Winkelabstand geordnet. Die Einstellungen entsprechen denen im Fenster TEM-Halter-Simulation. `tiltXDirection` gibt die Richtung auf dem Bildschirm an, in die sich der Strahl bei zunehmender Kippung X über den Kristall bewegt (Standard −29°, die Drehachse steht dazu im Winkel von 90°). `tiltYPlus` legt das Vorzeichen der Kippung Y fest. Als Richtwert für die Kippgrenzen sind ±30° voreingestellt. |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Die innerhalb der Kippgrenzen erreichbaren Zonenachsen mit Indizes bis `maxIndex` (1–6), die nächste zuerst, in denselben Zeilen wie `HolderTilts` (Standard 20 Ergebnisse) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Lage des Pols der Ebene (i1 i2 i3) (`isPlane` True, Standard) oder der Richtung [i1 i2 i3] des aktuellen Kristalls in einer stereographischen Projektion mit dem Zentrum [`centerU` `centerV` `centerW`] (Standard [001]), als `[x, y, Winkel zum Zentrum, Azimut, obere Halbkugel]`. x und y beziehen sich auf den Einheitskreis der Projektion (rechts und oben positiv), Winkel in Grad, Azimut gegen den Uhrzeigersinn von rechts (NaN im Zentrum), obere Halbkugel 1 (Betrachterseite) oder 0 (abgewandt, an der Spiegelposition). Standard Wulff (winkeltreu), Schmidt (flächentreu), wenn `schmidt` True ist. Oben ist die auf das Bild projizierte c-Achse (b-Achse, wenn das Zentrum entlang c liegt), unabhängig von der Orientierung im Hauptfenster. Dieselbe Berechnung wie das MCP-Werkzeug `stereonet` |

Eulerwinkel sind an Gimbal-Positionen (θ = 0 oder 180°) nicht eindeutig: `GetEuler()` nach `Euler()` reproduziert dieselbe Lage, aber nicht unbedingt dieselben Zahlen. Zum exakten Speichern und Wiederherstellen der Orientierung `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` verwenden. Die vollständige Konvention ist in [4. Rotationsgeometrie](../4-rotation-geometry.md) beschrieben.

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
| `CameraLength2` | double | Kameralänge (mm) |
| `ExcitationError` | double | Reflexradius (nm⁻¹): im kinematischen/Anregungsmodus exportiert `SpotInfo()` die Reflexe mit \|Sg\| innerhalb dieses Wertes |
| `SkipRendering` | bool | Wirkt nur im dynamischen Modus (`Calc_Dynamical()`): Die Bloch-Wellen-Rechnung läuft weiterhin (sodass `SpotInfo()` gültig ist), aber es werden keine Reflexe gezeichnet — in der Zwischenzeit gespeicherte Bilder enthalten keine Reflexe. Im kinematischen/Anregungsmodus ohne Wirkung |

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
| `Foot(x, y)` | Position (mm) des Fußpunkts des Lots von der Probe auf den Detektor, gemessen von der Bildmitte; die Bildmitte selbst liegt bei den Detektorkoordinaten (−x, −y). `Foot(0, 0)` legt den Fußpunkt in die Bildmitte |

### Halterneigung und CBED

| Funktion | Beschreibung |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Stellt die absoluten Neigungswinkel X und Y in Grad ein und gibt das angewandte Wertepaar zurück. Richtung und Polarität wie bei Dir.HolderTilts. Mit `linkOnly=True` wird die aktuelle Orientierung diesen Werten ohne Drehung zugeordnet. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Gleiche Funktion mit allen Winkeln im Bogenmaß. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Konvergenzhalbwinkel und Schrittweite (mrad), erste Dicke (nm) und Strahlzahl einstellen. Ohne endNm gilt eine Dicke. Für eine Serie muss stepNm den Bereich gleichmäßig teilen. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Öffnet die Elektronenbeugung und wartet auf die CBED-Berechnung. Gibt die Anzahl der Dicken zurück und zeigt die erste an. |
| `SelectCBEDThickness(index)` | Zeigt die Dicke am angegebenen Index (ab 0) an und gibt sie in nm zurück. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixel über den Scheibendurchmesser 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Ausgabe

| Funktion | Beschreibung |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. Speichert das angezeigte Muster mit Überlagerungen in Anzeigefarben. Ohne Dateinamen öffnet sich ein Dialog. |
| `SaveAsEmf(filename)` | EMF. Speichert das angezeigte Muster mit Überlagerungen in Anzeigefarben. Endet der Dateiname auf `.svg` oder `.pdf`, wird SVG bzw. PDF gespeichert. Ohne Dateinamen öffnet sich ein Dialog. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Aktuelles Muster als PNG speichern; ohne `filename` öffnet sich ein Dialog |
| `SpotInfo()` | Reflexdaten als CSV-String abrufen. Bei dynamischer SAED ist φ die komplexe Amplitude an der Austrittsfläche. Bei PED ist `φ_re` die Quadratwurzel der über die Orientierungen gemittelten Intensität und `φ_im` ist null. |

Dieses Beispiel speichert für den aktuellen Kristall je ein TIFF-Bild bei 10, 20 und 30 nm Dicke.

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

Steuert [Spot ID v2](../11-spot-id-v2.md) aus einem Makro heraus: ein Bild oder eine Reflexliste laden, die Reflexe detektieren, nach Orientierungen suchen und die Kandidaten auslesen — ohne das Fenster anzufassen. `FindSpots()` und `Identify()` kehren erst zurück, wenn die Arbeit erledigt ist, und lassen sich daher direkt aneinanderreihen.

### Fenstersteuerung

`SpotID.Open()` / `SpotID.Close()`

### Wellenquelle

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Arbeitsablauf

| Funktion | Beschreibung |
|----------|--------------|
| `SpotID.LoadFile(filename)` | Lädt eine Datei wie über **Datei → Laden...**. `.csv` wird als Reflexliste gelesen (ein Bild muss zuvor geladen sein), jede andere Endung als Beugungsbild (dm3, dm4, mrc, ipa, tif und weitere unterstützte Formate). Ohne `filename` öffnet sich ein Dateidialog |
| `SpotID.FindSpots()` | Die Reflexe im geladenen Bild detektieren und anpassen, wie es die Schaltfläche **Reflexe finden & anpassen** tut <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Nach Orientierungen suchen, die die detektierten Reflexe erklären, wie es die Schaltfläche **Reflexe identifizieren** tut, und die Anzahl der Kandidaten zurückgeben. Geprüft werden die in der Kristallliste des Hauptfensters ausgewählten Kristalle. Gibt ohne Suche 0 zurück, wenn kein Bild geladen ist, weniger als zwei Reflexe registriert sind oder kein Kristall ausgewählt ist |
| `SpotID.CandidateList()` | Die Liste der Orientierungskandidaten als CSV-Text zurückgeben |
| `SpotID.SpotList()` | Die beobachteten Reflexe als CSV-Text zurückgeben, mit denselben Spalten wie die Schaltfläche **Speichern** der **Reflexinformation**. Zusammen mit `File.SaveText()` entsteht eine Datei, die `LoadFile()` wieder einlesen kann |

`CandidateList()` liefert je Kandidat: Kristallname, die Z-X-Z-Eulerwinkel (Grad), die neun Elemente R11–R33 der Rotationsmatrix (Kristall- zu Laborsystem, auf Spaltenvektoren angewandt), das mittlere Residuenquadrat (nm⁻²) und die Zuordnung der beobachteten Reflexe zu *hkl*-Indizes. Die Kandidaten sind nach der Anzahl zugeordneter Reflexe (absteigend) und danach nach dem Residuum (aufsteigend) sortiert. Zahlen werden in der Invariant Culture geschrieben, das Dezimaltrennzeichen ist also immer ein Punkt.

### Eigenschaften

| Eigenschaft | Typ | Beschreibung |
|-------------|-----|--------------|
| `Energy` | double | Strahlenergie (keV für Röntgen und Elektronen, meV für Neutronen) |
| `CameraLength` | double | Kameralänge (mm) |
| `PixelSizeInMM` | double | Pixelgröße (mm). Schreiben stellt die Einheit der Pixelgröße auf mm um; Lesen liefert den in mm umgerechneten Wert, ohne die Einheit zu ändern <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Pixelgröße (nm⁻¹). Schreiben stellt die Einheit auf nm⁻¹ um; Lesen liefert den in nm⁻¹ umgerechneten Wert, ohne die Einheit zu ändern |
| `MaxNumberOfSpots` | int | Höchstzahl der Reflexe, die `FindSpots()` detektieren darf |
| `NearestNeighbor` | int | Kleinster zwischen detektierten Reflexen erlaubter Abstand (Pixel) |
| `FittingRange` | double | Radius des Bereichs um jeden Reflex, der zur Peak-Anpassung dient (Pixel) |
| `AcceptableError` | double | Toleranz der relativen Netzebenenabstandsdifferenz beim Zuordnen von Reflexen (%) |
| `IgnoreProhibitedReflections` | bool | Kinematisch verbotene Reflexe ignorieren, die über Mehrfachbeugung dennoch auftreten können. Für Röntgenstrahlen und Neutronen immer `true`; ein gesetzter Wert wird wirksam, wenn die Quelle wieder auf Elektronen gestellt wird <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Nach mehreren Körnern suchen; `False` bedeutet ein einzelnes Korn |
| `MaxNumberOfGrains` | int | Höchstzahl der gesuchten Kornorientierungen, wenn `MultiGrain` `True` ist |
| `NumberOfDetectedSpots` | int | Anzahl der detektierten Reflexe (nur lesend) |
| `NumberOfCandidates` | int | Anzahl der Kandidaten des letzten `Identify()` (nur lesend) |

---

## StructureViewer-Klasse

Steuert die Strukturansicht aus einem Makro. `SaveImage()` und `Export3DModel()` öffnen das Fenster bei Bedarf zuerst, da das 3D-Modell beim Anzeigen des Fensters aufgebaut wird.

| Funktion | Beschreibung |
|---|---|
| `StructureViewer.Open()` | Das Strukturansicht-Fenster öffnen |
| `StructureViewer.Close()` | Das Strukturansicht-Fenster schließen |
| `StructureViewer.SaveImage(filename)` | Die gerenderte Hauptansicht als PNG speichern, in der Pixelgröße des Felds **Größe (B×H)**; ohne `filename` öffnet sich ein Dialog |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Die dargestellte Struktur als 3D-Modell exportieren, wie mit **Export 3D model (3MF/STL/GLB)...** im Datei-Menü. Die Endung bestimmt das Format (`.stl` einfarbig / `.3mf` nach Element gefärbt / `.glb` zur Bildschirmdarstellung). GLB behält die aktuelle Orientierung bei und ignoriert die Verdickung der Bindungen. Nur `filename` ist erforderlich. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. Das Makro verwendet stets die Druckvorgaben. Für die Werte im GLB-Dialog verwenden Sie `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Mit `fixedScaleInMMperNm` > 0 entstehen mehrere Modelle im selben Maßstab. `filename` muss auf `.stl`, `.3mf` oder `.glb` enden. Es öffnet sich kein Dialog. Der Rückgabewert ist eine Zeichenkette mit der Dreieckszahl und den Ausgabeabmessungen |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM-/STEM-/Potential-Klassen

Diese drei Bildsimulationsklassen teilen sich viele Mitglieder. Um Wiederholungen zu vermeiden, verwenden die folgenden Tabellen Platzhalter:

- **`#`** : gemeinsam für **HRTEM**, **STEM** und **Potential**. Ersetzen Sie `#` durch `HRTEM`, `STEM` oder `Potential` (z. B. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : nur gemeinsam für **HRTEM** und **STEM**. Ersetzen Sie `$` durch `HRTEM` oder `STEM`.
- Mit einem expliziten Klassennamen geschriebene Mitglieder (`STEM.…` / `HRTEM.…`) gehören nur zu dieser Klasse. Die **Potential**-Klasse fügt keine eigenen Mitglieder hinzu; sie verwendet nur die `#`-Mitglieder.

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
| `#.NumberOfDiffractedWaves` | Angeforderte Anzahl der gebeugten (Bloch-)Wellen |
| `#.ImageWidth` / `#.ImageHeight` | Bildgröße (Pixel) |
| `#.ImageSize(width, height)` | Die Bildgröße festlegen (Pixel) |
| `#.ImageResolution` | Bildauflösung (nm/Pixel) |
| `STEM.AngularResolution` | Winkelauflösung des konvergenten Strahls (mrad). Der Wert muss positiv und kleiner als `STEM.ConvergenceAngle` sein. |
| `STEM.SliceThickness` | Schichtdicke für die TDS-Berechnung in nm (nur bei „Je Richtung“) |
| `STEM.Method` | Berechnungsmethode: `"auto"` (Standard; `"shared_matrix"`, wenn möglich, sonst `"per_direction"`), `"shared_matrix"` („Gemeinsame Matrix“) oder `"per_direction"` („Je Richtung“). Siehe [Berechnungsmethoden](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Legen Sie die Methode zuerst fest. ReciPro setzt `TdsKernel` und `HolzBothSides` auf die Standardwerte zurück, wenn die gewählte Methode diese Einstellungen nicht unterstützt. Bei `"auto"` geschieht dies immer. |
| `STEM.HolzLayers` | Bei „Gemeinsame Matrix“ die Anzahl der Laue-Zonen höherer Ordnung auf jeder Seite der nullten Zone (0–8). Der Wert −1 (Standard) aktiviert die automatische Auswahl. |
| `STEM.ElasticLimit` | Bei „Gemeinsame Matrix“ der größte berücksichtigte elastische Streuwinkel in mrad (vom Konvergenzhalbwinkel bis 523). Bei 0 (Standard) wählt ReciPro die Grenze automatisch und setzt sie bei der Berechnung von EDX-Karten höher. |
| `STEM.HolzBothSides` | Nur für die Methode „Je Richtung“. Nimmt die Laue-Zonen höherer Ordnung auf beiden Seiten der nullten Schicht in die Strahlbasis auf (true/false; Standard true). Die Kandidatenstrahlen werden unter g → −g abgeschlossen, und jedes Paar (g, −g) wird nach der Summe der geschätzten Bedeutung seiner beiden Strahlen eingestuft; diese Rangfolge legt die Anzahl der Strahlen in jeder Laue-Schicht fest, bis etwa zur angeforderten Anzahl. Bei gleicher Strahlanzahl kann die Rechnung länger dauern als mit der einseitigen Basis. false = einseitige Basis (vorwiegend die Seite der Ewald-Kugel), die in Tests auch mit vielen Strahlen eine um einige Prozent zu niedrige TDS-Intensität ergab. Wird nicht gespeichert |
| `STEM.TdsKernel` | Detektorkern der TDS-Berechnung: `"default"` (`"momentum"` bei „Gemeinsame Matrix“, `"local"` bei „Je Richtung“), `"momentum"` (nur „Gemeinsame Matrix“; verwendet die einzelnen Impulse der beiden interferierenden Wellen), `"local"` (lokale Näherung; kann in einem engen Hellfelddetektor eine negative diffuse Intensität ergeben) oder `"midpoint"` (nur „Je Richtung“, experimentell; der Detektorring wird um den mittleren Impuls jedes Strahlpaars verschoben). Bei anisotropen Auslenkungsparametern verwendet `"momentum"` immer die Auslenkungstensoren, `"local"` folgt der Option **Vollen Auslenkungstensor für die Absorption verwenden**, und `"midpoint"` verwendet den B-Wert in Richtung jedes Reflexes. Wird nicht gespeichert |
| `STEM.Threads` | Obergrenze für die Zahl der Threads bei der STEM-Berechnung. Bei 0 (Standard) entspricht sie der Anzahl der verfügbaren logischen Prozessoren. Mit einem positiven Wert können Sie die Parallelität begrenzen, etwa wenn gleichzeitig andere rechenintensive Programme laufen. Die Berechnung dauert dann länger. Das Bild bleibt bis auf Rundungsfehler gleich. Die Einstellung wird nicht gespeichert. |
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
| `STEM.EdxEnabled` | Aktiviert EDX-Karten der erzeugten Leerstellen je innerer Schale. Für zusätzliche Karten der charakteristischen Röntgenphotonen im STEM-Fenster **Linienserien (Kα, Lα…)** aktivieren. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Gibt die Rohwerte des angezeigten STEM-Signals (Both, Elastic, TDS oder die gewählte EDX-Karte) der letzten Berechnung als eindimensionales Array vom Typ `double[]` in Zeilenreihenfolge zurück (Breite × Höhe Elemente, Zeile 0 oben), vor der Normierung und Weichzeichnung der Anzeige. Both, Elastic und TDS geben jeweils den Anteil der einfallenden Elektronen an, der den Detektor erreicht. `thicknessIndex` und `defocusIndex` (ab 0) folgen der Reihenfolge der Serienbilder. Lassen Sie beide bei einem Einzelbild weg. |
| `STEM.BasisSummary()` | Beschreibt die Strahlbasis der letzten STEM-Berechnung für das Bild, das `STEM.GetImageValues` ausliest. Die Zusammenfassung nennt die tatsächliche und die angeforderte Strahlzahl, die Zonenachse und ihre Abweichung vom einfallenden Strahl, die Strahlen je Laue-Zonen-Schicht l mit ihrem Bereich in der Ebene und die elastischen Strahlen, deren Mitte im Detektorring liegt. Sie nennt auch den HOLZ-Ring niedrigster Ordnung im Detektor, die Anzahl seiner Bandstrahlen in der Basis und die verwendeten Optionen. Bei „Gemeinsame Matrix“ umfasst sie die Anzahl der Einfallsrichtungen, Anzahl und Dimension der gelösten Matrizen, die Grenze der elastischen Streuung, die Laue-Zonen, den Ring der Laue-Zone erster Ordnung und den TDS-Kern. |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Gibt die Rohwerte des letzten HRTEM-Bildes als eindimensionales Array vom Typ `double[]` in Zeilenreihenfolge zurück (Breite × Höhe Elemente, Zeile 0 oben). Die Werte vor Normierung und Weichzeichnung für die Anzeige beziehen sich auf eine einfallende Intensität von 1. `thicknessIndex` und `defocusIndex` (ab 0) folgen der Reihenfolge der Bildserie. Lassen Sie beide bei einem Einzelbild weg. Der Aufruf schlägt fehl, wenn die letzte Berechnung im Bildsimulator kein HRTEM-Bild ergab oder nicht abgeschlossen wurde. |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Gibt die Bedingungen der letzten STEM- bzw. HRTEM-Berechnung als englischen Text zurück: Kristall (mit einer Kennung seiner Struktur), Spannung, angeforderte und tatsächliche Anzahl der Strahlen (bei „Gemeinsame Matrix“ die größte Anzahl der Strahlen in einer Matrix), Optik, Dicken und Defokuswerte, Kristallorientierung, Streufaktor- und Absorptionsmodelle, Löser und die vom Standard abweichenden Modelleinstellungen. Es sind die in dieser Berechnung verwendeten Bedingungen, nicht die aktuellen; der Aufruf schlägt fehl, wenn die letzte Berechnung von der anderen Art war oder nicht beendet wurde. |

### Bild speichern

| Eigenschaft / Funktion | Beschreibung |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Als PNG speichern (Dialog, falls filename weggelassen) |
| `#.SaveImageAsTif(filename)` | Als TIFF speichern (Dialog, falls filename weggelassen) |
| `#.SaveImageAsEmf(filename)` | Bei Angabe eines Dateinamens wird EMF gespeichert. Die Endung `.emf` wird bei Bedarf auch an `.svg` oder `.pdf` angehängt. Ohne Dateinamen stehen im Dialog EMF, SVG und PDF zur Wahl. |
| `#.SaveIndividually` | Im Serienmodus jedes Bild einzeln speichern (true/false) |
| `#.OverprintSymbols` | Elementarzelle / Beschriftungen / Maßstabsbalken auf gespeicherte Bilder aufdrucken (true/false) |

---

## Globale Funktionen

| Funktion | Beschreibung |
|----------|-------------|
| `ReciPro.ApiVersion` | Version der Makro-API (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | Die angegebene Anzahl Millisekunden warten. Aufruf als `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## Siehe auch

- [20. Makro](index.md)
- [20.2. Beispiele](2-examples.md)
