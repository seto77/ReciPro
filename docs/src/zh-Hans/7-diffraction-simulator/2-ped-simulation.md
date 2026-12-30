# 进动电子衍射 (PED) 模拟

**PED（进动电子衍射，Precession Electron Diffraction）** 模拟计算的是通过使入射束在绕光轴的锥面上进动而获得的电子衍射图。

> 关于绘制和保存等所有模式共用的操作，请参见[概览页面](index.md)。

GUI 条件：**波源 = 电子，光学 = 进动（电子），强度计算 = 动力学理论（自动）**

![PED 模式下的衍射模拟器](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator-ped.png)

---

## 概览

在 PED 中，电子束在绕光轴的锥面上进动，对进动锥上各入射方向的衍射强度取平均。取平均可减弱动力学效应，但不能消除：强度仍随厚度变化，并不是运动学强度。

---

## 波源 {#wavelength-setup}

![波源](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

选择 **电子** 作为 **波源**，并输入能量或波长（与 [SAED](1-saed-simulation.md#wave-length) 相同）。

---

## 光学 {#incident-beam}

![光学](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

在 **光学**（入射束的几何）中，请选择 **进动（电子）**。此时 **强度计算** 被固定为 **动力学理论**，并出现布洛赫波法设置面板和进动设置面板。

---

## 进动设置

![进动参数](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| 参数 | 说明 | 推荐值 |
|-----------|-------------|-------------|
| **进动角** | 进动锥的半顶角（mrad；0.1–500，默认 50）。默认值 50 mrad 高于推荐范围，请输入您实验的角度 | 10–40 mrad |
| **步长** | 在进动锥上采样的平行束方向数（2–1080，默认 36）。计算时间随之线性增加。较厚的样品需要更多方向：在对 Si 和 GaAs 的测试（200 kV，进动角 17.5 mrad）中，从 32 个方向增加到 64 个方向时，强度的变化在 20 nm 时小于 0.05 %，在 100 nm 时为 7–8 %（相对 L2 差） | 36–72 |

---

## 强度计算与布洛赫波设置

用布洛赫波法计算每个入射方向的衍射强度，再对每个反射在所有方向上的强度取平均，得到 PED 花样。

![布洛赫波参数](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| 参数 | 说明 | 推荐值 |
|-----------|-------------|-------------|
| **衍射波数目** | 指定每个入射方向要计入的衍射束数（8–1000，默认 240）。在截断处若有并列反射，实际束数可能更多。本征值计算量按 $O(N^3)$ 增长 | 从默认值开始，逐步增加束数以检查收敛性 |
| **厚度** | 动力学计算中所用的样品厚度（nm；0.01–10000，默认 50） | — |

关于动力学计算的细节，请参见[动力学计算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)。

---

## 衍射斑外观

![外观](../../assets/cap-zh-Hans-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各项与 [SAED 的斑点外观](1-saed-simulation.md#斑点外观)中 **动力学理论** 的情形相同，强度为所有入射方向的平均值。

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
