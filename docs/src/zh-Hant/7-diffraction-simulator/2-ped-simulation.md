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
| **步數** | 沿進動錐面等間隔計算的平行束方向數（2–1080）。計算時間與之成正比 | **自動** |
| **自動** | 依進動角與厚度決定 **步數**（預設開啟）。關閉後可自行輸入數值 | 開啟 |
| **比較步數** | 開啟視窗，比較不同步數下計算的強度（[見下文](#compare-steps)） | — |

### 步數的選擇 {#precession-steps}

進動角越大、試樣越厚，強度沿進動錐面的變化越劇烈，需要的方向也越多。**自動** 使用 0.16 × 進動角 (mrad) × 厚度 (nm)，向上取為 36 的倍數，最小 36，最大 1080。旋轉晶體期間（以滑鼠拖曳，或主視窗的自動旋轉），圖樣以 36 步繪製；停止後以自動決定的步數重新繪製。

下表列出強度與步數至少為 **自動** 四倍的計算結果之間的差異，即除 000 以外所有反射的強度差絕對值總和除以總強度（Si 與 GaAs，200 kV，240 個繞射波，偏離 [001] 0.5°）。

| 進動角 | 厚度 | 36 步 | 72 步 | 自動 |
|---|---|---:|---:|---:|
| 17.5 mrad | 20 nm | 0.05–0.13 % | 0.01–0.04 % | 0.01–0.04 % (72) |
| 17.5 mrad | 50 nm | 6.9–11.0 % | 0.30–0.68 % | 0.02–0.05 % (144) |
| 17.5 mrad | 100 nm | 20–26 % | 8.4–11.5 % | 0.04–0.08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2.6–5.7 % | 0.03–0.05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0.04–0.09 % (432) |

此差異僅來自步數。弱反射與高階勞厄帶的反射差異可能更大，請以 **比較步數** 檢查您要使用的反射。

### 進動步數的比較 {#compare-steps}

此視窗以 **最大步數** 計算一次，列出每個反射使用 1/4、1/2 與全部步數時的強度，以及與最大步數的差異（ΔI，%）。**整體差異** 即上面定義的量。即使 1/2 時的差異很小，也請再增大一次 **最大步數**，確認所用反射的強度不再變化。晶體、方位、進動角、厚度與繞射波數取自繞射模擬器，繞射模擬器中的圖樣不會改變。表格可儲存為 CSV 或複製到剪貼簿。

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
