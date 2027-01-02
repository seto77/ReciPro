---
title: HRTEM / STEM Simulator
---

# HRTEM / STEM Simulator

O **Simulador HRTEM/STEM** simula imagens de franjas de rede de TEM (HRTEM), imagens STEM e potenciais cristalinos projetados para o cristal e a orientação selecionados. Clique em **Simular** para executar.

![Simulador HRTEM/STEM](../../assets/cap-pt-auto/FormImageSimulator.png)

A janela é dividida em duas metades. O **lado esquerdo** exibe o resultado da simulação e controla sua aparência (painéis de imagem, brilho, cor, barra de escala etc.); o **lado direito** reúne as condições de cálculo (**Propriedades ópticas** e **Configurações de simulação**).

---

## Esta página e as páginas de cada modo

Esta página cobre as operações comuns a todos os modos e os **controles de exibição e ajuste do resultado no lado esquerdo**. Para as configurações que aparecem no **lado direito**, consulte a página de cada modo.

| Modo | Conteúdo | Página |
|------|----------|------|
| **HRTEM** | Imagens de franjas de rede de TEM de alta resolução | [Simulação HRTEM](1-hrtem-simulation.md) |
| **STEM** | Imagens de microscopia eletrônica de transmissão por varredura (BF / ABF / LAADF / HAADF) | [Simulação STEM](2-stem-simulation.md) |
| **Potencial** | Potencial cristalino projetado ($U_g$ / $U'_g$) | [Simulação de potencial](3-potential-simulation.md) |

---

## Atalhos de teclado e mouse

Os resultados são exibidos como um ou mais painéis de imagem, que se deslocam e dão zoom em conjunto.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (grade de imagens em foco) | Copiar a(s) imagem(ns) para a área de transferência como metarquivo |
| Arrastar com o botão esquerdo / arrastar com o botão do meio | Deslocar a imagem (todos os painéis se movem em conjunto) |
| Roda do mouse para cima / para baixo | Aproximar (×2) / afastar (×1/2) na posição do cursor |
| Arrastar uma caixa com o botão direito | Aproximar na região selecionada |
| Clique direito / clique duplo direito | Afastar (×1/1.2; um clique duplo conta como dois) |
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
| Visualizar o potencial projetado | Defina **Modo de imagem** como **Potencial** | [Simulação de potencial](3-potential-simulation.md) |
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

---

## Área da imagem (lado esquerdo)

A metade esquerda da janela mostra a imagem simulada. A barra de status na parte superior informa a posição do cursor (**X:**, **Y:**) e o **Valor:** da imagem (intensidade) sob o cursor, ao lado de uma escala de intensidade **Baixo → Alto** que reflete o mapa de cores e a faixa de brilho atuais.

Quando várias imagens são produzidas (uma imagem em série, ou a magnitude/fase de um potencial), elas são dispostas em grade.

---

## Exibição e ajuste dos resultados (painel esquerdo) {#display-settings}

O painel no canto inferior esquerdo ajusta a aparência do resultado. As configurações valem para todos os modos e têm efeito sem recalcular.

### Ajustar

![Ajustar](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : extremos inferior (preto) e superior (branco) da faixa de intensidade exibida. Use as barras deslizantes para ajustar o contraste.
- **Cor** : escala de cores da imagem — **Gray scale** (tons de cinza) ou **Cold-warm** (do azul ao vermelho).
- **Desfoque gaussiano (FWHM)** : quando marcado, aplica um desfoque gaussiano com a largura a meia altura (pm) indicada à direita, aproximando uma resolução finita (função de espalhamento pontual). As imagens recém-calculadas também são desfocadas. A FWHM é convertida em pixels com a **Resolução** (pm/px) com que cada imagem foi calculada.

### Normalização

![Normalização](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **Por imagem** : quando marcado, normaliza cada imagem separadamente (quando desmarcado, toda a série compartilha uma escala comum).
- **Mín** / **Máx** : fixa o extremo inferior / superior da normalização no valor indicado à direita, em vez do mínimo / máximo da imagem.
- **EDX comum** : exibido apenas enquanto um [mapa EDX](2-stem-simulation.md#stem-edx) é mostrado e a execução produziu mais de um canal. Coloca os canais da mesma grandeza (vacâncias de camada interna ou fótons de raios X) numa mesma faixa de exibição. O extremo inferior da faixa de exibição dos mapas EDX é sempre 0, e o extremo superior segue **Por imagem** / **EDX comum** (**Mín** / **Máx** não se aplicam).
- Este grupo fica oculto no modo Potencial.

### Imagem STEM

![Imagem STEM](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Exibido apenas no modo STEM. Seleciona qual componente de espalhamento da imagem STEM calculada é exibido (**Elástico**, **TDS** ou **Elástico & TDS**, e **EDX** quando a execução também calculou [mapas STEM-EDX](2-stem-simulation.md#stem-edx)). Para detalhes, consulte [Simulação STEM](2-stem-simulation.md#stem-display-target).

### Exibição

![Exibição](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Define os elementos sobrepostos à imagem.

- **Célula** : sobrepõe o contorno da célula unitária projetada no centro da imagem. As arestas paralelas a **a**, **b** e **c** são desenhadas em vermelho, verde e azul.
- **Texto** : sobrepõe o rótulo de cada painel — a espessura `t=` e o desfoco `f=` (nm) em HRTEM / STEM, ou o nome do painel (por exemplo *Ug magnitude*) no modo Potencial. É possível especificar **Tam.** (tamanho da fonte) e **Cor**.
- **Escala** : sobrepõe uma barra de escala. É possível especificar **Compr.** (nm) e **Cor**.

---

## Execução da simulação

![Ações de simulação](../../assets/cap-pt-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simular** : executa o cálculo com o cristal, as condições do microscópio, a espessura, o desfoco e as configurações de exibição atuais.
- **Parar** : interrompe o cálculo em andamento (exibido apenas durante o cálculo).
- **Tempo real** : quando marcado, recalcula imediatamente à medida que o cristal é girado (oculto no modo STEM).
- **Predefinições** : mostra ou oculta a janela [Lista de predefinições](#preset-list).

### Lista de predefinições {#preset-list}

Esta janela guarda instantâneos nomeados das configurações do simulador. A lista é salva com as configurações do ReciPro e persiste após reiniciar. Um instantâneo armazena:

- o modo de imagem, a tensão de aceleração, Cs, Cc, ΔV, o desfoco, β, a abertura da objetiva (tamanho e deslocamento), o modelo de coerência parcial do HRTEM, a espessura, o tamanho e a resolução da imagem e o número de ondas de Bloch
- o modo único/série, as grandezas que uma série varre (espessura / desfoco), o seu **Início / Passo / Núm** e as listas de valores
- para imagens de potencial, as opções de exibição (**Ug** / **U′g**, magnitude e fase ou partes real e imaginária, e quais delas são mostradas)
- para STEM, o ângulo de convergência, os ângulos do detector, o tamanho da fonte, a espessura das fatias, a resolução angular (**Auto** ou um valor), o método de cálculo, **Calcular mapas EDX** e **Séries de linhas (Kα, Lα…)**

Ao carregar predefinições ou arquivos `.rpis` salvos na v.4.957 ou anteriores, a resolução angular do STEM passa para **Auto**; os arquivos da v.4.956 ou anteriores também mantêm o método STEM atual. Confira esses dois ajustes antes de comparar resultados. Os arquivos da v.4.957 ou anteriores também deixam inalteradas as opções de exibição do potencial. As predefinições sem as configurações de modo único/série deixam as atuais inalteradas. Outros campos ausentes recebem os valores iniciais da janela.

- Clicar numa entrada a aplica imediatamente.
- **OK** fecha a janela e mantém as configurações atuais; **Cancelar** (ou <kbd>Esc</kbd>) fecha-a e restaura as configurações que estavam em vigor quando a janela foi aberta.
- **Gerenciar a lista de predefinições** : quando marcado, clicar numa entrada apenas a seleciona (sem aplicá-la) e aparecem a caixa **Nome** e os botões **Adicionar** / **Substituir** / **Renomear** / **Excluir**. **Adicionar** acrescenta as configurações atuais com o nome indicado, **Substituir** sobrescreve a entrada selecionada com as configurações atuais e o nome da caixa **Nome**, e **Renomear** altera apenas o seu nome.

As predefinições de microscópio (ARM300F, 2100F, …) ficam no menu de clique direito de **Condições TEM** (veja [Simulação HRTEM](1-hrtem-simulation.md#tem-conditions)).

---

## Menu Arquivo

![Menu Arquivo](../../assets/cap-pt-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Salvar imagem** : salva **Como imagem (formato PNG)...**, **Como imagem (formato TIFF)...** ou **Como metarquivo (EMF/SVG/PDF)...**. **Salvar individualmente no modo de imagem em série** (ativado por padrão) grava cada painel em seu próprio arquivo, em vez de uma única imagem em mosaico.
    - PNG e o metarquivo (EMF, SVG ou PDF, conforme o tipo de arquivo escolhido na caixa de diálogo de salvamento) salvam o que é exibido (faixa de exibição e escala de cores).
    - O TIFF sempre grava um arquivo de ponto flutuante por painel. Os valores de pixel refletem a **Normalização** (somente HRTEM e STEM) e o **Desfoque gaussiano (FWHM)** (exceto nas imagens de fase), mas não a faixa de exibição de **Ajustar**; com os valores padrão (**Mín** 0, **Máx** 1, **Por imagem**), a escala de cada imagem é ajustada para 0–1, exceto nos mapas EDX. Para exportar os valores originais do cálculo, desative **Mín**, **Máx** e **Desfoque gaussiano (FWHM)**.
    - A etiqueta TIFF *ImageDescription* indica o que representam os valores dos pixels (grandeza, se foram escalados para exibição, desfoque), além da espessura, do desfoco e do tamanho do pixel. Ela também registra as condições do cálculo e a versão do ReciPro. Os arquivos PNG trazem o mesmo texto em *Description*. As funções de macro `STEM.RunInfo()` e `HRTEM.RunInfo()` retornam essas condições como texto.
- **Copiar imagem** : copia para a área de transferência **como imagem** ou **como metarquivo (EMF)**.
- **Sobrepor símbolos** (ativado por padrão) : Sobrepõe a célula unitária, os rótulos e a barra de escala nos arquivos PNG, EMF, SVG e PDF e nas imagens da área de transferência. O TIFF mantém os valores sem sobreposições.
- **Carregar parâmetros TEM...** / **Salvar parâmetros TEM...** : leem ou gravam os mesmos itens de uma [predefinição](#preset-list) num arquivo XML (`*.rpis`), de modo que as condições podem ser guardadas ou compartilhadas entre computadores. Os itens desconhecidos são ignorados. Carregar não recalcula a imagem.

## Menu Ajuda

![Menu Ajuda](../../assets/cap-pt-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Conceito básico da simulação HRTEM** : abre a explicação da formação da imagem HRTEM ([Apêndice A3.2](../appendix/a3-bloch-wave/hrtem.md)).

A síntese da imagem HRTEM usa automaticamente a biblioteca nativa (C++/Eigen) quando ela está disponível. Para deixar de usá-la, ative **Opções ▸ Desativar biblioteca Crystallography.Native (requer reinício)** na [janela principal](../0-main-window.md).

---

## Veja também

- [Simulação HRTEM](1-hrtem-simulation.md)
- [Simulação STEM](2-stem-simulation.md)
- [Simulação de potencial](3-potential-simulation.md)
- [Difração dinâmica (ondas de Bloch)](../appendix/a3-bloch-wave/index.md)
- [Simulador de difração](../7-diffraction-simulator/index.md)
- [Trajetórias eletrônicas](../8-electron-trajectory.md)
