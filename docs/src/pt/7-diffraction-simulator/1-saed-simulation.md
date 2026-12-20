# Simulação SAED (Selected Area Electron Diffraction)

A simulação **SAED (Selected Area Electron Diffraction)** calcula padrões de difração eletrônica de monocristal produzidos por um feixe de elétrons paralelo. Este é o modo padrão do [simulador de difração](index.md).

> Esta página lista todas as configurações que aparecem no painel **Configurações de simulação**, à direita, quando você escolhe **Fonte de ondas = Elétrons** e **Óptica = Feixe paralelo**. Para operações de toda a janela, como desenhar e salvar, consulte a [página de visão geral](index.md).

Condições de GUI: Fonte de ondas = Elétrons, Óptica = Feixe paralelo, Cálculo de intensidade = Apenas erro de exc. / Cinemático & erro exc. / Teoria dinâmica.

![Simulador de difração no modo SAED](../../assets/cap-pt-auto/FormDiffractionSimulator-saed.png)

---

## Visão geral

Simula o padrão de difração produzido quando um feixe de elétrons paralelo atravessa uma amostra fina. As posições dos spots são fixadas pela relação geométrica entre a esfera de Ewald e os pontos da rede recíproca, e o brilho de cada spot é calculado de acordo com o modo de cálculo de intensidade selecionado.

---

## Fonte de ondas {#wave-length}

![Fonte de ondas](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Defina a fonte de radiação como **Elétrons**. Informe a energia (keV) ou o comprimento de onda (Å ou nm, padrão Å). O ReciPro calcula a outra grandeza pela relação relativística entre energia e comprimento de onda. O valor inicial é 200 keV; o menu **Predefinições** define 300 / 200 / 120 kV com um clique. Para fontes de raios X e nêutrons, consulte [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md).

---

## Óptica {#incident-beam-mode}

![Óptica](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Defina a **Óptica** (a geometria do feixe incidente) como **Feixe paralelo**. Esta é a geometria de onda plana padrão usada para SAED e difração de raios X.

> **Nota**: Para elétrons você pode escolher **Feixe paralelo / Precessão (elétrons) / Convergência (elétrons)**. A escolha de **Precessão (elétrons)** resulta em uma [simulação PED](2-ped-simulation.md), e a escolha de **Convergência (elétrons)** resulta em uma [simulação CBED](3-cbed-simulation.md); em ambos os casos o cálculo de intensidade muda automaticamente para **Teoria dinâmica**.

---

## Intensity calculation

![Intensity calculation](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Seleciona como as intensidades dos spots são calculadas.

### Somente erro de excitação

Em geral, o tamanho ou o brilho do ponto diminui à medida que aumenta a distância radial do ponto da rede recíproca à esfera de Ewald. Em **Esfera sólida**, o ponto deixa de ser desenhado quando essa distância é maior ou igual ao **Raio do ponto**. Em **Gaussiana**, o limite é três vezes o **Raio do ponto**, também excluído. Como ignora o fator de estrutura do cristal, este é o modo mais rápido e serve para conferir as posições dos pontos de difração.

Somente neste modo aparecem as seguintes opções:

| Opção | Descrição |
|--------|-------------|
| **Excluir todas as reflexões proibidas** | Oculta todas as reflexões proibidas pelo grupo espacial (centragem de rede, eixos helicoidais e planos de deslizamento). Marcá-la também marca e bloqueia a opção seguinte. |
| **Excluir reflexões proibidas por centragem de rede** | Oculta apenas as reflexões proibidas pela centragem de rede (ativada por padrão). |
| **Desenhar todos os pontos com o mesmo raio** | Desenha cada ponto incluído com o tamanho e o brilho que teria sobre a esfera de Ewald. O limite de corte permanece o mesmo. |

Os reflexos proibidos que permanecem visíveis são desenhados nas cores de **Pontos extintos** (consulte [Spot appearance](#spot-appearance)).

### Cinemática

Além do erro de excitação, o quadrado do módulo do fator de estrutura $\lvert F_{hkl} \rvert^2$ é incorporado à intensidade. As regras de extinção são corretamente refletidas, tornando este modo adequado para amostras finas ou difração fraca.

### Dinâmica (método de ondas de Bloch, somente elétron)

O método das ondas de Bloch (método de Bethe) leva em conta o espalhamento múltiplo e a variação da intensidade com a espessura. É útil para amostras espessas ou reflexões fortemente excitadas. Disponível apenas com **Elétrons**. Para a teoria, consulte o [Apêndice A3. Método das ondas de Bloch](../appendix/a3-bloch-wave/calculation.md).

> **Nota**: Quando **Teoria dinâmica** está selecionada, um painel **Configurações de ondas de Bloch** aparece abaixo.

---

## Bloch wave settings (teoria dinâmica)

![Bloch wave parameters](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Ativo apenas quando **Cálculo de intensidade = Teoria dinâmica**.

| Parâmetro | Descrição |
|-----------|-------------|
| **Ondas difratadas** | Número solicitado de feixes difratados (8–1000, padrão 240). Empates no limite de seleção podem aumentar o número efetivo. Verifique a convergência aumentando o número de feixes. O custo do cálculo dos autovalores cresce como $O(N^3)$. |
| **Espessura** | Espessura da amostra (nm) usada no cálculo dinâmico (0.01–10000 nm, padrão 50 nm) |

---

## Spot appearance

![Appearance](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controla como cada spot de difração é renderizado.


- **Esfera sólida / Gaussiana** : o modelo geométrico do ponto da rede recíproca (padrão **Esfera sólida**). **Esfera sólida** desenha a seção transversal (um círculo) entre uma esfera e a esfera de Ewald: o raio da esfera é $R\,I^{1/3}$ para **Cinemático & erro exc.** (volume da esfera ∝ intensidade) e $R$ para **Apenas erro de exc.**; para **Teoria dinâmica**, desenha-se um disco de raio $R\,I_\text{dyn}^{1/2}$ (área ∝ intensidade) sem o corte pela esfera de Ewald. **Gaussiana** desenha uma gaussiana bidimensional com $\sigma = R$. Nos modos de erro de excitação e cinemático, ela representa uma seção de uma gaussiana tridimensional. No modo dinâmico, em escala linear, a integral é proporcional à intensidade difratada.
- **Opacidade** varia de 0 a 100 %. Para **Esfera sólida**, 0 % corresponde a um ponto transparente e 100 % a um ponto opaco. Para **Gaussiana**, o ajuste só modifica a opacidade dependente da intensidade na escala de cores **Gray**.
- **Raio do ponto (R)** : raio virtual do ponto da rede recíproca (nm⁻¹; 0.01–1, padrão 0.2). O tamanho do spot é fixado pela combinação do modo de **Aparência** e do **Cálculo de intensidade** (veja acima).
- **Brilho**, **Escala de cores**, **Escala log** : exibidos apenas no modo **Gaussiana**. **Brilho** ajusta a intensidade integrada da gaussiana renderizada; a **Escala de cores** é **Gray** (spots nas cores de ponto abaixo), **Cold-warm**, **Spectrum** ou **Fire**; **Escala log** exibe as intensidades em escala logarítmica (útil para padrões com grande contraste de intensidade).
- **Cor do ponto** : exibida enquanto a **Escala de cores** for **Gray** (a configuração inicial). **Pontos gerais**, **Pontos extintos (paraf./desl.)** e **Pontos extintos (centragem)** definem as cores dos reflexos permitidos e proibidos.
- **Cor por cristal** : quando marcado, os spots são desenhados na cor atribuída a cada cristal (também para um único cristal).

---

## Spot labels

Os rótulos sobrepostos aos spots são selecionados na [barra de ferramentas](index.md#toolbar).

| Rótulo | Conteúdo |
|-------|---------|
| **Index** | índices de Miller $(hkl)$; quatro índices $(hkil)$ quando **Opções ▸ Usar índice de Miller-Bravais (hkil)** da janela principal está ativado e o cristal usa eixos hexagonais (os rótulos das linhas de Kikuchi, dos anéis de Debye e da vista 3-D seguem a mesma configuração) <!-- 261105Cl 監査: C23 --> |
| **d** | distância interplanar $d$, em Å ou nm conforme a unidade de comprimento da janela principal <!-- 261106Cl 作者の決定 C20 --> |
| **1/d** | inverso da distância interplanar $1/d$, em nm⁻¹ ou Å⁻¹ conforme a unidade de comprimento da janela principal <!-- 261106Cl 作者の決定 C2 --> |
| **Distância** | distância no detector entre o spot e o spot transmitido (direto) (mm), medida entre as posições desenhadas; por isso vale também para um detector inclinado, para a câmera de precessão de raios X e para o Retro-Laue (medida a partir do orifício do feixe); não é exibida quando o feixe transmitido não atinge o detector <!-- 261105Cl 監査: DrawDiffractionSpotsLabel (C15)。L2 tan2θ は傾けない平板の検出器だけ --> |
| **2θ** | ângulo de espalhamento $2\theta$ (mesma definição dos círculos concêntricos da escala 2θ) |
| **χ** | ângulo azimutal $\chi$, medido a partir da direção para cima (12 horas), positivo no sentido horário (mesma definição das linhas radiais da escala azimutal) |
| **Erro excit.** | Erro de excitação $S_g$ no modo dinâmico ou desvio radial com sinal em relação à esfera de Ewald nos demais modos, em nm⁻¹ ou Å⁻¹ conforme a unidade de comprimento da janela principal. |
| **Intensidade** | intensidade relativa (%) no modo **Cinemático & erro exc.**; no modo **Teoria dinâmica**, a intensidade relativa (% do feixe difratado mais intenso, excluindo 000) e a amplitude complexa na superfície de saída. Nada é exibido no modo **Apenas erro de exc.** |

---

## Operações compartilhadas

Informações do detector, espelhamento, exibição do espaço recíproco, linhas de Kikuchi, anéis de Debye, linhas de escala, configurações de cor, salvamento e similares são comuns a todos os modos. Consulte a [página de visão geral](index.md). Os detalhes por reflexão obtidos do cálculo dinâmico podem ser examinados em [informação dos spots de difração](index.md#diffraction-spot-information).

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Cálculo SAED com feixe paralelo](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md)
- [Simulação de difração eletrônica por precessão (PED)](2-ped-simulation.md)
- [Definição do sistema de coordenadas](../appendix/a1-coordinate-system/1-orientation.md)
