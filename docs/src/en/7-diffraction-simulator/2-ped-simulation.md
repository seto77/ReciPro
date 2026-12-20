# Precession Electron Diffraction (PED) Simulation

**PED (Precession Electron Diffraction)** simulation calculates electron diffraction patterns obtained by precessing the incident beam in a cone around the optic axis.

> This page lists every setting that appears on the right-hand side when you select **Wave source = Electron, Optics = Precession (electron), Intensity calculation = Dynamical theory (automatic)**. Note that **selecting Precession (electron) in Optics automatically switches the intensity calculation to Dynamical theory**. For window-wide operations such as drawing and saving, see the [overview page](index.md).

GUI conditions: **Wave source = Electron, Optics = Precession (electron), Intensity calculation = Dynamical theory (automatic)**

![Diffraction simulator in PED mode](../../assets/cap-en-auto/FormDiffractionSimulator-ped.png)

---

## Overview

In PED the electron beam is precessed in a cone around the optic axis, and the diffraction intensities are averaged over the beam directions on the precession cone. Compared with conventional SAED, this offers the following advantages:

- Dynamical effects can be reduced by averaging over the beam directions, but not removed: the intensities still depend on thickness and are not kinematical intensities
- Higher-order Laue zone (HOLZ) reflections can be observed more clearly
- The intensities are often better suited to structure analysis than SAED intensities

---

## Wave source {#wavelength-setup}

![Wave source](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Since PED is electron diffraction, select **Electron** as the **Wave source**. Entering the electron energy (keV) or wavelength (Å or nm, switchable; default Å) calculates the other quantity using the relativistic energy–wavelength relation.

---

## Optics {#incident-beam}

![Optics](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

In **Optics** (the incident-beam geometry), select **Precession (electron)** (available only when **Electron** is selected).

> **Note** : Selecting **Precession (electron)** **automatically switches the intensity calculation to Dynamical theory**, and the Bloch-wave settings panel and the precession settings panel appear. **Only excitation error** / **Kinematical & exc. error** can no longer be selected.

---

## Precession settings

![Precession parameters](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Set the shape and sampling of the precession cone.

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxPED_Semiangle, numericBoxPED_Step) -->
| Parameter | Description | Recommended |
|-----------|-------------|-------------|
| **Prec. angle** | Precession angle, i.e. the half-apex angle of the precession cone (mrad; 0.1–500, default 50) <!-- 261106Cl 仕上げ R3 D1: 欄名 Semi-angle → Prec. angle -->. The default of 50 mrad lies above the recommended range; enter the angle of your experiment | 10–40 mrad |
| **Step** | Number of parallel-beam directions sampled on the precession cone (2–1080, default 36). Larger values give smoother integration but increase the computation time linearly. Thick specimens need more directions: in tests on Si and GaAs at 200 kV and 17.5 mrad with 64 and 128 waves, going from 32 to 64 directions changed the set of intensities by less than 0.05 % at 20 nm but by 7–8 % at 100 nm (relative L2 difference including the direct beam) | 36–72 |

---

## Intensity calculation and Bloch-wave settings

The moment **Precession (electron)** is selected, **Intensity calculation** is fixed to **Dynamical theory** (automatic). For the parallel beam in each precession direction, the diffraction intensity is computed by the Bloch-wave method (Dynamical calculation), and averaging the intensities of each reflection over all precession steps yields the PED pattern.

![Bloch-wave parameters](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxNumOfBlochWave, numericBoxThickness) -->
| Parameter | Description | Recommended |
|-----------|-------------|-------------|
| **Diffracted waves** | Requested number of diffracted beams at each incident direction (8–1000, default 240). Ties at the cutoff can increase the actual count. The cost of the eigenvalue calculation grows as $O(N^3)$ | Start from the default and check by raising it |
| **Thickness** | Specimen thickness used in the dynamical calculation (nm; 0.01–10000, default 50) | — |

The computational cost is roughly "number of steps × Bloch-wave calculation per direction". For details of the dynamical calculation, see [Dynamical calculation (Bloch-wave method)](../appendix/a3-bloch-wave/calculation.md).

---

## Spot appearance

![Appearance](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controls how each diffraction spot is drawn.

- **Solid sphere / Gaussian** : In PED, **Solid sphere** draws a disk whose area is proportional to the orientation-averaged diffraction intensity. **Gaussian** draws a 2-D Gaussian with $\sigma = R$.
- **Opacity** : spot opacity, from 0 to 100 %. For **Solid sphere**, 0 % is transparent and 100 % is opaque. For **Gaussian**, this setting scales the intensity-dependent opacity only with the **Gray** colour scale.
- **Spot radius (R)** : Radius of the reciprocal lattice points. On a linear intensity scale, the Gaussian integral $=$ Brightness $\times I_\text{dyn}$, and the Solid sphere uses radius $R \times I_\text{dyn}^{1/2}$ (so the area is proportional to the dynamical intensity).
- **Brightness**, **Color scale**, **Log scale** : shown only in **Gaussian** mode. **Brightness** scales the integrated intensity of the drawn Gaussian; **Color scale** is **Gray** (spots in the spot colours below), **Cold-warm**, **Spectrum** or **Fire**; **Log scale** displays intensity on a logarithmic scale. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.cs:DrawDiffractionSpots, comboBoxScaleColorScale_SelectedIndexChanged; FormDiffractionSimulator.Designer.cs:flowLayoutPanelGaussianOption, comboBoxScaleColorScale) -->
- **Spot color** : shown while the **Color scale** is **Gray** (the initial setting): **General spots** / **Extinct spots (screw or glide)** / **Extinct spots (lattice centring)**.
- **Color per crystal** : Draw spots in the colour assigned to each crystal.

---

## Comparison with SAED

| Feature | SAED | PED |
|---------|------|-----|
| Beam | Parallel, fixed | Precessing (cone scan) |
| Dynamical effects | Can be large | Can be reduced by orientation averaging |
| HOLZ reflections | May be difficult to observe | Can be more clearly visible |
| Intensity reliability | May be insufficient for structure analysis | Often better suited to structure analysis than SAED |
| Computation time | Short | Long |

---

## See also

- [Diffraction simulator (overview)](index.md)
- [X-ray diffraction simulation](5-x-ray-neutron-diffraction.md)
- [SAED simulation](1-saed-simulation.md)
- [Dynamical calculation (Bloch-wave method)](../appendix/a3-bloch-wave/calculation.md)
