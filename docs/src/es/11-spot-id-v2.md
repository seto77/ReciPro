# Spot ID v2

**Spot ID v2** detecta, ajusta e indexa reflexiones de difracción sobre una imagen experimental de difracción. Para buscar ejes de zona a partir de distancias y ángulos entre reflexiones introducidos como números, use [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-es-auto/FormSpotIDV2.png)

---

## Atajos de teclado y ratón

El desplazamiento y el zoom usan la [navegación de vista de imagen](21-shortcuts.md#image) estándar de ReciPro. A ella se añaden las operaciones siguientes, que también figuran en el menú **Atajos de teclado** de la ventana.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Doble clic izquierdo sobre la imagen | Añadir una reflexión en ese punto (con ajuste de pico) |
| <kbd>CTRL</kbd> + doble clic izquierdo | Añadir una reflexión y marcarla como el haz directo (000) |
| Clic izquierdo sobre una reflexión | Seleccionar la reflexión más cercana |
| <kbd>CTRL</kbd> + clic derecho sobre una reflexión | Eliminar la reflexión más cercana |
| <kbd>CTRL</kbd> + teclas de flecha | Desplazar la reflexión seleccionada un píxel de pantalla |
| Mantener <kbd>SHIFT</kbd> y hacer clic izquierdo en tres reflexiones sucesivamente | Medir el ángulo en la imagen: extremo → vértice → extremo (p. ej. ∠6–0–8 = 89.73°). El valor aparece en la imagen y en la barra de estado. <kbd>SHIFT</kbd> + clic izquierdo lejos de toda reflexión, o <kbd>ESC</kbd>, lo borra |
| Doble clic en el número de una reflexión en la tabla | Hacer zoom a esa reflexión (×2) |

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Menú Archivo

Abre una imagen de difracción (también se puede arrastrar y soltar). Se admiten imágenes TIFF sin comprimir o con compresión LZW, Deflate (zip) o PackBits. Si el archivo DM3/DM4 de Gatan está calibrado en nm⁻¹, se seleccionan los electrones como radiación y se leen del archivo el voltaje de aceleración y el tamaño de píxel (nm⁻¹).

**Guardar** guarda la imagen mostrada en formato PNG o como metarchivo mejorado (EMF); **Copiar** la coloca en el portapapeles como mapa de bits o como metarchivo mejorado.

**Guardar ▸ Lista de candidatos (CSV)...** exporta los candidatos de orientación hallados por la indexación y **Copiar ▸ Lista de candidatos (TSV)** coloca la misma tabla en el portapapeles: una fila por candidato × grano, con el rango, el índice del grano, el nombre del cristal, los ángulos de Euler ZXZ (°), los nueve elementos de la matriz de rotación, el residuo cuadrático medio (nm⁻²), el número de puntos asignados y las asignaciones punto → (hkl). El CSV usa siempre el punto como separador decimal.

---

## Óptica

![Óptica](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Fuente incidente

Seleccione el tipo de radiación (rayos X / electrones / neutrones) y ajuste la energía o la longitud de onda.

### Longitud de cámara / Tamaño de píxel

La longitud de cámara (mm) y el tamaño de píxel del detector (mm o nm⁻¹). Con la unidad nm⁻¹, la longitud de cámara no se utiliza y su casilla se desactiva. Al cambiar la longitud de onda, la longitud de cámara o el tamaño de píxel, se conservan las posiciones de las reflexiones (píxeles) y se recalculan sus distancias *d*.

La posición de la ventana y la calibración (fuente, energía, longitud de cámara, y la unidad y el valor del tamaño de píxel) se conservan para el próximo inicio; al abrir un archivo de imagen que contiene una calibración, esta las sobrescribe.

**Mostrar anillos de Debye** (desactivado por defecto) dibuja los anillos de Debye de los cristales seleccionados en la ventana principal (si son varios, en colores distintos), centrados en la reflexión directa y con la calibración actual; no se dibujan los anillos de las reflexiones prohibidas por las reglas de extinción. **Mostrar círculos guía** (activado por defecto) dibuja círculos guía sobre el patrón.

---

## Información de la reflexión

![Información del punto](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Detectar & ajustar puntos**: Busca candidatos en los mínimos locales negativos del laplaciano de la imagen y ajusta cada pico.
- **Número**: El número máximo de reflexiones que se detectarán.
- **Vecino más cercano  >**: Las reflexiones separadas por menos de esta distancia (px) se descartan como duplicados.
- **Rango de ajuste (radio)**: El radio (px) de la región circular utilizada para ajustar el pico de cada reflexión. Los píxeles dentro de este círculo se ajustan con una función pseudo-Voigt.
- **Aplicar a todos**: Establece el radio de ajuste de todas las reflexiones al valor actual de **Rango de ajuste (radio)**.
- **Eliminar / Borrar todo**: Eliminar la reflexión seleccionada o todas las reflexiones detectadas.
- **Guardar** / **Copiar**: Guardar la tabla de reflexiones en un archivo CSV (siempre con el punto como separador decimal) o copiarla al portapapeles como texto separado por tabulaciones. Para volver a leer un CSV, cargue antes una imagen y use **Archivo ▸ Cargar...**; las reflexiones se añaden a las que ya están en la lista. La primera línea del CSV empieza por `Direct_v2` (`Direct_v2_mixed` si la tabla contiene reflexiones leídas de un archivo antiguo). Los CSV anteriores a la v.4.955 (primera línea `Direct,`) se pueden seguir cargando, pero sus A y η conservan la definición antigua; vuelva a ajustar las reflexiones para comparar intensidades.
- **Reajustar todo**: Vuelve a ajustar las posiciones e intensidades de todas las reflexiones detectadas.
- **Símbolos** / **Números**: Muestran símbolos / números sobre las reflexiones observadas (ambos activados por defecto).
- **Ajuste global**: Ajusta el fondo de toda la imagen, lo resta y recalcula las intensidades integradas de las reflexiones. El haz directo (000) debe estar asignado. Las posiciones y las formas de las reflexiones no cambian (experimental).
- **Donut**: Resta como fondo local el promedio de un anillo alrededor de cada reflexión y recalcula las intensidades integradas (experimental); el cuadro contiguo establece la anchura (px) del anillo.
- **Detalles punto**: Abre una ventana con los detalles de la reflexión seleccionada actualmente.
- **Detalles función** (desactivado al abrir la ventana): Muestra una figura de la función pseudo-Voigt bidimensional y sus parámetros (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y) utilizados en la tabla de reflexiones. A es la integral de la función pseudo-Voigt en todo el plano tras restar el fondo; **Ajuste global** y **Donut** la sustituyen por la suma de las intensidades de los píxeles de la región circular una vez restado el fondo. η es la fracción de la intensidad integrada que corresponde a la componente lorentziana (0–1).

![Details of the spot](../assets/cap-es-auto/FormSpotIDv2Details.png)

---

## Indexación

![Index](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identificar reflexiones**: Busca el cristal y el eje de zona que mejor coinciden. Durante la búsqueda, un botón **Detener** ocupa su lugar. Necesita una imagen cargada, al menos dos reflexiones y al menos un cristal seleccionado en la lista de cristales de la ventana principal (la selección múltiple está habilitada mientras Spot ID v2 está abierto). El cristal seleccionado en la ventana principal se usa con los valores que se están editando allí.
- **Error admisible**: Tolerancia relativa del espaciado interplanar, en % (0.1–10, por defecto 2). Si se introduce *p* %, la tolerancia angular entre reflexiones es de ½ arcsin(*p*/100) rad (aproximadamente 0,573° para el valor por defecto del 2 %).
- **Ignorar reflexiones prohibidas** (desactivado por defecto; solo difracción de electrones): Cuando está activado, todas las reflexiones prohibidas por el centrado de la red, los ejes helicoidales y los planos de deslizamiento se excluyen de las candidatas. Cuando está desactivado, solo se excluyen las ausencias debidas al centrado de la red (I, F, A, B, C, R), de modo que las reflexiones prohibidas por ejes helicoidales o planos de deslizamiento que pueden aparecer por difracción múltiple siguen siendo candidatas. Para rayos X y neutrones siempre se excluyen todas las reflexiones ausentes y la casilla no se puede cambiar.
- **Grano único / Múltiples granos**: Buscar una única orientación (monocristal) o varias orientaciones (una región policristalina / multigrano). Para varios granos, **Núm. máx. de granos** establece el límite superior del número de granos que se buscarán.
- **Mostrar eje de zona** / **Mostrar símbolo** / **Mostrar etiqueta**: Superponen el eje de zona y los símbolos / etiquetas de índices de las reflexiones calculadas.
- **Refinar espesor & dirección (solo para SAED)**: Refina el espesor de la muestra (nm) y la dirección del haz del grano seleccionado comparando las intensidades observadas de las reflexiones con cálculos dinámicos (ondas de Bloch). Requiere **Electrones** como fuente, y el grano seleccionado debe corresponder al cristal de la ventana principal. No se puede interrumpir, y la ventana permanece desactivada hasta que termina.
    - **Ondas difractadas** (1–2048, por defecto 400): el número solicitado de haces.
    - **Rango angular de búsqueda** (mrad, 1–10, por defecto 2): el radio angular nominal de la búsqueda en torno a la orientación actual. El paso es 1/15 de este valor.
    - Se prueban espesores de 50–549 nm en pasos de 1 nm. Se toma el par que minimiza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a: factor de escala óptimo) para las reflexiones que se corresponden con una única reflexión calculada.
    - El grano se inclina hasta la dirección óptima del haz sin cambiar la rotación en el plano. Si al terminar sigue seleccionado el mismo cristal, se actualiza su orientación en la ventana principal y se transfiere el espesor al Simulador de difracción. Cualquier cambio en la estructura cristalina o en las opciones de factores de dispersión y absorción durante el cálculo invalida el resultado.
    - La barra de estado muestra el espesor, la inclinación en mrad, el residuo y, si el resultado se aplica a la ventana principal, el eje de zona. También avisa cuando la mejor inclinación alcanza o supera el ángulo indicado, porque el óptimo podría quedar fuera del rango: ejecute de nuevo el refinamiento (centrado en la orientación refinada) o amplíe el rango.
- **Resultados**: Las mejores coincidencias se muestran con el nombre del cristal, el eje de zona [uvw] y los índices individuales de las reflexiones (hkl). Al seleccionar la fila de un solo grano, también se establecen su cristal y su orientación en la ventana principal. Mientras la ventana principal tenga ediciones no registradas en la lista, el cristal no se cambia, y la orientación solo se establece cuando el cristal de esa ventana es el mismo que el identificado. Si todas las reflexiones pertenecen a una misma zona, la orientación girada 180° alrededor del eje de zona (índices de signo opuesto) coincide igual de bien; se muestran ambas, salvo que sean equivalentes por simetría.

---

## Véase también

- [Spot ID v1](10-spot-id.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Ventana principal](0-main-window.md)
- [Atajos de teclado y ratón](21-shortcuts.md)
