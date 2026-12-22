# 組み込み関数一覧

ReciProマクロで使用可能な組み込みクラスと関数の一覧です。

---

## File クラス

ファイルの読み書きを行います。

| 関数 | 説明 |
|------|------|
| `File.GetDirectoryPath(filename)` | フォルダ選択ダイアログを表示し、選択されたフォルダのパスを返す。`filename` を渡すと、そのファイルを含むフォルダを返す |
| `File.GetFileName()` | ファイル選択ダイアログを表示し、選択されたファイルのパスを返す |
| `File.GetFileNames()` | 複数ファイル選択ダイアログを表示し、選択されたファイルパスのリストを返す |
| `File.ReadCrystalList(filename)` | 結晶リストファイル (*.xml) を読み込み。`filename` を省略するとダイアログを開く |
| `File.ReadCrystal(filename)` | CIF/AMC形式の結晶ファイルを読み込み。`filename` を省略するとダイアログを開く。指定したファイルを読めなければ、エラーでマクロを止める (今の結晶はそのまま) |
| `File.ExportAsCIF(filename)` | 現在選択中の結晶をCIF形式で保存。`filename` を省略するとダイアログを開く |
| `File.ReadText(filename)` | テキストファイルを UTF-8 で読み、文字列として返す。`filename` 省略でダイアログを開く。`Crystal.LoadCifText()` / `SaveText()` と組で使う |
| `File.SaveText(textData, filename)` | テキストデータをファイルに保存。`textData` を UTF-8 で書き出す。`filename` を省略すると保存ダイアログを開く |

---

## Crystal クラス

現在選択中の結晶の情報を取得したり、結晶を新規作成・編集したりできます。変更内容は編集用データに保持され、確定するまで現在の結晶には反映されません。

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 実測した回折図形の指数付けを行います。2 つの回折スポットに対応する面間隔 (Å) と、透過スポットを頂点として 2 つのスポットがなす角 (度) を指定します。晶帯軸の候補を適合度の高い順に、1 候補につき 1 行の `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` で返します。面間隔と角度は計算値です。各誤差が許容範囲内の候補だけを返し、`score` で順位を決めます。既定の許容誤差は面間隔が 2 %、角度が 2° で、候補数の上限は 10 件です。`d3` に 2 つのスポット間の距離から換算した面間隔を指定すると、追加の照合ができます。省略も可能です。`includeForbidden` が True の場合に限り、禁制反射も候補に含めます |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 選んだ結晶の粉末回折のピークを、反射ごとの行 `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d は Å、2θ は度、強度は最強のピークを 100 とした相対値) で、d の大きい順に返します。面間隔 d が等しい反射には同じピーク番号を割り当てます。`radiation` には `'xray'` (既定)・`'neutron'`・`'electron'` のいずれかを指定します。`wavelengthInAng` が 0 の場合、X 線では Cu Kα1 線、電子線では加速電圧 200 kV に対応する波長を使います。中性子線では波長の指定が必要です。計算範囲は 2θ ≤ `twoThetaMaxDeg` (既定 120°) かつ d ≥ `dMinInAng` (電子線の既定値は 0.8 Å) です。強度は運動学回折理論で計算し、X 線ではローレンツ・偏光因子を考慮します。空間群で禁制の反射は除きます |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 選択中の結晶と同じ組成・密度をもつ、表面が平坦で十分に厚い試料を仮定します。電子飛程シミュレータと同じモデルでモンテカルロ計算を行います。加速電圧 `voltageKv` (5〜30 kV、既定 20)、試料の傾斜角 `tiltDeg` (0〜80°、既定 0)、入射電子数 `electrons` (100〜20000 個、既定 5000) を指定します。戻り値は `[侵入深さ p50, p90, p95, 損失の深さ p50, p90, p95, 損失の半径 p50, p90, p95, 後方散乱係数, その 95% 区間の下, 上, 後方散乱電子の平均エネルギー (keV), Kanaya–Okayama の到達範囲]` です。長さの単位は nm です。侵入深さは、各電子が到達した最大深さです。p50、p90、p95 はそれぞれ 50、90、95 パーセンタイルを表します。例えば、エネルギー損失の深さの p90 は、試料に付与されたエネルギーの 90 % が含まれる深さです。半径は、入射点から試料表面に平行な方向に測った距離です。乱数を使うので値は実行ごとに少し揺れます。MCP の `electron_trajectory` と同じ計算です |

### 結晶の作成・編集（Commit で確定）

結晶を作成・編集するときは、まず編集用データを作成し、各設定関数で値を指定します。`Commit()` を呼ぶと、入力内容をまとめて検証し、作成した結晶を現在の結晶として適用します。CIF ファイルの読み込み時と同様に、メインウィンドウと表示中のすべてのシミュレータが更新されます。`Commit()` に失敗すると、検出されたエラーがまとめて表示されます。現在の結晶は変更されず、編集用データも保持されるので、値を修正して再度 `Commit()` を呼び出せます。

| 関数 | 説明 |
|---|---|
| `Crystal.BeginCreate(name)` | 新しい結晶の編集用データを作成 |
| `Crystal.BeginEdit()` | 現在の結晶の格子定数・空間群・原子・方位を引き継いで編集用データを作成 |
| `Crystal.LoadCifText(cifText)` | CIF テキスト（.cif ファイルの中身。パスではない）から編集用データを作成 |
| `Crystal.SetName(name)` | 編集用データの結晶名を変更 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 格子定数を **Å・度**で設定。呼び出すたびに格子定数全体を設定し直すため、省略した引数に以前の値は引き継がれません。省略した引数は空間群の制約から導出され（立方晶なら `a` だけでよい）、明示値が制約と矛盾するとエラー |
| `Crystal.SetSpaceGroup(symbol)` | 空間群を記号で設定（Hermann–Mauguin 記号の短縮形・完全形、または Hall 記号。空白と `_` は無視）。複数の設定がある空間群では、記号の末尾に設定を指定する（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）。設定を一意に決められない場合は、候補の一覧を含むエラーメッセージが表示される |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 空間群を IT 番号（1–230）で設定。複数設定がある場合は `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` など）で選ぶ |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 非対称単位の原子を追加: 元素記号・分率座標・占有率（0 < occ ≤ 1、既定 1）・等方性 B（Å²、既定 0）。等価位置・Wyckoff 記号・多重度は自動導出 |
| `Crystal.ClearAtoms()` | 編集用データからすべての原子を削除 |
| `Crystal.Commit()` | 編集用データを検証し、作成した結晶を現在の結晶として適用 |
| `Crystal.Cancel()` | 編集用データを破棄し、変更を取り消す |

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

`Commit()` に成功すると、次の `BeginEdit()` では**更新後の**結晶が編集対象になります。毎回、直前の値を基準に変更すると、その変更が累積します。常に同じ初期値を基準に格子定数を変化させる場合は、上の例のようにループを開始する前に基準値を取得してください。確定した結晶を結晶リストに登録するには `CrystalList.Add()` を呼びます。

---

## CrystalList クラス

結晶リストの管理を行います。

| 関数/プロパティ | 説明 |
|----------------|------|
| `CrystalList.SelectedIndex` | 選択中の結晶のインデックス（取得/設定） |
| `CrystalList.SelectByName(name)` | 大文字・小文字を区別して完全一致する先頭の 1 件だけを選び、True を返します。空白だけ、空文字、または該当なしの場合は選択を変えずに False を返します。 |
| `CrystalList.Count` | 結晶リストに登録されている結晶の数 |
| `CrystalList.Add()` | 現在の結晶をリスト末尾に追加 |
| `CrystalList.Replace()` | 選択中の結晶を現在の結晶で置換 |
| `CrystalList.Delete()` | 選択中の結晶を削除 |
| `CrystalList.ClearAll()` | すべての結晶を削除 |
| `CrystalList.MoveUp()` | 選択中の結晶を上に移動 |
| `CrystalList.MoveDown()` | 選択中の結晶を下に移動 |

---

## Dir クラス

結晶方位の設定・回転を行います。関数によって角度の単位が異なります。ラジアンと度のどちらを使うか確認してください。

| 関数 | 説明 |
|------|------|
| `Dir.Euler(phi, theta, psi)` | オイラー角で方位を設定（ラジアン） |
| `Dir.EulerInDegree(phi, theta, psi)` | オイラー角で方位を設定（度） |
| `Dir.EulerInDeg(phi, theta, psi)` | `EulerInDegree` の別名 |
| `Dir.Rotate(axis_x, axis_y, axis_z, angle)` | 任意軸周りに回転（ラジアン） |
| `Dir.RotateInDeg(axis_x, axis_y, axis_z, angle)` | 任意軸周りに回転（度） |
| `Dir.RotateAroundAxis(u, v, w, angle)` | 晶帯軸 [uvw] 周りに回転（ラジアン） |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 晶帯軸 [uvw] 周りに回転（度） |
| `Dir.RotateAroundPlane(h, k, l, angle)` | 結晶面 (hkl) 法線周りに回転（ラジアン） |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 結晶面 (hkl) 法線周りに回転（度） |
| `Dir.ProjectAlongPlane(h, k, l)` | 結晶面 (hkl) の法線をスクリーン垂直方向に設定 |
| `Dir.ProjectAlongAxis(u, v, w)` | 晶帯軸 [uvw] をスクリーン垂直方向に設定 |
| `Dir.GetEuler()` | 現在の方位を Z-X-Z オイラー角 `[phi, theta, psi]`（ラジアン）で取得 |
| `Dir.GetEulerInDeg()` | 現在の方位を Z-X-Z オイラー角 `[phi, theta, psi]`（度）で取得 |
| `Dir.GetRotationMatrix()` | 現在の回転行列を 9 要素配列 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` で取得（`SpotID.CandidateList()` と同じ規約） |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 回転行列の 9 要素から方位を設定（検証と再直交化を経て適用） |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 二軸傾斜ホルダーで、晶帯軸 [uvw] を入射ビームに平行にするための Tilt X と Tilt Y を求めます。現在の結晶方位は、ホルダーの傾斜角が `tiltX`・`tiltY` (度) のときの方位とします。`includeEquivalent` が True の場合は、反転を含む等価な晶帯軸も調べます。戻り値は 1 候補につき 1 行の `[u, v, w, tiltX, tiltY, angle, reachable]` です。角度の単位は度で、`reachable` は傾斜範囲内なら 1、範囲外なら 0 です。傾斜範囲内の候補を優先し、現在の入射方向との角度が小さい順に並べます。ホルダーの設定は TEMホルダーシミュレーションと同じで、`tiltXDirection` はTilt X を正方向に変えたとき、結晶に対するビームの向きが画面上で変化する方向 (既定 −29°。回転の軸はそこから 90°)、`tiltYPlus` は Tilt Y の極性、限界は既定で ±30° (目安) です |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 各指数の絶対値が `maxIndex` (1〜6) 以下で、ホルダーの傾斜範囲内で入射ビームに平行にできる晶帯軸を求めます。現在の入射方向との角度が小さい順に、`HolderTilts` と同じ形式で返します（既定の上限は 20 件） |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 選択中の結晶について、指定した面の極または結晶方向のステレオ投影上の位置を求めます。`isPlane` が True（既定）なら面 (i1 i2 i3) の極、False なら方向 [i1 i2 i3] を投影します。投影の中心は方向 [`centerU` `centerV` `centerW`]（既定 [001]）です。戻り値は `[x, y, 中心からの角度, 方位角, 上半球]` です。x・y は投影の外周を単位円とする座標 (右・上が正)、角度は度、方位角は右から反時計回り (中心では NaN)、上半球は 1 (観察者側の半球) か 0 (反対側の半球。投影面に対して鏡映した位置に表示) です。既定は Wulff (等角)、`schmidt` が True なら Schmidt (等積)。上は c 軸を図の面に射影した向き (中心が c 軸なら b 軸) で、メインウィンドウの方位にはよりません。MCP の `stereonet` と同じ計算です |

θ = 0° または 180° では、同じ結晶方位を表すオイラー角の組が複数あります（ジンバルロック）。このため、`Euler()` で設定した方位を `GetEuler()` で取得すると、同じ方位でも入力した角度とは異なる値が返ることがあります。方位を正確に保存・復元するには `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` を使ってください。 規約の詳細は[回転ジオメトリ](../4-rotation-geometry.md)を参照してください。

---

## DifSim クラス

回折シミュレータを操作します。

### ウィンドウ制御

| 関数 | 説明 |
|------|------|
| `DifSim.Open()` | 回折シミュレータウィンドウを開く |
| `DifSim.Close()` | 回折シミュレータウィンドウを閉じる |

### 波源の設定

| 関数 | 説明 |
|------|------|
| `DifSim.Source_Xray()` | X線源に設定 |
| `DifSim.Source_Electron()` | 電子線源に設定 |
| `DifSim.Source_Neutron()` | 中性子線源に設定 |

### プロパティ

| プロパティ | 型 | 説明 |
|-----------|-----|------|
| `DifSim.Energy` | double | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Energy) --> エネルギー（X線・電子線は keV、中性子線は meV） |
| `DifSim.Wavelength` | double | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Wavelength / WaveLengthControl.cs:WaveLength) --> 波長 (nm) |
| `DifSim.Thickness` | double | 試料厚さ (nm) |
| `DifSim.NumberOfDiffractedWaves` | int | ブロッホ波の数 |
| `DifSim.CameraLength2` | double | カメラ長 (mm) |
| `DifSim.ExcitationError` | double | スポット半径 (nm⁻¹)。運動学/励起誤差モードの `SpotInfo()` は \|Sg\| がこの値以内の反射を出力する |
| `DifSim.SkipRendering` | bool | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.cs:Draw (SkipRendering && bethe)) --> 動力学モード (`Calc_Dynamical()`) でのみ有効: ブロッホ波計算は実行される（`SpotInfo()` は有効）が、スポットは描画されない（この間に保存した画像にはスポットが写らない）。運動学/励起誤差モードでは効果なし |

### 入射ビームモード

| 関数 | 説明 |
|------|------|
| `DifSim.Beam_Parallel()` | 平行ビーム |
| `DifSim.Beam_PrecessionXray()` | X線歳差 |
| `DifSim.Beam_PrecessionElectron()` | 電子線歳差 (PED) |
| `DifSim.Beam_Convergence()` | 収束ビーム (CBED) |

### 計算モード

| 関数 | 説明 |
|------|------|
| `DifSim.Calc_Excitation()` | 励起誤差のみ |
| `DifSim.Calc_Kinematical()` | 運動学的理論 |
| `DifSim.Calc_Dynamical()` | 動力学的理論 |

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
| `DifSim.Foot(x, y)` | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:DifSimClass.Foot / FormDiffractionSimulator.cs:Foot) --> 試料から検出器に下ろした垂線の足 (Foot) の、画像中心から見た位置 (mm)。画像中心そのものは検出器座標の (−x, −y) にある。`Foot(0, 0)` で垂線の足が画像中心に来る |

### ホルダー傾斜と CBED

| 関数 | 説明 |
|------|------|
| `DifSim.SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | X・Y の絶対傾斜角（度）を設定し、適用した角度の組を返します。方向と極性は Dir.HolderTilts と共通です。`linkOnly=True` では結晶を回さず、現在の方位を指定した傾斜に対応付けます。 `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `DifSim.SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 入出力の角度をすべてラジアンで扱います。 `tiltXDirection=-29*math.pi/180` |
| `DifSim.SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 収束半角と角度刻み（mrad）、最初の厚さ（nm）、ビーム数を設定します。endNm を省略すると、指定した厚さだけで計算します。厚さシリーズを計算する場合は、開始値から終了値までを等分できる刻み幅を stepNm に指定します。 `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `DifSim.SimulateCBED()` | 回折シミュレータを開いて CBED を計算し、計算が完了すると、計算した厚さの個数を返します。画面には最初の厚さに対応する回折図形が表示されます。 |
| `DifSim.SelectCBEDThickness(index)` | 0 から始まる番号で表示する厚さを選び、その値（nm）を返します。 |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · CBED ディスクの直径に相当するピクセル数 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### 出力

| 関数 | 説明 |
|------|------|
| `DifSim.SaveAsTif(filename)` | 重ね描きを含む表示像を TIFF で保存します。保存されるピクセル値は、画面に表示されている色を表します。ファイル名を省略するとダイアログを開きます。 |
| `DifSim.SaveAsEmf(filename)` | 重ね描きを含む表示像を拡張メタファイル（EMF）で保存します。ファイル名が `.svg`・`.pdf` で終わるときは SVG・PDF で保存します。ファイル名を省略するとダイアログを開きます。 <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `DifSim.SaveAsPng(filename)` | 現在の回折パターンをPNGファイルとして保存。`filename` を省略するとダイアログを開く |
| `DifSim.SpotInfo()` | スポット情報を CSV 形式で取得します。SAED の動力学計算では φ は出射面での回折波の複素振幅。PED では `φ_re` は方位平均した強度の平方根、`φ_im` は 0。 |

この例では現在の結晶について、厚さ 10、20、30 nm の表示像を TIFF で 1 枚ずつ保存します。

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

[Spot ID v2](../11-spot-id-v2.md) をマクロから操作します。画像またはスポット一覧の読み込み → スポット検出 → 方位同定 → 候補リストの取得までを、ウィンドウを操作せずに実行できます。`FindSpots()` と `Identify()` は処理の完了を待って戻るので、そのまま続けて呼べます。

### ウィンドウ操作

`SpotID.Open()` / `SpotID.Close()`

### 入射波の種類

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 処理の流れ

| 関数 | 説明 |
|------|------|
| `SpotID.LoadFile(filename)` | **ファイル > 開く** と同じ動作でファイルを読み込む。`.csv` はスポット一覧として（先に画像の読み込みが必要）、それ以外の拡張子は回折図形の画像として読む（dm3、dm4、mrc、ipa、tif ほか対応形式）。`filename` を省略するとファイル選択ダイアログを開く |
| `SpotID.FindSpots()` | 読み込んだ画像からスポットを検出してフィッティングする（**スポット検出** ボタンと同じ） <!-- 261105Cl 監査: ボタン名・メニュー名を FormSpotIDV2.ja.resx に合わせた --> |
| `SpotID.Identify()` | 検出したスポットを説明する方位を探索し（**スポット同定** ボタンと同じ）、候補数を返す。対象となる結晶はメインウィンドウの結晶リストで選択中のもの。画像が無い・スポットが 2 個未満・結晶が選ばれていないときは探索せずに 0 を返す |
| `SpotID.CandidateList()` | 候補方位の一覧を CSV テキストで返す |
| `SpotID.SpotList()` | 観測スポットの一覧を CSV テキストで返す（列は **スポット情報** の **保存** ボタンと同じ）。`File.SaveText()` と組み合わせて保存すれば `LoadFile()` で読み戻せる |

`CandidateList()` は候補ごとに、結晶名・Z-X-Z オイラー角（度）・回転行列の 9 成分 R11〜R33（結晶座標系→実験室座標系、列ベクトルに作用）・残差の平均二乗（nm⁻²）・観測スポットと *hkl* 指数の対応を返します。候補は割り当てられたスポット数の降順、次いで残差の昇順に並びます。Windows の地域設定にかかわらず、小数点には常にピリオドを使用します。

### プロパティ

| プロパティ | 型 | 説明 |
|-----------|---|------|
| `Energy` | double | 入射線のエネルギー（X線・電子線は keV、中性子線は meV） |
| `CameraLength` | double | カメラ長（mm） |
| `PixelSizeInMM` | double | 画像のピクセルサイズ（mm）。書き込むとピクセルサイズの単位が mm に切り替わる。読むだけでは単位は変わらず、mm に換算した値を返す <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | 画像のピクセルサイズ（nm⁻¹）。書き込むと単位が nm⁻¹ に切り替わる。読むだけでは単位は変わらず、nm⁻¹ に換算した値を返す |
| `MaxNumberOfSpots` | int | `FindSpots()` が検出するスポット数の上限 |
| `NearestNeighbor` | int | 検出するスポット同士に許す最小間隔（ピクセル） |
| `FittingRange` | double | ピークフィッティングに使う、各スポット周囲の領域の半径（ピクセル） |
| `AcceptableError` | double | 観測スポットを候補反射に対応づけるときに許す面間隔の相対差（%） |
| `IgnoreProhibitedReflections` | bool | 消滅則による禁制反射のうち、多重回折で現れる可能性があるものを無視するか。X 線・中性子線では常に `true`。X 線・中性子線の選択中に設定した値は、線源を電子線に切り替えたときに適用される <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | 複数の結晶粒を探索するか。`False` なら単結晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` が `True` のときに探索する粒方位の最大数 |
| `NumberOfDetectedSpots` | int | 検出されたスポット数（読み取り専用） |
| `NumberOfCandidates` | int | 直前の `Identify()` が見つけた候補数（読み取り専用） |

---

## StructureViewer クラス

結晶構造ビューアをマクロから操作します。3D モデルはウィンドウ表示時に構築されるため、`SaveImage()` と `Export3DModel()` は必要なら先にウィンドウを開きます。

| 関数 | 説明 |
|---|---|
| `StructureViewer.Open()` | 結晶構造ビューアのウィンドウを開く |
| `StructureViewer.Close()` | 結晶構造ビューアのウィンドウを閉じる |
| `StructureViewer.SaveImage(filename)` | メインビューの描画画像を PNG 保存（画像の幅と高さはウィンドウの **サイズ (W×H)** 欄で指定したピクセル数）。`filename` 省略で保存ダイアログ |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 表示中の構造を 3D モデルとして出力（ファイルメニューの **3D モデルを書き出し (3MF/STL/GLB)...** と同じ）。形式は拡張子で決まる（`.stl` = 単色 / `.3mf` = 元素色分け / `.glb` = 画面表示用）。GLB では表示中の向きを反映し、細い結合を太らせる設定は無効。必須は `filename` のみ。 `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`。 マクロでは全形式で印刷用の既定値を使います。GLB の画面と同じ太さにする指定は `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6` です。`fixedScaleInMMperNm` > 0 を渡すと複数の 3D モデルを同じ縮尺で出力できる。<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:StructureViewerClass.Export3DModel) --> `filename` は `.stl`、`.3mf`、`.glb` のいずれか で終わる必要がある（ダイアログは開かない）。戻り値は三角形数と出力サイズを含む情報文字列 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential クラス

この3つの画像シミュレーションクラスは多くのメンバーを共有します。重複を避けるため、下表ではプレースホルダを使います。

- **`#`** : **HRTEM**・**STEM**・**Potential** に共通。`#` を `HRTEM` / `STEM` / `Potential` に置き換えて使います（例: `STEM.Simulate()`、`Potential.AccVol`）。
- **`$`** : **HRTEM** と **STEM** にのみ共通。`$` を `HRTEM` または `STEM` に置き換えます。
- クラス名を明示したメンバー（`STEM.…` / `HRTEM.…`）はそのクラス専用です。**Potential** クラスは固有メンバーを持たず、`#` のメンバーのみを使います。

### ウィンドウ制御

| 関数 | 説明 |
|------|------|
| `#.Open()` | 画像シミュレータウィンドウを開く |
| `#.Close()` | 画像シミュレータウィンドウを閉じる |
| `#.Simulate()` | 現在の設定でシミュレーションを実行。STEM の計算中に呼び出すとエラーになり、新たな計算は開始されない |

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
| `STEM.AngularResolution` | 収束ビームの角度分解能 (mrad)。0 より大きく、`STEM.ConvergenceAngle` より小さい値を指定します。 |
| `STEM.SliceThickness` | TDS計算用のスライス厚さ (nm)。入射方向別だけで使う |
| `STEM.Method` | 計算方法: `"auto"` (既定。使えれば `"shared_matrix"`、使えなければ `"per_direction"`)、`"shared_matrix"` (行列共有)、`"per_direction"` (入射方向別)。[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)を参照。計算方法を変更すると、選んだ方法で使用できない `TdsKernel` と `HolzBothSides` の設定が既定値に戻る。`"auto"` を指定すると両方とも既定値に戻るため、計算方法を先に設定する |
| `STEM.HolzLayers` | 行列共有で、0 次ラウエ帯の両側で、それぞれ計算に含める高次ラウエ帯の最高次数 (0〜8)。−1 (既定) は自動 |
| `STEM.ElasticLimit` | 行列共有の弾性散乱角の上限 (mrad)。収束半角から 523 まで。0 (既定) は自動 (EDX の像も計算するときは大きくなる) |
| `STEM.HolzBothSides` | 入射方向別だけで使う。0 次ラウエ帯の両側の高次ラウエ帯 (HOLZ) を計算の基底に含めるかを指定する (true/false、既定は true)。true の場合、候補のビームを g と −g の対にし、各対の推定重要度の合計が大きい順に順位を付ける。ビームの総数が指定した本数に近くなるように、各ラウエ帯のビーム数を決める。同じビーム数でも、片側だけを使う場合より計算時間が長くなることがある。false の場合は、主にエワルド球側の高次ラウエ帯を使う。試験では、ビーム数を増やしても TDS 強度が数 % 過小評価された。この設定は保存されない |
| `STEM.TdsKernel` | TDS 強度の計算に使う検出器の応答を表す積分核を指定する。`"default"` では、行列共有の場合は `"momentum"`、入射方向別の場合は `"local"` を使う。`"momentum"` は行列共有専用で、干渉する 2 つの波の運動量を別々に扱う。`"local"` は局所近似を使う。検出角範囲の狭い明視野像では、散漫散乱強度の計算値が負になることがある。`"midpoint"` は入射方向別専用の試験的な設定で、ビーム対ごとの平均運動量に応じて検出器の積分範囲をずらす。原子変位が異方性の場合、`"momentum"` は常に変位テンソルを使い、`"local"` は **吸収に原子変位テンソルをそのまま使う** の設定に従い、`"midpoint"` は反射ごとに散乱ベクトルの方向の B を使う。この設定は保存されない |
| `STEM.Threads` | STEM 計算に使用するスレッド数の上限。0（既定）では利用可能な論理プロセッサ数を上限とする。ほかの計算と同時に実行するときなどは、正の整数を指定してスレッド数を制限できる。計算時間は長くなることがあるが、得られる像の差は丸め誤差の範囲内。この設定は保存されない |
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
| `STEM.EdxEnabled` | EDX マップを計算するかどうかを指定します。内殻ごとに生成した空孔の数を計算します。STEM ウィンドウで **特性 X 線 (Kα, Lα…)** をオンにすると、発生する X 線の光子数も計算します。 |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 直前の STEM 計算で得た信号のうち、現在表示している信号（Both・Elastic・TDS・選択中の EDX マップ）のピクセル値を返す。値は表示用の規格化とぼかしを適用する前のもので、画像の各行を順に連結した 1 次元配列（要素数は幅 × 高さ）になっている。Both・Elastic・TDS は検出器に届く入射電子の割合。`thicknessIndex`・`defocusIndex` は、厚さとデフォーカスの各リストでの位置を 0 から始まる番号で指定する。単一画像の場合は省略できる |
| `STEM.BasisSummary()` | 直前の STEM 計算（`STEM.GetImageValues` で取得できる像の計算）に使用した基底の情報を返す。入射方向別では、ビーム数の指定値と実際の本数、晶帯軸と入射方向のずれ角、ラウエ帯の次数 l ごとのビーム数と面内の範囲、回折ディスクの中心が検出範囲内にある弾性散乱ビーム数、使用したオプションが分かる。検出範囲にかかる最も低次の HOLZ リングと、それに対応するビームのうち基底に含めた本数も分かる。行列共有では、入射方向の数、計算した行列数と次元、弾性散乱角の上限、計算に含めたラウエ帯、第 1 ラウエ帯のリング、TDS 計算に使った検出器の積分核が分かる |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 直前に計算した HRTEM 像のピクセル値を、最上行から順に連結した 1 次元配列（要素数は幅 × 高さ）で返す。値は入射強度を 1 とした強度で、表示用の規格化とぼかしを適用する前のもの。`thicknessIndex` と `defocusIndex` は、厚さとデフォーカスの各リストでの位置を 0 から始まる番号で指定する。単一画像の場合は省略できる。HRTEM/STEM シミュレータでの直前の計算が HRTEM 以外の場合や、計算が完了しなかった場合はエラーになる |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 直前の STEM または HRTEM の計算条件を英語の文字列で返す。結晶（構造の識別情報を含む）、加速電圧、指定したビーム数と実際のビーム数、光学条件、厚さ、デフォーカス、結晶方位、散乱因子と吸収のモデル、計算方法、既定値から変更したモデルの設定が含まれる。行列共有では、実際のビーム数として 1 つの行列で扱ったビーム数の最大値を返す。計算後に画面の設定を変更しても、返されるのは計算時の条件である。直前の計算の種類が呼び出した関数と一致しない場合や、計算が完了していない場合はエラーになる。 |

### 画像の保存

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.SaveImageAsPng(filename)` | PNG 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsTif(filename)` | TIFF 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsEmf(filename)` | ファイル名を指定すると EMF で保存します。末尾が `.emf` でなければ、`.svg` や `.pdf` の後にも `.emf` を付けます。ファイル名を省略すると、ダイアログで EMF・SVG・PDF を選べます。 |
| `#.SaveIndividually` | シリーズモード時に各画像を個別保存 (true/false) |
| `#.OverprintSymbols` | 保存画像に単位胞・ラベル・スケールバーを焼き込む (true/false) |

---

## グローバル関数

| 関数 | 説明 |
|------|------|
| `ReciPro.ApiVersion` | マクロ API のバージョン番号 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:Macro.Sleep / Macro ctor (addHelp は子クラスのみ)) --> 指定ミリ秒だけ待機。`ReciPro.Sleep(ms)` の形で呼ぶ <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## 関連項目

- [マクロ](index.md)
- [マクロの使用例](2-examples.md)
