---
title: Using ReciPro with AI assistants (MCP)
---

# Using ReciPro with AI assistants (MCP) — Preview

[Register](#register) ReciPro with an **AI assistant** such as Claude or ChatGPT, and you can search for crystals and compute diffraction patterns and electron microscope images simply by asking in the chat. For example:

> Use ReciPro to compute the dynamical SAED pattern of quartz along [0001] at 200 kV for thicknesses from 10 to 200 nm in steps of 10 nm. Show me the pattern at 200 nm and how the intensities change with thickness.

![SAED pattern of quartz along [0001], thickness 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Diffracted intensities of quartz against thickness](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

The AI assistant starts ReciPro in the background, so you do not need to keep ReciPro open. The crystal and the orientation in an open ReciPro window are not carried over: name the crystal and the conditions in the chat.

!!! warning "If you work with unpublished data"
    The calculations run on your PC, but what you write in the chat and what ReciPro returns to the AI assistant are usually sent to the cloud. By default, ReciPro does not return the atom coordinates, figures or intensities of your own CIF files. The assistant can still receive them if it reads your files directly, or through the output of a macro that you have allowed ([Using your own crystals](#own-crystals)).

!!! note "What is MCP?"
    The Model Context Protocol (MCP) is an open standard that lets AI assistants use the functions of other software. Support in ReciPro is a preview; functions and operation may change.

---

## Supported AI assistants

You can use the following apps when they are installed on the same Windows PC as ReciPro.

| Name in ReciPro | Apps |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop and Claude Code (terminal and VS Code extension), registered together if both are found. |
| **ChatGPT/Codex** | The ChatGPT desktop app and Codex (terminal and IDE extension). In the ChatGPT desktop app, select **Codex** and choose **This computer** under **Work in**. An ordinary chat may not be able to call ReciPro. |
| **Google Antigravity** | The Antigravity app, IDE and terminal version. |

AI assistants in a web browser or on a smartphone cannot use ReciPro. Others that can start an MCP server on your PC can be [registered by hand](#manual).

---

## Registering from ReciPro {#register}

1. In ReciPro, open **Options → AI integration (MCP)…**.
2. Quit the AI assistant that you want to use.
3. Press **Register** for that AI assistant. The settings file is changed at once, and the changed files and lines are shown under **Changes**. ReciPro backs up existing settings files in the same folder.
4. Start the AI assistant again.

![The AI integration window](../../assets/mcp/setup-en.png){ width="530" }

### Checking the registration

Try the following request. If you are asked whether a tool may be used, check that it belongs to ReciPro and allow it.

> Using ReciPro, tell me the d-spacing of (101) of quartz, and the AMCSD number of the crystal you used.

The d-spacing is about 3.34 Å and the AMCSD number is 0006362. The AI assistant may know both without calling ReciPro, so if your chat shows tool calls, check that `resolve_crystal` and `crystal_geometry` ran.

??? info "Updating, removing, and what the window shows"

    - **After updating ReciPro**: if `ReciPro.exe` is still in the same place, there is no need to register again. If you moved the folder of the portable version (ZIP) or extracted it into another folder, quit the AI assistant, open this window from the ReciPro that you want to use, press **Update**, and start the assistant again.
    - **To remove the registration**: quit the AI assistant, then press **Remove**. Your results, imported crystals and macro permissions are kept.
    - **Settings not found**: start the AI assistant once, then open this window again.
    - **Partly registered**: ReciPro is registered with only one of Claude Desktop and Claude Code (see the **Changes** box).
    - **Name already in use**: there is a different registration named `recipro`. ReciPro does not overwrite it: check the settings of the AI assistant.
    - **Multiple settings files**: ReciPro found several Claude Desktop settings files. [Register ReciPro by hand](#manual) in the one that is actually used.
    - **Cannot edit safely**: check the location, format and permissions of the settings file. ReciPro leaves the settings unchanged.

---

## What you can do and how to ask

| What you want | Example |
|------|----------|
| Find or count crystals | Find a forsterite structure measured at room temperature and pressure. / How many AMCSD records contain CO₃ groups? |
| d-spacings, angles, structure factors | What are the d-spacings and electron structure factors of (111) and (220) of silicon, and the angle between the plane normals? |
| Index a measured diffraction pattern | An electron diffraction pattern of silicon has spots with d-spacings of 3.14 Å and 1.92 Å, 90° apart as seen from the direct beam. What are the possible zone axes and indices? |
| Tilt the specimen holder | Simulate a silicon [001] SAED pattern. If both tilts are 0° in that orientation, what tilts of the double-tilt holder bring [103] onto the beam axis? |
| Powder diffraction peaks | List the X-ray powder diffraction peaks of quartz (Cu Kα1) for 2θ from 20 to 60°. |
| Draw a stereonet | Draw a stereonet centered on [001] of silicon with the {111} and {110} poles. |
| Draw a Kikuchi map | Draw a Kikuchi map around [110] of silicon at 200 kV, and mark the nearby zone axes. |
| Electron diffraction patterns (SAED, CBED) | Compute the CBED pattern of silicon [110] at 200 kV, with a convergence semi-angle of 3 mrad and a thickness of 100 nm. |
| STEM images | Compute HAADF and BF images of silicon [110] at 200 kV, with a convergence semi-angle of 25 mrad, for thicknesses from 10 to 40 nm in steps of 10 nm. |
| HRTEM images | Show HRTEM images of silicon [110], 20 nm thick, at 200 kV for defocus values from −80 to −40 nm in steps of 10 nm. |
| EBSD patterns | Compute the EBSD pattern of silicon at 20 kV and a specimen tilt of 70° toward the detector, with (001) as the surface and [100] pointing down the slope. |
| Orientation from a measured EBSD pattern | Find the orientation of silicon in the EBSD pattern C:\Users\me\Desktop\si.tif. 20 kV, specimen tilt 70°, 0.05 mm per pixel, pattern center 50% from the left and 30% from the top, distance to the detector 15 mm. ([Details](#ebsd-image)) |
| Penetration of electrons in an SEM | How deep do electrons go when a 15 kV beam hits the surface of quartz at normal incidence? |
| Continue in the ReciPro windows | Open ReciPro’s STEM simulator with the settings used for that STEM image. |

You can also use [your own CIF files](#own-crystals) and [your own macros](#own-macros).

### Calculation settings

- State the important conditions (accelerating voltage, thickness, convergence semi-angle and so on) from the start. The others take the default values of ReciPro or values chosen by the AI assistant.
- ReciPro also returns the settings used and **notes** about defaults and limitations. If they are missing from the chat, ask “Show me the settings and notes for this calculation.”
- You can use the standard crystals (quartz and silicon), about 22,000 records of the bundled crystal structure database **AMCSD**, and your own CIF files. If you need a particular structure, give its AMCSD number, space group, temperature or pressure.

??? info "How a record is chosen, and displacement parameters"

    - Records of the same phase are ranked by whether the structure was measured or modeled, how close the temperature and pressure are to the requested values (ambient if not given), and whether displacement parameters are available. Missing values are treated as 298 K and 0 GPa. Up to five candidates are returned by default. A standard crystal requested by name takes precedence.
    - “Quartz” is right-handed quartz (AMCSD 0006362). For the left-handed form, ask for “left-handed quartz”. The standard “silicon” crystal combines the structure from AMCSD 0012843 with the isotropic displacement parameter B = 0.4691 Å² at 293 K from Flensburg and Stewart (1999). Requesting AMCSD 0012843 directly does not add this B value.
    - Sites without displacement parameters are calculated with B = 0 (0.5 Å² for EBSD), and a note reports this. If no occupied site has a positive displacement parameter, STEM images cannot be calculated for detectors whose inner semi-angle is at or above the convergence semi-angle, such as HAADF. For smaller inner angles, ReciPro computes a static-lattice image without thermal diffuse scattering.

### Long calculations

STEM, CBED and EBSD can take several minutes or more, depending on the conditions. If the result does not appear, ask “Wait for this calculation to finish and show me the results and notes.” The calculation continues even if you close the chat, and you can later ask “List the calculations that ReciPro ran today” or “Cancel that calculation”. You can also retrieve the results with the `job_id` that you receive at the start. Restarting the PC interrupts unfinished calculations.

### Quantitative use {#quantitative}

- The gray levels and spot sizes of the figures are adjusted to make them easy to see. To compare intensities, use the numbers (CSV files and NumPy arrays) saved in the [results folder](#files).
- Vary one setting at a time and check that changes in the intensities of interest are small enough for your purpose. For STEM, keep the method fixed and vary settings such as the angular resolution ([accuracy and limits of STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Check that the crystal structure and the displacement parameters suit your specimen.

??? info "Definition of the intensities"

    | Calculation | Intensity |
    |------|------|
    | SAED (dynamical) | Intensity \|ψ~g~\|² of each diffracted wave at the exit surface, for an incident wave of amplitude 1. It is not normalized for each thickness. |
    | SAED (kinematical) | Square of the absolute value of the electron structure factor, \|F~g~\|², and the intensity relative to the strongest reflection in the full calculation range. Not weighted by excitation error or thickness. |
    | CBED | Diffracted intensity for each incident direction, for an incident wave of amplitude 1. In the figure, overlapping disks are summed (interference is not calculated). |
    | STEM | Calculated fraction of incident electrons reaching the detector (sum of elastic and thermal diffuse scattering). The elastic and the thermal diffuse part are also returned separately. |
    | HRTEM | Intensity relative to the incident intensity without a specimen and objective aperture. |
    | EBSD | Arbitrary units. |

---

## Using your own crystals (CIF) {#own-crystals}

Give the full path of a CIF file on your PC (in File Explorer, right-click the file and choose **Copy as path**). For unpublished data, avoid attaching the CIF file to the chat. Ask the assistant to use ReciPro’s `import_input` tool and leave the file contents unread by the assistant itself.

> Use ReciPro to read C:\Users\me\Desktop\sample.cif and compute the SAED pattern along [110] at 200 kV for a thickness of 50 nm.

With the default setting, the AI assistant receives the chemical formula, space group, cell parameters and the like, but **not the atom coordinates, figures or intensities**. To see the saved figures, open the [results folder](#files) yourself. For SAED, CBED, STEM and HRTEM, you can also ask “Open it in ReciPro” to transfer some or all of the settings to the simulator and repeat the calculation.

ReciPro keeps a copy of the structure on your PC, so you can use it in your next chat as well. You can ask “List the imported crystals” or “Delete the copy of this crystal”. Deleting the copy leaves the original CIF file and the results folders (which may contain the original file path and `show_*.cif`) in place. To open an earlier calculation with that crystal with `show_result`, import the same data block of the same CIF file again.

??? info "CIF files that can be read"

    - Files on a network and files larger than 8 MiB cannot be read.
    - If several data blocks contain both cell parameters and atom sites, specify the data block number (`block_index`, 1–1000). Count from the first data block in the file, including blocks without a structure.
    - The file must contain a recognized space-group symbol or a complete list of symmetry operations. A space-group number alone is insufficient.
    - ReciPro reports any adjustments to the cell parameters required by the space group and any averaging of anisotropic displacement parameters required by site symmetry.
    - Ions such as Fe³⁺ are not used: all atoms are calculated with the scattering factors of neutral atoms.

### Changing what the AI assistant receives

If you want the figures to appear in the chat, or want to return less, create a settings file.

| Setting | What the AI assistant receives about your own crystals |
|------|--------------|
| `by_origin` (default) | Chemical formula, space group, cell parameters, number of atom sites, displacement parameter types and counts of sites with missing values, selected calculation settings, and geometric quantities such as d-spacings, angles and powder peak positions. Electron trajectory calculations also return material properties such as density and mean atomic number, and simulation statistics. Not the atom coordinates, structure factors, figures or intensities. |
| `strict` | Crystal ID, import times, number of atom sites, presence of displacement parameters, job ID, calculation type, submission time, status, elapsed time, error codes, and notes (for a note that would hint at the structure, only its existence). Tools such as d-spacings, indexing, powder diffraction, stereonet and electron trajectories cannot be used for your own crystals. |
| `all` | Each tool can return its full response, including atomic coordinates, structure factors, figures, intensities and the original CIF file path where applicable. For NumPy arrays and `manifest.json`, `job_result` provides file paths only. |

!!! warning "`all` also applies to earlier results"
    The setting applies to all AI assistants and chats of the same Windows user, including previously imported crystals and earlier results. Results for standard crystals and the bundled AMCSD records remain available even under `strict`, except [orientations from measured EBSD patterns](#ebsd-image). Changing it back does not take back what has already been sent.

??? info "How to create the settings file"

    Create the following file with a text editor such as Notepad (make sure the filename does not end in `.txt`). If it already exists, change only the value of `return_policy`. Choose one of the three values in the table above (the example below uses `strict`, which passes the least information). The setting takes effect on the next ReciPro tool call.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro uses `by_origin` if the file is absent or contains only `{}`. If the file cannot be read, or if `return_policy` is misspelled or its value is not valid, ReciPro uses `strict` to be on the safe side.

The setting decides only what ReciPro returns. An AI assistant that can open files on your PC can also read the CIF file and the results directly. File paths that you write in the chat are sent as they are: check that they do not contain a user name or specimen name that you want to keep private.

---

## Orientation from a measured EBSD pattern {#ebsd-image}

ReciPro compares a measured EBSD pattern with calculated patterns and finds the crystal orientation that fits best. Give the full path of the image and the measurement conditions:

- crystal phase, accelerating voltage and specimen tilt
- pixel size on the detector (detector width ÷ image width)
- pattern center (from the left and top edges of the image) and distance from the specimen to the detector. EBSD programs define these values in different ways, so also give the name of the program
- detector tilt, if the screen is not vertical (measured from the horizontal: 90° = vertical, less than 90° if the screen faces slightly upward)
- whether the image is mirrored left to right compared with the view from the detector toward the specimen

Use a grayscale image of a single grain: TIFF (8, 16 or 32 bits), PNG, BMP or JPEG (8 bits), 64–2048 pixels on each side, up to 32 MB. The background does not need to be removed. The detector position is refined together with the orientation, by up to 4 mm sideways and in distance and 13 mm vertically.

| Result | Meaning |
|------|----------|
| `found` | One orientation fits clearly better than the others. |
| `ambiguous` | The orientation is not settled. Another one fits almost as well (compare `comparison.png`, `comparison_2.png` and so on), the detector position reached the end of its range (check the pattern center, the distance and the pixel size), or the fit is not clear enough, for example because of noise, too few bands or a wrong phase (use a larger part of the image, compare with other possible phases, or check in `indexed.png` that the zone axes lie where the bands cross). |
| `not_found` | No orientation fits clearly. Check the phase, the conditions and the image quality. If only a small part of the image is used, use a larger part. |

!!! warning "Wrong conditions can also give `found`"
    A single pattern may not reveal a wrong phase (especially one with a similar structure), a wrong tilt or a mirrored image. Confirm these conditions separately. If you are not sure of the phase, ask for the orientation with each candidate phase on the same image and compare the misfit (RMSE): it is normally lowest for the right phase, although the difference can be small.

With the default setting, the AI assistant receives only the verdict above, the best orientation with its misfit (RMSE) and detector position, the image size and the number of pixels used, and the calculation settings and notes. Under `strict` it does not receive even these. This applies to standard crystals and AMCSD records too, because the image is yours. To compare the images, open `comparison.png` and `indexed.png` in the [results folder](#files). The folder also keeps the pixel values of your image.

---

## Result files {#files}

The results of SAED, CBED, STEM, HRTEM, EBSD and macros are saved in subfolders named after the `job_id` under the following folder (paste it into the address bar of File Explorer). You can also ask “Where is the results folder?”

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

Stereonets, Kikuchi maps and electron trajectory plots are not saved to files. For your own CIF files under `by_origin`, they do not appear in the chat either: use the corresponding simulator in ReciPro.

??? info "Files in the folder"

    | File | Content |
    |----------|------|
    | `pattern.png` | SAED, CBED: the diffraction pattern; for several thicknesses, the one at the last thickness |
    | `thickness_curves.png` | SAED (dynamical): intensity versus thickness, for several thicknesses. Up to five groups of curves, ranked by their maximum intensity over the series. Reflections that change in nearly the same way share one curve, and the legend shows how many (for example ×6) |
    | `reflections.csv` | SAED: indices, d-spacing (nm), position in reciprocal space (nm⁻¹) and intensity (dynamical: at each thickness) of the reflections |
    | `bright_field.png` | CBED: the transmitted disk (000, bright field) at each thickness |
    | `disks.csv`, `disks.npy` | CBED: table of the mean and maximum intensity of each disk, and the intensities of all pixels of the disks (NumPy array [thickness, disk, row, column]. Use the zero-based `disk_index` in the CSV to select a disk. Pixels outside the disk are `NaN`) |
    | `haadf.png` (`bf.png`, `abf.png` or `laadf.png` depending on the detector; `stem.png` for custom detector angles, for example) | STEM: the images at each thickness and defocus (with a common gray scale within this figure) |
    | `components.png` | STEM: the total, elastic and thermal diffuse (TDS) images at the last thickness and the defocus closest to 0 (independent gray scales) |
    | `haadf.npy` (named after the detector), `series.csv` | STEM: the images as numbers (NumPy array [thickness, defocus, component, row, column]; the components are total, elastic and TDS), and image statistics including the mean, minimum and maximum. `rms_contrast` is the standard deviation of total intensity divided by its mean. `tds_fraction` is the mean TDS intensity divided by the mean total intensity |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: the images with independent gray scales (when both thickness and defocus vary, rows are thickness and columns are defocus; otherwise from left to right and top to bottom), the images as numbers (NumPy array [thickness, defocus, row, column]), and the mean, minimum, maximum and contrast (max − min)/(max + min) of each image |
    | `pattern.png`, `pattern_flattened.png` (for several orientations `pattern_1.png`, `pattern_1_flattened.png`, etc., plus `overview.png` and `overview_flattened.png`. Only the overviews are returned by default; ask for individual patterns by orientation number) | EBSD: the calculated pattern, and the pattern with the background corrected |
    | `patterns.npy`, `zone_axes.csv` | EBSD: the intensities before the background correction (NumPy array [orientation, row, column]), and the positions of the zone axes in each pattern |
    | `comparison.png`, `indexed.png` (`comparison_2.png` and so on for further candidates) | Orientation from an EBSD pattern: the measured and the fitted image side by side, and the measured image with the zone axes |
    | `candidates.csv`, `measured.npy`, `fitted.npy`, `mask.npy` | Orientation from an EBSD pattern: table of the candidates, the measured image, the fitted images (NumPy array [candidate, row, column]) and the pixels used (1) |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro: the macro that was run, its arguments, the output of `print()`, the error messages, and the files that the macro saved |
    | `show_*.cif`, `show_*.mcr` | The crystal and the macro used to open the result in ReciPro |
    | `manifest.json` | Record of the calculation: the version of ReciPro, the conditions requested and used, the definitions of quantities such as the intensity, and the hashes of the files |
    | `error.json` | The error, if the calculation failed |

---

## Troubleshooting

| Symptom | What to check |
|------|----------|
| The AI assistant does not use ReciPro | Write “Use ReciPro” in your request. If that does not help, check in the [AI integration window](#register) that the state is **Registered**, then restart the AI assistant. |
| ReciPro is registered but nothing can be calculated | If `ReciPro.exe` has been moved, quit the AI assistant and press **Update**. |
| No ReciPro window appears | This is normal: calculations run in the background. For SAED, CBED, STEM and HRTEM, ask “Open it in ReciPro” to open the simulator. |
| Figures of my own crystal do not appear in the chat | With the default setting, figures are not returned to the AI assistant ([Using your own crystals](#own-crystals)). |
| HAADF-STEM images cannot be calculated | At least one occupied site needs a positive displacement parameter. Look for another record that suits your conditions, or add documented values to the CIF file and import it again. |
| A calculation does not start | It may be waiting (`queued`) for another calculation in the same group to finish ([List of tools](#tools)). You can ask “List the waiting calculations” and “Cancel that calculation”. |
| The first search is slow or fails | If the portable version is inside OneDrive (for example on the Desktop), right-click its folder and choose **Always keep on this device**. |
| **Register** cannot be pressed (portable version) | Extract the whole ZIP to a folder that is not temporary and start ReciPro from there. |
| ReciPro cannot be updated (file in use) | Wait until the calculations end, quit the AI assistant, then update. |
| The cause is unclear | See `error.json` in the results folder, if it exists, and the MCP log of the AI assistant. |

---

## Letting the AI assistant run your own macros {#own-macros}

The AI assistant can also run macros that you saved in the [macro editor](index.md). A macro cannot be run until you allow it.

!!! warning "Before you allow a macro"
    - A macro runs with your permissions and can read, change and delete files. Allow only macros that you understand and that are safe whatever arguments the AI assistant gives.
    - Even under `strict`, the AI assistant can retrieve the names and descriptions of allowed macros and the names, types, defaults and descriptions of their arguments. A macro with `# mcp-return: output` also returns its `print()` output under `by_origin` or `all`, including information from your own crystals. Keep confidential information out of both.

1. Open the macro editor with **Macro → Editor** in ReciPro. As in the example below, write a description, and arguments if needed, at the top of the macro. Enter a unique name of up to 200 characters and press **Add** (or **Replace** to change a macro that is already in the list).
2. Open **Options → AI integration (MCP)…** and press **Macros…**.
3. Select a macro in the list, read its contents and tick it. Then turn on **Let AI run the macros ticked below**. The AI assistant does not need to be restarted.

A permission applies to all AI assistants that you have registered. If you change the name or the contents of a macro, allow it again. To revoke permission, clear the checkbox (a macro that is already running continues; ask the assistant to cancel it separately).

??? example "Example: find crystals with a given d-spacing in the crystal list"

    For each crystal, the macro looks for the plane (indices between −3 and 3) whose d-spacing is closest to the given value. Reflections forbidden by the space group are skipped, and intensities are not calculated. **Under `by_origin` or `all`, the AI assistant receives the crystal names, plane indices and differences from the requested d-spacing.**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    Once the macro is allowed, you can ask:

    > With my ReciPro macro, which crystals in my list have a plane with a d-spacing of 2.355 ± 0.005 Å?

??? info "Lines at the top of a macro"

    The lines that begin with `# mcp` must come before any other statement.

    | Line | Meaning |
    |----|------|
    | `# mcp: description` | What the macro does (required). Further `# mcp:` lines continue the description. |
    | `# mcp-arg: name type default description` | One line per argument. In the macro, read the value with `mcp_args["name"]`. Names have up to 40 ASCII letters, digits or underscores and do not begin with a digit. Up to 32 arguments. The description can be omitted. |
    | `# mcp-return: output` | Allows the AI assistant to receive the output of `print()`. Without this line, or under `strict`, the assistant only learns the job status and whether the macro succeeded. |

    Types of arguments, with an example of a default value: `number` `3.34`, `integer` `5`, `boolean` `true`, `string` (text) `"Quartz"`

??? info "How a macro is run, and what is passed on"

    - **Crystal list and settings**: the macro runs in a newly started ReciPro, with the crystal list and settings as they were when ReciPro was last closed. Changes that the macro makes to them are not saved.
    - **Trying the macro**: you can run it in the macro editor first (the arguments have their default values, and the output of `print()` is not shown).
    - **Amount of output**: up to the first 1,000,000 characters of `print()` output are saved on your PC. If a macro with `# mcp-return: output` ends successfully, up to the first 20,000 characters are passed to the AI assistant. Whether they are passed depends, also for earlier runs, on the permission of the macro and the `return_policy` when the result is retrieved.
    - **Errors**: error messages are saved on your PC and are not passed to the AI assistant.
    - **Saving files**: files saved without a full path go to `work` in the results folder. Always give a file name, as in `ReciPro.File.SaveText(text, "result.txt")`. If a dialog for choosing a file opens, the macro waits for an answer that never comes.
    - **Time limit**: the macro is stopped 10 minutes (default) after the ReciPro that runs it starts. The assistant can set `timeout_minutes` from 0.1 to 60 when submitting the job, but cannot extend it during execution. A macro that is stopped halfway may already have changed files.
    - **After you withdraw a permission**: the names of macros that were run remain in the records of the calculations.

---

## Registering by hand {#manual}

Normally, [register from ReciPro](#register). To use another AI assistant, or to manage the settings yourself, register the following values.

| Item | Value |
|------|----------|
| Transport | stdio |
| Command | Full path of `ReciPro.exe`. With the installer, `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`; with the portable version, `ReciPro.exe` in the folder where you extracted it |
| Argument | `--mcp` |

??? info "Examples for each AI assistant"

    **Claude Code** (needs the terminal version; in PowerShell)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex and the ChatGPT desktop app** (needs the terminal version of Codex; in PowerShell)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop and Google Antigravity** (edit the settings file)

    For Claude Desktop, edit `claude_desktop_config.json`, which opens with **Settings → Developer → Edit Config**; for Antigravity, edit `%USERPROFILE%\.gemini\config\mcp_config.json`. The example below is for a new file. If the file already has `mcpServers`, add the `recipro` entry inside it. Replace `<you>` with your user name. In JSON, write `\` twice.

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

    Save the file and start the AI assistant again.

---

## List of tools {#tools}

The ReciPro tools that the AI assistant uses, with their default values and ranges. You do not normally need to know their names.

??? info "Crystal search, analysis and drawing"

    | Tool | Function |
    |------|----------|
    | `resolve_crystal` | Finds a crystal by name, chemical formula or AMCSD number (for example "amcsd:0000501") and returns the `crystal_id` that the other tools take. Japanese names work for some crystals such as quartz and silicon. For a formula with several phases (such as SiO₂), returns candidates for each phase. |
    | `search_crystals` | Narrows down the AMCSD records by mineral name, elements, space group, cell parameters, density, temperature and pressure, reference, d-spacings and structure judged from the atom coordinates (groups such as CO₃ or SiO₄ tetrahedra, silicate class), and returns the number of matches and a list. The list has 50 records by default, up to 500 (`limit` 0 for the count only). |
    | `import_input` | Reads a CIF file on your PC and returns a `crystal_id`. `list_imported_crystals` lists the imported crystals. |
    | `forget_imported_crystal` | Deletes the imported copy and the files written by `crystal_structure`, except files that have been edited or are in use. |
    | `crystal_structure` | Returns the unit cell, space group and atom sites (coordinates, occupancy, Wyckoff letter, site symmetry and displacement parameters), and saves `structure.cif` and `atoms.csv` under `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. |
    | `crystal_geometry` | d-spacing, Bragg angle, extinction rule, equivalent planes and structure factors (electrons and X-rays) of planes (hkl), period and equivalent directions of [uvw], angles between planes and directions, and zone axes. |
    | `index_spot_pattern` | Returns candidate zone axes and indices for the crystals that you specify (up to eight), from the d-spacings (Å) of two spots in the same zero-order Laue zone and the angle (degrees) between them, measured at the direct beam. Several crystals are ranked by how well they fit the measurement. |
    | `holder_tilt` | Returns the Tilt X and Tilt Y that bring a target zone axis along the beam with a double-tilt holder. Give the current orientation as that of a calculated pattern, or by the directions of two spots with known indices (0° to the right of the screen, counterclockwise) and the current tilts. The calculation is the same as in the [TEM holder simulation](../7-diffraction-simulator/index.md). The candidates include Laue-equivalent axes and the opposite direction (set `include_equivalent` to `false` for the specified direction only). `tilt_x_direction_deg` is the direction in which the beam moves over the crystal for a positive change in Tilt X, 90° from the rotation axis. Before you use the result, check the range and the tilt directions of your holder, and any rotation or inversion of the pattern. |
    | `powder_pattern` | Positions, d-spacings, relative intensities and multiplicities of powder diffraction peaks (X-rays, neutrons, electrons). The intensities are kinematical. For X-rays, they include the Lorentz–polarization factor and, by default, anomalous dispersion (if it cannot be calculated, it is omitted and a note reports this). |
    | `stereonet` | Stereonet of plane poles and directions (Wulff net, equal angle; Schmidt net, equal area). You can also give the center and the upward direction, and add equivalent planes and zone circles. |
    | `kikuchi_map` | Shows the Kikuchi bands around a zone axis and the positions of nearby zone axes. The darkness of the lines follows the structure factors, not the contrast of real bands. Once matched to a measured pattern, the orientation can be passed to `holder_tilt`. |
    | `electron_trajectory` | Electron trajectories in an SEM specimen (Monte Carlo method, 5–30 kV). Returns the distributions (50th, 90th and 95th percentiles) of the maximum penetration depth, of the depth and lateral spread of the energy loss, and of the depth reached by backscattered electrons, with the backscattering coefficient and a picture of the trajectories. Assumes a flat, homogeneous, thick specimen without channeling. Tracking stops at 2 keV, and the remaining energy is excluded from the energy-loss distributions. The maximum depth reached by backscattered electrons differs from the EBSD information depth. The values change slightly from run to run. |

??? info "Calculations that run in the background"

    Specify thickness and defocus (nm; negative defocus means underfocus) as a single value or as a start, stop and positive step. Both endpoints are included, and the difference between them must be an integer multiple of the step. STEM and HRTEM images are square, with 8–512 pixels per side and at most 4,194,304 pixels across the entire series.

    | Tool | Calculates | Main defaults and ranges |
    |------|----------|----------|
    | `simulate_saed` | SAED pattern and intensities against thickness (Bloch-wave method). With `kinematical`, a kinematical pattern from the structure factors of the zero-order Laue zone | 200 kV. Dynamical calculation: 240 beams (`beams` 8–1000), thickness 50 nm, up to 1001 thicknesses. The kinematical model ignores beam count and thickness and uses a maximum reciprocal-vector length of 10 nm⁻¹ by default (`g_max_nm_inv` 1–50). Use `reflections` to select up to 64 reflections for the table and curves |
    | `simulate_cbed` | CBED pattern and the intensity of each disk (Bloch-wave method) | 200 kV, convergence semi-angle 6 mrad, disk resolution 0.1 mrad/px, 64 beams (8–1000), thickness 50 nm. Up to 41 thicknesses, 2–600 pixels across a disk and an estimated amplitude array size of at most 2 GiB. Check `direction_spacing_mrad` for the actual spacing between incident directions |
    | `simulate_stem` | STEM images (elastic + thermal diffuse scattering), one detector at a time | 200 kV, HAADF, convergence semi-angle 25 mrad, automatic angular resolution, no aberrations, thickness 20 nm, field 2 nm, pixel size 0.01 nm. Specify either `detector`, BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) or HAADF (80–250 mrad), or `detector_mrad` with custom angles (0 ≤ inner < outer ≤ 1000 mrad). The [calculation method](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) is set by `method` (default `auto`). `per_direction` also takes `beams` (default 80, range 8–1000). Up to 21 thicknesses and 21 defocus values, 64 images in total. For EDX maps, use the STEM window or a macro. |
    | `simulate_hrtem` | HRTEM images. Also returns the point resolution and the information limit | 200 kV, Cs 1 mm, Cc 1.4 mm, energy spread 0.8 eV, objective aperture 12 mrad, Scherzer defocus, 80 beams (8–1000), thickness 20 nm, field of view 2 nm, pixel size 0.01 nm. The default is the linear image model (`coherence_model` can be `linear` or `tcc`). Up to 21 thicknesses and 21 defocus values, 64 images in total |
    | `simulate_ebsd` | EBSD patterns (same method as the [EBSD simulator](../12-ebsd-simulation.md)). Give each orientation as the plane parallel to the specimen surface and the direction that points down the slope | 20 kV, specimen tilt −70° (same sign as in the EBSD simulator; it corresponds to +70° in `electron_trajectory`), 32 beams per direction in the master pattern (16–128), master pattern of 256 × 256 points (128, 256, 384 or 512; the EBSD simulator uses 384), detector of 400 × 400 pixels, 2 million incident electrons. Up to 12 orientations at a time |
    | `fit_ebsd_orientation` | [Crystal orientation from a measured EBSD pattern](#ebsd-image) | 20 kV, specimen tilt −70°, detector tilt 90° (vertical screen), detector position refined (`refine_detector`), 32 beams per direction in the master pattern (16–128), master pattern of 384 × 384 points (128, 256, 384 or 512), 2 million incident electrons. `mask_circle` limits the fit to a circle in the image |
    | `run_saved_macro` | Runs a [macro that you have allowed](#own-macros) (listed by `list_saved_macros`) | Time limit 10 minutes (`timeout_minutes` 0.1–60) |

    Calculations run one at a time in each of three groups: (1) SAED and HRTEM, (2) CBED, STEM and EBSD, and (3) macros. The groups run in parallel. Up to 32 calculations can be waiting or running.

??? info "Managing calculations"

    | Tool | Function |
    |------|----------|
    | `job_status` | Progress of a calculation. By default, it waits up to 10 seconds for the calculation to finish (`wait_s` 0–50 seconds). |
    | `job_result` | Summary, figures and table of a finished calculation. Tables have 200 rows by default, up to 1000 per call (`offset` for the rest). Use `artifact_id` to request a particular figure. |
    | `job_list` | Calculations stored on this PC, newest first (20 by default, up to 100). Set `state` to `active` to list only unfinished ones. |
    | `job_cancel` | Cancels a calculation. `cancelling` means that the request was accepted, `cancelled` that the job has stopped. |
    | `show_result` | Opens a simulator of ReciPro with the crystal and the conditions of a finished calculation (SAED, CBED, STEM, HRTEM). The calculation is repeated, so the results may differ from the saved ones. Dynamical SAED uses the last thickness in the series. HRTEM runs automatically if the settings can be transferred accurately. For STEM, press **Simulate**. For CBED, only the crystal, orientation and accelerating voltage are transferred: switch to convergent illumination and enter the settings again. This ReciPro does not save its settings and crystal list when you close it (macros that you edit are saved). |
    | `check_for_updates` | Tells whether a newer version of ReciPro has been released. It does not download or install it. |

For SAED, CBED, STEM and HRTEM, `zone` defaults to [001]. The zone axis points toward the viewer (+Z), and electrons travel along −Z. For crystals on hexagonal axes (a = b, α = β = 90°, γ = 120°), you can also use four indices [UVTW], where U + V + T = 0, for example [0001]. Use three indices for `up_hkl` and for SAED `reflections`.

---

## See also

- [20. Macro](index.md)
- [20.3. External control (command line & named pipe)](3-external-control.md)
- [7.1. SAED simulation](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED simulation](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. HRTEM simulation](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. STEM simulation](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. EBSD simulation](../12-ebsd-simulation.md)
- [Appendix A3.1. Dynamical calculation](../appendix/a3-bloch-wave/calculation.md)
