# 射束相互作用

**射束相互作用** 计算所选晶体与 **X 射线、电子或中子** 入射束的相互作用：允许的反射及其结构因子、射束的衰减与输运、各元素的原子散射因子，以及（对于 X 射线）特征荧光线。

![射束相互作用](../assets/cap-zh-Hans-auto/FormBeamInteraction.png)

在窗口顶部选择入射束，在 **衍射**、**衰减 & 输运**、**散射因子** 和 **荧光** 选项卡上查看结果。使用下面各图中的 **X射线 / 电子 / 中子** 选项卡，可查看各射束下的窗口。

!!! tip "固体物理背景（附录 A2）"
    各选项卡上各个量的含义及其计算方法，在 **[附录 A2. 射束相互作用（固体物理背景）](appendix/a2-beam-interaction/index.md)** 中进行了说明。

!!! note "X 射线数据与捆绑的 xraylib 库"
    反常色散 $f'/f''$、吸收边跳跃、荧光产额、$F(q)+S(q)$ 以及质量衰减系数中的光电、瑞利和康普顿分量，是用随附的 **[xraylib](https://github.com/tschoonj/xraylib)** 库计算的。如果 xraylib 不可用，ReciPro 会使用其内部表（仅光电吸收衰减、仅特征线能量）。无法得到的值显示 **N/A** 或留空，各表的 **来源** 行说明使用了哪些数据。

---

## 键盘与鼠标快捷键

此窗口没有特殊的组合键。<kbd>F1</kbd> 打开本手册页。

→ 请参阅 **[21. 键盘与鼠标快捷键](21-shortcuts.md)** 以一览所有窗口。

---

## 射束与波长

![Wave Length Control](../assets/cap-zh-Hans-auto/FormBeamInteraction.waveLengthControl.png)

- **X射线 / 电子 / 中子** : 入射束的类型。
- 对于 **X射线**，选择 **Element**（阳极材料）和特征线（Kα 等）会设定该谱线的波长。
- **能量**（X 射线和电子用 keV，中子用 meV）和 **波长**（Å 或 nm）相互关联；修改其中一项，另一项会随之更新。
- **Unit (Å / nm)** 切换用于面间距及类似量的长度单位。
- 切换射束时，会恢复该射束上次使用的设置。初始设置为：X 射线为 Cu Kα，电子为 200 keV，中子为 25.3 meV（热中子）。这些设置在关闭 ReciPro 后不会保留。

可用的选项卡及其内容取决于射束：

| 射束 | 衍射 | 衰减 & 输运 | 散射因子 | 荧光 |
|------|------|------|------|------|
| **X射线** | 含反常色散的结构因子 | µ/ρ、µ、透射 + 吸收边（随能量） | $f(s)$（Waasmaier–Kirfel 或 Temari）或 $F(q)+S(q)$ | 特征线 + EDX 谱线棒 |
| **电子** | 电子结构因子 | σ、MFP、\|dE/ds\|、IMFP、射程（随能量） | Peng / Kirkland / 8-Gaussians / Temari | —（隐藏） |
| **中子** | 核结构因子 | 散射长度与截面（无能量曲线） | 散射长度（无 *s* 依赖） | —（隐藏） |

---

## 衍射 选项卡 {#reflections-tab}

列出晶体的反射以及每个反射的 **结构因子** 和衍射强度。对于 X 射线，结构因子包含当前能量下的 **反常色散** 项 $f'/f''$。即使没有反常色散，原子位置引起的相位差也可能使虚部（`F_inv`）不为零。

=== "X-ray"
    ![衍射 — X-ray](../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![衍射 — electron](../assets/cap-zh-Hans-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![衍射 — neutron](../assets/cap-zh-Hans-auto/FormBeamInteraction-neutron-reflections.png)

**选项**

- **粉末衍射强度（Bragg-Brentano 光路）** : 将相对强度计算为粉末衍射（Bragg–Brentano）强度 $I \propto m\,\lvert F\rvert^2 / V^2 \times L$，其中 $m$ 为多重度，$V$ 为晶胞体积；对 X 射线 $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$（Lorentz–偏振因子），对电子和中子 $L = 1/(\sin 2\theta\,\sin\theta)$（仅 Lorentz 因子）。射束无法到达的反射（d < λ/2，2θ 显示为 ∞）强度为 0。启用它还会开启并锁定接下来的两个选项。关闭时显示 $\lvert F\rvert^2$。
- **隐藏等效晶面**（默认开启） : 将晶体学等价的晶面合并为单一条目。仅在开启时显示 **多重性** 列。
- **隐藏禁戒晶面**（默认开启） : 排除因消光规则而系统消光的晶面。
- **晶面间距下限 >**（默认 1 Å） : 排除面间距更小的反射（长度单位遵循 **Unit** 的选择）。可接受的最小值为当前晶胞的 (a + b + c)/20。

| 列 | 含义 |
|------|------|
| **h, k, l** | 米勒指数 |
| **多重性** | 多重度（对称等价晶面的数量） |
| **d (Å)** | 面间距 |
| **q (2π/d)** | 散射矢量的大小 |
| **2θ (°)** | 所选波长的衍射角 |
| **F_real** | 结构因子的实部 |
| **F_inv** | 结构因子的虚部 |
| **\|F\|** | 结构因子振幅（$= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$） |
| **F^2** | 结构因子强度（$\lvert F\rvert^2$） |
| **Rel. Int. (%)** | 相对强度，以最强反射设为 100 |
| **条件** | 该反射未满足的反射条件（仅在 *隐藏禁戒晶面* 关闭时显示） |
| **i** | 冗余的米勒-布拉维指数 $i=-(h+k)$（仅当主窗口的 **选项(O) ▸ 使用米勒-布拉维 (hkil) 指数** 开启、且晶体为六方晶系或采用六方轴的三方晶系时显示） |

**衍射峰图。** 表格下方将相同的反射绘制为谱线棒图，最强的峰以其 *hkl* 标注。

- 横轴可以是 **2θ**（散射角，单位为度）、**d**（晶面间距）或 **Q**（$= 4\pi\sin\theta/\lambda$，散射矢量的模）。
- **Log I** 在线性与对数之间切换强度轴；对数标度可揭示弱峰。
- 在 **范围** 中设置横轴和强度轴的显示范围。

---

## 衰减 & 输运 选项卡

射束穿透材料的深度以及它如何损失能量。定义和公式参见[附录 A2. 衰减与输运](appendix/a2-beam-interaction/attenuation-transport.md)。

=== "X-ray"
    ![衰减 & 输运 — X-ray](../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![衰减 & 输运 — electron](../assets/cap-zh-Hans-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![衰减 & 输运 — neutron](../assets/cap-zh-Hans-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

单选按钮选择相对于光子能量（1–60 keV）所绘制的量。垂直线标记当前能量；若它超出该范围，图标题会注明，例如 *（当前 0.5 keV 超出范围）*。

- **µ/ρ** — **质量衰减系数**（cm²/g），显示 **total** 以及其 **photo**、**Rayleigh** 和 **Compton** 分量。
- **µ** — **线性衰减系数** $\mu = (\mu/\rho)\cdot\rho$（cm⁻¹）。透射强度遵循 $I = I_0\,e^{-\mu t}$。
- **T %** — 以百分比表示的 **透射** $T = e^{-\mu t}$，对应于 **厚度 t** 框（µm，默认 100 µm）中设定的样品厚度 **t**；用它来判断合理的样品厚度。

左侧的标量表在当前能量下列出：**µ/ρ (总)**、**µ (线性)**、**衰减长度**（$1/\mu$）、**HVL**（半值层，$\ln 2/\mu$）、厚度 *t* 下的 **透射率**、**µ_en/ρ**（质量能量吸收系数）、复折射率的 **δ** 和 **β**（$n = 1-\delta+i\beta$）、全外反射的 **θc (临界角)**，以及**X射线 SLD (实部)**（散射长度密度的实部）。下方的表列出每个元素的 **K** 和 **L3** **吸收边** 的能量及 **跃变** 比。

### Electron

单选按钮选择相对于射束能量所绘制的量（1–50 keV；初始视图显示 0–20 keV）。超出该范围的能量会在图标题中注明，例如 *（当前 200 keV 超出范围）*。

- **全部（归一化）** — 叠加弹性散射截面、弹性平均自由程和阻止本领，每条都按其自身最大值重新缩放。
- **σ 弹性 (nm²)** — 弹性散射截面：单个原子使电子发生弹性散射的可能性。
- **弹性 MFP (nm)** — 弹性平均自由程：两次弹性散射事件之间的平均距离。
- **|dE/ds| (keV/nm)** — 阻止本领的大小：每走一纳米损失的能量。
- **IMFP (nm)** — 非弹性平均自由程：两次非弹性散射事件之间的平均距离。
- **射程 CSDA (µm)** — 在连续减速近似下，能量降至 0.2 keV 为止的路径长度。

标量表列出当前能量下的上述各值，以及电子波长 **λ (电子)**、**等离子体 E** 和平均激发能 **J**、平均 **Z, A**，还有 Kanaya–Okayama **射程**（穿透深度的估计值）。逐元素表给出每个元素的原子分数和弹性截面 σ。弹性截面使用 **NIST Mott** 数据（50 eV–36 keV），在 36 keV 以上回退到 **screened Rutherford**。

### Neutron

对于中子，此选项卡只显示表格。标量表列出平均相干散射长度 **b̄ (相干)**、**相干 SLD**、平均相干散射截面、平均非相干散射截面、平均吸收截面和平均总截面（**σ̄_coh**、**σ̄_incoh**、**σ̄_abs**、**σ̄_total**），以及宏观总截面 **Σ_total (宏观)** 和相应的 **衰减长度 (1/Σ)**。吸收截面按当前波长用 1/v 定律估算。若样品含 Cd、Sm、Eu 或 Gd，其旁会标上星号，提示共振吸收可能使这一近似不可靠。下表按元素列出 **b_coh**、**σ_coh** 和原子分数。

---

## 散射因子 选项卡 {#scattering-factors-tab}

每种组成元素的原子散射因子，以各元素自身的颜色相对于 $s = \sin\theta/\lambda$（Å⁻¹）绘制。拖动 **垂直光标线**，即可在左侧的表中读出该位置处每个元素的值。

=== "X-ray"
    ![散射因子 — X-ray](../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![散射因子 — electron](../assets/cap-zh-Hans-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![散射因子 — neutron](../assets/cap-zh-Hans-auto/FormBeamInteraction-neutron-scattering.png)

- **X射线** 提供两种 **模型** 模式：**f(s)** 为常规的 X 射线原子散射因子（以电子为单位）；**F(q)+S(q)** 为 Rayleigh **相干** 形状因子 $F(q)$ 以及 Compton **非相干** 散射函数 $S(q)$（来自 xraylib）。**f(s)** 的数据来源可选 **Waasmaier–Kirfel**（默认；中性原子 Z = 1–98 和部分离子）或 **Temari**。该表还列出 f(s) 的数据来源（**模型** 列）以及当前能量下的反常色散项 **f'(E)** 和 **f''(E)**。
- **电子** 提供四种来源：**Peng**、**Kirkland**、**8-Gaussians** 和 **Temari**。表中显示 $f_e(s)$（nm）以及产生它的 **模型**。只有 **Peng** 有离子的参数。各模型的差异参见[附录 A2. 原子散射因子](appendix/a2-beam-interaction/scattering-factor.md)。
- **中子** 散射长度不依赖于 $s$，因此不绘制曲线；表中列出每个元素的相干散射长度 **b_coh** 及其相干 / 非相干截面。
- **Temari** 是用完全 Dirac 自洽场计算得到的表格（Temari dataset-factors v2.0.0，CC-BY-4.0）。它**仅涵盖中性原子 Z = 1–86**。
- 所选来源没有某个元素或离子的数据时，不绘制其曲线，表格单元格留空。
- **原子位移 (B)** 使用每个原子的各向同性位移参数，将每个因子乘以热阻尼 $e^{-B s^2}$。

---

## 荧光 选项卡 {#fluorescence-tab}

样品的特征 **荧光** 发射（仅限 X 射线束）。

![荧光 (X-ray)](../assets/cap-zh-Hans-auto/FormBeamInteraction-xray-fluorescence.png)

**EDX 发射谱线（参考列表，不考虑激发）** 图将每个元素的特征线（Kα1、Kα2、Kβ1、Lα1、Lα2、Lβ1）画在对应的光子能量处，线高正比于原子分数 × 辐射跃迁分支比 × 荧光产额。未对激发截面和探测器效率建模，因此“最强谱线”不一定是实测谱中最强的谱线。

下方的表逐线列出元素、线名、能量 **E keV**、相对强度 **Rel.I**（该谱线在填充其壳层空穴的辐射跃迁中所占的比例，%）以及荧光产额 **ω**。标量表报告每个元素的 K 壳层产额 **ω_K**、**最强谱线（不考虑激发）**，以及数值的 **来源**：各值均来自 xraylib 时为 *xraylib (E, I, ω)*，谱线能量取自内部表时为 *internal (E only)*。

---

## 复制到剪贴板

在 **衍射** 选项卡中按 **复制**。在其他选项卡中，右键单击表格并选择 **复制表格**。表格以文本形式复制，可粘贴到电子表格中。

---

## 另请参阅

- [晶体数据库](1-crystal-database.md)
- [衍射模拟器](7-diffraction-simulator/index.md)
- [附录 A2. 射束相互作用（固体物理背景）](appendix/a2-beam-interaction/index.md)
