# STEM 计算

STEM 图像计算从与 [CBED](cbed.md) 相同的会聚探针表示出发。区别在于可观测量：CBED 显示衍射平面中的盘强度，而 STEM 扫描探针位置，并在每个位置积分进入所选探测器的强度。

---

## 可观测量

设 $\mathbf R_0$ 为探针位置，$\mathbf Q$ 为衍射平面坐标，$t$ 为样品厚度。若探测器函数 $D(\mathbf Q)$ 在探测器角度范围内为 1、范围外为 0，则弹性 STEM 强度为

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF、ABF、LAADF 和 HAADF 对应于 $D(\mathbf Q)$ 中内、外角度的不同选择。因此改变 STEM 探测器角度会改变所积分的物理量；这不仅仅是一项显示设置。

---

## 通过傅里叶系数加速

直接的实现会对每个被扫描的探针位置 $\mathbf R_0$ 重新求解动力学问题。会聚探针表达式具有一个有用的结构：对 $\mathbf R_0$ 的依赖以相位因子的形式出现

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

这使得 ReciPro 可以先计算图像的二维傅里叶系数，而不必逐点计算 $I_{\mathrm{STEM}}(\mathbf R_0)$。从概念上讲，

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

因此一旦已知系数 $F_{\mathbf g,\mathbf h}(t)$，便可通过逆傅里叶变换高效地重建完整的扫描图像。

这是布洛赫波 STEM 对于具有小晶胞的完美晶体的主要优势。它可以比在每个探针位置重复一次多层切片（multislice）计算快得多。

---

## 重建为实数图像 {#real-image-reconstruction}

图像由系数按下式还原：

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

由于 $I(\mathbf r)$ 是实数强度，其系数必须严格满足厄米对称性：

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

而由所有束对生成的 $\mathbf q$ 集合在 $\mathbf q\rightarrow-\mathbf q$ 下是封闭的。因此该求和在构造上即为实数，**任何残留的虚部都是数值误差而非物理**。

实际上确实会残留很小的虚部，因为 $\mathbf k+\mathbf q$ 处的振幅是在有限的正方形入射方向网格上通过双线性插值得到的（参见[探针的角度采样](#angular-sampling)）。这使得 $I(-\mathbf q)$ 与 $I(\mathbf q)^{*}$ 相差 $h^{2}$ 量级，其中 $h$ 为角度步长。与倒易点阵对齐的网格（**共享矩阵**，以及所用的反射都落在网格上时的 **逐入射方向**）不需要插值，因此没有这种误差来源。

将求和后的像素写作 $a+ib$，把它归约为实数图像的正确做法是取**实部** $a$。这是向实轴的正交投影，与先将系数对称化

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

再求和完全等价。取模 $\sqrt{a^{2}+b^{2}}$ 有四个缺点。对于 $a>0$ 且 $|b|\ll a$ 的情况，模近似为 $a+b^{2}/(2a)$。

- 差值 $\sqrt{a^2+b^2}-a$ 总是非负，误差无法正负相抵，因此会引入系统偏差。
- 给定 $|b|$ 时，正的 $a$ 越小，相对误差越大，因而**暗**像素尤其敏感。主要受影响的是图像衬度，而非整体亮度。
- 取模会破坏线性关系。一般有 $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$，因此合成像未必等于弹性散射像与 TDS 像之和。
- 它掩盖负值像素，而负值可能来自数值截断或 TDS 探测器核的局域近似，应作为警示保留可见。

因此 ReciPro 的弹性、TDS 与 STEM-EDX 图像均由实部重建，并且仅在光源尺寸引起的模糊之后才截断到零，使真正为负的像素在此之前始终可被检出。

!!! note
    4.944 及更早版本取傅里叶和的模来重建弹性散射像和 TDS 像。在默认角度网格下，其差异远低于任何可察觉的水平（见下表）；只有在刻意采用粗网格时才会变得可测，且表现形式始终是暗像素略微变亮。

---

## 用一个矩阵求解许多入射方向 {#shared-matrix}

STEM 选项中的 **共享矩阵** 用一个矩阵求解许多入射方向。先考虑投影势。设 $\mathbf g$ 为垂直于入射束的倒格矢，$\boldsymbol\kappa$ 为第一布里渊区内的一点。横向波矢为 $\boldsymbol\kappa+\mathbf g$ 的波只在彼此之间耦合。设这一组波的结构矩阵为 $\mathsf A$，其本征值为 $\gamma_j$，则厚度 $t$ 的散射矩阵为

$$\mathsf S(t)=\exp(2\pi i\,\mathsf A\,t)=\mathsf C\,\mathrm{diag}\!\left(e^{2\pi i\gamma_j t}\right)\mathsf C^{-1}$$

入射波 $\boldsymbol\kappa+\mathbf g_0$ 的解就是 $\mathsf S$ 的 $\mathbf g_0$ 列。因此，一个散射矩阵就给出所有相差一个倒格矢的入射方向的解。对整个探针而言，结构矩阵和散射矩阵是块对角的，每个 $\boldsymbol\kappa$ 对应一个块。晶带轴的旋转和镜面把其中一些块联系起来，进一步减少需要求解的块数。

设 $T_{\mathbf p,\mathbf K}(t)$ 为入射波 $\mathbf K$ 在出射面上横向波矢为 $\mathbf p$ 的振幅。弹性图像的傅里叶系数（不计焦点展宽）为

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

其中 $L$ 为透镜的相位因子。网格上的每个入射方向 $\mathbf K$ 代表离它最近的区域（它的 Wigner–Seitz 原胞，以下称单元）。权重 $w_{\mathbf K,\mathbf q}(\mathbf p)$ 是把 $\mathbf K$、$\mathbf K+\mathbf q$ 和 $\mathbf p$ 一起平移时，$\mathbf K$ 与 $\mathbf K+\mathbf q$ 都落在光阑内、且 $\mathbf p$ 落在探测器内的部分在该单元中所占的比例。$w_{\mathbf K}$ 是该单元落在光阑内的比例。远离边缘处，权重为 0 或 1。对 TDS 和 EDX，权重只包含光阑。如果入射方向位于把倒格矢等分的网格上，则 $\mathbf K$ 和 $\mathbf K+\mathbf q$ 都是网格点，无需任何插值。所有矩阵都包含以晶带轴为中心的同一个圆（**弹性散射角上限** ）内的波。

包含高阶劳厄带时，每个入射波都放在其矩阵的零阶劳厄带中，到达同一 $\mathbf p$ 的各振幅带上沿入射方向的相位后相加。此时，用不同矩阵求得的波之间也会干涉，上式已包含这种干涉。网格还必须包含这些劳厄带中反射的横向分量，因此 ReciPro 会在需要时加密网格。对于会因此需要过多方向的晶带轴，只能使用投影势（HOLZ 层数 0）。

在这种方法中，ReciPro 不对 $\mathsf A$ 进行对角化。描述自由传播的对角元直接乘在各个波的振幅上。晶体势引起的耦合只取决于两个倒格矢之差，因此是卷积，可以用快速傅里叶变换（FFT）快速计算。计入高阶劳厄带时，对每一对相互耦合的劳厄带做一次卷积。将指数函数按切比雪夫多项式展开（Tal-Ezer 和 Kosloff，1984），只让所需的入射波沿厚度方向传播，因此无需构造完整的 $\mathsf A$。在测试过的条件下，与本征值分解所得图像的最大差值小于该图像最大强度的 $10^{-7}$ 倍。

TDS 部分使用同样传播得到的波。对每一对相干波，用两者各自的横向波矢计算探测器核，原子按独立振动处理（爱因斯坦模型），对深度用高斯–勒让德求积法积分。与局域近似的区别参见[下文](#local-nonlocal)。

早先的研究已经以同样的思路利用了完整晶体的平移对称性。Findlay 等 (2003) 对会聚探针描述了结构矩阵的块对角化。Watanabe 等 (2004) 把 STEM 计算的入射波限制在第一布里渊区，并利用了二维点群。Sinkler 和 Marks (2010) 把散射矩阵的非中心列用于进动电子衍射。

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- H. Tal-Ezer, R. Kosloff, *J. Chem. Phys.* **81** (1984) 3967–3971. [doi:10.1063/1.448136](https://doi.org/10.1063/1.448136)

---

## 探针的角度采样 {#angular-sampling}

本节说明的是正方网格，即电子束不沿垂直于样品表面的晶带轴入射，或所用的部分 HOLZ 反射不落在对齐的网格上时，**逐入射方向** 使用的网格。**共享矩阵**，以及其他情况下的 **逐入射方向**，使用与倒易点阵对齐的网格。它们不进行插值，并按面积计入光阑和探测器的边缘（参见[上文](#shared-matrix)）；在那里，对探针采样的精细程度同样由步长决定。下表是用较早版本在正方网格上计算的。

入射锥在步长为 $\Delta\alpha$（STEM 选项中的**角分辨率**）的方形方向网格上采样，以少量余量覆盖会聚半角 $\alpha$。沿一个轴的分割数为

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

因而方向数——也即需要求解的本征值问题数——按 $N^{2}$ 增长。该网格与扫描点数无关：它离散化的是*探针内部的方向*，而非*探针的位置*。

在该网格上的插值是上述厄米残差的主要来源，因此该残差可作为角度采样是否足够的指标。下列数值来自 SrTiO₃ [001]、200 kV、$\alpha=25$ mrad、128 束、32×32 扫描点的数值模拟（采用早期的选束方法）。「残差」为 $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ 相对 $I(\mathbf 0)$ 的值，右侧两列估算取模引起的相对偏差，给出 $\sqrt{1+r^2}-1$，其中 $r=\max|b|/\max|a|$。两个最大值分别求取。

| $N$ | 网格点数 | 弹性残差 | TDS 残差 | 取模偏置（弹性） | 取模偏置（TDS） |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

在本例中，默认的角分辨率 0.4 mrad（$N=132$）给出很小的残差。残差是对所有 $\mathbf q$ 取的最大值，因此不会完全平滑地下降。仅凭残差小，并不能说明束基组、探测器边缘的采样或 TDS 模型已经足够；请分别检查。

---

## TDS 与探测器选择性吸收

在 HAADF-STEM 中，来自热漫散射 (TDS) 的非弹性分量往往是图像衬度的主要来源。ReciPro 将 TDS 处理为从弹性通道中移除并进入所选角度范围的强度，并用吸收势来表示。

对于探测器角度范围 $\theta_1\leq\theta\leq\theta_2$，探测器选择性吸收散射因子在概念上可写为

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

其中 $F_{\kappa}$ 是[附录 A3.1](calculation.md)中吸收散射因子的被积函数。该式只取决于差矢量 $\mathbf g$，因此是局域近似。将该范围选取为与 BF、ADF 或 HAADF 探测器相匹配，即可计算出进入该探测器的 TDS 贡献。

STEM TDS 强度是探测器选择性吸收的厚度积分：

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

其中 $\widehat W_{\mathrm{det}}$ 表示探测器选择性 TDS。一旦已知布洛赫波的本征值和本征矢量，这个 $z$ 积分便可解析处理。数值切片积分同样可行，ReciPro 会根据计算模式采用合适的方法。 共享矩阵法会自动选择深度积分点。

---

## 局域吸收与非局域吸收 {#local-nonlocal}

吸收势可以用两种主要方式处理。

| 形式 | 含义 | 特点 |
|------|---------|---------|
| 局域近似 | 使用仅依赖于位置的吸收势 $U'(\mathbf r)$。 | 对宽 ADF / HAADF 探测器通常有效且快速。 |
| 非局域形式 | 使用 $U'(\mathbf r,\mathbf r')$ 或依赖于入射波与出射波成对组合的矩阵元 $U'_{\mathbf g,\mathbf h}$。 | 对窄探测器、重元素或低加速电压更准确，但代价高得多。 |

在局域近似中，矩阵元可由倒易矢量差（如 $U'_{\mathbf g-\mathbf h}$）求得。在非局域形式中，每一对 $(\mathbf g,\mathbf h)$ 都需要各自的角度积分，因此计算代价随束数迅速增长。

吸收势描述弹性波的衰减，探测器核则决定有多少漫散射强度进入给定的探测器。共享矩阵对弹性波使用局域吸收势，并默认使用分别保留两个相干波动量的探测器核。逐入射方向默认对两者都采用局域近似。两种方法都不计算漫散射之后电子的衍射；参见[与冻结声子法的比较](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)。

---

## 布洛赫波 STEM 的适用范围

布洛赫波 STEM 对于高度周期性的完美晶体很快，非常适合对厚度、欠焦和探测器角度进行系统比较。对于缺陷、大型超胞或非周期性结构，诸如冻结声子多层切片（frozen-phonon multislice）之类的方法可能更合适，因为它们不依赖于相同的小周期胞假设。

在 ReciPro 中，理解 STEM 最简单的方式如下：从与 CBED 相同的会聚波出发，然后将衍射盘可观测量替换为对衍射平面的探测器积分。

---

## 实用参数

- **探测器角度**：BF / ABF / ADF / HAADF 是 $D(\mathbf Q)$ 与 $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$ 的定义。
- **束数**：高频图像分量和沟道效应对所纳入的束数较为敏感（逐入射方向时为 **衍射波** ，共享矩阵时为 **弹性散射角上限** 和 **HOLZ 层数** ）。
- **厚度步长** — 按入射方向分别计算时，将切片厚度减半并比较结果。共享矩阵法会自动选择深度积分点。
- **角分辨率**：在两种方法中都设定入射方向之间的步长（参见[探针的角度采样](#angular-sampling)）。入射方向数与步长的平方成反比，因此在 **逐入射方向** 模式下是左右计算时间的最主要因素。
- **TDS 模型**：对于 HAADF $Z$ 衬度，TDS 项与弹性项同等重要。

## 另请参阅

- [动力学计算（公共内核）](calculation.md)
- [附录 A3. 用布洛赫波法处理动力学衍射](index.md)
- [9.2. STEM 模拟](../../9-hrtem-stem-simulator/2-stem-simulation.md)
