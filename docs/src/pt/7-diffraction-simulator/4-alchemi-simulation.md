# Simulação ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **qual sítio um dopante ocupa** medindo os rendimentos de raios X característicos enquanto o cristal é inclinado ao longo de uma fila sistemática, e lendo a dependência com a orientação. O simulador ALCHEMI do ReciPro calcula, no sentido direto, a **curva de rocking (rendimento de ionização em função da orientação)** a partir de uma estrutura cristalina e de um conjunto de hipóteses de sítio.

> **Esta função está em fase de prévia.** A v1 executa **apenas cálculo direto unidimensional**; o ajuste a dados experimentais e o mapa 2D (2D-HARECXS) não estão implementados (essas abas estão ocultas). **Até onde os autores sabem, não existe outro simulador direto de ALCHEMI publicamente disponível.** Leia [Âmbito e limitações conhecidas](#âmbito-e-limitações-conhecidas) antes de usar os resultados quantitativamente.

Abra-o pelo menu **Opções** do [Simulador de difração](index.md) → **Simulador ALCHEMI...**

Condições da GUI: Fonte de ondas = Elétrons (o cristal, a tensão de aceleração e a orientação vêm do simulador de difração principal). Com outra fonte, a janela ainda abre, mas a leitura de θ_B e **Simular** apenas mostram o aviso *O ALCHEMI é apenas para elétrons. Defina a fonte do simulador de difração como Elétron.* <!-- 261105Cl 監査: FormALCHEMI.cs NotElectronNotice (6ae7a85) -->

![Simulador ALCHEMI](../../assets/cap-pt-auto/FormALCHEMI.png)

A janela tem **as definições à esquerda** (varredura, espessura, cálculo, canais de ionização, hipóteses de sítio) e **o resultado à direita** (aba Curva).

---

## O que é calculado

Para cada direção de incidência, o ReciPro calcula o campo de onda no cristal pelo método das ondas de Bloch. Para cada par de sítio e canal de ionização, integra analiticamente o rendimento de ionização por elétron incidente até a espessura $t$. O rendimento é a soma de duas componentes.

- O **rendimento por canalização** resulta da ionização que o campo de Bloch coerente produz nos átomos de cada sítio. O cálculo usa as seções de choque totais de ionização do modelo **Bote–Salvat**, os fatores de forma de ionização normalizados das tabelas DHFS geradas pelo **Temari** (as mesmas usadas no [STEM-EDX](../9-hrtem-stem-simulator/2-stem-simulation.md)) e os fatores de Debye-Waller, que levam em conta os deslocamentos atômicos anisotrópicos. Isso corresponde à **aproximação de fator de forma local** do ICSC (Oxley & Allen 2003).
- A **componente descanalizada** vem dos elétrons que a absorção térmica difusa retira do campo coerente. Esses elétrons prosseguem em direções aleatórias e produzem ionização ao percorrer a espessura restante.

As fórmulas e as definições dos símbolos estão em [A3.6. Cálculo de ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

### Componente descanalizada

Desmarque **Incluir a componente descanalizada** na caixa **Cálculo** para excluir esse termo. Dependendo da espessura, ele pode responder por dezenas de por cento do rendimento total. Omiti-lo pode exagerar o contraste entre sítios após a normalização.

### Grandeza de saída {#output-quantity}

Para um canal de camada, a grandeza primária é o **número de lacunas de camada interna geradas por elétron incidente**; a conversão em fótons de raios X (rendimento de fluorescência e ramificação de linhas) não é aplicada. Para uma série de linhas de raios X (Kα, Kβ, Lα, Lβ, Mα), listada depois das camadas em **Canais de ionização** e desmarcada por padrão, é o **número de fótons de raios X gerados por elétron incidente** (em todas as direções): aplicam-se os rendimentos de fluorescência, as cascatas Coster–Kronig e radiativas e a ramificação de linhas do xraylib 4.2.1, e a cascata Auger não é incluída. **A autoabsorção de raios X na amostra e a eficiência e o ângulo sólido do detector NÃO são aplicados em NENHUM dos dois casos.**

⚠ **Nem lacunas nem fótons gerados são contagens.** Entre as lacunas e uma intensidade EDX medida há mais três etapas — atômica, da amostra e instrumental. O ReciPro não executa nenhuma delas para um canal de camada e, para uma série de linhas, apenas a etapa 1 (sem a cascata Auger).

1. **lacuna → fóton** : rendimento de fluorescência e ramificação de linhas da camada
2. **fóton → fóton que sai da amostra** : autoabsorção de raios X, que depende da **profundidade em que o fóton foi criado** e do ângulo de saída
3. **fóton → contagem** : eficiência do detector, ângulo sólido e o processamento do espectro

A etapa 2, em particular, não se recupera depois multiplicando a curva pronta por um único fator de absorção: seria preciso resolver antes o rendimento em profundidade. Comparar estas curvas com intensidades medidas, fatores k ou composições exige, portanto, executar fora do ReciPro as etapas que o ReciPro não executa: as três para um canal de camada e, para uma série de linhas, as etapas 2 e 3 e a cascata Auger da etapa 1.

A normalização ICP divide cada curva pela média da própria curva ao longo da varredura. Os efeitos das etapas 1 e 3 e da absorção se cancelam quando atuam como **fatores multiplicativos independentes da orientação**, mesmo para linhas de energias muito diferentes. O fundo aditivo e os picos sobrepostos podem persistir. **Em geral, a autoabsorção não se cancela**. A canalização altera a distribuição em profundidade das vacâncias criadas. Assim, a fração absorvida varia ao longo da varredura e seu efeito persiste após a normalização. Escolher linhas de energias próximas ajuda a reduzir esse efeito residual.

---

## Painel esquerdo: definições

### Varredura de inclinação

| Item | Descrição | Padrão |
|------|-----------|--------|
| **Fila g = ( h k l )** | A fila sistemática a percorrer, dada pelos índices de reflexão $(h\,k\,l)$ do seu vetor da rede recíproca $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ — não uma direção $[u\,v\,w]$. O eixo de inclinação é tomado perpendicular tanto ao feixe quanto a este $\mathbf{g}$, de modo que a varredura atravessa as condições de Bragg dessa fila | (1 0 0) |
| **Faixa  ±** | Semilargura da varredura de inclinação (mrad). Os avisos se referem à largura total. Acima de 10 mrad, verifique a convergência com a base ampliada. Acima de 30 mrad, a varredura fica fora da faixa garantida para a base fixa da v1. O padrão de ±8 mrad já ultrapassa o primeiro limite. | 8 mrad |
| **Pontos** | Número de pontos da varredura (3–1001) | 101 |

A linha abaixo mostra o ângulo de Bragg $\theta_B$ da fila escolhida, a semilargura da varredura em unidades de $\theta_B$ e o passo de inclinação — assim se vê até onde a varredura realmente chega antes de executá-la.

⚠ **O padrão de ±8 mrad é um valor inicial conveniente, não um ótimo da literatura.** A revisão de Jones (2002) não prescreve nenhuma largura numérica de varredura em mrad, e os limites superiores citados na tabela acima são limites do cálculo numérico da v1, não recomendações. Julgue a amplitude em unidades de $\theta_B$ (é o que a linha sob a tabela informa) e escolha-a de modo que as feições dinâmicas que pretende comparar fiquem dentro da varredura.

⚠ Ao afirmar que a iluminação pode ser aberta até **aproximadamente o ângulo de Bragg** na condição otimizada de fileira sistemática, Jones se refere ao **semiângulo de convergência do cone incidente**. O campo **Espalhamento angular** da caixa **Cálculo** recebe a largura total de uma gaussiana à meia altura. Esse valor **não** é uma recomendação de semilargura da varredura de inclinação. São grandezas distintas.

### Espessura

Informe início, fim e passo (nm). **Todas as espessuras são calculadas juntas em uma única execução**, e o resultado é alternado com a caixa **Espessura** sob a curva (os botões giratórios percorrem as espessuras calculadas; um valor digitado é ajustado à mais próxima). Se o início e o fim derem uma única espessura, não há o que alternar e a caixa fica desabilitada.

O contraste de sítio muda fortemente — e pode até inverter de sinal — entre amostras finas e espessas, portanto verifique várias espessuras antes de concluir. É por isso que o seletor de espessura fica logo abaixo da curva.

### Cálculo

| Item | Descrição | Padrão |
|------|-----------|--------|
| **Ondas difr. máx.** | Número solicitado de feixes difratados por orientação (1–1600). Empates no limite de seleção podem aumentar esse número. O cálculo usa a união das reflexões selecionadas ao longo da varredura. | 120 |
| **Solucionador** | Motor de cálculo do problema de autovalores: **Nativo** (Eigen C++) ou **Gerido** (.NET). Onde o solucionador nativo não está disponível, a escolha fica fixada em Gerido | Nativo |
| **Incluir a componente descanalizada** | Se a componente descanalizada ($Y_\text{dech}$ em [A3.6](../appendix/a3-bloch-wave/alchemi.md)) é somada | ligado |
| **Espalhamento angular** | Convolui a curva com o espalhamento angular do feixe incidente: **Nenhum** ou **Gaussian** com uma largura a meia altura em mrad. É um pós-processamento no eixo das orientações, aplicado **antes** da normalização de exibição | Nenhum |

O limite de entrada de 1600 feixes foi escolhido levando em conta a faixa tabelada $s \le 16\ \text{Å}^{-1}$. Em um teste com β-AlCo, a solicitação de 1600 feixes resultou em um limite superior de cerca de 10,5 Å⁻¹. Em outras condições, a faixa tabelada pode ser ultrapassada. A primeira linha da caixa de [diagnóstico da base](#diagnóstico-da-base), abaixo do gráfico, mostra o limite superior estimado para a base selecionada.

### Canais de ionização

A lista mostra as camadas eletrônicas e as séries de raios X característicos disponíveis para os elementos do cristal atual. Cada linha é lida como `elemento (Z) camada   energia da borda   U = sobretensão`, com uma etiqueta entre parênteses onde é preciso cautela.

- Canais que **não podem ser excitados** (a energia incidente está abaixo da borda de absorção) ou que ficam **fora da faixa tabelada de energia incidente** são listados com o motivo e não podem ser marcados
- Canais cuja sobretensão $U = E_0/E_\text{borda}$ é inferior a 1,2 recebem um aviso, pois ali a seção de choque é menos confiável

### Hipóteses de sítio

Lista dos sítios atômicos cujo rendimento é calculado separadamente, exibidos como `rótulo elemento (x, y, z) ×multiplicidade Occ ocupação`.

⚠ **No quadro do traçador, um canal pode ser emparelhado com qualquer sítio.** Emparelhar o canal de ionização de um dopante com a geometria de um sítio hospedeiro (posição, ADP, ocupação) é o uso pretendido; restringir o emparelhamento a elementos coincidentes seria errado. **Todas as combinações** dos canais e sítios marcados são calculadas.

### Simular / Parar

**Simular** inicia a varredura. O progresso é informado na barra de estado em cinco etapas (resolvendo dados de ionização → construindo a base união → construindo as matrizes de ionização → resolvendo orientações → verificando a base ampliada), e **Parar** aborta a qualquer momento. Se a fila **g** for paralela ao feixe, a varredura não consegue incliná-la através das suas condições de Bragg; **Simular** então apenas informa esse motivo na barra de estado. <!-- 261105Cl 監査: FormALCHEMI.cs BuildRequest (732813e) -->

---

## Painel direito: aba Curva

Ao terminar o cálculo, é desenhada uma curva por par sítio × canal. A legenda é `rótulo do sítio / canal`. Se o cristal ou a tensão de aceleração forem alterados depois (também com a janela fechada), as curvas, os diagnósticos e a escolha da espessura são apagados, e a linha de estado indica o motivo. <!-- 261106Cl 作者の決定 ALCHEMI -->

| Item | Descrição |
|------|-----------|
| **Espessura** | Seleciona a espessura exibida; os botões giratórios percorrem as espessuras calculadas e um valor digitado é ajustado à mais próxima (nada é recalculado) |
| **Normalização** | **Média da varredura (ICP)** = dividir pela média sobre toda a varredura (a grandeza normalmente usada em ALCHEMI) / **Máximo = 1** / **Bruto (por elétron)** |
| **Eixo X** | Alterna entre **mrad** e **θ_B** (em unidades do ângulo de Bragg da fila percorrida) |
| **Condições de Bragg** | Desenha linhas verticais em $\theta = n\,\theta_B$ |
| **Exportar CSV** | Escreve as curvas brutas de cada orientação, espessura, sítio e canal em um arquivo CSV ([abaixo](#exportação-csv)) |

⚠ **A normalização é apenas uma transformação de exibição.** A grandeza armazenada é o número de lacunas geradas por elétron incidente para um canal de camada e o número de fótons de raios X gerados por elétron incidente para uma série de linhas, e **Máximo = 1 é somente para exibição** — não deve ser usado como referência de ICP.

### Contraste e correlação

As últimas linhas da caixa de diagnóstico sob a curva mostram, para cada série, o **contraste** $(\max-\min)/\text{mean}$ e o **coeficiente de correlação** $r$ com a primeira série. A caixa é somente para leitura. Role para ver o restante ou selecione e copie o texto. O resumo ajuda a identificar as contribuições dos sítios. Duas séries com $r$ próximo de $+1$ variam de modo semelhante com a orientação, o que pode dificultar a distinção entre as contribuições dos sítios apenas com esses dados.

### Diagnóstico da base

As primeiras linhas da caixa de diagnóstico descrevem a base usada no cálculo.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ aptidão para ajuste NÃO avaliada (a v1 não certifica ajustes quantitativos de ocupação)
⚠ Experimental: confrontado apenas com um código multislice (beta-AlCo [001], 250 keV)
```

- **basis N (apenas centro + acrescentados pela união)** : tamanho da união verdadeira das reflexões sobre todas as orientações da varredura
- **s ≤ … Å⁻¹** indica um limite superior do argumento $s$ do fator de forma, estimado a partir do maior módulo de vetor da rede recíproca na base.
- **expanded-basis** multiplica por 1,25 o número solicitado de feixes por orientação e refaz a união das reflexões. Os rendimentos são recalculados no ponto central e nas duas extremidades da varredura. O diagnóstico divide a maior diferença absoluta pelo maior valor absoluto do rendimento recalculado, considerando todas as comparações. É uma **estimativa indireta do erro de convergência**.
- **aptidão para ajuste** aparece sempre como **NÃO avaliada** na v1. O diagnóstico tem três limitações conhecidas. O denominador é o maior valor absoluto
  do rendimento recalculado entre todas as comparações, os rendimentos não são normalizados e a diferença pode ser zero se a base selecionada
  não aumentar de fato. Por isso, classificar um resultado como apto poderia transmitir uma falsa segurança.
- **Experimental** : toda execução leva esta etiqueta junto com a faixa verificada, pois apenas β-AlCo foi conferido quantitativamente

⚠ **A v1 não certifica ajustes quantitativos de ocupação.** Quanto menor o valor bruto exibido, melhor, mas ele serve apenas de indicação. O diagnóstico usa **rendimentos sem normalização**. As variações de ICP após a divisão pela média da varredura podem ser maiores ou menores.

Nas situações a seguir são acrescentados mais avisos como linhas separadas (cada uma precedida de ⚠) na caixa de diagnóstico.

- **Tensão de aceleração de 30 kV até menos de 80 kV** — nessa faixa, a tabela de fatores de forma não garante a cobertura de $s$ até $16\ \text{Å}^{-1}$. A limitação não afeta o resultado enquanto o $s$ exigido pela base estiver dentro da faixa certificada. O programa **exibe um aviso e permite o cálculo**.
- **Truncamento do fator de forma** : onde $F(s)$ além da faixa certificada foi truncado a zero, **o limite de erro resultante $|F| \le \varepsilon$ é mostrado numericamente**. Nada é extrapolado em silêncio

---

## Exportação CSV {#exportação-csv}

**Exportar CSV** escreve uma tabela em formato longo precedida por um cabeçalho no formato `# key: value` (abreviado abaixo). O cabeçalho é escrito de modo que o próprio arquivo declare as condições necessárias para reproduzi-lo; `scan_origin_rotation_matrix` registra a orientação do cristal na origem da varredura (inclinação 0) como uma matriz de rotação por linhas. <!-- 261105Cl 監査: FormALCHEMI.cs buttonExport_Click の Key("scan_origin_rotation_matrix", ...) -->

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# model: LocalFormFactor (local form-factor approximation; NOT the two-momentum MDFF)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# cell_nm: a 0.808000 b 0.808000 c 0.808000 alpha 90.0000 beta 90.0000 gamma 90.0000 deg
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# processing_order: forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)
# basis: 202 beams (120 centre-only + 82 added by the union), hash 1F3A...
# expanded_basis_max_rel_diff: 9.500e-004
# fit_eligibility: NotEvaluated (v1 does not certify quantitative occupancy fits; raw diagnostic AcceptedForFit=True at tolerance 3e-3)
# occupancy_coupling: Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented
# verification: Experimental. Quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L). ...
# not_modelled: X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, background, specimen thickness distribution, specimen bending
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# site[AlM]: atom indices 0, occupancy from the crystal
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` / `dechannelled` / `total` são armazenados separadamente, de modo que **a contribuição da componente descanalizada pode ser avaliada posteriormente**. As colunas `*_conv` aparecem somente com o espalhamento angular ativado e contêm as curvas convoluídas: o arquivo carrega assim tanto o resultado bruto reprodutível quanto o de comparação com um experimento. Os valores são brutos (por elétron incidente) e não passam pela normalização de exibição; o separador decimal é sempre um ponto.

---

## Âmbito e limitações conhecidas

«Pode ser calculado» e «foi verificado quantitativamente» são coisas diferentes. Esta seção trata do segundo.

### Sem exatidão ±% geral — três coisas a separar

O ReciPro **não** apresenta deliberadamente uma exatidão geral do tipo «ocupações de sítio a ±N %». A revisão de Jones (2002) também não relata um erro de ocupação universal, e os números publicados nesse formato pertencem a um sistema medido por um procedimento: não são uma propriedade do método e menos ainda deste simulador.

Ao julgar um resultado, mantenha três coisas distintas separadas.

**Precisão** : o quanto o número é reprodutível — estatística de contagem, a barra de erro devolvida por uma regressão, a dispersão entre repetições. Um resíduo de ajuste pequeno, ou um coeficiente de correlação próximo de 1, não estabelece por si só que o modelo esteja certo. No caso discutido por Jones, acrescentar uma constante livre ao ajuste melhorou sua precisão sem demonstrar melhor exatidão.

**Viés do modelo** : o erro sistemático do próprio cálculo direto — a falta de correlação de sítio do termo descanalizado, a aproximação de fator de forma local, a ausência de distribuição de espessura e de curvatura (tudo abaixo). Física ausente desse tipo não diminui ao acumular mais contagens nem ao acrescentar pontos de varredura. (Ampliar a base é outra coisa: isso reduz o erro **numérico** de truncamento, que o [diagnóstico da base](#diagnóstico-da-base) informa separadamente.)

**Verificações independentes** : concordância com algo que não compartilha as mesmas premissas — e há dois níveis. A comparação com uma **implementação** formulada de modo independente (código contra código) testa a formulação e a programação; foi o que se fez aqui, para um sistema. A comparação com o **experimento**, que é a que confronta a física com a realidade, não foi feita.

### Faixa verificada quantitativamente

A verificação se limitou ao **β-AlCo [001] a 250 keV, canais Al-K / Co-K / Co-L**. A comparação inicial usou os dados de fatores de forma da v3 e um cálculo multislice independente com fônons congelados (py_multislice). Os valores abaixo correspondem às espessuras de 2, 4, 10, 20 e 30 nm, respectivamente. Cada valor é o resíduo RMS dividido pela variação pico a pico do ICP do py_multislice.

- **Sítio de Al (coluna leve)** — Al-K, 3,24, 1,60, 0,40, 0,37 e 0,55 %
- **Sítio de Co (coluna pesada)** — Co-K, 3,30, 1,09, 6,18, 9,08 e 8,43 %. Co-L, 4,07, 2,14, 16,52, 11,16 e 4,70 %

Os demais sistemas, elementos, camadas e tensões compatíveis não passaram pelas mesmas verificações quantitativas.

**Não foi feita nenhuma comparação com dados experimentais.** A comparação acima é entre códigos, no intervalo $t$ = 2–30 nm. O valor de 10–19 pontos percentuais citado na seção seguinte é um *diagnóstico* para isolar a causa da discrepância: não é uma correção aplicada pelo simulador, e a concordância obtida após aplicá-la não é reivindicada como verificação.

### Erro sistemático conhecido: o termo descanalizado não tem correlação de sítio

Na v1, o rendimento da componente descanalizada depende do fluxo coerente perdido em cada orientação, mas não tem correlação com o sítio. Essa componente pode reduzir a modulação do ICP. Uma possível explicação para a discrepância é que alguns elétrons espalhados por vibrações térmicas voltem a se canalizar preferencialmente nas colunas pesadas. Para Co-K a 10, 20 e 30 nm, a fração efetiva de fundo estimada por um ajuste com fundo constante superou a fração descanalizada calculada em **cerca de 10–19 pontos percentuais**.

→ **Nesta comparação, tanto para Co-K quanto para Co-L, os resíduos relativos foram maiores a 10, 20 e 30 nm do que a 2 e 4 nm. Para Al-K, o resíduo relativo ficou abaixo de 0,6 % a 10, 20 e 30 nm.** O modelo de reinjeção com correlação de sítio ficou para a v1.1 ou posterior.

### Não incluído no modelo direto

**Uma convolução com o alargamento angular, sozinha, não reproduzirá um experimento.** Nada do seguinte está incluído.

- **Distribuição de espessura** e **flexão** da amostra
- **Autoabsorção** de raios X
- **Eficiência e ângulo sólido do detector**
- **Fundo** (bremsstrahlung, linhas sobrepostas)

O **espalhamento angular do feixe incidente** (semiângulo de convergência, deriva) *é* modelado — veja **Espalhamento angular** na caixa Cálculo — mas convoluir com ele não substitui nenhum dos pontos acima.

### Linhas de baixa energia — onde a aproximação local é mais fraca {#local-approximation}

A matriz de ionização da v1 é função de um único vetor $G = \mathbf{g}_h - \mathbf{g}_g$ (a aproximação de fator de forma local). O ICSC afirma que isso é razoável para camadas internas fortemente ligadas cuja emissão característica está **acima de cerca de 3–4 keV** (Oxley & Allen 2003, p. 941).

⚠ **Esse valor é um guia empírico e dependente do modelo, não um corte rígido — e o ReciPro não o usa para rejeitar nada.** Linhas abaixo dele são calculadas normalmente e muitas vezes são justamente as de interesse: Al-K está em 1,49 keV e Co-L em 0,79 keV, e ambas pertencem ao conjunto β-AlCo usado na comparação entre códigos acima.

Esse valor indica quando a descrição por um **único** vetor $G$ começa a ser insuficiente. Em geral, quanto menor a perda de energia, maior a deslocalização espacial da ionização de camadas internas pelo feixe de elétrons. Note o que a aproximação mantém e o que descarta: $F_c(|G|/2)$ depende do momento, portanto um alcance de interação finito **é** mantido; o que se perde é a dependência separada das duas transferências de momento, isto é, a estrutura não local da MDFF completa. Conforme a deslocalização cresce, é essa estrutura descartada que passa a importar.

A energia da linha, por si só, não certifica um resultado: entram a extensão espacial da camada, a orientação, a espessura e os vetores recíprocos que a base realmente exige. Trate 3–4 keV como um sinal para olhar com mais cuidado, não como uma marca de aprovação. Quando houver escolha, comparar linhas de **energia semelhante** tende a tornar mais comparável o viés de deslocalização das duas; Jones (2002) recomenda exatamente isso como primeiro passo prático e, como segundo, preferir uma fila sistemática a um eixo de zona — que é a geometria calculada pela v1 (um eixo de zona canaliza mais fortemente, mas exige uma correção de deslocalização maior).

⚠ Energias de emissão baixas também sofrem mais fortemente com a **autoabsorção de raios X** — embora o quanto dependa da composição da amostra e de suas bordas de absorção, do caminho percorrido e do ângulo de saída, não apenas da energia emitida. É uma fonte de erro **separada**, não modelada de forma alguma (veja [Grandeza de saída](#output-quantity) acima), e afeta a comparação com um experimento independentemente do que faça a aproximação local.

### Premissas do modelo

- **Somente aproximação de traçador** : a superposição linear das respostas de sítio só vale no limite diluído em que o dopante não perturba o campo de onda elástico. A VCA a concentração finita está fora do escopo da v1
- **Aproximação de fator de forma local** : a matriz de ionização $\mu$ ([A3.6](../appendix/a3-bloch-wave/alchemi.md)) é função apenas de $G = \mathbf{g}_h - \mathbf{g}_g$, e não da MDFF de dois momentos (Modelo A de OAR 1999). A aproximação é mais fraca para camadas K de elementos leves e bordas de baixa energia — veja [acima](#local-approximation)
- **Lacunas para os canais de camada, fótons de raios X gerados para as séries de linhas** : o rendimento de fluorescência e a ramificação de linhas são aplicados somente às séries de linhas, sem a cascata Auger
- **A faixa de tensão de aceleração aceita é de 30–400 kV.** De 80 a 400 kV, há garantia de cobertura de toda a faixa até $s = 16\ \text{Å}^{-1}$. Nas tensões mais baixas aceitas, a faixa certificada de $s$ pode ser menor.

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação CBED](3-cbed-simulation.md)
- [Cálculo dinâmico (núcleo comum)](../appendix/a3-bloch-wave/calculation.md)
- [Simulação STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, que usa a mesma base de dados de ionização
- [Interação do feixe](../3-beam-interaction.md) — dados de seções de choque e bordas de absorção
