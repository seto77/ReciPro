# Fluorescence

When X-ray **photoabsorption** ejects an inner-shell electron (see [attenuation & transport](attenuation-transport.md)), it leaves a vacancy. When an outer electron fills it, either a **characteristic X-ray photon** (fluorescence) or a second electron (the **Auger** process) is emitted. The **Fluorescence** tab shows the energies and approximate relative intensities of the characteristic X-rays (X-ray beam only).

![Fluorescence (X-ray)](../../../assets/cap-en-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Characteristic lines

The emitted photon energy is the **difference of two binding energies**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

and is therefore characteristic of the element:

- **K lines** : vacancy in the $K$ shell filled from $L$ ($K\alpha$) or $M$ ($K\beta$).
- **L lines** : vacancy in the $L$ shell filled from $M$/$N$ ($L\alpha$, $L\beta$, …).

The selection rules determine which transitions are allowed as electric-dipole transitions (weaker forbidden, multipole and satellite lines do exist). The line energies follow **Moseley's law**; in the screened-hydrogenic approximation,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

with $\sigma$ a screening constant. For $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$) this reduces to $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. The energy increases with $Z$ and depends only weakly on the chemical state, which makes it the basis of elemental identification (EDX/WDX).

---

## Fluorescence yield

The competition between radiative and Auger relaxation is captured by the **fluorescence yield**

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

the probability that a vacancy decays by emitting a characteristic X-ray ($\Gamma_r$, $\Gamma_a$ are the radiative and Auger rates).

- For **light elements** the Auger channel dominates, so $\omega_K$ is small (well below 1% for C, N, O), which makes them hard to detect by EDX.
- For **heavy elements** the radiative channel dominates and $\omega_K$ approaches 1.

The rest is the **Auger yield** $a = 1-\omega$, the probability of emitting an Auger electron. Within the radiative channel, the share of one particular line $\ell$ (e.g. $K\alpha_1$ or $K\beta_1$) is its **branching ratio**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro lists $\omega_K$ for each element and the strongest line. The list does not consider the ionization cross section of each shell, so that line need not be the strongest in a measured spectrum.

---

## What the preview does and does not model

The **EDX emission lines** plot draws each characteristic line as a stick at its photon energy with height proportional to

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

This **qualitative** preview is for identifying lines and comparing peak positions, not for quantitative composition. It omits the factors that quantification requires:

- whether the incident energy is actually **above the absorption edge** needed to create the vacancy — a line is drawn even if it cannot be excited at the current energy;
- the **excitation cross section** (how efficiently the incident beam creates the vacancy at the chosen energy);
- **self-absorption** of the emitted photons within the sample (matrix effects);
- **detector efficiency** and resolution.

---

## From preview to quantification

Quantitative EDX and XRF require excitation cross sections, detector response and corrections for absorption and secondary fluorescence in the specimen. In electron-excited EDX, the **ZAF correction** accounts for atomic-number effects ($Z$), absorption ($A$) and secondary **fluorescence** ($F$). The main factors in the measured intensity of line $\ell$ from element $i$ are

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

with $C_i$ the concentration, $\Phi_0$ the incident flux, $\sigma_\text{ion}$ the ionisation cross section, $\omega$ the fluorescence yield, $p_{\ell\mid X}$ the branching ratio, $\epsilon$ the detector efficiency, and $A_\text{matrix}$ the absorption / secondary-fluorescence correction. ReciPro's preview uses only the $C_i\,p_{\ell\mid X}\,\omega$ part.

---

## See also

- [Attenuation & transport](attenuation-transport.md) — photoabsorption, the edge that creates the vacancy.
- [Atomic scattering factors](scattering-factor.md) — the same bound electrons, seen in scattering.
- [3. Beam interaction → Fluorescence tab](../../3-beam-interaction.md#fluorescence-tab)
