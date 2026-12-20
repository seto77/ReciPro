# Spot ID v2

**Spot ID v2** detecta, ajusta e indexa reflexiones de difracción sobre una imagen experimental de difracción. [Spot ID v1](10-spot-id.md) (el antiguo TEM ID), en cambio, toma la geometría de las reflexiones como entrada numérica.

![Spot ID v2](../assets/cap-es-auto/FormSpotIDV2.png)

---

## Atajos de teclado y ratón

La lista de reflexiones se construye directamente sobre la imagen cargada. El panel de imagen utiliza la [navegación de vista de imagen](21-shortcuts.md) estándar de ReciPro para desplazar/hacer zoom; para la edición de reflexiones se añaden las combinaciones siguientes.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Doble clic izquierdo sobre la imagen | Añadir una reflexión en ese punto (con ajuste de pico) |
| <kbd>CTRL</kbd> + doble clic izquierdo | Añadir una reflexión y marcarla como el haz directo (000) |
| Clic izquierdo sobre una reflexión | Seleccionar la reflexión más cercana |
| <kbd>CTRL</kbd> + clic derecho sobre una reflexión | Eliminar la reflexión más cercana |
| <kbd>CTRL</kbd> + teclas de flecha | Desplazar la reflexión seleccionada un píxel de pantalla |
| Mantener <kbd>SHIFT</kbd> y hacer clic izquierdo en tres reflexiones sucesivamente | Medir el ángulo en la imagen: extremo → vértice → extremo (p. ej. ∠6–0–8). Se dibujan líneas, un arco y el valor en la imagen, y el valor (∠6–0–8 = 89.73°) aparece en la barra de estado. <kbd>SHIFT</kbd> + clic izquierdo en otra reflexión inicia una nueva medición; <kbd>ESC</kbd> la borra |
| Arrastrar con izquierdo / con central (área vacía) | Desplazar la imagen |
| Rueda del ratón | Acercar/alejar el zoom en el cursor |
| Arrastrar con derecho un recuadro | Acercar el zoom a la región seleccionada |
| Clic derecho / doble clic derecho | Reducir la ampliación (×1/1,2 por clic, dos veces en un doble clic) |
| Doble clic en el encabezado de fila de una reflexión (tabla) | Hacer zoom a esa reflexión (×2) |

El menú **Atajos de teclado** de esta ventana también muestra estas combinaciones.

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Menú Archivo

Abra una imagen de difracción con **Cargar...**. Use **Guardar** para guardar la imagen que ve en pantalla en formato PNG o como metarchivo mejorado (EMF). **Copiar** la coloca en el portapapeles como mapa de bits o como metarchivo mejorado. También puede arrastrar y soltar imágenes para cargarlas. Se admiten imágenes TIFF sin comprimir o con compresión LZW, Deflate (zip) o PackBits. Si el archivo DM3/DM4 de Gatan está calibrado en nm⁻¹, se seleccionan los electrones como radiación y se leen del archivo el voltaje de aceleración y el tamaño de píxel (nm⁻¹). En este caso no hace falta la longitud de cámara.

**Guardar ▸ Candidate list (CSV)...** exporta los candidatos de orientación hallados por la indexación y **Copiar ▸ Candidate list (TSV)** coloca la misma tabla en el portapapeles: una fila por candidato × grano, con el rango, el índice del grano, el nombre del cristal, los ángulos de Euler ZXZ (°), los nueve elementos de la matriz de rotación, el residuo cuadrático medio (nm⁻²), el número de puntos asignados y las asignaciones punto → (hkl). El CSV usa siempre el punto como separador decimal; el TSV se pega directamente en una hoja de cálculo.

---

## Óptica

![Óptica](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Fuente incidente

Seleccione el tipo de radiación (rayos X / electrones / neutrones) y ajuste la energía o la longitud de onda.

### Longitud de cámara / Tamaño de píxel

La longitud de cámara (mm) y el tamaño de píxel del detector (mm o nm⁻¹). Cuando se carga un archivo DM de Gatan calibrado en nm⁻¹, el tamaño de píxel (nm⁻¹) se lee del encabezado del archivo y la longitud de cámara no se utiliza (la casilla de la longitud de cámara se desactiva mientras la unidad es nm⁻¹). Al cambiar la longitud de onda, la longitud de cámara o la unidad del tamaño de píxel, se conservan las posiciones de las reflexiones (píxeles) y se recalculan sus distancias *d* con la nueva calibración.

La posición de la ventana y la calibración (fuente, energía, longitud de cámara, y la unidad y el valor del tamaño de píxel) se conservan para el próximo inicio; al abrir un archivo de imagen que contiene una calibración, esta las sobrescribe. <!-- 261105Cl 監査: NumericBoxPixelSize_ValueChanged (8860d40)、FormMain.cs の保存・復元 (dc42de3) -->

**Mostrar anillos de Debye** (desactivado por defecto) dibuja los anillos de Debye de todos los cristales seleccionados en la ventana principal —cada cristal en su propio color cuando hay varios seleccionados—, centrados en la reflexión directa y con la calibración actual (longitud de onda, longitud de cámara, tamaño de píxel); no se dibujan los anillos de las reflexiones prohibidas por las reglas de extinción. **Mostrar círculos guía** (activado por defecto) dibuja círculos guía sobre el patrón. <!-- 261106Cl 作者の決定 I10 -->

---

## Información de la reflexión

![Información del punto](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Detectar & ajustar puntos** busca candidatos en los mínimos locales negativos del laplaciano de la imagen y ajusta cada pico.
- **Número**: El número máximo de reflexiones que se detectarán.
- **Vecino más cercano  >** fija la distancia en píxeles para descartar duplicados. Durante la detección se rechazan los candidatos a una distancia menor o igual que el umbral. Tras el ajuste se eliminan los duplicados separados por una distancia estrictamente menor.
- **Rango de ajuste (radio)**: El radio (px) de la región circular utilizada para ajustar el pico de cada reflexión. Los píxeles dentro de este círculo se ajustan con una función pseudo-Voigt.
- **Aplicar a todos**: Establece el radio de ajuste de todas las reflexiones al valor actual de **Rango de ajuste (radio)**.
- **Eliminar / Borrar todo**: Eliminar la reflexión seleccionada o todas las reflexiones detectadas.
- **Guardar** / **Copiar**: Guardar la tabla de reflexiones en un archivo CSV o copiarla al portapapeles como texto separado por tabulaciones. Ambos funcionan incluso con una sola reflexión. El CSV usa siempre el punto como separador decimal y puede volver a leerse con **Archivo ▸ Cargar...** (antes hay que cargar una imagen; las reflexiones se añaden a las que ya están en la lista). Desde la v.4.955 la primera línea del CSV empieza por `Direct_v2` (`Direct_v2_mixed` si la tabla contiene manchas leídas de un archivo antiguo); las versiones anteriores de ReciPro no pueden leer estos archivos. Los CSV de versiones anteriores (primera línea `Direct,`) se pueden seguir cargando, pero sus A y η conservan la definición antigua (no se convierten; vuelva a ajustar las manchas para comparar intensidades). <!-- 261126Cl 作者の決定 11-26 (CSV の識別子) --> <!-- 261105Cl 監査: GetSpotListText / readCSV (7f65908) -->
- **Reajustar todo**: Vuelve a ajustar las posiciones e intensidades de todas las reflexiones detectadas.
- **Símbolos** / **Números**: Muestran símbolos / números sobre las reflexiones observadas (ambos activados por defecto).
- **Ajuste global** ajusta un modelo de fondo a toda la imagen tomando como referencia el punto del haz directo (000), que debe haberse asignado antes. Una vez sustraído el fondo, recalcula las intensidades integradas sin cambiar las posiciones ni las formas de los puntos (experimental).
- **Donut**: Aplica una sustracción de fondo en forma de anillo (experimental); el cuadro contiguo establece la anchura (px) del anillo alrededor de cada reflexión cuyo promedio se resta como fondo local.
- **Detalles punto**: Cuando está activado, se abre una ventana que muestra información detallada sobre la reflexión seleccionada actualmente.
- **Detalles función** (desactivado al abrir la ventana): Muestra una figura de la función pseudo-Voigt bidimensional y sus parámetros (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y) utilizados en la tabla de reflexiones. Para un pico ajustado, A es la integral de la función pseudo-Voigt en todo el plano tras restar el fondo. **Ajuste global** y **Donut** sustituyen A por la suma de las intensidades de los píxeles de una región circular una vez restado el fondo. En la función ajustada, A es la intensidad integrada total y η es la fracción del área que corresponde a la componente lorentziana (0–1). Esta normalización se introdujo en la v.4.955 (las versiones anteriores usaban otra escala para A y η). <!-- 261126Cl 作者の決定 11-26 (2D 擬 Voigt の正規化) -->

![Details of the spot](../assets/cap-es-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-es-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identificar reflexiones**: Ejecuta el algoritmo de indexación para encontrar el cristal y el eje de zona que mejor coinciden. Mientras se ejecuta, un botón **Detener** ocupa su lugar e interrumpe la búsqueda. Necesita una imagen cargada, al menos dos reflexiones y al menos un cristal seleccionado en la lista de cristales de la ventana principal; si falta algo, un mensaje indica qué. Mientras Spot ID v2 está abierto, la lista de cristales de la ventana principal admite la selección múltiple. El cristal seleccionado en la ventana principal se usa con los valores que se están editando allí (como en el simulador de difracción). <!-- 261105Cl 監査: buttonIdentifySpots_Click (494ef52)、FormMain.cs の複数選択 (4020433) -->
- **Error admisible**: Tolerancia relativa del espaciado interplanar, en % (0.1–10, por defecto 2). Si se introduce *p* %, la tolerancia angular entre reflexiones es de ½ arcsin(*p*/100) rad (aproximadamente 0,573° para el valor por defecto del 2 %).
- **Ignorar reflexiones prohibidas** (desactivado por defecto; solo difracción de electrones): Cuando está activado, todas las reflexiones sistemáticamente ausentes, incluidas las prohibidas por ejes helicoidales y planos de deslizamiento, se excluyen de las reflexiones candidatas. Cuando está desactivado, solo se excluyen las ausencias debidas al centrado de la red (I, F, A, B, C, R), de modo que las reflexiones prohibidas por ejes helicoidales o planos de deslizamiento que pueden aparecer por difracción múltiple siguen siendo candidatas. Para rayos X y neutrones siempre se excluyen todas las reflexiones ausentes (tratamiento cinemático); la casilla se muestra entonces marcada y atenuada, y vuelve a su estado anterior cuando la fuente vuelve a ser de electrones. <!-- 261106Cl 作者の決定 I4 -->
- **Grano único / Múltiples granos**: Buscar una única orientación (monocristal) o varias orientaciones (una región policristalina / multigrano). Para varios granos, **Núm. máx. de granos** establece el límite superior del número de granos que se buscarán.
- **Mostrar eje de zona** / **Mostrar símbolo** / **Mostrar etiqueta**: Superponen el eje de zona y los símbolos / etiquetas de índices de las reflexiones calculadas.
- **Refinar espesor & dirección (solo para SAED)**: Solo funciona con **Electrones** como fuente (en caso contrario, la barra de estado lo indica y no se calcula nada). <!-- 261105Cl 監査: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted (ed018ca) --> Refina el espesor de la muestra (nm) y la dirección del haz del grano seleccionado comparando las intensidades observadas de las reflexiones con cálculos dinámicos (ondas de Bloch). **Ondas difractadas** (1–2048, por defecto 400) fija el número solicitado de haces. **Rango angular de búsqueda** (mrad, 1–10, por defecto 2) fija el radio angular nominal de la búsqueda. El refinamiento no se puede interrumpir (el botón **Detener** pertenece solo a **Identificar reflexiones**). La ventana permanece desactivada hasta que termina. Se prueban espesores de 50–549 nm (en pasos de 1 nm) y direcciones de incidencia en una región circular de una malla cuadrada centrada en la orientación actual del grano (paso = 1/15 del rango de búsqueda), y se toma el par que minimiza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² para las reflexiones indexadas que se corresponden con una única reflexión calculada (a es el factor de escala óptimo). Al inicio, el grano seleccionado debe corresponder al cristal de la ventana principal. El grano se inclina hasta la dirección óptima del haz sin cambiar la rotación en el plano. Si al terminar sigue seleccionado el mismo cristal, se actualiza su orientación en la ventana principal y se transfiere el espesor al Simulador de difracción. Cualquier cambio en la estructura cristalina o en la opción de absorción durante el cálculo invalida el resultado. La barra de estado muestra el espesor, la inclinación en mrad y el residuo. Si el resultado se aplica a la ventana principal, también muestra el eje de zona. Cuando la mejor inclinación encontrada alcanza o supera el ángulo indicado, la barra de estado avisa de que el óptimo podría quedar fuera del rango. Pulse de nuevo el botón (la búsqueda se centra entonces en la orientación refinada) o amplíe el rango. <!-- 261105Cl 方位の精密化の実装に合わせて追記 (根拠: FormSpotIDV2.cs: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted) -->
- **Results**: Las mejores coincidencias se muestran con el nombre del cristal, el eje de zona [uvw] y los índices individuales de las reflexiones (hkl). Al seleccionar la fila de un solo grano, también se selecciona su cristal en la ventana principal y se establece esa orientación. El cristal no se cambia mientras la ventana principal tenga ediciones no registradas en la lista, y la orientación solo se establece cuando el cristal de la ventana principal es el mismo que el identificado. <!-- 261105Cl 監査: bindingSourceGrains_CurrentChanged (I11) -->

---

## Véase también

- [Spot ID v1](10-spot-id.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Ventana principal](0-main-window.md)
- [Atajos de teclado y ratón](21-shortcuts.md)
