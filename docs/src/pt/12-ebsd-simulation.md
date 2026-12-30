# Simulação EBSD

O **Simulador EBSD** simula os padrões de difração de elétrons retroespalhados (EBSD) — padrões de Kikuchi — obtidos em um microscópio eletrônico de varredura (MEV), usando cálculos da teoria dinâmica. Ele calcula a distribuição angular/de energia/de profundidade dos elétrons retroespalhados (BSE) por meio de uma simulação de Monte Carlo, constrói um **master pattern** dinâmico (de ondas de Bloch) do cristal e o projeta sobre o detector para a orientação atual do cristal. Também é possível carregar uma imagem EBSD experimental e **indexá-la**: a orientação que melhor a explica é procurada automaticamente ([Imagem experimental](#imagem-experimental)).

![Simulador EBSD](../assets/cap-pt-auto/FormEBSD.png)

A janela possui três colunas.

- **Esquerda** : condições da simulação. As abas selecionam **Geometria** (geometria da amostra/detector e uma vista 3D), **Distribuição BSE** (distribuições dos elétrons retroespalhados) e **Sobreposições** (linhas de Kikuchi e outras anotações).
- **Centro** : o padrão EBSD (de Kikuchi) para a orientação atual do cristal. Abaixo dele, as abas selecionam **Imagem simulada** e **Imagem experimental**.
- **Direita** : o master pattern independente da orientação, nas abas **2D** e **3D**.

A barra de status na parte inferior mostra o andamento do cálculo em execução e um resumo do seu resultado. Se a janela for estreita, uma mensagem longa é cortada na borda direita; passe o mouse sobre ela para ver a mensagem completa.

---

## Menu Arquivo

| Item | Ação |
|------|--------|
| **Carregar imagem experimental...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Abre um arquivo TIFF, PNG, BMP ou JPEG como imagem experimental de EBSD. Também é possível soltar o arquivo na janela (veja [Imagem experimental](#imagem-experimental)). |
| **Carregar master pattern...** / **Salvar master pattern...** | Equivalem a **Carregar** e **Salvar** abaixo do master pattern (veja [Master pattern](#master-pattern)). |
| **Salvar vídeo do master pattern...** | Equivale a **Salvar vídeo** na aba **3D** do master pattern. |
| **Salvar padrão EBSD...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copiar padrão EBSD** | Equivalem a **Salvar** e **Copiar** acima do padrão de EBSD. |
| **Fechar** | Fecha a janela. |

---

## Atalhos de teclado e mouse

A vista central do padrão EBSD (de Kikuchi) e as vistas do master pattern do lado direito respondem a diferentes ações do mouse.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Arrastar com o botão esquerdo o padrão perto do centro | Inclinar o cristal |
| Arrastar com o botão esquerdo a área externa do padrão | Girar o cristal |
| Roda do mouse para cima / baixo no padrão | Ampliar (×2) / reduzir (×1/2) o zoom no cursor |
| Clique direito / arrastar uma caixa com o botão direito no padrão | Reduzir o zoom (×1/1.2) / ampliar a caixa |
| Clique duplo no padrão | Selecionar a subcélula do detector sob o cursor e mostrar suas estatísticas (enquanto a seleção **Zone axis** estiver ativada: adicionar um eixo de zona; veja [Seleção de eixos de zona](#zone-axis-picking)) |
| Soltar um arquivo de imagem na janela ou usar <kbd>CTRL</kbd>+<kbd>O</kbd> | Carregar a imagem experimental de EBSD |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salvar o padrão de EBSD (equivale a **Salvar** acima do padrão) |
| Arrastar com o botão esquerdo uma vista 3D (geometria / esfera master) | Rotacionar |
| Arrastar com o botão direito, ou roda do mouse, em uma vista 3D | Zoom |
| <kbd>CTRL</kbd> + Clique duplo direito em uma vista 3D | Alternar ortográfica / perspectiva |
| Arrastar / roda do mouse no master pattern 2D | Deslocar / aplicar zoom à imagem |

Essas combinações também aparecem no menu **Dicas de atalhos** da janela.

As vistas 3D usam a [navegação de vista](21-shortcuts.md) padrão do ReciPro (deslocamento desativado).

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Fluxo de trabalho

Pressionar **Criar master pattern** executa as seguintes etapas em ordem.

1. **Simulação de BSE por Monte Carlo**. Com base na composição e na densidade do cristal, na tensão de aceleração e na inclinação da amostra, o programa acompanha 5 milhões de elétrons incidentes na amostra. Usa seções de choque de Mott/NIST para o espalhamento elástico e um modelo de resposta dielétrica para o inelástico. Obtém assim a distribuição conjunta de *profundidade da fonte de retroespalhamento × direção de saída × energia de saída* dos elétrons retroespalhados. Se nenhuma condição que afete o transporte de elétrons mudou desde o último cálculo, o resultado anterior é reutilizado.
2. **Seleção automática das faixas**. Essa distribuição determina as faixas de energia e profundidade do cálculo dinâmico. O limite superior de energia é a energia incidente. Para obter o limite inferior, subtrai-se da energia incidente o valor aproximado do 95º percentil da perda de energia. A profundidade é a espessura usada no master pattern, ou seja, o comprimento do trajeto na direção de saída (profundidade da fonte ÷ cos χ, em que χ é o ângulo entre a direção de saída e a normal à superfície da amostra). A faixa vai até o percentil 99,9 desse comprimento para os elétrons que chegam ao detector, arredondado para cima com dois algarismos significativos. Ela é dividida em 40 passos desiguais, menores perto da superfície.
3. **Construção do master pattern**. Para cada energia e profundidade, o método das ondas de Bloch calcula a intensidade de difração dos elétrons retroespalhados em cada direção. O resultado é armazenado em uma grade de áreas iguais (Roşca–Lambert).
4. **Projeção no detector com ponderação**. Para a orientação atual do cristal, o programa consulta no master pattern a intensidade na direção correspondente a cada pixel do detector, para cada energia e profundidade. Com a ponderação por BSE ativada, as contribuições são combinadas segundo a distribuição de direção de saída, energia e profundidade da fonte para formar o padrão de Kikuchi.

Com **Faixas de energia e profundidade automáticas (MC)** marcada (padrão), as etapas 1–2 definem as faixas e os campos ficam somente para leitura. Desmarque a opção para informar as faixas manualmente. Nesse caso, a simulação de Monte Carlo não altera os campos e as faixas são salvas e restauradas na próxima inicialização. <!-- 261106Cl 作者の決定 C11 --> O ReciPro recusa o cálculo se o limite inferior de uma faixa for maior ou igual ao superior, se a energia exceder a dos elétrons incidentes (verificação feita antes da simulação de Monte Carlo), se o limite superior de energia for menor que o limite inferior automático ou se o limite inferior de profundidade for maior ou igual ao limite superior automático. Uma mensagem informa o motivo e os valores. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Geometria

### Condições do SEM & da amostra

![Condições do SEM & da amostra](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energia** : energia dos elétrons incidentes (keV). O valor é restaurado na próxima inicialização, junto com as faixas de energia e profundidade digitadas à mão. <!-- 261106Cl 仕上げ R3 D4: FormEBSD.AcceleratingVoltageKV をレジストリに保存 -->
- **Compr. de onda** : comprimento de onda do elétron, vinculado a **Energia**. **Unit** seleciona Å ou nm.
- **Inclinação da amostra** : ângulo de inclinação da amostra (tipicamente −70°). A grande inclinação no EBSD aumenta o rendimento de elétrons retroespalhados. Alterá-la descarta os resultados de Monte Carlo (as distribuições BSE e os seus pesos; execute **Simular** novamente); o master pattern não depende da inclinação e é mantido. <!-- 261106Cl 作者の決定 F17 -->

### Geometria EBSD

![Geometria EBSD](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

O detector (tela de fósforo) é um retângulo definido por uma contagem de pixels e um tamanho de pixel.

- **Tamanho e inclinação** : **Inclinação** é a inclinação da tela do detector (°), medida a partir do plano horizontal (perpendicular ao feixe): 0° = tela horizontal, 90° = tela vertical (o padrão). **Largura** e **Altura** são o número de pixels do detector. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Resolução** : o tamanho físico de um pixel do detector (mm/px). O tamanho físico do detector é, portanto, Largura × Resolução por Altura × Resolução.
- **Coordenadas do centro do detector** : posição **X**, **Y**, **Z** do centro do detector em relação ao ponto de impacto do feixe (mm), no referencial do microscópio (laboratório). **Y** é o deslocamento horizontal perpendicular tanto ao feixe (Z) quanto ao eixo de inclinação da amostra (X), e não uma direção dentro da superfície inclinada da amostra. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y e Z, junto com a inclinação, determinam o comprimento de câmera; X é o deslocamento esquerda-direita.

Ao carregar uma imagem experimental, **Largura** e **Altura** passam a ser o tamanho da imagem, de modo que um pixel do detector corresponda a um pixel da imagem (a **Resolução** não é alterada).

A geometria pode ser inspecionada na vista 3D na aba **Geometria**.

![Geometria 3D](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

A placa cinza é a amostra, a placa retangular verde é o detector e o **+Z (=beam)** roxo é o feixe incidente. Os eixos cristalinos **a / b / c** (fixos à amostra) também são mostrados. Os botões **Vista aérea**, **Normal à superfície**, **Eixo X (eixo de rotação)** e **Eixo Z (direção do feixe)** alinham a vista a direções padrão. Consulte o [Apêndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) para as definições dos sistemas de coordenadas.

---

## Distribuição BSE

![Distribuição BSE](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

A aba **Distribuição BSE** mostra as distribuições de Monte Carlo dos elétrons retroespalhados. Use **Simular** para recalculá-las. Apenas um Monte Carlo é executado de cada vez: enquanto um estiver em execução (iniciado por **Simular** ou pela primeira etapa de **Criar master pattern**), **Simular** não inicia outro, e a barra de status pede que você aguarde ou pressione **Parar**. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- **Estereograma** — histograma das direções de saída dos elétrons retroespalhados. O centro corresponde à normal à superfície. O contorno amarelo delimita a região retangular coberta pelo detector. **Desenhar eixos** sobrepõe os eixos cristalinos ao gráfico. Use **Min**, **Max** e **Cor** para ajustar a escala de cores. **Resolução** define a resolução angular nominal do histograma. O raio da projeção de área igual é dividido em partes iguais, por isso a largura angular varia com a posição.
- **ΔE (keV)** : distribuição da perda de energia dos elétrons retroespalhados.
- **Profundidade (nm)** : distribuição da profundidade da fonte dos elétrons retroespalhados detectados, conforme definida por **Profundidade da fonte (MC)** (padrão: o último evento de espalhamento inelástico) — a mesma definição de profundidade que pondera o master pattern.

Essas distribuições são calculadas pelo mesmo mecanismo de Monte Carlo das [Trajetórias eletrônicas](8-electron-trajectory.md) e são usadas para ponderar o master pattern. Trocar o cristal ou a tensão de aceleração descarta esses resultados junto com o master pattern (uma alteração feita com a janela fechada tem efeito quando ela é reaberta); a barra de status informa o que foi descartado. Clique duas vezes no gráfico **ΔE** ou **Profundidade** para copiar os seus valores para a área de transferência como texto (x e y, separados por tabulação). <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Sobreposições

![Sobreposições](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

A aba **Sobreposições** configura as anotações desenhadas sobre o padrão EBSD.

- **Cor de fundo** : cor de fundo.
- **Contorno do detector** : o contorno do detector. **Mostrar contorno** (o retângulo amarelo na borda do detector) / **Mostrar malha** (grade de divisão).
- **Mostrar linhas de Kikuchi** : desenhar linhas de Kikuchi. **Largura da linha** / **Cor** e **Aplicar fatores de estrutura à intensidade das linhas de Kikuchi** (quanto mais fraca a reflexão, mais a cor da linha se aproxima da cor de fundo).
- **Critérios das linhas de Kikuchi** define as reflexões usadas no desenho. **Fator de estrutura** seleciona as *N* reflexões (**Máx.**) com maior módulo do fator de estrutura e inclui as reflexões consecutivas equivalentes por simetria no limite de seleção. **Corte 1/d** seleciona as que têm 1/d abaixo do limiar (nm⁻¹). Ao alternar entre as opções, as linhas são redesenhadas imediatamente. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Mostrar índices das linhas de Kikuchi** : mostrar os índices das linhas de Kikuchi (bandas).
- **Mostrar índices dos eixos de zona** : mostrar os índices dos eixos de zona.
- **Configurações de texto** : **Tamanho do texto** / **Cor** dos rótulos de índice.

---

## Master pattern

![Master pattern](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

O master pattern é a intensidade da difração retroespalhada em todas as direções, calculada antecipadamente pela teoria dinâmica com **Criar master pattern** (**Parar** interrompe o cálculo em execução).

Se algum sítio atômico não tiver parâmetro de deslocamento atômico (B não definido ou praticamente nulo), o cálculo de Monte Carlo e o master pattern usam para esse sítio um B isotrópico de 0,5 Å². Nenhuma caixa de diálogo aparece e o cristal em si não é alterado. A barra de status mostra uma nota como *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, e os nomes dos sítios ficam registrados no arquivo de master pattern salvo (`*.rpmp`). Com B = 0, esses sítios não contribuiriam para a absorção por espalhamento térmico difuso e, se todos os sítios tivessem B = 0, o master pattern com **Fonte não local** ficaria vazio. Sítios com parâmetros anisotrópicos (Bij) não são alterados. Se você souber os valores reais, insira-os na janela principal. Para gravar B = 0,5 Å² no próprio cristal, para que os outros cálculos também o usem, clique em **Completar B** (aparece somente quando existem tais sítios).

Para EBSD não é preciso alterar o cristal. **Salve antes o padrão mestre se quiser mantê-lo.** Confirmar **Completar B** com **OK** altera o cristal e apaga o padrão mestre atual e os resultados de Monte Carlo.

**Salvar** grava o master pattern atual em um arquivo `*.rpmp` (ReciPro master pattern). Se os dados dos elétrons da simulação de Monte Carlo estiverem disponíveis, também serão salvos. **Carregar** lê esse arquivo e dispensa a reconstrução do padrão. O cristal (célula, átomos e B) e a tensão de aceleração devem ser os mesmos usados na criação do arquivo. Se houver diferenças, o programa indica o motivo. Os arquivos salvos nesta versão também contêm o cristal. Você pode optar por adicioná-lo à lista de cristais, definir a tensão de aceleração e carregar o arquivo. Não é possível recuperar o cristal de um arquivo salvo na v.4.954. Nesse caso, selecione o mesmo cristal antes de abrir o arquivo. Se o arquivo contiver os dados dos elétrons de Monte Carlo e a inclinação da amostra e o limiar de energia coincidirem com os atuais, o programa não repete a simulação de Monte Carlo. As condições do transporte de elétrons e o número de elétrons incidentes também precisam coincidir. Assim, o resultado é idêntico a cada leitura. Os arquivos salvos na v.4.957 ou em versões anteriores não contêm as condições do transporte, e a simulação de Monte Carlo é repetida. Arquivos calculados com uma versão anterior do modelo físico também são carregados, com um aviso na barra de status. Para usar o modelo atual, reconstrua o padrão. Com uma grade de 512, o arquivo ocupa cerca de 0,6–0,8 GB e leva cerca de um segundo para carregar. Arquivos salvos antes da v.4.954 ocupam cerca de 1,3 GB e ainda podem ser lidos. Por exemplo, a partir da v.4.955, os fatores de espalhamento elástico de átomos neutros seguem o modelo de Kirkland. Arquivos anteriores preservam os valores de Peng, sem recálculo ao serem carregados.

- Aba **2D** : projeção de área igual (de Lambert) de um hemisfério. **Hemisfério** seleciona o hemisfério projetado (+Z / −Z).
- Aba **3D** : uma esfera com a intensidade mapeada sobre ela. Pode ser rotacionada com o mouse, e um quadro no canto superior esquerdo mostra os eixos cristalinos sincronizados (a/b/c). **Rótulos dos eixos** / **Setas dos eixos** alternam os rótulos/setas, e **Ver na direção** olha ao longo do eixo de zona [u v w] informado ao lado.
- Controles deslizantes **Energia / Profundidade** : selecionam a fatia de energia/profundidade da pré-visualização.
- Qualquer das vistas pode ser enviada para a área de transferência com **Copiar**.
- **Salvar vídeo** (aba **3D**) : salva um vídeo (MP4) do master pattern esférico em rotação. A direção de rotação, a velocidade, a duração, os fps e a qualidade são definidos na mesma caixa de diálogo "Movie setting" do [Visualizador de estrutura](5-structure-viewer.md). Apenas esta vista 3D gira; a orientação do cristal (os ângulos de Euler da janela principal) não é alterada.

![Master pattern, aba 3D](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parâmetros de simulação dinâmica

![Parâmetros de simulação dinâmica](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Número de ondas difratadas** : número solicitado de feixes difratados no cálculo pelo método das ondas de Bloch. Aumentar esse número pode melhorar a precisão e aumenta o custo computacional. O padrão é 32. As posições e larguras das bandas decorrem da geometria e já podem ser vistas com poucas ondas. As intensidades das bandas exigem muito mais feixes. Em um teste com Si a 20 keV (uma energia, rendimento ponderado em profundidade), os resultados com 32 feixes diferiram em até 27 % de um cálculo com 300 feixes pelo método mais preciso da cauda vestida (dressed tail), e a diferença ainda chegou a 26 % com 64 feixes. Para comparar intensidades, aumente o número para várias centenas e verifique que o resultado não muda mais.
- **Grade** : resolução da grade do master pattern (pixels por lado, 64–8192; padrão 384). Uma grade mais fina mostra linhas mais finas e bordas de banda mais nítidas, mas o tempo e a memória do master pattern crescem com o quadrado desse valor: o master pattern de 256 leva cerca de metade do tempo do de 384 e é útil para cristais de baixa simetria ou quando há pouca memória. Grades muito finas exigem uma quantidade enorme de memória (com as 16 energias × 40 profundidades padrão, cerca de 31 GB em 2048, 118 GB em 4096 e 466 GB em 8192; cerca de 70 % disso é o próprio master pattern concluído), de modo que o número de passos de energia e profundidade precisa ser reduzido drasticamente para que se tornem utilizáveis. Se a memória se esgotar, a barra de status mostra "MasterPattern failed" e recomenda uma grade menor.
- **Faixas de energia e profundidade automáticas (MC)** (ativado por padrão) : enquanto marcada, o Monte Carlo define as duas faixas abaixo e as suas caixas ficam somente leitura; desmarcada, o master pattern é construído com as faixas digitadas nas caixas (veja [Fluxo de trabalho](#fluxo-de-trabalho)), e essas faixas são mantidas para a próxima inicialização. A configuração é mantida para a próxima inicialização. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Energia … até … passo …** : faixa de energia e passo integrados (keV); definidos automaticamente a partir do resultado de Monte Carlo enquanto a caixa acima estiver marcada.
- **Profundidade … até … passo …** indica a faixa e o passo de integração em profundidade (nm), medida ao longo do trajeto de saída. Os valores automáticos não são equidistantes. Os campos mostram, como referência, a menor profundidade, o limite superior e o primeiro intervalo. Para usar profundidades equidistantes com o passo especificado, desmarque a seleção automática de faixas e informe os valores.
- **Absorção não local** : calcula separadamente, para cada direção, como o espalhamento térmico difuso atenua as ondas eletrônicas no cristal. O resultado pode ser mais preciso, mas o cálculo do master pattern demora muito mais.
- **Fonte não local** (ativado por padrão) : substitui a fonte de retroespalhamento localizada nos sítios atômicos pela forma não local do potencial absortivo (U'_back integrado sobre o hemisfério posterior). Ambas usam a mesma seção de choque física: é uma troca de modelo, não um fundo aditivo.
- **Profundidade da fonte (MC)** : qual evento Monte Carlo define a profundidade da fonte coerente de retroespalhamento usada na ponderação (energia × profundidade): o último evento inelástico (padrão), o último evento de transporte de qualquer tipo ou a última decoerência. Neste último caso um evento reinicia a fonte só se for localizado o bastante para deixar na amostra a informação de qual átomo espalhou: os elásticos com a probabilidade térmico-difusa 1 − exp(−2B s²) do fator de Debye–Waller (o espalhamento de Bragg coerente não), os inelásticos sempre para excitações de caroço ou alta perda e, para excitações de valência, só com a fração cuja transferência de momento excede o corte plasmônico q_c = ω_p/v_F (plasmons e pares elétron–buraco deslocalizados preservam o estado de Bloch). Fontes mais rasas carregam menos modulação de Kikuchi, então a última opção define o fundo difuso só pelo transporte, sem parâmetro livre. Mudar apenas reagrupa os elétrons salvos, sem repetir o Monte Carlo.
- **O contraste cai com a perda de energia** fica ativada por padrão. A opção é mantida na próxima inicialização, mas $E_c$ volta ao padrão de 0,8 keV para a gaussiana assimétrica ou 0,9 keV para o histograma com A por elétron. A correção multiplica o contraste de Kikuchi de cada faixa de energia por $A(E) = \exp[-(E_0 - E)/E_c]$, em que $E_0$ é a energia do feixe e $E$ é a energia de saída. A parcela perdida passa para um fundo uniforme, calculado pela média sobre as direções, preservando o brilho na ausência de contraste das bandas. Elétrons que perderam muita energia contribuem pouco para a nitidez do contraste de Kikuchi. Sem a correção, cada faixa mantém o contraste total. Em um teste com Si004 a 20 kV, com distribuição gaussiana de energia e pesos médios sobre o detector, comparou-se a largura de cada banda à obtida com elétrons monocromáticos de energia $E_0$. A mediana dessas razões foi de cerca de 1,12. $E_c$ é um parâmetro efetivo. Seu valor pode variar mesmo para um único material. Quanto menor o valor, maior a atenuação. O padrão de 0,8 keV da gaussiana assimétrica vem da calibração nas condições de cálculo originais com as larguras das bandas de um padrão experimental de Si a 20 kV (conjunto de dados Si004, razão de comprimentos de onda efetivos α ≈ 1,017). Os valores calibrados dependem do material e das reflexões usadas. Para a botallackita, variaram de cerca de 0,43 a 0,71 keV conforme as reflexões selecionadas. Para comparações quantitativas das larguras, recalibre $E_c$ se mudar a grade de energia ou profundidade, o método de síntese ou o critério de avaliação. Alterar $E_c$ apenas muda os pesos das faixas existentes, sem recalcular o master pattern nem repetir a simulação de Monte Carlo.
- **Camada amorfa superficial** indica a espessura (nm) de uma camada superficial não cristalina, como óxido nativo, contaminação ou uma camada danificada por polimento ou desbaste iônico. Os elétrons cuja fonte coerente de retroespalhamento está na camada não apresentam modulação de Kikuchi. Sua contribuição é uniforme, calculada pela média sobre as direções com a ponderação de energia selecionada. A profundidade das fontes abaixo da camada é medida a partir da interface entre o cristal e a camada. O transporte de elétrons pela camada é aproximado com a composição e a densidade do cristal. Use 0 para desativar a opção. A alteração reagrupa os elétrons armazenados sem repetir a simulação de Monte Carlo.
- **Ponderar pela resposta do fósforo** (ativo por padrão, E_dead = 2 keV) : pondera cada elétron Monte Carlo pelo rendimento luminoso de uma tela de fósforo, φ(E) = max(0, E − E_dead), em vez de contar cada elétron uma vez. Elétrons de maior energia saem da amostra inclinada mais para a frente, de modo que a ponderação reduz o gradiente de intensidade de cima para baixo do padrão (para Si a 20 kV de cerca de 2,5 para 1,7 ao longo do detector) e enfraquece ligeiramente os eixos de zona. Aplica-se ao binning no plano do detector e à distribuição de energia por bin; a alteração re-agrupa os elétrons guardados sem repetir o Monte Carlo. Desligue para um detector direto que conta elétrons. E_dead é a energia da camada morta (limiar) do fósforo; valores típicos 0–3 keV para uma tela P43 com revestimento de alumínio.
- **Energy filter  E >** (keV, padrão 0, desligado) simula um filtro passa-alta ideal em frente ao detector. Quando o limiar é positivo e menor que a energia incidente, o filtro exclui os elétrons com energia de saída menor ou igual ao limiar. Um limiar maior ou igual à energia incidente desativa o filtro. A alteração reagrupa os elétrons armazenados sem repetir a simulação de Monte Carlo nem reconstruir o master pattern.
- **Distribuição de energia por histograma MC** (desligado por padrão) : constrói a distribuição de energia de saída de cada bin de direção a partir do histograma Monte Carlo bruto (ponderado por φ, repartido linearmente entre as duas fatias de energia vizinhas do master pattern) em vez de uma gaussiana assimétrica ajustada à média e às dispersões de cada lado. A aproximação gaussiana pode subestimar o pico perto da energia do feixe por um fator 2–3, fazendo as bandas parecerem mais largas. Com esta opção ativada, o A(E) de **O contraste cai com a perda de energia** também é aplicado a cada elétron na sua própria energia de saída antes de repartir o elétron entre as fatias de energia, em vez de ser avaliado nas energias das fatias. No modo histograma + A por elétron, enquanto E_c não for editado, ele muda para o valor provisório de 0,9 keV obtido pela mediana das larguras de 18 bandas fixas Si004 a 20 kV; outras medidas (por exemplo, a correlação da imagem inteira) dão valores diferentes. Depois de editar E_c, o valor inserido é mantido ao mudar a distribuição. A alteração reagrupa os elétrons armazenados sem repetir o Monte Carlo.

---

## Padrão EBSD

![Padrão EBSD](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

O painel central mostra o padrão EBSD (de bandas de Kikuchi) para a orientação atual do cristal. A barra acima do padrão controla o que é desenhado e como é copiado.

- **EBSD dinâmico** : projeta o master pattern construído sobre o detector; desmarcado, resta apenas o fundo.
- **Sobreposições** : desenha as linhas de Kikuchi, os índices e o contorno do detector configurados na aba **Sobreposições**.
- **Imagem experimental** : sobrepõe a imagem experimental carregada (veja abaixo).
- **Inverter E-D** : espelha o padrão e todas as suas sobreposições da esquerda para a direita. Desmarcado (padrão) é a vista do detector em direção à amostra, isto é, o padrão como uma câmera EBSD o registra; marque-o apenas se a sua imagem experimental tiver a quiralidade oposta.
- **Resolução** (mm/px) e **Tamanho (L×A)** (px) : resolução e tamanho da vista exibida.
- **Salvar** : salva o padrão em um arquivo, usando a faixa e a resolução selecionadas ao lado. O formato (PNG / TIFF / EMF / SVG / PDF) é escolhido na caixa de diálogo de salvamento. EMF, SVG e PDF mantêm as linhas de Kikuchi e os rótulos de índices como vetores. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** grava, em vez de uma imagem, as intensidades brutas na grade de pixels do detector. As suas linhas de cabeçalho `#` registram as condições (cristal, matriz e tamanho de pixel do detector, tensão, inclinações do detector e da amostra em graus, X/Y/Z do detector, …) e o mínimo e o máximo. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - Um TIFF é gravado em escala de cinza de 16 bits (sem quantização para 256 níveis) quando a faixa é **Detector**, **EBSD dinâmico** está exibido e nenhuma imagem experimental está sobreposta (nenhuma foi carregada, ou **Imagem experimental** está desmarcada). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> Nesse caso as **Sobreposições** são omitidas independentemente da caixa de seleção, e os valores de pixel são o padrão mapeado linearmente do seu próprio mínimo–máximo para 0–65535 (o mínimo e o máximo usados são informados na barra de status; use a exportação csv quando precisar de valores absolutos).
- **Copiar** : copia o padrão para a área de transferência, usando a faixa e o formato selecionados ao lado.
  - **Vista atual** copia a área exibida no momento (com o deslocamento e o zoom atuais); **Detector** copia apenas a área do detector, caso em que o contorno amarelo é omitido para que a imagem termine exatamente na borda do detector.
  - **emf** copia um Enhanced Metafile, mantendo as linhas de Kikuchi e os rótulos de índice como vetores; **bmp** rasteriza tudo.
  - Com **Ajustar à resolução do detector**, a cópia normalmente tem um pixel de imagem por pixel do detector. Com a opção desmarcada, usa-se a resolução da tela. Nos dois casos, se o lado maior ultrapassar 4096 px, a imagem é reduzida proporcionalmente até esse limite.

### Imagem simulada

Antes de o primeiro master pattern ser construído, apenas as linhas de exibição abaixo (distribuições BSE e fatia, brilho e contraste, cor) ficam desativadas; as configurações de Monte Carlo (**Profundidade da fonte (MC)**, **O contraste cai com a perda de energia**, **Camada amorfa superficial**, **Ponderar pela resposta do fósforo**, **Energy filter  E >**, **Distribuição de energia por histograma MC**) podem ser alteradas desde o início. <!-- 261106Cl 作者の決定 F16 -->

- **Com distribuições angulares/de energia de BSE** (ativado por padrão) : quando marcado, o padrão é composto por ponderação com a distribuição BSE (energia, profundidade, direção) em vez de uma única fatia.
- **Energia / Profundidade** : quando a opção acima está desligada, seleciona a fatia de energia/profundidade a ser exibida.
- **Brilho** (**Mín** / **Máx**), **Contraste**, **Polaridade**, **Cor** : os pontos de preto e de branco do padrão simulado como porcentagem da faixa de exibição (controles lineares), a largura dessa faixa, sua polaridade e a escala de cores. Contraste 0 torna a faixa de exibição igual à faixa de intensidade do próprio padrão; -1 a alarga dez vezes (contraste dez vezes mais fraco) e +1 a estreita para um décimo, mantendo o centro fixo.
- **Aplanar o fundo** (**FWHM**, px; desligado por padrão, 100 px) : subtrai do padrão simulado uma cópia desfocada com uma gaussiana, removendo a distribuição de brilho de variação lenta para comparar bandas e eixos de zona com um padrão experimental corrigido de fundo. A largura a meia altura é dada em pixels do detector e não depende do zoom. Afeta a imagem exibida e a exportação PNG/TIFF; a exportação CSV mantém os valores brutos.

### Imagem experimental

![Imagem experimental](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Solte um arquivo de imagem EBSD (TIFF, PNG, BMP ou JPEG; TIFF de 16 bits é lido em profundidade total) em qualquer ponto da janela para carregá-lo como padrão experimental. Ele é desenhado sobre a área do detector — acima do padrão simulado e abaixo das sobreposições de linhas de Kikuchi —, de modo que a simulação possa ser comparada diretamente com a medida. O carregamento também define **Largura** e **Altura** do detector com o tamanho da imagem.

- **Brilho** (**Mín** / **Máx**), **Contraste** : os pontos de preto e de branco da imagem sobreposta como porcentagem da sua faixa de exibição, e a largura dessa faixa (controles lineares, mesma convenção do padrão simulado). Atuam somente sobre a imagem experimental.
- **Aplanar o fundo** (**FWHM**, px; desligado por padrão, 100 px) : subtrai da imagem experimental uma cópia desfocada com uma gaussiana, removendo sua distribuição de brilho de variação lenta. Os controles de intensidade passam então a atuar sobre os valores aplanados.
- **Ajustar à imagem** ajusta **Mín**, **Máx** e **Contraste** do padrão simulado para que os percentis 2 e 98 da distribuição de intensidades sejam exibidos nos mesmos tons de cinza que os percentis correspondentes da imagem experimental. Como usa percentis, o ajuste independe da orientação encontrada e é insensível a um fundo constante ou a alguns pixels brilhantes de eixos de zona. **Polaridade**, **Cor** e as duas opções **Aplanar o fundo** permanecem inalteradas. Antes de clicar no botão, aplique o aplanamento às duas imagens ou a nenhuma delas.
- **Opacidade** : opacidade da imagem sobreposta, de 0 (invisível) a 100 % (opaca). Reduza-a para ver o padrão simulado por baixo.

A orientação que explica a imagem é então procurada por um de dois mecanismos.

- **Busca Radon** compara modelos cinemáticos de bandas de Kikuchi com o mapa de Radon (detecção de retas) da imagem experimental. Funciona sem master pattern. Quando há um, o programa reordena os candidatos combinando a pontuação de Radon com a ZNCC robusta (correlação cruzada normalizada de média zero) em relação ao padrão simulado.
- **Busca por dicionário** gera padrões para uma grade de orientações a partir do master pattern dinâmico e os compara com a imagem experimental por ZNCC robusta. A classificação combina a pontuação de Radon e a ZNCC. É preciso ter um master pattern. O tempo de busca depende das configurações e do computador.

**Procurar candidatos de orientação** executa o método selecionado e lista até 10 candidatos, do melhor para o pior. Se houver um master pattern, a orientação do melhor candidato passa por um refinamento adicional por correlação de imagens. A tabela a seguir descreve as colunas.

| Coluna | Significado |
|--------|-------------|
| **#** | Posição (0 = melhor) |
| **Score** | Valor *z* da evidência de bandas de Radon |
| **Bands** | Bandas coincidentes / bandas previstas no campo de visão (apenas na busca Radon, a busca por dicionário mostra 0/0) |
| **ZNCC** | Correlação com o padrão simulado |
| **Strong bands (hkl)** | Índices das bandas correspondidas (apenas busca Radon) |

**Clique em uma linha para aplicar a orientação a todo o programa**. O padrão simulado é redesenhado por baixo da imagem experimental e a orientação do cristal é atualizada nas demais janelas.

### Seleção de eixos de zona {#zone-axis-picking}

Em vez de comparar a imagem inteira, a orientação também pode ser determinada a partir de interseções de bandas (eixos de zona) selecionadas manualmente na imagem experimental.

- **Zone axis** : ativa a seleção. Enquanto estiver ativada, um clique duplo esquerdo no padrão adiciona um ponto, <kbd>CTRL</kbd> + clique direito remove o ponto a até 5 pixels de tela e um clique esquerdo seleciona o ponto a até 5 pixels de tela (desenhado em amarelo; os demais ficam em ciano, numerados). Enquanto estiver desativada, o clique duplo seleciona uma célula do detector como de costume.
- **[u v w]** : o índice do eixo de zona do ponto selecionado. Deixe 0 0 0 para que a busca o atribua; digitar um índice restringe a busca (útil para cristais de baixa simetria e eixos de índices altos).
- **+ geometry** : otimiza também o centro do detector (X, Y, Z, mm) junto com a orientação, minimizando o resíduo em pixels entre as posições previstas e selecionadas dos eixos de zona. Requer pelo menos 4 pontos atribuídos; ao selecionar um candidato, a geometria refinada também é aplicada.
- **Find** : busca as orientações que explicam os eixos de zona selecionados (pelo menos 2 pontos; três costumam bastar, dois são ambíguos). A tolerância angular é de 2°, com nova tentativa a 5° se nada for encontrado. Até 10 candidatos são escritos na mesma tabela de candidatos, e clicar numa linha os aplica como acima.
- **Clear** : remove todos os pontos selecionados, os índices digitados e os candidatos da última busca por eixos de zona (sem desfazer). Carregar uma nova imagem experimental tem o mesmo efeito.

**Calibrar geometria** refina a geometria do detector — centro do padrão (PC) e distância do detector (DD) — alternadamente com a orientação, maximizando a ZNCC entre os padrões simulado e experimental. Requer o master pattern, mantém a inclinação do detector fixa e grava o resultado de volta nos campos **Coordenadas do centro do detector** X/Y/Z, mantendo o detector no lado (+Y ou −Y) em que estava. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> Se o deslocamento do centro do padrão durante a varredura do feixe no MEV for suficientemente pequeno, a calibração obtida no início do experimento pode ser usada em toda a série de imagens.

---

## Veja também

- [Trajetórias eletrônicas](8-electron-trajectory.md) — simulação de Monte Carlo de trajetórias eletrônicas / BSE usada para a ponderação angular/de energia/de profundidade.
- [Simulador de difração](7-diffraction-simulator/index.md) — difração eletrônica dinâmica (de ondas de Bloch).
- [Apêndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) — definições dos sistemas de coordenadas da amostra/detector.
