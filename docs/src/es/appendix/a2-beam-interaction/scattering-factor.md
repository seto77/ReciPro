# Factores de dispersión atómica

El **factor de dispersión atómica** (o *factor de forma*) mide la intensidad con la que un solo átomo dispersa el haz incidente en función de la variable de dispersión $s=\sin\theta/\lambda$. Las tres radiaciones interactúan con partes completamente distintas del átomo, de modo que sus factores de dispersión tienen magnitudes, unidades y dependencia angular diferentes.

=== "X-ray"
    ![Factores de dispersión — rayos X](../../../assets/cap-es-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Factores de dispersión — electrón](../../../assets/cap-es-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Factores de dispersión — neutrón](../../../assets/cap-es-auto/FormBeamInteraction-neutron-scattering.png)

---

## Rayos X — dispersión por la nube electrónica

Los rayos X son dispersados por los **electrones** del átomo. Un solo electrón libre dispersa con la sección eficaz diferencial clásica de **Thomson**, determinada por el radio clásico del electrón $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$:

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

Los electrones del átomo están distribuidos en el espacio con una densidad numérica $\rho_e(\mathbf r)$, y el factor de dispersión atómica es la **transformada de Fourier** de esa densidad. La sección eficaz atómica es entonces la sección eficaz de un solo electrón escalada por $|f_0|^2$:

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- En la dirección hacia adelante ($s\to 0$) todos los electrones dispersan en fase, de modo que $f_0(0) = Z$, el número atómico. El factor se expresa en **unidades electrónicas** (múltiplos de la amplitud de Thomson).
- A medida que $s$ aumenta, la dispersión desde distintas partes de la nube se desfasa y $f_0(s)$ decae. La contribución de los electrones externos y de valencia, difusos, cae rápidamente; los electrones del núcleo fuertemente ligados siguen contribuyendo hasta valores altos de $s$.

En la práctica $f_0(s)$ se aproxima mediante una suma de gaussianas (la forma analítica de **Waasmaier–Kirfel** que usa ReciPro),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

donde los coeficientes están tabulados para $s$ en Å⁻¹, de modo que cada $b_i$ tiene unidades de Å².

### Dispersión anómala (resonante)

La imagen de la transformada de Fourier supone que los electrones dispersan como si fueran libres. Cuando la energía del fotón se aproxima a un **borde de absorción**, los electrones ligados responden de forma resonante y aparecen dos términos de corrección dependientes de la energía:

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : corrección de dispersión real (reduce el número efectivo de electrones cerca de un borde).
- $f''(E)$ : parte imaginaria, máxima justo por encima de un borde.

Ambos están ligados por la causalidad (las relaciones de **Kramers–Kronig**), y el **teorema óptico** liga $f''$ a la sección eficaz de fotoabsorción:

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Aquí $\sigma_\text{abs}$ es esencialmente la parte de **fotoabsorción** de la atenuación, sin los términos de Rayleigh/Compton (véase [Atenuación y transporte](attenuation-transport.md)).

ReciPro evalúa $f'$ y $f''$ a la energía actual con la biblioteca **xraylib** incluida y los lista en la tabla con $f'' > 0$. Bajo la convención de fase $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ de ReciPro, el factor complejo que entra en el factor de estructura es $f_0 + f' - i f''$ (el $+i f''$ escrito arriba pertenece a la convención opuesta, $e^{+2\pi i}$). Véase [Factor de estructura](structure-factor.md).

---

## Electrones — dispersión por el potencial electrostático

Un electrón rápido es dispersado por el **potencial electrostático** $V(\mathbf r)$ del átomo — la combinación del núcleo positivo y la nube electrónica negativa. El factor de dispersión electrónica $f_e$ es la transformada de Fourier de este potencial, que la ecuación de Poisson vincula al factor de rayos X. El resultado es la **relación de Mott–Bethe**:

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

El prefactor $C_\text{MB}$ depende del sistema de unidades y de si se usa $s$ o $Q$. Para $s$ en Å⁻¹ y $f_e$ en Å,

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

con un $\times 0.1$ adicional cuando ReciPro da $f_e$ en nm, y un factor relativista $\gamma$ adicional (abajo) en el potencial dinámico. Para la dispersión elástica, ReciPro no evalúa esta relación directamente; usa las formas ajustadas de Peng / Kirkland / 8 gaussianas que se indican abajo. El potencial de absorción (TDS) usa la relación directamente a $s$ alto (véase el [potencial de absorción en el Apéndice A3](../a3-bloch-wave/calculation.md)).

El numerador $Z - f_0$ es la **diferencia** entre la carga nuclear $Z$ y la nube electrónica de apantallamiento $f_0$.

- **Magnitud.** Debido al factor $1/s^2$, $f_e$ está mucho más dirigido hacia adelante que el $f_0$ de rayos X. Por eso la difracción de electrones está dominada por reflexiones de orden bajo y por eso la dispersión dinámica (múltiple) importa — véase [Apéndice A3](../a3-bloch-wave/index.md).
- **Límite de ángulo pequeño.** Para un átomo *neutro* tanto $Z-f_0\to 0$ como $s^2\to 0$, de modo que $f_e(0)$ es finito. Para un **ion**, la cola de Coulomb de largo alcance hace que $f_e$ diverja cuando $s\to 0$; trate con cuidado los valores en los ángulos más pequeños.
- **Corrección relativista.** La longitud de onda usa la forma relativista $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, y el potencial de interacción lleva el factor relativista $\gamma = 1 + eU/m_0c^2$. ReciPro aplica esta corrección al formar el potencial dinámico.

ReciPro ofrece cuatro fuentes para $f_e(s)$:

- **Peng** : un ajuste de cinco gaussianas, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, para átomos neutros e iones comunes. ReciPro usa los coeficientes para $s \le 2$ Å⁻¹ (Peng et al. 1996; para átomos neutros, ITC Vol. C, Table 4.3.2.2), que quedan muy por debajo del $f_e$ real más allá de $s \approx 2.5$ Å⁻¹.
- **Kirkland** : un ajuste mixto lorentziano + gaussiano, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **Su variable independiente es $q = 2s = 1/d$, no $s$** ($q$ en Å⁻¹). El término lorentziano de núcleo lo extiende a $s$ más altos, lo que es adecuado para HRTEM/STEM.
- **Temari** : no es un ajuste, sino una tabla calculada desde primeros principios (cálculo de campo autoconsistente de Dirac completo con la aproximación KLI al intercambio exacto; Temari dataset-factors v2.0.0, CC-BY-4.0). Una suma de gaussianas decae más rápido que el $f_e \propto s^{-2}$ real a $s$ alto, por lo que su error puede hacerse grande más allá de $s \approx 3$ Å⁻¹. La tabla no tiene ese error y puede servir de referencia para comprobar un ajuste. **Solo átomos neutros Z = 1–86**; no incluye el $\gamma$ relativista.
- **8-Gaussians** : un ajuste de ocho términos, adecuado para reflexiones que alcanzan valores muy altos de $s$.

Los tres ajustes coinciden estrechamente a $s$ bajo; las diferencias aparecen para elementos pesados a ángulo grande.

!!! note "Qué usa ReciPro"
    Para la dispersión elástica de átomos neutros, tanto los cálculos cinemáticos como los dinámicos de electrones usan **Kirkland** por defecto. Los factores de dispersión iónicos se calculan con **Peng**. Por defecto, los cálculos dinámicos tratan los átomos como neutros aunque se les hayan asignado cargas iónicas.

---

## Neutrones — dispersión por el núcleo

Los neutrones térmicos no tienen carga e interactúan con la materia principalmente a través de la **fuerza nuclear fuerte**. Su alcance (femtómetros) es despreciable comparado con la longitud de onda del neutrón (ångströms), por lo que la interacción se representa mediante el **pseudopotencial de Fermi**, una fuente puntual cuya intensidad es la longitud de dispersión $b$:

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Como el dispersor es puntual, $b$ es **independiente de $s$**. Por eso la pestaña **Factores de dispersión** no dibuja ninguna curva para los neutrones y muestra en su lugar una tabla de longitudes de dispersión.

- $b$ es una propiedad del **núclido**, no de la configuración electrónica. Varía de forma irregular de un elemento a otro (y entre isótopos) y puede ser **negativa** (p. ej. ¹H, Ti, Mn). Esta es la base del contraste de neutrones (átomos ligeros cerca de pesados, marcado isotópico).
- **Coherente frente a incoherente.** Un elemento real es una mezcla de isótopos y estados de espín nuclear con $b$ diferentes. Separando $b = \langle b\rangle + \delta b$ se obtiene una parte coherente (del valor medio) y una parte incoherente (de la dispersión de valores):

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  La parte coherente produce la difracción de Bragg y entra en el factor de estructura; la parte incoherente es un fondo casi isótropo (grande para ¹H, la razón de la deuteración).

!!! note "Valores tabulados"
    Los valores de $b_\text{coh}$ y de las secciones eficaces de dispersión coherente e incoherente de esta pestaña son valores tabulados para elementos de composición isotópica natural. En los absorbentes resonantes, $\sigma_\text{coh}$ puede diferir de la estimación sencilla $4\pi|b_\text{coh}|^2$. Aquí no se modela la dispersión magnética de neutrones.

---

## Véase también

- [Índice — geometría y la variable $s$](index.md)
- [Factor de estructura](structure-factor.md) — cómo se combinan estos factores sobre una celda elemental.
- [3. Interacción del haz → pestaña Factores de dispersión](../../3-beam-interaction.md#scattering-factors-tab)
