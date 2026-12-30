# Release notes

This page describes what changed in each version of ReciPro. The [release page on GitHub](https://github.com/seto77/ReciPro/releases) gives only a one-line summary and the download links for each version; the details are written here.

## v.4.957 (2026-12-21)

The new Shared matrix method for STEM and corrections to atomic displacement parameters can change images, EDX maps and diffraction intensities. ReciPro starts faster and supports AI assistants through MCP (preview).

**Back up your crystal lists before updating** to preserve the original values. After updating, recalculate STEM images and affected diffraction intensities.

- **Crystal data**: when you open a list, ReciPro averages anisotropic displacement parameters over the site symmetry. Corrected components lose their standard uncertainties. Near special positions, the revised test for equivalent positions can change multiplicity, composition, density and intensities even for isotropic atoms. Reselect corrected AMCSD entries and rebuild affected EBSD master patterns (`.rpmp`). Regenerate custom `.cdb4` databases to update powder intensities.
- **[STEM and STEM-EDX](9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)**: **Auto** now selects **Shared matrix** when possible, including for EDX maps. Intensity ratios between elements can change. Adding EDX may raise the automatic **Elastic scattering limit** for the STEM image too. Raw ADF intensities are now fractions of incident electrons.
- **Missing or zero B**: STEM flags crystals without effective displacement parameters (TDS = 0) and warns of slow EDX convergence at B = 0. Dynamical Kikuchi bands and EBSD (including Monte Carlo alone) assume 0.5 Å² for missing or zero isotropic B without changing the crystal.
- **STEM settings**: presets and `.rpis` files from v.4.956 or earlier leave **Method** and **HOLZ layers** unchanged. **Per direction** now considers both positive and negative HOLZ orders by default. Set **Angular resolution** below **Conv. semi-angle α**.
- **Files and saving**: diffraction spot CSVs now separate h, k, l (or h, k, i, l) into columns, shifting later fields. HRTEM/STEM TIFFs include the crystal name, formula and calculation settings. Export figures as SVG or PDF and 3D models as GLB; failed writes preserve existing files. ReciPro preserves truncated crystal lists (`default.xml`) and merges macro edits across windows, though reordering may be lost.
- **[AI assistants](20-macro/4-ai-mcp.md) (MCP, preview)**: use **Options ▸ AI integration (MCP)…** to register ReciPro with Claude Desktop/Code, ChatGPT/Codex or Google Antigravity. AI assistants can search for crystals, simulate EBSD patterns and run individually approved macros.
- **Other changes**: startup and EBSD master pattern calculations are faster. Labels are clearer, including **Angle divisions** in **Dynamic compression**. The experimental powder diffraction simulator is no longer offered; it will become part of PDIndexer.

## v.4.956 (2026-12-09)

Fixed the diffraction simulator closing on some AMD GPUs (OpenGL transparency is prepared only when needed); CBED and STEM follow the displacement-tensor absorption option; the MKL download is removed and large eigenproblems use a bundled ZGEEV.

- **Diffraction simulator on AMD GPUs (fix)**: on some AMD GPUs, ReciPro closed as soon as the diffraction simulator was opened ([#75](https://github.com/seto77/ReciPro/issues/75)). The simulator now prepares the high-quality transparency (per-pixel linked list) only when its 3D view first needs it, with a buffer of the requested size (169 MiB instead of 844 MiB). The structure viewer prepares the high-quality modes only when one is selected, and **Options ▸ Disable all OpenGL rendering (requires restart)** now applies to every window.
- **Crash guard for OpenGL**: if ReciPro ends while preparing a high-quality transparency mode (per-pixel linked list or dual depth peeling), the next start says so and uses the approximate mode (Z depth sorting) on that PC. The mode is tried again after the graphics driver is updated.
- **Absorption (CBED, STEM)**: CBED and the STEM probe propagation now also follow **Options ▸ Use the full displacement tensor for absorption (SAED, HRTEM, PED, CBED, STEM)**, so CBED patterns and STEM images of crystals with anisotropic displacement parameters change. The status bar shows the absorption used.
- **Solvers (MKL removed)**: the Intel MKL download and the MKL choices of the CBED solver are removed (with the native library, the solver offers Auto, Eigenproblem and Matrix exponential. Without it, only Auto is available). Large complex eigenproblems use a bundled ZGEEV (OpenBLAS) and smaller ones Eigen; sizes that are multiples of 256, which took 3.2–3.4 times longer than their neighbours, no longer do. SAED and PED solve only the boundary coefficients, and PED uses all processors for its beam directions.
- **Other changes**: the EBSD and Spot ID v2 images no longer flash white while they redraw. A Spot ID v2 refinement is not applied when the absorption option was switched during the calculation.

## v.4.955 (2026-12-02)

Electron scattering factors of neutral atoms default to Kirkland; SAED/HRTEM/PED absorption uses the full displacement tensor; crystal databases use the new cdb4 format (COD is downloaded again); corrected the handling of negative displacement parameters and the calculation of anisotropic displacement factors in hexagonal axes.

Several calculations changed or were corrected; recalculate results made under the conditions below. Update ReciPro, PDIndexer, CSManager and IPAnalyzer together.

- **Electron scattering**: the elastic scattering factors of neutral atoms now default to Kirkland (2010) instead of the s ≤ 2 Å⁻¹ fit of Peng et al. (ions stay Peng). Kinematical and dynamical electron results change (e.g. 0.2–0.5 % in 20 keV EBSD yields). Dynamical beams are counted completely in order of |g|, so symmetry-equivalent directions use the same set of beams.
- **Absorption (SAED, HRTEM, PED)**: for crystals with anisotropic displacement parameters, the thermal-diffuse absorption is computed from the full displacement tensor by default; diffraction intensities, HRTEM images and the shown U′ change (in two test crystals, 5–22 % at 20 keV and 0.7–3 % at 200 keV for 100 nm SAED). To use the former method, turn off **Options ▸ Use the full displacement tensor for absorption (SAED, HRTEM, PED)**.
- **Crystal data (fix)**: a negative B (negative U_iso, or a negative value of an anisotropic tensor along a reflection) is treated as 0 in kinematical and dynamical calculations; before, high-angle intensities grew or calculations failed. In hexagonal axes, the transformed Miller indices for the twofold rotations about [210] and [120] were interchanged, affecting anisotropic Debye–Waller factors. The corresponding mirror and glide operations were also affected. Coordinates near multiples of 1/12 lost their sign or integer part when trigonal and hexagonal crystals were read (reload such crystals). Some reflections of strongly oblique cells, and Miller indices with any component exceeding 255 in absolute value, were wrong.
- **Crystal database**: new cdb4 format with powder diffraction lines (.cdb3 files are no longer read); the bundled AMCSD was rebuilt. COD is downloaded without asking when the local copy is missing or not the latest (about 970 MB the first time; an interrupted download resumes). By default, the d-spacing search uses up to 16 of the strongest Cu Kα powder diffraction lines. Crystals passed between applications need the new versions of all of them.
- **Spot ID v2 and EBSD**: identification uses the crystal as currently edited in the main window, and orientations are written back only to the same crystal. The 2D pseudo-Voigt function is normalized (A is the integrated intensity, η the Lorentzian area fraction); older CSV files are read without conversion. EBSD master pattern files from older versions are read with a note of what changed; the crystal stored in a v.4.954 file cannot be restored, so select it first.
- **Other fixes and changes**: File.ReadCrystal stops a macro when the file cannot be read; STEM refuses a second run in the same window; Reset registry settings on exit keeps the macros; the crystal list is saved safely, an unreadable list is kept, and an emptied list no longer reports a false error; two instances started together no longer stop; truncated TIFF files are reported; dynamical results are not reused after structure edits.

## v.4.954 (2026-11-24)

Spot ID v2 measures the angle of three spots (Shift+click) and reads LZW/Deflate/PackBits TIFF; EBSD saves and loads master patterns (compact new format) and has a File menu; unified mouse zoom and menus, with Shortcut hints menus.

- **Spot ID v2**: hold Shift and left-click three spots in turn (end, vertex, end; e.g. No.6 → No.0 → No.8) to measure the angle on the image. Lines, an arc and the value are drawn on the image and the status bar shows ∠6–0–8 = 89.73°; Shift + click away from the spots, or Esc, clears it (#74). TIFF images compressed with LZW, Deflate (zip) or PackBits can now be loaded.
- **EBSD master patterns**: Save / Load buttons next to Build master pattern, and a new File menu. Files use a compact new format (about 0.5–0.6 times the size; a grid-512 file loads in about 0.7 s instead of 6 s) that carries the crystal and the Monte Carlo electrons. Loading a file of another crystal offers to add that crystal, and a file built with older physics gives a warning. Older files can still be read.
- **Mouse and menus**: EBSD zone-axis picking uses the Spot ID v2 gestures (left double-click adds, left click selects, Ctrl + right-click removes a point). Right-click zooms out by 1/1.2 in every view, and the Stereonet and the EBSD Kikuchi pattern also zoom with the mouse wheel. EBSD, Stereonet, Diffraction simulator and HRTEM/STEM have a Shortcut hints menu, and File menus use Load / Save throughout.
- **Other fixes**: the box for the number of diffracted waves in the diffraction simulator had no room in seven languages (now headed 'Diffracted waves'); the Spot ID v2 Japanese column headers broke after every character; very large CBED dressed-tail problems now fall back with a reason instead of failing; Spot ID v2 Global fit and Donut no longer fail with no spots.

## v.4.953 (2026-11-21)

Fixed a start-up crash of v.4.952 at 150 % display scaling. Dynamical calculations (SAED/PED, CBED, STEM, HRTEM, Kikuchi, EBSD) now report numeric failures instead of showing stale results; fixed EBSD master patterns on hexagonal grids.

- **Start-up (fix)**: with the Windows display scale at 150 %, v.4.952 stopped at start-up with 'Parameter is not valid'. The diffraction simulator, drawn while still hidden, lost its drawing buffer when its pending layout ran; it now prepares the reflections before taking the buffer.
- **Dynamical calculations**: numeric failures in SAED/PED, CBED, STEM, HRTEM, the Kikuchi bands and the EBSD master pattern (non-finite values, failed eigen-decompositions) are detected and reported, and the layer or image is no longer shown as a current result. The reflection table and the macros (SpotInfo, SaveAsPng, Simulate and the image-saving functions) use only results computed for the current conditions and raise an error otherwise.
- **EBSD**: on trigonal and hexagonal grids above 512, blocks with centres outside the hexagon used beam sets selected for a different direction when calculating their pixels (up to 70 % off in a test on Mg); fixed. With TDS on, the back-scattered source is aligned with each direction's incident beam (the Si calibration moves within its repeat spread; intensities change by 0.02–0.2 %). Grids above 1024 share the beam set over 3 × 3 instead of 5 × 5 blocks (more accurate; at grid 2048 about 7 % more CPU time and 2 GiB more memory).
- **Other fixes**: ALCHEMI could use the mean inner potential U₀ of a previously calculated voltage (yields off by up to 4.6 ppm). CBED and ALCHEMI runs keep the settings they started with. The formula images of the CTF window were drawn at about 0.29 times their size; numeric boxes no longer show '-0.000', and a few cut-off labels were fixed.

## v.4.952 (2026-11-17)

Moved to .NET 11 (the MSI build needs .NET Desktop Runtime 11.0). Fixed many calculation errors (STEM TDS/EDX depth phase, anisotropic ADPs, CIF/AMCSD reading, EBSD, diffraction simulator, Spot ID); the Monte Carlo uses a new stopping power.

Many of these errors were found in an audit of all windows, and some are old; recalculate results made under the conditions below.

- **Runtime**: ReciPro now runs on .NET 11. The MSI installer needs the .NET Desktop Runtime 11.0; the portable ZIP includes the runtime. The x64 native library no longer needs the Visual C++ redistributable.
- **STEM (fix)**: TDS (ADF/HAADF) images and EDX maps lacked the phase along the depth. For crystals tilted 5 mrad off a zone axis the images changed by 23–45 % of their maximum, and by up to about 1 % in zone-axis tests without HOLZ reflections; EDX maps change on a zone axis too. Beams are now chosen in order of |g|, and the source-size blur (twice the entered FWHM) and the chromatic envelope were corrected. Diffraction patterns and HRTEM images calculated right after a STEM run were also wrong.
- **Crystal data (fix)**: Anisotropic U values lost their off-diagonal terms in orthogonal cells (U12 was halved in hexagonal cells), the equivalent isotropic B was off in non-orthogonal cells, and AMC files swapped U13 and U23; the bundled AMCSD was rebuilt. A CIF without a Hall symbol could open in another setting, and coordinates with standard uncertainties were lost when the origin was shifted. With a comma as the decimal separator, SMAP, AMC and .prm files were misread. Import affected crystals again.
- **EBSD and Monte Carlo**: The Monte Carlo now uses the relativistic Bethe stopping power with the Joy–Luo correction, which also changes the electron range in Beam Interaction and the Trajectory Simulator (CSDA ranges mostly within 4 % of NIST ESTAR). With the EBSD defaults, a Si pattern loses 3.7 % of its total intensity and Au is unchanged. EBSD no longer reuses a master pattern or Monte Carlo result after the crystal, the voltage or the sample tilt changes (build again), and the calibration of a detector on the +Y side is fixed. While the crystal is rotated by dragging, the EBSD pattern is drawn at a reduced resolution and redrawn at full resolution when the mouse button is released (#73).
- **Changed behaviour**: Near a zone axis, a whole set of equivalent beams is taken, so slightly more beams than requested can be used. In the structure viewer, a positive Translation of lattice planes or of the unit-cell range now moves toward +g or +a, +b, +c (the opposite before; reverse the sign in saved pictures). The zone axis of two planes is h₁ × h₂, and new crystals have a Hill coefficient of 0.5.
- **Other fixes**: TIFF, MRC, SMV, ITEX, DM and HIS images are read according to their formats. Fixed Debye rings in X-ray precession, 2θ in Back Laue, neutron spots and the scale at start-up in the diffraction simulator, 'View along' a plane (monoclinic and triclinic cells, or an entered up direction), great circles in the Schmidt net, Spot ID v2 refinement, the reflection list of Beam Interaction and many more. UI text was unified across 11 languages.

## v.4.951 (2026-11-05)

Added 'Details of the chemical composition' to the crystal right-click menu (wt%, at%, normalized atoms, oxide/halide/sulfide conversion). Hidden windows no longer block Windows shutdown, and reordered atoms keep their display checks.

- **Chemical composition**: right-click the crystal panel of the main window and choose **Details of the chemical composition** for the wt%, at% and normalized number of atoms of each element, and for a formal conversion to oxides, halides or sulfides with editable valences (see [Main window](0-main-window.md#chemical-composition)). The window was added to the shared library in October but had been left out of v.4.950.
- **Windows shutdown (fix)**: once opened, windows that only hide when closed (such as Symmetry Information or Beam Interaction) made Windows report that ReciPro was preventing shutdown or restart. ReciPro no longer blocks it.
- **Atom list (fix)**: after an atom was moved with Up/Down, the check that shows or hides each atom in the structure viewer could act on a different atom until the next edit. Reordering now updates the crystal at once.

## v.4.950 (2026-11-04)

EBSD now prompts before building a master pattern if any site has B = 0. With the non-local backscatter source, the entire pattern was blank when all sites had B = 0. Fixed beam selection that varied between runs for body-centred crystals and U0 carried over between energies in EBSD; atomic weights follow CIAAW 2024.

- **EBSD ([issue #68](https://github.com/seto77/ReciPro/issues/68))**: with the non-local backscatter source, a crystal whose atoms have no displacement parameter (B = 0) gave an all-black master pattern. Before the build, a dialog now offers to set an isotropic B = 0.5 Å² on those sites (anisotropic Bij are kept) or to cancel. In a narrow window the status bar used to hide a long message altogether; it now cuts it off at the right edge, puts the B = 0 warning first and shows the whole text on hover.
- **Body-centred crystals (fix)**: for I lattices the beam selection followed a hash order that changed from process to process, so CBED and other dynamical results could differ between runs (relative CBED differences up to 0.76 for α-Fe and 0.98 for pyrope). The order is now fixed; other lattice types are unchanged.
- **Multi-energy calculations (fix)**: the mean inner potential U₀ was cached under a key that ignored the accelerating voltage, so every energy of an EBSD master pattern after the first used the previous energy's U₀ (about 0.94 % per 5 kV step, a few ppm in the wave number). Single-voltage results are unchanged.
- **Atomic weights**: CIAAW 2024 standard atomic weights; the formula and density calculation no longer fails for zero or negative occupancies.

## v.4.949 (2026-10-04)

Reworked the EBSD simulation (non-local backscatter source on by default, Monte Carlo depth and energy modelling, background flattening, zone-axis picking, rotation movie). Updated the embedded Temari ionization (dataset 7.0.0) and scattering-factor (dataset-factors v2.0.0, now also in the TDS absorption) tables, fixed an error in the native EBSD solver (v.4.918–v.4.948), and added optional X-ray line series to STEM-EDX and ALCHEMI.

- **EBSD (fix)**: Fixed a complex-conjugation error in the native EBSD solver (v.4.918–v.4.948) that affected the local backscatter source and the optional TDS background. Measured on the code just before the fix (nine crystals, 20 kV), normalized master patterns differed from the corrected solver by 7–38 % (relative L2 norm); this is the size of the error, not the difference between v.4.948 and v.4.949. 'Include TDS background' is now 'Non-local source', which replaces the local source and is on by default.
- **Ionization table (STEM-EDX, ALCHEMI)**: Temari dataset 7.0.0 (DOI 10.5281/zenodo.22643468), the first version computed with a finite nucleus throughout. Compared with dataset 5.0.0, F changes by at most 1.7 × 10⁻³ of F(0) = 1, including numerical-method updates.
- **Scattering factors and TDS absorption**: Temari dataset-factors v2.0.0 (DOI 10.5281/zenodo.22820415); the values are unchanged except in the last stored digits for Ba and Ta, and every table is now declared computed and not certified. The TDS absorption now uses this f\_e for neutral atoms (Z = 1–86) up to s = 6 Å⁻¹; in benchmark calculations (five crystals, 80–300 kV; STEM and HRTEM 10–20 nm thick, CBED up to 100 nm) STEM, HRTEM and CBED results changed by at most 0.45 % (see [appendix A3](appendix/a3-bloch-wave/calculation.md)).
- **X-ray line series (STEM-EDX, ALCHEMI)**: optional Kα, Kβ, Lα, Lβ and Mα channels (off by default) giving the X-ray photons generated per incident electron before self-absorption and detection, with xraylib 4.2.1 fluorescence yields, Coster–Kronig and radiative cascades and line branching, without the Auger cascade (see [STEM-EDX](9-hrtem-stem-simulator/2-stem-simulation.md#stem-edx) and [ALCHEMI](7-diffraction-simulator/4-alchemi-simulation.md#output-quantity)).
- **Attribution**: CITATION.cff, README, THIRD-PARTY-NOTICES, the License section of the manual's top page and Help › License now cite or point to both bundled Temari tables (CC BY 4.0).

## v.4.948 (2026-08-30)

Fixed a long-standing error in the Bloch-wave dynamical calculation that scaled each diffracted amplitude by P\_g/P\_0. Zone-axis SAED, HRTEM and STEM are unaffected when the surface normal is parallel to the incident beam and only ZOLZ reflections are included; EBSD, Kikuchi bands and HOLZ reflections were affected most.

- The eigenproblem now divides row g by P\_g instead of the column; the dead CBED obliquity variable was removed.
- The whole manual was proofread in all 11 languages, and screenshots that showed a stray window, a red-X image or an unprepared state were recaptured.
- The diffraction spot information table now fills its cumulative intensity column, and index boxes and numeric spin buttons show the tooltip of their host control.
- Updated PureHDF (2.2.0) and DynamicExpresso.

## v.4.947 (2026-08-20)

Added an ALCHEMI simulator (preview): site-resolved ionization rocking curves along a systematic row by the Bloch-wave method, with angular-spread convolution, provenance-tagged CSV export and a manual page in 11 languages. Added dynamical Kikuchi bands to the diffraction simulator, Temari scattering factors and an integral absorptive factor to Beam Interaction, saving of EBSD patterns and a CITATION.cff, and fixed the R(%) round-trip in Spot ID.

- **ALCHEMI** (manual section 7.4): a 1D forward orientation engine with a local ionization matrix and its modal contraction, angular-spread convolution, and a CSV whose header records where the ionization tables and the absorptive potential came from.
- **Dynamical Kikuchi bands** in the diffraction simulator: two-beam dynamical profiles with an Einstein-model TDS source, Linear/Log/Tanh intensity scales and excess/deficient colors; band rendering became 2.1–6.3 times faster with identical output, and a left-right mirroring of the bands was fixed.
- **Beam Interaction**: Temari is offered as a scattering-factor source, the table names the source of the X-ray f(s), and the absorptive factor is evaluated as an integral.
- **STEM-EDX**: the ionization tables cover the M shell and reach s = 16 Å⁻¹ with data instead of extrapolating beyond 8 Å⁻¹, and the GUI shows where a form factor was cut off.
- EBSD patterns can be saved, not only copied; macros can set the spot radius in the Diffraction Simulator; the portable ZIP shows Check for Updates, which opens the latest release page; the Bote–Salvat reference was corrected.

## v.4.946 (2026-08-05)

Added STEM-EDX simulation: maps of the number of inner-shell vacancies created per incident electron computed alongside STEM images by the Bloch-wave method, using original fully relativistic ionization form-factor tables (K: C-Sn, L: Ca-Rn), documented in 11 languages. Also let macros create and edit crystals and drive the Structure Viewer, and added a see-through mesh style for coordination polyhedra in models exported for 3D printing.

- **STEM-EDX**: ionization tables with relativistic j-resolved L subshells up to Z = 86, then the v3 table (246 channels, s grid extended to 8 Å⁻¹); the run stops with a localized message when the native helpers are missing.
- **Macros** can create and edit crystals (a draft/Commit API), read the crystal orientation, and drive Structure Viewer, including images and 3D-print models; the macro reference shows the real signatures.
- **3D printing**: Structure Viewer exports binary STL and color-grouped 3MF models, with unit-cell edges as printable cylinders and an options dialog in 11 languages.
- READMEs in 10 more languages; a comparison of STEM-EDX with py\_multislice was published as a PDF report.

## v.4.945 (2026-08-03)

Added dark mode support, improved keyboard and mouse operability, enhanced the indexing of experimental EBSD patterns with an automatic detector-geometry calibration, and fixed many bugs including a startup crash at high DPI.

- **Dark mode**, including symmetry diagrams, pole figures, graphs and the 3D views; switching between dark and light restarts the application automatically.
- **Keyboard and mouse**: standard Alt mnemonics on the menus, wheel and +/- zoom of the diffraction pattern, arrow-key stepping in numeric boxes, and Enter no longer discards a typed value; the Calculator was retired.
- **EBSD indexing**: the detector-geometry calibration iterates from up to 200 starting geometries and finishes with a joint six-variable polish; orientations are polished with a 0.1° simplex; search progress, elapsed time and cancellation are shown.
- **Fixes**: a startup crash at 200 % DPI, the per-crystal color in dynamical mode (issue #65), pasted rotation matrices, toolbar double-clicks, and text overflow found by an audit in all 11 languages; the xraylib binaries were trimmed from 14.8 MB to 6.3 MB each.

## v.4.944 (2026-07-25)

Added indexing of experimental EBSD patterns (orientation search and detector calibration), added external macro control via a named pipe and unattended command-line execution, added table (CSV) export to 'Spot ID' and diffraction spot information, and improved performance and fixed many bugs across the application.

- **EBSD indexing** of experimental patterns: rectangular detector, image overlay, orientation search by Radon template matching or by a dictionary search (point-group pruning, several times faster), a left-right flip of the detector view, and detector geometry kept between sessions.
- **External control**: macros can be sent through a named pipe, and the command line runs quietly with /o.
- **Spot ID** and diffraction spot information export their tables; the macro SpotInfo() also works in the kinematical mode and gives detector coordinates.
- A systematic audit fixed resource leaks and numerical bugs across the library (Fourier transforms, Marquardt fitting, image I/O, concurrency), a per-frame GPU buffer leak, and crystal copy between processes.

## v.4.943 (2026-07-15)

Added a 'Group Relations' function to explore group–subgroup relations of space groups (maximal subgroups/supergroups, Bärnighausen trees, and symmetry-element diagrams), and further accelerated STEM simulations with optional Intel MKL support.

- **Group Relations**: maximal t-, k- and isomorphic subgroups and minimal supergroups, transformation matrices, multi-level Bärnighausen trees, orbit splitting, domains and new reflections, an Elements & Positions overlay of lost and retained symmetry elements, and a Hasse diagram of the 32 point groups.
- **Symmetry Information**: Operations, Properties and Settings tabs, with Seitz symbols rendered as LaTeX.
- **STEM**: large eigenvalue problems can use Intel MKL, and the calculation allocates less memory.
- Fixed typos in fluorescence yields, a detector unit and integration bounds in the library; the nine translated UIs were proofread.

## v.4.942 (2026-07-01)

Enabled digital code signing of the installer and portable executable, provided free by SignPath Foundation.

- The shared libraries (Crystallography, Crystallography.Controls, Crystallography.Native and Crystallography.OpenGL) are now git submodules.
- Switching the UI language restarts the application automatically, and F1/Help opens the manual in the UI language.

## v.4.941 (2026-06-23)

Added multi-language UI support and fixed many bugs.

- The UI, including tooltips, is available in 11 languages: English, Japanese, German, French, Spanish, Italian, Russian, Simplified and Traditional Chinese, Korean and Portuguese; the online manual was translated into the same languages.
- Fonts are chosen centrally (size tiers, per-language fonts, Wine compatibility) so that layouts fit in every language.
- A demo video was added to the README and the manual; the Arm64 files are attached automatically after a release.

## v.4.940 (2026-06-14)

Improved the accuracy of ionic elastic scattering factor calculations, and reorganized the distribution package formats.

- Dynamical calculations can use ionic (full Peng) electron scattering factors (Options ▸ Use ionic scattering factors; off by default).
- The release files were renamed (ReciPro-setup.msi; the portable ZIP without the x64 suffix), an Arm64 MSI was added, and the old Visual Studio installer project was removed.

## v.4.939 (2026-06-13)

Enhanced support for Arm64 environments and fixed bugs in Beam Interactions.

- **Windows on Arm**: native Arm64 portable ZIP, with native libraries built from source (xraylib 4.2.1, GLFW 3.4); the MKL options are hidden on Arm64.
- The installer moved to WiX v7, and the portable builds use .NET single-file publishing to bundle the runtime and several libraries into the executable (292 files reduced to about 10); checksum files are no longer published.
- **Beam Interaction**: the electron stopping power is documented as |dE/ds|, graphs have colored legend labels, and compositions are weighted by multiplicity × occupancy.
- Fixed blank tab captions on high-DPI displays in the Diffraction Simulator.

## v.4.938 (2026-06-11)

Slightly accelerated STEM simulation and other calculations, and added experimental support for running on macOS via Wine.

- Faster Bloch-wave STEM, HRTEM and CBED using native matrix multiplication and a phase recurrence.
- A font compatibility layer for running under Wine on macOS and Linux.
- Rigaku 2D-PXD (d*TREK extended IMG) images can be read, and numeric readouts accept a format specifier.
- The manual gained a solid-state-physics appendix for Beam Interaction (the Bloch-wave appendix became A3).

## v.4.937 (2026-06-08)

Substantially overhauled 'Scattering Factor' and released it as 'Beam Interaction', now including information on absorption coefficients and fluorescence.

- Tabs for reflections, attenuation and transport, scattering factors, and fluorescence: scattering factors (with xraylib), attenuation and fluorescence, plus the electron elastic cross section and CSDA range and the neutron incoherent and absorption cross sections.
- X-ray anomalous dispersion can be switched on in the diffraction simulators.
- Faster structure-factor calculation and allocation-free extinction rules; fixed bugs in crystal comparison and atom deletion.
- Title bars show “(F1: Help)”, and the bundled PDF help was replaced by links to the online appendices.

## v.4.936 (2026-06-04)

Further reduced the distribution size by eliminating redundant data.

- Smaller Crystallography.dll: symmetry tables moved to readable CSV resources, NIST data packed with Brotli, and default-valued members omitted from the crystal XML.
- The NIST elastic-scattering table was extended from 20 keV to 36.4 keV, and graph cursors show intersection markers and readouts.

## v.4.935 (2026-06-02)

Added a portable ZIP distribution, improved the manual, and fixed bugs.

- The dynamical diffraction pipeline (Bloch-wave method, EBSD, native wrapper) was optimized.
- The manual got per-mode Diffraction Simulator pages and a keyboard-shortcut chapter, and tooltips were added across the application.
- Neutron scattering lengths were updated to the periodictable data.
- The Help menu lost its redundant manual item and the bundled PDF manuals; LICENSE.md uses the standard MIT text.

## v.4.934 (2026-05-30)

Improved the video encoding engine and reduced the distribution size.

- Video export moved from the GPL ffmpeg to Windows Media Foundation.
- F1 opens the manual page of each window.
- Third-party notices and a code-signing policy were added.

## v.4.933 (2026-05-29)

Fixed OpenGL rendering corruption on Windows on ARM (x64 emulation).

## v.4.932 (2026-05-28)

Improved the manual and enhanced stereographic projection features. (see https://github.com/seto77/ReciPro/issues/58)

- **Stereonet**: the line width and the label color can be set.
- **Manual**: moved to GitHub Pages (MkDocs), with formulas rendered by MathJax, appendices on coordinate systems and the Bloch-wave method (CBED, STEM, EBSD), a troubleshooting page collected from GitHub issues, and screenshots generated from the GUI.
- Terms, units and status displays were unified across the GUI, and the remaining NumericUpDown controls were replaced by NumericBox.

## v.4.931 (2026-05-19)

Fixed GUI layout issues that occurred under high-DPI display settings. (see https://github.com/seto77/ReciPro/issues/59)

- Layouts were rebuilt with flow panels, tables and index boxes became DPI-aware, and a common index control replaced the separate h, k, l inputs.

## v.4.930 (2026-05-17)

Fixed great circle rendering and added a cursor-position plane/axis index readout in the stereographic projection. (see https://github.com/seto77/ReciPro/issues/58)

- Symmetry diagrams are drawn faster.

## v.4.929 (2026-05-13)

Fixed bugs in symmetry element rendering in 'Structure Viewer' and improved its performance.

- A configuration panel for the symmetry elements; principal axes and mirror and glide planes are now resolved correctly.
- The SixLabors dependency was removed.

## v.4.928 (2026-05-09)

Added a function to render symmetry elements in 'Structure Viewer'.

- Symmetry diagrams: the test point and the projection axis can be chosen, and diagrams can be copied as BMP or EMF.

## v.4.927 (2026-05-04)

Substantially expanded 'Symmetry Information' to render ITC Vol.A style schematic diagrams of symmetry elements and general positions.

- The diagrams cover the cubic groups, and screw axes are detected with the centring taken into account; the axes of hexagonal settings were fixed.
- Symmetry Information renders its formulas as LaTeX, and the symmetry-expression parser moved to DynamicExpresso.

## v.4.926 (2026-04-25)

Added support for Miller-Bravais index notation (hkil 4-index representation of lattice planes for hexagonal crystals and trigonal crystals in hexagonal axes). (see https://github.com/seto77/ReciPro/issues/54)

- The four-index notation is used in the main window, Stereonet, Image Simulator and Spot ID.
- The main window is moved back on screen when its saved position is off-screen.

## v.4.925 (2026-04-20)

Hardened the app startup so it continues even when OpenGL initialization fails. (see https://github.com/seto77/ReciPro/issues/55)

- Faster Bloch-wave and HRTEM calculations and optimized native build settings; the macro window can toggle the bundled samples.

## v.4.924 (2026-04-15)

Enhanced the macro-related features.

- An overhauled macro editor with bundled samples; refined macro help; fixed the setters for the serial-image count.
- High-DPI layout fixes with a custom spin button; a CITATION.cff gives the preferred article citation.

## v.4.923 (2026-04-05)

Fixed minor bugs.

- The release workflow was overhauled.

## v.4.922 (2026-04-05)

Greatly reduced the size of the installer package.

- Releases are now built and published by GitHub Actions (tags use the “v.” prefix that the update checker expects).

## v.4.921 (2026-04-01)

Improved the EBSD simulation, and fixed many minor bugs.

## v.4.919 (2026-03-20)

Improved the OpenGL renderings and EBSD simulations, and fixed many minor bugs.

- The OpenGL control and objects were reworked, and the Bloch-wave EBSD code and the native library were updated.

## Earlier versions

For v.4.918 and earlier, see **Help ▸ Version history** in ReciPro.
