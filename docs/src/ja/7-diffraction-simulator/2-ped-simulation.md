# 歳差電子回折 (PED) シミュレーション

**PED (Precession Electron Diffraction)** シミュレーションは、入射ビームを光軸まわりに円錐状に歳差運動させた電子回折パターンを計算します。

> 描画・保存など、全モードに共通の操作は [まとめページ](index.md) を参照してください。

画面上の設定: **線源 = 電子線 ・ 入射ビーム = 歳差 (電子) ・ 強度計算 = 動力学的効果（自動）**

![PEDモードのシミュレータ](../../assets/cap-ja-auto/FormDiffractionSimulator-ped.png)

---

## 概要

PEDでは、電子ビームの入射方向を光軸のまわりで円錐状に変化させ、各入射方向で得られた回折強度を平均します。平均によって多重散乱による動力学的効果が小さくなる場合がありますが、試料厚さによる強度変化は残り、運動学的回折強度とは必ずしも一致しません。

---

## 波長の設定

![波長](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

線源は **電子線** を選び、エネルギーまたは波長を入力します（[SAED](1-saed-simulation.md#波長の設定) と同じ）。

---

## 入射ビーム

![入射ビームモード](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

入射ビームの設定で **歳差 (電子)** を選びます。**強度計算** は自動的に **動力学的効果** に固定され、ブロッホ波設定パネルと歳差の設定パネルが現れます。

---

## 歳差の設定

![歳差パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **歳差角** | 歳差コーンの半頂角 (mrad。0.1〜500、既定 50)。既定の 50 mrad は推奨の範囲より大きいので、実験の角度を入れてください | 10–40 mrad |
| **ステップ** | 歳差コーン上でサンプリングする平行ビーム方向の数（2〜1080、既定 36）。計算時間は方向数にほぼ比例します。厚い試料では、より多くの方向が必要です。Si と GaAs の試験（200 kV、歳差角 17.5 mrad）では、方向数を 32 から 64 に増やしたときの回折強度の相対 L2 差は、試料厚さ 20 nm で 0.05 % 未満、100 nm で 7〜8 % でした | 36–72 |

---

## 強度計算とブロッホ波設定

各入射方向の回折強度をブロッホ波法で計算し、反射ごとに全入射方向の強度を平均して、PED パターンを求めます。

![ブロッホ波パラメータ](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| パラメータ | 説明 | 推奨値 |
|-----------|------|-------|
| **回折波の数** | 各入射方向の動力学計算に含める回折波の本数の目安（8〜1000、既定 240）。本数を増やすと一般に計算精度は向上しますが、固有値計算の計算量は本数を N として $O(N^3)$ で増加します | 既定値から本数を増やし、回折強度が収束するか確認 |
| **試料厚さ** | 動力学計算で用いる試料厚さ (nm。0.01〜10000、既定 50) | — |

動力学計算の詳細は [ブロッホ波法による動力学計算](../appendix/a3-bloch-wave/calculation.md) を参照してください。

---

## スポットの外観

![外観](../../assets/cap-ja-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各項目は [SAED のスポットの外観](1-saed-simulation.md#スポットの外観) の **動力学的効果** の場合と同じです。強度には、全入射方向で平均した値を使います。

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
