# 減衰・輸送

このページでは、ビーム **全体** が固体中を進むときの強度の減衰と侵入深さ、さらに電子線の場合は電子の減速について説明します。

=== "X線"
    ![減衰・輸送 — X線](../../../assets/cap-ja-auto/FormBeamInteraction-xray-attenuations.png)

=== "電子線"
    ![減衰・輸送 — 電子線](../../../assets/cap-ja-auto/FormBeamInteraction-electron-attenuations.png)

=== "中性子線"
    ![減衰・輸送 — 中性子線](../../../assets/cap-ja-auto/FormBeamInteraction-neutron-attenuations.png)

---

## X線 — 吸収と屈折

### Beer–Lambert 減衰

単色 X線の透過強度は、物質中の経路長に対して指数関数的に減衰します。

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : **質量減衰係数**(cm²/g)— 物質の密度に依存せず、データ集などに掲載される量。
- $\mu$ : 実際の密度 $\rho$ における **線減衰係数**(cm⁻¹)。
- $1/\mu$ : **減衰長**(強度が $1/e$ になる)。
- $\text{HVL} = \ln 2/\mu$ : **半価層**。
- $T = e^{-\mu t}$ : 厚さ $t$ の試料の透過率。

### $\mu/\rho$ の内訳

全質量減衰係数は、次の3つの過程による質量減衰係数の和です。タブには各成分のグラフも表示されます。

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

化合物の質量減衰係数は、各元素の質量減衰係数を質量分率で重み付けして足し合わせた値です。線減衰係数は、各元素の原子断面積にその元素の数密度を掛けてから足し合わせます。

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

ここで $w_i$ は質量分率、$n_i$ は数密度です。3つの成分は次のとおりです。

- **光電吸収** $\tau$ — 原子が光子を吸収し、束縛電子を放出します。低エネルギーで支配的で、吸収端の間ではおおよそ $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ で減少します。内殻電子が放出されると、[蛍光](fluorescence.md) が生じることがあります。
- **Rayleigh(コヒーレント)** 散乱 — 束縛電子による弾性散乱で、コヒーレント形状因子 $F(q)$ に関係します。
- **Compton(インコヒーレント)** 散乱 — 弱く束縛された電子による非弾性散乱で、インコヒーレント散乱関数 $S(q)$ に関係し、光子エネルギーが高いほど全減衰に占める割合が大きくなります。散乱された光子は波長が

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi)$$

  だけ変化します。

**吸収端** は、光子エネルギーがある殻($K$, $L_3$, …)の結合エネルギーを越え、$\tau$ が急上昇する点です。**ジャンプ比** は吸収端の直前と直後で $\mu/\rho$ が増える倍率です。**質量エネルギー吸収係数** $\mu_\text{en}/\rho$ は $\mu/\rho$ のうち局所にエネルギーを付与する部分(散乱・蛍光光子が持ち去るエネルギーを除く)です。

### 屈折・臨界角・SLD

固体の X線屈折率は **1 よりわずかに小さく**、

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i)$$

と書けます($n_i$ は元素 $i$ の数密度、$r_e$ は古典電子半径)。$\mu_\text{abs}$ は $f''$ に結びつく吸収成分で、Rayleigh 散乱と Compton 散乱も含む全線減衰係数 $\mu$ と一致するとは限りません。$\delta>0$ のとき、X線は、表面から測った入射角（かすめ角）が **臨界角** $\alpha_c$

$$\alpha_c \simeq \sqrt{2\delta}$$

以下で **全反射** を起こします(吸収があると反射率は 1 を下回ります)。吸収端のすぐ上では $\delta$ が負になることもあり、その場合は臨界角が存在せず、ReciPro も値を返しません。**散乱長密度** の実部 $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$ が $\delta$ を決め、反射率測定で使う中性子 SLD の X線版にあたります。臨界角 $\alpha_c$ は、タブの表では **θc** と表示されます。

---

## 電子線 — 散乱・減速・飛程

固体中の高速電子は **散乱**(向きを変える)と **エネルギー損失**(連続的に減速)の両方を起こします。

### 弾性散乱と平均自由行程

弾性断面積 $\sigma_\text{el}$ は、1個の原子による弾性散乱の起こりやすさを表します。ReciPro は **NIST Mott** 断面積(遮蔽原子ポテンシャル中の相対論的 Dirac 方程式の部分波解)の表を **50 eV – 36.4 keV** で用い、範囲外や表にない元素では **遮蔽 Rutherford** 近似に自動的に切り替えます。両者は境界で完全に滑らかにつながるとは限りません。全断面積は微分断面積の角度積分です。

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

ここで遮蔽パラメータ $\eta$ が、遮蔽を考慮しない Rutherford 散乱断面積が前方で発散するのを防ぎます。どちらの方法でも、電子は相対論的に扱います。弾性散乱断面積から、次の式で

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}}$$

マクロ散乱係数と **弾性平均自由行程**（次の弾性散乱までに電子が進む距離の平均）を求めます。

### 阻止能と非弾性損失

入射電子は、主に試料中の電子の励起（電離やプラズモン励起）によってエネルギーを失います。**阻止能** は正の量として

$$S(E) = -\frac{dE}{ds} > 0$$

と定義されます。ここで $s$ は軌跡に沿った **経路長** で、散乱変数 $\sin\theta/\lambda$ とは別物です。阻止能のグラフの縦軸は、この $S$ です。keV 領域でのエネルギー依存性は、おおよそ次の **Bethe** の式

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J}$$

に従います($J$ は固体の **平均励起エネルギー**)。ReciPro は電子の衝突阻止能に **相対論的 Bethe** の式を使い、$J$ を **Joy–Luo (1989)** の補正式 $J' = J/(1 + kJ/E)$ の値に置き換えます($k = 0.0299\ln Z + 0.7307$、$E$ と $J$ は keV)。**非弾性平均自由行程**(IMFP)は電子が次の非弾性散乱を受けるまでに進む距離の平均で、**TPP-2M** の予測式

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]}$$

で求めます($E$ は eV、$\lambda_\text{in}$ は Å、$E_p$ は **プラズモンエネルギー**、パラメータ $\beta_\text{T},\gamma_\text{T},C,D$ は $E_p$・密度・バンドギャップ・価電子数から求めます)。

### 2種類の飛程

- **CSDA 飛程** : 連続減速近似のもとで、阻止能の逆数をエネルギーについて積分した、電子が減速する間の総経路長です。

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(低エネルギーカットオフ $E_\text{cut}$ より下では、上に示した Bethe の近似式は成り立ちません。)

- **Kanaya–Okayama 飛程** : 散乱によって電子の進行方向が変わることを考慮した、**侵入深さ**(総経路長ではありません)の経験式です。

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{は keV}).$$

---

## 中性子線 — マクロ断面積と 1/v 則

中性子線では、天然同位体組成の元素ごとの **核断面積** を使って減衰を計算し、エネルギーに対する減衰曲線は表示しません。ビームは、コヒーレント・インコヒーレント・吸収の各成分の和であるマクロ全断面積によって減衰します。

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t}.$$

減衰長は $1/\Sigma_\text{total}$ です。多くの核種では、吸収断面積が中性子の速度 $v$ に反比例します(**1/v 則**)。

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{熱中性子}, 2200\ \text{m/s}).$$

一部の強吸収体(Cd・Sm・Eu・Gd)は低エネルギー **共鳴** を持ち、吸収断面積が 1/v 則から外れます。これらの元素を含むとき、ReciPro は平均吸収断面積の欄に * を付けます。コヒーレント **散乱長密度** $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$ は、上の X線 SLD の中性子版です。

---

## 侵入深さの比較

試料中のどの深さまでの情報が得られるかは、ビームによって大きく異なります。

| ビーム | 典型的な試料 | 減衰長または観察に適した試料厚さの目安 | 関係する量 |
|---|---|---|---|
| X線(≈8 keV) | 粉末 / 単結晶 | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| 電子線(≈200 keV) | TEM 薄膜 | 10–100 nm（TEM 観察に適した試料厚さの例） | 弾性平均自由行程、非弾性散乱によるエネルギー損失 |
| 中性子線(熱) | cm 級のバルク | 1–10 cm | $\Sigma_\text{total}$ |

---

## 関連項目

- [原子散乱因子](scattering-factor.md) — Rayleigh 散乱と Compton 散乱に関係する $F(q)$ と $S(q)$、Mott–Bethe の関係式(上で使う NIST Mott 断面積とは別のモデル)。
- [蛍光](fluorescence.md) — X線光電吸収に続く緩和。
- [3. ビーム相互作用](../../3-beam-interaction.md) — *減衰・輸送* タブ。
- [8. 電子飛程](../../8-electron-trajectory.md) ・ [12. EBSDシミュレーション](../../12-ebsd-simulation.md) — 電子の飛程と散乱を考慮するシミュレーション。
