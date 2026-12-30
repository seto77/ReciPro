# 対称性情報 (Symmetry Information)

**対称性情報** は、選択した結晶の空間群の詳細情報と、*International Tables for Crystallography* Vol. A の様式に沿った対称要素・一般位置の模式図を表示します。

![対称性情報](../assets/cap-ja-auto/FormSymmetryInformation.png)

ウィンドウは、空間群の情報（左上）、計算・表のタブ領域（右上）、2つの模式図（下部）から構成されます。

!!! tip "対称性の理論的背景 (Appendix A4)"
    空間群記号と模式図の読み方、**群の性質** タブの用語、**群の関係...** で確認できる群・部分群の関係は、**[Appendix A4. 対称性と空間群](appendix/a4-symmetry-space-groups/index.md)** で解説しています。

---

## キーボード・マウスショートカット

このウィンドウに特別なキー／マウスの組み合わせはありません。<kbd>F1</kbd> でこのマニュアルページが開きます。

→ ウィンドウ別のショートカット一覧は **[21. キーボード・マウスショートカット](21-shortcuts.md)** を参照。

---

## 空間群の情報

左上のパネルには、現在の空間群について以下が表示されます。

- **番号**（1〜230）と原点や結晶軸の設定を区別する枝番
- **結晶系**
- **点群** : ヘルマン・モーガン (HM) 記号とシェーンフリース (SF) 記号
- **空間群** : HM短縮記号・HM完全記号・SF記号・**Hall記号**

---

## 幾何計算

![幾何計算](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageGeometrics.png)

2つの結晶面の面指数 \((h_1, k_1, l_1)\),  \((h_2, k_2, l_2)\) と、2つの晶帯軸の方向指数 \([u_1, v_1, w_1]\),  \([u_2, v_2, w_2]\) を入力すると、以下の量が計算されます。長さは Å、角度は度で表示されます。

- 各面の面間隔／各方向指数に対応する格子ベクトルの長さ
- 2面間（または2軸間）の角度
- 面1の法線と軸1、面2の法線と軸2のなす角（軸が面内にあるとき 90°）
- **両面に平行な軸**（2 つの面の晶帯軸 [*uvw*]）と **両軸を含む面**（2 つの軸を含む面 (*hkl*)）。符号は [*uvw*] = (*h*₁*k*₁*l*₁) × (*h*₂*k*₂*l*₂)、(*hkl*) = [*u*₁*v*₁*w*₁] × [*u*₂*v*₂*w*₂] の向きです

---

## ワイコフ位置

![ワイコフ位置](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageWyckoff.png)

すべてのワイコフ位置について、**多重度**・**記号**（ワイコフ記号）・**サイト対称性**・**座標**（1行に最大4個。それ以上は次の行に続く）を一覧表示します。最初の位置（最大の多重度）が一般位置です。複合格子では、心付けの並進ベクトルが見出し行に表示されます。六方軸の R 格子では、正設定（obverse）の 3 つの並進 (0,0,0)+・(2/3,1/3,1/3)+・(1/3,2/3,2/3)+ です。

---

## 反射条件

![反射条件](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageConditions.png)

格子の心付け、らせん軸、映進面による反射条件を表示します。各行は **指数**（反射の種類。例: $hkl$, $h0l$, $00l$）・**条件**（例: $h+k=2n$）・**要素**（原因となる格子の心付けや対称要素）の3列です。条件が無い場合は *No Condition* と表示されます。

---

## 対称操作

![対称操作](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageOperations.png)

一般等価位置を生成するすべての対称操作（格子の心付けによる並進も含む）について、変換後の3つの座標、Seitz 記号、対称操作の種類（例: 「3-fold rotation」「c-glide plane」「screw axis」）を一覧表示します。**コピー (CIF)** で、全リストをCIFの `_space_group_symop_operation_xyz` ループとしてクリップボードにコピーできます。

→ この3通りの表記の読み方は **[Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#対称操作対称操作タブ)** を参照してください。

---

## 群の性質

![群の性質](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageProperties.png)

現在の空間群について、一般位置の多重度、点群の位数、中心対称性、極性、Sohncke 群・共型（シンモルフィック）空間群かどうか、鏡像関係にある空間群、結晶族、格子系、ブラベー型、算術結晶類、Patterson 対称性を表示します。さらに、焦電性・強誘電性、圧電性、第二高調波発生、旋光性がこの対称性のもとで許容されるかどうかを示します。

→ 各用語の意味は **[Appendix A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#群論的分類群の性質タブ)** を参照してください。

---

## 設定一覧

![設定一覧](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.panel2.tabControl.tabPageSettings.png)

現在の空間群と同じ国際空間群番号を持つ、原点や結晶軸の取り方が異なる設定を、HM 記号と Hall 記号とともに一覧表示します。現在の設定にはマークが付きます。行を選んでも結晶は変更されません。

---

## 対称要素・一般位置の模式図

![対称要素・一般位置の模式図](../assets/cap-ja-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

- **対称要素 (左)**: 回転軸・らせん軸、鏡映面・映進面、反転中心・回反点を、慣用の図記号で描画します。
    - 立方晶系の\(F\)格子に関しては、投影した単位胞の左上1/4のみを表示します（[付録 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md#symmetry-element-diagram) 参照）。
    - 対称要素は [結晶構造ビューア](5-structure-viewer.md) の3Dモデル上にも描画できます。

- **一般位置 (右)**: 一般等価位置を円（コンマ付きは鏡像）で表示し、投影軸方向の高さラベル（`+`、`−`、`½+`、…。[付録 A4.1](appendix/a4-symmetry-space-groups/symbols-and-diagrams.md) 参照）を付記します。
    - 一般等価位置の生成に使う点 $(x,y,z)$ は、**コピー** ボタンの右にある **a** / **b** / **c** の欄（範囲 −1〜1、刻み 0.01）で設定します。点群が変わるとその点群の既定値に戻ります。
    - 立方晶系では、3回回転によって互いに移り合う3つの一般等価位置を、補助線で結んで表示します。

コントロール（ウィンドウ下端の **オプション** パネルと、各模式図の上の **コピー** ボタン）:

- **投影方向**（`a` / `b` / `c`） : 投影する結晶軸を選択します。選択できるのは直方晶（斜方晶）の空間群のみです（既定 `c`）。単斜晶系では単斜軸（unique axis）、そのほかの晶系では `c` 軸が使われます。
- **コピー** : 各模式図を、**コピー形式** で選択した形式（ベクタ形式（EMF）／ビットマップ形式（BMP））でクリップボードにコピーします。emf は PowerPoint でグループ解除して編集できます。
- **群の関係...**（Group relations...） : 現在の空間群の極大部分群・極小超群を調べるウィンドウを開きます（[Appendix A4.2](appendix/a4-symmetry-space-groups/group-subgroup-relations.md)）。

---

## 関連項目

- [結晶データベース](1-crystal-database.md)
- [結晶構造ビューア](5-structure-viewer.md)
- [ステレオネット](6-stereonet.md)
- [回転ジオメトリ](4-rotation-geometry.md)
- [メインウィンドウ](0-main-window.md)
- [Appendix A4. 対称性と空間群](appendix/a4-symmetry-space-groups/index.md)
