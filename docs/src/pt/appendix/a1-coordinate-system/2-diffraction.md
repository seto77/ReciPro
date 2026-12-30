# Apêndice A1.2. Sistema de coordenadas para a simulação de difração

No **Simulador de difração**, o detector é um plano finito posicionado a uma distância fixa da amostra e pode estar inclinado em relação ao feixe incidente. Esta página define os sistemas de coordenadas que descrevem a geometria do detector e da amostra. Para o sistema de coordenadas básico (de orientação), veja [A1.1. Sistema de coordenadas básico e orientação do cristal](1-orientation.md).

!!! note "Z e Y diferem do sistema de orientação"
    No sistema de coordenadas reais usado na simulação de difração, <span class="rp-steel">$Z$</span> é paralelo ao feixe e <span class="rp-steel">$Y$</span> aponta para baixo. No sistema de coordenadas de orientação, o feixe segue ao longo de <span class="rp-blue">$-Z$</span> e <span class="rp-green">$Y$</span> aponta para cima.

## Antes da rotação (detector perpendicular ao feixe)

![Sistema de coordenadas do detector com o detector perpendicular ao feixe](../../../assets/references/Coordinates4.png){width=500px}

São definidos três sistemas de coordenadas:

- <span class="rp-steel">**Coordenadas reais** ($X$, $Y$, $Z$)</span> : coordenadas cartesianas 3D em mm, com a <span class="rp-steel">**amostra**</span> como origem. <span class="rp-steel">$Z$</span> é paralelo ao feixe; visto ao longo de <span class="rp-steel">$Z$</span>, <span class="rp-steel">$X$</span> aponta para a direita e <span class="rp-steel">$Y$</span> aponta para baixo. Quando o detector está perpendicular ao feixe, <span class="rp-steel">$X$ / $Y$</span> são paralelos a <span class="rp-brown">$X'$ / $Y'$</span>.
- <span class="rp-brown">**Coordenadas do detector** ($X'$, $Y'$)</span> : coordenadas 2D em mm no plano do detector, com o pé da perpendicular da amostra ao plano do detector (<span class="rp-brown">**foot**</span> na figura) como origem. <span class="rp-brown">$X'$ / $Y'$</span> apontam para a direita / para baixo no detector e são paralelos a <span class="rp-cyan">$X''$ / $Y''$</span>.
- <span class="rp-cyan">**Coordenadas de pixel** ($X''$, $Y''$)</span> : coordenadas 2D em unidades de pixel, com o <span class="rp-cyan">**canto superior esquerdo**</span> do detector como origem, seguindo as linhas e colunas de pixels do detector.

Quando o detector está perpendicular ao feixe, o <span class="rp-brown">**foot**</span> e o <span class="rp-red">**direct spot**</span> coincidem, e <span class="rp-red">**Camera length 1**</span> é igual a <span class="rp-brown">**Camera length 2**</span>.

## Após a rotação (detector inclinado)

![Sistema de coordenadas do detector com um detector inclinado](../../../assets/references/Coordinates5.png){width=500px}

A inclinação do detector é descrita por dois parâmetros:

| Parâmetro | Descrição |
|-----------|-------------|
| <span class="rp-grass">$\varphi$</span> | Direção do <span class="rp-grass">eixo de rotação</span> — seu ângulo em relação ao eixo <span class="rp-steel">$X$</span>, medido no plano <span class="rp-steel">$XY$</span> (<span class="rp-steel">$Z$</span> = 0) |
| <span class="rp-grass">$\tau$</span> | Ângulo de rotação em torno desse eixo (parafuso de rosca direita) |

Uma vez que o detector esteja inclinado, o <span class="rp-red">**direct spot**</span> e o <span class="rp-brown">**foot**</span> não coincidem mais, e <span class="rp-red">**Camera length 1**</span> e <span class="rp-brown">**Camera length 2**</span> passam a diferir. As direções <span class="rp-steel">$X$ / $Y$</span> em geral também não coincidem mais com <span class="rp-brown">$X'$ / $Y'$</span>.

## Glossário de parâmetros

| Termo | Definição |
|------|------------|
| <span class="rp-red">**Direct spot**</span> | Interseção do feixe incidente com o detector |
| <span class="rp-brown">**Foot**</span> | O pé da perpendicular da amostra ao plano do detector; origem das coordenadas do detector. Coincide com o direct spot somente quando o detector está perpendicular ao feixe. No modo de imagem sobreposta, defina a posição do foot em coordenadas de pixel |
| <span class="rp-red">**Camera length 1** ($C_1$)</span> | Distância da amostra ao direct spot (mm) |
| <span class="rp-brown">**Camera length 2** ($C_2$)</span> | Distância da amostra ao foot (mm) |
| **Tamanho do pixel** | Comprimento do lado de um pixel (quadrado) (mm); apenas pixels quadrados são suportados |
| **Largura / altura do detector** | Número de pixels na horizontal / vertical |

## Duas definições do erro de excitação $S_g$

O ReciPro usa duas definições diferentes do erro de excitação:

- **Exibição cinemática e `SpotInfo()` (modo cinemático/de erro de excitação)** : a distância **radial** com sinal entre o ponto da rede recíproca e a esfera de Ewald, $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$, com o centro da esfera $\boldsymbol{C} = (0, 0, k)$ e $k = 1/\lambda$. $S_g > 0$ significa que o ponto está dentro da esfera. Não depende da orientação da superfície da amostra.
- **Cálculo dinâmico (Bethe)** : a distância medida **ao longo da normal à superfície da amostra** $\boldsymbol{n}$, $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$, com $P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$ e $Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$. Decorre da condição de contorno na superfície da amostra.

As duas praticamente coincidem na incidência normal (normal à superfície paralela ao feixe), mas **não são a mesma grandeza**; não as misture.
