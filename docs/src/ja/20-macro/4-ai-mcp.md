---
title: AI からの計算 (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# AI からの計算 (MCP) — プレビュー

`ReciPro.exe --mcp` で起動すると、ReciPro は **MCP サーバー** として動きます。MCP (Model Context Protocol) は、AI アシスタントが外部の道具を呼び出すための公開の規格です。一度登録しておけば、**Claude Code**・**Claude Desktop**・**Codex** などのアシスタントが ReciPro の計算を代わりに実行し、結果をチャットに示します。

- ReciPro の画面を開いておく必要はありません。アシスタントが画面の無い ReciPro を自分で起動し、会話の終わりに閉じます。
- いまは **プレビュー** です。結晶構造とその幾何、斑点の図形の指数づけ、二軸傾斜ホルダーの角度、粉末回折、**SAED・CBED・HAADF-STEM・HRTEM** の計算 (Bloch 波法) ができます。結晶は、同梱の **AMCSD** (約 2 万 2 千件) と **自分の CIF ファイル** から選べます。道具の一覧は下の表にあります。

---

## 使用例

アシスタントにふつうの言葉で頼みます。たとえば:

> 石英の [0001] 入射、200 kV の動力学的な SAED 図形と、厚さ 10〜200 nm での強度の変化を見せて。

アシスタントが結晶を探し、計算を始め、終わるのを待って、図 2 枚と要約を示します。計算そのものは 1 秒ほどです。

![石英の [0001] 入射の SAED 図形](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![厚さに対する強度](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- すべての厚さで強度が一致する反射 (対称で等価な反射) は 1 本の曲線にまとめ、何本が重なっているかを凡例に示します (例: ×6)。
- 強度は、振幅 1 の入射波に対する出射面での |ψg|² です。厚さごとの規格化はしていません。
- アシスタントは **注記 (notes)** も伝えます。使ったレコードと条件、補った既定値です。たとえば石英は、左水晶と頼まない限り右水晶を使います。

---

## アシスタントへの登録

`ReciPro.exe` のパスを、引数 `--mcp` とともに一度だけ登録します。インストーラー (MSI) で入れた場合のパスは次のとおりです。

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

ポータブル版 (ZIP) では、展開したフォルダーのパスを使います。

### Claude Code

PowerShell で:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

PowerShell で:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

**Settings → Developer → Edit Config** を開き、`claude_desktop_config.json` の `mcpServers` に ReciPro を足します (`<you>` はユーザー名に置き換えます。JSON では `\` を 2 つ重ねます)。そのあと Claude Desktop を再起動します。

```json
{
  "mcpServers": {
    "recipro": {
      "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
      "args": ["--mcp"]
    }
  }
}
```

ほかの MCP クライアントでも同じです。コマンドは `ReciPro.exe`、引数は `--mcp` だけです (stdio 接続)。

---

## アシスタントが呼べる道具

| 道具 | すること |
|------|----------|
| `resolve_crystal` | 結晶を探して `crystal_id` を返します。標準の結晶は名前 (英語・日本語。例: "quartz"・"石英") で、同梱の AMCSD 全体 (約 2 万 2 千件) は英語の鉱物名 ("corundum")・化学式 ("Mg2SiO4")・レコードの番号 ("amcsd:0000501") で探せます。 |
| `import_input` | 自分のコンピューターにある CIF ファイルから結晶構造を読み (フルパスで指定)、ほかの道具に渡す `crystal_id` を返します。その結晶について何を返すかは、下の私有の設定で決まります。 |
| `list_imported_crystals` | 自分のファイルから読んだ結晶 (前の接続で読んだものも) を `crystal_id` とともに一覧します (何を示すかは下の私有の設定に従います)。 |
| `forget_imported_crystal` | ReciPro が次の接続のために残している結晶の写しを消します。計算済みの結果は消しません。 |
| `crystal_structure` | 単位胞・空間群・原子の席 (座標・占有率・Wyckoff 記号・席の対称・変位パラメータ) を返し、構造を CIF ファイルに保存します。 |
| `crystal_geometry` | 面 (hkl) と方向 [uvw] について、面間隔・Bragg 角・禁制反射・等価な面と方向・構造因子 (電子と X 線)・互いのなす角・晶帯軸を返します。六方軸 (a = b、γ = 120°) で表した結晶は 4 指数も使えます。その場で答えます。 |
| `index_spot_pattern` | 実測の斑点の図形の指数づけと、候補の相の順位づけ。2 つの斑点の面間隔となす角から、結晶ごとに晶帯軸と斑点の指数の候補を点数つきで返し、結晶を幾何の当てはまりの順に並べます。その場で答えます。 |
| `holder_tilt` | 二軸傾斜ホルダーの傾斜の案内。今の図形の指数の分かった 2 つの斑点と画面での向き (または `simulate_saed` の回転行列) と今の傾きから、目標の晶帯軸 (と等価な軸) をビームに沿わせる Tilt X・Tilt Y を、着いたかを確かめる目印の反射 (2 つまで、画面に見えるはずの向きつき) と共に返します。目標を渡さなければ、届く低指数の晶帯軸を近い順に返します。ホルダーの設定は TEMホルダーシミュレーションの窓に合わせます。その場で答えます。 |
| `powder_pattern` | X 線 (CuKa1 などの特性線・エネルギー・波長)・中性子・電子の粉末 (多結晶) 回折のピーク。2θ か d の範囲で、面間隔・2θ・相対強度・多重度と、各ピークをなす反射を返します。強度は運動学で、X 線は Lorentz–偏光因子と異常分散つき。利用者のファイル由来の結晶では、全部を許す設定でなければ位置・指数・多重度だけです。その場で答えます。 |
| `simulate_saed` | 動力学的な SAED の計算を始めます。晶帯軸 (3 指数か 4 指数。例: [0001])、加速電圧 (既定 200 kV)、ビーム数 (既定 240)、厚さ 1 つか系列 (始め・終わり・刻み。最大 1001 点) を指定します。`model` を `kinematical` にすると、代わりに 0 次ラウエ帯の反射の構造因子の 2 乗を返します (厚さによりません)。 |
| `simulate_cbed` | 動力学的な CBED の計算を始めます (Bloch 波法、入射の方向ごとに解きます)。晶帯軸・加速電圧・収束半角 (既定 6 mrad)・円盤の画素の角度の刻み (既定 0.1 mrad)・ビーム数 (既定 64)・厚さ 1 つか系列 (最大 41 点) を指定します。図形・厚さごとの 000 の円盤・すべての円盤の数値を返します。 |
| `simulate_haadf` | HAADF-STEM 像の計算を始めます (Bloch 波法、弾性 + 熱散漫散乱)。既定は名前つきのプリセット 1 つ (haadf-261211) で、収束 25 mrad・検出器 80〜250 mrad・理想の補正プローブ・ビーム 80 本・厚さ 20 nm・視野 2 nm (画素 0.01 nm) です。強度は検出器に届く入射電子の割合です。変位パラメータの無いレコードは断ります。 |
| `simulate_hrtem` | HRTEM 像の計算を始めます (Bloch 波法の出射波に、対物レンズの球面収差・デフォーカス・対物絞り・部分コヒーレンスをかける。HRTEM の画面と同じ計算)。既定は名前つきのプリセット 1 つ (hrtem-261211、画面の光学の既定を基にしたもの) で、Cs 1 mm・Cc 1.4 mm・エネルギーの広がり 0.8 eV・対物絞り 12 mrad・Scherzer デフォーカス・80 本・20 nm・視野 2 nm (画素 0.01 nm) です。厚さとデフォーカスはそれぞれ 1 つの値か系列で、厚さ × デフォーカスの表 (64 枚まで) が 1 回で求まります。Scherzer デフォーカス・点分解能・情報限界も返します。強度は入射を 1 とした値です。 |
| `job_status` | 計算の進みを返します。 |
| `job_cancel` | 計算を取り消します。 |
| `job_result` | 終わった計算の図・要約・表を返します。 |
| `show_result` | 終わった計算 (SAED・CBED・HAADF・HRTEM) を、その結晶・向き・条件のまま ReciPro の窓で開きます。窓で見て、そのまま続けられます。HRTEM はすぐに計算します。HAADF は Simulate を押すまで待ちます。CBED は結晶と向きだけを引き継ぎます。計算が決めない設定は、前に使った値のままです。窓が値をそのまま受け付けられないときは、窓がそう知らせます。 |

`job_id` を控えてください。通常の手順で接続を閉じても、待機中・実行中の計算は別プロセスで続きます。同じ保存先に再接続し、その ID で `job_status`、`job_cancel`、`job_result` を呼べます。返す内容は毎回その時点の `return_policy` に従います。クライアントが計算用の子プロセスも強制終了した場合や、PC を再起動した場合は、計算をやり直してください。

**使える結晶**: 標準の結晶 (石英。既定は右水晶で、頼めば左水晶。シリコン) と、同梱の AMCSD のすべてのレコード。1 つの相に多くのレコードがあるときは、ReciPro が 1 件を推し (室温・常圧、または指定した温度・圧力に近い、変位パラメータのある測定の構造)、ほかのレコードも並べます。SiO2 のように複数の相がある化学式では、相ごとに 1 件の候補を返すので、そこから選びます。答えには、レコード (AMCSD の番号)・文献・条件が付きます。変位パラメータ (Debye–Waller 因子) の無いレコードでは、B = 0 で計算することを伝えます。自分の結晶は、CIF ファイルから `import_input` で読めます (下を参照)。

誤った入力を推測で補うことはしません。不正な晶帯軸、晶帯に属さない「上向きの面」、刻みで割り切れない厚さの範囲などは、どの欄が誤りかと直し方の案を添えたエラーとして返り、アシスタントが直して頼み直せます。

---

## 自分の結晶 (CIF) と私有の設定

CIF ファイルのフルパスをアシスタントに伝えます。例:

> C:\Users\me\Desktop\sample.cif を読んで、[110] の SAED 図形を見せて。

`import_input` がファイルを読み、どの計算にも使える `crystal_id` を返します。ネットワーク上のパスは読みません。データブロックが複数あるファイルでは、セルと原子の席を持つブロックを使うか、どれを使うかを指定します。原子の型の電荷 (Fe3+ など) は使わず、全ての原子を中性として計算します。

ReciPro は読んだデータブロックの写しを `%LOCALAPPDATA%\ReciPro\Mcp\crystals\` に残すので、`crystal_id` は次の接続でも、ファイルを動かした後でも使えます。一覧 (`list_imported_crystals`) や、ある結晶を忘れること (`forget_imported_crystal`) はアシスタントに頼んでください。フォルダーを消すと全部を忘れます。

自分のファイルから計算した結果は**私有**です。ReciPro は結果を自分のコンピューターに保存し、アシスタントには設定で許した分だけを返します。設定は `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` の `return_policy` です (ファイルが無ければ作ります)。アシスタントからは変えられません。

| `return_policy` | 自分の結晶についてアシスタントが受け取るもの |
|------|--------------|
| `by_origin` (既定) | 化学式・空間群・格子定数と、計算の条件・寸法。原子の座標・図・表・強度は返しません。格子と空間群だけで決まる幾何 (構造因子を除く `crystal_geometry`、`index_spot_pattern`、`holder_tilt`、強度を除く `powder_pattern`) も返します。 |
| `strict` | `crystal_id`・原子の席の数・変位パラメータの有無・注記の符号だけ。 |
| `all` | 公開の結晶と同じく全部。 |

```json
{ "return_policy": "strict" }
```

どの設定でも、計算のファイルは下の保存先に残るので、自分で開けます。

自分のファイルからの計算が失敗したとき、アシスタントが受け取るのは誤りの符号だけです (設定が `all` のときを除く)。全文は仕事のフォルダーの `error.json` にあります。`settings.json` が読めないときや知らない値のときは `strict` になります。

---

## 結果の保存先

計算はすべて、手元の次のフォルダーに保存されます。

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| ファイル | 内容 |
|----------|------|
| `pattern.png` | 厚さの系列の最後の厚さでの回折図形 |
| `thickness_curves.png` | 厚さに対する強度 |
| `reflections.csv` | すべての反射・すべての厚さの表: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, 厚さ, 強度 |
| `bright_field.png` | CBED: 厚さごとの 000 (明視野) の円盤 |
| `disks.csv`・`disks.npy` | CBED: すべての円盤・すべての厚さの円盤の平均強度の表と、円盤の全画素 (NumPy の配列) |
| `haadf.png`・`components.png` | HAADF: 厚さごとの像と、全体・弾性・TDS の内訳 |
| `haadf.npy`・`thickness.csv` | HAADF: 像の数値 (NumPy の配列) と、厚さごとの平均・最小・最大 |
| `hrtem.png`・`hrtem.npy`・`images.csv` | HRTEM: 像 (厚さとデフォーカスの両方を変えたときは、行が厚さ、列がデフォーカス)、像の数値 (NumPy の配列 [厚さ, デフォーカス, 行, 列])、各像の平均・最小・最大・コントラスト |
| `show_*.cif`, `show_*.mcr` | `show_result` が書くもの: 結晶と、ReciPro の窓を設定するマクロ |
| `manifest.json` | 計算の記録: ReciPro の版、ネイティブライブラリ、求めた条件と実際に使った条件、量の定義、ファイルのハッシュ |

---

## 注意

- **AI に渡るもの**: ReciPro が返した図・要約・表は、アシスタントのモデル (ふつうはクラウドで動いています) に渡ります。自分のファイルから計算した結果は、私有の設定 (上を参照) で返す中身が決まります。
- **更新**: アシスタントは登録したパスの `ReciPro.exe` を毎回起動するので、ReciPro を更新すれば次の会話から新しい版が使われます。ファイルが使用中になることがあるので、更新の前にアシスタントの会話を閉じてください。ポータブル版のフォルダーを移したら、新しいパスを登録し直します。
- 計算は 1 つずつ、通常より低いプロセスの優先度で走るので、PC の操作は重くなりにくくなっています。
- 登録を確かめるには、アシスタントに `recipro` の道具の一覧を尋ねます。ReciPro が起動しないときは、まずパスを確かめてください。ReciPro からのメッセージは、クライアントの MCP のログ (stderr) に出ます。

---

## 関連項目

- [20. マクロ](index.md)
- [20.3. 外部制御 (コマンドライン / Named Pipe)](3-external-control.md)
- [7.1. SAEDシミュレーション](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED シミュレーション](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM シミュレーション](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [付録 A3.1. 動力学計算](../appendix/a3-bloch-wave/calculation.md)
