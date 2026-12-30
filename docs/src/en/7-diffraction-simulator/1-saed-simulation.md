# SAED (Selected Area Electron Diffraction) Simulation

**SAED (Selected Area Electron Diffraction)** simulation calculates single-crystal electron diffraction patterns produced by a parallel electron beam. This is the default mode of the [diffraction simulator](index.md).

> For the operations common to all modes, such as the menus, detector information, reciprocal-space display, Kikuchi lines and saving, see the [overview page](index.md).

GUI conditions: Wave source = Electron, Optics = Parallel beam, Intensity calculation = Only excitation error / Kinematical & exc. error / Dynamical theory.

![Diffraction simulator in SAED mode](../../assets/cap-en-auto/FormDiffractionSimulator-saed.png)

---

## Overview

Spot positions follow from the geometric relationship between the Ewald sphere and the reciprocal-lattice points, and the brightness is computed according to the selected intensity-calculation mode.

---

## Wave source {#wave-length}

![Wave source](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Set the radiation source to **Electron**. Enter the energy (keV) or wavelength (Å or nm, switchable; default Å) and the other quantity is calculated using the relativistic energy–wavelength relation. The initial value is 200 keV.

---

## Optics {#incident-beam-mode}

![Optics](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Set **Optics** (the incident-beam geometry) to **Parallel beam**. For the other choices, see the [Mode quick reference](index.md#mode-quick-reference).

---

## Intensity calculation

![Intensity calculation](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Selects how spot intensities are computed.

### Only excitation error

Spot size or brightness depends on the radial distance of the reciprocal-lattice point from the Ewald sphere. Spots are omitted at distances of **Spot radius** or more for **Solid sphere**, and three times **Spot radius** or more for **Gaussian**. The crystal structure factor is ignored. This is the fastest mode and is suited to checking diffraction-spot positions.

Only in this mode, the following options appear:

| Option | Description |
|--------|-------------|
| **Exclude all prohibited reflections** | Hide every reflection forbidden by the space group (lattice centring, screw axes and glide planes). Ticking it also ticks and locks the next option. |
| **Exclude reflections prohibited by lattice centring** | Hide only reflections forbidden by lattice centring (default on). |
| **Draw all spots with the same radius** | Draw each included spot at the size and brightness it would have on the Ewald sphere. The cutoff is unchanged. |

Forbidden reflections that remain visible are drawn in the **Extinct spots** colours (see [Spot appearance](#spot-appearance)).

### Kinematical

In addition to the excitation error, the squared modulus of the structure factor $\lvert F_{hkl} \rvert^2$ is folded into the intensity. Extinction rules are correctly reflected, making this mode suited to thin specimens or weak diffraction.

### Dynamical (Bloch-wave method, electron only)

The Bloch-wave method (Bethe method) accounts for multiple scattering. It is useful for thick specimens or strongly excited reflections. For the theory, see [Appendix A3. Bloch-wave method](../appendix/a3-bloch-wave/calculation.md).

---

## Bloch wave settings (Dynamical theory)

![Bloch wave parameters](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Shown only when **Intensity calculation = Dynamical**.

| Parameter | Description |
|-----------|-------------|
| **Diffracted waves** | Requested number of diffracted beams (8–1000, default 240). Ties at the cutoff can increase the actual count. Check convergence by increasing the count. The cost of the eigenvalue calculation grows as $O(N^3)$ |
| **Thickness** | Specimen thickness (nm) used in the dynamical calculation (0.01–10000 nm, default 50 nm) |

---

## Spot appearance

![Appearance](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

- **Solid sphere / Gaussian** : the geometric model of the reciprocal-lattice point (default **Solid sphere**).
    - **Solid sphere** : draws the cross-section (a circle) between a sphere and the Ewald sphere. The sphere radius is $R\,I^{1/3}$ for **Kinematical & exc. error** (sphere volume ∝ intensity) and $R$ for **Only excitation error**. For **Dynamical theory** a disc of radius $R\,I_\text{dyn}^{1/2}$ (area ∝ intensity) is drawn without the Ewald-sphere cut.
    - **Gaussian** : draws a 2-D Gaussian with $\sigma = R$. In the excitation-error and kinematical modes it is a section of a 3-D Gaussian. In dynamical mode its integral is proportional to the diffraction intensity on a linear scale.
- **Opacity** : spot opacity (0–100 %; 100 % is opaque). For **Gaussian**, this setting scales the intensity-dependent opacity only with the **Gray** colour scale.
- **Spot radius (R)** : virtual radius of the reciprocal-lattice point (nm⁻¹; 0.01–1, default 0.2).
- **Brightness**, **Color scale**, **Log scale** : shown only in **Gaussian** mode. **Brightness** scales the integrated intensity of the rendered Gaussian; **Color scale** is **Gray** (spots in the spot colours below), **Cold-warm**, **Spectrum** or **Fire**; **Log scale** displays intensities on a logarithmic scale (useful for patterns with large intensity contrast).
- **Spot color** : shown while the **Color scale** is **Gray** (the initial setting). **General spots**, **Extinct spots (screw or glide)** and **Extinct spots (lattice centring)** set the colours of allowed and forbidden reflections.
- **Color per crystal** : when checked, spots are drawn in the colour assigned to each crystal (also for a single crystal).

---

## Spot labels

The labels overlaid on the spots are selected from the [toolbar](index.md#toolbar). The units of $d$, $1/d$ and the excitation error follow the main window's length unit (Å or nm).

| Label | Content |
|-------|---------|
| **Index** | Miller indices $(hkl)$; four indices $(hkil)$ when the main window's **Options ▸ Use Miller-Bravais (hkil) index** is on and the crystal uses hexagonal axes (the Kikuchi-line, Debye-ring and 3-D labels follow the same setting) |
| **d** | interplanar spacing $d$ |
| **1/d** | reciprocal of the interplanar spacing $1/d$ |
| **Distance** | distance on the detector from the spot to the transmitted (direct) spot (mm). It also holds for a tilted detector and the X-ray precession camera. In Back Laue it is measured from the beam hole. Not shown when the transmitted beam misses the detector |
| **2θ** | scattering angle $2\theta$ |
| **χ** | azimuth angle $\chi$, measured from the upward (12 o'clock) direction, positive clockwise |
| **Excit. err.** | excitation error $S_g$ in dynamical mode, or the signed radial deviation from the Ewald sphere in the other modes |
| **Intens.** | relative intensity (%) in **Kinematical & exc. error** mode; in **Dynamical theory** mode the relative intensity (% of the strongest diffracted beam, 000 excluded) and the complex exit-surface amplitude. Nothing is shown for **Only excitation error** |

---

## See also

- [Diffraction simulator (overview)](index.md)
- [Diffraction spot information](index.md#diffraction-spot-information) — list of the per-reflection values from the dynamical calculation
- [Parallel-beam SAED calculation](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [X-ray diffraction simulation](5-x-ray-neutron-diffraction.md)
- [Precession electron diffraction (PED) simulation](2-ped-simulation.md)
- [Definition of the coordinate system](../appendix/a1-coordinate-system/1-orientation.md)
