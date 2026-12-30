# ReciPro Manual

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## Brief introduction
* ReciPro is MIT-licensed free software that provides a variety of crystallographic calculations and electron microscopy simulations.
* ReciPro has been downloaded more than 37,000 times in total since its release on GitHub (Mar 2020) and is used by many crystallographers and electron microscopists.

## Find by Goal

| Goal | Start here | Main next steps |
|------|------------|-----------------|
| Load a crystal and set its orientation | [Main window](0-main-window.md) | [Rotation Geometry](4-rotation-geometry.md), [Appendix A1. Coordinate systems](appendix/a1-coordinate-system/1-orientation.md) |
| Inspect a crystal structure in 3D | [Structure Viewer](5-structure-viewer.md) | [Symmetry information](2-symmetry-information.md) |
| Calculate SAED / XRD / PED / CBED patterns | [Diffraction simulator](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md), [X-ray diffraction](7-diffraction-simulator/5-x-ray-neutron-diffraction.md), [PED](7-diffraction-simulator/2-ped-simulation.md), [CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| Calculate HRTEM / STEM images | [HRTEM/STEM simulator](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md), [STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| Simulate EBSD patterns | [EBSD simulation](12-ebsd-simulation.md) | [Electron trajectory](8-electron-trajectory.md), [Appendix A3. EBSD calculation](appendix/a3-bloch-wave/ebsd.md) |
| Index experimental diffraction spots | [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md) | [Diffraction simulator](7-diffraction-simulator/index.md) |
| Understand the dynamical-diffraction equations | [Appendix A3. Bloch-wave method](appendix/a3-bloch-wave/index.md) | [Dynamical calculation](appendix/a3-bloch-wave/calculation.md), [CBED](appendix/a3-bloch-wave/cbed.md), [STEM](appendix/a3-bloch-wave/stem.md), [EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Understand space-group symbols and group–subgroup relations | [2. Symmetry information](2-symmetry-information.md) | [Appendix A4. Symmetry and Space Groups](appendix/a4-symmetry-space-groups/index.md), [Space-group symbols and diagrams](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md), [Group–subgroup relations](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## Features
* **Full GUI** : Operate ReciPro with menus and controls. Crystal files can also be loaded by drag and drop.
* **Crystal list** : Handle multiple crystals at once.
* **Space group database** : The 230 space groups of International Tables Volume A and 530 Hall symbols, with symmetry elements, Wyckoff positions, and extinction rules. Schematic diagrams of the symmetry elements and general positions can be drawn (see [2. Symmetry information](2-symmetry-information.md)).
* **Atomic information** : Scattering factors (X-ray, electron, neutron), characteristic X-ray energies, isotope ratios, etc. for elements H (1) - Cf (98).
* **Flexible crystal rotation** : Set the orientation by zone-axis/crystal-plane indices or by mouse drag; all simulation windows follow it. Miller–Bravais (4-index *hkil*) notation is supported for hexagonal crystals and trigonal crystals in hexagonal axes.
* **Diffraction simulation** : Kinematical and dynamical (Bloch wave) electron diffraction, X-ray diffraction (including precession and back-Laue cameras), precession electron diffraction (PED), and convergent-beam electron diffraction (CBED). The pattern can be linked to TEM-holder tilt angles.
* **HRTEM / STEM simulation** : High-resolution TEM images with partial-coherence models; STEM images with thermal diffuse scattering.
* **EBSD simulation** : A full-sphere master pattern (Bloch wave) is weighted by Monte-Carlo distributions of the backscattered electrons and projected onto the detector. Experimental patterns can be indexed by Radon or dictionary search, with automatic calibration of the detector geometry (see [12. EBSD simulation](12-ebsd-simulation.md)).
* **Electron trajectory** : Monte-Carlo simulation of electron trajectories in the sample (see [8. Electron trajectory](8-electron-trajectory.md)).
* **Spot indexing** : Detection and indexing of the spots in an experimental image ([Spot ID v2](11-spot-id-v2.md)), and zone-axis search from spot distances and angles that you type in ([Spot ID v1](10-spot-id.md)).
* **Macro** : Python-syntax macro for automating operations (see [20. Macro](20-macro/index.md)).
* **Light / dark theme**

## System requirements

| Item | Minimum | Recommended |
|------|---------|-------------|
| OS | Windows with [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) (Windows on ARM64 supported) | Windows 11 |
| GPU | OpenGL 1.3 | Discrete GPU with OpenGL 4.3 |
| Memory | - | 16 GB or more |
| CPU | - | 8+ cores (for dynamical calculations) |

**Windows on ARM** : An experimental native ARM64 portable package (`ReciPro-v.X_arm64.zip`) is available on the [releases page](https://github.com/seto77/ReciPro/releases/latest). The regular x64 packages also run under emulation. See [Troubleshooting](troubleshooting.md#windows-on-arm) for setup notes and limitations.

**macOS (unofficial)** : ReciPro officially supports Windows only, but the **win-x64** portable ZIP has been reported to run on macOS (Apple Silicon) with a Wine wrapper. See [Troubleshooting](troubleshooting.md#mac-linux) for the procedure and limitations.

## How to Use This Manual

This GitHub Pages manual is the current one. Use the left navigation to browse by chapter, or use search in the header to find a function name or UI label. The old PDF manuals are kept for reference.

* **Archived PDF (English):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **Archived PDF (Japanese):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## Quick start
1. Download and install from [Releases](https://github.com/seto77/ReciPro/releases/latest).
2. Select a crystal from the built-in list (66 crystals). You can also import CIF files or use [CSManager](https://github.com/seto77/CSManager).
3. Call functions from the right-hand panel: Structure Viewer, Stereonet, Diffraction Simulator, HRTEM/STEM Simulator, etc.
4. Rotate the crystal by mouse drag or by entering zone-axis/plane indices.

## Reference
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## License
ReciPro is distributed under the [MIT License](https://github.com/seto77/ReciPro/blob/master/LICENSE.md).

The bundled inner-shell ionization tables ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) and the atomic scattering factor tables of the Temari source in the Beam Interaction window ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) are **not** covered by that licence: they are repacked forms of datasets published under CC BY 4.0. The full attribution, and the other bundled components, are listed in [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md).
