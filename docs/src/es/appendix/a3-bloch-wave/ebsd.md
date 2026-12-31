# Cálculo de EBSD

EBSD (difracción de electrones retrodispersados) utiliza el mismo núcleo de Bethe/ondas de Bloch que CBED y STEM, pero el problema se plantea de otra manera. CBED y STEM son **problemas de haz incidente**: una onda electrónica entra desde el exterior de la muestra y se calcula la onda de salida. EBSD es un **problema de dirección de salida**: los electrones dispersados en el interior de la muestra salen por su superficie, y el cálculo pregunta cuánta intensidad retrodispersada sale en cada dirección.

ReciPro convierte este problema de dirección de salida en un problema de haz incidente mediante el teorema de reciprocidad. Primero calcula un **patrón maestro** en el espacio de direcciones y luego lo pondera con las distribuciones de Monte Carlo de profundidad / energía / dirección y lo proyecta según la geometría del detector para formar el patrón del detector.

---

## Reformulación con el teorema de reciprocidad

Calcular directamente la amplitud desde un punto fuente interno $\mathbf r_n$ hacia una dirección externa $\widehat{\mathbf s}$ requeriría un problema de dispersión separado para cada punto fuente, lo que no es práctico.

Por el teorema de reciprocidad, esta amplitud es igual a la amplitud, en $\mathbf r_n$, de una onda recíproca que incide desde la dirección externa $-\widehat{\mathbf s}$, que es una solución ordinaria de Bethe/ondas de Bloch. Escribiendo la onda recíproca como $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, para fuentes locales mutuamente incoherentes, la intensidad EBSD en la dirección $\widehat{\mathbf s}$ puede escribirse como

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

donde $\sigma_n(E,z)$ es el peso para la dispersión inelástica cerca de la posición atómica $\mathbf r_n$ en el canal de retrodispersión a energía $E$ y profundidad $z$. Los términos fuente se suman como intensidades porque se supone que la dispersión inelástica destruye la relación de fase entre las distintas posiciones fuente.

---

## Patrón maestro

El patrón maestro de EBSD almacena en una malla de direcciones la parte de la expresión anterior que describe la difracción dinámica propia del cristal. Para fuentes locales de retrodispersión, la intensidad acumulada hasta una longitud de trayectoria $t$ en la dirección de salida es

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

donde $u$ es la distancia a la superficie medida a lo largo de la dirección de salida. La fuente local de retrodispersión situada en la posición atómica $\mathbf r_n$ tiene un peso

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

donde $k_{vac}$ es el número de onda del electrón en el vacío, $\gamma_{\mathrm{rel}}$ el factor de corrección relativista, $\Omega$ el volumen de la celda unidad y $\mathrm{occ}_n$ la ocupación. El factor de dispersión de absorción $f'_{n,\mathrm{back}}(\mathbf 0)$ se evalúa en $\mathbf g=\mathbf h=\mathbf 0$ integrando la dispersión térmica difusa (TDS) sobre el hemisferio posterior. El peso $w_n$ se expresa en nm⁻¹ y es independiente de la distribución de profundidades y energías obtenida por el método de Monte Carlo.

En la implementación, la onda de Bloch recíproca se evalúa en cada posición atómica:

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

El código forma entonces la matriz de pares de ondas de Bloch

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

y la integral analítica sobre el espesor

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

de modo que el patrón maestro se evalúa como

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

En el límite degenerado en el que el denominador se acerca a cero, $\mathcal F_{jj'}(t)\to t$.

---

## Muestreo del espacio de direcciones

ReciPro muestrea el espacio de direcciones fijo al cristal con una proyección equiárea de Roşca–Lambert y almacena los hemisferios $+Z$ y $-Z$ como matrices planas separadas. El muestreo equiárea reduce el sesgo de densidad entre los polos y el ecuador.

El patrón maestro depende de la estructura cristalina, la tensión de aceleración, la longitud de la trayectoria, la energía y los modelos de fuente de retrodispersión y de absorción. La geometría del detector, como el centro del patrón y la posición de la pantalla, aún no se ha aplicado.

---

## Pesos de Monte Carlo y patrón del detector

El patrón EBSD del detector es el patrón maestro ponderado por la distribución de profundidad, energía y dirección de salida de los electrones retrodispersados. Si se representa el peso del intervalo de longitudes de trayectoria $(t_{j-1},t_j]$ por

$$W_j(E;\widehat{\mathbf s})$$

y se denota por $\widehat{\mathbf s}(\mathbf p)$ la dirección en el sistema del cristal que corresponde al píxel $\mathbf p$ del detector, el modelo de combinación predeterminado da la siguiente intensidad antes de aplicar otras correcciones,

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

como suma discreta sobre las energías y los intervalos de longitud de trayectoria. Omitiendo los argumentos de dirección y energía, el promedio de cada intervalo es

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

La simulación de Monte Carlo sigue la dispersión elástica e inelástica, la pérdida de energía y la salida de los electrones por la superficie de la muestra. Para los electrones retrodispersados se obtienen distribuciones de profundidad, energía y dirección de salida. **Profundidad de la fuente (MC)** en el simulador EBSD selecciona la definición de la profundidad de la fuente (véase [Parámetros de simulación dinámica](../../12-ebsd-simulation.md#parámetros-de-simulación-dinámica)). Si no se produjo el suceso elegido, se usa el último de transporte. La energía es siempre la de salida.

### Profundidad de la fuente y longitud de trayectoria

El patrón maestro para una dirección $\widehat{\mathbf s}$ se resuelve como una onda plana que entra a lo largo de $-\widehat{\mathbf s}$, tomando la superficie del cristal perpendicular a $\widehat{\mathbf s}$ para cada dirección, de modo que su coordenada de espesor $t$ se mide a lo largo de la dirección de salida. En cambio, la profundidad de la fuente $z$ de Monte Carlo se mide a lo largo de la normal de la superficie inclinada de la muestra. Con $\mu=\cos\chi$, donde $\chi$ es el ángulo entre la dirección de salida y la normal a la superficie, la longitud de trayectoria desde una fuente a profundidad $z$ hasta la superficie, a lo largo de la dirección de salida, es

$$t=\frac{z}{\mu}$$

ReciPro ajusta la distribución de profundidad de cada intervalo de direcciones de salida y de cada energía con una exponencial $\propto e^{-z/\lambda_z(E)}$ y la convierte en cada píxel del detector, con el $\mu$ de ese píxel, en la distribución de longitudes de trayectoria ($\lambda_t=\lambda_z/\mu$). Esta distribución se normaliza dentro de la matriz de profundidades y se integra sobre cada intervalo de espesor del patrón maestro. En la suma anterior, $W_j$ combina el peso de este intervalo con la distribución de energías y direcciones de salida. A igual profundidad de emisión, el electrón recorre una distancia mayor si sale en dirección rasante ($\mu$ pequeño), por lo que las láminas más gruesas adquieren más peso.

Para el intervalo automático de la longitud de trayectoria, véase [Flujo de trabajo](../../12-ebsd-simulation.md#flujo-de-trabajo).

---

## Modelos de fuente de retrodispersión y de absorción

Al activar **Fuente no local** en el simulador EBSD, se sustituye la fuente local descrita antes por una fuente no local. Para cada par de haces, ReciPro integra la contribución de la TDS sobre el hemisferio posterior,

$$\pi/2\leq\theta\leq\pi$$

para formar la matriz $U'_{\mathrm{back}}$. Si $\boldsymbol\psi$ es el vector de amplitudes de los haces de la onda recíproca, la intensidad por unidad de longitud de trayectoria es $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. Al integrar esta intensidad a lo largo de la trayectoria se obtiene el patrón maestro.

Cuando **Absorción no local** está activada, el potencial absorptivo no se trata solo como $U'_{\mathbf g-\mathbf h}$, sino como una forma no local que depende de la dirección y de los pares de haces. La intensidad del patrón maestro suele diferir de la obtenida con la forma local en un 0,5 % como máximo. Como la matriz de absorción se reconstruye para cada dirección, el cálculo tarda mucho más.

---

## Parámetros prácticos

- **Número de haces**: Un número demasiado bajo de haces pierde el detalle de las bandas de Kikuchi y la estructura de bandas HOLZ. Los ejes de zona de índices bajos pueden requerir varios cientos de haces.
- **Mallas de profundidad y energía**: Si los pasos son demasiado grandes respecto a la escala de variación del peso de Monte Carlo $W_j(E;\widehat{\mathbf s})$, el promedio oculta la dependencia de la anchura de las bandas con la energía y los efectos de la profundidad de canalización.
- **Geometría del detector**: El centro del patrón, la distancia a la pantalla y la inclinación de la muestra determinan la aplicación $\widehat{\mathbf s}(\mathbf p)$, de modo que el patrón del detector puede cambiar incluso cuando el patrón maestro permanece inalterado.

## Véase también

- [Cálculo dinámico (núcleo común)](calculation.md)
- [Apéndice A3. Difracción dinámica por el método de ondas de Bloch](index.md)
- [12. Simulación EBSD](../../12-ebsd-simulation.md)
