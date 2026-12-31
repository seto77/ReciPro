# CBED Simulation

**CBED (Convergent-Beam Electron Diffraction) simulation** computes and displays convergent-beam diffraction patterns using the Bloch wave (Bethe) method. CBED patterns show diffraction disks instead of spots and contain rich information about crystal symmetry, thickness, and structure.

> This settings window opens when you select **Optics** = **Convergence (electron)** in the [Diffraction Simulator](index.md). Closing it with its × button switches **Optics** back to **Parallel beam**. The computed disks can be saved or copied with **File > Save CBED disks** / **Copy CBED disks** of the main window.

GUI conditions: Wave source = Electron · Optics = Convergence (electron) · Intensity calculation = Dynamical theory (automatic)

![CBED Simulation](../../assets/cap-en-auto/FormDiffractionSimulatorCBED.png)

---

## Input parameters

![Input parameters](../../assets/cap-en-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

While this window is open, the **Bloch wave settings** and **Appearance** panels of the main window are disabled; the number of waves and the thicknesses are taken from here.

| Parameter | Description | Default / Typical |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: standard pattern where each disk corresponds to one reflection, with the transmitted disk (000) at the center. **LACBED** (Large-Angle CBED): bright-field LACBED showing only the transmitted (000) disk. The neighbouring disks are not added, so a semi-angle larger than the Bragg angles can be used (the mode does not change the semi-angle itself). Useful for observing higher-order Laue zone (HOLZ) lines and symmetry | CBED |
| **Conv. semi-angle α (mrad)** | Half-angle of the convergent beam cone (0–2000 mrad). Determines the size of each diffraction disk (its angular diameter is $2\alpha$; its diameter in reciprocal space is $2\sin\alpha/\lambda$) | default 6 mrad; typically 5–30 mrad |
| **Disk resolution (mrad/px)** | Angular step within each disk. The disk is sampled on an $N\times N$ grid with $N = \lceil 2\alpha / \text{resolution} \rceil$ ($N \ge 2$), and each point inside the circle (incident-beam direction) needs one Bloch-wave calculation. Their number is shown as **Total pixels**. Halving the step takes about four times as long | default 0.1 mrad/px |
| **Diffracted waves** | Requested number of beams to include in the Bloch wave calculation at each incident beam direction (1–2048). Increasing the beam count can improve accuracy, but the cost of the eigenvalue problem grows as $O(N^3)$ | default 64; typically 100–500 |
| **Weak-beam correction** | Includes the effect of the weak diffracted beams that the conventional calculation leaves out, and of HOLZ reflections up to 60 nm⁻¹ (for research). **Diffracted waves** then becomes the base number of beams (default 300). For Si at 100 and 200 kV, the largest error of the disk intensities (incident intensity = 1) fell from 0.05–0.15 with 64 conventional beams to about 0.0003, and the time was 4.5 to about 40 times longer. If non-local absorption is on or the memory is not enough, the conventional calculation is used, as shown in the status bar | off |
| **Thickness from / to / with step of** | Start, end, and step values of the sample thickness (nm, each 1–1000). Multiple thicknesses are computed together | default 20 to 200 nm, step 20 nm |
| **Solver** | Calculation engine: **Auto**, **Eigenproblem** (diagonalization) or **Matrix exponential**. **Auto** uses the matrix-exponential method when the native library is available, otherwise the eigenproblem. It also switches to the eigenproblem when the thicknesses are not equally spaced. **Eigenproblem** and **Matrix exponential** are hidden when the native library is unavailable | Auto |
| **Threads** | Number of parallel threads (1–128). Disabled for **Auto**; selecting a solver sets it to the number of logical processors | — |
| **Draw guide circles** | When checked, draws yellow circles indicating the boundary of each diffraction disk on the main pattern (in LACBED, a circle for 000 and crosses for the other reflections) | on |

---

## Run / Stop

- **Simulate** : starts the CBED simulation with the current input parameters.
- **Stop** : cancels the running calculation. The result of the last completed calculation stays displayed (also when a calculation fails).

---

## Output parameters

![Output parameters](../../assets/cap-en-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Once the calculation completes, the output parameters become available. All of them change only the display without recomputing.

| Parameter | Description |
|-----------|-------------|
| **Thickness** | Selects the sample thickness to display with a slider, among the thicknesses of the last completed calculation. Changing the input thickness boxes has no effect until you recalculate |
| **Adjust brightness** | **for all disks**: one brightness scale, normalized to the maximum over all disks. **for individual disks**: every disk is normalized to its own maximum (γ is reset to 0 and disabled) |
| **Brightness (Max / Min)** | Upper and lower limits of the displayed intensity, as fractions of the maximum (the slider position is applied to the 4th power). Adjust when you want to emphasize weak features |
| **Gamma (enhance outer disks)** | Multiplies each pixel by $\exp(\gamma\,r)$, where $r$ is its distance from the pattern centre, to make the dark outer high-angle disks easier to see relative to the central transmitted disk. Active only with **for all disks** |
| **Gradient** | Selects the intensity gradation from **Positive** / **Negative** (black-white inverted) |
| **Color** | Color map used for display: **Gray**, **Cold-warm**, **Spectrum** or **Fire** |

---

## Physical background

In CBED, the convergent beam is treated as many plane waves with different directions. For each direction, the diffraction intensities are calculated with the Bloch wave method and placed at the corresponding position in the disks. HOLZ (higher-order Laue zone) lines appear as fine dark/bright lines within the disks. For zone-axis incidence they are sensitive to the crystal periodicity along the incident beam and are useful for three-dimensional structure analysis.

Where disks overlap, their intensities are added incoherently; interference between them is not calculated.

For the theoretical details, see [CBED calculation](../appendix/a3-bloch-wave/cbed.md).

---

## See also

- [Diffraction simulator (overview)](index.md)
- [SAED simulation](1-saed-simulation.md)
- [PED simulation](2-ped-simulation.md)
- [CBED calculation](../appendix/a3-bloch-wave/cbed.md)
