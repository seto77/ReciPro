# ReciPro

[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Documentation-blue)](https://seto77.github.io/ReciPro/)
[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Total downloads](https://img.shields.io/github/downloads/seto77/ReciPro/total?logo=github&label=GitHub%20downloads)](https://github.com/seto77/ReciPro/releases)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)
[![GitHub Forks](https://img.shields.io/github/forks/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/forks)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)

<!-- 260804Cl: 多言語 README。翻訳版は docs/readme/ 配下 (言語セットは docs/mkdocs.yml の i18n と同じ 11 言語)。
     本ファイルを更新したら各言語版も追随させること。 -->
**English** | [日本語](docs/readme/README.ja.md) | [Deutsch](docs/readme/README.de.md) | [Français](docs/readme/README.fr.md) | [Español](docs/readme/README.es.md) | [Italiano](docs/readme/README.it.md) | [Русский](docs/readme/README.ru.md) | [简体中文](docs/readme/README.zh-Hans.md) | [繁體中文](docs/readme/README.zh-Hant.md) | [한국어](docs/readme/README.ko.md) | [Português](docs/readme/README.pt.md)

*ReciPro* is a free and open-source GUI-based multipurpose crystallographic software that provides seamless access to functions to explore crystal databases, visualize crystal structures and goniometer settings, simulate diffraction patterns and high-resolution microscope images, and analyze diffraction data. These features are linked through a user-friendly GUI, and the results can be synchronously displayed almost in real time. *ReciPro* will assist a wide range of crystallographers (including beginners) using X-ray, electron and neutron diffraction crystallography and TEM.

*ReciPro* has been continuously developed since 2002 and has been available on GitHub since March 2020. It has been downloaded more than 27,000 times from GitHub, and is used by hundreds of users in more than a dozen laboratories at universities and companies.

***[See the manual to learn how to use!](https://seto77.github.io/ReciPro/)***

[Various simulations being performed in real time (sample: MgAl2O4)](https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6)

## Authors

*ReciPro* is developed by [Seto Y.](https://yseto.net/en/home-e) and [Ohtsuka M.](https://researchmap.jp/7000002999?lang=en). The functions and algorithms are presented in [the paper](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf).

## Citation

If you use *ReciPro* in academic work, please use the **Cite this repository** link shown on the GitHub repository page. The citation metadata is provided by `CITATION.cff`, and the preferred citation is the following article:

  * [Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397-410, doi: 10.1107/S1600576722000139.](https://doi.org/10.1107/S1600576722000139)

You may also cite the software repository itself when appropriate:

  * Repository: https://github.com/seto77/ReciPro
  * Releases: https://github.com/seto77/ReciPro/releases/latest

***

## Install

* Download [*ReciPro-setup.msi*](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) (direct link to the latest version) and execute it. You can also find it on the [releases page](https://github.com/seto77/ReciPro/releases/latest). (Up to v.4.939, the installer was named *ReciProSetup.msi*.)
* Builds from this source tree target **.NET 11** and require Windows with ***.NET Desktop Runtime 11.0***, available [here](https://dotnet.microsoft.com/download/dotnet/11.0). For published releases, follow the runtime requirement stated for that release.
* If you cannot run an installer (e.g. on permission-managed PCs), a **portable ZIP** package (*ReciPro-v.X.XXX.zip*) is also available on the releases page: self-contained, no installation and no .NET runtime required — just unzip and run.
* *ReciPro* is distributed under the **MIT license** (free for anyone to use, modify, and redistribute).
* For code-signing status and installer verification, see [Code signing policy](CODE_SIGNING.md).
* For bundled or referenced third-party components and data, see [Third-party notices](THIRD-PARTY-NOTICES.md).

### macOS (unofficial)

* *ReciPro* officially supports only Windows, but it has been reported to run on macOS (Apple Silicon) by combining the **portable ZIP** package with the **Sikarugir** Wine wrapper and the **Mesa3D** OpenGL driver — no Windows license or virtual machine required.
* See the step-by-step setup guide published by Ryo Fukushima (JAMSTEC): https://github.com/Ryo-fkushima/ReciPro_macOS_memo
* This configuration is not officially supported or fully verified. A known limitation is that some symbols (Å, superscripts, arrows) may be displayed incorrectly.
* The garbled symbols can be fixed by installing fonts with broad glyph coverage (**DejaVu Sans/Serif**, and **Noto Sans CJK JP** for the Japanese UI) into the Wine prefix — ReciPro detects the Wine environment and switches to them automatically. See [Troubleshooting](https://seto77.github.io/ReciPro/en/troubleshooting/) for details.

### Note on Windows Security Warnings

* Please download *ReciPro* only from the official GitHub Releases page: https://github.com/seto77/ReciPro/releases/latest
* On some Windows systems, Microsoft Defender SmartScreen or Smart App Control may display a warning before the installer is executed. This may happen for newly built or narrowly distributed research software, and the warning itself does not necessarily mean that the installer is malicious.
* If you would like to verify the downloaded installer yourself, you may scan it with a multi-engine service such as VirusTotal.

## Code signing policy

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Free code signing on Windows provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

Since v.4.942, release artifacts (the *ReciPro-setup.msi* installer and the portable *ReciPro.exe*) are signed with Windows Authenticode as part of the automated release pipeline, and each signing request is reviewed and manually approved by the maintainer before publication. See [CODE_SIGNING.md](CODE_SIGNING.md) for the full policy, including the signing scope, how to verify an installer, and how to report suspicious artifacts.

## Privacy

*ReciPro* is a local desktop application. It does **not** collect, store, or transmit any personal or usage data, and it contains no telemetry or analytics. After installation it runs fully offline.

The only network connections *ReciPro* makes are optional, user-initiated downloads, and none of them upload your data:

* **Check for updates** (menu command): compares your installed version with the latest GitHub release and, if you choose, downloads the new installer from the official [GitHub Releases](https://github.com/seto77/ReciPro/releases/latest) page.
* **COD database** (Crystallography Open Database): when you load it, ReciPro checks a small header on the author's GitHub mirror and downloads only the parts that are missing or have changed (~970 MB in all); the local copy also works offline.
* **Intel MKL library** (optional acceleration): downloaded (~55 MB) from [nuget.org](https://www.nuget.org/) only if you enable the *Use MKL* option, to speed up dynamical-diffraction calculations.

The bundled AMCSD database and all core features work entirely offline.

## Manual
  * Online manual (English / Japanese) : https://seto77.github.io/ReciPro/
  * Japanese version : https://yseto.net/soft/recipro
***

## Main Features

### Crystal Database

* **AMCSD** (American Mineralogist Crystal Structure Database): Over 21,000 crystal structures are built-in and available immediately after installation.
  * The database is highly compressed (~7.5 MB) and included in the installation file, so it is available in offline environments.
  * Users can search for crystals by name, chemical composition, lattice parameters, density, symmetry, and contained elements.
  * Reference: [Downs & Hall-Wallace, 2003, *American Mineralogist* **88**, 247-250](https://www.geo.arizona.edu/xtal/group/pdf/am88_247.pdf)
* **COD** (Crystallography Open Database): ~535,000 crystal structures including organic crystals are also available.
  * Downloaded automatically when you load it (~970 MB the first time; afterwards only the parts that are missing or have changed); the local copy is available offline.
  * References: [Gražulis et al., 2009, *J. Appl. Cryst.* **42**, 726-729](https://doi.org/10.1107/S0021889809016690); [Gražulis et al., 2012, *Nucleic Acids Res.* **40**, D420-D427](https://doi.org/10.1093/nar/gkr900)
* Import/export CIF and AMC format files.

### Crystallographic Calculations

* 530 space-group notations are supported: 230 standard ITA settings + 300 non-standard axis settings.
  * General conditions (extinction rules), Wyckoff positions, multiplicities of all space groups.
  * Geometrical calculation of periodicity and/or angle between planes and/or axes.
  * Generation of equivalent atomic positions.
  * Easy conversion between non-standard axis settings (e.g. *Pbnm* to *Pnma*) and origin shifts.
* **Group relations**: maximal subgroups and minimal supergroups (*t*, *k* and isomorphic) with transformation matrices, multi-level Bärnighausen trees, orbit splitting, domains and twins, new reflections, and the 32 point groups as a Hasse diagram.

### Atomic Properties

* Characteristic X-ray wavelength/energy for <sup>1</sup>H to <sup>98</sup>Cf.
* Atomic scattering factors for X-ray, electron and neutron.

### Structure Viewer

* 3D crystal structure visualization using OpenGL (GLSL) architecture.
  * Renders atoms, bonds, coordination polyhedra, unit cells, lattice planes, boundary surfaces, and legend labels.
  * Even complex crystal structures containing tens of thousands of atoms can be drawn smoothly in real time.
  * Default atom drawing colors and sizes are compatible with VESTA.
  * Drawing range can be specified by unit cell multiples or by crystal plane indices and distance from center.
  * Arbitrary crystal habits can be represented by coloring boundary planes.
  * Any lattice planes can be displayed, helping beginners understand the concept of lattice planes in diffraction phenomena.
  * Rotation, movement, and zoom are freely controlled with mouse operations.
  * Clicking an atom shows distances and bond angles to neighboring atoms.
  * The rotation state is immediately reflected in other functional windows (stereonet, diffraction simulator, etc.).
  * Built-in video encoder (Windows Media Foundation) can generate rotation animation videos (H.264/H.265 MP4) for presentations.

### Stereonet

* Plots crystal planes and crystal axes on a stereographic projection.
  * Both equal-angle (Wulff net) and equal-area (Schmidt net) projections are supported, with lines of latitude and longitude.
  * Indices can be specified by numerical range or specific values.
  * Great circles can be displayed by specifying zone axes.
  * Drawing objects can be saved or copied in vector format for later editing without losing resolution.
  * 3D visualization of stereographic projection geometry for educational purposes.

### Diffraction Simulator

* Simulates single-crystal diffraction patterns for X-ray, electron, and neutron sources.
  * Kinetic energy of incident beams can be freely configured.
  * Characteristic X-ray energies from <sup>1</sup>H to <sup>98</sup>Cf are built-in.
  * Plotting range specified by image resolution (pixel size) and camera length.
  * Tilted detector geometries are also supported.
  * Overlay of experimentally acquired images is supported.
  * Crystal rotation (diffraction condition) can be controlled and immediately synchronized with other windows.

* **Polycrystalline diffraction**: Debye ring pattern simulation assuming a polycrystalline sample.
* **Precession camera** (X-ray): Zero-order Laue zone precession camera pattern simulation.
* **Back-reflection Laue camera** (X-ray): Back-reflection Laue pattern simulation.

#### Kinematical Diffraction Theory
* Available for all beam sources (X-ray, electron, neutron).
* Diffraction intensities estimated from the square of the crystal structure factor amplitude and excitation error.
* Debye-Waller factor effects on diffraction intensities are incorporated.

#### Dynamical Diffraction Theory (Electron)
* Based on the **Bloch-wave method** (Bethe, 1928), which allows flexible crystal orientation without low-order zone axis restrictions.
* Two calculation approaches are available:
  * **Bethe eigenvalue method**: Matrix diagonalization for eigenvalues/eigenvectors of Bloch eigenstates. Suitable when varying sample thickness.
  * **Scattering matrix method**: Direct calculation of matrix exponentials using the scaling and squaring method with Padé approximation. Suitable for fast single-thickness calculations.
* The fastest algorithm and the best mathematical library (Eigen, Intel MKL, or Math.NET) are automatically selected.
* The thermal diffuse scattering (TDS) absorptive potential is included; for anisotropic displacement parameters, SAED, HRTEM and PED use the full displacement tensor by default.

* **SAED** (Selected Area Electron Diffraction): Parallel-beam electron diffraction simulation with dynamical scattering effects.
* **PED** (Precession Electron Diffraction): Simulates PED patterns by specifying precession angle and azimuthal angular resolution. Useful for crystal structure analysis and optimization of quasi-kinematic PED conditions.
* **CBED** (Convergent Beam Electron Diffraction): Simulates CBED patterns with user-specified convergence semi-angle and division number. Through-thickness simulation is supported for sample thickness determination.
  * Position-averaged CBED (PACBED) patterns.
  * Large-angle CBED (LA-CBED) simulation.
* **Kikuchi bands**: Kikuchi lines, and Kikuchi bands by dynamical theory, overlaid on the diffraction pattern.
* **ALCHEMI** (preview): Site-resolved ionization rocking curves along a systematic row, for locating dopant sites by channelling-enhanced microanalysis (1D forward calculation).

### HRTEM Simulator

* High-Resolution Transmission Electron Microscopy image simulation using the same Bloch-wave theoretical framework.
* Optical parameters (acceleration voltage, spherical aberration coefficient, defocus value, sample thickness, etc.) are set through the GUI.
* Typical TEM optical parameter presets are built-in and can be called via right-click.
* Two imaging models for partial coherence:
  * **Linear contrast transfer theory**: Lower computational cost; suitable for thin samples satisfying the weak phase object approximation.
  * **Nonlinear contrast transfer theory (TCC model)**: Based on the first-order transmission cross coefficient (Ishizuka, 1980); reliable even for thicker samples and higher-Z materials.
* Contrast transfer function with envelope functions can be plotted.
* Thickness–defocus series images can be simultaneously calculated.
* Typically completes within 1 second under standard conditions.

### STEM Simulator

* Scanning Transmission Electron Microscopy image simulation.
  * Bright-field (BF), annular dark-field (ADF), and high-angle ADF (HAADF) imaging modes.
  * Convergent beam treated as superposition of many plane waves with accurate overlap calculation.
  * Inelastic scattering electrons calculated using the absorptive potential model.
  * Thickness–defocus series images can be generated.
  * **STEM-EDX** elemental maps for the K, L and M lines, computed from inner-shell
    ionization form factors F(s, E₀) rather than from a localized-signal assumption.
    * The form-factor tables are generated by **[Temari](https://github.com/seto77/Temari)**,
      a separate open-source project by the same author that solves the isolated atom
      from scratch — self-consistent field, bound orbitals and distorted continuum
      waves. ReciPro embeds the resulting table and does not compute it at run time.
      **The physics, its prescription and its stated accuracy are documented there**;
      see the [Temari documentation](https://seto77.github.io/Temari/).
    * The embedded table is dataset **v7.0.0**, published separately under
      **CC BY 4.0** (the software is MIT — the two are different grants) with the DOI
      [10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468). ReciPro ships
      a *repacked* form of it, so **cite that DOI** if you use the numbers; the full
      attribution, including what was changed in the repacking, is in
      [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).
    * Absolute cross sections use the Bote–Salvat parameterization. Note that the
      cross section carries a larger uncertainty than the shape does, and that the
      uncertainty grows from the K line to the M line — Temari's manifest states the
      figures.
    * Temari also generates a second embedded table, not specific to STEM-EDX: the
      atomic scattering factors f_x(s) and f_e(s) of neutral atoms (Z = 1–86),
      dataset-factors **v2.0.0**. It is offered as the *Temari* source (X-ray and
      electron) in the Beam Interaction window, and its f_e(s) is used up to
      s = 6 Å⁻¹ in the absorptive (TDS) potential of the dynamical calculations.
      Like the ionization table, it is published separately under **CC BY 4.0**,
      not under the software's MIT license, with the DOI
      [10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415).
      ReciPro ships a *requantized* copy of it, so **cite that DOI** if you use the
      numbers; the full attribution, including what was changed in the requantization,
      is in [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).

### EBSD Simulator

* Simulates electron backscatter diffraction (EBSD) patterns in the SEM by dynamical (Bloch-wave) theory.
  * A Monte Carlo simulation of the backscattered electrons gives their depth, exit-direction and energy distributions, which set the energy and depth ranges of the dynamical calculation and weight the pattern.
  * The dynamical master pattern over the full sphere is projected onto the detector for the current crystal orientation, and follows the crystal rotation in real time.
  * Detector and sample geometry, background flattening, phosphor response, and Kikuchi-line and zone-axis overlays.
  * Master patterns can be saved and loaded together with the crystal and the Monte Carlo result.
  * **Indexing of experimental patterns**: orientation search (Radon template matching or dictionary search), zone-axis picking, and automatic calibration of the detector geometry.

### Spot ID

* Semi-automatic diffraction spot indexing for experimental SAED patterns.
* **Spot ID v1**: Search zone axes using geometric configuration (distances and angles) of diffraction spots. Supports simultaneous analysis of 2–3 images.
* **Spot ID v2**: Import SAED pattern images directly.
  * Supports standard image formats: TIFF (.tif), Digital Micrograph 3/4 (.dm3, .dm4), and more.
  * Automatic detection and fitting of diffraction spots with 2D pseudo-Voigt functions.
  * Exhaustive search for crystal orientations matching the reciprocal-lattice vector arrangement.
  * Accurate determination of even high-order zone axes.

### Rotation Geometry (Goniometer)

* Links the Euler angles in ReciPro to the goniometer in the laboratory.
* Provides information on how the goniometer should be rotated to achieve the desired crystal orientation (e.g. low-order zone axis).
* Supports arbitrary goniometer definitions.

### Macro

* Python-syntax macro scripting for task automation.
  * Example: Rotate a crystal in 1° steps and save diffraction patterns or STEM images at each step.
  * ReciPro-specific functions are available in the "ReciPro" namespace.
  * Usage examples are available in the [manual](https://seto77.github.io/ReciPro/en/20-macro/2-examples/).
  * Macros can also be sent from external programs (named pipe) or run unattended from the command line.

### Other Features

* **Electron Range Simulator**: Monte Carlo simulation of electron range in materials.

## Technical Details

* Written in **C++**, **C#**, and **OpenGL Shading Language (GLSL)**.
* Multi-threading parallelization for high-performance calculations on modern many-core CPUs.
* All functional windows update synchronously in real time when crystal orientation changes.
* Uses a right-handed Cartesian coordinate system (X: right, Y: up, Z: front) with Z–X–Z Euler angle convention.
* Coordinate definitions are compatible with EBSD software by Thermo Fisher Scientific.

### Academic impact

* **Peer-reviewed software paper:** [Seto, Y. & Ohtsuka, M. (2022), *Journal of Applied Crystallography*, **55**, 397-410](https://doi.org/10.1107/S1600576722000139).
* **Citing papers:** [Google Scholar citing articles](https://scholar.google.jp/scholar?cites=12625594477623342627).
* **Article attention:** [Altmetric details](https://www.altmetric.com/details/123778746).
  
| Metric | Headline value |
| --- | --- |
| Total GitHub downloads | 27,000+ downloads |
| Google Scholar citations | 170+ citations |
| Dimensions citations | 160+ citations |
| Mendeley readers | 90+ readers |

## Screenshots

<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormMain.png" height="320px" alt="Main window">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormCrystalDatabase.png" height="320px" alt="Crystal Database">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormSymmetryInformation.png" height="320px" alt="Symmetry Information">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormGroupRelations.png" height="320px" alt="Group Relations">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormBeamInteraction.png" height="320px" alt="Beam Interaction">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormStructureViewer.png" height="320px" alt="Structure Viewer">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormStereonet.png" height="320px" alt="Stereonet">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormDiffractionSimulator-showcase.png" height="320px" alt="Diffraction Simulator">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormDiffractionSimulator-cbed.png" height="320px" alt="CBED (Si [111])">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormALCHEMI.png" height="320px" alt="ALCHEMI Simulator">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormImageSimulator.png" height="320px" alt="HRTEM/STEM Simulator">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormImageSimulator-stem-edx.png" height="320px" alt="STEM-EDX">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormEBSD.png" height="320px" alt="EBSD Simulator">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormSpotIDV2.png" height="320px" alt="Spot ID v2">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormMacro.png" height="320px" alt="Macro">
<img src="https://seto77.github.io/ReciPro/assets/cap-en-auto/FormTrajectory.png" height="320px" alt="Electron Range Simulator">

***


