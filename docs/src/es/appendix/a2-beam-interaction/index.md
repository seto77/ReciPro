# Apéndice A2. Interacción del haz (fundamentos de física del estado sólido)

Este apéndice explica la **física del estado sólido y de la dispersión** que hay detrás de los números mostrados en [3. Interacción del haz](../../3-beam-interaction.md). Para el manejo de la ventana, consulte ese capítulo.

![Beam Interaction window](../../../assets/cap-es-auto/FormBeamInteraction.png)

La teoría de las cuatro pestañas de la ventana se trata en este orden:

1. **[Factores de dispersión atómica](scattering-factor.md)** — cómo un *único átomo* dispersa cada tipo de haz.
2. **[Factor de estructura](structure-factor.md)** — cómo interfieren los átomos de una *celda elemental*, incluyendo el factor de Debye–Waller y las reglas de extinción.
3. **[Atenuación y transporte](attenuation-transport.md)** — cómo el haz es *eliminado y frenado* a medida que atraviesa el material.
4. **[Fluorescencia](fluorescence.md)** — la emisión de rayos X característicos que sigue a la ionización de una capa interna.

---

## Geometría de dispersión y la variable $s$

Escribiendo $\mathbf k_i$ y $\mathbf k_s$ para los vectores de onda incidente y dispersado (elástico, así que $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), el **vector de dispersión** y su módulo son

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : el ángulo de Bragg — *la mitad* del ángulo de dispersión total. La tabla de reflexiones indica el ángulo completo $2\theta$.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : el eje horizontal de la pestaña **Factores de dispersión**.
- $d$ : el espaciado interplanar. En la condición de Bragg $\lambda = 2d\sin\theta$, de modo que $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$, donde $\mathbf g$ es el vector de la red recíproca con $|\mathbf g| = 1/d$.

Las magnitudes que aparecen en la ventana se relacionan así:

| En la ventana | Símbolo | Relación |
|---|---|---|
| Tabla de reflexiones | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| Tabla de reflexiones | $2\theta$ | ángulo de dispersión completo, $\sin\theta = \lambda s$ |
| Pestaña Factores de dispersión | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| Gráfico de picos de difracción | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "Unidades"
    La variable del modelo de electrones de **Kirkland** es $q_K = 2s = 1/d$, no $s$; véase [Factores de dispersión atómica](scattering-factor.md). Este $q_K$ **no** es el $q = 2\pi/d$ de la tabla de reflexiones anterior: ambos difieren en un factor $2\pi$.

### Bragg, Laue y la esfera de Ewald

Para que haya interferencia constructiva (**condición de Laue**), la diferencia de vectores de onda $\mathbf k_s-\mathbf k_i$ debe coincidir con un vector de la red recíproca,

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

lo que, con $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$, se reduce a

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

es decir, la **ley de Bragg** $\lambda = 2d\sin\theta$. Geométricamente esto es la construcción de la **esfera de Ewald**: una reflexión se excita cuando su punto de la red recíproca se sitúa sobre la esfera de radio $1/\lambda$. (Aquí $\mathbf g$ está en unidades de $1/d$, así que $\mathbf Q = 2\pi\mathbf g$.)

---

## Convención de fase {#phase-convention}

ReciPro construye los factores de estructura con la convención de fase cristalográfica

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

es decir, con un signo **menos** en el exponente. Esta elección fija el signo de la parte imaginaria del factor de estructura (`F_inv` en la tabla de reflexiones) y la relación entre los pares de Friedel una vez que se activa la dispersión anómala (véase [Factor de estructura](structure-factor.md)).

---

## Dispersión cinemática frente a dinámica

Este apéndice trata la **dispersión simple (cinemática)**: el haz incidente se dispersa una vez, y la amplitud difractada es proporcional al factor de estructura. Esto es válido cuando la dispersión múltiple es débil — rayos X y neutrones en polvos, cristales imperfectos y muestras delgadas, y electrones en especímenes *muy delgados*. (Incluso los rayos X se vuelven dinámicos en un cristal grande y casi perfecto, donde la extinción primaria debilita las reflexiones más intensas).

Los electrones, en cualquier cristal salvo los más delgados, se dispersan muchas veces antes de salir. La intensidad se redistribuye entre las reflexiones, $\lvert F\rvert^2$ ya no proporciona la intensidad medida y se necesita la teoría **dinámica** del [Apéndice A3](../a3-bloch-wave/index.md). Los factores de dispersión y los factores de estructura descritos aquí se usan en ambos casos.

Incluso en el límite cinemático la amplitud difractada no es únicamente el factor de estructura: sumar la onda dispersada a través de una lámina de espesor $t$ da

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

donde $S_{\mathbf g}$ es el **error de excitación**, la distancia del nodo de la red recíproca a la esfera de Ewald. Para un espesor fijo, la intensidad es máxima en $S_{\mathbf g}=0$. Si el error de excitación es distinto de cero, la intensidad oscila con el espesor y da lugar a las franjas de espesor.

---

## Las tres sondas de un vistazo

| | Rayos X | Electrón | Neutrón |
|---|---|---|---|
| Interactúa con | densidad electrónica $\rho_e$ | potencial electrostático $V$ | núcleos (y espines no apareados) |
| Intensidad de la interacción | débil | fuerte | muy débil |
| Penetración típica | µm – mm | nm – µm | mm – cm |
| ¿Dispersión simple válida? | casi siempre | solo láminas delgadas | casi siempre |
| Sensibilidad a átomos ligeros | pobre ($\propto Z$) | moderada | a menudo excelente |

---

## Véase también

- [3. Interacción del haz](../../3-beam-interaction.md) — la GUI que explica este apéndice.
- [Factores de dispersión atómica](scattering-factor.md) · [Factor de estructura](structure-factor.md) · [Atenuación y transporte](attenuation-transport.md) · [Fluorescencia](fluorescence.md)
- [Apéndice A1. Sistemas de coordenadas](../a1-coordinate-system/1-orientation.md)
- [Apéndice A3. Difracción dinámica (método de ondas de Bloch)](../a3-bloch-wave/index.md) — la teoría de dispersión múltiple que utiliza estos factores de dispersión.
