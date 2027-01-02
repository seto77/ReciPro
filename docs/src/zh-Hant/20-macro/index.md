---
title: 巨集
---

# 巨集

ReciPro 內建以 **IronPython** 為基礎的巨集系統，可透過指令稿自動執行晶體操作、繞射模擬與影像模擬。

![巨集編輯器](../../assets/cap-zh-Hant-auto/FormMacro.png)

上方的螢幕擷圖已開啟 **顯示範例**，顯示內建的範例巨集。

---

## 鍵盤與滑鼠快捷鍵

| 快捷鍵 | 動作 |
|----------|--------|
| <kbd>F1</kbd> | 開啟線上手冊的本頁 |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | 名稱欄與所選巨集的名稱相符時，將編輯器中的文字存回該項目 |
| <kbd>F10</kbd> | 前進一步（逐步執行期間） |
| 雙擊函式說明清單中的某一列 | 在插入點插入該函式的簽章 |
| 將 `.mcr` 檔拖放到視窗上 | 載入到編輯器中，並加入巨集清單（檔名即成為巨集名稱） |

→ 一覽所有視窗請參閱 **[21. 鍵盤與滑鼠快捷鍵](../21-shortcuts.md)**。

---

## 概觀

- **語言**：Python 3（IronPython 3.4）
- **儲存**：Windows 登錄檔（可跨工作階段保留）
- **存取**：主視窗選單的 **巨集 > 編輯器** 會開啟巨集編輯器。清單中的每個巨集也是 **巨集** 選單的項目；選取該項目即可直接執行該巨集

---

## 編輯器視窗

| 區域 | 用途 |
|------|---------|
| **巨集清單**（左側） | 已儲存的巨集。`Add` 會附加一個新巨集，`Replace` 會覆寫所選的巨集，`Delete` 會移除它。按 ↑ 和 ↓ 可調整清單順序。 |
| **名稱欄位**（上方） | 目前正在編輯的巨集識別碼。 |
| **File 選單** | **Load file** 讀取 `.mcr` 檔（UTF-8）並將其加入清單；**Save file** 將編輯器文字寫入 `.mcr` 檔。 |
| **程式碼區**（右側） | Python 程式碼編輯器，附行號邊欄、自動縮排與語法說明彈出視窗。 |
| **內建函式表**（下方） | ReciPro 的內建函式/屬性，每項皆附 Help 說明。 |
| **狀態列**（最下方） | 以 `Line N, Col M` 顯示目前插入點的位置。 |
| **偵錯面板**（於 Step 執行期間顯示） | 列出目前行的區域變數。 |

當有未儲存的編輯時，標題列會顯示 **`Macro*`**（含星號）。

### 範例巨集

開啟 **顯示範例**（左上角）會以內建的範例巨集暫時取代您的巨集清單（迴圈與條件式、旋轉與取向、掃描晶體清單、繞射/影像模擬、傾斜/能量序列等等）；將其關閉即會還原您自己的巨集。這些範例為唯讀，但可以複製。

---

## 編輯功能

- **自動縮排**：按下 <kbd>ENTER</kbd> 時，下一行會沿用目前行的縮排。在以 `:` 結尾的行（`def`/`if`/`for` 等）之後，會再多加一個層級（4 個空格）。
- **智慧型 Backspace**：在前導空白內，<kbd>BACKSPACE</kbd> 會移除整個縮排層級（4 個空格）。
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**：在插入點或所有選取的行上，插入／移除一個縮排層級。
- **自動完成**：輸入時，彈出視窗會列出相符的函式名稱與語言關鍵字，並以工具提示說明目前選取的項目。方向鍵可導覽，<kbd>ENTER</kbd> 或 <kbd>TAB</kbd> 接受，<kbd>ESC</kbd> 取消。

---

## 執行巨集

- **Run macro**：執行程式碼直到結束。無法中斷。
- **Step by step**：在每一行之前暫停，並在除錯面板中顯示區域變數。使用 <kbd>F10</kbd> 或 **Next step (F10)** 按鈕前進，或以 **Stop** 中止。

---

## Python 語言支援

巨集在 **IronPython 3.4** 上執行，因此並非所有 Python 功能都可使用。

### 已預先匯入

- **`math`**：無需 `import`，即可使用 `math.sqrt(x)`、`math.sin(x)`、`math.pi`、`math.radians(deg)` 等。

### 可使用

- 控制流程：`if`/`elif`/`else`、`for`、`while`、`def`、`class`、`return`、`try`/`except`/`finally`、`pass`、`break`、`continue`、`lambda`
- 字面值：`True`、`False`、`None`
- 內建函式：`len`、`range`、`abs`、`min`、`max`、`sum`、`sorted`、`enumerate`、`zip`、`int`、`float`、`str`、`list`、`dict`、`tuple`、`type`、`isinstance`
- 能否使用 `math` 以外的標準函式庫模組，取決於執行環境。

### 輸出與檔案

- **`print()`**：巨集編輯器不會顯示輸出。若要查看數值，請使用 **Step by step** 和除錯面板。執行巨集時，可透過命令列選項 `/o`、[具名管道](3-external-control.md)或 [AI 助理](4-ai-mcp.md#own-macros)擷取輸出。
- **檔案輸入／輸出**（`open`、`with open`）：請改用 `ReciPro.File.*` 函式。

### 無法使用的功能

- **`input()`**：沒有標準輸入。
- **C 擴充套件**：`numpy`、`scipy`、`pandas`、`matplotlib` — 與 IronPython 不相容。

---

## API 存取

巨集 API 的內建類別是 **`ReciPro`** 的欄位：

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # 目前晶體：讀取、建立、編輯
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2)：斑點偵測與取向標定
ReciPro.StructureViewer.*  # 匯出影像和 3D 模型 (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD：由實測圖樣求取向、計算圖樣
ReciPro.ApiVersion     # 巨集 API 版本號 (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

自動完成彈出視窗會插入完整的 `ReciPro.Class.Member` 形式，因此您很少需要手動輸入前綴。

完整的 API 參考請參閱 [20.1. 內建函式](1-built-in-functions.md)。

---

## 錯誤訊息

當巨集失敗時，對話方塊會顯示 Python traceback：

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

編輯器會自動選取 traceback 中所報告的行（最內層的框架）。語法錯誤會在執行開始前以行號回報。

---

## 另請參閱

- [20.1. 內建函式](1-built-in-functions.md)
- [20.2. 範例](2-examples.md)
- [20.3. 外部控制（命令列・具名管道）](3-external-control.md)
- [20.4. 搭配 AI 助理使用 ReciPro（MCP）](4-ai-mcp.md)
