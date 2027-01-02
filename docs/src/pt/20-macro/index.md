---
title: Macro
---

# Macro

O ReciPro inclui um sistema de macros baseado em **IronPython** para automatizar operações com cristais, simulações de difração e simulações de imagem por meio de scripts.

![Editor de macros](../../assets/cap-pt-auto/FormMacro.png)

Na captura de tela acima, **Mostrar exemplos** está ativado, exibindo as macros de exemplo integradas.

---

## Atalhos de teclado e mouse

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Salva o texto do editor na entrada selecionada da lista de macros se o campo de nome contiver o nome dessa macro. |
| <kbd>F10</kbd> | Avançar um passo (durante a execução passo a passo) |
| Clique duplo em uma linha da lista de ajuda de funções | Inserir a assinatura dessa função na posição do cursor |
| Arrastar um arquivo `.mcr` para a janela | Carregá-lo no editor e adicioná-lo à lista de macros (o nome do arquivo se torna o nome da macro) |

→ Veja **[21. Atalhos de teclado e mouse](../21-shortcuts.md)** para todas as janelas em um relance.

---

## Visão geral

- **Linguagem**: Python 3 (IronPython 3.4)
- **Armazenamento**: Registro do Windows (persiste entre sessões)
- **Acesso**: **Macro > Editor** no menu da janela principal abre o editor de macros. Cada macro da lista também é um item do menu **Macro**; escolhê-la executa essa macro diretamente

---

## Janela do editor

| Área | Finalidade |
|------|---------|
| **Lista de macros** (esquerda) | Macros armazenadas. `Add` acrescenta uma nova macro, `Replace` sobrescreve a selecionada, `Delete` a remove. Os botões ↑ e ↓ mudam a ordem da lista. |
| **Campo de nome** (topo) | Identificador da macro em edição. |
| **Menu File** | **Load file** lê um arquivo `.mcr` (UTF-8) e o adiciona à lista; **Save file** grava o texto do editor num arquivo `.mcr`. |
| **Área de código** (direita) | Editor de código Python com calha de números de linha, recuo automático e popup de ajuda de sintaxe. |
| **Tabela de funções integradas** (parte inferior) | As funções/propriedades integradas do ReciPro, cada uma com uma descrição de Ajuda. |
| **Barra de status** (na base) | Mostra a posição atual do cursor como `Line N, Col M`. |
| **Painel de depuração** (visível durante a execução passo a passo) | Lista as variáveis locais na linha atual. |

A barra de título mostra **`Macro*`** (com asterisco) enquanto houver edições não salvas.

### Macros de exemplo

Ativar **Mostrar exemplos** (canto superior esquerdo) substitui temporariamente sua lista de macros pelas macros de exemplo integradas (laços e condicionais, rotação e orientação, varredura da lista de cristais, simulação de difração/imagem, séries de inclinação/energia e muito mais); ao desativar, suas próprias macros são restauradas. Os exemplos são somente leitura, mas você pode copiá-los.

---

## Recursos de edição

- **Recuo automático**: <kbd>ENTER</kbd> inicia a próxima linha com o recuo da linha atual. Após uma linha terminada em `:` (`def`/`if`/`for`/etc.), mais um nível (4 espaços) é adicionado.
- **Backspace inteligente**: Dentro dos espaços iniciais, <kbd>BACKSPACE</kbd> remove um nível de recuo completo (4 espaços).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: Inserir / remover um nível de recuo na posição do cursor ou em todas as linhas selecionadas.
- **Autocompletar**: Conforme você digita, um popup lista os nomes de funções correspondentes e as palavras-chave da linguagem, com uma dica de ferramenta que descreve a entrada destacada. As setas navegam, <kbd>ENTER</kbd> ou <kbd>TAB</kbd> aceita, <kbd>ESC</kbd> cancela.

---

## Executando macros

- **Run macro**: Executa o código até o fim. Não é possível interrompê-lo.
- **Step by step**: Pausa antes de cada linha, com as variáveis locais no painel de depuração. Use <kbd>F10</kbd> ou o botão **Next step (F10)** para avançar, ou **Stop** para abortar.

---

## Suporte à linguagem Python

As macros são executadas no **IronPython 3.4**, portanto nem todos os recursos do Python estão disponíveis.

### Pré-importado

- **`math`** : use `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. sem `import`.

### Utilizável

- Controle de fluxo: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literais: `True`, `False`, `None`
- Funções integradas: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- A disponibilidade dos módulos da biblioteca padrão além de `math` depende do ambiente de execução.

### Saída e arquivos

- **`print()`** não exibe a saída no editor de macros. Para inspecionar valores, use **Step by step** e o painel de depuração. A saída pode ser capturada quando a macro é executada com a opção `/o` da linha de comando, pelo [pipe nomeado](3-external-control.md) ou por um [assistente de IA](4-ai-mcp.md#own-macros).
- **E/S de arquivos** (`open`, `with open`) : use, em vez disso, as funções `ReciPro.File.*`.

### Recursos indisponíveis

- **`input()`** não funciona porque não há entrada padrão.
- **Pacotes com extensões em C**: `numpy`, `scipy`, `pandas`, `matplotlib` — não compatíveis com o IronPython.

---

## Acesso à API

As classes integradas da API de macros são campos de **`ReciPro`**:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristal atual: ler, criar, editar
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): detecção de pontos e busca de orientação
ReciPro.StructureViewer.*  # Exportação de imagens e modelos 3D (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: orientação a partir de um padrão medido, padrões calculados
ReciPro.ApiVersion     # Versão da API de macros (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

O popup de autocompletar insere a forma completa `ReciPro.Class.Member`, de modo que você raramente precisa digitar o prefixo manualmente.

Veja [20.1. Funções integradas](1-built-in-functions.md) para a referência completa da API.

---

## Mensagens de erro

Quando uma macro falha, uma caixa de diálogo mostra o traceback do Python:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

O editor seleciona automaticamente a linha relatada no traceback (o quadro mais interno). Os erros de sintaxe são relatados com números de linha, antes de a execução começar.

---

## Veja também

- [20.1. Funções integradas](1-built-in-functions.md)
- [20.2. Exemplos](2-examples.md)
- [20.3. Controle externo (linha de comando e named pipe)](3-external-control.md)
- [20.4. Como usar o ReciPro com assistentes de IA (MCP)](4-ai-mcp.md)
