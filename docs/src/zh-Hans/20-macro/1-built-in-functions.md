# 内置函数

ReciPro 宏中可用的类与函数完整参考。

---

## File 类

| 函数 | 说明 |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | 显示文件夹选择对话框，返回所选路径；传入 `filename` 时改为返回包含该文件的文件夹 |
| `File.GetFileName()` | 显示文件选择对话框，返回所选路径 |
| `File.GetFileNames()` | 显示多文件选择对话框，返回路径列表 |
| `File.ReadCrystalList(filename)` | 加载晶体列表文件 (*.xml)；省略 `filename` 则打开对话框 |
| `File.ReadCrystal(filename)` | 加载 CIF/AMC 晶体文件；省略 `filename` 则打开对话框。若指定的文件无法读取，宏将报错并停止，当前晶体保持不变 |
| `File.ExportAsCIF(filename)` | 将当前晶体导出为 CIF；省略 `filename` 则打开对话框 |
| `File.ReadText(filename)` | 以 UTF-8 读取文本文件并作为字符串返回；省略 `filename` 则打开对话框。与 `Crystal.LoadCifText()` / `SaveText()` 配合使用 |
| `File.SaveText(textData, filename)` | 将文本数据保存到文件；以 UTF-8 写出 `textData`，省略 `filename` 则打开保存对话框 |

---

## Crystal 类

读取当前选中的晶体，并通过 pending 草稿创建和编辑晶体。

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 标定实测的斑点花样：由两个斑点的晶面间距（Å）及以透射斑为顶点的夹角（度），按吻合程度从好到差返回候选晶带轴，每行为 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]`（计算值）。每个候选的各项误差都在容差内，`score` 用于排序。默认 2 %、2°、10 个结果；`d3`（两个斑点之间的距离换算成的晶面间距）是可省略的核对；除非 `includeForbidden`，否则排除禁止的斑点 |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 当前晶体的粉末衍射峰，每个反射一行：`[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]`（d 单位为 Å，2θ 单位为度，强度为以最强峰 = 100 的相对值），按 d 由大到小排列；d 相同的反射共用同一峰号。`radiation` 为 `'xray'`（默认）、`'neutron'` 或 `'electron'`；`wavelengthInAng` 为 0 时 X 射线用 Cu Kα1、电子用 200 kV（中子必须给出）；范围为 2θ ≤ `twoThetaMaxDeg`（默认 120°）和 d ≥ `dMinInAng`（电子默认 0.8 Å）。强度为运动学强度，X 射线含洛伦兹-偏振因子；省略空间群禁止的反射 |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 对当前晶体的成分和密度的平整厚试样，以加速电压 `voltageKv`（5–30 kV，默认 20）、倾斜 `tiltDeg`（0–80°，默认 0）射入 `electrons` 个电子（100–20000，默认 5000）的蒙特卡罗统计（与电子轨迹窗口相同的模型），以 `[穿透深度 p50, p90, p95, 损失深度 p50, p90, p95, 损失半径 p50, p90, p95, 背散射系数, 其 95% 区间下限, 上限, 背散射电子平均能量 (keV), Kanaya–Okayama 射程]`（长度单位 nm）返回。穿透深度为每个电子的最深点；损失的 p90 为沉积在试样中能量的 90% 所在的深度（半径为距入射点的距离）。由于使用随机抽样，值每次略有不同。与 MCP 工具 `electron_trajectory` 的计算相同 |

### 创建与编辑（草稿 → Commit）

晶体在 **pending 草稿**中组装：先开始草稿，用 setter 填入数值，`Commit()` 会一次性完成全部校验 → 构建晶体 → 应用为当前晶体（与读入 CIF 文件时一样，GUI 和所有打开的模拟器都会更新）。`Commit()` 失败时会把全部校验错误汇总报告，不改变当前晶体，草稿也会保留，修正后即可再次 Commit。

| 函数 | 说明 |
|---|---|
| `Crystal.BeginCreate(name)` | 为新晶体开始草稿 |
| `Crystal.BeginEdit()` | 从当前晶体开始草稿（晶胞、空间群、原子、取向被继承） |
| `Crystal.LoadCifText(cifText)` | 从 CIF 文本（.cif 文件的内容，而非路径）开始草稿 |
| `Crystal.SetName(name)` | 重命名草稿 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 以 **Å 和度**设置晶胞参数。每次调用都重新指定整个晶胞；省略的参数由空间群约束导出（立方晶只需 `a`），与约束矛盾的明示值会报错 |
| `Crystal.SetSpaceGroup(symbol)` | 按记号设置空间群（HM 短/全记号或 Hall；空格与 `_` 被忽略）。群有多个设置时附加设置（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）— 有歧义的记号会报错并列出候选 |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 按 IT 编号（1–230）设置空间群；有多个设置时用 `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` 等）选择 |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 添加非对称单元的原子：元素符号、分数坐标、占有率（0 < occ ≤ 1，默认 1）、各向同性 B（Å²，默认 0）。等效位置、Wyckoff 记号与多重度自动导出 |
| `Crystal.ClearAtoms()` | 删除草稿中的全部原子 |
| `Crystal.Commit()` | 校验、构建并应用草稿 |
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

`Commit()` 成功后，下一次 `BeginEdit()` 以**更新后的**晶体为起点，因此更改会累积 — 按绝对值扫描时，请像上例那样在循环前读取基准值。要把 Commit 的晶体登记到晶体列表，调用 `CrystalList.Add()`。

---

## CrystalList 类

| 函数 / 属性 | 说明 |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | 获取/设置所选晶体的索引 |
| `CrystalList.SelectByName(name)` | 仅选中第一个名称完全匹配的晶体（区分大小写），并返回 True。名称为空白或找不到时，保留原选择并返回 False。 |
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
| `Dir.Euler(phi, theta, psi)` | 用欧拉角设置取向（弧度） |
| `Dir.EulerInDegree(phi, theta, psi)` | 用欧拉角设置取向（度） |
| `Dir.EulerInDeg(phi, theta, psi)` | `EulerInDegree` 的别名 |
| `Dir.Rotate(ax, ay, az, angle)` | 绕任意轴旋转（弧度） |
| `Dir.RotateInDeg(ax, ay, az, angle)` | 绕任意轴旋转（度） |
| `Dir.RotateAroundAxis(u, v, w, angle)` | 绕晶带轴 [uvw] 旋转（弧度） |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 绕晶带轴 [uvw] 旋转（度） |
| `Dir.RotateAroundPlane(h, k, l, angle)` | 绕晶面法线 (hkl) 旋转（弧度） |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 绕晶面法线 (hkl) 旋转（度） |
| `Dir.ProjectAlongPlane(h, k, l)` | 将晶面法线设为垂直于屏幕 |
| `Dir.ProjectAlongAxis(u, v, w)` | 将晶带轴设为垂直于屏幕 |
| `Dir.GetEuler()` | 获取当前取向的 Z-X-Z 欧拉角 `[phi, theta, psi]`（弧度） |
| `Dir.GetEulerInDeg()` | 获取当前取向的 Z-X-Z 欧拉角 `[phi, theta, psi]`（度） |
| `Dir.GetRotationMatrix()` | 以 9 元素数组 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` 获取当前旋转矩阵（与 `SpotID.CandidateList()` 相同的约定） |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 由旋转矩阵的 9 个元素设置取向（应用前经过校验与再正交化） |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 双倾样品台的倾转指引：把当前取向视为倾角 `tiltX`、`tiltY`（度）时的取向，返回使晶带轴 [uvw]（若 `includeEquivalent` 也包括含反演的等价轴）沿电子束的 Tilt X 和 Tilt Y，每行为 `[u, v, w, tiltX, tiltY, angle, reachable]`（角度单位为度，`reachable` 为 1 或 0），可到达的在前、近的在前。样品台设置与 TEM 样品台模拟窗口相同：`tiltXDirection` 是正的倾转 X 使电子束在晶体上移动的屏幕方向（默认 −29°；转轴与之成 90°），`tiltYPlus` 是 Tilt Y 的极性，限度默认为 ±30°（参考值） |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 在倾角限度内可到达、指数不超过 `maxIndex`（1–6）的晶带轴，按由近到远，以与 `HolderTilts` 相同的行返回（默认 20 个） |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 当前晶体的面 (i1 i2 i3) 的极点（`isPlane` 为 True，默认）或方向 [i1 i2 i3] 在以方向 [`centerU` `centerV` `centerW`]（默认 [001]）为中心的极射赤面投影中的位置，以 `[x, y, 与中心的夹角, 方位角, 上半球]` 返回。x、y 以投影外圆为单位圆（向右、向上为正），角度单位为度，方位角从右侧逆时针计（中心处为 NaN），上半球为 1（观察者一侧）或 0（另一侧，画在镜像位置）。默认 Wulff（等角），`schmidt` 为 True 时为 Schmidt（等面积）。朝上为 c 轴在图面上的投影（中心沿 c 轴时为 b 轴），与主窗口的取向无关。与 MCP 工具 `stereonet` 的计算相同 |

欧拉角在万向节位置（θ = 0 或 180°）不唯一：`Euler()` 之后的 `GetEuler()` 会再现相同的姿态，但不一定是相同的数值。要精确保存和恢复取向，请使用 `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`。完整约定见[4. 旋转几何](../4-rotation-geometry.md)。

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
| `CameraLength2` | double | 相机长度 (mm) |
| `ExcitationError` | double | 斑点半径 (nm⁻¹)：在运动学/激发误差模式下，`SpotInfo()` 导出 \|Sg\| 在此值以内的反射 |
| `SkipRendering` | bool | 仅在动力学模式（`Calc_Dynamical()`）下有效：布洛赫波计算照常进行（因此 `SpotInfo()` 有效），但不绘制衍射斑点——在此期间保存的图像中没有斑点。在运动学/仅激发误差模式下无效 |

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
| `Foot(x, y)` | 从样品向探测器所作垂线的垂足位置（mm），从图像中心起算；图像中心本身位于探测器坐标 (−x, −y)。`Foot(0, 0)` 将垂足置于图像中心 |

### 样品杆倾转与 CBED

| 函数 | 说明 |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 设置 X、Y 的绝对倾角（度）并返回实际角度对。方向和极性与 Dir.HolderTilts 相同。`linkOnly=True` 时，将当前取向与指定倾角关联，晶体保持不动。 `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 功能相同，所有角度均以弧度表示。 `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 设置会聚半角及角度步长（mrad）、起始厚度（nm）和束数。省略 endNm 时仅计算一个厚度。计算序列时，stepNm 必须能整除厚度区间。 `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | 打开电子衍射窗口并等待 CBED 计算完成。返回厚度点数并显示第一个厚度。 |
| `SelectCBEDThickness(index)` | 按从 0 开始的索引显示厚度并返回其值（nm）。 |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · 圆盘直径方向的像素数 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### 输出

| 函数 | 说明 |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. 保存包含叠加内容的显示图样，像素值为显示颜色。省略文件名时打开对话框。 |
| `SaveAsEmf(filename)` | EMF. 保存包含叠加内容的显示图样，像素值为显示颜色。文件名以 `.svg` 或 `.pdf` 结尾时保存为 SVG 或 PDF。省略文件名时打开对话框。 <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | 将当前图样保存为 PNG；省略 `filename` 则打开对话框 |
| `SpotInfo()` | 以 CSV 字符串获取衍射点数据。在动力学 SAED 计算中，φ 为出射面上的复振幅。在 PED 中，`φ_re` 为各取向平均强度的平方根，`φ_im` 为 0。 |

本例将当前晶体在厚度为 10、20、30 nm 时的显示图像分别保存为 TIFF 文件。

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

从宏驱动 [Spot ID v2](../11-spot-id-v2.md)：读入图像或斑点列表 → 检测斑点 → 标定取向 → 取回候选列表，全程无需操作窗口。`FindSpots()` 与 `Identify()` 会等处理结束后才返回，因此可以直接连续调用。

### 窗口操作

`SpotID.Open()` / `SpotID.Close()`

### 入射波种类

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 处理流程

| 函数 | 说明 |
|------|------|
| `SpotID.LoadFile(filename)` | 按 **文件 > 载入** 的方式读入文件：`.csv` 作为斑点列表读取（须先读入图像），其他扩展名作为衍射花样图像读取（dm3、dm4、mrc、ipa、tif 等支持的格式）。省略 `filename` 则打开文件选择对话框 |
| `SpotID.FindSpots()` | 在读入的图像中检测斑点并拟合（等同 **检测 & 拟合衍射点** 按钮） <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | 搜索能解释所检测斑点的取向（等同 **识别衍射点** 按钮），并返回候选数。参与检验的晶体为主窗口晶体列表中选中的那些。未读入图像、登记的斑点少于两个或未选中任何晶体时，不进行搜索而返回 0 |
| `SpotID.CandidateList()` | 以 CSV 文本返回候选取向列表 |
| `SpotID.SpotList()` | 以 CSV 文本返回观测斑点列表（列与 **衍射点信息** 中 **保存** 按钮的输出相同）。与 `File.SaveText()` 配合保存后，可用 `LoadFile()` 再次读入 |

`CandidateList()` 对每个候选返回：晶体名、Z-X-Z 欧拉角（度）、旋转矩阵的九个元素 R11–R33（晶体坐标系→实验室坐标系，作用于列向量）、残差的均方（nm⁻²），以及观测斑点与 *hkl* 指数的对应。候选按已指派斑点数降序、其次按残差升序排列。数值以 invariant culture 写出，因此小数点始终为句点。

### 属性

| 属性 | 类型 | 说明 |
|------|------|------|
| `Energy` | double | 入射线能量（X 射线与电子束为 keV，中子束为 meV） |
| `CameraLength` | double | 相机长度（mm） |
| `PixelSizeInMM` | double | 图像的像素尺寸（mm）。写入时会把像素尺寸单位切换为 mm；读取时返回换算为 mm 的值，不改变单位 <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | 图像的像素尺寸（nm⁻¹）。写入时会把单位切换为 nm⁻¹；读取时返回换算为 nm⁻¹ 的值，不改变单位 |
| `MaxNumberOfSpots` | int | `FindSpots()` 可检测的斑点数上限 |
| `NearestNeighbor` | int | 所检测斑点之间允许的最小间隔（像素） |
| `FittingRange` | double | 峰拟合所用的、每个斑点周围区域的半径（像素） |
| `AcceptableError` | double | 将观测斑点与候选衍射对应时允许的面间距相对偏差（%） |
| `IgnoreProhibitedReflections` | bool | 是否忽略运动学消光但可经多重衍射出现的衍射。对 X 射线和中子始终为 `true`；此时设置的值在入射源切回电子时生效 <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | 是否搜索多个晶粒；`False` 表示单晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` 为 `True` 时搜索的晶粒取向数上限 |
| `NumberOfDetectedSpots` | int | 已检测的斑点数（只读） |
| `NumberOfCandidates` | int | 上次 `Identify()` 找到的候选数（只读） |

---

## StructureViewer 类

从宏驱动结构查看器。3D 模型在窗口显示时构建，因此 `SaveImage()` 和 `Export3DModel()` 会在必要时先打开窗口。

| 函数 | 说明 |
|---|---|
| `StructureViewer.Open()` | 打开结构查看器窗口 |
| `StructureViewer.Close()` | 关闭结构查看器窗口 |
| `StructureViewer.SaveImage(filename)` | 将主视图渲染图像保存为 PNG（像素尺寸取窗口的 **尺寸 (宽×高)** 框）。省略 `filename` 则打开保存对话框 |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 将当前显示的结构导出为 3D 模型（与 **文件** 菜单的 **Export 3D model (3MF/STL/GLB)...** 相同）。格式由扩展名决定（`.stl` = 单色 / `.3mf` = 按元素着色 / `.glb` = 在屏幕上查看）。GLB 保留当前取向，忽略化学键增粗设置。仅 `filename` 为必需。 `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`。 宏使用打印默认值。要与 GLB 对话框一致，请指定 `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`。传入 `fixedScaleInMMperNm` > 0 可按同一比例制作多个模型。`filename` 必须以 `.stl`、`.3mf` 或 `.glb` 结尾（不会打开对话框）；返回包含三角形数和输出尺寸的信息字符串 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential 类

这三个图像模拟类共享许多成员。为避免重复，下表使用占位符：

- **`#`** ：**HRTEM**、**STEM** 与 **Potential** 共用。将 `#` 替换为 `HRTEM`、`STEM` 或 `Potential`（例如 `STEM.Simulate()`、`Potential.AccVol`）。
- **`$`** ：仅 **HRTEM** 与 **STEM** 共用。将 `$` 替换为 `HRTEM` 或 `STEM`。
- 以显式类名书写的成员（`STEM.…` / `HRTEM.…`）仅属于该类。**Potential** 类不添加自有成员；它只使用 `#` 成员。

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
| `#.NumberOfDiffractedWaves` | 衍射（布洛赫）波的指定数目 |
| `#.ImageWidth` / `#.ImageHeight` | 图像尺寸（像素） |
| `#.ImageSize(width, height)` | 设置图像尺寸（像素） |
| `#.ImageResolution` | 图像分辨率 (nm/pixel) |
| `STEM.AngularResolution` | 会聚束的角分辨率 (mrad)。该值必须大于 0 且小于 `STEM.ConvergenceAngle`。 |
| `STEM.SliceThickness` | TDS 计算的切片厚度 (nm)；仅逐入射方向使用 |
| `STEM.Method` | 计算方法：`"auto"`（默认；可用时为 `"shared_matrix"`，否则为 `"per_direction"`）、`"shared_matrix"`（共享矩阵）或 `"per_direction"`（逐入射方向）。参见[计算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)。请最先设置：当该方法不能使用 `TdsKernel` 和 `HolzBothSides` 的当前值时，会将其恢复为默认值（`"auto"` 时总是恢复） |
| `STEM.HolzLayers` | 共享矩阵：在零阶劳厄带两侧各纳入的高阶劳厄带的层数，0–8；−1（默认）为自动选择 |
| `STEM.ElasticLimit` | 共享矩阵：最大弹性散射角（mrad），从会聚半角到 523；0（默认）为自动选择（计算 EDX 元素分布图时选用更大的角度） |
| `STEM.HolzBothSides` | 仅逐入射方向使用。在衍射束基组中加入零层两侧的高阶劳厄带 (HOLZ)（true/false，默认 true）。候选束在 g → −g 下闭合并对每一对（g，−g）按两束估计重要度之和排序，由此决定各劳厄层的束数，总数约为指定的数目。束数相同时，计算时间可能比单侧基组更长。false 为单侧基组（主要是埃瓦尔德球一侧），在测试中，即使束数很多，TDS 强度也偏低百分之几。不保存 |
| `STEM.TdsKernel` | TDS 计算的探测器核：`"default"`（共享矩阵时为 `"momentum"`，逐入射方向时为 `"local"`）、`"momentum"`（仅共享矩阵；分别处理两个相干波的动量）、`"local"`（局域近似；在窄明场探测器中可能给出负的漫散射强度）或 `"midpoint"`（仅逐入射方向，实验性；将探测器环按每对束的平均动量平移）。原子位移为各向异性时，`"momentum"` 始终使用位移张量，`"local"` 遵循选项 **吸收中直接使用原子位移张量**，`"midpoint"` 对每个反射使用其方向上的 B 值。不保存 |
| `STEM.Threads` | STEM 计算使用的线程数上限（0 = 以可用逻辑处理器数为上限，默认 0）。同时运行其他计算量大的程序时，可设为正值来限制并行度。计算耗时会增加，但图像在舍入误差范围内不变。此设置不保存 |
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
| `STEM.EdxEnabled` | 启用 EDX 分布图，计算各内壳层产生的空位数。在 STEM 窗口勾选 **谱线系 (Kα, Lα…)** 还可计算特征 X 射线光子数分布图。 |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 按行返回一维 `double[]` 数组（元素个数为宽 × 高，第 0 行在最上方），包含最近一次计算中当前显示的 STEM 信号（Both、Elastic、TDS 或所选 EDX 图）的原始值（显示归一化与模糊之前）。Both、Elastic、TDS 为到达探测器的入射电子比例。`thicknessIndex` 与 `defocusIndex`（从 0 开始）按序列图像的顺序；单幅图像可省略 |
| `STEM.BasisSummary()` | 返回最近一次 STEM 计算（即 `STEM.GetImageValues` 读取的像）所用衍射束基组的摘要：束数（及要求的束数）、晶带轴及其与入射束的偏离角、各劳厄带层 l 的束数及其面内范围、中心落在探测器环内的弹性束数、探测器内最低的 HOLZ 环及其环带在基组内的束数，以及所用选项。共享矩阵时：入射方向数、求解的矩阵的个数和维数、弹性散射角上限、所含的劳厄带、第一阶劳厄带的环以及 TDS 的核 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 按行返回一维 `double[]` 数组（元素个数为宽 × 高，第 0 行在最上方），包含最近一次 HRTEM 像的原始值，即显示归一化和模糊之前、以入射束强度为 1 的相对强度。`thicknessIndex` 和 `defocusIndex`（从 0 开始）按序列图像的顺序；单幅图像可省略。若图像模拟器最近一次计算的不是 HRTEM 像，或计算尚未完成，则调用失败 |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 以英文文本返回最后一次 STEM 或 HRTEM 计算的条件：晶体（附结构标识值）、电压、请求的束数和实际束数（共享矩阵时为一个矩阵所含束数的最大值）、光学条件、厚度和欠焦值、晶体取向、散射因子和吸收模型、求解方法，以及不同于默认值的模型设置。这些是该次计算所用的条件，而不是当前的条件；如果最后一次计算是另一种类型或未完成，则调用失败。 |

### 保存图像

| 属性 / 函数 | 说明 |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | 保存为 PNG（省略 filename 时弹出对话框） |
| `#.SaveImageAsTif(filename)` | 保存为 TIFF（省略 filename 时弹出对话框） |
| `#.SaveImageAsEmf(filename)` | 指定文件名时始终保存为 EMF。若末尾没有 `.emf`，即使以 `.svg` 或 `.pdf` 结尾也会追加 `.emf`。省略文件名可在对话框中选择 EMF、SVG 或 PDF。 |
| `#.SaveIndividually` | 在系列模式下，分别保存每幅图像 (true/false) |
| `#.OverprintSymbols` | 在保存的图像上叠印晶胞 / 标签 / 比例尺 (true/false) |

---

## 全局函数

| 函数 | 说明 |
|----------|-------------|
| `ReciPro.ApiVersion` | 宏 API 版本号 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | 等待指定的毫秒数。以 `ReciPro.Sleep(ms)` 的形式调用 <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## 另见

- [20. 宏](index.md)
- [20.2. 示例](2-examples.md)
