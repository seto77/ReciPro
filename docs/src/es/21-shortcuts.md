# Atajos de teclado y ratón

ReciPro asocia muchas funciones a **combinaciones de teclas** y a **botones del ratón combinados con teclas modificadoras** — cosas que no son visibles en un botón ni en un menú. Esta página las recopila todas en un solo lugar. La página de cada ventana también repite sus atajos cerca del principio.

<kbd>F1</kbd> funciona en **cada** ventana y abre la página de esa ventana en este manual en línea.

---

## Atajos de inicio, rotación del cristal y captura de la interfaz

Los atajos para girar el cristal se registran en la [ventana principal](0-main-window.md) y siguen activos cuando el foco está en el Visor de estructura, el Estereograma, el Simulador de difracción o Spot ID v1.

| Atajo | Acción |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de flecha | Girar el cristal un paso en esa dirección (mantenga dos flechas para una diagonal) |
| Mantener <kbd>CTRL</kbd> mientras se inicia ReciPro | Iniciar con OpenGL desactivado (recuperación ante problemas gráficos; solo para ese inicio, no se guarda) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> (en cualquier ventana) | Abrir la herramienta (experimental) de captura de la GUI para la ventana activa |

### Cuadros de entrada numérica

La mayoría de los campos numéricos de todas las ventanas se comportan del mismo modo.

| Atajo | Acción |
|----------|--------|
| <kbd>↑</kbd> / <kbd>↓</kbd> (con el campo enfocado y los botones de giro visibles) | Aumentar / disminuir el valor un paso, exactamente igual que los botones de giro |
| <kbd>ENTER</kbd> | Confirmar el valor escrito |
| <kbd>SHIFT</kbd>+<kbd>ENTER</kbd> o <kbd>CTRL</kbd>+<kbd>ENTER</kbd> | Evaluar la expresión aritmética escrita y sustituirla por el resultado |

---

## Modelos de interacción compartidos

Casi toda vista interactiva en ReciPro pertenece a una de tres familias. Conocer la familia indica el comportamiento de arrastre/zoom sin tener que memorizar cada ventana.

### Vistas 3-D de OpenGL { #3d }

Usadas por el [Visor de estructura](5-structure-viewer.md), la [Geometría de rotación](4-rotation-geometry.md), la esfera 3-D del [Estereograma](6-stereonet.md), las [Trayectorias electrónicas](8-electron-trajectory.md) y las vistas de geometría / master-pattern de [EBSD](12-ebsd-simulation.md).

| Acción | Resultado |
|--------|--------|
| Arrastrar con el botón izquierdo | Rotar — trackball cerca del centro, giro en el plano cerca del borde |
| Arrastrar con el botón derecho arriba/abajo, o rueda del ratón | Zoom |
| Arrastrar con el botón central | Desplazar (solo donde está habilitado) |
| <kbd>CTRL</kbd> + arrastrar con el botón derecho arriba/abajo | Cambiar la distancia de la cámara (solo en modo perspectiva) |
| <kbd>CTRL</kbd> + doble clic derecho | Alternar entre proyección ortográfica / perspectiva |

Algunas ventanas pueden desactivar el desplazamiento o el zoom (por ejemplo, en las Trayectorias electrónicas y en las vistas 3-D de EBSD el desplazamiento está desactivado).

### Vistas de patrón de difracción { #pattern }

Se usan en el patrón del [Simulador de difracción](7-diffraction-simulator/index.md), el patrón de Kikuchi de [EBSD](12-ebsd-simulation.md) y el [Estereograma](6-stereonet.md) 2D. **Al arrastrar se gira el propio cristal** y todas las ventanas vinculadas se actualizan a la vez. Arrastrar con el botón izquierdo en la vista 3D principal del Visor de estructura también cambia la orientación del cristal.

| Acción | Resultado |
|--------|--------|
| Arrastrar con el botón izquierdo cerca del centro | Inclinar el cristal |
| Arrastrar con el botón izquierdo en la zona exterior | Girar el cristal alrededor del eje de visión/haz |
| Rueda del ratón arriba / abajo | Acercar el zoom (×2) / alejarlo (×1/2) en el cursor |
| Clic derecho | Alejar el zoom (×1/1.2) |
| Arrastrar un recuadro con el botón derecho | Acercar el zoom a la región seleccionada |
| Arrastrar con el botón central | Desplazar |

<!-- 261124Cl 作者の決定: ステレオネットと EBSD の菊池パターンにもホイールズームを付け、右クリックの縮小率を全表示で 1/1.2 に揃えた -->El patrón del Simulador de difracción, el Estereograma y el patrón de Kikuchi de EBSD se amplían o reducen con la rueda del ratón, normalmente con el centro en el cursor. En el Simulador de difracción, el centro permanece fijo si se marca **Fijar**. No hay zoom con las teclas <kbd>+</kbd> / <kbd>-</kbd>.

### Vistas de imagen { #image }

Usadas por los paneles de resultados de [HRTEM/STEM](9-hrtem-stem-simulator/index.md), la imagen de [Spot ID v2](11-spot-id-v2.md) y el master pattern 2-D de [EBSD](12-ebsd-simulation.md).

| Acción | Resultado |
|--------|--------|
| Arrastrar con el botón izquierdo / central | Desplazar |
| Rueda del ratón arriba / abajo | Acercar el zoom (×2) / alejarlo (×1/2) en el cursor |
| Arrastrar un recuadro con el botón derecho | Acercar el zoom a la región seleccionada |
| Clic derecho / doble clic derecho | Alejar el zoom (×1/1.2) |

---

## Referencia por ventana

### 0. Ventana principal
[Abrir página →](0-main-window.md) · además de los atajos de inicio, rotación del cristal y captura de la interfaz indicados arriba.

| Atajo | Acción |
|----------|--------|
| Arrastrar con el botón izquierdo el widget de orientación (abajo a la izquierda) | Rotar el cristal |
| Doble clic derecho en el widget de orientación | Copiar la imagen del widget al portapapeles |
| Un clic / doble clic en un botón de función | Activar/desactivar esa ventana / forzarla al primer plano |
| Clic derecho en un cristal de la lista | Menú contextual (Cambiar nombre / Exportar como CIF / Duplicar / Eliminar) |
| Doble clic en la etiqueta del índice de eje de zona (`[u v w]`) | Mostrar / ocultar el cuadro max-UVW |
| Soltar un archivo | Cargar una lista de cristales (`.xml`, `.out`) o un cristal (`.cif`, `.amc`) <!-- 261105Cl 監査: .cdb2 を外した (ドロップを受け付けない) --> |

### 1. Base de datos de cristales
[Abrir página →](1-crystal-database.md)

| Atajo | Acción |
|----------|--------|
| <kbd>ENTER</kbd> en un campo de búsqueda | Ejecutar la búsqueda |
| Clic en una fila de resultados | Cargar ese cristal |
| Clic en un elemento de la ventana emergente **Tabla periódica** | Recorrer su filtro: *puede incluir o no* → *debe incluir* → *debe excluir* |

### 2. Información de simetría · 3. Interacción del haz
La Información de simetría no tiene combinaciones especiales de teclas/ratón. En la Interacción del haz, además de <kbd>F1</kbd> y los botones **Copiar**, el cursor vertical del gráfico **Factores de dispersión** se puede arrastrar para leer el valor de cada elemento.
[Simetría →](2-symmetry-information.md) · [Interacción del haz →](3-beam-interaction.md)

### 4. Geometría de rotación
[Abrir página →](4-rotation-geometry.md) — seis [vistas 3-D](#3d) **vinculadas**; rotar cualquiera de ellas rota las seis a la vez. Las pequeñas vistas *Axes* / *Objects* tienen el zoom y el desplazamiento desactivados.

### 5. Visor de estructura
[Abrir página →](5-structure-viewer.md) — la vista principal es una [vista 3-D](#3d).

| Atajo | Acción |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copiar la imagen renderizada al portapapeles |
| Doble clic izquierdo en un átomo | Mostrar coordenadas, distancias a los átomos cercanos y ángulos de enlace |
| Arrastrar con el botón izquierdo el gizmo de ejes cristalográficos | Rotar el modelo (sin giro en el plano) |
| Arrastrar con el botón izquierdo el gizmo de luz | Cambiar la dirección de iluminación |

### 6. Estereograma
[Abrir página →](6-stereonet.md) — la red 2-D es una [vista de patrón de difracción](#pattern); la esfera 3-D opcional es una [vista 3-D](#3d).

| Atajo | Acción |
|----------|--------|
| Doble clic izquierdo en la red | Alternar entre proyección de **Planos** y de **Ejes** |
| Mover el ratón sobre la red | Leer el (hkl)/[uvw] bajo el cursor |

### 7. Simulador de difracción
[Abrir página →](7-diffraction-simulator/index.md) — el patrón es una [vista de patrón de difracción](#pattern).

| Atajo | Acción |
|----------|--------|
| Rueda del ratón arriba / abajo | Acercar (×2) / alejar (×1/2) el zoom, recentrando la vista en la posición del cursor (en el centro fijo cuando la casilla **Fijar** del centro está activada) |
| Doble clic izquierdo en una reflexión | Mostrar los detalles de la reflexión (índice, *d*, factor de estructura, error de excitación) |
| <kbd>CTRL</kbd> + arrastrar con el botón central | Mover el centro del detector (cuando se muestra el área del detector) |
| Doble clic derecho en la barra de estado | Copiar un resumen de texto de los ajustes actuales |
| Doble clic derecho en un botón de capa activa (Puntos / Líneas de Kikuchi / Anillos de Debye / Escala) | Hacer parpadear esa capa |
| Doble clic izquierdo en el estereograma — ventana **Simulación de portamuestras TEM** | Fijar la inclinación del portamuestras en ese punto |
| Teclas de flecha — ventana **Simulación de portamuestras TEM** | Avanzar la inclinación del portamuestras por pasos (marque primero **Activar teclas de flecha**; solo mientras la ventana del portamuestras está activa) <!-- 261106Cl 作者の決定 D25 --> |
| Soltar `.prm` / imagen — **Geometría del detector**, o `.txt` — **Compresión dinámica** | Cargar esos datos |

### 8. Trayectorias electrónicas
[Abrir página →](8-electron-trajectory.md) — una [vista 3-D](#3d) con el desplazamiento desactivado.

### 9. Simulador HRTEM / STEM
[Abrir página →](9-hrtem-stem-simulator/index.md) — los paneles de resultados son [vistas de imagen](#image) y se desplazan/escalan juntos.

| Atajo | Acción |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>C</kbd> (con la cuadrícula de imágenes enfocada) | Copiar la(s) imagen(es) al portapapeles como metarchivo |
| <kbd>CTRL</kbd> + arrastrar un recuadro con el botón derecho | Seleccionar un área rectangular |
| Doble clic izquierdo en un panel | Maximizar ese panel / restaurar la cuadrícula (disposiciones de varios paneles) |

### 10. Spot ID v1
[Abrir página →](10-spot-id.md) — no hay vista de imagen (la geometría de las reflexiones se introduce como números).

| Atajo | Acción |
|----------|--------|
| Doble clic en una fila de la lista de resultados | Seleccionar ese cristal y rotarlo al eje de zona correspondiente |

### 11. Spot ID v2
[Abrir página →](11-spot-id-v2.md) — la imagen es una [vista de imagen](#image) con edición de spots superpuesta.

| Atajo | Acción |
|----------|--------|
| Doble clic izquierdo en la imagen | Añadir un spot (ajustado al pico) |
| <kbd>CTRL</kbd> + doble clic izquierdo | Añadir un spot y marcarlo como el haz directo (000) |
| Clic izquierdo en un spot | Seleccionar el spot más cercano |
| <kbd>CTRL</kbd> + clic derecho en un spot | Eliminar el spot más cercano |
| <kbd>CTRL</kbd> + teclas de flecha | Desplazar el spot seleccionado un píxel de pantalla |
| Mantener <kbd>SHIFT</kbd> y hacer clic izquierdo en tres spots sucesivamente | Medir el ángulo en la imagen (extremo → vértice → extremo); <kbd>ESC</kbd> lo borra |
| Doble clic en el encabezado de fila de un spot | Acercar el zoom a ese spot (×2) |

### 12. Simulación EBSD
[Abrir página →](12-ebsd-simulation.md) — el patrón de Kikuchi es una [vista de patrón de difracción](#pattern); las vistas 3-D son [vistas 3-D](#3d) (desplazamiento desactivado); el master pattern 2-D es una [vista de imagen](#image).

| Atajo | Acción |
|----------|--------|
| Doble clic en el patrón de Kikuchi | Elegir la subcelda del detector bajo el cursor y mostrar sus estadísticas |
| Con la selección **Zone axis** activada: doble clic izquierdo / clic izquierdo / <kbd>CTRL</kbd> + clic derecho sobre el patrón | Añadir un punto de eje de zona / seleccionar el punto situado a menos de 5 píxeles de pantalla / eliminar el punto situado a menos de 5 píxeles de pantalla (las mismas combinaciones que la edición de spots en [Spot ID v2](#11-spot-id-v2)) | <!-- 261124Cl 作者の決定で変更 (旧: CTRL + 左ダブルクリックで削除、SHIFT + 左ダブルクリックで選択) -->

### 20. Macro
[Abrir página →](20-macro/index.md)

| Atajo | Acción |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Guardar el texto del editor en la macro seleccionada si el campo de nombre coincide con el nombre de esa macro |
| <kbd>F10</kbd> | Avanzar un paso (durante la ejecución paso a paso) |
| Doble clic en una fila de la lista de ayuda de funciones | Insertar la firma de esa función en el cursor |
| Soltar un archivo `.mcr` sobre la ventana | Cargarlo en el editor y añadirlo a la lista de macros (el nombre del archivo pasa a ser el nombre de la macro) |
