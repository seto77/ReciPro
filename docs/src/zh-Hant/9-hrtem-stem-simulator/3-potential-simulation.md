# 位能模擬

**位能模擬**會計算並顯示投影晶體位能的二維分布。

![Potential mode of the simulator](../../assets/cap-zh-Hant-auto/FormImageSimulator-potential.png)

> 左側的控制項（結果顯示與亮度調整）請參閱[總覽頁面](index.md#display-settings)。

---

## 總覽

由於此模式既不包含透鏡像差與偵測器的影響，也不包含與厚度相關的動力學效應，因此非常適合用來檢視晶體結構本身。

> 在位能模式下，試樣厚度、強度正規化以及 **單張/序列模式** 面板不會顯示。

---

## TEM 條件

![TEM 條件](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **加速電壓** — 加速電壓 (kV)。它決定電子波長，並用於計算位能的傅立葉係數 $U_g$。

> **Defocus、Cs、Cc、β、ΔV 與 CTF 在位能模式下為非作用狀態**，並顯示為灰色。

---

## 位能選項

![位能選項](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

選擇要顯示哪一種位能以及如何顯示。

### 目標位能

| 類型 | 說明 |
|------|-------------|
| **$U_g$ — 彈性散射位能** | 負責彈性散射的（靜電）晶體位能。代表散射強度 |
| **$U'_g$ — 吸收位能** | 由熱漫散射（TDS）產生的虛部（吸收）位能。代表彈性通道的損失 |

$U_g$ 與 $U'_g$ 可同時顯示（每勾選一個就會增加一個顯示窗格）。

### 顯示方法

| 模式 | 選項 |
|------|---------|
| **振幅與相位** | **兩者** / **僅振幅** / **僅相位**（相位以色環呈現，下方並顯示相位刻度） |
| **實部與虛部** | **兩者** / **僅實部** / **僅虛部** |

---

## 影像屬性

![影像屬性](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **尺寸 (寬×高)** — 產生影像的像素尺寸（預設 512×512）。
- **解析度** — 取樣解析度（pm/px）。

---

## 繞射波

![繞射波](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- 用於位能傅立葉合成的繞射束數（預設 80）。增加束數可納入更高的空間頻率，呈現更細緻的位能分布。

---

## 影像調整（左側）

亮度（Min / Max）、色階及晶胞點陣疊加是在左側的 **調整** 與 **顯示** 中設定（請參閱[總覽頁面](index.md#display-settings)）。

---

## 另請參閱

- [HRTEM/STEM 模擬器（總覽）](index.md)
- [HRTEM 模擬](1-hrtem-simulation.md)
- [STEM 模擬](2-stem-simulation.md)
