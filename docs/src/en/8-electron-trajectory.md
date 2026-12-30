# Electron Trajectory

**Trajectory Simulator (Monte Carlo method)** computes the trajectories of electrons that undergo elastic and inelastic scattering inside a sample by the **Monte-Carlo method**. For the backscattered electrons (BSE), it gives the distributions of direction, energy at escape, penetration depth and lateral spread.

The [12. EBSD simulation](12-ebsd-simulation.md) uses the same Monte-Carlo engine but runs it with its own settings; the results of this window are not passed to it.

![Electron Trajectory](../assets/cap-en-auto/FormTrajectory.png)

The window has three columns: the **3-D trajectory view** on the left, **Statistics** and the **BSE direction distribution** stereonet in the middle, and three **histograms** on the right. The sample composition and density come from the crystal selected in the main window.

---

## Keyboard & mouse shortcuts

The 3-D view uses ReciPro's standard [view navigation](21-shortcuts.md), but **panning is disabled**.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag | Rotate the model |
| Right-drag up/down, or Mouse wheel | Zoom |
| <kbd>CTRL</kbd> + Right double-click | Toggle orthographic / perspective projection |

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Calculation conditions

- **Simulate trajectories** : starts the Monte-Carlo run. The status bar reports the elapsed times of the trajectory calculation, the graph drawing and the 3-D rendering.
- **Number of trajectories** (100–1,000,000, default 100,000) : how many incident electrons to track. More electrons reduce the statistical noise of the distributions, at a run time that grows linearly.
- **Sample tilt** (°, −90 to 0, default 0) : tilt of the sample surface about the *X* axis. Leave it at 0 for normal incidence; use **−70°** to reproduce the geometry of the [EBSD simulator](12-ebsd-simulation.md), where the large tilt raises the backscatter yield.
- **Energy** (keV) / **Wavelength** / **Unit** : the incident electron kinetic energy and the corresponding relativistic wavelength; changing one updates the other. During tracking, the elastic and inelastic scattering parameters are evaluated at the electron's current energy.

Changing **Sample tilt** or **Energy** after a run does not change the result shown until **Simulate trajectories** is pressed again.

An electron is tracked until it leaves the sample or its energy falls to **2 keV** (fixed threshold). Electrons that leave with more than 2 keV are counted as backscattered electrons; the average BSE energy, the stereonet and the histograms are computed from these electrons only.

The scattering models are not user-selectable: the elastic cross sections come from the NIST Mott table (screened Rutherford outside its range), and the stopping power from the relativistic Bethe formula with the Joy–Luo correction. See [Attenuation & transport](appendix/a2-beam-interaction/attenuation-transport.md) for the formulas and their ranges.

### 3-D trajectory view

Trajectories of backscattered electrons are drawn in **red**, those of electrons whose tracking ends inside the sample in **blue**; the colour fades toward white/transparent in 16 steps as the electron loses energy. The path after escaping is a short **orange** segment whose length is proportional to the escape energy. The concentric guide circles are labelled in nm (or µm), and **+X**, **+Y**, **+Z (=beam)** mark the axes.

- **From Z-axis (=beam direction)** / **From X-axis (rotation axis)** / **From the surface normal** : snap the view to the standard directions.
- **Number of trajectories to draw** (1–100,000, default 500) : the maximum number of trajectories shown. Large numbers are slow and hard to read. The first ones in calculation order are taken, counting only backscattered electrons when trajectories ending inside the sample are hidden.
- **Draw axes** / **Draw guide circles** : the axis arrows and the distance scale.
- **Draw trajectories that end in the sample** : also draw the electrons whose energy falls to 2 keV or below inside the sample.
- **Draw the path after escaping** : continue drawing a backscattered electron's path after it has left the surface.

---

## Statistics

![Statistics](../assets/cap-en-auto/FormTrajectory.panel2.groupBoxStatistics.png)

The cross section, elastic mean free path and stopping power are model values at the incident energy of the last calculation. The cross section and the stopping power carry the name of the model used in brackets.

- **Elastic cross-section (σ_E)** (nm²) — total elastic cross section per atom.
- **Elastic mean free path (λ)** (nm) — average distance between elastic scattering events.
- **Stopping power (dE/ds)** (eV/nm, negative) — change in electron energy per unit path length.
- **Backscattered electron coefficient, η** (%) — the fraction of incident electrons that escape through the entrance surface with an energy above 2 keV. BSE imaging contrast is built on this quantity.
- **Average BSE energy** (keV) — mean energy of the backscattered electrons at the moment they escape. Shown as “-” when no electron is backscattered.

---

## BSE direction distribution

![BSE direction distribution](../assets/cap-en-auto/FormTrajectory.panel2.groupBoxDirectionDistribution.png)

Angular distribution of the backscattered electrons, drawn on a stereonet whose centre is the surface-normal direction.

- **Frequency** / **Average energy** / **Energy standard deviation** : the quantity mapped to colour — the number of electrons in each bin divided by its projected area, their mean energy, or the spread of that energy.
- **Draw axes** : overlay the +X / ±Y / ±Z directions.
- **Min** / **Max**, **Resolution**, **Color** : the colour-scale limits, the angular resolution of the projection (degrees), and the colour map.

---

## Histograms

![Histograms](../assets/cap-en-auto/FormTrajectory.flowLayoutPanelProfiles.png)

Three distributions of the backscattered electrons. Each bin holds the fraction of all backscattered electrons that fall into it (the values sum to 1; they are not divided by the bin width).

### BSE energy distribution at escape

Histogram of the **energy the backscattered electrons still carry when they leave the sample** (keV) — not their energy loss.

### Maximum BSE surface-parallel distance

Histogram of the maximum **lateral** distance (nm) of each backscattered electron from its entry point, measured along the sample surface. It shows the lateral spread of the electrons, which affects the spatial resolution of BSE imaging and EBSD.

### Maximum BSE penetration depth

Histogram of the greatest depth **perpendicular to the surface** (nm) each backscattered electron reached before escaping.

---

## See also

- [EBSD simulation](12-ebsd-simulation.md)
- [EBSD calculation](appendix/a3-bloch-wave/ebsd.md)
- [Attenuation & transport](appendix/a2-beam-interaction/attenuation-transport.md)
- [Dynamical diffraction (Bloch-wave)](appendix/a3-bloch-wave/index.md)
- [HRTEM/STEM simulator](9-hrtem-stem-simulator/index.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
