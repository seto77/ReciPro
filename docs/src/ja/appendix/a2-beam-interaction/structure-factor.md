# 構造因子

原子散乱因子は1個の原子による散乱振幅を表します。**構造因子** は、単位胞内のすべての原子からの散乱波を、位相を考慮して足し合わせたものです。**反射** タブには、構造因子の実部・虚部・絶対値・絶対値の二乗（`F_real`・`F_inv`・$\lvert F\rvert$・$F^2$）を表示します。これらの量を使って、原子散乱因子から回折強度を求めます。

=== "X線"
    ![反射 — X線](../../../assets/cap-ja-auto/FormBeamInteraction-xray-reflections.png)

=== "電子線"
    ![反射 — 電子線](../../../assets/cap-ja-auto/FormBeamInteraction-electron-reflections.png)

=== "中性子線"
    ![反射 — 中性子線](../../../assets/cap-ja-auto/FormBeamInteraction-neutron-reflections.png)

---

## 単位胞内の原子からの散乱波の干渉

反射 $\mathbf g = (hkl)$ の構造因子は、各原子の分率座標 $\mathbf r_j = (x_j,y_j,z_j)$ による位相差を考慮し、各原子の散乱因子に占有率と Debye–Waller 因子を掛けて足し合わせたものです。

$$F_{\mathbf g} = \sum_{j} o_j\, f_j(s,E)\, T_j(\mathbf g)\, \exp\!\left(-2\pi i\,(h x_j + k y_j + l z_j)\right).$$

- $o_j$ : サイト **占有率**(部分占有・混合占有のための分率)。
- $f_j(s,E)$ : 現在のビームに対する原子 $j$ の散乱因子 — X線では ReciPro の [位相規約](index.md#位相規約) で $f_0+f'-if''$、電子線では $f_e$、中性子線では $b$。
- $T_j(\mathbf g)$ : Debye–Waller 因子(後述)。
- 指数部の $-2\pi i$ の符号は ReciPro の [規約](index.md#位相規約) に従います。

運動学的回折強度は、構造因子の絶対値の二乗に比例します。

$$I_{\mathbf g} \;\propto\; \lvert F_{\mathbf g}\rvert^2 = F_\text{real}^2 + F_\text{inv}^2 ,$$

表の $F^2$ 列には、構造因子の絶対値の二乗を表示します。`F_real`・`F_inv` は複素構造因子の実部・虚部です。散乱因子が実数でも、非中心対称構造(や原点の取り方)では $F_{\mathbf g}$ は一般に複素数になります。X線異常分散(複素 $f$)や複素中性子散乱長は、さらに虚部を加えます。`F_inv` がすべての反射で 0 になるのは、構造が中心対称で原点を対称心に取り、かつすべての因子が実数のときだけです。

---

## Debye–Waller 因子

原子が平衡位置のまわりで熱振動すると、時間平均した散乱密度の分布が広がり、特に高角反射の散乱振幅が小さくなります。等方的な振動では

$$T_j = \exp\!\left(-B_j\, s^2\right), \qquad B_j = 8\pi^2\langle u_j^2\rangle,$$

ここで $\langle u_j^2\rangle$ は散乱方向に沿った平均二乗変位、$B_j$ は等方性変位パラメータ(Å²)です。異方的な振動はこれを

$$T_j = \exp\!\left(-2\pi^2\,\mathbf g^{\mathsf T}\!\mathbf U_j\,\mathbf g\right)$$

に一般化します($\mathbf U_j$ は変位テンソル、$\mathbf g$ は逆格子ベクトルで $|\mathbf g|=1/d$、$Q=2\pi\lvert\mathbf g\rvert$ ではない)。Debye 固体では、平均二乗変位そのものが温度 $T$・原子質量 $M$・Debye 温度 $\Theta_D$ の関数です。

$$\langle u^2\rangle = \frac{3\hbar^2}{M k_B \Theta_D}\left[\frac14 + \left(\frac{T}{\Theta_D}\right)^2\!\int_0^{\Theta_D/T}\frac{x}{e^x-1}\,dx\right],$$

したがって $B$ は温度とともに増え、重い原子では小さくなります。ReciPro では、この Debye モデルから $B_j$ を計算せず、データに収録された値またはユーザーが入力した値を使います。v.4.955 以降の運動学的計算と動力学的計算では、負の $B_j$ や負の $U_\mathrm{iso}$ を 0 とみなします。異方性変位テンソルを使う場合は、対称等価な原子サイトごとに、散乱ベクトル方向の変位パラメータが負となる場合に限って、その値を 0 とみなします。このため、$T_j$ は 1 を超えません。**散乱因子** タブでも、散乱因子に $T_j$ を掛けて、$e^{-Bs^2}$ による減衰をグラフに反映できます。温度が高いほど、また $s$ が大きいほど、この減衰は大きくなります。熱振動によって Bragg 反射の強度の一部が熱散漫散乱に移るためです。動力学的回折理論では、コヒーレントな回折波のこの減衰を吸収ポテンシャルで表します（[付録 A3](../a3-bloch-wave/index.md)）。

---

## 系統消滅と散乱波の偶然の打ち消し合い

反射が **消える** 理由は2つあります。

- **系統的(空間群による)消滅.** 複合格子の並進（体心・面心・底心など）や、並進成分を持つ対称要素(らせん軸・映進面)は、原子の種類や占有するワイコフ位置にかかわらず、その空間群に属するすべての結晶で、特定の反射を *系統的に* 消滅させます。これらが **禁制反射を非表示** の根拠です。
- **散乱波の偶然の打ち消し合い** — 特定の結晶構造では、各原子からの散乱波が打ち消し合って、反射強度が非常に小さくなることがあります。この反射は対称性によって禁制になっているわけではなく、組成や原子位置が変わると強くなることがあります。これらは消滅則では除外されません。

系統消滅は、対称操作で互いに関係づけられる原子からの散乱波が、位相差によって打ち消し合う現象です。複合格子に特有の並進（体心・面心・底心などの中心化並進）$\mathbf t_\alpha$ に対し、構造因子は共通因子

$$F_{\mathbf g} \propto \sum_\alpha e^{-2\pi i\,\mathbf g\cdot\mathbf t_\alpha}$$

を持ち、これが特定の $hkl$ で 0 になります。体心($\mathbf t = \tfrac12,\tfrac12,\tfrac12$)では

$$1 + e^{-\pi i (h+k+l)} = 0 \quad\Longleftrightarrow\quad h+k+l \ \text{が奇数}.$$

代表的な系統消滅は次のとおりです。

| 対称要素 | 消滅条件 | 影響する反射 |
|---|---|---|
| $I$(体心) | $h+k+l$ 奇数 | すべての $hkl$ |
| $F$(面心) | $h,k,l$ の偶奇が混在 | すべての $hkl$ |
| $C$(C 底心) | $h+k$ 奇数 | すべての $hkl$ |
| $2_1$ らせん $\parallel b$ | $k$ 奇数 | $0k0$ |
| $a$ 映進 $\perp b$ | $h$ 奇数 | $h0l$ |
| $c$ 映進 $\perp b$ | $l$ 奇数 | $h0l$ |

複合格子による消滅則は、すべての反射に適用されます。らせん軸による消滅則は対応する逆格子の点列に、映進面による消滅則は対応する逆格子面に限って適用されます。これが空間群の判別に使える理由です。

---

## Friedel 則とその破れ

散乱因子が実数(非共鳴)の構造では、和の複素共役をとり $\mathbf g$ の符号を反転すると(見やすさのため実数の重み $o_j T_j$ は省略)、直ちに

$$F_{-\mathbf g} = \sum_j f_j\, e^{+2\pi i\,\mathbf g\cdot\mathbf r_j} = \left(\sum_j f_j\, e^{-2\pi i\,\mathbf g\cdot\mathbf r_j}\right)^{*} = F_{\mathbf g}^{*}, \qquad\text{ゆえに}\qquad \lvert F_{hkl}\rvert = \lvert F_{\bar h\bar k\bar l}\rvert \quad\text{(Friedel 則)}$$

が得られます。このとき結晶が非中心対称でも回折は中心対称的に見えます。**異常分散はこれを破り得ます。** 構造因子を、原子散乱因子の実部に由来する項と虚部に由来する項に分け、ReciPro の $f = f_0 + f' - i f''$ 規約で $F_{\mathbf g} = A_{\mathbf g} - i B_{\mathbf g}$、$F_{-\mathbf g} = A_{\mathbf g}^{*} - i B_{\mathbf g}^{*}$ と書くと、**Bijvoet 差** は

$$\lvert F_{\mathbf g}\rvert^2 - \lvert F_{-\mathbf g}\rvert^2 = -4\,\operatorname{Im}\!\left(A_{\mathbf g}\, B_{\mathbf g}^{*}\right)$$

となり、$A_{\mathbf g}$ と $B_{\mathbf g}$ がともに 0 でなく、両者の位相差が $\pi$ の整数倍でないときに限り、差が生じます。中心対称構造や、すべての原子の散乱因子が共通の複素数の実数倍である場合は、差が 0 になります。この強度差を利用すると、非中心対称結晶の絶対構造を決定できます。ReciPro でも、吸収端近傍の X線エネルギーを選ぶと、Friedel 対で $\lvert F\rvert$ が異なる場合があります。構造因子の虚部 `F_inv` は、異常分散がなくてもゼロにならないことがあります。

---

## 構造因子から粉末強度へ

**粉末回折(BB光学系)強度** を有効にすると、結晶粒がランダムに配向した多結晶を仮定し、多重度とローレンツ・偏光因子を考慮して $\lvert F\rvert^2$ を相対粉末強度に変換します。

$$I_{hkl} \;\propto\; m_{hkl}\, \lvert F_{hkl}\rvert^2\, L p(\theta),$$

- $m_{hkl}$ : **多重度** — 同じ $2\theta$ に重なる対称等価な面の数(表の *多重度* 列)。
- $Lp(\theta)$ : Bragg–Brentano 光学系の **ローレンツ・偏光** 因子 $Lp = \dfrac{1+\cos^2 2\theta}{\sin^2\theta\,\cos\theta}$。低角側のピークの相対強度を大きくします。

このモードでは等価面が1本の線にまとめられるため、ReciPro は *等価な反射をまとめて表示*・*禁制反射を非表示* も自動的にオンにします。

---

## 関連項目

- [原子散乱因子](scattering-factor.md) — 構造因子の計算に用いる原子散乱因子 $f_j$。
- [減衰・輸送](attenuation-transport.md) — 物質中でのビームの減衰と電子の減速。
- [3. ビーム相互作用 → 反射タブ](../../3-beam-interaction.md#反射タブ)
- [付録 A3. 動力学回折](../a3-bloch-wave/index.md) — $\lvert F\rvert^2$(運動学的)では足りなくなるとき。
