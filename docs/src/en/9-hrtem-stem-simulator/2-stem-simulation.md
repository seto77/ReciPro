# STEM Simulation

**STEM (Scanning Transmission Electron Microscopy)** simulation computes scanning transmission electron microscopy images.

![Simulator in STEM mode](../../assets/cap-en-auto/FormImageSimulator-stem.png)

> For the controls on the left (result display, brightness and normalisation), see the [overview page](index.md#display-settings).

!!! tip "For a first calculation"
    1. Select a crystal and beam direction in the main window. Choose **STEM**.
    2. Set the accelerating voltage, convergence semi-angle, inner and outer detector angles and specimen thickness.
    3. Leave **Method** and **Angular resolution** at **Auto**. For EDX, select **Calculate EDX maps**.
    4. Check the predicted method on the line under the method settings and click **Simulate**.
    5. Check the settings actually used below the controls and any warnings in the status bar. Before comparing intensities, check convergence as described in [Accuracy and limits](#method-accuracy).

---

## Overview

A convergent electron beam is scanned across the specimen, and the transmitted and scattered electrons at each scan position are collected by annular detectors.

### Calculation flow

1. Calculate how the electron waves propagate through the crystal for the incident directions in the convergent probe, using dynamical diffraction theory ([calculation methods](#calculation-methods)).
2. Integrate the scattered intensity over the detector's angular range.
3. Both elastic and thermal-diffuse scattering (TDS) contributions can be computed.

See [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md) for the theory.

---

## Detector types

| Detector | Angle range | Main contribution | Contrast |
|----------|-------------|-------------------|----------|
| **BF** (bright field) | 0 – convergence angle | Elastic | Phase contrast |
| **ABF** (annular bright field) | Inner part of the convergence angle | Elastic | Light-element sensitive |
| **LAADF** (low-angle annular dark field) | Just outside the convergence angle | Elastic + TDS | Strain sensitive |
| **HAADF** (high-angle annular dark field) | Well outside the convergence angle | TDS (inelastic) | Z-contrast ($\propto Z^2$) |

> **Typical detector settings** (available from the right-click menu of the STEM options; the values are for a convergence semi-angle α of about 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> These presets set only the detector angles, not α. ABF (12–24 mrad) lies inside the bright-field disc only when α is 24 mrad or more, as with an aberration-corrected probe (Cs ≈ 0). If you raise α with the default Cs of 1 mm, the probe becomes broad, in the experiment as well; see [Recommended convergence semi-angle](#recommended-alpha).

---

## Specimen parameters

![Specimen parameters](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Thickness** : specimen thickness (nm). This value is ignored only when **Thickness (nm)** is checked in **Serial image** mode.

---

## TEM conditions

![TEM conditions](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parameter | Description | Default / typical |
|-----------|-------------|-------------------|
| **Acc. voltage** | Accelerating voltage (kV). The relativistically corrected electron wavelength is shown alongside | 200 kV |
| **Defocus Δf** | Defocus of the objective (probe-forming) lens (nm) | −57.8 nm |
| **Cs** | Spherical aberration coefficient (mm). Affects the probe size | 0.5–1.0 mm |
| **Cc** | Chromatic aberration coefficient (mm) | 1.0–2.0 mm |
| **ΔV** | Full width at half maximum of the electron energy spread (eV) | 0.5–2.0 eV |

> **β (illumination semi-angle) is disabled in STEM mode**, because the convergence angle α takes its role. The aberration function $\chi$, the sign of Δf (negative = underfocus) and the right-click menu of **TEM conditions** (zero aberrations, Scherzer defocus, microscope presets) are the same as in [HRTEM simulation](1-hrtem-simulation.md#tem-conditions).

---

## STEM options (optical)

![STEM options (optical)](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Set the geometry of the convergent probe and the annular detector. Each angle is also shown converted to a reciprocal-space radius $\sin\theta/\lambda$ (nm⁻¹) on the right.

| Parameter | Description | Default / typical |
|-----------|-------------|-------------------|
| **Conv. semi-angle α** | Semi-angle of the convergent probe (mrad). Larger values give a finer probe when aberrations are small. Changing the angle also changes the diffraction contrast. See [Recommended convergence semi-angle](#recommended-alpha) | 10 mrad (default); about 10 mrad without an aberration corrector (Cs ≈ 1 mm), 20–30 mrad with one |
| **Annular detector — Inner radius** | Inner collection semi-angle of the annular detector (mrad). Signal inside this angle is excluded | 80 (default, HAADF); BF: 0 |
| **Annular detector — Outer radius** | Outer collection semi-angle of the annular detector (mrad). Signal at or beyond this angle is excluded | 250 (default, HAADF); BF: 5 |
| **Effective source size (FWHM)** | Effective electron source size (pm). Every Elastic / TDS / EDX image is convolved with a Gaussian of this width, even one smaller than a pixel. Larger values blur the image and reduce fine-detail contrast | 20 pm (default) |

The detector angles apply only to the Elastic / TDS / Elastic &TDS images, not to STEM-EDX maps. The defaults apply on first start only; afterwards the last-used values are restored. In a microscope, the inner and outer angles of an annular detector both change with the camera length, and their ratio is fixed by the detector. Enter the pair of angles for the camera length used in the experiment.

### Recommended convergence semi-angle {#recommended-alpha}

Cs is a property of the objective lens and cannot be changed in an experiment, but the convergence semi-angle α can be chosen (with the condenser aperture and the lens settings). Beyond a certain α, spherical aberration spreads the probe. A common choice is the STEM Scherzer condition (Kirkland), which gives the finest probe for a given Cs and wavelength λ:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0.5 | 13.5 / −56 | 12.8 / −50 | 11.9 / −43 | 11.2 / −38 |
| 1.0 | 11.4 / −79 | 10.8 / −71 | 10.0 / −61 | 9.4 / −54 |
| 1.2 | 10.9 / −87 | 10.3 / −78 | 9.6 / −67 | 9.0 / −60 |
| 2.0 | 9.6 / −112 | 9.0 / −100 | 8.4 / −87 | 7.9 / −77 |

Each cell gives α_opt (mrad) / Δf_opt (nm; negative: underfocus).

- Under these conditions, the repeated probes do not overlap up to a thickness of about 200 nm or more, even with the automatic **Angular resolution** of Per direction (0.4 mrad; see [Accuracy and limits](#method-accuracy)). The default defocus, −57.8 nm, is the HRTEM Scherzer defocus (200 kV, Cs = 1 mm) and is close to Δf_opt.
- A larger α needs a finer angular resolution. With **Auto** in Shared matrix, the step becomes finer as the probe spreads.
- With an aberration corrector (Cs of a few µm or less), the formula gives 50 mrad or more, but higher-order aberrations (such as C5), which ReciPro does not include, limit α to about 20–30 mrad in practice. With Cs ≈ 0, the probe spreads mainly through the thickness ($R \approx t\alpha$); at 200 kV and α = 25 mrad, the 0.4 mrad of Per direction is still enough up to about 120 nm.
- The best α also depends on the source size, the chromatic aberration and the purpose; for ABF, for example, α must be at least the outer detector angle.

---

## STEM options (simulation)

![STEM options (simulation)](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Method** : **Auto** (default), **Shared matrix** or **Per direction** (see [Calculation methods](#calculation-methods)). **Auto** uses Shared matrix, unless a macro has set an option that only Per direction has (such as `STEM.HolzBothSides` or `STEM.TdsKernel`). The line below shows the method for the current conditions, and boxes that the method does not use are hidden.
- **Angular resolution** : step between the incident directions in the probe (mrad). Choose **Auto** (default) or enter a value.
    - **Auto** : Shared matrix chooses the steps from the lens aberrations, the specimen thickness and the crystal. The box shows “—”; after the calculation, the **Solved** line shows the coarse step at which the waves in the crystal were calculated (see [Appendix A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) for the coarse step and the interpolation). Per direction uses 0.4 mrad, or a finer step for a small convergence semi-angle.
    - **A fixed value** : clear **Auto** to enter the step. Smaller values sample the probe more finely but take longer. Shared matrix divides the reciprocal-lattice vectors into equal steps no larger than this value and calculates every direction, without interpolation. The line under the box shows the number of directions and the step (for example `12,597 incident directions, step 0.399 mrad`).
    - When Per direction uses the square grid (see the table in [Calculation methods](#calculation-methods)), the line under the box shows its division (for example `Grid: 132²`). See [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling) for the formula and the measured convergence.
- **Slice thickness (TDS)** (Per direction only) : specimen slice thickness (nm, default 1, range 0.1–10) used when computing the TDS (thermal-diffuse, inelastic) intensity. Smaller values give finer integration over depth but take longer.
- **Solved** (**Basis used** for Per direction) : the conditions used for the displayed image. For Shared matrix with the automatic angular resolution, this line gives the number of incident directions for which the waves in the crystal were actually calculated, and their spacing, for example `Solved: 517 directions, 2.19 mrad apart`. An orange line `Thermal vibration limited to B = 20 Å²` lists atoms whose displacement parameters are too large (see [Accuracy and limits](#method-accuracy)). For Per direction, see [Beam selection in Per direction mode](#per-direction-basis). For details, point to the status bar or use the macro `STEM.BasisSummary()`.

---

## Calculation methods {#calculation-methods}

| | Shared matrix | Per direction |
|---|---|---|
| How it is solved | The crystal is divided into layers of atoms, and the waves pass through them in turn. Many incident directions share one scattering matrix | The Bloch-wave eigenvalue problem is solved for each incident direction |
| Waves included | Chosen automatically from the detector and the crystal, including scattering into higher-order Laue zones (HOLZ) and elastic scattering at high angles | About as many as set by **Diffracted waves** |
| Thermal diffuse scattering (TDS) | Scattered electrons are followed to the exit surface, including their later diffraction and further thermal diffuse scattering | Only the first thermal diffuse scattering, with a local approximation of the detector kernel. The later diffraction is not included |
| EDX | Ionization by thermally scattered electrons is included, with the way these electrons gather along the atomic columns | Thermally scattered electrons are assumed to spread evenly over the unit cell |
| Grid of incident directions | Aligned with the reciprocal lattice. With the automatic angular resolution, calculated at a coarse step and interpolated | Aligned with the reciprocal lattice for a beam along a zone axis normal to the specimen surface, if every reflection used falls on it; otherwise a square grid with interpolation |

Both methods work for any crystal orientation and for isotropic, anisotropic or no atomic displacements (static lattice).

Normally, leave **Method** on **Auto**, which calculates with Shared matrix. Use Per direction to compare with results of earlier versions, or to select the diffracted waves and study their contribution to the image.

**Theory of Shared matrix.** The physical model is that of the frozen-phonon method: the atoms vibrate independently. No random numbers are used, so there is no statistical noise as in the frozen-phonon method. See [Appendix A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) for why many directions can share one scattering matrix, and for the literature.

**Specimen surfaces.** Shared matrix assumes that both specimen surfaces are perpendicular to the beam, and averages images for different heights at which the surface cuts the atomic columns. Columns that differ only in this height (those related by a lattice translation, or by a screw axis or glide plane parallel to the beam) therefore have the same brightness, although they can differ in a real thin specimen. For aegirine (NaFeSi₂O₆) along [011], for example (200 kV, α = 20 mrad, detector 80–250 mrad), the brightness of the Fe columns can range from 83 to 107 % of the average at a thickness of 5 nm, and from 95 to 105 % at 20 nm. The effects of a known surface structure in a thin specimen, or of the shape of a nanoparticle, cannot be calculated.

**Examples of calculation time.** With 8 threads on an AMD Ryzen 9 9950X, HAADF images along [001] ([110] for GaAs and Si) at 200 kV (α = 10 mrad, detector 80–250 mrad, thickness 20 nm, 64 × 64 pixels, automatic angular resolution) took 2–4 s for SrTiO₃, Au, GaAs, Si and quartz, 5–6 s for olivine and albite, 9–10 s for pyrope and 15–16 s for enstatite.

### Accuracy and limits {#method-accuracy}

!!! warning "Before comparing intensities with an experiment"
    The accuracies given here come from comparisons with more rigorous calculations that use the same model of the atoms. Differences from an experiment also include other effects, such as errors in the atomic displacement parameters and the specimen thickness, the detector response, amorphous surface layers and scattering by plasmon excitation.

**Shared matrix**

- **Comparison with the frozen-phonon method.** Compared with frozen-phonon multislice calculations by a different program under 24 conditions, including SrTiO₃, Au, WC and solid solutions (30–1000 kV, thickness 0.8–41 nm, detector 80–250 mrad), the root-mean-square difference of the mean intensity was 0.5 % and the largest was 2.6 %, for Au at 1000 kV.
- **Automatic angular resolution.** Compared with calculations of every direction at a fine step under 27 conditions, including zone axes with high indices, low-angle detectors and large convergence semi-angles, the image means differed by less than 0.3 %, and individual pixels by less than about 1 % of the image mean.
- **Conditions with larger errors.** In thick specimens that contain heavy elements (such as 60 nm of PbTe or Pt), the high-angle intensity is about 1 % too low. Detectors with a narrow range of about 10 mrad can have errors of 1–2 %, and heavy elements at 1000 kV errors of 1–3 %. In structures where a heavy atom with an occupancy below 1 is split over two sites 0.03–0.1 nm apart, the high-angle intensity can be wrong by several percent.
- **Large thermal vibrations.** Atoms whose displacement is equivalent to an isotropic $B$ above 20 Å² are calculated with 20 Å². The orange line in *STEM options (simulation)* and the status-bar tooltip list these atoms and their original values; check that the values are correct.
- To check a result, clear **Auto** at **Angular resolution** and compare with images calculated for every direction at smaller and smaller steps.

**Per direction**

- **Treatment of thermal diffuse scattering.** The later diffraction and further thermal diffuse scattering of scattered electrons are not calculated. The detector kernel uses a local approximation, which is less accurate for narrow detectors, heavy elements and low accelerating voltages. The intensities of dark-field images can therefore differ from those of Shared matrix by tens of percent, and more diffracted waves do not remove the difference. Do not compare absolute intensities between images calculated with different methods. The table gives the range of the relative difference of the image mean from Shared matrix (along [001], 200 kV, α = 10 mrad, $B$ = 0.5 Å² (0.6 Å² for Au), 10–40 nm, 80–400 diffracted waves).

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Number of diffracted waves.** Increase **Diffracted waves** in steps until neither the intensities at the positions of interest nor the image mean change.
- **Square grid.** On the square grid, the amplitudes are interpolated between the incident directions, and a coarse step represents the edges of the aperture and the detector poorly. Local intensities and contrast can change for thick specimens, narrow bright-field detectors and large aberrations; check with a smaller **Angular resolution**.

**Both methods**

- **Repeated probes.** Sampling the incident directions at a step Δθ makes the calculated probe repeat with a period λ/Δθ (6.3 nm for 0.4 mrad at 200 kV). If spherical aberration, defocus and the specimen thickness spread the probe to a radius $R$ larger than half of this period, the repeated probes overlap and interfere, and the contrast can be wrong by tens of percent. With Shared matrix and **Angular resolution** on **Auto**, the step is chosen so that they do not overlap. With a fixed step, and with Per direction, ReciPro estimates $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ for angles θ up to α and depths z up to the thickness (Δf < 0: underfocus). If the step is too coarse, the status bar shows a warning (the image is not changed), and the tooltip gives $R$ and the step needed, $\lambda/(2R)$. For example, at 200 kV with Cs = 1 mm, Scherzer defocus and α = 25 mrad, $R$ is about 14 nm and the step must be finer than about 0.09 mrad. At α = 10 mrad (the default), $R$ is about 1 nm and 0.4 mrad is enough. If the warning appears:

    - Set **Angular resolution** to $\lambda/(2R)$ or less, or use **Auto** with Shared matrix. This is only a calculation setting, so it removes the overlap without changing the conditions.
    - Check that the convergence semi-angle α matches the experiment. If α is larger than the angle that gives the finest probe for the Cs (see [Recommended convergence semi-angle](#recommended-alpha)), the probe is broad in the experiment as well, and the tooltip says so.
    - Cs and the ratio of the inner to the outer detector angle are fixed by the instrument. Enter the values of the instrument instead of changing them to avoid the warning.
- **Pixel size.** Choose a pixel size (**Resolution**) smaller than $\lambda/(4\sin\alpha)$: 25 pm at 200 kV and α = 25 mrad, 6.3 pm at α = 100 mrad. Larger pixels cannot show the finest details that the probe can produce, and the mean of the image can be off.
- **Correction of negative pixels.** With Per direction, the approximate detection of TDS can produce negative intensities, which are physically impossible. After applying the source-size blur, ReciPro sets negative pixels of the elastic and the TDS image to 0 separately and then adds the two images. The status bar warns if the magnitude of the minimum before correction exceeds 5 % of the maximum, or if the correction raises the mean by more than 1 % of the corrected mean. The tooltip gives the values.

### Beam selection in Per direction mode {#per-direction-basis}

- **Basis used** / **Elastic beams in the ring** describe the beams used to calculate the displayed STEM image (“—” before the first calculation). The first line gives the number of beams and, on a zone axis, the number in each Laue-zone layer *l*: `l=0` is the zero-order Laue zone, and positive *l* is the Ewald-sphere side, where the HOLZ ring appears (for example `Basis used: 305 beams (l=-1/0/1: 92/121/92)`); away from a zone axis it shows “off zone axis” instead. The second line counts the elastic beams whose centers fall inside the detector ring, and how many of them are HOLZ beams.

- **HOLZ ring** : when the beam is along a zone axis and a HOLZ ring overlaps the detector’s angular range, a third line gives the angles of the lowest-order ring, the number of its band beams, and how many of them are in the basis (for example `HOLZ ring 111–114 mrad (l=1): 44 of 228 band beams`).
    - The band consists of beams in that layer with a non-negligible elastic structure factor that can satisfy the Bragg condition for some direction within the convergence cone ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, a paraxial estimate). The elastic intensity of the ring reaches the image only through the band beams in the basis. A layer whose reflections all have zero structure factor (for example *l* = 2 along Si [111]) is skipped, although multiple scattering can still give it some intensity. For large unit cells, the band is an estimate, marked with “~”.
    - The second and third lines turn orange when the basis includes fewer than half of the band beams. This is a reminder to repeat the calculation with more beams; the color alone cannot establish the accuracy or convergence. Even with fewer than half of them, the error of the mean intensity can be small (see the table under *Diffracted waves* below).

**How beams are selected**

HOLZ beams (*l* ≠ 0) are selected in pairs (g, −g), so layers −l and +l have the same number of beams. The pairs are ranked by the sum of their importance, $\min(1, |U_g/Q_g|)$ averaged over the convergence circle ($Q_g$ includes the change with the incident direction), and the ranking fixes the number of beams in each Laue layer. A pair enters only when it is important enough, so the basis may contain no HOLZ beams at all (for example Au [001] at 200 kV with 80 beams). The zero layer is filled in order of $|g|$ by whole shells, including forbidden reflections that multiple scattering within the zero layer can excite, so the total can differ a little from the requested number.

The macro property `STEM.HolzBothSides` can select the one-sided basis, and the experimental `STEM.TdsKernel` selects the detector kernel of the TDS calculation (see [Built-in functions](../20-macro/1-built-in-functions.md)). The first line names these options when they are set.

---

## Single/serial mode

![Single/serial mode](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Single image** : compute one STEM image at the current thickness.
- **Serial image** : generate a series of images with thickness / defocus stepped in stages (set by **Start / Step / Num**; the list below can also be edited directly).

---

## Image property

![Image property](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Size (W×H)** : number of pixels in the scanned image (default 512×512).
- **Resolution** : sampling resolution (pm/px).

---

## Diffracted waves

![Diffracted waves](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Used by Per direction only**; the box is hidden when Shared matrix applies. Number of diffracted waves requested for the Bethe method (default 80). The cost of the eigenvalue problem scales as the cube of this number. **The default is for a quick look; check a result by raising the number.** The differences do not always fall steadily, so compare more than two numbers. Crystals with large unit cells (e.g. orthopyroxene) may need 1000 or more.

    The table gives the difference of the image mean (TDS and total, largest over 20–80 nm) from a reference calculation with 600–2000 beams, at 200 kV with a 25 mrad probe, an 80–200 mrad detector and $B$ = 0.5 Å². Single pixels can differ more (33 % of the image maximum for SrTiO₃ with 80 beams).

    | Crystal and direction | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0.3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

    For BF and ABF images (0–10 and 11–22 mrad), 300 beams gave largest pixel errors of 1–2 % for Si and 6–11 % for SrTiO₃, and 600 beams 1 % and 2–4 %. For EDX maps of SrTiO₃ (up to 39 nm thick) they were 3–6 % with 128 beams and about 1 % with 300.

---

## Contrast Transfer Function (STEM) {#ctf-stem}

The **Contrast transfer function (CTF)** checkbox in **TEM conditions** opens the same CTF window as in HRTEM mode. In STEM mode it has two choices:

- **Coherent imaging** : plots $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF and ACTF as in HRTEM, but $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ is taken from the effective source size ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), and PCTF / ACTF are cut at the convergence angle.
- **Incoherent imaging** : plots the incoherent transfer function, computed by integrating the lens function over the overlap of two probe-forming apertures and multiplying by $\exp(-2\pi^2\sigma_s^2u^2)$.

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## STEM display target (result side) {#stem-display-target}

![STEM image](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

The switch at the bottom-left of the window selects which scattering component of the already-computed STEM image to show, without recomputing.

| Display target | Description |
|----------------|-------------|
| **Elastic** | Elastic-scattering only image |
| **TDS** | Thermal-diffuse-scattering only image |
| **Elastic &TDS** | Sum of elastic + TDS (exactly the sum of the two images above, because all are [reconstructed from the real part](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)) |
| **EDX** | Characteristic X-ray map. The channel to show (for example `O-K`) is chosen in the combo box below. To put channels on one shared display range, turn on **EDX: common** in *Normalization* (see the [overview page](index.md#display-settings)) |

!!! note "Pixel values"
    **Elastic**, **TDS** and **Elastic &TDS** give the calculated fraction of incident electrons that reach the detector. For a detector covering all angles, the zero-thickness limits are 1 for **Elastic** and **Elastic &TDS**, and 0 for **TDS**. Adjacent annular detectors do not count an elastic beam on their boundary twice. These values are written to TIFF when **Min** / **Max** under *Normalization* and **Gaussian blur (FWHM)** under *Adjust* are all unchecked, and are returned by the macro function `STEM.GetImageValues()`. Values saved with v.4.956 or earlier are about 2.7 times larger, by a factor that depends slightly on the division of the grid.

---

## STEM-EDX elemental maps {#stem-edx}

![STEM-EDX elemental maps](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Tick **Calculate EDX maps** to compute characteristic X-ray maps alongside the STEM image. You can switch between them afterwards in [STEM image](#stem-display-target) without recomputing.

**Every element/shell channel that can be calculated for this crystal at this accelerating voltage** is computed, and the line under the checkbox lists them (for example `3 map(s): O-K, Mg-K, Al-K`). A channel is available when the accelerating voltage is within 30–400 kV, the ionisation edge lies below it and the shell is covered by the shipped data — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86). The L and M channels add up the subshells that are present. The fully relativistic ionisation form factors extend to a scattering vector of 16 Å⁻¹, or less at low accelerating voltages. Where the calculation needs a larger scattering vector, the form factor is set to zero and the channel is marked ⚠ in the EDX combo box. If no channel is available, the run is refused with an explanatory message.

When Per direction uses the square grid, the line under **Angular resolution** in *STEM options (simulation)* shows its division and the recommended one, for example `Grid: 132² (recommended: ≥48²)`. The division is set by **Angular resolution** and the convergence angle; see [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling). Below the recommended value, it turns orange and a confirmation dialog appears before the calculation starts, because the ±q Hermitian residual can exceed the tolerance and abort the run.

!!! warning "What the values are"
    For a shell channel (K, L, M) the map is the **number of inner-shell vacancies generated per incident electron**; no fluorescence yield is applied. For a line series (Kα, Kβ, Lα, Lβ, Mα), computed when **Line series (Kα, Lα…)** is ticked, it is the **number of X-ray photons generated per incident electron**, in all directions and before detection: fluorescence yield, Coster–Kronig and radiative cascades and line branching (xraylib 4.2.1) are applied; the Auger cascade is not. For both, self-absorption in the specimen, detector solid angle and detector efficiency are **not** applied. Use the maps for spatial distribution and for comparing thickness or orientation, not for absolute quantification.

### Detector parameters (reserved)

**Self-absorption**, **Take-off angle** and **Detector** are shown but disabled, because the detector model is not implemented yet. The table shows how each factor affects the intensity ratios within a map and between elements.

| Factor | Pixel-to-pixel contrast in one map | Ratio between element maps |
|---|---|---|
| Self-absorption (take-off angle) | **changes it** | **changes it** |
| Detector window / dead layer / efficiency | no effect | **changes it strongly** |
| Detector solid angle, beam current, dwell time | no effect | no effect |

### Accuracy and cost {#edx-accuracy}

EDX maps are calculated with the same [method](#calculation-methods) as the STEM image, by adding up over the specimen thickness the inner-shell ionization caused by the electrons in the specimen.

**Shared matrix**

- Compared with the frozen-phonon method, the mean intensities differed by less than 0.6 % for the K lines of SrTiO₃ and forsterite and the Sr L₃ line of SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), and by less than 0.9 % for the Au L₃ and M₅ lines.
- The weak signal of a light element that appears on a neighbouring heavy column can have an error of several percent. In crystals with Pb, the O-K intensity on the Pb columns (1/7 to 1/35 of that on the O positions) was 1–7 % too high.
- With $B$ = 0, EDX intensities can also differ greatly from reality.

**Per direction**

- The ionization by electrons that have undergone thermal diffuse scattering is added as $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Here $C(\mathbf R,z)$ is the fraction of the electrons that have not been thermally scattered down to depth $z$ for the probe position $\mathbf R$, and $\mu_{00}$ is the ionization per unit depth averaged over the unit cell. This assumes that the scattered electrons spread evenly over the unit cell, so intensities are too low for thick specimens of heavy elements.
- With too few **Diffracted waves**, the ionization of inner shells, which occurs close to the nuclei, can be underestimated; EDX maps need more of them than the STEM image. For SrTiO₃ [001] with $B$ = 0.5 Å² (200 kV, α = 25 mrad, 5 nm), the mean intensities were lower than those of Shared matrix by about 21 % (80 beams) and 12 % (160 beams) for Ti-K, and by about 6 % and 1 % for O-K. The difference depends on the element, the shell and the thickness, so do not use these values as correction factors; increase the number of diffracted waves until the intensities no longer change.
- The depth-integration error grows roughly in proportion to **Slice thickness (TDS)** — about 2–3 % at 1 nm, 4–8 % at 2 nm and 12–23 % at 4 nm (peak-relative, SrTiO₃ at 39 nm).
- On the square grid with aberrations set (for example Cs = 1 mm with Scherzer defocus at α = 25 mrad), the run may be refused with a *non-Hermitian residual* error even at a fine grid. The refusal protects the map from artefacts of a few per cent caused by too coarse angular sampling. Make **Angular resolution** substantially finer. On the grid aligned with the reciprocal lattice, this error does not normally occur, but the map is still wrong if the step is too coarse for the probe (see the repeated probes in [Accuracy and limits](#method-accuracy)). Check that a finer **Angular resolution** gives the same result.

In theory, the mean of an EDX map over the full repeat period of the crystal does not depend on the aberrations; the intensities of individual atomic columns and the mean over a limited field of view do.

With either method, negative pixels of an EDX map are set to 0 and reported in the status bar by the same criteria as for the STEM image (see [Accuracy and limits](#method-accuracy)). The tooltip gives the details for each affected channel.

---

## Computational cost

| Factor | Impact |
|--------|--------|
| **Convergence angle** | Larger → more CBED disk overlap → higher cost |
| **Diffracted waves** (Per direction) | Eigenvalue-problem cost scales as N³ |
| **Crystal and beam direction** (Shared matrix) | Larger unit cell, lower symmetry or higher zone-axis indices → longer time and more memory |
| **Atomic displacement parameters** (Shared matrix) | None, or very small → many more incident directions are needed → much longer, especially for EDX maps |
| **Thickness** (Shared matrix) | Thicker → the waves are propagated over a longer distance → longer |
| **EDX maps** | More element and shell channels → longer time and more memory |
| **Angular resolution** | With Shared matrix, **Auto** is usually fastest. With a fixed step, the number of incident directions grows as the inverse square of the step |
| **Image pixels (Size)** | For **Per direction**, only the final real-space synthesis depends on it (pixels × number of $Q$ vectors) |

---

## Importance of the temperature factor

To model thermal diffuse scattering in HAADF-STEM, specify appropriate atomic displacement parameters (isotropic B or anisotropic parameters) for each site. Use known values (e.g. from the literature); if the value is unknown, $B \approx 0.5\ \text{Å}^2$ can be used for a trial calculation.

Sites with zero displacement do not contribute to TDS. If all sites have zero displacement, the TDS intensity is zero, and dark-field images can differ greatly from an experiment. In that case an orange line in the STEM options box says **No effective atomic displacement parameters: calculated without thermal vibration (TDS = 0).** The line disappears when you supply an effective positive displacement parameter for at least one site with non-zero occupancy, so check all sites yourself.

---

## Comparison with Dr. Probe

The figure compares ReciPro with the widely used Dr. Probe GUI (v1.10) for BF, ABF, LAADF and HAADF detectors over a thickness series (2.96–60.05 nm), aberration-free (left) and with Cs = 0.2 mm, defocus = −25.9 nm (right). The two codes agree closely for all detectors and thicknesses. ReciPro v4.854, used here, predates the **Shared matrix** method, and its beam basis and normalization differ from the present ones. For the comparison of Shared matrix with another program, see [Accuracy and limits](#method-accuracy).

![STEM simulation comparison: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

A more detailed report is available as a PDF: [Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparison with py_multislice {#py-multislice}

ReciPro's STEM-EDX maps have also been compared with [py_multislice](https://github.com/HamishGBrown/py_multislice), an independent multislice / frozen-phonon code. The figure below shows O-K, Ti-K and Sr-L maps of SrTiO₃ [001] at 200 kV over a thickness series (3.91–62.48 nm), aberration-free (left) and with Cs = 0.2 mm, defocus = −25.9 nm (right). The ReciPro maps were calculated with the Per direction method of v4.945.

![STEM-EDX simulation comparison: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

The normalised map shapes agree to 1–2 % for Ti-K and Sr-L in the thin limit. The **totals** differ by ±10–17 % because the two codes take their ionization cross-sections from different sources (Bote–Salvat in ReciPro, the Allen-group tables in py_multislice). In the figure, the ReciPro / py_multislice ratio of the totals also falls with thickness, because v4.945 did not count the ionization by thermally scattered electrons. With the present **Shared matrix**, which counts it, the ratio between 3.91 and 62.48 nm (no aberrations) is 1.10–1.09 for O-K, 0.97–0.94 for Ti-K and 1.00–0.99 for Sr-L.

The full report, including the quantitative curves and the spatial-frequency analysis, is available as a PDF: [Comparison of STEM-EDX simulations by py_multislice and ReciPro (v4.945, ionisation dataset v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## See also

- [HRTEM/STEM simulator (overview)](index.md)
- [HRTEM simulation](1-hrtem-simulation.md)
- [Potential simulation](3-potential-simulation.md)
- [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md)
