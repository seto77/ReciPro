# 动力学计算（公共内核）

本页说明 ReciPro 的衍射模拟器与成像模拟器共用的**布洛赫波（Bethe）动力学散射内核**。各方法专用的流程请参见以下页面：

- [平行束 SAED](#parallel-beam-saed)
- [HRTEM 成像](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

关于其底层理论，请参见[附录 A3. 布洛赫波法动力学衍射](index.md)。

---

## 常数

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ ：相对论修正因子；$E$ ：加速电压；$m_0$、$m$ ：电子的静止质量与相对论质量。
- $\Omega$ ：晶胞体积。
- $k_{vac}$ ：电子在真空中的波数。

---

## 弹性散射的晶体势

这里沿用附录 A2 的相位约定。对于第 $\mathbf g$ 行、第 $\mathbf h$ 列，以下公式使用 $\mathbf g-\mathbf h$。设位于 $\mathbf r_k$ 的原子 $k$ 的占有率为 $o_k$，则晶体弹性散射势的傅里叶系数为

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子的**原子散射因子**默认采用 Kirkland 模型。令 $q_K=|\mathbf g|=2s$，各元素的系数为 $a_i,b_i,c_i,d_i$，则

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Kirkland 系数要求 $q_K$ 以 Å⁻¹ 为单位，所得 $f_k$ 的单位为 Å。Peng 的五高斯近似式如下（对离子仅表示有限部分）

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
    衍射模拟器的 **斑点详情** 表中显示的 $U_{\mathbf g}$ 和 $V_{\mathbf g}$ 值是在应用相对论因子 $\gamma$ *之前*的原始值。

---

## 吸收势（热漫散射）

考虑热漫散射（TDS）的虚部（吸收）势为

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

其中**吸收散射因子**是将弹性散射因子 $f_e$ 在 Ewald 球面上卷积的积分：

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

此处 $\mathbf K$ 是*散射*波矢，在球面 $|\mathbf K| = k_{vac}$ 上取值，$\mathrm d\Omega$ 是其立体角元。用散射矢量 $\mathbf K-\mathbf k_{vac}$ 表示时，两个自变量为 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 和 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$。ReciPro 用 Gauss–Legendre 求积数值计算此积分。对于 STEM 环形探测器收集的 TDS，或 EBSD 中的背散射 TDS，则将**同一被积函数**改为在探测器的角度范围（环形区域或后半球）内积分。

!!! note "具有各向异性原子位移参数的原子"
    本征值问题中的吸收使用上式积分的局域形式，即把 $\mathbf g$ 和 $\mathbf h$ 换成 $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$），因此只取决于 $\mathbf G$。对于具有各向异性位移张量 $\mathbf U_k$ 的原子，平行束（SAED）、HRTEM、进动（PED）、CBED 和 STEM 计算不使用标量 $M_k$，而是对每个散射矢量直接使用该张量。原子 $k$ 的贡献（含 Debye–Waller 因子）为

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    该值不仅取决于 $\mathbf G$，还取决于入射方向。

    - **PED** ：对每个入射方向分别计算。为平均后的反射显示的 $U'_g$ 是进动轴上的值。
    - **CBED** 和 STEM 的计算方法 **逐入射方向** ：以 8 mrad 间隔的入射方向求值，再在其间插值。在测试中，与逐个方向直接计算相比，CBED 反射强度的差异（相对均方根）小于 0.001 %，STEM 图像的差异小于 0.0001 %。CBED 的 **斑点详情** 中的 $U'_g$ 为盘中心的值。
    - STEM 的计算方法 **逐入射方向** 的探测器核：环形 TDS 信号的核同样使用该张量。在 EDX 电离核中，原子位移只通过 $\mathbf G$ 的 Debye–Waller 因子起作用，因此使用沿 $\mathbf G$ 方向的标量是精确的。
    - STEM 的计算方法 **共享矩阵** ：不使用这种吸收势，并始终使用位移张量（参见 [STEM 计算](stem.md#shared-matrix)）。

    关闭 **选项(O) ▸ 吸收中直接使用原子位移张量（SAED、HRTEM、PED、CBED、STEM）** 时，在整个积分中（以及 STEM 的计算方法 **逐入射方向** 的探测器核中）使用沿 $\mathbf G$ 方向的标量 $M_k$。该形式不是热位移势的方差，因此对各向异性很强的原子，吸收矩阵可能出现非物理的负本征值。该选项不改变 EBSD、ALCHEMI 和菊池线、STEM 的计算方法 **共享矩阵**、EDX 电离核，以及运动学 **斑点详情** 中的 $U'_g$。**逐入射方向** 的 EDX 分布图会因探针传播的变化而改变。

被积函数中的弹性因子 $f_{e,k}$ 如下：

- **$Z = 1\text{–}86$ 的中性原子** ：在 $0 \le s \le 6$ Å⁻¹ 范围内使用 **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)；参见[散射因子页面](../a2-beam-interaction/scattering-factor.md)）的第一性原理 $f_e$；在 $s = 6$ Å⁻¹ 以外使用以 Waasmaier–Kirfel X 射线因子 $f_0(s)$ 直接计算的 **Mott–Bethe 关系式**。边界处的跳变对 Si、Fe、Au 为 0.005–0.041 %。
- **$Z = 87\text{–}98$** ：低 $s$ 部分使用 **Peng 5-Gaussian 拟合**，并在 $1.5$ 至 $2.5$ Å⁻¹ 之间平滑过渡到 Mott–Bethe 关系式。
- **指定为离子的原子** ：使用中性原子的散射因子，即使在主窗口中启用了 **选项(O) ▸ 使用离子散射因子** 也一样。该选项只改变弹性系数 $U_g$。对积分起主要作用的大角度散射感受到的是核电荷，而不是离子电荷。

在高 $s$ 处使用 Mott–Bethe 关系式，是因为在 $s \gtrsim 2$ Å⁻¹ 之外，高斯函数之和的衰减比真实的 $f_e$（按 $1/s^2$ 下降）快得多。在背散射中，$s$ 达到 $k_{vac}$ 量级（200 kV 时约 40 Å⁻¹），仅用高斯函数之和会把散射因子低估许多个数量级。

!!! note "Mott–Bethe 尾部的贡献有多大"
    $s = 6$ Å⁻¹ 以外的部分占 $f'(0)$ 的 1.3–4.7 %（Si、Fe 和 Au；20 kV 和 80–300 kV）。更换该处的散射因子模型只使 $f'$ 改变 $f'(0)$ 的 0.04–0.43 %。Temari 的表是计算值，发布时未附经过认证的误差上限。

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

普通 SAED（选区电子衍射）被当作单一入射方向的**平行束衍射**来处理，按如下方式计算。

1. 利用晶体取向、加速电压、波长、相机长度和探测器几何来定义入射真空波矢 $\mathbf k_{vac}$ 和探测器平面。
2. 应用来自平均内势 $U_0$ 的折射修正，得到晶体参考波矢 $\mathbf k_0$。
3. 枚举候选倒易点阵矢量 $\mathbf g$，并通过 $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ 和激发误差 $S_g$ 等量来评估其与埃瓦尔德球的距离。
4. 使用所选的强度模式计算每个反射的强度（参见 [7.1. SAED 模拟](../../7-diffraction-simulator/1-saed-simulation.md#强度计算)）。**动力学理论** 使用由本页的布洛赫波内核得到的 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$。
5. 将 $\mathbf k_0+\mathbf g$ 的方向投影到探测器平面上，并将其绘制为衍射斑点。

对于 PED，对进动的每个入射方向重复此计算，并对强度积分。

---

## 平均内势与折射

当电子从真空进入晶体时，平均内势 $U_0$ 会使其波数发生轻微变化。平行于表面的分量由边界条件确定，因此真空波矢 $\mathbf k_{vac}$ 与晶体参考波矢 $\mathbf k_0$ 可写为

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

其中 $x$ 是沿表面法线方向的修正。它由下式求得

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

[概览页面](index.md)中的 $P_g$、$Q_g$、激发误差以及结构矩阵 $\mathbf A$ 均使用这个 $\mathbf k_0$。吸收势还具有一个 $\mathbf g=\mathbf 0$ 分量 $U'_0$，它对在晶体中传播的波起到公共的平均衰减作用。

---

## 束选取

布洛赫波计算所用的有限束集合 $\{\mathbf g\}$ 按下式的值从小到大选取：

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

这倾向于选取倒易点阵矢量较短且同时靠近埃瓦尔德球的束。STEM 模拟采用不同的选束方法（[9.2. STEM 模拟](../../9-hrtem-stem-simulator/2-stem-simulation.md)）。

候选是通过埃瓦尔德球接近条件、从原点向外收集的反射，最多约 $8N$ 个。$N$ 是指定的束数，包含入射束。默认情况下，在选束边界处评分之差不超过容差的束会一并选取，因此数目可能超过 $N$。增大 $N$ 不会放宽接近条件，因此比较不同的 $N$ 看不出该条件的影响。用不同的晶胞描述同一晶体（例如将 F 晶胞写成 P1）可能改变束集合。STEM 使用不同的规则，参见 [9.2. STEM 模拟](../../9-hrtem-stem-simulator/2-stem-simulation.md)。

强晶带轴条件以及具有 HOLZ 线细节的 CBED 花样可能需要数百条束，而偏离晶带轴的条件可能用较少的束即可收敛。

---

## 求解器选择

透射系数用以下两种方法之一求得，两者求解的是同一个 Bethe 方程。

| 方法 | 特点 | 用途 |
|--------|---------|-------------|
| 本征值法 | 将结构矩阵 $\mathbf A$ 对角化，得到本征值 $\lambda^{(j)}$ 和本征矢量 $C_{\mathbf g}^{(j)}$。随后通过 $e^{2\pi i\lambda^{(j)}t}$ 计算厚度依赖性。 | SAED、PED、HRTEM、ALCHEMI 和 EBSD；采用 **逐入射方向** 的 STEM；**求解器** 设为 **Eigenproblem** 的 CBED |
| 矩阵指数法 | 直接计算散射矩阵 $\exp(2\pi i\mathbf A t)$。 | **求解器** 设为 **Auto**（默认）或 **Matrix exponential** 的 CBED |

CBED 的 **Auto** 在某些条件下会切换为本征值法（参见 [7.3. CBED 模拟](../../7-diffraction-simulator/3-cbed-simulation.md)）。STEM 默认的 **共享矩阵** 不使用这两种方法，而是让波依次通过各原子层进行计算（参见[计算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)）。

---

## 收敛性检查

要检查束集合是否足够大，请查看当束数从 $N-\Delta N$ 增加到 $N$ 时的相对变化：

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

对于 STEM，请比较各探测器角度范围的图像强度；对于 CBED，比较衍射盘内部和 HOLZ 线；对于 EBSD，比较主花样中的菊池带宽度和背景。

---

## 参见

- [附录 A3. 布洛赫波法动力学衍射](index.md)
- [7.1. SAED 模拟](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模拟](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 衍射模拟器](../../7-diffraction-simulator/index.md)
