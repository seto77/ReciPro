# Main Window

When ReciPro launches, the main window appears. From this window you select the crystal, control its rotation, and invoke various functions.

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

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:FormMain_Load (KeyDown += FormMain_KeyDown は StructureViewer/Stereonet/DiffractionSimulator/SpotIDv1 のみ), FormMain_DragDrop, labelCurrentIndex_DoubleClick, contextMenuStripListBox, toolStripButtons_MouseDown; Crystallography.Controls/FormCaptureGUI.cs:InstallShortcutFilter) -->
The crystal rotation shortcuts work in the main window, Structure Viewer, Stereonet, Diffraction Simulator and Spot ID v1. The GUI capture shortcut works in any window.

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + arrow keys | Rotate the crystal one step in that direction (hold two arrows for a diagonal) |
| Hold <kbd>CTRL</kbd> while ReciPro starts | Start with OpenGL disabled (recovery for graphics problems; this launch only, not saved) |
| Left-drag the orientation widget (bottom-left, under *Current orientation*) | Rotate the crystal |
| Right double-click the orientation widget | Copy the widget image to the clipboard |
| Single-click a function button | Open / close that window (a minimised window is restored instead of closed) |
| Double-click a function button | Force the window visible and bring it to the front |
| Right-click a crystal in the list | Context menu (Rename / Export as CIF / Duplicate / Delete) |
| Double-click the zone-axis index label (`[u v w]`, under *Current orientation*) | Show / hide the max-UVW box |
| Drop a file on the window | Load a crystal list (`.xml`, `.out`; asks whether to replace or append) or a crystal (`.cif`, `.amc`) <!-- 261105Cl 監査: .cdb2 はドロップで読めないので外した (FormMain.cs:FormMain_DragDrop) --> |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Open the (experimental) GUI-capture tool for the active window |

→ See **[21. Keyboard & mouse shortcuts](21-shortcuts.md)** for every window at a glance.

---

## Basic Workflow

If you are new to ReciPro, refer to the following steps:

1. Select the target crystal in **Crystal list**. To use a CIF/AMC file, drag and drop it into **Crystal information**.
2. If you edit lattice parameters or atom positions, press **Add** or **Replace** so the changes are written back to the crystal list.
3. Set the crystal orientation in **Rotation control** using a zone axis, crystal plane, Euler angles, or mouse dragging.
4. Open the desired tool from **Functions**. Diffraction, HRTEM/STEM, EBSD, and other calculation windows use the currently selected crystal and orientation.

---

## File menu

### File


| Menu item | Description |
|-----------|-------------|
| Load crystal list (replace current list)... | Load a crystal-list file (`*.xml`, `*.out`), replacing the current list; a dialog lets you choose which crystals to load <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:ReadCrystalList (showSelectionDialog=true → FormCrystalSelection), SaveCrystalDataToolStripMenuItem_Click) --> |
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
| Show tooltips | Show or hide the tooltips in every window — those of controls, toolbar and menu items, table cells and tabs; the setting is kept for the next start <!-- 261106Cl 作者の決定 C9 --> <!-- 261106Cl 作者の決定 A20 --> |
| Dark mode | Switch between light and dark colour themes. Save your work before confirming the required restart |
| Use Miller-Bravais (hkil) index | Use 4-index notation for hexagonal crystals and trigonal crystals in hexagonal axes throughout the app |
| Use ionic scattering factors | Use ionic electron scattering factors (Peng) for the atoms' assigned ions in the dynamical (Bloch-wave) electron calculations, including Kikuchi profiles; the $g \neq 0$ monopole term is added only to the elastic coefficients $U_g$ (TDS absorption and the TDS sources of Kikuchi and EBSD calculations always use neutral-atom factors). When unchecked, neutral-atom factors are used. If the unit cell is not charge-neutral ($\Sigma q \neq 0$), the monopole term is dropped and only the finite (screened-ion) part is used; a notice is shown when the option is switched on <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:toolStripMenuItemIonicScattering_CheckedChanged, BetheMethod.cs:ElasticIonModel) --> |
| Use the full displacement tensor for absorption (SAED, HRTEM, PED, CBED, STEM) | For atoms with anisotropic displacement parameters, the absorption by thermal diffuse scattering in the parallel-beam (SAED), HRTEM, precession (PED), CBED (including LACBED and the dynamical refinement of Spot ID) and STEM simulations is calculated from the full displacement tensor (on by default). When unchecked, the earlier absorption method is used (the B value along each reflection, as in v.4.954 and earlier for SAED, HRTEM and PED, and in v.4.955 and earlier for CBED and STEM); the absorption matrix can then have unphysical negative eigenvalues. In STEM the option affects the probe propagation and, with the **Per direction** method, the detector kernel of the annular TDS signal. The EDX ionization kernel does not depend on it, but the EDX maps reflect the changed propagation. The EBSD simulation and crystals with only isotropic displacement parameters do not change. Calculate HRTEM, CBED, STEM and potential images again after switching. See [Dynamical calculation](appendix/a3-bloch-wave/calculation.md) |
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
| Check for updates | Checks for updates. If you accept an update, the installed edition starts the update and the portable edition opens the download page. |
| Hints | Display usage hints (deprecated) |
| Version history | Open the version-history dialog |
| License | Display the MIT licence |
| GitHub repository | Open the ReciPro repository in a browser |
| Report bugs, requests, or comments | Open the GitHub Issues page |
| Help (web) | Open the online manual on GitHub Pages, in the page matching the UI language |

The UI language is switched from the separate **Language** menu (requires restart).

### Language

Switch the UI language. Eleven languages are available — English, 日本語 (Japanese), Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 and 한국어 — and the menu shows each of them in its own script. The change takes effect after restarting ReciPro. The online manual follows the same setting, so <kbd>F1</kbd> and **Help ▸ Help (web)** open the page in the language you have chosen.

### Macro

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:editorToolStripMenuItem_Click, SetMacroToMenu, macroMenuItem_Click) -->
**Editor** opens the [Macro](20-macro/index.md) window to automate ReciPro operations with Python-style scripts. The macros registered in that window are also listed below **Editor**; choosing one runs it directly. For repeated workflows, see the [built-in functions](20-macro/1-built-in-functions.md) and [macro examples](20-macro/2-examples.md).


---

## Crystal orientation control

The crystal's rotation state is shared by the diffraction simulator, Structure Viewer, Stereonet, HRTEM/STEM simulator, EBSD simulator, and other windows. It is not just a view setting — it defines the incident beam direction and the crystal coordinate relationship used by the simulations. A short video tutorial is available on the [How to use](appendix/a0-how-to-use.md) page.

### Current orientation

![Current orientation](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Shows crystal orientation. Drag to rotate. Axes: red = *a*, green = *b*, blue = *c*.

### Reset rotation
Resets to initial: *c*-axis perpendicular to screen, projection of the *b*-axis on the screen pointing upward.

### Zone axis
<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:numericBoxMaxUVW_ValueChanged, labelCurrentIndex_DoubleClick; FormMain.Designer.cs numericBoxMaxUVW (1–100, 既定 30)) -->
Shows the zone axis [*uvw*] closest to the screen normal. The candidates are the irreducible indices (gcd = 1) with $|u|+|v|+|w| \le$ the limit in the max-UVW box (1–100, default 30); double-click the index label to show or hide that box.

### Euler angles (Z-X-Z)
Set the crystal orientation with **Z–X–Z** Euler angles:

- \(\Phi\): Z-axis rotation
- \(\Theta\): X-axis rotation
- \(\Psi\): Z-axis rotation

The rotations are applied in the order \(\Psi \to \Theta \to \Phi\). See [Rotation Geometry](4-rotation-geometry.md) and [Appendix A1. Coordinate System](appendix/a1-coordinate-system/1-orientation.md) for details.

### Arrows

![Arrows](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:ButtonDirection_Click, CheckBoxAnimation_CheckedChanged, Timer_Tick; FormMain.Designer.cs numericBoxStep (既定 10°)) -->
Rotate by angle Step (default 10°). ↺ / ↻ rotate about the screen normal. Check Animation for continuous rotation; Step is then a rate in °/s.

### View along

![View along](../assets/cap-en-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Point a zone axis [*uvw*] or the normal of a crystal plane (*hkl*) along the viewing direction (the plane then lies parallel to the screen).

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:buttonSetVector_Click, Rotate(Vector3DBase,double), checkBoxFixAxis_CheckedChanged/checkBoxFixPlane_CheckedChanged) -->
- **Fix**: when checked, subsequent rotations (arrows, mouse drag) are all performed about the specified zone axis or plane normal, so that direction stays fixed. Only one of the two **Fix** boxes can be on, and it cannot be checked while the index is 0 0 0.
- **Axis**: places the entered zone axis \([uvw]\) perpendicular to the screen. If **Plane** is also set and the axis lies in that plane ($uh+vk+wl=0$), the plane normal is pointed upward on the screen; otherwise an upward direction is chosen automatically.
- **Plane**: places the normal of the entered crystal plane \((hkl)\) perpendicular to the screen. If **Axis** is also set and lies in the plane ($uh+vk+wl=0$), that axis is pointed upward on the screen; otherwise an upward direction is chosen automatically.

### Basic ways to set the orientation

| Method | Use when | Where |
|--------|----------|-------|
| Mouse drag | You want to rotate freely while watching the crystal axes. | **Current orientation** panel |
| Arrow buttons | You want small, repeatable rotations. | **Arrows** panel |
| Zone axis | You know the viewing direction, such as \([001]\) or \([110]\). | **View along** / zone-axis input |
| Plane normal | You want the normal of a crystal plane \((hkl)\) along the viewing direction (the plane lies parallel to the screen). | **View along** / plane input |
| Euler angles | You need a reproducible numeric orientation. | **Euler angles (Z-X-Z)** |

See [Rotation Geometry](4-rotation-geometry.md) and [Appendix A1. Coordinate systems](appendix/a1-coordinate-system/1-orientation.md) for the rotation matrices and coordinate conventions.

---

## Crystal list

![Crystal list](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: ReciPro/initial.xml (Crystal 66 件)) -->
66 crystals in the default installation. Select to view details and set for calculations. **Right-click a crystal** in the Crystal list for a context menu: *Rename*, *Export as CIF*, *Duplicate*, *Delete*.

![Crystal edit buttons](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Button | Action |
|--------|--------|
| Up / Down | Reorder |
| Duplicate | Copy the selected crystal |
| Delete / Clear all crystals | Remove the selected crystal / every crystal <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.resx buttonClearAllCrystals.Text) --> |
| Add / Replace | Add to list or replace the selected entry |

---

## Crystal information

Edit lattice parameters, symmetry, and atoms; drag & drop CIF/AMC files to load a structure. This control is shared by ReciPro, PDIndexer, and CSManager, but the tabs and features shown differ per application. ReciPro shows the **Basic info.**, **Atom info.**, and **Ref.** tabs (the EOS, Elasticity, and other tabs are for the other applications and are not shown in ReciPro).

> **Important**: Press **Add** or **Replace** to save changes.

![Crystal Control](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: CrystalControl.resx colorControl.HeaderText/ToolTip) -->
The top of the panel always shows **Name** (crystal name), **Formula** (chemical formula, computed from the atom list), **Z** (number of formula units per unit cell), and **Color** (the crystal's display colour, used in the 3D structure view and in diffraction-profile curves). The **Symmetry info.** and **Beam interaction** buttons open the [Symmetry Information](2-symmetry-information.md) and [Beam Interaction](3-beam-interaction.md) windows. Right-click the panel and choose [Details of the chemical composition](#chemical-composition) for wt%, at% and conversion to oxides.

### Basic info. tab {#basic-info-tab}

![Basic info.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

Lattice parameters, symmetry, and quantities derived from them.

| Item | Description |
|------|------|
| Cell constants | Lattice parameters a, b, c (**Unit**: Å = 10⁻¹⁰ m or nm; the unit is kept for the next start) and α, β, γ. Choosing a symmetry constrains them automatically (e.g. a=b=c, α=β=γ=90° for cubic). |
| Symmetry | Choose the **Crystal system**, **Point group**, and **Space group**. Type in the **Search** box to list matching candidates (case-sensitive). |
| Cell volume / Cell mass | Volume and mass of the unit cell. The volume is shown in Å³ / nm³ following the **Unit** selection; the mass is in 10⁻²⁴ g. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: CrystalControl.resx numericBox*.FooterText/HeaderText, SymmetryControl.resx checkBoxShowError, CrystalControl.cs:buttonChangeAxesOriginSetting_Click) --> |
| Molar volume / Molar mass / Density | Molar volume (cm³/mol, per formula unit), molar mass (g/mol), and density (g/cm³). Shown **only when atoms have been entered**. |
| Mean Z (number) / Mean Z (mass) / Mean A | Number- and mass-averaged atomic number, and the mean molar mass per mole of atoms (g/mol). Occupancies are included. |
| Show errors | Show the error (±) fields of the cell constants. |
| Change axes/origin setting | Same as the context-menu item **Change the axes/origin setting**: convert to another axis/origin setting of the same space group. |
| Atom density / Electron density | Numbers of atoms and electrons per unit-cell volume, shown in Å⁻³ / nm⁻³ following the **Unit** selection. |

### Atom info. tab {#atom-tab}

![Atom info.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: AtomControl.resx multi/wyckLet/siteSymDataGridViewTextBoxColumn.HeaderText) -->
Set the species, position, temperature factor, and scattering factor of each atom. Edit the atom list with **Add**, **Replace** (replace the selected row), **Up/Down** (reorder), and **Delete**. The atom list also shows, for each site, its multiplicity (**Multi.**), Wyckoff letter (**Wyck. Let.**) and site symmetry (**Site sym.**). Each atom has:

| Item | Description |
|------|------|
| Label | Atom label (any identifier). |
| Element | Element (including ionic valence). |
| X, Y, Z | Fractional coordinates (0–1). Fractions such as 1/2 or 2/3 may be entered. |
| Occ | Occupancy (0–1). |

<!-- 261225Cl 追加 (根拠: WyckoffPosition.SnapToSpecialPosition, Crystal2.ToCrystal, Crystal.GetOverfilledSites, OverfilledSites.cs) -->
**Coordinates close to a special position**: coordinates in a database, a CIF file or a saved list can miss a special position because of rounding (for example, x, 2x, z written as .098, .197, .238). ReciPro then moves the atom onto the special position when it reads the crystal, so that the same atom is not counted two or three times. It also does so when equivalent atoms would overlap with a total occupancy above 1 and the shift is 0.05 Å or less. Split sites (total occupancy up to 1) and coordinates that you type in are left as they are.

**Overlapping atoms**: some database records place two fully occupied elements on one site. When atoms lie within 0.5 Å of each other and their occupancies add up to more than 1.1 (a little above 1, to allow for rounding), ReciPro lists them and asks whether to continue before it starts an HRTEM, STEM, potential, CBED, ALCHEMI or EBSD master pattern calculation. Dynamical SAED and PED patterns show a warning in the status bar instead. Hydrogen atoms are not counted, because many records write the H of water or OH at the position of the O.

Right-click an atom row and choose **Show equivalent atom positions** to open a small window listing all positions generated by the space-group symmetry operations; its **Copy** button copies the list as tab-separated text (e.g. for pasting into a spreadsheet).

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: AtomControl.resx: radioButtonOriginShiftPlus/Minus, buttonOriginShift1–9, buttonOriginShiftCustom) -->
**Origin shift**: adds the specified shift to the fractional coordinates of every atom. Choose the sign with **+** / **-**, then press one of the preset vectors: (⅛ ⅛ ⅛), (¼ ¼ ¼), (0 ¼ ⅛), (¼ 0 ¼), (0 ¼ ¼), (¼ ¼ 0), (¼ -¼ 0), (¼ -¼ ¼), (0 ¼ -⅛). For any other shift, enter the components with their signs and press **Apply custom shift** (the **+** / **-** choice does not apply).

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
| Electron | Electron scattering factors — neutral atoms from Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C (default from v.4.955; before that Peng, Ren, Dudarev & Whelan (1996), *Acta Cryst.* **A52**, 257–276, the fit for s ≤ 2 Å⁻¹); ions from Peng (1998), *Acta Cryst.* **A54**, 481–485. In dynamical calculations, atoms assigned an ionic charge state are treated as neutral unless **Use ionic scattering factors** is on. <!-- 261129Cl Kirkland の既定化 (物理の版 261128) に合わせた --> |
| Neutron | Neutron scattering lengths. Choose **Natural isotope abundance** or **Custom isotope abundance** (an arbitrary isotope composition). |

### Ref. tab {#reference-tab}

![Ref.](../assets/cap-en-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Record the source of the structure: **Note**, **Authors**, **Journal**, and **Title**.

### Context menu (right-click)

Right-click an empty area of the control for these main actions:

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
| Change the axes/origin setting | Convert to an equivalent space group (a different axis setting). |

#### Details of the chemical composition {#chemical-composition}

![Details of the chemical composition](../assets/cap-en-auto/FormChemicalComposition.png)

Shows the composition of the current crystal, computed from the atom list (the number of atoms of each element is the sum of multiplicity × occupancy over its sites). The window follows the crystal selected in the main window.

- The right table lists **wt%**, **at%** and **Atoms (normalized)** for each element; the left table lists the atoms per unit cell. Click a box in the normalized column of the left table to make that element the basis, then type its number of atoms (e.g. O = 24). By default the basis is O (or the first element) and the normalized column shows the chemical formula.
- **Oxides**, **Halides** and **Sulfides** (only those that apply to the crystal are shown) convert the composition formally into components, using the **Valence** of each element. Valences can be edited (fractions such as 8/3 are accepted). Unless entered, Fe is 2, other elements take the valence of the ion chosen for the X-ray scattering factor, or else a common oxidation state. **Σ=0** sets the valence that makes the total charge zero, and **Default** clears the entered valences. Entered valences are kept with the crystal and saved in XML crystal lists.
- **Input order** / **Atomic number** switch the order of the elements.

---

## Functions panel {#functions}

The vertical button strip on the right launches the analysis and simulation windows listed below.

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

---

## See also

- [Crystal database](1-crystal-database.md)
- [Rotation geometry](4-rotation-geometry.md)
- [Structure viewer](5-structure-viewer.md)
- [Diffraction simulator](7-diffraction-simulator/index.md)
- [Keyboard & mouse shortcuts](21-shortcuts.md)
- [Basic coordinate system & crystal orientation](appendix/a1-coordinate-system/1-orientation.md)
