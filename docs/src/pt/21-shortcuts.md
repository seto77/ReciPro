# Atalhos de teclado e mouse

O ReciPro associa muitas funções a **combinações de teclas** e a **botões do mouse combinados com teclas modificadoras** — coisas que não ficam visíveis em um botão ou em um menu. Esta página reúne todas elas em um só lugar. A página de cada janela também repete seus atalhos perto do início.

<kbd>F1</kbd> funciona em **todas** as janelas e abre a página correspondente deste manual on-line.

---

## Inicialização, rotação do cristal e captura da interface

A [janela principal](0-main-window.md) registra os atalhos de rotação do cristal. Eles também funcionam quando o foco está no Visualizador de Estrutura, no Estereonete, no Simulador de Difração ou no Spot ID v1.

| Atalho | Ação |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de seta | Girar o cristal um passo nessa direção (mantenha duas setas para uma diagonal) |
| Manter <kbd>CTRL</kbd> pressionado enquanto o ReciPro inicia | Iniciar com o OpenGL desativado (recuperação para problemas gráficos; apenas nesta execução, não é salvo) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> (qualquer janela) | Abrir a ferramenta (experimental) de captura da GUI para a janela ativa |

### Caixas de entrada numérica

A maioria dos campos numéricos de todas as janelas se comporta da mesma maneira.

| Atalho | Ação |
|----------|--------|
| <kbd>↑</kbd> / <kbd>↓</kbd> (campo em foco, botões giratórios exibidos) | Aumentar / diminuir o valor em um passo, exatamente como os botões giratórios |
| <kbd>ENTER</kbd> | Confirmar o valor digitado |
| <kbd>SHIFT</kbd>+<kbd>ENTER</kbd> ou <kbd>CTRL</kbd>+<kbd>ENTER</kbd> | Avaliar a expressão aritmética digitada e substituí-la pelo resultado |

---

## Modelos de interação compartilhados

Quase toda visualização interativa no ReciPro pertence a uma de três famílias. Conhecer a família já indica o comportamento de arrastar/zoom sem precisar memorizar cada janela.

### Visualizações 3-D OpenGL { #3d }

Usadas pelo [Visualizador de estrutura](5-structure-viewer.md), pela [Geometria de rotação](4-rotation-geometry.md), pela esfera 3-D da [Estereonete](6-stereonet.md), pelas [Trajetórias eletrônicas](8-electron-trajectory.md) e pelas visualizações de geometria / master pattern do [EBSD](12-ebsd-simulation.md).

| Ação | Resultado |
|--------|--------|
| Arrastar com o botão esquerdo | Girar — trackball perto do centro, rolagem no plano perto da borda |
| Arrastar com o botão direito para cima/baixo, ou roda do mouse | Zoom |
| Arrastar com o botão do meio | Deslocar (somente onde estiver habilitado) |
| <kbd>CTRL</kbd> + arrastar com o botão direito para cima/baixo | Alterar a distância da câmera (somente no modo perspectiva) |
| <kbd>CTRL</kbd> + clique duplo direito | Alternar entre projeção ortográfica / perspectiva |

Janelas individuais podem desativar o deslocamento ou o zoom (por exemplo, nas Trajetórias eletrônicas e nas visualizações 3-D do EBSD o deslocamento está desativado).

### Visualizações de padrão de difração { #pattern }

Esses controles se aplicam ao padrão do [Simulador de Difração](7-diffraction-simulator/index.md), ao padrão de Kikuchi do [EBSD](12-ebsd-simulation.md) e ao [Estereonete](6-stereonet.md) 2D. **Arrastar gira o próprio cristal** e atualiza todas as janelas vinculadas. Na vista 3D principal do Visualizador de Estrutura, arrastar com o botão esquerdo também altera a orientação do cristal.

| Ação | Resultado |
|--------|--------|
| Arrastar com o botão esquerdo perto do centro | Inclinar o cristal |
| Arrastar com o botão esquerdo na área externa | Girar o cristal em torno do eixo de visão/feixe |
| Roda do mouse para cima / baixo | Ampliar (×2) / reduzir (×1/2) o zoom no cursor |
| Clique direito | Reduzir o zoom (×1/1.2) |
| Arrastar uma caixa com o botão direito | Ampliar o zoom na região selecionada |
| Arrastar com o botão do meio | Deslocar |

<!-- 261124Cl 作者の決定: ステレオネットと EBSD の菊池パターンにもホイールズームを付け、右クリックの縮小率を全表示で 1/1.2 に揃えた -->O padrão do Simulador de Difração, o Estereonete e o padrão de Kikuchi do EBSD permitem aplicar zoom com a roda do mouse. Em geral, o centro passa para a posição do cursor. No Simulador de Difração, o centro permanece fixo se **Fixar** estiver marcada. As teclas <kbd>+</kbd> e <kbd>-</kbd> não controlam o zoom.

### Visualizações de imagem { #image }

Usadas pelos painéis de resultado do [HRTEM/STEM](9-hrtem-stem-simulator/index.md), pela imagem do [Spot ID v2](11-spot-id-v2.md) e pelo master pattern 2-D do [EBSD](12-ebsd-simulation.md).

| Ação | Resultado |
|--------|--------|
| Arrastar com o botão esquerdo / Arrastar com o botão do meio | Deslocar |
| Roda do mouse para cima / baixo | Ampliar (×2) / reduzir (×1/2) o zoom no cursor |
| Arrastar uma caixa com o botão direito | Ampliar o zoom na região selecionada |
| Clique direito / clique duplo direito | Reduzir o zoom (×1/1.2) |

---

## Referência por janela

### 0. Janela principal
[Abrir página →](0-main-window.md) · além dos atalhos de inicialização, rotação do cristal e captura da interface descritos acima.

| Atalho | Ação |
|----------|--------|
| Arrastar com o botão esquerdo o widget de orientação (canto inferior esquerdo) | Girar o cristal |
| Clique duplo direito no widget de orientação | Copiar a imagem do widget para a área de transferência |
| Clique único / clique duplo em um botão de função | Alternar essa janela / forçá-la para a frente |
| Clique direito em um cristal na lista | Menu de contexto (Renomear / Exportar como CIF / Duplicar / Excluir) |
| Clique duplo no rótulo do índice do eixo de zona (`[u v w]`) | Mostrar / ocultar a caixa de max-UVW |
| Soltar um arquivo | Carregar uma lista de cristais (`.xml`, `.out`) ou um cristal (`.cif`, `.amc`) <!-- 261105Cl 監査: .cdb2 を外した (ドロップを受け付けない) --> |

### 1. Banco de dados de cristais
[Abrir página →](1-crystal-database.md)

| Atalho | Ação |
|----------|--------|
| <kbd>ENTER</kbd> em um campo de busca | Executar a busca |
| Clique em uma linha de resultado | Carregar esse cristal |
| Clique em um elemento no pop-up **Tabela periódica** | Percorrer seu filtro: *pode ou não incluir* → *deve incluir* → *deve excluir* |

### 2. Informação de simetria · 3. Interação do feixe
A Informação de simetria não tem combinações especiais de tecla/mouse. Na Interação do feixe, além de <kbd>F1</kbd> e dos botões **Copiar**, o cursor vertical no gráfico **Fatores de dispersão** pode ser arrastado para ler o valor de cada elemento.
[Simetria →](2-symmetry-information.md) · [Interação do feixe →](3-beam-interaction.md)

### 4. Geometria de rotação
[Abrir página →](4-rotation-geometry.md) — seis [visualizações 3-D](#3d) **vinculadas**; girar qualquer uma gira todas as seis em conjunto. As pequenas visualizações *Axes* / *Objects* têm zoom e deslocamento desativados.

### 5. Visualizador de estrutura
[Abrir página →](5-structure-viewer.md) — a visualização principal é uma [visualização 3-D](#3d).

| Atalho | Ação |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copiar a imagem renderizada para a área de transferência |
| Clique duplo esquerdo em um átomo | Mostrar coordenadas, distâncias aos átomos próximos e ângulos de ligação |
| Arrastar com o botão esquerdo o gizmo de eixos cristalinos | Girar o modelo (sem rotação no plano) |
| Arrastar com o botão esquerdo o gizmo de luz | Alterar a direção da iluminação |

### 6. Estereonete
[Abrir página →](6-stereonet.md) — a rede 2-D é uma [visualização de padrão de difração](#pattern); a esfera 3-D opcional é uma [visualização 3-D](#3d).

| Atalho | Ação |
|----------|--------|
| Clique duplo esquerdo na rede | Alternar entre projeção **Planos** e **Eixos** |
| Mover o mouse sobre a rede | Ler o (hkl)/[uvw] sob o cursor |

### 7. Simulador de difração
[Abrir página →](7-diffraction-simulator/index.md) — o padrão é uma [visualização de padrão de difração](#pattern).

| Atalho | Ação |
|----------|--------|
| Roda do mouse para cima / baixo | Ampliar (×2) / reduzir (×1/2) o zoom, recentrando a visualização na posição do cursor (no centro fixo quando a caixa **Fixar** do centro está marcada) |
| Clique duplo esquerdo em um ponto | Mostrar detalhes da reflexão (índice, *d*, fator de estrutura, erro de excitação) |
| <kbd>CTRL</kbd> + arrastar com o botão do meio | Mover o centro do detector (quando a área do detector é exibida) |
| Clique duplo direito na barra de status | Copiar um resumo em texto das configurações atuais |
| Clique duplo direito em um botão de camada ativo (Spots / Kikuchi / Debye / Scale) | Fazer essa camada piscar |
| Clique duplo esquerdo na estereonete — janela **Simulação de suporte TEM** | Definir a inclinação do suporte para esse ponto |
| Teclas de seta — janela **Simulação de suporte TEM** | Avançar a inclinação do suporte em passos (marque **Ativar teclas de seta** antes; funciona somente enquanto a janela do suporte estiver ativa) <!-- 261106Cl 作者の決定 D25 --> |
| Soltar `.prm` / imagem — **Geometria do detector**, ou `.txt` — **Compressão dinâmica** | Carregar esses dados |

### 8. Trajetórias eletrônicas
[Abrir página →](8-electron-trajectory.md) — uma [visualização 3-D](#3d) com o deslocamento desativado.

### 9. Simulador HRTEM / STEM
[Abrir página →](9-hrtem-stem-simulator/index.md) — os painéis de resultado são [visualizações de imagem](#image) e deslocam/dão zoom em conjunto.

| Atalho | Ação |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>C</kbd> (grade de imagens em foco) | Copiar a(s) imagem(ns) para a área de transferência como metarquivo |
| <kbd>CTRL</kbd> + arrastar uma caixa com o botão direito | Selecionar uma área retangular |
| Clique duplo esquerdo em um painel | Maximizar esse painel / restaurar a grade (layouts de múltiplos painéis) |

### 10. Spot ID v1
[Abrir página →](10-spot-id.md) — não há visualização de imagem (a geometria das reflexões é inserida numericamente).

| Atalho | Ação |
|----------|--------|
| Clique duplo em uma linha da lista de resultados | Selecionar esse cristal e girá-lo para o eixo de zona correspondente |

### 11. Spot ID v2
[Abrir página →](11-spot-id-v2.md) — a imagem é uma [visualização de imagem](#image) com edição de pontos por cima.

| Atalho | Ação |
|----------|--------|
| Clique duplo esquerdo na imagem | Adicionar um ponto (ajustado ao pico) |
| <kbd>CTRL</kbd> + clique duplo esquerdo | Adicionar um ponto e marcá-lo como feixe direto (000) |
| Clique esquerdo em um ponto | Selecionar o ponto mais próximo |
| <kbd>CTRL</kbd> + clique direito em um ponto | Excluir o ponto mais próximo |
| <kbd>CTRL</kbd> + teclas de seta | Deslocar o ponto selecionado em um pixel da tela |
| Manter <kbd>SHIFT</kbd> pressionada e clicar com o botão esquerdo em três spots em sequência | Mede o ângulo na imagem (extremo → vértice → extremo). Para apagar a medição, mantenha <kbd>SHIFT</kbd> pressionada e clique fora dos spots ou pressione <kbd>ESC</kbd>. |
| Clique duplo no cabeçalho da linha de um ponto | Dar zoom nesse ponto (×2) |

### 12. Simulação EBSD
[Abrir página →](12-ebsd-simulation.md) — o padrão de Kikuchi é uma [visualização de padrão de difração](#pattern); as visualizações 3-D são [visualizações 3-D](#3d) (deslocamento desativado); o master pattern 2-D é uma [visualização de imagem](#image).

| Atalho | Ação |
|----------|--------|
| Clique duplo no padrão de Kikuchi | Selecionar a subcélula do detector sob o cursor e mostrar suas estatísticas |
| Com a seleção **Zone axis** ativada: clique duplo esquerdo / clique esquerdo / <kbd>CTRL</kbd> + clique direito no padrão | Adicionar um ponto de eixo de zona / selecionar o ponto a até 5 pixels de tela / remover o ponto a até 5 pixels de tela (as mesmas combinações da edição de pontos no [Spot ID v2](#11-spot-id-v2)) | <!-- 261124Cl 作者の決定で変更 (旧: CTRL + 左ダブルクリックで削除、SHIFT + 左ダブルクリックで選択) -->

### 20. Macro
[Abrir página →](20-macro/index.md)

| Atalho | Ação |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salva o texto do editor na entrada selecionada da lista de macros se o campo de nome contiver o nome dessa macro. |
| <kbd>F10</kbd> | Avançar um passo (durante a execução passo a passo) |
| Clique duplo em uma linha da lista de ajuda de funções | Inserir a assinatura dessa função no ponto de inserção |
| Soltar um arquivo `.mcr` sobre a janela | Carregá-lo no editor e adicioná-lo à lista de macros (o nome do arquivo passa a ser o nome da macro) |
