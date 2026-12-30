# A4.1. Símbolos de grupos espaciais e diagramas de simetria

Esta página explica como ler o painel de identidade do grupo espacial, as abas **Operações**/**Propriedades**/**Configurações** e os dois diagramas na parte inferior de [Informação de simetria](../../2-symmetry-information.md). Toda a notação segue as *International Tables for Crystallography* (ITA), Vol. A.

---

## Símbolos de Hermann–Mauguin (HM)

O **símbolo do grupo pontual** (caixa superior, *Grupo pontual*) descreve apenas a simetria macroscópica do cristal; o **símbolo do grupo espacial** (caixa inferior, *Grupo espacial*) acrescenta a centragem da rede e as eventuais componentes de parafuso/deslizamento.

### Letra de rede

O símbolo do grupo espacial começa com uma das sete letras de rede padrão:

| Letra | Significado |
|---|---|
| `P` | Primitiva |
| `A`, `B`, `C` | Centrada em uma face (centragem na face *bc*, *ac* ou *ab*, respectivamente) |
| `I` | De corpo centrado |
| `F` | Centrada em todas as faces |
| `R` | Romboédrica (uma rede trigonal própria; frequentemente descrita em *eixos hexagonais*, caso em que a célula contém três pontos de rede) |

### Direções de simetria

Depois da letra de rede, cada posição do símbolo corresponde a uma **direção de simetria**, fixada pelo sistema cristalino: a direção de um eixo de rotação/parafuso ou a normal de um plano de espelho/deslizamento.

| Sistema cristalino | 1ª posição | 2ª posição | 3ª posição |
|---|---|---|---|
| Triclínico | *(nenhuma — apenas `1` ou `-1`)* | | |
| Monoclínico | $[010]$ (eixo único $b$, convenção do ReciPro) | | |
| Ortorrômbico | $[100]$ | $[010]$ | $[001]$ |
| Tetragonal | $[001]$ | $[100],[010]$ | $[110],[1\bar 10]$ |
| Trigonal / Hexagonal | $[001]$ | $[100],[010],[\bar 1\bar 1 0]$ | $[1\bar 10],[120],[\bar 2\bar 1 0]$ |
| Cúbico | $[100],[010],[001]$ | $[111]$ *(e as outras 3 diagonais de corpo)* | $[1\bar 10],[110]$ *(e as outras 4 diagonais de face)* |

Cada posição é preenchida de acordo com estas regras:

- Um número simples $n$ ($n=1,2,3,4,6$) : um eixo de **rotação** de ordem $n$ ao longo dessa direção.
- Um eixo de parafuso $n_p$ (p. ex. $2_1$, $4_2$, $6_3$) : uma rotação de $360°/n$ *combinada com* uma translação de $p/n$ da repetição da rede ao longo do eixo. Por exemplo, $6_3$ significa girar $60°$ e deslocar meia aresta da célula ao longo de $c$.
- Uma letra isolada ($m,a,b,c,n,d,e$), sem número de rotação precedente : um **plano de reflexão ou de deslizamento** perpendicular a essa direção (o significado da letra é o mesmo dos diagramas, abaixo).
- $n/m$ ou $n_p/m$ : um eixo de rotação/parafuso **com** um espelho perpendicular a ele.
- $-n$ (p. ex. $-1,-3,-4,-6$) : um eixo de **rotoinversão** (girar $360°/n$ e, em seguida, inverter através de um ponto sobre o eixo). $-1$ isolado denota um centro de inversão puro. A rotoinversão de ordem dois ($-2$) equivale a uma reflexão e é representada por $m$ na notação de Hermann–Mauguin.

### Símbolo curto vs. completo

O símbolo **curto** (o normalmente citado) omite elementos de simetria que estão implícitos nos demais; o símbolo **completo** explicita todas as direções (os campos *Símbolo HM (curto)* e *Símbolo HM (completo)*). Por exemplo, o grupo espacial No. 62 é $Pnma$ na forma curta e $P\,2_1/n\,2_1/m\,2_1/a$ na forma completa: os três eixos de parafuso $2_1$ estão implícitos nos três planos de deslizamento/espelho e no grupo pontual $mmm$, então o símbolo curto os omite. Para a maioria dos grupos espaciais, os dois coincidem.

### Símbolos de Schoenflies (SF) e de Hall

O **símbolo de Schoenflies** de um grupo espacial (p. ex. $D_{2h}^{16}$) é o símbolo do grupo pontual ($D_{2h}$) com um sobrescrito que é apenas um número de série dentro desse grupo pontual; ele não tem significado geométrico.

O **símbolo Hall** é uma notação projetada para computadores: ele fornece o tipo de rede, as operações geradoras e, se necessário, um deslocamento de origem. O símbolo por si só define o conjunto exato de operações, sem uma tabela de configurações e escolhas de origem. Escolhas diferentes de geradores dão símbolos Hall diferentes e igualmente válidos para o mesmo grupo.

---

## Operações de simetria (aba Operações)

A aba **Operações** lista todas as operações de simetria da posição geral para a configuração atual (incluindo as geradas pelas translações de centragem da rede), em três notações:

| Coluna | Exemplo | Significado |
|---|---|---|
| Coordenadas | `-y, x-y, z+1/3` | O tripleto de coordenadas $(x,y,z)\mapsto(x',y',z')$, isto é, a aplicação afim $x'=Rx+t$ escrita algebricamente (convenção ITA/CIF). |
| Seitz | `3+ [111]` | Um símbolo compacto: ordem e sentido da rotação/parafuso (`3+`), direção do eixo (`[111]`) e — se presente — a translação da operação, p. ex. `2₁ [001] 0,0,1/2`. Um espelho puro é `m`, a identidade é `1`, a inversão é `-1`. |
| Tipo | `3-fold rotation (3+) [111]` | Uma classificação da operação em linguagem simples: `Identity` (identidade), `Inversion centre at …` (centro de inversão em …), rotação de ordem `n`, eixo de parafuso `nₚ`, plano de espelho `m`, plano de deslizamento `a/b/c/n/d` ou rotoinversão de ordem `n`, cada uma com sua direção (e, no caso do centro de inversão, sua posição). |

---

## Classificação segundo a teoria de grupos (aba Propriedades)

A aba **Propriedades** informa classificações padrão do grupo espacial atual. Nenhuma delas requer uma métrica (a forma da célula unitária); elas dependem apenas da simetria do tipo de grupo espacial.

**Centrossimétrico** — o grupo contém uma operação da forma $\{-I \mid t\}$ (uma inversão através do ponto $t/2$, que não precisa ser a origem). Um centro de inversão inverte todas as direções, de modo que um grupo centrossimétrico nunca pode ser polar, e $-I$ tem determinante $-1$, de modo que ele nunca pode ser Sohncke.

**Grupo de Sohncke (que preserva a orientação)** — a parte matricial $R$ de *todas* as operações tem $\det R=+1$: o grupo contém apenas a identidade, translações, rotações próprias e rotações helicoidais, nunca um espelho, um deslizamento, uma inversão ou uma rotoinversão. 65 dos 230 tipos de grupos espaciais são grupos de Sohncke. Um cristal de um único enantiômero, ou uma estrutura cristalina quiral como a do quartzo, deve ter um grupo de Sohncke.

**Par enantiomorfo** — entre os 65 tipos de Sohncke, 11 pares (22 tipos) relacionam-se entre si *apenas* por uma transformação que inverte a orientação: um espelho transforma um membro do par no outro, e nenhuma reetiquetagem de eixos dextrogiros o traz de volta. Os 11 pares são construídos sobre eixos de parafuso de quiralidade oposta:

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

Os $65-22=43$ tipos de Sohncke restantes são a sua própria imagem especular (aquirais *enquanto tipos de grupo espacial*, ainda que cada estrutura individual neles continue sendo quiral).

**Simórfico** — com uma origem comum adequada, os representantes de todas as operações módulo as translações da rede (incluindo as translações de centragem) podem ter parte de translação nula. 73 dos 230 tipos de grupos espaciais são simórficos. De forma equivalente, algum ponto da célula tem um grupo de simetria de sítio isomorfo ao grupo pontual completo. O símbolo HM padrão não contém letras de parafuso nem de deslizamento. Mudar a origem pode introduzir partes de translação nas coordenadas, e a combinação com translações da rede pode produzir operações helicoidais ou de deslizamento, mas a classificação não muda.

**Polar** — se alguma direção $v$ satisfaz $Rv=v$ para a parte matricial de *todas* as operações (uma direção invertida para $-v$ não conta). O resultado é **nenhuma** (nenhuma direção assim), um único eixo $[uvw]$, qualquer direção em um dado plano ou **qualquer** direção (apenas para o grupo pontual $1$). Um eixo polar é a direção ao longo da qual uma polarização elétrica espontânea é permitida pela simetria.

**Família cristalina, sistema reticular, tipo de Bravais** — as classificações da IUCr para a simetria dos cristais e as redes: 6 **famílias cristalinas**, 7 **sistemas cristalinos**, 7 **sistemas reticulares** e 14 **tipos de rede de Bravais**. A sutileza está na **família cristalina hexagonal**: como **sistemas cristalinos** ela se divide em *trigonal* e *hexagonal*, mas como **sistemas reticulares**, em *hexagonal* e *romboédrico*. Um grupo espacial trigonal pertence ao sistema reticular hexagonal se sua rede é do tipo $P$, ou ao sistema reticular romboédrico se ela é centrada em $R$. Todos os grupos espaciais do sistema cristalino hexagonal pertencem ao sistema reticular hexagonal. Quando o símbolo de rede da configuração difere do tipo de Bravais padrão, ambos são exibidos, p. ex. `oS (oA)`, `mS (mI)`, `aP (aC)`.

**Classe cristalina aritmética** — o emparelhamento de um símbolo de grupo pontual, orientado em relação à rede, com uma letra de rede de Bravais, p. ex. `4mmP`; há 73 no total. `3m1` e `31m` são as duas maneiras não equivalentes de um grupo pontual $3m$ se posicionar em relação a uma rede hexagonal.

**Simetria de Patterson** — o tipo de rede junto com a *classe de Laue* (o grupo pontual centrossimétrico obtido acrescentando $-1$ ao grupo pontual do próprio grupo espacial), sem nenhuma translação de parafuso/deslizamento, p. ex. `Pmmm` para todos os 30 grupos espaciais ortorrômbicos de rede $P$. Esta é a simetria da função de Patterson calculada a partir das *intensidades* de difração $|F|^2$ na aproximação cinemática: uma translação de deslizamento/parafuso muda a fase do fator de estrutura, mas não $|F|^2$ (as ausências sistemáticas e os picos de Harker no mapa de Patterson ainda podem indicá-la). Para a difração dinâmica de elétrons, isso não vale exatamente; veja o [Apêndice A3](../a3-bloch-wave/index.md).

### Propriedades físicas permitidas pela simetria

As últimas linhas da aba Propriedades informam se uma propriedade física macroscópica é **permitida pela simetria** para o grupo pontual atual (segundo Nye, "Physical Properties of Crystals"). Esta é apenas uma condição necessária: se um cristal real exibe o efeito (por exemplo, uma polarização comutável, isto é, ferroeletricidade verdadeira), e com que magnitude, depende de sua química e de sua estrutura.

| Propriedade | Condição de simetria | Grupos pontuais |
|---|---|---|
| Piroelétrico / ferroelétrico | Polar (um vetor polar de posto 1 — a polarização espontânea — é permitido) | os 10 grupos pontuais polares |
| Piezoelétrico | Não centrossimétrico **e** grupo pontual $\ne 432$ | 20 dos 21 grupos pontuais não centrossimétricos |
| Geração de segundo harmónico ($\chi^{(2)}$ de dipolo elétrico de volume) | Mesma condição da piezoeletricidade (um tensor polar de posto 3) | os mesmos 20 grupos pontuais |
| Atividade óptica (girotropia natural) | Os 11 grupos pontuais que contêm apenas rotações próprias, mais quatro que permitem atividade óptica apesar de conterem reflexões ou rotoinversões | $1,2,3,4,6,222,32,422,622,23,432$ e $m,mm2,\bar4,\bar42m$ — 15 grupos pontuais no total |

$432$ é o único grupo pontual não centrossimétrico que proíbe tanto a piezoeletricidade quanto a geração de segundo harmônico (SHG): sua simetria de rotação obriga os tensores polares de terceira ordem correspondentes a serem nulos.

### Aba Configurações

Lista todas as escolhas tabuladas de origem/configuração de eixos que compartilham o número IT do grupo espacial atual (p. ex. as duas escolhas de origem de $Fd\bar 3m$, ou as diferentes escolhas de célula de um grupo monoclínico), cada uma com seus símbolos HM e Hall.

---

## Diagrama dos elementos de simetria {#symmetry-element-diagram}

![Diagramas dos elementos de simetria e das posições gerais](../../../assets/cap-pt-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

O diagrama da esquerda é o diagrama de simetria no estilo das ITA Vol. A para a configuração atual, projetado ao longo do eixo escolhido com o controle **Direção** (`a`/`b`/`c`).

**Eixos perpendiculares à página** são desenhados como símbolos pontuais preenchidos cuja forma indica a ordem da rotação. O número e o arranjo das pequenas caudas ("aletas") de um eixo de parafuso indicam sua translação e sua quiralidade; $3_1$ e $3_2$, por exemplo, são imagens especulares um do outro.

| Símbolo | Elemento |
|---|---|
| Lente preenchida (oval pontiaguda) | Eixo de rotação de ordem 2 |
| Lente preenchida com uma aleta | Eixo de parafuso $2_1$ |
| Triângulo preenchido | Eixo de rotação de ordem 3 |
| Triângulo preenchido com caudas | Eixo de parafuso $3_1$ / $3_2$ |
| Quadrado preenchido | Eixo de rotação de ordem 4 |
| Quadrado preenchido com caudas | Eixo de parafuso $4_1$ / $4_2$ / $4_3$ |
| Hexágono preenchido | Eixo de rotação de ordem 6 |
| Hexágono preenchido com caudas | Eixo de parafuso $6_1 \ldots 6_5$ |
| Pequeno círculo vazio | Centro de inversão ($-1$) |
| Símbolo combinado vazio/preenchido | Eixo de rotoinversão ($-3,-4,-6$) |

As setas e os símbolos associados indicam a direção e o tipo dos eixos inclinados em relação ao plano da página ou contidos nele. No sistema cúbico, são exemplos os eixos ao longo das diagonais do corpo $\langle 111\rangle$ e das diagonais das faces $\langle 110\rangle$.

Os **planos perpendiculares à página** seguem os estilos de linha da tabela abaixo; símbolos nos cantos indicam os planos paralelos à página. A letra de um plano de deslizamento indica a direção e o comprimento do vetor de deslizamento. Se esse vetor fica ou não no plano da página depende do eixo de projeção.

| Estilo de linha | Plano |
|---|---|
| Linha contínua | Plano de espelho $m$ |
| Traços longos | Deslizamento axial com translação no plano da página ($a$ ou $b$ para projeção ao longo de $c$) |
| Linha pontilhada | Deslizamento axial com translação ao longo do eixo de projeção ($c$ para projeção ao longo de $c$) |
| Linha traço-ponto | Deslizamento diagonal $n$ |
| Linha traço-ponto com seta | Deslizamento diamante $d$ (uma translação de um quarto de célula; ocorre apenas em células centradas) |
| Linha traço-ponto-ponto | Deslizamento duplo $e$ — dois vetores de deslizamento axial mutuamente perpendiculares no mesmo plano (só ocorre em células centradas) |

Um rótulo de altura fracionário (p. ex. `1/4`) ao lado de um símbolo dá a sua coordenada ao longo do eixo de projeção sempre que o elemento não está no plano de altura 0.

!!! note "Grupos cúbicos de rede F: apenas parte da célula é desenhada"
    Para os grupos espaciais cúbicos centrados em $F$, desenha-se apenas o quarto superior esquerdo da célula projetada, porque, caso contrário, o diagrama seria denso demais para ser legível. O restante decorre das translações de centragem e dos elementos de simetria desenhados.

---

## Diagrama das posições gerais

O diagrama da direita plota as posições gerais equivalentes, isto é, a órbita de um ponto genérico $(x,y,z)$ sob todas as operações do grupo espacial, no estilo das ITA:

- Cada **círculo** marca a posição projetada de um ou mais pontos equivalentes por simetria.
- Uma **vírgula** dentro de um círculo marca uma cópia gerada por uma operação *de segunda espécie* (um espelho, um deslizamento, uma inversão ou uma rotoinversão); sua quiralidade é oposta à do ponto original.
- Um **círculo dividido** (metade lisa, metade com vírgula) marca uma posição em que uma cópia por operação própria e uma cópia por operação imprópria se projetam sobre o mesmo ponto.
- O rótulo de altura ao lado de um círculo (`+`, `−`, `½+`, …) dá a coordenada fracionária ao longo do eixo de projeção. Por exemplo, na projeção ao longo de $c$, `+` indica $z$, `−` indica $-z$ e `½+` indica $z+\tfrac12$.
- (Apenas nos grupos espaciais cúbicos) linhas auxiliares finas conectam três círculos relacionados por um eixo de ordem 3 ao longo da diagonal de corpo $\langle111\rangle$.
- Quando vários pontos equivalentes de mesma quiralidade coincidem na projeção, um círculo ou metade de um círculo dividido tem vários rótulos de altura. Para redes cúbicas de faces centradas, mostra-se apenas o quadrante superior esquerdo da célula projetada. Por isso, a contagem de círculos por si só não dá a **multiplicidade** da posição geral; consulte a aba [Posições de Wyckoff](../../2-symmetry-information.md).

Se os círculos se sobrepõem e o diagrama fica difícil de ler, altere as coordenadas fracionárias do ponto $(x,y,z)$ nas caixas **a** / **b** / **c** ao lado do botão **Copiar** das posições gerais.

---

## Veja também

- [2. Informação de simetria](../../2-symmetry-information.md) — o guia da GUI que este apêndice explica.
- [A4.2. Relações grupo–subgrupo](group-subgroup-relations.md) — reutiliza o vocabulário de símbolos de Seitz/tipos geométricos introduzido aqui.
- [Apêndice A4. Simetria e grupos espaciais](index.md)
