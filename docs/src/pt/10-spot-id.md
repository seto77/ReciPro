# Spot ID v1

**Spot ID v1** (o antigo **TEM ID**) busca eixos de zona candidatos a partir das distâncias e dos ângulos entre reflexões de um a três padrões de difração, inseridos como números. A detecção, o ajuste e a indexação de reflexões numa imagem são feitos no [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-pt-auto/FormSpotIDv1.png)

---

## Atalhos de teclado e mouse

<kbd>F1</kbd> abre esta página. Clique duas vezes em uma linha da lista de resultados para selecionar esse cristal e girá-lo até o eixo de zona correspondente.

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Busca de eixo de zona a partir da geometria das reflexões (antigo TEM ID)

Insira as condições de observação do TEM e a geometria das reflexões e, em seguida, pressione **Encontrar eixo de zona** de uma foto, ou **Encontrar eixos de zona de dois padrões** / **Encontrar eixos de zona de três padrões** para usar várias fotos juntas.

### Condição do TEM {#tem-condition}

Insira **Tensão acel.** (kV, padrão 200) e **Comprimento da câmera** (mm, padrão 1000). O **Comprimento de onda** (nm) é calculado a partir da tensão e exibido somente para leitura.

### Foto 1, 2, 3 {#photo-1-2-3}

Especifique o triângulo formado pelo spot direto (000) e duas reflexões de difração de uma das duas maneiras a seguir.

- Modo **Três lados** : insira os comprimentos dos três lados. O ângulo θ é calculado.
- Modo **Dois lados e um ângulo** : insira as distâncias do spot direto às duas reflexões de difração e o ângulo entre elas. O terceiro lado, l3, é calculado.

Insira um comprimento na caixa **mm** (distância entre reflexões no detector), na caixa **Å** (espaçamento interplanar *d*) ou na caixa **nm⁻¹** (módulo do vetor da rede recíproca 1/*d*), por exemplo, *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹.

- Tolerâncias (as caixas **±**) : % para cada comprimento (0–50, padrão 5) e graus para θ (0–30, padrão 3).
- **Condições do porta-amostra** : **Tilt 1** / **Tilt 2** (°) do porta-amostra goniométrico com que a foto foi obtida, cada um com uma tolerância (0–10°, padrão 3°). Os ângulos entre as configurações do porta-amostra das fotos são calculados e exibidos.
- **Foto 2** e **Foto 3** ativam a segunda e a terceira fotos. As caixas entre as fotos copiam o comprimento de l1 (ou l2) da foto anterior para a seguinte e bloqueiam o campo correspondente. A busca não exige que as duas reflexões tenham índices idênticos.
- **Encontrar eixo de zona** usa os valores de uma única foto; **Encontrar eixos de zona de dois padrões** / **Encontrar eixos de zona de três padrões** procuram combinações compatíveis com as fotos e os ângulos de inclinação do porta-amostras entre elas. A foto 3 só é usada se **Foto 3** estiver marcada e todos os seus valores tiverem sido preenchidos.
- A busca abrange todos os cristais selecionados na lista da janela principal (a seleção múltipla fica habilitada enquanto o Spot ID v1 está aberto). Com mais de 1000 candidatos, o programa não lista os resultados e pede que você restrinja as condições.
- O sinal de cada eixo de zona segue **g**₁ × **g**₂.

---

## Veja também

- [Spot ID v2](11-spot-id-v2.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Janela principal](0-main-window.md)
- [Banco de dados de cristais](1-crystal-database.md)
- [Simulação EBSD](12-ebsd-simulation.md)
