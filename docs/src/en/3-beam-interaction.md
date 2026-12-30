# Beam Interaction

**Beam Interaction** calculates how the selected crystal interacts with an incident beam of **X-rays, electrons, or neutrons**: the allowed reflections and their structure factors, the attenuation and transport of the beam, the atomic scattering factors of each element, and (for X-rays) the characteristic fluorescence lines.

![Beam Interaction](../assets/cap-en-auto/FormBeamInteraction.png)

Select the incident beam at the top of the window and read the results on the **Reflections**, **Attenuations & transport**, **Scattering factors**, and **Fluorescence** tabs. Use the **X-ray / Electron / Neutron** tabs in the figures below to see the window for each beam.

!!! tip "Solid-state background (Appendix A2)"
    The meaning of the quantities on each tab and how they are calculated are explained in **[Appendix A2. Beam interaction (solid-state background)](appendix/a2-beam-interaction/index.md)**.

!!! note "X-ray data and the bundled xraylib library"
    The anomalous dispersion $f'/f''$, the absorption-edge jumps, the fluorescence yields, $F(q)+S(q)$ and the photo / Rayleigh / Compton breakdown of the mass attenuation are evaluated with the bundled **[xraylib](https://github.com/tschoonj/xraylib)** library. If xraylib is unavailable, ReciPro uses its internal tables (photoabsorption-only attenuation, characteristic-line energies only). Unavailable values show **N/A** or are left blank, and the **source** row of each table states which data were used.

---

## Keyboard & mouse shortcuts

This window has no special key combinations. <kbd>F1</kbd> opens this manual page.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Beam and wavelength

![Wave Length Control](../assets/cap-en-auto/FormBeamInteraction.waveLengthControl.png)

- **X-ray / Electron / Neutron** : the type of the incident beam.
- For **X-ray**, choosing the **Element** (anode material) and characteristic line (Kα, etc.) sets the wavelength of that line.
- **Energy** (keV for X-rays and electrons, meV for neutrons) and **Wavelength** (Å or nm) are linked; editing either updates the other.
- **Unit (Å / nm)** switches the length unit used for d-spacing and similar quantities.
- Switching the beam restores the settings last used with it. The initial settings are Cu Kα for X-rays, 200 keV for electrons and 25.3 meV (thermal neutrons). They are not kept after ReciPro is closed.

The available tabs and their content depend on the beam:

| Beam | Reflections | Attenuations & transport | Scattering factors | Fluorescence |
|------|------|------|------|------|
| **X-ray** | structure factors incl. anomalous dispersion | µ/ρ, µ, transmission + absorption edges (vs energy) | $f(s)$ (Waasmaier–Kirfel or Temari) or $F(q)+S(q)$ | characteristic lines + EDX sticks |
| **Electron** | electron structure factors | σ, MFP, \|dE/ds\|, IMFP, range (vs energy) | Peng / Kirkland / 8-Gaussians / Temari | — (hidden) |
| **Neutron** | nuclear structure factors | scattering lengths & cross sections (no energy curve) | scattering lengths (no *s* dependence) | — (hidden) |

---

## Reflections tab {#reflections-tab}

Lists the reflections of the crystal with the **structure factor** and diffraction intensity of each. For X-rays the structure factor includes the **anomalous dispersion** terms $f'/f''$ at the current energy. Even without anomalous dispersion, phase differences due to atomic positions can give a non-zero imaginary part (`F_inv`).

=== "X-ray"
    ![Reflections — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflections — electron](../assets/cap-en-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflections — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-reflections.png)

**Options**

- **Powder diffraction intensities (Bragg-Brentano optics)** : computes the relative intensity as a powder-diffraction (Bragg–Brentano) intensity, $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, where $m$ is the multiplicity, $V$ the cell volume, and $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (Lorentz–polarization factor) for X-rays or $L = 1/(\sin 2\theta\,\sin\theta)$ (Lorentz factor only) for electrons and neutrons. Reflections the beam cannot reach (d < λ/2, 2θ shown as ∞) get an intensity of 0. Turning it on also switches the next two options on and locks them. When off, $\lvert F\rvert^2$ is displayed.
- **Hide equivalent planes** (on by default) : collapses crystallographically equivalent planes into a single entry. The **Multi.** column is shown only while this is on.
- **Hide prohibited planes** (on by default) : excludes planes that are systematically absent by the extinction rules.
- **d-spacing cutoff >** (default 1 Å) : excludes reflections with a smaller d-spacing (length unit follows the **Unit** selection). The smallest value it accepts is (a + b + c)/20 of the current cell.

| Column | Meaning |
|------|------|
| **h, k, l** | Miller indices |
| **Multi.** | multiplicity (number of symmetry-equivalent planes) |
| **d (Å)** | interplanar spacing |
| **q (2π/d)** | magnitude of the scattering vector |
| **2θ (°)** | diffraction angle for the selected wavelength |
| **F_real** | real part of the structure factor |
| **F_inv** | imaginary part of the structure factor |
| **\|F\|** | structure-factor amplitude ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | structure-factor intensity ($\lvert F\rvert^2$) |
| **Rel. Int. (%)** | relative intensity, with the strongest reflection set to 100 |
| **Condition** | reflection condition(s) that the reflection fails to satisfy (shown only when *Hide prohibited planes* is off) |
| **i** | the redundant Miller–Bravais index $i=-(h+k)$ (shown only when the main window's **Options ▸ Use Miller-Bravais (hkil) index** is on and the crystal is hexagonal, or trigonal in hexagonal axes) |

**Diffraction-peak plot.** Below the table the same reflections are drawn as a stick pattern, with the strongest peaks labelled by their *hkl*.

- The horizontal axis can be **2θ** (scattering angle in degrees), **d** (lattice-plane spacing), or **Q** ($= 4\pi\sin\theta/\lambda$, the magnitude of the scattering vector).
- **Log I** switches the intensity axis between linear and logarithmic; the logarithmic scale reveals weak peaks.
- The **Range** boxes set the plotted horizontal and intensity range.

---

## Attenuations & transport tab

How far the beam penetrates the material and how it loses energy. For the definitions and formulas, see [Appendix A2. Attenuation and transport](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Attenuations & transport — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Attenuations & transport — electron](../assets/cap-en-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Attenuations & transport — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

The radio buttons choose the quantity plotted against photon energy (1–60 keV). The vertical line marks the current energy; if it is outside this range, the graph title says so, e.g. *(current 0.5 keV is out of range)*.

- **µ/ρ** : the **mass** attenuation coefficient (cm²/g), shown as the **total** together with its **photo**, **Rayleigh**, and **Compton** components.
- **µ** : the **linear** attenuation coefficient $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). The transmitted intensity follows $I = I_0\,e^{-\mu t}$.
- **T %** : the **transmission** $T = e^{-\mu t}$ in percent for the sample thickness **t** set in the **Thickness t** box (µm, default 100 µm); use this to judge a sensible sample thickness.

The scalar table on the left lists, at the current energy: **µ/ρ (total)**, **µ (linear)**, **Attenuation length** ($1/\mu$), **HVL** (half-value layer, $\ln 2/\mu$), **Transmission** at thickness *t*, **µ_en/ρ** (mass energy-absorption coefficient), **δ** and **β** of the complex refractive index ($n = 1-\delta+i\beta$), the **θc (critical)** angle for total external reflection, and the real **X-ray SLD** (scattering-length density). The lower table lists the **K** and **L3** absorption **edge** energies and their **Jump** ratios for each element.

### Electron

The radio buttons choose the quantity plotted against beam energy (1–50 keV; the initial view shows 0–20 keV). An energy outside this range is noted in the graph title, e.g. *(current 200 keV is out of range)*.

- **All (normalized)** : overlays the elastic cross section, the elastic mean free path and the stopping power, each rescaled to its own maximum.
- **σ elastic (nm²)** : elastic scattering cross section — how likely a single atom is to scatter the electron elastically.
- **Elastic MFP (nm)** : elastic mean free path — the average distance between elastic scattering events.
- **|dE/ds| (keV/nm)** : stopping power magnitude — the energy lost per nanometre of travel.
- **IMFP (nm)** : inelastic mean free path — the average distance between inelastic scattering events.
- **Range CSDA (µm)** : the path length down to 0.2 keV in the continuous slowing-down approximation.

The scalar table lists these values at the current energy, together with the **wavelength**, the **Plasma E** and mean excitation energy **J**, the mean **Z, A**, and the Kanaya–Okayama **range** (an estimate of the penetration depth). The per-element table gives each element's atomic fraction and elastic cross section σ. The elastic cross sections use the **NIST Mott** data (50 eV–36 keV) and fall back to **screened Rutherford** above 36 keV.

### Neutron

For neutrons, this tab shows tables only. The scalar table lists the mean coherent scattering length **b̄**, the **Coherent SLD**, the averaged coherent / incoherent / absorption / total cross sections (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), the macroscopic total cross section **Σ_total** and the corresponding **attenuation length**. The absorption cross section is evaluated with the 1/v law at the current wavelength; an asterisk marks it if the sample contains Cd, Sm, Eu or Gd, for which resonance absorption can make this approximation unreliable. The per-element table lists **b_coh**, **σ_coh**, and the atomic fraction.

---

## Scattering factors tab {#scattering-factors-tab}

The atomic scattering factor of each constituent element, plotted against $s = \sin\theta/\lambda$ (Å⁻¹) in its own colour. Drag the **vertical cursor line** to read off the values of every element at that position in the table on the left.

=== "X-ray"
    ![Scattering factors — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Scattering factors — electron](../assets/cap-en-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Scattering factors — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-scattering.png)

- **X-ray** offers two **Model** modes: **f(s)**, the conventional X-ray atomic scattering factor (in electron units), and **F(q)+S(q)**, the Rayleigh **coherent** form factor $F(q)$ together with the Compton **incoherent** scattering function $S(q)$ (from xraylib). For **f(s)** the source can be **Waasmaier–Kirfel** (default; neutral atoms Z = 1–98 and some ions) or **Temari**. The table also lists the source of f(s) (**model** column) and the anomalous-dispersion terms **f'(E)** and **f''(E)** at the current energy.
- **Electron** offers four sources: **Peng**, **Kirkland**, **8-Gaussians** and **Temari**. The table shows $f_e(s)$ (nm) and which **model** produced it. Only **Peng** has parameters for ions. For the differences between the models, see [Appendix A2. Atomic scattering factors](appendix/a2-beam-interaction/scattering-factor.md).
- **Neutron** scattering lengths do not depend on $s$, so no curve is drawn; the table lists each element's coherent scattering length **b_coh** and its coherent / incoherent cross sections.
- **Temari** is a table computed with a full Dirac self-consistent-field calculation (Temari dataset-factors v2.0.0, CC-BY-4.0). It covers **neutral atoms Z = 1–86 only**.
- Where the chosen source has no data for an element or ion, the curve is omitted and the table cell is left blank.
- **Atomic displacement (B)** multiplies each factor by the thermal damping $e^{-B s^2}$ using each atom's isotropic displacement parameter.

---

## Fluorescence tab {#fluorescence-tab}

The characteristic **fluorescence** emission of the sample (X-ray beam only).

![Fluorescence (X-ray)](../assets/cap-en-auto/FormBeamInteraction-xray-fluorescence.png)

The **EDX emission lines (reference list; excitation not considered)** plot draws the characteristic lines (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) of every element as sticks at their photon energies, with the height proportional to the atomic fraction × radiative branching ratio × fluorescence yield. Excitation cross section and detector efficiency are not modelled, so the "strongest line" need not be the strongest in a measured spectrum.

The lower table lists, per line, the element, line name, energy **E keV**, relative intensity **Rel.I** (the share of this line among the radiative transitions that fill a vacancy in its shell, %), and the fluorescence yield **ω**. The scalar table reports the K-shell yield **ω_K** of each element, the **strongest line (all lines)**, and the **source** of the values: *xraylib (E, I, ω)* when all of them come from xraylib, or *internal (E only)* for line energies from the internal table.

---

## Copy to Clipboard

Use **Copy** on the **Reflections** tab. On other tabs, right-click the table and choose **Copy table**. The table is copied as text that can be pasted into a spreadsheet.

---

## See also

- [Crystal database](1-crystal-database.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Appendix A2. Beam interaction (solid-state background)](appendix/a2-beam-interaction/index.md)
