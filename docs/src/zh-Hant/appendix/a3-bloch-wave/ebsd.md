# EBSD 計算

EBSD（電子背向散射繞射）使用與 CBED 和 STEM 相同的 Bethe/布洛赫波核心，但問題的提法不同。CBED 和 STEM 是**入射束問題**：一束電子波從試樣外部進入，並計算其出射波。EBSD 是**出射方向問題**：在試樣內部經歷了非彈性散射的電子作為背向散射電子射出，計算所要回答的是有多少強度沿每個外部方向離開。

ReciPro 利用互易定理，將出射方向問題轉換為一般的入射束問題。程式先計算方向空間中的**主圖樣**（master pattern），再結合蒙地卡羅模擬所得的深度、能量與方向權重，以及偵測器幾何，形成偵測器圖樣。

---

## 用互易定理改寫問題

如果直接計算從內部源點 $\mathbf r_n$ 到外部方向 $\widehat{\mathbf s}$ 的振幅，那麼對每一個源點都需要一個單獨的散射問題。這並不現實。

依互易定理，從 $\mathbf r_n$ 出發的電子在遠場方向 $\widehat{\mathbf s}$ 的振幅，等於從外部沿 $-\widehat{\mathbf s}$ 入射的互易波在 $\mathbf r_n$ 的振幅。此互易波是一般的 Bethe／布洛赫波解。將它記為 $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$，則對於彼此不同調的局域源，沿 $\widehat{\mathbf s}$ 方向的 EBSD 強度可寫為

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

其中 $\sigma_n(E,z)$ 是在原子位置 $\mathbf r_n$ 附近、於能量 $E$ 和深度 $z$ 處發生非彈性散射進入背向散射通道的權重。這些源項作為強度相加，而不是作為同調振幅之和相加，因為假定非彈性散射會破壞不同源位置之間的相位關係。

---

## Master Pattern

EBSD 主圖樣把上式中取決於晶體的動力學繞射部分儲存在方向網格上。對局域背向散射源，沿出射方向累計至路徑長度 $t$ 的強度為

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

其中 $u$ 為沿出射方向量得的距表面距離。原子位置 $\mathbf r_n$ 的局域背向散射源權重為

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

其中 $k_{vac}$ 為電子在真空中的波數，$\gamma_{\mathrm{rel}}$ 為相對論修正因子，$\Omega$ 為晶胞體積，$\mathrm{occ}_n$ 為佔有率。吸收散射因子 $f'_{n,\mathrm{back}}(\mathbf 0)$ 在 $\mathbf g=\mathbf h=\mathbf 0$ 時，將熱漫散射（TDS）在後半球積分求得。權重 $w_n$ 的單位為 nm⁻¹，與蒙地卡羅模擬所得的深度和能量分布分開處理。

程式會在各原子位置求出互易布洛赫波的值，

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

隨後程式建立布洛赫波對矩陣

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

以及解析的厚度積分

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

由此算出主圖樣

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

在分母接近零的退化極限下，$\mathcal F_{jj'}(t)\to t$。

---

## 方向空間取樣

主圖樣描述晶體座標系中各方向的強度分布，尚未投影至偵測器。ReciPro 用等面積的 Roşca–Lambert 投影對該方向空間進行取樣，並將 $+Z$ 與 $-Z$ 兩個半球儲存為各自獨立的平面陣列。等面積取樣減小了兩極與赤道之間的密度偏差。

此階段的主圖樣取決於晶體結構、加速電壓、路徑長度、能量、背向散射源模型與吸收模型，尚未套用圖樣中心、螢幕位置等偵測器幾何條件。

---

## 蒙地卡羅權重與偵測器圖樣

要得到接近實測結果的 EBSD 偵測器圖樣，須依各深度、能量與方向的出射背向散射電子數對主圖樣加權。將路徑長度區間 $(t_{j-1},t_j]$ 的輸運權重記為

$$W_j(E;\widehat{\mathbf s})$$

並以 $\widehat{\mathbf s}(\mathbf p)$ 表示偵測器像素 $\mathbf p$ 對應到晶體座標系中的方向。採用預設的合成模型時，套用其他修正前的強度為

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

上式對能量和路徑長度區間做離散加總。省略方向與能量引數後，區間平均值為

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

蒙地卡羅模擬追蹤電子的彈性散射、非彈性散射、能量損失及從試樣表面逸出的過程，並建立背向散射電子的深度、能量和出射方向分布。源深度可取最後一次非彈性散射（預設）、最後一次輸運事件或最後一次退相干事件的深度。若未發生所選事件，就採用最後一次輸運事件。三種模式均採用出射能量。

### 源深度與路徑長度

依互易定理，方向 $\widehat{\mathbf s}$ 的主圖樣可視為沿 $-\widehat{\mathbf s}$ 入射的平面波問題求解，並且對每個方向都把晶體表面視為垂直於 $\widehat{\mathbf s}$。因此其厚度座標 $t$ 是沿出射方向量測的長度。與此不同，蒙地卡羅給出的源深度 $z$ 是沿傾斜試樣表面的法線方向量測的深度。設出射方向與表面法線的夾角為 $\chi$、$\mu=\cos\chi$，則深度為 $z$ 的源沿出射方向到表面的路徑長度為

$$t=\frac{z}{\mu}$$

ReciPro 以指數分布 $\propto e^{-z/\lambda_z(E)}$ 擬合各出射方向區間、各能量的深度分布，在每個偵測器像素用該像素的 $\mu$ 換算出 $\lambda_t=\lambda_z/\mu$，將所得分布在深度陣列範圍內正規化，再對主圖樣的各厚度區間積分。上式中的 $W_j$ 結合了該路徑長度區間的權重與能量、出射方向分布。各像素的權重同時取決於該像素的 $\mu$ 和 $\widehat{\mathbf s}$。出射方向越接近平行於表面（$\mu$ 越小），從相同深度射出的電子到達表面前行經的路徑就越長，權重也越偏向較厚的切片。

自動設定的深度陣列以到達偵測器之電子的路徑長度 $z/\mu$ 的第 99.9 百分位數（無條件進位至 2 位有效數字）為上限，由越靠近表面越密的 40 個不等間距點組成。

---

## 背向散射源與吸收模型

啟用 **非局域背向散射源**（`IncludeTDSBackground`）時，程式以非局域源取代上述局域源。ReciPro 會將每對繞射束的 TDS 貢獻在後半球積分，角度範圍為

$$\pi/2\leq\theta\leq\pi$$

由此得到矩陣 $U'_{\mathrm{back}}$。若 $\boldsymbol\psi$ 為互易波各束的振幅向量，則每單位路徑長度的強度為 $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$。將此強度沿路徑長度積分，即得主圖樣。

當啟用 `UseNonLocalAbsorption` 時，吸收位能不再僅作為 $U'_{\mathbf g-\mathbf h}$ 處理，而是作為依賴於方向和束對的非局域形式處理。這可以提高精度，但同時也需要為主圖樣網格中的各個方向重建吸收矩陣，因此可能顯著增加計算時間。

---

## 實用參數

- **束數**：束數過少會丟失菊池帶細節和 HOLZ 帶結構。低指數晶帶軸可能需要數百束。
- **深度和能量陣列**：如果它們比蒙地卡羅權重 $W_j(E;\widehat{\mathbf s})$ 的變化尺度更粗，則與能量相關的帶寬以及通道深度效應會被平均掉。
- **偵測器幾何**：圖樣中心、螢幕距離和試樣傾斜決定了映射 $\widehat{\mathbf s}(\mathbf p)$，因此即使主圖樣不變，偵測器圖樣也可能改變。
- **從互易定理看主圖樣**：主圖樣須經蒙地卡羅加權並投影到偵測器上，才會形成偵測器圖樣。
- **非局域背向散射源**：勾選（預設）時採用非局域模型，取消勾選時採用局域模型。兩種模型都考慮熱漫散射造成的背向散射。

## 另請參閱

- [動力學計算（共用核心）](calculation.md)
- [附錄 A3. 用布洛赫波法處理動力學繞射](index.md)
- [12. EBSD 模擬](../../12-ebsd-simulation.md)
