# Interação do feixe

A **Interação do feixe** calcula como o cristal selecionado interage com um feixe incidente de **raios X, elétrons ou nêutrons**: as reflexões permitidas e seus fatores de estrutura, a atenuação e o transporte do feixe, os fatores de espalhamento atômico de cada elemento e (para raios X) as linhas de fluorescência características.

![Interação do feixe](../assets/cap-pt-auto/FormBeamInteraction.png)

Selecione o feixe incidente no topo da janela e leia os resultados nas abas **Reflexões**, **Atenuação & Transporte**, **Fatores de dispersão** e **Fluorescência**. Use as abas **X-ray / Electron / Neutron** nas figuras abaixo para ver a janela com cada feixe.

!!! tip "Fundamentos de física do estado sólido (Apêndice A2)"
    O significado das grandezas de cada aba e a forma de calculá-las são explicados no **[Apêndice A2. Interação do feixe (fundamentos de física do estado sólido)](appendix/a2-beam-interaction/index.md)**.

!!! note "Dados de raios X e a biblioteca xraylib incluída"
    A dispersão anômala $f'/f''$, os saltos das bordas de absorção, os rendimentos de fluorescência, $F(q)+S(q)$ e a decomposição em foto / Rayleigh / Compton da atenuação de massa são avaliados com a biblioteca **[xraylib](https://github.com/tschoonj/xraylib)** incluída. Se o xraylib não estiver disponível, o ReciPro usa suas tabelas internas (atenuação apenas por fotoabsorção, apenas energias de linhas características). Os valores indisponíveis mostram **N/A** ou ficam em branco, e a linha **fonte** de cada tabela informa quais dados foram utilizados.

---

## Atalhos de teclado e mouse

Esta janela não possui combinações de teclas especiais. <kbd>F1</kbd> abre esta página do manual.

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para ver cada janela de relance.

---

## Feixe e comprimento de onda

![Controle do comprimento de onda](../assets/cap-pt-auto/FormBeamInteraction.waveLengthControl.png)

- **Raios X / Elétrons / Nêutrons** : o tipo de feixe incidente.
- Para **Raios X**, escolher o **Elemento** (material do anodo) e a linha característica (Kα, etc.) define o comprimento de onda dessa linha.
- Os campos **Energia** (keV para raios X e elétrons, meV para nêutrons) e **Compr. de onda** (Å ou nm) estão vinculados; editar um atualiza o outro.
- **Unit (Å / nm)** alterna a unidade de comprimento usada para o espaçamento d e grandezas semelhantes.
- Alternar o feixe restaura as configurações usadas por último com ele. As configurações iniciais são Cu Kα para raios X, 200 keV para elétrons e 25,3 meV (nêutrons térmicos). Elas não são mantidas depois que o ReciPro é fechado.

As abas disponíveis e seu conteúdo dependem do feixe:

| Feixe | Reflexões | Atenuação & Transporte | Fatores de dispersão | Fluorescência |
|------|------|------|------|------|
| **Raios X** | fatores de estrutura incl. dispersão anômala | µ/ρ, µ, transmissão + bordas de absorção (vs energia) | $f(s)$ (Waasmaier–Kirfel ou Temari) ou $F(q)+S(q)$ | linhas características + traços EDX |
| **Elétrons** | fatores de estrutura de elétrons | σ, MFP, \|dE/ds\|, IMFP, alcance (vs energia) | Peng / Kirkland / 8-Gaussians / Temari | — (oculto) |
| **Nêutrons** | fatores de estrutura nucleares | comprimentos de espalhamento e seções de choque (sem curva de energia) | comprimentos de espalhamento (sem dependência de *s*) | — (oculto) |

---

## Aba Reflexões {#reflections-tab}

Lista as reflexões do cristal com o **fator de estrutura** e a intensidade de difração de cada uma. Para raios X, o fator de estrutura inclui os termos de **dispersão anômala** $f'/f''$ na energia atual. Mesmo sem dispersão anômala, as diferenças de fase devidas às posições atômicas podem resultar em uma parte imaginária (`F_inv`) diferente de zero.

=== "X-ray"
    ![Reflexões — X-ray](../assets/cap-pt-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflexões — electron](../assets/cap-pt-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflexões — neutron](../assets/cap-pt-auto/FormBeamInteraction-neutron-reflections.png)

**Opções**

- **Intensidades de difração de pó (óptica Bragg-Brentano)** : calcula a intensidade relativa como intensidade de difração de pó (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, onde $m$ é a multiplicidade, $V$ o volume da célula e $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (fator de Lorentz–polarização) para raios X ou $L = 1/(\sin 2\theta\,\sin\theta)$ (apenas o fator de Lorentz) para elétrons e nêutrons. As reflexões que o feixe não consegue alcançar (d < λ/2, 2θ exibido como ∞) recebem intensidade 0. Ativá-lo também ativa e bloqueia as duas opções seguintes. Quando desativado, exibe $\lvert F\rvert^2$.
- **Ocultar planos equivalentes** (ativado por padrão) : agrupa planos cristalograficamente equivalentes em uma única entrada. A coluna **Mult.** só é exibida enquanto esta opção estiver ativada.
- **Ocultar planos proibidos** (ativado por padrão) : exclui os planos sistematicamente ausentes pelas regras de extinção.
- **Corte de dist. interplanar >** (padrão 1 Å) : exclui reflexões com um espaçamento d menor (a unidade de comprimento segue a seleção em **Unit**). O menor valor aceito é (a + b + c)/20 da célula atual.

| Coluna | Significado |
|------|------|
| **h, k, l** | índices de Miller |
| **Mult.** | multiplicidade (número de planos simetricamente equivalentes) |
| **d (Å)** | espaçamento interplanar |
| **q (2π/d)** | módulo do vetor de espalhamento |
| **2θ (°)** | ângulo de difração para o comprimento de onda selecionado |
| **F_real** | parte real do fator de estrutura |
| **F_inv** | Parte imaginária do fator de estrutura |
| **\|F\|** | amplitude do fator de estrutura ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | intensidade do fator de estrutura ($\lvert F\rvert^2$) |
| **Int. rel. (%)** | intensidade relativa, com a reflexão mais forte definida como 100 |
| **Condição** | Condições de reflexão que a reflexão não satisfaz (visível apenas com *Ocultar planos proibidos* desativada) |
| **i** | o índice de Miller–Bravais redundante $i=-(h+k)$ (exibido apenas quando **Opções ▸ Usar índice de Miller-Bravais (hkil)** da janela principal está ativado e o cristal é hexagonal, ou trigonal em eixos hexagonais) |

**Gráfico de picos de difração.** Abaixo da tabela, as mesmas reflexões são desenhadas como um padrão de traços, com os picos mais fortes rotulados pelo seu *hkl*.

- O eixo horizontal pode ser **2θ** (ângulo de espalhamento em graus), **d** (espaçamento dos planos reticulares) ou **Q** ($= 4\pi\sin\theta/\lambda$, módulo do vetor de espalhamento).
- **Log I** alterna o eixo de intensidade entre linear e logarítmico; a escala logarítmica revela os picos fracos.
- As caixas **Intervalo** definem o intervalo horizontal e de intensidade exibidos.

---

## Aba Atenuação & Transporte

Quão profundamente o feixe penetra no material e como ele perde energia. Para as definições e fórmulas, consulte o [Apêndice A2. Atenuação e transporte](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Atenuação & Transporte — X-ray](../assets/cap-pt-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Atenuação & Transporte — electron](../assets/cap-pt-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Atenuação & Transporte — neutron](../assets/cap-pt-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Os botões de opção escolhem a grandeza plotada em função da energia do fóton (1–60 keV). A linha vertical marca a energia atual; se ela estiver fora dessa faixa, o título do gráfico o indica, p. ex. *(0,5 keV atuais fora do intervalo)*.

- **µ/ρ** : o coeficiente de atenuação de **massa** (cm²/g), mostrado como o **total** junto com seus componentes **photo**, **Rayleigh** e **Compton**.
- **µ** : o coeficiente de atenuação **linear** $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). A intensidade transmitida segue $I = I_0\,e^{-\mu t}$.
- **T %** : a **transmissão** $T = e^{-\mu t}$ em porcentagem para a espessura da amostra **t** definida na caixa **Espessura t** (µm, padrão 100 µm); use isto para julgar uma espessura de amostra sensata.

A tabela escalar à esquerda lista, na energia atual: **µ/ρ (total)**, **µ (linear)**, **Comprimento de atenuação** ($1/\mu$), **HVL** (camada semirredutora, $\ln 2/\mu$), **Transmissão** na espessura *t*, **µ_en/ρ** (coeficiente de absorção de energia de massa), **δ** e **β** do índice de refração complexo ($n = 1-\delta+i\beta$), o ângulo **θc (crítico)** para reflexão externa total e a **SLD de raios X (Re)** (densidade de comprimento de espalhamento). A tabela inferior lista as energias das **bordas** de absorção **K** e **L3** e suas razões **Salto** para cada elemento.

### Electron

Os botões de opção escolhem a grandeza plotada em função da energia do feixe (1–50 keV; a visualização inicial mostra 0–20 keV). Uma energia fora dessa faixa é indicada no título do gráfico, p. ex. *(200 keV atuais fora do intervalo)*.

- **Todos (normalizado)** : sobrepõe a seção de choque elástica, o livre caminho médio elástico e o poder de freamento, cada um reescalonado ao seu próprio máximo.
- **σ elástica (nm²)** : seção de choque de espalhamento elástico — quão provável é que um único átomo espalhe o elétron elasticamente.
- **MFP elástico (nm)** : livre caminho médio elástico — a distância média entre eventos de espalhamento elástico.
- **|dE/ds| (keV/nm)** : módulo do poder de freamento — a energia perdida por nanômetro percorrido.
- **IMFP (nm)** : livre caminho médio inelástico — a distância média entre eventos de espalhamento inelástico.
- **Alcance CSDA (µm)** : o comprimento do trajeto até 0,2 keV na aproximação de desaceleração contínua.

A tabela escalar lista esses valores na energia atual, junto com o comprimento de onda **λ (elétron)**, a **E de plasma** e a energia média de excitação **J**, o **Z, A** médio e o **alcance** de Kanaya–Okayama (uma estimativa da profundidade de penetração). A tabela por elemento fornece a fração atômica e a seção de choque elástica σ de cada elemento. As seções de choque elásticas usam os dados **NIST Mott** (50 eV–36 keV) e recorrem ao **screened Rutherford** acima de 36 keV.

### Neutron

Para nêutrons, esta aba mostra apenas tabelas. A tabela escalar lista o comprimento de espalhamento coerente médio **b̄**, a **SLD coerente**, as seções de choque médias coerente / incoerente / de absorção / total (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), a seção de choque total macroscópica **Σ_total** e o comprimento de atenuação correspondente, **Compr. de atenuação (1/Σ)**. A seção de choque de absorção é avaliada com a lei 1/v no comprimento de onda atual. Um asterisco a assinala se a amostra contiver Cd, Sm, Eu ou Gd, pois a absorção ressonante pode comprometer essa aproximação. A tabela por elemento lista o comprimento de espalhamento coerente **b_coh (fm)**, a seção de choque coerente **σ_coh (barn)** e a fração atômica (**at%**).

---

## Aba Fatores de dispersão {#scattering-factors-tab}

O fator de espalhamento atômico de cada elemento constituinte, plotado em função de $s = \sin\theta/\lambda$ (Å⁻¹) em sua própria cor. Arraste a **linha vertical do cursor** para ler na tabela à esquerda os valores de todos os elementos naquela posição.

=== "X-ray"
    ![Fatores de dispersão — X-ray](../assets/cap-pt-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Fatores de dispersão — electron](../assets/cap-pt-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Fatores de dispersão — neutron](../assets/cap-pt-auto/FormBeamInteraction-neutron-scattering.png)

- **Raios X** oferece dois modos de **Modelo**: **f(s)**, o fator de espalhamento atômico de raios X convencional (em unidades de elétron), e **F(q)+S(q)**, o fator de forma **coerente** de Rayleigh $F(q)$ junto com a função de espalhamento **incoerente** de Compton $S(q)$ (do xraylib). Para **f(s)**, a fonte pode ser **Waasmaier–Kirfel** (padrão; átomos neutros Z = 1–98 e alguns íons) ou **Temari**. A tabela também lista a fonte de f(s) (coluna **modelo**) e os termos de dispersão anômala **f'(E)** e **f''(E)** na energia atual.
- **Elétrons** oferece quatro fontes: **Peng**, **Kirkland**, **8-Gaussians** e **Temari**. A tabela mostra $f_e(s)$ (nm) e qual **modelo** o produziu. Apenas **Peng** tem parâmetros para íons. Para as diferenças entre os modelos, consulte o [Apêndice A2. Fatores de espalhamento atômico](appendix/a2-beam-interaction/scattering-factor.md).
- Os comprimentos de espalhamento de **Nêutrons** não dependem de $s$, portanto nenhuma curva é desenhada; a tabela lista o comprimento de espalhamento coerente **b_coh** de cada elemento e suas seções de choque coerente / incoerente.
- **Temari** é uma tabela calculada por um cálculo de campo autoconsistente de Dirac completo (Temari dataset-factors v2.0.0, CC-BY-4.0). Cobre **apenas átomos neutros Z = 1–86**.
- Quando a fonte escolhida não tem dados para um elemento ou íon, a curva é omitida e a célula da tabela fica em branco.
- **Deslocamento (B)** multiplica cada fator pelo amortecimento térmico $e^{-B s^2}$ usando o parâmetro de deslocamento isotrópico de cada átomo.

---

## Aba Fluorescência {#fluorescence-tab}

A emissão de **fluorescência** característica da amostra (apenas para feixe de raios X).

![Fluorescência (X-ray)](../assets/cap-pt-auto/FormBeamInteraction-xray-fluorescence.png)

O gráfico **Linhas de emissão EDX (lista de referência; excitação não considerada)** mostra as linhas características (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) de cada elemento como traços verticais nas respectivas energias dos fótons, com altura proporcional à fração atômica × razão de ramificação radiativa × rendimento de fluorescência. Como o cálculo não leva em conta a seção de choque de excitação nem a eficiência do detector, a linha mais intensa do gráfico pode não ser a mais intensa no espectro medido.

A tabela inferior mostra, para cada linha, o elemento (**Elem**), o nome da linha (**Linha**), a energia (**E keV**), a intensidade relativa **I rel.** (a fração, em %, dessa linha entre as transições radiativas que preenchem uma vacância na camada correspondente) e o rendimento de fluorescência (**ω**). A tabela escalar mostra o rendimento de fluorescência da camada K (**ω_K**) de cada elemento, a **linha mais intensa (excit. ignorada)** e a **fonte** dos valores: *xraylib (E, I, ω)* quando todos vêm do xraylib, ou *internal (E only)* para as energias das linhas da tabela interna.

---

## Copiar para a área de transferência

Na aba **Reflexões**, clique em **Copiar**. Nas demais abas, clique com o botão direito na tabela e escolha **Copiar tabela**. A tabela é copiada como texto que você pode colar em uma planilha.

---

## Veja também

- [Banco de dados de cristais](1-crystal-database.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Apêndice A2. Interação do feixe (fundamentos de física do estado sólido)](appendix/a2-beam-interaction/index.md)
