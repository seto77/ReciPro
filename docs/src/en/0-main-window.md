# Main Window

This window opens when ReciPro starts. Here you select the crystal, control its rotation, and open the other functions.

![Main Window](../assets/cap-en-auto/FormMain.png)

| Area | Location | Description |
|------|----------|-------------|
| **Menu bar** | Top | File operations, options, help |
| **Rotation control** | Left | View/set crystal orientation |
| **Crystal list** | Upper centre | Select and manage crystals |
| **Crystal information** | Lower centre | Edit lattice parameters, symmetry, atoms |
| **Functions** | Right | Launch simulation/analysis windows |

---

## Keyboard & mouse shortcuts {#keyboard-mouse-shortcuts}

The crystal rotation shortcuts also work in the Structure Viewer, Stereonet, Diffraction Simulator and Spot ID v1.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + arrow keys | Rotate the crystal one step in that direction (hold two arrows for a diagonal) |
| Hold <kbd>CTRL</kbd> while ReciPro starts | Start with OpenGL disabled (recovery for graphics problems; this launch only, not saved) |
| Right double-click the orientation widget (bottom-left, under *Current orientation*) | Copy the widget image to the clipboard |
| Single-click a function button | Open / close that window (a minimised window is restored instead of closed) |
| Double-click a function button | Force the window visible and bring it to the front |
| Drop a file on the window | Load a crystal list (`.xml`, `.out`; asks whether to replace or append) or a crystal (`.cif`, `.amc`) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Open the (experimental) GUI-capture tool for the active window |

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Basic Workflow

1. Select the target crystal in **Crystal list**. To use a CIF/AMC file, drag and drop it into **Crystal information**.
2. If you edit lattice parameters or atom positions, press **Add** or **Replace** so the changes are written back to the crystal list.
3. Set the crystal orientation in **Rotation control** using a zone axis, crystal plane, Euler angles, or mouse dragging.
4. Open the desired tool from **Functions**. The calculation windows use the currently selected crystal and orientation.

---

## File menu

### File

| Menu item | Description |
|-----------|-------------|
| Load crystal list (replace current list)... | Load a crystal-list file (`*.xml`, `*.out`), replacing the current list; a dialog lets you choose which crystals to load |
| Load crystal list (add to current list)... | Load a crystal-list file and append it to the current list (with the same selection dialog) |
| Reset to initial crystal list | Reload the crystal list ReciPro ships with |
| Import crystal from CIF or AMC... | Load a single crystal from a CIF / AMC file |
| Save crystal list... | Save the current crystal list (a dialog lets you choose which crystals to write) |
| Export the selected crystal as CIF... | Save the selected crystal in CIF format |
| Clear all crystals | Remove every crystal from the list |
| Exit | Close the application |

### Options

| Menu item | Description |
|-----------|-------------|
| Show tooltips | Show or hide the tooltips in every window; the setting is kept for the next start |
| Dark mode | Switch between light and dark colour themes. Save your work before confirming the required restart |
| Use Miller-Bravais (hkil) index | Use 4-index notation for hexagonal crystals and trigonal crystals in hexagonal axes throughout the app |
| Use ionic scattering factors | Use the ionic electron scattering factors (Peng) of the ions assigned to the atoms in the dynamical (Bloch-wave) electron calculations, including Kikuchi profiles. When unchecked, neutral-atom factors are used. Only the elastic coefficients $U_g$ change: TDS absorption and the TDS sources of Kikuchi and EBSD calculations always use neutral-atom factors. If the unit cell is not charge-neutral ($\Sigma q \neq 0$), the $g \neq 0$ monopole term is dropped and only the finite (screened-ion) part is used (a notice is shown when the option is switched on) |
| Use the full displacement tensor for absorption (SAED, HRTEM, PED, CBED, STEM) | For atoms with anisotropic displacement parameters, calculate the absorption by thermal diffuse scattering from the full displacement tensor (on by default). LACBED and the dynamical refinement of Spot ID are included. When unchecked, the B value along each reflection is used, and the absorption matrix can have unphysical negative eigenvalues. The EBSD simulation and crystals with only isotropic displacement parameters do not change. Calculate HRTEM, CBED, STEM and potential images again after switching. For the formulas and the effect on STEM and EDX, see [Dynamical calculation](appendix/a3-bloch-wave/calculation.md) |
| Accept external macro commands (named pipe) | Listen on the named pipe `ReciPro.Macro.v1` and run macros sent by external programs — see [External control](20-macro/3-external-control.md) |
| AI integration (MCP)… | Set up [AI assistant integration](20-macro/4-ai-mcp.md) |
| Reset registry settings on exit (effective after restart) | Reset settings on next restart (registered macros are kept) |
| Disable Crystallography.Native library (requires restart) | Fall back to managed code if the native (C++) library fails to load |
| Disable all OpenGL rendering (requires restart) | For older GPUs / remote desktop |
| Disable OpenGL text rendering (requires restart) | Workaround for text-rendering issues on some GPUs |
| (experimental) Capture GUI components | Developer tool for saving GUI screenshots |

### Help

| Menu item | Description |
|-----------|-------------|
| Check for updates | If you accept an update, the installed edition starts the update and the portable edition opens the download page. |
| Hints | Display usage hints |
| Version history | Open the version-history dialog |
| License | Display the MIT licence |
| GitHub repository | Open the ReciPro repository in a browser |
| Report bugs, requests, or comments | Open the GitHub Issues page |
| Help (web) | Open the online manual on GitHub Pages |

### Language

Choose the UI language: English, 日本語 (Japanese), Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 or 한국어. The change takes effect after restarting ReciPro. The online manual opened with <kbd>F1</kbd> or **Help ▸ Help (web)** follows the same setting.

### Macro

**Editor** opens the [Macro](20-macro/index.md) window to automate ReciPro operations with Python-style scripts ([built-in functions](20-macro/1-built-in-functions.md), [examples](20-macro/2-examples.md)). The registered macros are also listed below **Editor**; choosing one runs it directly.


---

## Crystal orientation control

The crystal orientation is shared by all windows, including the diffraction, HRTEM/STEM and EBSD calculations, and defines the crystal direction relative to the incident beam. A short video tutorial is available on the [How to use](appendix/a0-how-to-use.md) page.

### Current orientation

![Current orientation](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Shows the crystal orientation. Left-drag to rotate the crystal. Axes: red = *a*, green = *b*, blue = *c*.

### Reset rotation
Resets to initial: *c*-axis perpendicular to the screen and pointing toward the viewer, projection of the *b*-axis on the screen pointing upward.

### Zone axis
Shows the zone axis [*uvw*] closest to the screen normal. The candidates are the irreducible indices (gcd = 1) with $|u|+|v|+|w|$ up to the limit in the max-UVW box (1–100, default 30); double-click the index label (`[u v w]`) to show or hide that box.

### Euler angles (Z-X-Z)
Set the crystal orientation with **Z–X–Z** Euler angles, applied about axes fixed in the laboratory in the order \(\Psi\) (Z axis) → \(\Theta\) (X axis) → \(\Phi\) (Z axis). See [Rotation Geometry](4-rotation-geometry.md) and [Appendix A1. Coordinate System](appendix/a1-coordinate-system/1-orientation.md) for details.

### Arrows

![Arrows](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

Rotate by angle Step (default 10°). ↺ / ↻ rotate about the screen normal. Check Animation for continuous rotation; Step is then a rate in °/s.

### View along

![View along](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Point a zone axis \([uvw]\) or the normal of a crystal plane \((hkl)\) along the viewing direction (the plane then lies parallel to the screen).

- **Fix**: when checked, subsequent rotations (arrows, mouse drag) are all performed about the specified zone axis or plane normal. Only one of the two **Fix** boxes can be on, and it cannot be checked while the index is 0 0 0.
- **Axis** / **Plane**: places the entered zone axis or plane normal perpendicular to the screen, pointing toward the viewer. If both are set and the axis lies in the plane ($uh+vk+wl=0$), the other one points upward on the screen; otherwise an upward direction is chosen automatically.

---

## Crystal list

![Crystal list](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

The loaded crystals (66 in the default installation). Select one to view its details and use it for calculations. **Right-click a crystal** for a context menu: *Rename*, *Export as CIF*, *Duplicate*, *Delete*.

![Crystal edit buttons](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Button | Action |
|--------|--------|
| Up / Down | Reorder |
| Duplicate | Copy the selected crystal |
| Delete / Clear all crystals | Remove the selected crystal / every crystal |
| Add / Replace | Add to list or replace the selected entry |

---

## Crystal information

Edit lattice parameters, symmetry, and atoms; drag & drop CIF/AMC files to load a structure.

> **Important**: Press **Add** or **Replace** to save changes. Otherwise they are lost when you select another crystal.

![Crystal Control](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

The top of the panel always shows **Name** (crystal name), **Formula** (chemical formula, computed from the atom list), **Z** (number of formula units per unit cell), and **Color** (the display colour in the 3D structure view and in diffraction-profile curves). The **Symmetry info.** and **Beam interaction** buttons open the [Symmetry Information](2-symmetry-information.md) and [Beam Interaction](3-beam-interaction.md) windows.

### Basic info. tab {#basic-info-tab}

![Basic info.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

| Item | Description |
|------|------|
| Cell constants | a, b, c (**Unit**: Å = 10⁻¹⁰ m or nm; kept for the next start) and α, β, γ. Choosing a symmetry constrains them automatically (e.g. a=b=c, α=β=γ=90° for cubic). |
| Symmetry | Choose the **Crystal system**, **Point group**, and **Space group**. Type in the **Search** box to list matching candidates (case-sensitive). |
| Cell volume / Cell mass | The volume is shown in Å³ / nm³ following the **Unit** selection; the mass is in 10⁻²⁴ g. |
| Molar volume / Molar mass / Density | Molar volume (cm³/mol, per formula unit), molar mass (g/mol), and density (g/cm³). Shown **only when atoms have been entered**. |
| Mean Z (number) / Mean Z (mass) / Mean A | Number- and mass-averaged atomic number, and the mean molar mass per mole of atoms (g/mol). Occupancies are included. |
| Show errors | Show the error (±) fields of the cell constants. |
| Change axes/origin setting | Same as the context-menu item **Change the axes/origin setting**. |
| Atom density / Electron density | Numbers of atoms and electrons per unit-cell volume, shown in Å⁻³ / nm⁻³ following the **Unit** selection. |

### Atom info. tab {#atom-tab}

![Atom info.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

Set the species, position, temperature factor, and scattering factor of each atom. Edit the atom list with **Add**, **Replace** (replace the selected row), **Up/Down** (reorder), and **Delete**. The list also shows, for each site, its multiplicity (**Multi.**), Wyckoff letter (**Wyck. Let.**) and site symmetry (**Site sym.**).

| Item | Description |
|------|------|
| Label | Atom label (any identifier). |
| Element | Element (including ionic valence). |
| X, Y, Z | Fractional coordinates (0–1). Fractions such as 1/2 or 2/3 may be entered. |
| Occ | Occupancy (0–1). |

**Coordinates close to a special position**: coordinates in a database, a CIF file or a saved list can miss a special position because of rounding (for example, x, 2x, z written as .098, .197, .238). ReciPro then moves the atom onto the special position when it reads the crystal, so that the same atom is not counted two or three times. It also does so when equivalent atoms would overlap with a total occupancy above 1 and the shift is 0.05 Å or less. Split sites (total occupancy up to 1) and coordinates that you type in are left as they are.

**Overlapping atoms**: some database records place two fully occupied elements on one site. When atoms lie within 0.5 Å of each other and their occupancies add up to more than 1.1, ReciPro lists them and asks whether to continue before an HRTEM, STEM, potential, CBED, ALCHEMI or EBSD master pattern calculation. Dynamical SAED and PED patterns show a warning in the status bar. Hydrogen atoms are not counted, because many records write the H of water or OH at the position of the O.

Right-click an atom row and choose **Show equivalent atom positions** to list all positions generated by the space-group symmetry operations; the **Copy** button copies the list as tab-separated text.

**Origin shift**: adds the same shift to the fractional coordinates of every atom. Choose the sign with **+** / **-**, then press one of the preset vectors, such as (⅛ ⅛ ⅛) or (¼ ¼ ¼). For any other shift, enter the components with their signs and press **Apply custom shift** (the **+** / **-** choice does not apply).

**Atomic displacement (B)** (Debye–Waller / temperature factor):

| Item | Description |
|------|------|
| Notation | Use the U or B notation. Switching converts the displayed values ($B = 8\pi^2 U$). |
| Model | Isotropic or anisotropic. When an atom that has only anisotropic values is switched to isotropic, the equivalent isotropic value is filled in. |
| U##, β## | For the anisotropic case, enter each component: $U_{ij}$ in Å², or in the B notation the dimensionless $\beta_{ij} = 2\pi^2 a^*_i a^*_j U_{ij}$ (the same as B(i,j) in AMCSD files). |

**Scattering factor**: choose the scattering factor used for each atom.

| Radiation | Source / setting |
|-----------|------|
| X-ray | Scattering factors including ionic valence (International Tables for Crystallography, Vol. C). |
| Electron | Neutral atoms use the parameters of Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C; ions those of Peng (1998), *Acta Cryst.* **A54**, 481–485. In dynamical calculations, atoms assigned an ionic charge state are treated as neutral unless **Use ionic scattering factors** is on. |
| Neutron | Neutron scattering lengths. Choose **Natural isotope abundance** or **Custom isotope abundance** (an arbitrary isotope composition). |

### Ref. tab {#reference-tab}

![Ref.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Record the source of the structure: **Note**, **Authors**, **Journal**, and **Title**.

### Context menu (right-click)

The main items shown by right-clicking an empty area of the control:

| Menu item | Action |
|-----------|------|
| Details of the chemical composition | Open the [Details of the chemical composition](#chemical-composition) window (wt%, at%, normalized atoms, conversion to oxides). |
| Beam Interaction | Open the [Beam Interaction](3-beam-interaction.md) window. |
| Symmetry Information | Open the [Symmetry Information](2-symmetry-information.md) window. |
| Import from CIF or AMC... | Load a crystal from a CIF / AMC file. |
| Export as CIF... | Export the current crystal as CIF. |
| Revert cell constants | Restore the cell constants to the values first loaded. |
| Convert to P1 space group | Expand the structure to space group P1. |
| Convert to a superstructure | Convert to a superstructure with integer multiples of a, b, c (size dialog). |
| Change the axes/origin setting | Convert to another axis/origin setting of the same space group. |

#### Details of the chemical composition {#chemical-composition}

![Details of the chemical composition](../assets/cap-en-auto/FormChemicalComposition.png)

Shows the composition of the crystal selected in the main window, computed from the atom list (the number of atoms of each element is the sum of multiplicity × occupancy over its sites).

- The right table lists **wt%**, **at%** and **Atoms (normalized)** for each element; the left table lists the atoms per unit cell. Click a box in the normalized column of the left table and type a number of atoms to make that element the basis (e.g. O = 24). By default the basis is O (or the first element) and the column shows the chemical formula.
- **Oxides**, **Halides** and **Sulfides** (only those that apply are shown) convert the composition into such components, using the **Valence** of each element. Valences can be edited (fractions such as 8/3 are accepted). Unless entered, Fe is 2, and other elements take the valence of the ion chosen for the X-ray scattering factor, or else a common oxidation state. **Σ=0** sets the valence that makes the total charge zero, and **Default** clears the entered valences. Entered valences are kept with the crystal and saved in XML crystal lists.
- **Input order** / **Atomic number** switch the order of the elements.

---

## Functions panel {#functions}

The buttons on the right open the windows listed below.

![Functions panel](../assets/cap-en-auto/FormMain.toolStripContainer1.toolStrip1.png)

| Button | Description | Details |
|--------|-------------|---------|
| Crystal Database | Search and import crystals from the bundled AMCSD and the locally downloaded COD database | [1. Crystal database](1-crystal-database.md) |
| Symmetry Information | Space-group info and *International Tables* Vol. A symmetry diagrams | [2. Symmetry information](2-symmetry-information.md) |
| Beam Interaction | Beam–crystal interaction: reflections, attenuation, scattering factors, fluorescence | [3. Beam interaction](3-beam-interaction.md) |
| Rotation Geometry | 3D rotation matrix / goniometer angles | [4. Rotation Geometry](4-rotation-geometry.md) |
| Structure Viewer | 3D crystal structure | [5. Structure viewer](5-structure-viewer.md) |
| Stereonet | Stereographic projection | [6. Stereonet](6-stereonet.md) |
| Diffraction Simulator | Single-crystal X-ray / electron diffraction | [7. Diffraction simulator](7-diffraction-simulator/index.md) |
| Trajectory Simulator | Monte-Carlo electron-trajectory simulation | [8. Electron trajectory](8-electron-trajectory.md) |
| HRTEM/STEM Simulator | HRTEM / STEM image simulation | [9. HRTEM/STEM simulator](9-hrtem-stem-simulator/index.md) |
| Spot ID v1 | SAED pattern indexing (formerly "TEM ID") | [10. Spot ID v1](10-spot-id.md) |
| Spot ID v2 | Spot detection & indexing | [11. Spot ID v2](11-spot-id-v2.md) |
| EBSD Simulator | EBSD pattern simulation | [12. EBSD simulation](12-ebsd-simulation.md) |
