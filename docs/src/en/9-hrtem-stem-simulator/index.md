---
title: HRTEM / STEM Simulator
---

# HRTEM / STEM Simulator

The **HRTEM/STEM Simulator** simulates TEM lattice-fringe (HRTEM) images, STEM images, and projected crystal potentials for the selected crystal and orientation. Click **Simulate** to run.

![HRTEM/STEM Simulator](../../assets/cap-en-auto/FormImageSimulator.png)

The window is split into two halves. The **left side** displays the simulation result and controls its appearance (image panes, brightness, color, scale bar, and so on); the **right side** holds the calculation conditions (**Optical properties** and **Simulation settings**).

---

## This page and the mode pages

This page covers the operations common to every mode and the **result display and adjustment controls on the left side**. For the settings that appear on the **right side**, see the page of each mode.

| Mode | Contents | Page |
|------|----------|------|
| **HRTEM** | High-resolution TEM lattice-fringe images | [HRTEM simulation](1-hrtem-simulation.md) |
| **STEM** | Scanning transmission electron microscope images (BF / ABF / LAADF / HAADF) | [STEM simulation](2-stem-simulation.md) |
| **Potential** | Projected crystal potential ($U_g$ / $U'_g$) | [Potential simulation](3-potential-simulation.md) |

---

## Keyboard & mouse shortcuts

Results are shown as one or more image panes, which pan and zoom together.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (image grid focused) | Copy the image(s) to the clipboard as a metafile |
| Left-drag / Middle-drag | Pan the image (all panes move together) |
| Mouse wheel up / down | Zoom in (×2) / out (×1/2) at the cursor |
| Right-drag a box | Zoom in to the selected region |
| Right-click / Right double-click | Zoom out (×1/1.2; a double-click counts twice) |
| <kbd>CTRL</kbd> + Right-drag a box | Select a rectangular area |
| Left double-click a pane | Maximize that pane / restore the grid (multi-pane layouts) |
| Move the mouse (no button) | Read the position (pm) and pixel value at the cursor |

These combinations are also listed in the window's **Shortcut hints** menu.

→ See **[21. Keyboard & mouse shortcuts](../21-shortcuts.md)** for every window at a glance.

---

## Quick routes by goal

| Goal | Start from | Reference |
|------|------------|-----------|
| Calculate one HRTEM image | Set **Image mode** to **HRTEM**, then set the accelerating voltage and defocus in **TEM conditions** | [HRTEM simulation](1-hrtem-simulation.md), [HRTEM image formation](../appendix/a3-bloch-wave/hrtem.md) |
| Calculate a STEM image | Set **Image mode** to **STEM**, then set the convergence angle and detector in **STEM options** | [STEM simulation](2-stem-simulation.md), [STEM calculation](../appendix/a3-bloch-wave/stem.md) |
| View the projected potential | Set **Image mode** to **Potential** | [Potential simulation](3-potential-simulation.md) |
| Generate a thickness / defocus series | In HRTEM, configure **Single/serial mode** and the image conditions | [HRTEM simulation](1-hrtem-simulation.md) |
| Use HAADF-STEM with TDS | Set non-zero atomic temperature factors and move the STEM detector to LAADF / HAADF | [STEM calculation](../appendix/a3-bloch-wave/stem.md) |

---

## Basic workflow

1. Select the crystal and orientation in the main window, then open this window.
2. Choose HRTEM, STEM, or Potential in **Image mode**.
3. Set the accelerating voltage, defocus, aberrations, aperture, STEM convergence angle, and so on in **Optical properties** (see the mode pages).
4. Set the thickness, image size, resolution, Bloch-wave count, partial-coherence model, and so on in **Simulation settings** (see the mode pages).
5. Click **Simulate**, then tune the appearance with **Adjust**, **Normalization**, and **Display** on the left as needed.

---

## Selecting the image mode

![Image mode](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

**Image mode** at the top right selects the kind of calculation. The panels on the right (**Optical properties** and **Simulation settings**) change to match the mode you choose.<div style="clear: both;"></div>

---

## Image area (left side)

The left half of the window shows the simulated image. The status bar across the top reports the cursor position (**X:**, **Y:**) and the image **Value:** (intensity) under the cursor, next to a **Low → High** intensity scale that reflects the current color map and brightness range.

When several images are produced (a serial image, or the magnitude/phase of a potential), they are tiled in a grid.

---

## Displaying and adjusting results (left panel) {#display-settings}

The panel at the lower left adjusts how the result looks. The settings apply to every mode and take effect without recalculating.

### Adjust

![Adjust](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : lower (black) and upper (white) ends of the displayed intensity range. Use the trackbars to adjust the contrast.
- **Color** : color scale of the image — **Gray scale** or **Cold-warm** (blue to red).
- **Gaussian blur (FWHM)** : when checked, applies a Gaussian blur with the full width at half maximum (pm) given on the right, approximating a finite resolution (point-spread function). Newly calculated images are blurred as well. The FWHM is converted to pixels with the **Resolution** (pm/px) each image was calculated with.

### Normalization

![Normalization](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **For each image** : when checked, normalizes each image separately (when unchecked, the whole series shares a common scale).
- **Min** / **Max** : fixes the lower / upper end of the normalization to the value given on the right instead of the minimum / maximum of the image.
- **EDX: common** : shown only while an [EDX map](2-stem-simulation.md#stem-edx) is displayed and the run produced more than one channel. It puts the channels of the same quantity (inner-shell vacancies or X-ray photons) on one display range. The lower end of the display range of EDX maps is always 0, and the upper end follows **For each image** / **EDX: common** (**Min** / **Max** do not apply).
- This group is hidden in Potential mode.

### STEM image

![STEM image](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Shown in STEM mode only. Selects which scattering component of the calculated STEM image is displayed (**Elastic**, **TDS** or **Elastic &TDS**, and **EDX** when the run also computed [STEM-EDX maps](2-stem-simulation.md#stem-edx)). For details, see [STEM simulation](2-stem-simulation.md#stem-display-target).

### Display

![Display](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Sets the items overlaid on the image.

- **Unit cell** : overlays the outline of the projected unit cell at the image centre. The edges parallel to **a**, **b** and **c** are drawn in red, green and blue.
- **Label** : overlays the label of each pane — the thickness `t=` and defocus `f=` (nm) in HRTEM / STEM, or the pane name (for example *Ug magnitude*) in Potential mode. **Size** (font size) and **Color** can be specified.
- **Scale bar** : overlays a scale bar. **Length** (nm) and **Color** can be specified.

---

## Running the simulation

![Simulation actions](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simulate** : runs the calculation with the current crystal, microscope conditions, thickness, defocus, and display settings.
- **Stop** : aborts the running calculation (shown only while calculating).
- **Real-time simulation** : when checked, recalculates immediately as the crystal is rotated (hidden in STEM mode).
- **Preset settings** : shows or hides the [Preset list](#preset-list) window.

### Preset list {#preset-list}

<!-- screenshot: Preset list window (FormPresets) with a few entries -->

This window keeps named snapshots of the simulator settings. The list is saved with ReciPro's settings and survives a restart. A snapshot stores:

- image mode, accelerating voltage, Cs, Cc, ΔV, defocus, β, objective aperture (size and shift), HRTEM partial-coherence model, thickness, image size, resolution and number of Bloch waves
- the single/serial mode, the quantities a series sweeps (thickness / defocus), their **Start / Step / Num** and the lists of values
- for potential images, the display choices (**Ug** / **U′g**, magnitude and phase or real and imaginary parts, and which of them are shown)
- for STEM, the convergence angle, detector angles, source size, slice thickness, angular resolution (**Auto** or a value), calculation method, **Calculate EDX maps** and **Line series (Kα, Lα…)**

When you load presets or `.rpis` files saved in v.4.957 or earlier, the STEM angular resolution becomes **Auto**; files from v.4.956 or earlier also leave the current STEM method unchanged. Check these two settings before comparing results. Files from v.4.957 or earlier also leave the potential display choices unchanged. Presets without the single/serial settings leave the current ones unchanged. Other missing fields take the window's initial values.

- Clicking an entry applies it immediately.
- **OK** closes the window and keeps the current settings; **Cancel** (or <kbd>Esc</kbd>) closes it and restores the settings that were in effect when the window was opened.
- **Manage the preset list** : when checked, clicking an entry only selects it (it is not applied) and the **Name** box with **Add** / **Replace** / **Rename** / **Delete** appears. **Add** appends the current settings under the given name, **Replace** overwrites the selected entry with the current settings and the name in the **Name** box, and **Rename** changes only its name.

The microscope presets (ARM300F, 2100F, …) are in the right-click menu of **TEM conditions** (see [HRTEM simulation](1-hrtem-simulation.md#tem-conditions)).

---

## File menu

![File menu](../../assets/cap-en-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Save image** : choose **As image (PNG format)**, **As image (TIFF format)**, or **As metafile (EMF/SVG/PDF)**. **Save individually for serial image mode** (on by default) writes each pane to its own file instead of one tiled image.
    - PNG and the metafile (EMF, SVG or PDF, chosen with the file type in the save dialog) save what is displayed (display range and color scale).
    - TIFF always writes one floating-point file per pane. The pixel values reflect **Normalization** (HRTEM and STEM only) and **Gaussian blur (FWHM)** (except phase images), but not the **Adjust** display range; the defaults (**Min** 0, **Max** 1, **For each image**) scale each image except EDX maps to 0–1. To export the original calculated values, turn off **Min**, **Max** and **Gaussian blur (FWHM)**.
    - The TIFF tag *ImageDescription* states what the pixel values are (quantity, whether they were rescaled for display, blur), with the thickness, defocus and pixel size. It also records the conditions of the calculation and the ReciPro version. PNG files carry the same text in *Description*. The macro functions `STEM.RunInfo()` and `HRTEM.RunInfo()` return these conditions as text.
- **Copy image** : copy to the clipboard **as image** or **as metafile (EMF)**.
- **Overprint symbols** (on by default) : Adds the unit cell, labels and scale bar to saved PNG, EMF, SVG and PDF files and to clipboard images. TIFF keeps the numerical values without overlays.
- **Load TEM parameters...** / **Save TEM parameters...** : read or write the same items as a [preset](#preset-list) as an XML file (`*.rpis`), so conditions can be kept or shared between computers. Unknown items are ignored. Loading does not recalculate the image.

## Help menu

![Help menu](../../assets/cap-en-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Basic concept of HRTEM simulation** : opens the explanation of HRTEM image formation ([Appendix A3.2](../appendix/a3-bloch-wave/hrtem.md)).

The HRTEM image synthesis uses the native library (C++/Eigen) automatically when it is available. To stop using it, turn on **Options ▸ Disable Crystallography.Native library (requires restart)** in the [main window](../0-main-window.md).

---

## See also

- [HRTEM simulation](1-hrtem-simulation.md)
- [STEM simulation](2-stem-simulation.md)
- [Potential simulation](3-potential-simulation.md)
- [Dynamical diffraction (Bloch-wave)](../appendix/a3-bloch-wave/index.md)
- [Diffraction simulator](../7-diffraction-simulator/index.md)
- [Electron trajectory](../8-electron-trajectory.md)
