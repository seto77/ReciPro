# Simulação STEM

A **simulação STEM (Scanning Transmission Electron Microscopy)** calcula imagens de microscopia eletrônica de transmissão por varredura usando o método de ondas de Bloch.

![Simulador no modo STEM](../../assets/cap-pt-auto/FormImageSimulator-stem.png)

> Esta página lista todas as configurações que aparecem à direita quando **Modo de imagem = STEM**. Para os controles de exibição do resultado, brilho e normalização à esquerda, consulte a [página de visão geral](index.md). Apenas o **alvo de exibição** específico do STEM é repetido abaixo.

!!! tip "Para um primeiro cálculo"
    1. Na janela principal, escolha o cristal e a direção do feixe. Selecione **STEM**.
    2. Defina a tensão de aceleração, o semiângulo de convergência, os ângulos interno e externo do detector e a espessura da amostra.
    3. Deixe o método, as camadas HOLZ e o limite de espalhamento elástico em **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Confira o método previsto na linha abaixo das configurações do método e clique em **Simular**.
    5. Confira as condições usadas abaixo dos controles e os avisos na barra de status. Antes de comparar intensidades, verifique a convergência conforme [Precisão e limites](#method-accuracy).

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

> **Configurações típicas de detector** (cada uma disponível com um clique no menu de clique direito das opções STEM; os valores são para um semiângulo de convergência α de cerca de 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Essas configurações alteram apenas os ângulos do detector; α não muda. O ABF (12–24 mrad) fica dentro do disco de campo claro apenas quando α é de 24 mrad ou mais, como numa sonda com correção de aberrações (Cs ≈ 0). Se α for aumentado com o valor padrão Cs = 1 mm, a barra de status pode avisar que a **Resolução angular** está grosseira demais; veja [Precisão e limites](#method-accuracy).

---

## Parâmetros da amostra

![Parâmetros da amostra](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espessura** define a espessura da amostra (nm). Esse valor só é ignorado quando **Espessura (nm)** está marcada no modo **Imagem em série**.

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
| **Semiâng. conv. α** | Semiângulo de convergência da sonda (mrad). Quando as aberrações são pequenas, valores maiores produzem uma sonda mais fina. Mudar o ângulo também altera o contraste de difração. Veja [Semiângulo de convergência recomendado](#recommended-alpha). | 10 mrad (padrão), cerca de 10 mrad sem corretor de aberrações (Cs ≈ 1 mm), 20–30 mrad com corretor |
| **Detector anular — Interno** | Semiângulo interno de coleta do detector anular (mrad). O sinal dentro desse ângulo é excluído | 80 (padrão, HAADF); BF: 0 |
| **Detector anular — Externo** | Semiângulo externo de coleta do detector anular (mrad). O detector exclui os sinais em ângulos iguais ou superiores a esse valor | 250 (padrão, HAADF); BF: 5 |
| **Tamanho efetivo da fonte (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Tamanho efetivo da fonte de elétrons (pm). Cada imagem de espalhamento elástico, TDS ou EDX passa por uma convolução com uma gaussiana dessa largura, mesmo quando ela é menor que um pixel. Valores maiores borram a imagem e reduzem o contraste de detalhes finos | 20 pm (padrão) |

Os ângulos do detector se aplicam apenas à imagem STEM de referência (Elástico / TDS / Elástico & TDS); os mapas STEM-EDX não os usam. Os padrões valem apenas na primeira execução; depois disso, os últimos valores usados são restaurados. Em um microscópio, os ângulos interno e externo de um detector anular não podem ser alterados de forma independente: ambos mudam com o comprimento de câmera, e a razão entre eles é fixada pelo detector. Informe o par de ângulos correspondente ao comprimento de câmera usado no experimento.

### Semiângulo de convergência recomendado {#recommended-alpha}

Cs é uma propriedade da lente objetiva e não pode ser alterado em um experimento, enquanto o semiângulo de convergência α é escolhido pelo experimentador (com a abertura do condensador e os ajustes das lentes). Um α maior nem sempre dá uma sonda mais fina: acima de certo ângulo, a aberração esférica alarga a sonda. Uma escolha comum é a condição de Scherzer para STEM (Kirkland), que dá a sonda mais fina para um dado Cs e um dado comprimento de onda λ:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Cada célula dá α_opt (mrad) / Δf_opt (nm; negativo: subfoco).

- Com esses ajustes, a **Resolução angular** padrão de 0,4 mrad impede que as sondas repetidas se sobreponham (veja [Precisão e limites](#method-accuracy)) até uma espessura de cerca de 200 nm ou mais. O desfoco padrão, −57,8 nm, é o desfoco de Scherzer de HRTEM para 200 kV e Cs = 1 mm e fica próximo de Δf_opt.
- Com um α maior, a sonda também fica mais larga no experimento, e o cálculo precisa de uma resolução angular mais fina.
- Com um corretor de aberrações (Cs de poucos µm ou menos), a fórmula dá 50 mrad ou mais, mas na prática aberrações de ordem superior (como C5), que o ReciPro não inclui, limitam α a cerca de 20–30 mrad. Com Cs ≈ 0, a sonda se alarga principalmente ao longo da espessura ($R \approx t\alpha$); a 200 kV e α = 25 mrad, 0,4 mrad basta até cerca de 120 nm.
- O melhor α em um experimento também depende do tamanho da fonte, da aberração cromática e do objetivo; em ABF, por exemplo, α deve ser pelo menos o ângulo externo do detector.

---

## Opções STEM (simulação)

![Opções STEM (simulação)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : como a imagem é calculada: **Auto** (padrão), **Matriz comum** ou **Por direção**. Veja [Métodos de cálculo](#calculation-methods). A linha abaixo das configurações do método mostra o método para as condições atuais: para Matriz comum, o número de matrizes (antes de a simetria do cristal reduzi-lo) e a sua dimensão (o número de feixes em uma matriz); para Por direção, o motivo pelo qual Matriz comum não pode ser usada, se houver. Os campos que o método não usa ficam ocultos; as configurações cuja alteração poderia permitir Matriz comum continuam visíveis.
- **Camadas HOLZ** (somente Matriz comum) : número de zonas de Laue de ordem superior incluídas de cada lado da zona de ordem zero, **Auto** (padrão) ou de 0 a 8. Veja [Camadas HOLZ](#holz-layers).
- **Limite de espalhamento elástico** (somente Matriz comum) : maior ângulo de espalhamento elástico incluído no cálculo (mrad). Ele substitui **Ondas**: um limite maior coloca mais feixes em cada matriz e torna o cálculo mais demorado. É independente do ângulo externo do detector. **Auto** inclui os vetores de onda transversais até a borda da sonda, $\sin\alpha/\lambda$, mais 20 nm⁻¹, e pelo menos até 30 nm⁻¹; a 200 kV e α = 25 mrad, isso corresponde a cerca de 75 mrad. Ao calcular também os mapas EDX, o programa aumenta esse limite em 10–30 nm⁻¹, conforme a amplitude das vibrações térmicas dos átomos. Neste exemplo, o limite passa para cerca de 100–150 mrad (veja [Precisão e custo computacional](#edx-accuracy)). Se faltar memória, o limite efetivo pode ser menor. Quando é preciso incluir o anel de uma zona de Laue de ordem superior, **Auto** amplia o limite, se possível (veja [Camadas HOLZ](#holz-layers)). O espalhamento elástico além do limite não está na imagem: com um limite de 75 mrad, a imagem de um detector de 80–250 mrad contém apenas TDS e é nula para uma rede estática. O TDS é calculado em todo o detector.
- **Resolução angular** : passo entre as direções de incidência da sonda (mrad, padrão 0.4). Valores menores amostram a sonda com mais detalhe, mas são mais lentos. Matriz comum divide os vetores da rede recíproca em passos iguais, não maiores que esse valor, e a linha abaixo do campo mostra o resultado (por exemplo, `13,289 direções incidentes, passo 0.388 mrad`). Ao longo de um eixo de zona normal à superfície da amostra, Por direção usa uma grade alinhada do mesmo tipo, desde que todas as reflexões utilizadas, inclusive as HOLZ, caiam sobre ela; nos demais casos, usa uma grade quadrada $N\times N$ com $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, da qual só são calculadas as direções dentro de um disco cerca de 5 % maior que o ângulo de convergência (margem para a interpolação). Nesse caso, a linha mostra a divisão da grade quadrada (por exemplo, `Grade: 132²`). Nos dois métodos, o número de direções cresce com o quadrado de $\alpha/\Delta\alpha$. Para a convergência medida, veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espessura da fatia (TDS)** (somente em Por direção) define a espessura de cada fatia da amostra no cálculo da intensidade do espalhamento térmico difuso (TDS, inelástico), em nm (padrão 1, faixa de 0,1 a 10). Valores menores refinam a integração em profundidade e aumentam o tempo de cálculo.
- **Usado** (**Base usada** em Por direção) — as linhas na parte inferior do quadro descrevem o cálculo da imagem exibida. Em Matriz comum, mostram quantas matrizes foram resolvidas, a maior dimensão entre elas, as camadas HOLZ e o limite de espalhamento elástico. Uma linha laranja indica que o anel de uma zona de Laue cuja contribuição a seleção automática estimou ser significativa (geralmente a de primeira ordem) ficou total ou parcialmente fora do cálculo, apesar do fraco amortecimento térmico estimado. Nesse caso, as intensidades de campo claro em amostras espessas podem ser superestimadas em alguns por cento. Para Por direção, veja [Seleção de feixes no modo Por direção](#per-direction-basis). Para mais detalhes, posicione o ponteiro sobre a barra de status ou use a macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz comum | Por direção |
|---|---|---|
| Matrizes a resolver | Uma matriz compartilhada por muitas direções de incidência | Uma matriz para cada direção de incidência |
| Grade das direções de incidência | Alinhada com a rede recíproca | Alinhada com a rede recíproca com incidência ao longo de um eixo de zona normal à superfície, se todas as reflexões utilizadas caírem sobre ela; quadrada nos demais casos |
| Entre as direções | Sem interpolação | Sem interpolação na grade alinhada; na grade quadrada, as amplitudes são interpoladas |
| Feixes em uma matriz | Todos os feixes dentro de **Limite de espalhamento elástico**, nas zonas de Laue dadas por **Camadas HOLZ** | Aproximadamente o número pedido em **Ondas** |
| TDS (padrão) | Usa os momentos individuais das duas ondas que interferem; integração numérica na profundidade (Gauss–Legendre) | Aproximação local do núcleo do detector; integração por fatias |
| Aplica-se a | Feixe ao longo de um eixo de zona de índices baixos e perpendicular à superfície da amostra. Requer a biblioteca nativa de cálculo do ReciPro. | Qualquer orientação |
| Deslocamentos atômicos | Isotrópicos, anisotrópicos (tensores completos sem valores principais negativos) ou nenhum (rede estática) | Isotrópicos, anisotrópicos ou nenhum (rede estática) |

**Auto** seleciona Matriz comum quando as condições a seguir são atendidas. Nos demais casos, usa Por direção. Além das condições da tabela, é preciso haver memória suficiente e a dimensão estimada das matrizes deve ser de no máximo 20.000. Com TDS ou EDX, a estimativa também deve ser de no máximo 5.000 vetores de onda transversais na superfície de saída. Se **Camadas HOLZ** também estiver em Auto, o cálculo só inclui zonas de Laue de ordem superior quando há previsão de que o anel seja visível. Se as matrizes ficarem grandes demais e o limite de espalhamento elástico tiver sido ampliado automaticamente para cobrir o anel, o ReciPro tenta primeiro o limite habitual. Se necessário, tenta em seguida 0 camadas. Um limite de espalhamento elástico definido manualmente é mantido. Se você selecionar Matriz comum e o método não puder ser usado, o ReciPro indica o motivo e não executa o cálculo. A macro `STEM.RunInfo()` informa o método usado para a imagem exibida.

**Por que muitas direções podem compartilhar uma matriz.** Em um cristal perfeito, as ondas incidentes cujos vetores de onda transversais diferem por um vetor da rede recíproca perpendicular ao feixe se misturam com o mesmo conjunto de ondas difratadas. As suas soluções são colunas diferentes de uma mesma matriz de espalhamento e podem ser calculadas juntas. Isso é conhecido como a diagonalização em blocos do problema pela simetria de translação. O ReciPro obtém apenas as colunas necessárias da matriz de espalhamento, propagando as ondas através do cristal com transformadas rápidas de Fourier (FFT). Ele não monta a matriz de estrutura completa nem a diagonaliza. Quando a grade das direções de incidência está alinhada com a rede recíproca, cada amplitude de que a imagem precisa é calculada diretamente, sem interpolação. Para a teoria e a bibliografia, veja o [Apêndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Exemplo.** Espinélio (MgAl₂O₄) ao longo de [001] a 200 kV, com α = 25 mrad e resolução angular de 0,4 mrad: o passo passa a ser 0,388 mrad e a sonda contém 13 289 direções de incidência, incluindo as da borda, cuja célula da grade fica só em parte dentro da abertura. Com 0 camadas HOLZ, elas compartilham 256 matrizes, cerca de 52 direções cada uma, e a simetria do cristal deixa 45 matrizes a resolver. Cada matriz contém cerca de 460 feixes; essa é a sua dimensão.

Neste exemplo do espinélio, o limite automático de espalhamento elástico inclui em cada matriz mais feixes que os 80 usados por padrão em Por direção. Matriz comum requer muito menos matrizes e dispensa a diagonalização. Com $B$ = 0,5 Å², uma espessura de 20 nm e uma imagem de campo claro de 512 × 512 pixels, Matriz comum levou 2 s em um PC com processador de 16 núcleos (AMD Ryzen 9 9950X); Por direção levou 2 s com 80 feixes e 22 s com 300 feixes. A razão entre os tempos depende do cristal e das condições, e a precisão das imagens também varia com o método e o número de feixes.

### Precisão e limites {#method-accuracy}

!!! warning "Antes de comparar intensidades quantitativamente"
    **Auto** escolhe as condições de cálculo com base em estimativas do tamanho das matrizes, da memória necessária e do amortecimento térmico do espalhamento para as zonas de Laue de baixa ordem. A seleção automática não verifica se a imagem convergiu na espessura indicada. Verifique tanto a intensidade média quanto as intensidades locais, sobretudo para amostras espessas, semiângulos de convergência grandes, deslocamentos atômicos pequenos e períodos de repetição longos ao longo do feixe.

- Na grade quadrada, as amplitudes são interpoladas entre as direções de incidência. Isso pode alterar as intensidades locais e o contraste, sobretudo em amostras espessas. Na grade alinhada com a rede recíproca não há interpolação, e as bordas da abertura e do detector entram pela área: cada par de direções de incidência é ponderado pela fração da sua célula em que ambas as direções ficam dentro da abertura e, na imagem elástica, a direção de saída fica dentro do detector. Para Au [001] com Por direção (200 kV, α = 20 mrad, 10 nm, detector de 30–100 mrad, Cs = 0), o erro de contraste com a mesma **Resolução angular** foi menos de um quinto do erro na grade quadrada. Para Si [001] com Matriz comum (200 kV, α = 10 mrad, 10 nm, Cs = 0, passo de 0,9 mrad), esses pesos reduziram o erro de contraste da imagem HAADF de 3 % para 0,1 % e o erro da média ABF (5–10 mrad) de 0,8 % para 0,01 %.
- Na grade quadrada, uma **Resolução angular** grosseira representa mal as bordas da abertura e do detector. Na grade alinhada, as bordas entram pela área, mas as amplitudes ainda são consideradas constantes dentro de cada célula. Nos dois casos, um passo grosseiro importa mais para detectores de campo claro estreitos, amostras espessas e aberrações grandes.
- Amostrar as direções de incidência com um passo Δθ faz a sonda calculada se repetir com um período λ/Δθ (6,3 nm para 0,4 mrad a 200 kV), assim como um cálculo multislice repete a sonda com o tamanho de sua célula periódica (supercélula). Se a aberração esférica, o desfoco e a espessura da amostra alargam a sonda até um raio $R$ maior que metade desse período, as sondas repetidas se sobrepõem e interferem. Nos dois métodos, o contraste pode então errar em dezenas de por cento. O ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ângulos θ até α e profundidades z até a espessura (Δf < 0: subfoco). Se o passo for grosseiro demais, a barra de status mostra um aviso; a dica informa $R$ e o passo necessário $\lambda/(2R)$. A imagem em si não é alterada. Por exemplo, a 200 kV com Cs = 1 mm, desfoco de Scherzer e α = 25 mrad, $R$ é de cerca de 14 nm e o passo precisa ser menor que cerca de 0,09 mrad. Com α = 10 mrad (padrão), $R$ é de cerca de 1 nm e 0,4 mrad basta. O que mudar depende do que pode ser mudado:

    - A **Resolução angular** é apenas um ajuste do cálculo. Um valor de $\lambda/(2R)$ ou menor elimina a sobreposição sem mudar as condições; só o cálculo demora mais.
    - O semiângulo de convergência α pode ser alterado no experimento. Se α for maior que o ângulo que dá a sonda mais fina para esse Cs (veja [Semiângulo de convergência recomendado](#recommended-alpha)), a sonda também é larga no experimento, e a dica avisa. Verifique se α corresponde ao do experimento.
    - Cs e a razão entre os ângulos interno e externo do detector são fixados pelo instrumento. Informe os valores do instrumento em vez de alterá-los para evitar o aviso.
- Para conferir um resultado, mantenha o método de cálculo fixo, reduza o valor de **Resolução angular** e compare a intensidade média, as intensidades locais e o contraste. Em Matriz comum, varie **Limite de espalhamento elástico** e **Camadas HOLZ** um de cada vez. Mantenha o limite de espalhamento elástico fixo ao comparar números de camadas. Em Por direção, aumente **Ondas** por etapas. Compare a média da imagem e as intensidades nas posições de interesse. Em uma supercélula, a primeira zona de Laue com espalhamento apreciável pode ser a de segunda ordem ou uma de ordem ainda mais alta. Teste também 2 e 3 camadas HOLZ.
- Ao usar Matriz comum com detectores de alto ângulo, confira o **Limite de espalhamento elástico**. O cálculo omite o espalhamento elástico acima desse limite. Se o limite for menor que o ângulo interno do detector, a imagem calculada conterá apenas TDS. Nesse caso, uma fração de TDS de 100% não indica que o espalhamento elástico seja desprezível na amostra real.
- Como referência, escolha um tamanho de pixel (**Resolução**) menor que $\lambda/(4\sin\alpha)$. A 200 kV, esse limite é de 25 pm para α = 25 mrad e 6,3 pm para α = 100 mrad. Pixels maiores não mostram os detalhes mais finos que a sonda pode produzir e podem comprometer a média da imagem.
- Limitar o número de camadas HOLZ ou usar uma aproximação para a detecção de TDS pode gerar intensidades negativas, fisicamente impossíveis. Após aplicar o desfoque devido ao tamanho da fonte, o ReciPro substitui por 0 os valores negativos dos pixels em cada imagem (elástica e de TDS) e só então soma as duas imagens. Para cada componente, a barra de status exibe um aviso se o mínimo antes da correção for inferior a −10⁻⁸ e ocorrer pelo menos uma destas condições — o módulo do mínimo ultrapassa 5% do máximo antes da correção ou o aumento da média ultrapassa 1% da média corrigida. A dica de ferramenta mostra os valores. Ainda pode haver espalhamento difuso em uma posição em que a intensidade de TDS foi reduzida a 0.
- Em Matriz comum, limitar o número de camadas HOLZ também pode comprometer a intensidade elástica total. Para uma rede estática, o ReciPro verifica o desvio absoluto em relação à intensidade incidente. Com vibrações térmicas, verifica apenas o excesso em relação à intensidade incidente. O programa exibe um aviso se o desvio ultrapassar 0,5% em qualquer combinação de direção de incidência e espessura. Esse diagnóstico não estima o erro na intensidade do detector e a ausência de aviso não comprova a convergência. Se a dica da barra de status indicar esse desvio, varie o número de camadas HOLZ e o limite de espalhamento elástico e verifique a convergência da intensidade no detector.
- Nenhum dos métodos calcula a difração dos elétrons após o espalhamento difuso, o que pode afetar a distribuição angular do TDS. Aumentar o número de feixes ou de camadas HOLZ ou refinar a amostragem angular não elimina esse erro do modelo. A tabela compara Matriz comum com um cálculo multislice com fônons congelados (abTEM) para Si [001] a 200 kV, α = 25 mrad, $B$ = 0,5 Å² e espessura de 40 nm, com média sobre 16 posições da sonda. Nessas condições, as intensidades elásticas médias concordaram dentro de 1% nos detectores de campo claro e de baixo ângulo. A concordância pode variar com a posição da sonda, a amostra e a espessura. Para o detector estreito de campo claro (0–5 mrad), o TDS calculado correspondeu a 39 % da intensidade difusa do cálculo com fônons congelados. Nesse cálculo de referência, a parte difusa representa cerca de 2 % da intensidade total de campo claro.

    | Detector (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ intensidade difusa com fônons congelados | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

- Com «Por direção», as intensidades das imagens de campo escuro podem diferir em dezenas de por cento das obtidas com «Matriz comum». As causas são a aproximação local do núcleo do detector e o número limitado de ondas difratadas. Aumentar esse número reduz apenas parte da diferença em HAADF. Em LAADF, nem sempre a reduz e pode até aumentá-la. A tabela mostra o intervalo da diferença relativa da média da imagem em relação a «Matriz comum» (ao longo de [001], 200 kV, α = 10 mrad, $B$ = 0,4–0,7 Å², 10–40 nm, 80–400 ondas difratadas). Não compare intensidades absolutas entre imagens calculadas com métodos diferentes.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### Camadas HOLZ {#holz-layers}

Com 0 camadas, o potencial do cristal é projetado ao longo do feixe e o cálculo inclui apenas a zona de Laue de ordem zero. Com 1 camada, inclui também a zona de primeira ordem de cada lado. Matriz comum conta as camadas pelo menor espaçamento permitido pela centragem da rede. Por exemplo, no Si de faces centradas ao longo de [110], uma camada de cada lado corresponde a `l=±2` na indicação de Por direção. Para o mesmo limite de espalhamento elástico, a dimensão das matrizes praticamente triplica. Nos testes, o tempo de cálculo foi de 2 a 11 vezes o original. A tabela mostra a razão entre as médias das imagens com 0 e com 1 camada para oito cristais ao longo de [001] (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, quartzo e espinélio, a 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm e feixes até 30 nm⁻¹ nos dois casos). Essas razões medem a sensibilidade ao número de camadas e não permitem avaliar a concordância com o experimento. Como o limite de espalhamento elástico era de cerca de 75 mrad, a coluna de 80–250 mrad compara apenas TDS, tanto com 0 quanto com 1 camada. Ela não permite determinar o efeito de acrescentar camadas em imagens HAADF que incluam espalhamento elástico de alto ângulo.

| Detector (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Média da imagem, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Quando os deslocamentos atômicos são pequenos, omitir o espalhamento para as HOLZ pode levar à superestimação da intensidade de campo claro. Para Al₂O₃ com $B$ = 0,2 Å² e espessura de 40 nm, a intensidade média de campo claro com 0 camadas foi 1,7 % maior que com 1 camada.

Uma camada nem sempre basta quando as vibrações térmicas são fracas e os átomos são pesados. Para redes estáticas ao longo de [001] a 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm), passar de 1 para 3 camadas alterou a média da imagem em até 0,3 % para Si, 1 % para GaAs, 4 % para SrTiO₃ e 7 % para Au.

**Auto** estima tanto a intensidade do espalhamento de cada zona de Laue quanto o amortecimento térmico do espalhamento para o respectivo anel. Para estimar a intensidade, soma os quadrados dos módulos dos coeficientes de Fourier do potencial de espalhamento elástico para reflexões próximas à origem do espaço recíproco. A zona de primeira ordem costuma ser a principal candidata. Quando a célula unitária contém repetições exatas ou aproximadas da mesma estrutura ao longo do feixe, como em uma supercélula ou estrutura ordenada, as zonas de ordem mais baixa espalham pouco. Nesse caso, Auto avança até a zona responsável pela maior parte do espalhamento.

Para cada zona, o ReciPro estima a fração do espalhamento para o anel que resta após o amortecimento térmico pela média de $\exp(-B G^2/2)$ ao longo do anel. Aqui, $G$ é o módulo do vetor de espalhamento do feixe incidente até o anel (nm⁻¹) e $B$ é o menor parâmetro de deslocamento isotrópico entre os sítios atômicos ocupados (nm², 1 Å² = 0,01 nm²). O cálculo usa a maior de duas médias, uma para incidência ao longo do eixo de zona e outra para incidência na borda do cone de convergência. Nos sítios com parâmetros de deslocamento anisotrópicos, $B G^2$ é substituído por $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$, em que $\mathbf B = 8\pi^2\mathbf U$ é o tensor de deslocamento do sítio, e usa-se a maior média entre todos os sítios.

Uma fração remanescente de 0,2 ou mais não garante, por si só, a inclusão da zona. O ReciPro reduz a estimativa para zonas de espalhamento fraco e considera as que atingem pelo menos 0,2 após o ajuste. Se uma zona de ordem superior contribuir muito mais que todas as anteriores juntas, o programa poderá tentar incluir as camadas até essa ordem. Se nenhuma zona atender ao critério, usa 0 camadas. Quando o limite de espalhamento elástico também é automático, o programa o amplia para cobrir o anel, se possível. O ReciPro volta a 0 camadas se o cálculo ficar grande demais ou se não houver uma grade de direções de incidência adequada ao eixo de zona. Para muitos cristais à temperatura ambiente, a escolha é 0. A seleção é empírica. Para comparações quantitativas, varie tanto o número de camadas quanto o limite de espalhamento elástico.

### Seleção de feixes no modo Por direção {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Base usada** e **Feixes elásticos no anel** descrevem os feixes usados no cálculo da imagem STEM exibida. Antes do primeiro cálculo, os campos mostram “—”. A primeira linha informa o número de feixes e, para incidência ao longo de um eixo de zona, o índice *l* de cada zona de Laue e o número de feixes por zona. A camada `l=0` corresponde à zona de Laue de ordem zero e *l* positivo indica o lado da esfera de Ewald, onde aparece o anel HOLZ (por exemplo, `Base usada: 305 feixes (l=-1/0/1: 92/121/92)`). Para outras orientações, aparece “fora do eixo de zona”. A segunda linha indica quantos feixes elásticos têm o centro do disco no anel do detector e quantos desses feixes são HOLZ.

- **Anel HOLZ** aparece na terceira linha quando o feixe está alinhado com um eixo de zona e um anel HOLZ se sobrepõe à faixa angular do detector. A linha identifica o anel de menor ordem que atende a esse critério e informa quantos feixes da faixa estão na base (por exemplo, `Anel HOLZ 111–114 mrad (l=1): 44 de 228 feixes da faixa`). A faixa reúne os feixes dessa camada com fator de estrutura elástico não desprezível que podem satisfazer a condição de Bragg para alguma direção do cone de convergência ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimativa paraxial). Eles saem entre os dois ângulos indicados (do centro à borda do cone, para incidência exata no eixo de zona). A intensidade elástica do anel só chega à imagem por meio desses feixes. Se todas as reflexões de uma camada tiverem fator de estrutura nulo (por exemplo, *l* = 2 no Si ao longo de [111]), o programa pula essa camada, embora o espalhamento múltiplo ainda possa lhe conferir alguma intensidade. Para células unitárias grandes, a faixa é estimada por amostragem e marcada com “~”. A segunda e a terceira linhas ficam laranja quando menos da metade dos feixes candidatos entra no cálculo. Nesse caso, repita o cálculo com mais feixes. A cor, por si só, não indica a precisão nem a convergência do resultado.

**Número de feixes e intensidade média**

O método padrão usa a importância estimada dos feixes para determinar quantos incluir de cada zona de Laue. Em testes a 200 kV (sonda de 25 mrad, detector de 80–200 mrad, espessura de 20–80 nm), a intensidade média da imagem ficou próxima à de um cálculo de referência mesmo com menos da metade dos feixes candidatos. Para Si [001] (anel a 96–99 mrad, 352 feixes na faixa), a diferença foi de 1,5 % com 300 feixes, dos quais 68 na faixa, e de 1,0 % com 600, dos quais 128 na faixa. Para Au [001] (111–114 mrad, 228 feixes na faixa), foi de 2,9 % com 300 e 44 na faixa e de 1,1 % com 600 e 108 na faixa. Para Si [111] (*l* = 3, 126–129 mrad), foi de 1,6 % com 300 e nenhum na faixa.

**Como os feixes são selecionados**

Os feixes HOLZ (*l* ≠ 0) são selecionados aos pares (g, −g) e só entram se o par tiver importância suficiente. A 200 kV, com 80 feixes, entram 24 feixes HOLZ para Si [001], 36 para Si [111] e nenhum para Au [001] e SrTiO₃ [001]. A base inclui os dois lados da camada zero. O conjunto dos feixes candidatos é fechado sob a transformação g → −g, de modo que as camadas −l e +l têm o mesmo número de feixes. A classificação de cada par usa a soma das importâncias de primeira ordem dos dois feixes. Para cada feixe, calcula-se a média de $\min(1, |U_g/Q_g|)$ sobre o círculo de convergência, com $Q_g$ variável conforme a direção de incidência. Essa classificação determina o número de feixes em cada camada de Laue. A camada zero é então preenchida em ordem de $|g|$, por grupos completos de mesmo módulo, inclusive as reflexões proibidas que o espalhamento múltiplo nessa camada pode excitar. Por isso, o total pode diferir um pouco do número solicitado. A propriedade de macro `STEM.HolzBothSides = false` restaura a base de um só lado, principalmente o da esfera de Ewald. Nos testes, essa base subestimou o TDS em alguns por cento mesmo com muitos feixes. A propriedade experimental `STEM.TdsKernel` seleciona o núcleo do detector no cálculo do TDS. A primeira linha identifica essas opções quando definidas. Após o cálculo, posicione o ponteiro sobre a barra de status para ver o intervalo no plano de cada camada. A função de macro `STEM.BasisSummary()` retorna os mesmos detalhes.

---

## Modo único/série

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Modo único/série](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagem única** : calcula uma imagem STEM na espessura atual.
- **Imagem em série** : gera uma série de imagens com a espessura / desfocagem variada em etapas (definidas por **Início / Passo / Núm**; a lista abaixo também pode ser editada diretamente).

---

## Propriedades da imagem

![Propriedades da imagem](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamanho (L×A)** : número de pixels na imagem varrida (padrão 512×512). Em **Por direção**, a solução do problema de autovalores e o cálculo de $I(Q)$ (Estágios 1–4 na barra de status) não dependem dele; ele entra apenas na síntese final da imagem no espaço real a partir dos coeficientes $I(Q)$, cujo custo é proporcional a pixels × número de vetores $Q$.
- **Resolução** : resolução de amostragem (pm/px).

---

## Ondas

![Ondas](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Usado apenas no modo Por direção**. O campo fica oculto em Matriz comum. Número de feixes difratados solicitado para o método de Bethe (padrão 80). O custo do problema de autovalores cresce com o cubo desse número. **O valor padrão serve para uma visão rápida; verifique o resultado aumentando o número.** A tabela mostra a diferença da média da imagem (TDS e total, a maior entre 20 e 80 nm) em relação a um cálculo de referência com 600–2000 feixes, a 200 kV com semiângulo de convergência de 25 mrad, detector de 80–200 mrad e $B$ = 0,5 Å². Pixels individuais podem diferir mais (33 % do máximo da imagem para SrTiO₃ com 80 feixes). A própria referência tem incerteza de cerca de 1 % para Fe₃O₄. As diferenças nem sempre diminuem de forma constante; portanto, compare mais de dois números. Cristais com célula unitária grande (p. ex., ortopiroxênio) podem precisar de 1000 ou mais. Em imagens BF e ABF (0–10 e 11–22 mrad), os maiores erros por pixel foram de 1–2 % para Si e 6–11 % para SrTiO₃ com 300 feixes, e de 1 % e 2–4 % com 600. Em mapas EDX de SrTiO₃ (até 39 nm de espessura), foram de 3–6 % com 128 feixes e de cerca de 1 % com 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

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
| **Elástico & TDS** | Soma das componentes elástica e de TDS |
| **EDX** | Mapa de raios X característicos. A linha a exibir (por exemplo `O-K`) é escolhida na caixa de combinação abaixo, e **EDX comum** em *Normalização* coloca os canais da mesma grandeza (canais de camada: vacâncias; séries de linhas: fótons de raios X) em uma única faixa de exibição compartilhada, de modo que trocar entre eles não reescala a imagem |

!!! note
    As três imagens são reconstruídas a partir da parte real da soma de Fourier, de modo que **Elástico & TDS** é exatamente a soma das outras duas. Até a versão 4.944 tomava-se o módulo, o que quebrava essa identidade e clareava levemente os pixels escuros. Veja [Reconstrução de uma imagem real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Valores dos pixels"
    **Elástico**, **TDS** e **Elástico & TDS** indicam a fração calculada de elétrons incidentes que chegam ao detector. Para um detector que cubra todos os ângulos, no limite de espessura zero, essa fração é 1 para **Elástico** e **Elástico & TDS** e 0 para **TDS**. Os valores negativos são substituídos por 0 (veja [Precisão e limites](#method-accuracy)). O TIFF registra esses valores quando **Min** e **Max** em *Normalização* e **Desfoque gaussiano (FWHM)** em *Ajustar* estão todos desmarcados. A função de macro `STEM.GetImageValues()` também retorna esses valores. Até a versão 4.956, o divisor era (div/2)², em que div é o número de direções da sonda ao longo de um lado da grade (`Grade: div²` em **Resolução angular**). Hoje o divisor é o número de direções incidentes (na grade alinhada, a soma de seus pesos). Os valores antigos eram cerca de 2,7 vezes os atuais. Esse fator varia um pouco com div. As imagens exibidas não mudaram. Na grade quadrada, a faixa do detector inclui o ângulo interno e exclui o externo; na grade alinhada, os feixes na borda são contados pela área. Nos dois casos, detectores anulares adjacentes não contam duas vezes um feixe elástico na fronteira entre eles.

---

## Mapas elementares STEM-EDX {#stem-edx}

![Mapas elementares STEM-EDX](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marque **Calcular mapas EDX** para calcular os mapas de raios X característicos junto com a imagem STEM. Uma única simulação STEM fornece os sinais elástico, TDS e EDX. Depois, alterne entre eles em [Imagem STEM](#stem-display-target) sem repetir o cálculo.

Não há seletor de elementos. Quando a caixa está marcada, **todos os canais elemento/camada que podem ser calculados para este cristal nesta tensão de aceleração** são computados, e a linha abaixo da caixa de seleção os lista (por exemplo `3 mapa(s): O-K, Mg-K, Al-K`). Um canal está disponível quando a tensão de aceleração está na faixa de 30–400 kV (a faixa da tabela fornecida), a borda de ionização fica abaixo dela e a camada é coberta pelos dados fornecidos com o programa — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); os canais L e M somam as subcamadas presentes. A tabela fornecida armazena fatores de forma de ionização totalmente relativísticos para todos os canais até um vetor de espalhamento de 16 Å⁻¹, ou menos em tensões de aceleração baixas. Nada é extrapolado: onde o cálculo precisa de um vetor de espalhamento maior do que o coberto por uma linha da tabela, o fator de forma é zerado e o canal é marcado com ⚠ na caixa de combinação de EDX. Se nada estiver disponível, a execução é recusada com uma mensagem explicativa, em vez de produzir um mapa vazio.

Em **Matriz comum**, o número de direções de incidência da sonda e o passo angular aparecem abaixo de **Resolução angular**, em *Opções STEM* (simulação). Por exemplo, `13,289 direções incidentes, passo 0.388 mrad`.

Em **Por direção**, o mesmo campo mostra o número de direções incidentes e o passo quando todas as reflexões, inclusive as HOLZ, podem cair sobre a grade alinhada. Nos demais casos, mostra a divisão da grade quadrada e, com **Calcular mapas EDX** marcado, também a divisão recomendada, por exemplo, `Grade: 132² (recomendado: ≥48²)`. A **Resolução angular** e o ângulo de convergência determinam a grade (veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Se a divisão for menor que a recomendada, o desvio da simetria hermitiana para o par ±q pode ultrapassar a tolerância e interromper o cálculo. Por isso, o valor aparece em laranja e o programa pede confirmação antes de iniciar o cálculo.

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

### Precisão e custo computacional {#edx-accuracy}

O ReciPro calcula os mapas EDX junto com a imagem STEM, pelo mesmo [método](#calculation-methods). Em ambos os métodos, o programa integra ao longo da espessura da amostra a ionização das camadas internas causada, a cada profundidade, pelas ondas espalhadas elasticamente. A ionização por elétrons que sofreram espalhamento difuso térmico é somada como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aqui, $C(\mathbf R,z)$ é a fração dos elétrons que, com a sonda em $\mathbf R$, não sofreram espalhamento difuso térmico até a profundidade $z$, e $\mu_{00}$ é a ionização por unidade de profundidade, em média na célula unitária. Supõe-se que os elétrons espalhados se distribuam uniformemente na célula unitária. Na realidade, parte deles permanece perto das colunas atômicas; por isso, as intensidades continuam baixas demais em amostras espessas com elementos pesados (veja [Comparação com o py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Matriz comum**

- A ionização das camadas internas se concentra perto dos núcleos. Por isso, as ondas espalhadas a grandes ângulos afetam a intensidade de EDX, sobretudo quando as vibrações térmicas são fracas. Com **Limite de espalhamento elástico** em **Auto**, o programa aumenta o limite habitual de acordo com o menor valor de $B$ entre os sítios atômicos com ocupação diferente de zero (para deslocamentos anisotrópicos, o menor valor principal no plano perpendicular ao feixe). A última coluna mostra exemplos da diferença de intensidade média em relação a um cálculo com limite ainda maior (incidência ao longo de [001], 200 kV, α = 25 mrad, espessura de 5–30 nm, valor de **Camadas HOLZ** fixado em 0). A diferença depende do elemento, da camada eletrônica, da espessura e das condições de iluminação. A diferença em um pixel pode ser maior que a diferença entre as médias.

    | Menor valor de $B$ | Aumento do limite para EDX | Limite típico a 200 kV e α = 25 mrad | Diferença de intensidade média (sinal, raio de referência) |
    |---|---|---|---|
    | 0,3 Å² ou mais | 10 nm⁻¹ | cerca de 100 mrad (40 nm⁻¹) | Para $B$ = 0,5 Å², 0,2 % (SrTiO₃, Sr-K, 50 nm⁻¹) e 0,7 % (Au-L, 65 nm⁻¹) |
    | Maior que 0 e menor que 0,3 Å² | 20 nm⁻¹ | cerca de 126 mrad (50 nm⁻¹) | Para $B$ = 0,2 Å², 0,3 % (SrTiO₃, Sr-K, 80 nm⁻¹) e 0,8 % (Au-L, 80 nm⁻¹) |
    | 0 (sem vibração térmica) | 30 nm⁻¹ | cerca de 151 mrad (60 nm⁻¹) | 2,4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- Com $B$ = 0, as intensidades de EDX convergem lentamente. Para Au [001] a 200 kV e α = 25 mrad, **Auto** selecionou 1 camada HOLZ e um limite de cerca de 151 mrad (60 nm⁻¹). Comparamos os mapas de Au-L e Au-M para espessuras de 5 e 20 nm com mapas de referência calculados com 3 camadas HOLZ e um limite de cerca de 228 mrad (90 nm⁻¹). Com **Auto**, as intensidades médias foram 9,1–24,5 % maiores. Dependendo do mapa, a maior diferença absoluta entre pixels correspondentes foi de 29,1–64,4 % da intensidade máxima do mapa de referência. Antes de calcular os mapas de EDX, atribua valores realistas de $B$ aos átomos.
- As reflexões HOLZ também afetam a intensidade de EDX, sobretudo quando as vibrações térmicas são fracas. Para SrTiO₃ [001] com $B$ = 0 e espessura de 20 nm (200 kV, α = 25 mrad, limite de cerca de 151 mrad), a intensidade média de Sr-K com 0 camadas foi cerca de 35 % maior que com 1 camada. Nos cálculos de rotina, deixe **Camadas HOLZ** em **Auto**. Para análises quantitativas de EDX, confira os parâmetros escolhidos e varie separadamente o número de camadas HOLZ e o limite de espalhamento elástico para verificar a convergência.
- Se faltar memória ou se as matrizes ficarem grandes demais, o ReciPro testa limites automáticos cada vez menores, em passos de 10 nm⁻¹. A dica de ferramenta da barra de status mostra os motivos de cada redução. O registro do cálculo (macro `STEM.RunInfo()` e arquivos TIFF salvos) informa o limite usado e por que o limite imediatamente superior foi descartado. Se o limite cair até o valor usado sem EDX, o erro na intensidade média de EDX pode ultrapassar 10 % em alguns cristais.
- O mesmo limite vale para a imagem STEM calculada junto com os mapas. Por exemplo, com um limite de cerca de 75 mrad, a imagem de um detector de 80–250 mrad contém apenas TDS. Se o cálculo dos mapas EDX elevar o limite para cerca de 100 mrad, a imagem também incluirá o espalhamento elástico entre 80 e 100 mrad. Para comparar imagens STEM calculadas com e sem EDX, fixe os valores de **Método**, **Camadas HOLZ**, **Limite de espalhamento elástico** e **Resolução angular**. A seleção automática pode mudar ao incluir EDX.
- O programa calcula a média da distribuição de probabilidade de ionização ao longo de um período do cristal na direção do feixe. Com isso, perde-se parte da correlação entre a posição do átomo ao longo do feixe e a intensidade da onda eletrônica naquela profundidade. Em comparação com um cálculo que conserva mais componentes de Fourier dessa distribuição na direção do feixe, as intensidades médias diferiram em cerca de 1–2 % para Sr-K em SrTiO₃ [001] e em cerca de 1 % ou menos para Sr-L em Sr₂TiO₄ [001], cujo período é de 1,26 nm. A diferença é maior quando o período é longo e os átomos pesados ocupam apenas parte dele. Em uma estrutura de teste com uma única camada de Pb em um período de 1,56 nm, a diferença para Pb-L foi de cerca de 8–12 %. Cada valor é a média de quatro imagens, com espessura inicial de 5 ou 30 nm e incrementos de um quarto do período. Para uma única espessura ou uma única coluna atômica, a diferença pode ser maior. Se o período de repetição da célula unitária na direção do feixe ultrapassar 1 nm, a dica de ferramenta da barra de status exibirá um aviso.

**Por direção**

- Um valor baixo em **Ondas** pode levar a uma subestimativa da ionização das camadas internas, que ocorre perto dos núcleos. Os mapas EDX exigem mais ondas difratadas que a imagem STEM. Para SrTiO₃ [001] com $B$ = 0,5 Å² (200 kV, α = 25 mrad, espessura de 5 nm), as intensidades médias foram menores que as obtidas com Matriz comum. Para Ti-K, a redução foi de cerca de 20 % com 80 feixes e de 10 % com 160 feixes. Para O-K, as reduções foram de cerca de 6 % e 2 %, respectivamente. A diferença depende do elemento, da camada eletrônica e da espessura. Não use esses valores como fatores de correção. Aumente o número de ondas difratadas até que as intensidades se estabilizem.
- **Espessura da fatia (TDS)** define o passo de integração em profundidade. O erro de integração cresce aproximadamente na mesma proporção que a **Espessura da fatia (TDS)**. Para SrTiO₃ com 39 nm de espessura, o erro em relação ao pico foi de cerca de 2–3 % com fatias de 1 nm, 4–8 % com 2 nm e 12–23 % com 4 nm. Reduzir a espessura da fatia à metade reduz o erro aproximadamente à metade e praticamente dobra o custo da integração em profundidade. Em Matriz comum, o programa escolhe os passos de integração automaticamente.

No método Por direção na grade quadrada, na presença de aberrações (por exemplo, Cs = 1 mm com desfoco de Scherzer e α = 25 mrad), a fase de aberração oscila rapidamente na grade de direções da sonda. Mesmo com uma grade fina, o cálculo STEM-EDX pode ser interrompido com o erro *non-Hermitian residual*. Essa interrupção evita artefatos de alguns por cento nos mapas devido à amostragem angular insuficiente. Reduza bastante o valor de **Resolução angular**, mesmo que o cálculo demore mais. Em teoria, a média de um mapa EDX em um período completo do cristal independe das aberrações. Já as intensidades nas colunas atômicas individuais e a média em um campo de visão limitado dependem delas. Na grade alinhada com a rede recíproca (veja **Resolução angular**) não há interpolação, por isso esse erro normalmente não ocorre. Ainda assim, o mapa fica errado se o passo for grosseiro demais para a sonda (veja a sonda repetida em [Precisão e limites](#method-accuracy)). Verifique se o resultado se mantém ao reduzir o valor de **Resolução angular**.

Nos dois métodos, o ReciPro substitui por 0 os valores negativos dos pixels dos mapas EDX. A barra de status exibe um aviso se o valor absoluto do pixel mais negativo ultrapassar 5 % da intensidade máxima ou se o aumento da intensidade média causado pela correção ultrapassar 1 % da média corrigida. A dica de ferramenta mostra os detalhes de cada canal afetado.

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
| **Resolução angular** | O número de direções de incidência cresce aproximadamente com o inverso do quadrado do passo angular. O efeito sobre o tempo de cálculo depende do método. |
| **Pixels da imagem (Tamanho)** | Em **Por direção**, afetam apenas a síntese final no espaço real (pixels × número de vetores $Q$). As etapas 1–4 independem desse número. |

---

## Importância do fator de temperatura

Para modelar o espalhamento térmico difuso em HAADF-STEM, informe os parâmetros de deslocamento atômico adequados a cada sítio (B isotrópico ou parâmetros anisotrópicos). Esses parâmetros determinam o fator de Debye–Waller. Use valores conhecidos, por exemplo, da literatura. Se o valor for desconhecido, pode-se usar $B \approx 0.5\ \text{Å}^2$ em um cálculo de teste. Sítios com deslocamento nulo não contribuem para o TDS. Se todos tiverem deslocamento nulo, a intensidade de TDS será zero e a imagem HAADF não será calculada corretamente. Nesse caso, aparece em laranja no quadro **Opções STEM** a mensagem **Sem parâmetros de deslocamento atômico efetivos: cálculo sem vibração térmica (TDS = 0). As imagens de campo escuro podem ser muito mais fracas do que num experimento.** Ainda é possível executar o cálculo. O aviso desaparece assim que pelo menos um sítio de ocupação não nula tiver um parâmetro de deslocamento efetivo positivo. Confira todos os sítios.

A forma de calcular o sinal TDS depende do [método](#calculation-methods): por padrão, Matriz comum usa os momentos individuais das duas ondas que interferem, e Por direção uma aproximação local do núcleo do detector, menos precisa para detectores estreitos, elementos pesados e tensões de aceleração baixas. Nenhum dos dois métodos calcula a difração posterior ao espalhamento difuso. Consulte [Precisão e limites](#method-accuracy) antes de usar intensidades absolutas.

| Detector | Faixa | Contribuição principal |
|----------|-------|-------------------|
| BF, ABF | Dentro do ângulo de convergência | Elástico |
| LAADF, HAADF | Fora do ângulo de convergência | Inelástico (TDS) |

---

## Comparação com o Dr. Probe

A figura abaixo compara as simulações STEM do ReciPro com as do Dr. Probe GUI (v1.10) para detectores BF, ABF, LAADF e HAADF em uma série de espessuras (2,96–60,05 nm), sem aberrações (à esquerda) e com Cs = 0,2 mm e desfoco = −25,9 nm (à direita). Os dois programas apresentaram boa concordância para todos os detectores e espessuras avaliados. A comparação usou o ReciPro v4.854, antes das mudanças na base de feixes e na normalização e da introdução do método **Matriz comum**. Para a comparação de Matriz comum com outro programa, veja [Precisão e limites](#method-accuracy).

![Comparação de simulação STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Um relatório mais detalhado está disponível em PDF: [Comparação de simulações STEM pela GUI Dr. Probe (v1.10) e ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparação com o py_multislice {#py-multislice}

Os mapas STEM-EDX do ReciPro também foram comparados com os do [py_multislice](https://github.com/HamishGBrown/py_multislice), um programa independente que usa o método multislice com fônons congelados. A figura abaixo compara os mapas de O-K, Ti-K e Sr-L de SrTiO₃ [001] a 200 kV para uma série de espessuras (3,91–62,48 nm), sem aberrações (à esquerda) e com Cs = 0,2 mm e desfoco de −25,9 nm (à direita). Os mapas do ReciPro foram calculados com o método Por direção da versão 4.945.

![Comparação de simulações STEM-EDX: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Para amostras muito finas, as distribuições de intensidade nos mapas normalizados de Ti-K e Sr-L diferem em 1–2 %. Os **totais** diferem em ±10–17 % porque os dois códigos obtêm as seções de choque de ionização de fontes diferentes (Bote–Salvat no ReciPro, tabelas do grupo Allen no py_multislice). Nestas figuras (v4.945), a razão ReciPro / py_multislice também cai com a espessura, porque essa versão não contava a ionização pelos elétrons que sofreram espalhamento difuso térmico. As versões posteriores à v4.957 somam essa parte como contribuição uniforme. Sem aberrações e com «Matriz comum», a razão dos totais entre 3,91 e 62,48 nm passa de 1,09–0,90 para 1,10–1,06 em O-K, de 0,94–0,71 para 0,95–0,80 em Ti-K e de 0,93–0,69 para 0,94–0,82 em Sr-L. A concordância da razão Ti-K / O-K piora ligeiramente (em 62,48 nm, 0,75 vez a razão do py_multislice em vez de 0,78), porque os elétrons que permanecem perto das colunas de Ti não são descritos. Para Au [001] com 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L é 0,71 vez o valor de um cálculo com fônons congelados (0,51 sem essa contribuição). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

O relatório completo, com as curvas quantitativas e a análise em frequência espacial, está disponível em PDF: [Comparação de simulações STEM-EDX por py_multislice e ReciPro (v4.945, conjunto de dados de ionização v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Veja também

- [Simulador HRTEM/STEM (visão geral)](index.md)
- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Apêndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
