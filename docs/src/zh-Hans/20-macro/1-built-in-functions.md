# 内置函数

ReciPro 宏中可用的类与函数完整参考。

---

## File 类

省略 `filename` 时会打开对话框。

| 函数 | 说明 |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | 显示文件夹选择对话框，返回所选路径；传入 `filename` 时改为返回包含该文件的文件夹 |
| `File.GetFileName()` | 显示文件选择对话框，返回所选路径 |
| `File.GetFileNames()` | 显示多文件选择对话框，返回路径列表 |
| `File.ReadCrystalList(filename)` | 加载晶体列表文件 (*.xml) |
| `File.ReadCrystal(filename)` | 加载 CIF/AMC 晶体文件。若指定的文件无法读取，宏将报错并停止 |
| `File.ExportAsCIF(filename)` | 将当前晶体导出为 CIF |
| `File.ReadText(filename)` | 以 UTF-8 读取文本文件并作为字符串返回 |
| `File.SaveText(textData, filename)` | 将 `textData` 保存到文件（UTF-8） |

---

## Crystal 类

读取当前选中的晶体，并创建和编辑晶体。

### 读取

| 属性 / 函数 | 说明 |
|---|---|
| `Crystal.Name` | 晶体名称 |
| `Crystal.ChemicalFormula` | 化学式 |
| `Crystal.Density` | 密度（g/cm³） |
| `Crystal.GetCellInAng()` | 以 `[a, b, c, alpha, beta, gamma]`（Å、度）获取晶胞参数 |
| `Crystal.SpaceGroupName` | 空间群的 Hermann–Mauguin 记号（有多个设置的群带 `:2`、`:H` 等设置后缀） |
| `Crystal.SpaceGroupNumber` | International Tables 空间群编号（1–230） |
| `Crystal.HasPending` | 是否有打开的 pending 草稿 |
| `Crystal.GetDSpacingInAng(h, k, l)` | (hkl) 的晶面间距（Å） |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | 两个晶面法线的夹角（度；180 为反平行） |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | 两个方向的夹角（度） |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | 晶面法线与方向的夹角（度；90 表示方向位于晶面内） |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | 两个晶面的晶带轴 `[u, v, w]`（最小整数；平行时为 `[0, 0, 0]`） |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | 包含两个方向的晶面 `[h, k, l]` |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | 在劳厄群下等价的晶面 / 方向；个数即多重度 |
| `Crystal.GetExtinctionRule(h, k, l)` | 禁止 (hkl) 的消光规则（允许时为 `''`） |
| `Crystal.GetStructureFactor(h, k, l, source)` | 含位移参数的运动学结构因子 `[振幅, 相位（度）]`；`source` 为 `'electron'`（Å，默认）或 `'xray'`（电子数） |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 标定实测的斑点花样：由两个斑点的晶面间距（Å）及以透射斑为顶点的夹角（度），按 `score` 从好到差返回容差内的候选晶带轴，每行为 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]`（计算值）。默认 2 %、2°、10 个结果；`d3`（两个斑点之间的距离换算成的晶面间距）是可省略的核对；除非 `includeForbidden`，否则排除禁止的斑点 |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 粉末衍射峰，每个反射一行：`[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]`（d 单位为 Å，2θ 单位为度，最强峰 = 100），按 d 由大到小排列；d 相同的反射共用同一峰号。`radiation` 为 `'xray'`（默认）、`'neutron'` 或 `'electron'`；`wavelengthInAng` 为 0 时 X 射线用 Cu Kα1、电子用 200 kV（中子必须给出）；范围为 2θ ≤ `twoThetaMaxDeg`（默认 120°）和 d ≥ `dMinInAng`（电子默认 0.8 Å）。强度为运动学强度；X 射线含洛伦兹-偏振因子，`anomalousDispersion` 为 `True`（默认）时还含 f′ 和 f″；省略空间群禁止的反射 |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 对当前晶体的成分和密度的平整厚试样，以加速电压 `voltageKv`（5–30 kV，默认 20）、倾斜 `tiltDeg`（0–80°，默认 0）射入 `electrons` 个电子（100–20000，默认 5000）的蒙特卡罗统计（与电子轨迹窗口相同的模型），以 `[穿透深度 p50, p90, p95, 损失深度 p50, p90, p95, 损失半径 p50, p90, p95, 背散射系数, 其 95% 区间下限, 上限, 背散射电子平均能量 (keV), Kanaya–Okayama 射程]`（长度单位 nm，p50 等为百分位数）返回。穿透深度为每个电子的最深点；损失的 p90 为沉积在试样中能量的 90% 所在的深度（半径为距入射点的距离）。每次运行的值略有不同 |
| `Crystal.GetAtoms()` | 以数组返回当前晶体的原子，顺序与原子列表相同。各原子的项目为 `Label`、`Element`、`X`、`Y`、`Z`（分数坐标）、`Occ`（占有率）、`BIso`（B，Å²；各向异性原子为等效值；0 = 未给出）、`UAniso`（`[U11, U22, U33, U12, U13, U23]`，Å²；各向同性原子为 `None`）、`WyckoffLetter`、`Multiplicity`（多重度）、`SiteSymmetry`（位置对称性）和 `EquivalentPositions`（晶胞内的全部等效位置 `[x, y, z]`）。B = 8π²U。未给出 B 时，EBSD 和动力学菊池线的计算使用 0.5 Å²，其他计算使用 0 |

### 创建与编辑（草稿 → Commit）

先开始 **pending 草稿**，用 setter 填入数值，再调用 `Commit()`：它会校验全部内容，并将草稿应用为当前晶体（主窗口和所有打开的模拟器都会更新）。`Commit()` 失败时会把全部校验错误汇总报告，不改变当前晶体，草稿也会保留，修正后即可再次 Commit。

| 函数 | 说明 |
|---|---|
| `Crystal.BeginCreate(name)` | 为新晶体开始草稿 |
| `Crystal.BeginEdit()` | 从当前晶体开始草稿（晶胞、空间群、原子、取向被继承） |
| `Crystal.LoadCifText(cifText)` | 从 CIF 文本（.cif 文件的内容，而非路径）开始草稿 |
| `Crystal.SetName(name)` | 重命名草稿 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 以 **Å 和度**设置晶胞参数。省略的参数不会保留先前的值，而是由空间群约束导出（立方晶只需 `a`）；与约束矛盾的明示值会报错 |
| `Crystal.SetSpaceGroup(symbol)` | 按记号设置空间群（HM 短/全记号或 Hall；空格与 `_` 被忽略）。群有多个设置时附加设置（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）— 有歧义的记号会报错并列出候选 |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 按 IT 编号（1–230）设置空间群；有多个设置时用 `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` 等）选择 |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 添加非对称单元的原子：元素符号、分数坐标、占有率（0 < occ ≤ 1，默认 1）、各向同性 B（Å²，默认 0）。等效位置、Wyckoff 记号与多重度自动导出 |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | 更改草稿中的一个原子。`index` 是它在 `BeginEdit()` 之后立即调用的 `GetAtoms()` 中的编号（从 0 开始），用 `AddAtom` 添加的原子排在其后。只更改指定的参数，单位和范围与 `AddAtom` 相同。指定 `bIso` 后，该原子变为各向同性。同一位点上的其他原子不会改变，请一并更改，使占有率之和不超过 1。对于由 `LoadCifText` 建立的草稿，请先调用 `Commit()` 和 `BeginEdit()` |
| `Crystal.ClearAtoms()` | 删除草稿中的全部原子 |
| `Crystal.Commit()` | 校验草稿并将其应用为当前晶体 |
| `Crystal.Cancel()` | 丢弃草稿 |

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

下一次 `BeginEdit()` 以**更新后的**晶体为起点，因此更改会累积 — 按绝对值扫描时，请像上例那样在循环前读取基准值。要把 Commit 的晶体登记到晶体列表，调用 `CrystalList.Add()`。重新设置 `CrystalList.SelectedIndex` 即可恢复为列表中的晶体。

---

## CrystalList 类

| 函数 / 属性 | 说明 |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | 获取/设置所选晶体的索引 |
| `CrystalList.SelectByName(name)` | 选中第一个名称完全匹配的晶体（区分大小写，忽略首尾空格），并返回 True。名称为空白或找不到时，保留原选择并返回 False |
| `CrystalList.Count` | 晶体列表中登记的晶体数量 |
| `CrystalList.Add()` | 将当前晶体追加到列表 |
| `CrystalList.Replace()` | 替换所选晶体 |
| `CrystalList.Delete()` | 删除所选晶体 |
| `CrystalList.ClearAll()` | 清空所有晶体 |
| `CrystalList.MoveUp()` | 将所选晶体上移 |
| `CrystalList.MoveDown()` | 将所选晶体下移 |

---

## Dir 类

| 函数 | 说明 |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | 用欧拉角设置取向（弧度 / 度）。`Dir.EulerInDegree` 与 `EulerInDeg` 相同 |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | 绕任意轴旋转（弧度 / 度） |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 绕晶带轴 [uvw] 旋转（弧度 / 度） |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 绕晶面法线 (hkl) 旋转（弧度 / 度） |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | 将晶面法线设为垂直于屏幕（法线指向观察者）。`upAxis` 是该晶面内指向屏幕上方的方向 `[u, v, w]`。省略时，若主窗口中显示的轴在该晶面内则使用该轴，否则自动选择。对于 EBSD 样品，晶面取样品表面，`upAxis` 取沿斜面向下的方向 |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | 将晶带轴设为垂直于屏幕。`upPlaneNormal` 是法线指向屏幕上方的晶面 `[h, k, l]`。省略时，若主窗口中显示的晶面包含该轴则使用该晶面，否则自动选择 |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | 获取当前取向的 Z-X-Z 欧拉角 `[phi, theta, psi]`（弧度 / 度） |
| `Dir.GetRotationMatrix()` | 以 9 元素数组 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` 获取当前旋转矩阵（与 `SpotID.CandidateList()` 相同的约定） |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 由旋转矩阵的 9 个元素设置取向（应用前经过校验与再正交化） |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 把当前取向视为双倾样品台倾角 `tiltX`、`tiltY`（度）时的取向，返回使晶带轴 [uvw]（若 `includeEquivalent` 也包括含反演的等价轴）沿电子束的 Tilt X 和 Tilt Y，每行为 `[u, v, w, tiltX, tiltY, angle, reachable]`（角度单位为度，`reachable` 为 1 或 0），可到达的在前、近的在前。设置与 TEM 样品台模拟窗口相同：`tiltXDirection` 是正的倾转 X 使电子束在晶体上移动的屏幕方向（默认 −29°；转轴与之成 90°），`tiltYPlus` 是 Tilt Y 的极性，限度默认为 ±30°（参考值） |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 在倾角限度内可到达、指数不超过 `maxIndex`（1–6）的晶带轴，按由近到远，以与 `HolderTilts` 相同的行返回（默认 20 个） |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 当前晶体的面 (i1 i2 i3) 的极点（`isPlane` 为 True，默认）或方向 [i1 i2 i3] 在以方向 [`centerU` `centerV` `centerW`]（默认 [001]）为中心的极射赤面投影中的位置，以 `[x, y, 与中心的夹角, 方位角, 上半球]` 返回。x、y 以投影外圆为单位圆（向右、向上为正），角度单位为度，方位角从右侧逆时针计（中心处为 NaN），上半球为 1（观察者一侧）或 0（另一侧，画在镜像位置）。默认 Wulff（等角），`schmidt` 为 True 时为 Schmidt（等面积）。朝上为 c 轴在图面上的投影（中心沿 c 轴时为 b 轴），与主窗口的取向无关 |

欧拉角在 θ = 0 或 180° 时不唯一：对于同一取向，`GetEuler()` 返回的数值可能与传给 `Euler()` 的不同。要精确保存和恢复取向，请使用 `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`。完整约定见[4. 旋转几何](../4-rotation-geometry.md)。

---

## DifSim 类

### 窗口控制

`DifSim.Open()` / `DifSim.Close()`

### 波源

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### 属性

| 属性 | 类型 | 说明 |
|----------|------|-------------|
| `Energy` | double | 能量（X 射线与电子为 keV，中子为 meV） |
| `Wavelength` | double | 波长 (nm) |
| `Thickness` | double | 样品厚度 (nm) |
| `NumberOfDiffractedWaves` | int | 布洛赫波的数目 |
| `PrecessionAngle` | double | 进动（电子）模式下进动锥的半顶角 (mrad) |
| `PrecessionSteps` | int | 进动锥上的束方向数。0 = 自动（默认），由进动角和厚度确定 |
| `CameraLength2` | double | 相机长度 (mm) |
| `ExcitationError` | double | 斑点半径 (nm⁻¹)：在运动学/激发误差模式下，`SpotInfo()` 导出 \|Sg\| 在此值以内的反射 |
| `SkipRendering` | bool | 仅在动力学模式（`Calc_Dynamical()`）下有效：计算照常进行（`SpotInfo()` 有效），但不在屏幕上绘制衍射斑点。保存的图像中仍有斑点 |

### 束模式

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### 计算模式

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### 图像设置

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `ImageResolutionInMM` | 分辨率 (mm/pixel) |
| `ImageResolutionInNMinv` | 分辨率 (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | 图像尺寸（像素） |
| `ImageSize(w, h)` | 设置图像尺寸 |

### 探测器

| 属性 | 说明 |
|----------|-------------|
| `Tau` / `TauInDeg` | 探测器倾斜角 τ（rad / deg） |
| `Phi` / `PhiInDeg` | 探测器旋转轴 φ（rad / deg） |
| `Foot(x, y)` | 从样品向探测器所作垂线的垂足位置（mm），从图像中心起算；图像中心本身位于探测器坐标 (−x, −y)。会取消 **固定** |

### 样品杆倾转与 CBED

| 函数 | 说明 |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 设置 X、Y 的绝对倾角（度）并返回实际角度对。方向和极性与 Dir.HolderTilts 相同。`linkOnly=True` 时，将当前取向与指定倾角关联，晶体保持不动。 `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 同上，所有角度均以弧度表示。 `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 设置会聚半角及角度步长（mrad）、起始厚度（nm）和束数。省略 endNm 时仅计算一个厚度。计算序列时，stepNm 必须能整除厚度区间。 `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | 打开电子衍射窗口并等待 CBED 计算完成。返回厚度点数并显示第一个厚度 |
| `SelectCBEDThickness(index)` | 按从 0 开始的索引显示厚度并返回其值（nm） |
| `CBEDDiskInfo()` | 以 CSV 文本返回每个厚度下每个圆盘的平均强度和最大强度，并附指数、`d(nm)`（透射束为 `Infinity`）和 **g** 的分量。`ThicknessIndex` 是传给 `GetCBEDDiskValues` 的编号 |
| `CBEDDiskWidth` | 圆盘直径方向的像素数 n（2 × `convergenceMrad` / `angularStepMrad`，向上取整） |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | 以 n × n 个值的数组返回一个圆盘的强度，从最上面一行开始，每行从左到右：`values[row * n + column]`。圆外的像素为 NaN。以 sin θ 计，像素间隔为 2 sin α/(n − 1)（α 为会聚半角），中心位于 (n − 1)/2，因此最外侧的像素略微超出 α。 `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · 圆盘直径方向的像素数 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

最后三项返回 `SimulateCBED()` 的结果，请在 CBED 窗口打开时调用。强度以每个方向的入射波强度为 1，是重叠圆盘相加之前的值。LACBED 时只有 000 圆盘。请先调用 `Source_Electron()`，再设置 `Energy`。CBED 窗口的 **弱衍射束修正** 设置也适用于宏。

下面的宏把镁橄榄石 M1 位点上的部分 Mg 替换为 Fe，并保存每种成分的圆盘强度。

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

### 输出

省略 `filename` 时会打开对话框。

| 函数 | 说明 |
|----------|-------------|
| `SaveAsTif(filename)` | 将显示的颜色和叠加内容保存为 TIFF 图像 |
| `SaveAsEmf(filename)` | 将绘制的图样和叠加内容保存为增强型图元文件（文件名以 `.svg` 或 `.pdf` 结尾时为 SVG 或 PDF） |
| `SaveAsPng(filename)` | 将当前图样保存为 PNG |
| `RunInfo()` | 以英文文本返回当前图样的条件：晶体、电压或波长、厚度、束数、晶体取向、计算模型和探测器几何。`SaveAsPng` 和 `SaveAsTif` 会把相同的条件写入文件。在 CBED 模式下，返回的是计算所得盘的条件 |
| `SpotInfo()` | 以 CSV 字符串获取衍射点数据。在动力学 SAED 计算中，φ 为出射面上的复振幅。在 PED 中，`φ_re` 为各取向平均强度的平方根，`φ_im` 为 0 |

例：将当前晶体在厚度为 10、20、30 nm 时的图像分别保存为 TIFF 文件。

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

## SpotID 类

从宏驱动 [Spot ID v2](../11-spot-id-v2.md)，无需操作窗口。`FindSpots()` 与 `Identify()` 会等处理结束后才返回。

### 窗口操作

`SpotID.Open()` / `SpotID.Close()`

### 入射波种类

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 处理流程

| 函数 | 说明 |
|------|------|
| `SpotID.LoadFile(filename)` | 按 **文件 > 载入** 的方式读入文件：`.csv` 作为斑点列表读取（须先读入图像），其他扩展名作为衍射花样图像读取（dm3、dm4、mrc、ipa、tif 等支持的格式）。省略 `filename` 则打开文件选择对话框 |
| `SpotID.FindSpots()` | 在读入的图像中检测斑点并拟合（等同 **检测 & 拟合衍射点** 按钮） |
| `SpotID.Identify()` | 搜索能解释所检测斑点的取向（等同 **识别衍射点** 按钮），并返回候选数。参与检验的晶体为主窗口晶体列表中选中的那些。未读入图像、登记的斑点少于两个或未选中任何晶体时，不进行搜索而返回 0 |
| `SpotID.CandidateList()` | 以 CSV 文本返回候选取向列表 |
| `SpotID.SpotList()` | 以 CSV 文本返回观测斑点列表（列与 **衍射点信息** 中 **保存** 按钮的输出相同）。与 `File.SaveText()` 配合保存后，可用 `LoadFile()` 再次读入 |

`CandidateList()` 对每个候选返回：晶体名、Z-X-Z 欧拉角（度）、旋转矩阵的九个元素 R11–R33（晶体坐标系→实验室坐标系，作用于列向量）、残差的均方（nm⁻²），以及观测斑点与 *hkl* 指数的对应。候选按已指派斑点数降序、其次按残差升序排列。小数点始终为句点。

### 属性

| 属性 | 类型 | 说明 |
|------|------|------|
| `Energy` | double | 入射线能量（X 射线与电子束为 keV，中子束为 meV） |
| `CameraLength` | double | 相机长度（mm） |
| `PixelSizeInMM` | double | 像素尺寸（mm）。写入时会把像素尺寸单位切换为 mm；读取时不会 |
| `PixelSizeInNMinv` | double | 像素尺寸（nm⁻¹）。写入时会把单位切换为 nm⁻¹；读取时不会 |
| `MaxNumberOfSpots` | int | `FindSpots()` 可检测的斑点数上限 |
| `NearestNeighbor` | int | 所检测斑点之间允许的最小间隔（像素） |
| `FittingRange` | double | 峰拟合所用的、每个斑点周围区域的半径（像素） |
| `AcceptableError` | double | 将观测斑点与候选衍射对应时允许的面间距相对偏差（%） |
| `IgnoreProhibitedReflections` | bool | 是否忽略运动学消光但可经多重衍射出现的衍射。对 X 射线和中子始终为 `true`；此时设置的值在入射源切回电子时生效 |
| `MultiGrain` | bool | 是否搜索多个晶粒；`False` 表示单晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` 为 `True` 时搜索的晶粒取向数上限 |
| `NumberOfDetectedSpots` | int | 已检测的斑点数（只读） |
| `NumberOfCandidates` | int | 上次 `Identify()` 找到的候选数（只读） |
| `SearchIncomplete` | bool | 上次 `Identify()` 是否因符合的取向过多（大晶胞或较大的 `AcceptableError`）而只检查了一部分，因此可能还有同样符合的其他取向（只读） |

---

## StructureViewer 类

`SaveImage()` 和 `Export3DModel()` 会在必要时先打开窗口。

| 函数 | 说明 |
|---|---|
| `StructureViewer.Open()` | 打开结构查看器窗口 |
| `StructureViewer.Close()` | 关闭结构查看器窗口 |
| `StructureViewer.SaveImage(filename)` | 将主视图渲染图像保存为 PNG（像素尺寸取窗口的 **尺寸 (宽×高)** 框）。省略 `filename` 则打开保存对话框 |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 将当前显示的结构导出为 3D 模型（与 **文件** 菜单的 **导出 3D 模型 (3MF/STL/GLB)...** 相同）。仅 `filename` 为必需；格式由其扩展名决定（`.stl` = 单色 / `.3mf` = 按元素着色 / `.glb` = 在屏幕上查看；不会打开对话框）。GLB 保留当前取向，忽略化学键增粗设置。 `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`（各格式通用；要与 GLB 对话框一致，请指定 `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`）。传入 `fixedScaleInMMperNm` > 0 可按同一比例制作多个模型。返回包含三角形数和输出尺寸的字符串 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential 类

这些类共享许多成员，因此下表使用占位符：

- **`#`** ：**HRTEM**、**STEM** 与 **Potential** 共用。将 `#` 替换为类名（例如 `STEM.Simulate()`、`Potential.AccVol`）。
- **`$`** ：仅 **HRTEM** 与 **STEM** 共用。
- 以显式类名书写的成员（`STEM.…` / `HRTEM.…`）仅属于该类。**Potential** 没有自有成员。

### 窗口控制

| 函数 | 说明 |
|----------|-------------|
| `#.Open()` | 打开图像模拟器窗口 |
| `#.Close()` | 关闭图像模拟器窗口 |
| `#.Simulate()` | 以当前设置运行模拟；STEM 计算仍在进行时报错 |

### 显微镜 / 光学

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `#.AccVol` | 加速电压 (kV) |
| `$.Thickness` | 样品厚度 (nm) |
| `$.Defocus` | 欠焦 (nm) |
| `$.Cs` | 球差 Cs (mm) |
| `$.Cc` | 色差 Cc (mm) |
| `$.DeltaV` | 能量展宽 ΔV，FWHM (eV) |
| `$.Scherzer` | Scherzer 欠焦（nm，仅读取） |
| `STEM.ConvergenceAngle` | 会聚半角 (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | 环形探测器的内/外半角 (mrad) |
| `STEM.EffectiveSourceSize` | 有效源尺寸，FWHM (pm) |
| `HRTEM.Beta` | 照明半角 β（弧度） |
| `HRTEM.ApertureSemiangle` | 物镜光阑半角（弧度） |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | 物镜光阑位移（弧度） |
| `HRTEM.OpenAperture` | 物镜光阑开启 (true/false) |
| `HRTEM.PointResolution` | 点分辨率 0.66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup>（nm，只读；Cs = 0 时为 NaN） |
| `HRTEM.InformationLimit` | 信息极限 √(πλΔ/2)，即时间相干包络降到 e<sup>−2</sup> 处（nm，只读；Δ 是由 Cc 和 ΔV 得到的焦距展宽；其中之一为 0 时为 NaN） |

### 模拟属性

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | 衍射（布洛赫）波的指定数目（STEM 的 `"shared_matrix"` 不使用） |
| `#.ImageWidth` / `#.ImageHeight` | 图像尺寸（像素） |
| `#.ImageSize(width, height)` | 设置图像尺寸（像素） |
| `#.ImageResolution` | 图像分辨率 (nm/pixel) |
| `STEM.AngularResolution` | 会聚束的角分辨率 (mrad)。0（默认）为自动；指定的值须为 0.001–1，且小于 `STEM.ConvergenceAngle`。两者的具体作用见 [STEM 模拟](../9-hrtem-stem-simulator/2-stem-simulation.md)中的 **角分辨率** |
| `STEM.SliceThickness` | TDS 计算的切片厚度 (nm)；仅逐入射方向使用 |
| `STEM.Method` | 计算方法：`"auto"`（默认；使用 `"shared_matrix"`，若设置了仅 `"per_direction"` 才有的选项，则使用 `"per_direction"`）、`"shared_matrix"`（共享矩阵）或 `"per_direction"`（逐入射方向）。参见[计算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)。请最先设置：当该方法不能使用 `TdsKernel` 和 `HolzBothSides` 的当前值时，会将其恢复为默认值（`"auto"` 时总是恢复） |
| `STEM.HolzBothSides` | 仅逐入射方向使用。在衍射束基组中加入零层两侧的高阶劳厄带 (HOLZ)（true/false，默认 true）。参见[“逐入射方向”模式下的选束](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis)。false 主要只取埃瓦尔德球一侧，在测试中，即使束数很多，TDS 强度也偏低百分之几。不保存 |
| `STEM.TdsKernel` | 仅逐入射方向使用。TDS 计算的探测器核：`"default"`（与 `"local"` 相同）、`"local"`（局域近似；在窄明场探测器中可能给出负的漫散射强度）或 `"midpoint"`（实验性；将探测器环按每对束的平均动量平移）。原子位移为各向异性时，`"local"` 遵循选项 **吸收中直接使用原子位移张量**，`"midpoint"` 对每个反射使用其方向上的 B 值。不保存 |
| `STEM.Threads` | STEM 计算使用的线程数上限（0 = 可用逻辑处理器数，默认）。例如同时运行其他计算量大的程序时，可设为正值；图像在舍入误差范围内不变。此设置不保存 |
| `HRTEM.Mode_LinearImage()` | 使用线性成像（准相干）模型 |
| `HRTEM.Mode_TCC()` | 使用 TCC（透射交叉系数）模型 |

### 单幅 / 系列图像模式

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `$.SingleImageMode()` | 切换到单幅图像模式 |
| `$.SerialImageMode(withThickness, withDefocus)` | 切换到系列图像模式 |
| `$.SerialImageThicknessStart` / `Step` / `Num` | 系列厚度：起始 (nm) / 步长 (nm) / 数目 |
| `$.SerialImageDefocusStart` / `Step` / `Num` | 系列欠焦：起始 (nm) / 步长 (nm) / 数目 |

### 图像属性

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `#.UnitCellVisible` | 显示晶胞 (true/false) |
| `#.LabelVisible` | 显示图像标签 (true/false) |
| `#.LabelSize` | 标签字体大小 |
| `#.ScaleBarVisible` | 显示比例尺 (true/false) |
| `#.ScaleBarLength` | 比例尺长度 (nm) |
| `#.GaussianBlurEnabled` | 应用高斯模糊 (true/false) |
| `#.GaussianBlurFWHM` | 高斯模糊的 FWHM (pm) |
| `STEM.DisplayBoth()` | 同时显示弹性与 TDS 分量 |
| `STEM.DisplayElastic()` | 仅显示弹性分量 |
| `STEM.DisplayTDS()` | 仅显示 TDS（非弹性）分量 |
| `STEM.EdxEnabled` | 计算 EDX 分布图（各内壳层产生的空位数）。在 STEM 窗口勾选 **谱线系 (Kα, Lα…)** 还可计算特征 X 射线光子数分布图 |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 按行返回一维数组（元素个数为宽 × 高，第 0 行在最上方），包含最近一次计算中当前显示的 STEM 信号（Both、Elastic、TDS 或所选 EDX 图）的值（显示归一化与模糊之前）。Both、Elastic、TDS 为到达探测器的入射电子比例。`thicknessIndex` 与 `defocusIndex`（从 0 开始）按序列图像的顺序；单幅图像可省略 |
| `STEM.BasisSummary()` | 返回最近一次 STEM 计算所用衍射束基组的摘要。逐入射方向时：束数（要求的束数和实际束数）、晶带轴及其与入射束的偏离角、各劳厄带层 l 的束数及其面内范围、中心落在探测器环内的弹性束、探测器内最低的 HOLZ 环及其在基组内的束数，以及所用选项。共享矩阵时：原子层的层数和周期、实际计算了晶体中的波的入射方向个数和间隔，以及热振动受到限制的原子 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 以与 `STEM.GetImageValues` 相同的形式返回最近一次 HRTEM 像的值（以入射束强度为 1）。若最近一次计算的不是 HRTEM 像，或计算未完成，则调用失败 |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 以文本返回最后一次 STEM 或 HRTEM 计算所用的条件（而不是当前的设置）：晶体（附结构标识值）、电压、请求的束数和实际束数（共享矩阵时不给出）、光学条件、厚度和欠焦值、晶体取向、散射因子和吸收模型、求解方法，以及不同于默认值的模型设置。如果最后一次计算是另一种类型或未完成，则调用失败 |

### 保存图像

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | 保存为 PNG（省略 filename 时弹出对话框） |
| `#.SaveImageAsTif(filename)` | 保存为 TIFF（省略 filename 时弹出对话框） |
| `#.SaveImageAsEmf(filename)` | 指定文件名时始终保存为 EMF；若末尾没有 `.emf` 则自动追加，即使以 `.svg` 或 `.pdf` 结尾也是如此。省略文件名可在对话框中选择 EMF、SVG 或 PDF |
| `#.SaveIndividually` | 在系列模式下，分别保存每幅图像 (true/false) |
| `#.OverprintSymbols` | 在保存的图像上叠印晶胞 / 标签 / 比例尺 (true/false) |

---

## EBSD 类

求出当前晶体与实测 EBSD 花样吻合最好的取向，并计算当前取向的花样。求取向的方法与[由实测 EBSD 花样求取向](4-ai-mcp.md#ebsd-image)相同。可用的图像、判定的含义，以及仅凭一张花样不一定能发现的错误（物相、倾角、左右翻转），请参阅该处。

| 函数 | 说明 |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | 返回与花样吻合的取向。`voltageKv` 及其后的参数可以省略。如果晶体、电压或样品倾角与上一次调用不同，则先计算主花样（1–2 分钟）；因此用许多图像比较多种物相时，请把物相放在外层循环 |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | 计算当前晶体在当前取向下的花样，并保存为 `.tif`（32 位计算值）、`.csv`（计算值）或 `.png`（供查看，已扣除平滑的背景，灰度按每幅图像自动调整）。取向是晶体相对于样品的取向，不要加上样品倾角。`width` 和 `height` 是探测器的像素数（32–2048）。数值包含平滑的背景，单位任意，只能在用相同参数计算的同一晶体的不同取向之间比较。电子到达不了的像素为 0。其他参数以及主花样所需的时间与 `FitOrientation` 相同 |

| 参数 | 说明 |
|----------|-------------|
| `filename` | 花样的图像文件 |
| `pixelSizeInMM` | 探测器上每个像素的大小（mm）：探测器宽度 ÷ 图像宽度。像素合并（binning）后的图像，此值更大 |
| `patternCenterX`, `patternCenterY` | 花样中心。从图像左边和**上边**量起的位置，以占图像宽度和高度的比例表示。如果 EBSD 软件从下边量起，请给出 1 − y |
| `distanceInMM` | 样品到探测器的距离（mm） |
| `voltageKv` | 加速电压（kV，默认 20） |
| `sampleTiltDeg` | 样品倾角（度，默认 −70）。通常朝探测器倾斜 70° 时为 −70 |
| `detectorTiltDeg` | 探测器相对于水平面的倾角（度，默认 90 = 竖直） |
| `flipLeftRight` | 与从探测器看向样品的方向相比，图像左右翻转时为 `True`（默认 `False`） |
| `refineDetector` | 是否同时调整探测器位置（默认 `True`）。此时耗时约为原来的 10 倍；若有多张在相同几何条件下拍摄的图像，可先用一张图像求出探测器位置，再将所得数值与 `False` 用于其余图像 |
| `maskRadius`, `maskColumn`, `maskRow` | 只使用圆内部分时，圆的半径和中心（像素，左上角像素为 0, 0）。半径为 0（默认）时使用整幅图像。省略中心时取图像中央 |
| `figureFilename` | 保存实测花样与拟合花样并排图的 PNG 文件。从第二个候选起，在扩展名前加上 `_2`、`_3`、…。以前调用留下的文件不会删除，本次的图请用 `FigurePaths` 确认。省略时不保存 |

| 返回值的项目 | 说明 |
|----------|-------------|
| `Status` | 判定：`"found"`、`"ambiguous"` 或 `"not_found"` |
| `Warning` | 表示注意事项的代码，有多个时为以 `"; "` 分隔的一个字符串（没有时为空）：`"EBSD_ORIENTATION_AMBIGUOUS"` = 另有取向几乎同样吻合，`"EBSD_FIT_NOT_CLEAR"` = 吻合得不够明显，`"EBSD_DETECTOR_AT_LIMIT"` = 探测器位置到达了调整范围的边界，`"IMAGE_SATURATED"` = 图像可能已饱和 |
| `PatternWidth`, `PatternHeight` | 图像的宽度和高度（像素） |
| `FigurePaths` | 已保存的图的文件（按 `Candidates` 的顺序） |
| `Candidates` | 候选取向的数组（按吻合程度由好到差排列；`"not_found"` 时为空）。每个候选包含以下项目 |
| `Rotation` | 旋转矩阵的 9 个元素（晶体坐标系 → 样品坐标系）。传给 `Dir.SetRotationMatrix()` 后，EBSD 模拟器会显示该取向的花样（需先在其中计算该晶体的主花样，并设置相同的样品倾角和探测器条件）。此时在主窗口中，样品表面法线指向观察者 |
| `Rmse`, `Correlation` | 实测花样与计算花样的残差（以图像灰度级为单位）和相关系数 |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | 调整后的花样中心和距离（与参数的表示方式相同） |
| `DetectorX`, `DetectorY`, `DetectorZ` | 调整后的探测器中心位置（mm），即 EBSD 模拟器的 X、Y、Z |

下面的宏用当前晶体拟合所选图像，并在每张图像之后保存结果和计算花样。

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

## 全局函数

| 函数 | 说明 |
|----------|-------------|
| `ReciPro.ApiVersion` | 宏 API 版本号 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → 移除了 `STEM.HolzLayers`、`STEM.ElasticLimit` 以及 `STEM.TdsKernel` 的 `"momentum"` 选项，新增 `SpotID.SearchIncomplete`、`DifSim.PrecessionAngle`、`DifSim.PrecessionSteps`、`Crystal.GetAtoms`、`Crystal.UpdateAtom`、`DifSim.CBEDDiskInfo`、`DifSim.CBEDDiskWidth`、`DifSim.GetCBEDDiskValues`、`upAxis`、`upPlaneNormal`、`EBSD.SimulatePattern` 和 `EBSD.FitOrientation` |
| `ReciPro.Sleep(ms)` | 等待指定的毫秒数 |

---

## 另见

- [20. 宏](index.md)
- [20.2. 示例](2-examples.md)
