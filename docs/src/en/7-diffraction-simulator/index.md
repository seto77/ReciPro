---
title: Diffraction Simulator
---

# Diffraction Simulator

**Diffraction Simulator** simulates single-crystal X-ray, neutron, and electron diffraction patterns.

![Diffraction Simulator](../../assets/cap-en-auto/FormDiffractionSimulator.png)

The drawing area for the diffraction pattern is on the left and the **Simulation settings** panel on the right. The combination of wave source and optics determines the mode (X-ray diffraction, neutron diffraction, SAED, PED, CBED), and the right-hand panels change accordingly.

---

## How this page and the mode pages divide the work

This page covers the operations common to every mode. For the items in **Simulation settings**, see the page of each mode in the [Mode quick reference](#mode-quick-reference).

The **ALCHEMI simulator** is not a mode but a child window opened from the **Options** menu ([ALCHEMI Simulation](4-alchemi-simulation.md)).

Hiding the Diffraction Simulator also hides all of its child windows. When it is shown again, only the CBED window (in convergence mode) reopens by itself.

---

## Mode quick reference

| Wave source | Optics | Mode | Page |
|------------|--------------------|------|------|
| Electron | Parallel beam | SAED (selected-area electron diffraction) | [SAED Simulation](1-saed-simulation.md) |
| Electron | Precession (electron) | PED (precession electron diffraction) | [PED Simulation](2-ped-simulation.md) |
| Electron | Convergence (electron) | CBED (convergent-beam electron diffraction) | [CBED Simulation](3-cbed-simulation.md) |
| X-ray | Parallel beam | X-ray diffraction | [X-ray Diffraction Simulation](5-x-ray-neutron-diffraction.md) |
| X-ray | Precession (X-ray, ZOLZ) | Precession X-ray (precession camera) | [X-ray Diffraction Simulation](5-x-ray-neutron-diffraction.md) |
| X-ray | Back Laue (X-ray) | Back-reflection Laue | [X-ray Diffraction Simulation](5-x-ray-neutron-diffraction.md) |
| Neutron | Parallel beam | Neutron diffraction | [neutron section of X-ray Diffraction Simulation](5-x-ray-neutron-diffraction.md) |

> **Note**: Changing the wave source always resets the optics to **Parallel beam**. Selecting **Precession (electron)** or **Convergence (electron)** automatically switches the intensity calculation to **Dynamical theory**. **Dynamical theory** is offered only for electrons (selecting X-ray or neutron falls back to **Kinematical & exc. error**).

---

## Keyboard & mouse shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag near the centre | Tilt the crystal |
| Left-drag the outer area | Spin the crystal about the beam axis |
| Left double-click a spot | Show reflection details (index, *d*, structure factor, excitation error) |
| Middle-drag | Pan the pattern |
| <kbd>CTRL</kbd> + Middle-drag | Move the detector centre (when the detector area is shown) |
| Mouse wheel | Zoom in / out by ×2 per notch; the point under the cursor is brought to the centre of the view (with **Fix** ticked, the fixed centre is kept) |
| Right-click | Zoom out (×1/1.2) |
| Right-drag a box | Zoom in to the selected region |
| Right double-click the status bar | Copy a text summary of the current settings (crystal and Euler angles, source, optics, intensity calculation, detector geometry and so on) |
| Right double-click a lit layer button (**Spots** / **Kikuchi lines** / **Debye rings** / **Scale**) | Blink that layer on and off |

This list is also in the window's **Shortcut hints** menu. The crystal rotation shortcuts of the main window (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + arrow keys) work here too.

→ See **[21. Keyboard & mouse shortcuts](../21-shortcuts.md)** for every window, including the child windows.

---

## Main area

### Mouse position

The **Mouse position:** line above the pattern shows, for the cursor position, *d* and *d*⁻¹ (in nm and nm⁻¹ or Å and Å⁻¹, following the main window's length unit) and 2θ (in degrees and in rad, or mrad below 0.1 rad). Ticking **Details** adds the detector coordinates (mm, origin = foot of the perpendicular from the sample), the real-space coordinates (mm, origin = crystal) and the reciprocal-space coordinates (nm⁻¹). In Back Laue mode the *d* and reciprocal-space values are shown as "-", and 2θ is the scattering angle (180° at the beam hole in the centre, decreasing outward).

---

## File menu

![File menu](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Menu item | Description |
|-----------|-------------|
| **Save image** | Save the displayed diffraction pattern, **As image (PNG format)** or **As metafile (EMF/SVG/PDF)**. The file type in the save dialog chooses the metafile format. Spots, indices and labels are kept as vectors; in PDF some text can be converted to outlines. PNG files also record the calculation conditions as text (*Description*). |
| **Save detector area** | Save only the detector area (PNG / EMF / SVG / PDF) on the detector's pixel grid. Shown only while the detector area is displayed. If an overlapped image is loaded, you are asked whether to include it. |
| **Save CBED disks** | CBED mode only: save the computed disks **As individual images (PNG / TIFF format)** or **as collective image (PNG / Tiff format)**. Always the CBED disks, also while the detector area is displayed. TIFF holds the calculated intensity (incident beam = 1), regardless of the brightness and γ settings; PNG holds the displayed colors. Both record the calculation conditions as text. |
| **Copy** | Copy the displayed image to the clipboard (**as image** / **as metafile (EMF)**). |
| **Copy detector area** | Copy the same area as **Save detector area** to the clipboard. |
| **Copy CBED disks** | CBED mode only: copy the disks **as collective image**. |
| **Save movie** | Record a movie of the **Diffraction pattern** or of the **Reciprocal space** view. |
| **Page setup / Print preview / Print** | Print the displayed pattern. |

### Preset

![Preset menu](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Sets only the radiation and its energy: **Electron 300 kV**, **Electron 200 kV**, **Electron 120 kV**, **X-ray 30 keV**, **X-ray 20 keV**, **X-ray 17.48 keV (MoKα₁)** and **X-ray 8.048 keV (CuKα₁)** (the last two select the Mo and Cu Kα₁ lines, respectively).

### Options and Help menus

| Menu item | Description |
|-----------|-------------|
| **Options > Dynamic compression** | Opens the [Dynamic compression](#dynamic-compression) window (together with the detector-geometry window). |
| **Options > ALCHEMI simulator...** | Opens the [ALCHEMI simulator](4-alchemi-simulation.md). |
| **Help > Basic concept of Bethe's method** | Opens the [Bloch-wave appendix](../appendix/a3-bloch-wave/index.md) of the online manual in the browser. |

---

## Toolbar {#toolbar}

![Toolbar](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Button | Description |
|--------|-------------|
| Spots / Kikuchi / Debye / Scale | Show / hide each layer |
| Index / d / 1/d / Distance / 2θ / χ / Excitation error / Intens. | Choice of label attached to each spot |

---

## Screen and detector information

### Screen

![Screen](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Item | Description |
|------|-------------|
| **Resolution** | The size of one screen pixel, in **mm/px** (on the detector plane) or **nm⁻¹/px** (selectable; default 0.08 mm/px). It is a display scale, so it need not be the actual detector pixel size, and it changes when you zoom with the mouse. |
| **Size (W×H)** | Pixel width and height of the drawing area. The upper limit depends on your display resolution. |
| **Set the center to / Fix** | Puts the centre of the drawing area on the **perpendicular foot**, the **direct spot**, or the **detector** centre (the last only when a detector area is defined). With **Fix** ticked (default) the centre stays there and mouse panning is disabled. |
| **Horizontal flip / Vertical flip / Negative image** | Horizontal and vertical flips and colour inversion, to match the orientation or contrast of an experimental image. **Negative image** does not invert the crystal colours, the colour scales of the Gaussian display, the 3-D view or an overlapped image. |
| **Reciprocal space** | Opens a 3-D view of the Ewald sphere and the reciprocal-lattice points beside the pattern, showing which reflections are excited. Its **Options** panel sets the colours (spots near / away from the Ewald sphere, Ewald sphere, origin, direction guide), the 3-D spot radius (nm⁻¹), the relative-intensity threshold (%), transparency of spots away from the Ewald sphere, labels, and the view direction (arrow buttons with an angular **Step**, **Reset view**). |

### Detector (camera length)

![Detector (camera length)](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Camera length 2** : Distance (mm) from the sample to the foot of the perpendicular dropped on the detector plane (default 1000 mm). It equals the usual camera length when the detector is not tilted (τ = 0).
- **Details** : Opens the [Detector geometry](#detector-geometry) settings window.

### Misc

![Misc](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Rotation sensitivity** : Amount of crystal rotation per pixel of mouse drag.
- **TEM holder simulation** : Opens the window described in the next section.

---

## TEM holder simulation

![TEM holder simulation](../../assets/cap-en-auto/FormDiffractionSimulatorHolder.png)

Setting the tilt angles of a double-tilt **TEM holder** (**Tilt X** = primary, **Tilt Y** = secondary rotation) updates the diffraction pattern and the crystal orientation. The reachable orientations can be shown on a stereonet.

- **Link to current direction** : takes the current crystal orientation as the holder's reference at the given Tilt X / Tilt Y.
- **TEM-specific settings** : the direction on the stereonet toward which a positive Tilt X moves the holder marker (default −29°; the Tilt X rotation axis lies 90° from it) and the polarity of Tilt Y (+: a positive Tilt Y moves the marker 90° counterclockwise from that direction).
- **↻ rotate 180°** : turns the crystal by 180° about the beam, even when an axis or plane is fixed in the main window.
- **Left double-click on the stereonet** : sets the holder tilt to that point.
- **Enable arrow keys** : when ticked, ←/→ step Tilt X and ↑/↓ step Tilt Y while this window is active (step 0.1–2°, default 0.2°).

If the crystal or its orientation was changed in another window, the orientation and tilt at that moment become the new reference when this window is shown again or when Tilt X / Tilt Y is changed.

---

## Drawing overlay tabs {#drawing-overlay-tabs}

The Kikuchi-line, Debye-ring and scale tabs are active when the respective layer is enabled on the toolbar.

### General

![General tab](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Sets the label **Text size**, and the colours of the label **Text**, the **Foot of the perpendicular from the sample** marker, the **Direct position** marker and the **Background** (the two markers can be switched off). Spot colours are set in **Appearance** of each mode.

### Kikuchi lines

![Kikuchi tab](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Kikuchi tab (Dynamical mode)](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- **Reflection selection** : Choose which reflections generate the Kikuchi lines. Either **Structure factor** (the **Top** *N* reflections by $\lvert F_{hkl}\rvert$, including any consecutive symmetry-equivalent reflections at the cutoff; 1–1000, default 100) or **1/d cutoff** (all reflections whose 1/d is below the threshold; 0–100 nm⁻¹, default 10).
- **Mode** : How the Kikuchi lines are drawn (default **Kinematical**).
    - **Geometric** : all selected lines in a single fixed colour.
    - **Kinematical** : line darkness follows the kinematical relative intensity of each reflection.
    - **Dynamical** : two-beam dynamical band profiles with thermal diffuse scattering as the source. Bright excess lines appear on the high-angle side and dark deficient lines toward the direct beam. The specimen thickness is shared with the intensity settings. Only the relative profile shapes are meaningful; treat the excess/deficient asymmetry of weak bands as a guide only. Geometric lines are drawn while the computation runs and for X-rays and neutrons (the notice then reads *Electron beam only: drawn as lines*).
- **Geometric / Kinematical settings** : **Kikuchi line color** and **Line width**.
- **Dynamical settings** :
    - **Excess** / **Deficient** : Colours of the bright (positive contrast) and dark (negative contrast) sides of the bands.
    - **Bands** : Number of bands drawn (the top *N* by dynamical contrast; 1–50, default 30).
    - **Quality** : Sample points across each band (Fast 65 / Standard 129 / High 257; default Standard).
    - **Contrast** : Display gain applied to the band contrast before compression.
    - **Scale** : Brightness-compression curve (Linear / Log / Tanh; default Tanh). A display transform, not a physical camera response.
    - **Lock brightness** : Freezes the brightness normalization, e.g. to compare different orientations or thicknesses.
    - The grey line shows notices and the number of bands drawn. *source-loss unbalanced* means that the generation of diffuse scattering and the absorption of the electron wave are calculated with different models. *B→0.5 Å²* means that *B* = 0.5 Å² is used for atoms whose *B* is unset or practically zero (the crystal data are not changed).

### Debye rings

![Debye tab](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Ignore diffraction intensity** : Draws all Debye rings with the same colour and intensity, ignoring the crystal structure factor. Use it for a purely geometric comparison.
- **Show index labels** : Shows the indices {*hkl*} near each ring (four indices {*hkil*} when the main window's **Options ▸ Use Miller-Bravais (hkil) index** is on and the crystal uses hexagonal axes).

### Scale

![Scale tab](../../assets/cap-en-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **2θ / Azimuth scale lines** : **2θ** represents constant scattering angle (concentric circles; the centre is 180° in Back Laue mode), **Azimuth** represents constant azimuth angle (radial lines from the centre). The colours are independently configurable.
- **Line width** : Thickness of the scale lines.
- **Division** : Density of the scale lines, **Fine** / **Medium** (default) / **Coarse**.
- **Show scale labels** : Whether to draw numeric labels on the scale lines.

---

## Diffraction spot information {#diffraction-spot-information}

Lists the calculated quantities for each reflection. Open it with the **Spot details** button in the intensity-calculation panel. The Φ, intensity and cumulative intensity columns are meaningful in dynamical SAED and PED. The amplitudes and intensities within CBED disks are not listed. For X-rays and neutrons, $S_g$, $P_g$ and $Q_g$ are computed with the actual wavelength (no refraction correction) and the potential columns are hidden.

![Diffraction spot information](../../assets/cap-en-auto/FormDiffractionSpotInfo.png)

### Schematic and definitions

The schematic (top left) shows the vectors on the Ewald sphere and defines the quantities used in the table ($\hat{\mathbf{n}}$ is the unit vector normal to the sample surface, $\mathbf{k}$ is the incident wavevector, $\mathbf{g}$ is the reciprocal-lattice vector).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Excitation error:** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Evaluation function:** $R = |\mathbf{g}|\, Q_g^2$ — reflections with smaller values are included first in the dynamical calculation. The transmitted beam $g=0$ has $R=0$. In dynamical SAED and PED, reflections are normally listed in ascending order of $R$.

### Table columns

| Column | Meaning |
|--------|---------|
| **R** | evaluation function (above) |
| **h, k, (i,) l** | Miller indices (*i* is shown only for crystals on hexagonal axes when Miller–Bravais indices are turned on) |
| **d** | interplanar spacing (nm) |
| **gX, gY, gZ** | components of the reciprocal-lattice vector *g* (1/nm) |
| **\|g\|** | magnitude of *g* (1/nm) |
| **Vg re / Vg im** | Fourier coefficient of the crystal potential for elastic scattering, $V_g$ (real / imaginary) |
| **V'g re / V'g im** | imaginary (absorption) potential for thermal diffuse scattering (TDS), $V'_g$ (real / imaginary) |
| **Sg** | excitation error (above; 1/nm) |
| **Pg, Qg** | auxiliary quantities (above) |
| **Φ re / Φ im** | complex exit-surface amplitude $\Phi$ in dynamical SAED (real / imaginary). In PED, the real part is the square root of the orientation-averaged intensity and the imaginary part is zero. No phase information is retained |
| **\|Φ\|^2** | diffracted intensity $\lvert\Phi\rvert^2$ of that reflection |
| **Σ\|Φ\|^2** | sum of $\lvert\Phi\rvert^2$ through the current row. The final sum provides an approximate check of intensity conservation when absorption is negligible and the beams are nearly parallel |

### Potential units and other controls

- **Unit of potential** : Switches the displayed potential between **Vg [eV]** (electron potential energy, eV) and **Ug [nm⁻²]** (the scaled quantity $U_g = (2 m_0/h^2)\, V_g$ that enters the Bloch-wave equations). The column headers change accordingly between *Vg / V'g* and *Ug / U'g*. Shown for electrons only.
- Above the table, the accelerating voltage, wavelength ($\lambda = 1/k_\text{vac}$), relativistic mass ratio $m/m_0$, speed ratio $v/c$, lattice volume, sample thickness (dynamical calculation; in CBED, the thickness selected in the CBED window) and convergence semi-angle α (CBED) are shown. Items that do not apply read "-".
- **Note 1:** the unit of length is **nm**, not Å. **Note 2:** the unit of wavenumber is **1/nm**, not 2π/nm.
- **Effective digit** : number of significant digits shown in the table (1–16, default 4). **Auto-fit column widths** : adjusts the column widths to the contents.
- **Copy to clipboard** / **Save as CSV** : exports the visible columns as text that can be pasted into a spreadsheet, or as a CSV file. Both start with `# key: value` lines giving the calculation conditions. The decimal separator in the CSV file is always a period. Copy keeps the indices in one cell; CSV uses separate columns.

---

## Detector geometry {#detector-geometry}

A window for setting the detector geometry (camera length, tilt) and overlaying an experimental image. Open it from **Details** in the **Detector geometry & overlay image** panel. For the coordinate-system definitions, see [Detector coordinate system](../appendix/a1-coordinate-system/2-diffraction.md).

![Detector geometry](../../assets/cap-en-auto/FormDiffractionSimulatorGeometry.png)

### Detector geometry settings

![Detector geometry settings](../../assets/cap-en-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Specify **Camera length 2** (mm, 1–10000, default 1000) and the detector tilt **τ** (−200 to 200°) about an in-plane axis at azimuth **φ**. For [Back Laue](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue) only **Camera length 2** is used.

Dropping a `.prm` file loads the items stored in it (source and wavelength, camera length 2, τ, φ, foot position, pixel size and detector size) and turns on the detector area. Items not in the file are left unchanged.

### Detector area and overlapped image

![Detector area and overlapped image](../../assets/cap-en-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Tick **Set detector area & overlapped image.** to specify the detector size in pixels (default 1024 × 1024), **Pixel size** (mm, default 0.1) and the **Foot** position **fx, fy** (px, default 512, 512). The foot is that of the perpendicular from the sample to the detector plane and coincides with the direct-beam position only when the detector is not tilted (τ = 0).

Load an experimental image (**Load** or drop) and adjust the detector geometry until its spots coincide with the simulation. The overlay is controlled with **Opacity**, **Gradient** (positive/negative film), **Scale 1** (log/linear), **Scale 2** (Gray / Cold-warm / Spectrum / Fire), **Max/Min int.**, **Rot 90°** and **Clear**. Loading an `.ipa` image sets τ = 0 (the file carries no tilt), puts the foot at the image centre and sets camera length 2 to the film distance. **Schematic diagram** shows a sketch of the geometry.

---

## Dynamic compression

![Dynamic compression](../../assets/cap-en-auto/FormDiffractionSimulatorDynamicCompression.png)

A window for simulating diffraction from a shock-compressed (dynamic-compression) sample.

1. Drop a tab-separated `.txt` file with three columns (depth in µm, time in ns, pressure in MBar). The **Time** slider (ns) selects the profile shown in the graph (horizontal axis: depth).
2. Drag the two vertical lines in the graph (**Front** / **Back**) to set the compression front and back.
3. Set the compression model (**2018 model** or **2019 model**), shock-wave speed **Us** and release-wave speed **Ur** (km/s), **EOS** (K0, K'0), **Shocked plane** / **Slip plane**, rotation distributions of the compressed and released areas, and the mass absorption coefficient. With a rotation width σ (or **Angle divisions**) of 0, only one rotation angle is calculated for that rotation axis.
4. If needed, set the Ω stepping and **Save patterns** (`#.tif`), then press **Simulate**. The crystal and its orientation are restored afterwards.

---

## ALCHEMI simulator

A child window that computes **site-resolved ionization rocking curves**. Open it from the **Options** menu. For the settings and the scope, see **[ALCHEMI Simulation](4-alchemi-simulation.md)**.

---

## Related topics

- [Dynamical calculation (shared core)](../appendix/a3-bloch-wave/calculation.md)
- [Detector coordinate system](../appendix/a1-coordinate-system/2-diffraction.md)
