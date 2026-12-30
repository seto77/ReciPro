# Precession Electron Diffraction (PED) Simulation

**PED (Precession Electron Diffraction)** simulation calculates electron diffraction patterns obtained by precessing the incident beam in a cone around the optic axis.

> For the operations common to all modes, such as drawing and saving, see the [overview page](index.md).

GUI conditions: **Wave source = Electron, Optics = Precession (electron), Intensity calculation = Dynamical theory (automatic)**

![Diffraction simulator in PED mode](../../assets/cap-en-auto/FormDiffractionSimulator-ped.png)

---

## Overview

In PED the electron beam is precessed in a cone around the optic axis, and the diffraction intensities are averaged over the beam directions on the precession cone. Averaging can reduce dynamical effects but does not remove them: the intensities still depend on thickness and are not kinematical intensities.

---

## Wave source {#wavelength-setup}

![Wave source](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Select **Electron** as the **Wave source** and enter the energy or wavelength (same as in [SAED](1-saed-simulation.md#wave-length)).

---

## Optics {#incident-beam}

![Optics](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

In **Optics** (the incident-beam geometry), select **Precession (electron)**. **Intensity calculation** is then fixed to **Dynamical theory**, and the Bloch-wave settings panel and the precession settings panel appear.

---

## Precession settings

![Precession parameters](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Parameter | Description | Recommended |
|-----------|-------------|-------------|
| **Prec. angle** | Half-apex angle of the precession cone (mrad; 0.1–500, default 50). The default of 50 mrad lies above the recommended range; enter the angle of your experiment | 10–40 mrad |
| **Step** | Number of parallel-beam directions sampled on the precession cone (2–1080, default 36). The computation time grows linearly with it. Thick specimens need more directions: in tests on Si and GaAs (200 kV, precession angle 17.5 mrad), going from 32 to 64 directions changed the intensities by less than 0.05 % at 20 nm but by 7–8 % at 100 nm (relative L2 difference) | 36–72 |

---

## Intensity calculation and Bloch-wave settings

The diffraction intensities for each beam direction are computed by the Bloch-wave method, and averaging the intensities of each reflection over all directions yields the PED pattern.

![Bloch-wave parameters](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parameter | Description | Recommended |
|-----------|-------------|-------------|
| **Diffracted waves** | Requested number of diffracted beams at each incident direction (8–1000, default 240). Ties at the cutoff can increase the actual count. The cost of the eigenvalue calculation grows as $O(N^3)$ | Start from the default and check by raising it |
| **Thickness** | Specimen thickness used in the dynamical calculation (nm; 0.01–10000, default 50) | — |

For details of the dynamical calculation, see [Dynamical calculation (Bloch-wave method)](../appendix/a3-bloch-wave/calculation.md).

---

## Spot appearance

![Appearance](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

The items are the same as in [Spot appearance of SAED](1-saed-simulation.md#spot-appearance) for **Dynamical theory**, with the intensities averaged over all beam directions.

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
