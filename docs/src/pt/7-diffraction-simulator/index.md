---
title: Diffraction Simulator
---

# Simulador de difração

O **Simulador de difração** simula padrões de difração de raios X, de nêutrons e de elétrons de monocristal.

![Simulador de difração](../../assets/cap-pt-auto/FormDiffractionSimulator.png)

A área de desenho do padrão de difração fica à esquerda e o painel **Configurações de simulação**, à direita. A combinação de fonte de ondas e óptica determina o modo (difração de raios X, difração de nêutrons, SAED, PED, CBED), e os painéis à direita mudam de acordo.

---

## Como esta página e as páginas de modo dividem o trabalho

Esta página cobre as operações comuns a todos os modos. Para os itens de **Configurações de simulação**, consulte a página de cada modo na [Referência rápida de modos](#referência-rápida-de-modos).

O **Simulador ALCHEMI** não é um modo, mas uma janela filha aberta pelo menu **Opções** ([Simulação ALCHEMI](4-alchemi-simulation.md)).

Ocultar o Simulador de difração também oculta todas as suas janelas filhas. Quando ele é exibido novamente, apenas a janela CBED (no modo de convergência) reabre sozinha.

---

## Referência rápida de modos

| Fonte de ondas | Óptica | Modo | Página |
|------------|--------------------|------|------|
| Elétrons | Feixe paralelo | SAED (difração de elétrons de área selecionada) | [Simulação SAED](1-saed-simulation.md) |
| Elétrons | Precessão (elétrons) | PED (difração de elétrons em precessão) | [Simulação PED](2-ped-simulation.md) |
| Elétrons | Convergência (elétrons) | CBED (difração de elétrons com feixe convergente) | [Simulação CBED](3-cbed-simulation.md) |
| Raios X | Feixe paralelo | Difração de raios X | [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md) |
| Raios X | Precessão (raios X, ZOLZ) | Raios X em precessão (câmera de precessão) | [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md) |
| Raios X | Retro-Laue (raios X) | Laue de retroreflexão | [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md) |
| Nêutrons | Feixe paralelo | Difração de nêutrons | [seção de nêutrons da Simulação de difração de raios X](5-x-ray-neutron-diffraction.md) |

> **Nota**: Mudar a fonte de ondas sempre redefine a óptica para **Feixe paralelo**. Selecionar **Precessão (elétrons)** ou **Convergência (elétrons)** alterna automaticamente o cálculo de intensidade para **Teoria dinâmica**. A **Teoria dinâmica** só é oferecida para elétrons (ao selecionar raios X ou nêutrons, o cálculo volta para **Cinemático & erro exc.**).

---

## Atalhos de teclado e mouse

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual online |
| Arrastar com o botão esquerdo perto do centro | Inclinar o cristal |
| Arrastar com o botão esquerdo na área externa | Girar o cristal em torno do eixo do feixe |
| Clique duplo esquerdo em um reflexo | Mostrar detalhes do reflexo (índice, *d*, fator de estrutura, erro de excitação) |
| Arrastar com o botão do meio | Deslocar o padrão |
| <kbd>CTRL</kbd> + Arrastar com o botão do meio | Mover o centro do detector (quando a área do detector está sendo exibida) |
| Roda do mouse | Ampliar / reduzir o zoom por ×2 a cada passo da roda; o ponto sob o cursor é levado ao centro da vista (com **Fixar** marcado, o centro fixado é mantido) |
| Clique direito | Reduzir o zoom (×1/1.2) |
| Arrastar com o botão direito um retângulo | Ampliar o zoom na região selecionada |
| Clique duplo direito na barra de status | Copiar um resumo em texto das configurações atuais (cristal e ângulos de Euler, fonte, óptica, cálculo de intensidade, geometria do detector etc.) |
| Clique duplo direito em um botão de camada ativo (**Pontos** / **Linhas de Kikuchi** / **Anéis de Debye** / **Escala**) | Piscar essa camada ligando e desligando |

Esta lista também aparece no menu **Dicas de atalhos** da janela. Os atalhos da janela principal para girar o cristal (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + teclas de seta) também funcionam aqui.

→ Consulte **[21. Atalhos de teclado e mouse](../21-shortcuts.md)** para todas as janelas, incluindo as janelas filhas.

---

## Área principal

### Posição do mouse

A linha **Posição do mouse:** acima do padrão mostra, para a posição do cursor, *d* e *d*⁻¹ (em nm e nm⁻¹ ou em Å e Å⁻¹, conforme a unidade de comprimento da janela principal) e 2θ (em graus e em rad, ou em mrad abaixo de 0.1 rad). Marcar **Detalhes** adiciona as coordenadas do detector (mm, origem = pé da perpendicular a partir da amostra), as coordenadas no espaço real (mm, origem = cristal) e as coordenadas no espaço recíproco (nm⁻¹). No modo Retro-Laue, os valores de *d* e do espaço recíproco são exibidos como "-", e 2θ é o ângulo de espalhamento (180° no orifício do feixe, no centro, diminuindo para fora).

---

## Menu File

![Menu Arquivo](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Item de menu | Descrição |
|-----------|-------------|
| **Salvar imagem** | Salvar o padrão de difração exibido, **Como imagem (formato PNG)** ou **Como metarquivo (EMF/SVG/PDF)**. O tipo de arquivo escolhido na caixa de diálogo de salvamento define o formato do metarquivo. Os pontos, os índices e os rótulos são mantidos como vetores; no PDF, parte do texto pode ser convertida em contornos. Os arquivos PNG também contêm as condições do cálculo como texto em inglês (*Description*). |
| **Salvar área do detector** | Salvar apenas a área do detector (PNG / EMF / SVG / PDF) na grade de pixels do detector. Exibido apenas enquanto a área do detector estiver sendo mostrada. Se houver uma imagem sobreposta carregada, pergunta-se se ela deve ser incluída. |
| **Salvar discos CBED** | Apenas no modo CBED: salvar os discos calculados **como imagens individuais (formato PNG / TIFF)** ou **como imagem coletiva (formato PNG / TIFF)**. Sempre os discos CBED, mesmo enquanto a área do detector está sendo exibida. O TIFF contém a intensidade calculada (feixe incidente = 1), independente do brilho e de γ; o PNG contém as cores exibidas. Ambos contêm as condições do cálculo como texto em inglês. |
| **Copiar** | Copiar a imagem exibida para a área de transferência (**como imagem** / **como metarquivo (EMF)**). |
| **Copiar área do detector** | Copiar para a área de transferência a mesma área de **Salvar área do detector**. |
| **Copiar discos CBED** | Apenas no modo CBED: copiar os discos **como imagem coletiva**. |
| **Salvar vídeo** | Gravar um vídeo do **Padrão de difração** ou da vista do **Espaço recíproco**. |
| **Configurar página / Visualizar impressão / Imprimir** | Imprimir o padrão exibido. |

### Preset

![Menu Predefinições](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Define apenas a radiação e sua energia: **Elétrons 300 kV**, **Elétrons 200 kV**, **Elétrons 120 kV**, **Raios X 30 keV**, **Raios X 20 keV**, **Raios X 17.48 keV (MoKα₁)** e **Raios X 8.048 keV (CuKα₁)** (as duas últimas selecionam as linhas Kα₁ de Mo e Cu, respectivamente).

### Menus Opções e Ajuda

| Item de menu | Descrição |
|-----------|-------------|
| **Opções > Compressão dinâmica** | Abre a janela de [Compressão dinâmica](#dynamic-compression) (junto com a janela de geometria do detector). |
| **Opções > Simulador ALCHEMI...** | Abre o [Simulador ALCHEMI](4-alchemi-simulation.md). |
| **Ajuda > Conceito básico do método de Bethe** | Abre no navegador o [apêndice sobre ondas de Bloch](../appendix/a3-bloch-wave/index.md) do manual online. |

---

## Barra de ferramentas {#toolbar}

![Barra de ferramentas](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Botão | Descrição |
|--------|-------------|
| Pontos / Linhas de Kikuchi / Anéis de Debye / Escala | Mostrar / ocultar cada camada |
| Index / d / 1/d / Distância / 2θ / χ / Erro excit. / Intensidade | Escolha do rótulo anexado a cada reflexo |

---

## Informações de tela e detector

### Tela

![Tela](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Item | Descrição |
|------|-------------|
| **Resolução** | O tamanho de um pixel da tela, em **mm/px** (no plano do detector) ou **nm⁻¹/px** (selecionável; padrão 0.08 mm/px). É uma escala de exibição, portanto não precisa corresponder ao tamanho real do pixel do detector, e muda quando você aplica zoom com o mouse. |
| **Tamanho (L×A)** | Largura e altura em pixels da área de desenho. O limite superior depende da resolução do seu monitor. |
| **Definir o centro em / Fixar** | Coloca o centro da área de desenho no pé da perpendicular (**pé da perp.**), no **ponto direto** ou no centro do **detector** (este último apenas quando uma área de detector está definida). Com **Fixar** marcado (padrão), o centro permanece ali e o deslocamento com o mouse é desativado. |
| **Espelhar horizontal / Espelhar vertical / Imagem negativa** | Espelhamentos horizontal e vertical e inversão de cores, para corresponder à orientação ou ao contraste de uma imagem experimental. **Imagem negativa** não inverte as cores dos cristais, as escalas de cores da exibição gaussiana, a vista 3-D nem uma imagem sobreposta. |
| **Espaço recíproco** | Abre, ao lado do padrão, uma vista 3D da esfera de Ewald e dos pontos da rede recíproca, mostrando quais reflexos estão excitados. Seu painel **Opções** define as cores (pontos perto / longe da esfera de Ewald, esfera de Ewald, origem, guia de direção), o raio 3D dos pontos (nm⁻¹), o limiar de intensidade relativa (%), a transparência dos pontos longe da esfera de Ewald, os rótulos e a direção de visualização (botões de seta com um **Passo** angular, **Redefinir vista**). |

### Detector (comprimento de câmera)

![Detector (comprimento de câmera)](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Comp. câmera 2** : Distância (mm) da amostra ao pé da perpendicular baixada sobre o plano do detector (padrão 1000 mm). Coincide com o comprimento de câmera usual quando o detector não está inclinado (τ = 0).
- **Detalhes** : Abre a janela de configurações da [Geometria do detector](#detector-geometry).

### Diversos {#misc}

![Diversos](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Sensib. de rotação** : Quantidade de rotação do cristal por pixel de arrasto do mouse.
- **Simulação do suporte TEM** : Abre a janela descrita na próxima seção.

---

## Simulação do suporte TEM

![Simulação do suporte TEM](../../assets/cap-pt-auto/FormDiffractionSimulatorHolder.png)

Definir os ângulos de inclinação de um **suporte TEM** de dupla inclinação (**Inclinação X** = rotação primária, **Inclinação Y** = rotação secundária) atualiza o padrão de difração e a orientação do cristal. As orientações alcançáveis podem ser exibidas em uma estereonete.

- **Vincular à direção atual** : toma a orientação atual do cristal como referência do suporte nos valores dados de Inclinação X / Inclinação Y.
- **Configurações de TEM** : a direção na estereonete para a qual uma Inclinação X positiva move o marcador do suporte (padrão −29°; o eixo de rotação da Inclinação X fica a 90° dela) e a polaridade da Inclinação Y (+: uma Inclinação Y positiva move o marcador 90° no sentido anti-horário a partir dessa direção).
- **↻ girar 180°** : gira o cristal 180° em torno do feixe, mesmo quando um eixo ou plano está fixado na janela principal.
- **Clique duplo esquerdo na estereonete** : ajusta a inclinação do suporte para esse ponto.
- **Ativar teclas de seta** : quando marcado, ←/→ avançam a Inclinação X e ↑/↓ a Inclinação Y passo a passo enquanto esta janela estiver ativa (passo 0.1–2°, padrão 0.2°).

Se o cristal ou a sua orientação foi alterado em outra janela, a orientação e a inclinação daquele momento passam a ser a nova referência quando esta janela é exibida novamente ou quando Inclinação X / Inclinação Y é alterada.

---

## Abas de overlay de desenho {#drawing-overlay-tabs}

As abas de linhas de Kikuchi, de anéis de Debye e de escala ficam ativas quando a respectiva camada está habilitada na barra de ferramentas.

### General

![Aba Geral](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Define o **Tam. texto** dos rótulos e as cores do **Texto** dos rótulos, do marcador **Pé da perpendicular a partir da amostra**, do marcador **Posição direta** e do **Fundo** (os dois marcadores podem ser desligados). As cores dos pontos são definidas em **Aparência** de cada modo.

### Linhas de Kikuchi

![Aba Kikuchi](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Separador Kikuchi (modo Dinâmico)](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- Há dois critérios para selecionar as reflexões que geram as linhas de Kikuchi. **Fator de estrutura** seleciona as *N* reflexões de maior $\lvert F_{hkl}\rvert$, incluindo as reflexões consecutivas equivalentes por simetria no limite de seleção. Defina *N* em **Máx.** (1–1000, padrão 100). **Corte de 1/d** seleciona todas as reflexões com 1/d abaixo do limiar (0–100 nm⁻¹, padrão 10).
- **Modo** : Como as linhas de Kikuchi são desenhadas (padrão **Cinemático**).
    - **Geométrico** : todas as linhas selecionadas em uma cor fixa.
    - **Cinemático** : a escuridão da linha segue a intensidade relativa cinemática de cada reflexão.
    - **Dinâmico** : perfis de banda dinâmicos de dois feixes, com o espalhamento térmico difuso como fonte. As linhas claras de excesso aparecem no lado de ângulos altos e as linhas escuras deficientes, na direção do feixe direto. A espessura da amostra é compartilhada com os ajustes de intensidade. Apenas as formas relativas dos perfis são significativas; considere a assimetria excesso/deficiente das bandas fracas apenas como indicação. As linhas geométricas são desenhadas enquanto o cálculo decorre e para raios X e nêutrons (o aviso indica então *Só elétrons: como linhas*).
- **Ajustes Geométrico / Cinemático** : **Cor das linhas de Kikuchi** e **Largura da linha**.
- **Ajustes Dinâmico** :
    - **Excesso** / **Deficiente** : cores do lado claro (contraste positivo) e escuro (contraste negativo) das bandas.
    - **Bandas** : Número de bandas desenhadas (as *N* melhores por contraste dinâmico; 1–50, padrão 30).
    - **Qualidade** : Pontos de amostragem através de cada banda (Rápido 65 / Padrão 129 / Alta 257; padrão **Padrão**).
    - **Contraste** : Ganho de exibição aplicado ao contraste da banda antes da compressão.
    - **Escala** : Curva de compressão de brilho (Linear / Log / Tanh; padrão Tanh). É uma transformação de visualização, não uma resposta física de câmera.
    - **Brilho fixo** : Congela a normalização de brilho, p. ex. para comparar orientações ou espessuras diferentes.
    - A linha cinza mostra avisos e o número de bandas desenhadas. *source-loss unbalanced* significa que a geração do espalhamento difuso e a absorção da onda de elétrons são calculadas com modelos diferentes. *B→0.5 Å²* significa que *B* = 0,5 Å² é usado para átomos cujo *B* não está definido ou é praticamente nulo (os dados do cristal não são alterados).

### Anéis de Debye

![Aba Debye](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Ignorar intensidade de difração** : Desenha todos os anéis de Debye com a mesma cor e intensidade, ignorando o fator de estrutura do cristal. Use-o para uma comparação puramente geométrica.
- **Mostrar rótulos de índices** : Mostra os índices {*hkl*} próximo de cada anel (quatro índices {*hkil*} quando **Opções ▸ Usar índice de Miller-Bravais (hkil)** da janela principal está ativado e o cristal usa eixos hexagonais).

### Scale

![Aba Escala](../../assets/cap-pt-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **Linha de escala 2θ / Linha de escala azimutal** : a linha **2θ** representa ângulo de espalhamento constante (círculos concêntricos; no modo Retro-Laue, o centro é 180°), a linha **azimutal** representa ângulo de azimute constante (linhas radiais a partir do centro). As cores são configuráveis de forma independente.
- **Largura da linha** : Espessura das linhas de escala.
- **Divisão** : Densidade das linhas de escala, **Fina** / **Média** (padrão) / **Grossa**.
- **Mostrar rótulos de escala** : Se rótulos numéricos devem ser desenhados nas linhas de escala.

---

## Informações dos reflexos de difração {#diffraction-spot-information}

A tabela mostra as grandezas calculadas para cada reflexão. Para abri-la, clique em **Detalhes dos pontos** no painel **Cálculo de intensidade**. As colunas de Φ, intensidade e intensidade acumulada têm significado na SAED dinâmica e na PED. As amplitudes e intensidades no interior dos discos CBED não são mostradas. Para raios X e nêutrons, o cálculo de $S_g$, $P_g$ e $Q_g$ usa o comprimento de onda real, sem correção de refração, e as colunas de potencial ficam ocultas.

![Informações dos reflexos de difração](../../assets/cap-pt-auto/FormDiffractionSpotInfo.png)

### Esquema e definições

O esquema (canto superior esquerdo) mostra os vetores na esfera de Ewald e define as grandezas usadas na tabela ($\hat{\mathbf{n}}$ é o vetor unitário normal à superfície da amostra, $\mathbf{k}$ é o vetor de onda incidente, $\mathbf{g}$ é o vetor da rede recíproca).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Erro de excitação:** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Função de avaliação:** $R = |\mathbf{g}|\, Q_g^2$ — as reflexões com valores menores são incluídas primeiro no cálculo dinâmico. Para o feixe transmitido $g=0$, $R=0$. Na SAED dinâmica e na PED, as reflexões costumam aparecer em ordem crescente de $R$.

### Colunas da tabela

| Coluna | Significado |
|--------|---------|
| **R** | função de avaliação (acima) |
| **h, k, (i,) l** | índices de Miller (*i* só aparece para cristais em eixos hexagonais quando os índices de Miller–Bravais estão ativados) |
| **d** | distância interplanar (nm) |
| **gX, gY, gZ** | componentes do vetor da rede recíproca *g* (1/nm) |
| **\|g\|** | magnitude de *g* (1/nm) |
| **Vg re / Vg im** | coeficiente de Fourier do potencial do cristal para espalhamento elástico, $V_g$ (real / imaginário) |
| **V'g re / V'g im** | potencial imaginário (de absorção) para espalhamento térmico difuso (TDS), $V'_g$ (real / imaginário) |
| **Sg** | erro de excitação (acima; 1/nm) |
| **Pg, Qg** | grandezas auxiliares (acima) |
| **Φ re / Φ im** | Partes real e imaginária da amplitude complexa $\Phi$ na superfície de saída na SAED dinâmica. Em PED, a parte real é a raiz quadrada da intensidade média sobre as orientações e a parte imaginária é zero. Não há informação de fase. |
| **\|Φ\|^2** | intensidade difratada $\lvert\Phi\rvert^2$ desse reflexo |
| **Σ\|Φ\|^2** | Soma de $\lvert\Phi\rvert^2$ até a linha atual, inclusive. Quando a absorção é desprezível e os feixes são quase paralelos, a soma final permite verificar aproximadamente a conservação da intensidade. |

### Unidades de potencial e outros controles

- Em **Unidade de potencial:**, escolha entre **Vg [eV]** (energia potencial do elétron, eV) e **Ug [nm⁻²]** (a grandeza escalonada $U_g = (2 m_0/h^2)\, V_g$ que entra nas equações de ondas de Bloch). Conforme a escolha, os cabeçalhos das colunas mostram *Vg / V'g* ou *Ug / U'g*. Essa opção só aparece para elétrons.
- Acima da tabela são exibidos a tensão de aceleração, o comprimento de onda ($\lambda = 1/k_\text{vac}$), a razão de massa relativística $m/m_0$, a razão de velocidade $v/c$, o volume da rede, a espessura da amostra (cálculo dinâmico; em CBED, a espessura selecionada na janela CBED) e o semiângulo de convergência α (CBED). Os itens que não se aplicam aparecem como "-".
- **Nota 1:** a unidade de comprimento é **nm**, não Å. **Nota 2:** a unidade de número de onda é **1/nm**, não 2π/nm.
- **Dígito efetivo** : número de algarismos significativos mostrados na tabela (1–16, padrão 4). **Ajustar largura da coluna automaticamente** : adapta a largura de cada coluna ao conteúdo.
- **Copiar p/ área de transf.** / **Salvar como CSV** : exporta as colunas visíveis como texto que pode ser colado em uma planilha ou como arquivo CSV. Ambos começam com linhas `# key: value` que dão as condições do cálculo. O separador decimal do arquivo CSV é sempre o ponto. A cópia reúne os índices em uma célula; o CSV usa colunas separadas.

---

## Geometria do detector {#detector-geometry}

Uma janela para definir a geometria do detector (comprimento de câmera, inclinação) e sobrepor uma imagem experimental. Abra-a a partir de **Detalhes** no painel **Geometria detector & imagem sobreposta**. Para as definições do sistema de coordenadas, consulte [Sistema de coordenadas do detector](../appendix/a1-coordinate-system/2-diffraction.md).

![Geometria do detector](../../assets/cap-pt-auto/FormDiffractionSimulatorGeometry.png)

### Configurações de geometria do detector

![Configurações de geometria do detector](../../assets/cap-pt-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Especifique o **Comprimento da câmera 2** (mm, 1–10000, padrão 1000) e a inclinação do detector **τ** (−200 a 200°) em torno de um eixo no plano com azimute **φ**. Para [Retro-Laue](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue), apenas o **Comprimento da câmera 2** é usado.

Soltar um arquivo `.prm` carrega os itens nele armazenados (fonte e comprimento de onda, comprimento de câmera 2, τ, φ, posição do pé, tamanho do pixel e tamanho do detector) e ativa a área do detector. Os itens que não estão no arquivo ficam inalterados.

### Área do detector e imagem sobreposta

![Área do detector e imagem sobreposta](../../assets/cap-pt-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Marque **Definir área do detector & imagem sobreposta.** para especificar o tamanho do detector em pixels (padrão 1024 × 1024), o **Tamanho do pixel** (mm, padrão 0.1) e a posição do pé **Pé: fx, fy** (px, padrão 512, 512). Trata-se do pé da perpendicular baixada da amostra ao plano do detector, que coincide com a posição do feixe direto somente quando o detector não está inclinado (τ = 0).

Carregue uma imagem experimental (**Carregar** ou soltando o arquivo) e ajuste a geometria do detector até que os pontos dela coincidam com a simulação. A sobreposição é controlada com **Opacidade**, **Gradiente** (filme positivo/negativo), **Escala 1** (log/linear), **Escala 2** (Gray / Cold-warm / Spectrum / Fire), **Int. máx./Int. mín.**, **Girar 90°** e **Limpar**. Carregar uma imagem `.ipa` define τ = 0 (o arquivo não contém inclinação), coloca o pé no centro da imagem e define o comprimento de câmera 2 como a distância do filme. **Diagrama esquemático** mostra um esboço da geometria.

---

## Compressão dinâmica {#dynamic-compression}

![Compressão dinâmica](../../assets/cap-pt-auto/FormDiffractionSimulatorDynamicCompression.png)

Uma janela para simular a difração de uma amostra comprimida por choque (compressão dinâmica).

1. Solte um arquivo `.txt` separado por tabulações com três colunas (profundidade em µm, tempo em ns, pressão em MBar). O controle deslizante **Tempo** (ns) seleciona o perfil mostrado no gráfico (eixo horizontal: profundidade).
2. Arraste as duas linhas verticais no gráfico (**Frente** / **Trás**) para definir a frente e a traseira da compressão.
3. Defina o modelo de compressão (**2018 model** ou **2019 model**), a velocidade da onda de choque **Us** e a da onda de descompressão **Ur** (km/s), a **EOS** (K0, K'0), o **Plano de choque** / **Plano deslizam.**, as distribuições de rotação das áreas comprimida e liberada e o coeficiente de absorção de massa. Se a largura da distribuição de rotações σ (ou **Div. do ângulo**) for 0, calcula-se um único ângulo para o eixo de rotação correspondente.
4. Se necessário, defina o passo em Ω e **Salvar padrões** (`#.tif`) e clique em **Simular**. O cristal e a sua orientação são restaurados em seguida.

---

## Simulador ALCHEMI

Uma janela filha que calcula **curvas de rocking de ionização resolvidas por sítio**. Abre-se pelo menu **Opções**. Para as definições e o âmbito, veja **[Simulação ALCHEMI](4-alchemi-simulation.md)**.

---

## Tópicos relacionados

- [Cálculo dinâmico (núcleo compartilhado)](../appendix/a3-bloch-wave/calculation.md)
- [Sistema de coordenadas do detector](../appendix/a1-coordinate-system/2-diffraction.md)
