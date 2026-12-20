---
title: HRTEM / STEM Simulator
---

# HRTEM / STEM Simulator

O **Simulador HRTEM/STEM** simula imagens de franjas de rede de TEM (HRTEM), imagens STEM e potenciais cristalinos projetados para o cristal e a orientação selecionados. Clique em **Simular** para executar.

![Simulador HRTEM/STEM](../../assets/cap-pt-auto/FormImageSimulator.png)

A janela é dividida em duas metades. O **lado esquerdo** exibe o resultado da simulação e controla sua aparência (painéis de imagem, brilho, cor, barra de escala etc.); o **lado direito** reúne as condições de cálculo (**Propriedades ópticas** e **Configurações de simulação**).

---

## Esta página e as páginas de cada modo

- **Esta página (visão geral)**: as operações comuns a todos os modos, junto com os **controles de exibição e ajuste do resultado no lado esquerdo**.
- **Páginas de cada modo**: todas as configurações que aparecem no **lado direito** naquele modo, descritas de modo que cada página seja autossuficiente (por isso algumas configurações aparecem em mais de uma página).

| Modo | Conteúdo | Página |
|------|----------|------|
| **HRTEM** | Imagens de franjas de rede de TEM de alta resolução | [Simulação HRTEM](1-hrtem-simulation.md) |
| **STEM** | Imagens de microscopia eletrônica de transmissão por varredura (BF / ABF / LAADF / HAADF) | [Simulação STEM](2-stem-simulation.md) |
| **Potential** | Potencial cristalino projetado ($U_g$ / $U'_g$) | [Simulação de potencial](3-potential-simulation.md) |

---

## Atalhos de teclado e mouse

Os resultados são exibidos como um ou mais painéis de imagem. Eles usam a [navegação de visualização de imagem](../21-shortcuts.md) padrão do ReciPro, e todos os painéis se deslocam e dão zoom em conjunto.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (grade de imagens em foco) | Copiar a(s) imagem(ns) para a área de transferência como metarquivo |
| Arrastar com o botão esquerdo / arrastar com o botão do meio | Deslocar a imagem (todos os painéis se movem em conjunto) |
| Roda do mouse para cima / para baixo | Aproximar (×2) / afastar (×1/2) na posição do cursor |
| Arrastar uma caixa com o botão direito | Aproximar na região selecionada |
| Clique direito / clique duplo direito | Afastar (×1/1.2) |
| <kbd>CTRL</kbd> + arrastar uma caixa com o botão direito | Selecionar uma área retangular |
| Clique duplo esquerdo em um painel | Maximizar esse painel / restaurar a grade (layouts com vários painéis) |
| Mover o mouse (sem botão) | Ler a posição (pm) e o valor do pixel na posição do cursor |

Essas combinações também aparecem no menu **Dicas de atalhos** da janela.

→ Consulte **[21. Atalhos de teclado e mouse](../21-shortcuts.md)** para uma visão geral de cada janela.

---

## Rotas rápidas por objetivo

| Objetivo | Ponto de partida | Referência |
|------|------------|-----------|
| Calcular uma imagem HRTEM | Defina **Modo de imagem** como **HRTEM** e ajuste a tensão de aceleração e o desfoco em **Condições TEM** | [Simulação HRTEM](1-hrtem-simulation.md), [Formação da imagem HRTEM](../appendix/a3-bloch-wave/hrtem.md) |
| Calcular uma imagem STEM | Defina **Modo de imagem** como **STEM** e ajuste o ângulo de convergência e o detector em **Opções STEM** | [Simulação STEM](2-stem-simulation.md), [Cálculo STEM](../appendix/a3-bloch-wave/stem.md) |
| Visualizar o potencial projetado | Defina **Modo de imagem** como **Potential** | [Simulação de potencial](3-potential-simulation.md) |
| Gerar uma série de espessura / desfoco | No HRTEM, configure **Modo único/série** e as condições de imagem | [Simulação HRTEM](1-hrtem-simulation.md) |
| Usar HAADF-STEM com TDS | Defina fatores de temperatura atômica diferentes de zero e mova o detector STEM para LAADF / HAADF | [Cálculo STEM](../appendix/a3-bloch-wave/stem.md) |

---

## Fluxo de trabalho básico

1. Selecione o cristal e a orientação na janela principal e, em seguida, abra esta janela.
2. Escolha HRTEM, STEM ou Potential em **Modo de imagem**.
3. Ajuste a tensão de aceleração, o desfoco, as aberrações, a abertura, o ângulo de convergência STEM etc. em **Propriedades ópticas** (consulte as páginas de cada modo).
4. Ajuste a espessura, o tamanho da imagem, a resolução, o número de ondas de Bloch, o modelo de coerência parcial etc. em **Configurações de simulação** (consulte as páginas de cada modo).
5. Clique em **Simular** e, se necessário, ajuste a aparência com **Ajustar**, **Normalização** e **Exibição** no lado esquerdo.

---

## Seleção do modo de imagem

![Modo de imagem](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

O **Modo de imagem** no canto superior direito seleciona o tipo de cálculo. Os painéis à direita (**Propriedades ópticas** e **Configurações de simulação**) mudam de acordo com o modo escolhido.<div style="clear: both;"></div>

- **HRTEM** — imagens de franjas de rede de TEM de alta resolução → [Simulação HRTEM](1-hrtem-simulation.md)
- **STEM** — imagens de microscopia eletrônica de transmissão por varredura → [Simulação STEM](2-stem-simulation.md)
- **Potential** — potencial cristalino projetado → [Simulação de potencial](3-potential-simulation.md)

---

## Área da imagem (lado esquerdo)

A metade esquerda da janela mostra a imagem simulada. A barra de status na parte superior informa a posição do cursor (**X:**, **Y:**) e o **Valor:** da imagem (intensidade) sob o cursor, ao lado de uma escala de intensidade **Baixo → Alto** que reflete o mapa de cores e a faixa de brilho atuais.

Quando várias imagens são produzidas (uma imagem em série, ou a magnitude/fase de um potencial), elas são dispostas em grade, e todos os painéis dão zoom e se deslocam em conjunto.

---

## Exibição e ajuste dos resultados (painel esquerdo) {#display-settings}

O painel no canto inferior esquerdo ajusta a aparência do resultado — brilho, cor, normalização e sobreposições. Essas opções valem para todos os modos e têm efeito sem recalcular.

### Ajustar

![Ajustar](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : extremos inferior (preto) e superior (branco) da faixa de intensidade exibida. Use as barras deslizantes para ajustar o contraste.
- **Cor** : escala de cores da imagem — **Gray scale** (tons de cinza) ou **Cold-warm** (do azul ao vermelho).
- **Desfoque gaussiano (FWHM)** : quando marcado, aplica um desfoque gaussiano com a largura a meia altura (pm) indicada à direita, aproximando uma resolução finita (função de espalhamento pontual). Enquanto estiver marcado, as imagens recém-calculadas também são desfocadas. A FWHM é convertida em pixels com a **Resolução** (pm/px) com que cada imagem foi calculada. <!-- 261105Cl 監査: FormImageSimulator.cs:ApplyGaussianBlur -->

### Normalização

![Normalização](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **Por imagem** : quando marcado, normaliza cada imagem separadamente (quando desmarcado, toda a série compartilha uma escala comum).
- **Min** / **Max** : fixa o extremo inferior / superior da normalização no valor indicado à direita, em vez do mínimo / máximo da imagem.
- **EDX comum** : exibido apenas enquanto um [mapa EDX](2-stem-simulation.md#stem-edx) é mostrado e a execução produziu mais de um canal; coloca todos os canais da mesma grandeza numa mesma faixa de exibição. Os mapas EDX nunca são reescalados por **Min** / **Max**: o seu extremo inferior é fixo em 0 e apenas o extremo superior segue **Por imagem** / **EDX comum**.
- Este grupo fica oculto no modo Potencial.

### Imagem STEM

![Imagem STEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Exibido apenas no modo STEM. Seleciona qual componente de espalhamento da imagem STEM calculada é exibido (**Elástico**, **TDS** ou **Elástico & TDS**). Se a mesma execução também calculou [mapas STEM-EDX](2-stem-simulation.md#stem-edx), **EDX** fica disponível como quarta opção. Por ser específico do STEM, também é descrito na página [Simulação STEM](2-stem-simulation.md).

### Exibição

![Exibição](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Define os elementos sobrepostos à imagem.

- **Célula** : sobrepõe o contorno da célula unitária projetada, para relacionar o contraste da imagem com a rede cristalina. As arestas paralelas a **a**, **b** e **c** são desenhadas em vermelho, verde e azul, centradas no centro da imagem.
- **Texto** : sobrepõe o rótulo de cada painel — a espessura `t=` e o desfoco `f=` (nm) em HRTEM / STEM, ou o nome do painel (por exemplo *Ug magnitude*) no modo Potencial. É possível especificar **Tam.** (tamanho da fonte) e **Cor**.
- **Escala** : sobrepõe uma barra de escala. É possível especificar **Compr.** (nm) e **Cor**.

---

## Execução da simulação

![Ações de simulação](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simular** : executa o cálculo com o cristal, as condições do microscópio, a espessura, o desfoco e as configurações de exibição atuais.
- **Parar** : interrompe o cálculo em andamento (exibido apenas durante o cálculo).
- **Tempo real** : quando marcado, recalcula imediatamente à medida que o cristal é girado (oculto no modo STEM).
- **Predefinições** : mostra/oculta a janela de predefinições, que armazena e recupera condições de imagem TEM (veja [Lista de predefinições](#preset-list) abaixo).

### Lista de predefinições {#preset-list}

A janela **Lista de predefinições** guarda instantâneos nomeados das configurações do simulador. Um instantâneo armazena o modo de imagem, a tensão de aceleração, Cs, Cc, ΔV, o desfoco, β, a abertura da objetiva (tamanho e deslocamento), o modelo de coerência parcial do HRTEM, a espessura, o modo único/série, quais grandezas uma série varre (espessura / desfoco) com o seu **Início / Passo / Núm**, as listas de espessura / desfoco em série, o tamanho e a resolução da imagem, o número de feixes difratados e as configurações STEM (método de cálculo, camadas HOLZ, limite de espalhamento elástico, ângulo de convergência, ângulos do detector, tamanho da fonte, espessura das fatias, resolução angular, **Calcular mapas EDX** e **Séries de linhas (Kα, Lα…)**). A lista é salva com as configurações do ReciPro e persiste após reiniciar. As predefinições salvas por versões anteriores não guardam as configurações de modo único/série; aplicá-las deixa essas configurações inalteradas. <!-- 261105Cl 監査: FormPresets.cs ImageSimulatorSetting (SerialImageMode ほか) -->

As predefinições nomeadas e os arquivos `.rpis` da v.4.956 ou anteriores mantêm o método STEM e as camadas HOLZ atuais. O ReciPro eleva o limite manual do ângulo de espalhamento elástico se ele for menor que o semiângulo de convergência carregado. Confira os três ajustes antes de comparar resultados. Outros campos ausentes do arquivo recebem os valores iniciais da janela.

- Clicar numa entrada a aplica imediatamente.
- **OK** fecha a janela e mantém as configurações atuais; **Cancelar** (ou <kbd>Esc</kbd>) fecha-a e restaura as configurações que estavam em vigor quando a janela foi aberta.
- **Gerenciar a lista de predefinições** : quando marcado, clicar numa entrada apenas a seleciona (sem aplicá-la) e aparecem a caixa **Nome** e os botões **Adicionar** / **Substituir** / **Renomear** / **Excluir**. **Adicionar** acrescenta as configurações atuais com o nome indicado, **Substituir** sobrescreve no próprio lugar a entrada selecionada com as configurações atuais e o nome da caixa **Nome**, e **Renomear** altera apenas o seu nome.

As predefinições de microscópio (ARM300F, 2100F, …) não estão nesta lista; elas ficam no menu de clique direito de **Condições TEM** (veja [Simulação HRTEM](1-hrtem-simulation.md#tem-conditions)).

---

## Menu Arquivo

![Menu Arquivo](../../assets/cap-pt-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Salvar imagem** : salva **Como imagem (formato PNG)...**, **Como imagem (formato TIFF)...** ou **Como metarquivo (EMF/SVG/PDF)...**. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> PNG e o metarquivo (EMF, SVG ou PDF, conforme o tipo de arquivo escolhido na caixa de diálogo de salvamento) salvam o que é exibido (faixa de exibição e escala de cores); **Salvar individualmente no modo de imagem em série** (ativado por padrão) grava cada painel em seu próprio arquivo, em vez de uma única imagem em mosaico. O TIFF sempre grava um arquivo de ponto flutuante por painel, sem sobreposições. Ele armazena os valores de pixel após a **Normalização** (e após o **Desfoque gaussiano (FWHM)**, se aplicado), e não a faixa de exibição de **Ajustar**. Com os valores padrão (**Min** 0, **Max** 1, **Por imagem**), a escala de cada imagem é ajustada para 0–1, exceto nos mapas EDX. Para exportar os valores originais do cálculo, desative **Min**, **Max** e **Desfoque gaussiano (FWHM)**. Quando ativado, o desfoque também se aplica aos mapas EDX. A etiqueta TIFF *ImageDescription* indica em inglês o que representam os valores dos pixels (grandeza, se foram escalados para exibição, desfoque), além da espessura, do desfoco e do tamanho do pixel. Nas imagens STEM e HRTEM, ela também registra as condições do cálculo (cristal, número de feixes, óptica, modelos, configurações diferentes do padrão) e a versão do ReciPro; as funções de macro `STEM.RunInfo()` e `HRTEM.RunInfo()` retornam essas condições como texto.
- **Copiar imagem** : copia para a área de transferência **como imagem** ou **como metarquivo (EMF)**.
- **Sobrepor símbolos** (ativado por padrão) — Sobrepõe a célula unitária, os rótulos e a barra de escala nos arquivos PNG, EMF, SVG e PDF e nas imagens da área de transferência (bitmap ou EMF). O TIFF mantém os valores sem sobreposições. SVG e PDF só podem ser salvos em arquivos.
- **Carregar parâmetros TEM...** / **Salvar parâmetros TEM...** : leem ou gravam as configurações do simulador num arquivo XML (`*.rpis`). O arquivo contém os mesmos itens de uma [predefinição](#preset-list) — modo de imagem, tensão de aceleração, aberrações, desfoco, abertura da objetiva, espessura e as configurações de modo único/série, tamanho e resolução da imagem, configurações STEM etc. —, de modo que as condições podem ser guardadas ou compartilhadas entre computadores. Os itens desconhecidos são ignorados; um arquivo que não pode ser lido é informado com uma mensagem. Carregar não recalcula a imagem. <!-- 261106Cl 作者の決定 E7: FormPresets.cs ImageSimulatorSetting.SaveXml/LoadXml -->

## Menu Ajuda

![Menu Ajuda](../../assets/cap-pt-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Conceito básico da simulação HRTEM** : abre a explicação da formação da imagem HRTEM ([Apêndice A3.2](../appendix/a3-bloch-wave/hrtem.md)).

<!-- 261106Cl 作者の決定 E12: 計算ライブラリの切替を廃止 (旧: Biblioteca de cálculo の項目) -->
A biblioteca de cálculo já não é escolhida nesta janela: a síntese da imagem HRTEM usa automaticamente a biblioteca nativa (C++/Eigen) quando ela está disponível. Para deixar de usá-la, ative **Opções ▸ Desativar biblioteca Crystallography.Native (requer reinício)** na [janela principal](../0-main-window.md).

---

## Veja também

- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação STEM](2-stem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Difração dinâmica (ondas de Bloch)](../appendix/a3-bloch-wave/index.md)
- [Simulador de difração](../7-diffraction-simulator/index.md)
- [Trajetórias eletrônicas](../8-electron-trajectory.md)
