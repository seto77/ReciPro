# Appendix A1.2. Coordinate system for diffraction simulation

In the **Diffraction Simulator**, the detector is a finite plane placed at a fixed distance from the sample, and it may be tilted with respect to the incident beam. This page defines the coordinate systems that describe the geometry of the detector and the sample. For the basic (orientation) coordinate system, see [A1.1. Basic coordinate system and crystal orientation](1-orientation.md).

!!! note "Z and Y differ from the orientation system"
    In the real coordinate system used for diffraction simulation, <span class="rp-steel">$Z$</span> is parallel to the beam and <span class="rp-steel">$Y$</span> points downward. In the orientation coordinate system, the beam is along <span class="rp-blue">$-Z$</span> and <span class="rp-green">$Y$</span> points up.

## Before rotation (detector normal to the beam)

![Detector coordinate system with the detector normal to the beam](../../../assets/references/Coordinates4.png){width=500px}

Three coordinate systems are defined:

- <span class="rp-steel">**Real coordinates** ($X$, $Y$, $Z$)</span> : 3D Cartesian coordinates in mm, with the <span class="rp-steel">**sample**</span> as origin. <span class="rp-steel">$Z$</span> is parallel to the beam; viewed along <span class="rp-steel">$Z$</span>, <span class="rp-steel">$X$</span> points right and <span class="rp-steel">$Y$</span> points down. When the detector is normal to the beam, <span class="rp-steel">$X$ / $Y$</span> are parallel to <span class="rp-brown">$X'$ / $Y'$</span>.
- <span class="rp-brown">**Detector coordinates** ($X'$, $Y'$)</span> : 2D coordinates in mm on the detector plane, with the foot of the perpendicular from the sample to the detector plane (<span class="rp-brown">**foot**</span> in the figure) as origin. <span class="rp-brown">$X'$ / $Y'$</span> point right / down on the detector and are parallel to <span class="rp-cyan">$X''$ / $Y''$</span>.
- <span class="rp-cyan">**Pixel coordinates** ($X''$, $Y''$)</span> : 2D coordinates in pixel units, with the <span class="rp-cyan">**upper-left corner**</span> of the detector as origin, following the detector's pixel rows and columns.

When the detector is perpendicular to the beam, the <span class="rp-brown">**foot**</span> and the <span class="rp-red">**direct spot**</span> coincide, and <span class="rp-red">**Camera length 1**</span> equals <span class="rp-brown">**Camera length 2**</span>.

## After rotation (tilted detector)

![Detector coordinate system with a tilted detector](../../../assets/references/Coordinates5.png){width=500px}

The detector tilt is described by two parameters:

| Parameter | Description |
|-----------|-------------|
| <span class="rp-grass">$\varphi$</span> | Direction of the <span class="rp-grass">rotation axis</span> — its angle from the <span class="rp-steel">$X$</span>-axis, measured in the <span class="rp-steel">$XY$</span> (<span class="rp-steel">$Z$</span> = 0) plane |
| <span class="rp-grass">$\tau$</span> | Rotation angle about that axis (right-hand screw) |

Once the detector is tilted, the <span class="rp-red">**direct spot**</span> and the <span class="rp-brown">**foot**</span> no longer coincide, and <span class="rp-red">**Camera length 1**</span> and <span class="rp-brown">**Camera length 2**</span> differ. The <span class="rp-steel">$X$ / $Y$</span> directions generally no longer coincide with <span class="rp-brown">$X'$ / $Y'$</span> either.

## Parameter glossary

| Term | Definition |
|------|------------|
| <span class="rp-red">**Direct spot**</span> | Intersection of the incident beam and the detector |
| <span class="rp-brown">**Foot**</span> | The foot of the perpendicular from the sample to the detector plane; origin of the detector coordinates. Coincides with the direct spot only when the detector is normal to the beam. For overlay-image mode, set the foot position in pixel coordinates |
| <span class="rp-red">**Camera length 1** ($C_1$)</span> | Distance from the sample to the direct spot (mm) |
| <span class="rp-brown">**Camera length 2** ($C_2$)</span> | Distance from the sample to the foot (mm) |
| **Pixel size** | Side length of one (square) pixel (mm); only square pixels are supported |
| **Detector width / height** | Number of pixels horizontally / vertically |

## Two definitions of the excitation error $S_g$

ReciPro uses two different definitions of the excitation error:

- **Kinematical display and `SpotInfo()` (kinematical/excitation mode)** : the signed **radial** distance from the reciprocal-lattice point to the Ewald sphere, $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$ with the sphere centre $\boldsymbol{C} = (0, 0, k)$ and $k = 1/\lambda$. $S_g > 0$ means the point lies inside the sphere. It does not depend on the orientation of the specimen surface.
- **Dynamical (Bethe) calculation** : the distance measured **along the specimen-surface normal** $\boldsymbol{n}$, $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$ with $P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$ and $Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$. It follows from the boundary condition on the specimen surface.

The two nearly coincide at normal incidence (surface normal parallel to the beam), but they are **not the same quantity**; do not mix them.
