# 부록 A2. 빔 상호작용 (고체물리학적 배경)

이 부록은 [3. 빔 상호작용](../../3-beam-interaction.md)에 표시되는 수치들 뒤에 있는 **고체물리학 및 산란 물리학**을 설명합니다. 창의 조작 방법은 그 장을 참조하세요.

![Beam Interaction window](../../../assets/cap-ko-auto/FormBeamInteraction.png)

창의 네 탭에 대한 이론을 다음 순서로 다룹니다:

1. **[원자 산란 인자](scattering-factor.md)** — *단일 원자*가 각 종류의 빔을 어떻게 산란시키는지.
2. **[구조 인자](structure-factor.md)** — *단위 격자* 안의 원자들이 어떻게 간섭하는지, 디바이-월러 인자와 소광 규칙을 포함하여.
3. **[감쇠 및 수송](attenuation-transport.md)** — 빔이 물질을 통과하면서 어떻게 *제거되고 느려지는지*.
4. **[형광](fluorescence.md)** — 내각 이온화에 뒤따르는 특성 X선 방출.

---

## 산란 기하학과 변수 $s$

입사 및 산란 파동벡터를 $\mathbf k_i$ 와 $\mathbf k_s$ 로 쓰면 (탄성 산란이므로 $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), **산란 벡터**와 그 크기는 다음과 같습니다

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : 브래그 각 — 전체 산란각의 *절반*. 반사 표에는 전체 각 $2\theta$ 가 나열됩니다.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : **산란 인자** 탭의 가로축입니다.
- $d$ : 면간 거리. 브래그 조건 $\lambda = 2d\sin\theta$ 에서 $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$ 이며, 여기서 $\mathbf g$ 는 $|\mathbf g| = 1/d$ 인 역격자 벡터입니다.

창에 표시되는 양들의 관계는 다음과 같습니다:

| 창에서 | 기호 | 관계 |
|---|---|---|
| 반사 표 | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| 반사 표 | $2\theta$ | 전체 산란각, $\sin\theta = \lambda s$ |
| 산란 인자 탭 | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| 회절 피크 그림 | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "단위"
    **Kirkland** 전자 모델의 변수는 $s$ 가 아니라 $q_K = 2s = 1/d$ 입니다. [원자 산란 인자](scattering-factor.md)를 참조하세요. 이 $q_K$ 는 위의 반사 표에 나오는 $q = 2\pi/d$ 와 **다릅니다**: 둘은 인수 $2\pi$ 만큼 차이가 납니다.

### 브래그, 라우에, 그리고 에발트 구

보강 간섭이 일어나려면 파수 벡터의 차이 $\mathbf k_s-\mathbf k_i$가 역격자 벡터와 같아야 합니다(**라우에 조건**).

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

이는 $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$ 에서 다음으로 환원됩니다

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

즉 **브래그 법칙** $\lambda = 2d\sin\theta$ 입니다. 기하학적으로 이것은 **에발트 구** 작도입니다: 반사는 그 역격자점이 반지름 $1/\lambda$ 인 구 위에 놓일 때 여기됩니다. (여기서 $\mathbf g$ 는 $1/d$ 단위이므로 $\mathbf Q = 2\pi\mathbf g$ 입니다.)

---

## 위상 관례 {#phase-convention}

ReciPro는 결정학적 위상 관례로 구조 인자를 구성합니다

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

즉 지수에 **마이너스** 부호가 있습니다. 이 선택은 구조 인자 허수부(반사 표의 `F_inv`)의 부호와, 이상 분산이 켜졌을 때 프리델 쌍 사이의 관계를 고정합니다([구조 인자](structure-factor.md) 참조).

---

## 운동학적 산란 대 동역학적 산란

이 부록은 **단일 (운동학적) 산란**을 다룹니다: 입사빔이 한 번 산란하고, 회절 진폭은 구조 인자에 비례합니다. 이것은 다중 산란이 약할 때 성립합니다 — 분말, 불완전한 결정, 얇은 시료에서의 X선과 중성자, 그리고 *매우 얇은* 시료에서의 전자. (X선이라도 크고 거의 완전한 결정에서는 동역학적이 되며, 이 경우 1차 소광이 가장 강한 반사를 약화시킵니다.)

아주 얇은 결정을 제외하면 전자는 빠져나가기 전에 여러 번 산란합니다. 세기가 반사들 사이에 재분배되어 $\lvert F\rvert^2$ 은 더 이상 측정된 세기를 주지 않으므로, [부록 A3](../a3-bloch-wave/index.md)의 **동역학적** 이론이 필요합니다. 여기서 설명하는 산란 인자와 구조 인자는 두 경우 모두에 쓰입니다.

운동학적 극한에서조차 회절 진폭은 구조 인자만이 아닙니다: 두께 $t$ 인 슬래브를 통과하여 산란파를 합하면 다음을 얻습니다

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

여기서 $S_{\mathbf g}$는 역격자점이 에발트 구에서 벗어난 정도인 **여기 오차**입니다. 두께가 일정하면 강도는 $S_{\mathbf g}=0$에서 최대입니다. 여기 오차가 0이 아니면 두께에 따라 강도가 진동해 두께 줄무늬가 생깁니다.

---

## 세 가지 탐침 한눈에 보기

| | X선 | 전자 | 중성자 |
|---|---|---|---|
| 상호작용 대상 | 전자 밀도 $\rho_e$ | 정전기 퍼텐셜 $V$ | 원자핵 (및 짝짓지 않은 스핀) |
| 상호작용 세기 | 약함 | 강함 | 매우 약함 |
| 일반적인 침투 깊이 | µm – mm | nm – µm | mm – cm |
| 단일 산란 유효? | 거의 항상 | 얇은 박편만 | 거의 항상 |
| 가벼운 원자에 대한 감도 | 나쁨 ($\propto Z$) | 보통 | 종종 매우 우수 |

---

## 함께 보기

- [3. 빔 상호작용](../../3-beam-interaction.md) — 이 부록이 설명하는 GUI.
- [원자 산란 인자](scattering-factor.md) · [구조 인자](structure-factor.md) · [감쇠 및 수송](attenuation-transport.md) · [형광](fluorescence.md)
- [부록 A1. 좌표계](../a1-coordinate-system/1-orientation.md)
- [부록 A3. 동역학적 회절 (블로흐파 방법)](../a3-bloch-wave/index.md) — 이 산란 인자들을 사용하는 다중 산란 이론.
