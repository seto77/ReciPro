# Cálculo de CBED

CBED (difracción de electrones de haz convergente) trata cada punto dentro del diafragma formador de la sonda (del condensador) como una **onda plana incidente parcial**, realiza el [cálculo dinámico](calculation.md) para cada dirección de incidencia y coloca las intensidades obtenidas en las posiciones correspondientes de los discos de difracción.

---

## Representación del haz convergente

En la superficie de entrada, la sonda convergente puede escribirse como una suma de ondas planas utilizando la posición de la sonda $\mathbf R_0$, la fase de la lente $\chi(\mathbf K)$ y la función de diafragma $A(\mathbf K)$:

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

Aquí $\mathbf K$ es la componente del vector de onda incidente paralela a la superficie de la muestra. Para un diafragma formador de la sonda circular ideal con semiángulo de convergencia $\alpha$ y longitud de onda del electrón $\lambda$,

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

Una fase de lente representativa, utilizando el desenfoque $\Delta f$ y la aberración esférica $C_s$, es

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

De estos, la simulación CBED de ReciPro usa solo el semiángulo de convergencia; no se incluyen las aberraciones.

---

## Cálculo dinámico para cada dirección

Cada $\mathbf K$ dentro del diafragma se trata como un haz incidente paralelo:

1. Determinar el vector de onda de referencia refractado $\mathbf k_0(\mathbf K)$ a partir de $\mathbf K$ y la normal a la superficie de la muestra.
2. Seleccionar los haces reflejados mediante la magnitud de ordenación $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$.
3. Construir la matriz de estructura $\mathbf A$ y calcular los coeficientes de transmisión $T_{\mathbf g}(t;\mathbf K)$ al espesor $t$.

---

## Ensamblaje de los discos de difracción

Al colocar las ondas de salida de todas las direcciones $\mathbf K$ en el plano de difracción se obtiene la intensidad dentro del disco transmitido y de los discos difractados. Si $\mathbf Q$ es la coordenada del plano de difracción, el CBED promediado en posición o las condiciones de baja coherencia pueden aproximarse como una suma incoherente de intensidades:

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

ReciPro también suma intensidades donde los discos se solapan; la interferencia entre discos no se calcula. El modo LACBED solo muestra el disco transmitido (000) y excluye las contribuciones de los discos vecinos que se solapan con él.

---

## Qué muestra CBED

- Cambiar el espesor modifica las oscilaciones en el interior de los discos, las líneas HOLZ y las franjas de Kossel–Möllenstedt.
- Cambiar la orientación de incidencia modifica qué reflexiones se excitan con intensidad.
- Aumentar el ángulo de convergencia ensancha los discos y puede revelar solapamientos e información de zonas de Laue de orden superior.

---

## Parámetros prácticos

- **Número de haces**: Las condiciones de fuerte eje de zona y el detalle de las líneas HOLZ requieren muchos haces reflejados. Compruebe cómo cambia el interior de los discos al aumentar el número máximo de ondas de Bloch.
- **Muestreo angular**: Si el muestreo de $\mathbf K$ dentro del diafragma es demasiado grueso, la intensidad de los discos se vuelve granular. Los ángulos de convergencia mayores requieren un muestreo más fino.

## Véase también

- [Cálculo dinámico (núcleo común)](calculation.md)
- [Apéndice A3. Difracción dinámica por el método de ondas de Bloch](index.md)
- [7.3. Simulación CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
