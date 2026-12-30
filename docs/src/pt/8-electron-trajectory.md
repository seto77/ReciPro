# Trajetórias eletrônicas

O **Simulador de trajetórias (método de Monte Carlo)** calcula pelo **método de Monte Carlo** as trajetórias dos elétrons que sofrem espalhamento elástico e inelástico dentro de uma amostra. Para os elétrons retroespalhados (BSE), fornece as distribuições de direção, energia no escape, profundidade de penetração e espalhamento lateral.

A [12. Simulação EBSD](12-ebsd-simulation.md) usa o mesmo mecanismo de Monte Carlo, mas o executa com suas próprias configurações; os resultados desta janela não são repassados a ela.

![Trajetórias eletrônicas](../assets/cap-pt-auto/FormTrajectory.png)

A janela tem três colunas: a **vista 3D das trajetórias** à esquerda, as **Estatísticas** e a estereonete da **Distribuição direcional dos BSE** no centro, e três **histogramas** à direita. A composição e a densidade da amostra vêm do cristal selecionado na janela principal.

---

## Atalhos de teclado e mouse

A vista 3D usa a [navegação de vista](21-shortcuts.md) padrão do ReciPro, mas **o deslocamento está desativado**.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Arrastar com o botão esquerdo | Girar o modelo |
| Arrastar com o botão direito para cima/baixo, ou roda do mouse | Zoom |
| <kbd>CTRL</kbd> + clique duplo com o botão direito | Alternar entre projeção ortográfica / perspectiva |

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Condições de cálculo

- **Simular trajetórias** : inicia a execução de Monte Carlo. A barra de status informa os tempos decorridos do cálculo das trajetórias, do desenho dos gráficos e da renderização 3D.
- **Number of trajectories** (100–1 000 000, padrão 100 000) : quantos elétrons incidentes rastrear. Mais elétrons reduzem o ruído estatístico das distribuições, com um tempo de execução que cresce linearmente.
- **Inclinação da amostra** (°, −90 a 0, padrão 0) : inclinação da superfície da amostra em torno do eixo *X*. Deixe em 0 para incidência normal; use **−70°** para reproduzir a geometria do [simulador EBSD](12-ebsd-simulation.md), em que a grande inclinação aumenta o rendimento de retroespalhamento.
- **Energia** (keV) / **Compr. de onda** / **Unit** : energia cinética dos elétrons incidentes e comprimento de onda relativístico correspondente; alterar um atualiza o outro. Ao longo da trajetória, os parâmetros de espalhamento elástico e inelástico são avaliados para a energia do elétron naquele instante.

Alterar **Inclinação da amostra** ou **Energia** depois de uma execução não altera o resultado exibido até que **Simular trajetórias** seja pressionado novamente.

Um elétron é rastreado até deixar a amostra ou até sua energia cair para **2 keV** (limiar fixo). Os elétrons que saem com mais de 2 keV são contados como elétrons retroespalhados; a energia média de BSE, a estereonete e os histogramas são calculados apenas a partir desses elétrons.

Os modelos de espalhamento não podem ser escolhidos pelo usuário: as seções de choque elásticas vêm da tabela NIST Mott (Rutherford blindado fora de seu intervalo), e o poder de freamento, da fórmula relativística de Bethe com a correção de Joy–Luo. Consulte [Atenuação e transporte](appendix/a2-beam-interaction/attenuation-transport.md) para as fórmulas e seus intervalos de validade.

### Vista 3D das trajetórias

As trajetórias dos elétrons retroespalhados são desenhadas em **vermelho**, e as dos elétrons cujo rastreamento termina dentro da amostra, em **azul**; a cor esmaece em direção ao branco/transparente em 16 passos à medida que o elétron perde energia. O caminho após o escape é um curto segmento **laranja** cujo comprimento é proporcional à energia de escape. Os círculos-guia concêntricos são rotulados em nm (ou µm), e **+X**, **+Y**, **+Z (=beam)** marcam os eixos.

- **Do eixo Z (=direção do feixe)** / **Do eixo X (eixo de rotação)** / **Da normal à superfície** : alinham a vista com as direções padrão.
- **Número de trajetórias a desenhar** (1–100 000, padrão 500) : o número máximo de trajetórias exibidas. Números grandes são lentos e difíceis de ler. São tomadas as primeiras na ordem de cálculo, contando apenas os elétrons retroespalhados quando as trajetórias que terminam dentro da amostra estão ocultas.
- **Desenhar eixos** / **Desenhar círculos-guia** : as setas dos eixos e a escala de distância.
- **Traçar trajetórias que terminam na amostra** : desenha também os elétrons cuja energia cai para 2 keV ou menos dentro da amostra.
- **Desenhar o caminho após o escape** : continua desenhando o caminho de um elétron retroespalhado depois que ele deixou a superfície.

---

## Estatísticas

![Estatísticas](../assets/cap-pt-auto/FormTrajectory.panel2.groupBoxStatistics.png)

A seção de choque, o livre caminho médio elástico e o poder de freamento são valores do modelo na energia incidente do último cálculo. A seção de choque e o poder de freamento trazem entre colchetes o nome do modelo usado.

- **Seção de choque elástica (σ_E)** (nm²) : seção de choque elástica total por átomo.
- **Livre caminho médio elástico (λ)** (nm) : distância média entre eventos de espalhamento elástico.
- **Poder de freamento (dE/ds)** (eV/nm, negativo) : variação da energia do elétron por unidade de comprimento de trajetória.
- **Coeficiente de elétrons retroespalhados, η** (%) : a fração dos elétrons incidentes que escapam pela superfície de entrada com energia superior a 2 keV. O contraste das imagens BSE se baseia nessa grandeza.
- **Energia média de BSE** (keV) : energia média dos elétrons retroespalhados no momento em que escapam. Exibida como “-” quando nenhum elétron é retroespalhado.

---

## Distribuição direcional dos BSE

![Distribuição direcional dos BSE](../assets/cap-pt-auto/FormTrajectory.panel2.groupBoxDirectionDistribution.png)

Distribuição angular dos elétrons retroespalhados, desenhada em uma estereonete cujo centro é a direção normal à superfície.

- **Frequência** / **Energia média** / **Desvio padrão da energia** : a grandeza mapeada em cor — o número de elétrons em cada intervalo de direção dividido pela área projetada desse intervalo, a energia média dos elétrons ou o desvio padrão da energia.
- **Desenhar eixos** : sobrepõe as direções +X / ±Y / ±Z.
- **Min** e **Max** definem os limites da escala de cores. **Resolução** define a resolução angular da projeção, em graus. Em **Cor**, escolha o mapa de cores.

---

## Histogramas

![Histogramas](../assets/cap-pt-auto/FormTrajectory.flowLayoutPanelProfiles.png)

Três distribuições dos elétrons retroespalhados. Cada classe contém a fração de todos os elétrons retroespalhados que caem nela (os valores somam 1; não são divididos pela largura da classe).

### Distribuição de energia dos BSE no escape

Histograma da **energia que os elétrons retroespalhados ainda carregam ao deixar a amostra** (keV) — não da sua perda de energia.

### Distância máxima de BSE paralela à superfície

Histograma da distância **lateral** máxima (nm) de cada elétron retroespalhado em relação ao seu ponto de entrada, medida ao longo da superfície da amostra. Mostra a dispersão lateral dos elétrons, que afeta a resolução espacial das imagens de BSE e do EBSD.

### Profundidade máxima de penetração de BSE

Histograma da maior profundidade **perpendicular à superfície** (nm) que cada elétron retroespalhado alcançou antes de escapar.

---

## Veja também

- [Simulação EBSD](12-ebsd-simulation.md)
- [Cálculo EBSD](appendix/a3-bloch-wave/ebsd.md)
- [Atenuação e transporte](appendix/a2-beam-interaction/attenuation-transport.md)
- [Difração dinâmica (onda de Bloch)](appendix/a3-bloch-wave/index.md)
- [Simulador HRTEM/STEM](9-hrtem-stem-simulator/index.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
