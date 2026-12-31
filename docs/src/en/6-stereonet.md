# Stereonet

**Stereonet** displays crystal plane and axis directions using stereographic projection.

![Stereonet](../assets/cap-en-auto/FormStereonet.png)

---

## Keyboard & mouse shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag near the centre | Tilt the crystal |
| Left-drag the outer area | Spin the crystal about the view axis |
| Left double-click | Switch between **Planes** and **Axes** projection |
| Mouse wheel up / down | Zoom in (×2) / out (×1/2) at the cursor |
| Right-click | Zoom out (×1/1.2) |
| Right-drag a box | Zoom in to the selected region |
| Middle-drag | Pan |
| Move the mouse (no button) | Read off the (hkl)/[uvw] under the cursor — useful for indexing a measured spot (also in the lower hemisphere) |

A left-drag on the 2-D net rotates the **crystal**; the rotation state is shared across all windows. <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + arrow keys also rotate the crystal (see the [main window](0-main-window.md#keyboard-mouse-shortcuts)).

The sphere shown with **3D view** uses ReciPro's standard [OpenGL view navigation](21-shortcuts.md), which changes only the viewpoint, not the crystal orientation.

The window's **Shortcut hints** menu also lists these operations.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Main area

The stereonet projection of the selected crystal's crystal planes, direction indices, and Kikuchi lines is displayed.

---

## File menu

Saves, copies or prints the stereonet. A pasted metafile (vector format) lets you edit fonts and line widths in PowerPoint or other vector editors.

| Menu item | Description |
|-----------|-------------|
| Save image ▸ As image (PNG format) / As metafile (EMF/SVG/PDF) | Save as a raster image (PNG) or a vector file (EMF, SVG or PDF, chosen with the file type in the save dialog) |
| Copy to clipboard ▸ As image / as metafile (EMF) | Copy the stereonet |
| Save movie ▸ Stereonet / 3D | Save a rotation movie (MP4) of the stereonet or of the 3-D view, using the same Movie setting dialog as the [Structure Viewer](5-structure-viewer.md#file-menu) (rotation only) |
| Page setup / Print preview / Print | Print the stereonet |

---

## Mode

![Mode](../assets/cap-en-auto/FormStereonet.panel3.groupBoxMode.png)

### Projection target

Select what to project onto the net.

- **Axes** : projects direction indices \([uvw]\).
- **Planes** : projects crystal-plane normals \((hkl)\).
- **Kikuchi line pairs** : projects Kikuchi-line pairs.

### Projection scheme

| Method | Description |
|--------|-------------|
| **Equal-angle** (Wulff / stereographic) | Preserves local angles at the intersections of projected curves but not solid angle. Used to read the angles between axes or planes: read the angle between two poles on the Wulff net, along the great circle through both of them. |
| **Equiarea** (Schmidt / equal-area / Lambert) | Preserves the solid-angle (area) of each region but distorts angles. Preferred for statistical pole figures where relative density matters. |

### Hemisphere

Choose whether the directions on the **Upper** or the **Lower** hemisphere are projected. Upper is the $+Z$ side (toward the viewer, see [Appendix A1.1](appendix/a1-coordinate-system/1-orientation.md)). With **Lower**, the $Z$ component of every direction is inverted before projection, and the points are drawn as **open circles** instead of filled ones.

### Display options

- **Draw index labels**: show/hide the index labels.
- **Apply structure factors to intensity**: when **Planes** or **Kikuchi line pairs** is selected, weight each item by its structure factor (set the wave source and wavelength in the [Wave tab](#wave)). The weight is $I_{\mathrm{rel}} = |F_{hkl}|^2 / \max|F|^2$ over the displayed set: in **Planes** mode the point radius is multiplied by $\sqrt{I_{\mathrm{rel}}}$ (i.e. $\propto |F_{hkl}|$); in **Kikuchi line pairs** mode the line opacity is $I_{\mathrm{rel}}$.
- **Anomalous dispersion**: include the X-ray anomalous-dispersion terms $f'$, $f''$ in the structure factors. Enabled only for X-rays and in **Planes** / **Kikuchi line pairs** mode.

> For hexagonal crystals and trigonal crystals in hexagonal axes, Miller–Bravais (4-index) notation can be enabled from **Options ▸ Use Miller-Bravais (hkil) index** in the main window.

---

## Indices

![Indices](../assets/cap-en-auto/FormStereonet.panel3.groupBoxIndices.png)

Sets which crystal planes / axes are drawn.

### Range mode

Specify the range of each index of \([uvw]\) or \((hkl)\) as a ± value; for example, 2 covers −2 to 2. Only indices whose greatest common divisor is 1 are projected, grouped into sets of crystallographically equivalent indices.

### Structure factor mode

Available only for **Planes** and **Kikuchi line pairs**. Projects the planes with the largest $|F_{hkl}|^2$ for the current wave source. **Top** sets a target number of planes. Equivalent planes are counted individually but added as complete groups, so the total can exceed the target. In **Planes** mode, only the strongest of the reflections in the same direction is shown (for example, 222 is skipped when 111 is stronger).

### Specified mode

Specifies particular axes or planes individually. Type an index and press **Add** to register it, or **Remove** to delete it. When **include equivalent indices** is checked, all crystallographically equivalent indices are drawn as well.

### Colour / Size

Set the **colour** and **size** of the plotted points. Tick **Rotate color** to colour-code each set of equivalent axes/planes differently.

---

## 3D Options

![3D Options](../assets/cap-en-auto/FormStereonet.panel3.panel3DOptions.png)

Shown when **3D view** is ticked; the 3-D sphere appears to the right of the net.

- **Reset view**: return the 3-D view to the default direction and zoom.
- **Label**: draw index labels in 3-D. Directions are labelled [uvw]; the four-index form (with **Use Miller-Bravais (hkil) index** on) is used only for planes and Kikuchi lines.
- **Hemisphere**: draw only the poles on the upper ($Z>0$) hemisphere.
- **Stereonet**: draw the projection plane (net) in 3-D, with the projected points of the upper-hemisphere poles.
- **Sphere outline**: draw the latitude/longitude grid of the sphere.
- **Projection lines** (with **Stereonet** on): draw the auxiliary projection lines of each upper-hemisphere pole — a straight line from the south pole $(0,0,-1)$ to the pole for Wulff, an arc for Schmidt.
- **Depth fade**: strength of the depth fading of the 3-D view.

---

## Tab menu

### Appearance

![Appearance tab](../assets/cap-en-auto/FormStereonet.tabControl.tabPage1.png)

#### Outline

How the bounding circle and the latitude/longitude grid are drawn. Pick **Equator** or **Pole**, toggle **1° lines**, choose the **Background** colour and the **90° / 10° / 1°** grid colours, and adjust the **Line width** with the track bar.

#### Index labels

- **Size** : size of the index labels.
- **Specify color** : use a single fixed colour for all index labels instead of the per-spot colour.
- **Delimiter** : character placed between the indices in each label: **None** (e.g. 100), **Space** (1 0 0), or **Comma** (1,0,0).

#### Kikuchi line mode

- **Point size** : size of the plotted points.
- **Point** / **Label** — colours of the points and their labels.

### Great circle

![Great circle tab](../assets/cap-en-auto/FormStereonet.tabControl.tabPage2.png)

Draw great circles (small circles are not supported). A great circle is the locus of the normals of the planes in a zone. Specify it by **Zone axis index** \([uvw]\) or by **Zone defined by two planes** (the cross product of the two Miller-index triples gives the zone-axis indices). Use **Add** / **Remove** to edit the list; unticking an entry hides that circle. The colour and line width are also configurable. The projection method and hemisphere follow [Mode](#mode).

### Wave {#wave}

![Wave tab](../assets/cap-en-auto/FormStereonet.tabControl.tabPage4.png)

Sets the wave source (X-ray / electron / neutron) and the wavelength or energy used to compute the crystal structure factors (**Apply structure factors to intensity** in [Mode](#mode)). Used only when **Planes** or **Kikuchi line pairs** is the projection target. In **Kikuchi line pairs** mode the wavelength also sets the Bragg angle, i.e. the separation of each line pair.

---

## See also

- [Main window](0-main-window.md)
- [Rotation geometry](4-rotation-geometry.md)
- [Structure viewer](5-structure-viewer.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Basic coordinate system & crystal orientation](appendix/a1-coordinate-system/1-orientation.md)
