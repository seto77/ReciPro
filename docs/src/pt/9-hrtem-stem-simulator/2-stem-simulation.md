# Simulação STEM

A **simulação STEM (Scanning Transmission Electron Microscopy)** calcula imagens de microscopia eletrônica de transmissão por varredura.

![Simulador no modo STEM](../../assets/cap-pt-auto/FormImageSimulator-stem.png)

> Esta página lista todas as configurações que aparecem à direita quando **Modo de imagem = STEM**. Para os controles de exibição do resultado, brilho e normalização à esquerda, consulte a [página de visão geral](index.md). Apenas o **alvo de exibição** específico do STEM é repetido abaixo.

!!! tip "Para um primeiro cálculo"
    1. Na janela principal, escolha o cristal e a direção do feixe. Selecione **STEM**.
    2. Defina a tensão de aceleração, o semiângulo de convergência, os ângulos interno e externo do detector e a espessura da amostra.
    3. Deixe **Método** e **Resolução angular** em **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Confira o método previsto na linha abaixo das configurações do método e clique em **Simular**.
    5. Confira as condições usadas abaixo dos controles e os avisos na barra de status. Antes de comparar intensidades, verifique a convergência conforme [Precisão e limites](#method-accuracy).

---

## Visão geral

Um feixe eletrônico convergente é varrido sobre a amostra, e os elétrons transmitidos e espalhados em cada posição de varredura são coletados por detectores anulares. O ReciPro simula a imagem STEM com um cálculo de difração dinâmica.

### Fluxo de cálculo

1. Calcular, com a teoria dinâmica da difração, como as ondas eletrônicas se propagam pelo cristal para as direções de incidência da sonda convergente. Há dois [métodos de cálculo](#calculation-methods). O método padrão, **Matriz comum**, trata muitas direções de incidência em conjunto.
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
> Essas configurações alteram apenas os ângulos do detector; α não muda. O ABF (12–24 mrad) fica dentro do disco de campo claro apenas quando α é de 24 mrad ou mais, como numa sonda com correção de aberrações (Cs ≈ 0). Se α for aumentado com o valor padrão Cs = 1 mm, a sonda fica larga, também no experimento; veja [Semiângulo de convergência recomendado](#recommended-alpha).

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

- Nessas condições, também com «Por direção» a **Resolução angular** automática (0,4 mrad) impede que as sondas repetidas se sobreponham (veja [Precisão e limites](#method-accuracy)) até uma espessura de cerca de 200 nm ou mais. O desfoco padrão, −57,8 nm, é o desfoco de Scherzer de HRTEM para 200 kV e Cs = 1 mm e fica próximo de Δf_opt.
- Com um α maior, a sonda também fica mais larga no experimento, e o cálculo precisa de uma resolução angular mais fina. Com «Matriz comum» e **Resolução angular** em **Auto**, o passo fica mais fino à medida que a sonda se alarga.
- Com um corretor de aberrações (Cs de poucos µm ou menos), a fórmula dá 50 mrad ou mais, mas na prática aberrações de ordem superior (como C5), que o ReciPro não inclui, limitam α a cerca de 20–30 mrad. Com Cs ≈ 0, a sonda se alarga principalmente ao longo da espessura ($R \approx t\alpha$); a 200 kV e α = 25 mrad, os 0,4 mrad de «Por direção» ainda bastam até cerca de 120 nm.
- O melhor α em um experimento também depende do tamanho da fonte, da aberração cromática e do objetivo; em ABF, por exemplo, α deve ser pelo menos o ângulo externo do detector.

---

## Opções STEM (simulação)

![Opções STEM (simulação)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : como a imagem é calculada: **Auto** (padrão), **Matriz comum** ou **Por direção**. **Auto** usa «Matriz comum», a menos que uma macro tenha definido uma opção que só existe em «Por direção» (como `STEM.HolzBothSides` ou `STEM.TdsKernel`). A linha abaixo mostra o método para as condições atuais, e os campos que esse método não usa ficam ocultos. «Matriz comum» não usa **Ondas** nem **Espessura da fatia (TDS)**. Veja [Métodos de cálculo](#calculation-methods).
- **Resolução angular** : passo entre as direções de incidência da sonda (mrad). Escolha **Auto** (padrão) ou digite um valor.
    - **Auto** : «Matriz comum» escolhe os passos com base nas aberrações da lente, na espessura da amostra e no cristal. As ondas no cristal são calculadas apenas para direções de incidência com um passo grosseiro e interpoladas entre elas (quando a interpolação não economizaria tempo, todas as direções são calculadas). As aberrações da lente e a abertura entram com um passo fino. Os passos são escolhidos durante o cálculo, por isso o campo mostra “—”; depois do cálculo, a linha **Calculado** mostra o passo grosseiro. «Por direção» usa 0,4 mrad, ou um passo mais fino quando o semiângulo de convergência é pequeno.
    - **Um valor fixo** : desmarque **Auto** para digitar o passo. Valores menores amostram a sonda com mais detalhe, mas o cálculo demora mais; o número de direções cresce com o quadrado de $\alpha/\Delta\alpha$. «Matriz comum» divide os vetores da rede recíproca em passos iguais, não maiores que esse valor, e calcula todas as direções, sem interpolação. A linha abaixo do campo mostra o número de direções e o passo (por exemplo, `12,597 direções incidentes, passo 0.399 mrad`). Use essa opção para conferir o resultado de **Auto**.
    - Ao longo de um eixo de zona normal à superfície da amostra, «Por direção» também usa uma grade alinhada com a rede recíproca, desde que todas as reflexões utilizadas, inclusive as HOLZ, caiam sobre ela. Nos demais casos, usa uma grade quadrada $N\times N$ com $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, da qual só são calculadas as direções dentro de um disco cerca de 5 % maior que o ângulo de convergência (margem para a interpolação). A linha abaixo do campo mostra então a divisão da grade quadrada (por exemplo, `Grade: 132²`). Para a convergência medida na grade quadrada, veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espessura da fatia (TDS)** (somente em Por direção) define a espessura de cada fatia da amostra no cálculo da intensidade do espalhamento térmico difuso (TDS, inelástico), em nm (padrão 1, faixa de 0,1 a 10). Valores menores refinam a integração em profundidade e aumentam o tempo de cálculo.
- **Calculado** (**Base usada** em «Por direção») : as condições usadas para a imagem exibida. Com «Matriz comum» e a resolução angular automática, essa linha informa o número de direções de incidência para as quais as ondas no cristal foram de fato calculadas e o passo entre elas, por exemplo `Calculado: 517 direções, passo 2.19 mrad`. Uma linha laranja `Vibração térmica limitada a B = 20 Å²` lista os átomos cujos parâmetros de deslocamento são grandes demais e são limitados a esse valor no cálculo (veja [Precisão e limites](#method-accuracy)). Para «Por direção», veja [Seleção de feixes no modo Por direção](#per-direction-basis). Para mais detalhes, posicione o ponteiro sobre a barra de status ou use a macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz comum | Por direção |
|---|---|---|
| Como é resolvido | O cristal é dividido em camadas de átomos, e as ondas passam por elas uma após a outra. Muitas direções de incidência compartilham uma matriz de espalhamento | O problema de autovalores das ondas de Bloch é resolvido para cada direção de incidência |
| Ondas incluídas | Escolhidas automaticamente com base no detector e no cristal, incluindo o espalhamento para as zonas de Laue de ordem superior (HOLZ) e o espalhamento elástico a altos ângulos | Aproximadamente o número pedido em **Ondas** |
| Espalhamento térmico difuso (TDS) | Os elétrons espalhados são seguidos até a superfície de saída, incluindo a sua difração posterior e novos espalhamentos térmicos difusos | Apenas o primeiro espalhamento térmico difuso, com uma aproximação local do núcleo do detector. A difração posterior não é incluída |
| EDX | A ionização pelos elétrons espalhados termicamente é incluída, levando em conta como esses elétrons se concentram ao longo das colunas atômicas | Supõe-se que os elétrons espalhados termicamente se distribuam uniformemente na célula unitária |
| Grade das direções de incidência | Alinhada com a rede recíproca. Com a resolução angular automática, calculada com um passo grosseiro e interpolada | Alinhada com a rede recíproca com incidência ao longo de um eixo de zona normal à superfície da amostra, se todas as reflexões utilizadas caírem sobre ela; nos demais casos, quadrada com interpolação |
| Orientação do cristal | Qualquer | Qualquer |
| Deslocamentos atômicos | Isotrópicos, anisotrópicos ou nenhum (rede estática) | Isotrópicos, anisotrópicos ou nenhum (rede estática) |

Normalmente, deixe **Método** em **Auto**, que calcula com «Matriz comum». Use «Por direção» para comparar com resultados de versões anteriores ou para selecionar as ondas difratadas e estudar a sua contribuição para a imagem. A macro `STEM.RunInfo()` também informa o método usado para a imagem exibida.

**Por que muitas direções podem compartilhar uma matriz de espalhamento.** Em um cristal perfeito, as ondas incidentes cujos vetores de onda transversais diferem por um vetor da rede recíproca se acoplam com o mesmo conjunto de ondas difratadas. As suas soluções são colunas diferentes de uma mesma matriz de espalhamento e, por isso, podem ser calculadas juntas. O ReciPro divide o cristal em camadas de átomos e calcula, uma após a outra, o espalhamento em cada camada e a propagação até a seguinte. As alturas dos átomos são mantidas, de modo que o espalhamento para as zonas de Laue de ordem superior é incluído sem que seja preciso escolher o número delas. Para a teoria e a bibliografia, veja o [Apêndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Elétrons espalhados pela vibração térmica.** «Matriz comum» segue os elétrons espalhados termicamente desde cada átomo até a superfície de saída. Isso inclui a sua concentração ao longo das colunas atômicas e os espalhamentos térmicos posteriores. O modelo físico é o do método dos fônons congelados: os átomos vibram de forma independente. Não são usados números aleatórios; portanto, não há o ruído estatístico próprio do método dos fônons congelados.

**Superfícies da amostra.** «Matriz comum» supõe que as duas superfícies da amostra sejam perpendiculares ao feixe. Em uma amostra real, não se conhece a altura em que a superfície corta cada coluna atômica. Por isso, faz-se a média das imagens para diferentes alturas de corte. As colunas que diferem apenas nessa altura (as relacionadas por uma translação da rede, ou por um eixo helicoidal ou plano de deslizamento paralelo ao feixe) têm o mesmo brilho. Em uma amostra fina real, colunas do mesmo tipo podem ter brilhos diferentes porque a superfície as corta em alturas diferentes. Para a egirina (NaFeSi₂O₆) ao longo de [011], por exemplo (200 kV, α = 20 mrad, detector de 80–250 mrad), o brilho das colunas de Fe pode variar de 83 a 107 % da média com espessura de 5 nm e de 95 a 105 % com 20 nm. Não é possível calcular os efeitos de uma estrutura de superfície conhecida em uma amostra fina nem os da forma de uma nanopartícula.

**Exemplos de tempo de cálculo.** Imagens HAADF foram calculadas com 8 threads em um PC de 16 núcleos (AMD Ryzen 9 9950X), ao longo de [001] ([110] para GaAs e Si), a 200 kV com α = 10 mrad, detector de 80–250 mrad, espessura de 20 nm, 64 × 64 pixels e resolução angular automática. SrTiO₃, Au, GaAs, Si e quartzo levaram 2–4 s; olivina, 5 s; albita, 6 s; piropo, 9–10 s; e enstatita, 15–16 s. Células unitárias grandes de baixa simetria, eixos de zona de índices altos, semiângulos de convergência grandes e mapas EDX demoram mais.

### Precisão e limites {#method-accuracy}

!!! warning "Antes de comparar intensidades com um experimento"
    As precisões indicadas aqui vêm de comparações com cálculos mais rigorosos que usam o mesmo modelo dos átomos. As diferenças em relação a um experimento incluem também efeitos externos a este cálculo, como erros nos parâmetros de deslocamento atômico e na espessura da amostra, a resposta do detector, camadas superficiais amorfas e o espalhamento por excitação de plásmons.

**Matriz comum**

- **Comparação com o método dos fônons congelados.** As imagens foram comparadas com cálculos multislice de outro programa, com o método dos fônons congelados. Em 81 pontos de 24 condições, incluindo SrTiO₃, Au, WC e soluções sólidas (30–1000 kV, espessura de 0,8–41 nm, detector de 80–250 mrad), a diferença RMS da intensidade média foi de 0,5 %, e a maior diferença foi de 2,6 %, para Au a 1000 kV.
- **Resolução angular automática.** As imagens foram comparadas com cálculos de todas as direções com um passo fino em 27 condições, incluindo eixos de zona de índices altos, detectores de baixo ângulo e semiângulos de convergência grandes. As médias das imagens diferiram em menos de 0,3 %, e os pixels individuais, em menos de cerca de 1 % da média da imagem.
- **Condições com erros maiores.** Em amostras espessas que contêm elementos pesados (como 60 nm de PbTe ou Pt), a intensidade a altos ângulos fica cerca de 1 % baixa demais. Detectores com uma faixa angular estreita, de cerca de 10 mrad, podem apresentar erros de 1–2 %, e elementos pesados a 1000 kV, erros de 1–3 %. Em estruturas nas quais um átomo pesado com ocupação inferior a 1 está dividido entre dois sítios separados por 0,03–0,1 nm, a intensidade a altos ângulos pode ter um erro de vários por cento.
- **Vibrações térmicas grandes.** Os átomos cujo deslocamento equivale a um $B$ isotrópico acima de 20 Å² são calculados com 20 Å². A linha laranja em *Opções STEM (simulação)* e a dica de ferramenta da barra de status listam esses átomos e os seus valores originais. Verifique se os valores estão corretos.
- Para conferir um resultado, desmarque **Auto** em **Resolução angular** e compare com imagens calculadas para todas as direções com passos cada vez menores.

**Por direção**

- **Tratamento do espalhamento térmico difuso.** A difração posterior dos elétrons espalhados e os seus novos espalhamentos térmicos difusos não são calculados, e o núcleo do detector usa uma aproximação local. O número de ondas difratadas também é limitado. Por isso, as intensidades das imagens de campo escuro podem diferir em dezenas de por cento das obtidas com «Matriz comum», e aumentar o número de ondas difratadas não elimina a diferença. A tabela mostra o intervalo da diferença relativa da média da imagem em relação a «Matriz comum» (ao longo de [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² para Au), 10–40 nm, 80–400 ondas difratadas). Não compare intensidades absolutas entre imagens calculadas com métodos diferentes.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Número de ondas difratadas.** Aumente **Ondas** por etapas até que nem as intensidades nas posições de interesse nem a média da imagem mudem mais.
- **Grade quadrada.** Na grade quadrada, as amplitudes são interpoladas entre as direções de incidência, e um passo grosseiro representa mal as bordas da abertura e do detector. As intensidades locais e o contraste podem mudar em amostras espessas, com detectores de campo claro estreitos e com aberrações grandes; verifique com uma **Resolução angular** menor. Na grade alinhada com a rede recíproca, nada é interpolado, e as bordas da abertura e do detector entram pela área. Para Au [001] (200 kV, α = 20 mrad, 10 nm, detector de 30–100 mrad, Cs = 0), o erro de contraste com a mesma **Resolução angular** foi menos de um quinto do erro na grade quadrada.
- **Intensidades negativas.** A detecção aproximada do TDS pode gerar intensidades negativas, fisicamente impossíveis.

**Ambos os métodos**

- **Sondas repetidas.** Amostrar as direções de incidência com um passo Δθ faz a sonda calculada se repetir com um período λ/Δθ (6,3 nm para 0,4 mrad a 200 kV), assim como, em um cálculo multislice, a sonda se repete com o tamanho da célula periódica (supercélula). Se a aberração esférica, o desfoco e a espessura da amostra alargam a sonda até um raio $R$ maior que metade desse período, as sondas repetidas se sobrepõem e interferem, e o contraste pode errar em dezenas de por cento. Com «Matriz comum» e **Resolução angular** em **Auto**, o passo é escolhido de modo que elas não se sobreponham, e normalmente esse problema não ocorre. Com um passo fixo, e com «Por direção», o ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ângulos θ até α e profundidades z até a espessura (Δf < 0: subfoco). Se o passo for grosseiro demais, a barra de status mostra um aviso, e a dica de ferramenta informa $R$ e o passo necessário, $\lambda/(2R)$. A imagem em si não é alterada. Por exemplo, a 200 kV com Cs = 1 mm, desfoco de Scherzer e α = 25 mrad, $R$ é de cerca de 14 nm e o passo precisa ser menor que cerca de 0,09 mrad. Com α = 10 mrad (padrão), $R$ é de cerca de 1 nm e 0,4 mrad basta. O que mudar depende do que pode ser mudado:

    - A **Resolução angular** é apenas um ajuste do cálculo. Um valor de $\lambda/(2R)$ ou menor elimina a sobreposição com ambos os métodos, sem mudar as condições. Com «Matriz comum», **Auto** também basta.
    - O semiângulo de convergência α pode ser alterado no experimento. Se α for maior que o ângulo que dá a sonda mais fina para esse Cs (veja [Semiângulo de convergência recomendado](#recommended-alpha)), a sonda também é larga no experimento, e a dica de ferramenta avisa. Verifique se α corresponde ao do experimento.
    - Cs e a razão entre os ângulos interno e externo do detector são fixados pelo instrumento. Informe os valores do instrumento em vez de alterá-los para evitar o aviso.
- **Tamanho do pixel.** Escolha um tamanho de pixel (**Resolução**) menor que $\lambda/(4\sin\alpha)$: 25 pm a 200 kV e α = 25 mrad, 6,3 pm a α = 100 mrad. Pixels maiores não conseguem mostrar os detalhes mais finos que a sonda pode produzir, e a média da imagem pode ficar incorreta.
- **Correção de pixels negativos.** Após aplicar o desfoque devido ao tamanho da fonte, o ReciPro define como 0 os pixels negativos da imagem elástica e da imagem de TDS separadamente e depois soma as duas imagens. Para cada uma dessas imagens, a barra de status exibe um aviso se o mínimo antes da correção for inferior a −10⁻⁸ e, além disso, ou o seu valor absoluto ultrapassar 5 % do máximo antes da correção, ou o aumento da média ultrapassar 1 % da média corrigida. A dica de ferramenta mostra os valores. Com «Matriz comum», nenhum pixel era negativo antes dessa correção nas condições usadas para verificar a precisão.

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

Com «Matriz comum», não é preciso se preocupar com a divisão da grade. Com «Por direção», o número de direções de incidência e o passo entre elas aparecem abaixo de **Resolução angular**, em *Opções STEM (simulação)*, se todas as reflexões, inclusive as HOLZ, puderem cair sobre a grade alinhada. Nos demais casos, aparece a divisão da grade quadrada e, enquanto **Calcular mapas EDX** estiver marcado, também a divisão recomendada, por exemplo `Grade: 132² (recomendado: ≥48²)`. Essa grade é determinada pela **Resolução angular** e pelo ângulo de convergência; veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Abaixo da divisão recomendada, o desvio da simetria hermitiana em ±q pode ultrapassar a tolerância e interromper o cálculo; por isso, o valor aparece em laranja e o programa pede confirmação antes de iniciar o cálculo.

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

Os mapas EDX são calculados na mesma execução e com o mesmo [método](#calculation-methods) que a imagem STEM. Ambos os métodos somam, ao longo da espessura da amostra, a ionização das camadas internas causada pelos elétrons na amostra.

**Matriz comum**

- A ionização pelas ondas espalhadas elasticamente e pelos elétrons espalhados termicamente é calculada a partir da intensidade eletrônica nos átomos. Isso inclui a concentração dos elétrons espalhados perto das colunas atômicas. As alturas dos átomos são mantidas, de modo que cristais com um período longo ao longo do feixe também podem ser calculados.
- Em comparação com o método dos fônons congelados, as intensidades médias diferiram em menos de 0,6 % para as linhas K de SrTiO₃ e forsterita e para a linha Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm) e em menos de 0,9 % para as linhas Au L₃ e M₅.
- O sinal fraco de um elemento leve que aparece sobre uma coluna pesada vizinha pode ter um erro de vários por cento. Em cristais com Pb, a intensidade de O-K sobre as colunas de Pb (de 1/7 a 1/35 da intensidade nas posições de O) ficou 1–7 % alta demais.
- Com $B$ = 0, as intensidades de EDX também podem diferir muito da realidade. Atribua aos átomos valores adequados de $B$.

**Por direção**

- A ionização por elétrons que sofreram espalhamento térmico difuso é somada como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aqui, $C(\mathbf R,z)$ é a fração dos elétrons que, com a sonda em $\mathbf R$, não sofreram espalhamento térmico até a profundidade $z$, e $\mu_{00}$ é a ionização por unidade de profundidade, em média na célula unitária. Com isso, supõe-se que os elétrons espalhados se distribuam uniformemente na célula unitária. Na realidade, parte deles permanece perto das colunas atômicas; por isso, as intensidades são baixas demais em amostras espessas de elementos pesados.
- Um valor baixo demais em **Ondas** pode levar a uma subestimativa da ionização das camadas internas, que ocorre perto dos núcleos. Os mapas EDX exigem mais ondas difratadas que a imagem STEM. Para SrTiO₃ [001] com $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), as intensidades médias foram menores que as obtidas com «Matriz comum» em cerca de 21 % (80 feixes) e 12 % (160 feixes) para Ti-K, e em cerca de 6 % e 1 %, respectivamente, para O-K. A diferença depende do elemento, da camada eletrônica e da espessura. Não use esses valores como fatores de correção; aumente o número de ondas difratadas até que as intensidades não mudem mais.
- **Espessura da fatia (TDS)** define o passo de integração em profundidade. O erro de integração cresce aproximadamente na mesma proporção que a **Espessura da fatia (TDS)**. Para SrTiO₃ com 39 nm de espessura, o erro em relação ao pico foi de cerca de 2–3 % com fatias de 1 nm, 4–8 % com 2 nm e 12–23 % com 4 nm. Reduzir a espessura da fatia à metade reduz o erro aproximadamente à metade e praticamente dobra o custo da integração em profundidade.

No método Por direção na grade quadrada, na presença de aberrações (por exemplo, Cs = 1 mm com desfoco de Scherzer e α = 25 mrad), a fase de aberração oscila rapidamente na grade de direções da sonda. Mesmo com uma grade fina, o cálculo STEM-EDX pode ser interrompido com o erro *non-Hermitian residual*. Essa interrupção evita artefatos de alguns por cento nos mapas devido à amostragem angular insuficiente. Reduza bastante o valor de **Resolução angular**, mesmo que o cálculo demore mais. Em teoria, a média de um mapa EDX em um período completo do cristal independe das aberrações. Já as intensidades nas colunas atômicas individuais e a média em um campo de visão limitado dependem delas. Na grade alinhada com a rede recíproca (veja **Resolução angular**) não há interpolação, por isso esse erro normalmente não ocorre. Ainda assim, o mapa fica errado se o passo for grosseiro demais para a sonda (veja a sonda repetida em [Precisão e limites](#method-accuracy)). Verifique se o resultado se mantém ao reduzir o valor de **Resolução angular**.

Nos dois métodos, o ReciPro substitui por 0 os valores negativos dos pixels dos mapas EDX. A barra de status exibe um aviso se o valor absoluto do pixel mais negativo ultrapassar 5 % da intensidade máxima ou se o aumento da intensidade média causado pela correção ultrapassar 1 % da média corrigida. A dica de ferramenta mostra os detalhes de cada canal afetado.

---

## Custo computacional

A simulação STEM é computacionalmente cara, portanto defina os parâmetros a seguir adequadamente.

| Fator | Impacto |
|--------|--------|
| **Ângulo de convergência** | Maior → mais sobreposição dos discos CBED → custo maior |
| **Ondas de Bloch** (Por direção) | O custo do problema de autovalores escala com N³ |
| **Cristal e direção do feixe** («Matriz comum») | Quanto maior a célula unitária, menor a simetria ou mais altos os índices do eixo de zona, mais tempo e memória são necessários |
| **Parâmetros de deslocamento atômico** («Matriz comum») | Se ausentes ou muito pequenos, são necessárias muito mais direções de incidência → muito mais tempo, sobretudo nos mapas EDX |
| **Espessura** (Matriz comum) | Maior → as ondas são propagadas por uma distância maior → mais tempo |
| **Mapas EDX** | Quanto mais canais (elemento e camada eletrônica), mais tempo e memória são necessários |
| **Resolução angular** | Com «Matriz comum», **Auto** costuma ser o mais rápido. Com um passo fixo, o número de direções de incidência cresce com o inverso do quadrado do passo |
| **Pixels da imagem (Tamanho)** | Em **Por direção**, afetam apenas a síntese final no espaço real (pixels × número de vetores $Q$). As etapas 1–4 independem desse número. |

---

## Importância do fator de temperatura

Para modelar o espalhamento térmico difuso em HAADF-STEM, informe os parâmetros de deslocamento atômico adequados a cada sítio (B isotrópico ou parâmetros anisotrópicos). Esses parâmetros determinam o fator de Debye–Waller. Use valores conhecidos, por exemplo, da literatura. Se o valor for desconhecido, pode-se usar $B \approx 0.5\ \text{Å}^2$ em um cálculo de teste. Sítios com deslocamento nulo não contribuem para o TDS. Se todos tiverem deslocamento nulo, a intensidade de TDS será zero e a imagem HAADF não será calculada corretamente. Nesse caso, aparece em laranja no quadro **Opções STEM** a mensagem **Sem parâmetros de deslocamento atômico efetivos: cálculo sem vibração térmica (TDS = 0). As imagens de campo escuro podem diferir muito das experimentais.** Ainda é possível executar o cálculo. O aviso desaparece assim que pelo menos um sítio de ocupação não nula tiver um parâmetro de deslocamento efetivo positivo. Confira todos os sítios.

A forma de calcular o sinal TDS depende do [método](#calculation-methods). «Matriz comum» segue os elétrons espalhados termicamente até a superfície de saída. «Por direção» usa uma aproximação local do núcleo do detector e não calcula a difração posterior ao espalhamento difuso. A aproximação local é menos precisa para detectores estreitos, elementos pesados e tensões de aceleração baixas. Consulte [Precisão e limites](#method-accuracy) antes de usar intensidades absolutas.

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

Para amostras muito finas, as distribuições de intensidade nos mapas normalizados de Ti-K e Sr-L diferem em 1–2 %. Os **totais** diferem em ±10–17 % porque os dois códigos obtêm as seções de choque de ionização de fontes diferentes (Bote–Salvat no ReciPro, tabelas do grupo Allen no py_multislice). Nesta figura (v4.945), a razão ReciPro / py_multislice também cai com a espessura, porque essa versão não contava a ionização pelos elétrons espalhados termicamente. As versões posteriores a incluem. Sem aberrações e com «Matriz comum», a razão dos totais entre 3,91 e 62,48 nm é 1,10–1,09 para O-K, 0,97–0,94 para Ti-K e 1,00–0,99 para Sr-L (sem essa ionização, 1,09–0,90, 0,94–0,71 e 0,93–0,69). A razão Ti-K / O-K em 62,48 nm é 0,86 vez a do py_multislice. Para Au [001] com 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²), Au-L é 1,02 vez o valor de um cálculo com fônons congelados. <!-- 261226Cl 測り直し: 新しい行列共有 -->

O relatório completo, com as curvas quantitativas e a análise em frequência espacial, está disponível em PDF: [Comparação de simulações STEM-EDX por py_multislice e ReciPro (v4.945, conjunto de dados de ionização v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Veja também

- [Simulador HRTEM/STEM (visão geral)](index.md)
- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Apêndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
