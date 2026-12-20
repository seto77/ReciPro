# Simulación ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **qué sitio ocupa un dopante** midiendo los rendimientos de rayos X característicos mientras el cristal se inclina a lo largo de una fila sistemática, y leyendo la dependencia con la orientación. El simulador ALCHEMI de ReciPro calcula hacia adelante la **curva de inclinación (rendimiento de ionización frente a orientación)** a partir de una estructura cristalina y un conjunto de hipótesis de sitio.

> **Función en versión preliminar.** La v1 solo realiza **cálculo directo unidimensional**. El ajuste a datos experimentales y el mapa 2D (2D-HARECXS) no están implementados (esas pestañas están ocultas). **Hasta donde saben los autores, no existe ningún otro simulador directo de ALCHEMI disponible públicamente.** Lea [Alcance y limitaciones conocidas](#alcance-y-limitaciones-conocidas) antes de usar los resultados cuantitativamente.

Se abre desde el menú **Opciones** del [Simulador de difracción](index.md) → **Simulador ALCHEMI...**

Condiciones de la GUI: Fuente de ondas = Electrones (el cristal, la tensión de aceleración y la orientación se toman del simulador de difracción principal). Con otra fuente la ventana se abre igualmente, pero la lectura de θ_B y **Simular** solo muestran el aviso *ALCHEMI es solo para electrones. Ajuste la fuente del simulador de difracción a Electrón.* <!-- 261105Cl 監査: FormALCHEMI.cs NotElectronNotice (6ae7a85) -->

![Simulador ALCHEMI](../../assets/cap-es-auto/FormALCHEMI.png)

La ventana tiene **los ajustes a la izquierda** (barrido, espesor, cálculo, canales de ionización, hipótesis de sitio) y **el resultado a la derecha** (pestaña Curva).

---

## Qué se calcula

Para cada dirección de incidencia, ReciPro calcula el campo de ondas dentro del cristal mediante el método de ondas de Bloch. Para cada par de sitio y canal de ionización, integra analíticamente el rendimiento de ionización por electrón incidente hasta el espesor $t$. El rendimiento es la suma de dos componentes.

- El **rendimiento por canalización** se debe a la ionización que produce el campo de Bloch coherente en los átomos de cada sitio. El cálculo utiliza las secciones eficaces totales de ionización del modelo **Bote–Salvat**, los factores de forma de ionización normalizados de las tablas DHFS generadas por **Temari** (las mismas que en [STEM-EDX](../9-hrtem-stem-simulator/2-stem-simulation.md)) y los factores de Debye-Waller, que admiten desplazamientos atómicos anisótropos. Esto corresponde a la **aproximación de factor de forma local** de ICSC (Oxley & Allen 2003).
- La **componente descanalizada** procede de los electrones que la absorción térmica difusa extrae del campo coherente. Estos electrones continúan en direcciones aleatorias y producen ionización al recorrer el espesor restante.

Las fórmulas y las definiciones de los símbolos se encuentran en [A3.6. Cálculo de ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

### Componente descanalizada

Al desmarcar **Incluir la componente descanalizada** en **Cálculo** se elimina este término. Según el espesor, su contribución al rendimiento total, expresada en porcentaje, puede alcanzar varias decenas. Omitirlo puede exagerar el contraste entre sitios tras la normalización.

### Magnitud de salida {#output-quantity}

Para un canal de capa, la magnitud primaria es el **número de vacantes de capa interna generadas por electrón incidente**; no se aplica la conversión a fotones de rayos X (rendimiento de fluorescencia y ramificación de líneas). Para una serie de líneas de rayos X (Kα, Kβ, Lα, Lβ, Mα), que aparece tras las capas en **Canales de ionización** y está desmarcada de forma predeterminada, es el **número de fotones de rayos X generados por electrón incidente** (en todas las direcciones): se aplican los rendimientos de fluorescencia, las cascadas Coster–Kronig y radiativas y la ramificación de líneas de xraylib 4.2.1, y no se incluye la cascada Auger. **En NINGUNO de los dos casos se aplican la autoabsorción de rayos X en la muestra ni la eficiencia y el ángulo sólido del detector.**

⚠ **Ni las vacantes ni los fotones generados son cuentas.** Entre las vacantes y una intensidad EDX medida quedan tres etapas más — atómica, de la muestra e instrumental. ReciPro no realiza ninguna de ellas para un canal de capa, y para una serie de líneas solo la etapa 1 (sin la cascada Auger).

1. **vacante → fotón** : rendimiento de fluorescencia y ramificación de líneas de la capa
2. **fotón → fotón que sale de la muestra** : autoabsorción de rayos X, que depende de la **profundidad a la que se creó el fotón** y del ángulo de salida
3. **fotón → cuenta** : eficiencia del detector, ángulo sólido y el procesado del espectro

La etapa 2 en particular no se recupera después multiplicando la curva terminada por un único factor de absorción: habría que resolver antes el rendimiento en profundidad. Comparar estas curvas con intensidades medidas, factores k o composiciones exige por tanto realizar fuera de ReciPro las etapas que ReciPro no realiza: las tres para un canal de capa y, para una serie de líneas, las etapas 2 y 3 y la cascada Auger de la etapa 1.

La normalización ICP divide cada curva por su media a lo largo del barrido. Los efectos de las etapas 1 y 3 y de la absorción se cancelan si actúan como **factores multiplicativos independientes de la orientación**, incluso para líneas de energías muy distintas. Los fondos aditivos y los picos solapados pueden persistir. **En general, la autoabsorción tampoco se cancela**. La canalización modifica la distribución en profundidad de las vacantes, por lo que la fracción absorbida varía durante el barrido. Elegir líneas de energía similar ayuda a reducir este efecto residual.

---

## Panel izquierdo: ajustes

### Barrido de inclinación

| Elemento | Descripción | Predeterminado |
|----------|-------------|----------------|
| **Fila g = ( h k l )** | Fila sistemática a barrer, dada como los índices de reflexión $(h\,k\,l)$ de su vector de la red recíproca $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$, no como una dirección $[u\,v\,w]$. El eje de inclinación se toma perpendicular tanto al haz como a este $\mathbf{g}$, de modo que el barrido recorre esta fila a través de sus condiciones de Bragg | (1 0 0) |
| **Rango  ±** | Semianchura del barrido de inclinación (mrad). Los avisos se refieren a la anchura total. Si supera los 10 mrad, compruebe la convergencia con la base ampliada. Por encima de 30 mrad, la v1 ya no garantiza una base fija durante el barrido. El valor predeterminado de ±8 mrad ya supera el primer umbral | 8 mrad |
| **Puntos** | Número de puntos del barrido (3–1001) | 101 |

La línea inferior muestra el ángulo de Bragg $\theta_B$ de la fila seleccionada, la semianchura del barrido en unidades de $\theta_B$ y el paso de inclinación. Así puede comprobar el alcance del barrido antes de iniciarlo.

⚠ **El valor por defecto de ±8 mrad es un punto de partida cómodo, no un óptimo de la literatura.** La revisión de Jones (2002) no prescribe ninguna anchura numérica de barrido en mrad, y los límites superiores citados en la tabla anterior son límites del cálculo numérico de la v1, no recomendaciones. Juzgue la amplitud en unidades de $\theta_B$ (es lo que indica la línea bajo la tabla) y elíjala de modo que los rasgos dinámicos que quiere comparar queden dentro del barrido.

⚠ Cuando Jones indica que, en la condición óptima de fila sistemática, la iluminación se puede abrir hasta **aproximadamente el ángulo de Bragg**, se refiere al **semiángulo de convergencia del cono incidente**. El campo **Dispersión angular** de **Cálculo** pide la anchura total a media altura de una gaussiana. **No** es una recomendación sobre la semianchura del barrido de inclinación. Son magnitudes distintas.

### Espesor

Indique inicio, fin y paso (nm). **Todos los espesores se calculan juntos en una sola ejecución**, y el resultado se conmuta con la casilla **Espesor** bajo la curva (los botones de giro recorren los espesores calculados; un valor tecleado se ajusta al más cercano). Si el inicio y el fin dan un único espesor no hay nada que conmutar y la casilla queda deshabilitada.

El contraste de sitio cambia mucho —e incluso puede invertir su signo— entre muestras delgadas y gruesas, así que compruebe varios espesores antes de sacar conclusiones. Por eso el selector de espesor está justo debajo de la curva.

### Cálculo

| Elemento | Descripción | Predeterminado |
|----------|-------------|----------------|
| **Ondas difr. máx.** | Número solicitado de haces difractados por orientación (1–1600). Los empates en el umbral pueden aumentar el número real. El cálculo usa la unión de las reflexiones seleccionadas a lo largo del barrido | 120 |
| **Solucionador** | Motor de cálculo del problema de autovalores: **Nativo** (Eigen C++) o **Gestionado** (.NET). Donde el solucionador nativo no está disponible, la elección queda fijada en Gestionado | Nativo |
| **Incluir la componente descanalizada** | Si se suma la componente descanalizada ($Y_\text{dech}$ en [A3.6](../appendix/a3-bloch-wave/alchemi.md)) | activado |
| **Dispersión angular** | Convoluciona la curva con la dispersión angular del haz incidente: **Ninguno** o **Gaussian** con una anchura a media altura en mrad. Es un posprocesado sobre el eje de orientaciones, aplicado **antes** de la normalización de visualización | Ninguno |

El límite de entrada de 1600 haces se eligió teniendo en cuenta el intervalo tabulado del factor de forma de ionización, $s \le 16\ \text{Å}^{-1}$. En una prueba con β-AlCo, al solicitar 1600 haces se obtuvo una cota superior de unos 10,5 Å⁻¹. En otras condiciones se puede superar el intervalo tabulado. La primera línea del [diagnóstico de la base](#diagnóstico-de-la-base), bajo la gráfica, indica la cota superior estimada para la base seleccionada.

### Canales de ionización

La lista muestra las capas y las series de rayos X característicos disponibles para los elementos del cristal actual. Cada fila se lee `elemento (Z) capa   energía del borde   U = sobretensión`, con una etiqueta entre paréntesis donde hace falta precaución.

- Los canales que **no pueden excitarse** (la energía incidente está por debajo del borde de absorción) o que quedan **fuera del intervalo tabulado de energías incidentes** se listan con el motivo y no pueden marcarse
- Los canales cuya sobretensión $U = E_0/E_\text{edge}$ es inferior a 1,2 llevan una advertencia, porque allí la sección eficaz es menos fiable

### Hipótesis de sitio

Lista de sitios atómicos cuyo rendimiento se calcula por separado, mostrados como `etiqueta elemento (x, y, z) ×multiplicidad Occ ocupación`.

⚠ **En la imagen de trazador, un canal puede emparejarse con cualquier sitio.** Emparejar el canal de ionización de un dopante con la geometría de un sitio anfitrión (posición, ADP, ocupación) es el uso previsto; restringir el emparejamiento a elementos coincidentes sería un error. Se calculan **todas las combinaciones** de los canales y sitios marcados.

### Simular / Detener

**Simular** inicia el barrido. El progreso se muestra en la barra de estado en cinco etapas (resolviendo datos de ionización → construyendo la base unión → construyendo las matrices de ionización → resolviendo orientaciones → verificando la base ampliada), y **Detener** aborta en cualquier momento. Si la fila **g** es paralela al haz, el barrido no puede inclinarla a través de sus condiciones de Bragg; **Simular** solo indica entonces este motivo en la barra de estado. <!-- 261105Cl 監査: FormALCHEMI.cs BuildRequest (732813e) -->

---

## Panel derecho: pestaña Curva

Al terminar el cálculo se dibuja una curva por cada par sitio × canal. La leyenda se lee `etiqueta de sitio / canal`. Si después se cambia el cristal o la tensión de aceleración (también con la ventana cerrada), se borran las curvas, los diagnósticos y la elección de espesor, y la línea de estado indica el motivo. <!-- 261106Cl 作者の決定 ALCHEMI -->

| Elemento | Descripción |
|----------|-------------|
| **Espesor** | Selecciona el espesor mostrado; los botones de giro recorren los espesores calculados y un valor tecleado se ajusta al más cercano (no se recalcula nada) |
| **Normalización** | **Media del barrido (ICP)** = dividir por la media de todo el barrido (la magnitud que se usa normalmente en ALCHEMI) / **Máximo = 1** / **Bruto (por electrón)** |
| **Eje X** | Alterna entre **mrad** y **θ_B** (en unidades del ángulo de Bragg de la fila barrida) |
| **Condiciones de Bragg** | Dibuja líneas verticales en $\theta = n\,\theta_B$ |
| **Exportar CSV** | Escribe las curvas brutas de cada orientación, espesor, sitio y canal en un archivo CSV ([abajo](#exportación-csv)) |

⚠ **La normalización es solo una transformación de visualización.** La magnitud almacenada son las vacantes generadas por electrón incidente para un canal de capa y los fotones de rayos X generados por electrón incidente para una serie de líneas, y **Máximo = 1 es solo para visualización**: no debe usarse como referencia ICP.

### Contraste y correlación

Las últimas líneas del cuadro de diagnóstico de solo lectura bajo la curva (desplácese para ver el resto; el texto se puede seleccionar y copiar) indican, por serie, el **contraste** $(\max-\min)/\text{mean}$ y el **coeficiente de correlación** $r$ frente a la primera serie. El resumen ayuda a identificar los sitios que contribuyen a la señal. Dos series con $r$ próximo a $+1$ dependen de la orientación de forma similar, por lo que puede ser difícil distinguir las contribuciones de ambos sitios solo con esos datos.

### Diagnóstico de la base

Las primeras líneas del cuadro de diagnóstico indican el estado de la base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptitud para ajuste NO evaluada (v1 no certifica ajustes cuantitativos de ocupación)
⚠ Experimental: contrastado solo frente a un código multislice (beta-AlCo [001], 250 keV)
```

- **basis N (solo centro + añadidos por la unión)** : tamaño de la unión verdadera de reflexiones sobre todas las orientaciones del barrido
- **s ≤ … Å⁻¹** : cota superior del argumento $s$ del factor de forma, estimada a partir de la longitud del vector más largo de la red recíproca incluido en la base
- **expanded-basis** : se multiplica por 1,25 el número solicitado de haces por orientación y se vuelve a formar la unión de las reflexiones. Se recalculan los rendimientos en el punto medio y en los dos extremos del barrido. Se divide la mayor diferencia absoluta por el mayor valor absoluto del rendimiento recalculado entre todas las comparaciones. Este cociente sirve como **estimación del error de convergencia**
- **aptitud para ajuste** : la v1 siempre indica **NO evaluada**. El diagnóstico tiene tres limitaciones. El denominador es el mayor valor absoluto
  del rendimiento recalculado entre todas las comparaciones, se usan rendimientos sin normalizar y la diferencia puede ser nula si la base
  seleccionada no llega a ampliarse. Por ello, certificar la aptitud de un resultado podría dar una falsa sensación de seguridad
- **Experimental** : cada ejecución lleva esta etiqueta junto con el rango verificado, porque solo β-AlCo se ha comprobado cuantitativamente

⚠ **La v1 no certifica ajustes cuantitativos de ocupación.** Se muestra el valor bruto del diagnóstico. Cuanto menor sea, mejor, pero solo debe tomarse como orientación. El diagnóstico usa **rendimientos sin normalizar**. Tras dividir por la media del barrido, los cambios en el ICP pueden ser mayores o menores.

En las siguientes situaciones se añaden más advertencias como líneas independientes (cada una precedida de ⚠) en el cuadro de diagnóstico.

- **Tensión de aceleración desde 30 kV hasta menos de 80 kV** : en este intervalo, la tabla de factores de forma no garantiza valores de $s$ hasta $16\ \text{Å}^{-1}$. Esta limitación no afecta al cálculo si el $s$ que requiere la base se mantiene dentro del intervalo certificado. Se muestra un **aviso** y el cálculo continúa
- **Truncamiento del factor de forma** : allí donde $F(s)$ más allá del rango certificado se truncó a cero, **se muestra numéricamente la cota de error resultante $|F| \le \varepsilon$**. Nada se extrapola en silencio

---

## Exportación CSV {#exportación-csv}

**Exportar CSV** escribe una tabla en formato largo precedida por una cabecera con el formato `# key: value` (abreviada abajo). La cabecera está pensada para que el propio archivo indique las condiciones necesarias para reproducirlo; `scan_origin_rotation_matrix` registra la orientación del cristal en el origen del barrido (inclinación 0) como una matriz de rotación por filas. <!-- 261105Cl 監査: FormALCHEMI.cs buttonExport_Click の Key("scan_origin_rotation_matrix", ...) -->

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# model: LocalFormFactor (local form-factor approximation; NOT the two-momentum MDFF)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# cell_nm: a 0.808000 b 0.808000 c 0.808000 alpha 90.0000 beta 90.0000 gamma 90.0000 deg
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# processing_order: forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)
# basis: 202 beams (120 centre-only + 82 added by the union), hash 1F3A...
# expanded_basis_max_rel_diff: 9.500e-004
# fit_eligibility: NotEvaluated (v1 does not certify quantitative occupancy fits; raw diagnostic AcceptedForFit=True at tolerance 3e-3)
# occupancy_coupling: Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented
# verification: Experimental. Quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L). ...
# not_modelled: X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, background, specimen thickness distribution, specimen bending
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# site[AlM]: atom indices 0, occupancy from the crystal
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` / `dechannelled` / `total` se guardan por separado, de modo que **la contribución de la componente descanalizada puede evaluarse a posteriori**. Las columnas `*_conv` solo aparecen cuando la dispersión angular está activada y contienen las curvas convolucionadas: el archivo lleva así tanto el resultado bruto reproducible como el que se compara con un experimento. Los valores son brutos (por electrón incidente) y no pasan por la normalización de visualización; el separador decimal es siempre un punto.

---

## Alcance y limitaciones conocidas

«Se puede calcular» y «está verificado cuantitativamente» son cosas distintas. Esta sección indica lo segundo.

### Sin una exactitud ±% general: tres cosas que hay que separar

ReciPro **no** ofrece deliberadamente una exactitud general del tipo «ocupaciones de sitio con ±N %». La revisión de Jones (2002) tampoco recoge ningún error de ocupación universal, y las cifras publicadas de ese tipo pertenecen a un sistema medido con un procedimiento: no son una propiedad del método y menos aún de este simulador.

Al juzgar un resultado, mantenga separadas tres cosas distintas.

**Precisión** : cuán reproducible es el número — estadística de recuento, la barra de error que devuelve una regresión, la dispersión entre repeticiones. Un residuo de ajuste pequeño, o un coeficiente de correlación próximo a 1, no demuestra por sí solo que el modelo sea correcto. En el caso que discute Jones, añadir una constante libre al ajuste mejoró su precisión sin demostrar una mejor exactitud.

**Sesgo del modelo** : el error sistemático del propio cálculo directo — la falta de correlación de sitio del término descanalizado, la aproximación de factor de forma local, la ausencia de distribución de espesor y de curvatura (todo ello más abajo). La física que falta no se reduce por acumular más cuentas ni por añadir más puntos de barrido. (Ampliar la base es otra cosa: eso reduce el error **numérico** de truncamiento, que el [diagnóstico de la base](#diagnóstico-de-la-base) informa por separado.)

**Comprobaciones independientes** : acuerdo con algo que no comparte los mismos supuestos, y hay dos niveles. La comparación con una **implementación** formulada de manera independiente (código contra código) verifica la formulación y la programación; eso es lo que se ha hecho aquí, para un sistema. La comparación con el **experimento**, que es la que contrasta la física con la realidad, no se ha hecho.

### Rango verificado cuantitativamente

Solo se ha verificado **β-AlCo [001] a 250 keV, canales Al-K / Co-K / Co-L**. En la comparación inicial se usaron los datos de factores de forma v3 y un cálculo *multislice* independiente con fonones congelados (py_multislice). Los valores siguientes corresponden, por orden, a 2, 4, 10, 20 y 30 nm. Cada valor es el residuo cuadrático medio (RMS) dividido por la variación de pico a pico del ICP de py_multislice.

- **Sitio de Al (columna ligera)** : Al-K, 3,24, 1,60, 0,40, 0,37 y 0,55 %
- **Sitio de Co (columna pesada)** : Co-K, 3,30, 1,09, 6,18, 9,08 y 8,43 %. Co-L, 4,07, 2,14, 16,52, 11,16 y 4,70 %

Los demás sistemas, elementos, capas y tensiones admitidos no se han sometido a las mismas comprobaciones cuantitativas.

**No se ha realizado ninguna comparación con datos experimentales.** La comparación anterior es entre códigos, en el intervalo $t$ = 2–30 nm. El valor de 10–19 puntos citado en la sección siguiente es un *diagnóstico* para aislar la causa de la discrepancia: no es una corrección que aplique el simulador, y la concordancia obtenida tras aplicarla no se reivindica como verificación.

### Error sistemático conocido: el término descanalizado no tiene correlación de sitio

En la v1, el rendimiento de la componente descanalizada depende del flujo coherente perdido en cada orientación, pero no presenta correlación con el sitio. Puede reducir la modulación del ICP. Una posible explicación de la discrepancia es que parte de los electrones dispersados térmicamente vuelva a canalizarse de forma preferente en las columnas pesadas. Para Co-K a 10, 20 y 30 nm, la fracción efectiva de fondo deducida de un ajuste con fondo constante superó en **unos 10–19 puntos porcentuales** la fracción descanalizada calculada.

→ **En esta comparación, tanto en Co-K como en Co-L, los residuos relativos a 10, 20 y 30 nm fueron mayores que a 2 y 4 nm. En Al-K, el residuo relativo fue inferior al 0,6 % a 10, 20 y 30 nm.** El modelo de reinyección con correlación de sitio se aplaza a la v1.1 o posterior.

### No incluido en el modelo directo

**Una convolución con el ensanchamiento angular por sí sola no reproducirá un experimento.** No se incluye nada de lo siguiente.

- **Distribución de espesor** y **flexión** de la muestra
- **Autoabsorción** de rayos X
- **Eficiencia y ángulo sólido del detector**
- **Fondo** (radiación de frenado, líneas solapadas)

La **dispersión angular del haz incidente** (semiángulo de convergencia, deriva) *sí* está modelada —véase **Dispersión angular** en el cuadro Cálculo—, pero convolucionar con ella no sustituye a ninguno de los puntos anteriores.

### Líneas de baja energía: donde la aproximación local es más débil {#local-approximation}

La matriz de ionización de la v1 es función de un único vector $G = \mathbf{g}_h - \mathbf{g}_g$ (la aproximación de factor de forma local). ICSC indica que esto es razonable para capas internas fuertemente ligadas cuya emisión característica está **por encima de unos 3–4 keV** (Oxley & Allen 2003, p. 941).

⚠ **Esa cifra es una guía empírica y dependiente del modelo, no un corte estricto, y ReciPro no la usa para rechazar nada.** Las líneas por debajo se calculan con normalidad, y a menudo son las de interés: Al-K está en 1,49 keV y Co-L en 0,79 keV, y ambas pertenecen al conjunto β-AlCo empleado en la comparación entre códigos de más arriba.

Lo que marca esa cifra es dónde la reducción a un **único** vector $G$ empieza a resultar insuficiente. En general, cuanto menor es la pérdida de energía, mayor es la deslocalización espacial de la ionización de capas internas por el haz de electrones. $F_c(|G|/2)$ depende del momento, así que **sí** se conserva un alcance de interacción finito. Lo que se pierde es la dependencia separada de las dos transferencias de momento, es decir, la estructura no local de la MDFF completa. Al crecer la deslocalización, es esa estructura omitida la que empieza a importar.

La energía de la línea por sí sola no puede certificar un resultado: influyen la extensión espacial de la capa, la orientación, el espesor y los vectores recíprocos que la base realmente requiere. Trate 3–4 keV como una señal para mirar con más cuidado, no como una marca de aprobado. Cuando pueda elegir, comparar líneas de **energía parecida** tiende a hacer más comparable el sesgo de deslocalización de ambas; Jones (2002) recomienda exactamente eso como primer paso práctico, y como segundo, preferir una fila sistemática a un eje de zona, que es la geometría que calcula la v1 (un eje de zona canaliza con más fuerza, pero necesita una corrección de deslocalización mayor).

⚠ Las energías de emisión bajas son además las más afectadas por la **autoabsorción de rayos X**, aunque cuánto depende de la composición de la muestra y de sus bordes de absorción, del recorrido y del ángulo de salida, no solo de la energía emitida. Es una fuente de error **distinta**, no modelada en absoluto (véase [Magnitud de salida](#output-quantity) más arriba), y distorsiona la comparación con un experimento con independencia de lo que haga la aproximación local.

### Supuestos del modelo

- **Solo aproximación de trazador** : la superposición lineal de respuestas de sitio solo vale en el límite diluido en que el dopante no perturba el campo de ondas elástico. La VCA a concentración finita queda fuera del alcance de la v1
- **Aproximación de factor de forma local** : la matriz de ionización $\mu$ ([A3.6](../appendix/a3-bloch-wave/alchemi.md)) es función únicamente de $G = \mathbf{g}_h - \mathbf{g}_g$, no la MDFF de dos momentos (Modelo A de OAR 1999). La aproximación es más débil para capas K de elementos ligeros y bordes de baja energía — véase [arriba](#local-approximation)
- **Vacantes para los canales de capa, fotones de rayos X generados para las series de líneas** : el rendimiento de fluorescencia y la ramificación de líneas se aplican solo a las series de líneas, sin la cascada Auger
- **El intervalo admitido de tensiones de aceleración es de 30–400 kV.** Entre 80 y 400 kV se garantiza todo el intervalo hasta $s = 16\ \text{Å}^{-1}$. Para las tensiones admitidas por debajo de 80 kV, el intervalo certificado de $s$ puede ser menor

---

## Véase también

- [Simulador de difracción (visión general)](index.md)
- [Simulación CBED](3-cbed-simulation.md)
- [Cálculo dinámico (núcleo común)](../appendix/a3-bloch-wave/calculation.md)
- [Simulación STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, que usa la misma base de datos de ionización
- [Interacción del haz](../3-beam-interaction.md) — datos de secciones eficaces y bordes de absorción
