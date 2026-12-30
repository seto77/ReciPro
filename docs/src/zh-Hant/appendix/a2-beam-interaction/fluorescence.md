# 螢光

當 X 射線的**光吸收**將內殼層電子擊出（參見[衰減與傳輸](attenuation-transport.md)）時，會留下一個空缺。外層電子填補此空缺時，會發射**特徵 X 射線光子**（螢光）或第二個電子（即 **Auger** 過程）。**螢光** 索引標籤顯示特徵 X 射線的能量及其大致的相對強度（僅限 X 射線束）。

![螢光 (X-ray)](../../../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-fluorescence.png)

---

## 特徵譜線

發射出的光子能量為**兩個束縛能之差**，

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

因此可作為該元素的特徵：

- **K 譜線** — $K$ 殼層的空缺由 $L$（$K\alpha$）或 $M$（$K\beta$）填補。
- **L 譜線** — $L$ 殼層的空缺由 $M$/$N$（$L\alpha$、$L\beta$、…）填補。

選擇定則決定哪些躍遷是允許的電偶極躍遷（較弱的禁制譜線、多極譜線與衛星譜線確實存在）。譜線的能量遵循 **Moseley 定律**；在屏蔽類氫近似下，

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

其中 $\sigma$ 為屏蔽常數。對於 $K\alpha$（$n_2{=}2\to n_1{=}1$，$\sigma\approx1$），此式可化簡為 $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$。此能量隨 $Z$ 增加，且幾乎不受化學狀態影響，因此成為元素鑑定（EDX/WDX）的基礎。

---

## 螢光產率

輻射弛豫與 Auger 弛豫之間的競爭可由**螢光產率**來描述

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

即空缺以發射特徵 X 射線的方式衰變的機率（$\Gamma_r$、$\Gamma_a$ 分別為輻射率與 Auger 率）。

- 對於**輕元素**，Auger 通道佔主導，因此 $\omega_K$ 很小（對 C、N、O 而言遠低於 1%），這使它們難以用 EDX 偵測。
- 對於**重元素**，輻射通道佔主導，$\omega_K$ 接近 1。

其餘部分為 **Auger 產率** $a = 1-\omega$，即發射 Auger 電子的機率。在輻射通道之內，某一特定譜線 $\ell$（例如 $K\alpha_1$ 或 $K\beta_1$）所佔的比例即為其**分支比**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro 會列出每個元素的 $\omega_K$ 以及最強的譜線。這份清單不考慮各殼層的游離截面，因此該譜線不一定是實測光譜中最強的譜線。

---

## 預覽所建模與未建模的內容

**EDX 發射譜線**圖會將每一條特徵譜線繪製為位於其光子能量處的一根豎線，高度正比於

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

這個**定性**預覽用於辨識譜線與比較峰位，而非用於定量成分。它省略了定量所需的各項因素：

- 入射能量是否確實**高於產生空缺所需的吸收邊** — 即使在目前能量下無法被激發，譜線仍會被繪製出來；
- **激發截面**（入射束在所選能量下產生空缺的效率）；
- 發射光子在試樣內部的**自吸收**（基質效應）；
- **偵測器效率**與解析度。

---

## 從預覽到定量

定量 EDX 和 XRF 需要激發截面、偵測器響應，以及對試樣內吸收和二次螢光的校正。電子激發的 EDX 以 **ZAF 校正**考慮原子序效應（$Z$）、吸收（$A$）和二次**螢光**（$F$）。影響元素 $i$ 的譜線 $\ell$ 實測強度的主要因素如下。

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

其中 $C_i$ 為濃度，$\Phi_0$ 為入射通量，$\sigma_\text{ion}$ 為游離截面，$\omega$ 為螢光產率，$p_{\ell\mid X}$ 為分支比，$\epsilon$ 為偵測器效率，$A_\text{matrix}$ 為吸收／二次螢光校正。ReciPro 的預覽僅使用 $C_i\,p_{\ell\mid X}\,\omega$ 這一部分。

---

## 另見

- [衰減與傳輸](attenuation-transport.md) — 光吸收，即產生空缺的吸收邊。
- [原子散射因子](scattering-factor.md) — 同樣的束縛電子，從散射的角度來看。
- [3. 電子束交互作用 → 螢光 索引標籤](../../3-beam-interaction.md#fluorescence-tab)
