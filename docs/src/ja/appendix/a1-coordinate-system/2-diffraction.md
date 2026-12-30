# 付録 A1.2. 回折シミュレーションにおける座標系の定義

**回折シミュレータ** では、有限サイズの平面である検出器を試料から一定の距離に置き、入射ビームに対して傾けることもできます。このページでは、検出器と試料の幾何学的関係を表す座標系を定義します。基本（方位）座標系については [A1.1. 基本座標系と結晶方位の定義](1-orientation.md) を参照してください。

!!! note "基本座標系と回折シミュレーションの座標系では Y 軸と Z 軸の向きが逆"
    回折シミュレーションの実座標系では、<span class="rp-steel">$Z$</span>軸はビーム方向に平行で、<span class="rp-steel">$Y$</span>軸は下方向です。方位の座標系では、ビームが <span class="rp-blue">$-Z$</span> 方向、<span class="rp-green">$Y$</span> が上方向です。

## 回転前（検出器がビームに垂直）

![検出器がビームに垂直な場合の座標系](../../../assets/references/Coordinates4.png){width=500px}

3つの座標系を定義します。

- <span class="rp-steel">**実座標** ($X$, $Y$, $Z$)</span> : mm単位の3次元直交座標。<span class="rp-steel">**試料**</span>を原点とする。<span class="rp-steel">$Z$</span>軸はビーム方向に平行で、<span class="rp-steel">$Z$</span>軸方向を正面に見て <span class="rp-steel">$X$</span> は右、<span class="rp-steel">$Y$</span> は下を向く。検出器がビームに垂直のとき、<span class="rp-steel">$X$ / $Y$</span> は <span class="rp-brown">$X'$ / $Y'$</span> に平行。
- <span class="rp-brown">**検出器座標** ($X'$, $Y'$)</span> : 検出器平面上のmm単位の2次元座標。試料から検出器面に下ろした垂線の足（図の <span class="rp-brown">**foot**</span>）を原点とする。<span class="rp-brown">$X'$ / $Y'$</span> は検出器平面上で右 / 下を向き、<span class="rp-cyan">$X''$ / $Y''$</span> に平行。
- <span class="rp-cyan">**ピクセル座標** ($X''$, $Y''$)</span> : ピクセル単位の2次元座標。検出器の<span class="rp-cyan">**左上隅**</span>を原点とし、検出器のピクセル配列に沿う。

検出器がビームに垂直なとき、垂線の足（<span class="rp-brown">**foot**</span>）と<span class="rp-red">**直接スポット**</span>は一致し、<span class="rp-red">**カメラ長 1**</span> と <span class="rp-brown">**カメラ長 2**</span> は等しくなります。

## 回転後（検出器が傾いた場合）

![検出器が傾いた場合の座標系](../../../assets/references/Coordinates5.png){width=500px}

検出器の傾きは2つのパラメータで表現します。

| パラメータ | 説明 |
|-----------|------|
| <span class="rp-grass">$\varphi$</span> | <span class="rp-grass">回転軸</span>の方向。<span class="rp-steel">$XY$</span>平面（<span class="rp-steel">$Z$</span> = 0 平面）上で、<span class="rp-steel">$X$</span>軸から測った角度 |
| <span class="rp-grass">$\tau$</span> | その軸まわりの回転角（右ネジの方向） |

検出器が傾くと、<span class="rp-red">**直接スポット**</span>と垂線の足（<span class="rp-brown">**foot**</span>）は一致しなくなり、<span class="rp-red">**カメラ長 1**</span> と <span class="rp-brown">**カメラ長 2**</span> は異なる値になります。<span class="rp-steel">$X$ / $Y$</span> 方向も、一般に <span class="rp-brown">$X'$ / $Y'$</span> 方向とは一致しません。

## パラメータ一覧

| 用語 | 定義 |
|------|------|
| <span class="rp-red">**直接スポット (Direct spot)**</span> | 入射ビームと検出器の交点 |
| <span class="rp-brown">**Foot**</span> | 試料から検出器平面に下ろした垂線の足。検出器座標の原点。検出器がビームに垂直なときのみ直接スポットと一致する。画像を重ね合わせる場合は、垂線の足の位置をピクセル座標で設定する |
| <span class="rp-red">**カメラ長 1** (Camera length 1, $C_1$)</span> | 試料から直接スポットまでの距離 (mm) |
| <span class="rp-brown">**カメラ長 2** (Camera length 2, $C_2$)</span> | 試料から垂線の足までの距離 (mm) |
| **ピクセルサイズ** (Pixel size) | 1ピクセルの一辺の長さ (mm)。正方ピクセルのみ対応 |
| **Detector width / height** | 水平 / 垂直方向のピクセル数 |

## 励起誤差 $S_g$ の2つの定義

ReciPro は、2つの異なる励起誤差の定義を使い分けています。

- **運動学的な表示および `SpotInfo()` (kinematical/excitation モード)** : 逆格子点から Ewald 球への符号付き**動径方向**距離 $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$ (球の中心 $\boldsymbol{C} = (0, 0, k)$、$k = 1/\lambda$)。$S_g > 0$ は球の内側を意味します。試料表面の向きには依存しません。
- **動力学 (Bethe 法) 計算** : 試料表面法線 $\boldsymbol{n}$ に**沿って**測った距離 $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$ ($P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$、$Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$)。試料表面での波動関数の境界条件に対応します。

両者は垂直入射 (表面法線がビームと平行) ではほぼ一致しますが、**同一の量ではありません**。混用しないでください。
