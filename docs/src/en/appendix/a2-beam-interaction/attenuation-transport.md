# Attenuation & Transport

This page is about what happens to the beam **as a whole** as it travels through the solid — how fast it is attenuated, how deeply it penetrates, and (for electrons) how it slows down.

=== "X-ray"
    ![Attenuations & transport — X-ray](../../../assets/cap-en-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Attenuations & transport — electron](../../../assets/cap-en-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Attenuations & transport — neutron](../../../assets/cap-en-auto/FormBeamInteraction-neutron-attenuations.png)

---

## X-rays — absorption and refraction

### Beer–Lambert attenuation

A monochromatic X-ray beam is removed exponentially with path length:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : the **mass attenuation coefficient** (cm²/g) — the tabulated, density-independent quantity.
- $\mu$ : the **linear attenuation coefficient** (cm⁻¹) at the material's actual density $\rho$.
- $1/\mu$ : the **attenuation length** (intensity falls to $1/e$).
- $\text{HVL} = \ln 2/\mu$ : the **half-value layer**.
- $T = e^{-\mu t}$ : the transmission for a sample of thickness $t$.

### What makes up $\mu/\rho$

The total mass attenuation is the sum of three processes, plotted separately in the tab:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

For a compound the mass attenuation is the mass-weighted sum of the elemental values, while the linear attenuation coefficient is the sum of the atomic cross sections weighted by the corresponding number densities:

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

with $w_i$ the mass fractions and $n_i$ the number densities. The three components are:

- **Photoabsorption** $\tau$ — a photon is absorbed and ejects a bound electron. It dominates at low energy, falling roughly as $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ between edges. Ejection of an inner-shell electron can lead to [fluorescence](fluorescence.md).
- **Rayleigh (coherent)** scattering — elastic scattering off bound electrons, related to the coherent form factor $F(q)$.
- **Compton (incoherent)** scattering — inelastic scattering off weakly bound electrons, related to the incoherent function $S(q)$; its share of the attenuation grows with photon energy. The scattered photon is shifted in wavelength by

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

The **absorption edges** are the sharp rises in $\tau$ when the photon energy crosses the binding energy of a shell ($K$, $L_3$, …). The **jump ratio** is the factor by which $\mu/\rho$ increases across the edge. The **mass energy-absorption coefficient** $\mu_\text{en}/\rho$ is the part of $\mu/\rho$ that deposits energy locally (excluding the energy carried away by scattered and fluorescent photons).

### Refraction, critical angle, and SLD

The X-ray refractive index of a solid is **slightly less than 1**, written

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

where $n_i$ is the number density of element $i$ and $r_e$ the classical electron radius. $\mu_\text{abs}$ is the absorptive part of the attenuation (tied to $f''$); it need not equal the total $\mu$ above, which also contains Rayleigh and Compton scattering. When $\delta>0$, X-rays undergo **total external reflection** below a small grazing **critical angle** $\alpha_c$:

$$\alpha_c \simeq \sqrt{2\delta}.$$

Absorption reduces the reflectivity below 1. Just above an absorption edge $\delta$ can become negative, in which case there is no critical angle and ReciPro reports none. The real part of the **scattering-length density**, $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$, sets $\delta$ and is the X-ray analogue of the neutron SLD used in reflectometry. The critical angle $\alpha_c$ is listed as **θc** in the tab's table.

---

## Electrons — scattering, slowing, and range

A fast electron in a solid both **scatters** (changing direction) and **loses energy** continuously.

### Elastic scattering and the mean free path

The elastic cross section $\sigma_\text{el}$ measures how readily a single atom scatters the electron elastically. ReciPro uses a table of **NIST Mott** cross sections (a partial-wave solution of the relativistic Dirac equation in the screened atomic potential) for **50 eV – 36.4 keV**. Outside that range, or for elements not in the table, it falls back to the **screened Rutherford** approximation. The two need not join perfectly smoothly at the boundary. The total cross section is the angular integral of the differential one,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

where the screening parameter $\eta$ prevents the forward divergence of the bare Rutherford cross section. Both methods treat the electron relativistically. From the cross section,

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

give the macroscopic scattering coefficient and the **elastic mean free path** — the average distance between elastic events.

### Stopping power and inelastic losses

Energy is lost mainly to electronic excitations (ionisation, plasmons). The **stopping power** is defined as a positive quantity,

$$S(E) = -\frac{dE}{ds} > 0,$$

where $s$ is the **path length** along the trajectory, not the scattering variable $\sin\theta/\lambda$. The stopping-power graph plots this $S$. At keV energies it roughly follows the **Bethe** form

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

with $J$ the **mean excitation energy** of the solid. ReciPro evaluates the **relativistic Bethe** electron collision stopping power with $J$ replaced by the **Joy–Luo (1989)** substitution $J' = J/(1 + kJ/E)$ ($k = 0.0299\ln Z + 0.7307$, with $E$ and $J$ in keV). The **inelastic mean free path** (IMFP) is the average distance between inelastic collisions; ReciPro evaluates it from the **TPP-2M** predictive formula,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

with $E$ in eV, $\lambda_\text{in}$ in Å, $E_p$ the **plasmon energy**, and the parameters $\beta_\text{T},\gamma_\text{T},C,D$ built from $E_p$, the density, the band gap, and the valence-electron count.

### Two kinds of range

- **CSDA range** : the total path length travelled as the electron slows down, from the reciprocal of the stopping power integrated over energy (continuous-slowing-down approximation):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(Below the low-energy cutoff $E_\text{cut}$, the Bethe form above no longer holds.)

- **Kanaya–Okayama range** : an empirical estimate of the **penetration depth** (not the path length) that accounts for the changes of direction by scattering:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## Neutrons — macroscopic cross section and the 1/v law

For neutrons, ReciPro calculates the attenuation from the **nuclear cross sections** of elements of natural isotopic composition and does not plot it against energy. The beam is attenuated through the macroscopic total cross section, the sum of coherent, incoherent, and absorption parts:

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

with attenuation length $1/\Sigma_\text{total}$. For most nuclides the absorption cross section is inversely proportional to the neutron speed $v$ (the **1/v law**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

A few strong absorbers (Cd, Sm, Eu, Gd) have low-energy **resonances** that violate the 1/v law; ReciPro marks the mean absorption cross section with an asterisk if any of these elements is present. The coherent **scattering-length density**, $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$, is the neutron analogue of the X-ray SLD above.

---

## Penetration at a glance

The three beams probe vastly different depths:

| Beam | Typical specimen | Typical attenuation length or useful specimen thickness | Relevant quantities |
|---|---|---|---|
| X-ray (≈8 keV) | powder / single crystal | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| Electron (≈200 keV) | TEM foil | 10–100 nm (example of a suitable TEM foil thickness) | elastic MFP + inelastic loss |
| Neutron (thermal) | bulk, cm-sized | 1–10 cm | $\Sigma_\text{total}$ |

---

## See also

- [Atomic scattering factors](scattering-factor.md) — the $F(q)$/$S(q)$ split behind Rayleigh/Compton, and the Mott–Bethe relation (a different model from the NIST Mott cross sections used above).
- [Fluorescence](fluorescence.md) — the relaxation that follows X-ray photoabsorption.
- [3. Beam interaction](../../3-beam-interaction.md) — the *Attenuations & transport* tab.
- [8. Electron trajectory](../../8-electron-trajectory.md) · [12. EBSD simulation](../../12-ebsd-simulation.md) — where the electron ranges are used.
