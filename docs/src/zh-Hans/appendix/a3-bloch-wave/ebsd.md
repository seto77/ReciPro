# EBSD 计算

EBSD（电子背散射衍射）使用与 CBED 和 STEM 相同的 Bethe/布洛赫波内核，但问题的提法不同。CBED 和 STEM 是**入射束问题**：一束电子波从样品外部进入，并计算其出射波。EBSD 是**出射方向问题**：在样品内部经历了非弹性散射的电子作为背散射电子射出，计算所要回答的是有多少强度沿每个外部方向离开。

ReciPro 利用互易定理将出射方向问题转化为常规的入射束问题。先计算方向空间中的**主花样**（master pattern），再结合蒙特卡罗模拟得到的深度、能量和方向权重以及探测器几何参数，得到探测器上的花样。

---

## 用互易定理改写问题

如果直接计算从内部源点 $\mathbf r_n$ 到外部方向 $\widehat{\mathbf s}$ 的振幅，那么对每一个源点都需要一个单独的散射问题。这并不现实。

互易定理将该问题重写如下：一个从 $\mathbf r_n$ 出发的电子出现在远场方向 $\widehat{\mathbf s}$ 上的振幅，等于一束从外部方向 $-\widehat{\mathbf s}$ 入射的互易波在 $\mathbf r_n$ 处的振幅。这束互易波是一个普通的 Bethe/布洛赫波解。将其记为 $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$，则对于彼此不相干的局域源，沿方向 $\widehat{\mathbf s}$ 的 EBSD 强度可以写为

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

其中 $\sigma_n(E,z)$ 表示在原子位置 $\mathbf r_n$ 附近，电子在能量 $E$、深度 $z$ 处经非弹性散射进入背散射通道的权重。假定非弹性散射破坏了不同源之间的相位关系，因此将各源的强度直接相加，无需对振幅作相干叠加。

---

## 主花样

EBSD 主花样将上式中取决于晶体的动力学衍射部分存储在方向网格上。对于局域背散射源，沿出射方向从表面积分到路径长度 $t$ 所得的累积强度为

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

其中 $u$ 为沿出射方向量得的距表面的距离。原子位置 $\mathbf r_n$ 处的局域背散射源的权重为

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

其中 $k_{vac}$ 为电子在真空中的波数，$\gamma_{\mathrm{rel}}$ 为相对论修正因子，$\Omega$ 为晶胞体积，$\mathrm{occ}_n$ 为占有率。令 $\mathbf g=\mathbf h=\mathbf 0$，对后半球内的热漫散射（TDS）积分，得到吸收散射因子 $f'_{n,\mathrm{back}}(\mathbf 0)$。权重 $w_n$ 的单位为 nm⁻¹，与蒙特卡罗模拟得到的深度和能量分布分开计算。

程序先计算各原子位置处的互易布洛赫波：

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

再构造布洛赫波对矩阵

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

以及厚度积分的解析式

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

由此得到主花样

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

在分母接近零的退化极限下，$\mathcal F_{jj'}(t)\to t$。

---

## 方向空间采样

主花样表示晶体坐标系中各方向的强度分布，并非探测器图像。ReciPro 用 Roşca–Lambert 等积投影对该方向空间进行采样，并将 $+Z$ 与 $-Z$ 两个半球存储为各自独立的平面阵列。等积采样减小了两极与赤道之间的密度偏差。

此时主花样取决于晶体结构、加速电压、路径长度、能量、背散射源模型和吸收模型。计算中尚未引入花样中心、探测屏位置等探测器几何参数。

---

## 蒙特卡罗权重与探测器花样

要得到接近实验观测结果的 EBSD 花样，需按不同深度、能量和出射方向的背散射电子数对主花样加权。将路径长度区间 $(t_{j-1},t_j]$ 的输运权重记为

$$W_j(E;\widehat{\mathbf s})$$

用 $\widehat{\mathbf s}(\mathbf p)$ 表示探测器像素 $\mathbf p$ 对应的方向（在晶体坐标系中）。按默认的合成模型，在施加其他修正之前，探测器上的强度为

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

上式对各能量和路径长度区间作离散求和。省略方向和能量参数后，区间平均值为

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

蒙特卡罗模拟跟踪电子的弹性散射、非弹性散射、能量损失以及从样品表面逸出的过程，统计背散射电子的深度、能量和出射方向分布。源深度可取最后一次非弹性散射（默认）、最后一次输运事件或最后一次退相干事件发生的深度。若未发生所选事件，则用最后一次输运事件的深度。三种模式均采用出射能量。

### 源深度与路径长度

根据互易定理，计算 $\widehat{\mathbf s}$ 方向的主花样时，求解的是沿 $-\widehat{\mathbf s}$ 入射的平面波问题，对每个方向都把晶体表面视为垂直于 $\widehat{\mathbf s}$。因此其厚度坐标 $t$ 是沿出射方向测量的长度。与此不同，蒙特卡罗给出的源深度 $z$ 是沿倾斜样品表面的法线方向测量的深度。设出射方向与表面法线的夹角为 $\chi$、$\mu=\cos\chi$，则深度为 $z$ 的源沿出射方向到表面的路径长度为

$$t=\frac{z}{\mu}$$

ReciPro 对每个出射方向区间和每个能量，用指数分布 $\propto e^{-z/\lambda_z(E)}$ 拟合深度分布。再按探测器各像素的 $\mu$ 换算出 $\lambda_t=\lambda_z/\mu$，将所得分布在深度阵列范围内归一化，并在主花样的各厚度区间上积分。上式中的 $W_j$ 综合了相应路径长度区间的权重与能量和出射方向分布。各像素的权重既取决于 $\widehat{\mathbf s}$，也取决于该像素的 $\mu$。出射方向越接近样品表面（$\mu$ 越小），从同一深度出射的电子到达表面的路径越长，权重也就越偏向较厚的切片。

自动设定的深度阵列以到达探测器的电子的路径长度 $z/\mu$ 的第 99.9 百分位（向上取整到 2 位有效数字）为上限，由越靠近表面越密的 40 个不等间距点组成。

---

## 背散射源与吸收模型

启用 **非局域背散射源**（`IncludeTDSBackground`）后，程序用非局域源取代上述局域源。ReciPro 对每一对衍射束在后半球范围内的 TDS 贡献积分，积分范围为

$$\pi/2\leq\theta\leq\pi$$

由此构造矩阵 $U'_{\mathrm{back}}$。设 $\boldsymbol\psi$ 为互易波各束的振幅向量，则单位路径长度上的强度为 $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$。沿路径对该强度积分，即得主花样。

当启用 `UseNonLocalAbsorption` 时，吸收势不再仅作为 $U'_{\mathbf g-\mathbf h}$ 处理，而是作为依赖于方向和束对的非局域形式处理。这可以提高精度，但同时也需要为 主花样网格中的各个方向重建吸收矩阵，因此可能显著增加计算时间。

---

## 实用参数

- **束数**：束数过少会丢失菊池带细节和 HOLZ 带结构。低指数晶带轴可能需要数百束。
- **深度和能量阵列**：若采样间隔大于蒙特卡罗权重 $W_j(E;\widehat{\mathbf s})$ 的变化尺度，菊池带宽度随能量的变化以及沟道效应随深度的变化就会被平均掉。
- **探测器几何**：花样中心、屏幕距离和样品倾斜决定了映射 $\widehat{\mathbf s}(\mathbf p)$，因此即使主花样不变，探测器花样也可能改变。
- **互易性解释**：对主花样作蒙特卡罗加权并投影到探测器上，才能得到探测器花样。
- **非局域背散射源**：开启时（默认）使用非局域源模型，关闭时使用局域源模型。两种模型均考虑 TDS 引起的背散射。

## 另请参阅

- [动力学计算（公共内核）](calculation.md)
- [附录 A3. 用布洛赫波法处理动力学衍射](index.md)
- [12. EBSD 模拟](../../12-ebsd-simulation.md)
