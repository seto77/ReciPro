# Simulação EBSD

O **Simulador EBSD** simula os padrões de difração de elétrons retroespalhados (EBSD) — padrões de Kikuchi — obtidos em um microscópio eletrônico de varredura (MEV). Ele calcula a distribuição angular/de energia/de profundidade dos elétrons retroespalhados (BSE) por meio de uma simulação de Monte Carlo, constrói um **master pattern** dinâmico (de ondas de Bloch) do cristal e o projeta sobre o detector para a orientação atual do cristal. Também é possível carregar uma imagem EBSD experimental e **indexá-la**: a orientação que melhor a explica é procurada automaticamente ([Imagem experimental](#imagem-experimental)).

![Simulador EBSD](../assets/cap-pt-auto/FormEBSD.png)

A janela possui três colunas.

- **Esquerda** : condições da simulação. As abas selecionam **Geometria** (geometria da amostra/detector e uma vista 3D), **Distribuição BSE** (distribuições dos elétrons retroespalhados) e **Sobreposições** (linhas de Kikuchi e outras anotações).
- **Centro** : o padrão EBSD (de Kikuchi) para a orientação atual do cristal. Abaixo dele, as abas selecionam **Imagem simulada** e **Imagem experimental**.
- **Direita** : o master pattern independente da orientação, nas abas **2D** e **3D**.

A barra de status na parte inferior mostra o andamento do cálculo e um resumo do seu resultado. Passe o mouse sobre uma mensagem cortada para vê-la por inteiro.

---

## Menu Arquivo

![Menu Arquivo](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Item | Ação |
|------|--------|
| **Carregar imagem experimental...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Abre um arquivo TIFF, PNG, BMP ou JPEG como imagem experimental de EBSD. Também é possível soltar o arquivo na janela (veja [Imagem experimental](#imagem-experimental)). |
| **Carregar master pattern...** / **Salvar master pattern...** | Equivalem a **Carregar** e **Salvar** abaixo do master pattern (veja [Master pattern](#master-pattern)). |
| **Salvar vídeo do master pattern...** | Equivale a **Salvar vídeo** na aba **3D** do master pattern. |
| **Salvar padrão EBSD...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copiar padrão EBSD** | Equivalem a **Salvar** e **Copiar** acima do padrão de EBSD. |
| **Fechar** | Fecha a janela. |

---

## Atalhos de teclado e mouse

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Arrastar com o botão esquerdo o padrão perto do centro | Inclinar o cristal |
| Arrastar com o botão esquerdo a área externa do padrão | Girar o cristal |
| Roda do mouse para cima / baixo no padrão | Ampliar (×2) / reduzir (×1/2) o zoom no cursor |
| Clique direito / arrastar uma caixa com o botão direito no padrão | Reduzir o zoom (×1/1.2) / ampliar a caixa |
| Clique duplo no padrão | Selecionar a subcélula do detector sob o cursor e mostrar suas estatísticas (fora do detector: cancelar a seleção; enquanto a seleção **Eixo de zona** estiver ativada: adicionar um eixo de zona; veja [Seleção de eixos de zona](#zone-axis-picking)) |
| Soltar um arquivo de imagem na janela ou usar <kbd>CTRL</kbd>+<kbd>O</kbd> | Carregar a imagem experimental de EBSD |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salvar o padrão de EBSD (equivale a **Salvar** acima do padrão) |
| Arrastar com o botão esquerdo uma vista 3D (geometria / esfera master) | Rotacionar |
| Arrastar com o botão direito, ou roda do mouse, em uma vista 3D | Zoom |
| <kbd>CTRL</kbd> + Clique duplo direito em uma vista 3D | Alternar ortográfica / perspectiva |
| Arrastar / roda do mouse no master pattern 2D | Deslocar / aplicar zoom à imagem |

O menu **Dicas de atalhos** da janela mostra a mesma lista. As vistas 3D usam a [navegação de vista](21-shortcuts.md) padrão do ReciPro (deslocamento desativado).

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Fluxo de trabalho

Pressionar **Criar master pattern** executa as seguintes etapas em ordem.

1. **Simulação de BSE por Monte Carlo**. Com base na composição e na densidade do cristal, na tensão de aceleração e na inclinação da amostra, o programa acompanha 5 milhões de elétrons incidentes na amostra. Usa seções de choque de Mott/NIST para o espalhamento elástico e um modelo de resposta dielétrica para o inelástico. Obtém assim a distribuição conjunta de *profundidade da fonte de retroespalhamento × direção de saída × energia de saída* dos elétrons retroespalhados.
2. **Seleção automática das faixas**. Essa distribuição determina as faixas de energia e profundidade do cálculo dinâmico. O limite superior de energia é a energia incidente. Para obter o limite inferior, subtrai-se da energia incidente o valor aproximado do 95º percentil da perda de energia. A profundidade é o comprimento do trajeto da fonte até a superfície na direção de saída (profundidade da fonte ÷ cos χ, em que χ é o ângulo entre a direção de saída e a normal à superfície da amostra). A faixa vai até o percentil 99,9 desse comprimento para os elétrons que chegam ao detector, arredondado para cima com dois algarismos significativos. Ela é dividida em 40 passos desiguais, menores perto da superfície.
3. **Construção do master pattern**. Para cada energia e profundidade, o método das ondas de Bloch calcula a intensidade de difração dos elétrons retroespalhados em cada direção e a armazena em uma grade de áreas iguais (Roşca–Lambert).
4. **Projeção no detector com ponderação**. Para a orientação atual do cristal, o programa consulta no master pattern a intensidade na direção de cada pixel do detector. Com a ponderação por BSE ativada, as contribuições são combinadas segundo a distribuição de direção de saída, energia e profundidade da fonte.

Consulte [Cálculo de EBSD](appendix/a3-bloch-wave/ebsd.md) para a teoria. As faixas de energia e profundidade também podem ser digitadas manualmente (**Faixas de energia e profundidade automáticas (MC)** em [Parâmetros de simulação dinâmica](#parâmetros-de-simulação-dinâmica)).

---

## Geometria

### Condições do SEM & da amostra

![Condições do SEM & da amostra](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energia** : energia dos elétrons incidentes (keV). O valor é restaurado na próxima inicialização.
- **Compr. de onda** : comprimento de onda do elétron, vinculado a **Energia**. **Unit** seleciona Å ou nm.
- **Inclinação da amostra** : ângulo de inclinação da amostra (tipicamente −70°). A grande inclinação aumenta o rendimento de elétrons retroespalhados. Alterá-la descarta os resultados de Monte Carlo (as distribuições BSE e os seus pesos; execute **Simular** novamente); o master pattern não depende da inclinação e é mantido.

### Geometria EBSD

![Geometria EBSD](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

O detector (tela de fósforo) é um retângulo definido por uma contagem de pixels e um tamanho de pixel.

- **Tamanho e inclinação** : **Inclinação** é a inclinação da tela do detector (°), medida a partir do plano horizontal (perpendicular ao feixe): 0° = tela horizontal, 90° = tela vertical (o padrão). **Largura** e **Altura** são o número de pixels.
- **Resolução** : o tamanho físico de um pixel do detector (mm/px).
- **Coordenadas do centro do detector** : posição **X**, **Y**, **Z** do centro do detector em relação ao ponto de impacto do feixe (mm), no referencial do microscópio (laboratório). **Y** é o deslocamento horizontal perpendicular tanto ao feixe (Z) quanto ao eixo de inclinação da amostra (X), e não uma direção dentro da superfície inclinada da amostra. Y e Z, junto com a inclinação, determinam o comprimento de câmera; X é o deslocamento esquerda-direita.

![Geometria 3D](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

A vista 3D mostra essa geometria. A placa cinza é a amostra, a placa retangular verde é o detector e o **+Z (=beam)** roxo é o feixe incidente. Os eixos cristalinos **a / b / c** (fixos à amostra) também são mostrados. Os botões **Vista aérea**, **Normal à superfície**, **Eixo X (eixo de rotação)** e **Eixo Z (direção do feixe)** alinham a vista a direções padrão. Consulte o [Apêndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md) para as definições dos sistemas de coordenadas.

---

## Distribuição BSE

![Distribuição BSE](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

As distribuições dos elétrons retroespalhados obtidas por Monte Carlo. **Simular** as recalcula. Enquanto um Monte Carlo estiver em execução (incluindo a primeira etapa de **Criar master pattern**), não é possível iniciar outro; aguarde ou pressione **Parar**.

- **Estereograma** : histograma das direções de saída dos elétrons retroespalhados. O centro corresponde à normal à superfície. O contorno amarelo delimita a região coberta pelo detector. **Desenhar eixos** sobrepõe os eixos cristalinos ao gráfico. Use **Min**, **Max** e **Cor** para ajustar a escala de cores. **Resolução** define a resolução angular nominal do histograma. O raio da projeção de área igual é dividido em partes iguais, por isso a largura angular varia com a posição.
- **ΔE (keV)** : distribuição da perda de energia dos elétrons retroespalhados.
- **Profundidade (nm)** : distribuição da profundidade da fonte dos elétrons retroespalhados detectados, conforme definida por **Profundidade da fonte (MC)** (padrão: o último evento de espalhamento inelástico). A mesma definição pondera o master pattern.

Essas distribuições são calculadas pelo mesmo mecanismo de Monte Carlo das [Trajetórias eletrônicas](8-electron-trajectory.md) e são usadas para ponderar o master pattern. Trocar o cristal ou a tensão de aceleração as descarta junto com o master pattern (uma alteração feita com a janela fechada tem efeito quando ela é reaberta). Clique duas vezes no gráfico **ΔE** ou **Profundidade** para copiar os seus valores para a área de transferência como texto (x e y, separados por tabulação).

---

## Sobreposições

![Sobreposições](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Configura as anotações desenhadas sobre o padrão EBSD.

- **Cor de fundo** : cor de fundo.
- **Contorno do detector** : o contorno do detector. **Mostrar contorno** (o retângulo amarelo na borda do detector) / **Mostrar malha** (grade de divisão).
- **Mostrar linhas de Kikuchi** : desenhar linhas de Kikuchi. **Largura da linha** / **Cor** e **Aplicar fatores de estrutura à intensidade das linhas de Kikuchi** (quanto mais fraca a reflexão, mais a cor da linha se aproxima da cor de fundo).
- **Critérios das linhas de Kikuchi** define as reflexões usadas no desenho. **Fator de estrutura** seleciona as *N* reflexões (**Máx.**) com maior módulo do fator de estrutura e inclui as reflexões consecutivas equivalentes por simetria no limite de seleção. **Corte 1/d** seleciona as que têm 1/d abaixo do limiar (nm⁻¹).
- **Mostrar índices das linhas de Kikuchi** : mostrar os índices das linhas de Kikuchi (bandas).
- **Mostrar índices dos eixos de zona** : mostrar os índices dos eixos de zona.
- **Configurações de texto** : **Tamanho do texto** / **Cor** dos rótulos de índice.

---

## Master pattern

![Master pattern](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

O master pattern é a intensidade da difração retroespalhada em todas as direções, calculada antecipadamente com **Criar master pattern** (**Parar** interrompe o cálculo e mantém o master pattern anterior, exceto se a memória não for suficiente para ambos).

Se algum sítio atômico não tiver parâmetro de deslocamento atômico (B não definido ou praticamente nulo), o cálculo de Monte Carlo e o master pattern usam para esse sítio um B isotrópico de 0,5 Å² (sítios com parâmetros anisotrópicos (Bij) não são alterados). Com B = 0, esses sítios não contribuiriam para a absorção por espalhamento térmico difuso e, se todos os sítios tivessem B = 0, o master pattern com **Fonte não local** ficaria vazio. O cristal em si não é alterado. A barra de status mostra uma nota como *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, e os nomes dos sítios ficam registrados no arquivo de master pattern salvo. Se você souber os valores reais, insira-os na janela principal.

**Completar B** grava B = 0,5 Å² no próprio cristal, para que os outros cálculos também o usem (aparece somente quando existem tais sítios). Isso não é necessário apenas para EBSD. Confirmar com **OK** apaga o master pattern atual e os resultados de Monte Carlo; portanto, **salve antes o master pattern se quiser mantê-lo.**

**Salvar** grava o master pattern atual em um arquivo (`*.rpmp`, ReciPro master pattern), e **Carregar** lê esse arquivo e dispensa a reconstrução do padrão. O arquivo também contém o cristal e, quando disponíveis, os elétrons de Monte Carlo (cerca de 0,6–0,8 GB para uma grade de 512). O cristal (célula, átomos e B) e a tensão de aceleração devem ser os mesmos usados na criação do arquivo. Se houver diferenças, o programa indica o motivo, e você pode optar por adicionar o cristal do arquivo à lista de cristais, definir a tensão de aceleração e carregar o arquivo. Se a inclinação da amostra, o limiar de energia, as condições do transporte de elétrons e o número de elétrons incidentes também coincidirem, o resultado de Monte Carlo é reutilizado.

Os arquivos salvos por versões anteriores ainda podem ser carregados, com estas limitações. Não é possível recuperar o cristal de um arquivo salvo na v.4.954 ou em versões anteriores; selecione o mesmo cristal antes de carregá-lo. Para arquivos salvos na v.4.957 ou em versões anteriores, a simulação de Monte Carlo é repetida. Um arquivo calculado com uma versão anterior do modelo físico preserva os seus valores (por exemplo, os arquivos salvos antes da v.4.955 usam os fatores de espalhamento elástico de Peng em vez dos de Kirkland), e a barra de status mostra um aviso; para usar o modelo atual, reconstrua o padrão.

- Aba **2D** : projeção de área igual (de Lambert) de um hemisfério. **Hemisfério** seleciona o hemisfério projetado (+Z / −Z).
- Aba **3D** : uma esfera com a intensidade mapeada sobre ela. Pode ser rotacionada com o mouse, e um quadro no canto superior esquerdo mostra os eixos cristalinos sincronizados (a/b/c). **Rótulos dos eixos** / **Setas dos eixos** alternam os rótulos/setas, e **Ver na direção** olha ao longo do eixo de zona [u v w] informado ao lado.
- Controles deslizantes **Energia / Profundidade** : selecionam a fatia de energia/profundidade da pré-visualização.
- Qualquer das vistas pode ser enviada para a área de transferência com **Copiar**.
- **Salvar vídeo** (aba **3D**) : salva um vídeo (MP4) do master pattern esférico em rotação. A direção de rotação, a velocidade, a duração etc. são definidas na mesma caixa de diálogo "Movie setting" do [Visualizador de estrutura](5-structure-viewer.md#menu-arquivo). A orientação do cristal não é alterada.

![Master pattern, aba 3D](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Parâmetros de simulação dinâmica

![Parâmetros de simulação dinâmica](../assets/cap-pt-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Número de ondas difratadas** : número solicitado de feixes difratados no cálculo pelo método das ondas de Bloch (padrão 32). As posições e larguras das bandas decorrem da geometria e já podem ser vistas com poucas ondas. As intensidades das bandas exigem muito mais feixes: em um teste com Si a 20 keV, os resultados com 32 feixes diferiram em até 27 % da **Correção de feixes fracos** detalhada, e a diferença ainda chegou a 26 % com 64 feixes. Para comparar intensidades, aumente o número para várias centenas e verifique que o resultado não muda mais.
- **Grade** : resolução da grade do master pattern (pixels por lado, 64–8192; padrão 384). Uma grade mais fina mostra linhas mais finas e bordas de banda mais nítidas, mas o tempo e a memória do master pattern crescem com o quadrado desse valor. Para cristais de baixa simetria ou quando há pouca memória, use 256, que leva cerca de metade do tempo de 384. Com as 16 energias × 40 profundidades padrão, a memória necessária é de cerca de 31 GB em 2048, 118 GB em 4096 e 466 GB em 8192; para essas grades, reduza o número de passos de energia e profundidade. Se a memória se esgotar, a barra de status mostra "MasterPattern failed".
- **Faixas de energia e profundidade automáticas (MC)** (ativado por padrão) : enquanto marcada, o Monte Carlo define as duas faixas abaixo (veja [Fluxo de trabalho](#fluxo-de-trabalho)) e as suas caixas ficam somente leitura. Desmarcada, o master pattern é construído com as faixas digitadas nas caixas. O cálculo é recusado com faixas que não podem ser usadas, e uma mensagem informa o motivo e os valores: limite inferior maior ou igual ao superior, energia acima da energia incidente, limite superior de energia abaixo do limite inferior automático ou limite inferior de profundidade maior ou igual ao limite superior automático. A configuração e as faixas digitadas são mantidas para a próxima inicialização.
- **Energia … até … passo …** : faixa de energia e passo integrados (keV).
- **Profundidade … até … passo …** : faixa e passo de integração em profundidade (nm), medida ao longo do trajeto de saída. As profundidades automáticas não são equidistantes, por isso os campos mostram, como referência, a menor profundidade, o limite superior e o primeiro intervalo. As faixas digitadas dão profundidades equidistantes com o passo especificado.
- **Absorção não local** : calcula separadamente, para cada direção, como o espalhamento térmico difuso atenua as ondas eletrônicas no cristal. A intensidade do master pattern geralmente muda no máximo 0,5 %, mas o cálculo demora muito mais (veja [Modelos da fonte de retroespalhamento e de absorção](appendix/a3-bloch-wave/ebsd.md#modelos-da-fonte-de-retroespalhamento-e-de-absorção)).
- **Fonte não local** (ativado por padrão) : substitui a fonte de retroespalhamento localizada nos sítios atômicos pela forma não local do potencial absortivo (U'_back integrado sobre o hemisfério posterior). Ambas usam a mesma seção de choque física; nenhum fundo é somado.
- **Correção de feixes fracos** (para pesquisa; padrão **Nenhuma**) : inclui o efeito dos feixes difratados fracos que o cálculo convencional descarta. A tabela mostra o maior erro da intensidade e o tempo em relação a **Nenhuma** com 32 ondas (Si, 20 keV).

    | Opção | Número base de ondas | Erro | Tempo |
    |---|---|---|---|
    | Nenhuma | 32 | 27 % | 1 |
    | Leve | 32 (fixo) | 3 % | cerca de 25× |
    | Detalhada | 300 (altere em **Número de ondas difratadas**) | 0,3 % | cerca de 400× |

    - Cristais que espalham fortemente precisam de mais ondas. Para MnAl a 14 keV, o erro em algumas direções chegou a 13 % com 300 ondas e a 1 % com 600.
    - Para Si, o padrão inteiro fica cerca de 12 % mais claro; o contraste das bandas de Kikuchi quase não muda.
    - Não está disponível com **Absorção não local** ativada nem com **Fonte não local** desativada. Se a memória não for suficiente para uma célula grande, o cálculo convencional é usado e isso é indicado na barra de status. O arquivo do padrão mestre registra o método utilizado.
    - Os resultados diferem em até 0,07 % conforme o tipo de CPU.
- **Profundidade da fonte (MC)** : qual evento Monte Carlo define a profundidade da fonte coerente de retroespalhamento usada na ponderação (energia × profundidade): o último evento inelástico (padrão), o último evento de transporte de qualquer tipo ou a última decoerência. Neste último caso um evento reinicia a fonte só se for localizado o bastante para deixar na amostra a informação de qual átomo espalhou: os elásticos com a probabilidade térmico-difusa 1 − exp(−2B s²) do fator de Debye–Waller (o espalhamento de Bragg coerente, já contido nas ondas de Bloch, não), os inelásticos sempre para excitações de caroço ou alta perda e, para excitações de valência, só com a fração cuja transferência de momento excede o corte plasmônico q_c = ω_p/v_F. Fontes mais rasas carregam menos modulação de Kikuchi, então esta opção define o fundo difuso só pelo transporte, sem parâmetro livre.
- **O contraste cai com a perda de energia** (ativado por padrão) : elétrons que perderam muita energia contribuem pouco para o contraste nítido de Kikuchi. Para representar isso, o contraste de Kikuchi de cada faixa de energia é multiplicado por $A(E) = \exp[-(E_0 - E)/E_c]$, em que $E_0$ é a energia do feixe e $E$ é a energia de saída, e a parcela perdida passa para um fundo uniforme, de modo que a intensidade média sobre as direções não muda. Em um teste com Si004 a 20 kV sem essa correção, as bandas ficaram cerca de 12 % mais largas que as obtidas com elétrons monocromáticos de energia $E_0$.
    - $E_c$ é um parâmetro efetivo, não uma constante do material; quanto menor o valor, maior a atenuação. O padrão é 0,8 keV com a distribuição gaussiana de energia e 0,9 keV (provisório) com o histograma, ambos baseados nas larguras das bandas de um padrão experimental de Si a 20 kV (Si004).
    - Os valores calibrados dependem do material e das reflexões usadas (cerca de 0,43–0,71 keV para a botallackita). Para comparações quantitativas das larguras, recalibre $E_c$ se mudar a grade de energia ou profundidade, o método de síntese ou o critério de avaliação.
    - A caixa de seleção é mantida na próxima inicialização, mas $E_c$ não.
- **Camada amorfa superficial** : espessura (nm; 0 desativa a opção) de uma camada superficial não cristalina (óxido nativo, contaminação ou dano por polimento ou desbaste iônico). Supõe-se que os elétrons cuja fonte está na camada não formam bandas de Kikuchi e somam um fundo uniforme. A profundidade das fontes abaixo da camada é medida a partir da interface entre o cristal e a camada. O transporte de elétrons pela camada é aproximado com a composição e a densidade do cristal.
- **Ponderar pela resposta do fósforo** (ativo por padrão, E_dead = 2 keV) : pondera cada elétron Monte Carlo pelo rendimento luminoso de uma tela de fósforo, φ(E) = max(0, E − E_dead), em vez de contar cada elétron uma vez. Elétrons de maior energia saem da amostra inclinada mais para a frente, de modo que a ponderação reduz o gradiente de intensidade de cima para baixo do padrão (para Si a 20 kV de cerca de 2,5 para 1,7 ao longo do detector) e enfraquece ligeiramente os eixos de zona. Desligue para um detector direto que conta elétrons. E_dead é a energia da camada morta (limiar) do fósforo; valores típicos 0–3 keV para uma tela P43 com revestimento de alumínio.
- **Filtro de energia  E >** (keV, padrão 0 = desligado) : um filtro passa-alta de energia ideal em frente ao detector. Os elétrons com energia de saída menor ou igual ao limiar são excluídos. Um limiar maior ou igual à energia incidente desativa o filtro.
- **Distribuição de energia por histograma MC** (desligado por padrão) : usa o histograma Monte Carlo bruto da energia de saída em cada bin de direção. Quando desligada, usa-se uma gaussiana assimétrica, que pode subestimar o pico perto da energia do feixe por um fator de 2–3 e fazer as bandas parecerem mais largas. Quando ligada, o A(E) de **O contraste cai com a perda de energia** também é avaliado na energia de saída de cada elétron, e E_c muda para 0,9 keV, a menos que você o tenha editado.

As seis configurações de **Profundidade da fonte (MC)** a **Distribuição de energia por histograma MC** podem ser alteradas sem repetir o Monte Carlo nem reconstruir o master pattern.

---

## Padrão EBSD

![Padrão EBSD](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

O padrão EBSD (de bandas de Kikuchi) para a orientação atual do cristal. A barra acima dele controla o que é desenhado e como é copiado.

- **EBSD dinâmico** : projeta o master pattern construído sobre o detector; desmarcado, resta apenas o fundo.
- **Sobreposições** : desenha as linhas de Kikuchi, os índices e o contorno do detector configurados na aba **Sobreposições**.
- **Imagem experimental** : sobrepõe a imagem experimental carregada (veja abaixo).
- **Inverter E-D** : espelha o padrão e todas as suas sobreposições da esquerda para a direita. Desmarcado (padrão) é a vista do detector em direção à amostra; marque-o apenas se a sua imagem experimental tiver a quiralidade oposta.
- **Resolução** (mm/px) e **Tamanho (L×A)** (px) : resolução e tamanho da vista exibida.
- **Salvar** : salva o padrão em um arquivo, usando a faixa e a resolução selecionadas ao lado. O formato (PNG / TIFF / EMF / SVG / PDF) é escolhido na caixa de diálogo de salvamento. EMF, SVG e PDF mantêm as linhas de Kikuchi e os rótulos de índices como vetores.
    - **Pattern values (\*.csv)** grava as intensidades brutas na grade de pixels do detector. As suas linhas de cabeçalho `#` registram as condições (cristal, matriz e tamanho de pixel do detector, tensão, inclinações do detector e da amostra em graus, X/Y/Z do detector, …) e o mínimo e o máximo.
    - Um TIFF é gravado em escala de cinza de 16 bits quando a faixa é **Detector**, **EBSD dinâmico** está exibido e nenhuma imagem experimental está sobreposta. O padrão é mapeado linearmente do seu próprio mínimo–máximo para 0–65535 (a barra de status informa os dois valores), e as **Sobreposições** são omitidas. Use a exportação csv quando precisar de valores absolutos.
- **Copiar** : copia o padrão para a área de transferência, usando a faixa e o formato selecionados ao lado.
    - **Vista atual** copia a área exibida no momento (com o deslocamento e o zoom atuais); **Detector** copia apenas a área do detector, sem o contorno amarelo.
    - **emf** mantém as linhas de Kikuchi e os rótulos de índice como vetores; **bmp** rasteriza tudo.
    - Com **Ajustar à resolução do detector**, a cópia tem um pixel de imagem por pixel do detector. Com a opção desmarcada, usa-se a resolução da tela. Nos dois casos, se o lado maior ultrapassar 4096 px, a imagem é reduzida até esse limite.

### Imagem simulada

Até que o primeiro master pattern seja construído, a ponderação por BSE, a seleção de energia e profundidade e as configurações de brilho, contraste e cor ficam desativadas.

- **Com distribuições angulares/de energia de BSE** (ativado por padrão) : compõe o padrão por ponderação com a distribuição BSE (energia, profundidade, direção) em vez de mostrar uma única fatia.
- **Energia / Profundidade** : quando a opção acima está desligada, seleciona a fatia de energia/profundidade a ser exibida.
- **Brilho** (**Mín** / **Máx**), **Contraste**, **Polaridade**, **Cor** : o brilho define os pontos de preto e de branco como porcentagem da faixa de exibição. O contraste define a largura dessa faixa, mantendo o centro fixo: 0 é a faixa de intensidade do próprio padrão, −1 é dez vezes mais larga e +1, um décimo. A polaridade e a escala de cores também podem ser escolhidas.
- **Aplanar o fundo** (**FWHM**, px; desligado por padrão, 100 px) : subtrai do padrão uma cópia desfocada com uma gaussiana, removendo o fundo de variação lenta para comparar bandas e eixos de zona com um padrão experimental corrigido de fundo. A FWHM é dada em pixels do detector e não depende do zoom. Afeta a imagem exibida e a exportação PNG/TIFF; a exportação CSV mantém os valores brutos.

### Imagem experimental

![Imagem experimental](../assets/cap-pt-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Solte um arquivo de imagem EBSD (TIFF, PNG, BMP ou JPEG; TIFF de 16 bits é lido em profundidade total) em qualquer ponto da janela para carregá-lo como padrão experimental. Ele é desenhado sobre a área do detector, acima do padrão simulado e abaixo das linhas de Kikuchi. **Largura** e **Altura** do detector são definidas com o tamanho da imagem, de modo que um pixel do detector corresponda a um pixel da imagem (**Resolução** não é alterada).

- **Brilho** (**Mín** / **Máx**), **Contraste** : as mesmas configurações do [padrão simulado](#imagem-simulada), atuando somente sobre a imagem experimental.
- **Aplanar o fundo** (**FWHM**, px; desligado por padrão, 100 px) : a mesma correção de fundo do padrão simulado, aplicada à imagem experimental. Os controles de brilho passam então a atuar sobre os valores aplanados.
- **Ajustar à imagem** ajusta **Mín**, **Máx** e **Contraste** do padrão simulado para que os percentis 2 e 98 da sua distribuição de intensidades sejam exibidos nos mesmos tons de cinza que os da imagem experimental. A orientação não precisa coincidir, e alguns pixels brilhantes de eixos de zona ou valores discrepantes têm pouco efeito. **Polaridade**, **Cor** e as duas opções **Aplanar o fundo** permanecem inalteradas; antes de clicar no botão, aplique o aplanamento às duas imagens ou a nenhuma delas.
- **Opacidade** : opacidade da imagem sobreposta, de 0 (invisível) a 100 % (opaca).

A orientação pode ser procurada por um de dois mecanismos.

- **Busca Radon** compara modelos cinemáticos de bandas de Kikuchi com o mapa de Radon (detecção de retas) da imagem experimental. Funciona sem master pattern. Quando há um, os candidatos são classificados combinando a pontuação de Radon com a ZNCC robusta (correlação cruzada normalizada de média zero) em relação ao padrão simulado.
- **Busca por dicionário** gera padrões para uma grade de orientações a partir do master pattern, compara-os com a imagem experimental por ZNCC robusta e classifica os candidatos combinando a pontuação de Radon e a ZNCC. É preciso ter um master pattern.

**Procurar candidatos de orientação** executa o método selecionado e lista até 10 candidatos, do melhor para o pior. Se houver um master pattern, a orientação do melhor candidato é refinada adicionalmente por correlação de imagens. A imagem não precisa de correção do fundo: antes da busca e de **Calibrar geometria**, ela é dividida pelo seu fundo suave. A configuração **Aplanar o fundo** não afeta o resultado.

Com **+ geometria** ativado, a busca inclui também a posição do detector: X dentro de ±3 mm e Z dentro de ±12 mm; Y é ajustado nos melhores candidatos. Use quando a posição do detector puder estar errada em alguns mm. Requer um master pattern e demora muito mais. Ao selecionar um candidato, a posição do detector dele é aplicada junto com a orientação.

| Coluna | Significado |
|--------|-------------|
| **#** | Posição (0 = melhor) |
| **Score** | Valor *z* da evidência de bandas de Radon |
| **Bands** | Bandas coincidentes / bandas previstas no campo de visão (apenas na busca Radon, a busca por dicionário mostra 0/0) |
| **ZNCC** | Correlação com o padrão simulado |
| **Strong bands (hkl)** | Índices das bandas correspondidas (apenas busca Radon) |

**Clique em uma linha para aplicar a orientação a todo o programa**, incluindo o padrão simulado e todas as outras janelas.

### Seleção de eixos de zona {#zone-axis-picking}

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

A orientação também pode ser determinada a partir de interseções de bandas (eixos de zona) selecionadas manualmente na imagem experimental.

- **Eixo de zona** : ativa a seleção. Um clique duplo esquerdo no padrão adiciona um ponto. Um clique esquerdo seleciona, e <kbd>CTRL</kbd> + clique direito remove, o ponto a até 5 pixels de tela. O ponto selecionado fica em amarelo, os demais em ciano, e todos são numerados.
- **[u v w]** : o índice do eixo de zona do ponto selecionado. Deixe 0 0 0 para que a busca o atribua; digitar um índice restringe a busca (útil para cristais de baixa simetria e eixos de índices altos).
- **+ geometria** : otimiza o centro do detector (X, Y, Z, mm) junto com a orientação, minimizando o resíduo em pixels entre as posições previstas e selecionadas dos eixos de zona. Requer pelo menos 4 pontos atribuídos; ao selecionar um candidato, o centro do detector também é aplicado.
- **Procurar** : busca as orientações que explicam os eixos de zona selecionados. São necessários pelo menos 2 pontos, mas com dois podem restar vários candidatos; três costumam bastar. A tolerância angular é de 2°, com nova tentativa a 5° se nada for encontrado. Até 10 candidatos são escritos na mesma tabela de candidatos.
- **Limpar** : remove todos os pontos selecionados, os índices digitados e os candidatos da última busca por eixos de zona (sem desfazer). Carregar uma nova imagem experimental tem o mesmo efeito.

**Calibrar geometria** refina a geometria do detector — centro do padrão (PC) e distância do detector (DD) — alternadamente com a orientação, maximizando a ZNCC entre os padrões simulado e experimental. Requer o master pattern. A inclinação e o lado (+Y ou −Y) do detector são mantidos, e o resultado é gravado nos campos **Coordenadas do centro do detector** X/Y/Z. Se o deslocamento do centro do padrão durante a varredura do feixe no MEV for suficientemente pequeno, a calibração obtida no início do experimento pode ser usada em toda a série de imagens.

---

## Veja também

- [Trajetórias eletrônicas](8-electron-trajectory.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Apêndice A1. Sistemas de coordenadas](appendix/a1-coordinate-system/2-diffraction.md)
