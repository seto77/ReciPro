# Simulación STEM

La **simulación STEM (Scanning Transmission Electron Microscopy)** calcula imágenes de microscopía electrónica de transmisión de barrido mediante el método de ondas de Bloch.

![Simulador en modo STEM](../../assets/cap-es-auto/FormImageSimulator-stem.png)

> Esta página enumera todos los ajustes que aparecen a la derecha cuando **Modo de imagen = STEM**. Para los controles de la izquierda relativos a la visualización del resultado, el brillo y la normalización, consulta la [página de introducción](index.md). Solo se repite a continuación el **objetivo de visualización** específico de STEM.

!!! tip "Para un primer cálculo"
    1. En la ventana principal, elija el cristal y la dirección del haz. Seleccione **STEM**.
    2. Indique la tensión de aceleración, el semiángulo de convergencia, los ángulos interior y exterior del detector y el espesor de la muestra.
    3. Deje el método, las capas HOLZ y el límite de dispersión elástica en **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Compruebe el método previsto en la línea situada bajo los ajustes del método y pulse **Simular**.
    5. Revise los ajustes utilizados debajo de los controles y los avisos de la barra de estado. Antes de comparar intensidades, compruebe la convergencia según [Precisión y límites](#method-accuracy).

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

> **Ajustes típicos de detector** (cada uno disponible con un clic desde el menú contextual de las opciones STEM; los valores son para un semiángulo de convergencia α de unos 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Estos ajustes solo cambian los ángulos del detector; α no se modifica. El ABF (12–24 mrad) queda dentro del disco de campo claro solo si α es de 24 mrad o más, como con una sonda con corrección de aberraciones (Cs ≈ 0). Si se aumenta α con el valor por defecto Cs = 1 mm, la barra de estado puede avisar de que la **Resolución angular** es demasiado gruesa; véase [Precisión y límites](#method-accuracy).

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

- Con estos ajustes, la **Resolución angular** por defecto de 0,4 mrad evita que las sondas repetidas se solapen (véase [Precisión y límites](#method-accuracy)) hasta un espesor de unos 200 nm o más. El desenfoque por defecto, −57,8 nm, es el desenfoque de Scherzer de HRTEM para 200 kV y Cs = 1 mm, y está cerca de Δf_opt.
- Con un α mayor, la sonda también es más ancha en el experimento, y el cálculo necesita una resolución angular más fina.
- Con un corrector de aberraciones (Cs de unos pocos µm o menos), la fórmula da 50 mrad o más, pero en la práctica las aberraciones de orden superior (como C5), que ReciPro no incluye, limitan α a unos 20–30 mrad. Con Cs ≈ 0, la sonda se ensancha sobre todo a lo largo del espesor ($R \approx t\alpha$); a 200 kV y α = 25 mrad, 0,4 mrad bastan hasta unos 120 nm.
- El mejor α en un experimento depende también del tamaño de la fuente, de la aberración cromática y del objetivo; en ABF, por ejemplo, α debe ser al menos el ángulo exterior del detector.

---

## Opciones STEM (simulación)

![Opciones STEM (simulación)](../../assets/cap-es-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : cómo se calcula la imagen: **Auto** (por defecto), **Matriz común** o **Por dirección**. Véase [Métodos de cálculo](#calculation-methods). La línea situada bajo los ajustes del método muestra el método para las condiciones actuales: para Matriz común, el número de matrices (antes de que la simetría del cristal lo reduzca) y su dimensión (el número de haces en una matriz); para Por dirección, el motivo por el que no se puede usar Matriz común, si lo hay. Los campos que el método no usa se ocultan; los ajustes cuyo cambio podría permitir Matriz común siguen visibles.
- **Capas HOLZ** (solo Matriz común) : número de zonas de Laue de orden superior incluidas a cada lado de la zona de orden cero, **Auto** (por defecto) o de 0 a 8. Véase [Capas HOLZ](#holz-layers).
- **Límite de dispersión elástica** (solo **Matriz común**) indica el ángulo máximo de dispersión elástica que se incluye en el cálculo (mrad). Sustituye a **Ondas**. Cuanto mayor sea el límite, más haces incluirá cada matriz y más tardará el cálculo. El límite es independiente del ángulo exterior del detector. Con **Auto**, se incluyen los vectores de onda transversales hasta el borde de la sonda ($\sin\alpha/\lambda$) más 20 nm⁻¹, con un mínimo de 30 nm⁻¹. A 200 kV y α = 25 mrad, esto equivale a unos 75 mrad. Si también se calculan mapas EDX, el límite aumenta entre 10 y 30 nm⁻¹ en función de la amplitud de las vibraciones térmicas de los átomos (hasta unos 100–150 mrad en este ejemplo). Consulte [Precisión y coste](#edx-accuracy). Si falta memoria, el límite efectivo puede ser menor. Cuando hay que incluir el anillo de una zona de Laue de orden superior, **Auto** amplía el límite si es posible (véase [Capas HOLZ](#holz-layers)). La imagen excluye la dispersión elástica por encima del límite. Por ejemplo, si el límite es de 75 mrad, la imagen de un detector de 80–250 mrad solo contiene la señal de TDS y es nula para una red estática. La TDS se calcula en todo el detector.
- **Resolución angular** : paso entre las direcciones de incidencia de la sonda (mrad, por defecto 0.4). Valores menores muestrean la sonda con más finura, pero son más lentos. Matriz común divide los vectores de la red recíproca en pasos iguales no mayores que este valor, y la línea bajo el campo muestra el resultado (por ejemplo, `13,289 direcciones incidentes, paso 0.388 mrad`). A lo largo de un eje de zona normal a la superficie de la muestra, Por dirección usa una cuadrícula alineada del mismo tipo, siempre que todas las reflexiones utilizadas, incluidas las HOLZ, caigan sobre ella; en los demás casos usa una cuadrícula cuadrada $N\times N$ con $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, de la que solo se calculan las direcciones dentro de un disco un 5 % mayor que el ángulo de convergencia (margen para la interpolación). La línea muestra entonces la división de la cuadrícula cuadrada (por ejemplo, `Rejilla: 132²`). En los dos métodos, el número de direcciones crece como el cuadrado de $\alpha/\Delta\alpha$. Para la convergencia medida, véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espesor de capa (TDS)** (solo **Por dirección**) : espesor de cada corte de la muestra (nm, de 0,1 a 10, valor predeterminado 1) para calcular la intensidad de la dispersión térmica difusa (TDS, inelástica). Un espesor menor permite integrar en profundidad con pasos más finos y aumenta el tiempo de cálculo.
- **Matrices usadas** (**Base usada** en **Por dirección**) : las líneas al pie del recuadro describen el cálculo de la imagen mostrada. En **Matriz común** indican el número de matrices resueltas, su dimensión máxima, las capas HOLZ y el límite de dispersión elástica. Una línea naranja indica que falta todo o parte del anillo de una zona de Laue que la selección automática considera importante (por lo general, la de primer orden), pese a que el amortiguamiento térmico estimado es débil. En muestras gruesas, las intensidades de campo claro pueden sobrestimarse entonces en varios puntos porcentuales. Para **Por dirección**, véase [Selección de haces en el modo Por dirección](#per-direction-basis). Para consultar los detalles, sitúe el puntero sobre la barra de estado o use la macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz común | Por dirección |
|---|---|---|
| Matrices que resolver | Una matriz compartida por muchas direcciones de incidencia | Una matriz para cada dirección de incidencia |
| Cuadrícula de direcciones de incidencia | Alineada con la red recíproca | Alineada con la red recíproca con incidencia a lo largo de un eje de zona normal a la superficie, si todas las reflexiones utilizadas caen sobre ella; cuadrada en otro caso |
| Entre las direcciones | Sin interpolación | Sin interpolación en la cuadrícula alineada; en la cuadrada, las amplitudes se interpolan |
| Haces en una matriz | Todos los haces dentro de **Límite de dispersión elástica**, en las zonas de Laue dadas por **Capas HOLZ** | Aproximadamente el número pedido en **Ondas** |
| TDS (por defecto) | Usa los momentos individuales de las dos ondas que interfieren; integración numérica en profundidad (Gauss–Legendre) | Aproximación local del núcleo del detector; integración por capas |
| Se aplica a | Haz a lo largo de un eje de zona de índices bajos y perpendicular a la superficie de la muestra. Requiere la biblioteca de cálculo nativa de ReciPro | Cualquier orientación |
| Desplazamientos atómicos | Isótropos, anisótropos (tensores completos sin valores principales negativos) o ninguno (red estática) | Isótropos, anisótropos o ninguno (red estática) |

**Auto** selecciona **Matriz común** si se cumplen los requisitos siguientes. En caso contrario elige **Por dirección**. Además de las condiciones de la tabla, se requiere memoria suficiente y una dimensión estimada de las matrices de 20 000 como máximo. Si se calcula la señal de TDS o de EDX, el número estimado de vectores de onda transversales en la superficie de salida tampoco debe superar los 5000. Si **Capas HOLZ** también está en **Auto**, solo se incluyen las zonas de Laue de orden superior cuyo anillo se prevé visible. Si las matrices resultan demasiado grandes y el límite de dispersión elástica se había ampliado automáticamente para abarcar el anillo, ReciPro prueba primero con el límite habitual. Si hace falta, prueba después con 0 capas. Siempre se respeta el límite fijado a mano. Si selecciona **Matriz común** y no se puede usar, ReciPro indica el motivo y no realiza el cálculo. La macro `STEM.RunInfo()` indica el método usado para la imagen mostrada.

**Por qué muchas direcciones pueden compartir una matriz.** En un cristal perfecto, las ondas incidentes cuyos vectores de onda transversales difieren en un vector de la red recíproca perpendicular al haz se mezclan con el mismo conjunto de ondas difractadas. Sus soluciones son columnas distintas de una misma matriz de dispersión y pueden calcularse juntas. Esto se conoce como la diagonalización por bloques del problema mediante la simetría de traslación. ReciPro obtiene solo las columnas necesarias de la matriz de dispersión, propagando las ondas a través del cristal con transformadas rápidas de Fourier (FFT). No construye la matriz de estructura completa ni la diagonaliza. Cuando la cuadrícula de direcciones de incidencia está alineada con la red recíproca, cada amplitud que necesita la imagen se calcula directamente, sin interpolación. Para la teoría y la bibliografía, véase el [Apéndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Ejemplo.** Espinela (MgAl₂O₄) a lo largo de [001] a 200 kV, con α = 25 mrad y una resolución angular de 0,4 mrad: el paso pasa a ser de 0,388 mrad y la sonda contiene 13 289 direcciones de incidencia, incluidas las del borde, cuya celda de la cuadrícula queda solo en parte dentro del diafragma. Con 0 capas HOLZ comparten 256 matrices, unas 52 direcciones cada una, y la simetría del cristal deja 45 matrices por resolver. Cada matriz contiene unos 460 haces; esa es su dimensión.

En este ejemplo de la espinela, el límite automático de dispersión elástica da más haces por matriz que los 80 predeterminados en **Por dirección**. **Matriz común** requiere muchas menos matrices y evita la diagonalización. Con $B$ = 0,5 Å², un espesor de 20 nm y una imagen de campo claro de 512 × 512 píxeles, Matriz común tardó 2 s en un PC con un procesador de 16 núcleos (AMD Ryzen 9 9950X). **Por dirección** tardó 2 s con 80 haces y 22 s con 300 haces. La relación depende del cristal y de las condiciones, y la precisión de las imágenes también varía con el método y el número de haces.

### Precisión y límites {#method-accuracy}

!!! warning "Antes de comparar intensidades cuantitativamente"
    **Auto** elige los ajustes de cálculo a partir de estimaciones del tamaño de las matrices, la memoria necesaria y el amortiguamiento térmico de la dispersión hacia las zonas de Laue de orden bajo. No comprueba si la imagen ha convergido para el espesor indicado. Verifique tanto la intensidad media como las intensidades locales, sobre todo si la muestra es gruesa, el semiángulo de convergencia es grande, los desplazamientos atómicos son pequeños o el periodo de repetición en la dirección del haz es largo.

- En la cuadrícula cuadrada, las amplitudes se interpolan entre las direcciones de incidencia. Esto puede cambiar las intensidades locales y el contraste, sobre todo en muestras gruesas. En la cuadrícula alineada con la red recíproca no hay interpolación, y los bordes del diafragma y del detector se incluyen por su área: cada par de direcciones de incidencia se pondera por la fracción de su celda en la que ambas direcciones quedan dentro del diafragma y, para la imagen elástica, la dirección de salida queda dentro del detector. Para Au [001] con Por dirección (200 kV, α = 20 mrad, 10 nm, detector de 30–100 mrad, Cs = 0), el error de contraste con la misma **Resolución angular** fue menos de un quinto del de la cuadrícula cuadrada. Para Si [001] con Matriz común (200 kV, α = 10 mrad, 10 nm, Cs = 0, paso de 0,9 mrad), estos pesos redujeron el error de contraste de la imagen HAADF del 3 % al 0,1 % y el error de la media ABF (5–10 mrad) del 0,8 % al 0,01 %.
- En la cuadrícula cuadrada, una **Resolución angular** gruesa representa mal los bordes del diafragma y del detector. En la cuadrícula alineada, los bordes se incluyen por su área, pero las amplitudes se siguen considerando constantes dentro de cada celda. En ambos casos, un paso grueso importa sobre todo en detectores de campo claro estrechos, muestras gruesas y aberraciones grandes.
- Muestrear las direcciones de incidencia con un paso Δθ hace que la sonda calculada se repita con un periodo λ/Δθ (6,3 nm para 0,4 mrad a 200 kV), del mismo modo que un cálculo multislice repite la sonda con el tamaño de su celda periódica (supercelda). Si la aberración esférica, el desenfoque y el espesor de la muestra ensanchan la sonda hasta un radio $R$ mayor que la mitad de este periodo, las sondas repetidas se solapan e interfieren. En ambos métodos, el contraste puede entonces errar en decenas de por ciento. ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ángulos θ hasta α y profundidades z hasta el espesor (Δf < 0: subenfoque). Si el paso es demasiado grueso, la barra de estado muestra un aviso; la información emergente indica $R$ y el paso necesario $\lambda/(2R)$. La imagen en sí no se modifica. Por ejemplo, a 200 kV con Cs = 1 mm, desenfoque de Scherzer y α = 25 mrad, $R$ es de unos 14 nm y el paso debe ser menor que unos 0,09 mrad. Con α = 10 mrad (por defecto), $R$ es de aproximadamente 1 nm y basta con 0,4 mrad. Qué cambiar depende de lo que se puede cambiar:

    - La **Resolución angular** es solo un ajuste del cálculo. Un valor de $\lambda/(2R)$ o menor elimina el solapamiento sin cambiar las condiciones; solo el cálculo tarda más.
    - El semiángulo de convergencia α se puede cambiar en el experimento. Si α es mayor que el ángulo que da la sonda más fina para ese Cs (véase [Semiángulo de convergencia recomendado](#recommended-alpha)), la sonda también es ancha en el experimento, y la información emergente lo indica. Compruebe que α coincide con el del experimento.
    - Cs y el cociente entre los ángulos interior y exterior del detector los fija el instrumento. Introduzca los valores del instrumento en lugar de cambiarlos para evitar el aviso.
- Para comprobar un resultado, mantenga fijo el método de cálculo, reduzca el valor de **Resolución angular** y compare la intensidad media, las intensidades locales y el contraste. En **Matriz común**, varíe por separado el **Límite de dispersión elástica** y las **Capas HOLZ**. Fije el límite de dispersión elástica al comparar distintos números de capas. En **Por dirección**, aumente **Ondas** por etapas. Compare tanto la media de la imagen como las intensidades en las posiciones de interés. En una supercelda, la primera zona de Laue que produce una dispersión apreciable puede ser la segunda o una de orden superior. Pruebe también con 2 y 3 capas HOLZ.
- Si usa **Matriz común** con detectores de ángulo alto, compruebe el **Límite de dispersión elástica**. La dispersión elástica por encima de ese límite se omite. Si el límite es inferior al ángulo interior del detector, la imagen calculada solo contiene TDS. En ese caso, una fracción de TDS del 100 % no demuestra que la dispersión elástica sea despreciable en la muestra real.
- Como orientación, elija un tamaño de píxel (**Resolución**) inferior a $\lambda/(4\sin\alpha)$. A 200 kV, este límite es de 25 pm para α = 25 mrad y de 6,3 pm para α = 100 mrad. Los píxeles mayores no permiten distinguir los detalles más finos que puede producir la sonda y pueden alterar la media de la imagen.
- Truncar el conjunto de capas HOLZ o aproximar la detección de la TDS puede producir intensidades negativas, físicamente imposibles. Tras aplicar el desenfoque debido al tamaño de la fuente, ReciPro pone a 0 los píxeles negativos de la imagen elástica y de la imagen TDS por separado y después suma ambas imágenes. Para cada componente, la barra de estado muestra un aviso si el mínimo antes de la corrección es inferior a −10⁻⁸ y se cumple al menos una de dos condiciones. La primera es que el valor absoluto de ese mínimo supere el 5 % del máximo sin corregir. La segunda es que el aumento de la media supere el 1 % de la media corregida. Los valores aparecen en la descripción emergente. Puede haber dispersión difusa incluso donde la TDS se ha puesto a 0.
- En **Matriz común**, limitar el número de capas HOLZ también puede afectar a la precisión de la intensidad elástica total. Para una red estática, ReciPro comprueba la desviación absoluta respecto a la intensidad incidente. Con vibraciones térmicas, solo comprueba el exceso sobre la intensidad incidente. Si la desviación supera el 0,5 % para alguna combinación de dirección de incidencia y espesor, aparece un aviso. Este diagnóstico no estima el error en la intensidad del detector. La ausencia de avisos tampoco garantiza la convergencia. Si la descripción emergente de la barra de estado señala este problema, varíe el número de capas HOLZ y el límite de dispersión elástica y compruebe que la intensidad del detector haya convergido.
- Ninguno de los métodos calcula la difracción de los electrones después de la dispersión difusa, lo que puede afectar a la distribución angular de la TDS. Aumentar el número de haces o de capas HOLZ o refinar el muestreo angular no elimina este error del modelo. La tabla compara **Matriz común** con un cálculo *multislice* de fonones congelados (abTEM) para Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² y 40 nm. Se promediaron 16 posiciones de la sonda. En estas condiciones, las intensidades elásticas medias de los detectores de campo claro y de ángulo bajo coincidieron con diferencias inferiores al 1 %. El grado de concordancia puede variar en cada posición de la sonda o para otras muestras y espesores. Con el detector estrecho de campo claro (0–5 mrad), la TDS calculada fue el 39 % de la intensidad difusa calculada con fonones congelados. En ese cálculo de referencia, la componente difusa representa alrededor del 2 % de la intensidad total de campo claro.

    | Detector (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensidad difusa con fonones congelados | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

- Con «Por dirección», las intensidades de las imágenes de campo oscuro pueden diferir en decenas de por ciento de las de «Matriz común». Las causas son la aproximación local del núcleo del detector y el número limitado de ondas difractadas. Al aumentar las ondas, en HAADF solo se reduce una parte de la diferencia. En LAADF no siempre se reduce e incluso puede aumentar. La tabla muestra el intervalo de la diferencia relativa de la media de la imagen respecto a «Matriz común» (a lo largo de [001], 200 kV, α = 10 mrad, $B$ = 0,4–0,7 Å², 10–40 nm, 80–400 ondas difractadas). No compare intensidades absolutas entre imágenes calculadas con métodos distintos.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### Capas HOLZ {#holz-layers}

Con 0, el potencial del cristal se proyecta a lo largo del haz y solo se calcula la zona de Laue de orden cero. Con 1, se incluye la primera zona de Laue a cada lado. **Matriz común** cuenta las capas a partir de la separación mínima que permite el centrado de la red. Por ejemplo, en el Si con red centrada en las caras y el haz en [110], una capa a cada lado corresponde a `l=±2` en la indicación de **Por dirección**. Con el mismo límite de dispersión elástica, la dimensión de las matrices se triplica aproximadamente y, en nuestras pruebas, el cálculo tardó de 2 a 11 veces más. La tabla da la relación entre la media de la imagen con 0 y con 1 para ocho cristales a lo largo de [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, cuarzo y espinela; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, haces hasta 30 nm⁻¹ en ambos). Estos cocientes miden la sensibilidad al número de capas. No miden la concordancia con el experimento. El límite de dispersión elástica en esta comparación era de unos 75 mrad, por lo que la columna de 80–250 mrad solo compara la TDS, tanto con 0 como con 1 capa. La tabla no permite determinar el efecto de añadir capas en imágenes HAADF que incluyan dispersión elástica de ángulo alto.

| Detector (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Media de la imagen, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Cuando los desplazamientos atómicos son pequeños, omitir la dispersión hacia las HOLZ puede llevar a sobrestimar la intensidad de campo claro. En Al₂O₃ con $B$ = 0,2 Å² y un espesor de 40 nm, la intensidad media de campo claro con 0 capas fue un 1,7 % mayor que con 1 capa.

Si las vibraciones térmicas son débiles y los átomos pesados, una capa no siempre basta. En redes estáticas a lo largo de [001] a 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm), al pasar de 1 a 3 capas, la media de la imagen varió hasta un 0,3 % en Si, un 1 % en GaAs, un 4 % en SrTiO₃ y un 7 % en Au.

**Auto** estima tanto la intensidad de la dispersión en cada zona de Laue como el amortiguamiento térmico de la dispersión hacia su anillo. Para estimar la intensidad, suma los cuadrados de los módulos de los coeficientes de Fourier del potencial de dispersión elástica de las reflexiones próximas al origen del espacio recíproco. La zona de primer orden suele ser la principal candidata. Si en la celda unidad se repite la misma estructura, o casi la misma, en la dirección del haz, como en una supercelda o en una estructura ordenada, las zonas de menor orden dispersan débilmente. En ese caso, **Auto** llega hasta la zona que más contribuye a la dispersión.

Para cada zona, ReciPro estima qué fracción de la dispersión hacia su anillo subsiste tras el amortiguamiento térmico. Para ello promedia $\exp(-B G^2/2)$ a lo largo del anillo. Aquí $G$ es el módulo del vector de dispersión desde el haz incidente hasta el anillo (nm⁻¹) y $B$ es el menor parámetro de desplazamiento isótropo de los sitios atómicos ocupados (nm², 1 Å² = 0,01 nm²). Se calcula la media para la incidencia a lo largo del eje de zona y en el borde del cono de convergencia, y se toma la mayor de las dos. En los sitios con parámetros de desplazamiento anisótropos, $B G^2$ se sustituye por $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$, donde $\mathbf B = 8\pi^2\mathbf U$ es el tensor de desplazamiento del sitio, y se usa la mayor de las medias de todos los sitios.

Una fracción de 0,2 o más no basta por sí sola para incluir la zona. ReciPro reduce esta estimación para las zonas que dispersan débilmente y considera aquellas cuyo valor ajustado es de al menos 0,2. Si una zona de orden superior contribuye mucho más que todas las anteriores juntas, ReciPro puede intentar incluir las capas hasta ese orden. Si ninguna cumple el criterio, usa 0 capas. Si el límite de dispersión elástica es automático, se amplía para abarcar el anillo siempre que sea posible. ReciPro vuelve a 0 capas si el cálculo resulta demasiado grande o si no existe una malla de direcciones de incidencia adecuada para ese eje de zona. Para muchos cristales a temperatura ambiente se eligen 0 capas. La selección es empírica. Para comparaciones cuantitativas, varíe tanto el número de capas como el límite de dispersión elástica.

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

Con **Matriz común**, el panel **Opciones STEM** de la sección de simulación muestra bajo **Resolución angular** el número de direcciones de incidencia de la sonda y el paso angular entre ellas, por ejemplo `13,289 direcciones incidentes, paso 0.388 mrad`.

Con **Por dirección**, en el mismo lugar se muestran el número de direcciones incidentes y su paso cuando todas las reflexiones, incluidas las HOLZ, pueden caer sobre la rejilla alineada. En los demás casos se muestra la división de la rejilla cuadrada y, si se marca **Calcular mapas EDX**, también el número de divisiones recomendado, por ejemplo `Rejilla: 132² (recomendado: ≥48²)`. La rejilla depende de **Resolución angular** y del semiángulo de convergencia (véase [Muestreo angular de la sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Si hay menos divisiones de las recomendadas, la desviación de la simetría hermítica de los coeficientes de Fourier en ±q puede superar la tolerancia e interrumpir el cálculo. Por eso el valor aparece en naranja y se pide confirmación antes de empezar.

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

ReciPro calcula los mapas EDX y la imagen STEM en la misma ejecución y con el mismo [método](#calculation-methods). En ambos métodos se calcula a cada profundidad la ionización de las capas internas causada por las ondas dispersadas elásticamente y se integra esta contribución a lo largo del espesor de la muestra. La ionización producida por los electrones que han sufrido dispersión térmica difusa se añade como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aquí $C(\mathbf R,z)$ es la fracción de electrones que, con la sonda en $\mathbf R$, no han sufrido dispersión térmica difusa hasta la profundidad $z$, y $\mu_{00}$ es la ionización por unidad de profundidad promediada en la celda unidad. Se supone que los electrones dispersados se reparten de manera uniforme en la celda unidad. En realidad, una parte permanece cerca de las columnas atómicas, por lo que las intensidades siguen siendo demasiado bajas en muestras gruesas con elementos pesados (véase [Comparación con py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Matriz común**

- La ionización de las capas internas se concentra cerca de los núcleos. Por eso, la intensidad EDX es sensible a las ondas dispersadas a ángulos grandes, sobre todo cuando las vibraciones térmicas son débiles. Si **Límite de dispersión elástica** está en **Auto**, ReciPro aumenta el límite habitual en función del menor valor de $B$ entre los sitios atómicos con ocupación distinta de cero (si los desplazamientos son anisótropos, el menor valor principal en el plano perpendicular al haz). La última columna muestra ejemplos de la diferencia de intensidad media respecto a un cálculo con un límite aún mayor (incidencia [001], 200 kV, α = 25 mrad, espesores de 5–30 nm y **Capas HOLZ** en 0). La diferencia depende del elemento, de la capa electrónica, del espesor y de las condiciones de iluminación. En un píxel concreto, la diferencia puede ser mayor que en la media.

    | Valor mínimo de $B$ | Aumento del límite para EDX | Límite típico a 200 kV y α = 25 mrad | Diferencia de intensidad media (señal, radio de referencia) |
    |---|---|---|---|
    | 0,3 Å² o más | 10 nm⁻¹ | unos 100 mrad (40 nm⁻¹) | Con $B$ = 0,5 Å², 0,2 % (SrTiO₃, Sr-K, 50 nm⁻¹) y 0,7 % (Au-L, 65 nm⁻¹) |
    | Mayor que 0 y menor que 0,3 Å² | 20 nm⁻¹ | unos 126 mrad (50 nm⁻¹) | Con $B$ = 0,2 Å², 0,3 % (SrTiO₃, Sr-K, 80 nm⁻¹) y 0,8 % (Au-L, 80 nm⁻¹) |
    | 0 (sin vibración térmica) | 30 nm⁻¹ | unos 151 mrad (60 nm⁻¹) | 2,4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- Con $B$ = 0, las intensidades EDX convergen lentamente. Para Au [001] a 200 kV y α = 25 mrad, **Auto** seleccionó 1 capa HOLZ y un límite de unos 151 mrad (60 nm⁻¹). Comparamos los mapas de Au-L y Au-M para espesores de 5 y 20 nm con mapas de referencia calculados con 3 capas HOLZ y unos 228 mrad (90 nm⁻¹). Con **Auto**, las intensidades medias fueron un 9,1–24,5 % más altas. Según el mapa, la mayor diferencia absoluta entre píxeles correspondientes fue del 29,1–64,4 % de la intensidad máxima del mapa de referencia. Asigne a los átomos valores realistas de $B$ antes de calcular los mapas EDX.
- Las reflexiones HOLZ también influyen en la intensidad EDX, sobre todo cuando las vibraciones térmicas son débiles. Para SrTiO₃ [001] con $B$ = 0 y un espesor de 20 nm (200 kV, α = 25 mrad, límite de unos 151 mrad), la intensidad media de Sr-K con 0 capas fue aproximadamente un 35 % mayor que con 1 capa. Para los cálculos habituales, deje **Capas HOLZ** en **Auto**. Para el análisis cuantitativo por EDX, revise los ajustes seleccionados y compruebe la convergencia variando por separado el número de capas HOLZ y el límite de dispersión elástica.
- Si falta memoria o las matrices resultan demasiado grandes, ReciPro prueba límites automáticos cada vez menores, en pasos de 10 nm⁻¹. La ayuda emergente de la barra de estado enumera los motivos. El registro del cálculo (macro `STEM.RunInfo()` y archivos TIFF guardados) indica el límite utilizado y el motivo por el que se descartó el inmediatamente superior. Si se usa el mismo límite que en un cálculo sin EDX, el error de la intensidad media EDX puede superar el 10 % en algunos cristales.
- El mismo límite se aplica a la imagen STEM calculada en la misma ejecución. Por ejemplo, con un límite de unos 75 mrad, la imagen de un detector de 80–250 mrad solo contiene la señal de TDS. Si al calcular los mapas EDX el límite sube a unos 100 mrad, la imagen incluye también la dispersión elástica entre 80 y 100 mrad. Para comparar imágenes STEM calculadas con y sin EDX, fije los valores de **Método**, **Capas HOLZ**, **Límite de dispersión elástica** y **Resolución angular**, ya que **Auto** puede elegir otros ajustes al añadir EDX.
- La distribución de la probabilidad de ionización se promedia sobre un periodo del cristal en la dirección del haz. Así se pierde parte de la relación entre la altura de cada átomo y la intensidad de la onda electrónica a esa profundidad. Respecto a un cálculo que conserva más componentes de Fourier de esa distribución a lo largo del haz, la diferencia de intensidad media fue de aproximadamente un 1–2 % para Sr-K en SrTiO₃ [001] y de alrededor de un 1 % o menos para Sr-L en Sr₂TiO₄ [001], cuyo periodo es de 1,26 nm. La diferencia aumenta cuando el periodo es largo y los átomos pesados solo ocupan parte de él. En una estructura de prueba con una sola capa de Pb por periodo de 1,56 nm, la diferencia para Pb-L fue de aproximadamente un 8–12 %. Cada valor es la media de cuatro imágenes con espesores que aumentan en un cuarto del periodo a partir de 5 o 30 nm. Para un espesor concreto o una sola columna atómica, la diferencia puede ser mayor. Si el periodo de repetición de la celda unidad en la dirección del haz supera 1 nm, aparece un aviso en la ayuda emergente de la barra de estado.

**Por dirección**

- Si el número de ondas difractadas indicado en **Ondas** es demasiado bajo, puede subestimarse la ionización de las capas internas, que se produce cerca de los núcleos. Los mapas EDX requieren más ondas difractadas que la imagen STEM. En SrTiO₃ [001] con $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), las intensidades medias de Ti-K fueron inferiores a las obtenidas con **Matriz común** en aproximadamente un 20 % (80 haces) y un 10 % (160 haces). Para O-K, las intensidades fueron aproximadamente un 6 % y un 2 % menores, respectivamente. La diferencia depende del elemento, de la capa electrónica y del espesor. No use estos porcentajes como factores de corrección. Aumente el número de ondas difractadas hasta que las intensidades dejen de variar.
- El paso de integración en profundidad se fija en **Espesor de capa (TDS)**. El error de integración es aproximadamente proporcional al valor de **Espesor de capa (TDS)**. Como referencia, el error es de un 2–3 % con un paso de 1 nm, de un 4–8 % con 2 nm y de un 12–23 % con 4 nm (respecto a la intensidad máxima, para SrTiO₃ de 39 nm de espesor). Al reducir el espesor de capa a la mitad, el error se reduce aproximadamente a la mitad y el coste de la integración en profundidad casi se duplica. **Matriz común** elige automáticamente los pasos de integración.

Con **Por dirección** en la rejilla cuadrada, si se introducen aberraciones (por ejemplo, Cs = 1 mm con desenfoque de Scherzer y α = 25 mrad), la fase de aberración oscila rápidamente en la rejilla de direcciones de la sonda. Incluso con una rejilla fina, STEM-EDX puede interrumpir el cálculo con el error *non-Hermitian residual* para evitar que un muestreo angular insuficiente introduzca artefactos que alteren la intensidad del mapa en un pequeño porcentaje. Reduzca considerablemente el valor de **Resolución angular**, aunque el cálculo tarde más. En teoría, la intensidad media del mapa EDX a lo largo de un periodo completo del cristal es independiente de las aberraciones. Las intensidades de las columnas atómicas individuales y la media en un campo de visión limitado sí dependen de ellas. En la rejilla alineada con la red recíproca (véase **Resolución angular**) no se interpola, por lo que este error no suele producirse. Aun así, el mapa es incorrecto si el paso es demasiado grueso para la sonda (véase la sonda repetida en [Precisión y límites](#method-accuracy)). Compruebe que al reducir el valor de **Resolución angular** obtiene el mismo resultado.

Con ambos métodos, los valores negativos de los píxeles del mapa EDX se sustituyen por 0. La barra de estado muestra un aviso si el valor absoluto del píxel más negativo supera el 5 % de la intensidad máxima o si el aumento de la intensidad media debido a la corrección supera el 1 % de la media corregida. La ayuda emergente muestra los detalles de cada canal afectado.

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
| **Resolución angular** | Al reducir el paso angular, el número de direcciones de incidencia crece aproximadamente en proporción al inverso del cuadrado del paso. El efecto en el tiempo de cálculo depende del método |
| **Píxeles de la imagen (Tamaño)** | En **Por dirección**, solo influye en la síntesis final en el espacio real (píxeles × número de vectores $Q$). Las etapas 1–4 no dependen de ellos |

---

## Importancia del factor de temperatura

Para modelar la dispersión térmica difusa en HAADF-STEM, indique los parámetros de desplazamiento atómico adecuados para cada sitio (B isótropo o parámetros anisótropos). Estos parámetros determinan el factor de Debye–Waller. Use valores conocidos, por ejemplo de la bibliografía. Si desconoce el valor, puede usar $B \approx 0.5\ \text{Å}^2$ en un cálculo de prueba. Los sitios con desplazamiento nulo no contribuyen a la TDS. Si el desplazamiento es nulo en todos los sitios, la intensidad de la TDS es cero y la imagen HAADF no se calcula correctamente. En ese caso aparece una línea naranja en **Opciones STEM** con el mensaje **Sin parámetros de desplazamiento atómico efectivos: cálculo sin vibración térmica (TDS = 0). Las imágenes de campo oscuro pueden ser mucho más débiles que en un experimento.** Puede realizar el cálculo de todos modos. Revise todos los sitios, ya que basta con introducir un parámetro de desplazamiento positivo efectivo en un solo sitio con ocupación distinta de cero para que desaparezca el aviso.

La forma de calcular la señal TDS depende del [método](#calculation-methods): por defecto, Matriz común usa los momentos individuales de las dos ondas que interfieren, y Por dirección una aproximación local del núcleo del detector, menos precisa para detectores estrechos, elementos pesados y tensiones de aceleración bajas. Ninguno de los dos métodos calcula la difracción posterior a la dispersión difusa. Consulte [Precisión y límites](#method-accuracy) antes de usar intensidades absolutas.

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

Las formas normalizadas de los mapas coinciden en 1–2 % para Ti-K y Sr-L en el límite delgado. Los **totales** difieren en ±10–17 % porque ambos códigos toman las secciones eficaces de ionización de fuentes distintas (Bote–Salvat en ReciPro, tablas del grupo Allen en py_multislice). En estas figuras (v4.945), la razón ReciPro / py_multislice también cae con el espesor, porque esa versión no contaba la ionización producida por los electrones dispersados térmicamente. Las versiones posteriores a v4.957 la añaden como contribución uniforme. Sin aberraciones y con «Matriz común», la razón de los totales entre 3,91 y 62,48 nm pasa de 1,09–0,90 a 1,10–1,06 para O-K, de 0,94–0,71 a 0,95–0,80 para Ti-K y de 0,93–0,69 a 0,94–0,82 para Sr-L. La concordancia de la razón Ti-K / O-K empeora ligeramente (a 62,48 nm, 0,75 veces la razón de py_multislice en lugar de 0,78), porque no se describen los electrones que permanecen cerca de las columnas de Ti. Para Au [001] a 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L alcanza 0,71 veces el valor de un cálculo con fonones congelados (0,51 sin esta contribución). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

El informe completo, con las curvas cuantitativas y el análisis en frecuencia espacial, está disponible en PDF: [Comparación de simulaciones STEM-EDX por py_multislice y ReciPro (v4.945, conjunto de datos de ionización v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Véase también

- [Simulador HRTEM/STEM (introducción)](index.md)
- [Simulación HRTEM](1-hrtem-simulation.md)
- [Simulación de potencial](3-potential-simulation.md)
- [Apéndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
