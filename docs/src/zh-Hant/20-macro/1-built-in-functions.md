# 內建函式

ReciPro 巨集中可用的類別與函式完整參考。

---

## File 類別

省略 `filename` 時會開啟對話方塊。

| 函式 | 說明 |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | 顯示資料夾選擇對話方塊，傳回所選路徑；傳入 `filename` 時改為傳回包含該檔案的資料夾 |
| `File.GetFileName()` | 顯示檔案選擇對話方塊，傳回所選路徑 |
| `File.GetFileNames()` | 顯示多檔案選擇對話方塊，傳回路徑清單 |
| `File.ReadCrystalList(filename)` | 載入晶體清單檔 (*.xml) |
| `File.ReadCrystal(filename)` | 載入 CIF/AMC 晶體檔。若指定的檔案無法讀取，巨集會以錯誤停止 |
| `File.ExportAsCIF(filename)` | 將目前晶體匯出為 CIF |
| `File.ReadText(filename)` | 以 UTF-8 讀取文字檔並以字串傳回 |
| `File.SaveText(textData, filename)` | 將 `textData` 儲存到檔案（UTF-8） |

---

## Crystal 類別

讀取目前選取的晶體，並建立和編輯晶體。

### 讀取

| 屬性 / 函式 | 說明 |
|---|---|
| `Crystal.Name` | 晶體名稱 |
| `Crystal.ChemicalFormula` | 化學式 |
| `Crystal.Density` | 密度（g/cm³） |
| `Crystal.GetCellInAng()` | 以 `[a, b, c, alpha, beta, gamma]`（Å、度）取得晶胞參數 |
| `Crystal.SpaceGroupName` | 空間群的 Hermann–Mauguin 符號（有多個設定的群帶 `:2`、`:H` 等設定後綴） |
| `Crystal.SpaceGroupNumber` | International Tables 空間群編號（1–230） |
| `Crystal.HasPending` | 是否有開啟的 pending 草稿 |
| `Crystal.GetDSpacingInAng(h, k, l)` | (hkl) 的晶面間距（Å） |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | 兩個晶面法線的夾角（度；180 為反平行） |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | 兩個方向的夾角（度） |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | 晶面法線與方向的夾角（度；90 表示方向位於晶面內） |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | 兩個晶面的晶帶軸 `[u, v, w]`（最小整數；平行時為 `[0, 0, 0]`） |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | 包含兩個方向的晶面 `[h, k, l]` |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | 在勞厄群下等價的晶面 / 方向；個數即多重度 |
| `Crystal.GetExtinctionRule(h, k, l)` | 禁止 (hkl) 的消光規則（允許時為 `''`） |
| `Crystal.GetStructureFactor(h, k, l, source)` | 含位移參數的運動學結構因子 `[振幅, 相位（度）]`；`source` 為 `'electron'`（Å，預設）或 `'xray'`（電子數） |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 標定實測的斑點花樣：由兩個斑點的晶面間距（Å）及以透射斑為頂點的夾角（度），傳回容差內的候選晶帶軸，依 `score` 從好到差排列，每列為 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]`（計算值）。預設 2 %、2°、10 個結果；`d3`（兩個斑點之間的距離換算成的晶面間距）是可省略的核對；除非 `includeForbidden`，否則排除禁止的斑點 |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 粉末繞射峰，每個反射一列：`[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]`（d 單位為 Å，2θ 單位為度，最強峰 = 100），依 d 由大到小排列；d 相同的反射共用同一峰號。`radiation` 為 `'xray'`（預設）、`'neutron'` 或 `'electron'`；`wavelengthInAng` 為 0 時 X 射線用 Cu Kα1、電子用 200 kV（中子必須給出）；範圍為 2θ ≤ `twoThetaMaxDeg`（預設 120°）和 d ≥ `dMinInAng`（電子預設 0.8 Å）。強度為運動學強度；X 射線含勞倫茲-偏振因子，若 `anomalousDispersion` 為 `True`（預設）則還包含 f′ 與 f″；省略空間群禁止的反射 |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 對目前晶體的成分和密度的平整厚試樣，以加速電壓 `voltageKv`（5–30 kV，預設 20）、傾斜 `tiltDeg`（0–80°，預設 0）射入 `electrons` 個電子（100–20000，預設 5000）的蒙地卡羅統計（與電子軌跡視窗相同的模型），以 `[穿透深度 p50, p90, p95, 損失深度 p50, p90, p95, 損失半徑 p50, p90, p95, 背散射係數, 其 95% 區間下限, 上限, 背散射電子平均能量 (keV), Kanaya–Okayama 射程]`（長度單位 nm，p50 等為百分位數）傳回。穿透深度為每個電子的最深點；損失的 p90 為沉積在試樣中能量的 90% 所在的深度（半徑為距入射點的距離）。值每次略有不同 |
| `Crystal.GetAtoms()` | 以陣列傳回目前晶體的原子，順序與原子清單相同。各原子的項目為 `Label`、`Element`、`X`、`Y`、`Z`（分數座標）、`Occ`（佔有率）、`BIso`（B，Å²；異向性原子為等效值；0 = 未給出）、`UAniso`（`[U11, U22, U33, U12, U13, U23]`，Å²；等向性原子為 `None`）、`WyckoffLetter`、`Multiplicity`（多重度）、`SiteSymmetry`（位置對稱性）和 `EquivalentPositions`（晶胞內的全部等效位置 `[x, y, z]`）。B = 8π²U。未給出 B 時，EBSD 和動力學菊池線的計算使用 0.5 Å²，其他計算使用 0 |

### 建立與編輯（草稿 → Commit）

開始 **pending 草稿**，用 setter 填入數值，再呼叫 `Commit()`：它會完成全部驗證，並將草稿套用為目前晶體（主視窗和所有開啟的模擬器都會更新）。`Commit()` 失敗時會把全部驗證錯誤彙總回報，不做任何變更，草稿也會保留，修正後即可再次 Commit。

| 函式 | 說明 |
|---|---|
| `Crystal.BeginCreate(name)` | 為新晶體開始草稿 |
| `Crystal.BeginEdit()` | 從目前晶體開始草稿（晶胞、空間群、原子、取向被繼承） |
| `Crystal.LoadCifText(cifText)` | 從 CIF 文字（.cif 檔案的內容，而非路徑）開始草稿 |
| `Crystal.SetName(name)` | 重新命名草稿 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 以 **Å 和度**設定晶胞參數。省略的引數不會保留先前的值，而是由空間群約束導出（立方晶只需 `a`）；與約束矛盾的明示值會報錯 |
| `Crystal.SetSpaceGroup(symbol)` | 按符號設定空間群（HM 短/全符號或 Hall；空格與 `_` 被忽略）。群有多個設定時附加設定（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）— 有歧義的符號會報錯並列出候選 |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 按 IT 編號（1–230）設定空間群；有多個設定時用 `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` 等）選擇 |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 新增非對稱單元的原子：元素符號、分數座標、佔有率（0 < occ ≤ 1，預設 1）、等向性 B（Å²，預設 0）。等效位置、Wyckoff 符號與多重度自動導出 |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | 變更草稿中的一個原子。`index` 是它在 `BeginEdit()` 之後立即呼叫的 `GetAtoms()` 中的編號（從 0 開始），以 `AddAtom` 新增的原子排在其後。只變更指定的引數，單位和範圍與 `AddAtom` 相同。指定 `bIso` 後，該原子變為等向性。同一位點上的其他原子不會改變，請一併變更，使佔有率之和不超過 1。對於由 `LoadCifText` 建立的草稿，請先呼叫 `Commit()` 和 `BeginEdit()` |
| `Crystal.ClearAtoms()` | 刪除草稿中的全部原子 |
| `Crystal.Commit()` | 驗證草稿並套用為目前晶體 |
| `Crystal.Cancel()` | 捨棄草稿 |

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

下一次 `BeginEdit()` 以**更新後的**晶體為起點，因此變更會累積 — 以絕對值掃描時，請像上例那樣在迴圈前讀取基準值。要把 Commit 的晶體登錄到晶體清單，呼叫 `CrystalList.Add()`。重新設定 `CrystalList.SelectedIndex` 即可恢復為清單中的晶體。

---

## CrystalList 類別

| 函式 / 屬性 | 說明 |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | 取得/設定所選晶體的索引 |
| `CrystalList.SelectByName(name)` | 選取第一個名稱完全相符的晶體（區分大小寫，忽略首尾空格），並傳回 True。名稱空白或找不到時，保留原選取狀態並傳回 False |
| `CrystalList.Count` | 晶體清單中登錄的晶體數量 |
| `CrystalList.Add()` | 將目前晶體附加到清單 |
| `CrystalList.Replace()` | 取代所選晶體 |
| `CrystalList.Delete()` | 刪除所選晶體 |
| `CrystalList.ClearAll()` | 清空所有晶體 |
| `CrystalList.MoveUp()` | 將所選晶體上移 |
| `CrystalList.MoveDown()` | 將所選晶體下移 |

---

## Dir 類別

| 函式 | 說明 |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | 以尤拉角設定取向（弧度／度）。`Dir.EulerInDegree` 與 `EulerInDeg` 相同 |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | 繞任意軸旋轉（弧度／度） |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 繞晶帶軸 [uvw] 旋轉（弧度／度） |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 繞晶面法線 (hkl) 旋轉（弧度／度） |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | 將晶面法線設為垂直於螢幕（法線指向觀察者）。`upAxis` 是該晶面內指向螢幕上方的方向 `[u, v, w]`。省略時，若主視窗中顯示的軸在該晶面內則使用該軸，否則自動選擇。對於 EBSD 試樣，晶面取試樣表面，`upAxis` 取沿斜面向下的方向 |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | 將晶帶軸設為垂直於螢幕。`upPlaneNormal` 是法線指向螢幕上方的晶面 `[h, k, l]`。省略時，若主視窗中顯示的晶面包含該軸則使用該晶面，否則自動選擇 |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | 取得目前取向的 Z-X-Z 尤拉角 `[phi, theta, psi]`（弧度／度） |
| `Dir.GetRotationMatrix()` | 以 9 元素陣列 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` 取得目前旋轉矩陣（與 `SpotID.CandidateList()` 相同的約定） |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 由旋轉矩陣的 9 個元素設定取向（套用前經過驗證與再正交化） |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 把目前取向視為雙傾試樣台傾角 `tiltX`、`tiltY`（度）時的取向，傳回使晶帶軸 [uvw]（若 `includeEquivalent` 也包括含反演的等價軸）沿電子束的 Tilt X 和 Tilt Y，每列為 `[u, v, w, tiltX, tiltY, angle, reachable]`（角度單位為度，`reachable` 為 1 或 0），可到達的在前、近的在前。設定與 TEM 試樣台模擬視窗相同：`tiltXDirection` 是正的 傾斜X 使電子束在晶體上移動的螢幕方向（預設 −29°；轉軸與之成 90°），`tiltYPlus` 是 Tilt Y 的極性，限度預設為 ±30°（參考值） |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 在傾角限度內可到達、指數不超過 `maxIndex`（1–6）的晶帶軸，按由近到遠，以與 `HolderTilts` 相同的列傳回（預設 20 個） |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 目前晶體的面 (i1 i2 i3) 的極點（`isPlane` 為 True，預設）或方向 [i1 i2 i3] 在以方向 [`centerU` `centerV` `centerW`]（預設 [001]）為中心的極射赤面投影中的位置，以 `[x, y, 與中心的夾角, 方位角, 上半球]` 傳回。x、y 以投影外圓為單位圓（向右、向上為正），角度單位為度，方位角從右側逆時針計（中心處為 NaN），上半球為 1（觀察者一側）或 0（另一側，畫在鏡像位置）。預設 Wulff（等角），`schmidt` 為 True 時為 Schmidt（等面積）。朝上為 c 軸在圖面上的投影（中心沿 c 軸時為 b 軸），與主視窗的取向無關 |

尤拉角在 θ = 0 或 180° 時並不唯一：對於相同的取向，`GetEuler()` 傳回的數值可能與給 `Euler()` 的不同。要精確儲存與還原取向，請使用 `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`。完整約定見[4. 旋轉幾何](../4-rotation-geometry.md)。

---

## DifSim 類別

### 視窗控制

`DifSim.Open()` / `DifSim.Close()`

### 波源

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### 屬性

| 屬性 | 型別 | 說明 |
|----------|------|-------------|
| `Energy` | double | 能量（X 光與電子束為 keV，中子束為 meV） |
| `Wavelength` | double | 波長 (nm) |
| `Thickness` | double | 試樣厚度 (nm) |
| `NumberOfDiffractedWaves` | int | 布洛赫波的數目 |
| `PrecessionAngle` | double | 進動（電子）模式下進動錐面的半頂角 (mrad) |
| `PrecessionSteps` | int | 進動錐面上的束方向數。0 = 自動（預設），由進動角與厚度決定 |
| `CameraLength2` | double | 相機長度 (mm) |
| `ExcitationError` | double | 繞射點半徑 (nm⁻¹)：在運動學／激發誤差模式下，`SpotInfo()` 會匯出 \|Sg\| 在此值以內的反射 |
| `SkipRendering` | bool | 僅在動力學模式（`Calc_Dynamical()`）下有效：計算照常執行（`SpotInfo()` 仍有效），但不在螢幕上繪製繞射點。儲存的影像仍含繞射點 |

### 束模式

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### 計算模式

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### 影像設定

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `ImageResolutionInMM` | 解析度 (mm/pixel) |
| `ImageResolutionInNMinv` | 解析度 (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | 影像尺寸（像素） |
| `ImageSize(w, h)` | 設定影像尺寸 |

### 偵測器

| 屬性 | 說明 |
|----------|-------------|
| `Tau` / `TauInDeg` | 偵測器傾斜角 τ（rad / deg） |
| `Phi` / `PhiInDeg` | 偵測器旋轉軸 φ（rad / deg） |
| `Foot(x, y)` | 由試樣向偵測器所作垂線之垂足（foot）的位置（mm），從影像中心起算；影像中心本身位於偵測器座標 (−x, −y)。會取消 **固定** |

### 樣品桿傾轉與 CBED

| 函式 | 說明 |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 設定 X、Y 的絕對傾角（度）並傳回實際角度對。方向和極性與 Dir.HolderTilts 相同。`linkOnly=True` 時，將目前取向與指定傾角連結，晶體保持不動。 `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 同上，所有角度均以弧度表示。 `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 設定會聚半角及角度間距（mrad）、起始厚度（nm）和束數。省略 endNm 時僅計算一個厚度。計算序列時，stepNm 必須能整除厚度區間。 `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | 開啟電子繞射視窗並等待 CBED 計算完成。傳回厚度點數並顯示第一個厚度 |
| `SelectCBEDThickness(index)` | 依從 0 開始的索引顯示厚度並傳回其值（nm） |
| `CBEDDiskInfo()` | 以 CSV 文字傳回每個厚度下每個圓盤的平均強度和最大強度，並附指數、`d(nm)`（透射束為 `Infinity`）和 **g** 的分量。`ThicknessIndex` 是傳給 `GetCBEDDiskValues` 的編號 |
| `CBEDDiskWidth` | 圓盤直徑方向的像素數 n（2 × `convergenceMrad` / `angularStepMrad`，無條件進位） |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | 以 n × n 個值的陣列傳回一個圓盤的強度，從最上面一列開始，每列由左到右：`values[row * n + column]`。圓外的像素為 NaN。以 sin θ 計，像素間隔為 2 sin α/(n − 1)（α 為會聚半角），中心位於 (n − 1)/2，因此最外側的像素略微超出 α。 `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · 圓盤直徑方向的像素數 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

最後三項傳回 `SimulateCBED()` 的結果，請在 CBED 視窗開啟時呼叫。強度以每個方向的入射波強度為 1，是重疊圓盤相加之前的值。LACBED 時只有 000 圓盤。請先呼叫 `Source_Electron()`，再設定 `Energy`。CBED 視窗的 **弱繞射束修正** 設定也適用於巨集。

下面的巨集把鎂橄欖石 M1 位點上的部分 Mg 取代為 Fe，並儲存每種成分的圓盤強度。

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

### 輸出

省略 `filename` 時會開啟對話方塊。

| 函式 | 說明 |
|----------|-------------|
| `SaveAsTif(filename)` | 將顯示的色彩與疊加內容儲存為 TIFF 影像 |
| `SaveAsEmf(filename)` | 將顯示的圖樣與疊加內容儲存為增強型中繼檔（檔名以 `.svg` 或 `.pdf` 結尾時為 SVG 或 PDF） |
| `SaveAsPng(filename)` | 將目前圖樣儲存為 PNG |
| `RunInfo()` | 以英文文字傳回目前圖樣的條件：晶體、電壓或波長、厚度、束數、晶體取向、計算模型與偵測器幾何。`SaveAsPng` 與 `SaveAsTif` 會將相同的條件寫入檔案。在 CBED 模式下，傳回的是計算所得圓盤的條件 |
| `SpotInfo()` | 以 CSV 字串取得繞射點資料。在動力學 SAED 計算中，φ 為出射面上的複振幅。在 PED 中，`φ_re` 為各取向平均強度的平方根，`φ_im` 為 0 |

範例：將目前晶體在 10、20、30 nm 時的影像儲存為 TIFF。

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

## SpotID 類別

從巨集驅動 [Spot ID v2](../11-spot-id-v2.md)，無須操作視窗。`FindSpots()` 與 `Identify()` 會等處理結束後才返回。

### 視窗操作

`SpotID.Open()` / `SpotID.Close()`

### 入射波種類

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 處理流程

| 函式 | 說明 |
|------|------|
| `SpotID.LoadFile(filename)` | 以 **檔案 > 載入** 的方式讀入檔案：`.csv` 視為斑點清單讀取（須先讀入影像），其他副檔名則視為繞射圖樣影像讀取（dm3、dm4、mrc、ipa、tif 等支援格式）。省略 `filename` 則開啟檔案選擇對話方塊 |
| `SpotID.FindSpots()` | 在讀入的影像中偵測斑點並擬合（等同 **偵測 & 擬合繞射點** 按鈕） |
| `SpotID.Identify()` | 搜尋能解釋所偵測斑點的取向（等同 **辨識繞射點** 按鈕），並回傳候選數。參與檢驗的晶體為主視窗晶體清單中選取的那些。若未載入影像、登錄的斑點少於兩個或未選取任何晶體，則不進行搜尋並回傳 0 |
| `SpotID.CandidateList()` | 以 CSV 文字回傳候選取向清單 |
| `SpotID.SpotList()` | 以 CSV 文字回傳觀測斑點清單（欄位與 **繞射點資訊** 的 **儲存** 按鈕相同）。與 `File.SaveText()` 搭配儲存後，可用 `LoadFile()` 再次讀入 |

`CandidateList()` 對每個候選回傳：晶體名稱、Z-X-Z 尤拉角（度）、旋轉矩陣的九個元素 R11–R33（晶體座標系→實驗室座標系，作用於行向量）、殘差的均方（nm⁻²），以及觀測斑點與 *hkl* 指數的對應。候選依已指派斑點數遞減、其次依殘差遞增排列。小數點一律為句點。

### 屬性

| 屬性 | 型別 | 說明 |
|------|------|------|
| `Energy` | double | 入射線能量（X 光與電子束為 keV，中子束為 meV） |
| `CameraLength` | double | 相機長度（mm） |
| `PixelSizeInMM` | double | 影像的像素尺寸（mm）。寫入時會把像素尺寸單位切換為 mm；讀取時不會切換 |
| `PixelSizeInNMinv` | double | 影像的像素尺寸（nm⁻¹）。寫入時會把單位切換為 nm⁻¹；讀取時不會切換 |
| `MaxNumberOfSpots` | int | `FindSpots()` 可偵測的斑點數上限 |
| `NearestNeighbor` | int | 所偵測斑點之間允許的最小間隔（像素） |
| `FittingRange` | double | 峰形擬合所用、每個斑點周圍區域的半徑（像素） |
| `AcceptableError` | double | 將觀測斑點對應到候選繞射時允許的面間距相對差（%） |
| `IgnoreProhibitedReflections` | bool | 是否忽略運動學消光但可經多重繞射出現的繞射。對 X 光與中子一律為 `true`；此時設定的值會在入射源切回電子時生效 |
| `MultiGrain` | bool | 是否搜尋多個晶粒；`False` 表示單晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` 為 `True` 時搜尋的晶粒取向數上限 |
| `NumberOfDetectedSpots` | int | 已偵測的斑點數（唯讀） |
| `NumberOfCandidates` | int | 上次 `Identify()` 找到的候選數（唯讀） |
| `SearchIncomplete` | bool | 上次 `Identify()` 是否因符合的取向過多（大晶胞或較大的 `AcceptableError`）而只檢查了一部分，因此可能還有同樣符合的其他取向（唯讀） |

---

## StructureViewer 類別

`SaveImage()` 和 `Export3DModel()` 會在必要時先開啟視窗。

| 函式 | 說明 |
|---|---|
| `StructureViewer.Open()` | 開啟結構檢視器視窗 |
| `StructureViewer.Close()` | 關閉結構檢視器視窗 |
| `StructureViewer.SaveImage(filename)` | 將主檢視的算繪影像儲存為 PNG（像素尺寸取視窗的 **尺寸 (寬×高)** 方塊）。省略 `filename` 則開啟儲存對話方塊 |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 將目前顯示的結構匯出為 3D 模型，與 **檔案** 選單的 **匯出 3D 模型 (3MF/STL/GLB)...** 相同。只有 `filename` 為必填項目，其副檔名決定格式（`.stl` 為單色，`.3mf` 依元素著色，`.glb` 供螢幕檢視；不會開啟對話方塊）。GLB 保留目前的取向，忽略鍵的加粗設定。`maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`（各種格式皆同；若要與 GLB 對話方塊一致，請指定 `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`）。傳入 `fixedScaleInMMperNm` > 0 可以同一比例製作多個模型。傳回含三角形數與輸出尺寸的字串 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential 類別

這些類別共用許多成員，因此下表使用佔位符：

- **`#`** ：**HRTEM**、**STEM** 與 **Potential** 共用。將 `#` 替換為類別名稱（例如 `STEM.Simulate()`、`Potential.AccVol`）。
- **`$`** ：僅 **HRTEM** 與 **STEM** 共用。
- 以明確類別名稱書寫的成員（`STEM.…` / `HRTEM.…`）僅屬於該類別。**Potential** 沒有自有成員。

### 視窗控制

| 函式 | 說明 |
|----------|-------------|
| `#.Open()` | 開啟 HRTEM/STEM 模擬器視窗 |
| `#.Close()` | 關閉 HRTEM/STEM 模擬器視窗 |
| `#.Simulate()` | 以目前設定執行模擬；STEM 計算仍在進行時報錯 |

### 顯微鏡 / 光學

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `#.AccVol` | 加速電壓 (kV) |
| `$.Thickness` | 試樣厚度 (nm) |
| `$.Defocus` | 散焦 (nm) |
| `$.Cs` | 球面像差 Cs (mm) |
| `$.Cc` | 色像差 Cc (mm) |
| `$.DeltaV` | 能量展寬 ΔV，FWHM (eV) |
| `$.Scherzer` | Scherzer 散焦（nm，僅讀取） |
| `STEM.ConvergenceAngle` | 會聚半角 (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | 環形偵測器的內/外半角 (mrad) |
| `STEM.EffectiveSourceSize` | 有效源尺寸，FWHM (pm) |
| `HRTEM.Beta` | 照明半角 β（弧度） |
| `HRTEM.ApertureSemiangle` | 物鏡光圈半角（弧度） |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | 物鏡光圈位移（弧度） |
| `HRTEM.OpenAperture` | 物鏡光圈全開 (true/false) |
| `HRTEM.PointResolution` | 點解析度 0.66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup>（nm，唯讀；Cs = 0 時為 NaN） |
| `HRTEM.InformationLimit` | 資訊極限 √(πλΔ/2)，即時間相干包絡降到 e<sup>−2</sup> 處（nm，唯讀；Δ 是由 Cc 與 ΔV 得到的焦距展寬；其中之一為 0 時為 NaN） |

### 模擬屬性

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | 繞射（布洛赫）波的指定數目（STEM 的 `"shared_matrix"` 不使用） |
| `#.ImageWidth` / `#.ImageHeight` | 影像尺寸（像素） |
| `#.ImageSize(width, height)` | 設定影像尺寸（像素） |
| `#.ImageResolution` | 影像解析度 (nm/pixel) |
| `STEM.AngularResolution` | 會聚束的角解析度 (mrad)。0（預設）為自動；指定數值時須為 0.001–1，且小於 `STEM.ConvergenceAngle`。各設定的作用請參閱 [STEM 模擬](../9-hrtem-stem-simulator/2-stem-simulation.md)的 **角解析度** |
| `STEM.SliceThickness` | TDS 計算的切片厚度 (nm)；僅逐入射方向使用 |
| `STEM.Method` | 計算方法：`"auto"`（預設；使用 `"shared_matrix"`，若設定了只有 `"per_direction"` 才有的選項，則使用 `"per_direction"`）、`"shared_matrix"`（共用矩陣）或 `"per_direction"`（逐入射方向）。參見[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)。請最先設定：當該方法無法使用 `TdsKernel` 與 `HolzBothSides` 的目前值時，會將其恢復為預設值（`"auto"` 時總是恢復） |
| `STEM.HolzBothSides` | 僅逐入射方向使用。在繞射束基組中加入零層兩側的高階勞厄帶 (HOLZ)（true/false，預設 true）。請參閱[逐入射方向模式的選束方式](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis)。false 為主要只取厄瓦爾德球一側，在測試中，即使束數很多，TDS 強度也偏低百分之幾。不儲存 |
| `STEM.TdsKernel` | 僅逐入射方向使用。TDS 計算的偵測器核：`"default"`（與 `"local"` 相同）、`"local"`（局域近似；在窄明場偵測器中可能給出負的漫散射強度）或 `"midpoint"`（實驗性；將偵測器環按每對束的平均動量平移）。原子位移為異向性時，`"local"` 遵循選項 **吸收中直接使用原子位移張量**，`"midpoint"` 對每個反射使用其方向上的 B 值。不儲存 |
| `STEM.Threads` | STEM 計算的執行緒數上限（0 為預設，即可用的邏輯處理器數目）。例如同時執行其他耗用大量資源的程式時，可設為正值；影像不變（容許捨入誤差）。不儲存 |
| `HRTEM.Mode_LinearImage()` | 使用線性成像（準同調）模型 |
| `HRTEM.Mode_TCC()` | 使用 TCC（透射交叉係數）模型 |

### 單幅 / 系列影像模式

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `$.SingleImageMode()` | 切換到單幅影像模式 |
| `$.SerialImageMode(withThickness, withDefocus)` | 切換到系列影像模式 |
| `$.SerialImageThicknessStart` / `Step` / `Num` | 系列厚度：起始 (nm) / 步長 (nm) / 數目 |
| `$.SerialImageDefocusStart` / `Step` / `Num` | 系列散焦：起始 (nm) / 步長 (nm) / 數目 |

### 影像屬性

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `#.UnitCellVisible` | 顯示晶胞 (true/false) |
| `#.LabelVisible` | 顯示影像標籤 (true/false) |
| `#.LabelSize` | 標籤字型大小 |
| `#.ScaleBarVisible` | 顯示比例尺 (true/false) |
| `#.ScaleBarLength` | 比例尺長度 (nm) |
| `#.GaussianBlurEnabled` | 套用高斯模糊 (true/false) |
| `#.GaussianBlurFWHM` | 高斯模糊的 FWHM (pm) |
| `STEM.DisplayBoth()` | 同時顯示彈性與 TDS 分量 |
| `STEM.DisplayElastic()` | 僅顯示彈性分量 |
| `STEM.DisplayTDS()` | 僅顯示 TDS（非彈性）分量 |
| `STEM.EdxEnabled` | 計算 EDX 分布圖（各內殼層產生的空位數）。在 STEM 視窗勾選 **譜線系 (Kα, Lα…)** 也可計算特性 X 射線光子數分布圖 |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 傳回上次計算中目前顯示的 STEM 訊號（兩者、彈性、TDS 或所選的 EDX 分布圖）在顯示正規化與模糊處理前的數值。傳回值為一維陣列，逐列排列，共寬 × 高個元素，第 0 列在最上方。「兩者」、「彈性」和 TDS 的數值表示入射電子中到達偵測器的比例。`thicknessIndex` 和 `defocusIndex` 依影像序列的順序從 0 起算，單張影像可省略 |
| `STEM.BasisSummary()` | 傳回最近一次 STEM 計算所用繞射束基組的摘要。逐入射方向時：束數（要求的束數與實際束數）、晶帶軸及其與入射束的偏離角、各勞厄帶層 l 的束數及其面內範圍、中心落在偵測器環內的彈性束數、偵測器內最低的 HOLZ 環及其在基組內的束數，以及所用選項。共用矩陣時：原子層的層數與週期、實際計算了晶體中的波的入射方向個數與間隔，以及熱振動受到限制的原子 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 以與 `STEM.GetImageValues` 相同的形式，傳回最近一次 HRTEM 影像的數值（以入射束強度為 1）。若最近一次計算的不是 HRTEM 影像，或計算尚未完成，呼叫就會失敗 |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 以文字傳回最後一次 STEM 或 HRTEM 計算所用的條件（而非目前的設定）：晶體（附結構識別值）、電壓、要求的束數與實際束數（共用矩陣時不列出）、光學條件、厚度與散焦值、晶體取向、散射因子與吸收模型、求解方法，以及不同於預設值的模型設定。如果最後一次計算是另一種類型或未完成，則呼叫會失敗 |

### 儲存影像

| 屬性 / 函式 | 說明 |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | 儲存為 PNG（省略 filename 時彈出對話方塊） |
| `#.SaveImageAsTif(filename)` | 儲存為 TIFF（省略 filename 時彈出對話方塊） |
| `#.SaveImageAsEmf(filename)` | 指定檔名時一律儲存為 EMF；若結尾沒有 `.emf`，即使以 `.svg` 或 `.pdf` 結尾也會附加。省略檔名可在對話方塊中選擇 EMF、SVG 或 PDF |
| `#.SaveIndividually` | 在系列模式下，分別儲存每幅影像 (true/false) |
| `#.OverprintSymbols` | 在儲存的影像上疊印晶胞 / 標籤 / 比例尺 (true/false) |

---

## EBSD 類別

求出目前晶體與實測 EBSD 圖樣最吻合的取向，並計算目前取向的圖樣。求取向的方法與[由實測 EBSD 圖樣求取向](4-ai-mcp.md#ebsd-image)相同。可用的影像、判定的意義，以及僅憑一張圖樣不一定能發現的錯誤（物相、傾角、左右翻轉），請參閱該處。

| 函式 | 說明 |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | 傳回與圖樣吻合的取向。`voltageKv` 及其後的引數可以省略。如果晶體、電壓或試樣傾角與上一次呼叫不同，會先計算主圖樣（1–2 分鐘）；因此以許多影像比較多種物相時，請把物相放在外層迴圈 |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | 計算目前晶體在目前取向下的圖樣，並儲存為 `.tif`（32 位元計算值）、`.csv`（計算值）或 `.png`（供檢視，已扣除平滑的背景，灰階依每幅影像自動調整）。取向是晶體相對於試樣的取向，不要加上試樣傾角。`width` 和 `height` 是偵測器的像素數（32–2048）。數值包含平滑的背景，單位任意，只能在以相同引數計算的同一晶體的不同取向之間比較。電子到達不了的像素為 0。其他引數以及主圖樣所需的時間與 `FitOrientation` 相同 |

| 引數 | 說明 |
|----------|-------------|
| `filename` | 圖樣的影像檔案 |
| `pixelSizeInMM` | 偵測器上每個像素的大小（mm）：偵測器寬度 ÷ 影像寬度。像素合併（binning）後的影像，此值較大 |
| `patternCenterX`, `patternCenterY` | 圖樣中心。從影像左邊和**上邊**量起的位置，以占影像寬度和高度的比例表示。如果 EBSD 軟體從下邊量起，請給 1 − y |
| `distanceInMM` | 試樣到偵測器的距離（mm） |
| `voltageKv` | 加速電壓（kV，預設 20） |
| `sampleTiltDeg` | 試樣傾角（度，預設 −70）。通常朝偵測器傾斜 70° 時為 −70 |
| `detectorTiltDeg` | 偵測器相對於水平面的傾角（度，預設 90 = 垂直） |
| `flipLeftRight` | 與從偵測器看向試樣的方向相比，影像左右翻轉時為 `True`（預設 `False`） |
| `refineDetector` | 是否同時調整偵測器位置（預設 `True`）。此時耗時約為原來的 10 倍；若有多張在相同幾何條件下拍攝的影像，可先用一張影像求出偵測器位置，再將所得數值與 `False` 用於其餘影像 |
| `maskRadius`, `maskColumn`, `maskRow` | 只使用圓內部分時，圓的半徑和中心（像素，左上角像素為 0, 0）。半徑為 0（預設）時使用整幅影像。省略中心時取影像中央 |
| `figureFilename` | 儲存實測圖樣與擬合圖樣並排圖的 PNG 檔案。從第二個候選起，在副檔名前加上 `_2`、`_3`、…。以前呼叫留下的檔案不會刪除，本次的圖請用 `FigurePaths` 確認。省略時不儲存 |

| 傳回值的項目 | 說明 |
|----------|-------------|
| `Status` | 判定：`"found"`、`"ambiguous"` 或 `"not_found"` |
| `Warning` | 表示注意事項的代碼，有多個時為以 `"; "` 分隔的一個字串（沒有時為空）：`"EBSD_ORIENTATION_AMBIGUOUS"` = 另有取向幾乎同樣吻合，`"EBSD_FIT_NOT_CLEAR"` = 吻合得不夠明顯，`"EBSD_DETECTOR_AT_LIMIT"` = 偵測器位置已達調整範圍的邊界，`"IMAGE_SATURATED"` = 影像可能已飽和 |
| `PatternWidth`, `PatternHeight` | 影像的寬度和高度（像素） |
| `FigurePaths` | 已儲存的圖的檔案（依 `Candidates` 的順序） |
| `Candidates` | 候選取向的陣列（依吻合程度由好到差排列；`"not_found"` 時為空）。每個候選包含下列項目 |
| `Rotation` | 旋轉矩陣的 9 個元素（晶體座標系 → 試樣座標系）。傳給 `Dir.SetRotationMatrix()` 後，EBSD 模擬器會顯示該取向的圖樣（需先在其中計算該晶體的主圖樣，並設定相同的試樣傾角和偵測器條件）。此時在主視窗中，試樣表面法線指向觀察者 |
| `Rmse`, `Correlation` | 實測圖樣與計算圖樣的殘差（以影像灰階為單位）和相關係數 |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | 調整後的圖樣中心和距離（與引數的表示方式相同） |
| `DetectorX`, `DetectorY`, `DetectorZ` | 調整後的偵測器中心位置（mm），即 EBSD 模擬器的 X、Y、Z |

下面的巨集以目前晶體擬合所選影像，並在每張影像之後儲存結果和計算圖樣。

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

## 全域函式

| 函式 | 說明 |
|----------|-------------|
| `ReciPro.ApiVersion` | 巨集 API 版本號 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → 移除了 `STEM.HolzLayers`、`STEM.ElasticLimit` 以及 `STEM.TdsKernel` 的 `"momentum"` 選項，新增 `SpotID.SearchIncomplete`、`DifSim.PrecessionAngle`、`DifSim.PrecessionSteps`、`Crystal.GetAtoms`、`Crystal.UpdateAtom`、`DifSim.CBEDDiskInfo`、`DifSim.CBEDDiskWidth`、`DifSim.GetCBEDDiskValues`、`upAxis`、`upPlaneNormal`、`EBSD.SimulatePattern` 與 `EBSD.FitOrientation` |
| `ReciPro.Sleep(ms)` | 等待指定的毫秒數 |

---

## 另請參閱

- [20. 巨集](index.md)
- [20.2. 範例](2-examples.md)
