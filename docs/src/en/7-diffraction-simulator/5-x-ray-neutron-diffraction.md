# X-ray / Neutron Diffraction Simulation

**X-ray / neutron diffraction simulation** computes single-crystal X-ray and neutron diffraction patterns. It is one of the main modes of the [diffraction simulator](index.md).

> For the operations common to all modes, such as drawing and saving, see the [overview page](index.md).

GUI conditions: Wave source = X-ray / Neutron · Optics = Parallel beam / Precession (X-ray, ZOLZ) / Back Laue (X-ray) · Intensity calculation = Only excitation error / Kinematical & exc. error

![Diffraction simulator in X-ray / neutron mode](../../assets/cap-en-auto/FormDiffractionSimulator-xray.png)

---

## Overview

X-rays commonly used for diffraction have longer wavelengths than electrons in a typical transmission electron microscope. The Ewald sphere is therefore more strongly curved, and fewer reciprocal-lattice points generally satisfy the diffraction condition simultaneously. Kinematical theory can approximate the intensities when multiple scattering is weak. ReciPro supports dynamical diffraction calculations for electrons only.

---

## Wave source {#wave-length}

![Wave source](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Select **X-ray** as the **Wave source**. X-rays can be specified in two ways: characteristic X-rays and synchrotron radiation.

### Characteristic X-rays

Choosing an **element** and a **transition** fixes the characteristic X-ray wavelength. The transition is specified in Siegbahn notation (Kα₁ / Kα₂ / Kβ, etc.). Kα₁ wavelengths of representative elements:

| Element | Line | Wavelength (Å) | Energy (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Synchrotron radiation

Set **Element** to **0: Custom** and enter the energy (keV) or wavelength (Å) directly. Any wavelength can be used.

---

## Optics {#incident-beam-mode}

![Optics](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Three modes are available for X-rays.

### Parallel beam {#parallel}

A plane wave is incident on the crystal.

### Precession (X-ray, ZOLZ) — precession camera {#precession-x-ray--precession-camera}

Simulates an X-ray precession photograph, which records only the zero-order Laue-zone (ZOLZ) layer of the reciprocal lattice. Debye rings are drawn as circles of radius $2L_2\sin\theta$ ($L_2$ = camera length 2), the same as the 2θ scale circles.

### Back Laue (X-ray) — back-reflection Laue {#back-laue-back-reflection-laue}

Simulates a back-reflection Laue pattern with white (polychromatic) X-rays. The energy / wavelength boxes and the element selector of the **Wave source** control are hidden and **Flat white** is shown instead. The spots are projected onto a flat detector **perpendicular to the beam** at the camera length on the source side. The detector tilt **Tau / Phi** of [Detector geometry](index.md#detector-geometry) is not used.

- The white spectrum is cut at **50 keV**: reflections are collected down to $d = \lambda(50\ \text{keV})/2$, and no spectral weighting is applied.
- Harmonics $n\mathbf{g}$ lying on the same line through the origin fall on the same spot; their $\lvert F\rvert^2$ are summed and normalised to the strongest spot.
- **Anomalous dispersion (f', f'')** is disabled (the energy is not single-valued), and **Spot radius** has no unit in this mode.
- 2θ (mouse position, spot labels and the 2θ scale) is the scattering angle: 180° at the beam hole in the centre, decreasing outward.
- With more than one crystal (or with **Color per crystal** on) the spots of each crystal take that crystal's colour.

---

## Intensity calculation

![Intensity](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

The following descriptions apply to parallel-beam and precession X-ray diffraction. In Back Laue mode both settings use the squared modulus of the structure factor and sum the intensities of overlapping harmonics.

### Only excitation error

Spot size or brightness depends on the radial distance from the Ewald sphere for a parallel beam, or the distance from the zero-order Laue-zone plane for precession. The cutoff and the options that appear only in this mode (forbidden reflections and so on) are the same as in [SAED](1-saed-simulation.md#only-excitation-error).

### Kinematical & exc. error

In addition to the excitation error, the squared modulus of the structure factor $\lvert F_{hkl} \rvert^2$ is folded into the intensity. The Lorentz and polarization factors are not included.

- **Anomalous dispersion (f', f'')** (X-ray only, default on) : adds the anomalous-dispersion corrections f′ and f″ at the current X-ray energy to the atomic scattering factors, including those used for Debye rings. In a non-centrosymmetric crystal this can break Friedel's law and give different intensities for $hkl$ and $\bar h\bar k\bar l$ (a Bijvoet pair). See [Structure factor](../appendix/a2-beam-interaction/structure-factor.md).

---

## Spot appearance

![Appearance](../../assets/cap-en-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

The items are the same as in [Spot appearance of SAED](1-saed-simulation.md#spot-appearance).

---

## Debye rings (polycrystalline)

Enable **Debye rings** on the toolbar to display the Debye rings of a polycrystalline specimen. The settings are on the Debye rings tab of the [Drawing overlay tabs](index.md#drawing-overlay-tabs).

---

## Neutron diffraction

Selecting **Neutron** in **Wave source** computes a neutron diffraction pattern.
Enter the energy (meV) or wavelength (Å or nm, switchable; default Å). **Optics** can only be **Parallel beam**, and the intensity calculation is **Only excitation error** or **Kinematical & exc. error**. The kinematical intensity uses the neutron scattering length instead of the atomic scattering factor.

---

## Differences between X-ray and electron diffraction

| Feature | X-ray diffraction | Electron diffraction |
|---------|-------------------|----------------------|
| Wavelength | Long (0.5–2.5 Å) | Short (0.02–0.04 Å) |
| Ewald sphere curvature | Large | Small (nearly flat) |
| Simultaneous reflections | Few | Many |
| Scattering factor | Atomic scattering factor $f(s)$ | Electron scattering factor $f_e(s)$ |
| Dynamical effects | Usually small | Large |
| Extinction rules | Obeyed in kinematical calculations. Multiple diffraction can produce forbidden reflections in experiments | May be violated by multiple scattering |

---

## Common operations

The detector geometry is set in the window below (see [Detector geometry](index.md#detector-geometry)).

![Detector geometry settings](../../assets/cap-en-auto/FormDiffractionSimulatorGeometry.png)

---

## See also

- [Diffraction simulator (overview)](index.md)
- [SAED simulation](1-saed-simulation.md)
- [Precession electron diffraction (PED) simulation](2-ped-simulation.md)
- [Convergent-beam electron diffraction (CBED) simulation](3-cbed-simulation.md)
- [Coordinate system — crystal orientation](../appendix/a1-coordinate-system/1-orientation.md)
