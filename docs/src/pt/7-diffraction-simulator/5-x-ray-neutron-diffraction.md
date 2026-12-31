# Simulação de difração de raios X / nêutrons

A **simulação de difração de raios X / nêutrons** calcula padrões de difração de monocristal para raios X e nêutrons. É um dos principais modos do [simulador de difração](index.md).

> Para as operações comuns a todos os modos, como desenhar e salvar, consulte a [página de visão geral](index.md).

Condições da GUI: Fonte de ondas = Raios X / Nêutrons · Óptica = Feixe paralelo / Precessão (raios X, ZOLZ) / Retro-Laue (raios X) · Cálculo de intensidade = Apenas erro de exc. / Cinemático & erro exc.

![Simulador de difração no modo raios X / nêutrons](../../assets/cap-pt-auto/FormDiffractionSimulator-xray.png)

---

## Visão geral

Os raios X usados em difração costumam ter comprimentos de onda maiores que os dos elétrons em um microscópio eletrônico de transmissão típico. Por isso, a esfera de Ewald tem maior curvatura e, em geral, menos pontos da rede recíproca satisfazem simultaneamente a condição de difração. A teoria cinemática permite estimar as intensidades quando o espalhamento múltiplo é fraco. O ReciPro só oferece cálculos dinâmicos para elétrons.

---

## Fonte de ondas {#wave-length}

![Fonte de ondas](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Selecione **Raios X** como **Fonte de ondas**. Os raios X podem ser especificados de duas maneiras: raios X característicos e radiação síncrotron.

### Raios X característicos

A escolha de um **elemento** e de uma **transição** fixa o comprimento de onda dos raios X característicos. A transição é especificada na notação de Siegbahn (Kα₁ / Kα₂ / Kβ, etc.). Comprimentos de onda Kα₁ de elementos representativos:

| Elemento | Linha | Comprimento de onda (Å) | Energia (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Radiação síncrotron

Defina **Elemento** como **0: Custom** e insira diretamente a energia (keV) ou o comprimento de onda (Å). Qualquer comprimento de onda pode ser usado.

---

## Óptica {#incident-beam-mode}

![Óptica](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Três modos estão disponíveis para raios X.

### Feixe paralelo {#parallel}

Uma onda plana incide sobre o cristal.

### Precessão (raios X, ZOLZ) — câmera de precessão {#precession-x-ray--precession-camera}

Simula uma fotografia de precessão de raios X, que registra apenas a camada da zona de Laue de ordem zero (ZOLZ) da rede recíproca. Os anéis de Debye são desenhados como círculos de raio $2L_2\sin\theta$ ($L_2$ = comprimento de câmera 2), iguais aos círculos da escala 2θ.

### Retro-Laue (raios X) — Laue de retrorreflexão {#back-laue-back-reflection-laue}

Simula um padrão de Laue de retrorreflexão com raios X brancos (policromáticos). As caixas de energia / comprimento de onda e o seletor de elemento do controle **Fonte de ondas** ficam ocultos e **Flat white** é exibido em seu lugar. Os spots são projetados sobre um detector plano **perpendicular ao feixe**, posicionado à distância do comprimento de câmera no lado da fonte. A inclinação do detector **Tau / Phi** da [Geometria do detector](index.md#detector-geometry) não é usada.

- O espectro branco é cortado em **50 keV**: os reflexos são coletados até $d = \lambda(50\ \text{keV})/2$, e nenhuma ponderação espectral é aplicada.
- Os harmônicos $n\mathbf{g}$ situados na mesma reta que passa pela origem caem no mesmo spot; seus $\lvert F\rvert^2$ são somados e normalizados pelo spot mais intenso.
- **Dispersão anômala (f', f'')** é desativada (a energia não tem um valor único), e o **Raio do ponto** não tem unidade neste modo.
- 2θ (posição do mouse, rótulos dos spots e escala 2θ) é o ângulo de espalhamento: 180° no orifício do feixe, no centro, diminuindo para fora.
- Com mais de um cristal (ou com **Cor por cristal** ativado), os spots de cada cristal assumem a cor desse cristal.

---

## Cálculo da intensidade

![Intensidade](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

As descrições a seguir valem para difração de raios X com feixe paralelo ou com precessão. Em **Retro-Laue (raios X)**, as duas opções usam o quadrado do módulo do fator de estrutura e somam as intensidades dos harmônicos sobrepostos.

### Apenas erro de exc.

O tamanho ou o brilho do ponto depende da distância radial à esfera de Ewald no caso de feixe paralelo e da distância ao plano da zona de Laue de ordem zero no caso de precessão. O limite de corte e as opções que aparecem somente neste modo (reflexões proibidas etc.) são os mesmos da [SAED](1-saed-simulation.md#somente-erro-de-excitação).

### Cinemático & erro exc.

Além do erro de excitação, o quadrado do módulo do fator de estrutura $\lvert F_{hkl} \rvert^2$ é incorporado à intensidade. Os fatores de Lorentz e de polarização não são incluídos.

- **Dispersão anômala (f', f'')** (só para raios X, ativada por padrão) : acrescenta as correções de dispersão anômala f′ e f″ na energia atual dos raios X aos fatores de espalhamento atômico, inclusive aos usados nos anéis de Debye. Em um cristal não centrossimétrico, isso pode violar a lei de Friedel e produzir intensidades diferentes para $hkl$ e $\bar h\bar k\bar l$ (um par de Bijvoet). Veja [Fator de estrutura](../appendix/a2-beam-interaction/structure-factor.md).

---

## Aparência dos spots

![Aparência](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Os itens são os mesmos de [Spot appearance da SAED](1-saed-simulation.md#spot-appearance).

---

## Anéis de Debye (policristalino)

Ative **Anéis de Debye** na barra de ferramentas para exibir os anéis de Debye de uma amostra policristalina. As configurações estão na aba **Anéis de Debye** das [Abas de overlay de desenho](index.md#drawing-overlay-tabs).

---

## Difração de nêutrons

Selecionar **Nêutrons** em **Fonte de ondas** calcula um padrão de difração de nêutrons.
Insira a energia (meV) ou o comprimento de onda (Å ou nm, alternável; padrão Å). A **Óptica** só pode ser **Feixe paralelo**, e o cálculo da intensidade é **Apenas erro de exc.** ou **Cinemático & erro exc.** A intensidade cinemática usa o comprimento de espalhamento de nêutrons em vez do fator de espalhamento atômico.

---

## Diferenças entre difração de raios X e de elétrons

| Característica | Difração de raios X | Difração de elétrons |
|---------|-------------------|----------------------|
| Comprimento de onda | Longo (0.5–2.5 Å) | Curto (0.02–0.04 Å) |
| Curvatura da esfera de Ewald | Grande | Pequena (quase plana) |
| Reflexões simultâneas | Poucas | Muitas |
| Fator de espalhamento | Fator de espalhamento atômico $f(s)$ | Fator de espalhamento eletrônico $f_e(s)$ |
| Efeitos dinâmicos | Geralmente pequenos | Grandes |
| Regras de extinção | Respeitadas no cálculo cinemático. Em experimentos, a difração múltipla pode produzir reflexões proibidas. | Podem ser violadas pelo espalhamento múltiplo |

---

## Operações comuns

A geometria do detector é definida na janela abaixo (consulte [Geometria do detector](index.md#detector-geometry)).

![Configurações da geometria do detector](../../assets/cap-pt-auto/FormDiffractionSimulatorGeometry.png)

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação SAED](1-saed-simulation.md)
- [Simulação de difração de elétrons por precessão (PED)](2-ped-simulation.md)
- [Simulação de difração de elétrons por feixe convergente (CBED)](3-cbed-simulation.md)
- [Sistema de coordenadas — orientação do cristal](../appendix/a1-coordinate-system/1-orientation.md)
