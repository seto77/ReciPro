# 进动电子衍射 (PED) 模拟

**PED（进动电子衍射，Precession Electron Diffraction）** 模拟计算的是通过使入射束在绕光轴的锥面上进动而获得的电子衍射图。

> 本页列出当您选择 **波源 = 电子，光学 = 进动（电子），强度计算 = 动力学理论（自动）** 时右侧出现的全部设置项。请注意，**在光学中选择 进动（电子） 会自动将强度计算切换为 动力学理论**。关于绘制和保存等窗口级操作，请参见[概览页面](index.md)。

GUI 条件：**波源 = 电子，光学 = 进动（电子），强度计算 = 动力学理论（自动）**

![PED 模式下的衍射模拟器](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator-ped.png)

---

## 概览

在 PED 中，电子束在绕光轴的锥面上进动，对进动锥上各入射方向的衍射强度取平均。与常规 SAED 相比，PED 有以下特点：

- 对束方向取平均可减弱动力学效应，但不能消除：强度仍随厚度变化，并不是运动学强度
- 高阶劳厄带（HOLZ）反射可能更容易观察
- 其强度往往比 SAED 强度更适合结构分析

---

## 波源 {#wavelength-setup}

![波源](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

由于 PED 属于电子衍射，请选择 **电子** 作为 **波源**。输入电子能量 (keV) 或波长（Å 或 nm，可切换；默认 Å），程序会根据相对论能量–波长关系算出另一项。

---

## 光学 {#incident-beam}

![光学](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

在 **光学**（入射束的几何）中，请选择 **进动（电子）**（仅在选择了 **电子** 时可用）。

> **注意** : 选择 **进动（电子）** 会**自动将强度计算切换为 动力学理论**，并出现布洛赫波法设置面板和进动设置面板。**仅激发误差** / **运动学 & 激发误差** 将无法再被选择。

---

## 进动设置

![进动参数](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

设置进动锥的形状和采样。

| 参数 | 说明 | 推荐值 |
|-----------|-------------|-------------|
| **进动角** | 进动角 = 进动锥的半顶角（mrad；0.1–500，默认 50）<!-- 261106Cl 作者の決定 D1 -->。默认值 50 mrad 高于推荐范围，请输入您实验的角度 | 10–40 mrad |
| **步长** | 在进动锥上采样的平行束方向数（2–1080，默认 36）。值越大积分越平滑，但计算时间线性增加。较厚的样品需要更多方向：在 200 kV、17.5 mrad 下对 Si 和 GaAs（64 和 128 个波）的测试中，从 32 个方向增加到 64 个方向时，强度组的变化在 20 nm 时小于 0.05 %，在 100 nm 时为 7–8 %（包含直射束的相对 L2 差） | 36–72 |

---

## 强度计算与布洛赫波设置

一旦选择 **进动（电子）**，**强度计算** 即被固定为 **动力学理论**（自动）。对于每个进动方向上的平行束，用布洛赫波法（动力学计算）计算衍射强度，再对每个反射在所有进动步上的强度取平均，得到 PED 花样。

![布洛赫波参数](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| 参数 | 说明 | 推荐值 |
|-----------|-------------|-------------|
| **衍射波数目** | 指定每个入射方向要计入的衍射束数（8–1000，默认 240）。在截断处若有并列反射，实际束数可能更多。本征值计算量按 $O(N^3)$ 增长 | 从默认值开始，逐步增加束数以检查收敛性 |
| **厚度** | 动力学计算中所用的样品厚度（nm；0.01–10000，默认 50） | — |

计算开销大致为“步数 × 每个方向的布洛赫波计算”。关于动力学计算的细节，请参见[动力学计算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)。

---

## 衍射斑外观

![外观](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

控制每个衍射斑的绘制方式。

- **实心球 / 高斯**：在 PED 中，**实心球** 将斑点绘制成圆盘，面积与取向平均后的衍射强度成正比。**高斯** 绘制 $\sigma = R$ 的二维高斯分布。
- **不透明度**：斑点的不透明度，范围为 0–100%。选择 **实心球** 时，0% 为完全透明，100% 为完全不透明。选择 **高斯** 时，只有在色阶为 **Gray** 时，此设置才会按比例调整由强度决定的不透明度。
- **斑点半径** (R) : 倒易点阵点的半径。在线性强度标度下，高斯积分 $=$ 亮度 $\times I_\text{dyn}$，而实心球使用半径 $R \times I_\text{dyn}^{1/2}$（使面积正比于动力学强度）。
- **亮度**、**色阶**、**对数刻度** : 仅在 **高斯** 模式下显示。**亮度** 缩放所绘高斯函数的积分强度；**色阶** 可选 **Gray**（衍射斑使用下面的斑点颜色）、**Cold-warm**、**Spectrum** 或 **Fire**；**对数刻度** 以对数刻度显示强度。
- **斑点颜色** : 在 **色阶** 为 **Gray**（初始设置）时显示：**一般斑点** / **消光斑点 (螺旋或滑移)** / **消光斑点 (点阵心化)**。
- **按晶体指定颜色** : 以分配给每个晶体的颜色绘制衍射斑。

---

## 与 SAED 的对比

| 特性 | SAED | PED |
|---------|------|-----|
| 束 | 平行、固定 | 进动（锥面扫描） |
| 动力学效应 | 可能很强 | 取向平均可减弱动力学效应 |
| HOLZ 反射 | 可能难以观察 | 可能更清晰 |
| 强度可靠性 | 用于结构分析可能不足 | 往往比 SAED 更适合结构分析 |
| 计算时间 | 短 | 长 |

---

## 另请参见

- [衍射模拟器（概览）](index.md)
- [X 射线衍射模拟](5-x-ray-neutron-diffraction.md)
- [SAED 模拟](1-saed-simulation.md)
- [动力学计算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)
