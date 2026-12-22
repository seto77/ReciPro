# Cálculo STEM

El cálculo de imágenes STEM parte de la misma representación de sonda convergente que [CBED](cbed.md). La diferencia está en el observable: CBED muestra la intensidad del disco en el plano de difracción, mientras que STEM barre la posición de la sonda e integra, en cada posición, la intensidad que entra en el detector seleccionado.

---

## Observable

Sea $\mathbf R_0$ la posición de la sonda, $\mathbf Q$ la coordenada del plano de difracción y $t$ el espesor de la muestra. Si la función del detector $D(\mathbf Q)$ vale 1 dentro del intervalo angular del detector y 0 fuera de él, la intensidad STEM elástica es

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF, ABF, LAADF y HAADF corresponden a distintas elecciones de los ángulos interno y externo en $D(\mathbf Q)$. Por tanto, cambiar el ángulo del detector STEM cambia la magnitud física que se integra; no es solo un ajuste de visualización.

---

## Aceleración mediante coeficientes de Fourier

Una implementación directa resolvería de nuevo el problema dinámico para cada posición de sonda barrida $\mathbf R_0$. La expresión de la sonda convergente tiene una estructura útil: la dependencia de $\mathbf R_0$ aparece como el factor de fase

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

Esto permite a ReciPro calcular primero los coeficientes de Fourier bidimensionales de la imagen, en lugar de calcular $I_{\mathrm{STEM}}(\mathbf R_0)$ punto por punto. Conceptualmente,

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

de modo que, una vez conocidos los coeficientes $F_{\mathbf g,\mathbf h}(t)$, la imagen de barrido completa puede reconstruirse de forma eficiente mediante una transformada de Fourier inversa.

Esta es la principal ventaja del STEM por ondas de Bloch para cristales perfectos con celdas elementales pequeñas. Puede ser mucho más rápido que repetir un cálculo multislice en cada posición de la sonda.

---

## Reconstrucción de una imagen real {#real-image-reconstruction}

La imagen se recupera a partir de los coeficientes mediante

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

Como $I(\mathbf r)$ es una intensidad real, sus coeficientes deben cumplir exactamente la simetría hermítica,

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

y el conjunto de $\mathbf q$ generado por todos los pares de haces es cerrado bajo $\mathbf q\rightarrow-\mathbf q$. La suma es por tanto real por construcción, y **cualquier parte imaginaria que sobreviva es error numérico, no física**.

En la práctica sí sobrevive una pequeña parte imaginaria, porque la amplitud en $\mathbf k+\mathbf q$ se obtiene por interpolación bilineal sobre la rejilla cuadrada finita de direcciones de incidencia (véase [Muestreo angular de la sonda](#angular-sampling)). Esto hace que $I(-\mathbf q)$ y $I(\mathbf q)^{*}$ difieran en una cantidad de orden $h^{2}$, donde $h$ es el paso angular. La cuadrícula alineada con la red recíproca (**Matriz común**, y **Por dirección** cuando todas las reflexiones utilizadas caen sobre ella) no necesita interpolación y no tiene esta fuente de error.

Escribiendo un píxel sumado como $a+ib$, la forma correcta de reducirlo a una imagen real es tomar la **parte real** $a$. Esa es la proyección ortogonal sobre el eje real, y es idéntica a simetrizar primero los coeficientes,

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

y sumar después. Tomar el módulo $\sqrt{a^{2}+b^{2}}$ tiene cuatro inconvenientes. Para $a>0$ y $|b|\ll a$, el módulo es aproximadamente $a+b^{2}/(2a)$.

- La diferencia $\sqrt{a^2+b^2}-a$ nunca es negativa, por lo que no hay errores de signo opuesto que se compensen. Esto introduce un sesgo.
- Para un valor dado de $|b|$, el error relativo aumenta a medida que disminuye $a$ positiva. Los píxeles **oscuros** son especialmente sensibles, lo que afecta sobre todo al contraste de la imagen.
- Se pierde la linealidad. La imagen combinada puede diferir de la suma de las imágenes elástica y TDS porque, en general, $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$.
- oculta los píxeles negativos, que pueden surgir del truncamiento numérico o de la aproximación local del núcleo del detector para el TDS y que deben seguir visibles como advertencia.

Por ello ReciPro reconstruye las imágenes elástica, TDS y STEM-EDX a partir de la parte real, y recorta a cero solo después del desenfoque por tamaño de fuente, de forma que un píxel genuinamente negativo sigue siendo detectable hasta ese punto.

!!! note
    Hasta la versión 4.944, las imágenes elástica y TDS se sumaban en módulo. En la rejilla angular predeterminada la diferencia queda muy por debajo de cualquier nivel perceptible (véase la tabla siguiente); solo resulta medible en una rejilla deliberadamente gruesa, y siempre como un ligero aclarado de los píxeles oscuros.

---

## Una matriz para muchas direcciones de incidencia {#shared-matrix}

**Matriz común**, en las opciones de STEM, resuelve muchas direcciones de incidencia con una sola matriz. Considere primero el potencial proyectado. Sean $\mathbf g$ los vectores de la red recíproca perpendiculares al haz y $\boldsymbol\kappa$ un punto de la primera zona de Brillouin. Las ondas con vectores de onda transversales $\boldsymbol\kappa+\mathbf g$ solo se acoplan entre sí. Con la matriz de estructura $\mathsf A$ de este conjunto y sus valores propios $\gamma_j$, la matriz de dispersión para el espesor $t$ es

$$\mathsf S(t)=\exp(2\pi i\,\mathsf A\,t)=\mathsf C\,\mathrm{diag}\!\left(e^{2\pi i\gamma_j t}\right)\mathsf C^{-1}$$

La solución para la onda incidente $\boldsymbol\kappa+\mathbf g_0$ es la columna $\mathbf g_0$ de $\mathsf S$. Por tanto, una sola matriz de dispersión da las soluciones para todas las direcciones de incidencia que difieren en un vector de la red recíproca. Para toda la sonda, la matriz de estructura y la matriz de dispersión son diagonales por bloques, con un bloque para cada $\boldsymbol\kappa$. Las rotaciones y los espejos del eje de zona relacionan algunos de los bloques entre sí y reducen aún más el número que hay que resolver.

Sea $T_{\mathbf p,\mathbf K}(t)$ la amplitud con vector de onda transversal $\mathbf p$ en la superficie de salida para la onda incidente $\mathbf K$. Los coeficientes de Fourier de la imagen elástica, sin dispersión del foco, son

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

donde $L$ es el factor de fase de la lente. Cada dirección de incidencia $\mathbf K$ de la cuadrícula representa la región más próxima a ella (su celda de Wigner-Seitz, en adelante celda). El peso $w_{\mathbf K,\mathbf q}(\mathbf p)$ es la fracción de esa celda en la que $\mathbf K$ y $\mathbf K+\mathbf q$ quedan dentro del diafragma y $\mathbf p$ dentro del detector, cuando los tres se desplazan juntos. $w_{\mathbf K}$ es la fracción de la celda que queda dentro del diafragma. Lejos de los bordes, los pesos valen 0 o 1. Para TDS y EDX, en el peso solo entra el diafragma. Si las direcciones de incidencia están en una cuadrícula cuyos pasos dividen los vectores de la red recíproca, tanto $\mathbf K$ como $\mathbf K+\mathbf q$ están en la cuadrícula y no hay que interpolar nada. Todas las matrices contienen las ondas situadas dentro de un mismo círculo alrededor del eje de zona (**Límite de dispersión elástica**).

Con zonas de Laue de orden superior, cada onda incidente se coloca en la zona de orden cero de su matriz, y las amplitudes que llegan al mismo $\mathbf p$ se suman con sus fases a lo largo del haz. Entonces también pueden interferir ondas calculadas con matrices distintas, y la expresión anterior incluye esta interferencia. La cuadrícula debe contener además las componentes transversales de las reflexiones de estas zonas, por lo que ReciPro la refina cuando es necesario. Para los ejes de zona en los que esto exigiría demasiadas direcciones, solo está disponible el potencial proyectado (0 capas HOLZ).

En este método ReciPro no diagonaliza $\mathsf A$. Los elementos diagonales, que describen la propagación libre, multiplican directamente la amplitud de cada onda. El acoplamiento debido al potencial del cristal depende solo de la diferencia entre dos vectores de la red recíproca; es, por tanto, una convolución, que se calcula rápidamente con transformadas rápidas de Fourier (FFT). Con zonas de Laue de orden superior se hace una convolución por cada par de zonas acopladas. La función exponencial se desarrolla en polinomios de Chebyshev (Tal-Ezer y Kosloff, 1984) y solo se propagan a través del espesor las ondas incidentes necesarias, por lo que nunca se construye la matriz $\mathsf A$ completa. En los casos probados, la mayor diferencia con la imagen obtenida por descomposición en valores propios fue inferior a $10^{-7}$ veces la intensidad máxima de esa imagen.

La parte TDS usa las mismas ondas propagadas. Para cada par de ondas que interfieren, el núcleo del detector se evalúa con los dos vectores de onda transversales, para átomos que vibran de forma independiente (modelo de Einstein), y las contribuciones se integran en profundidad mediante la cuadratura de Gauss–Legendre. Véase [más abajo](#local-nonlocal) la diferencia con la aproximación local.

Trabajos anteriores han usado la simetría de traslación de los cristales perfectos con la misma idea. Findlay et al. (2003) describen la diagonalización por bloques de la matriz de estructura para una sonda convergente. Watanabe et al. (2004) limitan las ondas incidentes de un cálculo STEM a la primera zona de Brillouin y usan también el grupo puntual bidimensional. Sinkler y Marks (2010) usan las columnas no centrales de la matriz de dispersión para la difracción de electrones en precesión.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- H. Tal-Ezer, R. Kosloff, *J. Chem. Phys.* **81** (1984) 3967–3971. [doi:10.1063/1.448136](https://doi.org/10.1063/1.448136)

---

## Muestreo angular de la sonda {#angular-sampling}

Esta sección describe la cuadrícula cuadrada, que **Por dirección** usa cuando el haz no sigue un eje de zona normal a la superficie de la muestra, o cuando algunas de las reflexiones HOLZ utilizadas no caen sobre la cuadrícula alineada. **Matriz común**, y también **Por dirección** en los demás casos, usan una cuadrícula alineada con la red recíproca. No interpolan e incluyen los bordes del diafragma y del detector por su área (véase [más arriba](#shared-matrix)); también allí el paso determina la finura con que se muestrea la sonda. La tabla siguiente se calculó en la cuadrícula cuadrada con una versión anterior.

El cono incidente se muestrea sobre una rejilla cuadrada de direcciones con paso $\Delta\alpha$ (**Resolución angular** en las opciones STEM), cubriendo el semiángulo de convergencia $\alpha$ con un pequeño margen. El número de divisiones a lo largo de un eje es

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

de modo que el número de direcciones, y por tanto de problemas de autovalores a resolver, crece como $N^{2}$. Esta rejilla no tiene relación con el número de puntos de barrido: discretiza las *direcciones dentro de la sonda*, no las *posiciones de la sonda*.

La interpolación en esta cuadrícula es la fuente principal del residuo hermítico descrito arriba, por lo que ese residuo es un cómodo indicador del muestreo angular. Los valores siguientes se obtuvieron mediante simulaciones numéricas de SrTiO₃ [001] a 200 kV con $\alpha=25$ mrad, 128 haces y 32×32 puntos de barrido (con un método anterior de selección de haces). El «residuo» es $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ relativo a $I(\mathbf 0)$, y las dos últimas columnas estiman el sesgo relativo que introduce el uso del módulo. Muestran $\sqrt{1+r^2}-1$, donde $r=\max|b|/\max|a|$. Los dos máximos se toman por separado.

| $N$ | Puntos de la cuadrícula | Residuo elástico | Residuo TDS | Sesgo de módulo, elástico | Sesgo de módulo, TDS |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

En este ejemplo, la resolución angular por defecto de 0,4 mrad ($N=132$) da un residuo pequeño. El residuo es un máximo sobre todos los $\mathbf q$, por lo que no disminuye de forma perfectamente suave. Un residuo pequeño no demuestra por sí solo que la base de haces, el muestreo de los bordes del detector o el modelo de TDS sean adecuados; compruébelos por separado.

---

## TDS y absorción seleccionada por el detector

En HAADF-STEM, la componente inelástica procedente de la dispersión térmica difusa (TDS) es a menudo la principal fuente de contraste de la imagen. ReciPro trata la TDS como la cantidad de intensidad que se retira del canal elástico hacia un intervalo angular seleccionado, representada mediante un potencial de absorción.

Para un intervalo angular del detector $\theta_1\leq\theta\leq\theta_2$, el factor de dispersión de absorción seleccionado por el detector puede escribirse conceptualmente como

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

Aquí $F_{\kappa}$ es el integrando del factor de dispersión de absorción del [Apéndice A3.1](calculation.md). La expresión solo depende del vector diferencia $\mathbf g$ y es, por tanto, la aproximación local. Elegir este intervalo de forma que coincida con un detector BF, ADF o HAADF evalúa la contribución de la TDS que entra en ese detector.

La intensidad STEM de TDS es la integral en el espesor de la absorción seleccionada por el detector:

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

donde $\widehat W_{\mathrm{det}}$ representa la TDS seleccionada por el detector. Una vez conocidos los valores propios y vectores propios de las ondas de Bloch, esta integral en $z$ puede tratarse de forma analítica. También es posible una integración numérica por capas, y ReciPro emplea el enfoque adecuado según el modo de cálculo. El método de matriz compartida selecciona automáticamente los puntos de integración en profundidad.

---

## Absorción local y no local {#local-nonlocal}

El potencial de absorción puede tratarse de dos maneras principales.

| Forma | Significado | Característica |
|------|---------|---------|
| Aproximación local | Utiliza un potencial de absorción $U'(\mathbf r)$ que depende únicamente de la posición. | Suele ser eficaz y rápida para detectores ADF / HAADF amplios. |
| Forma no local | Utiliza $U'(\mathbf r,\mathbf r')$ o elementos de matriz $U'_{\mathbf g,\mathbf h}$ que dependen de pares de ondas entrantes y salientes. | Más precisa para detectores estrechos, elementos pesados o tensiones de aceleración bajas, pero mucho más costosa. |

En la aproximación local, los elementos de matriz pueden evaluarse a partir de diferencias de vectores recíprocos como $U'_{\mathbf g-\mathbf h}$. En la forma no local, cada par $(\mathbf g,\mathbf h)$ requiere su propia integración angular, de modo que el coste crece rápidamente con el número de haces.

El potencial de absorción describe la atenuación de la onda elástica, y el núcleo del detector, cuánta intensidad difusa entra en un detector dado. Matriz común usa un potencial de absorción local para la onda elástica y, por defecto, un núcleo de detector que conserva los momentos individuales de las dos ondas que interfieren. Por dirección usa por defecto la aproximación local para ambos. Ninguno de los dos métodos calcula la difracción de los electrones después de la dispersión difusa; véase la [comparación con fonones congelados](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Alcance del STEM por ondas de Bloch

El STEM por ondas de Bloch es rápido para cristales altamente periódicos y perfectos, y se adapta bien a comparaciones sistemáticas de espesor, desenfoque y ángulos de detector. Para defectos, superceldas grandes o estructuras no periódicas, métodos como el multislice de fonón congelado pueden ser más adecuados, ya que no se basan en la misma hipótesis de celda periódica pequeña.

En ReciPro, la forma más sencilla de entender el STEM es la siguiente: se parte de la misma onda convergente que en CBED y luego se reemplaza el observable del disco de difracción por una integración del detector sobre el plano de difracción.

---

## Parámetros prácticos

- **Ángulo del detector**: BF / ABF / ADF / HAADF son definiciones de $D(\mathbf Q)$ y $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- El **número de haces** afecta a las componentes de alta frecuencia de la imagen y a la canalización de los electrones. En **Por dirección** se ajusta con **Ondas** y en **Matriz común**, con **Límite de dispersión elástica** y **Capas HOLZ**.
- **paso de espesor** — En el método por dirección, reduzca a la mitad el espesor de corte y compare los resultados. El método de matriz compartida selecciona automáticamente los puntos de integración en profundidad.
- **Resolución angular**: fija, en los dos métodos, el paso entre las direcciones de incidencia (véase [Muestreo angular de la sonda](#angular-sampling)). El número de direcciones crece con el inverso del cuadrado del paso, por lo que en el modo **Por dirección** es el ajuste que más influye en el tiempo de cálculo.
- **Modelo de TDS**: Para el contraste $Z$ en HAADF, el término de TDS es tan importante como el término elástico.

## Véase también

- [Cálculo dinámico (núcleo común)](calculation.md)
- [Apéndice A3. Difracción dinámica por el método de ondas de Bloch](index.md)
- [9.2. Simulación STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)
