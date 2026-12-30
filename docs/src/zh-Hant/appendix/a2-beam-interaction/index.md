# 附錄 A2. 電子束交互作用 (固態物理背景)

本附錄說明 [3. 電子束交互作用](../../3-beam-interaction.md) 中所示數值背後的**固態與散射物理**。視窗的操作方法請參閱該章。

![Beam Interaction window](../../../assets/cap-zh-Hant-auto/FormBeamInteraction.png)

此視窗四個索引標籤背後的理論，依下列順序說明：

1. **[原子散射因子](scattering-factor.md)** — *單一原子*如何散射每一種射束。
2. **[結構因子](structure-factor.md)** — *晶胞*中的原子如何彼此干涉，包括德拜-沃勒因子與消光規則。
3. **[衰減與傳輸](attenuation-transport.md)** — 射束在穿越材料時如何被*移除與減速*。
4. **[螢光](fluorescence.md)** — 內殼層游離之後伴隨而來的特徵 X 射線發射。

---

## 散射幾何與變數 $s$

以 $\mathbf k_i$ 與 $\mathbf k_s$ 分別表示入射與散射波向量 (彈性散射，故 $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$)，則**散射向量**及其大小為

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : 布拉格角 — 總散射角的*一半*。繞射 表列出的是全角 $2\theta$。
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : **散射因子** 索引標籤的橫軸。
- $d$ : 晶面間距。在布拉格條件 $\lambda = 2d\sin\theta$ 下，$s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$，其中 $\mathbf g$ 為倒易點陣向量，$|\mathbf g| = 1/d$。

視窗中所示各量的關係如下：

| 在視窗中 | 符號 | 關係 |
|---|---|---|
| 繞射 表 | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| 繞射 表 | $2\theta$ | 全散射角，$\sin\theta = \lambda s$ |
| 散射因子 索引標籤 | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| 繞射峰圖 | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "單位"
    電子的 **Kirkland** 模型所用的變數是 $q_K = 2s = 1/d$，而非 $s$；參見 [Atomic scattering factors](scattering-factor.md)。此 $q_K$ **並非**上方「繞射」表中的 $q = 2\pi/d$：兩者相差一個因子 $2\pi$。

### 布拉格、勞厄與厄瓦爾德球

要發生建設性干涉，必須滿足**勞厄條件**，也就是波向量之差 $\mathbf k_s-\mathbf k_i$ 等於一個倒晶格向量，

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

在 $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$ 下，化簡為

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

亦即**布拉格定律** $\lambda = 2d\sin\theta$。在幾何上這就是**厄瓦爾德球**作圖法：當某反射的倒易點陣點落在半徑 $1/\lambda$ 的球面上時，該反射即被激發。(此處 $\mathbf g$ 以 $1/d$ 為單位，故 $\mathbf Q = 2\pi\mathbf g$。)

---

## 相位慣例 {#phase-convention}

ReciPro 以結晶學相位慣例建構結構因子

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

亦即指數中帶有一個**負**號。此選擇固定了結構因子虛部 (繞射 表中的 `F_inv`) 的正負號，以及在開啟反常散射後 Friedel 對之間的關係（參見 [Structure factor](structure-factor.md)）。

---

## 運動學散射與動力學散射

本附錄處理**單次 (運動學) 散射**：入射束只散射一次，繞射振幅與結構因子成正比。這在多重散射較弱時成立 — 粉末、不完美晶體與薄試樣中的 X 射線與中子，以及*極薄*試樣中的電子。（即使是 X 射線，在大而近乎完美的晶體中也會呈現動力學行為，此時初級消光會削弱最強的反射。）

除最薄的晶體以外，電子在離開晶體之前會被多次散射。強度會在各反射之間重新分配，$\lvert F\rvert^2$ 不再給出量測到的強度，因此需要 [Appendix A3](../a3-bloch-wave/index.md) 的**動力學**理論。這裡所述的散射因子與結構因子在兩種情況下都會用到。

即使在運動學極限下，繞射振幅也不僅僅是結構因子：將散射波對厚度為 $t$ 的薄板加總可得

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

其中 $S_{\mathbf g}$ 為**激發誤差**，表示倒晶格點偏離厄瓦爾德球的距離。厚度固定時，強度在 $S_{\mathbf g}=0$ 時達到最大值。當激發誤差不為零時，強度隨厚度振盪，因而產生厚度條紋。

---

## 三種探束一覽

| | X 射線 | 電子 | 中子 |
|---|---|---|---|
| 交互作用對象 | 電子密度 $\rho_e$ | 靜電位能 $V$ | 原子核 (及未配對自旋) |
| 交互作用強度 | 弱 | 強 | 極弱 |
| 典型穿透深度 | µm – mm | nm – µm | mm – cm |
| 單次散射是否成立？ | 幾乎總是 | 僅限薄膜 | 幾乎總是 |
| 對輕原子的靈敏度 | 差 ($\propto Z$) | 中等 | 通常極佳 |

---

## 另請參閱

- [3. 電子束交互作用](../../3-beam-interaction.md) — 本附錄所說明的 GUI。
- [原子散射因子](scattering-factor.md) · [結構因子](structure-factor.md) · [衰減與傳輸](attenuation-transport.md) · [螢光](fluorescence.md)
- [附錄 A1. 座標系](../a1-coordinate-system/1-orientation.md)
- [附錄 A3. 動力學繞射（布洛赫波法）](../a3-bloch-wave/index.md) — 使用這些散射因子的多重散射理論。
