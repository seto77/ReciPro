---
title: Como usar o ReciPro com assistentes de IA (MCP)
---

# Como usar o ReciPro com assistentes de IA (MCP) — Prévia

Ao [registrar](#register) o ReciPro em um **assistente de IA** como o Claude ou o ChatGPT, você pode buscar cristais e calcular padrões de difração e imagens de microscopia eletrônica com um simples pedido no chat. Por exemplo:

> Use o ReciPro para calcular o padrão de SAED do quartzo ao longo de [0001] pela teoria dinâmica, a 200 kV, para espessuras de 10 a 200 nm em passos de 10 nm. Mostre o padrão a 200 nm e como as intensidades variam com a espessura.

![Padrão de SAED do quartzo ao longo de [0001] para uma espessura de 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensidades difratadas pelo quartzo em função da espessura](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

O assistente de IA inicia o ReciPro em segundo plano, portanto você não precisa manter o ReciPro aberto. O cristal e a orientação de uma janela aberta do ReciPro não são herdados: informe o cristal e as condições no chat.

!!! warning "Se você trabalha com dados inéditos"
    Os cálculos são feitos no seu computador, mas em geral o que você escreve no chat e as respostas do ReciPro ao assistente são enviados à nuvem. Por padrão, o ReciPro não envia as coordenadas atômicas, as figuras nem as intensidades de arquivos CIF seus. O assistente ainda pode receber esses dados se ler os arquivos diretamente ou pela saída de uma macro que você autorizou ([Como usar seus próprios cristais](#own-crystals)).

!!! note "O que é MCP?"
    O Model Context Protocol (MCP) é um padrão aberto que permite a assistentes de IA usar funções de outros programas. O suporte no ReciPro está em fase de prévia; as funções e a forma de usá-las podem mudar.

---

## Assistentes de IA compatíveis

Você pode usar os aplicativos da tabela se estiverem instalados no mesmo computador Windows que o ReciPro.

| Nome no ReciPro | Aplicativos |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop e Claude Code (terminal e extensão do VS Code), registrados de uma só vez se ambos forem encontrados. |
| **ChatGPT/Codex** | Aplicativo do ChatGPT para desktop e Codex (terminal e extensão de IDE). No aplicativo do ChatGPT para desktop, selecione **Codex** e, em **Work in**, escolha **This computer**. Em um chat comum, talvez não seja possível chamar o ReciPro. |
| **Google Antigravity** | Aplicativo, IDE e versão para terminal do Antigravity. |

Assistentes de IA no navegador ou no celular não podem usar o ReciPro. Outros que possam iniciar um servidor MCP no seu computador podem ser [registrados manualmente](#manual).

---

## Registro pelo ReciPro {#register}

1. No ReciPro, abra **Opções → Integração com IA (MCP)…**.
2. Feche o assistente de IA que pretende usar.
3. Clique em **Registrar** ao lado do nome desse assistente. O ReciPro atualiza o arquivo de configuração imediatamente. A caixa **Alterações** mostra quais arquivos e linhas foram alterados. O ReciPro faz uma cópia de segurança de cada arquivo de configuração existente na mesma pasta do original.
4. Abra o assistente de IA novamente.

![Janela de integração com IA](../../assets/mcp/setup-pt.png){ width="530" }

### Como verificar o registro

Experimente o pedido abaixo. Se for perguntado se uma ferramenta pode ser usada, confira se ela pertence ao ReciPro e autorize.

> Use o ReciPro para me informar a distância interplanar de (101) do quartzo e o número AMCSD do cristal usado.

A distância interplanar é de cerca de 3,34 Å e o número AMCSD é 0006362. O assistente pode saber os dois valores sem consultar o ReciPro; por isso, se o chat mostrar as chamadas de ferramentas, confira se `resolve_crystal` e `crystal_geometry` foram executadas.

??? info "Como atualizar ou remover o registro e interpretar as mensagens da janela"

    - **Após atualizar o ReciPro**, se o `ReciPro.exe` continuar no mesmo local, não é preciso registrar novamente. Se você moveu a pasta da versão portátil (ZIP) ou a extraiu em outra pasta, feche o assistente de IA, abra esta janela no ReciPro que pretende usar, clique em **Atualizar** e abra o assistente novamente.
    - **Para remover o registro**, feche o assistente de IA e clique em **Remover**. Seus resultados, os cristais importados e as permissões das macros são mantidos.
    - Se aparecer **Configuração não encontrada**, inicie o assistente uma vez e reabra esta janela.
    - **Parcialmente registrado** indica que o ReciPro está registrado apenas no Claude Desktop ou apenas no Claude Code (veja a caixa **Alterações**).
    - **Nome em uso** indica que já existe outro registro com o nome `recipro`. O ReciPro não o sobrescreve: confira as configurações do assistente.
    - Se aparecer **Vários arquivos de configuração**, o ReciPro encontrou mais de um arquivo de configuração do Claude Desktop. [Registre o ReciPro manualmente](#manual) no que é realmente usado.
    - Se aparecer **Não é seguro editar**, verifique o local, o formato e as permissões do arquivo de configuração. O ReciPro não altera as configurações.

---

## O que você pode fazer e como pedir

| Tarefa | Exemplo de pedido |
|------|----------|
| Buscar ou contar cristais | Encontre uma estrutura de forsterita determinada à temperatura e à pressão ambientes. / Quantos registros da AMCSD contêm grupos CO₃? |
| Obter distâncias interplanares, ângulos e fatores de estrutura | Quais são as distâncias interplanares e os fatores de estrutura para elétrons de (111) e (220) do silício e o ângulo entre as normais a esses planos? |
| Indexar um padrão de difração experimental | Em um padrão de difração de elétrons do silício, dois pontos correspondem a distâncias interplanares de 3,14 Å e 1,92 Å e formam um ângulo de 90° com vértice no feixe direto. Quais são os possíveis eixos de zona e índices? |
| Inclinar o porta-amostras | Simule um padrão SAED de silício [001]. Se ambas as inclinações forem 0° nessa orientação, que inclinações do porta-amostras de dupla inclinação alinham [103] com o feixe? |
| Obter picos de difração de pó | Liste os picos de difração de raios X do quartzo em pó (Cu Kα1) para 2θ de 20 a 60°. |
| Traçar uma projeção estereográfica | Trace uma projeção estereográfica do silício centrada em [001], com os polos de {111} e {110}. |
| Traçar um mapa de Kikuchi | Trace um mapa de Kikuchi em torno de [110] do silício a 200 kV e marque os eixos de zona próximos. |
| Calcular padrões de difração de elétrons (SAED, CBED) | Calcule o padrão de CBED do silício [110] a 200 kV, com semiângulo de convergência de 3 mrad e espessura de 100 nm. |
| Calcular imagens STEM | Calcule imagens HAADF e BF do silício [110] a 200 kV, com semiângulo de convergência de 25 mrad, para espessuras de 10 a 40 nm em passos de 10 nm. |
| Calcular imagens HRTEM | Mostre imagens HRTEM do silício [110] com 20 nm de espessura, a 200 kV, para valores de desfoco de −80 a −40 nm em passos de 10 nm. |
| Calcular padrões de EBSD | Calcule o padrão de EBSD do silício a 20 kV com a amostra inclinada 70° em direção ao detector, a superfície paralela a (001) e [100] apontando no sentido da descida. |
| Obter a orientação de um padrão de EBSD medido | Determine a orientação do silício no padrão de EBSD C:\Users\me\Desktop\si.tif. 20 kV, amostra inclinada 70°, 0,05 mm por pixel, centro do padrão a 50% da esquerda e a 30% do topo, distância ao detector de 15 mm. ([Detalhes](#ebsd-image)) |
| Estimar a penetração dos elétrons no MEV | Que profundidade os elétrons atingem quando um feixe de 15 kV incide perpendicularmente à superfície do quartzo? |
| Continuar nas janelas do ReciPro | Abra o simulador STEM do ReciPro com as configurações usadas para calcular aquela imagem STEM. |

Você também pode usar [seus arquivos CIF](#own-crystals) e [suas macros](#own-macros).

### Condições de cálculo

- Informe desde o início as condições importantes (tensão de aceleração, espessura, semiângulo de convergência etc.). As demais assumem os valores padrão do ReciPro ou valores escolhidos pelo assistente.
- O ReciPro também retorna as condições usadas e **observações** sobre os valores padrão e as limitações. Se não aparecerem no chat, peça “Mostre as condições e as observações deste cálculo”.
- Você pode usar os cristais padrão (quartzo e silício), cerca de 22.000 registros do banco de estruturas cristalinas **AMCSD** que acompanha o ReciPro e seus próprios arquivos CIF. Para obter uma estrutura específica, informe o número AMCSD, o grupo espacial, a temperatura ou a pressão.

??? info "Escolha do registro e parâmetros de deslocamento atômico"

    - Os registros da mesma fase são ordenados conforme a estrutura seja experimental ou resultado de um modelo, a proximidade da temperatura e da pressão em relação aos valores pedidos (condições ambientes, se não informados) e a disponibilidade de parâmetros de deslocamento. Valores ausentes são tratados como 298 K e 0 GPa. Por padrão, são retornados até cinco candidatos. Um cristal padrão solicitado pelo nome tem preferência.
    - “Quartzo” é o quartzo dextrógiro (AMCSD 0006362). Para obter a outra forma, peça “quartzo levógiro”. O “silício” padrão combina a estrutura da AMCSD 0012843 com o parâmetro de deslocamento isotrópico B = 0,4691 Å² a 293 K de Flensburg e Stewart (1999). Se você pedir diretamente a entrada AMCSD 0012843, esse valor de B não será acrescentado.
    - Os sítios sem parâmetros de deslocamento são calculados com B = 0 (0,5 Å² em EBSD), e uma observação informa isso. Se nenhum sítio ocupado tiver parâmetro de deslocamento positivo, não será possível calcular imagens STEM para detectores com semiângulo interno maior ou igual ao de convergência, como o HAADF. Para ângulos internos menores, o ReciPro calcula a imagem da rede estática, sem espalhamento térmico difuso.

### Cálculos demorados

Dependendo das condições, cálculos de STEM, CBED e EBSD podem levar vários minutos ou mais. Se o resultado não aparecer, peça “Espere este cálculo terminar e mostre os resultados e as observações”. Mesmo que você feche o chat, o cálculo continua. Mais tarde, você pode pedir “Liste os cálculos que o ReciPro executou hoje” ou “Cancele aquele cálculo”. Também é possível recuperar os resultados com o `job_id` informado no início. Reiniciar o computador interrompe os cálculos em andamento.

### Uso quantitativo {#quantitative}

- Os tons de cinza e os tamanhos dos pontos nas figuras são ajustados para facilitar a visualização. Para comparar intensidades, use os valores numéricos dos arquivos CSV e dos arrays NumPy salvos na [pasta de resultados](#files).
- Varie um parâmetro por vez e verifique se as intensidades de interesse variam pouco o suficiente para a sua aplicação. Em STEM, mantenha o método fixo e varie configurações como a resolução angular ([precisão e limites do STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Confira se a estrutura cristalina e os parâmetros de deslocamento são adequados à amostra.

??? info "Definição das intensidades"

    | Cálculo | Intensidade |
    |------|------|
    | SAED (dinâmica) | Intensidade \|ψ~g~\|² de cada onda difratada na superfície de saída, para uma onda incidente de amplitude 1. Não há normalização por espessura. |
    | SAED (cinemática) | Quadrado do módulo do fator de estrutura para elétrons, \|F~g~\|², e intensidade relativa à reflexão mais intensa de toda a faixa de cálculo. Sem ponderação pelo erro de excitação nem pela espessura. |
    | CBED | Intensidade difratada em cada direção de incidência, para uma onda incidente de amplitude 1. Na figura, os discos sobrepostos são somados (a interferência não é calculada). |
    | STEM | Fração calculada dos elétrons incidentes que chegam ao detector (soma do espalhamento elástico e do térmico difuso). A parte elástica e a térmica difusa também são retornadas separadamente. |
    | HRTEM | Intensidade relativa à intensidade incidente na ausência de amostra e de abertura da objetiva. |
    | EBSD | Unidades arbitrárias. |

---

## Como usar seus próprios cristais (CIF) {#own-crystals}

Informe o caminho completo de um arquivo CIF no computador. No Explorador de Arquivos, clique com o botão direito no arquivo e escolha **Copiar como caminho**. Se os dados forem inéditos, evite anexar o CIF ao chat. Peça ao assistente que use a ferramenta `import_input` do ReciPro sem que o próprio assistente leia o conteúdo do arquivo.

> Use o ReciPro para ler C:\Users\me\Desktop\sample.cif e calcular o padrão de SAED ao longo de [110] a 200 kV para uma espessura de 50 nm.

Na configuração padrão, o assistente recebe a fórmula química, o grupo espacial, os parâmetros de cela e dados semelhantes, mas **não recebe coordenadas atômicas, figuras nem intensidades**. Para ver as figuras salvas, abra você mesmo a [pasta de resultados](#files). Para SAED, CBED, STEM e HRTEM, você também pode pedir “Abra no ReciPro” para transferir parte ou a totalidade das configurações ao simulador e repetir o cálculo.

O ReciPro mantém uma cópia da estrutura no computador para que você possa usá-la também em outro chat. Você pode pedir “Liste os cristais importados” ou “Exclua a cópia deste cristal”. Ao excluir a cópia, o arquivo CIF original e as pastas de resultados (que podem conter o caminho do arquivo original e `show_*.cif`) permanecem intactos. Para abrir com `show_result` um cálculo anterior desse cristal, importe novamente o mesmo bloco de dados do mesmo arquivo CIF.

??? info "Quais arquivos CIF o ReciPro pode ler"

    - O ReciPro não lê arquivos em rede nem arquivos maiores que 8 MiB.
    - Se mais de um bloco de dados contiver tanto os parâmetros de cela quanto os sítios atômicos, indique o número do bloco (`block_index`, 1–1000). Conte a partir do primeiro bloco do arquivo, inclusive os blocos sem estrutura.
    - O arquivo deve conter um símbolo de grupo espacial reconhecido ou a lista completa de operações de simetria. Só o número do grupo espacial não basta.
    - O ReciPro informa os ajustes dos parâmetros de cela exigidos pelo grupo espacial e os casos em que a simetria do sítio exige o uso da média dos parâmetros de deslocamento anisotrópicos.
    - Para todos os átomos, o cálculo usa fatores de espalhamento de átomos neutros, mesmo para íons como Fe³⁺.

### Como alterar os dados que o assistente recebe

Se quiser ver as figuras no chat ou enviar menos dados ao assistente, crie um arquivo de configuração.

| Opção | Dados que o assistente recebe sobre seus cristais |
|------|--------------|
| `by_origin` (padrão) | Fórmula química, grupo espacial, parâmetros de cela, número de sítios atômicos, tipos de parâmetros de deslocamento e contagens de sítios com valores ausentes, algumas condições de cálculo e grandezas geométricas como distâncias interplanares, ângulos e posições dos picos de difração de pó. Os cálculos de trajetórias de elétrons também retornam propriedades do material, como densidade e número atômico médio, e estatísticas da simulação. O assistente não recebe coordenadas atômicas, fatores de estrutura, figuras nem intensidades. |
| `strict` | Identificador do cristal, horários de importação, número de sítios atômicos, presença de parâmetros de deslocamento, identificador e tipo do cálculo, horário da solicitação, estado, tempo decorrido, códigos de erro e observações. Se uma observação puder revelar algo sobre a estrutura, só se informa que ela existe. Para seus cristais, ficam indisponíveis ferramentas como as de distâncias interplanares, indexação, difração de pó, projeção estereográfica e trajetórias de elétrons. |
| `all` | Cada ferramenta pode retornar a resposta completa, incluindo coordenadas atômicas, fatores de estrutura, figuras, intensidades e o caminho do arquivo CIF original, conforme o caso. Para arrays NumPy e `manifest.json`, `job_result` fornece apenas os caminhos dos arquivos. |

!!! warning "A opção `all` também vale para resultados anteriores"
    A opção vale para todos os assistentes e chats do mesmo usuário do Windows, incluindo cristais já importados e resultados anteriores. Os resultados dos cristais padrão e dos registros da AMCSD incluídos continuam disponíveis mesmo com `strict`, exceto as [orientações obtidas de padrões de EBSD medidos](#ebsd-image). Restaurar a configuração anterior não desfaz o envio dos dados.

??? info "Como criar o arquivo de configuração"

    Crie o arquivo abaixo em um editor de texto como o Bloco de Notas (confira se o nome do arquivo não termina em `.txt`). Se ele já existir, altere apenas o valor de `return_policy`. Escolha um dos três valores da tabela acima (o exemplo abaixo usa `strict`, que transmite o mínimo de informações). A opção entra em vigor na próxima chamada de uma ferramenta do ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    Se o arquivo não existir ou contiver apenas `{}`, o ReciPro usa `by_origin`. Por precaução, usa `strict` se não conseguir ler o arquivo ou se `return_policy` estiver escrito incorretamente ou tiver um valor inválido.

Essa configuração só controla o que o ReciPro retorna. Um assistente com acesso aos arquivos do computador também pode ler diretamente o CIF e os resultados. Os caminhos de arquivo que você digita no chat são enviados como estão: verifique se não contêm um nome de usuário ou de amostra que você queira manter em sigilo.

---

## Orientação a partir de um padrão de EBSD medido {#ebsd-image}

O ReciPro compara um padrão de EBSD medido com padrões calculados e encontra a orientação cristalina que melhor se ajusta. Informe o caminho completo da imagem e as condições de medição:

- fase cristalina, tensão de aceleração e inclinação da amostra
- tamanho de um pixel no detector (largura do detector ÷ largura da imagem)
- centro do padrão (a partir das bordas esquerda e superior da imagem) e distância da amostra ao detector. Cada programa de EBSD define esses valores de um jeito, portanto informe também o nome do programa
- inclinação do detector, se a tela não for vertical (medida a partir da horizontal: 90° = vertical; menos de 90° se a tela estiver voltada ligeiramente para cima)
- se a imagem está espelhada da esquerda para a direita em relação à vista do detector em direção à amostra

Use uma imagem em tons de cinza de um único grão em TIFF (8, 16 ou 32 bits), PNG, BMP ou JPEG (8 bits), com 64–2048 pixels por lado e no máximo 32 MB. Não é preciso remover o fundo. A posição do detector é ajustada junto com a orientação, em até 4 mm na lateral e na distância e em até 13 mm na vertical.

| Resultado | Significado |
|------|----------|
| `found` | Uma orientação se ajusta claramente melhor que as demais. |
| `ambiguous` | A orientação não está definida. Outra se ajusta quase tão bem (compare `comparison.png`, `comparison_2.png` etc.), a posição do detector chegou ao limite do intervalo (verifique o centro do padrão, a distância e o tamanho do pixel) ou o ajuste não é claro o bastante, por exemplo por causa de ruído, de poucas bandas de Kikuchi ou de uma fase incorreta (use uma parte maior da imagem, compare com outras fases possíveis ou verifique em `indexed.png` se os eixos de zona caem nos cruzamentos das bandas). |
| `not_found` | Nenhuma orientação se ajusta com clareza. Verifique a fase, as condições e a qualidade da imagem. Se apenas uma pequena parte da imagem for usada, amplie-a. |

!!! warning "Condições erradas também podem dar `found`"
    Um único padrão nem sempre permite perceber uma fase incorreta (sobretudo de estrutura parecida), uma inclinação errada ou uma imagem espelhada da esquerda para a direita. Confirme esses dados separadamente. Se você não tem certeza da fase, peça a orientação com cada fase possível na mesma imagem e compare o desvio (RMSE): normalmente ele é menor com a fase correta, embora a diferença possa ser pequena.

Na configuração padrão, o assistente recebe apenas o resultado da tabela acima, a melhor orientação com o desvio (RMSE) e a posição do detector, o tamanho da imagem em pixels e o número de pixels usados, e as configurações e observações do cálculo; com `strict`, nem isso. O mesmo vale para os cristais padrão e os registros da AMCSD, porque a imagem é sua. Para comparar as imagens, abra `comparison.png` e `indexed.png` na [pasta de resultados](#files). A pasta também guarda os valores dos pixels da sua imagem.

---

## Arquivos de resultados {#files}

Os resultados de SAED, CBED, STEM, HRTEM, EBSD e macros são salvos em subpastas com o nome do `job_id` dentro da pasta abaixo (cole o caminho na barra de endereços do Explorador de Arquivos). Você também pode perguntar “Onde fica a pasta de resultados?”.

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

As projeções estereográficas, os mapas de Kikuchi e os gráficos de trajetórias de elétrons não são salvos em arquivo. Para arquivos CIF seus, com `by_origin`, também não aparecem no chat: use o simulador correspondente no ReciPro.

??? info "Arquivos na pasta"

    | Arquivo | Conteúdo |
    |----------|------|
    | `pattern.png` | Padrão de difração de SAED ou CBED. Se houver várias espessuras, mostra o da última. |
    | `thickness_curves.png` | Na SAED dinâmica, intensidade em função da espessura, para várias espessuras. São exibidos até cinco grupos de curvas, em ordem de intensidade máxima ao longo da série. Reflexões com variações quase idênticas compartilham uma curva. A legenda indica quantas (por exemplo, ×6). |
    | `reflections.csv` | Índices, distância interplanar (nm), posição no espaço recíproco (nm⁻¹) e intensidade das reflexões de SAED. No cálculo dinâmico, há intensidades para cada espessura. |
    | `bright_field.png` | Disco transmitido (000, campo claro) de CBED para cada espessura. |
    | `disks.csv`, `disks.npy` | Em CBED, tabela com as intensidades média e máxima de cada disco e intensidades de todos os pixels dos discos em um array NumPy [espessura, disco, linha, coluna]. Para selecionar um disco, use o `disk_index` do CSV, que começa em zero. Os pixels fora do disco têm valor `NaN`. |
    | `haadf.png` (`bf.png`, `abf.png` ou `laadf.png` conforme o detector; `stem.png`, por exemplo, com ângulos do detector personalizados) | Imagens STEM para cada espessura e desfoco, com a mesma escala de cinza em toda a figura. |
    | `components.png` | Imagens STEM do sinal total, do espalhamento elástico e do espalhamento térmico difuso (TDS) para a última espessura e o desfoco mais próximo de 0 (escalas de cinza independentes). |
    | `haadf.npy` (nome conforme o detector), `series.csv` | Imagens STEM em formato numérico, em um array NumPy [espessura, desfoco, componente, linha, coluna] com os sinais total, elástico e de TDS, e estatísticas das imagens, incluindo média, mínimo e máximo. `rms_contrast` é o desvio padrão da intensidade total dividido pela média dessa intensidade. `tds_fraction` é a intensidade média de TDS dividida pela intensidade total média. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | Em HRTEM, imagens com escalas de cinza independentes (quando variam tanto a espessura quanto o desfoco, as linhas correspondem à espessura e as colunas ao desfoco; nos demais casos, da esquerda para a direita e de cima para baixo), as imagens em formato numérico (array NumPy [espessura, desfoco, linha, coluna]) e a média, o mínimo, o máximo e o contraste (max − min)/(max + min) de cada imagem. |
    | `pattern.png`, `pattern_flattened.png` (para várias orientações, `pattern_1.png`, `pattern_1_flattened.png` etc., além de `overview.png` e `overview_flattened.png`. Por padrão, só as visões gerais são retornadas; para obter padrões individuais, indique o número da orientação) | Padrão de EBSD calculado e padrão com correção de fundo. |
    | `patterns.npy`, `zone_axes.csv` | Intensidades de EBSD antes da correção de fundo em um array NumPy [orientação, linha, coluna] e posições dos eixos de zona em cada padrão. |
    | `comparison.png`, `indexed.png` (`comparison_2.png` etc. para os demais candidatos) | Orientação a partir de um padrão de EBSD, com as imagens medida e ajustada lado a lado e a imagem medida com os eixos de zona. |
    | `candidates.csv`, `measured.npy`, `fitted.npy`, `mask.npy` | Orientação a partir de um padrão de EBSD, com a tabela de candidatos, a imagem medida, as imagens ajustadas (array NumPy [candidato, linha, coluna]) e os pixels usados (1). |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro executada, argumentos, saída de `print()`, mensagens de erro e arquivos salvos pela macro. |
    | `show_*.cif`, `show_*.mcr` | Cristal e macro usados para abrir o resultado no ReciPro. |
    | `manifest.json` | Registro do cálculo com a versão do ReciPro, as condições solicitadas e as efetivamente usadas, as definições de grandezas como a intensidade e os hashes dos arquivos. |
    | `error.json` | Descrição do erro, se o cálculo falhar. |

---

## Solução de problemas

| Sintoma | O que verificar |
|------|----------|
| O assistente não usa o ReciPro | Inclua “Use o ReciPro” no pedido. Se não funcionar, verifique na [janela de integração com IA](#register) se o estado é **Registrado** e reinicie o assistente. |
| O ReciPro está registrado, mas nenhum cálculo funciona | Se o `ReciPro.exe` mudou de local, feche o assistente de IA e clique em **Atualizar**. |
| Nenhuma janela do ReciPro aparece | Isso é normal: os cálculos são executados em segundo plano. Para SAED, CBED, STEM e HRTEM, peça “Abra no ReciPro” para abrir o simulador. |
| As figuras do meu cristal não aparecem no chat | Na configuração padrão, o assistente não recebe as figuras ([Como usar seus próprios cristais](#own-crystals)). |
| Não consigo calcular imagens HAADF-STEM | Pelo menos um sítio ocupado precisa ter parâmetro de deslocamento positivo. Procure outro registro adequado às suas condições ou acrescente valores documentados ao arquivo CIF e importe-o novamente. |
| O cálculo não começa | Ele pode estar na fila (`queued`) à espera de outro cálculo do mesmo grupo ([lista de ferramentas](#tools)). Você pode pedir “Liste os cálculos em espera” e “Cancele aquele cálculo”. |
| A primeira busca demora ou falha | Se a versão portátil estiver no OneDrive (por exemplo, na Área de Trabalho), clique com o botão direito na pasta e escolha **Sempre manter neste dispositivo**. |
| Não consigo clicar em **Registrar** na versão portátil | Extraia todo o conteúdo do ZIP para uma pasta permanente e inicie o ReciPro nessa pasta. |
| Não consigo atualizar o ReciPro porque o arquivo está em uso | Espere os cálculos terminarem, feche o assistente e faça a atualização. |
| A causa não está clara | Consulte `error.json` na pasta de resultados, se houver, e o log de MCP do assistente. |

---

## Como autorizar o assistente a executar suas macros {#own-macros}

O assistente também pode executar macros que você salvou no [editor de macros](index.md). Uma macro só pode ser executada depois que você a autorizar.

!!! warning "Antes de autorizar uma macro"
    - A macro é executada com as suas permissões e pode ler, alterar e excluir arquivos. Autorize apenas macros que você entenda e que sejam seguras quaisquer que sejam os argumentos fornecidos pelo assistente.
    - Mesmo com `strict`, o assistente pode consultar os nomes e as descrições das macros autorizadas e os nomes, tipos, valores padrão e descrições dos argumentos. Com `by_origin` ou `all`, uma macro com `# mcp-return: output` também retorna a saída de `print()`, inclusive dados de cristais seus. Não inclua informações confidenciais em nenhum dos dois.

1. No ReciPro, abra o editor de macros em **Macro → Editor**. Como no exemplo abaixo, escreva no início da macro uma descrição e, se necessário, os argumentos. Dê à macro um nome exclusivo de até 200 caracteres e clique em **Add** (ou em **Replace** para alterar uma macro da lista).
2. Abra **Opções → Integração com IA (MCP)…** e clique em **Macros…**.
3. Selecione uma macro na lista, leia o conteúdo e marque a caixa correspondente. Em seguida, ative **Permitir que a IA execute as macros marcadas abaixo**. Não é preciso reiniciar o assistente.

A permissão vale para todos os assistentes registrados. Se alterar o nome ou o conteúdo de uma macro, autorize-a novamente. Para revogar a permissão, desmarque a caixa (uma macro já em execução continua; peça ao assistente que a cancele separadamente).

??? example "Exemplo de busca de cristais com uma distância interplanar específica na sua lista"

    Para cada cristal, a macro procura o plano (índices de −3 a 3) cuja distância interplanar mais se aproxima do valor indicado. A busca ignora as reflexões proibidas pelo grupo espacial e não calcula intensidades. **Com `by_origin` ou `all`, o assistente recebe os nomes dos cristais, os índices dos planos e as diferenças em relação à distância interplanar solicitada.**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    Depois de autorizar a macro, experimente fazer este pedido.

    > Use minha macro do ReciPro para descobrir quais cristais da minha lista têm um plano com distância interplanar de 2,355 ± 0,005 Å.

??? info "Linhas no início da macro"

    As linhas que começam com `# mcp` devem ficar antes de qualquer outra instrução.

    | Linha | Significado |
    |----|------|
    | `# mcp: description` | O que a macro faz (obrigatória). Outras linhas `# mcp:` dão continuidade à descrição. |
    | `# mcp-arg: name type default description` | Uma linha por argumento. Na macro, leia o valor com `mcp_args["name"]`. Os nomes têm até 40 letras ASCII, algarismos ou sublinhados e não começam com algarismo. Até 32 argumentos. A descrição pode ser omitida. |
    | `# mcp-return: output` | Permite que o assistente receba a saída de `print()`. Sem essa linha ou com `strict`, o assistente só fica sabendo do estado do cálculo e se a macro foi bem-sucedida. |

    Tipos de argumento, com um exemplo de valor padrão: `number` `3.34`, `integer` `5`, `boolean` `true`, `string` (texto) `"Quartz"`

??? info "Como a macro é executada e quais dados são enviados"

    - A macro é executada em uma nova instância do ReciPro com a **lista de cristais e as configurações** da última vez que você fechou o programa. As alterações feitas pela macro na lista e nas configurações não são salvas.
    - **Para testar a macro**, você pode executá-la primeiro no editor de macros (os argumentos assumem os valores padrão e a saída de `print()` não é exibida).
    - **Quantidade de saída**: até os primeiros 1.000.000 de caracteres da saída de `print()` são salvos no computador. Se uma macro com `# mcp-return: output` terminar com sucesso, até os primeiros 20.000 caracteres são passados ao assistente. Isso depende, também para execuções anteriores, da autorização da macro e da `return_policy` no momento da consulta do resultado.
    - **Erros**: as mensagens de erro ficam salvas no computador e não são passadas ao assistente.
    - **Ao salvar arquivos** sem indicar o caminho completo, a macro usa a subpasta `work` da pasta de resultados. Sempre informe um nome de arquivo, como em `ReciPro.File.SaveText(text, "result.txt")`. Se abrir uma caixa de diálogo para escolher um arquivo, a macro ficará à espera de uma resposta que nunca virá.
    - **Tempo limite**: a macro é interrompida 10 minutos (padrão) após o início do ReciPro que a executa. O assistente pode definir `timeout_minutes` entre 0,1 e 60 ao solicitar a execução, mas não pode prorrogar o prazo durante ela. Uma macro interrompida no meio pode já ter alterado arquivos.
    - **Após a revogação da permissão**, os nomes das macros executadas permanecem nos registros dos cálculos.

---

## Registro manual {#manual}

Em geral, basta [fazer o registro pelo ReciPro](#register). Para usar outro assistente ou gerenciar as configurações por conta própria, registre os valores abaixo.

| Item | Valor |
|------|----------|
| Transporte | stdio |
| Comando | Caminho completo de `ReciPro.exe`. Para a versão instalada, use `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`. Para a portátil, use o caminho de `ReciPro.exe` na pasta em que extraiu o ZIP. |
| Argumento | `--mcp` |

??? info "Exemplos por assistente de IA"

    **Claude Code** (requer a versão para terminal, use o PowerShell)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex e aplicativo do ChatGPT para desktop** (requer a versão do Codex para terminal, use o PowerShell)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop e Google Antigravity** (edite o arquivo de configuração)

    Para o Claude Desktop, edite `claude_desktop_config.json`, que se abre em **Settings → Developer → Edit Config**. Para o Antigravity, edite `%USERPROFILE%\.gemini\config\mcp_config.json`. O exemplo abaixo vale para um arquivo novo. Se o arquivo já tiver uma seção `mcpServers`, acrescente a entrada `recipro` dentro dessa seção. Substitua `<you>` pelo seu nome de usuário. Em JSON, escreva `\` duas vezes.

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

    Salve o arquivo e abra o assistente novamente.

---

## Lista de ferramentas {#tools}

As ferramentas do ReciPro usadas pelo assistente, com seus valores padrão e intervalos permitidos. Normalmente, você não precisa conhecer os nomes.

??? info "Busca de cristais, análise e representação gráfica"

    | Ferramenta | Função |
    |------|----------|
    | `resolve_crystal` | Localiza um cristal pelo nome, pela fórmula química ou pelo número AMCSD (por exemplo, "amcsd:0000501") e retorna o `crystal_id` usado pelas demais ferramentas. Aceita nomes em japonês para alguns cristais, como quartzo e silício. Se houver várias fases com a mesma fórmula (como SiO₂), retorna candidatos para cada fase. |
    | `search_crystals` | Filtra os registros da AMCSD por nome do mineral, elementos, grupo espacial, parâmetros de cela, densidade, temperatura e pressão, referência, distâncias interplanares e estrutura determinada pelas coordenadas atômicas (grupos como CO₃ ou tetraedros SiO₄, classe de silicato) e retorna o número de resultados e uma lista. A lista contém 50 registros por padrão e no máximo 500 (`limit` 0 para obter só a contagem). |
    | `import_input` | Lê um arquivo CIF no computador e retorna um `crystal_id`. `list_imported_crystals` lista os cristais importados. |
    | `forget_imported_crystal` | Exclui a cópia importada e os arquivos gravados por `crystal_structure`, exceto os editados ou em uso. |
    | `crystal_structure` | Retorna a cela unitária, o grupo espacial e os sítios atômicos (coordenadas, ocupação, letra de Wyckoff, simetria do sítio e parâmetros de deslocamento) e salva `structure.cif` e `atoms.csv` em `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. |
    | `crystal_geometry` | Distância interplanar, ângulo de Bragg, regra de extinção, planos equivalentes e fatores de estrutura (elétrons e raios X) de planos (hkl), período e direções equivalentes de [uvw], ângulos entre planos e direções e eixos de zona. |
    | `index_spot_pattern` | Retorna possíveis eixos de zona e índices para os cristais que você especificar (até oito), a partir das distâncias interplanares (Å) de dois pontos na mesma zona de Laue de ordem zero e do ângulo entre eles (graus), medido com vértice no feixe direto. Vários cristais são ordenados pela concordância com a medida. |
    | `holder_tilt` | Retorna os valores de Inclinação X e Inclinação Y que alinham o eixo de zona desejado ao feixe em um porta-amostras de dupla inclinação. Para indicar a orientação atual, use a de um padrão calculado ou informe as direções de dois pontos de índices conhecidos (0° à direita da tela, sentido anti-horário) e as inclinações atuais. O cálculo é o mesmo da [simulação do porta-amostras de MET](../7-diffraction-simulator/index.md). Os candidatos incluem os eixos equivalentes pela simetria de Laue e a direção oposta (defina `include_equivalent` como `false` para considerar só a direção especificada). `tilt_x_direction_deg` é a direção em que o feixe se desloca sobre o cristal quando Inclinação X aumenta, a 90° do eixo de rotação. Antes de usar o resultado, confira os limites e os sentidos de inclinação do porta-amostras e se há rotação ou inversão do padrão. |
    | `powder_pattern` | Posições, distâncias interplanares, intensidades relativas e multiplicidades dos picos de difração de pó (raios X, nêutrons, elétrons). As intensidades são cinemáticas. Para raios X, incluem o fator de Lorentz–polarização e, por padrão, a dispersão anômala (se não for possível calculá-la, ela é omitida e uma observação informa isso). |
    | `stereonet` | Traça uma projeção estereográfica dos polos de planos e das direções em rede de Wulff (equiangular) ou de Schmidt (equivalente em área). Você também pode indicar o centro e a direção vertical para cima e incluir planos equivalentes e círculos de zona. |
    | `kikuchi_map` | Mostra as bandas de Kikuchi em torno de um eixo de zona e as posições dos eixos de zona próximos. O escurecimento das linhas depende dos fatores de estrutura, não do contraste das bandas reais. Após o ajuste a um padrão experimental, é possível passar a orientação a `holder_tilt`. |
    | `electron_trajectory` | Simula trajetórias de elétrons em uma amostra de MEV pelo método de Monte Carlo (5–30 kV). Retorna os percentis 50, 90 e 95 da profundidade máxima de penetração, da profundidade e da dispersão lateral da perda de energia e da profundidade atingida pelos elétrons retroespalhados, além do coeficiente de retroespalhamento e de uma figura das trajetórias. Pressupõe uma amostra plana, homogênea e espessa, sem canalização. O rastreamento termina em 2 keV, e a energia restante não entra nas distribuições de perda de energia. A profundidade máxima atingida pelos elétrons retroespalhados difere da profundidade de informação do EBSD. Os valores variam um pouco de uma execução para outra. |

??? info "Cálculos em segundo plano"

    Informe a espessura e o desfoco (nm; o desfoco negativo indica subfoco) como valor único ou como início, fim e passo positivo. Os dois extremos são incluídos, e a diferença entre eles deve ser um múltiplo inteiro do passo. As imagens STEM e HRTEM são quadradas, com 8–512 pixels de lado e no máximo 4.194.304 pixels em toda a série.

    | Ferramenta | O que calcula | Principais valores padrão e limites |
    |------|----------|----------|
    | `simulate_saed` | Padrão de SAED e intensidades em função da espessura pelo método das ondas de Bloch. Com `kinematical`, calcula um padrão cinemático a partir dos fatores de estrutura da zona de Laue de ordem zero. | 200 kV. O cálculo dinâmico usa 240 feixes (`beams` de 8 a 1000) e espessura de 50 nm. Aceita até 1001 espessuras. O modelo cinemático ignora o número de feixes e a espessura. O limite padrão do módulo do vetor recíproco é 10 nm⁻¹ (`g_max_nm_inv` de 1 a 50). Use `reflections` para selecionar até 64 reflexões para a tabela e as curvas. |
    | `simulate_cbed` | Padrão de CBED e intensidade de cada disco pelo método das ondas de Bloch. | 200 kV, semiângulo de convergência de 6 mrad, resolução dos discos de 0,1 mrad/px, 64 feixes (8–1000) e espessura de 50 nm. Até 41 espessuras, de 2 a 600 pixels no diâmetro de cada disco e tamanho estimado do array de amplitudes de no máximo 2 GiB. Consulte `direction_spacing_mrad` para saber o espaçamento efetivo entre as direções de incidência. |
    | `simulate_stem` | Imagens STEM com espalhamento elástico e térmico difuso, um detector por vez. | 200 kV, HAADF, semiângulo de convergência de 25 mrad, resolução angular automática, sem aberrações, espessura de 20 nm, campo de 2 nm e pixel de 0,01 nm. Informe `detector`, com BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) ou HAADF (80–250 mrad), ou então `detector_mrad`, com ângulos personalizados (0 ≤ interno < externo ≤ 1000 mrad). Defina o [método de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) em `method` (padrão `auto`). `per_direction` também aceita `beams` (padrão 80, de 8 a 1000). Até 21 espessuras e 21 valores de desfoco, com limite de 64 imagens no total. Para mapas EDX, use a janela STEM ou uma macro. |
    | `simulate_hrtem` | Imagens HRTEM. Retorna também a resolução pontual e o limite de informação. | 200 kV, Cs de 1 mm, Cc de 1,4 mm, dispersão de energia de 0,8 eV, abertura da objetiva de 12 mrad, desfoco de Scherzer, 80 feixes (8–1000), espessura de 20 nm, campo de visão de 2 nm e pixel de 0,01 nm. O modelo padrão de formação da imagem é linear (`coherence_model` aceita `linear` ou `tcc`). Até 21 espessuras e 21 valores de desfoco, com limite de 64 imagens no total. |
    | `simulate_ebsd` | Padrões de EBSD pelo mesmo método do [simulador de EBSD](../12-ebsd-simulation.md). Para cada orientação, informe o plano paralelo à superfície da amostra e a direção que aponta no sentido da descida. | 20 kV, inclinação da amostra de −70° (mesmo sinal do simulador de EBSD, equivalente a +70° em `electron_trajectory`), 32 feixes por direção no master pattern (16–128), master pattern de 256 × 256 pontos (128, 256, 384 ou 512; 384 no simulador de EBSD), detector de 400 × 400 pixels e 2 milhões de elétrons incidentes. Até 12 orientações por vez. |
    | `fit_ebsd_orientation` | [Orientação cristalina a partir de um padrão de EBSD medido](#ebsd-image). | 20 kV, inclinação da amostra de −70°, inclinação do detector de 90° (tela vertical), ajuste da posição do detector (`refine_detector`), 32 feixes por direção no master pattern (16–128), master pattern de 384 × 384 pontos (128, 256, 384 ou 512) e 2 milhões de elétrons incidentes. `mask_circle` limita o ajuste a um círculo da imagem. |
    | `run_saved_macro` | Executa uma [macro que você autorizou](#own-macros) (listada por `list_saved_macros`) | Tempo limite de 10 minutos (`timeout_minutes` de 0,1 a 60) |

    Os cálculos são executados um por vez em cada um de três grupos: (1) SAED e HRTEM, (2) CBED, STEM e EBSD e (3) macros. Os grupos são executados em paralelo. Até 32 cálculos podem estar na fila ou em execução.

??? info "Gerenciamento dos cálculos"

    | Ferramenta | Função |
    |------|----------|
    | `job_status` | Andamento de um cálculo. Por padrão, aguarda até 10 segundos pelo término (`wait_s` de 0 a 50 segundos). |
    | `job_result` | Resumo, figuras e tabela de um cálculo concluído. As tabelas têm 200 linhas por padrão, com no máximo 1000 por chamada (`offset` para o restante). Use `artifact_id` para pedir uma figura específica. |
    | `job_list` | Cálculos armazenados neste computador, do mais recente ao mais antigo (20 por padrão, até 100). Defina `state` como `active` para listar apenas os não concluídos. |
    | `job_cancel` | Cancela um cálculo. `cancelling` indica que o pedido foi aceito; `cancelled`, que a execução parou. |
    | `show_result` | Abre um simulador do ReciPro com o cristal e as condições de um cálculo concluído de SAED, CBED, STEM ou HRTEM. O cálculo é repetido, portanto os resultados podem diferir dos salvos. A SAED dinâmica usa a última espessura da série. A simulação HRTEM começa automaticamente se for possível transferir as configurações com precisão. Para STEM, clique em **Simular**. Para CBED, só são transferidos o cristal, a orientação e a tensão de aceleração: selecione a iluminação convergente e informe novamente os parâmetros. Ao fechar esse ReciPro, as configurações e a lista de cristais não são salvas (as macros que você editar são salvas). |
    | `check_for_updates` | Informa se há uma versão mais recente do ReciPro. Não baixa nem instala nada. |

Para SAED, CBED, STEM e HRTEM, o valor padrão de `zone` é [001]. O eixo de zona aponta para o observador (+Z) e os elétrons se propagam ao longo de −Z. Para cristais em eixos hexagonais (a = b, α = β = 90°, γ = 120°), você também pode usar quatro índices [UVTW], em que U + V + T = 0, como [0001]. Use três índices para `up_hkl` e para `reflections` em SAED.

---

## Veja também

- [20. Macro](index.md)
- [20.3. Controle externo (linha de comando e pipe nomeado)](3-external-control.md)
- [7.1. Simulação de SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulação de CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. Simulação HRTEM](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. Simulação STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. Simulação de EBSD](../12-ebsd-simulation.md)
- [Apêndice A3.1. Cálculo dinâmico](../appendix/a3-bloch-wave/calculation.md)
