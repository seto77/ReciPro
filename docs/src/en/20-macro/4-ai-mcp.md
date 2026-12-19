---
title: Calculations from AI assistants (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Calculations from AI assistants (MCP) — Preview

`ReciPro.exe --mcp` starts ReciPro as an **MCP server** (Model Context Protocol, the open standard by which AI assistants call outside tools). Once it is registered, an assistant such as **Claude Code**, **Claude Desktop** or **Codex** can run ReciPro's calculations for you and show the results in the chat.

- The ReciPro window does not need to be open. The assistant starts its own ReciPro process (no window) and ends it when the session ends.
- This is a **preview**. It covers crystal structures and their geometry, indexing of spot patterns, double-tilt holder angles, powder diffraction, and **SAED, CBED, STEM (BF, ABF, ADF) and HRTEM** calculations (Bloch-wave method), for the crystals of the bundled **AMCSD database** (about 22,000 records) and for **your own CIF files**. The tools are listed in the table below.

---

## Example

Ask the assistant in plain words, for example:

> Show the dynamical SAED pattern of quartz along [0001] at 200 kV, and how the intensities change with thickness from 10 to 200 nm.

The assistant finds the crystal, starts the calculation, waits for it and shows two figures and a summary. The whole calculation takes about one second.

![SAED pattern of quartz along [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensities against thickness](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Reflections whose intensities agree at every thickness (equivalent by symmetry) are drawn as one curve; the label shows how many share it (e.g. ×6).
- The intensity is |ψg|² at the exit surface for an incident wave of unit amplitude. It is not normalized per thickness.
- The assistant also passes on **notes**: which record and conditions were used and which defaults were filled in. For quartz, for example, the right-handed form is used unless you ask for left-handed quartz.

---

## Registering ReciPro with an assistant

### Register from the window

Close the assistant. In ReciPro, open **Options → AI integration (MCP)…** (or run `ReciPro.exe --mcp-setup`). Select **Register**, check the paths, then select **Apply**. Restart the assistant. Use **Update** if you move ReciPro, or **Remove** to unregister it if it has no additional settings.

### Manual setup

You register the path of `ReciPro.exe` with the argument `--mcp` once. With the installer (MSI) the path is

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

With the portable ZIP, use the folder where you extracted it. If that folder is in OneDrive (for example on the Desktop), right-click it and choose **Always keep on this device**. Otherwise, the bundled crystal database may be available only online. Your first crystal search may be delayed while the database downloads, or it may fail if you are offline.

### Claude Code

In PowerShell:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

In PowerShell:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Open **Settings → Developer → Edit Config** and add ReciPro to `mcpServers` in `claude_desktop_config.json` (replace `<you>` with your user name; backslashes are doubled in JSON). Restart Claude Desktop.

```json
{
  "mcpServers": {
    "recipro": {
      "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
      "args": ["--mcp"]
    }
  }
}
```

Other MCP clients work the same way: the command is `ReciPro.exe` and the only argument is `--mcp` (stdio transport).

---

## What the assistant can call

| Tool | What it does |
|------|--------------|
| `resolve_crystal` | Finds a crystal and returns a `crystal_id`: the standard crystals by name (English or Japanese, e.g. "quartz", "石英"), and the whole bundled AMCSD database (about 22,000 records) by English mineral name ("corundum"), chemical formula ("Mg2SiO4") or record number ("amcsd:0000501"). |
| `search_crystals` | Counts and lists the records of the bundled AMCSD database that meet the given conditions: elements in the chemical formula (all, at least one, none, only these), part of the mineral name, space group or crystal system, temperature and pressure of the study, and a group judged from the atomic coordinates (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄, or a center atom with a given number of neighbours within a distance). For a named group it can also ask whether the group is isolated or shares oxygen with others (e.g. PO₄ versus P₂O₇), and for SiO₄ the silicate class (nesosilicate, sorosilicate, cyclosilicate, inosilicate, phyllosilicate, tectosilicate) from the topology of the network of Si and tetrahedral Al (or of Si alone); this geometric class can differ from conventional classifications such as Strunz's. It can also filter by words in the reference (authors, journal, title), the publication year, the number of elements, the cell parameters (within a tolerance, optionally in any axis order) and the density, and by d-spacings matched against the stored strong lines (best matches first); `one_per_name` keeps one record per name. Returns the number of records and of distinct names (not the number of mineral species), e.g. for "how many carbonates are in the database?"; `limit` = 0 gives the counts only. Pass a record to `resolve_crystal` for calculations. Answers in the same call; the first search with a group takes a few seconds. |
| `import_input` | Reads a crystal structure from a CIF file on your computer (give the full path) and returns a `crystal_id` for the other tools. What it returns about the crystal depends on the privacy setting below. |
| `list_imported_crystals` | Lists the crystals read from your own files, in this and earlier sessions, with their `crystal_id`s (what it shows follows the privacy setting below). |
| `forget_imported_crystal` | Deletes the copy of such a crystal that ReciPro keeps for later sessions. Results already computed are kept. |
| `crystal_structure` | Returns the unit cell, space group and atom sites (coordinates, occupancy, Wyckoff letter, site symmetry, displacement parameters), and saves the structure as a CIF file. |
| `crystal_geometry` | For planes (hkl) and directions [uvw]: d-spacings, Bragg angles, forbidden reflections, equivalent planes and directions, structure factors (electron and X-ray), the angles between them and zone axes. Crystals on hexagonal axes (a = b, γ = 120°) also accept four indices. Answers at once. |
| `index_spot_pattern` | Indexes a measured spot pattern and ranks candidate phases: from the d-spacings of two spots and the angle between them, returns candidate zone axes and spot indices with a score for each crystal, and ranks the crystals by geometric fit. Answers at once. |
| `holder_tilt` | Double-tilt holder guide: from two spots of the current pattern with known indices and their directions on the screen (or the rotation matrix from `simulate_saed`) and the current tilts, returns the Tilt X and Tilt Y that bring a target zone axis (and its equivalent axes) along the beam, each with up to two check reflections and where they should appear, to confirm the arrival; without targets, the reachable low-index zone axes, nearest first. The holder settings follow the TEM holder simulation window. Answers at once. |
| `powder_pattern` | Powder (polycrystal) diffraction peaks for X-rays (a characteristic line such as CuKa1, an energy or a wavelength), neutrons or electrons: d-spacing, 2θ, relative intensity, multiplicity and the reflections of each peak, in a 2θ or d range. Kinematical intensities with the Lorentz-polarization factor and the anomalous dispersion for X-rays. For crystals from user files, only positions, indices and multiplicities unless everything is allowed. Answers at once. |
| `stereonet` | Stereographic projection (stereonet). Projects the poles of planes (hkl) and the directions [uvw] on a Wulff net (equal-angle, default) or a Schmidt net (equal-area), and returns the picture and the coordinates. You choose the center (a direction or a plane normal; default [001]) and which way is up (default: the c axis projected on the picture, or the b axis when the center is along c). It can add the equivalent planes and directions, draw every plane (or direction) up to an index limit as a standard projection, draw zone circles (the planes of the zone lie on them) and plane traces, and show the poles of the far hemisphere (open symbols). Also returns the angles between the poles you asked for. Hexagonal crystals take and show four-index notation. Answers at once. |
| `kikuchi_map` | Kikuchi map around a zone axis. Draws the Kikuchi bands (the line pairs ±g, 2θ_B wide) and the nearby zone axes in a gnomonic view (plane traces are straight; band edges are curved) reaching up to 40° from the center to the middle of each side, and returns the picture, the geometry of the bands and zone axes, and the rotation matrix that `holder_tilt` takes. For each zone axis it gives the angle and direction from the center and, when it shares a plane with the center, the band to tilt along. Bands are chosen by the kinematical structure factor (or by the lattice and space group only); the bright and dark contrast of real bands (dynamical) is not computed. Hexagonal crystals use four-index notation. Answers at once. |
| `electron_trajectory` | Electron trajectories in an SEM (Monte Carlo, the same model as the electron trajectory window). Sends electrons (default 5,000) into a flat, thick sample of the crystal's composition and density at 5 to 30 kV (default 20) and a tilt of 0 to 80° (default 0), and returns the penetration depth (deepest point of each electron), the depth and lateral spread of the energy loss (the interaction volume) and the backscattered electrons (coefficient with a 95% interval, energies, how deep they reached), each at the 50, 90 and 95% points, with a picture of the trajectories and the Kanaya–Okayama range for comparison. Random sampling: the values change slightly from run to run. Answers at once (about a second). |
| `simulate_saed` | Starts a dynamical SAED calculation: zone axis (three or four indices, e.g. [0001]), accelerating voltage (default 200 kV), number of beams (default 240), and one thickness or a series (start, stop, step; up to 1001 points). With `model` = `kinematical`, it gives the squared structure factors of the zero-order Laue zone reflections instead (no thickness dependence). |
| `simulate_cbed` | Starts a dynamical CBED calculation (Bloch-wave method, one solution per incident direction): zone axis, accelerating voltage, convergence semi-angle (default 6 mrad), angular step of the disk pixels (default 0.1 mrad), number of beams (default 64), and one thickness or a series (up to 41 points). Returns the pattern, the 000 disk at each thickness, and every disk as numbers. |
| `simulate_stem` | Starts a STEM image calculation (Bloch-wave method, elastic plus thermal diffuse scattering) with a BF, ABF, LAADF or HAADF detector (`detector`: 0–5, 12–24, 26–60, 80–250 mrad) or any angles (`detector_mrad`). Thickness and defocus can each be a series, so a thickness–defocus map is one calculation; Cs, Cc with the energy spread, and the source size can be given. The defaults are one named preset (stem-261219): HAADF, convergence 25 mrad, an ideal corrected probe, 20 nm, and a 2 nm field at 0.01 nm per pixel. Intensity is the fraction of incident electrons that reach the detector; for BF and ABF the level without a specimen (vacuum) is also given. Records without displacement parameters are refused when the whole detector lies outside the probe cone (LAADF and HAADF with the default convergence); otherwise they are computed as a static lattice, with a note. `method` selects the [calculation method](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods): `auto` (default), `shared_matrix` (with `elastic_limit_mrad`, up to 250, and `holz_layers`) or `per_direction` (with `beams`, default 80). |
| `simulate_hrtem` | Starts an HRTEM image calculation (Bloch-wave exit wave, then the objective lens: spherical aberration, defocus, objective aperture and partial coherence; the same calculation as the HRTEM window). The defaults are one named preset (hrtem-261211, based on the window's optical defaults): Cs 1 mm, Cc 1.4 mm, energy spread 0.8 eV, objective aperture 12 mrad, Scherzer defocus, 80 beams, 20 nm, and a 2 nm field at 0.01 nm per pixel. Thickness and defocus are each one value or a series, so a thickness-defocus map (up to 64 images) is one call. Also returns the Scherzer defocus, point resolution and information limit. Intensity is relative to the incident beam (1). |
| `job_status` | Reports the progress of a calculation. |
| `job_list` | Lists the calculations kept on this computer, newest first, including those of earlier sessions, or only the ones queued or running. For the next page, set `offset` to the number of jobs already shown. |
| `job_cancel` | Cancels a calculation. |
| `job_result` | Returns the figures, the summary and the table of a finished calculation. |
| `show_result` | Opens a finished calculation (SAED, CBED, STEM, HRTEM) in ReciPro's own window with its crystal, orientation and conditions, so that you can look at it and go on there. HRTEM is computed at once; STEM waits for you to press Simulate; for CBED only the crystal and orientation are carried over. Settings that the calculation does not fix keep your last values; if the window cannot take a value exactly, it says so. |

Keep the `job_id`. Queued and running calculations continue in a separate process after a normal disconnect. Reconnect to the same results folder and use that ID with `job_status`, `job_cancel` or `job_result`. The current `return_policy` applies each time. If the client also terminates the worker process or the computer restarts, submit the calculation again. If you no longer have the ID, ask the assistant to list the calculations (`job_list`). SAED and HRTEM run in one queue and CBED and STEM in another, one calculation at a time in each, so a long STEM calculation does not hold up an SAED pattern. A queued calculation shows which one it is waiting for, and you can cancel that one.

**Crystals**: the standard crystals quartz (right-handed by default; left-handed on request) and silicon, and every record of the bundled AMCSD database. When a phase has many records, ReciPro recommends one (a measured structure near room conditions, or near a temperature or pressure you give, with displacement parameters) and lists the others; a formula with several phases, such as SiO2, gives one candidate per phase to choose from. Each answer carries the record (AMCSD number), the literature reference and the conditions. If a record has no displacement parameters (Debye–Waller factors), you are told that B = 0 is used. Your own crystals are read from CIF files with `import_input` (see below).

Wrong input is not guessed at: an invalid zone axis, an "up" plane not in the zone, or a thickness series whose step does not divide the range comes back as an error with the field and a suggestion, and the assistant can correct it.

---

## Your own crystals (CIF) and privacy

Give the assistant the full path of a CIF file, for example:

> Read C:\Users\me\Desktop\sample.cif and show its SAED pattern along [110].

`import_input` reads the file and returns a `crystal_id` that every calculation accepts. Network paths are not read. If the file has several data blocks, the one with the cell and atom sites is used, or you say which one. Charges in the atom types (such as Fe3+) are not used: every atom is computed as neutral.

ReciPro keeps a copy of the data block it read in `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`, so the `crystal_id` also works in later sessions, even after the file has been moved. Ask the assistant to list them (`list_imported_crystals`) or to forget one (`forget_imported_crystal`); deleting the folder forgets them all.

Results computed from your own files are **private**: ReciPro saves them on your computer and returns to the assistant only what the setting allows. The setting is `return_policy` in `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (create the file if it does not exist). The assistant cannot change it.

| `return_policy` | What the assistant receives about your own crystals |
|------|--------------|
| `by_origin` (default) | Formula, space group and cell, and the conditions and sizes of the calculations. Not the atom coordinates, figures, tables or intensities. Geometry fixed by the cell and space group (`crystal_geometry` without structure factors, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` without the picture and intensities, `powder_pattern` without intensities) is also returned. The numbers of `electron_trajectory`, fixed by the composition and density alone, are returned too. |
| `strict` | Only the `crystal_id`, the number of atom sites, whether displacement parameters are present, and the codes of the notes. |
| `all` | Everything, as for the public crystals. |

```json
{ "return_policy": "strict" }
```

Whatever the setting, the files of every calculation are saved in the results folder below, so you can open them yourself.

If a calculation from your own file fails, the assistant receives only the error code (unless the setting is `all`); the full message is in `error.json` in the job's folder. If `settings.json` cannot be read or has an unknown value, `strict` is used.

---

## Where the results are saved

Every calculation is saved on your computer in

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| File | Content |
|------|---------|
| `pattern.png` | Diffraction pattern at the last thickness of the series |
| `thickness_curves.png` | Intensities against thickness |
| `reflections.csv` | Every reflection at every thickness: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, thickness, intensity |
| `bright_field.png` | CBED: the 000 (bright-field) disk at each thickness |
| `disks.csv`, `disks.npy` | CBED: the disk-averaged intensity of every disk at every thickness; every disk pixel as a NumPy array |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png`; `stem.png` for other angles), `components.png` | STEM: the image at each thickness and defocus, on one intensity scale; the total, elastic and TDS parts |
| `haadf.npy` (named likewise), `series.csv` | STEM: the images as a NumPy array; mean, minimum, maximum, contrast and the TDS share at each thickness and defocus |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: the images (when both thickness and defocus vary, rows are thicknesses and columns defocuses); the images as a NumPy array [thickness, defocus, row, column]; mean, minimum, maximum and contrast of each image |
| `show_*.cif`, `show_*.mcr` | Written by `show_result`: the crystal, and the macro that sets up ReciPro's window |
| `manifest.json` | Record of the calculation: ReciPro version, native library, the conditions requested and used, the definitions of the quantities, and the hashes of the files |

---

## Notes

- **What is sent to the AI**: the figures, summaries and tables that ReciPro returns are passed to the assistant's model, which usually runs in the cloud. For results computed from your own files, what is returned depends on the privacy setting (see above).
- **Updates**: the assistant always starts the `ReciPro.exe` at the registered path, so after updating ReciPro the next session uses the new version. Close the assistant's session before updating, since the file may be in use. If you move the portable folder, register the new path.
- Calculations run one at a time at below-normal process priority, so the computer stays responsive.
- To check the registration, ask the assistant to list the tools of `recipro`. If it cannot start ReciPro, first check the path; messages from ReciPro appear in the client's MCP log (stderr).

---

## See also

- [20. Macro](index.md)
- [20.3. External control (command line & named pipe)](3-external-control.md)
- [7.1. SAED simulation](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED simulation](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM simulation](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Appendix A3.1. Dynamical calculation](../appendix/a3-bloch-wave/calculation.md)
