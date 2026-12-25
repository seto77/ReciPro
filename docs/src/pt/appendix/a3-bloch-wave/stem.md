# Cálculo STEM

O cálculo de imagens STEM parte da mesma representação de sonda convergente que o [CBED](cbed.md). A diferença está no observável: o CBED exibe a intensidade do disco no plano de difração, enquanto o STEM varre a posição da sonda e, em cada posição, integra a intensidade que entra no detector selecionado.

---

## Observável

Seja $\mathbf R_0$ a posição da sonda, $\mathbf Q$ a coordenada do plano de difração e $t$ a espessura da amostra. Se a função do detector $D(\mathbf Q)$ for igual a 1 dentro da faixa angular do detector e igual a 0 fora dela, a intensidade STEM elástica é

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF, ABF, LAADF e HAADF correspondem a escolhas diferentes dos ângulos interno e externo em $D(\mathbf Q)$. Alterar o ângulo do detector STEM altera, portanto, a grandeza física que está sendo integrada; não se trata apenas de uma configuração de exibição.

---

## Aceleração por coeficientes de Fourier

Uma implementação direta resolveria o problema dinâmico novamente para cada posição de sonda varrida $\mathbf R_0$. A expressão da sonda convergente tem uma estrutura útil: a dependência de $\mathbf R_0$ entra como o fator de fase

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

Isso permite que o ReciPro calcule primeiro os coeficientes de Fourier bidimensionais da imagem, em vez de calcular $I_{\mathrm{STEM}}(\mathbf R_0)$ ponto a ponto. Conceitualmente,

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

de modo que, uma vez conhecidos os coeficientes $F_{\mathbf g,\mathbf h}(t)$, a imagem de varredura completa pode ser reconstruída de forma eficiente por uma transformada de Fourier inversa.

Esta é a principal vantagem do STEM por ondas de Bloch para cristais perfeitos com células unitárias pequenas. Pode ser muito mais rápido do que repetir um cálculo multislice em cada posição da sonda.

---

## Reconstrução de uma imagem real {#real-image-reconstruction}

A imagem é recuperada a partir dos coeficientes por

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

Como $I(\mathbf r)$ é uma intensidade real, seus coeficientes devem satisfazer exatamente a simetria hermitiana,

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

e o conjunto de $\mathbf q$ gerado por todos os pares de feixes é fechado sob $\mathbf q\rightarrow-\mathbf q$. A soma é portanto real por construção, e **qualquer parte imaginária que sobreviva é erro numérico, não física**.

Na prática uma pequena parte imaginária sobrevive, porque a amplitude em $\mathbf k+\mathbf q$ é obtida por interpolação bilinear na grade quadrada finita de direções de incidência (veja [Amostragem angular da sonda](#angular-sampling)). Isso faz com que $I(-\mathbf q)$ e $I(\mathbf q)^{*}$ difiram de uma quantidade da ordem de $h^{2}$, onde $h$ é o passo angular. Na grade alinhada com a rede recíproca (**Matriz comum**, e **Por direção** quando todas as reflexões utilizadas caem sobre ela), tanto $\mathbf k$ quanto $\mathbf k+\mathbf q$ são pontos da grade, portanto esse erro não ocorre.

Escrevendo um pixel somado como $a+ib$, a maneira correta de reduzi-lo a uma imagem real é tomar a **parte real** $a$. Essa é a projeção ortogonal sobre o eixo real e é idêntica a simetrizar primeiro os coeficientes,

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

e somar em seguida. Usar o módulo $\sqrt{a^{2}+b^{2}}$ tem quatro desvantagens. Para $a>0$ e $|b|\ll a$, o módulo é aproximadamente $a+b^{2}/(2a)$.

- A diferença $\sqrt{a^2+b^2}-a$ é sempre não negativa. Como os erros têm o mesmo sinal, não se compensam e introduzem um viés.
- Para um dado $|b|$, o erro relativo aumenta à medida que $a$ diminui, mantendo-se positivo. Os pixels **escuros** são particularmente sensíveis, o que afeta sobretudo o contraste da imagem.
- A perda de linearidade faz com que a imagem combinada possa diferir da soma das imagens elástica e de TDS, pois em geral $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$.
- O módulo oculta pixels negativos, que podem surgir do truncamento numérico ou da aproximação local do núcleo do detector para o TDS e que devem continuar visíveis como aviso.

Por isso o ReciPro reconstrói as imagens elástica, TDS e STEM-EDX a partir da parte real e só limita a zero depois do borramento pelo tamanho da fonte, de modo que um pixel genuinamente negativo permanece detectável até esse ponto.

!!! note
    Até a versão 4.944, as imagens elástica e TDS eram somadas em módulo. Na grade angular padrão a diferença fica muito abaixo de qualquer nível perceptível (veja a tabela abaixo); ela só se torna mensurável em uma grade deliberadamente grosseira, e sempre como um leve clareamento dos pixels escuros.

---

## Uma matriz de espalhamento para muitas direções de incidência {#shared-matrix}

**Matriz comum**, nas opções de STEM, divide o cristal em camadas de átomos paralelas a um plano reticular. Esta seção descreve, nesta ordem, as ondas espalhadas elasticamente, o espalhamento térmico difuso (TDS) e a interpolação entre as direções de incidência.

**Ondas espalhadas elasticamente.** Sejam $\mathbf g$ os vetores recíprocos da rede bidimensional das camadas e $\boldsymbol\kappa$ um ponto da primeira zona de Brillouin. As ondas com vetores de onda transversais $\boldsymbol\kappa+\mathbf g$ só se acoplam com ondas do mesmo $\boldsymbol\kappa$. Se $\mathsf T_n$ é o espalhamento pela camada $n$ e $\mathsf P_n$ a propagação livre até a camada seguinte, a matriz de espalhamento para a espessura $t$ é o produto deles na ordem das camadas:

$$\mathsf S(t)=\mathsf P_N\mathsf T_N\cdots\mathsf P_2\mathsf T_2\,\mathsf P_1\mathsf T_1$$

$\mathsf T_n$ é a mudança de fase causada pelo potencial projetado dos átomos da camada, em média sobre a vibração térmica. As amplitudes das ondas de saída para a onda incidente $\boldsymbol\kappa+\mathbf g_0$ formam a coluna $\mathbf g_0$ de $\mathsf S$. Portanto, uma única matriz de espalhamento dá as ondas de saída para todas as direções de incidência cujos vetores de onda transversais diferem por um vetor da rede recíproca. Para toda a sonda, a matriz de espalhamento é diagonal em blocos, com um bloco para cada $\boldsymbol\kappa$. A simetria do cristal relaciona alguns dos blocos entre si e reduz ainda mais o número a calcular.

A matriz $\mathsf S$ completa não é necessária. Apenas as ondas incidentes necessárias passam pelas camadas, uma após a outra, por meio de transformadas rápidas de Fourier (FFT). Os autoestados do produto sobre um período são as ondas de Bloch, que também são periódicas na profundidade. As alturas dos átomos são mantidas, de modo que o espalhamento para as zonas de Laue de ordem superior é incluído sem que seja preciso escolher o número delas.

Seja $T_{\mathbf p,\mathbf K}(t)$ a amplitude com vetor de onda transversal $\mathbf p$ na superfície de saída para a onda incidente $\mathbf K$. Os coeficientes de Fourier da imagem elástica, sem dispersão de foco, são

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

em que $L$ é o fator de fase da lente. Cada direção de incidência $\mathbf K$ da grade representa a região mais próxima dela (a sua célula de Wigner-Seitz, a seguir chamada célula). O peso $w_{\mathbf K,\mathbf q}(\mathbf p)$ é a fração dessa célula em que $\mathbf K$ e $\mathbf K+\mathbf q$ ficam dentro da abertura e $\mathbf p$ dentro do detector, quando os três são deslocados juntos. $w_{\mathbf K}$ é a fração da célula dentro da abertura. Longe das bordas, os pesos valem 0 ou 1. Para TDS e EDX, só a abertura entra no peso. Se as direções de incidência estiverem em uma grade cujos passos dividem os vetores da rede recíproca, tanto $\mathbf K$ quanto $\mathbf K+\mathbf q$ estão na grade.

**Espalhamento térmico difuso.** Supõe-se que os átomos vibrem de forma independente (modelo de Einstein). A fração dos elétrons espalhados no átomo $n$ pela vibração térmica que finalmente entra no detector é expressa por uma matriz $\mathsf W_n(\tau)$, função da espessura restante $\tau$. Sendo $\psi_n$ a onda espalhada elasticamente que incide no átomo $n$ e $z_n$ a profundidade desse átomo, a intensidade de TDS é

$$\begin{gathered}
I_{\mathrm{TDS}}(t)=\sum_n\langle\psi_n|\,\mathsf W_n(t-z_n)\,|\psi_n\rangle\\
\mathsf W_n(\tau)=\mathsf D_n(\tau)+\sum_{m}\mathsf G_{mn}^{\dagger}\,\mathsf W_m\!\left(\tau-(z_m-z_n)\right)\mathsf G_{mn}
\end{gathered}$$

$\mathsf D_n$ é a parte que entra no detector sem voltar a sofrer espalhamento térmico. $\mathsf G_{mn}$ descreve como a onda espalhada no átomo $n$ chega ao átomo $m$, onde sofre o espalhamento térmico seguinte. A soma sobre $m$ abrange os átomos mais profundos que $n$. $\mathsf D_n$ e $\mathsf G_{mn}$ usam as mesmas matrizes de espalhamento periódicas que as ondas espalhadas elasticamente, de modo que a difração posterior ao espalhamento térmico é incluída. Ao calcular da menor para a maior espessura restante, somam-se todos os caminhos, sem limite para o número de espalhamentos térmicos. Na teoria da matriz densidade, isso é conhecido como aproximação de escada (*ladder approximation*; Dudarev et al., 1993). Para EDX, a fração que entra no detector é substituída pelo número de ionizações de camadas internas causadas pelos elétrons espalhados.

**Interpolação entre as direções de incidência.** A resposta do cristal geralmente muda devagar com a direção de incidência. Quando **Resolução angular** está em **Auto**, o cristal é calculado apenas para direções de incidência com um passo grosseiro, e os resultados são interpolados entre elas. A fase da lente e a abertura são integradas separadamente com um passo fino. O passo grosseiro é escolhido com base na espessura da amostra, no semiângulo de convergência, nos ângulos do detector e nas reflexões das zonas de Laue de ordem superior. Interpolar a resposta do cristal a partir de um número pequeno de direções de incidência é semelhante ao algoritmo PRISM para cálculos multislice (Ophus, 2017).

**Superfícies da amostra.** Supõe-se que as duas superfícies sejam perpendiculares ao feixe. Se o plano reticular paralelo às camadas não for perpendicular ao feixe, a profundidade do primeiro átomo abaixo da superfície será diferente nas colunas atômicas relacionadas por uma translação da rede. O ReciPro soma apenas os coeficientes de Fourier comuns a todas essas colunas. A imagem é então uma média sobre essas profundidades e quase não depende da escolha do plano reticular paralelo às camadas.

Trabalhos anteriores usaram a simetria de translação dos cristais perfeitos com a mesma ideia. Findlay et al. (2003) descrevem a diagonalização em blocos da matriz de estrutura para uma sonda convergente. Watanabe et al. (2004) restringem as ondas incidentes de um cálculo STEM à primeira zona de Brillouin e usam também o grupo pontual bidimensional. Sinkler e Marks (2010) usam as colunas não centrais da matriz de espalhamento para a difração de elétrons em precessão.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- S. L. Dudarev, L.-M. Peng, M. J. Whelan, *Phys. Rev. B* **48** (1993) 13408–13429. [doi:10.1103/PhysRevB.48.13408](https://doi.org/10.1103/PhysRevB.48.13408)
- C. Ophus, *Adv. Struct. Chem. Imaging* **3** (2017) 13. [doi:10.1186/s40679-017-0046-1](https://doi.org/10.1186/s40679-017-0046-1)

---

## Amostragem angular da sonda {#angular-sampling}

Esta seção descreve a grade quadrada, que **Por direção** usa quando o feixe não está ao longo de um eixo de zona normal à superfície da amostra, ou quando algumas das reflexões HOLZ utilizadas não caem sobre a grade alinhada. **Matriz comum**, e também **Por direção** nos demais casos, usam uma grade alinhada com a rede recíproca e incluem as bordas da abertura e do detector pela área (veja [acima](#shared-matrix)). Também ali, um passo fixo determina com que detalhe as direções de incidência da sonda convergente são amostradas. A tabela abaixo foi calculada na grade quadrada com uma versão anterior.

O cone incidente é amostrado em uma grade quadrada de direções com passo $\Delta\alpha$ (**Resolução angular** nas opções de STEM), cobrindo o semiângulo de convergência $\alpha$ com uma pequena margem. O número de divisões ao longo de um eixo é

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

de modo que o número de direções, e portanto de problemas de autovalores a resolver, cresce como $N^{2}$. Essa grade não tem relação com o número de pontos de varredura: ela discretiza as *direções dentro da sonda*, não as *posições da sonda*.

A interpolação nessa grade é a principal fonte do resíduo hermitiano descrito acima. Por isso, o resíduo é um indicador útil da amostragem angular. Os valores a seguir vêm de simulações numéricas de SrTiO₃ [001] a 200 kV com $\alpha=25$ mrad, 128 feixes e 32×32 pontos de varredura, com um método anterior de seleção de feixes. O resíduo é $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ em relação a $I(\mathbf 0)$. As duas últimas colunas estimam o viés relativo introduzido pelo uso do módulo. Mostram $\sqrt{1+r^2}-1$, em que $r=\max|b|/\max|a|$. Os dois máximos são determinados de forma independente.

| $N$ | Pontos da grade | Resíduo elástico | Resíduo TDS | Viés de módulo, elástico | Viés de módulo, TDS |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

Neste exemplo, a resolução angular automática de «Por direção», 0,4 mrad ($N=132$), dá um resíduo pequeno. O resíduo é um máximo sobre todos os $\mathbf q$, por isso não diminui de forma perfeitamente suave. Um resíduo pequeno, por si só, não mostra que a base de feixes, a amostragem das bordas do detector ou o modelo de TDS são adequados; verifique-os separadamente.

---

## TDS e absorção selecionada pelo detector

No HAADF-STEM, a componente inelástica proveniente do espalhamento térmico difuso (TDS) é, muitas vezes, a principal fonte de contraste da imagem. **Por direção** trata o TDS como a quantidade de intensidade removida do canal elástico para uma faixa angular selecionada, representada por um potencial de absorção. As equações desta seção e da seguinte são as de «Por direção». Para «Matriz comum», veja [acima](#shared-matrix).

Para uma faixa angular do detector $\theta_1\leq\theta\leq\theta_2$, o fator de espalhamento de absorção selecionado pelo detector pode ser escrito conceitualmente como

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

Aqui $F_{\kappa}$ é o integrando do fator de espalhamento de absorção do [Apêndice A3.1](calculation.md). A expressão depende apenas do vetor diferença $\mathbf g$ e é, portanto, a aproximação local. Escolher essa faixa de forma a corresponder a um detector BF, ADF ou HAADF avalia a contribuição de TDS que entra nesse detector.

A intensidade STEM de TDS é a integral em espessura da absorção selecionada pelo detector:

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

onde $\widehat W_{\mathrm{det}}$ representa o TDS selecionado pelo detector. Uma vez conhecidos os autovalores e autovetores das ondas de Bloch, essa integral em $z$ pode ser tratada analiticamente. Uma integração numérica por fatias também é possível, e o ReciPro utiliza a abordagem apropriada conforme o modo de cálculo.

---

## Absorção local e não local {#local-nonlocal}

O potencial de absorção pode ser tratado de duas maneiras principais.

| Forma | Significado | Característica |
|------|---------|---------|
| Aproximação local | Usa um potencial de absorção $U'(\mathbf r)$ que depende apenas da posição. | Geralmente eficaz e rápida para detectores ADF / HAADF amplos. |
| Forma não local | Usa $U'(\mathbf r,\mathbf r')$ ou elementos de matriz $U'_{\mathbf g,\mathbf h}$ que dependem de pares de ondas incidentes e emergentes. | Mais precisa para detectores estreitos, elementos pesados ou baixas tensões de aceleração, mas muito mais custosa. |

Na aproximação local, os elementos de matriz podem ser avaliados a partir de diferenças de vetores recíprocos como $U'_{\mathbf g-\mathbf h}$. Na forma não local, cada par $(\mathbf g,\mathbf h)$ requer sua própria integração angular, de modo que o custo cresce rapidamente com o número de feixes.

O potencial de absorção descreve a atenuação da onda elástica, e o núcleo do detector, quanta intensidade difusa entra em um dado detector. «Por direção» usa por padrão a aproximação local para ambos e não calcula a difração dos elétrons depois do espalhamento difuso. «Matriz comum» não usa esse potencial de absorção: a perda das ondas espalhadas elasticamente por espalhamento térmico faz parte da média térmica do espalhamento $\mathsf T_n$ em cada camada. Para as diferenças de intensidade entre os dois métodos, veja [Precisão e limites](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Alcance do STEM por ondas de Bloch

O STEM por ondas de Bloch é rápido para cristais perfeitos e altamente periódicos e adequa-se bem a comparações sistemáticas de espessura, desfocagem e ângulos de detector. Para defeitos, supercélulas grandes ou estruturas não periódicas, métodos como o multislice de fônon congelado podem ser mais adequados, pois não se baseiam na mesma hipótese de célula periódica pequena.

No ReciPro, o STEM é mais fácil de entender da seguinte forma: comece com a mesma onda convergente do CBED e, em seguida, substitua o observável do disco de difração por uma integração de detector sobre o plano de difração.

---

## Parâmetros práticos

- **Ângulo do detector**: BF / ABF / ADF / HAADF são definições de $D(\mathbf Q)$ e $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- **Número de feixes**: Com «Por direção», as componentes de imagem de alta frequência e o channeling são sensíveis a **Ondas**. «Matriz comum» escolhe automaticamente a faixa de ondas.
- **Passo de espessura** — Com «Por direção», reduza à metade a espessura da fatia e compare os resultados. «Matriz comum» escolhe automaticamente os passos em profundidade.
- **Resolução angular**: Normalmente, use **Auto**. Um valor fixo define o passo entre as direções de incidência (veja [Amostragem angular da sonda](#angular-sampling)). O número de direções cresce com o inverso do quadrado do passo; por isso, no modo **Por direção**, esse é o principal parâmetro para controlar o tempo de cálculo.
- **Modelo de TDS**: Para o contraste $Z$ em HAADF, o termo de TDS é tão importante quanto o termo elástico.

## Veja também

- [Cálculo dinâmico (núcleo comum)](calculation.md)
- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md)
- [9.2. Simulação STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)
