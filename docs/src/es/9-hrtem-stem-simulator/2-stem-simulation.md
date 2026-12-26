# Simulación STEM

La **simulación STEM (Scanning Transmission Electron Microscopy)** calcula imágenes de microscopía electrónica de transmisión de barrido.

![Simulador en modo STEM](../../assets/cap-es-auto/FormImageSimulator-stem.png)

> Esta página enumera todos los ajustes que aparecen a la derecha cuando **Modo de imagen = STEM**. Para los controles de la izquierda relativos a la visualización del resultado, el brillo y la normalización, consulta la [página de introducción](index.md). Solo se repite a continuación el **objetivo de visualización** específico de STEM.

!!! tip "Para un primer cálculo"
    1. En la ventana principal, elija el cristal y la dirección del haz. Seleccione **STEM**.
    2. Indique la tensión de aceleración, el semiángulo de convergencia, los ángulos interior y exterior del detector y el espesor de la muestra.
    3. Deje **Método** y **Resolución angular** en **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Compruebe el método previsto en la línea situada bajo los ajustes del método y pulse **Simular**.
    5. Revise los ajustes utilizados debajo de los controles y los avisos de la barra de estado. Antes de comparar intensidades, compruebe la convergencia según [Precisión y límites](#method-accuracy).

---

## Introducción

Un haz de electrones convergente se barre sobre la muestra, y los electrones transmitidos y dispersados en cada posición de barrido son recogidos por detectores anulares. ReciPro simula la imagen STEM con un cálculo de difracción dinámica.

### Flujo de cálculo

1. Calcular, con la teoría dinámica de la difracción, cómo se propagan por el cristal las ondas electrónicas para las direcciones de incidencia de la sonda convergente. Hay dos [métodos de cálculo](#calculation-methods). El método por defecto, **Matriz común**, trata juntas muchas direcciones de incidencia.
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

> **Ajustes típicos de detector** (cada uno disponible con un clic desde el menú contextual de las opciones STEM; los valores son para un semiángulo de convergencia α de unos 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Estos ajustes solo cambian los ángulos del detector; α no se modifica. El ABF (12–24 mrad) queda dentro del disco de campo claro solo si α es de 24 mrad o más, como con una sonda con corrección de aberraciones (Cs ≈ 0). Si se aumenta α con el valor por defecto Cs = 1 mm, la sonda se ensancha, también en el experimento; véase [Semiángulo de convergencia recomendado](#recommended-alpha).

---

## Parámetros de la muestra

![Parámetros de la muestra](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espesor** : espesor de la muestra (nm). En el modo **Imagen en serie**, este valor solo se ignora si se marca **Espesor (nm)**.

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
| **Semiáng. conv. α** | Semiángulo de la sonda convergente (mrad). Si las aberraciones son pequeñas, un ángulo mayor produce una sonda más fina. Al cambiar el ángulo también cambia el contraste de difracción. Véase [Semiángulo de convergencia recomendado](#recommended-alpha) | 10 mrad (por defecto); unos 10 mrad sin corrector de aberraciones (Cs ≈ 1 mm), 20–30 mrad con corrector |
| **Detector anular — Interior** | Semiángulo interior de captación del detector anular (mrad). La señal dentro de este ángulo se excluye | 80 (por defecto, HAADF); BF: 0 |
| **Detector anular — Exterior** | Semiángulo exterior de captación del detector anular (mrad). Se excluye la señal a ángulos iguales o superiores a este valor | 250 (por defecto, HAADF); BF: 5 |
| **Tamaño efectivo de la fuente (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Tamaño efectivo de la fuente de electrones (pm). Cada imagen elástica, TDS o EDX se convoluciona con una gaussiana de esta anchura, aunque sea inferior al tamaño de un píxel. Valores mayores difuminan la imagen y reducen el contraste de los detalles finos | 20 pm (por defecto) |

Los ángulos del detector solo se aplican a la imagen STEM de referencia (Elástico / TDS / Elástico &TDS); los mapas STEM-EDX no los usan. Los valores por defecto se aplican solo en el primer inicio; después se restauran los últimos valores utilizados. En un microscopio, los ángulos interior y exterior de un detector anular no se pueden cambiar por separado: ambos cambian con la longitud de cámara, y su cociente lo fija el detector. Introduzca el par de ángulos correspondiente a la longitud de cámara usada en el experimento.

### Semiángulo de convergencia recomendado {#recommended-alpha}

Cs es una propiedad de la lente objetivo y no se puede cambiar en un experimento, mientras que el semiángulo de convergencia α lo elige el experimentador (con la apertura del condensador y los ajustes de las lentes). Un α mayor no siempre da una sonda más fina: a partir de cierto ángulo, la aberración esférica ensancha la sonda. Una elección habitual es la condición de Scherzer para STEM (Kirkland), que da la sonda más fina para un Cs y una longitud de onda λ dados:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Cada celda indica α_opt (mrad) / Δf_opt (nm; negativo: subenfoque).

- En estas condiciones, también con «Por dirección» la **Resolución angular** automática (0,4 mrad) evita que las sondas repetidas se solapen (véase [Precisión y límites](#method-accuracy)) hasta un espesor de unos 200 nm o más. El desenfoque por defecto, −57,8 nm, es el desenfoque de Scherzer de HRTEM para 200 kV y Cs = 1 mm, y está cerca de Δf_opt.
- Con un α mayor, la sonda también es más ancha en el experimento, y el cálculo necesita una resolución angular más fina. Con «Matriz común» y **Resolución angular** en **Auto**, el paso se hace más fino a medida que la sonda se ensancha.
- Con un corrector de aberraciones (Cs de unos pocos µm o menos), la fórmula da 50 mrad o más, pero en la práctica las aberraciones de orden superior (como C5), que ReciPro no incluye, limitan α a unos 20–30 mrad. Con Cs ≈ 0, la sonda se ensancha sobre todo a lo largo del espesor ($R \approx t\alpha$); a 200 kV y α = 25 mrad, los 0,4 mrad de «Por dirección» siguen bastando hasta unos 120 nm.
- El mejor α en un experimento depende también del tamaño de la fuente, de la aberración cromática y del objetivo; en ABF, por ejemplo, α debe ser al menos el ángulo exterior del detector.

---

## Opciones STEM (simulación)

![Opciones STEM (simulación)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : cómo se calcula la imagen: **Auto** (por defecto), **Matriz común** o **Por dirección**. **Auto** usa «Matriz común», salvo que una macro haya fijado una opción que solo existe en «Por dirección» (como `STEM.HolzBothSides` o `STEM.TdsKernel`). La línea situada debajo muestra el método para las condiciones actuales, y los campos que ese método no usa se ocultan. «Matriz común» no usa **Ondas** ni **Espesor de capa (TDS)**. Véase [Métodos de cálculo](#calculation-methods).
- **Resolución angular** : paso entre las direcciones de incidencia de la sonda (mrad). Elija **Auto** (por defecto) o introduzca un valor.
    - **Auto** : «Matriz común» elige los pasos a partir de las aberraciones de la lente, el espesor de la muestra y el cristal. Las ondas en el cristal se calculan solo para direcciones de incidencia con un paso grueso y se interpolan entre ellas (cuando la interpolación no ahorraría tiempo, se calculan todas las direcciones). Las aberraciones de la lente y el diafragma se incluyen con un paso fino. Los pasos se eligen durante el cálculo, por lo que el campo muestra «—»; después del cálculo, la línea **Calculado** muestra el paso grueso. «Por dirección» usa 0,4 mrad, o un paso más fino si el semiángulo de convergencia es pequeño.
    - **Un valor fijo** : desmarque **Auto** para introducir el paso. Los valores menores muestrean la sonda con más finura, pero el cálculo tarda más; el número de direcciones crece como el cuadrado de $\alpha/\Delta\alpha$. «Matriz común» divide los vectores de la red recíproca en pasos iguales no mayores que este valor y calcula todas las direcciones, sin interpolación. La línea bajo el campo muestra el número de direcciones y el paso (por ejemplo, `12,597 direcciones incidentes, paso 0.399 mrad`). Use esta opción para comprobar el resultado de **Auto**.
    - A lo largo de un eje de zona normal a la superficie de la muestra, «Por dirección» también usa una cuadrícula alineada con la red recíproca, siempre que todas las reflexiones utilizadas, incluidas las HOLZ, caigan sobre ella. En los demás casos usa una cuadrícula cuadrada $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, de la que solo se calculan las direcciones dentro de un disco un 5 % mayor, aproximadamente, que el ángulo de convergencia (margen para la interpolación). La línea bajo el campo muestra entonces la división de la cuadrícula cuadrada (por ejemplo, `Rejilla: 132²`). Para la convergencia medida en la cuadrícula cuadrada, véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espesor de capa (TDS)** (solo **Por dirección**) : espesor de cada corte de la muestra (nm, de 0,1 a 10, valor predeterminado 1) para calcular la intensidad de la dispersión térmica difusa (TDS, inelástica). Un espesor menor permite integrar en profundidad con pasos más finos y aumenta el tiempo de cálculo.
- **Calculado** (**Base usada** en «Por dirección») : las condiciones usadas para la imagen mostrada. Con «Matriz común» y la resolución angular automática, esta línea indica el número de direcciones de incidencia para las que se calcularon realmente las ondas en el cristal y el paso entre ellas, por ejemplo `Calculado: 517 direcciones, paso 2.19 mrad`. Una línea naranja `Vibración térmica limitada a B = 20 Å²` enumera los átomos cuyos parámetros de desplazamiento son demasiado grandes y se limitan a este valor en el cálculo (véase [Precisión y límites](#method-accuracy)). Para «Por dirección», véase [Selección de haces en el modo Por dirección](#per-direction-basis). Para consultar los detalles, sitúe el puntero sobre la barra de estado o use la macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz común | Por dirección |
|---|---|---|
| Cómo se resuelve | El cristal se divide en capas de átomos y las ondas las atraviesan una tras otra. Muchas direcciones de incidencia comparten una matriz de dispersión | El problema de valores propios de las ondas de Bloch se resuelve para cada dirección de incidencia |
| Ondas incluidas | Se eligen automáticamente según el detector y el cristal, incluidas la dispersión hacia las zonas de Laue de orden superior (HOLZ) y la dispersión elástica a ángulos altos | Aproximadamente el número pedido en **Ondas** |
| Dispersión térmica difusa (TDS) | Los electrones dispersados se siguen hasta la superficie de salida, con su difracción posterior y nuevas dispersiones térmicas difusas | Solo la primera dispersión térmica difusa, con una aproximación local del núcleo del detector. No se incluye la difracción posterior |
| EDX | Se incluye la ionización producida por los electrones dispersados térmicamente, teniendo en cuenta cómo se concentran a lo largo de las columnas atómicas | Se supone que los electrones dispersados térmicamente se reparten de manera uniforme en la celda unidad |
| Cuadrícula de direcciones de incidencia | Alineada con la red recíproca. Con la resolución angular automática, se calcula con un paso grueso y se interpola | Alineada con la red recíproca con incidencia a lo largo de un eje de zona normal a la superficie de la muestra, si todas las reflexiones utilizadas caen sobre ella; en otro caso, cuadrada con interpolación |
| Orientación del cristal | Cualquiera | Cualquiera |
| Desplazamientos atómicos | Isótropos, anisótropos o ninguno (red estática) | Isótropos, anisótropos o ninguno (red estática) |

Normalmente, deje **Método** en **Auto**, que calcula con «Matriz común». Use «Por dirección» para comparar con resultados de versiones anteriores, o para seleccionar las ondas difractadas y estudiar su contribución a la imagen. La macro `STEM.RunInfo()` también indica el método usado para la imagen mostrada.

**Por qué muchas direcciones pueden compartir una matriz de dispersión.** En un cristal perfecto, las ondas incidentes cuyos vectores de onda transversales difieren en un vector de la red recíproca se acoplan con el mismo conjunto de ondas difractadas. Sus soluciones son columnas distintas de una misma matriz de dispersión, por lo que pueden calcularse juntas. ReciPro divide el cristal en capas de átomos y calcula, una tras otra, la dispersión en cada capa y la propagación hasta la siguiente. Se conservan las alturas de los átomos, por lo que la dispersión hacia las zonas de Laue de orden superior queda incluida sin tener que elegir su número. Para la teoría y la bibliografía, véase el [Apéndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Electrones dispersados por la vibración térmica.** «Matriz común» sigue los electrones dispersados térmicamente desde cada átomo hasta la superficie de salida. Esto incluye su concentración a lo largo de las columnas atómicas y sus dispersiones térmicas posteriores. El modelo físico es el del método de fonones congelados: los átomos vibran de forma independiente. No se usan números aleatorios, por lo que no aparece el ruido estadístico propio del método de fonones congelados.

**Superficies de la muestra.** «Matriz común» supone que las dos superficies de la muestra son perpendiculares al haz. En una muestra real no se conoce la altura a la que la superficie corta cada columna atómica. Por eso se promedian las imágenes correspondientes a distintas alturas de corte. Las columnas que solo difieren en esa altura (las relacionadas por una traslación de la red, o por un eje helicoidal o un plano de deslizamiento paralelos al haz) tienen el mismo brillo. En una muestra delgada real, columnas del mismo tipo pueden diferir en brillo porque la superficie las corta a alturas distintas. En la egirina (NaFeSi₂O₆) a lo largo de [011], por ejemplo (200 kV, α = 20 mrad, detector de 80–250 mrad), el brillo de las columnas de Fe puede variar entre el 83 y el 107 % de la media con un espesor de 5 nm, y entre el 95 y el 105 % con 20 nm. No se pueden calcular los efectos de una estructura superficial conocida en una muestra delgada ni los de la forma de una nanopartícula.

**Ejemplos de tiempo de cálculo.** Se calcularon imágenes HAADF con 8 hilos en un PC de 16 núcleos (AMD Ryzen 9 9950X), a lo largo de [001] ([110] para GaAs y Si), a 200 kV con α = 10 mrad, un detector de 80–250 mrad, un espesor de 20 nm, 64 × 64 píxeles y la resolución angular automática. SrTiO₃, Au, GaAs, Si y cuarzo tardaron 2–4 s; olivino, 5 s; albita, 6 s; piropo, 9–10 s, y enstatita, 15–16 s. Las celdas unidad grandes de baja simetría, los ejes de zona de índices altos, los semiángulos de convergencia grandes y los mapas EDX requieren más tiempo.

### Precisión y límites {#method-accuracy}

!!! warning "Antes de comparar intensidades con un experimento"
    Las precisiones que se indican aquí proceden de comparaciones con cálculos más rigurosos que usan el mismo modelo de los átomos. Las diferencias respecto a un experimento incluyen además efectos ajenos a este cálculo, como los errores en los parámetros de desplazamiento atómico y en el espesor de la muestra, la respuesta del detector, las capas superficiales amorfas y la dispersión por excitación de plasmones.

**Matriz común**

- **Comparación con el método de fonones congelados.** Las imágenes se compararon con cálculos multislice de otro programa, con el método de fonones congelados. En 81 puntos de 24 condiciones, entre ellas SrTiO₃, Au, WC y soluciones sólidas (30–1000 kV, espesor de 0,8–41 nm, detector de 80–250 mrad), la diferencia RMS de la intensidad media fue del 0,5 %, y la mayor diferencia, del 2,6 %, para Au a 1000 kV.
- **Resolución angular automática.** Las imágenes se compararon con cálculos de todas las direcciones con un paso fino en 27 condiciones, entre ellas ejes de zona de índices altos, detectores de ángulo bajo y semiángulos de convergencia grandes. Las medias de las imágenes difirieron en menos del 0,3 %, y los píxeles individuales, en menos de un 1 % aproximadamente de la media de la imagen.
- **Condiciones con errores mayores.** En muestras gruesas que contienen elementos pesados (como 60 nm de PbTe o Pt), la intensidad a ángulos altos resulta aproximadamente un 1 % demasiado baja. Los detectores con un intervalo angular estrecho, de unos 10 mrad, pueden presentar errores del 1–2 %, y los elementos pesados a 1000 kV, errores del 1–3 %. En estructuras en las que un átomo pesado con ocupación inferior a 1 está repartido entre dos sitios separados 0,03–0,1 nm, la intensidad a ángulos altos puede tener un error de varios puntos porcentuales.
- **Vibraciones térmicas grandes.** Los átomos cuyo desplazamiento equivale a un $B$ isótropo superior a 20 Å² se calculan con 20 Å². La línea naranja de *Opciones STEM (simulación)* y la información emergente de la barra de estado enumeran estos átomos y sus valores originales. Compruebe que los valores son correctos.
- Para comprobar un resultado, desmarque **Auto** en **Resolución angular** y compare con imágenes calculadas para todas las direcciones con pasos cada vez menores.

**Por dirección**

- **Tratamiento de la dispersión térmica difusa.** No se calculan la difracción posterior de los electrones dispersados ni sus nuevas dispersiones térmicas difusas, y el núcleo del detector usa una aproximación local. El número de ondas difractadas también es limitado. Por eso, las intensidades de las imágenes de campo oscuro pueden diferir en decenas de por ciento de las de «Matriz común», y aumentar el número de ondas difractadas no elimina la diferencia. La tabla muestra el intervalo de la diferencia relativa de la media de la imagen respecto a «Matriz común» (a lo largo de [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² para Au), 10–40 nm, 80–400 ondas difractadas). No compare intensidades absolutas entre imágenes calculadas con métodos distintos.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Número de ondas difractadas.** Aumente **Ondas** por etapas hasta que dejen de cambiar tanto las intensidades en las posiciones de interés como la media de la imagen.
- **Cuadrícula cuadrada.** En la cuadrícula cuadrada, las amplitudes se interpolan entre las direcciones de incidencia, y un paso grueso representa mal los bordes del diafragma y del detector. Las intensidades locales y el contraste pueden cambiar en muestras gruesas, con detectores de campo claro estrechos y con aberraciones grandes; compruébelo con una **Resolución angular** menor. En la cuadrícula alineada con la red recíproca no se interpola nada, y los bordes del diafragma y del detector se incluyen por su área. Para Au [001] (200 kV, α = 20 mrad, 10 nm, detector de 30–100 mrad, Cs = 0), el error de contraste con la misma **Resolución angular** fue menos de un quinto del de la cuadrícula cuadrada.
- **Intensidades negativas.** La detección aproximada de la TDS puede producir intensidades negativas, físicamente imposibles.

**Ambos métodos**

- **Sondas repetidas.** Muestrear las direcciones de incidencia con un paso Δθ hace que la sonda calculada se repita con un periodo λ/Δθ (6,3 nm para 0,4 mrad a 200 kV), del mismo modo que en un cálculo multislice la sonda se repite con el tamaño de la celda periódica (supercelda). Si la aberración esférica, el desenfoque y el espesor de la muestra ensanchan la sonda hasta un radio $R$ mayor que la mitad de este periodo, las sondas repetidas se solapan e interfieren, y el contraste puede errar en decenas de por ciento. Con «Matriz común» y **Resolución angular** en **Auto**, el paso se elige de modo que no se solapen, y normalmente este problema no se presenta. Con un paso fijo, y con «Por dirección», ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ángulos θ hasta α y profundidades z hasta el espesor (Δf < 0: subenfoque). Si el paso es demasiado grueso, la barra de estado muestra un aviso, y la información emergente indica $R$ y el paso necesario, $\lambda/(2R)$. La imagen en sí no se modifica. Por ejemplo, a 200 kV con Cs = 1 mm, desenfoque de Scherzer y α = 25 mrad, $R$ es de unos 14 nm y el paso debe ser menor que unos 0,09 mrad. Con α = 10 mrad (por defecto), $R$ es de aproximadamente 1 nm y basta con 0,4 mrad. Qué cambiar depende de lo que se puede cambiar:

    - La **Resolución angular** es solo un ajuste del cálculo. Un valor de $\lambda/(2R)$ o menor elimina el solapamiento con ambos métodos sin cambiar las condiciones. Con «Matriz común», también basta con **Auto**.
    - El semiángulo de convergencia α se puede cambiar en el experimento. Si α es mayor que el ángulo que da la sonda más fina para ese Cs (véase [Semiángulo de convergencia recomendado](#recommended-alpha)), la sonda también es ancha en el experimento, y la información emergente lo indica. Compruebe que α coincide con el del experimento.
    - Cs y el cociente entre los ángulos interior y exterior del detector los fija el instrumento. Introduzca los valores del instrumento en lugar de cambiarlos para evitar el aviso.
- **Tamaño de píxel.** Elija un tamaño de píxel (**Resolución**) inferior a $\lambda/(4\sin\alpha)$: 25 pm a 200 kV y α = 25 mrad, 6,3 pm a α = 100 mrad. Los píxeles mayores no permiten mostrar los detalles más finos que puede producir la sonda, y la media de la imagen puede ser inexacta.
- **Corrección de píxeles negativos.** Tras aplicar el desenfoque debido al tamaño de la fuente, ReciPro pone a 0 los píxeles negativos de la imagen elástica y de la imagen TDS por separado y después suma ambas imágenes. Para cada una de estas imágenes, la barra de estado muestra un aviso si el mínimo antes de la corrección es inferior a −10⁻⁸ y, además, o bien su valor absoluto supera el 5 % del máximo antes de la corrección, o bien el aumento de la media supera el 1 % de la media corregida. La información emergente indica los valores. Con «Matriz común», ningún píxel era negativo antes de esta corrección en las condiciones usadas para comprobar la precisión.

### Selección de haces en el modo Por dirección {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usada** / **Haces elásticos en el anillo** describen los haces empleados para calcular la imagen STEM mostrada. Antes del primer cálculo, los campos muestran «—». La primera línea indica el número de haces y, si el haz incide a lo largo de un eje de zona, cuántos hay en cada capa *l* de las zonas de Laue. `l=0` corresponde a la zona de Laue de orden cero y los valores positivos de *l* al lado de la esfera de Ewald donde aparece el anillo HOLZ (por ejemplo, `Base usada: 305 haces (l=-1/0/1: 92/121/92)`). En las demás orientaciones aparece «fuera del eje de zona». La segunda línea indica cuántos haces elásticos tienen el centro dentro del anillo del detector y cuántos de ellos son haces HOLZ.

- **Anillo HOLZ** aparece en una tercera línea cuando el haz está alineado con un eje de zona y un anillo HOLZ se solapa con el intervalo angular del detector. Identifica el anillo de menor orden que cumple esta condición e indica cuántos de sus haces candidatos se incluyen en el cálculo (por ejemplo, `Anillo HOLZ 111–114 mrad (l=1): 44 de 228 haces de la banda`). La banda comprende los haces de esa capa con un factor de estructura elástico no despreciable que pueden satisfacer la condición de Bragg para alguna dirección del cono de convergencia ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimación paraxial). Salen entre los dos ángulos indicados (del centro al borde del cono, para el eje de zona exacto), de modo que solo esos haces aportan a la imagen la intensidad elástica del anillo. Se omiten las capas en las que todas las reflexiones tienen un factor de estructura nulo (por ejemplo, *l* = 2 en Si [111]), aunque la dispersión múltiple puede darles cierta intensidad. En celdas unidad grandes, la banda se estima por muestreo y se marca con «~». La segunda y la tercera línea aparecen en naranja si el cálculo incluye menos de la mitad de los haces candidatos. El color recuerda que conviene repetir el cálculo con más haces. Por sí solo no permite determinar la precisión ni la convergencia del resultado.

**Número de haces e intensidad media**

El método predeterminado estima la importancia de los haces para decidir cuántos incluir de cada zona de Laue. En pruebas a 200 kV (sonda de 25 mrad, detector de 80–200 mrad, espesor de 20–80 nm), la intensidad media de la imagen se aproximó a la de un cálculo de referencia incluso con menos de la mitad de los haces candidatos. En Si [001] (anillo a 96–99 mrad, 352 haces en la banda), la diferencia fue del 1,5 % con 300 haces, 68 de ellos de la banda, y del 1,0 % con 600 y 128, respectivamente. En Au [001] (111–114 mrad, 228 haces en la banda), fue del 2,9 % con 300 y 44, y del 1,1 % con 600 y 108. En Si [111] (*l* = 3, 126–129 mrad), fue del 1,6 % con 300 haces y ninguno de la banda.

**Cómo se seleccionan los haces**

Los haces HOLZ (*l* ≠ 0) se seleccionan por pares (g, −g) y solo se incluyen si el par tiene suficiente importancia. A 200 kV y con 80 haces se incluyen 24 haces HOLZ en Si [001] y 36 en Si [111], pero ninguno en Au [001] ni en SrTiO₃ [001]. La base abarca ambos lados de la capa cero. Para cada candidato g se incluye también −g entre los candidatos, de modo que las capas −l y +l tienen el mismo número de haces. Los pares se ordenan según la suma de las importancias de primer orden de sus dos haces. La importancia de cada haz es el promedio de $\min(1, |U_g/Q_g|)$ sobre el círculo de convergencia, donde $Q_g$ varía con la dirección de incidencia. Este orden determina cuántos haces se incluyen en cada capa de Laue. A continuación, la capa cero se completa por grupos enteros de igual $|g|$, en orden creciente, incluidas las reflexiones prohibidas que puede excitar la dispersión múltiple dentro de la propia capa. Por eso, el total puede diferir ligeramente del número solicitado. La propiedad de macro `STEM.HolzBothSides = false` restablece la base de un solo lado (principalmente el de la esfera de Ewald), que en las pruebas subestimó la TDS en un pequeño porcentaje incluso con muchos haces. La propiedad experimental `STEM.TdsKernel` selecciona el núcleo del detector para el cálculo de la TDS. La primera línea indica estas opciones cuando se activan. Tras el cálculo, sitúe el puntero sobre la barra de estado para consultar el intervalo de cada capa en el plano. La función de macro `STEM.BasisSummary()` devuelve el mismo desglose.

---

## Modo único/en serie

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modo único/en serie](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagen única** : calcula una imagen STEM al espesor actual.
- **Imagen en serie** : genera una serie de imágenes con el espesor / desenfoque escalonado por etapas (definido mediante **Inicio / Paso / Núm**; la lista de abajo también se puede editar directamente).

---

## Propiedades de la imagen

![Propiedades de la imagen](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamaño (An×Al)** : número de píxeles de la imagen barrida (predeterminado 512×512). En **Por dirección**, la resolución del problema de valores propios y el cálculo de $I(Q)$ (etapas 1–4 de la barra de estado) no dependen de él. Solo interviene en la síntesis final de la imagen en el espacio real a partir de los coeficientes $I(Q)$, cuyo coste es proporcional a píxeles × número de vectores $Q$.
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
| **Elástico &TDS** | Suma de elástica + TDS |
| **EDX** | Mapa de rayos X característicos. La línea que se muestra (por ejemplo `O-K`) se elige en el cuadro combinado situado debajo, y **EDX común** en *Normalización* pone los canales de la misma magnitud (canales de capa: vacantes; series de líneas: fotones de rayos X) en un mismo rango de visualización compartido, de modo que cambiar entre ellos no reescala la imagen |

!!! note
    Las tres imágenes se reconstruyen a partir de la parte real de la suma de Fourier, de modo que **Elástico &TDS** es exactamente la suma de las otras dos. Hasta la versión 4.944 se tomaba el módulo, lo que rompía esa identidad y aclaraba ligeramente los píxeles oscuros. Véase [Reconstrucción de una imagen real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valores de píxel"
    **Elástico**, **TDS** y **Elástico &TDS** indican la fracción calculada de electrones incidentes que llega al detector. Para un detector que cubre todos los ángulos, el límite a espesor cero es 1 para **Elástico** y **Elástico &TDS**, y 0 para **TDS**. Los valores negativos se ponen a 0 (véase [Precisión y límites](#method-accuracy)). Para guardar estos valores en TIFF, desmarque **Min** y **Max** en *Normalización* y **Desenfoque gaussiano (FWHM)** en *Ajuste*. La función de macro `STEM.GetImageValues()` devuelve esos mismos valores. Hasta la versión 4.956 se dividía por (div/2)², donde div es el número de direcciones de la sonda a lo largo de un lado de la malla (`Rejilla: div²` en **Resolución angular**), en lugar de por el número de direcciones incidentes (en la cuadrícula alineada, la suma de sus pesos). Los valores eran unas 2,7 veces mayores, con un factor que depende ligeramente de div. Las imágenes mostradas no cambian. En la cuadrícula cuadrada, el intervalo del detector incluye su ángulo interior y excluye el exterior; en la cuadrícula alineada, los haces situados en el borde se cuentan según el área. En ambos casos, dos detectores anulares adyacentes no cuentan dos veces un haz elástico situado en su límite común.

---

## Mapas elementales STEM-EDX {#stem-edx}

![Mapas elementales STEM-EDX](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marque **Calcular mapas EDX** para calcular mapas de rayos X característicos junto con la imagen STEM. Las señales elástica, TDS y EDX salen del mismo cálculo STEM, y después se conmuta entre ellas en [Objetivo de visualización STEM](#stem-display-target) sin volver a calcular.

No hay selector de elementos. Cuando la casilla está activada se calculan **todos los canales elemento/capa que pueden calcularse para este cristal a esta tensión de aceleración**, y la línea situada bajo la casilla los enumera (por ejemplo `3 mapa(s): O-K, Mg-K, Al-K`). Un canal está disponible cuando la tensión de aceleración se encuentra en el intervalo de 30–400 kV (el rango de la tabla incluida), el borde de ionización queda por debajo de ella y la capa está cubierta por los datos incluidos — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); los canales L y M suman las subcapas presentes. La tabla incluida almacena factores de forma de ionización totalmente relativistas para todos los canales hasta un vector de dispersión de 16 Å⁻¹, o menos a tensiones de aceleración bajas. No se extrapola nada: donde el cálculo necesita un vector de dispersión mayor que el que cubre una fila de la tabla, el factor de forma se pone a cero y el canal se marca con ⚠ en el cuadro combinado de EDX. Si no hay ningún canal disponible, el cálculo se rechaza con un mensaje explicativo en lugar de producir un mapa vacío.

Con «Matriz común» no hace falta preocuparse por la división de la cuadrícula. Con «Por dirección», bajo **Resolución angular** en *Opciones STEM (simulación)* se muestran el número de direcciones de incidencia y su paso si todas las reflexiones, incluidas las HOLZ, pueden caer sobre la cuadrícula alineada. En los demás casos se muestra la división de la cuadrícula cuadrada y, mientras **Calcular mapas EDX** está marcado, también la división recomendada, por ejemplo `Rejilla: 132² (recomendado: ≥48²)`. Esta cuadrícula depende de **Resolución angular** y del ángulo de convergencia; véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Por debajo de la división recomendada, la desviación de la simetría hermítica en ±q puede superar la tolerancia e interrumpir el cálculo, por lo que el valor aparece en naranja y se pide confirmación antes de empezar.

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

### Precisión y coste {#edx-accuracy}

Los mapas EDX se calculan en la misma ejecución y con el mismo [método](#calculation-methods) que la imagen STEM. Ambos métodos suman, a lo largo del espesor de la muestra, la ionización de las capas internas causada por los electrones en la muestra.

**Matriz común**

- La ionización producida por las ondas dispersadas elásticamente y por los electrones dispersados térmicamente se calcula a partir de la intensidad electrónica en los átomos. Esto incluye la concentración de los electrones dispersados cerca de las columnas atómicas. Se conservan las alturas de los átomos, por lo que también se pueden calcular cristales con un periodo largo en la dirección del haz.
- Respecto al método de fonones congelados, las intensidades medias difirieron en menos del 0,6 % para las líneas K de SrTiO₃ y forsterita y para la línea Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm), y en menos del 0,9 % para las líneas Au L₃ y M₅.
- La señal débil de un elemento ligero que aparece sobre una columna pesada vecina puede tener un error de varios puntos porcentuales. En cristales con Pb, la intensidad de O-K sobre las columnas de Pb (de 1/7 a 1/35 de la intensidad en las posiciones de O) resultó un 1–7 % demasiado alta.
- Con $B$ = 0, las intensidades EDX también pueden diferir mucho de la realidad. Asigne a los átomos valores adecuados de $B$.

**Por dirección**

- La ionización producida por los electrones que han sufrido dispersión térmica difusa se añade como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aquí $C(\mathbf R,z)$ es la fracción de electrones que, con la sonda en $\mathbf R$, no han sufrido dispersión térmica hasta la profundidad $z$, y $\mu_{00}$ es la ionización por unidad de profundidad promediada en la celda unidad. Se supone así que los electrones dispersados se reparten de manera uniforme en la celda unidad. En realidad, una parte permanece cerca de las columnas atómicas, por lo que las intensidades son demasiado bajas en muestras gruesas de elementos pesados.
- Si el número de ondas difractadas indicado en **Ondas** es demasiado bajo, puede subestimarse la ionización de las capas internas, que se produce cerca de los núcleos. Los mapas EDX requieren más ondas difractadas que la imagen STEM. En SrTiO₃ [001] con $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), las intensidades medias de Ti-K fueron inferiores a las de «Matriz común» en aproximadamente un 21 % (80 haces) y un 12 % (160 haces), y las de O-K, en aproximadamente un 6 % y un 1 %, respectivamente. La diferencia depende del elemento, de la capa electrónica y del espesor. No use estos porcentajes como factores de corrección; aumente el número de ondas difractadas hasta que las intensidades dejen de variar.
- El paso de integración en profundidad se fija en **Espesor de capa (TDS)**. El error de integración es aproximadamente proporcional al valor de **Espesor de capa (TDS)**. Como referencia, el error es de un 2–3 % con un paso de 1 nm, de un 4–8 % con 2 nm y de un 12–23 % con 4 nm (respecto a la intensidad máxima, para SrTiO₃ de 39 nm de espesor). Al reducir el espesor de capa a la mitad, el error se reduce aproximadamente a la mitad y el coste de la integración en profundidad casi se duplica.

Con **Por dirección** en la rejilla cuadrada, si se introducen aberraciones (por ejemplo, Cs = 1 mm con desenfoque de Scherzer y α = 25 mrad), la fase de aberración oscila rápidamente en la rejilla de direcciones de la sonda. Incluso con una rejilla fina, STEM-EDX puede interrumpir el cálculo con el error *non-Hermitian residual* para evitar que un muestreo angular insuficiente introduzca artefactos que alteren la intensidad del mapa en un pequeño porcentaje. Reduzca considerablemente el valor de **Resolución angular**, aunque el cálculo tarde más. En teoría, la intensidad media del mapa EDX a lo largo de un periodo completo del cristal es independiente de las aberraciones. Las intensidades de las columnas atómicas individuales y la media en un campo de visión limitado sí dependen de ellas. En la rejilla alineada con la red recíproca (véase **Resolución angular**) no se interpola, por lo que este error no suele producirse. Aun así, el mapa es incorrecto si el paso es demasiado grueso para la sonda (véase la sonda repetida en [Precisión y límites](#method-accuracy)). Compruebe que al reducir el valor de **Resolución angular** obtiene el mismo resultado.

Con ambos métodos, los valores negativos de los píxeles del mapa EDX se sustituyen por 0. La barra de estado muestra un aviso si el valor absoluto del píxel más negativo supera el 5 % de la intensidad máxima o si el aumento de la intensidad media debido a la corrección supera el 1 % de la media corregida. La ayuda emergente muestra los detalles de cada canal afectado.

---

## Coste computacional

La simulación STEM es costosa computacionalmente, por lo que conviene fijar adecuadamente los siguientes parámetros.

| Factor | Impacto |
|--------|--------|
| **Ángulo de convergencia** | Mayor → más solapamiento de discos CBED → mayor coste |
| **Ondas de Bloch** (Por dirección) | El coste del problema de valores propios escala como N³ |
| **Cristal y dirección del haz** («Matriz común») | Cuanto mayor es la celda unidad, menor la simetría o más altos los índices del eje de zona, más tiempo y memoria se necesitan |
| **Parámetros de desplazamiento atómico** («Matriz común») | Si faltan o son muy pequeños, se necesitan muchas más direcciones de incidencia → mucho más tiempo, sobre todo en los mapas EDX |
| **Espesor** (Matriz común) | Mayor → las ondas se propagan a lo largo de una distancia mayor → más tiempo |
| **Mapas EDX** | Cuantos más canales (elemento y capa electrónica), más tiempo y memoria se necesitan |
| **Resolución angular** | Con «Matriz común», **Auto** suele ser lo más rápido. Con un paso fijo, el número de direcciones de incidencia crece con el inverso del cuadrado del paso |
| **Píxeles de la imagen (Tamaño)** | En **Por dirección**, solo influye en la síntesis final en el espacio real (píxeles × número de vectores $Q$). Las etapas 1–4 no dependen de ellos |

---

## Importancia del factor de temperatura

Para modelar la dispersión térmica difusa en HAADF-STEM, indique los parámetros de desplazamiento atómico adecuados para cada sitio (B isótropo o parámetros anisótropos). Estos parámetros determinan el factor de Debye–Waller. Use valores conocidos, por ejemplo de la bibliografía. Si desconoce el valor, puede usar $B \approx 0.5\ \text{Å}^2$ en un cálculo de prueba. Los sitios con desplazamiento nulo no contribuyen a la TDS. Si el desplazamiento es nulo en todos los sitios, la intensidad de la TDS es cero y la imagen HAADF no se calcula correctamente. En ese caso aparece una línea naranja en **Opciones STEM** con el mensaje **Sin parámetros de desplazamiento atómico efectivos: cálculo sin vibración térmica (TDS = 0). Las imágenes de campo oscuro pueden diferir mucho de las experimentales.** Puede realizar el cálculo de todos modos. Revise todos los sitios, ya que basta con introducir un parámetro de desplazamiento positivo efectivo en un solo sitio con ocupación distinta de cero para que desaparezca el aviso.

La forma de calcular la señal TDS depende del [método](#calculation-methods). «Matriz común» sigue los electrones dispersados térmicamente hasta la superficie de salida. «Por dirección» usa una aproximación local del núcleo del detector y no calcula la difracción posterior a la dispersión difusa. La aproximación local es menos precisa para detectores estrechos, elementos pesados y tensiones de aceleración bajas. Consulte [Precisión y límites](#method-accuracy) antes de usar intensidades absolutas.

| Detector | Rango | Contribución principal |
|----------|-------|-------------------|
| BF, ABF | Dentro del ángulo de convergencia | Elástica |
| LAADF, HAADF | Fuera del ángulo de convergencia | Inelástica (TDS) |

---

## Comparación con Dr. Probe

Se ha confirmado que las simulaciones STEM de ReciPro coinciden estrechamente con la ampliamente usada GUI de Dr. Probe (v1.10). La figura siguiente compara ambas para los detectores BF, ABF, LAADF y HAADF a lo largo de una serie de espesores (2.96–60.05 nm), tanto sin aberraciones (izquierda) como con Cs = 0.2 mm, desenfoque = −25.9 nm (derecha). Los dos códigos coinciden en todos los tipos de detector y espesores. La comparación se hizo con ReciPro v4.854, antes de cambios posteriores en la base de haces y en la normalización y antes de incorporar el método **Matriz común**. Para consultar la comparación de **Matriz común** con otro programa, véase [Precisión y límites](#method-accuracy).

![Comparación de simulación STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Hay disponible un informe más detallado en formato PDF: [Comparación de simulaciones STEM mediante la GUI de Dr. Probe (v1.10) y ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparación con py_multislice {#py-multislice}

Los mapas STEM-EDX de ReciPro también se han contrastado con [py_multislice](https://github.com/HamishGBrown/py_multislice), un programa independiente que usa el método multislice con fonones congelados. La figura compara los mapas O-K, Ti-K y Sr-L de SrTiO₃ [001] a 200 kV en una serie de espesores (3,91–62,48 nm), sin aberraciones (izquierda) y con Cs = 0,2 mm, desenfoque = −25,9 nm (derecha). Los mapas de ReciPro se calcularon con el método **Por dirección** de la versión 4.945.

![Comparación de simulaciones STEM-EDX: py_multislice frente a ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Las formas normalizadas de los mapas coinciden en 1–2 % para Ti-K y Sr-L en el límite delgado. Los **totales** difieren en ±10–17 % porque ambos códigos toman las secciones eficaces de ionización de fuentes distintas (Bote–Salvat en ReciPro, tablas del grupo Allen en py_multislice). En esta figura (v4.945), la razón ReciPro / py_multislice también cae con el espesor, porque esa versión no contaba la ionización producida por los electrones dispersados térmicamente. Las versiones posteriores la incluyen. Sin aberraciones y con «Matriz común», la razón de los totales entre 3,91 y 62,48 nm es 1,10–1,09 para O-K, 0,97–0,94 para Ti-K y 1,00–0,99 para Sr-L (sin esta ionización, 1,09–0,90, 0,94–0,71 y 0,93–0,69). La razón Ti-K / O-K a 62,48 nm es 0,86 veces la de py_multislice. Para Au [001] a 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L alcanza 1,02 veces el valor de un cálculo con fonones congelados. <!-- 261226Cl 測り直し: 新しい行列共有 -->

El informe completo, con las curvas cuantitativas y el análisis en frecuencia espacial, está disponible en PDF: [Comparación de simulaciones STEM-EDX por py_multislice y ReciPro (v4.945, conjunto de datos de ionización v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Véase también

- [Simulador HRTEM/STEM (introducción)](index.md)
- [Simulación HRTEM](1-hrtem-simulation.md)
- [Simulación de potencial](3-potential-simulation.md)
- [Apéndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
