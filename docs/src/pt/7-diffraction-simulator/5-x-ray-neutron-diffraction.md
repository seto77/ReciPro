# Simulação de difração de raios X / nêutrons

A **simulação de difração de raios X / nêutrons** calcula padrões de difração de monocristal para raios X e nêutrons. É um dos principais modos do [simulador de difração](index.md).

> Esta página lista todas as configurações que aparecem no lado direito quando você seleciona **Raios X** (ou **Nêutrons**) como fonte de ondas. Para operações que afetam toda a janela, como desenhar e salvar, consulte a [página de visão geral](index.md).

Condições da GUI: Fonte de ondas = Raios X / Nêutrons · Óptica = Feixe paralelo / Precessão (raios X, ZOLZ) / Retro-Laue (raios X) · Cálculo de intensidade = Apenas erro de exc. / Cinemático & erro exc.

![Simulador de difração no modo raios X / nêutrons](../../assets/cap-pt-auto/FormDiffractionSimulator-xray.png)

---

## Visão geral

Os raios X usados em difração (Cu Kα₁, 0,15406 nm = 1,5406 Å) costumam ter comprimentos de onda maiores que os dos elétrons em um microscópio eletrônico de transmissão típico. Por isso, a esfera de Ewald tem maior curvatura e, em geral, menos pontos da rede recíproca satisfazem simultaneamente a condição de difração. A teoria cinemática permite estimar as intensidades quando o espalhamento múltiplo é fraco. O ReciPro só oferece cálculos dinâmicos para elétrons.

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

Defina **Element** como **0: Custom** e insira diretamente a energia (keV) ou o comprimento de onda (Å). Qualquer comprimento de onda pode ser usado.

---

## Óptica {#incident-beam-mode}

![Óptica](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Seleciona a geometria do feixe incidente. Três modos estão disponíveis para raios X.

### Feixe paralelo {#parallel}

A onda plana padrão. Um feixe incidente paralelo, usado para SAED e difração de raios X de monocristal.

### Precessão (raios X, ZOLZ) — câmera de precessão {#precession-x-ray--precession-camera}

Simula uma câmera de precessão de raios X. Trata-se de uma fotografia de precessão que captura uma única camada da rede recíproca. Os anéis de Debye são desenhados como círculos de raio $2L_2\sin\theta$ ($L_2$ = comprimento de câmera 2), iguais aos círculos da escala 2θ. <!-- 261105Cl 監査: DrawDebyeRing (C6) -->

### Retro-Laue (raios X) — Laue de retrorreflexão {#back-laue-back-reflection-laue}

Simula um padrão de Laue de retrorreflexão com raios X brancos (policromáticos). Nessa geometria de retrorreflexão, o detector é colocado do lado da fonte; as caixas de energia / comprimento de onda e o seletor de elemento do controle **Fonte de ondas** ficam ocultos e **Flat white** é exibido em seu lugar. Os spots são projetados sobre um detector plano **perpendicular ao feixe**, posicionado à distância do comprimento de câmera no lado da fonte; a inclinação do detector **Tau / Phi** da [Geometria do detector](index.md#detector-geometry) não é usada nessa projeção.

- O espectro branco é cortado em **50 keV**: os reflexos são coletados até $d = \lambda(50\ \text{keV})/2$, e nenhuma ponderação espectral é aplicada.
- Os harmônicos $n\mathbf{g}$ situados na mesma reta que passa pela origem caem no mesmo spot; seus $\lvert F\rvert^2$ são somados no reflexo de menor ordem, e as intensidades dos spots são normalizadas pelo spot mais intenso.
- **Dispersão anômala (f', f'')** é desativada (a energia não tem um valor único), e o **Raio do ponto** não tem unidade neste modo.
- 2θ (posição do mouse, rótulos dos spots e escala 2θ) é o ângulo de espalhamento: 180° no orifício do feixe, no centro, diminuindo para fora. <!-- 261105Cl 監査: Back Laue の 2θ (C13) -->
- Todos os cristais selecionados são desenhados; com mais de um cristal (ou com **Cor por cristal** ativado), os spots de cada cristal assumem a cor desse cristal. <!-- 261105Cl 監査: Back Laue の複数結晶 -->

> **Nota**: As opções de **Óptica** acompanham a fonte de ondas. **Precessão (elétrons)** e **Convergência (elétrons)** aparecem somente quando **Elétrons** está selecionado, enquanto as opções **Precessão (raios X, ZOLZ)** e **Retro-Laue (raios X)** acima aparecem somente quando **Raios X** está selecionado. Para nêutrons, apenas **Feixe paralelo** está disponível. Dependendo do estado no momento da captura, a captura de tela pode não mostrar as opções específicas de raios X.

---

## Cálculo da intensidade

![Intensity](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Selecione o método de cálculo das intensidades dos pontos. As descrições a seguir valem para difração de raios X com feixe paralelo ou com precessão. Em **Retro-Laue (raios X)**, as duas opções usam o quadrado do módulo do fator de estrutura e somam as intensidades dos harmônicos sobrepostos.

### Apenas erro de exc.

O tamanho ou o brilho do ponto depende da distância radial à esfera de Ewald no caso de feixe paralelo e da distância ao plano da zona de Laue de ordem zero no caso de precessão. Em **Esfera sólida**, os pontos são omitidos a distâncias maiores ou iguais ao **Raio do ponto**. Em **Gaussiana**, são omitidos a partir de três vezes o **Raio do ponto**. O fator de estrutura é ignorado.

Somente neste modo aparecem as seguintes opções:

- **Excluir todas as reflexões proibidas** / **Excluir reflexões proibidas por centragem de rede** (padrão: apenas centragem de rede) : ocultam os reflexos proibidos pelo grupo espacial. Os reflexos não ocultados são desenhados nas cores separadas definidas em **Cor do ponto** (proibidos por eixo helicoidal/plano de deslizamento e proibidos pela centragem de rede).
- **Desenhar todos os pontos com o mesmo raio** desenha cada ponto incluído com o tamanho e o brilho que teria na condição de difração. O limite de corte permanece o mesmo.

### Cinemático & erro exc.

Além do erro de excitação, o quadrado do módulo do fator de estrutura $\lvert F_{hkl} \rvert^2$ é incorporado à intensidade. Este cálculo cinemático respeita as ausências sistemáticas. Os fatores de Lorentz e de polarização não são incluídos (esta é uma simulação do padrão geométrico).

- **Dispersão anômala (f', f'')** (só para raios X, ativada por padrão) acrescenta as correções de dispersão anômala f′ e f″ na energia atual dos raios X aos fatores de espalhamento atômico, inclusive aos usados nos anéis de Debye. Em um cristal não centrossimétrico, o espalhamento anômalo pode violar a lei de Friedel e produzir intensidades diferentes para $hkl$ e $\bar h\bar k\bar l$ (um par de Bijvoet). A diferença depende da estrutura, da reflexão e da energia dos raios X. A opção fica desativada em **Retro-Laue (raios X)**. Veja [Fator de estrutura](../appendix/a2-beam-interaction/structure-factor.md).

> **Nota**: A **teoria dinâmica** está desabilitada para raios X (disponível somente quando a radiação de elétrons está selecionada).

---

## Aparência dos spots

![Appearance](../../assets/cap-pt-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Controla como cada spot de difração é renderizado.

- **Esfera sólida / Gaussiana** : modelo geométrico do ponto da rede recíproca. A descrição a seguir vale para feixe paralelo. **Esfera sólida** desenha a seção transversal entre uma esfera e a esfera de Ewald; com **Cinemático & erro exc.**, o raio da esfera é $R \times I_\text{rel}^{1/3}$ (de modo que o *volume* da esfera é proporcional à intensidade relativa), e com **Apenas erro de exc.** é o próprio *R*. **Gaussiana** usa a seção transversal entre uma gaussiana 3D com σ = *R* e a esfera de Ewald e omite os pontos da rede recíproca cuja distância radial à esfera de Ewald é maior ou igual a $3R$.
- **Opacidade** varia de 0 a 100 %. Para **Esfera sólida**, 0 % corresponde a um ponto transparente e 100 % a um ponto opaco. Para **Gaussiana**, o ajuste só modifica a opacidade dependente da intensidade na escala de cores **Gray**.
- **Raio do ponto (R)** : raio do ponto da rede recíproca. O tamanho do spot renderizado é determinado pela combinação de **Aparência** e **Cálculo de intensidade**.
- **Brilho** : ativo apenas no modo **Gaussiana**. Define a intensidade integrada da gaussiana renderizada.
- **Escala de cores** (apenas Gaussiana) : **Gray**, **Cold-warm**, **Spectrum** ou **Fire**.
- **Escala log** (apenas Gaussiana) : exibe as intensidades em escala logarítmica.
- **Cor do ponto** : cores dos spots usadas com a escala de cores **Gray** (este grupo fica oculto para as outras escalas de cores).
- **Cor por cristal** : quando marcado, desenha os spots na cor atribuída a cada cristal.

---

## Anéis de Debye (policristalino)

Os anéis de Debye de uma amostra policristalina podem ser exibidos. Ative **Anéis de Debye** na barra de ferramentas (consulte [Barra de ferramentas](index.md#toolbar)).

- **Ignorar intensidade de difração** : desenha todos os anéis com a mesma cor e intensidade (usado para uma comparação puramente geométrica que ignora o fator de estrutura).
- **Mostrar rótulos de índices** : exibe os índices {*hkl*} próximo a cada anel (quatro índices {*hkil*} com **Opções ▸ Usar índice de Miller-Bravais (hkil)** ativado para eixos hexagonais). <!-- 261105Cl 監査: DrawDebyeRing (C23) -->

As configurações detalhadas estão na aba **Anéis de Debye** do [menu de abas](index.md#drawing-overlay-tabs).

---

## Difração de nêutrons

Selecionar **Nêutrons** em **Fonte de ondas** calcula um padrão de difração de nêutrons.
Insira a energia (meV) ou o comprimento de onda (Å ou nm, alternável; padrão Å). A **Óptica** só pode ser **Feixe paralelo**. O cálculo da intensidade pode ser **Apenas erro de exc.** ou **Cinemático & erro exc.** (a **Teoria dinâmica** não está disponível). A intensidade cinemática usa o comprimento de espalhamento de nêutrons em vez do fator de espalhamento atômico.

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

Para operações que afetam toda a janela, como comprimento de câmera, geometria do detector, salvamento de padrões e configurações de cor, consulte a [página de visão geral](index.md). A geometria detalhada do detector é configurada na janela de geometria mostrada abaixo.

![Configurações da geometria do detector](../../assets/cap-pt-auto/FormDiffractionSimulatorGeometry.png)

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação SAED](1-saed-simulation.md)
- [Simulação de difração de elétrons por precessão (PED)](2-ped-simulation.md)
- [Simulação de difração de elétrons por feixe convergente (CBED)](3-cbed-simulation.md)
- [Sistema de coordenadas — orientação do cristal](../appendix/a1-coordinate-system/1-orientation.md)
