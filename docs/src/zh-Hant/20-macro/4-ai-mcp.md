---
title: 搭配 AI 助理使用 ReciPro（MCP）
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->


# 搭配 AI 助理使用 ReciPro（MCP）— 預覽版

在 Claude 或 ChatGPT 等 **AI 助理**中註冊 ReciPro 後，只要在對話中提出要求，就能搜尋晶體、計算繞射圖樣和電子顯微鏡影像，無須學習指令或巨集。例如，您可以這樣問。

> 請用 ReciPro 計算石英沿 [0001] 方向的動力學 SAED 圖樣。加速電壓為 200 kV，厚度從 10 到 200 nm，每隔 10 nm 算一次。請顯示厚度為 200 nm 時的圖樣，以及繞射強度隨厚度的變化。

![石英沿 [0001] 方向的 SAED 圖樣，厚度 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![石英的繞射強度隨厚度的變化](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

請先向要使用的 AI 助理[註冊](#register) ReciPro。之後，AI 助理會在背景啟動 ReciPro，您無須讓 ReciPro 一直開著。即使已有 ReciPro 視窗開啟，AI 助理也不會沿用該視窗中的晶體和取向，請在對話中指明晶體和計算條件。

!!! warning "使用尚未發表的資料時請注意"
    計算在您的電腦上執行，但對話內容與 ReciPro 傳回給 AI 助理的資料通常會送到雲端。依預設，ReciPro 不會將您自己的 CIF 檔中的原子座標或據此算出的圖像和強度傳給 AI 助理。不過，AI 助理仍可能直接讀取檔案，或透過您允許執行的巨集取得這些資料。詳見[使用自己的晶體](#own-crystals)。

!!! note "什麼是 MCP？"
    Model Context Protocol (MCP) 是讓 AI 助理使用其他軟體功能的開放標準。ReciPro 的 MCP 功能目前為預覽版，功能與操作方式日後可能調整。

---

## 支援的 AI 助理

以下應用程式須與 ReciPro 安裝在同一台 Windows 電腦上。

| ReciPro 中的名稱 | 應用程式 |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop 和 Claude Code（終端機版與 VS Code 擴充功能）。若兩者都已安裝且均偵測得到，會一併註冊。 |
| **ChatGPT/Codex** | ChatGPT 桌面應用程式和 Codex（終端機版與 IDE 擴充功能）。在 ChatGPT 桌面應用程式中，請選取 **Codex**，再於 **Work in** 下選取 **This computer**。一般對話可能無法呼叫 ReciPro。 |
| **Google Antigravity** | Antigravity 應用程式、IDE 與終端機版。 |

網頁版或手機上的 AI 助理無法以這種方式使用 ReciPro。其他能在您的電腦上啟動 MCP 伺服器的 AI 助理，可採用[手動註冊](#manual)。

---

## 從 ReciPro 註冊 {#register}

1. 在 ReciPro 中開啟 **選項 → AI 整合設定 (MCP)…**。
2. 結束要使用的 AI 助理。
3. 在該 AI 助理旁按 **註冊**。ReciPro 會立即更新設定檔，並在 **變更內容** 欄中顯示修改了哪些檔案和哪些行。ReciPro 會在原資料夾備份現有的設定檔。
4. 重新啟動 AI 助理。

![AI 整合設定視窗](../../assets/mcp/setup-zh-Hant.png){ width="530" }

### 確認註冊成功

請試著問 AI 助理以下問題。若助理詢問是否允許使用工具，請先確認工具屬於 ReciPro，再予以允許。

> 請用 ReciPro 查出石英 (101) 的面間距，並告訴我所用晶體的 AMCSD 編號。

使用標準石英晶體時，面間距應約為 3.34 Å，AMCSD 編號為 0006362。若對話中能看到工具呼叫紀錄，請確認 ReciPro 的 `resolve_crystal` 和 `crystal_geometry` 都已成功執行。即使沒有呼叫 ReciPro，AI 助理也可能知道這兩個數值。

??? info "更新、移除註冊與視窗中的狀態說明"

    - **更新 ReciPro 後**，若 `ReciPro.exe` 的位置不變，就無須重新註冊。若移動了可攜版（ZIP）的資料夾，或將新版解壓縮到其他資料夾，請從要使用的 ReciPro 開啟此視窗，結束 AI 助理，再按 **更新**。然後重新啟動 AI 助理。
    - **移除註冊**時，請先結束 AI 助理，再按 **移除**。計算結果、已匯入的晶體和巨集權限都會保留。
    - **找不到設定**：請先啟動一次 AI 助理，再重新開啟此視窗。
    - **部分已註冊**：Claude Desktop 和 Claude Code 之中，只有一個已註冊 ReciPro。**變更內容** 欄會分別顯示兩者的狀態。
    - **名稱已被使用**：AI 助理的設定中已有其他名為 `recipro` 的註冊項目。請檢查該項目，ReciPro 不會更動它。
    - **多個設定檔**：ReciPro 找到多個 Claude Desktop 設定檔。請開啟 Claude Desktop 實際使用的檔案，[手動註冊 ReciPro](#manual)。
    - **無法安全編輯**：請檢查設定檔的位置、格式和權限。在此狀態下，ReciPro 不會更動設定。

---

## 可以做什麼、怎麼問

| 用途 | 提問範例 |
|------|----------|
| 尋找晶體 | 請找出在常溫常壓下量測的鎂橄欖石結構。這筆資料有位移參數嗎？ |
| | AMCSD 中有多少筆資料含有 CO₃ 基團？ |
| 面間距、夾角與結構因子 | 矽的 (111) 和 (220) 面間距各是多少？兩個晶面法線的夾角是多少？ |
| | 請比較矽的 111、220 和 222 反射的電子繞射結構因子。 |
| 標定實測繞射圖樣的指數 | 矽的電子繞射圖樣中有兩個繞射點，面間距分別為 3.14 Å 和 1.92 Å，以直射點為頂點量得的夾角為 90°。可能的晶帶軸和繞射點指數有哪些？ |
| 傾轉試樣台 | 先計算矽 [001] 的 SAED 圖樣。以此為目前取向，兩個傾角都是 0°。要怎麼調整雙傾試樣台才能讓 [103] 對準束軸？ |
| 粉末繞射峰 | 請列出石英的 X 射線粉末繞射峰（Cu Kα1），2θ 範圍為 20 到 60°。 |
| 繪製極網 | 請以矽的 [001] 為中心繪製極網，標出 {111} 和 {110} 的極點。 |
| 繪製菊池圖 | 請繪製矽在 200 kV 下 [110] 附近的菊池圖，並標出附近的晶帶軸。 |
| 電子繞射圖樣（SAED、CBED） | 請計算矽 [110] 在 200 kV、會聚半角 3 mrad、厚度 100 nm 時的 CBED 圖樣。 |
| STEM 影像 | 請計算矽 [110] 在 200 kV、會聚半角 25 mrad 下的 HAADF 和 BF 影像，厚度從 10 到 40 nm，每隔 10 nm 算一次。 |
| HRTEM 影像 | 請顯示厚度 20 nm 的矽 [110] 在 200 kV 下的 HRTEM 影像，散焦量從 −80 到 −40 nm，每隔 10 nm 算一次。 |
| EBSD 圖樣 | 請計算矽在 20 kV 下的 EBSD 圖樣。試樣表面為 (001)，朝偵測器傾斜 70°，[100] 指向下坡方向。 |
| SEM 中電子的穿透深度 | 15 kV 的電子束垂直入射石英表面時，電子能深入多少？ |
| 在 ReciPro 視窗中接著操作 | 請用剛才計算那張 STEM 影像時的設定，開啟 ReciPro 的 STEM 模擬器。 |

也可以使用[自己的 CIF 檔](#own-crystals)和[自己的巨集](#own-macros)。

### 計算條件

- 最好一開始就說明加速電壓、厚度、會聚半角等重要條件。未指定的條件會採用 ReciPro 的預設值，或由 AI 助理選定。
- ReciPro 會傳回計算條件摘要，以及說明預設值和限制的**備註**。助理查詢晶體時，您也可以核對所用的晶體資料。若對話中沒有這些細節，可以請助理「列出這次計算的設定、晶體資料和備註」。
- 可使用標準晶體（石英和矽）、隨附的晶體結構資料庫 **AMCSD** 中約 22,000 筆資料，以及自己的 CIF 檔。若要指定某一結構，請提供 AMCSD 編號、空間群、溫度或壓力。

??? info "如何選擇晶體資料，以及如何處理位移參數"

    - 同一物相有多筆資料時，ReciPro 會考慮結構來自實測或模型、溫度和壓力與指定值的接近程度，以及是否有位移參數。預設採用常溫常壓，排序時若缺少溫度或壓力，分別以 298 K 和 0 GPa 代入。預設最多傳回 5 筆候選資料。若以名稱指定標準晶體，則優先使用該晶體。
    - 「Quartz」指右旋石英（AMCSD 0006362）。若要左旋石英，請指定「left-handed quartz」。標準晶體「silicon」採用 AMCSD 0012843 的結構，並加入 Flensburg 和 Stewart（1999）在 293 K 下給出的等向性位移參數 B = 0.4691 Å²。直接指定 AMCSD 0012843 時，不會加入此 B 值。
    - 位移參數用於計算熱振動造成的繞射強度衰減及熱漫散射。若位點缺少位移參數，ReciPro 會採用 B = 0（EBSD 採用 0.5 Å²），並在備註中說明。若所有佔有率大於零的位點都沒有正的位移參數，就無法計算偵測器內半角大於或等於會聚半角時的 STEM 影像，例如 HAADF。若內半角較小，ReciPro 會計算不含熱漫散射的靜態晶格影像。

### 計算時間較長時

STEM、CBED 和 EBSD 計算視條件而定，可能需要幾分鐘或更久。一開始收到的 `job_id` 是這次提交的計算識別碼。若尚未看到結果，可請助理「等這次計算完成，再顯示結果和備註」。之後也能用識別碼查詢結果。關閉對話後計算仍會繼續，稍後可以請助理「列出 ReciPro 今天執行的計算」或「取消那次計算」。重新啟動電腦會中斷尚未完成的計算。

### 定量分析 {#quantitative}

- 圖中的灰階和繞射點大小都經過調整，方便辨識。若要比較強度，請使用[結果資料夾](#files)中的數值資料（CSV 檔和 NumPy 陣列）。
- 每次只改變一項設定，確認所關注的強度變化已小到足以滿足分析需求。以 STEM 為例，先固定計算方法，縮小角度步距。接著，若採用「共用矩陣」，就改變彈性散射角上限和 HOLZ 層數，若採用「逐入射方向」，則改變繞射波數目（見 [STEM 的精度與限制](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)）。
- 確認晶體結構和位移參數適用於您的試樣。

??? info "強度的定義"

    | 計算 | 強度 |
    |------|------|
    | SAED（動力學） | 入射波振幅為 1 時，出射面上各繞射波的強度 \|ψ~g~\|²。各厚度的強度不另作正規化。 |
    | SAED（運動學） | 電子繞射結構因子的絕對值平方 \|F~g~\|²，以及相對於整個計算範圍內最強反射的強度。即使只指定部分反射，也採用同一基準。表中列出激發誤差，但強度不依激發誤差或厚度加權。 |
    | CBED | 入射波振幅為 1 時，各入射方向的繞射強度。繞射盤重疊處顯示強度總和，未計算干涉。 |
    | STEM | 入射電子中到達偵測器的估計比例，包括彈性散射和熱漫散射。若「共用矩陣」的彈性散射角上限低於偵測器內角，影像就只包含模型算出的熱漫散射。實際的偵測器訊號仍可能包含彈性散射。 |
    | HRTEM | 以沒有試樣和物鏡光闌時的入射強度為基準的相對強度。 |
    | EBSD | 任意單位。 |

---

## 使用自己的晶體（CIF） {#own-crystals}

請提供電腦上 CIF 檔的完整路徑（在檔案總管中以滑鼠右鍵按一下檔案，再選 **複製為路徑**）。若資料尚未發表，請避免將 CIF 檔附加到對話中。請助理使用 ReciPro 的 `import_input` 工具，並明確要求助理不要自行讀取檔案內容。

> 請用 ReciPro 讀取 C:\Users\me\Desktop\sample.cif，計算沿 [110] 方向、加速電壓 200 kV、厚度 50 nm 的 SAED 圖樣。

依預設，AI 助理會收到化學式、空間群、晶胞參數等資料，**不會收到原子座標、圖像或強度**。若要查看已儲存的圖像，可以問「結果資料夾在哪裡？」，再自行開啟該資料夾。若是 SAED、CBED、STEM 或 HRTEM，也可以請助理「在 ReciPro 中開啟」，將部分或全部設定傳至模擬器，重新計算。

ReciPro 會在您的電腦上保留一份結構資料，下次對話仍可使用。您可以請助理「列出已匯入的晶體」或「刪除這個晶體的副本」。刪除副本後，原始 CIF 檔與結果資料夾仍會保留。這些資料夾可能含有原始檔案路徑，以及為了在 ReciPro 中開啟計算而建立的 `show_*.cif`。刪除副本後，晶體識別碼就會失效。若要用 `show_result` 開啟先前使用該晶體的計算，請從同一個 CIF 檔重新匯入相同的資料區塊。

??? info "可讀取的 CIF 檔"

    - 無法讀取網路上的檔案或超過 8 MiB 的檔案。
    - 若有多個資料區塊同時含有晶胞參數與原子位點，請指定資料區塊編號（`block_index`，1–1000）。從檔案中的第一個區塊開始計數，沒有結構資料的區塊也要計入。
    - 檔案須包含可辨識的空間群符號或完整的對稱操作清單。只列空間群編號並不足夠。
    - 若須依空間群調整晶胞參數，或依位點對稱性將異向性位移參數平均，ReciPro 會說明所做的調整。
    - 計算時所有原子都採用中性原子的散射因子，不採用 Fe³⁺ 等離子的散射因子。

### 調整傳給 AI 助理的內容

若希望直接在對話中看到圖像，或想減少傳回的資料，可建立設定檔。一般情況下無須建立。

| 設定 | AI 助理可收到的自有晶體資料 |
|------|--------------|
| `by_origin`（預設） | 化學式、空間群、晶胞參數、原子位點數、位移參數類型及缺值的位點數、部分計算設定，以及面間距、夾角和粉末繞射峰位置等幾何量。電子軌跡計算還會傳回密度、平均原子序等材料性質和模擬統計資料。不傳回原子座標、結構因子、圖像或強度。 |
| `strict` | 晶體識別碼、匯入時間、原子位點數、有無位移參數、工作識別碼、計算類型、提交時間、狀態、已用時間、錯誤碼和備註。若備註可能透露結構，只會告知有此備註。自己的晶體無法使用面間距、指數標定、粉末繞射、極網和電子軌跡等工具。 |
| `all` | 各工具都能傳回完整結果，視工具而定，可能包括原子座標、結構因子、圖像、強度和原始 CIF 檔路徑。對於 NumPy 陣列和 `manifest.json`，`job_result` 只提供檔案路徑。 |

!!! warning "`all` 也適用於先前的結果"
    同一個 Windows 使用者帳戶下，所有共用 ReciPro MCP 設定的 AI 助理和對話都受此設定影響。這也適用於先前匯入的晶體和過去的計算結果。即使設為 `strict`，仍可取得標準晶體與隨附 AMCSD 資料的計算結果。改回原設定也無法收回已傳出的資料。

??? info "如何建立設定檔"

    用記事本等文字編輯器建立下列檔案。若檔案已存在，請保留其他各行，只修改 `return_policy` 的值。下例將傳回的資料減到最少。若要在對話中顯示圖像，請將 `"strict"` 改成 `"all"`。若要恢復預設值，請使用 `"by_origin"`。請確認檔名結尾沒有多出 `.txt`。設定自下次呼叫 ReciPro 工具起生效。

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    若檔案不存在或內容只有 `{}`，ReciPro 會採用 `by_origin`。若檔案無法讀取、`return_policy` 拼錯或設定值無效，為求安全，ReciPro 會採用 `strict`。

此設定只管控 ReciPro 傳回的內容。能開啟您電腦上檔案的 AI 助理，也能直接讀取 CIF 檔和計算結果。寫在對話中的檔案路徑會原樣傳給 AI 助理，請確認其中沒有您想保密的使用者名稱或試樣名稱。

---

## 結果檔案 {#files}

SAED、CBED、STEM、HRTEM、EBSD 和巨集的結果會儲存在您電腦上的下列位置（可將路徑貼到檔案總管的網址列）。每次計算各有一個以 `job_id` 命名的子資料夾。也可以直接問「結果資料夾在哪裡？」

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

ReciPro 不會將極網、菊池圖或電子軌跡圖存成檔案。使用自己的 CIF 檔且設定為 `by_origin` 時，這些圖也不會顯示在對話中。若要在本機查看，請使用 ReciPro 中對應的模擬器。

??? info "資料夾中的檔案"

    | 檔案 | 內容 |
    |----------|------|
    | `pattern.png` | SAED、CBED 的繞射圖樣。若有多個厚度，則為最後一個厚度的圖樣。 |
    | `thickness_curves.png` | 動力學 SAED 的強度對厚度曲線。指定多個厚度，且除透射束外至少有一束繞射束時才會產生。依整個序列中的最大強度排序，最多顯示 5 組曲線。變化幾乎相同的反射共用一條曲線，圖例會標示反射數（如 ×6）。 |
    | `reflections.csv` | SAED 各反射的指數、面間距（nm）、倒空間位置（nm⁻¹）和強度（動力學計算會列出每個厚度的強度）。 |
    | `bright_field.png` | CBED 各厚度的透射盤（000，明場）。 |
    | `disks.csv`、`disks.npy` | CBED 各繞射盤的平均強度與最大強度表，以及每個像素的強度（NumPy 陣列 [厚度, 繞射盤, 列, 欄]）。以 CSV 中從 0 起算的 `disk_index` 選取繞射盤。盤外像素為 `NaN`。重疊的繞射盤分開儲存。 |
    | `haadf.png`（`bf.png`、`abf.png`、`laadf.png`。自訂偵測器角度，或因會聚半角而改變預設偵測器的明場／暗場分類時，檔名為 `stem.png`） | STEM 各厚度和散焦量的影像，同一張圖內共用灰階範圍。 |
    | `components.png` | STEM 在最後一個厚度、最接近 0 的散焦量下的總強度、彈性散射和熱漫散射 (TDS) 影像。各影像的灰階範圍不同。 |
    | `haadf.npy`（依偵測器命名）、`series.csv` | STEM 影像數值（NumPy 陣列 [厚度, 散焦量, 分量, 列, 欄]，分量依序為總強度、彈性散射和 TDS）及平均值、最小值、最大值等影像統計資料。`rms_contrast` 為總強度的標準差除以平均值。`tds_fraction` 為平均 TDS 強度除以平均總強度。平均總強度為零時，這兩欄都留白。 |
    | `hrtem.png`、`hrtem.npy`、`images.csv` | HRTEM 各子圖使用獨立的灰階範圍。厚度和散焦量都變化時，列對應厚度，欄對應散焦量。其他情況則由左至右、由上至下讀取。NumPy 陣列的維度為 [厚度, 散焦量, 列, 欄]。CSV 列出平均值、最小值、最大值和對比度。對比度定義為 (max − min)/(max + min)，分母小於或等於零時取零。 |
    | `pattern.png`、`pattern_flattened.png`（多個取向時為 `pattern_1.png`、`pattern_1_flattened.png` 等，另有 `overview.png` 和 `overview_flattened.png`。多個取向時預設只傳回總覽圖，可依取向編號索取個別圖樣） | EBSD 計算圖樣與背景校正後的圖樣。 |
    | `patterns.npy`、`zone_axes.csv` | EBSD 背景校正前的強度（NumPy 陣列 [取向, 列, 欄]）與各圖樣中的晶帶軸位置。 |
    | `macro.mcr`、`macro_request.json`、`output.txt`、`stderr.txt`、`macro_error.txt`、`work\` | 實際執行的巨集、引數、`print()` 的輸出、錯誤訊息和巨集儲存的檔案。 |
    | `show_*.cif`、`show_*.mcr` | 在 ReciPro 中開啟結果所用的晶體和巨集。 |
    | `manifest.json` | 計算紀錄，包括 ReciPro 版本、要求的條件與實際使用的條件、強度等物理量的定義，以及各檔案的雜湊值。 |
    | `error.json` | 計算失敗時的錯誤資訊。 |

---

## 疑難排解

| 現象 | 檢查方式 |
|------|----------|
| AI 助理沒有使用 ReciPro | 在提問中寫明「請使用 ReciPro」。若仍無效，請在 [AI 整合設定視窗](#register)確認狀態為 **已註冊**，再結束並重新啟動 AI 助理。 |
| 已註冊 ReciPro，卻無法計算 | 檢查 `ReciPro.exe` 是否移到別處。若已移動，請先結束 AI 助理，再按 **更新**。 |
| 沒有出現 ReciPro 視窗 | 計算在背景執行，這是正常現象。若要沿用 SAED、CBED、STEM 或 HRTEM 的模擬設定，可請助理「在 ReciPro 中開啟」。若要查看已儲存的圖像，請開啟[結果資料夾](#files)。 |
| 對話中沒有顯示自己晶體的圖像 | 預設不會將圖像傳給 AI 助理。詳見[使用自己的晶體](#own-crystals)。 |
| 無法計算 HAADF-STEM 影像 | 請確認是否至少有一個佔有率大於零的位點具有正的有效位移參數。若沒有，請尋找合適的結構資料，或補上有文獻依據且適用於試樣和量測溫度的數值，再重新匯入 CIF 檔。 |
| 計算遲遲未開始 | 請檢查工作狀態。`queued` 表示可能還在等同一組的其他計算完成（見[工具一覽](#tools)）。可以請助理「列出等待中的計算」或「取消那次計算」。 |
| 第一次搜尋很慢或失敗 | 若可攜版放在 OneDrive 中（例如桌面），請在資料夾上按滑鼠右鍵，選取 **永遠保留在此裝置上**。 |
| 無法按 **註冊**（可攜版） | 請將 ZIP 檔完整解壓縮至非暫存資料夾，再從該資料夾啟動 ReciPro。 |
| 無法更新 ReciPro（檔案使用中） | 請等計算結束，結束 AI 助理，再更新 ReciPro。 |
| 找不到原因 | 若結果資料夾中有 `error.json`，可從中查看錯誤說明。AI 助理的 MCP 記錄檔也會記載 ReciPro 的訊息。 |

---

## 讓 AI 助理執行自己的巨集 {#own-macros}

AI 助理也能執行您在[巨集編輯器](index.md)中儲存的巨集，適合處理自己的晶體清單或重複進行的操作。只有經您允許的巨集才能執行。

!!! warning "允許執行巨集前請注意"
    - 巨集以您的權限執行，可以讀取、修改和刪除檔案。請只允許您瞭解其內容，且無論 AI 助理傳入什麼引數都能安全執行的巨集。
    - 即使設為 `strict`，AI 助理仍可取得已獲允許的巨集名稱與說明，以及各引數的名稱、類型、預設值和說明。若巨集含有 `# mcp-return: output`，在 `by_origin` 或 `all` 下還可傳回 `print()` 的輸出，其中可能包括您自己的晶體資料。請勿在這些欄位和輸出中放入機密資訊。

1. 在 ReciPro 選取 **巨集 → Editor**，開啟巨集編輯器。參照下例，在巨集開頭寫下說明，視需要加上引數。輸入不重複且長度不超過 200 個字元的名稱，按 **Add**。若要修改清單中已有的巨集，請按 **Replace**。
2. 開啟 **選項 → AI 整合設定 (MCP)…**，按 **巨集…**。
3. 在清單中選取巨集，閱讀內容後勾選該巨集，再勾選 **允許 AI 執行下面勾選的巨集**。設定會立即儲存，無須重新啟動 AI 助理。

權限適用於所有已註冊的 AI 助理。變更巨集名稱或內容後，須重新允許。若要撤銷權限，請取消勾選。已在執行的巨集會繼續執行，必要時請另行要求助理取消。

??? example "範例：從晶體清單找出具有指定面間距的晶體"

    對清單中的每個晶體，巨集會在各指數介於 −3 到 3 的晶面中，找出面間距最接近指定值的晶面。巨集會略過空間群造成的禁制反射，也不計算強度。**在 `by_origin` 或 `all` 下，AI 助理會收到晶體名稱、晶面指數和面間距與指定值的差。**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    允許執行此巨集後，就可以這樣問。

    > 請用我的 ReciPro 巨集，查出清單中哪些晶體有面間距為 2.355 ± 0.005 Å 的晶面。

??? info "巨集開頭的宣告"

    以 `# mcp` 起頭的各行必須寫在巨集最前面，放在其他所有陳述式之前。

    | 宣告 | 用途 |
    |----|------|
    | `# mcp: description` | 說明巨集的功能。必填。可接著寫多行 `# mcp:` 來補充說明。 |
    | `# mcp-arg: name type default description` | 每個引數一行。在巨集中用 `mcp_args["name"]` 讀取引數值。名稱長度上限為 40 個字元，只能包含 ASCII 英文字母、數字或底線，且須以 ASCII 英文字母或底線開頭。最多可指定 32 個引數。說明可省略。 |
    | `# mcp-return: output` | 允許 AI 助理接收 `print()` 的輸出。省略此行或設為 `strict` 時，輸出只留在您的電腦上。助理仍可查詢工作狀態和巨集是否執行成功。 |

    引數類型與預設值的寫法如下。

    | 類型 | 內容 | 預設值範例 |
    |----|------|------|
    | `number` | 數值 | `3.34` |
    | `integer` | 整數 | `5` |
    | `boolean` | 真或假 | `true` |
    | `string` | 文字 | `"Quartz"` |

??? info "巨集的執行方式與傳回的資料"

    - **晶體清單和設定**：巨集會在新啟動的 ReciPro 中執行，採用上次關閉 ReciPro 時的晶體清單和設定。巨集對兩者所做的變更不會儲存。
    - **試跑巨集**：可先在巨集編輯器中執行。此時各引數採用預設值，畫面不會顯示 `print()` 的輸出。
    - **輸出量**：ReciPro 在本機最多儲存 `print()` 輸出的前 1,000,000 個字元。若巨集成功執行、已宣告 `# mcp-return: output`，且擷取結果時名稱與內容均未變更、仍獲允許，才會傳回最多前 20,000 個字元。設為 `strict` 時不傳回輸出。先前執行的巨集也適用擷取結果當時的設定。
    - **錯誤**：若巨集因錯誤而停止，訊息會儲存在您的電腦上，不會傳給 AI 助理。
    - **儲存檔案**：未指定完整路徑時，檔案會存入結果資料夾下的 `work`。務必指定檔名，例如 `ReciPro.File.SaveText(text, "result.txt")`。若開啟選擇檔案的對話方塊，巨集就會一直等候，無人回應。
    - **時間限制**：預設從執行巨集的 ReciPro 處理程序啟動起算 10 分鐘。提交工作時，助理可以將 `timeout_minutes` 設為 0.1 到 60 之間的值。執行中無法延長時限。即使中途停止，巨集也可能已更動檔案。
    - **撤銷權限後**，已執行過的巨集名稱仍會保留在計算紀錄中。

---

## 手動註冊 {#manual}

通常可直接[從 ReciPro 註冊](#register)。若要使用其他 AI 助理或自行管理設定，請用下列各項註冊。

| 項目 | 值 |
|------|----------|
| 傳輸方式 | stdio |
| 命令 | `ReciPro.exe` 的完整路徑。使用安裝程式時為 `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`。使用可攜版時，請指定解壓縮資料夾中的 `ReciPro.exe`。 |
| 引數 | `--mcp` |

??? info "各 AI 助理的註冊範例"

    **Claude Code**（需安裝終端機版，請在 PowerShell 中執行）

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex 與 ChatGPT 桌面應用程式**（需安裝 Codex 終端機版，請在 PowerShell 中執行）

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop 與 Google Antigravity**（編輯設定檔）

    Claude Desktop 請從 **Settings → Developer → Edit Config** 開啟 `claude_desktop_config.json` 來編輯。Antigravity 請編輯 `%USERPROFILE%\.gemini\config\mcp_config.json`。下例適用於新檔案。若檔案中已有 `mcpServers`，請保留其他註冊項目，在其中加入 `recipro`。請將 `<you>` 換成您的使用者名稱。在 JSON 中，`\` 要連寫兩次。

    ```json
    {
      "mcpServers": {
        "recipro": {
          "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
          "args": ["--mcp"]
        }
      }
    }
    ```

    儲存檔案，再重新啟動 AI 助理。

---

## 工具一覽 {#tools}

以下是 AI 助理會使用的 ReciPro 工具。平常無須記住工具名稱，想確認預設值和範圍時可查閱下表。

??? info "晶體搜尋、分析與繪圖"

    | 工具 | 功能 |
    |------|----------|
    | `resolve_crystal` | 依名稱、化學式或 AMCSD 編號（例如 "amcsd:0000501"）尋找晶體，傳回其他工具所需的 `crystal_id`。石英、矽等部分晶體也可用日文名稱查詢。若同一化學式有多種物相（如 SiO₂），會分別列出各相的候選資料。 |
    | `search_crystals` | 依礦物名稱、元素、空間群、晶胞參數、密度、溫度、壓力、參考文獻、面間距等條件篩選 AMCSD 資料，傳回符合條件的總筆數與清單。每頁預設 50 筆，最多 500 筆。若只需筆數，請將 `limit` 設為 0。也可依是否含有 CO₃ 基團或 SiO₄ 四面體等結構單元，以及矽酸鹽分類篩選，兩者都由原子座標判定。 |
    | `import_input` | 讀取電腦上的 CIF 檔，傳回 `crystal_id`。 |
    | `list_imported_crystals` | 列出已匯入的晶體。 |
    | `forget_imported_crystal` | 刪除匯入的副本和 `crystal_structure` 寫入的檔案，已修改或使用中的檔案除外。工作資料夾內的檔案（含 `show_*.cif`）仍保留在電腦上。 |
    | `crystal_structure` | 檢視晶胞、空間群與原子位點（座標、佔有率、Wyckoff 字母、位點對稱性和位移參數）。將 `structure.cif` 和 `atoms.csv` 存入 `%LOCALAPPDATA%\ReciPro\Mcp\structures\` 下該晶體專用的資料夾。若是自己的晶體，只有在 `all` 下助理才會收到原子表。 |
    | `crystal_geometry` | 傳回晶面 (hkl) 的面間距、布拉格角、消光規則、等價晶面與結構因子（電子和 X 射線），以及晶向 [uvw] 的週期與等價晶向、晶面與晶向之間的夾角和晶帶軸。 |
    | `index_spot_pattern` | 最多可指定 8 種候選晶體，傳回可能的晶帶軸和繞射點指數。請提供同一零階勞厄帶內兩個繞射點的面間距（Å），以及以直射點為頂點量得的夾角（度）。若指定多種晶體，會依與量測值的符合程度排序。 |
    | `holder_tilt` | 求出使目標晶帶軸對準入射束所需的雙傾試樣台 Tilt X 與 Tilt Y。可沿用已計算圖樣的取向，或提供兩個已知指數的繞射點方向（螢幕右方為 0°，逆時針為正）和目前的傾角來指定取向。計算方式與 [TEM 試樣台模擬](../7-diffraction-simulator/index.md)相同。預設也會考慮勞厄等價的晶帶軸，包括反向。若只要指定的方向，請將 `include_equivalent` 設為 `false`。`tilt_x_direction_deg` 表示 Tilt X 增加時，射束相對於晶體移動的方向，與旋轉軸相差 90°。使用結果前，請確認試樣台的傾角範圍和傾轉方向，以及圖樣是否旋轉或翻轉。 |
    | `powder_pattern` | 傳回粉末繞射峰（X 射線、中子、電子）的位置、面間距、相對強度和多重度。強度採運動學計算。X 射線計算會納入勞侖茲－偏振因子，預設也計入異常色散。若所需的程式庫無法使用，則略過異常色散並在備註中說明。使用自己的晶體且設為 `by_origin` 時，不會傳回強度。 |
    | `stereonet` | 繪製晶面極點與晶向的極網（Wulff 網為等角投影，Schmidt 網為等面積投影）。也可指定中心和朝上的方向，並加入等價晶面和晶帶圓。 |
    | `kikuchi_map` | 顯示晶帶軸周圍的菊池帶和附近晶帶軸的位置。線條深淺依結構因子而定，未計算實際的菊池帶對比。與實測圖樣比對後，可將取向傳給 `holder_tilt`。 |
    | `electron_trajectory` | 以蒙地卡羅法計算 SEM 試樣內的電子軌跡（5–30 kV）。傳回最大穿透深度、能量損失的深度與橫向擴散範圍、背向散射電子所達深度的分布（第 50、90 和 95 百分位數），以及背向散射係數和軌跡圖。假設試樣平坦、均勻且夠厚，不考慮通道效應。能量降至 2 keV 時停止追蹤，剩餘能量不計入能量損失分布。背向散射電子到達的最大深度與 EBSD 資訊深度不同。由於使用亂數，每次計算的數值會略有差異。 |

??? info "在背景執行的計算"

    厚度和散焦量以 nm 為單位。可指定單一數值，或以起點、終點和正步距指定序列。序列包含兩個端點，終點與起點之差必須是步距的整數倍。負散焦量表示欠焦。STEM 和 HRTEM 影像均為正方形，每邊 8–512 像素，整個序列合計最多 4,194,304 像素。受記憶體等資源限制，實際能計算的規模可能更小。

    | 工具 | 計算內容 | 主要預設值與範圍 |
    |------|----------|----------|
    | `simulate_saed` | 以布洛赫波法計算 SAED 圖樣及強度隨厚度的變化。選用 `kinematical` 時則以零階勞厄帶的結構因子計算運動學圖樣。 | 200 kV。動力學計算預設 240 束（`beams` 8–1000）、厚度 50 nm，最多 1001 個厚度。運動學模型不使用束數和厚度，倒晶格向量長度上限預設為 10 nm⁻¹（`g_max_nm_inv` 1–50）。可用 `reflections` 選取最多 64 個反射列入表格和曲線圖，不影響完整圖樣。 |
    | `simulate_cbed` | 以布洛赫波法計算 CBED 圖樣與各繞射盤的強度。 | 200 kV，會聚半角 6 mrad，繞射盤解析度 0.1 mrad/px，64 束（8–1000），厚度 50 nm。最多 41 個厚度，繞射盤直徑 2–600 像素，振幅陣列的估計大小不得超過 2 GiB。入射方向的實際間距請查看 `direction_spacing_mrad`。 |
    | `simulate_stem` | STEM 影像（彈性散射與熱漫散射），每次計算一個偵測器。 | 200 kV，HAADF，會聚半角 25 mrad，角解析度 0.4 mrad，無像差，厚度 20 nm，視野 2 nm，像素大小 0.01 nm。偵測器可選 BF（0–5 mrad）、ABF（12–24 mrad）、LAADF（26–60 mrad）、HAADF（80–250 mrad），也可用 `detector_mrad` 自訂角度（0 ≤ 內角 < 外角 ≤ 1000 mrad）。`detector` 和 `detector_mrad` 只能指定其中一個。用 `method` 設定[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)（預設 `auto`）。`shared_matrix` 可指定 `holz_layers`（0–8）和 `elastic_limit_mrad`（從會聚半角到 250 mrad），省略的項目由程式自動選擇。`per_direction` 使用 `beams`（預設 80，範圍 8–1000）。最多 21 個厚度、21 個散焦量，合計最多 64 張影像。 請在 STEM 視窗或透過巨集計算 EDX 分布圖。 |
    | `simulate_hrtem` | 計算 HRTEM 影像，並傳回點解析度和資訊極限。 | 200 kV，Cs 1 mm，Cc 1.4 mm，能量展寬 0.8 eV，物鏡光闌 12 mrad，Scherzer 散焦，80 束（8–1000），厚度 20 nm，視野 2 nm，像素大小 0.01 nm。預設採用線性成像模型（`coherence_model` 可設為 `linear` 或 `tcc`）。最多 21 個厚度、21 個散焦量，合計最多 64 張影像。 |
    | `simulate_ebsd` | 計算 EBSD 圖樣（方法同 [EBSD 模擬器](../12-ebsd-simulation.md)）。各取向以平行於試樣表面的晶面和指向下坡的晶向指定。 | 20 kV，試樣傾角 −70°（正負號與 EBSD 模擬器相同，對應 `electron_trajectory` 中的 +70°），主圖樣每個方向 32 束（16–128），主圖樣 256 × 256 點（可選 128、256、384、512；EBSD 模擬器預設為 384），偵測器 400 × 400 像素，入射電子數 200 萬。每次最多 12 個取向。 |
    | `run_saved_macro` | 執行[已獲允許的巨集](#own-macros)（可用 `list_saved_macros` 列出）。 | 預設時限為 10 分鐘，提交工作時可設為 0.1 到 60 分鐘。 |

    計算分成三組，（1）SAED 和 HRTEM、（2）CBED、STEM 和 EBSD、（3）巨集。同一組每次只執行一項，不同組可平行執行。等待中和執行中的計算合計最多 32 項。模擬以低優先順序執行，執行巨集的 ReciPro 處理程序則使用一般優先順序。

??? info "管理計算"

    | 工具 | 功能 |
    |------|----------|
    | `job_status` | 傳回計算進度。預設最多等候 10 秒讓計算完成。`wait_s` 可設為 0 到 50 秒，設為 0 即立即回應。 |
    | `job_result` | 傳回已完成計算的摘要及可取得的圖表。表格預設每頁 200 列，每次呼叫最多 1000 列。用 `offset` 取得後續頁面，用 `artifact_id` 索取指定圖像。傳回的內容取決於當時的 `return_policy`。 |
    | `job_list` | 列出本機儲存的計算，最新的排在最前面（預設 20 筆，每次最多 100 筆）。將 `state` 設為 `active` 可只列出排隊中、執行中及取消中的工作。 |
    | `job_cancel` | 要求取消計算。`cancelling` 表示已受理取消要求，`cancelled` 才表示工作已停止。 |
    | `show_result` | 以已完成計算（SAED、CBED、STEM、HRTEM）的晶體和條件開啟 ReciPro 模擬器。模擬器會重新計算，結果可能與已儲存的圖像不同。動力學 SAED 採用序列中的最後一個厚度。若能準確轉移設定，HRTEM 會自動執行。STEM 請按 **模擬**。CBED 只會轉移晶體、取向與加速電壓，模擬器開啟時為平行束模式。請切換至會聚束，重新輸入 CBED 設定。以此方式啟動的 ReciPro 在關閉時不會儲存設定和晶體清單，但會儲存您編輯過的巨集。 |

SAED、CBED、STEM 和 HRTEM 的 `zone` 預設為 [001]。指定的晶帶軸指向觀察者（+Z），電子沿 −Z 前進。採用六方軸（a = b，α = β = 90°，γ = 120°）的晶體也可用四指數 [UVTW] 指定晶帶軸，其中 U + V + T = 0，例如 [0001]。`up_hkl` 和 SAED 的 `reflections` 請使用三指數。

---

## 另請參閱

- [20. 巨集](index.md)
- [20.3. 外部控制（命令列與具名管道）](3-external-control.md)
- [7.1. SAED 模擬](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模擬](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. HRTEM 模擬](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. STEM 模擬](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. EBSD 模擬](../12-ebsd-simulation.md)
- [附錄 A3.1. 動力學計算](../appendix/a3-bloch-wave/calculation.md)
