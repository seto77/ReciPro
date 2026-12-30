# 動力学計算（共通コア）

ReciPro の回折・結像シミュレータは、**Bloch 波法（Bethe 法）による動力学的回折計算**を共通に使います。このページでは、結晶ポテンシャル、Debye–Waller 因子、吸収項、固有値問題の解法、透過係数と強度の計算を説明します。各シミュレータに固有の計算手順は、それぞれのページで説明します。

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

位置 $\mathbf r_k$ の原子 $k$ の占有率を $o_k$ とすると、弾性散乱に対する結晶ポテンシャルのフーリエ係数は次のように表せます。位相因子の符号は付録 A2 と同じです。行を $\mathbf g$、列を $\mathbf h$ とすると、以下では $\mathbf g-\mathbf h$ を使います。実装では逆向きの $\mathbf h-\mathbf g$ を渡し、指数の符号を正にしています。

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子の **原子散乱因子** には、既定で Kirkland モデルを使います。$q_K=|\mathbf g|=2s$ とすると、元素ごとの係数 $a_i,b_i,c_i,d_i$ を使って

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

と表します。Kirkland の係数表では $q_K$ の単位は Å⁻¹、$f_k$ の単位は Å です。計算では長さの単位を nm にそろえます。一方、Peng モデルの5項のガウス近似（イオンでは有限部分）は次の式です。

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

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

であり、**吸収散乱因子** は、弾性散乱因子 $f_e$ を Ewald 球面上で畳み込む積分

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

です。$\mathbf K$ は半径 $k_{vac}$ の球面上を走る **散乱後の** 波数ベクトル、$\mathrm d\Omega$ はその立体角要素で、$\mathbf K-\mathbf k_{vac}$ がその方向の散乱ベクトルにあたります。上式の2つの引数を整理すると、 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$、$s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$ であり、ReciPro ではこの形を使って散乱因子を計算します。ReciPro はこの積分を Gauss–Legendre 求積で数値的に評価します（被積分関数は前方散乱方向に鋭いピークを持ちます。このピークを十分な精度で積分するため、散乱ベクトルの大きさを等比数列に従って区切り、対応する極角の区間ごとに積分します）。STEM の環状検出器に入る TDS や EBSD の後方散乱 TDS を表すときは、**同じ被積分関数** を検出器の角度範囲（環状領域や後方半球）に制限して積分します。

!!! note "異方性の原子変位パラメータを持つ原子"
    固有値問題に用いる吸収ポテンシャルの計算では、上の積分の $\mathbf g$ と $\mathbf h$ を $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$）に置き換える局所近似を使うため、値は $\mathbf G$ だけで決まります。等方性の原子変位を仮定する場合、$M_k$ はスカラーです。異方性の変位テンソル $\mathbf U_k$ を持つ原子では、平行ビーム（SAED）・HRTEM・歳差（PED）・CBED・STEM の計算は、代わりに、すべての散乱ベクトルにテンソルをそのまま使います。原子 $k$ の寄与は、Debye–Waller 因子を含めて

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    です。値は $\mathbf G$ だけでなく、入射の向きにも依ります。PED では入射方向ごとに吸収ポテンシャルを計算します。反射強度を平均した結果の表に表示する $U'_g$ は、歳差軸に沿って入射した場合の値です。CBED では、回折ディスク内の位置によって入射方向が異なります。ディスク中心に対応する結晶内部の入射方向を中心に、8 mrad 間隔の格子点で吸収ポテンシャルを計算し、各入射方向での値を双線形補間で求めます。20 keV と 200 keV、収束半角 30 mrad までの試験では、入射方向ごとに直接計算した場合との反射強度の相対二乗平均平方根（RMS）差は 0.001 % 未満でした。ディスク中心の入射方向からの角度が 60° を超える場合は、その方向について直接計算します。また、格子点の数値表に必要なメモリが 1 GiB を超える場合は、すべての入射方向について直接計算します。CBED の **スポットの詳細情報** に表示される $U'_g$ は、ディスク中心の入射方向に対する値です。CBED で「弱い回折波の補正」を選んだ場合、弱い回折波の影響を補正するためのビーム選択には、従来の吸収ポテンシャルを使います。STEM の方法が **入射方向別** のときも、プローブ中心に対応する結晶内部の入射方向を中心に、同じ間隔で格子点を設定します。各格子点での値を補間して、収束電子線を構成する各入射波の伝播に用いる吸収ポテンシャルを求めます。石英 [123]、20 keV、収束半角 15 mrad の試験では、各方向について直接計算した像との差は 0.0001 % 未満でした。STEM の **行列共有** は、この吸収ポテンシャルを使いません ([STEM 計算](stem.md#shared-matrix)を参照)。環状検出器に入る TDS 強度を求めるカーネルでも、すべての散乱ベクトルにテンソルをそのまま使います (v.4.957 以前は、$\mathbf G$ の方向のスカラー $M_k$ を使っていました)。EDX のイオン化カーネルでは、原子変位は $\mathbf G$ の Debye–Waller 因子だけに現れるので、$\mathbf G$ の方向のスカラーで正確に計算できます。**オプション ▸ 吸収に原子変位テンソルをそのまま使う** をオフにすると、v.4.954 以前 (CBED・STEM は v.4.955 以前) の吸収と同じく、$\mathbf G$ の方向のスカラー $M_k$ を積分の全体に使います。STEM の方法が **入射方向別** のときは、検出器カーネルも v.4.957 以前と同じ形になります。この近似では、熱振動によるポテンシャルの変動の分散を正しく表せない場合があります。そのため、原子変位の異方性が強いと、吸収行列に物理的に不合理な負の固有値が現れることがあります。この設定を変更しても、EBSD、ALCHEMI、菊池線の計算と、STEM の EDX のイオン化カーネルには影響しません。STEM の **行列共有** にも影響せず、常に原子変位テンソルを使います。運動学的計算の **スポットの詳細情報** に表示される $U'_g$ も変わりません。Spot ID で動力学的回折計算を用いて精密化する場合は、CBED の計算を使うため、この設定が適用されます。すべてのサイトの変位パラメータが等方性の結晶では、どちらでも同じ値です。

被積分関数に含まれる電子散乱因子 $f_{e,k}$ は、元素と散乱変数の範囲に応じて、数値表と近似式を組み合わせて求めます。**$Z = 1\text{–}86$ の中性原子**では、$0 \le s \le 6$ Å⁻¹ は **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)。[電子散乱因子](../a2-beam-interaction/scattering-factor.md)を参照）の第一原理 $f_e$ を、$s > 6$ Å⁻¹ は **Mott–Bethe の関係式** を Waasmaier–Kirfel の X線原子散乱因子 $f_0(s)$ で直接評価した値を使います。**6 Å⁻¹ を超える領域では、Temari の計算値は使いません。** $s = 6$ Å⁻¹ で計算方法を切り替える際に、両者の値が一致するような補正は行いません。境界での相対的な不連続は、Si・Fe・Au で 0.005〜0.041 % です。dataset-factors v2.0.0 が収録していない $Z = 87\text{–}98$ では、$s$ が小さい領域に **Peng の5個のガウス関数による近似** を使い、$1.5\text{–}2.5$ Å⁻¹ の範囲で、Peng の近似値から Mott–Bethe の関係式による値へ滑らかに移行するよう補間します。イオンを割り当てた原子でも、吸収の計算には中性原子の散乱因子を使います。メインウィンドウの **オプション ▸ イオン散乱因子を使用** を有効にしても同じで、このオプションで変わるのは弾性散乱の係数 $U_g$ だけです。この積分に主に寄与する大きな角度の散乱は、イオンの価数ではなく核電荷で決まります。また、イオンの Peng の近似式の有限部分だけ（クーロン項を除いたもの）を使うと、強度が正しくなりません。 <!-- 261225Cl 変更: 吸収はいつも中性原子の因子 -->大きな $s$ の領域で Mott–Bethe の関係式を使う理由は、ガウス関数の和による近似が $s \gtrsim 2$ Å⁻¹ で実際の散乱因子より急速に減少するためです。ガウス関数は指数関数的に減衰しますが、実際の $f_e$ は $1/s^2$ に比例して減少します。後方散乱では $s$ が $k_{vac}$ 程度（200 kV で約 40 Å⁻¹）に達するため、ガウス関数による近似だけでは散乱因子を何桁も過小評価します。Mott–Bethe の関係式に用いる $f_0(s)$ の近似式は、適用範囲外で負の方向に発散することがあるため、値を $[0, Z]$ の範囲に制限します。

!!! note "大きな散乱変数の領域で Mott–Bethe の関係式を使うことによる影響"
    $s > 6$ Å⁻¹ の部分は $f'(0)$ の 1.5〜4.7 % を占めます（80〜300 kV、$B = 0.3\text{–}1.0$ Å²、Si・Fe・Au、$|\mathbf g|/2 \le 25$ nm⁻¹。20 kV では 1.3〜3.7 %）。大きな $s$ の領域で散乱因子のモデルを変更しても、$f'$ の変化は $f'(0)$ の 0.04〜0.43 % にとどまります。従来は、Peng の近似値を 1.5〜2.5 Å⁻¹ の範囲で Mott–Bethe の関係式による値に補間していました。6 Å⁻¹ 以下でこの方法を Temari の数値表に変更したときの差は、$f'$ では $f'(0)$ の 0.06〜0.27 %、シミュレーションの観測量（CBED・STEM・HRTEM）では 0.45 % 以下です（相対 L2 ノルム。Si・Au・石英・黒鉛・Fe₃O₄、80〜300 kV、$B = 0.3\text{–}1.0$ Å²、STEM と HRTEM は厚さ 10 nm と 20 nm、CBED は 20〜100 nm）。Temari の表は数値計算によるもので、誤差の厳密な上限は保証されていません（`certification_status = not_certified`）。

!!! note
    $f_e$ をガウス関数の和だけで近似する場合、この積分はガウス関数の二重和として解析的に求められます。以前の ReciPro はこの解析式を使って吸収散乱因子を計算していました。現在は、大きな $s$ の領域で Mott–Bethe の関係式を使うため、従来の解析式に代えて数値積分を行います。ガウス関数の和だけを使う条件では、数値積分の結果が従来の解析式と一致することを確認しています。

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

通常の SAED（Selected Area Electron Diffraction）は、入射方向が1つの **平行ビーム回折**として扱います。CBED のように絞り内の多数の $\mathbf K$ を走査せず、現在の結晶方位と加速電圧から 1 つの入射波数ベクトル $\mathbf k_0$ を決め、その条件で反射 $\mathbf g$ ごとの位置と強度を評価します。

計算の流れは次のように整理できます。

1. 結晶方位、加速電圧、波長、カメラ長、検出器の配置から入射波数ベクトル $\mathbf k_{vac}$ と検出器面を決める。
2. 平均内部ポテンシャル $U_0$ による屈折を考慮し、結晶中の基準となる波数ベクトル $\mathbf k_0$ を求める。
3. 候補となる逆格子ベクトル $\mathbf g$ を列挙し、$Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ や励起誤差 $S_g$ でエワルド球からのずれを評価する。
4. 反射ごとの強度を、選択した強度モードで計算する。
5. $\mathbf k_0+\mathbf g$ の方向を検出器面へ投影し、スポット位置として描画する。

ReciPro の SAED には、主に次の強度モードがあります。

| モード | 計算内容 | 主な用途 |
|--------|----------|----------|
| 励起誤差のみ考慮 | 反射がエワルド球にどれだけ近いかだけで強度を見積もる。構造因子は使わない。 | スポット位置や晶帯軸の幾何を素早く確認する。 |
| 運動学的効果 | $\lvert F_{\mathbf g}\rvert^2$ と励起誤差による減衰で強度を与える。多重散乱は扱わない。 | 薄い試料、弱い回折、消滅則の確認。 |
| 動力学的効果 | このページで説明した Bloch 波法で透過係数 $T_{\mathbf g}(t)$ を求め、$I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ とする。 | 厚さ依存、多重散乱、強い反射を含む電子回折。 |

「球の断面」「ガウス関数」などの逆格子点表示モードは、主にスポットの描画プロファイルを決める設定です。動力学的効果を選んだ場合、物理的な反射強度は Bloch 波計算の $|T_{\mathbf g}|^2$ で決まり、その強度が表示プロファイルへ割り当てられます。

PED では、歳差運動に伴って変化する各入射方向で平行ビームの回折強度を求め、積分します。CBED では、絞り内の各入射方向で求めた回折強度を、対応するディスク内の位置に表示します。

---

## 平均内部ポテンシャルと屈折

電子が真空から結晶へ入ると、平均内部ポテンシャル $U_0$ により結晶内では電子の波数が真空中の値からわずかに変化します。表面に平行な成分は境界条件で保存されるため、真空中の入射波数ベクトル $\mathbf k_{vac}$ と結晶中の基準となる波数ベクトル $\mathbf k_0$ は

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

と書けます。ここで $x$ は表面法線方向の補正量で、次の二次方程式から決まります。

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

この屈折補正を入れた $\mathbf k_0$ が、[概要ページ](index.md) の $P_g$、$Q_g$、励起誤差、そして構造行列 $\mathbf A$ の評価に使われます。吸収ポテンシャルにも $\mathbf g=\mathbf 0$ 成分 $U'_0$ があり、これは結晶中を進む波全体に共通する平均減衰として働きます。

---

## ビーム選択

Bloch 波計算では、無限個の逆格子ベクトルをそのまま扱うことはできないため、有限個の反射 $\{\mathbf g\}$ を選びます。ReciPro では、逆格子ベクトルの長さとエワルド球からのずれを合わせた評価量

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

を用い、$R_{\mathbf g}$ の小さい反射から採用します。これは「短い逆格子ベクトルで、かつ励起条件に近い反射」を優先する選択です。

すべての反射を順位付けするわけではありません。まず、エワルド球からのずれが一定の範囲内にある反射を、逆格子の原点から順に探索して約 $8N$ 個を目安に集め、順位付けの候補とします。$N$ 本には入射波を含みます。既定では、選択の境界で評価値が同点とみなされる反射をまとめて採用するため、実際のビーム数が $N$ を超えることがあります。$N$ を増やしても、エワルド球からのずれの許容範囲は変わりません。そのため、ビーム数を変えて計算結果を比較するだけでは、この許容範囲が結果に及ぼす影響を評価できません。同じ結晶でも、面心格子の対称性を使って記述する場合と、対称性を展開して P1 として記述する場合とでは、候補の選択条件と探索範囲が変わり、計算に用いる反射の集合が異なることがあります。STEM は別の規則を使います（[9.2. STEM シミュレーション](../../9-hrtem-stem-simulator/2-stem-simulation.md) を参照）。

実用上は、ブロッホ波の指定本数を増やしたときに強度や像がどの程度変わるかを確認することが重要です。多数の反射が強く励起される晶帯軸入射条件や HOLZ 線を含む CBED では、数百本程度の反射が必要になることがあります。一方、オフゾーン条件ではより少ない反射数で収束する場合もあります。

---

## ソルバーの選択

有限個の反射を選んだ後、ReciPro は主に二つの方法で透過係数を求めます。

| 方法 | 特徴 | 使う計算 |
|------|------|----------------|
| 固有値法 | 構造行列 $\mathbf A$ を対角化し、固有値 $\lambda^{(j)}$ と固有ベクトル $C_{\mathbf g}^{(j)}$ を求める。厚さ依存は $e^{2\pi i\lambda^{(j)}t}$ の評価で済む。 | SAED、PED、HRTEM、ALCHEMI、EBSD、STEM の **入射方向別**、CBED で **ソルバ** を **Eigenproblem** にしたとき |
| 行列指数関数法 | 散乱行列 $\exp(2\pi i\mathbf A t)$ を直接評価する。固有値分解を明示的に使わない。 | CBED で **ソルバ** を **Auto** (既定) または **Matrix exponential** にしたとき |

どちらの方法も、同じ Bethe 方程式を解きます。使う方法は計算の種類で決まり、CBED だけは **ソルバ** で選べます。ネイティブライブラリが使えるときはそれを使い、使えないときは .NET で計算します。そのとき、CBED の **Auto** は固有値法になります。STEM の既定の **行列共有** は、どちらの方法も使わず、波を原子の層に順に通して計算します（[計算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) を参照）。

---

## 収束確認

動力学的回折計算では、計算に含める反射の数が十分かどうかを確認する必要があります。ビーム数を $N-\Delta N$ から $N$ に増やしたときの相対変化

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

を見れば、強度や像が反射数に対して安定しているかを確認できます。STEM では検出器の角度範囲ごとの像強度、CBED ではディスク内の HOLZ 線、EBSD ではマスターパターンの菊池バンドの幅や背景も比較してください。ビーム数を増やしたときに、解析対象の特徴が変化しなくなるかを確認できます。

---

## 関連項目

- [付録 A3. Bloch波法による動力学計算の概要](index.md)
- [7.1. SAEDシミュレーション](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBEDシミュレーション](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 回折シミュレータ](../../7-diffraction-simulator/index.md)
