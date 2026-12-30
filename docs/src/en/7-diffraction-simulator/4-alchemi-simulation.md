# ALCHEMI Simulation

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determines **which site a dopant occupies** by measuring characteristic X-ray yields while the crystal is tilted along a systematic row, and reading the orientation dependence. The ALCHEMI simulator of ReciPro computes the **rocking curve (ionization yield versus orientation) in the forward direction** from a crystal structure and a set of site hypotheses.

> **This is a Preview feature.** v1 performs **one-dimensional forward calculation only**; fitting to experimental data and the 2D map (2D-HARECXS) are not implemented. **To the best of the authors' knowledge, no other publicly available ALCHEMI forward simulator exists.** Read [Scope and known limitations](#scope-and-known-limitations) before using the results quantitatively.

Open it from the **Options** menu of the [Diffraction Simulator](index.md) → **ALCHEMI simulator...**

GUI conditions: Wave source = Electron (the crystal, accelerating voltage and orientation are taken from the parent diffraction simulator). Other sources cannot be calculated; the notice *ALCHEMI is for electrons. Set the wave source of the diffraction simulator to Electron.* is shown.

![ALCHEMI simulator](../../assets/cap-en-auto/FormALCHEMI.png)

---

## What is computed

For each incident orientation the wave field inside the crystal is solved with the Bloch-wave method, and for every pair of site and ionization channel the ionization yield per incident electron up to the thickness $t$ is obtained. The yield is the sum of two components. The formulas, definitions and data are given in [A3.6. ALCHEMI calculation](../appendix/a3-bloch-wave/alchemi.md).

- **Channelled yield**: the ionization produced by the coherent Bloch field at the atoms of each site, in the **local form-factor approximation** of ICSC (Oxley & Allen 2003).
- **Dechannelled component**: the ionization caused in the remaining thickness by electrons that thermal diffuse scattering removed from the coherent field. They are assumed to travel in random directions.

### Dechannelled component

Clearing **Include the dechannelled component** in the **Calculation** box drops this term. Depending on thickness, it can account for tens of percent of the total yield, so omitting it can exaggerate the site contrast after normalization.

### Output quantity {#output-quantity}

The output quantity depends on the type of channel selected under **Ionization channels**.

- **Shell** : the **number of core-shell vacancies generated per incident electron**.
- **X-ray line series** (Kα, Kβ, Lα, Lβ, Mα; unchecked by default) : the **number of X-ray photons generated per incident electron** (in all directions). Fluorescence yields, Coster–Kronig and radiative cascades and line branching from xraylib 4.2.1 are applied. The Auger cascade is not included.

⚠ **Neither is a count.** Three stages separate them from a measured EDX intensity. For a shell none of the stages is calculated; for a line series stages 2 and 3 and the Auger cascade of stage 1 are not. Take them into account separately when comparing with measured intensities, k-factors or compositions.

1. **vacancy → photon** : fluorescence yield and line branching of the shell
2. **photon → photon that leaves the specimen** : X-ray self-absorption. It depends on the **depth at which the photon was created** and on the take-off angle, so multiplying the finished curve by one absorption factor does not correct for it
3. **photon → count** : detector efficiency, solid angle, and the processing of the spectrum

ICP normalization divides each curve by its scan mean. **Orientation-independent multiplicative factors** then cancel, even for lines of very different energies. Additive backgrounds and overlapping peaks need not cancel. **Self-absorption in general does not**: channelling changes the depth distribution at which the vacancies are created, so the absorbed fraction itself varies over the scan. Choosing lines of similar energy can reduce the difference in this effect.

---

## Left pane: settings

### Rocking scan

| Item | Description | Default |
|------|-------------|---------|
| **Row g = ( h k l )** | The systematic row to sweep, given as the reflection indices $(h\,k\,l)$ of its reciprocal-lattice vector $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (not a direction $[u\,v\,w]$). The crystal is tilted about the axis perpendicular to both the beam and $\mathbf{g}$, so the scan sweeps this row through its Bragg conditions | (1 0 0) |
| **Range ±** | Half width of the tilt scan (mrad). If the full scan width exceeds 10 mrad, check convergence with expanded-basis in the [basis diagnostic](#basis-diagnostic). Above a full width of 30 mrad, the scan is outside the accuracy guaranteed by v1 | 8 mrad |
| **Points** | Number of scan points (3–1001) | 101 |

The line below shows the Bragg angle $\theta_B$ of the selected row, the scan half-width in units of $\theta_B$, and the tilt step.

⚠ **The default of ±8 mrad is a convenient starting value, not an optimum.** Choose the span in units of $\theta_B$ so that the features you intend to compare fall inside the scan. The statement of Jones (2002) that the illumination may be opened up to **about the Bragg angle** concerns the **convergence semi-angle of the incident cone**. It is **not** a recommended rocking-scan half width.

### Thickness

Give the start, end and step (nm). **All thicknesses are computed together in a single run.** The **Thickness** box under the curve selects the one displayed.

The site contrast changes strongly — and can even reverse sign — between thin and thick specimens, so check several thicknesses before drawing conclusions.

### Calculation

| Item | Description | Default |
|------|-------------|---------|
| **Max. diffr. waves** | Requested number of diffracted beams per orientation (1–1600). Ties at the cutoff are included. The calculation uses the union of the reflections selected across the scan | 120 |
| **Solver** | Calculation engine for the eigenvalue problem: **Native** (Eigen C++) or **Managed** (.NET). Where the native solver is unavailable the choice is fixed to Managed | Native |
| **Include the dechannelled component** | Whether to add the [dechannelled component](#dechannelled-component) | on |
| **Angular spread** | Convolves the curve with the angular spread of the incident beam along the tilt axis: **None** or **Gaussian** with a FWHM in mrad. Applied **before** the display normalization | None |

The ionization form factors are tabulated for $s \le 16\ \text{Å}^{-1}$. The upper bound of $s$ estimated for the selected reflections is reported on the first line of the [basis diagnostic](#basis-diagnostic).

### Ionization channels

The list shows the shells and characteristic X-ray series of the elements in the current crystal as `element (Z) shell   edge energy   U = overvoltage`, with a parenthesized tag appended where care is needed.

- Channels that **cannot be excited** (the incident energy is below the absorption edge) or that fall **outside the tabulated incident-energy range** cannot be checked
- Channels whose overvoltage $U = E_0/E_\text{edge}$ is below 1.2 carry a caution tag, because the cross section is less reliable there

### Site hypotheses

The list of atomic sites whose yield is computed separately, shown as `label element (x, y, z) ×multiplicity Occ occupancy`.

⚠ **In the tracer picture a channel may be paired with any site.** To assume that a dopant occupies a host site, pair the dopant ionization channel with the geometry of that site (position, ADP, occupancy). The elements of the channel and the site need not match. **Every combination** of the checked channels and sites is computed.

### Simulate / Stop

**Simulate** starts the scan and **Stop** aborts it. The progress is shown in the status bar. If the row **g** is parallel to the beam, the tilt axis is undefined and the scan cannot be calculated.

---

## Right pane: Curve tab

One curve is drawn per site × channel pair. The legend reads `site label / channel`. If the crystal or the accelerating voltage is changed afterwards, the curves and the diagnostics are cleared.

| Item | Description |
|------|-------------|
| **Thickness** | Selects the thickness to display among the computed ones. The spin buttons step through them and a typed value snaps to the nearest one. Disabled when only one thickness was computed |
| **Normalization** | **Scan mean (ICP)** = divide by the mean over the whole scan (the quantity normally used in ALCHEMI) / **Maximum = 1** / **Raw (per electron)** |
| **X axis** | Switches between **mrad** and **θ_B** (in units of the Bragg angle of the swept row) |
| **Bragg conditions** | Draws vertical lines at $\theta = n\,\theta_B$ |
| **Export CSV** | Writes the raw curves for every orientation, thickness, site and channel to a CSV file ([below](#csv-export)) |

⚠ **Normalization is a display transform only.** The CSV file stores the values per incident electron ([Output quantity](#output-quantity)). To obtain the ICP, divide each curve by its mean over the whole scan. **Maximum = 1 is for display only.**

### Contrast and correlation

The last lines of the diagnostics box under the curve report, per series, the **contrast** $(\max-\min)/\text{mean}$ and the **correlation coefficient** $r$ against the first series. They indicate whether the sites can be distinguished from the rocking curves: two series with $r$ close to $+1$ have similar orientation dependence, which makes their site contributions difficult to distinguish from these data alone.

### Basis diagnostic

The first lines of the diagnostics box report the state of the basis.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ fit eligibility NOT evaluated (v1 does not certify quantitative occupancy fits)
⚠ Experimental: cross-checked against a multislice code only (beta-AlCo [001], 250 keV)
```

- **basis N (centre only + added by union)** : the number of reflections used in the calculation (those selected at the scan centre plus those added by the other orientations)
- **s ≤ … Å⁻¹** : an upper bound on the form-factor argument $s$, estimated from the selected reflections
- **expanded-basis** : the difference when the yields are recalculated at the middle scan point and both ends with 1.25 times the requested beam count (largest absolute difference divided by the largest absolute recalculated yield). It is a **proxy for the convergence error**; smaller is better. It uses unnormalized yields, so changes in the ICP can be larger or smaller
- **fit eligibility** : always reports **NOT evaluated**. **v1 does not certify quantitative occupancy fits.** The expanded-basis value can miss relative changes of weak signals, and it can show no difference because the selected basis did not actually grow, so it cannot be used to certify a result as eligible
- **Experimental** : every run carries this tag, because only β-AlCo has been checked quantitatively

In the following situations, warning lines prefixed with ⚠ are added.

- **Accelerating voltage from 30 kV to below 80 kV** : the form-factor table cannot guarantee $s$ up to $16\ \text{Å}^{-1}$. This has no effect as long as the required $s$ stays inside the certified range, and **the calculation continues**
- **Form-factor truncation** : where $F(s)$ beyond the certified range was truncated to zero, **the resulting error bound $|F| \le \varepsilon$ is shown numerically**

---

## CSV export

**Export CSV** writes a `# key: value` header (abridged below) followed by a table with one row per combination of orientation, thickness, site and channel. The header contains all conditions needed to reproduce the calculation.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (channelled yield) / `dechannelled` (dechannelled component) / `total` are values per incident electron before the display normalization. The `*_conv` columns appear only when the angular spread is enabled and hold the convolved values. The decimal separator is always a period.

---

## Scope and known limitations

### No blanket ±% accuracy — three things to keep apart

ReciPro does **not** quote a general accuracy such as "site occupancies to ±N %". Published occupancy errors belong to one system measured by one procedure; they are not a measure of the accuracy of ALCHEMI in general or of this simulator. When you judge a result, keep three things apart.

- **Precision** : how reproducible the number is when the measurement and analysis are repeated. A small fit residual, or a correlation coefficient close to 1, does not by itself establish that the model is right.
- **Model bias** : the systematic error from the assumptions and approximations of the model (see below). It does not shrink when you collect more counts or add more scan points. Including more reflections reduces only the *numerical* truncation error, which the [basis diagnostic](#basis-diagnostic) reports.
- **Independent checks** : comparison with an independently formulated calculation tests the formulation and the coding; comparison with experiment tests the physics. Only the former has been done here, for one crystal.

### Quantitatively verified range

**β-AlCo [001] at 250 keV, channels Al-K / Co-K / Co-L** only. The table shows the initial comparison (form-factor data v3) with a multislice calculation with frozen phonons (py_multislice). Each value is the RMS residual of the ICP divided by the peak-to-peak variation of the py_multislice ICP (%).

| Channel | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (Al site, light column) | 3.24 | 1.60 | 0.40 | 0.37 | 0.55 |
| Co-K (Co site, heavy column) | 3.30 | 1.09 | 6.18 | 9.08 | 8.43 |
| Co-L (Co site, heavy column) | 4.07 | 2.14 | 16.52 | 11.16 | 4.70 |

Other systems, elements, shells and voltages have not undergone the same quantitative checks. **No comparison with experimental data has been made.**

### Known systematic error — the dechannelled term has no site correlation

In v1 the dechannelled component has no site correlation. In reality, some thermally scattered electrons are expected to re-channel **preferentially into heavy columns**. This is a possible cause of the larger Co-K and Co-L residuals at 10 nm and above in the comparison. For Co-K at 10, 20 and 30 nm, the background fraction inferred from a constant-background fit exceeded the calculated dechannelled fraction by **about 10–19 percentage points**. This figure is a diagnostic; the simulator does not apply it as a correction.

### Not included in the forward model

None of the following is included. Convolving with the **Angular spread** in the **Calculation** box (angular spread of the incident beam from the convergence semi-angle or drift) does not make up for them.

- **Thickness distribution** and **bending** of the specimen
- X-ray **self-absorption**
- **Detector efficiency and solid angle**
- **Background** (bremsstrahlung, overlapping lines)

### Low-energy lines — where the local approximation is weakest {#local-approximation}

The ionization matrix of v1 is a function of the single vector $G = \mathbf{g}_h - \mathbf{g}_g$ (the local form-factor approximation). A finite interaction range **is** retained, but the separate dependence on the two momentum transfers is not. In general, inner-shell ionization becomes more delocalized as the energy loss decreases, and the error of this approximation tends to grow.

ICSC states that the approximation is reasonable for tightly bound inner shells whose characteristic emission lies **above about 3–4 keV** (Oxley & Allen 2003, p. 941). This is an empirical, model-dependent guide; the accuracy also depends on the spatial extent of the shell, the orientation, the thickness and the reciprocal vectors included. Lines below it are computed as usual (Al-K, 1.49 keV, and Co-L, 0.79 keV, are both in the comparison above), but they need particular care.

Where you have the choice, comparing lines of **similar energy** can reduce the difference in delocalization bias. Jones (2002) recommends this and also a systematic row, the geometry v1 computes, over a zone axis, which needs a larger delocalization correction.

⚠ Low-energy lines also suffer strongly from **X-ray self-absorption**. That is a **separate** error source and is not modelled (see [Output quantity](#output-quantity)).

### Model assumptions

- **Tracer approximation only** : the linear superposition of site responses holds only in the dilute limit where the dopant does not perturb the elastic wave field. Finite-concentration VCA is not supported
- **Local form-factor approximation** : the two-momentum MDFF is not used. The approximation is weakest for light-element K shells and low-energy edges — see [above](#local-approximation)
- **Accelerating voltage** : the full range of the form-factor table up to $s = 16\ \text{Å}^{-1}$ is guaranteed for **80–400 kV**. Calculation is also possible from 30 kV to below 80 kV

---

## See also

- [Diffraction simulator (overview)](index.md)
- [CBED simulation](3-cbed-simulation.md)
- [Dynamical calculation (shared core)](../appendix/a3-bloch-wave/calculation.md)
- [STEM simulation](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, which uses the same ionization data basis
- [Beam interaction](../3-beam-interaction.md) — cross-section and absorption-edge data
