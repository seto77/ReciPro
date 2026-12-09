# STEM 시뮬레이션

**STEM (Scanning Transmission Electron Microscopy)** 시뮬레이션은 블로흐파 방법을 사용하여 주사 투과 전자 현미경 영상을 계산합니다.

![STEM 모드의 시뮬레이터](../../assets/cap-ko-auto/FormImageSimulator-stem.png)

> 이 페이지는 **Image mode = STEM**일 때 오른쪽에 나타나는 모든 설정을 나열합니다. 왼쪽에 있는 결과 표시, 밝기, 정규화 컨트롤에 대해서는 [개요 페이지](index.md)를 참조하세요. STEM 전용 **표시 대상**만 아래에 다시 설명합니다.

---

## 개요

수렴 전자빔이 시료를 주사하고, 각 주사 위치에서 투과 및 산란된 전자가 환형 검출기로 수집됩니다. ReciPro는 블로흐파 방법(동역학적 계산)으로 STEM 영상을 계산합니다.

### 계산 흐름

1. 각 주사 위치에서, 수렴 프로브의 모든 입사 방향에 대해 블로흐파 방법으로 회절 강도를 계산합니다.
2. 산란 강도를 검출기의 각도 범위에 걸쳐 적분합니다.
3. 탄성 산란과 열 확산 산란(TDS) 기여를 모두 계산할 수 있습니다.

이론에 대해서는 [부록 A3.4 — STEM 계산](../appendix/a3-bloch-wave/stem.md)을 참조하세요.

---

## 검출기 유형

| 검출기 | 각도 범위 | 주요 기여 | 콘트라스트 |
|----------|-------------|-------------------|----------|
| **BF** (명시야) | 0 – 수렴각 | 탄성 | 위상 콘트라스트 |
| **ABF** (환형 명시야) | 수렴각의 안쪽 부분 | 탄성 | 경원소 감응성 |
| **LAADF** (저각 환형 암시야) | 수렴각 바로 바깥쪽 | 탄성 + TDS | 변형 감응성 |
| **HAADF** (고각 환형 암시야) | 수렴각 바깥쪽 멀리 | TDS (비탄성) | Z-콘트라스트 ($\propto Z^2$) |

> **전형적인 검출기 설정** (각각 STEM 옵션의 마우스 오른쪽 클릭 메뉴에서 한 번의 클릭으로 사용 가능, 모두 수렴각 α = 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## 시료 파라미터

![시료 파라미터](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **두께** : 시료 두께 (nm). 이 값은 **연속 이미지** 모드에서는 무시됩니다.

---

## TEM 조건

![TEM 조건](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| 파라미터 | 설명 | 기본값 / 전형값 |
|-----------|-------------|-------------------|
| **가속 전압** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | 가속 전압 (kV). 상대론적으로 보정된 전자 파장이 옆에 표시됩니다 | 200 kV |
| **Defocus Δf** | 대물(프로브 형성) 렌즈의 디포커스 (nm) | −57.8 nm |
| **Cs** | 구면 수차 계수 (mm). 프로브 크기에 영향을 줍니다 | 0.5–1.0 mm |
| **Cc** | 색 수차 계수 (mm) | 1.0–2.0 mm |
| **ΔV** | 전자 에너지 분포의 반치폭 (eV) | 0.5–2.0 eV |

> **β (조명 반각)는 STEM 모드에서 비활성화됩니다**. 수렴각 α가 그 역할을 대신하기 때문입니다. 디포커스와 Cs 는 HRTEM과 같은 수차 함수 $\chi$ 를 통해 프로브에 반영됩니다(음의 Δf = 부족 초점. [HRTEM 시뮬레이션](1-hrtem-simulation.md#tem-conditions) 참조). **TEM 조건**의 마우스 오른쪽 클릭 메뉴(수차 0, 셰르처 디포커스, 현미경 프리셋)도 여기서 그대로 사용할 수 있습니다.

---

## STEM 옵션 (광학)

![STEM 옵션 (광학)](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

수렴 프로브와 환형 검출기의 기하학을 설정합니다. 각 각도는 오른쪽에 역공간 반경 $\sin\theta/\lambda$ (nm⁻¹)로 환산되어 표시되기도 합니다.

| 파라미터 | 설명 | 기본값 / 전형값 |
|-----------|-------------|-------------------|
| **수렴 반각 α** | 수렴 프로브의 반각 (mrad). 값이 클수록 프로브가 미세해지고 회절 콘트라스트가 변합니다 | 25 mrad (기본값); 15–25 mrad |
| **환형 검출기 — 내측** | 환형 검출기의 내측 수집 반각 (mrad). 이 각도 안쪽의 신호는 제외됩니다 | 0 (기본값); BF: 0, HAADF: 80 |
| **환형 검출기 — 외측** | 환형 검출기의 외측 수집 반각 (mrad). 이 각도 바깥쪽의 신호는 제외됩니다 | 20 (기본값); BF: 5, HAADF: 250 |
| **유효 전자원 크기 (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | 유효 전자원 크기 (pm). 계산 후에 모든 탄성 / TDS / EDX 영상에 가우스 합성곱으로 적용됩니다. 값이 클수록 영상이 흐려지고 미세 세부 콘트라스트가 감소합니다 | 20 pm (기본값) |

검출기 각도는 STEM 기준 영상(탄성 / TDS / 탄성 & TDS)에만 적용되며, STEM-EDX 맵에는 사용되지 않습니다. 기본값은 처음 시작할 때만 적용되며, 이후에는 마지막으로 사용한 값이 복원됩니다.

---

## STEM 옵션 (시뮬레이션)

![STEM 옵션 (시뮬레이션)](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **슬라이스 두께 (TDS)** : TDS(열 확산, 비탄성) 강도를 계산할 때 사용하는 시료 슬라이스 두께 (nm, 기본값 1, 범위 0.1–10). 값이 작을수록 정확하지만 느립니다.
- **각분해능** : 입사 프로브 방향의 각도 샘플링 분해능 (mrad, 기본값 0.4). 값이 작을수록 프로브를 더 미세하게 샘플링하지만 느립니다. 프로브 방향은 $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$ 인 $N\times N$ 격자를 이루며, 그중 수렴각보다 약 5 % 큰 원판(보간용 여유) 안에 있는 방향이 계산됩니다. 따라서 방향의 수는 $\alpha/\Delta\alpha$ 의 제곱으로 늘어나며, 이것이 계산 시간을 좌우하는 가장 큰 요소입니다. 상자 아래 행에 격자가 표시됩니다(예: `그리드: 132²`). 수렴 실측값은 [프로브의 각도 샘플링](../appendix/a3-bloch-wave/stem.md#angular-sampling)을 참조하십시오.

---

## 단일/연속 모드

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![단일/연속 모드](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **단일 이미지** : 현재 두께에서 STEM 영상 하나를 계산합니다.
- **연속 이미지** : 두께 / 디포커스를 단계적으로 변화시킨 영상 시리즈를 생성합니다(**시작 / 간격 / 개수**로 설정하며, 아래의 목록을 직접 편집할 수도 있습니다).

---

## 영상 속성

![이미지 속성](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **크기 (W×H)** : 주사된 영상의 픽셀 수 (기본값 512×512). 고유 해와 $I(Q)$ 계산(상태 표시줄의 단계 1–4)은 이 값에 의존하지 않으며, 이 값은 $I(Q)$ 계수로부터 실공간 영상을 합성하는 마지막 단계에만 관여합니다. 그 비용은 픽셀 수 × $Q$ 벡터 수에 비례합니다.
- **해상도** : 샘플링 분해능 (pm/px).

---

## 회절파

![회절파](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- 베테 방법에서 사용하는 블로흐파의 최대 개수 (기본값 80). 고유값 문제의 비용은 파의 개수의 세제곱에 비례합니다. STEM ADF/HAADF 상의 기준: Si [001], 200 kV (40~120 mrad)에서 80개는 약 1.5 %, 200개는 약 0.5 % 차이가 납니다. 무거운 원소와 높은 검출기 각도 (SrTiO₃, 64~200 mrad)에서는 200개가 약 7 %, 500개가 약 1 % 차이가 납니다. 단위 격자가 큰 결정 (사방휘석 등)이나 HOLZ 고리가 검출기 각도 안에 들어오는 결정 (자철석 [001] 등)에서는 1000개 이상이 필요할 수 있습니다. <!-- 261111Cl 追加・変更: STEM の HAADF (TDS) の収束の実測 (|g| の順のビーム、Si [001] は和集合 1054 本・SrTiO₃ は 700 本を基準)。大きな単位胞・検出器の中の HOLZ の環の注意 (8 結晶の確かめ、STEM 設計書 §23) -->

---

## 콘트라스트 전달 함수 (STEM) {#ctf-stem}

**TEM 조건**의 **콘트라스트 전달 함수 (CTF)** 확인란은 HRTEM 모드와 같은 CTF 창을 엽니다. STEM 모드에서는 두 가지 선택지가 있습니다:

- **결맞음 결상** : HRTEM과 마찬가지로 $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF, ACTF 를 그리지만, $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ 는 유효 광원 크기로부터 구하며($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), PCTF / ACTF 는 수렴각에서 잘립니다.
- **비결맞음 결상** : 두 프로브 형성 조리개의 겹침 영역에 대해 렌즈 함수를 적분하고(조리개를 192 × 192 로 샘플링) $\exp(-2\pi^2\sigma_s^2u^2)$ 를 곱해 얻은 비결맞음 전달 함수를 그립니다.

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## STEM 표시 대상 (결과 측) {#stem-display-target}

![STEM 이미지](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

창의 왼쪽 아래에 있는 표시 스위치는 이미 계산된 STEM 영상의 어떤 산란 성분을 보여줄지 선택합니다(재계산 없이 전환 가능).

| 표시 대상 | 설명 |
|----------------|-------------|
| **Elastic** | 탄성 산란만으로 이루어진 영상 |
| **TDS** | 열 확산 산란만으로 이루어진 영상 |
| **Elastic & TDS** | 탄성 + TDS의 합 |
| **EDX** | 특성 X선 맵. 표시할 선(예: `O-K`)은 아래의 콤보 박스에서 선택하며, *정규화*의 **EDX 공통**을 켜면 같은 물리량의 채널(껍질 채널 = 공공, 선 계열 = X 선 광자)이 하나의 공통 표시 범위를 공유하므로, 그 안에서 채널을 전환해도 영상의 스케일이 다시 조정되지 않습니다 |

!!! note
    세 영상 모두 푸리에 합의 실수부로부터 재구성되므로 **Elastic & TDS**는 나머지 두 영상의 엄밀한 합이 됩니다. 4.944 버전까지는 절댓값을 취했기 때문에 이 일치가 깨지고 어두운 화소가 약간 밝아졌습니다. 자세한 내용은 [실수 영상으로의 재구성](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction)을 참조하십시오.

!!! note "화소 값"
    **Elastic**, **TDS**, **Elastic & TDS**의 값은 검출기에 도달하는 입사 전자의 비율이며, 모든 각도를 덮는 검출기에서는 두께 0일 때 1이 됩니다. 이 값은 *정규화*의 **Min** / **Max**를 해제했을 때 TIFF에 기록되며, 매크로 함수 `STEM.GetImageValues()`로도 얻을 수 있습니다. 4.956 버전까지는 입사 방향의 수가 아니라 (div/2)²(div는 방향 격자의 한 변의 수, **각분해능**의 `Grid: div²`)로 나누었기 때문에, 값이 약 2.7배(div에 약간 의존) 컸습니다. 표시되는 영상은 변하지 않습니다. 검출기 범위는 안쪽 각도를 포함하고 바깥쪽 각도를 포함하지 않으므로, 인접한 환형 검출기의 영상을 더하면 정확히 일치합니다.

---

## STEM-EDX 원소 맵 {#stem-edx}

![STEM-EDX 원소 맵](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

**EDX 맵 계산**에 체크하면 ADF형 영상과 함께 특성 X선 맵이 계산됩니다. 이것은 별도의 모드가 아닙니다. 탄성, TDS, EDX 신호는 모두 하나의 동일한 STEM 계산에서 함께 얻어지며, 계산 후에 [STEM 표시 대상](#stem-display-target)에서 재계산 없이 서로 전환할 수 있습니다.

원소 선택 기능은 따로 없습니다. 체크 박스를 켜면 **현재 결정과 현재 가속 전압에서 계산 가능한 모든 원소/껍질 채널**이 계산되며, 체크 박스 아래 행에 그 목록이 표시됩니다(예: `3 개 맵: O-K, Mg-K, Al-K`). 채널은 가속 전압이 30–400 kV(내장 테이블의 범위) 안에 있고, 이온화 에지가 그보다 낮으며, 해당 껍질이 내장 데이터에 포함되어 있을 때 사용할 수 있습니다. 내장 데이터의 범위는 K가 C–Sn (Z = 6–50), L1–L3가 Ca–Rn (Z = 20–86), M1–M3가 Zn–Rn (Z = 30–86), M4–M5가 As–Rn (Z = 33–86)이며, L과 M 채널은 수록된 부껍질을 합한 것입니다. 내장 테이블은 모든 채널에 대해 산란 벡터 16 Å⁻¹까지(가속 전압이 낮을 때는 그보다 짧은 범위까지)의 완전 상대론적 이온화 형상 인자를 담고 있습니다. 외삽은 하지 않습니다. 테이블의 행이 담은 범위보다 큰 산란 벡터가 필요한 곳에서는 형상 인자를 0으로 두며, 그 채널에는 EDX 콤보 박스에서 ⚠가 붙습니다. 사용 가능한 채널이 하나도 없으면 빈 맵을 만드는 대신 이유를 설명하는 메시지와 함께 계산이 거부됩니다.

프로브 방향 그리드는 *STEM 옵션 (시뮬레이션)* 의 **각분해능** 아래에 표시되며, **EDX 맵 계산**이 체크되어 있는 동안에는 권장 분할도 함께 표시됩니다(예: `그리드: 132² (권장: 48² 이상)`). 이 그리드는 **각분해능**과 수렴각에 의해 결정됩니다. 자세한 내용은 [프로브의 각도 샘플링](../appendix/a3-bloch-wave/stem.md#angular-sampling)을 참조하십시오. 권장 분할보다 작으면 ±q 에르미트 잔차가 허용치를 초과하여 계산이 중단될 수 있으므로, 값이 주황색으로 바뀌고 계산 시작 전에 확인 대화 상자가 표시됩니다.

!!! warning "값이 의미하는 것"
    껍질 채널(K, L, M)의 맵 값은 **입사 전자 1개당 생성되는 내각 공공의 수**이며, 형광 수율은 적용하지 않습니다. **선 계열 (Kα, Lα…)** 체크 박스를 켰을 때 계산하는 선 계열(Kα, Kβ, Lα, Lβ, Mα)의 맵 값은 **입사 전자 1개당 생성되는 X 선 광자 수**(전 방향, 검출 전)입니다. 형광 수율·Coster–Kronig 및 복사 캐스케이드·선 분기비(xraylib 4.2.1)를 적용했으며 오제 캐스케이드는 포함하지 않습니다. 어느 쪽이든 모델상의 양이며, 예측된 X선 계수가 아닙니다. 시료 내 자체 흡수, 검출기 입체각, 검출기 효율은 **적용되지 않습니다**. 맵은 공간 분포를 보거나 두께·방위를 비교하는 데 사용하고, 절대 정량에는 사용하지 마십시오.

### 검출기 파라미터 (예약됨)

**자체 흡수**, **취출각**, **검출기**는 배치되어 있지만 비활성화되어 있습니다. 이는 아직 구현되지 않은 검출기 모델에 속하는 항목으로, 모델이 구현될 때 패널 배치가 움직이지 않도록 미리 표시해 둔 것입니다. 이 항목들이 장차 미치게 될 영향은 성격이 서로 다릅니다.

| 요인 | 한 맵 안의 화소 간 콘트라스트 | 원소 맵 사이의 비 |
|---|---|---|
| 자체 흡수 (취출각) | **변화시킴** | **변화시킴** |
| 검출기 윈도우 / 데드 레이어 / 효율 | 영향 없음 | **크게 변화시킴** |
| 검출기 입체각, 빔 전류, 체류 시간 | 영향 없음 | 영향 없음 |

마지막 행이 ReciPro가 빔 전류와 체류 시간을 아예 노출하지 않는 이유입니다. 이 값들은 모든 맵의 모든 화소에 동일한 수를 곱하므로 어떤 비에서도 상쇄되며, 표시 정규화 후에는 그 영향이 보이지 않습니다.

### 정확도와 비용

STEM-EDX는 파의 개수나 슬라이스 두께에 추가 제한을 두지 않습니다. ADF형 영상과 동일한 계산 경로를 통해 실행되므로, STEM에서 통하는 설정은 EDX에서도 그대로 통합니다.

정확도는 파의 개수나 각분해능과 마찬가지로 사용자의 선택에 맡겨져 있습니다. 참고로, 깊이 적분 오차는 대략 **슬라이스 두께 (TDS)**에 비례하여 커집니다. 1 nm에서 약 2–3 %, 2 nm에서 4–8 %, 4 nm에서 12–23 %입니다(피크 기준 상대값, 두께 39 nm의 SrTiO₃). 슬라이스 두께를 절반으로 줄이면 오차는 대략 절반이 되고 깊이 적분의 계산량은 대략 두 배가 됩니다.

수차를 설정한 경우 (예: Cs = 1 mm + Scherzer 디포커스, α = 25 mrad) 수차 위상이 프로브 방향 그리드 위에서 빠르게 진동하므로, 그리드가 충분히 세밀해도 STEM-EDX 가 *non-Hermitian residual* 오류로 실행을 거부할 수 있습니다 — 이 거부는 몇 % 수준의 그리드 아티팩트로부터 맵을 보호하기 위한 것입니다. Cs 와 디포커스를 줄이거나 (EDX 맵의 주사 평균은 수차에 전혀 의존하지 않습니다), **각분해능**을 훨씬 세밀하게 설정하고 더 긴 계산 시간을 감수하세요.

---

## 계산 비용

STEM 시뮬레이션은 계산 비용이 많이 들므로, 다음 파라미터를 적절히 설정하세요.

| 요인 | 영향 |
|--------|--------|
| **수렴각** | 클수록 → CBED 디스크 겹침 증가 → 비용 증가 |
| **블로흐파** | 고유값 문제의 비용은 N³로 비례 |
| **각도 분해능** | 미세할수록 → 정확하지만 비용은 N²로 비례 |
| **영상 픽셀 (Size)** | 마지막 실공간 합성(픽셀 수 × $Q$ 벡터 수)에만 영향을 주며, 단계 1–4는 이 값에 의존하지 않습니다 |

---

## 온도 인자의 중요성

HAADF-STEM 시뮬레이션에서는 원자가 0이 아닌 등방성 온도 인자(디바이-월러 인자)를 가져야 합니다. 문헌 등에서 알려진 값을 사용하세요. 값을 모를 때는 시험 계산에 $B \approx 0.5\ \text{Å}^2$를 사용할 수 있습니다. 온도 인자가 0이면 TDS 강도가 0이 되어 HAADF 영상이 올바르게 계산되지 않습니다.

| 검출기 | 범위 | 주요 기여 |
|----------|-------|-------------------|
| BF, ABF | 수렴각 안쪽 | 탄성 |
| LAADF, HAADF | 수렴각 바깥쪽 | 비탄성 (TDS) |

---

## Dr. Probe와의 비교

ReciPro의 STEM 시뮬레이션은 널리 사용되는 Dr. Probe GUI (v1.10)와 밀접하게 일치하는 것으로 확인되었습니다. 아래 그림은 두께 시리즈(2.96–60.05 nm)에 걸쳐 BF, ABF, LAADF, HAADF 검출기에 대해 양쪽을 비교한 것으로, 수차가 없는 경우(왼쪽)와 Cs = 0.2 mm, 디포커스 = −25.9 nm인 경우(오른쪽)를 모두 보여줍니다. 두 코드는 모든 검출기 유형과 두께에 걸쳐 일치합니다.

![STEM 시뮬레이션 비교: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

더 자세한 보고서는 PDF로 제공됩니다: [Dr. Probe GUI (v1.10)와 ReciPro (v4.854)의 STEM 시뮬레이션 비교](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## py_multislice와의 비교

ReciPro의 STEM-EDX 원소 분포도는 독립적인 멀티슬라이스 / 동결 포논 코드인 [py_multislice](https://github.com/HamishGBrown/py_multislice)와도 대조 검증했습니다. 아래 그림은 SrTiO₃ [001], 200 kV에서의 O-K, Ti-K, Sr-L 분포도를 두께 계열(3.91〜62.48 nm)에 걸쳐 비교한 것으로, 왼쪽은 수차 없음, 오른쪽은 Cs = 0.2 mm·디포거스 −25.9 nm입니다.

![STEM-EDX 시뮬레이션 비교: py_multislice와 ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

정규화한 분포 형상은 얇은 극한에서 Ti-K와 Sr-L 모두 1〜2 %로 일치합니다. 반면 **총량**은 ±10〜17 % 차이가 나는데, 두 코드가 이온화 단면적을 서로 다른 출처에서 가져오기 때문입니다(ReciPro는 Bote–Salvat, py_multislice는 Allen 그룹의 표). 또한 ReciPro / py_multislice 비가 두께에 따라 낮아지는 것은, ReciPro의 흡수 퍼텐셜 모형이 열산란된 전자를 제거하는 반면 동결 포논에서는 그 전자들이 계속 이온화에 기여하기 때문이며, EDX에서 흡수 근사가 갖는 실질적 오차를 정량화한 결과입니다.

정량 비교 곡선과 공간 주파수 분석을 포함한 상세 보고서는 PDF로 볼 수 있습니다: [py_multislice와 ReciPro (v4.945, 이온화 데이터셋 v3.0.0)의 STEM-EDX 시뮬레이션 비교](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## 함께 보기

- [HRTEM/STEM 시뮬레이터 (개요)](index.md)
- [HRTEM 시뮬레이션](1-hrtem-simulation.md)
- [퍼텐셜 시뮬레이션](3-potential-simulation.md)
- [부록 A3.4 — STEM 계산](../appendix/a3-bloch-wave/stem.md)
