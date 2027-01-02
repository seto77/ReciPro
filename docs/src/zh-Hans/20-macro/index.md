---
title: 宏
---

# 宏

ReciPro 内置了一个基于 **IronPython** 的宏系统，可通过脚本自动执行晶体操作、衍射模拟和图像模拟。

![宏编辑器](../../assets/cap-zh-Hans-auto/FormMacro.png)

上面的截图开启了 **显示示例**，因此显示出内置的示例宏。

---

## 键盘与鼠标快捷键

| 快捷键 | 操作 |
|----------|--------|
| <kbd>F1</kbd> | 打开在线手册的此页面 |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | 仅当名称栏与所选宏同名时，才将编辑器中的文本保存到该条目 |
| <kbd>F10</kbd> | 前进一步（单步执行期间） |
| 双击函数帮助列表中的某一行 | 在光标处插入该函数的签名 |
| 将 `.mcr` 文件拖放到窗口上 | 将其加载到编辑器中，并添加到宏列表（文件名即为宏名） |

→ 请参阅 **[21. 键盘与鼠标快捷键](../21-shortcuts.md)**，一览所有窗口的快捷键。

---

## 概述

- **语言**：Python 3（IronPython 3.4）
- **存储**：保存在 Windows 注册表中（在多次会话间保持）
- **访问方式**：主窗口菜单中的 **宏(M) > 编辑器(E)** 打开宏编辑器。列表中的每个宏也是 **宏(M)** 菜单中的一项；选择该项即可直接运行该宏

---

## 编辑器窗口

| 区域 | 用途 |
|------|---------|
| **宏列表**（左侧） | 已存储的宏。`Add` 追加一个新宏，`Replace` 覆盖所选的宏，`Delete` 将其删除。用 ↑ 和 ↓ 按钮调整宏的顺序。 |
| **名称字段**（顶部） | 正在编辑的宏的标识符。 |
| **File 菜单** | **Load file** 读取 `.mcr` 文件（UTF-8）并将其添加到列表；**Save file** 将编辑器中的文本写入 `.mcr` 文件。 |
| **代码区域**（右侧） | Python 代码编辑器，带有行号栏、自动缩进和语法帮助弹出框。 |
| **内置函数表**（底部） | ReciPro 的内置函数/属性，每项都附有帮助说明。 |
| **状态栏**（最底部） | 以 `Line N, Col M` 的形式显示当前光标位置。 |
| **调试面板**（单步执行期间可见） | 列出当前行的局部变量。 |

当存在未保存的修改时，标题栏会显示 **`Macro*`**（带星号）。

### 示例宏

开启 **显示示例**（左上角）会用内置的示例宏临时替换你的宏列表（循环与条件判断、旋转与取向、遍历晶体列表、衍射/图像模拟、倾斜/能量系列等）；关闭后会恢复你自己的宏。这些示例为只读，但可以复制。

---

## 编辑功能

- **自动缩进**：按下 <kbd>ENTER</kbd> 时，下一行以当前行的缩进开始。在以 `:` 结尾的行（`def`/`if`/`for`/等）之后，会再增加一级缩进（4 个空格）。
- **智能退格**：在前导空白内，<kbd>BACKSPACE</kbd> 会删除一整级缩进（4 个空格）。
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**：在光标处或对所有选中行插入 / 删除一级缩进。
- **自动补全**：在输入时，会弹出列表显示匹配的函数名和语言关键字，并以工具提示说明高亮的条目。方向键用于导航，<kbd>ENTER</kbd> 或 <kbd>TAB</kbd> 确认，<kbd>ESC</kbd> 取消。

---

## 运行宏

- **Run macro**：将代码执行到结束。运行无法中断。
- **Step by step**：在每一行之前暂停，并在调试面板中显示局部变量。使用 <kbd>F10</kbd> 或 **Next step (F10)** 按钮前进，或使用 **Stop** 中止。

---

## Python 语言支持

宏在 **IronPython 3.4** 上运行，因此并非所有 Python 特性都可用。

### 预先导入

- **`math`**：无需 `import` 即可使用 `math.sqrt(x)`、`math.sin(x)`、`math.pi`、`math.radians(deg)` 等。

### 可用

- 控制流：`if`/`elif`/`else`、`for`、`while`、`def`、`class`、`return`、`try`/`except`/`finally`、`pass`、`break`、`continue`、`lambda`
- 字面量：`True`、`False`、`None`
- 内置函数：`len`、`range`、`abs`、`min`、`max`、`sum`、`sorted`、`enumerate`、`zip`、`int`、`float`、`str`、`list`、`dict`、`tuple`、`type`、`isinstance`
- 除 `math` 以外的标准库模块是否可用取决于运行环境。

### 输出和文件

- **`print()`**：宏编辑器不显示输出。要查看变量值，请使用 **Step by step** 和调试面板。用命令行选项 `/o`、通过[命名管道](3-external-control.md)或由 [AI 助手](4-ai-mcp.md#own-macros)运行宏时，可以捕获输出。
- **文件读写**（`open`、`with open`）：请改用 `ReciPro.File.*` 函数。

### 不可用

- **`input()`**：没有标准输入。
- **C 扩展包**：`numpy`、`scipy`、`pandas`、`matplotlib` —— 与 IronPython 不兼容。

---

## API 访问

宏 API 的内置类都是 **`ReciPro`** 的字段：

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # 当前晶体：读取、创建、编辑
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2)：斑点检测与取向标定
ReciPro.StructureViewer.*  # 导出图像和三维模型 (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD：由实测花样求取向、计算花样
ReciPro.ApiVersion     # 宏 API 版本号 (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

自动补全弹出框会插入完整的 `ReciPro.Class.Member` 形式，因此你很少需要手动输入前缀。

完整的 API 参考请参阅 [20.1. 内置函数](1-built-in-functions.md)。

---

## 错误消息

当宏执行失败时，对话框会显示 Python 回溯：

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

编辑器会自动选中回溯中报告的行（最内层的栈帧）。语法错误会在执行开始之前报告，并附带行号。

---

## 另请参阅

- [20.1. 内置函数](1-built-in-functions.md)
- [20.2. 示例](2-examples.md)
- [20.3. 外部控制（命令行・命名管道）](3-external-control.md)
- [20.4. 通过 AI 助手使用 ReciPro（MCP）](4-ai-mcp.md)
