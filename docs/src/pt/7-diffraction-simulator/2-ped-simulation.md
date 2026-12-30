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
| **Passo** | Número de direções de feixe paralelo amostradas sobre o cone de precessão (2–1080, padrão 36). O tempo de cálculo cresce linearmente com esse número. Amostras espessas precisam de mais direções: em testes com Si e GaAs (200 kV, ângulo de precessão de 17,5 mrad), passar de 32 para 64 direções mudou as intensidades em menos de 0,05 % a 20 nm, mas em 7–8 % a 100 nm (diferença L2 relativa) | 36–72 |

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
