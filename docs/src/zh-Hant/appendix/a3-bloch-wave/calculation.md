# 動力學計算（共通核心）

ReciPro 的繞射模擬器與成像模擬器共用一個共通的**布洛赫波（Bethe）動力學散射核心**，本頁對其進行說明（晶體位能、Debye–Waller 因子與吸收項、本徵值問題、透射係數以及強度）。各方法專用的流程均建立在此內核之上：

- [平行束 SAED](#parallel-beam-saed)
- [HRTEM 成像](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

關於其底層理論（薛丁格方程式、布洛赫定理、Bethe 動力學方程式、本徵值問題以及厄瓦爾德球的定義），請參見[附錄 A3. 布洛赫波法動力學繞射](index.md)。

---

## 常數

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ ：相對論修正因子；$E$ ：加速電壓；$m_0$、$m$ ：電子的靜止質量與相對論質量。
- $\Omega$ ：晶胞體積。
- $k_{vac}$ ：電子在真空中的波數。

---

## 彈性散射的晶體位能

這裡沿用附錄 A2 的相位慣例。以下各式中，第 $\mathbf g$ 列、第 $\mathbf h$ 欄使用 $\mathbf g-\mathbf h$。程式實作時傳入相反的差 $\mathbf h-\mathbf g$，並在指數中使用正號。以 $o_k$ 表示位於 $\mathbf r_k$ 的原子 $k$ 的佔有率，彈性散射晶體位能的傅立葉係數為

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

中性原子的**原子散射因子**預設採用 Kirkland 模型。令 $q_K=|\mathbf g|=2s$，各元素的係數為 $a_i,b_i,c_i,d_i$，則

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

使用 Kirkland 係數時，$q_K$ 的單位為 Å⁻¹，算出的 $f_k$ 以 Å 為單位。ReciPro 會將長度換算為 nm 進行計算。Peng 的五高斯函數近似式（對離子取有限部分）為

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

而 $T_k$ 為 **Debye–Waller（溫度）因子**。對於各向同性溫度因子 $M_k$，

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

而對於各向異性的原子位移張量 $\mathbf U$，

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

其二次型為

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

$\mathbf g$ 的笛卡兒分量由倒易基向量和米勒指數得到：

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    繞射模擬器的 **繞射點詳情** 表中顯示的 $U_{\mathbf g}$ 值是在套用相對論因子 $\gamma$ *之前*的原始值。

---

## 吸收位能（熱漫散射）

考慮熱漫散射（TDS）的虛部（吸收）位能為

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

其中**吸收散射因子**是將彈性散射因子 $f_e$ 在 Ewald 球面上摺積的積分：

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

此處 $\mathbf K$ 是*散射*波向量，在球面 $|\mathbf K| = k_{vac}$ 上取值，$\mathrm d\Omega$ 是其立體角元，因此 $\mathbf K-\mathbf k_{vac}$ 即該方向的散射向量。等價地，兩個引數可寫成 $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ 與 $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$，這正是 ReciPro 實際計算的形式。ReciPro 以 Gauss–Legendre 求積數值計算此積分（被積函數在前向有尖銳峰值，因此將極角按散射向量模長的等比區間分割以解析它）。對於 STEM 環形偵測器收集的 TDS，或 EBSD 中的背向散射 TDS，則將**同一被積函數**改為在偵測器的角度範圍（環形區域或後半球）內積分。

!!! note "具有各向異性原子位移參數的原子"
    本徵值問題中的吸收使用上式積分的局域形式，即把 $\mathbf g$ 與 $\mathbf h$ 換成 $\pm\mathbf G/2$（$\mathbf G=\mathbf g-\mathbf h$），因此只取決於 $\mathbf G$；其中 $M_k$ 是純量。對於具有各向異性位移張量 $\mathbf U_k$ 的原子，平行束（SAED）、HRTEM、進動（PED）、CBED 與 STEM 計算改為對每個散射向量直接使用該張量。原子 $k$ 的貢獻（含 Debye–Waller 因子）為

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    該值不僅取決於 $\mathbf G$，也取決於入射方向。在 PED 中對每個入射方向分別計算；為平均後的反射顯示的 $U'_g$ 是進動軸上的值。在 CBED 中，入射方向在繞射盤內變化：在盤中心的內部入射方向周圍以 8 mrad 間隔設置節點求值，再對每個方向做雙線性內插（在 20 keV 與 200 keV、半角至 30 mrad 的測試中，反射強度相對於逐方向計算的相對 RMS 差小於 0.001 %）。距盤中心超過 60° 的方向，以及節點表將超過 1 GiB 時的所有方向，直接依該方向計算。CBED 的 **繞射點詳情** 中的 $U'_g$ 為盤中心的值。CBED 的 dressed tail 束選擇仍使用以前的吸收。STEM 的計算方法為 **逐入射方向** 時，以探針中心的內部入射方向周圍的同一組節點，求出會聚束各方向傳播所用的吸收（在石英 [123]、20 keV、半角 15 mrad 的測試中，像與逐方向計算的差小於 0.0001 %）。STEM 的計算方法 **共用矩陣** 不使用這種吸收位能（參見 [STEM 計算](stem.md#shared-matrix)）。環形 TDS 訊號的偵測器核同樣對每個散射向量直接使用該張量（v.4.957 及以前使用沿 $\mathbf G$ 方向的純量 $M_k$）。在 EDX 電離核中，原子位移只透過 $\mathbf G$ 的 Debye–Waller 因子起作用，因此使用沿 $\mathbf G$ 方向的純量是精確的。關閉 **選項 ▸ 吸收中直接使用原子位移張量** 時，與 v.4.954 及以前（CBED 與 STEM 為 v.4.955 及以前）的吸收一樣，在整個積分中使用沿 $\mathbf G$ 方向的純量 $M_k$；STEM 的計算方法為 **逐入射方向** 時，偵測器核也恢復為 v.4.957 及以前的形式。該形式不是熱位移勢的變異數，因此對各向異性很強的原子，吸收矩陣可能出現非物理的負本徵值。該選項不作用於其他計算（EBSD、ALCHEMI、菊池線、STEM 的 EDX 電離核，以及一律使用位移張量的 STEM 計算方法 **共用矩陣**）以及運動學 **繞射點詳情** 中的 $U'_g$。Spot ID 的動力學精修使用 CBED 計算，因此遵循該選項。所有位點的位移參數均為各向同性的晶體，在兩種情況下結果相同。

被積函數中的彈性因子 $f_{e,k}$ 由兩個來源組成。對 **$Z = 1\text{–}86$ 的中性原子**，在 $0 \le s \le 6$ Å⁻¹ 範圍內使用 **Temari** dataset-factors v2.0.0（[DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)；參見[散射因子頁面](../a2-beam-interaction/scattering-factor.md)）的第一原理 $f_e$，超過 $s = 6$ Å⁻¹ 則使用以 Waasmaier–Kirfel X 光因子 $f_0(s)$ 直接計算的 **Mott–Bethe 關係式**；**6 Å⁻¹ 以外的部分不是 Temari 的計算值**。兩者在 $s = 6$ Å⁻¹ 處不作數值匹配而直接銜接（該處的跳變對 Si、Fe、Au 為 0.005–0.041 %）。對於 dataset-factors v2.0.0 未收錄的 $Z = 87\text{–}98$，低 $s$ 部分使用 **Peng 5-Gaussian 擬合**，並在 $1.5$ 至 $2.5$ Å⁻¹ 之間平滑過渡到同一條 Mott–Bethe 尾部。指定為離子的原子在這裡也使用中性原子的散射因子，即使在主視窗中啟用了 **選項 ▸ 使用離子散射因子** 也一樣：該選項只改變彈性係數 $U_g$。之所以需要尾部，是因為 Gaussian 和在 $s \gtrsim 2$ Å⁻¹ 之外衰減過快（Gaussian 尾部呈指數消失，而真實的 $f_e$ 具有 $1/s^2$ 尾部），在 $s$ 達到 $k_{vac}$ 量級（200 kV 時約 40 Å⁻¹）的背向散射中會低估許多個數量級。$f_0(s)$ 被限制在 $[0, Z]$ 內，因為某些擬合形式在擬合範圍外發散。

!!! note "Mott–Bethe 尾部的貢獻有多大"
    超過 $s = 6$ Å⁻¹ 的部分佔 $f'(0)$ 的 1.5–4.7 %（80–300 kV、$B = 0.3\text{–}1.0$ Å²、Si/Fe/Au、$|\mathbf g|/2 \le 25$ nm⁻¹；20 kV 時為 1.3–3.7 %）。更換尾部模型只使 $f'$ 改變 $f'(0)$ 的 0.04–0.43 %。在 6 Å⁻¹ 以下以 Temari 取代在 1.5–2.5 Å⁻¹ 處平滑過渡到 Mott–Bethe 尾部的 Peng 擬合，使 $f'$ 改變 $f'(0)$ 的 0.06–0.27 %，對模擬觀測量（CBED、STEM、HRTEM）的影響最多 0.45 %（相對 L2 範數；Si、Au、石英、石墨與 Fe₃O₄；80–300 kV；$B = 0.3\text{–}1.0$ Å²；STEM 與 HRTEM 的厚度為 10 nm 與 20 nm，CBED 為 20–100 nm）。Temari 的表是計算值，未聲稱經過認證的誤差上限（`certification_status = not_certified`）。

!!! note
    若 $f_e$ 完全由高斯函數相加而成，此積分有雙重高斯和形式的閉式解。ReciPro 早期版本曾用此解求吸收散射因子。目前的 $f_e$ 含有高 $s$ 尾項，原來的高斯公式不再適用。因此 ReciPro 改用數值積分，並已在純高斯和的情況下以解析解核對結果。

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

普通 SAED（選區電子繞射）被當作單一入射方向的**平行束繞射**來處理。與 CBED 不同，它不會在會聚光闌內掃描眾多 $\mathbf K$ 點。當前的晶體取向和加速電壓定義了一個入射波向量 $\mathbf k_0$，ReciPro 在該條件下計算每個反射 $\mathbf g$ 的位置和強度。

該計算可按如下方式組織。

1. 利用晶體取向、加速電壓、波長、相機長度和偵測器幾何來定義入射真空波向量 $\mathbf k_{vac}$ 和偵測器平面。
2. 套用來自平均內位能 $U_0$ 的折射修正，得到晶體參考波向量 $\mathbf k_0$。
3. 列舉候選倒易點陣向量 $\mathbf g$，並透過 $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ 和激發誤差 $S_g$ 等量來評估其與厄瓦爾德球的距離。
4. 使用所選的強度模式計算每個反射的強度。
5. 將 $\mathbf k_0+\mathbf g$ 的方向投影到偵測器平面上，並將其繪製為繞射斑點。

ReciPro 的 SAED 模式主要提供以下強度模型。

| 模式 | 計算 | 典型用途 |
|------|-------------|-------------|
| 僅激發誤差 | 僅根據反射與厄瓦爾德球的接近程度來估計強度。不使用結構因子。 | 快速檢查斑點位置和晶帶軸幾何。 |
| 運動學 & 激發誤差 | 依激發誤差計算 $\lvert F_{\mathbf g}\rvert^2$ 的衰減。不包含多重散射。 | 薄試樣、弱繞射以及消光規則檢查。 |
| 動力學理論 | 使用本頁的布洛赫波內核得到 $T_{\mathbf g}(t)$，並令 $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$。 | 厚度依賴性、多重散射以及強電子繞射反射。 |

倒易點陣點的顯示模式，例如實心球截面和高斯斑點，主要控制繪製輪廓。在動力學理論模式中，物理反射強度由布洛赫波值 $|T_{\mathbf g}|^2$ 決定，隨後該強度被賦予所選的顯示輪廓。

PED 可視為將此平行束 SAED 計算對進動方向積分，而 CBED 可視為在繞射盤內排布眾多入射方向。

---

## 平均內位能與折射

當電子從真空進入晶體時，平均內位能 $U_0$ 會使晶體內部的參考波向量發生輕微變化。平行於表面的分量由邊界條件確定，因此真空波向量 $\mathbf k_{vac}$ 與晶體參考波向量 $\mathbf k_0$ 可寫為

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

其中 $x$ 是沿表面法線方向的修正。它由下式求得

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

這個經過折射的 $\mathbf k_0$ 在[概覽頁面](index.md)中評估 $P_g$、$Q_g$、激發誤差以及結構矩陣 $\mathbf A$ 時使用。吸收位能還具有一個 $\mathbf g=\mathbf 0$ 分量 $U'_0$，它對在晶體中傳播的波起到共通的平均衰減作用。

---

## 束選取

布洛赫波計算無法包含無限多的倒易點陣向量，因此 ReciPro 選取一個有限的束集合 $\{\mathbf g\}$。其排序量為

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

$R_{\mathbf g}$ 較小的束會被優先納入。這傾向於選取倒易點陣向量較短且同時靠近厄瓦爾德球的束。

排序只作用於有限的候選：即通過厄瓦爾德球接近條件、從原點向外收集的反射，最多約 $8N$ 個。$N$ 個束包含入射束，預設會將篩選分界處評分差異在容許範圍內的束一併選入，因此數目可能超過 $N$。增大 $N$ 會提高候選數目的上限，但不會放寬接近條件，因此比較不同的 $N$ 看不出該條件的影響。用不同的晶胞描述同一晶體（例如將 F 晶胞寫成 P1）會同時改變該條件與搜尋過程，從而可能改變基組。STEM 使用不同的規則，參見 [9.2. STEM 模擬](../../9-hrtem-stem-simulator/2-stem-simulation.md)。

在實際計算中，重要的是檢查當布洛赫波的指定數目增加時強度或影像變化了多少。強晶帶軸條件以及具有 HOLZ 線細節的 CBED 花樣可能需要數百條束，而偏離晶帶軸的條件可能用較少的束即可收斂。

---

## 求解器選擇

在選定有限束集合之後，ReciPro 主要使用兩種等價的方式來獲得透射係數。

| 方法 | 特點 | 用途 |
|--------|---------|-------------|
| 本徵值法 | 將結構矩陣 $\mathbf A$ 對角化，得到本徵值 $\lambda^{(j)}$ 和本徵向量 $C_{\mathbf g}^{(j)}$。隨後透過 $e^{2\pi i\lambda^{(j)}t}$ 評估厚度依賴性。 | SAED、PED、HRTEM、ALCHEMI 和 EBSD；採用 **逐入射方向** 的 STEM；**求解器** 設為 **Eigenproblem** 的 CBED |
| 矩陣指數法 | 直接評估散射矩陣 $\exp(2\pi i\mathbf A t)$，而不顯式使用本徵分解。 | **求解器** 設為 **Auto**（預設）或 **Matrix exponential** 的 CBED |

兩種方法求解的是同一個 Bethe 方程式。使用哪種方法由計算的種類決定，只有 CBED 可以用 **求解器** 選擇。原生函式庫可用時使用原生函式庫，否則使用託管 .NET 常式；在後一種情況下，CBED 的 **Auto** 使用本徵值法。STEM 預設的 **共用矩陣** 不使用這兩種方法，而是讓波依序通過各原子層進行計算（參見[計算方法](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)）。

---

## 收斂性檢查

對於動力學計算，檢查基組是否足夠大與公式本身同等重要。一個有用的診斷量是當束數從 $N-\Delta N$ 增加到 $N$ 時的相對變化：

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

對於 STEM，請連同偵測器角度設定一起檢查。對於 CBED，請檢視繞射盤內部和 HOLZ 線。對於 EBSD，還應比較主圖樣中的菊池帶寬度和背景。這將數值收斂與模擬結果中可見的物理特徵聯繫起來。

---

## 參見

- [附錄 A3. 布洛赫波法動力學繞射](index.md)
- [7.1. SAED 模擬](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 模擬](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. 繞射模擬器](../../7-diffraction-simulator/index.md)
