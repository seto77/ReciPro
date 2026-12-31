# Cálculo dinámico (núcleo común)

Esta página describe el **núcleo común de dispersión dinámica de ondas de Bloch (Bethe)** que comparten los simuladores de difracción y de imágenes de ReciPro. Los protocolos específicos de cada método se describen en:

- [SAED de haz paralelo](#parallel-beam-saed)
- [Formación de la imagen HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Para la teoría subyacente, véase [Apéndice A3. Difracción dinámica por el método de ondas de Bloch](index.md).

---

## Constantes

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : factor de corrección relativista; $E$ : voltaje de aceleración; $m_0$, $m$ : masa del electrón en reposo y relativista.
- $\Omega$ : volumen de la celda elemental.
- $k_{vac}$ : número de onda del electrón en el vacío.

---

## Potencial del cristal para la dispersión elástica

Seguimos la convención de fase del apéndice A2. Para la fila $\mathbf g$ y la columna $\mathbf h$, las expresiones siguientes usan $\mathbf g-\mathbf h$. Si $o_k$ es la ocupación del átomo $k$ situado en $\mathbf r_k$, el coeficiente de Fourier del potencial elástico del cristal es

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

donde el **factor de dispersión atómico** de los átomos neutros se calcula por defecto con el modelo de Kirkland. Con $q_K=|\mathbf g|=2s$ y los coeficientes $a_i,b_i,c_i,d_i$ propios de cada elemento, se obtiene

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Los coeficientes de Kirkland usan $q_K$ en Å⁻¹ y dan $f_k$ en Å. La aproximación de Peng con cinco gaussianas (la parte finita en el caso de los iones) es

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

y $T_k$ es el **factor de Debye–Waller (de temperatura)**. Para un factor de temperatura isótropo $M_k$,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

y para un tensor anisótropo de desplazamiento atómico $\mathbf U$,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

con la forma cuadrática

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

Las componentes cartesianas de $\mathbf g$ se obtienen a partir de los vectores de la base recíproca y los índices de Miller:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    Los valores de $U_{\mathbf g}$ y $V_{\mathbf g}$ mostrados en la tabla **Detalles del punto** del simulador de difracción son los valores en bruto *antes* de aplicar el factor relativista $\gamma$.

---

## Potencial de absorción (dispersión térmica difusa)

El potencial imaginario (de absorción) que da cuenta de la dispersión térmica difusa (TDS) es

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

con el **factor de dispersión de absorción** — una integral que convoluciona el factor de dispersión elástico $f_e$ sobre la esfera de Ewald:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Aquí $\mathbf K$ es el vector de onda *dispersado*, que recorre la esfera $|\mathbf K| = k_{vac}$ con elemento de ángulo sólido $\mathrm d\Omega$. En función del vector de dispersión $\mathbf K-\mathbf k_{vac}$, los dos argumentos son $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ y $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$. ReciPro evalúa la integral numéricamente mediante cuadratura de Gauss–Legendre. Para la TDS captada por un detector anular de STEM, o la TDS retrodispersada en EBSD, **el mismo integrando** se integra sobre el rango angular del detector (un anillo o el hemisferio trasero).

!!! note "Átomos con parámetros de desplazamiento anisótropos"
    La absorción en el problema de valores propios usa la forma local de la integral anterior, en la que $\mathbf g$ y $\mathbf h$ se sustituyen por $\pm\mathbf G/2$ con $\mathbf G=\mathbf g-\mathbf h$, de modo que solo depende de $\mathbf G$. Para los átomos con un tensor de desplazamiento anisótropo $\mathbf U_k$, los cálculos de haz paralelo (SAED), HRTEM, precesión (PED), CBED y STEM usan el tensor para cada vector de dispersión en lugar del escalar $M_k$. La contribución del átomo $k$, incluido su factor de Debye–Waller, es

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    El valor depende de la dirección del haz además de $\mathbf G$.

    - **PED** : se calcula para cada dirección del haz. El $U'_g$ que se muestra para las reflexiones promediadas es el valor en el eje de precesión.
    - **CBED** y el método **Por dirección** de STEM : se calcula para direcciones del haz separadas 8 mrad y se interpola entre ellas. En pruebas, la diferencia respecto a un cálculo dirección por dirección fue inferior al 0,001 % para las intensidades de las reflexiones de CBED (RMS relativa) e inferior al 0,0001 % para las imágenes STEM. El $U'_g$ de los **Detalles del punto** para CBED es el valor en el centro del disco.
    - Núcleos del detector del método **Por dirección** de STEM : el núcleo de la señal TDS anular también usa el tensor. En el núcleo de ionización de EDX, los desplazamientos solo intervienen a través del factor de Debye–Waller de $\mathbf G$, por lo que el escalar en la dirección de $\mathbf G$ es exacto.
    - El método **Matriz común** de STEM : no usa este potencial de absorción y siempre usa los tensores de desplazamiento (véase [Cálculo STEM](stem.md#shared-matrix)).

    Si **Opciones ▸ Usar el tensor de desplazamiento completo en la absorción** está desactivado, se usa en toda la integral el escalar $M_k$ en la dirección de $\mathbf G$ (y también en el núcleo del detector del método **Por dirección** de STEM). Esa forma no es la varianza de un potencial desplazado térmicamente, por lo que la matriz de absorción puede tener valores propios negativos no físicos para átomos muy anisótropos. La opción no cambia EBSD, ALCHEMI ni las líneas de Kikuchi, el método **Matriz común** de STEM, el núcleo de ionización de EDX ni el $U'_g$ de los **Detalles del punto** cinemáticos. Los mapas EDX de **Por dirección** sí cambian, a través de la propagación de la sonda.

El factor elástico $f_{e,k}$ del integrando es:

- **Átomos neutros con $Z = 1\text{–}86$** : para $0 \le s \le 6$ Å⁻¹, el $f_e$ de primeros principios de **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); véase la [página del factor de dispersión](../a2-beam-interaction/scattering-factor.md)); más allá de $s = 6$ Å⁻¹, la **relación de Mott–Bethe** evaluada directamente con el factor de rayos X de Waasmaier–Kirfel $f_0(s)$. El salto en el límite es del 0.005–0.041 % para Si, Fe y Au.
- **$Z = 87\text{–}98$** : a $s$ bajo, el **ajuste de 5 gaussianas de Peng**, que se mezcla suavemente con la relación de Mott–Bethe entre $1.5$ y $2.5$ Å⁻¹.
- **Átomos a los que se asigna un ion** : el factor del átomo neutro, aunque **Opciones ▸ Usar factores de dispersión iónicos** de la ventana principal esté activado. Esa opción solo cambia los coeficientes elásticos $U_g$. Los ángulos grandes, que dominan la integral, ven la carga nuclear, no la carga iónica.

La relación de Mott–Bethe se usa a $s$ alto porque una suma gaussiana decae mucho más rápido que el $f_e$ real (que cae como $1/s^2$) más allá de $s \gtrsim 2$ Å⁻¹. En la retrodispersión, $s$ es del orden de $k_{vac}$ (unos 40 Å⁻¹ a 200 kV), y una suma gaussiana por sí sola subestimaría el factor de dispersión en muchos órdenes de magnitud.

!!! note "Cuánto pesa la cola de Mott–Bethe"
    La parte más allá de $s = 6$ Å⁻¹ aporta el 1.3–4.7 % de $f'(0)$ (Si, Fe y Au; 20 kV y 80–300 kV). Cambiar allí el modelo del factor de dispersión altera $f'$ solo en un 0.04–0.43 % de $f'(0)$. Las tablas de Temari son valores calculados publicados sin una cota de error certificada.

Los coeficientes $U^{C}$ y $U'$ son los elementos de la matriz de estructura $\mathbf A$ en el [Apéndice A3](index.md).

---

## De la solución propia a la intensidad difractada

La diagonalización de la matriz de estructura (véase el [Apéndice A3](index.md)) da los valores propios $\lambda^{(j)}$ y las amplitudes de las ondas de Bloch $C_{\mathbf g}^{(j)}$. Las amplitudes de onda en la superficie de salida —los **coeficientes de transmisión** $T_{\mathbf g}$— al espesor de la muestra $t$ son

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

o, componente a componente,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : los coeficientes de ponderación (de excitación) de cada onda de Bloch, fijados por la condición de contorno en la superficie de entrada.
- $t$ : espesor de la muestra.

La intensidad difractada del haz $\mathbf g$ es entonces

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Cálculo SAED de haz paralelo { #parallel-beam-saed }

La SAED ordinaria (difracción de electrones de área seleccionada) se trata como **difracción de haz paralelo** con una única dirección de incidencia y se calcula del siguiente modo.

1. Use la orientación del cristal, el voltaje de aceleración, la longitud de onda, la longitud de cámara y la geometría del detector para definir el vector de onda incidente en el vacío $\mathbf k_{vac}$ y el plano del detector.
2. Aplique la corrección por refracción a partir del potencial interno medio $U_0$ y obtenga el vector de onda de referencia del cristal $\mathbf k_0$.
3. Enumere los vectores candidatos de la red recíproca $\mathbf g$ y evalúe su distancia a la esfera de Ewald mediante cantidades como $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ y el error de excitación $S_g$.
4. Calcule la intensidad de cada reflexión usando el modo de intensidad seleccionado (véase [7.1. Simulación SAED](../../7-diffraction-simulator/1-saed-simulation.md#cálculo-de-intensidad)). **Teoría dinámica** usa $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ a partir del núcleo de ondas de Bloch de esta página.
5. Proyecte la dirección de $\mathbf k_0+\mathbf g$ sobre el plano del detector y dibújela como un punto de difracción.

En PED, este cálculo se repite para cada dirección del haz de la precesión y se integran las intensidades.

---

## Potencial interno medio y refracción

Cuando el electrón entra en el cristal desde el vacío, el potencial interno medio $U_0$ cambia ligeramente su número de onda. La componente paralela a la superficie está fijada por la condición de contorno, de modo que el vector de onda en el vacío $\mathbf k_{vac}$ y el vector de onda de referencia del cristal $\mathbf k_0$ pueden escribirse como

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

donde $x$ es la corrección a lo largo de la normal a la superficie. Se obtiene de

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Este $\mathbf k_0$ se utiliza para $P_g$, $Q_g$, los errores de excitación y la matriz de estructura $\mathbf A$ en la [página general](index.md). El potencial de absorción también tiene una componente $\mathbf g=\mathbf 0$, $U'_0$, que actúa como una atenuación media común para las ondas que se propagan por el cristal.

---

## Selección de haces

El conjunto finito de haces $\{\mathbf g\}$ del cálculo de ondas de Bloch se elige en orden creciente de

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

lo que favorece los vectores de la red recíproca cortos que, además, están cerca de la esfera de Ewald. Las simulaciones STEM seleccionan los haces de otra manera ([9.2. Simulación STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

Los candidatos son como máximo unas $8N$ reflexiones que cumplen una condición de cercanía a la esfera de Ewald, recogidas desde el origen hacia fuera. $N$ es el número solicitado de haces, incluido el haz incidente. Por defecto se incluyen juntos los haces cuyas puntuaciones empatan dentro de una tolerancia en el umbral de selección, por lo que el número puede superar $N$. Aumentar $N$ no relaja la condición de cercanía, de modo que comparar distintos $N$ no muestra el efecto de esa condición. Describir el mismo cristal con otra celda (por ejemplo, una celda F como P1) puede cambiar el conjunto de haces. STEM usa otra regla; véase [9.2. Simulación STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Las condiciones intensas de eje de zona y los patrones CBED con detalle de líneas HOLZ pueden requerir varios cientos de haces, mientras que las condiciones fuera del eje de zona pueden converger con menos haces.

---

## Elección del solucionador

Los coeficientes de transmisión se obtienen con uno de dos métodos, que resuelven la misma ecuación de Bethe.

| Método | Característica | Uso |
|--------|---------|-------------|
| Método de valores propios | Diagonaliza la matriz de estructura $\mathbf A$ y obtiene los valores propios $\lambda^{(j)}$ y los vectores propios $C_{\mathbf g}^{(j)}$. La dependencia del espesor se evalúa después mediante $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI y EBSD; STEM con **Por dirección**; CBED con **Solver** en **Eigenproblem** |
| Método de la exponencial de matriz | Evalúa directamente la matriz de dispersión $\exp(2\pi i\mathbf A t)$. | CBED con **Solver** en **Auto** (por defecto) o **Matrix exponential** |

En algunas condiciones, **Auto** de CBED cambia al método de valores propios (véase [7.3. Simulación CBED](../../7-diffraction-simulator/3-cbed-simulation.md)). En STEM, **Matriz común** (por defecto) no usa ninguno de los dos métodos: las ondas atraviesan las capas de átomos una tras otra (véase [Métodos de cálculo](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Comprobaciones de convergencia

Para comprobar que el conjunto de haces es lo bastante grande, observe el cambio relativo cuando el número de haces aumenta de $N-\Delta N$ a $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Para STEM, compare la intensidad de la imagen en cada intervalo angular del detector; para CBED, el interior de los discos y las líneas HOLZ; para EBSD, las anchuras de las bandas de Kikuchi y el fondo del patrón maestro.

---

## Véase también

- [Apéndice A3. Difracción dinámica por el método de ondas de Bloch](index.md)
- [7.1. Simulación SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulación CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulador de difracción](../../7-diffraction-simulator/index.md)
