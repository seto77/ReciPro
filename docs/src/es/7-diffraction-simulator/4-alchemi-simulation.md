# Simulación ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **qué sitio ocupa un dopante** midiendo los rendimientos de rayos X característicos mientras el cristal se inclina a lo largo de una fila sistemática, y leyendo la dependencia con la orientación. El simulador ALCHEMI de ReciPro calcula hacia adelante la **curva de inclinación (rendimiento de ionización frente a orientación)** a partir de una estructura cristalina y un conjunto de hipótesis de sitio.

> **Función en versión preliminar.** La v1 solo realiza **cálculo directo unidimensional**. El ajuste a datos experimentales y el mapa 2D (2D-HARECXS) no están implementados. **Hasta donde saben los autores, no existe ningún otro simulador directo de ALCHEMI disponible públicamente.** Lea [Alcance y limitaciones conocidas](#alcance-y-limitaciones-conocidas) antes de usar los resultados cuantitativamente.

Se abre desde el menú **Opciones** del [Simulador de difracción](index.md) → **Simulador ALCHEMI...**

Condiciones de la GUI: Fuente de ondas = Electrones (el cristal, la tensión de aceleración y la orientación se toman del simulador de difracción principal). Con otras fuentes no se puede calcular; se muestra el aviso *ALCHEMI es solo para electrones. Ajuste la fuente del simulador de difracción a Electrón.*

![Simulador ALCHEMI](../../assets/cap-es-auto/FormALCHEMI.png)

---

## Qué se calcula

Para cada dirección de incidencia, ReciPro calcula el campo de ondas dentro del cristal mediante el método de ondas de Bloch. Para cada par de sitio y canal de ionización, obtiene el rendimiento de ionización por electrón incidente hasta el espesor $t$. El rendimiento es la suma de dos componentes. Las fórmulas, las definiciones y los datos se encuentran en [A3.6. Cálculo de ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

- El **rendimiento por canalización** se debe a la ionización que produce el campo de Bloch coherente en los átomos de cada sitio, en la **aproximación de factor de forma local** de ICSC (Oxley & Allen 2003).
- La **componente descanalizada** es la ionización que producen, en el espesor restante, los electrones que la dispersión térmica difusa extrae del campo coherente. Se supone que viajan en direcciones aleatorias.

### Componente descanalizada

Al desmarcar **Incluir la componente descanalizada** en **Cálculo** se elimina este término. Según el espesor, su contribución al rendimiento total, expresada en porcentaje, puede alcanzar varias decenas, por lo que omitirlo puede exagerar el contraste entre sitios tras la normalización.

### Magnitud de salida {#output-quantity}

La magnitud de salida depende del tipo de canal seleccionado en **Canales de ionización**.

- **Capa** : el **número de vacantes de capa interna generadas por electrón incidente**.
- **Serie de líneas de rayos X** (Kα, Kβ, Lα, Lβ, Mα; desmarcada por defecto) : el **número de fotones de rayos X generados por electrón incidente** (en todas las direcciones). Se aplican los rendimientos de fluorescencia, las cascadas Coster–Kronig y radiativas y la ramificación de líneas de xraylib 4.2.1. No se incluye la cascada Auger.

⚠ **Ninguno de los dos es un número de cuentas.** Tres etapas los separan de una intensidad EDX medida. Para una capa no se calcula ninguna de las etapas; para una serie de líneas no se calculan las etapas 2 y 3 ni la cascada Auger de la etapa 1. Téngalas en cuenta por separado al comparar con intensidades medidas, factores k o composiciones.

1. **vacante → fotón** : rendimiento de fluorescencia y ramificación de líneas de la capa
2. **fotón → fotón que sale de la muestra** : autoabsorción de rayos X. Depende de la **profundidad a la que se creó el fotón** y del ángulo de salida, por lo que multiplicar la curva terminada por un único factor de absorción no la corrige
3. **fotón → cuenta** : eficiencia del detector, ángulo sólido y el procesado del espectro

La normalización ICP divide cada curva por su media a lo largo del barrido. Los **factores multiplicativos independientes de la orientación** se cancelan así, incluso para líneas de energías muy distintas. Los fondos aditivos y los picos solapados pueden persistir. **En general, la autoabsorción tampoco se cancela**: la canalización modifica la distribución en profundidad de las vacantes, por lo que la fracción absorbida varía durante el barrido. Elegir líneas de energía similar puede reducir la diferencia en este efecto.

---

## Panel izquierdo: ajustes

### Barrido de inclinación

| Elemento | Descripción | Predeterminado |
|----------|-------------|----------------|
| **Fila g = ( h k l )** | Fila sistemática a barrer, dada como los índices de reflexión $(h\,k\,l)$ de su vector de la red recíproca $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (no como una dirección $[u\,v\,w]$). El cristal se inclina alrededor del eje perpendicular tanto al haz como a $\mathbf{g}$, de modo que el barrido recorre esta fila a través de sus condiciones de Bragg | (1 0 0) |
| **Rango  ±** | Semianchura del barrido de inclinación (mrad). Si la anchura total del barrido supera los 10 mrad, compruebe la convergencia con expanded-basis en el [diagnóstico de la base](#diagnóstico-de-la-base). Por encima de una anchura total de 30 mrad, el barrido queda fuera de la exactitud que garantiza la v1 | 8 mrad |
| **Puntos** | Número de puntos del barrido (3–1001) | 101 |

La línea inferior muestra el ángulo de Bragg $\theta_B$ de la fila seleccionada, la semianchura del barrido en unidades de $\theta_B$ y el paso de inclinación.

⚠ **El valor por defecto de ±8 mrad es un punto de partida cómodo, no un óptimo.** Elija la amplitud en unidades de $\theta_B$ de modo que los rasgos que quiere comparar queden dentro del barrido. Cuando Jones (2002) indica que la iluminación se puede abrir hasta **aproximadamente el ángulo de Bragg**, se refiere al **semiángulo de convergencia del cono incidente**. **No** es una recomendación sobre la semianchura del barrido de inclinación.

### Espesor

Indique inicio, fin y paso (nm). **Todos los espesores se calculan juntos en una sola ejecución.** La casilla **Espesor** bajo la curva selecciona el que se muestra.

El contraste de sitio cambia mucho —e incluso puede invertir su signo— entre muestras delgadas y gruesas, así que compruebe varios espesores antes de sacar conclusiones.

### Cálculo

| Elemento | Descripción | Predeterminado |
|----------|-------------|----------------|
| **Ondas difr. máx.** | Número solicitado de haces difractados por orientación (1–1600). Los empates en el umbral se incluyen. El cálculo usa la unión de las reflexiones seleccionadas a lo largo del barrido | 120 |
| **Solucionador** | Motor de cálculo del problema de autovalores: **Nativo** (Eigen C++) o **Gestionado** (.NET). Donde el solucionador nativo no está disponible, la elección queda fijada en Gestionado | Nativo |
| **Incluir la componente descanalizada** | Si se suma la [componente descanalizada](#componente-descanalizada) | activado |
| **Dispersión angular** | Convoluciona la curva con la dispersión angular del haz incidente a lo largo del eje de inclinación: **Ninguno** o **Gaussian** con una anchura a media altura en mrad. Se aplica **antes** de la normalización de visualización | Ninguno |

Los factores de forma de ionización están tabulados para $s \le 16\ \text{Å}^{-1}$. La primera línea del [diagnóstico de la base](#diagnóstico-de-la-base) indica la cota superior de $s$ estimada para las reflexiones seleccionadas.

### Canales de ionización

La lista muestra las capas y las series de rayos X característicos de los elementos del cristal actual como `elemento (Z) capa   energía del borde   U = sobretensión`, con una etiqueta entre paréntesis donde hace falta precaución.

- Los canales que **no pueden excitarse** (la energía incidente está por debajo del borde de absorción) o que quedan **fuera del intervalo tabulado de energías incidentes** no pueden marcarse
- Los canales cuya sobretensión $U = E_0/E_\text{edge}$ es inferior a 1,2 llevan una advertencia, porque allí la sección eficaz es menos fiable

### Hipótesis de sitio

Lista de sitios atómicos cuyo rendimiento se calcula por separado, mostrados como `etiqueta elemento (x, y, z) ×multiplicidad Occ ocupación`.

⚠ **En la imagen de trazador, un canal puede emparejarse con cualquier sitio.** Para suponer que un dopante ocupa un sitio anfitrión, empareje el canal de ionización del dopante con la geometría de ese sitio (posición, ADP, ocupación). Los elementos del canal y del sitio no tienen por qué coincidir. Se calculan **todas las combinaciones** de los canales y sitios marcados.

### Simular / Detener

**Simular** inicia el barrido y **Detener** lo aborta. El progreso se muestra en la barra de estado. Si la fila **g** es paralela al haz, el eje de inclinación queda indefinido y no se puede calcular el barrido.

---

## Panel derecho: pestaña Curva

Se dibuja una curva por cada par sitio × canal. La leyenda se lee `etiqueta de sitio / canal`. Si después se cambia el cristal o la tensión de aceleración, se borran las curvas y los diagnósticos.

| Elemento | Descripción |
|----------|-------------|
| **Espesor** | Selecciona el espesor mostrado entre los calculados. Los botones de giro los recorren y un valor tecleado se ajusta al más cercano. Queda deshabilitada cuando solo se ha calculado un espesor |
| **Normalización** | **Media del barrido (ICP)** = dividir por la media de todo el barrido (la magnitud que se usa normalmente en ALCHEMI) / **Máximo = 1** / **Bruto (por electrón)** |
| **Eje X** | Alterna entre **mrad** y **θ_B** (en unidades del ángulo de Bragg de la fila barrida) |
| **Condiciones de Bragg** | Dibuja líneas verticales en $\theta = n\,\theta_B$ |
| **Exportar CSV** | Escribe las curvas brutas de cada orientación, espesor, sitio y canal en un archivo CSV ([abajo](#exportación-csv)) |

⚠ **La normalización es solo una transformación de visualización.** El archivo CSV guarda los valores por electrón incidente ([Magnitud de salida](#output-quantity)). Para obtener el ICP, divida cada curva por su media en todo el barrido. **Máximo = 1 es solo para visualización.**

### Contraste y correlación

Las últimas líneas del cuadro de diagnóstico bajo la curva indican, por serie, el **contraste** $(\max-\min)/\text{mean}$ y el **coeficiente de correlación** $r$ frente a la primera serie. Ambos muestran si los sitios pueden distinguirse a partir de las curvas de barrido: dos series con $r$ próximo a $+1$ dependen de la orientación de forma similar, por lo que es difícil distinguir las contribuciones de ambos sitios solo con esos datos.

### Diagnóstico de la base

Las primeras líneas del cuadro de diagnóstico indican el estado de la base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptitud para ajuste NO evaluada (v1 no certifica ajustes cuantitativos de ocupación)
⚠ Experimental: contrastado solo frente a un código multislice (beta-AlCo [001], 250 keV)
```

- **basis N (solo centro + añadidos por la unión)** : número de reflexiones usadas en el cálculo (las seleccionadas en el centro del barrido más las añadidas por las demás orientaciones)
- **s ≤ … Å⁻¹** : cota superior del argumento $s$ del factor de forma, estimada a partir de las reflexiones seleccionadas
- **expanded-basis** : la diferencia al recalcular los rendimientos en el punto medio y en los dos extremos del barrido con 1,25 veces el número solicitado de haces (la mayor diferencia absoluta dividida por el mayor valor absoluto del rendimiento recalculado). Es una **estimación del error de convergencia**; cuanto menor, mejor. Usa rendimientos sin normalizar, por lo que los cambios en el ICP pueden ser mayores o menores
- **aptitud para ajuste** : siempre indica **NO evaluada**. **La v1 no certifica ajustes cuantitativos de ocupación.** El valor de expanded-basis puede pasar por alto cambios relativos de señales débiles y puede no mostrar diferencia porque la base seleccionada no llegó a ampliarse, así que no sirve para certificar que un resultado es apto
- **Experimental** : cada ejecución lleva esta etiqueta, porque solo β-AlCo se ha comprobado cuantitativamente

En las siguientes situaciones se añaden líneas de advertencia precedidas de ⚠.

- **Tensión de aceleración desde 30 kV hasta menos de 80 kV** : la tabla de factores de forma no garantiza valores de $s$ hasta $16\ \text{Å}^{-1}$. Esto no afecta mientras el $s$ necesario se mantenga dentro del intervalo certificado, y **el cálculo continúa**
- **Truncamiento del factor de forma** : allí donde $F(s)$ más allá del rango certificado se truncó a cero, **se muestra numéricamente la cota de error resultante $|F| \le \varepsilon$**

---

## Exportación CSV {#exportación-csv}

**Exportar CSV** escribe una cabecera con el formato `# key: value` (abreviada abajo) seguida de una tabla con una fila por combinación de orientación, espesor, sitio y canal. La cabecera contiene todas las condiciones necesarias para reproducir el cálculo.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (rendimiento por canalización) / `dechannelled` (componente descanalizada) / `total` son valores por electrón incidente antes de la normalización de visualización. Las columnas `*_conv` solo aparecen cuando la dispersión angular está activada y contienen los valores convolucionados. El separador decimal es siempre un punto.

---

## Alcance y limitaciones conocidas

### Sin una exactitud ±% general: tres cosas que hay que separar

ReciPro **no** ofrece una exactitud general del tipo «ocupaciones de sitio con ±N %». Los errores de ocupación publicados pertenecen a un sistema medido con un procedimiento; no son una medida de la exactitud de ALCHEMI en general ni de este simulador. Al juzgar un resultado, mantenga separadas tres cosas.

- **Precisión** : cuán reproducible es el número cuando se repiten la medición y el análisis. Un residuo de ajuste pequeño, o un coeficiente de correlación próximo a 1, no demuestra por sí solo que el modelo sea correcto.
- **Sesgo del modelo** : el error sistemático debido a los supuestos y aproximaciones del modelo (véase más abajo). No se reduce por acumular más cuentas ni por añadir más puntos de barrido. Incluir más reflexiones reduce solo el error **numérico** de truncamiento, que indica el [diagnóstico de la base](#diagnóstico-de-la-base).
- **Comprobaciones independientes** : la comparación con un cálculo formulado de manera independiente verifica la formulación y la programación; la comparación con el experimento verifica la física. Aquí solo se ha hecho la primera, para un cristal.

### Rango verificado cuantitativamente

Solo se ha verificado **β-AlCo [001] a 250 keV, canales Al-K / Co-K / Co-L**. La tabla muestra la comparación inicial (datos de factores de forma v3) con un cálculo *multislice* con fonones congelados (py_multislice). Cada valor es el residuo cuadrático medio (RMS) del ICP dividido por la variación de pico a pico del ICP de py_multislice (%).

| Canal | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (sitio de Al, columna ligera) | 3,24 | 1,60 | 0,40 | 0,37 | 0,55 |
| Co-K (sitio de Co, columna pesada) | 3,30 | 1,09 | 6,18 | 9,08 | 8,43 |
| Co-L (sitio de Co, columna pesada) | 4,07 | 2,14 | 16,52 | 11,16 | 4,70 |

Los demás sistemas, elementos, capas y tensiones no se han sometido a las mismas comprobaciones cuantitativas. **No se ha realizado ninguna comparación con datos experimentales.**

### Error sistemático conocido: el término descanalizado no tiene correlación de sitio

En la v1, la componente descanalizada no presenta correlación con el sitio. En realidad, se espera que parte de los electrones dispersados térmicamente vuelva a canalizarse **de forma preferente en las columnas pesadas**. Esta es una posible causa de los residuos mayores de Co-K y Co-L a partir de 10 nm en la comparación. Para Co-K a 10, 20 y 30 nm, la fracción de fondo deducida de un ajuste con fondo constante superó en **unos 10–19 puntos porcentuales** la fracción descanalizada calculada. Esta cifra es un diagnóstico; el simulador no la aplica como corrección.

### No incluido en el modelo directo

No se incluye nada de lo siguiente. La convolución con la **Dispersión angular** del cuadro **Cálculo** (dispersión angular del haz incidente por el semiángulo de convergencia o la deriva) no lo compensa.

- **Distribución de espesor** y **flexión** de la muestra
- **Autoabsorción** de rayos X
- **Eficiencia y ángulo sólido del detector**
- **Fondo** (radiación de frenado, líneas solapadas)

### Líneas de baja energía: donde la aproximación local es más débil {#local-approximation}

La matriz de ionización de la v1 es función de un único vector $G = \mathbf{g}_h - \mathbf{g}_g$ (la aproximación de factor de forma local). **Sí** se conserva un alcance de interacción finito, pero no la dependencia separada de las dos transferencias de momento. En general, la ionización de capas internas se deslocaliza más cuanto menor es la pérdida de energía, y el error de esta aproximación tiende a crecer.

ICSC indica que la aproximación es razonable para capas internas fuertemente ligadas cuya emisión característica está **por encima de unos 3–4 keV** (Oxley & Allen 2003, p. 941). Es una guía empírica y dependiente del modelo; la exactitud depende también de la extensión espacial de la capa, la orientación, el espesor y los vectores recíprocos incluidos. Las líneas por debajo se calculan con normalidad (Al-K, 1,49 keV, y Co-L, 0,79 keV, están ambas en la comparación anterior), pero requieren un cuidado especial.

Cuando pueda elegir, comparar líneas de **energía parecida** puede reducir la diferencia en el sesgo de deslocalización. Jones (2002) lo recomienda, y también recomienda una fila sistemática, la geometría que calcula la v1, frente a un eje de zona, que necesita una corrección de deslocalización mayor.

⚠ Las líneas de baja energía sufren además mucho la **autoabsorción de rayos X**. Es una fuente de error **distinta** y no está modelada (véase [Magnitud de salida](#output-quantity)).

### Supuestos del modelo

- **Solo aproximación de trazador** : la superposición lineal de respuestas de sitio solo vale en el límite diluido en que el dopante no perturba el campo de ondas elástico. La VCA a concentración finita no está disponible
- **Aproximación de factor de forma local** : no se usa la MDFF de dos momentos. La aproximación es más débil para capas K de elementos ligeros y bordes de baja energía — véase [arriba](#local-approximation)
- **Tensión de aceleración** : entre **80 y 400 kV** se garantiza todo el intervalo de la tabla de factores de forma hasta $s = 16\ \text{Å}^{-1}$. También se puede calcular desde 30 kV hasta menos de 80 kV

---

## Véase también

- [Simulador de difracción (visión general)](index.md)
- [Simulación CBED](3-cbed-simulation.md)
- [Cálculo dinámico (núcleo común)](../appendix/a3-bloch-wave/calculation.md)
- [Simulación STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, que usa la misma base de datos de ionización
- [Interacción del haz](../3-beam-interaction.md) — datos de secciones eficaces y bordes de absorción
