# Cálculo de EBSD

O EBSD (difração de elétrons retroespalhados) usa o mesmo núcleo de Bethe/ondas de Bloch que CBED e STEM, mas o problema é formulado de maneira diferente. CBED e STEM são **problemas de feixe incidente**: uma onda eletrônica entra na amostra a partir do exterior e a onda de saída é calculada. O EBSD é um **problema de direção de saída**: elétrons espalhados no interior da amostra saem pela sua superfície, e o cálculo pergunta quanta intensidade retroespalhada sai em cada direção.

O ReciPro converte esse problema de direção de saída em um problema de feixe incidente por meio do teorema da reciprocidade. Ele primeiro calcula um **master pattern** no espaço de direções e, em seguida, pondera-o com as distribuições de profundidade / energia / direção de Monte Carlo e projeta-o segundo a geometria do detector para formar o padrão no detector.

---

## Reformulação com o teorema da reciprocidade

Calcular diretamente a amplitude de um ponto-fonte interno $\mathbf r_n$ para uma direção externa $\widehat{\mathbf s}$ exigiria um problema de espalhamento separado para cada ponto-fonte, o que não é prático.

Pelo teorema da reciprocidade, essa amplitude é igual à amplitude, em $\mathbf r_n$, de uma onda recíproca incidente a partir da direção externa $-\widehat{\mathbf s}$, que é uma solução comum de Bethe/ondas de Bloch. Escrevendo a onda recíproca como $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, a intensidade de EBSD na direção $\widehat{\mathbf s}$ para fontes locais mutuamente incoerentes é dada por

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

onde $\sigma_n(E,z)$ é o peso para o espalhamento inelástico próximo à posição atômica $\mathbf r_n$ no canal de retroespalhamento na energia $E$ e profundidade $z$. Os termos de fonte são somados como intensidades porque se supõe que o espalhamento inelástico destrói a relação de fase entre diferentes posições de fonte.

---

## Master Pattern

O master pattern de EBSD armazena em uma grade de direções a contribuição da difração dinâmica específica do cristal na expressão acima. Para fontes locais de retroespalhamento, a intensidade acumulada até um comprimento de trajeto $t$ na direção de saída é

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

onde $u$ é a distância à superfície medida ao longo da direção de saída. A fonte local de retroespalhamento na posição atômica $\mathbf r_n$ tem peso

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

onde $k_{vac}$ é o número de onda do elétron no vácuo, $\gamma_{\mathrm{rel}}$ é o fator de correção relativística, $\Omega$ é o volume da célula unitária e $\mathrm{occ}_n$ é a ocupação. Para obter o fator de espalhamento de absorção $f'_{n,\mathrm{back}}(\mathbf 0)$ em $\mathbf g=\mathbf h=\mathbf 0$, integra-se o espalhamento térmico difuso (TDS) sobre o hemisfério de retroespalhamento. O peso $w_n$ é expresso em nm⁻¹ e não inclui a distribuição de profundidade e energia obtida por Monte Carlo.

Na implementação, a onda de Bloch recíproca é avaliada em cada posição atômica:

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

O código então forma a matriz de pares de ondas de Bloch

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

e a integral analítica de espessura

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

de modo que o master pattern é avaliado como

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

No limite degenerado em que o denominador está próximo de zero, $\mathcal F_{jj'}(t)\to t$.

---

## Amostragem do espaço de direções

O ReciPro amostra o espaço de direções fixo ao cristal com uma projeção equiárea de Roşca–Lambert e armazena os hemisférios $+Z$ e $-Z$ como matrizes planas separadas. A amostragem equiárea reduz o viés de densidade entre os polos e o equador.

O master pattern depende da estrutura cristalina, da tensão de aceleração, do comprimento do trajeto, da energia, do modelo da fonte de retroespalhamento e do modelo de absorção. A geometria do detector, como o centro do padrão e a posição da tela, ainda não foi aplicada.

---

## Pesos de Monte Carlo e padrão no detector

O padrão de EBSD no detector é o master pattern ponderado pela distribuição de profundidade, energia e direção de saída dos elétrons retroespalhados. Representando o peso do intervalo de comprimento de trajeto $(t_{j-1},t_j]$ por

$$W_j(E;\widehat{\mathbf s})$$

e a direção no referencial do cristal correspondente ao pixel $\mathbf p$ do detector por $\widehat{\mathbf s}(\mathbf p)$, o modelo padrão de combinação fornece, antes das correções adicionais, a intensidade

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

expressa como uma soma discreta sobre as energias e os intervalos de comprimento de trajeto. Omitindo os argumentos de direção e energia, a média no intervalo é

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

A simulação de Monte Carlo acompanha o espalhamento elástico e inelástico, a perda de energia e a saída pela superfície da amostra. Para os elétrons retroespalhados, gera distribuições de profundidade, energia e direção de saída. **Profundidade da fonte (MC)** no simulador EBSD seleciona a definição da profundidade da fonte (veja [Parâmetros de simulação dinâmica](../../12-ebsd-simulation.md#parâmetros-de-simulação-dinâmica)). Se não houver registro do evento selecionado, usa-se o último evento de transporte. A energia é sempre a energia de saída.

### Profundidade da fonte e comprimento de trajetória

O master pattern para uma direção $\widehat{\mathbf s}$ é resolvido como uma onda plana que entra ao longo de $-\widehat{\mathbf s}$, tomando a superfície do cristal perpendicular a $\widehat{\mathbf s}$ para cada direção; sua coordenada de espessura $t$ é, portanto, medida ao longo da direção de saída. Já a profundidade da fonte $z$ fornecida pelo Monte Carlo é medida ao longo da normal da superfície inclinada da amostra. Com $\mu=\cos\chi$, onde $\chi$ é o ângulo entre a direção de saída e a normal à superfície, o comprimento de trajeto de uma fonte na profundidade $z$ até a superfície, ao longo da direção de saída, é

$$t=\frac{z}{\mu}$$

O ReciPro ajusta a distribuição de profundidade de cada bin de direção de saída e de cada energia com uma exponencial $\propto e^{-z/\lambda_z(E)}$ e a converte em cada pixel do detector, com o $\mu$ desse pixel, na distribuição de comprimentos de trajeto ($\lambda_t=\lambda_z/\mu$). Essa distribuição é normalizada dentro da matriz de profundidades e integrada sobre cada intervalo de espessura do master pattern. Na soma acima, o fator $W_j$ combina o peso desse intervalo com a distribuição de energia e direção de saída. Na saída rasante ($\mu$ pequeno), um elétron emitido à mesma profundidade percorre um trajeto mais longo. Com isso, as fatias mais espessas ganham peso.

Para o intervalo automático do comprimento de trajeto, veja [Fluxo de trabalho](../../12-ebsd-simulation.md#fluxo-de-trabalho).

---

## Modelos da fonte de retroespalhamento e de absorção

Ativar **Fonte não local** no simulador EBSD substitui a fonte local descrita acima por uma fonte não local. Para cada par de feixes, o ReciPro integra a contribuição de TDS sobre o hemisfério de retroespalhamento,

$$\pi/2\leq\theta\leq\pi$$

para formar a matriz $U'_{\mathrm{back}}$. Se $\boldsymbol\psi$ é o vetor das amplitudes dos feixes da onda recíproca, a intensidade por unidade de comprimento do trajeto é $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. A integral dessa intensidade ao longo do trajeto fornece o master pattern.

Quando **Absorção não local** está ativada, o potencial de absorção é tratado não apenas como $U'_{\mathbf g-\mathbf h}$, mas como uma forma não local que depende da direção e dos pares de feixes. A intensidade do master pattern geralmente difere no máximo 0,5 % da obtida com a forma local. Como a matriz de absorção é reconstruída para cada direção, o cálculo leva muito mais tempo.

---

## Parâmetros práticos

- **Número de feixes**: Poucos feixes perdem os detalhes das bandas de Kikuchi e a estrutura de bandas de HOLZ. Eixos de zona de baixos índices podem exigir várias centenas de feixes.
- **Matrizes de profundidade e energia**: Se forem mais grosseiras que a escala de variação do peso de Monte Carlo $W_j(E;\widehat{\mathbf s})$, a largura de banda dependente da energia e os efeitos de profundidade de canalização são suprimidos pela média.
- **Geometria do detector**: O centro do padrão, a distância da tela e a inclinação da amostra determinam o mapeamento $\widehat{\mathbf s}(\mathbf p)$, de modo que o detector pattern pode mudar mesmo quando o master pattern permanece inalterado.

## Veja também

- [Cálculo dinâmico (núcleo comum)](calculation.md)
- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md)
- [12. Simulação EBSD](../../12-ebsd-simulation.md)
