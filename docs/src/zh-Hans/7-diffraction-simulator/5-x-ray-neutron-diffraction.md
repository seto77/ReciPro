# X 射线 / 中子衍射模拟

**X 射线 / 中子衍射模拟**计算单晶的 X 射线和中子衍射图样。它是[衍射模拟器](index.md)的主要模式之一。

> 关于绘制和保存等所有模式共用的操作，请参见[概览页](index.md)。

GUI 条件: 波源 = X射线 / 中子 · 光学 = 平行束 / 进动（X射线，ZOLZ） / 背反射劳厄（X射线） · 强度计算 = 仅激发误差 / 运动学 & 激发误差

![X 射线 / 中子模式下的衍射模拟器](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator-xray.png)

---

## 概览

衍射常用的 X 射线的波长比常规透射电子显微镜中的电子波长更长。因此埃瓦尔德球的曲率更大，同时满足衍射条件的倒易点通常更少。多重散射较弱时，可用运动学理论近似计算强度。ReciPro 仅支持电子的动力学衍射计算。

---

## 波源 {#wave-length}

![波源](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

选择 **X射线** 作为 **波源**。X 射线可以用两种方式指定: 特征 X 射线和同步辐射。

### 特征 X 射线

选择一个**元素**和一个**跃迁**即可确定特征 X 射线的波长。跃迁以 Siegbahn 记号指定（Kα₁ / Kα₂ / Kβ 等）。代表性元素的 Kα₁ 波长:

| 元素 | 谱线 | 波长 (Å) | 能量 (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### 同步辐射

将 **Element** 设为 **0: Custom**，直接输入能量 (keV) 或波长 (Å)。可以使用任意波长。

---

## 光学 {#incident-beam-mode}

![光学](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

X 射线有三种模式可用。

### 平行束 {#parallel}

平面波入射到晶体上。

### 进动（X射线，ZOLZ）— 进动相机 {#precession-x-ray--precession-camera}

模拟 X 射线进动照片，它只记录倒易点阵的零阶劳厄带（ZOLZ）层面。德拜环被绘制为半径 $2L_2\sin\theta$（$L_2$ = 相机长度 2）的圆，与 2θ 刻度圆相同。

### 背反射劳厄（X射线）— 背反射劳厄法 {#back-laue-back-reflection-laue}

用白色（多色）X 射线模拟背反射劳厄图样。**波源** 控件中的能量 / 波长输入框和元素选择器被隐藏，改为显示 **Flat white**。斑点投影到源侧、位于相机长度处并**垂直于射束**的平面探测器上。[探测器几何](index.md#detector-geometry)中的探测器倾斜 **Tau / Phi** 不使用。

- 白光谱在 **50 keV** 处截断：收集 $d$ 不小于 $\lambda(50\ \text{keV})/2$ 的反射，且不施加谱权重。
- 位于过原点的同一直线上的高次谐波 $n\mathbf{g}$ 落在同一个斑点上；它们的 $\lvert F\rvert^2$ 被加总，并按最强斑点归一化。
- **反常色散 (f', f'')** 被禁用（能量不是单一值），在此模式下 **斑点半径** 没有单位。
- 2θ（鼠标位置、斑点标签和 2θ 刻度）为散射角：中心的射束孔处为 180°，向外减小。
- 选中多个晶体时（或勾选 **按晶体指定颜色** 时），各晶体的斑点使用该晶体的颜色。

---

## 强度计算

![强度计算](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

以下说明适用于平行束和进动 X 射线衍射。在背反射劳厄模式下，两种设置都采用结构因子模的平方，并将重叠的各级反射强度相加。

### 仅激发误差

斑点的大小或亮度，在平行束模式下取决于倒易点到埃瓦尔德球的径向距离，在进动模式下取决于倒易点到零阶劳厄带平面的距离。截断条件以及仅在此模式下出现的选项（禁戒反射等）与 [SAED](1-saed-simulation.md#仅激发误差) 相同。

### 运动学 & 激发误差

除激发误差外，结构因子模的平方 $\lvert F_{hkl} \rvert^2$ 也被纳入强度。不包含洛伦兹因子和偏振因子。

- **反常色散 (f', f'')**（仅 X 射线，默认开启） : 把当前 X 射线能量下的反常色散项 f′、f″ 加到原子散射因子中，绘制德拜环时也一样。在非中心对称晶体中，这可能使 Friedel 定律失效，导致 $hkl$ 与 $\bar h\bar k\bar l$（Bijvoet 对）的强度不同。参见[结构因子](../appendix/a2-beam-interaction/structure-factor.md)。

---

## 斑点外观

![外观](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各项与 [SAED 的斑点外观](1-saed-simulation.md#斑点外观)相同。

---

## 德拜环（多晶）

在工具栏上启用 **德拜环**，可显示多晶样品的德拜环。相关设置位于[绘制叠加层选项卡](index.md#drawing-overlay-tabs)的德拜环选项卡。

---

## 中子衍射

在 **波源** 中选择 **中子** 即可计算中子衍射图样。
输入能量 (meV) 或波长（Å 或 nm，可切换；默认 Å）。**光学** 只能为 **平行束**，强度计算为 **仅激发误差** 或 **运动学 & 激发误差**。运动学强度使用中子散射长度代替原子散射因子。

---

## X 射线衍射与电子衍射的区别

| 特征 | X 射线衍射 | 电子衍射 |
|---------|-------------------|----------------------|
| 波长 | 长 (0.5–2.5 Å) | 短 (0.02–0.04 Å) |
| 埃瓦尔德球曲率 | 大 | 小（近乎平坦） |
| 同时反射数 | 少 | 多 |
| 散射因子 | 原子散射因子 $f(s)$ | 电子散射因子 $f_e(s)$ |
| 动力学效应 | 通常较小 | 大 |
| 消光规则 | 运动学计算遵守消光规则。实验中多重衍射可能产生禁戒反射 | 多重散射可能使禁戒反射出现 |

---

## 通用操作

探测器几何在下面的窗口中设置（参见[探测器几何](index.md#detector-geometry)）。

![探测器几何设置](../../assets/cap-zh-Hans-auto/FormDiffractionSimulatorGeometry.png)

---

## 另请参阅

- [衍射模拟器（概览）](index.md)
- [SAED 模拟](1-saed-simulation.md)
- [进动电子衍射 (PED) 模拟](2-ped-simulation.md)
- [会聚束电子衍射 (CBED) 模拟](3-cbed-simulation.md)
- [坐标系 — 晶体取向](../appendix/a1-coordinate-system/1-orientation.md)
