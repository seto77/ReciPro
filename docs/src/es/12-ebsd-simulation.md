# Simulación EBSD

El **Simulador EBSD** calcula por teoría dinámica los patrones de difracción de electrones retrodispersados (EBSD), también llamados patrones de Kikuchi, que se obtienen en un microscopio electrónico de barrido (SEM). Mediante una simulación de Monte Carlo determina la distribución de los electrones retrodispersados (BSE) en función del ángulo, la energía y la profundidad. A continuación, calcula el **patrón maestro** del cristal por el método de las ondas de Bloch y lo proyecta sobre el detector para la orientación actual del cristal. También puede cargar una imagen EBSD experimental e **indexarla**. El programa busca automáticamente la orientación que mejor explica la imagen (véase [Imagen experimental](#imagen-experimental)).

![Simulador EBSD](../assets/cap-es-auto/FormEBSD.png)

La ventana tiene tres columnas.

- **Izquierda** : condiciones de simulación. Las pestañas seleccionan **Geometría** (geometría de muestra/detector y una vista 3D), **Distribución BSE** (distribuciones de electrones retrodispersados) y **Superposiciones** (líneas de Kikuchi y otras anotaciones).
- **Centro** : el patrón EBSD (de Kikuchi) para la orientación actual del cristal. Debajo, las pestañas seleccionan **Imagen simulada** e **Imagen experimental**.
- **Derecha** : el patrón maestro independiente de la orientación, en las pestañas **2D** y **3D**.

La barra de estado inferior muestra el progreso del cálculo en curso y un resumen de su resultado. Si la ventana es estrecha, un mensaje largo se corta en el borde derecho; al pasar el ratón por encima se muestra el mensaje completo.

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

La vista central del patrón EBSD (de Kikuchi) y las vistas del patrón maestro de la derecha responden a acciones de ratón diferentes.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Arrastrar con el botón izquierdo el patrón cerca del centro | Inclinar el cristal |
| Arrastrar con el botón izquierdo la zona exterior del patrón | Girar el cristal |
| Rueda del ratón arriba / abajo sobre el patrón | Acercar (×2) / alejar (×1/2) el zoom en el cursor |
| Clic derecho / arrastrar un rectángulo con el botón derecho sobre el patrón | Alejar el zoom (×1/1.2) / acercar al rectángulo |
| Doble clic sobre el patrón | Seleccionar la subcelda del detector bajo el cursor y mostrar su estadística (con la selección **Zone axis** activada: añade un eje de zona; véase [Selección manual de ejes de zona](#zone-axis-picking)) |
| Soltar un archivo de imagen sobre la ventana o pulsar <kbd>CTRL</kbd>+<kbd>O</kbd> | Cargarlo como imagen EBSD experimental |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Guardar el patrón EBSD (equivale a **Guardar** sobre el patrón) |
| Arrastrar con el botón izquierdo una vista 3D (geometría / esfera maestra) | Rotarla |
| Arrastrar con el botón derecho, o rueda del ratón, sobre una vista 3D | Zoom |
| <kbd>CTRL</kbd> + doble clic derecho sobre una vista 3D | Alternar ortográfica / perspectiva |
| Arrastrar / rueda sobre el patrón maestro 2D | Desplazar / hacer zoom en la imagen |

Estas combinaciones también figuran en el menú **Atajos de teclado** de la ventana.

Las vistas 3D usan la [navegación de vista](21-shortcuts.md) estándar de ReciPro (desplazamiento desactivado).

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para una visión general de cada ventana.

---

## Flujo de trabajo

Al pulsar **Crear patrón maestro** se ejecutan en orden los siguientes pasos.

1. **Simulación de BSE por el método de Monte Carlo** : se siguen las trayectorias de 5 millones de electrones incidentes en la muestra con la composición, la densidad, el voltaje de aceleración y la inclinación actuales. Para la dispersión elástica se usan las secciones eficaces de Mott/NIST y para la inelástica, un modelo de respuesta dieléctrica. Se obtiene así la distribución conjunta de *profundidad de la fuente de retrodispersión × dirección de salida × energía de salida* de los electrones retrodispersados. Si no ha cambiado ninguna condición que afecte al transporte de electrones desde el último cálculo, se reutiliza su resultado.
2. **Selección automática de rango** : a partir de esa distribución, se fijan automáticamente el rango de energía (desde la energía incidente hasta un valor aproximadamente igual a esa energía menos el percentil 95 de la pérdida de energía) y el rango de profundidad usados en el cálculo dinámico. Aquí la profundidad es el espesor del patrón maestro, es decir, la longitud de trayectoria medida a lo largo de la dirección de salida (profundidad de la fuente ÷ cos χ, donde χ es el ángulo entre la dirección de salida y la normal a la superficie de la muestra). El rango de profundidad llega hasta el percentil 99,9 de esa longitud de trayectoria para los electrones que alcanzan el detector (redondeado hacia arriba a dos cifras significativas) y se divide en 40 pasos desiguales, más finos cerca de la superficie.
3. **Creación del patrón maestro** : para cada energía y profundidad, el método de las ondas de Bloch calcula la intensidad de difracción de los electrones retrodispersados en cada dirección. El resultado se almacena en una malla de celdas de igual área (Roşca–Lambert).
4. **Proyección ponderada sobre el detector** : para la orientación actual del cristal, se consulta en el patrón maestro la intensidad correspondiente a la dirección de cada píxel del detector para cada energía y profundidad. Si se activa la ponderación por BSE, estas contribuciones se combinan según la distribución de direcciones de salida, energías y profundidades de la fuente para formar el patrón de Kikuchi.

Con **Rangos de energía y profundidad automáticos (MC)** activado (opción predeterminada), los rangos se fijan en los pasos 1–2 y los campos son de solo lectura. Desactive la opción para introducir los rangos a mano. La simulación de Monte Carlo respetará los valores introducidos, que se guardan para el siguiente inicio. <!-- 261106Cl 作者の決定 C11 --> No se crea el patrón si el límite inferior de un rango es mayor o igual que su límite superior, si la energía supera la de los electrones incidentes (se comprueba antes de iniciar la simulación de Monte Carlo), si el límite superior de energía queda por debajo del mínimo automático o si el límite inferior de profundidad alcanza o supera el máximo automático. Un mensaje indica el motivo y los valores. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Geometría

### Condiciones de SEM & muestra

![Condiciones de SEM & muestra](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energía** : energía de los electrones incidentes (keV). El valor se restaura en el siguiente arranque, junto con los rangos de energía y profundidad introducidos a mano. <!-- 261106Cl 仕上げ R3 D4: FormEBSD.AcceleratingVoltageKV をレジストリに保存 -->
- **Long. de onda** : longitud de onda del electrón, vinculada a Energía. **Unit** selecciona Å o nm.
- **Inclinación de muestra** : ángulo de inclinación de la muestra (típicamente −70°). La gran inclinación en EBSD aumenta el rendimiento de electrones retrodispersados. Al cambiarla se descartan los resultados de Monte Carlo (las distribuciones BSE y sus pesos; vuelva a pulsar **Simular**); el patrón maestro no depende de la inclinación y se conserva. <!-- 261106Cl 作者の決定 F17 -->

### Geometría EBSD

![Geometría EBSD](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

El detector (pantalla de fósforo) es un rectángulo definido por un número de píxeles y un tamaño de píxel.

- **Tamaño e inclinación** : **Inclinación** es la inclinación de la pantalla del detector (°), medida desde el plano horizontal (perpendicular al haz): 0° = pantalla horizontal, 90° = pantalla vertical (el valor predeterminado). **Ancho** y **Alto** son el número de píxeles del detector. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Resolución** : el tamaño físico de un píxel del detector (mm/px). Por tanto, el tamaño físico del detector es Ancho × Resolución por Alto × Resolución.
- **Coordenadas del centro del detector** : posición **X**, **Y**, **Z** del centro del detector relativa al punto de impacto del haz (mm), en el sistema del microscopio (laboratorio). **Y** es el desplazamiento horizontal perpendicular tanto al haz (Z) como al eje de inclinación de la muestra (X), no una dirección dentro de la superficie inclinada de la muestra. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y y Z, junto con la inclinación, determinan la longitud de cámara; X es el desplazamiento izquierda-derecha.

Al cargar una imagen experimental, **Ancho** y **Alto** se ajustan al tamaño de la imagen, de modo que un píxel del detector corresponde a un píxel de la imagen (la **Resolución** no cambia).

La geometría puede inspeccionarse en la vista 3D de la pestaña **Geometría**.

![Geometría 3D](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La placa gris es la muestra, la placa rectangular verde es el detector y el **+Z (=beam)** violeta es el haz incidente. También se muestran los ejes **a / b / c** del cristal (fijos a la muestra). Los botones **Vista de pájaro**, **Normal a la superficie**, **Eje X (eje de rotación)** y **Eje Z (dirección del haz)** ajustan la vista a direcciones estándar. Consulte el [Apéndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) para las definiciones del sistema de coordenadas.

---

## Distribución BSE

![Distribución BSE](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

La pestaña **Distribución BSE** muestra las distribuciones de Monte Carlo de los electrones retrodispersados. Use **Simular** para recalcularlas. Solo se ejecuta un Monte Carlo a la vez: mientras hay uno en marcha (iniciado con **Simular** o por el primer paso de **Crear patrón maestro**), **Simular** no inicia otro, y la barra de estado le pide que espere o que pulse **Detener**. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- El **estereograma** muestra la distribución angular de los electrones retrodispersados (histograma de las direcciones de salida). El centro corresponde a la normal a la superficie. El contorno amarillo delimita el rectángulo que abarca el detector. **Dibujar ejes** superpone los ejes del cristal. Puede ajustar la escala de color (**Min**, **Max** y **Color**) y la resolución angular nominal del histograma (**Resolución**). El radio de la proyección equivalente se divide en partes iguales, por lo que la anchura angular varía con la posición.
- **ΔE (keV)** : distribución de pérdida de energía de los electrones retrodispersados.
- **Profundidad (nm)** : distribución de la profundidad de la fuente de los electrones retrodispersados detectados, según la define **Profundidad de la fuente (MC)** (por defecto: el último evento de dispersión inelástica), la misma definición de profundidad que pondera el patrón maestro.

Estas distribuciones se calculan con el mismo motor de Monte Carlo que [Trayectorias electrónicas](8-electron-trajectory.md) y se usan para ponderar el patrón maestro. Al cambiar el cristal o el voltaje de aceleración se descartan estos resultados junto con el patrón maestro (un cambio hecho con la ventana cerrada surte efecto al volver a abrirla); la barra de estado indica qué se ha descartado. Haga doble clic en el gráfico **ΔE** o **Profundidad** para copiar sus valores al portapapeles como texto (x e y, separados por tabulaciones). <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Superposiciones

![Superposiciones](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

La pestaña **Superposiciones** configura las anotaciones dibujadas sobre el patrón EBSD.

- **Color de fondo** : color de fondo.
- **Contorno del detector** : el contorno del detector. **Mostrar marco** (el rectángulo amarillo en el borde del detector) / **Mostrar malla** (rejilla de división).
- **Mostrar líneas de Kikuchi** : dibujar líneas de Kikuchi. **Anchura de línea** / **Color**, y **Aplicar factores de estructura a la intensidad de las líneas de Kikuchi** (cuanto más débil es la reflexión, más se acerca el color de la línea al del fondo).
- **Criterios de líneas de Kikuchi** : con **Factor de estructura** se trazan las líneas de las *N* reflexiones con mayor módulo del factor de estructura (**Máx.**), incluidas las reflexiones consecutivas equivalentes por simetría a la última del grupo. Con **Corte 1/d** se trazan las de las reflexiones cuyo 1/d es inferior al umbral (nm⁻¹). Al cambiar de criterio, las líneas se actualizan de inmediato. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Mostrar índices de líneas de Kikuchi** : mostrar los índices de las líneas de Kikuchi (bandas).
- **Mostrar índices de ejes de zona** : mostrar los índices de eje de zona.
- **Ajustes de texto** : **Tamaño de texto** / **Color** de las etiquetas de índices.

---

## Patrón maestro

![Patrón maestro](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

El patrón maestro es la intensidad de difracción de retrodispersión sobre todas las direcciones, calculada de antemano por la teoría dinámica con **Crear patrón maestro** (**Detener** interrumpe el cálculo en curso).

Si algún sitio atómico no tiene parámetro de desplazamiento atómico (B sin definir o prácticamente nulo), el cálculo de Monte Carlo y el patrón maestro usan para ese sitio un B isótropo de 0,5 Å². No aparece ningún cuadro de diálogo y el cristal no se modifica. La barra de estado muestra una nota como *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, y los nombres de los sitios se guardan en el archivo del patrón maestro (`*.rpmp`). Con B = 0 esos sitios no contribuirían a la absorción por dispersión térmica difusa, y si todos los sitios tuvieran B = 0 el patrón maestro con **Fuente no local** quedaría vacío. Los sitios con parámetros anisótropos (Bij) no se modifican. Si conoce los valores reales, introdúzcalos en la ventana principal. Para escribir B = 0,5 Å² en el propio cristal, de modo que los demás cálculos también lo usen, pulse **Completar B** (solo aparece cuando existen tales sitios).

Para EBSD no es necesario modificar el cristal. **Guarde primero el patrón maestro si desea conservarlo.** Al confirmar **Completar B** con **OK**, se modifica el cristal y se borran el patrón maestro actual y los resultados de Monte Carlo.

**Guardar** escribe el patrón maestro actual en un archivo (`*.rpmp`, ReciPro master pattern). Si están disponibles los electrones de la simulación de Monte Carlo, también se guardan. **Cargar** permite leer el archivo sin volver a crear el patrón. Deben coincidir el cristal (celda, átomos y B) y el voltaje de aceleración. Si hay diferencias, se indica el motivo. Los archivos guardados con esta versión contienen también el cristal. Puede optar por añadirlo a la lista de cristales, ajustar el voltaje de aceleración y cargar el archivo. Si se guardó con la v.4.954, el cristal no se puede recuperar y deberá seleccionar el mismo cristal antes de cargar el archivo. Si el archivo contiene los electrones de la simulación de Monte Carlo y coinciden la inclinación de la muestra y el umbral de energía, la simulación no se repite y el resultado es idéntico cada vez que se carga el archivo. Para reutilizar los electrones guardados también deben coincidir las condiciones del transporte de electrones y el número de electrones incidentes. Los archivos guardados con la v.4.957 o anteriores no contienen las condiciones del transporte, por lo que la simulación de Monte Carlo se repite. Si se calculó con una versión anterior del modelo físico, el archivo se carga y aparece un aviso en la barra de estado. Para usar el modelo actual, vuelva a crear el patrón. Con una rejilla de 512, el archivo ocupa unos 0,6–0,8 GB y se carga en un segundo aproximadamente. Los archivos anteriores a la v.4.954 ocupan unos 1,3 GB y aún se pueden leer. Por ejemplo, desde la v.4.955 se usan los factores de dispersión elástica de Kirkland para los átomos neutros. Al cargar un archivo anterior, se conservan los valores de Peng sin recalcularlos.

- Pestaña **2D** : proyección de igual área (de Lambert) de un hemisferio. **Hemisferio** selecciona el hemisferio proyectado (+Z / −Z).
- Pestaña **3D** : una esfera con la intensidad mapeada sobre ella. Puede rotarse con el ratón, y un recuadro en la parte superior izquierda muestra los ejes del cristal sincronizados (a/b/c). **Etiquetas de ejes** / **Flechas de ejes** alternan las etiquetas/flechas, y **Ver según** mira a lo largo del eje de zona [u v w] introducido al lado.
- Los controles deslizantes **Energía** y **Profundidad** seleccionan la combinación de energía y profundidad que se muestra en la vista previa.
- Cualquiera de las vistas puede enviarse al portapapeles con **Copiar**.
- **Guardar vídeo** (pestaña **3D**) : guarda un vídeo (MP4) del patrón maestro esférico en rotación. La dirección de rotación, la velocidad, la duración, los fps y la calidad se ajustan en el mismo cuadro de diálogo «Movie setting» que en el [Visor de estructura](5-structure-viewer.md). Solo gira esta vista 3D; la orientación del cristal (los ángulos de Euler de la ventana principal) no cambia.

![Patrón maestro, pestaña 3D](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parámetros de simulación dinámica

![Parámetros de simulación dinámica](../assets/cap-es-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Número de ondas difractadas** : número de haces difractados solicitado para el cálculo por ondas de Bloch. Aumentarlo puede mejorar la precisión y eleva el coste de cálculo. El valor predeterminado es 32. Bastan pocos haces para ver las posiciones y anchuras de las bandas, que dependen de la geometría. Las intensidades requieren muchos más. En una prueba con Si a 20 keV (una sola energía, rendimiento ponderado en función de la profundidad), se tomó como referencia un cálculo con 300 haces y el método *dressed-tail*, más preciso. Con 32 haces, las diferencias llegaron al 27 % y con 64, al 26 %. Para comparar intensidades, aumente el número de haces a varios cientos y compruebe que el resultado se estabiliza.
- **Rejilla** : resolución de la rejilla del patrón maestro (píxeles por lado, 64–8192; predeterminado 384). Una rejilla más fina muestra líneas más delgadas y bordes de banda más nítidos, pero el tiempo y la memoria del patrón maestro crecen con el cuadrado de este valor: el patrón maestro de 256 tarda aproximadamente la mitad que el de 384 y conviene para cristales de baja simetría o cuando falta memoria. Las rejillas muy finas requieren una cantidad enorme de memoria (con las 16 energías × 40 profundidades predeterminadas, unos 31 GB con 2048, 118 GB con 4096 y 466 GB con 8192; alrededor del 70 % corresponde al propio patrón maestro terminado), por lo que hay que reducir drásticamente el número de pasos de energía y profundidad para que resulten utilizables. Si se agota la memoria, la barra de estado muestra «MasterPattern failed» y recomienda una rejilla menor.
- **Rangos de energía y profundidad automáticos (MC)** (activado por defecto) : mientras está marcado, la simulación de Monte Carlo fija los dos rangos siguientes y sus casillas son de solo lectura. Si se desmarca, el patrón maestro se construye con los rangos escritos en las casillas (véase [Flujo de trabajo](#flujo-de-trabajo)), y se conservan tanto los rangos como la selección para el próximo inicio. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Energía … hasta … paso …** : rango de energía y paso integrados (keV); fijado automáticamente a partir del resultado de Monte Carlo mientras la casilla anterior está marcada.
- **Profundidad … hasta … paso …** : rango y paso de integración en profundidad (nm). La profundidad se mide a lo largo de la trayectoria de salida y también se fija automáticamente. Como los pasos automáticos son desiguales, los campos muestran a título orientativo la profundidad mínima, el límite superior y el primer intervalo. Para usar profundidades equiespaciadas, desactive la selección automática de rangos e introduzca los límites y el paso deseado.
- **Absorción no local** : calcula por separado para cada dirección cómo la dispersión térmica difusa atenúa las ondas electrónicas en el cristal. Puede ser más preciso, pero el cálculo del patrón maestro tarda mucho más.
- **Fuente no local** (activado por defecto) : sustituye la fuente de retrodispersión localizada en los sitios atómicos por la forma no local del potencial absorbente (U'_back integrado sobre el hemisferio posterior). Ambas usan la misma sección eficaz física: es un cambio de modelo, no un fondo aditivo.
- **Profundidad de la fuente (MC)** determina qué suceso de la simulación de Monte Carlo fija la profundidad de la fuente coherente de retrodispersión para ponderar las contribuciones de cada energía y profundidad. Se puede elegir el último suceso inelástico (valor predeterminado), el último suceso de transporte de cualquier tipo o el último suceso de decoherencia. En este último caso, el origen de la onda solo se redefine si el suceso está lo bastante localizado para que quede en la muestra información sobre qué átomo dispersó el electrón. En los sucesos elásticos, esto ocurre con la probabilidad de dispersión térmica difusa 1 − exp(−2B s²) del factor de Debye–Waller. La dispersión coherente de Bragg ya está incluida en las ondas de Bloch y no reinicia la fuente. En los sucesos inelásticos, la fuente se reinicia siempre que se excite una capa interna o que la pérdida de energía sea alta. Para las excitaciones de valencia solo se cuenta la fracción cuya transferencia de momento supera el umbral de los plasmones q_c = ω_p/v_F. Los plasmones y los pares electrón–hueco deslocalizados conservan el estado de Bloch. Cuanto más superficial es la fuente, más débil es la modulación de Kikuchi. Así, la última opción determina el fondo difuso solo a partir del transporte, sin parámetros libres. Al cambiar de opción se reagrupan los electrones guardados sin repetir la simulación de Monte Carlo.
- **El contraste cae con la pérdida de energía** (activado por defecto) : multiplica el contraste de Kikuchi de cada intervalo de energía por $A(E) = \exp[-(E_0 - E)/E_c]$, donde $E_0$ es la energía del haz y $E$ la de salida. La parte perdida pasa a un fondo uniforme promediado sobre las direcciones, de modo que se conserva el brillo en ausencia de contraste de bandas. Al volver a iniciar el programa se conserva el estado de la casilla, pero $E_c$ vuelve a su valor predeterminado (0,8 keV con la gaussiana asimétrica y 0,9 keV con el histograma y A por electrón). Los electrones que han perdido mucha energía apenas contribuyen al contraste nítido de Kikuchi. Sin esta corrección, cada intervalo conserva todo su contraste. En una prueba con Si004 a 20 kV, con distribución gaussiana de energías y pesos promediados sobre el detector, se comparó la anchura de cada banda con la obtenida para electrones monocromáticos de energía $E_0$. La mediana de los cocientes de anchuras de las distintas reflexiones fue de aproximadamente 1,12. $E_c$ es un parámetro efectivo y no una constante del material. Cuanto menor es, mayor es la atenuación. El valor predeterminado de 0,8 keV para la gaussiana asimétrica se calibró en las condiciones de cálculo originales a partir de las anchuras de banda de un patrón de Si medido a 20 kV (datos Si004, cociente de longitudes de onda efectivas α ≈ 1,017). Los valores calibrados dependen del material y de las reflexiones elegidas. En la botallackita se obtuvieron unos 0,43–0,71 keV según la selección de reflexiones. Para comparar cuantitativamente las anchuras de las bandas, recalibre $E_c$ cuando cambie la malla de energías y profundidades, el método de síntesis o el criterio de evaluación. Al cambiar $E_c$ solo se vuelven a ponderar los intervalos existentes, sin recalcular el patrón maestro ni repetir la simulación de Monte Carlo.
- **Capa amorfa superficial** : espesor (nm) de una capa superficial no cristalina (óxido nativo, contaminación o daños por pulido o adelgazamiento iónico). Los electrones cuya fuente de retrodispersión coherente se encuentra en la capa no presentan modulación de Kikuchi. Se añaden como contribución uniforme promediada sobre las direcciones, con la ponderación de energía elegida. La profundidad de las fuentes situadas bajo la capa se mide desde la interfaz entre el cristal y la capa. Para aproximar el transporte de electrones a través de la capa se usan la composición y la densidad del cristal. El valor 0 desactiva esta opción. Al modificarlo se reagrupan los electrones guardados sin repetir la simulación de Monte Carlo.
- **Ponderar por respuesta del fósforo** (activo por defecto, E_dead = 2 keV) : pondera cada electrón de la simulación de Monte Carlo por el rendimiento luminoso de una pantalla de fósforo, φ(E) = max(0, E − E_dead), en lugar de contar cada electrón una vez. Los electrones de mayor energía salen de la muestra inclinada más hacia adelante, por lo que la ponderación reduce el gradiente de intensidad de arriba abajo del patrón (para Si a 20 kV de unos 2,5 a 1,7 a lo largo del detector) y reduce ligeramente el brillo de los ejes de zona. La ponderación se aplica al agrupar los electrones por regiones del plano del detector y al calcular la distribución de energías en cada región. Al cambiar la opción se reagrupan los electrones guardados sin repetir la simulación de Monte Carlo. Desactívela si usa un detector directo con recuento de electrones. E_dead es la energía umbral debida a la capa muerta del fósforo. En una pantalla P43 recubierta de aluminio, los valores típicos son de 0–3 keV.
- **Energy filter  E >** (keV, desactivado por defecto con 0) : filtro ideal de paso alto situado delante del detector. Si el umbral es positivo e inferior a la energía incidente, se excluyen los electrones cuya energía de salida es menor o igual que el umbral. Si el umbral alcanza o supera la energía incidente, el filtro se desactiva. Al cambiarlo se reagrupan los electrones guardados sin repetir la simulación de Monte Carlo ni volver a crear el patrón maestro.
- **Distribución de energía desde histograma MC** (desactivado por defecto) : para cada intervalo angular, obtiene la distribución de energías de salida a partir del histograma original de Monte Carlo. Cada contribución se pondera por φ y se reparte linealmente entre los dos niveles de energía vecinos del patrón maestro. Con la opción desactivada se usa una gaussiana asimétrica ajustada a la media y a las dispersiones a ambos lados de esta. La aproximación gaussiana puede subestimar el pico próximo a la energía del haz en un factor de 2–3 y hacer que las bandas parezcan más anchas. Al activar la opción, A(E) de **El contraste cae con la pérdida de energía** se evalúa también a la energía de salida de cada electrón antes de repartir su contribución entre los niveles de energía, en vez de evaluarse en cada nivel. En el modo de histograma con A(E) por electrón, si aún no se ha editado E_c, se adopta el valor provisional de 0,9 keV obtenido a partir de la mediana de las anchuras de 18 bandas fijas de Si004 a 20 kV. Otros criterios, como la correlación de toda la imagen, dan valores distintos. Tras editar E_c, se conserva el valor introducido al cambiar de distribución. El cambio reagrupa los electrones guardados sin repetir la simulación de Monte Carlo.

---

## Patrón EBSD

![Patrón EBSD](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

El panel central muestra el patrón EBSD (de bandas de Kikuchi) para la orientación actual del cristal. La barra situada encima del patrón controla qué se dibuja y cómo se copia.

- **EBSD dinámico** : proyecta el patrón maestro construido sobre el detector; sin marcar sólo queda el fondo.
- **Superposiciones** : dibuja las líneas de Kikuchi, los índices y el contorno del detector configurados en la pestaña **Superposiciones**.
- **Imagen experimental** : superpone la imagen experimental cargada (véase más abajo).
- **Invertir I-D** : refleja el patrón y todas sus superposiciones de izquierda a derecha. Sin marcar (opción predeterminada) es la vista desde el detector hacia la muestra, es decir, el patrón tal como lo registra una cámara EBSD; márquelo sólo si su imagen experimental tiene la quiralidad opuesta.
- **Resolución** (mm/px) y **Tamaño (An×Al)** (px) : resolución y tamaño de la vista mostrada.
- **Guardar** : guarda el patrón en un archivo con el rango y la resolución seleccionados al lado. El formato (PNG / TIFF / EMF / SVG / PDF) se elige en el cuadro de diálogo de guardado. EMF, SVG y PDF conservan las líneas de Kikuchi y las etiquetas de índices como vectores. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** escribe, en lugar de una imagen, las intensidades sin procesar en la rejilla de píxeles del detector. Sus líneas de cabecera `#` registran las condiciones (cristal, ráster y tamaño de píxel del detector, voltaje, inclinaciones del detector y de la muestra en grados, X/Y/Z del detector, …) y el mínimo y el máximo. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - Un TIFF se escribe en escala de grises de 16 bits (sin cuantizar a 256 niveles) cuando el rango es **Detector**, se muestra **EBSD dinámico** y no se superpone ninguna imagen experimental (no hay ninguna cargada o **Imagen experimental** está desmarcada). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> En ese caso las **Superposiciones** se omiten sea cual sea su casilla, y los valores de píxel son el patrón asignado linealmente desde su propio mínimo–máximo a 0–65535 (el mínimo y el máximo usados se indican en la barra de estado; use la exportación csv si necesita valores absolutos).
- **Copiar** : copia el patrón al portapapeles con el rango y el formato seleccionados al lado.
  - **Vista actual** copia el área mostrada actualmente (con su desplazamiento y zoom); **Detector** copia sólo el área del detector, en cuyo caso se omite el marco amarillo para que la imagen termine exactamente en el borde del detector.
  - **emf** copia un metarchivo mejorado (Enhanced Metafile), conservando las líneas de Kikuchi y las etiquetas de índices como vectores; **bmp** rasteriza todo.
  - **Ajustar a la resolución del detector** copia normalmente un píxel de imagen por píxel del detector. Si se desmarca la casilla, se usa la resolución en pantalla. En ambos casos, si el lado mayor supera los 4096 px, la imagen se reduce proporcionalmente hasta ese límite.

### Imagen simulada

Antes de crear el primer patrón maestro solo están desactivados los controles de visualización de la parte inferior (distribuciones de BSE, selección de energía y profundidad, brillo, contraste y color). Los ajustes de Monte Carlo (**Profundidad de la fuente (MC)**, **El contraste cae con la pérdida de energía**, **Capa amorfa superficial**, **Ponderar por respuesta del fósforo**, **Energy filter  E >**, **Distribución de energía desde histograma MC**) pueden cambiarse desde el principio. <!-- 261106Cl 作者の決定 F16 -->

- **Con distribuciones angulares/de energía de BSE** está activado por defecto. El patrón se obtiene ponderando las contribuciones de cada energía, profundidad y dirección según la distribución de BSE.
- **Energía** y **Profundidad** permiten elegir una sola combinación de energía y profundidad para mostrar el patrón cuando la opción anterior está desactivada.
- **Brillo** (**Mín** / **Máx**), **Contraste**, **Polaridad**, **Color** : los puntos de negro y de blanco del patrón simulado como porcentaje del rango de visualización (deslizadores lineales), la anchura de ese rango, su polaridad y la escala de color. Con Contraste 0 el rango de visualización coincide con el rango de intensidad del propio patrón; -1 lo ensancha diez veces (contraste diez veces menor) y +1 lo reduce a una décima parte, manteniendo fijo el centro.
- **Aplanar el fondo** (**FWHM**, px; desactivado por defecto, 100 px) : resta al patrón simulado una copia desenfocada con una gaussiana, eliminando la distribución de brillo de variación lenta para poder comparar bandas y ejes de zona con un patrón experimental corregido de fondo. La anchura a media altura se da en píxeles del detector y no depende del zoom. Afecta a la imagen mostrada y a la exportación PNG/TIFF; la exportación CSV conserva los valores brutos.

### Imagen experimental

![Imagen experimental](../assets/cap-es-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Suelte un archivo de imagen EBSD (TIFF, PNG, BMP o JPEG; los TIFF de 16 bits se leen con toda su profundidad) en cualquier punto de la ventana para cargarlo como patrón experimental. Se dibuja sobre el área del detector —encima del patrón simulado y debajo de las superposiciones de líneas de Kikuchi—, de modo que la simulación puede compararse directamente con la medida. Al cargar la imagen también se ajustan **Ancho** y **Alto** del detector al tamaño de la imagen.

- **Brillo** (**Mín** / **Máx**), **Contraste** : los puntos de negro y de blanco de la imagen superpuesta como porcentaje de su rango de visualización, y la anchura de ese rango (deslizadores lineales, con el mismo criterio que para el patrón simulado). Actúan sólo sobre la imagen experimental.
- **Aplanar el fondo** (**FWHM**, px; desactivado por defecto, 100 px) : resta a la imagen experimental una copia desenfocada con una gaussiana, eliminando su distribución de brillo de variación lenta. Los deslizadores de intensidad actúan entonces sobre los valores aplanados.
- **Ajustar a la imagen** : ajusta **Mín**, **Máx** y **Contraste** del patrón simulado para que los percentiles 2 y 98 de la distribución de intensidades se vean con los mismos tonos de gris que los percentiles correspondientes de la imagen experimental. Al usar percentiles, el ajuste es independiente de la orientación obtenida e insensible a un fondo uniforme o a unos pocos píxeles brillantes de los ejes de zona. No modifica **Polaridad**, **Color** ni las dos opciones **Aplanar el fondo**. Antes de pulsar el botón, active ambas o desactive ambas.
- **Opacidad** : opacidad de la imagen superpuesta, de 0 (invisible) a 100 % (opaca). Redúzcala para ver el patrón simulado debajo.

A continuación, la orientación que explica la imagen se busca con uno de los dos motores.

- **Búsqueda Radon** : compara plantillas cinemáticas de bandas de Kikuchi con el mapa de Radon (detección de rectas) de la imagen experimental. Funciona sin patrón maestro. Si lo hay, los candidatos se reordenan combinando la puntuación de Radon con la ZNCC robusta (correlación cruzada normalizada de media cero) respecto al patrón simulado.
- **Búsqueda por diccionario** : genera patrones para una malla de orientaciones a partir del patrón maestro dinámico y los compara con la imagen experimental mediante ZNCC robusta. Los candidatos se ordenan según la puntuación de Radon y la ZNCC. Se requiere un patrón maestro. La duración de la búsqueda depende de los ajustes y del equipo.

**Buscar candidatos de orientación** ejecuta el método seleccionado y muestra hasta 10 candidatos, del mejor al peor. Si hay un patrón maestro, se refina la orientación del mejor candidato por correlación de imágenes. La tabla contiene las siguientes columnas.

| Columna | Significado |
|---------|-------------|
| **#** | Rango (0 = el mejor) |
| **Score** | Valor *z* de la evidencia de bandas de Radon |
| **Bands** | Bandas coincidentes / bandas previstas en el campo de visión. Solo se usa en la búsqueda de Radon. En la búsqueda por diccionario se muestra 0/0 |
| **ZNCC** | Correlación con el patrón simulado |
| **Strong bands (hkl)** | Índices de las bandas emparejadas (sólo búsqueda Radon) |

**Al hacer clic en una fila, la orientación elegida se aplica a todo el programa**. El patrón simulado se vuelve a dibujar debajo de la imagen experimental y la orientación del cristal se actualiza en las demás ventanas.

### Selección manual de ejes de zona {#zone-axis-picking}

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

En lugar de comparar la imagen completa, la orientación también puede hallarse a partir de intersecciones de bandas (ejes de zona) seleccionadas a mano sobre la imagen experimental.

- **Zone axis** : activa la selección. Mientras está activa, un doble clic izquierdo sobre el patrón añade un punto, <kbd>CTRL</kbd> + clic derecho elimina el punto situado a menos de 5 píxeles de pantalla, y un clic izquierdo selecciona el punto situado a menos de 5 píxeles de pantalla (dibujado en amarillo; los demás, numerados, en cian). Mientras está desactivada, el doble clic selecciona una celda del detector como de costumbre.
- **[u v w]** : el índice de eje de zona del punto seleccionado. Déjelo en 0 0 0 para que la búsqueda lo asigne; escribir un índice restringe la búsqueda (útil para cristales de baja simetría y ejes de índices altos).
- **+ geometry** : optimiza también el centro del detector (X, Y, Z, mm) junto con la orientación, minimizando el residuo en píxeles entre las posiciones predichas y seleccionadas de los ejes de zona. Necesita al menos 4 puntos asignados; al elegir un candidato se aplica también la geometría refinada.
- **Find** : busca las orientaciones que explican los ejes de zona seleccionados (al menos 2 puntos; tres suelen bastar, dos son ambiguos). La tolerancia angular es de 2°, y se reintenta con 5° si no se encuentra nada. Se escriben hasta 10 candidatos en la misma tabla de candidatos, y al hacer clic en una fila se aplican como se ha descrito arriba.
- **Clear** : elimina todos los puntos seleccionados, los índices escritos y los candidatos de la última búsqueda por ejes de zona (no se puede deshacer). Cargar una nueva imagen experimental tiene el mismo efecto.

**Calibrar geometría** refina la geometría del detector —centro del patrón (PC) y distancia del detector (DD)— alternándola con la orientación, maximizando la ZNCC entre los patrones simulado y experimental. Requiere el patrón maestro, mantiene fija la inclinación del detector y reescribe el resultado en los campos **Coordenadas del centro del detector** X/Y/Z, manteniendo el detector en el lado (+Y o −Y) en que estaba colocado. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> Si el centro del patrón se desplaza lo bastante poco durante el barrido del haz del SEM, la calibración inicial del experimento puede servir para toda una serie de imágenes.

---

## Véase también

- [Trayectorias electrónicas](8-electron-trajectory.md) — simulación de Monte Carlo de trayectorias electrónicas / BSE usada para la ponderación angular/energética/de profundidad.
- [Simulador de difracción](7-diffraction-simulator/index.md) — difracción electrónica dinámica (de ondas de Bloch).
- [Apéndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) — definiciones de los sistemas de coordenadas de muestra/detector.
