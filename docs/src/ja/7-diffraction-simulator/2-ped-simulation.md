# 歳差電子回折 (PED) シミュレーション

**PED (Precession Electron Diffraction)** シミュレーションは、入射ビームを光軸まわりに円錐状に歳差運動させた電子回折パターンを計算します。

> このページは、**線源 = 電子線 ・ 入射ビーム = 歳差 (電子) ・ 強度計算 = 動力学的効果（自動）** を選んだときに右側に現れる設定項目をすべて掲載します。**入射ビームを歳差 (電子) にすると強度計算は自動的に動力学的効果へ切り替わる**点に注意してください。描画・保存などウィンドウ共通の操作は [まとめページ](index.md) を参照してください。

画面上の設定: **線源 = 電子線 ・ 入射ビーム = 歳差 (電子) ・ 強度計算 = 動力学的効果（自動）**

![PEDモードのシミュレータ](../../assets/cap-ja-auto/FormDiffractionSimulator-ped.png)

---

## 概要

PEDでは、電子ビームの入射方向を光軸のまわりで円錐状に変化させ、各入射方向で得られた回折強度を平均します。通常のSAEDに比べて次の利点があります。

- 入射方向ごとの回折強度を平均すると、多重散乱による動力学的効果が小さくなる場合がある。ただし、試料厚さによる強度変化は残り、運動学的回折強度とは必ずしも一致しない
- 高次ラウエ帯 (HOLZ) の反射がより明瞭に観測される場合がある
- SAED よりも、構造解析に適した回折強度データが得られることが多い

---

## 波長の設定

![波長](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

PEDは電子回折なので、線源は **電子線** を選びます。電子線のエネルギー (keV) または波長 (Å / nm 切替、既定 Å) を入力すると、相対論的補正を考慮してもう一方の値が計算されます。

---

## 入射ビーム

![入射ビームモード](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

入射ビームの設定で **歳差 (電子)** を選びます（電子線選択時のみ有効）。

> **注記** : **歳差 (電子)** を選ぶと、**強度計算は自動的に動力学的効果へ切り替わり**、ブロッホ波設定パネルと歳差の設定パネルが現れます。**励起誤差のみ考慮** / **運動学的効果** は選べなくなります。

---

## 歳差の設定

![歳差パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

歳差コーンの形状とサンプリングを設定します。

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxPED_Semiangle, numericBoxPED_Step) -->
| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **歳差角** | 歳差角 = 歳差コーンの半頂角 (mrad。0.1〜500、既定 50) <!-- 261106Cl 仕上げ R3 D1 -->。既定の 50 mrad は推奨の範囲より大きいので、実験の角度を入れてください | 10–40 mrad |
| **ステップ** | 歳差コーン上でサンプリングする平行ビーム方向の数（2〜1080、既定 36）。入射方向を増やすと角度積分の精度が向上しますが、計算時間は方向数にほぼ比例して増加します。厚い試料では、より多くの方向について計算する必要があります。Si と GaAs を用いた試験（加速電圧 200 kV、歳差角 17.5 mrad、回折波 64 本または 128 本）では、入射方向を 32 から 64 に増やしたときの回折強度の相対 L2 差（透過波を含む）は、試料厚さ 20 nm で 0.05 % 未満、100 nm で 7〜8 % でした | 36–72 |

---

## 強度計算とブロッホ波設定

**歳差 (電子)** を選んだ時点で **強度計算** は **動力学的効果**（自動）に固定されます。各入射方向について、平行ビームに対する回折強度をブロッホ波法で計算します。反射ごとに全入射方向の強度を平均して、PED パターンを求めます。

![ブロッホ波パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.Designer.cs:numericBoxNumOfBlochWave, numericBoxThickness) -->
| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **回折波の数** | 各入射方向の動力学計算に含める回折波の本数の目安（8〜1000、既定 240）。本数を増やすと一般に計算精度は向上しますが、固有値計算の計算量は本数を N として $O(N^3)$ で増加します | 既定値から本数を増やし、回折強度が収束するか確認 |
| **試料厚さ** | 動力学計算で用いる試料厚さ (nm。0.01〜10000、既定 50) | — |

全体の計算量は、1 方向あたりのブロッホ波計算の計算量とステップ数の積にほぼ比例します。動力学計算の詳細は [ブロッホ波法による動力学計算](../appendix/a3-bloch-wave/calculation.md) を参照してください。

---

## スポットの外観

![外観](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各回折スポットの描画方法を制御します。

- **球の断面 / ガウス関数** : 逆格子点の幾何モデル。PED では、**球の断面** を選ぶと回折強度に比例する面積の円を描きます。**ガウス関数** を選ぶと、$\sigma = R$ の 2 次元ガウス関数でスポットを描きます。
- **不透明度** : スポットの不透明度（0〜100 %）。**球の断面** では 0 % で透明、100 % で不透明です。**ガウス関数** では、カラーが **Gray** のときだけ、濃淡に応じた不透明度にこの割合を掛けます。
- **半径 (R)** : 逆格子点の半径。線形表示では、ガウス関数で描いたスポットの積分強度 $=$ 明るさの倍率 $\times I_\text{dyn}$ です。球の断面で描く場合は、円の半径が $R \times I_\text{dyn}^{1/2}$ となり、面積が動力学計算による相対強度に比例します。
- **明るさ・カラー・ログスケール** : **ガウス関数** のときのみ表示。**明るさ** はガウス関数で描画するスポットの明るさを調整する設定、**カラー** は **Gray**（下の描画色を使用）/ **Cold-Warm** / **Spectrum** / **Fire**、**ログスケール** は強度の対数表示。<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormDiffractionSimulator.cs:DrawDiffractionSpots, comboBoxScaleColorScale_SelectedIndexChanged; FormDiffractionSimulator.Designer.cs:flowLayoutPanelGaussianOption, comboBoxScaleColorScale) -->
- **描画色** : **カラー** が **Gray**（初期設定）のときに表示。**一般反射** / **禁制反射 (らせん or 映進)** / **禁制反射 (複合格子)** の色。
- **結晶毎の指定色** : 結晶ごとに設定した色でスポットを描画します。

---

## SAEDとの比較

| 特徴 | SAED | PED |
|------|------|-----|
| ビーム | 平行・固定 | 歳差運動（円錐走査） |
| 動力学的効果 | 大きい場合がある | 方位平均により小さくなる場合がある |
| HOLZ反射 | 観測しにくい場合がある | より明瞭に観測できる場合がある |
| 構造解析への適用性 | 構造解析には不十分なことがある | 構造解析に、SAED より適していることが多い |
| 計算時間 | 短い | 長い |

---

## 関連項目

- [回折シミュレータ（まとめ）](index.md)
- [X線回折シミュレーション](5-x-ray-neutron-diffraction.md)
- [SAED シミュレーション](1-saed-simulation.md)
- [ブロッホ波法による動力学計算](../appendix/a3-bloch-wave/calculation.md)
