# A4.2. Relações grupo–subgrupo

**Relações de grupo...** é um navegador das relações de subgrupos maximais / supergrupos minimais dos 230 tipos de grupos espaciais, aberto a partir do painel **Opções** de [Informação de simetria](../../2-symmetry-information.md). Cada relação é calculada diretamente a partir das operações de simetria do próprio grupo espacial atual (ver [A4.1](symbols-and-diagrams.md#operações-de-simetria-aba-operações)), de modo que o navegador também serve para conferir as entradas das *International Tables*, Vol. A1.

---

## O teorema de Hermann: subgrupos *t*, *k* e isomorfos

Um subgrupo $H<G$ é **maximal** se nenhum subgrupo de $G$ está estritamente entre $H$ e $G$. Um teorema devido a Carl Hermann (1929) diz que, para os grupos espaciais tridimensionais aqui tabulados, todo subgrupo maximal de um grupo espacial $G$ é de um de dois tipos:

- **subgrupo *translationengleiche* (*t*-)** — "de translações iguais": $H$ mantém *todas* as translações de $G$ (a mesma rede, a mesma célula), mas um grupo pontual menor. O índice $[G:H]$ é igual ao índice dos grupos pontuais $[P_G:P_H]$.
- **subgrupo *klassengleiche* (*k*-)** — "de classe igual": $H$ mantém a *mesma classe cristalina geométrica* (tipo de grupo pontual) de $G$, mas apenas uma sub-rede das translações de $G$ — uma célula convencional maior e/ou menos vetores de centragem. O índice é igual ao índice da rede de translações $[T_G:T_H]$, a razão entre o volume da célula primitiva do subgrupo e o da célula primitiva do grupo pai.

Os **subgrupos isomorfos** são subgrupos *k* do *mesmo tipo afim de grupo espacial* que $G$ (incluindo seu par enantiomorfo, quando existe); por conveniência, a árvore os mostra em um ramo próprio. Entre os subgrupos maximais de $G$, há apenas um número finito de subgrupos *t* e de subgrupos *k* não isomorfos, mas os subgrupos isomorfos formam séries infinitas. O índice de um subgrupo isomorfo *maximal* é sempre uma potência de primo ($p$ e, em três dimensões, ocasionalmente $p^2$ ou $p^3$). A transformação para a sub-rede pode envolver novas direções dos vetores de base e um deslocamento de origem.

Todo subgrupo de índice finito pode ser alcançado como uma cadeia de passos maximais; por isso, as ITA Vol. A1 e este navegador listam apenas os subgrupos maximais e, na direção oposta, os supergrupos minimais.

### O índice como contagem de classes laterais

O índice é **o número de classes laterais de $H$ em $G$**. Os grupos espaciais são infinitos, de modo que ele não pode ser obtido como a razão das ordens $|G|/|H|$. A árvore mostra o índice entre colchetes, por exemplo, `[2]`; a aba **Matriz** o mostra junto com o tipo, por exemplo, `kind = t` e `index = 2`.

### Subgrupos conjugados e classe de conjugação

Subgrupos do mesmo tipo podem diferir na posição ou na orientação de seus elementos de simetria em $G$. Dois desses subgrupos $H$ e $H'$ são conjugados **dentro de $G$** se $H' = gHg^{-1}$ para algum $g\in G$. O navegador agrupa os subgrupos conjugados em uma única entrada (uma *classe de conjugação*) e informa quantos são. Subgrupos com o mesmo tipo e o mesmo índice ainda podem se dividir em várias classes de conjugação. A classificação sob o normalizador euclidiano ou afim de $G$, que as ITA às vezes usam, é mais grosseira e pode fundir essas classes.

---

## Navegação no navegador

![Navegador de Relações de grupo](../../../assets/cap-pt-auto/FormGroupRelations.png)

- A **árvore** (painel esquerdo) tem duas raízes, **Subgrupos maximais** e **Supergrupos minimais**, cada uma dividida em um ramo **`t — translationengleiche`**, um ramo **`k — klassengleiche`** e um ramo **`isomorfos (série)`**. Classes de conjugação com rótulos idênticos são diferenciadas pelo sufixo `· classe n`. No ramo **isomorfos** de Subgrupos maximais, as classes equivalentes sob o *normalizador afim* de $G$ são agrupadas em uma única linha (*"… — m classes (equivalentes por normalizador)"*), a mesma granularidade das entradas IIc das ITA Vol. A1. O limite do índice é definido por **Subgrupos isomorfos:  índice ≤** na barra de ferramentas (2–27, padrão 4).
- A aba **Diagrama** é uma árvore de Bärnighausen simplificada: o grupo atual no centro (em destaque), seus supergrupos minimais acima e seus subgrupos maximais abaixo.
    - Cada aresta é rotulada com seu tipo e índice (`t2`, `k3`, `i3`) e colorida: azul para *t*, verde-azulado para *k* e laranja para isomorfo.
    - Classes que compartilham o mesmo tipo de destino, o mesmo tipo de relação e o mesmo índice são fundidas em um único nó, com a contagem de classes no rótulo da aresta (p. ex. `k2 ·2 cl.`). As relações que não cabem na fileira são reunidas em um nó tracejado `+N` (não clicável). Use a árvore para inspecioná-las individualmente.
    - As arestas isomorfas são limitadas ao índice 4 (a nota no canto diz `i: apenas índice ≤ 4`).
    - Quando você desce pelos subgrupos com sucessivos duplos cliques, os grupos pelos quais passou são desenhados como uma coluna roxa acima do grupo atual (p. ex. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Subir ou pressionar **Voltar** encurta a coluna; além de três grupos, o restante é abreviado como `⋮ +N`.
- **Um clique** em um nó da árvore ou da aba **Diagrama** seleciona a relação e preenche as abas de detalhes à direita. **Um clique duplo** abre o grupo espacial selecionado se sua configuração tiver sido identificada e for diferente da atual.
- **Voltar / Avançar / Início** percorrem o seu histórico de navegação; **Início** retorna ao grupo espacial do cristal selecionado no momento.
- A **trilha de navegação** (parte superior) mostra o grupo espacial exibido no momento (`símbolo HM (No. n)`). A **faixa de contexto** logo abaixo fica verde ("Mostrando o grupo espacial do cristal atual.") quando o grupo espacial e a configuração coincidem com os do seu cristal e, caso contrário, âmbar ("Mostrando … — não é o cristal atual (…)."). Navegar *não* altera o seu cristal.

![Aba Diagrama](../../../assets/cap-pt-auto/FormGroupRelations-tabDiagram.png)

---

## Aba Matriz

Mostra a mudança de base e o deslocamento de origem entre a configuração do pai e a configuração do filho, usando a convenção das ITA: os novos vetores de base são $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, e as coordenadas de um ponto na configuração do pai são $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. A matriz $3\times3$ $P$ e o deslocamento de origem $\mathbf p$ são impressos como frações.

- Para uma relação escolhida em **Subgrupos maximais**, $P$ e $\mathbf p$ (pai → filho) são mostrados sob a legenda *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"*.
- Para uma relação escolhida em **Supergrupos minimais**, a transformação inversa, $P^{-1}$ e $-P^{-1}p$, é mostrada sob a legenda *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*. Ela se refere aos eixos da configuração que está sendo navegada (por exemplo, $P2_1/n$), e não a uma configuração padrão.
- O **número de subgrupos conjugados** $n$ aparece na árvore como `×n` após o índice quando $n>1$.
- Uma tabela de geradores lista cada representante de classe lateral, marcado como **mantido** (ainda presente em $H$) ou **perdido** (presente em $G$, mas não em $H$), com seu símbolo de Seitz e seu tipo geométrico (ver [A4.1](symbols-and-diagrams.md#operações-de-simetria-aba-operações)).
- Se o tipo de grupo espacial de uma relação não pôde ser identificado, a aba informa isso e mostra apenas o símbolo do grupo pontual.

---

## Aba Divisão de órbita

Mostra como cada posição de Wyckoff do grupo *pai* se divide quando a simetria é reduzida a $H$: uma linha por posição do pai, listando multiplicidade/letra/simetria de sítio do pai, o número de partes, as multiplicidades/letras do filho (unidas com `+` se houver mais de uma) e as simetrias de sítio distintas do filho.

A divisão é obtida aplicando as operações de ambos os grupos a **um único ponto de amostra genérico e fixo** de cada posição. Diferentemente de uma análise simbólica da divisão de Wyckoff (como no WYCKSPLIT), ela não detecta coincidências que ocorrem apenas para valores especiais de $x,y,z$.

Para uma **relação *k* ou isomorfa**, a aba mostra como cada órbita do grupo pai se divide à medida que se perdem translações da rede. As multiplicidades do filho são contadas **por célula convencional do subgrupo**: se o volume dessa célula for $n$ vezes o da célula convencional do grupo pai, as multiplicidades das partes somarão $n$ vezes a multiplicidade original. A perda de translações de centragem, por si só, não implica aumento da célula convencional.

![Aba Divisão de órbita](../../../assets/cap-pt-auto/FormGroupRelations-tabOrbit.png)

---

## Aba Domínios e geminações

Quando um cristal se transforma de $G$ para um subgrupo $H$, cada uma das $[G:H]$ classes laterais de $H$ em $G$ corresponde a um **estado de domínio** possível. A classe lateral da identidade é o estado de referência; cada uma das outras classes laterais, representada por uma operação "perdida" da aba Matriz, é o estado de domínio relacionado à referência por essa operação.

Para um **subgrupo *t***, a rede de translações não muda ($T_G=T_H$); portanto, não há **domínios de antifase (de translação)**. Todos os $[G:H]$ estados de domínio são **domínios de orientação**, e a aba informa sempre `antifase = 1` e `orientação = total`.

Para uma transição ***k* ou isomorfa**, o grupo pontual não muda, então há apenas **um estado de orientação**, e as translações de rede perdidas geram **domínios de antifase (de translação)**. A aba informa `orientação = 1` e `antifase = total` e lista cada translação perdida como um símbolo de Seitz, com o vetor de antifase na célula do subgrupo. As reflexões fundamentais dos domínios de antifase coincidem exatamente; apenas as reflexões de superestrutura (veja a aba **Novas reflexões**) carregam uma diferença de fase através de uma fronteira de antifase.

A **lei de geminação** para um par de domínios de orientação é a parte matricial da operação perdida. Aplicada à rede direta ou recíproca, ela leva a orientação da rede de um domínio à do outro. Para uma transição a um subgrupo *t*, essa operação é uma simetria da rede do grupo *pai* $G$. Se a métrica da estrutura de baixa simetria ainda tiver essa simetria, as duas redes recíprocas coincidem e os pontos de difração se sobrepõem, embora suas intensidades possam diferir (geminação *meroédrica*). Em uma transição real, uma pequena deformação espontânea muitas vezes torna a sobreposição apenas aproximada (geminação *pseudomeroédrica*). A aba informa a lei de geminação da teoria de grupos, supondo que a simetria de rede do pai seja mantida.

Se não houver outro representante de classe lateral além da referência, a aba mostra `(domínio único)`.

![Aba Domínios e geminações](../../../assets/cap-pt-auto/FormGroupRelations-tabDomains.png)

---

## Aba Novas reflexões

Para uma transição a um subgrupo *t*, lista as reflexões que eram sistematicamente ausentes em $G$ (veja a aba [Condições](../../2-symmetry-information.md)), mas são permitidas em $H$. O seletor **Janela de busca** define o limite de $|h|,|k|,|l|$ (2 a 8, padrão 4).

Como um subgrupo *t* nunca amplia a célula unitária, estas **não** são reflexões de superestrutura/de índice fracionário. Elas têm $(h,k,l)$ inteiros na célula do pai e se tornam permitidas porque um plano de deslizamento ou um eixo de parafuso é perdido. Uma reflexão que aparece aqui é apenas *permitida* pela simetria; se ela é observada depende do fator de estrutura da estrutura real de baixa simetria.

Para uma **relação *k* ou isomorfa**, a aba lista as novas reflexões **indexadas na célula do subgrupo** e classifica cada uma na última coluna:

- **reflexões de superestrutura** aparecem porque a célula se ampliou. Elas correspondem a índices *fracionários* do pai, mostrados entre parênteses (p. ex. `(1/2 0 1)`);
- **reflexões liberadas** são inteiras na célula do pai, mas eram proibidas nele. Mostra-se a regra do pai que foi levantada (incluindo a perda de translações de centragem, p. ex. a condição $h+k+l$ par de um pai centrado em $I$).

Reflexões permitidas tanto no pai quanto no filho (reflexões fundamentais) não são listadas. Se o tipo de grupo espacial do filho não pôde ser identificado, a aba informa que a previsão não é possível.

---

## Aba Grupos pontuais

Esta aba mostra o **diagrama de Hasse dos 32 tipos de grupos pontuais cristalográficos** (classes cristalinas geométricas): qual tipo ocorre como subgrupo de qual. Cada nó é um tipo de grupo pontual; o eixo vertical é a ordem do grupo (1 embaixo, 48 no topo, em escala logarítmica), com os grupos pontuais trigonais e hexagonais à esquerda e os cúbicos, tetragonais e ortorrômbicos à direita. As 80 arestas são relações de subgrupo *maximal*, sem um terceiro tipo entre os dois.

- O grupo pontual do grupo espacial que você está navegando carrega um halo azul-claro e é o tipo *em foco* por padrão.
- **Clique** em um nó para focá-lo: seus **tipos de subgrupos são realçados em azul**, seus **tipos de supergrupos em laranja**, e os números em suas próprias arestas são o **índice** (razão de ordens). Tipos sem relação permanecem cinza. Clicar no espaço vazio devolve o foco ao grupo pontual atual. Clicar não muda o grupo espacial que você está navegando.
- A legenda no topo mostra os símbolos de Hermann–Mauguin e de Schoenflies do tipo em foco, a ordem do grupo $|G|$, quantos dos 230 tipos de grupos espaciais pertencem a ele e os números de seus tipos de subgrupos e de supergrupos.

Um passo de subgrupo *t* na árvore desce exatamente uma aresta aqui, e seu índice de grupo espacial é igual ao índice na aresta. Os passos *k* e isomorfos permanecem no mesmo nó.

![Aba Grupos pontuais](../../../assets/cap-pt-auto/FormGroupRelations-tabPointGroups.png)

---

## Aba Elementos e posições

Esta aba mostra as operações mantidas e perdidas da aba **Matriz** em duas figuras: à esquerda, o [diagrama de elementos de simetria](symbols-and-diagrams.md#symmetry-element-diagram) do pai (eixos, planos e centros de inversão); à direita, o **diagrama de posições gerais** do pai. Em ambas, **o que sobrevive em $H$ é preto, o que é perdido é amarelo**, e a célula unitária é azul. A direção de projeção (⟂ *a*, *b* ou *c*) é escolhida automaticamente para o sistema cristalino do pai, e o cabeçalho nomeia a relação, seu tipo e índice, e a projeção.

**Esquerda — elementos de simetria.**

- Os elementos do pai que são perdidos são desenhados em amarelo e, sobre eles, em preto, os elementos de simetria derivados das próprias operações de $H$.
- Onde sobrevive um elemento de simetria de ordem menor, mostra-se apenas o seu símbolo: se um eixo de ordem 4 mantém apenas o seu eixo de ordem 2, aparece somente o **símbolo preto de ordem 2**. Um elemento perdido é mostrado em amarelo apenas onde nada sobrevive em sua posição.

O que é desenhado depende de como a célula do subgrupo se relaciona com a do pai:

- **Mesma célula convencional** — subgrupos *t* e subgrupos *k* que apenas removem vetores de centragem ($\det$ da base da sub-rede $= 1$). A sobreposição é uma figura de uma única célula do pai. (Em uma relação de centrado em $I$ ou $F$ $\to$ primitivo, os eixos de parafuso e os planos de deslizamento gerados pela centragem ficam amarelos.)
- **Ampliação de célula no plano** — relações *k*- ou isomorfas cuja ampliação está no plano *a*–*b* ($a'=n_a a$, $b'=n_b b$, com *c* inalterado) em um pai ortorrômbico, tetragonal ou cúbico. A célula ampliada é desenhada (projetada ⟂ *c*) como uma grade $n_a\times n_b$ de ladrilhos da célula do pai, e **cada ladrilho é colorido de forma independente**. Quando a célula é duplicada ao longo de um eixo, por exemplo, uma cópia a cada duas de um elemento de simetria pode ficar amarela.
- **Caso contrário** (ampliação ao longo de $c$, mudanças de célula oblíquas/não ortogonais, pais hexagonais/trigonais/monoclínicos) a simetria perdida não pode ser desenhada sem ambiguidade em uma projeção 2-D, de modo que a aba mostra uma nota apontando para as abas **Domínios e geminações** e **Novas reflexões**.

**Direita — posições gerais.** Os pontos, uma única órbita sob $G$, dividem-se em $[G:H]$ subórbitas sob $H$ (compare com a aba **Divisão de órbita**). A subórbita que contém o ponto representativo é desenhada em **preto**; os pontos que deixam de ser equivalentes a ele são **amarelos**. Se um círculo dividido (veja [A4.1](symbols-and-diagrams.md#diagrama-das-posições-gerais)) incluir posições perdidas, **sua linha divisória e os rótulos de altura correspondentes aparecem em amarelo**, e a vírgula recebe a cor do lado da imagem especular. A coloração é mostrada apenas quando a célula convencional não muda; para relações que ampliam a célula, o painel direito mostra uma nota em seu lugar.

Para grupos espaciais R na configuração de eixos romboédricos (Rho), nenhuma das duas figuras pode ser desenhada, e a aba mostra uma nota em seu lugar. Ambas estão disponíveis na configuração de eixos hexagonais (Hex) do mesmo grupo espacial R.

![Aba Elementos e posições](../../../assets/cap-pt-auto/FormGroupRelations-tabElements.png)

---

## Limitações atuais

- **Os subgrupos isomorfos são enumerados até o limite de índice definido na barra de ferramentas.** A série continua indefinidamente, então uma nota acinzentada no ramo indica o limite atual. Não está provado que o agrupamento pelo normalizador afim seja completo para todos os grupos: uma órbita poderia ser exibida dividida em várias linhas, mas órbitas diferentes nunca são fundidas.
- **Os supergrupos *k*** são calculados em segundo plano no primeiro uso. Até que estejam prontos, a árvore mostra um nó acinzentado *"calculando…"* e o Diagrama, uma nota *"k: calculando…"*.

---

## Veja também

- [2. Informação de simetria](../../2-symmetry-information.md) — o guia da GUI que este apêndice explica.
- [A4.1. Símbolos de grupos espaciais e diagramas de simetria](symbols-and-diagrams.md) — o vocabulário de símbolos de Seitz/tipos geométricos usado ao longo das abas Matriz e Domínios e geminações.
- [Apêndice A4. Simetria e grupos espaciais](index.md)
