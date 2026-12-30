# 進動電子繞射 (PED) 模擬

**PED (Precession Electron Diffraction)** 模擬會計算將入射束在繞光軸的錐面上進動時所得到的電子繞射圖樣。

> 關於繪製與儲存等所有模式共通的操作，請參閱[總覽頁](index.md)。

GUI 條件：**波源 = 電子、光學 = 進動 (電子)、強度計算 = 動力學理論（自動）**

![PED 模式下的繞射模擬器](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator-ped.png)

---

## 總覽

在 PED 中，電子束沿著以光軸為中心的錐面進動，程式對進動錐面上各入射方向的繞射強度取平均。取平均有助於減弱動力學效應，但無法完全消除：強度仍隨厚度變化，與運動學強度不同。

---

## 波源 {#wavelength-setup}

![波源](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

在 **波源** 中選擇 **電子**，並輸入能量或波長（與 [SAED](1-saed-simulation.md#wave-length) 相同）。

---

## 光學 {#incident-beam}

![光學](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

在 **光學**（入射束幾何）中選擇 **進動 (電子)**。此時 **強度計算** 會固定為 **動力學理論**，並出現布洛赫波法設定面板與進動設定面板。

---

## 進動設定

![進動參數](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| 參數 | 說明 | 建議值 |
|-----------|-------------|-------------|
| **進動角** | 進動錐面的半頂角 (mrad；0.1–500，預設 50)。預設值 50 mrad 高於建議範圍，請輸入您實驗的角度 | 10–40 mrad |
| **步進** | 在進動錐面上取樣的平行束方向數目 (2–1080，預設 36)。計算時間隨此值線性增加。較厚的樣品需要更多方向：在對 Si 與 GaAs（200 kV，進動角 17.5 mrad）的測試中，從 32 個方向增加到 64 個方向時，強度的變化在 20 nm 時小於 0.05 %，在 100 nm 時為 7–8 %（相對 L2 差） | 36–72 |

---

## 強度計算與布洛赫波法設定

程式以布洛赫波法求出各入射方向的繞射強度，再將每個反射在所有方向的強度取平均，得到 PED 圖樣。

![布洛赫波參數](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| 參數 | 說明 | 建議值 |
|-----------|-------------|-------------|
| **繞射波數目** | 指定每個入射方向要納入的繞射束數（8–1000，預設 240）。若在篩選分界處有多束並列，實際束數可能較多。特徵值計算量隨束數以 $O(N^3)$ 成長 | 從預設值開始，增加束數檢查結果是否收斂 |
| **厚度** | 動力學計算中所用的試樣厚度 (nm；0.01–10000，預設 50) | — |

關於動力學計算的細節，請參閱[動力學計算（布洛赫波法）](../appendix/a3-bloch-wave/calculation.md)。

---

## 繞射點外觀

![外觀](../../assets/cap-zh-Hant-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

各項目與 [SAED 的外觀](1-saed-simulation.md#外觀)中 **動力學理論** 的情況相同，但強度為所有入射方向的平均值。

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
