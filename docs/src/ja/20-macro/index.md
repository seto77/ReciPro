---
title: マクロ
---

# マクロ

ReciPro は **IronPython** ベースのマクロ機能を搭載しており、結晶操作・回折シミュレーション・画像シミュレーションなどの操作をスクリプトで自動化できます。

![マクロエディタ](../../assets/cap-ja-auto/FormMacro.png)

上図は **サンプルを表示** をオンにして、組み込みのサンプルマクロを表示した状態です。

---

## キーボード・マウスショートカット

| ショートカット | 動作 |
|----------------|------|
| <kbd>F1</kbd> | このページのオンラインマニュアルを開く |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | 一覧で選択中のマクロに、エディタの内容を上書き保存（マクロ名が一致する場合） |
| <kbd>F10</kbd> | 1ステップ進める（ステップ実行中） |
| 組み込み関数のヘルプ一覧の行をダブルクリック | その関数のシグネチャをカーソル位置に挿入 |
| `.mcr` ファイルをウィンドウにドロップ | エディタに読み込み、マクロ一覧に追加する（ファイル名がマクロ名になる） |

→ 全ウィンドウの一覧は **[21. キーボード・マウスショートカット](../21-shortcuts.md)** を参照。

---

## 概要

- **言語**: Python 3 (IronPython 3.4)
- **保存先**: Windows レジストリ。次回起動時に復元されます
- **呼び出し**: メインウィンドウのメニュー **マクロ > 編集** でマクロエディタを開きます。一覧の各マクロは **マクロ** メニューの項目にもなり、選ぶと直接実行します

---

## エディタ画面

| 領域 | 用途 |
|------|------|
| **マクロリスト** (左) | 保存済みマクロの一覧。`Add` で新規追加、`Replace` で選択中のマクロを上書き、`Delete` で削除。↑ / ↓ ボタンで一覧の順序を変更。 |
| **名前フィールド** (上) | 編集中マクロの識別名。 |
| **File メニュー** | **Load file** で `.mcr` ファイル (UTF-8) を読み込んで一覧に追加、**Save file** でエディタの内容を `.mcr` ファイルに保存。 |
| **コード領域** (右) | Python コードエディタ。行番号の表示欄、オートインデント、入力候補ポップアップ付き。 |
| **組み込み関数のヘルプ一覧** (下) | ReciPro の組み込み関数・プロパティと、その説明 (Help) の一覧。 |
| **ステータスバー** (最下部) | 現在のキャレット位置を `Line N, Col M` で表示。 |
| **デバッグパネル** (Step 実行中のみ表示) | 現在の行におけるローカル変数一覧。 |

未保存の編集があると、タイトルバーに **`Macro*`** とアスタリスクが付きます。

### サンプルマクロ

左上の **サンプルを表示** をオンにすると、マクロ一覧が一時的に組み込みのサンプルマクロ（ループと条件分岐、回転と方位、結晶リストの走査、回折・画像シミュレーション、傾斜/エネルギーシリーズなど）に切り替わり、オフにすると元に戻ります。サンプルは読み取り専用ですが、コピーして使えます。

---

## 編集機能

- **オートインデント**: <kbd>ENTER</kbd> で改行すると、現在行のインデントが引き継がれます。行末が `:` の場合 (`def` / `if` / `for` など) は、さらに 1 段 (4 スペース) 追加されます。
- **スマート Backspace**: 行頭の空白の中で <kbd>BACKSPACE</kbd> を押すと、インデント 1 段 (4 スペース) をまとめて削除します。
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: キャレット位置で 1 段インデント / 逆インデントします。複数行を選択しているときは、全行に適用します。
- **入力候補ポップアップ**: 文字を入力すると、一致する関数名や Python の構文が表示され、ハイライトした候補の説明がツールチップに出ます。矢印キーで選択、<kbd>ENTER</kbd>/<kbd>TAB</kbd> で確定、<kbd>ESC</kbd> でキャンセル。

---

## マクロの実行

- **Run macro**: 最後までまとめて実行します。途中で停止することはできません。
- **Step by step**: 各行の実行前で停止し、デバッグパネルにその時点のローカル変数を表示します。<kbd>F10</kbd> または **Next step (F10)** ボタンで次の行へ進み、**Stop** ボタンで中断します。

---

## Python 言語サポート

**IronPython 3.4** で動くため、Python のすべての機能が使えるわけではありません。

### 自動的にインポートされるモジュール

- **`math`** : `math.sqrt(x)`、`math.sin(x)`、`math.pi`、`math.radians(deg)` などを、`import` なしで使えます。

### 使えるもの

- 制御構造: `if` / `elif` / `else`、`for`、`while`、`def`、`class`、`return`、`try` / `except` / `finally`、`pass`、`break`、`continue`、`lambda`
- リテラル: `True`、`False`、`None`
- 組み込み関数: `len`、`range`、`abs`、`min`、`max`、`sum`、`sorted`、`enumerate`、`zip`、`int`、`float`、`str`、`list`、`dict`、`tuple`、`type`、`isinstance`
- `math` 以外の標準ライブラリは、実行環境によって利用できないものがあります。

### 出力やファイル操作などの制約

- **`print()`** : マクロエディタでは、出力は画面に表示されません。変数の値は **Step by step** で実行してデバッグパネルで確認してください。コマンドラインの `/o`、[Named Pipe](3-external-control.md)、[AI アシスタント](4-ai-mcp.md#own-macros) から実行した場合は、出力を取得できます。
- **`input()`** : 標準入力がありません。
- **ファイル I/O** (`open`、`with open`) : 代わりに `ReciPro.File.*` の関数を使用してください。
- **C 拡張に依存するパッケージ**: `numpy`、`scipy`、`pandas`、`matplotlib` — IronPython では動きません。

---

## API へのアクセス

マクロ API の組み込みクラスは、**`ReciPro`** のフィールドとしてアクセスします:

```python
ReciPro.File.*         # ファイル I/O ヘルパー
ReciPro.Crystal.*      # 現在の結晶 (読み取り・生成・編集)
ReciPro.CrystalList.*  # 結晶リストの操作
ReciPro.Dir.*          # 結晶方位 (オイラー角、晶帯軸、回転)
ReciPro.DifSim.*       # 回折シミュレータ (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): スポット検出と方位同定
ReciPro.StructureViewer.*  # 画像と 3D モデルの出力 (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM シミュレーション
ReciPro.STEM.*         # STEM シミュレーション
ReciPro.Potential.*    # ポテンシャルシミュレーション
ReciPro.EBSD.*         # EBSD: 実測の像から方位を求める、像を計算する
ReciPro.ApiVersion     # マクロ API の版番号 (int)
ReciPro.Sleep(ms)      # 実行を一時停止 (ミリ秒)
```

入力候補を選ぶと `ReciPro.Class.Member` のように名前全体が挿入されるので、通常は `ReciPro.` を自分で入力する必要はありません。

詳細は [組み込み関数一覧](1-built-in-functions.md) を参照してください。

---

## エラー表示

エラーが発生すると、Python のトレースバックがダイアログに表示されます:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

エディタでは、エラー発生行が自動的に選択されます。構文エラーは、実行前に行番号付きで報告されます。

---

## 関連項目

- [組み込み関数一覧](1-built-in-functions.md)
- [マクロの使用例](2-examples.md)
- [外部制御 (コマンドライン / Named Pipe)](3-external-control.md)
- [AI からの計算 (MCP)](4-ai-mcp.md)
