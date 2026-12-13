---
title: AI 어시스턴트에서 계산 (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# AI 어시스턴트에서 계산 (MCP) — 미리 보기

`ReciPro.exe --mcp` 로 실행하면 ReciPro 가 **MCP 서버** 로 동작합니다. MCP (Model Context Protocol) 는 AI 어시스턴트가 외부 도구를 호출하기 위한 공개 표준입니다. 한 번 등록해 두면 **Claude Code**, **Claude Desktop**, **Codex** 등의 어시스턴트가 ReciPro 의 계산을 대신 실행하고 결과를 채팅에 보여 줍니다.

- ReciPro 창을 열어 둘 필요는 없습니다. 어시스턴트가 창이 없는 ReciPro 프로세스를 직접 시작하고, 세션이 끝나면 닫습니다.
- 현재는 **미리 보기** 입니다. 결정 구조와 그 기하, 스폿 패턴의 지수 붙이기, 이중 경사 홀더의 각도, 분말 회절, 그리고 **SAED·CBED·HAADF-STEM·HRTEM** 계산 (Bloch 파 방법) 을 할 수 있습니다. 결정은 내장된 **AMCSD** (약 22,000 건) 와 **사용자 자신의 CIF 파일** 에서 고를 수 있습니다. 도구 목록은 아래 표에 있습니다.

---

## 사용 예

어시스턴트에게 평소의 말로 부탁합니다. 예를 들면:

> 석영의 [0001] 입사, 200 kV 의 동역학적 SAED 패턴과 두께 10〜200 nm 에서 강도가 어떻게 변하는지 보여 줘.

어시스턴트는 결정을 찾고, 계산을 시작하고, 끝나기를 기다린 뒤 그림 2 장과 요약을 보여 줍니다. 계산 자체는 1 초 정도 걸립니다.

![석영의 [0001] 입사 SAED 패턴](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![두께에 따른 강도](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- 모든 두께에서 강도가 일치하는 반사 (대칭적으로 등가인 반사) 는 하나의 곡선으로 그리고, 몇 개가 겹쳐 있는지 범례에 표시합니다 (예: ×6).
- 강도는 진폭 1 의 입사파에 대한 출사면에서의 |ψg|² 입니다. 두께별로 정규화하지 않습니다.
- 어시스턴트는 **주석 (notes)** 도 전달합니다. 사용한 레코드와 조건, 채워 넣은 기본값입니다. 예를 들어 석영은 좌수정을 요청하지 않는 한 우수정을 사용합니다.

---

## 어시스턴트에 ReciPro 등록

### 창에서 등록하기

도우미를 종료하고 ReciPro에서 **옵션 → AI 연동 설정 (MCP)…** 메뉴를 열거나 `ReciPro.exe --mcp-setup`을 실행합니다. **등록** 버튼을 누르고 경로를 확인한 다음 **적용** 버튼을 누릅니다. 도우미를 다시 시작합니다. ReciPro를 이동한 경우 **업데이트** 버튼을, 추가 설정이 없는 등록을 해제하려면 **해제** 버튼을 누릅니다.

### 수동 등록

`ReciPro.exe` 의 경로를 인수 `--mcp` 와 함께 한 번만 등록합니다. 설치 프로그램 (MSI) 으로 설치한 경우 경로는 다음과 같습니다.

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

포터블 ZIP 의 경우 압축을 푼 폴더를 사용합니다.

### Claude Code

PowerShell 에서:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

PowerShell 에서:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

**Settings → Developer → Edit Config** 를 열고 `claude_desktop_config.json` 의 `mcpServers` 에 ReciPro 를 추가합니다 (`<you>` 는 사용자 이름으로 바꿉니다. JSON 에서는 `\` 를 두 번 씁니다). 그런 다음 Claude Desktop 을 다시 시작합니다.

```json
{
  "mcpServers": {
    "recipro": {
      "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
      "args": ["--mcp"]
    }
  }
}
```

다른 MCP 클라이언트도 마찬가지입니다. 명령은 `ReciPro.exe`, 인수는 `--mcp` 하나뿐입니다 (stdio 전송).

---

## 어시스턴트가 호출할 수 있는 도구

| 도구 | 하는 일 |
|------|---------|
| `resolve_crystal` | 결정을 찾아 `crystal_id` 를 반환합니다. 표준 결정은 이름 (영어 또는 일본어. 예: "quartz", "石英") 으로, 내장된 AMCSD 전체 (약 22,000 건) 는 영어 광물명 ("corundum"), 화학식 ("Mg2SiO4"), 레코드 번호 ("amcsd:0000501") 로 찾을 수 있습니다. |
| `import_input` | 컴퓨터에 있는 CIF 파일에서 결정 구조를 읽고 (전체 경로로 지정) 다른 도구에 넘길 `crystal_id` 를 반환합니다. 그 결정에 대해 무엇을 반환할지는 아래의 비공개 설정으로 정해집니다. |
| `list_imported_crystals` | 자신의 파일에서 읽은 결정(이전 세션에서 읽은 것 포함)을 `crystal_id`와 함께 나열합니다(무엇을 보여 줄지는 아래의 개인정보 설정을 따릅니다). |
| `forget_imported_crystal` | ReciPro가 이후 세션을 위해 보관하는 그런 결정의 사본을 삭제합니다. 이미 계산된 결과는 유지됩니다. |
| `crystal_structure` | 단위포, 공간군, 원자 자리(좌표, 점유율, Wyckoff 기호, 자리 대칭, 변위 매개변수)를 돌려주고 구조를 CIF 파일로 저장합니다. |
| `crystal_geometry` | 면 (hkl)과 방향 [uvw]에 대해 면간 거리, Bragg 각, 금지 반사, 등가인 면과 방향, 구조 인자 (전자와 X선), 서로 이루는 각, 정대축을 반환합니다. 육방 축 (a = b, γ = 120°)으로 나타낸 결정은 4지수도 쓸 수 있습니다. 바로 답합니다. |
| `index_spot_pattern` | 측정한 스폿 패턴의 지수화와 후보 상의 순위. 두 스폿의 면간 거리와 사잇각으로부터 결정마다 정대축과 스폿 지수의 후보를 점수와 함께 반환하고, 결정을 기하학적 일치도 순으로 정렬합니다. 바로 답합니다. |
| `holder_tilt` | 이축 경사 홀더의 경사 안내. 현재 패턴에서 지수를 아는 두 스폿과 화면에서의 방향 (또는 `simulate_saed`의 회전 행렬)과 현재 경사로부터, 목표 정대축(및 그 등가축)을 빔에 맞추는 Tilt X, Tilt Y를 도착을 확인하는 표지 반사 (최대 2개, 화면에 보여야 할 방향 포함)와 함께 반환합니다. 목표를 주지 않으면 도달 가능한 저지수 정대축을 가까운 순으로 반환합니다. 홀더 설정은 TEM 홀더 시뮬레이션 창에 맞춥니다. 바로 답합니다. |
| `powder_pattern` | X선 (CuKa1 같은 특성선, 에너지 또는 파장), 중성자, 전자의 분말 (다결정) 회절 피크. 2θ 또는 d 범위에서 면간격, 2θ, 상대 강도, 다중도와 각 피크를 이루는 반사를 반환합니다. 강도는 운동학적이며 X선은 로렌츠-편광 인자와 이상 분산을 포함합니다. 사용자 파일에서 온 결정은 모두를 허용하는 설정이 아니면 위치, 지수, 다중도만 반환합니다. 바로 답합니다. |
| `simulate_saed` | 동역학적 SAED 계산을 시작합니다. 정대축 (3 지수 또는 4 지수. 예: [0001]), 가속 전압 (기본 200 kV), 빔 수 (기본 240), 두께 하나 또는 계열 (시작, 끝, 간격. 최대 1001 점) 을 지정합니다. `model`을 `kinematical`로 하면 대신 0차 라우에 대 반사의 구조 인자 제곱을 줍니다(두께와 무관). |
| `simulate_cbed` | 동역학적 CBED 계산을 시작합니다 (블로흐파 방법, 입사 방향마다 풉니다). 정대축, 가속 전압, 수렴 반각 (기본 6 mrad), 디스크 화소의 각도 간격 (기본 0.1 mrad), 빔 수 (기본 64), 두께 하나 또는 계열 (최대 41 점) 을 지정합니다. 회절 도형, 두께마다의 000 디스크, 모든 디스크의 수치를 돌려줍니다. |
| `simulate_haadf` | HAADF-STEM 상 계산을 시작합니다 (블로흐파 방법, 탄성 + 열 산만 산란). 기본값은 이름 붙은 프리셋 하나 (haadf-261211) 로, 수렴 25 mrad, 검출기 80–250 mrad, 이상적인 보정 프로브, 빔 80 개, 두께 20 nm, 시야 2 nm (화소 0.01 nm) 입니다. 강도는 검출기에 닿는 입사 전자의 비율입니다. 변위 매개변수가 없는 레코드는 거절합니다. |
| `simulate_hrtem` | HRTEM 상 계산을 시작합니다 (블로흐파법의 출사파에 대물렌즈의 구면 수차, 디포커스, 대물 조리개, 부분 가간섭성을 적용. HRTEM 창과 같은 계산). 기본값은 이름 붙은 프리셋 하나 (hrtem-261211, 창의 광학 기본값을 바탕으로 함)로, Cs 1 mm, Cc 1.4 mm, 에너지 퍼짐 0.8 eV, 대물 조리개 12 mrad, Scherzer 디포커스, 80개 빔, 20 nm, 시야 2 nm (픽셀 0.01 nm)입니다. 두께와 디포커스는 각각 하나의 값 또는 계열이므로, 두께 × 디포커스 맵 (최대 64장)을 한 번에 구합니다. Scherzer 디포커스, 점 분해능, 정보 한계도 반환합니다. 강도는 입사 빔을 1로 한 값입니다. |
| `job_status` | 계산의 진행 상황을 반환합니다. |
| `job_list` | 이 컴퓨터에 남아 있는 계산을 이전 세션의 것까지 포함하여 최신순으로 나열합니다. 대기 중이거나 실행 중인 계산만 볼 수도 있습니다. 다음 페이지를 보려면 `offset`에 지금까지 표시된 계산 수를 입력합니다. |
| `job_cancel` | 계산을 취소합니다. |
| `job_result` | 끝난 계산의 그림, 요약, 표를 반환합니다. |
| `show_result` | 끝난 계산(SAED, CBED, HAADF, HRTEM)을 그 결정·방위·조건 그대로 ReciPro의 창에서 엽니다. 창에서 보고 그대로 이어서 작업할 수 있습니다. HRTEM은 바로 계산합니다. HAADF는 Simulate를 누를 때까지 기다립니다. CBED는 결정과 방위만 넘깁니다. 계산이 정하지 않는 설정은 마지막으로 쓴 값을 유지합니다. 창이 값을 정확히 받을 수 없으면 창이 알려 줍니다. |

`job_id`를 기록해 두세요. 정상적으로 연결을 종료해도 대기 중이거나 실행 중인 계산은 별도 프로세스에서 계속됩니다. 같은 결과 폴더에 다시 연결한 후 이 ID로 `job_status`, `job_cancel`, `job_result`를 호출하세요. 매번 현재 `return_policy`가 적용됩니다. 클라이언트가 계산 프로세스까지 강제 종료하거나 컴퓨터를 다시 시작하면 계산을 다시 실행하세요. ID를 잊었다면 AI에게 계산 목록(`job_list`)을 요청하세요. SAED와 HRTEM은 한 대기열에서, CBED와 HAADF는 다른 대기열에서 각각 한 번에 하나씩 실행되므로, 긴 HAADF 계산 때문에 SAED 계산이 기다리지 않습니다. 대기 중인 계산에는 어떤 계산을 기다리는지 표시되며, 필요 없으면 그 계산을 취소할 수 있습니다.

**사용할 수 있는 결정**: 표준 결정 (석영. 기본은 우수정, 요청하면 좌수정. 실리콘) 과 내장된 AMCSD 의 모든 레코드. 한 상에 레코드가 많으면 ReciPro 가 1 건을 추천하고 (실온·상압, 또는 지정한 온도·압력에 가까운, 변위 파라미터가 있는 측정 구조) 다른 레코드도 나열합니다. SiO2 처럼 여러 상이 있는 화학식에서는 상마다 후보 1 건을 반환하므로 그중에서 고릅니다. 답에는 레코드 (AMCSD 번호), 문헌, 조건이 붙습니다. 변위 파라미터 (Debye–Waller 인자) 가 없는 레코드는 B = 0 으로 계산한다는 것을 알려 줍니다. 사용자 자신의 결정은 CIF 파일에서 `import_input` 으로 읽을 수 있습니다 (아래 참조).

잘못된 입력을 추측으로 보완하지 않습니다. 잘못된 정대축, 정대에 속하지 않는 "위쪽 면", 간격으로 나누어떨어지지 않는 두께 범위 등은 어느 항목이 잘못되었는지와 수정 방법을 덧붙인 오류로 반환되며, 어시스턴트가 고쳐서 다시 요청할 수 있습니다.

---

## 사용자 결정 (CIF) 과 비공개 설정

CIF 파일의 전체 경로를 어시스턴트에 알려 줍니다. 예:

> C:\Users\me\Desktop\sample.cif 를 읽고 [110] 방향의 SAED 패턴을 보여 줘.

`import_input` 이 파일을 읽고 모든 계산에 쓸 수 있는 `crystal_id` 를 반환합니다. 네트워크 경로는 읽지 않습니다. 데이터 블록이 여러 개인 파일에서는 셀과 원자 자리를 가진 블록을 쓰거나, 어느 블록인지 지정합니다. 원자 유형의 전하 (Fe3+ 등)는 쓰지 않고, 모든 원자를 중성으로 계산합니다.

ReciPro는 읽은 데이터 블록의 사본을 `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`에 보관하므로, `crystal_id`는 이후 세션에서도, 파일을 옮긴 뒤에도 쓸 수 있습니다. 목록(`list_imported_crystals`)이나 결정 하나를 잊는 것(`forget_imported_crystal`)은 어시스턴트에게 요청하십시오. 폴더를 지우면 모두 잊습니다.

사용자 자신의 파일로 계산한 결과는 **비공개** 입니다. ReciPro 는 결과를 컴퓨터에 저장하고, 어시스턴트에는 설정이 허용하는 만큼만 반환합니다. 설정은 `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` 의 `return_policy` 입니다 (파일이 없으면 만듭니다). 어시스턴트는 이를 바꿀 수 없습니다.

| `return_policy` | 사용자 결정에 대해 어시스턴트가 받는 것 |
|------|--------------|
| `by_origin` (기본값) | 화학식, 공간군, 격자 상수와 계산의 조건 및 크기. 원자 좌표, 그림, 표, 강도는 반환하지 않습니다. 격자와 공간군만으로 정해지는 기하 (구조 인자를 뺀 `crystal_geometry`, `index_spot_pattern`, `holder_tilt`, 강도를 뺀 `powder_pattern`)도 반환합니다. |
| `strict` | `crystal_id`, 원자 자리의 수, 변위 파라미터의 유무, 주석의 코드뿐. |
| `all` | 공개 결정과 같이 전부. |

```json
{ "return_policy": "strict" }
```

어느 설정에서도 각 계산의 파일은 아래의 저장 위치에 남으므로 직접 열 수 있습니다.

자신의 파일로 한 계산이 실패하면 어시스턴트는 오류 코드만 받습니다 (설정이 `all`일 때 제외). 전체 메시지는 작업 폴더의 `error.json`에 있습니다. `settings.json`을 읽을 수 없거나 모르는 값이면 `strict`가 적용됩니다.

---

## 결과의 저장 위치

모든 계산은 컴퓨터의 다음 폴더에 저장됩니다.

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| 파일 | 내용 |
|------|------|
| `pattern.png` | 두께 계열의 마지막 두께에서의 회절 패턴 |
| `thickness_curves.png` | 두께에 따른 강도 |
| `reflections.csv` | 모든 반사, 모든 두께의 표: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, 두께, 강도 |
| `bright_field.png` | CBED: 두께마다의 000 (명시야) 디스크 |
| `disks.csv`, `disks.npy` | CBED: 모든 디스크·모든 두께의 디스크 평균 강도 표와, 디스크의 모든 화소 (NumPy 배열) |
| `haadf.png`, `components.png` | HAADF: 두께마다의 상과, 전체·탄성·TDS 성분 |
| `haadf.npy`, `thickness.csv` | HAADF: 상의 수치 (NumPy 배열) 와, 두께마다의 평균·최소·최대 |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: 상 (두께와 디포커스를 모두 바꾸면 행이 두께, 열이 디포커스), 상의 수치 (NumPy 배열 [두께, 디포커스, 행, 열]), 각 상의 평균·최소·최대·콘트라스트 |
| `show_*.cif`, `show_*.mcr` | `show_result`가 쓰는 것: 결정과 ReciPro의 창을 설정하는 매크로 |
| `manifest.json` | 계산 기록: ReciPro 버전, 네이티브 라이브러리, 요청한 조건과 실제로 사용한 조건, 양의 정의, 파일의 해시 |

---

## 주의

- **AI 에 전달되는 것**: ReciPro 가 반환한 그림, 요약, 표는 어시스턴트의 모델 (보통 클라우드에서 동작) 에 전달됩니다. 사용자 자신의 파일로 계산한 결과는 비공개 설정 (위 참조) 에 따라 반환되는 내용이 정해집니다.
- **업데이트**: 어시스턴트는 등록한 경로의 `ReciPro.exe` 를 매번 시작하므로, ReciPro 를 업데이트하면 다음 세션부터 새 버전이 사용됩니다. 파일이 사용 중일 수 있으므로 업데이트 전에 어시스턴트의 세션을 닫아 주세요. 포터블 폴더를 옮겼다면 새 경로를 다시 등록합니다.
- 계산은 하나씩, 보통보다 낮은 프로세스 우선순위로 실행되므로 PC 조작이 무거워지기 어렵습니다.
- 등록을 확인하려면 어시스턴트에게 `recipro` 의 도구 목록을 물어보세요. ReciPro 가 시작되지 않으면 먼저 경로를 확인하세요. ReciPro 의 메시지는 클라이언트의 MCP 로그 (stderr) 에 나타납니다.

---

## 관련 항목

- [20. 매크로](index.md)
- [20.3. 외부 제어 (명령줄 및 명명된 파이프)](3-external-control.md)
- [7.1. SAED 시뮬레이션](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED 시뮬레이션](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM 시뮬레이션](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [부록 A3.1. 동역학적 계산](../appendix/a3-bloch-wave/calculation.md)
