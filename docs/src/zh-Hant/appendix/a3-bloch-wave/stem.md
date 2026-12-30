# STEM 計算

STEM 影像計算從與 [CBED](cbed.md) 相同的會聚探針表示出發。CBED 顯示繞射平面中的盤強度，而 STEM 掃描探針位置，並在每個位置積分進入所選偵測器的強度。

---

## 可觀測量

設 $\mathbf R_0$ 為探針位置，$\mathbf Q$ 為繞射平面座標，$t$ 為試樣厚度。若偵測器函數 $D(\mathbf Q)$ 在偵測器角度範圍內為 1、範圍外為 0，則彈性 STEM 強度為

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF、ABF、LAADF 和 HAADF 對應於 $D(\mathbf Q)$ 中內、外角度的不同選擇。

---

## 透過傅立葉係數加速

在會聚探針表達式中，對 $\mathbf R_0$ 的依賴以相位因子的形式出現

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

因此，ReciPro 不必對每個探針位置重新求解動力學問題，而可以先計算影像的二維傅立葉係數。從概念上講，

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

因此一旦已知係數 $F_{\mathbf g,\mathbf h}(t)$，便可透過逆傅立葉變換重建完整的掃描影像。對於具有小晶胞的完美晶體，這可以比在每個探針位置重複一次多層切片（multislice）計算快得多。

---

## 重建為實數影像 {#real-image-reconstruction}

影像由係數依下式還原：

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

由於 $I(\mathbf r)$ 是實數強度，其係數必須滿足厄米對稱性：

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

而由所有束對產生的 $\mathbf q$ 集合在 $\mathbf q\rightarrow-\mathbf q$ 下是封閉的。因此該求和在構造上即為實數，**任何殘留的虛部都是數值誤差而非物理**。

虛部之所以殘留，是因為 $\mathbf k+\mathbf q$ 處的振幅是在有限的正方入射方向格點上以雙線性內插取得的（參見[探針的角度取樣](#angular-sampling)）。這使得 $I(-\mathbf q)$ 與 $I(\mathbf q)^{*}$ 相差 $h^{2}$ 量級，其中 $h$ 為角度步長。在與倒易晶格對齊的格點上，$\mathbf k$ 與 $\mathbf k+\mathbf q$ 都是格點，因此不會產生這種誤差。

對於求和後的像素 $a+ib$，影像強度為其**實部** $a$。這是往實軸的正交投影，與先將係數對稱化

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

再求和的結果完全相同。不使用絕對值 $\sqrt{a^{2}+b^{2}}$，是因為它有下列缺點。

- 它與實部之差（當 $a>0$ 且 $|b|\ll a$ 時約為 $b^{2}/(2a)$）恆為非負，正負誤差無法抵消，因而造成**偏差**。
- 在 $|b|$ 固定時，**暗**像素的相對誤差較大，因此影像**對比**也會受影響。
- 一般而言，$\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$，因此合成影像未必等於彈性散射與 TDS 影像之和。
- 它掩蓋負值像素，而負值可能來自數值截斷或 TDS 偵測器核的局域近似。

ReciPro 的彈性、TDS 與 STEM-EDX 影像皆由實部重建，並在光源尺寸造成的模糊之後將負值像素設為零。

---

## 多個入射方向共用一個散射矩陣 {#shared-matrix}

STEM 選項中的 **共用矩陣** 把晶體分成平行於某一晶面的原子層。

**彈性散射波。** 設 $\mathbf g$ 為原子層二維晶格的倒晶格向量，$\boldsymbol\kappa$ 為第一布里淵區內的一點。橫向波向量為 $\boldsymbol\kappa+\mathbf g$ 的波只與 $\boldsymbol\kappa$ 相同的波耦合。設第 $n$ 層的散射為 $\mathsf T_n$，到下一層的自由傳播為 $\mathsf P_n$，則厚度 $t$ 的散射矩陣是它們依層的順序相乘的積：

$$\mathsf S(t)=\mathsf P_N\mathsf T_N\cdots\mathsf P_2\mathsf T_2\,\mathsf P_1\mathsf T_1$$

$\mathsf T_n$ 是該層原子的投影位能引起的相位變化，並對熱振動取平均。對應於入射波 $\boldsymbol\kappa+\mathbf g_0$ 的各出射波的振幅，就是 $\mathsf S$ 的 $\mathbf g_0$ 行（column）。因此，一個散射矩陣就給出橫向波向量相差一個倒晶格向量的所有入射方向的出射波。對整個探針而言，散射矩陣是區塊對角的，每個 $\boldsymbol\kappa$ 對應一個區塊。晶體的對稱性把其中一些區塊聯繫起來，進一步減少需要計算的區塊數。

並不需要完整的矩陣 $\mathsf S$。只讓所需的入射波依序穿過各層，計算中使用快速傅立葉轉換（FFT）。一個週期的乘積的本徵態就是布洛赫波，它在深度方向上也具有週期性。計算時保留各原子的高度，因此無須選擇高階勞厄帶的層數，就能納入散射至高階勞厄帶的貢獻。

設 $T_{\mathbf p,\mathbf K}(t)$ 為入射波 $\mathbf K$ 在出射面上橫向波向量為 $\mathbf p$ 的振幅。彈性影像的傅立葉係數（不計焦點展寬）為

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

其中 $L$ 為透鏡的相位因子。格點上的每個入射方向 $\mathbf K$ 代表離它最近的區域（它的 Wigner–Seitz 單胞，以下稱單元）。權重 $w_{\mathbf K,\mathbf q}(\mathbf p)$ 是把 $\mathbf K$、$\mathbf K+\mathbf q$ 與 $\mathbf p$ 一起平移時，$\mathbf K$ 與 $\mathbf K+\mathbf q$ 都落在光圈內、且 $\mathbf p$ 落在偵測器內的部分在該單元中所占的比例。$w_{\mathbf K}$ 是該單元落在光圈內的比例。遠離邊緣處，權重為 0 或 1。對 TDS 與 EDX，權重只包含光圈。如果入射方向位於把倒晶格向量等分的格點上，則 $\mathbf K$ 與 $\mathbf K+\mathbf q$ 都是格點。

**熱漫散射。** 假設各原子獨立振動（愛因斯坦模型）。在原子 $n$ 處被熱振動散射的電子中，最終進入偵測器的比例以矩陣 $\mathsf W_n(\tau)$ 表示，它是剩餘厚度 $\tau$ 的函數。設 $\psi_n$ 為入射到原子 $n$ 的彈性散射波，$z_n$ 為該原子的深度，則 TDS 強度為

$$\begin{gathered}
I_{\mathrm{TDS}}(t)=\sum_n\langle\psi_n|\,\mathsf W_n(t-z_n)\,|\psi_n\rangle\\
\mathsf W_n(\tau)=\mathsf D_n(\tau)+\sum_{m}\mathsf G_{mn}^{\dagger}\,\mathsf W_m\!\left(\tau-(z_m-z_n)\right)\mathsf G_{mn}
\end{gathered}$$

$\mathsf D_n$ 是不再發生熱散射而進入偵測器的部分。$\mathsf G_{mn}$ 描述在原子 $n$ 處散射的波如何傳播到下一次發生熱散射的原子 $m$。對 $m$ 的求和涵蓋比 $n$ 更深的原子。$\mathsf D_n$ 與 $\mathsf G_{mn}$ 使用與彈性散射波相同的週期性散射矩陣，因此包括了熱散射之後的繞射。依剩餘厚度由小到大依序計算，就能把所有路徑相加，而不限制熱散射的次數。在密度矩陣理論中，這稱為梯形近似（ladder approximation；Dudarev 等，1993）。對 EDX，則以散射電子造成的內殼層游離數取代進入偵測器的比例。

**入射方向之間的內插。** 晶體的響應通常隨入射方向緩慢變化。**角解析度** 為 **自動** 時，只對以較粗步長排列的入射方向計算晶體的響應，並在其間內插。透鏡的相位與光圈則另外以較細的步長積分。較粗的步長依試樣厚度、會聚半角、偵測器角度與高階勞厄帶的反射來選擇。從少數入射方向對晶體的響應進行內插，這一點與多層法計算的 PRISM 演算法相似（Ophus，2017）。

**試樣表面。** 假設兩個表面都垂直於入射束。若與原子層平行的晶面不垂直於入射束，以晶格平移相互聯繫的原子柱，從表面到第一個原子的深度各不相同。ReciPro 只累加所有這些原子柱共有的傅立葉係數。如此得到的影像是對這些深度的平均，幾乎不取決於選擇哪個晶面與原子層平行。

下列研究以同樣的思路利用了完美晶體的平移對稱性。Findlay 等 (2003) 對會聚探針描述了結構矩陣的區塊對角化。Watanabe 等 (2004) 把 STEM 計算的入射波限制在第一布里淵區，並利用了二維點群。Sinkler 與 Marks (2010) 把散射矩陣的非中央行（column）用於進動電子繞射。

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- S. L. Dudarev, L.-M. Peng, M. J. Whelan, *Phys. Rev. B* **48** (1993) 13408–13429. [doi:10.1103/PhysRevB.48.13408](https://doi.org/10.1103/PhysRevB.48.13408)
- C. Ophus, *Adv. Struct. Chem. Imaging* **3** (2017) 13. [doi:10.1186/s40679-017-0046-1](https://doi.org/10.1186/s40679-017-0046-1)

---

## 探針的角度取樣 {#angular-sampling}

電子束不沿垂直於試樣表面的晶帶軸入射，或所用的部分 HOLZ 反射不落在對齊的格點上時，**逐入射方向** 使用此處說明的正方格點。**共用矩陣**，以及其他情況下的 **逐入射方向**，使用與倒易晶格對齊的格點，並按面積計入光圈與偵測器的邊緣（參見[上文](#shared-matrix)）。

入射錐在步長為 $\Delta\alpha$（STEM 選項中的**角解析度**）的方形方向格點上取樣，以少量餘裕涵蓋會聚半角 $\alpha$。沿一軸的分割數為

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

因而方向數——亦即需求解的本徵值問題數——按 $N^{2}$ 增長。此格點取樣的是*探針內部的方向*，而非*探針的位置*（掃描點）。

在該網格上內插是厄米性殘差的主要來源，因此可藉此殘差判斷角度取樣是否足夠。下列數值是對 SrTiO₃ [001] 計算的，條件為 200 kV、$\alpha=25$ mrad、128 束、32×32 個掃描點，採用較早版本的選束方法。「殘差」為 $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ 相對於 $I(\mathbf 0)$ 的值。最後兩欄以 $\sqrt{1+r^2}-1$ 估計取絕對值所引入的相對偏差，其中 $r=\max|b|/\max|a|$，兩個最大值分別求取。

| $N$ | 格點數 | 彈性殘差 | TDS 殘差 | 絕對值偏差（彈性） | 絕對值偏差（TDS） |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

在本例中，「逐入射方向」的自動角解析度 0.4 mrad（$N=132$）給出很小的殘差。殘差是對所有 $\mathbf q$ 取的最大值，因此不會完全平滑地下降。僅憑殘差小，並不能說明束基組、偵測器邊緣的取樣或 TDS 模型已經足夠；請分別檢查。

---

## TDS 與偵測器選擇性吸收

在 HAADF-STEM 中，來自熱漫散射 (TDS) 的非彈性分量往往是影像對比的主要來源。**逐入射方向** 將 TDS 處理為從彈性通道中移除並進入所選角度範圍的強度，並用吸收位能來表示。本節與下一節的公式是「逐入射方向」的公式（關於「共用矩陣」，參見[上文](#shared-matrix)）。

對於偵測器角度範圍 $\theta_1\leq\theta\leq\theta_2$，偵測器選擇性吸收散射因子在概念上可寫為

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

其中 $F_{\kappa}$ 是[附錄 A3.1](calculation.md)中吸收散射因子的被積函數。該式只取決於差向量 $\mathbf g$，因此是局域近似。

STEM TDS 強度是偵測器選擇性吸收的厚度積分：

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

其中 $\widehat W_{\mathrm{det}}$ 表示偵測器選擇性 TDS。一旦已知布洛赫波的本徵值和本徵向量，這個 $z$ 積分便可解析處理。數值切片積分同樣可行，ReciPro 會根據計算模式採用合適的方法。

---

## 局域吸收與非局域吸收 {#local-nonlocal}

吸收位能可以用兩種主要方式處理。

| 形式 | 含義 | 特點 |
|------|---------|---------|
| 局域近似 | 使用僅依賴於位置的吸收位能 $U'(\mathbf r)$。 | 對寬 ADF / HAADF 偵測器通常有效且快速。 |
| 非局域形式 | 使用 $U'(\mathbf r,\mathbf r')$ 或依賴於入射波與出射波成對組合的矩陣元 $U'_{\mathbf g,\mathbf h}$。 | 對窄偵測器、重元素或低加速電壓更準確，但代價高得多。 |

在局域近似中，矩陣元可由倒易向量差（如 $U'_{\mathbf g-\mathbf h}$）求得。在非局域形式中，每一對 $(\mathbf g,\mathbf h)$ 都需要各自的角度積分，因此計算代價隨束數迅速增長。

吸收位能描述彈性波的衰減，偵測器核則決定有多少漫散射強度進入給定的偵測器。「逐入射方向」預設對兩者都採用局域近似，不計算漫散射之後電子的繞射。「共用矩陣」不使用這種吸收位能：彈性散射波因熱散射而產生的損失，已包含在各層散射 $\mathsf T_n$ 的熱平均中。關於兩種方法的強度差異，參見[精度與限制](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)。

---

## 布洛赫波 STEM 的適用範圍

布洛赫波 STEM 對於高度週期性的完美晶體很快，非常適合對厚度、散焦和偵測器角度進行系統性比較。對於缺陷、大型超胞或非週期性結構，諸如凍結聲子多層切片（frozen-phonon multislice）之類的方法可能更合適，因為它們不依賴於相同的小週期胞假設。

---

## 實用參數

- **束數**：使用「逐入射方向」時，高頻影像分量和通道效應對 **繞射波** 的數目較為敏感。「共用矩陣」會自動選擇波的範圍。
- **厚度步長** — 使用「逐入射方向」時，將切片厚度減半並比較結果。「共用矩陣」會自動選擇深度步距。
- **角解析度**：一般請使用 **自動**。入射方向數與步長的平方成反比，因此在 **逐入射方向** 模式下，這是影響計算時間的主要設定（見[探針的角度取樣](#angular-sampling)）。

## 另請參閱

- [動力學計算（共用核心）](calculation.md)
- [附錄 A3. 用布洛赫波法處理動力學繞射](index.md)
- [9.2. STEM 模擬](../../9-hrtem-stem-simulator/2-stem-simulation.md)
