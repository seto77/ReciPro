# Geometría de rotación

La ventana **Geometría de rotación** representa el estado de rotación de un cristal como una matriz 3×3 y convierte entre los ángulos de Euler definidos para distintos conjuntos de ejes de rotación.

![Geometría de rotación](../assets/cap-es-auto/FormRotationMatrix.png)

ReciPro utiliza tres ángulos de Euler — **Ψ**, **Θ** y **Φ** — aplicados en el orden **Z–X–Z**, pero los ejes de su goniómetro pueden ser distintos. Elija los ejes de rotación según el goniómetro, y esta ventana indica los ángulos del goniómetro que corresponden a la orientación del cristal en ReciPro.

---

## Atajos de teclado y ratón

Los sistemas de coordenadas de ReciPro y experimental tienen cada uno tres vistas 3D (goniómetro, ejes y objetos). Usan la [navegación de vistas OpenGL](21-shortcuts.md) estándar de ReciPro.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Arrastrar con el botón izquierdo en una vista | Rotar el punto de vista (las seis vistas rotan juntas; la orientación del cristal no cambia) |
| Rueda del ratón, o arrastrar con el botón derecho arriba/abajo | Zoom (las vistas grandes del goniómetro) |
| <kbd>CTRL</kbd> + arrastrar con el botón derecho arriba/abajo | Cambiar la distancia de la cámara (solo en modo perspectiva) |
| <kbd>CTRL</kbd> + doble clic con el botón derecho | Alternar entre proyección ortográfica y perspectiva |

Las vistas pequeñas *Axes* y *Objects* tienen el zoom y el desplazamiento desactivados.

---

## Sistema de coordenadas de ReciPro (ZXZ)

La mitad izquierda de la ventana (**Sistema de coordenadas ReciPro (ZXZ)**) muestra los ángulos de Euler de la orientación actual (los mismos que en la Ventana principal) y la matriz de rotación. Ambos son de **solo lectura**. Para cambiar la orientación, rote el cristal en la Ventana principal, use **Pegar desde Excel** o (con **Enlazar** activado) edite a la derecha los ángulos de los ejes experimentales; cada cambio se propaga a la Ventana principal y a todos los simuladores vinculados.

### Φ, Θ, Ψ (ángulos de Euler Z–X–Z)

La orientación del cristal se parametriza mediante tres rotaciones. Descritas en el sistema de referencia **solidario al cuerpo (intrínseco)**, se aplican en este orden:

1. **Φ** — primera rotación alrededor del eje **Z**.
2. **Θ** — rotación alrededor del eje **X** del sistema de referencia girado una vez.
3. **Ψ** — segunda rotación alrededor del eje **Z** del sistema de referencia girado dos veces.

La misma rotación vista en el sistema de referencia **fijo del laboratorio** corresponde a la secuencia inversa —Ψ alrededor de $Z$, luego Θ alrededor de $X$ y después Φ alrededor de $Z$—, que es la descripción utilizada en el [Apéndice A1.1](appendix/a1-coordinate-system/1-orientation.md). Ambas dan exactamente la misma matriz $R$ que se muestra más abajo.

### Rotation matrix

La matriz 3 × 3 generada a partir de los valores actuales (Φ, Θ, Ψ).

La matriz sigue una única convención en todos los lugares donde aparece en ReciPro:

$$
\mathbf{v}_{\mathrm{rot}} = R\,\mathbf{v}_{0}
$$

- \(R\) es la rotación **activa** del cristal, expresada en el sistema de laboratorio fijo al monitor (\(X\) a la derecha, \(Y\) hacia arriba, \(Z\) hacia el observador — véase el [Apéndice A1.1](appendix/a1-coordinate-system/1-orientation.md)).
- \(\mathbf{v}_{0}\) : coordenadas cartesianas (vector columna) de una dirección fija al cristal en la **orientación inicial** (\(c \parallel Z\), \(b\) en el plano \(YZ\)).
- \(\mathbf{v}_{\mathrm{rot}}\) : coordenadas de la misma dirección tras la rotación, todavía en el sistema de laboratorio.
- En \(\Phi=\Theta=\Psi=0\), \(R\) es la matriz identidad. \(R\) es ortonormal con determinante +1, por lo que la transformación inversa es simplemente la traspuesta: \(R^{-1}=R^{\mathsf T}\).

En términos de los ángulos de Euler, \(R = R_Z(\Phi)\,R_X(\Theta)\,R_Z(\Psi)\) (rotaciones dextrógiras en torno a los ejes fijos; \(\Psi\) actúa primero sobre el vector):

$$
R=\begin{pmatrix}
\cos\Phi\cos\Psi-\cos\Theta\,\sin\Phi\sin\Psi & -\cos\Phi\sin\Psi-\cos\Theta\,\sin\Phi\cos\Psi & \sin\Theta\,\sin\Phi\\
\sin\Phi\cos\Psi+\cos\Theta\,\cos\Phi\sin\Psi & -\sin\Phi\sin\Psi+\cos\Theta\,\cos\Phi\cos\Psi & -\sin\Theta\,\cos\Phi\\
\sin\Theta\,\sin\Psi & \sin\Theta\,\cos\Psi & \cos\Theta
\end{pmatrix}
$$

Para aplicarla a índices cristalográficos, conviértalos primero a coordenadas cartesianas de la orientación inicial: una dirección \([uvw]\) se convierte en \(\mathbf{v}_0 = u\mathbf{a}+v\mathbf{b}+w\mathbf{c}\), y una normal de plano \((hkl)\) en \(\mathbf{v}_0 = h\mathbf{a}^{*}+k\mathbf{b}^{*}+l\mathbf{c}^{*}\) (ejes recíprocos).

La misma matriz (\(R_{ij}\) = fila \(i\), columna \(j\)) aparece en:

- **Copiar a Excel** / **Pegar desde Excel** en esta ventana (3 × 3, separada por tabuladores, filas de arriba abajo);
- `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` en la [API de macros](20-macro/1-built-in-functions.md) (nueve elementos en orden de filas \(R_{11}, R_{12}, R_{13}, R_{21}, \ldots, R_{33}\)) y `Dir.GetEuler()` (devuelve los tres ángulos \([\phi, \theta, \psi]\) en radianes);
- las columnas **R11**–**R33** de la lista de candidatos guardada por [Spot ID v2](11-spot-id-v2.md).

### Ventanas OpenGL

Tres toros de colores muestran la dirección y el ángulo de rotación de cada eje del goniómetro:

| Color | Ángulo de Euler | Nivel del goniómetro |
|--------|------------|-----------------|
| **Amarillo** | Φ | 1.er eje (más externo) |
| **Azul claro** | Θ | 2.º eje (medio) |
| **Rosa** | Ψ | 3.er eje (más interno) |

Las flechas **roja**, **verde** y **azul** representan los ejes X, Y, Z en coordenadas cartesianas del espacio real, *no* los ejes cristalinos mostrados en la Ventana principal.

La esfera gris del centro representa la muestra. Las pequeñas esferas roja / verde / azul (rotuladas **+a/−a**, **+b/−b**, **+c/−c**) marcan las direcciones de los ejes *a*, *b*, *c* normalizados del cristal tras la rotación (esfera mayor = extremo +). En Φ = Θ = Ψ = 0 muestran la orientación inicial del cristal (*c* ∥ +Z, *b* en el plano YZ), de modo que *a* y *b* coinciden con +X y +Y solo en las celdas ortogonales.

### Botones

| Botón | Acción |
|--------|--------|
| Copiar a Excel | Copiar la matriz de rotación 3×3 como texto separado por tabulaciones, una fila por línea |
| Pegar desde Excel | Definir la matriz de rotación a partir del portapapeles (3×3, separada por tabulaciones). Las pequeñas desviaciones, como el redondeo de una hoja de cálculo (hasta 10⁻³), se corrigen a la matriz de rotación más cercana; los demás valores que no forman una matriz de rotación (filas y columnas ortonormales, determinante +1) se rechazan con un mensaje |
| Vista a lo largo del haz | Ajustar a la proyección de la Ventana principal (eje Z perpendicular a la pantalla) |
| Vista isométrica | Cambiar a proyección isométrica |

---

## Sistema de coordenadas experimental

En la mitad derecha (**Sistema de coordenadas experimental**), elija los ejes de rotación del goniómetro y lea o fije el ángulo de cada eje.

### Ejes 1.º, 2.º, 3.º

Seleccione el eje de rotación de cada nivel del goniómetro (1.º = más externo, 2.º = medio, 3.º = más interno) entre **X**, **Y** o **Z** (solo las direcciones positivas del sistema de laboratorio). El 2.º eje no puede ser igual al 1.º, ni el 3.º igual al 2.º. El valor por defecto es **X – Z – Y**.

El ángulo de cada eje se muestra en la casilla de color correspondiente (amarillo, azul claro, rosa) y puede introducirse directamente (en grados; los valores fuera de −180…180° se reducen a ese intervalo). Como en el sistema de coordenadas de ReciPro, las rotaciones se componen con el 1.er eje como el más externo:

$$
R_{\mathrm{exp}} = R_{\mathbf{e}_1}(\omega_1)\,R_{\mathbf{e}_2}(\omega_2)\,R_{\mathbf{e}_3}(\omega_3)
$$

(rotaciones dextrógiras en torno a los ejes fijos de laboratorio $\mathbf{e}_i$).

| Control | Acción |
|---------|--------|
| **2.º eje** / **3.er eje** | Activa o desactiva ese nivel (un goniómetro con solo uno o dos ejes). Al desactivarlo, su ángulo se pone a 0. Desactivar el 2.º eje desactiva también el 3.º. |
| **Fijar** | Mantiene ese ángulo en su valor actual mientras **Enlazar** descompone una nueva orientación en ángulos del goniómetro (véase más abajo). |
| **Reinic. ángulos** | Pone a 0 los tres ángulos experimentales. |

---

## Enlazar

Cuando **Enlazar** está activado, la orientación del cristal (sistema de coordenadas de ReciPro) y los ángulos del goniómetro (sistema de coordenadas experimental) quedan acoplados. Se guarda el desfase $R_{\mathrm{base}} = R_{\mathrm{exp}}^{-1} R$ entre ambos sistemas en ese momento y, a partir de entonces, $R = R_{\mathrm{exp}}\,R_{\mathrm{base}}$. Mientras están enlazados:

- editar un ángulo experimental rota el cristal en todas las ventanas;
- una rotación incremental (botones de flecha, CTRL+SHIFT+flechas, o arrastrar en la Ventana principal u otras ventanas) se convierte en los ángulos del goniómetro activados y no fijados (**Fijar**), y el cristal se lleva a la **orientación más cercana que el goniómetro puede alcanzar**; así, con ejes fijados o desactivados, el cristal no sigue exactamente al ratón;
- con un eje de zona o una normal de plano fijados (**Fijar**) en la Ventana principal, la rotación incremental se hace en torno a esa dirección antes de convertirse;
- establecer una orientación absoluta la aplica exactamente y **desactiva Enlazar** (la barra de estado de la Ventana principal lo indica). Estas operaciones son: escribir en las casillas **Ángulos de Euler** de la Ventana principal, **Restablecer rotación**, **Ver según** ▸ **Eje** / **Plano**, **Pegar desde Excel** en esta ventana, seleccionar un cristal con otra orientación, aplicar un resultado de indexación desde otra ventana y fijar la orientación desde una macro. Se conservan los ángulos del goniómetro, los ajustes **Fijar** y los ejes activados. Vuelva a marcar **Enlazar** para enlazar en la nueva orientación.

Si el cristal se rota mientras esta ventana está cerrada con **Enlazar** activado, al volver a abrirla el enlace también toma como base la orientación actual.

### Flujo de trabajo de ejemplo

1. En el laboratorio, ajuste un goniómetro de modo que el eje *a* de un cristal quede alineado con la dirección de incidencia de los rayos X y el eje *b* quede horizontal.
2. Introduzca los ángulos del goniómetro del laboratorio en el sistema de coordenadas experimental.
3. En la Ventana principal, rote el cristal de modo que el eje *a* apunte hacia la normal de la pantalla y el eje *b* quede horizontal.
4. Active **Enlazar**. Cuando gire el cristal en la ventana principal, se mostrarán automáticamente los ángulos necesarios del goniómetro.

---

## Véase también

- [Ventana principal](0-main-window.md)
- [Estereograma](6-stereonet.md)
- [Sistema de coordenadas básico y orientación del cristal](appendix/a1-coordinate-system/1-orientation.md)
- [Atajos de teclado y ratón](21-shortcuts.md)
