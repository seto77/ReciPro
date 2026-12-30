# X 光／中子繞射模擬

**X 光／中子繞射模擬**會計算單晶 X 光與中子繞射圖樣。它是[繞射模擬器](index.md)的主要模式之一。

> 繪圖與儲存等各模式共通的操作，請參閱[總覽頁面](index.md)。

GUI 條件：波源 = X射線 / 中子 · 光學 = 平行束 / 進動 (X射線, ZOLZ) / 背反射勞厄 (X射線) · 強度計算 = 僅激發誤差 / 運動學 & 激發誤差

![X 光／中子模式下的繞射模擬器](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator-xray.png)

---

## 總覽

繞射常用的 X 光，其波長大於一般穿透式電子顯微鏡中電子的波長。因此厄瓦爾德球的曲率較大，同時滿足繞射條件的倒晶格點通常較少。多重散射較弱時，可用運動學理論近似計算強度。ReciPro 的動力學繞射計算僅適用於電子。

---

## 波源 {#wave-length}

![波源](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

在 **波源** 中選擇 **X射線**。X 光可以兩種方式指定：特性 X 光與同步輻射。

### 特性 X 光

選擇一個**元素**與一種**躍遷**即可確定特性 X 光的波長。躍遷以西格班記法（Siegbahn notation）指定（Kα₁ / Kα₂ / Kβ 等）。代表性元素的 Kα₁ 波長：

| 元素 | 譜線 | 波長 (Å) | 能量 (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### 同步輻射

將 **Element** 設為 **0: Custom**，並直接輸入能量 (keV) 或波長 (Å)。可使用任意波長。

---

## 光學 {#incident-beam-mode}

![光學](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

對於 X 光，有三種模式可用。

### 平行束 {#parallel}

平面波入射到晶體上。

### 進動 (X射線, ZOLZ) — 進動相機 {#precession-x-ray--precession-camera}

模擬 X 光進動照片。這種照片只記錄倒易點陣的零階勞厄帶（ZOLZ）層面。德拜環會繪製為半徑 $2L_2\sin\theta$（$L_2$ = 相機長度 2）的圓，與 2θ 刻度圓相同。

### 背反射勞厄 (X射線) — 背向反射勞厄 {#back-laue-back-reflection-laue}

以白色（多色）X 光模擬背反射勞厄圖樣。**波源** 控制項的能量 / 波長方塊與元素選擇器會隱藏，改為顯示 **Flat white**。斑點會投影到位於光源側、相機長度處且**垂直於光束**的平面偵測器上。[偵測器幾何](index.md#detector-geometry)的偵測器傾斜 **Tau / Phi** 不會使用。

- 白色光譜在 **50 keV** 截斷：反射收集至 $d = \lambda(50\ \text{keV})/2$，且不施加光譜加權。
- 位於通過原點之同一直線上的高次諧波 $n\mathbf{g}$ 會落在同一斑點；其 $\lvert F\rvert^2$ 會加總，並以最強的斑點正規化。
- **異常色散 (f', f'')** 會停用（能量並非單一值），且在此模式下 **繞射點半徑** 沒有單位。
- 2θ（滑鼠位置、繞射點標籤與 2θ 刻度）為散射角：中央的光束孔處為 180°，向外遞減。
- 有多個晶體時（或開啟 **按晶體指定顏色** 時），各晶體的斑點採用該晶體的顏色。

---

## 強度計算

![Intensity](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

以下說明適用於平行束與進動 X 光繞射。在 **背反射勞厄 (X射線)** 模式下，兩種設定都採用結構因子的絕對值平方，並將彼此重疊的各級諧波反射強度相加。

### 僅激發誤差

繞射點的大小或亮度取決於倒晶格點的位置。平行束採用到厄瓦爾德球的徑向距離，進動繞射則採用到零階勞厄帶平面的距離。截止條件與僅在此模式下出現的選項（禁制反射等）與 [SAED](1-saed-simulation.md#僅激發誤差) 相同。

### 運動學 & 激發誤差

除了激發誤差，強度計算還會納入結構因子的絕對值平方 $\lvert F_{hkl} \rvert^2$。不包含勞侖茲因子和偏振因子。

- **異常色散 (f', f'')**（僅限 X 光，預設開啟）：將目前 X 光能量下的異常色散修正項 f′ 和 f″ 加入原子散射因子，計算德拜環時也會用到。在非中心對稱晶體中，這可能使弗里德定律失效，導致 $hkl$ 和 $\bar h\bar k\bar l$（Bijvoet 對）的強度不同。詳見[結構因子](../appendix/a2-beam-interaction/structure-factor.md)。

---

## 斑點外觀

![Appearance](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各項目與 [SAED 的外觀](1-saed-simulation.md#外觀)相同。

---

## 德拜環（多晶）

在工具列上啟用 **德拜環**，即可顯示多晶試樣的德拜環。設定位於[繪圖疊加層索引標籤](index.md#drawing-overlay-tabs)的 德拜環 索引標籤中。

---

## 中子繞射

在 **波源** 中選擇 **中子** 會計算中子繞射圖樣。
輸入能量 (meV) 或波長 (Å 或 nm，可切換；預設 Å)。**光學** 只能為 **平行束**，強度計算為 **僅激發誤差** 或 **運動學 & 激發誤差**。運動學強度使用中子散射長度，而非原子散射因子。

---

## X 光繞射與電子繞射的差異

| 特徵 | X 光繞射 | 電子繞射 |
|---------|-------------------|----------------------|
| 波長 | 長（0.5–2.5 Å） | 短（0.02–0.04 Å） |
| 厄瓦爾德球曲率 | 大 | 小（近乎平坦） |
| 同時出現的反射 | 少 | 多 |
| 散射因子 | 原子散射因子 $f(s)$ | 電子散射因子 $f_e(s)$ |
| 動力學效應 | 通常小 | 大 |
| 消光規則 | 運動學計算遵守消光規則。實驗中多重繞射可能產生禁制反射 | 可能因多重散射而出現禁制反射 |

---

## 共通操作

偵測器幾何在下方的視窗中設定（參閱[偵測器幾何](index.md#detector-geometry)）。

![偵測器幾何設定](../../assets/cap-zh-Hant-auto/FormDiffractionSimulatorGeometry.png)

---

## 另請參閱

- [繞射模擬器（總覽）](index.md)
- [SAED 模擬](1-saed-simulation.md)
- [進動電子繞射 (PED) 模擬](2-ped-simulation.md)
- [會聚束電子繞射 (CBED) 模擬](3-cbed-simulation.md)
- [座標系 — 晶體取向](../appendix/a1-coordinate-system/1-orientation.md)
