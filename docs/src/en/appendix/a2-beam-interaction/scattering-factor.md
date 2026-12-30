# Atomic Scattering Factors

The **atomic scattering factor** (or *form factor*) measures how strongly a single atom scatters the incident beam as a function of the scattering variable $s=\sin\theta/\lambda$. The three radiations interact with completely different parts of the atom, so their scattering factors have different magnitudes, units, and angular dependence.

=== "X-ray"
    ![Scattering factors — X-ray](../../../assets/cap-en-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Scattering factors — electron](../../../assets/cap-en-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Scattering factors — neutron](../../../assets/cap-en-auto/FormBeamInteraction-neutron-scattering.png)

---

## X-rays — scattering by the electron cloud

X-rays are scattered by the **electrons** of the atom. A single free electron scatters with the classical **Thomson** differential cross section, set by the classical electron radius $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$:

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

The atom's electrons are distributed in space with number density $\rho_e(\mathbf r)$, and the atomic scattering factor is the **Fourier transform** of that density. The atomic cross section is then the single-electron cross section scaled by $|f_0|^2$:

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- In the forward direction ($s\to 0$) every electron scatters in phase, so $f_0(0) = Z$, the atomic number. The factor is expressed in **electron units** (multiples of the Thomson amplitude).
- As $s$ increases, scattering from different parts of the cloud goes out of phase and $f_0(s)$ falls off. The contribution of the diffuse outer and valence electrons drops quickly; tightly bound core electrons keep contributing to high $s$.

In practice $f_0(s)$ is approximated by a sum of Gaussians (the **Waasmaier–Kirfel** analytical form that ReciPro uses),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

where the coefficients are tabulated for $s$ in Å⁻¹, so each $b_i$ has units of Å².

### Anomalous (resonant) dispersion

The Fourier-transform picture assumes the electrons scatter as if free. When the photon energy approaches an **absorption edge**, the bound electrons respond resonantly and two energy-dependent correction terms appear:

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : real dispersion correction (reduces the effective electron count near an edge).
- $f''(E)$ : imaginary part, largest just above an edge.

The two are linked by causality (the **Kramers–Kronig** relations), and the **optical theorem** ties $f''$ to the photoabsorption cross section:

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Here $\sigma_\text{abs}$ is essentially the **photoabsorption** part of the attenuation, without the Rayleigh/Compton terms (see [Attenuation & transport](attenuation-transport.md)).

ReciPro evaluates $f'$ and $f''$ at the current energy with the bundled **xraylib** library and lists them in the table with $f'' > 0$. Under ReciPro's $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ phase convention, the complex factor that enters the structure factor is $f_0 + f' - i f''$ (the $+i f''$ written above belongs to the opposite, $e^{+2\pi i}$, convention). See [Structure factor](structure-factor.md).

---

## Electrons — scattering by the electrostatic potential

A fast electron is scattered by the **electrostatic potential** $V(\mathbf r)$ of the atom — the combination of the positive nucleus and the negative electron cloud. The electron scattering factor $f_e$ is the Fourier transform of this potential, which Poisson's equation links to the X-ray factor. The result is the **Mott–Bethe relation**:

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

The prefactor $C_\text{MB}$ depends on the unit system and on whether $s$ or $Q$ is used. For $s$ in Å⁻¹ and $f_e$ in Å,

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

with a further $\times 0.1$ when ReciPro reports $f_e$ in nm, and an extra relativistic $\gamma$ factor (below) in the dynamical potential. For elastic scattering, ReciPro does not evaluate this relation directly; it uses the fitted Peng / Kirkland / 8-Gaussian forms below. The absorptive (TDS) potential uses the relation directly at high $s$ (see the [absorptive potential in Appendix A3](../a3-bloch-wave/calculation.md)).

The numerator $Z - f_0$ is the **difference** between the nuclear charge $Z$ and the screening electron cloud $f_0$.

- **Magnitude.** Because of the $1/s^2$ factor, $f_e$ is much more forward-directed than the X-ray $f_0$. This is why electron diffraction is dominated by low-order reflections and why dynamical (multiple) scattering matters — see [Appendix A3](../a3-bloch-wave/index.md).
- **Small-angle limit.** For a *neutral* atom both $Z-f_0\to 0$ and $s^2\to 0$, so $f_e(0)$ is finite. For an **ion** the long-range Coulomb tail makes $f_e$ diverge as $s\to 0$; treat the values at the smallest angles with care.
- **Relativistic correction.** The wavelength uses the relativistic form $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, and the interaction potential carries the relativistic factor $\gamma = 1 + eU/m_0c^2$. ReciPro applies this correction when forming the dynamical potential.

ReciPro offers four sources for $f_e(s)$:

- **Peng** : a five-Gaussian fit, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, for neutral atoms and common ions. ReciPro uses the coefficients for $s \le 2$ Å⁻¹ (Peng et al. 1996; for neutral atoms, ITC Vol. C, Table 4.3.2.2), which fall well below the true $f_e$ beyond $s \approx 2.5$ Å⁻¹.
- **Kirkland** : a mixed Lorentzian + Gaussian fit, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **Its independent variable is $q = 2s = 1/d$, not $s$** ($q$ in Å⁻¹). The Lorentzian core term extends it to higher $s$, which suits HRTEM/STEM.
- **Temari** : not a fit, but a table computed from first principles (a full Dirac self-consistent-field calculation with the KLI approximation to exact exchange; Temari dataset-factors v2.0.0, CC-BY-4.0). A sum of Gaussians decays faster than the true $f_e \propto s^{-2}$ at high $s$, so its error can become large beyond $s \approx 3$ Å⁻¹. The table has no such error and can serve as the reference for checking a fit. **Neutral atoms Z = 1–86 only**; it carries no relativistic $\gamma$.
- **8-Gaussians** : an eight-term fit, suited to reflections reaching very high $s$.

The three fits agree closely at low $s$; the differences show up for heavy elements at high angle.

!!! note "What ReciPro uses"
    For the elastic scattering of neutral atoms, both kinematical and dynamical electron calculations use **Kirkland** by default. Ionic scattering factors use **Peng**. By default, dynamical calculations treat atoms as neutral even when ionic charges have been assigned.

---

## Neutrons — scattering by the nucleus

Thermal neutrons are uncharged and interact with matter mainly through the **strong nuclear force**. Its range (femtometres) is negligible compared with the neutron wavelength (ångströms), so the interaction is represented by the **Fermi pseudopotential**, a point source whose strength is the scattering length $b$:

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Because the scatterer is point-like, $b$ is **independent of $s$**. The **Scattering factors** tab therefore draws no curve for neutrons and shows a table of scattering lengths instead.

- $b$ is a property of the **nuclide**, not the electron configuration. It varies irregularly from element to element (and between isotopes) and can be **negative** (e.g. ¹H, Ti, Mn). This is the basis of neutron contrast (light atoms near heavy ones, isotope labelling).
- **Coherent vs incoherent.** A real element is a mixture of isotopes and nuclear-spin states with different $b$. Splitting $b = \langle b\rangle + \delta b$ gives a coherent part (from the mean) and an incoherent part (from the spread):

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  The coherent part produces Bragg diffraction and enters the structure factor; the incoherent part is a nearly isotropic background (large for ¹H, the reason for deuteration).

!!! note "Tabulated values"
    The $b_\text{coh}$ and the coherent and incoherent scattering cross sections in this tab are tabulated values for elements of natural isotopic composition. For resonant absorbers, $\sigma_\text{coh}$ can differ from the simple estimate $4\pi|b_\text{coh}|^2$. Magnetic neutron scattering is not modelled here.

---

## See also

- [Index — geometry and the variable $s$](index.md)
- [Structure factor](structure-factor.md) — how these factors combine over a unit cell.
- [3. Beam interaction → Scattering factors tab](../../3-beam-interaction.md#scattering-factors-tab)
