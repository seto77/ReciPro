# Fluorescencia

Cuando la **fotoabsorción** de rayos X expulsa un electrón de una capa interna (véase [atenuación y transporte](attenuation-transport.md)), deja una vacante. Cuando un electrón externo la ocupa, se emite un **fotón de rayos X característico** (fluorescencia) o un segundo electrón (el proceso **Auger**). La pestaña **Fluorescencia** muestra las energías y las intensidades relativas aproximadas de los rayos X característicos (solo para haz de rayos X).

![Fluorescencia (rayos X)](../../../assets/cap-es-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Líneas características

La energía del fotón emitido es la **diferencia de dos energías de enlace**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

y, por lo tanto, es característica del elemento:

- **Líneas K** — vacante en la capa $K$ rellenada desde $L$ ($K\alpha$) o $M$ ($K\beta$).
- **Líneas L** — vacante en la capa $L$ rellenada desde $M$/$N$ ($L\alpha$, $L\beta$, …).

Las reglas de selección determinan qué transiciones están permitidas en la aproximación de dipolo eléctrico (también existen líneas prohibidas, multipolares y satélite más débiles). Las energías de las líneas siguen la **ley de Moseley**; en la aproximación hidrogenoide apantallada,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

con $\sigma$ una constante de apantallamiento. Para $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$) esto se reduce a $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. La energía aumenta con $Z$ y depende solo débilmente del estado químico, lo que la convierte en la base de la identificación elemental (EDX/WDX).

---

## Rendimiento de fluorescencia

La competencia entre la relajación radiativa y la Auger se recoge en el **rendimiento de fluorescencia**

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

la probabilidad de que una vacante decaiga emitiendo un rayo X característico ($\Gamma_r$, $\Gamma_a$ son las tasas radiativa y Auger).

- Para los **elementos ligeros** domina el canal Auger, de modo que $\omega_K$ es pequeño (muy por debajo del 1 % para C, N, O), lo que los hace difíciles de detectar mediante EDX.
- Para los **elementos pesados** domina el canal radiativo y $\omega_K$ se acerca a 1.

El resto es el **rendimiento Auger** $a = 1-\omega$, la probabilidad de emitir un electrón Auger. Dentro del canal radiativo, la cuota de una línea concreta $\ell$ (p. ej. $K\alpha_1$ o $K\beta_1$) es su **relación de ramificación**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro lista $\omega_K$ para cada elemento y la línea más intensa. La lista no tiene en cuenta la sección eficaz de ionización de cada capa, así que esa línea no tiene por qué ser la más intensa en un espectro medido.

---

## Qué modela y qué no modela la vista previa

El gráfico de **líneas de emisión EDX** dibuja cada línea característica como un trazo en su energía de fotón, con una altura proporcional a

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

Esta vista previa **cualitativa** sirve para identificar líneas y comparar posiciones de picos, no para obtener la composición cuantitativa. Omite los factores que requiere la cuantificación:

- si la energía incidente está realmente **por encima del borde de absorción** necesario para crear la vacante — se dibuja una línea incluso si no puede excitarse a la energía actual;
- la **sección eficaz de excitación** (con qué eficiencia el haz incidente crea la vacante a la energía elegida);
- la **autoabsorción** de los fotones emitidos dentro de la muestra (efectos de matriz);
- la **eficiencia del detector** y la resolución.

---

## De la vista previa a la cuantificación

El análisis cuantitativo por EDX y XRF requiere conocer las secciones eficaces de excitación y la respuesta del detector, y aplicar correcciones de la absorción y de la fluorescencia secundaria en la muestra. En EDX con excitación por electrones, la **corrección ZAF** tiene en cuenta los efectos del número atómico ($Z$), la absorción ($A$) y la **fluorescencia** secundaria ($F$). Los principales factores que determinan la intensidad medida de la línea $\ell$ del elemento $i$ se expresan como

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

con $C_i$ la concentración, $\Phi_0$ el flujo incidente, $\sigma_\text{ion}$ la sección eficaz de ionización, $\omega$ el rendimiento de fluorescencia, $p_{\ell\mid X}$ la relación de ramificación, $\epsilon$ la eficiencia del detector y $A_\text{matrix}$ la corrección de absorción / fluorescencia secundaria. La vista previa de ReciPro usa únicamente la parte $C_i\,p_{\ell\mid X}\,\omega$.

---

## Véase también

- [Atenuación y transporte](attenuation-transport.md) — fotoabsorción, el borde que crea la vacante.
- [Factores de dispersión atómica](scattering-factor.md) — los mismos electrones ligados, vistos en la dispersión.
- [3. Interacción del haz → pestaña Fluorescencia](../../3-beam-interaction.md#fluorescence-tab)
