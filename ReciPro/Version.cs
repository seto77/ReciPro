namespace ReciPro;

internal static class Version
{
    public const string Software = "ReciPro";
    public const string Author = "Y. Seto && M. Ohtsuka";
    
    //260805Cl 表記統一: 版番と日付括弧の間にスペースを1つ入れる。⚠この行より上の行(このコメント含む)に版番キーワード (v-e-r の 3 文字) を書かない (CI と旧版の更新チェックが History 先頭行より先に拾う。260820Cl: このコメント自身がそれを含んでいて v.4.947 のリリースノートがコメント文になった。CI 側は版番の数字まで見るよう修正済み)
    public const string History =
        "History" +
        "\r\n ver4.957 (2026/12/21)  The new Shared matrix method for STEM and corrections to atomic displacement parameters can change images, EDX maps and diffraction intensities. ReciPro starts faster and supports AI assistants through MCP (preview)." + // 261221Cl 追加
        "\r\n ver4.956 (2026/12/09)  Fixed the diffraction simulator closing on some AMD GPUs (OpenGL transparency is prepared only when needed); CBED and STEM follow the displacement-tensor absorption option; the MKL download is removed and large eigenproblems use a bundled ZGEEV. (see https://github.com/seto77/ReciPro/issues/75)" + // 261209Cl 追加
        "\r\n ver4.955 (2026/12/02)  Electron scattering factors of neutral atoms default to Kirkland; SAED/HRTEM/PED absorption uses the full displacement tensor; crystal databases use the new cdb4 format (COD is downloaded again); fixed negative and hexagonal ADPs." + // 261202Cl 追加
        "\r\n ver4.954 (2026/11/24)  Spot ID v2 measures the angle of three spots (Shift+click) and reads LZW/Deflate/PackBits TIFF; EBSD saves and loads master patterns (compact new format) and has a File menu; unified mouse zoom and menus, with Shortcut hints menus. (see https://github.com/seto77/ReciPro/issues/74)" + // 261124Cl 追加
        "\r\n ver4.953 (2026/11/21)  Fixed a start-up crash of v.4.952 at 150 % display scaling. Dynamical calculations (SAED/PED, CBED, STEM, HRTEM, Kikuchi, EBSD) now report numeric failures instead of showing stale results; fixed EBSD master patterns on hexagonal grids." + // 261121Cl 追加
        "\r\n ver4.952 (2026/11/17)  Moved to .NET 11 (the MSI build needs .NET Desktop Runtime 11.0). Fixed many calculation errors (STEM TDS/EDX depth phase, anisotropic ADPs, CIF/AMCSD reading, EBSD, diffraction simulator, Spot ID); the Monte Carlo uses a new stopping power. (see https://github.com/seto77/ReciPro/issues/73)" + // 261117Cl 追加
        "\r\n ver4.951 (2026/11/05)  Added 'Details of the chemical composition' to the crystal right-click menu (wt%, at%, normalized atoms, oxide/halide/sulfide conversion). Hidden windows no longer block Windows shutdown, and reordered atoms keep their display checks." + // 261105Cl 追加
        "\r\n ver4.950 (2026/11/04)  EBSD now asks before building a master pattern when atoms have B = 0, which gave a blank pattern. Fixed beam selection that varied between runs for body-centred crystals and U0 carried over between energies in EBSD; atomic weights follow CIAAW 2024. (see https://github.com/seto77/ReciPro/issues/68)" + // 261104Cl 追加
        "\r\n ver4.949 (2026/10/04)  Reworked the EBSD simulation (non-local backscatter source on by default, Monte Carlo depth and energy modelling, background flattening, zone-axis picking, rotation movie). Updated the embedded Temari ionization (dataset 7.0.0) and scattering-factor (dataset-factors v2.0.0, now also in the TDS absorption) tables, fixed an error in the native EBSD solver (v.4.918–v.4.948), and added optional X-ray line series to STEM-EDX and ALCHEMI." + // 261004Cl 追加
        "\r\n ver4.948 (2026/08/30)  Fixed a long-standing error in the Bloch-wave dynamical calculation that scaled each diffracted amplitude by P_g/P_0. Zone-axis SAED, HRTEM and STEM are unaffected; EBSD, Kikuchi bands and HOLZ reflections were affected most." + // 260830Cl 追加
        "\r\n ver4.947 (2026/08/20)  Added an ALCHEMI simulator (preview): site-resolved ionization rocking curves along a systematic row by the Bloch-wave method, with angular-spread convolution, provenance-tagged CSV export and a manual page in 11 languages. Added dynamical Kikuchi bands to the diffraction simulator, Temari scattering factors and an integral absorptive factor to Beam Interaction, saving of EBSD patterns and a CITATION.cff, and fixed the R(%) round-trip in Spot ID." + // 260820Cl 追加
        "\r\n ver4.946 (2026/08/05)  Added STEM-EDX simulation: characteristic X-ray (inner-shell ionization) maps computed alongside STEM images by the Bloch-wave method, using original fully relativistic ionization form-factor tables (K: C-Sn, L: Ca-Rn), documented in 11 languages. Also let macros create and edit crystals and drive the Structure Viewer, and added a see-through mesh style for coordination polyhedra." + // 260805Cl 追加
        "\r\n ver4.945 (2026/08/03)  Added dark mode support, improved keyboard and mouse operability, enhanced the indexing of experimental EBSD patterns with an automatic detector-geometry calibration, and fixed many bugs including a startup crash at high DPI." + // 260802Cl 追加 (260803Cl リリース日に合わせ日付更新)
        "\r\n ver4.944 (2026/07/25)  Added indexing of experimental EBSD patterns (orientation search and detector calibration), added external macro control via a named pipe and unattended command-line execution, added table (CSV) export to 'Spot ID' and diffraction spot information, and improved performance and fixed many bugs across the application." + // 260725Cl 追加
        "\r\n ver4.943 (2026/07/15)  Added a 'Group Relations' function to explore group–subgroup relations of space groups (maximal subgroups/supergroups, Bärnighausen trees, and symmetry-element diagrams), and further accelerated STEM simulations with optional Intel MKL support." +
        "\r\n ver4.942 (2026/07/01)  Enabled digital code signing of the installer and portable executable, provided free by SignPath Foundation." +
        "\r\n ver4.941 (2026/06/23)  Added multi-language UI support and fixed many bugs." +
        "\r\n ver4.940 (2026/06/14)  Improved the accuracy of ionic elastic scattering factor calculations, and reorganized the distribution package formats." +
        "\r\n ver4.939 (2026/06/13)  Enhanced support for Arm64 environments and fixed bugs in Beam Interactions." +
        "\r\n ver4.938 (2026/06/11)  Slightly accelerated STEM simulation and other calculations, and added experimental support for running on macOS via Wine." +
        "\r\n ver4.937 (2026/06/08)  Substantially overhauled 'Scattering Factor' and released it as 'Beam Interaction', now including information on absorption coefficients and fluorescence." +
        "\r\n ver4.936 (2026/06/04)  Further reduced the distribution size by eliminating redundant data." +
        "\r\n ver4.935 (2026/06/02)  Added a portable ZIP distribution, improved the manual, and fixed bugs." +
        "\r\n ver4.934 (2026/05/30)  Improved the video encoding engine and reduced the distribution size." +
        "\r\n ver4.933 (2026/05/29)  Fixed OpenGL rendering corruption on Windows on ARM (x64 emulation)." +
        "\r\n ver4.932 (2026/05/28)  Improved the manual and enhanced stereographic projection features. (see https://github.com/seto77/ReciPro/issues/58)" +
        "\r\n ver4.931 (2026/05/19)  Fixed GUI layout issues that occurred under high-DPI display settings. (see https://github.com/seto77/ReciPro/issues/59)" +
        "\r\n ver4.930 (2026/05/17)  Fixed great circle rendering and added a cursor-position plane/axis index readout in the stereographic projection. (see https://github.com/seto77/ReciPro/issues/58)" +
        "\r\n ver4.929 (2026/05/13)  Fixed bugs in symmetry element rendering in 'Structure Viewer' and improved its performance." +
        "\r\n ver4.928 (2026/05/09)  Added a function to render symmetry elements in 'Structure Viewer'." +
        "\r\n ver4.927 (2026/05/04)  Substantially expanded 'Symmetry Information' to render ITC Vol.A style schematic diagrams of symmetry elements and general positions." +
        "\r\n ver4.926 (2026/04/25)  Added support for Miller-Bravais index notation (hkil 4-index representation of lattice planes for trigonal/hexagonal crystal systems). (see https://github.com/seto77/ReciPro/issues/54)" +
        "\r\n ver4.925 (2026/04/20)  Hardened the app startup so it continues even when OpenGL initialization fails. (see https://github.com/seto77/ReciPro/issues/55)" +
        "\r\n ver4.924 (2026/04/15)  Enhanced the macro-related features." +
        "\r\n ver4.923 (2026/04/05)  Fixed minor bugs. " +
        "\r\n ver4.922 (2026/04/05)  Greatly reduced the size of the installer package." +
        "\r\n ver4.921 (2026/04/01)  Improved the EBSD simulation, and fixed many minor bugs." +
        "\r\n ver4.919 (2026/03/20)  Improved the OpenGL renderings and EBSD simulations, and fixed many minor bugs." +
        "\r\n ver4.918 (2026/03/13)  Improved the Native Library to enable automatic switching between non-AVX, AVX2 and AVX512." +
        "\r\n ver4.917 (2026/03/05)  Added several 'Macro' functions (see https://github.com/seto77/ReciPro/issues/36)." +
        "\r\n ver4.916 (2026/01/14)  Fixed an issue with loading Crystallography.Native.dll." +
        "\r\n ver4.915 (2025/12/25)  Improved: Equivalent axes/planes can be color-coded in 'Stereonet'." +
        "\r\n ver4.914 (2025/12/21)  Added: 'TEM holder simulation' to 'Diffraction Simulator'. Miller-Bravais index option to 'Stereonet'. (see https://github.com/seto77/ReciPro/issues/52)" +
        "\r\n ver4.913 (2025/12/12)  Fixed bugs on program update and crystal database functions." +
        "\r\n ver4.912 (2025/12/10)  Updated AMCSD database. Improved to run on Windows on ARM64." +
        "\r\n ver4.910 (2025/11/26)  Updated: .Net Desktop Runtime 9 to 10. Fixed minor bugs." +
        "\r\n ver4.909 (2025/10/29)  Fixed a minor bug." +
        "\r\n ver4.907 (2025/10/28)  Fixed a minor bug." +
        "\r\n ver4.906 (2025/09/26)  Fixed a minor bug. Renewed the Eigen library." +
        "\r\n ver4.905 (2025/09/14)  Added several 'Macro' functions." +
        "\r\n ver4.904 (2025/08/04)  Fixed a minor bug." +
        "\r\n ver4.903 (2025/05/29)  Improved the 'Crystal Database' function. COD has been available." +
        "\r\n ver4.902 (2025/05/13)  Fixed a minor bug." +
        "\r\n ver4.901 (2025/04/10)  Added several 'Macro' functions (ReciPro.Crystal.*). See https://seto77.github.io/ReciPro/en/20-macro/." +
        "\r\n ver4.900 (2025/04/08)  Fixed a minor bug." +
        "\r\n ver4.899 (2025/04/01)  Added some built-in functions for macro (see https://github.com/seto77/ReciPro/issues/45)." +
        "\r\n ver4.898 (2025/03/04)  Added right-click menus for the selected crystal. Fixed a bug related to https://github.com/seto77/ReciPro/issues/44." +
        "\r\n ver4.897 (2025/01/30)  Improved: The macro function has been enhanced. See https://seto77.github.io/ReciPro/en/20-macro/." +
        "\r\n ver4.896 (2025/01/17)  Fixed some bugs on OpenGL renderings." +
        "\r\n ver4.895 (2024/11/14)  Updated: .Net Desktop Runtime 8.0 to 9.0. Updated the bundled crystal database." +
        "\r\n ver4.894 (2024/11/01)  Fixed bugs on the 'Diffraction Simulator' and 'HRTEM/STEM simulator' (thanks to lukmuk-san and Nakamura-san!)." +
        "\r\n ver4.892 (2024/10/04)  Added several 'Macro' functions." +
        "\r\n ver4.891 (2024/09/06)  Added the function to simulate electron trajectories based on the Monte Carlo method." +
        "\r\n ver4.890 (2024/08/10)  Improved 'Macro' functions." +
        "\r\n ver4.889 (2024/08/09)  Fixed bugs on the 'Diffraction Simulator'." +
        "\r\n ver4.888 (2024/08/07)  Added the 'Kikuchi line pairs' projection mode to the 'Stereonet' simulation. (see https://github.com/seto77/ReciPro/issues/35)" +
        "\r\n ver4.887 (2024/07/30)  Fixed a minor bug." +
        "\r\n ver4.886 (2024/07/20)  Added horizontal/vertical flip and color inversion functions for 'Diffraction Simulator'  (see https://github.com/seto77/ReciPro/issues/35)." +
        "\r\n ver4.885 (2024/06/20)  Fixed a bug and typo in the 'Diffraction Spot Information' (see https://github.com/seto77/ReciPro/issues/34, thanks to tianyu-liu-san)." +
        "\r\n ver4.884 (2024/05/24)  Fixed a bug in the calculations of dynamical theory." +
        "\r\n ver4.883 (2024/04/06)  Fixed minor bugs in the 'CBED setting'. Update bundled libraries." +
        "\r\n ver4.882 (2024/03/16)  Improved GUI in the 'Diffraction simulator'. (see https://github.com/seto77/ReciPro/issues/30, thanks to lukmuk-san)" +
        "\r\n ver4.881 (2024/03/11)  Checked security problem (see https://github.com/seto77/ReciPro/issues/31)." +
        "\r\n ver4.880 (2024/03/09)  Improved GUI in the 'Diffraction simulator'. (see https://github.com/seto77/ReciPro/issues/30, thanks to lukmuk-san)" +
        "\r\n ver4.879 (2024/03/05)  Fixed GUI in the 'HRTEM/STEM simulator'. (see https://github.com/seto77/ReciPro/issues/29, thanks to JingshanDu-san)" +
        "\r\n ver4.878 (2024/02/13)  Added options for saving movies." +
        "\r\n ver4.877 (2024/02/11)  Added: Back Laue camera mode (X-ray diffraction) (see https://github.com/seto77/ReciPro/issues/28). Improved registry read/write behaviour at startup." +
        "\r\n ver4.876 (2023/12/21)  Fixed an issue where icon images were not displayed correctly." +
        "\r\n ver4.874 (2023/12/08)  Improved 'Structure Viewer': Double-clicking on an atom to display its coordination environment, etc." +
        "\r\n ver4.873 (2023/12/07)  Improved the bounds options on 'Structure Viewer'." +
        "\r\n ver4.871 (2023/11/29)  Fixed bugs on 'Structure Viewer'." +
        "\r\n ver4.870 (2023/11/21)  Target framework has been changed to .Net Desktop Runtime 8.0." +
        "\r\n ver4.869 (2023/10/26)  Added the function to simulate the Ewald sphere and the reciprocal vectors to 'Diffraction Simulator'." +
        "\r\n ver4.868 (2023/10/23)  Fixed an issue with text rendering using OpenGL (see https://github.com/seto77/ReciPro/issues/26)." +
        "\r\n ver4.867 (2023/08/04)  Improved the interface of SpotID v2 (see https://github.com/seto77/ReciPro/issues/25)." +
        "\r\n ver4.866 (2023/08/01)  AVX2 support temporarily suspended. Fixed a bug when using AMD Radeon GPUs." +
        "\r\n ver4.865 (2023/06/23)  Fixed: GUI issues when changing language." +
        "\r\n ver4.864 (2023/06/19)  Added: the length and F (structure factor) of the g vector are displayed when the spot is double-clicked (see https://github.com/seto77/ReciPro/issues/21)." +
        "\r\n ver4.862 (2023/05/16)  Fixed minor bugs. Improved macro functions. Added command-line options." +
        "\r\n ver4.861 (2023/04/12)  Added macro functions to automate various tasks (mainly 'Diffraction Simulator' at the moment). " +
        "\r\n ver4.860 (2023/04/06)  Improved CIF file loading compatibility (see https://github.com/seto77/ReciPro/issues/19)." +
        "\r\n ver4.859 (2023/03/31)  Fixed a minor bug on HRTEM/STEM simulation." +
        "\r\n ver4.858 (2023/03/30)  Fixed a minor bug on HRTEM/STEM simulation." +
        "\r\n ver4.857 (2023/03/30)  Improved several features on HRTEM/STEM simulation." +
        "\r\n ver4.856 (2023/03/23)  Fixed minor GUI bugs on HRTEM/STEM simulation." +
        "\r\n ver4.855 (2023/03/23)  Added a feature to save simulation conditions in HRTEM/STEM simulation." +
        "\r\n ver4.854 (2023/03/11)  Fixed minor GUI bugs on HRTEM/STEM simulation." +
        "\r\n ver4.853 (2023/03/09)  Corrected errors in formulas in STEM simulations. Added LA-CBED calculation mode." +
        "\r\n ver4.852 (2023/03/04)  Fixed minor GUI bugs on HRTEM/STEM simulation." +
        "\r\n ver4.851 (2023/03/02)  Fixed minor GUI bugs on HRTEM/STEM simulation." +
        "\r\n ver4.850 (2023/03/01)  Improved STEM simulation. If you find anything wrong with the STEM simulation, please report anything!" +
        "\r\n ver4.849 (2023/02/11)  Improved: Overall speedup with SIMD calculation." +
        "\r\n ver4.848 (2022/12/28)  Added the function to convert the current space group to a convertible space group. Fixed minor bugs on 'Spot ID v1'." +
        "\r\n ver4.847 (2022/12/23)  Added functions to save/copy images for 'Spot ID v2'." +
        "\r\n ver4.845 (2022/12/20)  Fixed minor bugs. Improved compatibility for reading Tiff format files." +
        "\r\n ver4.843 (2022/11/29)  Fixed minor bugs." +
        "\r\n ver4.841 (2022/11/16)  Target framework has been changed to .Net Desktop Runtime 7.0." +
        "\r\n ver4.840 (2022/11/10)  Fixed a bug that occurred when starting 'Diffraction Simulator' (see https://github.com/seto77/ReciPro/issues/16)." +
        "\r\n ver4.839 (2022/11/07)  Added a function to simulate X-ray precession camera." +
        "\r\n ver4.838 (2022/10/21)  Improved compatibility of importing CIF files." +
        "\r\n ver4.837 (2022/10/20)  Added a function to output superstructure." +
        "\r\n ver4.836 (2022/08/30)  The compiler for C++ code was changed to Clang." +
        "\r\n ver4.835 (2022/08/09)  Improved compatibility for reading DM3 format files. " +
        "\r\n ver4.834 (2022/07/08)  Improved the function to generate movies. " +
        "\r\n ver4.833 (2022/06/24)  Added the function to generate movies for 'Structure Viewer'." +
        "\r\n ver4.832 (2022/06/23)  Added the function to render stereonet projection with OpenGL." +
        "\r\n ver4.831 (2022/05/14)  Fixed minor bugs on the HRTEM function." +
        "\r\n ver4.830 (2022/04/14)  Some libraries are updated. Improved the HRTEM function (see https://github.com/seto77/ReciPro/issues/13)." +
        "\r\n ver4.829 (2022/01/04)  Minor update on 'Spot ID v2' (see https://github.com/seto77/ReciPro/issues/11)." +
        "\r\n ver4.828 (2021/12/15)  Updated the crystal database." +
        "\r\n ver4.827 (2021/12/01)  Fixed a CultureInfo problem. (see https://github.com/seto77/ReciPro/issues/10)" +
        "\r\n ver4.826 (2021/11/18)  Fixed minor bugs." +
        "\r\n ver4.820 (2021/11/12)  Target framework has been changed to .Net Desktop Runtime 6.0." +
        "\r\n ver4.819 (2021/10/27)  Improved the interface of Kikuchi line simulation. Speed up & fix bug on the dynamical diffraction simulator." +
        "\r\n ver4.817 (2021/09/17)  Fixed minor bugs." +
        "\r\n ver4.815 (2021/09/02)  Improved: User interfaces and tooltips." +
        "\r\n ver4.814 (2021/08/29)  Fixed minor bugs: Drawing overlapping area of CBED disks (see https://github.com/seto77/ReciPro/issues/8)." +
        "\r\n ver4.813 (2021/08/28)  Fixed minor bugs on HRTEM simulation (see https://github.com/seto77/ReciPro/issues/9)." +
        "\r\n ver4.812 (2021/08/17)  Changed GUI. Fixed minor bugs." +
        "\r\n ver4.811 (2021/08/10)  Fixed minor bugs on HRTEM simulation (see https://github.com/seto77/ReciPro/issues/7)." +
        "\r\n ver4.810 (2021/08/07)  Fixed minor bugs." +
        "\r\n ver4.809 (2021/07/16)  Fixed minor bugs. Renewed AMCSD database, and improved loading speed of the database." +
        "\r\n ver4.808 (2021/07/08)  Fixed a minor bug about a compile option for native (c++) codes." +
        "\r\n ver4.807 (2021/07/06)  Fixed minor bugs. Improved a rendering speed of 'Structure Viewer'." +
        "\r\n ver4.806 (2021/05/25)  Fixed distribution failure of language resource files." +
        "\r\n ver4.802 (2021/05/24)  Target framework has been changed to .Net Desktop Runtime 5.0." +
        "\r\n ver4.800 (2021/05/20)  Fixed bugs on native (c++) codes. Changed CBED interface." +
        "\r\n ver4.799 (2021/05/10)  Fixed bugs on native (c++) codes." +
        "\r\n ver4.798 (2021/05/03)  Fixed bugs on the 'Diffraction simulator'." +
        "\r\n ver4.797 (2021/03/24)  Fixed a bug on the 'Database' function." +
        "\r\n ver4.795 (2021/03/09)  Fixed a bug on the CBED calculation code." +
        "\r\n ver4.794 (2021/03/08)  Added new algorithm for CBED calculation (matrix exponential method) " +
        "\r\n ver4.793 (2021/02/26)  Fixed bugs in 'Diffraction simulator'." +
        "\r\n ver4.792 (2020/12/28)  Fixed a bug on 'Parallels Desktop' for Mac (OpenGL drawing problem)." +
        "\r\n ver4.791 (2020/11/06)  Fixed a bug in Kikuchi line drawing. Improved speed of 'Structure Viewer' drawing." +
        "\r\n ver4.790 (2020/11/02)  Improved: GUI of 'Diffraction Simulator'." +
        "\r\n ver4.789 (2020/10/26)  Improved: Speed up drawing of 'Diffraction Simulator'." +
        "\r\n ver4.788 (2020/10/20)  Fixed a bug when calculating electron diffraction for crystals in AMCSD." +
        "\r\n ver4.787 (2020/10/19)  Fixed bugs in 'Powder Diffraction'." +
        "\r\n ver4.786 (2020/10/10)  Fixed bugs in 'Crystal Database' and improved the ’Find spots' function in 'Spot ID'." +
        "\r\n ver4.785 (2020/10/06)  Fixed a problem on OpenGL with Radeon Vega graphics." +
        "\r\n ver4.784 (2020/10/01)  Updated the manuals (both English and Japanese)." +
        "\r\n ver4.783 (2020/09/08)  Fixed a bug on GUI." +
        "\r\n ver4.782 (2020/08/19)  Fixed a bug on OpenGL." +
        "\r\n ver4.781 (2020/08/19)  Loosen the restrictions on OpenGL requirements. (OpenGL 1.3 or higher)" +
        "\r\n ver4.780 (2020/08/18)  Fixed a bug when exporting face-centered symmetry to CIF format. " +
        "\r\n ver4.779 (2020/07/08)  Added a crystal database function, which manages 20698 crystals from AMCSD database. Fixed a bug on a dll file." +
        "\r\n ver4.778 (2020/06/07)  Fixed a bug on importing CIF file." +
        "\r\n ver4.777 (2020/06/06)  Improved GUI of the main window and 'structure viewer'." +
        "\r\n ver4.776 (2020/05/30)  Improved: Speed up rendering of 'Structure viewer'." +
        "\r\n ver4.775 (2020/05/19)  Improved: Rendering of text label in OpenGL windows. Fixed: Stereonet drawing." +
        "\r\n ver4.774 (2020/05/15)  Fixed bugs for Wyckoff position discriminator for trigonal and hexagonal symmetries." +
        "\r\n ver4.773 (2020/05/12)  Improved importing CIF file." +
        "\r\n ver4.772 (2020/05/12)  Changed: Open GL 1.5 (or higher) is required for 'Structure Viewer'." +
        "\r\n ver4.771 (2020/05/10)  Changed: Open GL 3.3 (or higher) is required for 'Structure Viewer'." +
        "\r\n ver4.770 (2020/05/09)  Improved rendering quality of 'Structure Viewer'." +
        "\r\n ver4.769 (2020/05/06)  Improved GUI on 'Structure Viewer'." +
        "\r\n ver4.768 (2020/05/06)  Improved GUI on 'Structure Viewer'." +
        "\r\n ver4.767 (2020/05/05)  Improved rendering speed of 'Structure Viewer' and fixed some bugs." +
        "\r\n ver4.766 (2020/05/02)  Improved GUIs on 'Structure Viewer' and fixed bugs on 'Spot ID'." +
        "\r\n ver4.765 (2020/04/26)  Improved 'Rotation geometry' and fixed 'Stereonet'." +
        "\r\n ver4.764 (2020/04/12)  Improved GUI, and fixed minor bugs." +
        "\r\n ver4.763 (2020/03/31)  Minor bugs fixed." +
        "\r\n ver4.762 (2020/03/19)  Minor bugs fixed." +
        "\r\n ver4.761 (2020/03/14)  Minor bugs fixed." +
        "\r\n ver4.760 (2020/03/03)  Minor bugs fixed." +
        "\r\n ver4.756 (2020/03/02)  Minor bugs fixed." +
        "\r\n ver4.755 (2020/03/01)  Changed: Distribution site is changed to GitHub." +
        "\r\n ver4.747 (2020/02/29)  Improved: Diffraction simulator." +
        "\r\n ver4.746 (2020/02/28)  Improved: Diffraction simulator." +
        "\r\n ver4.745 (2020/02/16)  Fixed a minor bug of Diffraction simulator." +
        "\r\n ver4.744 (2020/02/05)  Improved interfaces of Diffraction simulator." +
        "\r\n ver4.743 (2020/02/02)  Improved interfaces of Diffraction simulator." +
        "\r\n ver4.742 (2020/01/06)  A minor improvement on SpotID. " +
        "\r\n ver4.741 (2019/12/12)  Fixed a minor bug on SpotID. " +
        "\r\n ver4.740 (2019/12/07)  Fixed a minor bug on TDS calculation. " +
        "\r\n ver4.739 (2019/10/24)  Fixed a minor bug on 'Diffraction Simulator'. " +
        "\r\n ver4.733 (2019/10/17)  Fixed a minor bug on 'Diffraction Simulator'. " +
        "\r\n ver4.731 (2019/09/24)  Fixed minor bugs on HRTEM image simulation and Spot ID. " +
        "\r\n ver4.729 (2019/09/16)  Improved interfaces of HRTEM image simulation. " +
        "\r\n ver4.728 (2019/09/15)  Improved interfaces of HRTEM image simulation. " +
        "\r\n ver4.725 (2019/09/11)  Improved calculation speed of HRTEM image simulation. " +
        "\r\n ver4.720 (2019/09/09)  Improved calculation speed of HRTEM image simulation. " +
        "\r\n ver4.718 (2019/09/08)  Fixed minor bugs on HRTEM image simulation. " +
        "\r\n ver4.715 (2019/09/08)  Fixed minor bugs on HRTEM image simulation. " +
        "\r\n ver4.714 (2019/09/07)  Improved calculation speed of HRTEM image simulation. " +
        "\r\n ver4.713 (2019/09/06)  Fixed minor bugs on HRTEM image simulation. " +
        "\r\n ver4.711 (2019/09/04)  Improved: HRTEM image simulation. Transmission cross coefficient model is added." +
        "\r\n ver4.704 (2019/09/03)  Improved: HRTEM image simulation. Through-focus/defocus mode is now available." +
        "\r\n ver4.703 (2019/08/26)  Added: HRTEM image simulation is now available. Many thanks to Dr. Ohtsuka." +
        "\r\n ver4.694 (2019/08/18)  Fixed minor bugs on 'Diffraction Simulator'. Changed .Net framework version to 4.8" +
        "\r\n ver4.693 (2019/08/06)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.692 (2019/08/05)  Improved function on 'Spot ID'" +
        "\r\n ver4.687 (2019/08/02)  Improved calculation speed for the PED simulation" +
        "\r\n ver4.686 (2019/07/24)  Fixed minor bugs in PED simulation" +
        "\r\n ver4.683 (2019/07/20)  Added a function: In 'Diffraction Simulator', precession electron diffraction (PED) mode is now available." +
        "\r\n ver4.682 (2019/07/18)  Fixed a minor bug (eigen solver did not properly work)." +
        "\r\n ver4.681 (2019/07/08)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.680 (2019/07/06)  Added 'Rotation Geometry' form." +
        "\r\n ver4.670 (2019/06/12)  Improved functions on 'Spot ID'." +
        "\r\n ver4.669 (2019/05/17)  Fixed minor bugs." +
        "\r\n ver4.668 (2019/04/25)  Fixed minor bugs." +
        "\r\n ver4.667 (2019/04/21)  Fixed minor bugs." +
        "\r\n ver4.664 (2019/04/19)  Fixed minor bugs." +
        "\r\n ver4.663 (2019/04/16)  Fixed minor bugs." +
        "\r\n ver4.662 (2019/04/12)  Fixed minor bugs." +
        "\r\n ver4.661 (2019/04/11)  Fixed minor bugs." +
        "\r\n ver4.660 (2019/04/10)  Changed the installer. ClickOnce version will not be maintained in the future." +
        "\r\n ver4.654 (2019/04/09)  Improved the update function for zip version." +
        "\r\n ver4.653 (2019/04/08)  Fixed minor bugs." +
        "\r\n ver4.652 (2019/04/04)  Fixed minor bugs." +
        "\r\n ver4.651 (2019/03/27)  Corrected typos of Wyckoff positions and site symmetries in some space groups." +
        "\r\n ver4.650 (2019/03/25)  Minor bugs fixed." +
        "\r\n ver4.649 (2019/03/18)  Minor bugs fixed & Improved calculation speed of dynamic diffraction intensity." +
        "\r\n ver4.648 (2019/03/11)  Fixed minor bugs and improved a calculation speed on 'Spot ID'" +
        "\r\n ver4.647 (2019/03/10)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.646 (2019/03/08)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.645 (2019/03/07)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.643 (2019/03/06)  Fixed minor bugs on 'Spot ID'" +
        "\r\n ver4.642 (2019/03/05)  Improved calculation speed of 'Spot ID'" +
        "\r\n ver4.641 (2019/03/04)  Improved calculation speed of 'Spot ID'" +
        "\r\n ver4.64 (2019/03/03)  Changed Visual Studio version to 2019." +
        "\r\n ver4.636 (2019/03/01)  Improved some functions in 'Spot ID'." +
        "\r\n ver4.635 (2019/02/28)  Improved some functions in 'Spot ID'." +
        "\r\n ver4.634 (2019/02/27)  Improved some functions in 'Spot ID'." +
        "\r\n ver4.633 (2019/02/26)  Improved some functions in 'Spot ID'." +
        "\r\n ver4.632 (2019/02/22)  Improved some functions in 'Spot ID'." +
        "\r\n ver4.631 (2019/02/21)  Fixed minor bugs. (copy functions in 'Structure Viewer' and 'Spot ID')" +
        "\r\n ver4.630 (2019/02/20)  Fixed a minor bug. Changed .Net framework version to 4.7.2." +
        "\r\n ver4.629 (2019/02/20)  Added a function: OpenGL can be manually disabled by pressing 'CTRL' key on startup." +
        "\r\n ver4.628 (2019/02/19)  Fixed a bug of calculations of anisotropic Debye-Waller effects." +
        "\r\n ver4.627 (2019/02/17)  Minor bug fixed." +
        "\r\n ver4.625 (2019/02/13)  Fixed minor bugs." +
        "\r\n ver4.624 (2019/02/09)  Added: Check routine of OpenGL version." +
        "\r\n ver4.622 (2019/02/06)  Minor improvements." +
        "\r\n ver4.621 (2019/02/05)  Minor bug on the 'Spot ID' function fixed." +
        "\r\n ver4.620 (2019/02/05)  Minor bug on the 'Spot ID' function fixed." +
        "\r\n ver4.619 (2019/02/03)  Minor bug (in Bethe method) fixed." +
        "\r\n ver4.618 (2019/01/28)  Minor bug fixed." +
        "\r\n ver4.617 (2019/01/26)  Minor bug fixed." +
        "\r\n ver4.616 (2019/01/25)  Minor bug fixed." +
        "\r\n ver4.615 (2019/01/22)  Improved: A simulated CBED pattern can be saved as Tiff (32-bit float) format." +
        "\r\n ver4.614 (2019/01/22)  Improved: Detailed results of the Bethe method calculation can be displayed." +
        "\r\n ver4.613 (2019/01/19)  Minor improvements on dynamic compression mode." +
        "\r\n ver4.612 (2019/01/11)  Minor improvements on dynamic compression mode." +
        "\r\n ver4.611 (2019/01/08)  Fixed a minor bug on a TDS calculation." +
        "\r\n ver4.61 (2019/01/05)  Improved a dynamic simulation of electron diffraction. A TDS (thermal diffuse scattering) effect is now calculated properly" +
        "\r\n ver4.602 (2018/12/23)  Improved 'Structure viewer'." +
        "\r\n ver4.601 (2018/12/20)  Improved 'Structure viewer'." +
        "\r\n ver4.6  (2018/12/17)  Replaced OpenGL libraries. From this version, Open GL 4.3 (or higher) is required." +
        "\r\n ver4.515 (2018/11/20)  Modified some inconsistencies." +
        "\r\n ver4.514 (2018/10/25)  Minor bug fixed." +
        "\r\n ver4.513 (2018/10/22)  Improved calculation speed for CBED." +
        "\r\n ver4.512 (2018/10/19)  Added a solver library for CBED calculation." +
        "\r\n ver4.511 (2018/10/18)  Minor improvements to CBED calculation." +
        "\r\n ver4.51 (2018/10/16)  Minor improvements to CBED calculation." +
        "\r\n ver4.50 (2018/10/16)  Added a dynamic simulation mode (CBED pattern) by the Bethe method (beta). Many thanks to Dr. Ohtsuka & Dr. Igami!" +
        "\r\n ver4.42 (2018/10/11)  Minor improvements." +
        "\r\n ver4.41 (2018/10/05)  Fixed minor bugs about the Bethe method." +
        "\r\n ver4.40 (2018/09/23)  Added a dynamic simulation mode (SAED pattern) by the Bethe method (beta)." +
        "\r\n ver4.372 (2018/09/10)  Minor bug fixed." +
        "\r\n ver4.371 (2018/08/27)  Fixed bugs on 'Single Crystal Diffraction' form. (thx Dr.Sakamoto)" +
        "\r\n ver4.362 (2018/03/30)  Minor improvements." +
        "\r\n ver4.361 (2018/03/23)  Minor improvements." +
        "\r\n ver4.36 (2018/03/19)  Improved: 'TEMID' is capable of selection of multiple crystals. (need Ctrl + Click)." +
        "\r\n ver4.35 (2018/03/01)  Improved an algorithm of 'Diffraction Simulator'." +
        "\r\n ver4.346 (2018/02/23)  Minor bug fixed." +
        "\r\n ver4.345 (2018/02/22)  Minor bug fixed." +
        "\r\n ver4.344 (2018/02/22)  Minor bug fixed." +
        "\r\n ver4.343 (2018/02/22)  Minor bug fixed." +
        "\r\n ver4.342 (2018/02/21)  Added some options on 'Diffraction Simulator' to enable copying the detector area." +
        "\r\n ver4.341 (2018/02/21)  Fixed a minor bug." +
        "\r\n ver4.34 (2018/02/20)  Improved. 'Diffraction Simulator' is now capable of selection of multiple crystals. (need Ctrl + Click)" +
        "\r\n ver4.334 (2018/02/19)  Fixed minor bugs." +
        "\r\n ver4.333 (2018/02/19)  Fixed minor bugs." +
        "\r\n ver4.332 (2018/02/13)  Fixed minor bugs." +
        "\r\n ver4.331 (2018/02/08)  Fixed minor bugs." +
        "\r\n ver4.33 (2018/02/07)  Improved: Rotation state is individually preserved for each crystal. " +
        "\r\n ver4.32 (2018/02/05)  Added: The nearest zone axis can be shown in the main form. " +
        "\r\n ver4.317 (2018/02/03)  Fixed minor bugs on 'Single crystal diffraction' form. " +
        "\r\n ver4.316 (2018/01/26)  Fixed minor bugs on 'Single crystal diffraction' form. " +
        "\r\n ver4.312 (2018/01/25)  Improved 'Single crystal diffraction' form. " +
        "\r\n ver4.311 (2018/01/20)  Improved the 'Overlap picture' function on 'Single crystal diffraction' form." +
        "\r\n ver4.31 (2018/01/19)  Changed graphics interface for 'Single crystal diffraction' form from OpenGL to GDI+, and then the metafile (vector object) of diffraction patterns can be exported to your clipboard. The 'Overlap picture' function is now under construction" +
        "\r\n ver4.30 (2017/12/24)  Changed graphics interface for 'Stereonet' form from OpenGL to GDI+, and then the metafile (vector object) of stereonet can be exported to your clipboard." +
        "\r\n ver4.29 (2017/09/01)  Added 'Point Spread' mode on 'Single Crystal Diffraction'." +
        "\r\n ver4.283 (2017/05/28)  Fixed a small bug on 'Strain control' function." +
        "\r\n ver4.282 (2017/05/26)  Added 'Strain control' function." +
        "\r\n ver4.281 (2017/04/26)  Improved SACLA simulation on 'Single Crystal Diffraction'." +
        "\r\n ver4.280 (2016/12/31)  Improved a compatibility for CIF format." +
        "\r\n ver4.279 (2016/12/18)  Fixed minor bugs." +
        "\r\n ver4.278 (2016/05/17)  Improved 'Powder Diffraction' and fixed minor bugs." +
        "\r\n ver4.277 (2016/01/14)  Changed .Net Framework version to 4.6." +
        "\r\n ver4.276 (2015/12/24)  Fixed a minor bug on initial loading." +
        "\r\n ver4.275 (2015/12/23)  Fixed a minor bug on initial loading." +
        "\r\n ver4.273 (2015/12/22)  Fixed a minor bug on initial loading." +
        "\r\n ver4.272 (2015/12/18)  Fixed a minor bug on input form for rhombohedral settings." +
        "\r\n ver4.271 (2015/12/11)  Fixed a minor bug on Wyckoff positions" +
        "\r\n ver4.270 (2015/09/25)  Fixed a minor bug on 'Structure Viewer'.(thx Dr. Fukui)" +
        "\r\n ver4.269 (2015/06/30)  Added: Back Laue camera simulation." +
        "\r\n ver4.268 (2015/05/13)  Fixed a minor bug on reading *.ipa files." +
        "\r\n ver4.267 (2015/03/25)  Fixed a minor bug on single diffraction simulation" +
        "\r\n ver4.266 (2015/03/18)  Fixed a bug on Debye-Waller factor calculations (thx Dr. Koga)" +
        "\r\n ver4.265 (2015/03/13)  Fixed a bug about the calculation of the Wyckoff position of P63/mmc. (thx Dr. Nagasako)" +
        "\r\n ver4.264 (2015/03/07)  Improved 'Spot ID' function." +
        "\r\n ver4.263 (2015/01/28)  Improved 'Spot ID' function." +
        "\r\n ver4.262 (2015/01/26)  Updated help files." +
        "\r\n ver4.261 (2015/01/24)  Improved: a support of DM4 file on 'Spot ID'." +
        "\r\n ver4.26 (2015/01/23)  Added a new function, 'Spot ID', where diffraction spots could be semi-automatically identified." +
        "\r\n ver4.252 (2014/11/11)  Fixed: minor bugs." +
        "\r\n ver4.251 (2014/11/10)  Fixed: minor bugs." +
        "\r\n ver4.25 (2014/11/06)  Added: SACLA EH5 optics for single crystal diffraction mode." +
        "\r\n ver4.242 (2014/10/27)  Fixed a bug on scattering factor information." +
        "\r\n ver4.241 (2014/10/21)  Fixed minor bugs on OpenGL calculations." +
        "\r\n ver4.24 (2014/07/14)  Improved 'Powder Diffraction'. (but not all functions are implemented yet)" +
        "\r\n ver4.234 (2013/12/17)  Improved language option" +
        "\r\n ver4.233 (2013/10/28)  Improved appearance for >100% DPI scaling" +
        "\r\n ver4.232 (2013/10/15)  Improved appearance for >100% DPI scaling" +
        "\r\n ver4.231 (2013/08/10)  Fixed minor bugs on OpenGL." +
        "\r\n ver4.23 (2013/03/28)  Improved structure viewer." +
        "\r\n ver4.221 (2013/02/26)  Changed address of help page." +
        "\r\n ver4.22 (2013/02/25)  Added: Update check function" +
        "\r\n ver4.21 (2013/02/21)  Added: CIF file export function" +
        "\r\n ver4.202 (2012/12/20)  Fixed a small bug." +
        "\r\n ver4.201 (2012/12/19)  Fixed a small bug." +
        "\r\n ver4.20 (2012/12/17)  Fixed OpenGL library." +
        "\r\n ver4.191 (2012/12/05)  Fixed minor bugs." +
        "\r\n ver4.19 (2012/08/11)  Improved: appearance in TEMID window." +
        "\r\n ver4.184 (2012/06/22)  Added: 'Reset registry keys' function was added in the 'Option' menu" +
        "\r\n ver4.183 (2012/06/03)  Bug Fix" +
        "\r\n ver4.182 (2012/06/01)  Bug Fix" +
        "\r\n ver4.181 (2012/05/31)  Bug Fix" +
        "\r\n ver4.18 (2012/05/23)  Improved: speed up of calculation of Debye ring simulation." +
        "\r\n ver4.17 (2011/12/28)  Improved: Space groups A1, B1, C1, and F1 were added." +
        "\r\n ver4.161 (2011/12/05)  Fixed: a small bug on Debye ring simulation was fixed." +
        "\r\n ver4.16 (2011/12/04)  Improved: speed up of calculation of Debye ring simulation." +
        "\r\n ver4.15 (2011/11/24)  Improved: Stricter polycrystalline diffraction pattern can be calculated considering beam convergence and monochromaticity." +
        "\r\n ver4.142 (2011/11/20)  Improved: Stereonet simulator can draw vectors of specified indices selected by users." +
        "\r\n ver4.141 (2011/11/07)  Fixed: PolycrystallineDiffractionSimulation" +
        "\r\n ver4.14 (2011/11/01)  Fixed the critical mistake on polycrystalline diffraction simulation: Intensity calculation was corrected." +
        "\r\n ver4.131 (2011/11/01)  Fixed: Y axis direction on polycrystalline diffraction simulation form was corrected." +
        "\r\n ver4.13 (2011/10/31)  Improved: Polycrystalline diffraction simulation; Fixed: File->Close function." +
        "\r\n ver4.12 (2011/10/31)  Improved: Polycrystalline diffraction simulation" +
        "\r\n ver4.113 (2011/10/30)  Fixed a bug: projection buttons on main form in Japanese mode" +
        "\r\n ver4.112 (2011/10/21)  Fixed a bug when sending crystal data." +
        "\r\n ver4.111 (2011/10/17)  Fixed problems on Single Crystal Diffraction form." +
        "\r\n ver4.11 (2011/10/12)  Fixed problems on import CIF format." +
        "\r\n ver4.10 (2011/10/12)  Added language option. English and Japanese are available." +
        "\r\n ver4.00 (2011/07/19)  同位体組成の入出力と中性子線回折の強度計算に対応しました。" +
        "\r\n ver3.922 (2011/07/05)  CrystalInformationがはみ出していたバグを修正" +
        "\r\n ver3.921 (2011/07/05)  昨日の変更を微修正。空間群情報(Symmetry info.)と構造因子(Scattering factor)を分けて表示するようにしました。" +
        "\r\n ver3.92 (2011/07/04)  メインツールバーに「Detailed Information」を付けました。空間群の情報や、構造因子を表示できます。" +
        "\r\n ver3.91 (2011/05/10)  TEMIDで、等価な軸の判定ミスがありました。修正。" +
        "\r\n ver3.90 (2011/04/21)  DiffractionSimulator周りを改良。なかなか完成とまではいきませんが、とりあえず。" +
        "\r\n ver3.811 (2011/02/29)  DiffractionSimulator周りを改良(中)。まだ途中ですが、要望があったので、とりあえず公開" +
        "\r\n ver3.81 (2010/11/18)  ヘルプページのリンク先を変更。内容は鋭意作成中です。" +
        "\r\n ver3.80 (2010/11/08)  初回起動時にバックグラウンドでネイティブコードを生成するように変更。二回目以降の起動が早くなります。" +
        "\r\n ver3.701 (2010/11/08)  三斜晶系の対称性のコーディングミスを修正" +
        "\r\n ver3.70 (2010/11/07)  起動を高速化。多分数倍は速くなったと思います。" +
        "\r\n ver3.62 (2010/07/21)  StereoNet投影でSchmidtネット(等積投影)に対応しました。" +
        "\r\n ver3.61 (2010/05/09)  開発環境をVS2010にしました。" +
        "\r\n ver3.60 (2010/01/07)  結晶がランダムに配向したときのデバイリングパターンを表示できるようにしました。" +
        "\r\n ver3.59 (2009/12/24)  原子位置の計算に一部ミスがありました（特に複合格子の対称性）ので修正" +
        "\r\n ver3.58 (2009/10/20)  アプリ間の結晶データ送信が正常に行えなかったバグを修正" +
        "\r\n ver3.57 (2009/09/26)  Diffraction Simulatorでプリセッションカメラ(ZOLZ)を表示できるようにしました。&& X線の強度計算に対応　" +
        "\r\n ver3.56 (2009/09/24)  Electron Diffractionで画像をオーバーラップして表示できるようにしました。" +
        "\r\n ver3.55 (2009/09/03)  64bit OSに対応しました。" +
        "\r\n ver3.54 (2009/06/01)  ステレオネット描画の部分で色を変更できないバグを修正" +
        "\r\n ver3.53 (2009/03/11)  回折スポットの励起誤差、結晶構造因子を表示できるようにしました。表示が込み合ってしまうので、選択表示できるように考え中です。" +
        "\r\n ver3.52 (2009/03/10)  CIFファイルの読み込みバグを修正" +
        "\r\n ver3.51 (2008/10/30)  'Apply to same elements'の機能にバグがあったので修正しました。" +
        "\r\n ver3.50 (2008/08/31)  画像保存にバグがありましたので修正しました。" +
        "\r\n ver3.49 (2008/08/27)  StructureViewerで、凡例や結晶軸の画像も保存できるようにしました。" +
        "\r\n ver3.48 (2008/08/27)  Irregularな空間群A-1,B-1,C-1,I-1,F-1に対応しました。& StructureViewerの画像が保存できなかったのを修正。" +
        "\r\n ver3.47 (2008/08/26)  StructureViewerで背景色、文字色を変更できるようにしました。& 前回終了時の色を読み込むようにしました。" +
        "\r\n ver3.46 (2008/08/20)  CIFファイルの読み込み不具合を修正しました。" +
        "\r\n ver3.45 (2008/07/10)  大円描画機能を追加（というか復活)" +
        "\r\n ver3.44 (2008/06/20)  作者異動に伴いメールアドレスなど変更" +
        "\r\n ver3.43 (2008/04/29)  初期結晶ファイル中のSiO2 (CaCl2構造)の格子定数が間違っていたのを修正しました。" +
        "\r\n ver3.42 (2008/04/22)  読み込む/書き込む結晶を選択することができるようにしました。" +
        "\r\n ver3.41 (2008/04/13)  Smapのoutデータが読めなくなっていたバグを修正" +
        "\r\n ver3.40 (2008/02/28)  Structure Viewerで原子の配位状況を表示するようにしました。" +
        "\r\n ver3.39 (2008/02/24)  電子線回折強度の計算速度を若干高速化" +
        "\r\n ver3.38 (2008/02/23)  電子線回折強度の運動学的理論計算に対応しました。計算速度はこれから向上させていきます。" +
        "\r\n ver3.37 (2008/02/12)  結晶ファイルのドラッグドロップ対応&外部連携強化&デザイン変更" +
        "\r\n ver3.36 (2008/02/07)  バグ修正&デザイン変更" +
        "\r\n ver3.35 (2008/01/29)  ワイコフ位置の計算部分のバグ修正(いつまで見つかるやら…)。" +
        "\r\n ver3.34 (2008/01/28)  ワイコフ位置の計算部分のバグ修正。" +
        "\r\n ver3.33 (2008/01/28)  FormElectron(電子回折)の初期表示時に解像度設定がおかしくなってしまうのを修正 (永田さん、ありがとうございます) " +
        "\r\n ver3.32 (2008/01/25)  起動時にヒントをだせるようにしました。" +
        "\r\n ver3.31 (2008/01/21)  配布元を変更しました" +
        "\r\n ver3.30 (2008/01/21)  TEMIDの結果をダブルクリックすると回転角に反映する機能を追加" +
        "\r\n ver3.29 (2008/01/18)  ボタンイメージを入れてみました。" +
        "\r\n ver3.28 (2008/01/16)  一部デザインがおかしかったのを変更" +
        "\r\n ver3.27 (2008/01/14)  デザインを変更" +
        "\r\n ver3.26 (2008/01/10)  原子が一個だった時、凡例がうまく表示できなかったバグを修正" +
        "\r\n ver3.26 (2008/01/08)  フォームの誤動作を修正" +
        "\r\n ver3.25 (2008/01/07)  内部形式を変更 + 格子定数、原子位置の誤差に対応" +
        "\r\n ver3.24 (2007/12/26)  StructureViewerで原子選択後右クリックで、原子の配位環境を表示できるようにした (ほかのところにも拡張予定)" +
        "\r\n ver3.23 (2007/12/26)  ElectronDiffractionで面間隔、逆格子原点からの距離を表示できるようにした" +
        "\r\n ver3.22 (2007/12/21)  StructureViewerで原子の凡例が表示できるようにしました。" +
        "\r\n ver3.21 (2007/11/12)  StructureViewerでBondの一部が表示されないことがあったバグを修正" +
        "\r\n ver3.20 (2007/11/12)  StructureViewerにアニメーション(自動回転)機能追加。" +
        "\r\n ver3.19 (2007/11/09)  メインウィンドウに結晶軸の方向を表示するようにしました。" +
        "\r\n ver3.18 (2007/11/07)  印刷機能を付けました。" +
        "\r\n ver3.17 (2007/11/07)  StructureViewerで単位格子の稜が一本表示されていなかったバグを修正。ToolTipを充実。" +
        "\r\n ver3.16 (2007/11/03)  Stereonet, ElectronDiffractionで画像を保存、コピー機能追加 & 。ElectronDiffractionで色を変更できないバグを修正" +
        "\r\n ver3.15 (2007/10/27)  共通フォーム&コントロールの部分を分離しDLL化した" +
        "\r\n ver3.14 (2007/10/26)  カメラ長が変更できなかったバグを修正" +
        "\r\n ver3.13 (2007/09/26)  SMAP(http://www.sci.hokudai.ac.jp/~hiro/)の構造解析データを直接読み込めるようにしました。" +
        "\r\n ver3.12 (2007/08/21)  Structure ViewerのLattice Plane表示がおかしいバグを修正 && 全体的に速度向上" +
        "\r\n ver3.11 (2007/08/21)  突如落ちるなどのバグをさらにさらに改善。今度こそ？" +
        "\r\n ver3.10 (2007/08/15)  下記のバグをさらに改善。文字描画が難しい・・・" +
        "\r\n ver3.09 (2007/08/14)  StereoNet, ElectronDiffractionがたまに止まってしまうバグを改善" +
        "\r\n ver3.08 (2007/08/08)  OpenGL関係でバグ修正" +
        "\r\n ver3.07 (2007/08/07)  StereoNet,ElectronDiffractionをOpenGL描画に変更しました。速くなりましたがまだバグがあるかも・・・" +
        "\r\n ver3.06 (2007/07/05)  結晶軸計算のバグを修正" +
        "\r\n ver3.05 (2007/07/05)  TEMID部分の機能を追加(対称性チェック、複数パターンからの抽出など)" +
        "\r\n ver3.04 (2007/06/22)  ホームページアドレスを変更" +
        "\r\n ver3.03 (2007/06/22)  選択している対称性に関する情報を表示できるようにしました。" +
        "\r\n ver3.02 (2007/06/21)  結晶データをPDIndexerと同一形式のxmlファイルでリスト化して読み込めるようにしました。" +
        "\r\n ver3.01 (2007/06/10)  Electron diffraction, TEMIDフォームを追加" +
        "\r\n ver3.00 (2007/05/30)  ベータ版作成。ver2.40から大幅に作り直す。未だ道の途中" +
        "\r\n ver2.40 (2004/05/13)  StereoNetに大円描画機能追加&&StereoNet,Geometricsにワイコフ位置情報を追加" +
        "\r\n ver2.31 (2003/11/12)  バグフィックス&&StereoNet, Diffractionの改良" +
        "\r\n ver2.30 (2003/11/12)  データベース機能を追加&&設定ファイルの形式変更&&StereoNet, Diffraction の画像出力機能追加" +
        "\r\n ver2.20 (2003/10/28)  菊池線表示機能追加&&一部デザイン変更" +
        "\r\n ver2.12 (2003/10/23)  バグフィックス" +
        "\r\n ver2.11 (2003/10/13)  一部のデザインを変更&&描画部の高速化とバグフィックス" +
        "\r\n ver2.10 (2003/10/04)  TemIDのデザイン(パターン入力部)を改良&&Helpファイルを充実" +
        "\r\n ver2.00 (2003/09/28)  開発環境を「.Net Framework」に変更&&画像解析機能追加&&" +
                                    "TemID解析結果をステレオネット、逆格子空間に反映する機能を追加" +
        "\r\n ver1.05 (2002/05/01)  Tilt,Azimuth,Rotationの説明ダイアログ追加&&Ewald球の半径の調節スライドバーを追加&&" +
                                    "逆格子点表示をスピードアップ&&バグフィックス" +
        "\r\n ver1.04 (2002/04/22)  逆空間を表示する機能を追加&&バグフィックス" +
        "\r\n ver1.03 (2002/03/30)  ステレオネットの拡大縮小機能を追加&&空間群の間違いを訂正&&バグフィックス" +
        "\r\n ver1.02 (2002/03/28)  ステレオネットの機能を追加&&バグフィックス" +
        "\r\n ver1.01 (2002/03/14)  空間群の間違いを訂正&PHOTO間のリンクボタン追加&3点の回折斑点から解析するモード追加" +
        "\r\n ver1.00 (2002/03/03)  暫定動作バージョンを作成"
        ;

    //public static string VersionAndDate => History[10..][..20]; //260805Cl 変更前: 版番と括弧の間にスペースが無い前提の20文字固定長
    public static string VersionAndDate => History[10..(History.IndexOf(')') + 1)]; //260805Cl 先頭エントリ「ver4.946 (2026/08/05)」を ')' までで取り出す (長さ非依存)
    //public static double VersionValue => Convert.ToDouble(VersionAndDate[3..^12]); //260715Ch 変更前: 実行環境の小数点記号に依存する
    //public static double VersionValue => double.Parse(VersionAndDate[3..^12], System.Globalization.CultureInfo.InvariantCulture); //260715Ch バージョン表記は常にドット区切りとして解析する //260805Cl 変更前: 末尾からの固定オフセットがスペース挿入で1ずれる
    public static double VersionValue => double.Parse(VersionAndDate[3..VersionAndDate.IndexOf('(')], System.Globalization.CultureInfo.InvariantCulture); //260805Cl 「ver」直後から '(' 手前までを解析 (末尾スペースは double.Parse が許容)

    /// <summary>はじめに</summary>
    public const string Introduction =
        "Introduction:"
        + "\r\nThe software “ReciPro” supports many crystallographic calculations, simulation of/indexing diffraction patterns, and so on."
        + "\r\n - ReciPro provides many crystallographic calculations for 530 (Hall symbol) space groups."
        + "\r\n - ReciPro includes many atomic properties."
        + "\r\n - ReciPro can simulate diffraction patterns for various optics."
        + "\r\n - ReciPro draws crystal structure using OpenGL4"
        + "\r\n - ReciPro plots planes and axes to stereonet."
        + "\r\n - ReciPro identifies diffraction spots in the observed image."
        ;

    /// <summary>謝辞</summary>
    public const string Acknowledge =
        "Acknowledgement:"
        + "\r\n　Thanks to Daisuke Hamane (Tokyo Univ.),  Akira Miyake (Kyoto Univ.)"
        + "Shoichi Toh (Kyushu Univ.), and many other contributors"
        ;

    /// <summary>使い方</summary>
    public const string Manual =
        "Manual:"
        + "\r\n　See \"Help\" => \"Help\""
        ;

    /// <summary>著作権</summary>
    public const string CopyRight =
        "Copyrights:"
        + "\r\n　Dr. Y. Seto holds the copyrights of ReciPro."
        ;

    /// <summary>使用条件</summary>
    public const string Condition =
        "License:"
        + "\r\n ReciPro is free-of-charge software for academic, scientific, and educational users."
        + "\r\n The people or companies engaged in commercial enterprise may also use ReciPro for their business."
        + "\r\n The use of ReciPro is limited to non-military and non-illegal purposes."
        ;


    /// <summary>免責事項</summary>
    public const string Exemption =
        "Disclaimer:"
        + "\r\n ReciPro is provided by the author \"as is\" and \"with all faults.\" "
        + "\r\n The author makes no warranties of any kind concerning the safety, lack of viruses, inaccuracies, or other harmful components of ReciPro."
        + "\r\n The author will not be liable for any damages you may suffer in connection with using ReciPro."
        ;

    /// <summary>連絡先</summary>
    public const string Adress =
        "Contact:"
        + "\r\n If you find any problems with ReciPro, feel free to contact me by following e-mail;"
        + "\r\n mail: seto.y@omu.ac.jp"
        + "\r\n Home Page: https://yseto.net/"
        ;

    static public string[] Hint = new string[]{
         //   "キーボードショートカット\r\n   Ctrl + Shift + V : Structure Viewer\r\n   Ctrl + Shift + S : Sereonet\r\n"+
         //   "   Ctrl + Shift + D : Electron Diffraction\r\n   Ctrl + Shift + T : TEM ID\r\n   Ctrl + Shift + 矢印キー : 回転操作",
         //   "Ctrlをすばやく2回押すと簡易関数電卓が立ち上がります。",
         //   "'Crystal Information'部分にCIF形式およびAMC形式のファイルをドラッグドロップすると、結晶構造を読み込むことができます。('Add'をするとリストに加えることができます。)",
         //   "Crystal List(xml形式)は拙作ソフトReciProと同形式です。互いに編集したファイルを読み書きすることができます。",
         //   "拙作ソフト'CSManager'で結晶を選択すると、クリップボード経由で'Crystal Information'部分に結晶が読み込まれます。('Add'をするとリストに加えることができます。)",
         //   "Structure Viewerでは結晶構造を描くほかに、単位格子や結晶面の描画を行うことができます。",
         //   "TEM IDでの検索された晶帯軸を含む行をダブルクリックすると、その晶帯軸が入射方向に設定されます。",
         //   "回転の具合がおかしいな？と思ったらメインウィンドウで'Reset Rotation'してください。",
         //   "'Stereonet'では画面をダブルクリックすると軸・面を変更できます",
         //   "'Electron Diffraction'で'Kinematical Simulation'をチェックすると運動学的回折理論による回折強度を計算します。回折強度は回折斑点の大きさに比例しています。"
        };




}
