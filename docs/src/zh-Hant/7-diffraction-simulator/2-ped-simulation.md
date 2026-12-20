# 進動電子繞射 (PED) 模擬

**PED (Precession Electron Diffraction)** 模擬會計算將入射束在繞光軸的錐面上進動時所得到的電子繞射圖樣。

> 本頁列出當您選擇 **波源 = 電子、光學 = 進動 (電子)、強度計算 = 動力學理論（自動）** 時，右側出現的所有設定。請注意，**在光學中選擇進動 (電子) 會自動將強度計算切換為動力學理論**。關於繪製與儲存等視窗整體操作，請參閱[總覽頁](index.md)。

GUI 條件：**波源 = 電子、光學 = 進動 (電子)、強度計算 = 動力學理論（自動）**

![PED 模式下的繞射模擬器](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator-ped.png)

---

## 總覽

在 PED 中，電子束沿著以光軸為中心的錐面進動，程式對進動錐面上各入射方向的繞射強度取平均。與傳統 SAED 相比，PED 有下列優點。

- 對入射方向取平均有助於減弱動力學效應，但無法完全消除。強度仍隨厚度變化，與運動學強度不同。
- 可更清楚地觀察高階勞厄帶 (HOLZ) 反射。
- 其強度往往比 SAED 強度更適合結構分析

---

## 波源 {#wavelength-setup}

![波源](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

由於 PED 屬於電子繞射，請在 **波源** 中選擇 **電子**。輸入電子能量（keV）或波長（Å 或 nm，可切換，預設 Å）後，程式會依相對論的能量與波長關係算出另一個量。

---

## 光學 {#incident-beam}

![光學](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

在 **光學**（入射束幾何）中選擇 **進動 (電子)**（僅在選擇 **電子** 時可用）。

> **注意** ：選擇 **進動 (電子)** 會**自動將強度計算切換為動力學理論**，並出現布洛赫波法設定面板與進動設定面板。**僅激發誤差** / **運動學 & 激發誤差** 將無法再選取。

---

## 進動設定

![進動參數](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

設定進動錐面的形狀與取樣。

| 參數 | 說明 | 建議值 |
|-----------|-------------|-------------|
| **進動角** | 進動角 = 進動錐面的半頂角 (mrad；0.1–500，預設 50) <!-- 261106Cl 作者の決定 D1 -->。預設值 50 mrad 高於建議範圍，請輸入您實驗的角度 | 10–40 mrad |
| **步進** | 在進動錐面上取樣的平行束方向數目 (2–1080，預設 36)。較大的值可得到較平滑的積分，但會使計算時間線性增加。較厚的樣品需要更多方向：在 200 kV、17.5 mrad 下對 Si 與 GaAs（64 與 128 個波）的測試中，從 32 個方向增加到 64 個方向時，強度組的變化在 20 nm 時小於 0.05 %，在 100 nm 時為 7–8 %（包含直射束的相對 L2 差） | 36–72 |

---

## 強度計算與布洛赫波法設定

選擇 **進動 (電子)** 後，**強度計算** 會自動固定為 **動力學理論**。程式以布洛赫波法（動力學計算）求出各進動方向平行束的繞射強度，再將每個反射在所有進動步驟的強度取平均，得到 PED 圖樣。

![布洛赫波參數](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| 參數 | 說明 | 建議值 |
|-----------|-------------|-------------|
| **繞射波數目** | 指定每個入射方向要納入的繞射束數（8–1000，預設 240）。若在篩選分界處有多束並列，實際束數可能較多。特徵值計算量隨束數以 $O(N^3)$ 成長 | 從預設值開始，增加束數檢查結果是否收斂 |
| **厚度** | 動力學計算中所用的試樣厚度 (nm；0.01–10000，預設 50) | — |

計算成本大致為「步數 × 每個方向的布洛赫波計算」。關於動力學計算的細節，請參閱[動力學計算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)。

---

## 繞射點外觀

![外觀](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

控制每個繞射點的繪製方式。

- **實心球 / 高斯**：在 PED 中，**實心球** 繪製圓盤，面積與各取向的平均繞射強度成正比。**高斯** 繪製 $\sigma = R$ 的二維高斯函數。
- **不透明度**：設定繞射點的不透明度，範圍為 0–100%。選用 **實心球** 時，0% 為全透明，100% 為完全不透明。選用 **高斯** 時，不透明度隨強度而變，只有使用 **Gray** 色階時才能用此設定按比例調整。
- **繞射點半徑 (R)** ：倒晶格點的半徑。使用線性強度刻度時，高斯積分 $=$ 亮度 $\times I_\text{dyn}$，而實心球使用半徑 $R \times I_\text{dyn}^{1/2}$（使面積與動力學強度成正比）。
- **亮度**、**色階**、**對數刻度** ：僅在 **高斯** 模式下顯示。**亮度** 縮放所繪製高斯函數的積分強度；**色階** 可選 **Gray**（繞射點使用下方的繞射點顏色）、**Cold-warm**、**Spectrum** 或 **Fire**；**對數刻度** 以對數刻度顯示強度。
- **繞射點顏色** ：在 **色階** 為 **Gray**（初始設定）時顯示：**一般斑點** / **消光斑點 (螺旋或滑移)** / **消光斑點 (晶格心化)**。
- **按晶體指定顏色** ：以指派給每個晶體的顏色繪製繞射點。

---

## 與 SAED 的比較

| 特徵 | SAED | PED |
|---------|------|-----|
| 束 | 平行、固定 | 進動（錐面掃描） |
| 動力學效應 | 可能很強 | 對各取向取平均可減弱此效應 |
| HOLZ 反射 | 可能不易觀察 | 可能更清楚 |
| 強度可靠度 | 對結構分析可能不足 | 往往比 SAED 更適合結構分析 |
| 計算時間 | 短 | 長 |

---

## 另請參閱

- [繞射模擬器（總覽）](index.md)
- [X 光繞射模擬](5-x-ray-neutron-diffraction.md)
- [SAED 模擬](1-saed-simulation.md)
- [動力學計算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)
