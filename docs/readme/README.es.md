# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/es/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | **Español** | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**Programa gratuito y de código abierto para Windows, dedicado a la cristalografía y la microscopía electrónica.**

Elija un cristal y gírelo con el ratón: la estructura 3D, el estereograma y el patrón de difracción lo siguen en tiempo real. Para ese mismo cristal, ReciPro simula SAED, CBED, HRTEM, STEM, STEM-EDX y EBSD mediante la teoría dinámica (ondas de Bloch). También indexa sus patrones SAED y EBSD experimentales.

### [⬇ Descargar](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Manual](https://seto77.github.io/ReciPro/es/) &nbsp;·&nbsp; [🆕 Notas de la versión](https://seto77.github.io/ReciPro/es/release-notes/) &nbsp;·&nbsp; [📝 Citación](#citación)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="Estructura 3D">](https://seto77.github.io/ReciPro/es/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + bandas de Kikuchi">](https://seto77.github.io/ReciPro/es/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/es/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **Estructura 3D**<br>espinela | **SAED + bandas de Kikuchi**<br>espinela [111] | **CBED**<br>silicio [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="Mapa STEM-EDX">](https://seto77.github.io/ReciPro/es/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/es/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Diagramas de grupos espaciales">](https://seto77.github.io/ReciPro/es/2-symmetry-information/) |
| **Mapa STEM-EDX**<br>Al-K, espinela [110] | **EBSD**<br>espinela, 20 kV | **Diagramas de grupos espaciales**<br>*P*4₂/*mnm* |

## Novedades de 2026

* **Usar ReciPro desde un asistente de IA** (versión preliminar). Registre ReciPro en Claude, ChatGPT (Codex) o Google Antigravity y pida el cálculo con sus propias palabras: *«Calcula el patrón SAED dinámico del cuarzo a lo largo de [0001] a 200 kV para espesores de 10 a 200 nm».* El cálculo se realiza en su equipo. [Configuración](https://seto77.github.io/ReciPro/es/20-macro/4-ai-mcp/)
* **Indexar sus propios patrones EBSD.** Cargue un patrón experimental, busque la orientación, calibre automáticamente la geometría del detector y compárelo con una simulación dinámica. [EBSD](https://seto77.github.io/ReciPro/es/12-ebsd-simulation/)
* **Mapas elementales STEM-EDX** de las capas K, L y M, calculados junto con la imagen STEM. En los ejes de zona de índices bajos, un nuevo método STEM (*Matriz común*) evita la interpolación entre direcciones de incidencia. [STEM](https://seto77.github.io/ReciPro/es/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (versión preliminar). Calcule cómo cambia el rendimiento de rayos X de cada sitio atómico al inclinar el cristal, para averiguar qué sitio ocupa un dopante. [ALCHEMI](https://seto77.github.io/ReciPro/es/7-diffraction-simulator/4-alchemi-simulation/)
* **Diagramas de grupos espaciales y relaciones grupo-subgrupo.** Dibuje los elementos de simetría como en las *International Tables* Vol. A o directamente sobre la estructura 3D, y recorra subgrupos y supergrupos en árboles de Bärnighausen. [Simetría](https://seto77.github.io/ReciPro/es/2-symmetry-information/)
* **Más fácil de usar y de publicar.** 11 idiomas, modo oscuro, paquetes nativos para Windows on Arm, figuras en SVG y PDF, y modelos 3D en 3MF, STL y GLB.

Todos los cambios figuran en las [notas de la versión](https://seto77.github.io/ReciPro/es/release-notes/).

## Qué puede hacer

| Objetivo | Qué ofrece ReciPro |
|---|---|
| **Buscar un cristal** | Más de 21 000 estructuras (AMCSD) incluidas y consultables sin conexión; unas 535 000 más (COD) como descarga opcional; importación de CIF y AMC. [Base de datos](https://seto77.github.io/ReciPro/es/1-crystal-database/) |
| **Ver una estructura** | Átomos, enlaces, poliedros, planos reticulares, formas cristalinas y elementos de simetría en 3D; vídeos de rotación. [Visor de estructura](https://seto77.github.io/ReciPro/es/5-structure-viewer/) |
| **Trabajar con la simetría** | Los 230 grupos espaciales en 530 configuraciones: posiciones de Wyckoff, reglas de extinción, conversión entre configuraciones, subgrupos y supergrupos. [Simetría](https://seto77.github.io/ReciPro/es/2-symmetry-information/) |
| **Representar direcciones y planos** | Redes de Wulff y de Schmidt con círculos máximos, exportadas como gráficos vectoriales. [Estereograma](https://seto77.github.io/ReciPro/es/6-stereonet/) |
| **Simular la difracción** | Electrones: SAED, precesión (PED), CBED, LACBED y bandas de Kikuchi. Rayos X y neutrones: patrones de monocristal y anillos de Debye; cámara de precesión y Laue por reflexión con rayos X. [Simulador de difracción](https://seto77.github.io/ReciPro/es/7-diffraction-simulator/) |
| **Simular imágenes TEM y STEM** | HRTEM con formación de imagen lineal o no lineal (TCC); STEM en BF, ABF, LAADF y HAADF; STEM-EDX; series de espesor y de desenfoque. [HRTEM](https://seto77.github.io/ReciPro/es/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/es/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Simular señales de SEM** | Patrones EBSD ponderados con las distribuciones Monte Carlo de los electrones retrodispersados; trayectorias electrónicas. [EBSD](https://seto77.github.io/ReciPro/es/12-ebsd-simulation/), [Trayectorias](https://seto77.github.io/ReciPro/es/8-electron-trajectory/) |
| **Indexar patrones experimentales** | Imágenes SAED (TIFF, DM3/DM4 y otras) con detección y ajuste automáticos de las reflexiones; patrones EBSD mediante búsqueda Radon o por diccionario. [Spot ID](https://seto77.github.io/ReciPro/es/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/es/12-ebsd-simulation/) |
| **Planificar una inclinación** | Ángulos del goniómetro o del portamuestras de doble inclinación que alinean un eje de zona con el haz. [Geometría de rotación](https://seto77.github.io/ReciPro/es/4-rotation-geometry/) |
| **Consultar datos de dispersión** | Factores de dispersión, absorción, fluorescencia y poder de frenado para rayos X, electrones y neutrones. [Interacción del haz](https://seto77.github.io/ReciPro/es/3-beam-interaction/) |
| **Automatizar** | Macros con sintaxis de Python, ejecutadas desde el editor, la línea de comandos u otro programa. [Macro](https://seto77.github.io/ReciPro/es/20-macro/) |

¿Es nuevo en ReciPro? Empiece por el [manual](https://seto77.github.io/ReciPro/es/). Las ecuaciones de las simulaciones se explican en el [apéndice sobre el método de ondas de Bloch](https://seto77.github.io/ReciPro/es/appendix/a3-bloch-wave/). ReciPro utiliza un [sistema de coordenadas](https://seto77.github.io/ReciPro/es/appendix/a1-coordinate-system/1-orientation/) dextrógiro, compatible con el software EBSD de Thermo Fisher Scientific.

## Instalación

| Paquete | Para | Requisitos |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | La mayoría de los usuarios | Windows y [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (portátil) | Equipos donde no se puede instalar software: descomprima y ejecute | Solo Windows |
| [**arm64**: MSI y ZIP](https://github.com/seto77/ReciPro/releases/latest) (experimental) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: solo Windows |

* **¿Windows muestra una advertencia?** SmartScreen o Smart App Control pueden avisar ante programas que aún han descargado pocas personas. Descargue ReciPro únicamente desde la [página oficial de versiones](https://github.com/seto77/ReciPro/releases/latest). Las versiones x64 están firmadas digitalmente; la [política de firma de código](../../CODE_SIGNING.md) explica cómo comprobar la firma.
* **macOS** no es compatible oficialmente, pero se ha informado de que el ZIP portátil x64 funciona en Apple Silicon mediante Wine. Consulte la [guía](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) de Ryo Fukushima (JAMSTEC) y la página de [solución de problemas](https://seto77.github.io/ReciPro/es/troubleshooting/).

## Política de firma de código

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Firma de código gratuita en Windows proporcionada por [SignPath.io](https://about.signpath.io/), con certificado de la [SignPath Foundation](https://signpath.org/).

Desde la v.4.942, los artefactos de las versiones (el instalador *ReciPro-setup.msi* y el ejecutable portátil *ReciPro.exe*) se firman con Windows Authenticode como parte de la canalización de publicación automatizada, y cada solicitud de firma es revisada y aprobada manualmente por el mantenedor antes de su publicación. Consulte [CODE_SIGNING.md](../../CODE_SIGNING.md) para ver la política completa, incluidos el alcance de la firma, cómo verificar un instalador y cómo informar de artefactos sospechosos.

## Citación

Si utiliza ReciPro en su investigación, cite:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Si utiliza resultados de STEM-EDX o ALCHEMI, cite también el conjunto de datos de ionización ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). El enlace **Cite this repository** de la barra lateral ofrece la referencia del artículo en BibTeX y APA.

ReciPro se desarrolla desde 2002 y está en GitHub desde 2020. Se ha descargado más de 37 000 veces y el artículo se ha citado más de 200 veces (Dimensions, diciembre de 2026).

## Privacidad

ReciPro se ejecuta en su equipo. No incluye telemetría ni envía ninguno de sus datos. Solo se conecta a Internet cuando usted busca actualizaciones o carga la base de datos COD, que se descarga si falta o ha cambiado.

La integración con IA permanece inactiva hasta que usted la registra. Al usarla, lo que escribe en el chat y los resultados que devuelve ReciPro suelen enviarse al proveedor del asistente de IA. Por defecto, con sus propios archivos CIF, ReciPro no devuelve las coordenadas atómicas ni las figuras o intensidades calculadas. [Detalles](https://seto77.github.io/ReciPro/es/20-macro/4-ai-mcp/#own-crystals)

## Autores, licencia y fuentes de datos

* Desarrollado por [Yusuke Seto](https://yseto.net/en/home-e) y [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Las preguntas y los informes de errores son bienvenidos en [Issues](https://github.com/seto77/ReciPro/issues).
* ReciPro se distribuye bajo la [licencia MIT](../../LICENSE.md).
* Las tablas de ionización y uno de los conjuntos de factores de dispersión atómica proceden de [Temari](https://github.com/seto77/Temari) y se publican por separado bajo la licencia CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro contiene copias modificadas (reempaquetadas y recuantizadas). Consulte los [avisos de terceros](../../THIRD-PARTY-NOTICES.md).
* Datos cristalográficos: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) y COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
