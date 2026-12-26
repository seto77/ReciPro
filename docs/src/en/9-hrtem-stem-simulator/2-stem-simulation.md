# STEM Simulation

**STEM (Scanning Transmission Electron Microscopy)** simulation computes scanning transmission electron microscopy images.

![Simulator in STEM mode](../../assets/cap-en-auto/FormImageSimulator-stem.png)

> This page lists every setting that appears on the right when **Image mode = STEM**. For the result display, brightness, and normalisation controls on the left, see the [overview page](index.md). Only the STEM-specific **display target** is repeated below.

!!! tip "For a first calculation"
    1. Select a crystal and beam direction in the main window. Choose **STEM**.
    2. Set the accelerating voltage, convergence semi-angle, inner and outer detector angles and specimen thickness.
    3. Leave **Method** and **Angular resolution** at **Auto**. For EDX, select **Calculate EDX maps**.
    4. Check the predicted method on the line under the method settings and click **Simulate**.
    5. Check the settings actually used below the controls and any warnings in the status bar. Before comparing intensities, check convergence as described in [Accuracy and limits](#method-accuracy).

---

## Overview

A convergent electron beam is scanned across the specimen, and the transmitted and scattered electrons at each scan position are collected by annular detectors. ReciPro simulates the STEM image with a dynamical diffraction calculation.

### Calculation flow

1. Calculate how the electron waves propagate through the crystal for the incident directions in the convergent probe, using dynamical diffraction theory. There are two [calculation methods](#calculation-methods). The default, **Shared matrix**, treats many incident directions together.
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

> **Typical detector settings** (each available with one click from the right-click menu of the STEM options; the values are for a convergence semi-angle α of about 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> These presets set only the detector angles; α is not changed. ABF (12–24 mrad) lies inside the bright-field disc only when α is 24 mrad or more, as with an aberration-corrected probe (Cs ≈ 0). If you raise α with the default Cs of 1 mm, the probe becomes broad, in the experiment as well; see [Recommended convergence semi-angle](#recommended-alpha).

---

## Specimen parameters

![Specimen parameters](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Thickness** : specimen thickness (nm). This value is ignored only when **Thickness (nm)** is checked in **Serial image** mode.

---

## TEM conditions

![TEM conditions](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parameter | Description | Default / typical |
|-----------|-------------|-------------------|
| **Acc. voltage** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Accelerating voltage (kV). The relativistically corrected electron wavelength is shown alongside | 200 kV |
| **Defocus Δf** | Defocus of the objective (probe-forming) lens (nm) | −57.8 nm |
| **Cs** | Spherical aberration coefficient (mm). Affects the probe size | 0.5–1.0 mm |
| **Cc** | Chromatic aberration coefficient (mm) | 1.0–2.0 mm |
| **ΔV** | Full width at half maximum of the electron energy spread (eV) | 0.5–2.0 eV |

> **β (illumination semi-angle) is disabled in STEM mode**, because the convergence angle α takes its role. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: BetheMethod.cs:RunSTEM Lenz) --> Defocus and Cs enter the probe through the same aberration function $\chi$ as in HRTEM (negative Δf = underfocus; see [HRTEM simulation](1-hrtem-simulation.md#tem-conditions)). The right-click menu of **TEM conditions** (zero aberrations, Scherzer defocus, microscope presets) works here too.

---

## STEM options (optical)

![STEM options (optical)](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Set the geometry of the convergent probe and the annular detector. Each angle is also shown converted to a reciprocal-space radius $\sin\theta/\lambda$ (nm⁻¹) on the right.

| Parameter | Description | Default / typical |
|-----------|-------------|-------------------|
| **Conv. semi-angle α** | Semi-angle of the convergent probe (mrad). Larger values give a finer probe when aberrations are small. Changing the angle also changes the diffraction contrast. See [Recommended convergence semi-angle](#recommended-alpha) | 10 mrad (default); about 10 mrad without an aberration corrector (Cs ≈ 1 mm), 20–30 mrad with one <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormImageSimulator.resx:numericBoxSTEM_*.HeaderText/FooterText/ToolTip, BetheMethod.cs:RunSTEM) --> |
| **Annular detector — Inner radius** | Inner collection semi-angle of the annular detector (mrad). Signal inside this angle is excluded | 80 (default, HAADF); BF: 0 |
| **Annular detector — Outer radius** | Outer collection semi-angle of the annular detector (mrad). Signal at or beyond this angle is excluded | 250 (default, HAADF); BF: 5 |
| **Effective source size (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Effective electron source size (pm). Every Elastic / TDS / EDX image is convolved with a Gaussian of this width, even when it is smaller than a pixel. Larger values blur the image and reduce fine-detail contrast | 20 pm (default) |

The detector angles apply only to the STEM reference image (Elastic / TDS / Elastic &TDS); STEM-EDX maps do not use them. The defaults apply on first start only; afterwards the last-used values are restored. In a microscope, the inner and outer angles of an annular detector cannot be changed independently: both change with the camera length, and their ratio is fixed by the detector. Enter the pair of angles for the camera length used in the experiment.

### Recommended convergence semi-angle {#recommended-alpha}

Cs is a property of the objective lens and cannot be changed in an experiment, whereas the convergence semi-angle α is chosen by the experimenter (with the condenser aperture and the lens settings). A larger α does not always give a finer probe: beyond a certain angle, spherical aberration spreads the probe. A common choice is the STEM Scherzer condition (Kirkland), which gives the finest probe for a given Cs and wavelength λ:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0.5 | 13.5 / −56 | 12.8 / −50 | 11.9 / −43 | 11.2 / −38 |
| 1.0 | 11.4 / −79 | 10.8 / −71 | 10.0 / −61 | 9.4 / −54 |
| 1.2 | 10.9 / −87 | 10.3 / −78 | 9.6 / −67 | 9.0 / −60 |
| 2.0 | 9.6 / −112 | 9.0 / −100 | 8.4 / −87 | 7.9 / −77 |

Each cell gives α_opt (mrad) / Δf_opt (nm; negative: underfocus).

- Under these conditions, the repeated probes do not overlap even with the automatic **Angular resolution** of Per direction (0.4 mrad) up to a thickness of about 200 nm or more (see [Accuracy and limits](#method-accuracy)). The default defocus, −57.8 nm, is the HRTEM Scherzer defocus for 200 kV and Cs = 1 mm and is close to Δf_opt.
- At a larger α, the probe is broader in the experiment as well, and the calculation needs a finer angular resolution. With Shared matrix and **Angular resolution** on **Auto**, the step becomes finer as the probe spreads.
- With an aberration corrector (Cs of a few µm or less), the formula gives 50 mrad or more, but higher-order aberrations (such as C5), which ReciPro does not include, limit α to about 20–30 mrad in practice. With Cs ≈ 0, the probe spreads mainly through the thickness ($R \approx t\alpha$); at 200 kV and α = 25 mrad, the 0.4 mrad of Per direction is still enough up to about 120 nm.
- The best α in an experiment also depends on the source size, the chromatic aberration and the purpose; for ABF, for example, α must be at least the outer detector angle.

---

## STEM options (simulation)

![STEM options (simulation)](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormImageSimulator.cs:StemProbeDivision / RenewProbeGridLabel, FormImageSimulator.resx:numericBoxSTEM_SliceThicknessForInelastic.HeaderText) -->
- **Method** : how the image is calculated: **Auto** (default), **Shared matrix** or **Per direction**. **Auto** uses Shared matrix, unless a macro has set an option that only Per direction has (such as `STEM.HolzBothSides` or `STEM.TdsKernel`). The line below shows the method for the current conditions, and boxes that the method does not use are hidden. Shared matrix does not use **Diffracted waves** or **Slice thickness (TDS)**. See [Calculation methods](#calculation-methods).
- **Angular resolution** : step between the incident directions in the probe (mrad). Choose **Auto** (default) or enter a value.
    - **Auto** : Shared matrix chooses the steps from the lens aberrations, the specimen thickness and the crystal. The waves in the crystal are calculated only for incident directions at a coarse step and interpolated between them (where interpolation would not save time, every direction is calculated). The lens aberrations and the aperture are included at a fine step. The steps are chosen during the calculation, so the box shows “—”; after the calculation, the **Solved** line shows the coarse step. Per direction uses 0.4 mrad, or a finer step for a small convergence semi-angle.
    - **A fixed value** : clear **Auto** to enter the step. Smaller values sample the probe more finely but take longer; the number of directions grows as the square of $\alpha/\Delta\alpha$. Shared matrix divides the reciprocal-lattice vectors into equal steps no larger than this value and calculates every direction, without interpolation. The line under the box shows the number of directions and the step (for example `12,597 incident directions, step 0.399 mrad`). Use this to check the result of **Auto**.
    - Along a zone axis normal to the specimen surface, Per direction also uses a grid aligned with the reciprocal lattice, provided that every reflection used, including the HOLZ reflections, falls on it. Otherwise, it uses an $N\times N$ square grid with $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, of which the directions inside a disk about 5 % larger than the convergence angle (a margin for interpolation) are computed. The line under the box then shows the division of the square grid (for example `Grid: 132²`). See [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling) for measured convergence on the square grid.
- **Slice thickness (TDS)** (Per direction only) : specimen slice thickness (nm, default 1, range 0.1–10) used when computing the TDS (thermal-diffuse, inelastic) intensity. Smaller values give finer integration over depth and increase the calculation time.
- **Solved** (**Basis used** for Per direction) : the conditions used for the displayed image. For Shared matrix with the automatic angular resolution, this line gives the number of incident directions for which the waves in the crystal were actually calculated, and their spacing, for example `Solved: 517 directions, 2.19 mrad apart`. An orange line `Thermal vibration limited to B = 20 Å²` lists atoms whose displacement parameters are too large and are limited to this value in the calculation (see [Accuracy and limits](#method-accuracy)). For Per direction, see [Beam selection in Per direction mode](#per-direction-basis). For details, point to the status bar or use the macro `STEM.BasisSummary()`.

---

## Calculation methods {#calculation-methods}

| | Shared matrix | Per direction |
|---|---|---|
| How it is solved | The crystal is divided into layers of atoms, and the waves pass through them in turn. Many incident directions share one scattering matrix | The Bloch-wave eigenvalue problem is solved for each incident direction |
| Waves included | Chosen automatically from the detector and the crystal, including scattering into higher-order Laue zones (HOLZ) and elastic scattering at high angles | About as many as set by **Diffracted waves** |
| Thermal diffuse scattering (TDS) | Scattered electrons are followed to the exit surface, including their later diffraction and further thermal diffuse scattering | Only the first thermal diffuse scattering, with a local approximation of the detector kernel. The later diffraction is not included |
| EDX | Ionization by thermally scattered electrons is included, with the way these electrons gather along the atomic columns | Thermally scattered electrons are assumed to spread evenly over the unit cell |
| Grid of incident directions | Aligned with the reciprocal lattice. With the automatic angular resolution, calculated at a coarse step and interpolated | Aligned with the reciprocal lattice for a beam along a zone axis normal to the specimen surface, if every reflection used falls on it; otherwise a square grid with interpolation |
| Crystal orientation | Any | Any |
| Atomic displacements | Isotropic, anisotropic or none (static lattice) | Isotropic, anisotropic or none (static lattice) |

Normally, leave **Method** on **Auto**, which calculates with Shared matrix. Use Per direction to compare with results of earlier versions, or to select the diffracted waves and study their contribution to the image. The macro `STEM.RunInfo()` also gives the method used for the displayed image.

**Why many directions can share one scattering matrix.** In a perfect crystal, incident waves whose transverse wavevectors differ by a reciprocal-lattice vector couple with the same set of diffracted waves. Their solutions are different columns of the same scattering matrix, so they can be calculated together. ReciPro divides the crystal into layers of atoms and calculates in turn the scattering in each layer and the propagation to the next. The heights of the atoms are kept, so scattering into higher-order Laue zones is included without choosing their number. See [Appendix A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) for the theory and the literature.

**Electrons scattered by thermal vibration.** Shared matrix follows the thermally scattered electrons from each atom to the exit surface. This includes their gathering along atomic columns and their further thermal scattering. The physical model is that of the frozen-phonon method: the atoms vibrate independently. No random numbers are used, so there is no statistical noise as in the frozen-phonon method.

**Specimen surfaces.** Shared matrix assumes that both specimen surfaces are perpendicular to the beam. For a real specimen, the height at which the surface cuts each atomic column is not known. Images for different heights of the cut are therefore averaged. Columns that differ only in this height (those related by a lattice translation, or by a screw axis or glide plane parallel to the beam) have the same brightness. In a real thin specimen, columns of the same kind can differ in brightness because the surface cuts them at different heights. For aegirine (NaFeSi₂O₆) along [011], for example (200 kV, α = 20 mrad, detector 80–250 mrad), the brightness of the Fe columns can range from 83 to 107 % of the average at a thickness of 5 nm, and from 95 to 105 % at 20 nm. The effects of a known surface structure in a thin specimen, or of the shape of a nanoparticle, cannot be calculated.

**Examples of calculation time.** HAADF images were calculated with 8 threads on a 16-core PC (AMD Ryzen 9 9950X), along [001] ([110] for GaAs and Si), at 200 kV with α = 10 mrad, a detector of 80–250 mrad, a thickness of 20 nm, 64 × 64 pixels and the automatic angular resolution. SrTiO₃, Au, GaAs, Si and quartz took 2–4 s, olivine 5 s, albite 6 s, pyrope 9–10 s and enstatite 15–16 s. Large unit cells of low symmetry, zone axes with high indices, large convergence semi-angles and EDX maps take longer.

### Accuracy and limits {#method-accuracy}

!!! warning "Before comparing intensities with an experiment"
    The accuracies given here come from comparisons with more rigorous calculations that use the same model of the atoms. Differences from an experiment also include effects outside this calculation, such as errors in the atomic displacement parameters and the specimen thickness, the detector response, amorphous surface layers and scattering by plasmon excitation.

**Shared matrix**

- **Comparison with the frozen-phonon method.** The images were compared with multislice calculations by a different program, using the frozen-phonon method. For 81 points under 24 conditions, including SrTiO₃, Au, WC and solid solutions (30–1000 kV, thickness 0.8–41 nm, detector 80–250 mrad), the root-mean-square difference of the mean intensity was 0.5 % and the largest was 2.6 %, for Au at 1000 kV.
- **Automatic angular resolution.** The images were compared with calculations of every direction at a fine step under 27 conditions, including zone axes with high indices, low-angle detectors and large convergence semi-angles. The image means differed by less than 0.3 %, and individual pixels by less than about 1 % of the image mean.
- **Conditions with larger errors.** In thick specimens that contain heavy elements (such as 60 nm of PbTe or Pt), the high-angle intensity is about 1 % too low. Detectors with a narrow range of about 10 mrad can have errors of 1–2 %, and heavy elements at 1000 kV errors of 1–3 %. In structures where a heavy atom with an occupancy below 1 is split over two sites 0.03–0.1 nm apart, the high-angle intensity can be wrong by several percent.
- **Large thermal vibrations.** Atoms whose displacement is equivalent to an isotropic $B$ above 20 Å² are calculated with 20 Å². The orange line in *STEM options (simulation)* and the status-bar tooltip list these atoms and their original values. Check that the values are correct.
- To check a result, clear **Auto** at **Angular resolution** and compare with images calculated for every direction at smaller and smaller steps.

**Per direction**

- **Treatment of thermal diffuse scattering.** The later diffraction and further thermal diffuse scattering of scattered electrons are not calculated, and the detector kernel uses a local approximation. The number of diffracted waves is limited as well. The intensities of dark-field images can therefore differ from those of Shared matrix by tens of percent, and more diffracted waves do not remove the difference. The table gives the range of the relative difference of the image mean from Shared matrix (along [001], 200 kV, α = 10 mrad, $B$ = 0.5 Å² (0.6 Å² for Au), 10–40 nm, 80–400 diffracted waves). Do not compare absolute intensities between images calculated with different methods.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Number of diffracted waves.** Increase **Diffracted waves** in steps until neither the intensities at the positions of interest nor the image mean change.
- **Square grid.** On the square grid, the amplitudes are interpolated between the incident directions, and a coarse step represents the edges of the aperture and the detector poorly. Local intensities and contrast can change for thick specimens, narrow bright-field detectors and large aberrations; check with a smaller **Angular resolution**. On the grid aligned with the reciprocal lattice, nothing is interpolated, and the edges of the aperture and the detector are included by area. For Au [001] (200 kV, α = 20 mrad, 10 nm, detector 30–100 mrad, Cs = 0), the contrast error at the same **Angular resolution** was less than one fifth of that on the square grid.
- **Negative intensities.** The approximate detection of TDS can produce negative intensities, which are physically impossible.

**Both methods**

- **Repeated probes.** Sampling the incident directions at a step Δθ makes the calculated probe repeat with a period λ/Δθ (6.3 nm for 0.4 mrad at 200 kV), in the same way as the probe repeats with the size of the periodic cell (supercell) in a multislice calculation. If spherical aberration, defocus and the specimen thickness spread the probe to a radius $R$ larger than half of this period, the repeated probes overlap and interfere, and the contrast can be wrong by tens of percent. With Shared matrix and **Angular resolution** on **Auto**, the step is chosen so that they do not overlap, and this problem does not normally occur. With a fixed step, and with Per direction, ReciPro estimates $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ for angles θ up to α and depths z up to the thickness (Δf < 0: underfocus). If the step is too coarse, the status bar shows a warning, and the tooltip gives $R$ and the step needed, $\lambda/(2R)$. The image itself is not changed. For example, at 200 kV with Cs = 1 mm, Scherzer defocus and α = 25 mrad, $R$ is about 14 nm and the step must be finer than about 0.09 mrad. At α = 10 mrad (the default), $R$ is about 1 nm and 0.4 mrad is enough. What to change depends on what can be changed:

    - **Angular resolution** is only a calculation setting. A value of $\lambda/(2R)$ or less removes the overlap with either method, without changing the conditions. With Shared matrix, **Auto** is also sufficient.
    - The convergence semi-angle α can be changed in the experiment. If α is larger than the angle that gives the finest probe for the Cs (see [Recommended convergence semi-angle](#recommended-alpha)), the probe is broad in the experiment as well, and the tooltip says so. Check that α matches the experiment.
    - Cs and the ratio of the inner to the outer detector angle are fixed by the instrument. Enter the values of the instrument instead of changing them to avoid the warning.
- **Pixel size.** Choose a pixel size (**Resolution**) smaller than $\lambda/(4\sin\alpha)$: 25 pm at 200 kV and α = 25 mrad, 6.3 pm at α = 100 mrad. Larger pixels cannot show the finest details that the probe can produce, and the mean of the image can be off.
- **Correction of negative pixels.** After applying the source-size blur, ReciPro sets negative pixels of the elastic and the TDS image to 0 separately and then adds the two images. For each component image, the status bar warns if the minimum before correction is below −10⁻⁸ and either its absolute value exceeds 5 % of the maximum before correction or the increase in the mean exceeds 1 % of the corrected mean. The tooltip gives the values. With Shared matrix, no pixel was negative before this correction under the conditions used to check the accuracy.

### Beam selection in Per direction mode {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Basis used** / **Elastic beams in the ring** describe the beams used to calculate the displayed STEM image. The fields show “—” before the first calculation. The first line gives the number of beams and, on a zone axis, the number in each Laue-zone layer *l*: `l=0` is the zero-order Laue zone, and positive *l* is the Ewald-sphere side, where the HOLZ ring appears (for example `Basis used: 305 beams (l=-1/0/1: 92/121/92)`); away from a zone axis it shows “off zone axis” instead. The second line counts the elastic beams whose centers fall inside the detector ring, and how many of them are HOLZ beams. 

- **HOLZ ring** appears on a third line when the beam is aligned with a zone axis and a HOLZ ring overlaps the detector’s angular range. It identifies the lowest-order qualifying ring and shows how many of its candidate beams are included in the calculation (for example `HOLZ ring 111–114 mrad (l=1): 44 of 228 band beams`). The band consists of beams in that layer with a non-negligible elastic structure factor that can satisfy the Bragg condition for some direction within the convergence cone ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, a paraxial estimate); they leave between the two angles shown (from the center to the edge of the cone, for the exact zone axis), so the elastic intensity of the ring reaches the image only through them. A layer whose reflections all have zero structure factor (for example *l* = 2 along Si [111]) is skipped, although multiple scattering can still give it some intensity; for large unit cells the band is estimated from a sample and marked with “~”. The second and third lines turn orange when the calculation includes fewer than half of the candidate beams. This is a reminder to repeat the calculation with more beams. The color alone cannot establish the accuracy or convergence of the result. 

**Beam count and mean intensity**

The default method uses estimated beam importance to determine how many beams to include from each Laue zone. In tests at 200 kV (25 mrad probe, 80–200 mrad detector, thickness 20–80 nm) the mean image intensity was close to that of a reference calculation even when fewer than half of the candidate beams were included. Si [001] (ring at 96–99 mrad, 352 band beams): 1.5 % at 300 beams with 68 of them in, 1.0 % at 600 with 128. Au [001] (111–114 mrad, 228 band beams): 2.9 % at 300 with 44, 1.1 % at 600 with 108. Si [111] (*l* = 3, 126–129 mrad): 1.6 % at 300 with none. 

**How beams are selected**

HOLZ beams (*l* ≠ 0) are selected in pairs (g, −g), and enter only when the pair is important enough: at 200 kV with 80 beams, Si [001] takes 24 and Si [111] 36, while Au [001] and SrTiO₃ [001] take none. The basis includes both sides of the zero layer: the candidate beams are closed under g → −g, so layer −l has as many beams as layer +l. Each pair is ranked by the sum of its first-order importance, $\min(1, |U_g/Q_g|)$ averaged over the convergence circle, where $Q_g$ includes the change with the incident direction. The ranking fixes the number of beams in each Laue layer. The zero layer is then filled in order of $|g|$ by whole shells, including forbidden reflections that multiple scattering within the zero layer can excite, so the total can differ a little from the requested number. The macro property `STEM.HolzBothSides = false` returns to the one-sided basis (mainly the Ewald-sphere side, which gave a TDS a few percent too low in tests, even with many beams), and the experimental `STEM.TdsKernel` selects the detector kernel of the TDS calculation. The first line names these options when they are set. After the calculation, point to the status bar for the in-plane range of each layer; the macro function `STEM.BasisSummary()` returns the same breakdown.

---

## Single/serial mode

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Single/serial mode](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Single image** : compute one STEM image at the current thickness.
- **Serial image** : generate a series of images with thickness / defocus stepped in stages (set by **Start / Step / Num**; the list below can also be edited directly).

---

## Image property

![Image property](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: BetheMethod.cs:RunSTEM (imageSize は I(Q) 計算後の実空間合成でのみ使用)) -->
- **Size (W×H)** : number of pixels in the scanned image (default 512×512). With **Per direction**, the eigen-solution and the $I(Q)$ calculation (Stages 1–4 in the status bar) do not depend on it; it only enters the final synthesis of the real-space image from the $I(Q)$ coefficients, whose cost is proportional to pixels × number of $Q$ vectors.
- **Resolution** : sampling resolution (pm/px).

---

## Diffracted waves

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormImageSimulator.resx:groupBoxDiffractedWaves.Text) -->
![Diffracted waves](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Used by Per direction only**; the box is hidden when Shared matrix applies. Number of Bloch waves requested for the Bethe method (default 80). The cost of the eigenvalue problem scales as the cube of this number. **The default is for a quick look; check a result by raising the number.** The table gives the difference of the image mean (TDS and total, largest over 20–80 nm) from a reference calculation with 600–2000 beams, at 200 kV with a 25 mrad probe, an 80–200 mrad detector and $B$ = 0.5 Å². Single pixels can differ more (33 % of the image maximum for SrTiO₃ with 80 beams). The reference itself is uncertain by about 1 % for Fe₃O₄. The differences do not always fall steadily, so compare more than two numbers. Crystals with large unit cells (e.g. orthopyroxene) may need 1000 or more. For BF and ABF images (0–10 and 11–22 mrad), 300 beams gave largest pixel errors of 1–2 % for Si and 6–11 % for SrTiO₃, and 600 beams 1 % and 2–4 %. For EDX maps of SrTiO₃ (up to 39 nm thick) they were 3–6 % with 128 beams and about 1 % with 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Crystal and direction | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0.3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormCTF.cs:Renew / SetControl) -->
## Contrast Transfer Function (STEM) {#ctf-stem}

The **Contrast transfer function (CTF)** checkbox in **TEM conditions** opens the same CTF window as in HRTEM mode. In STEM mode it has two choices:

- **Coherent imaging** : plots $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF and ACTF as in HRTEM, but $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ is taken from the effective source size ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), and PCTF / ACTF are cut at the convergence angle.
- **Incoherent imaging** : plots the incoherent transfer function, computed by integrating the lens function over the overlap of two probe-forming apertures (192 × 192 sampling of the aperture) and multiplying by $\exp(-2\pi^2\sigma_s^2u^2)$.

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## STEM display target (result side) {#stem-display-target}

![STEM image](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

The display switch at the bottom-left of the window selects which scattering component of the already-computed STEM image to show (switchable without recomputing).

| Display target | Description |
|----------------|-------------|
| **Elastic** | Elastic-scattering only image |
| **TDS** | Thermal-diffuse-scattering only image |
| **Elastic &TDS** | Sum of elastic + TDS |
| **EDX** | Characteristic X-ray map. The line to show (for example `O-K`) is chosen in the combo box below, and **EDX: common** in *Normalization* puts the channels of the same quantity (shell channels: vacancies; line series: X-ray photons) on one shared display range, so switching between them does not rescale the image |

!!! note
    All three images are reconstructed from the real part of the Fourier sum, so **Elastic &TDS** is exactly the sum of the other two. Versions up to 4.944 took the magnitude instead, which broke that identity and slightly brightened the dark pixels. See [Reconstructing a real image](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Pixel values"
    **Elastic**, **TDS** and **Elastic &TDS** give the calculated fraction of incident electrons that reach the detector. For a detector covering all angles, the zero-thickness limits are 1 for **Elastic** and **Elastic &TDS**, and 0 for **TDS**. Negative values are set to 0 (see [Accuracy and limits](#method-accuracy)). These values are written to TIFF when **Min** / **Max** under *Normalization* and **Gaussian blur (FWHM)** under *Adjust* are all unchecked, and are returned by the macro function `STEM.GetImageValues()`. Versions up to 4.956 divided by (div/2)², where div is the number of probe directions along one side of the grid (`Grid: div²` under **Angular resolution**), instead of by the number of incident directions (on the aligned grid, the sum of their weights), so their values were about 2.7 times larger, by a factor that depends slightly on div; the displayed images are unchanged. On the square grid, the detector range includes its inner angle and excludes its outer angle; on the aligned grid, beams at the edges are counted by area. Either way, adjacent annular detectors do not count an elastic beam on their boundary twice.

---

## STEM-EDX elemental maps {#stem-edx}

![STEM-EDX elemental maps](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Tick **Calculate EDX maps** to compute characteristic X-ray maps alongside the STEM image. This is not a separate mode: the elastic, TDS and EDX signals all come out of the same STEM run, and you switch between them afterwards in [STEM image](#stem-display-target) without recomputing.

There is no element selector. When the checkbox is on, **every element/shell channel that can be calculated for this crystal at this accelerating voltage** is computed, and the line under the checkbox lists them (for example `3 map(s): O-K, Mg-K, Al-K`). A channel is available when the accelerating voltage is within 30–400 kV (the range of the shipped table), the ionisation edge lies below it and the shell is covered by the shipped data — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); the L and M channels add up the subshells that are present. The shipped table stores fully relativistic ionisation form factors for every channel out to a scattering vector of 16 Å⁻¹, or less at low accelerating voltages. Nothing is extrapolated: where the calculation needs a larger scattering vector than a row covers, the form factor is set to zero and the channel is marked ⚠ in the EDX combo box. If nothing is available the run is refused with an explanatory message rather than producing an empty map.

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormImageSimulator.Designer.cs:flowLayoutPanel11 (labelEdxProbeGrid), FormImageSimulator.cs:RenewProbeGridLabel) -->
With Shared matrix, you do not need to consider the division of the grid. With Per direction, the number of incident directions and their step are shown under **Angular resolution** in *STEM options (simulation)* if every reflection, including the HOLZ reflections, can fall on the aligned grid. Otherwise, the division of the square grid is shown; while **Calculate EDX maps** is ticked, the recommended division is added, for example `Grid: 132² (recommended: ≥48²)`. This grid is set by **Angular resolution** and the convergence angle; see [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling). Below the recommended division the ±q Hermitian residual can exceed the tolerance and abort the run, so the value turns orange and a confirmation dialog appears before the calculation starts.

!!! warning "What the values are"
    For a shell channel (K, L, M) the map is the **number of inner-shell vacancies generated per incident electron**; no fluorescence yield is applied. For a line series (Kα, Kβ, Lα, Lβ, Mα), computed when **Line series (Kα, Lα…)** is ticked, it is the **number of X-ray photons generated per incident electron**, in all directions and before detection: fluorescence yield, Coster–Kronig and radiative cascades and line branching (xraylib 4.2.1) are applied; the Auger cascade is not. Both are model quantities, not predicted X-ray counts: self-absorption in the specimen, detector solid angle and detector efficiency are **not** applied. Use the maps for spatial distribution and for comparing thickness or orientation, not for absolute quantification.

### Detector parameters (reserved)

**Self-absorption**, **Take-off angle** and **Detector** are laid out but disabled: they belong to the detector model that is not implemented yet. They are shown so that the panel does not move when the model lands. Their eventual effect differs in kind:

| Factor | Pixel-to-pixel contrast in one map | Ratio between element maps |
|---|---|---|
| Self-absorption (take-off angle) | **changes it** | **changes it** |
| Detector window / dead layer / efficiency | no effect | **changes it strongly** |
| Detector solid angle, beam current, dwell time | no effect | no effect |

The last row is why ReciPro does not expose beam current or dwell time at all: they multiply every pixel of every map by the same number, cancel in any ratio, and are invisible after the display normalisation.

### Accuracy and cost {#edx-accuracy}

EDX maps are calculated in the same run and with the same [method](#calculation-methods) as the STEM image. Both methods add up, over the specimen thickness, the inner-shell ionization caused by the electrons in the specimen.

**Shared matrix**

- The ionization by the elastically scattered waves and by the thermally scattered electrons is calculated from the electron intensity at the atoms. This includes the gathering of scattered electrons near the atomic columns. The heights of the atoms are kept, so crystals with a long period along the beam can also be calculated.
- Compared with the frozen-phonon method, the mean intensities differed by less than 0.6 % for the K lines of SrTiO₃ and forsterite and the Sr L₃ line of SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), and by less than 0.9 % for the Au L₃ and M₅ lines.
- The weak signal of a light element that appears on a neighbouring heavy column can have an error of several percent. In crystals with Pb, the O-K intensity on the Pb columns (1/7 to 1/35 of that on the O positions) was 1–7 % too high.
- With $B$ = 0, EDX intensities can also differ greatly from reality. Set appropriate $B$ values for the atoms.

**Per direction**

- The ionization by electrons that have undergone thermal diffuse scattering is added as $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Here $C(\mathbf R,z)$ is the fraction of the electrons that have not been thermally scattered down to depth $z$ for the probe position $\mathbf R$, and $\mu_{00}$ is the ionization per unit depth averaged over the unit cell. This assumes that the scattered electrons spread evenly over the unit cell. In reality, some of them stay near the atomic columns, so intensities are too low for thick specimens of heavy elements.
- With too few **Diffracted waves**, the ionization of inner shells, which occurs close to the nuclei, can be underestimated. EDX maps need more diffracted waves than the STEM image. For SrTiO₃ [001] with $B$ = 0.5 Å² (200 kV, α = 25 mrad, 5 nm), the mean intensities were lower than those of Shared matrix by about 21 % (80 beams) and 12 % (160 beams) for Ti-K, and by about 6 % and 1 % for O-K. The difference depends on the element, the shell and the thickness, so do not use these values as correction factors; increase the number of diffracted waves until the intensities no longer change.
- The depth integral uses steps of **Slice thickness (TDS)**. For reference, the depth-integration error grows roughly in proportion to **Slice thickness (TDS)** — about 2–3 % at 1 nm, 4–8 % at 2 nm and 12–23 % at 4 nm (peak-relative, SrTiO₃ at 39 nm). Halving the slice thickness roughly halves the error and roughly doubles the depth-integration work.

With Per direction on the square grid and aberrations set (for example Cs = 1 mm with Scherzer defocus at α = 25 mrad), the aberration phase oscillates quickly across the probe direction grid, and STEM-EDX may refuse to run with a *non-Hermitian residual* error even at a fine grid — the refusal protects the map from grid artefacts of a few per cent. Make **Angular resolution** substantially finer and accept the longer run. In theory, the mean of an EDX map over the full repeat period of the crystal does not depend on the aberrations; the intensities of individual atomic columns and the mean over a limited field of view do. On the grid aligned with the reciprocal lattice (see **Angular resolution**), nothing is interpolated, so this error does not normally occur. The map is still wrong if the step is too coarse for the probe (see the repeated probe in [Accuracy and limits](#method-accuracy)), so check that a finer **Angular resolution** gives the same result.

With either method, negative pixels of an EDX map are set to 0. The status bar shows a warning if the magnitude of the most negative pixel exceeds 5 % of the maximum intensity, or if the correction raises the mean intensity by more than 1 % of the corrected mean. The tooltip gives the details for each affected channel.

---

## Computational cost

STEM simulation is computationally expensive, so set the following parameters appropriately.

| Factor | Impact |
|--------|--------|
| **Convergence angle** | Larger → more CBED disk overlap → higher cost |
| **Bloch waves** (Per direction) | Eigenvalue-problem cost scales as N³ |
| **Crystal and beam direction** (Shared matrix) | Larger unit cell, lower symmetry or higher zone-axis indices → longer time and more memory |
| **Atomic displacement parameters** (Shared matrix) | None, or very small → many more incident directions are needed → much longer, especially for EDX maps |
| **Thickness** (Shared matrix) | Thicker → the waves are propagated over a longer distance → longer |
| **EDX maps** | More element and shell channels → longer time and more memory |
| **Angular resolution** | With Shared matrix, **Auto** is usually fastest. With a fixed step, the number of incident directions grows as the inverse square of the step |
| **Image pixels (Size)** | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: BetheMethod.cs:RunSTEM) --> For **Per direction**, only the final real-space synthesis (pixels × number of $Q$ vectors); Stages 1–4 do not depend on it |

---

## Importance of the temperature factor

To model thermal diffuse scattering in HAADF-STEM, specify appropriate atomic displacement parameters (isotropic B or anisotropic parameters) for each site. These parameters determine the Debye–Waller factor. Use known values (e.g. from the literature); if the value is unknown, $B \approx 0.5\ \text{Å}^2$ can be used for a trial calculation. Sites with zero displacement do not contribute to TDS; if all sites have zero displacement, the TDS intensity is zero and the HAADF image is not computed correctly. In that case an orange line in the STEM options box says **No effective atomic displacement parameters: calculated without thermal vibration (TDS = 0).** You can still calculate, but dark-field images can differ greatly from an experiment. The line disappears when you supply an effective positive displacement parameter for at least one site with non-zero occupancy, so check all sites yourself.

How the TDS signal is calculated depends on the [method](#calculation-methods). Shared matrix follows the thermally scattered electrons to the exit surface. Per direction uses a local approximation of the detector kernel and does not calculate the diffraction after the diffuse scattering. The local approximation is less accurate for narrow detectors, heavy elements and low accelerating voltages. See [Accuracy and limits](#method-accuracy) before using absolute intensities.

| Detector | Range | Main contribution |
|----------|-------|-------------------|
| BF, ABF | Inside the convergence angle | Elastic |
| LAADF, HAADF | Outside the convergence angle | Inelastic (TDS) |

---

## Comparison with Dr. Probe

ReciPro's STEM simulations have been confirmed to agree closely with the widely used Dr. Probe GUI (v1.10). The figure below compares the two for BF, ABF, LAADF and HAADF detectors over a thickness series (2.96–60.05 nm), both aberration-free (left) and with Cs = 0.2 mm, defocus = −25.9 nm (right). The two codes agree across all detector types and thicknesses. The comparison was made with ReciPro v4.854, before later changes to the beam basis and the normalization, and before the **Shared matrix** method was added. For the comparison of Shared matrix with another program, see [Accuracy and limits](#method-accuracy).

![STEM simulation comparison: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

A more detailed report is available as a PDF: [Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparison with py_multislice {#py-multislice}

ReciPro's STEM-EDX maps have also been checked against [py_multislice](https://github.com/HamishGBrown/py_multislice), an independent multislice / frozen-phonon code. The figure below compares O-K, Ti-K and Sr-L maps of SrTiO₃ [001] at 200 kV over a thickness series (3.91–62.48 nm), aberration-free (left) and with Cs = 0.2 mm, defocus = −25.9 nm (right). The ReciPro maps were calculated with the Per direction method of v4.945.

![STEM-EDX simulation comparison: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

The normalised map shapes agree to 1–2 % for Ti-K and Sr-L in the thin limit. The **totals** differ by ±10–17 % because the two codes take their ionization cross-sections from different sources (Bote–Salvat in ReciPro, the Allen-group tables in py_multislice). The ReciPro / py_multislice ratio also falls with thickness in this figure (v4.945), because that version did not count the ionization by thermally scattered electrons. Later versions count it. With Shared matrix and no aberrations, the ratio of the totals between 3.91 and 62.48 nm is 1.10–1.09 for O-K, 0.97–0.94 for Ti-K and 1.00–0.99 for Sr-L (1.09–0.90, 0.94–0.71 and 0.93–0.69 without this ionization). The Ti-K / O-K ratio at 62.48 nm is 0.86 of the py_multislice ratio. For Au [001] at 20 nm (200 kV, 15 mrad, $B$ = 0.6 Å²), Au-L is 1.02 of a frozen-phonon calculation. <!-- 261226Cl 測り直し: 新しい行列共有 -->

The full report, including the quantitative curves and the spatial-frequency analysis, is available as a PDF: [Comparison of STEM-EDX simulations by py_multislice and ReciPro (v4.945, ionisation dataset v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## See also

- [HRTEM/STEM simulator (overview)](index.md)
- [HRTEM simulation](1-hrtem-simulation.md)
- [Potential simulation](3-potential-simulation.md)
- [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md)
