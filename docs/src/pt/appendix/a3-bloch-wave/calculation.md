# Cálculo dinâmico (núcleo comum)

Os simuladores de difração e de imagem do ReciPro compartilham um **núcleo dinâmico de espalhamento de ondas de Bloch (Bethe)** comum, descrito nesta página (potencial do cristal, termos de Debye–Waller e de absorção, o problema de autovalores, os coeficientes de transmissão e as intensidades). Os protocolos específicos de cada método se baseiam neste núcleo:

- [SAED de feixe paralelo](#parallel-beam-saed)
- [Formação da imagem HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Para a teoria subjacente (equação de Schrödinger, teorema de Bloch, equação dinâmica de Bethe, o problema de autovalores e as definições da esfera de Ewald), veja [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md).

---

## Constantes

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : fator de correção relativística; $E$ : tensão de aceleração; $m_0$, $m$ : massa de repouso e massa relativística do elétron.
- $\Omega$ : volume da célula unitária.
- $k_{vac}$ : número de onda do elétron no vácuo.

---

## Potencial do cristal para o espalhamento elástico

Adotamos a convenção de fase do Apêndice A2. Para a linha $\mathbf g$ e a coluna $\mathbf h$, as expressões a seguir usam $\mathbf g-\mathbf h$. A implementação passa a diferença oposta, $\mathbf h-\mathbf g$, e usa sinal positivo no expoente. Sendo $o_k$ a ocupação do átomo $k$ na posição $\mathbf r_k$, o coeficiente de Fourier do potencial elástico do cristal é

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

onde o modelo padrão para o **fator de espalhamento atômico** dos átomos neutros é o de Kirkland. Para $q_K=|\mathbf g|=2s$ e coeficientes $a_i,b_i,c_i,d_i$ específicos de cada elemento, temos

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Os coeficientes de Kirkland usam $q_K$ em Å⁻¹ e fornecem $f_k$ em Å. O ReciPro converte os comprimentos para nm no cálculo. A aproximação de Peng com cinco gaussianas (a parte finita para íons) é dada por

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

e $T_k$ é o **fator de Debye–Waller (temperatura)**. Para um fator de temperatura isotrópico $M_k$,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

e para um tensor anisotrópico de deslocamento atômico $\mathbf U$,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

com a forma quadrática

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

As componentes cartesianas de $\mathbf g$ são obtidas a partir dos vetores da base recíproca e dos índices de Miller:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    Os valores $U_{\mathbf g}$ exibidos na tabela **Detalhes dos pontos** do simulador de difração são os valores brutos *antes* da aplicação do fator relativístico $\gamma$.

---

## Potencial de absorção (espalhamento térmico difuso)

O potencial imaginário (de absorção) que leva em conta o espalhamento térmico difuso (TDS) é

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

com o **fator de espalhamento de absorção** — uma integral que convolve o fator de espalhamento elástico $f_e$ sobre a esfera de Ewald:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Aqui $\mathbf K$ é o vetor de onda *espalhado*, que percorre a esfera $|\mathbf K| = k_{vac}$ com elemento de ângulo sólido $\mathrm d\Omega$, e $\mathbf K-\mathbf k_{vac}$ é, portanto, o vetor de espalhamento dessa direção. De forma equivalente, os dois argumentos são $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ e $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$, que é a forma que o ReciPro avalia. O ReciPro avalia esta integral numericamente por quadratura de Gauss–Legendre (o integrando tem um pico agudo para a frente, então o ângulo polar é dividido em intervalos geométricos do módulo do vetor de espalhamento para resolvê-lo). Para a TDS coletada por um detector anular de STEM, ou a TDS retroespalhada em EBSD, **o mesmo integrando** é integrado sobre a faixa angular do detector (um anel ou o hemisfério traseiro).

!!! note "Átomos com parâmetros de deslocamento anisotrópicos"
    A absorção no problema de autovalores usa a forma local da integral acima, em que $\mathbf g$ e $\mathbf h$ são substituídos por $\pm\mathbf G/2$ com $\mathbf G=\mathbf g-\mathbf h$, de modo que ela depende apenas de $\mathbf G$; nela, $M_k$ é um escalar. Para átomos com um tensor de deslocamento anisotrópico $\mathbf U_k$, os cálculos de feixe paralelo (SAED), HRTEM, precessão (PED), CBED e STEM usam, em vez disso, o tensor para cada vetor de espalhamento. A contribuição do átomo $k$, incluindo seu fator de Debye–Waller, é

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    O valor depende da direção do feixe, além de $\mathbf G$. Em PED, ele é calculado para cada direção do feixe; o $U'_g$ mostrado para as reflexões médias é o valor no eixo de precessão. Em CBED a direção do feixe muda dentro do disco: o valor é calculado em nós espaçados de 8 mrad em torno da direção interna do feixe no centro do disco e interpolado bilinearmente para cada direção (em testes a 20 e 200 keV com semiângulos de até 30 mrad, a diferença RMS relativa das intensidades das reflexões em relação a um cálculo direção por direção foi inferior a 0,001 %). As direções a mais de 60° do centro do disco, e todas as direções quando a tabela de nós excederia 1 GiB, são calculadas diretamente. O $U'_g$ dos **Detalhes dos pontos** em CBED é o valor no centro do disco. A seleção de feixes com dressed tail em CBED mantém a absorção anterior. No método **Por direção** do STEM, os mesmos nós em torno da direção interna do feixe no centro da sonda dão a absorção para a propagação de cada direção do feixe convergente (num teste com quartzo [123] a 20 keV e semiângulo de 15 mrad, as imagens diferiram menos de 0,0001 % de um cálculo direção por direção). O método **Matriz comum** do STEM não usa esse potencial de absorção (veja [Cálculo STEM](stem.md#shared-matrix)). O núcleo do detector do sinal TDS anular também usa o tensor para cada vetor de espalhamento (a v.4.957 e anteriores usavam o escalar $M_k$ na direção de $\mathbf G$). No núcleo de ionização de EDX, os deslocamentos entram apenas pelo fator de Debye–Waller de $\mathbf G$, de modo que o escalar na direção de $\mathbf G$ é exato. Quando **Opções ▸ Usar o tensor de deslocamento completo na absorção** está desativado, usa-se em toda a integral o escalar $M_k$ na direção de $\mathbf G$, como na absorção da v.4.954 e anteriores (CBED e STEM: v.4.955 e anteriores); no método **Por direção** do STEM, o núcleo do detector passa então a ter também a forma da v.4.957 e anteriores. Essa forma não é a variância de um potencial deslocado termicamente, de modo que a matriz de absorção pode ter autovalores negativos não físicos para átomos fortemente anisotrópicos. A opção não atua nos outros cálculos (EBSD, ALCHEMI, linhas de Kikuchi, o núcleo de ionização de EDX do STEM e o método **Matriz comum** do STEM, que sempre usa os tensores de deslocamento) nem no $U'_g$ dos **Detalhes dos pontos** cinemáticos; o refinamento dinâmico do Spot ID usa o cálculo CBED e segue a opção. Cristais em que os parâmetros de deslocamento de todos os sítios são isotrópicos dão os mesmos valores nos dois casos.

O fator elástico $f_{e,k}$ do integrando vem de duas fontes. Para **átomos neutros com $Z = 1\text{–}86$**, é, para $0 \le s \le 6$ Å⁻¹, o $f_e$ de primeiros princípios do **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); veja a [página do fator de espalhamento](../a2-beam-interaction/scattering-factor.md)), e além de $s = 6$ Å⁻¹ a **relação de Mott–Bethe** avaliada diretamente com o fator de raios X de Waasmaier–Kirfel $f_0(s)$; **a parte além de 6 Å⁻¹ não é um valor do Temari**. As duas são unidas em $s = 6$ Å⁻¹ sem ajuste de valores (o salto ali é de 0,005–0,041 % para Si, Fe e Au). Para $Z = 87\text{–}98$, que o dataset-factors v2.0.0 não cobre, a parte de $s$ baixo é o **ajuste de 5 gaussianas de Peng**, misturado suavemente com a mesma cauda de Mott–Bethe entre $1{,}5$ e $2{,}5$ Å⁻¹. Os átomos aos quais se atribui um íon também usam aqui o fator do átomo neutro, mesmo com **Opções ▸ Usar fatores de dispersão iônicos** ativado na janela principal: essa opção altera apenas os coeficientes elásticos $U_g$. A cauda é necessária porque uma soma gaussiana decai rápido demais além de $s \gtrsim 2$ Å⁻¹ (caudas gaussianas desaparecem exponencialmente, enquanto o verdadeiro $f_e$ tem uma cauda $1/s^2$), o que subestimaria o retroespalhamento em muitas ordens de grandeza em $s$ da ordem de $k_{vac}$ (cerca de 40 Å⁻¹ a 200 kV). $f_0(s)$ é limitado a $[0, Z]$, porque algumas formas ajustadas divergem fora de sua faixa de ajuste.

!!! note "Quanto pesa a cauda de Mott–Bethe"
    A parte além de $s = 6$ Å⁻¹ contribui com 1,5–4,7 % de $f'(0)$ (80–300 kV, $B = 0{,}3\text{–}1{,}0$ Å², Si/Fe/Au, $|\mathbf g|/2 \le 25$ nm⁻¹; 1,3–3,7 % a 20 kV). Trocar o modelo da cauda altera $f'$ em apenas 0,04–0,43 % de $f'(0)$. Usar o Temari abaixo de 6 Å⁻¹ em vez do ajuste de Peng misturado suavemente com a cauda de Mott–Bethe em 1,5–2,5 Å⁻¹ altera $f'$ em 0,06–0,27 % de $f'(0)$, e os observáveis simulados (CBED, STEM, HRTEM) em no máximo 0,45 % (norma L2 relativa; Si, Au, quartzo, grafite e Fe₃O₄; 80–300 kV; $B = 0{,}3\text{–}1{,}0$ Å²; STEM e HRTEM a 10 e 20 nm, CBED a 20–100 nm). As tabelas do Temari são valores calculados publicados sem limite de erro certificado (`certification_status = not_certified`).

!!! note
    Para uma soma pura de gaussianas em $f_e$, a integral admite uma solução analítica em forma de soma dupla de gaussianas, usada nas versões anteriores do ReciPro como fator de espalhamento de absorção. Essa fórmula não se aplica ao $f_e$ atual, com sua cauda em valores altos de $s$. Por isso, o ReciPro usa quadratura numérica, validada por comparação com o resultado analítico para uma soma pura de gaussianas.

Os coeficientes $U^{C}$ e $U'$ são os elementos da matriz de estrutura $\mathbf A$ no [Apêndice A3](index.md).

---

## Da solução de autovalores à intensidade difratada

A diagonalização da matriz de estrutura (veja o [Apêndice A3](index.md)) fornece os autovalores $\lambda^{(j)}$ e as amplitudes das ondas de Bloch $C_{\mathbf g}^{(j)}$. As amplitudes de onda na superfície de saída — os **coeficientes de transmissão** $T_{\mathbf g}$ — para a espessura da amostra $t$ são

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

ou, componente a componente,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : os coeficientes de ponderação (excitação) de cada onda de Bloch, fixados pela condição de contorno na superfície de entrada.
- $t$ : espessura da amostra.

A intensidade difratada do feixe $\mathbf g$ é então

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Cálculo de SAED de feixe paralelo { #parallel-beam-saed }

A SAED comum (difração de elétrons de área selecionada) é tratada como **difração de feixe paralelo** com uma única direção de incidência. Diferentemente do CBED, ela não varre muitos pontos $\mathbf K$ dentro de uma abertura convergente. A orientação atual do cristal e a tensão de aceleração definem um vetor de onda incidente $\mathbf k_0$, e o ReciPro avalia a posição e a intensidade de cada reflexão $\mathbf g$ para essa condição.

O cálculo pode ser organizado da seguinte forma.

1. Use a orientação do cristal, a tensão de aceleração, o comprimento de onda, o comprimento de câmera e a geometria do detector para definir o vetor de onda incidente no vácuo $\mathbf k_{vac}$ e o plano do detector.
2. Aplique a correção de refração a partir do potencial interno médio $U_0$ e obtenha o vetor de onda de referência do cristal $\mathbf k_0$.
3. Enumere os vetores candidatos da rede recíproca $\mathbf g$ e avalie sua distância à esfera de Ewald por meio de grandezas como $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ e o erro de excitação $S_g$.
4. Calcule a intensidade de cada reflexão usando o modo de intensidade selecionado.
5. Projete a direção de $\mathbf k_0+\mathbf g$ sobre o plano do detector e desenhe-a como um ponto de difração.

O modo SAED do ReciPro oferece principalmente os seguintes modelos de intensidade.

| Modo | Cálculo | Uso típico |
|------|-------------|-------------|
| Apenas erro de excitação | Estima a intensidade apenas a partir de quão próxima a reflexão está da esfera de Ewald. Os fatores de estrutura não são usados. | Verificações rápidas de posições de pontos e da geometria do eixo de zona. |
| Cinemática + erro de excitação | Usa $\lvert F_{\mathbf g}\rvert^2$ junto com o amortecimento pelo erro de excitação. O espalhamento múltiplo não é incluído. | Amostras finas, difração fraca e verificações de regras de extinção. |
| Teoria dinâmica | Usa o núcleo de ondas de Bloch desta página para obter $T_{\mathbf g}(t)$ e define $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$. | Dependência da espessura, espalhamento múltiplo e reflexões fortes de difração de elétrons. |

Os modos de exibição dos pontos da rede recíproca, como seções transversais de esfera sólida e pontos gaussianos, controlam principalmente o perfil de desenho. No modo de teoria dinâmica, a intensidade física da reflexão é determinada pelo valor de onda de Bloch $|T_{\mathbf g}|^2$, e essa intensidade é então atribuída ao perfil de exibição escolhido.

A PED pode ser vista como a integração deste cálculo de SAED de feixe paralelo sobre as direções de precessão, enquanto o CBED pode ser visto como a disposição de muitas direções de incidência dentro dos discos de difração.

---

## Potencial interno médio e refração

Quando o elétron entra no cristal a partir do vácuo, o potencial interno médio $U_0$ altera ligeiramente o vetor de onda de referência dentro do cristal. A componente paralela à superfície é fixada pela condição de contorno, de modo que o vetor de onda no vácuo $\mathbf k_{vac}$ e o vetor de onda de referência do cristal $\mathbf k_0$ podem ser escritos como

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

onde $x$ é a correção ao longo da normal à superfície. Ela é obtida de

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Este $\mathbf k_0$ refratado é usado ao avaliar $P_g$, $Q_g$, os erros de excitação e a matriz de estrutura $\mathbf A$ na [página de visão geral](index.md). O potencial de absorção também possui uma componente $\mathbf g=\mathbf 0$, $U'_0$, que atua como uma atenuação média comum para as ondas que se propagam através do cristal.

---

## Seleção de feixes

O cálculo de ondas de Bloch não pode incluir infinitos vetores da rede recíproca, portanto o ReciPro seleciona um conjunto finito de feixes $\{\mathbf g\}$. A grandeza de ordenação é

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

e os feixes com $R_{\mathbf g}$ menor são incluídos primeiro. Isso favorece feixes com vetores da rede recíproca curtos que também estão próximos da esfera de Ewald.

A ordenação é aplicada a um conjunto limitado de candidatos: no máximo cerca de $8N$ reflexões que satisfazem um critério de proximidade à esfera de Ewald, coletadas a partir da origem para fora. Os $N$ feixes incluem o feixe incidente, e, por padrão, os feixes cujas pontuações empatam dentro de uma tolerância no limite de seleção são incluídos em conjunto. Assim, o número de feixes pode ultrapassar $N$. Aumentar $N$ eleva o limite do número de candidatos, mas não relaxa o critério de proximidade; por isso, comparar diferentes $N$ não mostra o efeito desse critério. Descrever o mesmo cristal com outra célula (por exemplo, uma célula F como P1) muda tanto o critério quanto a busca, e pode mudar a base. O STEM usa outra regra; veja [9.2. Simulação STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Em cálculos práticos, é importante verificar quanto a intensidade ou a imagem muda à medida que o número solicitado de ondas de Bloch é aumentado. Condições de eixo de zona fortes e padrões CBED com detalhes de linhas HOLZ podem exigir várias centenas de feixes, enquanto condições fora do eixo de zona podem convergir com menos feixes.

---

## Escolha do solucionador

Depois que o conjunto finito de feixes é escolhido, o ReciPro usa principalmente duas maneiras equivalentes de obter os coeficientes de transmissão.

| Método | Característica | Usado em |
|--------|---------|-------------|
| Método de autovalores | Diagonaliza a matriz de estrutura $\mathbf A$ e obtém os autovalores $\lambda^{(j)}$ e os autovetores $C_{\mathbf g}^{(j)}$. A dependência da espessura é então avaliada por meio de $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI e EBSD; STEM com **Por direção**; CBED com **Solucionador** definido como **Eigenproblem** |
| Método da exponencial de matriz | Avalia diretamente a matriz de espalhamento $\exp(2\pi i\mathbf A t)$ sem usar explicitamente uma decomposição em autovalores. | CBED com **Solucionador** definido como **Auto** (padrão) ou **Matrix exponential** |

Ambos os métodos resolvem a mesma equação de Bethe. O método usado depende do tipo de cálculo; só no CBED é possível escolhê-lo, em **Solucionador**. A biblioteca nativa é usada quando está disponível; caso contrário, usam-se rotinas gerenciadas .NET e, nesse caso, **Auto** usa no CBED o método de autovalores. O STEM com **Matriz comum** (padrão) não usa nenhum dos dois métodos: as ondas passam pelas camadas de átomos, uma após a outra (veja [Métodos de cálculo](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Verificações de convergência

Para cálculos dinâmicos, verificar se a base é grande o suficiente é tão importante quanto a própria fórmula. Um diagnóstico útil é a variação relativa quando a contagem de feixes é aumentada de $N-\Delta N$ para $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Para STEM, verifique isso junto com a configuração do ângulo do detector. Para CBED, inspecione os interiores dos discos e as linhas HOLZ. Para EBSD, compare também as larguras das bandas de Kikuchi e o fundo no master pattern. Isso conecta a convergência numérica com as características físicas visíveis no resultado simulado.

---

## Veja também

- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md)
- [7.1. Simulação de SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulação de CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulador de difração](../../7-diffraction-simulator/index.md)
