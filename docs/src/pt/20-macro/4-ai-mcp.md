---
title: Cálculos a partir de assistentes de IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Cálculos a partir de assistentes de IA (MCP) — Prévia

`ReciPro.exe --mcp` inicia o ReciPro como **servidor MCP** (Model Context Protocol, o padrão aberto com que assistentes de IA chamam ferramentas externas). Depois de registrado, um assistente como **Claude Code**, **Claude Desktop** ou **Codex** pode executar os cálculos do ReciPro por você e mostrar os resultados no chat.

- A janela do ReciPro não precisa estar aberta. O assistente inicia seu próprio processo do ReciPro (sem janela) e o encerra no fim da sessão.
- Esta é uma **prévia**. Ela abrange estruturas cristalinas e sua geometria, a indexação de padrões de pontos, os ângulos de um porta-amostras de dupla inclinação, a difração de pó e os cálculos de **SAED, CBED, STEM (BF, ABF, ADF) e HRTEM** (método de ondas de Bloch), para os cristais do banco de dados **AMCSD** incluído (cerca de 22 000 registros) e para **seus próprios arquivos CIF**. As ferramentas estão listadas na tabela abaixo.

---

## Exemplo

Peça ao assistente com palavras comuns, por exemplo:

> Mostre o padrão SAED dinâmico do quartzo ao longo de [0001] a 200 kV e como as intensidades mudam com a espessura de 10 a 200 nm.

O assistente encontra o cristal, inicia o cálculo, espera que termine e mostra duas figuras e um resumo. O cálculo em si leva cerca de um segundo.

![Padrão SAED do quartzo ao longo de [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensidades em função da espessura](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Reflexões cujas intensidades coincidem em todas as espessuras (equivalentes por simetria) são desenhadas como uma única curva; o rótulo mostra quantas a compartilham (p. ex. ×6).
- A intensidade é |ψg|² na face de saída para uma onda incidente de amplitude unitária. Não é normalizada por espessura.
- O assistente também repassa **observações (notes)**: qual registro e quais condições foram usados e quais valores padrão foram preenchidos. Para o quartzo, por exemplo, usa-se a forma dextrógira, a menos que você peça o quartzo levógiro.

---

## Registrar o ReciPro em um assistente

### Registro pela janela

Feche o assistente. No ReciPro, abra **Opções → Integração com IA (MCP)…** ou execute `ReciPro.exe --mcp-setup`. Clique em **Registrar**, confira os caminhos e clique em **Aplicar**. Reinicie o assistente. Se mover o ReciPro, escolha **Atualizar**. Para cancelar um registro sem configurações adicionais, escolha **Remover**.

### Registro manual

Registre uma vez o caminho do `ReciPro.exe` com o argumento `--mcp`. Com o instalador (MSI), o caminho é

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Com o ZIP portátil, use a pasta onde você o extraiu. Se essa pasta estiver no OneDrive (por exemplo, na Área de Trabalho), clique nela com o botão direito e escolha **Sempre manter neste dispositivo**. Caso contrário, o banco de dados de cristais incluído pode ficar apenas online, e a primeira busca de cristal pode aguardar o download ou falhar.

### Claude Code

No PowerShell:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

No PowerShell:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Abra **Settings → Developer → Edit Config** e adicione o ReciPro em `mcpServers` de `claude_desktop_config.json` (substitua `<you>` pelo seu nome de usuário; em JSON as barras invertidas são duplicadas). Reinicie o Claude Desktop.

```json
{
  "mcpServers": {
    "recipro": {
      "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
      "args": ["--mcp"]
    }
  }
}
```

Outros clientes MCP funcionam da mesma forma: o comando é `ReciPro.exe` e o único argumento é `--mcp` (transporte stdio).

---

## O que o assistente pode chamar

| Ferramenta | O que faz |
|------------|-----------|
| `resolve_crystal` | Encontra um cristal e devolve um `crystal_id`: os cristais padrão pelo nome (inglês ou japonês, p. ex. "quartz", "石英") e todo o banco de dados AMCSD incluído (cerca de 22 000 registros) pelo nome do mineral em inglês ("corundum"), fórmula química ("Mg2SiO4") ou número do registro ("amcsd:0000501"). |
| `search_crystals` | Conta e lista os registros da base de dados AMCSD incluída que satisfazem as condições dadas: elementos da fórmula química (todos, pelo menos um, nenhum, só estes), parte do nome do mineral, grupo espacial ou sistema cristalino, temperatura e pressão do estudo, e um grupo determinado a partir das coordenadas atômicas (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄, ou um átomo central com um número dado de vizinhos dentro de uma distância). Para um grupo predefinido também se pode pedir se está isolado ou compartilha oxigênio com outros (p. ex. PO₄ versus P₂O₇) e, para SiO₄, a classe de silicato (nesossilicato, sorossilicato, ciclossilicato, inossilicato, filossilicato, tectossilicato) pela topologia da rede de Si e Al tetraédrico (ou só de Si); essa classe geométrica pode diferir das classificações usuais, como a de Strunz. Também pode filtrar por palavras da referência (autores, revista, título), o ano de publicação, o número de elementos, os parâmetros de cela (com uma tolerância, opcionalmente em qualquer ordem dos eixos) e a densidade, e por distâncias interplanares (valores d) comparadas com as linhas fortes armazenadas (melhores correspondências primeiro); `one_per_name` deixa um registro por nome. Devolve o número de registros e de nomes distintos (não o número de espécies minerais), p. ex. para "quantos carbonatos há na base de dados?"; com `limit` = 0, só as contagens. Para calcular, passe um registro a `resolve_crystal`. Responde na mesma chamada; a primeira busca com um grupo leva alguns segundos. |
| `import_input` | Lê uma estrutura cristalina de um arquivo CIF no seu computador (caminho completo) e devolve um `crystal_id` para as outras ferramentas. O que devolve sobre o cristal depende da configuração de privacidade abaixo. |
| `list_imported_crystals` | Lista os cristais lidos dos seus próprios arquivos, também em sessões anteriores, com os seus `crystal_id` (o que mostra segue a configuração de privacidade abaixo). |
| `forget_imported_crystal` | Apaga a cópia de um desses cristais que o ReciPro guarda para sessões posteriores. Os resultados já calculados são mantidos. |
| `crystal_structure` | Devolve a célula unitária, o grupo espacial e os sítios atômicos (coordenadas, ocupação, letra de Wyckoff, simetria do sítio, parâmetros de deslocamento) e salva a estrutura em um arquivo CIF. |
| `crystal_geometry` | Para planos (hkl) e direções [uvw]: distâncias interplanares, ângulos de Bragg, reflexões proibidas, planos e direções equivalentes, fatores de estrutura (elétrons e raios X), os ângulos entre eles e eixos de zona. Cristais descritos em eixos hexagonais (a = b, γ = 120°) também aceitam quatro índices. Responde na hora. |
| `index_spot_pattern` | Indexa um padrão de pontos medido e ordena as fases candidatas: a partir das distâncias interplanares de dois pontos e do ângulo entre eles, devolve para cada cristal os eixos de zona e índices candidatos com uma pontuação, e ordena os cristais pelo ajuste geométrico. Responde na hora. |
| `holder_tilt` | Guia do suporte de dupla inclinação: a partir de duas reflexões do padrão atual com índices conhecidos e suas direções na tela (ou da matriz de rotação de `simulate_saed`) e das inclinações atuais, devolve o Tilt X e o Tilt Y que levam um eixo de zona alvo (e seus eixos equivalentes) ao longo do feixe, cada um com até duas reflexões de verificação e onde devem aparecer, para confirmar a chegada; sem alvos, os eixos de zona de índices baixos alcançáveis, o mais próximo primeiro. Os ajustes seguem a janela Simulação do suporte TEM. Responde na hora. |
| `powder_pattern` | Picos de difração de pó (policristal) para raios X (uma linha característica como CuKa1, uma energia ou um comprimento de onda), nêutrons ou elétrons: espaçamento d, 2θ, intensidade relativa, multiplicidade e as reflexões de cada pico, em um intervalo de 2θ ou de d. Intensidades cinemáticas com o fator de Lorentz-polarização e a dispersão anômala para raios X. Para cristais de arquivos do usuário, apenas posições, índices e multiplicidades, a menos que tudo seja permitido. Responde na hora. |
| `stereonet` | Projeção estereográfica (rede estereográfica). Projeta os polos de planos (hkl) e as direções [uvw] numa rede de Wulff (conforme, padrão) ou de Schmidt (equiárea) e devolve a figura e as coordenadas. Escolhem-se o centro (uma direção ou uma normal de plano; padrão [001]) e o que fica para cima (padrão: o eixo c projetado na figura, ou o eixo b quando o centro está ao longo de c). Pode acrescentar os planos e direções equivalentes, desenhar todos os planos (ou direções) até um limite de índice como projeção padrão, desenhar círculos de zona (neles estão os planos da zona) e traços de planos, e mostrar os polos do hemisfério oposto (símbolos vazados). Devolve também os ângulos entre os polos pedidos. Cristais hexagonais usam e mostram a notação de quatro índices. Responde de imediato. |
| `kikuchi_map` | Mapa de Kikuchi em torno de um eixo de zona. Desenha as bandas de Kikuchi (pares de linhas ±g, com largura 2θ_B) e os eixos de zona próximos numa vista gnomônica (os traços dos planos são retos e as bordas das bandas, curvas) de até 40° do centro ao meio de cada lado, e devolve a figura, a geometria das bandas e dos eixos de zona e a matriz de rotação que `holder_tilt` aceita. Para cada eixo de zona dá o ângulo e a direção a partir do centro e, quando partilha um plano com o centro, a banda ao longo da qual inclinar. As bandas são escolhidas pelo fator de estrutura cinemático (ou só pela rede e pelo grupo espacial); o contraste claro e escuro das bandas reais (dinâmico) não é calculado. Cristais hexagonais usam a notação de quatro índices. Responde de imediato. |
| `electron_trajectory` | Trajetórias de elétrons num MEV (Monte Carlo, o mesmo modelo da janela de trajetórias de elétrons). Envia elétrons (padrão 5.000) a uma amostra plana e espessa com a composição e a densidade do cristal, a 5–30 kV (padrão 20) e com inclinação de 0–80° (padrão 0), e devolve a profundidade de penetração (ponto mais profundo de cada elétron), a profundidade e a extensão lateral da perda de energia (o volume de interação) e os elétrons retroespalhados (coeficiente com intervalo de 95 %, energias, profundidade alcançada), cada um nos pontos de 50, 90 e 95 %, com uma figura das trajetórias e o alcance de Kanaya–Okayama para comparação. Amostragem aleatória: os valores variam ligeiramente de uma execução para outra. Responde de imediato (cerca de um segundo). |
| `simulate_saed` | Inicia um cálculo SAED dinâmico: eixo de zona (três ou quatro índices, p. ex. [0001]), tensão de aceleração (padrão 200 kV), número de feixes (padrão 240) e uma espessura ou uma série (início, fim, passo; até 1001 pontos). Com `model` = `kinematical`, fornece em vez disso o quadrado dos fatores de estrutura das reflexões da zona de Laue de ordem zero (sem dependência da espessura). |
| `simulate_cbed` | Inicia um cálculo CBED dinâmico (método de ondas de Bloch, uma solução por direção incidente): eixo de zona, tensão de aceleração, semiângulo de convergência (padrão 6 mrad), passo angular dos pixels do disco (padrão 0,1 mrad), número de feixes (padrão 64) e uma espessura ou uma série (até 41 pontos). Devolve o padrão, o disco 000 em cada espessura e todos os discos em forma numérica. |
| `simulate_stem` | Inicia um cálculo de imagem STEM (método de ondas de Bloch, espalhamento elástico mais espalhamento difuso térmico) com um detector BF, ABF, LAADF ou HAADF (`detector`: 0–5, 12–24, 26–60, 80–250 mrad) ou ângulos quaisquer (`detector_mrad`). Espessura e desfocagem podem ser cada uma uma série, de modo que um mapa espessura–desfocagem é um só cálculo; podem ser dados Cs, Cc com a dispersão de energia e o tamanho da fonte. Os padrões formam uma predefinição nomeada (stem-261219): HAADF, convergência 25 mrad, sonda corrigida ideal, 20 nm e um campo de 2 nm a 0,01 nm por pixel. A intensidade é a fração dos elétrons incidentes que chegam ao detector; para BF e ABF também é dado o valor sem amostra (vácuo). Registros sem parâmetros de deslocamento são recusados quando todo o detector fica fora do cone da sonda (LAADF e HAADF com a convergência padrão); nos demais casos são calculados como rede estática, com uma nota. `method` escolhe o [método de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods): `auto` (padrão), `shared_matrix` (com `elastic_limit_mrad`, até 250, e `holz_layers`) ou `per_direction` (com `beams`, padrão 80). |
| `simulate_hrtem` | Inicia um cálculo de imagem HRTEM (onda de saída pelo método de ondas de Bloch e depois a lente objetiva: aberração esférica, desfocagem, abertura objetiva e coerência parcial; o mesmo cálculo da janela HRTEM). Os padrões formam um preset nomeado (hrtem-261211, baseado nos padrões ópticos da janela): Cs 1 mm, Cc 1,4 mm, dispersão de energia 0,8 eV, abertura objetiva 12 mrad, desfocagem de Scherzer, 80 feixes, 20 nm e um campo de 2 nm a 0,01 nm por pixel. A espessura e a desfocagem são cada uma um valor ou uma série, de modo que um mapa espessura-desfocagem (até 64 imagens) é uma única chamada. Também retorna a desfocagem de Scherzer, a resolução pontual e o limite de informação. A intensidade é relativa ao feixe incidente (1). |
| `job_status` | Informa o andamento de um cálculo. |
| `job_list` | Lista os cálculos guardados neste computador, do mais recente ao mais antigo, inclusive os de sessões anteriores, ou somente os que estão na fila ou em andamento. Para ver a página seguinte, indique em `offset` o número de cálculos já exibidos. |
| `job_cancel` | Cancela um cálculo. |
| `job_result` | Devolve as figuras, o resumo e a tabela de um cálculo concluído. |
| `show_result` | Abre um cálculo concluído (SAED, CBED, STEM, HRTEM) numa janela do ReciPro com o seu cristal, orientação e condições, para que você o veja e continue lá. O HRTEM é calculado de imediato; o STEM espera que você clique em Simulate; no CBED só o cristal e a orientação são transferidos. As configurações que o cálculo não fixa mantêm os seus últimos valores; se a janela não puder aceitar um valor exatamente, ela avisa. |

Guarde o `job_id`. Os cálculos na fila ou em andamento continuam em um processo separado após uma desconexão normal. Ao se reconectar com a mesma pasta de resultados, use esse ID com `job_status`, `job_cancel` ou `job_result`. A `return_policy` atual se aplica a cada consulta. Se o cliente também encerrar o processo de cálculo ou se o computador reiniciar, repita o cálculo. Se você não tiver mais o ID, peça ao assistente a lista de cálculos (`job_list`). SAED e HRTEM são executados em uma fila e CBED e STEM em outra, um cálculo por vez em cada uma, de modo que um cálculo STEM longo não atrasa um padrão SAED. Um cálculo na fila mostra por qual cálculo está esperando, e você pode cancelar esse cálculo.

**Cristais**: os cristais padrão quartzo (dextrógiro por padrão; levógiro a pedido) e silício, e todos os registros do banco de dados AMCSD incluído. Quando uma fase tem muitos registros, o ReciPro recomenda um (uma estrutura medida próxima das condições ambiente, ou da temperatura ou pressão indicadas, com parâmetros de deslocamento) e lista os demais; uma fórmula com várias fases, como SiO2, dá um candidato por fase para escolher. Cada resposta traz o registro (número AMCSD), a referência bibliográfica e as condições. Se um registro não tem parâmetros de deslocamento (fatores de Debye–Waller), informa-se que é usado B = 0. Os cristais próprios são lidos de arquivos CIF com `import_input` (veja abaixo).

Uma entrada errada não é adivinhada: um eixo de zona inválido, um plano «para cima» fora da zona ou uma série de espessuras cujo passo não divide o intervalo volta como erro com o campo e uma sugestão, e o assistente pode corrigi-lo.

---

## Cristais próprios (CIF) e privacidade

Informe ao assistente o caminho completo de um arquivo CIF, por exemplo:

> Leia C:\Users\me\Desktop\sample.cif e mostre o padrão SAED ao longo de [110].

`import_input` lê o arquivo e devolve um `crystal_id` aceito por todos os cálculos. Caminhos de rede não são lidos. Se o arquivo tiver vários blocos de dados, usa-se o que tem a célula e os sítios atômicos, ou você indica qual. As cargas dos tipos atômicos (como Fe3+) não são usadas: todos os átomos são calculados como neutros.

O ReciPro guarda uma cópia do bloco de dados lido em `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`, de modo que o `crystal_id` também funciona em sessões posteriores, mesmo depois de o arquivo ter sido movido. Peça ao assistente que os liste (`list_imported_crystals`) ou que esqueça um (`forget_imported_crystal`); apagar a pasta esquece todos.

Os resultados calculados a partir dos seus próprios arquivos são **privados**: o ReciPro os salva no seu computador e devolve ao assistente apenas o que a configuração permite. A configuração é `return_policy` em `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (crie o arquivo se ele não existir). O assistente não pode alterá-la.

| `return_policy` | O que o assistente recebe sobre os seus cristais |
|------|--------------|
| `by_origin` (padrão) | Fórmula, grupo espacial e célula, e as condições e tamanhos dos cálculos. Não as coordenadas atômicas, figuras, tabelas ou intensidades. Também se devolve a geometria fixada pela célula e pelo grupo espacial (`crystal_geometry` sem fatores de estrutura, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` sem figura nem intensidades, `powder_pattern` sem intensidades). Também se devolvem os valores de `electron_trajectory`, que dependem apenas da composição e da densidade. |
| `strict` | Apenas o `crystal_id`, o número de sítios atômicos, se há parâmetros de deslocamento e os códigos das notas. |
| `all` | Tudo, como para os cristais públicos. |

```json
{ "return_policy": "strict" }
```

Com qualquer configuração, os arquivos de cada cálculo são salvos na pasta de resultados abaixo, para que você mesmo possa abri-los.

Se um cálculo a partir do seu próprio arquivo falhar, o assistente recebe apenas o código do erro (exceto com a configuração `all`); a mensagem completa está em `error.json`, na pasta do trabalho. Se `settings.json` não puder ser lido ou tiver um valor desconhecido, `strict` é usado.

---

## Onde os resultados são salvos

Cada cálculo é salvo no seu computador em

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| Arquivo | Conteúdo |
|---------|----------|
| `pattern.png` | Padrão de difração na última espessura da série |
| `thickness_curves.png` | Intensidades em função da espessura |
| `reflections.csv` | Cada reflexão em cada espessura: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, espessura, intensidade |
| `bright_field.png` | CBED: o disco 000 (campo claro) em cada espessura |
| `disks.csv`, `disks.npy` | CBED: intensidades médias de cada disco, para todos os discos e espessuras; todos os pixels dos discos como array NumPy |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png`; `stem.png` para outros ângulos), `components.png` | STEM: a imagem em cada espessura e desfocagem, numa escala de intensidade comum; partes total, elástica e TDS |
| `haadf.npy` (nomeado do mesmo modo), `series.csv` | STEM: as imagens como array NumPy; média, mínimo, máximo, contraste e fração TDS em cada espessura e desfocagem |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: as imagens (se a espessura e a desfocagem variam: linhas espessuras, colunas desfocagens); as imagens como matriz NumPy [espessura, desfocagem, linha, coluna]; média, mínimo, máximo e contraste de cada imagem |
| `show_*.cif`, `show_*.mcr` | Escritos por `show_result`: o cristal e a macro que prepara a janela do ReciPro |
| `manifest.json` | Registro do cálculo: versão do ReciPro, biblioteca nativa, condições pedidas e usadas, definições das grandezas e os hashes dos arquivos |

---

## Observações

- **O que é enviado à IA**: as figuras, resumos e tabelas que o ReciPro devolve são passados ao modelo do assistente, que normalmente roda na nuvem. Para resultados calculados a partir dos seus próprios arquivos, o que é devolvido depende da configuração de privacidade (veja acima).
- **Atualizações**: o assistente sempre inicia o `ReciPro.exe` do caminho registrado; depois de atualizar o ReciPro, a sessão seguinte usa a nova versão. Feche a sessão do assistente antes de atualizar, pois o arquivo pode estar em uso. Se você mover a pasta portátil, registre o novo caminho.
- Os cálculos rodam um de cada vez com prioridade de processo abaixo do normal, para que o computador continue responsivo.
- Para verificar o registro, peça ao assistente que liste as ferramentas de `recipro`. Se ele não conseguir iniciar o ReciPro, verifique primeiro o caminho; as mensagens do ReciPro aparecem no log MCP do cliente (stderr).

---

## Veja também

- [20. Macro](index.md)
- [20.3. Controle externo (linha de comando e named pipe)](3-external-control.md)
- [7.1. Simulação SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulação CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. Simulação STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Apêndice A3.1. Cálculo dinâmico](../appendix/a3-bloch-wave/calculation.md)
