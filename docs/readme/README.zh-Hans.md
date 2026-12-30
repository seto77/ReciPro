# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/zh-Hans/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | **简体中文** | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**面向晶体学与电子显微学的免费开源 Windows 软件。**

选择一种晶体并用鼠标旋转，三维结构、极射赤平投影和衍射图样会实时联动。对于同一晶体，ReciPro 可按动力学理论（布洛赫波法）模拟 SAED、CBED、HRTEM、STEM、STEM-EDX 和 EBSD，也可以标定您拍摄的 SAED 和 EBSD 图样。

### [⬇ 下载](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 手册](https://seto77.github.io/ReciPro/zh-Hans/) &nbsp;·&nbsp; [🆕 版本说明](https://seto77.github.io/ReciPro/zh-Hans/release-notes/) &nbsp;·&nbsp; [📝 引用](#引用)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="三维结构">](https://seto77.github.io/ReciPro/zh-Hans/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + 菊池带">](https://seto77.github.io/ReciPro/zh-Hans/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/zh-Hans/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **三维结构**<br>尖晶石 | **SAED + 菊池带**<br>尖晶石 [111] | **CBED**<br>硅 [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX 元素分布图">](https://seto77.github.io/ReciPro/zh-Hans/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/zh-Hans/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="空间群图">](https://seto77.github.io/ReciPro/zh-Hans/2-symmetry-information/) |
| **STEM-EDX 元素分布图**<br>Al-K，尖晶石 [110] | **EBSD**<br>尖晶石，20 kV | **空间群图**<br>*P*4₂/*mnm* |

## 2026 年新功能

* **通过 AI 助手使用 ReciPro**（预览版）。将 ReciPro 注册到 Claude、ChatGPT (Codex) 或 Google Antigravity，然后用日常语言提出要求：*“计算石英沿 [0001] 方向、200 kV、厚度 10 至 200 nm 的动力学 SAED 图样。”* 计算在您的电脑上进行。[设置方法](https://seto77.github.io/ReciPro/zh-Hans/20-macro/4-ai-mcp/)
* **标定您自己的 EBSD 图样。** 读入实验图样，搜索取向，自动校准探测器几何，并与动力学模拟结果比较。[EBSD](https://seto77.github.io/ReciPro/zh-Hans/12-ebsd-simulation/)
* **STEM-EDX 元素分布图**，支持 K、L、M 壳层，与 STEM 像同时计算。沿低指数晶带轴，新的 STEM 计算方法（*共享矩阵*）无需在入射方向之间插值。[STEM](https://seto77.github.io/ReciPro/zh-Hans/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI**（预览版）。计算各原子位置的 X 射线产额随晶体倾转的变化，从而判断掺杂原子占据哪个位置。[ALCHEMI](https://seto77.github.io/ReciPro/zh-Hans/7-diffraction-simulator/4-alchemi-simulation/)
* **空间群图与群–子群关系。** 按 *International Tables* Vol. A 的样式绘制对称元素，或直接绘制在三维结构上；还可以用 Bärnighausen 树追溯子群和超群。[对称性](https://seto77.github.io/ReciPro/zh-Hans/2-symmetry-information/)
* **更易使用，更便于发表。** 支持 11 种语言、深色模式和 Windows on Arm 原生安装包；图形可输出为 SVG 和 PDF，三维模型可输出为 3MF、STL 和 GLB。

全部更新内容请参阅[版本说明](https://seto77.github.io/ReciPro/zh-Hans/release-notes/)。

## ReciPro 能做什么

| 目的 | ReciPro 提供的功能 |
|---|---|
| **查找晶体** | 内置 21,000 多个结构 (AMCSD)，可离线检索；另有约 535,000 个结构 (COD) 可选择下载；支持导入 CIF 和 AMC。[晶体数据库](https://seto77.github.io/ReciPro/zh-Hans/1-crystal-database/) |
| **查看结构** | 以三维方式显示原子、化学键、多面体、晶面、晶体外形和对称元素；可录制旋转视频。[结构查看器](https://seto77.github.io/ReciPro/zh-Hans/5-structure-viewer/) |
| **研究对称性** | 全部 230 个空间群的 530 种设置：Wyckoff 位置、消光规律、设置之间的转换、子群与超群。[对称性](https://seto77.github.io/ReciPro/zh-Hans/2-symmetry-information/) |
| **绘制方向和晶面** | 带大圆的吴氏网和施密特网，可输出为矢量图。[极射赤平投影](https://seto77.github.io/ReciPro/zh-Hans/6-stereonet/) |
| **模拟衍射** | 电子：SAED、旋进电子衍射 (PED)、CBED、LACBED、菊池带。X 射线和中子：单晶图样和德拜环；X 射线旋进照相和背反射劳厄法。[衍射模拟器](https://seto77.github.io/ReciPro/zh-Hans/7-diffraction-simulator/) |
| **模拟 TEM 和 STEM 像** | 线性或非线性 (TCC) 成像的 HRTEM；BF、ABF、LAADF、HAADF 等 STEM；STEM-EDX；厚度系列和欠焦系列。[HRTEM](https://seto77.github.io/ReciPro/zh-Hans/9-hrtem-stem-simulator/1-hrtem-simulation/)、[STEM](https://seto77.github.io/ReciPro/zh-Hans/9-hrtem-stem-simulator/2-stem-simulation/) |
| **模拟 SEM 信号** | 以蒙特卡罗法得到的背散射电子分布加权的 EBSD 图样；电子轨迹。[EBSD](https://seto77.github.io/ReciPro/zh-Hans/12-ebsd-simulation/)、[电子轨迹](https://seto77.github.io/ReciPro/zh-Hans/8-electron-trajectory/) |
| **标定实验图样** | 自动检测并拟合 SAED 图像（TIFF、DM3/DM4 等）中的衍射斑点；以 Radon 法或字典法标定 EBSD 图样。[Spot ID](https://seto77.github.io/ReciPro/zh-Hans/11-spot-id-v2/)、[EBSD](https://seto77.github.io/ReciPro/zh-Hans/12-ebsd-simulation/) |
| **规划倾转** | 计算使晶带轴与电子束平行所需的测角仪或双倾样品杆角度。[旋转几何](https://seto77.github.io/ReciPro/zh-Hans/4-rotation-geometry/) |
| **查阅散射数据** | X 射线、电子和中子的散射因子、吸收、荧光和阻止本领。[射束相互作用](https://seto77.github.io/ReciPro/zh-Hans/3-beam-interaction/) |
| **自动化** | 采用 Python 语法的宏，可从编辑器、命令行或其他程序运行。[宏](https://seto77.github.io/ReciPro/zh-Hans/20-macro/) |

初次使用 ReciPro？请从[手册](https://seto77.github.io/ReciPro/zh-Hans/)开始。模拟所用的公式见[布洛赫波法附录](https://seto77.github.io/ReciPro/zh-Hans/appendix/a3-bloch-wave/)。ReciPro 采用右手[坐标系](https://seto77.github.io/ReciPro/zh-Hans/appendix/a1-coordinate-system/1-orientation/)，与 Thermo Fisher Scientific 的 EBSD 软件兼容。

## 安装

| 安装包 | 适用对象 | 运行要求 |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | 大多数用户 | Windows 和 [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest)（便携版） | 无法安装软件的电脑：解压后即可运行 | 仅需 Windows |
| [**arm64**：MSI 和 ZIP](https://github.com/seto77/ReciPro/releases/latest)（实验性） | Windows on Arm | MSI：.NET Desktop Runtime 11.0 (Arm64)；ZIP：仅需 Windows |

* **Windows 显示警告？** 对于下载人数还不多的软件，SmartScreen 或 Smart App Control 可能会发出警告。请只从[官方发布页面](https://github.com/seto77/ReciPro/releases/latest)下载 ReciPro。x64 版带有数字签名，验证方法见[代码签名策略](../../CODE_SIGNING.md)。
* **macOS** 不在正式支持范围内，但有用户报告 x64 便携版 ZIP 可通过 Wine 在 Apple Silicon 上运行。请参阅 Ryo Fukushima (JAMSTEC) 的[指南](https://github.com/Ryo-fkushima/ReciPro_macOS_memo)和[故障排除](https://seto77.github.io/ReciPro/zh-Hans/troubleshooting/)。

## 代码签名策略

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Windows 平台的免费代码签名由 [SignPath.io](https://about.signpath.io/) 提供，证书由 [SignPath Foundation](https://signpath.org/) 颁发。

自 v.4.942 起，发布产物（*ReciPro-setup.msi* 安装程序与便携版 *ReciPro.exe*）会在自动化发布流程中使用 Windows Authenticode 签名，且每次签名请求都由维护者在发布前审核并手动批准。完整策略（包括签名范围、如何验证安装程序以及如何报告可疑产物）请参阅 [CODE_SIGNING.md](../../CODE_SIGNING.md)。

## 引用

如果您在研究中使用 ReciPro，请引用：

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

如果您使用 STEM-EDX 或 ALCHEMI 的结果，请同时引用电离数据集 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468))。侧边栏的 **Cite this repository** 提供该论文的 BibTeX 和 APA 格式。

ReciPro 自 2002 年开始开发，2020 年起在 GitHub 上公开。软件下载量已超过 37,000 次，论文被引用超过 200 次（Dimensions，2026 年 12 月）。

## 隐私

ReciPro 在您的电脑上运行，不含遥测功能，也不会上传您的任何数据。只有在您检查更新或读入 COD 数据库时才会连接互联网；如果本地没有该数据库或数据库已有更新，则会下载。

AI 集成在您注册之前不会启用。使用时，您的聊天内容和 ReciPro 返回的结果通常会发送给 AI 助手的提供商。对于您自己的 CIF 文件，ReciPro 默认不返回原子坐标，也不返回由其计算出的图像和强度。[详细说明](https://seto77.github.io/ReciPro/zh-Hans/20-macro/4-ai-mcp/#own-crystals)

## 作者、许可证与数据来源

* 由 [Yusuke Seto](https://yseto.net/en/home-e) 和 [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en) 开发。欢迎在 [Issues](https://github.com/seto77/ReciPro/issues) 中提问和报告错误。
* ReciPro 以 [MIT 许可证](../../LICENSE.md)发布。
* 电离数据表和其中一套原子散射因子来自 [Temari](https://github.com/seto77/Temari)，单独以 CC BY 4.0 许可发布 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415))。ReciPro 收录的是经过修改（重新打包和重新量化）的副本。请参阅[第三方声明](../../THIRD-PARTY-NOTICES.md)。
* 晶体数据：AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) 和 COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900))。
