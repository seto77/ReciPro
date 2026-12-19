---
title: 从 AI 助手进行计算（MCP）
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# 从 AI 助手进行计算（MCP）— 预览版

`ReciPro.exe --mcp` 会把 ReciPro 作为 **MCP 服务器** 启动。MCP（Model Context Protocol）是 AI 助手调用外部工具的开放标准。注册一次之后，**Claude Code**、**Claude Desktop**、**Codex** 等助手就可以替您运行 ReciPro 的计算，并在对话中显示结果。

- 不需要打开 ReciPro 的窗口。助手会自行启动一个没有窗口的 ReciPro 进程，并在会话结束时关闭它。
- 目前是 **预览版**。可以处理晶体结构及其几何关系、斑点花样的指标化、双倾样品杆的角度、粉末衍射，以及 **SAED、CBED、STEM (BF, ABF, ADF) 和 HRTEM** 计算（Bloch 波法）。晶体可取自内置 **AMCSD** 数据库（约 22,000 条记录）和 **您自己的 CIF 文件**。工具列表见下表。

---

## 示例

用日常语言向助手提出请求，例如：

> 请显示石英沿 [0001]、200 kV 的动力学 SAED 花样，以及厚度从 10 到 200 nm 时强度的变化。

助手会查找晶体、开始计算、等待计算结束，然后显示两张图和一份摘要。计算本身大约需要 1 秒。

![石英沿 [0001] 的 SAED 花样](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![强度随厚度的变化](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- 在所有厚度下强度都相同的衍射（对称等价的衍射）画成一条曲线；标签显示有几条重合（例如 ×6）。
- 强度是振幅为 1 的入射波在出射面上的 |ψg|²，没有按厚度归一化。
- 助手还会转达 **说明（notes）**：使用了哪条记录和哪些条件，补充了哪些默认值。例如对于石英，除非您要求左旋石英，否则使用右旋石英。

---

## 在助手中注册 ReciPro

### 通过窗口注册

退出助手，在 ReciPro 中打开 **选项 → AI 集成设置 (MCP)…**，也可以运行 `ReciPro.exe --mcp-setup`。单击 **注册**，检查路径后单击 **应用**，然后重新启动助手。移动 ReciPro 后请选择 **更新**，如需取消没有其他设置的注册，请选择 **移除**。

### 手动注册

只需注册一次 `ReciPro.exe` 的路径和参数 `--mcp`。使用安装程序（MSI）安装时，路径为

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

使用便携版 ZIP 时，请使用解压后的文件夹。 如果该文件夹位于 OneDrive 中（例如桌面），请右键单击它并选择 **始终保留在此设备上**。否则，随附的晶体数据库可能只保存在云端，第一次查找晶体时可能要等待下载或失败。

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

打开 **Settings → Developer → Edit Config**，在 `claude_desktop_config.json` 的 `mcpServers` 中加入 ReciPro（把 `<you>` 换成您的用户名；在 JSON 中反斜杠要写两次）。然后重启 Claude Desktop。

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

其他 MCP 客户端也一样：命令是 `ReciPro.exe`，唯一的参数是 `--mcp`（stdio 传输）。

---

## 助手可以调用的工具

| 工具 | 作用 |
|------|------|
| `resolve_crystal` | 查找晶体并返回 `crystal_id`：标准晶体按名称查找（英文或日文，例如 "quartz"、"石英"），内置的整个 AMCSD 数据库（约 22,000 条记录）按英文矿物名（"corundum"）、化学式（"Mg2SiO4"）或记录编号（"amcsd:0000501"）查找。 |
| `search_crystals` | 对内置的 AMCSD 中符合条件的记录计数并列出。条件包括：化学式中的元素（全部包含、至少包含其中一种、不包含、只含这些）、矿物名的一部分、空间群或晶系、研究时的温度和压力，以及由原子坐标判定的基团（CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄，或中心原子周围一定距离内有一定数目的原子）。对预定义的基团还可以指定它是孤立的还是与其他基团共用氧（例如 PO₄ 与 P₂O₇ 的区别），对 SiO₄ 还可以指定由 Si 和四配位 Al 的网络（也可只用 Si 的网络）的连接方式确定的硅酸盐类别（岛状、组群状（包括双岛状）、环状、链状、层状、架状）；这一类别依据网络的几何，可能与 Strunz 等惯用分类不同。此外还可以按文献（作者、期刊、标题）中的词、发表年份、元素数、晶格常数（带容差，也可不论轴的顺序）、密度，以及面间距（d 值，与登记的强线比对，按吻合程度排序）筛选；`one_per_name` 把同名的记录合为 1 条。返回记录数和不同登记名称的数量（不是矿物种数），可用于“数据库中有多少碳酸盐”之类的问题；只要数目时设 `limit` = 0。用于计算时，把记录传给 `resolve_crystal`。在同一次调用中回答（使用基团的第一次搜索需要几秒）。 |
| `import_input` | 从您计算机上的 CIF 文件读取晶体结构（给出完整路径），并返回供其他工具使用的 `crystal_id`。关于该晶体返回哪些内容，由下面的隐私设置决定。 |
| `list_imported_crystals` | 列出从您自己的文件读取的晶体（包括以前的会话中读取的）及其 `crystal_id`（显示哪些内容取决于下方的隐私设置）。 |
| `forget_imported_crystal` | 删除 ReciPro 为以后的会话保留的这类晶体的副本。已计算的结果保留。 |
| `crystal_structure` | 返回晶胞、空间群和原子位置（坐标、占有率、Wyckoff 字母、位置对称性、位移参数），并将结构保存为 CIF 文件。 |
| `crystal_geometry` | 对晶面 (hkl) 和方向 [uvw] 返回晶面间距、布拉格角、禁止反射、等价的晶面和方向、结构因子（电子和 X 射线）、相互的夹角和晶带轴。以六方轴（a = b、γ = 120°）描述的晶体也可用四指数。立即回答。 |
| `index_spot_pattern` | 标定实测的斑点花样并为候选物相排序：由两个斑点的晶面间距及其夹角，为每个晶体返回带评分的候选晶带轴和斑点指数，并按几何吻合程度排列晶体。立即回答。 |
| `holder_tilt` | 双倾样品台的倾转指引：由当前花样中两个指数已知的斑点及其在屏幕上的方向（或 `simulate_saed` 的旋转矩阵）和当前倾角，返回使目标晶带轴（及其等价轴）沿电子束的 Tilt X 和 Tilt Y，并附最多两个用于确认到达的标志反射及其应出现的方向；不给目标时，按由近到远返回可到达的低指数晶带轴。样品台设置与 TEM 样品台模拟窗口一致。立即回答。 |
| `powder_pattern` | X 射线（CuKa1 等特征谱线、能量或波长）、中子或电子的粉末（多晶）衍射峰：在 2θ 或 d 的范围内返回晶面间距、2θ、相对强度、多重度以及构成各峰的反射。强度为运动学强度，X 射线含洛伦兹-偏振因子和反常色散。对于来自用户文件的晶体，除非设置为全部允许，只返回位置、指数和多重度。立即回答。 |
| `stereonet` | 极射赤面投影（极图网）。将面 (hkl) 的极点和方向 [uvw] 投影到 Wulff 网（等角，默认）或 Schmidt 网（等面积）上，返回图和坐标。可选择中心（方向或面法线；默认 [001]）和朝上的方向（默认为 c 轴在图面上的投影；中心沿 c 轴时为 b 轴）。可以加入等价的面和方向，以标准投影绘制指数上限以内的全部面（或方向），绘制晶带大圆（该晶带的面位于其上）和面的迹线，并显示另一半球的极点（空心符号）。还返回所指定极点之间的夹角。六方轴晶体也可用四指数指定和显示。立即回答。 |
| `kikuchi_map` | 晶带轴周围的菊池图。在从中心到各边中点最大 40° 的心射投影（面的迹线为直线，菊池带的两缘为曲线）上绘制菊池带（±g 的线对，宽 2θ_B）和附近的晶带轴，返回图、菊池带和晶带轴的几何，以及可传给 `holder_tilt` 的旋转矩阵。对每个晶带轴给出相对中心的角度和方向；与中心共有一个面时，还给出沿其倾转的菊池带。菊池带按运动学结构因子选择（也可只按晶格和空间群选择）；不计算实际菊池带的明暗（动力学）。六方轴晶体使用四指数表示。立即回答。 |
| `electron_trajectory` | SEM 中的电子轨迹（蒙特卡罗，与电子轨迹窗口相同的模型）。以 5–30 kV（默认 20）和 0–80°（默认 0）的倾斜，将电子（默认 5,000 个）射入具有晶体成分和密度的平整厚试样，按 50%、90%、95% 点返回穿透深度（每个电子的最深点）、能量损失的深度和横向范围（相互作用区）以及背散射电子（系数及 95% 区间、能量、到达的深度），并附轨迹图和用于比较的 Kanaya–Okayama 射程。由于使用随机抽样，每次运行的值会略有不同。立即回答（约一秒）。 |
| `simulate_saed` | 开始动力学 SAED 计算：晶带轴（三指数或四指数，例如 [0001]）、加速电压（默认 200 kV）、波束数（默认 240），以及一个厚度或一个系列（起点、终点、步长；最多 1001 点）。将 `model` 设为 `kinematical` 时，改为给出零阶劳厄带反射的结构因子平方（与厚度无关）。 |
| `simulate_cbed` | 开始动力学 CBED 计算（布洛赫波法，每个入射方向求解一次）：晶带轴、加速电压、会聚半角（默认 6 mrad）、衍射盘像素的角度步长（默认 0.1 mrad）、波束数（默认 64），以及一个厚度或一个系列（最多 41 点）。返回衍射花样、各厚度的 000 盘，以及所有衍射盘的数值。 |
| `simulate_stem` | 开始 STEM 像计算（布洛赫波法，弹性散射加热漫散射），探测器可选 BF、ABF、LAADF 或 HAADF（`detector`：0–5、12–24、26–60、80–250 mrad），也可指定任意角度（`detector_mrad`）。厚度和离焦量各自可以是序列，一次即可算出厚度–离焦图；还可指定 Cs、Cc 与能量展宽以及光源尺寸。默认值是一个带名称的预设（stem-261219）：HAADF、会聚角 25 mrad、理想校正探针、20 nm、视场 2 nm（像素 0.01 nm）。强度是到达探测器的入射电子的比例；BF 和 ABF 还给出无样品（真空）时的值。当整个探测器位于探针锥之外时（默认会聚角下的 LAADF 和 HAADF），会拒绝没有位移参数的记录；其他情况则按静态晶格计算并附注说明。`method` 选择[计算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)：`auto`（默认）、`shared_matrix`（用 `elastic_limit_mrad`（最大 250）和 `holz_layers` 决定基组）或 `per_direction`（用 `beams` 指定束数，默认 80）。 |
| `simulate_hrtem` | 开始 HRTEM 像计算（布洛赫波法的出射波，再加上物镜的球差、离焦、物镜光阑和部分相干；与 HRTEM 窗口相同的计算）。默认值是一个带名称的预设（hrtem-261211，基于窗口的光学默认值）：Cs 1 mm、Cc 1.4 mm、能量展宽 0.8 eV、物镜光阑 12 mrad、Scherzer 离焦、80 个波束、20 nm、视场 2 nm（像素 0.01 nm）。厚度和离焦各为一个值或一个序列，因此一次调用即可得到厚度 × 离焦的图（最多 64 张）。同时返回 Scherzer 离焦、点分辨率和信息极限。强度以入射束为 1。 |
| `job_status` | 报告计算的进度。 |
| `job_list` | 按从新到旧的顺序列出保存在本机上的计算，包括以前会话中的计算；也可以只列出排队中和运行中的计算。要查看下一页，请将 `offset` 设为已显示的计算总数。 |
| `job_cancel` | 取消计算。 |
| `job_result` | 返回已完成计算的图、摘要和表格。 |
| `show_result` | 在 ReciPro 自己的窗口中打开已完成的计算（SAED、CBED、STEM、HRTEM），保持其晶体、取向和条件，便于您查看并在那里继续。HRTEM 会立即计算；STEM 等待您按下 Simulate；CBED 只沿用晶体和取向。计算未规定的设置保持您上次使用的值；如果窗口无法准确接受某个值，窗口会提示。 |

请记下 `job_id`。正常断开连接后，排队中和运行中的计算仍在独立进程中继续。重新连接到同一结果目录后，可用该 ID 调用 `job_status`、`job_cancel` 或 `job_result`。每次查询均应用当前的 `return_policy`。若客户端同时强制终止计算进程，或计算机重新启动，请重新开始计算。如果忘记了 ID，可以让 AI 列出计算（`job_list`）。SAED 和 HRTEM 使用一个队列，CBED 和 STEM 使用另一个队列，每个队列一次只运行一个计算，因此耗时较长的 STEM 计算不会让 SAED 计算等待。排队中的计算会显示它在等待哪个计算，如不需要，可以取消那个计算。

**可用的晶体**：标准晶体石英（默认右旋；可要求左旋）和硅，以及内置 AMCSD 数据库的全部记录。一个物相有多条记录时，ReciPro 会推荐一条（在室温常压、或在您指定的温度或压力附近测得、带有位移参数的结构），并列出其他记录；像 SiO2 这样有多个物相的化学式，会按物相各返回一个候选供您选择。每个回答都附有记录（AMCSD 编号）、文献和条件。如果记录没有位移参数（Debye–Waller 因子），会告知计算使用 B = 0。您自己的晶体可用 `import_input` 从 CIF 文件读取（见下文）。

错误的输入不会被猜测补全：无效的晶带轴、不属于该晶带的“朝上”晶面、步长不能整除范围的厚度系列等，都会作为错误返回，并指出出错的字段和修改建议，助手可以据此更正。

---

## 您自己的晶体（CIF）与隐私

把 CIF 文件的完整路径告诉助手，例如：

> 读取 C:\Users\me\Desktop\sample.cif，并显示它沿 [110] 的 SAED 图样。

`import_input` 读取文件，并返回所有计算都接受的 `crystal_id`。不读取网络路径。如果文件有多个数据块，则使用含有晶胞和原子位置的那个，或由您指定。不使用原子类型中的电荷（如 Fe3+），所有原子都按中性计算。

ReciPro 会把读取的数据块副本保存在 `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`，因此 `crystal_id` 在以后的会话中也能使用，即使文件已被移动。请让助手列出它们（`list_imported_crystals`）或忘记其中一个（`forget_imported_crystal`）；删除该文件夹即全部忘记。

由您自己的文件计算的结果是**私有的**：ReciPro 把结果保存在您的计算机上，只向助手返回设置所允许的内容。该设置是 `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` 中的 `return_policy`（如果文件不存在，请创建）。助手无法更改它。

| `return_policy` | 助手收到的关于您自己晶体的内容 |
|------|--------------|
| `by_origin`（默认） | 化学式、空间群和晶胞，以及计算的条件和尺寸。不返回原子坐标、图、表格或强度。也返回仅由晶胞和空间群决定的几何（不含结构因子的 `crystal_geometry`、`index_spot_pattern`、`holder_tilt`、`stereonet`、不含图和强度的 `kikuchi_map`、不含强度的 `powder_pattern`）。也返回仅由成分和密度决定的 `electron_trajectory` 数值。 |
| `strict` | 仅 `crystal_id`、原子位置的数量、是否有位移参数，以及注释的代码。 |
| `all` | 全部，与公开晶体相同。 |

```json
{ "return_policy": "strict" }
```

无论哪种设置，每次计算的文件都保存在下面的结果文件夹中，您可以自己打开。

用您自己的文件进行的计算失败时，助手只收到错误代码（设置为 `all` 时除外）；完整的消息在任务文件夹的 `error.json` 中。`settings.json` 无法读取或含有未知的值时，使用 `strict`。

---

## 结果的保存位置

每次计算都保存在您电脑上的以下文件夹中：

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| 文件 | 内容 |
|------|------|
| `pattern.png` | 厚度系列中最后一个厚度的衍射花样 |
| `thickness_curves.png` | 强度随厚度的变化 |
| `reflections.csv` | 所有衍射在所有厚度下的表格：h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, 厚度, 强度 |
| `bright_field.png` | CBED：各厚度的 000（明场）盘 |
| `disks.csv`、`disks.npy` | CBED：所有衍射盘在所有厚度下的盘内平均强度；衍射盘全部像素的 NumPy 数组 |
| `haadf.png`（`bf.png`、`abf.png`、`laadf.png`；其他角度为 `stem.png`）、`components.png` | STEM：各厚度和离焦量的像（共用强度标尺）；总强度、弹性和 TDS 部分 |
| `haadf.npy`（命名方式相同）、`series.csv` | STEM：像的 NumPy 数组；各厚度和离焦量的平均值、最小值、最大值、衬度和 TDS 占比 |
| `hrtem.png`、`hrtem.npy`、`images.csv` | HRTEM：像（厚度和离焦都变化时，行为厚度，列为离焦）；像的 NumPy 数组 [厚度, 离焦, 行, 列]；各像的平均值、最小值、最大值和衬度 |
| `show_*.cif`, `show_*.mcr` | 由 `show_result` 写入：晶体，以及设置 ReciPro 窗口的宏 |
| `manifest.json` | 计算记录：ReciPro 版本、原生库、请求的条件与实际使用的条件、各量的定义，以及文件的哈希值 |

---

## 注意事项

- **发送给 AI 的内容**：ReciPro 返回的图、摘要和表格会传给助手的模型，而该模型通常运行在云端。对于由您自己的文件计算的结果，返回哪些内容由隐私设置决定（见上文）。
- **更新**：助手每次都启动注册路径下的 `ReciPro.exe`，因此更新 ReciPro 后，下一次会话就会使用新版本。由于文件可能正在使用中，请在更新前关闭助手的会话。如果移动了便携版的文件夹，请重新注册新路径。
- 计算逐个进行，并以低于正常的进程优先级运行，因此电脑的操作不容易变慢。
- 要确认注册，可以让助手列出 `recipro` 的工具。如果助手无法启动 ReciPro，请先检查路径；ReciPro 的消息会显示在客户端的 MCP 日志（stderr）中。

---

## 参见

- [20. 宏](index.md)
- [20.3. 外部控制（命令行和命名管道）](3-external-control.md)
- [7.1. SAED 模拟](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模拟](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM 模拟](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [附录 A3.1. 动力学计算](../appendix/a3-bloch-wave/calculation.md)
