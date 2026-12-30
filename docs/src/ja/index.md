# ReciPro マニュアル

<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## 概要
* ReciProは、様々な結晶学的計算や電子顕微鏡シミュレーションの機能を提供する、MITライセンスの無料ソフトウェアです。
* 2020年3月のGitHub公開以来、累計37,000回以上ダウンロードされ、多くの結晶学者・電子顕微鏡研究者に利用されています。

## 目的別に探す

| 目的 | 最初に読むページ | 次に使う主な機能 |
|------|------------------|------------------|
| 結晶を読み込んで方位を合わせたい | [メインウィンドウ](0-main-window.md) | [回転ジオメトリ](4-rotation-geometry.md)、[Appendix A1. 座標系](appendix/a1-coordinate-system/1-orientation.md) |
| 結晶構造を3Dで確認したい | [結晶構造ビューア](5-structure-viewer.md) | [対称性情報](2-symmetry-information.md) |
| SAED / XRD / PED / CBED を計算したい | [回折シミュレータ](7-diffraction-simulator/index.md) | [SAED](7-diffraction-simulator/1-saed-simulation.md)、[X線回折](7-diffraction-simulator/5-x-ray-neutron-diffraction.md)、[PED](7-diffraction-simulator/2-ped-simulation.md)、[CBED](7-diffraction-simulator/3-cbed-simulation.md) |
| HRTEM / STEM 像を計算したい | [HRTEM/STEMシミュレータ](9-hrtem-stem-simulator/index.md) | [HRTEM](9-hrtem-stem-simulator/1-hrtem-simulation.md)、[STEM](9-hrtem-stem-simulator/2-stem-simulation.md) |
| EBSDパターンを計算したい | [EBSDシミュレーション](12-ebsd-simulation.md) | [電子飛程](8-electron-trajectory.md)、[Appendix A3. EBSD の計算](appendix/a3-bloch-wave/ebsd.md) |
| 実測した回折像を指数付けしたい | [Spot ID v1](10-spot-id.md)、[Spot ID v2](11-spot-id-v2.md) | [回折シミュレータ](7-diffraction-simulator/index.md) |
| 動力学計算の式を確認したい | [Appendix A3. Bloch波法](appendix/a3-bloch-wave/index.md) | [動力学計算](appendix/a3-bloch-wave/calculation.md)、[CBED](appendix/a3-bloch-wave/cbed.md)、[STEM](appendix/a3-bloch-wave/stem.md)、[EBSD](appendix/a3-bloch-wave/ebsd.md) |
| 空間群記号や群・部分群の関係を理解したい | [2. 対称性情報](2-symmetry-information.md) | [Appendix A4. 対称性と空間群](appendix/a4-symmetry-space-groups/index.md)、[空間群記号と模式図](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md)、[群・部分群の関係](appendix/a4-symmetry-space-groups/group-subgroup-relations.md) |

## 主な機能
* **Full GUI** : 画面上のボタンやメニューから各機能を利用できます。結晶データはファイルのドラッグ＆ドロップでも読み込めます。
* **結晶リスト** : 複数の結晶をまとめて管理。
* **空間群データベース** : *International Tables for Crystallography* Vol. A の230の空間群と、軸や原点の設定の違いを含む530のHall記号について、対称要素、ワイコフ位置、消滅則を収録。対称要素と一般位置の模式図も描画できます（[対称性情報](2-symmetry-information.md)）。
* **原子情報** : H (1) 〜 Cf (98) の元素について、散乱因子（X線・電子線・中性子）、特性X線エネルギー、同位体比などを内蔵。
* **フレキシブルな結晶回転** : 晶帯軸・結晶面の指数やマウスドラッグで結晶方位を設定でき、各シミュレーションウィンドウに反映されます。六方晶系と六方軸の三方晶系では、ミラー・ブラベー指数（4指数 *hkil*）表記に対応。
* **回折シミュレーション** : 運動学的・動力学的（ブロッホ波法）電子回折、X線回折（歳差カメラ・後方ラウエカメラを含む）、歳差電子回折(PED)、収束電子線回折(CBED)。回折図形とTEMホルダーの傾斜角の連動。
* **HRTEM / STEMシミュレーション** : 部分コヒーレンスモデルを含む高分解能TEM像、熱散漫散乱を含むSTEM像。
* **EBSDシミュレーション** : ブロッホ波法による全方位のマスターパターンを、モンテカルロ法で求めた後方散乱電子の分布で重み付けし、検出器面に投影します。実測パターンの指数付け（Radon 探索・辞書探索）と検出器配置の自動較正にも対応します（[EBSDシミュレーション](12-ebsd-simulation.md)）。
* **電子飛程** : モンテカルロ法による試料内の電子の軌跡（[電子飛程](8-electron-trajectory.md)）。
* **スポット指数付け** : 実測した回折像からのスポットの検出・指数付け（[Spot ID v2](11-spot-id-v2.md)）と、入力したスポットの間隔と角度からの晶帯軸の検索（[Spot ID v1](10-spot-id.md)）。
* **マクロ** : Python構文のマクロによる操作の自動化（[マクロ](20-macro/index.md)）。
* **ライト／ダークテーマ**

## 動作環境

| 項目 | 最低要件 | 推奨環境 |
|------|---------|---------|
| OS | [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) が動作するWindows（ARM64版Windowsにも対応） | Windows 11 |
| GPU | OpenGL 1.3対応 | OpenGL 4.3対応のディスクリートGPU（独立GPU） |
| メモリ | — | 16 GB以上 |
| CPU | — | 8コア以上（動力学計算時） |

**Windows on ARM** : ネイティブARM64ビルドのポータブル版（`ReciPro-v.X_arm64.zip`）を[リリースページ](https://github.com/seto77/ReciPro/releases/latest)で試験的に公開しています。通常のx64版もエミュレーションで動作します。導入手順と制限は[トラブルシューティング](troubleshooting.md#windows-on-arm)を参照してください。

**macOS（非公式）** : 公式サポートはWindowsのみですが、**win-x64版**ポータブルZIPがWineラッパーを使って macOS（Apple Silicon）上で動作したという報告があります。手順と制約は[トラブルシューティング](troubleshooting.md#mac-linux)を参照してください。

## マニュアルの読み方

この GitHub Pages 版が最新のマニュアルです。画面左のナビゲーションから章を選ぶか、右上の検索で機能名やUIラベルを検索してください。旧PDF版も参照できます。

* **旧PDF（英語）:** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **旧PDF（日本語）:** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## クイックスタート
1. [Releases](https://github.com/seto77/ReciPro/releases/latest) からダウンロード・インストール。
2. 内蔵の結晶リスト（66 結晶）から結晶を選択。CIFファイルのインポートや [CSManager](https://github.com/seto77/CSManager) も利用可能。
3. 右側の機能パネルから、結晶構造ビューア、ステレオネット、回折シミュレータ、HRTEM/STEM シミュレータなどを開く。
4. マウスドラッグや晶帯軸・面指数の入力で結晶を回転。

## 引用文献
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## ライセンス
ReciProは [MITライセンス](https://github.com/seto77/ReciPro/blob/master/LICENSE.md) の下で配布されています。

同梱の内殻イオン化テーブル ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) と、ビーム相互作用ウィンドウの Temari の原子散乱因子テーブル ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) は、**このライセンスの対象外**です。どちらも、CC BY 4.0 で公開されているデータセットを ReciPro 用の形式に変換したものです。帰属表示の全文と他の同梱物は [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md) にあります。
