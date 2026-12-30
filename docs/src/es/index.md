# Manual de ReciPro

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## Breve introducción
* ReciPro es un software libre con licencia MIT que ofrece una gran variedad de cálculos cristalográficos y simulaciones de microscopía electrónica.
* ReciPro se ha descargado más de 37.000 veces en total desde su publicación en GitHub (marzo de 2020) y es utilizado por numerosos cristalógrafos y microscopistas electrónicos.

## Encontrar por objetivo

| Objetivo | Empezar aquí | Pasos siguientes principales |
|------|------------|-----------------|
| Cargar un cristal y establecer su orientación | [Ventana principal](0-main-window.md) | [Geometría de rotación](4-rotation-geometry.md), [Apéndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/1-orientation.md) |
| Examinar una estructura cristalina en 3D | [Visor de estructura](5-structure-viewer.md) | [Información de simetría](2-symmetry-information.md) |
| Calcular patrones SAED / XRD / PED / CBED | [Simulador de difracción](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md), [Difracción de rayos X](7-diffraction-simulator/5-x-ray-neutron-diffraction.md), [PED](7-diffraction-simulator/2-ped-simulation.md), [CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| Calcular imágenes HRTEM / STEM | [Simulador HRTEM/STEM](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md), [STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| Simular patrones EBSD | [Simulación EBSD](12-ebsd-simulation.md) | [Trayectorias electrónicas](8-electron-trajectory.md), [Apéndice A3. Cálculo de EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Indexar reflexiones de difracción experimentales | [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md) | [Simulador de difracción](7-diffraction-simulator/index.md) |
| Comprender las ecuaciones de la difracción dinámica | [Apéndice A3. Método de ondas de Bloch](appendix/a3-bloch-wave/index.md) | [Cálculo dinámico](appendix/a3-bloch-wave/calculation.md), [CBED](appendix/a3-bloch-wave/cbed.md), [STEM](appendix/a3-bloch-wave/stem.md), [EBSD](appendix/a3-bloch-wave/ebsd.md) |
| Comprender los símbolos de grupos espaciales y las relaciones grupo-subgrupo | [2. Información de simetría](2-symmetry-information.md) | [Apéndice A4. Simetría y grupos espaciales](appendix/a4-symmetry-space-groups/index.md), [Símbolos de grupos espaciales y diagramas](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md), [Relaciones grupo-subgrupo](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## Funciones
* **Interfaz gráfica** : Utilice los menús y controles de ReciPro. Los archivos de cristales también pueden cargarse arrastrándolos y soltándolos.
* **Lista de cristales** : Gestiona varios cristales a la vez.
* **Base de datos de grupos espaciales** : Los 230 grupos espaciales de las International Tables Volume A y 530 símbolos de Hall, con elementos de simetría, posiciones de Wyckoff y reglas de extinción. Se pueden dibujar diagramas esquemáticos de los elementos de simetría y de las posiciones generales (véase [2. Información de simetría](2-symmetry-information.md)).
* **Información atómica** : Factores de dispersión (rayos X, electrón, neutrón), energías de rayos X característicos, proporciones isotópicas, etc. para los elementos H (1) – Cf (98).
* **Rotación flexible del cristal** : Establece la orientación mediante índices de eje de zona/plano cristalino o arrastrando el ratón; todas las ventanas de simulación la siguen. Se admite la notación de Miller-Bravais (4 índices *hkil*) para los cristales hexagonales y los trigonales descritos en ejes hexagonales.
* **Simulación de difracción** : Difracción electrónica cinemática y dinámica (método de ondas de Bloch), difracción de rayos X (incluidas las cámaras de precesión y de Laue por reflexión), difracción electrónica de precesión (PED) y difracción electrónica de haz convergente (CBED). El patrón puede vincularse a los ángulos de inclinación del portamuestras TEM.
* **Simulación HRTEM / STEM** : Imágenes TEM de alta resolución con modelos de coherencia parcial; imágenes STEM con dispersión térmica difusa.
* **Simulación EBSD** : Un patrón maestro de toda la esfera (ondas de Bloch) se pondera con las distribuciones de Monte Carlo de los electrones retrodispersados y se proyecta sobre el detector. Los patrones experimentales pueden indexarse mediante búsqueda Radon o por diccionario, con calibración automática de la geometría del detector (véase [12. Simulación EBSD](12-ebsd-simulation.md)).
* **Trayectorias electrónicas** : Simulación Monte Carlo de las trayectorias electrónicas en la muestra (véase [8. Trayectorias electrónicas](8-electron-trajectory.md)).
* **Indexación de reflexiones** : Detección e indexación de las reflexiones de una imagen experimental ([Spot ID v2](11-spot-id-v2.md)), y búsqueda de ejes de zona a partir de las distancias y los ángulos entre reflexiones que usted introduce ([Spot ID v1](10-spot-id.md)).
* **Macro** : Macro con sintaxis de Python para automatizar operaciones (véase [20. Macro](20-macro/index.md)).
* **Tema claro / oscuro**

## Requisitos del sistema

| Elemento | Mínimo | Recomendado |
|------|---------|-------------|
| SO | Windows con [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) (Windows on ARM64 compatible) | Windows 11 |
| GPU | OpenGL 1.3 | GPU dedicada con OpenGL 4.3 |
| Memoria | – | 16 GB o más |
| CPU | – | 8+ núcleos (para cálculos dinámicos) |

**Windows on ARM** : En la [página de versiones](https://github.com/seto77/ReciPro/releases/latest) está disponible un paquete portable nativo ARM64 experimental (`ReciPro-v.X_arm64.zip`). Los paquetes x64 habituales también se ejecutan mediante emulación. Consulte [Solución de problemas](troubleshooting.md#windows-on-arm) para ver notas de configuración y limitaciones.

**macOS (no oficial)** : ReciPro solo es compatible oficialmente con Windows, pero se ha informado de que el ZIP portable **win-x64** se ejecuta en macOS (Apple Silicon) con un contenedor de Wine. Consulte [Solución de problemas](troubleshooting.md#mac-linux) para ver el procedimiento y las limitaciones.

## Cómo usar este manual

Este manual de GitHub Pages es el vigente. Use la navegación de la izquierda para explorar por capítulos, o use la búsqueda del encabezado para encontrar el nombre de una función o una etiqueta de la interfaz. Los antiguos manuales en PDF se conservan como referencia.

* **PDF archivado (inglés):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **PDF archivado (japonés):** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## Inicio rápido
1. Descargue e instale desde [Releases](https://github.com/seto77/ReciPro/releases/latest).
2. Seleccione un cristal de la lista integrada (66 cristales). También puede importar archivos CIF o usar [CSManager](https://github.com/seto77/CSManager).
3. Llame a las funciones desde el panel de la derecha: Visor de estructura, Estereograma, Simulador de difracción, Simulador HRTEM/STEM, etc.
4. Gire el cristal arrastrando el ratón o introduciendo índices de eje de zona/plano.

## Referencia
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## Licencia
ReciPro se distribuye bajo la [Licencia MIT](https://github.com/seto77/ReciPro/blob/master/LICENSE.md).

Las tablas de ionización de capa interna incluidas ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) y las tablas de factores de dispersión atómica de la fuente Temari de la ventana Interacción del haz ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) **no** están cubiertas por esa licencia: son formas reempaquetadas de conjuntos de datos publicados bajo CC BY 4.0. La atribución completa y los demás componentes incluidos figuran en [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md).
