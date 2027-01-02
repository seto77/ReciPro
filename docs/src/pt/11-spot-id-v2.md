# Spot ID v2

**Spot ID v2** detecta, ajusta e indexa os spots de difração numa imagem de difração experimental. Para buscar eixos de zona a partir de distâncias e ângulos entre spots inseridos como números, use o [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-pt-auto/FormSpotIDV2.png)

---

## Atalhos de teclado e mouse

O deslocamento e o zoom usam a [navegação de visualização de imagem](21-shortcuts.md#image) padrão do ReciPro. As operações abaixo são acrescentadas a ela; elas também aparecem no menu **Dicas de atalhos** da janela.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Clique duplo esquerdo na imagem | Adicionar um spot nesse ponto (ajustado ao pico) |
| <kbd>CTRL</kbd> + clique duplo esquerdo | Adicionar um spot e marcá-lo como o feixe direto (000) |
| Clique esquerdo em um spot | Selecionar o spot mais próximo |
| <kbd>CTRL</kbd> + clique direito em um spot | Excluir o spot mais próximo |
| <kbd>CTRL</kbd> + teclas de seta | Deslocar o spot selecionado em um pixel da tela |
| Segurar <kbd>SHIFT</kbd> e clicar com o botão esquerdo em três spots em sequência | Medir o ângulo na imagem: extremo → vértice → extremo (p. ex. ∠6–0–8 = 89.73°). O valor aparece na imagem e na barra de status. Para apagar a medição, mantenha <kbd>SHIFT</kbd> pressionada e clique com o botão esquerdo fora dos spots ou pressione <kbd>ESC</kbd>. |
| Clique duplo no número de um spot na tabela | Aplicar zoom nesse spot (×2) |

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para ver cada janela de relance.

---

## Menu Arquivo

Abre uma imagem de difração (também é possível arrastar e soltar). As imagens TIFF podem ser sem compressão ou com compressão LZW, Deflate (zip) ou PackBits. Para um arquivo Gatan DM3/DM4 calibrado em nm⁻¹, a radiação é definida como elétrons, e a tensão de aceleração e o tamanho do pixel (nm⁻¹) são lidos do arquivo.

**Salvar** grava a imagem exibida em PNG ou em formato de metarquivo avançado (EMF); **Copiar** a envia para a área de transferência como bitmap ou metarquivo avançado (EMF).

**Salvar ▸ Lista de candidatos (CSV)...** exporta os candidatos de orientação encontrados pela indexação e **Copiar ▸ Lista de candidatos (TSV)** coloca a mesma tabela na área de transferência: uma linha por candidato × grão, com o posto, o índice do grão, o nome do cristal, os ângulos de Euler ZXZ (°), os nove elementos da matriz de rotação, o resíduo quadrático médio (nm⁻²), o número de pontos atribuídos e as atribuições ponto → (hkl). O CSV usa sempre o ponto como separador decimal.

---

## Óptica

![Óptica](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Fonte incidente

Selecione o tipo de radiação (raios X / elétron / nêutron) e defina a energia ou o comprimento de onda.

### Comprimento da câmera / Tamanho do pixel

O comprimento de câmera (mm) e o tamanho do pixel do detector (mm ou nm⁻¹). Com a unidade nm⁻¹, o comprimento de câmera não é usado e a sua caixa fica desativada. Alterar o comprimento de onda, o comprimento de câmera ou o tamanho do pixel mantém as posições dos spots (em pixels) e recalcula os seus espaçamentos *d*.

A posição da janela e a calibração (fonte, energia, comprimento de câmera e a unidade e o valor do tamanho do pixel) são mantidas para a próxima inicialização; abrir um arquivo de imagem que contenha uma calibração as substitui.

**Mostrar anéis de Debye** (desativado por padrão) desenha os anéis de Debye dos cristais selecionados na janela principal (vários cristais em cores diferentes), centrados no spot direto e com a calibração atual; os anéis das reflexões proibidas pelas regras de extinção não são desenhados. **Mostrar círculos guia** (ativado por padrão) desenha círculos guia sobre o padrão.

---

## Informação do spot

![Informação do spot](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Detectar & ajustar spots** localiza candidatos nos mínimos locais negativos do laplaciano da imagem e depois ajusta cada pico.
- **Número**: O número máximo de spots a detectar.
- **Vizinho mais próximo  >**: Os spots a uma distância menor que esta (px) são rejeitados como duplicatas.
- **Intervalo de ajuste (raio)**: O raio (px) da região circular usada para ajustar o pico de cada spot. Os pixels dentro deste círculo são ajustados com uma função pseudo-Voigt.
- **Aplicar a todos**: Define o raio de ajuste de cada spot como o valor atual de **Intervalo de ajuste (raio)**.
- **Excluir / Limpar tudo**: Remover o spot selecionado ou todos os spots detectados.
- **Salvar** / **Copiar**: Salvar a tabela de spots num arquivo CSV (sempre com o ponto como separador decimal) ou copiá-la para a área de transferência como texto separado por tabulações. Para ler um CSV de volta, carregue antes uma imagem e use **Arquivo ▸ Carregar**; os spots são adicionados aos já listados. A primeira linha do CSV começa com `Direct_v2` (`Direct_v2_mixed` se a tabela contiver spots lidos de um arquivo antigo). Os arquivos CSV anteriores à v.4.955 (primeira linha `Direct,`) ainda podem ser carregados, mas seus A e η mantêm a definição antiga; reajuste os spots para comparar intensidades.
- **Reajustar tudo**: Reajustar as posições e intensidades de todos os spots detectados.
- **Símbolos** / **Números**: Mostrar símbolos marcadores / números sobre os spots observados (ambos ativados por padrão).
- **Ajuste global**: Ajustar o fundo de toda a imagem, subtraí-lo e recalcular as intensidades integradas dos spots. É preciso indicar o spot do feixe direto (000). As posições e as formas dos spots são mantidas (experimental).
- **Donut**: Subtrair como fundo local a média de um anel em torno de cada spot e recalcular as intensidades integradas (experimental); a caixa ao lado define a largura (px) do anel.
- **Detalhes do spot**: Abre uma janela com os detalhes do spot atualmente selecionado.
- **Detalhes da função** (desmarcada ao abrir a janela) mostra uma figura da função pseudo-Voigt bidimensional e os parâmetros usados na tabela de spots (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). A é a integral da função pseudo-Voigt em todo o plano após a subtração do fundo; **Ajuste global** e **Donut** a substituem pela soma das intensidades dos pixels da região circular após a subtração do fundo. η é a fração da componente lorentziana na intensidade integrada (0–1).

![Detalhes do spot](../assets/cap-pt-auto/FormSpotIDv2Details.png)

---

## Indexação

![Indexação](../assets/cap-pt-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identificar spots**: Encontrar o cristal e o eixo de zona que melhor correspondem. Durante a busca, um botão **Parar** ocupa o seu lugar. São necessários uma imagem carregada, pelo menos dois spots e pelo menos um cristal selecionado na lista de cristais da janela principal (a seleção múltipla fica habilitada enquanto o Spot ID v2 está aberto). O cristal selecionado na janela principal é usado com os valores em edição.
- **Erro aceitável**: Tolerância relativa do espaçamento d em % (0.1–10, padrão 2). Para um valor de *p* %, a tolerância angular entre spots é de ½ arcsin(*p*/100) rad (cerca de 0,573° para o valor padrão de 2 %).
- **Ignorar reflexões proibidas** (desativado por padrão; apenas difração de elétrons): Quando marcado, todas as reflexões proibidas pela centragem da rede, por eixos helicoidais e por planos de deslizamento são excluídas das candidatas. Quando desmarcado, apenas as ausências devidas à centragem da rede (I, F, A, B, C, R) são excluídas, de modo que as reflexões proibidas por eixos helicoidais/planos de deslizamento, que podem aparecer por difração múltipla, continuam candidatas. Para raios X e nêutrons, todas as reflexões ausentes são sempre excluídas, e a caixa não pode ser alterada.
- **Grão único / Múltiplos grãos**: Buscar uma única orientação (monocristal) ou várias orientações (uma região policristalina / de múltiplos grãos). Para múltiplos grãos, **Nº máx. de grãos** define o limite superior do número de grãos a buscar.
- **Mostrar eixo de zona** / **Mostrar símbolo** / **Mostrar rótulo**: Sobrepõem o eixo de zona e os símbolos / rótulos de índice dos spots calculados.
- **Refinar espessura & direção (apenas para SAED)**: Refina a espessura da amostra (nm) e a direção do feixe no grão selecionado, comparando as intensidades observadas dos spots com cálculos dinâmicos pelo método das ondas de Bloch. Requer a fonte **Elétrons**, e o grão selecionado deve corresponder ao cristal da janela principal. Não é possível interrompê-lo, e a janela fica desativada até o fim.
    - **Ondas difratadas** (1–2048, padrão 400): o número solicitado de feixes.
    - **Faixa de ângulo de busca** (mrad, 1–10, padrão 2): o raio angular nominal da busca em torno da orientação atual. O passo é 1/15 deste valor.
    - São testadas espessuras de 50–549 nm em passos de 1 nm. Adota-se o par que minimiza Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a: melhor fator de escala) para os spots que correspondem a uma única reflexão calculada.
    - O grão é inclinado até a melhor direção do feixe, preservando a rotação no plano. Se o mesmo cristal ainda estiver selecionado ao final, sua orientação é atualizada na janela principal e a espessura é transferida para o simulador de difração. Alterar a estrutura cristalina ou as opções de fatores de espalhamento e de absorção durante o cálculo invalida o resultado.
    - A barra de status mostra a espessura, a inclinação em mrad, o resíduo e, quando a orientação é aplicada à janela principal, o eixo de zona. Ela também avisa quando a melhor inclinação atinge ou ultrapassa o ângulo especificado, pois o valor ótimo pode estar fora da faixa: execute o refinamento novamente (centrado na orientação refinada) ou amplie a faixa.
- **Resultados**: As melhores correspondências são exibidas com o nome do cristal, o eixo de zona [uvw] e os índices individuais dos spots (hkl). Selecionar uma única linha de grão também define o seu cristal e a sua orientação na janela principal. Enquanto a janela principal tiver edições não registradas na lista, o cristal não é trocado, e a orientação só é definida quando o cristal dela é o mesmo que foi identificado. Se todos os spots pertencerem a uma mesma zona, a orientação girada em 180° em torno do eixo de zona (índices de sinal oposto) corresponde igualmente bem; ambas são listadas, a menos que sejam equivalentes por simetria.

---

## Veja também

- [Spot ID v1](10-spot-id.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Janela principal](0-main-window.md)
- [Atalhos de teclado e mouse](21-shortcuts.md)
