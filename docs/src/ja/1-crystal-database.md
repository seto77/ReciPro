# 結晶データベース

**結晶データベース** は、2つのデータソースから結晶構造を検索・インポートできます。**AMCSD** と **COD** のチェックボックスで、検索対象のデータベースを選びます。両方を選択することもできます。

- **AMCSD** : 内蔵の [American Mineralogist Crystal Structure Database](https://www.rruff.net/)（約21,000件）。
- **COD** : [Crystallography Open Database](https://www.crystallography.net/cod/)。データベースファイルの容量が大きいため、インストーラーには含まれていません。初めて COD を選択したときに自動的にダウンロードされます。サーバーのファイルの方が新しい場合は、読み込むときに自動で再ダウンロードします。

これらのデータベースを使用する際は、以下の文献を引用してください。

**AMCSD** を使用する場合：

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247–250.

**COD** を使用する場合：

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726–729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420–D427.

![結晶データベース](../assets/cap-ja-auto/FormCrystalDatabase.png)

---

## キーボード・マウスショートカット

このウィンドウでは、主にマウスのクリックで操作します。検索や結晶の選択に使う操作を以下に示します。

| ショートカット | 動作 |
|----------------|------|
| <kbd>F1</kbd> | このページのオンラインマニュアルを開く |
| 検索欄で <kbd>ENTER</kbd> | データベース検索を実行（**検索** ボタンと同じ） |
| 検索結果の表で行をクリック | その結晶をメインウィンドウへ読込 |
| **周期表** ポップアップで元素をクリック | クリックするたびに元素の検索条件を次の順に切り替える: *含んでも含まなくてもよい* → *含める* → *除外する* |

→ ウィンドウ別のショートカット一覧は **[21. キーボード・マウスショートカット](21-shortcuts.md)** を参照。

---

## テーブル

![結晶テーブル](../assets/cap-ja-auto/FormCrystalDatabase.crystalDatabaseControl.png)

データベースに含まれる結晶が表示されます。検索条件を入力している場合は、条件に合う結晶のみが表示されます。

表で結晶を選択すると、メインウィンドウの **結晶情報** にその結晶のデータが表示されます。**結晶リスト** に新しく追加するには **リストへ追加** を、選択中の結晶を置き換えるには **選択結晶と入れ替え** を押してください。

---

## 検索オプション

![検索オプション](../assets/cap-ja-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

検索条件を入力後、**検索**ボタンまたはEnterキーを押してください。

| 条件 | 説明 |
|------|------|
| **名前** | 結晶の名称 |
| **元素** | **周期表**ボタンで元素選択ウィンドウを開く。各元素のボタンを押すたびに「含んでも含まなくてもよい」「含める」「除外する」の順に切り替わる |
| **文献** | 論文名、雑誌名、著者名 |
| **結晶系** | 結晶系を選択 |
| **格子定数** | 格子定数と許容誤差 |
| **d値** | 強度の大きい回折ピークに対応する面間隔（d 値）と許容誤差 |
| **密度** | 密度と許容誤差 |

### 名前

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: SearchCrystalControl.cs:backgroundWorkerSearch_DoWork) -->
結晶名のテキスト検索。部分一致可、大文字・小文字は区別しません。チェックした検索条件をすべて満たす結晶が検索結果に表示されます。

### 元素

**周期表**ボタンで元素選択ウィンドウを開きます。各元素ボタンは押すたびに以下の3状態を切り替えます。

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormPeriodicTable.cs: NeutralColor=LightYellow, IncludeColor=LightBlue, ExcludeColor=LightCoral, button_Click) -->
- **含んでも含まなくてもよい**（デフォルト・黄）
- **含める**（青）
- **除外する**（赤）

「含める」元素をすべて含み、「除外する」元素を一つも含まない結晶が残ります。**元素** にチェックを入れると、原子情報が登録されていない結晶は検索結果から除外されます。

元素選択ウィンドウ上部の 3 つのボタンで、すべての元素に同じ検索条件を一括設定できます。

### 文献

論文タイトル・雑誌名・著者リストを対象としたテキスト検索（部分一致、大文字・小文字の区別なし）。

### 結晶系

特定の結晶系（立方・正方・直方（斜方）・六方・三方・単斜・三斜）に絞り込みます。先頭の項目 *Unknown* を選ぶと絞り込みません。

### 格子定数検索

![格子定数検索](../assets/cap-ja-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: SearchCrystalControl.cs:buttonSearch_Click/backgroundWorkerSearch_DoWork, SearchCrystalControl.resx numericBoxCell*.ToolTip/FooterText) -->
目標の格子定数 *a*, *b*, *c*（Å）、*α*, *β*, *γ*（°）と許容誤差を入力します。許容誤差は *a*, *b*, *c* に共通の相対値（±%）と、角度に共通の絶対値（±°）です。値が 0 のパラメータは無視されます。

### d値

<!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: SearchCrystalControl.cs:backgroundWorkerSearch_DoWork/calcDlist, CrystalMinimum.cs:d (強度上位 最大 16 本の d 値。Crystal.cs:GetDspacingList bestNum = 16)) -->
検索に使う欄にチェックを入れ、最大 3 つの *d* 値（Å）と、それぞれの相対許容誤差（±%）を入力します。通常は、各結晶の X 線粉末回折パターン（λ = 1.54 Å）で強度の大きい順に最大 16 本の回折線を比較対象とします。入力した *d* 値のすべてに対して、許容誤差の範囲内に対応する回折線があれば、その結晶が検索結果に表示されます。**散乱因子を無視** をチェックすると、単位胞から計算した幾何学的に可能なすべての *d* 値（消滅則で消える反射も含む）と比較します。実験で回折ピーク位置のみが分かっている場合に有用。

### 密度

質量密度 (g/cm³) と相対許容誤差（±%）で絞り込みます。

---

## 関連項目

- [メインウィンドウ](0-main-window.md)
- [対称性情報](2-symmetry-information.md)
- [ビーム相互作用](3-beam-interaction.md)
- [結晶構造ビューア](5-structure-viewer.md)
