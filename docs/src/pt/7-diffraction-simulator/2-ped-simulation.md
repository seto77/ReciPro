# Simulação de Difração Eletrônica por Precessão (PED)

A simulação de **PED (Precession Electron Diffraction)** calcula padrões de difração de elétrons obtidos pela precessão do feixe incidente em um cone ao redor do eixo óptico.

> Para as operações comuns a todos os modos, como desenho e salvamento, consulte a [página de visão geral](index.md).

Condições da GUI: **Fonte de ondas = Elétrons, Óptica = Precessão (elétrons), Cálculo de intensidade = Teoria dinâmica (automático)**

![Simulador de difração no modo PED](../../assets/cap-pt-auto/FormDiffractionSimulator-ped.png)

---

## Visão geral

Na PED, o feixe de elétrons descreve um cone de precessão em torno do eixo óptico, e calcula-se a média das intensidades difratadas para as direções do feixe ao longo do cone. A média pode reduzir os efeitos dinâmicos, mas não os elimina: as intensidades ainda dependem da espessura e não são intensidades cinemáticas.

---

## Fonte de ondas {#wavelength-setup}

![Fonte de ondas](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Selecione **Elétrons** como **Fonte de ondas** e informe a energia ou o comprimento de onda (como na [SAED](1-saed-simulation.md#wave-length)).

---

## Óptica {#incident-beam}

![Óptica](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Em **Óptica** (a geometria do feixe incidente), selecione **Precessão (elétrons)**. O **Cálculo de intensidade** fica então fixado em **Teoria dinâmica**, e aparecem o painel de configurações do método de ondas de Bloch e o painel de configurações da precessão.

---

## Configurações de precessão

![Parâmetros de precessão](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Parâmetro | Descrição | Recomendado |
|-----------|-------------|-------------|
| **Âng. prec.** | Semiângulo de abertura do cone de precessão (mrad; 0.1–500, padrão 50). O padrão de 50 mrad está acima da faixa recomendada; insira o ângulo do seu experimento | 10–40 mrad |
| **Passo** | Número de direções de feixe paralelo calculadas em intervalos iguais ao longo do cone de precessão (2–1080). O tempo de cálculo é proporcional a ele | **Auto** |
| **Auto** | Define **Passo** a partir do ângulo de precessão e da espessura (ativado por padrão). Desative para digitar um número | Ativado |
| **Comparar passos** | Abre uma janela que compara as intensidades calculadas com diferentes números de passos ([veja abaixo](#compare-steps)) | — |

### Número de passos {#precession-steps}

Quanto maior o ângulo de precessão e mais espessa a amostra, mais a intensidade varia ao longo do cone e mais direções são necessárias. **Auto** usa 0,16 × ângulo de precessão (mrad) × espessura (nm), arredondado para o múltiplo de 36 superior, com mínimo de 36 e máximo de 1080. Enquanto o cristal é girado (com o mouse ou pela rotação automática da janela principal), o padrão é desenhado com 36 passos; quando a rotação para, ele é redesenhado com o número automático.

A tabela mostra a diferença das intensidades em relação a um cálculo com pelo menos quatro vezes mais passos que **Auto**: a soma das diferenças absolutas de todas as reflexões, exceto 000, dividida pela intensidade total (Si e GaAs, 200 kV, 240 ondas difratadas, a 0,5° de [001]).

| Ângulo de precessão | Espessura | 36 passos | 72 passos | Auto |
|---|---|---:|---:|---:|
| 17,5 mrad | 20 nm | 0,05–0,13 % | 0,01–0,04 % | 0,01–0,04 % (72) |
| 17,5 mrad | 50 nm | 6,9–11,0 % | 0,30–0,68 % | 0,02–0,05 % (144) |
| 17,5 mrad | 100 nm | 20–26 % | 8,4–11,5 % | 0,04–0,08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2,6–5,7 % | 0,03–0,05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0,04–0,09 % (432) |

Essa diferença vem apenas do número de passos. Reflexões fracas e reflexões de zonas de Laue de ordem superior podem diferir mais; verifique com **Comparar passos** as reflexões que você usa.

### Comparação dos passos de precessão {#compare-steps}

A janela calcula uma vez com o número em **Máx. de passos** e lista, para cada reflexão, a intensidade obtida com 1/4, 1/2 e todos os passos, junto com as diferenças em relação ao máximo (ΔI, %). **Diferença total** é a grandeza definida acima. Mesmo que a diferença com 1/2 seja pequena, aumente **Máx. de passos** mais uma vez e verifique se as reflexões utilizadas não mudam. O cristal, a orientação, o ângulo de precessão, a espessura e o número de ondas difratadas são os do simulador de difração, cujo padrão não muda. A tabela pode ser salva em CSV ou copiada para a área de transferência.

---

## Cálculo de intensidade e configurações de ondas de Bloch

As intensidades difratadas em cada direção do feixe são calculadas pelo método das ondas de Bloch, e a média das intensidades de cada reflexão em todas as direções dá o padrão de PED.

![Parâmetros de ondas de Bloch](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parâmetro | Descrição | Recomendado |
|-----------|-------------|-------------|
| **Ondas difratadas** | Número solicitado de feixes difratados por direção de incidência (8–1000, padrão 240). Empates no limite de seleção podem aumentar o número efetivo. O custo do cálculo dos autovalores cresce como $O(N^3)$. | Comece pelo padrão e aumente o valor para verificar a convergência. |
| **Espessura** | Espessura da amostra usada no cálculo dinâmico (nm; 0.01–10000, padrão 50) | — |

Para detalhes do cálculo dinâmico, consulte [Cálculo dinâmico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aparência dos pontos

![Aparência](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Os itens são os mesmos de [Spot appearance da SAED](1-saed-simulation.md#spot-appearance) para **Teoria dinâmica**, com as intensidades em média sobre todas as direções do feixe.

---

## Comparação com SAED

| Característica | SAED | PED |
|---------|------|-----|
| Feixe | Paralelo, fixo | Em precessão (varredura cônica) |
| Efeitos dinâmicos | Podem ser grandes | A média sobre as orientações pode reduzi-los, mas não os elimina. |
| Reflexões HOLZ | Podem ser difíceis de observar | Podem ficar mais visíveis |
| Confiabilidade da intensidade | Pode ser insuficiente para análise de estrutura | Muitas vezes mais adequada para análise de estrutura do que a de SAED |
| Tempo de cálculo | Curto | Longo |

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação de difração de raios X](5-x-ray-neutron-diffraction.md)
- [Simulação SAED](1-saed-simulation.md)
- [Cálculo dinâmico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md)
