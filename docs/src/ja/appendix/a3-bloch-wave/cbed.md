# CBED の計算

CBED（収束電子線回折）のシミュレーションでは、プローブ形成絞り（コンデンサ絞り）内の各点に対応する **入射平面波** を考え、入射方向ごとに [動力学的回折計算](calculation.md) を行って、得られた強度を回折ディスク内の対応する位置に配置します。

---

## 収束電子線の表現

試料入射面での収束プローブは、試料上のプローブ位置 $\mathbf R_0$、レンズ位相 $\chi(\mathbf K)$、絞り関数 $A(\mathbf K)$ を用いて、次のような平面波の和として表せます。

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

$\mathbf K$ は入射波数ベクトルの表面平行成分です。収束半角を $\alpha$、電子波長を $\lambda$ とすると、理想的な円形のプローブ形成絞りでは

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

となります。代表的なレンズ位相は、デフォーカス $\Delta f$ と球面収差 $C_s$ を用いて

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

と書けます。このうち ReciPro の CBED で設定するのは収束半角だけで、収差は計算に含めません。

---

## 各入射方向の動力学計算

絞り内の各 $\mathbf K$ を 1 本の平行入射波とみなし、次の手順で計算します。

1. $\mathbf K$ と表面法線から、結晶中の基準となる波数ベクトル $\mathbf k_0(\mathbf K)$ を決める。
2. $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$ に基づいて、動力学計算に含める反射を選ぶ。
3. 構造行列 $\mathbf A$ を組み立て、厚さ $t$ における透過係数 $T_{\mathbf g}(t;\mathbf K)$ を求める。

---

## 回折ディスクの組み立て

各 $\mathbf K$ で得られた出射波を回折面へ配置すると、透過ディスクと各回折ディスクの内部強度が得られます。回折面座標を $\mathbf Q$ とすると、位置平均 CBED やコヒーレンスの低い条件では、ディスク内強度は

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

のように、各入射平面波に対する回折強度の和として近似できます。ReciPro は、ディスクが重なる所でも強度を足し合わせ、ディスク間の干渉は計算しません。LACBED では、透過ディスク（000）だけを出力し、重なる他のディスクの寄与は加えません。

---

## 見える情報

- 厚さを変えると、ディスク内部の振動、HOLZ 線、Kossel–Möllenstedt 縞が変化します。
- 入射方位を変えると、どの反射が強く励起されるかが変わります。
- 収束半角を大きくするとディスクが広がり、反射間の重なりや高次ラウエ帯の情報が見えやすくなります。

---

## パラメータ上の注意

- **ビーム数**: 晶帯軸条件や HOLZ 線を詳しく見る場合は、多数の反射が必要です。「回折波の数」を増やしたときに、ディスク内の強度分布がどの程度変化するか確認してください。
- **角度サンプリング**: 絞り内の $\mathbf K$ のサンプリング間隔が広すぎると、ディスク内部の強度が粒状になります。収束半角が大きいほど細かいサンプリングが必要です。

## 関連項目

- [動力学計算（共通コア）](calculation.md)
- [付録 A3. Bloch波法による動力学計算の概要](index.md)
- [7.3. CBEDシミュレーション](../../7-diffraction-simulator/3-cbed-simulation.md)
