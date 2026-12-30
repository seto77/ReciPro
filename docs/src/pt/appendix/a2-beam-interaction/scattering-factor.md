# Fatores de espalhamento atômico

O **fator de espalhamento atômico** (ou *fator de forma*) mede quão intensamente um único átomo espalha o feixe incidente em função da variável de espalhamento $s=\sin\theta/\lambda$. As três radiações interagem com partes completamente diferentes do átomo, de modo que seus fatores de espalhamento têm magnitudes, unidades e dependência angular distintas.

=== "X-ray"
    ![Fatores de espalhamento — raios X](../../../assets/cap-pt-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Fatores de espalhamento — elétron](../../../assets/cap-pt-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Fatores de espalhamento — nêutron](../../../assets/cap-pt-auto/FormBeamInteraction-neutron-scattering.png)

---

## Raios X — espalhamento pela nuvem eletrônica

Os raios X são espalhados pelos **elétrons** do átomo. Um único elétron livre espalha com a seção de choque diferencial clássica de **Thomson**, definida pelo raio clássico do elétron $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$:

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

Os elétrons do átomo estão distribuídos no espaço com densidade numérica $\rho_e(\mathbf r)$, e o fator de espalhamento atômico é a **transformada de Fourier** dessa densidade. A seção de choque atômica é então a seção de choque de um único elétron escalada por $|f_0|^2$:

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- Na direção para frente ($s\to 0$) todo elétron espalha em fase, de modo que $f_0(0) = Z$, o número atômico. O fator é expresso em **unidades de elétron** (múltiplos da amplitude de Thomson).
- À medida que $s$ aumenta, o espalhamento de diferentes partes da nuvem fica fora de fase e $f_0(s)$ decai. A contribuição dos elétrons difusos, externos e de valência, cai rapidamente; os elétrons de caroço fortemente ligados continuam contribuindo até $s$ elevados.

Na prática, $f_0(s)$ é aproximado por uma soma de gaussianas (a forma analítica de **Waasmaier–Kirfel** que o ReciPro utiliza),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

em que os coeficientes são tabulados para $s$ em Å⁻¹, de modo que cada $b_i$ tem unidades de Å².

### Dispersão anômala (ressonante)

A imagem da transformada de Fourier pressupõe que os elétrons espalham como se estivessem livres. Quando a energia do fóton se aproxima de uma **borda de absorção**, os elétrons ligados respondem de forma ressonante e surgem dois termos de correção dependentes da energia:

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : correção de dispersão real (reduz a contagem efetiva de elétrons próximo a uma borda).
- $f''(E)$ : parte imaginária, máxima logo acima de uma borda.

Os dois são ligados pela causalidade (as relações de **Kramers–Kronig**), e o **teorema óptico** liga $f''$ à seção de choque de fotoabsorção:

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Aqui $\sigma_\text{abs}$ é essencialmente a parte de **fotoabsorção** da atenuação, sem os termos de Rayleigh/Compton (veja [Atenuação & transporte](attenuation-transport.md)).

O ReciPro avalia $f'$ e $f''$ na energia atual com a biblioteca **xraylib** incluída e os lista na tabela com $f'' > 0$. Sob a convenção de fase $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ do ReciPro, o fator complexo que entra no fator de estrutura é $f_0 + f' - i f''$ (o $+i f''$ escrito acima pertence à convenção oposta, $e^{+2\pi i}$). Veja [Fator de estrutura](structure-factor.md).

---

## Elétrons — espalhamento pelo potencial eletrostático

Um elétron rápido é espalhado pelo **potencial eletrostático** $V(\mathbf r)$ do átomo — a combinação do núcleo positivo e da nuvem eletrônica negativa. O fator de espalhamento eletrônico $f_e$ é a transformada de Fourier desse potencial, que a equação de Poisson vincula ao fator de raios X. O resultado é a **relação de Mott–Bethe**:

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

O prefator $C_\text{MB}$ depende do sistema de unidades e de se $s$ ou $Q$ é usado. Para $s$ em Å⁻¹ e $f_e$ em Å,

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

com um $\times 0.1$ adicional quando o ReciPro reporta $f_e$ em nm, e um fator relativístico $\gamma$ extra (abaixo) no potencial dinâmico. Para o espalhamento elástico, o ReciPro não avalia esta relação diretamente; ele usa as formas ajustadas de Peng / Kirkland / 8 gaussianas abaixo. O potencial de absorção (TDS) usa a relação diretamente em $s$ alto (veja o [potencial de absorção no Apêndice A3](../a3-bloch-wave/calculation.md)).

O numerador $Z - f_0$ é a **diferença** entre a carga nuclear $Z$ e a nuvem eletrônica de blindagem $f_0$.

- **Magnitude.** Por causa do fator $1/s^2$, $f_e$ é muito mais direcionado para frente do que o $f_0$ de raios X. É por isso que a difração de elétrons é dominada por reflexões de baixa ordem e que o espalhamento dinâmico (múltiplo) é relevante — veja o [Apêndice A3](../a3-bloch-wave/index.md).
- **Limite de pequeno ângulo.** Para um átomo *neutro*, tanto $Z-f_0\to 0$ quanto $s^2\to 0$, de modo que $f_e(0)$ é finito. Para um **íon**, a cauda coulombiana de longo alcance faz $f_e$ divergir quando $s\to 0$; trate com cuidado os valores nos menores ângulos.
- **Correção relativística.** O comprimento de onda usa a forma relativística $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, e o potencial de interação carrega o fator relativístico $\gamma = 1 + eU/m_0c^2$. O ReciPro aplica essa correção ao formar o potencial dinâmico.

O ReciPro oferece quatro fontes para $f_e(s)$:

- **Peng** : um ajuste de cinco gaussianas, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, para átomos neutros e íons comuns. O ReciPro usa os coeficientes para $s \le 2$ Å⁻¹ (Peng et al. 1996; para átomos neutros, ITC Vol. C, Table 4.3.2.2), que ficam bem abaixo do $f_e$ real além de $s \approx 2{,}5$ Å⁻¹.
- **Kirkland** : um ajuste misto lorentziana + gaussiana, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **Sua variável independente é $q = 2s = 1/d$, não $s$** ($q$ em Å⁻¹). O termo lorentziano do caroço estende o ajuste a valores maiores de $s$, o que convém a HRTEM/STEM.
- **Temari** : não é um ajuste, mas uma tabela calculada a partir de primeiros princípios (cálculo de campo autoconsistente de Dirac completo com a aproximação KLI da troca exata; Temari dataset-factors v2.0.0, CC-BY-4.0). Uma soma de gaussianas decai mais rapidamente que o $f_e \propto s^{-2}$ real em $s$ alto, de modo que seu erro pode se tornar grande além de $s \approx 3$ Å⁻¹. A tabela não tem esse erro e pode servir de referência para verificar um ajuste. **Apenas átomos neutros Z = 1–86**; não carrega o $\gamma$ relativístico.
- **8-Gaussians** : um ajuste de oito termos, adequado a reflexões que alcançam $s$ muito alto.

Os três ajustes concordam bem em $s$ baixo; as diferenças aparecem para elementos pesados em ângulos grandes.

!!! note "O que o ReciPro usa"
    Para o espalhamento elástico de átomos neutros, os cálculos cinemáticos e dinâmicos de difração de elétrons usam **Kirkland** por padrão. Os fatores de espalhamento iônicos usam **Peng**. Por padrão, os cálculos dinâmicos tratam os átomos como neutros mesmo quando há cargas iônicas atribuídas.

---

## Nêutrons — espalhamento pelo núcleo

Os nêutrons térmicos não têm carga e interagem com a matéria principalmente por meio da **força nuclear forte**. Seu alcance (femtômetros) é desprezível em comparação com o comprimento de onda do nêutron (ångströms), de modo que a interação é representada pelo **pseudopotencial de Fermi**, uma fonte pontual cuja intensidade é o comprimento de espalhamento $b$:

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Como o centro espalhador é pontual, $b$ é **independente de $s$**. Por isso, a aba **Fatores de dispersão** não desenha nenhuma curva para nêutrons e, em vez disso, exibe uma tabela de comprimentos de espalhamento.

- $b$ é uma propriedade do **nuclídeo**, não da configuração eletrônica. Varia irregularmente de elemento para elemento (e entre isótopos) e pode ser **negativo** (por exemplo, ¹H, Ti, Mn). Esta é a base do contraste de nêutrons (átomos leves próximos a pesados, marcação isotópica).
- **Coerente vs. incoerente.** Um elemento real é uma mistura de isótopos e estados de spin nuclear com diferentes $b$. A separação $b = \langle b\rangle + \delta b$ resulta em uma parte coerente (da média) e uma parte incoerente (da dispersão):

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  A parte coerente produz a difração de Bragg e entra no fator de estrutura; a parte incoerente é um fundo quase isotrópico (grande para ¹H, a razão da deuteração).

!!! note "Valores tabelados"
    Os valores de $b_\text{coh}$ e das seções de choque de espalhamento coerente e incoerente nesta aba são tabelados para elementos de composição isotópica natural. Para absorvedores ressonantes, $\sigma_\text{coh}$ pode diferir da estimativa simples $4\pi|b_\text{coh}|^2$. O espalhamento magnético de nêutrons não é modelado aqui.

---

## Veja também

- [Índice — geometria e a variável $s$](index.md)
- [Fator de estrutura](structure-factor.md) — como esses fatores se combinam ao longo de uma célula unitária.
- [3. Interação do feixe → aba Fatores de dispersão](../../3-beam-interaction.md#scattering-factors-tab)
