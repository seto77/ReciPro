# Janela principal

Esta janela aparece quando o ReciPro é iniciado. Nela você seleciona o cristal, controla sua rotação e abre as demais funções.

![Janela principal](../assets/cap-pt-auto/FormMain.png)

| Área | Localização | Descrição |
|------|----------|-------------|
| **Menu Arquivo** | Topo | Operações de arquivo, opções, ajuda |
| **Controle de rotação** | Esquerda | Visualizar/definir a orientação do cristal |
| **Lista de cristais** | Centro superior | Selecionar e gerenciar cristais |
| **Informação do cristal** | Centro inferior | Editar parâmetros de rede, simetria, átomos |
| **Funções** | Direita | Iniciar janelas de simulação/análise |

---

## Atalhos de teclado e mouse {#keyboard-mouse-shortcuts}

Os atalhos de rotação do cristal também funcionam no Visualizador de Estrutura, no Estereonete, no Simulador de Difração e no Spot ID v1.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de seta | Girar o cristal um passo nessa direção (mantenha duas setas pressionadas para uma diagonal) |
| Manter <kbd>CTRL</kbd> pressionado enquanto o ReciPro inicia | Iniciar com o OpenGL desativado (recuperação para problemas gráficos; apenas nesta execução, não é salvo) |
| Clique duplo com o botão direito no widget de orientação (canto inferior esquerdo, abaixo de *Orientação atual*) | Copiar a imagem do widget para a área de transferência |
| Clique único em um botão de função | Abrir / fechar essa janela (uma janela minimizada é restaurada em vez de fechada) |
| Clique duplo em um botão de função | Forçar a janela a ficar visível e trazê-la para a frente |
| Soltar um arquivo sobre a janela | Carregar uma lista de cristais (`.xml`, `.out`; pergunta se deve substituir ou anexar) ou um cristal (`.cif`, `.amc`) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Abrir a ferramenta (experimental) de captura da GUI para a janela ativa |

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para ver todas as janelas de relance.

---

## Fluxo de trabalho básico

1. Selecione o cristal desejado na **Lista de cristais**. Para usar um arquivo CIF/AMC, arraste-o e solte-o na **Informação do cristal**.
2. Se alterar os parâmetros de rede ou as posições atômicas, clique em **↑ Adicionar ↑** ou **↑ Substituir ↑** para salvar as alterações na lista de cristais.
3. Defina a orientação do cristal no **Controle de rotação** usando um eixo de zona, um plano cristalino, ângulos de Euler ou arrastando com o mouse.
4. Abra a ferramenta desejada em **Funções**. As janelas de cálculo usam o cristal e a orientação atualmente selecionados.

---

## Menu Arquivo

### Arquivo

| Item de menu | Descrição |
|-----------|-------------|
| Carregar lista de cristais (substituir lista atual) | Carregar um arquivo de lista de cristais (`*.xml`, `*.out`), substituindo a lista atual; uma caixa de diálogo permite escolher quais cristais carregar |
| Carregar lista de cristais (adicionar à lista atual) | Carregar um arquivo de lista de cristais e anexá-lo à lista atual (com a mesma caixa de diálogo de seleção) |
| Redefinir para a lista de cristais inicial | Recarregar a lista de cristais que acompanha o ReciPro |
| Importar cristal de arquivo CIF ou AMC | Carregar um único cristal de um arquivo CIF / AMC |
| Salvar lista de cristais | Salvar a lista de cristais atual (uma caixa de diálogo permite escolher quais cristais gravar) |
| Exportar o cristal selecionado como arquivo CIF | Salvar o cristal selecionado no formato CIF |
| Limpar todos os cristais | Remover todos os cristais da lista |
| Sair | Fechar o aplicativo |

### Opções

| Item de menu | Descrição |
|-----------|-------------|
| Mostrar dicas | Mostrar ou ocultar as dicas de ferramenta em todas as janelas; a configuração é mantida para a próxima inicialização |
| Modo escuro | Alterna entre os temas claro e escuro. Salve seu trabalho antes de confirmar a reinicialização necessária. |
| Usar índice de Miller-Bravais (hkil) | Usa a notação de 4 índices em todo o aplicativo para cristais hexagonais e cristais trigonais descritos em eixos hexagonais. |
| Usar fatores de dispersão iônicos | Usar os fatores de espalhamento de elétrons iônicos (Peng) dos íons atribuídos aos átomos nos cálculos dinâmicos de elétrons (ondas de Bloch), incluindo os perfis de Kikuchi. Quando desmarcado, são usados os fatores de átomos neutros. Só mudam os coeficientes elásticos $U_g$: a absorção TDS e as fontes TDS dos cálculos de Kikuchi e EBSD usam sempre os fatores de átomos neutros. Se a célula unitária não for eletricamente neutra ($\Sigma q \neq 0$), o termo de monopolo $g \neq 0$ é descartado e apenas a parte finita (íon blindado) é usada (um aviso é exibido quando a opção é ativada) |
| Usar o tensor de deslocamento completo na absorção (SAED, HRTEM, PED, CBED, STEM) | Para átomos com parâmetros de deslocamento anisotrópicos, calcular a absorção por espalhamento difuso térmico com o tensor de deslocamento completo (ativado por padrão). LACBED e o refinamento dinâmico do Spot ID estão incluídos. Quando desmarcado, usa-se o valor B na direção de cada reflexão, e a matriz de absorção pode ter autovalores negativos não físicos. As simulações EBSD e os cristais com parâmetros de deslocamento apenas isotrópicos não mudam. Recalcule as imagens HRTEM, CBED, STEM e de potencial após a troca. Para as fórmulas e o efeito em STEM e EDX, ver [Cálculo dinâmico](appendix/a3-bloch-wave/calculation.md) |
| Aceitar comandos de macro externos (pipe nomeado) | Escutar no pipe nomeado `ReciPro.Macro.v1` e executar macros enviadas por programas externos — ver [Controle externo](20-macro/3-external-control.md) |
| Integração com IA (MCP)… | Configura a [integração com assistentes de IA](20-macro/4-ai-mcp.md). |
| Redefinir configurações do registro ao sair (efetivo após reiniciar) | Redefinir as configurações na próxima reinicialização (as macros registradas são mantidas) |
| Desativar biblioteca Crystallography.Native (requer reinício) | Voltar ao código gerenciado caso a biblioteca nativa (C++) não consiga ser carregada |
| Desativar toda a renderização OpenGL (requer reinício) | Para GPUs mais antigas / área de trabalho remota |
| Desativar renderização de texto OpenGL (requer reinício) | Solução alternativa para problemas de renderização de texto em algumas GPUs |
| (experimental) Capturar componentes da GUI... | Ferramenta de desenvolvedor para salvar capturas de tela da GUI |

### Ajuda

| Item de menu | Descrição |
|-----------|-------------|
| Verificar atualizações | Após a confirmação, a versão instalada inicia a atualização e a portátil abre a página de download. |
| Dicas | Exibir dicas de uso |
| Histórico de versões | Abrir a caixa de diálogo do histórico de versões |
| Licença | Exibir a licença MIT |
| Repositório GitHub | Abrir o repositório do ReciPro em um navegador |
| Relatar erros, solicitações ou comentários | Abrir a página de Issues do GitHub |
| Ajuda (Web) | Abrir o manual on-line no GitHub Pages |

### Idioma

Escolha o idioma da interface: English, 日本語, Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 ou 한국어. A alteração entra em vigor após reiniciar o ReciPro. O manual on-line aberto com <kbd>F1</kbd> ou **Ajuda ▸ Ajuda (Web)** segue a mesma configuração.

### Macro

**Editor** abre a janela [Macro](20-macro/index.md) para automatizar as operações do ReciPro com scripts em estilo Python ([funções integradas](20-macro/1-built-in-functions.md), [exemplos](20-macro/2-examples.md)). As macros registradas também são listadas abaixo de **Editor**; escolher uma delas a executa diretamente.

---

## Controle da orientação do cristal

A orientação do cristal é compartilhada por todas as janelas, incluindo os cálculos de difração, HRTEM/STEM e EBSD, e define a direção do cristal em relação ao feixe incidente. Um breve tutorial em vídeo está disponível na página [Como usar](appendix/a0-how-to-use.md).

### Orientação atual

![Orientação atual](../assets/cap-pt-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Mostra a orientação do cristal. Arraste com o botão esquerdo para girar o cristal. Eixos: vermelho = *a*, verde = *b*, azul = *c*.

### Redefinir rotação
Restaura a orientação inicial, com o eixo *c* perpendicular à tela e apontando para o observador e a projeção do eixo *b* na tela apontando para cima.

### Eixo de zona
Mostra o eixo de zona [*uvw*] mais próximo da normal da tela. Os candidatos são os índices irredutíveis (mdc = 1) com $|u|+|v|+|w|$ até o limite da caixa max-UVW (1–100, padrão 30); clique duas vezes no rótulo do índice (`[u v w]`) para mostrar ou ocultar essa caixa.

### Ângulos de Euler (Z-X-Z)
Defina a orientação do cristal com ângulos de Euler **Z–X–Z**, aplicados em torno de eixos fixos no laboratório na ordem \(\Psi\) (eixo Z) → \(\Theta\) (eixo X) → \(\Phi\) (eixo Z). Consulte [Geometria de rotação](4-rotation-geometry.md) e [Apêndice A1. Sistema de coordenadas](appendix/a1-coordinate-system/1-orientation.md) para mais detalhes.

### Setas

![Setas](../assets/cap-pt-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

Gira pelo ângulo **Passo** (padrão 10°). ↺ / ↻ giram em torno da normal da tela. Marque **Animation** para uma rotação contínua; **Passo** passa então a ser uma velocidade em °/s.

### Visualizar ao longo de

![Ver ao longo](../assets/cap-pt-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Alinha um eixo de zona \([uvw]\) ou a normal a um plano cristalino \((hkl)\) com a direção de observação. No segundo caso, o plano fica paralelo à tela.

- **Fixar**: quando marcado, todas as rotações subsequentes (setas, arrasto com o mouse) são realizadas em torno do eixo de zona ou da normal do plano especificados. Apenas uma das duas caixas **Fixar** pode estar marcada, e ela não pode ser marcada enquanto o índice for 0 0 0.
- **Eixo** / **Plano**: coloca o eixo de zona ou a normal do plano inseridos perpendicular à tela, apontando para o observador. Se ambos estiverem definidos e o eixo estiver contido no plano ($uh+vk+wl=0$), o outro aponta para cima na tela; caso contrário, uma direção para cima é escolhida automaticamente.

---

## Lista de cristais

![Lista de cristais](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

Os cristais carregados (66 na instalação padrão). Selecione um para ver seus detalhes e usá-lo nos cálculos. **Clique direito em um cristal** para um menu de contexto: *Renomear*, *Exportar como CIF*, *Duplicar*, *Excluir*.

![Botões de edição de cristal](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Botão | Ação |
|--------|--------|
| Subir / Descer | Reordenar |
| Duplicar | Copiar o cristal selecionado |
| Excluir / Limpar todos os cristais | Remover o cristal selecionado / todos os cristais |
| ↑ Adicionar ↑ / ↑ Substituir ↑ | Adicionar o cristal à lista ou substituir a entrada selecionada |

---

## Informação do cristal

Edite os parâmetros de rede, a simetria e os átomos; arraste e solte arquivos CIF/AMC para carregar uma estrutura.

> **Importante** — Clique em **↑ Adicionar ↑** ou **↑ Substituir ↑** para salvar as alterações. Caso contrário, elas se perdem quando você seleciona outro cristal.

![Controle de cristal](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

A parte superior do painel sempre exibe **Name** (nome do cristal), **Fórmula** (fórmula química, calculada a partir da lista de átomos), **Z** (número de unidades de fórmula por célula unitária) e **Cor** (a cor de exibição na visualização 3D da estrutura e nas curvas de perfil de difração). Os botões **Info. de simetria** e **Interação do feixe** abrem as janelas [Informação de simetria](2-symmetry-information.md) e [Interação do feixe](3-beam-interaction.md).

### Aba Info. básica {#basic-info-tab}

![Info. básica](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

| Item | Descrição |
|------|------|
| Parâmetros da célula | a, b, c (**Unidade**: Å = 10⁻¹⁰ m ou nm; mantida para a próxima inicialização) e α, β, γ. A escolha de uma simetria os restringe automaticamente (por exemplo, a=b=c, α=β=γ=90° para cúbico). |
| Simetria | Escolha o **Sistema cristalino**, o **Grupo pontual** e o **Grupo espacial**. Digite na caixa **Pesquisar** para listar os candidatos correspondentes (diferencia maiúsculas de minúsculas). |
| Volume da célula / Massa da célula | O volume é exibido em Å³ / nm³ conforme a seleção de **Unidade**; a massa, em 10⁻²⁴ g. |
| Volume molar / Massa molar / Densidade | Volume molar (cm³/mol, por unidade de fórmula), massa molar (g/mol) e densidade (g/cm³). Exibidos **somente quando os átomos foram inseridos**. |
| Z médio (número) / Z médio (massa) / A médio | Número atômico médio ponderado pelo número de átomos e pela massa, respectivamente, e massa molar média por mol de átomos (g/mol). O cálculo leva em conta as ocupações. |
| Mostrar erros | Mostrar os campos de erro (±) dos parâmetros da célula. |
| Change axes/origin setting | O mesmo que o item do menu de contexto **Alterar configuração de eixos/origem**. |
| Densidade atômica / Densidade eletrônica | Número de átomos e de elétrons por volume da célula, exibidos em Å⁻³ / nm⁻³ conforme a seleção de **Unidade**. |

### Aba Info. de átomos {#atom-tab}

![Info. de átomos](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

Defina a espécie, a posição, o fator de temperatura e o fator de espalhamento de cada átomo. Edite a lista de átomos com **Adicionar**, **Substituir** (substituir a linha selecionada), **Subir/Descer** (reordenar) e **Excluir**. A lista também mostra, para cada sítio, sua multiplicidade (**Mult.**), a letra de Wyckoff (**Letra Wyck.**) e a simetria do sítio (**Sim. sítio**).

| Item | Descrição |
|------|------|
| Rótulo | Rótulo do átomo (qualquer identificador). |
| Element | Elemento (incluindo a valência iônica). |
| X, Y, Z | Coordenadas fracionárias (0–1). Frações como 1/2 ou 2/3 podem ser inseridas. |
| Occ | Ocupação (0–1). |

**Coordenadas próximas de uma posição especial**: por causa do arredondamento, as coordenadas de um banco de dados, de um arquivo CIF ou de uma lista salva podem ficar ligeiramente fora de uma posição especial (por exemplo, x, 2x, z escrito como .098, .197, .238). Nesse caso, ao ler o cristal, o ReciPro move o átomo para a posição especial, para que o mesmo átomo não seja contado duas ou três vezes. Ele também faz isso quando átomos equivalentes ficariam sobrepostos com ocupação total acima de 1 e o deslocamento é de no máximo 0,05 Å. Sítios divididos (ocupação total de até 1) e coordenadas que você digita não são alterados.

**Átomos sobrepostos**: alguns registros dos bancos de dados colocam dois elementos com ocupação completa no mesmo sítio. Quando há átomos a menos de 0,5 Å entre si e a soma de suas ocupações passa de 1,1, o ReciPro lista esses átomos e pergunta se você deseja continuar antes de um cálculo de HRTEM, STEM, potencial, CBED, ALCHEMI ou master pattern de EBSD. Nos padrões SAED e PED dinâmicos, aparece um aviso na barra de status. Os átomos de hidrogênio não são contados, porque muitos registros colocam o H da água ou do OH na posição do O.

Clique com o botão direito em uma linha de átomo e escolha **Mostrar posições equivalentes do átomo** para listar todas as posições geradas pelas operações de simetria do grupo espacial; o botão **Copiar** copia a lista como texto separado por tabulações.

**Deslocamento da origem** soma o mesmo deslocamento às coordenadas fracionárias de todos os átomos. Escolha o sinal com **+** / **-** e clique em um dos vetores predefinidos, como (⅛ ⅛ ⅛) ou (¼ ¼ ¼). Para qualquer outro deslocamento, digite os componentes com os respectivos sinais e clique em **Aplicar deslocamento personalizado** (a escolha de **+** / **-** não tem efeito).

**Deslocamento (B)** (fator de Debye–Waller / de temperatura):

| Item | Descrição |
|------|------|
| Notation | Usar a notação U ou B. Ao trocar, os valores exibidos são convertidos ($B = 8\pi^2 U$). |
| Modelo | **Isotropia** ou **Anisotropia**. Se o átomo só tiver parâmetros anisotrópicos, o programa preenche o campo com o valor isotrópico equivalente quando você seleciona **Isotropia**. |
| U##, β## | Para o caso anisotrópico, inserir cada componente: $U_{ij}$ em Å², ou na notação B os $\beta_{ij} = 2\pi^2 a^*_i a^*_j U_{ij}$ adimensionais (iguais a B(i,j) nos arquivos AMCSD). |

**Fator de dispersão**: escolha o fator de espalhamento usado para cada átomo.

| Radiação | Fonte / configuração |
|-----------|------|
| Raios X | Fatores de espalhamento incluindo a valência iônica (International Tables for Crystallography, Vol. C). |
| Elétrons | Os átomos neutros usam os parâmetros de Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C; os íons, os de Peng (1998), *Acta Cryst.* **A54**, 481–485. Nos cálculos dinâmicos, átomos com um estado de carga iônico atribuído são tratados como neutros a menos que **Usar fatores de dispersão iônicos** esteja ativado. |
| Nêutrons | Comprimentos de espalhamento de nêutrons. Escolha **Natural isotope abundance** ou **Custom isotope abundance** (uma composição isotópica arbitrária). |

### Aba Ref. {#reference-tab}

![Ref.](../assets/cap-pt-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Registre a fonte da estrutura: **Note**, **Autores**, **Revista** e **Título**.

### Menu de contexto (clique direito)

Os principais itens exibidos ao clicar com o botão direito em uma área vazia do controle:

| Item de menu | Ação |
|-----------|------|
| Detalhes da composição química | Abre a janela [Detalhes da composição química](#chemical-composition) (% em massa, % atômica, número de átomos normalizado, conversão em óxidos). |
| Interação do feixe | Abre a janela [Interação do feixe](3-beam-interaction.md). |
| Informação de simetria | Abre a janela [Informação de simetria](2-symmetry-information.md). |
| Importar de CIF ou AMC... | Carrega um cristal de um arquivo CIF / AMC. |
| Exportar para CIF | Exporta o cristal atual como CIF. |
| Reverter constantes de célula | Restaura as constantes de célula para os valores carregados inicialmente. |
| Converter para o grupo espacial P1 | Expande a estrutura para o grupo espacial P1. |
| Converter em superestrutura | Converte em uma superestrutura com múltiplos inteiros de a, b, c (caixa de diálogo de tamanho). |
| Alterar configuração de eixos/origem | Converte para outra configuração de eixos/origem do mesmo grupo espacial. |

#### Detalhes da composição química {#chemical-composition}

![Detalhes da composição química](../assets/cap-pt-auto/FormChemicalComposition.png)

Mostra a composição do cristal selecionado na janela principal, calculada a partir da lista de átomos (o número de átomos de cada elemento é a soma de multiplicidade × ocupação nos seus sítios).

- A tabela da direita mostra **% em massa**, **% atômica** e **Átomos (normalizados)** de cada elemento; a tabela da esquerda mostra os átomos por célula. Clique numa caixa da coluna normalizada da tabela esquerda e digite um número de átomos para usar esse elemento como referência (por exemplo, O = 24). Por padrão a referência é O (ou o primeiro elemento) e a coluna mostra a fórmula química.
- **Óxidos**, **Haletos** e **Sulfetos** (só aparecem os aplicáveis) convertem a composição nesses componentes usando a **Valência** de cada elemento. As valências podem ser editadas (frações como 8/3 são aceitas). Se não forem digitadas, Fe vale 2, os demais elementos usam a valência do íon escolhido para o fator de espalhamento de raios X ou, se não houver, um estado de oxidação comum. **Σ=0** define a valência que anula a carga total e **Restaurar padrão** apaga as valências digitadas. As valências digitadas ficam com o cristal e são salvas nas listas de cristais em XML.
- **Ordem de entrada** / **Número atômico** alternam a ordem dos elementos.

---

## Painel de funções {#functions}

Os botões à direita abrem as janelas listadas abaixo.

![Painel de funções](../assets/cap-pt-auto/FormMain.toolStripContainer1.toolStrip1.png)

| Botão | Descrição | Detalhes |
|--------|-------------|---------|
| Banco de Cristais | Pesquisa e importa cristais da AMCSD incluída no programa e da cópia local da COD baixada para o computador. | [1. Banco de dados de cristais](1-crystal-database.md) |
| Informação de Simetria | Informações de grupo espacial e diagramas de simetria das *International Tables* Vol. A | [2. Informação de simetria](2-symmetry-information.md) |
| Interação do Feixe | Interação feixe–cristal: reflexões, atenuação, fatores de espalhamento, fluorescência | [3. Interação do feixe](3-beam-interaction.md) |
| Geometria de Rotação | Matriz de rotação 3D / ângulos do goniômetro | [4. Geometria de rotação](4-rotation-geometry.md) |
| Visualizador de Estrutura | Estrutura cristalina 3D | [5. Visualizador de estrutura](5-structure-viewer.md) |
| Estereonete | Projeção estereográfica | [6. Estereonete](6-stereonet.md) |
| Simulador de Difração | Difração de raios X / elétrons de monocristal | [7. Simulador de difração](7-diffraction-simulator/index.md) |
| Simulador de Trajetória | Simulação de Monte Carlo de trajetórias eletrônicas | [8. Trajetórias eletrônicas](8-electron-trajectory.md) |
| Simulador HRTEM/STEM | Simulação de imagem HRTEM / STEM | [9. Simulador HRTEM/STEM](9-hrtem-stem-simulator/index.md) |
| Spot ID v1 | Indexação de padrões SAED (antigo "TEM ID") | [10. Spot ID v1](10-spot-id.md) |
| Spot ID v2 | Detecção e indexação de pontos | [11. Spot ID v2](11-spot-id-v2.md) |
| Simulador EBSD | Simulação de padrões EBSD | [12. Simulação EBSD](12-ebsd-simulation.md) |
