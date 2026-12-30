# Symmetry Information

**Symmetry Information** displays details of the space group of the selected crystal, with diagrams of the symmetry elements and general positions in the style of *International Tables for Crystallography* Vol. A.

![Symmetry Information](../assets/cap-en-auto/FormSymmetryInformation.png)

The window is divided into a space-group identity area (top left), a calculation/table area with tabs (top right), and two schematic diagrams (bottom).

!!! tip "Symmetry theory (Appendix A4)"
    How to read the space-group symbols and the diagrams, the terms on the **Properties** tab, and the group–subgroup relations shown by **Group relations…** are explained in **[Appendix A4. Symmetry and Space Groups](appendix/a4-symmetry-space-groups/index.md)**.

---

## Keyboard & mouse shortcuts

This window has no special key or mouse combinations. <kbd>F1</kbd> opens this manual page.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Space-group identity

The top-left panel lists, for the current space group:

- **Number** (1–230) and the setting index
- **Crystal system**
- **Point group** : Hermann–Mauguin (HM) and Schoenflies (SF) symbols
- **Space group** : HM short symbol, HM full symbol, SF symbol, and **Hall symbol**

---

## Geometrics calculation

![Geometrics calculation](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageGeometrics.png)

Enter two crystal planes \((h_1, k_1, l_1)\), \((h_2, k_2, l_2)\) or two direction indices \([u_1, v_1, w_1]\), \([u_2, v_2, w_2]\) to obtain (lengths in Å, angles in degrees):

- the d-spacing of each plane / the length of the lattice vector of each direction,
- the angle between the two planes (or two axes),
- the angle between the normal of plane 1 and axis 1, and between the normal of plane 2 and axis 2 (90° when the axis lies in the plane),
- **The axis parallel to both planes** (the zone axis [*uvw*] of the two planes) and **The plane containing both axes** (the plane (*hkl*) that contains the two axes). The signs follow [*uvw*] = (*h*₁*k*₁*l*₁) × (*h*₂*k*₂*l*₂) and (*hkl*) = [*u*₁*v*₁*w*₁] × [*u*₂*v*₂*w*₂].

---

## Wyckoff positions

![Wyckoff positions](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageWyckoff.png)

Lists every Wyckoff position with its multiplicity (**Mult.**), Wyckoff letter (**Wyck. Let.**), site symmetry (**Site sym.**), and **Coordinates** (up to four per row; longer lists continue on the following rows). The first entry (highest multiplicity) is the general position. For centred lattices, the centring translations are shown in the header row; for R groups in hexagonal axes these are the obverse setting, (0,0,0)+, (2/3,1/3,1/3)+ and (1/3,2/3,2/3)+.

---

## Conditions

![Conditions](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageConditions.png)

The reflection conditions due to lattice centring, screw axes and glide planes. Each row has three columns: **Indices** (the reflection class, e.g. $hkl$, $h0l$, $00l$), **Condition** (e.g. $h+k=2n$), and **Element** (the lattice centring or symmetry element responsible). *No Condition* is shown when there is none.

---

## Operations

![Operations](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageOperations.png)

Lists every symmetry operation of the general position (including lattice-centring translations) as a coordinate triplet, a Seitz symbol, and a geometric type (e.g. *"3-fold rotation"*, *"c-glide plane"*, *"screw axis"*). **Copy (CIF)** copies the full list to the clipboard as a CIF `_space_group_symop_operation_xyz` loop.

→ See **[Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-operations-operations-tab)** for how to read these three notations.

---

## Properties

![Properties](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageProperties.png)

Shows the group-theoretical classification of the current space group (general-position multiplicity, point-group order, centrosymmetric, Sohncke, symmorphic, polar direction, enantiomorphic partner, crystal family/lattice system/Bravais type, arithmetic crystal class, Patterson symmetry) and the physical properties allowed by its symmetry (pyroelectric/ferroelectric, piezoelectric, second-harmonic generation, optical activity).

→ See **[Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#group-theoretical-classification-properties-tab)** for what each term means.

---

## Settings

![Settings](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageSettings.png)

Lists every origin/axis setting with the same IT number as the current space group, with its HM and Hall symbols; the current setting is marked. Selecting a row does not change the crystal.

---

## Symmetry-element & general-position diagrams

![Symmetry-element & general-position diagrams](../assets/cap-en-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

- **Symmetry elements (left)**: rotation/screw axes, mirror/glide planes, and inversion centres/rotoinversion points are drawn with the conventional graphical symbols.
    - For the \(F\) lattice of the cubic system, only the upper-left quarter of the projected cell is shown (see [Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-element-diagram)).
    - The symmetry elements can also be drawn on the 3D model in the [Structure Viewer](5-structure-viewer.md).
- **General positions (right)**: the general equivalent positions are plotted as circles (a comma denotes a mirror image), each annotated with its height along the projection axis (`+`, `−`, `½+`, …; see [Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)).
    - The test point $(x,y,z)$ is set with the **a** / **b** / **c** boxes next to the **Copy** button (range −1 to 1, step 0.01). It returns to the default of the point group whenever the point group changes.
    - For the cubic system, auxiliary lines connect the three circles related by a three-fold rotation axis.

Controls (the **Options** panel at the bottom of the window, and the **Copy** button above each diagram):

- **Direction** (`a` / `b` / `c`) : the crystal axis to project along. It is selectable only for orthorhombic space groups (default `c`); monoclinic groups use the unique axis, and all other crystal systems `c`.
- **Copy** : copies each diagram to the clipboard in the format selected with **Copy format** (vector **emf** / raster **bmp**); emf can be ungrouped and edited in PowerPoint.
- **Group relations…** opens a browser for the maximal subgroups and minimal supergroups of the current space group ([Appendix A4.2](appendix/a4-symmetry-space-groups/group-subgroup-relations.md)).

---

## See also

- [Crystal database](1-crystal-database.md)
- [Structure viewer](5-structure-viewer.md)
- [Stereonet](6-stereonet.md)
- [Rotation geometry](4-rotation-geometry.md)
- [Main window](0-main-window.md)
- [Appendix A4. Symmetry and Space Groups](appendix/a4-symmetry-space-groups/index.md)
