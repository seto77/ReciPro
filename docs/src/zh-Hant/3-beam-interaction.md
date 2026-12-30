# 射束交互作用

**電子束交互作用** 視窗計算所選晶體如何與入射的 **X 射線、電子或中子** 束相互作用：允許的反射及其結構因子、射束的衰減與傳輸、各元素的原子散射因子，以及 (對 X 射線而言) 特徵螢光譜線。

![Beam Interaction](../assets/cap-zh-Hant-auto/FormBeamInteraction.png)

在視窗頂端選取入射束，並在 **繞射**、**衰減 & 輸運**、**散射因子** 與 **螢光** 索引標籤上讀取結果。使用下方各圖中的 **X-ray / Electron / Neutron** 索引標籤，可查看各射束下的視窗。

!!! tip "固體物理背景 (附錄 A2)"
    各索引標籤中各量的意義與計算方法，在 **[附錄 A2. 電子束交互作用 (固態物理背景)](appendix/a2-beam-interaction/index.md)** 中說明。

!!! note "X 射線資料與隨附的 xraylib 函式庫"
    異常色散 $f'/f''$、吸收邊跳躍、螢光產率、$F(q)+S(q)$ 以及質量衰減的光電 / Rayleigh / Compton 分解，都是以隨附的 **[xraylib](https://github.com/tschoonj/xraylib)** 函式庫評估的。若 xraylib 無法使用，ReciPro 會使用其內部資料表 (僅光電吸收衰減、僅特徵譜線能量)。無法取得的值會顯示 **N/A** 或留白，每個表格的 **來源** 列說明使用了哪一組資料。

---

## 鍵盤與滑鼠快捷鍵

此視窗沒有特殊的組合鍵。按 <kbd>F1</kbd> 可開啟本頁。

→ 請參閱 **[21. 鍵盤與滑鼠快捷鍵](21-shortcuts.md)** 以一覽各視窗。

---

## 射束與波長

![Wave Length Control](../assets/cap-zh-Hant-auto/FormBeamInteraction.waveLengthControl.png)

- **X射線 / 電子 / 中子** : 入射束的類型。
- 對於 **X射線**，選擇 **Element** (陽極材料) 與特徵譜線 (Kα 等) 會設定該譜線的波長。
- **能量**（X 射線與電子用 keV，中子用 meV）與 **波長**（Å 或 nm）會連動，修改其中一項就會更新另一項。
- **Unit (Å / nm)** 會切換用於 d 間距及類似量的長度單位。
- 切換射束時，會還原該射束上次使用的設定。初始設定為 X 射線 Cu Kα、電子 200 keV、中子 25.3 meV（熱中子）。這些值在關閉 ReciPro 後不會保留。

可用的索引標籤及其內容取決於射束：

| 射束 | 繞射 | 衰減 & 輸運 | 散射因子 | 螢光 |
|------|------|------|------|------|
| **X射線** | 含異常色散的結構因子 | µ/ρ、µ、透射率 + 吸收邊 (對能量) | $f(s)$（Waasmaier–Kirfel 或 Temari）或 $F(q)+S(q)$ | 特徵譜線 + EDX 棒狀圖 |
| **電子** | 電子結構因子 | σ、MFP、\|dE/ds\|、IMFP、射程 (對能量) | Peng / Kirkland / 8-Gaussians / Temari | —(隱藏) |
| **中子** | 核結構因子 | 散射長度與截面 (無能量曲線) | 散射長度 (無 *s* 相依性) | —(隱藏) |

---

## 繞射 索引標籤 {#reflections-tab}

列出晶體的反射，以及各反射的**結構因子**和繞射強度。X 射線的結構因子包含目前能量下的**異常色散**項 $f'/f''$。即使沒有異常色散，原子位置所造成的相位差也可能使虛部（`F_inv`）不為零。

=== "X-ray"
    ![繞射 — X-ray](../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![繞射 — electron](../assets/cap-zh-Hant-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![繞射 — neutron](../assets/cap-zh-Hant-auto/FormBeamInteraction-neutron-reflections.png)

**選項**

- **粉末繞射強度（Bragg-Brentano 光路）** : 將相對強度計算為粉末繞射 (Bragg–Brentano) 強度 $I \propto m\,\lvert F\rvert^2 / V^2 \times L$，其中 $m$ 為多重度、$V$ 為晶胞體積；對 X 射線 $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (Lorentz–偏振因子)，對電子與中子則 $L = 1/(\sin 2\theta\,\sin\theta)$ (僅 Lorentz 因子)。射束無法到達的反射（d < λ/2，2θ 顯示為 ∞）強度為 0。開啟它也會開啟並鎖定接下來的兩個選項。關閉時，顯示 $\lvert F\rvert^2$。
- **隱藏等效晶面** (預設開啟) : 將晶體學上等價的晶面合併為單一項目。**多重度** 欄只在此選項開啟時顯示。
- **隱藏禁制晶面** (預設開啟) : 排除依消光規則系統性消光的晶面。
- **晶面間距下限 >** (預設 1 Å) : 排除 d 間距較小的反射 (長度單位依 **Unit** 選擇)。可接受的最小值為目前晶胞的 (a + b + c)/20。

| 欄 | 意義 |
|------|------|
| **h, k, l** | 米勒指數 |
| **多重度** | 多重度 (對稱等價晶面的數量) |
| **d (Å)** | 晶面間距 |
| **q (2π/d)** | 散射向量的大小 |
| **2θ (°)** | 所選波長的繞射角 |
| **F_real** | 結構因子的實部 |
| **F_inv** | 結構因子的虛部 |
| **\|F\|** | 結構因子振幅 ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | 結構因子強度 ($\lvert F\rvert^2$) |
| **Rel. Int. (%)** | 相對強度，最強的反射設為 100 |
| **條件** | 此反射未滿足的反射條件（僅在未勾選 *隱藏禁制晶面* 時顯示） |
| **i** | 冗餘的米勒-布拉維指數 $i=-(h+k)$ (僅在主視窗的 **選項 ▸ 使用米勒-布拉維 (hkil) 指數** 開啟、且晶體為六方晶系，或採用六方軸的三方晶系時顯示) |

**繞射峰圖。**在表格下方，相同的反射被繪製為棒狀圖，其中最強的峰以其 *hkl* 標示。

- 水平軸可選 **2θ** (以度為單位的散射角)、**d** (晶面間距) 或 **Q** ($= 4\pi\sin\theta/\lambda$，散射向量的大小)。
- **Log I** 在線性與對數之間切換強度軸；對數刻度可顯現弱峰。
- **範圍** 方塊設定所繪製的水平範圍與強度範圍。

---

## 衰減 & 輸運 索引標籤

射束穿透材料的深度，以及它如何損失能量。定義與公式請參閱[附錄 A2. 衰減與傳輸](appendix/a2-beam-interaction/attenuation-transport.md)。

=== "X-ray"
    ![衰減 & 輸運 — X-ray](../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![衰減 & 輸運 — electron](../assets/cap-zh-Hant-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![衰減 & 輸運 — neutron](../assets/cap-zh-Hant-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

選項按鈕選擇對光子能量 (1–60 keV) 繪製的量。垂直線標示目前能量；若超出此範圍，圖表標題會加以註明，例如 *（目前 0.5 keV 超出範圍）*。

- **µ/ρ** — **質量**衰減係數 (cm²/g)，顯示 **total** 以及其 **photo**、**Rayleigh** 與 **Compton** 分量。
- **µ** — **線性**衰減係數 $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹)。透射強度遵循 $I = I_0\,e^{-\mu t}$。
- **T %** — 對於在 **厚度 t** 方塊 (µm，預設 100 µm) 中設定的試樣厚度 **t**，以百分比表示的**透射率** $T = e^{-\mu t}$；可用此判斷合理的試樣厚度。

左側的純量表列出當前能量下：**µ/ρ (總)**、**µ (線性)**、**衰減長度** ($1/\mu$)、**HVL** (半值層，$\ln 2/\mu$)、厚度 *t* 下的 **透射率**、**µ_en/ρ** (質量能量吸收係數)、複數折射率 ($n = 1-\delta+i\beta$) 的 **δ** 與 **β**、全外反射的 **θc (臨界角)**，以及 **X 射線 SLD (實部)** (散射長度密度)。下方的表格列出各元素的 **K** 與 **L3** 吸收**邊**能量及其 **躍變** 比。

### Electron

選項按鈕選擇對電子束能量繪製的量 (1–50 keV；初始顯示範圍為 0–20 keV)。超出此範圍的能量會在圖表標題中註明，例如 *（目前 200 keV 超出範圍）*。

- **全部（已正規化）** — 疊加彈性散射截面、彈性平均自由程與阻止本領，各自重新縮放至其自身的最大值。
- **σ 彈性 (nm²)** — 彈性散射截面：單個原子使電子發生彈性散射的可能性。
- **彈性 MFP (nm)** — 彈性平均自由程：彈性散射事件之間的平均距離。
- **|dE/ds| (keV/nm)** — 阻止本領的大小：每奈米行程損失的能量。
- **IMFP (nm)** — 非彈性平均自由程：非彈性散射事件之間的平均距離。
- **射程 CSDA (µm)** — 以連續減速近似法計算、至電子能量降到 0.2 keV 為止的路徑長度。

純量表列出目前能量下的上述數值，以及波長 **λ (電子)**、**電漿 E** 與平均激發能 **J (平均激發)**、**平均 Z, A** 和 **射程 (Kanaya-Okayama)**（穿透深度的估計值）。逐元素表格給出各元素的原子分數與彈性截面 σ。彈性截面使用 **NIST Mott** 資料 (50 eV–36 keV)，並在 36 keV 以上退回 **screened Rutherford**。

### Neutron

選擇中子時，此索引標籤只顯示表格。純量表列出平均同調散射長度 **b̄ (同調)**、**同調 SLD**、平均的同調 / 非同調 / 吸收 / 總截面 (**σ̄_coh**、**σ̄_incoh**、**σ̄_abs**、**σ̄_total**)、巨觀總截面 **Σ_total (巨觀)** 與對應的 **衰減長度 (1/Σ)**。吸收截面依目前波長用 1/v 定律估算。若試樣含有 Cd、Sm、Eu 或 Gd，共振吸收可能使此近似失準，程式會在其旁加上星號。逐元素表格列出 **b_coh**、**σ_coh** 與原子分數。

---

## 散射因子 索引標籤 {#scattering-factors-tab}

各組成元素的原子散射因子，以各自的顏色對 $s = \sin\theta/\lambda$ (Å⁻¹) 繪製。拖曳**垂直游標線**，即可在左側的表格中讀取每個元素在該位置的數值。

=== "X-ray"
    ![散射因子 — X-ray](../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![散射因子 — electron](../assets/cap-zh-Hant-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![散射因子 — neutron](../assets/cap-zh-Hant-auto/FormBeamInteraction-neutron-scattering.png)

- **X射線** 提供兩種 **模型** 模式：**f(s)** 為傳統的 X 射線原子散射因子 (以電子單位)；**F(q)+S(q)** 為 Rayleigh **同調**形狀因子 $F(q)$ 連同 Compton **非同調**散射函數 $S(q)$ (來自 xraylib)。**f(s)** 的來源可選 **Waasmaier–Kirfel**（預設；涵蓋 Z = 1–98 的中性原子與部分離子）或 **Temari**。表格還列出 f(s) 的來源（**模型** 欄），以及目前能量下的異常色散項 **f'(E)** 與 **f''(E)**。
- **電子** 提供四種來源：**Peng**、**Kirkland**、**8-Gaussians** 與 **Temari**。表格顯示 $f_e(s)$ (nm) 及產生它的 **模型**。只有 **Peng** 具有離子的參數。各模型的差異請參閱[附錄 A2. 原子散射因子](appendix/a2-beam-interaction/scattering-factor.md)。
- **中子** 散射長度不依賴 $s$，因此不繪製曲線；表格列出各元素的同調散射長度 **b_coh** 及其同調 / 非同調截面。
- **Temari** 是以完全 Dirac 自洽場計算得到的表格（Temari dataset-factors v2.0.0，CC-BY-4.0）。它**僅涵蓋中性原子 Z = 1–86**。
- 所選來源沒有某元素或離子的資料時，不繪製其曲線，並將表格儲存格留空。
- **原子位移 (B)** 使用各原子的等向位移參數，以熱阻尼 $e^{-B s^2}$ 乘以每個因子。

---

## 螢光 索引標籤 {#fluorescence-tab}

試樣的特徵**螢光**發射（僅限 X 射線束）。

![螢光 (X-ray)](../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-fluorescence.png)

**EDX 發射譜線（參考清單，不考慮激發）** 圖將每個元素的特徵譜線 (Kα1、Kα2、Kβ1、Lα1、Lα2、Lβ1) 繪製為位於其光子能量處的棒狀圖，高度與原子分數 × 輻射躍遷分支比 × 螢光產率成正比。激發截面與偵測器效率未建模，因此「最強譜線」不一定是實測光譜中最強的譜線。

下方的表格逐譜線列出元素、譜線名稱、能量 **E keV**、相對強度 **Rel.I**（此譜線在填補其殼層空位的輻射躍遷中所占的比例，%）與螢光產率 **ω**。純量表報告各元素的 K 殼層產率 **ω_K**、**最強譜線（不考慮激發）**，以及數值的 **來源**：全部來自 xraylib 時為 *xraylib (E, I, ω)*，譜線能量取自內部資料表時為 *internal (E only)*。

---

## 複製到剪貼簿

在 **繞射** 索引標籤上按 **複製**。在其他索引標籤上，請在表格上按滑鼠右鍵，選取 **複製表格**。表格會以可貼入試算表的文字形式複製。

---

## 參見

- [晶體資料庫](1-crystal-database.md)
- [繞射模擬器](7-diffraction-simulator/index.md)
- [附錄 A2. 電子束交互作用 (固態物理背景)](appendix/a2-beam-interaction/index.md)
