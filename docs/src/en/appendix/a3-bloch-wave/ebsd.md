# EBSD Calculation

EBSD (electron backscatter diffraction) uses the same Bethe/Bloch-wave core as CBED and STEM, but the problem is posed differently. CBED and STEM are **incident-beam problems**: an electron wave enters from outside the specimen and the exit wave is calculated. EBSD is an **exit-direction problem**: electrons scattered inside the specimen leave through its surface, and the calculation asks how much backscattered intensity leaves in each direction.

ReciPro converts this exit-direction problem into an incident-beam problem by the reciprocity theorem. It first calculates a direction-space **master pattern**, then weights it with Monte-Carlo depth / energy / direction distributions and projects it according to the detector geometry to form the detector pattern.

---

## Reciprocity-Theorem Reformulation

Calculating the amplitude from an internal source point $\mathbf r_n$ to an external direction $\widehat{\mathbf s}$ directly would need a separate scattering problem for every source point, which is not practical.

By the reciprocity theorem, this amplitude is equal to the amplitude, at $\mathbf r_n$, of a reciprocal wave incident from the external direction $-\widehat{\mathbf s}$, which is an ordinary Bethe/Bloch-wave solution. Writing the reciprocal wave as $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, the EBSD intensity in direction $\widehat{\mathbf s}$ for mutually incoherent local sources can be written as

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

where $\sigma_n(E,z)$ is the weight for inelastic scattering near atom position $\mathbf r_n$ into the backscattered channel at energy $E$ and depth $z$. The source terms are added as intensities because inelastic scattering is assumed to destroy the phase relation between different source positions.

---

## Master Pattern

The EBSD master pattern stores the crystal-specific dynamical-diffraction part of the expression above on a grid of directions. For local backscatter sources, the cumulative intensity up to a path length $t$ along the exit direction is

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

where $u$ is the distance from the surface measured along the exit direction. The local backscatter source at atom position $\mathbf r_n$ has weight

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

where $k_{vac}$ is the electron wave number in vacuum, $\gamma_{\mathrm{rel}}$ the relativistic correction factor, $\Omega$ the unit-cell volume and $\mathrm{occ}_n$ the occupancy. The absorptive scattering factor $f'_{n,\mathrm{back}}(\mathbf 0)$ is evaluated at $\mathbf g=\mathbf h=\mathbf 0$ by integrating thermal diffuse scattering (TDS) over the backward hemisphere. The weight $w_n$ has units of nm⁻¹ and is separate from the Monte Carlo depth and energy distribution.

In the implementation, the reciprocal Bloch wave is evaluated at each atom position:

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

The code then forms the Bloch-wave-pair matrix

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

and the analytical thickness integral

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

so that the master pattern is evaluated as

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

In the degenerate limit where the denominator is close to zero, $\mathcal F_{jj'}(t)\to t$.

---

## Direction-Space Sampling

ReciPro samples the crystal-fixed direction space with a Roşca–Lambert equal-area projection and stores the $+Z$ and $-Z$ hemispheres as separate plane arrays. Equal-area sampling reduces the density bias between the poles and the equator.

The master pattern depends on crystal structure, accelerating voltage, path length, energy, backscatter source model and absorption model. Detector geometry such as pattern centre and screen position has not yet been applied.

---

## Monte-Carlo Weights and Detector Pattern

The EBSD detector pattern is the master pattern weighted by the depth, energy and exit-direction distribution of the backscattered electrons. Writing the weight for the path-length interval $(t_{j-1},t_j]$ as

$$W_j(E;\widehat{\mathbf s})$$

and using $\widehat{\mathbf s}(\mathbf p)$ for the crystal-fixed direction corresponding to detector pixel $\mathbf p$, the default combination model gives the following intensity before additional corrections

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

as a discrete sum over energy and path-length intervals. Suppressing the direction and energy arguments, the interval average is

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

The Monte-Carlo part tracks elastic scattering, inelastic scattering, energy loss, and escape through the specimen surface. For backscattered electrons it builds distributions of depth, energy, and exit direction. **Source depth (MC)** in the EBSD simulator selects the definition of the source depth (see [Dynamical simulation parameters](../../12-ebsd-simulation.md#dynamical-simulation-parameters)). If the selected event is absent, the last transport event is used. The energy is always the exit energy.

### Source Depth and Path Length

The master pattern for a direction $\widehat{\mathbf s}$ is solved as a plane wave entering along $-\widehat{\mathbf s}$, with the crystal surface taken perpendicular to $\widehat{\mathbf s}$ for each direction, so its thickness coordinate $t$ is measured along the exit direction. The Monte-Carlo source depth $z$, by contrast, is measured along the normal of the tilted specimen surface. With $\mu=\cos\chi$, where $\chi$ is the angle between the exit direction and the surface normal, the path length from a source at depth $z$ to the surface along the exit direction is

$$t=\frac{z}{\mu}$$

ReciPro fits the depth distribution of each exit-direction bin and energy with an exponential $\propto e^{-z/\lambda_z(E)}$ and converts it at each detector pixel with that pixel's $\mu$ to the path-length distribution ($\lambda_t=\lambda_z/\mu$). This distribution is normalized within the depth array and integrated over each thickness interval of the master pattern. In the sum above, $W_j$ combines the weight of this interval with the energy and exit-direction distribution. For grazing exit (small $\mu$), an electron emitted at the same depth travels a longer path, so the weight shifts toward thicker slices.

For the automatic range of the path length, see [Workflow](../../12-ebsd-simulation.md#workflow).

---

## Backscatter Source and Absorption Models

Turning on **Non-local source** in the EBSD simulator replaces the local source described above with a non-local source. ReciPro integrates the TDS contribution for each beam pair over the backward hemisphere,

$$\pi/2\leq\theta\leq\pi$$

to form the matrix $U'_{\mathrm{back}}$. If $\boldsymbol\psi$ is the vector of reciprocal-wave beam amplitudes, the intensity per unit path length is $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. Integrating this intensity over the path length gives the master pattern.

When **Use non-local absorption model** is on, the absorptive potential is treated not just as $U'_{\mathbf g-\mathbf h}$ but as a nonlocal form that depends on direction and beam pairs. The intensity of the master pattern usually differs from that of the local form by 0.5 % or less. Because the absorption matrix is rebuilt for each direction, the calculation takes much longer.

---

## Practical Parameters

- **Beam count**: Too few beams lose Kikuchi-band detail and HOLZ-band structure. Low-index zone axes can require several hundred beams.
- **Depth and energy arrays**: If these are coarser than the variation scale of the Monte-Carlo weight $W_j(E;\widehat{\mathbf s})$, energy-dependent band width and channeling-depth effects are averaged away.
- **Detector geometry**: Pattern centre, screen distance, and specimen tilt determine the mapping $\widehat{\mathbf s}(\mathbf p)$, so the detector pattern can change even when the master pattern is unchanged.

## See also

- [Dynamical calculation (common core)](calculation.md)
- [Appendix A3. Dynamical Diffraction by the Bloch-Wave Method](index.md)
- [12. EBSD simulation](../../12-ebsd-simulation.md)
