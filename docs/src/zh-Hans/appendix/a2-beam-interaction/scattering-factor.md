# 原子散射因子

**原子散射因子**（或*形状因子*）衡量单个原子作为散射变量 $s=\sin\theta/\lambda$ 的函数对入射束的散射强度。三种辐射与原子中完全不同的部分发生相互作用，因此它们的散射因子在量级、单位和角度依赖性上各不相同。

=== "X-ray"
    ![散射因子 — X 射线](../../../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![散射因子 — 电子](../../../assets/cap-zh-Hans-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![散射因子 — 中子](../../../assets/cap-zh-Hans-auto/FormBeamInteraction-neutron-scattering.png)

---

## X 射线 — 被电子云散射

X 射线被原子的**电子**散射。单个自由电子以经典的 **Thomson** 微分散射截面进行散射，该截面由经典电子半径 $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$ 决定：

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

原子的电子以数密度 $\rho_e(\mathbf r)$ 分布于空间，原子散射因子即为该密度的**傅里叶变换**。原子散射截面则是单电子散射截面按 $|f_0|^2$ 缩放后的结果：

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- 在前向方向（$s\to 0$）每个电子都同相散射，因此 $f_0(0) = Z$，即原子序数。该因子以**电子单位**表示（Thomson 振幅的倍数）。
- 随着 $s$ 增大，来自电子云不同部分的散射逐渐失相，$f_0(s)$ 随之衰减。弥散的外层电子和价电子的贡献迅速下降；紧束缚的芯电子则在高 $s$ 处仍持续贡献。

实际上 $f_0(s)$ 以高斯函数之和近似（ReciPro 所采用的 **Waasmaier–Kirfel** 解析形式），

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

其中的系数是针对以 Å⁻¹ 为单位的 $s$ 列出的，因此每个 $b_i$ 的单位为 Å²。

### 反常（共振）色散

傅里叶变换的图像假定电子如同自由电子那样散射。当光子能量接近**吸收边**时，束缚电子产生共振响应，于是出现两个依赖能量的修正项：

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ ：实部色散修正（在吸收边附近降低有效电子数）。
- $f''(E)$ ：虚部，在能量略高于吸收边处最大。

两者由因果性（**Kramers–Kronig** 关系）相联系，而**光学定理**将 $f''$ 与光吸收截面联系起来：

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

这里 $\sigma_\text{abs}$ 本质上是衰减中的**光吸收**部分，不含 Rayleigh/Compton 项（参见 [衰减与输运](attenuation-transport.md)）。

ReciPro 使用随附的 **xraylib** 库在当前能量下计算 $f'$ 和 $f''$，并以 $f'' > 0$ 列入表中。在 ReciPro 的 $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ 相位约定下，进入结构因子的复因子是 $f_0 + f' - i f''$（上面所写的 $+i f''$ 属于相反的 $e^{+2\pi i}$ 约定）。参见 [结构因子](structure-factor.md)。

---

## 电子 — 被静电势散射

快速电子被原子的**静电势** $V(\mathbf r)$ 散射 —— 即带正电的原子核与带负电的电子云的组合。电子散射因子 $f_e$ 是该势的傅里叶变换，泊松方程将该势与 X 射线因子相联系。其结果就是 **Mott–Bethe 关系**：

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

前置因子 $C_\text{MB}$ 依赖于单位制以及使用的是 $s$ 还是 $Q$。当 $s$ 的单位为 Å⁻¹、$f_e$ 的单位为 Å 时，

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

当 ReciPro 以 nm 报告 $f_e$ 时还需额外乘以 $\times 0.1$，并在动力学势中带有额外的相对论 $\gamma$ 因子（见下文）。对于弹性散射，ReciPro 并不直接计算此关系，而是使用下面拟合的 Peng / Kirkland / 8-Gaussian 形式。吸收（TDS）势则在高 $s$ 区直接使用此关系（参见[附录 A3 的吸收势](../a3-bloch-wave/calculation.md)）。

分子 $Z - f_0$ 是核电荷 $Z$ 与起屏蔽作用的电子云 $f_0$ 之间的**差值**。

- **量级。** 由于 $1/s^2$ 因子，$f_e$ 比 X 射线的 $f_0$ 更集中于前向。这就是为什么电子衍射由低指数反射主导，以及为什么动力学（多重）散射重要 —— 参见 [附录 A3](../a3-bloch-wave/index.md)。
- **小角极限。** 对于*中性*原子，$Z-f_0\to 0$ 与 $s^2\to 0$ 同时成立，因此 $f_e(0)$ 是有限的。对于**离子**，长程库仑尾使 $f_e$ 在 $s\to 0$ 时发散；最小角度处的数值须谨慎处理。
- **相对论修正。** 波长采用相对论形式 $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$，相互作用势带有相对论因子 $\gamma = 1 + eU/m_0c^2$。ReciPro 在构建动力学势时应用此修正。

ReciPro 为 $f_e(s)$ 提供四种来源：

- **Peng** ：一种五高斯拟合，$f_e(s)=\sum_i a_i e^{-b_i s^2}$，用于中性原子和常见离子。ReciPro 使用适用于 $s \le 2$ Å⁻¹ 的系数（Peng 等 1996；中性原子为 ITC Vol. C, Table 4.3.2.2），它在 $s \approx 2.5$ Å⁻¹ 以上明显低于真实的 $f_e$。
- **Kirkland** ：一种洛伦兹 + 高斯的混合拟合，$f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$。**其自变量是 $q = 2s = 1/d$，而非 $s$**（$q$ 以 Å⁻¹ 为单位）。洛伦兹芯项使其扩展到更高的 $s$，适用于 HRTEM/STEM。
- **Temari** ：不是拟合，而是从第一性原理计算得到的表格（完全 Dirac 自洽场计算，交换项采用对精确交换的 KLI 近似；Temari dataset-factors v2.0.0，CC-BY-4.0）。高斯函数之和在高 $s$ 处比真实的 $f_e \propto s^{-2}$ 衰减得更快，因此超过 $s \approx 3$ Å⁻¹ 后其误差可能变大。该表格没有这种误差，可作为检查拟合的基准。**仅中性原子 Z = 1–86**；不含相对论因子 $\gamma$。
- **8-Gaussians** ：一种八项拟合，适用于达到非常高 $s$ 的反射。

这三种拟合在低 $s$ 处高度吻合；差异在重元素的大角度处才显现。

!!! note "ReciPro 使用的表"
    对于中性原子的弹性散射，运动学与动力学电子计算默认都使用 **Kirkland**。离子散射因子采用 **Peng** 模型。默认情况下，即使已指定离子电荷，动力学计算仍按中性原子处理。

---

## 中子 — 被原子核散射

热中子不带电，主要通过**强核力**与物质相互作用。其力程（飞米量级）相比中子波长（埃量级）可以忽略，因此该相互作用由 **Fermi 赝势**表示，它是一个点源，其强度即散射长度 $b$：

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

由于散射体是点状的，$b$ **与 $s$ 无关**。因此 **散射因子** 选项卡对中子不绘制曲线，而是改为显示散射长度表。

- $b$ 是**核素**的属性，而非电子组态的属性。它在不同元素之间（以及不同同位素之间）不规则地变化，可以为**负值**（例如 ¹H、Ti、Mn）。这正是中子衬度的基础（重原子附近的轻原子、同位素标记）。
- **相干与非相干。** 真实元素是具有不同 $b$ 的同位素和核自旋态的混合物。将 $b = \langle b\rangle + \delta b$ 分解可得到相干部分（来自平均值）和非相干部分（来自离散度）：

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  相干部分产生布拉格衍射，并进入结构因子；非相干部分是近乎各向同性的背景（对 ¹H 很大，这正是进行氘代的原因）。

!!! note "列表值"
    本选项卡中的 $b_\text{coh}$ 以及相干和非相干散射截面是按天然同位素丰度列出的各元素的表列值。对共振吸收体，$\sigma_\text{coh}$ 可能与简单估算值 $4\pi|b_\text{coh}|^2$ 不同。这里不考虑中子磁散射。

---

## 另请参阅

- [索引 — 几何与变量 $s$](index.md)
- [结构因子](structure-factor.md) —— 这些因子如何在一个晶胞内组合。
- [3. 射束相互作用 → 散射因子 选项卡](../../3-beam-interaction.md#scattering-factors-tab)
