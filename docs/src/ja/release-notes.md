# 更新履歴

<!-- 261005Cl 新設: GitHub の Release ページには 1 行の要約とダウンロードの表だけを載せ、各版の詳細はこの頁に書く (作者指示)。
     v.4.919 以降の節は History の 1 行と git の履歴 (root と submodule の commit の題) から書いた。
     「それ以前の版」は ReciPro/Version.cs の History (ヘルプ ▸ バージョン履歴と同じ文) から機械で写した。 -->

このページでは、ReciPro のバージョンごとの変更点を紹介します。GitHub の [Release ページ](https://github.com/seto77/ReciPro/releases) には、各バージョンの変更点の要約とダウンロードリンクがあります。詳しい変更内容はこのページで確認できます。v.4.919 以降はバージョンごとに詳しく説明し、それ以前は変更点を 1 行ずつまとめています。

## v.4.957 (2026-12-21)

STEM の新しい計算方法「行列共有」と原子変位パラメータの補正により、像や EDX マップ、回折強度が変わることがあります。ReciPro の起動が速くなり、MCP を通じて AI アシスタントと連携できるようになりました (試験的機能)。

報告値を残すには、**更新前に結晶リストのコピーを保存してください**。更新後は STEM 像と、補正対象の結晶の回折強度を再計算してください。

- **結晶データ**: リストを開くと、異方性原子変位パラメータをサイト対称性に従って平均し、補正した成分の標準不確かさを未設定にします。特殊位置の近くでは等価位置の判定が変わり、等方性の原子でも多重度・組成・密度・回折強度が変わる場合があります。AMCSD で補正された結晶は選び直し、該当する EBSD マスターパターン (`.rpmp`) は再構築してください。自作の `.cdb4` は再作成すると粉末回折強度が更新されます。
- **[STEM と STEM-EDX](9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)**: **自動** では条件が合えば EDX マップにも **行列共有** を使います。元素間の強度比が変わる場合があります。EDX を加えると、STEM 像の **弾性散乱角の上限** も自動で上がることがあります。ADF の生の強度は入射電子に対する割合になりました。
- **原子変位**: STEM では、有効な原子変位パラメータがない場合 (TDS = 0) や、B = 0 で EDX 強度が収束しにくい場合に注意を表示します ([Au [001] の例](9-hrtem-stem-simulator/2-stem-simulation.md#edx-accuracy))。菊池バンドの動力学計算と EBSD (モンテカルロ計算のみの場合を含む) では、等方性の B が未設定か 0 なら計算時だけ 0.5 Å² を使います。
- **STEM の設定**: v.4.956 以前のプリセットや `.rpis` を読み込んでも、**計算方法** と **HOLZ の最高次数** は変わりません。**入射方向別** では既定で 0 次ラウエ帯の両側から回折波を選びます。**角度分解能** は **収束半角 α** より小さくしてください。
- **ファイルと保存**: 回折スポットの CSV は h、k、l (四指数では h、k、i、l) が別々の列になり、後続の列番号が変わります。HRTEM・STEM の TIFF には結晶名・化学式・計算条件も記録されます。図は SVG・PDF、3D モデルは GLB で書き出せます。書き込みに成功してから元のファイルを置き換えます。途中で切れた結晶リスト (`default.xml`) は上書きせずに残します。複数のウィンドウで編集したマクロは本文の変更を合わせて保存しますが、並べ替えは残らない場合があります。
- **[AI アシスタントとの連携](20-macro/4-ai-mcp.md) (MCP、試験的機能)**: **オプション ▸ AI 連携の設定 (MCP)…** で Claude Desktop/Code、ChatGPT/Codex、Google Antigravity に ReciPro を登録できます。結晶検索や EBSD パターンの計算、個別に許可したマクロの実行を頼めます。
- **ほかの変更**: 起動と EBSD マスターパターンの計算が速くなりました。**動的圧縮** の **回転角の分割数** などの表示名を見直しました。試験的機能だった粉末回折シミュレータは表示しないようにしました。今後は PDIndexer の機能として公開する予定です。

## v.4.956 (2026-12-09)

一部の AMD 製 GPU を搭載した PC で、回折シミュレータを開くと ReciPro が異常終了する不具合を直しました。OpenGL の高品質な透明描画機能は、初めて使用するときに初期化するようにしました。原子変位テンソルを使って吸収を計算するかどうかの設定が、CBED の計算と STEM のプローブの伝播計算にも反映されます。MKL のダウンロード機能を廃止し、大規模な固有値問題には同梱の ZGEEV を使うようにしました。

- **AMD の GPU での回折シミュレータ (修正)**: 一部の AMD 製 GPU を搭載した PC で、回折シミュレータを開いた直後に ReciPro が異常終了していました ([#75](https://github.com/seto77/ReciPro/issues/75))。回折シミュレータでは、3D 表示で高品質の透明描画 (Per-Pixel Linked List) が初めて必要になったときに、この機能を初期化します。また、指定したサイズのバッファを確保するように修正し、メモリ使用量を 844 MiB から 169 MiB に減らしました。結晶構造ビューアでも、高品質の透明描画方式を選択したときに、その方式の描画機能を初期化します。**オプション ▸ OpenGLによる全てのレンダリングを無効化 (要再起動)** の設定が、すべてのウィンドウに適用されるようになりました。
- **OpenGL の初期化中に異常終了した場合の対処**: 高品質の透明描画 (Per-Pixel Linked List または Dual Depth Peeling) の初期化中に ReciPro が異常終了した場合は、次回の起動時に警告を表示します。以後、その PC では近似方式 (Z depth sorting) で描画します。グラフィックスドライバを更新すると、ReciPro は高品質の透明描画の初期化を再試行します。
- **吸収 (CBED・STEM)**: **オプション ▸ 吸収に原子変位テンソルをそのまま使う (SAED・HRTEM・PED・CBED・STEM)** の設定が、CBED の計算と STEM のプローブの伝播計算にも反映されるようになりました。異方性の原子変位パラメータを持つ結晶では、この設定によって CBED 図形と STEM 像が変わります。ステータスバーに、計算に使用した吸収モデルを表示します。
- **ソルバ (MKL のサポート終了)**: Intel MKL のダウンロード機能を廃止し、CBED のソルバの選択肢から MKL を削除しました。ネイティブライブラリが利用できる場合は、Auto・Eigenproblem・Matrix exponential の 3 つから選択できます。複素行列の固有値問題には、行列のサイズが大きい場合は同梱の ZGEEV (OpenBLAS) を、小さい場合は Eigen を使います。行列の次数が 256 の倍数のときに限り、次数が 1 小さい場合や 1 大きい場合の 3.2〜3.4 倍の計算時間がかかっていた問題も解消しました。SAED と PED では、逆行列全体を求める処理を省き、入射面の境界条件から必要な係数だけを求めます。PED では、入射方向ごとの計算に利用可能なすべてのプロセッサを使います。
- **ほかの変更**: EBSD と Spot ID v2 の画像は、描き直しのときに白く点滅しなくなりました。Spot ID v2 で精密化の計算中に吸収モデルの設定を変更した場合は、その計算結果を適用しません。

## v.4.955 (2026-12-02)

中性原子による電子線の弾性散乱因子には、既定で Kirkland のモデルを使うようにしました。SAED・HRTEM・PED では、原子変位テンソルから吸収を計算する方式を既定にしました。結晶データベースの形式を cdb4 に変更しました。以前に COD をダウンロードした場合も、初回利用時に新形式のデータが自動で再ダウンロードされます。原子変位パラメータが負の場合の処理と、六方軸を用いる結晶の異方性原子変位パラメータの扱いに関する誤りも直しました。

計算方法の変更と不具合の修正により、一部の計算結果が変わります。以下の条件に該当する場合は、再計算してください。ReciPro・PDIndexer・CSManager・IPAnalyzer は一緒に更新してください。

- **電子線の散乱**: 中性原子の弾性散乱因子の既定モデルを、Peng らの s ≤ 2 Å⁻¹ の範囲に対する近似式から Kirkland (2010) のモデルに変更しました。イオンには引き続き Peng らのモデルを使います。電子線回折の運動学計算と動力学計算の結果が変わります。例えば、20 keV の EBSD の計算では、後方散乱電子の収量に 0.2〜0.5 % の差が生じました。動力学計算では、候補となるビームを |g| の小さい順に漏れなく列挙します。結晶の対称性によって等価な入射方向には、同じビームの組を使います。
- **吸収 (SAED・HRTEM・PED)**: 異方性の原子変位パラメータを持つ結晶では、熱散漫散乱による吸収を原子変位テンソルから計算する方式が既定になりました。これにより、回折強度、HRTEM 像、画面に表示される U′ の値が変わります。2 種類の結晶で試料厚さを 100 nm として SAED を計算したところ、従来の方式との回折強度の差は 20 keV で 5〜22 %、200 keV で 0.7〜3 % でした。従来の方式は **オプション ▸ 吸収に原子変位テンソルをそのまま使う (SAED・HRTEM・PED)** をオフにすると使えます。
- **結晶データ (修正)**: 運動学計算と動力学計算では、B が負の場合は 0 として扱います。等方性の場合は U_iso が負のとき、異方性の場合はその反射の散乱ベクトル方向の原子変位の平均二乗値が負のときに該当します。以前は高角側の回折強度が過大になったり、計算に失敗したりすることがありました。六方軸設定で、[210] 方向と [120] 方向の 2 回軸に関する対称操作を適用したときに、変換後のミラー指数が互いに入れ替わり、異方性温度因子の計算に影響する不具合を直しました。これらの軸に垂直な鏡映面・映進面に関する操作にも同じ誤りがありました。三方晶・六方晶の結晶データを読み込む際に、1/12 の倍数に近い分率座標の符号や整数部が失われることがありました。該当する結晶データは再度読み込んでください。格子軸間の角度が直角から大きく外れる結晶で、一部の反射が計算対象から漏れる不具合を直しました。ミラー指数のいずれかの成分の絶対値が 255 を超える場合に、指数を正しく処理できない不具合も直しました。
- **結晶データベース**: 粉末回折線のデータを含む新形式 (cdb4) に変更しました。従来の .cdb3 ファイルは読み込めません。同梱の AMCSD も作り直しました。COD のデータが PC に保存されていない場合や、配布元のデータが更新されている場合は、確認ダイアログを表示せずに自動でダウンロードします。初回のダウンロード容量は約 970 MB です。通信が中断した場合は、次回、未取得のファイルだけをダウンロードします。d 値による検索では、通常、Cu Kα 線による粉末回折強度が高い順に最大 16 本の回折線を選び、その d 値と入力値を照合します。アプリ間で結晶データを送受信するには、使用するアプリをすべて新しいバージョンに更新してください。
- **Spot ID v2 と EBSD**: Spot ID v2 では、メインウィンドウで編集中の結晶データを使ってスポットを同定します。求めた結晶方位は、同定に使用した結晶にだけ反映します。2 次元擬 Voigt 関数を正規化しました。A は積分強度、η は全積分強度に占めるローレンツ成分の割合です。以前のバージョンで保存した CSV ファイルは、A と η を新しい定義に換算せずに読み込みます。強度を比較する場合は再フィッティングしてください。以前のバージョンで保存した EBSD マスターパターンを読み込むと、保存時からの計算モデルの変更点を表示します。保存済みの計算結果は自動では再計算されません。v.4.954 で保存したマスターパターンのファイルからは結晶データを復元できません。ファイルを読み込む前に、保存時と同じ結晶をメインウィンドウで選択してください。
- **ほかの修正と変更**: File.ReadCrystal で結晶ファイルを読み込めなかった場合は、エラーを通知してマクロの実行を中止します。STEM の計算中は、同じウィンドウで 2 つ目の計算を始められません。レジストリの設定を初期化しても、登録済みのマクロは保持されます。結晶リストの保存時には、新しいファイルの書き込みが完了してから元のファイルを置き換えます。起動時に読み込めなかったリストは上書きしません。また、リストを空にして終了したときに、誤って保存エラーが表示される不具合を直しました。ReciPro を 2 つ同時に起動したときに、起動処理が途中で停止する不具合を直しました。TIFF ファイルのデータが途中で途切れている場合は、読み込みエラーを表示します。結晶構造を編集した後は、編集前の動力学計算の結果を再利用しないようにしました。

## v.4.954 (2026-11-24)

Spot ID v2 で 3 つのスポットのなす角を測れるようになり (Shift+クリック)、LZW・Deflate・PackBits で圧縮した TIFF も読めます。EBSD シミュレータにファイルメニューを追加し、マスターパターンを保存・読み込みできるようにしました。新しいファイル形式では、従来よりファイルサイズが小さくなります。各ウィンドウでマウスによる拡大・縮小の操作とメニューの表記を統一し、「ショートカットヒント」メニューを追加しました。

- **Spot ID v2**: Shift キーを押しながら 3 つのスポットを端点 → 頂点 → 端点の順に左クリックすると、画像上で 2 番目のスポットを頂点とする角度を測定できます (例 No.6 → No.0 → No.8)。画像上に 2 本の線分と円弧、測定した角度を表示します。ステータスバーには、例えば ∠6–0–8 = 89.73° と表示されます。測定結果の表示を消すには、Shift キーを押しながらスポットのない位置をクリックするか、Esc キーを押します (#74)。LZW・Deflate (zip)・PackBits で圧縮した TIFF 画像も読めるようになりました。
- **EBSD のマスターパターン**: 「マスターパターンを構築」の横に「保存」と「読み込み」のボタンを追加し、ファイルメニューを新設しました。新しい形式では、ファイルサイズは従来の約 0.5〜0.6 倍です。グリッドを 512 に設定したマスターパターンでは、読み込み時間が約 6 秒から約 0.7 秒に短縮されました。結晶データと、モンテカルロ法で計算した後方散乱電子のデータもファイルに保存します。現在選択している結晶とは異なる結晶のファイルを読み込むと、その結晶を結晶リストに追加するかどうかを確認するダイアログが表示されます。以前の計算モデルで作成したファイルを読み込むと、計算モデルの違いを知らせる警告が表示されます。以前のファイルも読めます。
- **マウスとメニュー**: EBSD パターン上で晶帯軸の位置を指定する操作を、Spot ID v2 のスポット指定と統一しました。左ダブルクリックで追加、左クリックで選択、Ctrl + 右クリックで削除します。右クリック 1 回あたりの縮小倍率を、すべての表示で 1/1.2 倍に統一しました。ステレオネットと EBSD の菊池パターンは、マウスホイールでも拡大・縮小できます。EBSD・ステレオネット・回折シミュレータ・HRTEM/STEM にショートカットヒントのメニューを付け、ファイルメニューの表記を Load / Save (読込 / 保存) にそろえました。
- **ほかの修正**: 回折シミュレータでは、7 言語で「回折波の数」の見出しを短くし、数値の入力欄が狭くなる不具合を直しました。Spot ID v2 では、日本語の列見出しが 1 文字ごとに改行される不具合を直しました。CBED で弱いビームの寄与を静的応答として近似する計算方式では、計算規模が処理可能な上限を超える場合に、理由を表示して従来の方式に自動で切り替えます。Spot ID v2 でスポットが 1 つも登録されていないときに、「グローバルフィット」または「Donut」（環状領域を使ったバックグラウンド除去）を実行すると、エラーが発生する不具合を直しました。

## v.4.953 (2026-11-21)

Windows のディスプレイの拡大率が 150 % の場合に、v.4.952 の ReciPro が起動時に異常終了する不具合を直しました。動力学計算 (SAED/PED・CBED・STEM・HRTEM・菊池線・EBSD) は、数値計算に失敗したときに古い結果を表示せず、失敗を知らせます。三方晶・六方晶の EBSD マスターパターンの計算で、六角形のグリッドの境界付近に生じる誤りも直しました。

- **起動 (修正)**: Windows のディスプレイの拡大率が 150 % の場合、v.4.952 では起動時に「Parameter is not valid」というエラーが発生し、ReciPro が異常終了していました。起動時に、非表示の回折シミュレータの描画処理とウィンドウのレイアウト更新が重なり、使用中の描画バッファが再作成されることが原因でした。反射のリストを作成してから描画バッファを取得するように、処理の順序を変更しました。
- **動力学計算**: SAED/PED・CBED・STEM・HRTEM・菊池バンド・EBSD マスターパターンの計算で、非有限値の発生や固有値分解の失敗などを検出すると、エラーを表示します。計算に失敗した場合は、前回の回折図形や像を今回の計算結果として表示しないようにしました。反射の一覧とマクロ (SpotInfo・SaveAsPng・Simulate・画像の保存) では、現在の条件で計算した結果だけを使用します。該当する結果がない場合は、反射の一覧を空にして理由を表示し、マクロではエラーを返します。
- **EBSD**: 三方晶・六方晶でマスターパターンのグリッドが 512 を超える場合、計算ブロックの中心が六角形の領域外にあると、そのブロック内のピクセルに別の方向用のビームの組が使われていました。この不具合による強度の誤差は、Mg の試験で最大 70 % に達しました。該当するピクセルごとにビームを選択するように修正しました。TDS を考慮する場合は、各計算方向について、後方散乱源の軸を入射ビームの方向に合わせます。この変更による Si の較正結果の差は、繰り返し計算したときのばらつきの範囲内でした。EBSD の強度は 0.02〜0.2 % 変化しました。グリッドが 1024 を超える場合も、同じビームの組を使用する範囲を 5 × 5 ピクセルから 3 × 3 ピクセルに縮小しました。これにより計算精度が向上します。グリッドが 2048 の場合、CPU 時間は約 7 %、メモリ使用量は約 2 GiB 増加します。
- **ほかの修正**: ALCHEMI の計算で、直前に別の加速電圧で求めた平均内部ポテンシャル U₀ が誤って再利用されることがありました (イオン化収率の差は最大 4.6 ppm)。CBED と ALCHEMI では、計算中に設定を変更しても、実行中の計算には開始時の設定を使います。CTF ウィンドウで数式が本来の約 0.29 倍のサイズで表示される不具合を直しました。また、数値欄に「-0.000」と表示される問題と、一部のラベルが途中で切れる問題を直しました。

## v.4.952 (2026-11-17)

.NET 11 へ移行しました (MSI 版には .NET Desktop Runtime 11.0 が必要です)。STEM の TDS 像と EDX マップの計算における深さ方向の位相の扱い、異方性原子変位パラメータの処理、CIF・AMCSD の読み込みなど、多数の不具合を直しました。EBSD、回折シミュレータ、Spot ID の計算も修正しました。モンテカルロシミュレーションで使用する電子の阻止能の計算式を変更しました。

すべてのウィンドウを点検した結果、以前のバージョンから存在していた不具合も多数見つかりました。以下の条件に該当する場合は、再計算してください。

- **実行環境**: .NET 11 で動くようになりました。MSI 版には .NET Desktop Runtime 11.0 が必要です。ポータブル ZIP はランタイムを同梱しています。x64 のネイティブライブラリは Visual C++ 再頒布可能パッケージが無くても動きます。
- **STEM (修正)**: TDS 像 (ADF/HAADF) と EDX マップの計算で、試料の深さ方向に沿ったポテンシャルの位相変化が考慮されていませんでした。入射方向が晶帯軸から 5 mrad 傾いている場合、修正前後の像の強度差は、像の最大強度の 23〜45 % に達しました。晶帯軸入射で HOLZ 反射を含まない条件での試験では、差は最大で約 1 % でした。EDX マップは晶帯軸入射でも変化します。ビームを |g| の小さい順に選択するようにしました。また、有限の光源サイズによる像のぼけの半値全幅が指定値の 2 倍になる不具合と、色収差による包絡関数の計算の誤りを直しました。STEM の計算直後に回折図形や HRTEM 像を計算すると、誤った結果が得られる不具合も直しました。該当する場合は再計算してください。
- **結晶データ (修正)**: 異方性原子変位パラメータ U の計算で、格子軸が互いに直交する場合に非対角成分が反映されず、六方晶では U12 の寄与が本来の半分になっていました。また、格子軸が互いに直交しない場合に等価等方性温度因子 B を正しく計算できない不具合と、AMC ファイルの読み込み時に U13 と U23 が入れ替わる不具合を直しました。同梱の AMCSD を作り直しました。Hall 記号のない CIF ファイルで、誤った空間群設定が選択されることがありました。また、原点を移動すると、標準不確かさが付いた原子座標が失われる不具合がありました。Windows の地域設定で小数点にカンマを使用している場合、SMAP・AMC・.prm ファイルの数値を正しく読み込めないことがありました。該当する結晶データは、元のファイルから再度読み込んでください。
- **EBSD とモンテカルロ法**: モンテカルロシミュレーションでは、電子の阻止能を、相対論的な Bethe の式に Joy–Luo 補正を加えて計算するようにしました。この変更は、「ビーム相互作用」で表示する電子の飛程と、電子飛程シミュレータの計算結果にも影響します。CSDA 飛程の計算値と NIST ESTAR の値との差は、おおむね 4 % 以内です。EBSD の既定の計算条件では、変更前と比べて Si のパターンの総強度が 3.7 % 低下し、Au のパターンの総強度は変わりませんでした。EBSD では、結晶、加速電圧、試料の傾斜を変更した後に、変更前のマスターパターンやモンテカルロシミュレーションの結果を再利用しないようにしました。条件を変更した場合は、マスターパターンを再構築してください。+Y 側に置いた検出器の較正も直しました。マウスでドラッグして結晶を回転させている間は、EBSD パターンを低解像度で表示します。マウスボタンを離すと、元の解像度で再描画します (#73)。
- **変わった動作**: 入射方向が晶帯軸に近い場合は、対称性によって等価なビームをすべて計算に含めるため、実際のビーム数が指定した本数をわずかに超えることがあります。結晶構造ビューアで平行移動量に正の値を指定すると、格子面は +g 方向に、単位胞の描画範囲はそれぞれ +a, +b, +c 方向に移動します。以前のバージョンとは移動方向が逆です。保存済みの設定で以前と同じ表示を再現するには、平行移動量の符号を反転してください。2 つの格子面に共通する晶帯軸の方向を h₁ × h₂ で求めるように修正しました。また、新規に作成する結晶の Hill 係数の既定値を 0.5 に変更しました。
- **ほかの修正**: TIFF・MRC・SMV・ITEX・DM・HIS の画像を各形式の仕様どおりに読みます。回折シミュレータでは、X 線プリセッションのデバイリング、バックラウエ法の 2θ、中性子回折スポット、起動時の表示倍率に関する不具合を直しました。また、格子面の法線を視線方向に合わせる操作で、単斜晶・三斜晶の場合や、画面の上方向も指定した場合に生じる誤りを直しました。このほか、シュミットネットの大円、Spot ID v2 の精密化、「ビーム相互作用」の反射の一覧なども修正しました。画面の表記を 11 言語でそろえました。

## v.4.951 (2026-11-05)

結晶の右クリックメニューに「化学組成の詳細」を加えました (重量%・原子%・規格化した原子数、酸化物・ハロゲン化物・硫化物への換算)。閉じる操作で非表示になったウィンドウが Windows のシャットダウンを妨げる不具合を直しました。また、原子リストを並べ替えた後に、表示用のチェックボックスが別の原子の表示・非表示を切り替えてしまう不具合を直しました。

- **化学組成**: メインウィンドウの結晶情報の欄を右クリックして **化学組成の詳細** を選ぶと、元素ごとの重量%・原子%・規格化した原子数を表示し、価数を指定して酸化物・ハロゲン化物・硫化物に形式的に換算できます ([メインウィンドウ](0-main-window.md#chemical-composition) を参照)。この機能は 10 月に共有ライブラリに追加されましたが、ReciPro の v.4.950 には含まれていませんでした。
- **Windows のシャットダウン (修正)**: 「対称性詳細」や「ビーム相互作用」など、閉じる操作で非表示になるウィンドウを一度でも開くと、Windows のシャットダウンや再起動時に、ReciPro がシャットダウンを妨げているというメッセージが表示されていました。この不具合を修正し、Windows を正常にシャットダウンできるようにしました。
- **原子リスト (修正)**: 上下ボタンで原子リストを並べ替えると、次にリストを編集するまで、結晶構造ビューアの表示・非表示を指定するチェックボックスが別の原子に対応してしまうことがありました。原子リストの並べ替えを結晶データに即座に反映するようにしました。

## v.4.950 (2026-11-04)

EBSD シミュレータでは、B = 0 の原子サイトがある場合、マスターパターンを構築する前に B の値を補うかどうかを確認します。従来は、すべての原子サイトで B = 0 の場合に、非局所後方散乱源を使用するとマスターパターン全体が黒くなっていました。体心格子の結晶で、計算を実行するたびに選択されるビームが変わる不具合を直しました。また、EBSD で複数のエネルギーについて計算する際に、直前のエネルギーで求めた U0 を誤って再利用する不具合を直しました。原子量は CIAAW 2024 の標準原子量に更新しました。

- **EBSD ([issue #68](https://github.com/seto77/ReciPro/issues/68))**: 非局所後方散乱源を使用する場合、すべての原子サイトで原子変位パラメータが未設定 (B = 0) だと、マスターパターン全体が黒くなっていました。マスターパターンの構築前に、原子変位パラメータが未設定のサイトに等方性の B = 0.5 Å² を設定するか、構築を中止するかを選択できるようにしました。設定済みの異方性の Bij は変更しません。以前は、ウィンドウの幅が狭いと、長いメッセージがステータスバーに表示されないことがありました。現在は B = 0 の警告を先頭に表示し、収まらない部分を右端で省略します。メッセージにマウスポインターを合わせると全文を確認できます。
- **体心格子 (修正)**: 体心格子 (I 格子) では、ReciPro を起動するたびにビーム候補の探索順序が変わるため、同じ条件でも CBED などの動力学計算の結果が異なることがありました。CBED の計算結果の相対差は、α-Fe で最大 0.76、パイロープで最大 0.98 でした。ビーム候補の探索順序を固定しました。他の格子は変わりません。
- **複数エネルギーの計算 (修正)**: 平均内部ポテンシャル U₀ を加速電圧ごとに区別せずにキャッシュしていたため、複数のエネルギーで EBSD マスターパターンを計算すると、2 つ目以降の計算で直前のエネルギーの U₀ が再利用されていました。加速電圧を 5 kV 刻みで変えた場合、U₀ の誤差は約 0.94 %、波数の誤差は数 ppm でした。単一電圧の結果は変わりません。
- **原子量**: CIAAW 2024 の標準原子量にしました。占有率が 0 や負のときに化学式・密度の計算が止まる不具合も直しました。

## v.4.949 (2026-10-04)

EBSD シミュレーションを全面的に改良しました。非局所後方散乱源を既定で有効にし、モンテカルロ法による電子の侵入深さとエネルギー分布の計算を見直しました。また、背景の平坦化、晶帯軸の選択、結晶を回転させた動画の作成に対応しました。同梱の Temari のイオン化テーブル (dataset 7.0.0) と散乱因子テーブル (dataset-factors v2.0.0) を更新しました。散乱因子テーブルは TDS による吸収の計算にも使用します。また、v.4.918〜v.4.948 のネイティブ EBSD ソルバの誤りを直しました。STEM-EDX と ALCHEMI では、特性 X 線の種類ごとに光子数を計算するオプションを追加しました。

- **EBSD (修正)**: ネイティブの EBSD ソルバ (v.4.918〜v.4.948) の複素共役の誤りを直しました。この誤りは、局所後方散乱源の計算と、オプションで有効にできる TDS バックグラウンドの計算に影響していました。9 種類の結晶について加速電圧 20 kV で計算し、修正前後の規格化したマスターパターンを比較したところ、差の相対 L2 ノルムは 7〜38 % でした。この値は、ほかの計算条件を同じにしてソルバの修正による影響だけを評価したものです。v.4.948 と v.4.949 の計算結果をそのまま比較した値ではありません。従来の「Include TDS background」は「非局所後方散乱源」に変更しました。このオプションは既定でオンです。有効にすると、局所後方散乱源に代わって非局所後方散乱源を使用します。
- **イオン化テーブル (STEM-EDX、ALCHEMI)**: Temari の dataset 7.0.0 (DOI 10.5281/zenodo.22643468)。すべての計算に有限核モデルを採用した最初のバージョンです。dataset 5.0.0 と比較すると、形状因子 F の差は、F(0) = 1 を基準として最大 1.7 × 10⁻³ です。この差には数値計算手法の変更による影響も含まれます。
- **散乱因子と TDS 吸収**: Temari の dataset-factors v2.0.0 (DOI 10.5281/zenodo.22820415)。Ba と Ta のデータの最下位桁を除き、数値に変更はありません。すべてのテーブルに、収録値は計算値であり、認証を受けた値ではないことを明記しました。中性原子 (Z = 1–86) の TDS による吸収の計算では、s = 6 Å⁻¹ まで Temari の f\_e を使うようになりました。5 種類の結晶について加速電圧 80〜300 kV で比較したところ、STEM・HRTEM・CBED の計算結果の変化は最大 0.45 % でした。試料厚さは STEM と HRTEM で 10〜20 nm、CBED で最大 100 nm です ([付録 A3](appendix/a3-bloch-wave/calculation.md) を参照)。
- **特性 X 線の種類別の計算 (STEM-EDX、ALCHEMI)**: Kα・Kβ・Lα・Lβ・Mα のチャネルを追加しました。既定ではオフです。各チャネルの値は、入射電子 1 個あたりに発生する特性 X 線の光子数です。試料内での自己吸収や検出器の立体角・検出効率は考慮していません。計算には xraylib 4.2.1 の蛍光収率、Coster–Kronig 遷移と放射遷移によるカスケード、各特性 X 線の分岐比を使用します。Auger 遷移によるカスケードは含みません ([STEM-EDX](9-hrtem-stem-simulator/2-stem-simulation.md#stem-edx)・[ALCHEMI](7-diffraction-simulator/4-alchemi-simulation.md#出力量) を参照)。
- **帰属表示**: 同梱している 2 つの Temari のテーブル (CC BY 4.0) の出典または参照先を、CITATION.cff、README、THIRD-PARTY-NOTICES.md、マニュアルのトップページの「ライセンス」節、ヘルプ › ライセンスのウィンドウに追加しました。

## v.4.948 (2026-08-30)

Bloch 波の動力学計算で、各回折波の振幅に P\_g/P\_0 が掛かっていた古くからの誤りを直しました。晶帯軸入射で試料表面の法線が入射ビームに平行かつ ZOLZ 反射だけを扱う SAED・HRTEM・STEM には影響せず、EBSD・菊池バンド・HOLZ 反射が最も大きく影響を受けていました。

- 固有値問題で、列ではなく行 g を P\_g で割るようにしました。CBED の計算で使用されていなかった傾斜補正用の変数を削除しました。
- 11 言語のマニュアル全体を校正しました。また、別のウィンドウが写り込んだもの、画像の読み込みエラーを示す赤い × が表示されたもの、画面の描画が完了していないものなど、問題のあるスクリーンショットを撮り直しました。
- 回折スポット情報の表で、空欄になっていた累積強度の列に値が表示されるようになりました。また、指数の入力欄や数値のスピンボタンにマウスポインターを合わせたときにも、その入力項目のツールチップを表示します。
- PureHDF (2.2.0) と DynamicExpresso を更新しました。

## v.4.947 (2026-08-20)

ALCHEMI シミュレータ (プレビュー) を加えました。系統反射列に沿って入射方向を変化させたときの、原子サイトごとのイオン化収量のロッキングカーブを Bloch 波法で計算します。入射ビームの角度分布を畳み込むことができ、計算に使用したデータの出典を含めて CSV ファイルに出力できます。マニュアルには 11 言語で解説ページを用意しました。回折シミュレータに菊池バンドの動力学計算を追加しました。「ビーム相互作用」では、Temari の散乱因子を選択できるようにし、吸収因子を積分で求めるようにしました。また、EBSD パターンの保存機能と、引用情報を記載した CITATION.cff を追加しました。Spot ID では、スポット一覧の CSV ファイルを読み込んで再保存するたびに R(%) が 100 倍になる不具合を直しました。

- **ALCHEMI** (マニュアルの 7.4 節): 局所イオン化行列とそのモード縮約を用いて、結晶方位に対するイオン化収量の変化を 1 次元で前方計算します。入射ビームの角度分布をロッキングカーブに畳み込むこともできます。CSV ファイルのヘッダーには、イオン化テーブルと吸収ポテンシャルの出典を記録します。
- **動力学的な菊池バンド** (回折シミュレータ): 2 波動力学計算と Einstein モデルに基づく TDS 源を用いて、菊池バンドの強度プロファイルを計算します。強度スケール (Linear/Log/Tanh) と、過剰線・欠損線の表示色を選択できます。描画処理を最適化し、描画結果を変えずに処理速度を 2.1〜6.3 倍に向上させました。また、菊池バンドが左右反転して表示される不具合を直しました。
- **ビーム相互作用**: 散乱因子の出典に Temari を加え、X 線の f(s) の出典を表に示し、吸収因子を積分で評価するようにしました。
- **STEM-EDX**: イオン化テーブルに M 殻のデータを追加し、収録範囲の上限を s = 8 Å⁻¹ から s = 16 Å⁻¹ に拡張しました。この範囲では外挿が不要になりました。形状因子の計算を打ち切った位置を画面に表示します。
- EBSD パターンをクリップボードにコピーする機能に加え、ファイルへの保存にも対応しました。回折シミュレータでは、マクロからスポット半径を設定できるようになりました。ポータブル ZIP でも「アップデート」を選ぶと、GitHub の最新リリースのページが開きます。また、Bote–Salvat の文献情報を訂正しました。

## v.4.946 (2026-08-05)

STEM-EDX シミュレーションを加えました。STEM 像とともに、内殻イオン化によって生じる空孔数のマップを Bloch 波法で計算します。計算には、独自の完全相対論的なイオン化形状因子テーブル (K: C–Sn、L: Ca–Rn) を使います。11 言語で説明しています。マクロから結晶データの作成・編集や結晶構造ビューアの操作ができるようになりました。また、3D プリント用モデルの出力時に、配位多面体の内部が見えるように面をメッシュ状にするオプションを追加しました。

- **STEM-EDX**: 全角運動量量子数 j による L 副殻の分裂を考慮した、Z = 86 までのイオン化テーブルを導入しました。さらに、テーブルを v3 に更新し、246 チャネルを収録して s のグリッドの上限を 8 Å⁻¹ に拡張しました。必要なネイティブライブラリが見つからない場合は、選択中の表示言語でエラーメッセージを表示し、STEM-EDX の計算を中止します。
- **マクロ**: マクロから結晶データを作成・編集し (draft/Commit の API)、結晶方位を取得できるようになりました。結晶構造ビューアの操作や、画像と 3D プリント用モデルの出力にも対応しました。マクロの説明に実際の引数を示します。
- **3D プリント**: 結晶構造ビューアから、バイナリ形式の STL ファイルと、色ごとにオブジェクトを分けた 3MF ファイルを出力できます。単位胞の稜は、3D プリントできるように太さのある円柱として出力します。出力オプションを設定するダイアログは 11 言語に対応しています。
- 10 言語の README を追加し、ReciPro の STEM-EDX と py\_multislice の計算結果を比較した報告書を PDF 形式で公開しました。

## v.4.945 (2026-08-03)

ダークモードに対応し、キーボードとマウスでの操作性を改善しました。実測 EBSD パターンの指数付けでは、検出器の幾何パラメータを自動で較正できるようになりました。また、高 DPI 環境での起動時の異常終了など、多数の不具合を直しました。

- **ダークモード**: 対称性の図・極点図・グラフ・3D 表示も含みます。ダークとライトの切り替えでアプリケーションが自動で再起動します。
- **キーボードとマウス**: Alt キーを使ったメニューのアクセスキー操作に対応しました。回折図形はマウスホイールまたは +/- キーで拡大・縮小でき、数値入力欄では矢印キーで値を増減できます。Enter キーを押したときに入力値が失われる不具合を直しました。電卓の機能は廃止しました。
- **EBSD の指数付け**: 検出器の幾何パラメータの較正では、最大 200 通りの初期値から最適化を行います。最終段階では、パターンセンターの 2 座標、検出器距離に関する 1 変数、結晶方位に関する 3 変数の計 6 変数を同時に最適化します。結晶方位の最終的な精密化には、初期ステップを 0.1° としたシンプレックス法を使います。また、探索の進捗状況と経過時間を表示し、探索を中止した場合はその旨を表示します。
- **修正**: Windows のディスプレイの拡大率が 200 % の場合に起動時に異常終了する不具合と、動力学モードで結晶ごとの色設定が反映されない不具合 (issue #65) を直しました。貼り付けた回転行列が適用されない問題や、ツールバーのダブルクリックが正しく認識されない問題も修正しました。また、11 言語の画面を点検し、文字が表示領域からはみ出す箇所を修正しました。xraylib のバイナリファイルのサイズを、1 ファイルあたり 14.8 MB から 6.3 MB に削減しました。

## v.4.944 (2026-07-25)

実測 EBSD パターンの指数付け (方位の探索と検出器の較正) に対応しました。マクロは名前付きパイプを介して外部から制御でき、対話操作を含まないマクロはコマンドラインから無人で実行できます。また、Spot ID と回折スポット情報の表を CSV 形式で出力できるようになりました。このほか、アプリ全体の性能を改善し、多数の不具合を直しました。

- **実測 EBSD パターンの指数付け**: 長方形の検出器と画像の重ね合わせに対応しました。結晶方位の探索には、Radon 変換を利用したテンプレート照合または辞書探索を使用できます。辞書探索では、点群の対称性に基づいて候補を絞り込むことで、処理速度が数倍に向上しました。また、検出器画像の左右反転と、検出器の幾何パラメータの保存に対応しました。
- **外部制御**: 名前付きパイプを使って外部から ReciPro にマクロを送信できます。コマンドラインで /o と出力ファイルを指定すると、マクロの実行エラーのダイアログを抑制し、出力とエラー情報を指定したファイルに書き込みます。
- **Spot ID** と回折スポット情報の表を出力できます。マクロの SpotInfo() を運動学モードでも使用できるようになりました。戻り値には、検出器面上の各回折スポットの座標も含まれます。
- ライブラリ全体を点検し、リソースリークや、フーリエ変換、Marquardt 法、画像の入出力、並行処理に関する不具合を修正しました。また、フレームを描画するたびに GPU バッファが解放されずに残る問題と、プロセス間で結晶データをコピーできない問題を直しました。

## v.4.943 (2026-07-15)

空間群の群–部分群関係を調べる「群の関係」機能を追加しました。極大部分群・極小超群、Bärnighausen 型の系統図、対称要素図を表示できます。また、STEM シミュレーションでは、Intel MKL を使用して計算を高速化するオプションを追加しました。

- **Group Relations**: t 型・k 型・同型の極大部分群と極小超群、変換行列、複数の段階にわたる Bärnighausen 型の系統図を表示できます。軌道の分裂、ドメイン、新たに現れる反射も確認できます。「対称要素・一般位置」では、失われる対称要素と保持される対称要素を重ねて表示します。32 種類の結晶点群の Hasse 図にも対応しました。
- **対称性情報**: 「対称操作」「群の性質」「設定一覧」の各タブを追加し、Seitz 記号を LaTeX で表示するようにしました。
- **STEM**: 大規模な固有値問題の計算に Intel MKL を使用できるようにし、計算時のメモリ使用量を削減しました。
- ライブラリの蛍光収率の誤記・検出器の単位・積分範囲を直し、翻訳した 9 言語の UI を校正しました。

## v.4.942 (2026-07-01)

インストーラとポータブル版の実行ファイルにデジタルコード署名を付けました (SignPath Foundation の無償提供)。

- 共有ライブラリ (Crystallography・Crystallography.Controls・Crystallography.Native・Crystallography.OpenGL) を Git のサブモジュールとして管理するようにしました。
- 表示言語を切り替えると、アプリが自動で再起動します。F1 キーを押すかヘルプメニューを選択すると、現在の表示言語のマニュアルが開きます。

## v.4.941 (2026-06-23)

UI の多言語化に対応し、多くの不具合を直しました。

- ツールチップを含む UI を 11 言語 (英語・日本語・ドイツ語・フランス語・スペイン語・イタリア語・ロシア語・簡体字中国語・繁体字中国語・韓国語・ポルトガル語) で使えるようにし、オンラインのマニュアルも同じ言語に訳しました。
- フォントの種類とサイズをアプリ全体で一元管理するようにしました。言語や Wine の実行環境に応じてフォントを調整し、どの表示言語でも文字が表示領域に収まるようにしました。
- README とマニュアルにデモ動画を追加しました。また、GitHub でリリースを公開した後に、Arm64 用の配布ファイルを自動で追加するようにしました。

## v.4.940 (2026-06-14)

イオンの弾性散乱因子の計算の正確さを高め、配布物の形式を整理しました。

- 動力学計算で、イオンの電荷による寄与を含む Peng の電子散乱因子を使用できるようにしました (オプション ▸ イオン散乱因子を使用。既定はオフ)。
- インストーラのファイル名を ReciPro-setup.msi に変更し、x64 用ポータブル ZIP のファイル名から x64 を省きました。また、Arm64 用の MSI インストーラを追加し、旧形式の Visual Studio インストーラプロジェクトを削除しました。

## v.4.939 (2026-06-13)

Arm64 環境への対応を強化し、ビーム相互作用の不具合を直しました。

- **Windows on Arm**: Windows on Arm でネイティブ動作する Arm64 用ポータブル ZIP に対応しました。ネイティブのライブラリはソースからビルドしました (xraylib 4.2.1、GLFW 3.4)。Arm64 環境では MKL の設定項目を表示しません。
- インストーラの作成に WiX v7 を使用するようにしました。ポータブル版では、ランタイムや複数のライブラリを実行ファイルにまとめ、配布ファイル数を 292 から約 10 に削減しました。チェックサムのファイルは公開しなくなりました。
- **ビーム相互作用**: 電子の阻止能を |dE/ds| として説明し、グラフに色付きの凡例を付け、組成を多重度 × 占有率で重み付けするようにしました。
- 回折シミュレータで、高 DPI の画面でタブの見出しが空になる問題を直しました。

## v.4.938 (2026-06-11)

STEM シミュレーションなどの計算を少し速くし、Wine による macOS での実行に試験的に対応しました。

- 行列積の計算にネイティブライブラリを使用し、位相の計算に漸化式を導入して、Bloch 波法による STEM・HRTEM・CBED の計算を高速化しました。
- macOS と Linux の Wine で動かすためのフォントの互換層を加えました。
- Rigaku 2D-PXD (d*TREK の拡張 IMG) の画像を読めるようにし、数値の表示に書式指定を使えるようにしました。
- 「ビーム相互作用」の計算の基礎となる固体物理について、マニュアルに付録を追加しました。これに伴い、Bloch 波法の付録は A3 に移動しました。

## v.4.937 (2026-06-08)

「散乱因子」を大幅に作り直し、吸収係数と蛍光の情報も含む「ビーム相互作用」として公開しました。

- 反射、減衰・輸送、散乱因子、蛍光のタブを設けました。X 線では散乱因子 (xraylib による)、減衰、蛍光に関する情報を表示します。電子線では弾性散乱断面積と CSDA 飛程、中性子線では非干渉性散乱断面積と吸収断面積を表示します。
- 回折シミュレータで X 線の異常分散を切り替えられるようにしました。
- 構造因子の計算と消滅則の判定を速くし、結晶の比較と原子の削除の不具合を直しました。
- タイトルバーに「(F1: Help)」を出し、同梱の PDF のヘルプをオンラインの付録へのリンクに替えました。

## v.4.936 (2026-06-04)

冗長なデータを除いて、配布物をさらに小さくしました。

- Crystallography.dll のファイルサイズを削減しました。対称性の表をテキストで確認できる CSV 形式のリソースに変更し、NIST のデータを Brotli で圧縮しました。また、結晶データを XML で保存するときに、既定値と同じ項目を省略するようにしました。
- NIST の電子弾性散乱データの収録エネルギーの上限を 20 keV から 36.4 keV に引き上げました。また、グラフ上でカーソルと曲線の交点にマーカーと数値を表示するようにしました。

## v.4.935 (2026-06-02)

ポータブル ZIP の配布を加え、マニュアルを改善し、不具合を直しました。

- Bloch 波法による動力学回折計算、EBSD の計算処理、ネイティブライブラリの呼び出し処理を最適化しました。
- マニュアルに、回折シミュレータの各モードの解説ページと、キーボードショートカットの章を追加しました。また、アプリ全体にツールチップを追加しました。
- 中性子の散乱長を periodictable のデータに更新しました。
- ヘルプメニューから重複するマニュアルの項目を削除し、PDF マニュアルの同梱を終了しました。また、LICENSE.md を MIT ライセンスの標準文面に変更しました。

## v.4.934 (2026-05-30)

動画のエンコードの仕組みを改善し、配布物を小さくしました。

- 動画のエンコードに使用するソフトウェアを、GPL で提供されている FFmpeg から Windows Media Foundation に変更しました。
- F1 キーを押すと、現在のウィンドウに対応するマニュアルのページが開くようになりました。
- サードパーティ製ソフトウェアの著作権・ライセンスに関する表示と、コード署名の方針を追加しました。

## v.4.933 (2026-05-29)

Windows on ARM (x64 エミュレーション) で OpenGL の描画が崩れる問題を直しました。

## v.4.932 (2026-05-28)

マニュアルを改善し、ステレオ投影の機能を強化しました (https://github.com/seto77/ReciPro/issues/58 を参照)。

- **ステレオネット**: 線の太さとラベルの色を設定できるようにしました。
- **マニュアル**: マニュアルを GitHub Pages (MkDocs) に移行し、数式の表示に MathJax を採用しました。座標系と Bloch 波法 (CBED・STEM・EBSD) の付録、GitHub Issues で報告された問題とその対処方法、実際の操作画面のスクリーンショットも追加しました。
- アプリ全体で用語、単位、ステータス表示を統一しました。また、従来の数値入力欄 (NumericUpDown) を共通の数値入力欄 (NumericBox) に置き換えました。

## v.4.931 (2026-05-19)

高 DPI の表示設定で起きていた GUI の配置の問題を直しました (https://github.com/seto77/ReciPro/issues/59 を参照)。

- 画面のレイアウトを見直し、ディスプレイの拡大率に合わせて表や指数入力欄のサイズが自動で調整されるようにしました。h・k・l を個別に入力する形式から、各ウィンドウで共通の指数入力欄を使用する形式に変更しました。

## v.4.930 (2026-05-17)

ステレオ投影で大円の描画を修正し、カーソル位置に対応する面指数・方向指数を表示できるようにしました (https://github.com/seto77/ReciPro/issues/58 を参照)。

- 対称性の図の描画を速くしました。

## v.4.929 (2026-05-13)

結晶構造ビューアで対称要素の描画に関する不具合を直し、描画性能を改善しました。

- 対称要素の表示設定パネルを追加し、主軸、鏡映面、映進面を正しく判定できるようにしました。
- SixLabors への依存を除きました。

## v.4.928 (2026-05-09)

結晶構造ビューアに対称要素を描画する機能を追加しました。

- 対称要素図・一般位置図の投影方向と、一般位置図に表示する試行点の座標を指定できるようにしました。図は BMP または EMF 形式でコピーできます。

## v.4.927 (2026-05-04)

「対称性情報」を大幅に拡張し、ITC Vol. A の形式で対称要素と一般位置の模式図を描くようにしました。

- 立方晶系の空間群についても図を表示できるようになりました。らせん軸の判定では、格子のセンタリングに伴う並進も考慮します。六方軸設定での結晶軸の表示を修正しました。
- 「対称性情報」の数式を LaTeX で表示するようにしました。また、対称操作の式の解析に DynamicExpresso を使用するようにしました。

## v.4.926 (2026-04-25)

六方晶系と六方軸を採用した三方晶系の格子面を 4 つの指数 hkil で表す Miller–Bravais 指数に対応しました (https://github.com/seto77/ReciPro/issues/54 を参照)。

- メインウィンドウ、ステレオネット、HRTEM/STEM シミュレータ、Spot ID で 4 指数表記を使用できます。
- 保存された位置が画面の外にあるとき、メインウィンドウを画面の中に戻すようにしました。

## v.4.925 (2026-04-20)

OpenGL の初期化に失敗した場合でも、ReciPro を起動できるようにしました (https://github.com/seto77/ReciPro/issues/55 を参照)。

- Bloch 波法による計算と HRTEM 像の計算を高速化し、ネイティブライブラリのビルド設定を最適化しました。マクロウィンドウで同梱のサンプルの表示を切り替えられます。

## v.4.924 (2026-04-15)

マクロ関連の機能を強化しました。

- マクロのエディタを作り直して同梱のサンプルを付け、マクロのヘルプを整え、連続画像の枚数の設定の不具合を直しました。
- 独自のスピンボタンを導入し、高 DPI 環境でのレイアウトの崩れを修正しました。また、ReciPro を使用した研究で引用を推奨する論文の書誌情報を CITATION.cff に記載しました。

## v.4.923 (2026-04-05)

小さな不具合を直しました。

- リリース用のワークフローを再構成しました。

## v.4.922 (2026-04-05)

インストーラのパッケージを大幅に小さくしました。

- GitHub Actions で配布用ファイルをビルドし、リリースを公開するようにしました。アプリの更新確認機能がバージョンを正しく認識できるように、リリースタグの先頭に「v.」を付けます。

## v.4.921 (2026-04-01)

EBSD シミュレーションを改善し、多くの小さな不具合を直しました。

## v.4.919 (2026-03-20)

OpenGL の描画と EBSD シミュレーションを改善し、多くの小さな不具合を直しました。

- OpenGL の描画用コントロールと描画オブジェクトを作り直しました。また、Bloch 波法による EBSD の計算処理とネイティブライブラリを更新しました。

## それ以前のバージョン {#それ以前の版}

以下の 1 行の要約は、ReciPro の **ヘルプ ▸ バージョン履歴** に出るものと同じです。2011 年の ver4.10 より後は英語で書いています (原文のまま載せます)。

### 2026

- **ver4.918** (2026/03/13) Improved the Native Library to enable automatic switching between non-AVX, AVX2 and AVX512.
- **ver4.917** (2026/03/05) Added several 'Macro' functions (see https://github.com/seto77/ReciPro/issues/36).
- **ver4.916** (2026/01/14) Fixed an issue with loading Crystallography.Native.dll.

### 2025

- **ver4.915** (2025/12/25) Improved: Equivalent axes/planes can be color-coded in 'Stereonet'.
- **ver4.914** (2025/12/21) Added: 'TEM holder simulation' to 'Diffraction Simulator'. Miller-Bravais index option to 'Stereonet'. (see https://github.com/seto77/ReciPro/issues/52)
- **ver4.913** (2025/12/12) Fixed bugs on program update and crystal database functions.
- **ver4.912** (2025/12/10) Updated AMCSD database. Improved to run on Windows on ARM64.
- **ver4.910** (2025/11/26) Updated: .Net Desktop Runtime 9 to 10. Fixed minor bugs.
- **ver4.909** (2025/10/29) Fixed a minor bug.
- **ver4.907** (2025/10/28) Fixed a minor bug.
- **ver4.906** (2025/09/26) Fixed a minor bug. Renewed the Eigen library.
- **ver4.905** (2025/09/14) Added several 'Macro' functions.
- **ver4.904** (2025/08/04) Fixed a minor bug.
- **ver4.903** (2025/05/29) Improved the 'Crystal Database' function. COD has been available.
- **ver4.902** (2025/05/13) Fixed a minor bug.
- **ver4.901** (2025/04/10) Added several 'Macro' functions (ReciPro.Crystal.\*). See https://seto77.github.io/ReciPro/en/20-macro/.
- **ver4.900** (2025/04/08) Fixed a minor bug.
- **ver4.899** (2025/04/01) Added some built-in functions for macro (see https://github.com/seto77/ReciPro/issues/45).
- **ver4.898** (2025/03/04) Added right-click menus for the selected crystal. Fixed a bug related to https://github.com/seto77/ReciPro/issues/44.
- **ver4.897** (2025/01/30) Improved: The macro function has been enhanced. See https://seto77.github.io/ReciPro/en/20-macro/.
- **ver4.896** (2025/01/17) Fixed some bugs on OpenGL renderings.

### 2024

- **ver4.895** (2024/11/14) Updated: .Net Desktop Runtime 8.0 to 9.0. Updated the bundled crystal database.
- **ver4.894** (2024/11/01) Fixed bugs on the 'Diffraction Simulator' and 'HRTEM/STEM simulator' (thanks to lukmuk-san and Nakamura-san!).
- **ver4.892** (2024/10/04) Added several 'Macro' functions.
- **ver4.891** (2024/09/06) Added the function to simulate electron trajectories based on the Monte Carlo method.
- **ver4.890** (2024/08/10) Improved 'Macro' functions.
- **ver4.889** (2024/08/09) Fixed bugs on the 'Diffraction Simulator'.
- **ver4.888** (2024/08/07) Added the 'Kikuchi line pairs' projection mode to the 'Stereonet' simulation. (see https://github.com/seto77/ReciPro/issues/35)
- **ver4.887** (2024/07/30) Fixed a minor bug.
- **ver4.886** (2024/07/20) Added horizontal/vertical flip and color inversion functions for 'Diffraction Simulator'  (see https://github.com/seto77/ReciPro/issues/35).
- **ver4.885** (2024/06/20) Fixed a bug and typo in the 'Diffraction Spot Information' (see https://github.com/seto77/ReciPro/issues/34, thanks to tianyu-liu-san).
- **ver4.884** (2024/05/24) Fixed a bug in the calculations of dynamical theory.
- **ver4.883** (2024/04/06) Fixed minor bugs in the 'CBED setting'. Update bundled libraries.
- **ver4.882** (2024/03/16) Improved GUI in the 'Diffraction simulator'. (see https://github.com/seto77/ReciPro/issues/30, thanks to lukmuk-san)
- **ver4.881** (2024/03/11) Checked security problem (see https://github.com/seto77/ReciPro/issues/31).
- **ver4.880** (2024/03/09) Improved GUI in the 'Diffraction simulator'. (see https://github.com/seto77/ReciPro/issues/30, thanks to lukmuk-san)
- **ver4.879** (2024/03/05) Fixed GUI in the 'HRTEM/STEM simulator'. (see https://github.com/seto77/ReciPro/issues/29, thanks to JingshanDu-san)
- **ver4.878** (2024/02/13) Added options for saving movies.
- **ver4.877** (2024/02/11) Added: Back Laue camera mode (X-ray diffraction) (see https://github.com/seto77/ReciPro/issues/28). Improved registry read/write behaviour at startup.

### 2023

- **ver4.876** (2023/12/21) Fixed an issue where icon images were not displayed correctly.
- **ver4.874** (2023/12/08) Improved 'Structure Viewer': Double-clicking on an atom to display its coordination environment, etc.
- **ver4.873** (2023/12/07) Improved the bounds options on 'Structure Viewer'.
- **ver4.871** (2023/11/29) Fixed bugs on 'Structure Viewer'.
- **ver4.870** (2023/11/21) Target framework has been changed to .Net Desktop Runtime 8.0.
- **ver4.869** (2023/10/26) Added the function to simulate the Ewald sphere and the reciprocal vectors to 'Diffraction Simulator'.
- **ver4.868** (2023/10/23) Fixed an issue with text rendering using OpenGL (see https://github.com/seto77/ReciPro/issues/26).
- **ver4.867** (2023/08/04) Improved the interface of SpotID v2 (see https://github.com/seto77/ReciPro/issues/25).
- **ver4.866** (2023/08/01) AVX2 support temporarily suspended. Fixed a bug when using AMD Radeon GPUs.
- **ver4.865** (2023/06/23) Fixed: GUI issues when changing language.
- **ver4.864** (2023/06/19) Added: the length and F (structure factor) of the g vector are displayed when the spot is double-clicked (see https://github.com/seto77/ReciPro/issues/21).
- **ver4.862** (2023/05/16) Fixed minor bugs. Improved macro functions. Added command-line options.
- **ver4.861** (2023/04/12) Added macro functions to automate various tasks (mainly 'Diffraction Simulator' at the moment).
- **ver4.860** (2023/04/06) Improved CIF file loading compatibility (see https://github.com/seto77/ReciPro/issues/19).
- **ver4.859** (2023/03/31) Fixed a minor bug on HRTEM/STEM simulation.
- **ver4.858** (2023/03/30) Fixed a minor bug on HRTEM/STEM simulation.
- **ver4.857** (2023/03/30) Improved several features on HRTEM/STEM simulation.
- **ver4.856** (2023/03/23) Fixed minor GUI bugs on HRTEM/STEM simulation.
- **ver4.855** (2023/03/23) Added a feature to save simulation conditions in HRTEM/STEM simulation.
- **ver4.854** (2023/03/11) Fixed minor GUI bugs on HRTEM/STEM simulation.
- **ver4.853** (2023/03/09) Corrected errors in formulas in STEM simulations. Added LA-CBED calculation mode.
- **ver4.852** (2023/03/04) Fixed minor GUI bugs on HRTEM/STEM simulation.
- **ver4.851** (2023/03/02) Fixed minor GUI bugs on HRTEM/STEM simulation.
- **ver4.850** (2023/03/01) Improved STEM simulation. If you find anything wrong with the STEM simulation, please report anything!
- **ver4.849** (2023/02/11) Improved: Overall speedup with SIMD calculation.

### 2022

- **ver4.848** (2022/12/28) Added the function to convert the current space group to a convertible space group. Fixed minor bugs on 'Spot ID v1'.
- **ver4.847** (2022/12/23) Added functions to save/copy images for 'Spot ID v2'.
- **ver4.845** (2022/12/20) Fixed minor bugs. Improved compatibility for reading Tiff format files.
- **ver4.843** (2022/11/29) Fixed minor bugs.
- **ver4.841** (2022/11/16) Target framework has been changed to .Net Desktop Runtime 7.0.
- **ver4.840** (2022/11/10) Fixed a bug that occurred when starting 'Diffraction Simulator' (see https://github.com/seto77/ReciPro/issues/16).
- **ver4.839** (2022/11/07) Added a function to simulate X-ray precession camera.
- **ver4.838** (2022/10/21) Improved compatibility of importing CIF files.
- **ver4.837** (2022/10/20) Added a function to output superstructure.
- **ver4.836** (2022/08/30) The compiler for C\+\+ code was changed to Clang.
- **ver4.835** (2022/08/09) Improved compatibility for reading DM3 format files.
- **ver4.834** (2022/07/08) Improved the function to generate movies.
- **ver4.833** (2022/06/24) Added the function to generate movies for 'Structure Viewer'.
- **ver4.832** (2022/06/23) Added the function to render stereonet projection with OpenGL.
- **ver4.831** (2022/05/14) Fixed minor bugs on the HRTEM function.
- **ver4.830** (2022/04/14) Some libraries are updated. Improved the HRTEM function (see https://github.com/seto77/ReciPro/issues/13).
- **ver4.829** (2022/01/04) Minor update on 'Spot ID v2' (see https://github.com/seto77/ReciPro/issues/11).

### 2021

- **ver4.828** (2021/12/15) Updated the crystal database.
- **ver4.827** (2021/12/01) Fixed a CultureInfo problem. (see https://github.com/seto77/ReciPro/issues/10)
- **ver4.826** (2021/11/18) Fixed minor bugs.
- **ver4.820** (2021/11/12) Target framework has been changed to .Net Desktop Runtime 6.0.
- **ver4.819** (2021/10/27) Improved the interface of Kikuchi line simulation. Speed up & fix bug on the dynamical diffraction simulator.
- **ver4.817** (2021/09/17) Fixed minor bugs.
- **ver4.815** (2021/09/02) Improved: User interfaces and tooltips.
- **ver4.814** (2021/08/29) Fixed minor bugs: Drawing overlapping area of CBED disks (see https://github.com/seto77/ReciPro/issues/8).
- **ver4.813** (2021/08/28) Fixed minor bugs on HRTEM simulation (see https://github.com/seto77/ReciPro/issues/9).
- **ver4.812** (2021/08/17) Changed GUI. Fixed minor bugs.
- **ver4.811** (2021/08/10) Fixed minor bugs on HRTEM simulation (see https://github.com/seto77/ReciPro/issues/7).
- **ver4.810** (2021/08/07) Fixed minor bugs.
- **ver4.809** (2021/07/16) Fixed minor bugs. Renewed AMCSD database, and improved loading speed of the database.
- **ver4.808** (2021/07/08) Fixed a minor bug about a compile option for native (c\+\+) codes.
- **ver4.807** (2021/07/06) Fixed minor bugs. Improved a rendering speed of 'Structure Viewer'.
- **ver4.806** (2021/05/25) Fixed distribution failure of language resource files.
- **ver4.802** (2021/05/24) Target framework has been changed to .Net Desktop Runtime 5.0.
- **ver4.800** (2021/05/20) Fixed bugs on native (c\+\+) codes. Changed CBED interface.
- **ver4.799** (2021/05/10) Fixed bugs on native (c\+\+) codes.
- **ver4.798** (2021/05/03) Fixed bugs on the 'Diffraction simulator'.
- **ver4.797** (2021/03/24) Fixed a bug on the 'Database' function.
- **ver4.795** (2021/03/09) Fixed a bug on the CBED calculation code.
- **ver4.794** (2021/03/08) Added new algorithm for CBED calculation (matrix exponential method)
- **ver4.793** (2021/02/26) Fixed bugs in 'Diffraction simulator'.

### 2020

- **ver4.792** (2020/12/28) Fixed a bug on 'Parallels Desktop' for Mac (OpenGL drawing problem).
- **ver4.791** (2020/11/06) Fixed a bug in Kikuchi line drawing. Improved speed of 'Structure Viewer' drawing.
- **ver4.790** (2020/11/02) Improved: GUI of 'Diffraction Simulator'.
- **ver4.789** (2020/10/26) Improved: Speed up drawing of 'Diffraction Simulator'.
- **ver4.788** (2020/10/20) Fixed a bug when calculating electron diffraction for crystals in AMCSD.
- **ver4.787** (2020/10/19) Fixed bugs in 'Powder Diffraction'.
- **ver4.786** (2020/10/10) Fixed bugs in 'Crystal Database' and improved the ’Find spots' function in 'Spot ID'.
- **ver4.785** (2020/10/06) Fixed a problem on OpenGL with Radeon Vega graphics.
- **ver4.784** (2020/10/01) Updated the manuals (both English and Japanese).
- **ver4.783** (2020/09/08) Fixed a bug on GUI.
- **ver4.782** (2020/08/19) Fixed a bug on OpenGL.
- **ver4.781** (2020/08/19) Loosen the restrictions on OpenGL requirements. (OpenGL 1.3 or higher)
- **ver4.780** (2020/08/18) Fixed a bug when exporting face-centered symmetry to CIF format.
- **ver4.779** (2020/07/08) Added a crystal database function, which manages 20698 crystals from AMCSD database. Fixed a bug on a dll file.
- **ver4.778** (2020/06/07) Fixed a bug on importing CIF file.
- **ver4.777** (2020/06/06) Improved GUI of the main window and 'structure viewer'.
- **ver4.776** (2020/05/30) Improved: Speed up rendering of 'Structure viewer'.
- **ver4.775** (2020/05/19) Improved: Rendering of text label in OpenGL windows. Fixed: Stereonet drawing.
- **ver4.774** (2020/05/15) Fixed bugs for Wyckoff position discriminator for trigonal and hexagonal symmetries.
- **ver4.773** (2020/05/12) Improved importing CIF file.
- **ver4.772** (2020/05/12) Changed: Open GL 1.5 (or higher) is required for 'Structure Viewer'.
- **ver4.771** (2020/05/10) Changed: Open GL 3.3 (or higher) is required for 'Structure Viewer'.
- **ver4.770** (2020/05/09) Improved rendering quality of 'Structure Viewer'.
- **ver4.769** (2020/05/06) Improved GUI on 'Structure Viewer'.
- **ver4.768** (2020/05/06) Improved GUI on 'Structure Viewer'.
- **ver4.767** (2020/05/05) Improved rendering speed of 'Structure Viewer' and fixed some bugs.
- **ver4.766** (2020/05/02) Improved GUIs on 'Structure Viewer' and fixed bugs on 'Spot ID'.
- **ver4.765** (2020/04/26) Improved 'Rotation geometry' and fixed 'Stereonet'.
- **ver4.764** (2020/04/12) Improved GUI, and fixed minor bugs.
- **ver4.763** (2020/03/31) Minor bugs fixed.
- **ver4.762** (2020/03/19) Minor bugs fixed.
- **ver4.761** (2020/03/14) Minor bugs fixed.
- **ver4.760** (2020/03/03) Minor bugs fixed.
- **ver4.756** (2020/03/02) Minor bugs fixed.
- **ver4.755** (2020/03/01) Changed: Distribution site is changed to GitHub.
- **ver4.747** (2020/02/29) Improved: Diffraction simulator.
- **ver4.746** (2020/02/28) Improved: Diffraction simulator.
- **ver4.745** (2020/02/16) Fixed a minor bug of Diffraction simulator.
- **ver4.744** (2020/02/05) Improved interfaces of Diffraction simulator.
- **ver4.743** (2020/02/02) Improved interfaces of Diffraction simulator.
- **ver4.742** (2020/01/06) A minor improvement on SpotID.

### 2019

- **ver4.741** (2019/12/12) Fixed a minor bug on SpotID.
- **ver4.740** (2019/12/07) Fixed a minor bug on TDS calculation.
- **ver4.739** (2019/10/24) Fixed a minor bug on 'Diffraction Simulator'.
- **ver4.733** (2019/10/17) Fixed a minor bug on 'Diffraction Simulator'.
- **ver4.731** (2019/09/24) Fixed minor bugs on HRTEM image simulation and Spot ID.
- **ver4.729** (2019/09/16) Improved interfaces of HRTEM image simulation.
- **ver4.728** (2019/09/15) Improved interfaces of HRTEM image simulation.
- **ver4.725** (2019/09/11) Improved calculation speed of HRTEM image simulation.
- **ver4.720** (2019/09/09) Improved calculation speed of HRTEM image simulation.
- **ver4.718** (2019/09/08) Fixed minor bugs on HRTEM image simulation.
- **ver4.715** (2019/09/08) Fixed minor bugs on HRTEM image simulation.
- **ver4.714** (2019/09/07) Improved calculation speed of HRTEM image simulation.
- **ver4.713** (2019/09/06) Fixed minor bugs on HRTEM image simulation.
- **ver4.711** (2019/09/04) Improved: HRTEM image simulation. Transmission cross coefficient model is added.
- **ver4.704** (2019/09/03) Improved: HRTEM image simulation. Through-focus/defocus mode is now available.
- **ver4.703** (2019/08/26) Added: HRTEM image simulation is now available. Many thanks to Dr. Ohtsuka.
- **ver4.694** (2019/08/18) Fixed minor bugs on 'Diffraction Simulator'. Changed .Net framework version to 4.8
- **ver4.693** (2019/08/06) Fixed minor bugs on 'Spot ID'
- **ver4.692** (2019/08/05) Improved function on 'Spot ID'
- **ver4.687** (2019/08/02) Improved calculation speed for the PED simulation
- **ver4.686** (2019/07/24) Fixed minor bugs in PED simulation
- **ver4.683** (2019/07/20) Added a function: In 'Diffraction Simulator', precession electron diffraction (PED) mode is now available.
- **ver4.682** (2019/07/18) Fixed a minor bug (eigen solver did not properly work).
- **ver4.681** (2019/07/08) Fixed minor bugs on 'Spot ID'
- **ver4.680** (2019/07/06) Added 'Rotation Geometry' form.
- **ver4.670** (2019/06/12) Improved functions on 'Spot ID'.
- **ver4.669** (2019/05/17) Fixed minor bugs.
- **ver4.668** (2019/04/25) Fixed minor bugs.
- **ver4.667** (2019/04/21) Fixed minor bugs.
- **ver4.664** (2019/04/19) Fixed minor bugs.
- **ver4.663** (2019/04/16) Fixed minor bugs.
- **ver4.662** (2019/04/12) Fixed minor bugs.
- **ver4.661** (2019/04/11) Fixed minor bugs.
- **ver4.660** (2019/04/10) Changed the installer. ClickOnce version will not be maintained in the future.
- **ver4.654** (2019/04/09) Improved the update function for zip version.
- **ver4.653** (2019/04/08) Fixed minor bugs.
- **ver4.652** (2019/04/04) Fixed minor bugs.
- **ver4.651** (2019/03/27) Corrected typos of Wyckoff positions and site symmetries in some space groups.
- **ver4.650** (2019/03/25) Minor bugs fixed.
- **ver4.649** (2019/03/18) Minor bugs fixed & Improved calculation speed of dynamic diffraction intensity.
- **ver4.648** (2019/03/11) Fixed minor bugs and improved a calculation speed on 'Spot ID'
- **ver4.647** (2019/03/10) Fixed minor bugs on 'Spot ID'
- **ver4.646** (2019/03/08) Fixed minor bugs on 'Spot ID'
- **ver4.645** (2019/03/07) Fixed minor bugs on 'Spot ID'
- **ver4.643** (2019/03/06) Fixed minor bugs on 'Spot ID'
- **ver4.642** (2019/03/05) Improved calculation speed of 'Spot ID'
- **ver4.641** (2019/03/04) Improved calculation speed of 'Spot ID'
- **ver4.64** (2019/03/03) Changed Visual Studio version to 2019.
- **ver4.636** (2019/03/01) Improved some functions in 'Spot ID'.
- **ver4.635** (2019/02/28) Improved some functions in 'Spot ID'.
- **ver4.634** (2019/02/27) Improved some functions in 'Spot ID'.
- **ver4.633** (2019/02/26) Improved some functions in 'Spot ID'.
- **ver4.632** (2019/02/22) Improved some functions in 'Spot ID'.
- **ver4.631** (2019/02/21) Fixed minor bugs. (copy functions in 'Structure Viewer' and 'Spot ID')
- **ver4.630** (2019/02/20) Fixed a minor bug. Changed .Net framework version to 4.7.2.
- **ver4.629** (2019/02/20) Added a function: OpenGL can be manually disabled by pressing 'CTRL' key on startup.
- **ver4.628** (2019/02/19) Fixed a bug of calculations of anisotropic Debye-Waller effects.
- **ver4.627** (2019/02/17) Minor bug fixed.
- **ver4.625** (2019/02/13) Fixed minor bugs.
- **ver4.624** (2019/02/09) Added: Check routine of OpenGL version.
- **ver4.622** (2019/02/06) Minor improvements.
- **ver4.621** (2019/02/05) Minor bug on the 'Spot ID' function fixed.
- **ver4.620** (2019/02/05) Minor bug on the 'Spot ID' function fixed.
- **ver4.619** (2019/02/03) Minor bug (in Bethe method) fixed.
- **ver4.618** (2019/01/28) Minor bug fixed.
- **ver4.617** (2019/01/26) Minor bug fixed.
- **ver4.616** (2019/01/25) Minor bug fixed.
- **ver4.615** (2019/01/22) Improved: A simulated CBED pattern can be saved as Tiff (32-bit float) format.
- **ver4.614** (2019/01/22) Improved: Detailed results of the Bethe method calculation can be displayed.
- **ver4.613** (2019/01/19) Minor improvements on dynamic compression mode.
- **ver4.612** (2019/01/11) Minor improvements on dynamic compression mode.
- **ver4.611** (2019/01/08) Fixed a minor bug on a TDS calculation.
- **ver4.61** (2019/01/05) Improved a dynamic simulation of electron diffraction. A TDS (thermal diffuse scattering) effect is now calculated properly

### 2018

- **ver4.602** (2018/12/23) Improved 'Structure viewer'.
- **ver4.601** (2018/12/20) Improved 'Structure viewer'.
- **ver4.6** (2018/12/17) Replaced OpenGL libraries. From this version, Open GL 4.3 (or higher) is required.
- **ver4.515** (2018/11/20) Modified some inconsistencies.
- **ver4.514** (2018/10/25) Minor bug fixed.
- **ver4.513** (2018/10/22) Improved calculation speed for CBED.
- **ver4.512** (2018/10/19) Added a solver library for CBED calculation.
- **ver4.511** (2018/10/18) Minor improvements to CBED calculation.
- **ver4.51** (2018/10/16) Minor improvements to CBED calculation.
- **ver4.50** (2018/10/16) Added a dynamic simulation mode (CBED pattern) by the Bethe method (beta). Many thanks to Dr. Ohtsuka & Dr. Igami!
- **ver4.42** (2018/10/11) Minor improvements.
- **ver4.41** (2018/10/05) Fixed minor bugs about the Bethe method.
- **ver4.40** (2018/09/23) Added a dynamic simulation mode (SAED pattern) by the Bethe method (beta).
- **ver4.372** (2018/09/10) Minor bug fixed.
- **ver4.371** (2018/08/27) Fixed bugs on 'Single Crystal Diffraction' form. (thx Dr.Sakamoto)
- **ver4.362** (2018/03/30) Minor improvements.
- **ver4.361** (2018/03/23) Minor improvements.
- **ver4.36** (2018/03/19) Improved: 'TEMID' is capable of selection of multiple crystals. (need Ctrl \+ Click).
- **ver4.35** (2018/03/01) Improved an algorithm of 'Diffraction Simulator'.
- **ver4.346** (2018/02/23) Minor bug fixed.
- **ver4.345** (2018/02/22) Minor bug fixed.
- **ver4.344** (2018/02/22) Minor bug fixed.
- **ver4.343** (2018/02/22) Minor bug fixed.
- **ver4.342** (2018/02/21) Added some options on 'Diffraction Simulator' to enable copying the detector area.
- **ver4.341** (2018/02/21) Fixed a minor bug.
- **ver4.34** (2018/02/20) Improved. 'Diffraction Simulator' is now capable of selection of multiple crystals. (need Ctrl \+ Click)
- **ver4.334** (2018/02/19) Fixed minor bugs.
- **ver4.333** (2018/02/19) Fixed minor bugs.
- **ver4.332** (2018/02/13) Fixed minor bugs.
- **ver4.331** (2018/02/08) Fixed minor bugs.
- **ver4.33** (2018/02/07) Improved: Rotation state is individually preserved for each crystal.
- **ver4.32** (2018/02/05) Added: The nearest zone axis can be shown in the main form.
- **ver4.317** (2018/02/03) Fixed minor bugs on 'Single crystal diffraction' form.
- **ver4.316** (2018/01/26) Fixed minor bugs on 'Single crystal diffraction' form.
- **ver4.312** (2018/01/25) Improved 'Single crystal diffraction' form.
- **ver4.311** (2018/01/20) Improved the 'Overlap picture' function on 'Single crystal diffraction' form.
- **ver4.31** (2018/01/19) Changed graphics interface for 'Single crystal diffraction' form from OpenGL to GDI\+, and then the metafile (vector object) of diffraction patterns can be exported to your clipboard. The 'Overlap picture' function is now under construction

### 2017

- **ver4.30** (2017/12/24) Changed graphics interface for 'Stereonet' form from OpenGL to GDI\+, and then the metafile (vector object) of stereonet can be exported to your clipboard.
- **ver4.29** (2017/09/01) Added 'Point Spread' mode on 'Single Crystal Diffraction'.
- **ver4.283** (2017/05/28) Fixed a small bug on 'Strain control' function.
- **ver4.282** (2017/05/26) Added 'Strain control' function.
- **ver4.281** (2017/04/26) Improved SACLA simulation on 'Single Crystal Diffraction'.

### 2016

- **ver4.280** (2016/12/31) Improved a compatibility for CIF format.
- **ver4.279** (2016/12/18) Fixed minor bugs.
- **ver4.278** (2016/05/17) Improved 'Powder Diffraction' and fixed minor bugs.
- **ver4.277** (2016/01/14) Changed .Net Framework version to 4.6.

### 2015

- **ver4.276** (2015/12/24) Fixed a minor bug on initial loading.
- **ver4.275** (2015/12/23) Fixed a minor bug on initial loading.
- **ver4.273** (2015/12/22) Fixed a minor bug on initial loading.
- **ver4.272** (2015/12/18) Fixed a minor bug on input form for rhombohedral settings.
- **ver4.271** (2015/12/11) Fixed a minor bug on Wyckoff positions
- **ver4.270** (2015/09/25) Fixed a minor bug on 'Structure Viewer'.(thx Dr. Fukui)
- **ver4.269** (2015/06/30) Added: Back Laue camera simulation.
- **ver4.268** (2015/05/13) Fixed a minor bug on reading \*.ipa files.
- **ver4.267** (2015/03/25) Fixed a minor bug on single diffraction simulation
- **ver4.266** (2015/03/18) Fixed a bug on Debye-Waller factor calculations (thx Dr. Koga)
- **ver4.265** (2015/03/13) Fixed a bug about the calculation of the Wyckoff position of P63/mmc. (thx Dr. Nagasako)
- **ver4.264** (2015/03/07) Improved 'Spot ID' function.
- **ver4.263** (2015/01/28) Improved 'Spot ID' function.
- **ver4.262** (2015/01/26) Updated help files.
- **ver4.261** (2015/01/24) Improved: a support of DM4 file on 'Spot ID'.
- **ver4.26** (2015/01/23) Added a new function, 'Spot ID', where diffraction spots could be semi-automatically identified.

### 2014

- **ver4.252** (2014/11/11) Fixed: minor bugs.
- **ver4.251** (2014/11/10) Fixed: minor bugs.
- **ver4.25** (2014/11/06) Added: SACLA EH5 optics for single crystal diffraction mode.
- **ver4.242** (2014/10/27) Fixed a bug on scattering factor information.
- **ver4.241** (2014/10/21) Fixed minor bugs on OpenGL calculations.
- **ver4.24** (2014/07/14) Improved 'Powder Diffraction'. (but not all functions are implemented yet)

### 2013

- **ver4.234** (2013/12/17) Improved language option
- **ver4.233** (2013/10/28) Improved appearance for >100% DPI scaling
- **ver4.232** (2013/10/15) Improved appearance for >100% DPI scaling
- **ver4.231** (2013/08/10) Fixed minor bugs on OpenGL.
- **ver4.23** (2013/03/28) Improved structure viewer.
- **ver4.221** (2013/02/26) Changed address of help page.
- **ver4.22** (2013/02/25) Added: Update check function
- **ver4.21** (2013/02/21) Added: CIF file export function

### 2012

- **ver4.202** (2012/12/20) Fixed a small bug.
- **ver4.201** (2012/12/19) Fixed a small bug.
- **ver4.20** (2012/12/17) Fixed OpenGL library.
- **ver4.191** (2012/12/05) Fixed minor bugs.
- **ver4.19** (2012/08/11) Improved: appearance in TEMID window.
- **ver4.184** (2012/06/22) Added: 'Reset registry keys' function was added in the 'Option' menu
- **ver4.183** (2012/06/03) Bug Fix
- **ver4.182** (2012/06/01) Bug Fix
- **ver4.181** (2012/05/31) Bug Fix
- **ver4.18** (2012/05/23) Improved: speed up of calculation of Debye ring simulation.

### 2011

- **ver4.17** (2011/12/28) Improved: Space groups A1, B1, C1, and F1 were added.
- **ver4.161** (2011/12/05) Fixed: a small bug on Debye ring simulation was fixed.
- **ver4.16** (2011/12/04) Improved: speed up of calculation of Debye ring simulation.
- **ver4.15** (2011/11/24) Improved: Stricter polycrystalline diffraction pattern can be calculated considering beam convergence and monochromaticity.
- **ver4.142** (2011/11/20) Improved: Stereonet simulator can draw vectors of specified indices selected by users.
- **ver4.141** (2011/11/07) Fixed: PolycrystallineDiffractionSimulation
- **ver4.14** (2011/11/01) Fixed the critical mistake on polycrystalline diffraction simulation: Intensity calculation was corrected.
- **ver4.131** (2011/11/01) Fixed: Y axis direction on polycrystalline diffraction simulation form was corrected.
- **ver4.13** (2011/10/31) Improved: Polycrystalline diffraction simulation; Fixed: File->Close function.
- **ver4.12** (2011/10/31) Improved: Polycrystalline diffraction simulation
- **ver4.113** (2011/10/30) Fixed a bug: projection buttons on main form in Japanese mode
- **ver4.112** (2011/10/21) Fixed a bug when sending crystal data.
- **ver4.111** (2011/10/17) Fixed problems on Single Crystal Diffraction form.
- **ver4.11** (2011/10/12) Fixed problems on import CIF format.
- **ver4.10** (2011/10/12) Added language option. English and Japanese are available.
- **ver4.00** (2011/07/19) 同位体組成の入出力と中性子線回折の強度計算に対応しました。
- **ver3.922** (2011/07/05) CrystalInformationがはみ出していたバグを修正
- **ver3.921** (2011/07/05) 昨日の変更を微修正。空間群情報(Symmetry info.)と構造因子(Scattering factor)を分けて表示するようにしました。
- **ver3.92** (2011/07/04) メインツールバーに「Detailed Information」を付けました。空間群の情報や、構造因子を表示できます。
- **ver3.91** (2011/05/10) TEMIDで、等価な軸の判定ミスがありました。修正。
- **ver3.90** (2011/04/21) DiffractionSimulator周りを改良。なかなか完成とまではいきませんが、とりあえず。
- **ver3.811** (2011/02/29) DiffractionSimulator周りを改良(中)。まだ途中ですが、要望があったので、とりあえず公開

### 2010

- **ver3.81** (2010/11/18) ヘルプページのリンク先を変更。内容は鋭意作成中です。
- **ver3.80** (2010/11/08) 初回起動時にバックグラウンドでネイティブコードを生成するように変更。二回目以降の起動が早くなります。
- **ver3.701** (2010/11/08) 三斜晶系の対称性のコーディングミスを修正
- **ver3.70** (2010/11/07) 起動を高速化。多分数倍は速くなったと思います。
- **ver3.62** (2010/07/21) StereoNet投影でSchmidtネット(等積投影)に対応しました。
- **ver3.61** (2010/05/09) 開発環境をVS2010にしました。
- **ver3.60** (2010/01/07) 結晶がランダムに配向したときのデバイリングパターンを表示できるようにしました。

### 2009

- **ver3.59** (2009/12/24) 原子位置の計算に一部ミスがありました（特に複合格子の対称性）ので修正
- **ver3.58** (2009/10/20) アプリ間の結晶データ送信が正常に行えなかったバグを修正
- **ver3.57** (2009/09/26) Diffraction Simulatorでプリセッションカメラ(ZOLZ)を表示できるようにしました。&& X線の強度計算に対応
- **ver3.56** (2009/09/24) Electron Diffractionで画像をオーバーラップして表示できるようにしました。
- **ver3.55** (2009/09/03) 64bit OSに対応しました。
- **ver3.54** (2009/06/01) ステレオネット描画の部分で色を変更できないバグを修正
- **ver3.53** (2009/03/11) 回折スポットの励起誤差、結晶構造因子を表示できるようにしました。表示が込み合ってしまうので、選択表示できるように考え中です。
- **ver3.52** (2009/03/10) CIFファイルの読み込みバグを修正

### 2008

- **ver3.51** (2008/10/30) 'Apply to same elements'の機能にバグがあったので修正しました。
- **ver3.50** (2008/08/31) 画像保存にバグがありましたので修正しました。
- **ver3.49** (2008/08/27) StructureViewerで、凡例や結晶軸の画像も保存できるようにしました。
- **ver3.48** (2008/08/27) Irregularな空間群A-1,B-1,C-1,I-1,F-1に対応しました。& StructureViewerの画像が保存できなかったのを修正。
- **ver3.47** (2008/08/26) StructureViewerで背景色、文字色を変更できるようにしました。& 前回終了時の色を読み込むようにしました。
- **ver3.46** (2008/08/20) CIFファイルの読み込み不具合を修正しました。
- **ver3.45** (2008/07/10) 大円描画機能を追加（というか復活)
- **ver3.44** (2008/06/20) 作者異動に伴いメールアドレスなど変更
- **ver3.43** (2008/04/29) 初期結晶ファイル中のSiO2 (CaCl2構造)の格子定数が間違っていたのを修正しました。
- **ver3.42** (2008/04/22) 読み込む/書き込む結晶を選択することができるようにしました。
- **ver3.41** (2008/04/13) Smapのoutデータが読めなくなっていたバグを修正
- **ver3.40** (2008/02/28) Structure Viewerで原子の配位状況を表示するようにしました。
- **ver3.39** (2008/02/24) 電子線回折強度の計算速度を若干高速化
- **ver3.38** (2008/02/23) 電子線回折強度の運動学的理論計算に対応しました。計算速度はこれから向上させていきます。
- **ver3.37** (2008/02/12) 結晶ファイルのドラッグドロップ対応&外部連携強化&デザイン変更
- **ver3.36** (2008/02/07) バグ修正&デザイン変更
- **ver3.35** (2008/01/29) ワイコフ位置の計算部分のバグ修正(いつまで見つかるやら…)。
- **ver3.34** (2008/01/28) ワイコフ位置の計算部分のバグ修正。
- **ver3.33** (2008/01/28) FormElectron(電子回折)の初期表示時に解像度設定がおかしくなってしまうのを修正 (永田さん、ありがとうございます)
- **ver3.32** (2008/01/25) 起動時にヒントをだせるようにしました。
- **ver3.31** (2008/01/21) 配布元を変更しました
- **ver3.30** (2008/01/21) TEMIDの結果をダブルクリックすると回転角に反映する機能を追加
- **ver3.29** (2008/01/18) ボタンイメージを入れてみました。
- **ver3.28** (2008/01/16) 一部デザインがおかしかったのを変更
- **ver3.27** (2008/01/14) デザインを変更
- **ver3.26** (2008/01/10) 原子が一個だった時、凡例がうまく表示できなかったバグを修正
- **ver3.26** (2008/01/08) フォームの誤動作を修正
- **ver3.25** (2008/01/07) 内部形式を変更 \+ 格子定数、原子位置の誤差に対応

### 2007

- **ver3.24** (2007/12/26) StructureViewerで原子選択後右クリックで、原子の配位環境を表示できるようにした (ほかのところにも拡張予定)
- **ver3.23** (2007/12/26) ElectronDiffractionで面間隔、逆格子原点からの距離を表示できるようにした
- **ver3.22** (2007/12/21) StructureViewerで原子の凡例が表示できるようにしました。
- **ver3.21** (2007/11/12) StructureViewerでBondの一部が表示されないことがあったバグを修正
- **ver3.20** (2007/11/12) StructureViewerにアニメーション(自動回転)機能追加。
- **ver3.19** (2007/11/09) メインウィンドウに結晶軸の方向を表示するようにしました。
- **ver3.18** (2007/11/07) 印刷機能を付けました。
- **ver3.17** (2007/11/07) StructureViewerで単位格子の稜が一本表示されていなかったバグを修正。ToolTipを充実。
- **ver3.16** (2007/11/03) Stereonet, ElectronDiffractionで画像を保存、コピー機能追加 & 。ElectronDiffractionで色を変更できないバグを修正
- **ver3.15** (2007/10/27) 共通フォーム&コントロールの部分を分離しDLL化した
- **ver3.14** (2007/10/26) カメラ長が変更できなかったバグを修正
- **ver3.13** (2007/09/26) SMAP(http://www.sci.hokudai.ac.jp/~hiro/)の構造解析データを直接読み込めるようにしました。
- **ver3.12** (2007/08/21) Structure ViewerのLattice Plane表示がおかしいバグを修正 && 全体的に速度向上
- **ver3.11** (2007/08/21) 突如落ちるなどのバグをさらにさらに改善。今度こそ？
- **ver3.10** (2007/08/15) 下記のバグをさらに改善。文字描画が難しい・・・
- **ver3.09** (2007/08/14) StereoNet, ElectronDiffractionがたまに止まってしまうバグを改善
- **ver3.08** (2007/08/08) OpenGL関係でバグ修正
- **ver3.07** (2007/08/07) StereoNet,ElectronDiffractionをOpenGL描画に変更しました。速くなりましたがまだバグがあるかも・・・
- **ver3.06** (2007/07/05) 結晶軸計算のバグを修正
- **ver3.05** (2007/07/05) TEMID部分の機能を追加(対称性チェック、複数パターンからの抽出など)
- **ver3.04** (2007/06/22) ホームページアドレスを変更
- **ver3.03** (2007/06/22) 選択している対称性に関する情報を表示できるようにしました。
- **ver3.02** (2007/06/21) 結晶データをPDIndexerと同一形式のxmlファイルでリスト化して読み込めるようにしました。
- **ver3.01** (2007/06/10) Electron diffraction, TEMIDフォームを追加
- **ver3.00** (2007/05/30) ベータ版作成。ver2.40から大幅に作り直す。未だ道の途中

### 2004

- **ver2.40** (2004/05/13) StereoNetに大円描画機能追加&&StereoNet,Geometricsにワイコフ位置情報を追加

### 2003

- **ver2.31** (2003/11/12) バグフィックス&&StereoNet, Diffractionの改良
- **ver2.30** (2003/11/12) データベース機能を追加&&設定ファイルの形式変更&&StereoNet, Diffraction の画像出力機能追加
- **ver2.20** (2003/10/28) 菊池線表示機能追加&&一部デザイン変更
- **ver2.12** (2003/10/23) バグフィックス
- **ver2.11** (2003/10/13) 一部のデザインを変更&&描画部の高速化とバグフィックス
- **ver2.10** (2003/10/04) TemIDのデザイン(パターン入力部)を改良&&Helpファイルを充実
- **ver2.00** (2003/09/28) 開発環境を「.Net Framework」に変更&&画像解析機能追加&&TemID解析結果をステレオネット、逆格子空間に反映する機能を追加

### 2002

- **ver1.05** (2002/05/01) Tilt,Azimuth,Rotationの説明ダイアログ追加&&Ewald球の半径の調節スライドバーを追加&&逆格子点表示をスピードアップ&&バグフィックス
- **ver1.04** (2002/04/22) 逆空間を表示する機能を追加&&バグフィックス
- **ver1.03** (2002/03/30) ステレオネットの拡大縮小機能を追加&&空間群の間違いを訂正&&バグフィックス
- **ver1.02** (2002/03/28) ステレオネットの機能を追加&&バグフィックス
- **ver1.01** (2002/03/14) 空間群の間違いを訂正&PHOTO間のリンクボタン追加&3点の回折斑点から解析するモード追加
- **ver1.00** (2002/03/03) 暫定動作バージョンを作成
