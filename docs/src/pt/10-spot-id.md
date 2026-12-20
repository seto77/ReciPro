# Spot ID v1

**Spot ID v1** (o antigo **TEM ID**) busca eixos de zona candidatos a partir da geometria das reflexões de um a três padrões de difração, inserida numericamente. A detecção, o ajuste e a indexação de reflexões numa imagem são feitos no [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-pt-auto/FormSpotIDv1.png)

---

## Atalhos de teclado e mouse

O Spot ID v1 recebe a geometria das reflexões por **entrada numérica** (antigo *TEM ID*). Para carregar e ampliar imagens e detectar ou selecionar reflexões com o mouse, use o [Spot ID v2](11-spot-id-v2.md). F1 abre a ajuda tanto na janela de entrada quanto na de resultados. Nesta última, você também pode usar o clique duplo descrito abaixo.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual online |
| Clique duplo em uma linha da lista de resultados | Selecionar esse cristal e girá-lo até o eixo de zona correspondente |

→ Consulte **[21. Atalhos de teclado e mouse](21-shortcuts.md)** para uma visão geral de todas as janelas.

---

## Busca de eixo de zona a partir da geometria das reflexões (antigo TEM ID)

Quando você não tem uma imagem para carregar, ainda é possível buscar eixos de zona candidatos inserindo manualmente a geometria de um padrão de difração de elétrons de área selecionada (SAED). Insira as condições de observação do TEM e a geometria das reflexões e, em seguida, pressione **Encontrar eixo de zona** de uma foto (ou **Encontrar eixos de zona de dois padrões** / **de Três Padrões** para usar várias fotos juntas) para encontrar orientações de cristal candidatas.

### Condição do TEM {#tem-condition}

Insira **Tensão acel.** (kV, padrão 200) e **Comprimento da câmera** (mm, padrão 1000). O **Comprimento de onda** (nm) é calculado a partir da tensão e exibido somente para leitura.

### Foto 1, 2, 3 {#photo-1-2-3}

Insira a geometria das reflexões de difração.

- Para inserir a distância entre reflexões no detector, use a caixa **mm**.
- Insira o espaçamento interplanar *d* na caixa **Å**, ou o módulo do vetor da rede recíproca 1/*d* na caixa **nm⁻¹** (por exemplo, *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹).

Modo **Três lados** : Insira os comprimentos dos três lados de um triângulo que tem o direct spot como um dos vértices.

Modo **Dois lados e um ângulo** : Insira os comprimentos de dois lados (incluindo o direct spot) e o ângulo entre eles.

- Tolerâncias (as caixas **±**) : cada comprimento tem uma tolerância em % (0–50, padrão 5) e θ em graus (0–30, padrão 3). O valor não inserido (θ no modo de três lados, l3 no modo de dois lados) é calculado e exibido, e um esboço do padrão resultante é desenhado ao lado das entradas.
- **Condições do porta-amostra** : **Tilt 1** / **Tilt 2** (°) do porta-amostra goniométrico com que a foto foi obtida, cada um com uma tolerância (0–10°, padrão 3°). Os ângulos entre as configurações do porta-amostra das fotos são calculados e exibidos.
- **Foto 2** e **Foto 3** ativam a segunda e a terceira fotos. As caixas entre as fotos copiam o comprimento de l1 (ou l2) da foto anterior para a seguinte e bloqueiam o campo correspondente. A busca não exige que as reflexões tenham índices idênticos.
- **Encontrar eixo de zona** faz a busca em uma única foto. **Encontrar eixos de zona de dois padrões** e **Encontrar eixos de zona de três padrões** procuram combinações compatíveis com as fotos e os ângulos de inclinação do porta-amostras entre elas. A busca só usa a foto 3 se **Foto 3** estiver marcada e todos os valores tiverem sido preenchidos. Caso contrário, usa duas fotos. Na busca com uma foto (**Encontrar eixo de zona**), a tabela de resultados sempre mostra g1, d1, g2 e d2, além de g3 e d3 no modo de três lados ou θ no modo de dois lados e um ângulo. <!-- 261105Cl 監査: buttonSearchAll_Click (afd65e0)、FormSpotIDv1Results.SetDataSet (46d91db) --> A busca abrange todos os cristais selecionados na lista da janela principal (a seleção múltipla fica habilitada enquanto o Spot ID v1 está aberto). Com mais de 1000 candidatos, o programa não lista os resultados e pede que você restrinja os critérios de busca. Com 1 a 1000 candidatos, abre a janela de resultados. Se não houver candidatos, exibe uma mensagem. Clique duas vezes em uma linha para selecionar o cristal e girá-lo até a orientação indicada. O sinal de cada eixo de zona candidato segue a convenção dos livros didáticos, **g**₁ × **g**₂. É o inverso do usado nas versões anteriores a 2026-11, mas a orientação é a mesma. <!-- 261106Cl 作者の決定 B16 -->

---

## Veja também

- [Spot ID v2](11-spot-id-v2.md)
- [Simulador de difração](7-diffraction-simulator/index.md)
- [Janela principal](0-main-window.md)
- [Banco de dados de cristais](1-crystal-database.md)
- [Simulação EBSD](12-ebsd-simulation.md)
