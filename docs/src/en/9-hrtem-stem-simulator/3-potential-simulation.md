# Potential Simulation

**Potential simulation** calculates and displays the 2D distribution of the projected crystal potential.

![Potential mode of the simulator](../../assets/cap-en-auto/FormImageSimulator-potential.png)

> For the controls on the left (result display and brightness), see the [overview page](index.md#display-settings).

---

## Overview

Because this mode includes neither lens aberrations, detector effects nor thickness-dependent dynamical effects, it is well suited to inspecting the crystal structure itself.

> In potential mode the specimen-thickness, intensity-normalisation and **Single/serial mode** panels are not shown.

---

## TEM conditions

![TEM conditions](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **Acc. voltage** : accelerating voltage (kV). It sets the electron wavelength and is used to compute the Fourier coefficients $U_g$ of the potential.

> **Defocus, Cs, Cc, β, ΔV and the CTF are inactive in potential mode** and appear greyed out.

---

## Potential options

![Potential options](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

Selects which potential to display and how to display it.

### Target potential

| Type | Description |
|------|-------------|
| **$U_g$ — elastic scattering potential** | The (electrostatic) crystal potential responsible for elastic scattering. Represents scattering strength |
| **$U'_g$ — absorption potential** | The imaginary (absorption) potential arising from thermal diffuse scattering (TDS). Represents loss from the elastic channel |

$U_g$ and $U'_g$ can be shown at the same time (one pane is added for each one that is ticked).

### Display method

| Mode | Options |
|------|---------|
| **Magnitude and phase** | **Both** / **Magnitude only** / **Phase only** (the phase is rendered with a colour wheel, and a phase scale is shown below) |
| **Real and imaginary part** | **Both** / **Real only** / **Imaginary only** |

---

## Image property

![Image property](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Size (W×H)** : pixel dimensions of the generated image (default 512×512).
- **Resolution** : sampling resolution (pm/px).

---

## Diffracted waves

![Diffracted waves](../../assets/cap-en-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Number of diffracted beams used in the Fourier synthesis of the potential (default 80). Larger values include higher spatial frequencies and reproduce finer detail of the potential.

---

## Image adjustment (left side)

Brightness (Min / Max), colour scale and the unit-cell grid overlay are set on the left in **Adjust** and **Display** (see the [overview page](index.md#display-settings)).

---

## See also

- [HRTEM/STEM simulator (overview)](index.md)
- [HRTEM simulation](1-hrtem-simulation.md)
- [STEM simulation](2-stem-simulation.md)
