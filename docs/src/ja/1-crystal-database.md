# 結晶データベース

**結晶データベース** では、次の 2 つのデータベースから結晶構造を検索・インポートできます。**AMCSD** と **COD** のチェックボックスで検索対象を選びます（両方も可）。

- **AMCSD** : 内蔵の [American Mineralogist Crystal Structure Database](https://www.rruff.net/)（約22,000件）。
- **COD** : [Crystallography Open Database](https://www.crystallography.net/cod/)。インストーラーには含まれず、初めて選択したときに自動的にダウンロードされます。サーバーのファイルの方が新しい場合は、自動で再ダウンロードします。

使用する際は、以下の文献を引用してください。

**AMCSD** を使用する場合：

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247–250.

**COD** を使用する場合：

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726–729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420–D427.

![結晶データベース](../assets/cap-ja-auto/FormCrystalDatabase.png)

---

## キーボード・マウスショートカット

<kbd>F1</kbd> でこのページが開きます。検索欄で <kbd>ENTER</kbd> を押すと、**検索** ボタンと同じく検索を実行します。

→ ウィンドウ別のショートカット一覧は **[21. キーボード・マウスショートカット](21-shortcuts.md)** を参照。

---

## テーブル

![結晶テーブル](../assets/cap-ja-auto/FormCrystalDatabase.crystalDatabaseControl.png)

データベースの結晶のうち、検索条件に合うものが表示されます。行をクリックすると、メインウィンドウの **結晶情報** にその結晶のデータが読み込まれます。**結晶リスト** に新しく追加するには **リストへ追加** を、選択中の結晶を置き換えるには **選択中の結晶を置換** を押してください。

---

## 検索オプション

![検索オプション](../assets/cap-ja-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

条件を入力し、**検索** ボタンまたは <kbd>ENTER</kbd> キーを押します。チェックした条件をすべて満たす結晶が表示されます。

### 名前

結晶名のテキスト検索（部分一致、大文字・小文字の区別なし）。

### 元素

**周期表**ボタンで元素選択ウィンドウを開きます。各元素のボタンは、押すたびに次の順に切り替わります。

- **含んでも含まなくてもよい**（デフォルト・黄）
- **含める**（青）
- **除外する**（赤）

「含める」元素をすべて含み、「除外する」元素を一つも含まない結晶が残ります。原子情報が登録されていない結晶は、**元素** にチェックを入れると除外されます。上部の 3 つのボタンで、すべての元素を同じ状態に一括設定できます。

### 文献

論文タイトル・雑誌名・著者リストを対象としたテキスト検索（部分一致、大文字・小文字の区別なし）。

### 結晶系

特定の結晶系（立方・正方・直方（斜方）・六方・三方・単斜・三斜）に絞り込みます。先頭の項目 *Unknown* を選ぶと絞り込みません。

### 格子定数検索

![格子定数検索](../assets/cap-ja-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

目標の格子定数 *a*, *b*, *c*（Å）、*α*, *β*, *γ*（°）と許容誤差を入力します。許容誤差は *a*, *b*, *c* に共通の相対値（±%）と、角度に共通の絶対値（±°）です。値が 0 のパラメータは無視されます。

### d値

検索に使う欄にチェックを入れ、最大 3 つの *d* 値（Å）と、それぞれの相対許容誤差（±%）を入力します。入力した値のすべてが、各結晶の X 線粉末回折パターン（λ = 1.54 Å）で強度の大きい順に最大 16 本の回折線のどれかと許容誤差内で一致すれば、その結晶が表示されます。**散乱因子を無視** をチェックすると、単位胞から計算した幾何学的に可能なすべての *d* 値（消滅則で消える反射も含む）と比較します。回折ピークの位置しか分かっていない場合に有用です。

### 密度

質量密度 (g/cm³) と相対許容誤差（±%）で絞り込みます。

---

## 関連項目

- [メインウィンドウ](0-main-window.md)
- [対称性情報](2-symmetry-information.md)
- [ビーム相互作用](3-beam-interaction.md)
- [結晶構造ビューア](5-structure-viewer.md)
