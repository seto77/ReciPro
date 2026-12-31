# Interacción del haz

La **Interacción del haz** calcula cómo el cristal seleccionado interactúa con un haz incidente de **rayos X, electrones o neutrones**: las reflexiones permitidas y sus factores de estructura, la atenuación y el transporte del haz, los factores de dispersión atómica de cada elemento y (para rayos X) las líneas de fluorescencia características.

![Interacción del haz](../assets/cap-es-auto/FormBeamInteraction.png)

Seleccione el haz incidente en la parte superior de la ventana y lea los resultados en las pestañas **Reflexiones**, **Atenuación & Transporte**, **Factores de dispersión** y **Fluorescencia**. Use las pestañas **Rayos X / Electrones / Neutrones** de las figuras siguientes para ver la ventana con cada haz.

!!! tip "Fundamentos de estado sólido (Apéndice A2)"
    El significado de las magnitudes de cada pestaña y cómo se calculan se explican en **[Apéndice A2. Interacción del haz (fundamentos de estado sólido)](appendix/a2-beam-interaction/index.md)**.

!!! note "Datos de rayos X y la biblioteca xraylib incluida"
    La dispersión anómala $f'/f''$, los saltos en los bordes de absorción, los rendimientos de fluorescencia, $F(q)+S(q)$ y las contribuciones de la fotoabsorción y de las dispersiones de Rayleigh y Compton a la atenuación másica se evalúan con la biblioteca **[xraylib](https://github.com/tschoonj/xraylib)** incluida. Si xraylib no está disponible, ReciPro usa sus tablas internas (atenuación solo por fotoabsorción, solo energías de líneas características). Los valores no disponibles muestran **N/A** o quedan en blanco, y la fila **fuente** de cada tabla indica qué datos se utilizaron.

---

## Atajos de teclado y ratón

Esta ventana no tiene combinaciones de teclas especiales. <kbd>F1</kbd> abre esta página del manual.

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Haz y longitud de onda

![Wave Length Control](../assets/cap-es-auto/FormBeamInteraction.waveLengthControl.png)

- **Rayos X / Electrones / Neutrones** : el tipo de haz incidente.
- Para **Rayos X**, elegir el **Elemento** (material del ánodo) y la línea característica (Kα, etc.) fija automáticamente la longitud de onda de esa línea.
- **Energía** (keV para rayos X y electrones, meV para neutrones) y **Long. de onda** (Å o nm) están vinculadas; al modificar una se actualiza la otra.
- **Unit (Å / nm)** cambia la unidad de longitud usada para los espaciados d y magnitudes similares.
- Al cambiar de haz se restablecen los ajustes usados por última vez con él. Los ajustes iniciales son Cu Kα para rayos X, 200 keV para electrones y 25,3 meV (neutrones térmicos). No se conservan al cerrar ReciPro.

Las pestañas disponibles y su contenido dependen del haz:

| Haz | Reflexiones | Atenuación & Transporte | Factores de dispersión | Fluorescencia |
|------|------|------|------|------|
| **Rayos X** | factores de estructura incl. dispersión anómala | µ/ρ, µ, transmisión + bordes de absorción (frente a energía) | $f(s)$ (Waasmaier–Kirfel o Temari) o $F(q)+S(q)$ | líneas características + barras EDX |
| **Electrones** | factores de estructura electrónicos | σ, MFP, \|dE/ds\|, IMFP, alcance (frente a energía) | Peng / Kirkland / 8-Gaussians / Temari | — (oculta) |
| **Neutrones** | factores de estructura nucleares | longitudes de dispersión y secciones eficaces (sin curva de energía) | longitudes de dispersión (sin dependencia de *s*) | — (oculta) |

---

## Pestaña Reflexiones {#reflections-tab}

Enumera las reflexiones del cristal con el **factor de estructura** y la intensidad de difracción de cada una. Para los rayos X, el factor de estructura incluye los términos de **dispersión anómala** $f'/f''$ a la energía actual. Incluso sin dispersión anómala, las diferencias de fase debidas a las posiciones atómicas pueden dar lugar a una parte imaginaria (`F_inv`) distinta de cero.

=== "X-ray"
    ![Reflexiones — X-ray](../assets/cap-es-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflexiones — electron](../assets/cap-es-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflexiones — neutron](../assets/cap-es-auto/FormBeamInteraction-neutron-reflections.png)

**Opciones**

- **Intensidades de difracción de polvo (óptica Bragg-Brentano)** : calcula la intensidad relativa como una intensidad de difracción de polvo (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, donde $m$ es la multiplicidad, $V$ el volumen de la celda y $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (factor de Lorentz–polarización) para rayos X o $L = 1/(\sin 2\theta\,\sin\theta)$ (solo factor de Lorentz) para electrones y neutrones. Las reflexiones que el haz no puede alcanzar (d < λ/2, 2θ mostrado como ∞) reciben una intensidad de 0. Al activarlo también se activan y se bloquean las dos opciones siguientes. Cuando está desactivado, se muestra $\lvert F\rvert^2$.
- **Ocultar planos equivalentes** (activado por defecto) : agrupa los planos cristalográficamente equivalentes en una sola entrada. La columna **Mult.** solo se muestra mientras está activado.
- **Ocultar planos prohibidos** (activado por defecto) : excluye los planos sistemáticamente ausentes según las reglas de extinción.
- **Corte distancia interplanar >** (por defecto 1 Å) : excluye las reflexiones con un espaciado d menor (la unidad de longitud sigue la selección de **Unit**). El valor mínimo que admite es (a + b + c)/20 de la celda actual.

| Columna | Significado |
|------|------|
| **h, k, l** | índices de Miller |
| **Mult.** | multiplicidad (número de planos equivalentes por simetría) |
| **d (Å)** | espaciado interplanar |
| **q (2π/d)** | módulo del vector de dispersión |
| **2θ (°)** | ángulo de difracción para la longitud de onda seleccionada |
| **F_real** | parte real del factor de estructura |
| **F_inv** | parte imaginaria del factor de estructura |
| **\|F\|** | amplitud del factor de estructura ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | intensidad del factor de estructura ($\lvert F\rvert^2$) |
| **Int. rel. (%)** | intensidad relativa, con la reflexión más intensa fijada en 100 |
| **Condición** | condiciones de reflexión que no cumple la reflexión indicada (solo se muestra cuando *Ocultar planos prohibidos* está desactivado) |
| **i** | el índice de Miller–Bravais redundante $i=-(h+k)$ (solo se muestra cuando **Opciones ▸ Usar índices de Miller-Bravais (hkil)** de la ventana principal está activado y el cristal es hexagonal, o trigonal en ejes hexagonales) |

**Gráfica de picos de difracción.** Bajo la tabla, las mismas reflexiones se dibujan como un patrón de barras, con los picos más intensos etiquetados por su *hkl*.

- El eje horizontal puede ser **2θ** (ángulo de dispersión en grados), **d** (distancia interplanar) o **Q** ($= 4\pi\sin\theta/\lambda$, módulo del vector de dispersión).
- **Log I** conmuta el eje de intensidad entre lineal y logarítmico; la escala logarítmica revela los picos débiles.
- Los campos **Intervalo** establecen el intervalo horizontal y de intensidad representado.

---

## Pestaña Atenuación & Transporte

Hasta qué profundidad penetra el haz en el material y cómo pierde energía. Para las definiciones y las fórmulas, véase el [Apéndice A2. Atenuación y transporte](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Atenuación & Transporte — X-ray](../assets/cap-es-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atenuación & Transporte — electron](../assets/cap-es-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atenuación & Transporte — neutron](../assets/cap-es-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Los botones de opción eligen la magnitud representada frente a la energía del fotón (1–60 keV). La línea vertical marca la energía actual; si está fuera de este intervalo, el título del gráfico lo indica, p. ej. *(0,5 keV actuales fuera de rango)*.

- **µ/ρ** es el coeficiente de atenuación **másico** (cm²/g), mostrado como el **total** y sus componentes **photo**, **Rayleigh** y **Compton**.
- **µ** es el coeficiente de atenuación **lineal** $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). La intensidad transmitida sigue $I = I_0\,e^{-\mu t}$.
- **T %** : la **transmisión** $T = e^{-\mu t}$ en porcentaje para el espesor de muestra **t** fijado en el campo **Espesor t** (µm, por defecto 100 µm); úselo para juzgar un espesor de muestra razonable.

La tabla escalar de la izquierda enumera, a la energía actual: **µ/ρ (total)**, **µ (lineal)**, **Longitud de atenuación** ($1/\mu$), **HVL** (capa hemirreductora, $\ln 2/\mu$), **Transmisión** al espesor *t*, **µ_en/ρ** (coeficiente de absorción de energía másico), **δ** y **β** del índice de refracción complejo ($n = 1-\delta+i\beta$), el ángulo **θc (crítico)** de reflexión externa total y la **SLD de rayos X (Re)** (densidad de longitud de dispersión). La tabla inferior enumera, para cada elemento, las energías de los bordes de absorción **K** y **L3** (columna **Borde**) y sus relaciones de salto (columna **Salto**).

### Electron

Los botones de opción eligen la magnitud representada frente a la energía del haz (1–50 keV; la vista inicial muestra 0–20 keV). Una energía fuera de este intervalo se indica en el título del gráfico, p. ej. *(200 keV actuales fuera de rango)*.

- **Todo (normalizado)** : superpone la sección eficaz elástica, el recorrido libre medio elástico y el poder de frenado, cada uno reescalado a su propio máximo.
- **σ elástica (nm²)** : sección eficaz de dispersión elástica — la probabilidad de que un solo átomo disperse elásticamente el electrón.
- **MFP elástico (nm)** : recorrido libre medio elástico — la distancia media entre sucesos de dispersión elástica.
- **|dE/ds| (keV/nm)** : magnitud del poder de frenado — la energía perdida por nanómetro de recorrido.
- **IMFP (nm)** : recorrido libre medio inelástico — la distancia media entre sucesos de dispersión inelástica.
- **Alcance CSDA (µm)** : la longitud de la trayectoria hasta 0,2 keV en la aproximación de frenado continuo.

La tabla escalar enumera estos valores a la energía actual, junto con la longitud de onda **λ (electrón)**, la energía del plasma **E de plasma** y la energía media de excitación **J**, los valores medios **Z, A** y el **alcance** de Kanaya–Okayama (una estimación de la profundidad de penetración). La tabla por elemento da la fracción atómica de cada elemento y la sección eficaz elástica σ. Las secciones eficaces elásticas usan los datos **NIST Mott** (50 eV–36 keV) y recurren a **screened Rutherford** por encima de 36 keV.

### Neutron

Para los neutrones, esta pestaña solo muestra tablas. La tabla de magnitudes escalares indica la longitud media de dispersión coherente **b̄ (coherente)**, la **SLD coherente**, las secciones eficaces medias de dispersión coherente e incoherente, de absorción y total (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), la sección eficaz macroscópica total **Σ_total** y la longitud de atenuación correspondiente (**Long. de atenuación (1/Σ)**). La sección eficaz de absorción se estima mediante la ley 1/v para la longitud de onda actual. Si la muestra contiene Cd, Sm, Eu o Gd, se le añade un asterisco, ya que la absorción resonante puede restar fiabilidad a esta aproximación. La tabla por elementos muestra **b_coh**, **σ_coh** y la fracción atómica.

---

## Pestaña Factores de dispersión {#scattering-factors-tab}

El factor de dispersión atómica de cada elemento constituyente, representado frente a $s = \sin\theta/\lambda$ (Å⁻¹) en su propio color. Arrastre la **línea vertical del cursor** para leer en la tabla de la izquierda los valores de cada elemento en esa posición.

=== "X-ray"
    ![Factores de dispersión — X-ray](../assets/cap-es-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Factores de dispersión — electron](../assets/cap-es-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Factores de dispersión — neutron](../assets/cap-es-auto/FormBeamInteraction-neutron-scattering.png)

- **Rayos X** ofrece dos modos de **Modelo**: **f(s)**, el factor de dispersión atómica de rayos X convencional (en unidades de electrón), y **F(q)+S(q)**, el factor de forma **coherente** de Rayleigh $F(q)$ junto con la función de dispersión **incoherente** de Compton $S(q)$ (de xraylib). Para **f(s)**, la fuente puede ser **Waasmaier–Kirfel** (predeterminada; átomos neutros Z = 1–98 y algunos iones) o **Temari**. La tabla también enumera la fuente de f(s) (columna **modelo**) y los términos de dispersión anómala **f'(E)** y **f''(E)** a la energía actual.
- **Electrones** ofrece cuatro fuentes: **Peng**, **Kirkland**, **8-Gaussians** y **Temari**. La tabla muestra $f_e(s)$ (nm) y qué **modelo** lo produjo. Solo **Peng** tiene parámetros para iones. Para las diferencias entre los modelos, véase el [Apéndice A2. Factores de dispersión atómica](appendix/a2-beam-interaction/scattering-factor.md).
- Las longitudes de dispersión de **Neutrones** no dependen de $s$, por lo que no se dibuja ninguna curva; la tabla enumera, para cada elemento, la longitud de dispersión coherente **b_coh** y sus secciones eficaces coherente / incoherente.
- **Temari** es una tabla calculada con un campo autoconsistente de Dirac completo (Temari dataset-factors v2.0.0, CC-BY-4.0). Cubre **solo átomos neutros Z = 1–86**.
- Cuando la fuente elegida no tiene datos de un elemento o ion, se omite la curva y la celda de la tabla queda en blanco.
- **Desplazamiento (B)** multiplica cada factor por la amortiguación térmica $e^{-B s^2}$ usando el parámetro de desplazamiento isótropo de cada átomo.

---

## Pestaña Fluorescencia {#fluorescence-tab}

La emisión de **fluorescencia** característica de la muestra (solo para el haz de rayos X).

![Fluorescencia (X-ray)](../assets/cap-es-auto/FormBeamInteraction-xray-fluorescence.png)

La gráfica **Líneas de emisión EDX (lista de referencia; sin considerar la excitación)** dibuja las líneas características (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) de cada elemento como barras a sus energías de fotón, con una altura proporcional al producto de la fracción atómica, la relación de ramificación de la transición radiativa y el rendimiento de fluorescencia. No se modelan la sección eficaz de excitación ni la eficiencia del detector, así que la «línea más intensa» no tiene por qué ser la más intensa en un espectro medido.

La tabla inferior enumera, por línea, el elemento, el nombre de la línea, la energía **E keV**, la intensidad relativa **I rel.** (la proporción de esta línea entre las transiciones radiativas que llenan una vacante de su capa, en %) y el rendimiento de fluorescencia **ω**. La tabla escalar indica el rendimiento de la capa K **ω_K** de cada elemento, la **línea más intensa (excit. ignorada)** y la **fuente** de los valores: *xraylib (E, I, ω)* cuando todos proceden de xraylib, o *internal (E only)* cuando las energías de las líneas proceden de la tabla interna.

---

## Copiar al portapapeles

En la pestaña **Reflexiones**, pulse **Copiar**. En las demás pestañas, haga clic con el botón derecho en la tabla y elija **Copiar tabla**. La tabla se copia como texto que se puede pegar en una hoja de cálculo.

---

## Véase también

- [Base de datos de cristales](1-crystal-database.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Apéndice A2. Interacción del haz (fundamentos de estado sólido)](appendix/a2-beam-interaction/index.md)
