# Troubleshooting

Common issues and solutions. Many of the entries come from questions and bug reports on the [GitHub issue tracker](https://github.com/seto77/ReciPro/issues).

> **Most problems are resolved simply by updating to the [latest version](https://github.com/seto77/ReciPro/releases/latest).**

---

## Startup and launch

### Symptom: The process is running but no window appears

**Cause**: The window opened off-screen, typically after changing monitors or display scaling. (Issues [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Solution**:

1. Open **Task Manager**.
2. Find **ReciPro** in the process list.
3. Right-click it and choose **Maximize**.

The window will be brought onto your main display. **Switch to**, **Bring to front**, and **Minimize** do *not* help.

### Symptom: ReciPro won't start, crashes, or hangs on startup

**Cause**: Most often OpenGL initialization fails, or a setting value is corrupted.

**Solution** (try in order):

1. **Disable OpenGL**: hold the **Ctrl** key while launching ReciPro.
2. **Reset the settings**: if ReciPro starts, choose **Options ▸ Reset registry settings on exit (effective after restart)** and restart; the registered macros are kept. If it does not start, delete the key `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` in the registry editor. **This also deletes the registered macros.**
3. **Clean reinstall**: uninstall ReciPro, delete the following folders if present (`<user>` is your account name), then reinstall:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Update** to the latest version.

If none of these help, please [open an issue](https://github.com/seto77/ReciPro/issues) with your PC details (CPU, GPU, Windows version).

---

## OpenGL issues

### Symptom: Black screen or crash on startup

**Cause**: Incompatible GPU or remote desktop environment.

**Solution**:

- To disable OpenGL for one launch only, hold **Ctrl** while starting ReciPro.
- To keep it disabled, check **Options ▸ Disable all OpenGL rendering (requires restart)** and restart ReciPro.

While OpenGL is disabled, the **Structure Viewer** and **Rotation Geometry** buttons are unavailable, and the 3D axes of the main window and the 3D views of the other windows are not shown.

### Symptom: Integrated or older GPU (Intel/AMD) fails to render

**Solution**: Update ReciPro and your GPU drivers to the latest versions. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### Symptom: Poor rendering quality

**Solution**: Update your GPU drivers. OpenGL 1.3 is the minimum; a discrete GPU with OpenGL 4.3 support is recommended (see [System requirements](index.md)).

---

## .NET Runtime

### Symptom: Application won't start

**Cause**: The required **.NET Desktop Runtime 11.0** is not installed (when ReciPro was installed with the MSI). (Issues [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Solution**: Download and install from <https://dotnet.microsoft.com/download/dotnet/11.0> (choose the **Desktop Runtime**, x64 for most PCs).

---

## Installation

### Symptom: Installing or uninstalling without administrator rights

**Note**: Admin rights are not required. Shortcuts and per-user files are placed in your own user folders (e.g. `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` and the Desktop). (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Display and layout

### Symptom: Buttons or panels are cut off / hidden, or the layout looks broken

**Solution**: Update to the latest version. (Issues [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

If a window is still broken there, the following may reveal the hidden controls. Please report it in [Issues](https://github.com/seto77/ReciPro/issues) with the name of the window and your display scaling.

- Set your Windows **display scaling to 100%**.
- **Resize the window** (e.g. shrink it vertically).

---

## Dynamical calculations

### Symptom: Very slow or out of memory

**Cause**: Too many Bloch waves or too large an image.

**Solution**:

- For **Shared matrix** STEM, set **Angular resolution** to **Auto** and clear **Calculate EDX maps** if you do not need the maps. Also check that the convergence semi-angle, the outer detector angle and the specimen thickness are not larger than necessary
- For **Per direction** STEM or HRTEM, reduce **Diffracted waves** (start small and use the number beyond which the image or intensities no longer change; STEM may need more than 1000 waves)
- Reduce the image pixel counts under **Size (W×H)** for STEM simulations
- Close other memory-intensive applications

### Symptom: HAADF-STEM image is black

**Cause**: Atomic temperature factors (B) are set to zero.

**Solution**: TDS intensity requires non-zero temperature factors. Enter known values (e.g. from the literature). If the values are unknown, B ≈ 0.5 Å² can be used for a trial calculation.

---

## Diffraction simulator {#diffraction-simulator}

### Symptom: The diffraction pattern is blank / nothing is drawn

**Cause**: Usually the view is zoomed in too far, or the incident-wave energy is out of range. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**Solution**:

- **Right-click** the main drawing area, or roll the mouse wheel towards you, to zoom out (see [21. Keyboard & mouse shortcuts](21-shortcuts.md)).
- Check the incident-wave energy in the **Wave source** panel on the right: X-ray ≈ 1–100 keV, electron ≈ 10–1000 keV are appropriate.

---

## File I/O

### Symptom: CIF file won't load

**Solution**:

- Check that the CIF file is well-formed (some non-standard CIF extensions may not be supported)
- Try dragging and dropping the file onto the **Crystal information** area

### Symptom: dm3/dm4 file won't load, or "unable to cast … 'System.Single' to 'System.Double'"

**Solution**: Update to the latest version. If a file still fails to load, please [send it](https://github.com/seto77/ReciPro/issues) so support can be added. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### Symptom: dm3/dm4 file shows wrong scale

**Solution**: ReciPro reads the calibration from the embedded metadata. Verify it in Digital Micrograph; if it is incorrect, set the pixel size and, if needed, the camera length manually in the Optics panel.

---

## Frequently asked questions

### Is there a Mac (or Linux) version? {#mac-linux}

There is no official Mac or Linux version. ReciPro depends on the **.NET Desktop Runtime**, which currently runs on Windows only. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

As an unofficial route, the **win-x64 portable ZIP** ([releases page](https://github.com/seto77/ReciPro/releases/latest)) has been reported to run on macOS (Apple Silicon) using the **Sikarugir** Wine wrapper combined with the **Mesa3D** OpenGL driver — no Windows license or virtual machine required. A setup guide published by a user is available at <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. This configuration is not officially supported or fully verified.

**Fixing garbled symbols (Å, superscripts, arrows):** The Windows fonts ReciPro normally uses are missing from the Wine environment. Once the following fonts are installed, ReciPro uses them automatically.

1. Download **DejaVu Sans** / **DejaVu Serif** and, for the Japanese UI, **Noto Sans CJK JP** (or **Noto Sans JP**).
2. Copy the `.ttf`/`.otf` files into the font folder of the Wine prefix (`…/drive_c/windows/Fonts/` inside the Sikarugir wrapper), then relaunch ReciPro. (`winetricks` can also install some of these.)

**Limitations and outlook:**

- The **win-arm64** ZIP does **not** run on Macs, even on Apple Silicon: today's macOS Wine builds execute x86_64 Windows binaries through Rosetta 2.
- Apple is phasing out Rosetta 2. macOS 27 (autumn 2026) is announced as the last version with full Rosetta 2 support, so this route is expected to stop working from macOS 28 (autumn 2027).

### Does ReciPro run on Windows on ARM (ARM64)? {#windows-on-arm}

Yes — there are two routes:

- **Native ARM64 package (experimental, recommended)**: the portable package `ReciPro-v.X_arm64.zip` is published on the [releases page](https://github.com/seto77/ReciPro/releases/latest). Extract it to a user-writable folder and run `ReciPro.exe` (the .NET Runtime is included). If Windows blocks the downloaded ZIP, right-click it → **Properties** → check **Unblock** → **OK** *before* extracting (or run `Unblock-File .\ReciPro-*arm64.zip` in PowerShell). Details are in the bundled `README-PORTABLE.txt`.
- **x64 package under emulation**: the regular MSI installer (requires the x64 .NET Desktop Runtime) and the win-x64 portable ZIP (runtime included) also run. Heavy computations are slower than with the native build. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

Notes on the native ARM64 package:

- In representative validation cases the dynamical calculations matched the x64 build within the floating-point tolerance.
- 3D views are noticeably slower than on a PC with a native OpenGL driver, because Windows on ARM provides OpenGL only through a Direct3D 12 translation layer. In Structure Viewer, keep **Transparency mode** at the default **Approximate (Z depth sorting, OpenGL 4.1+)**; **High quality (per-pixel linked list, OpenGL 4.3+)** is particularly slow.
- If 3D views fail to start, install "OpenCL, OpenGL, and Vulkan Compatibility Pack" from the Microsoft Store.

---

## Reporting bugs

Please report issues at <https://github.com/seto77/ReciPro/issues> with the ReciPro version number, the steps to reproduce the problem, and any error messages or screenshots.
