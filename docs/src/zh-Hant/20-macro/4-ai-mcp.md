---
title: 從 AI 助理進行計算（MCP）
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# 從 AI 助理進行計算（MCP）— 預覽版

`ReciPro.exe --mcp` 會把 ReciPro 作為 **MCP 伺服器** 啟動。MCP（Model Context Protocol）是 AI 助理呼叫外部工具的開放標準。註冊一次之後，**Claude Code**、**Claude Desktop**、**Codex** 等助理就可以替您執行 ReciPro 的計算，並在對話中顯示結果。

- 不需要開啟 ReciPro 的視窗。助理會自行啟動一個沒有視窗的 ReciPro 程序，並在工作階段結束時關閉它。
- 目前是 **預覽版**。可以處理晶體結構及其幾何關係、斑點圖形的指標化、雙傾樣品桿的角度、粉末繞射，以及 **SAED、CBED、STEM (BF, ABF, ADF) 和 HRTEM** 計算（Bloch 波法）。晶體可取自內建 **AMCSD** 資料庫（約 22,000 筆紀錄）和 **您自己的 CIF 檔案**。工具清單見下表。

---

## 範例

用日常語言向助理提出請求，例如：

> 請顯示石英沿 [0001]、200 kV 的動力學 SAED 繞射圖形，以及厚度從 10 到 200 nm 時強度的變化。

助理會尋找晶體、開始計算、等待計算結束，然後顯示兩張圖和一份摘要。計算本身大約需要 1 秒。

![石英沿 [0001] 的 SAED 繞射圖形](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![強度隨厚度的變化](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- 在所有厚度下強度都相同的繞射（對稱等價的繞射）畫成一條曲線；標籤顯示有幾條重合（例如 ×6）。
- 強度是振幅為 1 的入射波在出射面上的 |ψg|²，沒有依厚度正規化。
- 助理也會轉達 **說明（notes）**：使用了哪筆紀錄和哪些條件，補上了哪些預設值。例如對於石英，除非您要求左旋石英，否則使用右旋石英。

---

## 在助理中註冊 ReciPro

### 透過視窗註冊

結束助理，在 ReciPro 中開啟 **選項 → AI 整合設定 (MCP)…**，也可以執行 `ReciPro.exe --mcp-setup`。按一下 **註冊**，確認路徑後按一下 **套用**，再重新啟動助理。移動 ReciPro 後請選擇 **更新**，如要取消沒有其他設定的註冊，請選擇 **移除**。

### 手動註冊

只需註冊一次 `ReciPro.exe` 的路徑和參數 `--mcp`。使用安裝程式（MSI）安裝時，路徑為

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

使用可攜版 ZIP 時，請使用解壓縮後的資料夾。 如果該資料夾位於 OneDrive 中（例如桌面），請以滑鼠右鍵按一下它並選擇 **永遠保留在此裝置上**。否則，隨附的晶體資料庫可能只保存在雲端，第一次搜尋晶體時可能要等待下載或失敗。

### Claude Code

在 PowerShell 中：

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

在 PowerShell 中：

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

開啟 **Settings → Developer → Edit Config**，在 `claude_desktop_config.json` 的 `mcpServers` 中加入 ReciPro（把 `<you>` 換成您的使用者名稱；在 JSON 中反斜線要寫兩次）。然後重新啟動 Claude Desktop。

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

其他 MCP 用戶端也一樣：命令是 `ReciPro.exe`，唯一的參數是 `--mcp`（stdio 傳輸）。

---

## 助理可以呼叫的工具

| 工具 | 作用 |
|------|------|
| `resolve_crystal` | 尋找晶體並傳回 `crystal_id`：標準晶體依名稱尋找（英文或日文，例如 "quartz"、"石英"），內建的整個 AMCSD 資料庫（約 22,000 筆紀錄）依英文礦物名（"corundum"）、化學式（"Mg2SiO4"）或紀錄編號（"amcsd:0000501"）尋找。 |
| `search_crystals` | 對內建的 AMCSD 中符合條件的紀錄計數並列出。條件包括：化學式中的元素（全部包含、至少包含其中一種、不包含、只含這些）、礦物名的一部分、空間群或晶系、研究時的溫度和壓力，以及由原子座標判定的基團（CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄，或中心原子周圍一定距離內有一定數目的原子）。對預先定義的基團還可以指定它是孤立的還是與其他基團共用氧（例如 PO₄ 與 P₂O₇ 的區別），對 SiO₄ 還可以指定由 Si 和四配位 Al 的網路（也可只用 Si 的網路）的連接方式決定的矽酸鹽類別（島狀、群組狀（包括雙島狀）、環狀、鏈狀、層狀、架狀）；這一類別依據網路的幾何，可能與 Strunz 等慣用分類不同。此外還可以依文獻（作者、期刊、標題）中的詞、發表年份、元素數、晶格常數（帶容許誤差，也可不論軸的順序）、密度，以及面間距（d 值，與登錄的強線比對，依吻合程度排序）篩選；`one_per_name` 把同名的紀錄合為 1 筆。傳回紀錄數和不同登記名稱的數量（不是礦物種數），可用於「資料庫中有多少碳酸鹽」之類的問題；只要數目時設 `limit` = 0。用於計算時，把紀錄傳給 `resolve_crystal`。在同一次呼叫中回答（使用基團的第一次搜尋需要幾秒）。 |
| `import_input` | 從您電腦上的 CIF 檔案讀取晶體結構（指定完整路徑），並傳回供其他工具使用的 `crystal_id`。關於該晶體傳回哪些內容，由下方的隱私設定決定。 |
| `list_imported_crystals` | 列出從您自己的檔案讀取的晶體（包括以前的工作階段中讀取的）及其 `crystal_id`（顯示哪些內容取決於下方的隱私設定）。 |
| `forget_imported_crystal` | 刪除 ReciPro 為以後的工作階段保留的這類晶體的副本。已計算的結果會保留。 |
| `crystal_structure` | 傳回晶胞、空間群和原子位置（座標、佔有率、Wyckoff 字母、位置對稱性、位移參數），並將結構儲存為 CIF 檔案。 |
| `crystal_geometry` | 對晶面 (hkl) 和方向 [uvw] 傳回晶面間距、布拉格角、禁止反射、等價的晶面和方向、結構因子（電子和 X 射線）、相互的夾角和晶帶軸。以六方軸（a = b、γ = 120°）描述的晶體也可用四指數。立即回答。 |
| `index_spot_pattern` | 標定實測的斑點花樣並為候選物相排序：由兩個斑點的晶面間距及其夾角，為每個晶體傳回帶評分的候選晶帶軸和斑點指數，並按幾何吻合程度排列晶體。立即回答。 |
| `holder_tilt` | 雙傾試樣台的傾轉指引：由目前花樣中兩個指數已知的斑點及其在螢幕上的方向（或 `simulate_saed` 的旋轉矩陣）和目前傾角，傳回使目標晶帶軸（及其等價軸）沿電子束的 Tilt X 和 Tilt Y，並附最多兩個用於確認到達的標誌反射及其應出現的方向；不給目標時，按由近到遠傳回可到達的低指數晶帶軸。試樣台設定與 TEM 試樣台模擬視窗一致。立即回答。 |
| `powder_pattern` | X 射線（CuKa1 等特徵譜線、能量或波長）、中子或電子的粉末（多晶）繞射峰：在 2θ 或 d 的範圍內傳回晶面間距、2θ、相對強度、多重度以及構成各峰的反射。強度為運動學強度，X 射線含勞倫茲-偏振因子和異常色散。對於來自使用者檔案的晶體，除非設定為全部允許，只傳回位置、指數和多重度。立即回答。 |
| `stereonet` | 極射赤面投影（極圖網）。將面 (hkl) 的極點和方向 [uvw] 投影到 Wulff 網（等角，預設）或 Schmidt 網（等面積）上，傳回圖和座標。可選擇中心（方向或面法線；預設 [001]）和朝上的方向（預設為 c 軸在圖面上的投影；中心沿 c 軸時為 b 軸）。可以加入等價的面和方向，以標準投影繪製指數上限以內的全部面（或方向），繪製晶帶大圓（該晶帶的面位於其上）和面的跡線，並顯示另一半球的極點（空心符號）。也傳回所指定極點之間的夾角。六方軸晶體也可用四指數指定和顯示。立即回答。 |
| `kikuchi_map` | 晶帶軸周圍的菊池圖。在從中心到各邊中點最大 40° 的心射投影（面的跡線為直線，菊池帶的兩緣為曲線）上繪製菊池帶（±g 的線對，寬 2θ_B）和附近的晶帶軸，傳回圖、菊池帶和晶帶軸的幾何，以及可傳給 `holder_tilt` 的旋轉矩陣。對每個晶帶軸給出相對中心的角度和方向；與中心共有一個面時，還給出沿其傾轉的菊池帶。菊池帶按運動學結構因子選擇（也可只按晶格和空間群選擇）；不計算實際菊池帶的明暗（動力學）。六方軸晶體使用四指數表示。立即回答。 |
| `electron_trajectory` | SEM 中的電子軌跡（蒙地卡羅，與電子軌跡視窗相同的模型）。以 5–30 kV（預設 20）和 0–80°（預設 0）的傾斜，將電子（預設 5,000 個）射入具有晶體成分和密度的平整厚試樣，按 50%、90%、95% 點傳回穿透深度（每個電子的最深點）、能量損失的深度和橫向範圍（交互作用區）以及背散射電子（係數及 95% 區間、能量、到達的深度），並附軌跡圖和用於比較的 Kanaya–Okayama 射程。由於使用隨機抽樣，每次執行的值會略有不同。立即回答（約一秒）。 |
| `simulate_saed` | 開始動力學 SAED 計算：晶帶軸（三指數或四指數，例如 [0001]）、加速電壓（預設 200 kV）、波束數（預設 240），以及一個厚度或一個系列（起點、終點、間距；最多 1001 點）。將 `model` 設為 `kinematical` 時，改為給出零階勞厄帶反射的結構因子平方（與厚度無關）。 |
| `simulate_cbed` | 開始動力學 CBED 計算（布洛赫波法，每個入射方向求解一次）：晶帶軸、加速電壓、會聚半角（預設 6 mrad）、繞射盤像素的角度間距（預設 0.1 mrad）、波束數（預設 64），以及一個厚度或一個系列（最多 41 點）。傳回繞射圖樣、各厚度的 000 盤，以及所有繞射盤的數值。 |
| `simulate_stem` | 開始 STEM 影像計算（布洛赫波法，彈性散射加熱漫散射），偵測器可選 BF、ABF、LAADF 或 HAADF（`detector`：0–5、12–24、26–60、80–250 mrad），也可指定任意角度（`detector_mrad`）。厚度與離焦量各自可以是序列，一次即可算出厚度–離焦圖；還可指定 Cs、Cc 與能量展寬以及光源尺寸。預設值是一個具名的預設組（stem-261219）：HAADF、會聚角 25 mrad、理想校正探針、20 nm、視野 2 nm（像素 0.01 nm）。強度是到達偵測器的入射電子比例；BF 與 ABF 也給出無試片（真空）時的值。當整個偵測器位於探針錐之外時（預設會聚角下的 LAADF 與 HAADF），會拒絕沒有位移參數的記錄；其他情況則按靜態晶格計算並附註說明。`method` 選擇[計算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)：`auto`（預設）、`shared_matrix`（以 `elastic_limit_mrad`（最大 250）與 `holz_layers` 決定基組）或 `per_direction`（以 `beams` 指定束數，預設 80）。 |
| `simulate_hrtem` | 開始 HRTEM 影像計算（布洛赫波法的出射波，再加上物鏡的球面像差、離焦、物鏡光闌與部分相干；與 HRTEM 視窗相同的計算）。預設值是一個帶名稱的預設組（hrtem-261211，基於視窗的光學預設值）：Cs 1 mm、Cc 1.4 mm、能量展寬 0.8 eV、物鏡光闌 12 mrad、Scherzer 離焦、80 個波束、20 nm、視野 2 nm（像素 0.01 nm）。厚度與離焦各為一個值或一個序列，因此一次呼叫即可得到厚度 × 離焦的圖（最多 64 張）。同時傳回 Scherzer 離焦、點解析度與資訊極限。強度以入射束為 1。 |
| `job_status` | 回報計算的進度。 |
| `job_list` | 依由新到舊的順序列出保存在本機上的計算，包括先前工作階段的計算；也可以只列出排隊中和執行中的計算。若要查看下一頁，請將 `offset` 設為已顯示的計算總數。 |
| `job_cancel` | 取消計算。 |
| `job_result` | 傳回已完成計算的圖、摘要和表格。 |
| `show_result` | 在 ReciPro 自己的視窗中開啟已完成的計算（SAED、CBED、STEM、HRTEM），保持其晶體、方位和條件，方便您檢視並在那裡繼續。HRTEM 會立即計算；STEM 等待您按下 Simulate；CBED 只沿用晶體和方位。計算未規定的設定保持您上次使用的值；如果視窗無法準確接受某個值，視窗會提示。 |

請記下 `job_id`。正常中斷連線後，排隊中和執行中的計算仍在獨立程序中繼續。重新連線到同一結果資料夾後，可用該 ID 呼叫 `job_status`、`job_cancel` 或 `job_result`。每次查詢均套用目前的 `return_policy`。若用戶端也強制終止計算程序，或電腦重新啟動，請重新開始計算。如果忘記了 ID，可以請 AI 列出計算（`job_list`）。SAED 和 HRTEM 使用一個佇列，CBED 和 STEM 使用另一個佇列，每個佇列一次只執行一個計算，因此耗時較長的 STEM 計算不會讓 SAED 計算等待。排隊中的計算會顯示它在等待哪個計算，如不需要，可以取消那個計算。

**可用的晶體**：標準晶體石英（預設右旋；可要求左旋）和矽，以及內建 AMCSD 資料庫的全部紀錄。一個物相有多筆紀錄時，ReciPro 會推薦一筆（在室溫常壓、或在您指定的溫度或壓力附近測得、帶有位移參數的結構），並列出其他紀錄；像 SiO2 這樣有多個物相的化學式，會依物相各傳回一個候選供您選擇。每個回答都附有紀錄（AMCSD 編號）、文獻和條件。如果紀錄沒有位移參數（Debye–Waller 因子），會告知計算使用 B = 0。您自己的晶體可用 `import_input` 從 CIF 檔案讀取（見下文）。

錯誤的輸入不會被猜測補全：無效的晶帶軸、不屬於該晶帶的「朝上」晶面、間距無法整除範圍的厚度系列等，都會作為錯誤傳回，並指出出錯的欄位和修正建議，助理可以據此更正。

---

## 您自己的晶體（CIF）與隱私

把 CIF 檔案的完整路徑告訴助理，例如：

> 讀取 C:\Users\me\Desktop\sample.cif，並顯示它沿 [110] 的 SAED 圖樣。

`import_input` 讀取檔案，並傳回所有計算都接受的 `crystal_id`。不讀取網路路徑。如果檔案有多個資料區塊，則使用含有晶胞和原子位置的那一個，或由您指定。不使用原子類型中的電荷（如 Fe3+），所有原子都按中性計算。

ReciPro 會把讀取的資料區塊副本保存在 `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`，因此 `crystal_id` 在以後的工作階段中也能使用，即使檔案已被移動。請讓助理列出它們（`list_imported_crystals`）或忘記其中一個（`forget_imported_crystal`）；刪除該資料夾即全部忘記。

由您自己的檔案計算的結果是**私有的**：ReciPro 把結果儲存在您的電腦上，只向助理傳回設定所允許的內容。該設定是 `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` 中的 `return_policy`（如果檔案不存在，請建立）。助理無法變更它。

| `return_policy` | 助理收到的關於您自己晶體的內容 |
|------|--------------|
| `by_origin`（預設） | 化學式、空間群和晶胞，以及計算的條件和尺寸。不傳回原子座標、圖、表格或強度。也傳回僅由晶胞和空間群決定的幾何（不含結構因子的 `crystal_geometry`、`index_spot_pattern`、`holder_tilt`、`stereonet`、不含圖和強度的 `kikuchi_map`、不含強度的 `powder_pattern`）。也傳回僅由成分和密度決定的 `electron_trajectory` 數值。 |
| `strict` | 僅 `crystal_id`、原子位置的數量、是否有位移參數，以及註解的代碼。 |
| `all` | 全部，與公開晶體相同。 |

```json
{ "return_policy": "strict" }
```

無論哪種設定，每次計算的檔案都儲存在下方的結果資料夾中，您可以自己開啟。

用您自己的檔案進行的計算失敗時，助理只收到錯誤代碼（設定為 `all` 時除外）；完整的訊息在工作資料夾的 `error.json` 中。`settings.json` 無法讀取或含有未知的值時，使用 `strict`。

---

## 結果的儲存位置

每次計算都儲存在您電腦上的以下資料夾中：

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| 檔案 | 內容 |
|------|------|
| `pattern.png` | 厚度系列中最後一個厚度的繞射圖形 |
| `thickness_curves.png` | 強度隨厚度的變化 |
| `reflections.csv` | 所有繞射在所有厚度下的表格：h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, 厚度, 強度 |
| `bright_field.png` | CBED：各厚度的 000（明場）盤 |
| `disks.csv`、`disks.npy` | CBED：所有繞射盤在所有厚度下的盤內平均強度；繞射盤全部像素的 NumPy 陣列 |
| `haadf.png`（`bf.png`、`abf.png`、`laadf.png`；其他角度為 `stem.png`）、`components.png` | STEM：各厚度與離焦量的影像（共用強度標尺）；總強度、彈性與 TDS 部分 |
| `haadf.npy`（命名方式相同）、`series.csv` | STEM：影像的 NumPy 陣列；各厚度與離焦量的平均值、最小值、最大值、對比與 TDS 占比 |
| `hrtem.png`、`hrtem.npy`、`images.csv` | HRTEM：影像（厚度與離焦都變化時，列為厚度，行為離焦）；影像的 NumPy 陣列 [厚度, 離焦, 列, 行]；各影像的平均值、最小值、最大值與對比 |
| `show_*.cif`, `show_*.mcr` | 由 `show_result` 寫入：晶體，以及設定 ReciPro 視窗的巨集 |
| `manifest.json` | 計算紀錄：ReciPro 版本、原生程式庫、要求的條件與實際使用的條件、各量的定義，以及檔案的雜湊值 |

---

## 注意事項

- **傳送給 AI 的內容**：ReciPro 傳回的圖、摘要和表格會傳給助理的模型，而該模型通常在雲端執行。對於由您自己的檔案計算的結果，傳回哪些內容由隱私設定決定（見上文）。
- **更新**：助理每次都啟動註冊路徑下的 `ReciPro.exe`，因此更新 ReciPro 後，下一次工作階段就會使用新版本。由於檔案可能正在使用中，請在更新前關閉助理的工作階段。如果移動了可攜版的資料夾，請重新註冊新路徑。
- 計算逐一進行，並以低於正常的程序優先順序執行，因此電腦的操作不容易變慢。
- 要確認註冊，可以請助理列出 `recipro` 的工具。如果助理無法啟動 ReciPro，請先檢查路徑；ReciPro 的訊息會顯示在用戶端的 MCP 記錄（stderr）中。

---

## 另請參閱

- [20. 巨集](index.md)
- [20.3. 外部控制（命令列和具名管道）](3-external-control.md)
- [7.1. SAED 模擬](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模擬](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM 模擬](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [附錄 A3.1. 動力學計算](../appendix/a3-bloch-wave/calculation.md)
