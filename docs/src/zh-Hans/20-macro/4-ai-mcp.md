---
title: 通过 AI 助手使用 ReciPro（MCP）
---

# 通过 AI 助手使用 ReciPro（MCP）— 预览版

将 ReciPro [注册](#register)到 Claude、ChatGPT 等 **AI 助手** 后，直接在对话中提出要求，就能查找晶体、计算衍射花样和电子显微像。例如：

> 请用 ReciPro 按动力学理论计算石英沿 [0001] 入射的 SAED 花样。加速电压为 200 kV，厚度从 10 到 200 nm，步长为 10 nm。请显示厚度为 200 nm 时的花样，以及衍射强度随厚度的变化。

![石英沿 [0001] 入射的 SAED 花样，厚度为 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![石英的衍射强度随厚度的变化](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

AI 助手会在后台启动 ReciPro，无需一直开着 ReciPro 窗口。计算不会沿用已打开的 ReciPro 窗口中的晶体和取向，请在对话中说明晶体名称和计算条件。

!!! warning "使用尚未发表的数据时请注意"
    计算在您的电脑上进行，但您在对话中输入的内容以及 ReciPro 返回给 AI 助手的结果通常会发送到云端。默认情况下，对于您自己的 CIF 文件，ReciPro 不会返回原子坐标、图像或强度。不过，AI 助手仍有可能直接读取您的文件，或从您允许运行的宏的输出中获得这些数据（[使用自己的晶体](#own-crystals)）。

!!! note "什么是 MCP？"
    模型上下文协议（Model Context Protocol，MCP）是一项开放标准，让 AI 助手能够调用其他软件的功能。ReciPro 的支持目前处于预览阶段，功能和操作方式可能会变化。

---

## 支持的 AI 助手

以下应用需与 ReciPro 安装在同一台 Windows 电脑上。

| 在 ReciPro 中的名称 | 应用 |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop 和 Claude Code（终端版和 VS Code 扩展）；若两者都已检测到，会一起注册。 |
| **ChatGPT/Codex** | ChatGPT 桌面应用和 Codex（终端版和 IDE 扩展）。在 ChatGPT 桌面应用中，选择 **Codex**，然后在 **Work in** 下选择 **This computer**。普通对话可能无法调用 ReciPro。 |
| **Google Antigravity** | Antigravity 应用、IDE 和终端版。 |

网页版和手机上的 AI 助手无法使用 ReciPro。对于其他能在您的电脑上启动 MCP 服务器的 AI 助手，可[手动注册](#manual)。

---

## 在 ReciPro 中注册 {#register}

1. 在 ReciPro 中打开 **选项(O) → AI 集成设置 (MCP)…**。
2. 退出要使用的 AI 助手。
3. 在该 AI 助手右侧按 **注册**。ReciPro 会立即更新设置文件，并在 **更改内容** 框中显示修改了哪些文件和哪些行。ReciPro 会在原文件夹中备份已有的设置文件。
4. 重新启动 AI 助手。

![AI 集成设置窗口](../../assets/mcp/setup-zh-Hans.png){ width="530" }

### 验证注册

请试试以下请求。若询问是否允许使用某个工具，请确认该工具属于 ReciPro 后再允许。

> 请用 ReciPro 查一下石英 (101) 面的晶面间距，并告诉我所用晶体的 AMCSD 编号。

晶面间距约为 3.34 Å，AMCSD 编号为 0006362。即使没有调用 ReciPro，AI 助手也可能知道这两个值，因此如果对话中能看到工具调用记录，请确认 `resolve_crystal` 和 `crystal_geometry` 均已运行。

??? info "更新或移除注册，以及窗口中的状态提示"

    - **更新 ReciPro 后**：只要 `ReciPro.exe` 的位置没变，就无需重新注册。若移动了便携版（ZIP）的文件夹，或解压到其他文件夹，请先退出 AI 助手，再从准备使用的 ReciPro 打开此窗口，按 **更新**，然后重新启动 AI 助手。
    - **移除注册**：先退出 AI 助手，再按 **移除**。计算结果、已导入的晶体和宏的运行权限都会保留。
    - **未找到设置**：先启动一次 AI 助手，再重新打开此窗口。
    - **仅部分应用已注册**：Claude Desktop 和 Claude Code 中只有一个注册了 ReciPro（见 **更改内容** 框）。
    - **名称已被占用**：已有另一个名为 `recipro` 的注册项。ReciPro 不会覆盖它，请检查 AI 助手的设置。
    - **多个设置文件**：ReciPro 找到了多个 Claude Desktop 设置文件。请在实际使用的文件中[手动注册 ReciPro](#manual)。
    - **无法安全编辑**：请检查设置文件的位置、格式和权限。ReciPro 不会修改设置。

---

## 可以做什么，怎样提问

| 任务 | 提问示例 |
|------|----------|
| 查找或统计晶体 | 请找一个在常温常压下测定的镁橄榄石结构。/ AMCSD 中有多少条记录含有 CO₃ 基团？ |
| 晶面间距、夹角和结构因子 | 硅的 (111) 面和 (220) 面的晶面间距和电子衍射结构因子各是多少？两者的法线夹角是多少？ |
| 标定实测衍射花样 | 硅的电子衍射花样中，有两个斑点对应的晶面间距分别为 3.14 Å 和 1.92 Å，以直射斑点为顶点的夹角为 90°。可能的晶带轴和斑点指数有哪些？ |
| 倾转样品台 | 请计算硅 [001] 的 SAED 图样。若该取向下两个倾角均为 0°，双倾样品台要倾转多少才能让 [103] 对准束轴？ |
| 粉末衍射峰 | 请列出石英在 2θ 为 20–60° 范围内的 X 射线粉末衍射峰（Cu Kα1）。 |
| 绘制极射赤平投影图 | 请以硅的 [001] 为中心，绘制标有 {111} 和 {110} 晶面极点的极射赤平投影图。 |
| 绘制菊池图 | 请绘制 200 kV 下硅 [110] 附近的菊池图，并标出附近的晶带轴。 |
| 电子衍射花样（SAED、CBED） | 请计算硅沿 [110] 入射的 CBED 花样，加速电压 200 kV，会聚半角 3 mrad，厚度 100 nm。 |
| STEM 像 | 请计算硅沿 [110] 入射的 HAADF 像和 BF 像。加速电压 200 kV，会聚半角 25 mrad，厚度从 10 到 40 nm，步长为 10 nm。 |
| HRTEM 像 | 请显示厚度为 20 nm 的硅沿 [110] 入射的 HRTEM 像。加速电压 200 kV，离焦量从 −80 到 −40 nm，步长为 10 nm。 |
| EBSD 花样 | 请计算硅在 20 kV 下的 EBSD 花样。样品向探测器倾斜 70°，表面为 (001) 面，[100] 指向下坡方向。 |
| 由实测 EBSD 花样求取向 | 请根据 EBSD 花样 C:\Users\me\Desktop\si.tif 求硅的取向。20 kV，样品倾斜 70°，每像素 0.05 mm，花样中心距左边 50%、距上边 30%，到探测器的距离为 15 mm。（[详情](#ebsd-image)） |
| SEM 中电子的穿透深度 | 15 kV 的电子束垂直入射到石英表面时，电子能穿透多深？ |
| 在 ReciPro 窗口中继续操作 | 请用刚才计算这幅 STEM 像的设置打开 ReciPro 的 STEM 模拟器。 |

还可以使用[自己的 CIF 文件](#own-crystals)和[自己的宏](#own-macros)。

### 计算条件

- 请一开始就说明加速电压、厚度、会聚半角等重要条件。其他条件采用 ReciPro 的默认值，或由 AI 助手选定。
- ReciPro 还会返回所用的计算条件，以及有关默认值和适用范围的**说明**。若对话中未显示这些信息，可以说“请列出这次计算的条件和说明”。
- 可用的晶体包括标准晶体（石英和硅）、随附的晶体结构数据库 **AMCSD** 中约 22,000 条记录以及您自己的 CIF 文件中的晶体。若需要特定结构，请提供 AMCSD 编号、空间群、温度或压力。

??? info "如何选择晶体记录，以及如何处理原子位移参数"

    - 对于同一物相的多条记录，按结构来自实测还是建模、温度和压力与要求值（未指定时为常温常压）的接近程度，以及是否有原子位移参数排序。缺失的温度和压力分别按 298 K 和 0 GPa 处理。默认最多返回五个候选。按名称指定标准晶体时，优先采用该晶体。
    - “石英”指右旋石英（AMCSD 0006362）。如需左旋晶体，请指定“左旋石英”。标准晶体“硅”采用 AMCSD 0012843 的结构，并使用 Flensburg 和 Stewart（1999）给出的 293 K 下的各向同性位移参数 B = 0.4691 Å²。直接指定 AMCSD 0012843 时不会补入该 B 值。
    - 缺少位移参数的位点按 B = 0（EBSD 为 0.5 Å²）计算，并在说明中注明。若所有已占据位点的位移参数都不为正，则无法计算探测器内半角大于或等于会聚半角的 STEM 像（如 HAADF 像）。内半角较小时，ReciPro 计算不含热漫散射的静态晶格像。

### 耗时较长的计算

视条件而定，STEM、CBED 和 EBSD 计算可能需要几分钟甚至更久。若没有看到结果，可以说“请等这次计算完成后，把结果和说明给我看”。关闭对话后计算仍会继续，之后可以说“列出 ReciPro 今天运行的计算”或“取消那次计算”。也可用最先收到的 `job_id` 获取结果。重启电脑会中断尚未完成的计算。

### 定量分析 {#quantitative}

- 为便于观察，图中的灰度和斑点大小经过调整。比较强度时，请使用[结果文件夹](#files)中保存的数值（CSV 文件和 NumPy 数组）。
- 每次只改变一个参数，检查所关注的强度变化是否足够小，能否满足分析要求。对于 STEM，请固定计算方法，改变角分辨率等设置（见 [STEM 的精度和适用范围](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)）。
- 确认晶体结构和原子位移参数适用于您的样品。

??? info "强度的定义"

    | 计算 | 强度 |
    |------|------|
    | SAED（动力学） | 入射波振幅为 1 时，出射面上各衍射波的强度 \|ψ~g~\|²。各厚度下的强度不单独归一化。 |
    | SAED（运动学） | 电子衍射结构因子模的平方 \|F~g~\|²，以及相对于整个计算范围内最强反射的强度。不按激发误差或厚度加权。 |
    | CBED | 入射波振幅为 1 时各入射方向的衍射强度。图中，重叠的衍射盘按强度相加（不计算干涉）。 |
    | STEM | 计算得到的、到达探测器的电子占入射电子的比例（弹性散射与热漫散射之和）。弹性散射部分和热漫散射部分也会分别返回。 |
    | HRTEM | 以无样品、无物镜光阑时的入射强度为基准的相对强度。 |
    | EBSD | 任意单位。 |

---

## 使用自己的晶体（CIF） {#own-crystals}

请提供电脑上 CIF 文件的完整路径（在文件资源管理器中右键单击文件，选择 **复制文件地址**）。对于尚未发表的数据，请避免将 CIF 文件作为附件上传到对话中。请助手调用 ReciPro 的 `import_input` 工具，并明确要求助手不要自行读取文件内容。

> 请用 ReciPro 读取 C:\Users\me\Desktop\sample.cif，计算沿 [110] 入射、加速电压为 200 kV、厚度为 50 nm 时的 SAED 花样。

按默认设置，AI 助手会收到化学式、空间群、晶胞参数等信息，**不会收到原子坐标、图像或强度**。要查看保存的图像，请自行打开[结果文件夹](#files)。对于 SAED、CBED、STEM 和 HRTEM，还可以说“请在 ReciPro 中打开”，将部分或全部设置传给模拟器，重新计算。

ReciPro 会在您的电脑上保留一份结构副本，下次对话中仍可使用。您可以说“列出已导入的晶体”或“删除这个晶体的副本”。删除副本后，原始 CIF 文件和结果文件夹（其中可能包含原文件路径和 `show_*.cif`）都会保留。若要用 `show_result` 打开此前用该晶体进行的计算，请重新导入同一 CIF 文件中的同一数据块。

??? info "可读取的 CIF 文件"

    - 无法读取网络上的文件或大于 8 MiB 的文件。
    - 若多个数据块都含有晶胞参数和原子位点，请指定数据块编号（`block_index`，1–1000）。从文件的第一个数据块开始计数，不含结构的数据块也要计入。
    - 文件中必须有可识别的空间群符号或完整的对称操作列表。仅有空间群编号还不够。
    - 若根据空间群调整了晶胞参数，或根据位点对称性对各向异性位移参数取了平均，ReciPro 会说明所做的处理。
    - 即使标为 Fe³⁺ 等离子，也一律采用中性原子的散射因子。

### 更改返回给 AI 助手的内容

若想让图像出现在对话中，或希望减少返回的信息，可创建设置文件。

| 设置 | AI 助手可获得的有关您自己晶体的信息 |
|------|--------------|
| `by_origin`（默认） | 化学式、空间群、晶胞参数、原子位点数、位移参数类型、缺少位移参数的位点数、部分计算条件，以及晶面间距、夹角、粉末衍射峰位等几何量。电子轨迹计算还会返回密度、平均原子序数等材料性质及模拟统计结果。不返回原子坐标、结构因子、图像或强度。 |
| `strict` | 晶体 ID、导入时间、原子位点数、有无位移参数、任务 ID、计算类型、提交时间、状态、耗时、错误代码和说明（若说明可能透露结构信息，则仅提示有此说明）。无法对自己的晶体使用晶面间距计算、指数标定、粉末衍射、极射赤平投影和电子轨迹等工具。 |
| `all` | 各工具可返回全部结果，视工具而定，可包括原子坐标、结构因子、图像、强度和原始 CIF 文件路径。对于 NumPy 数组和 `manifest.json`，`job_result` 仅提供文件路径。 |

!!! warning "`all` 也适用于以往的结果"
    此设置对同一 Windows 用户的所有 AI 助手和对话均有效，也适用于以前导入的晶体和已有的计算结果。即使选择 `strict`，仍可获取标准晶体和随附的 AMCSD 记录的计算结果，但[由实测 EBSD 花样求得的取向](#ebsd-image)除外。改回原设置也无法撤回已发送的信息。

??? info "如何创建设置文件"

    用记事本等文本编辑器创建以下文件（请确认文件名末尾没有 `.txt`）。如果文件已存在，只修改 `return_policy` 的值。从上表的三个值中选择一个（下面的示例使用返回信息最少的 `strict`）。下次调用 ReciPro 工具时设置即生效。

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    若文件不存在或只含 `{}`，ReciPro 使用 `by_origin`。若文件无法读取，或者 `return_policy` 拼写有误或取值无效，ReciPro 会为安全起见采用 `strict`。

此设置只决定 ReciPro 返回哪些内容。能打开您电脑上文件的 AI 助手也能直接读取 CIF 文件和计算结果。您在对话中输入的文件路径会原样发送，请先确认其中没有需要保密的用户名或样品名。

---

## 由实测 EBSD 花样求取向 {#ebsd-image}

ReciPro 将实测的 EBSD 花样与计算花样比较，找出吻合最好的晶体取向。请给出图像的完整路径和以下测量条件：

- 晶体物相、加速电压和样品倾角
- 探测器上每个像素的大小（探测器宽度 ÷ 图像宽度）
- 花样中心（从图像左边和上边量起）以及样品到探测器的距离。不同 EBSD 软件的定义不同，请一并告知软件名称
- 探测器屏不是竖直时的倾角（从水平面量起：竖直为 90°，屏面略朝上时小于 90°）
- 与从探测器看向样品的方向相比，图像是否左右翻转

图像应为单个晶粒的灰度图，格式为 TIFF（8、16 或 32 位）、PNG、BMP 或 JPEG（8 位），每边 64–2048 像素，不超过 32 MB。无需去除背景。探测器位置会与取向一起调整，左右方向和距离最多 4 mm，上下方向最多 13 mm。

| 结果 | 含义 |
|------|----------|
| `found` | 有一个取向明显比其他取向更吻合。 |
| `ambiguous` | 取向尚未确定。可能是另有取向几乎同样吻合（请比较 `comparison.png`、`comparison_2.png` 等），探测器位置到达了调整范围的边界（请检查花样中心、距离和像素大小），或吻合得不够明显，例如噪声大、菊池带太少或物相不对（请使用更大的图像范围，与其他可能的物相比较，或在 `indexed.png` 中确认晶带轴是否位于菊池带的交点上）。 |
| `not_found` | 没有明显吻合的取向。请检查物相、测量条件和图像质量。如果只使用了图像的一小部分，请扩大范围。 |

!!! warning "条件有误时也可能得到 `found`"
    仅凭一张花样，不一定能发现错误的物相（尤其是结构相近的物相）、错误的倾角或左右翻转。请另行确认这些条件。如果不能确定物相，请用同一张图像分别按每种可能的物相求取向，并比较残差（RMSE）：通常正确物相的残差最小，但差别可能很小。

默认设置下，AI 助手只会收到上表中的判定、最佳取向及其残差（RMSE）和探测器位置、图像的宽高像素数和所用的像素数，以及计算条件和说明；设为 `strict` 时，这些也不会返回。由于图像属于您，标准晶体和 AMCSD 记录也是如此。要比较图像，请打开[结果文件夹](#files)中的 `comparison.png` 和 `indexed.png`。该文件夹还会保留您的图像的像素值。

---

## 结果文件 {#files}

SAED、CBED、STEM、HRTEM、EBSD 和宏的结果保存在以下文件夹中以 `job_id` 命名的子文件夹里（可将路径粘贴到文件资源管理器的地址栏）。您也可以问“结果文件夹在哪里？”

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

极射赤平投影图、菊池图和电子轨迹图不会保存为文件。对您自己的 CIF 文件，采用 `by_origin` 时这些图也不会出现在对话中：请使用 ReciPro 中相应的模拟器。

??? info "文件夹中的文件"

    | 文件 | 内容 |
    |----------|------|
    | `pattern.png` | SAED、CBED 的衍射花样。若有多个厚度，显示最后一个厚度的花样 |
    | `thickness_curves.png` | 动力学 SAED 的强度随厚度变化的曲线，有多个厚度时生成。按整个序列中的最大强度排序，最多显示五组曲线。变化几乎相同的反射共用一条曲线，图例标出重合的反射数（如 ×6） |
    | `reflections.csv` | SAED 各反射的指数、晶面间距（nm）、倒易空间位置（nm⁻¹）和强度（动力学计算列出各厚度下的强度） |
    | `bright_field.png` | CBED 各厚度下的透射盘（000，明场） |
    | `disks.csv`、`disks.npy` | CBED 各衍射盘的平均强度和最大强度表，以及盘内各像素的强度（NumPy 数组，维度为 [厚度, 衍射盘, 行, 列]）。用 CSV 中从 0 开始的 `disk_index` 选取衍射盘。盘外像素为 `NaN` |
    | `haadf.png`（根据探测器为 `bf.png`、`abf.png` 或 `laadf.png`；自定义探测器角度等情况下为 `stem.png`） | STEM 各厚度和离焦量下的图像（同一张图中各子图共用灰度标尺） |
    | `components.png` | STEM 的总强度像、弹性散射像和热漫散射（TDS）像。取最后一个厚度和最接近 0 的离焦量（灰度标尺各自独立） |
    | `haadf.npy`（以探测器命名）、`series.csv` | STEM 图像的数值（NumPy 数组，维度为 [厚度, 离焦量, 分量, 行, 列]，分量依次为总强度、弹性散射和 TDS），以及平均值、最小值、最大值等图像统计量。`rms_contrast` 为总强度的标准差除以平均总强度。`tds_fraction` 为平均 TDS 强度除以平均总强度 |
    | `hrtem.png`、`hrtem.npy`、`images.csv` | HRTEM 像，灰度标尺各自独立（厚度和离焦量都变化时，行对应厚度，列对应离焦量；否则从左至右、从上至下排列），图像的数值（NumPy 数组，维度为 [厚度, 离焦量, 行, 列]），以及各图像的平均值、最小值、最大值和衬度 (max − min)/(max + min) |
    | `pattern.png`、`pattern_flattened.png`（多个取向时为 `pattern_1.png`、`pattern_1_flattened.png` 等，另有 `overview.png` 和 `overview_flattened.png`。默认只返回总览图，可按取向编号索取单张花样） | EBSD 模拟花样及经背景校正的花样 |
    | `patterns.npy`、`zone_axes.csv` | EBSD 背景校正前的强度（NumPy 数组，维度为 [取向, 行, 列]）及各花样中晶带轴的位置 |
    | `comparison.png`、`indexed.png`（其他候选取向为 `comparison_2.png` 等） | 由 EBSD 花样求取向：实测图像与拟合图像的对比，以及标有晶带轴的实测图像 |
    | `candidates.csv`、`measured.npy`、`fitted.npy`、`mask.npy` | 由 EBSD 花样求取向：候选取向表、实测图像、拟合图像（NumPy 数组，维度为 [候选, 行, 列]）和所用像素（1） |
    | `macro.mcr`、`macro_request.json`、`output.txt`、`stderr.txt`、`macro_error.txt`、`work\` | 实际运行的宏、宏的参数、`print()` 的输出、错误消息和宏保存的文件 |
    | `show_*.cif`、`show_*.mcr` | 在 ReciPro 中打开结果时使用的晶体和宏 |
    | `manifest.json` | 计算记录，包括 ReciPro 版本、请求的条件和实际使用的条件、强度等物理量的定义以及文件的哈希值 |
    | `error.json` | 计算失败时的错误信息 |

---

## 故障排查

| 现象 | 检查方法 |
|------|----------|
| AI 助手没有调用 ReciPro | 在请求中写明“请用 ReciPro”。若仍无效，请在 [AI 集成设置窗口](#register)中确认状态为 **已注册**，然后重新启动 AI 助手。 |
| 已注册 ReciPro，但无法计算 | 若 `ReciPro.exe` 已移到其他位置，请退出 AI 助手，再按 **更新**。 |
| 没有出现 ReciPro 窗口 | 这是正常现象，计算在后台进行。对于 SAED、CBED、STEM 和 HRTEM，可说“请在 ReciPro 中打开”来打开模拟器。 |
| 对话中没有显示我自己的晶体的图像 | 默认设置下，图像不会返回给 AI 助手（[使用自己的晶体](#own-crystals)）。 |
| 无法计算 HAADF-STEM 像 | 至少需要有一个已占据位点的位移参数为正。请查找另一条符合您条件的记录，或根据文献在 CIF 文件中补入数值，再重新导入。 |
| 计算迟迟没有开始 | 可能在等待（`queued`）同组的另一项计算完成（[工具列表](#tools)）。可以说“列出正在等待的计算”或“取消那次计算”。 |
| 第一次搜索很慢或失败 | 如果便携版位于 OneDrive 中（例如桌面上），请右键单击其文件夹，选择 **始终保留在此设备上**。 |
| 无法按 **注册**（便携版） | 将整个 ZIP 文件解压到非临时文件夹，从该文件夹启动 ReciPro。 |
| 无法更新 ReciPro（文件正在使用） | 等待计算结束，退出 AI 助手，再进行更新。 |
| 原因不明 | 请查看结果文件夹中的 `error.json`（如有）和 AI 助手的 MCP 日志。 |

---

## 让 AI 助手运行自己的宏 {#own-macros}

AI 助手也能运行您在[宏编辑器](index.md)中保存的宏。只有您允许的宏才能运行。

!!! warning "允许宏运行前请注意"
    - 宏以您的权限运行，可以读取、修改和删除文件。请先了解宏的内容，确认无论 AI 助手传入什么参数都能安全运行，再授予权限。
    - 即使采用 `strict`，AI 助手仍可获取获准运行的宏的名称和说明，以及参数的名称、类型、默认值和说明。采用 `by_origin` 或 `all` 时，含有 `# mcp-return: output` 的宏还会返回 `print()` 的输出，其中可能包含您自己晶体的信息。请勿在两者中包含机密信息。

1. 在 ReciPro 中选择 **宏(M) → 编辑器(E)** 打开宏编辑器。参照下面的示例，在宏开头写上说明，必要时再写上参数。输入不超过 200 个字符且不重复的名称，按 **Add**（修改列表中已有的宏时按 **Replace**）。
2. 打开 **选项(O) → AI 集成设置 (MCP)…**，按 **宏…**。
3. 在列表中选中一个宏，阅读其内容后勾选该宏。然后勾选 **允许 AI 运行下面勾选的宏**。无需重启 AI 助手。

授予的权限适用于所有已注册的 AI 助手。更改宏的名称或内容后，需要重新授权。要撤销权限，取消勾选即可（已在运行的宏会继续执行，请另行要求助手取消）。

??? example "示例：在晶体列表中查找具有指定晶面间距的晶体"

    对于每个晶体，宏找出晶面间距最接近指定值的晶面（指数为 −3 到 3）。跳过空间群禁戒的反射，不计算强度。**采用 `by_origin` 或 `all` 时，AI 助手会收到晶体名称、晶面指数以及晶面间距与指定值之差。**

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

    允许该宏运行后，可以这样问：

    > 请用我的 ReciPro 宏查一下，列表中哪些晶体有晶面间距为 2.355 ± 0.005 Å 的晶面？

??? info "宏开头的各行"

    以 `# mcp` 开头的各行必须位于其他所有语句之前。

    | 行 | 含义 |
    |----|------|
    | `# mcp: description` | 宏的功能说明（必需）。若有多行说明，后续各行也以 `# mcp:` 开头。 |
    | `# mcp-arg: name type default description` | 每个参数占一行。在宏中用 `mcp_args["name"]` 读取参数值。参数名最多 40 个字符，只能包含 ASCII 字母、数字和下划线，且不能以数字开头。最多 32 个参数。说明可省略。 |
    | `# mcp-return: output` | 允许 AI 助手接收 `print()` 的输出。若无此行或采用 `strict`，助手只能得知任务状态和宏是否运行成功。 |

    参数类型和默认值示例：`number`（数值）`3.34`、`integer`（整数）`5`、`boolean`（真或假）`true`、`string`（文本）`"Quartz"`

??? info "宏的运行方式和返回的内容"

    - **晶体列表和设置**：宏在新启动的 ReciPro 进程中运行，使用上次关闭 ReciPro 时的晶体列表和设置。宏对列表和设置所做的更改不会保存。
    - **试运行**：可先在宏编辑器中试运行（各参数采用默认值，不显示 `print()` 的输出）。
    - **输出长度**：`print()` 输出的前 1,000,000 个字符保存在本机。含有 `# mcp-return: output` 的宏运行成功时，最多将前 20,000 个字符传给 AI 助手。是否传递取决于获取结果时该宏的授权状态和 `return_policy`，对以前运行的宏也是如此。
    - **错误**：错误消息会保存在本机，不会传给 AI 助手。
    - **保存文件**：未指定完整路径时，文件保存在结果文件夹的 `work` 子文件夹中。请务必指定文件名，如 `ReciPro.File.SaveText(text, "result.txt")`。若弹出文件选择对话框，宏会一直等下去，无法继续。
    - **时间限制**：从执行该宏的 ReciPro 启动时算起，10 分钟（默认）后停止该宏。提交任务时，助手可将 `timeout_minutes` 设为 0.1 到 60 之间的值，但运行期间不能延长。宏即使中途停止，也可能已经修改了文件。
    - **撤销权限后**：运行过的宏的名称仍会保留在计算记录中。

---

## 手动注册 {#manual}

通常可直接[在 ReciPro 中注册](#register)。要使用其他 AI 助手，或希望自行管理设置，请按下表填写注册信息。

| 项目 | 值 |
|------|----------|
| 传输方式 | stdio |
| 命令 | `ReciPro.exe` 的完整路径。安装版为 `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`，便携版使用解压文件夹中的 `ReciPro.exe` |
| 参数 | `--mcp` |

??? info "各 AI 助手的设置示例"

    **Claude Code**（需安装终端版，在 PowerShell 中执行）

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex 和 ChatGPT 桌面应用**（需安装 Codex 终端版，在 PowerShell 中执行）

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop 和 Google Antigravity**（编辑设置文件）

    对于 Claude Desktop，通过 **Settings → Developer → Edit Config** 打开并编辑 `claude_desktop_config.json`。对于 Antigravity，编辑 `%USERPROFILE%\.gemini\config\mcp_config.json`。以下示例适用于新文件。若文件中已有 `mcpServers`，请在其中添加 `recipro` 项。将 `<you>` 换成您的用户名。在 JSON 中，`\` 要连写两次。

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

    保存文件，重新启动 AI 助手。

---

## 工具列表 {#tools}

AI 助手调用的 ReciPro 工具，以及它们的默认值和取值范围。通常无需记住工具名。

??? info "晶体检索、分析和绘图"

    | 工具 | 功能 |
    |------|----------|
    | `resolve_crystal` | 按名称、化学式或 AMCSD 编号（如 "amcsd:0000501"）查找晶体，返回其他工具所需的 `crystal_id`。石英和硅等部分晶体也可用日文名查找。若同一化学式对应多个物相（如 SiO₂），则分别返回各相的候选结构。 |
    | `search_crystals` | 按矿物名、元素、空间群、晶胞参数、密度、温度和压力、参考文献、晶面间距，以及根据原子坐标判断的结构（CO₃ 基团、SiO₄ 四面体等结构单元，硅酸盐的结构类型）筛选 AMCSD 记录，返回匹配数和列表。列表默认 50 条，最多 500 条（将 `limit` 设为 0 则只返回计数）。 |
    | `import_input` | 读取本机的 CIF 文件，返回 `crystal_id`。`list_imported_crystals` 列出已导入的晶体。 |
    | `forget_imported_crystal` | 删除导入的副本和 `crystal_structure` 写出的文件，已编辑或正在使用的文件除外。 |
    | `crystal_structure` | 返回晶胞、空间群和原子位点信息（坐标、占有率、Wyckoff 字母、位点对称性和位移参数），并将 `structure.cif` 和 `atoms.csv` 保存在 `%LOCALAPPDATA%\ReciPro\Mcp\structures\` 下。 |
    | `crystal_geometry` | 晶面 (hkl) 的晶面间距、布拉格角、消光规律、等价晶面和结构因子（电子和 X 射线），晶向 [uvw] 的重复周期和等价晶向，以及晶面和晶向之间的夹角与晶带轴。 |
    | `index_spot_pattern` | 根据同一零阶劳厄带中两个斑点对应的晶面间距（Å），以及以直射斑点为顶点测得的夹角（度），给出所指定晶体（最多八个）可能的晶带轴和斑点指数。指定多个晶体时，按与测量结果的吻合程度排序。 |
    | `holder_tilt` | 返回用双倾样品台将目标晶带轴转到束轴方向所需的 Tilt X 和 Tilt Y。可用已计算的衍射花样指定当前取向，也可提供两个已知指数的斑点的方位角（屏幕向右为 0°，逆时针为正）和当前倾转角。计算方法与 [TEM 样品台模拟](../7-diffraction-simulator/index.md)相同。候选包括劳厄等价的晶带轴和反方向（若只考虑指定方向，将 `include_equivalent` 设为 `false`）。`tilt_x_direction_deg` 表示增大 Tilt X 时电子束相对于晶体移动的方向，与旋转轴相差 90°。使用结果前，请核对样品台的倾转范围和方向，并确认衍射花样有无旋转或翻转。 |
    | `powder_pattern` | 粉末衍射峰（X 射线、中子、电子）的峰位、晶面间距、相对强度和多重性。强度按运动学理论计算。对于 X 射线，计入洛伦兹–偏振因子，默认还计入反常色散（若无法计算则略去，并在说明中注明）。 |
    | `stereonet` | 绘制晶面极点和晶向的投影图（Wulff 网为等角投影，Schmidt 网为等面积投影）。还可指定中心和朝上的方向，并添加等价晶面和晶带大圆。 |
    | `kikuchi_map` | 显示晶带轴周围的菊池带和附近晶带轴的位置。线条深浅取决于结构因子，并非实际的菊池带衬度。与实测花样匹配后，可将取向传给 `holder_tilt`。 |
    | `electron_trajectory` | 用蒙特卡罗法计算 SEM 样品中的电子轨迹（5–30 kV）。返回最大穿透深度、能量损失的深度和横向展宽、背散射电子到达深度的分布（第 50、90 和 95 百分位数），以及背散射系数和轨迹图。假设样品均匀、表面平整且足够厚，不考虑沟道效应。电子能量降至 2 keV 时停止跟踪，剩余能量不计入能量损失分布。背散射电子到达的最大深度与 EBSD 信息深度是不同的量。各次运行的结果会略有差异。 |

??? info "在后台运行的计算"

    厚度和离焦量（nm；离焦量为负表示欠焦）可指定为单个值，也可用起点、终点和正步长指定。序列包含两个端点，两者之差须为步长的整数倍。STEM 和 HRTEM 像为正方形，每边 8–512 像素，整个序列最多 4,194,304 个像素。

    | 工具 | 计算内容 | 主要默认值和取值范围 |
    |------|----------|----------|
    | `simulate_saed` | SAED 花样及强度随厚度的变化（布洛赫波法）。选择 `kinematical` 时，根据零阶劳厄带的结构因子计算运动学衍射花样 | 200 kV。动力学计算默认 240 束（`beams` 为 8–1000），厚度 50 nm，最多 1001 个厚度。运动学计算忽略束数和厚度，倒格矢长度上限默认为 10 nm⁻¹（`g_max_nm_inv` 为 1–50）。可用 `reflections` 选取最多 64 个反射用于表格和曲线 |
    | `simulate_cbed` | CBED 花样及各衍射盘的强度（布洛赫波法） | 200 kV，会聚半角 6 mrad，盘内分辨率 0.1 mrad/px，64 束（8–1000），厚度 50 nm。最多 41 个厚度，衍射盘直径为 2–600 像素，振幅数组的估计大小不得超过 2 GiB。实际入射方向间距见 `direction_spacing_mrad` |
    | `simulate_stem` | STEM 像（弹性散射 + 热漫散射），每次计算一个探测器的信号 | 200 kV，HAADF，会聚半角 25 mrad，角分辨率自动，无像差，厚度 20 nm，视场 2 nm，像素尺寸 0.01 nm。用 `detector` 选择 BF（0–5 mrad）、ABF（12–24 mrad）、LAADF（26–60 mrad）或 HAADF（80–250 mrad），或用 `detector_mrad` 自定义角度（0 ≤ 内角 < 外角 ≤ 1000 mrad），二者选一。用 `method` 指定[计算方法](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)（默认 `auto`）。`per_direction` 还可用 `beams` 指定束数（默认 80，范围 8–1000）。厚度最多取 21 个值，离焦量最多取 21 个值，总计最多 64 幅像。请在 STEM 窗口或通过宏计算 EDX 分布图。 |
    | `simulate_hrtem` | HRTEM 像，同时返回点分辨率和信息极限 | 200 kV，Cs 为 1 mm，Cc 为 1.4 mm，能量展宽 0.8 eV，物镜光阑半角 12 mrad，Scherzer 离焦，80 束（8–1000），厚度 20 nm，视场 2 nm，像素尺寸 0.01 nm。默认采用线性成像模型（`coherence_model` 可选 `linear` 或 `tcc`）。厚度最多取 21 个值，离焦量最多取 21 个值，总计最多 64 幅像 |
    | `simulate_ebsd` | EBSD 花样（方法与 [EBSD 模拟器](../12-ebsd-simulation.md)相同）。用平行于样品表面的晶面和指向下坡方向的晶向指定各取向 | 20 kV，样品倾角 −70°（符号与 EBSD 模拟器一致，对应 `electron_trajectory` 中的 +70°），主花样中每个方向 32 束（16–128），主花样 256 × 256 点（可选 128、256、384、512；EBSD 模拟器默认为 384），探测器 400 × 400 像素，入射电子 200 万个。每次最多 12 个取向 |
    | `fit_ebsd_orientation` | [与实测 EBSD 花样最吻合的晶体取向](#ebsd-image) | 20 kV，样品倾角 −70°，探测器倾角 90°（竖直），同时调整探测器位置（`refine_detector`），主花样中每个方向 32 束（16–128），主花样 384 × 384 点（可选 128、256、384、512），入射电子 200 万个。可用 `mask_circle` 将拟合限制在图像中的一个圆内 |
    | `run_saved_macro` | 运行[您已授权的宏](#own-macros)（可用 `list_saved_macros` 列出） | 时间限制 10 分钟（`timeout_minutes` 为 0.1–60） |

    计算分为三组，每组内逐个运行：（1）SAED 和 HRTEM，（2）CBED、STEM 和 EBSD，（3）宏。各组并行运行。等待和运行中的计算合计最多 32 项。

??? info "管理计算"

    | 工具 | 功能 |
    |------|----------|
    | `job_status` | 计算进度。默认最多等待 10 秒，让计算完成（`wait_s` 为 0–50 秒）。 |
    | `job_result` | 已完成计算的摘要、图像和表格。表格默认 200 行，每次调用最多 1000 行（其余用 `offset` 获取）。用 `artifact_id` 请求特定图像。 |
    | `job_list` | 保存在这台电脑上的计算，按时间从新到旧排列（默认 20 项，最多 100 项）。将 `state` 设为 `active`，则只列出未完成的计算。 |
    | `job_cancel` | 取消计算。`cancelling` 表示请求已受理，`cancelled` 表示任务已停止。 |
    | `show_result` | 用已完成计算的晶体和条件打开 ReciPro 对应的模拟器（SAED、CBED、STEM、HRTEM）。会重新计算，结果可能与保存的不同。动力学 SAED 采用序列中的最后一个厚度。HRTEM 在设置可准确传递时自动运行。对于 STEM，请按 **模拟**。对于 CBED，只传递晶体、取向和加速电压：请切换到会聚束照明，重新输入条件。关闭这个 ReciPro 窗口时，不保存设置和晶体列表（您编辑的宏会保存）。 |
    | `check_for_updates` | 检查 ReciPro 是否有新版本。不会下载或安装。 |

对于 SAED、CBED、STEM 和 HRTEM，`zone` 默认为 [001]。晶带轴指向观察者（+Z），电子沿 −Z 方向传播。采用六方晶轴描述的晶体（a = b，α = β = 90°，γ = 120°）也可用四指数 [UVTW]，其中 U + V + T = 0，例如 [0001]。`up_hkl` 和 SAED 的 `reflections` 均使用三指数。

---

## 另请参阅

- [20. 宏](index.md)
- [20.3. 外部控制（命令行和命名管道）](3-external-control.md)
- [7.1. SAED 模拟](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模拟](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. HRTEM 模拟](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. STEM 模拟](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. EBSD 模拟](../12-ebsd-simulation.md)
- [附录 A3.1. 动力学计算](../appendix/a3-bloch-wave/calculation.md)
