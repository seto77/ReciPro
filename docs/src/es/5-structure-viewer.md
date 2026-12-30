# Visor de estructura

El **Visor de estructura** dibuja la estructura del cristal seleccionado como una imagen tridimensional usando OpenGL.

![Visor de estructura](../assets/cap-es-auto/FormStructureViewer.png)

---

## Atajos de teclado y ratón

La vista 3D principal usa la [navegación de vista OpenGL](21-shortcuts.md) estándar de ReciPro. Un arrastre con el botón izquierdo actúa de forma distinta en los dos pequeños gizmos: la caja de **ejes cristalinos** (abajo a la izquierda) y la caja de **dirección de la luz** (arriba a la izquierda).

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copiar la imagen renderizada al portapapeles |
| Arrastrar con el botón izquierdo en la vista principal | Rotar el modelo |
| Doble clic izquierdo sobre un átomo | Mostrar las coordenadas del átomo pulsado y las distancias y ángulos de enlace de los vecinos que lo rodean (solo pueden seleccionarse los átomos mostrados) |
| Arrastrar con el botón derecho arriba/abajo, o rueda del ratón | Zoom |
| Arrastrar con el botón central | Desplazamiento |
| <kbd>CTRL</kbd> + arrastrar con el botón derecho arriba/abajo | Cambiar la distancia de la cámara (solo en modo perspectiva) |
| <kbd>CTRL</kbd> + doble clic derecho | Alternar entre proyección ortográfica y perspectiva |
| Arrastrar con el botón izquierdo el gizmo de **ejes cristalinos** | Rotar el modelo (sin giro en el plano) |
| Arrastrar con el botón izquierdo el gizmo de **luz** | Cambiar la dirección de iluminación |

<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de flecha también rota el cristal (véase la [ventana principal](0-main-window.md#keyboard-mouse-shortcuts)).

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Área principal

La estructura cristalina en 3D, dibujada junto con el indicador de dirección de la luz (arriba a la izquierda), el indicador de ejes cristalinos (abajo a la izquierda) y la leyenda de átomos (a la derecha).

- **Tamaño (An×Al)** (parte superior derecha de la ventana): el tamaño en píxeles de la vista 3D. La ventana se redimensiona en consecuencia, y las imágenes guardadas y copiadas tienen ese tamaño.
- **ProjWidth**: el ancho de la vista proyectada en nm. Un valor menor acerca el zoom; permanece sincronizado con el zoom por arrastre con el botón derecho / rueda del ratón.

---

## Barra de menús

![Barra de menús](../assets/cap-es-auto/FormStructureViewer.panelTop.menuStrip1.png)

### Menú Archivo

| Elemento de menú | Descripción |
|------------------|-------------|
| Guardar imagen ▸ Imagen principal / Leyenda / Ejes cristalinos / Dirección de la luz | Guardar como PNG la vista principal, la leyenda de átomos o uno de los indicadores |
| Copiar imagen al portapapeles ▸ Imagen principal / Leyenda / Ejes cristalinos / Dirección de la luz | Copiar la imagen (Ctrl+Shift+C copia la vista principal) |
| Guardar vídeo ▸ Imagen principal / Ejes cristalinos | Guardar como MP4 un vídeo de rotación/traslación de la vista principal o del indicador de ejes cristalinos (velocidad, duración, fps, calidad, etc.) |
| Exportar modelo 3D (3MF/STL/GLB)... | Exportar la estructura mostrada para imprimirla en 3D o verla en pantalla |

Menú **Herramientas**: **Me gusta VESTA** (igual que el botón *Como Vesta* de la barra de herramientas) y **Enable DDP** (muestra/oculta la entrada *Dual Depth Peeling* del [Modo de transparencia](#modo-de-transparencia)).

Menú **Atajos de teclado**: una lista de los atajos de teclado y ratón.

**Guardar vídeo** abre el cuadro de diálogo de configuración de película que se muestra a continuación. Una película puede rotar la vista, trasladar el centro de proyección o hacer ambas cosas a la vez — marque **Rotación** y/o **Traslación**:

- **Rotación**: rota la vista a la velocidad **Velocidad** (°/s; los valores negativos invierten el sentido) alrededor de la **Proyección actual** (dirección de inclinación elegida con los botones de flecha), un **Índice de dirección** [uvw], o la normal de un **Plano reticular** (hkl). El eje se toma de la orientación del cristal en el momento de pulsar **OK**. Con los índices de Miller–Bravais activados, solo **Plano reticular** usa cuatro índices.
- **Traslación**: mueve el centro de proyección a lo largo del **Índice de dirección** [uvw] a la velocidad **Velocidad** (periodos de red por segundo). Solo aparece cuando el cuadro de diálogo se abre desde el Visor de estructura y, mientras está habilitada, **Índice de dirección** es el único modo de dirección disponible.

Establezca la duración de la película (**Duración**), la frecuencia de fotogramas (**FPS**, 1–120), la calidad del codificador (**Calidad**, 1–100; los valores más altos producen un archivo más grande) y el códec (**H264** / **H265**), y pulse **OK** para generar un archivo MP4. **Incluir fotograma final** añade un fotograma adicional en t = Duración. La lista de velocidad de codificación no tiene actualmente ningún efecto sobre la codificación.

![Cuadro de diálogo de configuración de película](../assets/cap-es-auto/FormMovie.png)

#### Exportar modelo 3D (3MF/STL/GLB)

Exporta la estructura mostrada para imprimirla en 3D (3MF o STL) o verla en pantalla (GLB). Solo se exportan sólidos cerrados: átomos (esferas y elipsoides), enlaces (cilindros) y poliedros de coordinación. Las etiquetas de los átomos, los planos límite, los planos reticulares y los símbolos de los elementos de simetría no se exportan. El armazón de la celda elemental se exporta como cilindros (con esferas en los vértices) solo si activa la opción indicada más abajo. **Recortar objetos en los planos límite** no se aplica: los objetos que cruzan los planos límite se exportan enteros.

![Cuadro de diálogo Exportar modelo 3D](../assets/cap-es-auto/FormExport3DModel.png)

En la parte superior del cuadro de diálogo se indican el número de objetos y triángulos y el tamaño real del modelo (**Tamaño del modelo**, nm).

**Escala** : cómo se decide el tamaño de salida

- **Dimensión máxima** : escala el modelo automáticamente para que su arista más larga (incluidos los cilindros de los armazones de aristas de la celda y de los poliedros) alcance la longitud indicada (5–500 mm, 80 mm de forma predeterminada).
- **Escala fija** : indica la escala (mm/nm) directamente. Sirve para construir varios cristales a la misma escala y poder colocarlos uno al lado del otro.
- La línea inferior muestra la escala resultante y las dimensiones del modelo exportado (**Tam. salida**, mm).

**Incluir** : elementos que se incorporan al modelo exportado

- **Átomos** / **Enlaces** / **Poliedros** : solo pueden seleccionarse los tipos que se muestran en ese momento. Un tipo desmarcado queda fuera de la exportación, pero permanece en pantalla.
- **Poliedros: caras** / **aristas,  Ø:** : exporta los poliedros de coordinación como cuerpos macizos con caras o como un armazón de aristas (cilindros más esferas en los vértices, 2.0 mm (3MF/STL) de forma predeterminada) que deja visibles los átomos del interior.
- **rejilla calada:** **Ø barra:** / **paso:** : el armazón de aristas más una rejilla de barras finas en cada cara (diámetro de barra 0.8–5.0 mm, 1.2 mm de forma predeterminada; paso 1.5–20 mm, 5.0 mm de forma predeterminada).
- **Aristas de celda (cil.),  Ø:** : incluye el armazón de la celda elemental, sustituido por cilindros del diámetro indicado (2.4 mm (3MF/STL) de forma predeterminada). Esta casilla está marcada por defecto siempre que se muestra el armazón de la celda.

**Imprimibilidad** : idoneidad para la impresión

- **Engrosar enlaces bajo:** : los enlaces más finos que el diámetro indicado (1.2 mm de forma predeterminada) en el modelo exportado se engrosan hasta ese diámetro para que no se rompan. Si está desactivado y algún enlace es demasiado fino, aparece una advertencia en rojo.

**Formato** : formato de archivo

- **STL (un color)** : un STL binario de un solo color.
- **3MF (coloreado por elemento)** : 3MF con las piezas coloreadas por elemento; los nombres de color llevan los nombres de los elementos.
- **GLB (glTF: colores, transparencia; PowerPoint, web, RA)** : un modelo glTF con colores y transparencia, exportado en la orientación actual para PowerPoint, la web o la realidad aumentada. Se desactivan los ajustes de **Imprimibilidad**. Al elegir GLB, los diámetros predeterminados de las aristas de la celda y de los poliedros cambian a 0,6 mm; los valores introducidos se conservan.

**Guardar...** pide el nombre del archivo. Tras la exportación, el número de triángulos, las dimensiones del modelo exportado y la escala se registran en el cuadro de información de la parte inferior izquierda.

---

## Menú de pestañas

### Límites definidos por la celda

Especifica el intervalo de dibujo del cristal. Los botones de opción de la parte superior cambian entre dos modos.

![Pestaña Límites](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

El intervalo de dibujo se indica en coordenadas fraccionarias a lo largo de *a*, *b* y *c* (1 = una celda elemental).

- **Centro**: desplazamiento del centro del intervalo de dibujo respecto al [Centro de proyección](#centro-de-proyección) (los valores positivos lo mueven hacia +*a*, +*b*, +*c*). El intervalo dibujado es (centro de proyección + Centro) ± Rango.
- **Rango (±)**: semianchura del intervalo de dibujo. Por ejemplo, 0,5 dibuja una celda elemental a lo largo de ese eje.
- Los **botones de preajuste** de la derecha proporcionan valores de uso frecuente (p. ej. celda 1×1×1, celda 2×2×2).

### Límites definidos por planos cristalinos

![Límites por planos cristalinos](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

El área de dibujo está delimitada por un conjunto de planos cristalinos. Si los planos no definen una región cerrada, ReciPro añade un poliedro casi esférico centrado en el [centro de proyección](#centro-de-proyección) para cerrarla.

#### Lista de límites

Todos los planos límite registrados para el cristal actual. Use **Añadir / Reemplazar / Eliminar** para manipular la lista; la casilla situada más a la izquierda desactiva temporalmente un plano.

> Para guardar los cambios en la lista de cristales, también debe pulsar **Añadir** o **Reemplazar** en la **Ventana principal**. De lo contrario, se pierden cuando vuelva a seleccionar un cristal en la ventana principal. Lo mismo vale para los cambios de los átomos y los enlaces.

#### Índices H k l

Establece el plano límite mediante su índice de Miller. La casilla incluye los planos cristalográficamente equivalentes generados a partir del (*hkl*) seleccionado.

#### Distancia al centro de proy.

La distancia desde el [centro de proyección](#centro-de-proyección) (no desde el origen de la celda) hasta el plano límite, introducida como múltiplo de la distancia interplanar *d* del (*hkl*) seleccionado (casilla **d×**) o en Å (la casilla entre paréntesis). Las dos casillas están vinculadas. Cada plano se sitúa en el lado +**g** del centro de proyección (en el sentido de su normal (*hkl*)), y se dibuja el lado que contiene el centro.

- **Traslación** (Å): desplaza toda la región delimitada por los planos en esa cantidad a lo largo de la normal del (*hkl*) especificado (valores positivos hacia +**g**). También funciona con un solo plano.
- **Dist. máx. (centro proy.)** (Å): radio del poliedro que se añade cuando los planos no encierran una región (véase arriba).
- **Actualizar inmediatamente**: aplica las modificaciones del plano seleccionado sin pulsar **Reemplazar**.

#### Mostrar planos límite / Opacidad

Muestra u oculta los propios planos límite y ajusta su **Opacidad** de 0 (totalmente transparente) a 1 (totalmente opaco).

#### Recortar objetos en los planos límite

Si está marcado, solo se renderiza el interior de los límites; los átomos, enlaces y poliedros que cortan los límites se recortan.

#### Ocultación de los átomos

Desactive el botón **Átomos** de la barra de herramientas. También desaparecen los enlaces y los poliedros, lo que es útil cuando solo es necesario mostrar la celda o los planos reticulares.

### Átomos

![Pestaña Átomos](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Establece los átomos y cómo se dibujan.

#### Lista de átomos

La lista de átomos del cristal. Use **Añadir / Reemplazar / Eliminar** para manipular la lista; la casilla situada más a la izquierda oculta temporalmente un átomo. Guarde los cambios como se describe en [Lista de límites](#lista-de-límites).

#### Elemento y posición

- **Etiqueta**: etiqueta de texto libre para el átomo (se usa en leyendas y descripciones emergentes).
- **Element**: elemento químico / estado de ionización.
- **X, Y, Z**: coordenadas fraccionarias. Números reales entre 0 y 1, o fracciones como `1/2` o `2/3`.
- **Occ**: ocupación, un número real entre 0 y 1.

#### Desplazamiento de origen

![Desplazamiento de origen](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Suma el mismo desplazamiento a las coordenadas fraccionarias de todos los átomos. Pulse un botón de preajuste (por ejemplo, para alternar entre la elección de origen 1 / 2 del mismo grupo espacial), o introduzca (Δx, Δy, Δz) y pulse **Aplicar desplazamiento personalizado**.

#### Apariencia

![Apariencia](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Radio, color y material por átomo.

- **Radius**: radio atómico dibujado.
- **Color** determina el color de la superficie.
- **Material**: propiedades de textura / material utilizadas por el shader de OpenGL.
- **Aplicar al mismo elemento** copia el radio, el color, el material y la visibilidad de la etiqueta a todos los átomos del mismo elemento.

### Enlaces y poliedros

![Pestaña Enlaces y poliedros](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Define los enlaces y los poliedros de coordinación.

#### Lista de enlaces

Todas las reglas de enlace/poliedro registradas para el cristal. Use **Añadir / Reemplazar / Eliminar**; la casilla situada más a la izquierda desactiva temporalmente una entrada. Guarde los cambios como se describe en [Lista de límites](#lista-de-límites).

#### Propiedad del enlace

- **Mostrar enlaces**: dibuja los enlaces de esta regla (la casilla situada sobre los ajustes de enlace).
- **Átomos enlazantes** **(centro)** - **(vértice)**: especies elementales en los dos extremos del enlace; en un poliedro, el átomo central y los átomos de los vértices.
- **Longitud entre** … **-** … (Å): límites inferior y superior de la longitud de enlace.
- **Radius** (Å): grosor dibujado del enlace (radio del cilindro).
- **Opacidad**: opacidad del enlace (0 = transparente, 1 = opaco).

#### Propiedad del poliedro

- **Mostrar poliedro**: cuando está marcado, se dibuja el poliedro definido por el enlace actual (solo si el conjunto centro/vértice es geométricamente válido).
- **Mostrar enlaces internos**: con **Mostrar poliedro** activado, dibuja los enlaces del centro a los vértices (requieren también **Mostrar enlaces**).
- **Mostrar átomo central**: muestra/oculta el átomo central.
- **Mostrar átomos de vértice**: muestra/oculta los átomos de los vértices. Un átomo central o de vértice oculto se dibuja de todos modos cuando otro poliedro mostrado lo muestra, o cuando es el extremo de un enlace de una definición sin poliedro.
- **Opacidad**: opacidad de las caras (0 = transparente, 1 = opaco).
- **Mostrar aristas**: dibuja las aristas que conectan los vértices.
- **Anchura**: ancho de línea de las aristas en píxeles (1–5). Los valores inferiores a 1 guardados por versiones anteriores se dibujan con 1 px.
- Los enlaces toman los colores de los átomos de sus dos extremos, y los poliedros el color de su átomo central (los colores de los átomos se fijan en la pestaña [Átomos](#átomos)).

### Celda elemental

![Pestaña Celda unidad](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Traslación

Desplaza el origen de la celda dibujada respecto al origen del cristal, en coordenadas fraccionarias; los valores positivos la mueven hacia +*a*, +*b*, +*c*. Fijar el [Centro de proyección](#centro-de-proyección) en $(x, y, z)$ fija la traslación en $(x-0.5,\ y-0.5,\ z-0.5)$.

#### Mostrar plano de celda

Dibuja las seis caras que delimitan la celda unidad.

#### Mostrar arista de celda

Dibuja las aristas de la celda elemental.

**Mostrar celda unidad** (= el botón *Celda unidad* de la barra de herramientas) activa o desactiva toda la celda. Los colores de caras y aristas pueden fijarse para **Todos los planos** / **Todas las aristas** a la vez o para **Cada plano** / **Cada arista** (*a*, *b*, *c* por separado). **Anchura de arista** fija el ancho de línea y **Opacidad**, la opacidad de las caras.

#### Mostrar subcelda

Dibuja líneas de rejilla que dividen la celda en el número de partes indicado en las casillas **a**, **b**, **c** (de 1 a 10 cada una), sobre las caras y en el interior de la celda. Las líneas toman el color de las aristas, la mitad del ancho de arista (al menos 1 px) y una opacidad de 0,5, y se muestran con independencia de **Mostrar arista de celda**. No se incluyen en la exportación del modelo 3D.

### Planos reticulares

![Pestaña Planos reticulares](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Dibuja planos reticulares dados por su índice de Miller.

#### Índices H k l

Especifica el plano reticular mediante su índice de Miller. La casilla incluye los planos cristalográficamente equivalentes.

#### Traslación

Desplaza los planos reticulares dibujados a lo largo de su normal en una fracción de la distancia interplanar *d* (**× d**, de −0,5 a 0,5); los valores positivos los desplazan en el sentido de la normal unitaria **g** (los planos quedan en **g**·**r** = (*m* + T)*d*). Los valores guardados en listas de cristales por versiones anteriores se dibujan en el lado opuesto (0 y ±0,5 se ven igual). Se dibuja un plano por cada *d* dentro del intervalo de dibujo. Los planos están fijados a la red cristalina: con 0 pasan por los puntos de la red, y se mueven con la estructura cuando cambia el [Centro de proyección](#centro-de-proyección).

### Coordinación

![Pestaña Coordinación](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Muestra los átomos que coordinan un átomo elegido.

#### Tabla (lado izquierdo)

Las especies y las distancias de los átomos que rodean al átomo objetivo, que se selecciona en el menú desplegable situado sobre la tabla.

#### Gráfico (lado derecho)

Histograma de los datos de la tabla. Ajuste **Semianchura** (la semianchura *w* de cada barra, que cubre *d* ± *w*) hasta que las barras separen las capas de coordinación; esto da una estimación visual del número de coordinación.

### Información

![Pestaña Información](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Registro de renderizado (tiempo de fotograma, información de la GPU) e información básica sobre el átomo seleccionado.

### Proyección

![Pestaña Proyección](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Proyección

- **Orthographic**: proyección paralela (punto de vista en el infinito).
- **Perspective**: la distancia del punto de vista se establece con el control deslizante.

#### Atenuación por profundidad

Atenúa los objetos lejanos hacia el **color de fondo** (**Atenuación por profundidad**). Los objetos más cercanos que **Cerca** conservan su propio color, los más lejanos que **Lejos** toman el color de fondo y los intermedios se interpolan linealmente (la opacidad no cambia). **Cerca** y **Lejos** se expresan en Å.

#### Centro de proyección

Establece el centro de proyección en las coordenadas especificadas. Active **Personalizado** para introducir coordenadas arbitrarias (de −1 a 1). Una película de **Traslación** (véase el [Menú Archivo](#menú-archivo)) controla estos valores automáticamente y pliega cada coordenada al intervalo de −0.5 a +0.5.

#### Calidad de renderizado

Subdivisión de malla y antialiasing. Una calidad mayor es más lenta.

#### Modo de transparencia

Algoritmo usado para átomos y poliedros translúcidos.

- **Approximate (Z depth sorting, OpenGL 4.1+)**: rápido, pero puede ser impreciso cuando se solapan muchos objetos translúcidos.
- **High quality (dual depth peeling, OpenGL 4.1+)**: transparencia independiente del orden. Solo se muestra cuando **Herramientas ▸ Enable DDP** está activado (activado por defecto cuando PPLL no está disponible). El número de pasadas de pelado sigue el ajuste de [Calidad de renderizado](#calidad-de-renderizado).
- **High quality (per-pixel linked list, OpenGL 4.3+)**: transparencia exacta independiente del orden, calculada para cada píxel. Solo se muestra cuando la GPU admite OpenGL 4.3. Es lenta; se recomienda una GPU dedicada.

### Elementos de simetría

Dibuja los elementos de simetría del grupo espacial sobre el modelo 3D. Cada clase se puede mostrar/ocultar de forma independiente:

- **Ejes de simetría**: **Rotaciones**, **Helicoidales**, **Rotoinversiones**
- **Planos**: **Espejos**, **Deslizamientos**
- **Centros de inversión**

**Mostrar elementos de simetría** (= el botón **Elem. sim.** de la barra de herramientas) los activa o desactiva todos. Para cada grupo puede ajustar el tamaño del símbolo (%) y el color y, para los ejes y los planos, también el ancho de línea.

### Misceláneos

![Pestaña Varios](../assets/cap-es-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Controles accesorios**: los tamaños de visualización de la esfera de luz, los ejes y la leyenda. **Agrupar por elemento** alterna la visualización de la leyenda.
- **Átomos enlazados**: **Mostrar átomos enlazados aunque estén fuera de los límites** dibuja también los átomos fuera del intervalo de dibujo cuando están enlazados a átomos dentro de él.
- **Etiqueta**: ajustes de las etiquetas de los átomos en la vista 3D — **Mostrar etiqueta**, **Tamaño de fuente**, **Borde blanco** y el color de las etiquetas (**Usar color del material** o **Usar color fijo**). Al hacer clic en una entrada de la leyenda de átomos se activan o desactivan individualmente las etiquetas de ese átomo (o de ese elemento, con **Agrupar por elemento**).

---

## Barra de herramientas

![Barra de herramientas](../assets/cap-es-auto/FormStructureViewer.toolStrip1.png)

| Botón | Descripción |
|--------|-------------|
| Ejes | Mostrar la orientación de los ejes (tamaño = constante de red) |
| Luz | Establecer la dirección de la luz |
| Leyenda | Leyenda de átomos |
| Átomos | Mostrar/ocultar los átomos; al ocultarlos también se ocultan los enlaces, los poliedros y las etiquetas |
| Etiquetas | Alternar las etiquetas de los átomos |
| Celda unidad | Mostrar u ocultar toda la celda unidad, incluidas las caras, las aristas y las subceldas |
| Elem. sim. | Activar o desactivar los elementos de simetría |
| Restablecer rotación | Volver a la orientación inicial |
| Como Vesta | Cambia a una apariencia al estilo de VESTA: se restablecen los colores y radios de los átomos y la lista de enlaces se **sustituye** por los enlaces predeterminados |

---

## Véase también

- [Ventana principal](0-main-window.md)
- [Base de datos de cristales](1-crystal-database.md)
- [Información de simetría](2-symmetry-information.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Atajos de teclado y ratón](21-shortcuts.md)
