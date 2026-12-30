# 晶体数据库

**晶体数据库** 用于从两个来源搜索并导入晶体结构，可通过 **AMCSD** 和 **COD** 复选框进行选择（也可同时选择）：

- **AMCSD** ：随软件捆绑的 [American Mineralogist Crystal Structure Database](https://www.rruff.net/)（超过 20,000 个结构）。
- **COD** ：[Crystallography Open Database](https://www.crystallography.net/cod/)。它不随安装程序一起捆绑；文件会在首次使用时自动下载，此后服务器上的文件较新时会重新下载。

使用时，请引用以下文献。

使用 **AMCSD** 时：

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

使用 **COD** 时：

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![晶体数据库](../assets/cap-zh-Hans-auto/FormCrystalDatabase.png)

---

## 键盘和鼠标快捷键

按 <kbd>F1</kbd> 可打开本页。在任意搜索框中按 <kbd>ENTER</kbd> 即可执行搜索，与 **搜索** 按钮相同。

→ 请参阅 **[21. 键盘和鼠标快捷键](21-shortcuts.md)** 一览每个窗口的快捷键。

---

## 表格

![晶体数据库表格](../assets/cap-zh-Hans-auto/FormCrystalDatabase.crystalDatabaseControl.png)

这里列出符合检索条件的晶体。单击某一行，即可将该晶体加载到主窗口的 **晶体信息** 中。在那里按 **↑ 添加 ↑** 将它追加到 **晶体列表** 末尾，按 **↑ 替换 ↑** 则覆盖列表中选中的条目。

---

## 搜索选项

![搜索选项](../assets/cap-zh-Hans-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

输入搜索条件，然后按 **搜索** 按钮或 <kbd>ENTER</kbd> 键。只列出满足所有已勾选条件的晶体。

### Name

针对晶体名称的自由文本匹配（部分匹配，不区分大小写）。

### 元素 {#element}

按 **周期表** 按钮以打开元素选择器。每单击一次元素按钮，就切换到下一个状态：

- **可包含可不包含**（默认 — 黄色）
- **必须包含**（蓝色）
- **必须排除**（红色）

晶体必须包含所有 *必须包含* 的元素，且不含任何 *必须排除* 的元素；启用 **元素** 条件时，没有原子数据的条目会被排除。顶部的三个按钮可一键将所有元素设为同一状态。

### 参考文献

针对出版物元数据的自由文本匹配（部分匹配，不区分大小写）：论文标题、期刊名称和作者列表。

### 晶系

将搜索限制为特定晶系（cubic、tetragonal、orthorhombic、hexagonal、trigonal、monoclinic、triclinic）。第一项 *Unknown* 不施加任何限制。

### 晶胞参数搜索

![晶胞参数搜索](../assets/cap-zh-Hans-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

输入目标点阵常数 *a*、*b*、*c*（Å）和 *α*、*β*、*γ*（°）以及可接受的误差：*a*、*b*、*c* 共用一个相对容差（±%），三个角度共用一个绝对容差（±°）。值为 0 表示忽略该参数。

### 晶面间距

最多可输入三个 *d* 值（Å；勾选各项即可使用），每个值都带有相对容差（±%）。当输入的每个值都与该晶体的某个最强反射一致时（最多 16 个，按 λ = 1.54 Å 下的 X 射线粉末衍射强度排序），该晶体即为匹配。勾选 **忽略散射因子** 后，改为与晶胞所有几何上可能的 *d* 值（包括系统消光的反射）进行比较；仅已知衍射峰位置时很有用。

### 密度

按质量密度（g/cm³）在相对容差（±%）范围内进行筛选。

---

## 另请参阅

- [主窗口](0-main-window.md)
- [对称性信息](2-symmetry-information.md)
- [射束相互作用](3-beam-interaction.md)
- [结构查看器](5-structure-viewer.md)
