# 动力学计算（公共内核）

ReciPro 的衍射模拟器与成像模拟器共用一个公共的**布洛赫波（Bethe）动力学散射内核**，本页对其进行说明（晶体势、Debye–Waller 因子与吸收项、本征值问题、透射系数以及强度）。各方法专用的流程均建立在该内核之上：

- [平行束 SAED](#parallel-beam-saed)
- [HRTEM 成像](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

关于其底层理论（薛定谔方程、布洛赫定理、Bethe 动力学方程、本征值问题以及埃瓦尔德球的定义），请参见[附录 A3. 布洛赫波法动力学衍射](index.md)。

---

## 常数

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ ：相对论修正因子；$E$ ：加速电压；$m_0$、$m$ ：电子的静止质量与相对论质量。
- $\Omega$ ：晶胞体积。
- $k_{vac}$ ：电子在真空中的波数。

---

## 弹性散射的晶体势

这里沿用附录 A2 的相位约定。对于第 $\mathbf g$ 行、第 $\mathbf h$ 列，以下公式使用 $\mathbf g-\mathbf h$。程序实现中传入的是相反的差 $\mathbf h-\mathbf g$，指数中相应取正号。设位于 $\mathbf r_k$ 的原子 $k$ 的占有率为 $o_k$，则晶体弹性散射势的傅里叶系数为

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子的**原子散射因子**默认采用 Kirkland 模型。令 $q_K=|\mathbf g|=2s$，各元素的系数为 $a_i,b_i,c_i,d_i$，则

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Kirkland 系数要求 $q_K$ 以 Å⁻¹ 为单位，所得 $f_k$ 的单位为 Å。ReciPro 将长度换算为 nm 后计算。Peng 的五高斯近似式如下（对离子仅表示有限部分）

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

而 $T_k$ 为 **Debye–Waller（温度）因子**。对于各向同性温度因子 $M_k$，

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

而对于各向异性的原子位移张量 $\mathbf U$，

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

其二次型为

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

$\mathbf g$ 的笛卡尔分量由倒易基矢和米勒指数得到：

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    衍射模拟器的 **斑点详情** 表中显示的 $U_{\mathbf g}$ 值是在应用相对论因子 $\gamma$ *之前*的原始值。

---

## 吸收势（热漫散射）

考虑热漫散射（TDS）的虚部（吸收）势为

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

其中**吸收散射因子**是将弹性散射因子 $f_e$ 在 Ewald 球面上卷积的积分：

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

此处 $\mathbf K$ 是*散射*波矢，在球面 $|\mathbf K| = k_{vac}$ 上取值，$\mathrm d\Omega$ 是其立体角元；因此 $\mathbf K-\mathbf k_{vac}$ 就是该方向的散射矢量。等价地，两个自变量可写为 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 和 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$，这正是 ReciPro 实际计算的形式。ReciPro 用 Gauss–Legendre 求积数值计算此积分（被积函数在前向有尖锐峰值，因此将极角按散射矢量模长的等比区间分割以分辨它）。对于 STEM 环形探测器收集的 TDS，或 EBSD 中的背散射 TDS，则将**同一被积函数**改为在探测器的角度范围（环形区域或后半球）内积分。

!!! note "具有各向异性原子位移参数的原子"
    本征值问题中的吸收使用上式积分的局域形式，即把 $\mathbf g$ 和 $\mathbf h$ 换成 $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$），因此只取决于 $\mathbf G$；其中 $M_k$ 是标量。对于具有各向异性位移张量 $\mathbf U_k$ 的原子，平行束（SAED）、HRTEM、进动（PED）、CBED 和 STEM 计算改为对每个散射矢量直接使用该张量。原子 $k$ 的贡献（含 Debye–Waller 因子）为

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    该值不仅取决于 $\mathbf G$，还取决于入射方向。在 PED 中对每个入射方向分别计算；为平均后的反射显示的 $U'_g$ 是进动轴上的值。在 CBED 中，入射方向在衍射盘内变化：在盘中心的内部入射方向周围以 8 mrad 间隔设置节点求值，再对每个方向做双线性插值（在 20 keV 和 200 keV、半角不超过 30 mrad 的测试中，与逐个方向直接计算相比，反射强度的相对均方根差小于 0.001 %）。距盘中心超过 60° 的方向，以及节点表将超过 1 GiB 时的所有方向，直接按该方向计算。CBED 的 **斑点详情** 中的 $U'_g$ 为盘中心的值。CBED 的 dressed tail 束选择仍使用以前的吸收。STEM 的计算方法为 **逐入射方向** 时，用探针中心的内部入射方向周围的同一组节点，求出会聚束各方向传播所用的吸收（在石英 [123]、20 keV、半角 15 mrad 的测试中，与逐个方向直接计算相比，图像的差异小于 0.0001 %）。STEM 的计算方法 **共享矩阵** 不使用这种吸收势（参见 [STEM 计算](stem.md#shared-matrix)）。环形 TDS 信号的探测器核同样对每个散射矢量直接使用该张量（v.4.957 及以前使用沿 $\mathbf G$ 方向的标量 $M_k$）。在 EDX 电离核中，原子位移只通过 $\mathbf G$ 的 Debye–Waller 因子起作用，因此使用沿 $\mathbf G$ 方向的标量是精确的。关闭 **选项(O) ▸ 吸收中直接使用原子位移张量（SAED、HRTEM、PED、CBED、STEM）** 时，与 v.4.954 及以前（CBED 和 STEM 为 v.4.955 及以前）的吸收一样，在整个积分中使用沿 $\mathbf G$ 方向的标量 $M_k$；STEM 的计算方法为 **逐入射方向** 时，探测器核也恢复为 v.4.957 及以前的形式。该形式不是热位移势的方差，因此对各向异性很强的原子，吸收矩阵可能出现非物理的负本征值。该选项不作用于其他计算（EBSD、ALCHEMI、菊池线、STEM 的 EDX 电离核，以及始终使用位移张量的 STEM 计算方法 **共享矩阵**）以及运动学 **斑点详情** 中的 $U'_g$。Spot ID 的动力学精修使用 CBED 计算，因此遵循该选项。所有位点的位移参数均为各向同性的晶体，在两种情况下结果相同。

被积函数中的弹性因子 $f_{e,k}$ 由两个来源组成。对 **$Z = 1\text{–}86$ 的中性原子**，在 $0 \le s \le 6$ Å⁻¹ 范围内使用 **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)；参见[散射因子页面](../a2-beam-interaction/scattering-factor.md)）的第一性原理 $f_e$，在 $s > 6$ Å⁻¹ 处使用以 Waasmaier–Kirfel X 射线因子 $f_0(s)$ 直接计算的 **Mott–Bethe 关系式**；**6 Å⁻¹ 以外的部分不是 Temari 的计算值**。两者在 $s = 6$ Å⁻¹ 处不作数值匹配而直接衔接（该处的跳变对 Si、Fe、Au 为 0.005–0.041 %）。对于 dataset-factors v2.0.0 未收录的 $Z = 87\text{–}98$，低 $s$ 部分使用 **Peng 5-Gaussian 拟合**，并在 $1.5\text{–}2.5$ Å⁻¹ 之间平滑过渡到同一条 Mott–Bethe 尾部。指定为离子的原子在这里也使用中性原子的散射因子，即使在主窗口中启用了 **选项(O) ▸ 使用离子散射因子** 也一样：该选项只改变弹性系数 $U_g$。之所以需要尾部，是因为 Gaussian 和在 $s \gtrsim 2$ Å⁻¹ 之外衰减过快（Gaussian 尾部呈指数消失，而真实的 $f_e$ 具有 $1/s^2$ 尾部），在 $s$ 达到 $k_{vac}$ 量级（200 kV 时约 40 Å⁻¹）的背散射中会低估许多个数量级。$f_0(s)$ 被钳制在 $[0, Z]$ 内，因为某些拟合形式在拟合范围外发散。

!!! note "Mott–Bethe 尾部的贡献有多大"
    $s > 6$ Å⁻¹ 的部分占 $f'(0)$ 的 1.5–4.7 %（80–300 kV、$B = 0.3\text{–}1.0$ Å²、Si/Fe/Au、$|\mathbf g|/2 \le 25$ nm⁻¹；20 kV 时为 1.3–3.7 %）。更换尾部模型只使 $f'$ 改变 $f'(0)$ 的 0.04–0.43 %。在 6 Å⁻¹ 以下用 Temari 代替在 1.5–2.5 Å⁻¹ 处平滑过渡到 Mott–Bethe 尾部的 Peng 拟合，使 $f'$ 改变 $f'(0)$ 的 0.06–0.27 %，对模拟观测量（CBED、STEM、HRTEM）的影响最多 0.45 %（相对 L2 范数；Si、Au、石英、石墨和 Fe₃O₄；80–300 kV；$B = 0.3\text{–}1.0$ Å²；STEM 和 HRTEM 的厚度为 10 nm 和 20 nm，CBED 为 20–100 nm）。Temari 的表是计算值，未声称经过认证的误差上限（`certification_status = not_certified`）。

!!! note
    当 $f_e$ 是纯高斯函数之和时，此积分有双重高斯求和形式的解析解。早期版本的 ReciPro 用它计算吸收散射因子。原有的高斯公式不适用于当前带有高 $s$ 尾部的 $f_e$，因此 ReciPro 采用数值求积，并已用纯高斯函数之和的解析结果验证这一方法。

系数 $U^{C}$ 与 $U'$ 是[附录 A3](index.md)中结构矩阵 $\mathbf A$ 的元素。

---

## 从本征解到衍射强度

将结构矩阵对角化（参见[附录 A3](index.md)）可得到本征值 $\lambda^{(j)}$ 和布洛赫波振幅 $C_{\mathbf g}^{(j)}$。出射面上的波振幅——即**透射系数** $T_{\mathbf g}$——在样品厚度 $t$ 处为

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

或者，逐分量地写为

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ ：各布洛赫波的权重（激发）系数，由入射面处的边界条件确定。
- $t$ ：样品厚度。

于是束 $\mathbf g$ 的衍射强度为

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## 平行束 SAED 计算 { #parallel-beam-saed }

普通 SAED（选区电子衍射）被当作单一入射方向的**平行束衍射**来处理。与 CBED 不同，它不会在会聚孔径内扫描众多 $\mathbf K$ 点。当前的晶体取向和加速电压定义了一个入射波矢 $\mathbf k_0$，ReciPro 在该条件下计算每个反射 $\mathbf g$ 的位置和强度。

该计算可按如下方式组织。

1. 利用晶体取向、加速电压、波长、相机长度和探测器几何来定义入射真空波矢 $\mathbf k_{vac}$ 和探测器平面。
2. 应用来自平均内势 $U_0$ 的折射修正，得到晶体参考波矢 $\mathbf k_0$。
3. 枚举候选倒易点阵矢量 $\mathbf g$，并通过 $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ 和激发误差 $S_g$ 等量来评估其与埃瓦尔德球的距离。
4. 使用所选的强度模式计算每个反射的强度。
5. 将 $\mathbf k_0+\mathbf g$ 的方向投影到探测器平面上，并将其绘制为衍射斑点。

ReciPro 的 SAED 模式主要提供以下强度模型。

| 模式 | 计算 | 典型用途 |
|------|-------------|-------------|
| 仅激发误差 | 仅根据反射与埃瓦尔德球的接近程度来估计强度。不使用结构因子。 | 快速检查斑点位置和晶带轴几何。 |
| 运动学 & 激发误差 | 将 $\lvert F_{\mathbf g}\rvert^2$ 与激发误差阻尼结合使用。不包含多次散射。 | 薄样品、弱衍射以及消光规则检查。 |
| 动力学理论 | 使用本页的布洛赫波内核得到 $T_{\mathbf g}(t)$，并令 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$。 | 厚度依赖性、多次散射以及强电子衍射反射。 |

倒易点阵点的显示模式，例如实心球截面和高斯斑点，主要控制绘制轮廓。在动力学理论模式中，物理反射强度由布洛赫波值 $|T_{\mathbf g}|^2$ 决定，随后该强度被赋予所选的显示轮廓。

PED 可视为将此平行束 SAED 计算对进动方向积分，而 CBED 可视为在衍射盘内排布众多入射方向。

---

## 平均内势与折射

当电子从真空进入晶体时，平均内势 $U_0$ 会使晶体内部的参考波矢发生轻微变化。平行于表面的分量由边界条件确定，因此真空波矢 $\mathbf k_{vac}$ 与晶体参考波矢 $\mathbf k_0$ 可写为

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

其中 $x$ 是沿表面法线方向的修正。它由下式求得

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

这个经过折射的 $\mathbf k_0$ 在[概览页面](index.md)中评估 $P_g$、$Q_g$、激发误差以及结构矩阵 $\mathbf A$ 时使用。吸收势还具有一个 $\mathbf g=\mathbf 0$ 分量 $U'_0$，它对在晶体中传播的波起到公共的平均衰减作用。

---

## 束选取

布洛赫波计算无法包含无限多的倒易点阵矢量，因此 ReciPro 选取一个有限的束集合 $\{\mathbf g\}$。其排序量为

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

$R_{\mathbf g}$ 较小的束会被优先纳入。这倾向于选取倒易点阵矢量较短且同时靠近埃瓦尔德球的束。

排序只作用于有限的候选：即通过埃瓦尔德球接近条件、从原点向外收集的反射，最多约 $8N$ 个。$N$ 个束包含入射束，默认情况下，在选束边界处评分之差不超过容差的束会一并选取，因此数目可能超过 $N$。增大 $N$ 会提高候选数目的上限，但不会放宽接近条件，因此比较不同的 $N$ 看不出该条件的影响。用不同的晶胞描述同一晶体（例如将 F 晶胞写成 P1）会同时改变该条件和搜索过程，从而可能改变基组。STEM 使用不同的规则，参见 [9.2. STEM 模拟](../../9-hrtem-stem-simulator/2-stem-simulation.md)。

在实际计算中，重要的是检查当布洛赫波的指定数目增加时强度或图像变化了多少。强晶带轴条件以及具有 HOLZ 线细节的 CBED 花样可能需要数百条束，而偏离晶带轴的条件可能用较少的束即可收敛。

---

## 求解器选择

在选定有限束集合之后，ReciPro 主要使用两种等价的方式来获得透射系数。

| 方法 | 特点 | 用途 |
|--------|---------|-------------|
| 本征值法 | 将结构矩阵 $\mathbf A$ 对角化，得到本征值 $\lambda^{(j)}$ 和本征矢量 $C_{\mathbf g}^{(j)}$。随后通过 $e^{2\pi i\lambda^{(j)}t}$ 评估厚度依赖性。 | SAED、PED、HRTEM、ALCHEMI 和 EBSD；采用 **逐入射方向** 的 STEM；**求解器** 设为 **Eigenproblem** 的 CBED |
| 矩阵指数法 | 直接评估散射矩阵 $\exp(2\pi i\mathbf A t)$，而不显式使用本征分解。 | **求解器** 设为 **Auto**（默认）或 **Matrix exponential** 的 CBED |

两种方法求解的是同一个 Bethe 方程。使用哪种方法由计算的种类决定，只有 CBED 可以用 **求解器** 选择。原生库可用时使用原生库，否则使用托管 .NET 例程；在后一种情况下，CBED 的 **Auto** 使用本征值法。STEM 默认的 **共享矩阵** 不使用这两种方法，而是让波依次通过各原子层进行计算（参见[计算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)）。

---

## 收敛性检查

对于动力学计算，检查基组是否足够大与公式本身同等重要。一个有用的诊断量是当束数从 $N-\Delta N$ 增加到 $N$ 时的相对变化：

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

对于 STEM，请连同探测器角度设置一起检查。对于 CBED，请检视衍射盘内部和 HOLZ 线。对于 EBSD，还应比较主花样中的菊池带宽度和背景。这将数值收敛与模拟结果中可见的物理特征联系起来。

---

## 参见

- [附录 A3. 布洛赫波法动力学衍射](index.md)
- [7.1. SAED 模拟](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模拟](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 衍射模拟器](../../7-diffraction-simulator/index.md)
