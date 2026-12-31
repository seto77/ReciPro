# Structure Viewer

**Structure Viewer** draws the structure of the selected crystal as a three-dimensional image using OpenGL.

![Structure Viewer](../assets/cap-en-auto/FormStructureViewer.png)

---

## Keyboard & mouse shortcuts

The main 3-D view uses ReciPro's standard [OpenGL view navigation](21-shortcuts.md). A left-drag acts differently on the two small gizmos: the **crystal-axes** box (bottom-left) and the **light-direction** box (top-left).

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copy the rendered image to the clipboard |
| Left-drag the main view | Rotate the model |
| Left double-click an atom | Show the coordinates of the clicked atom and the distances and bond angles of the neighbours around it (only displayed atoms can be picked) |
| Right-drag up/down, or Mouse wheel | Zoom |
| Middle-drag | Pan |
| <kbd>CTRL</kbd> + Right-drag up/down | Change the camera distance (perspective mode only) |
| <kbd>CTRL</kbd> + Right double-click | Toggle orthographic / perspective projection |
| Left-drag the **crystal-axes** gizmo | Rotate the model (no in-plane spin) |
| Left-drag the **light** gizmo | Change the lighting direction |

<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + arrow keys also rotate the crystal (see the [main window](0-main-window.md#keyboard-mouse-shortcuts)).

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Main area

The 3-D crystal structure, drawn together with the light-direction gizmo (top-left), the crystal-axes gizmo (bottom-left) and the atom legend (right).

- **Size (W×H)** (top right of the window): the pixel size of the 3-D view. The window is resized to match, and saved and copied images have this size.
- **ProjWidth**: the width of the projected view in nm. A smaller value zooms in; it stays synchronized with right-drag / wheel zooming.

---

## Menu bar

![Menu bar](../assets/cap-en-auto/FormStructureViewer.panelTop.menuStrip1.png)

### File menu

| Menu item | Description |
|-----------|-------------|
| Save image ▸ Main image / Legend / Crystal axes / Light direction | Save the main view, the atom legend or one of the gizmos as PNG |
| Copy image to clipboard ▸ Main image / Legend / Crystal axes / Light direction | Copy the image (Ctrl+Shift+C copies the main view) |
| Save movie ▸ Main image / Crystal axes | Save a rotation/translation movie of the main view or of the crystal-axes gizmo as MP4 (speed, duration, fps, quality and so on) |
| Export 3D model (3MF/STL/GLB)... | Export the displayed structure for 3D printing or on-screen viewing |

**Tools** menu: **I like VESTA** (same as the *Like Vesta* toolbar button) and **Enable DDP** (shows/hides the *Dual Depth Peeling* entry in [Transparency mode](#transparency-mode)).

**Shortcut hints** menu: a list of the keyboard and mouse shortcuts.

**Save movie** opens the Movie setting dialog below. A movie can rotate the view, translate the projection center, or do both at once — tick **Rotation** and/or **Translation**:

- **Rotation**: rotates the view at **Speed** (°/s; negative values reverse the direction) about the **Current projection** (tilt direction picked with the arrow buttons), a **Direction index** [uvw], or the normal of a **Lattice plane** (hkl). The axis is taken from the crystal orientation at the moment **OK** is pressed. With Miller–Bravais indices on, four indices are used only for **Lattice plane**.
- **Translation**: moves the projection center along the **Direction index** [uvw] at **Speed** (lattice periods per second). It appears only when the dialog is opened from the Structure Viewer, and while it is enabled **Direction index** is the only direction mode.

Set the movie length (**Duration**), the frame rate (**FPS**, 1–120), the encoder quality (**Quality**, 1–100; higher values give a larger file) and the codec (**H264** / **H265**), and press **OK** to generate an MP4 file. **Include final frame** appends one extra frame at t = Duration. The encode-speed list currently has no effect on the encoding.

![Movie setting dialog](../assets/cap-en-auto/FormMovie.png)

#### Export 3D model (3MF/STL/GLB)

Exports the displayed structure for 3D printing (3MF or STL) or on-screen viewing (GLB). Only closed solids are exported: atoms (spheres and ellipsoids), bonds (cylinders) and coordination polyhedra. Atom labels, bound planes, lattice planes and symmetry-element symbols are not. The unit cell frame is exported as cylinders (with spheres at the corners) only when you tick the option below. **Clip objects by bound planes** is not applied: objects crossing the bound planes are exported whole.

![Export 3D model dialog](../assets/cap-en-auto/FormExport3DModel.png)

The top of the dialog reports the number of objects and triangles, and the real size of the model (**Model size**, nm).

**Scale** : how the output size is decided

- **Fit largest dimension** : scales the model automatically so that its longest edge (including the cylinders of the unit-cell and polyhedron edge frames) reaches the length you give (5–500 mm, 80 mm by default).
- **Fixed scale** : give the scale (mm/nm) directly. Use this to build several crystals at the same scale so they can be placed side by side.
- The line below shows the resulting scale and the output dimensions (**Output size**, mm).

**Include** : which elements to include in the exported model

- **Atoms** / **Bonds** / **Polyhedra** : only the kinds currently displayed can be selected; an unticked kind is left out of the export but stays on screen.
- **Polyhedra: solid faces** / **edges, dia.** : export coordination polyhedra either as solid bodies with faces, or as an edge frame (cylinders plus spheres at the vertices, 2.0 mm (3MF/STL) by default) that leaves the atoms inside visible.
- **see-through mesh: bar dia. / pitch** : the edge frame plus a grid of thin bars on each face (bar diameter 0.8–5.0 mm, 1.2 mm by default; pitch 1.5–20 mm, 5.0 mm by default).
- **Unit cell edges as cylinders, dia.** : include the unit cell frame, replaced by cylinders of the given diameter (2.4 mm (3MF/STL) by default). This box is ticked by default whenever the cell frame is displayed.

**Printability** : print soundness

- **Thicken bonds thinner than** : bonds thinner than the given diameter (1.2 mm by default) in the output are thickened to it, so that they do not snap. If this is off and a bond is too thin, a warning appears in red.

**Format** : file format

- **STL (single color)** : a single-colour binary STL.
- **3MF (parts colored by element)** : 3MF with the parts coloured by element; the colour names carry the element names.
- **GLB** : a glTF model with colours and transparency, exported in the current orientation for PowerPoint, the web or AR. **Printability** settings are disabled. Selecting GLB changes the default diameters of the unit-cell and polyhedron edges to 0.6 mm each; values you entered are kept.

**Save...** asks for the file name. After the export, the triangle count, output dimensions and scale are logged in the information box at the bottom left.

---

## Tab menu

### Bounds defined by cell

Specify the drawing range of the crystal. The radio buttons at the top switch between two modes.

![Bounds tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

The drawing range is given in fractional coordinates along *a*, *b* and *c* (1 = one unit cell).

- **Center**: offset of the centre of the drawing range from the [Projection center](#projection-center) (positive values move it toward +*a*, +*b*, +*c*). The drawn range is (projection center + Center) ± Range.
- **Range (±)**: half-width of the drawing range. For example, 0.5 draws one unit cell along that axis.
- **Preset buttons** on the right give frequently used values (e.g. 1×1×1 cell, 2×2×2 cell).

### Bounds defined by crystal planes

![Bounds by crystal planes](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

The drawing area is bounded by a set of crystal planes. If the planes do not define a closed region, ReciPro adds a near-spherical polyhedron centred on the [projection center](#projection-center) to close it.

#### Bound list

All bound planes registered for the current crystal. Use **Add / Replace / Delete** to manipulate the list; the leftmost checkbox temporarily disables a plane.

> To save the changes in the crystal list, you must also press **Add** or **Replace** in the **Main Window**. Otherwise they are lost when you select a crystal in the main window again. This also applies to changes of atoms and bonds.

#### H k l indices

Set the bound plane by its Miller index. The checkbox includes crystallographically equivalent planes generated from the selected (*hkl*).

#### Distance from proj. center

The distance from the [projection center](#projection-center) (not from the origin of the cell) to the bound plane, entered either as a multiple of the *d*-spacing of the selected (*hkl*) (**d×** box) or in Å (the box in parentheses); the two boxes are linked. Each plane lies on the +**g** side of the projection center (along its (*hkl*) normal), and the side containing the center is drawn.

- **Translation** (Å): moves the whole region bounded by the planes by this amount along the normal of the specified (*hkl*) (positive values toward +**g**). It also works with a single plane.
- **Max dist. (proj. center)** (Å): radius of the polyhedron added when the planes do not enclose a region (see above).
- **Update immediately**: apply edits of the selected plane without pressing **Replace**.

#### Show bounding planes / Opacity

Show or hide the bound planes themselves, and set their **Opacity** from 0 (fully transparent) to 1 (fully opaque).

#### Clip objects by bound planes

If checked, only the inside of the bounds is rendered; atoms, bonds, and polyhedra that intersect the bounds are clipped.

#### Hiding atoms

Turn off the **Atoms** toolbar button. Bonds and polyhedra disappear as well, which is useful when only the cell or lattice planes need to be shown.

### Atoms

![Atoms tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Sets the atoms and how they are drawn.

#### Atom list

The list of atoms in the crystal. Use **Add / Replace / Delete** to manipulate the list; the leftmost checkbox temporarily hides an atom. Save the changes as described in [Bound list](#bound-list).

#### Element & position

- **Label**: free-text label for the atom (used in legends and tooltips).
- **Element**: chemical element / ionisation state.
- **X, Y, Z**: fractional coordinates. Real numbers in 0–1, or fractions such as `1/2` or `2/3`.
- **Occ**: occupancy, a real number 0–1.

#### Origin shift

![Origin shift](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Shifts every atom by the same fractional offset. Press a preset button (for example, to swap origin choice 1 / 2 for the same space group), or enter (Δx, Δy, Δz) and press **Apply custom shift**.

#### Appearance

![Appearance](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Per-atom radius, colour, and material.

- **Radius**: drawn atomic radius.
- **Color**: surface colour.
- **Material**: texture / material properties used by the OpenGL shader.
- **Apply to same element** : copies the current radius, colour, material and label visibility to all atoms of the same element.

### Bonds & Polyhedra

![Bonds tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Defines the bonds and coordination polyhedra.

#### Bond list

All bond/polyhedron rules registered for the crystal. Use **Add / Replace / Delete**; the leftmost checkbox temporarily disables an entry. Save the changes as described in [Bound list](#bound-list).

#### Bond property

- **Show bonds**: draw the bonds of this rule (the check box above the bond settings).
- **Bonding atoms** **(center)** - **(vertex)**: element species at the two ends of the bond; for a polyhedron, the centre atom and the vertex atoms.
- **Length between** … **-** … (Å): lower and upper limits of the bond length.
- **Radius** (Å): drawn bond thickness (cylinder radius).
- **Opacity**: bond opacity (0 = transparent, 1 = opaque).

#### Polyhedron property

- **Show polyhedron**: when checked, the polyhedron defined by the current bond is drawn (only if the centre/vertex set is geometrically valid).
- **Show inner bonds**: with **Show polyhedron** on, draw the bonds from the centre to the vertices (they also need **Show bonds**).
- **Show center atom**: show/hide the centre atom.
- **Show vertex atoms**: show/hide the vertex atoms. A hidden centre or vertex atom is still drawn when another displayed polyhedron shows it, or when it ends a bond of a definition without a polyhedron.
- **Opacity**: face opacity (0 = transparent, 1 = opaque).
- **Show edges**: draw the edges connecting the vertices.
- **Width**: line width of the edges in pixels (1–5). Values below 1 saved by older versions are drawn as 1 px.
- Bonds take the colours of the atoms at their two ends, and polyhedra the colour of their centre atom (atom colours are set in the [Atoms](#atoms) tab).

### Unit cell

![Unit cell tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Translation

Shifts the origin of the drawn unit cell from the crystal origin, in fractional coordinates; positive values move it toward +*a*, +*b*, +*c*. Setting the [Projection center](#projection-center) to $(x, y, z)$ sets the translation to $(x-0.5,\ y-0.5,\ z-0.5)$.

#### Show cell plane

Draws the six faces that bound the unit cell.

#### Show cell edge

Draws the unit-cell edges.

**Show unit cell** (= the *Unit cell* toolbar button) switches the whole cell on/off. Face and edge colours can be set for **All planes** / **All edges** at once or for **Each plane** / **Each edge** (*a*, *b*, *c* separately); **Edge width** sets the line width and **Opacity** the face opacity.

#### Show subcell

Draws grid lines that divide the cell into the numbers of parts given in the **a**, **b**, **c** boxes (1–10 each), on the faces and inside the cell. The lines take the edge colour, half the edge width (at least 1 px) and opacity 0.5, and are shown independently of **Show cell edge**. They are not included in the 3D-model export.

### Lattice planes

![Lattice plane tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Draws lattice planes given by their Miller index.

#### H k l indices

Specify the lattice plane by its Miller index. The checkbox includes the crystallographically equivalent planes.

#### Translation

Shift the drawn lattice planes along their normal by a fraction of the *d*-spacing (**× d**, −0.5 to 0.5); positive values move them along the unit normal **g** (the planes lie at **g**·**r** = (*m* + T)*d*). Values saved in crystal lists by earlier versions are drawn on the opposite side (0 and ±0.5 look the same). One plane is drawn per *d* within the drawing range. The planes are fixed to the crystal lattice: at 0 they pass through the lattice points, and they move with the structure when the [Projection center](#projection-center) changes.

### Coordination

![Coordinates tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Shows the atoms coordinating a chosen atom.

#### Table (left side)

The species and distances of the atoms around the target atom, which is selected from the dropdown above the table.

#### Graph (right side)

Histogram of the data in the table. Adjust **Half-width** (the half width *w* of each bar, which covers *d* ± *w*) until the bars separate the coordination shells; this gives a visual estimate of the coordination number.

### Information

![Information tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Rendering log (frame time, GPU info) and basic information about the selected atom.

### Projection

![Projection tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Projection

- **Orthographic**: parallel projection (viewpoint at infinity).
- **Perspective**: the viewpoint distance is set by the slider.

#### Depth fading out

Fades distant objects toward the **background colour** (**Depth fade**). Objects closer than **Near** keep their own colour, objects farther than **Far** take the background colour, and objects in between are interpolated linearly (the opacity is not changed). **Near** and **Far** are given in Å.

#### Projection center

Sets the centre of projection to the specified coordinates. Turn on **Custom** to enter arbitrary coordinates (−1 to 1). A **Translation** movie (see the [File menu](#file-menu)) drives these values automatically and folds each coordinate into −0.5 to +0.5.

#### Rendering quality

Mesh subdivision and anti-aliasing. Higher quality is slower.

#### Transparency mode

Algorithm used for translucent atoms and polyhedra.

- **Approximate (Z depth sorting, OpenGL 4.1+)**: fast but can be inaccurate when many translucent objects overlap.
- **High quality (dual depth peeling, OpenGL 4.1+)**: order-independent transparency. Shown only when **Tools ▸ Enable DDP** is on (on by default when PPLL is not available). The number of peeling passes follows the [Rendering quality](#rendering-quality) setting.
- **High quality (per-pixel linked list, OpenGL 4.3+)**: exact order-independent transparency, calculated for each pixel. Shown only when the GPU supports OpenGL 4.3. Slow; a discrete GPU is recommended.

### Symmetry Elements

Draws the space-group symmetry elements onto the 3D model. Each class can be shown/hidden independently:

- **Symmetry axes**: **Rotations**, **Screws**, **Rotinversions**
- **Planes**: **Mirrors**, **Glides**
- **Inversion centers**

**Show symmetry elements** (= the **Sym. elems.** toolbar button) switches all of them on/off. For each group you can adjust the symbol size (%) and colour, and for axes and planes also the line width.

### Misc.

![Misc tab](../assets/cap-en-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Accessory controls**: the display sizes of the light ball, axes and legend. **Group by element** toggles the legend display.
- **Bonded atoms**: **Show bonded atoms even if they are outside the boundaries** also draws atoms outside the drawing range when they are bonded to atoms inside it.
- **Label**: settings of the atom labels in the 3-D view — **Show label**, **Font size**, **White edge**, and the label colour (**Use material color** or **Use fixed color**). Clicking an entry of the atom legend toggles the labels of that atom (or element, with **Group by element**) individually.

---

## Toolbar

![Toolbar](../assets/cap-en-auto/FormStructureViewer.toolStrip1.png)

| Button | Description |
|--------|-------------|
| Axes | Show axis orientation (size = lattice constant) |
| Light | Set light direction |
| Legend | Atom legend |
| Atoms | Show/hide the atoms; hiding them also hides bonds, polyhedra and labels |
| Labels | Toggle atom labels |
| Unit cell | Toggle the whole unit cell, including faces, edges and subcells |
| Sym. elems. | Toggle the symmetry elements |
| Reset rotation | Return to the initial orientation |
| Like Vesta | Switch to a VESTA-style appearance: atom colours and radii are reset, and the bond list is **replaced** by the default bonds |

---

## See also

- [Main window](0-main-window.md)
- [Crystal database](1-crystal-database.md)
- [Symmetry information](2-symmetry-information.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Keyboard & mouse shortcuts](21-shortcuts.md)
