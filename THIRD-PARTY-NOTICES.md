# Third-party notices

This file summarizes third-party components, libraries, tools, and data sources that are bundled with or referenced by ReciPro. It is intended to support transparent redistribution and future code-signing review.

This file is not a substitute for the original license texts. For each dependency, refer to the upstream project or data provider for the authoritative license terms.

## Project license

ReciPro itself is distributed under the MIT License. See `LICENSE.md`.

## Status of this document

Last reviewed on 2026-12-20 for the MCP additions, native data sources and packaging. Previous review: 2026-09-18 (260918Cl: Temari dataset-factors updated to **v2.0.0** (DOI 10.5281/zenodo.22820415, every table computed / not_certified). 260818Cl: dataset-factors v1.0.0 (f_x / f_e) added as a second CC BY 4.0 embedded resource — see "Atomic scattering factor tables" below).
Prior reviews: 2026-08-12 (260812Cl: ionization-table licence rewrite of 2026-08-11 reflected; Kirkland Appendix C parameters listed; WK X-ray factors now also feed the electron absorptive tail).
Prior reviews: 2026-07-15 (260715Ch: WiX and active SignPath scope reconciled); 2026-06-12 (win-arm64 additions).

This is a detailed inventory derived from the actual `.csproj` references, the WiX installer (`.github/installer`), the native build (`Crystallography.Native.vcxproj`), and the bundled/downloaded data. Items still requiring external verification are marked **`TODO: confirm`**.

Video export was migrated from a bundled GPL ffmpeg to the OS-provided **Windows Media Foundation** encoder (2026-05-30). As a result, **no ffmpeg / libx264 / libx265 / GPL binaries are bundled or distributed**, and the former GPL source-availability obligation no longer applies (see the [video encoding](#video-encoding-via-media-foundation) section). The COD citation has been added to the README and both manuals, the neutron scattering-length source has been updated to periodictable / Rauch data, and AMCSD bulk redistribution is permitted (permission obtained from one of the AMCSD maintainers). The remaining items are the minor **`TODO: confirm`** notes below (exact license texts, and the NIST SRD-64 / ITA citations).

**Update 2026-06-06:** xraylib 4.2.1 (BSD-3-Clause) was bundled as the native DLL `libxrl-11.dll` to provide X-ray physics reference data (anomalous-dispersion factors, photon attenuation / interaction cross sections, and fluorescence parameters) for the "Beam Interaction" window. It is a permissively-licensed third-party binary; see the [xraylib](#xraylib-bundled-third-party-native-data-library) entry under Native libraries and the not-re-signed note in [Code-signing note](#code-signing-note).

**Windows packages.** The x64 and experimental ARM64 portable ZIPs contain a self-contained single-file application. The MSI packages use the installed .NET Desktop Runtime. CI builds GLFW for ARM64 and xraylib for both architectures. Build records are under `ReciPro\native\win-x64` and `ReciPro\native\win-arm64`.

## NuGet / managed libraries

These ship as managed assemblies inside the MSI (packaged through the ReciPro publish output) and are built from their respective upstream NuGet packages. No central package-version management is in use (`Directory.Packages.props` / `nuget.config` are absent); package versions are pinned inline per project and are consistent across projects for shared packages. The tracked `Directory.Build.props` only supplies a common compiler-warning suppression and does not manage package versions. <!-- 260715Ch -->

| Name | Version | Purpose | Bundled or downloaded | Upstream URL | License | Signed by ReciPro? | Notes |
|------|---------|---------|-----------------------|--------------|---------|--------------------|-------|
| BitMiracle.LibTiff.NET | 2.4.660 | Managed TIFF read/write | Bundled (DLL) | https://github.com/BitMiracle/libtiff.net | BSD-3-Clause (New BSD) — `TODO: confirm` exact text | No (third-party) | Used by ReciPro only. Not MIT. |
| Tomlyn | 2.11.2 | Edit Codex MCP configuration | Bundled (DLL) | https://github.com/xoofx/Tomlyn | BSD-2-Clause | No (third-party) | See Tomlyn.LICENSE.txt. <!-- 261213Ch --> |
| ModelContextProtocol.Core | 2.5.0 | MCP server and protocol | Bundled | https://github.com/modelcontextprotocol/csharp-sdk | Apache-2.0 (NuGet metadata) | No (third-party) | See the licensing transition statement and notices below. |
| Microsoft.Extensions.AI.Abstractions | 11.1.0 | MCP dependency | Bundled | https://github.com/dotnet/extensions | MIT | No (third-party) | License and notices below. |
| IronPython | 3.4.2 | Python implementation for .NET (macro engine) | Bundled (DLL) | https://github.com/IronLanguages/ironpython3 | Apache-2.0 | No (third-party) | Used by ReciPro and Crystallography.Controls. 3.x is Apache-2.0 (older 2.x was MS-PL); include the `NOTICE` + Apache-2.0 text. |
| MathNet.Numerics | 6.0.0-beta2 | Numerical / scientific computing | Bundled (DLL) | https://numerics.mathdotnet.com/ | MIT | No (third-party) | Pre-release (beta) version. Used across all four shipping projects. |
| OpenTK | 4.9.4 | OpenGL/OpenAL/OpenCL bindings | Bundled (DLL) | https://github.com/opentk/opentk | MIT | No (third-party) | Used across all four shipping projects. Ships `glfw3.dll` (zlib/libpng license) as a runtime native asset **for win-x64 only** (via `OpenTK.redist.glfw`, restored version 3.4.0.44); the win-arm64 build instead bundles a self-built `glfw3.dll` — see [GLFW](#glfw-bundled-native-windowing-library) under Native libraries. |
| MemoryPack | 1.22.0 | Zero-encoding binary serializer (Cysharp) | Bundled (DLL) | https://github.com/Cysharp/MemoryPack | MIT | No (third-party) | Used by Crystallography (`.cdb4` crystal-database serialization). |
| PureHDF | 2.2.0 | Pure C# HDF5 reader/writer | Bundled (DLL) | https://github.com/Apollo3zehn/PureHDF | MIT | No (third-party) | Used by Crystallography. |
| WpfMath | 2.1.0 | WPF LaTeX math rendering (LabelTex/LabelLaTeX) | Bundled (DLL) | https://github.com/ForNeVeR/wpf-math | MIT | No (third-party) | Used by Crystallography.Controls. |
| System.Management | 11.0.1 | WMI access (Microsoft official package) | Bundled (DLL) | https://github.com/dotnet/runtime | MIT | No (third-party) | Used by Crystallography.OpenGL. |
| System.Numerics.Tensors | 11.0.1 | SIMD-accelerated span math (`TensorPrimitives`; used for large `double` sums) | Bundled (DLL) | https://github.com/dotnet/runtime | MIT | No (third-party) | Microsoft official package. Used by Crystallography (shared by all four shipping projects) and ReciPro. Added 261111Cl when SimdLinq / ZLinq were removed. |

Target framework: `net11.0-windows` for all five shipping projects (ReciPro, Crystallography, Crystallography.Controls, Crystallography.OpenGL, Crystallography.Mcp).

Notes on inventory completeness:

- The vendored `OpenTK.GLControl` subproject (under `Crystallography.OpenGL\OpenTK.GLControl\`) is OpenTK's `GLControl` WinForms control source (https://github.com/opentk/GLControl, MIT, © Team OpenTK), copied into the repo. It references `OpenTK.Graphics 4.9.4` and `OpenTK.Windowing.Desktop 4.9.4`, but the subproject is **not** referenced by any shipping project and is not in the shipping build graph. It is covered by the OpenTK (MIT) attribution above.
- Removed / commented-out packages that are **not** active dependencies and must not be listed: `MathNet.Numerics.MKL.Win-x64` (removed 260405Cl), `MathNet.Numerics.Providers.MKL` 6.0.0-beta2 (removed 261203Cl together with the runtime MKL download; Math.NET runs with its managed provider), `NativeMemoryArray` 1.2.2 (removed 260407Cl), `SixLabors.ImageSharp` 4.0.0 (removed 260513Cl), `System.Linq.Dynamic.Core` (replaced 260427Cl), `DynamicExpresso.Core` (removed 261111Cl; symmetry operations are parsed in-house), `SimdLinq` 1.3.2 and `ZLinq` (removed 261111Cl; replaced by standard LINQ and `System.Numerics.Tensors`), and a legacy `ImagingSolution.Control.GraphicsBox` direct DLL reference (commented out).
- No SQLite dependency: there is no `Community.CsharpSqlite` or other SQLite reference in any `.csproj`/`.cs` (the crystal database uses the Brotli + MemoryPack `.cdb4` format).

## Native libraries

The in-house native library `Crystallography.Native.dll` (and its `*.avx2.dll` / `*.avx512.dll` variants; on win-arm64 a single NEON-optimized build with no AVX flavors) is built from this repository (`Crystallography.Native.vcxproj`, C++/Eigen) and statically embeds the vendored Eigen headers.

| Name | Version | Purpose | Bundled or downloaded | Upstream URL | License | Signed by ReciPro? | Notes |
|------|---------|---------|-----------------------|--------------|---------|--------------------|-------|
| OpenBLAS / LAPACK / GotoBLAS, LLVM compiler-rt | 0.3.34 / compiler-rt 22.1.8 | Complex EVD and C/Z GEMM in the two optimized x64 native DLLs | Statically linked | https://github.com/OpenMathLib/OpenBLAS | BSD notices and Apache-2.0 with LLVM exceptions | Part of native | See licenses/zgeev. |
| Eigen | 5.0.1-dev+master snapshot, upstream commit `17d8ddbd` (2026-09-03); updated 2026-09-05 (260905Cl) | Linear algebra (compiled into `Crystallography.Native.dll`) | Bundled as vendored header-only source; compiled in, not shipped as a separate library | https://eigen.tuxfamily.org/ | MPL-2.0 | N/A (compiled into a ReciPro-built native DLL; the DLL is not individually signed) | Version from `Eigen/Version` (WORLD 3, MAJOR 5, MINOR 0, PATCH 1; the snapshot commit and archive sha256 are recorded in `Crystallography.Native/THIRD-PARTY-NOTICES.md`). Preserve the MPL-2.0 notice. Optional LAPACKE/MKL Eigen backends in the header tree are inert (`EIGEN_USE_MKL` / `EIGEN_USE_BLAS` / `EIGEN_USE_LAPACKE` are never defined in the project sources). <!-- 260715Ch --> |
| Intel MKL | — | Not used (historical benchmark only) | Not bundled | — | — | — | **Not used and not redistributed.** `Crystallography.Native.vcxproj` sets `UseIntelMKL=No`; no MKL `.lib` linker inputs and no MKL DLL in the build output. The runtime MKL download and the `MathNet.Numerics.Providers.MKL` shim were removed (261203Cl); ReciPro runs Math.NET with its managed provider. MKL DLLs that a user downloaded with an earlier version stay where they are, but ReciPro no longer looks for or loads them. The local, unpublished `ReciPro.Benchmarks` can load them for a historical comparison only when built with `RECIPRO_HISTORICAL_MKL`. No MKL obligation. |

Other native runtime DLL that ships: `glfw3.dll` (zlib/libpng license) — see the next section for its per-architecture provenance. (The previously-bundled ffmpeg / x264 / x265 / zlib / MinGW-runtime DLLs were removed on 2026-05-30 — see the [video encoding](#video-encoding-via-media-foundation) section.)

### GLFW (bundled native windowing library)

`glfw3.dll` provides window/context creation for the OpenGL-based 3D views (via OpenTK). Its provenance differs per architecture:

| Architecture | Origin | Notes |
|---|---|---|
| win-x64 | `OpenTK.redist.glfw` NuGet runtime asset (restored version 3.4.0.44) | Upstream prebuilt binary, redistributed unchanged. |
| win-arm64 | **Built from unmodified upstream GLFW 3.4 release source by this repository's CI** (`.github/workflows/build-native-deps-arm64.yml`, windows-11-arm runner, CMake, static CRT `/MT`), because `OpenTK.redist.glfw` has no win-arm64 asset and GLFW publishes no official arm64 Windows binaries (glfw/glfw#2163). Committed at `ReciPro\native\win-arm64\glfw3.dll`. | Full provenance (source tarball URL + SHA256, build command, output SHA256, Actions run URL) in `ReciPro\native\win-arm64\glfw3.arm64.PROVENANCE.txt`; the zlib/libpng license text ships as `glfw3.LICENSE.txt`. |

In both cases GLFW (https://www.glfw.org/, zlib/libpng license) remains a third-party component and is not re-signed or relicensed as ReciPro's MIT code; building it from unmodified upstream source in this repository's CI does not make it ReciPro-maintained code (see [Code-signing note](#code-signing-note)).

### xraylib (bundled, third-party native data library)

This repository’s CI builds xraylib 4.2.1 for both x64 and ARM64. Before compilation the build replaces three unused data tables (`kissel_pe.dat`, `comptonprofiles.dat` and `auger_rates.dat`) with empty files. The provenance files record the source and binary hashes and the build commands.

| Name | Version | Purpose | Bundled or downloaded | Upstream URL | License | Signed by ReciPro? | Notes |
|------|---------|---------|-----------------------|--------------|---------|--------------------|-------|
| xraylib | 4.2.1 (`libxrl-11`) | X-ray scattering, attenuation, characteristic lines and fluorescence data | Bundled (DLL) | https://github.com/tschoonj/xraylib | BSD-3-Clause | No (third-party) | The BSD-3-Clause license text (`ReciPro\native\libxrl-11.LICENSE.txt`) ships alongside as `libxrl-11.LICENSE.txt`. Called from `Crystallography/Xraylib.cs` (P/Invoke, `ExactSpelling`). Recommended citation: T. Schoonjans et al. (2011) *Spectrochim. Acta Part B* **66**, 776-784, https://doi.org/10.1016/j.sab.2011.09.011. |

## Video encoding via Media Foundation

ReciPro previously bundled a **GPL** ffmpeg build (linking libx264 / libx265) for rotation-animation video export, loaded through the FFMediaToolkit wrapper. **This was removed on 2026-05-30.** Video export now uses the operating system's built-in **Windows Media Foundation** H.264 / H.265 encoder (`MediaFoundationVideoEncoder` in `Crystallography.Controls`, via direct `mfplat.dll` / `mfreadwrite.dll` P/Invoke — no third-party library).

Consequences:

- **No ffmpeg, libx264, libx265, zlib, or MinGW-runtime DLLs are bundled or distributed.** The `ReciPro\ffmpeg\` folder (11 DLLs) and the `FFMediaToolkit` NuGet reference were deleted from the project.
- **No GPL obligation.** The former source-availability requirement (from the GPL x264/x265 build) no longer applies.
- **H.264/H.265 codec patent licensing** is carried by the operating system (the OS-provided Media Foundation encoder is invoked, rather than a codec binary that ReciPro distributes).
- The Media Foundation interop code is ReciPro-authored (MIT) and built from this repository, so it is in the normal ReciPro signing scope — there is no longer any foreign codec binary to keep unsigned.

## Bundled and downloaded crystallographic data

### AMCSD (bundled)

| Item | Detail |
|------|--------|
| Name | American Mineralogist Crystal Structure Database (AMCSD) |
| Bundled or downloaded | **Bundled** — `AMCSD.cdb4` (~7.5 MB; single-file Brotli + MemoryPack compressed; proprietary `.cdb4` format, not raw AMC/CIF). Shipped via `ReciPro.csproj` `<Content Include="AMCSD.cdb4">` and copied to the user app-data folder at startup. |
| Content | "Over 21,000 crystal structures" (README); 21,588 structures; the database was rebuilt from the AMCSD source on 2026-12-02 (`.cdb4`, with powder diffraction lines). |
| Upstream URL | http://rruff.geo.arizona.edu/AMS/amcsd.php |
| Required citation | Downs, R. T. & Hall-Wallace, M. (2003). The American Mineralogist Crystal Structure Database. *American Mineralogist*, **88**, 247-250. (Already cited in README, both manuals, and this file.) |
| Signed by ReciPro? | N/A (data file, not code) — ships inside the ReciPro-signed installer. |
| Redistribution status | **Permitted.** Redistribution permission was obtained from one of the AMCSD maintainers. The underlying crystal-structure data are scientific facts published in peer-reviewed journals and are openly distributed by AMCSD/RRUFF (e.g. https://www.rruff.net/). Attribution is provided via the Downs & Hall-Wallace (2003) citation. The `.cdb4` carries no embedded attribution; attribution is satisfied via README/manuals/this file (an in-app citation on the Crystal Database window would further strengthen it). |

### COD (downloaded on demand)

| Item | Detail |
|------|--------|
| Name | Crystallography Open Database (COD) |
| Bundled or downloaded | **Downloaded on demand**, NOT bundled. About 970 MB (about 535,000 structures), fetched into the user app-data folder when COD is loaded and the local copy is missing or is not the latest. Same proprietary `.cdb4` (Brotli + MemoryPack) format as AMCSD, re-packaged by the author. |
| Download source | The **author's own GitHub mirror**: `https://github.com/seto77/CSManager/raw/master/COD/` (downloads `COD.cdb4` manifest, then parallel-downloads split parts `COD/COD.000 … COD.NNN`). Not streamed live from crystallography.net. |
| Upstream URL | https://www.crystallography.net/cod/ |
| License | COD data are released to the **public domain** / open terms; redistribution (including the author's CSManager mirror) is **permitted**. |
| Required citation | Added (2026-05-30) to README and both manuals: Gražulis et al. (2009) *J. Appl. Cryst.* **42**, 726-729 (https://doi.org/10.1107/S0021889809016690); Gražulis et al. (2012) *Nucleic Acids Research* **40**, D420-D427 (https://doi.org/10.1093/nar/gkr900). COD lists further papers (e.g. Vaitkus et al. 2021) on its citation page; `TODO: confirm` whether to include the full recommended set. |
| Signed by ReciPro? | N/A (downloaded data, not part of the signed installer). |
| Redistribution status | Permitted (public domain). `TODO: confirm` the redistribution/license note for the specific repackaged CSManager mirror snapshot (date/version), that it preserves COD's public-domain status, and that no individual COD entries carry non-redistributable depositor-specified licenses. |

### Hardcoded scientific data (compiled into the Crystallography core source — factual/public-domain, attribution by citation)

| Data | Source / citation | Status |
|------|-------------------|--------|
| X-ray atomic scattering factors | Waasmaier & Kirfel (1995) *Acta Cryst.* **A51**, 416-431 (also RHF/HF analytic forms, International Tables-style) | Cited in `AtomStatic.cs`. Also used (2026-08-11) as the f_x in the Mott-Bethe high-s tail of the electron absorptive (TDS) scattering factor. |
| Electron scattering factors | Peng et al. (1996, 1998) | Cited in `AtomStatic.cs`. |
| Electron scattering factors (Lorentzian + Gaussian) | Kirkland, E. J. (2010) *Advanced Computing in Electron Microscopy*, 2nd ed., Springer, Appendix C | Compiled into `AtomStatic.cs`; the default elastic scattering factors of neutral atoms in the electron calculations (from v.4.955, ions use Peng et al.); also served (2026-08-11) as the independent high-s referee when the Peng-to-Mott-Bethe join of the absorptive tail was chosen. |
| X-ray and electron scattering factors (first-principles, **not** a fit) | Temari dataset-factors v2.0.0 — see "Atomic scattering factor tables" below. | **Not hardcoded**: embedded binary resource `Crystallography.TemariFactors.bin`, read by `AtomStatic.TemariScattering`. Offered in FormBeamInteraction alongside Waasmaier-Kirfel (X-ray) and Peng / Kirkland / 8-Gaussian (electron). |
| Neutron coherent scattering lengths | Updated (2026-05-31) from the `periodictable` 2.1.0 neutron scattering table (`b_c`, fm), which is reproduced from Rauch, H. & Waschkowski, W. (2003). "Neutron Scattering Lengths" in *ILL Neutron Data Booklet*, 2nd ed., A.-J. Dianoux & G. Lander (eds.), pp. 1.1-1 to 1.1-17, with newer corrections/measurements noted by the `periodictable` project. Complex imaginary parts are derived in the same way as `periodictable`: `b_c - i sigma_a/(2000 lambda)` at lambda = 1.798 Å. See https://periodictable.readthedocs.io/en/latest/api/nsf.html. | Compiled into `AtomStatic.cs`; no runtime dependency on `periodictable`. Previous Sears (1992) / NIST NCNR values were replaced to avoid mixing old and newer recommended tables. |
| X-ray mass / linear absorption coefficients | NIST FFAST (Chantler), http://www.nist.gov/pml/data/ffast/index.cfm | Public-domain US-gov data; attribution recommended. |
| Elastic electron-scattering sampler | NIST Electron Elastic-Scattering Cross-Section Database (SRD 64) — `TODO: confirm` exact NIST SRD citation. | Compiled-in PCHIP form only; raw `E_*.TXT/E_*.BIN` are dev-only and NOT shipped. |
| Space-group / symmetry tables (530 settings: 230 ITA + 300 non-standard) | Derived from International Tables for Crystallography (ITA) — factual data; attribution to ITA recommended. `TODO: confirm`. | Hardcoded in core library source. |

### Inner-shell ionization tables (embedded binary resource, STEM-EDX and ALCHEMI)

`Crystallography.IonizationFsE0.bin` holds the ionization form factors F(s, E₀)
that the STEM-EDX and ALCHEMI paths use. It is generated by the same author, but
**it is not covered by ReciPro's MIT licence.** Temari publishes its software under
MIT and the datasets it generates under **CC BY 4.0**, deliberately and separately,
because MIT is written for software and is silent on the EU database right
(see `licenses/README.md` in the Temari repository). ReciPro redistributes a
*modified* form of that dataset, so the CC BY 4.0 attribution below applies.
<!-- 260811Cl 全面改稿: 旧版は「not third-party data」と書き、Temari を MIT とだけ記していた。
     ソフトは MIT でもデータは CC BY 4.0 で、ReciPro はその改変版を再配布している。 -->

| Item | Detail |
|------|--------|
| Material | Yusuke Seto, *Inner-shell ionization form factors F(s, E₀) for STEM-EDX: 525 channels (K, L1–L3, M1–M5) computed with Temari*, dataset version **7.0.0** (2026). |
| Creator and copyright | © 2026 Yusuke Seto. |
| Licence | **CC BY 4.0** — https://creativecommons.org/licenses/by/4.0/ |
| Link to the original | DOI [10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468) (this version; the version-independent DOI 10.5281/zenodo.21872049 resolves to the latest). Generator and documentation: https://github.com/seto77/Temari , https://seto77.github.io/Temari/ |
| **Changes made** | **Yes.** The published tables were repacked into a single binary resource (`tools/IonizationGen/pack_resource.py`, method 2: 1e-6 quantization + s-direction delta + byte-plane shuffle) and are read back by `IonizationFsTable`. The packing is lossy at the 1e-6 level by design — that floor is exactly one quantization code — and no value was recomputed. |
| Disclaimer | The dataset is offered as-is, without warranties or conditions of any kind (CC BY 4.0 §5). |
| Shipped version | dataset 7.0.0 / formatVersion 4: 525 channels, s grid 321 points to s = 16 Å⁻¹ (grid and format unchanged from 5.0.0; 7.0.0 is the first release computed with a finite nucleus). Generation record: `MANIFEST.md` inside the published archive (DOI above; a byte-identical mirror is attached to the Temari GitHub release `dataset-v7.0.0`). |
| What a user should cite | The dataset DOI above for the form factors, and Bote–Salvat (below) for the absolute cross sections. |
| Not included | No Oxley–Allen (2000) table and no µSTEM data are contained in the shipped resource. |

ReciPro embeds the packed table and does not recompute it at run time. The
prescription, its verification and its stated accuracy are **Temari's to state**,
not ReciPro's — see https://seto77.github.io/Temari/ .

| Item | Source | Status |
|------|--------|--------|
| Absolute ionization cross sections | Bote & Salvat, *Phys. Rev. A* **77** (2008) 042701, [doi:10.1103/PhysRevA.77.042701](https://doi.org/10.1103/PhysRevA.77.042701); Bote, Salvat, Jablonski & Powell, *At. Data Nucl. Data Tables* **95** (2009) 871–909, [doi:10.1016/j.adt.2009.08.001](https://doi.org/10.1016/j.adt.2009.08.001) (see also the 2011 erratum, *ibid.* **97**, 186). <!-- 260811Cl 訂正: 巻号が 96 になっていた。95 が正しい (Elsevier の書誌で照合) -->. Coefficients extracted from `usnistgov/BoteSalvatICX.jl` (The Unlicense — public domain). | Compiled into `Crystallography.BoteSalvat.bin`. Public domain; attribution by citation. Note that the cross section is the less certain half of the calculation, and that its uncertainty grows from the K line to the M line — Temari's manifest gives the figures. |

### Atomic scattering factor tables (embedded binary resource, Beam Interaction)

`Crystallography.TemariFactors.bin` holds the atomic scattering factors f_x(s) and
f_e(s) that the Beam Interaction window offers as an alternative to the fitted
parameterizations. Like the ionization tables above it comes from Temari, and like
them **it is not covered by ReciPro's MIT licence** — the software is MIT, the
datasets are CC BY 4.0, deliberately and separately. ReciPro redistributes a
*modified* form, so the attribution below applies.
<!-- 260818Cl 新設: 2 本目の CC BY 4.0 埋め込み資源。上のイオン化テーブルと同じ体裁で並べる。 -->

| Item | Detail |
|------|--------|
| Material | Yusuke Seto, *Atomic scattering factors f_x(s) and f_e(s) for 86 neutral atoms (Z = 1–86) computed with Temari*, dataset **dataset-factors v2.0.0** (2026). <!-- 260918Cl v1.0.0 → v2.0.0 --> |
| Creator and copyright | © 2026 Yusuke Seto. |
| Licence | **CC BY 4.0** — https://creativecommons.org/licenses/by/4.0/ |
| Link to the original | DOI [10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415) (this version; the version-independent DOI 10.5281/zenodo.22644247 resolves to the latest). Release [`dataset-factors-v2.0.0`](https://github.com/seto77/Temari/releases/tag/dataset-factors-v2.0.0), archive SHA-256 `0f6f7182…8d70a`. Generator and documentation: https://github.com/seto77/Temari , https://seto77.github.io/Temari/ |
| **Changes made** | **Yes.** All 7681 nodes are kept and the published interpolation contract is followed, but the values are **requantized** to an absolute step of 1e-10 electrons (f_x) and 1e-11 Å (f_e) before being delta-coded and Brotli-compressed (`tools/TemariFactorsGen/pack_temari_factors.py`). The largest deviation from the published values is 5e-11 / 5e-12 — one tenth of the 11-significant-digit rounding Temari itself applied on release. This is a conversion difference from the published values, not a statement about their physical accuracy (see the next row). Nothing was recomputed. |
| Disclaimer | The dataset is offered as-is, without warranties or conditions of any kind (CC BY 4.0 §5). |
| Shipped version | dataset-factors 2.0.0, `model_id` `DHFS-KLI-DTM1-dt16-neutral-v1`: 86 elements, s grid 7681 points to s = 6 Å⁻¹. Full Dirac SCF with exact KLI exchange. Every table is declared `artifact_role = computed` / `certification_status = not_certified`: **the dataset claims no rigorous error bound** (the stopping-error bound that v1.0.0 had claimed was withdrawn by its author). ReciPro's packer verifies that the tables belong to the published release (manifest SHA-256 `d43230df…68c5c` and per-file SHA-256, through Temari's own reference loader) and verifies its own conversion; it adds no accuracy claim of its own. |
| Scope limits | **Neutral atoms only, Z = 1–86.** Ions and Z = 87–98 have no entry and are shown blank rather than substituted. f_e follows the Peng / Doyle–Turner convention and does **not** include the relativistic factor γ. |
| What a user should cite | The dataset DOI above for the scattering factors (this version: 10.5281/zenodo.22820415). ReciPro's own requantization is not part of the dataset and should not be cited as such. |

⚠ ReciPro follows Temari's published interpolation rules (cubic in s with a clamped
left end for f_x; cubic in t = s² for f_e) but, because it stores requantized values,
it **cannot and does not claim to pass Temari's executable contract**, whose tolerance
is relative 1e-12. See `.project-guidance/ReciPro/ReciPro_Temari散乱因子統合_指示書.md` §7.2.

## Fonts, icons, images, and sample data

| Category | Detail | Third-party attribution |
|----------|--------|--------------------------|
| Fonts | **No fonts (.ttf/.otf) are bundled or shipped** with the app. UI relies on OS-installed fonts (English = Segoe UI, Japanese = Yu Gothic UI). | None required. The only `.ttf` files in the repo tree (Font Awesome, SIL OFL 1.1) live in the MkDocs docs build virtualenv (`docs/.venv-docs`) and are used for the GitHub Pages website only — not in the installer. `TODO: confirm` `docs/.venv-docs` is gitignored and never packaged into the MSI. |
| Icons | App and per-window icons (`App.ico`, `Kaeru.ico`, `Stereo.ico`, `Structure.ico`, `electron.ico`, `EBSD.ico`) appear to be **ReciPro's own original artwork**. `App.ico` is embedded in the exe; no standalone `.ico` is shipped. No third-party icon sets are embedded in the app. | None found. |
| Images | UI / equation / diagram PNGs in `ReciPro\image\` appear to be **ReciPro's own**, generated from `image\Equations.pptx` / `アイコン.cvx`. | None found. `TODO: confirm` none of the equation/diagram PNGs were copied from a third-party publication. |
| Sample data | `initial.xml` (~66 default crystals seeded on first run) — ReciPro's own format/content, author-created. Shipped via `ReciPro.csproj`. | None required. |
| Demo media | `img\recipro_demo.mp4` (~10 MB) — ReciPro's own. `TODO: confirm` whether it ships (not referenced in csproj `Content`; appears not to be packaged). | None required. |
| Manuals / PDFs | The current manual is on [GitHub Pages](https://seto77.github.io/ReciPro/). Earlier PDFs are archived separately. | None required. |

## Code-signing note

Third-party binaries must **not** be re-signed as if they were maintained by ReciPro. In particular:

- The redistributed **NuGet runtime DLLs** (OpenTK and its win-x64 `glfw3.dll`, MathNet.Numerics, IronPython, BitMiracle.LibTiff.NET, MemoryPack, PureHDF, WpfMath, System.Management, System.Numerics.Tensors, etc.) keep their own upstream provenance and licenses as listed above and must not be re-signed or relicensed as ReciPro's MIT code.
- Both x64 and ARM64 builds of `libxrl-11.dll` are third-party components distributed under the xraylib BSD-3-Clause license.
- The win-arm64 **GLFW** DLL (`glfw3.dll`, zlib/libpng), likewise compiled from unmodified upstream source by this repository's CI, is a third-party component under the same rule.

Since v.4.942, SignPath signs the x64 WiX MSI container and the x64 portable single-file `ReciPro.exe` before release. The framework-dependent executable and DLLs inside the MSI are not individually signed; their integrity is covered by the signed MSI container. The loose `Crystallography.Native*.dll` files in the x64 portable ZIP are also not individually signed. The experimental Arm64 MSI, portable executable, and native DLLs currently remain unsigned. In both portable packages, third-party libraries embedded inside the single-file bundle retain their own provenance and are not individually re-signed. See `CODE_SIGNING.md` for the release-artifact signing policy. This notice is not a substitute for the upstream license texts — refer to each upstream project or data provider for authoritative terms. <!-- 260715Ch: verified against release.yml and v.4.943 artifacts -->

## MCP dependency licenses and notices

### ModelContextProtocol.Core 2.5.0

© Model Context Protocol a Series of LF Projects, LLC.

[LICENSE](https://github.com/modelcontextprotocol/csharp-sdk/blob/4e4544d127659e0966aeaa404c12932cc0e1572f/LICENSE)

````text
The MCP project is undergoing a licensing transition from the MIT License to the Apache License, Version 2.0 ("Apache-2.0"). All new code and specification contributions to the project are licensed under Apache-2.0. Documentation contributions (excluding specifications) are licensed under CC-BY-4.0.

Contributions for which relicensing consent has been obtained are licensed under Apache-2.0. Contributions made by authors who originally licensed their work under the MIT License and who have not yet granted explicit permission to relicense remain licensed under the MIT License.

No rights beyond those granted by the applicable original license are conveyed for such contributions.

---

                                 Apache License
                           Version 2.0, January 2004
                        http://www.apache.org/licenses/

   TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

   1. Definitions.

      "License" shall mean the terms and conditions for use, reproduction,
      and distribution as defined by Sections 1 through 9 of this document.

      "Licensor" shall mean the copyright owner or entity authorized by
      the copyright owner that is granting the License.

      "Legal Entity" shall mean the union of the acting entity and all
      other entities that control, are controlled by, or are under common
      control with that entity. For the purposes of this definition,
      "control" means (i) the power, direct or indirect, to cause the
      direction or management of such entity, whether by contract or
      otherwise, or (ii) ownership of fifty percent (50%) or more of the
      outstanding shares, or (iii) beneficial ownership of such entity.

      "You" (or "Your") shall mean an individual or Legal Entity
      exercising permissions granted by this License.

      "Source" form shall mean the preferred form for making modifications,
      including but not limited to software source code, documentation
      source, and configuration files.

      "Object" form shall mean any form resulting from mechanical
      transformation or translation of a Source form, including but
      not limited to compiled object code, generated documentation,
      and conversions to other media types.

      "Work" shall mean the work of authorship, whether in Source or
      Object form, made available under the License, as indicated by a
      copyright notice that is included in or attached to the work
      (an example is provided in the Appendix below).

      "Derivative Works" shall mean any work, whether in Source or Object
      form, that is based on (or derived from) the Work and for which the
      editorial revisions, annotations, elaborations, or other modifications
      represent, as a whole, an original work of authorship. For the purposes
      of this License, Derivative Works shall not include works that remain
      separable from, or merely link (or bind by name) to the interfaces of,
      the Work and Derivative Works thereof.

      "Contribution" shall mean any work of authorship, including
      the original version of the Work and any modifications or additions
      to that Work or Derivative Works thereof, that is intentionally
      submitted to the Licensor for inclusion in the Work by the copyright
      owner or by an individual or Legal Entity authorized to submit on behalf
      of the copyright owner. For the purposes of this definition, "submitted"
      means any form of electronic, verbal, or written communication sent
      to the Licensor or its representatives, including but not limited to
      communication on electronic mailing lists, source code control systems,
      and issue tracking systems that are managed by, or on behalf of, the
      Licensor for the purpose of discussing and improving the Work, but
      excluding communication that is conspicuously marked or otherwise
      designated in writing by the copyright owner as "Not a Contribution."

      "Contributor" shall mean Licensor and any individual or Legal Entity
      on behalf of whom a Contribution has been received by Licensor and
      subsequently incorporated within the Work.

   2. Grant of Copyright License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      copyright license to reproduce, prepare Derivative Works of,
      publicly display, publicly perform, sublicense, and distribute the
      Work and such Derivative Works in Source or Object form.

   3. Grant of Patent License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      (except as stated in this section) patent license to make, have made,
      use, offer to sell, sell, import, and otherwise transfer the Work,
      where such license applies only to those patent claims licensable
      by such Contributor that are necessarily infringed by their
      Contribution(s) alone or by combination of their Contribution(s)
      with the Work to which such Contribution(s) was submitted. If You
      institute patent litigation against any entity (including a
      cross-claim or counterclaim in a lawsuit) alleging that the Work
      or a Contribution incorporated within the Work constitutes direct
      or contributory patent infringement, then any patent licenses
      granted to You under this License for that Work shall terminate
      as of the date such litigation is filed.

   4. Redistribution. You may reproduce and distribute copies of the
      Work or Derivative Works thereof in any medium, with or without
      modifications, and in Source or Object form, provided that You
      meet the following conditions:

      (a) You must give any other recipients of the Work or
          Derivative Works a copy of this License; and

      (b) You must cause any modified files to carry prominent notices
          stating that You changed the files; and

      (c) You must retain, in the Source form of any Derivative Works
          that You distribute, all copyright, patent, trademark, and
          attribution notices from the Source form of the Work,
          excluding those notices that do not pertain to any part of
          the Derivative Works; and

      (d) If the Work includes a "NOTICE" text file as part of its
          distribution, then any Derivative Works that You distribute must
          include a readable copy of the attribution notices contained
          within such NOTICE file, excluding those notices that do not
          pertain to any part of the Derivative Works, in at least one
          of the following places: within a NOTICE text file distributed
          as part of the Derivative Works; within the Source form or
          documentation, if provided along with the Derivative Works; or,
          within a display generated by the Derivative Works, if and
          wherever such third-party notices normally appear. The contents
          of the NOTICE file are for informational purposes only and
          do not modify the License. You may add Your own attribution
          notices within Derivative Works that You distribute, alongside
          or as an addendum to the NOTICE text from the Work, provided
          that such additional attribution notices cannot be construed
          as modifying the License.

      You may add Your own copyright statement to Your modifications and
      may provide additional or different license terms and conditions
      for use, reproduction, or distribution of Your modifications, or
      for any such Derivative Works as a whole, provided Your use,
      reproduction, and distribution of the Work otherwise complies with
      the conditions stated in this License.

   5. Submission of Contributions. Unless You explicitly state otherwise,
      any Contribution intentionally submitted for inclusion in the Work
      by You to the Licensor shall be under the terms and conditions of
      this License, without any additional terms or conditions.
      Notwithstanding the above, nothing herein shall supersede or modify
      the terms of any separate license agreement you may have executed
      with Licensor regarding such Contributions.

   6. Trademarks. This License does not grant permission to use the trade
      names, trademarks, service marks, or product names of the Licensor,
      except as required for reasonable and customary use in describing the
      origin of the Work and reproducing the content of the NOTICE file.

   7. Disclaimer of Warranty. Unless required by applicable law or
      agreed to in writing, Licensor provides the Work (and each
      Contributor provides its Contributions) on an "AS IS" BASIS,
      WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
      implied, including, without limitation, any warranties or conditions
      of TITLE, NON-INFRINGEMENT, MERCHANTABILITY, or FITNESS FOR A
      PARTICULAR PURPOSE. You are solely responsible for determining the
      appropriateness of using or redistributing the Work and assume any
      risks associated with Your exercise of permissions under this License.

   8. Limitation of Liability. In no event and under no legal theory,
      whether in tort (including negligence), contract, or otherwise,
      unless required by applicable law (such as deliberate and grossly
      negligent acts) or agreed to in writing, shall any Contributor be
      liable to You for damages, including any direct, indirect, special,
      incidental, or consequential damages of any character arising as a
      result of this License or out of the use or inability to use the
      Work (including but not limited to damages for loss of goodwill,
      work stoppage, computer failure or malfunction, or any and all
      other commercial damages or losses), even if such Contributor
      has been advised of the possibility of such damages.

   9. Accepting Warranty or Additional Liability. While redistributing
      the Work or Derivative Works thereof, You may choose to offer,
      and charge a fee for, acceptance of support, warranty, indemnity,
      or other liability obligations and/or rights consistent with this
      License. However, in accepting such obligations, You may act only
      on Your own behalf and on Your sole responsibility, not on behalf
      of any other Contributor, and only if You agree to indemnify,
      defend, and hold each Contributor harmless for any liability
      incurred by, or claims asserted against, such Contributor by reason
      of your accepting any such warranty or additional liability.

   END OF TERMS AND CONDITIONS

---

MIT License

Copyright (c) 2024-2026 Model Context Protocol a Series of LF Projects, LLC.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

---

Creative Commons Attribution 4.0 International (CC-BY-4.0)

Documentation in this project (excluding specifications) is licensed under
CC-BY-4.0. See https://creativecommons.org/licenses/by/4.0/legalcode for
the full license text.
````

[THIRD-PARTY-NOTICES.txt](https://github.com/modelcontextprotocol/csharp-sdk/blob/4e4544d127659e0966aeaa404c12932cc0e1572f/THIRD-PARTY-NOTICES.txt)

````text
The MCP C# SDK uses third-party libraries or other resources that may be
distributed under licenses different than the MCP C# SDK software.

In the event that we accidentally failed to list a required notice, please
bring it to our attention. Post an issue or email us:

           dotnet@microsoft.com

The attached notices are provided for information only.

License notice for mcpdotnet
----------------------------

MIT License

Copyright (c) 2024 Peder Holdgaard Pedersen

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

License notice for Polyfills
----------------------------------

The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

License notice for URI Template Tests
-------------------------------------

Copyright 2011- The Authors

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
````

### Microsoft.Extensions.AI.Abstractions 11.1.0

© Microsoft Corporation. All rights reserved.

[LICENSE](https://github.com/dotnet/extensions/blob/ec513f282588f3913b27da41b51bca01c333b3a7/LICENSE)

````text
The MIT License (MIT)

Copyright (c) .NET Foundation. All rights reserved.

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
````

[THIRD-PARTY-NOTICES.TXT](https://github.com/dotnet/extensions/blob/ec513f282588f3913b27da41b51bca01c333b3a7/THIRD-PARTY-NOTICES.TXT)

````text
.NET Core uses third-party libraries or other resources that may be
distributed under licenses different than the .NET Core software.

In the event that we accidentally failed to list a required notice, please
bring it to our attention. Post an issue or email us:

           dotnet@microsoft.com

The attached notices are provided for information only.
````
