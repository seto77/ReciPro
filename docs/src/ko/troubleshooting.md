# 문제 해결

일반적인 문제와 해결 방법입니다. 항목 중 다수는 [GitHub 이슈 트래커](https://github.com/seto77/ReciPro/issues)에 올라온 질문과 버그 보고에서 가져온 것입니다.

> **대부분의 문제는 [최신 버전](https://github.com/seto77/ReciPro/releases/latest)으로 업데이트하기만 하면 해결됩니다.**

---

## 시작 및 실행

### 증상: 프로세스는 실행 중인데 창이 나타나지 않음

**원인**: 창이 화면 밖에서 열렸습니다. 일반적으로 모니터를 변경하거나 표시 배율을 변경한 후에 발생합니다. (Issues [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**해결 방법**:

1. **작업 관리자**를 엽니다.
2. 프로세스 목록에서 **ReciPro**를 찾습니다.
3. 마우스 오른쪽 버튼으로 클릭하고 **최대화**를 선택합니다.

창이 주 디스플레이로 가져와집니다. **전환**, **앞으로 가져오기**, **최소화**는 도움이 되지 *않습니다*.

### 증상: ReciPro가 시작되지 않거나, 충돌하거나, 시작 시 멈춤

**원인**: 대부분의 경우 OpenGL 초기화가 실패하거나, 설정 값이 손상되어 있습니다.

**해결 방법** (순서대로 시도):

1. **OpenGL 비활성화**: **Ctrl** 키를 누른 채 ReciPro를 실행합니다.
2. **설정 초기화**: ReciPro가 시작되면 **옵션 ▸ 종료 시 레지스트리 설정 초기화 (재시작 후 적용)**을 선택하고 다시 시작합니다. 등록한 매크로는 유지됩니다. 시작되지 않으면 레지스트리 편집기에서 키 `HKEY_CURRENT_USER\Software\Crystallography\ReciPro`를 삭제합니다. **이 방법은 등록한 매크로도 삭제합니다.**
3. **클린 재설치**: ReciPro를 제거하고, 다음 폴더가 있으면 삭제한 후(`<user>`는 본인 계정 이름) 다시 설치합니다:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. 최신 버전으로 **업데이트**합니다.

이 중 어느 것도 도움이 되지 않으면 PC 세부 정보(CPU, GPU, Windows 버전)와 함께 [이슈를 등록](https://github.com/seto77/ReciPro/issues)해 주세요.

---

## OpenGL 문제

### 증상: 시작 시 검은 화면 또는 충돌

**원인**: 호환되지 않는 GPU 또는 원격 데스크톱 환경.

**해결 방법**:

- 이번 실행에서만 OpenGL을 끄려면 ReciPro를 시작할 때 **Ctrl**을 누르고 있습니다.
- 계속 끄려면 **옵션 ▸ 모든 OpenGL 렌더링 사용 안 함 (재시작 필요)** 에 체크하고 ReciPro를 다시 시작합니다.

OpenGL이 꺼져 있는 동안에는 **구조 뷰어**와 **회전 기하학** 버튼을 사용할 수 없으며, 메인 창의 3D 축과 다른 창의 3D 표시도 나타나지 않습니다.

### 증상: 내장 GPU 또는 오래된 GPU(Intel/AMD)가 렌더링되지 않음

**해결 방법**: ReciPro와 GPU 드라이버를 최신 버전으로 업데이트하세요. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### 증상: 렌더링 품질이 낮음

**해결 방법**: GPU 드라이버를 업데이트하세요. 최소 요구 사항은 OpenGL 1.3이며, OpenGL 4.3을 지원하는 외장(독립형) GPU를 권장합니다([시스템 요구 사항](index.md) 참조).

---

## .NET Runtime

### 증상: 애플리케이션이 시작되지 않음

**원인**: 필요한 **.NET Desktop Runtime 11.0**이 설치되어 있지 않습니다(MSI로 ReciPro를 설치한 경우). (Issues [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**해결 방법**: <https://dotnet.microsoft.com/download/dotnet/11.0>에서 다운로드하여 설치하세요(**Desktop Runtime**을 선택, 대부분의 PC는 x64).

---

## 설치

### 증상: 관리자 권한 없이 설치 또는 제거

**참고**: 관리자 권한은 필요하지 않습니다. 바로 가기와 사용자별 파일은 본인의 사용자 폴더(예: `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\`와 바탕 화면)에 배치됩니다. (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## 표시 및 레이아웃

### 증상: 버튼이나 패널이 잘리거나 가려짐, 또는 레이아웃이 깨져 보임

**해결 방법**: 최신 버전으로 업데이트하세요. (Issues [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

그래도 레이아웃이 깨지는 창이 있으면 다음 방법으로 가려진 컨트롤이 나타날 수 있습니다. 창 이름과 표시 배율을 적어 [Issues](https://github.com/seto77/ReciPro/issues)에 보고해 주세요.

- Windows **표시 배율을 100%**로 설정하세요.
- **창 크기를 조정**하세요(예: 세로로 줄이기).

---

## 동역학적 계산

### 증상: 매우 느리거나 메모리 부족

**원인**: 블로흐파가 너무 많거나 이미지가 너무 큽니다.

**해결 방법**:

- STEM의 **행렬 공유**에서는 **각분해능**을 **자동**으로 설정하고, 맵이 필요 없으면 **EDX 맵 계산**을 해제하세요. 수렴 반각, 검출기의 외각, 시료 두께가 필요 이상으로 크지 않은지도 확인하세요.
- STEM의 **입사 방향별** 또는 HRTEM에서는 **회절파** 수를 줄이세요(적은 수부터 늘려 가며 영상이나 강도가 더 이상 변하지 않는 값을 쓰세요. STEM에서는 1000개 넘게 필요할 수 있습니다).
- STEM 시뮬레이션에서는 **크기 (W×H)**에서 영상의 픽셀 수를 줄이세요.
- 메모리를 많이 사용하는 다른 애플리케이션을 닫으세요

### 증상: HAADF-STEM 이미지가 검게 나옴

**원인**: 원자 온도 인자(B)가 0으로 설정되어 있습니다.

**해결 방법**: TDS 강도에는 0이 아닌 온도 인자가 필요합니다. 알려진 값(예: 문헌값)을 입력하세요. 값을 모르는 경우 시험 계산에는 B ≈ 0.5 Å²를 사용할 수 있습니다.

---

## 회절 시뮬레이터 {#diffraction-simulator}

### 증상: 회절 패턴이 비어 있음 / 아무것도 그려지지 않음

**원인**: 대개 보기가 너무 많이 확대되었거나, 입사파 에너지가 범위를 벗어났습니다. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**해결 방법**:

- 메인 그리기 영역을 **오른쪽 클릭**하거나 마우스 휠을 몸 쪽으로 돌려 축소하세요([21. 키보드 및 마우스 단축키](21-shortcuts.md) 참조).
- 오른쪽의 **파원** 패널에서 입사파 에너지를 확인하세요: X선 ≈ 1–100 keV, 전자 ≈ 10–1000 keV가 적절합니다.

---

## 파일 입출력

### 증상: CIF 파일이 로드되지 않음

**해결 방법**:

- CIF 파일 형식이 올바른지 확인하세요(일부 비표준 CIF 확장은 지원되지 않을 수 있습니다)
- 파일을 **결정 정보** 영역에 끌어서 놓아 보세요

### 증상: dm3/dm4 파일이 로드되지 않거나 "unable to cast … 'System.Single' to 'System.Double'"

**해결 방법**: 최신 버전으로 업데이트하세요. 파일이 여전히 로드되지 않으면 지원을 추가할 수 있도록 [파일을 보내](https://github.com/seto77/ReciPro/issues)주세요. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### 증상: dm3/dm4 파일의 축척이 잘못 표시됨

**해결 방법**: ReciPro는 내장된 메타데이터에서 보정 값을 읽습니다. Digital Micrograph에서 값을 확인하고, 잘못된 경우 광학계 패널에서 픽셀 크기와, 필요하면 카메라 길이를 수동으로 설정하세요.

---

## 자주 묻는 질문

### Mac(또는 Linux) 버전이 있나요? {#mac-linux}

공식 Mac 또는 Linux 버전은 없습니다. ReciPro는 현재 Windows에서만 실행되는 **.NET Desktop Runtime**에 의존합니다. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

비공식 경로로, **win-x64 portable ZIP**([릴리스 페이지](https://github.com/seto77/ReciPro/releases/latest))이 **Sikarugir** Wine 래퍼와 **Mesa3D** OpenGL 드라이버를 조합하여 macOS(Apple Silicon)에서 실행된다고 보고되어 있습니다 — Windows 라이선스나 가상 머신이 필요하지 않습니다. 한 사용자가 게시한 설정 안내서는 <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>에서 볼 수 있습니다. 이 구성은 공식적으로 지원되거나 완전히 검증된 것이 아닙니다.

**깨진 기호(Å, 위 첨자, 화살표) 수정:** ReciPro가 일반적으로 사용하는 Windows 글꼴이 Wine 환경에 없습니다. 다음 글꼴을 설치하면 ReciPro가 자동으로 사용합니다.

1. **DejaVu Sans** / **DejaVu Serif**와, 일본어 UI의 경우 **Noto Sans CJK JP**(또는 **Noto Sans JP**)를 다운로드하세요.
2. `.ttf`/`.otf` 파일을 Wine prefix의 글꼴 폴더(Sikarugir 래퍼 내부의 `…/drive_c/windows/Fonts/`)에 복사한 다음 ReciPro를 다시 실행하세요. (`winetricks`로도 그중 일부를 설치할 수 있습니다.)

**제한 사항과 전망:**

- **win-arm64** ZIP은 Apple Silicon에서도 Mac에서는 실행되지 **않습니다**: 오늘날의 macOS Wine 빌드는 x86_64 Windows 바이너리를 Rosetta 2를 통해 실행합니다.
- Apple은 Rosetta 2를 단계적으로 폐지하고 있습니다. macOS 27(2026년 가을)이 완전한 Rosetta 2 지원을 제공하는 마지막 버전으로 발표되었으므로, 이 경로는 macOS 28(2027년 가을)부터 작동을 멈출 것으로 예상됩니다.

### ReciPro가 Windows on ARM(ARM64)에서 실행되나요? {#windows-on-arm}

예 — 두 가지 경로가 있습니다:

- **네이티브 ARM64 패키지(실험적, 권장)**: portable 패키지 `ReciPro-v.X_arm64.zip`이 [릴리스 페이지](https://github.com/seto77/ReciPro/releases/latest)에 게시됩니다. 사용자가 쓸 수 있는 폴더에 압축을 풀고 `ReciPro.exe`를 실행하세요(.NET Runtime 포함). Windows가 다운로드한 ZIP을 차단하면, 압축을 풀기 *전에* 마우스 오른쪽 버튼으로 클릭 → **속성** → **차단 해제** 체크 → **확인**을 하세요(또는 PowerShell에서 `Unblock-File .\ReciPro-*arm64.zip`를 실행하세요). 자세한 내용은 동봉된 `README-PORTABLE.txt`에 있습니다.
- **에뮬레이션으로 x64 패키지 실행**: 일반 MSI 설치 버전(x64 .NET Desktop Runtime 필요)과 win-x64 portable ZIP(런타임 포함)도 실행할 수 있습니다. 계산량이 많으면 네이티브 빌드보다 느립니다. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

네이티브 ARM64 패키지에 대한 참고 사항:

- 대표적인 검증 사례에서 동역학적 계산은 부동 소수점 허용 오차 범위 내에서 x64 빌드와 일치했습니다.
- Windows on ARM은 Direct3D 12 변환 계층을 통해서만 OpenGL을 제공하므로, 3D 보기는 네이티브 OpenGL 드라이버가 있는 PC에 비해 눈에 띄게 느립니다. 구조 뷰어의 **투명도 모드**는 기본값인 **Approximate (Z depth sorting, OpenGL 4.1+)**로 두세요. **High quality (per-pixel linked list, OpenGL 4.3+)**는 특히 느립니다.
- 3D 보기가 시작되지 않으면 Microsoft Store에서 "OpenCL, OpenGL, and Vulkan Compatibility Pack"을 설치하세요.

---

## 버그 보고

문제는 ReciPro 버전 번호, 재현 단계, 오류 메시지나 스크린샷과 함께 <https://github.com/seto77/ReciPro/issues>에 보고해 주세요.
