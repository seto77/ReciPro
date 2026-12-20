# 付録 A4. 対称性と空間群

メインウィンドウの章 [2. 対称性情報](../../2-symmetry-information.md) はGUIの操作案内です。どのタブに何が表示され、どのボタンでどの模式図がコピーされるかを説明します。本付録では、表や図を読み解くために必要な **結晶学と群論の基礎** を説明します。まず、ヘルマン・モーガン記号の意味と、*International Tables for Crystallography*（ITA）Vol. A の様式に従った対称要素図・一般位置図の読み方を説明します。次に、**Group Relations...**（群の関係）ウィンドウの超群・部分群の表を読み解くために、*translationengleiche*、*klassengleiche*、共役類、ドメイン、双晶則などの用語を解説します。

![Symmetry Information](../../../assets/cap-ja-auto/FormSymmetryInformation.png)

> 上の画像は日本語表示ですが、模式図の記号は言語に依存しません。

「対称性情報」と「群の関係」の2つのウィンドウについて、次の順に説明します。

1. **[A4.1. 空間群記号と対称性模式図](symbols-and-diagrams.md)** — ヘルマン・モーガン記号・シェーンフリース記号・Hall記号、**群の性質**タブに表示される群論的分類（中心対称・Sohncke・共型 (シンモルフィック)・極性・算術結晶類・Patterson 対称、…）、**対称操作**タブの各対称操作の座標の変換式、Seitz 記号、対称操作の種類による表現、そして [対称性情報](../../2-symmetry-information.md) ウィンドウ下部の対称要素・一般位置模式図の図記号の約束事。
2. **[A4.2. 群・部分群の関係](group-subgroup-relations.md)** — *極大部分群* / *極小超群* とは何か、Hermann の *t*-/*k*- の区別、そして対称性情報の **Options**（オプション）パネルから開く **Group Relations...**（群の関係）ブラウザの各タブ（Diagram/Matrix/Orbit splitting/Domains & Twins/New reflections）の読み方。

A4.2 の群・部分群関係の説明では、A4.1 で紹介するヘルマン・モーガン記号、Seitz 記号、対称操作の名称を使います。例えば、画面の「3-fold rotation」は3回回転、「c-glide plane」は c 映進面、「screw axis」はらせん軸を表します。

---

## 対象範囲と出典

ReciProの内蔵データベースは、*International Tables for Crystallography* の **Volume A**（空間群対称性）と **Volume A1**（空間群の極大部分群）に収録された通りの230空間群タイプ（530通りの設定・原点選択を含む）を収録しています。本付録では、ReciPro で使う記号と模式図の読み方、空間群の関係を閲覧する方法を説明します。格子・点群・対称操作については、学部レベルの基礎知識を前提とします。ITA そのものに代わるものではなく、収録データの権威ある典拠は引き続きITAです（著作権の都合上ReciProはITAの表をそのまま複製できません。ある空間群タイプに対する原点・設定の一覧はReciPro独自の一覧として **Settings**（設定一覧）タブに表示されます）。

!!! note "Group Relations... は現在も開発が進行中の機能です"
    **Group Relations...**（群の関係）ブラウザ（A4.2）は、*translationengleiche*（t-）と *klassengleiche*（k-、*isomorphic*（同型）を含む）の部分群・超群を、あらかじめ用意された表からではなく空間群自身の対称操作から直接計算します。表示された各関係は、元の空間群の対称操作と照合して確認できます。同型部分群の列挙では、指数の上限の既定値は 4 で、最大 27 まで変更できます。その他の制限を含め、詳しくは A4.2 の「現在の制限」を参照してください。

---

## 関連項目

- [2. 対称性情報](../../2-symmetry-information.md) — 本付録が解説するGUIガイド。
- [A4.1. 空間群記号と対称性模式図](symbols-and-diagrams.md) · [A4.2. 群・部分群の関係](group-subgroup-relations.md)
- [Appendix A1. 座標系](../a1-coordinate-system/1-orientation.md)
- [Appendix A2. ビーム相互作用（固体物理的背景）](../a2-beam-interaction/index.md) — 空間群の反射条件（消滅則）が構造因子へどう反映されるか。
