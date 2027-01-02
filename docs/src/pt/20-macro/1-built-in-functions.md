# Funções integradas

Referência completa das classes e funções disponíveis nas macros do ReciPro.

---

## Classe File

Se `filename` for omitido, abre-se um diálogo.

| Função | Descrição |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Exibir diálogo de seleção de pasta, retornar o caminho selecionado; informe `filename` para obter, em vez disso, a pasta que o contém |
| `File.GetFileName()` | Exibir diálogo de seleção de arquivo, retornar o caminho selecionado |
| `File.GetFileNames()` | Exibir diálogo de seleção de múltiplos arquivos, retornar a lista de caminhos |
| `File.ReadCrystalList(filename)` | Carregar um arquivo de lista de cristais (*.xml) |
| `File.ReadCrystal(filename)` | Carregar um arquivo de cristal CIF/AMC. Se o arquivo indicado não puder ser lido, a macro para com um erro |
| `File.ExportAsCIF(filename)` | Exportar o cristal atual como CIF |
| `File.ReadText(filename)` | Ler um arquivo de texto (UTF-8) e devolvê-lo como string |
| `File.SaveText(textData, filename)` | Salvar `textData` em um arquivo (UTF-8) |

---

## Classe Crystal

Lê o cristal selecionado e cria e edita cristais.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexa um padrão de pontos medido: a partir das distâncias interplanares (Å) de dois pontos e do ângulo (graus) entre eles, com o feixe direto como vértice, devolve os eixos de zona candidatos dentro das tolerâncias, o de melhor `score` primeiro, como linhas `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valores calculados). Padrão: 2 %, 2°, 10 resultados; `d3` (a distância entre os pontos como distância interplanar) é uma verificação opcional; pontos proibidos são excluídos salvo com `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picos de difração de pó, uma linha por reflexão: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d em Å, 2θ em graus, pico mais forte = 100), em ordem de d decrescente; reflexões com o mesmo d compartilham o número do pico. `radiation` é `'xray'` (padrão), `'neutron'` ou `'electron'`; `wavelengthInAng` 0 significa Cu Kα1 para raios X e 200 kV para elétrons (obrigatório para nêutrons); o intervalo é 2θ ≤ `twoThetaMaxDeg` (padrão 120°) e d ≥ `dMinInAng` (padrão 0,8 Å para elétrons). Intensidades cinemáticas; para raios X, com o fator de Lorentz-polarização e, se `anomalousDispersion` for `True` (padrão), f′ e f″; reflexões proibidas pelo grupo espacial são omitidas |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trajetórias de elétrons por Monte Carlo (o modelo da janela de trajetórias de elétrons) numa amostra plana e espessa com a composição e a densidade do cristal atual, a `voltageKv` (5 a 30 kV, padrão 20), inclinação `tiltDeg` (0 a 80°, padrão 0) e `electrons` elétrons (100 a 20000, padrão 5000). Devolve `[profundidade de penetração p50, p90, p95, profundidade de perda p50, p90, p95, raio de perda p50, p90, p95, coeficiente de retroespalhamento, seu intervalo de 95 % inferior, superior, energia média dos retroespalhados (keV), alcance de Kanaya–Okayama]` (comprimentos em nm; p50 etc. são percentis). A profundidade de penetração é o ponto mais profundo de cada elétron; o p90 da perda é a profundidade (ou distância ao ponto de entrada) dentro da qual está 90 % da energia depositada. Os valores variam ligeiramente a cada execução |
| `Crystal.GetAtoms()` | Átomos do cristal atual como array de objetos na ordem da lista de átomos, com `Label`, `Element`, `X`, `Y`, `Z` (coordenadas fracionárias), `Occ` (ocupação), `BIso` (B em Å²; o valor equivalente para um átomo anisotrópico; 0 = não informado), `UAniso` (`[U11, U22, U33, U12, U13, U23]` em Å²; `None` para um átomo isotrópico), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` e `EquivalentPositions` (todas as posições equivalentes `[x, y, z]` na célula unitária). B = 8π²U. Se B não for informado, os cálculos de EBSD e de linhas de Kikuchi dinâmicas usam 0,5 Å² e os demais, 0 |

### Criação e edição (rascunho → Commit)

Inicie um **rascunho pendente**, preencha-o com os setters e chame `Commit()`: ele valida tudo e aplica o rascunho como cristal atual (a janela principal e todos os simuladores abertos se atualizam). Um `Commit()` que falha relata todos os erros de validação juntos, não muda nada e mantém o rascunho, que pode então ser corrigido e confirmado novamente.

| Função | Descrição |
|---|---|
| `Crystal.BeginCreate(name)` | Iniciar um rascunho para um cristal novo |
| `Crystal.BeginEdit()` | Iniciar um rascunho a partir do cristal atual (célula, grupo espacial, átomos e orientação são mantidos) |
| `Crystal.LoadCifText(cifText)` | Iniciar um rascunho a partir de texto CIF (o conteúdo de um arquivo .cif, não um caminho) |
| `Crystal.SetName(name)` | Renomear o rascunho |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de célula em **Å e graus**. Argumentos omitidos não mantêm os valores anteriores: são derivados das restrições do grupo espacial (para um cristal cúbico basta `a`); valores explícitos que as contradizem geram erro |
| `Crystal.SetSpaceGroup(symbol)` | Grupo espacial por símbolo (HM curto/completo ou Hall; espaços e `_` são ignorados). Acrescente a configuração (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) quando o grupo tiver várias — símbolos ambíguos geram um erro listando os candidatos |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Grupo espacial por número IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) escolhe entre várias configurações |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Adicionar um átomo da unidade assimétrica: símbolo do elemento, coordenadas fracionárias, ocupação (0 < occ ≤ 1, padrão 1) e B isotrópico em Å² (padrão 0). Posições equivalentes, letras de Wyckoff e multiplicidades são derivadas automaticamente |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Alterar um átomo do rascunho. `index` é o seu número (a partir de 0) em `GetAtoms()` logo após `BeginEdit()`; os átomos adicionados por `AddAtom` vêm em seguida. Só mudam os argumentos informados; as unidades e os intervalos são os de `AddAtom`. Com `bIso`, o átomo passa a ser isotrópico. Os outros átomos do mesmo sítio não mudam: altere-os também para que a soma das ocupações não passe de 1. Para um rascunho de `LoadCifText`, chame antes `Commit()` e `BeginEdit()` |
| `Crystal.ClearAtoms()` | Remover todos os átomos do rascunho |
| `Crystal.Commit()` | Validar o rascunho e aplicá-lo como cristal atual |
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

O próximo `BeginEdit()` parte do cristal **atualizado**, portanto as mudanças se acumulam — para varreduras em valores absolutos, leia os valores base antes do laço, como acima. Para registrar o cristal na lista de cristais, chame `CrystalList.Add()`. Definir `CrystalList.SelectedIndex` novamente traz de volta o cristal da lista.

---

## Classe CrystalList

| Função / Propriedade | Descrição |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obter/definir o índice do cristal selecionado |
| `CrystalList.SelectByName(name)` | Selecionar a primeira correspondência exata (diferencia maiúsculas de minúsculas; os espaços no início e no fim são ignorados) e retornar True. Se o nome estiver em branco ou não for encontrado, retorna False sem alterar a seleção |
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
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Definir a orientação por ângulos de Euler (radianos / graus). `Dir.EulerInDegree` é o mesmo que `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Girar em torno de um eixo arbitrário (radianos / graus) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Girar em torno do eixo de zona [uvw] (radianos / graus) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Girar em torno da normal ao plano (hkl) (radianos / graus) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Definir a normal ao plano perpendicular à tela, voltada para você. `upAxis`: a direção `[u, v, w]` deste plano que aponta para o topo da tela. Se omitida, usa-se o eixo mostrado na janela principal quando ele está no plano; caso contrário, a escolha é automática. Para uma amostra de EBSD, informe a superfície como plano e a direção que aponta no sentido da descida como `upAxis` |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Definir o eixo de zona perpendicular à tela. `upPlaneNormal`: o plano `[h, k, l]` cuja normal aponta para o topo da tela. Se omitido, usa-se o plano mostrado na janela principal quando ele contém o eixo; caso contrário, a escolha é automática |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Obter a orientação atual como ângulos de Euler Z-X-Z `[phi, theta, psi]` (radianos / graus) |
| `Dir.GetRotationMatrix()` | Obter a matriz de rotação atual como um array de nove elementos `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` — a mesma convenção de `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Definir a orientação a partir de nove elementos da matriz de rotação (validados e reortonormalizados antes da aplicação) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Tomando a orientação atual como a das inclinações `tiltX`, `tiltY` (graus) de um suporte de dupla inclinação, devolve o Tilt X e o Tilt Y que levam o eixo de zona [uvw] (e, com `includeEquivalent`, seus eixos equivalentes, inversão incluída) ao longo do feixe, como linhas `[u, v, w, tiltX, tiltY, angle, reachable]` (ângulos em graus, `reachable` 1 ou 0), primeiro os alcançáveis e os mais próximos. Os ajustes são os da janela Simulação do suporte TEM: `tiltXDirection` é a direção da tela para a qual uma Inclinação X positiva move o feixe sobre o cristal (padrão −29°; o eixo de rotação fica a 90° dela), `tiltYPlus` a polaridade de Tilt Y, e os limites são ±30° por padrão (um valor de referência) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Os eixos de zona com índices até `maxIndex` (1–6) alcançáveis dentro dos limites de inclinação, o mais próximo primeiro, nas mesmas linhas de `HolderTilts` (padrão 20 resultados) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posição do polo do plano (i1 i2 i3) (`isPlane` True, padrão) ou da direção [i1 i2 i3] do cristal atual numa projeção estereográfica centrada na direção [`centerU` `centerV` `centerW`] (padrão [001]), como `[x, y, ângulo a partir do centro, azimute, superior]`. x e y estão no círculo unitário da projeção (direita e cima positivos), ângulos em graus, azimute anti-horário a partir da direita (NaN no centro), superior 1 (lado do observador) ou 0 (lado oposto, na posição espelhada). Wulff (conforme) por padrão, Schmidt (equiárea) quando `schmidt` é True. Para cima é o eixo c projetado na figura (o eixo b quando o centro está ao longo de c), independente da orientação da janela principal |

Os ângulos de Euler não são únicos em θ = 0 ou 180°: `GetEuler()` pode retornar números diferentes dos fornecidos a `Euler()`, para a mesma orientação. Para salvar e restaurar a orientação com exatidão, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. A convenção completa está descrita em [4. Geometria de rotação](../4-rotation-geometry.md).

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
| `PrecessionAngle` | double | Semiângulo de abertura do cone de precessão no modo de precessão (elétrons) (mrad) |
| `PrecessionSteps` | int | Número de direções do feixe no cone de precessão. 0 = automático (padrão), definido pelo ângulo de precessão e pela espessura |
| `CameraLength2` | double | Comprimento de câmera (mm) |
| `ExcitationError` | double | Raio do spot (nm⁻¹): no modo cinemático/de erro de excitação, `SpotInfo()` exporta as reflexões com \|Sg\| dentro deste valor |
| `SkipRendering` | bool | Efetivo apenas no modo dinâmico (`Calc_Dynamical()`): o cálculo continua sendo executado (`SpotInfo()` é válido), mas os spots não são desenhados na tela. As imagens salvas os contêm |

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
| `Foot(x, y)` | Posição (mm) do pé da perpendicular da amostra ao detector, medida a partir do centro da imagem; o próprio centro da imagem fica nas coordenadas do detector (−x, −y). Desativa **Fixar** |

### Inclinação do porta-amostras e CBED

| Função | Descrição |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Define as inclinações absolutas X e Y em graus e retorna o par aplicado. A direção e a polaridade seguem Dir.HolderTilts. Com `linkOnly=True`, associa a orientação atual às leituras sem girar o cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | O mesmo, com todos os ângulos em radianos. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Define o semiângulo de convergência e o passo (mrad), a espessura inicial (nm) e o número de feixes. Sem endNm, usa uma única espessura. Para uma série, stepNm deve dividir o intervalo exatamente. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Abre a janela de difração de elétrons e aguarda o cálculo CBED. Retorna o número de espessuras e mostra a primeira |
| `SelectCBEDThickness(index)` | Mostra a espessura no índice indicado (a partir de 0) e retorna o valor em nm |
| `CBEDDiskInfo()` | Retorna a intensidade média e a máxima de cada disco em cada espessura como texto CSV, com os índices, `d(nm)` (`Infinity` para o feixe direto) e as componentes de **g**. `ThicknessIndex` é o número a passar para `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Número n de pixels no diâmetro de um disco (2 × `convergenceMrad` / `angularStepMrad`, arredondado para cima) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Retorna as intensidades de um disco como array de n × n valores, linha por linha de cima para baixo e da esquerda para a direita: `values[row * n + column]`. Os pixels fora do círculo são NaN. Em sen θ, o espaçamento dos pixels é 2 sen α/(n − 1) (α: semiângulo de convergência) e o centro fica em (n − 1)/2, de modo que os pixels mais externos ultrapassam ligeiramente α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Pixels no diâmetro do disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

As três últimas retornam os resultados de `SimulateCBED()`; chame-as enquanto a janela CBED estiver aberta. As intensidades são para uma onda incidente de intensidade 1 em cada direção, antes da soma dos discos sobrepostos. Com LACBED, só o disco 000 está disponível. Chame `Source_Electron()` antes de definir `Energy`. A configuração **Correção de feixes fracos** da janela CBED também vale para as macros.

A macro a seguir substitui parte do Mg do sítio M1 da forsterita por Fe e salva as intensidades dos discos para cada composição.

```python
if not ReciPro.CrystalList.SelectByName("Mg2SiO4 (forsterite)"):
    raise ValueError("forsterite is not in the crystal list")
c, d = ReciPro.Crystal, ReciPro.DifSim
atoms = c.GetAtoms()
m1 = [a.Label for a in atoms].index("Mg1")
c.BeginEdit()
c.UpdateAtom(m1, occ=0.999)
c.AddAtom("Fe1", "Fe", atoms[m1].X, atoms[m1].Y, atoms[m1].Z, 0.001, atoms[m1].BIso)
c.Commit()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
d.Source_Electron()
d.Energy = 200
d.SetCBED(3, 0.5, 50, 64)
text = ""
for x in [0.1, 0.2, 0.3]:
    c.BeginEdit()
    c.UpdateAtom(m1, occ=1 - x)
    c.UpdateAtom(len(atoms), occ=x)
    c.Commit()
    d.SimulateCBED()
    text += "# Fe on M1 = %g\n" % x + d.CBEDDiskInfo()
ReciPro.File.SaveText(text)
```

### Saída

Se `filename` for omitido, abre-se um diálogo.

| Função | Descrição |
|----------|-------------|
| `SaveAsTif(filename)` | Salvar o padrão com as cores e sobreposições exibidas como imagem TIFF |
| `SaveAsEmf(filename)` | Salvar o padrão renderizado e as sobreposições como metarquivo avançado (SVG ou PDF se o nome do arquivo terminar em `.svg` ou `.pdf`) |
| `SaveAsPng(filename)` | Salvar o padrão atual como PNG |
| `RunInfo()` | Retorna como texto em inglês as condições do padrão atual: cristal, tensão ou comprimento de onda, espessura, número de feixes, orientação do cristal, modelos e geometria do detector. `SaveAsPng` e `SaveAsTif` gravam as mesmas condições no arquivo. No modo CBED, são as condições dos discos calculados |
| `SpotInfo()` | Obter os dados dos pontos como string CSV. Em SAED dinâmica, φ é a amplitude complexa na superfície de saída. Em PED, `φ_re` é a raiz quadrada da intensidade média sobre as orientações e `φ_im` é zero |

Exemplo: salvar imagens TIFF do cristal atual para 10, 20 e 30 nm.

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

Comanda o [Spot ID v2](../11-spot-id-v2.md) a partir de uma macro, sem tocar na janela. `FindSpots()` e `Identify()` só retornam depois que o trabalho termina.

### Controle da janela

`SpotID.Open()` / `SpotID.Close()`

### Fonte de onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Fluxo de trabalho

| Função | Descrição |
|--------|-----------|
| `SpotID.LoadFile(filename)` | Carregar um arquivo como **File > Load** faz: `.csv` é lido como lista de pontos (uma imagem precisa ter sido carregada antes) e qualquer outra extensão como imagem de padrão de difração (dm3, dm4, mrc, ipa, tif e outros formatos suportados). Omita `filename` para abrir um diálogo de arquivo |
| `SpotID.FindSpots()` | Detectar os pontos da imagem carregada e ajustá-los, como faz o botão **Detectar & ajustar spots** |
| `SpotID.Identify()` | Procurar orientações que expliquem os pontos detectados, como faz o botão **Identificar spots**, e retornar o número de candidatos. Os cristais testados são os selecionados na lista de cristais da janela principal. Retorna 0 sem buscar quando nenhuma imagem está carregada, há menos de dois pontos registrados ou nenhum cristal está selecionado |
| `SpotID.CandidateList()` | Retornar a lista de orientações candidatas como texto CSV |
| `SpotID.SpotList()` | Retornar os pontos observados como texto CSV, com as mesmas colunas do botão **Salvar** de **Informação do spot**. Combinado com `File.SaveText()`, gera um arquivo que `LoadFile()` consegue reler |

`CandidateList()` fornece, para cada candidato: nome do cristal, os ângulos de Euler Z-X-Z (graus), os nove elementos R11–R33 da matriz de rotação (do referencial do cristal para o do laboratório, aplicada a vetores coluna), o resíduo quadrático médio (nm⁻²) e a atribuição dos pontos observados a índices *hkl*. Os candidatos vêm ordenados pelo número de pontos atribuídos (decrescente) e depois pelo resíduo (crescente). O separador decimal é sempre um ponto.

### Propriedades

| Propriedade | Tipo | Descrição |
|-------------|------|-----------|
| `Energy` | double | Energia do feixe (keV para raios X e elétrons, meV para nêutrons) |
| `CameraLength` | double | Comprimento de câmera (mm) |
| `PixelSizeInMM` | double | Tamanho do pixel (mm). Escrevê-lo muda a unidade do tamanho do pixel para mm; lê-lo não |
| `PixelSizeInNMinv` | double | Tamanho do pixel (nm⁻¹). Escrevê-lo muda a unidade para nm⁻¹; lê-lo não |
| `MaxNumberOfSpots` | int | Número máximo de pontos que `FindSpots()` pode detectar |
| `NearestNeighbor` | int | Separação mínima permitida entre pontos detectados (pixels) |
| `FittingRange` | double | Raio da região em torno de cada ponto usada no ajuste do pico (pixels) |
| `AcceptableError` | double | Tolerância da diferença relativa de espaçamento *d* ao associar pontos a reflexões (%) |
| `IgnoreProhibitedReflections` | bool | Ignorar reflexões cinematicamente proibidas, que ainda assim podem aparecer por difração múltipla. Sempre `true` para raios X e nêutrons; um valor definido passa a valer quando a fonte volta a ser elétrons |
| `MultiGrain` | bool | Procurar vários grãos; `False` significa um único grão |
| `MaxNumberOfGrains` | int | Número máximo de orientações de grão procuradas quando `MultiGrain` é `True` |
| `NumberOfDetectedSpots` | int | Número de pontos detectados (somente leitura) |
| `NumberOfCandidates` | int | Número de candidatos encontrados pelo último `Identify()` (somente leitura) |
| `SearchIncomplete` | bool | Indica se o último `Identify()` examinou apenas parte das orientações compatíveis por serem muitas (células grandes ou um `AcceptableError` amplo), de modo que outras podem se ajustar igualmente bem (somente leitura) |

---

## Classe StructureViewer

`SaveImage()` e `Export3DModel()` abrem a janela primeiro quando necessário.

| Função | Descrição |
|---|---|
| `StructureViewer.Open()` | Abrir a janela do visualizador de estrutura |
| `StructureViewer.Close()` | Fechar a janela do visualizador de estrutura |
| `StructureViewer.SaveImage(filename)` | Salvar a vista principal renderizada como PNG, no tamanho em pixels do campo **Tamanho (L×A)**; omita `filename` para abrir um diálogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exporta a estrutura exibida como modelo 3D, como **Exportar modelo 3D (3MF/STL/GLB)...** no menu **Arquivo**. Só `filename` é obrigatório; sua extensão define o formato (`.stl` em uma cor / `.3mf` com cores por elemento / `.glb` para visualização na tela; nenhuma caixa de diálogo é aberta). O GLB preserva a orientação atual e ignora o espessamento das ligações. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (para todos os formatos; para usar os valores da caixa de diálogo GLB, especifique `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Use `fixedScaleInMMperNm` > 0 para gerar vários modelos na mesma escala. Retorna uma string com o número de triângulos e as dimensões do modelo exportado |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Classes HRTEM / STEM / Potential

Essas classes compartilham muitos membros, por isso as tabelas abaixo usam marcadores de posição:

- **`#`** : comum a **HRTEM**, **STEM** e **Potential**. Substitua `#` pelo nome da classe (por exemplo, `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : comum apenas a **HRTEM** e **STEM**.
- Os membros escritos com um nome de classe explícito (`STEM.…` / `HRTEM.…`) pertencem somente a essa classe. **Potential** não tem membros próprios.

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
| `HRTEM.ApertureSemiangle` | Semiângulo da abertura da objetiva (radianos) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Deslocamento da abertura da objetiva (radianos) |
| `HRTEM.OpenAperture` | Abertura objetiva aberta (true/false) |
| `HRTEM.PointResolution` | Resolução pontual 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, somente leitura; NaN se Cs = 0) |
| `HRTEM.InformationLimit` | Limite de informação √(πλΔ/2), onde o envelope de coerência temporal cai para e<sup>−2</sup> (nm, somente leitura; Δ é o espalhamento de foco a partir de Cc e ΔV; NaN se algum deles for 0) |

### Propriedades da simulação

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Número solicitado de ondas difratadas (de Bloch) (não usado por `"shared_matrix"` do STEM) |
| `#.ImageWidth` / `#.ImageHeight` | Tamanho da imagem (pixels) |
| `#.ImageSize(width, height)` | Definir o tamanho da imagem (pixels) |
| `#.ImageResolution` | Resolução da imagem (nm/pixel) |
| `STEM.AngularResolution` | Resolução angular do feixe convergente (mrad). 0 (padrão) é automático; um valor especificado deve estar entre 0,001 e 1 e ser menor que `STEM.ConvergenceAngle`. Para o efeito de cada um, veja **Resolução angular** em [Simulação STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) |
| `STEM.SliceThickness` | Espessura da fatia para o cálculo de TDS (nm); usada somente pelo método Por direção |
| `STEM.Method` | Método de cálculo: `"auto"` (padrão; usa `"shared_matrix"`, ou `"per_direction"` se estiver definida uma opção que só `"per_direction"` tem), `"shared_matrix"` (Matriz comum) ou `"per_direction"` (Por direção). Veja [Métodos de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Defina-o primeiro: ele devolve `TdsKernel` e `HolzBothSides` aos valores padrão quando o método não pode usá-los (sempre com `"auto"`) |
| `STEM.HolzBothSides` | Somente para o método Por direção. Inclui na base de feixes as zonas de Laue de ordem superior dos dois lados da camada zero (true/false; padrão true). Veja [Seleção de feixes no modo Por direção](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = sobretudo apenas o lado da esfera de Ewald, o que, em testes, deu um TDS alguns por cento baixo demais mesmo com muitos feixes. Não é salvo |
| `STEM.TdsKernel` | Somente para o método Por direção. Núcleo de detector do cálculo de TDS: `"default"` (igual a `"local"`), `"local"` (aproximação local; pode dar intensidade difusa negativa em um detector de campo claro estreito) ou `"midpoint"` (experimental; o anel do detector é deslocado pelo momento médio de cada par de feixes). Com parâmetros de deslocamento anisotrópicos, `"local"` segue a opção **Usar o tensor de deslocamento completo na absorção** e `"midpoint"` usa o valor B na direção de cada reflexão. Não é salvo |
| `STEM.Threads` | Número máximo de threads do cálculo STEM (0, padrão = o número de processadores lógicos disponíveis). Use um valor positivo, por exemplo, quando outros programas pesados rodam ao mesmo tempo; a imagem não muda (a menos de erros de arredondamento). Não é salvo |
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
| `STEM.EdxEnabled` | Calcula mapas EDX (vacâncias geradas em cada camada interna). Para calcular também os mapas de fótons de raios X característicos, marque **Séries de linhas (Kα, Lα…)** na janela STEM |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Retorna os valores do sinal STEM exibido (Both, Elastic, TDS ou o mapa EDX selecionado) do último cálculo em um array unidimensional, em ordem de linhas (largura × altura elementos, linha 0 no topo), antes da normalização e do desfoque da exibição. Both, Elastic e TDS são a fração de elétrons incidentes que chega ao detector. `thicknessIndex` e `defocusIndex` (a partir de 0) seguem a ordem da série de imagens; omita-os para uma única imagem |
| `STEM.BasisSummary()` | Retorna um resumo da base de feixes do último cálculo STEM. Por direção: o número de feixes (solicitado e real), o eixo de zona e seu desvio em relação ao feixe incidente, os feixes de cada camada l da zona de Laue com sua faixa no plano, os feixes elásticos centrados no anel do detector, o anel HOLZ mais baixo dentro do detector com o número de seus feixes incluídos na base, e as opções usadas. Matriz comum: o número e o período das camadas de átomos, o número e o passo das direções de incidência para as quais as ondas no cristal foram calculadas, e os átomos cuja vibração térmica foi limitada |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Retorna os valores da última imagem HRTEM (intensidade com o feixe incidente = 1) na mesma forma que `STEM.GetImageValues`. A chamada falha se o último cálculo não foi uma imagem HRTEM ou não terminou |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Retorna como texto as condições usadas no último cálculo STEM ou HRTEM (não as configurações atuais): cristal (com um identificador da sua estrutura), tensão, número de feixes solicitado e real (não para Matriz comum), óptica, espessuras e valores de desfoco, orientação do cristal, modelos de fatores de espalhamento e de absorção, método de solução e as configurações do modelo diferentes do padrão. A chamada falha se o último cálculo foi do outro tipo ou não terminou |

### Salvar imagem

| Propriedade / Função | Descrição |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Salvar como PNG (diálogo se filename for omitido) |
| `#.SaveImageAsTif(filename)` | Salvar como TIFF (diálogo se filename for omitido) |
| `#.SaveImageAsEmf(filename)` | Com um nome de arquivo, salva sempre em EMF; acrescenta `.emf` se faltar, mesmo após `.svg` ou `.pdf`. Omita o nome para escolher EMF, SVG ou PDF na caixa de diálogo |
| `#.SaveIndividually` | No modo serial, salvar cada imagem separadamente (true/false) |
| `#.OverprintSymbols` | Sobrepor célula unitária / rótulos / barra de escala nas imagens salvas (true/false) |

---

## Classe EBSD

Encontra a orientação do cristal atual que melhor explica um padrão de EBSD medido e calcula o padrão da orientação atual. A orientação é encontrada do mesmo modo que em [Orientação a partir de um padrão de EBSD medido](4-ai-mcp.md#ebsd-image). Consulte ali as imagens que podem ser usadas, o significado dos resultados e os erros que um único padrão nem sempre revela (fase, inclinações, imagem espelhada).

| Função | Descrição |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Retorna as orientações que se ajustam ao padrão. Os argumentos a partir de `voltageKv` podem ser omitidos. Se o cristal, a tensão ou a inclinação da amostra forem diferentes da chamada anterior, o master pattern é calculado primeiro (um a dois minutos); por isso, para comparar várias fases em muitas imagens, coloque o laço das fases por fora |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Calcula o padrão do cristal atual na sua orientação atual e o salva como `.tif` (valores de 32 bits), `.csv` (valores) ou `.png` (para visualização; o fundo suave é subtraído e a escala de cinza é ajustada a cada imagem). A orientação é a do cristal em relação à amostra; não some a ela a inclinação da amostra. `width` e `height` são os números de pixels do detector (32 a 2048). Os valores incluem o fundo suave e estão em unidades arbitrárias: compare-os somente entre orientações do mesmo cristal calculadas com os mesmos argumentos. Os pixels que nenhum elétron alcança são 0. Os demais argumentos e o tempo do master pattern são os de `FitOrientation` |

| Argumento | Descrição |
|----------|-------------|
| `filename` | Arquivo de imagem do padrão |
| `pixelSizeInMM` | Tamanho de um pixel no detector (mm): largura do detector ÷ largura da imagem. É maior em uma imagem com binning |
| `patternCenterX`, `patternCenterY` | Centro do padrão a partir das bordas esquerda e **superior**, como fração da largura e da altura da imagem. Se o seu programa de EBSD conta a partir de baixo, informe 1 − y |
| `distanceInMM` | Distância da amostra ao detector (mm) |
| `voltageKv` | Tensão de aceleração (kV, padrão 20) |
| `sampleTiltDeg` | Inclinação da amostra (graus, padrão −70). A inclinação usual de 70° em direção ao detector é −70 |
| `detectorTiltDeg` | Inclinação do detector a partir da horizontal (graus, padrão 90 = vertical) |
| `flipLeftRight` | `True` se a imagem estiver espelhada da esquerda para a direita em relação à vista do detector em direção à amostra (padrão `False`) |
| `refineDetector` | Ajustar também a posição do detector (padrão `True`). Isso leva cerca de dez vezes mais tempo: para várias imagens com a mesma geometria, refine-a em uma imagem e use os valores obtidos nas demais com `False` |
| `maskRadius`, `maskColumn`, `maskRow` | Para usar apenas o interior de um círculo: o raio e o centro (pixels; o pixel superior esquerdo é 0, 0). Raio 0 (padrão) usa a imagem inteira. Se o centro for omitido, é o da imagem |
| `figureFilename` | Arquivo PNG para uma figura com o padrão medido e o ajustado lado a lado. A partir da segunda candidata, acrescenta-se `_2`, `_3`, … antes da extensão; os arquivos de uma chamada anterior não são apagados, portanto consulte `FigurePaths`. Se omitido, nenhuma figura é salva |

| Resultado | Descrição |
|----------|-------------|
| `Status` | Resultado: `"found"`, `"ambiguous"` ou `"not_found"` |
| `Warning` | Códigos de aviso em uma única string, separados por `"; "` (vazia se não houver nenhum): `"EBSD_ORIENTATION_AMBIGUOUS"` = outra orientação se ajusta quase tão bem, `"EBSD_FIT_NOT_CLEAR"` = o ajuste não é claro o bastante, `"EBSD_DETECTOR_AT_LIMIT"` = a posição do detector chegou ao limite do intervalo, `"IMAGE_SATURATED"` = a imagem pode estar saturada |
| `PatternWidth`, `PatternHeight` | Largura e altura da imagem (pixels) |
| `FigurePaths` | Arquivos das figuras salvas, na ordem de `Candidates` |
| `Candidates` | Array das orientações candidatas, a melhor primeiro (vazio com `"not_found"`). Cada candidata tem os valores a seguir |
| `Rotation` | Nove elementos da matriz de rotação (do referencial do cristal ao da amostra). Se você os passar para `Dir.SetRotationMatrix()`, o simulador EBSD desenha o padrão dessa orientação, desde que um master pattern do cristal esteja calculado nele; use ali a mesma inclinação da amostra e as mesmas condições do detector. Na janela principal, a normal à superfície da amostra aponta então para o observador |
| `Rmse`, `Correlation` | Desvio entre o padrão medido e o calculado (em níveis de cinza da imagem) e seu coeficiente de correlação |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Centro do padrão e distância após o ajuste, na mesma forma dos argumentos |
| `DetectorX`, `DetectorY`, `DetectorZ` | Posição do centro do detector após o ajuste (mm): X, Y e Z do simulador EBSD |

A macro a seguir ajusta o cristal atual às imagens selecionadas e salva os resultados e o padrão calculado após cada imagem.

```python
files = [f for f in ReciPro.File.GetFileNames() if not f.endswith("_calc.tif")]
csv = "file,status,warning,rmse,R11,R12,R13,R21,R22,R23,R31,R32,R33\n"
for f in files:
    r = ReciPro.EBSD.FitOrientation(f, pixelSizeInMM=0.05, patternCenterX=0.5, patternCenterY=0.3, distanceInMM=15)
    row = ['"%s"' % f, r.Status, r.Warning] + [""] * 10
    if len(r.Candidates) > 0:
        c = r.Candidates[0]
        ReciPro.Dir.SetRotationMatrix(*c.Rotation)
        ReciPro.EBSD.SimulatePattern(f + "_calc.tif", 0.05, c.PatternCenterX, c.PatternCenterY, c.DistanceInMM, r.PatternWidth, r.PatternHeight)
        row[3:] = [c.Rmse] + list(c.Rotation)
    csv += ",".join(str(v) for v in row) + "\n"
    ReciPro.File.SaveText(csv, files[0] + ".csv")
```

---

## Funções globais

| Função | Descrição |
|----------|-------------|
| `ReciPro.ApiVersion` | Versão da API de macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → `STEM.HolzLayers`, `STEM.ElasticLimit` e a opção `"momentum"` de `STEM.TdsKernel` foram removidos; `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` e `EBSD.FitOrientation` foram adicionados |
| `ReciPro.Sleep(ms)` | Aguardar o número de milissegundos especificado |

---

## Veja também

- [20. Macro](index.md)
- [20.2. Exemplos](2-examples.md)
