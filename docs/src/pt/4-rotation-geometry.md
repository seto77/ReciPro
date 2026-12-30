# Geometria de rotação

A janela **Geometria de rotação** representa o estado de rotação de um cristal como uma matriz 3×3 e converte entre ângulos de Euler definidos para diferentes conjuntos de eixos de rotação.

![Geometria de rotação](../assets/cap-pt-auto/FormRotationMatrix.png)

O ReciPro usa três ângulos de Euler — **Ψ**, **Θ** e **Φ** — aplicados na ordem **Z–X–Z**, mas os eixos do seu goniômetro podem ser diferentes. Escolha os eixos de rotação de acordo com o goniômetro, e esta janela fornece os ângulos do goniômetro que correspondem à orientação do cristal no ReciPro.

---

## Atalhos de teclado e mouse

Os sistemas de coordenadas do ReciPro e experimental têm três visualizações 3D cada um (goniômetro, eixos e objetos). Elas usam a [navegação de visualização OpenGL](21-shortcuts.md) padrão do ReciPro.

| Atalho | Ação |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página do manual on-line |
| Arrastar com o botão esquerdo em uma visualização | Girar o ponto de vista (todas as seis visualizações giram juntas; a orientação do cristal não muda) |
| Roda do mouse, ou arrastar com o botão direito para cima/baixo | Zoom (as visualizações grandes do goniômetro) |
| <kbd>CTRL</kbd> + arrastar com o botão direito para cima/baixo | Alterar a distância da câmera (apenas no modo de perspectiva) |
| <kbd>CTRL</kbd> + clique duplo com o botão direito | Alternar entre projeção ortográfica e em perspectiva |

As pequenas visualizações *Axes* e *Objects* têm zoom e deslocamento desativados.

---

## Sistema de coordenadas do ReciPro (ZXZ)

A metade esquerda da janela ("sistema de coordenadas do ReciPro") mostra os ângulos de Euler da orientação atual (os mesmos da Janela principal) e a matriz de rotação. Ambos são **somente leitura**. Para alterar a orientação, gire o cristal na Janela principal, use **Colar do Excel** ou (com **Vincular** marcado) edite os ângulos dos eixos experimentais à direita; cada alteração é propagada para a Janela principal e para todos os simuladores vinculados.

### Φ, Θ, Ψ (ângulos de Euler Z–X–Z)

A orientação do cristal é parametrizada por três rotações. Descritas no referencial **solidário ao corpo (intrínseco)**, elas são aplicadas nesta ordem:

1. **Φ** — primeira rotação em torno do eixo **Z**.
2. **Θ** — rotação em torno do eixo **X** do referencial girado uma vez.
3. **Ψ** — segunda rotação em torno do eixo **Z** do referencial girado duas vezes.

A mesma rotação vista no referencial **fixo do laboratório** é a sequência inversa — Ψ em torno de $Z$, depois Θ em torno de $X$, depois Φ em torno de $Z$ — que é a descrição usada no [Apêndice A1.1](appendix/a1-coordinate-system/1-orientation.md). Ambas fornecem a mesma matriz $R$ abaixo.

### Rotation matrix

A matriz 3 × 3 produzida a partir dos valores atuais (Φ, Θ, Ψ).

A matriz segue uma única convenção em todos os lugares em que aparece no ReciPro:

$$
\mathbf{v}_{\mathrm{rot}} = R\,\mathbf{v}_{0}
$$

- \(R\) é a rotação **ativa** do cristal, expressa no referencial de laboratório fixo ao monitor (\(X\) para a direita, \(Y\) para cima, \(Z\) na direção do observador — ver o [Apêndice A1.1](appendix/a1-coordinate-system/1-orientation.md)).
- \(\mathbf{v}_{0}\) : coordenadas cartesianas (vetor coluna) de uma direção fixa ao cristal na **orientação inicial** (\(c \parallel Z\), \(b\) no plano \(YZ\)).
- \(\mathbf{v}_{\mathrm{rot}}\) : coordenadas da mesma direção após a rotação, ainda no referencial de laboratório.
- Em \(\Phi=\Theta=\Psi=0\), \(R\) é a matriz identidade. \(R\) é ortonormal com determinante +1, portanto a transformação inversa é simplesmente a transposta: \(R^{-1}=R^{\mathsf T}\).

Em termos dos ângulos de Euler, \(R = R_Z(\Phi)\,R_X(\Theta)\,R_Z(\Psi)\) (rotações destras em torno dos eixos fixos; \(\Psi\) age primeiro sobre o vetor):

$$
R=\begin{pmatrix}
\cos\Phi\cos\Psi-\cos\Theta\,\sin\Phi\sin\Psi & -\cos\Phi\sin\Psi-\cos\Theta\,\sin\Phi\cos\Psi & \sin\Theta\,\sin\Phi\\
\sin\Phi\cos\Psi+\cos\Theta\,\cos\Phi\sin\Psi & -\sin\Phi\sin\Psi+\cos\Theta\,\cos\Phi\cos\Psi & -\sin\Theta\,\cos\Phi\\
\sin\Theta\,\sin\Psi & \sin\Theta\,\cos\Psi & \cos\Theta
\end{pmatrix}
$$

Para aplicá-la a índices cristalográficos, converta-os primeiro em coordenadas cartesianas da orientação inicial: uma direção \([uvw]\) torna-se \(\mathbf{v}_0 = u\mathbf{a}+v\mathbf{b}+w\mathbf{c}\), e uma normal de plano \((hkl)\) torna-se \(\mathbf{v}_0 = h\mathbf{a}^{*}+k\mathbf{b}^{*}+l\mathbf{c}^{*}\) (eixos recíprocos).

A mesma matriz (\(R_{ij}\) = linha \(i\), coluna \(j\)) aparece em:

- **Copiar** / **Colar do Excel** nesta janela (3 × 3, separada por tabulações, linhas de cima para baixo);
- `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` na [API de macros](20-macro/1-built-in-functions.md) (nove elementos na ordem das linhas \(R_{11}, R_{12}, R_{13}, R_{21}, \ldots, R_{33}\)) e `Dir.GetEuler()` (retorna os três ângulos \([\phi, \theta, \psi]\) em radianos);
- as colunas **R11**–**R33** da lista de candidatos salva pelo [Spot ID v2](11-spot-id-v2.md).

### Janelas OpenGL

Três toros coloridos mostram a direção e o ângulo de rotação de cada eixo do goniômetro:

| Cor | Ângulo de Euler | Nível do goniômetro |
|--------|------------|-----------------|
| **Amarelo** | Φ | 1º eixo (mais externo) |
| **Azul claro** | Θ | 2º eixo (intermediário) |
| **Rosa** | Ψ | 3º eixo (mais interno) |

As setas **vermelha**, **verde** e **azul** representam os eixos X, Y, Z em coordenadas cartesianas do espaço real, e *não* os eixos cristalinos mostrados na Janela principal.

A esfera cinza no centro representa a amostra. As pequenas esferas vermelha / verde / azul (rotuladas **+a/−a**, **+b/−b**, **+c/−c**) marcam as direções dos eixos *a*, *b*, *c* normalizados do cristal após a rotação (esfera maior = extremidade +). Em Φ = Θ = Ψ = 0 elas mostram a orientação inicial do cristal (*c* ∥ +Z, *b* no plano YZ), de modo que *a* e *b* coincidem com +X e +Y apenas para células ortogonais.

### Botões

| Botão | Ação |
|--------|--------|
| Copiar | Copiar a matriz de rotação 3×3 como texto separado por tabulações, uma linha da matriz por linha de texto |
| Colar do Excel | Definir a matriz de rotação a partir da área de transferência (3×3, separada por tabulações). Pequenos desvios, como os arredondamentos de uma planilha (até 10⁻³), são corrigidos para a matriz de rotação mais próxima; outros valores que não formam uma matriz de rotação (linhas e colunas ortonormais, determinante +1) são rejeitados com uma mensagem |
| Vista ao longo do feixe | Igualar à projeção da Janela principal (eixo Z perpendicular à tela) |
| Vista isométrica | Mudar para projeção isométrica |

---

## Sistema de coordenadas experimental

Na metade direita, escolha os eixos de rotação do goniômetro e leia ou defina o ângulo de cada eixo.

### 1º, 2º, 3º eixos

Selecione o eixo de rotação de cada nível do goniômetro (1º = mais externo, 2º = intermediário, 3º = mais interno) entre **X**, **Y** ou **Z** (apenas os sentidos positivos do referencial de laboratório). O 2º eixo não pode ser igual ao 1º, nem o 3º igual ao 2º. O padrão é **X – Z – Y**.

O ângulo de cada eixo é exibido na caixa colorida correspondente (amarela, azul claro, rosa) e pode ser inserido diretamente (em graus; valores fora de −180…180° são reduzidos a esse intervalo). Como no sistema de coordenadas do ReciPro, as rotações são compostas com o 1º eixo como o mais externo:

$$
R_{\mathrm{exp}} = R_{\mathbf{e}_1}(\omega_1)\,R_{\mathbf{e}_2}(\omega_2)\,R_{\mathbf{e}_3}(\omega_3)
$$

(rotações destras em torno dos eixos fixos do laboratório $\mathbf{e}_i$).

| Controle | Ação |
|---------|--------|
| **2.º eixo** / **3.º eixo** | Ativar ou desativar esse nível (um goniômetro com apenas um ou dois eixos). Desativar define o ângulo correspondente como 0. Desativar o 2º eixo também desativa o 3º. |
| **Fixar** | Manter esse ângulo no valor atual enquanto **Vincular** decompõe uma nova orientação em ângulos do goniômetro (veja abaixo). |
| **Redef. ângulos** | Definir os três ângulos experimentais como 0. |

---

## Vincular {#link}

Quando **Vincular** está marcado, a orientação do cristal (sistema de coordenadas do ReciPro) e os ângulos do goniômetro (sistema de coordenadas experimental) ficam acoplados. O desvio $R_{\mathrm{base}} = R_{\mathrm{exp}}^{-1} R$ entre os dois sistemas nesse momento é armazenado e, a partir daí, $R = R_{\mathrm{exp}}\,R_{\mathrm{base}}$. Enquanto estiverem vinculados:

- editar um ângulo experimental gira o cristal em todas as janelas;
- uma rotação incremental (botões de seta, CTRL+SHIFT+setas ou arrasto na Janela principal ou em outras janelas) é convertida nos ângulos do goniômetro ativados e não marcados com **Fixar**, e o cristal é colocado na **orientação mais próxima que o goniômetro consegue alcançar** — assim, com eixos fixados ou desativados, o cristal não segue exatamente o mouse;
- com um eixo de zona ou uma normal de plano marcados com **Fixar** na Janela principal, a rotação incremental é feita em torno dessa direção antes de ser convertida;
- definir uma orientação absoluta aplica-a exatamente e **desmarca Vincular** (a barra de status da Janela principal o informa). Essas operações são: digitar nas caixas **Ângulos de Euler** da Janela principal, **Redefinir rotação**, **Ver ao longo** ▸ **Eixo** / **Plano**, **Colar do Excel** nesta janela, selecionar um cristal com outra orientação, aplicar um resultado de indexação de outra janela e definir a orientação a partir de uma macro. Os ângulos do goniômetro, as configurações de **Fixar** e os eixos ativados são mantidos. Marque **Vincular** novamente para vincular na nova orientação.

Se o cristal for girado enquanto esta janela estiver fechada com **Vincular** marcado, reabrir a janela também refaz a base do vínculo na orientação atual.

### Exemplo de fluxo de trabalho

1. No laboratório, ajuste um goniômetro de modo que o eixo *a* de um cristal fique alinhado com a direção de incidência dos raios X e o eixo *b* fique horizontal.
2. Insira os ângulos do goniômetro de laboratório no sistema de coordenadas experimental.
3. Na Janela principal, gire o cristal de modo que o eixo *a* aponte para a normal da tela e o eixo *b* fique horizontal.
4. Marque **Vincular**. Quando você girar o cristal na janela principal, os ângulos necessários do goniômetro aparecerão automaticamente.

---

## Veja também

- [Janela principal](0-main-window.md)
- [Estereonete](6-stereonet.md)
- [Sistema de coordenadas básico e orientação do cristal](appendix/a1-coordinate-system/1-orientation.md)
- [Atalhos de teclado e mouse](21-shortcuts.md)
