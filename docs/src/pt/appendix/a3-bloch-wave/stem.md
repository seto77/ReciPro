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

Na prática uma pequena parte imaginária sobrevive, porque a amplitude em $\mathbf k+\mathbf q$ é obtida por interpolação bilinear na grade quadrada finita de direções de incidência (veja [Amostragem angular da sonda](#angular-sampling)). Isso faz com que $I(-\mathbf q)$ e $I(\mathbf q)^{*}$ difiram de uma quantidade da ordem de $h^{2}$, onde $h$ é o passo angular. A grade alinhada com a rede recíproca (**Matriz comum**, e **Por direção** quando todas as reflexões utilizadas caem sobre ela) não precisa de interpolação e não tem essa fonte de erro.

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

## Uma matriz para muitas direções de incidência {#shared-matrix}

**Matriz comum**, nas opções de STEM, resolve muitas direções de incidência com uma só matriz. Considere primeiro o potencial projetado. Sejam $\mathbf g$ os vetores da rede recíproca perpendiculares ao feixe e $\boldsymbol\kappa$ um ponto da primeira zona de Brillouin. As ondas com vetores de onda transversais $\boldsymbol\kappa+\mathbf g$ só se acoplam entre si. Com a matriz de estrutura $\mathsf A$ desse conjunto e os seus autovalores $\gamma_j$, a matriz de espalhamento para a espessura $t$ é

$$\mathsf S(t)=\exp(2\pi i\,\mathsf A\,t)=\mathsf C\,\mathrm{diag}\!\left(e^{2\pi i\gamma_j t}\right)\mathsf C^{-1}$$

A solução para a onda incidente $\boldsymbol\kappa+\mathbf g_0$ é a coluna $\mathbf g_0$ de $\mathsf S$. Portanto, uma única matriz de espalhamento dá as soluções para todas as direções de incidência que diferem por um vetor da rede recíproca. Para toda a sonda, a matriz de estrutura e a matriz de espalhamento são diagonais em blocos, com um bloco para cada $\boldsymbol\kappa$. As rotações e os espelhos do eixo de zona relacionam alguns dos blocos entre si e reduzem ainda mais o número a resolver.

Seja $T_{\mathbf p,\mathbf K}(t)$ a amplitude com vetor de onda transversal $\mathbf p$ na superfície de saída para a onda incidente $\mathbf K$. Os coeficientes de Fourier da imagem elástica, sem dispersão de foco, são

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

em que $L$ é o fator de fase da lente. Cada direção de incidência $\mathbf K$ da grade representa a região mais próxima dela (a sua célula de Wigner-Seitz, a seguir chamada célula). O peso $w_{\mathbf K,\mathbf q}(\mathbf p)$ é a fração dessa célula em que $\mathbf K$ e $\mathbf K+\mathbf q$ ficam dentro da abertura e $\mathbf p$ dentro do detector, quando os três são deslocados juntos. $w_{\mathbf K}$ é a fração da célula dentro da abertura. Longe das bordas, os pesos valem 0 ou 1. Para TDS e EDX, só a abertura entra no peso. Se as direções de incidência estiverem em uma grade cujos passos dividem os vetores da rede recíproca, tanto $\mathbf K$ quanto $\mathbf K+\mathbf q$ estão na grade, e nada precisa ser interpolado. Todas as matrizes contêm as ondas dentro de um mesmo círculo em torno do eixo de zona (**Limite de espalhamento elástico**).

Com zonas de Laue de ordem superior, cada onda incidente é colocada na zona de ordem zero da sua matriz, e as amplitudes que chegam ao mesmo $\mathbf p$ são somadas com as suas fases ao longo do feixe. Então também podem interferir ondas calculadas com matrizes diferentes, e a expressão acima inclui essa interferência. A grade também precisa conter as componentes transversais das reflexões dessas zonas, por isso o ReciPro a refina quando necessário. Para os eixos de zona em que isso exigiria direções demais, só está disponível o potencial projetado (0 camadas HOLZ).

Neste método, o ReciPro não diagonaliza $\mathsf A$. Os elementos da diagonal, que descrevem a propagação livre, multiplicam diretamente a amplitude de cada onda. O acoplamento devido ao potencial do cristal depende apenas da diferença entre dois vetores da rede recíproca; é, portanto, uma convolução, que as transformadas rápidas de Fourier (FFT) calculam rapidamente. Com zonas de Laue de ordem superior, faz-se uma convolução para cada par de zonas acopladas. A função exponencial é expandida em polinômios de Chebyshev (Tal-Ezer e Kosloff, 1984) e apenas as ondas incidentes necessárias são propagadas através da espessura; por isso, a matriz $\mathsf A$ completa nunca é montada. Nos casos testados, a maior diferença em relação à imagem obtida pela decomposição em autovalores foi inferior a $10^{-7}$ vezes a intensidade máxima dessa imagem.

A parte TDS usa as mesmas ondas propagadas. Para cada par de ondas que interferem, o núcleo do detector é avaliado com os dois vetores de onda transversais, para átomos que vibram de forma independente (modelo de Einstein), e as contribuições são integradas na profundidade pela quadratura de Gauss–Legendre. Veja [mais abaixo](#local-nonlocal) a diferença em relação à aproximação local.

Trabalhos anteriores usaram a simetria de translação dos cristais perfeitos com a mesma ideia. Findlay et al. (2003) descrevem a diagonalização em blocos da matriz de estrutura para uma sonda convergente. Watanabe et al. (2004) restringem as ondas incidentes de um cálculo STEM à primeira zona de Brillouin e usam também o grupo pontual bidimensional. Sinkler e Marks (2010) usam as colunas não centrais da matriz de espalhamento para a difração de elétrons em precessão.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- H. Tal-Ezer, R. Kosloff, *J. Chem. Phys.* **81** (1984) 3967–3971. [doi:10.1063/1.448136](https://doi.org/10.1063/1.448136)

---

## Amostragem angular da sonda {#angular-sampling}

Esta seção descreve a grade quadrada, que **Por direção** usa quando o feixe não está ao longo de um eixo de zona normal à superfície da amostra, ou quando algumas das reflexões HOLZ utilizadas não caem sobre a grade alinhada. **Matriz comum**, e também **Por direção** nos demais casos, usam uma grade alinhada com a rede recíproca. Elas não interpolam e incluem as bordas da abertura e do detector pela área (veja [acima](#shared-matrix)); também ali o passo determina com que detalhe a sonda é amostrada. A tabela abaixo foi calculada na grade quadrada com uma versão anterior.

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

Neste exemplo, a resolução angular padrão de 0,4 mrad ($N=132$) dá um resíduo pequeno. O resíduo é um máximo sobre todos os $\mathbf q$, por isso não diminui de forma perfeitamente suave. Um resíduo pequeno, por si só, não mostra que a base de feixes, a amostragem das bordas do detector ou o modelo de TDS são adequados; verifique-os separadamente.

---

## TDS e absorção selecionada pelo detector

No HAADF-STEM, a componente inelástica proveniente do espalhamento térmico difuso (TDS) é, muitas vezes, a principal fonte de contraste da imagem. O ReciPro trata o TDS como a quantidade de intensidade removida do canal elástico para uma faixa angular selecionada, representada por um potencial de absorção.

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

onde $\widehat W_{\mathrm{det}}$ representa o TDS selecionado pelo detector. Uma vez conhecidos os autovalores e autovetores das ondas de Bloch, essa integral em $z$ pode ser tratada analiticamente. Uma integração numérica por fatias também é possível, e o ReciPro utiliza a abordagem apropriada conforme o modo de cálculo. O método de matriz compartilhada escolhe automaticamente os pontos de integração em profundidade.

---

## Absorção local e não local {#local-nonlocal}

O potencial de absorção pode ser tratado de duas maneiras principais.

| Forma | Significado | Característica |
|------|---------|---------|
| Aproximação local | Usa um potencial de absorção $U'(\mathbf r)$ que depende apenas da posição. | Geralmente eficaz e rápida para detectores ADF / HAADF amplos. |
| Forma não local | Usa $U'(\mathbf r,\mathbf r')$ ou elementos de matriz $U'_{\mathbf g,\mathbf h}$ que dependem de pares de ondas incidentes e emergentes. | Mais precisa para detectores estreitos, elementos pesados ou baixas tensões de aceleração, mas muito mais custosa. |

Na aproximação local, os elementos de matriz podem ser avaliados a partir de diferenças de vetores recíprocos como $U'_{\mathbf g-\mathbf h}$. Na forma não local, cada par $(\mathbf g,\mathbf h)$ requer sua própria integração angular, de modo que o custo cresce rapidamente com o número de feixes.

O potencial de absorção descreve a atenuação da onda elástica, e o núcleo do detector, quanta intensidade difusa entra em um dado detector. Matriz comum usa um potencial de absorção local para a onda elástica e, por padrão, um núcleo de detector que conserva os momentos individuais das duas ondas que interferem. Por direção usa por padrão a aproximação local para ambos. Nenhum dos dois métodos calcula a difração dos elétrons depois do espalhamento difuso; veja a [comparação com fônons congelados](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Alcance do STEM por ondas de Bloch

O STEM por ondas de Bloch é rápido para cristais perfeitos e altamente periódicos e adequa-se bem a comparações sistemáticas de espessura, desfocagem e ângulos de detector. Para defeitos, supercélulas grandes ou estruturas não periódicas, métodos como o multislice de fônon congelado podem ser mais adequados, pois não se baseiam na mesma hipótese de célula periódica pequena.

No ReciPro, o STEM é mais fácil de entender da seguinte forma: comece com a mesma onda convergente do CBED e, em seguida, substitua o observável do disco de difração por uma integração de detector sobre o plano de difração.

---

## Parâmetros práticos

- **Ângulo do detector**: BF / ABF / ADF / HAADF são definições de $D(\mathbf Q)$ e $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- **Número de feixes**: As componentes de imagem de alta frequência e o channeling são sensíveis ao número de feixes incluídos (**Ondas** para Por direção, **Limite de espalhamento elástico** e **Camadas HOLZ** para Matriz comum).
- **Passo de espessura** — No método por direção, reduza à metade a espessura das fatias e compare os resultados. O método de matriz compartilhada escolhe automaticamente os pontos de integração em profundidade.
- **Resolução angular**: define, nos dois métodos, o passo entre as direções de incidência (veja [Amostragem angular da sonda](#angular-sampling)). O número de direções cresce com o inverso do quadrado do passo; por isso, no modo **Por direção**, esse é o principal parâmetro para controlar o tempo de cálculo.
- **Modelo de TDS**: Para o contraste $Z$ em HAADF, o termo de TDS é tão importante quanto o termo elástico.

## Veja também

- [Cálculo dinâmico (núcleo comum)](calculation.md)
- [Apêndice A3. Difração dinâmica pelo método de ondas de Bloch](index.md)
- [9.2. Simulação STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)
