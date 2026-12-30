# Informação de simetria

A **Informação de simetria** exibe os detalhes do grupo espacial do cristal selecionado, com diagramas dos elementos de simetria e das posições gerais no estilo das *International Tables for Crystallography* Vol. A.

![Informação de simetria](../assets/cap-pt-auto/FormSymmetryInformation.png)

A janela é dividida em uma área de identidade do grupo espacial (canto superior esquerdo), uma área de cálculo/tabelas com abas (canto superior direito) e dois diagramas esquemáticos (parte inferior).

!!! tip "Teoria da simetria (Apêndice A4)"
    Como ler os símbolos dos grupos espaciais e os diagramas, os termos da aba **Propriedades** e as relações grupo–subgrupo mostradas por **Relações de grupo...** são explicados no **[Apêndice A4. Simetria e grupos espaciais](appendix/a4-symmetry-space-groups/index.md)**.

---

## Atalhos de teclado e mouse

Esta janela não possui combinações especiais de teclas ou mouse. <kbd>F1</kbd> abre esta página do manual.

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para ver todas as janelas de uma só vez.

---

## Identidade do grupo espacial

O painel superior esquerdo lista, para o grupo espacial atual:

- **Número** (1–230) e o índice da configuração (*setting*)
- **Sistema cristalino**
- **Grupo pontual** : símbolos de Hermann–Mauguin (HM) e de Schoenflies (SF)
- **Grupo espacial** : símbolo HM curto, símbolo HM completo, símbolo SF e **símbolo Hall**

---

## Cálculo geométrico

![Cálculo geométrico](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageGeometrics.png)

Insira dois planos cristalinos \((h_1, k_1, l_1)\), \((h_2, k_2, l_2)\) ou dois índices de direção \([u_1, v_1, w_1]\), \([u_2, v_2, w_2]\) para obter (comprimentos em Å, ângulos em graus):

- a distância interplanar de cada plano e o comprimento do vetor da rede de cada direção,
- o ângulo entre os dois planos (ou os dois eixos),
- o ângulo entre a normal do plano 1 e o eixo 1, e entre a normal do plano 2 e o eixo 2 (90° quando o eixo está contido no plano),
- **O eixo paralelo a ambos os planos** (o eixo de zona [*uvw*] dos dois planos) e **O plano que contém ambos os eixos** (o plano (*hkl*) que contém os dois eixos). Os sinais seguem [*uvw*] = (*h*₁*k*₁*l*₁) × (*h*₂*k*₂*l*₂) e (*hkl*) = [*u*₁*v*₁*w*₁] × [*u*₂*v*₂*w*₂].

---

## Posições de Wyckoff

![Posições de Wyckoff](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageWyckoff.png)

Lista cada posição de Wyckoff com sua multiplicidade (**Mult.**), sua letra de Wyckoff (**Letra Wyck.**), sua simetria de sítio (**Sim. sítio**) e **Coordenadas** (até quatro por linha; listas mais longas continuam nas linhas seguintes). A primeira entrada (a de maior multiplicidade) é a posição geral. Para redes centradas, as translações de centragem são mostradas na linha de cabeçalho; para grupos R em eixos hexagonais, são as da configuração obversa, (0,0,0)+, (2/3,1/3,1/3)+ e (1/3,2/3,2/3)+.

---

## Condições

![Condições](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageConditions.png)

As condições de reflexão decorrentes da centragem da rede, dos eixos helicoidais e dos planos de deslizamento. Cada linha tem três colunas: **Índices** (a classe de reflexões, p. ex. $hkl$, $h0l$, $00l$), **Condição** (p. ex. $h+k=2n$) e **Elemento** (a centragem da rede ou o elemento de simetria responsável). *No Condition* é exibido quando não há nenhuma.

---

## Operações

![Operações](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageOperations.png)

Lista cada operação de simetria da posição geral (incluindo as translações de centragem da rede) como um tripleto de coordenadas, um símbolo de Seitz e um tipo geométrico (p. ex. *"3-fold rotation"*, *"c-glide plane"*, *"screw axis"*). **Copiar (CIF)** copia a lista completa para a área de transferência como um loop CIF `_space_group_symop_operation_xyz`.

→ Veja o **[Apêndice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#operações-de-simetria-aba-operações)** para saber como ler essas três notações.

---

## Propriedades

![Propriedades](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageProperties.png)

Mostra a classificação de teoria de grupos do grupo espacial atual (multiplicidade da posição geral, ordem do grupo pontual, centrossimétrico, Sohncke, simórfico, direção polar, par enantiomorfo, família cristalina/sistema reticular/tipo de Bravais, classe cristalina aritmética, simetria de Patterson) e as propriedades físicas permitidas por sua simetria (piroelétrico/ferroelétrico, piezoelétrico, geração de segundo harmônico, atividade óptica).

→ Veja o **[Apêndice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#classificação-segundo-a-teoria-de-grupos-aba-propriedades)** para o significado de cada termo.

---

## Configurações

![Configurações](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageSettings.png)

Lista todas as configurações de origem/eixos com o mesmo número IT do grupo espacial atual, com seus símbolos HM e Hall; a configuração atual é marcada. Selecionar uma linha não altera o cristal.

---

## Diagramas dos elementos de simetria e das posições gerais

![Diagramas dos elementos de simetria e das posições gerais](../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

- **Elementos de simetria (à esquerda)**: eixos de rotação/parafuso, planos de espelho/deslizamento e centros de inversão/pontos de rotoinversão são desenhados com os símbolos gráficos convencionais.
    - Para a rede \(F\) do sistema cúbico, apenas o quarto superior esquerdo da célula projetada é mostrado (consulte o [Apêndice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-element-diagram)).
    - Os elementos de simetria também podem ser desenhados sobre o modelo 3D no [Visualizador de estrutura](5-structure-viewer.md).
- **Posições gerais (à direita)**: as posições gerais equivalentes são plotadas como círculos (uma vírgula denota uma imagem espelhada), cada um anotado com sua altura ao longo do eixo de projeção (`+`, `−`, `½+`, …; veja o [Apêndice A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)).
    - O ponto de teste $(x,y,z)$ é definido com as caixas **a** / **b** / **c** ao lado do botão **Copiar** (intervalo de −1 a 1, passo 0,01). Ele volta ao valor padrão do grupo pontual sempre que o grupo pontual muda.
    - Para o sistema cúbico, linhas auxiliares conectam os três círculos relacionados por um eixo de rotação de ordem três.

Controles (o painel **Opções** na parte inferior da janela e o botão **Copiar** acima de cada diagrama):

- **Direção** (`a` / `b` / `c`) : o eixo cristalino ao longo do qual projetar. Só pode ser escolhida para grupos espaciais ortorrômbicos (padrão `c`); os grupos monoclínicos usam o eixo único, e todos os outros sistemas cristalinos, `c`.
- **Copiar** : copia cada diagrama para a área de transferência no formato selecionado com **Formato de cópia** (**emf** vetorial / **bmp** rasterizado); o emf pode ser desagrupado e editado no PowerPoint.
- **Relações de grupo...** abre um navegador dos subgrupos maximais e supergrupos minimais do grupo espacial atual ([Apêndice A4.2](appendix/a4-symmetry-space-groups/group-subgroup-relations.md)).

---

## Veja também

- [Banco de dados de cristais](1-crystal-database.md)
- [Visualizador de estrutura](5-structure-viewer.md)
- [Estereonete](6-stereonet.md)
- [Geometria de rotação](4-rotation-geometry.md)
- [Janela principal](0-main-window.md)
- [Apêndice A4. Simetria e grupos espaciais](appendix/a4-symmetry-space-groups/index.md)
