# 對稱性資訊

**對稱性資訊**（Symmetry Information）顯示所選晶體之空間群的詳細資訊，並以 *International Tables for Crystallography* Vol. A 的樣式繪製對稱元素與一般位置的示意圖。

![對稱性資訊](../assets/cap-zh-Hant-auto/FormSymmetryInformation.png)

視窗分為空間群識別區（左上）、附索引標籤的計算／表格區（右上），以及兩個示意圖（下方）。

!!! tip "對稱性理論（附錄 A4）"
    空間群符號與示意圖的讀法、**群性質** 索引標籤上的用語，以及 **群關係...** 所顯示的群與子群關係，皆在 **[附錄 A4. 對稱性與空間群](appendix/a4-symmetry-space-groups/index.md)** 中說明。

---

## 鍵盤與滑鼠快速鍵

此視窗沒有特殊的按鍵或滑鼠組合。<kbd>F1</kbd> 會開啟本手冊頁面。

→ 全部視窗的快速鍵一覽請參閱 **[21. 鍵盤與滑鼠快速鍵](21-shortcuts.md)**。

---

## 空間群識別

左上面板針對目前的空間群列出：

- **編號**（1–230）與設定索引
- **晶系**
- **點群** : Hermann–Mauguin（HM）與 Schoenflies（SF）符號
- **空間群** : HM 符號（簡式）、HM 符號（全式）、SF 符號，以及 **Hall 符號**

---

## 幾何計算

![幾何計算](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageGeometrics.png)

輸入兩個晶面 \((h_1, k_1, l_1)\)、\((h_2, k_2, l_2)\) 或兩個方向指數 \([u_1, v_1, w_1]\)、\([u_2, v_2, w_2]\)，即可得到（長度單位為 Å，角度單位為度）：

- 各晶面的面間距／各方向的晶格向量長度，
- 兩個晶面（或兩個軸）之間的夾角，
- 晶面 1 的法線與軸 1 之間、以及晶面 2 的法線與軸 2 之間的夾角（軸位於晶面內時為 90°），
- **平行於兩晶面的晶軸**（兩晶面的晶帶軸 [*uvw*]）與 **包含兩晶軸的晶面**（包含兩軸的晶面 (*hkl*)）。正負號依循 [*uvw*] = (*h*₁*k*₁*l*₁) × (*h*₂*k*₂*l*₂) 與 (*hkl*) = [*u*₁*v*₁*w*₁] × [*u*₂*v*₂*w*₂]。

---

## Wyckoff 位置

![Wyckoff 位置](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageWyckoff.png)

列出每個 Wyckoff 位置及其多重度（**重數**）、Wyckoff 字母（**Wyck. 字母**）、位置對稱性（**位置對稱**）與 **座標**（每列最多四個；較長的清單會延續到後續各列）。第一個項目（多重度最高者）即為一般位置。對於有心點陣，心化平移會顯示於標題列中；對於採用六方軸的 R 群，則為 obverse 設定的 (0,0,0)+、(2/3,1/3,1/3)+ 與 (1/3,2/3,2/3)+。

---

## 條件

![條件](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageConditions.png)

由點陣心化、螺旋軸與滑移面所產生的反射條件。每一列有三欄：**指數**（反射的類別，例如 $hkl$、$h0l$、$00l$）、**條件**（例如 $h+k=2n$）與 **要素**（造成該條件的點陣心化或對稱元素）。沒有任何條件時顯示 *No Condition*。

---

## 對稱操作

![對稱操作](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageOperations.png)

以座標三元組、Seitz 符號與幾何類型（例如 *「3-fold rotation」*、*「c-glide plane」*、*「screw axis」*）列出一般位置的每一個對稱操作（包含點陣心化平移）。**複製 (CIF)** 會將完整清單以 CIF 的 `_space_group_symop_operation_xyz` 迴圈形式複製到剪貼簿。

→ 這三種表示法的讀法請參閱 **[附錄 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#對稱操作對稱操作索引標籤)**。

---

## 群性質

![群性質](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageProperties.png)

顯示目前空間群的群論分類（一般位置多重度、點群階數、中心對稱、Sohncke、點式、極性方向、對映體夥伴、晶族／格子系／布拉維型、算術晶類、Patterson 對稱），以及其對稱性所允許的物理性質（焦電性／鐵電性、壓電、二次諧波產生、旋光性）。

→ 各項術語的意義請參閱 **[附錄 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#群論分類群性質索引標籤)**。

---

## 設定一覽

![設定一覽](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageSettings.png)

列出與目前空間群具有相同 IT 編號的所有原點／軸設定，並附各自的 HM 與 Hall 符號；目前的設定會加上標記。選取某一列並不會變更晶體。

---

## 對稱元素圖與一般位置圖

![對稱元素圖與一般位置圖](../assets/cap-zh-Hant-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

- **對稱元素（左）**：旋轉／螺旋軸、鏡面／滑移面，以及反演中心／旋轉反演點皆以慣用的圖形符號繪製。
    - 對於立方晶系的 \(F\) 點陣，僅顯示投影晶胞左上方的四分之一（請參閱[附錄 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-element-diagram)）。
    - 對稱元素也可以繪製到 [結構檢視器](5-structure-viewer.md) 中的 3D 模型上。
- **一般位置（右）**：一般等價位置以圓圈繪製（逗號表示鏡像），每個圓圈都標註其沿投影軸的高度（`+`、`−`、`½+`、…；請參閱[附錄 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)）。
    - 測試點 $(x,y,z)$ 以 **複製** 按鈕旁的 **a** / **b** / **c** 欄位設定（範圍 −1 至 1，步進 0.01）。每當點群改變時，它會恢復為該點群的預設值。
    - 對於立方晶系，輔助線會連接由三重旋轉軸所關聯的三個圓圈。

控制項（視窗下方的 **選項** 面板，以及各圖上方的 **複製** 按鈕）：

- **方向**（`a` / `b` / `c`） : 沿其投影的晶軸。僅斜方晶系的空間群可選擇（預設 `c`）；單斜晶系的空間群使用唯一軸，其他所有晶系使用 `c`。
- **複製** : 將每個圖以 **複製格式** 所選的形式（向量 **emf**／點陣 **bmp**）複製到剪貼簿；emf 可在 PowerPoint 中取消群組後編輯。
- **群關係...** 會開啟瀏覽目前空間群之極大子群與極小超群的瀏覽器（[附錄 A4.2](appendix/a4-symmetry-space-groups/group-subgroup-relations.md)）。

---

## 另請參閱

- [晶體資料庫](1-crystal-database.md)
- [結構檢視器](5-structure-viewer.md)
- [極網](6-stereonet.md)
- [旋轉幾何](4-rotation-geometry.md)
- [主視窗](0-main-window.md)
- [附錄 A4. 對稱性與空間群](appendix/a4-symmetry-space-groups/index.md)
