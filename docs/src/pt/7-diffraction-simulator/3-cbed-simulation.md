# Simulação CBED

A **simulação CBED (Convergent-Beam Electron Diffraction)** calcula e exibe padrões de difração com feixe convergente usando o método de ondas de Bloch (Bethe). Os padrões CBED mostram discos de difração em vez de pontos e contêm informações ricas sobre a simetria, a espessura e a estrutura do cristal.

> Esta janela de configurações se abre quando você seleciona **Óptica = Convergência (elétrons)** no [Simulador de difração](index.md). Fechá-la com o botão × volta a **Óptica** para **Feixe paralelo**. Os discos calculados podem ser salvos ou copiados com **Arquivo > Salvar discos CBED** / **Copiar discos CBED** da janela principal.

Condições de GUI: Fonte de ondas = Elétrons · Óptica = Convergência (elétrons) · Cálculo de intensidade = Teoria dinâmica (automático)

![Simulação CBED](../../assets/cap-pt-auto/FormDiffractionSimulatorCBED.png)

---

## Parâmetros de entrada

![Parâmetros de entrada](../../assets/cap-pt-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Enquanto esta janela estiver aberta, os painéis **Configurações de ondas de Bloch** e **Aparência** da janela principal ficam desativados; o número de ondas e as espessuras são obtidos daqui.

| Parâmetro | Descrição | Padrão / Típico |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: padrão convencional em que cada disco corresponde a uma reflexão, com o disco transmitido (000) no centro. **LACBED** (Large-Angle CBED): LACBED de campo claro, que mostra apenas o disco transmitido (000). Os discos vizinhos não são somados, de modo que se pode usar um semiângulo maior que os ângulos de Bragg (o modo em si não altera o semiângulo). Útil para observar as linhas de zona de Laue de ordem superior (HOLZ) e a simetria | CBED |
| **Semiâng. conv. α** (mrad) | Semiângulo do cone do feixe convergente (0–2000 mrad). Determina o tamanho de cada disco de difração (seu diâmetro angular é $2\alpha$; seu diâmetro no espaço recíproco é $2\sin\alpha/\lambda$) | padrão 6 mrad; tipicamente 5–30 mrad |
| **Resolução do disco** (mrad/px) | Passo angular dentro de cada disco. O disco é amostrado em uma grade $N\times N$ com $N = \lceil 2\alpha / \text{resolution} \rceil$ ($N \ge 2$), e cada ponto dentro do círculo (direção do feixe incidente) exige um cálculo de ondas de Bloch. O número desses pontos é mostrado em **Total de pixels**. Com metade do passo, o cálculo demora cerca de quatro vezes mais | padrão 0,1 mrad/px |
| **Ondas difratadas** | Número solicitado de feixes a incluir no cálculo de ondas de Bloch em cada direção do feixe incidente (1–2048). Aumentar o número de feixes pode melhorar a precisão, mas o custo do problema de autovalores cresce com $O(N^3)$ | padrão 64; tipicamente 100–500 |
| **Correção de feixes fracos** | Inclui o efeito dos feixes difratados fracos que o cálculo convencional descarta e das reflexões HOLZ até 60 nm⁻¹ (para pesquisa). **Ondas difratadas** passa a ser o número base de feixes (padrão 300). Para Si a 100 e 200 kV, o maior erro das intensidades dos discos (intensidade incidente = 1) caiu de 0,05–0,15 com 64 feixes convencionais para cerca de 0,0003, com tempo de 4,5 a cerca de 40 vezes maior. Com absorção não local ou memória insuficiente, o cálculo convencional é usado e isso é indicado na barra de status | desativado |
| **Espessura de / até / com passo de** | Valores inicial, final e de passo da espessura da amostra (nm, cada um 1–1000). Várias espessuras são calculadas em conjunto | padrão de 20 a 200 nm, passo 20 nm |
| **Solucionador** | Mecanismo de cálculo: **Auto**, **Eigenproblem** (diagonalização) ou **Matrix exponential**. **Auto** usa o método da exponencial de matriz quando a biblioteca nativa está disponível; caso contrário, usa o problema de autovalores. Também passa ao problema de autovalores quando as espessuras não são igualmente espaçadas. **Eigenproblem** e **Matrix exponential** ficam ocultas quando a biblioteca nativa não está disponível | Auto |
| **Threads** | Número de threads paralelas (1–128). Desativado para **Auto**; selecionar um solucionador define-o como o número de processadores lógicos | — |
| **Desenhar círculos-guia** | Quando marcado, desenha círculos amarelos indicando o limite de cada disco de difração no padrão principal (no LACBED, um círculo para 000 e cruzes para os demais reflexos) | ativado |

---

## Simular e Parar

- **Simular** : inicia a simulação CBED com os parâmetros de entrada atuais.
- **Parar** : cancela o cálculo em execução. O resultado do último cálculo concluído continua exibido (também quando um cálculo falha).

---

## Parâmetros de saída

![Parâmetros de saída](../../assets/cap-pt-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Assim que o cálculo é concluído, os parâmetros de saída ficam disponíveis. Todos eles alteram apenas a exibição, sem recalcular.

| Parâmetro | Descrição |
|-----------|-------------|
| **Espessura** | Seleciona com o controle deslizante a espessura exibida, entre as espessuras do último cálculo concluído. Alterar os campos de espessura da entrada não tem efeito até recalcular |
| **Ajustar brilho** | **para todos os discos**: uma única escala de brilho, normalizada pelo máximo sobre todos os discos. **para discos individuais**: cada disco é normalizado pelo seu próprio máximo (γ é redefinido para 0 e desativado) |
| **Brilho (Max / Min)** | Limites superior e inferior da intensidade exibida, como frações do máximo (a posição do controle deslizante é aplicada à 4ª potência). Ajuste quando você quiser enfatizar características fracas |
| **Gama (realçar discos externos)** | Multiplica cada pixel por $\exp(\gamma\,r)$, em que $r$ é sua distância ao centro do padrão, para tornar os discos externos escuros de grande ângulo mais fáceis de ver em relação ao disco transmitido central. Ativo apenas com **para todos os discos** |
| **Gradiente** | Seleciona a gradação de intensidade entre **Positive** / **Negative** (preto-branco invertido) |
| **Cor** | Mapa de cores usado para a exibição: **Gray**, **Cold-warm**, **Spectrum** ou **Fire** |

---

## Fundamento físico

No CBED, o feixe convergente é tratado como muitas ondas planas com direções diferentes. Para cada direção, as intensidades difratadas são calculadas pelo método de ondas de Bloch e colocadas na posição correspondente dos discos. As linhas HOLZ (zona de Laue de ordem superior) aparecem como linhas finas escuras/claras dentro dos discos. Quando o feixe incide ao longo de um eixo de zona, essas linhas são sensíveis à periodicidade do cristal na direção do feixe incidente e são úteis para a análise estrutural tridimensional.

Onde os discos se sobrepõem, suas intensidades são somadas de forma incoerente; a interferência entre eles não é calculada.

Para os detalhes teóricos, consulte [Cálculo CBED](../appendix/a3-bloch-wave/cbed.md).

---

## Veja também

- [Simulador de difração (visão geral)](index.md)
- [Simulação SAED](1-saed-simulation.md)
- [Simulação PED](2-ped-simulation.md)
- [Cálculo CBED](../appendix/a3-bloch-wave/cbed.md)
