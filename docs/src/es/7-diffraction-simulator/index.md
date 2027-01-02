---
title: Diffraction Simulator
---

# Simulador de difracción

El **Simulador de difracción** simula patrones de difracción de rayos X, neutrones y electrones de monocristal.

![Simulador de difracción](../../assets/cap-es-auto/FormDiffractionSimulator.png)

El área de dibujo del patrón de difracción está a la izquierda y el panel **Ajustes de simulación** a la derecha. La combinación de fuente de ondas y óptica determina el modo (difracción de rayos X, difracción de neutrones, SAED, PED, CBED), y los paneles de la derecha cambian en consecuencia.

---

## Cómo se reparten el trabajo esta página y las páginas de cada modo

Esta página trata las operaciones comunes a todos los modos. Para los elementos de **Ajustes de simulación**, consulte la página de cada modo en la [Referencia rápida de modos](#referencia-rápida-de-modos).

El **Simulador ALCHEMI** no es un modo, sino una ventana secundaria que se abre desde el menú **Opciones** ([Simulación ALCHEMI](4-alchemi-simulation.md)).

Al ocultar el Simulador de difracción se ocultan también todas sus ventanas secundarias. Cuando vuelve a mostrarse, solo la ventana CBED (en modo de convergencia) se reabre por sí sola.

---

## Referencia rápida de modos

| Fuente de ondas | Óptica | Modo | Página |
|------------|--------------------|------|------|
| Electrones | Haz paralelo | SAED (selected-area electron diffraction) | [Simulación SAED](1-saed-simulation.md) |
| Electrones | Precesión (electrones) | PED (difracción de electrones por precesión) | [Simulación PED](2-ped-simulation.md) |
| Electrones | Convergencia (electrones) | CBED (difracción de electrones por haz convergente) | [Simulación CBED](3-cbed-simulation.md) |
| Rayos X | Haz paralelo | Difracción de rayos X | [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md) |
| Rayos X | Precesión (rayos X, ZOLZ) | Rayos X de precesión (cámara de precesión) | [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md) |
| Rayos X | Laue posterior (rayos X) | Laue de retrorreflexión | [Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md) |
| Neutrones | Haz paralelo | Difracción de neutrones | [sección de neutrones de la Simulación de difracción de rayos X](5-x-ray-neutron-diffraction.md) |

> **Nota**: Al cambiar la fuente de ondas, la óptica vuelve siempre a **Haz paralelo**. Al seleccionar **Precesión (electrones)** o **Convergencia (electrones)** se cambia automáticamente el cálculo de intensidad a **Teoría dinámica**. **Teoría dinámica** solo se ofrece para electrones (al seleccionar rayos X o neutrones se vuelve a **Cinemática & err. exc.**).

---

## Atajos de teclado y ratón

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Arrastre con el botón izquierdo cerca del centro | Inclinar el cristal |
| Arrastre con el botón izquierdo en la zona exterior | Girar el cristal en torno al eje del haz |
| Doble clic izquierdo en un reflejo | Mostrar los detalles del reflejo (índice, *d*, factor de estructura, error de excitación) |
| Arrastre con el botón central | Desplazar el patrón |
| <kbd>CTRL</kbd> + arrastre con el botón central | Mover el centro del detector (cuando se muestra el área del detector) |
| Rueda del ratón | Acercar / alejar el zoom ×2 por cada paso de la rueda; el punto bajo el cursor pasa al centro de la vista (con **Fijar** marcado, se conserva el centro fijo) |
| Clic derecho | Alejar el zoom (×1/1.2) |
| Arrastre de un recuadro con el botón derecho | Acercar el zoom a la región seleccionada |
| Doble clic derecho en la barra de estado | Copiar un resumen de texto de los ajustes actuales (cristal y ángulos de Euler, fuente, óptica, cálculo de intensidad, geometría del detector, etc.) |
| Doble clic derecho en un botón de capa activa (**Puntos** / **Líneas de Kikuchi** / **Anillos de Debye** / **Escala**) | Hacer parpadear esa capa para activarla y desactivarla |

Esta lista también está en el menú **Atajos de teclado** de la ventana. Los atajos de la ventana principal para girar el cristal (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de dirección) también funcionan aquí.

→ Consulte **[21. Atajos de teclado y ratón](../21-shortcuts.md)** para ver todas las ventanas, incluidas las secundarias.

---

## Área principal

### Posición del ratón

La línea **Posición del ratón:** situada sobre el patrón muestra, para la posición del cursor, *d* y *d*⁻¹ (en nm y nm⁻¹ o en Å y Å⁻¹, según la unidad de longitud de la ventana principal) y 2θ (en grados y en rad, o en mrad por debajo de 0.1 rad). Marcar **Detalles** añade las coordenadas del detector (mm, origen = pie de la perpendicular desde la muestra), las coordenadas del espacio real (mm, origen = cristal) y las coordenadas del espacio recíproco (nm⁻¹). En modo Back Laue, los valores de *d* y del espacio recíproco se muestran como "-", y 2θ es el ángulo de dispersión (180° en el orificio del haz, en el centro, y decreciente hacia fuera).

---

## Menú Archivo

![Menú Archivo](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Elemento de menú | Descripción |
|-----------|-------------|
| **Guardar imagen** | Guardar el patrón de difracción mostrado, **Como imagen (formato PNG)** o **Como metarchivo (EMF/SVG/PDF)**. El tipo de archivo elegido en el cuadro de diálogo de guardado decide el formato del metarchivo. Los puntos, los índices y las etiquetas se conservan como vectores; en PDF, parte del texto puede convertirse en contornos. Los archivos PNG incluyen además las condiciones del cálculo como texto en inglés (*Description*). |
| **Guardar área del detector** | Guardar solo el área del detector (PNG / EMF / SVG / PDF) sobre la rejilla de píxeles del detector. Solo aparece mientras se muestra el área del detector. Si hay una imagen superpuesta cargada, se pregunta si se incluye. |
| **Guardar discos CBED** | Solo en modo CBED: guardar los discos calculados **como imágenes individuales (formato PNG / TIFF)** o **como imagen colectiva (formato PNG / TIFF)**. Siempre son los discos CBED, también mientras se muestra el área del detector. TIFF contiene la intensidad calculada (haz incidente = 1), independiente del brillo y de γ; PNG contiene los colores mostrados. Ambos incluyen las condiciones del cálculo como texto en inglés. |
| **Copiar** | Copiar la imagen mostrada al portapapeles (**como imagen** / **como metarchivo (EMF)**). |
| **Copiar área del detector** | Copiar al portapapeles la misma área que **Guardar área del detector**. |
| **Copiar discos CBED** | Solo en modo CBED: copiar los discos **como imagen colectiva**. |
| **Guardar vídeo** | Grabar un vídeo del **Patrón de difracción** o de la vista **Espacio recíproco**. |
| **Configurar página / Vista previa de impresión / Imprimir** | Imprimir el patrón mostrado. |

### Preajustes

![Menú Preajustes](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Fija solo el tipo de radiación y su energía: **Electrones 300 kV**, **Electrones 200 kV**, **Electrones 120 kV**, **Rayos X 30 keV**, **Rayos X 20 keV**, **Rayos X 17.48 keV (MoKα₁)** y **Rayos X 8.048 keV (CuKα₁)** (los dos últimos seleccionan la línea característica Kα₁ de Mo y de Cu, respectivamente).

### Menús Opciones y Ayuda

| Elemento de menú | Descripción |
|-----------|-------------|
| **Opciones > Compresión dinámica** | Abre la ventana [Compresión dinámica](#compresión-dinámica) (junto con la ventana de geometría del detector). |
| **Opciones > Simulador ALCHEMI...** | Abre el [simulador ALCHEMI](4-alchemi-simulation.md). |
| **Ayuda > Concepto básico del método de Bethe** | Abre en el navegador el [apéndice de ondas de Bloch](../appendix/a3-bloch-wave/index.md) del manual en línea. |

---

## Barra de herramientas {#toolbar}

![Barra de herramientas](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Botón | Descripción |
|--------|-------------|
| Puntos / Líneas de Kikuchi / Anillos de Debye / Escala | Mostrar / ocultar cada capa |
| Index / d / 1/d / Distancia / 2θ / χ / Err. excit. / Intensidad | Elección de la etiqueta asociada a cada reflejo |

---

## Información de pantalla y detector

### Pantalla

![Ajustes de visualización](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Elemento | Descripción |
|------|-------------|
| **Resolución** | El tamaño de un píxel de pantalla, en **mm/px** (en el plano del detector) o en **nm⁻¹/px** (seleccionable; por defecto 0.08 mm/px). Es una escala de visualización, por lo que no tiene por qué coincidir con el tamaño real de píxel del detector, y cambia cuando hace zoom con el ratón. |
| **Tamaño (An×Al)** | Ancho y alto en píxeles del área de dibujo. El límite superior depende de la resolución de su pantalla. |
| **Establecer el centro en / Fijar** | Sitúa el centro del área de dibujo en el pie de la perpendicular (**pie de la perp.**), en el **punto directo** o en el centro del **detector** (este último solo cuando hay un área de detector definida). Con **Fijar** marcado (por defecto), el centro permanece allí y el desplazamiento con el ratón queda desactivado. |
| **Voltear horizontal / Voltear vertical / Imagen negativa** | Volteo horizontal y vertical e inversión de color, para igualar la orientación o el contraste de una imagen experimental. **Imagen negativa** no invierte los colores de los cristales, las escalas de color de la visualización gaussiana, la vista 3D ni una imagen superpuesta. |
| **Espacio recíproco** | Abre, junto al patrón, una vista 3D de la esfera de Ewald y de los puntos de la red recíproca, que muestra qué reflejos están excitados. Su panel **Opciones** fija los colores (puntos cerca / lejos de la esfera de Ewald, esfera de Ewald, origen, guía de dirección), el radio 3D de los puntos (nm⁻¹), el umbral de intensidad relativa (%), la transparencia de los puntos lejos de la esfera de Ewald, las etiquetas y la dirección de vista (botones de flecha con un **Paso** angular, **Restab. vista**). |

### Detector (longitud de cámara)

![Geometría del detector y imagen superpuesta](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Long. cámara 2** : Distancia (mm) desde la muestra hasta el pie de la perpendicular trazada sobre el plano del detector (por defecto 1000 mm). Coincide con la longitud de cámara habitual cuando el detector no está inclinado (τ = 0).
- **Detalles** : Abre la ventana de ajustes de [Geometría del detector](#detector-geometry).

### Varios {#misc}

![Varios](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Sensibilidad de rotación** : Cantidad de rotación del cristal por píxel de arrastre del ratón.
- **Simulación del portamuestras TEM** : Abre la ventana descrita en la sección siguiente.

---

## Simulación del portamuestras TEM

![Simulación del portamuestras TEM](../../assets/cap-es-auto/FormDiffractionSimulatorHolder.png)

Al establecer los ángulos de inclinación de un **portamuestras TEM** de doble inclinación (**Inclinación X** = rotación primaria, **Inclinación Y** = rotación secundaria), se actualizan el patrón de difracción y la orientación del cristal. Las orientaciones alcanzables pueden mostrarse en un estereograma.

- **Vincular a dirección actual** : toma la orientación actual del cristal como referencia del portamuestras con la Inclinación X / Inclinación Y indicadas.
- **Ajustes de TEM** : la dirección del estereograma hacia la que una Inclinación X positiva mueve el marcador del portamuestras (por defecto −29°; el eje de giro de la Inclinación X está a 90° de ella) y la polaridad de la Inclinación Y (+: una Inclinación Y positiva mueve el marcador 90° en sentido antihorario desde esa dirección).
- **↻ rotar 180°** : gira el cristal 180° en torno al haz, aunque haya un eje o un plano fijado en la ventana principal.
- **Doble clic izquierdo en el estereograma** : fija la inclinación del portamuestras en ese punto.
- **Activar teclas de flecha** : si está marcada, ←/→ cambian la Inclinación X y ↑/↓ la Inclinación Y paso a paso mientras esta ventana está activa (paso 0.1–2°, por defecto 0.2°).

Si el cristal o su orientación se cambiaron en otra ventana, la orientación y la inclinación de ese momento pasan a ser la nueva referencia cuando esta ventana vuelve a mostrarse o cuando se cambia la Inclinación X / Inclinación Y.

---

## Pestañas de superposición del dibujo {#drawing-overlay-tabs}

Las pestañas de líneas de Kikuchi, de anillos de Debye y de escala están activas cuando la capa correspondiente está habilitada en la barra de herramientas.

### General

![Pestaña General](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Establece el **Tamaño texto** de las etiquetas y los colores del **Texto** de las etiquetas, del marcador **Pie de la perpendicular desde la muestra**, del marcador **Posición directa** y del **Fondo** (cada uno de los dos marcadores puede desactivarse). Los colores de los reflejos se fijan en **Apariencia** de cada modo.

### Líneas de Kikuchi

![Pestaña Líneas de Kikuchi](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Pestaña Kikuchi (modo Dinámico)](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- **Selección de reflexiones** : elija qué reflexiones generan las líneas de Kikuchi. Con **Factor de estructura** se seleccionan las *N* reflexiones con mayor $\lvert F_{hkl}\rvert$, incluidas las reflexiones consecutivas equivalentes por simetría a la última seleccionada. **Máx.** fija *N* (1–1000, por defecto 100). Con **Corte 1/d** se incluyen todas las reflexiones con 1/d inferior al umbral (0–100 nm⁻¹, por defecto 10).
- **Modo** : Cómo se dibujan las líneas de Kikuchi (por defecto **Cinemático**).
    - **Geométrico** traza todas las líneas seleccionadas en un mismo color.
    - **Cinemático** ajusta el tono de cada línea según la intensidad cinemática relativa de la reflexión.
    - **Dinámico** : perfiles dinámicos de dos haces de las bandas, con la dispersión térmica difusa como fuente. Las líneas de exceso brillantes aparecen del lado de los ángulos altos y las de defecto oscuras hacia el haz directo. El espesor de la muestra es el de los ajustes de intensidad. Solo es significativa la forma relativa de los perfiles; en las bandas débiles, la asimetría entre exceso y defecto es meramente orientativa. Mientras se calculan los perfiles, y para rayos X y neutrones, se trazan líneas geométricas (en este último caso aparece el aviso *Solo electrones: como líneas*).
- **Ajustes Geométrico / Cinemático** : **Color de las líneas de Kikuchi** y **Anchura de línea**.
- **Ajustes Dinámico** :
    - **Exceso** / **Deficiente** : colores del lado claro (contraste positivo) y oscuro (contraste negativo) de las bandas.
    - **Bandas** : Número de bandas dibujadas (las *N* mejores por contraste dinámico; 1–50, 30 por defecto).
    - **Calidad** : Puntos de muestreo a través de cada banda (Rápido 65 / Estándar 129 / Alta 257; por defecto Estándar).
    - **Contraste** : Ganancia de visualización aplicada al contraste de banda antes de la compresión.
    - **Escala** : Curva de compresión de brillo (Linear / Log / Tanh; por defecto Tanh). Es una transformación de visualización, no una respuesta física de cámara.
    - **Brillo fijo** : Congela la normalización de brillo, p. ej. para comparar orientaciones o espesores distintos.
    - La línea gris muestra avisos y el número de bandas dibujadas. *source-loss unbalanced* significa que la generación de la dispersión difusa y la absorción de la onda electrónica se calculan con modelos distintos. *B→0.5 Å²* significa que se usa *B* = 0,5 Å² para los átomos cuyo *B* no está definido o es prácticamente nulo (los datos del cristal no se modifican).

### Anillos de Debye

![Pestaña Anillos de Debye](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Ignorar la intensidad de difracción** : Dibuja todos los anillos de Debye con el mismo color e intensidad, ignorando el factor de estructura del cristal. Úsela para una comparación puramente geométrica.
- **Mostrar etiquetas de índice** : Muestra los índices {*hkl*} cerca de cada anillo (cuatro índices {*hkil*} cuando **Opciones ▸ Usar índices de Miller-Bravais (hkil)** de la ventana principal está activado y el cristal usa ejes hexagonales).

### Escala

![Pestaña Escala](../../assets/cap-es-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **Línea de escala 2θ / Línea de escala azimutal** : **2θ** representa un ángulo de dispersión constante (círculos concéntricos; el centro es 180° en modo Back Laue), **Azimuth** representa un ángulo azimutal constante (líneas radiales desde el centro). Los colores se configuran de forma independiente.
- **Anchura de línea** : Grosor de las líneas de escala.
- **División** : Densidad de las líneas de escala, **Fina** / **Media** (por defecto) / **Gruesa**.
- **Mostrar etiquetas de escala** : Si se dibujan etiquetas numéricas sobre las líneas de escala.

---

## Información de los reflejos de difracción {#diffraction-spot-information}

La tabla muestra las magnitudes calculadas para cada reflexión. Ábrala con **Detalles del punto** en **Cálculo de intensidad**. Las columnas de Φ, intensidad e intensidad acumulada tienen significado en SAED dinámica y en PED. No se indican las amplitudes ni las intensidades dentro de los discos CBED. Para rayos X y neutrones, $S_g$, $P_g$ y $Q_g$ se calculan con la longitud de onda real (sin corrección por refracción) y se ocultan las columnas de potencial.

![Información de los reflejos de difracción](../../assets/cap-es-auto/FormDiffractionSpotInfo.png)

### Esquema y definiciones

El esquema (arriba a la izquierda) muestra los vectores sobre la esfera de Ewald y define las magnitudes empleadas en la tabla ($\hat{\mathbf{n}}$ es el vector unitario normal a la superficie de la muestra, $\mathbf{k}$ es el vector de onda incidente, $\mathbf{g}$ es el vector de la red recíproca).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Error de excitación:** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Función de evaluación:** $R = |\mathbf{g}|\, Q_g^2$. Las reflexiones con valores menores se incluyen primero en el cálculo dinámico. Para el haz transmitido $g=0$, se cumple $R=0$. En SAED dinámica y en PED, las reflexiones suelen aparecer en orden creciente de $R$.

### Columnas de la tabla

| Columna | Significado |
|--------|---------|
| **R** | función de evaluación (arriba) |
| **h, k, (i,) l** | Índices de Miller (*i* solo se muestra en cristales con ejes hexagonales cuando están activados los índices de Miller-Bravais) |
| **d** | distancia interplanar (nm) |
| **gX, gY, gZ** | componentes del vector de la red recíproca *g* (1/nm) |
| **\|g\|** | módulo de *g* (1/nm) |
| **Vg re / Vg im** | coeficiente de Fourier del potencial cristalino para la dispersión elástica, $V_g$ (real / imaginario) |
| **V'g re / V'g im** | potencial imaginario (de absorción) para la dispersión térmica difusa (TDS), $V'_g$ (real / imaginario) |
| **Sg** | error de excitación (arriba; 1/nm) |
| **Pg, Qg** | magnitudes auxiliares (arriba) |
| **Φ re / Φ im** | Partes real e imaginaria de la amplitud compleja $\Phi$ en la superficie de salida en SAED dinámica. En PED, la parte real es la raíz cuadrada de la intensidad promediada sobre las orientaciones y la parte imaginaria es cero. No se conserva la información de fase |
| **\|Φ\|^2** | intensidad difractada $\lvert\Phi\rvert^2$ de ese reflejo |
| **Σ\|Φ\|^2** | Suma de $\lvert\Phi\rvert^2$ hasta la fila actual inclusive. Si la absorción es despreciable y los haces son casi paralelos, la suma final permite comprobar de forma aproximada la conservación de la intensidad |

### Unidades de potencial y otros controles

- **Unidad de potencial:** Cambia el potencial mostrado entre **Vg [eV]** (energía potencial del electrón, eV) y **Ug [nm⁻²]** (la magnitud escalada $U_g = (2 m_0/h^2)\, V_g$ que entra en las ecuaciones de ondas de Bloch). Los encabezados de columna cambian en consecuencia entre *Vg / V'g* y *Ug / U'g*. Solo se muestra para electrones.
- Sobre la tabla se muestran el voltaje de aceleración, la longitud de onda ($\lambda = 1/k_\text{vac}$), la relación de masa relativista $m/m_0$, la relación de velocidad $v/c$, el volumen de la red, el espesor de la muestra (cálculo dinámico; en CBED, el espesor seleccionado en la ventana CBED) y el semiángulo de convergencia α (CBED). Los elementos que no se aplican se muestran como "-".
- **Nota 1:** la unidad de longitud es **nm**, no Å. **Nota 2:** la unidad de número de onda es **1/nm**, no 2π/nm.
- **Dígito efectivo** : número de cifras significativas mostradas en la tabla (1–16, por defecto 4). **Ajustar ancho de columna automáticamente** : adapta el ancho de cada columna a su contenido.
- **Copiar al portapapeles** / **Guardar como CSV** : exporta las columnas visibles como texto que puede pegarse en una hoja de cálculo, o como archivo CSV. Ambos empiezan con líneas `# key: value` que indican las condiciones del cálculo. El separador decimal del archivo CSV es siempre el punto. Al copiar, los índices ocupan una celda; el CSV usa columnas separadas.

---

## Geometría del detector {#detector-geometry}

Una ventana para configurar la geometría del detector (longitud de cámara, inclinación) y superponer una imagen experimental. Ábrala desde **Detalles** en el panel **Geometría detector & imagen superpuesta**. Para las definiciones del sistema de coordenadas, consulte [Sistema de coordenadas del detector](../appendix/a1-coordinate-system/2-diffraction.md).

![Geometría del detector](../../assets/cap-es-auto/FormDiffractionSimulatorGeometry.png)

### Ajustes de geometría del detector

![Ajustes de geometría del detector](../../assets/cap-es-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Especifique la **Longitud de cámara 2** (mm, 1–10000, por defecto 1000) y la inclinación del detector **τ** (−200 a 200°) en torno a un eje contenido en el plano de azimut **φ**. Para [Back Laue](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue) solo se usa **Longitud de cámara 2**.

Al soltar un archivo `.prm` se cargan los elementos que contiene (fuente y longitud de onda, longitud de cámara 2, τ, φ, posición del pie, tamaño de píxel y tamaño del detector) y se activa el área del detector. Los elementos que no están en el archivo no se modifican.

### Área del detector e imagen superpuesta

![Área del detector e imagen superpuesta](../../assets/cap-es-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Marque **Definir área del detector & imagen superpuesta.** para especificar el tamaño del detector en píxeles (por defecto 1024 × 1024), el **Tamaño de píxel** (mm, por defecto 0.1) y la posición del pie **fx, fy** (**Pie**; px, por defecto 512, 512). El pie es el de la perpendicular trazada desde la muestra al plano del detector y solo coincide con la posición del haz directo cuando el detector no está inclinado (τ = 0).

Cargue una imagen experimental (**Cargar** o soltándola) y ajuste la geometría del detector hasta que sus puntos coincidan con la simulación. La superposición se controla con **Opacidad**, **Gradiente** (película positiva/negativa), **Escala 1** (log/lineal), **Escala 2** (Gray / Cold-warm / Spectrum / Fire), **Int. máx./Int. mín.**, **Rot 90°** y **Borrar**. Al cargar una imagen `.ipa` se pone τ = 0 (el archivo no lleva inclinación), el pie en el centro de la imagen y la longitud de cámara 2 en la distancia de la película. **Diagrama esquemático** muestra un esquema de la geometría.

---

## Compresión dinámica

![Compresión dinámica](../../assets/cap-es-auto/FormDiffractionSimulatorDynamicCompression.png)

Una ventana para simular la difracción de una muestra comprimida por choque (compresión dinámica).

1. Suelte un archivo `.txt` separado por tabulaciones con tres columnas (profundidad en µm, tiempo en ns, presión en MBar). El deslizador **Tiempo** (ns) selecciona el perfil que se muestra en el gráfico (eje horizontal: profundidad).
2. Arrastre las dos líneas verticales del gráfico (**Frente** / **Atrás**) para fijar el frente y la parte posterior de la compresión.
3. Fije el modelo de compresión (**2018 model** o **2019 model**), la velocidad de la onda de choque **Us** y la de la onda de descarga **Ur** (km/s), la **EOS** (K0, K'0), el **Plano de choque** / **Plano deslizam.**, las distribuciones de rotación de las áreas comprimida y liberada y el coeficiente de absorción másico. Si la anchura de rotación σ (o **Div. del ángulo**) es 0, se calcula un solo ángulo de rotación para ese eje.
4. Si es necesario, fije el incremento de Ω y **Guardar** (`#.tif`), y pulse **Simular**. El cristal y su orientación se restauran después.

---

## Simulador ALCHEMI

Una ventana secundaria que calcula **curvas de rocking de ionización resueltas por sitio**. Ábrala desde el menú **Opciones**. Para los ajustes y el alcance, consulte **[Simulación ALCHEMI](4-alchemi-simulation.md)**.

---

## Temas relacionados

- [Cálculo dinámico (núcleo compartido)](../appendix/a3-bloch-wave/calculation.md)
- [Sistema de coordenadas del detector](../appendix/a1-coordinate-system/2-diffraction.md)
