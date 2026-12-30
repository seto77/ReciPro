# Simulação STEM

A **simulação STEM (Scanning Transmission Electron Microscopy)** calcula imagens de microscopia eletrônica de transmissão por varredura.

![Simulador no modo STEM](../../assets/cap-pt-auto/FormImageSimulator-stem.png)

> Para os controles do lado esquerdo (exibição do resultado, brilho e normalização), consulte a [página de visão geral](index.md#display-settings).

!!! tip "Para um primeiro cálculo"
    1. Na janela principal, escolha o cristal e a direção do feixe. Selecione **STEM**.
    2. Defina a tensão de aceleração, o semiângulo de convergência, os ângulos interno e externo do detector e a espessura da amostra.
    3. Deixe **Método** e **Resolução angular** em **Auto**. Para EDX, marque **Calcular mapas EDX**.
    4. Confira o método previsto na linha abaixo das configurações do método e clique em **Simular**.
    5. Confira as condições usadas abaixo dos controles e os avisos na barra de status. Antes de comparar intensidades, verifique a convergência conforme [Precisão e limites](#method-accuracy).

---

## Visão geral

Um feixe eletrônico convergente é varrido sobre a amostra, e os elétrons transmitidos e espalhados em cada posição de varredura são coletados por detectores anulares.

### Fluxo de cálculo

1. Calcular, com a teoria dinâmica da difração, como as ondas eletrônicas se propagam pelo cristal para as direções de incidência da sonda convergente ([métodos de cálculo](#calculation-methods)).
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

> **Configurações típicas de detector** (disponíveis no menu de clique direito das opções STEM; os valores são para um semiângulo de convergência α de cerca de 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Essas configurações alteram apenas os ângulos do detector, não α. O ABF (12–24 mrad) fica dentro do disco de campo claro apenas quando α é de 24 mrad ou mais, como numa sonda com correção de aberrações (Cs ≈ 0). Se α for aumentado com o valor padrão Cs = 1 mm, a sonda fica larga, também no experimento; veja [Semiângulo de convergência recomendado](#recommended-alpha).

---

## Parâmetros da amostra

![Parâmetros da amostra](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Espessura** define a espessura da amostra (nm). Esse valor só é ignorado quando **Espessura (nm)** está marcada no modo **Imagem em série**.

---

## Condições TEM

![Condições TEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parâmetro | Descrição | Padrão / típico |
|-----------|-------------|-------------------|
| **Tensão de acel.** | Tensão de aceleração (kV). O comprimento de onda do elétron corrigido relativisticamente é exibido ao lado | 200 kV |
| **Desfoco Δf** | Desfocagem da lente objetiva (formadora da sonda) (nm) | −57.8 nm |
| **Cs** | Coeficiente de aberração esférica (mm). Afeta o tamanho da sonda | 0.5–1.0 mm |
| **Cc** | Coeficiente de aberração cromática (mm) | 1.0–2.0 mm |
| **ΔV** | Largura a meia altura da dispersão de energia dos elétrons (eV) | 0.5–2.0 eV |

> **β (semiângulo de iluminação) está desativado no modo STEM**, porque o ângulo de convergência α assume o seu papel. A função de aberração $\chi$, o sinal de Δf (negativo = subfoco) e o menu de clique direito de **Condições TEM** (zerar aberrações, desfoco de Scherzer, predefinições de microscópio) são os mesmos da [Simulação HRTEM](1-hrtem-simulation.md#tem-conditions).

---

## Opções STEM (óptica)

![Opções STEM (óptica)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Defina a geometria da sonda convergente e do detector anular. Cada ângulo também é exibido convertido em um raio no espaço recíproco $\sin\theta/\lambda$ (nm⁻¹) à direita.

| Parâmetro | Descrição | Padrão / típico |
|-----------|-------------|-------------------|
| **Semiâng. conv. α** | Semiângulo de convergência da sonda (mrad). Quando as aberrações são pequenas, valores maiores produzem uma sonda mais fina. Mudar o ângulo também altera o contraste de difração. Veja [Semiângulo de convergência recomendado](#recommended-alpha). | 10 mrad (padrão), cerca de 10 mrad sem corretor de aberrações (Cs ≈ 1 mm), 20–30 mrad com corretor |
| **Detector anular — Interno** | Semiângulo interno de coleta do detector anular (mrad). O sinal dentro desse ângulo é excluído | 80 (padrão, HAADF); BF: 0 |
| **Detector anular — Externo** | Semiângulo externo de coleta do detector anular (mrad). O detector exclui os sinais em ângulos iguais ou superiores a esse valor | 250 (padrão, HAADF); BF: 5 |
| **Tamanho efetivo da fonte (FWHM)** | Tamanho efetivo da fonte de elétrons (pm). Cada imagem de espalhamento elástico, TDS ou EDX passa por uma convolução com uma gaussiana dessa largura, mesmo quando ela é menor que um pixel. Valores maiores borram a imagem e reduzem o contraste de detalhes finos | 20 pm (padrão) |

Os ângulos do detector se aplicam apenas às imagens Elástico / TDS / Elástico & TDS, não aos mapas STEM-EDX. Os padrões valem apenas na primeira execução; depois disso, os últimos valores usados são restaurados. Em um microscópio, os ângulos interno e externo de um detector anular mudam ambos com o comprimento de câmera, e a razão entre eles é fixada pelo detector. Informe o par de ângulos correspondente ao comprimento de câmera usado no experimento.

### Semiângulo de convergência recomendado {#recommended-alpha}

Cs é uma propriedade da lente objetiva e não pode ser alterado em um experimento, mas o semiângulo de convergência α pode ser escolhido (com a abertura do condensador e os ajustes das lentes). Acima de certo α, a aberração esférica alarga a sonda. Uma escolha comum é a condição de Scherzer para STEM (Kirkland), que dá a sonda mais fina para um dado Cs e um dado comprimento de onda λ:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Cada célula dá α_opt (mrad) / Δf_opt (nm; negativo: subfoco).

- Nessas condições, as sondas repetidas não se sobrepõem até uma espessura de cerca de 200 nm ou mais, mesmo com a **Resolução angular** automática de «Por direção» (0,4 mrad; veja [Precisão e limites](#method-accuracy)). O desfoco padrão, −57,8 nm, é o desfoco de Scherzer de HRTEM (200 kV, Cs = 1 mm) e fica próximo de Δf_opt.
- Um α maior precisa de uma resolução angular mais fina. Com **Auto** em «Matriz comum», o passo fica mais fino à medida que a sonda se alarga.
- Com um corretor de aberrações (Cs de poucos µm ou menos), a fórmula dá 50 mrad ou mais, mas na prática aberrações de ordem superior (como C5), que o ReciPro não inclui, limitam α a cerca de 20–30 mrad. Com Cs ≈ 0, a sonda se alarga principalmente ao longo da espessura ($R \approx t\alpha$); a 200 kV e α = 25 mrad, os 0,4 mrad de «Por direção» ainda bastam até cerca de 120 nm.
- O melhor α também depende do tamanho da fonte, da aberração cromática e do objetivo; em ABF, por exemplo, α deve ser pelo menos o ângulo externo do detector.

---

## Opções STEM (simulação)

![Opções STEM (simulação)](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Método** : **Auto** (padrão), **Matriz comum** ou **Por direção** (veja [Métodos de cálculo](#calculation-methods)). **Auto** usa «Matriz comum», a menos que uma macro tenha definido uma opção que só existe em «Por direção» (como `STEM.HolzBothSides` ou `STEM.TdsKernel`). A linha abaixo mostra o método para as condições atuais, e os campos que esse método não usa ficam ocultos.
- **Resolução angular** : passo entre as direções de incidência da sonda (mrad). Escolha **Auto** (padrão) ou digite um valor.
    - **Auto** : «Matriz comum» escolhe os passos com base nas aberrações da lente, na espessura da amostra e no cristal. O campo mostra “—”; depois do cálculo, a linha **Calculado** mostra o passo grosseiro com que as ondas no cristal foram calculadas (para o passo grosseiro e a interpolação, veja o [Apêndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix)). «Por direção» usa 0,4 mrad, ou um passo mais fino quando o semiângulo de convergência é pequeno.
    - **Um valor fixo** : desmarque **Auto** para digitar o passo. Valores menores amostram a sonda com mais detalhe, mas o cálculo demora mais. «Matriz comum» divide os vetores da rede recíproca em passos iguais, não maiores que esse valor, e calcula todas as direções, sem interpolação. A linha abaixo do campo mostra o número de direções e o passo (por exemplo, `12,597 direções incidentes, passo 0.399 mrad`).
    - Quando «Por direção» usa a grade quadrada (veja a tabela em [Métodos de cálculo](#calculation-methods)), a linha abaixo do campo mostra a sua divisão (por exemplo, `Grade: 132²`). Para a fórmula e a convergência medida, veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Espessura da fatia (TDS)** (somente em Por direção) : espessura de cada fatia da amostra (nm, padrão 1, faixa de 0,1 a 10) no cálculo da intensidade do espalhamento térmico difuso (TDS, inelástico). Valores menores refinam a integração em profundidade, mas o cálculo demora mais.
- **Calculado** (**Base usada** em «Por direção») : as condições usadas para a imagem exibida. Com «Matriz comum» e a resolução angular automática, essa linha informa o número de direções de incidência para as quais as ondas no cristal foram de fato calculadas e o passo entre elas, por exemplo `Calculado: 517 direções, passo 2.19 mrad`. Uma linha laranja `Vibração térmica limitada a B = 20 Å²` lista os átomos cujos parâmetros de deslocamento são grandes demais (veja [Precisão e limites](#method-accuracy)). Para «Por direção», veja [Seleção de feixes no modo Por direção](#per-direction-basis). Para mais detalhes, posicione o ponteiro sobre a barra de status ou use a macro `STEM.BasisSummary()`.

---

## Métodos de cálculo {#calculation-methods}

| | Matriz comum | Por direção |
|---|---|---|
| Como é resolvido | O cristal é dividido em camadas de átomos, e as ondas passam por elas uma após a outra. Muitas direções de incidência compartilham uma matriz de espalhamento | O problema de autovalores das ondas de Bloch é resolvido para cada direção de incidência |
| Ondas incluídas | Escolhidas automaticamente com base no detector e no cristal, incluindo o espalhamento para as zonas de Laue de ordem superior (HOLZ) e o espalhamento elástico a altos ângulos | Aproximadamente o número pedido em **Ondas** |
| Espalhamento térmico difuso (TDS) | Os elétrons espalhados são seguidos até a superfície de saída, incluindo a sua difração posterior e novos espalhamentos térmicos difusos | Apenas o primeiro espalhamento térmico difuso, com uma aproximação local do núcleo do detector. A difração posterior não é incluída |
| EDX | A ionização pelos elétrons espalhados termicamente é incluída, levando em conta como esses elétrons se concentram ao longo das colunas atômicas | Supõe-se que os elétrons espalhados termicamente se distribuam uniformemente na célula unitária |
| Grade das direções de incidência | Alinhada com a rede recíproca. Com a resolução angular automática, calculada com um passo grosseiro e interpolada | Alinhada com a rede recíproca com incidência ao longo de um eixo de zona normal à superfície da amostra, se todas as reflexões utilizadas caírem sobre ela; nos demais casos, quadrada com interpolação |

Os dois métodos funcionam para qualquer orientação do cristal e para deslocamentos atômicos isotrópicos, anisotrópicos ou ausentes (rede estática).

Normalmente, deixe **Método** em **Auto**, que calcula com «Matriz comum». Use «Por direção» para comparar com resultados de versões anteriores ou para selecionar as ondas difratadas e estudar a sua contribuição para a imagem.

**Teoria de Matriz comum.** O modelo físico é o do método dos fônons congelados: os átomos vibram de forma independente. Não são usados números aleatórios; portanto, não há o ruído estatístico próprio do método dos fônons congelados. Para saber por que muitas direções podem compartilhar uma matriz de espalhamento, e para a bibliografia, veja o [Apêndice A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Superfícies da amostra.** «Matriz comum» supõe que as duas superfícies da amostra sejam perpendiculares ao feixe e faz a média das imagens para diferentes alturas em que a superfície corta as colunas atômicas. As colunas que diferem apenas nessa altura (as relacionadas por uma translação da rede, ou por um eixo helicoidal ou plano de deslizamento paralelo ao feixe) têm, por isso, o mesmo brilho, embora possam diferir em uma amostra fina real. Para a egirina (NaFeSi₂O₆) ao longo de [011], por exemplo (200 kV, α = 20 mrad, detector de 80–250 mrad), o brilho das colunas de Fe pode variar de 83 a 107 % da média com espessura de 5 nm e de 95 a 105 % com 20 nm. Não é possível calcular os efeitos de uma estrutura de superfície conhecida em uma amostra fina nem os da forma de uma nanopartícula.

**Exemplos de tempo de cálculo.** Com 8 threads em um AMD Ryzen 9 9950X, imagens HAADF ao longo de [001] ([110] para GaAs e Si) a 200 kV (α = 10 mrad, detector de 80–250 mrad, espessura de 20 nm, 64 × 64 pixels, resolução angular automática) levaram 2–4 s para SrTiO₃, Au, GaAs, Si e quartzo, 5–6 s para olivina e albita, 9–10 s para piropo e 15–16 s para enstatita.

### Precisão e limites {#method-accuracy}

!!! warning "Antes de comparar intensidades com um experimento"
    As precisões indicadas aqui vêm de comparações com cálculos mais rigorosos que usam o mesmo modelo dos átomos. As diferenças em relação a um experimento incluem também outros efeitos, como erros nos parâmetros de deslocamento atômico e na espessura da amostra, a resposta do detector, camadas superficiais amorfas e o espalhamento por excitação de plásmons.

**Matriz comum**

- **Comparação com o método dos fônons congelados.** Em comparação com cálculos multislice de outro programa com fônons congelados, em 24 condições, incluindo SrTiO₃, Au, WC e soluções sólidas (30–1000 kV, espessura de 0,8–41 nm, detector de 80–250 mrad), a diferença RMS da intensidade média foi de 0,5 %, e a maior diferença foi de 2,6 %, para Au a 1000 kV.
- **Resolução angular automática.** Em comparação com cálculos de todas as direções com um passo fino em 27 condições, incluindo eixos de zona de índices altos, detectores de baixo ângulo e semiângulos de convergência grandes, as médias das imagens diferiram em menos de 0,3 %, e os pixels individuais, em menos de cerca de 1 % da média da imagem.
- **Condições com erros maiores.** Em amostras espessas que contêm elementos pesados (como 60 nm de PbTe ou Pt), a intensidade a altos ângulos fica cerca de 1 % baixa demais. Detectores com uma faixa angular estreita, de cerca de 10 mrad, podem apresentar erros de 1–2 %, e elementos pesados a 1000 kV, erros de 1–3 %. Em estruturas nas quais um átomo pesado com ocupação inferior a 1 está dividido entre dois sítios separados por 0,03–0,1 nm, a intensidade a altos ângulos pode ter um erro de vários por cento.
- **Vibrações térmicas grandes.** Os átomos cujo deslocamento equivale a um $B$ isotrópico acima de 20 Å² são calculados com 20 Å². A linha laranja em *Opções STEM (simulação)* e a dica de ferramenta da barra de status listam esses átomos e os seus valores originais; verifique se os valores estão corretos.
- Para conferir um resultado, desmarque **Auto** em **Resolução angular** e compare com imagens calculadas para todas as direções com passos cada vez menores.

**Por direção**

- **Tratamento do espalhamento térmico difuso.** A difração posterior dos elétrons espalhados e os seus novos espalhamentos térmicos difusos não são calculados. O núcleo do detector usa uma aproximação local, menos precisa para detectores estreitos, elementos pesados e tensões de aceleração baixas. Por isso, as intensidades das imagens de campo escuro podem diferir em dezenas de por cento das obtidas com «Matriz comum», e aumentar o número de ondas difratadas não elimina a diferença. Não compare intensidades absolutas entre imagens calculadas com métodos diferentes. A tabela mostra o intervalo da diferença relativa da média da imagem em relação a «Matriz comum» (ao longo de [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (0,6 Å² para Au), 10–40 nm, 80–400 ondas difratadas).

    | Detector (mrad) | Si | SrTiO₃ | TiO₂ (rutilo) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Número de ondas difratadas.** Aumente **Ondas** por etapas até que nem as intensidades nas posições de interesse nem a média da imagem mudem mais.
- **Grade quadrada.** Na grade quadrada, as amplitudes são interpoladas entre as direções de incidência, e um passo grosseiro representa mal as bordas da abertura e do detector. As intensidades locais e o contraste podem mudar em amostras espessas, com detectores de campo claro estreitos e com aberrações grandes; verifique com uma **Resolução angular** menor.

**Ambos os métodos**

- **Sondas repetidas.** Amostrar as direções de incidência com um passo Δθ faz a sonda calculada se repetir com um período λ/Δθ (6,3 nm para 0,4 mrad a 200 kV). Se a aberração esférica, o desfoco e a espessura da amostra alargam a sonda até um raio $R$ maior que metade desse período, as sondas repetidas se sobrepõem e interferem, e o contraste pode errar em dezenas de por cento. Com «Matriz comum» e **Resolução angular** em **Auto**, o passo é escolhido de modo que elas não se sobreponham. Com um passo fixo, e com «Por direção», o ReciPro estima $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ para ângulos θ até α e profundidades z até a espessura (Δf < 0: subfoco). Se o passo for grosseiro demais, a barra de status mostra um aviso (a imagem não é alterada), e a dica de ferramenta informa $R$ e o passo necessário, $\lambda/(2R)$. Por exemplo, a 200 kV com Cs = 1 mm, desfoco de Scherzer e α = 25 mrad, $R$ é de cerca de 14 nm e o passo precisa ser menor que cerca de 0,09 mrad. Com α = 10 mrad (padrão), $R$ é de cerca de 1 nm e 0,4 mrad basta. Se o aviso aparecer:

    - Defina a **Resolução angular** como $\lambda/(2R)$ ou menos, ou use **Auto** com «Matriz comum». É apenas um ajuste do cálculo, portanto elimina a sobreposição sem mudar as condições.
    - Verifique se o semiângulo de convergência α corresponde ao do experimento. Se α for maior que o ângulo que dá a sonda mais fina para esse Cs (veja [Semiângulo de convergência recomendado](#recommended-alpha)), a sonda também é larga no experimento, e a dica de ferramenta avisa.
    - Cs e a razão entre os ângulos interno e externo do detector são fixados pelo instrumento. Informe os valores do instrumento em vez de alterá-los para evitar o aviso.
- **Tamanho do pixel.** Escolha um tamanho de pixel (**Resolução**) menor que $\lambda/(4\sin\alpha)$: 25 pm a 200 kV e α = 25 mrad, 6,3 pm a α = 100 mrad. Pixels maiores não conseguem mostrar os detalhes mais finos que a sonda pode produzir, e a média da imagem pode ficar incorreta.
- **Correção de pixels negativos.** Com «Por direção», a detecção aproximada do TDS pode gerar intensidades negativas, fisicamente impossíveis. Após aplicar o desfoque devido ao tamanho da fonte, o ReciPro define como 0 os pixels negativos da imagem elástica e da imagem de TDS separadamente e depois soma as duas imagens. A barra de status exibe um aviso se o valor absoluto do mínimo antes da correção ultrapassar 5 % do máximo ou se a correção aumentar a média em mais de 1 % da média corrigida. A dica de ferramenta mostra os valores.

### Seleção de feixes no modo Por direção {#per-direction-basis}

- **Base usada** e **Feixes elásticos no anel** descrevem os feixes usados no cálculo da imagem STEM exibida (“—” antes do primeiro cálculo). A primeira linha informa o número de feixes e, para incidência ao longo de um eixo de zona, o índice *l* de cada zona de Laue e o número de feixes por zona. A camada `l=0` corresponde à zona de Laue de ordem zero e *l* positivo indica o lado da esfera de Ewald, onde aparece o anel HOLZ (por exemplo, `Base usada: 305 feixes (l=-1/0/1: 92/121/92)`). Para outras orientações, aparece “fora do eixo de zona”. A segunda linha indica quantos feixes elásticos têm o centro do disco no anel do detector e quantos desses feixes são HOLZ.

- **Anel HOLZ** : quando o feixe está ao longo de um eixo de zona e um anel HOLZ se sobrepõe à faixa angular do detector, uma terceira linha informa os ângulos do anel de menor ordem, o número de feixes da sua faixa e quantos deles estão na base (por exemplo, `Anel HOLZ 111–114 mrad (l=1): 44 de 228 feixes da faixa`).
    - A faixa reúne os feixes dessa camada com fator de estrutura elástico não desprezível que podem satisfazer a condição de Bragg para alguma direção do cone de convergência ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, estimativa paraxial). A intensidade elástica do anel só chega à imagem por meio dos feixes da faixa que estão na base. Se todas as reflexões de uma camada tiverem fator de estrutura nulo (por exemplo, *l* = 2 no Si ao longo de [111]), o programa pula essa camada, embora o espalhamento múltiplo ainda possa lhe conferir alguma intensidade. Para células unitárias grandes, a faixa é uma estimativa, marcada com “~”.
    - A segunda e a terceira linhas ficam laranja quando a base inclui menos da metade dos feixes da faixa. É um lembrete para repetir o cálculo com mais feixes; a cor, por si só, não indica a precisão nem a convergência. Mesmo com menos da metade deles, o erro da intensidade média pode ser pequeno (veja a tabela em *Ondas*, abaixo).

**Como os feixes são selecionados**

Os feixes HOLZ (*l* ≠ 0) são selecionados aos pares (g, −g), de modo que as camadas −l e +l têm o mesmo número de feixes. Os pares são classificados pela soma das suas importâncias, a média de $\min(1, |U_g/Q_g|)$ sobre o círculo de convergência ($Q_g$ inclui a variação com a direção de incidência), e essa classificação determina o número de feixes em cada camada de Laue. Um par só entra se tiver importância suficiente, portanto a base pode não conter nenhum feixe HOLZ (por exemplo, Au [001] a 200 kV com 80 feixes). A camada zero é preenchida em ordem de $|g|$, por grupos completos de mesmo módulo, inclusive as reflexões proibidas que o espalhamento múltiplo nessa camada pode excitar. Por isso, o total pode diferir um pouco do número solicitado.

A propriedade de macro `STEM.HolzBothSides` permite selecionar a base de um só lado, e a propriedade experimental `STEM.TdsKernel` seleciona o núcleo do detector no cálculo do TDS (veja [Funções integradas](../20-macro/1-built-in-functions.md)). A primeira linha identifica essas opções quando definidas.

---

## Modo único/série

![Modo único/série](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Imagem única** : calcula uma imagem STEM na espessura atual.
- **Imagem em série** : gera uma série de imagens com a espessura / desfocagem variada em etapas (definidas por **Início / Passo / Núm**; a lista abaixo também pode ser editada diretamente).

---

## Propriedades da imagem

![Propriedades da imagem](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Tamanho (L×A)** : número de pixels na imagem varrida (padrão 512×512).
- **Resolução** : resolução de amostragem (pm/px).

---

## Ondas

![Ondas](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Usado apenas no modo Por direção**; o campo fica oculto em Matriz comum. Número de ondas difratadas solicitado para o método de Bethe (padrão 80). O custo do problema de autovalores cresce com o cubo desse número. **O valor padrão serve para uma visão rápida; verifique o resultado aumentando o número.** As diferenças nem sempre diminuem de forma constante; portanto, compare mais de dois números. Cristais com célula unitária grande (p. ex., ortopiroxênio) podem precisar de 1000 ou mais.

    A tabela mostra a diferença da média da imagem (TDS e total, a maior entre 20 e 80 nm) em relação a um cálculo de referência com 600–2000 feixes, a 200 kV com semiângulo de convergência de 25 mrad, detector de 80–200 mrad e $B$ = 0,5 Å². Pixels individuais podem diferir mais (33 % do máximo da imagem para SrTiO₃ com 80 feixes).

    | Cristal e direção | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

    Em imagens BF e ABF (0–10 e 11–22 mrad), os maiores erros por pixel foram de 1–2 % para Si e 6–11 % para SrTiO₃ com 300 feixes, e de 1 % e 2–4 % com 600. Em mapas EDX de SrTiO₃ (até 39 nm de espessura), foram de 3–6 % com 128 feixes e de cerca de 1 % com 300.

---

## Função de transferência de contraste (STEM) {#ctf-stem}

A caixa de seleção **Função de transferência de contraste (CTF)** em **Condições TEM** abre a mesma janela de CTF do modo HRTEM. No modo STEM ela oferece duas opções:

- **Imagem coerente** : traça $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF e ACTF como no HRTEM, mas $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ é obtido do tamanho efetivo da fonte ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), e PCTF / ACTF são cortadas no ângulo de convergência.
- **Imagem incoerente** : traça a função de transferência incoerente, calculada integrando a função da lente sobre a sobreposição de duas aberturas formadoras de sonda e multiplicando por $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## Alvo de exibição STEM (lado do resultado) {#stem-display-target}

![Imagem STEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

A chave no canto inferior esquerdo da janela seleciona qual componente de espalhamento da imagem STEM já calculada deve ser mostrado, sem recalcular.

| Alvo de exibição | Descrição |
|----------------|-------------|
| **Elástico** | Imagem somente de espalhamento elástico |
| **TDS** | Imagem somente de espalhamento térmico difuso |
| **Elástico & TDS** | Soma das componentes elástica e de TDS (exatamente a soma das duas imagens acima, porque todas são [reconstruídas a partir da parte real](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)) |
| **EDX** | Mapa de raios X característicos. O canal a exibir (por exemplo `O-K`) é escolhido na caixa de combinação abaixo. Para colocar os canais em uma única faixa de exibição compartilhada, ative **EDX comum** em *Normalização* (veja a [página de visão geral](index.md#display-settings)) |

!!! note "Valores dos pixels"
    **Elástico**, **TDS** e **Elástico & TDS** indicam a fração calculada de elétrons incidentes que chegam ao detector. Para um detector que cubra todos os ângulos, no limite de espessura zero, essa fração é 1 para **Elástico** e **Elástico & TDS** e 0 para **TDS**. Detectores anulares adjacentes não contam duas vezes um feixe elástico na fronteira entre eles. O TIFF registra esses valores quando **Min** / **Max** em *Normalização* e **Desfoque gaussiano (FWHM)** em *Ajustar* estão todos desmarcados. A função de macro `STEM.GetImageValues()` também retorna esses valores. Os valores salvos com a v.4.956 ou anteriores são cerca de 2,7 vezes maiores, por um fator que depende um pouco da divisão da grade.

---

## Mapas elementares STEM-EDX {#stem-edx}

![Mapas elementares STEM-EDX](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Marque **Calcular mapas EDX** para calcular os mapas de raios X característicos junto com a imagem STEM. Depois, alterne entre eles em [Imagem STEM](#stem-display-target) sem repetir o cálculo.

São calculados **todos os canais elemento/camada possíveis para este cristal nesta tensão de aceleração**, e a linha abaixo da caixa de seleção os lista (por exemplo `3 mapa(s): O-K, Mg-K, Al-K`). Um canal está disponível quando a tensão de aceleração está na faixa de 30–400 kV, a borda de ionização fica abaixo dela e a camada é coberta pelos dados fornecidos com o programa — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86). Os canais L e M somam as subcamadas presentes. Os fatores de forma de ionização totalmente relativísticos vão até um vetor de espalhamento de 16 Å⁻¹, ou menos em tensões de aceleração baixas. Onde o cálculo precisa de um vetor de espalhamento maior, o fator de forma é zerado e o canal é marcado com ⚠ na caixa de combinação de EDX. Se nenhum canal estiver disponível, a execução é recusada com uma mensagem explicativa.

Quando «Por direção» usa a grade quadrada, a linha abaixo de **Resolução angular**, em *Opções STEM (simulação)*, mostra a sua divisão e a recomendada, por exemplo `Grade: 132² (recomendado: ≥48²)`. A divisão é determinada pela **Resolução angular** e pelo ângulo de convergência; veja [Amostragem angular da sonda](../appendix/a3-bloch-wave/stem.md#angular-sampling). Abaixo do valor recomendado, ela aparece em laranja e o programa pede confirmação antes de iniciar o cálculo, porque o desvio da simetria hermitiana em ±q pode ultrapassar a tolerância e interromper a execução.

!!! warning "O que os valores representam"
    Para um canal de camada (K, L, M), o mapa é o **número de vacâncias de camada interna geradas por elétron incidente**; não se aplica o rendimento de fluorescência. Para uma série de linhas (Kα, Kβ, Lα, Lβ, Mα), calculada quando **Séries de linhas (Kα, Lα…)** está marcada, é o **número de fótons de raios X gerados por elétron incidente**, em todas as direções e antes da detecção: aplicam-se o rendimento de fluorescência, as cascatas Coster–Kronig e radiativas e a ramificação das linhas (xraylib 4.2.1), mas não a cascata Auger. Em ambos os casos, a autoabsorção na amostra, o ângulo sólido e a eficiência do detector **não** são aplicados. Use os mapas para a distribuição espacial e para comparar espessura ou orientação, não para quantificação absoluta.

### Parâmetros do detector (reservados)

**Autoabsorção**, **Ângulo de saída** e **Detector** são exibidos, mas desativados, porque o modelo de detector ainda não está implementado. A tabela mostra como cada fator afeta as razões de intensidade dentro de um mapa e entre elementos.

| Fator | Contraste pixel a pixel em um mapa | Razão entre mapas de elementos |
|---|---|---|
| Autoabsorção (ângulo de saída) | **altera** | **altera** |
| Janela / camada morta / eficiência do detector | sem efeito | **altera fortemente** |
| Ângulo sólido do detector, corrente do feixe, tempo de permanência | sem efeito | sem efeito |

### Precisão e custo computacional {#edx-accuracy}

Os mapas EDX são calculados com o mesmo [método](#calculation-methods) da imagem STEM, somando ao longo da espessura da amostra a ionização das camadas internas causada pelos elétrons na amostra.

**Matriz comum**

- Em comparação com o método dos fônons congelados, as intensidades médias diferiram em menos de 0,6 % para as linhas K de SrTiO₃ e forsterita e para a linha Sr L₃ de SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm) e em menos de 0,9 % para as linhas Au L₃ e M₅.
- O sinal fraco de um elemento leve que aparece sobre uma coluna pesada vizinha pode ter um erro de vários por cento. Em cristais com Pb, a intensidade de O-K sobre as colunas de Pb (de 1/7 a 1/35 da intensidade nas posições de O) ficou 1–7 % alta demais.
- Com $B$ = 0, as intensidades de EDX também podem diferir muito da realidade.

**Por direção**

- A ionização por elétrons que sofreram espalhamento térmico difuso é somada como $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$. Aqui, $C(\mathbf R,z)$ é a fração dos elétrons que, com a sonda em $\mathbf R$, não sofreram espalhamento térmico até a profundidade $z$, e $\mu_{00}$ é a ionização por unidade de profundidade, em média na célula unitária. Com isso, supõe-se que os elétrons espalhados se distribuam uniformemente na célula unitária; por isso, as intensidades são baixas demais em amostras espessas de elementos pesados.
- Um valor baixo demais em **Ondas** pode levar a uma subestimativa da ionização das camadas internas, que ocorre perto dos núcleos; os mapas EDX exigem mais ondas difratadas que a imagem STEM. Para SrTiO₃ [001] com $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm), as intensidades médias foram menores que as obtidas com «Matriz comum» em cerca de 21 % (80 feixes) e 12 % (160 feixes) para Ti-K, e em cerca de 6 % e 1 %, respectivamente, para O-K. A diferença depende do elemento, da camada eletrônica e da espessura. Não use esses valores como fatores de correção; aumente o número de ondas difratadas até que as intensidades não mudem mais.
- O erro da integração em profundidade cresce aproximadamente na mesma proporção que a **Espessura da fatia (TDS)**: cerca de 2–3 % com 1 nm, 4–8 % com 2 nm e 12–23 % com 4 nm (em relação ao pico, SrTiO₃ com 39 nm).
- Na grade quadrada com aberrações (por exemplo, Cs = 1 mm com desfoco de Scherzer e α = 25 mrad), a execução pode ser recusada com o erro *non-Hermitian residual* mesmo com uma grade fina. A recusa protege o mapa de artefatos de alguns por cento causados por uma amostragem angular grosseira demais. Torne a **Resolução angular** bem mais fina. Na grade alinhada com a rede recíproca, esse erro normalmente não ocorre, mas o mapa fica errado se o passo for grosseiro demais para a sonda (veja as sondas repetidas em [Precisão e limites](#method-accuracy)). Verifique se uma **Resolução angular** mais fina dá o mesmo resultado.

Em teoria, a média de um mapa EDX em um período completo do cristal independe das aberrações. Já as intensidades nas colunas atômicas individuais e a média em um campo de visão limitado dependem delas.

Nos dois métodos, os pixels negativos de um mapa EDX são substituídos por 0 e informados na barra de status pelos mesmos critérios da imagem STEM (veja [Precisão e limites](#method-accuracy)). A dica de ferramenta mostra os detalhes de cada canal afetado.

---

## Custo computacional

| Fator | Impacto |
|--------|--------|
| **Ângulo de convergência** | Maior → mais sobreposição dos discos CBED → custo maior |
| **Ondas** (Por direção) | O custo do problema de autovalores escala com N³ |
| **Cristal e direção do feixe** («Matriz comum») | Quanto maior a célula unitária, menor a simetria ou mais altos os índices do eixo de zona, mais tempo e memória são necessários |
| **Parâmetros de deslocamento atômico** («Matriz comum») | Se ausentes ou muito pequenos, são necessárias muito mais direções de incidência → muito mais tempo, sobretudo nos mapas EDX |
| **Espessura** (Matriz comum) | Maior → as ondas são propagadas por uma distância maior → mais tempo |
| **Mapas EDX** | Quanto mais canais (elemento e camada eletrônica), mais tempo e memória são necessários |
| **Resolução angular** | Com «Matriz comum», **Auto** costuma ser o mais rápido. Com um passo fixo, o número de direções de incidência cresce com o inverso do quadrado do passo |
| **Pixels da imagem (Tamanho)** | Em **Por direção**, apenas a síntese final no espaço real depende deles (pixels × número de vetores $Q$) |

---

## Importância do fator de temperatura

Para modelar o espalhamento térmico difuso em HAADF-STEM, informe os parâmetros de deslocamento atômico adequados a cada sítio (B isotrópico ou parâmetros anisotrópicos). Use valores conhecidos, por exemplo, da literatura. Se o valor for desconhecido, pode-se usar $B \approx 0.5\ \text{Å}^2$ em um cálculo de teste.

Sítios com deslocamento nulo não contribuem para o TDS. Se todos tiverem deslocamento nulo, a intensidade de TDS será zero, e as imagens de campo escuro podem diferir muito das experimentais. Nesse caso, aparece em laranja no quadro **Opções STEM** a mensagem **Sem parâmetros de deslocamento atômico efetivos: cálculo sem vibração térmica (TDS = 0).** O aviso desaparece assim que pelo menos um sítio de ocupação não nula tiver um parâmetro de deslocamento efetivo positivo; portanto, confira todos os sítios.

---

## Comparação com o Dr. Probe

A figura compara o ReciPro com o amplamente usado Dr. Probe GUI (v1.10) para detectores BF, ABF, LAADF e HAADF em uma série de espessuras (2,96–60,05 nm), sem aberrações (à esquerda) e com Cs = 0,2 mm e desfoco = −25,9 nm (à direita). Os dois programas concordam bem para todos os detectores e espessuras. O ReciPro v4.854, usado aqui, é anterior ao método **Matriz comum**, e a sua base de feixes e a sua normalização diferem das atuais. Para a comparação de Matriz comum com outro programa, veja [Precisão e limites](#method-accuracy).

![Comparação de simulação STEM: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Um relatório mais detalhado está disponível em PDF: [Comparação de simulações STEM pela GUI Dr. Probe (v1.10) e ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Comparação com o py_multislice {#py-multislice}

Os mapas STEM-EDX do ReciPro também foram comparados com os do [py_multislice](https://github.com/HamishGBrown/py_multislice), um programa independente que usa o método multislice com fônons congelados. A figura abaixo mostra os mapas de O-K, Ti-K e Sr-L de SrTiO₃ [001] a 200 kV para uma série de espessuras (3,91–62,48 nm), sem aberrações (à esquerda) e com Cs = 0,2 mm e desfoco de −25,9 nm (à direita). Os mapas do ReciPro foram calculados com o método Por direção da versão 4.945.

![Comparação de simulações STEM-EDX: py_multislice vs ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Para amostras muito finas, as distribuições de intensidade nos mapas normalizados de Ti-K e Sr-L diferem em 1–2 %. Os **totais** diferem em ±10–17 % porque os dois códigos obtêm as seções de choque de ionização de fontes diferentes (Bote–Salvat no ReciPro, tabelas do grupo Allen no py_multislice). Na figura, a razão ReciPro / py_multislice dos totais também cai com a espessura, porque a v4.945 não contava a ionização pelos elétrons espalhados termicamente. Com a **Matriz comum** atual, que a inclui, a razão entre 3,91 e 62,48 nm (sem aberrações) é 1,10–1,09 para O-K, 0,97–0,94 para Ti-K e 1,00–0,99 para Sr-L.

O relatório completo, com as curvas quantitativas e a análise em frequência espacial, está disponível em PDF: [Comparação de simulações STEM-EDX por py_multislice e ReciPro (v4.945, conjunto de dados de ionização v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Veja também

- [Simulador HRTEM/STEM (visão geral)](index.md)
- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Apêndice A3.4 — Cálculo STEM](../appendix/a3-bloch-wave/stem.md)
