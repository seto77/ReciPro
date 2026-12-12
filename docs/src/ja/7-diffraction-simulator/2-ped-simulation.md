# 歳差電子回折 (PED) シミュレーション

**PED (Precession Electron Diffraction)** シミュレーションは、入射ビームを光軸まわりに円錐状に歳差運動させた電子回折パターンを計算します。

> このページは、**線源 = 電子線 ・ 入射ビーム = 歳差 (電子) ・ 強度計算 = 動力学的効果（自動）** を選んだときに右側に現れる設定項目をすべて掲載します。**入射ビームを歳差 (電子) にすると強度計算は自動的に動力学的効果へ切り替わる**点に注意してください。描画・保存などウィンドウ共通の操作は [まとめページ](index.md) を参照してください。

GUI条件: **線源 = 電子線 ・ 入射ビーム = 歳差 (電子) ・ 強度計算 = 動力学的効果（自動）**

![PEDモードのシミュレータ](../../assets/cap-ja-auto/FormDiffractionSimulator-ped.png)

---

## 概要

PEDでは、電子ビームを光軸を中心に円錐状に歳差運動させ、歳差コーン上の各ビーム方向で得られた回折パターンを積算します。通常のSAEDに比べて次の利点があります。

- ビームの方向について平均することで動力学の効果が減る。ただし、なくなりはしない（強度は厚さによって変わり、運動学的な強度そのものではない）
- 高次ラウエ帯 (HOLZ) の反射がより明瞭に観測される
- 強度が、SAED の強度より構造解析に適していることが多い

---

## 波長の設定

![波長](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

PEDは電子回折なので、線源は **電子線** を選びます。電子線のエネルギー (keV) または波長 (Å / nm 切替、既定 Å) を入力すると、相対論的補正付きの波長が計算されます。

---

## 入射ビーム

![入射ビームモード](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

入射ビームのジオメトリで **歳差 (電子)** を選びます（電子線選択時のみ有効）。

> **注記** : **歳差 (電子)** を選ぶと、**強度計算は自動的に動力学的効果へ切り替わり**、ブロッホ波設定パネルと歳差の設定パネルが現れます。**励起誤差のみ考慮** / **運動学的効果** は選べなくなります。

---

## 歳差の設定

![歳差パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

歳差コーンの形状とサンプリングを設定します。

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxPED_Semiangle, numericBoxPED_Step) -->
| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **歳差角** | 歳差角 = 歳差コーンの半頂角 (mrad。0.1〜500、既定 50) <!-- 261106Cl 仕上げ R3 D1 -->。既定の 50 mrad は推奨の範囲より大きいので、実験の角度を入れてください | 10–40 mrad |
| **ステップ** | 歳差コーン上でサンプリングする平行ビーム方向の数（2〜1080、既定 36）。多いほど積分が滑らかになりますが、計算時間は線形に増加します。厚い試料ほど多くの方向が要ります。200 kV・17.5 mrad の Si と GaAs（64・128 本）の試験では、32 から 64 方向に増やしたときの強度の組の変化は、20 nm で 0.05 % 未満、100 nm で 7〜8 % でした（透過波を含む相対 L2 差） | 36–72 |

---

## 強度計算とブロッホ波設定

**歳差 (電子)** を選んだ時点で **強度計算** は **動力学的効果**（自動）に固定されます。各歳差方向の平行ビームに対してブロッホ波法（Dynamical 計算）で回折強度を求め、すべての方向にわたって積算したものがPEDパターンになります。

![ブロッホ波パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxNumOfBlochWave, numericBoxThickness) -->
| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **回折波の数** | 固有値問題に含めるブロッホ波の本数（8〜1000、既定 240）。大きいほど強度は正確になりますが、計算時間は $O(N^3)$ で増加します | 既定から始め、増やして確かめる |
| **試料厚さ** | 動力学計算で用いる試料厚さ (nm。0.01〜10000、既定 50) | — |

計算コストは概ね「ステップ数 × 1方向あたりのブロッホ波計算」で決まります。動力学計算の詳細は [動力学計算（Bloch波法）](../appendix/a3-bloch-wave/calculation.md) を参照してください。

---

## スポットの外観

![外観](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各回折スポットの描画方法を制御します。

- **球の断面 / ガウス関数** : 逆格子点の幾何モデル。**球の断面** は半径 $R$ の球とエワルド球の断面を描き、**ガウス関数** は $\sigma = R$ の3Dガウスとエワルド球の断面（2Dガウス）を描きます。
- **不透明度** : スポットの透過率（0=透過、1=不透過）。
- **半径 (R)** : 逆格子点の半径。動力学的強度では、ガウス関数は積分 $=$ 明るさ $\times I_\text{dyn}$、球の断面は半径 $R \times I_\text{dyn}^{1/2}$（面積が動力学的強度に比例）。
- **明るさ・カラー・ログスケール** : **ガウス関数** のときのみ表示。**明るさ** は描画ガウスの積分強度の倍率、**カラー** は **Gray**（下の描画色を使用）/ **Cold-Warm** / **Spectrum** / **Fire**、**ログスケール** は強度の対数表示。<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.cs:DrawDiffractionSpots, comboBoxScaleColorScale_SelectedIndexChanged; FormDiffractionSimulator.Designer.cs:flowLayoutPanelGaussianOption, comboBoxScaleColorScale) -->
- **描画色** : **カラー** が **Gray**（初期設定）のときに表示。**一般反射** / **禁制反射 (らせん or 映進)** / **禁制反射 (複合格子)** の色。
- **結晶毎の指定色** : 結晶ごとに設定した色でスポットを描画します。

---

## SAEDとの比較

| 特徴 | SAED | PED |
|------|------|-----|
| ビーム | 平行・固定 | 歳差運動（円錐走査） |
| 動力学効果 | 大きい | 平均化されて小さい |
| HOLZ反射 | 弱い | 強く出現 |
| 強度の信頼性 | 構造解析には不十分なことがある | 構造解析に、SAED より適していることが多い |
| 計算時間 | 短い | 長い |

---

## 関連項目

- [回折シミュレータ（まとめ）](index.md)
- [X線回折シミュレーション](5-x-ray-neutron-diffraction.md)
- [SAED シミュレーション](1-saed-simulation.md)
- [動力学計算（Bloch波法）](../appendix/a3-bloch-wave/calculation.md)
