# Spot ID v2

**Spot ID v2** detecta, ajusta e indexa os spots de difração numa imagem de difração experimental. O [Spot ID v1](10-spot-id.md) (o antigo TEM ID), por sua vez, recebe a geometria dos spots como entrada numérica.

![Spot ID v2](../assets/cap-pt-auto/FormSpotIDV2.png)

---

## Atalhos de teclado e mouse

Você constrói a lista de spots diretamente sobre a imagem carregada. O painel de imagem usa a [navegação de visualização de imagem](21-shortcuts.md) padrão do ReciPro para deslocamento/zoom; a edição de spots acrescenta as combinações abaixo.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Clique duplo esquerdo na imagem | Adicionar um spot nesse ponto (ajustado ao pico) |
| <kbd>CTRL</kbd> + clique duplo esquerdo | Adicionar um spot e marcá-lo como o feixe direto (000) |
| Clique esquerdo em um spot | Selecionar o spot mais próximo |
| <kbd>CTRL</kbd> + clique direito em um spot | Excluir o spot mais próximo |
| <kbd>CTRL</kbd> + teclas de seta | Deslocar o spot selecionado em um pixel da tela |
| Segurar <kbd>SHIFT</kbd> e clicar com o botão esquerdo em três spots em sequência | Medir o ângulo na imagem: extremo → vértice → extremo (p. ex. ∠6–0–8). Linhas, um arco e o valor são desenhados na imagem, e o valor (∠6–0–8 = 89.73°) aparece na barra de status. <kbd>SHIFT</kbd> + clique esquerdo em outro spot inicia uma nova medição. Para apagar a medição, mantenha <kbd>SHIFT</kbd> pressionada e clique com o botão esquerdo fora dos spots ou pressione <kbd>ESC</kbd>. |
| Arrastar com botão esquerdo / meio (área vazia) | Deslocar a imagem |
| Roda do mouse | Aproximar / afastar o zoom no cursor |
| Arrastar uma caixa com o botão direito | Aproximar o zoom na região selecionada |
| Clique ou clique duplo com o botão direito | Reduzir o zoom (×1/1,2 por clique, duas vezes no clique duplo) |
| Clique duplo no cabeçalho da linha de um spot (tabela) | Aplicar zoom nesse spot (×2) |

Essas combinações também aparecem no menu **Dicas de atalhos** da janela.

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para ver cada janela de relance.

---

## Menu Arquivo

Abra uma imagem de difração. **Salvar** grava a imagem exibida em PNG ou em formato de metarquivo avançado (EMF). **Copiar** envia um bitmap ou um metarquivo avançado (EMF) para a área de transferência. As imagens também podem ser carregadas por arrastar e soltar. Para um arquivo Gatan DM3/DM4 calibrado em nm⁻¹, a radiação é definida como elétrons, e a tensão de aceleração e o tamanho do pixel (nm⁻¹) são lidos do arquivo (nesse caso o comprimento de câmera não é necessário).

**Salvar ▸ Candidate list (CSV)...** exporta os candidatos de orientação encontrados pela indexação e **Copiar ▸ Candidate list (TSV)** coloca a mesma tabela na área de transferência: uma linha por candidato × grão, com o posto, o índice do grão, o nome do cristal, os ângulos de Euler ZXZ (°), os nove elementos da matriz de rotação, o resíduo quadrático médio (nm⁻²), o número de pontos atribuídos e as atribuições ponto → (hkl). O CSV usa sempre o ponto como separador decimal; o TSV pode ser colado diretamente numa planilha.

---

## Óptica

![Óptica](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Fonte incidente

Selecione o tipo de radiação (raios X / elétron / nêutron) e defina a energia ou o comprimento de onda.

### Comprimento da câmera / Tamanho do pixel

O comprimento de câmera (mm) e o tamanho do pixel do detector (mm ou nm⁻¹). Quando um arquivo Gatan DM calibrado em nm⁻¹ é carregado, o tamanho do pixel (nm⁻¹) é lido do cabeçalho do arquivo e o comprimento de câmera não é usado (a caixa **Comprimento da câmera** fica desativada enquanto a unidade for nm⁻¹). Alterar o comprimento de onda, o comprimento de câmera ou a unidade do tamanho do pixel mantém as posições dos spots (em pixels) e recalcula os seus espaçamentos *d* com a nova calibração.

A posição da janela e a calibração (fonte, energia, comprimento de câmera e a unidade e o valor do tamanho do pixel) são mantidas para a próxima inicialização; abrir um arquivo de imagem que contenha uma calibração as substitui. <!-- 261105Cl 監査: NumericBoxPixelSize_ValueChanged (8860d40)、FormMain.cs の保存・復元 (dc42de3) -->

**Mostrar anéis de Debye** (desativado por padrão) desenha os anéis de Debye de todos os cristais selecionados na janela principal — cada cristal com a sua própria cor quando vários estão selecionados —, centrados no spot direto e com a calibração atual (comprimento de onda, comprimento de câmera, tamanho do pixel); os anéis das reflexões proibidas pelas regras de extinção não são desenhados. **Mostrar círculos guia** (ativado por padrão) desenha círculos guia sobre o padrão. <!-- 261106Cl 作者の決定 I10 -->

---

## Informação do spot

![Informação do spot](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Detectar & ajustar spots** localiza candidatos nos mínimos locais negativos do laplaciano da imagem e depois ajusta cada pico.
- **Número**: O número máximo de spots a detectar.
- **Vizinho mais próximo  >** define o limite de distância em pixels para eliminar duplicatas. Na detecção, são rejeitados os candidatos a uma distância menor ou igual ao limite. Após o ajuste, são removidas as duplicatas a uma distância menor que o limite.
- **Intervalo de ajuste (raio)**: O raio (px) da região circular usada para ajustar o pico de cada spot. Os pixels dentro deste círculo são ajustados com uma função pseudo-Voigt.
- **Aplicar a todos**: Define o raio de ajuste de cada spot como o valor atual de **Intervalo de ajuste (raio)**.
- **Excluir / Limpar tudo**: Remover o spot selecionado ou todos os spots detectados.
- **Salvar** / **Copiar**: Salvar a tabela de spots num arquivo CSV ou copiá-la para a área de transferência como texto separado por tabulações. Ambos funcionam mesmo com um único spot. O CSV usa sempre o ponto como separador decimal e pode ser lido de volta com **Arquivo ▸ Carregar** (é preciso carregar uma imagem antes; os spots são adicionados aos já listados). Desde a v.4.955, a primeira linha do CSV começa com `Direct_v2` (`Direct_v2_mixed` se a tabela contiver pontos lidos de um arquivo antigo); versões anteriores do ReciPro não conseguem ler esses arquivos. Arquivos CSV de versões anteriores (primeira linha `Direct,`) ainda podem ser carregados, mas seus A e η mantêm a definição antiga (não são convertidos; reajuste os pontos para comparar intensidades). <!-- 261126Cl 作者の決定 11-26 (CSV の識別子) --> <!-- 261105Cl 監査: GetSpotListText / readCSV (7f65908) -->
- **Reajustar tudo**: Reajustar as posições e intensidades de todos os spots detectados.
- **Símbolos** / **Números**: Mostrar símbolos marcadores / números sobre os spots observados (ambos ativados por padrão).
- **Ajuste global** ajusta um modelo de fundo à imagem com o spot do feixe direto (000) como referência. Em seguida, subtrai o fundo e recalcula as intensidades integradas dos spots. É preciso indicar o spot do feixe direto. As posições e as formas dos spots são mantidas (experimental).
- **Donut**: Aplicar uma subtração de fundo em forma de rosca (experimental); a caixa ao lado define a largura (px) do anel em torno de cada spot cuja média é subtraída como fundo local.
- **Detalhes do spot**: Quando marcado, abre uma janela mostrando informações detalhadas sobre o spot atualmente selecionado.
- **Detalhes da função** (desmarcada ao abrir a janela) mostra a função pseudo-Voigt bidimensional e os parâmetros usados na tabela de spots (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). Para um pico ajustado, A é a integral da função pseudo-Voigt em todo o plano após a subtração do fundo. **Ajuste global** e **Donut** substituem A pela soma das intensidades dos pixels de uma região circular após a subtração do fundo. Na função ajustada, A é a intensidade integrada total e η é a fração da área correspondente à componente lorentziana (0–1). Essa normalização foi introduzida na v.4.955. As versões anteriores usavam outra escala para A e η. <!-- 261126Cl 作者の決定 11-26 (2D 擬 Voigt の正規化) -->

![Details of the spot](../assets/cap-pt-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identificar spots**: Executa o algoritmo de indexação para encontrar o cristal e o eixo de zona que melhor correspondem. Durante a execução, um botão **Parar** ocupa o seu lugar e interrompe a busca. São necessários uma imagem carregada, pelo menos dois spots e pelo menos um cristal selecionado na lista de cristais da janela principal; caso contrário, uma mensagem informa o que falta. Enquanto o Spot ID v2 está aberto, a lista de cristais da janela principal permite seleção múltipla. O cristal selecionado na janela principal é usado com os valores em edição (como no simulador de difração). <!-- 261105Cl 監査: buttonIdentifySpots_Click (494ef52)、FormMain.cs の複数選択 (4020433) -->
- **Erro aceitável**: Tolerância relativa do espaçamento d em % (0.1–10, padrão 2). Para um valor de *p* %, a tolerância angular entre spots é de ½ arcsin(*p*/100) rad (cerca de 0,573° para o valor padrão de 2 %).
- **Ignorar reflexões proibidas** (desativado por padrão; apenas difração de elétrons): Quando marcado, todas as reflexões sistematicamente ausentes, incluindo as proibidas por eixos helicoidais e planos de deslizamento, são excluídas das reflexões candidatas. Quando desmarcado, apenas as ausências devidas à centragem da rede (I, F, A, B, C, R) são excluídas, de modo que as reflexões proibidas por eixos helicoidais/planos de deslizamento, que podem aparecer por difração múltipla, continuam candidatas. Para raios X e nêutrons, todas as reflexões ausentes são sempre excluídas (tratamento cinemático); a caixa aparece então marcada e esmaecida, e volta ao estado anterior quando a fonte volta a ser elétrons. <!-- 261106Cl 作者の決定 I4 -->
- **Grão único / Múltiplos grãos**: Buscar uma única orientação (monocristal) ou várias orientações (uma região policristalina / de múltiplos grãos). Para múltiplos grãos, **Nº máx. de grãos** define o limite superior do número de grãos a buscar.
- **Mostrar eixo de zona** / **Mostrar símbolo** / **Mostrar rótulo**: Sobrepõem o eixo de zona e os símbolos / rótulos de índice dos spots calculados.
- **Refinar espessura & direção (apenas para SAED)** só funciona com a fonte **Elétrons**. Caso contrário, a barra de status avisa e o cálculo não é executado. <!-- 261105Cl 監査: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted (ed018ca) --> O refinamento compara as intensidades observadas dos spots com cálculos dinâmicos pelo método das ondas de Bloch para determinar a espessura da amostra (nm) e a direção do feixe no grão selecionado. **Ondas difratadas** (1–2048, padrão 400) define o número solicitado de feixes. **Faixa de ângulo de busca** (mrad, 1–10, padrão 2) define o raio angular nominal da busca. Não é possível interromper o refinamento. O botão **Parar** só se aplica a **Identificar spots**. A janela fica desativada até o fim do refinamento. O programa testa espessuras de 50–549 nm em passos de 1 nm e direções de incidência em uma região circular de uma grade quadrada centrada na orientação atual do grão (passo = 1/15 da faixa de busca). Escolhe o par que minimiza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² para os spots indexados que correspondem a uma única reflexão calculada (a é o melhor fator de escala). No início, o grão selecionado deve corresponder ao cristal da janela principal. O programa inclina o grão até alinhar a melhor direção ao feixe, preservando a rotação no plano. Se o mesmo cristal ainda estiver selecionado ao final, o programa atualiza a orientação na janela principal e transfere a espessura para o simulador de difração. Alterações na estrutura cristalina ou na opção de absorção durante o cálculo invalidam o resultado. A barra de status mostra a espessura, a inclinação em mrad, o resíduo e, quando a orientação é aplicada à janela principal, o eixo de zona. Se a melhor inclinação atingir ou ultrapassar o ângulo especificado, a barra de status avisa que o valor ótimo pode estar fora da faixa. Clique novamente no botão para centralizar a busca na orientação refinada ou amplie a faixa. <!-- 261105Cl 方位の精密化の実装に合わせて追記 (根拠: FormSpotIDV2.cs: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted) -->
- **Resultados**: As melhores correspondências são exibidas com o nome do cristal, o eixo de zona [uvw] e os índices individuais dos spots (hkl). Selecionar uma única linha de grão também seleciona o seu cristal na janela principal e define essa orientação. O cristal não é trocado enquanto a janela principal tiver edições não registradas na lista, e a orientação só é definida quando o cristal da janela principal é o mesmo que foi identificado. <!-- 261105Cl 監査: bindingSourceGrains_CurrentChanged (I11) -->

---

## Veja também

- [Spot ID v1](10-spot-id.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Janela principal](0-main-window.md)
- [Atalhos de teclado e mouse](21-shortcuts.md)
