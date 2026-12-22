# Funções integradas

Referência completa das classes e funções disponíveis nas macros do ReciPro.

---

## Classe File

| Função | Descrição |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Exibir diálogo de seleção de pasta, retornar o caminho selecionado; informe `filename` para obter, em vez disso, a pasta que o contém |
| `File.GetFileName()` | Exibir diálogo de seleção de arquivo, retornar o caminho selecionado |
| `File.GetFileNames()` | Exibir diálogo de seleção de múltiplos arquivos, retornar a lista de caminhos |
| `File.ReadCrystalList(filename)` | Carregar um arquivo de lista de cristais (*.xml); omita `filename` para abrir um diálogo |
| `File.ReadCrystal(filename)` | Carregar um arquivo de cristal CIF/AMC; omita `filename` para abrir um diálogo. Se o arquivo indicado não puder ser lido, a macro para com um erro e o cristal atual não muda |
| `File.ExportAsCIF(filename)` | Exportar o cristal atual como CIF; omita `filename` para abrir um diálogo |
| `File.ReadText(filename)` | Ler um arquivo de texto como UTF-8 e devolvê-lo como string; omita `filename` para abrir um diálogo. Combina com `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Salvar dados de texto em um arquivo; grava `textData` em UTF-8 e, se `filename` for omitido, abre um diálogo de salvamento |

---

## Classe Crystal

Lê o cristal selecionado e, por meio de um rascunho pendente, cria e edita cristais.

### Leitura

| Propriedade / Função | Descrição |
|---|---|
| `Crystal.Name` | Nome do cristal |
| `Crystal.ChemicalFormula` | Fórmula química |
| `Crystal.Density` | Densidade (g/cm³) |
| `Crystal.GetCellInAng()` | Constantes de célula como `[a, b, c, alpha, beta, gamma]` (Å, graus) |
| `Crystal.SpaceGroupName` | Símbolo Hermann–Mauguin do grupo espacial, com o sufixo de configuração (`:2`, `:H`, …) quando aplicável |
| `Crystal.SpaceGroupNumber` | Número do grupo espacial das International Tables (1–230) |
| `Crystal.HasPending` | Se há um rascunho aberto |
| `Crystal.GetDSpacingInAng(h, k, l)` | Distância interplanar de (hkl) em Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Ângulo entre as normais de dois planos (graus; 180 = antiparalelas) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Ângulo entre duas direções (graus) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Ângulo entre a normal de um plano e uma direção (graus; 90 = a direção está no plano) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Eixo de zona `[u, v, w]` de dois planos (menores inteiros; `[0, 0, 0]` se paralelos) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Plano `[h, k, l]` que contém duas direções |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Planos / direções equivalentes na classe de Laue; o número é a multiplicidade |
| `Crystal.GetExtinctionRule(h, k, l)` | A regra de extinção que proíbe (hkl), ou `''` se permitida |
| `Crystal.GetStructureFactor(h, k, l, source)` | Fator de estrutura cinemático `[amplitude, fase (graus)]` com os parâmetros de deslocamento; `source` = `'electron'` (Å, padrão) ou `'xray'` (elétrons) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexa um padrão de pontos medido: a partir das distâncias interplanares (Å) de dois pontos e do ângulo (graus) entre eles, com o feixe direto como vértice, devolve os eixos de zona candidatos, o melhor primeiro, como linhas `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valores calculados). Cada candidato tem todos os erros dentro das tolerâncias; `score` os ordena. Padrão: 2 %, 2°, 10 resultados; `d3` (a distância entre os pontos como distância interplanar) é uma verificação opcional; pontos proibidos são excluídos salvo com `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picos de difração de pó do cristal atual, uma linha por reflexão: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d em Å, 2θ em graus, intensidades relativas com o pico mais forte = 100), em ordem de d decrescente; reflexões com o mesmo d compartilham o número do pico. `radiation` é `'xray'` (padrão), `'neutron'` ou `'electron'`; `wavelengthInAng` 0 significa Cu Kα1 para raios X e 200 kV para elétrons (obrigatório para nêutrons); o intervalo é 2θ ≤ `twoThetaMaxDeg` (padrão 120°) e d ≥ `dMinInAng` (padrão 0,8 Å para elétrons). Intensidades cinemáticas com o fator de Lorentz-polarização para raios X; reflexões proibidas pelo grupo espacial são omitidas |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trajetórias de elétrons por Monte Carlo (o modelo da janela de trajetórias de elétrons) numa amostra plana e espessa com a composição e a densidade do cristal atual, a `voltageKv` (5 a 30 kV, padrão 20), inclinação `tiltDeg` (0 a 80°, padrão 0) e `electrons` elétrons (100 a 20000, padrão 5000). Devolve `[profundidade de penetração p50, p90, p95, profundidade de perda p50, p90, p95, raio de perda p50, p90, p95, coeficiente de retroespalhamento, seu intervalo de 95 % inferior, superior, energia média dos retroespalhados (keV), alcance de Kanaya–Okayama]`, comprimentos em nm. A profundidade de penetração é o ponto mais profundo de cada elétron; o p90 da perda é a profundidade (ou distância ao ponto de entrada) dentro da qual está 90 % da energia depositada. Amostragem aleatória: os valores variam ligeiramente. O mesmo cálculo da ferramenta MCP `electron_trajectory` |

### Criação e edição (rascunho → Commit)

Um cristal é construído em um **rascunho pendente**: inicie-o, preencha-o com os setters, e `Commit()` valida tudo, constrói o cristal e o aplica como cristal atual em um único passo (a GUI e todos os simuladores abertos se atualizam, como ao carregar um arquivo CIF). Um `Commit()` que falha relata todos os erros de validação juntos, não muda nada e mantém o rascunho, que pode então ser corrigido e recommitado.

| Função | Descrição |
|---|---|
| `Crystal.BeginCreate(name)` | Iniciar um rascunho para um cristal novo |
| `Crystal.BeginEdit()` | Iniciar um rascunho a partir do cristal atual (célula, grupo espacial, átomos e orientação são mantidos) |
| `Crystal.LoadCifText(cifText)` | Iniciar um rascunho a partir de texto CIF (o conteúdo de um arquivo .cif, não um caminho) |
| `Crystal.SetName(name)` | Renomear o rascunho |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de célula em **Å e graus**. Cada chamada substitui a célula inteira; argumentos omitidos são derivados das restrições do grupo espacial (para um cristal cúbico basta `a`), e valores explícitos que as contradizem geram erro |
| `Crystal.SetSpaceGroup(symbol)` | Grupo espacial por símbolo (HM curto/completo ou Hall; espaços e `_` são ignorados). Acrescente a configuração (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quando o grupo tiver várias — símbolos ambíguos geram um erro listando os candidatos |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Grupo espacial por número IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) escolhe entre várias configurações |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Adicionar um átomo da unidade assimétrica: símbolo do elemento, coordenadas fracionárias, ocupação (0 < occ ≤ 1, padrão 1) e B isotrópico em Å² (padrão 0). Posições equivalentes, letras de Wyckoff e multiplicidades são derivadas automaticamente |
| `Crystal.ClearAtoms()` | Remover todos os átomos do rascunho |
| `Crystal.Commit()` | Validar, construir e aplicar o rascunho |
| `Crystal.Cancel()` | Descartar o rascunho |

```python
ReciPro.Crystal.BeginCreate('NaCl')
ReciPro.Crystal.SetSpaceGroup('Fm-3m')
ReciPro.Crystal.SetCellInAng(5.6402)
ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
ReciPro.Crystal.Commit()

base = ReciPro.Crystal.GetCellInAng()
for k in range(-2, 3):
    ReciPro.Crystal.BeginEdit()
    ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
    ReciPro.Crystal.Commit()
```

Após um `Commit()` bem-sucedido, o próximo `BeginEdit()` parte do cristal **atualizado**: as mudanças se acumulam — para varreduras em valores absolutos, leia os valores base antes do laço, como acima. Para registrar o cristal na lista de cristais, chame `CrystalList.Add()`.

---

## Classe CrystalList

| Função / Propriedade | Descrição |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obter/definir o índice do cristal selecionado |
| `CrystalList.SelectByName(name)` | Seleciona apenas a primeira correspondência exata, diferenciando maiúsculas de minúsculas, e retorna True. Se o nome estiver em branco ou não for encontrado, retorna False sem alterar a seleção. |
| `CrystalList.Count` | Número de cristais presentes na lista |
| `CrystalList.Add()` | Anexar o cristal atual à lista |
| `CrystalList.Replace()` | Substituir o cristal selecionado |
| `CrystalList.Delete()` | Excluir o cristal selecionado |
| `CrystalList.ClearAll()` | Limpar todos os cristais |
| `CrystalList.MoveUp()` | Mover o cristal selecionado para cima |
| `CrystalList.MoveDown()` | Mover o cristal selecionado para baixo |

---

## Classe Dir

| Função | Descrição |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` | Definir a orientação por ângulos de Euler (radianos) |
| `Dir.EulerInDegree(phi, theta, psi)` | Definir a orientação por ângulos de Euler (graus) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias para `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Girar em torno de um eixo arbitrário (radianos) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Girar em torno de um eixo arbitrário (graus) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Girar em torno do eixo de zona [uvw] (radianos) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Girar em torno do eixo de zona [uvw] (graus) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Girar em torno da normal ao plano (hkl) (radianos) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Girar em torno da normal ao plano (hkl) (graus) |
| `Dir.ProjectAlongPlane(h, k, l)` | Definir a normal ao plano perpendicular à tela |
| `Dir.ProjectAlongAxis(u, v, w)` | Definir o eixo de zona perpendicular à tela |
| `Dir.GetEuler()` | Obter a orientação atual como ângulos de Euler Z-X-Z `[phi, theta, psi]` (radianos) |
| `Dir.GetEulerInDeg()` | Obter a orientação atual como ângulos de Euler Z-X-Z `[phi, theta, psi]` (graus) |
| `Dir.GetRotationMatrix()` | Obter a matriz de rotação atual como um array de nove elementos `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — a mesma convenção de `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Definir a orientação a partir de nove elementos da matriz de rotação (validados e reortonormalizados antes da aplicação) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Guia do suporte de dupla inclinação: tomando a orientação atual como a das inclinações `tiltX`, `tiltY` (graus), devolve o Tilt X e o Tilt Y que levam o eixo de zona [uvw] (e, com `includeEquivalent`, seus eixos equivalentes, inversão incluída) ao longo do feixe, como linhas `[u, v, w, tiltX, tiltY, angle, reachable]` (ângulos em graus, `reachable` 1 ou 0), primeiro os alcançáveis e os mais próximos. Os ajustes são os da janela Simulação do suporte TEM: `tiltXDirection` é a direção da tela para a qual uma Inclinação X positiva move o feixe sobre o cristal (padrão −29°; o eixo de rotação fica a 90° dela), `tiltYPlus` a polaridade de Tilt Y, e os limites são ±30° por padrão (um valor de referência) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Os eixos de zona com índices até `maxIndex` (1–6) alcançáveis dentro dos limites de inclinação, o mais próximo primeiro, nas mesmas linhas de `HolderTilts` (padrão 20 resultados) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posição do polo do plano (i1 i2 i3) (`isPlane` True, padrão) ou da direção [i1 i2 i3] do cristal atual numa projeção estereográfica centrada na direção [`centerU` `centerV` `centerW`] (padrão [001]), como `[x, y, ângulo a partir do centro, azimute, superior]`. x e y estão no círculo unitário da projeção (direita e cima positivos), ângulos em graus, azimute anti-horário a partir da direita (NaN no centro), superior 1 (lado do observador) ou 0 (lado oposto, na posição espelhada). Wulff (conforme) por padrão, Schmidt (equiárea) quando `schmidt` é True. Para cima é o eixo c projetado na figura (o eixo b quando o centro está ao longo de c), independente da orientação da janela principal. O mesmo cálculo da ferramenta MCP `stereonet` |

Os ângulos de Euler não são únicos nas posições de bloqueio do cardan (θ = 0 ou 180°): `GetEuler()` após `Euler()` reproduz a mesma orientação, mas não necessariamente os mesmos números. Para salvar e restaurar a orientação com exatidão, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. A convenção completa está descrita em [4. Geometria de rotação](../4-rotation-geometry.md).

---

## Classe DifSim

### Controle da janela

`DifSim.Open()` / `DifSim.Close()`

### Fonte de onda

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Propriedades

| Propriedade | Tipo | Descrição |
|----------|------|-------------|
| `Energy` | double | Energia (keV para raios X e elétrons, meV para nêutrons) |
| `Wavelength` | double | Comprimento de onda (nm) |
| `Thickness` | double | Espessura da amostra (nm) |
| `NumberOfDiffractedWaves` | int | Número de ondas de Bloch |
| `CameraLength2` | double | Comprimento de câmera (mm) |
| `ExcitationError` | double | Raio do spot (nm⁻¹): no modo cinemático/de erro de excitação, `SpotInfo()` exporta as reflexões com \|Sg\| dentro deste valor |
| `SkipRendering` | bool | Efetivo apenas no modo dinâmico (`Calc_Dynamical()`): o cálculo por ondas de Bloch continua sendo executado (portanto `SpotInfo()` é válido), mas nenhum spot é desenhado — as imagens salvas nesse período não contêm spots. Sem efeito no modo cinemático/de erro de excitação |

### Modo de feixe

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Modo de cálculo

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Configurações de imagem

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `ImageResolutionInMM` | Resolução (mm/pixel) |
| `ImageResolutionInNMinv` | Resolução (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | Tamanho da imagem (pixels) |
| `ImageSize(w, h)` | Definir o tamanho da imagem |

### Detector

| Propriedade | Descrição |
|----------|-------------|
| `Tau` / `TauInDeg` | Ângulo de inclinação do detector τ (rad / graus) |
| `Phi` / `PhiInDeg` | Eixo de rotação do detector φ (rad / graus) |
| `Foot(x, y)` | Posição (mm) do pé da perpendicular da amostra ao detector, medida a partir do centro da imagem; o próprio centro da imagem fica nas coordenadas do detector (−x, −y). `Foot(0, 0)` coloca o pé no centro da imagem |

### Inclinação do porta-amostras e CBED

| Função | Descrição |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Define as inclinações absolutas X e Y em graus e retorna o par aplicado. A direção e a polaridade seguem Dir.HolderTilts. Com `linkOnly=True`, associa a orientação atual às leituras sem girar o cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Mesma operação com todos os ângulos em radianos. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Define o semiângulo de convergência e o passo (mrad), a espessura inicial (nm) e o número de feixes. Sem endNm, usa uma única espessura. Para uma série, stepNm deve dividir o intervalo exatamente. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Abre a janela de difração de elétrons e aguarda o cálculo CBED. Retorna o número de espessuras e mostra a primeira. |
| `SelectCBEDThickness(index)` | Mostra a espessura no índice indicado (a partir de 0) e retorna o valor em nm. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixels no diâmetro do disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Saída

| Função | Descrição |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. Salva o padrão com as sobreposições e cores exibidas. Sem nome de arquivo, abre uma caixa de diálogo. |
| `SaveAsEmf(filename)` | EMF. Salva o padrão com as sobreposições e cores exibidas. Se o nome do arquivo terminar em `.svg` ou `.pdf`, salva em SVG ou PDF. Sem nome de arquivo, abre uma caixa de diálogo. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Salvar o padrão atual como PNG; omita `filename` para abrir um diálogo |
| `SpotInfo()` | Obter os dados dos pontos como string CSV. Em SAED dinâmica, φ é a amplitude complexa na superfície de saída. Em PED, `φ_re` é a raiz quadrada da intensidade média sobre as orientações e `φ_im` é zero. |

Este exemplo salva uma imagem TIFF do cristal atual para cada espessura de 10, 20 e 30 nm.

```python
d = ReciPro.DifSim
d.Source_Electron()
d.Energy = 200
d.SetCBED(2, 0.5, 10, 64, 30, 10)
for i in range(d.SimulateCBED()):
    nm = d.SelectCBEDThickness(i)
    d.SaveAsTif("cbed_%g_nm.tif" % nm)
```

---

## Classe SpotID

Comanda o [Spot ID v2](../11-spot-id-v2.md) a partir de uma macro: carregar uma imagem ou uma lista de pontos, detectar os pontos, procurar orientações e ler os candidatos de volta, sem tocar na janela. `FindSpots()` e `Identify()` só retornam depois que o trabalho termina, portanto podem ser encadeados diretamente.

### Controle da janela

`SpotID.Open()` / `SpotID.Close()`

### Fonte de onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Fluxo de trabalho

| Função | Descrição |
|--------|-----------|
| `SpotID.LoadFile(filename)` | Carregar um arquivo como **File > Load** faz: `.csv` é lido como lista de pontos (uma imagem precisa ter sido carregada antes) e qualquer outra extensão como imagem de padrão de difração (dm3, dm4, mrc, ipa, tif e outros formatos suportados). Omita `filename` para abrir um diálogo de arquivo |
| `SpotID.FindSpots()` | Detectar os pontos da imagem carregada e ajustá-los, como faz o botão **Detectar & ajustar spots** <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Procurar orientações que expliquem os pontos detectados, como faz o botão **Identificar spots**, e retornar o número de candidatos. Os cristais testados são os selecionados na lista de cristais da janela principal. Retorna 0 sem buscar quando nenhuma imagem está carregada, há menos de dois pontos registrados ou nenhum cristal está selecionado |
| `SpotID.CandidateList()` | Retornar a lista de orientações candidatas como texto CSV |
| `SpotID.SpotList()` | Retornar os pontos observados como texto CSV, com as mesmas colunas do botão **Salvar** de **Informação do spot**. Combinado com `File.SaveText()`, gera um arquivo que `LoadFile()` consegue reler |

`CandidateList()` fornece, para cada candidato: nome do cristal, os ângulos de Euler Z-X-Z (graus), os nove elementos R11–R33 da matriz de rotação (do referencial do cristal para o do laboratório, aplicada a vetores coluna), o resíduo quadrático médio (nm⁻²) e a atribuição dos pontos observados a índices *hkl*. Os candidatos vêm ordenados pelo número de pontos atribuídos (decrescente) e depois pelo resíduo (crescente). Os números são escritos na cultura invariante, então o separador decimal é sempre um ponto.

### Propriedades

| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `Energy` | double | Energia do feixe (keV para raios X e elétrons, meV para nêutrons) |
| `CameraLength` | double | Comprimento de câmera (mm) |
| `PixelSizeInMM` | double | Tamanho do pixel (mm). Escrevê-lo muda a unidade do tamanho do pixel para mm; lê-lo retorna o valor convertido em mm sem mudar a unidade <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Tamanho do pixel (nm⁻¹). Escrevê-lo muda a unidade para nm⁻¹; lê-lo retorna o valor convertido em nm⁻¹ sem mudar a unidade |
| `MaxNumberOfSpots` | int | Número máximo de pontos que `FindSpots()` pode detectar |
| `NearestNeighbor` | int | Separação mínima permitida entre pontos detectados (pixels) |
| `FittingRange` | double | Raio da região em torno de cada ponto usada no ajuste do pico (pixels) |
| `AcceptableError` | double | Tolerância da diferença relativa de espaçamento *d* ao associar pontos a reflexões (%) |
| `IgnoreProhibitedReflections` | bool | Ignorar reflexões cinematicamente proibidas, que ainda assim podem aparecer por difração múltipla. Sempre `true` para raios X e nêutrons; um valor definido passa a valer quando a fonte volta a ser elétrons <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Procurar vários grãos; `False` significa um único grão |
| `MaxNumberOfGrains` | int | Número máximo de orientações de grão procuradas quando `MultiGrain` é `True` |
| `NumberOfDetectedSpots` | int | Número de pontos detectados (somente leitura) |
| `NumberOfCandidates` | int | Número de candidatos encontrados pelo último `Identify()` (somente leitura) |

---

## Classe StructureViewer

Comanda o visualizador de estrutura a partir de uma macro. `SaveImage()` e `Export3DModel()` abrem a janela primeiro quando necessário, porque o modelo 3D é construído quando a janela é exibida.

| Função | Descrição |
|---|---|
| `StructureViewer.Open()` | Abrir a janela do visualizador de estrutura |
| `StructureViewer.Close()` | Fechar a janela do visualizador de estrutura |
| `StructureViewer.SaveImage(filename)` | Salvar a vista principal renderizada como PNG, no tamanho em pixels do campo **Tamanho (L×A)**; omita `filename` para abrir um diálogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exporta a estrutura exibida como modelo 3D, como **Export 3D model (3MF/STL/GLB)...** no menu **Arquivo**. A extensão define o formato (`.stl` em uma cor, `.3mf` com cores por elemento ou `.glb` para visualização na tela). O GLB preserva a orientação atual e ignora o espessamento das ligações. Só `filename` é obrigatório. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. A macro usa os padrões de impressão. Para usar os valores da caixa de diálogo GLB, especifique `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Use `fixedScaleInMMperNm` > 0 para gerar vários modelos na mesma escala. `filename` deve terminar em `.stl`, `.3mf` ou `.glb`. A função não abre uma caixa de diálogo e retorna uma string com o número de triângulos e as dimensões do modelo exportado. |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classes HRTEM / STEM / Potential

Essas três classes de simulação de imagem compartilham muitos membros. Para evitar repetições, as tabelas abaixo usam marcadores de posição:

- **`#`** : comum a **HRTEM**, **STEM** e **Potential**. Substitua `#` por `HRTEM`, `STEM` ou `Potential` (por exemplo, `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : comum apenas a **HRTEM** e **STEM**. Substitua `$` por `HRTEM` ou `STEM`.
- Os membros escritos com um nome de classe explícito (`STEM.…` / `HRTEM.…`) pertencem somente a essa classe. A classe **Potential** não adiciona membros próprios; ela usa apenas os membros `#`.

### Controle da janela

| Função | Descrição |
|----------|-------------|
| `#.Open()` | Abrir a janela do Simulador de imagem |
| `#.Close()` | Fechar a janela do Simulador de imagem |
| `#.Simulate()` | Executar a simulação com as configurações atuais; gera um erro enquanto um cálculo STEM ainda estiver em andamento |

### Microscópio / óptica

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.AccVol` | Tensão de aceleração (kV) |
| `$.Thickness` | Espessura da amostra (nm) |
| `$.Defocus` | Desfocagem (nm) |
| `$.Cs` | Aberração esférica Cs (mm) |
| `$.Cc` | Aberração cromática Cc (mm) |
| `$.DeltaV` | Dispersão de energia ΔV, FWHM (eV) |
| `$.Scherzer` | Desfocagem de Scherzer (nm, somente leitura) |
| `STEM.ConvergenceAngle` | Semiângulo de convergência (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Semiângulo interno/externo do detector anular (mrad) |
| `STEM.EffectiveSourceSize` | Tamanho efetivo da fonte, FWHM (pm) |
| `HRTEM.Beta` | Semiângulo de iluminação β (radianos) |
| `HRTEM.ApertureSemiangle` | Semiângulo da abertura objetiva (radianos) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Deslocamento da abertura objetiva (radianos) |
| `HRTEM.OpenAperture` | Abertura objetiva aberta (true/false) |
| `HRTEM.PointResolution` | Resolução pontual 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, somente leitura; NaN se Cs = 0) |
| `HRTEM.InformationLimit` | Limite de informação √(πλΔ/2), onde o envelope de coerência temporal cai para e<sup>−2</sup> (nm, somente leitura; Δ é o espalhamento de foco a partir de Cc e ΔV; NaN se algum deles for 0) |

### Propriedades da simulação

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Número solicitado de ondas difratadas (de Bloch) |
| `#.ImageWidth` / `#.ImageHeight` | Tamanho da imagem (pixels) |
| `#.ImageSize(width, height)` | Definir o tamanho da imagem (pixels) |
| `#.ImageResolution` | Resolução da imagem (nm/pixel) |
| `STEM.AngularResolution` | Resolução angular do feixe convergente (mrad). O valor deve ser positivo e menor que `STEM.ConvergenceAngle`. |
| `STEM.SliceThickness` | Espessura da fatia para o cálculo de TDS (nm); usada somente pelo método Por direção |
| `STEM.Method` | Método de cálculo: `"auto"` (padrão; `"shared_matrix"` quando possível, senão `"per_direction"`), `"shared_matrix"` (Matriz comum) ou `"per_direction"` (Por direção). Veja [Métodos de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Defina-o primeiro: ele devolve `TdsKernel` e `HolzBothSides` aos valores padrão quando o método não pode usá-los (sempre com `"auto"`) |
| `STEM.HolzLayers` | Método Matriz comum: número de zonas de Laue de ordem superior incluídas de cada lado da zona de ordem zero, de 0 a 8. Use −1 (padrão) para seleção automática. |
| `STEM.ElasticLimit` | Em Matriz comum, define o ângulo máximo de espalhamento elástico (mrad), do semiângulo de convergência até 523. Com 0 (padrão), o limite é automático e aumenta quando também se calculam mapas EDX |
| `STEM.HolzBothSides` | Somente para o método Por direção. Inclui na base de feixes as zonas de Laue de ordem superior dos dois lados da camada zero (true/false; padrão true). Os feixes candidatos são fechados sob g → −g e cada par (g, −g) é ordenado pela soma da importância estimada dos seus dois feixes; essa ordenação fixa o número de feixes em cada camada de Laue, até aproximadamente o número pedido. Com o mesmo número de feixes, o cálculo pode levar mais tempo do que com a base de um só lado. false = base de um só lado (sobretudo o lado da esfera de Ewald), que, em testes, deu um TDS alguns por cento baixo demais mesmo com muitos feixes. Não é salvo |
| `STEM.TdsKernel` | Núcleo de detector do cálculo de TDS: `"default"` (`"momentum"` com Matriz comum, `"local"` com Por direção), `"momentum"` (somente Matriz comum; usa os momentos individuais das duas ondas que interferem), `"local"` (aproximação local; pode dar intensidade difusa negativa em um detector de campo claro estreito) ou `"midpoint"` (somente Por direção, experimental; o anel do detector é deslocado pelo momento médio de cada par de feixes). Com parâmetros de deslocamento anisotrópicos, `"momentum"` sempre usa os tensores de deslocamento, `"local"` segue a opção **Usar o tensor de deslocamento completo na absorção** e `"midpoint"` usa o valor B na direção de cada reflexão. Não é salvo |
| `STEM.Threads` | Número máximo de threads do cálculo STEM (o valor padrão 0 usa como limite superior o número de processadores lógicos disponíveis). Um valor positivo limita o trabalho em paralelo, por exemplo quando outros programas pesados rodam ao mesmo tempo; o cálculo demora mais, mas a imagem não muda (a menos de erros de arredondamento). Não é salvo |
| `HRTEM.Mode_LinearImage()` | Usar o modelo de imagem linear (quase coerente) |
| `HRTEM.Mode_TCC()` | Usar o modelo TCC (coeficiente cruzado de transmissão) |

### Modo de imagem única / serial

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `$.SingleImageMode()` | Alternar para o modo de imagem única |
| `$.SerialImageMode(withThickness, withDefocus)` | Alternar para o modo de imagem serial |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Espessura serial: início (nm) / passo (nm) / quantidade |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Desfocagem serial: início (nm) / passo (nm) / quantidade |

### Propriedades da imagem

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.UnitCellVisible` | Exibir a célula unitária (true/false) |
| `#.LabelVisible` | Exibir o rótulo da imagem (true/false) |
| `#.LabelSize` | Tamanho da fonte do rótulo |
| `#.ScaleBarVisible` | Exibir a barra de escala (true/false) |
| `#.ScaleBarLength` | Comprimento da barra de escala (nm) |
| `#.GaussianBlurEnabled` | Aplicar desfoque gaussiano (true/false) |
| `#.GaussianBlurFWHM` | FWHM do desfoque gaussiano (pm) |
| `STEM.DisplayBoth()` | Exibir as componentes elástica e TDS |
| `STEM.DisplayElastic()` | Exibir apenas a componente elástica |
| `STEM.DisplayTDS()` | Exibir apenas a componente TDS (inelástica) |
| `STEM.EdxEnabled` | Ativa mapas EDX de vacâncias geradas em cada camada interna. Para calcular também os mapas de fótons de raios X característicos, marque **Séries de linhas (Kα, Lα…)** na janela STEM. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Retorna os valores brutos do sinal STEM exibido (Both, Elastic, TDS ou o mapa EDX selecionado) do último cálculo em um array unidimensional `double[]`, em ordem de linhas (largura × altura elementos, linha 0 no topo), antes da normalização e do desfoque da exibição. Both, Elastic e TDS são a fração de elétrons incidentes que chega ao detector. `thicknessIndex` e `defocusIndex` (a partir de 0) seguem a ordem das série de imagens; omita-os para uma única imagem |
| `STEM.BasisSummary()` | Retorna um resumo da base de feixes do último cálculo STEM (a imagem que `STEM.GetImageValues` lê): número de feixes (e número solicitado), eixo de zona e seu desvio em relação ao feixe incidente, feixes de cada camada l da zona de Laue com sua faixa no plano, feixes elásticos centrados no anel do detector, anel HOLZ de menor ângulo cujos feixes podem atingir o detector, número de feixes dessa faixa incluídos na base e opções usadas. Para Matriz comum: o número de direções de incidência, o número e a dimensão das matrizes resolvidas, o limite de espalhamento elástico, as zonas de Laue, o anel da primeira zona de Laue e o núcleo de TDS |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Retorna os valores brutos da última imagem HRTEM em um array unidimensional `double[]`, em ordem de linhas (largura × altura elementos, linha 0 no topo), antes da normalização de exibição e do desfoque: a intensidade com o feixe incidente = 1. `thicknessIndex` e `defocusIndex` (a partir de 0) seguem a ordem da série de imagens; omita-os para uma única imagem; é a última imagem HRTEM calculada no simulador de imagens, e a chamada falha se o último cálculo não foi uma imagem HRTEM ou não terminou |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Retorna como texto em inglês as condições do último cálculo STEM ou HRTEM: cristal (com um identificador da sua estrutura), tensão, número de feixes solicitado e real (para Matriz comum, o maior número de feixes em uma matriz), óptica, espessuras e valores de desfoco, orientação do cristal, modelos de fatores de espalhamento e de absorção, método de solução e as configurações do modelo diferentes do padrão. São as condições usadas nesse cálculo, não as atuais; a chamada falha se o último cálculo foi do outro tipo ou não terminou. |

### Salvar imagem

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Salvar como PNG (diálogo se filename for omitido) |
| `#.SaveImageAsTif(filename)` | Salvar como TIFF (diálogo se filename for omitido) |
| `#.SaveImageAsEmf(filename)` | Com um nome de arquivo, salva em EMF. Acrescenta `.emf` se faltar, mesmo após `.svg` ou `.pdf`. Omita o nome para escolher EMF, SVG ou PDF na caixa de diálogo. |
| `#.SaveIndividually` | No modo serial, salvar cada imagem separadamente (true/false) |
| `#.OverprintSymbols` | Sobrepor célula unitária / rótulos / barra de escala nas imagens salvas (true/false) |

---

## Funções globais

| Função | Descrição |
|----------|-------------|
| `ReciPro.ApiVersion` | Versão da API de macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | Aguardar o número de milissegundos especificado. É chamado como `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## Veja também

- [20. Macro](index.md)
- [20.2. Exemplos](2-examples.md)
