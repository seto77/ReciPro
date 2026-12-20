---
title: HRTEM / STEM Simulator
---

# HRTEM / STEM Simulator

**HRTEM/STEM 시뮬레이터**는 선택한 결정과 방위에 대해 TEM 격자무늬(HRTEM) 이미지, STEM 이미지, 투영 결정 퍼텐셜을 시뮬레이션합니다. 계산을 실행하려면 **시뮬레이션**을 클릭하십시오.

![HRTEM/STEM 시뮬레이터](../../assets/cap-ko-auto/FormImageSimulator.png)

창은 좌우 두 부분으로 나뉩니다. **왼쪽**은 시뮬레이션 결과를 표시하고 그 표시 방식(이미지 창, 밝기, 색, 축척 막대 등)을 조정하며, **오른쪽**에는 계산 조건(**광학 특성**과 **시뮬레이션 설정**)이 있습니다.

---

## 이 페이지와 모드별 페이지

- **이 페이지(개요)**: 모든 모드에 공통인 조작과 **왼쪽의 결과 표시 및 조정 컨트롤**을 설명합니다.
- **모드별 페이지**: 해당 모드에서 **오른쪽**에 나타나는 모든 설정을 다루며, 각 페이지만 읽어도 완결되도록 구성되어 있습니다(따라서 일부 설정은 여러 페이지에 중복해서 나옵니다).

| 모드 | 내용 | 페이지 |
|------|----------|------|
| **HRTEM** | 고분해능 TEM 격자무늬 이미지 | [HRTEM 시뮬레이션](1-hrtem-simulation.md) |
| **STEM** | 주사 투과 전자 현미경 이미지 (BF / ABF / LAADF / HAADF) | [STEM 시뮬레이션](2-stem-simulation.md) |
| **Potential** | 투영 결정 퍼텐셜 ($U_g$ / $U'_g$) | [퍼텐셜 시뮬레이션](3-potential-simulation.md) |

---

## 키보드 및 마우스 단축키

결과는 하나 이상의 이미지 창으로 표시됩니다. 이들은 ReciPro의 표준 [이미지 보기 탐색](../21-shortcuts.md)을 사용하며, 모든 창이 함께 이동하고 확대/축소됩니다.

| 단축키 | 동작 |
|----------|--------|
| <kbd>F1</kbd> | 온라인 매뉴얼의 이 페이지 열기 |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (이미지 그리드에 포커스) | 이미지를 메타파일로 클립보드에 복사 |
| 왼쪽 드래그 / 가운데 드래그 | 이미지 이동 (모든 창이 함께 이동) |
| 마우스 휠 위 / 아래 | 커서 위치에서 확대 (×2) / 축소 (×1/2) |
| 마우스 오른쪽 버튼으로 사각형 드래그 | 선택한 영역으로 확대 |
| 마우스 오른쪽 클릭 / 오른쪽 더블 클릭 | 축소 (×1/1.2) |
| <kbd>CTRL</kbd> + 마우스 오른쪽 버튼으로 사각형 드래그 | 직사각형 영역 선택 |
| 창을 왼쪽 더블 클릭 | 해당 창 최대화 / 그리드 복원 (다중 창 레이아웃) |
| 마우스 이동 (버튼 없음) | 커서 위치의 좌표(pm)와 픽셀 값 읽기 |

이 단축키는 창의 **단축키 힌트** 메뉴에서도 확인할 수 있습니다.

→ 모든 창을 한눈에 보려면 **[21. 키보드 및 마우스 단축키](../21-shortcuts.md)**를 참조하십시오.

---

## 목표별 빠른 경로

| 목표 | 시작 지점 | 참조 |
|------|------------|-----------|
| HRTEM 이미지 하나 계산 | **이미지 모드**를 **HRTEM**으로 설정한 다음, **TEM 조건**에서 가속 전압과 디포커스를 설정 | [HRTEM 시뮬레이션](1-hrtem-simulation.md), [HRTEM 이미지 형성](../appendix/a3-bloch-wave/hrtem.md) |
| STEM 이미지 계산 | **이미지 모드**를 **STEM**으로 설정한 다음, **STEM 옵션**에서 수렴각과 검출기를 설정 | [STEM 시뮬레이션](2-stem-simulation.md), [STEM 계산](../appendix/a3-bloch-wave/stem.md) |
| 투영 퍼텐셜 보기 | **이미지 모드**를 **Potential**로 설정 | [퍼텐셜 시뮬레이션](3-potential-simulation.md) |
| 두께/디포커스 시리즈 생성 | HRTEM에서 **단일/연속 모드**와 이미지 조건을 구성 | [HRTEM 시뮬레이션](1-hrtem-simulation.md) |
| TDS와 함께 HAADF-STEM 사용 | 원자 온도 인자를 0이 아닌 값으로 설정하고 STEM 검출기를 LAADF / HAADF로 이동 | [STEM 계산](../appendix/a3-bloch-wave/stem.md) |

---

## 기본 작업 흐름

1. 메인 창에서 결정과 방위를 선택한 다음, 이 창을 엽니다.
2. **이미지 모드**에서 HRTEM, STEM 또는 Potential을 선택합니다.
3. **광학 특성**에서 가속 전압, 디포커스, 수차, 조리개, STEM 수렴각 등을 설정합니다(모드별 페이지 참조).
4. **시뮬레이션 설정**에서 두께, 이미지 크기, 해상도, 블로흐파 개수, 부분 가간섭성 모델 등을 설정합니다(모드별 페이지 참조).
5. **시뮬레이션**을 클릭한 다음, 필요에 따라 왼쪽의 **조정**, **정규화**, **표시**로 표시 방식을 조정합니다.

---

## 이미지 모드 선택

![이미지 모드](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

오른쪽 위의 **이미지 모드**에서 계산 종류를 선택합니다. 오른쪽 패널(**광학 특성**과 **시뮬레이션 설정**)은 선택한 모드에 맞게 바뀝니다.<div style="clear: both;"></div>

- **HRTEM** — 고분해능 TEM 격자무늬 이미지 → [HRTEM 시뮬레이션](1-hrtem-simulation.md)
- **STEM** — 주사 투과 전자 현미경 이미지 → [STEM 시뮬레이션](2-stem-simulation.md)
- **Potential** — 투영 결정 퍼텐셜 → [퍼텐셜 시뮬레이션](3-potential-simulation.md)

---

## 이미지 영역 (왼쪽)

창의 왼쪽 절반에 시뮬레이션된 이미지가 표시됩니다. 위쪽의 상태 표시줄은 커서 위치(**X:**, **Y:**)와 커서 아래의 이미지 **값:**(강도)을 보고하며, 그 옆에는 현재 색상 맵과 밝기 범위를 반영하는 **낮음 → 높음** 강도 척도가 표시됩니다.

여러 장의 이미지가 생성되는 경우(연속 이미지, 또는 퍼텐셜의 크기/위상) 이미지는 격자 모양으로 배열되며, 모든 창이 함께 확대/축소되고 이동합니다.

---

## 결과 표시와 조정 (왼쪽 패널) {#display-settings}

왼쪽 아래의 패널에서 결과의 표시 방식 — 밝기, 색, 정규화, 오버레이 — 을 조정합니다. 이 설정은 모든 모드에 적용되며, 재계산 없이 바로 반영됩니다.

### 조정

![조정](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : 표시 강도 범위의 하한(검정)과 상한(흰색). 트랙바로 콘트라스트를 조정합니다.
- **색** : 이미지의 색 척도 — **Gray scale** 또는 **Cold-warm**(파랑에서 빨강).
- **가우시안 블러 (FWHM)** : 체크하면 오른쪽에 지정한 반치전폭(pm)의 가우시안 블러를 적용하여, 유한한 분해능(점 퍼짐 함수)을 근사합니다. 체크되어 있는 동안에는 새로 계산된 이미지에도 블러가 적용됩니다. FWHM은 각 이미지를 계산할 때의 **해상도**(pm/px)로 픽셀 수로 환산됩니다. <!-- 261105Cl 監査: FormImageSimulator.cs:ApplyGaussianBlur -->

### 정규화

![정규화](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **이미지별** : 체크하면 이미지마다 따로 정규화합니다(체크 해제 시 시리즈 전체가 공통 척도를 사용합니다).
- **Min** / **Max** : 정규화의 하한 / 상한을 이미지의 최솟값 / 최댓값 대신 오른쪽에 지정한 값으로 고정합니다.
- **EDX 공통** : [EDX 맵](2-stem-simulation.md#stem-edx)이 표시되어 있고 계산 결과 채널이 둘 이상일 때만 표시됩니다. 같은 물리량의 모든 채널을 하나의 표시 범위에 둡니다. EDX 맵은 **Min** / **Max** 로 다시 척도화되지 않으며, 하한은 0으로 고정되고 상한만 **이미지별** / **EDX 공통** 을 따릅니다.
- 이 그룹은 Potential 모드에서는 숨겨집니다.

### STEM 이미지

![STEM 이미지](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

STEM 모드에서만 표시됩니다. 계산된 STEM 이미지 중 어떤 산란 성분을 표시할지(**탄성**, **TDS**, **탄성 & TDS**) 선택합니다. 같은 계산에서 [STEM-EDX 맵](2-stem-simulation.md#stem-edx)도 계산했다면 네 번째 선택지로 **EDX**를 고를 수 있습니다. STEM 전용 항목이므로 [STEM 시뮬레이션](2-stem-simulation.md) 페이지에서도 설명합니다.

### 표시

![표시](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

이미지 위에 겹쳐 표시할 항목을 설정합니다.

- **단위 격자** : 투영된 단위 격자의 윤곽을 겹쳐 표시하여, 이미지 콘트라스트와 결정 격자의 대응을 확인할 수 있습니다. **a**, **b**, **c** 에 평행한 모서리가 각각 빨강, 초록, 파랑으로, 이미지 중심을 기준으로 그려집니다.
- **레이블** : 각 창의 레이블을 겹쳐 표시합니다 — HRTEM / STEM에서는 두께 `t=` 와 디포커스 `f=` (nm), Potential 모드에서는 창 이름(예: *Ug magnitude*). **크기**(글꼴 크기)와 **색**을 지정할 수 있습니다.
- **축척 막대** : 축척 막대를 겹쳐 표시합니다. **길이**(nm)와 **색**을 지정할 수 있습니다.

---

## 시뮬레이션 실행

![Simulation actions](../../assets/cap-ko-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **시뮬레이션** : 현재의 결정, 현미경 조건, 두께, 디포커스, 표시 설정으로 계산을 실행합니다.
- **정지** : 실행 중인 계산을 중단합니다(계산 중에만 표시).
- **실시간 시뮬레이션** : 체크하면 결정을 회전할 때마다 즉시 재계산합니다(STEM 모드에서는 숨겨짐).
- **사전 설정** : TEM 결상 조건을 저장하고 불러오는 사전 설정 창을 표시/숨김 전환합니다(아래의 [프리셋 목록](#preset-list) 참조).

### 프리셋 목록 {#preset-list}

<!-- screenshot: Preset list window (FormPresets) with a few entries -->

**프리셋 목록** 창은 시뮬레이터 설정의 이름 붙은 스냅숏을 보관합니다. 스냅숏에는 이미지 모드, 가속 전압, Cs, Cc, ΔV, 디포커스, β, 대물 조리개(크기와 이동), HRTEM 부분 가간섭성 모델, 두께, 단일/연속 모드, 시리즈가 변화시키는 양(두께 / 디포커스)과 그 **시작 / 간격 / 개수**, 연속 두께 / 디포커스 목록, 이미지 크기와 해상도, 블로흐파 수, 그리고 STEM 설정(수렴각, 검출기 각도, 광원 크기, 슬라이스 두께, 각분해능, 계산 방법, HOLZ 층 수, 탄성 산란각 상한, **EDX 맵 계산** 및 **선 계열 (Kα, Lα…)**)이 저장됩니다. 목록은 ReciPro 설정과 함께 저장되므로 재시작 후에도 유지됩니다. 이전 버전에서 저장한 프리셋에는 단일/연속 설정이 들어 있지 않으며, 그런 프리셋을 적용하면 그 설정은 바뀌지 않습니다. <!-- 261105Cl 監査: FormPresets.cs ImageSimulatorSetting (SerialImageMode ほか) -->

- 항목을 클릭하면 즉시 적용됩니다.
- **확인** 은 현재 설정을 유지한 채 창을 닫고, **취소** (또는 <kbd>Esc</kbd>)는 창을 닫으면서 창을 열었을 때의 설정으로 되돌립니다.
- **프리셋 목록 관리** : 체크하면 항목을 클릭해도 선택만 되고(적용되지 않음), **이름** 상자와 **추가** / **교체** / **이름 바꾸기** / **삭제** 버튼이 나타납니다. **추가** 는 현재 설정을 주어진 이름으로 추가하고, **교체** 는 선택한 항목을 그 자리에서 현재 설정과 **이름** 상자의 이름으로 덮어쓰며, **이름 바꾸기** 는 이름만 바꿉니다.

현미경 프리셋(ARM300F, 2100F, …)은 이 목록에 없으며, **TEM 조건** 의 마우스 오른쪽 클릭 메뉴에 있습니다([HRTEM 시뮬레이션](1-hrtem-simulation.md#tem-conditions) 참조).

---

## 파일 메뉴

![파일 메뉴](../../assets/cap-ko-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **이미지 저장** : **이미지로 (PNG 형식)**, **이미지로 (TIFF 형식)**, **메타파일로 (EMF/SVG/PDF)** 중 하나로 저장합니다. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> PNG와 메타파일(EMF, SVG 또는 PDF. 저장 대화 상자의 파일 형식으로 선택)은 표시된 그대로(표시 범위와 색 척도) 저장합니다. **연속 이미지 모드에서 개별 저장**(기본값 켬)은 한 장의 타일 이미지 대신 각 창을 별도의 파일로 저장합니다. TIFF는 항상 창마다 부동소수점 파일 하나를 오버레이 없이 저장합니다. 저장되는 것은 **조정** 의 표시 범위가 아니라 **정규화** 후(적용한 경우 **가우시안 블러 (FWHM)** 후)의 픽셀 값입니다. 기본값(**Min** 0, **Max** 1, **이미지별**)에서는 EDX 맵을 제외한 각 이미지의 값을 0–1 범위로 변환합니다. 원래 계산값을 내보내려면 **Min**, **Max**, **가우시안 블러 (FWHM)**를 모두 끄세요. 블러를 켜면 EDX 맵에도 적용됩니다. TIFF 태그 *ImageDescription* 에는 픽셀 값의 의미(물리량, 표시용 척도화 여부, 블러)와 두께, 디포커스, 픽셀 크기가 영어로 기록됩니다. STEM과 HRTEM 이미지에는 계산 조건(결정, 빔 수, 광학 조건, 모델, 기본값과 다른 설정)과 ReciPro 버전도 기록되며, 매크로 함수 `STEM.RunInfo()` 와 `HRTEM.RunInfo()` 도 이 조건을 텍스트로 반환합니다.
- **이미지 복사** : **이미지로** 또는 **메타파일로 (EMF)** 클립보드에 복사합니다.
- **기호 겹쳐 인쇄** (기본값 켬) : 단위 격자, 레이블, 축척 막대를 저장하거나 복사하는 PNG / EMF / SVG / PDF 이미지에 합쳐 넣습니다.
- **TEM 파라미터 불러오기** / **TEM 파라미터 저장** : 시뮬레이터 설정을 XML 파일(`*.rpis`)로 읽거나 씁니다. 파일에는 [프리셋](#preset-list)과 같은 항목 — 이미지 모드, 가속 전압, 수차, 디포커스, 대물 조리개, 두께와 단일/연속 설정, 이미지 크기와 해상도, STEM 설정 등 — 이 들어 있으므로, 조건을 보관하거나 다른 컴퓨터와 공유할 수 있습니다. 파일에 없는 항목(예: 이전 버전이 쓴 파일)은 창의 초기값으로 설정되고 알 수 없는 항목은 무시됩니다. 읽을 수 없는 파일은 메시지로 알려 줍니다. 불러와도 이미지를 다시 계산하지는 않습니다. <!-- 261106Cl 作者の決定 E7: FormPresets.cs ImageSimulatorSetting.SaveXml/LoadXml -->

## 도움말 메뉴

![도움말 메뉴](../../assets/cap-ko-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **HRTEM 시뮬레이션의 기본 개념** : HRTEM 이미지 형성에 대한 설명([부록 A3.2](../appendix/a3-bloch-wave/hrtem.md))을 엽니다.

계산 라이브러리는 더 이상 이 창에서 고르지 않습니다. HRTEM 이미지 합성은 네이티브 라이브러리(C++/Eigen)를 사용할 수 있으면 자동으로 사용합니다. 사용하지 않으려면 [메인 창](../0-main-window.md)의 **옵션 ▸ Crystallography.Native 라이브러리 사용 안 함 (재시작 필요)** 를 켜십시오. <!-- 261106Cl 作者の決定 E12: 計算ライブラリの切替を廃止 -->

---

## 함께 보기

- [HRTEM 시뮬레이션](1-hrtem-simulation.md)
- [STEM 시뮬레이션](2-stem-simulation.md)
- [퍼텐셜 시뮬레이션](3-potential-simulation.md)
- [동역학적 회절 (블로흐파)](../appendix/a3-bloch-wave/index.md)
- [회절 시뮬레이터](../7-diffraction-simulator/index.md)
- [전자 궤적](../8-electron-trajectory.md)
