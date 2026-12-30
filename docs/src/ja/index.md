# ReciPro マニュアル

<!-- 260623Ch: Shared demo movie for all localized top pages. -->
<div class="rp-demo-video" markdown="0">
  <video controls autoplay muted playsinline preload="metadata" aria-label="ReciPro demo movie">
    <source src="../assets/Recipro_Demo.mp4" type="video/mp4">
  </video>
</div>

## 概要
* ReciProは、MITライセンスで配布されている無料のソフトウェアです。様々な結晶学的計算や電子顕微鏡シミュレーション機能を提供します。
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
* **Full GUI** : 画面上のボタンやメニューから各機能を利用できます。結晶データはファイルをドラッグ＆ドロップして読み込むこともできます。
* **結晶リスト** : 複数の結晶をまとめて管理。結晶ごとにウィンドウを開く必要はありません。
* **空間群データベース** : *International Tables for Crystallography* Vol. A に掲載されている230の空間群と、軸や原点の設定の違いを含む530のHall記号を収録。対称要素、ワイコフ位置、消滅則を含みます。対称要素と一般位置を *International Tables* Vol. A 様式の模式図として描画できます（[対称性情報](2-symmetry-information.md) 参照）。
* **原子情報** : H (1) 〜 Cf (98) の元素について、散乱因子（X線・電子線・中性子）、特性X線エネルギー、同位体比などを内蔵。
* **フレキシブルな結晶回転** : 晶帯軸の方向指数や結晶面の面指数を指定して結晶方位を設定できます。マウスのドラッグで自由に回転させることもできます。六方晶系と六方軸を採用した三方晶系ではミラー・ブラベー指数（4指数 *hkil*）表記に対応。結晶方位の変更は、各シミュレーションウィンドウに反映されます。
* **回折シミュレーション** : 運動学的・動力学的（ブロッホ波法）電子回折、X線回折（歳差カメラ・後方ラウエカメラを含む）、歳差電子回折(PED)、収束電子線回折(CBED)。TEMホルダーシミュレーションで回折図形とホルダー傾斜角を連動。
* **HRTEM / STEMシミュレーション** : 部分コヒーレンスモデルを含む高分解能TEM像シミュレーション、熱散漫散乱を含むSTEMシミュレーション。
* **EBSDシミュレーション** : ブロッホ波法による動力学計算で、全方位のマスターパターンを求めます。これをモンテカルロ法で求めた後方散乱電子の分布に基づいて重み付けし、検出器面に投影します。マスターパターンは保存・読込できます。実測パターンは Radon 探索または辞書探索で指数付けでき、検出器配置の自動較正にも対応します（[EBSDシミュレーション](12-ebsd-simulation.md) 参照）。
* **電子飛程** : モンテカルロ法による試料内の電子の軌跡のシミュレーション（[電子飛程](8-electron-trajectory.md) 参照）。
* **スポット指数付け** : [Spot ID v2](11-spot-id-v2.md) は、実測した回折像からスポットを検出・フィッティングし、指数を付けます。[Spot ID v1](10-spot-id.md) は、入力したスポットの間隔と角度から晶帯軸の候補を探します。
* **マクロ** : Python構文のマクロによる操作の自動化（[マクロ](20-macro/index.md) 参照）。
* **ライト／ダークテーマ** : UIはライト／ダークのカラーモードを選択できます。

## 動作環境

以下は、v.4.952 以降の ReciPro の動作要件です。それより古い版では、必要な .NET Desktop Runtime が違います（v.4.910〜v.4.951 は 10.0、v.4.895〜v.4.909 は 9.0）。

| 項目 | 最低要件 | 推奨環境 |
|------|---------|---------|
| OS | [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) が動作するWindows（ARM64版Windowsにも対応） | Windows 11 |
| GPU | OpenGL 1.3対応 | OpenGL 4.3対応のディスクリートGPU（独立GPU） |
| メモリ | — | 16 GB以上 |
| CPU | — | 8コア以上（動力学計算時） |

**Windows on ARM（ネイティブ・試験的）** : ネイティブARM64ビルドのポータブル版（`ReciPro-v.X_arm64.zip`、.NET ランタイムを同梱しているため、別途インストールする必要はありません）を[リリースページ](https://github.com/seto77/ReciPro/releases/latest)で試験的に公開しています。通常のx64版もARM64版Windows内蔵のエミュレーションで動作します。導入手順と制限は[トラブルシューティング](troubleshooting.md#windows-on-arm)を参照してください。

**macOS（非公式）** : ReciProの公式サポートはWindowsのみですが、**win-x64版**ポータブルZIPをWineラッパーの Sikarugir と OpenGL互換ドライバ Mesa3D と組み合わせることで、macOS（Apple Silicon）上で動作したという報告があります。ユーザーによる導入手順が <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> で公開されています。なお、この方法は公式サポート外で、一部の記号（Å・上付き文字・矢印など）が文字化けする既知の問題があります。ARM64版ZIPは macOS + Wine では**動作しません**。また、現行の「x64版 + Rosetta 2」方式は macOS 28（2027年秋）以降は動作しなくなる見込みです — 詳細は[トラブルシューティング](troubleshooting.md#mac-linux)を参照してください。

## マニュアルの読み方

この GitHub Pages 版が最新のマニュアルです。画面左のナビゲーションから章を選ぶか、右上の検索で機能名やUIラベルを検索してください。以前のバージョンの ReciPro については、旧PDF版を参照できます。

* **旧PDF（英語）:** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(en).pdf>
* **旧PDF（日本語）:** <https://raw.githubusercontent.com/seto77/ReciPro/master/ReciPro/doc/ReciProManual(ja).pdf>

## クイックスタート
1. [Releases](https://github.com/seto77/ReciPro/releases/latest) からダウンロード・インストール。
2. <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: ReciPro/initial.xml (Crystal 66 件)) -->内蔵の結晶リスト（66 結晶）から結晶を選択。CIFファイルのインポートや [CSManager](https://github.com/seto77/CSManager) も利用可能。
3. 右側の機能パネルから、結晶構造ビューア、ステレオネット、回折シミュレータ、HRTEM/STEM シミュレータなどを開く。 <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.ja.resx toolStripButton*.Text) -->
4. マウスドラッグや晶帯軸・面指数の入力で結晶を回転。

## 引用文献
> Y. Seto and M. Ohtsuka, "ReciPro: free and open-source multipurpose crystallographic software integrating a crystal model database and viewer, diffraction and microscopy simulators, and diffraction data analysis tools," *J. Appl. Cryst.* **55**, 397–410 (2022). <https://doi.org/10.1107/S1600576722000139>

## ライセンス
ReciProは [MITライセンス](https://github.com/seto77/ReciPro/blob/master/LICENSE.md) の下で配布されています。

同梱の内殻イオン化テーブルは**このライセンスの対象外**です。CC BY 4.0 で公開されているデータセット ([DOI 10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)) を ReciPro 用の形式に変換したものです。ビーム相互作用ウィンドウで Temari を選択したときに使う原子散乱因子テーブルも、**このライセンスの対象外**です。このテーブルは、CC BY 4.0 で公開されている別のデータセット ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)) を ReciPro 用の形式に変換したものです。帰属表示の全文と他の同梱物は [THIRD-PARTY-NOTICES.md](https://github.com/seto77/ReciPro/blob/master/THIRD-PARTY-NOTICES.md) にあります。
