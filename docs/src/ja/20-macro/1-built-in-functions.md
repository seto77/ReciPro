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

現在選択中の結晶の読み取りと、pending 下書きを介した結晶の生成・編集を行います。

### 読み取り

| プロパティ / 関数 | 説明 |
|---|---|
| `Crystal.Name` | 結晶名 |
| `Crystal.ChemicalFormula` | 化学式 |
| `Crystal.Density` | 密度（g/cm³） |
| `Crystal.GetCellInAng()` | セル定数を `[a, b, c, alpha, beta, gamma]`（Å・度）で取得 |
| `Crystal.SpaceGroupName` | 空間群の Hermann–Mauguin 記号（複数設定がある群では `:2`、`:H` などの設定サフィックス付き） |
| `Crystal.SpaceGroupNumber` | International Tables の空間群番号（1–230） |
| `Crystal.HasPending` | pending 下書きが開いているか |
| `Crystal.GetDSpacingInAng(h, k, l)` | (hkl) の面間隔 (Å) |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | 2 つの面の法線のなす角 (度。180 は反平行) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | 2 つの方向のなす角 (度) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | 面の法線と方向のなす角 (度。90 なら方向は面の中) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | 2 つの面の晶帯軸 `[u, v, w]` (最小の整数。平行なら `[0, 0, 0]`) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | 2 つの方向を含む面 `[h, k, l]` |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Laue 群で等価な面・方向 (数が多重度) |
| `Crystal.GetExtinctionRule(h, k, l)` | (hkl) を禁制にする消滅則 (許されれば `''`) |
| `Crystal.GetStructureFactor(h, k, l, source)` | 変位パラメータを含む運動学の構造因子 `[振幅, 位相 (度)]`。`source` は `'electron'` (Å、既定) か `'xray'` (電子の数) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 実測の斑点の図形を指数づけします。2 つの斑点の面間隔 (Å) と、透過斑点を頂点とするなす角 (度) から、晶帯軸の候補を当てはまりのよい順に、行 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (計算値) で返します。どの候補も各誤差は許容幅の中で、`score` は順位づけ用です。既定は 2 %・2°・10 件。`d3` (2 つの斑点の間の距離を面間隔にしたもの) は省略できる照合です。禁制の斑点は `includeForbidden` でなければ除きます |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 選んだ結晶の粉末回折のピークを、反射ごとの行 `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d は Å、2θ は度、強度は最強のピークを 100 とした相対値) で、d の大きい順に返します。d の等しい反射は同じピークの番号です。`radiation` は `'xray'` (既定)・`'neutron'`・`'electron'`、`wavelengthInAng` が 0 なら X 線は Cu Kα1、電子は 200 kV (中性子では必須)、範囲は 2θ ≤ `twoThetaMaxDeg` (既定 120°) と d ≥ `dMinInAng` (電子の既定は 0.8 Å) です。強度は運動学で、X 線は Lorentz–偏光因子つき。空間群で禁制の反射は除きます |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 選んだ結晶の組成と密度の平らで厚い試料に、加速電圧 `voltageKv` (5〜30 kV、既定 20)・傾斜 `tiltDeg` (0〜80°、既定 0) で電子を `electrons` 本 (100〜20000、既定 5000) 入れるモンテカルロ (電子の軌跡の窓と同じモデル) の統計を、`[侵入深さ p50, p90, p95, 損失の深さ p50, p90, p95, 損失の半径 p50, p90, p95, 後方散乱係数, その 95% 区間の下, 上, 後方散乱電子の平均エネルギー (keV), Kanaya–Okayama の到達範囲]` (長さは nm) で返します。侵入深さは各電子の最深点、損失の p90 は試料に落ちたエネルギーの 90% が収まる深さ (半径は入射点からの距離) です。乱数を使うので値は実行ごとに少し揺れます。MCP の `electron_trajectory` と同じ計算です |

### 生成・編集 (下書き → Commit)

結晶は **pending 下書き**で組み立てます: 下書きを開始し、setter で値を入れ、`Commit()` が全検証 → 結晶の構築 → 現在の結晶への適用を一括で行います (CIF ファイル読み込みと同じように、GUI と表示中の全シミュレータが更新されます)。`Commit()` が失敗したときは検証エラーを全件まとめて報告し、現在の結晶は変更せず、下書きも保持されるので、修正してそのまま再 Commit できます。

| 関数 | 説明 |
|---|---|
| `Crystal.BeginCreate(name)` | 新規結晶の下書きを開始 |
| `Crystal.BeginEdit()` | 現在の結晶から下書きを開始（セル・空間群・原子・方位を引き継ぐ） |
| `Crystal.LoadCifText(cifText)` | CIF テキスト（.cif ファイルの中身。パスではない）から下書きを開始 |
| `Crystal.SetName(name)` | 下書きの名前を変更 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | セル定数を **Å・度**で設定。毎回セル全体を指定し直す（置換であって部分更新ではない）。省略した引数は空間群の制約から導出され（立方晶なら `a` だけでよい）、明示値が制約と矛盾するとエラー |
| `Crystal.SetSpaceGroup(symbol)` | 空間群を記号で設定（HM 短縮/full か Hall。空白と `_` は無視）。複数設定がある群では設定を付ける（`'Fd-3m:2'`、`'R-3c:H'`、`'P21/c:b1'`）— 曖昧な記号は候補列挙付きのエラーになる |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 空間群を IT 番号（1–230）で設定。複数設定がある場合は `setting`（`'1'`、`'2'`、`'H'`、`'R'`、`'b1'` など）で選ぶ |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 非対称単位の原子を追加: 元素記号・分率座標・占有率（0 < occ ≤ 1、既定 1）・等方性 B（Å²、既定 0）。等価位置・Wyckoff 記号・多重度は自動導出 |
| `Crystal.ClearAtoms()` | 下書きの原子を全消去 |
| `Crystal.Commit()` | 下書きを検証・構築・適用 |
| `Crystal.Cancel()` | 下書きを破棄 |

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

`Commit()` 成功後の次の `BeginEdit()` は**更新後の**結晶が起点になるため、変更は累積します — 絶対値でスキャンするときは上の例のようにループ前に基準値を読んでください。Commit した結晶を結晶リストへ登録するには `CrystalList.Add()` を呼びます。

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

結晶方位の設定・回転を行います。角度の単位に注意してください（ラジアン版とデグリー版があります）。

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
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 二軸傾斜ホルダーの傾斜の案内。今の方位を傾き `tiltX`・`tiltY` (度) のときの方位とみなし、晶帯軸 [uvw] (`includeEquivalent` なら反転を含む等価な軸も) をビームに沿わせる Tilt X・Tilt Y を、行 `[u, v, w, tiltX, tiltY, angle, reachable]` (角度は度、`reachable` は 1 か 0) で返します (届くものを先に、近い順)。ホルダーの設定は TEMホルダーシミュレーションの窓と同じで、`tiltXDirection` は正の Tilt X でビームが結晶の上を動く画面上の向き (既定 −29°。回転の軸はそこから 90°)、`tiltYPlus` は Tilt Y の極性、限界は既定で ±30° (目安) です |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 指数が `maxIndex` (1〜6) 以下で、傾きの限界の中で届く晶帯軸を、近い順に `HolderTilts` と同じ行で返します (既定 20 件) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 選んだ結晶の面 (i1 i2 i3) の極 (`isPlane` が True、既定) か方向 [i1 i2 i3] の、方向 [`centerU` `centerV` `centerW`] (既定 [001]) を中心とするステレオ投影での位置を `[x, y, 中心からの角度, 方位角, 上半球]` で返します。x・y は投影の外周を単位円とする座標 (右・上が正)、角度は度、方位角は右から反時計回り (中心では NaN)、上半球は 1 (見る側) か 0 (向こう側。鏡の位置に描く) です。既定は Wulff (等角)、`schmidt` が True なら Schmidt (等積)。上は c 軸を図の面に射影した向き (中心が c 軸なら b 軸) で、主窓の方位にはよりません。MCP の `stereonet` と同じ計算です |

オイラー角はジンバル位置（θ = 0, 180°）で一意に決まらないため、`Euler()` の後の `GetEuler()` は同じ姿勢を再現しますが、同じ数値列になるとは限りません。方位を正確に保存・復元するには `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` を使ってください。 規約の詳細は[回転ジオメトリ](../4-rotation-geometry.md)を参照してください。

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
| `DifSim.SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 収束半角と角度刻み（mrad）、最初の厚さ（nm）、ビーム数を設定します。endNm 省略で厚さは 1 点です。系列では範囲を等分できる stepNm を指定します。 `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `DifSim.SimulateCBED()` | 電子回折の画面を開き、CBED の計算完了を待って厚さの点数を返します。最初の厚さを表示します。 |
| `DifSim.SelectCBEDThickness(index)` | 0 から始まる番号で表示する厚さを選び、その値（nm）を返します。 |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · 円盤の直径方向の画素数 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### 出力

| 関数 | 説明 |
|------|------|
| `DifSim.SaveAsTif(filename)` | 重ね描きを含む表示像を TIFF で保存します。画素値は表示色です。ファイル名を省略するとダイアログを開きます。 |
| `DifSim.SaveAsEmf(filename)` | 重ね描きを含む表示像を拡張メタファイル（EMF）で保存します。ファイル名が `.svg`・`.pdf` で終わるときは SVG・PDF で保存します。ファイル名を省略するとダイアログを開きます。 <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `DifSim.SaveAsPng(filename)` | 現在の回折パターンをPNGファイルとして保存。`filename` を省略するとダイアログを開く |
| `DifSim.SpotInfo()` | スポット情報をCSV形式で取得 |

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

[Spot ID v2](../11-spot-id-v2.md) をマクロから駆動します。画像またはスポット一覧の読み込み → スポット検出 → 方位同定 → 候補リストの取得までを、ウィンドウを操作せずに実行できます。`FindSpots()` と `Identify()` は処理の完了を待って戻るので、そのまま続けて呼べます。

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

`CandidateList()` は候補ごとに、結晶名・Z-X-Z オイラー角（度）・回転行列の 9 成分 R11〜R33（結晶座標系→実験室座標系、列ベクトルに作用）・残差の平均二乗（nm⁻²）・観測スポットと *hkl* 指数の対応を返します。候補は割り当てられたスポット数の降順、次いで残差の昇順に並びます。数値は invariant culture で書き出されるため、小数点は常にピリオドです。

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
| `IgnoreProhibitedReflections` | bool | 多重回折で現れうる消滅則禁制反射を無視するか。X 線・中性子線では常に `true`。そのとき設定した値は、線源を電子線に戻したときに効く <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | 複数の結晶粒を探索するか。`False` なら単結晶 |
| `MaxNumberOfGrains` | int | `MultiGrain` が `True` のときに探索する粒方位の最大数 |
| `NumberOfDetectedSpots` | int | 検出されたスポット数（読み取り専用） |
| `NumberOfCandidates` | int | 直前の `Identify()` が見つけた候補数（読み取り専用） |

---

## StructureViewer クラス

結晶構造ビューアをマクロから駆動します。3D モデルはウィンドウ表示時に構築されるため、`SaveImage()` と `Export3DModel()` は必要なら先にウィンドウを開きます。

| 関数 | 説明 |
|---|---|
| `StructureViewer.Open()` | 結晶構造ビューアのウィンドウを開く |
| `StructureViewer.Close()` | 結晶構造ビューアのウィンドウを閉じる |
| `StructureViewer.SaveImage(filename)` | メインビューの描画画像を PNG 保存（ピクセルサイズはウィンドウの **サイズ (W×H)** ボックス）。`filename` 省略で保存ダイアログ |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 表示中の構造を 3D プリント用に出力（ファイルメニューの **3D モデルを書き出し (3MF/STL)...** と同じ）。形式は拡張子で決まる（`.stl` = 単色 / `.3mf` = 元素色分け）。必須は `filename` のみで、他の既定値はダイアログの既定と同じ（最長辺 80 mm・単位胞枠 ⌀2.4 mm・結合の増径 ⌀1.2 mm）。`fixedScaleInMMperNm` > 0 を渡すと複数の模型を同縮尺で作れる。<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:StructureViewerClass.Export3DModel) --> `filename` は `.stl` か `.3mf` で終わる必要がある（ダイアログは開かない）。戻り値は三角形数と出力サイズを含む情報文字列 |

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
| `#.Simulate()` | 現在の設定でシミュレーションを実行。STEM の計算中はエラー (2 本目は始めない) |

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
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | 環状検出器の内/外半角 (mrad) |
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
| `#.NumberOfDiffractedWaves` | 計算に取り入れる回折波(ブロッホ波)の指定本数 |
| `#.ImageWidth` / `#.ImageHeight` | 画像サイズ (pixel) |
| `#.ImageSize(width, height)` | 画像サイズを設定 (pixel) |
| `#.ImageResolution` | 画像解像度 (nm/pixel) |
| `STEM.AngularResolution` | 収束ビームの角度分解能 (mrad) |
| `STEM.SliceThickness` | TDS計算用のスライス厚さ (nm)。入射方向別だけで使う |
| `STEM.Method` | 計算方法: `"auto"` (既定。使えれば `"shared_matrix"`、使えなければ `"per_direction"`)、`"shared_matrix"` (行列共有)、`"per_direction"` (入射方向別)。[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)を参照。設定すると、その方法で使えない `TdsKernel` と `HolzBothSides` が既定に戻る (`"auto"` ではいつも) ので、先に設定する |
| `STEM.HolzLayers` | 行列共有で、0 次のラウエ帯の両側に入れる高次ラウエ帯の層の数 (0〜3)。−1 (既定) は自動 |
| `STEM.ElasticLimit` | 行列共有の弾性散乱角の上限 (mrad)。収束半角から 523 まで。0 (既定) は自動 |
| `STEM.HolzBothSides` | 入射方向別だけで使う。ビームの基底に、0 層の両側の高次ラウエ帯 (HOLZ) を入れる (true/false、既定は true)。候補のビームを g → −g で閉じ、g と −g の組ごとに、見積もった重要度の和で順位をつけて、ほぼ指定の数になるように各ラウエ層の本数を決める。同じ本数でも、計算の時間は片側の基底より長くなることがある。false は片側の基底 (主にエワルド球の側) で、試験では、ビームの数を増やしても TDS が数 % 小さく出た。保存しない |
| `STEM.TdsKernel` | TDS の計算の検出器の核: `"default"` (行列共有では `"momentum"`、入射方向別では `"local"`)、`"momentum"` (行列共有だけ。干渉する 2 つの波の運動量を別々に扱う)、`"local"` (局所近似。角度の狭い明視野では散漫な強度が負になることがある)、`"midpoint"` (入射方向別だけ、実験的。検出器の環を各ビームの組の平均の運動量だけずらす)。保存しない |
| `STEM.Threads` | STEM の計算で使う並列の本数の上限 (0 = 全 CPU、既定は 0)。正の値で並列を抑える (ほかの重い計算と同時に走らせるときなど)。時間は延びるが、像は変わらない (丸め誤差の範囲)。保存しない |
| `HRTEM.Mode_LinearImage()` | 線形像（準コヒーレント）モデルを使用 |
| `HRTEM.Mode_TCC()` | TCC（透過交差係数）モデルを使用 |

### 単一/シリーズ画像モード

| プロパティ/関数 | 説明 |
|----------------|------|
| `$.SingleImageMode()` | 単一画像モードに切替 |
| `$.SerialImageMode(withThickness, withDefocus)` | シリーズ画像モードに切替 |
| `$.SerialImageThicknessStart` / `Step` / `Num` | シリーズ厚さ: 開始 (nm) / ステップ (nm) / 枚数 |
| `$.SerialImageDefocusStart` / `Step` / `Num` | シリーズデフォーカス: 開始 (nm) / ステップ (nm) / 枚数 |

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
| `STEM.EdxEnabled` | STEM の計算で EDX の像も計算するか (取得・設定) |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 最後の計算の、表示中の STEM 信号（Both・Elastic・TDS・選んでいる EDX マップ）の生の値を、表示の正規化とぼかしの前の値で、行ごと（幅 × 高さ）のリストで返す。Both・Elastic・TDS は検出器に届く入射電子の割合。`thicknessIndex`・`defocusIndex`（0 から）はシリーズ画像の順。1 枚の画像では省略する |
| `STEM.BasisSummary()` | 最後の STEM の計算 (`STEM.GetImageValues` が読む像) で使ったビームの基底の要約を返す: ビームの数 (と要求した数)・晶帯軸と入射からのずれの角・ラウエ帯の層 l ごとのビームの数と面内の範囲・中心が検出器の環に入る弾性のビームの数・検出器の中の最も低い HOLZ の環とその帯のビームが基底に入る数・使ったオプション。行列共有では、入射方向の数・解いた行列の個数と次元・弾性散乱角の上限・入れたラウエ帯・第 1 ラウエ帯の環・TDS の核 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 最後の HRTEM の像の生の値を、行ごと (幅 × 高さ、行 0 が上) のリストで返す。表示の規格化とぼかしの前の値で、入射を 1 とした強度。`thicknessIndex` と `defocusIndex` (0 から) は連続像の順。1 枚の像では省く。像シミュレーターで最後に計算し終えた HRTEM の像で、最後の計算が HRTEM でないか終わらなかったときは失敗する |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 最後の STEM または HRTEM の計算の条件を、英語の文で返す: 結晶 (構造の識別値つき)・電圧・要求したビームの数と実際の数 (行列共有では 1 つの行列に入るビームの数の最大)・光学条件・厚さとデフォーカスの値・結晶の向き・散乱因子と吸収の模型・解法・模型の設定のうち既定と違うもの。その計算に使った条件で、今の画面の値ではない。最後の計算が別の種類か、終わっていないときは失敗する。 |

### 画像の保存

| プロパティ/関数 | 説明 |
|----------------|------|
| `#.SaveImageAsPng(filename)` | PNG 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsTif(filename)` | TIFF 形式で保存（filename 省略時はダイアログ） |
| `#.SaveImageAsEmf(filename)` | EMFメタファイルで保存。filename が `.svg`・`.pdf` で終わるときは SVG・PDF で保存（filename 省略時はダイアログ） |
| `#.SaveIndividually` | シリーズモード時に各画像を個別保存 (true/false) |
| `#.OverprintSymbols` | 保存画像に単位胞・ラベル・スケールバーを焼き込む (true/false) |

---

## グローバル関数

| 関数 | 説明 |
|------|------|
| `ReciPro.ApiVersion` | マクロ API の版番号 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: Macro.cs:Macro.Sleep / Macro ctor (addHelp は子クラスのみ)) --> 指定ミリ秒だけ待機。`ReciPro.Sleep(ms)` の形で呼ぶ <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## 関連項目

- [マクロ](index.md)
- [マクロの使用例](2-examples.md)
