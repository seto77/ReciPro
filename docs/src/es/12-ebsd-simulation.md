# Simulación EBSD

El **Simulador EBSD** simula los patrones de difracción de electrones retrodispersados (EBSD), también llamados patrones de Kikuchi, que se obtienen en un microscopio electrónico de barrido (SEM). Mediante una simulación de Monte Carlo determina la distribución de los electrones retrodispersados (BSE) en función del ángulo, la energía y la profundidad. A continuación, calcula el **patrón maestro** dinámico del cristal por el método de las ondas de Bloch y lo proyecta sobre el detector para la orientación actual del cristal. También puede cargar una imagen EBSD experimental e **indexarla**. El programa busca automáticamente la orientación que mejor explica la imagen (véase [Imagen experimental](#imagen-experimental)).

![Simulador EBSD](../assets/cap-es-auto/FormEBSD.png)

La ventana tiene tres columnas.

- **Izquierda** : condiciones de simulación. Las pestañas seleccionan **Geometría** (geometría de muestra/detector y una vista 3D), **Distribución BSE** (distribuciones de electrones retrodispersados) y **Superposiciones** (líneas de Kikuchi y otras anotaciones).
- **Centro** : el patrón EBSD (de Kikuchi) para la orientación actual del cristal. Debajo, las pestañas seleccionan **Imagen simulada** e **Imagen experimental**.
- **Derecha** : el patrón maestro independiente de la orientación, en las pestañas **2D** y **3D**.

La barra de estado inferior muestra el progreso del cálculo en curso y un resumen de su resultado. Si un mensaje aparece cortado, pase el ratón por encima para verlo completo.

---

## Menú Archivo

![Menú Archivo](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Opción | Acción |
|------|--------|
| **Cargar imagen experimental...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Cargar una imagen TIFF, PNG, BMP o JPEG como imagen EBSD experimental. Equivale a soltar el archivo en la ventana (véase [Imagen experimental](#imagen-experimental)) |
| **Cargar patrón maestro...** / **Guardar patrón maestro...** | Equivalen a **Cargar** / **Guardar** debajo del patrón maestro (véase [Patrón maestro](#patrón-maestro)) |
| **Guardar vídeo del patrón maestro...** | Equivale a **Guardar vídeo** en la pestaña **3D** del patrón maestro |
| **Guardar patrón EBSD...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copiar patrón EBSD** | Equivalen a **Guardar** / **Copiar** sobre el patrón EBSD |
| **Cerrar** | Cerrar la ventana |

---

## Atajos de teclado y ratón

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Arrastrar con el botón izquierdo el patrón cerca del centro | Inclinar el cristal |
| Arrastrar con el botón izquierdo la zona exterior del patrón | Girar el cristal |
| Rueda del ratón arriba / abajo sobre el patrón | Acercar (×2) / alejar (×1/2) el zoom en el cursor |
| Clic derecho / arrastrar un rectángulo con el botón derecho sobre el patrón | Alejar el zoom (×1/1.2) / acercar al rectángulo |
| Doble clic sobre el patrón | Seleccionar la subcelda del detector bajo el cursor y mostrar su estadística (fuera del detector: anular la selección; con la selección **Eje de zona** activada: añade un eje de zona; véase [Selección manual de ejes de zona](#zone-axis-picking)) |
| Soltar un archivo de imagen sobre la ventana o pulsar <kbd>CTRL</kbd>+<kbd>O</kbd> | Cargarlo como imagen EBSD experimental |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Guardar el patrón EBSD (equivale a **Guardar** sobre el patrón) |
| Arrastrar con el botón izquierdo una vista 3D (geometría / esfera maestra) | Rotarla |
| Arrastrar con el botón derecho, o rueda del ratón, sobre una vista 3D | Zoom |
| <kbd>CTRL</kbd> + doble clic derecho sobre una vista 3D | Alternar ortográfica / perspectiva |
| Arrastrar / rueda sobre el patrón maestro 2D | Desplazar / hacer zoom en la imagen |

El menú **Atajos de teclado** de la ventana muestra la misma lista. Las vistas 3D usan la [navegación de vista](21-shortcuts.md) estándar de ReciPro (desplazamiento desactivado).

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para una visión general de cada ventana.

---

## Flujo de trabajo

Al pulsar **Crear patrón maestro** se ejecutan en orden los siguientes pasos.

1. **Simulación de BSE por el método de Monte Carlo** : se siguen las trayectorias de 5 millones de electrones incidentes en la muestra con la composición, la densidad, el voltaje de aceleración y la inclinación actuales. Para la dispersión elástica se usan las secciones eficaces de Mott/NIST y para la inelástica, un modelo de respuesta dieléctrica. Se obtiene así la distribución conjunta de *profundidad de la fuente de retrodispersión × dirección de salida × energía de salida* de los electrones retrodispersados.
2. **Selección automática de rango** : a partir de esa distribución se fijan los rangos de energía y de profundidad del cálculo dinámico. El rango de energía va desde la energía incidente hasta un valor aproximadamente igual a esa energía menos el percentil 95 de la pérdida de energía. La profundidad es la longitud de trayectoria desde la fuente hasta la superficie, medida a lo largo de la dirección de salida (profundidad de la fuente ÷ cos χ, donde χ es el ángulo entre la dirección de salida y la normal a la superficie de la muestra). Su rango llega hasta el percentil 99,9 de esa longitud de trayectoria para los electrones que alcanzan el detector (redondeado hacia arriba a dos cifras significativas) y se divide en 40 pasos desiguales, más finos cerca de la superficie.
3. **Creación del patrón maestro** : para cada energía y profundidad, el método de las ondas de Bloch calcula la intensidad de difracción de los electrones retrodispersados en cada dirección y la almacena en una malla de celdas de igual área (Roşca–Lambert).
4. **Proyección ponderada sobre el detector** : para la orientación actual del cristal, se consulta en el patrón maestro la intensidad correspondiente a la dirección de cada píxel del detector. Si se activa la ponderación por BSE, las contribuciones se combinan según la distribución de direcciones de salida, energías y profundidades de la fuente.

Para la teoría, véase [Cálculo de EBSD](appendix/a3-bloch-wave/ebsd.md). Los rangos de energía y profundidad también se pueden introducir a mano (**Rangos de energía y profundidad automáticos (MC)** en [Parámetros de simulación dinámica](#parámetros-de-simulación-dinámica)).

---

## Geometría

### Condiciones de SEM & muestra

![Condiciones de SEM & muestra](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energía** : energía de los electrones incidentes (keV). El valor se conserva para el próximo inicio.
- **Long. de onda** : longitud de onda del electrón, vinculada a Energía. **Unit** selecciona Å o nm.
- **Inclinación de muestra** : ángulo de inclinación de la muestra (típicamente −70°). La gran inclinación aumenta el rendimiento de electrones retrodispersados. Al cambiarla se descartan los resultados de Monte Carlo (las distribuciones BSE y sus pesos; vuelva a pulsar **Simular**); el patrón maestro no depende de la inclinación y se conserva.

### Geometría EBSD

![Geometría EBSD](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

El detector (pantalla de fósforo) es un rectángulo definido por un número de píxeles y un tamaño de píxel.

- **Tamaño e inclinación** : **Inclinación** es la inclinación de la pantalla del detector (°), medida desde el plano horizontal (perpendicular al haz): 0° = pantalla horizontal, 90° = pantalla vertical (el valor predeterminado). **Ancho** y **Alto** son el número de píxeles.
- **Resolución** : el tamaño físico de un píxel del detector (mm/px).
- **Coordenadas del centro del detector** : posición **X**, **Y**, **Z** del centro del detector relativa al punto de impacto del haz (mm), en el sistema del microscopio (laboratorio). **Y** es el desplazamiento horizontal perpendicular tanto al haz (Z) como al eje de inclinación de la muestra (X), no una dirección dentro de la superficie inclinada de la muestra. Y y Z, junto con la inclinación, determinan la longitud de cámara; X es el desplazamiento izquierda-derecha.

![Geometría 3D](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La vista 3D muestra esta geometría. La placa gris es la muestra, la placa rectangular verde es el detector y el **+Z (=beam)** violeta es el haz incidente. También se muestran los ejes **a / b / c** del cristal (fijos a la muestra). Los botones **Vista de pájaro**, **Normal a la superficie**, **Eje X (eje de rotación)** y **Eje Z (dirección del haz)** ajustan la vista a direcciones estándar. Consulte el [Apéndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) para las definiciones del sistema de coordenadas.

---

## Distribución BSE

![Distribución BSE](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

Las distribuciones de los electrones retrodispersados obtenidas con Monte Carlo. **Simular** las recalcula. Mientras hay un cálculo de Monte Carlo en marcha (incluido el primer paso de **Crear patrón maestro**), no se puede iniciar otro; espere o pulse **Detener**.

- El **estereograma** muestra la distribución angular de los electrones retrodispersados (histograma de las direcciones de salida). El centro corresponde a la normal a la superficie. El contorno amarillo delimita la región que abarca el detector. **Dibujar ejes** superpone los ejes del cristal. Puede ajustar la escala de color (**Min**, **Max** y **Color**) y la resolución angular nominal del histograma (**Resolución**). El radio de la proyección equivalente se divide en partes iguales, por lo que la anchura angular varía con la posición.
- **ΔE (keV)** : distribución de pérdida de energía de los electrones retrodispersados.
- **Profundidad (nm)** : distribución de la profundidad de la fuente de los electrones retrodispersados detectados, según la define **Profundidad de la fuente (MC)** (por defecto: el último evento de dispersión inelástica). La misma definición pondera el patrón maestro.

Estas distribuciones se calculan con el mismo motor de Monte Carlo que [Trayectorias electrónicas](8-electron-trajectory.md) y se usan para ponderar el patrón maestro. Al cambiar el cristal o el voltaje de aceleración se descartan junto con el patrón maestro (un cambio hecho con la ventana cerrada surte efecto al volver a abrirla). Haga doble clic en el gráfico **ΔE** o **Profundidad** para copiar sus valores al portapapeles como texto (x e y, separados por tabulaciones).

---

## Superposiciones

![Superposiciones](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Configura las anotaciones dibujadas sobre el patrón EBSD.

- **Color de fondo** : color de fondo.
- **Contorno del detector** : el contorno del detector. **Mostrar marco** (el rectángulo amarillo en el borde del detector) / **Mostrar malla** (rejilla de división).
- **Mostrar líneas de Kikuchi** : dibujar líneas de Kikuchi. **Anchura de línea** / **Color**, y **Aplicar factores de estructura a la intensidad de las líneas de Kikuchi** (cuanto más débil es la reflexión, más se acerca el color de la línea al del fondo).
- **Criterios de líneas de Kikuchi** : con **Factor de estructura** se trazan las líneas de las *N* reflexiones con mayor módulo del factor de estructura (**Máx.**), incluidas las reflexiones consecutivas equivalentes por simetría a la última del grupo. Con **Corte 1/d** se trazan las de las reflexiones cuyo 1/d es inferior al umbral (nm⁻¹).
- **Mostrar índices de líneas de Kikuchi** : mostrar los índices de las líneas de Kikuchi (bandas).
- **Mostrar índices de ejes de zona** : mostrar los índices de eje de zona.
- **Ajustes de texto** : **Tamaño de texto** / **Color** de las etiquetas de índices.

---

## Patrón maestro

![Patrón maestro](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

El patrón maestro es la intensidad de difracción de retrodispersión sobre todas las direcciones, calculada de antemano con **Crear patrón maestro** (**Detener** interrumpe el cálculo y conserva el patrón maestro anterior, salvo que la memoria no alcance para ambos).

Si algún sitio atómico no tiene parámetro de desplazamiento atómico (B sin definir o prácticamente nulo), el cálculo de Monte Carlo y el patrón maestro usan para ese sitio un B isótropo de 0,5 Å² (los sitios con parámetros anisótropos (Bij) no se modifican). Con B = 0 esos sitios no contribuirían a la absorción por dispersión térmica difusa, y si todos los sitios tuvieran B = 0 el patrón maestro con **Fuente no local** quedaría vacío. El cristal no se modifica. La barra de estado muestra una nota como *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, y los nombres de los sitios se guardan en el archivo del patrón maestro. Si conoce los valores reales, introdúzcalos en la ventana principal.

**Completar B** escribe B = 0,5 Å² en el propio cristal, de modo que los demás cálculos también lo usen (solo aparece cuando existen tales sitios). No es necesario para EBSD. Al confirmar con **OK** se borran el patrón maestro actual y los resultados de Monte Carlo, así que **guarde primero el patrón maestro si desea conservarlo.**

**Guardar** escribe el patrón maestro actual en un archivo (`*.rpmp`, ReciPro master pattern), y **Cargar** lo lee sin volver a crear el patrón. El archivo contiene también el cristal y, si están disponibles, los electrones de la simulación de Monte Carlo (unos 0,6–0,8 GB con una rejilla de 512). Deben coincidir el cristal (celda, átomos y B) y el voltaje de aceleración. Si hay diferencias, se indica el motivo y puede optar por añadir el cristal del archivo a la lista de cristales, ajustar el voltaje de aceleración y cargar el archivo. Si además coinciden la inclinación de la muestra, el umbral de energía, las condiciones del transporte de electrones y el número de electrones incidentes, se reutiliza el resultado de Monte Carlo.

Los archivos guardados con versiones anteriores se pueden seguir cargando, con estas limitaciones. El cristal de un archivo guardado con la v.4.954 o anteriores no se puede recuperar; seleccione el mismo cristal antes de cargarlo. Con los archivos guardados con la v.4.957 o anteriores, la simulación de Monte Carlo se repite. Un archivo calculado con una versión anterior del modelo físico conserva sus valores (por ejemplo, los archivos anteriores a la v.4.955 usan los factores de dispersión elástica de Peng en lugar de los de Kirkland) y aparece un aviso en la barra de estado; para usar el modelo actual, vuelva a crear el patrón.

- Pestaña **2D** : proyección de igual área (de Lambert) de un hemisferio. **Hemisferio** selecciona el hemisferio proyectado (+Z / −Z).
- Pestaña **3D** : una esfera con la intensidad mapeada sobre ella. Puede rotarse con el ratón, y un recuadro en la parte superior izquierda muestra los ejes del cristal sincronizados (a/b/c). **Etiquetas de ejes** / **Flechas de ejes** alternan las etiquetas/flechas, y **Ver según** mira a lo largo del eje de zona [u v w] introducido al lado.
- Controles deslizantes **Energía** / **Profundidad** : seleccionan el corte de energía/profundidad de la vista previa.
- Cualquiera de las vistas puede enviarse al portapapeles con **Copiar**.
- **Guardar vídeo** (pestaña **3D**) : guarda un vídeo (MP4) del patrón maestro esférico en rotación. La dirección de rotación, la velocidad, la duración, etc., se ajustan en el mismo cuadro de diálogo «Movie setting» que en el [Visor de estructura](5-structure-viewer.md#menú-archivo). La orientación del cristal no cambia.

![Patrón maestro, pestaña 3D](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parámetros de simulación dinámica

![Parámetros de simulación dinámica](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Número de ondas difractadas** : número de haces difractados solicitado para el cálculo por ondas de Bloch (predeterminado 32). Bastan pocos haces para ver las posiciones y anchuras de las bandas, que dependen de la geometría. Las intensidades requieren muchos más: en una prueba con Si a 20 keV, respecto a la **Corrección de haces débiles** detallada, las diferencias llegaron al 27 % con 32 haces y todavía al 26 % con 64. Para comparar intensidades, aumente el número de haces a varios cientos y compruebe que el resultado ya no cambia.
- **Rejilla** : resolución de la rejilla del patrón maestro (píxeles por lado, 64–8192; predeterminado 384). Una rejilla más fina muestra líneas más delgadas y bordes de banda más nítidos, pero el tiempo y la memoria del patrón maestro crecen con el cuadrado de este valor. Para cristales de baja simetría o cuando falta memoria, use 256, que tarda aproximadamente la mitad que 384. Con las 16 energías × 40 profundidades predeterminadas, la memoria necesaria es de unos 31 GB con 2048, 118 GB con 4096 y 466 GB con 8192; para esas rejillas, reduzca el número de pasos de energía y profundidad. Si se agota la memoria, la barra de estado muestra «MasterPattern failed».
- **Rangos de energía y profundidad automáticos (MC)** (activado por defecto) : mientras está marcado, la simulación de Monte Carlo fija los dos rangos siguientes (véase [Flujo de trabajo](#flujo-de-trabajo)) y sus casillas son de solo lectura. Si se desmarca, el patrón maestro se construye con los rangos escritos en las casillas. Con rangos no válidos no se crea el patrón, y un mensaje indica el motivo y los valores: un límite inferior que no es menor que el superior, una energía superior a la incidente, un límite superior de energía por debajo del mínimo automático o un límite inferior de profundidad que alcanza o supera el máximo automático. La selección y los rangos escritos se conservan para el próximo inicio.
- **Energía … hasta … paso …** : rango de energía y paso integrados (keV).
- **Profundidad … hasta … paso …** : rango y paso de integración en profundidad (nm), medida como longitud de trayectoria a lo largo de la dirección de salida. Como los pasos automáticos son desiguales, los campos muestran a título orientativo la profundidad mínima, el límite superior y el primer intervalo. Los rangos escritos a mano dan profundidades equiespaciadas con el paso indicado.
- **Absorción no local** : calcula por separado para cada dirección cómo la dispersión térmica difusa atenúa las ondas electrónicas en el cristal. La intensidad del patrón maestro suele cambiar un 0,5 % como máximo, pero el cálculo tarda mucho más (véase [Modelos de fuente de retrodispersión y de absorción](appendix/a3-bloch-wave/ebsd.md#modelos-de-fuente-de-retrodispersión-y-de-absorción)).
- **Fuente no local** (activado por defecto) : sustituye la fuente de retrodispersión localizada en los sitios atómicos por la forma no local del potencial absorbente (U'_back integrado sobre el hemisferio posterior). Ambas usan la misma sección eficaz física; no se añade ningún fondo.
- **Corrección de haces débiles** (para investigación; por defecto **Ninguna**) : incluye el efecto de los haces difractados débiles que el cálculo convencional descarta. La tabla da el error máximo de la intensidad y el tiempo respecto a **Ninguna** con 32 ondas (Si, 20 keV).

    | Ajuste | Número base de ondas | Error | Tiempo |
    |---|---|---|---|
    | Ninguna | 32 | 27 % | 1 |
    | Ligera | 32 (fijo) | 3 % | unas 25× |
    | Detallada | 300 (se cambia con **Número de ondas difractadas**) | 0,3 % | unas 400× |

    - Los cristales que dispersan mucho necesitan más ondas. Para MnAl a 14 keV, el error en algunas direcciones llegó al 13 % con 300 ondas y al 1 % con 600.
    - Para Si, todo el patrón se vuelve un 12 % más brillante; el contraste de las bandas de Kikuchi apenas cambia.
    - No está disponible con **Absorción no local** activada ni con **Fuente no local** desactivada. Si la memoria no basta para una celda grande, se usa el cálculo convencional y se indica en la barra de estado. El archivo del patrón maestro registra el método empleado.
    - Los resultados difieren hasta un 0,07 % según el tipo de CPU.
- **Profundidad de la fuente (MC)** determina qué suceso de la simulación de Monte Carlo fija la profundidad de la fuente coherente de retrodispersión para ponderar las contribuciones de cada energía y profundidad: el último suceso inelástico (valor predeterminado), el último suceso de transporte de cualquier tipo o el último suceso de decoherencia. En este último caso, un suceso solo reinicia la fuente si está lo bastante localizado para que quede en la muestra información sobre qué átomo dispersó el electrón: los sucesos elásticos, con la probabilidad de dispersión térmica difusa 1 − exp(−2B s²) del factor de Debye–Waller (la dispersión coherente de Bragg, ya incluida en las ondas de Bloch, no la reinicia); los inelásticos, siempre que se excite una capa interna o que la pérdida de energía sea alta y, para las excitaciones de valencia, solo la fracción cuya transferencia de momento supera el umbral de los plasmones q_c = ω_p/v_F. Cuanto más superficial es la fuente, más débil es la modulación de Kikuchi, de modo que esta opción determina el fondo difuso solo a partir del transporte, sin parámetros libres.
- **El contraste cae con la pérdida de energía** (activado por defecto) : los electrones que han perdido mucha energía apenas contribuyen al contraste nítido de Kikuchi. Para representarlo, el contraste de Kikuchi de cada intervalo de energía se multiplica por $A(E) = \exp[-(E_0 - E)/E_c]$, donde $E_0$ es la energía del haz y $E$ la de salida, y la parte perdida pasa a un fondo uniforme, de modo que se conserva la intensidad promediada sobre las direcciones. En una prueba con Si004 a 20 kV sin esta corrección, las bandas fueron aproximadamente un 12 % más anchas que con electrones monocromáticos de energía $E_0$.
    - $E_c$ es un parámetro efectivo y no una constante del material; cuanto menor es, mayor es la atenuación. El valor predeterminado es de 0,8 keV con la distribución gaussiana de energías y de 0,9 keV (provisional) con el histograma, ambos basados en las anchuras de banda de un patrón de Si medido a 20 kV (Si004).
    - Los valores calibrados dependen del material y de las reflexiones elegidas (unos 0,43–0,71 keV en la botallackita). Para comparar cuantitativamente las anchuras de las bandas, recalibre $E_c$ cuando cambie la malla de energías y profundidades, el método de síntesis o el criterio de evaluación.
    - El estado de la casilla se conserva para el próximo inicio, pero $E_c$ no.
- **Capa amorfa superficial** : espesor (nm; 0 la desactiva) de una capa superficial no cristalina (óxido nativo, contaminación o daños por pulido o adelgazamiento iónico). Se supone que los electrones cuya fuente se encuentra en la capa no forman bandas de Kikuchi y añaden un fondo uniforme. La profundidad de las fuentes situadas bajo la capa se mide desde la interfaz entre el cristal y la capa. Para aproximar el transporte de electrones a través de la capa se usan la composición y la densidad del cristal.
- **Ponderar por respuesta del fósforo** (activo por defecto, E_dead = 2 keV) : pondera cada electrón de la simulación de Monte Carlo por el rendimiento luminoso de una pantalla de fósforo, φ(E) = max(0, E − E_dead), en lugar de contar cada electrón una vez. Los electrones de mayor energía salen de la muestra inclinada más hacia adelante, por lo que la ponderación reduce el gradiente de intensidad de arriba abajo del patrón (para Si a 20 kV de unos 2,5 a 1,7 a lo largo del detector) y reduce ligeramente el brillo de los ejes de zona. Desactívela si usa un detector directo con recuento de electrones. E_dead es la energía umbral debida a la capa muerta del fósforo. En una pantalla P43 recubierta de aluminio, los valores típicos son de 0–3 keV.
- **Filtro de energía  E >** (keV, desactivado por defecto con 0) : filtro ideal de paso alto situado delante del detector. Se excluyen los electrones cuya energía de salida es menor o igual que el umbral. Si el umbral alcanza o supera la energía incidente, el filtro se desactiva.
- **Distribución de energía desde histograma MC** (desactivado por defecto) : usa el histograma original de Monte Carlo de la energía de salida en cada intervalo angular. Con la opción desactivada se usa en su lugar una gaussiana asimétrica, que puede subestimar el pico próximo a la energía del haz en un factor de 2–3 y hacer que las bandas parezcan más anchas. Al activarla, A(E) de **El contraste cae con la pérdida de energía** se evalúa también a la energía de salida de cada electrón, y E_c pasa a 0,9 keV si no se ha editado.

Los seis ajustes desde **Profundidad de la fuente (MC)** hasta **Distribución de energía desde histograma MC** se pueden cambiar sin repetir la simulación de Monte Carlo ni volver a crear el patrón maestro.

---

## Patrón EBSD

![Patrón EBSD](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

El patrón EBSD (de bandas de Kikuchi) para la orientación actual del cristal. La barra situada encima controla qué se dibuja y cómo se copia.

- **EBSD dinámico** : proyecta el patrón maestro construido sobre el detector; sin marcar solo queda el fondo.
- **Superposiciones** : dibuja las líneas de Kikuchi, los índices y el contorno del detector configurados en la pestaña **Superposiciones**.
- **Imagen experimental** : superpone la imagen experimental cargada (véase más abajo).
- **Invertir I-D** : refleja el patrón y todas sus superposiciones de izquierda a derecha. Sin marcar (opción predeterminada) es la vista desde el detector hacia la muestra; márquelo solo si su imagen experimental tiene la quiralidad opuesta.
- **Resolución** (mm/px) y **Tamaño (An×Al)** (px) : resolución y tamaño de la vista mostrada.
- **Guardar** : guarda el patrón en un archivo con el rango y la resolución seleccionados al lado. El formato (PNG / TIFF / EMF / SVG / PDF) se elige en el cuadro de diálogo de guardado. EMF, SVG y PDF conservan las líneas de Kikuchi y las etiquetas de índices como vectores.
    - **Pattern values (\*.csv)** escribe las intensidades sin procesar en la rejilla de píxeles del detector. Sus líneas de cabecera `#` registran las condiciones (cristal, ráster y tamaño de píxel del detector, voltaje, inclinaciones del detector y de la muestra en grados, X/Y/Z del detector, …) y el mínimo y el máximo.
    - Un TIFF se escribe en escala de grises de 16 bits cuando el rango es **Detector**, se muestra **EBSD dinámico** y no se superpone ninguna imagen experimental. El patrón se asigna linealmente desde su propio mínimo–máximo a 0–65535 (la barra de estado indica los dos valores), y las **Superposiciones** se omiten. Use la exportación csv si necesita valores absolutos.
- **Copiar** : copia el patrón al portapapeles con el rango y el formato seleccionados al lado.
    - **Vista actual** copia el área mostrada actualmente (con su desplazamiento y zoom); **Detector** copia solo el área del detector, sin el marco amarillo.
    - **emf** conserva las líneas de Kikuchi y las etiquetas de índices como vectores; **bmp** rasteriza todo.
    - **Ajustar a la resolución del detector** copia un píxel de imagen por píxel del detector. Si se desmarca la casilla, se usa la resolución en pantalla. En ambos casos, si el lado mayor supera los 4096 px, la imagen se reduce hasta ese límite.

### Imagen simulada

Hasta que se crea el primer patrón maestro, están desactivados la ponderación por BSE, la selección de energía y profundidad y los ajustes de brillo, contraste y color.

- **Con distribuciones angulares/de energía de BSE** (activado por defecto) : compone el patrón ponderando con la distribución de BSE (energía, profundidad y dirección) en lugar de mostrar un solo corte.
- **Energía** / **Profundidad** : si la opción anterior está desactivada, seleccionan el corte de energía/profundidad mostrado.
- **Brillo** (**Mín** / **Máx**), **Contraste**, **Polaridad**, **Color** : Brillo fija los puntos de negro y de blanco como porcentaje del rango de visualización. Contraste fija la anchura de ese rango manteniendo fijo el centro: 0 es el rango de intensidad del propio patrón, −1 es diez veces más ancho y +1, una décima parte. También se pueden elegir la polaridad y la escala de color.
- **Aplanar el fondo** (**FWHM**, px; desactivado por defecto, 100 px) : resta al patrón una copia desenfocada con una gaussiana, eliminando el fondo de variación lenta para poder comparar bandas y ejes de zona con un patrón experimental corregido de fondo. La anchura a media altura se da en píxeles del detector y no depende del zoom. Afecta a la imagen mostrada y a la exportación PNG/TIFF; la exportación CSV conserva los valores brutos.

### Imagen experimental

![Imagen experimental](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Suelte un archivo de imagen EBSD (TIFF, PNG, BMP o JPEG; los TIFF de 16 bits se leen con toda su profundidad) en cualquier punto de la ventana para cargarlo como patrón experimental. Se dibuja sobre el área del detector, encima del patrón simulado y debajo de las líneas de Kikuchi. **Ancho** y **Alto** del detector se ajustan al tamaño de la imagen, de modo que un píxel del detector corresponde a un píxel de la imagen (**Resolución** no cambia).

- **Brillo** (**Mín** / **Máx**), **Contraste** : los mismos ajustes que para el [patrón simulado](#imagen-simulada), pero actúan solo sobre la imagen experimental.
- **Aplanar el fondo** (**FWHM**, px; desactivado por defecto, 100 px) : la misma corrección de fondo que para el patrón simulado, aplicada a la imagen experimental. Los deslizadores de brillo actúan entonces sobre los valores aplanados.
- **Ajustar a la imagen** : ajusta **Mín**, **Máx** y **Contraste** del patrón simulado para que los percentiles 2 y 98 de su distribución de intensidades se vean con los mismos tonos de gris que los de la imagen experimental. No hace falta que las orientaciones coincidan, y unos pocos píxeles brillantes de los ejes de zona o valores atípicos influyen poco. No modifica **Polaridad**, **Color** ni las dos opciones **Aplanar el fondo**. Antes de pulsar el botón, aplane ambas imágenes o ninguna.
- **Opacidad** : opacidad de la imagen superpuesta, de 0 (invisible) a 100 % (opaca).

La orientación se puede buscar con uno de los dos motores.

- **Búsqueda Radon** : compara plantillas cinemáticas de bandas de Kikuchi con el mapa de Radon (detección de rectas) de la imagen experimental. Funciona sin patrón maestro. Si lo hay, los candidatos se ordenan combinando la puntuación de Radon con la ZNCC robusta (correlación cruzada normalizada de media cero) respecto al patrón simulado.
- **Búsqueda por diccionario** : genera patrones para una malla de orientaciones a partir del patrón maestro, los compara con la imagen experimental mediante ZNCC robusta y ordena los candidatos según la puntuación de Radon y la ZNCC. Se requiere un patrón maestro.

**Buscar candidatos de orientación** ejecuta el método seleccionado y muestra hasta 10 candidatos, del mejor al peor. Si hay un patrón maestro, se refina la orientación del mejor candidato por correlación de imágenes. La imagen no necesita corrección del fondo: antes de la búsqueda y de **Calibrar geometría** se divide por su fondo suave. El ajuste **Aplanar el fondo** no influye en el resultado.

Con **+ geometría** activado se busca también la posición del detector: X dentro de ±3 mm y Z dentro de ±12 mm; Y se ajusta en los mejores candidatos. Úselo cuando la posición del detector pueda tener un error de algunos mm. Requiere un patrón maestro y tarda mucho más. Al elegir un candidato se aplican su orientación y su posición del detector.

| Columna | Significado |
|---------|-------------|
| **#** | Rango (0 = el mejor) |
| **Score** | Valor *z* de la evidencia de bandas de Radon |
| **Bands** | Bandas coincidentes / bandas previstas en el campo de visión. Solo se usa en la búsqueda de Radon. En la búsqueda por diccionario se muestra 0/0 |
| **ZNCC** | Correlación con el patrón simulado |
| **Strong bands (hkl)** | Índices de las bandas emparejadas (solo búsqueda Radon) |

**Al hacer clic en una fila, la orientación elegida se aplica a todo el programa**, incluidos el patrón simulado y todas las demás ventanas.

### Selección manual de ejes de zona {#zone-axis-picking}

La orientación también puede hallarse a partir de intersecciones de bandas (ejes de zona) seleccionadas a mano sobre la imagen experimental.

- **Eje de zona** : activa la selección. Un doble clic izquierdo sobre el patrón añade un punto. Un clic izquierdo selecciona, y <kbd>CTRL</kbd> + clic derecho elimina, el punto situado a menos de 5 píxeles de pantalla. El punto seleccionado se dibuja en amarillo y los demás en cian, todos numerados.
- **[u v w]** : el índice de eje de zona del punto seleccionado. Déjelo en 0 0 0 para que la búsqueda lo asigne; escribir un índice restringe la búsqueda (útil para cristales de baja simetría y ejes de índices altos).
- **+ geometría** : optimiza el centro del detector (X, Y, Z, mm) junto con la orientación, minimizando el residuo en píxeles entre las posiciones predichas y seleccionadas de los ejes de zona. Necesita al menos 4 puntos asignados; al elegir un candidato se aplica también el centro del detector.
- **Buscar** : busca las orientaciones que explican los ejes de zona seleccionados. Se necesitan al menos 2 puntos, pero con dos pueden quedar varios candidatos; tres suelen bastar. La tolerancia angular es de 2°, y se reintenta con 5° si no se encuentra nada. Se escriben hasta 10 candidatos en la misma tabla de candidatos.
- **Borrar** : elimina todos los puntos seleccionados, los índices escritos y los candidatos de la última búsqueda por ejes de zona (no se puede deshacer). Cargar una nueva imagen experimental tiene el mismo efecto.

**Calibrar geometría** refina la geometría del detector —centro del patrón (PC) y distancia del detector (DD)— alternándola con la orientación, maximizando la ZNCC entre los patrones simulado y experimental. Requiere el patrón maestro. Se conservan la inclinación del detector y el lado (+Y o −Y) en que está colocado, y el resultado se escribe en los campos **Coordenadas del centro del detector** X/Y/Z. Si el centro del patrón se desplaza lo bastante poco durante el barrido del haz del SEM, la calibración inicial del experimento puede servir para toda una serie de imágenes.

---

## Véase también

- [Trayectorias electrónicas](8-electron-trajectory.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Apéndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md)
