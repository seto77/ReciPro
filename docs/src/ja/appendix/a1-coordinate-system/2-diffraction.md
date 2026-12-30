# 付録 A1.2. 回折シミュレーションにおける座標系の定義

<!-- 260526Cl: 図(Coordinates4-5)に合わせ座標記号を数式(MathJax)化・用語色を図に一致 (.rp-*: docs/src/assets/stylesheets/extra.css)。 -->

**回折シミュレータ** は、検出器上に写る回折パターンをシミュレーションします。検出器はピクセルの集合からなる有限サイズの平面で、試料から一定の距離に置かれ、入射ビームに対して傾いている場合もあります。これを正確に再現するには、検出器と試料の幾何学的関係に加え、検出器のピクセルサイズ・ピクセル数の情報が必要です。基本（方位）座標系については [A1.1. 基本座標系と結晶方位の定義](1-orientation.md) を参照してください。

!!! note "基本座標系と回折シミュレーションの座標系では Y 軸と Z 軸の向きが逆"
    回折シミュレーションの実座標系では、<span class="rp-steel">$Z$</span>軸はビーム方向に平行で、<span class="rp-steel">$Y$</span>軸は下方向です。これは方位の座標系（ビーム= <span class="rp-blue">$-Z$</span>、<span class="rp-green">$Y$</span>= 上方向）とは異なることに注意してください。ピクセル座標系は、画像や検出器で一般的な座標の取り方（原点が左上、<span class="rp-cyan">$Y''$</span>は下向きに増加）に従います。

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

検出器が傾くと：

- <span class="rp-red">**直接スポット**</span>と垂線の足（<span class="rp-brown">**foot**</span>）は一致しなくなる。
- <span class="rp-red">**カメラ長 1** (Camera length 1, $C_1$)</span> = <span class="rp-steel">試料</span>から<span class="rp-red">直接スポット</span>までの距離。
- <span class="rp-brown">**カメラ長 2** (Camera length 2, $C_2$)</span> = <span class="rp-steel">試料</span>から <span class="rp-brown">垂線の足</span>までの距離。
- <span class="rp-brown">**検出器座標**</span>の原点は常に垂線の足（<span class="rp-brown">**foot**</span>）、<span class="rp-cyan">**ピクセル座標**</span>の原点は常に<span class="rp-cyan">**左上隅**</span>。
- <span class="rp-steel">$X$ / $Y$</span> 方向は <span class="rp-brown">$X'$ / $Y'$</span> 方向とは一般に一致しない。

## パラメータ一覧

| 用語 | 定義 |
|------|------|
| <span class="rp-steel">**Sample（試料）**</span> | 入射ビームを散乱する物質。実座標の原点 |
| <span class="rp-steel">**実座標** ($X$, $Y$, $Z$)</span> | 実験系のmm単位の3次元座標。原点は試料、<span class="rp-steel">$Z$</span>軸は常にビーム方向に平行 |
| <span class="rp-red">**直接スポット (Direct spot)**</span> | 入射ビームと検出器の交点 |
| <span class="rp-brown">**Foot**</span> | 試料から検出器平面に下ろした垂線の足。検出器座標の原点。検出器がビームに垂直なときのみ直接スポットと一致する。画像を重ね合わせる場合は、垂線の足の位置をピクセル座標で設定する |
| <span class="rp-brown">**検出器座標** ($X'$, $Y'$)</span> | 検出器平面上のmm単位の2次元座標。原点は垂線の足 |
| <span class="rp-cyan">**ピクセル座標** ($X''$, $Y''$)</span> | 検出器平面上のピクセル単位の2次元座標。原点は左上隅 |
| <span class="rp-red">**カメラ長 1** (Camera length 1, $C_1$)</span> | 試料から直接スポットまでの距離 (mm) |
| <span class="rp-brown">**カメラ長 2** (Camera length 2, $C_2$)</span> | 試料から垂線の足までの距離 (mm) |
| **ピクセルサイズ** (Pixel size) | 1ピクセルの一辺の長さ (mm)。正方ピクセルのみ対応 |
| **Detector width / height** | 水平 / 垂直方向のピクセル数 |

<!-- 260813Cl: 清華大との交換スキーマレビューで混同が判明したため、2つの励起誤差定義の注記を追加。 -->
## 励起誤差 $S_g$ の2つの定義

ReciPro は文脈に応じて、意図的に異なる2つの励起誤差の定義を使い分けています。

- **運動学的な表示および `SpotInfo()` (kinematical/excitation モード)** : 逆格子点から Ewald 球への符号付き**動径方向**距離 $S_g = k - \lvert\boldsymbol{g} - \boldsymbol{C}\rvert$ (球の中心 $\boldsymbol{C} = (0, 0, k)$、$k = 1/\lambda$)。$S_g > 0$ は球の内側を意味します。運動学的な計算では試料の形状や厚さを仮定せず、表面法線を指定しません。そこで、反射の選択と表示には、試料表面の向きに依存しない動径方向の距離を使います。
- **動力学 (Bethe 法) 計算** : 試料表面法線 $\boldsymbol{n}$ に**沿って**測った距離 $S_g = \sqrt{P_g^2/4 + Q_g} - P_g/2$ ($P_g = 2\boldsymbol{n}\cdot(\boldsymbol{k}_0 + \boldsymbol{g})$、$Q_g = k_0^2 - \lvert\boldsymbol{k}_0 + \boldsymbol{g}\rvert^2$)。試料表面で波動関数の境界条件を満たすために、この定義を使います。

両者は垂直入射 (表面法線がビームと平行) ではほぼ一致しますが、**同一の量ではありません**。運動学的計算と動力学的計算の出力の $S_g$ を混用しないでください。
