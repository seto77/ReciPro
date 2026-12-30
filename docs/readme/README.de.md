# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/de/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | **Deutsch** | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**Kostenlose, quelloffene Windows-Software für Kristallographie und Elektronenmikroskopie.**

Wählen Sie einen Kristall und drehen Sie ihn mit der Maus: 3D-Struktur, Stereonetz und Beugungsbild folgen in Echtzeit. Für denselben Kristall simuliert ReciPro SAED, CBED, HRTEM, STEM, STEM-EDX und EBSD nach der dynamischen Theorie (Bloch-Wellen-Methode). Auch Ihre experimentellen SAED- und EBSD-Bilder lassen sich indizieren.

### [⬇ Download](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Handbuch](https://seto77.github.io/ReciPro/de/) &nbsp;·&nbsp; [🆕 Versionshinweise](https://seto77.github.io/ReciPro/de/release-notes/) &nbsp;·&nbsp; [📝 Zitieren](#zitieren)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="3D-Struktur">](https://seto77.github.io/ReciPro/de/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + Kikuchi-Bänder">](https://seto77.github.io/ReciPro/de/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/de/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **3D-Struktur**<br>Spinell | **SAED + Kikuchi-Bänder**<br>Spinell [111] | **CBED**<br>Silizium [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX-Karte">](https://seto77.github.io/ReciPro/de/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/de/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Raumgruppendiagramme">](https://seto77.github.io/ReciPro/de/2-symmetry-information/) |
| **STEM-EDX-Karte**<br>Al-K, Spinell [110] | **EBSD**<br>Spinell, 20 kV | **Raumgruppendiagramme**<br>*P*4₂/*mnm* |

## Neu im Jahr 2026

* **ReciPro über einen KI-Assistenten nutzen** (Vorschau). Registrieren Sie ReciPro bei Claude, ChatGPT (Codex) oder Google Antigravity und fragen Sie in normaler Sprache: *„Berechne das dynamische SAED-Bild von Quarz entlang [0001] bei 200 kV für Dicken von 10 bis 200 nm.“* Die Berechnung läuft auf Ihrem PC. [Einrichtung](https://seto77.github.io/ReciPro/de/20-macro/4-ai-mcp/)
* **Eigene EBSD-Bilder indizieren.** Laden Sie ein experimentelles Bild, suchen Sie die Orientierung, kalibrieren Sie die Detektorgeometrie automatisch und vergleichen Sie das Bild mit einer dynamischen Simulation. [EBSD](https://seto77.github.io/ReciPro/de/12-ebsd-simulation/)
* **STEM-EDX-Elementkarten** für die K-, L- und M-Schalen, berechnet zusammen mit dem STEM-Bild. Entlang niedrig indizierter Zonenachsen kommt eine neue STEM-Methode (*Gemeinsame Matrix*) ohne Interpolation zwischen den Einfallsrichtungen aus. [STEM](https://seto77.github.io/ReciPro/de/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (Vorschau). Berechnen Sie, wie sich die Röntgenausbeute der einzelnen Atomplätze mit der Kristallkippung ändert, um herauszufinden, welchen Platz ein Dotierungsatom besetzt. [ALCHEMI](https://seto77.github.io/ReciPro/de/7-diffraction-simulator/4-alchemi-simulation/)
* **Raumgruppendiagramme und Gruppe-Untergruppe-Beziehungen.** Zeichnen Sie Symmetrieelemente wie in den *International Tables* Vol. A oder direkt in die 3D-Struktur, und verfolgen Sie Unter- und Obergruppen in Bärnighausen-Stammbäumen. [Symmetrie](https://seto77.github.io/ReciPro/de/2-symmetry-information/)
* **Einfachere Bedienung, bessere Ausgabe.** 11 Sprachen, dunkles Design, native Pakete für Windows on Arm, Abbildungen als SVG und PDF, 3D-Modelle als 3MF, STL und GLB.

Alle Änderungen finden Sie in den [Versionshinweisen](https://seto77.github.io/ReciPro/de/release-notes/).

## Was Sie mit ReciPro tun können

| Ziel | Funktionen von ReciPro |
|---|---|
| **Einen Kristall finden** | Mehr als 21.000 Strukturen (AMCSD) sind enthalten und offline durchsuchbar; rund 535.000 weitere (COD) als optionaler Download; Import von CIF und AMC. [Kristalldatenbank](https://seto77.github.io/ReciPro/de/1-crystal-database/) |
| **Eine Struktur betrachten** | Atome, Bindungen, Polyeder, Netzebenen, Kristallformen und Symmetrieelemente in 3D; Rotationsvideos. [Strukturansicht](https://seto77.github.io/ReciPro/de/5-structure-viewer/) |
| **Mit Symmetrie arbeiten** | Alle 230 Raumgruppen in 530 Aufstellungen: Wyckoff-Positionen, Auslöschungsregeln, Umrechnung zwischen Aufstellungen, Unter- und Obergruppen. [Symmetrie](https://seto77.github.io/ReciPro/de/2-symmetry-information/) |
| **Richtungen und Ebenen darstellen** | Wulffsches und Schmidtsches Netz mit Großkreisen, Ausgabe als Vektorgrafik. [Stereonetz](https://seto77.github.io/ReciPro/de/6-stereonet/) |
| **Beugung simulieren** | Elektronen: SAED, Präzession (PED), CBED, LACBED, Kikuchi-Bänder. Röntgen und Neutronen: Einkristallbilder und Debye-Ringe; Röntgen-Präzessionskamera und Rückstrahl-Laue. [Beugungssimulator](https://seto77.github.io/ReciPro/de/7-diffraction-simulator/) |
| **TEM- und STEM-Bilder simulieren** | HRTEM mit linearer oder nichtlinearer (TCC) Abbildung; BF-, ABF-, LAADF- und HAADF-STEM; STEM-EDX; Dicken- und Defokusserien. [HRTEM](https://seto77.github.io/ReciPro/de/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/de/9-hrtem-stem-simulator/2-stem-simulation/) |
| **REM-Signale simulieren** | EBSD-Bilder, gewichtet mit Monte-Carlo-Verteilungen der rückgestreuten Elektronen; Elektronenbahnen. [EBSD](https://seto77.github.io/ReciPro/de/12-ebsd-simulation/), [Elektronenbahnen](https://seto77.github.io/ReciPro/de/8-electron-trajectory/) |
| **Experimentelle Bilder indizieren** | SAED-Bilder (TIFF, DM3/DM4 und weitere) mit automatischer Erkennung und Anpassung der Reflexe; EBSD-Bilder per Radon- oder Dictionary-Suche. [Spot ID](https://seto77.github.io/ReciPro/de/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/de/12-ebsd-simulation/) |
| **Eine Kippung planen** | Winkel für Goniometer und Doppelkipphalter, mit denen eine Zonenachse parallel zum Strahl steht. [Rotationsgeometrie](https://seto77.github.io/ReciPro/de/4-rotation-geometry/) |
| **Streudaten nachschlagen** | Streufaktoren, Absorption, Fluoreszenz und Bremsvermögen für Röntgenstrahlen, Elektronen und Neutronen. [Strahl-Wechselwirkung](https://seto77.github.io/ReciPro/de/3-beam-interaction/) |
| **Automatisieren** | Makros in Python-Syntax, ausgeführt im Editor, über die Befehlszeile oder aus einem anderen Programm. [Makro](https://seto77.github.io/ReciPro/de/20-macro/) |

Neu bei ReciPro? Beginnen Sie mit dem [Handbuch](https://seto77.github.io/ReciPro/de/). Die Gleichungen hinter den Simulationen stehen im [Anhang zur Bloch-Wellen-Methode](https://seto77.github.io/ReciPro/de/appendix/a3-bloch-wave/). ReciPro verwendet ein rechtshändiges [Koordinatensystem](https://seto77.github.io/ReciPro/de/appendix/a1-coordinate-system/1-orientation/), das mit der EBSD-Software von Thermo Fisher Scientific kompatibel ist.

## Installation

| Paket | Für | Voraussetzung |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | Die meisten Anwender | Windows und [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portabel) | PCs, auf denen Sie nichts installieren dürfen: entpacken und starten | Nur Windows |
| [**arm64**: MSI und ZIP](https://github.com/seto77/ReciPro/releases/latest) (experimentell) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: nur Windows |

* **Windows zeigt eine Warnung?** SmartScreen oder Smart App Control warnt mitunter vor Software, die erst wenige heruntergeladen haben. Laden Sie ReciPro nur von der [offiziellen Releases-Seite](https://github.com/seto77/ReciPro/releases/latest) herunter. Die x64-Versionen sind digital signiert; wie Sie die Signatur prüfen, steht in der [Codesignatur-Richtlinie](../../CODE_SIGNING.md).
* **macOS** wird nicht offiziell unterstützt. Das portable x64-ZIP läuft Berichten zufolge mit Wine auf Apple Silicon. Siehe die [Anleitung](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) von Ryo Fukushima (JAMSTEC) und die [Fehlerbehebung](https://seto77.github.io/ReciPro/de/troubleshooting/).

## Codesignatur-Richtlinie

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Kostenlose Codesignatur unter Windows bereitgestellt von [SignPath.io](https://about.signpath.io/), Zertifikat von der [SignPath Foundation](https://signpath.org/).

Seit v.4.942 werden die Release-Artefakte (der Installer *ReciPro-setup.msi* und die portable *ReciPro.exe*) im Rahmen der automatisierten Release-Pipeline mit Windows Authenticode signiert; jede Signaturanforderung wird vor der Veröffentlichung vom Maintainer geprüft und manuell freigegeben. Die vollständige Richtlinie — einschließlich Signaturumfang, Überprüfung eines Installers und Meldung verdächtiger Artefakte — finden Sie in [CODE_SIGNING.md](../../CODE_SIGNING.md).

## Zitieren

Wenn Sie ReciPro in Ihrer Forschung verwenden, zitieren Sie bitte:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Wenn Sie Ergebnisse aus STEM-EDX oder ALCHEMI verwenden, zitieren Sie bitte auch den Ionisationsdatensatz ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). Über **Cite this repository** in der Seitenleiste erhalten Sie die Angaben zum Artikel in BibTeX und APA.

ReciPro wird seit 2002 entwickelt und ist seit 2020 auf GitHub verfügbar. Die Software wurde mehr als 37.000-mal heruntergeladen, der Artikel mehr als 200-mal zitiert (Dimensions, Dezember 2026).

## Datenschutz

ReciPro läuft auf Ihrem PC. Es enthält keine Telemetrie und lädt keine Ihrer Daten hoch. Eine Internetverbindung stellt es nur her, wenn Sie nach Updates suchen oder die COD-Datenbank laden; diese wird heruntergeladen, wenn sie fehlt oder sich geändert hat.

Die KI-Anbindung ist inaktiv, bis Sie sie registrieren. Wenn Sie sie nutzen, werden Ihr Chat und die Ergebnisse von ReciPro in der Regel an den Anbieter des KI-Assistenten gesendet. Standardmäßig gibt ReciPro bei eigenen CIF-Dateien weder Atomkoordinaten noch daraus berechnete Abbildungen oder Intensitäten zurück. [Einzelheiten](https://seto77.github.io/ReciPro/de/20-macro/4-ai-mcp/#own-crystals)

## Autoren, Lizenz und Datenquellen

* Entwickelt von [Yusuke Seto](https://yseto.net/en/home-e) und [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Fragen und Fehlermeldungen sind unter [Issues](https://github.com/seto77/ReciPro/issues) willkommen.
* ReciPro steht unter der [MIT-Lizenz](../../LICENSE.md).
* Die Ionisationstabellen und ein Satz der Atomformfaktoren stammen aus [Temari](https://github.com/seto77/Temari) und sind separat unter CC BY 4.0 lizenziert ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro enthält veränderte (umgepackte und neu quantisierte) Kopien. Siehe [Third-party notices](../../THIRD-PARTY-NOTICES.md).
* Kristalldaten: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) und COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
