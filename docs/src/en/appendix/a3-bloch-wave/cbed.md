# CBED Calculation

CBED (convergent-beam electron diffraction) treats each point inside the probe-forming (condenser) aperture as a **partial incident plane wave**, performs the [dynamical calculation](calculation.md) for each incident direction, and places the resulting intensities at the corresponding positions in the diffraction disks.

---

## Convergent-Beam Representation

At the entrance surface, the convergent probe can be written as a sum of plane waves using the probe position $\mathbf R_0$, lens phase $\chi(\mathbf K)$, and aperture function $A(\mathbf K)$:

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

Here $\mathbf K$ is the component of the incident wavevector parallel to the specimen surface. For an ideal circular probe-forming aperture with convergence semi-angle $\alpha$ and electron wavelength $\lambda$,

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

A representative lens phase, using defocus $\Delta f$ and spherical aberration $C_s$, is

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

Of these, ReciPro's CBED simulation uses only the convergence semi-angle; aberrations are not included.

---

## Dynamical Calculation for Each Direction

Each $\mathbf K$ inside the aperture is treated as one parallel incident beam:

1. Determine the refracted reference wavevector $\mathbf k_0(\mathbf K)$ from $\mathbf K$ and the specimen surface normal.
2. Select the reflected beams using the ranking quantity $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$.
3. Build the structure matrix $\mathbf A$ and calculate the transmission coefficients $T_{\mathbf g}(t;\mathbf K)$ at thickness $t$.

---

## Diffraction-Disk Assembly

Placing the exit waves from all $\mathbf K$ directions into the diffraction plane gives the intensity inside the transmitted disk and the diffracted disks. If $\mathbf Q$ is the diffraction-plane coordinate, position-averaged CBED or low-coherence conditions can be approximated as an incoherent intensity sum:

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

ReciPro also adds intensities where disks overlap; interference between disks is not calculated. LACBED mode outputs only the transmitted (000) disk and excludes contributions from overlapping neighbouring disks.

---

## What CBED Shows

- Changing the thickness changes disk-interior oscillations, HOLZ lines, and Kossel–Möllenstedt fringes.
- Changing the incident orientation changes which reflections are strongly excited.
- Increasing the convergence angle broadens the disks and can reveal overlap and higher-order Laue-zone information.

---

## Practical Parameters

- **Beam count**: Strong zone-axis conditions and HOLZ-line detail require many reflected beams. Check how the disk interiors change as the maximum Bloch-wave count is increased.
- **Angular sampling**: If the $\mathbf K$ sampling inside the aperture is too coarse, the disk intensity becomes granular. Larger convergence angles require finer sampling.

## See also

- [Dynamical calculation (common core)](calculation.md)
- [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md)
- [7.3. CBED simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
