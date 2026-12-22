# 내장 함수

ReciPro 매크로에서 사용할 수 있는 클래스와 함수의 전체 레퍼런스입니다.

---

## File 클래스

| 함수 | 설명 |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | 폴더 선택 대화 상자를 표시하고 선택한 경로를 반환. `filename` 을 주면 그 파일이 들어 있는 폴더를 반환한다 |
| `File.GetFileName()` | 파일 선택 대화 상자를 표시하고 선택한 경로를 반환 |
| `File.GetFileNames()` | 다중 파일 선택 대화 상자를 표시하고 경로 목록을 반환 |
| `File.ReadCrystalList(filename)` | 결정 목록 파일(*.xml)을 불러오기. `filename` 을 생략하면 대화 상자를 연다 |
| `File.ReadCrystal(filename)` | CIF/AMC 결정 파일을 불러오기. `filename` 을 생략하면 대화 상자를 연다. 지정한 파일을 읽을 수 없으면 오류로 매크로를 중단하며 현재 결정은 그대로이다 |
| `File.ExportAsCIF(filename)` | 현재 결정을 CIF로 내보내기. `filename` 을 생략하면 대화 상자를 연다 |
| `File.ReadText(filename)` | 텍스트 파일을 UTF-8 로 읽어 문자열로 반환. `filename` 을 생략하면 대화 상자를 연다. `Crystal.LoadCifText()` / `SaveText()` 와 짝으로 사용 |
| `File.SaveText(textData, filename)` | 텍스트 데이터를 파일에 저장. `textData` 를 UTF-8 로 기록하며, `filename` 을 생략하면 저장 대화 상자를 연다 |

---

## Crystal 클래스

현재 선택된 결정을 읽고, pending 초안을 통해 결정을 생성·편집합니다.

### 읽기

| 속성 / 함수 | 설명 |
|---|---|
| `Crystal.Name` | 결정 이름 |
| `Crystal.ChemicalFormula` | 화학식 |
| `Crystal.Density` | 밀도(g/cm³) |
| `Crystal.GetCellInAng()` | 격자 상수를 `[a, b, c, alpha, beta, gamma]`(Å·도)로 가져오기 |
| `Crystal.SpaceGroupName` | 공간군의 Hermann–Mauguin 기호(설정이 여러 개인 군에서는 `:2`, `:H` 등의 설정 접미사 포함) |
| `Crystal.SpaceGroupNumber` | International Tables 공간군 번호(1–230) |
| `Crystal.HasPending` | pending 초안이 열려 있는지 |
| `Crystal.GetDSpacingInAng(h, k, l)` | (hkl)의 면간 거리 (Å) |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | 두 면의 법선이 이루는 각 (도. 180은 반평행) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | 두 방향이 이루는 각 (도) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | 면의 법선과 방향이 이루는 각 (도. 90이면 방향이 면 안에 있음) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | 두 면의 정대축 `[u, v, w]` (최소 정수. 평행하면 `[0, 0, 0]`) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | 두 방향을 포함하는 면 `[h, k, l]` |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Laue 군에서 등가인 면·방향 (개수가 다중도) |
| `Crystal.GetExtinctionRule(h, k, l)` | (hkl)을 금지하는 소멸칙 (허용되면 `''`) |
| `Crystal.GetStructureFactor(h, k, l, source)` | 변위 파라미터를 포함한 운동학적 구조 인자 `[진폭, 위상 (도)]`. `source`는 `'electron'` (Å, 기본값) 또는 `'xray'` (전자 수) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | 측정한 스폿 패턴을 지수화합니다. 두 스폿의 면간 거리 (Å)와 투과 스폿을 꼭짓점으로 하는 사잇각 (도)으로부터 정대축 후보를 잘 맞는 순서로 행 `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (계산값)로 반환합니다. 모든 후보는 각 오차가 허용 범위 안이며, `score`는 순위용입니다. 기본값은 2 %, 2°, 10개. `d3` (두 스폿 사이의 거리를 면간 거리로 나타낸 값)은 생략할 수 있는 확인입니다. 금지 스폿은 `includeForbidden`이 아니면 제외합니다 |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | 선택한 결정의 분말 회절 피크를 반사마다 한 행 `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d는 Å, 2θ는 도, 강도는 가장 강한 피크를 100으로 한 상대값)으로, d가 큰 순서로 반환합니다. d가 같은 반사는 같은 피크 번호입니다. `radiation`은 `'xray'` (기본값), `'neutron'`, `'electron'`; `wavelengthInAng`가 0이면 X선은 Cu Kα1, 전자는 200 kV (중성자는 필수); 범위는 2θ ≤ `twoThetaMaxDeg` (기본값 120°)와 d ≥ `dMinInAng` (전자의 기본값 0.8 Å)입니다. 강도는 운동학적이며 X선은 로렌츠-편광 인자를 포함합니다. 공간군으로 금지된 반사는 제외합니다 |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | 선택한 결정의 조성과 밀도를 가진 평평하고 두꺼운 시료에 가속 전압 `voltageKv` (5~30 kV, 기본값 20), 기울기 `tiltDeg` (0~80°, 기본값 0)로 전자 `electrons`개 (100~20000, 기본값 5000)를 넣는 몬테카를로 (전자 궤적 창과 같은 모델)의 통계를 `[침투 깊이 p50, p90, p95, 손실 깊이 p50, p90, p95, 손실 반경 p50, p90, p95, 후방 산란 계수, 그 95% 구간의 하한, 상한, 후방 산란 전자의 평균 에너지 (keV), Kanaya–Okayama 도달 범위]` (길이는 nm)로 반환합니다. 침투 깊이는 각 전자의 가장 깊은 점, 손실의 p90은 시료에 남은 에너지의 90%가 들어가는 깊이 (반경은 입사점으로부터의 거리)입니다. 난수를 쓰므로 값은 실행마다 조금씩 달라집니다. MCP의 `electron_trajectory`와 같은 계산입니다 |

### 생성과 편집 (초안 → Commit)

결정은 **pending 초안**으로 조립합니다: 초안을 시작하고 setter 로 값을 채우면, `Commit()` 이 전체 검증 → 결정 구축 → 현재 결정으로의 적용을 한 번에 수행합니다 (CIF 파일을 읽을 때처럼 GUI 와 열려 있는 모든 시뮬레이터가 갱신됩니다). `Commit()` 이 실패하면 검증 오류를 전부 모아서 보고하고, 현재 결정은 바꾸지 않으며 초안도 유지되므로 수정 후 그대로 다시 Commit 할 수 있습니다.

| 함수 | 설명 |
|---|---|
| `Crystal.BeginCreate(name)` | 새 결정의 초안을 시작 |
| `Crystal.BeginEdit()` | 현재 결정에서 초안을 시작(격자·공간군·원자·방위를 이어받음) |
| `Crystal.LoadCifText(cifText)` | CIF 텍스트(.cif 파일의 내용. 경로가 아님)에서 초안을 시작 |
| `Crystal.SetName(name)` | 초안의 이름을 변경 |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | 격자 상수를 **Å·도**로 설정. 호출할 때마다 격자 전체를 다시 지정한다. 생략한 인수는 공간군 제약에서 도출되며(입방정이면 `a` 만으로 충분), 명시값이 제약과 모순되면 오류 |
| `Crystal.SetSpaceGroup(symbol)` | 공간군을 기호로 설정(HM 짧은/전체 표기 또는 Hall. 공백과 `_` 무시). 설정이 여러 개인 군에서는 설정을 붙인다(`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) — 모호한 기호는 후보 목록과 함께 오류 |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | 공간군을 IT 번호(1–230)로 설정. 설정이 여러 개이면 `setting`(`'1'`, `'2'`, `'H'`, `'R'`, `'b1'` 등)으로 선택 |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | 비대칭 단위의 원자를 추가: 원소 기호·분율 좌표·점유율(0 < occ ≤ 1, 기본 1)·등방성 B(Å², 기본 0). 등가 위치·Wyckoff 기호·다중도는 자동 도출 |
| `Crystal.ClearAtoms()` | 초안의 원자를 전부 삭제 |
| `Crystal.Commit()` | 초안을 검증·구축·적용 |
| `Crystal.Cancel()` | 초안을 파기 |

```python
ReciPro.Crystal.BeginCreate('NaCl')
ReciPro.Crystal.SetSpaceGroup('Fm-3m')
ReciPro.Crystal.SetCellInAng(5.6402)
ReciPro.Crystal.AddAtom('Na', 'Na', 0, 0, 0)
ReciPro.Crystal.AddAtom('Cl', 'Cl', 0.5, 0.5, 0.5)
ReciPro.Crystal.Commit()

base = ReciPro.Crystal.GetCellInAng()
for k in range(-2, 3):
    ReciPro.Crystal.BeginEdit()
    ReciPro.Crystal.SetCellInAng(base[0] * (1 + 0.01 * k))
    ReciPro.Crystal.Commit()
```

`Commit()` 성공 후 다음 `BeginEdit()` 은 **갱신된** 결정을 기점으로 하므로 변경이 누적됩니다 — 절대값으로 스캔할 때는 위 예처럼 루프 전에 기준값을 읽어 두십시오. Commit 한 결정을 결정 목록에 등록하려면 `CrystalList.Add()` 를 호출합니다.

---

## CrystalList 클래스

| 함수 / 속성 | 설명 |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | 선택한 결정의 인덱스를 가져오기/설정 |
| `CrystalList.SelectByName(name)` | 대소문자를 구분하여 이름이 정확히 일치하는 첫 번째 항목만 선택하고 True를 반환합니다. 이름이 비어 있거나 일치하는 항목이 없으면 선택을 유지하고 False를 반환합니다. |
| `CrystalList.Count` | 결정 목록에 등록된 결정의 수 |
| `CrystalList.Add()` | 현재 결정을 목록에 추가 |
| `CrystalList.Replace()` | 선택한 결정을 교체 |
| `CrystalList.Delete()` | 선택한 결정을 삭제 |
| `CrystalList.ClearAll()` | 모든 결정을 지우기 |
| `CrystalList.MoveUp()` | 선택한 결정을 위로 이동 |
| `CrystalList.MoveDown()` | 선택한 결정을 아래로 이동 |

---

## Dir 클래스

| 함수 | 설명 |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` | 오일러 각으로 방위를 설정 (라디안) |
| `Dir.EulerInDegree(phi, theta, psi)` | 오일러 각으로 방위를 설정 (도) |
| `Dir.EulerInDeg(phi, theta, psi)` | `EulerInDegree`의 별칭 |
| `Dir.Rotate(ax, ay, az, angle)` | 임의의 축을 중심으로 회전 (라디안) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | 임의의 축을 중심으로 회전 (도) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | 정대축 [uvw]을 중심으로 회전 (라디안) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | 정대축 [uvw]을 중심으로 회전 (도) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | 면 법선 (hkl)을 중심으로 회전 (라디안) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | 면 법선 (hkl)을 중심으로 회전 (도) |
| `Dir.ProjectAlongPlane(h, k, l)` | 면 법선을 화면에 수직으로 설정 |
| `Dir.ProjectAlongAxis(u, v, w)` | 정대축을 화면에 수직으로 설정 |
| `Dir.GetEuler()` | 현재 방위를 Z-X-Z 오일러 각 `[phi, theta, psi]`(라디안)으로 가져오기 |
| `Dir.GetEulerInDeg()` | 현재 방위를 Z-X-Z 오일러 각 `[phi, theta, psi]`(도)로 가져오기 |
| `Dir.GetRotationMatrix()` | 현재 회전 행렬을 9 요소 배열 `[R11, R12, R13, R21, R22, R23, R31, R32, R33]` 로 가져오기(`SpotID.CandidateList()` 와 같은 규약) |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | 회전 행렬의 9 요소로 방위를 설정(검증과 재직교화를 거쳐 적용) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | 이축 경사 홀더의 경사 안내. 현재 방위를 경사 `tiltX`, `tiltY` (도)에서의 방위로 보고, 정대축 [uvw] (`includeEquivalent`이면 반전을 포함한 등가축도)을 빔에 맞추는 Tilt X, Tilt Y를 행 `[u, v, w, tiltX, tiltY, angle, reachable]` (각도는 도, `reachable`은 1 또는 0)로 반환합니다 (도달 가능한 것을 먼저, 가까운 순). 홀더 설정은 TEM 홀더 시뮬레이션 창과 같으며, `tiltXDirection`은 양의 기울기 X로 빔이 결정 위를 움직이는 화면상의 방향 (기본값 −29°. 회전축은 거기서 90°), `tiltYPlus`는 Tilt Y의 극성, 한계는 기본 ±30° (기준값)입니다 |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | 지수가 `maxIndex` (1–6) 이하이고 경사 한계 안에서 도달할 수 있는 정대축을 가까운 순으로 `HolderTilts`와 같은 행으로 반환합니다 (기본 20개) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | 선택한 결정의 면 (i1 i2 i3)의 극 (`isPlane`이 True, 기본값) 또는 방향 [i1 i2 i3]의, 방향 [`centerU` `centerV` `centerW`] (기본값 [001])를 중심으로 하는 스테레오 투영에서의 위치를 `[x, y, 중심으로부터의 각도, 방위각, 위 반구]`로 반환합니다. x·y는 투영의 바깥 원을 단위원으로 하는 좌표 (오른쪽·위가 양), 각도는 도, 방위각은 오른쪽에서 반시계 방향 (중심에서는 NaN), 위 반구는 1 (보는 쪽) 또는 0 (반대쪽, 거울 위치에 그림)입니다. 기본값은 Wulff (등각), `schmidt`가 True이면 Schmidt (등적). 위쪽은 c축을 그림 면에 투영한 방향 (중심이 c축이면 b축)이며 주 창의 방위와는 무관합니다. MCP의 `stereonet`과 같은 계산입니다 |

오일러 각은 짐벌 위치(θ = 0 또는 180°)에서 유일하지 않으므로, `Euler()` 뒤의 `GetEuler()` 는 같은 자세를 재현하지만 같은 숫자가 된다고는 보장하지 않습니다. 방위를 정확히 저장·복원하려면 `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` 를 사용하십시오. 전체 규약은 [4. 회전 기하학](../4-rotation-geometry.md) 에 설명되어 있습니다.

---

## DifSim 클래스

### 창 제어

`DifSim.Open()` / `DifSim.Close()`

### 파동원

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### 속성

| 속성 | 형식 | 설명 |
|----------|------|-------------|
| `Energy` | double | 에너지 (X선·전자는 keV, 중성자는 meV) |
| `Wavelength` | double | 파장 (nm) |
| `Thickness` | double | 시료 두께 (nm) |
| `NumberOfDiffractedWaves` | int | 블로흐파의 수 |
| `CameraLength2` | double | 카메라 길이 (mm) |
| `ExcitationError` | double | 스폿 반지름 (nm⁻¹): 운동학/여기 오차 모드에서 `SpotInfo()`는 \|Sg\|가 이 값 이내인 반사를 내보냅니다 |
| `SkipRendering` | bool | 동역학 모드(`Calc_Dynamical()`)에서만 유효: 블로흐파 계산은 그대로 실행되지만(따라서 `SpotInfo()`는 유효) 반사점은 그려지지 않으며, 그동안 저장한 이미지에는 반사점이 없습니다. 운동학/여기 오차 모드에서는 효과가 없습니다 |

### 빔 모드

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### 계산 모드

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### 이미지 설정

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `ImageResolutionInMM` | 해상도 (mm/pixel) |
| `ImageResolutionInNMinv` | 해상도 (nm⁻¹/pixel) |
| `ImageWidth` / `ImageHeight` | 이미지 크기 (pixel) |
| `ImageSize(w, h)` | 이미지 크기 설정 |

### 검출기

| 속성 | 설명 |
|----------|-------------|
| `Tau` / `TauInDeg` | 검출기 기울기 각 τ (rad / deg) |
| `Phi` / `PhiInDeg` | 검출기 회전축 φ (rad / deg) |
| `Foot(x, y)` | 시료에서 검출기로 내린 수선의 발 위치 (mm, 이미지 중심 기준). 이미지 중심 자체는 검출기 좌표 (−x, −y)에 있습니다. `Foot(0, 0)`이면 수선의 발이 이미지 중심에 옵니다 |

### 홀더 기울기 및 CBED

| 함수 | 설명 |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | X와 Y의 절대 경사각을 도 단위로 설정하고 적용된 각도 쌍을 반환합니다. 방향과 극성은 Dir.HolderTilts와 같습니다. `linkOnly=True`이면 결정을 회전하지 않고 현재 방위를 지정한 경사각에 연결합니다. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | 모든 각도를 라디안으로 처리합니다. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | 수렴 반각과 각도 간격(mrad), 첫 두께(nm), 빔 수를 설정합니다. endNm을 생략하면 한 두께만 사용합니다. 연속 계산 시 범위를 stepNm으로 정확히 나눌 수 있어야 합니다. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | 전자 회절 창을 열고 CBED 계산이 끝날 때까지 기다립니다. 두께 개수를 반환하고 첫 두께를 표시합니다. |
| `SelectCBEDThickness(index)` | 0부터 시작하는 인덱스로 두께를 선택하고 그 값(nm)을 반환합니다. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · 디스크 지름 방향의 픽셀 수 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### 출력

| 함수 | 설명 |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. 겹쳐 그린 요소와 화면 색상을 포함한 패턴을 저장합니다. 파일 이름을 생략하면 대화 상자가 열립니다. |
| `SaveAsEmf(filename)` | EMF. 겹쳐 그린 요소와 화면 색상을 포함한 패턴을 저장합니다. 파일 이름이 `.svg` 또는 `.pdf`로 끝나면 SVG 또는 PDF로 저장합니다. 파일 이름을 생략하면 대화 상자가 열립니다. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | 현재 패턴을 PNG로 저장. `filename` 을 생략하면 대화 상자를 연다 |
| `SpotInfo()` | 스폿 데이터를 CSV 문자열로 가져오기. 동역학적 SAED 계산에서 φ는 출사면의 복소 진폭입니다. PED에서 `φ_re`는 방위 평균 강도의 제곱근이고 `φ_im`은 0입니다. |

이 예에서는 현재 결정의 두께가 10, 20, 30 nm일 때 표시되는 이미지를 각각 TIFF로 저장합니다.

```python
d = ReciPro.DifSim
d.Source_Electron()
d.Energy = 200
d.SetCBED(2, 0.5, 10, 64, 30, 10)
for i in range(d.SimulateCBED()):
    nm = d.SelectCBEDThickness(i)
    d.SaveAsTif("cbed_%g_nm.tif" % nm)
```

---

## SpotID 클래스

[Spot ID v2](../11-spot-id-v2.md) 를 매크로에서 구동합니다. 이미지 또는 스폿 목록 읽기 → 스폿 검출 → 방위 동정 → 후보 목록 취득까지를 창을 조작하지 않고 실행할 수 있습니다. `FindSpots()` 와 `Identify()` 는 처리가 끝난 뒤에 돌아오므로 그대로 이어서 호출할 수 있습니다.

### 창 조작

`SpotID.Open()` / `SpotID.Close()`

### 입사파의 종류

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### 처리 흐름

| 함수 | 설명 |
|------|------|
| `SpotID.LoadFile(filename)` | **파일 > 불러오기** 와 같은 방식으로 파일을 읽는다. `.csv` 는 스폿 목록으로(먼저 이미지를 읽어야 함), 그 밖의 확장자는 회절 도형 이미지로 읽는다(dm3, dm4, mrc, ipa, tif 등 지원 형식). `filename` 을 생략하면 파일 선택 대화 상자를 연다 |
| `SpotID.FindSpots()` | 읽어들인 이미지에서 스폿을 검출하고 피팅한다(**스폿 검출 & 피팅** 버튼과 동일) <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | 검출된 스폿을 설명하는 방위를 탐색하고(**스폿 식별** 버튼과 동일) 후보 수를 반환한다. 대상 결정은 메인 창의 결정 목록에서 선택 중인 것. 이미지를 읽어들이지 않았거나, 등록된 스폿이 두 개 미만이거나, 결정을 선택하지 않았으면 탐색하지 않고 0 을 반환한다 |
| `SpotID.CandidateList()` | 후보 방위 목록을 CSV 텍스트로 반환한다 |
| `SpotID.SpotList()` | 관측 스폿 목록을 CSV 텍스트로 반환한다(열은 **스폿 정보** 의 **저장** 버튼과 동일). `File.SaveText()` 와 함께 저장하면 `LoadFile()` 로 다시 읽을 수 있다 |

`CandidateList()` 는 후보마다 결정 이름, Z-X-Z 오일러 각(도), 회전 행렬의 9 성분 R11–R33(결정 좌표계 → 실험실 좌표계, 열벡터에 작용), 잔차의 평균 제곱(nm⁻²), 관측 스폿과 *hkl* 지수의 대응을 반환합니다. 후보는 할당된 스폿 수의 내림차순, 그다음 잔차의 오름차순으로 정렬됩니다. 숫자는 invariant culture 로 기록되므로 소수점은 항상 마침표입니다.

### 속성

| 속성 | 형 | 설명 |
|------|----|------|
| `Energy` | double | 입사선의 에너지(X선·전자선은 keV, 중성자선은 meV) |
| `CameraLength` | double | 카메라 길이(mm) |
| `PixelSizeInMM` | double | 이미지의 픽셀 크기(mm). 쓰면 픽셀 크기 단위가 mm 로 전환되고, 읽으면 단위를 바꾸지 않고 mm 로 환산한 값을 반환한다 <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | 이미지의 픽셀 크기(nm⁻¹). 쓰면 단위가 nm⁻¹ 로 전환되고, 읽으면 단위를 바꾸지 않고 nm⁻¹ 로 환산한 값을 반환한다 |
| `MaxNumberOfSpots` | int | `FindSpots()` 가 검출하는 스폿 수의 상한 |
| `NearestNeighbor` | int | 검출되는 스폿 사이에 허용하는 최소 간격(픽셀) |
| `FittingRange` | double | 피크 피팅에 사용하는 각 스폿 주위 영역의 반지름(픽셀) |
| `AcceptableError` | double | 관측 스폿을 후보 반사에 대응시킬 때 허용하는 면간격의 상대차(%) |
| `IgnoreProhibitedReflections` | bool | 다중 회절로 나타날 수 있는 소광칙 금지 반사를 무시할지 여부. X선과 중성자에서는 항상 `true` 이며, 그동안 설정한 값은 선원을 전자로 되돌렸을 때 적용된다 <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | 여러 결정립을 탐색할지 여부. `False` 이면 단결정 |
| `MaxNumberOfGrains` | int | `MultiGrain` 이 `True` 일 때 탐색하는 결정립 방위의 최대 수 |
| `NumberOfDetectedSpots` | int | 검출된 스폿 수(읽기 전용) |
| `NumberOfCandidates` | int | 직전 `Identify()` 가 찾은 후보 수(읽기 전용) |

---

## StructureViewer 클래스

결정 구조 뷰어를 매크로에서 구동합니다. 3D 모델은 창이 표시될 때 구축되므로, `SaveImage()` 와 `Export3DModel()` 은 필요하면 먼저 창을 엽니다.

| 함수 | 설명 |
|---|---|
| `StructureViewer.Open()` | 결정 구조 뷰어 창을 연다 |
| `StructureViewer.Close()` | 결정 구조 뷰어 창을 닫는다 |
| `StructureViewer.SaveImage(filename)` | 메인 뷰의 렌더링 이미지를 PNG 로 저장(픽셀 크기는 창의 **크기 (W×H)** 상자). `filename` 을 생략하면 저장 대화 상자를 연다 |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | 표시 중인 구조를 3D 모델로 내보낸다(**파일** 메뉴의 **Export 3D model (3MF/STL/GLB)...** 과 동일). 확장자로 형식을 정한다(`.stl` 단색 / `.3mf` 원소별 색 / `.glb` 화면 표시용). GLB는 현재 방위를 유지하고 결합을 굵게 하는 설정은 무시한다. 필수는 `filename` 뿐입니다. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. 매크로는 인쇄 기본값을 사용합니다. GLB 대화 상자와 같게 하려면 다음을 지정하세요 `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. `fixedScaleInMMperNm` > 0 을 주면 여러 모형을 같은 축척으로 만들 수 있다. `filename` 은 `.stl`, `.3mf` 또는 `.glb`로 끝나야 한다(대화 상자는 열리지 않음). 삼각형 수와 출력 크기를 담은 정보 문자열을 반환한다 |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## HRTEM / STEM / Potential 클래스

이 세 가지 이미지 시뮬레이션 클래스는 많은 멤버를 공유합니다. 반복을 피하기 위해 아래 표에서는 자리 표시자를 사용합니다.

- **`#`** : **HRTEM**, **STEM**, **Potential**에 공통. `#`를 `HRTEM`, `STEM`, 또는 `Potential`로 바꿉니다 (예: `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : **HRTEM**과 **STEM**에만 공통. `$`를 `HRTEM` 또는 `STEM`으로 바꿉니다.
- 명시적인 클래스 이름으로 작성된 멤버(`STEM.…` / `HRTEM.…`)는 해당 클래스에만 속합니다. **Potential** 클래스는 자체 멤버를 추가하지 않으며, `#` 멤버만 사용합니다.

### 창 제어

| 함수 | 설명 |
|----------|-------------|
| `#.Open()` | 이미지 시뮬레이터 창을 열기 |
| `#.Close()` | 이미지 시뮬레이터 창을 닫기 |
| `#.Simulate()` | 현재 설정으로 시뮬레이션을 실행; STEM 계산이 진행 중이면 오류 |

### 현미경 / 광학계

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `#.AccVol` | 가속 전압 (kV) |
| `$.Thickness` | 시료 두께 (nm) |
| `$.Defocus` | 디포커스 (nm) |
| `$.Cs` | 구면 수차 Cs (mm) |
| `$.Cc` | 색 수차 Cc (mm) |
| `$.DeltaV` | 에너지 퍼짐 ΔV, FWHM (eV) |
| `$.Scherzer` | Scherzer 디포커스 (nm, 읽기 전용) |
| `STEM.ConvergenceAngle` | 수렴 반각 (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | 환형 검출기의 내부/외부 반각 (mrad) |
| `STEM.EffectiveSourceSize` | 유효 전자원 크기, FWHM (pm) |
| `HRTEM.Beta` | 조명 반각 β (라디안) |
| `HRTEM.ApertureSemiangle` | 대물 조리개 반각 (라디안) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | 대물 조리개 이동 (라디안) |
| `HRTEM.OpenAperture` | 대물 조리개 열림 (true/false) |
| `HRTEM.PointResolution` | 점 분해능 0.66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, 읽기 전용. Cs = 0이면 NaN) |
| `HRTEM.InformationLimit` | 정보 한계 √(πλΔ/2). 시간적 가간섭성의 포락선이 e<sup>−2</sup>로 떨어지는 곳 (nm, 읽기 전용. Δ는 Cc와 ΔV에서 오는 초점 퍼짐. 둘 중 하나가 0이면 NaN) |

### 시뮬레이션 속성

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | 회절된 (블로흐) 파의 지정 개수 |
| `#.ImageWidth` / `#.ImageHeight` | 이미지 크기 (pixel) |
| `#.ImageSize(width, height)` | 이미지 크기 설정 (pixel) |
| `#.ImageResolution` | 이미지 해상도 (nm/pixel) |
| `STEM.AngularResolution` | 수렴빔의 각도 해상도 (mrad). 0보다 크고 `STEM.ConvergenceAngle`보다 작은 값을 지정합니다. |
| `STEM.SliceThickness` | TDS 계산을 위한 슬라이스 두께 (nm). 입사 방향별에서만 사용 |
| `STEM.Method` | 계산 방법: `"auto"`(기본값. 쓸 수 있으면 `"shared_matrix"`, 아니면 `"per_direction"`), `"shared_matrix"`(행렬 공유) 또는 `"per_direction"`(입사 방향별). [계산 방법](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) 참조. 먼저 설정한다: 그 방법이 쓸 수 없는 `TdsKernel`과 `HolzBothSides`를 기본값으로 되돌린다(`"auto"`에서는 항상) |
| `STEM.HolzLayers` | 행렬 공유: 0차 라우에 영역의 양쪽에 각각 넣는 고차 라우에 영역의 층 수(0–8). −1(기본값)은 자동 |
| `STEM.ElasticLimit` | 행렬 공유: 탄성 산란각 상한(mrad). 수렴 반각부터 523까지. 0(기본값)은 자동(EDX 맵을 계산할 때는 더 큰 값 사용) |
| `STEM.HolzBothSides` | 입사 방향별에서만 사용. 빔 기저에 0층 양쪽의 고차 라우에 영역(HOLZ)을 넣는다(true/false, 기본값 true). 후보 빔을 g → −g로 닫고 쌍(g, −g)마다 두 빔의 추정 중요도의 합으로 순위를 매겨, 대략 지정한 수가 되도록 각 라우에 층의 빔 수를 정한다. 빔 수가 같아도 계산 시간은 한쪽 기저보다 길어질 수 있다. false는 한쪽 기저(주로 에발트 구 쪽)로, 시험에서는 빔 수를 늘려도 TDS가 몇 % 작게 나왔다. 저장하지 않음 |
| `STEM.TdsKernel` | TDS 계산의 검출기 커널: `"default"`(행렬 공유에서는 `"momentum"`, 입사 방향별에서는 `"local"`), `"momentum"`(행렬 공유만. 간섭하는 두 파의 운동량을 따로 다룸), `"local"`(국소 근사. 좁은 명시야 검출기에서는 열 확산 산란 강도가 음수가 될 수 있음) 또는 `"midpoint"`(입사 방향별만, 실험적. 검출기 고리를 각 빔 쌍의 평균 운동량만큼 옮김). 원자 변위가 비등방성이면 `"momentum"`은 항상 변위 텐서를 사용하고, `"local"`은 **흡수에 원자 변위 텐서를 그대로 사용** 설정을 따르며, `"midpoint"`는 반사마다 그 방향의 B 값을 사용함. 저장하지 않음 |
| `STEM.Threads` | STEM 계산에 사용하는 스레드 수의 상한(0 = 사용 가능한 논리 프로세서 수를 상한으로 사용, 기본값 0). 양의 값은 병렬 작업을 제한한다(다른 무거운 프로그램과 동시에 실행할 때 등). 계산 시간은 늘어나지만 상은 변하지 않는다(반올림 오차 범위). 저장하지 않음 |
| `HRTEM.Mode_LinearImage()` | 선형 이미지 (준-가간섭성) 모델 사용 |
| `HRTEM.Mode_TCC()` | TCC (transmission cross coefficient) 모델 사용 |

### 단일 / 연속 이미지 모드

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `$.SingleImageMode()` | 단일 이미지 모드로 전환 |
| `$.SerialImageMode(withThickness, withDefocus)` | 연속 이미지 모드로 전환 |
| `$.SerialImageThicknessStart` / `Step` / `Num` | 연속 두께: 시작 (nm) / 간격 (nm) / 개수 |
| `$.SerialImageDefocusStart` / `Step` / `Num` | 연속 디포커스: 시작 (nm) / 간격 (nm) / 개수 |

### 이미지 속성

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `#.UnitCellVisible` | 단위 격자 표시 (true/false) |
| `#.LabelVisible` | 이미지 레이블 표시 (true/false) |
| `#.LabelSize` | 레이블 글꼴 크기 |
| `#.ScaleBarVisible` | 축척 막대 표시 (true/false) |
| `#.ScaleBarLength` | 축척 막대 길이 (nm) |
| `#.GaussianBlurEnabled` | 가우시안 블러 적용 (true/false) |
| `#.GaussianBlurFWHM` | 가우시안 블러 FWHM (pm) |
| `STEM.DisplayBoth()` | 탄성 성분과 TDS 성분을 모두 표시 |
| `STEM.DisplayElastic()` | 탄성 성분만 표시 |
| `STEM.DisplayTDS()` | TDS (비탄성) 성분만 표시 |
| `STEM.EdxEnabled` | 내각 껍질별로 생성된 빈자리 수의 EDX 맵을 계산합니다. 특성 X선 광자 수 맵도 계산하려면 STEM 창에서 **선 계열 (Kα, Lα…)**을 선택합니다. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | 마지막 계산에서 표시 중인 STEM 신호(Both, Elastic, TDS 또는 선택한 EDX 맵)의 표시용 정규화와 흐림 적용 전 원시 값을 행 순서대로 1차원 `double[]` 배열로 반환(원소 수는 폭 × 높이, 맨 위가 0행). Both, Elastic, TDS는 검출기에 도달하는 입사 전자의 비율. `thicknessIndex`와 `defocusIndex`(0부터)는 연속 이미지의 순서를 따르며, 단일 이미지에서는 생략 |
| `STEM.BasisSummary()` | 마지막 STEM 계산(`STEM.GetImageValues`가 읽는 상)에 사용한 빔 기저의 요약을 반환: 빔 수(및 요청한 수), 정대축과 입사빔으로부터의 어긋남 각, 라우에 영역 층 l별 빔 수와 면내 범위, 중심이 검출기 고리 안에 들어가는 탄성 빔 수, 검출기 안의 가장 낮은 HOLZ 고리와 그 띠의 빔 중 기저에 들어 있는 수, 사용한 옵션. 행렬 공유에서는 입사 방향의 수, 푼 행렬의 개수와 차원, 탄성 산란각 상한, 넣은 라우에 영역, 1차 라우에 영역의 고리, TDS 커널 |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | 마지막 HRTEM 상의 원시 값을 행 순서대로 1차원 `double[]` 배열로 반환합니다(원소 수는 폭 × 높이, 맨 위가 0행). 표시용 정규화와 흐림 전의 값이며, 입사 빔을 1로 한 강도입니다. `thicknessIndex`와 `defocusIndex` (0부터)는 연속 상의 순서이며, 단일 상에서는 생략합니다. 상 시뮬레이터에서 마지막으로 계산을 마친 HRTEM 상이며, 마지막 계산이 HRTEM이 아니거나 끝나지 않았으면 실패합니다 |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | 마지막 STEM 또는 HRTEM 계산의 조건을 영어 텍스트로 반환합니다: 결정(구조 식별값 포함), 전압, 요청한 빔 수와 실제 빔 수(행렬 공유에서는 한 행렬에 들어가는 빔 수의 최댓값), 광학 조건, 두께와 디포커스 값, 결정 방위, 산란 인자와 흡수 모델, 풀이 방법, 기본값과 다른 모델 설정. 현재 화면의 값이 아니라 그 계산에 사용한 조건입니다. 마지막 계산이 다른 종류이거나 완료되지 않았으면 실패합니다. |

### 이미지 저장

| 속성 / 함수 | 설명 |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | PNG로 저장 (filename을 생략하면 대화 상자 표시) |
| `#.SaveImageAsTif(filename)` | TIFF로 저장 (filename을 생략하면 대화 상자 표시) |
| `#.SaveImageAsEmf(filename)` | 파일 이름을 지정하면 EMF로 저장합니다. 끝에 `.emf`가 없으면 `.svg`나 `.pdf` 뒤에도 `.emf`를 붙입니다. 파일 이름을 생략하면 대화 상자에서 EMF, SVG, PDF를 선택할 수 있습니다. |
| `#.SaveIndividually` | 연속 모드에서 각 이미지를 개별적으로 저장 (true/false) |
| `#.OverprintSymbols` | 저장된 이미지에 단위 격자 / 레이블 / 축척 막대를 겹쳐 인쇄 (true/false) |

---

## 전역 함수

| 함수 | 설명 |
|----------|-------------|
| `ReciPro.ApiVersion` | 매크로 API 버전 (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | 지정한 밀리초만큼 대기. `ReciPro.Sleep(ms)`로 호출한다 <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## 참고

- [20. 매크로](index.md)
- [20.2. 예제](2-examples.md)
