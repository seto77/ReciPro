# Banco de dados de cristais

O **Banco de dados de cristais** pesquisa e importa estruturas cristalinas de duas fontes, selecionáveis (também em conjunto) com as caixas de seleção **AMCSD** e **COD**:

- **AMCSD** : o [American Mineralogist Crystal Structure Database](https://www.rruff.net/) incluído (mais de 20.000 estruturas).
- **COD** : o [Crystallography Open Database](https://www.crystallography.net/cod/). Ele não é incluído no instalador; o arquivo é baixado automaticamente na primeira utilização e novamente sempre que o arquivo no servidor for mais recente.

Por favor, cite as seguintes referências ao utilizá-los.

Ao utilizar **AMCSD**:

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

Ao utilizar **COD**:

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Banco de dados de cristais](../assets/cap-pt-auto/FormCrystalDatabase.png)

---

## Atalhos de teclado e mouse

<kbd>F1</kbd> abre esta página. <kbd>ENTER</kbd> em qualquer campo de pesquisa executa a pesquisa, como o botão **Pesquisar**.

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de cada janela.

---

## Tabela

![Tabela do banco de dados de cristais](../assets/cap-pt-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Mostra os cristais que atendem aos critérios de busca. Clique em uma linha para carregar o cristal em **Informação do cristal** na janela principal. Nela, clique em **↑ Adicionar ↑** para incluí-lo no fim da **Lista de cristais** ou em **↑ Substituir ↑** para substituir a entrada selecionada.

---

## Opções de pesquisa

![Opções de pesquisa](../assets/cap-pt-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Insira os critérios e pressione o botão **Pesquisar** ou a tecla <kbd>ENTER</kbd>. São listados apenas os cristais que satisfazem todos os critérios marcados.

### Name

Correspondência de texto livre com o nome do cristal (parcial, sem diferenciar maiúsculas de minúsculas).

### Elementos {#element}

Pressione o botão **Tabela periódica** para abrir o seletor de elementos. Cada clique em um botão de elemento passa ao estado seguinte:

- **pode ou não incluir** (padrão — amarelo)
- **deve incluir** (azul)
- **deve excluir** (vermelho)

Um cristal deve conter todos os elementos marcados como *deve incluir* e nenhum dos marcados como *deve excluir*; as entradas sem dados de átomos são excluídas enquanto o critério **Elementos** estiver ativo. Os três botões na parte superior colocam todos os elementos no mesmo estado com um único clique.

### Referência

Correspondência de texto livre (parcial, sem diferenciar maiúsculas de minúsculas) com os metadados da publicação: título do artigo, nome do periódico e lista de autores.

### Sistema cristalino

Restringe a pesquisa a um sistema cristalino específico (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). O primeiro item, *Unknown*, não aplica nenhuma restrição.

### Pesquisa por parâmetros de célula

![Pesquisa por parâmetros de célula](../assets/cap-pt-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Insira as constantes de rede desejadas *a*, *b*, *c* (Å) e *α*, *β*, *γ* (°) e os erros aceitáveis: uma tolerância relativa (±%) comum a *a*, *b*, *c* e uma tolerância absoluta (±°) comum aos ângulos. Um valor 0 significa que o parâmetro é ignorado.

### Distância d

Insira até três distâncias *d* (Å; marque cada uma para usá-la), cada uma com uma tolerância relativa (±%). Um cristal corresponde quando todos os valores inseridos coincidem com alguma das suas reflexões mais intensas (até 16, ordenadas pela intensidade de difração de pó de raios X em λ = 1,54 Å). Com **Ignorar fator de dispersão** marcado, os valores são comparados com todas as distâncias *d* geometricamente possíveis da célula unitária (incluindo as reflexões sistematicamente ausentes); isso é útil quando somente as posições dos picos são conhecidas.

### Densidade

Filtrar pela densidade de massa (g/cm³) dentro de uma tolerância relativa (±%).

---

## Veja também

- [Janela principal](0-main-window.md)
- [Informação de simetria](2-symmetry-information.md)
- [Interação do feixe](3-beam-interaction.md)
- [Visualizador de estrutura](5-structure-viewer.md)
