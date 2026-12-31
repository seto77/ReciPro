# Ventana principal

Esta ventana se abre al iniciar ReciPro. Aquí se selecciona el cristal, se controla su rotación y se abren las demás funciones.

![Ventana principal](../assets/cap-es-auto/FormMain.png)

| Área | Posición | Descripción |
|------|----------|-------------|
| **Menú Archivo** | Arriba | Operaciones de archivo, opciones, ayuda |
| **Control de rotación** | Izquierda | Ver/establecer la orientación del cristal |
| **Lista de cristales** | Centro superior | Seleccionar y gestionar cristales |
| **Información del cristal** | Centro inferior | Editar parámetros de red, simetría, átomos |
| **Funciones** | Derecha | Iniciar ventanas de simulación/análisis |

---

## Atajos de teclado y ratón {#keyboard-mouse-shortcuts}

Los atajos para girar el cristal funcionan también en el Visor de estructura, el Estereograma, el Simulador de difracción y Spot ID v1.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de flecha | Rotar el cristal un paso en esa dirección (mantenga dos flechas para una diagonal) |
| Mantener <kbd>CTRL</kbd> mientras ReciPro arranca | Iniciar con OpenGL desactivado (recuperación ante problemas gráficos; solo para ese inicio, no se guarda) |
| Doble clic derecho sobre el widget de orientación (abajo a la izquierda, bajo *Orientación actual*) | Copiar la imagen del widget al portapapeles |
| Un solo clic sobre un botón de función | Abrir / cerrar esa ventana (si la ventana está minimizada, se restaura en lugar de cerrarse) |
| Doble clic sobre un botón de función | Forzar que la ventana se muestre y traerla al frente |
| Soltar un archivo sobre la ventana | Cargar una lista de cristales (`.xml`, `.out`; pregunta si se reemplaza o se añade a la lista actual) o un cristal (`.cif`, `.amc`) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Abrir la herramienta (experimental) de captura de la GUI para la ventana activa |

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Flujo de trabajo básico

1. Seleccione el cristal deseado en la **Lista de cristales**. Para usar un archivo CIF/AMC, arrástrelo y suéltelo en **Información del cristal**.
2. Si edita parámetros de red o posiciones atómicas, pulse **Añadir** o **Reemplazar** para que los cambios se escriban de vuelta en la lista de cristales.
3. Establezca la orientación del cristal en el **Control de rotación** mediante un eje de zona, un plano cristalino, ángulos de Euler o arrastrando con el ratón.
4. Abra la herramienta deseada desde **Funciones**. Las ventanas de cálculo utilizan el cristal y la orientación seleccionados actualmente.

---

## Menú Archivo

### Archivo

| Elemento del menú | Descripción |
|-----------|-------------|
| Cargar lista de cristales (reemplazar lista actual) | Cargar un archivo de lista de cristales (`*.xml`, `*.out`) y reemplazar la lista actual; un diálogo permite elegir qué cristales se cargan |
| Cargar lista de cristales (añadir a la lista actual) | Cargar un archivo de lista de cristales y añadirlo a la lista actual (con el mismo diálogo de selección) |
| Restablecer a la lista de cristales inicial | Recargar la lista de cristales incluida con ReciPro |
| Importar cristal desde un archivo CIF o AMC | Cargar un único cristal desde un archivo CIF / AMC |
| Guardar lista de cristales | Guardar la lista de cristales actual (un diálogo permite elegir qué cristales se escriben) |
| Exportar el cristal seleccionado como archivo CIF | Guardar el cristal seleccionado en formato CIF |
| Borrar todos los cristales | Eliminar todos los cristales de la lista |
| Salir | Cerrar la aplicación |

### Opciones

| Elemento del menú | Descripción |
|-----------|-------------|
| Mostrar descripciones emergentes | Mostrar u ocultar las descripciones emergentes en todas las ventanas; el ajuste se conserva para el próximo inicio |
| Modo oscuro | Alternar entre el tema claro y el oscuro. Guarde su trabajo antes de confirmar el reinicio necesario para aplicar el cambio |
| Usar índices de Miller-Bravais (hkil) | Usar en toda la aplicación la notación de 4 índices para los cristales hexagonales y los trigonales descritos en ejes hexagonales |
| Usar factores de dispersión iónicos | Usar los factores de dispersión de electrones iónicos (Peng) de los iones asignados a los átomos en los cálculos dinámicos de electrones (ondas de Bloch), incluidos los perfiles de Kikuchi. Si no está marcada, se usan factores de átomos neutros. Solo cambian los coeficientes elásticos $U_g$: la absorción TDS y las fuentes TDS de los cálculos de Kikuchi y EBSD usan siempre los factores de átomos neutros. Si la celda elemental no es eléctricamente neutra ($\Sigma q \neq 0$), se omite el término monopolar de $g \neq 0$ y solo se usa la parte finita (ion apantallado); al activar la opción se muestra un aviso |
| Usar el tensor de desplazamiento completo en la absorción (SAED, HRTEM, PED, CBED, STEM) | Para los átomos con parámetros de desplazamiento anisótropos, calcular la absorción por dispersión térmica difusa con el tensor de desplazamiento completo (activado por defecto). Se incluyen LACBED y el refinamiento dinámico de Spot ID. Si no está marcada, se usa el valor B en la dirección de cada reflexión, y la matriz de absorción puede tener valores propios negativos no físicos. Las simulaciones EBSD y los cristales con parámetros solo isótropos no cambian. Vuelva a calcular las imágenes HRTEM, CBED, STEM y de potencial después de cambiar. Para las fórmulas y el efecto sobre STEM y EDX, véase [Cálculo dinámico](appendix/a3-bloch-wave/calculation.md) |
| Aceptar comandos de macro externos (canalización con nombre) | Escuchar en la canalización con nombre `ReciPro.Macro.v1` y ejecutar macros enviadas por programas externos — véase [Control externo](20-macro/3-external-control.md) |
| Integración con IA (MCP)… | Configurar la [integración con asistentes de IA](20-macro/4-ai-mcp.md) |
| Restablecer configuración del registro al salir (efectivo tras reiniciar) | Restablecer los ajustes en el próximo reinicio (las macros registradas se conservan) |
| Desactivar biblioteca Crystallography.Native (requiere reinicio) | Recurrir al código administrado si la biblioteca nativa (C++) no se puede cargar |
| Desactivar todo el renderizado OpenGL (requiere reinicio) | Para GPU antiguas / escritorio remoto |
| Desactivar renderizado de texto OpenGL (requiere reinicio) | Solución alternativa para problemas de representación de texto en algunas GPU |
| (experimental) Capturar componentes de la GUI... | Herramienta de desarrollador para guardar capturas de pantalla de la GUI |

### Ayuda

| Elemento del menú | Descripción |
|-----------|-------------|
| Buscar actualizaciones | Al confirmar, la versión instalada inicia la actualización y la portátil abre la página de descarga. |
| Sugerencias | Mostrar sugerencias de uso |
| Historial de versiones | Abrir el diálogo de historial de versiones |
| Licencia | Mostrar la licencia MIT |
| Repositorio de GitHub | Abrir el repositorio de ReciPro en el navegador |
| Informar de errores, peticiones o comentarios | Abrir la página de GitHub Issues |
| Ayuda (web) | Abrir el manual en línea en GitHub Pages |

### Idioma

Elegir el idioma de la interfaz: English, 日本語, Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 o 한국어. El cambio surte efecto tras reiniciar ReciPro. El manual en línea que se abre con <kbd>F1</kbd> o **Ayuda ▸ Ayuda (web)** sigue la misma configuración.

### Macro

**Editor** abre la ventana [Macro](20-macro/index.md) para automatizar operaciones de ReciPro con scripts de estilo Python ([funciones integradas](20-macro/1-built-in-functions.md), [ejemplos](20-macro/2-examples.md)). Las macros registradas también aparecen debajo de **Editor**; al elegir una, se ejecuta directamente.

---

## Control de orientación del cristal

La orientación del cristal es común a todas las ventanas, incluidos los cálculos de difracción, HRTEM/STEM y EBSD, y define la dirección del cristal respecto al haz incidente. Hay un breve tutorial en vídeo disponible en la página [Cómo usar](appendix/a0-how-to-use.md).

### Orientación actual

![Orientación actual](../assets/cap-es-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Muestra la orientación del cristal. Arrastre con el botón izquierdo para rotar el cristal. Ejes: rojo = *a*, verde = *b*, azul = *c*.

### Restablecer rotación
Restablece la orientación inicial. El eje *c* queda perpendicular a la pantalla y apunta hacia el observador, y la proyección del eje *b* sobre la pantalla apunta hacia arriba.

### Eje de zona
Muestra el eje de zona [*uvw*] más cercano a la normal de la pantalla. Los candidatos son los índices irreducibles (mcd = 1) con $|u|+|v|+|w|$ hasta el límite del cuadro max-UVW (1–100, por defecto 30); haga doble clic en la etiqueta del índice (`[u v w]`) para mostrar u ocultar ese cuadro.

### Ángulos de Euler (Z-X-Z)
Establezca la orientación del cristal con los ángulos de Euler **Z–X–Z**, aplicados en torno a ejes fijos en el laboratorio en el orden \(\Psi\) (eje Z) → \(\Theta\) (eje X) → \(\Phi\) (eje Z). Consulte [Geometría de rotación](4-rotation-geometry.md) y [Apéndice A1. Sistema de coordenadas](appendix/a1-coordinate-system/1-orientation.md) para más detalles.

### Flechas

![Flechas](../assets/cap-es-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

Rota por el ángulo **Paso** (por defecto 10°). ↺ / ↻ rotan en torno a la normal de la pantalla. Active **Animation** para una rotación continua; **Paso** pasa entonces a ser una velocidad en °/s.

### Ver según

![Ver según](../assets/cap-es-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Alinea un eje de zona \([uvw]\) o la normal a un plano cristalino \((hkl)\) con la dirección de observación. En el segundo caso, el plano queda paralelo a la pantalla.

- **Fijar**: cuando está marcada, todas las rotaciones posteriores (flechas, arrastre con el ratón) se realizan en torno al eje de zona o la normal del plano especificados. Solo puede estar activa una de las dos casillas **Fijar**, y no se puede marcar mientras el índice sea 0 0 0.
- **Eje** / **Plano**: coloca el eje de zona o la normal del plano introducidos perpendicular a la pantalla, apuntando hacia el observador. Si se establecen ambos y el eje está contenido en el plano ($uh+vk+wl=0$), el otro apunta hacia arriba en la pantalla; en caso contrario, la dirección hacia arriba se elige automáticamente.

---

## Lista de cristales

![Lista de cristales](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

Los cristales cargados (66 en la instalación predeterminada). Seleccione uno para ver sus detalles y usarlo en los cálculos. **Haga clic derecho sobre un cristal** para abrir un menú contextual: *Cambiar nombre*, *Exportar como CIF*, *Duplicar*, *Eliminar*.

![Botones de edición de cristales](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Botón | Acción |
|--------|--------|
| Subir / Bajar | Reordenar |
| Duplicar | Copiar el cristal seleccionado |
| Eliminar / Borrar todos los cristales | Eliminar el cristal seleccionado / todos los cristales |
| Añadir / Reemplazar | Añadir a la lista o reemplazar la entrada seleccionada |

---

## Información del cristal

Edite los parámetros de red, la simetría y los átomos; arrastre y suelte archivos CIF/AMC para cargar una estructura.

> **Importante**: Pulse **Añadir** o **Reemplazar** para guardar los cambios. De lo contrario, se pierden al seleccionar otro cristal.

![Crystal Control](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

La parte superior del panel siempre muestra **Nombre** (nombre del cristal), **Fórmula** (fórmula química, calculada a partir de la lista de átomos), **Z** (número de unidades fórmula por celda elemental) y **Color** (el color de visualización en la vista 3D de la estructura y en las curvas de perfiles de difracción). Los botones **Info. de simetría** e **Interacción del haz** abren las ventanas [Información de simetría](2-symmetry-information.md) e [Interacción del haz](3-beam-interaction.md).

### Pestaña Info. básica {#basic-info-tab}

![Info. básica](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

| Elemento | Descripción |
|------|------|
| Constantes de celda | a, b, c (**Unidad**: Å = 10⁻¹⁰ m o nm; se conserva para el próximo inicio) y α, β, γ. La elección de una simetría los restringe automáticamente (p. ej., a=b=c, α=β=γ=90° para cúbico). |
| Simetría | Elija el **Sistema cristalino**, el **Grupo puntual** y el **Grupo espacial**. Escriba en el cuadro **Buscar** para listar los candidatos coincidentes (distingue mayúsculas y minúsculas). |
| Volumen de celda / Masa de celda | El volumen se muestra en Å³ / nm³ según la selección de **Unidad**; la masa, en 10⁻²⁴ g. |
| Volumen molar / Masa molar / Densidad | Volumen molar (cm³/mol, por unidad fórmula), masa molar (g/mol) y densidad (g/cm³). Se muestran **solo cuando se han introducido átomos**. |
| Z medio (número) / Z medio (masa) / A medio | Número atómico medio ponderado por número de átomos y por masa, y masa molar media por mol de átomos (g/mol). Se tienen en cuenta las ocupaciones. |
| Mostrar errores | Muestra los campos de error (±) de las constantes de celda. |
| Change axes/origin setting | Igual que el elemento **Cambiar la configuración de ejes/origen** del menú contextual. |
| Densidad atómica / Densidad electrónica | Número de átomos y de electrones por volumen de celda, mostrados en Å⁻³ / nm⁻³ según la selección de **Unidad**. |

### Pestaña Info. átomos {#atom-tab}

![Info. átomos](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

Establezca la especie, posición, factor de temperatura y factor de dispersión de cada átomo. Edite la lista de átomos con **Añadir**, **Reemplazar** (reemplazar la fila seleccionada), **Subir/Bajar** (reordenar) y **Eliminar**. La lista muestra también, para cada sitio, su multiplicidad (**Mult.**), la letra de Wyckoff (**Letra Wyck.**) y la simetría del sitio (**Sim. sitio**).

| Elemento | Descripción |
|------|------|
| Etiqueta | Etiqueta del átomo (cualquier identificador). |
| Element | Elemento (incluida la valencia iónica). |
| X, Y, Z | Coordenadas fraccionarias (0–1). Pueden introducirse fracciones como 1/2 o 2/3. |
| Occ | Ocupación (0–1). |

**Coordenadas próximas a una posición especial**: por el redondeo, las coordenadas de una base de datos, de un archivo CIF o de una lista guardada pueden quedar ligeramente fuera de una posición especial (por ejemplo, x, 2x, z escrito como .098, .197, .238). En ese caso, ReciPro desplaza el átomo a la posición especial al leer el cristal, para no contar el mismo átomo dos o tres veces. También lo hace cuando los átomos equivalentes se superpondrían con una ocupación total superior a 1 y el desplazamiento es de 0,05 Å o menos. Las posiciones desdobladas (ocupación total de hasta 1) y las coordenadas que usted introduce no se modifican.

**Átomos superpuestos**: algunos registros de las bases de datos colocan dos elementos con ocupación completa en la misma posición. Cuando hay átomos a menos de 0,5 Å entre sí y sus ocupaciones suman más de 1,1, ReciPro los enumera y pregunta si desea continuar antes de un cálculo de HRTEM, STEM, potencial, CBED, ALCHEMI o patrón maestro de EBSD. En los patrones SAED y PED dinámicos se muestra un aviso en la barra de estado. Los átomos de hidrógeno no se cuentan, porque muchos registros sitúan el H del agua o del OH en la posición del O.

Haga clic con el botón derecho en una fila de átomo y elija **Mostrar posiciones atómicas equivalentes** para enumerar todas las posiciones generadas por las operaciones de simetría del grupo espacial; el botón **Copiar** copia la lista como texto separado por tabulaciones.

**Desplazamiento de origen** suma el mismo desplazamiento a las coordenadas fraccionarias de todos los átomos. Elija el signo con **+** / **-** y pulse uno de los vectores predefinidos, como (⅛ ⅛ ⅛) o (¼ ¼ ¼). Para cualquier otro desplazamiento, introduzca cada componente con su signo y pulse **Aplicar desplazamiento personalizado** (en este caso no se aplica el signo elegido con **+** / **-**).

**Desplazamiento (B)** (factor de Debye–Waller / de temperatura):

| Elemento | Descripción |
|------|------|
| Notación | Usar la notación U o B. Al cambiar, los valores mostrados se convierten ($B = 8\pi^2 U$). |
| Modelo | Isótropo (**Isotropía**) o anisótropo (**Anisotropía**). Si un átomo solo tiene parámetros anisótropos, al elegir **Isotropía** se introduce automáticamente el valor isótropo equivalente. |
| U##, β## | Para el caso anisótropo, introduzca cada componente: $U_{ij}$ en Å², o en la notación B las $\beta_{ij} = 2\pi^2 a^*_i a^*_j U_{ij}$ adimensionales (igual que B(i,j) en los archivos de AMCSD). |

**Factor de dispersión**: elija el factor de dispersión utilizado para cada átomo.

| Radiación | Fuente / ajuste |
|-----------|------|
| Rayos X | Factores de dispersión incluida la valencia iónica (International Tables for Crystallography, Vol. C). |
| Electrones | Los átomos neutros usan los parámetros de Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C; los iones, los de Peng (1998), *Acta Cryst.* **A54**, 481–485. En los cálculos dinámicos, los átomos con un estado de carga iónico asignado se tratan como neutros salvo que **Usar factores de dispersión iónicos** esté activado. |
| Neutrones | Longitudes de dispersión de neutrones. Elija **Natural isotope abundance** o **Custom isotope abundance** (una composición isotópica arbitraria). |

### Pestaña Ref. {#reference-tab}

![Ref.](../assets/cap-es-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Registre la fuente de la estructura: **Note**, **Autores**, **Revista** y **Título**.

### Menú contextual (clic derecho)

Elementos principales que aparecen al hacer clic derecho en un área vacía del control:

| Elemento del menú | Acción |
|-----------|------|
| Detalles de la composición química | Abre la ventana [Detalles de la composición química](#chemical-composition) (% en peso, % atómico, número de átomos normalizado, conversión a óxidos). |
| Interacción del haz | Abre la ventana [Interacción del haz](3-beam-interaction.md). |
| Información de simetría | Abre la ventana [Información de simetría](2-symmetry-information.md). |
| Importar desde CIF o AMC... | Carga un cristal desde un archivo CIF / AMC. |
| Exportar a CIF | Exporta el cristal actual como CIF. |
| Revertir constantes de celda | Restaura las constantes de celda a los valores cargados inicialmente. |
| Convertir al grupo espacial P1 | Expande la estructura al grupo espacial P1. |
| Convertir en una superestructura | Convierte en una superestructura con múltiplos enteros de a, b, c (diálogo de tamaño). |
| Cambiar la configuración de ejes/origen | Convierte a otra configuración de ejes/origen del mismo grupo espacial. |

#### Detalles de la composición química {#chemical-composition}

![Detalles de la composición química](../assets/cap-es-auto/FormChemicalComposition.png)

Muestra la composición del cristal seleccionado en la ventana principal, calculada a partir de la lista de átomos (el número de átomos de cada elemento es la suma de multiplicidad × ocupación en sus sitios).

- La tabla de la derecha muestra **% en peso**, **% atómico** y **Átomos (normalizados)** de cada elemento; la tabla de la izquierda muestra los átomos por celda. Haga clic en una casilla de la columna normalizada de la tabla izquierda y escriba un número de átomos para tomar ese elemento como referencia (p. ej., O = 24). Por defecto la referencia es O (o el primer elemento) y la columna muestra la fórmula química.
- **Óxidos**, **Haluros** y **Sulfuros** (solo se muestran los aplicables) convierten la composición en esos componentes usando la **Valencia** de cada elemento. Las valencias se pueden editar (se admiten fracciones como 8/3). Si no se introducen, Fe vale 2, los demás elementos toman la valencia del ion elegido para el factor de dispersión de rayos X o, si no, un estado de oxidación habitual. **Σ=0** pone la valencia que anula la carga total y **Restablecer** borra las valencias introducidas. Las valencias introducidas se guardan con el cristal y en las listas de cristales XML.
- **Orden de entrada** / **Número atómico** cambian el orden de los elementos.

---

## Panel de funciones {#functions}

Los botones de la derecha abren las ventanas que se enumeran a continuación.

![Panel de funciones](../assets/cap-es-auto/FormMain.toolStripContainer1.toolStrip1.png)

| Botón | Descripción | Detalles |
|--------|-------------|---------|
| Base de datos de cristales | Buscar e importar cristales de la base de datos AMCSD incluida en ReciPro y de la copia de la COD descargada en el equipo | [1. Base de datos de cristales](1-crystal-database.md) |
| Información de simetría | Información del grupo espacial y diagramas de simetría de las *International Tables* Vol. A | [2. Información de simetría](2-symmetry-information.md) |
| Interacción del haz | Interacción haz-cristal: reflexiones, atenuación, factores de dispersión, fluorescencia | [3. Interacción del haz](3-beam-interaction.md) |
| Geometría de rotación | Matriz de rotación 3D / ángulos del goniómetro | [4. Geometría de rotación](4-rotation-geometry.md) |
| Visor de estructura | Estructura cristalina 3D | [5. Visor de estructura](5-structure-viewer.md) |
| Estereograma | Proyección estereográfica | [6. Estereograma](6-stereonet.md) |
| Simulador de difracción | Difracción de rayos X / electrones de monocristal | [7. Simulador de difracción](7-diffraction-simulator/index.md) |
| Simulador de trayectoria | Simulación Monte Carlo de trayectorias electrónicas | [8. Trayectorias electrónicas](8-electron-trajectory.md) |
| Simulador HRTEM/STEM | Simulación de imágenes HRTEM / STEM | [9. Simulador HRTEM/STEM](9-hrtem-stem-simulator/index.md) |
| Spot ID v1 | Indexación de patrones SAED (antes "TEM ID") | [10. Spot ID v1](10-spot-id.md) |
| Spot ID v2 | Detección e indexación de reflexiones | [11. Spot ID v2](11-spot-id-v2.md) |
| Simulador EBSD | Simulación de patrones EBSD | [12. Simulación EBSD](12-ebsd-simulation.md) |
