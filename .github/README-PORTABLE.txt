ReciPro portable ZIP package (260602Cl)
=======================================

The MSI installer is the recommended installation method for ReciPro.
This portable ZIP package is provided as an alternative for managed Windows
PCs where MSI installation, administrator approval, or separate .NET Desktop
Runtime installation is difficult. In this document, "portable" means
"no installer required"; ReciPro still uses the current user's AppData
folder for settings and copied default data. (260602Cl)

How to run
----------

1. Extract the ZIP file to a user-writable folder.
   Example: Documents\ReciPro or Desktop\ReciPro

2. Run ReciPro.exe from the extracted ReciPro folder.

3. Do not run ReciPro.exe directly from inside the ZIP viewer.
   Extract the full folder first so that the native compute libraries
   (Crystallography.Native*.dll), the crystal database (AMCSD.cdb4),
   and the other data files remain next to ReciPro.exe.

Runtime
-------

This portable package is self-contained for Windows x64. A separate .NET
Desktop Runtime 11 installation is not required: the .NET runtime and most
libraries are embedded inside ReciPro.exe (single-file publish), which is
why the folder contains only a handful of files. When Microsoft releases
.NET runtime security updates, this package should be rebuilt and
redistributed so that the embedded runtime is also updated. (260602Cl/260611Cl)

The first launch may take somewhat longer than usual: embedded native
components are unpacked to a per-user cache folder once, and antivirus
software may scan the large executable on first run.

The bundled native libraries ship in three flavors (generic / AVX2 / AVX512);
ReciPro automatically selects the fastest one supported by your CPU at
startup. Structure Viewer and related 3D views require OpenGL provided by
your graphics driver; ReciPro still starts and runs the other functions even
when OpenGL initialization fails.

On Windows on ARM devices this x64 package runs under the built-in x64
emulation; an experimental native ARM64 portable package
(ReciPro-v.*_arm64.zip) is also available on the
GitHub Releases page. (260612Cl)

Notes for managed PCs
---------------------

- Administrator privileges are not required by ReciPro itself.
- ReciPro stores user settings and copied default data under the current
  user's application data folder.
- ReciPro may also store per-user options under HKCU
  (HKEY_CURRENT_USER\Software\Crystallography\ReciPro).
- Help > Check for updates checks for a newer version. If one is available,
  choose Yes to open the latest release page. Download and extract the
  portable ZIP for your processor. Keep README-PORTABLE.txt beside ReciPro.exe.
- If you move ReciPro.exe after registering it with an AI assistant, quit the
  assistant, open Options > AI integration (MCP)… and press Update, then start
  the assistant again. Check the working directory and whether the server is
  enabled in the client.
- Windows Defender SmartScreen or institutional security software may still
  warn about newly downloaded software. Download ReciPro
  only from the official GitHub Releases page:
  https://github.com/seto77/ReciPro/releases/latest
