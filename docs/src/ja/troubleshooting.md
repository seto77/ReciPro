# トラブルシューティング

ReciProでよくある問題と解決方法です。以下の項目の多くは [GitHub の Issue](https://github.com/seto77/ReciPro/issues) に寄せられた質問やバグ報告に基づいており、修正されたバージョンが分かるものは併記しています。

> **多くの問題は[最新版](https://github.com/seto77/ReciPro/releases/latest)に更新するだけで解決します。** ReciProは頻繁に更新されており、下記のバグの多くは報告から数日で修正されています。

---

## 起動時の問題

### 症状: プロセスは動いているのにウィンドウが表示されない

ReciProは起動している（タスクマネージャーに表示される）のに、ウィンドウが画面に現れない。

**原因**: ウィンドウが画面外に開いている — モニター構成や表示スケールを変更した後などに起きる、Windowsの表示座標の問題です。(Issue [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**解決方法**:

1. **タスクマネージャー** を開く
2. プロセス一覧から **ReciPro** を探す
3. 右クリックして **最大化** を選択する

ウィンドウがメインディスプレイ上に表示されます。なお **切り替え** / **前面に表示** / **最小化** では解決せず、**最大化** だけが有効です。

### 症状: ReciProが起動しない・クラッシュする・固まる

**原因**: 多くの場合OpenGLの初期化に失敗しているか、レジストリ／設定値の破損が起動を妨げています。

**解決方法**（上から順に試してください）:

1. **OpenGLを無効化**: **Ctrl** キーを押しながら起動するとOpenGLを無効にして立ち上がります。v4.925 以降では、OpenGL の初期化に失敗しても、3D 機能を無効にして ReciPro を起動できるようになりました。
2. **設定のリセット**: ReciPro を起動できる場合は、**オプション → レジストリを初期化 (要再起動)** を使うと、登録済みのマクロを残したまま設定をリセットできます。起動できない場合は、レジストリエディタで `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` キーを削除してから ReciPro を再起動します。**キーを削除すると、登録済みのマクロも削除されます。**
3. **クリーン再インストール**: ReciProをアンインストールし、以下のフォルダがあれば削除（`<user>` はユーザー名に置き換え）してから再インストールします。
   - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
   - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **最新版に更新** する。

これらで解決しない場合、OS環境自体が原因の可能性があります。PCの情報（CPU・GPU・Windowsのバージョン）を添えて [Issue を立てて](https://github.com/seto77/ReciPro/issues) ください。

---

## OpenGL関連

### 症状: 起動時に画面が真っ黒、またはクラッシュする

**原因**: GPUが非対応、またはリモートデスクトップ環境。

**解決方法**:

- 今回の起動だけ無効にするには、**Ctrl** を押しながら ReciPro を起動します。
- 次回以降も無効にするには、**オプション ▸ OpenGLによる全てのレンダリングを無効化 (要再起動)** にチェックを入れ、ReciPro を再起動します。

無効にしている間は、メインウィンドウの **結晶構造ビューア** と **回転ジオメトリ** のボタンが使えなくなり、メインウィンドウの 3D の軸の表示も消えます。**回折シミュレータ**・**ステレオネット**・**EBSDシミュレータ** などほかのウィンドウの 3D 表示も空白になります。

### 症状: 内蔵GPUや古いGPU（Intel/AMD）で描画に失敗する

**原因**: 一部の内蔵GPU（AMD Radeon Vega、Intel UHD など）で、古いビルドではOpenGLの初期化に問題がありました。(Issue [#2](https://github.com/seto77/ReciPro/issues/2))

**解決方法**: 最新版に更新してください。v4.781 で必要な OpenGL の最低バージョンを引き下げ、v4.785 で内蔵 GPU での初期化に関する不具合を修正しました。v4.925 以降は、OpenGL の初期化に失敗しても ReciPro が異常終了しないようになりました。GPUドライバの更新も有効です。

### 症状: 描画品質が低い

**解決方法**: GPUドライバを最新版に更新してください。最低要件は OpenGL 1.3 で、OpenGL 4.3 対応の外付けGPUを推奨します（[動作環境](index.md) 参照）。

---

## .NET ランタイム

### 症状: アプリケーションが起動しない

以下は、v.4.952 以降の ReciPro についての説明です。それより古い版では、必要な .NET Desktop Runtime が違います（下の「原因」を参照）。

**原因**: 必要な .NET Desktop Runtime がインストールされていません。v.4.952 以降の通常のインストーラで導入した ReciPro には **.NET Desktop Runtime 11.0** が必要です（古い版では、v.4.910〜v.4.951 は 10.0、v.4.895〜v.4.909 は 9.0 が必要です。Issue [#43](https://github.com/seto77/ReciPro/issues/43)）。

**解決方法**: <https://dotnet.microsoft.com/download/dotnet/11.0> から **Desktop Runtime**（多くのPCはx64）をダウンロード・インストールしてください。

### 症状: Microsoftのダウンロードページにアクセスできない

**解決方法**: ランタイムのインストーラを直接ダウンロードできます。[.NET 11.0 ダウンロードページ](https://dotnet.microsoft.com/download/dotnet/11.0) から、ご使用のアーキテクチャ向けの **Windows Desktop Runtime X64** を選んでください。(Issue [#49](https://github.com/seto77/ReciPro/issues/49))

---

## インストール

### 症状: 管理者権限なしでインストール／アンインストールしたい

**補足**: 管理者権限は不要です。ショートカットやユーザー固有のファイルは、各ユーザー専用のフォルダ（例: `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` やデスクトップ）に配置されます。(Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## 表示・レイアウト

### 症状: ボタンやパネルが見切れる・隠れる、レイアウトが崩れる

例えば、一部の古いバージョンで Spot ID v2 の **スポット同定** ボタンが隠れる、バージョン情報などのウィンドウでボタンや文字の配置が崩れる、といった症状です。(Issue [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

**原因**: 2026 年前半の一部のバージョンにあった、表示スケールと文字の大きさに関する不具合です。

**解決方法**:

- Windowsの**表示スケールを100%**に設定する（多くの場合これでレイアウトが戻ります）。
- 応急処置として、**ウィンドウのサイズを変える**（例: 縦に縮める）と隠れたコントロールが現れます。
- 最新版に更新する。最新版でも崩れるウィンドウがあれば、ウィンドウの名前と表示スケールを添えて [Issues](https://github.com/seto77/ReciPro/issues) で知らせてください。

---

## 動力学計算

### 症状: 計算が非常に遅い、またはメモリ不足

**原因**: ブロッホ波の数が多すぎる、または画像サイズが大きすぎる。

**解決方法**:

- STEM の行列共有では、**角度分解能** を **自動** にする。必要なければ **EDX マップを計算** をオフにし、収束半角・検出器の外角・試料の厚さが必要以上に大きくないか確かめる。STEM の入射方向別や HRTEM では **回折波の数** を減らす（少ない数から試し、増やしても像や強度が変わらなくなる数を使う。STEM では 1000 本以上のビームが必要になることもあります）
- STEM シミュレーションでは、必要に応じて画像の幅と高さのピクセル数を減らす
- メモリを大量に使用しているほかのアプリを閉じる

### 症状: HAADF-STEM像が真っ黒になる

**原因**: 原子変位パラメータ (B) が 0 に設定されている。

**解決方法**: 原子変位パラメータが 0 や未入力になっていないか確認し、文献などで分かっている値を入れてください。TDS強度の計算には 0 でない B が必要です。値が分からないときの試算には B = 0.5 Å² 程度が使えます。

---

## 回折シミュレータ {#diffraction-simulator}

### 症状: 回折パターンが真っ白／何も描画されない

**原因**: たいていは拡大しすぎているか、入射波のエネルギーが範囲外です。(Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**解決方法**:

- メイン描画領域を**右クリック**するか、ホイールを手前に回して縮小する（[21. キーボード・マウスショートカット](21-shortcuts.md) 参照）。
- 右側の **線源** パネルで入射波のエネルギーを確認する。X線は約 1–100 keV、電子線は約 10–1000 keV が適切です。

---

## ファイル入出力

### 症状: CIFファイルが読み込めない

**解決方法**:

- CIFファイルの書式が正しいか確認してください
- ファイルを **結晶情報** 領域にドラッグ＆ドロップしてみてください
- 一部の非標準的なCIF拡張はサポートされていない場合があります

### 症状: dm3/dm4ファイルが読み込めない、または「'System.Single' から 'System.Double' へキャストできません」エラーが出る

**原因**: DM3/DM4 形式には複数の種類があり、以前のバージョンの ReciPro では読み込めないファイルがありました。(Issue [#15](https://github.com/seto77/ReciPro/issues/15))

**解決方法**: 最新版に更新してください。DM3の読み込み互換性は v4.835 で改善されました。それでも読み込めない場合は、[ファイルを送って](https://github.com/seto77/ReciPro/issues) いただければ対応を検討します。

### 症状: dm3/dm4ファイルのスケールが正しくない

**解決方法**: DigitalMicrograph で画像のスケールの校正値を確認してください。ReciPro は画像ファイルに記録されたメタデータから校正値を読み取ります。値が正しくない場合は、**光学系** パネルでピクセルサイズと、必要に応じてカメラ長を手動で設定してください。

---

## レジストリのリセット

設定が破損した場合：

1. **オプション → レジストリを初期化 (要再起動)** を選択
2. ReciProを再起動 — ウィンドウ位置、波長、カメラ長などがデフォルトにリセットされます (登録したマクロは残ります)

---

## よくある質問

### Mac版（やLinux版）はありますか？ {#mac-linux}

公式版はありません。ReciProは **.NET Desktop Runtime** に依存しており、これは現在Windowsでしか動作しません。(Issue [#12](https://github.com/seto77/ReciPro/issues/12))

ただし非公式な方法として、**win-x64版ポータブルZIP**（[リリースページ](https://github.com/seto77/ReciPro/releases/latest) で入手可能）を、Wineラッパーの **Sikarugir** と OpenGL互換ドライバ **Mesa3D** と組み合わせることで、macOS（Apple Silicon）上で動作したという報告があります。Windowsライセンスや仮想マシンは不要です。ユーザーによる導入手順が <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> で公開されています。

なお、この方法は公式サポート外で、動作の完全な検証はされていません。一部の記号（Å・上付き文字・矢印など）が文字化けする既知の問題があります。

**記号（Å・上付き文字・矢印）の文字化けを直すには:** 原因は、ReciProが通常使うWindowsのフォント（Segoe UI・Yu Gothic UI など）がWine環境に無く、Wine内蔵の代替フォントが一部の科学記号に対応していないことです。ReciProは **Wine環境を検知すると自動的に、収録範囲の広いフォントへ切り替えます**。したがって、必要なフォントを Wine の仮想 Windows 環境（Wine prefix）にインストールするだけで解消します。

1. **DejaVu Sans** / **DejaVu Serif**（Å・上付き・矢印・分数ラベルを収録）を導入します。日本語UIでは **Noto Sans CJK JP**（または **Noto Sans JP**）も導入します。
2. 最も簡単なのは、ダウンロードした `.ttf`/`.otf` を Wine の仮想 Windows 環境のフォントフォルダ（Sikarugirラッパー内の `…/drive_c/windows/Fonts/`）へコピーし、ReciProを再起動する方法です。（`winetricks` でも一部導入できます。）
3. 再起動するとReciProが自動的に認識します。ReciPro側の設定変更は不要です。

フォントを入れない場合、ReciProは既定のフォント名のまま動作するため、悪化することはありません（記号が文字化けしたままになるだけです）。

**この方法の制約と今後の見通し:**

- 試験的に公開している **win-arm64版ZIP** は、Apple SiliconのMacでも**動作しません**。現行のmacOS用Wine（Sikarugirを含む）はx86_64版Windowsバイナリを Rosetta 2 経由で実行する構成で、ARM64版Windowsバイナリを実行する仕組みがないためです。Macでは常に **win-x64版** ポータブルZIPを使ってください。
- Appleは Rosetta 2 の段階的廃止を発表しています。完全な Rosetta 2 を備える最後のバージョンは macOS 27（2026年秋）とされており、macOS 28（2027年秋）以降は現行の「x64版 + Rosetta 2」方式は動作しなくなる見込みです。Wine プロジェクトで macOS 上でネイティブに動作する ARM64 版 Wine の開発が進められているのため、実現すればwin-arm64版ZIPがMacでの後継になる可能性がありますが、現時点では保証できません。

### Windows on ARM（ARM64）で動きますか？ {#windows-on-arm}

はい。2通りの方法があります。

- **ネイティブARM64版（試験的・推奨）**: v4.938 から、ネイティブARM64ビルドのポータブル版（`ReciPro-v.X_arm64.zip`。v.4.939 までは `ReciPro-v.X-arm64.zip`）を[リリースページ](https://github.com/seto77/ReciPro/releases/latest)で公開しています。必要な .NET ランタイムが ZIP に含まれているため、別途インストールする必要はありません。ZIPを書き込み可能なフォルダに展開し、`ReciPro.exe` を実行してください。ダウンロードしたZIPがWindowsにブロックされる場合（Mark of the Web）は、**展開前に**ZIPを右クリック → **プロパティ** → **許可する（Unblock）** にチェック → **OK** としてください（PowerShellでは `Unblock-File .\ReciPro-*arm64.zip`）。詳細は同梱の `README-PORTABLE.txt` を参照してください。
- **x64版をエミュレーションで実行**: 通常のMSIインストーラやwin-x64ポータブルZIPも、ARM64版Windows内蔵のx64エミュレーションで動作します（通常の MSI では .NET Desktop Runtime の x64 版が必要です。win-x64 ポータブル ZIP には同梱されています。v4.913 付近・.NET 10 で動作確認済み）。重い計算はネイティブ版より遅くなります。(Issue [#47](https://github.com/seto77/ReciPro/issues/47))

ネイティブARM64版の注意点:

- 動力学計算は同梱のNEON最適化ネイティブライブラリで実行され、代表的な検証ケースではx64版との差が想定される浮動小数点誤差の範囲内であることを確認済みです。
- 3D表示（結晶構造ビューアなど）は利用できますが、Windows on ARM の OpenGL は Direct3D 12 変換レイヤ（GLOn12 / Mesa）経由でのみ提供されるため、ネイティブOpenGLドライバを持つPCより明らかに低速です。これはプラットフォームの制約であり不具合ではなく、ネイティブARM64ビルドでも変わりません。結晶構造ビューアの **透明度の計算方法** で **高品質 (Per-Pixel Linked List, OpenGL 4.3+)** はこのドライバ構成では特に低速のため、既定の **近似 (Z depth sorting, OpenGL 4.1+)** を推奨します。3D 表示が利用できない場合は、Microsoft Store から「OpenCL, OpenGL, and Vulkan Compatibility Pack」をインストールしてください。
- ARM64版は **macOS + Wine では動作しません**（前項参照）。Macではwin-x64ポータブルZIPを使ってください。

### ReciProを引用するには？

[GitHubリポジトリのページ](https://github.com/seto77/ReciPro) の **Cite this repository** リンクをご利用ください（メタデータは `CITATION.cff` で提供しています）。推奨される引用は次の論文です。

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. doi:[10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139)

(Issue [#33](https://github.com/seto77/ReciPro/issues/33))

---

## バグ報告

バグ報告はこちら: <https://github.com/seto77/ReciPro/issues>

以下の情報を含めてください：

- ReciProのバージョン番号
- 問題を再現する手順
- エラーメッセージやスクリーンショット
