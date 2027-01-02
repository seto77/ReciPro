# Built-in Functions

Complete reference of classes and functions available in ReciPro macros.

---

## File class

If you omit `filename`, a dialog opens.

| Function | Description |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Show folder-picker dialog, return selected path; pass `filename` to get the folder that contains it instead |
| `File.GetFileName()` | Show file-picker dialog, return selected path |
| `File.GetFileNames()` | Show multi-file-picker dialog, return list of paths |
| `File.ReadCrystalList(filename)` | Load a crystal list file (*.xml) |
| `File.ReadCrystal(filename)` | Load a CIF/AMC crystal file. If the named file cannot be read, the macro stops with an error |
| `File.ExportAsCIF(filename)` | Export the current crystal as CIF |
| `File.ReadText(filename)` | Read a text file (UTF-8) and return it as a string |
| `File.SaveText(textData, filename)` | Save `textData` to a file (UTF-8) |

---

## Crystal class

Reads the currently selected crystal, and creates and edits crystals.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexes a measured spot pattern: from the d-spacings (Å) of two spots and the angle (degrees) between them, with the direct beam as the vertex, returns the candidate zone axes within the tolerances, best `score` first, as rows `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (calculated values). Defaults: 2 %, 2°, 10 results; `d3` (the distance between the spots as a d-spacing) is an optional check; forbidden spots are excluded unless `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Powder diffraction peaks, one row per reflection: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d in Å, 2θ in degrees, strongest peak = 100), in order of decreasing d; reflections with the same d share the peak number. `radiation` is `'xray'` (default), `'neutron'` or `'electron'`; `wavelengthInAng` 0 means Cu Kα1 for X-rays and 200 kV for electrons (required for neutrons); the range is 2θ ≤ `twoThetaMaxDeg` (default 120°) and d ≥ `dMinInAng` (default 0.8 Å for electrons). Kinematical intensities; for X-rays with the Lorentz-polarization factor and, if `anomalousDispersion` is `True` (default), f′ and f″; reflections forbidden by the space group are left out |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Monte Carlo electron trajectories (the model of the electron trajectory window) in a flat, thick sample of the current crystal's composition and density, at `voltageKv` (5 to 30 kV, default 20), tilt `tiltDeg` (0 to 80°, default 0) and `electrons` electrons (100 to 20000, default 5000). Returns `[penetration depth p50, p90, p95, energy-loss depth p50, p90, p95, energy-loss radius p50, p90, p95, backscatter coefficient, its 95% interval low, high, mean energy of the backscattered electrons (keV), Kanaya–Okayama range]` (lengths in nm, p50 etc. are percentiles). The penetration depth is the deepest point of each electron; the p90 of the energy loss is the depth (or distance from the beam entry point) within which 90% of the energy deposited in the sample lies. The values change slightly from run to run |
| `Crystal.GetAtoms()` | Atoms of the current crystal as an array of objects in the order of the atom list, with `Label`, `Element`, `X`, `Y`, `Z` (fractional coordinates), `Occ` (occupancy), `BIso` (B in Å²; the equivalent value for an anisotropic atom; 0 = not given), `UAniso` (`[U11, U22, U33, U12, U13, U23]` in Å²; `None` for an isotropic atom), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` and `EquivalentPositions` (all equivalent positions `[x, y, z]` in the unit cell). B = 8π²U. If B is not given, the calculations of EBSD and of dynamical Kikuchi lines use 0.5 Å², the others 0 |

### Creating and editing (draft → Commit)

Start a **pending draft**, fill it with the setters, and call `Commit()`: it validates everything and applies the draft as the current crystal (the main window and all open simulators update). A failed `Commit()` reports all validation errors together, changes nothing, and keeps the draft so it can be fixed and committed again.

| Function | Description |
|---|---|
| `Crystal.BeginCreate(name)` | Start a draft for a new crystal |
| `Crystal.BeginEdit()` | Start a draft from the current crystal (cell, space group, atoms and orientation are carried over) |
| `Crystal.LoadCifText(cifText)` | Start a draft from CIF text (the content of a .cif file, not a path) |
| `Crystal.SetName(name)` | Rename the draft |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Cell constants in **Å and degrees**. Omitted arguments do not keep their previous values but are derived from the space-group constraints (for a cubic crystal, `a` alone is enough); explicit values that contradict them raise an error |
| `Crystal.SetSpaceGroup(symbol)` | Space group by symbol (HM short/full or Hall; spaces and `_` are ignored). Append the setting (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) when the group has several — ambiguous symbols raise an error listing the candidates |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Space group by IT number (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) picks among multiple settings |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Add an atom of the asymmetric unit: element symbol, fractional coordinates, occupancy (0 < occ ≤ 1, default 1) and isotropic B in Å² (default 0). Equivalent positions, Wyckoff letters and multiplicities are derived automatically |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Change one atom of the draft. `index` is its zero-based position in `GetAtoms()` right after `BeginEdit()`; atoms added by `AddAtom` follow. Only the arguments you give are changed; their units and ranges are those of `AddAtom`. Giving `bIso` makes the atom isotropic. Other atoms on the same site are not changed, so update them too to keep the sum of the occupancies at 1 or less. For a draft from `LoadCifText`, call `Commit()` and `BeginEdit()` first |
| `Crystal.ClearAtoms()` | Remove all atoms from the draft |
| `Crystal.Commit()` | Validate the draft and apply it as the current crystal |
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

The next `BeginEdit()` starts from the **updated** crystal, so changes accumulate — for absolute scans, read the base values before the loop, as above. To register the committed crystal in the crystal list, call `CrystalList.Add()`. Setting `CrystalList.SelectedIndex` again returns to the crystal in the list.

---

## CrystalList class

| Function / Property | Description |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Get/set selected crystal index |
| `CrystalList.SelectByName(name)` | Select the first exact match (case-sensitive; spaces at both ends are ignored) and return True. A blank or missing name returns False and leaves the selection unchanged |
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
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Set orientation by Euler angles (radians / degrees). `Dir.EulerInDegree` is the same as `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Rotate around arbitrary axis (radians / degrees) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Rotate around zone axis [uvw] (radians / degrees) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Rotate around plane normal (hkl) (radians / degrees) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Set plane normal perpendicular to screen, pointing toward you. `upAxis`: the direction `[u, v, w]` in this plane that points to the top of the screen. If omitted, the axis shown in the main window is used when it lies in the plane; otherwise the top is chosen automatically. For an EBSD specimen, give the surface as the plane and the direction down the slope as `upAxis` |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Set zone axis perpendicular to screen. `upPlaneNormal`: the plane `[h, k, l]` whose normal points to the top of the screen. If omitted, the plane shown in the main window is used when it contains the axis; otherwise the top is chosen automatically |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Get the current orientation as Z-X-Z Euler angles `[phi, theta, psi]` (radians / degrees) |
| `Dir.GetRotationMatrix()` | Get the current rotation matrix as a nine-element array `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — the same convention as `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Set the orientation from nine rotation-matrix elements (validated and re-orthonormalized before use) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Taking the current orientation as the one at the tilts `tiltX`, `tiltY` (degrees) of a double-tilt holder, returns the Tilt X and Tilt Y that bring the zone axis [uvw] (and, if `includeEquivalent`, its equivalent axes, inversion included) along the beam, as rows `[u, v, w, tiltX, tiltY, angle, reachable]` (angles in degrees, `reachable` 1 or 0), reachable ones first and nearest first. The settings are those of the TEM holder simulation window: `tiltXDirection` is the screen direction toward which a positive Tilt X moves the beam over the crystal (default −29°; the rotation axis lies 90° from it), `tiltYPlus` the polarity of Tilt Y, and the limits are ±30° by default (a guide value) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | The zone axes with indices up to `maxIndex` (1–6) that can be reached within the tilt limits, nearest first, in the same rows as `HolderTilts` (default 20 results) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Position of the pole of the plane (i1 i2 i3) (`isPlane` True, default) or of the direction [i1 i2 i3] of the current crystal on a stereographic projection centered on the direction [`centerU` `centerV` `centerW`] (default [001]), as `[x, y, angle from the center, azimuth, upper]`. x and y are on the unit circle of the projection (right and up positive), angles in degrees, the azimuth counterclockwise from right (NaN at the center), upper 1 (viewer's side) or 0 (far side, plotted at the mirror position). Wulff (equal-angle) by default, Schmidt (equal-area) when `schmidt` is True. Up is the c axis projected on the picture (the b axis when the center is along c), independent of the main window's orientation |

Euler angles are not unique at θ = 0 or 180°: `GetEuler()` may return other numbers than those given to `Euler()`, for the same orientation. To save and restore the orientation exactly, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. The full convention is described in [4. Rotation Geometry](../4-rotation-geometry.md).

---

## DifSim class

### Window control

`DifSim.Open()` / `DifSim.Close()`

### Wave source

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Energy` | double | Energy (keV for X-rays and electrons, meV for neutrons) |
| `Wavelength` | double | Wavelength (nm) |
| `Thickness` | double | Specimen thickness (nm) |
| `NumberOfDiffractedWaves` | int | Number of Bloch waves |
| `PrecessionAngle` | double | Half-apex angle of the precession cone in precession (electron) mode (mrad) |
| `PrecessionSteps` | int | Number of beam directions on the precession cone. 0 = automatic (default), set from the precession angle and the thickness |
| `CameraLength2` | double | Camera length (mm) |
| `ExcitationError` | double | Spot radius (nm⁻¹): in kinematical/excitation mode, `SpotInfo()` exports reflections with \|Sg\| within this value |
| `SkipRendering` | bool | Effective only in dynamical mode (`Calc_Dynamical()`): the calculation still runs (`SpotInfo()` is valid), but the spots are not drawn on the screen. Saved images do contain them |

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
| `Foot(x, y)` | Position (mm) of the foot of the perpendicular from the sample to the detector, measured from the image centre; the image centre itself is at detector coordinates (−x, −y). Turns **Fix** off |

### Holder tilts and CBED

| Function | Description |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Set absolute X and Y tilts (degrees) and return the applied pair. The direction and polarity follow Dir.HolderTilts. With `linkOnly=True` the current orientation is assigned to those readings without rotating the crystal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Same, all angles in radians. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Set the convergence semi-angle and step (mrad), first thickness (nm) and beam count. Omit endNm for one thickness. For a series, stepNm must divide the range exactly. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Open the electron diffraction window, run CBED and wait. Returns the number of thicknesses and displays the first |
| `SelectCBEDThickness(index)` | Display the thickness at the zero-based index and return its value in nm |
| `CBEDDiskInfo()` | Return the mean and maximum intensity of each disk at each thickness as CSV text, with the indices, `d(nm)` (`Infinity` for the direct beam) and the components of **g**. `ThicknessIndex` is the number to give to `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Number of pixels across a disk, n (2 × `convergenceMrad` / `angularStepMrad`, rounded up) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Return the intensities of one disk as an array of n × n values, row by row from the top and from left to right: `values[row * n + column]`. Pixels outside the circle are NaN. In sin θ, the pixel spacing is 2 sin α/(n − 1) (α: convergence semi-angle), and the center is at (n − 1)/2, so the outermost pixels lie slightly outside α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Samples across a disk 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

The last three return the results of `SimulateCBED()`; call them while the CBED window is open. The intensities are for an incident wave of intensity 1 in each direction, before overlapping disks are added. With LACBED, only the 000 disk is available. Call `Source_Electron()` before setting `Energy`. The **Weak-beam correction** setting of the CBED window also applies to macros.

The following macro replaces part of the Mg on the M1 site of forsterite by Fe and saves the disk intensities for each composition.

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

If you omit `filename`, a dialog opens.

| Function | Description |
|----------|-------------|
| `SaveAsTif(filename)` | Save the displayed colors and overlays as a TIFF image |
| `SaveAsEmf(filename)` | Save the rendered pattern and overlays as an enhanced metafile (SVG or PDF if the filename ends in `.svg` or `.pdf`) |
| `SaveAsPng(filename)` | Save current pattern as PNG |
| `RunInfo()` | Return the conditions of the current pattern as text: crystal, voltage or wavelength, thickness, number of beams, crystal orientation, models, and detector geometry. `SaveAsPng` and `SaveAsTif` record the same conditions in the file. In CBED mode, these are the conditions of the calculated disks |
| `SpotInfo()` | Get the spot data as a CSV string. In dynamical SAED, φ is the complex exit-surface amplitude. In PED, `φ_re` is the square root of the orientation-averaged intensity and `φ_im` is zero |

Example: save TIFF images at 10, 20 and 30 nm for the current crystal.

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

Drives [Spot ID v2](../11-spot-id-v2.md) from a macro, without touching the window. `FindSpots()` and `Identify()` return only once the work has finished.

### Window control

`SpotID.Open()` / `SpotID.Close()`

### Wave source

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Workflow

| Function | Description |
|----------|-------------|
| `SpotID.LoadFile(filename)` | Load a file as **File > Load** does: `.csv` is read as a spot list (an image must be loaded first), any other extension as a diffraction pattern image (dm3, dm4, mrc, ipa, tif and other supported formats). Omit `filename` to open a file dialog |
| `SpotID.FindSpots()` | Detect the spots in the loaded image and fit them, as the **Detect & fit spots** button does |
| `SpotID.Identify()` | Search for orientations that explain the detected spots, as the **Identify spots** button does, and return the number of candidates. The crystals tested are those selected in the crystal list of the main window. Returns 0 without searching when no image is loaded, fewer than two spots are registered or no crystal is selected |
| `SpotID.CandidateList()` | Return the candidate orientation list as CSV text |
| `SpotID.SpotList()` | Return the observed spots as CSV text, with the same columns as the **Save** button of **Spot information**. Pair it with `File.SaveText()` to write a file that `LoadFile()` can read back |

`CandidateList()` gives, for each candidate: crystal name, the Z-X-Z Euler angles (deg), the nine rotation-matrix elements R11–R33 (crystal frame to laboratory frame, applied to column vectors), the mean-squared residual (nm⁻²), and the assignment of observed spots to *hkl* indices. Candidates come ordered by the number of assigned spots (descending), then by the residual (ascending). The decimal separator is always a period.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Energy` | double | Beam energy (keV for X-rays and electrons, meV for neutrons) |
| `CameraLength` | double | Camera length (mm) |
| `PixelSizeInMM` | double | Pixel size (mm). Writing it switches the pixel-size unit to mm; reading it does not |
| `PixelSizeInNMinv` | double | Pixel size (nm⁻¹). Writing it switches the unit to nm⁻¹; reading it does not |
| `MaxNumberOfSpots` | int | Maximum number of spots `FindSpots()` may detect |
| `NearestNeighbor` | int | Minimum separation allowed between detected spots (pixels) |
| `FittingRange` | double | Radius of the region around each spot used for peak fitting (pixels) |
| `AcceptableError` | double | Tolerance of the relative *d*-spacing difference when matching spots to reflections (%) |
| `IgnoreProhibitedReflections` | bool | Ignore kinematically forbidden reflections, which can still appear via multiple diffraction. Always `true` for X-rays and neutrons; a value set then takes effect when the source is set back to electrons |
| `MultiGrain` | bool | Search for several grains; `False` means a single grain |
| `MaxNumberOfGrains` | int | Maximum number of grain orientations searched when `MultiGrain` is `True` |
| `NumberOfDetectedSpots` | int | Number of detected spots (read-only) |
| `NumberOfCandidates` | int | Number of candidates found by the last `Identify()` (read-only) |
| `SearchIncomplete` | bool | Whether the last `Identify()` examined only part of the orientations that fit, because there were too many (large unit cells, or a wide `AcceptableError`), so that others may fit equally well (read-only) |

---

## StructureViewer class

`SaveImage()` and `Export3DModel()` open the window first when necessary.

| Function | Description |
|---|---|
| `StructureViewer.Open()` | Open the Structure Viewer window |
| `StructureViewer.Close()` | Close the Structure Viewer window |
| `StructureViewer.SaveImage(filename)` | Save the rendered main view as a PNG file, at the pixel size given by the **Size (W×H)** box; omit `filename` to open a dialog |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Export the displayed structure as a 3D model, like **Export 3D model (3MF/STL/GLB)...** in the File menu. Only `filename` is required; its extension selects the format (`.stl` single color / `.3mf` colored by element / `.glb` for on-screen viewing; no dialog is opened). GLB preserves the current orientation and ignores bond thickening. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (for every format; to match the GLB dialog, set `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Pass `fixedScaleInMMperNm` > 0 to build several models at the same scale. Returns a string with the triangle count and the output dimensions |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential classes

These classes share many members, so the tables below use placeholders:

- **`#`** : common to **HRTEM**, **STEM** and **Potential**. Replace `#` with the class name (e.g. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : common to **HRTEM** and **STEM** only.
- Members written with an explicit class name (`STEM.…` / `HRTEM.…`) belong to that class only. **Potential** has no members of its own.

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
| `#.NumberOfDiffractedWaves` | Requested number of diffracted (Bloch) waves (not used by `"shared_matrix"` of STEM) |
| `#.ImageWidth` / `#.ImageHeight` | Image size (pixels) |
| `#.ImageSize(width, height)` | Set the image size (pixels) |
| `#.ImageResolution` | Image resolution (nm/pixel) |
| `STEM.AngularResolution` | Angular resolution of the convergent beam (mrad). 0 (default) is automatic; a specified value must be 0.001–1 and smaller than `STEM.ConvergenceAngle`. See **Angular resolution** in [STEM simulation](../9-hrtem-stem-simulator/2-stem-simulation.md) for what each does |
| `STEM.SliceThickness` | Slice thickness for TDS calculation (nm), used by the per-direction method only |
| `STEM.Method` | Calculation method: `"auto"` (default; uses `"shared_matrix"`, or `"per_direction"` if an option that only `"per_direction"` has is set), `"shared_matrix"` or `"per_direction"`. See [Calculation methods](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Set it first: it returns `TdsKernel` and `HolzBothSides` to their defaults when the method cannot use them (always with `"auto"`) |
| `STEM.HolzBothSides` | Per-direction method only. Include the higher-order Laue zones on both sides of the zero layer in the beam basis (true/false; default true). See [Beam selection in Per direction mode](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = mainly the Ewald-sphere side only, which in tests gave a TDS a few percent too low even with many beams. Not saved |
| `STEM.TdsKernel` | Per-direction method only. Detector kernel of the TDS calculation: `"default"` (the same as `"local"`), `"local"` (local approximation; can give negative diffuse intensity in a narrow bright-field detector) or `"midpoint"` (experimental; the detector ring is shifted by the mean momentum of each beam pair). For anisotropic displacement parameters, `"local"` follows the option **Use the full displacement tensor for absorption**, and `"midpoint"` uses the B value along each reflection. Not saved |
| `STEM.Threads` | Maximum number of threads of the STEM calculation (0, default = the number of available logical processors). Use a positive value, for example, when other heavy programs run at the same time; the image does not change (within round-off). Not saved |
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
| `STEM.EdxEnabled` | Calculate EDX maps (vacancies created in each inner shell). To calculate characteristic X-ray photon maps too, select **Line series (Kα, Lα…)** in the STEM window |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Return the values of the displayed STEM signal (Both, Elastic, TDS or the selected EDX map) of the last calculation as a one-dimensional array in row order (width × height elements, row 0 at the top), before the display normalization and blur. Both, Elastic and TDS are the fraction of incident electrons that reach the detector. `thicknessIndex` and `defocusIndex` (from 0) follow the order of the serial images; omit them for a single image |
| `STEM.BasisSummary()` | Return a summary of the beam basis of the last STEM calculation. Per direction: the number of beams (requested and actual), the zone axis and its deviation from the incident beam, the beams in each Laue-zone layer l with their in-plane range, the elastic beams centered in the detector ring, the lowest HOLZ ring inside the detector with the number of its beams in the basis, and the options used. Shared matrix: the number and period of the layers of atoms, the number and spacing of the incident directions for which the waves in the crystal were calculated, and the atoms whose thermal vibration was limited |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Return the values of the last HRTEM image (intensity with the incident beam = 1) in the same form as `STEM.GetImageValues`. The call fails if the last calculation was not an HRTEM image or did not finish |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Return the conditions used in the last STEM or HRTEM calculation (not the current settings) as text: crystal (with an identifier of its structure), voltage, requested and actual number of beams (not for Shared matrix), optics, thicknesses and defocus values, crystal orientation, scattering-factor and absorption models, solver, and the model settings that differ from the default. The call fails if the last calculation was of the other kind or did not finish |

### Save image

| Property / Function | Description |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Save as PNG (dialog if filename omitted) |
| `#.SaveImageAsTif(filename)` | Save as TIFF (dialog if filename omitted) |
| `#.SaveImageAsEmf(filename)` | An explicit filename always saves EMF; `.emf` is appended if missing, even after `.svg` or `.pdf`. Omit the filename to select EMF, SVG or PDF in the dialog |
| `#.SaveIndividually` | In serial mode, save each image separately (true/false) |
| `#.OverprintSymbols` | Overprint unit cell / labels / scale bar on saved images (true/false) |

---

## EBSD class

Finds the orientation of the current crystal that best explains a measured EBSD pattern, and calculates the pattern of the current orientation. The orientation is found in the same way as in [Orientation from a measured EBSD pattern](4-ai-mcp.md#ebsd-image). See there for the images that can be used, the meaning of the verdicts, and the errors that a single pattern may not reveal (phase, tilts, left-right flip).

| Function | Description |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Return the orientations that fit the pattern. The arguments from `voltageKv` on can be omitted. If the crystal, the voltage or the specimen tilt differs from the previous call, the master pattern is calculated first (one or two minutes), so when you compare several phases on many images, put the loop over the phases outside |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Calculate the pattern of the current crystal in its current orientation and save it as `.tif` (32-bit values), `.csv` (values) or `.png` (for viewing; the smooth background is subtracted and the gray scale is stretched for each image). The orientation is that of the crystal relative to the specimen, so do not add the specimen tilt to it. `width` and `height` are the numbers of pixels of the detector (32 to 2048). The values include the smooth background and are in arbitrary units: compare them only between orientations of the same crystal calculated with the same arguments. Pixels that no electron reaches are 0. The other arguments and the time for the master pattern are as for `FitOrientation` |

| Argument | Description |
|----------|-------------|
| `filename` | Image file of the pattern |
| `pixelSizeInMM` | Pixel size on the detector (mm): detector width ÷ image width. It is larger for a binned image |
| `patternCenterX`, `patternCenterY` | Pattern center from the left and the **top** edges, as fractions of the image width and height. If your EBSD program counts from the bottom, give 1 − y |
| `distanceInMM` | Distance from the specimen to the detector (mm) |
| `voltageKv` | Accelerating voltage (kV, default 20) |
| `sampleTiltDeg` | Specimen tilt (degrees, default −70). The usual tilt of 70° toward the detector is −70 |
| `detectorTiltDeg` | Detector tilt from the horizontal (degrees, default 90 = vertical) |
| `flipLeftRight` | `True` if the image is mirrored left to right compared with the view from the detector toward the specimen (default `False`) |
| `refineDetector` | Refine the detector position too (default `True`). This takes about ten times as long: for several images of the same geometry, refine it on one image, then give the refined values to the others with `False` |
| `maskRadius`, `maskColumn`, `maskRow` | To use only the inside of a circle: its radius and its center (pixels; the top-left pixel is 0, 0). Radius 0 (default) uses the whole image. If the center is omitted, it is the center of the image |
| `figureFilename` | PNG file for a figure of the measured and the fitted pattern side by side. For the second and later candidates, `_2`, `_3`, … is added before the extension; files left from an earlier call are not deleted, so see `FigurePaths`. If omitted, no figure is saved |

| Result | Description |
|----------|-------------|
| `Status` | Verdict: `"found"`, `"ambiguous"` or `"not_found"` |
| `Warning` | Codes of warnings as one string, separated by `"; "` (empty if there is none): `"EBSD_ORIENTATION_AMBIGUOUS"` = another orientation fits almost as well, `"EBSD_FIT_NOT_CLEAR"` = the fit is not clear enough, `"EBSD_DETECTOR_AT_LIMIT"` = the detector position reached the end of its range, `"IMAGE_SATURATED"` = the image may be saturated |
| `PatternWidth`, `PatternHeight` | Width and height of the image (pixels) |
| `FigurePaths` | Files of the saved figures, in the order of `Candidates` |
| `Candidates` | Array of the candidate orientations, best first (empty for `"not_found"`). Each candidate has the following items |
| `Rotation` | Nine elements of the rotation matrix (crystal frame to specimen frame). If you pass them to `Dir.SetRotationMatrix()`, the EBSD simulator draws the pattern of this orientation, provided that it has a master pattern of the crystal; give it the same specimen tilt and detector settings. In the main window, the surface normal of the specimen then points toward the viewer |
| `Rmse`, `Correlation` | Misfit between the measured and the calculated pattern (in gray levels of the image) and their correlation coefficient |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Pattern center and distance after the refinement, in the same form as the arguments |
| `DetectorX`, `DetectorY`, `DetectorZ` | Position of the detector center after the refinement (mm): the X, Y and Z of the EBSD simulator |

The following macro fits the current crystal to the selected images and saves the results and the calculated pattern after each image.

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

## Global functions

| Function | Description |
|----------|-------------|
| `ReciPro.ApiVersion` | Macro API revision (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → `STEM.HolzLayers`, `STEM.ElasticLimit` and the `"momentum"` choice of `STEM.TdsKernel` were removed; `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` and `EBSD.FitOrientation` were added |
| `ReciPro.Sleep(ms)` | Wait for specified milliseconds |

---

## See also

- [20. Macro](index.md)
- [20.2. Examples](2-examples.md)
