---
title: マクロ
---

# マクロ

ReciPro は **IronPython** ベースのマクロ機能を搭載しており、結晶操作・回折シミュレーション・画像シミュレーションなどの操作をスクリプトで自動化できます。

![マクロエディタ](../../assets/cap-ja-auto/FormMacro.png)

上図は **サンプルを表示** をオンにして組み込みのサンプルマクロを表示した状態です。左にマクロ一覧、右にコードエディタ、下に組み込み関数のヘルプ表が並びます。

---

## キーボード・マウスショートカット

| ショートカット | 動作 |
|----------------|------|
| <kbd>F1</kbd> | このページのオンラインマニュアルを開く |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | エディタの内容を選択中のマクロ一覧の項目に保存 |
| <kbd>F10</kbd> | 1ステップ進める（ステップ実行中） |
| 関数ヘルプ一覧の行をダブルクリック | その関数のシグネチャをカーソル位置に挿入 |
| `.mcr` ファイルをウィンドウにドロップ | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMacro.cs:ReadMacroFile) --> エディタに読み込み、マクロ一覧に追加する（ファイル名がマクロ名になる） |

**実行**・**ステップ**・**停止** はボタン操作です（キーボードショートカットなし）。

→ 全ウィンドウの一覧は **[21. キーボード・マウスショートカット](../21-shortcuts.md)** を参照。

---

## 概要

マクロは Python 構文で記述します。ReciPro が提供する組み込みクラス・関数を使って、GUI 操作と同等の操作をプログラム的に実行できます。

- **言語**: Python 3 (IronPython 3.4)
- **保存先**: Windows レジストリに圧縮保存 (セッション間で永続化) <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:Registry / FormMacro.cs:ZippedMacros) -->
- **呼び出し**: メインウィンドウのメニュー **マクロ > 編集** でマクロエディタを開きます。一覧の各マクロは **マクロ** メニューの項目としても登録され、選ぶとそのマクロを直接実行します <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:editorToolStripMenuItem_Click/SetMacroToMenu) -->

---

## エディタ画面

マクロエディタは次の領域で構成されています。

| 領域 | 用途 |
|------|------|
| **マクロリスト** (左) | 保存済みマクロの一覧。`Add` で新規追加、`Replace` で選択中を上書き、`Delete` で削除。Up/Down ボタンで順序を変更。 |
| **名前フィールド** (上) | 編集中マクロの識別名。 |
| **File メニュー** | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMacro.cs:loadToolStripMenuItem_Click/saveToolStripMenuItem_Click) --> **Load file** で `.mcr` ファイル (UTF-8) を読み込んで一覧に追加、**Save file** でエディタの内容を `.mcr` ファイルに保存。 |
| **コード領域** (右) | Python コードエディタ。行番号ガター、オートインデント、入力候補ポップアップ付き。 |
| **組み込み関数表** (下) | ReciPro が提供する組み込み関数・プロパティと、その説明 (Help) の一覧。コードを書く際のリファレンスになります。 |
| **ステータスバー** (最下部) | 現在のキャレット位置を `Line N, Col M` で表示。 |
| **デバッグパネル** (Step 実行中のみ表示) | 現在の行におけるローカル変数一覧。 |

未保存の編集があるとタイトルバーに **`Macro*`** とアスタリスクが表示され、Add / Replace / <kbd>CTRL</kbd>+<kbd>S</kbd> のいずれかで保存すると **`Macro`** に戻ります。

### サンプルマクロ

左上の **サンプルを表示** をオンにすると、ユーザーのマクロ一覧が一時的に組み込みのサンプルマクロ（基本的なループと条件分岐、数学関数、回転と方位の整合、結晶リストの走査、回折・画像シミュレーション、傾斜/エネルギーシリーズ、スポット情報など）に切り替わります。サンプルは読み取り専用で、現在の UI 言語に合わせて表示されます。学習やコピー元として使え、オフにすると元のユーザーマクロに戻ります。

---

## 編集機能

- **オートインデント**: <kbd>ENTER</kbd> キーで改行すると、現在行の先頭空白・タブがそのまま引き継がれます。さらに行末が `:` の場合 (`def` / `if` / `for` など) は自動的に 1 段 (4 スペース) 分のインデントが追加されます。
- **スマート Backspace**: 行頭の空白領域内で <kbd>BACKSPACE</kbd> を押すと、1 文字ではなくインデント 1 段 (4 スペース) をまとめて削除します。
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**:
  - 選択なし: キャレット位置で 1 段インデントを挿入・削除。
  - 複数行選択: 選択範囲全行に対してインデント・逆インデントを一括適用。
- **入力候補ポップアップ**: 文字を入力すると、マッチする関数名・Python 基本文法が候補としてポップアップ表示されます。矢印キーで選択、<kbd>ENTER</kbd>/<kbd>TAB</kbd> で確定、<kbd>ESC</kbd> でキャンセル。
- **ツールチップ**: 候補をハイライトすると、その関数・構文の説明がツールチップで表示されます。

### キーボードショートカット

| ショートカット | 動作 |
|----------------|------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | 現在のコードを選択中マクロに上書き保存 (インプレース) |
| <kbd>F10</kbd> | 次のステップへ進む (Step 実行中) |
| <kbd>ENTER</kbd> | オートインデント付きで改行 |
| <kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd> | インデント / 逆インデント |
| <kbd>BACKSPACE</kbd> | 行頭空白内ならインデント 1 段削除 |

---

## マクロの実行

実行モードは 2 種類あります:

- **Run macro**: 最後までまとめて実行。エラーが発生すると Python トレースバックを含むダイアログが出て、該当行が自動的に選択状態になります。
- **Step by step**: 各行の実行前で停止。デバッグパネルにその時点のローカル変数が表示されます。<kbd>F10</kbd> または **Next step (F10)** ボタンで次の行へ、**Stop** ボタンで実行中断。

**Stop** ボタンは Step モード専用です (IronPython は `CancellationToken` を尊重せず、また UI スレッド上で同期実行しているので、通常の Run macro 実行中の中断はできません)。

---

## Python 言語サポート

このマクロ環境は **IronPython 3.4** です。すべての Python 機能が有効というわけではありません。

### 事前 import 済み

- **`math`** モジュールは起動時に自動で import 済みです。`math.sqrt(x)`、`math.sin(x)`、`math.pi`、`math.radians(deg)` などをそのまま使えます。

### 使えるもの

- 制御構造: `if` / `elif` / `else`、`for`、`while`、`def`、`class`、`return`、`try` / `except` / `finally`、`pass`、`break`、`continue`、`lambda`
- リテラル: `True`、`False`、`None`
- 組み込み関数: `len`、`range`、`abs`、`min`、`max`、`sum`、`sorted`、`enumerate`、`zip`、`int`、`float`、`str`、`list`、`dict`、`tuple`、`type`、`isinstance`
- ピュア Python で書かれた標準ライブラリ: `random`、`datetime`、`time`、`re`、`json`、`itertools`、`functools`、`collections`

これらの基本文法は入力候補ポップアップにも登録されているので、最初の数文字を打てば候補が出てきます。

### 使えないもの

- **`print()`** : コンソールウィンドウが無いため出力先がありません。値を確認したいときは **Step by step** 実行でデバッグパネルを見てください。(例外: コマンドライン `/o` や [Named Pipe](3-external-control.md) など外部からの実行では `print()` 出力はキャプチャされて返却されます。)
- **`input()`** : 標準入力がありません。
- **ファイル I/O** (`open`、`with open`) : マクロからの直接ファイル操作は想定外です。代わりに `ReciPro.File.*` ヘルパーを使ってください。
- **C 拡張に依存するパッケージ**: `numpy`、`scipy`、`pandas`、`matplotlib` — IronPython では動きません。

---

## API へのアクセス

ReciPro のマクロ API はトップレベルの **`ReciPro`** という名前でまとめられています。組み込みクラスは `ReciPro` のフィールドとしてアクセスします:

```python
ReciPro.File.*         # ファイル I/O ヘルパー
ReciPro.Crystal.*      # 現在の結晶 (読み取り・生成・編集)
ReciPro.CrystalList.*  # 結晶リストの操作
ReciPro.Dir.*          # 結晶方位 (オイラー角、晶帯軸、回転)
ReciPro.DifSim.*       # 回折シミュレータ (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): スポット検出と方位同定
ReciPro.StructureViewer.*  # 結晶構造ビューア: 画像と 3D プリント模型の出力
ReciPro.HRTEM.*        # HRTEM シミュレーション
ReciPro.STEM.*         # STEM シミュレーション
ReciPro.Potential.*    # ポテンシャルシミュレーション
ReciPro.ApiVersion     # マクロ API の版番号 (int)
ReciPro.Sleep(ms)      # 実行を一時停止 (ミリ秒)
```

入力候補ポップアップは常に `ReciPro.Class.Member` の完全形で候補を出し、選択時も完全形を挿入するので、通常は `ReciPro.` を手で打つ必要はありません。

詳細は [組み込み関数一覧](1-built-in-functions.md) を参照してください。

---

## エラー表示

マクロ実行でエラーが発生すると、標準的な Python トレースバック形式のダイアログが表示されます:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

エディタはトレースバックの **最内側フレーム** (= 実際にエラーが起きた行) を自動的に選択状態にするので、すぐに修正できます。構文エラーも実行前に行番号付きで報告されます。

---

## 関連項目

- [組み込み関数一覧](1-built-in-functions.md)
- [マクロの使用例](2-examples.md)
- [外部制御 (コマンドライン / Named Pipe)](3-external-control.md)
- [AI からの計算 (MCP)](4-ai-mcp.md)
