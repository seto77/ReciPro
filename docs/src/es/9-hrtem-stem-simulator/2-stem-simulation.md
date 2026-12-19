# Simulación STEM

La **simulación STEM (Scanning Transmission Electron Microscopy)** calcula imágenes de microscopía electrónica de transmisión de barrido mediante el método de ondas de Bloch.

![Simulador en modo STEM](../../assets/cap-es-auto/FormImageSimulator-stem.png)

> Esta página enumera todos los ajustes que aparecen a la derecha cuando **Modo de imagen = STEM**. Para los controles de la izquierda relativos a la visualización del resultado, el brillo y la normalización, consulta la [página de introducción](index.md). Solo se repite a continuación el **objetivo de visualización** específico de STEM.

---

## Introducción

Un haz de electrones convergente se barre sobre la muestra, y los electrones transmitidos y dispersados en cada posición de barrido son recogidos por detectores anulares. ReciPro calcula la imagen STEM con el método de ondas de Bloch (cálculo dinámico).

### Flujo de cálculo

1. Resolver la difracción dinámica para las direcciones de incidencia de la sonda convergente, con uno de los dos [métodos de cálculo](#calculation-methods).
2. Integra la intensidad dispersada sobre el rango angular del detector.
3. Se pueden calcular tanto las contribuciones de dispersión elástica como las de dispersión térmica difusa (TDS).

Consulta el [Apéndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md) para la teoría.

---

## Tipos de detector

| Detector | Rango angular | Contribución principal | Contraste |
|----------|-------------|-------------------|----------|
| **BF** (campo claro) | 0 – ángulo de convergencia | Elástica | Contraste de fase |
| **ABF** (campo claro anular) | Parte interior del ángulo de convergencia | Elástica | Sensible a elementos ligeros |
| **LAADF** (campo oscuro anular de ángulo bajo) | Justo fuera del ángulo de convergencia | Elástica + TDS | Sensible a la deformación |
| **HAADF** (campo oscuro anular de ángulo alto) | Bastante fuera del ángulo de convergencia | TDS (inelástica) | Contraste Z ($\propto Z^2$) |

> **Ajustes típicos de detector** (cada uno disponible con un clic desde el menú contextual de las opciones STEM, todos con ángulo de convergencia α = 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## Parámetros de la muestra

![Parámetros de la muestra](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espesor** : espesor de la muestra (nm). Este valor se ignora en el modo **Imagen en serie**.

---

## Condiciones del TEM

![Condiciones del TEM](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parámetro | Descripción | Predeterminado / típico |
|-----------|-------------|-------------------|
| **Voltaje de acel.** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Tensión de aceleración (kV). La longitud de onda del electrón corregida relativistamente se muestra al lado | 200 kV |
| **Desenfoque Δf** | Desenfoque de la lente objetivo (formadora de la sonda) (nm) | −57.8 nm |
| **Cs** | Coeficiente de aberración esférica (mm). Afecta al tamaño de la sonda | 0.5–1.0 mm |
| **Cc** | Coeficiente de aberración cromática (mm) | 1.0–2.0 mm |
| **ΔV** | Anchura a media altura de la dispersión de energía de los electrones (eV) | 0.5–2.0 eV |

> **β (semiángulo de iluminación) está deshabilitado en el modo STEM**, porque el ángulo de convergencia α asume su función. El desenfoque y Cs entran en la sonda a través de la misma función de aberración $\chi$ que en HRTEM (Δf negativo = subenfoque; véase [Simulación HRTEM](1-hrtem-simulation.md#tem-conditions)). El menú contextual de **Condiciones TEM** (aberraciones a cero, desenfoque de Scherzer, ajustes predefinidos de microscopio) también funciona aquí.

---

## Opciones STEM (óptica)

![Opciones STEM (óptica)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Define la geometría de la sonda convergente y del detector anular. Cada ángulo también se muestra a la derecha convertido a un radio en el espacio recíproco $\sin\theta/\lambda$ (nm⁻¹).

| Parámetro | Descripción | Predeterminado / típico |
|-----------|-------------|-------------------|
| **Semiáng. conv. α** | Semiángulo de la sonda convergente (mrad). Valores mayores dan una sonda más fina y cambian el contraste de difracción | 25 mrad (por defecto); 15–25 mrad |
| **Detector anular — Interior** | Semiángulo interior de captación del detector anular (mrad). La señal dentro de este ángulo se excluye | 0 (por defecto); BF: 0, HAADF: 80 |
| **Detector anular — Exterior** | Semiángulo exterior de captación del detector anular (mrad). La señal fuera de este ángulo se excluye | 20 (por defecto); BF: 5, HAADF: 250 |
| **Tamaño efectivo de la fuente (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Tamaño efectivo de la fuente de electrones (pm). Se aplica tras el cálculo como una convolución gaussiana de cada imagen Elástica / TDS / EDX. Valores mayores difuminan la imagen y reducen el contraste de los detalles finos | 20 pm (por defecto) |

Los ángulos del detector solo se aplican a la imagen STEM de referencia (Elástico / TDS / Elástico & TDS); los mapas STEM-EDX no los usan. Los valores por defecto se aplican solo en el primer inicio; después se restauran los últimos valores utilizados.

---

## Opciones STEM (simulación)

![Opciones STEM (simulación)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : cómo se calcula la imagen: **Auto** (por defecto), **Matriz común** o **Por dirección**. Véase [Métodos de cálculo](#calculation-methods). La línea que empieza por «→» muestra el método para las condiciones actuales: para Matriz común, el número de matrices (antes de que la simetría del cristal lo reduzca) y su dimensión (el número de haces en una matriz); para Por dirección, el motivo por el que no se puede usar Matriz común, si lo hay. Los campos que el método no usa se ocultan; los ajustes cuyo cambio podría permitir Matriz común siguen visibles.
- **Capas HOLZ** (solo Matriz común) : número de zonas de Laue de orden superior incluidas a cada lado de la zona de orden cero, **Auto** (por defecto) o de 0 a 3. Véase [Capas HOLZ](#holz-layers).
- **Límite de dispersión elástica** (solo Matriz común) : mayor ángulo de dispersión elástica incluido en el cálculo (mrad). Sustituye a **Ondas**: un límite mayor pone más haces en cada matriz y alarga el cálculo. Es independiente del ángulo exterior del detector. **Auto** incluye los vectores de onda transversales hasta el borde de la sonda, $\sin\alpha/\lambda$, más 20 nm⁻¹, y al menos hasta 30 nm⁻¹; a 200 kV y α = 25 mrad equivale a unos 75 mrad. Cuando hay que incluir el anillo de la primera zona de Laue, Auto amplía el límite si es posible. La dispersión elástica más allá del límite no está en la imagen: con un límite de 75 mrad, la imagen de un detector de 80–250 mrad contiene solo TDS, y es nula para una red estática. El TDS se calcula en todo el detector.
- **Resolución angular** : paso entre las direcciones de incidencia de la sonda (mrad, por defecto 0.4). Valores menores muestrean la sonda con más finura, pero son más lentos. Matriz común divide los vectores de la red recíproca en pasos iguales no mayores que este valor, y la línea bajo el campo muestra el resultado (por ejemplo, `13,053 direcciones incidentes, paso 0.388 mrad`). Por dirección usa una cuadrícula cuadrada $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, de la que solo se calculan las direcciones dentro de un disco un 5 % mayor que el ángulo de convergencia (margen para la interpolación), y la línea muestra la cuadrícula (por ejemplo, `Rejilla: 132²`). En ambos, el número de direcciones crece como el cuadrado de $\alpha/\Delta\alpha$. Para la convergencia medida, véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espesor de capa (TDS)** (solo Por dirección) : espesor de la rebanada de la muestra (nm, por defecto 1, intervalo 0.1–10) usado al calcular la intensidad TDS (térmica difusa, inelástica). Valores menores son más precisos pero más lentos.
- **Usado** (**Base usada** para Por dirección) : las líneas de la parte inferior del cuadro describen el cálculo de la imagen mostrada. Para Matriz común dan el número de matrices resueltas, su mayor dimensión, las capas HOLZ y el límite de dispersión elástica. Una línea naranja significa que falta todo o parte del anillo de la primera zona de Laue aunque su amortiguamiento térmico estimado es débil; las intensidades de campo claro de muestras gruesas pueden ser entonces varios puntos porcentuales demasiado altas. Para Por dirección, véase [Haces de Por dirección](#per-direction-basis). Para ver los detalles, señale la barra de estado o use la macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

!!! tip "Para un primer cálculo"
    Deje **Método**, **Capas HOLZ** y **Límite de dispersión elástica** en **Auto**. La línea «→» muestra el método antes del cálculo, y las líneas de la parte inferior del cuadro muestran lo que se usó para la imagen mostrada. Antes de comparar intensidades de forma cuantitativa, compruebe la convergencia como se describe en [Precisión y límites](#method-accuracy).

| | Matriz común | Por dirección |
|---|---|---|
| Matrices que resolver | Una matriz compartida por muchas direcciones de incidencia | Una matriz para cada dirección de incidencia |
| Cuadrícula de direcciones de incidencia | Alineada con la red recíproca | Cuadrada |
| Entre las direcciones | Sin interpolación | Las amplitudes se interpolan |
| Haces en una matriz | Todos los haces dentro de **Límite de dispersión elástica**, en las zonas de Laue dadas por **Capas HOLZ** | Aproximadamente el número pedido en **Ondas** |
| TDS (por defecto) | Usa los momentos individuales de las dos ondas que interfieren; integración numérica en profundidad (Gauss–Legendre) | Aproximación local del núcleo del detector; integración por capas |
| Se aplica a | Haz a lo largo de un eje de zona de índices bajos y perpendicular a la superficie de la muestra; parámetros de desplazamiento isótropos o red estática | Cualquier orientación, parámetros de desplazamiento anisótropos, STEM-EDX |

**Auto** usa Matriz común cuando es posible y Por dirección en caso contrario. Además de las condiciones de la tabla, Auto exige memoria suficiente y una dimensión estimada de las matrices de 20 000 como máximo (con TDS, además, una estimación de no más de 5000 vectores de onda transversales en la superficie de salida). Si **Capas HOLZ** también está en Auto, la zona de Laue de primer orden se incluye solo cuando se prevé que su anillo sea visible. Si con ello las matrices resultan demasiado grandes, ReciPro vuelve primero al límite habitual del ángulo de dispersión elástica y después prueba con 0 capas. Si usted elige Matriz común y no se puede usar, ReciPro muestra el motivo y no calcula. La macro `STEM.RunInfo()` indica qué método se usó para la imagen mostrada.

**Por qué muchas direcciones pueden compartir una matriz.** En un cristal perfecto, las ondas incidentes cuyos vectores de onda transversales difieren en un vector de la red recíproca perpendicular al haz se mezclan con el mismo conjunto de ondas difractadas. Sus soluciones son columnas distintas de una misma matriz de dispersión y pueden calcularse juntas. Esto se conoce como la diagonalización por bloques del problema mediante la simetría de traslación. ReciPro obtiene solo las columnas necesarias de la matriz de dispersión, propagando las ondas a través del cristal con transformadas rápidas de Fourier (FFT). No construye la matriz de estructura completa ni la diagonaliza. Cuando la cuadrícula de direcciones de incidencia está alineada con la red recíproca, cada amplitud que necesita la imagen se calcula directamente, sin interpolación. Para la teoría y la bibliografía, véase el [Apéndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Ejemplo.** Espinela (MgAl₂O₄) a lo largo de [001] a 200 kV, con α = 25 mrad y una resolución angular de 0,4 mrad: el paso pasa a ser de 0,388 mrad y la sonda contiene 13 053 direcciones de incidencia. Con 0 capas HOLZ comparten 256 matrices, unas 51 direcciones cada una, y la simetría del cristal deja 45 matrices por resolver. Cada matriz contiene unos 460 haces; esa es su dimensión.

Con el límite automático cada matriz es mayor que los 80 haces de Por dirección, pero hay muchas menos matrices y no es necesario diagonalizarlas. En este ejemplo, con $B$ = 0,5 Å², un espesor de 20 nm y una imagen de campo claro de 512 × 512 píxeles, Matriz común tardó 2 s en un PC con un procesador de 16 núcleos (AMD Ryzen 9 9950X); Por dirección tardó 2 s con 80 haces y 22 s con 300 haces. La relación depende del cristal y de las condiciones, y la precisión de las imágenes también varía con el método y el número de haces.

### Precisión y límites {#method-accuracy}

- Por dirección interpola las amplitudes entre las direcciones de incidencia. Esto puede cambiar las intensidades locales y el contraste, sobre todo en muestras gruesas. Matriz común no tiene este error.
- En ambos métodos, una **Resolución angular** gruesa representa mal los bordes del diafragma y del detector. Esto importa sobre todo en detectores de campo claro estrechos y con aberraciones grandes.
- Para comprobar un resultado, reduzca **Resolución angular** y compare tanto la media como el contraste de la imagen. Después cambie **Límite de dispersión elástica** y **Capas HOLZ** (Matriz común) u **Ondas** (Por dirección).
- Ninguno de los dos métodos calcula la difracción de los electrones después de la dispersión difusa, por lo que la distribución del TDS según el ángulo de dispersión tiene un error. La tabla compara Matriz común con un cálculo multislice de fonones congelados (abTEM) para Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² y 40 nm, promediado sobre 16 posiciones de la sonda. La parte elástica coincidió dentro del 1 % desde el detector de campo claro hasta el anular de ángulo bajo. En el campo claro estrecho (0–5 mrad), el TDS calculado es solo el 39 % de la intensidad difusa de la referencia; la parte difusa es allí alrededor del 2 % de la intensidad total.

    | Detector (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensidad difusa con fonones congelados | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

### Capas HOLZ {#holz-layers}

Con 0, el potencial del cristal se proyecta a lo largo del haz y solo se calcula la zona de Laue de orden cero. Con 1, se incluye la primera zona de Laue a ambos lados; con el mismo límite de dispersión elástica, la dimensión de las matrices se triplica aproximadamente y, en nuestras pruebas, el cálculo tardó de 2 a 11 veces más. La tabla da la relación entre la media de la imagen con 0 y con 1 para ocho cristales a lo largo de [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, cuarzo y espinela; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, haces hasta 30 nm⁻¹ en ambos). Muestra el efecto de las capas, no el error respecto a un experimento.

| Detector (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Media de la imagen, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Cuando las vibraciones térmicas son débiles, más electrones se dispersan hacia el anillo HOLZ y se pierden para el campo claro. Para Al₂O₃ con $B$ = 0,2 Å², la media de campo claro con 0 fue mayor que con 1, con una diferencia que creció con el espesor hasta el 1,7 % a 40 nm.

**Auto** usa normalmente 0. Estima con $\exp(-B p^2/2)$ cuánto queda del primer anillo después del amortiguamiento térmico, donde $p$ es el radio del anillo para un haz a lo largo del eje de zona (nm⁻¹) y $B$ el menor parámetro de desplazamiento de los átomos (nm²; 1 Å² = 0,01 nm²). Si este valor es 0,2 o más, prueba con 1 y, si el límite de dispersión elástica también es automático, lo amplía más allá del anillo cuando es posible. Si las matrices fueran demasiado grandes o el eje de zona no lo permite, se usa 0. Para intensidades absolutas a ángulos altos, compare con 1 y un límite de dispersión elástica mayor.

### Haces de Por dirección {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usada** / **Haces elásticos en el anillo** : dos líneas al pie del cuadro que describen la base de haces de la imagen STEM mostrada; muestran «—» hasta el primer cálculo. La primera línea da el número de haces y, en eje de zona, el número en cada capa *l* de zona de Laue: `l=0` es la zona de Laue de orden cero, y *l* positivo el lado de la esfera de Ewald, donde aparece el anillo HOLZ (por ejemplo `Base usada: 305 haces (l=-1/0/1: 92/121/92)`); fuera de un eje de zona muestra «fuera del eje de zona». La segunda línea cuenta los haces elásticos cuyo centro cae dentro del anillo del detector, y cuántos de ellos son haces HOLZ. En un eje de zona, una tercera línea debajo indica el anillo HOLZ más bajo cuyos haces pueden llegar al detector y cuántos haces de su banda están en la base (por ejemplo `Anillo HOLZ 111–114 mrad (l=1): 44 de 228 haces de la banda`). La banda son los haces de esa capa que alguna dirección de incidencia del cono de la sonda excita exactamente ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, una estimación paraxial); salen entre los dos ángulos mostrados (del centro al borde del cono, para el eje de zona exacto), de modo que la intensidad elástica del anillo solo llega a la imagen a través de ellos. Una capa cuyas reflexiones tienen todas factor de estructura nulo (por ejemplo *l* = 2 a lo largo de Si [111]) se omite, aunque la dispersión múltiple aún puede darle algo de intensidad; en celdas unidad grandes la banda se estima a partir de una muestra y se marca con «~». La segunda y la tercera línea se muestran en naranja mientras haya menos de la mitad de la banda. El naranja es un recordatorio para comprobar el resultado aumentando el número de haces; no significa que el resultado sea erróneo. La base predeterminada toma primero los haces de mayor importancia estimada, y en pruebas a 200 kV (convergencia de 25 mrad, detector de 80–200 mrad, espesor 20–80 nm) la diferencia de la media de la imagen respecto a un cálculo de referencia ya era pequeña antes de que entrara la mitad de la banda. Si [001] (anillo a 96–99 mrad, 352 haces de banda): 1,5 % con 300 haces, 68 de ellos de la banda, y 1,0 % con 600 y 128. Au [001] (111–114 mrad, 228 haces de banda): 2,9 % con 300 y 44, y 1,1 % con 600 y 108. Si [111] (*l* = 3, 126–129 mrad): 1,6 % con 300 y ninguno. Los haces HOLZ (*l* ≠ 0) también se toman por pares (g, −g) y entran solo cuando el par es lo bastante importante: a 200 kV con 80 haces, Si [001] toma 24 y Si [111] 36, mientras que Au [001] y SrTiO₃ [001] no toman ninguno. La base contiene ambos lados de la capa cero: los haces candidatos se cierran bajo g → −g, de modo que la capa −l tiene tantos haces como la capa +l. Cada par se ordena por la suma de su importancia de primer orden, $\min(1, |U_g/Q_g|)$ promediada sobre el círculo de convergencia, donde $Q_g$ incluye el cambio con la dirección de incidencia. Esta ordenación fija el número de haces de cada capa de Laue. La capa cero se llena después en orden de $|g|$ por grupos completos de igual $|g|$, incluidas las reflexiones prohibidas que la dispersión múltiple dentro de la capa cero puede excitar, por lo que el total puede diferir un poco del número pedido. La propiedad de macro `STEM.HolzBothSides = false` vuelve a la base de un solo lado (sobre todo el lado de la esfera de Ewald, que en las pruebas dio un TDS demasiado bajo en un pequeño porcentaje incluso con muchos haces), y la propiedad experimental `STEM.TdsKernel` elige el núcleo de detector del cálculo de TDS. La primera línea indica estas opciones cuando están activadas. Tras el cálculo, sitúe el puntero sobre la barra de estado para ver el rango de cada capa en el plano; la función de macro `STEM.BasisSummary()` devuelve el mismo desglose.

---

## Modo único/en serie

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modo único/en serie](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagen única** : calcula una imagen STEM al espesor actual.
- **Imagen en serie** : genera una serie de imágenes con el espesor / desenfoque escalonado por etapas (definido mediante **Inicio / Paso / Núm**; la lista de abajo también se puede editar directamente).

---

## Propiedades de la imagen

![Propiedades de la imagen](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamaño (An×Al)** : número de píxeles de la imagen barrida (predeterminado 512×512). La solución de valores propios y el cálculo de $I(Q)$ (etapas 1–4 de la barra de estado) no dependen de él; solo interviene en la síntesis final de la imagen en el espacio real a partir de los coeficientes $I(Q)$, cuyo coste es proporcional a píxeles × número de vectores $Q$.
- **Resolución** : resolución de muestreo (pm/px).

---

## Ondas

![Ondas](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Solo lo usa Por dirección**; el campo se oculta cuando se aplica Matriz común. Número de ondas de Bloch solicitado para el método de Bethe (predeterminado 80). El coste del problema de valores propios crece con el cubo de este número. **El valor predeterminado es para una vista rápida; compruebe el resultado aumentando el número.** La tabla da la diferencia de la media de la imagen (TDS y total, la mayor entre 20 y 80 nm) respecto a un cálculo de referencia con 600–2000 haces, a 200 kV con un semiángulo de convergencia de 25 mrad, un detector de 80–200 mrad y $B$ = 0,5 Å². Los píxeles individuales pueden diferir más (un 33 % del máximo de la imagen para SrTiO₃ con 80 haces). La propia referencia tiene una incertidumbre de alrededor del 1 % para Fe₃O₄. Las diferencias no siempre disminuyen de forma constante, así que compare más de dos números. Los cristales con celdas unidad grandes (p. ej., ortopiroxeno) pueden necesitar 1000 o más. En imágenes BF y ABF (0–10 y 11–22 mrad), los mayores errores por píxel fueron del 1–2 % para Si y del 6–11 % para SrTiO₃ con 300 haces, y del 1 % y el 2–4 % con 600. En mapas EDX de SrTiO₃ (hasta 39 nm de espesor) fueron del 3–6 % con 128 haces y de alrededor del 1 % con 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Cristal y dirección | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## Función de transferencia de contraste (STEM) {#ctf-stem}

La casilla **Función de transferencia de contraste (CTF)** de **Condiciones TEM** abre la misma ventana de CTF que en el modo HRTEM. En el modo STEM ofrece dos opciones:

- **Imagen coherente** : representa $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF y ACTF como en HRTEM, pero $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ se toma del tamaño efectivo de la fuente ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), y PCTF / ACTF se cortan en el ángulo de convergencia.
- **Imagen incoherente** : representa la función de transferencia incoherente, calculada integrando la función de lente sobre el solapamiento de dos aperturas formadoras de la sonda (muestreo de la apertura de 192 × 192) y multiplicando por $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Objetivo de visualización STEM (lado del resultado) {#stem-display-target}

![Imagen STEM](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

El conmutador de visualización situado abajo a la izquierda de la ventana selecciona qué componente de dispersión de la imagen STEM ya calculada se muestra (conmutable sin volver a calcular).

| Objetivo de visualización | Descripción |
|----------------|-------------|
| **Elástico** | Imagen solo de dispersión elástica |
| **TDS** | Imagen solo de dispersión térmica difusa |
| **Elástico & TDS** | Suma de elástica + TDS |
| **EDX** | Mapa de rayos X característicos. La línea que se muestra (por ejemplo `O-K`) se elige en el cuadro combinado situado debajo, y **EDX común** en *Normalización* pone los canales de la misma magnitud (canales de capa: vacantes; series de líneas: fotones de rayos X) en un mismo rango de visualización compartido, de modo que cambiar entre ellos no reescala la imagen |

!!! note
    Las tres imágenes se reconstruyen a partir de la parte real de la suma de Fourier, de modo que **Elástico & TDS** es exactamente la suma de las otras dos. Hasta la versión 4.944 se tomaba el módulo, lo que rompía esa identidad y aclaraba ligeramente los píxeles oscuros. Véase [Reconstrucción de una imagen real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valores de píxel"
    **Elástico**, **TDS** y **Elástico & TDS** dan la fracción de electrones incidentes que llega al detector, de modo que un detector que cubre todos los ángulos da 1 con espesor 0. Estos valores se escriben en TIFF cuando **Min** / **Max** de *Normalización* están desmarcados, y los devuelve la función de macro `STEM.GetImageValues()`. Hasta la versión 4.956 se dividía por (div/2)², donde div es el número de direcciones de la sonda a lo largo de un lado de la malla (`Grid: div²` en **Resolución angular**), en lugar de por el número de direcciones incidentes, por lo que los valores eran unas 2,7 veces mayores, con un factor que depende ligeramente de div; las imágenes mostradas no cambian. El rango del detector incluye su ángulo interior y excluye el exterior, de modo que los detectores anulares adyacentes no cuentan dos veces un haz elástico situado en su límite.

---

## Mapas elementales STEM-EDX {#stem-edx}

![Mapas elementales STEM-EDX](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marca **Calcular mapas EDX** para calcular mapas de rayos X característicos junto con la imagen de tipo ADF. No es un modo separado: las señales elástica, TDS y EDX salen del mismo cálculo STEM, y después se conmuta entre ellas en [Objetivo de visualización STEM](#stem-display-target) sin volver a calcular.

No hay selector de elementos. Cuando la casilla está activada se calculan **todos los canales elemento/capa que pueden calcularse para este cristal a esta tensión de aceleración**, y la línea situada bajo la casilla los enumera (por ejemplo `3 mapa(s): O-K, Mg-K, Al-K`). Un canal está disponible cuando la tensión de aceleración se encuentra en el intervalo de 30–400 kV (el rango de la tabla incluida), el borde de ionización queda por debajo de ella y la capa está cubierta por los datos incluidos — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); los canales L y M suman las subcapas presentes. La tabla incluida almacena factores de forma de ionización totalmente relativistas para todos los canales hasta un vector de dispersión de 16 Å⁻¹, o menos a tensiones de aceleración bajas. No se extrapola nada: donde el cálculo necesita un vector de dispersión mayor que el que cubre una fila de la tabla, el factor de forma se pone a cero y el canal se marca con ⚠ en el cuadro combinado de EDX. Si no hay ningún canal disponible, el cálculo se rechaza con un mensaje explicativo en lugar de producir un mapa vacío.

La rejilla de direcciones de la sonda se indica bajo **Resolución angular** en *Opciones STEM (simulación)*; mientras **Calcular mapas EDX** está marcada, se añade la división recomendada, por ejemplo `Rejilla: 132² (recomendado: ≥48²)`. Esta rejilla la determinan **Resolución angular** y el ángulo de convergencia; véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Por debajo de la división recomendada el residuo hermítico ±q puede superar la tolerancia y abortar el cálculo, por lo que el valor se muestra en naranja y aparece un diálogo de confirmación antes de iniciar el cálculo.

!!! warning "Qué representan los valores"
    Para un canal de capa (K, L, M), el mapa es el **número de vacantes de capa interna generadas por electrón incidente**; no se aplica el rendimiento de fluorescencia. Para una serie de líneas (Kα, Kβ, Lα, Lβ, Mα), que se calcula cuando **Series de líneas (Kα, Lα…)** está marcada, es el **número de fotones de rayos X generados por electrón incidente**, en todas las direcciones y antes de la detección: se aplican el rendimiento de fluorescencia, las cascadas Coster–Kronig y radiativas y la ramificación de líneas (xraylib 4.2.1), pero no la cascada Auger. Ambos son magnitudes del modelo, no recuentos previstos de rayos X: la autoabsorción en la muestra, el ángulo sólido del detector y la eficiencia del detector **no** se aplican. Usa los mapas para la distribución espacial y para comparar espesores u orientaciones, no para una cuantificación absoluta.

### Parámetros del detector (reservados)

**Autoabsorción**, **Ángulo de salida** y **Detector** están dispuestos pero deshabilitados: pertenecen al modelo de detector que aún no está implementado. Se muestran para que el panel no se desplace cuando ese modelo llegue. Su efecto futuro difiere en naturaleza:

| Factor | Contraste píxel a píxel dentro de un mapa | Cociente entre mapas de elementos |
|---|---|---|
| Autoabsorción (ángulo de salida) | **lo cambia** | **lo cambia** |
| Ventana del detector / capa muerta / eficiencia | sin efecto | **lo cambia fuertemente** |
| Ángulo sólido del detector, corriente del haz, tiempo de permanencia | sin efecto | sin efecto |

La última fila explica por qué ReciPro no expone en absoluto la corriente del haz ni el tiempo de permanencia: multiplican cada píxel de cada mapa por el mismo número, se cancelan en cualquier cociente y resultan invisibles tras la normalización de la visualización.

### Precisión y coste

STEM-EDX usa [Por dirección](#calculation-methods) y no impone ningún límite adicional al número de haces ni al espesor de capa. Por eso, con **Método** en Auto, al marcar **Calcular mapas EDX** también la imagen STEM del mismo cálculo pasa a Por dirección. Para comparar imágenes con y sin EDX, use el mismo método y el mismo número de **Ondas**.

La precisión queda en tus manos, exactamente igual que con el número de ondas o la resolución angular. Como referencia, el error de la integración en profundidad crece aproximadamente en proporción a **Espesor de capa (TDS)** — en torno al 2–3 % a 1 nm, 4–8 % a 2 nm y 12–23 % a 4 nm (relativo al pico, SrTiO₃ a 39 nm). Reducir el espesor de la rebanada a la mitad reduce el error aproximadamente a la mitad y duplica aproximadamente el trabajo de integración en profundidad.

Con aberraciones definidas (por ejemplo Cs = 1 mm con desenfoque de Scherzer a α = 25 mrad), la fase de aberración oscila rápidamente sobre la rejilla de direcciones de la sonda, y STEM-EDX puede rechazar el cálculo con un error *non-Hermitian residual* incluso con una rejilla fina; este rechazo protege el mapa de artefactos de rejilla de algunos por ciento. Reduzca Cs y el desenfoque (el promedio de barrido de un mapa EDX no depende en absoluto de las aberraciones), o haga la **Resolución angular** bastante más fina aceptando un cálculo más largo.

---

## Coste computacional

La simulación STEM es costosa computacionalmente, por lo que conviene fijar adecuadamente los siguientes parámetros.

| Factor | Impacto |
|--------|--------|
| **Ángulo de convergencia** | Mayor → más solapamiento de discos CBED → mayor coste |
| **Ondas de Bloch** (Por dirección) | El coste del problema de valores propios escala como N³ |
| **Límite de dispersión elástica** (Matriz común) | La dimensión de las matrices crece como su cuadrado; también aumentan el tiempo y la memoria |
| **Capas HOLZ** (Matriz común) | En nuestras pruebas, 1 tardó de 2 a 11 veces más que 0 |
| **Espesor** (Matriz común) | Mayor → las ondas se propagan a lo largo de una distancia mayor → más tiempo |
| **Resolución angular** | Más fina → más precisa pero el coste escala como N² |
| **Píxeles de la imagen (Tamaño)** | Solo la síntesis final en el espacio real (píxeles × número de vectores $Q$); las etapas 1–4 no dependen de ellos |

---

## Importancia del factor de temperatura

Para la simulación HAADF-STEM, los átomos deben tener un factor de temperatura isótropo (factor de Debye-Waller) distinto de cero. Usa valores conocidos, por ejemplo de la bibliografía. Si se desconoce el valor, se puede usar $B \approx 0.5\ \text{Å}^2$ para un cálculo de prueba. Con un factor de temperatura nulo la intensidad TDS es cero y la imagen HAADF no se calcula correctamente.

La forma de calcular la señal TDS depende del [método](#calculation-methods): por defecto, Matriz común usa los momentos individuales de las dos ondas que interfieren, y Por dirección una aproximación local del núcleo del detector, menos precisa para detectores estrechos, elementos pesados y tensiones de aceleración bajas. Ninguno de los dos métodos calcula la difracción posterior a la dispersión difusa. Consulte [Precisión y límites](#method-accuracy) antes de usar intensidades absolutas.

| Detector | Rango | Contribución principal |
|----------|-------|-------------------|
| BF, ABF | Dentro del ángulo de convergencia | Elástica |
| LAADF, HAADF | Fuera del ángulo de convergencia | Inelástica (TDS) |

---

## Comparación con Dr. Probe

Se ha confirmado que las simulaciones STEM de ReciPro coinciden estrechamente con la ampliamente usada GUI de Dr. Probe (v1.10). La figura siguiente compara ambas para los detectores BF, ABF, LAADF y HAADF a lo largo de una serie de espesores (2.96–60.05 nm), tanto sin aberraciones (izquierda) como con Cs = 0.2 mm, desenfoque = −25.9 nm (derecha). Los dos códigos coinciden en todos los tipos de detector y espesores. La comparación se hizo con ReciPro v4.854, antes de cambios posteriores en la base de haces y en la normalización.

![Comparación de simulación STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Hay disponible un informe más detallado en formato PDF: [Comparación de simulaciones STEM mediante la GUI de Dr. Probe (v1.10) y ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparación con py_multislice

Los mapas STEM-EDX de ReciPro también se han contrastado con [py_multislice](https://github.com/HamishGBrown/py_multislice), un código multicapa / fonón congelado independiente. La figura compara los mapas O-K, Ti-K y Sr-L de SrTiO₃ [001] a 200 kV en una serie de espesores (3,91–62,48 nm), sin aberraciones (izquierda) y con Cs = 0,2 mm, desenfoque = −25,9 nm (derecha).

![Comparación de simulaciones STEM-EDX: py_multislice frente a ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Las formas normalizadas de los mapas coinciden en 1–2 % para Ti-K y Sr-L en el límite delgado. Los **totales** difieren en ±10–17 % porque ambos códigos toman las secciones eficaces de ionización de fuentes distintas (Bote–Salvat en ReciPro, tablas del grupo Allen en py_multislice). La razón ReciPro / py_multislice también cae con el espesor, porque el modelo absortivo de ReciPro elimina los electrones dispersados térmicamente mientras que el fonón congelado los mantiene ionizando — lo que cuantifica el error práctico de la aproximación absortiva para EDX.

El informe completo, con las curvas cuantitativas y el análisis en frecuencia espacial, está disponible en PDF: [Comparación de simulaciones STEM-EDX por py_multislice y ReciPro (v4.945, conjunto de datos de ionización v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Véase también

- [Simulador HRTEM/STEM (introducción)](index.md)
- [Simulación HRTEM](1-hrtem-simulation.md)
- [Simulación de potencial](3-potential-simulation.md)
- [Apéndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
