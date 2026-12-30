# Spot ID v1

**Spot ID v1** (the former **TEM ID**) searches for candidate zone axes from spot distances and angles of one to three diffraction patterns, entered as numbers. Spot detection, fitting and indexing on an image are done in [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-en-auto/FormSpotIDv1.png)

---

## Keyboard & mouse shortcuts

<kbd>F1</kbd> opens this page. Double-click a row in the results list to select that crystal and rotate it to the matching zone axis.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Zone-axis search from spot geometry (former TEM ID)

Enter the TEM observation conditions and the spot geometry, then press **Find zone axis** of a photo, or **Search zone axes from two/three patterns** to use several photos together.

### TEM condition

Enter **Acc. voltage** (kV, default 200) and **Camera length** (mm, default 1000). **Wavelength** (nm) is computed from the voltage and shown read-only.

### Photo 1, 2, 3

Specify the triangle formed by the direct spot (000) and two diffraction spots in one of two ways.

- **Three sides mode** : enter the lengths of the three sides. The angle θ is computed.
- **Two sides and an angle mode** : enter the distances from the direct spot to the two diffraction spots and the angle between them. The third side l3 is computed.

Enter a length in the **mm** box (spot-to-spot distance on the detector), the **Å** field (spacing *d*) or the **nm⁻¹** field (reciprocal length 1/*d*), e.g. *d* = 2.0 Å ↔ 1/*d* = 5.0 nm⁻¹.

- Tolerances (the **±** boxes) : % for each length (0–50, default 5) and degrees for θ (0–30, default 3).
- **Holder conditions** : **Tilt 1** / **Tilt 2** (°) of the goniometer holder at which the photo was taken, each with a tolerance (0–10°, default 3°). The angles between the holder settings of the photos are computed and shown.
- **Photo 2** / **Photo 3** : enable the second and third photos. The checkboxes between the photos copy the l1 (or l2) length from the preceding photo to the next and lock the corresponding input. The search does not require the two reflections to have identical indices.
- **Find zone axis** uses the values of one photo only; **Search zone axes from two patterns** / **from three patterns** searches combinations consistent with the photos and the holder-tilt angles between them. Photo 3 is used only when **Photo 3** is checked and all its values are entered.
- The search runs over every crystal selected in the main-window list (multiple selection is enabled while Spot ID v1 is open). If more than 1000 candidates are found, nothing is listed and you are asked to narrow the conditions.
- The sign of each zone axis follows **g**₁ × **g**₂.

---

## See also

- [Spot ID v2](11-spot-id-v2.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Main window](0-main-window.md)
- [Crystal database](1-crystal-database.md)
- [EBSD simulation](12-ebsd-simulation.md)
