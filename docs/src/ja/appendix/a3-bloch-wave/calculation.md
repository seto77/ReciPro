# 動力学計算（共通コア）

ReciPro の回折・結像シミュレータが共通に使う **Bloch 波法（Bethe 法）による動力学的回折計算** を説明します。各シミュレータに固有の計算手順は、次の節とページにあります。

- [平行ビーム SAED](#parallel-beam-saed)
- [HRTEM 像形成](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

基礎理論は [付録 A3. Bloch波法による動力学計算の概要](index.md) を参照してください。

---

## 定数

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : 相対論補正係数。$E$ : 加速電圧。$m_0$, $m$ : 電子の静止質量・相対論的質量。
- $\Omega$ : 単位胞の体積。
- $k_{vac}$ : 真空中での電子の波数。

---

## 弾性散乱に対する結晶ポテンシャル

位置 $\mathbf r_k$ の原子 $k$ の占有率を $o_k$ とすると、弾性散乱に対する結晶ポテンシャルのフーリエ係数は次のように表せます。位相因子の符号は付録 A2 と同じです。行を $\mathbf g$、列を $\mathbf h$ とすると、以下では $\mathbf g-\mathbf h$ を使います。

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子の **原子散乱因子** には、既定で Kirkland モデルを使います。$q_K=|\mathbf g|=2s$ とすると、元素ごとの係数 $a_i,b_i,c_i,d_i$ を使って

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

と表します。Kirkland の係数表では $q_K$ の単位は Å⁻¹、$f_k$ の単位は Å です。一方、Peng モデルの5項のガウス近似（イオンでは有限部分）は次の式です。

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
    回折シミュレータの **スポットの詳細情報** の表に表示される $U_{\mathbf g}$ と $V_{\mathbf g}$ は、相対論補正係数 $\gamma$ を掛ける前の数値です。

---

## 吸収ポテンシャル（熱散漫散乱）

熱散漫散乱（TDS）を表す虚（吸収）ポテンシャルは

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

であり、**吸収散乱因子** は、弾性散乱因子 $f_e$ を Ewald 球面上で畳み込む積分

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

です。$\mathbf K$ は半径 $k_{vac}$ の球面上を走る **散乱後の** 波数ベクトル、$\mathrm d\Omega$ はその立体角要素です。散乱ベクトル $\mathbf K-\mathbf k_{vac}$ を使うと、2つの引数は $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$、$s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$ と書けます。ReciPro はこの積分を Gauss–Legendre 求積で数値的に評価します。STEM の環状検出器に入る TDS や EBSD の後方散乱 TDS を表すときは、**同じ被積分関数** を検出器の角度範囲（環状領域や後方半球）に制限して積分します。

!!! note "異方性の原子変位パラメータを持つ原子"
    固有値問題に用いる吸収ポテンシャルの計算では、上の積分の $\mathbf g$ と $\mathbf h$ を $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$）に置き換える局所近似を使うため、値は $\mathbf G$ だけで決まります。異方性の変位テンソル $\mathbf U_k$ を持つ原子では、平行ビーム（SAED）・HRTEM・歳差（PED）・CBED・STEM の計算は、スカラーの $M_k$ の代わりに、すべての散乱ベクトルにテンソルをそのまま使います。原子 $k$ の寄与は、Debye–Waller 因子を含めて

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    です。値は $\mathbf G$ だけでなく、入射の向きにも依ります。

    - **PED** : 入射方向ごとに計算します。反射強度を平均した結果の表に表示する $U'_g$ は、歳差軸に沿って入射した場合の値です。
    - **CBED** と STEM の **入射方向別** : 8 mrad 間隔の入射方向で計算し、その間を補間します。入射方向ごとに直接計算した場合との差は、試験では、CBED の反射強度（相対 RMS）で 0.001 % 未満、STEM 像で 0.0001 % 未満でした。CBED の **スポットの詳細情報** に表示される $U'_g$ は、ディスク中心の入射方向に対する値です。
    - STEM の **入射方向別** の検出器カーネル : 環状検出器に入る TDS 強度の計算にも、テンソルをそのまま使います。EDX のイオン化カーネルでは、原子変位は $\mathbf G$ の Debye–Waller 因子だけに現れるので、$\mathbf G$ の方向のスカラーで正確に計算できます。
    - STEM の **行列共有** : この吸収ポテンシャルを使わず、常に原子変位テンソルで計算します（[STEM 計算](stem.md#shared-matrix)を参照）。

    **オプション ▸ 吸収に原子変位テンソルをそのまま使う** をオフにすると、$\mathbf G$ の方向のスカラー $M_k$ を積分の全体に使います（STEM の **入射方向別** では、検出器カーネルにも）。この近似では、熱振動によるポテンシャルの変動の分散を正しく表せず、原子変位の異方性が強いと、吸収行列に物理的に不合理な負の固有値が現れることがあります。EBSD、ALCHEMI、菊池線の計算、STEM の **行列共有** と EDX のイオン化カーネル、運動学的計算の **スポットの詳細情報** に表示される $U'_g$ は、この設定では変わりません。ただし、**入射方向別** の EDX 像は、プローブの伝播を通じて変わります。

被積分関数に含まれる電子散乱因子 $f_{e,k}$ には、次の値を使います。

- **$Z = 1\text{–}86$ の中性原子** : $0 \le s \le 6$ Å⁻¹ は **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)。[電子散乱因子](../a2-beam-interaction/scattering-factor.md)を参照）の第一原理 $f_e$、$s > 6$ Å⁻¹ は **Mott–Bethe の関係式** を Waasmaier–Kirfel の X線原子散乱因子 $f_0(s)$ で直接評価した値。境界での相対的な不連続は、Si・Fe・Au で 0.005〜0.041 % です。
- **$Z = 87\text{–}98$** : $s$ が小さい領域は **Peng の5個のガウス関数による近似**。$1.5\text{–}2.5$ Å⁻¹ の範囲で、Mott–Bethe の関係式による値へ滑らかに移行させます。
- **イオンを割り当てた原子** : 中性原子の散乱因子。メインウィンドウの **オプション ▸ イオン散乱因子を使用** を有効にしても同じで、このオプションで変わるのは弾性散乱の係数 $U_g$ だけです。この積分に主に寄与する大きな角度の散乱は、イオンの価数ではなく核電荷で決まります。

大きな $s$ の領域で Mott–Bethe の関係式を使うのは、ガウス関数の和が $s \gtrsim 2$ Å⁻¹ で実際の $f_e$（$1/s^2$ に比例）より急速に減少するためです。後方散乱では $s$ が $k_{vac}$ 程度（200 kV で約 40 Å⁻¹）に達し、ガウス関数による近似だけでは散乱因子を何桁も過小評価します。

!!! note "大きな散乱変数の領域で Mott–Bethe の関係式を使うことによる影響"
    $s > 6$ Å⁻¹ の部分は $f'(0)$ の 1.3〜4.7 % を占めます（Si・Fe・Au、20 kV と 80〜300 kV）。この領域の散乱因子のモデルを変更しても、$f'$ の変化は $f'(0)$ の 0.04〜0.43 % にとどまります。Temari の表は数値計算によるもので、誤差の厳密な上限は保証されていません。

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

通常の SAED（Selected Area Electron Diffraction）は、入射方向が1つの **平行ビーム回折** として、次の順に計算します。

1. 結晶方位、加速電圧、波長、カメラ長、検出器の配置から入射波数ベクトル $\mathbf k_{vac}$ と検出器面を決める。
2. 平均内部ポテンシャル $U_0$ による屈折を考慮し、結晶中の基準となる波数ベクトル $\mathbf k_0$ を求める。
3. 候補となる逆格子ベクトル $\mathbf g$ を列挙し、$Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ や励起誤差 $S_g$ でエワルド球からのずれを評価する。
4. 反射ごとの強度を、選択した強度モードで計算する（[7.1. SAEDシミュレーション](../../7-diffraction-simulator/1-saed-simulation.md#強度計算) を参照）。**動力学的効果** では、このページの Bloch 波法で求めた $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ を使う。
5. $\mathbf k_0+\mathbf g$ の方向を検出器面へ投影し、スポット位置として描画する。

PED では、歳差運動に伴って変化する各入射方向でこの計算を行い、強度を積分します。

---

## 平均内部ポテンシャルと屈折

電子が真空から結晶へ入ると、平均内部ポテンシャル $U_0$ により波数がわずかに変化します。表面に平行な成分は境界条件で保存されるため、真空中の入射波数ベクトル $\mathbf k_{vac}$ と結晶中の基準となる波数ベクトル $\mathbf k_0$ は

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

と書けます。ここで $x$ は表面法線方向の補正量で、次の二次方程式から決まります。

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

この $\mathbf k_0$ を、[概要ページ](index.md) の $P_g$、$Q_g$、励起誤差、構造行列 $\mathbf A$ の評価に使います。吸収ポテンシャルにも $\mathbf g=\mathbf 0$ 成分 $U'_0$ があり、結晶中を進む波全体に共通する平均減衰として働きます。

---

## ビーム選択

Bloch 波計算に含める有限個の反射 $\{\mathbf g\}$ は、逆格子ベクトルの長さとエワルド球からのずれを合わせた評価量

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

の小さい順に選びます。短い逆格子ベクトルで、かつ励起条件に近い反射が優先されます。ただし、STEM では別の方法で選びます（[9.2. STEMシミュレーション](../../9-hrtem-stem-simulator/2-stem-simulation.md)）。

順位付けの候補は、エワルド球からのずれが一定の範囲内にある反射で、逆格子の原点から順に約 $8N$ 個を目安に集めます。$N$ は指定したビーム数で、入射波を含みます。既定では、選択の境界で評価値が同点とみなされる反射をまとめて採用するため、実際のビーム数が $N$ を超えることがあります。$N$ を増やしてもエワルド球からのずれの許容範囲は変わらないので、ビーム数を変えて比較しても、この許容範囲が結果に及ぼす影響は分かりません。同じ結晶でも、面心格子として記述する場合と P1 に展開して記述する場合とでは、計算に用いる反射の集合が異なることがあります。STEM は別の規則を使います（[9.2. STEM シミュレーション](../../9-hrtem-stem-simulator/2-stem-simulation.md) を参照）。

多数の反射が強く励起される晶帯軸入射条件や HOLZ 線を含む CBED では、数百本程度の反射が必要になることがあります。一方、オフゾーン条件ではより少ない反射数で収束する場合もあります。

---

## ソルバーの選択

透過係数は、次のどちらかの方法で求めます。どちらも同じ Bethe 方程式を解きます。

| 方法 | 特徴 | 使う計算 |
|------|------|----------------|
| 固有値法 | 構造行列 $\mathbf A$ を対角化し、固有値 $\lambda^{(j)}$ と固有ベクトル $C_{\mathbf g}^{(j)}$ を求める。厚さ依存は $e^{2\pi i\lambda^{(j)}t}$ の評価で済む。 | SAED、PED、HRTEM、ALCHEMI、EBSD、STEM の **入射方向別**、CBED で **ソルバ** を **Eigenproblem** にしたとき |
| 行列指数関数法 | 散乱行列 $\exp(2\pi i\mathbf A t)$ を直接評価する。 | CBED で **ソルバ** を **Auto** (既定) または **Matrix exponential** にしたとき |

CBED の **Auto** は、条件によって固有値法に切り替わります（[7.3. CBEDシミュレーション](../../7-diffraction-simulator/3-cbed-simulation.md) を参照）。STEM の既定の **行列共有** は、どちらの方法も使わず、波を原子の層に順に通して計算します（[計算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) を参照）。

---

## 収束確認

計算に含める反射の数が十分かどうかは、ビーム数を $N-\Delta N$ から $N$ に増やしたときの相対変化

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

で確認します。STEM では検出器の角度範囲ごとの像強度、CBED ではディスク内の HOLZ 線、EBSD ではマスターパターンの菊池バンドの幅や背景も比較してください。

---

## 関連項目

- [付録 A3. Bloch波法による動力学計算の概要](index.md)
- [7.1. SAEDシミュレーション](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBEDシミュレーション](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 回折シミュレータ](../../7-diffraction-simulator/index.md)
