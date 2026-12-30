# 감쇠 및 수송

이 페이지는 빔이 고체를 통과하면서 **전체로서** 어떤 일이 일어나는지를 다룹니다 — 얼마나 빠르게 감쇠되는지, 얼마나 깊이 침투하는지, 그리고 (전자의 경우) 어떻게 감속되는지입니다.

=== "X-ray"
    ![감쇠 & 수송 — X-ray](../../../assets/cap-ko-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![감쇠 & 수송 — electron](../../../assets/cap-ko-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![감쇠 & 수송 — neutron](../../../assets/cap-ko-auto/FormBeamInteraction-neutron-attenuations.png)

---

## X선 — 흡수와 굴절

### Beer–Lambert 감쇠

단색 X선 빔은 경로 길이에 따라 지수적으로 제거됩니다:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : **질량 감쇠 계수** (cm²/g) — 표로 정리된, 밀도에 무관한 양.
- $\mu$ : 재료의 실제 밀도 $\rho$ 에서의 **선형 감쇠 계수** (cm⁻¹).
- $1/\mu$ : **감쇠 길이** (세기가 $1/e$ 로 떨어짐).
- $\text{HVL} = \ln 2/\mu$ : **반가층**.
- $T = e^{-\mu t}$ : 두께 $t$ 인 시료의 투과율.

### $\mu/\rho$ 를 구성하는 것

총 질량 감쇠는 세 가지 과정의 합으로, 탭에서 각각 따로 표시됩니다:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

화합물의 질량 감쇠 계수는 각 원소의 질량 감쇠 계수에 질량 분율을 곱해 더한 값입니다. 선형 감쇠 계수는 각 원소의 원자 단면적에 해당 원소의 수밀도를 곱해 더한 값입니다.

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

여기서 $w_i$ 는 질량 분율, $n_i$ 는 수밀도입니다. 세 성분은 다음과 같습니다:

- **광흡수** $\tau$ — 광자가 흡수되어 속박 전자를 방출합니다. 낮은 에너지에서 지배적이며, 흡수단 사이에서 대략 $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ 로 감소합니다. 내각 전자가 방출되면 [형광](fluorescence.md)이 생길 수 있습니다.
- **Rayleigh (가간섭) 산란** — 속박 전자에 의한 탄성 산란으로, 가간섭 형상 인자 $F(q)$ 와 관련됩니다.
- **Compton (비가간섭) 산란** — 약하게 속박된 전자에 의한 비탄성 산란으로, 비가간섭 함수 $S(q)$ 와 관련됩니다. 감쇠에서 차지하는 비율은 광자 에너지가 높을수록 커집니다. 산란된 광자는 파장이 다음만큼 이동합니다

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

**흡수단**은 광자 에너지가 어떤 전자각 ($K$, $L_3$, …)의 결합 에너지를 넘을 때 나타나는 $\tau$ 의 급격한 상승입니다. **점프비**는 흡수단을 가로질러 $\mu/\rho$ 가 증가하는 배수입니다. **질량 에너지 흡수 계수** $\mu_\text{en}/\rho$ 는 $\mu/\rho$ 중에서 에너지를 국소적으로 침착시키는 부분입니다 (산란 및 형광 광자가 운반해 가는 에너지는 제외).

### 굴절, 임계각, 그리고 SLD

고체의 X선 굴절률은 **1보다 약간 작으며**, 다음과 같이 표현됩니다

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

여기서 $n_i$ 는 원소 $i$ 의 수밀도, $r_e$ 는 고전 전자 반경입니다. $\mu_\text{abs}$ 는 감쇠의 흡수성 부분 ($f''$ 에 연결됨)이며, 위의 총 $\mu$ 와 같을 필요는 없습니다. 후자는 Rayleigh 및 Compton 산란도 포함하기 때문입니다. $\delta>0$이면 X선과 표면이 이루는 각이 작은 **임계각** $\alpha_c$보다 작으면 **외부 전반사**가 일어납니다.

$$\alpha_c \simeq \sqrt{2\delta}.$$

흡수가 있으면 반사율이 1보다 낮아집니다. 흡수단 바로 위에서는 $\delta$가 음수가 될 수도 있습니다. 이 경우 임계각이 존재하지 않으므로 ReciPro는 임계각을 표시하지 않습니다. **산란 길이 밀도**의 실수부 $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$는 $\delta$를 결정하며 반사율 측정에 쓰이는 중성자 SLD에 대응하는 X선 물리량입니다. 임계각 $\alpha_c$는 탭의 표에 **θc (임계각)**로 표시됩니다.

---

## 전자 — 산란, 감속, 그리고 비정거리

고체 내의 빠른 전자는 **산란**(방향 변경)하는 동시에 연속적으로 **에너지를 잃습니다**.

### 탄성 산란과 평균 자유 행로

탄성 단면적 $\sigma_\text{el}$ 은 단일 원자가 전자를 얼마나 쉽게 탄성 산란시키는지를 측정합니다. ReciPro 는 **50 eV – 36.4 keV** 에서 **NIST Mott** 단면적 (차폐된 원자 퍼텐셜에서 상대론적 Dirac 방정식의 부분파 해)의 표를 사용합니다. 이 범위 밖이거나 표에 없는 원소의 경우 **차폐 Rutherford** 근사로 되돌아갑니다. 둘은 경계에서 완벽히 매끄럽게 이어질 필요는 없습니다. 총 단면적은 미분 단면적의 각도 적분입니다,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

차폐 파라미터 $\eta$는 차폐가 없는 러더퍼드 단면적의 전방 발산을 막습니다. 두 방법 모두 전자를 상대론적으로 다룹니다. 단면적에서 다음 관계를 얻습니다.

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

거시적 산란 계수와 **탄성 평균 자유 행로** — 탄성 사건 사이의 평균 거리 — 가 주어집니다.

### 저지능과 비탄성 손실

에너지는 주로 전자적 여기(이온화, 플라스몬)로 손실됩니다. **저지능**은 양의 양으로 정의됩니다,

$$S(E) = -\frac{dE}{ds} > 0,$$

여기서 $s$는 궤적을 따라 잰 **경로 길이**로, 산란 변수 $\sin\theta/\lambda$가 아닙니다. 저지능 그래프에는 이 $S$를 그립니다. keV 에너지 영역에서는 대략 다음 **베테** 식을 따릅니다.

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

여기서 $J$ 는 고체의 **평균 여기 에너지**입니다. ReciPro는 **상대론적 Bethe 식**으로 전자의 충돌 저지능을 계산하며, $J$를 **Joy–Luo (1989)**에 따라 $J' = J/(1 + kJ/E)$로 바꿉니다($k = 0.0299\ln Z + 0.7307$, $E$와 $J$의 단위는 keV). **비탄성 평균 자유 행로** (IMFP)는 비탄성 충돌 사이의 평균 거리이며, ReciPro 는 이를 **TPP-2M** 예측 공식으로 계산합니다,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

여기서 $E$ 는 eV, $\lambda_\text{in}$ 는 Å 단위, $E_p$ 는 **플라스몬 에너지**이며, 매개변수 $\beta_\text{T},\gamma_\text{T},C,D$ 는 $E_p$, 밀도, 띠 간격, 그리고 원자가 전자 수로부터 구성됩니다.

### 두 종류의 비정거리

- **CSDA 비정** — 전자가 감속하면서 이동하는 총 경로 길이로, 저지능의 역수를 에너지에 대해 적분하여 구합니다(연속 감속 근사, continuous-slowing-down approximation):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(저에너지 차단값 $E_\text{cut}$ 아래에서는 위의 Bethe 식이 더 이상 성립하지 않습니다.)

- **Kanaya–Okayama 비정거리** — 산란에 의한 방향 변화를 고려하여 **침투 깊이**(경로 길이가 아님)를 추정하는 경험식:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## 중성자 — 거시적 단면적과 1/v 법칙

중성자의 경우 ReciPro는 천연 동위 원소 조성을 갖는 원소의 **핵 단면적**으로 감쇠를 계산하며, 에너지에 따른 그래프는 그리지 않습니다. 빔의 감쇠를 결정하는 거시적 전체 단면적은 가간섭성 산란, 비가간섭성 산란, 흡수 단면적의 합입니다.

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

감쇠 길이는 $1/\Sigma_\text{total}$ 입니다. 대부분의 핵종에서 흡수 단면적은 중성자 속도 $v$ 에 반비례합니다(**1/v 법칙**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

흡수가 강한 Cd, Sm, Eu, Gd는 저에너지 **공명**으로 1/v 법칙에서 벗어납니다. 이 원소 중 하나라도 포함되면 ReciPro는 평균 흡수 단면적에 별표를 붙입니다. 가간섭 **산란 길이 밀도** $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$ 는 위의 X선 SLD의 중성자 대응물입니다.

---

## 한눈에 보는 침투

세 가지 빔은 매우 다른 깊이를 탐침합니다:

| 빔 | 대표적인 시료 | 일반적인 감쇠 길이 또는 적합한 시료 두께 | 관련 물리량 |
|---|---|---|---|
| X선 (≈8 keV) | 분말 / 단결정 | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| 전자 (≈200 keV) | TEM 박막 | 10–100 nm (적합한 TEM 박막 두께의 예) | 탄성 MFP + 비탄성 손실 |
| 중성자 (열) | 벌크, cm 크기 | 1–10 cm | $\Sigma_\text{total}$ |

---

## 함께 보기

- [원자 산란 인자](scattering-factor.md) — Rayleigh/Compton 뒤의 $F(q)$/$S(q)$ 분할, 그리고 Mott–Bethe 관계 (위에서 사용한 NIST Mott 단면적과는 다른 모델).
- [형광](fluorescence.md) — X선 광흡수 뒤에 이어지는 완화.
- [3. 빔 상호작용](../../3-beam-interaction.md) — *감쇠 & 수송* 탭.
- [8. 전자 궤적](../../8-electron-trajectory.md) · [12. EBSD 시뮬레이션](../../12-ebsd-simulation.md) — 전자 비정거리가 사용되는 곳.
