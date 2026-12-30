# 疑難排解

常見問題與解決方法。許多條目來自 [GitHub issue 追蹤器](https://github.com/seto77/ReciPro/issues) 上的提問與缺陷回報。

> **大多數問題只需更新到[最新版本](https://github.com/seto77/ReciPro/releases/latest)即可解決。**

---

## 啟動與執行

### 症狀：行程正在執行，但沒有出現視窗

**原因**：視窗在螢幕之外開啟，通常發生在更換顯示器或變更顯示縮放之後。（Issues [#50](https://github.com/seto77/ReciPro/issues/50)、[#53](https://github.com/seto77/ReciPro/issues/53)、[#55](https://github.com/seto77/ReciPro/issues/55)）

**解決方法**：

1. 開啟**工作管理員**。
2. 在行程清單中找到 **ReciPro**。
3. 右鍵點按它並選擇**最大化**。

視窗將被帶到主顯示器上。**切換到**、**移到最上層**與**最小化**都*無濟於事*。

### 症狀：ReciPro 無法啟動、當機或在啟動時停止回應

**原因**：最常見的是 OpenGL 初始化失敗，或設定值損壞。

**解決方法**（按順序嘗試）：

1. **停用 OpenGL**：啟動 ReciPro 時按住 **Ctrl** 鍵。
2. **重設設定**：若 ReciPro 能啟動，請選擇 **選項 ▸ 結束時重設登錄設定（重新啟動後生效）** 並重新啟動；已登錄的巨集會保留。若無法啟動，請在登錄檔編輯器中刪除機碼 `HKEY_CURRENT_USER\Software\Crystallography\ReciPro`。**這樣也會刪除已登錄的巨集。**
3. **乾淨重新安裝**：解除安裝 ReciPro，刪除以下資料夾（如果存在；`<user>` 為您的帳戶名稱），然後重新安裝：
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **更新**到最新版本。

如果以上都無濟於事，請連同您的 PC 詳情（CPU、GPU、Windows 版本）一起[提交一個 issue](https://github.com/seto77/ReciPro/issues)。

---

## OpenGL 問題

### 症狀：啟動時黑畫面或當機

**原因**：GPU 不相容或遠端桌面環境。

**解決方法**：

- 僅在本次啟動時停用 OpenGL：啟動 ReciPro 時按住 **Ctrl**。
- 若要之後也保持停用：勾選 **選項 ▸ 停用所有 OpenGL 算繪（需重新啟動）**，然後重新啟動 ReciPro。

停用 OpenGL 期間，**結構檢視器** 與 **旋轉幾何** 按鈕無法使用，主視窗的 3D 座標軸與其他視窗的 3D 檢視也不會顯示。

### 症狀：內建或較舊的 GPU（Intel/AMD）無法算繪

**解決方法**：將 ReciPro 與 GPU 驅動程式更新到最新版本。（Issue [#2](https://github.com/seto77/ReciPro/issues/2)）

### 症狀：算繪品質差

**解決方法**：更新 GPU 驅動程式。最低需求為 OpenGL 1.3；建議使用支援 OpenGL 4.3 的獨立 GPU（請參閱[系統需求](index.md)）。

---

## .NET 執行階段

### 症狀：應用程式無法啟動

**原因**：未安裝所需的 **.NET Desktop Runtime 11.0**（以 MSI 安裝 ReciPro 時）。（Issues [#43](https://github.com/seto77/ReciPro/issues/43)、[#49](https://github.com/seto77/ReciPro/issues/49)）

**解決方法**：從 <https://dotnet.microsoft.com/download/dotnet/11.0> 下載並安裝（選擇 **Desktop Runtime**，大多數 PC 選 x64）。

---

## 安裝

### 症狀：在沒有系統管理員權限的情況下安裝或解除安裝

**注意**：不需要系統管理員權限。捷徑和每個使用者的檔案被放置在您自己的使用者資料夾中（例如 `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` 和桌面）。（Issue [#38](https://github.com/seto77/ReciPro/issues/38)）

---

## 顯示與版面配置

### 症狀：按鈕或面板被裁切 / 隱藏，或版面配置看起來已損壞

**解決方法**：更新到最新版本。（Issues [#56](https://github.com/seto77/ReciPro/issues/56)、[#59](https://github.com/seto77/ReciPro/issues/59)）

如果最新版本中仍有版面配置異常的視窗，以下方法可能使被隱藏的控制項顯示出來。請在 [Issues](https://github.com/seto77/ReciPro/issues) 中回報，並註明視窗名稱與顯示縮放比例。

- 將 Windows **顯示縮放設定為 100%**。
- **調整視窗大小**（例如在垂直方向縮小）。

---

## 動力學計算

### 症狀：非常慢或記憶體不足

**原因**：布洛赫波過多或影像過大。

**解決方法**：

- STEM 使用 **共用矩陣** 時，請將 **角解析度** 設為 **自動**；若不需要分布圖，請取消勾選 **計算 EDX 分布圖**。並確認會聚半角、偵測器外角和試樣厚度沒有超出需要。
- STEM 使用 **逐入射方向** 時，或計算 HRTEM 時，可減少 **繞射波** 的束數（先從較少的束數開始，逐步增加至影像或強度不再變化；STEM 可能需要超過 1000 束）。
- 模擬 STEM 時，減少 **尺寸 (寬×高)** 中的影像像素數。
- 關閉其他佔用大量記憶體的應用程式

### 症狀：HAADF-STEM 影像為黑色

**原因**：原子溫度因子（B）被設定為零。

**解決方法**：TDS 強度需要非零的溫度因子。請輸入已知值（例如文獻值）。若數值未知，試算時可使用 B ≈ 0.5 Å²。

---

## 繞射模擬器 {#diffraction-simulator}

### 症狀：繞射圖樣為空白 / 什麼都沒有繪製

**原因**：通常是檢視放大過度，或入射波能量超出範圍。（Issue [#3](https://github.com/seto77/ReciPro/issues/3)）

**解決方法**：

- 在主繪圖區域**按右鍵**，或將滑鼠滾輪朝自己方向滾動，以縮小（請參閱 [21. 鍵盤與滑鼠快速鍵](21-shortcuts.md)）。
- 在右側的 **波源** 面板中檢查入射波能量：X 射線 ≈ 1–100 keV、電子 ≈ 10–1000 keV 為適宜值。

---

## 檔案輸入/輸出

### 症狀：CIF 檔案無法載入

**解決方法**：

- 檢查 CIF 檔案是否格式良好（某些非標準的 CIF 擴充規格可能不受支援）
- 嘗試將檔案拖放到**晶體資訊**區域

### 症狀：dm3/dm4 檔案無法載入，或出現 "unable to cast … 'System.Single' to 'System.Double'"

**解決方法**：更新到最新版本。如果檔案仍無法載入，請[傳送給我們](https://github.com/seto77/ReciPro/issues)，以便新增支援。（Issue [#15](https://github.com/seto77/ReciPro/issues/15)）

### 症狀：dm3/dm4 檔案顯示的比例尺錯誤

**解決方法**：ReciPro 從內嵌的中繼資料讀取校正。請在 Digital Micrograph 中核實；如果不正確，請在光學面板中手動設定像素大小，必要時也設定相機長度。

---

## 常見問題

### 有 Mac（或 Linux）版本嗎？ {#mac-linux}

沒有官方的 Mac 或 Linux 版本。ReciPro 依賴 **.NET Desktop Runtime**，目前它僅在 Windows 上執行。（Issue [#12](https://github.com/seto77/ReciPro/issues/12)）

作為非官方途徑，據回報，**win-x64 portable ZIP**（[發布頁面](https://github.com/seto77/ReciPro/releases/latest)）藉助 **Sikarugir** Wine 包裝器結合 **Mesa3D** OpenGL 驅動程式，可在 macOS（Apple Silicon）上執行——無需 Windows 授權或虛擬機器。一位使用者發布的設定指南可在 <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> 取得。此配置未獲官方支援，也未經過完全驗證。

**修復亂碼符號（Å、上標、箭頭）：** ReciPro 通常使用的 Windows 字型在 Wine 環境中缺失。安裝以下字型後，ReciPro 會自動使用它們。

1. 下載 **DejaVu Sans** / **DejaVu Serif**，對於日語介面，另下載 **Noto Sans CJK JP**（或 **Noto Sans JP**）。
2. 將 `.ttf`/`.otf` 檔案複製到 Wine prefix 的字型資料夾中（Sikarugir 包裝器內的 `…/drive_c/windows/Fonts/`），然後重新啟動 ReciPro。（`winetricks` 也可以安裝其中一些。）

**限制與展望：**

- **win-arm64** ZIP 在 Mac 上**無法**執行，即使是 Apple Silicon 也不行：當今的 macOS Wine 組建透過 Rosetta 2 執行 x86_64 Windows 二進位檔。
- Apple 正在逐步淘汰 Rosetta 2。macOS 27（2026 年秋季）被宣布為最後一個完整支援 Rosetta 2 的版本，因此此途徑預計從 macOS 28（2027 年秋季）起將不再可用。

### ReciPro 能在 Windows on ARM（ARM64）上執行嗎？ {#windows-on-arm}

可以——有兩條途徑：

- **原生 ARM64 套件（實驗性，建議）**：可攜套件 `ReciPro-v.X_arm64.zip` 發布於[發布頁面](https://github.com/seto77/ReciPro/releases/latest)。將其解壓縮到一個使用者可寫入的資料夾並執行 `ReciPro.exe`（已內含 .NET Runtime）。如果 Windows 封鎖了下載的 ZIP，請在解壓縮*之前*右鍵點按該 ZIP → **內容** → 勾選**解除封鎖** → **確定**（或在 PowerShell 中執行 `Unblock-File .\ReciPro-*arm64.zip`）。詳情見隨附的 `README-PORTABLE.txt`。
- **透過模擬執行 x64 套件**：一般 MSI 安裝版（需要 x64 版 .NET Desktop Runtime）和 win-x64 可攜版 ZIP（已內含執行階段）也可執行。大量計算的執行速度比原生版本慢。（Issue [#47](https://github.com/seto77/ReciPro/issues/47)）

關於原生 ARM64 套件的說明：

- 在具有代表性的驗證案例中，動力學計算的結果在浮點容差範圍內與 x64 組建一致。
- 3D 檢視明顯慢於配備原生 OpenGL 驅動程式的 PC，因為 Windows on ARM 僅透過 Direct3D 12 轉換層提供 OpenGL。在結構檢視器中，請將 **透明模式** 保持在預設的 **Approximate (Z depth sorting, OpenGL 4.1+)**；**High quality (per-pixel linked list, OpenGL 4.3+)** 尤其緩慢。
- 如果 3D 檢視無法啟動，請從 Microsoft Store 安裝「OpenCL, OpenGL, and Vulkan Compatibility Pack」。

---

## 回報缺陷

請在 <https://github.com/seto77/ReciPro/issues> 回報問題，並附上 ReciPro 版本號、重現問題的步驟，以及任何錯誤訊息或螢幕擷取畫面。
