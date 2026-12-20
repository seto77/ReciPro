---
title: Como usar o ReciPro com assistentes de IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Como usar o ReciPro com assistentes de IA (MCP) — Prévia

Ao registrar o ReciPro em um **assistente de IA** como o Claude ou o ChatGPT, você pode buscar cristais e calcular padrões de difração e imagens de microscopia eletrônica com um pedido no chat. Não é preciso aprender comandos nem macros. Experimente pedir algo assim.

> Use o ReciPro para calcular o padrão de SAED do quartzo ao longo de [0001] pela teoria dinâmica, a 200 kV, para espessuras de 10 a 200 nm em passos de 10 nm. Mostre o padrão a 200 nm e como as intensidades variam com a espessura.

![Padrão de SAED do quartzo ao longo de [0001] para uma espessura de 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensidades difratadas pelo quartzo em função da espessura](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

Primeiro, [registre o ReciPro](#register) no assistente de IA que pretende usar. Depois disso, o próprio assistente inicia o ReciPro em segundo plano. Você pode deixar o programa fechado. Se já houver uma janela do ReciPro aberta, o assistente não herda o cristal nem a orientação dessa janela. Informe o cristal e as condições no chat.

!!! warning "Se você trabalha com dados inéditos"
    Os cálculos são feitos no seu computador, mas em geral o que você escreve no chat e as respostas do ReciPro ao assistente são enviados à nuvem. Por padrão, o ReciPro não envia ao assistente coordenadas atômicas, figuras nem intensidades obtidas de arquivos CIF seus. O assistente ainda pode receber esses dados se ler os arquivos diretamente ou pela saída de uma macro que você autorizou. Veja [Como usar seus próprios cristais](#own-crystals).

!!! note "O que é MCP?"
    O Model Context Protocol (MCP) é um padrão aberto que permite a assistentes de IA usar funções de outros programas. O suporte ao MCP no ReciPro está em fase de prévia. As funções e a forma de usá-las podem mudar.

---

## Assistentes de IA compatíveis

Você pode usar os aplicativos da tabela se estiverem instalados no mesmo computador Windows que o ReciPro.

| Nome no ReciPro | Aplicativos |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop e Claude Code (terminal e extensão do VS Code). Se o ReciPro encontrar os dois, faz o registro em ambos de uma só vez. |
| **ChatGPT/Codex** | Aplicativo do ChatGPT para desktop e Codex (terminal e extensão de IDE). No aplicativo do ChatGPT para desktop, selecione **Codex** e, em **Work in**, escolha **This computer**. Em um chat comum, talvez não seja possível chamar o ReciPro. |
| **Google Antigravity** | Aplicativo, IDE e versão para terminal do Antigravity. |

Assistentes de IA no navegador ou no celular não podem usar o ReciPro dessa forma. Se outro assistente puder iniciar um servidor MCP no seu computador, você pode [registrar o ReciPro manualmente](#manual).

---

## Registro pelo ReciPro {#register}

1. No ReciPro, abra **Opções → Integração com IA (MCP)…**.
2. Clique em **Registrar** ao lado do assistente que pretende usar. A janela mostra qual arquivo de configuração será alterado e o que vai mudar.
3. Feche o assistente de IA e clique em **Aplicar**. O ReciPro faz uma cópia de segurança de cada arquivo de configuração existente na mesma pasta do original. Para registrar o ReciPro em mais de uma linha, repita **Registrar** e **Aplicar** em cada uma delas.
4. Abra o assistente de IA novamente.

![Janela de integração com IA](../../assets/mcp/setup-pt.png){ width="530" }

### Como verificar o registro

Faça o pedido abaixo ao assistente de IA. Se ele pedir permissão para usar uma ferramenta, confira se ela pertence ao ReciPro antes de autorizar.

> Use o ReciPro para me informar a distância interplanar de (101) do quartzo e o número AMCSD do cristal usado.

Para o quartzo padrão, a distância interplanar esperada é de cerca de 3,34 Å e o número AMCSD é 0006362. Se o chat mostrar as chamadas de ferramentas, confira se `resolve_crystal` e `crystal_geometry` do ReciPro foram executadas com sucesso. O assistente pode saber os dois valores sem consultar o ReciPro.

??? info "Como atualizar ou remover o registro e interpretar as mensagens da janela"

    - **Após atualizar o ReciPro**, se o `ReciPro.exe` continuar no mesmo local, o registro continua válido. Se você moveu a pasta da versão portátil (ZIP) ou extraiu uma nova versão em outra pasta, abra esta janela na versão do ReciPro que pretende usar e clique em **Atualizar**. Feche o assistente, clique em **Aplicar** e abra o assistente novamente.
    - **Para remover o registro**, clique em **Remover**, feche o assistente e clique em **Aplicar**. Seus resultados, os cristais importados e as permissões das macros são mantidos.
    - Se aparecer **Configuração não encontrada**, inicie o assistente uma vez e reabra esta janela.
    - **Parcialmente registrado** indica que o ReciPro está registrado apenas no Claude Desktop ou apenas no Claude Code. A caixa **Alterações** mostra o estado de cada um.
    - **Nome em uso** indica que já existe outro registro com o nome `recipro` nas configurações do assistente. Confira a entrada existente. O ReciPro a mantém como está.
    - Se aparecer **Vários arquivos de configuração**, o ReciPro encontrou mais de um arquivo de configuração do Claude Desktop. Abra o que o Claude Desktop realmente usa e [registre o ReciPro manualmente](#manual).
    - Se aparecer **Não é seguro editar**, verifique o local, o formato e as permissões do arquivo de configuração. Nesse caso, o ReciPro não altera as configurações.

---

## O que você pode fazer e como pedir

| Tarefa | Exemplo de pedido |
|------|----------|
| Buscar um cristal | Encontre uma estrutura de forsterita determinada à temperatura e à pressão ambientes. Ela tem parâmetros de deslocamento atômico? |
| | Quantos registros da AMCSD contêm grupos CO₃? |
| Obter distâncias interplanares, ângulos e fatores de estrutura | Quais são as distâncias interplanares de (111) e (220) do silício e o ângulo entre as normais a esses planos? |
| | Compare os fatores de estrutura para elétrons das reflexões 111, 220 e 222 do silício. |
| Indexar um padrão de difração experimental | Em um padrão de difração de elétrons do silício, dois pontos correspondem a distâncias interplanares de 3,14 Å e 1,92 Å e formam um ângulo de 90° com vértice no feixe direto. Quais são os possíveis eixos de zona e índices? |
| Inclinar o porta-amostras | Primeiro simule um padrão SAED de silício [001]. Use essa orientação inicial com ambas as inclinações em 0°. Como ajusto o porta-amostras de dupla inclinação para alinhar [103] com o feixe? |
| Obter picos de difração de pó | Liste os picos de difração de raios X do quartzo em pó (Cu Kα1) para 2θ de 20 a 60°. |
| Traçar uma projeção estereográfica | Trace uma projeção estereográfica do silício centrada em [001], com os polos de {111} e {110}. |
| Traçar um mapa de Kikuchi | Trace um mapa de Kikuchi em torno de [110] do silício a 200 kV e marque os eixos de zona próximos. |
| Calcular padrões de difração de elétrons (SAED, CBED) | Calcule o padrão de CBED do silício [110] a 200 kV, com semiângulo de convergência de 3 mrad e espessura de 100 nm. |
| Calcular imagens STEM | Calcule imagens HAADF e BF do silício [110] a 200 kV, com semiângulo de convergência de 25 mrad, para espessuras de 10 a 40 nm em passos de 10 nm. |
| Calcular imagens HRTEM | Mostre imagens HRTEM do silício [110] com 20 nm de espessura, a 200 kV, para valores de desfoco de −80 a −40 nm em passos de 10 nm. |
| Calcular padrões de EBSD | Calcule o padrão de EBSD do silício a 20 kV com a amostra inclinada 70° em direção ao detector, a superfície paralela a (001) e [100] apontando no sentido da descida. |
| Estimar a penetração dos elétrons no MEV | Que profundidade os elétrons atingem quando um feixe de 15 kV incide perpendicularmente à superfície do quartzo? |
| Continuar nas janelas do ReciPro | Abra o simulador STEM do ReciPro com as configurações usadas para calcular aquela imagem STEM. |

Você também pode usar [seus arquivos CIF](#own-crystals) e [suas macros](#own-macros).

### Condições de cálculo

- Convém informar desde o início as condições importantes, como tensão de aceleração, espessura e semiângulo de convergência. Para as demais, o ReciPro usa os valores padrão ou o assistente escolhe os valores.
- O ReciPro retorna um resumo das condições de cálculo e **observações** sobre os valores padrão e as limitações. Quando o assistente busca o cristal, você também pode conferir o registro usado. Se esses dados não aparecerem no chat, peça “Mostre as condições, o registro do cristal e as observações deste cálculo”.
- Você pode usar os cristais padrão (quartzo e silício), cerca de 22.000 registros do banco de estruturas cristalinas **AMCSD** que acompanha o ReciPro e seus próprios arquivos CIF. Para obter uma estrutura específica, informe o número AMCSD, o grupo espacial, a temperatura ou a pressão.

??? info "Escolha do registro e parâmetros de deslocamento atômico"

    - Para escolher entre registros da mesma fase, o ReciPro leva em conta se a estrutura é experimental ou resulta de um modelo, a proximidade da temperatura e da pressão em relação aos valores pedidos e a disponibilidade de parâmetros de deslocamento. Por padrão, adota condições ambientes. Para ordenar os registros, atribui 298 K e 0 GPa aos valores ausentes. Por padrão, retorna até cinco candidatos. Um cristal padrão solicitado pelo nome tem preferência.
    - “Quartzo” é o quartzo dextrógiro (AMCSD 0006362). Para obter a outra forma, peça “quartzo levógiro”. O “silício” padrão combina a estrutura da AMCSD 0012843 com o parâmetro de deslocamento isotrópico B = 0,4691 Å² a 293 K de Flensburg e Stewart (1999). Se você pedir diretamente a entrada AMCSD 0012843, esse valor de B não será acrescentado.
    - Os parâmetros de deslocamento entram no cálculo da atenuação das intensidades difratadas pelas vibrações térmicas e do espalhamento térmico difuso. Quando falta o valor de um sítio, o ReciPro usa B = 0 (0,5 Å² em EBSD) e informa isso em uma observação. Se nenhum sítio ocupado tiver parâmetro de deslocamento positivo, não será possível calcular imagens STEM para detectores com semiângulo interno maior ou igual ao de convergência, como o HAADF. Para ângulos internos menores, o ReciPro calcula a imagem da rede estática, sem espalhamento térmico difuso.

### Cálculos demorados

Dependendo das condições, cálculos de STEM, CBED e EBSD podem levar vários minutos ou mais. O `job_id` informado no início identifica o cálculo solicitado. Se o resultado não aparecer, peça “Espere este cálculo terminar e mostre os resultados e as observações”. Você pode usar o identificador para recuperar os resultados depois. Mesmo que você feche o chat, o cálculo continua. Mais tarde, você pode pedir “Liste os cálculos que o ReciPro executou hoje” ou “Cancele aquele cálculo”. Reiniciar o computador interrompe os cálculos em andamento.

### Uso quantitativo {#quantitative}

- Os tons de cinza e os tamanhos dos pontos nas figuras são ajustados para facilitar a visualização. Para comparar intensidades, use os valores numéricos dos arquivos CSV e dos arrays NumPy salvos na [pasta de resultados](#files).
- Varie um parâmetro por vez e verifique se as intensidades de interesse variam pouco o suficiente para a sua aplicação. Em STEM, mantenha o método fixo e reduza o passo angular. Em seguida, varie o limite de espalhamento elástico e o número de camadas HOLZ no método Matriz comum ou o número de ondas difratadas no método Por direção. Veja [precisão e limites do STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).
- Confira se a estrutura cristalina e os parâmetros de deslocamento são adequados à amostra.

??? info "Definição das intensidades"

    | Cálculo | Intensidade |
    |------|------|
    | SAED (dinâmica) | Intensidade \|ψ~g~\|² de cada onda difratada na superfície de saída, para uma onda incidente de amplitude 1. Não há normalização por espessura. |
    | SAED (cinemática) | Quadrado do módulo do fator de estrutura para elétrons, \|F~g~\|², e intensidade relativa à reflexão mais intensa de toda a faixa de cálculo, mesmo que você peça apenas algumas reflexões. A tabela informa o erro de excitação. Nem o erro de excitação nem a espessura entram na ponderação das intensidades. |
    | CBED | Intensidade difratada em cada direção de incidência, para uma onda incidente de amplitude 1. Onde há sobreposição de discos, a figura mostra a soma das intensidades, sem calcular a interferência. |
    | STEM | Fração estimada de elétrons incidentes que chegam ao detector, incluindo o espalhamento elástico e o térmico difuso. Se o limite de espalhamento elástico no método Matriz comum for menor que o ângulo interno do detector, a imagem incluirá apenas o espalhamento térmico difuso previsto pelo modelo. O sinal real do detector também pode incluir espalhamento elástico. |
    | HRTEM | Intensidade relativa à intensidade incidente na ausência de amostra e de abertura da objetiva. |
    | EBSD | Unidades arbitrárias. |

---

## Como usar seus próprios cristais (CIF) {#own-crystals}

Informe o caminho completo de um arquivo CIF no computador. No Explorador de Arquivos, clique com o botão direito no arquivo e escolha **Copiar como caminho**. Se os dados forem inéditos, evite anexar o CIF ao chat. Peça ao assistente que use a ferramenta `import_input` do ReciPro sem que o próprio assistente leia o conteúdo do arquivo.

> Use o ReciPro para ler C:\Users\me\Desktop\sample.cif e calcular o padrão de SAED ao longo de [110] a 200 kV para uma espessura de 50 nm.

Na configuração padrão, o assistente recebe a fórmula química, o grupo espacial, os parâmetros de cela e dados semelhantes, mas **não recebe coordenadas atômicas, figuras nem intensidades**. Para ver as figuras salvas, pergunte “Onde fica a pasta de resultados?” e abra a pasta. Para SAED, CBED, STEM e HRTEM, você também pode pedir “Abra no ReciPro” para transferir parte ou a totalidade das configurações ao simulador e repetir o cálculo.

O ReciPro mantém uma cópia da estrutura no computador para que você possa usá-la também em outro chat. Você pode pedir “Liste os cristais importados” ou “Exclua a cópia deste cristal”. Ao excluir a cópia, o arquivo CIF original e as pastas de resultados permanecem intactos. Essas pastas podem conter o caminho do arquivo original e um arquivo `show_*.cif` criado para abrir o cálculo no ReciPro. O identificador do cristal perde a validade. Para usar `show_result` com um cálculo anterior desse cristal, importe novamente o mesmo bloco de dados do mesmo arquivo CIF.

??? info "Quais arquivos CIF o ReciPro pode ler"

    - O ReciPro não lê arquivos em rede nem arquivos maiores que 8 MiB.
    - Se mais de um bloco de dados contiver tanto os parâmetros de cela quanto os sítios atômicos, indique o número do bloco (`block_index`, 1–1000). Conte a partir do primeiro bloco do arquivo, inclusive os blocos sem estrutura.
    - O arquivo deve conter um símbolo de grupo espacial reconhecido ou a lista completa de operações de simetria. Só o número do grupo espacial não basta.
    - O ReciPro informa os ajustes dos parâmetros de cela exigidos pelo grupo espacial e os casos em que a simetria do sítio exige o uso da média dos parâmetros de deslocamento anisotrópicos.
    - Para todos os átomos, o cálculo usa fatores de espalhamento de átomos neutros, mesmo para íons como Fe³⁺.

### Como alterar os dados que o assistente recebe

Se quiser ver as figuras no chat ou enviar menos dados ao assistente, crie um arquivo de configuração. Em geral, essa etapa é dispensável.

| Opção | Dados que o assistente recebe sobre seus cristais |
|------|--------------|
| `by_origin` (padrão) | Fórmula química, grupo espacial, parâmetros de cela, número de sítios atômicos, tipos de parâmetros de deslocamento e contagens de sítios com valores ausentes, algumas condições de cálculo e grandezas geométricas como distâncias interplanares, ângulos e posições dos picos de difração de pó. Os cálculos de trajetórias de elétrons também retornam propriedades do material, como densidade e número atômico médio, e estatísticas da simulação. O assistente não recebe coordenadas atômicas, fatores de estrutura, figuras nem intensidades. |
| `strict` | Identificador do cristal, horários de importação, número de sítios atômicos, presença de parâmetros de deslocamento, identificador e tipo do cálculo, horário da solicitação, estado, tempo decorrido, códigos de erro e observações. Se uma observação puder revelar algo sobre a estrutura, só se informa que ela existe. Para seus cristais, ficam indisponíveis ferramentas como as de distâncias interplanares, indexação, difração de pó, projeção estereográfica e trajetórias de elétrons. |
| `all` | Cada ferramenta pode retornar a resposta completa, incluindo coordenadas atômicas, fatores de estrutura, figuras, intensidades e o caminho do arquivo CIF original, conforme o caso. Para arrays NumPy e `manifest.json`, `job_result` fornece apenas os caminhos dos arquivos. |

!!! warning "A opção `all` também vale para resultados anteriores"
    A opção vale para todos os assistentes e chats que compartilham as configurações de MCP do ReciPro do mesmo usuário do Windows. Isso inclui cristais já importados e resultados anteriores. Os resultados dos cristais padrão e dos registros da AMCSD incluídos continuam disponíveis mesmo com `strict`. Restaurar a configuração anterior não desfaz o envio dos dados.

??? info "Como criar o arquivo de configuração"

    Crie o arquivo abaixo em um editor de texto como o Bloco de Notas. Se ele já existir, mantenha as demais linhas e altere apenas o valor de `return_policy`. O exemplo reduz ao mínimo os dados enviados. Para permitir figuras no chat, troque `"strict"` por `"all"`. Para restaurar o padrão, use `"by_origin"`. Confira se o nome do arquivo não termina em `.txt`. A opção entra em vigor na próxima chamada de uma ferramenta do ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    Se o arquivo não existir ou contiver apenas `{}`, o ReciPro usa `by_origin`. Por precaução, usa `strict` se não conseguir ler o arquivo, se o nome `return_policy` estiver escrito incorretamente ou se o valor for inválido.

Essa configuração só controla o que o ReciPro retorna. Um assistente com acesso aos arquivos do computador também pode ler diretamente o CIF e os resultados. O assistente recebe o caminho exatamente como você o digita no chat. Verifique se o caminho não contém um nome de usuário ou de amostra que você queira manter em sigilo.

---

## Arquivos de resultados {#files}

O ReciPro salva os resultados de SAED, CBED, STEM, HRTEM, EBSD e macros no seu computador, em uma subpasta por cálculo com o nome do respectivo `job_id`. Para acessar as subpastas, cole o caminho abaixo na barra de endereços do Explorador de Arquivos. Você também pode perguntar “Onde fica a pasta de resultados?”.

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

O ReciPro não salva em arquivo as projeções estereográficas, os mapas de Kikuchi nem os gráficos de trajetórias de elétrons. Para arquivos CIF seus, com `by_origin`, essas figuras também não aparecem no chat. Para vê-las no computador, use o simulador correspondente no ReciPro.

??? info "Arquivos na pasta"

    | Arquivo | Conteúdo |
    |----------|------|
    | `pattern.png` | Padrão de difração de SAED ou CBED. Se houver várias espessuras, mostra o da última. |
    | `thickness_curves.png` | Na SAED dinâmica, intensidade em função da espessura, se houver mais de uma espessura e pelo menos um feixe difratado além do transmitido. São exibidos até cinco grupos de curvas, em ordem de intensidade máxima ao longo da série. Reflexões com variações quase idênticas compartilham uma curva. A legenda indica quantas (por exemplo, ×6). |
    | `reflections.csv` | Índices, distância interplanar (nm), posição no espaço recíproco (nm⁻¹) e intensidade das reflexões de SAED. No cálculo dinâmico, há intensidades para cada espessura. |
    | `bright_field.png` | Disco transmitido (000, campo claro) de CBED para cada espessura. |
    | `disks.csv`, `disks.npy` | Em CBED, tabela com as intensidades média e máxima de cada disco e intensidades de todos os pixels dos discos em um array NumPy [espessura, disco, linha, coluna]. Para selecionar um disco, use o `disk_index` do CSV, que começa em zero. Os pixels fora do disco têm valor `NaN`. Discos sobrepostos são armazenados separadamente. |
    | `haadf.png` (ou `bf.png`, `abf.png`, `laadf.png`). O nome muda para `stem.png` se você personalizar os ângulos do detector ou se o semiângulo de convergência mudar a classificação da predefinição entre campo claro e campo escuro. | Imagens STEM para cada espessura e desfoco, com a mesma escala de cinza em toda a figura. |
    | `components.png` | Imagens STEM do sinal total, do espalhamento elástico e do espalhamento térmico difuso (TDS) para a última espessura e o desfoco mais próximo de 0. Cada imagem tem sua própria escala de cinza. |
    | `haadf.npy` (nome conforme o detector), `series.csv` | Imagens STEM em formato numérico, em um array NumPy [espessura, desfoco, componente, linha, coluna] com os sinais total, elástico e de TDS, e estatísticas das imagens, incluindo média, mínimo e máximo. `rms_contrast` é o desvio padrão da intensidade total dividido pela média dessa intensidade. `tds_fraction` é a intensidade média de TDS dividida pela intensidade total média. Ambos os campos ficam em branco se a intensidade total média for zero. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | Imagens HRTEM com uma escala de cinza por painel. Quando variam tanto a espessura quanto o desfoco, as linhas correspondem à espessura e as colunas ao desfoco. Nos demais casos, leia da esquerda para a direita e de cima para baixo. O array NumPy tem dimensões [espessura, desfoco, linha, coluna]. O CSV informa média, mínimo, máximo e contraste, definido como (max − min)/(max + min) ou zero se o denominador for menor ou igual a zero. |
    | `pattern.png`, `pattern_flattened.png` (para várias orientações, `pattern_1.png`, `pattern_1_flattened.png` etc., além de `overview.png` e `overview_flattened.png`). Quando há várias orientações, o assistente recebe por padrão só as visões gerais. Para obter padrões individuais, indique o número da orientação. | Padrão de EBSD calculado e padrão com correção de fundo. |
    | `patterns.npy`, `zone_axes.csv` | Intensidades de EBSD antes da correção de fundo em um array NumPy [orientação, linha, coluna] e posições dos eixos de zona em cada padrão. |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro executada, argumentos, saída de `print()`, mensagens de erro e arquivos salvos pela macro. |
    | `show_*.cif`, `show_*.mcr` | Cristal e macro usados para abrir o resultado no ReciPro. |
    | `manifest.json` | Registro do cálculo com a versão do ReciPro, as condições solicitadas e as efetivamente usadas, as definições de grandezas como a intensidade e os hashes dos arquivos. |
    | `error.json` | Descrição do erro, se o cálculo falhar. |

---

## Solução de problemas

| Sintoma | O que verificar |
|------|----------|
| O assistente não usa o ReciPro | Inclua “Use o ReciPro” no pedido. Se não funcionar, verifique na [janela de integração com IA](#register) se o estado é **Registrado**. Feche o assistente e abra-o novamente. |
| O ReciPro está registrado, mas nenhum cálculo funciona | Confira se o `ReciPro.exe` mudou de local. Nesse caso, clique em **Atualizar** e depois em **Aplicar**. |
| Nenhuma janela do ReciPro aparece | É normal que os cálculos sejam executados em segundo plano. Para SAED, CBED, STEM e HRTEM, peça “Abra no ReciPro” para reutilizar as configurações da simulação. Para ver as figuras salvas, abra a [pasta de resultados](#files). |
| As figuras do meu cristal não aparecem no chat | Por padrão, o assistente não recebe essas figuras. Veja [Como usar seus próprios cristais](#own-crystals). |
| Não consigo calcular imagens HAADF-STEM | Verifique se algum sítio ocupado tem parâmetro de deslocamento efetivo positivo. Se nenhum tiver, procure um registro adequado ou acrescente valores documentados apropriados à amostra e à temperatura e importe o CIF novamente. |
| O cálculo não começa | Confira o estado do cálculo. Se aparecer `queued`, o cálculo pode estar na fila à espera de outro do mesmo grupo (veja a [lista de ferramentas](#tools)). Você pode pedir “Liste os cálculos em espera” e “Cancele aquele cálculo”. |
| A primeira busca demora ou falha | Se a versão portátil estiver no OneDrive (por exemplo, na Área de Trabalho), clique com o botão direito na pasta e escolha **Sempre manter neste dispositivo**. |
| Não consigo clicar em **Registrar** na versão portátil | Extraia todo o conteúdo do ZIP para uma pasta permanente e inicie o ReciPro nessa pasta. |
| Não consigo atualizar o ReciPro porque o arquivo está em uso | Espere os cálculos terminarem, feche o assistente e faça a atualização. |
| A causa não está clara | Se houver um arquivo `error.json` na pasta de resultados, consulte a descrição do erro. O log de MCP do assistente também contém as mensagens do ReciPro. |

---

## Como autorizar o assistente a executar suas macros {#own-macros}

O assistente também pode executar macros que você salvou no [editor de macros](index.md). Isso é útil para trabalhar com sua lista de cristais e repetir operações frequentes. O assistente só pode executar as macros que você autorizar.

!!! warning "Antes de autorizar uma macro"
    - A macro é executada com as suas permissões e pode ler, alterar e excluir arquivos. Autorize apenas macros que você entenda e que sejam seguras quaisquer que sejam os argumentos fornecidos pelo assistente.
    - Mesmo com `strict`, o assistente pode consultar os nomes e as descrições das macros autorizadas e os nomes, tipos, valores padrão e descrições dos argumentos. Com `by_origin` ou `all`, uma macro com `# mcp-return: output` também pode retornar a saída de `print()`, inclusive dados de cristais seus. Evite incluir informações confidenciais nesses campos e na saída.

1. No ReciPro, abra o editor de macros em **Macro → Editor**. Como no exemplo abaixo, escreva no início da macro uma descrição e, se necessário, os argumentos. Dê à macro um nome exclusivo de até 200 caracteres e clique em **Add** (ou em **Replace** para alterar uma macro da lista).
2. Abra **Opções → Integração com IA (MCP)…** e clique em **Macros…**.
3. Selecione uma macro na lista, leia o conteúdo e marque a caixa correspondente. Em seguida, ative **Permitir que a IA execute as macros marcadas abaixo**. A escolha é salva na hora. Não é preciso reiniciar o assistente.

A permissão vale para todos os assistentes registrados. Se alterar o nome ou o conteúdo de uma macro, autorize-a novamente. Para revogar a permissão, desmarque a caixa. Isso não interrompe uma macro em execução. Se necessário, peça ao assistente que a cancele separadamente.

??? example "Exemplo de busca de cristais com uma distância interplanar específica na sua lista"

    Para cada cristal, a macro procura, entre os planos com índices de −3 a 3, aquele cuja distância interplanar mais se aproxima do valor indicado. A busca ignora as reflexões proibidas pelo grupo espacial e não calcula intensidades. **Com `by_origin` ou `all`, o assistente recebe os nomes dos cristais, os índices dos planos e as diferenças em relação à distância interplanar solicitada.**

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

    As linhas que começam com `# mcp` devem ficar no início da macro, antes de qualquer instrução.

    | Linha | Significado |
    |----|------|
    | `# mcp: description` | Descreve o que a macro faz. Essa linha é obrigatória. Outras linhas `# mcp:` dão continuidade à descrição. |
    | `# mcp-arg: name type default description` | Use uma linha por argumento. Na macro, leia o valor com `mcp_args["name"]`. O nome pode ter até 40 caracteres entre letras ASCII, algarismos e sublinhados. Deve começar com uma letra ASCII ou um sublinhado. São permitidos até 32 argumentos. A descrição é opcional. |
    | `# mcp-return: output` | Permite que o assistente receba a saída de `print()`. Sem essa linha ou com `strict`, a saída fica no computador. O assistente ainda pode consultar o estado do cálculo e verificar se a execução da macro foi bem-sucedida. |

    A tabela mostra os tipos de argumento e como escrever os valores padrão.

    | Tipo | Conteúdo | Exemplo de valor padrão |
    |----|------|------|
    | `number` | Número | `3.34` |
    | `integer` | Inteiro | `5` |
    | `boolean` | Verdadeiro ou falso | `true` |
    | `string` | Texto | `"Quartz"` |

??? info "Como a macro é executada e quais dados são enviados"

    - A macro é executada em uma nova instância do ReciPro com a **lista de cristais e as configurações** da última vez que você fechou o programa. As alterações feitas pela macro na lista e nas configurações não são salvas.
    - **Para testar a macro**, execute-a primeiro no editor de macros. Nesse caso, os argumentos assumem os valores padrão e a saída de `print()` não é exibida.
    - O ReciPro salva no computador **até os primeiros 1.000.000 de caracteres** da saída de `print()`. O assistente recebe até os primeiros 20.000 caracteres se a macro tiver terminado com sucesso, contiver `# mcp-return: output` e, no momento da consulta, continuar autorizada com o mesmo nome e conteúdo. Com `strict`, a saída fica no computador. A configuração vigente na consulta também se aplica a execuções anteriores.
    - **Se a macro parar por causa de um erro**, a mensagem fica salva no computador. O assistente não a recebe.
    - **Ao salvar arquivos** sem indicar o caminho completo, a macro usa a subpasta `work` da pasta de resultados. Sempre informe um nome de arquivo, como em `ReciPro.File.SaveText(text, "result.txt")`. Se abrir uma caixa de diálogo para escolher um arquivo, a macro ficará à espera de uma resposta que nunca virá.
    - **O tempo limite** padrão é de 10 minutos a partir do início do processo do ReciPro que executa a macro. Ao solicitar a execução, o assistente pode definir `timeout_minutes` entre 0,1 e 60. Não é possível prorrogar o prazo durante a execução. Uma macro interrompida pode já ter alterado arquivos.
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

    Para o Claude Desktop, edite `claude_desktop_config.json`, que se abre em **Settings → Developer → Edit Config**. Para o Antigravity, edite `%USERPROFILE%\.gemini\config\mcp_config.json`. O exemplo abaixo vale para um arquivo novo. Se o arquivo já tiver uma seção `mcpServers`, mantenha os demais registros e acrescente a entrada `recipro` dentro dessa seção. Substitua `<you>` pelo seu nome de usuário. Em JSON, escreva `\` duas vezes.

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

O assistente usa as ferramentas do ReciPro descritas a seguir. Você pode consultar a lista para conferir valores padrão e intervalos permitidos, sem precisar memorizar os nomes.

??? info "Busca de cristais, análise e representação gráfica"

    | Ferramenta | Função |
    |------|----------|
    | `resolve_crystal` | Localiza um cristal pelo nome, pela fórmula química ou pelo número AMCSD (por exemplo, "amcsd:0000501") e retorna o `crystal_id` usado pelas demais ferramentas. Aceita nomes em japonês para alguns cristais, como quartzo e silício. Se houver várias fases com a mesma fórmula (como SiO₂), retorna candidatos para cada fase. |
    | `search_crystals` | Filtra os registros da AMCSD por nome do mineral, elementos, grupo espacial, parâmetros de cela, densidade, temperatura, pressão, referência, distâncias interplanares e outros critérios. Retorna o total de resultados e uma lista de registros. Cada página contém 50 registros por padrão e no máximo 500. Para obter só a contagem, defina `limit` como 0. Também filtra pela presença de grupos como CO₃ ou tetraedros SiO₄ e pela classe de silicato, ambas determinadas pelas coordenadas atômicas. |
    | `import_input` | Lê um arquivo CIF no computador e retorna um `crystal_id`. |
    | `list_imported_crystals` | Retorna a lista de cristais importados. |
    | `forget_imported_crystal` | Exclui a cópia importada e os arquivos gravados por `crystal_structure`, exceto os editados ou em uso. Os arquivos nas pastas dos cálculos, inclusive `show_*.cif`, permanecem no computador. |
    | `crystal_structure` | Examina a cela unitária, o grupo espacial e os sítios atômicos (coordenadas, ocupação, letra de Wyckoff, simetria do sítio e parâmetros de deslocamento). Salva `structure.cif` e `atoms.csv` em uma pasta própria do cristal em `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. Para cristais seus, o assistente só recebe a tabela de átomos com `all`. |
    | `crystal_geometry` | Para planos (hkl), retorna a distância interplanar, o ângulo de Bragg, a regra de extinção, os planos equivalentes e os fatores de estrutura para elétrons e raios X. Para uma direção [uvw], informa o período de repetição e as direções equivalentes. Também calcula ângulos entre planos e direções e determina os eixos de zona. |
    | `index_spot_pattern` | Retorna possíveis eixos de zona e índices para até oito cristais candidatos. Informe as distâncias interplanares (Å) de dois pontos na mesma zona de Laue de ordem zero e o ângulo entre eles (graus), com vértice no feixe direto. Se você indicar vários cristais, a ferramenta os ordena pela concordância com a medida. |
    | `holder_tilt` | Retorna os valores de Inclinação X e Inclinação Y que alinham o eixo de zona desejado ao feixe em um porta-amostras de dupla inclinação. Para indicar a orientação atual, use a de um padrão calculado ou informe as direções de dois pontos de índices conhecidos (0° à direita da tela, sentido anti-horário) e as inclinações atuais. O cálculo é o mesmo da [simulação do porta-amostras de MET](../7-diffraction-simulator/index.md). Por padrão, os candidatos incluem os eixos equivalentes pela simetria de Laue, inclusive a direção oposta. Para considerar só a direção especificada, defina `include_equivalent` como `false`. O ângulo `tilt_x_direction_deg` indica a direção em que o feixe se desloca sobre o cristal quando Inclinação X aumenta. Essa direção forma 90° com o eixo de rotação. Antes de usar o resultado, confira os limites e os sentidos de inclinação do porta-amostras e se há rotação ou inversão do padrão. |
    | `powder_pattern` | Retorna posições, distâncias interplanares, intensidades relativas e multiplicidades dos picos de difração de pó (raios X, nêutrons, elétrons). As intensidades são cinemáticas. Para raios X, o ReciPro inclui o fator de Lorentz–polarização e, por padrão, a dispersão anômala. Se a biblioteca necessária estiver indisponível, omite a dispersão anômala e informa isso em uma observação. Para cristais seus, `by_origin` omite as intensidades. |
    | `stereonet` | Traça uma projeção estereográfica dos polos de planos e das direções em rede de Wulff (equiangular) ou de Schmidt (equivalente em área). Você também pode indicar o centro e a direção vertical para cima e incluir planos equivalentes e círculos de zona. |
    | `kikuchi_map` | Mostra as bandas de Kikuchi em torno de um eixo de zona e as posições dos eixos de zona próximos. O escurecimento das linhas depende dos fatores de estrutura. Não se calcula o contraste real das bandas. Após o ajuste a um padrão experimental, é possível passar a orientação a `holder_tilt`. |
    | `electron_trajectory` | Simula trajetórias de elétrons em uma amostra de MEV pelo método de Monte Carlo (5–30 kV). Retorna os percentis 50, 90 e 95 da profundidade máxima de penetração, da profundidade e da dispersão lateral da perda de energia e da profundidade atingida pelos elétrons retroespalhados, além do coeficiente de retroespalhamento e de uma figura das trajetórias. Pressupõe uma amostra plana, homogênea e espessa, sem canalização. O rastreamento termina em 2 keV. A energia restante não entra nas distribuições de perda de energia. A profundidade máxima atingida pelos elétrons retroespalhados difere da profundidade de informação do EBSD. Como a simulação usa números aleatórios, os valores variam um pouco de uma execução para outra. |

??? info "Cálculos em segundo plano"

    Informe a espessura e o desfoco em nm, como valor único ou como série com início, fim e passo positivo. Os dois extremos são incluídos e a diferença entre o valor final e o inicial deve ser um múltiplo inteiro do passo. O desfoco negativo indica subfoco. As imagens STEM e HRTEM são quadradas, com 8–512 pixels de lado e no máximo 4.194.304 pixels em toda a série. A memória e os demais recursos disponíveis podem impor limites menores.

    | Ferramenta | O que calcula | Principais valores padrão e limites |
    |------|----------|----------|
    | `simulate_saed` | Padrão de SAED e intensidades em função da espessura pelo método das ondas de Bloch. Com `kinematical`, calcula um padrão cinemático a partir dos fatores de estrutura da zona de Laue de ordem zero. | 200 kV. O cálculo dinâmico usa 240 feixes (`beams` de 8 a 1000) e espessura de 50 nm. Aceita até 1001 espessuras. O modelo cinemático ignora o número de feixes e a espessura. O limite padrão do módulo do vetor recíproco é 10 nm⁻¹ (`g_max_nm_inv` de 1 a 50). Use `reflections` para selecionar até 64 reflexões para a tabela e as curvas sem alterar o padrão completo. |
    | `simulate_cbed` | Padrão de CBED e intensidade de cada disco pelo método das ondas de Bloch. | 200 kV, semiângulo de convergência de 6 mrad, resolução dos discos de 0,1 mrad/px, 64 feixes (8–1000) e espessura de 50 nm. Até 41 espessuras, de 2 a 600 pixels no diâmetro de cada disco e tamanho estimado do array de amplitudes de no máximo 2 GiB. Consulte `direction_spacing_mrad` para saber o espaçamento efetivo entre as direções de incidência. |
    | `simulate_stem` | Imagens STEM com espalhamento elástico e térmico difuso, um detector por vez. | 200 kV, HAADF, semiângulo de convergência de 25 mrad, resolução angular de 0,4 mrad, sem aberrações, espessura de 20 nm, campo de 2 nm e pixel de 0,01 nm. Há detectores BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) e HAADF (80–250 mrad). Para ângulos personalizados, use `detector_mrad` (0 ≤ interno < externo ≤ 1000 mrad). Informe apenas um dos dois parâmetros, `detector` ou `detector_mrad`. Defina o [método de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) em `method` (padrão `auto`). Para `shared_matrix`, use `holz_layers` (0–8) e `elastic_limit_mrad` (do semiângulo de convergência até 250 mrad). O valor de cada parâmetro omitido é escolhido automaticamente. Para `per_direction`, use `beams` (padrão 80, de 8 a 1000). Até 21 espessuras e 21 valores de desfoco, com limite de 64 imagens no total. Para mapas EDX, use a janela STEM ou uma macro. |
    | `simulate_hrtem` | Imagens HRTEM. Retorna também a resolução pontual e o limite de informação. | 200 kV, Cs de 1 mm, Cc de 1,4 mm, dispersão de energia de 0,8 eV, abertura da objetiva de 12 mrad, desfoco de Scherzer, 80 feixes (8–1000), espessura de 20 nm, campo de visão de 2 nm e pixel de 0,01 nm. O modelo padrão de formação da imagem é linear (`coherence_model` aceita `linear` ou `tcc`). Até 21 espessuras e 21 valores de desfoco, com limite de 64 imagens no total. |
    | `simulate_ebsd` | Padrões de EBSD pelo mesmo método do [simulador de EBSD](../12-ebsd-simulation.md). Para cada orientação, informe o plano paralelo à superfície da amostra e a direção que aponta no sentido da descida. | 20 kV, inclinação da amostra de −70° (mesmo sinal do simulador de EBSD, equivalente a +70° em `electron_trajectory`), 32 feixes por direção no master pattern (16–128), detector de 400 × 400 pixels e 2 milhões de elétrons incidentes. Até 12 orientações por vez. |
    | `run_saved_macro` | Executa uma [macro que você autorizou](#own-macros) e que consta da lista de `list_saved_macros`. | O tempo limite padrão é de 10 minutos. Ao solicitar a execução, você pode ajustá-lo entre 0,1 e 60 minutos. |

    Há três grupos de cálculos — (1) SAED e HRTEM, (2) CBED, STEM e EBSD e (3) macros. Em cada grupo, os cálculos são executados um por vez. Cálculos de grupos diferentes podem ser executados em paralelo. O limite é de 32 cálculos no total, entre os que estão na fila e os que estão em execução. As simulações têm prioridade baixa. O processo do ReciPro que executa uma macro tem prioridade normal.

??? info "Gerenciamento dos cálculos"

    | Ferramenta | Função |
    |------|----------|
    | `job_status` | Informa o andamento do cálculo. Por padrão, aguarda até 10 segundos pelo término. Defina `wait_s` entre 0 e 50 segundos. Use 0 para obter uma resposta imediata. |
    | `job_result` | Retorna o resumo, as figuras e a tabela de um cálculo concluído, quando disponíveis. As tabelas vêm em páginas de 200 linhas por padrão, com no máximo 1000 linhas por chamada. Use `offset` para obter as páginas seguintes e `artifact_id` para pedir uma figura específica. O conteúdo retornado depende da `return_policy` vigente no momento da consulta. |
    | `job_list` | Lista os cálculos armazenados neste computador, do mais recente ao mais antigo (20 por padrão, até 100 por chamada). Defina `state` como `active` para listar apenas os que estão na fila, em execução ou em processo de cancelamento. |
    | `job_cancel` | Solicita o cancelamento. O estado `cancelling` indica que o pedido foi aceito. O estado `cancelled` confirma que a execução parou. |
    | `show_result` | Abre um simulador do ReciPro com o cristal e as condições de um cálculo concluído de SAED, CBED, STEM ou HRTEM. O simulador repete o cálculo e os resultados podem diferir das figuras salvas. A SAED dinâmica usa a última espessura da série. A simulação HRTEM começa automaticamente se for possível transferir as configurações com precisão. Para STEM, clique em **Simular**. Para CBED, só são transferidos o cristal, a orientação e a tensão de aceleração. O simulador abre no modo de feixe paralelo. Selecione a iluminação convergente e informe novamente os parâmetros de CBED. Ao fechar essa instância do ReciPro, as configurações e a lista de cristais não são salvas. As macros que você editar são salvas. |

Para SAED, CBED, STEM e HRTEM, o valor padrão de `zone` é [001]. O eixo de zona especificado aponta para o observador (+Z) e os elétrons se propagam ao longo de −Z. Para cristais descritos em eixos hexagonais (a = b, α = β = 90°, γ = 120°), você também pode indicar um eixo de zona com quatro índices [UVTW], em que U + V + T = 0, como [0001]. Use três índices para `up_hkl` e para `reflections` em SAED.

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
