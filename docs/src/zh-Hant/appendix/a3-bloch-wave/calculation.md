# 動力學計算（共通核心）

本頁說明 ReciPro 的繞射模擬器與成像模擬器共用的**布洛赫波（Bethe）動力學散射核心**。各方法專用的流程見下列頁面：

- [平行束 SAED](#parallel-beam-saed)
- [HRTEM 成像](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

關於其底層理論，請參見[附錄 A3. 布洛赫波法動力學繞射](index.md)。

---

## 常數

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ ：相對論修正因子；$E$ ：加速電壓；$m_0$、$m$ ：電子的靜止質量與相對論質量。
- $\Omega$ ：晶胞體積。
- $k_{vac}$ ：電子在真空中的波數。

---

## 彈性散射的晶體位能

這裡沿用附錄 A2 的相位慣例。以下各式中，第 $\mathbf g$ 列、第 $\mathbf h$ 欄使用 $\mathbf g-\mathbf h$。以 $o_k$ 表示位於 $\mathbf r_k$ 的原子 $k$ 的佔有率，彈性散射晶體位能的傅立葉係數為

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子的**原子散射因子**預設採用 Kirkland 模型。令 $q_K=|\mathbf g|=2s$，各元素的係數為 $a_i,b_i,c_i,d_i$，則

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

使用 Kirkland 係數時，$q_K$ 的單位為 Å⁻¹，算出的 $f_k$ 以 Å 為單位。Peng 的五高斯函數近似式（對離子取有限部分）為

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

而 $T_k$ 為 **Debye–Waller（溫度）因子**。對於等向性溫度因子 $M_k$，

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

而對於異向性的原子位移張量 $\mathbf U$，

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

其二次型為

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

$\mathbf g$ 的笛卡兒分量由倒易基向量和米勒指數得到：

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    繞射模擬器的 **繞射點詳情** 表中顯示的 $U_{\mathbf g}$ 與 $V_{\mathbf g}$ 值是在套用相對論因子 $\gamma$ *之前*的原始值。

---

## 吸收位能（熱漫散射）

考慮熱漫散射（TDS）的虛部（吸收）位能為

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

其中**吸收散射因子**是將彈性散射因子 $f_e$ 在 Ewald 球面上摺積的積分：

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

此處 $\mathbf K$ 是*散射*波向量，在球面 $|\mathbf K| = k_{vac}$ 上取值，$\mathrm d\Omega$ 是其立體角元。以散射向量 $\mathbf K-\mathbf k_{vac}$ 表示，兩個引數為 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 與 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$。ReciPro 以 Gauss–Legendre 求積數值計算此積分。對於 STEM 環形偵測器收集的 TDS，或 EBSD 中的背向散射 TDS，則將**同一被積函數**改為在偵測器的角度範圍（環形區域或後半球）內積分。

!!! note "具有異向性原子位移參數的原子"
    本徵值問題中的吸收使用上式積分的局域形式，即把 $\mathbf g$ 與 $\mathbf h$ 換成 $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$），因此只取決於 $\mathbf G$。對於具有異向性位移張量 $\mathbf U_k$ 的原子，平行束（SAED）、HRTEM、進動（PED）、CBED 與 STEM 計算對每個散射向量直接使用該張量，而不使用純量 $M_k$。原子 $k$ 的貢獻（含 Debye–Waller 因子）為

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    該值不僅取決於 $\mathbf G$，也取決於入射方向。

    - **PED** ：對每個入射方向分別計算。為平均後的反射顯示的 $U'_g$ 是進動軸上的值。
    - **CBED** 與 STEM 的計算方法 **逐入射方向** ：在間隔 8 mrad 的入射方向上計算，其間以內插求得。在測試中，與逐方向計算的差，CBED 的反射強度（相對 RMS）小於 0.001 %，STEM 影像小於 0.0001 %。CBED 的 **繞射點詳情** 中的 $U'_g$ 為盤中心的值。
    - STEM 的計算方法 **逐入射方向** 的偵測器核：環形 TDS 訊號的核同樣使用該張量。在 EDX 游離核中，原子位移只透過 $\mathbf G$ 的 Debye–Waller 因子起作用，因此使用沿 $\mathbf G$ 方向的純量是精確的。
    - STEM 的計算方法 **共用矩陣** ：不使用這種吸收位能，一律使用位移張量（參見 [STEM 計算](stem.md#shared-matrix)）。

    關閉 **選項 ▸ 吸收中直接使用原子位移張量** 時，在整個積分中使用沿 $\mathbf G$ 方向的純量 $M_k$（STEM 的計算方法 **逐入射方向** 的偵測器核亦同）。該形式不是熱位移位能的變異數，因此對異向性很強的原子，吸收矩陣可能出現非物理的負本徵值。該選項不改變 EBSD、ALCHEMI、菊池線、STEM 的計算方法 **共用矩陣**、EDX 游離核，以及運動學 **繞射點詳情** 中的 $U'_g$。**逐入射方向** 的 EDX 分布圖則會因探針傳播的變化而改變。

被積函數中的彈性因子 $f_{e,k}$ 如下。

- **$Z = 1\text{–}86$ 的中性原子** ：在 $0 \le s \le 6$ Å⁻¹ 範圍內使用 **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)；參見[散射因子頁面](../a2-beam-interaction/scattering-factor.md)）的第一原理 $f_e$；超過 $s = 6$ Å⁻¹ 則使用以 Waasmaier–Kirfel X 光因子 $f_0(s)$ 直接計算的 **Mott–Bethe 關係式**。交界處的跳變對 Si、Fe、Au 為 0.005–0.041 %。
- **$Z = 87\text{–}98$** ：低 $s$ 部分使用 **Peng 5-Gaussian 擬合**，並在 $1.5$ 至 $2.5$ Å⁻¹ 之間平滑過渡到 Mott–Bethe 關係式。
- **指定為離子的原子** ：使用中性原子的散射因子，即使在主視窗中啟用了 **選項 ▸ 使用離子散射因子** 也一樣。該選項只改變彈性係數 $U_g$。主導此積分的大角度散射感受到的是核電荷，而不是離子電荷。

在高 $s$ 處使用 Mott–Bethe 關係式，是因為 Gaussian 之和在 $s \gtrsim 2$ Å⁻¹ 之外的衰減遠快於真實的 $f_e$（按 $1/s^2$ 減小）。在背向散射中，$s$ 達到 $k_{vac}$ 量級（200 kV 時約 40 Å⁻¹），單用 Gaussian 之和會將散射因子低估許多個數量級。

!!! note "Mott–Bethe 尾部的貢獻有多大"
    超過 $s = 6$ Å⁻¹ 的部分佔 $f'(0)$ 的 1.3–4.7 %（Si、Fe、Au；20 kV 及 80–300 kV）。更換該部分的散射因子模型只使 $f'$ 改變 $f'(0)$ 的 0.04–0.43 %。Temari 的表是計算值，未聲稱經過認證的誤差上限。

係數 $U^{C}$ 與 $U'$ 是[附錄 A3](index.md)中結構矩陣 $\mathbf A$ 的元素。

---

## 從本徵解到繞射強度

將結構矩陣對角化（參見[附錄 A3](index.md)）可得到本徵值 $\lambda^{(j)}$ 和布洛赫波振幅 $C_{\mathbf g}^{(j)}$。出射面上的波振幅——即**透射係數** $T_{\mathbf g}$——在試樣厚度 $t$ 處為

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

或者，逐分量地寫為

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ ：各布洛赫波的權重（激發）係數，由入射面處的邊界條件確定。
- $t$ ：試樣厚度。

於是束 $\mathbf g$ 的繞射強度為

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## 平行束 SAED 計算 { #parallel-beam-saed }

普通 SAED（選區電子繞射）被當作單一入射方向的**平行束繞射**來處理，並按以下步驟計算。

1. 利用晶體取向、加速電壓、波長、相機長度和偵測器幾何來定義入射真空波向量 $\mathbf k_{vac}$ 和偵測器平面。
2. 套用來自平均內位能 $U_0$ 的折射修正，得到晶體參考波向量 $\mathbf k_0$。
3. 列舉候選倒易點陣向量 $\mathbf g$，並透過 $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ 和激發誤差 $S_g$ 等量來評估其與厄瓦爾德球的距離。
4. 使用所選的強度模式計算每個反射的強度（參見 [7.1. SAED 模擬](../../7-diffraction-simulator/1-saed-simulation.md#強度計算)）。**動力學理論** 使用由本頁的布洛赫波核心得到的 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$。
5. 將 $\mathbf k_0+\mathbf g$ 的方向投影到偵測器平面上，並將其繪製為繞射斑點。

在 PED 中，對進動的每個入射方向重複此計算，並將強度積分。

---

## 平均內位能與折射

當電子從真空進入晶體時，平均內位能 $U_0$ 會使其波數發生輕微變化。平行於表面的分量由邊界條件確定，因此真空波向量 $\mathbf k_{vac}$ 與晶體參考波向量 $\mathbf k_0$ 可寫為

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

其中 $x$ 是沿表面法線方向的修正。它由下式求得

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

這個 $\mathbf k_0$ 用於[概覽頁面](index.md)中的 $P_g$、$Q_g$、激發誤差以及結構矩陣 $\mathbf A$。吸收位能還具有一個 $\mathbf g=\mathbf 0$ 分量 $U'_0$，它對在晶體中傳播的波起到共通的平均衰減作用。

---

## 束選取

布洛赫波計算所用的有限束集合 $\{\mathbf g\}$，按下列量由小到大選取：

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

這傾向於選取倒易點陣向量較短且同時靠近厄瓦爾德球的束。STEM 模擬採用不同的選束方法（[9.2. STEM 模擬](../../9-hrtem-stem-simulator/2-stem-simulation.md)）。

候選是通過厄瓦爾德球接近條件、從原點向外收集的反射，最多約 $8N$ 個。$N$ 是指定的束數，包含入射束。預設會將篩選分界處評分差異在容許範圍內的束一併選入，因此數目可能超過 $N$。增大 $N$ 不會放寬接近條件，因此比較不同的 $N$ 看不出該條件的影響。用不同的晶胞描述同一晶體（例如將 F 晶胞寫成 P1）可能改變所選的束集合。STEM 使用不同的規則，參見 [9.2. STEM 模擬](../../9-hrtem-stem-simulator/2-stem-simulation.md)。

強晶帶軸條件以及具有 HOLZ 線細節的 CBED 花樣可能需要數百條束，而偏離晶帶軸的條件可能用較少的束即可收斂。

---

## 求解器選擇

透射係數由以下兩種方法之一求得，兩者求解的是同一個 Bethe 方程式。

| 方法 | 特點 | 用途 |
|--------|---------|-------------|
| 本徵值法 | 將結構矩陣 $\mathbf A$ 對角化，得到本徵值 $\lambda^{(j)}$ 和本徵向量 $C_{\mathbf g}^{(j)}$。隨後透過 $e^{2\pi i\lambda^{(j)}t}$ 評估厚度依賴性。 | SAED、PED、HRTEM、ALCHEMI 和 EBSD；採用 **逐入射方向** 的 STEM；**求解器** 設為 **Eigenproblem** 的 CBED |
| 矩陣指數法 | 直接評估散射矩陣 $\exp(2\pi i\mathbf A t)$。 | **求解器** 設為 **Auto**（預設）或 **Matrix exponential** 的 CBED |

在某些條件下，CBED 的 **Auto** 會改用本徵值法（參見 [7.3. CBED 模擬](../../7-diffraction-simulator/3-cbed-simulation.md)）。STEM 預設的 **共用矩陣** 不使用這兩種方法，而是讓波依序通過各原子層進行計算（參見[計算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)）。

---

## 收斂性檢查

要檢查束集合是否足夠大，請看束數從 $N-\Delta N$ 增加到 $N$ 時的相對變化：

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

對於 STEM，請比較各偵測器角度範圍的影像強度；對於 CBED，比較繞射盤內部和 HOLZ 線；對於 EBSD，比較主圖樣中的菊池帶寬度和背景。

---

## 參見

- [附錄 A3. 布洛赫波法動力學繞射](index.md)
- [7.1. SAED 模擬](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模擬](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 繞射模擬器](../../7-diffraction-simulator/index.md)
