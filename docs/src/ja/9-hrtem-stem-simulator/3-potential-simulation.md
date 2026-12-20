# ポテンシャルシミュレーション

**ポテンシャルシミュレーション**は、結晶ポテンシャルの2次元分布を計算・表示します。TEM/STEM のレンズ収差や検出器特性の影響を含めず、投影結晶ポテンシャルそのものを表示します。

![ポテンシャルモードのシミュレータ](../../assets/cap-ja-auto/FormImageSimulator-potential.png)

> このページは、**イメージモード = ポテンシャル** を選んだときに右側に現れる設定項目をすべて掲載します。結果の表示・明るさ調整など左側の操作は [まとめページ](index.md#結果の表示調整左側パネル) を参照してください。

---

## 概要

結晶に入射した電子は、結晶ポテンシャルによって散乱されます。ポテンシャルの分布は回折・結像現象の基礎であり、結晶構造を理解するための重要な情報です。本モードはレンズ収差や厚さ依存の動力学効果を含まないため、構造そのものの確認に適します。

> **ポテンシャルモードでは、試料厚さ・強度の規格化・**単一/シリーズ画像** のパネルは表示されません。** TEMの条件のうち有効なのは加速電圧のみです。

---

## TEMの条件

![TEMの条件](../../assets/cap-ja-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **加速電圧** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> : 加速電圧 (kV)。電子波長を決め、ポテンシャルのフーリエ係数 $U_g$ の計算に用いられます。

> **デフォーカス・Cs・Cc・β・ΔV・CTF はポテンシャルモードでは無効**です（レンズによる像形成を計算しないため）。グレーアウト表示になります。

---

## ポテンシャルオプション

![ポテンシャルオプション](../../assets/cap-ja-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

表示するポテンシャルの種類と表示形式を選びます。

### ポテンシャルの種類

| 種類 | 説明 |
|------|------|
| **$U_g$: 弾性散乱ポテンシャル** | 弾性散乱を担う結晶（静電）ポテンシャル。散乱の強さを表します |
| **$U'_g$: 吸収ポテンシャル** | TDS（熱散漫散乱）に由来する吸収ポテンシャル（複素ポテンシャルの虚部に対応）。弾性チャネルからの損失を表します |

$U_g$ と $U'_g$ は同時に表示できます（チェックした分だけペインが並びます）。

### 表示方法

| モード | 内訳 |
|--------|------|
| **振幅と位相** | **両方** / **振幅のみ** / **位相のみ**（位相はカラーホイールで表示し、下に位相スケールが出ます） |
| **実部と虚部** | **両方** / **実部のみ** / **虚部のみ** |

---

## 生成画像

![生成画像](../../assets/cap-ja-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **サイズ (W×H)** : 生成する画像のピクセル数（既定 512×512）。
- **解像度** : 試料上の 1 ピクセルに相当する長さ (pm/px)。

---

## 回折波の数

![回折波の数](../../assets/cap-ja-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- ポテンシャルのフーリエ合成に使う回折波の本数を指定します（既定 80）。各回折波に対応する結晶ポテンシャルのフーリエ係数を使います。本数を増やすと、より高い空間周波数の成分も含められるため、ポテンシャルの細部を再現しやすくなります。

---

## 画像の調整（左側）

明るさ（Min / Max）、カラースケール、単位胞の輪郭の重ね表示などは、左側の **画像調整**・**表示オプション** で行います（[まとめページ](index.md#結果の表示調整左側パネル) 参照）。

---

## 関連項目

- [HRTEM/STEMシミュレータ（まとめ）](index.md)
- [HRTEMシミュレーション](1-hrtem-simulation.md)
- [STEMシミュレーション](2-stem-simulation.md)
