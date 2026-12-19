# Simulação STEM

A **simulação STEM (Scanning Transmission Electron Microscopy)** calcula imagens de microscopia eletrônica de transmissão por varredura usando o método de ondas de Bloch.

![Simulador no modo STEM](../../assets/cap-pt-auto/FormImageSimulator-stem.png)

> Esta página lista todas as configurações que aparecem à direita quando **Modo de imagem = STEM**. Para os controles de exibição do resultado, brilho e normalização à esquerda, consulte a [página de visão geral](index.md). Apenas o **alvo de exibição** específico do STEM é repetido abaixo.

---

## Visão geral

Um feixe eletrônico convergente é varrido sobre a amostra, e os elétrons transmitidos e espalhados em cada posição de varredura são coletados por detectores anulares. O ReciPro calcula a imagem STEM com o método de ondas de Bloch (cálculo dinâmico).

### Fluxo de cálculo

1. Resolver a difração dinâmica para as direções de incidência da sonda convergente, com um dos dois [métodos de cálculo](#calculation-methods).
2. Integre a intensidade espalhada sobre a faixa angular do detector.
3. Tanto as contribuições de espalhamento elástico quanto de espalhamento térmico difuso (TDS) podem ser calculadas.

Consulte o [Apêndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md) para a teoria.

---

## Tipos de detector

| Detector | Faixa angular | Contribuição principal | Contraste |
|----------|-------------|-------------------|----------|
| **BF** (campo claro) | 0 – ângulo de convergência | Elástico | Contraste de fase |
| **ABF** (campo claro anular) | Parte interna do ângulo de convergência | Elástico | Sensível a elementos leves |
| **LAADF** (campo escuro anular de baixo ângulo) | Logo fora do ângulo de convergência | Elástico + TDS | Sensível a deformações |
| **HAADF** (campo escuro anular de alto ângulo) | Bem fora do ângulo de convergência | TDS (inelástico) | Contraste-Z ($\propto Z^2$) |

> **Configurações típicas de detector** (cada uma disponível com um clique no menu de clique direito das opções STEM, todas com ângulo de convergência α = 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## Parâmetros da amostra

![Parâmetros da amostra](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espessura** : espessura da amostra (nm). Este valor é ignorado no modo **Imagem em série**.

---

## Condições TEM

![Condições TEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parâmetro | Descrição | Padrão / típico |
|-----------|-------------|-------------------|
| **Tensão de acel.** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Tensão de aceleração (kV). O comprimento de onda do elétron corrigido relativisticamente é exibido ao lado | 200 kV |
| **Desfoco Δf** | Desfocagem da lente objetiva (formadora da sonda) (nm) | −57.8 nm |
| **Cs** | Coeficiente de aberração esférica (mm). Afeta o tamanho da sonda | 0.5–1.0 mm |
| **Cc** | Coeficiente de aberração cromática (mm) | 1.0–2.0 mm |
| **ΔV** | Largura a meia altura da dispersão de energia dos elétrons (eV) | 0.5–2.0 eV |

> **β (semiângulo de iluminação) está desativado no modo STEM**, porque o ângulo de convergência α assume o seu papel. A desfocagem e Cs entram na sonda pela mesma função de aberração $\chi$ do HRTEM (Δf negativo = subfoco; veja [Simulação HRTEM](1-hrtem-simulation.md#tem-conditions)). O menu de clique direito de **Condições TEM** (zerar aberrações, desfoco de Scherzer, predefinições de microscópio) também funciona aqui.

---

## Opções STEM (óptica)

![Opções STEM (óptica)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Defina a geometria da sonda convergente e do detector anular. Cada ângulo também é exibido convertido em um raio no espaço recíproco $\sin\theta/\lambda$ (nm⁻¹) à direita.

| Parâmetro | Descrição | Padrão / típico |
|-----------|-------------|-------------------|
| **Semiâng. conv. α** | Semiângulo da sonda convergente (mrad). Valores maiores geram uma sonda mais fina e alteram o contraste de difração | 25 mrad (padrão); 15–25 mrad |
| **Detector anular — Interno** | Semiângulo interno de coleta do detector anular (mrad). O sinal dentro desse ângulo é excluído | 0 (padrão); BF: 0, HAADF: 80 |
| **Detector anular — Externo** | Semiângulo externo de coleta do detector anular (mrad). O sinal fora desse ângulo é excluído | 20 (padrão); BF: 5, HAADF: 250 |
| **Tamanho efetivo da fonte (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Tamanho efetivo da fonte de elétrons (pm). Aplicado após o cálculo como uma convolução gaussiana de cada imagem Elástico / TDS / EDX. Valores maiores borram a imagem e reduzem o contraste de detalhes finos | 20 pm (padrão) |

Os ângulos do detector se aplicam apenas à imagem STEM de referência (Elástico / TDS / Elástico & TDS); os mapas STEM-EDX não os usam. Os padrões valem apenas na primeira execução; depois disso, os últimos valores usados são restaurados.

---

## Opções STEM (simulação)

![Opções STEM (simulação)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : como a imagem é calculada: **Auto** (padrão), **Matriz comum** ou **Por direção**. Veja [Métodos de cálculo](#calculation-methods). A linha que começa com “→” mostra o método para as condições atuais: para Matriz comum, o número de matrizes (antes de a simetria do cristal reduzi-lo) e a sua dimensão (o número de feixes em uma matriz); para Por direção, o motivo pelo qual Matriz comum não pode ser usada, se houver. Os campos que o método não usa ficam ocultos; as configurações cuja alteração poderia permitir Matriz comum continuam visíveis.
- **Camadas HOLZ** (somente Matriz comum) : número de zonas de Laue de ordem superior incluídas de cada lado da zona de ordem zero, **Auto** (padrão) ou de 0 a 3. Veja [Camadas HOLZ](#holz-layers).
- **Limite de espalhamento elástico** (somente Matriz comum) : maior ângulo de espalhamento elástico incluído no cálculo (mrad). Ele substitui **Ondas**: um limite maior coloca mais feixes em cada matriz e torna o cálculo mais demorado. É independente do ângulo externo do detector. **Auto** inclui os vetores de onda transversais até a borda da sonda, $\sin\alpha/\lambda$, mais 20 nm⁻¹, e pelo menos até 30 nm⁻¹; a 200 kV e α = 25 mrad, isso corresponde a cerca de 75 mrad. Quando o anel da primeira zona de Laue precisa ser incluído, Auto amplia o limite, se possível. O espalhamento elástico além do limite não está na imagem: com um limite de 75 mrad, a imagem de um detector de 80–250 mrad contém apenas TDS e é nula para uma rede estática. O TDS é calculado em todo o detector.
- **Resolução angular** : passo entre as direções de incidência da sonda (mrad, padrão 0.4). Valores menores amostram a sonda com mais detalhe, mas são mais lentos. Matriz comum divide os vetores da rede recíproca em passos iguais, não maiores que esse valor, e a linha abaixo do campo mostra o resultado (por exemplo, `13,053 direções incidentes, passo 0.388 mrad`). Por direção usa uma grade quadrada $N\times N$ com $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, da qual só são calculadas as direções dentro de um disco cerca de 5 % maior que o ângulo de convergência (margem para a interpolação), e a linha mostra a grade (por exemplo, `Grade: 132²`). Em ambos, o número de direções cresce com o quadrado de $\alpha/\Delta\alpha$. Para a convergência medida, veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espessura da fatia (TDS)** (somente Por direção) : espessura de fatia da amostra (nm, padrão 1, intervalo 0.1–10) usada ao calcular a intensidade TDS (térmico-difuso, inelástico). Valores menores são mais precisos, mas mais lentos.
- **Usado** (**Base usada** para Por direção) : as linhas na parte inferior do quadro descrevem o cálculo da imagem exibida. Para Matriz comum, elas dão o número de matrizes resolvidas, a sua maior dimensão, as camadas HOLZ e o limite de espalhamento elástico. Uma linha laranja significa que falta todo ou parte do anel da primeira zona de Laue, embora o seu amortecimento térmico estimado seja fraco; as intensidades de campo claro de amostras espessas podem então estar vários por cento altas demais. Para Por direção, veja [Feixes de Por direção](#per-direction-basis). Para ver os detalhes, aponte para a barra de status ou use a macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

!!! tip "Para um primeiro cálculo"
    Deixe **Método**, **Camadas HOLZ** e **Limite de espalhamento elástico** em **Auto**. A linha “→” mostra o método antes do cálculo, e as linhas na parte inferior do quadro mostram o que foi usado para a imagem exibida. Antes de comparar intensidades de forma quantitativa, verifique a convergência como descrito em [Precisão e limites](#method-accuracy).

| | Matriz comum | Por direção |
|---|---|---|
| Matrizes a resolver | Uma matriz compartilhada por muitas direções de incidência | Uma matriz para cada direção de incidência |
| Grade das direções de incidência | Alinhada com a rede recíproca | Quadrada |
| Entre as direções | Sem interpolação | As amplitudes são interpoladas |
| Feixes em uma matriz | Todos os feixes dentro de **Limite de espalhamento elástico**, nas zonas de Laue dadas por **Camadas HOLZ** | Aproximadamente o número pedido em **Ondas** |
| TDS (padrão) | Usa os momentos individuais das duas ondas que interferem; integração numérica na profundidade (Gauss–Legendre) | Aproximação local do núcleo do detector; integração por fatias |
| Aplica-se a | Feixe ao longo de um eixo de zona de índices baixos e perpendicular à superfície da amostra; parâmetros de deslocamento isotrópicos ou rede estática | Qualquer orientação, parâmetros de deslocamento anisotrópicos, STEM-EDX |

**Auto** usa Matriz comum quando possível e Por direção nos demais casos. Além das condições da tabela, Auto exige memória suficiente e uma dimensão estimada das matrizes de no máximo 20.000 (com TDS, também uma estimativa de no máximo 5.000 vetores de onda transversais na superfície de saída). Se **Camadas HOLZ** também estiver em Auto, a zona de Laue de primeira ordem só é incluída quando se prevê que o seu anel seja visível. Se com isso as matrizes ficarem grandes demais, o ReciPro volta primeiro ao limite habitual do ângulo de espalhamento elástico e depois tenta 0 camadas. Se você mesmo escolher Matriz comum e ela não puder ser usada, o ReciPro mostra o motivo e não calcula. A macro `STEM.RunInfo()` informa qual método foi usado para a imagem exibida.

**Por que muitas direções podem compartilhar uma matriz.** Em um cristal perfeito, as ondas incidentes cujos vetores de onda transversais diferem por um vetor da rede recíproca perpendicular ao feixe se misturam com o mesmo conjunto de ondas difratadas. As suas soluções são colunas diferentes de uma mesma matriz de espalhamento e podem ser calculadas juntas. Isso é conhecido como a diagonalização em blocos do problema pela simetria de translação. O ReciPro obtém apenas as colunas necessárias da matriz de espalhamento, propagando as ondas através do cristal com transformadas rápidas de Fourier (FFT). Ele não monta a matriz de estrutura completa nem a diagonaliza. Quando a grade das direções de incidência está alinhada com a rede recíproca, cada amplitude de que a imagem precisa é calculada diretamente, sem interpolação. Para a teoria e a bibliografia, veja o [Apêndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Exemplo.** Espinélio (MgAl₂O₄) ao longo de [001] a 200 kV, com α = 25 mrad e resolução angular de 0,4 mrad: o passo passa a ser 0,388 mrad e a sonda contém 13 053 direções de incidência. Com 0 camadas HOLZ, elas compartilham 256 matrizes, cerca de 51 direções cada uma, e a simetria do cristal deixa 45 matrizes a resolver. Cada matriz contém cerca de 460 feixes; essa é a sua dimensão.

Com o limite automático, cada matriz é maior que os 80 feixes de Por direção, mas há muito menos matrizes e não é preciso diagonalizá-las. Neste exemplo, com $B$ = 0,5 Å², uma espessura de 20 nm e uma imagem de campo claro de 512 × 512 pixels, Matriz comum levou 2 s em um PC com processador de 16 núcleos (AMD Ryzen 9 9950X); Por direção levou 2 s com 80 feixes e 22 s com 300 feixes. A razão depende do cristal e das condições, e a precisão das imagens também varia com o método e o número de feixes.

### Precisão e limites {#method-accuracy}

- Por direção interpola as amplitudes entre as direções de incidência. Isso pode alterar as intensidades locais e o contraste, sobretudo em amostras espessas. Matriz comum não tem esse erro.
- Nos dois métodos, uma **Resolução angular** grosseira representa mal as bordas da abertura e do detector. Isso importa mais para detectores de campo claro estreitos e aberrações grandes.
- Para verificar um resultado, reduza **Resolução angular** e compare tanto a média quanto o contraste da imagem. Depois altere **Limite de espalhamento elástico** e **Camadas HOLZ** (Matriz comum) ou **Ondas** (Por direção).
- Nenhum dos dois métodos calcula a difração dos elétrons depois do espalhamento difuso, de modo que a distribuição do TDS no ângulo de espalhamento tem um erro. A tabela compara Matriz comum com um cálculo multislice de fônons congelados (abTEM) para Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² e 40 nm, com média sobre 16 posições da sonda. A parte elástica concordou dentro de 1 % do detector de campo claro até o anular de baixo ângulo. No campo claro estreito (0–5 mrad), o TDS calculado é apenas 39 % da intensidade difusa da referência; a parte difusa é ali cerca de 2 % da intensidade total.

    | Detector (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensidade difusa com fônons congelados | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

### Camadas HOLZ {#holz-layers}

Com 0, o potencial do cristal é projetado ao longo do feixe e só a zona de Laue de ordem zero é calculada. Com 1, a primeira zona de Laue é incluída dos dois lados; com o mesmo limite de espalhamento elástico, a dimensão das matrizes aproximadamente triplica e, nos nossos testes, o cálculo demorou de 2 a 11 vezes mais. A tabela dá a razão entre a média da imagem com 0 e com 1 para oito cristais ao longo de [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quartzo e espinélio; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, feixes até 30 nm⁻¹ em ambos). Ela mostra o efeito das camadas, não o erro em relação a um experimento.

| Detector (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Média da imagem, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Quando as vibrações térmicas são fracas, mais elétrons são espalhados para o anel HOLZ e perdidos do campo claro. Para Al₂O₃ com $B$ = 0,2 Å², a média de campo claro com 0 foi maior que com 1, com uma diferença que cresceu com a espessura até 1,7 % a 40 nm.

**Auto** normalmente usa 0. Ele estima por $\exp(-B p^2/2)$ quanto do primeiro anel resta depois do amortecimento térmico, em que $p$ é o raio do anel para um feixe ao longo do eixo de zona (nm⁻¹) e $B$ o menor parâmetro de deslocamento dos átomos (nm²; 1 Å² = 0,01 nm²). Se esse valor for 0,2 ou mais, ele tenta 1 e, se o limite de espalhamento elástico também for automático, amplia o limite para além do anel quando possível. Se as matrizes ficassem grandes demais ou o eixo de zona não permitir, é usado 0. Para intensidades absolutas em ângulos altos, compare com 1 e um limite de espalhamento elástico maior.

### Feixes de Por direção {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usada** / **Feixes elásticos no anel** : duas linhas na parte inferior do quadro que descrevem a base de feixes da imagem STEM exibida; mostram “—” até o primeiro cálculo. A primeira linha dá o número de feixes e, em eixo de zona, o número em cada camada *l* da zona de Laue: `l=0` é a zona de Laue de ordem zero, e *l* positivo o lado da esfera de Ewald, onde aparece o anel HOLZ (por exemplo `Base usada: 305 feixes (l=-1/0/1: 92/121/92)`); fora de um eixo de zona, mostra “fora do eixo de zona”. A segunda linha conta os feixes elásticos cujo centro cai dentro do anel do detector, e quantos deles são feixes HOLZ. Num eixo de zona, uma terceira linha abaixo indica o anel HOLZ mais baixo cujos feixes podem chegar ao detector e quantos feixes da sua faixa estão na base (por exemplo `Anel HOLZ 111–114 mrad (l=1): 44 de 228 feixes da faixa`). A faixa são os feixes dessa camada que alguma direção de incidência do cone da sonda excita exatamente ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, uma estimativa paraxial); eles saem entre os dois ângulos mostrados (do centro à borda do cone, para o eixo de zona exato), de modo que a intensidade elástica do anel só chega à imagem por meio deles. Uma camada cujas reflexões têm todas fator de estrutura nulo (por exemplo *l* = 2 ao longo de Si [111]) é pulada, embora o espalhamento múltiplo ainda possa dar-lhe alguma intensidade; em células unitárias grandes a faixa é estimada a partir de uma amostra e marcada com “~”. A segunda e a terceira linhas ficam laranja enquanto menos da metade da faixa estiver incluída. O laranja é um lembrete para verificar o resultado aumentando o número de feixes; não significa que o resultado esteja errado. A base padrão toma primeiro os feixes de maior importância estimada e, em testes a 200 kV (convergência de 25 mrad, detector de 80–200 mrad, espessura 20–80 nm), a diferença da média da imagem em relação a um cálculo de referência já era pequena antes de metade da faixa entrar. Si [001] (anel a 96–99 mrad, 352 feixes de faixa): 1,5 % com 300 feixes, 68 deles da faixa, e 1,0 % com 600 e 128. Au [001] (111–114 mrad, 228 feixes de faixa): 2,9 % com 300 e 44, e 1,1 % com 600 e 108. Si [111] (*l* = 3, 126–129 mrad): 1,6 % com 300 e nenhum. Os feixes HOLZ (*l* ≠ 0) também são tomados em pares (g, −g) e entram só quando o par é suficientemente importante: a 200 kV com 80 feixes, Si [001] toma 24 e Si [111] 36, enquanto Au [001] e SrTiO₃ [001] não tomam nenhum. A base contém os dois lados da camada zero: os feixes candidatos são fechados sob g → −g, de modo que a camada −l tem tantos feixes quanto a camada +l. Cada par é ordenado pela soma da sua importância de primeira ordem, $\min(1, |U_g/Q_g|)$ com média sobre o círculo de convergência, em que $Q_g$ inclui a variação com a direção de incidência. Essa ordenação fixa o número de feixes em cada camada de Laue. A camada zero é então preenchida em ordem de $|g|$ por grupos completos de mesmo $|g|$, incluindo as reflexões proibidas que o espalhamento múltiplo dentro da camada zero pode excitar; por isso o total pode diferir um pouco do número pedido. A propriedade de macro `STEM.HolzBothSides = false` volta à base de um só lado (sobretudo o lado da esfera de Ewald, que, em testes, deu um TDS alguns por cento baixo demais mesmo com muitos feixes), e a propriedade experimental `STEM.TdsKernel` escolhe o núcleo de detector do cálculo de TDS. A primeira linha indica essas opções quando estão ativadas. Após o cálculo, aponte para a barra de status para ver a faixa de cada camada no plano; a função de macro `STEM.BasisSummary()` retorna o mesmo detalhamento.

---

## Modo único/série

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modo único/série](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagem única** : calcula uma imagem STEM na espessura atual.
- **Imagem em série** : gera uma série de imagens com a espessura / desfocagem variada em etapas (definidas por **Início / Passo / Núm**; a lista abaixo também pode ser editada diretamente).

---

## Propriedades da imagem

![Propriedades da imagem](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamanho (L×A)** : número de pixels na imagem varrida (padrão 512×512). A autossolução e o cálculo de $I(Q)$ (Estágios 1–4 na barra de status) não dependem dele; ele entra apenas na síntese final da imagem no espaço real a partir dos coeficientes $I(Q)$, cujo custo é proporcional a pixels × número de vetores $Q$.
- **Resolução** : resolução de amostragem (pm/px).

---

## Ondas

![Ondas](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Usado somente por Por direção**; o campo fica oculto quando Matriz comum se aplica. Número de ondas de Bloch solicitado para o método de Bethe (padrão 80). O custo do problema de autovalores cresce com o cubo desse número. **O valor padrão serve para uma visão rápida; verifique o resultado aumentando o número.** A tabela mostra a diferença da média da imagem (TDS e total, a maior entre 20 e 80 nm) em relação a um cálculo de referência com 600–2000 feixes, a 200 kV com semiângulo de convergência de 25 mrad, detector de 80–200 mrad e $B$ = 0,5 Å². Pixels individuais podem diferir mais (33 % do máximo da imagem para SrTiO₃ com 80 feixes). A própria referência tem incerteza de cerca de 1 % para Fe₃O₄. As diferenças nem sempre diminuem de forma constante; portanto, compare mais de dois números. Cristais com célula unitária grande (p. ex., ortopiroxênio) podem precisar de 1000 ou mais. Em imagens BF e ABF (0–10 e 11–22 mrad), os maiores erros por pixel foram de 1–2 % para Si e 6–11 % para SrTiO₃ com 300 feixes, e de 1 % e 2–4 % com 600. Em mapas EDX de SrTiO₃ (até 39 nm de espessura), foram de 3–6 % com 128 feixes e de cerca de 1 % com 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Cristal e direção | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## Função de transferência de contraste (STEM) {#ctf-stem}

A caixa de seleção **Função de transferência de contraste (CTF)** em **Condições TEM** abre a mesma janela de CTF do modo HRTEM. No modo STEM ela oferece duas opções:

- **Imagem coerente** : traça $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF e ACTF como no HRTEM, mas $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ é obtido do tamanho efetivo da fonte ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), e PCTF / ACTF são cortadas no ângulo de convergência.
- **Imagem incoerente** : traça a função de transferência incoerente, calculada integrando a função da lente sobre a sobreposição de duas aberturas formadoras de sonda (amostragem 192 × 192 da abertura) e multiplicando por $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Alvo de exibição STEM (lado do resultado) {#stem-display-target}

![Imagem STEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

A chave de exibição no canto inferior esquerdo da janela seleciona qual componente de espalhamento da imagem STEM já calculada deve ser mostrado (alternável sem recalcular).

| Alvo de exibição | Descrição |
|----------------|-------------|
| **Elástico** | Imagem somente de espalhamento elástico |
| **TDS** | Imagem somente de espalhamento térmico difuso |
| **Elastic & TDS** | Soma de elástico + TDS |
| **EDX** | Mapa de raios X característicos. A linha a exibir (por exemplo `O-K`) é escolhida na caixa de combinação abaixo, e **EDX comum** em *Normalização* coloca os canais da mesma grandeza (canais de camada: vacâncias; séries de linhas: fótons de raios X) em uma única faixa de exibição compartilhada, de modo que trocar entre eles não reescala a imagem |

!!! note
    As três imagens são reconstruídas a partir da parte real da soma de Fourier, de modo que **Elastic & TDS** é exatamente a soma das outras duas. Até a versão 4.944 tomava-se o módulo, o que quebrava essa identidade e clareava levemente os pixels escuros. Veja [Reconstrução de uma imagem real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valores dos pixels"
    **Elástico**, **TDS** e **Elastic & TDS** dão a fração de elétrons incidentes que chega ao detector, de modo que um detector que cobre todos os ângulos dá 1 com espessura 0. Esses valores são gravados no TIFF quando **Min** / **Max** em *Normalização* estão desmarcados, e são retornados pela função de macro `STEM.GetImageValues()`. Até a versão 4.956 dividia-se por (div/2)², onde div é o número de direções da sonda ao longo de um lado da grade (`Grid: div²` em **Resolução angular**), em vez do número de direções incidentes; por isso os valores eram cerca de 2,7 vezes maiores, por um fator que depende levemente de div. As imagens exibidas não mudam. A faixa do detector inclui seu ângulo interno e exclui o externo, de modo que detectores anulares adjacentes não contam duas vezes um feixe elástico situado no limite entre eles.

---

## Mapas elementares STEM-EDX {#stem-edx}

![Mapas elementares STEM-EDX](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marque **Calcular mapas EDX** para calcular mapas de raios X característicos junto com a imagem do tipo ADF. Não se trata de um modo separado: os sinais elástico, TDS e EDX saem todos da mesma execução STEM, e depois é possível alternar entre eles em [Imagem STEM](#stem-display-target) sem recalcular.

Não há seletor de elementos. Quando a caixa está marcada, **todos os canais elemento/camada que podem ser calculados para este cristal nesta tensão de aceleração** são computados, e a linha abaixo da caixa de seleção os lista (por exemplo `3 mapa(s): O-K, Mg-K, Al-K`). Um canal está disponível quando a tensão de aceleração está na faixa de 30–400 kV (a faixa da tabela fornecida), a borda de ionização fica abaixo dela e a camada é coberta pelos dados fornecidos com o programa — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); os canais L e M somam as subcamadas presentes. A tabela fornecida armazena fatores de forma de ionização totalmente relativísticos para todos os canais até um vetor de espalhamento de 16 Å⁻¹, ou menos em tensões de aceleração baixas. Nada é extrapolado: onde o cálculo precisa de um vetor de espalhamento maior do que o coberto por uma linha da tabela, o fator de forma é zerado e o canal é marcado com ⚠ na caixa de combinação de EDX. Se nada estiver disponível, a execução é recusada com uma mensagem explicativa, em vez de produzir um mapa vazio.

A grade de direções de incidência da sonda é informada abaixo de **Resolução angular** em *Opções STEM (simulação)*; enquanto **Calcular mapas EDX** estiver marcado, ela acrescenta a divisão recomendada, por exemplo `Grade: 132² (recomendado: ≥48²)`. Essa grade é definida pela **Resolução angular** e pelo ângulo de convergência; veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Abaixo da divisão recomendada, o resíduo hermitiano ±q pode exceder a tolerância e abortar a execução; por isso o valor fica laranja e um diálogo de confirmação aparece antes do início do cálculo.

!!! warning "O que os valores representam"
    Para um canal de camada (K, L, M), o mapa é o **número de vacâncias de camada interna geradas por elétron incidente**; não se aplica o rendimento de fluorescência. Para uma série de linhas (Kα, Kβ, Lα, Lβ, Mα), calculada quando **Séries de linhas (Kα, Lα…)** está marcada, é o **número de fótons de raios X gerados por elétron incidente**, em todas as direções e antes da detecção: aplicam-se o rendimento de fluorescência, as cascatas Coster–Kronig e radiativas e a ramificação das linhas (xraylib 4.2.1), mas não a cascata Auger. Ambos são grandezas do modelo, não contagens previstas de raios X: autoabsorção na amostra, ângulo sólido do detector e eficiência do detector **não** são aplicados. Use os mapas para a distribuição espacial e para comparar espessura ou orientação, não para quantificação absoluta.

### Parâmetros do detector (reservados)

**Autoabsorção**, **Ângulo de saída** e **Detector** estão presentes no painel, mas desativados: pertencem ao modelo de detector que ainda não está implementado. São exibidos para que o painel não mude de posição quando o modelo for incorporado. O efeito que terão difere em natureza:

| Fator | Contraste pixel a pixel em um mapa | Razão entre mapas de elementos |
|---|---|---|
| Autoabsorção (ângulo de saída) | **altera** | **altera** |
| Janela / camada morta / eficiência do detector | sem efeito | **altera fortemente** |
| Ângulo sólido do detector, corrente do feixe, tempo de permanência | sem efeito | sem efeito |

A última linha é o motivo pelo qual o ReciPro não expõe corrente do feixe nem tempo de permanência: eles multiplicam todos os pixels de todos os mapas pelo mesmo número, cancelam-se em qualquer razão e ficam invisíveis após a normalização de exibição.

### Precisão e custo

O STEM-EDX usa [Por direção](#calculation-methods) e não impõe nenhum limite extra ao número de feixes nem à espessura da fatia. Por isso, com **Método** em Auto, marcar **Calcular mapas EDX** também muda para Por direção a imagem STEM do mesmo cálculo. Para comparar imagens com e sem EDX, use o mesmo método e o mesmo número de **Ondas**.

A precisão fica a cargo do usuário, exatamente como no caso do número de ondas ou da resolução angular. Como referência, o erro de integração em profundidade cresce aproximadamente em proporção a **Espessura da fatia (TDS)** — cerca de 2–3 % a 1 nm, 4–8 % a 2 nm e 12–23 % a 4 nm (relativo ao pico, SrTiO₃ a 39 nm). Reduzir a espessura da fatia à metade reduz o erro aproximadamente à metade e praticamente dobra o trabalho de integração em profundidade.

Com aberrações definidas (por exemplo Cs = 1 mm com desfocagem de Scherzer a α = 25 mrad), a fase de aberração oscila rapidamente sobre a grelha de direções da sonda, e o STEM-EDX pode recusar o cálculo com um erro *non-Hermitian residual* mesmo com uma grelha fina — esta recusa protege o mapa de artefactos de grelha de alguns por cento. Reduza o Cs e a desfocagem (a média de varrimento de um mapa EDX não depende de todo das aberrações), ou torne a **Resolução angular** bastante mais fina aceitando um cálculo mais longo.

---

## Custo computacional

A simulação STEM é computacionalmente cara, portanto defina os parâmetros a seguir adequadamente.

| Fator | Impacto |
|--------|--------|
| **Ângulo de convergência** | Maior → mais sobreposição dos discos CBED → custo maior |
| **Ondas de Bloch** (Por direção) | O custo do problema de autovalores escala com N³ |
| **Limite de espalhamento elástico** (Matriz comum) | A dimensão das matrizes cresce com o seu quadrado; o tempo e a memória também aumentam |
| **Camadas HOLZ** (Matriz comum) | Nos nossos testes, 1 demorou de 2 a 11 vezes mais que 0 |
| **Espessura** (Matriz comum) | Maior → as ondas são propagadas por uma distância maior → mais tempo |
| **Resolução angular** | Mais fina → mais precisa, mas o custo escala com N² |
| **Pixels da imagem (Tamanho)** | Apenas a síntese final no espaço real (pixels × número de vetores $Q$); os Estágios 1–4 não dependem dele |

---

## Importância do fator de temperatura

Para a simulação HAADF-STEM, os átomos devem ter um fator de temperatura isotrópico (fator de Debye-Waller) diferente de zero. Use valores conhecidos, por exemplo os da literatura. Se o valor for desconhecido, pode-se usar $B \approx 0.5\ \text{Å}^2$ em um cálculo de teste. Com um fator de temperatura nulo, a intensidade TDS é zero e a imagem HAADF não é calculada corretamente.

A forma de calcular o sinal TDS depende do [método](#calculation-methods): por padrão, Matriz comum usa os momentos individuais das duas ondas que interferem, e Por direção uma aproximação local do núcleo do detector, menos precisa para detectores estreitos, elementos pesados e tensões de aceleração baixas. Nenhum dos dois métodos calcula a difração posterior ao espalhamento difuso. Consulte [Precisão e limites](#method-accuracy) antes de usar intensidades absolutas.

| Detector | Faixa | Contribuição principal |
|----------|-------|-------------------|
| BF, ABF | Dentro do ângulo de convergência | Elástico |
| LAADF, HAADF | Fora do ângulo de convergência | Inelástico (TDS) |

---

## Comparação com o Dr. Probe

Confirmou-se que as simulações STEM do ReciPro concordam estreitamente com a amplamente utilizada GUI Dr. Probe (v1.10). A figura abaixo compara as duas para os detectores BF, ABF, LAADF e HAADF ao longo de uma série de espessuras (2.96–60.05 nm), tanto sem aberração (esquerda) quanto com Cs = 0.2 mm, desfocagem = −25.9 nm (direita). Os dois códigos concordam em todos os tipos de detector e espessuras. A comparação foi feita com o ReciPro v4.854, antes de mudanças posteriores na base de feixes e na normalização.

![Comparação de simulação STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Um relatório mais detalhado está disponível em PDF: [Comparação de simulações STEM pela GUI Dr. Probe (v1.10) e ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparação com o py_multislice

Os mapas STEM-EDX do ReciPro também foram verificados contra o [py_multislice](https://github.com/HamishGBrown/py_multislice), um código multislice / fonão congelado independente. A figura compara os mapas O-K, Ti-K e Sr-L de SrTiO₃ [001] a 200 kV numa série de espessuras (3,91–62,48 nm), sem aberrações (à esquerda) e com Cs = 0,2 mm, desfocagem = −25,9 nm (à direita).

![Comparação de simulações STEM-EDX: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

As formas normalizadas dos mapas concordam em 1–2 % para Ti-K e Sr-L no limite fino. Os **totais** diferem em ±10–17 % porque os dois códigos obtêm as secções eficazes de ionização de fontes diferentes (Bote–Salvat no ReciPro, tabelas do grupo Allen no py_multislice). A razão ReciPro / py_multislice também cai com a espessura, porque o modelo absortivo do ReciPro remove os eletrões dispersos termicamente enquanto o fonão congelado os mantém a ionizar — o que quantifica o erro prático da aproximação absortiva para EDX.

O relatório completo, com as curvas quantitativas e a análise em frequência espacial, está disponível em PDF: [Comparação de simulações STEM-EDX por py_multislice e ReciPro (v4.945, conjunto de dados de ionização v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Veja também

- [Simulador HRTEM/STEM (visão geral)](index.md)
- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Apêndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
