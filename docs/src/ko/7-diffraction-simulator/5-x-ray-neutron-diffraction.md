# X선 / 중성자 회절 시뮬레이션

**X선 / 중성자 회절 시뮬레이션**은 단결정 X선 및 중성자 회절 패턴을 계산합니다. [회절 시뮬레이터](index.md)의 주요 모드 중 하나입니다.

> 그리기 및 저장과 같은 모든 모드에 공통인 조작은 [개요 페이지](index.md)를 참조하십시오.

GUI 조건: 파원 = X선 / 중성자 · 광학계 = 평행 빔 / 세차 (X선, ZOLZ) / 후방 라우에 (X선) · 강도 계산 = 여기 오차만 / 운동학적 & 여기 오차

![X선 / 중성자 모드의 회절 시뮬레이터](../../assets/cap-ko-auto/FormDiffractionSimulator-xray.png)

---

## 개요

회절에 흔히 쓰는 X선은 일반적인 투과전자현미경의 전자보다 파장이 깁니다. 따라서 에발트 구의 곡률이 더 크고 회절 조건을 동시에 만족하는 역격자점은 대체로 더 적습니다. 다중 산란이 약할 때는 운동학 이론으로 강도를 근사할 수 있습니다. ReciPro는 전자에 대해서만 동역학적 회절 계산을 지원합니다.

---

## 파원 {#wave-length}

![파원](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

**파원**으로 **X선**을 선택합니다. X선은 두 가지 방식으로 지정할 수 있습니다: 특성 X선과 싱크로트론 방사광.

### 특성 X선

**Element**와 **전이**를 선택하면 특성 X선 파장이 결정됩니다. 전이는 Siegbahn 표기법(Kα₁ / Kα₂ / Kβ 등)으로 지정합니다. 대표적인 원소의 Kα₁ 파장:

| 원소 | 선 | 파장 (Å) | 에너지 (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### 싱크로트론 방사광

**Element**를 **0: Custom**으로 설정하고 에너지(keV) 또는 파장(Å)을 직접 입력합니다. 임의의 파장을 사용할 수 있습니다.

---

## 광학계 {#incident-beam-mode}

![광학계](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

X선에는 세 가지 모드를 사용할 수 있습니다.

### 평행 빔 {#parallel}

평면파가 결정에 입사합니다.

### 세차 (X선, ZOLZ) — 세차 카메라 {#precession-x-ray--precession-camera}

역격자의 0차 라우에 영역(ZOLZ) 층만 기록하는 X선 세차 사진을 시뮬레이션합니다. 디바이 링은 2θ 눈금 원과 같이 반지름 $2L_2\sin\theta$ ($L_2$ = 카메라 길이 2) 의 원으로 그려집니다.

### 후방 라우에 (X선) — 후방반사 라우에 {#back-laue-back-reflection-laue}

백색(다색) X선으로 후방반사 라우에 패턴을 시뮬레이션합니다. **파원** 컨트롤의 에너지 / 파장 입력란과 원소 선택이 숨겨지고 그 대신 **Flat white** 가 표시됩니다. 스폿은 선원 쪽의 카메라 길이 위치에 놓인 **빔에 수직인** 평면 검출기에 투영됩니다. [검출기 기하](index.md#detector-geometry)의 검출기 기울기 **Tau / Phi**는 사용되지 않습니다.

- 백색 스펙트럼은 **50 keV**에서 잘립니다: 반사는 $d = \lambda(50\ \text{keV})/2$까지 수집되며, 스펙트럼 가중치는 적용되지 않습니다.
- 원점을 지나는 같은 직선 위의 고조파 $n\mathbf{g}$는 같은 스폿에 떨어집니다. 그 $\lvert F\rvert^2$는 합산되며, 가장 강한 스폿을 기준으로 정규화됩니다.
- **이상 분산 (f', f'')**은 비활성화되며(에너지가 하나로 정해지지 않기 때문), 이 모드에서는 **반사점 반지름**에 단위가 없습니다.
- 2θ (마우스 위치, 스폿 레이블, 2θ 눈금)는 산란각입니다: 중앙의 빔 구멍에서 180° 이며 바깥쪽으로 갈수록 작아집니다.
- 결정이 둘 이상이면(또는 **결정별 지정 색**이 켜져 있으면) 각 결정의 스폿은 그 결정의 색으로 그려집니다.

---

## 강도 계산

![강도 계산](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

아래 설명은 평행 빔과 세차 X선 회절에 적용됩니다. 후방 라우에 모드에서는 두 설정 모두 구조 인자의 절댓값을 제곱하고 겹치는 고차 반사의 강도를 합산합니다.

### 여기 오차만

스폿의 크기나 밝기는 평행 빔에서는 역격자점이 에발트 구에서 반지름 방향으로 벗어난 거리, 세차에서는 0차 라우에 영역의 평면에서 벗어난 거리에 따라 정해집니다. 스폿을 그리는 거리의 한계와 이 모드에서만 나타나는 옵션(금지 반사 등)은 [SAED](1-saed-simulation.md#여기-오차만)와 같습니다.

### 운동학적 & 여기 오차

여기 오차에 더해, 구조 인자의 절댓값을 제곱한 $\lvert F_{hkl} \rvert^2$가 강도에 반영됩니다. 로런츠 인자와 편광 인자는 포함되지 않습니다.

- **이상 분산 (f', f'')** (X선 전용, 기본값 켜짐) : 디바이 링 계산을 포함해 원자 산란 인자에 현재 X선 에너지에서의 이상 분산 보정항 f′와 f″를 더합니다. 반전 중심이 없는 결정에서는 이 때문에 프리델 법칙이 깨져 $hkl$과 $\bar h\bar k\bar l$(Bijvoet 쌍)의 강도가 달라질 수 있습니다. [구조 인자](../appendix/a2-beam-interaction/structure-factor.md)를 참고하세요.

---

## 스팟 표시

![외관](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

항목은 [SAED의 스폿 표시](1-saed-simulation.md#spot-appearance)와 같습니다.

---

## 디바이 링 (다결정)

도구 모음에서 **디바이 링**을 활성화하면 다결정 시료의 디바이 링이 표시됩니다. 설정은 [그리기 오버레이 탭](index.md#drawing-overlay-tabs)의 **디바이 링** 탭에 있습니다.

---

## 중성자 회절

**파원**에서 **중성자**를 선택하면 중성자 회절 패턴을 계산합니다.
에너지(meV) 또는 파장(Å 또는 nm, 전환 가능, 기본값 Å)을 입력합니다. **광학계**는 **평행 빔**만 가능하며, 강도 계산은 **여기 오차만** 또는 **운동학적 & 여기 오차**입니다. 운동학적 강도는 원자 산란 인자 대신 중성자 산란 길이를 사용합니다.

---

## X선 회절과 전자 회절의 차이

| 특징 | X선 회절 | 전자 회절 |
|---------|-------------------|----------------------|
| 파장 | 길다 (0.5–2.5 Å) | 짧다 (0.02–0.04 Å) |
| 에발트 구 곡률 | 크다 | 작다 (거의 평평함) |
| 동시 반사 | 적다 | 많다 |
| 산란 인자 | 원자 산란 인자 $f(s)$ | 전자 산란 인자 $f_e(s)$ |
| 동역학적 효과 | 일반적으로 작다 | 크다 |
| 소광 규칙 | 운동학 계산에서는 성립합니다. 실험에서는 다중 회절로 금지 반사가 나타날 수 있습니다. | 다중 산란에 의해 위반될 수 있음 |

---

## 공통 작업

검출기 기하학은 아래의 창에서 설정합니다([검출기 기하](index.md#detector-geometry) 참조).

![검출기 기하학 설정](../../assets/cap-ko-auto/FormDiffractionSimulatorGeometry.png)

---

## 같이 보기

- [회절 시뮬레이터 (개요)](index.md)
- [SAED 시뮬레이션](1-saed-simulation.md)
- [세차 전자 회절 (PED) 시뮬레이션](2-ped-simulation.md)
- [수렴빔 전자 회절 (CBED) 시뮬레이션](3-cbed-simulation.md)
- [좌표계 — 결정 배향](../appendix/a1-coordinate-system/1-orientation.md)
