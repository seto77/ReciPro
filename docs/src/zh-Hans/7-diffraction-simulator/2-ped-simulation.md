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
| **步数** | 沿进动锥等间隔计算的平行束方向数（2–1080）。计算时间与之成正比 | **自动** |
| **自动** | 根据进动角和厚度确定 **步数**（默认开启）。关闭后可自行输入数值 | 开启 |
| **比较步数** | 打开窗口，比较不同步数下计算的强度（[见下文](#compare-steps)） | — |

### 步数的选择 {#precession-steps}

进动角越大、样品越厚，强度沿进动锥的变化越剧烈，需要的方向也越多。**自动** 使用 0.16 × 进动角 (mrad) × 厚度 (nm)，向上取为 36 的倍数，最小 36，最大 1080。旋转晶体期间（用鼠标拖动，或主窗口的自动旋转），花样以 36 步绘制；停止后以自动确定的步数重新绘制。

下表给出强度与步数至少为 **自动** 四倍的计算结果之间的差异，即除 000 以外所有反射的强度差绝对值之和除以总强度（Si 和 GaAs，200 kV，240 个衍射波，偏离 [001] 0.5°）。

| 进动角 | 厚度 | 36 步 | 72 步 | 自动 |
|---|---|---:|---:|---:|
| 17.5 mrad | 20 nm | 0.05–0.13 % | 0.01–0.04 % | 0.01–0.04 % (72) |
| 17.5 mrad | 50 nm | 6.9–11.0 % | 0.30–0.68 % | 0.02–0.05 % (144) |
| 17.5 mrad | 100 nm | 20–26 % | 8.4–11.5 % | 0.04–0.08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2.6–5.7 % | 0.03–0.05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0.04–0.09 % (432) |

该差异仅来自步数。弱反射和高阶劳厄带的反射差异可能更大，请用 **比较步数** 检查您要使用的反射。

### 进动步数的比较 {#compare-steps}

该窗口以 **最大步数** 计算一次，列出每个反射使用 1/4、1/2 和全部步数时的强度，以及与最大步数的差异（ΔI，%）。**总体差异** 即上面定义的量。即使 1/2 时的差异很小，也请再增大一次 **最大步数**，确认所用反射的强度不再变化。晶体、取向、进动角、厚度和衍射波数取自衍射模拟器，衍射模拟器中的花样不会改变。表格可保存为 CSV 或复制到剪贴板。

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
