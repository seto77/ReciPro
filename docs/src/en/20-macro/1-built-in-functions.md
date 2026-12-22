# Built-in Functions

Complete reference of classes and functions available in ReciPro macros.

---

## File class

| Function | Description |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Show folder-picker dialog, return selected path; pass `filename` to get the folder that contains it instead |
| `File.GetFileName()` | Show file-picker dialog, return selected path |
| `File.GetFileNames()` | Show multi-file-picker dialog, return list of paths |
| `File.ReadCrystalList(filename)` | Load a crystal list file (*.xml); omit `filename` to open a dialog |
| `File.ReadCrystal(filename)` | Load a CIF/AMC crystal file; omit `filename` to open a dialog. If the named file cannot be read, the macro stops with an error and the current crystal is unchanged |
| `File.ExportAsCIF(filename)` | Export the current crystal as CIF; omit `filename` to open a dialog |
| `File.ReadText(filename)` | Read a text file (UTF-8) and return it as a string; omit `filename` to open a dialog. Pairs with `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Save text data to a file; writes `textData` as UTF-8, and omitting `filename` opens a save dialog |

---

## Crystal class

Reads the currently selected crystal and, through a pending draft, creates and edits crystals.

### Reading

| Property / Function | Description |
|---|---|
| `Crystal.Name` | Crystal name |
| `Crystal.ChemicalFormula` | Chemical formula |
| `Crystal.Density` | Density (g/cm³) |
| `Crystal.GetCellInAng()` | Cell constants as `[a, b, c, alpha, beta, gamma]` (Å, degrees) |
| `Crystal.SpaceGroupName` | Hermann–Mauguin space-group symbol, with the setting suffix (`:2`, `:H`, …) where applicable |
| `Crystal.SpaceGroupNumber` | International Tables space-group number (1–230) |
| `Crystal.HasPending` | Whether a pending draft is open |
| `Crystal.GetDSpacingInAng(h, k, l)` | d-spacing of (hkl) in Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Angle between the normals of two planes (degrees; 180 = antiparallel) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Angle between two directions (degrees) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Angle between a plane normal and a direction (degrees; 90 = the direction lies in the plane) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Zone axis `[u, v, w]` of two planes (smallest integers; `[0, 0, 0]` if parallel) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Plane `[h, k, l]` containing two directions |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Equivalent planes / directions under the Laue class; their number is the multiplicity |
| `Crystal.GetExtinctionRule(h, k, l)` | The extinction rule that forbids (hkl), or `''` if allowed |
| `Crystal.GetStructureFactor(h, k, l, source)` | Kinematical structure factor `[amplitude, phase (degrees)]` with displacement parameters; `source` = `'electron'` (Å, default) or `'xray'` (electrons) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexes a measured spot pattern: from the d-spacings (Å) of two spots and the angle (degrees) between them, with the direct beam as the vertex, returns candidate zone axes, best first, as rows `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (calculated values). Every candidate has each error within the tolerances; `score` ranks them. Defaults: 2 %, 2°, 10 results; `d3` (the distance between the spots as a d-spacing) is an optional check; forbidden spots are excluded unless `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Powder diffraction peaks of the current crystal, one row per reflection: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in degrees, intensities relative with the strongest peak = 100), in order of decreasing d; reflections with the same d share the peak number. `radiation` is `'xray'` (default), `'neutron'` or `'electron'`; `wavelengthInAng` 0 means Cu Kα1 for X-rays and 200 kV for electrons (required for neutrons); the range is 2θ ≤ `twoThetaMaxDeg` (default 120°) and d ≥ `dMinInAng` (default 0.8 Å for electrons). Kinematical intensities with the Lorentz-polarization factor for X-rays; reflections forbidden by the space group are left out |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Monte Carlo electron trajectories (the model of the electron trajectory window) in a flat, thick sample of the current crystal's composition and density, at `voltageKv` (5 to 30 kV, default 20), tilt `tiltDeg` (0 to 80°, default 0) and `electrons` electrons (100 to 20000, default 5000). Returns `[penetration depth p50, p90, p95, energy-loss depth p50, p90, p95, energy-loss radius p50, p90, p95, backscatter coefficient, its 95% interval low, high, mean energy of the backscattered electrons (keV), Kanaya–Okayama range]`, lengths in nm. The penetration depth is the deepest point of each electron; the p90 of the energy loss is the depth (or distance from the beam entry point) within which 90% of the energy deposited in the sample lies. Random sampling: the values change slightly from run to run. The same calculation as the MCP tool `electron_trajectory` |

### Creating and editing (draft → Commit)

A crystal is built in a **pending draft**: start one, fill it with the setters, and `Commit()` validates everything, builds the crystal, and applies it as the current crystal in one step (the GUI and all open simulators update, as when a CIF file is loaded). A failed `Commit()` reports all validation errors together, changes nothing, and keeps the draft so it can be fixed and committed again.

| Function | Description |
|---|---|
| `Crystal.BeginCreate(name)` | Start a draft for a new crystal |
| `Crystal.BeginEdit()` | Start a draft from the current crystal (cell, space group, atoms and orientation are carried over) |
| `Crystal.LoadCifText(cifText)` | Start a draft from CIF text (the content of a .cif file, not a path) |
| `Crystal.SetName(name)` | Rename the draft |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Cell constants in **Å and degrees**. Each call replaces the whole cell; omitted arguments are derived from the space-group constraints (for a cubic crystal, `a` alone is enough), and explicit values that contradict them raise an error |
| `Crystal.SetSpaceGroup(symbol)` | Space group by symbol (HM short/full or Hall; spaces and `_` are ignored). Append the setting (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) when the group has several — ambiguous symbols raise an error listing the candidates |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Space group by IT number (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) picks among multiple settings |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Add an atom of the asymmetric unit: element symbol, fractional coordinates, occupancy (0 < occ ≤ 1, default 1) and isotropic B in Å² (default 0). Equivalent positions, Wyckoff letters and multiplicities are derived automatically |
| `Crystal.ClearAtoms()` | Remove all atoms from the draft |
| `Crystal.Commit()` | Validate, build and apply the draft |
| `Crystal.Cancel()` | Discard the draft |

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

After a successful `Commit()`, the next `BeginEdit()` starts from the **updated** crystal, so changes accumulate — for absolute scans, read the base values before the loop, as above. To register the committed crystal in the crystal list, call `CrystalList.Add()`.

---

## CrystalList class

| Function / Property | Description |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Get/set selected crystal index |
| `CrystalList.SelectByName(name)` | Selects only the first exact match (case-sensitive) and returns True. A blank or missing name returns False and leaves the selection unchanged. |
| `CrystalList.Count` | Number of crystals currently in the list |
| `CrystalList.Add()` | Append current crystal to list |
| `CrystalList.Replace()` | Replace selected crystal |
| `CrystalList.Delete()` | Delete selected crystal |
| `CrystalList.ClearAll()` | Clear all crystals |
| `CrystalList.MoveUp()` | Move selected crystal up |
| `CrystalList.MoveDown()` | Move selected crystal down |

---

## Dir class

| Function | Description |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` | Set orientation by Euler angles (radians) |
| `Dir.EulerInDegree(phi, theta, psi)` | Set orientation by Euler angles (degrees) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias for `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Rotate around arbitrary axis (radians) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Rotate around arbitrary axis (degrees) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Rotate around zone axis [uvw] (radians) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Rotate around zone axis [uvw] (degrees) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Rotate around plane normal (hkl) (radians) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Rotate around plane normal (hkl) (degrees) |
| `Dir.ProjectAlongPlane(h, k, l)` | Set plane normal perpendicular to screen |
| `Dir.ProjectAlongAxis(u, v, w)` | Set zone axis perpendicular to screen |
| `Dir.GetEuler()` | Get the current orientation as Z-X-Z Euler angles `[phi, theta, psi]` (radians) |
| `Dir.GetEulerInDeg()` | Get the current orientation as Z-X-Z Euler angles `[phi, theta, psi]` (degrees) |
| `Dir.GetRotationMatrix()` | Get the current rotation matrix as a nine-element array `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — the same convention as `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Set the orientation from nine rotation-matrix elements (validated and re-orthonormalized before use) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Double-tilt holder guide: taking the current orientation as the one at the tilts `tiltX`, `tiltY` (degrees), returns the Tilt X and Tilt Y that bring the zone axis [uvw] (and, if `includeEquivalent`, its equivalent axes, inversion included) along the beam, as rows `[u, v, w, tiltX, tiltY, angle, reachable]` (angles in degrees, `reachable` 1 or 0), reachable ones first and nearest first. The holder settings are those of the TEM holder simulation window: `tiltXDirection` is the screen direction toward which a positive Tilt X moves the beam over the crystal (default −29°; the rotation axis lies 90° from it), `tiltYPlus` the polarity of Tilt Y, and the limits are ±30° by default (a guide value) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | The zone axes with indices up to `maxIndex` (1–6) that can be reached within the tilt limits, nearest first, in the same rows as `HolderTilts` (default 20 results) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Position of the pole of the plane (i1 i2 i3) (`isPlane` True, default) or of the direction [i1 i2 i3] of the current crystal on a stereographic projection centered on the direction [`centerU` `centerV` `centerW`] (default [001]), as `[x, y, angle from the center, azimuth, upper]`. x and y are on the unit circle of the projection (right and up positive), angles in degrees, the azimuth counterclockwise from right (NaN at the center), upper 1 (viewer's side) or 0 (far side, plotted at the mirror position). Wulff (equal-angle) by default, Schmidt (equal-area) when `schmidt` is True. Up is the c axis projected on the picture (the b axis when the center is along c), independent of the main window's orientation. The same calculation as the MCP tool `stereonet` |

Euler angles are not unique at gimbal positions (θ = 0 or 180°): `GetEuler()` after `Euler()` reproduces the same attitude, but not necessarily the same numbers. To save and restore the orientation exactly, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. The full convention is described in [4. Rotation Geometry](../4-rotation-geometry.md).

---

## DifSim class

### Window control

`DifSim.Open()` / `DifSim.Close()`

### Wave source

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Energy` | double | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Energy) --> Energy (keV for X-rays and electrons, meV for neutrons) |
| `Wavelength` | double | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Wavelength / WaveLengthControl.cs:WaveLength) --> Wavelength (nm) |
| `Thickness` | double | Specimen thickness (nm) |
| `NumberOfDiffractedWaves` | int | Number of Bloch waves |
| `CameraLength2` | double | Camera length (mm) |
| `ExcitationError` | double | Spot radius (nm⁻¹): in kinematical/excitation mode, `SpotInfo()` exports reflections with \|Sg\| within this value |
| `SkipRendering` | bool | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.cs:Draw (SkipRendering && bethe)) --> Effective only in dynamical mode (`Calc_Dynamical()`): the Bloch-wave calculation still runs (so `SpotInfo()` is valid), but no spots are drawn — images saved meanwhile contain no spots. No effect in kinematical/excitation mode |

### Beam mode

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Calculation mode

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Image settings

| Property / Function | Description |
|---------------------|-------------|
| `ImageResolutionInMM` | Resolution (mm/pixel) |
| `ImageResolutionInNMinv` | Resolution (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | Image size (pixels) |
| `ImageSize(w, h)` | Set image size |

### Detector

| Property | Description |
|----------|-------------|
| `Tau` / `TauInDeg` | Detector tilt angle τ (rad / deg) |
| `Phi` / `PhiInDeg` | Detector rotation axis φ (rad / deg) |
| `Foot(x, y)` | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Foot / FormDiffractionSimulator.cs:Foot) --> Position (mm) of the foot of the perpendicular from the sample to the detector, measured from the image centre; the image centre itself is at detector coordinates (−x, −y). `Foot(0, 0)` puts the foot at the image centre |

### Holder tilts and CBED

| Function | Description |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Set absolute X and Y tilts (degrees) and return the applied pair. The direction and polarity follow Dir.HolderTilts. With `linkOnly=True` the current orientation is assigned to those readings without rotating the crystal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Same operation, all angles in radians. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Set the convergence semi-angle and step (mrad), first thickness (nm) and beam count. Omit endNm for one thickness. For a series, stepNm must divide the range exactly. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Open the electron diffraction window, run CBED and wait. Returns the number of thicknesses and displays the first. |
| `SelectCBEDThickness(index)` | Display the thickness at the zero-based index and return its value in nm. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Samples across a disk 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Output

| Function | Description |
|----------|-------------|
| `SaveAsTif(filename)` | Save the displayed colors and overlays as a TIFF image. Omit filename for a dialog. |
| `SaveAsEmf(filename)` | Save the rendered pattern and overlays as an enhanced metafile; a filename ending in `.svg` or `.pdf` saves SVG or PDF instead. Omit filename for a dialog. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Save current pattern as PNG; omit `filename` to open a dialog |
| `SpotInfo()` | Get the spot data as a CSV string. In dynamical SAED, φ is the complex exit-surface amplitude. In PED, `φ_re` is the square root of the orientation-averaged intensity and `φ_im` is zero. |

This example saves three rendered TIFF images at 10, 20 and 30 nm for the current crystal.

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

## SpotID class

Drives [Spot ID v2](../11-spot-id-v2.md) from a macro: load an image or a spot list, detect the spots, search for orientations and read the candidates back, without touching the window. `FindSpots()` and `Identify()` return only once the work has finished, so they can be chained directly.

### Window control

`SpotID.Open()` / `SpotID.Close()`

### Wave source

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Workflow

| Function | Description |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Load a file as **File > Load** does: `.csv` is read as a spot list (an image must be loaded first), any other extension as a diffraction pattern image (dm3, dm4, mrc, ipa, tif and other supported formats). Omit `filename` to open a file dialog |
| `SpotID.FindSpots()` | Detect the spots in the loaded image and fit them, as the **Detect & fit spots** button does <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Search for orientations that explain the detected spots, as the **Identify spots** button does, and return the number of candidates. The crystals tested are those selected in the crystal list of the main window. Returns 0 without searching when no image is loaded, fewer than two spots are registered or no crystal is selected |
| `SpotID.CandidateList()` | Return the candidate orientation list as CSV text |
| `SpotID.SpotList()` | Return the observed spots as CSV text, with the same columns as the **Save** button of **Spot information**. Pair it with `File.SaveText()` to write a file that `LoadFile()` can read back |

`CandidateList()` gives, for each candidate: crystal name, the Z-X-Z Euler angles (deg), the nine rotation-matrix elements R11–R33 (crystal frame to laboratory frame, applied to column vectors), the mean-squared residual (nm⁻²), and the assignment of observed spots to *hkl* indices. Candidates come ordered by the number of assigned spots (descending), then by the residual (ascending). Numbers are written in the invariant culture, so the decimal separator is always a period.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Energy` | double | Beam energy (keV for X-rays and electrons, meV for neutrons) |
| `CameraLength` | double | Camera length (mm) |
| `PixelSizeInMM` | double | Pixel size (mm). Writing it switches the pixel-size unit to mm; reading it returns the value converted to mm without changing the unit <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Pixel size (nm⁻¹). Writing it switches the unit to nm⁻¹; reading it returns the value converted to nm⁻¹ without changing the unit |
| `MaxNumberOfSpots` | int | Maximum number of spots `FindSpots()` may detect |
| `NearestNeighbor` | int | Minimum separation allowed between detected spots (pixels) |
| `FittingRange` | double | Radius of the region around each spot used for peak fitting (pixels) |
| `AcceptableError` | double | Tolerance of the relative *d*-spacing difference when matching spots to reflections (%) |
| `IgnoreProhibitedReflections` | bool | Ignore kinematically forbidden reflections, which can still appear via multiple diffraction. Always `true` for X-rays and neutrons; a value set then takes effect when the source is set back to electrons <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Search for several grains; `False` means a single grain |
| `MaxNumberOfGrains` | int | Maximum number of grain orientations searched when `MultiGrain` is `True` |
| `NumberOfDetectedSpots` | int | Number of detected spots (read-only) |
| `NumberOfCandidates` | int | Number of candidates found by the last `Identify()` (read-only) |

---

## StructureViewer class

Drives the Structure Viewer window from a macro. `SaveImage()` and `Export3DModel()` open the window first when necessary, because the 3D model is built when the window is shown.

| Function | Description |
|---|---|
| `StructureViewer.Open()` | Open the Structure Viewer window |
| `StructureViewer.Close()` | Close the Structure Viewer window |
| `StructureViewer.SaveImage(filename)` | Save the rendered main view as a PNG file, at the pixel size given by the **Size (W×H)** box; omit `filename` to open a dialog |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Export the displayed structure as a 3D model, like **Export 3D model (3MF/STL/GLB)...** in the File menu. The extension selects the format (`.stl` single color / `.3mf` colored by element / `.glb` for on-screen viewing). GLB preserves the current orientation and ignores bond thickening; only `filename` is required. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. The macro uses the print defaults for every format. To match the GLB dialog, set `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Pass `fixedScaleInMMperNm` > 0 to build several models at the same scale. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:StructureViewerClass.Export3DModel) --> `filename` must end with `.stl`, `.3mf` or `.glb` (no dialog is opened); returns an information string with the triangle count and the output dimensions |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential classes

These three image-simulation classes share many members. To avoid repetition, the tables below use placeholders:

- **`#`** : common to **HRTEM**, **STEM** and **Potential**. Replace `#` with `HRTEM`, `STEM`, or `Potential` (e.g. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : common to **HRTEM** and **STEM** only. Replace `$` with `HRTEM` or `STEM`.
- Members written with an explicit class name (`STEM.…` / `HRTEM.…`) belong to that class only. The **Potential** class adds no members of its own; it uses only the `#` members.

### Window control

| Function | Description |
|----------|-------------|
| `#.Open()` | Open the Image Simulator window |
| `#.Close()` | Close the Image Simulator window |
| `#.Simulate()` | Run the simulation with the current settings; raises an error while a STEM calculation is still running |

### Microscope / optics

| Property / Function | Description |
|---------------------|-------------|
| `#.AccVol` | Accelerating voltage (kV) |
| `$.Thickness` | Specimen thickness (nm) |
| `$.Defocus` | Defocus (nm) |
| `$.Cs` | Spherical aberration Cs (mm) |
| `$.Cc` | Chromatic aberration Cc (mm) |
| `$.DeltaV` | Energy spread ΔV, FWHM (eV) |
| `$.Scherzer` | Scherzer defocus (nm, get only) |
| `STEM.ConvergenceAngle` | Convergence semi-angle (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Annular detector inner/outer semi-angle (mrad) |
| `STEM.EffectiveSourceSize` | Effective source size, FWHM (pm) |
| `HRTEM.Beta` | Illumination semi-angle β (radians) |
| `HRTEM.ApertureSemiangle` | Objective-aperture semi-angle (radians) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Objective-aperture shift (radians) |
| `HRTEM.OpenAperture` | Objective aperture open (true/false) |
| `HRTEM.PointResolution` | Point resolution 0.66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, get only; NaN when Cs = 0) |
| `HRTEM.InformationLimit` | Information limit √(πλΔ/2), where the temporal-coherence envelope falls to e<sup>−2</sup> (nm, get only; Δ is the focus spread from Cc and ΔV; NaN when either is 0) |

### Simulation properties

| Property / Function | Description |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Requested number of diffracted (Bloch) waves |
| `#.ImageWidth` / `#.ImageHeight` | Image size (pixels) |
| `#.ImageSize(width, height)` | Set the image size (pixels) |
| `#.ImageResolution` | Image resolution (nm/pixel) |
| `STEM.AngularResolution` | Angular resolution of the convergent beam (mrad). The value must be positive and smaller than `STEM.ConvergenceAngle`. |
| `STEM.SliceThickness` | Slice thickness for TDS calculation (nm), used by the per-direction method only |
| `STEM.Method` | Calculation method: `"auto"` (default; `"shared_matrix"` when it can be used, otherwise `"per_direction"`), `"shared_matrix"` or `"per_direction"`. See [Calculation methods](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Set it first: it returns `TdsKernel` and `HolzBothSides` to their defaults when the method cannot use them (always with `"auto"`) |
| `STEM.HolzLayers` | Shared-matrix method: number of higher-order Laue zones included on each side of the zero-order zone, 0–8; −1 (default) chooses automatically |
| `STEM.ElasticLimit` | Shared-matrix method: largest elastic scattering angle (mrad), from the convergence semi-angle to 523; 0 (default) chooses automatically (larger when EDX maps are calculated) |
| `STEM.HolzBothSides` | Per-direction method only. Include the higher-order Laue zones on both sides of the zero layer in the beam basis (true/false; default true). The candidate beams are closed under g → −g and each pair (g, −g) is ranked by the sum of the estimated importance of its two beams; the ranking fixes the number of beams in each Laue layer, up to about the requested number. For the same number of beams the calculation can take longer than with the one-sided basis. false = the one-sided basis (mainly the Ewald-sphere side), which in tests gave a TDS a few percent too low even with many beams. Not saved |
| `STEM.TdsKernel` | Detector kernel of the TDS calculation: `"default"` (`"momentum"` with the shared-matrix method, `"local"` with the per-direction method), `"momentum"` (shared-matrix method only; uses the individual momenta of the two interfering waves), `"local"` (local approximation; can give negative diffuse intensity in a narrow bright-field detector) or `"midpoint"` (per-direction method only, experimental; the detector ring is shifted by the mean momentum of each beam pair). For anisotropic displacement parameters, `"momentum"` always uses the displacement tensors, `"local"` follows the option **Use the full displacement tensor for absorption**, and `"midpoint"` uses the B value along each reflection. Not saved |
| `STEM.Threads` | Maximum number of threads of the STEM calculation (0 = use the number of available logical processors as the upper limit; default 0). A positive value caps the parallel work, e.g. when other heavy programs run at the same time; the calculation takes longer, but the image does not change (within round-off). Not saved |
| `HRTEM.Mode_LinearImage()` | Use the linear-image (quasi-coherent) model |
| `HRTEM.Mode_TCC()` | Use the TCC (transmission cross coefficient) model |

### Single / serial image mode

| Property / Function | Description |
|---------------------|-------------|
| `$.SingleImageMode()` | Switch to single-image mode |
| `$.SerialImageMode(withThickness, withDefocus)` | Switch to serial-image mode |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Serial thickness: start (nm) / step (nm) / count |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Serial defocus: start (nm) / step (nm) / count |

### Image properties

| Property / Function | Description |
|---------------------|-------------|
| `#.UnitCellVisible` | Show the unit cell (true/false) |
| `#.LabelVisible` | Show the image label (true/false) |
| `#.LabelSize` | Label font size |
| `#.ScaleBarVisible` | Show the scale bar (true/false) |
| `#.ScaleBarLength` | Scale-bar length (nm) |
| `#.GaussianBlurEnabled` | Apply Gaussian blur (true/false) |
| `#.GaussianBlurFWHM` | Gaussian-blur FWHM (pm) |
| `STEM.DisplayBoth()` | Show both elastic and TDS components |
| `STEM.DisplayElastic()` | Show the elastic component only |
| `STEM.DisplayTDS()` | Show the TDS (inelastic) component only |
| `STEM.EdxEnabled` | Enables EDX maps of vacancies created in the available inner shells. To calculate characteristic X-ray photon maps too, select **Line series (Kα, Lα…)** in the STEM window. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Return the raw values of the displayed STEM signal (Both, Elastic, TDS or the selected EDX map) of the last calculation as a one-dimensional `double[]` array in row order (width × height elements, row 0 at the top), before the display normalization and blur. Both, Elastic and TDS are the fraction of incident electrons that reach the detector. `thicknessIndex` and `defocusIndex` (from 0) follow the order of the serial images; omit them for a single image |
| `STEM.BasisSummary()` | Return a summary of the beam basis of the last STEM calculation (the image that `STEM.GetImageValues` reads): the number of beams (and the number requested), the zone axis and its deviation from the incident beam, the beams in each Laue-zone layer l with their in-plane range, the elastic beams centered in the detector ring, the lowest HOLZ ring inside the detector with the number of beams of its band in the basis, and the options used. For the shared-matrix method: the number of incident directions, the number and dimension of the matrices solved, the elastic scattering limit, the Laue zones, the first-order Laue zone ring and the TDS kernel |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Return the raw values of the last HRTEM image as a one-dimensional `double[]` array in row order (width × height elements, row 0 at the top), before the display normalization and blur: the intensity with the incident beam = 1. `thicknessIndex` and `defocusIndex` (from 0) follow the order of the serial images; omit them for a single image; this is the last HRTEM image calculated in the image simulator, and the call fails if the last calculation was not an HRTEM image or did not finish |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Return the conditions of the last STEM or HRTEM calculation as text: crystal (with an identifier of its structure), voltage, requested and actual number of beams (for Shared matrix, the largest number of beams in a matrix), optics, thicknesses and defocus values, crystal orientation, scattering-factor and absorption models, solver, and the settings of the model that differ from the default. These are the conditions used in that calculation, not the current ones; the call fails if the last calculation was of the other kind or did not finish. |

### Save image

| Property / Function | Description |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Save as PNG (dialog if filename omitted) |
| `#.SaveImageAsTif(filename)` | Save as TIFF (dialog if filename omitted) |
| `#.SaveImageAsEmf(filename)` | An explicit filename always saves EMF. If needed, the macro appends `.emf`, even after `.svg` or `.pdf`. Omit the filename to select EMF, SVG or PDF in the dialog. |
| `#.SaveIndividually` | In serial mode, save each image separately (true/false) |
| `#.OverprintSymbols` | Overprint unit cell / labels / scale bar on saved images (true/false) |

---

## Global functions

| Function | Description |
|----------|-------------|
| `ReciPro.ApiVersion` | Macro API revision (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:Macro.Sleep / Macro ctor (addHelp は子クラスのみ)) --> Wait for specified milliseconds. Called as `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## See also

- [20. Macro](index.md)
- [20.2. Examples](2-examples.md)
