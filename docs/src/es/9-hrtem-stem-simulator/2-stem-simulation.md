# Simulación STEM

La **simulación STEM (Scanning Transmission Electron Microscopy)** calcula imágenes de microscopía electrónica de transmisión de barrido.

![Simulador en modo STEM](../../assets/cap-es-auto/FormImageSimulator-stem.png)

> Para los controles de la izquierda (visualización del resultado, brillo y normalización), consulte la [página de introducción](index.md#display-settings).

!!! tip "Para un primer cálculo"
    1. En la ventana principal, elija el cristal y la dirección del haz. Seleccione **STEM**.
    2. Indique la tensión de aceleración, el semiángulo de convergencia, los ángulos interior y exterior del detector y el espesor de la muestra.
    3. Deje **Método** y **Resolución angular** en **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Compruebe el método previsto en la línea situada bajo los ajustes del método y pulse **Simular**.
    5. Revise los ajustes utilizados debajo de los controles y los avisos de la barra de estado. Antes de comparar intensidades, compruebe la convergencia según [Precisión y límites](#method-accuracy).

---

## Introducción

Un haz de electrones convergente se barre sobre la muestra, y los electrones transmitidos y dispersados en cada posición de barrido son recogidos por detectores anulares.

### Flujo de cálculo

1. Calcular, con la teoría dinámica de la difracción, cómo se propagan por el cristal las ondas electrónicas para las direcciones de incidencia de la sonda convergente ([métodos de cálculo](#calculation-methods)).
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

> **Ajustes típicos de detector** (disponibles en el menú contextual de las opciones STEM; los valores son para un semiángulo de convergencia α de unos 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Estos ajustes solo cambian los ángulos del detector, no α. El ABF (12–24 mrad) queda dentro del disco de campo claro solo si α es de 24 mrad o más, como con una sonda con corrección de aberraciones (Cs ≈ 0). Si se aumenta α con el valor por defecto Cs = 1 mm, la sonda se ensancha, también en el experimento; véase [Semiángulo de convergencia recomendado](#recommended-alpha).

---

## Parámetros de la muestra

![Parámetros de la muestra](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espesor** : espesor de la muestra (nm). En el modo **Imagen en serie**, este valor solo se ignora si se marca **Espesor (nm)**.

---

## Condiciones del TEM

![Condiciones del TEM](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parámetro | Descripción | Predeterminado / típico |
|-----------|-------------|-------------------|
| **Voltaje de acel.** | Tensión de aceleración (kV). La longitud de onda del electrón corregida relativistamente se muestra al lado | 200 kV |
| **Desenfoque Δf** | Desenfoque de la lente objetivo (formadora de la sonda) (nm) | −57.8 nm |
| **Cs** | Coeficiente de aberración esférica (mm). Afecta al tamaño de la sonda | 0.5–1.0 mm |
| **Cc** | Coeficiente de aberración cromática (mm) | 1.0–2.0 mm |
| **ΔV** | Anchura a media altura de la dispersión de energía de los electrones (eV) | 0.5–2.0 eV |

> **β (semiángulo de iluminación) está deshabilitado en el modo STEM**, porque el ángulo de convergencia α asume su función. La función de aberración $\chi$, el signo de Δf (negativo = subenfoque) y el menú contextual de **Condiciones TEM** (aberraciones a cero, desenfoque de Scherzer, ajustes predefinidos de microscopio) son los mismos que en [Simulación HRTEM](1-hrtem-simulation.md#tem-conditions).

---

## Opciones STEM (óptica)

![Opciones STEM (óptica)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Define la geometría de la sonda convergente y del detector anular. Cada ángulo también se muestra a la derecha convertido a un radio en el espacio recíproco $\sin\theta/\lambda$ (nm⁻¹).

| Parámetro | Descripción | Predeterminado / típico |
|-----------|-------------|-------------------|
| **Semiáng. conv. α** | Semiángulo de la sonda convergente (mrad). Si las aberraciones son pequeñas, un ángulo mayor produce una sonda más fina. Al cambiar el ángulo también cambia el contraste de difracción. Véase [Semiángulo de convergencia recomendado](#recommended-alpha) | 10 mrad (por defecto); unos 10 mrad sin corrector de aberraciones (Cs ≈ 1 mm), 20–30 mrad con corrector |
| **Detector anular — Interior** | Semiángulo interior de captación del detector anular (mrad). La señal dentro de este ángulo se excluye | 80 (por defecto, HAADF); BF: 0 |
| **Detector anular — Exterior** | Semiángulo exterior de captación del detector anular (mrad). Se excluye la señal a ángulos iguales o superiores a este valor | 250 (por defecto, HAADF); BF: 5 |
| **Tamaño efectivo de la fuente (FWHM)** | Tamaño efectivo de la fuente de electrones (pm). Cada imagen elástica, TDS o EDX se convoluciona con una gaussiana de esta anchura, incluso si es inferior a un píxel. Valores mayores difuminan la imagen y reducen el contraste de los detalles finos | 20 pm (por defecto) |

Los ángulos del detector solo se aplican a las imágenes Elástico / TDS / Elástico &TDS, no a los mapas STEM-EDX. Los valores por defecto se aplican solo en el primer inicio; después se restauran los últimos valores utilizados. En un microscopio, los ángulos interior y exterior de un detector anular cambian ambos con la longitud de cámara, y su cociente lo fija el detector. Introduzca el par de ángulos correspondiente a la longitud de cámara usada en el experimento.

### Semiángulo de convergencia recomendado {#recommended-alpha}

Cs es una propiedad de la lente objetivo y no se puede cambiar en un experimento, pero el semiángulo de convergencia α se puede elegir (con la apertura del condensador y los ajustes de las lentes). A partir de cierto α, la aberración esférica ensancha la sonda. Una elección habitual es la condición de Scherzer para STEM (Kirkland), que da la sonda más fina para un Cs y una longitud de onda λ dados:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Cada celda indica α_opt (mrad) / Δf_opt (nm; negativo: subenfoque).

- En estas condiciones, las sondas repetidas no se solapan hasta un espesor de unos 200 nm o más, ni siquiera con la **Resolución angular** automática de «Por dirección» (0,4 mrad; véase [Precisión y límites](#method-accuracy)). El desenfoque por defecto, −57,8 nm, es el desenfoque de Scherzer de HRTEM (200 kV, Cs = 1 mm) y está cerca de Δf_opt.
- Un α mayor necesita una resolución angular más fina. Con **Auto** en «Matriz común», el paso se hace más fino a medida que la sonda se ensancha.
- Con un corrector de aberraciones (Cs de unos pocos µm o menos), la fórmula da 50 mrad o más, pero en la práctica las aberraciones de orden superior (como C5), que ReciPro no incluye, limitan α a unos 20–30 mrad. Con Cs ≈ 0, la sonda se ensancha sobre todo a lo largo del espesor ($R \approx t\alpha$); a 200 kV y α = 25 mrad, los 0,4 mrad de «Por dirección» siguen bastando hasta unos 120 nm.
- El mejor α depende también del tamaño de la fuente, de la aberración cromática y del objetivo; en ABF, por ejemplo, α debe ser al menos el ángulo exterior del detector.

---

## Opciones STEM (simulación)

![Opciones STEM (simulación)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : **Auto** (por defecto), **Matriz común** o **Por dirección** (véase [Métodos de cálculo](#calculation-methods)). **Auto** usa «Matriz común», salvo que una macro haya fijado una opción que solo existe en «Por dirección» (como `STEM.HolzBothSides` o `STEM.TdsKernel`). La línea situada debajo muestra el método para las condiciones actuales, y los campos que ese método no usa se ocultan.
- **Resolución angular** : paso entre las direcciones de incidencia de la sonda (mrad). Elija **Auto** (por defecto) o introduzca un valor.
    - **Auto** : «Matriz común» elige los pasos a partir de las aberraciones de la lente, el espesor de la muestra y el cristal. El campo muestra «—»; después del cálculo, la línea **Calculado** muestra el paso grueso con el que se calcularon las ondas en el cristal (para el paso grueso y la interpolación, véase el [Apéndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix)). «Por dirección» usa 0,4 mrad, o un paso más fino si el semiángulo de convergencia es pequeño.
    - **Un valor fijo** : desmarque **Auto** para introducir el paso. Los valores menores muestrean la sonda con más finura, pero el cálculo tarda más. «Matriz común» divide los vectores de la red recíproca en pasos iguales no mayores que este valor y calcula todas las direcciones, sin interpolación. La línea bajo el campo muestra el número de direcciones y el paso (por ejemplo, `12,597 direcciones incidentes, paso 0.399 mrad`).
    - Cuando «Por dirección» usa la cuadrícula cuadrada (véase la tabla de [Métodos de cálculo](#calculation-methods)), la línea bajo el campo muestra su división (por ejemplo, `Rejilla: 132²`). Para la fórmula y la convergencia medida, véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espesor de capa (TDS)** (solo **Por dirección**) : espesor de cada corte de la muestra (nm, de 0,1 a 10, valor predeterminado 1) para calcular la intensidad de la dispersión térmica difusa (TDS, inelástica). Un espesor menor permite integrar en profundidad con pasos más finos, pero requiere más tiempo.
- **Calculado** (**Base usada** en «Por dirección») : las condiciones usadas para la imagen mostrada. Con «Matriz común» y la resolución angular automática, esta línea indica el número de direcciones de incidencia para las que se calcularon realmente las ondas en el cristal y el paso entre ellas, por ejemplo `Calculado: 517 direcciones, paso 2.19 mrad`. Una línea naranja `Vibración térmica limitada a B = 20 Å²` enumera los átomos cuyos parámetros de desplazamiento son demasiado grandes (véase [Precisión y límites](#method-accuracy)). Para «Por dirección», véase [Selección de haces en el modo Por dirección](#per-direction-basis). Para consultar los detalles, sitúe el puntero sobre la barra de estado o use la macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz común | Por dirección |
|---|---|---|
| Cómo se resuelve | El cristal se divide en capas de átomos y las ondas las atraviesan una tras otra. Muchas direcciones de incidencia comparten una matriz de dispersión | El problema de valores propios de las ondas de Bloch se resuelve para cada dirección de incidencia |
| Ondas incluidas | Se eligen automáticamente según el detector y el cristal, incluidas la dispersión hacia las zonas de Laue de orden superior (HOLZ) y la dispersión elástica a ángulos altos | Aproximadamente el número pedido en **Ondas** |
| Dispersión térmica difusa (TDS) | Los electrones dispersados se siguen hasta la superficie de salida, con su difracción posterior y nuevas dispersiones térmicas difusas | Solo la primera dispersión térmica difusa, con una aproximación local del núcleo del detector. No se incluye la difracción posterior |
| EDX | Se incluye la ionización producida por los electrones dispersados térmicamente, teniendo en cuenta cómo se concentran a lo largo de las columnas atómicas | Se supone que los electrones dispersados térmicamente se reparten de manera uniforme en la celda unidad |
| Cuadrícula de direcciones de incidencia | Alineada con la red recíproca. Con la resolución angular automática, se calcula con un paso grueso y se interpola | Alineada con la red recíproca con incidencia a lo largo de un eje de zona normal a la superficie de la muestra, si todas las reflexiones utilizadas caen sobre ella; en otro caso, cuadrada con interpolación |

Ambos métodos funcionan con cualquier orientación del cristal y con desplazamientos atómicos isótropos, anisótropos o nulos (red estática).

Normalmente, deje **Método** en **Auto**, que calcula con «Matriz común». Use «Por dirección» para comparar con resultados de versiones anteriores, o para seleccionar las ondas difractadas y estudiar su contribución a la imagen.

**Teoría de «Matriz común».** El modelo físico es el del método de fonones congelados: los átomos vibran de forma independiente. No se usan números aleatorios, por lo que no aparece el ruido estadístico propio del método de fonones congelados. En el [Apéndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix) se explica por qué muchas direcciones pueden compartir una matriz de dispersión y se da la bibliografía.

**Superficies de la muestra.** «Matriz común» supone que las dos superficies de la muestra son perpendiculares al haz, y promedia las imágenes correspondientes a distintas alturas a las que la superficie corta las columnas atómicas. Por eso, las columnas que solo difieren en esa altura (las relacionadas por una traslación de la red, o por un eje helicoidal o un plano de deslizamiento paralelos al haz) tienen el mismo brillo, aunque en una muestra delgada real pueden diferir. En la egirina (NaFeSi₂O₆) a lo largo de [011], por ejemplo (200 kV, α = 20 mrad, detector de 80–250 mrad), el brillo de las columnas de Fe puede variar entre el 83 y el 107 % de la media con un espesor de 5 nm, y entre el 95 y el 105 % con 20 nm. No se pueden calcular los efectos de una estructura superficial conocida en una muestra delgada ni los de la forma de una nanopartícula.

**Ejemplos de tiempo de cálculo.** Con 8 hilos en un AMD Ryzen 9 9950X, las imágenes HAADF a lo largo de [001] ([110] para GaAs y Si) a 200 kV (α = 10 mrad, detector de 80–250 mrad, espesor de 20 nm, 64 × 64 píxeles, resolución angular automática) tardaron 2–4 s para SrTiO₃, Au, GaAs, Si y cuarzo; 5–6 s para olivino y albita; 9–10 s para piropo, y 15–16 s para enstatita.

### Precisión y límites {#method-accuracy}

!!! warning "Antes de comparar intensidades con un experimento"
    Las precisiones que se indican aquí proceden de comparaciones con cálculos más rigurosos que usan el mismo modelo de los átomos. Las diferencias respecto a un experimento incluyen además otros efectos, como los errores en los parámetros de desplazamiento atómico y en el espesor de la muestra, la respuesta del detector, las capas superficiales amorfas y la dispersión por excitación de plasmones.

**Matriz común**

- **Comparación con el método de fonones congelados.** En comparación con cálculos multislice de fonones congelados de otro programa en 24 condiciones, entre ellas SrTiO₃, Au, WC y soluciones sólidas (30–1000 kV, espesor de 0,8–41 nm, detector de 80–250 mrad), la diferencia RMS de la intensidad media fue del 0,5 %, y la mayor diferencia, del 2,6 %, para Au a 1000 kV.
- **Resolución angular automática.** En comparación con cálculos de todas las direcciones con un paso fino en 27 condiciones, entre ellas ejes de zona de índices altos, detectores de ángulo bajo y semiángulos de convergencia grandes, las medias de las imágenes difirieron en menos del 0,3 %, y los píxeles individuales, en menos de un 1 % aproximadamente de la media de la imagen.
- **Condiciones con errores mayores.** En muestras gruesas que contienen elementos pesados (como 60 nm de PbTe o Pt), la intensidad a ángulos altos resulta aproximadamente un 1 % demasiado baja. Los detectores con un intervalo angular estrecho, de unos 10 mrad, pueden presentar errores del 1–2 %, y los elementos pesados a 1000 kV, errores del 1–3 %. En estructuras en las que un átomo pesado con ocupación inferior a 1 está repartido entre dos sitios separados 0,03–0,1 nm, la intensidad a ángulos altos puede tener un error de varios puntos porcentuales.
- **Vibraciones térmicas grandes.** Los átomos cuyo desplazamiento equivale a un $B$ isótropo superior a 20 Å² se calculan con 20 Å². La línea naranja de *Opciones STEM (simulación)* y la información emergente de la barra de estado enumeran estos átomos y sus valores originales; compruebe que los valores son correctos.
- Para comprobar un resultado, desmarque **Auto** en **Resolución angular** y compare con imágenes calculadas para todas las direcciones con pasos cada vez menores.

**Por dirección**

- **Tratamiento de la dispersión térmica difusa.** No se calculan la difracción posterior de los electrones dispersados ni sus nuevas dispersiones térmicas difusas. El núcleo del detector usa una aproximación local, que es menos precisa para detectores estrechos, elementos pesados y tensiones de aceleración bajas. Por eso, las intensidades de las imágenes de campo oscuro pueden diferir en decenas de por ciento de las de «Matriz común», y aumentar el número de ondas difractadas no elimina la diferencia. No compare intensidades absolutas entre imágenes calculadas con métodos distintos. La tabla muestra el intervalo de la diferencia relativa de la media de la imagen respecto a «Matriz común» (a lo largo de [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² para Au), 10–40 nm, 80–400 ondas difractadas).

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Número de ondas difractadas.** Aumente **Ondas** por etapas hasta que dejen de cambiar tanto las intensidades en las posiciones de interés como la media de la imagen.
- **Cuadrícula cuadrada.** En la cuadrícula cuadrada, las amplitudes se interpolan entre las direcciones de incidencia, y un paso grueso representa mal los bordes del diafragma y del detector. Las intensidades locales y el contraste pueden cambiar en muestras gruesas, con detectores de campo claro estrechos y con aberraciones grandes; compruébelo con una **Resolución angular** menor.

**Ambos métodos**

- **Sondas repetidas.** Muestrear las direcciones de incidencia con un paso Δθ hace que la sonda calculada se repita con un periodo λ/Δθ (6,3 nm para 0,4 mrad a 200 kV). Si la aberración esférica, el desenfoque y el espesor de la muestra ensanchan la sonda hasta un radio $R$ mayor que la mitad de este periodo, las sondas repetidas se solapan e interfieren, y el contraste puede errar en decenas de por ciento. Con «Matriz común» y **Resolución angular** en **Auto**, el paso se elige de modo que no se solapen. Con un paso fijo, y con «Por dirección», ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ángulos θ hasta α y profundidades z hasta el espesor (Δf < 0: subenfoque). Si el paso es demasiado grueso, la barra de estado muestra un aviso (la imagen no se modifica), y la información emergente indica $R$ y el paso necesario, $\lambda/(2R)$. Por ejemplo, a 200 kV con Cs = 1 mm, desenfoque de Scherzer y α = 25 mrad, $R$ es de unos 14 nm y el paso debe ser menor que unos 0,09 mrad. Con α = 10 mrad (por defecto), $R$ es de aproximadamente 1 nm y basta con 0,4 mrad. Si aparece el aviso:

    - Ponga la **Resolución angular** en $\lambda/(2R)$ o menos, o use **Auto** con «Matriz común». Es solo un ajuste del cálculo, por lo que elimina el solapamiento sin cambiar las condiciones.
    - Compruebe que el semiángulo de convergencia α coincide con el del experimento. Si α es mayor que el ángulo que da la sonda más fina para ese Cs (véase [Semiángulo de convergencia recomendado](#recommended-alpha)), la sonda también es ancha en el experimento, y la información emergente lo indica.
    - Cs y el cociente entre los ángulos interior y exterior del detector los fija el instrumento. Introduzca los valores del instrumento en lugar de cambiarlos para evitar el aviso.
- **Tamaño de píxel.** Elija un tamaño de píxel (**Resolución**) inferior a $\lambda/(4\sin\alpha)$: 25 pm a 200 kV y α = 25 mrad, 6,3 pm a α = 100 mrad. Los píxeles mayores no permiten mostrar los detalles más finos que puede producir la sonda, y la media de la imagen puede ser inexacta.
- **Corrección de píxeles negativos.** Con «Por dirección», la detección aproximada de la TDS puede producir intensidades negativas, físicamente imposibles. Tras aplicar el desenfoque debido al tamaño de la fuente, ReciPro pone a 0 los píxeles negativos de la imagen elástica y de la imagen TDS por separado y después suma ambas imágenes. La barra de estado muestra un aviso si la magnitud del mínimo antes de la corrección supera el 5 % del máximo, o si la corrección aumenta la media en más del 1 % de la media corregida. La información emergente indica los valores.

### Selección de haces en el modo Por dirección {#per-direction-basis}

- **Base usada** / **Haces elásticos en el anillo** describen los haces empleados para calcular la imagen STEM mostrada («—» antes del primer cálculo). La primera línea indica el número de haces y, si el haz incide a lo largo de un eje de zona, cuántos hay en cada capa *l* de las zonas de Laue. `l=0` corresponde a la zona de Laue de orden cero y los valores positivos de *l* al lado de la esfera de Ewald donde aparece el anillo HOLZ (por ejemplo, `Base usada: 305 haces (l=-1/0/1: 92/121/92)`). En las demás orientaciones aparece «fuera del eje de zona». La segunda línea indica cuántos haces elásticos tienen el centro dentro del anillo del detector y cuántos de ellos son haces HOLZ.

- **Anillo HOLZ** : cuando el haz incide a lo largo de un eje de zona y un anillo HOLZ se solapa con el intervalo angular del detector, una tercera línea indica los ángulos del anillo de menor orden, el número de haces de su banda y cuántos de ellos están en la base (por ejemplo, `Anillo HOLZ 111–114 mrad (l=1): 44 de 228 haces de la banda`).
    - La banda comprende los haces de esa capa con un factor de estructura elástico no despreciable que pueden satisfacer la condición de Bragg para alguna dirección del cono de convergencia ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimación paraxial). La intensidad elástica del anillo solo llega a la imagen a través de los haces de la banda incluidos en la base. Se omiten las capas en las que todas las reflexiones tienen un factor de estructura nulo (por ejemplo, *l* = 2 en Si [111]), aunque la dispersión múltiple puede darles cierta intensidad. En celdas unidad grandes, la banda es una estimación y se marca con «~».
    - La segunda y la tercera línea aparecen en naranja si la base incluye menos de la mitad de los haces de la banda. El color recuerda que conviene repetir el cálculo con más haces; por sí solo no permite determinar la precisión ni la convergencia. Incluso con menos de la mitad, el error de la intensidad media puede ser pequeño (véase la tabla de *Ondas* más abajo).

**Cómo se seleccionan los haces**

Los haces HOLZ (*l* ≠ 0) se seleccionan por pares (g, −g), de modo que las capas −l y +l tienen el mismo número de haces. Los pares se ordenan según la suma de sus importancias, es decir, $\min(1, |U_g/Q_g|)$ promediado sobre el círculo de convergencia ($Q_g$ incluye la variación con la dirección de incidencia), y este orden determina cuántos haces se incluyen en cada capa de Laue. Un par solo se incluye si tiene suficiente importancia, por lo que la base puede no contener ningún haz HOLZ (por ejemplo, Au [001] a 200 kV con 80 haces). La capa cero se completa por grupos enteros de igual $|g|$, en orden creciente, incluidas las reflexiones prohibidas que puede excitar la dispersión múltiple dentro de la propia capa, por lo que el total puede diferir ligeramente del número solicitado.

La propiedad de macro `STEM.HolzBothSides` permite seleccionar la base de un solo lado, y la propiedad experimental `STEM.TdsKernel` selecciona el núcleo del detector para el cálculo de la TDS (véase [Funciones integradas](../20-macro/1-built-in-functions.md)). La primera línea indica estas opciones cuando se activan.

---

## Modo único/en serie

![Modo único/en serie](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagen única** : calcula una imagen STEM al espesor actual.
- **Imagen en serie** : genera una serie de imágenes con el espesor / desenfoque escalonado por etapas (definido mediante **Inicio / Paso / Núm**; la lista de abajo también se puede editar directamente).

---

## Propiedades de la imagen

![Propiedades de la imagen](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamaño (An×Al)** : número de píxeles de la imagen barrida (predeterminado 512×512).
- **Resolución** : resolución de muestreo (pm/px).

---

## Ondas

![Ondas](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Solo lo usa Por dirección**; el campo se oculta cuando se aplica Matriz común. Número de ondas difractadas solicitado para el método de Bethe (predeterminado 80). El coste del problema de valores propios crece con el cubo de este número. **El valor predeterminado es para una vista rápida; compruebe el resultado aumentando el número.** Las diferencias no siempre disminuyen de forma constante, así que compare más de dos números. Los cristales con celdas unidad grandes (p. ej., ortopiroxeno) pueden necesitar 1000 o más.

    La tabla da la diferencia de la media de la imagen (TDS y total, la mayor entre 20 y 80 nm) respecto a un cálculo de referencia con 600–2000 haces, a 200 kV con un semiángulo de convergencia de 25 mrad, un detector de 80–200 mrad y $B$ = 0,5 Å². Los píxeles individuales pueden diferir más (un 33 % del máximo de la imagen para SrTiO₃ con 80 haces).

    | Cristal y dirección | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

    En imágenes BF y ABF (0–10 y 11–22 mrad), los mayores errores por píxel fueron del 1–2 % para Si y del 6–11 % para SrTiO₃ con 300 haces, y del 1 % y el 2–4 % con 600. En mapas EDX de SrTiO₃ (hasta 39 nm de espesor) fueron del 3–6 % con 128 haces y de alrededor del 1 % con 300.

---

## Función de transferencia de contraste (STEM) {#ctf-stem}

La casilla **Función de transferencia de contraste (CTF)** de **Condiciones TEM** abre la misma ventana de CTF que en el modo HRTEM. En el modo STEM ofrece dos opciones:

- **Imagen coherente** : representa $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF y ACTF como en HRTEM, pero $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ se toma del tamaño efectivo de la fuente ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), y PCTF / ACTF se cortan en el ángulo de convergencia.
- **Imagen incoherente** : representa la función de transferencia incoherente, calculada integrando la función de lente sobre el solapamiento de dos aperturas formadoras de la sonda y multiplicando por $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Objetivo de visualización STEM (lado del resultado) {#stem-display-target}

![Imagen STEM](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

El conmutador situado abajo a la izquierda de la ventana selecciona qué componente de dispersión de la imagen STEM ya calculada se muestra, sin volver a calcular.

| Objetivo de visualización | Descripción |
|----------------|-------------|
| **Elástico** | Imagen solo de dispersión elástica |
| **TDS** | Imagen solo de dispersión térmica difusa |
| **Elástico &TDS** | Suma de elástica + TDS (exactamente la suma de las dos imágenes anteriores, porque todas se [reconstruyen a partir de la parte real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)) |
| **EDX** | Mapa de rayos X característicos. El canal que se muestra (por ejemplo `O-K`) se elige en el cuadro combinado situado debajo. Para poner los canales en un mismo rango de visualización, active **EDX común** en *Normalización* (véase la [página de introducción](index.md#display-settings)) |

!!! note "Valores de píxel"
    **Elástico**, **TDS** y **Elástico &TDS** indican la fracción calculada de electrones incidentes que llega al detector. Para un detector que cubre todos los ángulos, el límite a espesor cero es 1 para **Elástico** y **Elástico &TDS**, y 0 para **TDS**. Los detectores anulares adyacentes no cuentan dos veces un haz elástico situado en su límite común. Para guardar estos valores en TIFF, desmarque **Mín** y **Máx** en *Normalización* y **Desenfoque gaussiano (FWHM)** en *Ajuste*. La función de macro `STEM.GetImageValues()` devuelve esos mismos valores. Los valores guardados con la v.4.956 o anteriores son unas 2,7 veces mayores, con un factor que depende ligeramente de la división de la cuadrícula.

---

## Mapas elementales STEM-EDX {#stem-edx}

![Mapas elementales STEM-EDX](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marque **Calcular mapas EDX** para calcular mapas de rayos X característicos junto con la imagen STEM. Después se puede conmutar entre ellos en [Objetivo de visualización STEM](#stem-display-target) sin volver a calcular.

Se calculan **todos los canales elemento/capa que pueden calcularse para este cristal a esta tensión de aceleración**, y la línea situada bajo la casilla los enumera (por ejemplo `3 mapa(s): O-K, Mg-K, Al-K`). Un canal está disponible cuando la tensión de aceleración se encuentra en el intervalo de 30–400 kV, el borde de ionización queda por debajo de ella y la capa está cubierta por los datos incluidos — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86). Los canales L y M suman las subcapas presentes. Los factores de forma de ionización totalmente relativistas llegan hasta un vector de dispersión de 16 Å⁻¹, o menos a tensiones de aceleración bajas. Donde el cálculo necesita un vector de dispersión mayor, el factor de forma se pone a cero y el canal se marca con ⚠ en el cuadro combinado de EDX. Si no hay ningún canal disponible, el cálculo se rechaza con un mensaje explicativo.

Cuando «Por dirección» usa la cuadrícula cuadrada, la línea bajo **Resolución angular** en *Opciones STEM (simulación)* muestra su división y la recomendada, por ejemplo `Rejilla: 132² (recomendado: ≥48²)`. La división depende de **Resolución angular** y del ángulo de convergencia; véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Por debajo del valor recomendado, aparece en naranja y se pide confirmación antes de empezar el cálculo, porque la desviación de la simetría hermítica en ±q puede superar la tolerancia e interrumpirlo.

!!! warning "Qué representan los valores"
    Para un canal de capa (K, L, M), el mapa es el **número de vacantes de capa interna generadas por electrón incidente**; no se aplica el rendimiento de fluorescencia. Para una serie de líneas (Kα, Kβ, Lα, Lβ, Mα), que se calcula cuando **Series de líneas (Kα, Lα…)** está marcada, es el **número de fotones de rayos X generados por electrón incidente**, en todas las direcciones y antes de la detección: se aplican el rendimiento de fluorescencia, las cascadas Coster–Kronig y radiativas y la ramificación de líneas (xraylib 4.2.1), pero no la cascada Auger. En ambos casos, la autoabsorción en la muestra, el ángulo sólido del detector y la eficiencia del detector **no** se aplican. Use los mapas para la distribución espacial y para comparar espesores u orientaciones, no para una cuantificación absoluta.

### Parámetros del detector (reservados)

**Autoabsorción**, **Ángulo de salida** y **Detector** se muestran deshabilitados, porque el modelo de detector aún no está implementado. La tabla muestra cómo afecta cada factor a las relaciones de intensidad dentro de un mapa y entre elementos.

| Factor | Contraste píxel a píxel dentro de un mapa | Cociente entre mapas de elementos |
|---|---|---|
| Autoabsorción (ángulo de salida) | **lo cambia** | **lo cambia** |
| Ventana del detector / capa muerta / eficiencia | sin efecto | **lo cambia fuertemente** |
| Ángulo sólido del detector, corriente del haz, tiempo de permanencia | sin efecto | sin efecto |

### Precisión y coste {#edx-accuracy}

Los mapas EDX se calculan con el mismo [método](#calculation-methods) que la imagen STEM, sumando a lo largo del espesor de la muestra la ionización de las capas internas causada por los electrones en la muestra.

**Matriz común**

- Respecto al método de fonones congelados, las intensidades medias difirieron en menos del 0,6 % para las líneas K de SrTiO₃ y forsterita y para la línea Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), y en menos del 0,9 % para las líneas Au L₃ y M₅.
- La señal débil de un elemento ligero que aparece sobre una columna pesada vecina puede tener un error de varios puntos porcentuales. En cristales con Pb, la intensidad de O-K sobre las columnas de Pb (de 1/7 a 1/35 de la intensidad en las posiciones de O) resultó un 1–7 % demasiado alta.
- Con $B$ = 0, las intensidades EDX también pueden diferir mucho de la realidad.

**Por dirección**

- La ionización producida por los electrones que han sufrido dispersión térmica difusa se añade como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aquí $C(\mathbf R,z)$ es la fracción de electrones que, con la sonda en $\mathbf R$, no han sufrido dispersión térmica hasta la profundidad $z$, y $\mu_{00}$ es la ionización por unidad de profundidad promediada en la celda unidad. Se supone así que los electrones dispersados se reparten de manera uniforme en la celda unidad, por lo que las intensidades son demasiado bajas en muestras gruesas de elementos pesados.
- Si el número de ondas difractadas indicado en **Ondas** es demasiado bajo, puede subestimarse la ionización de las capas internas, que se produce cerca de los núcleos; los mapas EDX requieren más ondas que la imagen STEM. En SrTiO₃ [001] con $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), las intensidades medias de Ti-K fueron inferiores a las de «Matriz común» en aproximadamente un 21 % (80 haces) y un 12 % (160 haces), y las de O-K, en aproximadamente un 6 % y un 1 %, respectivamente. La diferencia depende del elemento, de la capa electrónica y del espesor. No use estos porcentajes como factores de corrección; aumente el número de ondas difractadas hasta que las intensidades dejen de variar.
- El error de la integración en profundidad crece aproximadamente en proporción al **Espesor de capa (TDS)**: un 2–3 % con 1 nm, un 4–8 % con 2 nm y un 12–23 % con 4 nm (respecto a la intensidad máxima, para SrTiO₃ de 39 nm de espesor).
- En la cuadrícula cuadrada, si se introducen aberraciones (por ejemplo, Cs = 1 mm con desenfoque de Scherzer y α = 25 mrad), el cálculo puede rechazarse con el error *non-Hermitian residual* incluso con una cuadrícula fina. El rechazo protege el mapa de artefactos de un pequeño porcentaje causados por un muestreo angular demasiado grueso. Reduzca considerablemente el valor de **Resolución angular**. En la cuadrícula alineada con la red recíproca, este error no suele producirse, pero el mapa es incorrecto si el paso es demasiado grueso para la sonda (véanse las sondas repetidas en [Precisión y límites](#method-accuracy)). Compruebe que con un valor menor de **Resolución angular** obtiene el mismo resultado.

En teoría, la media de un mapa EDX a lo largo de un periodo completo del cristal no depende de las aberraciones; las intensidades de las columnas atómicas individuales y la media en un campo de visión limitado sí dependen de ellas.

Con ambos métodos, los píxeles negativos de un mapa EDX se ponen a 0 y se notifican en la barra de estado con los mismos criterios que en la imagen STEM (véase [Precisión y límites](#method-accuracy)). La información emergente muestra los detalles de cada canal afectado.

---

## Coste computacional

| Factor | Impacto |
|--------|--------|
| **Ángulo de convergencia** | Mayor → más solapamiento de discos CBED → mayor coste |
| **Ondas** (Por dirección) | El coste del problema de valores propios escala como N³ |
| **Cristal y dirección del haz** («Matriz común») | Cuanto mayor es la celda unidad, menor la simetría o más altos los índices del eje de zona, más tiempo y memoria se necesitan |
| **Parámetros de desplazamiento atómico** («Matriz común») | Si faltan o son muy pequeños, se necesitan muchas más direcciones de incidencia → mucho más tiempo, sobre todo en los mapas EDX |
| **Espesor** (Matriz común) | Mayor → las ondas se propagan a lo largo de una distancia mayor → más tiempo |
| **Mapas EDX** | Cuantos más canales (elemento y capa electrónica), más tiempo y memoria se necesitan |
| **Resolución angular** | Con «Matriz común», **Auto** suele ser lo más rápido. Con un paso fijo, el número de direcciones de incidencia crece con el inverso del cuadrado del paso |
| **Píxeles de la imagen (Tamaño)** | En **Por dirección**, solo depende de ellos la síntesis final en el espacio real (píxeles × número de vectores $Q$) |

---

## Importancia del factor de temperatura

Para modelar la dispersión térmica difusa en HAADF-STEM, indique los parámetros de desplazamiento atómico adecuados para cada sitio (B isótropo o parámetros anisótropos). Use valores conocidos, por ejemplo de la bibliografía. Si desconoce el valor, puede usar $B \approx 0.5\ \text{Å}^2$ en un cálculo de prueba.

Los sitios con desplazamiento nulo no contribuyen a la TDS. Si el desplazamiento es nulo en todos los sitios, la intensidad de la TDS es cero y las imágenes de campo oscuro pueden diferir mucho de las experimentales. En ese caso aparece una línea naranja en el cuadro de opciones STEM con el mensaje **Sin parámetros de desplazamiento atómico efectivos: cálculo sin vibración térmica (TDS = 0).** La línea desaparece cuando se introduce un parámetro de desplazamiento positivo efectivo en al menos un sitio con ocupación distinta de cero, así que revise todos los sitios.

---

## Comparación con Dr. Probe

La figura compara ReciPro con la ampliamente usada GUI de Dr. Probe (v1.10) para los detectores BF, ABF, LAADF y HAADF a lo largo de una serie de espesores (2.96–60.05 nm), sin aberraciones (izquierda) y con Cs = 0.2 mm, desenfoque = −25.9 nm (derecha). Los dos códigos coinciden estrechamente en todos los detectores y espesores. La versión usada aquí, ReciPro v4.854, es anterior al método **Matriz común**, y su base de haces y su normalización difieren de las actuales. Para la comparación de Matriz común con otro programa, véase [Precisión y límites](#method-accuracy).

![Comparación de simulación STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Hay disponible un informe más detallado en formato PDF: [Comparación de simulaciones STEM mediante la GUI de Dr. Probe (v1.10) y ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparación con py_multislice {#py-multislice}

Los mapas STEM-EDX de ReciPro también se han comparado con [py_multislice](https://github.com/HamishGBrown/py_multislice), un programa independiente que usa el método multislice con fonones congelados. La figura siguiente muestra los mapas O-K, Ti-K y Sr-L de SrTiO₃ [001] a 200 kV en una serie de espesores (3,91–62,48 nm), sin aberraciones (izquierda) y con Cs = 0,2 mm, desenfoque = −25,9 nm (derecha). Los mapas de ReciPro se calcularon con el método **Por dirección** de la versión 4.945.

![Comparación de simulaciones STEM-EDX: py_multislice frente a ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Las formas normalizadas de los mapas coinciden en 1–2 % para Ti-K y Sr-L en el límite delgado. Los **totales** difieren en ±10–17 % porque ambos códigos toman las secciones eficaces de ionización de fuentes distintas (Bote–Salvat en ReciPro, tablas del grupo Allen en py_multislice). En la figura, la razón ReciPro / py_multislice de los totales también cae con el espesor, porque la v4.945 no contaba la ionización producida por los electrones dispersados térmicamente. Con la **Matriz común** actual, que sí la cuenta, la razón entre 3,91 y 62,48 nm (sin aberraciones) es 1,10–1,09 para O-K, 0,97–0,94 para Ti-K y 1,00–0,99 para Sr-L.

El informe completo, con las curvas cuantitativas y el análisis en frecuencia espacial, está disponible en PDF: [Comparación de simulaciones STEM-EDX por py_multislice y ReciPro (v4.945, conjunto de datos de ionización v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Véase también

- [Simulador HRTEM/STEM (introducción)](index.md)
- [Simulación HRTEM](1-hrtem-simulation.md)
- [Simulación de potencial](3-potential-simulation.md)
- [Apéndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
