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
| **Step** | Number of parallel-beam directions calculated at equal intervals around the precession cone (2–1080). The computation time is proportional to it | **Auto** |
| **Auto** | Sets **Step** from the precession angle and the thickness (on by default). Turn it off to enter a number yourself | On |
| **Compare steps** | Opens a window that compares the intensities calculated with different numbers of steps ([see below](#compare-steps)) | — |

### Number of steps {#precession-steps}

The larger the precession angle and the thicker the specimen, the more the intensity varies along the cone, and the more directions are needed. **Auto** uses 0.16 × precession angle (mrad) × thickness (nm), rounded up to a multiple of 36, with a minimum of 36 and a maximum of 1080. While the crystal is being rotated (by dragging, or by the automatic rotation of the main window), the pattern is drawn with 36 steps; when the rotation stops, it is drawn again with the automatic number.

The table shows how much the intensities differ from a calculation with at least four times as many steps as **Auto**: the sum of the absolute differences over all reflections except 000, divided by the total intensity (Si and GaAs, 200 kV, 240 diffracted waves, 0.5° from [001]).

| Precession angle | Thickness | 36 steps | 72 steps | Auto |
|---|---|---:|---:|---:|
| 17.5 mrad | 20 nm | 0.05–0.13 % | 0.01–0.04 % | 0.01–0.04 % (72) |
| 17.5 mrad | 50 nm | 6.9–11.0 % | 0.30–0.68 % | 0.02–0.05 % (144) |
| 17.5 mrad | 100 nm | 20–26 % | 8.4–11.5 % | 0.04–0.08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2.6–5.7 % | 0.03–0.05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0.04–0.09 % (432) |

This difference comes only from the number of steps. Weak reflections and reflections of higher-order Laue zones can differ more, so check the reflections you use with **Compare steps**.

### Comparison of precession steps {#compare-steps}

The window calculates once with the number in **Maximum steps** and lists the intensity of each reflection obtained with 1/4, 1/2 and all of the steps, together with the differences from the maximum (ΔI, %). **Total difference** is the quantity defined above. Even if the difference at 1/2 is small, raise **Maximum steps** once more and check that the reflections you use do not change. The crystal, orientation, precession angle, thickness and number of diffracted waves are taken from the Diffraction simulator, whose pattern does not change. The table can be saved as a CSV file or copied to the clipboard.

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
