# 結構因子

**結構因子**是晶胞中所有原子所散射的波計入相位後的總和。**繞射** 索引標籤列出其實部、虛部、模與模的平方（`F_real`、`F_inv`、$\lvert F\rvert$、$F^2$）。

=== "X-ray"
    ![繞射 — X-ray](../../../assets/cap-zh-Hant-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![繞射 — electron](../../../assets/cap-zh-Hant-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![繞射 — neutron](../../../assets/cap-zh-Hant-auto/FormBeamInteraction-neutron-reflections.png)

---

## 晶胞上的干涉

反射 $\mathbf g = (hkl)$ 的結構因子是原子因子的同調總和，每一項都以原子分數座標 $\mathbf r_j = (x_j,y_j,z_j)$ 所對應的相位加權：

$$F_{\mathbf g} = \sum_{j} o_j\, f_j(s,E)\, T_j(\mathbf g)\, \exp\!\left(-2\pi i\,(h x_j + k y_j + l z_j)\right).$$

- $o_j$ : 位置**佔有率**（occupancy，分數值，用於部分或混合佔據）。
- $f_j(s,E)$ : 原子 $j$ 對當前束流的原子散射因子 — 在 ReciPro 的[相位慣例](index.md#phase-convention)下，X 射線為 $f_0+f'-if''$，電子為 $f_e$，中子為 $b$。
- $T_j(\mathbf g)$ : 德拜-沃勒因子（見下文）。

運動學強度與模的平方成正比：

$$I_{\mathbf g} \;\propto\; \lvert F_{\mathbf g}\rvert^2 = F_\text{real}^2 + F_\text{inv}^2 .$$

即使原子因子為純實數，對於非中心對稱結構（或原點移位的情形），$F_{\mathbf g}$ 通常仍為複數；X 射線的異常色散（複數 $f$）與複數中子散射長度會再加入一項虛數貢獻。`F_inv` 只有在結構為中心對稱、原點位於對稱中心且所有因子皆為實數時，才會對*每一個*反射皆消失。

---

## 德拜-沃勒因子

原子在其平衡位置附近振動，使散射密度模糊化並降低高角度的因子。對於等向性的運動，

$$T_j = \exp\!\left(-B_j\, s^2\right), \qquad B_j = 8\pi^2\langle u_j^2\rangle,$$

其中 $\langle u_j^2\rangle$ 是沿散射方向的均方位移，$B_j$ 是等向性位移參數（Å²）。異向性的運動則推廣為

$$T_j = \exp\!\left(-2\pi^2\,\mathbf g^{\mathsf T}\!\mathbf U_j\,\mathbf g\right),$$

其中 $\mathbf U_j$ 為位移張量，$\mathbf g$ 為倒易點陣向量（$|\mathbf g|=1/d$，而非 $Q=2\pi\lvert\mathbf g\rvert$）。對於德拜固體，均方位移本身是溫度 $T$、原子質量 $M$ 與德拜溫度 $\Theta_D$ 的函數，

$$\langle u^2\rangle = \frac{3\hbar^2}{M k_B \Theta_D}\left[\frac14 + \left(\frac{T}{\Theta_D}\right)^2\!\int_0^{\Theta_D/T}\frac{x}{e^x-1}\,dx\right],$$

因此 $B$ 隨溫度上升，並對重原子減小。ReciPro 不以此式計算 $B_j$，而是採用表列或輸入的值。負的 $B_j$ 或 $U_\mathrm{iso}$ 視為 0。對異向性張量，僅將沿散射向量方向的負值視為 0，並對每個等效位置分別處理。因此 $T_j$ 不會超過 1。熱振動會將部分布拉格強度轉移到熱漫散射；動力學理論以吸收位能描述這項損失（[附錄 A3](../a3-bloch-wave/index.md)）。

---

## 消光：系統性與偶然性

反射可能因兩種不同的原因而**消失**：

- **系統性（空間群）消光。** 點陣中心化以及帶有平移分量的對稱元素（螺旋軸、滑移面）使整類反射*精確地*消失，與原子的種類和位置無關。這些就是 **隱藏禁制晶面** 背後的規則。
- **偶然性的近消光。** 原子貢獻對某特定結構恰好抵消。強度雖小卻非對稱性所禁止，因此若組成或位置改變便可能重新出現，消光規則也*不會*移除它們。

系統消光是對稱相關的原子所散射的波互相抵消的結果。對於中心化平移 $\mathbf t_\alpha$，結構因子帶有一個公因子

$$F_{\mathbf g} \propto \sum_\alpha e^{-2\pi i\,\mathbf g\cdot\mathbf t_\alpha},$$

對某些 $hkl$ 為零。對於體心化（$\mathbf t = \tfrac12,\tfrac12,\tfrac12$），

$$1 + e^{-\pi i (h+k+l)} = 0 \quad\Longleftrightarrow\quad h+k+l \ \text{odd}.$$

最常見的系統消光為：

| 對稱元素 | 消光條件 | 受影響的反射 |
|---|---|---|
| $I$ (體心) | $h+k+l$ 為奇數 | 所有 $hkl$ |
| $F$ (面心) | $h,k,l$ 奇偶性混合 | 所有 $hkl$ |
| $C$ (C 底心) | $h+k$ 為奇數 | 所有 $hkl$ |
| $2_1$ 螺旋軸 $\parallel b$ | $k$ 為奇數 | $0k0$ |
| $a$-滑移面 $\perp b$ | $h$ 為奇數 | $h0l$ |
| $c$-滑移面 $\perp b$ | $l$ 為奇數 | $h0l$ |

中心化條件適用於每一個反射；螺旋軸與滑移面條件僅適用於對應的軸向列或晶帶，因此可作為診斷空間群的依據。

---

## 弗里德爾定律及其失效

對於由實數（非共振）散射因子構成的結構，將總和取共軛並翻轉 $\mathbf g$ 的符號可直接顯示（為清楚起見略去實數權重 $o_j T_j$）

$$F_{-\mathbf g} = \sum_j f_j\, e^{+2\pi i\,\mathbf g\cdot\mathbf r_j} = \left(\sum_j f_j\, e^{-2\pi i\,\mathbf g\cdot\mathbf r_j}\right)^{*} = F_{\mathbf g}^{*}, \qquad\text{hence}\qquad \lvert F_{hkl}\rvert = \lvert F_{\bar h\bar k\bar l}\rvert \quad\text{(Friedel's law).}$$

因此，即使晶體沒有反演中心，繞射圖樣仍呈中心對稱。**異常色散可能破壞這種對稱性。** 分別以 $A_{\mathbf g}$ 和 $B_{\mathbf g}$ 表示 $f_0+f'$ 和 $f''$ 的貢獻。依 ReciPro 採用的 $f = f_0 + f' - i f''$ 慣例，$F_{\mathbf g} = A_{\mathbf g} - i B_{\mathbf g}$，而 $F_{-\mathbf g} = A_{\mathbf g}^{*} - i B_{\mathbf g}^{*}$。因此 **Bijvoet 差**為

$$\lvert F_{\mathbf g}\rvert^2 - \lvert F_{-\mathbf g}\rvert^2 = -4\,\operatorname{Im}\!\left(A_{\mathbf g}\, B_{\mathbf g}^{*}\right),$$

此差值不為零的充要條件是 $A_{\mathbf g}$ 和 $B_{\mathbf g}$ 都不為零，且兩者的相位差不是 $\pi$ 的整數倍。若結構具中心對稱性，或所有原子散射因子都是同一複數的實數倍，差值就為零。Bijvoet 差可用來判定非中心對稱晶體的絕對結構。單憑 `F_inv` 不為零，無法斷定有 Bijvoet 差。

---

## 從結構因子到粉末強度

**粉末繞射強度（Bragg-Brentano 光路）** 會假設試樣為隨機取向的多晶體，把 $\lvert F\rvert^2$ 轉換為相對粉末強度：

$$I_{hkl} \;\propto\; m_{hkl}\, \lvert F_{hkl}\rvert^2\, L p(\theta),$$

- $m_{hkl}$ : **多重度** — 在同一 $2\theta$ 處重疊的對稱等價晶面數目（表格中的 *多重度* 欄）。
- $Lp(\theta)$ : Bragg-Brentano 光學的 **勞侖茲-偏振**因子，$Lp = \dfrac{1+\cos^2 2\theta}{\sin^2\theta\,\cos\theta}$（X 射線；對電子與中子僅有勞侖茲因子，分子為 1），會強烈增強低角度的波峰。

---

## 另請參閱

- [原子散射因子](scattering-factor.md) — 進入總和的 $f_j$。
- [衰減與傳輸](attenuation-transport.md) — 散射事件之間束流會發生什麼。
- [3. 電子束交互作用 → 繞射 索引標籤](../../3-beam-interaction.md#reflections-tab)
- [附錄 A3. 動力學繞射](../a3-bloch-wave/index.md) — 當 $\lvert F\rvert^2$（運動學）已不再足夠時。
