# STEM 模擬

**STEM (Scanning Transmission Electron Microscopy) 模擬**使用布洛赫波法計算掃描穿透式電子顯微鏡影像。

![STEM 模式下的模擬器](../../assets/cap-zh-Hant-auto/FormImageSimulator-stem.png)

> 本頁列出當 **Image mode = STEM** 時於右側出現的所有設定。關於左側的結果顯示、亮度與正規化控制項，請參閱[總覽頁](index.md)。下方僅重複說明 STEM 專屬的**顯示目標**。

---

## 總覽

會聚電子束在試樣上掃描，於每個掃描位置由環形偵測器收集穿透與散射的電子。ReciPro 以布洛赫波法（動力學計算）計算 STEM 影像。

### 計算流程

1. 在每個掃描位置，以布洛赫波法針對會聚探針的每個入射方向計算繞射強度。
2. 將散射強度在偵測器的角度範圍上積分。
3. 可同時計算彈性與熱漫散射 (TDS) 的貢獻。

理論請參閱 [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md)。

---

## 偵測器類型

| 偵測器 | 角度範圍 | 主要貢獻 | 對比 |
|----------|-------------|-------------------|----------|
| **BF**（明場） | 0 – 會聚角 | 彈性 | 相位對比 |
| **ABF**（環形明場） | 會聚角的內側部分 | 彈性 | 對輕元素敏感 |
| **LAADF**（小角環形暗場） | 略在會聚角外側 | 彈性 + TDS | 對應變敏感 |
| **HAADF**（大角環形暗場） | 遠在會聚角外側 | TDS（非彈性） | Z 對比（$\propto Z^2$） |

> **典型偵測器設定**（每一項皆可從 STEM 選項的右鍵選單一鍵設定，全部使用會聚角 α = 25 mrad）：
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## 試樣參數

![試樣參數](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **厚度** : 試樣厚度 (nm)。在 **序列影像** 模式下此值會被忽略。

---

## TEM 條件

![TEM 條件](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| 參數 | 說明 | 預設 / 典型 |
|-----------|-------------|-------------------|
| **加速電壓** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | 加速電壓 (kV)。經相對論修正的電子波長會顯示於旁邊 | 200 kV |
| **散焦 Δf** | 物鏡（探針成形透鏡）的欠焦 (nm) | −57.8 nm |
| **Cs** | 球面像差係數 (mm)。影響探針尺寸 | 0.5–1.0 mm |
| **Cc** | 色像差係數 (mm) | 1.0–2.0 mm |
| **ΔV** | 電子能量分布的半高全寬 (eV) | 0.5–2.0 eV |

> **β（照明半角）在 STEM 模式下停用**，因為會聚角 α 取代了它的角色。散焦與 Cs 透過與 HRTEM 相同的像差函式 $\chi$ 進入探針（負的 Δf = 欠焦；請參閱 [HRTEM 模擬](1-hrtem-simulation.md#tem-conditions)）。**TEM 條件** 的右鍵選單（像差歸零、Scherzer 散焦、顯微鏡預設組）在此也可使用。

---

## STEM 選項（光學）

![STEM 選項（光學）](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

設定會聚探針與環形偵測器的幾何。每個角度於右側也會換算為倒易空間半徑 $\sin\theta/\lambda$ (nm⁻¹) 顯示。

| 參數 | 說明 | 預設 / 典型 |
|-----------|-------------|-------------------|
| **會聚半角 α** | 會聚探針的半角 (mrad)。較大的值會產生較細的探針並改變繞射對比 | 25 mrad（預設）；15–25 mrad |
| **環形偵測器 — 內** | 環形偵測器的內側收集半角 (mrad)。此角度以內的訊號會被排除 | 0（預設）；BF: 0, HAADF: 80 |
| **環形偵測器 — 外** | 環形偵測器的外側收集半角 (mrad)。此角度以外的訊號會被排除 | 20（預設）；BF: 5, HAADF: 250 |
| **有效電子源尺寸 (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | 有效電子源尺寸 (pm)。在計算之後，以高斯摺積套用到每一張 彈性 / TDS / EDX 影像。較大的值會使影像模糊並降低細節對比 | 20 pm（預設） |

偵測器角度只適用於 STEM 參考影像（彈性 / TDS / 彈性 & TDS）；STEM-EDX 分布圖不使用它們。上述預設值僅適用於首次啟動；之後會還原上次使用的值。

---

## STEM 選項（模擬）

![STEM 選項（模擬）](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **切片厚度 (TDS)** : 計算 TDS（熱漫、非彈性）強度時所用的試樣切片厚度（nm，預設 1，範圍 0.1–10）。較小的值較準確但較慢。
- **角解析度** : 入射探針方向的角度取樣解析度（mrad，預設 0.4）。較小的值對探針取樣較細但較慢。探針方向構成 $N\times N$ 的格點，$N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$，其中只計算位於比會聚角大約 5 %（內插用的餘裕）之圓盤內的方向；因此方向數隨 $\alpha/\Delta\alpha$ 的平方增長，是左右計算時間的最主要因素。方塊下方的一行會顯示格點（例如 `格點: 132²`）；收斂實測值參見[探針的角度取樣](../appendix/a3-bloch-wave/stem.md#angular-sampling)。
<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **所用基組** / **落在環內的彈性束** :框底部的兩行，說明目前顯示的 STEM 像所用的繞射束基組；首次計算前顯示「—」。第一行給出束數，以及在晶帶軸入射時各勞厄帶層 *l* 的束數：`l=0` 為零階勞厄帶，正的 *l* 為出現 HOLZ 環的厄瓦爾德球一側（例如 `所用基組: 305 個繞射束（l=-1/0/1: 92/121/92）`）；偏離晶帶軸時則顯示「偏離晶帶軸」。第二行統計中心落在偵測器環內的彈性束數，以及其中 HOLZ 束的數目。在晶帶軸入射時，其下方的第三行給出其束能到達偵測器的最低 HOLZ 環，以及該環帶中有多少個束在基組內（例如 `HOLZ 環 111–114 mrad（l=1）: 環帶 228 個束中的 44 個`）。環帶是該層中被探針會聚錐內某個入射方向精確激發的束（$|Q| \le 2|g_{xy}|\,k\sin\alpha$，近軸估計）；它們從所示的兩個角度之間出射（對嚴格的晶帶軸，從會聚錐中心到邊緣），因此環的彈性強度只能經由這些束進入像。所有反射的結構因子都為零的層（例如 Si [111] 的 *l* = 2）會被跳過，儘管多重散射仍可能使其帶有一些強度；對於大晶胞，環帶由抽樣估計並標以「~」。基組所含的環帶不足一半時，第二、三行顯示為橙色。橙色只是提醒增加束數來確認結果，並不表示結果有誤。預設基組優先選取估計重要度大的束；在 200 kV 的測試中（會聚半角 25 mrad、偵測器 80–200 mrad、厚度 20–80 nm），環帶尚未包含一半時，像平均值與參考計算的差就已經很小。Si [001]（環在 96–99 mrad，環帶 352 個束）：300 個束（含環帶 68 個）時為 1.5 %，600 個束（128 個）時為 1.0 %。Au [001]（111–114 mrad，環帶 228 個束）：300 個束（44 個）時為 2.9 %，600 個束（108 個）時為 1.1 %。Si [111]（*l* = 3，126–129 mrad）：300 個束且完全不含環帶時為 1.6 %。HOLZ 束（*l* ≠ 0）同樣以 g 與 −g 成對選取，只有在該對足夠重要時才加入：200 kV、80 個束時，Si [001] 取 24 個，Si [111] 取 36 個，而 Au [001] 與 SrTiO₃ [001] 一個也不取。基組包含零層的兩側：候選束在 g → −g 下閉合，因此第 −l 層與第 +l 層的束數相同。每一對 g 與 −g 按一階重要度之和排序；重要度為 $\min(1, |U_g/Q_g|)$ 在會聚圓內的平均值，其中 $Q_g$ 包含隨入射方向的變化。此排序決定各勞厄層的束數。隨後零層按 $|g|$ 由小到大以整個殼層填充，並跳過結構因子實際為零的反射，因此總數可能與指定的數目略有不同。巨集屬性 `STEM.HolzBothSides = false` 可回到單側基組（主要是厄瓦爾德球一側；無論用多少束，TDS 強度都會相對偏低百分之幾），實驗性的 `STEM.TdsKernel` 可選擇 TDS 計算的偵測器核。設定這些選項時，第一行會註明。計算後將滑鼠移到狀態列可查看各層的面內範圍；巨集函式 `STEM.BasisSummary()` 傳回相同的明細。

---

## 單張/序列模式

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![單張/序列模式](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **單張影像** : 在目前厚度計算一張 STEM 影像。
- **序列影像** : 產生一系列影像，厚度 / 欠焦會分階段遞變（以 **起始 / 步進 / 數量** 設定；下方的清單也可直接編輯）。

---

## 影像內容

![影像屬性](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **尺寸 (寬×高)** : 掃描影像的像素數（預設 512×512）。本徵解與 $I(Q)$ 的計算（狀態列中的 Stage 1–4）與此值無關；它只影響最後由 $I(Q)$ 係數合成實空間影像的步驟，其成本與 像素數 × $Q$ 向量數 成正比。
- **解析度** : 取樣解析度 (pm/px)。

---

## 繞射波

![繞射波](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Bethe 法所請求的布洛赫波數目（預設 80）。本徵值問題的計算成本隨該數目的立方增加。**預設值用於快速檢視；請增加數目來確認結果。** 下表為與使用 600～2000 個束的參考計算相比，像平均值的差（TDS 與總強度，厚度 20～80 nm 內的最大值；200 kV、會聚半角 25 mrad、偵測器 80～200 mrad、$B$ = 0.5 Å²）。單一像素的偏差可能更大（SrTiO₃ 用 80 個束時為像最大值的 33 %）。參考計算本身對 Fe₃O₄ 也有約 1 % 的不確定度。差值並不總是單調減小，因此請比較三個以上的數目。晶胞較大的晶體（如斜方輝石）可能需要 1000 個以上。對於 BF 與 ABF 像（0～10 與 11～22 mrad），像素誤差的最大值在 300 個束時為 Si 1～2 %、SrTiO₃ 6～11 %，在 600 個束時為 1 % 與 2～4 %。對於 SrTiO₃ 的 EDX 圖（厚度至 39 nm），128 個束時為 3～6 %，300 個束時約為 1 %。 <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | 晶體與方向 | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0.3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## 對比傳遞函數 (STEM) {#ctf-stem}

**TEM 條件** 中的 **對比傳遞函數 (CTF)** 核取方塊會開啟與 HRTEM 模式相同的 CTF 視窗。在 STEM 模式下有兩個選項：

- **同調成像** : 與 HRTEM 一樣繪出 $\sin\chi$、$\cos\chi$、$E_\text{s}$、$E_\text{c}$、PCTF 與 ACTF，但 $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ 取自有效光源尺寸（$\sigma_s$ = FWHM / $2\sqrt{2\ln2}$），且 PCTF / ACTF 在會聚角處截斷。
- **非同調成像** : 繪出非同調傳遞函數；其計算方式是在兩個探針成形光圈的重疊區域上對透鏡函式積分（光圈以 192 × 192 取樣），再乘上 $\exp(-2\pi^2\sigma_s^2u^2)$。

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## STEM 顯示目標（結果側） {#stem-display-target}

![STEM 影像](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

視窗左下角的顯示切換可選擇顯示已計算 STEM 影像中的哪個散射分量（可在不重新計算的情況下切換）。

| 顯示目標 | 說明 |
|----------------|-------------|
| **Elastic** | 僅彈性散射的影像 |
| **TDS** | 僅熱漫散射的影像 |
| **Elastic & TDS** | 彈性 + TDS 的總和 |
| **EDX** | 特徵 X 射線分布圖。欲顯示的譜線（例如 `O-K`）由下方的下拉式選單選擇；*正規化*中的 **EDX 共用**會使同一物理量的通道（殼層通道 = 空位，譜線系 = X 射線光子）採用同一顯示範圍，因此在這些通道之間切換時影像不會重新縮放 |

!!! note
    三幅影像皆由傅立葉求和的實部重建，因此 **Elastic & TDS** 恰為另外兩幅之和。4.944 以前的版本改取絕對值，破壞了這一恆等關係，並使暗像素略微變亮。參見[重建為實數影像](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)。

!!! note "像素值"
    **Elastic**、**TDS**、**Elastic & TDS** 的值是到達偵測器的入射電子比例，涵蓋所有角度的偵測器在厚度 0 時為 1。在*正規化*中取消勾選 **Min** / **Max** 時，這些值會寫入 TIFF，也可透過巨集函式 `STEM.GetImageValues()` 取得。4.956 及以前的版本不是除以入射方向數，而是除以 (div/2)²（div 為方向網格一邊的數目，即**角解析度**下的 `Grid: div²`），因此數值約大 2.7 倍（隨 div 略有變化）。顯示的影像不變。偵測器範圍包含內側角度、不包含外側角度，因此相鄰環形偵測器的影像相加完全一致。

---

## STEM-EDX 元素分布圖 {#stem-edx}

![STEM-EDX 元素分布圖](../../assets/cap-zh-Hant-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

勾選**計算 EDX 分布圖**即可在計算 ADF 型影像的同時計算特徵 X 射線分布圖。這並不是一個獨立的模式：彈性、TDS 與 EDX 訊號皆出自同一次 STEM 計算，之後可在 [STEM 影像](#stem-display-target)中切換顯示，無需重新計算。

沒有元素選擇器：勾選之後，會計算**此晶體在此加速電壓下所有可計算的元素／殼層通道**，核取方塊下方的一行會列出這些通道（例如 `3 張圖: O-K, Mg-K, Al-K`）。當加速電壓在 30–400 kV（隨附資料表的範圍）內、游離邊低於加速電壓、且該殼層在隨附資料的涵蓋範圍內時，該通道即可計算 — K 為 C–Sn (Z = 6–50)、L1–L3 為 Ca–Rn (Z = 20–86)、M1–M3 為 Zn–Rn (Z = 30–86)、M4–M5 為 As–Rn (Z = 33–86)；L 與 M 通道是所收錄各支殼層之和。隨附的資料表為每個通道儲存了散射向量直到 16 Å⁻¹（加速電壓較低時則更短）的完全相對論性游離形狀因子。不進行外插：在計算所需的散射向量超出某一列收錄範圍之處，形狀因子取為 0，並在 EDX 下拉式選單中為該通道標上 ⚠。若沒有任何可計算的通道，計算會被拒絕並顯示說明訊息，而不會產生一張空白的分布圖。

探針方向格點顯示於 *STEM 選項（模擬）* 中 **角解析度** 的下方；勾選 **計算 EDX 分布圖** 期間，還會加上建議的分割數，例如 `格點: 132²（建議: ≥48²）`。此格點由**角解析度**與會聚角決定；參見[探針的角度取樣](../appendix/a3-bloch-wave/stem.md#angular-sampling)。低於建議的分割數時，±q 厄米殘差可能超出容許值而使計算中止，因此該數值會轉為橘色，並在開始計算前顯示確認對話方塊。

!!! warning "數值的意義"
    殼層通道（K、L、M）的分布圖數值是**每個入射電子所產生的內殼層空位數**，未計入螢光產率。勾選 **譜線系 (Kα, Lα…)** 時計算的譜線系（Kα、Kβ、Lα、Lβ、Mα）分布圖數值是**每個入射電子所產生的 X 射線光子數**（全方向，偵測之前）：已計入螢光產率、Coster–Kronig 與輻射級聯以及譜線分支比（xraylib 4.2.1），未計入歐傑級聯。兩者都是模型量，而非預測的 X 射線計數：試樣內的自吸收、偵測器立體角與偵測器效率皆**未**納入。請將分布圖用於觀察空間分布、比較厚度或方位，而不要用於絕對定量。

### 偵測器參數（保留）

**自吸收**、**出射角**與**偵測器**雖已配置於面板上，但目前為停用狀態：它們屬於尚未實作的偵測器模型，先行顯示是為了在該模型完成時面板配置不致移動。它們最終的影響在性質上各不相同：

| 因素 | 單張分布圖內像素間的對比 | 元素分布圖之間的比值 |
|---|---|---|
| 自吸收（出射角） | **會改變** | **會改變** |
| 偵測器窗／死層／效率 | 無影響 | **會強烈改變** |
| 偵測器立體角、束電流、駐留時間 | 無影響 | 無影響 |

最後一列正是 ReciPro 完全不提供束電流與駐留時間設定的原因：它們只是把每張分布圖的每個像素乘上同一個數，在任何比值中都會相消，經顯示正規化之後便看不出任何差別。

### 精度與成本

STEM-EDX 對波數或切片厚度沒有額外限制：它與 ADF 型影像走相同的計算路徑，因此凡是適用於 STEM 的設定同樣適用於 EDX。

精度的拿捏交由使用者掌握，正如波數與角解析度的設定一樣。作為參考，深度積分誤差大致與**切片厚度 (TDS)** 成正比 — 1 nm 時約 2–3 %、2 nm 時約 4–8 %、4 nm 時約 12–23 %（相對於峰值；SrTiO₃、厚度 39 nm）。切片厚度減半，誤差大約減半，深度積分的計算量則大約加倍。

設定了像差時（例如 Cs = 1 mm 加 Scherzer 欠焦、α = 25 mrad），像差相位會在探針方向格點上快速振盪，即使格點很細，STEM-EDX 也可能以 *non-Hermitian residual* 錯誤拒絕執行——這一拒絕是為了保護分布圖不受百分之幾量級的格點偽影影響。請減小 Cs 與欠焦（EDX 分布圖的掃描平均完全不依賴像差），或將**角解析度**設得明顯更細並接受更長的計算時間。

---

## 計算成本

STEM 模擬的計算成本很高，因此請適當設定下列參數。

| 因素 | 影響 |
|--------|--------|
| **會聚角** | 較大 → CBED 盤重疊較多 → 成本較高 |
| **布洛赫波** | 本徵值問題的成本隨 N³ 增加 |
| **角度解析度** | 較細 → 較準確，但成本隨 N² 增加 |
| **影像像素 (Size)** | 只影響最後的實空間合成（像素數 × $Q$ 向量數）；Stage 1–4 與其無關 |

---

## 溫度因子的重要性

對於 HAADF-STEM 模擬，原子必須具有非零的等向性溫度因子（德拜-沃勒因子）。請使用已知值，例如文獻中的數值。若該值未知，可在試算時使用 $B \approx 0.5\ \text{Å}^2$。若溫度因子為零，TDS 強度即為零，HAADF 影像便無法正確計算。

預設情況下，環形偵測器的 TDS 訊號採用偵測器核的局域近似。在束數較少的測試中（32 個束、厚度 30 nm、會聚半角 15 mrad），像平均值與使用完整非局域核的計算相比，200 kV 下的 Si 與 Au 相差 −7～−11 %，20 kV 下的 Au 相差 +38 %。參考計算在束方向的取樣上尚未收斂，因此這些數值僅表示符號與大小。使用 HAADF 絕對強度時請考慮這一點。

| 偵測器 | 範圍 | 主要貢獻 |
|----------|-------|-------------------|
| BF, ABF | 會聚角以內 | 彈性 |
| LAADF, HAADF | 會聚角以外 | 非彈性 (TDS) |

---

## 與 Dr. Probe 的比較

已確認 ReciPro 的 STEM 模擬與廣為使用的 Dr. Probe GUI (v1.10) 高度吻合。下圖針對 BF、ABF、LAADF 與 HAADF 偵測器，在一系列厚度（2.96–60.05 nm）下比較兩者，包含無像差（左）以及 Cs = 0.2 mm、欠焦 = −25.9 nm（右）兩種情況。兩套程式在所有偵測器類型與厚度上皆一致。此比較使用 ReciPro v4.854 進行，早於之後對束基組與正規化的變更。

![STEM 模擬比較：Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

更詳細的報告以 PDF 形式提供：[Comparison of STEM simulations by Dr. Probe GUI (v1.10) and ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf)。

---

## 與 py_multislice 的比較

ReciPro 的 STEM-EDX 元素分布圖也與獨立的多層法 / 凍結聲子程式 [py_multislice](https://github.com/HamishGBrown/py_multislice) 進行了比對。下圖比較了 SrTiO₃ [001]、200 kV 下 O-K、Ti-K、Sr-L 的分布圖，涵蓋厚度序列（3.91〜62.48 nm），左側無像差，右側 Cs = 0.2 mm、欠焦 −25.9 nm。

![STEM-EDX 模擬比較：py_multislice 與 ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

在薄樣品極限下，正規化後的分布形狀對 Ti-K 和 Sr-L 一致到 1〜2 %。**總量**相差 ±10〜17 %，原因是兩者的游離截面來自不同來源（ReciPro 用 Bote–Salvat，py_multislice 用 Allen 組的資料表）。ReciPro / py_multislice 之比還隨厚度下降，是因為 ReciPro 的吸收位能模型會移除熱散射電子，而凍結聲子中這些電子仍持續游離——這正是吸收近似用於 EDX 時實際誤差的定量結果。

包含定量曲線與空間頻率分析的完整報告可參見 PDF：[py_multislice 與 ReciPro (v4.945，游離資料集 v3.0.0) 的 STEM-EDX 模擬比較](../../assets/references/STEM_EDX_pyms_comparison.pdf)。

---

## 另請參閱

- [HRTEM/STEM 模擬器（總覽）](index.md)
- [HRTEM 模擬](1-hrtem-simulation.md)
- [位能模擬](3-potential-simulation.md)
- [Appendix A3.4 — STEM calculation](../appendix/a3-bloch-wave/stem.md)
