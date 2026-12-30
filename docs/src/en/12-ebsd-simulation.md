# EBSD Simulation

**EBSD Simulator** simulates the electron backscatter diffraction (EBSD) patterns — Kikuchi patterns — obtained in a scanning electron microscope (SEM), using dynamical-theory calculations. It computes the angular/energy/depth distribution of backscattered electrons (BSE) by a Monte-Carlo simulation, builds a dynamical (Bloch-wave) **master pattern** of the crystal, and projects it onto the detector for the current crystal orientation. An experimental EBSD image can also be loaded and **indexed**: the orientation that best explains it is searched for automatically ([Experimental image](#experimental-image)).

![EBSD Simulator](../assets/cap-en-auto/FormEBSD.png)

The window has three columns.

- **Left** : simulation conditions. The tabs select **Geometry** (sample/detector geometry and a 3D view), **BSE distribution** (backscattered-electron distributions), and **Overlays** (Kikuchi lines and other annotations).
- **Centre** : the EBSD (Kikuchi) pattern for the current crystal orientation. Below it, the tabs select **Simulated pattern** and **Experimental image**. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.resx: tabPageOutputParameter.Text) -->
- **Right** : the orientation-independent master pattern, in the **2D** and **3D** tabs.

The status bar at the bottom shows the progress of the running calculation and a summary of its result. If the window is narrow, a long message is cut off at the right edge; hover over it to see the whole message.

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

<!-- 261124Cl 追加: FormEBSD の File メニュー -->

---

## Keyboard & mouse shortcuts

The centre EBSD (Kikuchi) pattern and the right-hand master-pattern views respond to different mouse actions.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag the pattern near the centre | Tilt the crystal |
| Left-drag the pattern's outer area | Spin the crystal |
| Mouse wheel up / down on the pattern | Zoom in (×2) / out (×1/2) at the cursor |
| Right-click / right-drag a box on the pattern | Zoom out (×1/1.2) / zoom in to the box |
| Double-click the pattern | Pick the detector sub-cell under the cursor and show its statistics (while **Zone axis** picking is on: add a zone axis; see [Zone-axis picking](#zone-axis-picking)) |
| Drop an image file on the window, or <kbd>CTRL</kbd>+<kbd>O</kbd> | Load it as the experimental EBSD image |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Save the EBSD pattern (the same as **Save** above the pattern) |
| Left-drag a 3-D view (geometry / master sphere) | Rotate it |
| Right-drag, or Mouse wheel, on a 3-D view | Zoom |
| <kbd>CTRL</kbd> + Right double-click a 3-D view | Toggle orthographic / perspective |
| Drag / wheel on the 2-D master pattern | Pan / zoom the image |

These combinations are also listed in the window's **Shortcut hints** menu.

The 3-D views use ReciPro's standard [view navigation](21-shortcuts.md) (panning disabled).

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Workflow

Pressing **Build master pattern** runs the following steps in order.

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.cs: BackscatterMonteCarloLoopCount = 5_000_000) -->
1. **Monte-Carlo BSE simulation** : using the current crystal composition, density, accelerating voltage and sample tilt, 5 million incident electrons are tracked inside the sample (elastic scattering: Mott/NIST cross-sections; inelastic scattering: dielectric-response model). This yields the joint distribution of *backscatter source depth × exit direction × exit energy* of the backscattered electrons. If nothing that affects the electron transport has changed since the last run, its result is reused.
2. **Automatic range selection** : from that distribution, the energy range (from the incident energy down to approximately the incident energy minus the 95th percentile of the energy loss) and the depth range used in the dynamical calculation are set automatically. The depth here is the master-pattern thickness, i.e. the path length measured along the exit direction (source depth ÷ cos χ, where χ is the angle between the exit direction and the specimen-surface normal). The depth range extends to the 99.9th percentile of that path length for the electrons that reach the detector (rounded up to two significant digits) and is divided into 40 unequal steps that are finer near the surface.
3. **Master-pattern build** : for each energy and depth, the Bloch-wave method calculates the backscatter diffraction intensity in each direction. The result is stored on an equal-area (Roşca–Lambert) grid.
4. **Projection onto the detector, with weighting** : for the current crystal orientation, the intensity for the direction subtended by each detector pixel is looked up in the master pattern for each energy and depth. With BSE weighting enabled, these contributions are combined using the distribution of exit direction, energy and source depth to form the Kikuchi pattern.

The energy and depth ranges are set automatically in steps 1–2 while **Energy and depth ranges from MC (automatic)** is checked (the default; the range boxes are then read-only). Uncheck it to build with ranges typed by hand: the Monte Carlo then leaves the boxes alone, and the hand-entered ranges are saved and restored at the next start. <!-- 261106Cl 作者の決定 C11 --> Ranges that cannot be used — a lower limit that is not below the upper limit, an energy above the incident electron energy (checked before the Monte Carlo starts), or an upper energy limit below the automatic lower limit or a lower depth limit at or above the automatic upper limit — are not built; a message gives the reason and the values. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Geometry

### SEM & sample conditions

![SEM & sample conditions](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energy** : incident electron energy (keV). It is kept for the next start, together with hand-entered energy and depth ranges. <!-- 261106Cl 仕上げ R3 D4: FormEBSD.AcceleratingVoltageKV をレジストリに保存 -->
- **Wavelength** : electron wavelength, linked to Energy. **Unit** selects Å or nm.
- **Sample tilt** : sample tilt angle (typically −70°). The large tilt in EBSD increases the backscattered-electron yield. Changing it discards the Monte-Carlo results (the BSE distributions and their weights; run **Simulate** again); the master pattern does not depend on the tilt and is kept. <!-- 261106Cl 作者の決定 F17 -->

### EBSD geometry

![EBSD geometry](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

The detector (phosphor screen) is a rectangle defined by a pixel count and a pixel size.

- **Size and tilt** : **Tilt** is the tilt of the detector screen (°), measured from the horizontal plane (perpendicular to the beam): 0° = horizontal screen, 90° = vertical screen (the default). **Width** and **Height** are the number of detector pixels. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Resolution** : the physical size of one detector pixel (mm/px). The physical detector size is therefore Width × Resolution by Height × Resolution.
- **Coordinates of detector center** : position **X**, **Y**, **Z** of the detector centre relative to the beam-impact point (mm), in the microscope (laboratory) frame. **Y** is the horizontal offset perpendicular to both the beam (Z) and the sample tilt axis (X), not a direction within the tilted sample surface. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y and Z, together with the tilt, determine the camera length; X is the left–right offset.

Loading an experimental image sets **Width** and **Height** to the image size, so that one detector pixel corresponds to one image pixel (**Resolution** is left unchanged).

The geometry can be inspected in the 3D view on the **Geometry** tab.

![3D geometry](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

The grey plate is the sample, the green rectangular slab is the detector, and the purple **+Z (=beam)** is the incident beam. The crystal **a / b / c** axes (fixed to the sample) are also shown. The buttons **Bird's-eye view**, **Surface normal**, **X axis (rotation axis)** and **Z axis (beam direction)** snap the view to standard directions. See [Appendix A1. Coordinate Systems](appendix/a1-coordinate-system/2-diffraction.md) for the coordinate-system definitions.

---

## BSE distribution

![BSE distribution](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

The **BSE distribution** tab shows the Monte-Carlo backscattered-electron distributions. Use **Simulate** to recompute them. Only one Monte Carlo runs at a time: while one is running (started by **Simulate** or by the first step of **Build master pattern**), **Simulate** does not start another, and the status bar asks you to wait or press **Stop**. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- **Stereonet** : angular distribution (histogram of exit directions) of the backscattered electrons. The centre is the surface-normal direction, and the yellow outline marks the rectangular region subtended by the detector. **Draw axes** overlays the crystal axes. The colour scale (**Min** / **Max**, **Color**) and the nominal angular resolution of the histogram (**Resolution**) are adjustable. The bins divide the radius of the equal-area projection into equal parts, so their angular width varies with position.
- **ΔE (keV)** : energy-loss distribution of the backscattered electrons.
- **Depth (nm)** : distribution of the source depth of the detected backscattered electrons, as defined by **Source depth (MC)** (default: the last inelastic scattering event) — the same depth definition that weights the master pattern. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.cs: BSE 深さ分布で GetMonteCarloSourceDepth を使用) -->

These distributions are computed by the same Monte-Carlo engine as [Electron trajectory](8-electron-trajectory.md) and are used to weight the master pattern. Changing the crystal or the accelerating voltage discards these results together with the master pattern (a change made while the window is closed takes effect when it is reopened); the status bar says what was discarded. Double-click the **ΔE** or **Depth** graph to copy its values to the clipboard as text (x and y, tab-separated). <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Overlays

![Overlays](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

The **Overlays** tab configures the annotations drawn on the EBSD pattern.

- **Background color** : background colour.
- **Detector outline** : the detector outline. **Show frame** (the yellow rectangle at the detector edge) / **Show mesh** (division grid).
- **Show Kikuchi lines** : draw Kikuchi lines. **Line width** / **Color**, and **Apply structure factors to Kikuchi line intensity** (weaker reflections appear closer to the background color).
- **Kikuchi line criteria** : which Kikuchi lines to draw: **Structure factor** (**Top** *N* by structure-factor magnitude, including any consecutive symmetry-equivalent reflections at the cutoff) or **1/d cutoff** (those with 1/d below a threshold, nm⁻¹). Switching between the two redraws the lines at once. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Show Kikuchi line indices** : show indices of the Kikuchi lines (bands).
- **Show zone axis indices** : show zone-axis indices.
- **Text settings** : **Text size** / **Color** of the index labels.

---

## Master pattern

![Master pattern](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

The master pattern is the backscatter diffraction intensity over all directions, computed in advance by the dynamical theory with **Build master pattern** (**Stop** interrupts the running calculation).

If any atom site has no atomic displacement parameter (B is unset or practically zero), the Monte Carlo and the master pattern use an isotropic B = 0.5 Å² for those sites. No dialog appears and the crystal itself is not changed. The status bar shows a note such as *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, and the site names are stored in the saved master-pattern file (`*.rpmp`). With B = 0 these sites would contribute no absorption from thermal diffuse scattering, and a master pattern with **Non-local source** would be blank if every site had B = 0. Sites with anisotropic parameters (Bij) are left as they are. If you know the actual values, enter them in the main window. To write B = 0.5 Å² into the crystal itself, so that the other calculations use it as well, press **Set missing B**, which is shown only when such sites exist.

For EBSD alone there is no need to change the crystal. **Save the master pattern first if you need it.** Confirming **Set missing B** with **OK** changes the crystal and clears the current master pattern and Monte Carlo results.

**Save** writes the current master pattern to a file (`*.rpmp`, ReciPro master pattern). When the Monte-Carlo electrons are available they are saved too. **Load** reads such a file instead of building the pattern again; the file must have been made for the same crystal (cell, atoms and B) and the same accelerating voltage. If they differ, the reason is shown; files saved by this version also contain the crystal, and you can choose to add that crystal to the crystal list (and set the accelerating voltage) and load the file (the crystal in a file saved by v.4.954 cannot be restored; select the same crystal before loading it). If the file holds the Monte-Carlo electrons and the sample tilt and the energy threshold are the same as now, the Monte Carlo is not run again, so the result is exactly the same each time the file is loaded. This also requires the same settings of the electron transport and the same number of incident electrons. Files saved by v.4.957 or earlier do not record the transport settings, so the Monte Carlo is run again for those files. If the file was computed with an older version of the physics, it is still loaded and the status bar shows a warning; build the pattern again to use the current physics. A file for grid 512 is about 0.6–0.8 GB and loads in about a second (files saved before v.4.954 are about 1.3 GB and are still read). For example, from v.4.955 the elastic scattering factors of neutral atoms are Kirkland instead of Peng; a file saved before that keeps its Peng values even after loading, and the values are not recalculated. <!-- 261129Cl 物理の版 261128 の例 (codex2 第 12 回) --> <!-- 261124Cl 追加: FormEBSD.cs buttonSaveMasterPattern_Click / buttonLoadMasterPattern_Click -->

- **2D** tab : equal-area (Lambert) projection of a hemisphere. **Hemisphere** selects the projected hemisphere (+Z / −Z).
- **3D** tab : a sphere with the intensity mapped onto it. It can be rotated with the mouse, and an inset at the top-left shows the synchronised crystal axes (a/b/c). **Axis labels** / **Axis arrows** toggle the labels/arrows, and **View along** looks down the zone axis [u v w] entered next to it.
- **Energy / Depth** sliders : select the energy/depth slice to preview.
- Either view can be sent to the clipboard with **Copy**.
- **Save movie** (**3D** tab) : saves a movie (MP4) of the spherical master pattern rotating. The rotation direction, speed, duration, fps and quality are set in the same "Movie setting" dialog as in the [Structure Viewer](5-structure-viewer.md). Only this 3D view rotates; the crystal orientation (the Euler angles in the main window) is not changed.

![Master pattern, 3D tab](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Dynamical simulation parameters

![Dynamical simulation parameters](../assets/cap-en-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Number of diffracted waves** : requested number of diffracted beams in the Bloch-wave calculation. Increasing the count can improve accuracy and increases the computational cost. The default is 32. The positions and widths of the bands follow from the geometry and can be seen with few waves. Band intensities need many more: in a test on Si at 20 keV (one energy, depth-weighted yield), 32 waves differed from a 300-wave calculation with the more accurate dressed-tail method by up to 27 %, and 64 waves still by up to 26 %. To compare intensities, raise the number to several hundred and check that the result no longer changes.
- **Grid** : resolution of the master-pattern grid (pixels per side, 64–8192; default 384). A finer grid shows thinner lines and sharper band edges, but the time and memory of the master pattern grow with the square of this number: the master pattern of 256 takes about half the time of 384, which helps for low-symmetry crystals or when memory is short. Very fine grids need an enormous amount of memory (with the default 16 energies × 40 depths, about 31 GB at 2048, 118 GB at 4096 and 466 GB at 8192; the finished master pattern itself takes about 70 % of it), so the numbers of energy and depth steps must be reduced drastically before they become usable. If memory runs out, the status bar shows "MasterPattern failed" and suggests a smaller grid.
- **Energy and depth ranges from MC (automatic)** (default on) : while checked, the Monte Carlo sets the two ranges below and their boxes are read-only; when unchecked, the master pattern is built with the ranges typed in the boxes (see [Workflow](#workflow)), and those ranges are kept for the next start. The setting is kept for the next start. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Energy from … to … with step of …** : energy range and step integrated over (keV); set automatically from the Monte-Carlo result while the box above is checked.
- **Depth from … to … with step of …** : depth range and step integrated over (nm), measured as the path length along the exit direction; likewise set automatically. The automatic depths are unequally spaced, so the boxes show the shallowest point, the upper end and the first interval as a guide; unchecking automatic range selection and entering the values gives equally spaced depths with the specified step.
- **Use non-local absorption model** : calculates separately for each direction how thermal diffuse scattering weakens the electron waves in the crystal. This can be more accurate, but the master pattern takes much longer.
- **Non-local source** (default on) : replace the local (atom-site) backscatter source with the non-local absorptive-potential form (U'_back integrated over the backward hemisphere). Both use the same physical cross-section, so this is a model switch rather than an additive background. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.Designer.cs: checkBoxTDSBackground.Checked = true / Version.cs ver4.949) -->
- **Source depth (MC)** : which Monte Carlo event defines the depth of the coherent backscatter source used for the (energy × depth) weighting: the last inelastic event (default), the last transport event of any kind, or the last decoherence event. In the last case an event resets the source only when it is localized enough to leave which-atom information in the sample: elastic events with the thermal-diffuse probability 1 − exp(−2B s²) from the Debye–Waller factor (coherent Bragg scattering, already in the Bloch waves, does not), inelastic events always for core/high-loss excitations and, for valence excitations, only with the fraction whose momentum transfer exceeds the plasmon cutoff q_c = ω_p/v_F (plasmons and delocalized electron–hole pairs preserve the Bloch state). Shallower sources carry weaker Kikuchi modulation, so the last option sets the diffuse background from transport alone, without a free parameter. Changing it re-bins the stored electrons without re-running the Monte Carlo.
- **Contrast falls with energy loss** (default on; kept for the next start, $E_c$ is not; $E_c$ = 0.8 keV in asymmetric-Gaussian mode and 0.9 keV in histogram + per-electron A mode) : scales the Kikuchi contrast of each energy slice by $A(E) = \exp[-(E_0 - E)/E_c]$, where $E_0$ is the beam energy and $E$ the exit energy, and moves the lost part into a flat, direction-averaged pedestal, so the brightness without band contrast is unchanged. Electrons that have lost much energy contribute little sharp Kikuchi contrast. With this correction off, every slice retains its full contrast. In a Si004 test at 20 kV using a Gaussian energy distribution and detector-averaged weights, the median band-width ratio across reflections was about 1.12 relative to monochromatic electrons at $E_0$. $E_c$ is an effective parameter, not a material constant; smaller values give stronger attenuation. The asymmetric-Gaussian default of 0.8 keV is based on a calibration, under the original calculation settings, to the band widths of a measured Si pattern at 20 kV (the Si004 dataset; effective-wavelength ratio α ≈ 1.017). Calibrated values depend on the material and on the reflections used; for Botallackite, about 0.43–0.71 keV was obtained with different reflection selections. For quantitative band-width comparisons, recalibrate $E_c$ whenever the energy/depth grid, the synthesis method or the evaluation measure changes. Changing it only re-weights the existing slices, without recomputing the master pattern or the Monte Carlo.
- **Surface amorphous layer** : thickness (nm) of a non-crystalline surface layer (native oxide, contamination, polishing or ion-milling damage). Electrons whose coherent backscatter source lies inside the layer carry no Kikuchi modulation and are added as a direction-averaged, uniform contribution subject to the selected energy weighting. Source depths below the layer are measured from the crystal–layer interface. Electron transport through the layer is approximated using the composition and density of the crystal. 0 disables it; changing it re-bins the stored electrons without re-running the Monte Carlo.
- **Weight by phosphor response** (default on, E_dead = 2 keV) : weight each Monte Carlo electron by the light yield of a phosphor screen, φ(E) = max(0, E − E_dead), instead of counting every electron once. Higher-energy electrons leave the tilted sample more in the forward direction, so the weighting lowers the top-to-bottom intensity gradient of the pattern (for Si at 20 kV from about 2.5 to 1.7 across the detector) and slightly reduces the zone-axis brightness. It applies to the detector-plane binning and to the per-bin energy distribution; changing it re-bins the stored electrons without re-running the Monte Carlo. Turn it off for a direct electron detector that counts electrons. E_dead is the dead-layer (threshold) energy of the phosphor; typical values are 0–3 keV for a P43 screen with an aluminium coating.
- **Energy filter E >** (keV; default 0 = off) : an ideal high-pass energy filter in front of the detector. When the threshold is positive and below the incident energy, electrons with exit energies at or below it are excluded. A threshold at or above the incident energy disables the filter. Changing it re-bins the stored electrons without re-running the Monte Carlo or rebuilding the master pattern. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.resx: numericBoxEnergyFilter.ToolTip / FormEBSD.cs: McEnergyFilterMinKeV) -->
- **Energy distribution from MC histogram** (default off) : builds each direction bin's exit-energy distribution from the raw Monte Carlo histogram (φ-weighted, split linearly between the two neighbouring energy slices of the master pattern) instead of an asymmetric Gaussian fitted to the mean and the one-sided spreads. The Gaussian approximation can underestimate the peak near the beam energy by a factor of 2–3 and make the bands appear wider. When this is on, the A(E) of **Contrast falls with energy loss** is also applied to each electron at its own exit energy before it is split between the energy slices, instead of being evaluated at the slice energies. In histogram + per-electron A(E) mode, an unedited E_c switches to the provisional 0.9 keV value from the median widths of 18 fixed Si004 bands at 20 kV; other measures (for example whole-image correlation) give different values. After you edit E_c, switching distributions keeps your value. Changing it re-bins the stored electrons without re-running the Monte Carlo.

---

## EBSD pattern

![EBSD pattern](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

The centre panel shows the EBSD (Kikuchi-band) pattern for the current crystal orientation. The bar above the pattern controls what is drawn and how it is copied.

- **Dynamical EBSD** : projects the built master pattern onto the detector; unchecked leaves a plain background.
- **Overlays** : draws the Kikuchi lines, indices and detector outline configured in the **Overlays** tab.
- **Experimental image** : overlays the loaded experimental image (see below).
- **Flip L-R** : mirrors the pattern and all its overlays left-right. Unchecked (the default) is the view from the detector towards the sample, i.e. the pattern as an EBSD camera records it; check it only if your experimental image has the opposite handedness.
- **Resolution** (mm/px) and **Size (W×H)** (px) : resolution and size of the displayed view.
- **Save** : saves the pattern to a file, using the range and resolution selected next to it. The format (PNG / TIFF / EMF / SVG / PDF) is chosen in the save dialog. EMF, SVG and PDF keep the Kikuchi lines and index labels as vectors. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** writes the raw intensities on the detector pixel grid instead of an image. Its `#` header lines record the conditions (crystal, detector raster and pixel size, voltage, detector and sample tilts in degrees, detector X/Y/Z, …) and the minimum and maximum. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - A TIFF is written as 16-bit grayscale (not quantised to 256 levels) when the range is **Detector**, **Dynamical EBSD** is shown and no experimental image is overlaid (none is loaded, or **Experimental image** is unchecked). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> In that case the **Overlays** are left out whatever their checkbox says, and the pixel values are the pattern mapped linearly from its own minimum–maximum onto 0–65535 (the minimum and maximum used are reported in the status bar; use the csv export when absolute values are needed).
- **Copy** : copies the pattern to the clipboard, using the range and format selected next to it.
  - **Current** copies the area currently shown (as panned and zoomed); **Detector** copies only the detector area, in which case the yellow frame is left out so the image ends exactly at the detector edge.
  - **emf** copies an Enhanced Metafile, keeping the Kikuchi lines and index labels as vectors; **bmp** rasterizes everything.
  - **Match detector resolution** normally copies at one image pixel per detector pixel. When unchecked, the on-screen resolution is used. In either case, images with a longer side exceeding 4096 px are scaled down proportionally to that limit.

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.resx: tabPageOutputParameter.Text / checkBoxWithBSEDistribution.Text) -->
### Simulated pattern

Before the first master pattern is built, only the display rows below (BSE distributions and slice, brightness and contrast, colour) are disabled; the Monte-Carlo settings (**Source depth (MC)**, **Contrast falls with energy loss**, **Surface amorphous layer**, **Weight by phosphor response**, **Energy filter E >**, **Energy distribution from MC histogram**) can be changed from the start. <!-- 261106Cl 作者の決定 F16 -->

- **With BSE angular/energy distributions** (default on) : when checked, the pattern is composited by weighting with the BSE distribution (energy, depth, direction) rather than a single slice.
- **Energy / Depth** : when the above is off, select the energy/depth slice to display.
- **Brightness** (**Min** / **Max**), **Contrast**, **Polarity**, **Color** : the black and white points of the simulated pattern as a percentage of the display range (linear sliders), the width of that range, its polarity and the colour scale. Contrast 0 makes the display range equal to the intensity range of the pattern itself; -1 widens it tenfold (contrast ten times weaker) and +1 narrows it to a tenth, with the centre held fixed.
- **Flatten background** (**FWHM**, px; default off, 100 px) : subtracts a Gaussian-blurred copy of the simulated pattern from itself, removing the slowly varying brightness distribution so that bands and zone axes can be compared with a background-corrected experimental pattern. The FWHM is given in detector pixels and does not depend on the zoom. It affects the displayed image and the PNG/TIFF export; the CSV export keeps the raw values.

### Experimental image

![Experimental image](../assets/cap-en-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Drop an EBSD image file (TIFF, PNG, BMP or JPEG; 16-bit TIFF is read at full depth) anywhere on the window to load it as the experimental pattern. It is drawn over the detector area — above the simulated pattern and below the Kikuchi-line overlays — so the simulation can be compared with the measurement directly. Loading an image also sets the detector **Width** and **Height** to the image size.

- **Brightness** (**Min** / **Max**), **Contrast** : the black and white points of the overlaid image as a percentage of its display range, and the width of that range (linear sliders, same convention as for the simulated pattern). These act on the experimental image only.
- **Flatten background** (**FWHM**, px; default off, 100 px) : subtracts a Gaussian-blurred copy of the experimental image from itself, removing its slowly varying brightness distribution. The intensity sliders then act on the flattened values.
- **Match to image** : sets **Min**, **Max** and **Contrast** of the simulated pattern so that the 2nd and 98th percentiles of its intensity distribution match the displayed grey levels of the corresponding percentiles in the experimental image. The match uses percentiles, so it does not depend on the orientation solution and is insensitive to a pedestal or to a few bright zone-axis pixels. Polarity, Color and both **Flatten background** settings are left alone, so flatten both sides or neither before pressing it.
- **Opacity** : opacity of the overlaid image, from 0 (invisible) to 100 % (opaque). Lower it to see the simulated pattern underneath.

The orientation that explains the image is then searched for with one of two engines.

- **Radon search** : matches kinematical Kikuchi-band templates against the Radon (line-detection) map of the experimental image. It works without a master pattern; when one exists, the candidates are re-ranked using the Radon score together with robust ZNCC (zero-mean normalized cross-correlation) against the simulated pattern.
- **Dictionary search** : generates patterns for a grid of orientations from the dynamical master pattern and compares them with the experimental image using robust ZNCC. Candidates are ranked using both the Radon score and ZNCC. A master pattern is required. Search time depends on the settings and the computer.

**Find orientation candidates** runs the selected engine and lists up to 10 candidates, best first; when a master pattern is available the top candidate undergoes further orientation refinement using image correlation. The columns are:

| Column | Meaning |
|--------|---------|
| **#** | Rank (0 = best) |
| **Score** | Radon band-evidence *z* value |
| **Bands** | Matched bands / predicted bands in the field of view (Radon search only, shown as 0/0 for dictionary search) |
| **ZNCC** | Correlation with the simulated pattern |
| **Strong bands (hkl)** | Indices of the matched bands (Radon search only) |

**Clicking a row applies that orientation to the whole program**, so the simulated pattern is redrawn beneath the experimental image and the crystal orientation of every other window follows.

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormEBSD.cs: HandleZoneAxisDoubleClick / buttonFindZoneAxis_Click、FormEBSD.resx の各 ToolTip) -->
### Zone-axis picking

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

Instead of matching the whole image, the orientation can also be found from band intersections (zone axes) picked by hand on the experimental image.

- **Zone axis** : turns picking on. While it is on, a left double-click on the pattern adds a point, <kbd>CTRL</kbd> + right-click removes the point within 5 screen pixels, and a left-click selects the point within 5 screen pixels (drawn in yellow; the others are cyan, numbered). While it is off, double-click selects a detector cell as usual.
- **[u v w]** : the zone-axis index of the selected point. Leave 0 0 0 to let the search assign it; typing an index constrains the search (useful for low-symmetry crystals and high-index axes).
- **+ geometry** : also optimizes the detector centre (X, Y, Z, mm) together with the orientation by minimizing the pixel residual between the predicted and picked zone-axis positions. It needs at least 4 assigned points; selecting a candidate then applies the refined geometry as well.
- **Find** : searches the orientations that explain the picked zone axes (at least 2 points; three are usually enough, two are ambiguous). The angular tolerance is 2°, retried at 5° if nothing is found. Up to 10 candidates are written to the same candidate table, and clicking a row applies them as above.
- **Clear** : removes all picked points, the typed indices and the candidates of the last zone-axis search (no undo). Loading a new experimental image does the same.

**Calibrate geometry** refines the detector geometry — pattern centre (PC) and detector distance (DD) — alternately with the orientation, by maximizing the ZNCC between the simulated and experimental patterns. It requires the master pattern, keeps the detector tilt fixed, and writes the result back to the **Coordinates of detector center** X/Y/Z boxes, keeping the detector on the side (+Y or −Y) where it was placed. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> If the pattern-centre shift during the SEM beam scan is sufficiently small, the calibration obtained at the start of the experiment can be used for a series of images.

---

## See also

- [Electron trajectory](8-electron-trajectory.md) — Monte-Carlo electron-trajectory / BSE simulation used for the angular/energy/depth weighting.
- [Diffraction simulator](7-diffraction-simulator/index.md) — dynamical (Bloch-wave) electron diffraction.
- [Appendix A1. Coordinate Systems](appendix/a1-coordinate-system/2-diffraction.md) — definitions of the sample/detector coordinate systems.
