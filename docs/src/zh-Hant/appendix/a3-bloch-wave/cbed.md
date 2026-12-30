# CBED 計算

CBED（會聚束電子繞射）把探針形成（聚光鏡）光圈內的每個點都視為一個**部分入射平面波**，對每個入射方向進行[動力學計算](calculation.md)，並把所得強度放到繞射盤中的對應位置。

---

## 會聚束的表示

在入射面處，會聚探針可以用探針位置 $\mathbf R_0$、透鏡相位 $\chi(\mathbf K)$ 和光圈函數 $A(\mathbf K)$ 寫成平面波之和：

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

這裡 $\mathbf K$ 是入射波向量中平行於試樣表面的分量。對於一個會聚半角為 $\alpha$、電子波長為 $\lambda$ 的理想圓形探針形成光圈，有

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

一個有代表性的透鏡相位，用散焦 $\Delta f$ 和球面像差 $C_s$ 表示為

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

其中，ReciPro 的 CBED 模擬只使用會聚半角，不含像差。

---

## 對每個方向的動力學計算

光圈內的每個 $\mathbf K$ 都被視為一束平行入射波：

1. 由 $\mathbf K$ 和試樣表面法線確定折射後的參考波向量 $\mathbf k_0(\mathbf K)$。
2. 用排序量 $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$ 選取反射束。
3. 建構結構矩陣 $\mathbf A$，並計算厚度 $t$ 處的透射係數 $T_{\mathbf g}(t;\mathbf K)$。

---

## 繞射盤的組裝

將所有 $\mathbf K$ 方向的出射波放入繞射面中，便得到透射盤和各繞射盤內部的強度。若 $\mathbf Q$ 為繞射面座標，則位置平均的 CBED 或低同調條件可以近似為非同調強度之和：

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

在繞射盤重疊之處，ReciPro 同樣將強度相加，不計算繞射盤之間的干涉。LACBED 模式只輸出透射盤 (000)，不計入相鄰繞射盤在重疊區的貢獻。

---

## CBED 能顯示什麼

- 改變厚度會改變盤內振盪、HOLZ 線和 Kossel–Möllenstedt 條紋。
- 改變入射取向會改變哪些反射被強烈激發。
- 增大會聚角會展寬繞射盤，並能揭示重疊以及高階勞厄帶的資訊。

---

## 實用參數

- **束數**：強晶帶軸條件和 HOLZ 線細節需要大量反射束。請檢查在增大最大布洛赫波數時盤內部如何變化。
- **角度取樣**：如果光圈內的 $\mathbf K$ 取樣過於粗糙，盤內強度就會變得顆粒狀。更大的會聚角需要更細的取樣。

## 另請參閱

- [動力學計算（共用核心）](calculation.md)
- [附錄 A3. 用布洛赫波法處理的動力學繞射](index.md)
- [7.3. CBED 模擬](../../7-diffraction-simulator/3-cbed-simulation.md)
