# Crystal Database

The **Crystal Database** searches and imports crystal structures from two sources, selectable (also together) with the **AMCSD** and **COD** check boxes:

- **AMCSD** : the bundled [American Mineralogist Crystal Structure Database](https://www.rruff.net/) (more than 20,000 structures).
- **COD** : the [Crystallography Open Database](https://www.crystallography.net/cod/). It is not bundled with the installer; the file is downloaded automatically on first use, and again whenever the file on the server is newer.

Please cite the following references when using them.

When using **AMCSD**:

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

When using **COD**:

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Crystal Database](../assets/cap-en-auto/FormCrystalDatabase.png)

---

## Keyboard & mouse shortcuts

<kbd>F1</kbd> opens this page. <kbd>ENTER</kbd> in any search field runs the search, like the **Search** button.

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Table

![Crystal Database Table](../assets/cap-en-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Displays the crystals matching the search criteria. Click a row to load the crystal into **Crystal information** in the main window. Press **Add** there to append it to the **Crystal list**, or **Replace** to overwrite the selected entry.

---

## Search options

![Search options](../assets/cap-en-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Enter the criteria and press the **Search** button or the <kbd>ENTER</kbd> key. Only crystals that satisfy all the ticked criteria are listed.

### Name

Free-text match against the crystal name (partial, case-insensitive).

### Elements {#element}

Press the **Periodic table** button to open the element selector. Each click on an element button moves to the next state:

- **may or not include** (default — yellow)
- **must include** (blue)
- **must exclude** (red)

A crystal must contain every *must include* element and none of the *must exclude* elements; entries without atom data are excluded while the **Elements** criterion is on. The three buttons at the top set every element to the same state in one click.

### Reference

Free-text match (partial, case-insensitive) against the publication metadata: paper title, journal name, and author list.

### Crystal system

Restrict the search to a specific crystal system (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). The first item, *Unknown*, applies no restriction.

### Cell parameter search

![Cell parameter search](../assets/cap-en-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Enter target lattice constants *a*, *b*, *c* (Å) and *α*, *β*, *γ* (°) and the acceptable errors: one relative tolerance (±%) common to *a*, *b*, *c*, and one absolute tolerance (±°) common to the angles. A value of 0 means that parameter is ignored.

### d-spacing

Enter up to three *d*-spacings (Å; tick each one to use it), each with a relative tolerance (±%). A crystal matches when every entered value agrees with one of its strongest reflections (up to 16, ranked by X-ray powder intensity at λ = 1.54 Å). With **Ignore scattering factor** checked, the values are instead compared with all geometrically possible *d*-spacings of the unit cell (including systematically absent reflections); this is useful when only the peak positions are known.

### Density

Filter by mass density (g/cm³) within a relative tolerance (±%).

---

## See also

- [Main window](0-main-window.md)
- [Symmetry information](2-symmetry-information.md)
- [Beam interaction](3-beam-interaction.md)
- [Structure viewer](5-structure-viewer.md)
