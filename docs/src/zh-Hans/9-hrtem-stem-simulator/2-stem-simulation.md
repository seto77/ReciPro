# STEM 模拟

**STEM（扫描透射电子显微术，Scanning Transmission Electron Microscopy）** 模拟使用布洛赫波法计算扫描透射电子显微图像。

![STEM 模式下的模拟器](../../assets/cap-zh-Hans-auto/FormImageSimulator-stem.png)

> 本页列出当 **Image mode = STEM** 时右侧出现的所有设置。关于左侧的结果显示、亮度和归一化控件，请参阅[概述页面](index.md)。下面仅重复 STEM 特有的**显示对象**。

---

## 概述

会聚电子束在样品上扫描，每个扫描位置处透射和散射的电子由环形探测器收集。ReciPro 使用布洛赫波法（动力学计算）计算 STEM 图像。

### 计算流程

1. 在每个扫描位置，对会聚探针的每个入射方向，用布洛赫波法计算衍射强度。
2. 在探测器的角度范围内对散射强度积分。
3. 弹性散射和热漫散射（TDS）的贡献都可以计算。

理论部分请参阅[附录 A3.4 — STEM 计算](../appendix/a3-bloch-wave/stem.md)。

---

## 探测器类型

| 探测器 | 角度范围 | 主要贡献 | 衬度 |
|----------|-------------|-------------------|----------|
| **BF**（明场） | 0 – 会聚半角 | 弹性 | 相位衬度 |
| **ABF**（环形明场） | 会聚半角内侧部分 | 弹性 | 对轻元素敏感 |
| **LAADF**（低角环形暗场） | 会聚半角外侧附近 | 弹性 + TDS | 对应变敏感 |
| **HAADF**（高角环形暗场） | 远在会聚半角之外 | TDS（非弹性） | Z 衬度（$\propto Z^2$） |

> **典型探测器设置**（每种均可从 STEM 选项的右键菜单中一键调用，全部以会聚半角 α = 25 mrad 为例）：
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## 样品参数

![样品参数](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **厚度** ：样品厚度（nm）。在 **序列图像** 模式下此值被忽略。

---

## TEM 条件

![TEM 条件](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| 参数 | 说明 | 默认值 / 典型值 |
|-----------|-------------|-------------------|
| **加速电压** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | 加速电压 (kV)。旁边显示经相对论修正的电子波长 | 200 kV |
| **Defocus Δf** | 物镜（探针形成透镜）的欠焦量（nm） | −57.8 nm |
| **Cs** | 球差系数（mm）。影响探针尺寸 | 0.5–1.0 mm |
| **Cc** | 色差系数（mm） | 1.0–2.0 mm |
| **ΔV** | 电子能量分散的半高全宽（eV） | 0.5–2.0 eV |

> **β（照明半角）在 STEM 模式下被禁用**，因为其作用由会聚半角 α 承担。欠焦和 Cs 通过与 HRTEM 相同的像差函数 $\chi$ 进入探针（负的 Δf = 欠焦；见 [HRTEM 模拟](1-hrtem-simulation.md#tem-conditions)）。**TEM 条件** 的右键菜单（像差归零、谢尔策欠焦、显微镜预设）在这里同样可用。

---

## STEM 选项（光学）

![STEM 选项（光学）](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

设置会聚探针和环形探测器的几何参数。右侧还会显示每个角度换算为倒空间半径 $\sin\theta/\lambda$（nm⁻¹）后的值。

| 参数 | 说明 | 默认值 / 典型值 |
|-----------|-------------|-------------------|
| **会聚半角 α** | 会聚探针的半角（mrad）。较大的值得到更细的探针并改变衍射衬度 | 25 mrad（默认）；15–25 mrad |
| **环形探测器 — 内** | 环形探测器的内侧收集半角（mrad）。此角度以内的信号被排除 | 0（默认）；BF: 0, HAADF: 80 |
| **环形探测器 — 外** | 环形探测器的外侧收集半角（mrad）。此角度以外的信号被排除 | 20（默认）；BF: 5, HAADF: 250 |
| **有效电子源尺寸 (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | 有效电子源尺寸（pm）。在计算之后以高斯卷积的形式作用于每一幅 Elastic / TDS / EDX 图像。较大的值会使图像模糊并降低细节衬度 | 20 pm（默认） |

探测器角度只作用于 STEM 参考图像（Elastic / TDS / Elastic & TDS）；STEM-EDX 分布图不使用它们。上述默认值仅在首次启动时适用；之后会恢复上次使用的值。

---

## STEM 选项（模拟）

![STEM 选项（模拟）](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **切片厚度 (TDS)** ：计算 TDS（热漫、非弹性）强度时所用的样品切片厚度（nm，默认 1，范围 0.1–10）。较小的值更精确但更慢。
- **角分辨率** ：入射探针方向的角度采样分辨率（mrad，默认 0.4）。较小的值对探针采样更精细但更慢。探针方向构成 $N\times N$ 网格，$N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$，其中只计算位于比会聚角大约 5 %（插值余量）的圆盘内的方向；因此方向数按 $\alpha/\Delta\alpha$ 的平方增长，是左右计算时间的最主要因素。输入框下方的一行显示网格（例如 `网格: 132²`）；收敛实测值参见[探针的角度采样](../appendix/a3-bloch-wave/stem.md#angular-sampling)。
<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **所用基组** / **落在环内的弹性束** ：框底部的两行，说明当前显示的 STEM 像所用的衍射束基组；首次计算前显示“—”。第一行给出束数，以及在晶带轴入射时各劳厄带层 *l* 的束数：`l=0` 为零阶劳厄带，正的 *l* 为出现 HOLZ 环的埃瓦尔德球一侧（例如 `所用基组: 305 个衍射束（l=-1/0/1: 92/121/92）`）；偏离晶带轴时则显示“偏离晶带轴”。第二行统计中心落在探测器环内的弹性束数，以及其中 HOLZ 束的数目。在晶带轴入射时，其下方的第三行给出其束能到达探测器的最低 HOLZ 环，以及该环带中有多少个束在基组内（例如 `HOLZ 环 111–114 mrad（l=1）: 环带 228 个束中的 44 个`）。环带是该层中被探针会聚锥内某个入射方向精确激发的束（$|Q| \le 2|g_{xy}|\,k\sin\alpha$，近轴估计）；它们从所示的两个角度之间出射（对严格的晶带轴，从会聚锥中心到边缘），因此环的弹性强度只能经由这些束进入像。所有反射的结构因子都为零的层（例如 Si [111] 的 *l* = 2）会被跳过，尽管多重散射仍可能使其带有一些强度；对于大晶胞，环带由抽样估计并标以“~”。基组所含的环带不足一半时，第二、三行显示为橙色。橙色只是提醒增加束数来确认结果，并不表示结果有误。默认基组优先选取估计重要度大的束；在 200 kV 的测试中（会聚半角 25 mrad、探测器 80–200 mrad、厚度 20–80 nm），环带尚未包含一半时，像平均值与参考计算的差就已经很小。Si [001]（环在 96–99 mrad，环带 352 个束）：300 个束（含环带 68 个）时为 1.5 %，600 个束（128 个）时为 1.0 %。Au [001]（111–114 mrad，环带 228 个束）：300 个束（44 个）时为 2.9 %，600 个束（108 个）时为 1.1 %。Si [111]（*l* = 3，126–129 mrad）：300 个束且完全不含环带时为 1.6 %。HOLZ 束（*l* ≠ 0）同样以 g 与 −g 成对选取，只有在该对足够重要时才加入：200 kV、80 个束时，Si [001] 取 24 个，Si [111] 取 36 个，而 Au [001] 和 SrTiO₃ [001] 一个也不取。基组包含零层的两侧：候选束在 g → −g 下闭合，因此第 −l 层与第 +l 层的束数相同。每一对 g 与 −g 按一阶重要度之和排序；重要度为 $\min(1, |U_g/Q_g|)$ 在会聚圆内的平均值，其中 $Q_g$ 包含随入射方向的变化。该排序决定各劳厄层的束数。随后零层按 $|g|$ 从小到大以整个壳层填充，并跳过结构因子实际为零的反射，因此总数可能与指定的数目略有不同。宏属性 `STEM.HolzBothSides = false` 可回到单侧基组（主要是埃瓦尔德球一侧；无论用多少束，TDS 强度都会相对偏低百分之几），实验性的 `STEM.TdsKernel` 可选择 TDS 计算的探测器核。设置这些选项时，第一行会注明。计算后将鼠标移到状态栏可查看各层的面内范围；宏函数 `STEM.BasisSummary()` 返回相同的明细。

---

## 单幅/序列模式

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![单幅/序列模式](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **单幅图像** ：在当前厚度下计算一张 STEM 图像。
- **序列图像** ：生成一系列图像，厚度 / 欠焦量按阶梯变化（由 **起始 / 步长 / 数量** 设置；下方的列表也可直接编辑）。

---

## 图像属性

![图像属性](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **尺寸 (宽×高)** ：扫描图像的像素数（默认 512×512）。本征解和 $I(Q)$ 的计算（状态栏中的第 1–4 阶段）与它无关；它只参与由 $I(Q)$ 系数合成实空间图像的最后一步，其开销正比于 像素数 × $Q$ 矢量数。
- **分辨率** ：采样分辨率（pm/px）。

---

## 衍射波

![衍射波](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Bethe 方法所请求的布洛赫波数目（默认 80）。本征值问题的计算量按该数目的立方增长。**默认值用于快速查看；请增加数目来确认结果。** 下表为与使用 600～2000 个束的参考计算相比，像平均值的差（TDS 与总强度，厚度 20～80 nm 内的最大值；200 kV、会聚半角 25 mrad、探测器 80～200 mrad、$B$ = 0.5 Å²）。单个像素的偏差可能更大（SrTiO₃ 用 80 个束时为像最大值的 33 %）。参考计算本身对 Fe₃O₄ 也有约 1 % 的不确定度。差值并不总是单调减小，因此请比较三个以上的数目。晶胞较大的晶体（如斜方辉石）可能需要 1000 个以上。对于 BF 和 ABF 像（0～10 和 11～22 mrad），像素误差的最大值在 300 个束时为 Si 1～2 %、SrTiO₃ 6～11 %，在 600 个束时为 1 % 和 2～4 %。对于 SrTiO₃ 的 EDX 图（厚度至 39 nm），128 个束时为 3～6 %，300 个束时约为 1 %。 <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | 晶体与方向 | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0.3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## 衬度传递函数 (STEM) {#ctf-stem}

**TEM 条件** 中的 **衬度传递函数 (CTF)** 复选框会打开与 HRTEM 模式相同的 CTF 窗口。在 STEM 模式下有两个选项：

- **相干成像** ：与 HRTEM 一样绘制 $\sin\chi$、$\cos\chi$、$E_\text{s}$、$E_\text{c}$、PCTF 和 ACTF，但 $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ 取自有效光源尺寸（$\sigma_s$ = FWHM / $2\sqrt{2\ln2}$），PCTF / ACTF 在会聚角处截断。
- **非相干成像** ：绘制非相干传递函数，它由透镜函数在两个探针形成光阑重叠区域上的积分（光阑以 192 × 192 采样）乘以 $\exp(-2\pi^2\sigma_s^2u^2)$ 得到。

---

## STEM 显示对象（结果侧） {#stem-display-target}

![STEM 图像](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

窗口左下角的显示开关用于选择显示已计算 STEM 图像的哪个散射分量（无需重新计算即可切换）。

| 显示对象 | 说明 |
|----------------|-------------|
| **Elastic** | 仅弹性散射的图像 |
| **TDS** | 仅热漫散射的图像 |
| **Elastic & TDS** | 弹性 + TDS 之和 |
| **EDX** | 特征 X 射线分布图。要显示的谱线（例如 `O-K`）在下方的组合框中选择；*归一化*中的 **EDX 共用**将同一物理量的通道（壳层通道 = 空位，谱线系 = X 射线光子）置于同一显示范围内，因此在这些通道之间切换时图像不会被重新定标 |

!!! note
    三幅图像均由傅里叶求和的实部重建，因此 **Elastic & TDS** 恰为另外两幅之和。4.944 之前的版本改取模，破坏了这一恒等关系，并使暗像素略微变亮。参见[重建为实数图像](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)。

!!! note "像素值"
    **Elastic**、**TDS**、**Elastic & TDS** 的值是到达探测器的入射电子比例，覆盖所有角度的探测器在厚度 0 时为 1。在*归一化*中取消勾选 **Min** / **Max** 时，这些值会写入 TIFF，也可通过宏函数 `STEM.GetImageValues()` 获得。4.956 及之前的版本不是除以入射方向数，而是除以 (div/2)²（div 为方向网格一边的数目，即**角分辨率**下的 `Grid: div²`），因此数值约大 2.7 倍（随 div 略有变化）。显示的图像不变。探测器范围包含内侧角度、不包含外侧角度，因此相邻环形探测器的图像相加完全一致。

---

## STEM-EDX 元素分布图 {#stem-edx}

![STEM-EDX 元素分布图](../../assets/cap-zh-Hans-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

勾选**计算 EDX 分布图**后，会在计算 ADF 型图像的同时计算特征 X 射线分布图。这并不是一种独立的模式：弹性、TDS 和 EDX 信号都来自同一次 STEM 计算，算完之后可在 [STEM 显示对象](#stem-display-target)中切换显示，无需重新计算。

这里没有元素选择器。勾选该复选框后，**当前晶体在当前加速电压下所有可计算的元素/壳层通道**都会被计算，复选框下方的一行会将它们列出（例如 `3 张图: O-K, Mg-K, Al-K`）。当加速电压在 30–400 kV（内置数据表的范围）内、电离边低于加速电压、且该壳层在内置数据的覆盖范围内（K：C–Sn (Z = 6–50)；L1–L3：Ca–Rn (Z = 20–86)；M1–M3：Zn–Rn (Z = 30–86)；M4–M5：As–Rn (Z = 33–86)）时，通道即为可用；L 与 M 通道是所收录各支壳层之和。内置数据表为每个通道存储了散射矢量直至 16 Å⁻¹（加速电压较低时则更短）的全相对论电离形状因子。不进行外推：在计算所需的散射矢量超出某一行收录范围之处，形状因子取为 0，并在 EDX 组合框中为该通道标上 ⚠。若没有任何可用通道，程序会拒绝计算并给出说明信息，而不是生成一张空白分布图。

探针方向网格显示在 *STEM 选项（模拟）* 的 **角分辨率** 下方；勾选 **计算 EDX 分布图** 时会附加建议的划分数，例如 `网格: 132²（建议: ≥48²）`。该网格由**角分辨率**和会聚半角决定；参见[探针的角度采样](../appendix/a3-bloch-wave/stem.md#angular-sampling)。当划分低于建议值时，±q 厄米残差可能超出容差并中止计算，因此该数值会变为橙色，并在计算开始前弹出确认对话框。

!!! warning "这些数值的含义"
    壳层通道（K、L、M）的分布图给出的是**每个入射电子产生的内壳层空位数**，未计入荧光产额。勾选 **谱线系 (Kα, Lα…)** 时计算的谱线系（Kα、Kβ、Lα、Lβ、Mα）分布图给出的是**每个入射电子产生的 X 射线光子数**（全方向，探测之前）：已计入荧光产额、Coster–Kronig 与辐射级联以及谱线分支比（xraylib 4.2.1），未计入俄歇级联。两者都是模型量，而不是预测的 X 射线计数：样品内的自吸收、探测器立体角和探测器效率均**未**计入。请将这些分布图用于考察空间分布、比较厚度或取向，而不要用于绝对定量。

### 探测器参数（预留）

**自吸收**、**出射角**和**探测器**已布置在面板上但处于禁用状态：它们属于尚未实现的探测器模型，先行显示是为了在该模型实装时面板布局不发生变化。这些因素将来的影响在性质上各不相同：

| 因素 | 单张图内的像素间衬度 | 元素图之间的比值 |
|---|---|---|
| 自吸收（出射角） | **会改变** | **会改变** |
| 探测器窗口 / 死层 / 效率 | 无影响 | **显著改变** |
| 探测器立体角、束流、驻留时间 | 无影响 | 无影响 |

最后一行正是 ReciPro 完全不提供束流和驻留时间设置的原因：它们给每张图的每个像素乘上同一个数，在任何比值中都会消去，经显示归一化后更是完全不可见。

### 精度与开销

STEM-EDX 对波数和切片厚度没有额外限制：它与 ADF 型图像走完全相同的计算路径，因此适用于 STEM 的设置同样适用于 EDX。

与波数或角分辨率一样，精度由使用者自行把握。作为参考，深度积分误差与**切片厚度 (TDS)** 大致成正比：1 nm 时约 2–3 %，2 nm 时约 4–8 %，4 nm 时约 12–23 %（相对峰值，SrTiO₃、厚 39 nm）。切片厚度减半时误差大致减半，深度积分的计算量则大致翻倍。

设置了像差时（例如 Cs = 1 mm 加 Scherzer 欠焦、α = 25 mrad），像差相位会在探针方向网格上快速振荡，即使网格很细，STEM-EDX 也可能以 *non-Hermitian residual* 错误拒绝运行——这一拒绝是为了保护分布图不受百分之几量级的网格伪影影响。请减小 Cs 与欠焦（EDX 分布图的扫描平均完全不依赖像差），或将**角分辨率**设得明显更细并接受更长的计算时间。

---

## 计算开销

STEM 模拟的计算开销很大，因此应适当设置以下参数。

| 因素 | 影响 |
|--------|--------|
| **会聚半角** | 越大 → CBED 盘重叠越多 → 开销越高 |
| **布洛赫波** | 本征值问题的开销按 N³ 增长 |
| **角度分辨率** | 越精细 → 越精确，但开销按 N² 增长 |
| **图像像素（Size）** | 只影响最后的实空间合成（像素数 × $Q$ 矢量数）；第 1–4 阶段与它无关 |

---

## 温度因子的重要性

对于 HAADF-STEM 模拟，原子必须具有非零的各向同性温度因子（德拜-沃勒因子）。请使用已知值，例如文献中的数值。若该值未知，可在试算时使用 $B \approx 0.5\ \text{Å}^2$。当温度因子为零时，TDS 强度为零，HAADF 图像将无法正确计算。

默认情况下，环形探测器的 TDS 信号采用探测器核的局域近似。在束数较少的测试中（32 个束、厚度 30 nm、会聚半角 15 mrad），像平均值与使用完整非局域核的计算相比，200 kV 下的 Si 和 Au 相差 −7～−11 %，20 kV 下的 Au 相差 +38 %。参考计算在束方向的取样上尚未收敛，因此这些数值仅表示符号和大小。使用 HAADF 绝对强度时请考虑这一点。

| 探测器 | 范围 | 主要贡献 |
|----------|-------|-------------------|
| BF, ABF | 会聚半角以内 | 弹性 |
| LAADF, HAADF | 会聚半角以外 | 非弹性（TDS） |

---

## 与 Dr. Probe 的比较

已确认 ReciPro 的 STEM 模拟与广泛使用的 Dr. Probe GUI（v1.10）高度一致。下图就 BF、ABF、LAADF 和 HAADF 探测器，在一个厚度系列（2.96–60.05 nm）上对二者进行了比较，分别为无像差（左）以及 Cs = 0.2 mm、欠焦 = −25.9 nm（右）。两套程序在所有探测器类型和厚度下都相符。该比较使用 ReciPro v4.854 进行，早于之后对束基组和归一化的更改。

![STEM 模拟比较：Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

更详细的报告以 PDF 形式提供：[Dr. Probe GUI (v1.10) 与 ReciPro (v4.854) 的 STEM 模拟比较](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf)。

---

## 与 py_multislice 的比较

ReciPro 的 STEM-EDX 元素分布图还与独立的多层法 / 冻结声子程序 [py_multislice](https://github.com/HamishGBrown/py_multislice) 进行了对比。下图比较了 SrTiO₃ [001]、200 kV 下 O-K、Ti-K、Sr-L 的分布图，覆盖厚度序列（3.91〜62.48 nm），左侧无像差，右侧 Cs = 0.2 mm、欠焦 −25.9 nm。

![STEM-EDX 模拟比较：py_multislice 与 ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

在薄样品极限下，归一化后的分布形状对 Ti-K 和 Sr-L 一致到 1〜2 %。**总量**相差 ±10〜17 %，原因是两者的电离截面来自不同来源（ReciPro 用 Bote–Salvat，py_multislice 用 Allen 组的数据表）。ReciPro / py_multislice 之比还随厚度下降，是因为 ReciPro 的吸收势模型会移除热散射电子，而冻结声子中这些电子仍在继续电离——这正是吸收近似用于 EDX 时实际误差的定量结果。

包含定量曲线和空间频率分析的完整报告可参见 PDF：[py_multislice 与 ReciPro (v4.945，电离数据集 v3.0.0) 的 STEM-EDX 模拟比较](../../assets/references/STEM_EDX_pyms_comparison.pdf)。

---

## 另见

- [HRTEM/STEM 模拟器（概述）](index.md)
- [HRTEM 模拟](1-hrtem-simulation.md)
- [势模拟](3-potential-simulation.md)
- [附录 A3.4 — STEM 计算](../appendix/a3-bloch-wave/stem.md)
