# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/zh-Hant/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | **繁體中文** | [한국어](README.ko.md) | [Português](README.pt.md)

**適用於晶體學與電子顯微學的免費開源 Windows 軟體。**

選擇一種晶體並用滑鼠旋轉，三維結構、極網和繞射圖樣會即時連動。對於同一晶體，ReciPro 可依動力學理論（布洛赫波法）模擬 SAED、CBED、HRTEM、STEM、STEM-EDX 和 EBSD，也可以標定您拍攝的 SAED 和 EBSD 圖樣。

### [⬇ 下載](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 手冊](https://seto77.github.io/ReciPro/zh-Hant/) &nbsp;·&nbsp; [🆕 版本說明](https://seto77.github.io/ReciPro/zh-Hant/release-notes/) &nbsp;·&nbsp; [📝 引用](#引用)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="三維結構">](https://seto77.github.io/ReciPro/zh-Hant/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + 菊池帶">](https://seto77.github.io/ReciPro/zh-Hant/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/zh-Hant/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **三維結構**<br>尖晶石 | **SAED + 菊池帶**<br>尖晶石 [111] | **CBED**<br>矽 [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX 元素分布圖">](https://seto77.github.io/ReciPro/zh-Hant/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/zh-Hant/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="空間群圖">](https://seto77.github.io/ReciPro/zh-Hant/2-symmetry-information/) |
| **STEM-EDX 元素分布圖**<br>Al-K，尖晶石 [110] | **EBSD**<br>尖晶石，20 kV | **空間群圖**<br>*P*4₂/*mnm* |

## 2026 年新功能

* **透過 AI 助理使用 ReciPro**（預覽版）。將 ReciPro 註冊到 Claude、ChatGPT (Codex) 或 Google Antigravity，然後用日常語言提出要求：*「計算石英沿 [0001] 方向、200 kV、厚度 10 至 200 nm 的動力學 SAED 圖樣。」* 計算在您的電腦上進行。[設定方法](https://seto77.github.io/ReciPro/zh-Hant/20-macro/4-ai-mcp/)
* **標定您自己的 EBSD 圖樣。** 讀入實驗圖樣，搜尋取向，自動校準偵測器幾何，並與動力學模擬結果比較。[EBSD](https://seto77.github.io/ReciPro/zh-Hant/12-ebsd-simulation/)
* **STEM-EDX 元素分布圖**，支援 K、L、M 殼層，與 STEM 影像同時計算。沿低指數晶帶軸，新的 STEM 計算方法（*共用矩陣*）不需要在入射方向之間內插。[STEM](https://seto77.github.io/ReciPro/zh-Hant/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI**（預覽版）。計算各原子位置的 X 射線產率隨晶體傾轉的變化，藉此判斷摻雜原子占據哪個位置。[ALCHEMI](https://seto77.github.io/ReciPro/zh-Hant/7-diffraction-simulator/4-alchemi-simulation/)
* **空間群圖與群–子群關係。** 依 *International Tables* Vol. A 的樣式繪製對稱元素，或直接繪製在三維結構上；還可以用 Bärnighausen 樹追溯子群和超群。[對稱性](https://seto77.github.io/ReciPro/zh-Hant/2-symmetry-information/)
* **更容易使用，更便於發表。** 支援 11 種語言、深色模式和 Windows on Arm 原生安裝套件；圖形可輸出為 SVG 和 PDF，三維模型可輸出為 3MF、STL 和 GLB。

所有更新內容請參閱[版本說明](https://seto77.github.io/ReciPro/zh-Hant/release-notes/)。

## ReciPro 能做什麼

| 目的 | ReciPro 提供的功能 |
|---|---|
| **尋找晶體** | 內建 21,000 多個結構 (AMCSD)，可離線搜尋；另有約 535,000 個結構 (COD) 可選擇下載；支援匯入 CIF 和 AMC。[晶體資料庫](https://seto77.github.io/ReciPro/zh-Hant/1-crystal-database/) |
| **檢視結構** | 以三維方式顯示原子、化學鍵、多面體、晶面、晶體外形和對稱元素；可錄製旋轉影片。[結構檢視器](https://seto77.github.io/ReciPro/zh-Hant/5-structure-viewer/) |
| **研究對稱性** | 全部 230 個空間群的 530 種設定：Wyckoff 位置、消光規律、設定之間的轉換、子群與超群。[對稱性](https://seto77.github.io/ReciPro/zh-Hant/2-symmetry-information/) |
| **繪製方向和晶面** | 附大圓的吳氏網和施密特網，可輸出為向量圖。[極網](https://seto77.github.io/ReciPro/zh-Hant/6-stereonet/) |
| **模擬繞射** | 電子：SAED、進動電子繞射 (PED)、CBED、LACBED、菊池帶。X 射線和中子：單晶圖樣和德拜環；X 射線旋進照相和背向反射勞厄法。[繞射模擬器](https://seto77.github.io/ReciPro/zh-Hant/7-diffraction-simulator/) |
| **模擬 TEM 和 STEM 影像** | 線性或非線性 (TCC) 成像的 HRTEM；BF、ABF、LAADF、HAADF 等 STEM；STEM-EDX；厚度系列和離焦系列。[HRTEM](https://seto77.github.io/ReciPro/zh-Hant/9-hrtem-stem-simulator/1-hrtem-simulation/)、[STEM](https://seto77.github.io/ReciPro/zh-Hant/9-hrtem-stem-simulator/2-stem-simulation/) |
| **模擬 SEM 訊號** | 以蒙地卡羅法得到的背向散射電子分布加權的 EBSD 圖樣；電子軌跡。[EBSD](https://seto77.github.io/ReciPro/zh-Hant/12-ebsd-simulation/)、[電子軌跡](https://seto77.github.io/ReciPro/zh-Hant/8-electron-trajectory/) |
| **標定實驗圖樣** | 自動偵測並擬合 SAED 影像（TIFF、DM3/DM4 等）中的繞射斑點；以 Radon 法或字典法標定 EBSD 圖樣。[Spot ID](https://seto77.github.io/ReciPro/zh-Hant/11-spot-id-v2/)、[EBSD](https://seto77.github.io/ReciPro/zh-Hant/12-ebsd-simulation/) |
| **規劃傾轉** | 計算使晶帶軸與電子束平行所需的測角儀或雙傾試樣座角度。[旋轉幾何](https://seto77.github.io/ReciPro/zh-Hant/4-rotation-geometry/) |
| **查閱散射資料** | X 射線、電子和中子的散射因子、吸收、螢光和阻止本領。[電子束交互作用](https://seto77.github.io/ReciPro/zh-Hant/3-beam-interaction/) |
| **自動化** | 採用 Python 語法的巨集，可從編輯器、命令列或其他程式執行。[巨集](https://seto77.github.io/ReciPro/zh-Hant/20-macro/) |

初次使用 ReciPro？請從[手冊](https://seto77.github.io/ReciPro/zh-Hant/)開始。模擬所用的公式見[布洛赫波法附錄](https://seto77.github.io/ReciPro/zh-Hant/appendix/a3-bloch-wave/)。ReciPro 採用右手[座標系](https://seto77.github.io/ReciPro/zh-Hant/appendix/a1-coordinate-system/1-orientation/)，與 Thermo Fisher Scientific 的 EBSD 軟體相容。

## 安裝

| 安裝套件 | 適用對象 | 執行需求 |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | 大多數使用者 | Windows 和 [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest)（可攜式） | 無法安裝軟體的電腦：解壓縮後即可執行 | 僅需 Windows |
| [**arm64**：MSI 和 ZIP](https://github.com/seto77/ReciPro/releases/latest)（實驗性） | Windows on Arm | MSI：.NET Desktop Runtime 11.0 (Arm64)；ZIP：僅需 Windows |

* **Windows 顯示警告？** 對於下載人數還不多的軟體，SmartScreen 或 Smart App Control 可能會發出警告。請只從[官方發布頁面](https://github.com/seto77/ReciPro/releases/latest)下載 ReciPro。x64 版帶有數位簽章，驗證方法見[程式碼簽章政策](../../CODE_SIGNING.md)。
* **macOS** 不在正式支援範圍內，但有使用者回報 x64 可攜式 ZIP 可透過 Wine 在 Apple Silicon 上執行。請參閱 Ryo Fukushima (JAMSTEC) 的[指南](https://github.com/Ryo-fkushima/ReciPro_macOS_memo)和[疑難排解](https://seto77.github.io/ReciPro/zh-Hant/troubleshooting/)。

## 程式碼簽章政策

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Windows 平台的免費程式碼簽章由 [SignPath.io](https://about.signpath.io/) 提供，憑證由 [SignPath Foundation](https://signpath.org/) 核發。

自 v.4.942 起，發佈成品（*ReciPro-setup.msi* 安裝程式與可攜式 *ReciPro.exe*）會在自動化發佈流程中以 Windows Authenticode 簽章，且每次簽章請求都由維護者於發佈前審核並手動核准。完整政策（包含簽章範圍、如何驗證安裝程式，以及如何回報可疑成品）請參閱 [CODE_SIGNING.md](../../CODE_SIGNING.md)。

## 引用

如果您在研究中使用 ReciPro，請引用：

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

如果您使用 STEM-EDX 或 ALCHEMI 的結果，請同時引用游離資料集 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468))。側邊欄的 **Cite this repository** 提供該論文的 BibTeX 和 APA 格式。

ReciPro 自 2002 年開始開發，2020 年起在 GitHub 上公開。軟體下載次數已超過 37,000 次，論文被引用超過 200 次（Dimensions，2026 年 12 月）。

## 隱私

ReciPro 在您的電腦上執行，不含遙測功能，也不會上傳您的任何資料。只有在您檢查更新或讀入 COD 資料庫時才會連線到網際網路；如果本機沒有該資料庫或資料庫已有更新，則會下載。

AI 整合在您註冊之前不會啟用。使用時，您的聊天內容和 ReciPro 傳回的結果通常會傳送給 AI 助理的供應商。對於您自己的 CIF 檔案，ReciPro 預設不傳回原子座標，也不傳回由其計算出的圖像和強度。[詳細說明](https://seto77.github.io/ReciPro/zh-Hant/20-macro/4-ai-mcp/#own-crystals)

## 作者、授權與資料來源

* 由 [Yusuke Seto](https://yseto.net/en/home-e) 和 [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en) 開發。歡迎在 [Issues](https://github.com/seto77/ReciPro/issues) 中提問和回報錯誤。
* ReciPro 以 [MIT 授權](../../LICENSE.md)發布。
* 游離資料表和其中一套原子散射因子來自 [Temari](https://github.com/seto77/Temari)，另以 CC BY 4.0 授權發布 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415))。ReciPro 收錄的是經過修改（重新封裝和重新量化）的複本。請參閱[第三方聲明](../../THIRD-PARTY-NOTICES.md)。
* 晶體資料：AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) 和 COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900))。
