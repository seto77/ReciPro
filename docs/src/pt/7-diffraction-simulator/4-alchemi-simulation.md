# Simulação ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **qual sítio um dopante ocupa** medindo os rendimentos de raios X característicos enquanto o cristal é inclinado ao longo de uma fila sistemática, e lendo a dependência com a orientação. O simulador ALCHEMI do ReciPro calcula, no sentido direto, a **curva de rocking (rendimento de ionização em função da orientação)** a partir de uma estrutura cristalina e de um conjunto de hipóteses de sítio.

> **Esta função está em fase de prévia.** A v1 executa **apenas cálculo direto unidimensional**; o ajuste a dados experimentais e o mapa 2D (2D-HARECXS) não estão implementados. **Até onde os autores sabem, não existe outro simulador direto de ALCHEMI publicamente disponível.** Leia [Âmbito e limitações conhecidas](#âmbito-e-limitações-conhecidas) antes de usar os resultados quantitativamente.

Abra-o pelo menu **Opções** do [Simulador de difração](index.md) → **Simulador ALCHEMI...**

Condições da GUI: Fonte de ondas = Elétrons (o cristal, a tensão de aceleração e a orientação vêm do simulador de difração principal). Com outras fontes, o cálculo não é possível e aparece o aviso *O ALCHEMI é apenas para elétrons. Defina a fonte do simulador de difração como Elétron.*

![Simulador ALCHEMI](../../assets/cap-pt-auto/FormALCHEMI.png)

---

## O que é calculado

Para cada direção de incidência, o ReciPro calcula o campo de onda no cristal pelo método das ondas de Bloch. Para cada par de sítio e canal de ionização, obtém o rendimento de ionização por elétron incidente até a espessura $t$. O rendimento é a soma de duas componentes. As fórmulas, as definições e os dados estão em [A3.6. Cálculo de ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

- O **rendimento por canalização** resulta da ionização que o campo de Bloch coerente produz nos átomos de cada sítio, na **aproximação de fator de forma local** do ICSC (Oxley & Allen 2003).
- A **componente descanalizada** vem dos elétrons que o espalhamento térmico difuso retira do campo coerente e que produzem ionização ao percorrer a espessura restante. Supõe-se que eles prosseguem em direções aleatórias.

### Componente descanalizada

Desmarque **Incluir a componente descanalizada** na caixa **Cálculo** para excluir esse termo. Dependendo da espessura, ele pode responder por dezenas de por cento do rendimento total, de modo que omiti-lo pode exagerar o contraste entre sítios após a normalização.

### Grandeza de saída {#output-quantity}

A grandeza de saída depende do tipo de canal selecionado em **Canais de ionização**.

- **Camada** : o **número de lacunas de camada interna geradas por elétron incidente**.
- **Série de linhas de raios X** (Kα, Kβ, Lα, Lβ, Mα; desmarcada por padrão) : o **número de fótons de raios X gerados por elétron incidente** (em todas as direções). Aplicam-se os rendimentos de fluorescência, as cascatas Coster–Kronig e radiativas e a ramificação de linhas do xraylib 4.2.1. A cascata Auger não é incluída.

⚠ **Nenhum dos dois é uma contagem.** Três etapas os separam de uma intensidade EDX medida. Para uma camada, nenhuma das etapas é calculada; para uma série de linhas, não são calculadas as etapas 2 e 3 nem a cascata Auger da etapa 1. Leve-as em conta separadamente ao comparar com intensidades medidas, fatores k ou composições.

1. **lacuna → fóton** : rendimento de fluorescência e ramificação de linhas da camada
2. **fóton → fóton que sai da amostra** : autoabsorção de raios X. Ela depende da **profundidade em que o fóton foi criado** e do ângulo de saída, portanto multiplicar a curva pronta por um único fator de absorção não a corrige
3. **fóton → contagem** : eficiência do detector, ângulo sólido e o processamento do espectro

A normalização ICP divide cada curva pela média da própria curva ao longo da varredura. Assim, os **fatores multiplicativos independentes da orientação** se cancelam, mesmo para linhas de energias muito diferentes. O fundo aditivo e os picos sobrepostos podem persistir. **Em geral, a autoabsorção não se cancela**: a canalização altera a distribuição em profundidade das lacunas criadas, de modo que a própria fração absorvida varia ao longo da varredura. Escolher linhas de energias próximas pode reduzir a diferença nesse efeito.

---

## Painel esquerdo: definições

### Varredura de inclinação

| Item | Descrição | Padrão |
|------|-----------|--------|
| **Fila g = ( h k l )** | A fila sistemática a percorrer, dada pelos índices de reflexão $(h\,k\,l)$ do seu vetor da rede recíproca $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (não uma direção $[u\,v\,w]$). O cristal é inclinado em torno do eixo perpendicular tanto ao feixe quanto a $\mathbf{g}$, de modo que a varredura atravessa as condições de Bragg dessa fila | (1 0 0) |
| **Faixa  ±** | Semilargura da varredura de inclinação (mrad). Se a largura total passar de 10 mrad, verifique a convergência com expanded-basis no [diagnóstico da base](#diagnóstico-da-base). Acima de 30 mrad de largura total, a varredura fica fora da exatidão garantida pela v1 | 8 mrad |
| **Pontos** | Número de pontos da varredura (3–1001) | 101 |

A linha abaixo mostra o ângulo de Bragg $\theta_B$ da fila escolhida, a semilargura da varredura em unidades de $\theta_B$ e o passo de inclinação.

⚠ **O padrão de ±8 mrad é um valor inicial conveniente, não um ótimo.** Escolha a amplitude em unidades de $\theta_B$, de modo que as feições que pretende comparar fiquem dentro da varredura. A afirmação de Jones (2002) de que a iluminação pode ser aberta até **aproximadamente o ângulo de Bragg** se refere ao **semiângulo de convergência do cone incidente**. Esse valor **não** é uma recomendação de semilargura da varredura de inclinação.

### Espessura

Informe início, fim e passo (nm). **Todas as espessuras são calculadas juntas em uma única execução.** A caixa **Espessura** sob a curva seleciona a que é exibida.

O contraste de sítio muda fortemente — e pode até inverter de sinal — entre amostras finas e espessas, portanto verifique várias espessuras antes de concluir.

### Cálculo

| Item | Descrição | Padrão |
|------|-----------|--------|
| **Ondas difr. máx.** | Número solicitado de feixes difratados por orientação (1–1600). Os empates no limite de seleção são incluídos. O cálculo usa a união das reflexões selecionadas ao longo da varredura. | 120 |
| **Solucionador** | Motor de cálculo do problema de autovalores: **Nativo** (Eigen C++) ou **Gerido** (.NET). Onde o solucionador nativo não está disponível, a escolha fica fixada em Gerido | Nativo |
| **Incluir a componente descanalizada** | Se a [componente descanalizada](#componente-descanalizada) é somada | ligado |
| **Espalhamento angular** | Convolui a curva com o espalhamento angular do feixe incidente ao longo do eixo de inclinação: **Nenhum** ou **Gaussian** com uma largura a meia altura em mrad. Aplicado **antes** da normalização de exibição | Nenhum |

Os fatores de forma de ionização são tabelados para $s \le 16\ \text{Å}^{-1}$. A primeira linha do [diagnóstico da base](#diagnóstico-da-base) mostra o limite superior de $s$ estimado para as reflexões selecionadas.

### Canais de ionização

A lista mostra as camadas eletrônicas e as séries de raios X característicos dos elementos do cristal atual como `elemento (Z) camada   energia da borda   U = sobretensão`, com uma etiqueta entre parênteses onde é preciso cautela.

- Canais que **não podem ser excitados** (a energia incidente está abaixo da borda de absorção) ou que ficam **fora da faixa tabelada de energia incidente** não podem ser marcados
- Canais cuja sobretensão $U = E_0/E_\text{borda}$ é inferior a 1,2 recebem um aviso, pois ali a seção de choque é menos confiável

### Hipóteses de sítio

Lista dos sítios atômicos cujo rendimento é calculado separadamente, exibidos como `rótulo elemento (x, y, z) ×multiplicidade Occ ocupação`.

⚠ **No quadro do traçador, um canal pode ser emparelhado com qualquer sítio.** Para supor que um dopante ocupa um sítio hospedeiro, emparelhe o canal de ionização do dopante com a geometria desse sítio (posição, ADP, ocupação). Os elementos do canal e do sítio não precisam coincidir. **Todas as combinações** dos canais e sítios marcados são calculadas.

### Simular / Parar

**Simular** inicia a varredura e **Parar** a aborta. O progresso é mostrado na barra de estado. Se a fila **g** for paralela ao feixe, o eixo de inclinação fica indefinido e a varredura não pode ser calculada.

---

## Painel direito: aba Curva

É desenhada uma curva por par sítio × canal. A legenda é `rótulo do sítio / canal`. Se o cristal ou a tensão de aceleração forem alterados depois, as curvas e os diagnósticos são apagados.

| Item | Descrição |
|------|-----------|
| **Espessura** | Seleciona a espessura exibida entre as calculadas. Os botões giratórios percorrem essas espessuras e um valor digitado é ajustado à mais próxima. Fica desabilitada quando só uma espessura foi calculada |
| **Normalização** | **Média da varredura (ICP)** = dividir pela média sobre toda a varredura (a grandeza normalmente usada em ALCHEMI) / **Máximo = 1** / **Bruto (por elétron)** |
| **Eixo X** | Alterna entre **mrad** e **θ_B** (em unidades do ângulo de Bragg da fila percorrida) |
| **Condições de Bragg** | Desenha linhas verticais em $\theta = n\,\theta_B$ |
| **Exportar CSV** | Escreve as curvas brutas de cada orientação, espessura, sítio e canal em um arquivo CSV ([abaixo](#exportação-csv)) |

⚠ **A normalização é apenas uma transformação de exibição.** O arquivo CSV armazena os valores por elétron incidente ([Grandeza de saída](#output-quantity)). Para obter o ICP, divida cada curva pela sua média em toda a varredura. **Máximo = 1 é somente para exibição.**

### Contraste e correlação

As últimas linhas da caixa de diagnóstico sob a curva mostram, para cada série, o **contraste** $(\max-\min)/\text{mean}$ e o **coeficiente de correlação** $r$ com a primeira série. Eles indicam se os sítios podem ser distinguidos pelas curvas de varredura: duas séries com $r$ próximo de $+1$ variam de modo semelhante com a orientação, o que dificulta a distinção entre as contribuições dos sítios apenas com esses dados.

### Diagnóstico da base

As primeiras linhas da caixa de diagnóstico descrevem a base usada no cálculo.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptidão para ajuste NÃO avaliada (a v1 não certifica ajustes quantitativos de ocupação)
⚠ Experimental: confrontado apenas com um código multislice (beta-AlCo [001], 250 keV)
```

- **basis N (apenas centro + acrescentados pela união)** : número de reflexões usadas no cálculo (as selecionadas no centro da varredura mais as acrescentadas pelas outras orientações)
- **s ≤ … Å⁻¹** : limite superior do argumento $s$ do fator de forma, estimado a partir das reflexões selecionadas
- **expanded-basis** : a diferença quando os rendimentos são recalculados no ponto central e nas duas extremidades da varredura com 1,25 vez o número solicitado de feixes (maior diferença absoluta dividida pelo maior valor absoluto do rendimento recalculado). É uma **estimativa indireta do erro de convergência**; quanto menor, melhor. Usa rendimentos sem normalização, de modo que as variações do ICP podem ser maiores ou menores
- **aptidão para ajuste** : aparece sempre como **NÃO avaliada**. **A v1 não certifica ajustes quantitativos de ocupação.** O valor de expanded-basis pode deixar passar variações relativas de sinais fracos e pode não mostrar diferença porque a base selecionada não aumentou de fato; por isso, não serve para certificar um resultado como apto
- **Experimental** : toda execução leva esta etiqueta, pois apenas β-AlCo foi conferido quantitativamente

Nas situações a seguir são acrescentadas linhas de aviso precedidas de ⚠.

- **Tensão de aceleração de 30 kV até menos de 80 kV** : a tabela de fatores de forma não garante a cobertura de $s$ até $16\ \text{Å}^{-1}$. Isso não afeta o resultado enquanto o $s$ exigido estiver dentro da faixa certificada, e **o cálculo continua**
- **Truncamento do fator de forma** : onde $F(s)$ além da faixa certificada foi truncado a zero, **o limite de erro resultante $|F| \le \varepsilon$ é mostrado numericamente**

---

## Exportação CSV {#exportação-csv}

**Exportar CSV** escreve um cabeçalho no formato `# key: value` (abreviado abaixo) seguido de uma tabela com uma linha por combinação de orientação, espessura, sítio e canal. O cabeçalho contém todas as condições necessárias para reproduzir o cálculo.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (rendimento por canalização) / `dechannelled` (componente descanalizada) / `total` são valores por elétron incidente, antes da normalização de exibição. As colunas `*_conv` aparecem somente com o espalhamento angular ativado e contêm os valores convoluídos. O separador decimal é sempre um ponto.

---

## Âmbito e limitações conhecidas

### Sem exatidão ±% geral — três coisas a separar

O ReciPro **não** apresenta uma exatidão geral do tipo «ocupações de sítio a ±N %». Os erros de ocupação publicados pertencem a um sistema medido por um procedimento; não são uma medida da exatidão da ALCHEMI em geral nem deste simulador. Ao julgar um resultado, mantenha três coisas separadas.

- **Precisão** : o quanto o número é reprodutível quando a medida e a análise são repetidas. Um resíduo de ajuste pequeno, ou um coeficiente de correlação próximo de 1, não estabelece por si só que o modelo esteja certo.
- **Viés do modelo** : o erro sistemático das premissas e aproximações do modelo (veja abaixo). Não diminui ao acumular mais contagens nem ao acrescentar pontos de varredura. Incluir mais reflexões reduz apenas o erro **numérico** de truncamento, que o [diagnóstico da base](#diagnóstico-da-base) informa.
- **Verificações independentes** : a comparação com um cálculo formulado de modo independente testa a formulação e a programação; a comparação com o experimento testa a física. Aqui só se fez a primeira, para um cristal.

### Faixa verificada quantitativamente

Somente **β-AlCo [001] a 250 keV, canais Al-K / Co-K / Co-L**. A tabela mostra a comparação inicial (dados de fatores de forma da v3) com um cálculo multislice com fônons congelados (py_multislice). Cada valor é o resíduo RMS do ICP dividido pela variação pico a pico do ICP do py_multislice (%).

| Canal | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (sítio de Al, coluna leve) | 3,24 | 1,60 | 0,40 | 0,37 | 0,55 |
| Co-K (sítio de Co, coluna pesada) | 3,30 | 1,09 | 6,18 | 9,08 | 8,43 |
| Co-L (sítio de Co, coluna pesada) | 4,07 | 2,14 | 16,52 | 11,16 | 4,70 |

Os demais sistemas, elementos, camadas e tensões não passaram pelas mesmas verificações quantitativas. **Não foi feita nenhuma comparação com dados experimentais.**

### Erro sistemático conhecido: o termo descanalizado não tem correlação de sítio

Na v1, a componente descanalizada não tem correlação com o sítio. Na realidade, espera-se que alguns elétrons espalhados por vibrações térmicas voltem a se canalizar **preferencialmente nas colunas pesadas**. Essa é uma causa possível dos resíduos maiores de Co-K e Co-L a 10 nm ou mais na comparação. Para Co-K a 10, 20 e 30 nm, a fração de fundo estimada por um ajuste com fundo constante superou a fração descanalizada calculada em **cerca de 10–19 pontos percentuais**. Esse valor é um diagnóstico; o simulador não o aplica como correção.

### Não incluído no modelo direto

Nada do seguinte está incluído. A convolução com o **Espalhamento angular** da caixa **Cálculo** (espalhamento angular do feixe incidente devido ao semiângulo de convergência ou à deriva) não compensa essa falta.

- **Distribuição de espessura** e **flexão** da amostra
- **Autoabsorção** de raios X
- **Eficiência e ângulo sólido do detector**
- **Fundo** (bremsstrahlung, linhas sobrepostas)

### Linhas de baixa energia — onde a aproximação local é mais fraca {#local-approximation}

A matriz de ionização da v1 é função de um único vetor $G = \mathbf{g}_h - \mathbf{g}_g$ (a aproximação de fator de forma local). Um alcance de interação finito **é** mantido, mas não a dependência separada das duas transferências de momento. Em geral, a ionização de camadas internas fica mais deslocalizada quanto menor a perda de energia, e o erro dessa aproximação tende a crescer.

O ICSC afirma que a aproximação é razoável para camadas internas fortemente ligadas cuja emissão característica está **acima de cerca de 3–4 keV** (Oxley & Allen 2003, p. 941). Esse valor é um guia empírico e dependente do modelo; a exatidão também depende da extensão espacial da camada, da orientação, da espessura e dos vetores recíprocos incluídos. Linhas abaixo dele são calculadas normalmente (Al-K, 1,49 keV, e Co-L, 0,79 keV, estão ambas na comparação acima), mas exigem cuidado especial.

Quando houver escolha, comparar linhas de **energia semelhante** pode reduzir a diferença no viés de deslocalização. Jones (2002) recomenda isso e também preferir uma fila sistemática, a geometria calculada pela v1, a um eixo de zona, que exige uma correção de deslocalização maior.

⚠ As linhas de baixa energia também sofrem fortemente com a **autoabsorção de raios X**. É uma fonte de erro **separada** e não é modelada (veja [Grandeza de saída](#output-quantity)).

### Premissas do modelo

- **Somente aproximação de traçador** : a superposição linear das respostas de sítio só vale no limite diluído em que o dopante não perturba o campo de onda elástico. A VCA a concentração finita não é suportada
- **Aproximação de fator de forma local** : a MDFF de dois momentos não é usada. A aproximação é mais fraca para camadas K de elementos leves e bordas de baixa energia — veja [acima](#local-approximation)
- **Tensão de aceleração** : a cobertura de toda a faixa da tabela de fatores de forma até $s = 16\ \text{Å}^{-1}$ é garantida para **80–400 kV**. O cálculo também é possível de 30 kV até menos de 80 kV

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação CBED](3-cbed-simulation.md)
- [Cálculo dinâmico (núcleo comum)](../appendix/a3-bloch-wave/calculation.md)
- [Simulação STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, que usa a mesma base de dados de ionização
- [Interação do feixe](../3-beam-interaction.md) — dados de seções de choque e bordas de absorção
