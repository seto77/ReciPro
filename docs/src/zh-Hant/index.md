# ReciPro 手冊

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## 簡介
* ReciPro 是一款採用 MIT 授權條款的免費軟體，提供多種晶體學計算與電子顯微鏡模擬功能。
* 自 2020 年 3 月在 GitHub 發布以來，ReciPro 累計下載量已超過 37,000 次，並為眾多晶體學家與電子顯微鏡研究者所使用。

## 依目標查找

| 目標 | 從這裡開始 | 主要後續步驟 |
|------|------------|-----------------|
| 載入晶體並設定其取向 | [主視窗](0-main-window.md) | [旋轉幾何](4-rotation-geometry.md)、[附錄 A1. 座標系](appendix/a1-coordinate-system/1-orientation.md) |
| 以 3D 方式檢視晶體結構 | [結構檢視器](5-structure-viewer.md) | [對稱性資訊](2-symmetry-information.md) |
| 計算 SAED / XRD / PED / CBED 圖樣 | [繞射模擬器](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md)、[X 射線繞射](7-diffraction-simulator/5-x-ray-neutron-diffraction.md)、[PED](7-diffraction-simulator/2-ped-simulation.md)、[CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| 計算 HRTEM / STEM 影像 | [HRTEM/STEM 模擬器](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md)、[STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| 模擬 EBSD 圖樣 | [EBSD 模擬](12-ebsd-simulation.md) | [電子軌跡](8-electron-trajectory.md)、[附錄 A3. EBSD 計算](appendix/a3-bloch-wave/ebsd.md) |
| 標定實驗繞射斑點 | [Spot ID v1](10-spot-id.md)、[Spot ID v2](11-spot-id-v2.md) | [繞射模擬器](7-diffraction-simulator/index.md) |
| 理解動力學繞射方程式 | [附錄 A3. 布洛赫波法](appendix/a3-bloch-wave/index.md) | [動力學計算](appendix/a3-bloch-wave/calculation.md)、[CBED](appendix/a3-bloch-wave/cbed.md)、[STEM](appendix/a3-bloch-wave/stem.md)、[EBSD](appendix/a3-bloch-wave/ebsd.md) |
| 理解空間群符號與群–子群關係 | [2. 對稱性資訊](2-symmetry-information.md) | [附錄 A4. 對稱性與空間群](appendix/a4-symmetry-space-groups/index.md)、[空間群符號與對稱性示意圖](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)、[群與子群的關係](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## 功能
* **完整的圖形使用者介面** : 以選單和控制項操作 ReciPro，也可拖放檔案載入晶體。
* **晶體清單** : 同時管理多個晶體。
* **空間群資料庫** : 收錄 International Tables Volume A 的 230 個空間群與 530 個 Hall 符號，含對稱元素、Wyckoff 位置與消光規則。可繪製對稱元素與一般位置的示意圖（參見 [2. 對稱性資訊](2-symmetry-information.md)）。
* **原子資訊** : 包含元素 H (1) – Cf (98) 的散射因子（X 射線、電子、中子）、特徵 X 射線能量、同位素比等。
* **靈活的晶體旋轉** : 可透過晶帶軸/晶面指數或滑鼠拖動來設定取向，所有模擬視窗都會隨之更新。六方晶系及採用六方軸的三方晶系支援米勒-布拉維（4 指數 *hkil*）記法。
* **繞射模擬** : 運動學與動力學（布洛赫波法）電子繞射、X 射線繞射（包括進動相機與背反射勞厄相機）、進動電子繞射 (PED) 以及會聚束電子繞射 (CBED)。圖樣可與 TEM 試樣台的傾斜角連動。
* **HRTEM / STEM 模擬** : 採用部分同調模型的高解析 TEM 影像；含熱漫散射的 STEM 影像。
* **EBSD 模擬** : 以背向散射電子的蒙地卡羅分布對全球面的主圖樣（布洛赫波法）加權，再投影到偵測器上。實驗圖樣可用 Radon 搜尋或字典搜尋標定，並可自動校準偵測器幾何（參見 [12. EBSD 模擬](12-ebsd-simulation.md)）。
* **電子軌跡** : 試樣中電子軌跡的蒙地卡羅模擬（參見 [8. 電子軌跡](8-electron-trajectory.md)）。
* **斑點標定** : 偵測並標定實驗影像中的斑點（[Spot ID v2](11-spot-id-v2.md)），以及依手動輸入的斑點間距離與角度搜尋晶帶軸（[Spot ID v1](10-spot-id.md)）。
* **巨集** : 用於自動化操作的 Python 語法巨集（參見 [20. 巨集](20-macro/index.md)）。
* **淺色 / 深色佈景主題**

## 系統需求

| 項目 | 最低需求 | 建議配置 |
|------|---------|-------------|
| OS | 安裝有 [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) 的 Windows（支援 Windows on ARM64） | Windows 11 |
| GPU | OpenGL 1.3 | 支援 OpenGL 4.3 的獨立 GPU |
| 記憶體 | - | 16 GB 或更多 |
| CPU | - | 8 核以上（用於動力學計算） |

**Windows on ARM** : 實驗性的原生 ARM64 可攜套件（`ReciPro-v.X_arm64.zip`）可在[發布頁面](https://github.com/seto77/ReciPro/releases/latest)取得。常規的 x64 套件也可透過模擬執行。安裝說明與限制請參見[疑難排解](troubleshooting.md#windows-on-arm)。

**macOS（非官方）** : ReciPro 官方僅支援 Windows，但據回報，**win-x64** 可攜 ZIP 可透過 Wine 封裝器在 macOS（Apple Silicon）上執行。步驟與限制請參見[疑難排解](troubleshooting.md#mac-linux)。

## 如何使用本手冊

此 GitHub Pages 手冊是目前的版本。可使用左側導覽依章節瀏覽，或使用頁首中的搜尋來查找某個功能名稱或 UI 標籤。舊版 PDF 手冊僅供參考。

* **存檔 PDF（英文）：** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **存檔 PDF（日文）：** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## 快速開始
1. 從 [Releases](https://github.com/seto77/ReciPro/releases/latest) 下載並安裝。
2. 從內建清單（66 個晶體）中選擇一個晶體。您也可以匯入 CIF 檔案或使用 [CSManager](https://github.com/seto77/CSManager)。
3. 從右側面板呼叫各項功能：結構檢視器、極網、繞射模擬器、HRTEM/STEM 模擬器等。
4. 透過滑鼠拖動或輸入晶帶軸/晶面指數來旋轉晶體。

## 引用
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## 授權條款
ReciPro 以 [MIT 授權條款](https://github.com/seto77/ReciPro/blob/master/LICENSE.md) 散布。

隨附的內殼游離表（[DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)）以及電子束交互作用視窗中來源 Temari 所用的原子散射因子表（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)）**不**在該授權範圍內：它們是以 CC BY 4.0 發布之資料集的重新封裝形式。完整的姓名標示以及其他隨附元件請見 [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md)。
