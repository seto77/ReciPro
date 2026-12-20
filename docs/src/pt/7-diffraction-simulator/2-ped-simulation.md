# Simulação de Difração Eletrônica por Precessão (PED)

A simulação de **PED (Precession Electron Diffraction)** calcula padrões de difração de elétrons obtidos pela precessão do feixe incidente em um cone ao redor do eixo óptico.

> Esta página lista todas as configurações que aparecem no lado direito quando você seleciona **Fonte de ondas = Elétrons, Óptica = Precessão (elétrons), Cálculo de intensidade = Teoria dinâmica (automático)**. Observe que **selecionar Precessão (elétrons) em Óptica alterna automaticamente o cálculo de intensidade para Teoria dinâmica**. Para operações que abrangem toda a janela, como desenho e salvamento, consulte a [página de visão geral](index.md).

Condições da GUI: **Fonte de ondas = Elétrons, Óptica = Precessão (elétrons), Cálculo de intensidade = Teoria dinâmica (automático)**

![Simulador de difração no modo PED](../../assets/cap-pt-auto/FormDiffractionSimulator-ped.png)

---

## Visão geral

Na PED, o feixe de elétrons descreve um cone de precessão em torno do eixo óptico. Calcula-se a média das intensidades difratadas para as direções do feixe ao longo do cone. Em relação à SAED convencional, isso pode trazer as vantagens a seguir.

- Os efeitos dinâmicos podem ser reduzidos pela média sobre as direções do feixe, mas não eliminados: as intensidades ainda dependem da espessura e não são intensidades cinemáticas
- As reflexões de zonas de Laue de ordem superior (HOLZ) podem ser observadas com mais clareza
- As intensidades costumam ser mais adequadas para análise de estrutura do que as de SAED

---

## Fonte de ondas {#wavelength-setup}

![Fonte de ondas](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Para a PED, selecione **Elétrons** como fonte. Informe a energia do elétron (keV) ou o comprimento de onda (Å ou nm, padrão Å). O programa calcula a outra grandeza pela relação relativística entre energia e comprimento de onda.

---

## Óptica {#incident-beam}

![Óptica](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Em **Óptica** (a geometria do feixe incidente), selecione **Precessão (elétrons)** (disponível apenas quando **Elétrons** está selecionado).

> **Nota** : Selecionar **Precessão (elétrons)** **alterna automaticamente o cálculo de intensidade para Teoria dinâmica**, e o painel de configurações do método de ondas de Bloch e o painel de configurações da precessão aparecem. **Apenas erro de exc.** / **Cinemático & erro exc.** não podem mais ser selecionados.

---

## Configurações de precessão

![Parâmetros de precessão](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Defina a forma e a amostragem do cone de precessão.

| Parâmetro | Descrição | Recomendado |
|-----------|-------------|-------------|
| **Âng. prec.** | Ângulo de precessão, isto é, o semiângulo de abertura do cone de precessão (mrad; 0.1–500, padrão 50) <!-- 261106Cl 仕上げ R3 D1: 欄名 Semiângulo → Âng. prec. -->. O padrão de 50 mrad está acima da faixa recomendada; insira o ângulo do seu experimento | 10–40 mrad |
| **Passo** | Número de direções de feixe paralelo amostradas sobre o cone de precessão (2–1080, padrão 36). Valores maiores produzem uma integração mais suave, mas aumentam o tempo de cálculo linearmente. Amostras espessas precisam de mais direções: em testes com Si e GaAs a 200 kV e 17,5 mrad com 64 e 128 ondas, passar de 32 para 64 direções mudou o conjunto de intensidades em menos de 0,05 % a 20 nm, mas em 7–8 % a 100 nm (diferença L2 relativa, incluindo o feixe direto) | 36–72 |

---

## Cálculo de intensidade e configurações de ondas de Bloch

Ao selecionar **Precessão (elétrons)**, o **Cálculo de intensidade** fica automaticamente fixado em **Teoria dinâmica**. Para o feixe paralelo em cada direção de precessão, a intensidade difratada é calculada pelo método das ondas de Bloch. A média das intensidades de cada reflexão em todos os passos de precessão dá o padrão de PED.

![Parâmetros de ondas de Bloch](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parâmetro | Descrição | Recomendado |
|-----------|-------------|-------------|
| **Ondas difratadas** | Número solicitado de feixes difratados por direção de incidência (8–1000, padrão 240). Empates no limite de seleção podem aumentar o número efetivo. O custo do cálculo dos autovalores cresce como $O(N^3)$. | Comece pelo padrão e aumente o valor para verificar a convergência. |
| **Espessura** | Espessura da amostra usada no cálculo dinâmico (nm; 0.01–10000, padrão 50) | — |

O custo computacional é aproximadamente "número de passos × cálculo de ondas de Bloch por direção". Para detalhes do cálculo dinâmico, consulte [Cálculo dinâmico (método de ondas de Bloch)](../appendix/a3-bloch-wave/calculation.md).

---

## Aparência dos pontos

![Aparência](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controla como cada ponto de difração é desenhado.

- **Esfera sólida / Gaussiana** — em PED, **Esfera sólida** desenha um disco de área proporcional à média da intensidade difratada sobre as orientações. **Gaussiana** desenha uma gaussiana bidimensional com $\sigma = R$.
- **Opacidade** varia de 0 a 100 %. Para **Esfera sólida**, 0 % corresponde a um ponto transparente e 100 % a um ponto opaco. Para **Gaussiana**, o ajuste só modifica a opacidade dependente da intensidade na escala de cores **Gray**.
- **Raio do ponto** (*R*) : Raio dos pontos da rede recíproca. Em uma escala linear de intensidade, a integral gaussiana $=$ Brilho $\times I_\text{dyn}$, e a Esfera sólida usa o raio $R \times I_\text{dyn}^{1/2}$ (de modo que a área é proporcional à intensidade dinâmica).
- **Brilho**, **Escala de cores**, **Escala log** : exibidos apenas no modo **Gaussiana**. **Brilho** ajusta a intensidade integrada da gaussiana desenhada; a **Escala de cores** é **Gray** (pontos nas cores de ponto abaixo), **Cold-warm**, **Spectrum** ou **Fire**; **Escala log** exibe a intensidade em escala logarítmica.
- **Cor do ponto** : exibida enquanto a **Escala de cores** for **Gray** (a configuração inicial): **Pontos gerais** / **Pontos extintos (paraf./desl.)** / **Pontos extintos (centragem)**.
- **Cor por cristal** : Desenha os pontos na cor atribuída a cada cristal.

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
