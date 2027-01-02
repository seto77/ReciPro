# Spot ID v2

**Spot ID v2** detects, fits and indexes diffraction spots on an experimental diffraction image. To search for zone axes from spot distances and angles entered as numbers, use [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-en-auto/FormSpotIDV2.png)

---

## Keyboard & mouse shortcuts

Pan and zoom use ReciPro's standard [image-view navigation](21-shortcuts.md#image). The operations below are added to it; they are also listed in the window's **Shortcut hints** menu.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left double-click the image | Add a spot at that point (peak-fitted) |
| <kbd>CTRL</kbd> + Left double-click | Add a spot and mark it as the direct (000) beam |
| Left-click a spot | Select the nearest spot |
| <kbd>CTRL</kbd> + Right-click a spot | Delete the nearest spot |
| <kbd>CTRL</kbd> + arrow keys | Nudge the selected spot by one screen pixel |
| Hold <kbd>SHIFT</kbd> and left-click three spots in turn | Measure the angle on the image: end → vertex → end (e.g. ∠6–0–8 = 89.73°). The value appears on the image and in the status bar. <kbd>SHIFT</kbd> + left-click away from every spot, or <kbd>ESC</kbd>, clears it |
| Double-click a spot's number in the table | Zoom to that spot (×2) |

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## File menu

Opens a diffraction image (drag and drop also works). TIFF images may be uncompressed or LZW-, Deflate (zip)- or PackBits-compressed. For a Gatan DM3/DM4 file calibrated in nm⁻¹, the radiation is set to electrons and the accelerating voltage and the pixel size (nm⁻¹) are read from the file.

**Save** writes the displayed image as a PNG or an Enhanced Metafile (EMF); **Copy** places it on the clipboard as a bitmap or an Enhanced Metafile.

**Save ▸ Candidate list (CSV)...** exports the orientation candidates found by the indexing, and **Copy ▸ Candidate list (TSV)** puts the same table on the clipboard: one row per candidate × grain, with the rank, the grain index, the crystal name, the ZXZ Euler angles (°), the nine rotation-matrix elements, the mean-squared residual (nm⁻²), the number of assigned spots and the spot → (hkl) assignments. The CSV always uses a period as the decimal separator.

---

## Optics

![Optics](../assets/cap-en-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Incident source

Select the radiation type (X-ray / electron / neutron) and set the energy or wavelength.

### Camera length / Pixel size

The camera length (mm) and detector pixel size (mm or nm⁻¹). With the unit nm⁻¹ the camera length is not used, and its box is disabled. Changing the wavelength, the camera length or the pixel size keeps the spot positions (pixels) and recalculates their *d*-spacings.

The window position and the calibration (source, energy, camera length, and the pixel-size unit and value) are kept for the next start; opening an image file that carries a calibration overwrites them.

**Show Debye rings** (default off) draws the Debye rings of the crystals selected in the main window (several crystals in different colours), centred on the direct spot and with the current calibration; rings of reflections forbidden by the extinction rules are not drawn. **Show guide circles** (default on) draws guide circles on the pattern.

---

## Spot information

![Spot information](../assets/cap-en-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Detect & fit spots**: Find candidate spots at negative local minima of the image Laplacian, then fit each peak.
- **Number**: The maximum number of spots to detect.
- **Nearest neighbor**: Spots closer than this distance (px) are rejected as duplicates.
- **Fitting range (radius)**: The radius (px) of the circular region used to fit each spot's peak. Pixels inside this circle are fitted with a pseudo-Voigt function.
- **Apply to all**: Sets the fitting radius of every spot to the current **Fitting range (radius)** value.
- **Delete / Clear all spots**: Remove the selected spot, or all detected spots.
- **Save** / **Copy**: Save the spot table to a CSV file (always with a period as the decimal separator), or copy it to the clipboard as tab-separated text. To read a CSV back, load an image first and use **File ▸ Load...**; the spots are added to those already listed. The first line of the CSV starts with `Direct_v2` (`Direct_v2_mixed` if the table contains spots read from an older file). Older CSV files from before v.4.955 (first line `Direct,`) can still be loaded, but their A and η keep the old definition; refit the spots to compare intensities.
- **Re-fit all**: Re-fit the positions and intensities of all detected spots.
- **Show symbols** / **Show numbers**: Show marker symbols / numbers on the observed spots (both on by default).
- **Global fit**: Fit the background of the whole image, subtract it, and recalculate the integrated spot intensities. The direct spot (000) must be assigned. Spot positions and shapes are retained (experimental).
- **Donut**: Subtract the average of an annular ring around each spot as the local background and recalculate the integrated intensities (experimental); the adjacent box sets the width (px) of the ring.
- **Details of the spot**: Opens a window with details of the currently selected spot.
- **Details of the fitting function** (off when the window opens): Show a figure of the two-dimensional pseudo-Voigt function and its parameters (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y) used in the spot table. A is the integral of the background-subtracted pseudo-Voigt function over the whole plane; **Global fit** and **Donut** replace it with the sum of background-subtracted pixel intensities in the circular region. η is the fraction of the Lorentzian part in the integrated intensity (0–1).

![Details of the spot](../assets/cap-en-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-en-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identify spots**: Find the best-matching crystal and zone axis. While the search runs, a **Stop** button takes its place. It needs a loaded image, at least two spots and at least one crystal selected in the crystal list of the main window (multiple selection is enabled while Spot ID v2 is open). The crystal selected in the main window is used with the values as currently edited there.
- **Acceptable error**: Relative d-spacing tolerance in % (0.1–10, default 2). For a tolerance of *p* %, the angle tolerance between spots is ½ arcsin(*p*/100) rad (about 0.573° for the default 2 %).
- **Ignore prohibited reflections** (default off; electron diffraction only): When checked, all reflections forbidden by lattice centring, screw axes and glide planes are excluded from the candidates. When unchecked, only the absences due to lattice centring (I, F, A, B, C, R) are excluded, so screw/glide-forbidden reflections that can appear through multiple diffraction remain candidates. For X-rays and neutrons all absent reflections are always excluded, and the box cannot be changed.
- **Single grain / Multiple grains**: Search for a single orientation (single crystal), or for several orientations (a polycrystalline / multi-grain region). For multiple grains, **Max. num. of grains** sets the upper limit on the number of grains to search for.
- **Show zone axis** / **Show symbol** / **Show label**: Overlay the zone axis and the symbols / index labels of the calculated spots.
- **Refine thickness & direction (only for SAED)**: Refine the specimen thickness (nm) and the beam direction of the selected grain by matching the observed spot intensities to dynamical (Bloch-wave) calculations. It requires **Electron** as the source, and the selected grain must match the crystal in the main window. It cannot be interrupted, and the window is disabled until it finishes.
    - **Diffracted waves** (1–2048, default 400): the requested number of beams.
    - **Search angle range** (mrad, 1–10, default 2): the nominal angular radius of the search around the current orientation. The step is 1/15 of this value.
    - Thicknesses of 50–549 nm are tried in 1 nm steps. The pair that minimises Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a: best scale factor) over the spots that match a unique calculated reflection is taken.
    - The grain is tilted to the best beam direction, preserving the in-plane rotation. If the same crystal is still selected at completion, its orientation is updated in the main window and the thickness is passed to the Diffraction simulator. Changing the crystal structure or the options of the scattering factors and the absorption during the calculation invalidates the result.
    - The status bar shows thickness, tilt in mrad, residual and, when applied to the main window, the zone axis. It also warns when the best tilt reaches or exceeds the specified angle, because the optimum may lie outside it: run the refinement again (centred on the refined orientation) or widen the range.
- **Results**: The best matches are displayed with crystal name, zone axis [uvw], and individual spot indices (hkl). Selecting a single grain row also sets its crystal and orientation in the main window. While the main window has edits that are not registered in the list, the crystal is not switched, and the orientation is set only when the crystal there is the same as the one identified. If all the spots belong to one zone, the orientation rotated by 180° about the zone axis (indices of opposite sign) matches equally well; both are listed unless they are equivalent by symmetry.

---

## See also

- [Spot ID v1](10-spot-id.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Main window](0-main-window.md)
- [Keyboard & mouse shortcuts](21-shortcuts.md)
