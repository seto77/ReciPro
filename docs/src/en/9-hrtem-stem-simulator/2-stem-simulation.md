# STEM Simulation

**STEM (Scanning Transmission Electron Microscopy)** simulation computes scanning transmission electron microscopy images using the Bloch-wave method.

![Simulator in STEM mode](../../assets/cap-en-auto/FormImageSimulator-stem.png)

> This page lists every setting that appears on the right when **Image mode = STEM**. For the result display, brightness, and normalisation controls on the left, see the [overview page](index.md). Only the STEM-specific **display target** is repeated below.

!!! tip "For a first calculation"
    1. Select a crystal and beam direction in the main window. Choose **STEM**.
    2. Set the accelerating voltage, convergence semi-angle, inner and outer detector angles and specimen thickness.
    3. Leave the calculation method, HOLZ layers and elastic scattering limit at **Auto**. For EDX, select **Calculate EDX maps**.
    4. Check the predicted method on the line under the method settings and click **Simulate**.
    5. Check the settings actually used below the controls and any warnings in the status bar. Before comparing intensities, check convergence as described in [Accuracy and limits](#method-accuracy).

---

## Overview

A convergent electron beam is scanned across the specimen, and the transmitted and scattered electrons at each scan position are collected by annular detectors. ReciPro computes the STEM image with the Bloch-wave method (dynamical calculation).

### Calculation flow

1. Solve the dynamical diffraction for the incident directions in the convergent probe, with one of two [calculation methods](#calculation-methods).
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
> These presets set only the detector angles; α is not changed. ABF (12–24 mrad) lies inside the bright-field disc only when α is 24 mrad or more, as with an aberration-corrected probe (Cs ≈ 0). If you raise α with the default Cs of 1 mm, the status bar may warn that the **Angular resolution** is too coarse; see [Accuracy and limits](#method-accuracy).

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

- With these settings, the default **Angular resolution** of 0.4 mrad keeps the repeated probes from overlapping (see [Accuracy and limits](#method-accuracy)) up to a thickness of about 200 nm or more. The default defocus, −57.8 nm, is the HRTEM Scherzer defocus for 200 kV and Cs = 1 mm and is close to Δf_opt.
- At a larger α, the probe is broader in the experiment as well, and the calculation needs a finer angular resolution.
- With an aberration corrector (Cs of a few µm or less), the formula gives 50 mrad or more, but higher-order aberrations (such as C5), which ReciPro does not include, limit α to about 20–30 mrad in practice. With Cs ≈ 0, the probe spreads mainly through the thickness ($R \approx t\alpha$); at 200 kV and α = 25 mrad, 0.4 mrad is enough up to about 120 nm.
- The best α in an experiment also depends on the source size, the chromatic aberration and the purpose; for ABF, for example, α must be at least the outer detector angle.

---

## STEM options (simulation)

![STEM options (simulation)](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormImageSimulator.cs:StemProbeDivision / RenewProbeGridLabel, FormImageSimulator.resx:numericBoxSTEM_SliceThicknessForInelastic.HeaderText) -->
- **Method** : how the image is calculated: **Auto** (default), **Shared matrix** or **Per direction**. See [Calculation methods](#calculation-methods). The line under the method settings shows the method for the current conditions: for Shared matrix, the number of matrices (before the crystal symmetry reduces it) and their dimension (the number of beams in one matrix); for Per direction, the reason why Shared matrix cannot be used, if there is one. Boxes that the method does not use are hidden; settings whose change could make Shared matrix possible stay visible.
- **HOLZ layers** (Shared matrix only) : number of higher-order Laue zones included on each side of the zero-order zone, **Auto** (default) or 0 to 8. See [HOLZ layers](#holz-layers).
- **Elastic scattering limit** (Shared matrix only) : largest elastic scattering angle in the calculation (mrad). It takes the place of **Diffracted waves**: a larger limit puts more beams into each matrix and takes longer. It is independent of the outer angle of the detector. **Auto** includes transverse wavevectors up to the edge of the probe, $\sin\alpha/\lambda$, plus 20 nm⁻¹, and at least up to 30 nm⁻¹; at 200 kV and α = 25 mrad this is about 75 mrad. When EDX maps are calculated as well, this value is raised by 10–30 nm⁻¹, depending on the thermal vibration of the atoms (to about 100–150 mrad in this example; see [Accuracy and cost](#edx-accuracy)); the actual limit can be lower when memory is short. Where possible, Auto extends the limit when the ring of a higher-order Laue zone has to be included (see [HOLZ layers](#holz-layers)). Elastic scattering beyond the limit is not in the image: with a limit of 75 mrad, the image of an 80–250 mrad detector contains TDS only, and is zero for a static lattice. TDS is calculated over the whole detector.
- **Angular resolution** : step between the incident directions in the probe (mrad, default 0.4). Smaller values sample the probe more finely but are slower. Shared matrix divides the reciprocal-lattice vectors into equal steps no larger than this value, and the line under the box shows the result (for example `13,289 incident directions, step 0.388 mrad`). Along a zone axis normal to the specimen surface, Per direction uses an aligned grid of the same kind, provided that every reflection used, including the HOLZ reflections, falls on it; otherwise, it uses an $N\times N$ square grid with $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, of which the directions inside a disk about 5 % larger than the convergence angle (a margin for interpolation) are computed. The line then shows the division of the square grid (for example `Grid: 132²`). In both methods, the number of directions grows as the square of $\alpha/\Delta\alpha$. See [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling) for measured convergence.
- **Slice thickness (TDS)** (Per direction only) : specimen slice thickness (nm, default 1, range 0.1–10) used when computing the TDS (thermal-diffuse, inelastic) intensity. Smaller values give finer integration over depth and increase the calculation time.
- **Used** (**Basis used** for Per direction) : the lines at the bottom of the box describe the calculation of the displayed image. For Shared matrix they give the number of matrices solved, their largest dimension, the HOLZ layers and the elastic scattering limit. An orange line means that all or part of the ring of the Laue zone identified by the automatic selection as having a significant contribution (usually the first-order zone) is missing although its estimated thermal damping is weak; bright-field intensities of thick specimens can then be several percent too high. For Per direction, see [Beam selection in Per direction mode](#per-direction-basis). For details, point to the status bar or use the macro `STEM.BasisSummary()`.

---

## Calculation methods {#calculation-methods}

| | Shared matrix | Per direction |
|---|---|---|
| Matrices to solve | One matrix shared by many incident directions | One matrix for each incident direction |
| Grid of incident directions | Aligned with the reciprocal lattice | Aligned with the reciprocal lattice along a zone axis normal to the surface, if all reflections used fall on it; otherwise square |
| Between the directions | No interpolation | No interpolation on the aligned grid; amplitudes are interpolated on the square grid |
| Beams in a matrix | All beams inside the **Elastic scattering limit**, in the Laue zones given by **HOLZ layers** | About the number requested in **Diffracted waves** |
| TDS (default) | Uses the individual momenta of the two interfering waves; numerical integration over depth (Gauss–Legendre) | Local approximation of the detector kernel; integration over slices |
| Applies to | Beam along a low-index zone axis and normal to the specimen surface. Requires ReciPro’s native computation library | Any orientation |
| Atomic displacements | Isotropic, anisotropic (complete tensors with no negative principal values) or none (static lattice) | Isotropic, anisotropic or none (static lattice) |

**Auto** selects Shared matrix when the requirements below are met. Otherwise, it selects Per direction. Besides the conditions in the table, Auto requires enough memory and an estimated matrix dimension of 20,000 or less (with TDS or EDX, also an estimated 5,000 or fewer transverse wavevectors at the exit surface). If **HOLZ layers** is also Auto, higher-order Laue zones are included only when their ring is expected to be visible. If this makes the matrices too large, ReciPro first tries the usual elastic scattering limit if the limit was extended automatically to cover the ring. If necessary, it then tries 0 layers. A manually specified elastic scattering limit is preserved. If you select Shared matrix yourself and it cannot be used, ReciPro shows the reason and does not calculate. The macro `STEM.RunInfo()` tells which method was used for the displayed image.

**Why many directions can share one matrix.** In a perfect crystal, incident waves whose transverse wavevectors differ by a reciprocal-lattice vector perpendicular to the beam are mixed with the same set of diffracted waves. Their solutions are different columns of one scattering matrix and can be calculated together. This is known as the block diagonalization of the problem by translational symmetry. ReciPro obtains only the required columns of the scattering matrix, by propagating the waves through the crystal with fast Fourier transforms (FFTs). It neither builds the full structure matrix nor diagonalizes it. When the grid of incident directions is aligned with the reciprocal lattice, every amplitude that the image needs is calculated directly, without interpolation. See [Appendix A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) for the theory and the literature.

**Example.** Spinel (MgAl₂O₄) along [001] at 200 kV with α = 25 mrad and an angular resolution of 0.4 mrad: the step becomes 0.388 mrad, and the probe contains 13,289 incident directions, including those at the rim whose grid cell lies only partly inside the aperture. With 0 HOLZ layers they share 256 matrices, about 52 directions each, and the symmetry of the crystal leaves 45 matrices to be solved. Each matrix contains about 460 beams; this is its dimension.

In this spinel example, the automatic elastic scattering limit gives more than the default 80 beams per matrix used in Per direction mode. Shared matrix requires far fewer matrices and avoids diagonalization. For this example with $B$ = 0.5 Å², a thickness of 20 nm and a bright-field image of 512 × 512 pixels, Shared matrix took 2 s on a PC with a 16-core processor (AMD Ryzen 9 9950X); Per direction took 2 s with 80 beams and 22 s with 300 beams. The ratio depends on the crystal and the conditions, and the accuracy of the images also differs with the method and the number of beams.

### Accuracy and limits {#method-accuracy}

!!! warning "Before comparing intensities quantitatively"
    **Auto** selects the calculation settings using estimates of the matrix size, the memory requirements and the thermal damping of scattering into low-order Laue zones. It does not test whether the image has converged at the specified thickness. Check both the mean and the local intensities, particularly for thick specimens, large convergence semi-angles, small atomic displacements and long repeat distances along the beam.

- On the square grid, the amplitudes are interpolated between the incident directions. This can change local intensities and contrast, most of all in thick specimens. On the grid aligned with the reciprocal lattice, there is no interpolation, and the edges of the aperture and the detector are included by area: each pair of incident directions is weighted by the part of its grid cell where both directions lie inside the aperture and, for the elastic image, the exit direction lies inside the detector. For Au [001] with Per direction (200 kV, α = 20 mrad, 10 nm, detector 30–100 mrad, Cs = 0), the contrast error at the same **Angular resolution** was less than one fifth of that on the square grid. For Si [001] with Shared matrix (200 kV, α = 10 mrad, 10 nm, Cs = 0, step 0.9 mrad), these weights reduced the contrast error of the HAADF image from 3 % to 0.1 % and the error of the ABF mean (5–10 mrad) from 0.8 % to 0.01 %.
- On the square grid, a coarse **Angular resolution** represents the edges of the aperture and the detector poorly. On the aligned grid, the edges are included by area, but the amplitudes are still taken as constant within each grid cell. In both cases, a coarse step matters most for narrow bright-field detectors, thick specimens and large aberrations.
- Sampling the incident directions at a step Δθ makes the calculated probe repeat with a period λ/Δθ (6.3 nm for 0.4 mrad at 200 kV), in the same way as the probe repeats with the size of the periodic cell (supercell) in a multislice calculation. If spherical aberration, defocus and the specimen thickness spread the probe to a radius $R$ larger than half of this period, the repeated probes overlap and interfere. In both methods the contrast can then be wrong by tens of percent. ReciPro estimates $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ for angles θ up to α and depths z up to the thickness (Δf < 0: underfocus). If the step is too coarse, the status bar shows a warning, and the tooltip gives $R$ and the step needed, $\lambda/(2R)$. The image itself is not changed. For example, at 200 kV with Cs = 1 mm, Scherzer defocus and α = 25 mrad, $R$ is about 14 nm and the step must be finer than about 0.09 mrad. At α = 10 mrad (the default), $R$ is about 1 nm and 0.4 mrad is enough. What to change depends on what can be changed:

    - **Angular resolution** is only a calculation setting. A value of $\lambda/(2R)$ or less removes the overlap without changing the conditions; only the calculation takes longer.
    - The convergence semi-angle α can be changed in the experiment. If α is larger than the angle that gives the finest probe for the Cs (see [Recommended convergence semi-angle](#recommended-alpha)), the probe is broad in the experiment as well, and the tooltip says so. Check that α matches the experiment.
    - Cs and the ratio of the inner to the outer detector angle are fixed by the instrument. Enter the values of the instrument instead of changing them to avoid the warning.
- To check a result, keep the calculation method fixed, reduce the **Angular resolution** value, and compare the mean intensity, the local intensities and the contrast. For Shared matrix, vary **Elastic scattering limit** and **HOLZ layers** one at a time. Fix the elastic scattering limit when comparing different numbers of layers. For Per direction, increase **Diffracted waves** in steps. Compare both the image mean and the intensities at the positions of interest. In a supercell, the lowest Laue zone with appreciable scattering may be the second or a higher zone; also try 2 and 3 HOLZ layers.
- For Shared matrix and high-angle detectors, note the **Elastic scattering limit**: elastic scattering beyond this limit is omitted. If the limit is below the detector’s inner angle, the calculated image contains only TDS. A TDS fraction of 100% in that case gives no evidence that elastic scattering is negligible in the actual specimen.
- As a guide, choose a pixel size (**Resolution**) smaller than $\lambda/(4\sin\alpha)$: 25 pm at 200 kV and α = 25 mrad, 6.3 pm at α = 100 mrad. Larger pixels cannot show the finest details that the probe can produce, and the mean of the image can be off.
- Truncating the set of HOLZ layers or approximating the detection of TDS can produce negative intensities, which are physically impossible. After applying the source-size blur, ReciPro sets negative pixels of the elastic and the TDS image to 0 separately and then adds the two images. For each component image, the status bar warns if the minimum before correction is below −10⁻⁸ and either its absolute value exceeds 5% of the maximum before correction or the increase in the mean exceeds 1% of the corrected mean. The tooltip gives the values. There may still be diffuse scattering at a position where the TDS was set to 0.
- In Shared matrix, the limited number of HOLZ layers can also make the total elastic intensity inaccurate. For a static lattice, ReciPro checks the absolute deviation from the incident intensity. With thermal vibrations, it checks only the excess over the incident intensity. A warning appears if the deviation exceeds 0.5% for any incident direction and thickness. This diagnostic does not estimate the error in detector intensity, and the absence of a warning does not establish convergence. If the tooltip of the status bar reports this, change the number of HOLZ layers and the elastic scattering limit, and check that the detector intensity has converged.
- Neither method calculates the diffraction of electrons after diffuse scattering, which can affect the angular distribution of TDS. Increasing the beam count or the number of HOLZ layers, or refining the angular sampling, cannot remove this modeling error. The table compares Shared matrix with a frozen-phonon multislice calculation (abTEM) for Si [001] at 200 kV, α = 25 mrad, $B$ = 0.5 Å² and 40 nm, averaged over 16 probe positions. Under these conditions, the mean elastic intensities agreed to within 1% for the bright-field and low-angle detectors. Agreement at individual probe positions or for other specimens and thicknesses may differ. For the narrow bright-field detector (0–5 mrad), the calculated TDS was 39 % of the diffuse intensity in the frozen-phonon calculation. In that reference calculation, the diffuse part accounts for about 2 % of the total bright-field intensity.

    | Detector (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ diffuse intensity with frozen phonons | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

- With Per direction, the intensities of dark-field images can differ from those of Shared matrix by tens of percent. The causes are the local approximation of the detector kernel and the limited number of diffracted waves. More waves reduce only part of the difference for HAADF. For LAADF, they do not always reduce it and can even increase it. The table gives the range of the relative difference of the image mean from Shared matrix (along [001], 200 kV, α = 10 mrad, $B$ = 0.4–0.7 Å², 10–40 nm, 80–400 diffracted waves). Do not compare absolute intensities between images calculated with different methods.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutile) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### HOLZ layers {#holz-layers}

With 0, the crystal potential is projected along the beam and only the zero-order Laue zone is calculated. With 1, the first-order Laue zone is included on each side. Shared matrix counts layers using the smallest spacing allowed by lattice centering. For example, in face-centered Si along [110], one layer on each side corresponds to `l=±2` in the Per direction display. For the same elastic scattering limit, the dimension of the matrices becomes about three times larger, and in our tests the calculation took 2–11 times as long. The table gives the ratio of the image mean with 0 to that with 1 for eight crystals along [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quartz and spinel; 200 kV, α = 25 mrad, $B$ = 0.5 Å², 10–40 nm, beams up to 30 nm⁻¹ in both). These ratios measure sensitivity to the number of layers. They do not measure agreement with experiment. The elastic scattering limit in this comparison was about 75 mrad, so the 80–250 mrad column compares TDS alone for both 0 and 1 layers. It cannot establish the effect of adding layers on HAADF images that include high-angle elastic scattering.

| Detector (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Image mean, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

When the atomic displacements are small, omitting the scattering into HOLZ can overestimate the bright-field intensity. For Al₂O₃ with $B$ = 0.2 Å², the mean bright-field intensity with 0 layers was higher than with 1 layer, by 1.7 % at a thickness of 40 nm.

One layer is not always enough when the thermal vibrations are weak and the atoms are heavy. For static lattices along [001] at 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm), going from 1 to 3 layers changed the image mean by up to 0.3 % for Si, 1 % for GaAs, 4 % for SrTiO₃ and 7 % for Au.

**Auto** estimates both the scattering strength of each Laue zone and the thermal damping of scattering into its ring. It estimates the strength by summing the squared magnitudes of the Fourier coefficients of the elastic scattering potential for reflections near the reciprocal-space origin. The first-order zone is usually the main candidate. When the unit cell contains repeated, or nearly repeated, copies of the same structure along the beam, as in a supercell or an ordered structure, the lowest zones scatter only weakly, and Auto goes up to the zone that carries the main scattering.

For each zone, ReciPro estimates the fraction of the scattering into its ring that survives thermal damping by averaging $\exp(-B G^2/2)$ around the ring. Here $G$ is the length of the scattering vector from the incident beam to the ring (nm⁻¹), and $B$ is the smallest isotropic displacement parameter among the occupied atom sites (nm²; 1 Å² = 0.01 nm²). The average is taken for incidence along the zone axis and at the edge of the convergence cone, and the larger value is used. For sites with anisotropic displacement parameters, $B G^2$ is replaced by $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$, where $\mathbf B = 8\pi^2\mathbf U$ is the displacement tensor of the site, and the largest average among all sites is used.

A surviving fraction of 0.2 or more alone does not guarantee inclusion. ReciPro reduces this estimate for weakly scattering zones and considers zones whose adjusted value is at least 0.2. If a higher-order zone contributes much more strongly than the preceding zones combined, ReciPro may try to include the layers up to that order. If no zone qualifies, it uses 0 layers. If the elastic scattering limit is also automatic, it is extended to cover the ring where feasible. ReciPro falls back to 0 layers if the calculation would be too large or no suitable grid of incident directions exists for the zone axis. Many crystals at room temperature end up with 0. The selection is empirical; for quantitative comparisons, vary both the number of layers and the elastic scattering limit.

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
For Shared matrix, the number of incident directions in the probe and their spacing are shown under **Angular resolution** in *STEM options (simulation)*, for example `13,289 incident directions, step 0.388 mrad`.

For Per direction, the same place shows the number of incident directions and their step if every reflection, including the HOLZ reflections, can fall on the aligned grid. Otherwise, it shows the division of the square grid; while **Calculate EDX maps** is ticked it adds the recommended division, for example `Grid: 132² (recommended: ≥48²)`. This grid is set by **Angular resolution** and the convergence angle; see [Angular sampling of the probe](../appendix/a3-bloch-wave/stem.md#angular-sampling). Below the recommended division the ±q Hermitian residual can exceed the tolerance and abort the run, so the value turns orange and a confirmation dialog appears before the calculation starts.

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

EDX maps are calculated in the same run and with the same [method](#calculation-methods) as the STEM image. Both methods integrate, over the specimen thickness, the inner-shell ionization caused by the elastically scattered waves at each depth. The ionization by electrons that have undergone thermal diffuse scattering is added as $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Here $C(\mathbf R,z)$ is the fraction of the electrons that have not been thermally scattered down to depth $z$ for the probe position $\mathbf R$, and $\mu_{00}$ is the ionization per unit depth averaged over the unit cell. This assumes that the scattered electrons spread evenly over the unit cell. In reality, some of them stay near the atomic columns, so intensities are still too low for thick specimens of heavy elements (see [Comparison with py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Shared matrix**

- Inner-shell ionization is concentrated near the nuclei, so the EDX intensity is sensitive to waves scattered to high angles, the more so the weaker the thermal vibrations are. When **Elastic scattering limit** is on Auto, its usual value is therefore raised according to the smallest $B$ among the occupied atomic sites (for anisotropic displacements, the smallest principal value in the plane perpendicular to the beam). The last column gives examples of the difference in mean intensity from a calculation with a still higher limit ([001], 200 kV, α = 25 mrad, 5–30 nm, **HOLZ layers** fixed at 0). The difference depends on the element, the shell, the thickness and the illumination. Individual pixels may differ more than the mean.

    | Smallest $B$ | Raised for EDX by | Typical limit at 200 kV and α = 25 mrad | Mean intensity difference (signal, reference radius) |
    |---|---|---|---|
    | 0.3 Å² or more | 10 nm⁻¹ | about 100 mrad (40 nm⁻¹) | $B$ = 0.5 Å²: 0.2 % (SrTiO₃, Sr-K, 50 nm⁻¹), 0.7 % (Au-L, 65 nm⁻¹) |
    | above 0, below 0.3 Å² | 20 nm⁻¹ | about 126 mrad (50 nm⁻¹) | $B$ = 0.2 Å²: 0.3 % (SrTiO₃, Sr-K, 80 nm⁻¹), 0.8 % (Au-L, 80 nm⁻¹) |
    | 0 (no thermal vibration) | 30 nm⁻¹ | about 151 mrad (60 nm⁻¹) | 2.4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- With $B$ = 0, EDX intensities converge slowly. For Au [001] at 200 kV and α = 25 mrad, Auto selected 1 HOLZ layer and a limit of about 151 mrad (60 nm⁻¹). We compared the Au-L and Au-M maps at thicknesses of 5 and 20 nm with maps calculated using 3 HOLZ layers and about 228 mrad (90 nm⁻¹). With Auto, the mean intensities were 9.1–24.5 % higher. Across the four maps, the largest absolute pixel difference was 29.1–64.4 % of the peak intensity in the corresponding reference map. Set realistic $B$ values for the atoms before calculating EDX maps.
- HOLZ reflections also affect EDX, most strongly when the thermal vibrations are weak. For SrTiO₃ [001] with $B$ = 0 at 20 nm (200 kV, α = 25 mrad, limit about 151 mrad), 0 layers gave a mean Sr-K intensity about 35 % higher than 1 layer. For routine calculations, leave **HOLZ layers** on Auto. For quantitative EDX, check the settings that were selected, and vary the number of HOLZ layers and the elastic scattering limit separately to verify convergence.
- If there is not enough memory or the matrices would become too large, ReciPro tries smaller automatic limits in steps of 10 nm⁻¹. The status-bar tooltip lists the reasons. The record of the calculation (macro `STEM.RunInfo()`, saved TIFF files) contains the limit used and the reason why the next larger limit was rejected. With the limit used without EDX, the mean EDX intensity can be off by more than 10 % in some crystals.
- The same limit applies to the STEM image calculated in the same run. For example, with a limit of about 75 mrad, the image of an 80–250 mrad detector contains TDS only; when EDX maps raise the limit to about 100 mrad, it also contains the elastic scattering between 80 and 100 mrad. To compare STEM images calculated with and without EDX, fix **Method**, **HOLZ layers**, **Elastic scattering limit** and **Angular resolution**, because Auto can choose differently when EDX is added.
- The distribution of the ionization probability is averaged over one period of the crystal along the beam, so part of the relation between the height of an atom and the strength of the electron wave at that depth is lost. Compared with a calculation that retains more Fourier components of this distribution along the beam, the mean intensities differed by about 1–2 % for Sr-K in SrTiO₃ [001] and by about 1 % or less for Sr-L in Sr₂TiO₄ [001], whose period is 1.26 nm. The difference is larger when the period is long and the heavy atoms occupy only a part of it: for a test structure with one Pb layer in a period of 1.56 nm, it was about 8–12 % for Pb-L. Each value is a mean over four images whose thicknesses differ by a quarter of the period, starting at 5 or 30 nm; at a single thickness or on a single atomic column, the difference can be larger. When the unit cell repeats over more than 1 nm along the beam, the status-bar tooltip shows a note.

**Per direction**

- With too few **Diffracted waves**, the ionization of inner shells, which occurs close to the nuclei, can be underestimated. EDX maps need more diffracted waves than the STEM image. For SrTiO₃ [001] with $B$ = 0.5 Å² (200 kV, α = 25 mrad, 5 nm), the mean intensities were lower than those of Shared matrix by about 20 % (80 beams) and 10 % (160 beams) for Ti-K, and by about 6 % and 2 % for O-K. The difference depends on the element, the shell and the thickness, so do not use these values as correction factors; increase the number of diffracted waves until the intensities no longer change.
- The depth integral uses steps of **Slice thickness (TDS)**. For reference, the depth-integration error grows roughly in proportion to **Slice thickness (TDS)** — about 2–3 % at 1 nm, 4–8 % at 2 nm and 12–23 % at 4 nm (peak-relative, SrTiO₃ at 39 nm). Halving the slice thickness roughly halves the error and roughly doubles the depth-integration work. Shared matrix chooses its depth steps itself.

With Per direction on the square grid and aberrations set (for example Cs = 1 mm with Scherzer defocus at α = 25 mrad), the aberration phase oscillates quickly across the probe direction grid, and STEM-EDX may refuse to run with a *non-Hermitian residual* error even at a fine grid — the refusal protects the map from grid artefacts of a few per cent. Make **Angular resolution** substantially finer and accept the longer run. In theory, the mean of an EDX map over the full repeat period of the crystal does not depend on the aberrations; the intensities of individual atomic columns and the mean over a limited field of view do. On the grid aligned with the reciprocal lattice (see **Angular resolution**), nothing is interpolated, so this error does not normally occur. The map is still wrong if the step is too coarse for the probe (see the repeated probe in [Accuracy and limits](#method-accuracy)), so check that a finer **Angular resolution** gives the same result.

With either method, negative pixels of an EDX map are set to 0. The status bar shows a warning if the magnitude of the most negative pixel exceeds 5 % of the maximum intensity, or if the correction raises the mean intensity by more than 1 % of the corrected mean. The tooltip gives the details for each affected channel.

---

## Computational cost

STEM simulation is computationally expensive, so set the following parameters appropriately.

| Factor | Impact |
|--------|--------|
| **Convergence angle** | Larger → more CBED disk overlap → higher cost |
| **Bloch waves** (Per direction) | Eigenvalue-problem cost scales as N³ |
| **Elastic scattering limit** (Shared matrix) | Matrix dimension scales as its square; time and memory also increase |
| **HOLZ layers** (Shared matrix) | In our tests, 1 took 2–11 times as long as 0 |
| **Thickness** (Shared matrix) | Thicker → the waves are propagated over a longer distance → longer |
| **Angular resolution** | A finer angular step increases the number of incident directions approximately as the inverse square of the step. The effect on computation time depends on the method |
| **Image pixels (Size)** | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: BetheMethod.cs:RunSTEM) --> For **Per direction**, only the final real-space synthesis (pixels × number of $Q$ vectors); Stages 1–4 do not depend on it |

---

## Importance of the temperature factor

To model thermal diffuse scattering in HAADF-STEM, specify appropriate atomic displacement parameters (isotropic B or anisotropic parameters) for each site. These parameters determine the Debye–Waller factor. Use known values (e.g. from the literature); if the value is unknown, $B \approx 0.5\ \text{Å}^2$ can be used for a trial calculation. Sites with zero displacement do not contribute to TDS; if all sites have zero displacement, the TDS intensity is zero and the HAADF image is not computed correctly. In that case an orange line in the STEM options box says **No effective atomic displacement parameters: calculated without thermal vibration (TDS = 0).** You can still calculate, but dark-field images can be much weaker than in an experiment. The line disappears when you supply an effective positive displacement parameter for at least one site with non-zero occupancy, so check all sites yourself.

How the TDS signal is calculated depends on the [method](#calculation-methods): by default, Shared matrix uses the individual momenta of the two interfering waves, and Per direction a local approximation of the detector kernel, which is less accurate for narrow detectors, heavy elements and low accelerating voltages. Neither method calculates diffraction after the diffuse scattering. See [Accuracy and limits](#method-accuracy) before using absolute intensities.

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

The normalised map shapes agree to 1–2 % for Ti-K and Sr-L in the thin limit. The **totals** differ by ±10–17 % because the two codes take their ionization cross-sections from different sources (Bote–Salvat in ReciPro, the Allen-group tables in py_multislice). The ReciPro / py_multislice ratio also falls with thickness in these figures (v4.945), because that version did not count the ionization by thermally scattered electrons. Versions after v4.957 add it as a uniform contribution. For the aberration-free case with Shared matrix, the ratio of the totals between 3.91 and 62.48 nm then changes from 1.09–0.90 to 1.10–1.06 for O-K, from 0.94–0.71 to 0.95–0.80 for Ti-K, and from 0.93–0.69 to 0.94–0.82 for Sr-L. The agreement of the Ti-K / O-K ratio becomes slightly worse (at 62.48 nm, 0.75 of the py_multislice ratio instead of 0.78), because the electrons that stay near the Ti columns are not described. For Au [001] at 20 nm (200 kV, 15 mrad, $B$ = 0.6 Å²), Au-L is 0.71 of a frozen-phonon calculation (0.51 without this contribution). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

The full report, including the quantitative curves and the spatial-frequency analysis, is available as a PDF: [Comparison of STEM-EDX simulations by py_multislice and ReciPro (v4.945, ionisation dataset v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## See also

- [HRTEM/STEM simulator (overview)](index.md)
- [HRTEM simulation](1-hrtem-simulation.md)
- [Potential simulation](3-potential-simulation.md)
- [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md)
