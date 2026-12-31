# Visualizador de estrutura

O **Visualizador de estrutura** desenha a estrutura do cristal selecionado como uma imagem tridimensional usando OpenGL.

![Visualizador de estrutura](../assets/cap-pt-auto/FormStructureViewer.png)

---

## Atalhos de teclado e mouse

A visualização 3D principal usa a [navegação de visualização OpenGL](21-shortcuts.md) padrão do ReciPro. O arraste com o botão esquerdo atua de forma diferente nos dois pequenos gizmos: a caixa de **eixos do cristal** (canto inferior esquerdo) e a caixa de **direção da luz** (canto superior esquerdo).

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copiar a imagem renderizada para a área de transferência |
| Arraste com o botão esquerdo na visualização principal | Girar o modelo |
| Clique duplo com o botão esquerdo em um átomo | Mostrar as coordenadas do átomo clicado e as distâncias e os ângulos de ligação dos vizinhos ao seu redor (só os átomos exibidos podem ser selecionados) |
| Arraste com o botão direito para cima/baixo ou roda do mouse | Zoom |
| Arraste com o botão do meio | Deslocar |
| <kbd>CTRL</kbd> + arraste com o botão direito para cima/baixo | Alterar a distância da câmera (somente no modo de perspectiva) |
| <kbd>CTRL</kbd> + clique duplo com o botão direito | Alternar entre projeção ortográfica e perspectiva |
| Arraste com o botão esquerdo no gizmo de **eixos do cristal** | Girar o modelo (sem giro no plano) |
| Arraste com o botão esquerdo no gizmo de **luz** | Alterar a direção da iluminação |

<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de seta também giram o cristal (consulte a [janela principal](0-main-window.md#keyboard-mouse-shortcuts)).

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Área principal

A estrutura cristalina 3D, desenhada junto com o gizmo da direção da luz (canto superior esquerdo), o gizmo dos eixos do cristal (canto inferior esquerdo) e a legenda de átomos (à direita).

- **Tamanho (L×A)** (canto superior direito da janela): o tamanho em pixels da visualização 3-D. A janela é redimensionada de acordo, e as imagens salvas e copiadas têm esse tamanho.
- **ProjWidth**: a largura da visualização projetada em nm. Um valor menor aproxima o zoom; ele permanece sincronizado com o zoom por arraste com o botão direito / roda do mouse.

---

## Barra de menu

![Barra de menu](../assets/cap-pt-auto/FormStructureViewer.panelTop.menuStrip1.png)

### Menu Arquivo

| Item de menu | Descrição |
|--------------|-----------|
| Salvar imagem ▸ Imagem principal / Legenda / Eixos cristalinos / Direção da luz | Salvar a visualização principal, a legenda de átomos ou um dos gizmos como PNG |
| Copiar imagem para a área de transferência ▸ Imagem principal / Legenda / Eixos cristalinos / Direção da luz | Copiar a imagem (Ctrl+Shift+C copia a visualização principal) |
| Salvar vídeo ▸ Imagem principal / Eixos cristalinos | Salvar em MP4 um vídeo de rotação/translação da visualização principal ou do gizmo dos eixos cristalinos (velocidade, duração, fps, qualidade e assim por diante) |
| Exportar modelo 3D (3MF/STL/GLB)... | Exporta a estrutura exibida para impressão 3D ou visualização na tela. |

Menu **Ferramentas**: **Eu gosto do VESTA** (o mesmo que o botão *Como Vesta* da barra de ferramentas) e **Enable DDP** (mostra/oculta a opção *Dual Depth Peeling* em [Modo de transparência](#modo-de-transparência)).

Menu **Dicas de atalhos**: uma lista dos atalhos de teclado e mouse.

**Salvar vídeo** abre o diálogo de configuração de filme mostrado abaixo. Um filme pode girar a visualização, transladar o centro de projeção ou fazer ambos ao mesmo tempo — marque **Rotação** e/ou **Translação**:

- **Rotação**: gira a visualização a **Velocidade** (°/s; valores negativos invertem o sentido) em torno da **Projeção atual** (direção de inclinação escolhida com os botões de seta), de um **Índice de direção** [uvw] ou da normal de um **Plano reticular** (hkl). O eixo é tomado da orientação do cristal no momento em que **OK** é pressionado. Com os índices de Miller–Bravais ativados, quatro índices são usados apenas para **Plano reticular**.
- **Translação**: move o centro de projeção ao longo do **Índice de direção** [uvw] a **Velocidade** (períodos de rede por segundo). Aparece somente quando o diálogo é aberto a partir do Visualizador de estrutura e, enquanto estiver ativada, **Índice de direção** é o único modo de direção.

Defina a duração do filme (**Duração**), a taxa de quadros (**FPS**, 1–120), a qualidade do codificador (**Qualidade**, 1–100; valores maiores geram um arquivo maior) e o codec (**H264** / **H265**) e pressione **OK** para gerar um arquivo MP4. **Incluir quadro final** acrescenta um quadro extra em t = Duração. Atualmente, a lista de velocidade de codificação não tem efeito na codificação.

![Diálogo de configuração de filme](../assets/cap-pt-auto/FormMovie.png)

#### Exportar modelo 3D (3MF/STL/GLB)

Exporta a estrutura exibida para impressão 3D (3MF ou STL) ou visualização na tela (GLB). Só são exportados sólidos fechados: átomos (esferas e elipsoides), ligações (cilindros) e poliedros de coordenação. Os rótulos dos átomos, os planos delimitadores, os planos reticulares e os símbolos dos elementos de simetria não são exportados. A moldura da célula unitária é exportada como cilindros (com esferas nos vértices) somente quando você marca a opção abaixo. **Cortar objetos nos planos delimitadores** não é aplicado: os objetos que atravessam os planos delimitadores são exportados inteiros.

![Diálogo Exportar modelo 3D](../assets/cap-pt-auto/FormExport3DModel.png)

A parte superior do diálogo informa o número de objetos e triângulos e o tamanho real do modelo (**Tamanho do modelo**, nm).

**Escala** : como o tamanho de saída é decidido

- **Dimensão máxima** : escala o modelo automaticamente para que sua aresta mais longa (incluindo os cilindros da moldura da célula unitária e das armações de arestas dos poliedros) alcance o comprimento indicado (5–500 mm, 80 mm por padrão).
- **Escala fixa** : informe a escala (mm/nm) diretamente. Use para construir vários cristais na mesma escala e colocá-los lado a lado.
- A linha abaixo mostra a escala resultante e as dimensões de saída (**Tam. saída**, mm).

**Incluir** define os elementos do modelo exportado.

- **Átomos** / **Ligações** / **Poliedros** : só é possível selecionar os tipos exibidos no momento; um tipo desmarcado fica de fora da exportação, mas permanece na tela.
- **Poliedros: faces** / **arestas, Ø** : exporta os poliedros de coordenação como corpos maciços com faces ou como uma armação de arestas (cilindros mais esferas nos vértices, 2.0 mm (3MF/STL) por padrão) que deixa visíveis os átomos internos.
- **grade vazada: Ø barra / passo** : a armação de arestas mais uma grade de barras finas em cada face (diâmetro da barra 0.8–5.0 mm, 1.2 mm por padrão; passo 1.5–20 mm, 5.0 mm por padrão).
- **Arestas da célula (cil.), Ø** : inclui a moldura da célula unitária, substituída por cilindros do diâmetro indicado (2.4 mm (3MF/STL) por padrão). Esta caixa vem marcada por padrão sempre que a moldura da célula é exibida.

**Imprimibilidade** : adequação à impressão

- **Engrossar ligações sob** : ligações mais finas que o diâmetro indicado (1.2 mm por padrão) na saída são engrossadas até esse diâmetro, para que não quebrem. Se a opção estiver desligada e uma ligação for fina demais, aparece um aviso em vermelho.

**Formato** : formato de arquivo

- **STL (cor única)** : um STL binário de cor única.
- **3MF (colorido por elemento)** : 3MF com as peças coloridas por elemento; os nomes das cores trazem os nomes dos elementos.
- **GLB** : modelo glTF com cores e transparência, exportado na orientação atual para uso no PowerPoint, na web ou em realidade aumentada. As opções de **Imprimibilidade** ficam desativadas. Ao selecionar GLB, os diâmetros padrão das arestas da célula e dos poliedros passam a 0,6 mm cada; os valores que você digitou são mantidos.

**Salvar...** pede o nome do arquivo. Após a exportação, a contagem de triângulos, as dimensões de saída e a escala são registradas na caixa de informações no canto inferior esquerdo.

---

## Menu de abas

### Limites definidos pela célula

Especifica o intervalo de desenho do cristal. Os botões de opção na parte superior alternam entre dois modos.

![Aba Limites](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

O intervalo de desenho é dado em coordenadas fracionárias ao longo de *a*, *b* e *c* (1 = uma célula unitária).

- **Centro**: deslocamento do centro do intervalo de desenho a partir do [centro de projeção](#centro-de-projeção) (valores positivos o movem em direção a +*a*, +*b*, +*c*). O intervalo desenhado é (centro de projeção + **Centro**) ± o valor de **Intervalo (±)**.
- **Intervalo (±)**: meia largura do intervalo de desenho. Por exemplo, 0,5 desenha uma célula unitária ao longo desse eixo.
- **Botões de predefinição** à direita fornecem valores usados com frequência (por exemplo, célula 1×1×1, célula 2×2×2).

### Limites definidos por planos cristalinos

![Limites por planos cristalinos](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

A área de desenho é delimitada por um conjunto de planos cristalinos. Se os planos não definirem uma região fechada, o ReciPro acrescenta um poliedro quase esférico centrado no [centro de projeção](#centro-de-projeção) para fechá-la.

#### Lista de limites

Todos os planos delimitadores registrados para o cristal atual. Use **Adicionar / Substituir / Excluir** para manipular a lista; a caixa de seleção mais à esquerda desativa temporariamente um plano.

> Para salvar as alterações na lista de cristais, você também deve pressionar **Adicionar** ou **Substituir** na **Janela principal**. Caso contrário, elas se perdem quando você selecionar novamente um cristal na janela principal. Isso também vale para alterações de átomos e ligações.

#### Índices H k l

Define o plano delimitador por seu índice de Miller. A caixa de seleção inclui planos cristalograficamente equivalentes gerados a partir do (*hkl*) selecionado.

#### Distância ao centro de proj.

A distância do [centro de projeção](#centro-de-projeção) (e não da origem da célula) ao plano delimitador, inserida como múltiplo da distância interplanar (*d*-spacing) do (*hkl*) selecionado (caixa **d×**) ou em Å (a caixa entre parênteses); as duas caixas estão vinculadas. Cada plano fica no lado +**g** do centro de projeção (no sentido da sua normal (*hkl*)), e é desenhado o lado que contém o centro.

- **Translação** (Å): move toda a região delimitada pelos planos nesse valor ao longo da normal do (*hkl*) especificado (valores positivos em direção a +**g**). Também funciona com um único plano.
- **Dist. máx. (centro proj.)** (Å): raio do poliedro acrescentado quando os planos não delimitam uma região (veja acima).
- **Atualizar imediatamente**: aplica as edições do plano selecionado sem pressionar **Substituir**.

#### Mostrar planos / Opacidade

Mostra ou oculta os próprios planos delimitadores e define a sua **Opacidade** de 0 (totalmente transparente) a 1 (totalmente opaco).

#### Cortar objetos nos planos delimitadores

Se marcado, somente o interior dos limites é renderizado; átomos, ligações e poliedros que cruzam os limites são recortados.

#### Ocultar átomos

Desative o botão **Átomos** da barra de ferramentas. As ligações e os poliedros também desaparecem, o que é útil quando apenas a célula ou os planos reticulares precisam ser mostrados.

### Átomos

![Aba Átomos](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Define os átomos e como eles são desenhados.

#### Lista de átomos

A lista de átomos no cristal. Use **Adicionar / Substituir / Excluir** para manipular a lista; a caixa de seleção mais à esquerda oculta temporariamente um átomo. Salve as alterações como descrito em [Lista de limites](#lista-de-limites).

#### Elemento e posição

- **Rótulo**: rótulo de texto livre para o átomo (usado em legendas e tooltips).
- **Elemento**: elemento químico / estado de ionização.
- **X, Y, Z**: coordenadas fracionárias. Números reais entre 0 e 1, ou frações como `1/2` ou `2/3`.
- **Occ**: ocupação, um número real entre 0 e 1.

#### Deslocamento da origem

![Deslocamento da origem](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Desloca cada átomo pelo mesmo deslocamento fracionário. Pressione um botão de predefinição (por exemplo, para alternar entre as escolhas de origem 1 / 2 do mesmo grupo espacial) ou insira (Δx, Δy, Δz) e pressione **Aplicar deslocamento personalizado**.

#### Aparência

![Aparência](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Raio, cor e material por átomo.

- **Raio**: raio atômico desenhado.
- **Cor**: cor da superfície.
- **Material**: propriedades de textura / material usadas pelo shader OpenGL.
- **Aplicar ao mesmo elemento** copia o raio, a cor, o material e a visibilidade do rótulo do átomo atual para todos os átomos do mesmo elemento.

### Ligações e poliedros

![Aba Ligações](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Define as ligações e os poliedros de coordenação.

#### Lista de ligações

Todas as regras de ligação/poliedro registradas para o cristal. Use **Adicionar / Substituir / Excluir**; a caixa de seleção mais à esquerda desativa temporariamente uma entrada. Salve as alterações como descrito em [Lista de limites](#lista-de-limites).

#### Propriedade da ligação

- **Mostrar ligações**: desenha as ligações desta regra (a caixa de seleção acima das configurações da ligação).
- **Átomos de ligação** **(centro)** - **(vértice)**: espécies de elemento nas duas extremidades da ligação; para um poliedro, o átomo central e os átomos dos vértices.
- **Comprimento entre** … **-** … (Å): limites inferior e superior do comprimento de ligação.
- **Raio** (Å): espessura desenhada da ligação (raio do cilindro).
- **Opacidade**: opacidade da ligação (0 = transparente, 1 = opaco).

#### Propriedade do poliedro

- **Mostrar poliedro**: quando marcado, o poliedro definido pela ligação atual é desenhado (somente se o conjunto centro/vértice for geometricamente válido).
- **Mostrar ligações internas**: com **Mostrar poliedro** ativado, desenha as ligações do centro aos vértices (elas também exigem **Mostrar ligações**).
- **Mostrar átomo central**: mostra/oculta o átomo central.
- **Mostrar átomos de vértice**: mostra/oculta os átomos dos vértices. Um átomo central ou de vértice oculto ainda é desenhado quando outro poliedro exibido o mostra, ou quando ele termina uma ligação de uma definição sem poliedro.
- **Opacidade**: opacidade das faces (0 = transparente, 1 = opaco).
- **Mostrar arestas**: desenha as arestas que conectam os vértices.
- **Largura**: largura de linha das arestas em pixels (1–5). Valores abaixo de 1 salvos por versões antigas são desenhados com 1 px.
- As ligações assumem as cores dos átomos das suas duas extremidades e os poliedros a cor do seu átomo central (as cores dos átomos são definidas na aba [Átomos](#átomos)).

### Célula unitária

![Aba Célula unitária](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Translação

Desloca a origem da célula unitária desenhada em relação à origem do cristal, em coordenadas fracionárias; valores positivos a movem em direção a +*a*, +*b*, +*c*. Definir o [centro de projeção](#centro-de-projeção) como $(x, y, z)$ define a translação como $(x-0.5,\ y-0.5,\ z-0.5)$.

#### Mostrar plano da célula

Desenha as seis faces que delimitam a célula unitária.

#### Mostrar aresta da célula

Desenha as arestas da célula unitária.

**Mostrar célula unitária** (= o botão *Célula unitária* da barra de ferramentas) liga/desliga a célula inteira. As cores das faces e das arestas podem ser definidas de uma vez para **Todos os planos** / **Todas as arestas** ou para **Cada plano** / **Cada aresta** (*a*, *b*, *c* separadamente); **Largura da aresta** define a espessura da linha e **Opacidade** a opacidade das faces.

#### Mostrar subcélula

Desenha linhas de grade que dividem a célula no número de partes indicado nas caixas **a**, **b**, **c** (1–10 cada), nas faces e no interior da célula. As linhas usam a cor das arestas, metade da largura da aresta (no mínimo 1 px) e opacidade 0,5, e são exibidas independentemente de **Mostrar aresta da célula**. Não são incluídas na exportação do modelo 3D.

### Planos reticulares

![Aba Planos reticulares](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Desenha planos reticulares dados pelo seu índice de Miller.

#### Índices H k l

Especifica o plano reticular por seu índice de Miller. A caixa de seleção inclui os planos cristalograficamente equivalentes.

#### Translação

Desloca os planos reticulares desenhados ao longo da sua normal por uma fração da distância interplanar *d* (**× d**, −0,5 a 0,5); valores positivos os movem no sentido da normal unitária **g** (os planos ficam em **g**·**r** = (*m* + T)*d*). Os valores salvos em listas de cristais por versões anteriores são desenhados do lado oposto (0 e ±0,5 têm a mesma aparência). É desenhado um plano a cada *d* dentro do intervalo de desenho. Os planos estão fixos à rede cristalina: em 0 passam pelos pontos da rede e se movem com a estrutura quando o [centro de projeção](#centro-de-projeção) muda.

### Coordenação

![Aba Coordenação](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Mostra os átomos que coordenam um átomo escolhido.

#### Tabela (lado esquerdo)

As espécies e as distâncias dos átomos em torno do átomo-alvo, que é selecionado no menu suspenso acima da tabela.

#### Gráfico (lado direito)

Histograma dos dados da tabela. Ajuste **Meia-largura** (a meia largura *w* de cada barra, que cobre *d* ± *w*) até que as barras separem as camadas de coordenação; isso fornece uma estimativa visual do número de coordenação.

### Informação

![Aba Informação](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Registro de renderização (tempo de quadro, informações da GPU) e informações básicas sobre o átomo selecionado.

### Projeção

![Aba Projeção](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Projeção

- **Orthographic**: projeção paralela (ponto de vista no infinito).
- **Perspective**: a distância do ponto de vista é definida pelo controle deslizante.

#### Atenuação por profundidade

Esmaece objetos distantes em direção à **cor de fundo** (**Atenuação de profundidade**). Objetos mais próximos que **Próximo** mantêm sua própria cor, objetos mais distantes que **Distante** assumem a cor de fundo, e os intermediários são interpolados linearmente (a opacidade não muda). **Próximo** e **Distante** são dados em Å.

#### Centro de projeção

Define o centro da projeção nas coordenadas especificadas. Ative **Personalizado** para inserir coordenadas arbitrárias (−1 a 1). Um filme de **Translação** (veja o [Menu Arquivo](#menu-arquivo)) controla esses valores automaticamente e reduz cada coordenada ao intervalo de −0.5 a +0.5.

#### Qualidade de renderização

Subdivisão da malha e antisserrilhamento. Maior qualidade é mais lenta.

#### Modo de transparência

Algoritmo usado para átomos e poliedros translúcidos.

- **Aproximado (Z depth sorting, OpenGL 4.1+)**: rápido, mas pode ser impreciso quando muitos objetos translúcidos se sobrepõem.
- **Alta qualidade (dual depth peeling, OpenGL 4.1+)**: transparência independente da ordem. Exibido apenas quando **Ferramentas ▸ Enable DDP** está ativado (ativado por padrão quando o PPLL não está disponível). O número de passes de *peeling* segue a configuração de [Qualidade de renderização](#qualidade-de-renderização).
- **Alta qualidade (per-pixel linked list, OpenGL 4.3+)**: transparência exata independente da ordem, calculada para cada pixel. Exibido apenas quando a GPU suporta OpenGL 4.3. Lenta; recomenda-se uma GPU dedicada.

### Elementos de simetria

Desenha os elementos de simetria do grupo espacial sobre o modelo 3D. Cada classe pode ser mostrada/ocultada de forma independente:

- **Eixos de simetria**: **Rotações**, **Helicoidais**, **Rotoinversões**
- **Planos**: **Espelhos**, **Deslizamentos**
- **Centros de inversão**

**Mostrar elementos de simetria** (= o botão **Elem. sim.** da barra de ferramentas) liga/desliga todos eles. Para cada grupo você pode ajustar o tamanho do símbolo (%) e a cor e, para os eixos e os planos, também a largura da linha.

### Diversos

![Aba Diversos](../assets/cap-pt-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Controles acessórios**: os tamanhos de exibição da esfera de luz, dos eixos e da legenda. **Agrupar por elemento** alterna a exibição da legenda.
- **Átomos ligados**: **Mostrar átomos ligados mesmo que estejam fora dos limites** também desenha átomos fora do intervalo de desenho quando estão ligados a átomos dentro dele.
- **Rótulo**: configurações dos rótulos dos átomos na vista 3-D — **Mostrar rótulo**, **Tamanho da fonte**, **Borda branca** e a cor dos rótulos (**Usar cor do material** ou **Usar cor fixa**). Clicar numa entrada da legenda de átomos alterna individualmente os rótulos desse átomo (ou elemento, com **Agrupar por elemento**).

---

## Barra de ferramentas

![Barra de ferramentas](../assets/cap-pt-auto/FormStructureViewer.toolStrip1.png)

| Botão | Descrição |
|--------|-------------|
| Eixos | Mostrar orientação dos eixos (tamanho = constante de rede) |
| Luz | Definir direção da luz |
| Legenda | Legenda de átomos |
| Átomos | Mostrar/ocultar os átomos; ocultá-los também oculta as ligações, os poliedros e os rótulos |
| Rótulos | Alternar rótulos de átomos |
| Célula unitária | Mostra ou oculta toda a célula unitária, inclusive faces, arestas e subcélulas. |
| Elem. sim. | Alternar os elementos de simetria |
| Redefinir rotação | Retornar à orientação inicial |
| Como Vesta | Mudar para uma aparência no estilo VESTA: as cores e os raios dos átomos são redefinidos e a lista de ligações é **substituída** pelas ligações padrão |

---

## Veja também

- [Janela principal](0-main-window.md)
- [Banco de dados de cristais](1-crystal-database.md)
- [Informação de simetria](2-symmetry-information.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Atalhos de teclado e mouse](21-shortcuts.md)
