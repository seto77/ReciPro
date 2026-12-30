# 荧光

当 X 射线的 **光电吸收** 将一个内壳层电子击出后（参见 [衰减与输运](attenuation-transport.md)），会留下一个空位。外层电子填充该空位时，会发射 **特征 X 射线光子**（荧光）或第二个电子（**俄歇**过程）。**荧光** 选项卡显示特征 X 射线的能量和大致的相对强度（仅限 X 射线束）。

![荧光 (X-ray)](../../../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-fluorescence.png)

---

## 特征线

所发射的光子能量是 **两个结合能之差**，

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

因此对该元素是特征性的：

- **K 线** — $K$ 壳层的空位由 $L$（$K\alpha$）或 $M$（$K\beta$）填充。
- **L 线** — $L$ 壳层的空位由 $M$/$N$（$L\alpha$, $L\beta$, …）填充。

选择定则决定哪些跃迁是允许的电偶极跃迁（较弱的禁戒线、多极线和伴线确实存在）。谱线的能量遵循 **莫塞莱定律**；在屏蔽类氢近似下，

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

其中 $\sigma$ 是屏蔽常数。对于 $K\alpha$（$n_2{=}2\to n_1{=}1$, $\sigma\approx1$），这化简为 $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$。能量随 $Z$ 增大，且几乎不受化学状态影响，因此它成为元素鉴定（EDX/WDX）的基础。

---

## 荧光产额

辐射弛豫与俄歇弛豫之间的竞争由 **荧光产额** 描述

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

即空位通过发射特征 X 射线而衰变的概率（$\Gamma_r$、$\Gamma_a$ 分别为辐射跃迁率和俄歇跃迁率）。

- 对于 **轻元素**，俄歇通道占主导，因此 $\omega_K$ 很小（对 C、N、O 远低于 1%），难以用 EDX 检测。
- 对于 **重元素**，辐射通道占主导，$\omega_K$ 接近 1。

其余部分为 **俄歇产额** $a = 1-\omega$，即发射俄歇电子的概率。在辐射通道内，某条特定线 $\ell$（例如 $K\alpha_1$ 或 $K\beta_1$）所占的份额即其 **分支比**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro 列出每种元素的 $\omega_K$ 以及最强的线。该列表未考虑各壳层的电离截面，因此该谱线不一定是实测谱中最强的。

---

## 该预览模拟什么、不模拟什么

**EDX 发射线** 图将每条特征线绘制为位于其光子能量处的竖线，高度正比于

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

这个 **定性的** 预览用于鉴定谱线和比较峰位，而非用于定量成分分析。它省略了定量所需要的那些因素：

- 入射能量是否确实 **高于** 产生该空位所需的 **吸收边** —— 即使一条线在当前能量下无法被激发，它仍会被绘制出来；
- **激发截面**（入射束在所选能量下产生空位的效率）；
- 所发射光子在样品内部的 **自吸收**（基体效应）；
- **探测器效率** 与分辨率。

---

## 从预览到定量

EDX 和 XRF 定量分析需要激发截面、探测器响应，以及对样品内吸收和二次荧光的校正。对于电子激发的 EDX，**ZAF 校正**考虑原子序数效应（$Z$）、吸收（$A$）和二次**荧光**（$F$）。元素 $i$ 的谱线 $\ell$ 的实测强度主要取决于以下各项：

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

其中 $C_i$ 为浓度，$\Phi_0$ 为入射通量，$\sigma_\text{ion}$ 为电离截面，$\omega$ 为荧光产额，$p_{\ell\mid X}$ 为分支比，$\epsilon$ 为探测器效率，$A_\text{matrix}$ 为吸收/二次荧光校正。ReciPro 的预览只使用 $C_i\,p_{\ell\mid X}\,\omega$ 这一部分。

---

## 另请参阅

- [衰减与输运](attenuation-transport.md) — 光电吸收，即产生空位的吸收边。
- [原子散射因子](scattering-factor.md) — 同样是这些束缚电子，从散射的角度来看。
- [3. 射束相互作用 → 荧光选项卡](../../3-beam-interaction.md#fluorescence-tab)
