# Atenuación y transporte

Esta página trata de lo que le sucede al haz **en su conjunto** mientras atraviesa el sólido: con qué rapidez se atenúa, cuánto penetra y (en el caso de los electrones) cómo se frena.

=== "X-ray"
    ![Atenuación & Transporte — X-ray](../../../assets/cap-es-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atenuación & Transporte — electron](../../../assets/cap-es-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atenuación & Transporte — neutron](../../../assets/cap-es-auto/FormBeamInteraction-neutron-attenuations.png)

---

## Rayos X — absorción y refracción

### Atenuación de Beer–Lambert

Un haz de rayos X monocromático se elimina exponencialmente con la longitud de recorrido:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : el **coeficiente de atenuación másico** (cm²/g) — la magnitud tabulada e independiente de la densidad.
- $\mu$ : el **coeficiente de atenuación lineal** (cm⁻¹) a la densidad real del material $\rho$.
- $1/\mu$ : la **longitud de atenuación** (la intensidad cae a $1/e$).
- $\text{HVL} = \ln 2/\mu$ : el **espesor de semirreducción**.
- $T = e^{-\mu t}$ : la transmisión para una muestra de espesor $t$.

### De qué se compone $\mu/\rho$

La atenuación másica total es la suma de tres procesos, representados por separado en la pestaña:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

En un compuesto, el coeficiente de atenuación másico es la suma de los valores de cada elemento ponderados por sus fracciones másicas. El coeficiente de atenuación lineal es la suma de las secciones eficaces atómicas ponderadas por las correspondientes densidades numéricas.

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

con $w_i$ las fracciones de masa y $n_i$ las densidades numéricas. Las tres componentes son:

- **Fotoabsorción** $\tau$ — un fotón se absorbe y expulsa un electrón ligado. Domina a baja energía y decae aproximadamente como $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ entre bordes. La expulsión de un electrón de capa interna puede dar lugar a [fluorescencia](fluorescence.md).
- **Dispersión Rayleigh (coherente)** : dispersión elástica por electrones ligados, relacionada con el factor de forma coherente $F(q)$.
- **Dispersión Compton (incoherente)** : dispersión inelástica por electrones débilmente ligados, relacionada con la función incoherente $S(q)$; su parte en la atenuación crece con la energía del fotón. El fotón dispersado se desplaza en longitud de onda en

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

Los **bordes de absorción** son los aumentos abruptos de $\tau$ cuando la energía del fotón supera la energía de enlace de una capa ($K$, $L_3$, …). La **razón de salto** es el factor por el que aumenta $\mu/\rho$ a través del borde. El **coeficiente másico de absorción de energía** $\mu_\text{en}/\rho$ es la parte de $\mu/\rho$ que deposita energía localmente (excluyendo la energía que se llevan los fotones dispersados y de fluorescencia).

### Refracción, ángulo crítico y SLD

El índice de refracción de rayos X de un sólido es **ligeramente menor que 1**, escrito como

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

donde $n_i$ es la densidad numérica del elemento $i$ y $r_e$ el radio clásico del electrón. $\mu_\text{abs}$ es la parte absortiva de la atenuación (ligada a $f''$); no tiene por qué ser igual al $\mu$ total de arriba, que también contiene dispersión Rayleigh y Compton. Cuando $\delta>0$, los rayos X experimentan **reflexión externa total** por debajo de un pequeño **ángulo crítico** rasante $\alpha_c$:

$$\alpha_c \simeq \sqrt{2\delta}.$$

La absorción reduce la reflectividad por debajo de 1. Justo por encima de un borde de absorción $\delta$ puede volverse negativo, en cuyo caso no existe ángulo crítico y ReciPro no indica ninguno. La parte real de la **densidad de longitud de dispersión**, $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$, fija $\delta$ y es el análogo de rayos X de la SLD de neutrones usada en reflectometría. El ángulo crítico $\alpha_c$ figura como **θc** en la tabla de la pestaña.

---

## Electrones — dispersión, frenado y alcance

Un electrón rápido en un sólido a la vez **se dispersa** (cambiando de dirección) y **pierde energía** de forma continua.

### Dispersión elástica y recorrido libre medio

La sección eficaz elástica $\sigma_\text{el}$ mide con qué facilidad un solo átomo dispersa elásticamente el electrón. ReciPro emplea una tabla de secciones eficaces **NIST Mott** (una solución de ondas parciales de la ecuación relativista de Dirac en el potencial atómico apantallado) para **50 eV – 36.4 keV**. Fuera de ese rango, o para elementos que no figuran en la tabla, recurre a la aproximación de **Rutherford apantallada**. Las dos no tienen por qué unirse de forma perfectamente suave en el límite. La sección eficaz total es la integral angular de la diferencial,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

donde el parámetro de apantallamiento $\eta$ evita la divergencia hacia adelante de la sección eficaz de Rutherford sin apantallamiento. Ambos métodos tratan el electrón de forma relativista. A partir de la sección eficaz,

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

dan el coeficiente de dispersión macroscópico y el **recorrido libre medio elástico** — la distancia media entre eventos elásticos.

### Poder de frenado y pérdidas inelásticas

La energía se pierde principalmente en excitaciones electrónicas (ionización, plasmones). El **poder de frenado** se define como una magnitud positiva,

$$S(E) = -\frac{dE}{ds} > 0,$$

donde $s$ es la **longitud de recorrido** a lo largo de la trayectoria, no la variable de dispersión $\sin\theta/\lambda$. La gráfica del poder de frenado representa este $S$. A energías de keV sigue aproximadamente la forma de **Bethe**

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

con $J$ la **energía media de excitación** del sólido. ReciPro calcula el poder de frenado por colisiones de los electrones con la **fórmula relativista de Bethe**, sustituyendo $J$ por $J' = J/(1 + kJ/E)$ según **Joy–Luo (1989)** ($k = 0.0299\ln Z + 0.7307$, con $E$ y $J$ en keV). El **recorrido libre medio inelástico** (IMFP) es la distancia media entre colisiones inelásticas; ReciPro lo calcula a partir de la fórmula predictiva **TPP-2M**,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

con $E$ en eV, $\lambda_\text{in}$ en Å, $E_p$ la **energía de plasmón**, y los parámetros $\beta_\text{T},\gamma_\text{T},C,D$ construidos a partir de $E_p$, la densidad, la banda prohibida y el número de electrones de valencia.

### Dos tipos de alcance

- **Alcance CSDA** : la longitud total de la trayectoria del electrón mientras se frena, obtenida al integrar el inverso del poder de frenado respecto a la energía (aproximación de frenado continuo):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(Por debajo del valor de corte de baja energía $E_\text{cut}$, la forma de Bethe anterior ya no se cumple.)

- **Alcance de Kanaya–Okayama** : una estimación empírica de la **profundidad de penetración** (no de la longitud de recorrido) que tiene en cuenta los cambios de dirección por la dispersión:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## Neutrones — sección eficaz macroscópica y la ley 1/v

Para los neutrones, ReciPro calcula la atenuación a partir de las **secciones eficaces nucleares** de elementos con composición isotópica natural y no la representa en función de la energía. El haz se atenúa a través de la sección eficaz total macroscópica, la suma de las partes coherente, incoherente y de absorción:

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

con longitud de atenuación $1/\Sigma_\text{total}$. Para la mayoría de los nucleidos, la sección eficaz de absorción es inversamente proporcional a la velocidad del neutrón $v$ (**ley 1/v**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

Unos pocos absorbentes fuertes (Cd, Sm, Eu, Gd) presentan **resonancias** de baja energía que se apartan de la ley 1/v. Si está presente alguno de estos elementos, ReciPro marca con un asterisco la sección eficaz media de absorción. La **densidad de longitud de dispersión** coherente, $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$, es el análogo de neutrones de la SLD de rayos X anterior.

---

## Penetración de un vistazo

Los tres haces sondean profundidades enormemente diferentes:

| Haz | Muestra típica | Longitud de atenuación típica o espesor útil de la muestra | Magnitudes relevantes |
|---|---|---|---|
| Rayos X (≈8 keV) | polvo / monocristal | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| Electrón (≈200 keV) | lámina TEM | 10–100 nm (ejemplo de espesor adecuado de una lámina para TEM) | MFP elástico + pérdida inelástica |
| Neutrón (térmico) | volumen, tamaño cm | 1–10 cm | $\Sigma_\text{total}$ |

---

## Véase también

- [Factores de dispersión atómicos](scattering-factor.md) — la separación $F(q)$/$S(q)$ detrás de Rayleigh/Compton, y la relación de Mott–Bethe (un modelo distinto de las secciones eficaces de Mott del NIST utilizadas arriba).
- [Fluorescencia](fluorescence.md) — la relajación que sigue a la fotoabsorción de rayos X.
- [3. Interacción del haz](../../3-beam-interaction.md) — la pestaña *Atenuación & Transporte*.
- [8. Trayectorias electrónicas](../../8-electron-trajectory.md) · [12. Simulación EBSD](../../12-ebsd-simulation.md) — donde se usan los alcances electrónicos.
