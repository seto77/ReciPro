# Simulación CBED

La **simulación CBED (Convergent-Beam Electron Diffraction)** calcula y muestra patrones de difracción con haz convergente mediante el método de ondas de Bloch (Bethe). Los patrones CBED muestran discos de difracción en lugar de puntos y contienen abundante información sobre la simetría, el espesor y la estructura del cristal.

> Esta ventana de ajustes se abre cuando selecciona **Óptica** = **Convergencia (electrones)** en el [Simulador de difracción](index.md). Al cerrarla con su botón ×, **Óptica** vuelve a **Haz paralelo**. Los discos calculados pueden guardarse o copiarse con **Archivo > Guardar discos CBED** / **Copiar discos CBED** de la ventana principal.

Condiciones de la GUI: Fuente de ondas = Electrones · Óptica = Convergencia (electrones) · Cálculo de intensidad = Teoría dinámica (automático)

![Simulación CBED](../../assets/cap-es-auto/FormDiffractionSimulatorCBED.png)

---

## Parámetros de entrada

![Parámetros de entrada](../../assets/cap-es-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Mientras esta ventana está abierta, los paneles **Ajustes de ondas de Bloch** y **Apariencia** de la ventana principal quedan desactivados; el número de ondas y los espesores se toman de aquí.

| Parámetro | Descripción | Predeterminado / Típico |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: patrón estándar en el que cada disco corresponde a una reflexión, con el disco transmitido (000) en el centro. **LACBED** (Large-Angle CBED): LACBED de campo claro que muestra solo el disco transmitido (000). Los discos vecinos no se suman, de modo que puede usarse un semiángulo mayor que los ángulos de Bragg (el modo no cambia por sí mismo el semiángulo). Útil para observar las líneas HOLZ (higher-order Laue zone) y la simetría | CBED |
| **Semiáng. conv. α (mrad)** | Semiángulo del cono del haz convergente (0–2000 mrad). Determina el tamaño de cada disco de difracción (su diámetro angular es $2\alpha$; su diámetro en el espacio recíproco es $2\sin\alpha/\lambda$) | por defecto 6 mrad; típicamente 5–30 mrad |
| **Resolución del disco (mrad/px)** | Paso angular dentro de cada disco. El disco se muestrea en una rejilla $N\times N$ con $N = \lceil 2\alpha / \text{resolución} \rceil$ ($N \ge 2$), y cada punto situado dentro del círculo (dirección del haz incidente) requiere un cálculo de ondas de Bloch. Su número se muestra como **Píxeles totales**. Reducir el paso a la mitad multiplica el tiempo aproximadamente por cuatro | por defecto 0.1 mrad/px |
| **Ondas difractadas** | Número solicitado de haces que se incluyen en el cálculo de ondas de Bloch para cada dirección del haz incidente (1–2048). Aumentar el número de haces puede mejorar la precisión, pero el coste del problema de valores propios crece como $O(N^3)$ | por defecto 64; típicamente 100–500 |
| **Corrección de haces débiles** | Incluye el efecto de los haces difractados débiles que el cálculo convencional descarta y de las reflexiones HOLZ hasta 60 nm⁻¹ (para investigación). **Ondas difractadas** pasa a ser el número base de haces (300 por defecto). Para Si a 100 y 200 kV, el error máximo de las intensidades de los discos (intensidad incidente = 1) bajó de 0,05–0,15 con 64 haces convencionales a unos 0,0003, con un tiempo de 4,5 a unas 40 veces mayor. Con absorción no local o si la memoria no basta, se usa el cálculo convencional y se indica en la barra de estado | desactivado |
| **Espesor desde / hasta / con paso de** | Valores inicial, final y de paso del espesor de la muestra (nm, cada uno 1–1000). Varios espesores se calculan conjuntamente | por defecto de 20 a 200 nm, paso 20 nm |
| **Solver** | Motor de cálculo: **Auto**, **Eigenproblem** (diagonalización) o **Matrix exponential**. **Auto** usa el método de la exponencial de matrices cuando la biblioteca nativa está disponible y, en caso contrario, el problema de valores propios. También recurre al problema de valores propios cuando los espesores no son equiespaciados. **Eigenproblem** y **Matrix exponential** se ocultan cuando la biblioteca nativa no está disponible | Auto |
| **Hilos** | Número de hilos paralelos (1–128). Desactivado con **Auto**; al seleccionar un solver se fija en el número de procesadores lógicos | — |
| **Dibujar círculos guía** | Cuando está marcado, dibuja sobre el patrón principal círculos amarillos que indican el borde de cada disco de difracción (en LACBED, un círculo para 000 y cruces para las demás reflexiones) | activado |

---

## Simular / Detener

- **Simular** : inicia la simulación CBED con los parámetros de entrada actuales.
- **Detener** : cancela el cálculo en curso. El resultado del último cálculo completado sigue mostrándose (también cuando un cálculo falla).

---

## Parámetros de salida

![Parámetros de salida](../../assets/cap-es-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Una vez completado el cálculo, los parámetros de salida quedan disponibles. Todos ellos cambian únicamente la visualización sin recalcular.

| Parámetro | Descripción |
|-----------|-------------|
| **Espesor** | Selecciona, mediante un control deslizante, el espesor de la muestra que se va a mostrar entre los espesores del último cálculo completado. Cambiar las casillas de espesor de entrada no tiene efecto hasta que se vuelve a calcular |
| **Ajustar brillo** | **para todos los discos**: una única escala de brillo, normalizada al máximo de todos los discos. **para discos individuales**: cada disco se normaliza a su propio máximo (γ se pone a 0 y se desactiva) |
| **Brillo (Max / Min)** | Límites superior e inferior de la intensidad mostrada, como fracciones del máximo (la posición del deslizador se aplica a la cuarta potencia). Ajústelos cuando desee resaltar características débiles |
| **Gamma (realzar discos externos)** | Multiplica cada píxel por $\exp(\gamma\,r)$, donde $r$ es su distancia al centro del patrón, para hacer más visibles los oscuros discos exteriores de gran ángulo en relación con el disco transmitido central. Solo activo con **para todos los discos** |
| **Gradiente** | Selecciona la gradación de intensidad entre **Positive** / **Negative** (blanco y negro invertido) |
| **Color** | Mapa de colores usado para la visualización: **Gray**, **Cold-warm**, **Spectrum** o **Fire** |

---

## Fundamento físico

En CBED, el haz convergente se trata como muchas ondas planas con diferentes direcciones. Para cada dirección, las intensidades de difracción se calculan con el método de ondas de Bloch y se colocan en la posición correspondiente de los discos. Las líneas HOLZ (higher-order Laue zone) aparecen como finas líneas oscuras/claras dentro de los discos. Cuando el haz incide a lo largo de un eje de zona, son sensibles a la periodicidad del cristal en la dirección del haz incidente y resultan útiles para el análisis estructural tridimensional.

Donde los discos se superponen, sus intensidades se suman de forma incoherente; la interferencia entre ellos no se calcula.

Para los detalles teóricos, consulte [Cálculo CBED](../appendix/a3-bloch-wave/cbed.md).

---

## Véase también

- [Simulador de difracción (descripción general)](index.md)
- [Simulación SAED](1-saed-simulation.md)
- [Simulación PED](2-ped-simulation.md)
- [Cálculo CBED](../appendix/a3-bloch-wave/cbed.md)
