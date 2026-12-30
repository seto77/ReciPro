# 세차 전자 회절(PED) 시뮬레이션

**PED (Precession Electron Diffraction)** 시뮬레이션은 입사빔을 광축 둘레로 원뿔 형태로 세차시켜 얻어지는 전자 회절 패턴을 계산합니다.

> 그리기·저장과 같은 모든 모드에 공통인 조작은 [개요 페이지](index.md)를 참조하세요.

GUI 조건: **파원 = 전자, 광학계 = 세차 (전자), 강도 계산 = 동역학 이론 (자동)**

![PED 모드의 회절 시뮬레이터](../../assets/cap-ko-auto/FormDiffractionSimulator-ped.png)

---

## 개요

PED에서는 전자 빔을 광축 둘레로 세차시키며 세차 원뿔 위의 여러 입사 방향에 대해 회절 강도를 평균합니다. 평균하면 동역학적 효과가 줄어들 수 있지만 완전히 사라지지는 않습니다. 강도는 여전히 두께에 따라 변하며 운동학적 강도와 다릅니다.

---

## 파원 {#wavelength-setup}

![파원](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

**파원** 으로 **전자** 를 선택하고 에너지 또는 파장을 입력합니다([SAED](1-saed-simulation.md#wave-length) 와 같음).

---

## 광학계 {#incident-beam}

![광학계](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

**광학계**(입사빔의 기하 구조)에서 **세차 (전자)** 를 선택합니다. 그러면 **강도 계산**이 **동역학 이론**으로 고정되고, 블로흐파 방법 설정 패널과 세차 설정 패널이 나타납니다.

---

## 세차 설정

![세차 매개변수](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| 매개변수 | 설명 | 권장값 |
|-----------|-------------|-------------|
| **세차각** | 세차 원뿔의 반정각(mrad; 0.1–500, 기본값 50). 기본값 50 mrad는 권장 범위보다 크므로 실험의 각도를 입력하십시오 | 10–40 mrad |
| **간격** | 세차 원뿔 위에서 샘플링하는 평행빔 방향의 수(2–1080, 기본값 36). 계산 시간은 이 수에 비례하여 늘어납니다. 두꺼운 시료일수록 더 많은 방향이 필요합니다. Si와 GaAs(200 kV, 세차각 17.5 mrad)의 시험에서 32에서 64 방향으로 늘렸을 때 강도의 변화는 20 nm에서 0.05 % 미만이었지만 100 nm에서는 7–8 %였습니다(상대 L2 차이) | 36–72 |

---

## 강도 계산과 블로흐파 방법 설정

각 빔 방향의 회절 강도를 블로흐파법으로 계산하고, 반사마다 모든 방향의 강도를 평균해 PED 패턴을 얻습니다.

![블로흐파 매개변수](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| 매개변수 | 설명 | 권장값 |
|-----------|-------------|-------------|
| **회절파 개수** | 각 입사 방향에서 계산에 사용할 회절 빔 수를 지정합니다(8–1000, 기본값 240). 선택 경계에서 순위가 같으면 실제 빔 수가 더 많아질 수 있습니다. 고유값 계산량은 $O(N^3)$으로 증가합니다. | 기본값에서 시작해 늘리면서 확인 |
| **두께** | 동역학적 계산에 사용되는 시료 두께(nm; 0.01–10000, 기본값 50) | — |

동역학적 계산의 자세한 내용은 [동역학적 계산(블로흐파 방법)](../appendix/a3-bloch-wave/calculation.md)을 참조하세요.

---

## 스폿 표시

![표시](../../assets/cap-ko-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

항목은 **동역학 이론**에서의 [SAED의 스폿 표시](1-saed-simulation.md#spot-appearance)와 같으며, 강도는 모든 빔 방향에 대한 평균입니다.

---

## SAED 와의 비교

| 특징 | SAED | PED |
|---------|------|-----|
| 빔 | 평행, 고정 | 세차(원뿔 스캔) |
| 동역학적 효과 | 클 수 있음 | 방위 평균으로 줄어들 수 있음 |
| HOLZ 반사 | 관찰하기 어려울 수 있음 | 더 뚜렷하게 보일 수 있음 |
| 강도 신뢰성 | 구조 분석에는 부족할 수 있음 | SAED보다 구조 분석에 더 적합한 경우가 많음 |
| 계산 시간 | 짧음 | 긺 |

---

## 관련 항목

- [회절 시뮬레이터(개요)](index.md)
- [X선 회절 시뮬레이션](5-x-ray-neutron-diffraction.md)
- [SAED 시뮬레이션](1-saed-simulation.md)
- [동역학적 계산(블로흐파 방법)](../appendix/a3-bloch-wave/calculation.md)
