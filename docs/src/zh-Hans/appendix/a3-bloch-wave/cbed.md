# CBED 计算

CBED（会聚束电子衍射）把探针形成（聚光镜）光阑内的每个点都视为一个**部分入射平面波**，对每个入射方向进行[动力学计算](calculation.md)，并将所得强度排列到衍射盘中的相应位置。

---

## 会聚束的表示

在入射面处，会聚探针可以用探针位置 $\mathbf R_0$、透镜相位 $\chi(\mathbf K)$ 和光阑函数 $A(\mathbf K)$ 写成平面波之和：

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

这里 $\mathbf K$ 是入射波矢中平行于样品表面的分量。对于一个会聚半角为 $\alpha$、电子波长为 $\lambda$ 的理想圆形探针形成光阑，有

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

一个有代表性的透镜相位，用欠焦 $\Delta f$ 和球差 $C_s$ 表示为

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

其中，ReciPro 的 CBED 模拟只使用会聚半角，不包含像差。

---

## 对每个方向的动力学计算

光阑内的每个 $\mathbf K$ 都被视为一束平行入射波：

1. 由 $\mathbf K$ 和样品表面法线确定折射后的参考波矢 $\mathbf k_0(\mathbf K)$。
2. 用排序量 $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$ 选取反射束。
3. 构建结构矩阵 $\mathbf A$，并计算厚度 $t$ 处的透射系数 $T_{\mathbf g}(t;\mathbf K)$。

---

## 衍射盘的组装

将所有 $\mathbf K$ 方向的出射波放入衍射面中，便得到透射盘和各衍射盘内部的强度。若 $\mathbf Q$ 为衍射面坐标，则位置平均的 CBED 或低相干条件可以近似为非相干强度之和：

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

在衍射盘重叠处，ReciPro 同样将强度相加，不计算衍射盘之间的干涉。LACBED 模式只输出透射盘 (000)，不计入与之重叠的相邻衍射盘的贡献。

---

## CBED 能显示什么

- 改变厚度会改变盘内振荡、HOLZ 线和 Kossel–Möllenstedt 条纹。
- 改变入射取向会改变哪些反射被强烈激发。
- 增大会聚角会展宽衍射盘，并能揭示重叠以及高阶劳厄带的信息。

---

## 实用参数

- **束数**：强晶带轴条件和 HOLZ 线细节需要大量反射束。请检查在增大最大布洛赫波数时盘内部如何变化。
- **角度采样**：如果光阑内的 $\mathbf K$ 采样过于粗糙，盘内强度就会变得颗粒状。更大的会聚角需要更细的采样。

## 另请参阅

- [动力学计算（公共内核）](calculation.md)
- [附录 A3. 用布洛赫波法处理的动力学衍射](index.md)
- [7.3. CBED 模拟](../../7-diffraction-simulator/3-cbed-simulation.md)
