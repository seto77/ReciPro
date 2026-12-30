# 故障排除

常见问题与解决方法。许多条目来自 [GitHub issue 跟踪器](https://github.com/seto77/ReciPro/issues) 上的提问和缺陷报告。

> **大多数问题只需更新到[最新版本](https://github.com/seto77/ReciPro/releases/latest)即可解决。**

---

## 启动与运行

### 症状：进程在运行，但没有出现窗口

**原因**：窗口在屏幕之外打开，通常发生在更换显示器或更改显示缩放之后。（Issues [#50](https://github.com/seto77/ReciPro/issues/50)、[#53](https://github.com/seto77/ReciPro/issues/53)、[#55](https://github.com/seto77/ReciPro/issues/55)）

**解决方法**：

1. 打开**任务管理器**。
2. 在进程列表中找到 **ReciPro**。
3. 右键单击它并选择**最大化**。

窗口将被带到主显示器上。**切换到**、**前置**和**最小化**都*无济于事*。

### 症状：ReciPro 无法启动、崩溃或在启动时挂起

**原因**：最常见的是 OpenGL 初始化失败，或设置值损坏。

**解决方法**（按顺序尝试）：

1. **禁用 OpenGL**：启动 ReciPro 时按住 **Ctrl** 键。
2. **重置设置**：如果 ReciPro 能启动，请选择 **选项 ▸ 退出时重置注册表设置（重启后生效）** 并重新启动；已注册的宏会保留。如果不能启动，请在注册表编辑器中删除键 `HKEY_CURRENT_USER\Software\Crystallography\ReciPro`。**这样也会删除已注册的宏。**
3. **干净重装**：卸载 ReciPro，删除以下文件夹（如果存在；`<user>` 为你的账户名），然后重新安装：
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **更新**到最新版本。

如果以上都无济于事，请连同你的 PC 详情（CPU、GPU、Windows 版本）一起[提交一个 issue](https://github.com/seto77/ReciPro/issues)。

---

## OpenGL 问题

### 症状：启动时黑屏或崩溃

**原因**：GPU 不兼容或远程桌面环境。

**解决方法**：

- 仅在本次启动时禁用 OpenGL：启动 ReciPro 时按住 **Ctrl**。
- 要在以后也保持禁用：勾选 **选项 ▸ 禁用全部 OpenGL 渲染（需要重启）**，然后重启 ReciPro。

禁用 OpenGL 期间，**结构查看器** 和 **旋转几何** 按钮不可用，主窗口的 3D 坐标轴和其他窗口的 3D 视图也不显示。

### 症状：集成或较旧的 GPU（Intel/AMD）无法渲染

**解决方法**：将 ReciPro 和 GPU 驱动程序更新到最新版本。（Issue [#2](https://github.com/seto77/ReciPro/issues/2)）

### 症状：渲染质量差

**解决方法**：更新 GPU 驱动程序。最低要求为 OpenGL 1.3；推荐使用支持 OpenGL 4.3 的独立 GPU（参见[系统要求](index.md)）。

---

## .NET 运行时

### 症状：应用程序无法启动

**原因**：未安装所需的 **.NET Desktop Runtime 11.0**（通过 MSI 安装 ReciPro 时）。（Issues [#43](https://github.com/seto77/ReciPro/issues/43)、[#49](https://github.com/seto77/ReciPro/issues/49)）

**解决方法**：从 <https://dotnet.microsoft.com/download/dotnet/11.0> 下载并安装（选择 **Desktop Runtime**，大多数 PC 选 x64）。

---

## 安装

### 症状：在没有管理员权限的情况下安装或卸载

**注意**：不需要管理员权限。快捷方式和每个用户的文件被放置在你自己的用户文件夹中（例如 `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` 和桌面）。（Issue [#38](https://github.com/seto77/ReciPro/issues/38)）

---

## 显示与布局

### 症状：按钮或面板被裁切 / 隐藏，或布局看起来已损坏

**解决方法**：更新到最新版本。（Issues [#56](https://github.com/seto77/ReciPro/issues/56)、[#59](https://github.com/seto77/ReciPro/issues/59)）

如果最新版本中仍有布局异常的窗口，以下做法可能使隐藏的控件显示出来。请在 [Issues](https://github.com/seto77/ReciPro/issues) 中报告，并注明窗口名称和显示缩放比例。

- 将 Windows **显示缩放设置为 100%**。
- **调整窗口大小**（例如在垂直方向缩小）。

---

## 动力学计算

### 症状：非常慢或内存不足

**原因**：布洛赫波过多或图像过大。

**解决方法**：

- 使用 **共享矩阵** 进行 STEM 模拟时，将 **角分辨率** 设为 **自动**；如不需要分布图，请取消勾选 **计算 EDX 分布图**。另外，请确认会聚半角、探测器外角和样品厚度没有超出需要
- 使用 **逐入射方向** 进行 STEM 模拟或进行 HRTEM 模拟时，减少 **衍射波** 的数量（先从少量开始，采用图像或强度不再变化时的数目；STEM 可能需要 1000 束以上）
- 进行 STEM 模拟时，减小 **尺寸 (宽×高)** 中设置的图像宽度和高度（像素数）。
- 关闭其他占用大量内存的应用程序

### 症状：HAADF-STEM 图像为黑色

**原因**：原子温度因子（B）被设置为零。

**解决方法**：TDS 强度需要非零的温度因子。请输入已知值（例如文献值）。若数值未知，试算时可使用 B ≈ 0.5 Å²。

---

## 衍射模拟器 {#diffraction-simulator}

### 症状：衍射图样为空白 / 什么都没有绘制

**原因**：通常是视图放大过度，或入射波能量超出范围。（Issue [#3](https://github.com/seto77/ReciPro/issues/3)）

**解决方法**：

- 在主绘图区域中 **右键单击**，或将鼠标滚轮向自己方向滚动，以缩小（参见 [21. 键盘和鼠标快捷键](21-shortcuts.md)）。
- 在右侧的 **波源** 面板中检查入射波能量：X 射线 ≈ 1–100 keV、电子 ≈ 10–1000 keV 为适宜值。

---

## 文件输入/输出

### 症状：CIF 文件无法加载

**解决方法**：

- 检查 CIF 文件是否格式良好（某些非标准的 CIF 扩展可能不受支持）
- 尝试将文件拖放到**晶体信息**区域

### 症状：dm3/dm4 文件无法加载，或出现 "unable to cast … 'System.Single' to 'System.Double'"

**解决方法**：更新到最新版本。如果文件仍无法加载，请[发送给我们](https://github.com/seto77/ReciPro/issues)，以便添加支持。（Issue [#15](https://github.com/seto77/ReciPro/issues/15)）

### 症状：dm3/dm4 文件显示的比例尺错误

**解决方法**：ReciPro 从嵌入的元数据读取校准。请在 Digital Micrograph 中核实；如果不正确，请在光学面板中手动设置像素大小，必要时还要设置相机长度。

---

## 常见问题

### 有 Mac（或 Linux）版本吗？ {#mac-linux}

没有官方的 Mac 或 Linux 版本。ReciPro 依赖 **.NET Desktop Runtime**，目前它仅在 Windows 上运行。（Issue [#12](https://github.com/seto77/ReciPro/issues/12)）

作为一条非官方途径，据报告，**win-x64 portable ZIP**（[发布页面](https://github.com/seto77/ReciPro/releases/latest)）借助 **Sikarugir** Wine 包装器结合 **Mesa3D** OpenGL 驱动程序，可在 macOS（Apple Silicon）上运行——无需 Windows 许可证或虚拟机。一位用户发布的设置指南可在 <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> 获取。此配置未获官方支持，也未经过完全验证。

**修复乱码符号（Å、上标、箭头）：** ReciPro 通常使用的 Windows 字体在 Wine 环境中缺失。安装以下字体后，ReciPro 会自动使用它们。

1. 下载 **DejaVu Sans** / **DejaVu Serif**，对于日语界面，还需下载 **Noto Sans CJK JP**（或 **Noto Sans JP**）。
2. 将 `.ttf`/`.otf` 文件复制到 Wine prefix 的字体文件夹中（Sikarugir 包装器内的 `…/drive_c/windows/Fonts/`），然后重新启动 ReciPro。（`winetricks` 也可以安装其中一些。）

**限制与展望：**

- **win-arm64** ZIP 在 Mac 上**无法**运行，即使是 Apple Silicon 也不行：当今的 macOS Wine 构建通过 Rosetta 2 执行 x86_64 Windows 二进制文件。
- Apple 正在逐步淘汰 Rosetta 2。macOS 27（2026 年秋季）被宣布为最后一个完整支持 Rosetta 2 的版本，因此此途径预计从 macOS 28（2027 年秋季）起将不再可用。

### ReciPro 能在 Windows on ARM（ARM64）上运行吗？ {#windows-on-arm}

可以——有两条途径：

- **原生 ARM64 软件包（实验性，推荐）**：便携版 `ReciPro-v.X_arm64.zip` 发布在[发布页面](https://github.com/seto77/ReciPro/releases/latest)上。将其解压到一个用户可写的文件夹并运行 `ReciPro.exe`（已包含 .NET Runtime）。如果 Windows 阻止了下载的 ZIP，请在解压*之前*右键单击它 → **属性** → 勾选**解除锁定** → **确定**（或在 PowerShell 中运行 `Unblock-File .\ReciPro-*arm64.zip`）。详情见随附的 `README-PORTABLE.txt`。
- **通过模拟运行 x64 版**：常规 MSI 安装版（需要 x64 版 .NET Desktop Runtime）和 win-x64 便携版 ZIP（已包含运行时）也可运行。计算量大时，运行速度低于原生版。（Issue [#47](https://github.com/seto77/ReciPro/issues/47)）

关于原生 ARM64 软件包的说明：

- 在具有代表性的验证案例中，动力学计算的结果在浮点容差范围内与 x64 版一致。
- 3D 视图明显慢于配备原生 OpenGL 驱动程序的电脑，因为 Windows on ARM 仅通过 Direct3D 12 转换层提供 OpenGL。在结构查看器中，请将 **透明模式** 保持为默认的 **Approximate (Z depth sorting, OpenGL 4.1+)**；**High quality (per-pixel linked list, OpenGL 4.3+)** 尤其慢。
- 若无法启动 3D 视图，请从 Microsoft Store 安装“OpenCL, OpenGL, and Vulkan Compatibility Pack”。

---

## 报告缺陷

请在 <https://github.com/seto77/ReciPro/issues> 报告问题，并注明 ReciPro 的版本号、重现问题的步骤，以及错误消息或屏幕截图。
