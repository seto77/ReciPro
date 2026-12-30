# HRTEM 상 형성

HRTEM 상은 출사면 파동함수 — [동역학적 코어](calculation.md)에서 얻은 투과 계수 $T_{\mathbf g}$ — 를 대물렌즈를 통과시켜 형성된다. ReciPro는 두 가지 모델을 제공한다: 빠른 **준가간섭(quasi-coherent)** 근사와 모든 빔 쌍의 간섭을 유지하는 **투과 교차 계수(transmission cross coefficient, TCC)** 모델이다. 설정은 [HRTEM 시뮬레이터](../../9-hrtem-stem-simulator/1-hrtem-simulation.md) 페이지를 참조하라.

---

## 기호

| 기호 | 의미 |
|--------|---------|
| $\mathbf R$ | 실공간(상면)에서의 X–Y 성분 |
| $\mathbf K$ | 입사 파동벡터의 X–Y 성분 |
| $\mathbf G, \mathbf H$ | 역격자 벡터의 X–Y 성분 |
| $\mathbf u$ | 공간 주파수 (예: $\mathbf K+\mathbf G$) |
| $\chi(\mathbf u)$ | 렌즈 수차 함수 |
| $A(\mathbf u)$ | 대물 조리개 함수 |
| $\Delta f$ | 디포커스 값 |
| $C_s$ | 구면 수차 계수 |
| $C_c$ | 색 수차 계수 |
| $\beta$ | 조명 반각 (유한 광원 크기) |
| $\Delta E$ | 전자 에너지 요동의 **표준 편차** (rms). GUI의 **ΔV** 상자는 반치전폭(FWHM)을 입력받으므로 $\Delta E = \mathrm{FWHM}/(2\sqrt{2\ln 2})$ |
| $\Delta_0$ | (가우시안) 디포커스 분포의 표준 편차, $\Delta_0 = C_c\,\Delta E / E$ |

---

## 렌즈 수차 함수와 조리개

$$\chi(\mathbf u) = \pi\lambda\Delta f\, u^2 + \tfrac{1}{2}\pi\lambda^3 C_s\, u^4 = \pi\lambda u^2\!\left(\Delta f + \tfrac{1}{2}\lambda^2 C_s u^2\right)$$

$$A(\mathbf u) = \begin{cases} 1 & (\mathbf u\ \text{inside the objective aperture})\\[2pt] 0 & (\mathbf u\ \text{outside the objective aperture})\end{cases}$$

---

## 준가간섭 모델

각 회절빔은 렌즈 전달에 의해 변조되고 가간섭성 포락선에 의해 감쇠된 다음, 가간섭적으로 합산된다.

$$I(\mathbf R) = |\psi(\mathbf R)|^2$$

$$\psi(\mathbf R) = \sum_{\mathbf g} T_{\mathbf g}\,\exp\!\left[2\pi i(\mathbf K+\mathbf G)\cdot\mathbf R\right]\exp\!\left[-i\chi(\mathbf K+\mathbf G)\right]A(\mathbf K+\mathbf G)\,E_c(\mathbf K+\mathbf G)\,E_s(\mathbf K+\mathbf G)$$

여기서 **시간적** 및 **공간적 가간섭성 포락선**은

$$E_c(\mathbf u) = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\, u^2\right)^2\right], \qquad E_s(\mathbf u) = \exp\!\left[-\pi^2\beta^2 u^2\!\left(\Delta f + \lambda^2 C_s u^2\right)^2\right]$$

---

## 투과 교차 계수(TCC) 모델

이 모델은 부분 가간섭성을 빔 쌍 $(\mathbf g, \mathbf h)$ 마다 다루며, 각 쌍은 투과 교차 계수를 통해 간섭한다. 두 포락선을 곱하므로 초점 퍼짐과 조명각 퍼짐의 결합은 무시되며, 대물 조리개 가장자리에서 조명각 퍼짐이 주는 효과도 무시된다.

$$I(\mathbf R) = \sum_{\mathbf g}\sum_{\mathbf h} T_{\mathbf g}\,T_{\mathbf h}^{*}\,\exp\!\left[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R\right]\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)$$

$$\mathrm{TCC}(\mathbf u, \mathbf u') = A(\mathbf u)\,A(\mathbf u')\,\exp\!\left[-i\{\chi(\mathbf u)-\chi(\mathbf u')\}\right]E_c(\mathbf u, \mathbf u')\,E_s(\mathbf u, \mathbf u')$$

여기서 **혼합** 가간섭성 포락선은

$$E_c(\mathbf u, \mathbf u') = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\right)^2\!\left(u^2 - u'^2\right)^2\right]$$

$$E_s(\mathbf u, \mathbf u') = \exp\!\left[-\pi^2\beta^2\left\{\Delta f(\mathbf u-\mathbf u') + \lambda^2 C_s\!\left(u^2\mathbf u - u'^2\mathbf u'\right)\right\}^2\right]$$

$\mathbf u' = \mathbf 0$ 으로 두면 — 빔 $\mathbf u$ 와 투과빔의 간섭 — 준가간섭 모델의 포락선 $E_c(\mathbf u)$ 와 $E_s(\mathbf u)$ 가 얻어진다.

---

## TCC 모델의 계산 비용 절감

대물 조리개 바깥의 빔($A=0$)은 기여하지 않으므로, **조리개 안쪽의 빔($A=1$)에 대해서만** 합산한다. 또한 TCC는 에르미트(Hermitian)이다,

$$\mathrm{TCC}(\mathbf u', \mathbf u) = \mathrm{TCC}(\mathbf u, \mathbf u')^{*}$$

따라서 $(\mathbf g,\mathbf h)$ 항과 $(\mathbf h,\mathbf g)$ 항은 서로 복소 켤레이며, 그 합은 실수부의 두 배와 같다. 빔에 임의의 순서를 부여하면 이중합은 대각항($\mathrm{TCC}(\mathbf u,\mathbf u)=A(\mathbf u)^2$)에 상삼각을 더한 것으로 환원되어, $\mathrm{TCC}$ 평가 횟수가 대략 절반으로 줄어든다:

$$I(\mathbf R) = \sum_{\mathbf g} |T_{\mathbf g}|^2\,A(\mathbf K+\mathbf G)^2 \;+\; 2\sum_{\mathbf g}\sum_{\mathbf h > \mathbf g} \mathrm{Re}\!\left\{ T_{\mathbf g}T_{\mathbf h}^{*}\,\exp[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R]\,\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)\right\}$$

---

## 참고

- [동역학적 계산 (공통 코어)](calculation.md) — 공유 블로흐파 코어와 투과 계수 $T_{\mathbf g}$
- [부록 A3. 블로흐파 방법에 의한 동역학적 회절](index.md)
- [9.1. HRTEM 시뮬레이션](../../9-hrtem-stem-simulator/1-hrtem-simulation.md)
