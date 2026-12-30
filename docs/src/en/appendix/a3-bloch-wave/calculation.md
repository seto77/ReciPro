# Dynamical calculation (common core)

ReciPro's diffraction and imaging simulators share a common **Bloch-wave (Bethe) dynamical-scattering core**, described on this page (crystal potential, Debye–Waller and absorption terms, the eigenvalue problem, transmission coefficients, and intensities). The method-specific protocols build on this core:

- [Parallel-beam SAED](#parallel-beam-saed)
- [HRTEM image formation](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

For the underlying theory (Schrödinger equation, Bloch's theorem, Bethe's dynamical equation, the eigenvalue problem, and the Ewald-sphere definitions), see [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md).

---

## Constants

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : relativistic correction factor; $E$ : accelerating voltage; $m_0$, $m$ : rest and relativistic electron mass.
- $\Omega$ : unit-cell volume.
- $k_{vac}$ : wavenumber of the electron in vacuum.

---

## Crystal potential for elastic scattering

We use the phase convention of Appendix A2. For row $\mathbf g$ and column $\mathbf h$, the expressions below use $\mathbf g-\mathbf h$. The implementation passes the opposite difference $\mathbf h-\mathbf g$ and uses a positive sign in the exponent. With $o_k$ the occupancy of atom $k$ at $\mathbf r_k$, the Fourier coefficient of the elastic crystal potential is

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

where the default **atomic scattering factor** for neutral atoms is the Kirkland model. With $q_K=|\mathbf g|=2s$ and element-specific coefficients $a_i,b_i,c_i,d_i$, it is

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

The Kirkland coefficients use $q_K$ in Å⁻¹ and give $f_k$ in Å. ReciPro converts lengths to nm for the calculation. The five-Gaussian Peng approximation (the finite part for ions) is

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
    The $U_{\mathbf g}$ values shown in the diffraction simulator's **Spot details** table are the raw values *before* the relativistic factor $\gamma$ is applied.

---

## Absorptive potential (thermal diffuse scattering)

The imaginary (absorption) potential that accounts for thermal diffuse scattering (TDS) is

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

with the **absorptive scattering factor**, an integral that convolves the elastic scattering factor $f_e$ over the Ewald sphere:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Here $\mathbf K$ is the *scattered* wave vector, running over the sphere $|\mathbf K| = k_{vac}$ with solid-angle element $\mathrm d\Omega$, and $\mathbf K-\mathbf k_{vac}$ is therefore the scattering vector of that direction. Equivalently, the two arguments are $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ and $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$, which is the form ReciPro evaluates. ReciPro evaluates this integral numerically by Gauss–Legendre quadrature (the integrand peaks sharply in the forward direction, so the polar angle is split into geometric intervals of the scattering-vector magnitude to resolve it). For the TDS collected by an annular STEM detector, or the backscattered TDS in EBSD, the **same integrand** is integrated over the detector's angular range (an annulus or the backward hemisphere) instead.

!!! note "Atoms with anisotropic displacement parameters"
    The absorption in the eigenvalue problem uses the local form of the integral above, in which $\mathbf g$ and $\mathbf h$ are replaced by $\pm\mathbf G/2$ with $\mathbf G=\mathbf g-\mathbf h$, so that it depends only on $\mathbf G$; there $M_k$ is a scalar. For atoms with an anisotropic displacement tensor $\mathbf U_k$, the parallel-beam (SAED), HRTEM, precession (PED), CBED and STEM calculations use the tensor for every scattering vector instead. The contribution of atom $k$, including its Debye–Waller factor, is

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    The value depends on the beam direction as well as on $\mathbf G$. In PED it is calculated for every beam direction; the $U'_g$ listed for the averaged reflections is the value at the precession axis. In CBED the beam direction changes across the disk: the value is calculated at nodes 8 mrad apart around the internal beam direction of the disk centre and interpolated bilinearly to each direction (in tests at 20 and 200 keV with half-angles up to 30 mrad, the relative RMS difference of the reflection intensities from a direction-by-direction calculation was below 0.001 %). Directions more than 60° from the disk center, and all directions when the node table would exceed 1 GiB, are calculated directly. The $U'_g$ in **Spot details** for CBED is the value at the disk center. The dressed-tail beam selection of CBED keeps the earlier absorption. With the STEM method **Per direction**, the same nodes, around the internal beam direction of the probe centre, give the absorption for the propagation of every convergent-beam direction (in a test of quartz [123] at 20 keV with a half-angle of 15 mrad, the images differed from a direction-by-direction calculation by less than 0.0001 %). The STEM method **Shared matrix** does not use this absorptive potential (see [STEM calculation](stem.md#shared-matrix)). The detector kernel of the annular TDS signal also uses the tensor for every scattering vector (v.4.957 and earlier used the scalar $M_k$ along $\mathbf G$). In the EDX ionization kernel, the displacements enter only through the Debye–Waller factor of $\mathbf G$, so the scalar along $\mathbf G$ is exact there. When **Options ▸ Use the full displacement tensor for absorption** is off, the scalar $M_k$ along $\mathbf G$ is used in the whole integral, as in the absorption of v.4.954 and earlier (v.4.955 and earlier for CBED and STEM); the detector kernel of the STEM method **Per direction** then also has the form of v.4.957 and earlier. That form is not the variance of a thermally displaced potential, so the absorption matrix can have unphysical negative eigenvalues for strongly anisotropic atoms. The option does not act on the other calculations (EBSD, ALCHEMI and Kikuchi lines, the EDX ionization kernel of STEM, and the STEM method **Shared matrix**, which always uses the displacement tensors), nor on the $U'_g$ in the kinematical **Spot details**; the dynamical refinement of Spot ID uses the CBED calculation and follows the option. Crystals in which the displacement parameters of all sites are isotropic give the same values either way.

The elastic factor $f_{e,k}$ in the integrand is built from two sources. For **neutral atoms with $Z = 1\text{–}86$** it is, for $0 \le s \le 6$ Å⁻¹, the first-principles $f_e$ of **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); see the [scattering-factor page](../a2-beam-interaction/scattering-factor.md)), and beyond $s = 6$ Å⁻¹ the **Mott–Bethe relation** evaluated directly with the Waasmaier–Kirfel X-ray factor $f_0(s)$; **the part beyond 6 Å⁻¹ is not a Temari value**. The two are joined at $s = 6$ Å⁻¹ without matching (the step there is 0.005–0.041 % for Si, Fe and Au). For $Z = 87\text{–}98$, which dataset-factors v2.0.0 does not cover, the low-$s$ part is the **Peng 5-Gaussian fit**, blended smoothly into the same Mott–Bethe tail between $1.5$ and $2.5$ Å⁻¹. Atoms assigned as ions also use the neutral-atom factor here, even when **Options ▸ Use ionic scattering factors** in the main window is on: that option changes only the elastic coefficients $U_g$. The large angles that dominate the integral see the nuclear charge, not the ionic charge, and the finite part of the ionic Peng fit alone (without the Coulomb term) would give a wrong strength. <!-- 261225Cl 変更: 吸収はいつも中性原子の因子 --> A tail is needed at all because a Gaussian sum decays much too fast beyond $s \gtrsim 2$ Å⁻¹ (Gaussian tails vanish exponentially, whereas the true $f_e$ has a $1/s^2$ tail), which would underestimate backscattering by many orders of magnitude at $s$ of order $k_{vac}$ (about 40 Å⁻¹ at 200 kV). $f_0(s)$ is clamped to $[0, Z]$, because some fitted forms diverge outside their fitting range.

!!! note "How much the Mott–Bethe tail matters"
    The part beyond $s = 6$ Å⁻¹ contributes 1.5–4.7 % of $f'(0)$ (80–300 kV, $B = 0.3\text{–}1.0$ Å², Si/Fe/Au, $|\mathbf g|/2 \le 25$ nm⁻¹; 1.3–3.7 % at 20 kV). Replacing the tail model changes $f'$ by only 0.04–0.43 % of $f'(0)$. Using Temari below 6 Å⁻¹ instead of the Peng fit blended into the Mott–Bethe tail at 1.5–2.5 Å⁻¹ changes $f'$ by 0.06–0.27 % of $f'(0)$, and the simulated observables (CBED, STEM, HRTEM) by at most 0.45 % (relative L2 norm; Si, Au, quartz, graphite and Fe₃O₄; 80–300 kV; $B = 0.3\text{–}1.0$ Å²; STEM and HRTEM at 10 and 20 nm, CBED at 20–100 nm). The Temari tables are computed values published without a certified error bound (`certification_status = not_certified`).

!!! note
    When $f_e$ is a pure Gaussian sum, this integral has a closed-form solution as a double Gaussian sum, which earlier versions of ReciPro used as the absorptive scattering factor. The earlier Gaussian formula does not apply to the current $f_e$ with its high-$s$ tail. ReciPro therefore uses numerical quadrature, which has been verified against the analytical result for a pure Gaussian sum.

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

Ordinary SAED (selected-area electron diffraction) is treated as **parallel-beam diffraction** with a single incident direction. Unlike CBED, it does not scan many $\mathbf K$ points inside a convergent aperture. The current crystal orientation and accelerating voltage define one incident wavevector $\mathbf k_0$, and ReciPro evaluates the position and intensity of each reflection $\mathbf g$ for that condition.

The calculation can be organised as follows.

1. Use the crystal orientation, accelerating voltage, wavelength, camera length, and detector geometry to define the vacuum incident wavevector $\mathbf k_{vac}$ and the detector plane.
2. Apply the refraction correction from the mean inner potential $U_0$ and obtain the crystal reference wavevector $\mathbf k_0$.
3. Enumerate candidate reciprocal-lattice vectors $\mathbf g$ and evaluate their distance from the Ewald sphere through quantities such as $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ and the excitation error $S_g$.
4. Calculate the intensity of each reflection using the selected intensity mode.
5. Project the direction of $\mathbf k_0+\mathbf g$ onto the detector plane and draw it as a diffraction spot.

ReciPro's SAED mode mainly offers the following intensity models.

| Mode | Calculation | Typical use |
|------|-------------|-------------|
| Only excitation error | Estimates intensity only from how close the reflection is to the Ewald sphere. Structure factors are not used. | Fast checks of spot positions and zone-axis geometry. |
| Kinematical + excitation error | Uses $\lvert F_{\mathbf g}\rvert^2$ together with excitation-error damping. Multiple scattering is not included. | Thin specimens, weak diffraction, and extinction-rule checks. |
| Dynamical theory | Uses the Bloch-wave core on this page to obtain $T_{\mathbf g}(t)$ and sets $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$. | Thickness dependence, multiple scattering, and strong electron-diffraction reflections. |

The reciprocal-lattice-point display modes, such as solid-sphere cross sections and Gaussian spots, mainly control the drawing profile. In dynamical-theory mode, the physical reflection intensity is determined by the Bloch-wave value $|T_{\mathbf g}|^2$, and that intensity is then assigned to the chosen display profile.

PED can be viewed as integrating this parallel-beam SAED calculation over precession directions, while CBED can be viewed as arranging many incident directions inside diffraction disks.

---

## Mean inner potential and refraction

When the electron enters the crystal from vacuum, the mean inner potential $U_0$ slightly changes the reference wavevector inside the crystal. The component parallel to the surface is fixed by the boundary condition, so the vacuum wavevector $\mathbf k_{vac}$ and the crystal reference wavevector $\mathbf k_0$ can be written as

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

where $x$ is the correction along the surface normal. It is obtained from

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

This refracted $\mathbf k_0$ is used when evaluating $P_g$, $Q_g$, excitation errors, and the structure matrix $\mathbf A$ in the [overview page](index.md). The absorptive potential also has a $\mathbf g=\mathbf 0$ component, $U'_0$, which acts as a common mean attenuation for waves propagating through the crystal.

---

## Beam Selection

The Bloch-wave calculation cannot include infinitely many reciprocal-lattice vectors, so ReciPro selects a finite beam set $\{\mathbf g\}$. The ranking quantity is

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

and beams with smaller $R_{\mathbf g}$ are included first. This favours beams with short reciprocal-lattice vectors that are also close to the Ewald sphere.

The ranking is applied to a limited set of candidates: at most about $8N$ reflections that pass a closeness test to the Ewald sphere, collected outward from the origin. The $N$ beams include the incident beam, and by default, beams whose scores are tied within a tolerance at the selection boundary are included together, so the number can exceed $N$. Raising $N$ raises the limit on the number of candidates but does not relax the closeness test, so comparing different $N$ does not show the effect of that test. Describing the same crystal with a different cell (for example an F cell as P1) changes both the test and the search, and can change the basis. STEM uses a different rule; see [9.2. STEM simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md).

In practical calculations, it is important to check how much the intensity or image changes as the requested number of Bloch waves is increased. Strong zone-axis conditions and CBED patterns with HOLZ-line detail can require several hundred beams, while off-zone conditions may converge with fewer beams.

---

## Solver Choice

After the finite beam set is chosen, ReciPro mainly uses two equivalent ways to obtain the transmission coefficients.

| Method | Feature | Used for |
|--------|---------|----------|
| Eigenvalue method | Diagonalises the structure matrix $\mathbf A$ and obtains the eigenvalues $\lambda^{(j)}$ and eigenvectors $C_{\mathbf g}^{(j)}$. Thickness dependence is then evaluated through $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI, and EBSD; STEM with **Per direction**; CBED with **Solver** set to **Eigenproblem** |
| Matrix-exponential method | Directly evaluates the scattering matrix $\exp(2\pi i\mathbf A t)$ without explicitly using an eigendecomposition. | CBED with **Solver** set to **Auto** (the default) or **Matrix exponential** |

Both methods solve the same Bethe equation. The type of calculation determines which one is used, except in CBED, where you can choose with **Solver**. The native library is used when it is available, and managed .NET routines otherwise; in that case, **Auto** in CBED uses the eigenvalue method. STEM with **Shared matrix** (the default) uses neither method: the waves pass through the layers of atoms one after another (see [Calculation methods](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Convergence Checks

For dynamical calculations, checking that the basis is large enough is as important as the formula itself. A useful diagnostic is the relative change when the beam count is increased from $N-\Delta N$ to $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

For STEM, check this together with the detector-angle setting. For CBED, inspect the disk interiors and HOLZ lines. For EBSD, also compare the Kikuchi-band widths and background in the master pattern. This connects numerical convergence with the physical features visible in the simulated result.

---

## See also

- [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md)
- [7.1. SAED simulation](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Diffraction simulator](../../7-diffraction-simulator/index.md)
