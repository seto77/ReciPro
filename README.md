# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: 多言語 README。翻訳版は docs/readme/ 配下 (言語セットは docs/mkdocs.yml の i18n と同じ 11 言語)。
     本ファイルを更新したら各言語版も追随させること。
     261223Cl: 全面改定。機能の詳しい説明はマニュアルに任せ、ここは短く保つ。図 (docs/src/assets/readme/) は画面の文言を含まない切り出しで、11 言語で共用。
     リリースのときに「New in 2026」と実績の数字を見直す。 -->
**English** | [日本語](docs/readme/README.ja.md) | [Deutsch](docs/readme/README.de.md) | [Français](docs/readme/README.fr.md) | [Español](docs/readme/README.es.md) | [Italiano](docs/readme/README.it.md) | [Русский](docs/readme/README.ru.md) | [简体中文](docs/readme/README.zh-Hans.md) | [繁體中文](docs/readme/README.zh-Hant.md) | [한국어](docs/readme/README.ko.md) | [Português](docs/readme/README.pt.md)

**Free, open-source Windows software for crystallography and electron microscopy.**

Choose a crystal and rotate it with the mouse: the 3D structure, the stereonet and the diffraction pattern follow in real time. From the same crystal, ReciPro simulates SAED, CBED, HRTEM, STEM, STEM-EDX and EBSD by dynamical (Bloch-wave) theory. It also indexes your experimental SAED and EBSD patterns.

### [⬇ Download](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Manual](https://seto77.github.io/ReciPro/) &nbsp;·&nbsp; [🆕 Release notes](https://seto77.github.io/ReciPro/release-notes/) &nbsp;·&nbsp; [📝 Cite](#citation)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="docs/src/assets/readme/structure.png" width="270" alt="Crystal structure of spinel">](https://seto77.github.io/ReciPro/5-structure-viewer/) | [<img src="docs/src/assets/readme/saed-kikuchi.png" width="270" alt="SAED pattern with Kikuchi bands">](https://seto77.github.io/ReciPro/7-diffraction-simulator/) | [<img src="docs/src/assets/readme/cbed.png" width="270" alt="CBED pattern">](https://seto77.github.io/ReciPro/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **3D structure**<br>spinel | **SAED + Kikuchi bands**<br>spinel [111] | **CBED**<br>silicon [111] |
| [<img src="docs/src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX Al-K map">](https://seto77.github.io/ReciPro/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="docs/src/assets/readme/ebsd.png" width="270" alt="EBSD pattern">](https://seto77.github.io/ReciPro/12-ebsd-simulation/) | [<img src="docs/src/assets/readme/symmetry.png" width="270" alt="Symmetry elements of a space group">](https://seto77.github.io/ReciPro/2-symmetry-information/) |
| **STEM-EDX map**<br>Al-K, spinel [110] | **EBSD**<br>spinel, 20 kV | **Space-group diagrams**<br>*P*4₂/*mnm* |

## New in 2026

* **Ask an AI assistant to run ReciPro** (preview). Register ReciPro with Claude, ChatGPT (Codex) or Google Antigravity, then ask in plain words: *"Compute the dynamical SAED pattern of quartz along [0001] at 200 kV for thicknesses from 10 to 200 nm."* The calculation runs on your PC. [Set it up](https://seto77.github.io/ReciPro/20-macro/4-ai-mcp/)
* **Index your own EBSD patterns.** Load an experimental pattern, search for the orientation, calibrate the detector geometry automatically, and compare it with a dynamical simulation. [EBSD](https://seto77.github.io/ReciPro/12-ebsd-simulation/)
* **STEM-EDX elemental maps** for the K, L and M shells, calculated together with the STEM image. Along low-index zone axes, a new STEM method (*Shared matrix*) avoids interpolation between beam directions. [STEM](https://seto77.github.io/ReciPro/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (preview). Calculate how the X-ray yield of each atomic site changes with crystal tilt, to find out which site a dopant occupies. [ALCHEMI](https://seto77.github.io/ReciPro/7-diffraction-simulator/4-alchemi-simulation/)
* **Space-group diagrams and group–subgroup relations.** Draw symmetry elements as in *International Tables* Vol. A or directly on the 3D structure, and follow subgroups and supergroups in Bärnighausen trees. [Symmetry](https://seto77.github.io/ReciPro/2-symmetry-information/)
* **Easier to use and to publish from.** 11 languages, dark mode, native Windows on Arm packages, figures in SVG and PDF, and 3D models in 3MF, STL and GLB.

All changes are listed in the [release notes](https://seto77.github.io/ReciPro/release-notes/).

## What you can do

| Goal | What ReciPro offers |
|---|---|
| **Find a crystal** | More than 21,000 structures (AMCSD) built in and searchable offline; about 535,000 more (COD) as an optional download; CIF and AMC import. [Database](https://seto77.github.io/ReciPro/1-crystal-database/) |
| **Look at a structure** | Atoms, bonds, polyhedra, lattice planes, crystal habits and symmetry elements in 3D; rotation movies. [Structure Viewer](https://seto77.github.io/ReciPro/5-structure-viewer/) |
| **Work with symmetry** | All 230 space groups in 530 settings: Wyckoff positions, reflection conditions, conversion between settings, subgroups and supergroups. [Symmetry](https://seto77.github.io/ReciPro/2-symmetry-information/) |
| **Plot directions and planes** | Wulff and Schmidt nets with great circles, exported as vector graphics. [Stereonet](https://seto77.github.io/ReciPro/6-stereonet/) |
| **Simulate diffraction** | Electrons: SAED, precession (PED), CBED, LACBED, Kikuchi bands. X-rays and neutrons: single-crystal patterns and Debye rings; X-ray precession and back-reflection Laue. [Diffraction Simulator](https://seto77.github.io/ReciPro/7-diffraction-simulator/) |
| **Simulate TEM and STEM images** | HRTEM with linear or nonlinear (TCC) imaging; BF, ABF, LAADF and HAADF-STEM; STEM-EDX; thickness and defocus series. [HRTEM](https://seto77.github.io/ReciPro/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Simulate SEM signals** | EBSD patterns weighted by Monte Carlo distributions of backscattered electrons; electron trajectories. [EBSD](https://seto77.github.io/ReciPro/12-ebsd-simulation/), [Trajectories](https://seto77.github.io/ReciPro/8-electron-trajectory/) |
| **Index experimental patterns** | SAED images (TIFF, DM3/DM4 and others) with automatic spot detection and fitting; EBSD patterns by Radon or dictionary search. [Spot ID](https://seto77.github.io/ReciPro/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/12-ebsd-simulation/) |
| **Plan a tilt** | Goniometer and double-tilt holder angles that bring a zone axis onto the beam. [Rotation Geometry](https://seto77.github.io/ReciPro/4-rotation-geometry/) |
| **Look up scattering data** | Scattering factors, absorption, fluorescence and electron stopping power for X-rays, electrons and neutrons. [Beam Interaction](https://seto77.github.io/ReciPro/3-beam-interaction/) |
| **Automate** | Python-syntax macros, run from the editor, the command line or another program. [Macro](https://seto77.github.io/ReciPro/20-macro/) |

New to ReciPro? Start with the [manual](https://seto77.github.io/ReciPro/). The equations behind the simulations are in its [Bloch-wave appendix](https://seto77.github.io/ReciPro/appendix/a3-bloch-wave/). ReciPro uses a right-handed [coordinate system](https://seto77.github.io/ReciPro/appendix/a1-coordinate-system/1-orientation/) that is compatible with EBSD software by Thermo Fisher Scientific.

## Install

| Package | For | Requires |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | Most users | Windows and the [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portable) | PCs where you cannot install software: unzip and run | Windows only |
| [**arm64** MSI and ZIP](https://github.com/seto77/ReciPro/releases/latest) (experimental) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: Windows only |

* **Windows shows a warning?** SmartScreen or Smart App Control may warn about software that few people have downloaded yet. Download ReciPro only from the [official releases page](https://github.com/seto77/ReciPro/releases/latest). The x64 releases are digitally signed; the [code signing policy](CODE_SIGNING.md) explains how to check the signature.
* **macOS** is not officially supported, but the portable x64 ZIP has been reported to run on Apple Silicon through Wine. See the [setup guide](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) by Ryo Fukushima (JAMSTEC) and [Troubleshooting](https://seto77.github.io/ReciPro/troubleshooting/).

<!-- 261231Cl: この節は SignPath の掲載条件 (https://signpath.org/terms.html)。2026-07-06 に SignPath の確認を受けた形なので、
     見出し・文言・アイコン・位置 (Install の直下) を変えない。README を短くするときも残す (各言語版も同じ)。 -->
## Code signing policy

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Free code signing on Windows provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

Since v.4.942, release artifacts (the *ReciPro-setup.msi* installer and the portable *ReciPro.exe*) are signed with Windows Authenticode as part of the automated release pipeline, and each signing request is reviewed and manually approved by the maintainer before publication. See [CODE_SIGNING.md](CODE_SIGNING.md) for the full policy, including the signing scope, how to verify an installer, and how to report suspicious artifacts.

## Citation

If you use ReciPro in your research, please cite:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

If you use STEM-EDX or ALCHEMI results, please also cite the ionization dataset ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). **Cite this repository** in the sidebar gives the article in BibTeX and APA.

ReciPro has been developed since 2002 and on GitHub since 2020. It has been downloaded more than 37,000 times, and the paper has been cited more than 200 times (Dimensions, December 2026).

## Privacy

ReciPro runs on your PC. It has no telemetry and uploads none of your data. It connects to the internet only when you check for updates or load the COD database, which is downloaded if it is missing or has changed.

The AI integration is off until you register it. When you use it, your chat and the results that ReciPro returns are usually sent to the provider of the AI assistant. By default, ReciPro does not return atom coordinates, figures or intensities calculated from your own CIF files. [Details](https://seto77.github.io/ReciPro/20-macro/4-ai-mcp/#own-crystals)

## Authors, license and data sources

* Developed by [Yusuke Seto](https://yseto.net/en/home-e) and [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Questions and bug reports are welcome in [Issues](https://github.com/seto77/ReciPro/issues).
* ReciPro is distributed under the [MIT license](LICENSE.md).
* The ionization tables and one set of atomic scattering factors come from [Temari](https://github.com/seto77/Temari) and are licensed separately under CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro contains modified (repacked and requantized) copies. See [Third-party notices](THIRD-PARTY-NOTICES.md).
* Crystal data: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) and COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
