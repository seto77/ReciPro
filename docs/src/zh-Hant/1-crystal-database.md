# 晶體資料庫

**晶體資料庫**可從兩個來源搜尋與匯入晶體結構，並可透過 **AMCSD** 與 **COD** 核取方塊選擇（也可同時選取）：

- **AMCSD**：內建的 [American Mineralogist Crystal Structure Database](https://www.rruff.net/)（超過 20,000 筆結構）。
- **COD**：[Crystallography Open Database](https://www.crystallography.net/cod/)。並未隨安裝程式一併提供；檔案會在首次使用時自動下載，之後只要伺服器上的檔案較新，也會重新下載。

使用時，請引用下列參考文獻。

使用 **AMCSD** 時：

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

使用 **COD** 時：

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![晶體資料庫](../assets/cap-zh-Hant-auto/FormCrystalDatabase.png)

---

## 鍵盤與滑鼠快速鍵

<kbd>F1</kbd> 會開啟本頁。在任一搜尋欄位中按 <kbd>ENTER</kbd> 會執行搜尋，與 **搜尋** 按鈕相同。

→ 請參閱 **[21. 鍵盤與滑鼠快速鍵](21-shortcuts.md)** 以一覽所有視窗。

---

## 表格

![晶體資料庫表格](../assets/cap-zh-Hant-auto/FormCrystalDatabase.crystalDatabaseControl.png)

這裡列出符合搜尋條件的晶體。點按某一列，即可將該晶體載入主視窗的 **晶體資訊**。在該處按 **↑ 新增 ↑** 可將晶體加到 **晶體清單** 末端，按 **↑ 取代 ↑** 則會覆寫清單中選取的項目。

---

## 搜尋選項

![搜尋選項](../assets/cap-zh-Hant-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

輸入搜尋條件，然後按 **搜尋** 按鈕或 <kbd>ENTER</kbd> 鍵。只會列出符合所有已勾選條件的晶體。

### Name

對晶體名稱進行自由文字比對（部分相符，不區分大小寫）。

### 元素 {#element}

按 **週期表** 按鈕以開啟元素選擇器。每點按一次元素按鈕，就會切換到下一個狀態：

- **可包含或不包含**（預設 — 黃色）
- **必須包含**（藍色）
- **必須排除**（紅色）

晶體必須含有所有 *必須包含* 的元素，且不含任何 *必須排除* 的元素；**元素** 條件開啟時，沒有原子資料的項目會被排除。頂端的三個按鈕可一鍵將每個元素設為相同的狀態。

### 參考文獻

對出版資訊進行自由文字比對（部分相符、不區分大小寫）：論文標題、期刊名稱與作者清單。

### 晶系

將搜尋限制於特定晶系（cubic、tetragonal、orthorhombic、hexagonal、trigonal、monoclinic、triclinic）。第一個項目 *Unknown* 不加任何限制。

### 晶胞參數搜尋

![晶胞參數搜尋](../assets/cap-zh-Hant-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

輸入目標晶格常數 *a*、*b*、*c*（Å）與 *α*、*β*、*γ*（°）及可接受的誤差：*a*、*b*、*c* 共用一個相對容許誤差（±%），各角度共用一個絕對容許誤差（±°）。值為 0 表示忽略該參數。

### d-spacing

最多可輸入三個 *d* 值（Å；勾選各值即可使用），每個值各有相對容許誤差（±%）。當每個輸入值都與該晶體的最強反射之一（最多 16 條，依 λ = 1.54 Å 的 X 光粉末繞射強度排序）相符時，即視為符合。勾選 **忽略散射因子** 時，改為與該晶胞所有幾何上可能的 *d* 值（包含系統消光的反射）比較；僅已知繞射峰位置時相當實用。

### 密度

依質量密度（g/cm³）在相對容許誤差（±%）範圍內篩選。

---

## 另請參閱

- [主視窗](0-main-window.md)
- [對稱性資訊](2-symmetry-information.md)
- [電子束交互作用](3-beam-interaction.md)
- [結構檢視器](5-structure-viewer.md)
