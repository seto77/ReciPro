# Beam Interaction

**Beam Interaction** describes how the selected crystal interacts with an incident beam of **X-rays, electrons, or neutrons**. For one chosen radiation it computes the allowed reflections and their structure factors, the attenuation and transport of the beam through the material, the atomic scattering factors of each element, and (for X-rays) the characteristic fluorescence lines. Switching the radiation type at the top recomputes everything, so the same crystal can be compared across diffraction and spectroscopy techniques.

![Beam Interaction](../assets/cap-en-auto/FormBeamInteraction.png)

The incident beam is selected in the band at the top of the window; the four tabs below — **Reflections**, **Attenuations & transport**, **Scattering factors**, and **Fluorescence** — show the different aspects of the interaction. Each tab section below shows the tab under **X-ray / Electron / Neutron** beams (use the tabs in each figure); the content changes markedly with the beam.

!!! tip "Solid-state background (Appendix A2)"
    The scattering and solid-state physics behind these four tabs — atomic scattering factors, the structure factor, beam attenuation and transport, and fluorescence — are explained in **[Appendix A2. Beam interaction (solid-state background)](appendix/a2-beam-interaction/index.md)**.

!!! note "X-ray data and the bundled xraylib library"
    Many of the X-ray quantities (anomalous dispersion $f'/f''$, the $F(q)+S(q)$ scattering split, the photo / Rayleigh / Compton breakdown of the mass attenuation, absorption-edge jumps, and fluorescence yields) are evaluated with the bundled **[xraylib](https://github.com/tschoonj/xraylib)** library. If xraylib is unavailable, ReciPro falls back to its internal tables (photoabsorption-only attenuation, characteristic-line energies only) and the affected cells show **N/A** or are left blank. The **source** row of each table states which data set was used.

---

## Keyboard & mouse shortcuts

This window has no special key combinations. <kbd>F1</kbd> opens this manual page. On the **Scattering factors** tab the vertical cursor line can be **dragged** to read off the scattering factor of each element at that position. To copy a table, use **Copy** on the **Reflections** tab or right-click a table on another tab and choose **Copy table**.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Beam and wavelength

The top band is a **Wave Length Control** shared with the other simulators.

![Wave Length Control](../assets/cap-en-auto/FormBeamInteraction.waveLengthControl.png)

- **X-ray / Electron / Neutron** : the atomic scattering factors and the interaction physics differ by the type of incident beam, so they are switched here.
- For **X-ray**, choosing the **Element** (anode material) and characteristic line (Kα, etc.) sets the wavelength of that characteristic X-ray automatically.
- **Energy** (keV for X-rays and electrons, meV for neutrons) and **Wavelength** (Å or nm) are linked. Editing either updates the other. Selecting a characteristic X-ray line determines both values. The **Reflections** table uses the wavelength to calculate 2θ.
- **Unit (Å / nm)** switches the length unit used for d-spacing and similar quantities.
- Switching the source restores the energy last used with that source (for X-rays also the element and line). A source not used yet starts from Cu Kα for X-rays, 200 keV for electrons and 25.3 meV (thermal neutrons). These values are not kept after ReciPro is closed. <!-- 261106Cl 作者の決定 J18 -->

The chosen beam also decides which tabs and curves are meaningful:

| Beam | Reflections | Attenuations & transport | Scattering factors | Fluorescence |
|------|------|------|------|------|
| **X-ray** | structure factors incl. anomalous dispersion | µ/ρ, µ, transmission + absorption edges (vs energy) | $f(s)$ (Waasmaier–Kirfel or Temari) or $F(q)+S(q)$ | characteristic lines + EDX sticks |
| **Electron** | electron structure factors | σ, MFP, \|dE/ds\|, IMFP, range (vs energy) | Peng / Kirkland / 8-Gaussians / Temari | — (hidden) |
| **Neutron** | nuclear structure factors | scattering lengths & cross sections (no energy curve) | scattering lengths (no *s* dependence) | — (hidden) |

The **Fluorescence** tab is X-ray-only and disappears for electron and neutron beams. For neutrons the energy-dependent graphs in **Attenuations & transport** and **Scattering factors** are replaced by element tables. The absorption cross section is estimated at the selected wavelength.

---

## Reflections tab {#reflections-tab}

Lists the allowed crystal planes (reflections) of the crystal and the **structure factor** and diffraction intensity of each. For X-rays the structure factor now includes the **anomalous dispersion** terms $f'/f''$ at the current energy. Even without anomalous dispersion, phase differences due to atomic positions can give a non-zero imaginary part (`F_inv`). Changing the beam can change the structure factors, intensities, relative intensities and 2θ values.

=== "X-ray"
    ![Reflections — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflections — electron](../assets/cap-en-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflections — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-reflections.png)

**Options**

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormBeamInteraction.cs:SetSortedPlanes, checkBoxBragBrentano_CheckedChanged) -->
- **Powder diffraction intensities (Bragg-Brentano optics)** : computes the relative intensity as a powder-diffraction (Bragg–Brentano) intensity, $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, where $m$ is the multiplicity, $V$ the cell volume, and $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (Lorentz–polarization factor) for X-rays or $L = 1/(\sin 2\theta\,\sin\theta)$ (Lorentz factor only, no polarization term) for electrons and neutrons. Reflections the beam cannot reach (d < λ/2, 2θ shown as ∞) get an intensity of 0. <!-- 261105Cl 監査: J25 届かない反射の BB 強度は 0 --> When off, it displays the structure-factor intensity $\lvert F\rvert^2$. Turning it on also forces *Hide equivalent planes* and *Hide prohibited planes* on and greys them out.
- **Hide equivalent planes** (on by default) : collapses crystallographically equivalent planes into a single entry. The **Multi.** column is shown only while this is on. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormBeamInteraction.Designer.cs (Checked/Value), FormBeamInteraction.cs:SetSortedPlanes) -->
- **Hide prohibited planes** (on by default) : excludes planes that are systematically absent by the extinction rules. While it is off, a **Condition** column shows the reflection condition(s) that forbid each absent plane.
- **d-spacing cutoff >** (default 1 Å) : excludes reflections with a d-spacing smaller than this value (length unit follows the **Unit** selection). The smallest value it accepts is (a + b + c)/20 of the current cell, in the same unit. <!-- 261105Cl 監査: J8 numericBoxCutoffD.Minimum を表示単位に合わせた -->

Each row is one reflection (or a group of symmetry-equivalent planes):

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
| **i** | the redundant Miller–Bravais index $i=-(h+k)$ (shown only when the main window's **Options ▸ Use Miller-Bravais (hkil) index** is on and the crystal uses hexagonal axes — hexagonal, or trigonal not in a rhombohedral-axes setting); **Copy** writes it as displayed <!-- 261105Cl 監査: J9 i 列は表示している値をコピー --> |

**Diffraction-peak plot.** Below the table the same reflections are drawn as a stick pattern, with the strongest peaks labelled by their *hkl*.

- The horizontal-axis selector chooses among **2θ** (scattering angle in degrees), **d** (lattice-plane spacing), and **Q** ($= 4\pi\sin\theta/\lambda$, the magnitude of the scattering vector, corresponding to a momentum transfer of magnitude ℏQ). The three options describe the same reflections; only the horizontal scale changes.
- **Log I** switches the intensity axis between linear and logarithmic. Diffraction intensities span many orders of magnitude, so a logarithmic scale stretches the bottom to reveal the weak peaks that a linear scale flattens against the baseline.
- The **Range** boxes set the plotted horizontal and intensity range.

---

## Attenuations & transport tab

How far the beam penetrates the material and how it loses energy. The content depends on the beam.

=== "X-ray"
    ![Attenuations & transport — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Attenuations & transport — electron](../assets/cap-en-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Attenuations & transport — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormBeamInteraction.cs:DrawXrayAttenuationGraph (eMin=1, eMax=60, YLog), Designer: numericBoxAttenThickness.Value=100) -->
The radio buttons choose the plotted coefficient against photon energy (computed over 1–60 keV on a linear energy axis; the vertical axis is logarithmic for µ/ρ and µ and linear for T %; if the current energy is outside this range, the graph title says so, e.g. *(current 0.5 keV is out of range)*): <!-- 261106Cl 作者の決定 J5 -->

- **µ/ρ** — the **mass** attenuation coefficient (cm²/g): the linear attenuation coefficient divided by the density (this is the value found in reference tables). The graph shows the **total** together with its **photo**, **Rayleigh**, and **Compton** components.
- **µ** — the **linear** attenuation coefficient $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹): the coefficient governing exponential attenuation with distance in the material. The transmitted intensity follows $I = I_0\,e^{-\mu t}$, and $1/\mu$ is the distance over which the intensity falls to about 37 % (1/e).
- **T %** — the **transmission** $T = e^{-\mu t}$ in percent for the sample thickness **t** set in the **Thickness t** box (µm, default 100 µm). 100 % = transparent, 0 % = fully blocked; use this to judge a sensible sample thickness at the current energy.

The vertical line marks the current energy. The scalar table on the left lists, at the current energy: **µ/ρ (total)**, **µ (linear)**, **Attenuation length** ($1/\mu$), **HVL** (half-value layer, $\ln 2/\mu$), **Transmission** at thickness *t*, **µ_en/ρ** (mass energy-absorption coefficient), the decrement **δ** of the real part of the X-ray refractive index from unity and its imaginary part **β** ($n = 1-\delta+i\beta$), the **θc (critical)** angle for total external reflection, and the real **X-ray SLD** (scattering-length density). The lower table lists the **K** and **L3** absorption **edge** energies and their **Jump** ratios for each element.

### Electron

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormBeamInteraction.cs:DrawElectronTransportGraph (kMin=1, kMax=50)) -->
The quantity selector chooses what is plotted against beam energy (computed over 1–50 keV; the initial view shows 0–20 keV; an energy outside this range is noted in the graph title, e.g. *(current 200 keV is out of range)*): <!-- 261106Cl 作者の決定 J5 -->

- **All (normalized)** — overlays the three curves below, each rescaled to its own maximum so the shapes can be compared on one plot (read absolute values from the table).
- **σ elastic (nm²)** — elastic scattering cross section: how likely a single atom is to deflect the electron.
- **Elastic MFP (nm)** — mean free path: the average distance the electron travels between elastic scattering events.
- **|dE/ds| (keV/nm)** — stopping power magnitude: the energy the electron loses per nanometre of travel.
- **IMFP (nm)** — inelastic mean free path: the average distance between energy-losing collisions.
- **Range CSDA (µm)** — the path length estimated in the continuous slowing-down approximation, integrated down to 0.2 keV in ReciPro.

The scalar table lists the electron **wavelength**, **σ elastic**, **Elastic MFP**, **|dE/ds|**, **IMFP**, the **Plasma E** and mean excitation energy **J**, two electron **ranges** (the Kanaya–Okayama penetration estimate and the CSDA integrated path length), and the mean **Z, A**. The per-element table gives each element's atomic fraction and elastic cross section σ. The elastic cross sections use the **NIST Mott** data (50 eV–36 keV) and fall back to **screened Rutherford** above 36 keV.

### Neutron

For neutrons, this tab shows tables only. The scalar table lists the mean coherent scattering length **b̄**, the **Coherent SLD**, the averaged coherent / incoherent / absorption / total cross sections (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), the macroscopic total cross section **Σ_total** and the corresponding **attenuation length**. The absorption cross section is evaluated with the 1/v law at the current wavelength; an asterisk marks the mean absorption cross section if the sample contains Cd, Sm, Eu or Gd, for which resonance absorption can make this approximation unreliable. The per-element table lists **b_coh**, **σ_coh**, and the atomic fraction.

---

## Scattering factors tab {#scattering-factors-tab}

The atomic scattering factor of each constituent element, plotted against $s = \sin\theta/\lambda$ (Å⁻¹). Each element is drawn in its own colour, and the **vertical cursor line** can be dragged to read off the scattering factor of every element at that position into the table on the left.

=== "X-ray"
    ![Scattering factors — X-ray](../assets/cap-en-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Scattering factors — electron](../assets/cap-en-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Scattering factors — neutron](../assets/cap-en-auto/FormBeamInteraction-neutron-scattering.png)

- **X-ray** offers two **Model** modes: **f(s)** plots the conventional X-ray atomic scattering factor (in electron units); **F(q)+S(q)** plots the Rayleigh **coherent** form factor $F(q)$ together with the Compton **incoherent** scattering function $S(q)$ (from xraylib). The table also lists the anomalous-dispersion terms **f'(E)** and **f''(E)** at the current energy, and a **model** column naming the source the f(s) column came from. When **f(s)** is selected, a second row of radio buttons chooses **where the curve comes from** — **Waasmaier–Kirfel** (the default fit, which also covers ions over Z = 1–98) or **Temari**. It is greyed out while **F(q)+S(q)** is showing, because those two curves come from xraylib and have no source choice.
- **Electron** offers four sources for the electron scattering factor: **Peng**, **Kirkland**, **8-Gaussians** and **Temari**. The table shows $f_e(s)$ (nm) and which **model** produced it. **Kirkland** and **8-Gaussians** have no parameters for ions, so for ions their curves are omitted and their table cells left blank (**Peng** gives ion values). <!-- 261106Cl 作者の決定 J12 -->
- **Neutron** scattering lengths do not depend on $s$, so no curve is drawn; the table lists each element's coherent scattering length **b_coh** and its coherent / incoherent cross sections.
- **Temari** is not a fit but a computed table (Temari dataset-factors v2.0.0, CC-BY-4.0, from a full Dirac self-consistent-field calculation). It covers **neutral atoms Z = 1–86 only**: ions and Z = 87–98 have no entry, so their curves are omitted and their table cells left blank rather than filled with neutral-atom values.
- **Atomic displacement (B)** multiplies each factor by the thermal damping $e^{-B s^2}$ using each atom's isotropic displacement parameter.

---

## Fluorescence tab {#fluorescence-tab}

For an X-ray beam, the characteristic **fluorescence** emission of the sample. (This tab is hidden for electron and neutron beams.)

![Fluorescence (X-ray)](../assets/cap-en-auto/FormBeamInteraction-xray-fluorescence.png)

The **EDX emission lines (reference list; excitation not considered)** plot draws the characteristic lines (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) of every element as sticks at their photon energies, with the height proportional to the atomic fraction × radiative branching ratio × fluorescence yield (a qualitative EDX-style preview and a reference list: excitation cross section and detector efficiency are not modelled, so the "strongest line" need not be the strongest in a measured spectrum). <!-- 261106Cl 作者の決定 J6 --> The lower table lists, per line, the element, line name, energy **E keV**, relative intensity **Rel.I** (the share of this line among the radiative transitions that fill a vacancy in its shell, %), and the fluorescence yield **ω**. The scalar table reports the K-shell yield **ω_K** of each element, the **strongest line (excitation ignored)** in the spectrum, and the **source** of the values: *xraylib (E, I, ω)* when xraylib is available (line energies, relative intensities and yields all come from xraylib), otherwise *internal (E only)*. <!-- 261105Cl 監査: FormBeamInteraction.cs (Rel.I = LineRadRate × 100、出典の行, Controls c6d62ed) -->

---

## Copy to Clipboard

Use **Copy** on the **Reflections** tab. On other tabs, right-click the table and choose **Copy table**. Both operations copy the table to the clipboard as text that can be pasted into a spreadsheet such as Excel.

---

## See also

- [Crystal database](1-crystal-database.md) — defining the crystal whose interaction is calculated.
- [Diffraction simulator](7-diffraction-simulator/index.md) — simulating diffraction patterns using the structure factors.
- [Appendix A2. Beam interaction (solid-state background)](appendix/a2-beam-interaction/index.md) — the scattering and solid-state physics behind every tab.
