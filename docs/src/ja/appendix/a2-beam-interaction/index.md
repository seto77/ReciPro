# 付録 A2. ビーム相互作用(固体物理的背景)

この付録では、[3. ビーム相互作用](../../3-beam-interaction.md) の画面に表示される数値を理解するために必要な **固体物理・散乱理論** を解説します。画面の操作は 3. ビーム相互作用を参照してください。

![ビーム相互作用ウィンドウ](../../../assets/cap-ja-auto/FormBeamInteraction.png)

ウィンドウの4つのタブに関係する理論を、次の順に説明します。

1. **[原子散乱因子](scattering-factor.md)** — *1個の原子* が各ビームをどう散乱するか。
2. **[構造因子](structure-factor.md)** — *単位胞内* の各原子からの散乱波がどう干渉するか(Debye–Waller 因子・消滅則を含む)。
3. **[減衰・輸送](attenuation-transport.md)** — 物質中でビームの強度がどう減衰し、電子がどう減速するか。
4. **[蛍光](fluorescence.md)** — 内殻電離に続いて起こる特性X線発光。

---

## 散乱の幾何と変数 $s$

入射・散乱波数ベクトルを $\mathbf k_i$, $\mathbf k_s$(弾性散乱なので $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$)とすると、**散乱ベクトル** とその大きさは

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : Bragg 角 — 全散乱角の *半分*。反射の表に表示されるのは散乱角 $2\theta$ です。
- $s = \dfrac{\sin\theta}{\lambda}$(Å⁻¹) : **散乱因子** タブの横軸。
- $d$ : 面間隔。Bragg 条件 $\lambda = 2d\sin\theta$ より $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$。ここで $\mathbf g$ は逆格子ベクトルで $|\mathbf g| = 1/d$。

画面に表示される各量の関係は次のとおりです。

| ウィンドウ上の量 | 記号 | 関係 |
|---|---|---|
| 反射表 | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| 反射表 | $2\theta$ | 全散乱角、$\sin\theta = \lambda s$ |
| 散乱因子タブ | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| 回折ピーク図 | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "単位"
    電子散乱因子の **Kirkland** モデルの変数は、$s$ ではなく $q_K = 2s = 1/d$ です([原子散乱因子](scattering-factor.md) 参照)。この $q_K$ は上の反射表の $q = 2\pi/d$ とは **別物** で、両者は $2\pi$ 倍だけ違います。

### Bragg・Laue・Ewald 球

散乱波が強め合うためには、入射波と散乱波の波数ベクトルの差が逆格子ベクトルに一致する必要があります(**Laue 条件**)。

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 .$$

$|\mathbf k_i|=|\mathbf k_s|=1/\lambda$ を使うと、これは

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

すなわち **Bragg の法則** $\lambda = 2d\sin\theta$ に帰着します。幾何的にはこれが **Ewald 球** の構成で、逆格子点が半径 $1/\lambda$ の球面上にあるときに反射が励起されます。(ここで $\mathbf g$ は $1/d$ 単位なので $\mathbf Q = 2\pi\mathbf g$。)

---

## 位相規約

ReciPro は結晶学の位相規約

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right)$$

すなわち指数部に **マイナス** 符号を持つ形で構造因子を計算します。この選択が、構造因子の虚部(反射表の `F_inv`)の符号と、異常分散を有効にしたときの Friedel 対の関係を決めます([構造因子](structure-factor.md) 参照)。

---

## 運動学的散乱と動力学的散乱

この付録は **単一(運動学的)散乱** を扱います。入射ビームが1回だけ散乱すると仮定し、回折振幅は構造因子に比例します。この近似は、X線や中性子線による粉末・不完全結晶・薄い試料の回折など、多重散乱の影響が小さい場合に適用できます。電子線の場合は、試料が *十分に薄い* ことが必要です(大きな完全結晶では X線でも動力学的になり、一次消衰で最強反射が弱められます)。

電子線は、ごく薄い結晶を除いて、試料から出るまでに何度も散乱します。反射間で強度が再分配されるため、$\lvert F\rvert^2$ だけでは測定強度を説明できず、[付録 A3](../a3-bloch-wave/index.md) の **動力学** 理論が必要です。この付録の散乱因子と構造因子は、どちらの計算でも使います。

運動学的極限でも、回折振幅は構造因子だけでは決まりません。厚さ $t$ のスラブを通して散乱波を足し合わせると

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t)$$

となります。ここで $S_{\mathbf g}$ は **励起誤差**(逆格子点と Ewald 球との距離)です。試料厚さを一定にすると、強度は $S_{\mathbf g}=0$ で最大になります。励起誤差がゼロでない場合には、強度は試料厚さに応じて振動し、厚さ縞の原因になります。

---

## 3つのプローブの比較

| | X線 | 電子線 | 中性子線 |
|---|---|---|---|
| 相互作用する相手 | 電子密度 $\rho_e$ | 静電ポテンシャル $V$ | 原子核(と不対スピン) |
| 相互作用の強さ | 弱い | 強い | 非常に弱い |
| 典型的な侵入深さ | µm – mm | nm – µm | mm – cm |
| 単一散乱は有効か | ほぼ常に | 薄膜のみ | ほぼ常に |
| 軽元素への感度 | 低い($\propto Z$) | 中程度 | しばしば優れる |

---

## 関連項目

- [3. ビーム相互作用](../../3-beam-interaction.md) — この付録が解説する GUI。
- [原子散乱因子](scattering-factor.md) ・ [構造因子](structure-factor.md) ・ [減衰・輸送](attenuation-transport.md) ・ [蛍光](fluorescence.md)
- [付録 A1. 座標系の定義](../a1-coordinate-system/1-orientation.md)
- [付録 A3. 動力学回折(Bloch波法)](../a3-bloch-wave/index.md) — これらの散乱因子を用いる多重散乱理論。
