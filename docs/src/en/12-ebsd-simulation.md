# EBSD Simulation

**EBSD Simulator** simulates the electron backscatter diffraction (EBSD) patterns — Kikuchi patterns — obtained in a scanning electron microscope (SEM). It computes the angular/energy/depth distribution of backscattered electrons (BSE) by a Monte-Carlo simulation, builds a dynamical (Bloch-wave) **master pattern** of the crystal, and projects it onto the detector for the current crystal orientation. An experimental EBSD image can also be loaded and **indexed**: the orientation that best explains it is searched for automatically ([Experimental image](#experimental-image)).

![EBSD Simulator](../assets/cap-en-auto/FormEBSD.png)

The window has three columns.

- **Left** : simulation conditions. The tabs select **Geometry** (sample/detector geometry and a 3D view), **BSE distribution** (backscattered-electron distributions), and **Overlays** (Kikuchi lines and other annotations).
- **Centre** : the EBSD (Kikuchi) pattern for the current crystal orientation. Below it, the tabs select **Simulated pattern** and **Experimental image**.
- **Right** : the orientation-independent master pattern, in the **2D** and **3D** tabs.

The status bar at the bottom shows the progress of the calculation and a summary of its result. Hover over a message that is cut off to see all of it.

---

## File menu

![File menu](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Item | Action |
|------|--------|
| **Load experimental image...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Load a TIFF / PNG / BMP / JPEG image as the experimental EBSD image (the same as dropping the file on the window; see [Experimental image](#experimental-image)) |
| **Load master pattern...** / **Save master pattern...** | The same as **Load** / **Save** below the master pattern (see [Master pattern](#master-pattern)) |
| **Save master pattern movie...** | The same as **Save movie** in the **3D** tab of the master pattern |
| **Save EBSD pattern...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copy EBSD pattern** | The same as **Save** / **Copy** above the EBSD pattern |
| **Close** | Close the window |

---

## Keyboard & mouse shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag the pattern near the centre | Tilt the crystal |
| Left-drag the pattern's outer area | Spin the crystal |
| Mouse wheel up / down on the pattern | Zoom in (×2) / out (×1/2) at the cursor |
| Right-click / right-drag a box on the pattern | Zoom out (×1/1.2) / zoom in to the box |
| Double-click the pattern | Pick the detector sub-cell under the cursor and show its statistics (outside the detector: clear the selection; while **Zone axis** picking is on: add a zone axis; see [Zone-axis picking](#zone-axis-picking)) |
| Drop an image file on the window, or <kbd>CTRL</kbd>+<kbd>O</kbd> | Load it as the experimental EBSD image |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Save the EBSD pattern (the same as **Save** above the pattern) |
| Left-drag a 3-D view (geometry / master sphere) | Rotate it |
| Right-drag, or Mouse wheel, on a 3-D view | Zoom |
| <kbd>CTRL</kbd> + Right double-click a 3-D view | Toggle orthographic / perspective |
| Drag / wheel on the 2-D master pattern | Pan / zoom the image |

The window's **Shortcut hints** menu shows the same list. The 3-D views use ReciPro's standard [view navigation](21-shortcuts.md) (panning disabled).

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Workflow

Pressing **Build master pattern** runs the following steps in order.

1. **Monte-Carlo BSE simulation** : using the current crystal composition, density, accelerating voltage and sample tilt, 5 million incident electrons are tracked inside the sample (elastic scattering: Mott/NIST cross-sections; inelastic scattering: dielectric-response model). This yields the joint distribution of *backscatter source depth × exit direction × exit energy* of the backscattered electrons.
2. **Automatic range selection** : the energy and depth ranges of the dynamical calculation are set from that distribution. The energy range extends from the incident energy down to approximately the incident energy minus the 95th percentile of the energy loss. The depth is the path length from the source to the surface measured along the exit direction (source depth ÷ cos χ, where χ is the angle between the exit direction and the specimen-surface normal). It extends to the 99.9th percentile of that path length for the electrons that reach the detector (rounded up to two significant digits) and is divided into 40 unequal steps that are finer near the surface.
3. **Master-pattern build** : for each energy and depth, the Bloch-wave method calculates the backscatter diffraction intensity in each direction and stores it on an equal-area (Roşca–Lambert) grid.
4. **Projection onto the detector, with weighting** : for the current crystal orientation, the intensity for the direction of each detector pixel is looked up in the master pattern. With BSE weighting enabled, the contributions are combined using the distribution of exit direction, energy and source depth.

See [EBSD calculation](appendix/a3-bloch-wave/ebsd.md) for the theory. The energy and depth ranges can also be typed by hand (**Energy and depth ranges from MC (automatic)** in [Dynamical simulation parameters](#dynamical-simulation-parameters)).

---

## Geometry

### SEM & sample conditions

![SEM & sample conditions](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energy** : incident electron energy (keV). It is kept for the next start.
- **Wavelength** : electron wavelength, linked to Energy. **Unit** selects Å or nm.
- **Sample tilt** : sample tilt angle (typically −70°). The large tilt increases the backscattered-electron yield. Changing it discards the Monte-Carlo results (the BSE distributions and their weights; run **Simulate** again); the master pattern does not depend on the tilt and is kept.

### EBSD geometry

![EBSD geometry](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

The detector (phosphor screen) is a rectangle defined by a pixel count and a pixel size.

- **Size and tilt** : **Tilt** is the tilt of the detector screen (°), measured from the horizontal plane (perpendicular to the beam): 0° = horizontal screen, 90° = vertical screen (the default). **Width** and **Height** are the number of pixels.
- **Resolution** : the physical size of one detector pixel (mm/px).
- **Coordinates of detector center** : position **X**, **Y**, **Z** of the detector centre relative to the beam-impact point (mm), in the microscope (laboratory) frame. **Y** is the horizontal offset perpendicular to both the beam (Z) and the sample tilt axis (X), not a direction within the tilted sample surface. Y and Z, together with the tilt, determine the camera length; X is the left–right offset.

![3D geometry](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

The 3D view shows this geometry. The grey plate is the sample, the green rectangular slab is the detector, and the purple **+Z (=beam)** is the incident beam. The crystal **a / b / c** axes (fixed to the sample) are also shown. The buttons **Bird's-eye view**, **Surface normal**, **X axis (rotation axis)** and **Z axis (beam direction)** snap the view to standard directions. See [Appendix A1. Coordinate Systems](appendix/a1-coordinate-system/2-diffraction.md) for the coordinate-system definitions.

---

## BSE distribution

![BSE distribution](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

The distributions of the backscattered electrons from the Monte Carlo. **Simulate** recomputes them. While a Monte Carlo is running (including the first step of **Build master pattern**), another cannot be started; wait or press **Stop**.

- **Stereonet** : angular distribution (histogram of exit directions) of the backscattered electrons. The centre is the surface-normal direction, and the yellow outline marks the region subtended by the detector. **Draw axes** overlays the crystal axes. The colour scale (**Min** / **Max**, **Color**) and the nominal angular resolution of the histogram (**Resolution**) are adjustable. The bins divide the radius of the equal-area projection into equal parts, so their angular width varies with position.
- **ΔE (keV)** : energy-loss distribution of the backscattered electrons.
- **Depth (nm)** : distribution of the source depth of the detected backscattered electrons, as defined by **Source depth (MC)** (default: the last inelastic scattering event). The same definition weights the master pattern.

These distributions are computed by the same Monte-Carlo engine as [Electron trajectory](8-electron-trajectory.md) and are used to weight the master pattern. Changing the crystal or the accelerating voltage discards them together with the master pattern (a change made while the window is closed takes effect when it is reopened). Double-click the **ΔE** or **Depth** graph to copy its values to the clipboard as text (x and y, tab-separated).

---

## Overlays

![Overlays](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Sets the annotations drawn on the EBSD pattern.

- **Background color** : background colour.
- **Detector outline** : the detector outline. **Show frame** (the yellow rectangle at the detector edge) / **Show mesh** (division grid).
- **Show Kikuchi lines** : draw Kikuchi lines. **Line width** / **Color**, and **Apply structure factors to Kikuchi line intensity** (weaker reflections appear closer to the background color).
- **Kikuchi line criteria** : which Kikuchi lines to draw: **Structure factor** (**Top** *N* by structure-factor magnitude, including any consecutive symmetry-equivalent reflections at the cutoff) or **1/d cutoff** (those with 1/d below a threshold, nm⁻¹).
- **Show Kikuchi line indices** : show indices of the Kikuchi lines (bands).
- **Show zone axis indices** : show zone-axis indices.
- **Text settings** : **Text size** / **Color** of the index labels.

---

## Master pattern

![Master pattern](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

The master pattern is the backscatter diffraction intensity over all directions, computed in advance with **Build master pattern** (**Stop** interrupts the calculation and keeps the previous master pattern, unless memory was too short to hold both).

If any atom site has no atomic displacement parameter (B is unset or practically zero), the Monte Carlo and the master pattern use an isotropic B = 0.5 Å² for those sites (sites with anisotropic parameters (Bij) are left as they are). With B = 0 these sites would contribute no absorption from thermal diffuse scattering, and a master pattern with **Non-local source** would be blank if every site had B = 0. The crystal itself is not changed. The status bar shows a note such as *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, and the site names are stored in the saved master-pattern file. If you know the actual values, enter them in the main window.

**Set missing B** writes B = 0.5 Å² into the crystal itself, so that the other calculations use it as well (shown only when such sites exist). It is not needed for EBSD alone. Confirming with **OK** clears the current master pattern and Monte Carlo results, so **save the master pattern first if you need it.**

**Save** writes the current master pattern to a file (`*.rpmp`, ReciPro master pattern), and **Load** reads it instead of building the pattern again. The file also contains the crystal and, when available, the Monte-Carlo electrons (about 0.6–0.8 GB for grid 512). It must have been made for the same crystal (cell, atoms and B) and the same accelerating voltage. If they differ, the reason is shown, and you can choose to add the crystal in the file to the crystal list, set the accelerating voltage and load the file. If the sample tilt, the energy threshold, the settings of the electron transport and the number of incident electrons are also the same, the Monte-Carlo result is reused.

Files saved by older versions can still be loaded, with these limits. The crystal in a file saved by v.4.954 or earlier cannot be restored; select the same crystal before loading it. For files saved by v.4.957 or earlier, the Monte Carlo is run again. A file computed with an older version of the physics keeps its values (for example, files saved before v.4.955 use the elastic scattering factors of Peng instead of Kirkland), and the status bar shows a warning; build the pattern again to use the current physics.

- **2D** tab : equal-area (Lambert) projection of a hemisphere. **Hemisphere** selects the projected hemisphere (+Z / −Z).
- **3D** tab : a sphere with the intensity mapped onto it. It can be rotated with the mouse, and an inset at the top-left shows the synchronised crystal axes (a/b/c). **Axis labels** / **Axis arrows** toggle the labels/arrows, and **View along** looks down the zone axis [u v w] entered next to it.
- **Energy / Depth** sliders : select the energy/depth slice to preview.
- Either view can be sent to the clipboard with **Copy**.
- **Save movie** (**3D** tab) : saves a movie (MP4) of the spherical master pattern rotating. The rotation direction, speed, duration and so on are set in the same "Movie setting" dialog as in the [Structure Viewer](5-structure-viewer.md#file-menu). The crystal orientation is not changed.

![Master pattern, 3D tab](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Dynamical simulation parameters

![Dynamical simulation parameters](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Number of diffracted waves** : requested number of diffracted beams in the Bloch-wave calculation (default 32). The positions and widths of the bands follow from the geometry and can be seen with few waves. Band intensities need many more: in a test on Si at 20 keV, 32 waves differed from the detailed **Weak-beam correction** by up to 27 %, and 64 waves still by up to 26 %. To compare intensities, raise the number to several hundred and check that the result no longer changes.
- **Grid** : resolution of the master-pattern grid (pixels per side, 64–8192; default 384). A finer grid shows thinner lines and sharper band edges, but the time and memory of the master pattern grow with the square of this number. For low-symmetry crystals or when memory is short, use 256, which takes about half the time of 384. With the default 16 energies × 40 depths, the memory needed is about 31 GB at 2048, 118 GB at 4096 and 466 GB at 8192; reduce the numbers of energy and depth steps for such grids. If memory runs out, the status bar shows "MasterPattern failed".
- **Energy and depth ranges from MC (automatic)** (default on) : while checked, the Monte Carlo sets the two ranges below (see [Workflow](#workflow)) and their boxes are read-only. When unchecked, the master pattern is built with the ranges typed in the boxes. Ranges that cannot be used are not built, and a message gives the reason and the values: a lower limit that is not below the upper limit, an energy above the incident energy, an upper energy limit below the automatic lower limit, or a lower depth limit at or above the automatic upper limit. The setting and the typed ranges are kept for the next start.
- **Energy from … to … with step of …** : energy range and step integrated over (keV).
- **Depth from … to … with step of …** : depth range and step integrated over (nm), measured as the path length along the exit direction. The automatic depths are unequally spaced, so the boxes show the shallowest point, the upper end and the first interval as a guide. Typed ranges give equally spaced depths with the specified step.
- **Use non-local absorption model** : calculates separately for each direction how thermal diffuse scattering weakens the electron waves in the crystal. The intensity of the master pattern usually changes by 0.5 % or less, but the calculation takes much longer (see [Backscatter Source and Absorption Models](appendix/a3-bloch-wave/ebsd.md#backscatter-source-and-absorption-models)).
- **Non-local source** (default on) : replace the local (atom-site) backscatter source with the non-local absorptive-potential form (U'_back integrated over the backward hemisphere). Both use the same physical cross-section; no background is added.
- **Weak-beam correction** (for research; default **None**) : includes the effect of the weak diffracted beams that the conventional calculation leaves out. The table gives the largest error of the intensity and the time relative to **None** with 32 waves (Si, 20 keV).

    | Setting | Base number of waves | Error | Time |
    |---|---|---|---|
    | None | 32 | 27 % | 1 |
    | Light | 32 (fixed) | 3 % | about 25× |
    | Detailed | 300 (change it with **Number of diffracted waves**) | 0.3 % | about 400× |

    - Strongly scattering crystals need more waves. For MnAl at 14 keV, the error in some directions was up to 13 % with 300 waves and 1 % with 600.
    - The whole pattern becomes about 12 % brighter for Si; the contrast of the Kikuchi bands hardly changes.
    - It cannot be used while **Use non-local absorption model** is on or **Non-local source** is off. If the memory is not enough for a large unit cell, the conventional calculation is used, as shown in the status bar. The master-pattern file records the method that was used.
    - Results differ by up to 0.07 % between types of CPU.
- **Source depth (MC)** : which Monte Carlo event defines the depth of the coherent backscatter source used for the (energy × depth) weighting: the last inelastic event (default), the last transport event of any kind, or the last decoherence event. In the last case an event resets the source only when it is localized enough to leave which-atom information in the sample: elastic events with the thermal-diffuse probability 1 − exp(−2B s²) from the Debye–Waller factor (coherent Bragg scattering, already in the Bloch waves, does not), inelastic events always for core/high-loss excitations and, for valence excitations, only with the fraction whose momentum transfer exceeds the plasmon cutoff q_c = ω_p/v_F. Shallower sources carry weaker Kikuchi modulation, so this option sets the diffuse background from transport alone, without a free parameter.
- **Contrast falls with energy loss** (default on) : electrons that have lost much energy contribute little sharp Kikuchi contrast. To represent this, the Kikuchi contrast of each energy slice is scaled by $A(E) = \exp[-(E_0 - E)/E_c]$, where $E_0$ is the beam energy and $E$ the exit energy, and the lost part is moved into a flat pedestal, so the direction-averaged intensity is unchanged. In a Si004 test at 20 kV with this correction off, the bands were about 12 % wider than for monochromatic electrons at $E_0$.
    - $E_c$ is an effective parameter, not a material constant; smaller values give stronger attenuation. The default is 0.8 keV with the Gaussian energy distribution and 0.9 keV (provisional) with the histogram, both based on the band widths of a measured Si pattern at 20 kV (Si004).
    - Calibrated values depend on the material and on the reflections used (about 0.43–0.71 keV for Botallackite). For quantitative band-width comparisons, recalibrate $E_c$ whenever the energy/depth grid, the synthesis method or the evaluation measure changes.
    - The check box is kept for the next start, but $E_c$ is not.
- **Surface amorphous layer** : thickness (nm; 0 disables it) of a non-crystalline surface layer (native oxide, contamination, polishing or ion-milling damage). Electrons whose source lies inside the layer are assumed to form no Kikuchi bands and to add a uniform background. Source depths below the layer are measured from the crystal–layer interface. Electron transport through the layer is approximated using the composition and density of the crystal.
- **Weight by phosphor response** (default on, E_dead = 2 keV) : weight each Monte Carlo electron by the light yield of a phosphor screen, φ(E) = max(0, E − E_dead), instead of counting every electron once. Higher-energy electrons leave the tilted sample more in the forward direction, so the weighting lowers the top-to-bottom intensity gradient of the pattern (for Si at 20 kV from about 2.5 to 1.7 across the detector) and slightly reduces the zone-axis brightness. Turn it off for a direct electron detector that counts electrons. E_dead is the dead-layer (threshold) energy of the phosphor; typical values are 0–3 keV for a P43 screen with an aluminium coating.
- **Energy filter E >** (keV; default 0 = off) : an ideal high-pass energy filter in front of the detector. Electrons with exit energies at or below the threshold are excluded. A threshold at or above the incident energy disables the filter.
- **Energy distribution from MC histogram** (default off) : uses the raw Monte Carlo histogram of the exit energy in each direction bin. When off, an asymmetric Gaussian is used instead; it can underestimate the peak near the beam energy by a factor of 2–3 and make the bands appear wider. When on, the A(E) of **Contrast falls with energy loss** is also evaluated at the exit energy of each electron, and E_c switches to 0.9 keV unless you have edited it.

The six settings from **Source depth (MC)** to **Energy distribution from MC histogram** can be changed without re-running the Monte Carlo or rebuilding the master pattern.

---

## EBSD pattern

![EBSD pattern](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

The EBSD (Kikuchi-band) pattern for the current crystal orientation. The bar above it controls what is drawn and how it is copied.

- **Dynamical EBSD** : projects the built master pattern onto the detector; unchecked leaves a plain background.
- **Overlays** : draws the Kikuchi lines, indices and detector outline configured in the **Overlays** tab.
- **Experimental image** : overlays the loaded experimental image (see below).
- **Flip L-R** : mirrors the pattern and all its overlays left-right. Unchecked (the default) is the view from the detector towards the sample; check it only if your experimental image has the opposite handedness.
- **Resolution** (mm/px) and **Size (W×H)** (px) : resolution and size of the displayed view.
- **Save** : saves the pattern to a file, using the range and resolution selected next to it. The format (PNG / TIFF / EMF / SVG / PDF) is chosen in the save dialog. EMF, SVG and PDF keep the Kikuchi lines and index labels as vectors.
    - **Pattern values (\*.csv)** writes the raw intensities on the detector pixel grid. Its `#` header lines record the conditions (crystal, detector raster and pixel size, voltage, detector and sample tilts in degrees, detector X/Y/Z, …) and the minimum and maximum.
    - A TIFF is written as 16-bit grayscale when the range is **Detector**, **Dynamical EBSD** is shown and no experimental image is overlaid. The pattern is mapped linearly from its own minimum–maximum onto 0–65535 (the status bar reports the two values), and the **Overlays** are left out. Use the csv export when absolute values are needed.
- **Copy** : copies the pattern to the clipboard, using the range and format selected next to it.
    - **Current** copies the area currently shown (as panned and zoomed); **Detector** copies only the detector area, without the yellow frame.
    - **emf** keeps the Kikuchi lines and index labels as vectors; **bmp** rasterizes everything.
    - **Match detector resolution** copies at one image pixel per detector pixel. When unchecked, the on-screen resolution is used. In either case, images with a longer side exceeding 4096 px are scaled down to that limit.

### Simulated pattern

Until the first master pattern is built, the BSE weighting, the energy and depth selection, and the brightness, contrast and colour settings are disabled.

- **With BSE angular/energy distributions** (default on) : composites the pattern by weighting with the BSE distribution (energy, depth, direction) rather than showing a single slice.
- **Energy / Depth** : when the above is off, select the energy/depth slice to display.
- **Brightness** (**Min** / **Max**), **Contrast**, **Polarity**, **Color** : Brightness sets the black and white points as a percentage of the display range. Contrast sets the width of that range with the centre held fixed: 0 is the intensity range of the pattern itself, −1 is ten times wider and +1 a tenth. The polarity and the colour scale can also be selected.
- **Flatten background** (**FWHM**, px; default off, 100 px) : subtracts a Gaussian-blurred copy of the pattern from itself, removing the slowly varying background so that bands and zone axes can be compared with a background-corrected experimental pattern. The FWHM is given in detector pixels and does not depend on the zoom. It affects the displayed image and the PNG/TIFF export; the CSV export keeps the raw values.

### Experimental image

![Experimental image](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Drop an EBSD image file (TIFF, PNG, BMP or JPEG; 16-bit TIFF is read at full depth) anywhere on the window to load it as the experimental pattern. It is drawn over the detector area, above the simulated pattern and below the Kikuchi lines. The detector **Width** and **Height** are set to the image size, so that one detector pixel corresponds to one image pixel (**Resolution** is left unchanged).

- **Brightness** (**Min** / **Max**), **Contrast** : the same settings as for the [simulated pattern](#simulated-pattern), acting on the experimental image only.
- **Flatten background** (**FWHM**, px; default off, 100 px) : the same background correction as for the simulated pattern, applied to the experimental image. The brightness sliders then act on the flattened values.
- **Match to image** : sets **Min**, **Max** and **Contrast** of the simulated pattern so that the 2nd and 98th percentiles of its intensity distribution are displayed at the same grey levels as those of the experimental image. The orientation need not match, and a few bright zone-axis pixels or outliers have little effect. Polarity, Color and both **Flatten background** settings are left alone, so flatten both images or neither before pressing it.
- **Opacity** : opacity of the overlaid image, from 0 (invisible) to 100 % (opaque).

The orientation can be searched for with one of two engines.

- **Radon search** : matches kinematical Kikuchi-band templates against the Radon (line-detection) map of the experimental image. It works without a master pattern; when one exists, the candidates are ranked using the Radon score together with robust ZNCC (zero-mean normalized cross-correlation) against the simulated pattern.
- **Dictionary search** : generates patterns for a grid of orientations from the master pattern, compares them with the experimental image using robust ZNCC, and ranks the candidates using both the Radon score and ZNCC. A master pattern is required.

**Find orientation candidates** runs the selected engine and lists up to 10 candidates, best first. When a master pattern is available, the orientation of the top candidate is refined further using image correlation. The image does not need a background correction: before the search, and before **Calibrate geometry**, it is divided by its smooth background. The **Flatten background** setting does not affect the result.

With **+ geometry** on, the search also covers the detector position: X within ±3 mm and Z within ±12 mm, with Y adjusted for the best candidates. Use it when the detector position may be off by a few mm. It requires a master pattern and takes much longer. Selecting a candidate then applies its detector position together with the orientation.

| Column | Meaning |
|--------|---------|
| **#** | Rank (0 = best) |
| **Score** | Radon band-evidence *z* value |
| **Bands** | Matched bands / predicted bands in the field of view (Radon search only, shown as 0/0 for dictionary search) |
| **ZNCC** | Correlation with the simulated pattern |
| **Strong bands (hkl)** | Indices of the matched bands (Radon search only) |

**Clicking a row applies that orientation to the whole program**, including the simulated pattern and every other window.

### Zone-axis picking

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

The orientation can also be found from band intersections (zone axes) picked by hand on the experimental image.

- **Zone axis** : turns picking on. A left double-click on the pattern adds a point. A left-click selects, and <kbd>CTRL</kbd> + right-click removes, the point within 5 screen pixels. The selected point is yellow, the others are cyan, and all are numbered.
- **[u v w]** : the zone-axis index of the selected point. Leave 0 0 0 to let the search assign it; typing an index constrains the search (useful for low-symmetry crystals and high-index axes).
- **+ geometry** : optimizes the detector centre (X, Y, Z, mm) together with the orientation by minimizing the pixel residual between the predicted and picked zone-axis positions. It needs at least 4 assigned points; selecting a candidate then applies the detector centre as well.
- **Find** : searches the orientations that explain the picked zone axes. At least 2 points are needed, but two can leave several candidates; three are usually enough. The angular tolerance is 2°, retried at 5° if nothing is found. Up to 10 candidates are written to the same candidate table.
- **Clear** : removes all picked points, the typed indices and the candidates of the last zone-axis search (no undo). Loading a new experimental image does the same.

**Calibrate geometry** refines the detector geometry — pattern centre (PC) and detector distance (DD) — alternately with the orientation, by maximizing the ZNCC between the simulated and experimental patterns. It requires the master pattern. The detector tilt and the side (+Y or −Y) of the detector are kept, and the result is written to the **Coordinates of detector center** X/Y/Z boxes. If the pattern-centre shift during the SEM beam scan is sufficiently small, the calibration obtained at the start of the experiment can be used for a series of images.

---

## See also

- [Electron trajectory](8-electron-trajectory.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Appendix A1. Coordinate Systems](appendix/a1-coordinate-system/2-diffraction.md)
