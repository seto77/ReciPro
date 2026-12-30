# ReciPro

[![最新リリース](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![マニュアル](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/ja/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | **日本語** | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | [Русский](README.ru.md) | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**結晶学と電子顕微鏡のための、無料・オープンソースの Windows ソフトウェアです。**

結晶を選んでマウスで回すと、3D の結晶構造、ステレオネット、回折図形がリアルタイムに追従します。同じ結晶から、SAED・CBED・HRTEM・STEM・STEM-EDX・EBSD を動力学理論（ブロッホ波法）でシミュレーションできます。実測した SAED パターンと EBSD パターンの指数付けもできます。

### [⬇ ダウンロード](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 マニュアル](https://seto77.github.io/ReciPro/ja/) &nbsp;·&nbsp; [🆕 更新履歴](https://seto77.github.io/ReciPro/ja/release-notes/) &nbsp;·&nbsp; [📝 引用](#引用)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="スピネルの結晶構造">](https://seto77.github.io/ReciPro/ja/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED パターンと菊池バンド">](https://seto77.github.io/ReciPro/ja/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED パターン">](https://seto77.github.io/ReciPro/ja/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **3D 結晶構造**<br>スピネル | **SAED + 菊池バンド**<br>スピネル [111] | **CBED**<br>シリコン [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="STEM-EDX の Al-K マップ">](https://seto77.github.io/ReciPro/ja/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD パターン">](https://seto77.github.io/ReciPro/ja/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="空間群の対称要素図">](https://seto77.github.io/ReciPro/ja/2-symmetry-information/) |
| **STEM-EDX マップ**<br>Al-K、スピネル [110] | **EBSD**<br>スピネル、20 kV | **空間群の図**<br>*P*4₂/*mnm* |

## 2026 年の新機能

* **AI アシスタントに計算を頼む**（試験的機能）。Claude、ChatGPT（Codex）、Google Antigravity に ReciPro を登録すると、「石英の [0001] 入射、200 kV の動力学 SAED パターンを、厚さ 10〜200 nm で計算して」のように、普段の言葉で頼めます。計算は手元の PC で行います。[設定方法](https://seto77.github.io/ReciPro/ja/20-macro/4-ai-mcp/)
* **実測 EBSD パターンの指数付け**。実測パターンを読み込んで結晶方位を探索し、検出器の配置を自動で較正して、動力学シミュレーションと比べられます。[EBSD](https://seto77.github.io/ReciPro/ja/12-ebsd-simulation/)
* **STEM-EDX の元素マップ**。K・L・M 殻のマップを STEM 像と一緒に計算します。低指数の晶帯軸入射では、新しい計算方法「行列共有」により、入射方向の間を補間せずに計算します。[STEM](https://seto77.github.io/ReciPro/ja/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI**（プレビュー）。結晶の傾きによる X 線収量の変化を原子サイトごとに計算し、添加元素がどのサイトに入っているかを調べる手がかりにできます。[ALCHEMI](https://seto77.github.io/ReciPro/ja/7-diffraction-simulator/4-alchemi-simulation/)
* **空間群の図と群–部分群の関係**。対称要素を *International Tables* Vol. A の形式や 3D の結晶構造の上に描けます。部分群と超群は Bärnighausen 型の系統図でたどれます。[対称性](https://seto77.github.io/ReciPro/ja/2-symmetry-information/)
* **使いやすさと図の書き出し**。11 言語の画面、ダークモード、Windows on Arm 用のパッケージに対応しました。図は SVG・PDF、3D モデルは 3MF・STL・GLB で書き出せます。

すべての変更点は [更新履歴](https://seto77.github.io/ReciPro/ja/release-notes/) にあります。

## できること

| 目的 | ReciPro の機能 |
|---|---|
| **結晶を探す** | 21,000 件以上の結晶構造（AMCSD）を同梱し、オフラインで検索できます。約 535,000 件の COD もダウンロードして使えます。CIF・AMC の読み込みにも対応しています。[データベース](https://seto77.github.io/ReciPro/ja/1-crystal-database/) |
| **構造を見る** | 原子・結合・配位多面体・格子面・晶癖・対称要素の 3D 表示と、回転動画の作成。[結晶構造ビューア](https://seto77.github.io/ReciPro/ja/5-structure-viewer/) |
| **対称性を調べる** | 230 の空間群と 530 の設定。Wyckoff 位置、消滅則、軸設定の変換、部分群と超群。[対称性](https://seto77.github.io/ReciPro/ja/2-symmetry-information/) |
| **方位と面を投影する** | ウルフネットとシュミットネット、大円の描画、ベクトル形式での保存。[ステレオネット](https://seto77.github.io/ReciPro/ja/6-stereonet/) |
| **回折を計算する** | 電子線：SAED、プリセッション（PED）、CBED、LACBED、菊池バンド。X 線・中性子線：単結晶の回折図形とデバイリング。X 線のプリセッションカメラと背面反射ラウエ。[回折シミュレータ](https://seto77.github.io/ReciPro/ja/7-diffraction-simulator/) |
| **TEM・STEM 像を計算する** | HRTEM（線形・非線形（TCC）の結像モデル）、BF・ABF・LAADF・HAADF-STEM、STEM-EDX、厚さとデフォーカスのシリーズ。[HRTEM](https://seto77.github.io/ReciPro/ja/9-hrtem-stem-simulator/1-hrtem-simulation/)、[STEM](https://seto77.github.io/ReciPro/ja/9-hrtem-stem-simulator/2-stem-simulation/) |
| **SEM の信号を計算する** | 後方散乱電子のモンテカルロ計算で重み付けした EBSD パターンと、電子の飛跡。[EBSD](https://seto77.github.io/ReciPro/ja/12-ebsd-simulation/)、[電子線飛程](https://seto77.github.io/ReciPro/ja/8-electron-trajectory/) |
| **実測パターンを指数付けする** | SAED 画像（TIFF、DM3/DM4 など）のスポットの自動検出とフィッティング。EBSD パターンの Radon 探索と辞書探索。[Spot ID](https://seto77.github.io/ReciPro/ja/11-spot-id-v2/)、[EBSD](https://seto77.github.io/ReciPro/ja/12-ebsd-simulation/) |
| **傾斜の計画を立てる** | 目的の晶帯軸を入射方向に合わせるための、ゴニオメータや 2 軸傾斜ホルダーの角度。[回転ジオメトリ](https://seto77.github.io/ReciPro/ja/4-rotation-geometry/) |
| **散乱のデータを調べる** | X 線・電子線・中性子線の散乱因子、吸収、蛍光、電子の阻止能。[ビーム相互作用](https://seto77.github.io/ReciPro/ja/3-beam-interaction/) |
| **自動化する** | Python 構文のマクロ。エディタ、コマンドライン、ほかのプログラムから実行できます。[マクロ](https://seto77.github.io/ReciPro/ja/20-macro/) |

初めての方は [マニュアル](https://seto77.github.io/ReciPro/ja/) からどうぞ。計算の理論は [ブロッホ波法の付録](https://seto77.github.io/ReciPro/ja/appendix/a3-bloch-wave/) で説明しています。[座標系](https://seto77.github.io/ReciPro/ja/appendix/a1-coordinate-system/1-orientation/) は右手系で、Thermo Fisher Scientific 社の EBSD ソフトウェアと互換です。

## インストール

| パッケージ | 対象 | 必要なもの |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | 通常はこちら | Windows と [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest)（ポータブル版） | インストールが制限された PC。展開すればそのまま動きます | Windows のみ |
| [**arm64** の MSI と ZIP](https://github.com/seto77/ReciPro/releases/latest)（試験的） | Windows on Arm | MSI：.NET Desktop Runtime 11.0（Arm64）、ZIP：Windows のみ |

* **Windows の警告が出たとき**：ダウンロード数の少ない新しいソフトウェアには、SmartScreen や Smart App Control が警告を出すことがあります。ReciPro は [公式のリリースページ](https://github.com/seto77/ReciPro/releases/latest) からだけ入手してください。x64 版にはデジタル署名があります。署名の確かめ方は [コード署名の方針](../../CODE_SIGNING.md) にあります。
* **macOS** は公式には対応していませんが、Apple Silicon の Mac で、x64 のポータブル版が Wine を使って動いたという報告があります。福島良氏（JAMSTEC）の [設定ガイド](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) と [トラブルシューティング](https://seto77.github.io/ReciPro/ja/troubleshooting/) をご覧ください。

## コード署名ポリシー

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Windows向けの無償のコード署名は [SignPath.io](https://about.signpath.io/) により、証明書は [SignPath Foundation](https://signpath.org/) により提供されています。

v.4.942以降、リリース成果物（*ReciPro-setup.msi* インストーラとポータブル版 *ReciPro.exe*）は、自動リリースパイプラインの一部としてWindows Authenticodeで署名されています。各署名リクエストは公開前にメンテナが確認し、手動で承認しています。署名の範囲、インストーラの検証方法、不審な成果物の報告方法を含む完全なポリシーは [CODE_SIGNING.md](../../CODE_SIGNING.md) をご覧ください。

## 引用

研究で ReciPro を使った場合は、次の論文を引用してください。

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139)（[PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf)）

STEM-EDX や ALCHEMI の結果を使った場合は、イオン化データセット（[doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)）も引用してください。GitHub の画面右側の **Cite this repository** からは、論文の書誌情報を BibTeX と APA の形式で取得できます。

ReciPro は 2002 年から開発を続けており、2020 年に GitHub で公開しました。これまでに 37,000 回以上ダウンロードされ、論文は 200 回以上引用されています（Dimensions、2026 年 12 月）。

## プライバシー

ReciPro は手元の PC で動きます。利用状況の収集はせず、データを外部へ送信しません。インターネットに接続するのは、アップデートを確認するときと、COD データベースを読み込むとき（未取得または更新がある場合にダウンロード）だけです。

AI 連携は、登録するまで動きません。利用すると、チャットの内容と ReciPro が返した結果は、通常、AI アシスタントの提供元へ送られます。既定では、自分の CIF ファイルの原子座標と、そこから計算した図や強度は AI アシスタントに返しません。[詳しい説明](https://seto77.github.io/ReciPro/ja/20-macro/4-ai-mcp/#own-crystals)

## 著者・ライセンス・データの出典

* 開発：[瀬戸雄介](https://yseto.net/en/home-e)、[大塚真弘](https://researchmap.jp/7000002999)。質問や不具合の報告は [Issues](https://github.com/seto77/ReciPro/issues) へお寄せください。
* ReciPro は [MIT ライセンス](../../LICENSE.md) で配布しています。
* イオン化テーブルと、原子散乱因子の 1 種類は [Temari](https://github.com/seto77/Temari) のデータです。ソフトウェアとは別に CC BY 4.0 で公開されています（[doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)、[doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)）。ReciPro には、詰め直しと再量子化をしたものを同梱しています。[第三者の著作物の表示](../../THIRD-PARTY-NOTICES.md) をご覧ください。
* 結晶データ：AMCSD（Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250）、COD（[Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690)、[2012](https://doi.org/10.1093/nar/gkr900)）。
