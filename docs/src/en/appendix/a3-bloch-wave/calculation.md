# Dynamical calculation (common core)

This page describes the **Bloch-wave (Bethe) dynamical-scattering core** shared by ReciPro's diffraction and imaging simulators. The method-specific protocols are described here:

- [Parallel-beam SAED](#parallel-beam-saed)
- [HRTEM image formation](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

For the underlying theory, see [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md).

---

## Constants

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : relativistic correction factor; $E$ : accelerating voltage; $m_0$, $m$ : rest and relativistic electron mass.
- $\Omega$ : unit-cell volume.
- $k_{vac}$ : wavenumber of the electron in vacuum.

---

## Crystal potential for elastic scattering

We use the phase convention of Appendix A2. For row $\mathbf g$ and column $\mathbf h$, the expressions below use $\mathbf g-\mathbf h$. With $o_k$ the occupancy of atom $k$ at $\mathbf r_k$, the Fourier coefficient of the elastic crystal potential is

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

where the default **atomic scattering factor** for neutral atoms is the Kirkland model. With $q_K=|\mathbf g|=2s$ and element-specific coefficients $a_i,b_i,c_i,d_i$, it is

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

The Kirkland coefficients use $q_K$ in Å⁻¹ and give $f_k$ in Å. The five-Gaussian Peng approximation (the finite part for ions) is

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

and $T_k$ is the **Debye–Waller (temperature) factor**. For an isotropic temperature factor $M_k$,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

and for an anisotropic atomic displacement tensor $\mathbf U$,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

with the quadratic form

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

The Cartesian components of $\mathbf g$ are obtained from the reciprocal basis vectors and the Miller indices:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    The $U_{\mathbf g}$ and $V_{\mathbf g}$ values shown in the diffraction simulator's **Spot details** table are the raw values *before* the relativistic factor $\gamma$ is applied.

---

## Absorptive potential (thermal diffuse scattering)

The imaginary (absorption) potential that accounts for thermal diffuse scattering (TDS) is

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

with the **absorptive scattering factor**, an integral that convolves the elastic scattering factor $f_e$ over the Ewald sphere:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Here $\mathbf K$ is the *scattered* wave vector, running over the sphere $|\mathbf K| = k_{vac}$ with solid-angle element $\mathrm d\Omega$. In terms of the scattering vector $\mathbf K-\mathbf k_{vac}$, the two arguments are $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ and $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$. ReciPro evaluates the integral numerically by Gauss–Legendre quadrature. For the TDS collected by an annular STEM detector, or the backscattered TDS in EBSD, the **same integrand** is integrated over the detector's angular range (an annulus or the backward hemisphere) instead.

!!! note "Atoms with anisotropic displacement parameters"
    The absorption in the eigenvalue problem uses the local form of the integral above, in which $\mathbf g$ and $\mathbf h$ are replaced by $\pm\mathbf G/2$ with $\mathbf G=\mathbf g-\mathbf h$, so that it depends only on $\mathbf G$. For atoms with an anisotropic displacement tensor $\mathbf U_k$, the parallel-beam (SAED), HRTEM, precession (PED), CBED and STEM calculations use the tensor for every scattering vector instead of the scalar $M_k$. The contribution of atom $k$, including its Debye–Waller factor, is

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    The value depends on the beam direction as well as on $\mathbf G$.

    - **PED** : calculated for every beam direction. The $U'_g$ listed for the averaged reflections is the value at the precession axis.
    - **CBED** and the STEM method **Per direction** : calculated for beam directions 8 mrad apart and interpolated between them. In tests, the difference from a direction-by-direction calculation was below 0.001 % for the CBED reflection intensities (relative RMS) and below 0.0001 % for STEM images. The $U'_g$ in **Spot details** for CBED is the value at the disk center.
    - Detector kernels of the STEM method **Per direction** : the kernel of the annular TDS signal also uses the tensor. In the EDX ionization kernel, the displacements enter only through the Debye–Waller factor of $\mathbf G$, so the scalar along $\mathbf G$ is exact there.
    - The STEM method **Shared matrix** : does not use this absorptive potential, and always uses the displacement tensors (see [STEM calculation](stem.md#shared-matrix)).

    When **Options ▸ Use the full displacement tensor for absorption** is off, the scalar $M_k$ along $\mathbf G$ is used in the whole integral (and in the detector kernel of the STEM method **Per direction**). That form is not the variance of a thermally displaced potential, so the absorption matrix can have unphysical negative eigenvalues for strongly anisotropic atoms. The option does not change EBSD, ALCHEMI and Kikuchi lines, the STEM method **Shared matrix**, the EDX ionization kernel, or the $U'_g$ in the kinematical **Spot details**. The EDX maps of **Per direction** do change, through the propagation of the probe.

The elastic factor $f_{e,k}$ in the integrand is:

- **Neutral atoms with $Z = 1\text{–}86$** : for $0 \le s \le 6$ Å⁻¹, the first-principles $f_e$ of **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); see the [scattering-factor page](../a2-beam-interaction/scattering-factor.md)); beyond $s = 6$ Å⁻¹, the **Mott–Bethe relation** evaluated directly with the Waasmaier–Kirfel X-ray factor $f_0(s)$. The step at the boundary is 0.005–0.041 % for Si, Fe and Au.
- **$Z = 87\text{–}98$** : at low $s$, the **Peng 5-Gaussian fit**, blended smoothly into the Mott–Bethe relation between $1.5$ and $2.5$ Å⁻¹.
- **Atoms assigned as ions** : the neutral-atom factor, even when **Options ▸ Use ionic scattering factors** in the main window is on. That option changes only the elastic coefficients $U_g$. The large angles that dominate the integral see the nuclear charge, not the ionic charge.

The Mott–Bethe relation is used at high $s$ because a Gaussian sum decays much faster than the true $f_e$ (which falls as $1/s^2$) beyond $s \gtrsim 2$ Å⁻¹. In backscattering, $s$ is of order $k_{vac}$ (about 40 Å⁻¹ at 200 kV), and a Gaussian sum alone would underestimate the scattering factor by many orders of magnitude.

!!! note "How much the Mott–Bethe tail matters"
    The part beyond $s = 6$ Å⁻¹ contributes 1.3–4.7 % of $f'(0)$ (Si, Fe and Au; 20 kV and 80–300 kV). Replacing the model of the scattering factor there changes $f'$ by only 0.04–0.43 % of $f'(0)$. The Temari tables are computed values published without a certified error bound.

The $U^{C}$ and $U'$ coefficients are the entries of the structure matrix $\mathbf A$ in [Appendix A3](index.md).

---

## From the eigensolution to the diffracted intensity

Diagonalising the structure matrix (see [Appendix A3](index.md)) gives the eigenvalues $\lambda^{(j)}$ and the Bloch-wave amplitudes $C_{\mathbf g}^{(j)}$. The wave amplitudes on the exit surface — the **transmission coefficients** $T_{\mathbf g}$ — at specimen thickness $t$ are

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

or, component by component,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : the weighting (excitation) coefficients of each Bloch wave, fixed by the boundary condition at the entrance surface.
- $t$ : specimen thickness.

The diffracted intensity of beam $\mathbf g$ is then

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Parallel-Beam SAED Calculation { #parallel-beam-saed }

Ordinary SAED (selected-area electron diffraction) is treated as **parallel-beam diffraction** with a single incident direction and is calculated as follows.

1. Use the crystal orientation, accelerating voltage, wavelength, camera length, and detector geometry to define the vacuum incident wavevector $\mathbf k_{vac}$ and the detector plane.
2. Apply the refraction correction from the mean inner potential $U_0$ and obtain the crystal reference wavevector $\mathbf k_0$.
3. Enumerate candidate reciprocal-lattice vectors $\mathbf g$ and evaluate their distance from the Ewald sphere through quantities such as $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ and the excitation error $S_g$.
4. Calculate the intensity of each reflection using the selected intensity mode (see [7.1. SAED simulation](../../7-diffraction-simulator/1-saed-simulation.md#intensity-calculation)). **Dynamical theory** uses $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ from the Bloch-wave core on this page.
5. Project the direction of $\mathbf k_0+\mathbf g$ onto the detector plane and draw it as a diffraction spot.

For PED, this calculation is repeated for every beam direction of the precession and the intensities are integrated.

---

## Mean inner potential and refraction

When the electron enters the crystal from vacuum, the mean inner potential $U_0$ slightly changes its wavenumber. The component parallel to the surface is fixed by the boundary condition, so the vacuum wavevector $\mathbf k_{vac}$ and the crystal reference wavevector $\mathbf k_0$ can be written as

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

where $x$ is the correction along the surface normal. It is obtained from

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

This $\mathbf k_0$ is used for $P_g$, $Q_g$, the excitation errors, and the structure matrix $\mathbf A$ in the [overview page](index.md). The absorptive potential also has a $\mathbf g=\mathbf 0$ component, $U'_0$, which acts as a common mean attenuation for waves propagating through the crystal.

---

## Beam Selection

The finite beam set $\{\mathbf g\}$ of the Bloch-wave calculation is chosen in increasing order of

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

which favours short reciprocal-lattice vectors that are also close to the Ewald sphere. STEM simulations select the beams differently ([9.2. STEM simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

The candidates are at most about $8N$ reflections that pass a closeness test to the Ewald sphere, collected outward from the origin. $N$ is the requested number of beams, including the incident beam. By default, beams whose scores are tied within a tolerance at the selection boundary are included together, so the number can exceed $N$. Raising $N$ does not relax the closeness test, so comparing different $N$ does not show the effect of that test. Describing the same crystal with a different cell (for example an F cell as P1) can change the set of beams. STEM uses a different rule; see [9.2. STEM simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Strong zone-axis conditions and CBED patterns with HOLZ-line detail can require several hundred beams, while off-zone conditions may converge with fewer beams.

---

## Solver Choice

The transmission coefficients are obtained with one of two methods, which solve the same Bethe equation.

| Method | Feature | Used for |
|--------|---------|----------|
| Eigenvalue method | Diagonalises the structure matrix $\mathbf A$ and obtains the eigenvalues $\lambda^{(j)}$ and eigenvectors $C_{\mathbf g}^{(j)}$. Thickness dependence is then evaluated through $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI, and EBSD; STEM with **Per direction**; CBED with **Solver** set to **Eigenproblem** |
| Matrix-exponential method | Directly evaluates the scattering matrix $\exp(2\pi i\mathbf A t)$. | CBED with **Solver** set to **Auto** (the default) or **Matrix exponential** |

**Auto** in CBED switches to the eigenvalue method in some conditions (see [7.3. CBED simulation](../../7-diffraction-simulator/3-cbed-simulation.md)). STEM with **Shared matrix** (the default) uses neither method: the waves pass through the layers of atoms one after another (see [Calculation methods](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Convergence Checks

To check that the beam set is large enough, look at the relative change when the beam count is increased from $N-\Delta N$ to $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

For STEM, compare the image intensity for each detector-angle range; for CBED, the disk interiors and HOLZ lines; for EBSD, the Kikuchi-band widths and background in the master pattern.

---

## See also

- [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md)
- [7.1. SAED simulation](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Diffraction simulator](../../7-diffraction-simulator/index.md)
