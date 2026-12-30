# トラブルシューティング

よくある問題と解決方法です。多くは [GitHub の Issue](https://github.com/seto77/ReciPro/issues) に寄せられた質問やバグ報告に基づきます。

> **多くの問題は[最新版](https://github.com/seto77/ReciPro/releases/latest)に更新するだけで解決します。**

---

## 起動時の問題

### 症状: プロセスは動いているのにウィンドウが表示されない

**原因**: モニター構成や表示スケールを変更した後などに、ウィンドウが画面外に開いています。(Issue [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**解決方法**:

1. **タスクマネージャー** を開く
2. プロセス一覧から **ReciPro** を探す
3. 右クリックして **最大化** を選択する

ウィンドウがメインディスプレイ上に表示されます。**切り替え** / **前面に表示** / **最小化** では解決しません。

### 症状: ReciProが起動しない・クラッシュする・固まる

**原因**: 多くの場合、OpenGL の初期化の失敗か、設定値の破損です。

**解決方法**（上から順に試してください）:

1. **OpenGLを無効化**: **Ctrl** キーを押しながら起動します。
2. **設定のリセット**: ReciPro を起動できる場合は、**オプション → レジストリを初期化 (要再起動)** を選んで再起動すると、登録済みのマクロを残したまま設定がリセットされます。起動できない場合は、レジストリエディタで `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` キーを削除します。**この方法では、登録済みのマクロも削除されます。**
3. **クリーン再インストール**: ReciProをアンインストールし、以下のフォルダがあれば削除（`<user>` はユーザー名）してから再インストールします。
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **最新版に更新** する。

これらで解決しない場合は、PCの情報（CPU・GPU・Windowsのバージョン）を添えて [Issue を立てて](https://github.com/seto77/ReciPro/issues) ください。

---

## OpenGL関連

### 症状: 起動時に画面が真っ黒、またはクラッシュする

**原因**: GPUが非対応、またはリモートデスクトップ環境。

**解決方法**:

- 今回の起動だけ無効にするには、**Ctrl** を押しながら ReciPro を起動します。
- 次回以降も無効にするには、**オプション ▸ OpenGLによる全てのレンダリングを無効化 (要再起動)** にチェックを入れ、ReciPro を再起動します。

無効にしている間は、**結晶構造ビューア** と **回転ジオメトリ** のボタンが使えなくなり、メインウィンドウの 3D の軸や、ほかのウィンドウの 3D 表示も消えます。

### 症状: 内蔵GPUや古いGPU（Intel/AMD）で描画に失敗する

**解決方法**: ReciPro と GPU ドライバを最新版に更新してください。(Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### 症状: 描画品質が低い

**解決方法**: GPUドライバを最新版に更新してください。最低要件は OpenGL 1.3 で、OpenGL 4.3 対応の外付けGPUを推奨します（[動作環境](index.md) 参照）。

---

## .NET ランタイム

### 症状: アプリケーションが起動しない

**原因**: 必要な **.NET Desktop Runtime 11.0** がインストールされていません（通常のインストーラで導入した場合）。(Issue [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**解決方法**: <https://dotnet.microsoft.com/download/dotnet/11.0> から **Desktop Runtime**（多くのPCはx64）をダウンロード・インストールしてください。

---

## インストール

### 症状: 管理者権限なしでインストール／アンインストールしたい

**補足**: 管理者権限は不要です。ショートカットやユーザー固有のファイルは、各ユーザー専用のフォルダに配置されます（例: `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\`、デスクトップ）。(Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## 表示・レイアウト

### 症状: ボタンやパネルが見切れる・隠れる、レイアウトが崩れる

**解決方法**: 最新版に更新してください。(Issue [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

最新版でも崩れる場合は、次の方法で隠れたコントロールが現れることがあります。ウィンドウの名前と表示スケールを添えて [Issues](https://github.com/seto77/ReciPro/issues) で知らせてください。

- Windowsの**表示スケールを100%**に設定する。
- **ウィンドウのサイズを変える**（例: 縦に縮める）。

---

## 動力学計算

### 症状: 計算が非常に遅い、またはメモリ不足

**原因**: ブロッホ波の数が多すぎる、または画像サイズが大きすぎる。

**解決方法**:

- STEM の行列共有では、**角度分解能** を **自動** にし、必要なければ **EDX マップを計算** をオフにする。収束半角・検出器の外角・試料の厚さが必要以上に大きくないかも確かめる
- STEM の入射方向別や HRTEM では、**回折波の数** を減らす（少ない数から試し、増やしても像や強度が変わらなくなる数を使う。STEM では 1000 本以上必要になることもある）
- STEM シミュレーションでは、画像の幅と高さのピクセル数を減らす
- メモリを大量に使用しているほかのアプリを閉じる

### 症状: HAADF-STEM像が真っ黒になる

**原因**: 原子変位パラメータ (B) が 0 に設定されている。

**解決方法**: TDS強度の計算には 0 でない B が必要です。文献などで分かっている値を入れてください。値が分からないときの試算には B = 0.5 Å² 程度が使えます。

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

- CIFファイルの書式が正しいか確認する（一部の非標準的なCIF拡張はサポートされていない場合があります）
- ファイルを **結晶情報** 領域にドラッグ＆ドロップしてみる

### 症状: dm3/dm4ファイルが読み込めない、または「'System.Single' から 'System.Double' へキャストできません」エラーが出る

**解決方法**: 最新版に更新してください。それでも読み込めない場合は、[ファイルを送って](https://github.com/seto77/ReciPro/issues) いただければ対応を検討します。(Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### 症状: dm3/dm4ファイルのスケールが正しくない

**解決方法**: ReciPro は画像ファイルのメタデータから校正値を読み取ります。DigitalMicrograph で画像の校正値を確認し、正しくない場合は、**光学系** パネルでピクセルサイズと、必要に応じてカメラ長を手動で設定してください。

---

## よくある質問

### Mac版（やLinux版）はありますか？ {#mac-linux}

公式版はありません。ReciProが使う **.NET Desktop Runtime** は、現在Windowsでしか動作しません。(Issue [#12](https://github.com/seto77/ReciPro/issues/12))

非公式な方法として、**win-x64版ポータブルZIP**（[リリースページ](https://github.com/seto77/ReciPro/releases/latest)）を、Wineラッパーの **Sikarugir** と OpenGL互換ドライバ **Mesa3D** と組み合わせることで、macOS（Apple Silicon）上で動作したという報告があります。Windowsライセンスや仮想マシンは不要です。ユーザーによる導入手順が <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> で公開されています。この方法は公式サポート外で、動作の完全な検証はされていません。

**記号（Å・上付き文字・矢印）の文字化けを直すには:** ReciProが通常使うWindowsのフォントがWine環境に無いことが原因です。次のフォントを入れると、ReciProが自動的にそれを使います。

1. **DejaVu Sans** / **DejaVu Serif** を用意します。日本語UIでは **Noto Sans CJK JP**（または **Noto Sans JP**）も用意します。
2. `.ttf`/`.otf` を Wine の仮想 Windows 環境のフォントフォルダ（Sikarugirラッパー内の `…/drive_c/windows/Fonts/`）へコピーし、ReciProを再起動します。（`winetricks` でも一部導入できます。）

**この方法の制約と今後の見通し:**

- **win-arm64版ZIP** は、Apple SiliconのMacでも**動作しません**。現行のmacOS用Wineは、x86_64版Windowsバイナリを Rosetta 2 経由で実行する構成のためです。
- Appleは Rosetta 2 の段階的廃止を発表しています。完全な Rosetta 2 を備える最後のバージョンは macOS 27（2026年秋）とされており、この方法は macOS 28（2027年秋）以降は動作しなくなる見込みです。

### Windows on ARM（ARM64）で動きますか？ {#windows-on-arm}

はい。2通りの方法があります。

- **ネイティブARM64版（試験的・推奨）**: ポータブル版 `ReciPro-v.X_arm64.zip` を[リリースページ](https://github.com/seto77/ReciPro/releases/latest)で公開しています。書き込み可能なフォルダに展開し、`ReciPro.exe` を実行してください（.NET ランタイムは同梱）。ダウンロードしたZIPがWindowsにブロックされる場合は、**展開前に**ZIPを右クリック → **プロパティ** → **許可する（Unblock）** にチェック → **OK** としてください（PowerShellでは `Unblock-File .\ReciPro-*arm64.zip`）。詳細は同梱の `README-PORTABLE.txt` を参照してください。
- **x64版をエミュレーションで実行**: 通常のMSIインストーラ（.NET Desktop Runtime の x64 版が必要）やwin-x64ポータブルZIP（.NET ランタイム同梱）も動作します。重い計算はネイティブ版より遅くなります。(Issue [#47](https://github.com/seto77/ReciPro/issues/47))

ネイティブARM64版の注意点:

- 動力学計算の結果は、代表的な検証ケースでx64版と浮動小数点誤差の範囲内で一致しています。
- 3D表示は、ネイティブOpenGLドライバを持つPCより明らかに低速です。Windows on ARM の OpenGL が Direct3D 12 変換レイヤ経由でのみ提供されるためです。結晶構造ビューアの **透明度の計算方法** は、既定の **近似 (Z depth sorting, OpenGL 4.1+)** を推奨します（**高品質 (Per-Pixel Linked List, OpenGL 4.3+)** は特に低速です）。
- 3D 表示が利用できない場合は、Microsoft Store から「OpenCL, OpenGL, and Vulkan Compatibility Pack」をインストールしてください。

---

## バグ報告

ReciProのバージョン番号、問題を再現する手順、エラーメッセージやスクリーンショットを添えて、<https://github.com/seto77/ReciPro/issues> へお寄せください。
