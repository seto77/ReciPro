# Apêndice A2. Interação do feixe (fundamentos de física do estado sólido)

Este apêndice explica a **física do estado sólido e do espalhamento** por trás dos números mostrados em [3. Interação do feixe](../../3-beam-interaction.md). Para a operação da janela, consulte esse capítulo.

![Janela Interação do feixe](../../../assets/cap-pt-auto/FormBeamInteraction.png)

A teoria por trás das quatro abas da janela é tratada nesta ordem:

1. **[Fatores de espalhamento atômico](scattering-factor.md)** — como um *único átomo* espalha cada tipo de feixe.
2. **[Fator de estrutura](structure-factor.md)** — como os átomos em uma *célula unitária* interferem, incluindo o fator de Debye–Waller e as regras de extinção.
3. **[Atenuação e transporte](attenuation-transport.md)** — como o feixe é *removido e desacelerado* ao atravessar o material.
4. **[Fluorescência](fluorescence.md)** — a emissão de raios X característicos que segue a ionização de uma camada interna.

---

## Geometria de espalhamento e a variável $s$

Escrevendo $\mathbf k_i$ e $\mathbf k_s$ para os vetores de onda incidente e espalhado (elástico, portanto $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), o **vetor de espalhamento** e seu módulo são

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : o ângulo de Bragg — a *metade* do ângulo total de espalhamento. A tabela Reflexões lista o ângulo completo $2\theta$.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : o eixo horizontal da aba **Fatores de dispersão**.
- $d$ : o espaçamento interplanar. Na condição de Bragg $\lambda = 2d\sin\theta$, de modo que $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$, onde $\mathbf g$ é o vetor da rede recíproca com $|\mathbf g| = 1/d$.

As grandezas mostradas na janela se relacionam da seguinte forma:

| Na janela | Símbolo | Relação |
|---|---|---|
| Tabela Reflexões | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| Tabela Reflexões | $2\theta$ | ângulo total de espalhamento, $\sin\theta = \lambda s$ |
| Aba Fatores de dispersão | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| Gráfico do pico de difração | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "Unidades"
    A variável do modelo de elétrons **Kirkland** é $q_K = 2s = 1/d$, não $s$; veja [Fatores de espalhamento atômico](scattering-factor.md). Este $q_K$ **não** é o $q = 2\pi/d$ da tabela Reflexões acima: os dois diferem por um fator $2\pi$.

### Bragg, Laue e a esfera de Ewald

A interferência construtiva (a **condição de Laue**) exige que a diferença entre os vetores de onda $\mathbf k_s-\mathbf k_i$ seja igual a um vetor da rede recíproca,

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

que, com $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$, reduz-se a

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

isto é, a **lei de Bragg** $\lambda = 2d\sin\theta$. Geometricamente, esta é a construção da **esfera de Ewald**: uma reflexão é excitada quando seu ponto da rede recíproca se encontra sobre a esfera de raio $1/\lambda$. (Aqui $\mathbf g$ está em unidades de $1/d$, portanto $\mathbf Q = 2\pi\mathbf g$.)

---

## Convenção de fase {#phase-convention}

O ReciPro constrói os fatores de estrutura com a convenção de fase cristalográfica

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

isto é, um sinal de **menos** no expoente. Essa escolha fixa o sinal da parte imaginária do fator de estrutura (`F_inv` na tabela Reflexões) e a relação entre pares de Friedel uma vez que a dispersão anômala é ativada (veja [Fator de estrutura](structure-factor.md)).

---

## Espalhamento cinemático vs. dinâmico

Este apêndice trata do **espalhamento simples (cinemático)**: o feixe incidente espalha uma vez, e a amplitude difratada é proporcional ao fator de estrutura. Isso vale quando o espalhamento múltiplo é fraco — raios X e nêutrons em pós, cristais imperfeitos e amostras finas, e elétrons em espécimes *muito finos*. (Mesmo os raios X se tornam dinâmicos em um cristal grande e quase perfeito, onde a extinção primária enfraquece as reflexões mais intensas.)

Exceto nos cristais mais finos, os elétrons são espalhados muitas vezes antes de sair. A intensidade é redistribuída entre as reflexões, $\lvert F\rvert^2$ não fornece mais a intensidade medida, e é necessária a teoria **dinâmica** do [Apêndice A3](../a3-bloch-wave/index.md). Os fatores de espalhamento e os fatores de estrutura descritos aqui são usados nos dois casos.

Mesmo no limite cinemático, a amplitude difratada não é apenas o fator de estrutura: somar a onda espalhada ao longo de uma lâmina de espessura $t$ resulta em

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

onde $S_{\mathbf g}$ é o **erro de excitação**, a distância do ponto da rede recíproca à esfera de Ewald. Para uma espessura fixa, a intensidade é máxima em $S_{\mathbf g}=0$. Quando o erro de excitação é diferente de zero, a intensidade oscila com a espessura e dá origem às franjas de espessura.

---

## As três sondas em resumo

| | Raio X | Elétron | Nêutron |
|---|---|---|---|
| Interage com | densidade eletrônica $\rho_e$ | potencial eletrostático $V$ | núcleos (e spins desemparelhados) |
| Intensidade da interação | fraca | forte | muito fraca |
| Penetração típica | µm – mm | nm – µm | mm – cm |
| Espalhamento simples válido? | quase sempre | apenas lâminas finas | quase sempre |
| Sensibilidade a átomos leves | baixa ($\propto Z$) | moderada | frequentemente excelente |

---

## Veja também

- [3. Interação do feixe](../../3-beam-interaction.md) — a GUI que este apêndice explica.
- [Fatores de espalhamento atômico](scattering-factor.md) · [Fator de estrutura](structure-factor.md) · [Atenuação e transporte](attenuation-transport.md) · [Fluorescência](fluorescence.md)
- [Apêndice A1. Sistemas de coordenadas](../a1-coordinate-system/1-orientation.md)
- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](../a3-bloch-wave/index.md) — a teoria de espalhamento múltiplo que usa esses fatores de espalhamento.
