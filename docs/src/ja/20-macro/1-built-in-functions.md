# 組み込み関数一覧

ReciProマクロで使用可能な組み込みクラスと関数の一覧です。

---

## File クラス

`filename` を省略すると、ダイアログを開きます。

| 関数 | 説明 |
|------|------|
| `File.GetDirectoryPath(filename)` | フォルダ選択ダイアログで選んだフォルダのパスを返す。`filename` を渡すと、そのファイルを含むフォルダを返す |
| `File.GetFileName()` | ファイル選択ダイアログで選んだファイルのパスを返す |
| `File.GetFileNames()` | 複数ファイル選択ダイアログで選んだファイルパスのリストを返す |
| `File.ReadCrystalList(filename)` | 結晶リストファイル (*.xml) を読み込み |
| `File.ReadCrystal(filename)` | CIF/AMC形式の結晶ファイルを読み込み。指定したファイルを読めなければ、エラーでマクロを止める |
| `File.ExportAsCIF(filename)` | 現在選択中の結晶をCIF形式で保存 |
| `File.ReadText(filename)` | テキストファイルを UTF-8 で読み、文字列として返す |
| `File.SaveText(textData, filename)` | `textData` を UTF-8 でファイルに保存 |

---

## Crystal クラス

現在選択中の結晶の情報を読み取り、結晶を作成・編集します。

### 読み取り

| プロパティ / 関数 | 説明 |
|---|---|
| `Crystal.Name` | 結晶名 |
| `Crystal.ChemicalFormula` | 化学式 |
| `Crystal.Density` | 密度（g/cm³） |
| `Crystal.GetCellInAng()` | 格子定数を `[a, b, c, alpha, beta, gamma]`（Å・度）で取得 |
| `Crystal.SpaceGroupName` | 空間群の Hermann–Mauguin 記号（複数設定がある群では `:2`、`:H` などの設定サフィックス付き） |
| `Crystal.SpaceGroupNumber` | International Tables の空間群番号（1–230） |
| `Crystal.HasPending` | 未確定の編集用データがあるか |
| `Crystal.GetDSpacingInAng(h, k, l)` | (hkl) の面間隔 (Å) |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | 2 つの面の法線のなす角 (度。180 は反平行) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | 2 つの方向のなす角 (度) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | 面の法線と方向のなす角 (度。90 なら方向は面の中) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | 2 つの面の晶帯軸 `[u, v, w]` (最小の整数。平行なら `[0, 0, 0]`) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | 2 つの方向を含む面 `[h, k, l]` |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | ラウエ群の対称操作で等価な面または方向の一覧（その個数が多重度） |
| `Crystal.GetExtinctionRule(h, k, l)` | (hkl) を禁制にする消滅則 (許されれば `''`) |
| `Crystal.GetStructureFactor(h, k, l, source)` | 変位パラメータを含む運動学の構造因子 `[振幅, 位相 (度)]`。`source` は `'electron'` (Å、既定) か `'xray'` (電子の数) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 実測した回折図形の指数付け。2 つの回折スポットの面間隔 (Å) と、透過スポットを頂点とするなす角 (度) から、許容誤差内の晶帯軸の候補を `score` のよい順に、行 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (面間隔と角度は計算値) で返す。既定は許容誤差 2 % と 2°、最大 10 件。`d3` (2 つのスポット間の距離を面間隔に換算した値) を指定すると、照合に加える。禁制反射は `includeForbidden` が True のときだけ含める |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 粉末回折のピークを、反射ごとの行 `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d は Å、2θ は度、強度は最強のピークを 100 とした相対値) で、d の大きい順に返す。d が等しい反射は同じピーク番号になる。`radiation` は `'xray'` (既定)・`'neutron'`・`'electron'`。`wavelengthInAng` が 0 なら、X 線は Cu Kα1、電子線は 200 kV の波長を使う (中性子線では指定が必要)。範囲は 2θ ≤ `twoThetaMaxDeg` (既定 120°) かつ d ≥ `dMinInAng` (電子線の既定は 0.8 Å)。強度は運動学的で、X 線ではローレンツ・偏光因子と、`anomalousDispersion` が `True` (既定) なら f′・f″ を含む。空間群で禁制の反射は除く |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 選択中の結晶の組成・密度をもつ、平坦で十分に厚い試料での電子飛程のモンテカルロ計算 (電子飛程シミュレータと同じモデル)。加速電圧 `voltageKv` (5〜30 kV、既定 20)、試料の傾斜角 `tiltDeg` (0〜80°、既定 0)、入射電子数 `electrons` (100〜20000、既定 5000) を指定する。戻り値は `[侵入深さ p50, p90, p95, 損失の深さ p50, p90, p95, 損失の半径 p50, p90, p95, 後方散乱係数, その 95% 区間の下, 上, 後方散乱電子の平均エネルギー (keV), Kanaya–Okayama の到達範囲]` (長さは nm、p50 などはパーセンタイル)。侵入深さは各電子が到達した最大深さ。損失の p90 は、試料に付与されたエネルギーの 90 % が含まれる深さ、または入射点からの半径。値は実行ごとに少し揺れる |
| `Crystal.GetAtoms()` | 現在の結晶の原子を、原子リストの順に並べた配列で返す。各原子の項目は `Label`、`Element`、`X`・`Y`・`Z` (分率座標)、`Occ` (占有率)、`BIso` (B、Å²。異方性の原子では等価な値。0 = 値なし)、`UAniso` (`[U11, U22, U33, U12, U13, U23]`、Å²。等方性の原子では `None`)、`WyckoffLetter`、`Multiplicity` (多重度)、`SiteSymmetry` (サイト対称性)、`EquivalentPositions` (単位胞の中のすべての等価位置 `[x, y, z]`)。B = 8π²U。B の値が無いとき、EBSD と動力学的な菊池線の計算では 0.5 Å²、ほかの計算では 0 を使う |

### 結晶の作成・編集（Commit で確定）

編集用データを作成し、各設定関数で値を指定してから `Commit()` を呼ぶと、内容を検証し、現在の結晶として適用します (メインウィンドウと表示中のシミュレータも更新されます)。`Commit()` に失敗すると、検出されたエラーがまとめて表示されます。現在の結晶は変更されず、編集用データも残るので、値を修正して再度 `Commit()` を呼び出せます。

| 関数 | 説明 |
|---|---|
| `Crystal.BeginCreate(name)` | 新しい結晶の編集用データを作成 |
| `Crystal.BeginEdit()` | 現在の結晶の格子定数・空間群・原子・方位を引き継いで編集用データを作成 |
| `Crystal.LoadCifText(cifText)` | CIF テキスト（.cif ファイルの中身。パスではない）から編集用データを作成 |
| `Crystal.SetName(name)` | 編集用データの結晶名を変更 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 格子定数を **Å・度**で設定。省略した引数は、以前の値を引き継がず、空間群の制約から導出される（立方晶なら `a` だけでよい）。明示値が制約と矛盾するとエラー |
| `Crystal.SetSpaceGroup(symbol)` | 空間群を記号で設定（Hermann–Mauguin 記号の短縮形・完全形、または Hall 記号。空白と `_` は無視）。複数の設定がある空間群では、記号の末尾に設定を指定する（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）。一意に決められない場合は、候補の一覧を示すエラーになる |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 空間群を IT 番号（1–230）で設定。複数設定がある場合は `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` など）で選ぶ |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 非対称単位の原子を追加: 元素記号・分率座標・占有率（0 < occ ≤ 1、既定 1）・等方性 B（Å²、既定 0）。等価位置・Wyckoff 記号・多重度は自動導出 |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | 編集用データの原子 1 つを変更。`index` は `BeginEdit()` 直後の `GetAtoms()` での番号 (0 から)。`AddAtom` で足した原子はその後に続く。指定した引数だけが変わる。単位と範囲は `AddAtom` と同じ。`bIso` を指定した原子は等方性になる。同じサイトのほかの原子は変わらないので、占有率の和が 1 を超えないように合わせて変える。`LoadCifText` で作った編集用データでは、先に `Commit()` と `BeginEdit()` を呼ぶ |
| `Crystal.ClearAtoms()` | 編集用データからすべての原子を削除 |
| `Crystal.Commit()` | 編集用データを検証し、現在の結晶として適用 |
| `Crystal.Cancel()` | 編集用データを破棄 |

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

次の `BeginEdit()` は**更新後の**結晶から始まるので、変更は累積します。同じ値を基準に変化させるときは、上の例のようにループの前に基準値を取得してください。確定した結晶を結晶リストに登録するには `CrystalList.Add()` を呼びます。`CrystalList.SelectedIndex` を設定し直すと、リストにある結晶に戻ります。

---

## CrystalList クラス

| 関数/プロパティ | 説明 |
|----------------|------|
| `CrystalList.SelectedIndex` | 選択中の結晶のインデックス（取得/設定） |
| `CrystalList.SelectByName(name)` | 名前が完全一致する（大文字・小文字も区別。前後の空白は無視）先頭の 1 件を選び、True を返す。該当しない名前や空の名前では、選択を変えずに False を返す |
| `CrystalList.Count` | 結晶リストに登録されている結晶の数 |
| `CrystalList.Add()` | 現在の結晶をリスト末尾に追加 |
| `CrystalList.Replace()` | 選択中の結晶を現在の結晶で置換 |
| `CrystalList.Delete()` | 選択中の結晶を削除 |
| `CrystalList.ClearAll()` | すべての結晶を削除 |
| `CrystalList.MoveUp()` | 選択中の結晶を上に移動 |
| `CrystalList.MoveDown()` | 選択中の結晶を下に移動 |

---

## Dir クラス

| 関数 | 説明 |
|------|------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | オイラー角で方位を設定（ラジアン / 度）。`Dir.EulerInDegree` は `EulerInDeg` と同じ |
| `Dir.Rotate(axis_x, axis_y, axis_z, angle)` / `Dir.RotateInDeg(axis_x, axis_y, axis_z, angle)` | 任意軸周りに回転（ラジアン / 度） |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 晶帯軸 [uvw] 周りに回転（ラジアン / 度） |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 結晶面 (hkl) 法線周りに回転（ラジアン / 度） |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | 結晶面 (hkl) の法線をスクリーン垂直方向に設定 (法線は手前向き)。`upAxis` は、この面の中の方向 `[u, v, w]` のうちスクリーンの上に向けるもの。省略すると、メインウィンドウに表示中の軸が面の中にあればその軸、なければ自動で決まる。EBSD の試料では、面に試料表面を、`upAxis` に斜面を下る方向を指定する |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | 晶帯軸 [uvw] をスクリーン垂直方向に設定。`upPlaneNormal` は、法線をスクリーンの上に向ける面 `[h, k, l]`。省略すると、メインウィンドウに表示中の面が軸を含めばその面、含まなければ自動で決まる |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | 現在の方位を Z-X-Z オイラー角 `[phi, theta, psi]`（ラジアン / 度）で取得 |
| `Dir.GetRotationMatrix()` | 現在の回転行列を 9 要素配列 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` で取得（`SpotID.CandidateList()` と同じ規約） |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 回転行列の 9 要素から方位を設定（検証と再直交化を経て適用） |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 二軸傾斜ホルダーで、晶帯軸 [uvw] を入射ビームに平行にする Tilt X と Tilt Y を求める。現在の方位を、傾斜角 `tiltX`・`tiltY` (度) のときの方位とみなす。`includeEquivalent` が True なら、反転を含む等価な晶帯軸も調べる。戻り値は行 `[u, v, w, tiltX, tiltY, angle, reachable]` (角度は度、`reachable` は傾斜範囲内なら 1、範囲外なら 0) で、範囲内の候補を先に、現在の入射方向に近い順に並べる。設定は TEMホルダーシミュレーションと同じで、`tiltXDirection` は Tilt X を正方向に変えたとき、結晶に対するビームの向きが画面上で変化する方向 (既定 −29°。回転の軸はそこから 90°)、`tiltYPlus` は Tilt Y の極性、限界は既定で ±30° (目安) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 指数の絶対値が `maxIndex` (1〜6) 以下で、傾斜範囲内で入射ビームに平行にできる晶帯軸を、現在の入射方向に近い順に `HolderTilts` と同じ形式で返す（既定の上限は 20 件） |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 選択中の結晶の面 (i1 i2 i3) の極（`isPlane` が True、既定）または方向 [i1 i2 i3]（False）の、方向 [`centerU` `centerV` `centerW`]（既定 [001]）を中心とするステレオ投影上の位置を求める。戻り値は `[x, y, 中心からの角度, 方位角, 上半球]`。x・y は投影の外周を単位円とする座標 (右・上が正)、角度は度、方位角は右から反時計回り (中心では NaN)、上半球は 1 (観察者側の半球) か 0 (反対側の半球。投影面に対して鏡映した位置に表示)。既定は Wulff (等角)、`schmidt` が True なら Schmidt (等積)。上は c 軸を図の面に射影した向き (中心が c 軸なら b 軸) で、メインウィンドウの方位にはよらない |

θ = 0° または 180° では、同じ方位を表すオイラー角の組が複数あるので、`GetEuler()` は `Euler()` で入力した角度とは異なる値を返すことがあります。方位を正確に保存・復元するには `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` を使ってください。規約の詳細は[回転ジオメトリ](../4-rotation-geometry.md)を参照してください。

---

## DifSim クラス

### ウィンドウ制御

`DifSim.Open()` / `DifSim.Close()`

### 波源の設定

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### プロパティ

| プロパティ | 型 | 説明 |
|-----------|-----|------|
| `DifSim.Energy` | double | エネルギー（X線・電子線は keV、中性子線は meV） |
| `DifSim.Wavelength` | double | 波長 (nm) |
| `DifSim.Thickness` | double | 試料厚さ (nm) |
| `DifSim.NumberOfDiffractedWaves` | int | ブロッホ波の数 |
| `DifSim.PrecessionAngle` | double | 歳差 (電子) の歳差コーンの半頂角 (mrad) |
| `DifSim.PrecessionSteps` | int | 歳差コーン上のビームの方向の数。0 = 自動（既定。歳差角と試料厚さから決める） |
| `DifSim.CameraLength2` | double | カメラ長 (mm) |
| `DifSim.ExcitationError` | double | スポット半径 (nm⁻¹)。運動学/励起誤差モードの `SpotInfo()` は \|Sg\| がこの値以内の反射を出力する |
| `DifSim.SkipRendering` | bool | 動力学モード (`Calc_Dynamical()`) でのみ有効。計算は行うが（`SpotInfo()` は使える）、スポットは描画しない（この間に保存した画像にも写らない） |

### 入射ビームモード

`DifSim.Beam_Parallel()`（平行） / `DifSim.Beam_PrecessionXray()`（X線歳差） / `DifSim.Beam_PrecessionElectron()`（電子線歳差、PED） / `DifSim.Beam_Convergence()`（収束、CBED）

### 計算モード

`DifSim.Calc_Excitation()`（励起誤差のみ） / `DifSim.Calc_Kinematical()`（運動学的） / `DifSim.Calc_Dynamical()`（動力学的）

### 画像設定

| プロパティ/関数 | 説明 |
|----------------|------|
| `DifSim.ImageResolutionInMM` | 解像度 (mm/pixel) |
| `DifSim.ImageResolutionInNMinv` | 解像度 (nm⁻¹/pixel) |
| `DifSim.ImageWidth` / `ImageHeight` | 画像サイズ (pixel) |
| `DifSim.ImageSize(w, h)` | 画像サイズを設定 |

### 検出器パラメータ

| プロパティ | 説明 |
|-----------|------|
| `DifSim.Tau` / `TauInDeg` | 検出器傾斜角 τ（ラジアン/度） |
| `DifSim.Phi` / `PhiInDeg` | 検出器回転軸方向 φ（ラジアン/度） |
| `DifSim.Foot(x, y)` | 試料から検出器に下ろした垂線の足 (Foot) の、画像中心から見た位置 (mm)。画像中心そのものは検出器座標の (−x, −y) にある。**中心を固定** はオフになる |

### ホルダー傾斜と CBED

| 関数 | 説明 |
|------|------|
| `DifSim.SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | X・Y の絶対傾斜角（度）を設定し、適用した角度の組を返す。方向と極性は Dir.HolderTilts と共通。`linkOnly=True` では結晶を回さず、現在の方位を指定した傾斜に対応付ける。`tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `DifSim.SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 同じ操作で、角度をすべてラジアンで扱う。`tiltXDirection=-29*math.pi/180` |
| `DifSim.SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 収束半角と角度刻み（mrad）、最初の厚さ（nm）、ビーム数を設定する。endNm を省略すると、厚さは 1 つだけ。厚さシリーズでは、範囲を等分できる刻み幅を stepNm に指定する。`beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `DifSim.SimulateCBED()` | 回折シミュレータを開いて CBED を計算し、完了すると厚さの個数を返す。画面には最初の厚さの図形を表示する |
| `DifSim.SelectCBEDThickness(index)` | 0 から始まる番号で表示する厚さを選び、その値（nm）を返す |
| `DifSim.CBEDDiskInfo()` | 各厚さ・各ディスクの平均強度と最大強度を、CSV のテキストで返す。指数・`d(nm)` (透過波では `Infinity`)・**g** の成分も付く。`ThicknessIndex` は `GetCBEDDiskValues` に渡す番号 |
| `DifSim.CBEDDiskWidth` | ディスクの直径に相当するピクセル数 n (2 × `convergenceMrad` / `angularStepMrad` を切り上げた整数) |
| `DifSim.GetCBEDDiskValues(h, k, l, thicknessIndex)` | 1 つのディスクの強度を n × n 個の値の配列で返す。並びは上の行から、各行は左から右で、`values[row * n + column]`。円の外は NaN。sin θ で測ったピクセルの間隔は 2 sin α/(n − 1) (α は収束半角)、中心は (n − 1)/2 なので、いちばん外側のピクセルは α をわずかに超える。`thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · CBED ディスクの直径に相当するピクセル数 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

最後の 3 つは `SimulateCBED()` の結果を返します。CBED ウィンドウを開いたまま呼んでください。強度は、各方向の入射波の強度を 1 とした値で、重なったディスクを足し合わせる前のものです。LACBED で得られるのは 000 のディスクだけです。`Energy` は `Source_Electron()` の後に設定してください。CBED ウィンドウの **弱い回折波の補正** の設定は、マクロの計算にも使われます。

次のマクロは、苦土かんらん石 (forsterite) の M1 サイトの Mg の一部を Fe に置き換え、組成ごとにディスクの強度を保存します。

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

### 出力

`filename` を省略すると、ダイアログを開きます。

| 関数 | 説明 |
|------|------|
| `DifSim.SaveAsTif(filename)` | 重ね描きを含む表示像を、画面の色のまま TIFF で保存 |
| `DifSim.SaveAsEmf(filename)` | 重ね描きを含む表示像を拡張メタファイル（EMF）で保存（`.svg`・`.pdf` で終わる名前なら SVG・PDF） |
| `DifSim.SaveAsPng(filename)` | 現在の回折パターンを PNG で保存 |
| `DifSim.RunInfo()` | 表示中の回折パターンの条件を英語の文字列で返す。結晶、加速電圧または波長、厚さ、ビーム数、結晶方位、計算モデル、検出器の配置。`SaveAsPng` と `SaveAsTif` は、同じ内容をファイルに記録する。CBED では、計算したディスクの条件 |
| `DifSim.SpotInfo()` | スポット情報を CSV 形式の文字列で取得。SAED の動力学計算では φ は出射面での回折波の複素振幅。PED では `φ_re` は方位平均した強度の平方根、`φ_im` は 0 |

現在の結晶について、厚さ 10、20、30 nm の表示像を TIFF で保存する例:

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

## SpotID クラス

[Spot ID v2](../11-spot-id-v2.md) を、ウィンドウを操作せずにマクロから実行します。`FindSpots()` と `Identify()` は、処理が完了してから戻ります。

### ウィンドウ操作

`SpotID.Open()` / `SpotID.Close()`

### 入射波の種類

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 処理の流れ

| 関数 | 説明 |
|------|------|
| `SpotID.LoadFile(filename)` | **ファイル > 開く** と同じ動作でファイルを読み込む。`.csv` はスポット一覧として（先に画像の読み込みが必要）、それ以外の拡張子は回折図形の画像として読む（dm3、dm4、mrc、ipa、tif ほか対応形式）。`filename` を省略するとファイル選択ダイアログを開く |
| `SpotID.FindSpots()` | 読み込んだ画像からスポットを検出してフィッティングする（**スポット検出** ボタンと同じ） |
| `SpotID.Identify()` | 検出したスポットを説明する方位を探索し（**スポット同定** ボタンと同じ）、候補数を返す。対象となる結晶はメインウィンドウの結晶リストで選択中のもの。画像が無い・スポットが 2 個未満・結晶が選ばれていないときは探索せずに 0 を返す |
| `SpotID.CandidateList()` | 候補方位の一覧を CSV テキストで返す |
| `SpotID.SpotList()` | 観測スポットの一覧を CSV テキストで返す（列は **スポット情報** の **保存** ボタンと同じ）。`File.SaveText()` と組み合わせて保存すれば `LoadFile()` で読み戻せる |

`CandidateList()` は候補ごとに、結晶名・Z-X-Z オイラー角（度）・回転行列の 9 成分 R11〜R33（結晶座標系→実験室座標系、列ベクトルに作用）・残差の平均二乗（nm⁻²）・観測スポットと *hkl* 指数の対応を返します。候補は割り当てられたスポット数の降順、次いで残差の昇順に並びます。小数点は常にピリオドです。

### プロパティ

| プロパティ | 型 | 説明 |
|-----------|---|------|
| `Energy` | double | 入射線のエネルギー（X線・電子線は keV、中性子線は meV） |
| `CameraLength` | double | カメラ長（mm） |
| `PixelSizeInMM` | double | 画像のピクセルサイズ（mm）。書き込むと単位が mm に切り替わる（読むだけでは変わらない） |
| `PixelSizeInNMinv` | double | 画像のピクセルサイズ（nm⁻¹）。書き込むと単位が nm⁻¹ に切り替わる（読むだけでは変わらない） |
| `MaxNumberOfSpots` | int | `FindSpots()` が検出するスポット数の上限 |
| `NearestNeighbor` | int | 検出するスポット同士に許す最小間隔（ピクセル） |
| `FittingRange` | double | ピークフィッティングに使う、各スポット周囲の領域の半径（ピクセル） |
| `AcceptableError` | double | 観測スポットを候補反射に対応づけるときに許す面間隔の相対差（%） |
| `IgnoreProhibitedReflections` | bool | 禁制反射のうち、多重回折で現れる可能性があるものを無視するか。X 線・中性子線では常に `true` で、このとき設定した値は、線源を電子線に切り替えたときに適用される |
| `MultiGrain` | bool | 複数の結晶粒を探索するか。`False` なら単結晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` が `True` のときに探索する粒方位の最大数 |
| `NumberOfDetectedSpots` | int | 検出されたスポット数（読み取り専用） |
| `NumberOfCandidates` | int | 直前の `Identify()` が見つけた候補数（読み取り専用） |
| `SearchIncomplete` | bool | 直前の `Identify()` で、合う方位が多すぎて一部しか調べられず（大きな単位胞、大きな `AcceptableError`）、ほかにも同じくらいよい方位がありうるか（読み取り専用） |

---

## StructureViewer クラス

`SaveImage()` と `Export3DModel()` は、必要なら先にウィンドウを開きます。

| 関数 | 説明 |
|---|---|
| `StructureViewer.Open()` | 結晶構造ビューアのウィンドウを開く |
| `StructureViewer.Close()` | 結晶構造ビューアのウィンドウを閉じる |
| `StructureViewer.SaveImage(filename)` | メインビューの描画画像を PNG 保存（画像の幅と高さはウィンドウの **サイズ (W×H)** 欄で指定したピクセル数）。`filename` 省略で保存ダイアログ |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 表示中の構造を 3D モデルとして出力（ファイルメニューの **3D モデルを書き出し (3MF/STL/GLB)...** と同じ）。必須は `filename` のみで、形式は拡張子で決まる（`.stl` = 単色 / `.3mf` = 元素色分け / `.glb` = 画面表示用。ダイアログは開かない）。GLB では表示中の向きを反映し、細い結合を太らせる設定は無効。`maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`（全形式共通。GLB の画面の既定と同じ太さは `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`）。`fixedScaleInMMperNm` > 0 を渡すと、複数の 3D モデルを同じ縮尺で出力できる。戻り値は三角形数と出力サイズを含む文字列 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential クラス

3 つのクラスは多くのメンバーを共有するので、下表では次の記号を使います。

- **`#`** : **HRTEM**・**STEM**・**Potential** に共通。`#` をクラス名に置き換えて使います（例: `STEM.Simulate()`、`Potential.AccVol`）。
- **`$`** : **HRTEM** と **STEM** にのみ共通。
- クラス名を明示したメンバー（`STEM.…` / `HRTEM.…`）はそのクラス専用です。**Potential** に専用のメンバーはありません。

### ウィンドウ制御

| 関数 | 説明 |
|------|------|
| `#.Open()` | 画像シミュレータウィンドウを開く |
| `#.Close()` | 画像シミュレータウィンドウを閉じる |
| `#.Simulate()` | 現在の設定でシミュレーションを実行。STEM の計算中に呼び出すとエラーになる |

### 顕微鏡・光学条件

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.AccVol` | 加速電圧 (kV) |
| `$.Thickness` | 試料厚さ (nm) |
| `$.Defocus` | デフォーカス (nm) |
| `$.Cs` | 球面収差 Cs (mm) |
| `$.Cc` | 色収差 Cc (mm) |
| `$.DeltaV` | エネルギー幅 ΔV、FWHM (eV) |
| `$.Scherzer` | シェルツァーデフォーカス (nm、取得のみ) |
| `STEM.ConvergenceAngle` | 収束半角 (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | 環状検出器の内角・外角 (mrad) |
| `STEM.EffectiveSourceSize` | 実効光源サイズ、FWHM (pm) |
| `HRTEM.Beta` | 照射半角 β (ラジアン) |
| `HRTEM.ApertureSemiangle` | 対物絞り半角 (ラジアン) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | 対物絞りシフト (ラジアン) |
| `HRTEM.OpenAperture` | 対物絞りの開放 (true/false) |
| `HRTEM.PointResolution` | 点分解能 0.66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm、取得のみ。Cs = 0 では NaN) |
| `HRTEM.InformationLimit` | 情報限界 √(πλΔ/2)。時間的コヒーレンスの包絡が e<sup>−2</sup> に落ちるところ (nm、取得のみ。Δ は Cc と ΔV からの焦点の広がり。どちらかが 0 なら NaN) |

### シミュレーション設定

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.NumberOfDiffractedWaves` | 計算に使用する回折波の指定本数（STEM の行列共有では使用しない） |
| `#.ImageWidth` / `#.ImageHeight` | 画像サイズ (pixel) |
| `#.ImageSize(width, height)` | 画像サイズを設定 (pixel) |
| `#.ImageResolution` | 画像解像度 (nm/pixel) |
| `STEM.AngularResolution` | 収束ビームの角度分解能 (mrad)。0 (既定) は自動。値を指定するときは 0.001〜1 で、`STEM.ConvergenceAngle` より小さくする。それぞれの動作は [STEM シミュレーション](../9-hrtem-stem-simulator/2-stem-simulation.md)の **角度分解能** を参照 |
| `STEM.SliceThickness` | TDS計算用のスライス厚さ (nm)。入射方向別だけで使う |
| `STEM.Method` | 計算方法: `"auto"` (既定。`"shared_matrix"` を使う。`"per_direction"` だけにある設定が指定されているときは `"per_direction"`)、`"shared_matrix"` (行列共有)、`"per_direction"` (入射方向別)。[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)を参照。設定すると、選んだ方法で使えない `TdsKernel` と `HolzBothSides` は既定値に戻る (`"auto"` では両方とも) ので、計算方法を先に設定する |
| `STEM.HolzBothSides` | 入射方向別だけで使う。0 次ラウエ帯の両側の高次ラウエ帯 (HOLZ) を計算の基底に含めるか (true/false、既定は true)。[入射方向別のビーム](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis)を参照。false では主にエワルド球側だけを使い、試験では、ビーム数を増やしても TDS 強度が数 % 過小評価された。保存されない |
| `STEM.TdsKernel` | 入射方向別だけで使う。TDS 強度の計算に使う検出器の積分核。`"default"` は `"local"` と同じ。`"local"` は局所近似で、検出角範囲の狭い明視野像では散漫散乱強度が負になることがある。`"midpoint"` は試験的な設定で、ビーム対ごとの平均運動量に応じて検出器の積分範囲をずらす。原子変位が異方性の場合、`"local"` は **吸収に原子変位テンソルをそのまま使う** の設定に従い、`"midpoint"` は反射ごとに散乱ベクトルの方向の B を使う。保存されない |
| `STEM.Threads` | STEM 計算に使用するスレッド数の上限。0（既定）では利用可能な論理プロセッサ数。ほかの計算と同時に実行するときなどに、正の整数で制限できる（像は丸め誤差の範囲で同じ）。保存されない |
| `HRTEM.Mode_LinearImage()` | 線形像（準コヒーレント）モデルを使用 |
| `HRTEM.Mode_TCC()` | TCC（透過交差係数）モデルを使用 |

### 単一/シリーズ画像モード

| プロパティ/関数 | 説明 |
|----------------|------|
| `$.SingleImageMode()` | 単一画像モードに切替 |
| `$.SerialImageMode(withThickness, withDefocus)` | シリーズ画像モードに切替 |
| `$.SerialImageThicknessStart` / `Step` / `Num` | 厚さシリーズの開始値 (nm) / 刻み幅 (nm) / 厚さの個数 |
| `$.SerialImageDefocusStart` / `Step` / `Num` | デフォーカスシリーズの開始値 (nm) / 刻み幅 (nm) / デフォーカス値の個数 |

### 画像プロパティ

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.UnitCellVisible` | 単位胞の表示 (true/false) |
| `#.LabelVisible` | 画像ラベルの表示 (true/false) |
| `#.LabelSize` | ラベルのフォントサイズ |
| `#.ScaleBarVisible` | スケールバーの表示 (true/false) |
| `#.ScaleBarLength` | スケールバーの長さ (nm) |
| `#.GaussianBlurEnabled` | ガウシアンぼかしの適用 (true/false) |
| `#.GaussianBlurFWHM` | ガウシアンぼかしの FWHM (pm) |
| `STEM.DisplayBoth()` | 弾性 + TDS を表示 |
| `STEM.DisplayElastic()` | 弾性のみ表示 |
| `STEM.DisplayTDS()` | TDS（非弾性）のみ表示 |
| `STEM.EdxEnabled` | EDX マップ（内殻ごとに生成した空孔の数）を計算するかどうか。STEM ウィンドウで **特性 X 線 (Kα, Lα…)** をオンにすると、発生する X 線の光子数も計算する |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 直前の STEM 計算で得た信号のうち、現在表示している信号（Both・Elastic・TDS・選択中の EDX マップ）のピクセル値を、最上行から順に連結した 1 次元配列（要素数は幅 × 高さ）で返す。表示用の規格化とぼかしを適用する前の値で、Both・Elastic・TDS は検出器に届く入射電子の割合。`thicknessIndex`・`defocusIndex` は、シリーズの中の位置を 0 から始まる番号で指定する（単一画像では省略できる） |
| `STEM.BasisSummary()` | 直前の STEM 計算に使用した基底の情報を返す。入射方向別では、ビーム数の指定値と実際の本数、晶帯軸と入射方向のずれ角、ラウエ帯の次数 l ごとのビーム数と面内の範囲、検出範囲内にある弾性散乱ビーム数、検出範囲にかかる最も低次の HOLZ リングとそのビームのうち基底に含めた本数、使用したオプション。行列共有では、原子の層の数と周期、結晶の中の波を計算した入射方向の数と間隔、熱振動を抑えて計算した原子 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 直前に計算した HRTEM 像のピクセル値（入射強度を 1 とした強度）を、`STEM.GetImageValues` と同じ形式で返す。直前の計算が HRTEM 以外の場合や、完了しなかった場合はエラーになる |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 直前の STEM または HRTEM の計算に使った条件（画面の現在の設定ではない）を英語の文字列で返す。結晶（構造の識別情報を含む）、加速電圧、指定したビーム数と実際のビーム数（行列共有を除く）、光学条件、厚さ、デフォーカス、結晶方位、散乱因子と吸収のモデル、計算方法、既定値から変更したモデルの設定。直前の計算の種類が違う場合や、完了していない場合はエラーになる |

### 画像の保存

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.SaveImageAsPng(filename)` | PNG 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsTif(filename)` | TIFF 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsEmf(filename)` | ファイル名を指定すると常に EMF で保存し、`.emf` で終わらなければ付け足す（`.svg` や `.pdf` の後にも）。省略すると、ダイアログで EMF・SVG・PDF を選べる |
| `#.SaveIndividually` | シリーズモード時に各画像を個別保存 (true/false) |
| `#.OverprintSymbols` | 保存画像に単位胞・ラベル・スケールバーを焼き込む (true/false) |

---

## EBSD クラス

実測の EBSD 像に最も合う、現在の結晶の方位を求めます。また、現在の方位の像を計算します。方位の求め方は [実測の EBSD 像から方位を求める](4-ai-mcp.md#ebsd-image) と同じです。使える画像、判定の意味、1 枚の像からは見分けられないことがある誤り (結晶相・傾斜・左右反転) は、そちらを参照してください。

| 関数 | 説明 |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | 像に合う方位を返す。`voltageKv` 以降は省略できる。結晶・電圧・試料傾斜が前回の呼び出しと違うときは、先にマスターパターンを計算する (1〜2 分)。多くの像で複数の結晶相を比べるときは、結晶相を外側のループにする |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | 現在の結晶の、現在の方位での像を計算し、`.tif` (32 ビットの計算値)・`.csv` (計算値)・`.png` (見るための像。滑らかな背景を引き、濃淡は像ごとに自動) のどれかで保存。方位は試料に対する結晶の方位で、試料の傾斜は加えない。`width`・`height` は検出器のピクセル数 (32〜2048)。値は滑らかな背景を含み、単位は任意なので、比べられるのは、同じ結晶を同じ引数で計算した、方位だけが違う像の間に限る。電子が届かないピクセルは 0。ほかの引数と、マスターパターンにかかる時間は `FitOrientation` と同じ |

| 引数 | 説明 |
|----------|-------------|
| `filename` | 画像ファイル |
| `pixelSizeInMM` | 検出器の上での 1 ピクセルの大きさ (mm)。検出器の幅 ÷ 画像の幅。ビニングした画像では大きくなる |
| `patternCenterX`, `patternCenterY` | パターン中心。画像の左端・**上端**からの位置を、画像の幅・高さに対する割合で指定する。下端から数えるソフトウェアの値は 1 − y にする |
| `distanceInMM` | 試料から検出器までの距離 (mm) |
| `voltageKv` | 加速電圧 (kV、既定 20) |
| `sampleTiltDeg` | 試料傾斜 (°、既定 −70)。検出器側へ 70° 傾けた通常の配置が −70 |
| `detectorTiltDeg` | 検出器の傾斜 (水平面からの角度 (°)、既定 90 = 鉛直) |
| `flipLeftRight` | 検出器側から試料を見た向きと比べて、画像が左右反転していれば `True` (既定 `False`) |
| `refineDetector` | 検出器の位置も同時に合わせるか (既定 `True`)。合わせると時間が 10 倍ほどかかる。同じ配置で撮った像が何枚もあるときは、1 枚で合わせ、得られた値と `False` を残りの像に使う |
| `maskRadius`, `maskColumn`, `maskRow` | 円の内側だけを使うときの、円の半径と中心 (ピクセル。左上のピクセルが 0, 0)。半径 0 (既定) では画像全体を使う。中心を省略すると画像の中央になる |
| `figureFilename` | 実測像と、合わせた計算像を並べた図を保存する PNG ファイル。2 番目以降の候補では、拡張子の前に `_2`、`_3`、… が付く。以前の図のファイルは消さないので、今回の図は `FigurePaths` で確かめる。省略すると保存しない |

| 戻り値の項目 | 説明 |
|----------|-------------|
| `Status` | 判定: `"found"`、`"ambiguous"`、`"not_found"` |
| `Warning` | 注意を示すコード。複数あるときは `"; "` で区切った 1 つの文字列 (なければ空)。`"EBSD_ORIENTATION_AMBIGUOUS"` = 同じくらい合う方位がほかにある、`"EBSD_FIT_NOT_CLEAR"` = 合い方がはっきりしない、`"EBSD_DETECTOR_AT_LIMIT"` = 検出器の位置が範囲の端に達した、`"IMAGE_SATURATED"` = 画像が飽和している可能性がある |
| `PatternWidth`, `PatternHeight` | 画像の幅と高さ (ピクセル) |
| `FigurePaths` | 保存した図のファイル (`Candidates` の順) |
| `Candidates` | 方位の候補の配列 (よく合う順。`"not_found"` では空)。各候補は次の項目をもつ |
| `Rotation` | 回転行列の 9 要素 (結晶座標系 → 試料座標系)。`Dir.SetRotationMatrix()` に渡すと、EBSD シミュレータ (マスターパターンを計算し、試料傾斜と検出器の条件を同じにしておく) にその方位のパターンが表示される。このときメインウィンドウでは、試料表面の法線が手前を向く |
| `Rmse`, `Correlation` | 実測と計算の残差 (画像の階調の単位) と相関係数 |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | 合わせた後のパターン中心と距離 (引数と同じ表し方) |
| `DetectorX`, `DetectorY`, `DetectorZ` | 合わせた後の検出器中心の位置 (mm)。EBSD シミュレータの X・Y・Z |

次のマクロは、選んだ画像に現在の結晶の方位を合わせ、1 枚ごとに結果と計算像を保存します。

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

## グローバル関数

| 関数 | 説明 |
|------|------|
| `ReciPro.ApiVersion` | マクロ API のバージョン番号 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → `STEM.HolzLayers`、`STEM.ElasticLimit`、`STEM.TdsKernel` の `"momentum"` を廃止、`SpotID.SearchIncomplete`、`DifSim.PrecessionAngle`、`DifSim.PrecessionSteps`、`Crystal.GetAtoms`、`Crystal.UpdateAtom`、`DifSim.CBEDDiskInfo`、`DifSim.CBEDDiskWidth`、`DifSim.GetCBEDDiskValues`、`upAxis`、`upPlaneNormal`、`EBSD.SimulatePattern`、`EBSD.FitOrientation` を追加 |
| `ReciPro.Sleep(ms)` | 指定ミリ秒だけ待機 |

---

## 関連項目

- [マクロ](index.md)
- [マクロの使用例](2-examples.md)
