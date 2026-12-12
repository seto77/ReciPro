# 動力学計算（共通コア）

ReciPro の回折・結像シミュレータは、共通の **Bloch 波（Bethe）動力学散乱コア**を土台にしています（結晶ポテンシャル、Debye–Waller・吸収項、固有値問題、透過係数、強度）。このページでその共通コアを説明します。各手法固有のプロトコルは、この土台の上に構築されます。

- [平行ビーム SAED](#parallel-beam-saed)
- [HRTEM 像形成](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

基礎理論（シュレーディンガー方程式、Bloch の定理、Bethe の動力学方程式、固有値問題、エワルド球上の定義）は [付録 A3. Bloch波法による動力学計算の概要](index.md) を参照してください。

---

## 定数

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : 相対論補正係数。$E$ : 加速電圧。$m_0$, $m$ : 電子の静止質量・相対論的質量。
- $\Omega$ : 単位胞の体積。
- $k_{vac}$ : 真空中での電子の波数。

---

## 弾性散乱に対する結晶ポテンシャル

弾性散乱に対する結晶ポテンシャルのフーリエ係数は、位置 $\mathbf r_k$ の各原子 $k$ について和をとり、

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k f_k(\mathbf g)\,\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

ここで **原子散乱因子** はガウス関数のパラメータ $(a_i, b_i)$ で表され、

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

$T_k$ は **Debye–Waller（温度）因子** です。等方的な温度因子 $M_k$ の場合は

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

異方的な原子変位テンソル $\mathbf U$ の場合は

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

であり、二次形式は

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

です。$\mathbf g$ のデカルト成分は、逆格子基本ベクトルとミラー指数から得られます。

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    回折シミュレータの **スポットの詳細情報** の表に表示される $U_{\mathbf g}$ は、相対論補正係数 $\gamma$ を掛ける前の数値です。

---

## 吸収ポテンシャル（熱散漫散乱）

熱散漫散乱（TDS）を表す虚（吸収）ポテンシャルは

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

であり、**吸収散乱因子** は、弾性散乱因子 $f_e$ を Ewald 球面上で畳み込む積分

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

です。$\mathbf K$ は半径 $k_{vac}$ の球面上を走る **散乱後の** 波数ベクトル、$\mathrm d\Omega$ はその立体角要素で、$\mathbf K-\mathbf k_{vac}$ がその方向の散乱ベクトルにあたります。同じことですが、2 つの引数は $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$、$s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$ であり、ReciPro が評価しているのはこの形です。ReciPro はこの積分を Gauss–Legendre 求積で数値的に評価します（被積分関数は前方に鋭くピークするため、極角は散乱ベクトルの大きさの等比区間に分割して解像します）。STEM の環状検出器に入る TDS や EBSD の後方散乱 TDS を表すときは、**同じ被積分関数** を検出器の角度範囲（環状領域や後方半球）に制限して積分します。

!!! note "異方性の原子変位パラメータを持つ原子"
    固有値問題の吸収には、上の積分の $\mathbf g$ と $\mathbf h$ を $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$）に置き替えた局所の形を使うので、値は $\mathbf G$ だけで決まります。そこでの $M_k$ はスカラーです。異方性の変位テンソル $\mathbf U_k$ を持つ原子では、平行ビーム（SAED）・HRTEM・歳差（PED）・CBED・STEM の計算は、代わりに、すべての散乱ベクトルにテンソルをそのまま使います。原子 $k$ の寄与は、Debye–Waller 因子を含めて

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    です。値は $\mathbf G$ だけでなく、入射の向きにも依ります。PED では入射の向きごとに計算し、平均した反射に示す $U'_g$ は歳差の軸での値です。CBED では円盤の中で入射の向きが変わるので、円盤の中心の内部の入射の向きのまわりに 8 mrad 間隔の節点を置いて値を求め、各方向へ双線形に補間します（20 keV と 200 keV、半角 30 mrad までの試験で、反射の強度の相対 RMS の差は、方向ごとに計算した値に対して 0.001 % 未満）。円盤の中心から 60° を超える方向と、節点の表が 1 GiB を超えるときの全方向は、その向きで直接求めます。CBED の **スポットの詳細情報** の $U'_g$ は円盤の中心の値です。CBED の着衣の裾のビーム選択は、従来の吸収のままです。STEM では、プローブの中心の内部の入射の向きのまわりの同じ節点から、収束の各方向の伝播の吸収を求めます（石英 [123]・20 keV・半角 15 mrad の試験で、像は方向ごとに計算した値と 0.0001 % 未満の差）。環状の TDS の検出器の核と EDX の電離の核は従来の形のままですが、伝播の変化はどちらの像にも表れます。**オプション ▸ 吸収に原子変位テンソルをそのまま使う** をオフにすると、v.4.954 以前 (CBED・STEM は v.4.955 以前) の吸収と同じく、$\mathbf G$ の方向のスカラー $M_k$ を積分の全体に使います。その形は、熱で揺れるポテンシャルの分散の形にならないので、異方性の強い原子では、吸収の行列に物理的でない負の固有値が現れることがあります。この設定は、ほかの計算（EBSD・ALCHEMI・菊池線と、STEM の検出器と電離の核）と、運動学の **スポットの詳細情報** の $U'_g$ には作用しません。Spot ID の動力学の精密化は CBED の計算を使うので、この設定に従います。すべてのサイトの変位パラメータが等方性の結晶では、どちらでも同じ値です。

被積分関数の $f_{e,k}$ は 2 つの出典から組み立てます。**$Z = 1\text{–}86$ の中性原子**では、$0 \le s \le 6$ Å⁻¹ は **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)。[電子散乱因子](../a2-beam-interaction/scattering-factor.md)を参照）の第一原理 $f_e$ を、$s > 6$ Å⁻¹ は **Mott–Bethe の関係式** を Waasmaier–Kirfel の X 線因子 $f_0(s)$ で直接評価した値を使います。**6 Å⁻¹ より先は Temari の計算値ではありません。** 両者は $s = 6$ Å⁻¹ で値を合わせずにつなぎます（そこでの跳びは Si・Fe・Au で 0.005〜0.041 %）。dataset-factors v2.0.0 が収録していない**イオンのエントリ**と $Z = 87\text{–}98$ では、低 $s$ 側に **Peng の 5-Gaussian 近似** を使い、$1.5\text{–}2.5$ Å⁻¹ の間で同じ Mott–Bethe の裾へ滑らかに補間します。動力学計算でイオンのエントリが使われるのは、メインウィンドウの **オプション ▸ イオン散乱因子を使用** を有効にしたときだけです。既定では、イオンを割り当てた原子も動力学計算では中性原子として扱うので、$Z = 1\text{–}86$ では上の Temari の $f_e$ を使います。そもそも裾が要るのは、Gauss 和が $s \gtrsim 2$ Å⁻¹ で実際の散乱因子より急速に小さくなり（Gauss 型の裾は指数的に消えるが、実際の $f_e$ は $1/s^2$ の裾を持つ）、$s$ が $k_{vac}$ 程度（200 kV で約 40 Å⁻¹）に達する後方散乱では桁違いの過小評価になるためです。なお実装では、Mott–Bethe 側の $f_0(s)$ は当てはめ範囲外で負に発散し得るため $[0, Z]$ にクランプし、イオンのエントリでも中性原子の $f_0$ を使います（高 $s$ では電子雲は効かず核電荷だけが見えるため）。

!!! note "Mott–Bethe の裾はどれだけ効くか"
    $s > 6$ Å⁻¹ の部分は $f'(0)$ の 1.5〜4.7 % を占めます（80〜300 kV、$B = 0.3\text{–}1.0$ Å²、Si・Fe・Au、$|\mathbf g|/2 \le 25$ nm⁻¹。20 kV では 1.3〜3.7 %）。裾の模型を替えても、$f'$ の変化は $f'(0)$ の 0.04〜0.43 % にとどまります。6 Å⁻¹ 以下を、1.5〜2.5 Å⁻¹ で Mott–Bethe の裾へ補間した Peng の近似から Temari に替えた効果は、$f'$ では $f'(0)$ の 0.06〜0.27 %、シミュレーションの観測量（CBED・STEM・HRTEM）では 0.45 % 以下です（相対 L2 ノルム。Si・Au・石英・黒鉛・Fe₃O₄、80〜300 kV、$B = 0.3\text{–}1.0$ Å²、STEM と HRTEM は厚さ 10 nm と 20 nm、CBED は 20〜100 nm）。Temari の表は計算値であり、厳密な誤差上界は主張していません（`certification_status = not_certified`）。

!!! note
    $f_e$ が純粋な Gauss 和の場合にはこの積分に Gauss 二重和の閉形式解が存在し、以前の ReciPro はそれを吸収散乱因子として使っていました。高 $s$ テールを持つ $f_e$ に閉形式は存在しないため数値積分へ置き換え、テールを無効化した条件で閉形式と一致することを検証しています。

$U^{C}$ と $U'$ の係数が、[付録 A3](index.md) の構造行列 $\mathbf A$ の要素になります。

---

## 固有解から回折強度へ

構造行列を対角化すると（[付録 A3](index.md) 参照）、固有値 $\lambda^{(j)}$ と Bloch 波振幅 $C_{\mathbf g}^{(j)}$ が得られます。試料厚さ $t$ における出射面の波の振幅、すなわち **透過係数** $T_{\mathbf g}$ は

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

あるいは成分ごとに書くと、

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : 各 Bloch 波の重み（励起）係数。入射面での境界条件から定まります。
- $t$ : 試料厚さ。

反射 $\mathbf g$ の回折強度は

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

となります。

---

## 平行ビーム SAED の計算 { #parallel-beam-saed }

通常の SAED（Selected Area Electron Diffraction）は、入射方向が 1 本だけの **平行ビーム回折**として扱います。CBED のように絞り内の多数の $\mathbf K$ を走査せず、現在の結晶方位と加速電圧から 1 つの入射波数ベクトル $\mathbf k_0$ を決め、その条件で反射 $\mathbf g$ ごとの位置と強度を評価します。

計算の流れは次のように整理できます。

1. 結晶方位、加速電圧、波長、カメラ長、検出器幾何から入射波数 $\mathbf k_{vac}$ と検出器面を決める。
2. 平均内部ポテンシャル $U_0$ による屈折を考慮し、結晶中の参照波数 $\mathbf k_0$ を求める。
3. 候補となる逆格子ベクトル $\mathbf g$ を列挙し、$Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ や励起誤差 $S_g$ でエワルド球からのずれを評価する。
4. 反射ごとの強度を、選択した強度モードで計算する。
5. $\mathbf k_0+\mathbf g$ の方向を検出器面へ投影し、スポット位置として描画する。

ReciPro の SAED には、主に次の強度モードがあります。

| モード | 計算内容 | 主な用途 |
|--------|----------|----------|
| 励起誤差のみ考慮 | 反射がエワルド球にどれだけ近いかだけで強度を見積もる。構造因子は使わない。 | スポット位置や晶帯軸の幾何を素早く確認する。 |
| 運動学的効果 | $\lvert F_{\mathbf g}\rvert^2$ と励起誤差による減衰で強度を与える。多重散乱は扱わない。 | 薄い試料、弱い回折、消滅則の確認。 |
| 動力学的効果 | このページの Bloch 波コアで透過係数 $T_{\mathbf g}(t)$ を求め、$I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ とする。 | 厚さ依存、多重散乱、強い反射を含む電子回折。 |

「球の断面」「ガウス関数」などの逆格子点表示モードは、主にスポットの描画プロファイルを決める設定です。動力学的効果を選んだ場合、物理的な反射強度は Bloch 波計算の $|T_{\mathbf g}|^2$ で決まり、その強度が表示プロファイルへ割り当てられます。

PED はこの平行ビーム SAED を歳差方向に沿って積分したもの、CBED は絞り内の多数の入射方向をディスク内に並べたもの、と見ると関係が分かりやすくなります。

---

## 平均内部ポテンシャルと屈折

電子が真空から結晶へ入ると、平均内部ポテンシャル $U_0$ により結晶内の参照波数がわずかに変化します。表面に平行な成分は境界条件で保存されるため、真空中の入射波数 $\mathbf k_{vac}$ と結晶中の参照波数 $\mathbf k_0$ は

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

と書けます。ここで $x$ は表面法線方向の補正量で、次の二次方程式から決まります。

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

この屈折補正を入れた $\mathbf k_0$ が、[概要ページ](index.md) の $P_g$、$Q_g$、励起誤差、そして構造行列 $\mathbf A$ の評価に使われます。吸収ポテンシャルにも $\mathbf g=\mathbf 0$ 成分 $U'_0$ があり、これは結晶中を進む波全体に共通する平均減衰として働きます。

---

## ビーム選択

Bloch 波計算では、無限個の逆格子ベクトルをそのまま扱うことはできないため、有限個の反射 $\{\mathbf g\}$ を選びます。ReciPro では、逆格子ベクトルの長さとエワルド球からのずれを合わせた評価量

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

を用い、$R_{\mathbf g}$ の小さい反射から採用します。これは「短い逆格子ベクトルで、かつ励起条件に近い反射」を優先する選択です。

順位づけの対象は限られた候補です。エワルド球への近さの条件を通った反射を原点の側から集めたもので、多くても約 $8N$ 個です。$N$ 本には入射波を含みます。末尾の等価なビームはまとめて採るので、$N$ を超えることがあります。$N$ を増やすと候補の数の上限は増えますが、近さの条件は緩みません。そのため、$N$ を変えて比べても、この条件の影響は見えません。同じ結晶でも格子の記述（F か P1 か）が違うと、この条件と探索の両方が変わり、基底が変わることがあります。STEM は別の規則を使います（[9.2. STEM シミュレーション](../../9-hrtem-stem-simulator/2-stem-simulation.md) を参照）。

実用上は、ブロッホ波の指定本数を増やしたときに強度や像がどの程度変わるかを確認することが重要です。強い晶帯軸条件や HOLZ 線を含む CBED では、数百本程度の反射が必要になることがあります。一方、オフゾーン条件ではより少ない反射数で収束する場合もあります。

---

## ソルバーの選択

有限個の反射を選んだ後、ReciPro は主に二つの方法で透過係数を求めます。

| 方法 | 特徴 | 向いている計算 |
|------|------|----------------|
| 固有値法 | 構造行列 $\mathbf A$ を対角化し、固有値 $\lambda^{(j)}$ と固有ベクトル $C_{\mathbf g}^{(j)}$ を求める。厚さ依存は $e^{2\pi i\lambda^{(j)}t}$ の評価で済む。 | 厚さシリーズ、CBED、EBSD のように多数の厚さ・エネルギーを走査する計算 |
| 行列指数関数法 | 散乱行列 $\exp(2\pi i\mathbf A t)$ を直接評価する。固有値分解を明示的に使わない。 | 単一厚さの STEM 計算、薄いスライスを積分する計算 |

どちらの方法も同じ Bethe 方程式に基づく等価な解法です。実装では、ビーム数、厚さ配列の長さ、ネイティブ Eigen ライブラリの利用可否に応じて、固有値法・行列指数関数法・マネージド実装・ネイティブ実装を使い分けます。

---

## 収束確認

動力学計算では、数式よりも「十分な基底を入れたか」の確認が結果を左右します。ビーム数を $N-\Delta N$ から $N$ に増やしたときの相対変化

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

を見れば、強度や像が反射数に対して安定しているかを確認できます。STEM の場合は検出器角度、CBED の場合はディスク内の HOLZ 線、EBSD の場合は master pattern の菊池バンド幅や背景も同時に確認すると、数値収束と物理的な見え方を結び付けて判断できます。

---

## 関連項目

- [付録 A3. Bloch波法による動力学計算の概要](index.md)
- [7.1. SAEDシミュレーション](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBEDシミュレーション](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 回折シミュレータ](../../7-diffraction-simulator/index.md)
