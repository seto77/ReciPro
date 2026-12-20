# Cálculo de EBSD

O EBSD (difração de elétrons retroespalhados) usa o mesmo núcleo de Bethe/ondas de Bloch que CBED e STEM, mas o problema é formulado de maneira diferente. CBED e STEM são **problemas de feixe incidente**: uma onda eletrônica entra na amostra a partir do exterior e a onda de saída é calculada. O EBSD é um **problema de direção de saída**: elétrons que sofreram espalhamento inelástico no interior da amostra emergem como elétrons retroespalhados, e o cálculo pergunta quanta intensidade sai em cada direção externa.

O ReciPro converte esse problema de direção de saída em um problema comum de feixe incidente por meio do teorema da reciprocidade. Ele primeiro calcula um **master pattern** no espaço de direções e, em seguida, combina esse master pattern com os pesos de Monte Carlo para profundidade / energia / direção e a geometria do detector para formar o detector pattern.

---

## Reformulação com o teorema da reciprocidade

Se a amplitude de um ponto-fonte interno $\mathbf r_n$ para uma direção externa $\widehat{\mathbf s}$ fosse calculada diretamente, seria necessário um problema de espalhamento separado para cada ponto-fonte. Isso não é prático.

O teorema da reciprocidade reescreve o problema da seguinte forma: a amplitude para que um elétron que parte de $\mathbf r_n$ apareça na direção de campo distante $\widehat{\mathbf s}$ é igual à amplitude, em $\mathbf r_n$, de uma onda recíproca incidente a partir da direção externa $-\widehat{\mathbf s}$. Essa onda recíproca é uma solução comum de Bethe/ondas de Bloch. Seja $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$ essa onda. Para fontes locais mutuamente incoerentes, a intensidade de EBSD na direção $\widehat{\mathbf s}$ é dada por

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

onde $\sigma_n(E,z)$ é o peso para o espalhamento inelástico próximo à posição atômica $\mathbf r_n$ no canal de retroespalhamento na energia $E$ e profundidade $z$. Os termos de fonte são somados como intensidades, não como uma soma de amplitudes coerente, porque se supõe que o espalhamento inelástico destrói a relação de fase entre diferentes posições de fonte.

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

O master pattern não é a própria imagem do detector; é uma distribuição de intensidade no espaço de direções fixo ao cristal. O ReciPro amostra esse espaço de direções com uma projeção equiárea de Roşca–Lambert e armazena os hemisférios $+Z$ e $-Z$ como matrizes planas separadas. A amostragem equiárea reduz o viés de densidade entre os polos e o equador.

Nesse estágio, o master pattern depende da estrutura cristalina, da tensão de aceleração, do comprimento do trajeto, da energia, do modelo da fonte de retroespalhamento e do modelo de absorção. A geometria do detector, como o centro do padrão e a posição da tela, ainda não foi aplicada.

---

## Pesos de Monte Carlo e padrão no detector

Para obter no detector um padrão de EBSD próximo ao experimental, é preciso ponderar o master pattern pelo número de elétrons retroespalhados que emergem para cada profundidade, energia e direção. Representando o peso de transporte do intervalo de comprimento de trajeto $(t_{j-1},t_j]$ por

$$W_j(E;\widehat{\mathbf s})$$

e a direção no referencial do cristal correspondente ao pixel $\mathbf p$ do detector por $\widehat{\mathbf s}(\mathbf p)$, o modelo padrão de combinação fornece, antes das correções adicionais, a intensidade

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

expressa como uma soma discreta sobre as energias e os intervalos de comprimento de trajeto. Omitindo os argumentos de direção e energia, a média no intervalo é

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

A simulação de Monte Carlo acompanha o espalhamento elástico e inelástico, a perda de energia e a saída pela superfície da amostra. Para os elétrons retroespalhados, gera distribuições de profundidade, energia e direção de saída. A profundidade da fonte pode ser a do último evento inelástico (padrão), do último evento de transporte ou do último evento de decoerência. Se não houver registro do evento selecionado, usa-se o último evento de transporte. Os três modos usam a energia de saída.

### Profundidade da fonte e comprimento de trajetória

Pela reciprocidade, o master pattern para uma direção $\widehat{\mathbf s}$ é resolvido como uma onda plana que entra ao longo de $-\widehat{\mathbf s}$, tomando a superfície do cristal perpendicular a $\widehat{\mathbf s}$ para cada direção; sua coordenada de espessura $t$ é, portanto, medida ao longo da direção de saída. Já a profundidade da fonte $z$ fornecida pelo Monte Carlo é medida ao longo da normal da superfície inclinada da amostra. Com $\mu=\cos\chi$, onde $\chi$ é o ângulo entre a direção de saída e a normal à superfície, uma fonte na profundidade $z$ está, ao longo da direção de saída, ao comprimento de trajetória

$$t=\frac{z}{\mu}$$

da superfície. O ReciPro ajusta a distribuição de profundidade de cada bin de direção de saída e de cada energia com uma exponencial $\propto e^{-z/\lambda_z(E)}$, converte-a em cada pixel do detector, com o $\mu$ desse pixel, para $\lambda_t=\lambda_z/\mu$, e integra a distribuição resultante, normalizada dentro da matriz de profundidades, sobre cada intervalo de espessura do master pattern. Na soma acima, o fator $W_j$ combina o peso desse intervalo de comprimento de trajeto com a distribuição de energia e direção de saída. O peso de cada pixel depende do seu $\mu$ além de $\widehat{\mathbf s}$. Na saída rasante ($\mu$ pequeno), o elétron proveniente de uma fonte à mesma profundidade percorre um trajeto mais longo, de modo que o peso se desloca para fatias mais espessas.

A matriz de profundidades automática termina no 99,9º percentil do comprimento de trajetória $z/\mu$ dos elétrons que alcançam o detector, arredondado para cima a dois algarismos significativos, e tem 40 pontos mais próximos entre si perto da superfície.

---

## Modelos da fonte de retroespalhamento e de absorção

Ativar **Fonte não local** (`IncludeTDSBackground`) substitui a fonte local descrita acima por uma fonte não local. Para cada par de feixes, o ReciPro integra a contribuição de TDS sobre o hemisfério de retroespalhamento,

$$\pi/2\leq\theta\leq\pi$$

para formar a matriz $U'_{\mathrm{back}}$. Se $\boldsymbol\psi$ é o vetor das amplitudes dos feixes da onda recíproca, a intensidade por unidade de comprimento do trajeto é $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. A integral dessa intensidade ao longo do trajeto fornece o master pattern.

Quando `UseNonLocalAbsorption` está habilitado, o potencial de absorção é tratado não apenas como $U'_{\mathbf g-\mathbf h}$, mas como uma forma não local que depende da direção e dos pares de feixes. Isso pode melhorar a precisão, mas também exige a reconstrução da matriz de absorção para as direções da grade do master pattern, podendo, portanto, aumentar substancialmente o tempo de cálculo.

---

## Parâmetros práticos

- **Número de feixes**: Poucos feixes perdem os detalhes das bandas de Kikuchi e a estrutura de bandas de HOLZ. Eixos de zona de baixos índices podem exigir várias centenas de feixes.
- **Matrizes de profundidade e energia**: Se forem mais grosseiras que a escala de variação do peso de Monte Carlo $W_j(E;\widehat{\mathbf s})$, a largura de banda dependente da energia e os efeitos de profundidade de canalização são suprimidos pela média.
- **Geometria do detector**: O centro do padrão, a distância da tela e a inclinação da amostra determinam o mapeamento $\widehat{\mathbf s}(\mathbf p)$, de modo que o detector pattern pode mudar mesmo quando o master pattern permanece inalterado.
- **Interpretação da reciprocidade**: O master pattern não é a imagem do detector. Ele só se torna um detector pattern após a ponderação de Monte Carlo e a projeção no detector.
- **Fonte não local** seleciona o modelo não local quando ativada (padrão) e o modelo local quando desativada. Ambos incluem o retroespalhamento por TDS.

## Veja também

- [Cálculo dinâmico (núcleo comum)](calculation.md)
- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md)
- [12. Simulação EBSD](../../12-ebsd-simulation.md)
