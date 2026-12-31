# Atenuação & Transporte

Esta página trata do que acontece com o feixe **como um todo** à medida que ele atravessa o sólido — quão rapidamente ele é atenuado, quão profundamente ele penetra e (no caso dos elétrons) como ele é desacelerado.

=== "X-ray"
    ![Atenuação & Transporte — X-ray](../../../assets/cap-pt-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atenuação & Transporte — electron](../../../assets/cap-pt-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atenuação & Transporte — neutron](../../../assets/cap-pt-auto/FormBeamInteraction-neutron-attenuations.png)

---

## Raios X — absorção e refração

### Atenuação de Beer–Lambert

Um feixe de raios X monocromático é removido exponencialmente com o comprimento do caminho:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : o **coeficiente de atenuação mássico** (cm²/g) — a grandeza tabelada, independente da densidade.
- $\mu$ : o **coeficiente de atenuação linear** (cm⁻¹) na densidade real $\rho$ do material.
- $1/\mu$ : o **comprimento de atenuação** (a intensidade cai para $1/e$).
- $\text{HVL} = \ln 2/\mu$ : a **camada semirredutora**.
- $T = e^{-\mu t}$ : a transmissão para uma amostra de espessura $t$.

### Do que se compõe $\mu/\rho$

A atenuação mássica total é a soma de três processos, representados separadamente na aba:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

Em um composto, o coeficiente de atenuação mássico é a média dos coeficientes dos elementos ponderada pelas frações em massa. O coeficiente de atenuação linear é a soma das seções de choque atômicas ponderadas pelas respectivas densidades numéricas, como nas expressões a seguir.

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

com $w_i$ as frações mássicas e $n_i$ as densidades numéricas. As três componentes são:

- **Fotoabsorção** $\tau$ — um fóton é absorvido e ejeta um elétron ligado. Ela domina em baixa energia, caindo aproximadamente como $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ entre as bordas. A ejeção de um elétron de camada interna pode levar à [fluorescência](fluorescence.md).
- **Espalhamento Rayleigh (coerente)** : espalhamento elástico por elétrons ligados, relacionado ao fator de forma coerente $F(q)$.
- **Espalhamento Compton (incoerente)** : espalhamento inelástico por elétrons fracamente ligados, relacionado à função incoerente $S(q)$; sua parcela na atenuação cresce com a energia do fóton. O fóton espalhado tem seu comprimento de onda deslocado em

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

As **bordas de absorção** são os aumentos abruptos de $\tau$ quando a energia do fóton ultrapassa a energia de ligação de uma camada ($K$, $L_3$, …). A **razão de salto** é o fator pelo qual $\mu/\rho$ aumenta ao cruzar a borda. O **coeficiente mássico de absorção de energia** $\mu_\text{en}/\rho$ é a parte de $\mu/\rho$ que deposita energia localmente (excluindo a energia carregada pelos fótons espalhados e fluorescentes).

### Refração, ângulo crítico e SLD

O índice de refração de raios X de um sólido é **ligeiramente menor que 1**, escrito como

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

onde $n_i$ é a densidade numérica do elemento $i$ e $r_e$ o raio clássico do elétron. $\mu_\text{abs}$ é a parte absortiva da atenuação (vinculada a $f''$); ela não precisa ser igual ao $\mu$ total acima, que também contém o espalhamento Rayleigh e Compton. Quando $\delta>0$, os raios X sofrem **reflexão externa total** para ângulos rasantes abaixo do pequeno **ângulo crítico** $\alpha_c$ dado por

$$\alpha_c \simeq \sqrt{2\delta}.$$

A absorção reduz a refletividade para valores inferiores a 1. Logo acima de uma borda de absorção, $\delta$ pode se tornar negativo; nesse caso não há ângulo crítico e o ReciPro não indica nenhum. A parte real da **densidade de comprimento de espalhamento**, $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$, fixa $\delta$ e é o análogo de raios X da SLD de nêutrons usada em refletometria. O ângulo crítico $\alpha_c$ aparece como **θc** na tabela da aba.

---

## Elétrons — espalhamento, desaceleração e alcance

Um elétron rápido em um sólido é **espalhado** (mudando de direção) e **perde energia** continuamente.

### Espalhamento elástico e livre caminho médio

A seção de choque elástica $\sigma_\text{el}$ mede com que facilidade um único átomo espalha elasticamente o elétron. O ReciPro usa uma tabela de seções de choque **NIST Mott** (uma solução por ondas parciais da equação relativística de Dirac no potencial atômico blindado) para **50 eV – 36.4 keV**. Fora desse intervalo, ou para elementos não presentes na tabela, ele recorre à aproximação de **Rutherford blindado**. As duas não precisam se conectar de forma perfeitamente suave na fronteira. A seção de choque total é a integral angular da diferencial,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

onde o parâmetro de blindagem $\eta$ evita a divergência da seção de choque de Rutherford no espalhamento para a frente. Os dois métodos tratam o elétron de forma relativística. A partir da seção de choque,

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

fornecem o coeficiente de espalhamento macroscópico e o **livre caminho médio elástico** — a distância média entre eventos elásticos.

### Poder de freamento e perdas inelásticas

A energia é perdida principalmente em excitações eletrônicas (ionização, plasmons). O **poder de freamento** é definido como uma grandeza positiva,

$$S(E) = -\frac{dE}{ds} > 0,$$

onde $s$ é o **comprimento percorrido** ao longo da trajetória, não a variável de espalhamento $\sin\theta/\lambda$. O gráfico do poder de freamento mostra este $S$. Em energias de keV, ele segue aproximadamente a forma de **Bethe**

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

com $J$ a **energia média de excitação** do sólido. O ReciPro calcula o poder de freamento por colisões dos elétrons com a **fórmula relativística de Bethe**, substituindo $J$ por $J' = J/(1 + kJ/E)$ segundo **Joy–Luo (1989)** ($k = 0.0299\ln Z + 0.7307$, com $E$ e $J$ em keV). O **livre caminho médio inelástico** (IMFP) é a distância média entre colisões inelásticas; o ReciPro o avalia a partir da fórmula preditiva **TPP-2M**,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

com $E$ em eV, $\lambda_\text{in}$ em Å, $E_p$ a **energia de plasmon**, e os parâmetros $\beta_\text{T},\gamma_\text{T},C,D$ construídos a partir de $E_p$, da densidade, do gap de banda e do número de elétrons de valência.

### Dois tipos de alcance

- **Alcance CSDA** : o comprimento total do trajeto percorrido enquanto o elétron desacelera, obtido pela integral do inverso do poder de freamento em relação à energia (aproximação de desaceleração contínua):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(Abaixo do corte de baixa energia $E_\text{cut}$, a forma de Bethe acima não mais se aplica.)

- **Alcance de Kanaya–Okayama** : uma estimativa empírica da **profundidade de penetração** (não do comprimento do caminho) que leva em conta as mudanças de direção causadas pelo espalhamento:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## Nêutrons — seção de choque macroscópica e a lei 1/v

Para nêutrons, o ReciPro calcula a atenuação a partir das **seções de choque nucleares** de elementos de composição isotópica natural e não a traça em função da energia. O feixe é atenuado pela seção de choque total macroscópica, a soma das partes coerente, incoerente e de absorção:

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

com comprimento de atenuação $1/\Sigma_\text{total}$. Para a maioria dos nuclídeos, a seção de choque de absorção é inversamente proporcional à velocidade $v$ do nêutron (a **lei 1/v**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

Alguns absorvedores fortes (Cd, Sm, Eu, Gd) têm **ressonâncias** de baixa energia que violam a lei 1/v. Se algum desses elementos estiver presente, o ReciPro marca a seção de choque média de absorção com um asterisco. A **densidade de comprimento de espalhamento** coerente, $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$, é o análogo de nêutrons da SLD de raios X acima.

---

## Penetração em um relance

Os três feixes sondam profundidades muito diferentes:

| Feixe | Amostra típica | Comprimento de atenuação típico ou espessura útil da amostra | Grandezas relevantes |
|---|---|---|---|
| Raios X (≈8 keV) | pó / monocristal | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| Elétrons (≈200 keV) | Lâmina para MET | 10–100 nm (exemplo de espessura adequada para uma lâmina de MET) | Livre caminho médio elástico e perda inelástica |
| Nêutron (térmico) | volume, tamanho de cm | 1–10 cm | $\Sigma_\text{total}$ |

---

## Veja também

- [Fatores de espalhamento atômico](scattering-factor.md) — a separação $F(q)$/$S(q)$ por trás de Rayleigh/Compton, e a relação de Mott–Bethe (um modelo diferente das seções de choque de Mott do NIST usadas acima).
- [Fluorescência](fluorescence.md) — a relaxação que se segue à fotoabsorção de raios X.
- [3. Interação do feixe](../../3-beam-interaction.md) — a aba *Atenuação & Transporte*.
- [8. Trajetórias eletrônicas](../../8-electron-trajectory.md) · [12. Simulação EBSD](../../12-ebsd-simulation.md) — onde os alcances dos elétrons são usados.
