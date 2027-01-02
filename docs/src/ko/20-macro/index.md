---
title: 매크로
---

# 매크로

ReciPro에는 스크립트를 통해 결정 연산, 회절 시뮬레이션, 이미지 시뮬레이션을 자동화할 수 있는 **IronPython** 기반 매크로 시스템이 포함되어 있습니다.

![매크로 편집기](../../assets/cap-ko-auto/FormMacro.png)

위 스크린샷에서는 **예제 표시**가 켜져 있어 내장 샘플 매크로가 표시됩니다.

---

## 키보드 및 마우스 단축키

| 단축키 | 동작 |
|----------|--------|
| <kbd>F1</kbd> | 온라인 매뉴얼의 이 페이지를 엽니다 |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | 이름 입력란의 내용이 선택한 매크로 이름과 일치하면 편집기 내용을 해당 항목에 저장합니다 |
| <kbd>F10</kbd> | 한 단계 진행합니다 (단계별 실행 중) |
| 함수 도움말 목록의 한 행을 더블 클릭 | 해당 함수의 시그니처를 캐럿 위치에 삽입합니다 |
| `.mcr` 파일을 창에 끌어다 놓기 | 편집기로 불러오고 매크로 목록에 추가합니다 (파일 이름이 매크로 이름이 됩니다) |

→ 모든 창을 한눈에 보려면 **[21. 키보드 및 마우스 단축키](../21-shortcuts.md)**를 참조하세요.

---

## 개요

- **언어**: Python 3 (IronPython 3.4)
- **저장**: Windows 레지스트리 (세션 간에 유지됨)
- **접근**: 메인 창 메뉴의 **매크로 > 에디터**로 매크로 편집기를 엽니다. 목록의 모든 매크로는 **매크로** 메뉴의 항목이기도 하며, 선택하면 해당 매크로가 바로 실행됩니다

---

## 편집기 창

| 영역 | 용도 |
|------|---------|
| **매크로 목록** (왼쪽) | 저장된 매크로. `Add`는 새 매크로를 추가하고, `Replace`는 선택된 매크로를 덮어쓰며, `Delete`는 제거합니다. ↑, ↓ 버튼으로 순서를 변경합니다. |
| **이름 필드** (위쪽) | 편집 중인 매크로의 식별자. |
| **File 메뉴** | **Load file**은 `.mcr` 파일(UTF-8)을 읽어 목록에 추가하고, **Save file**은 편집기 텍스트를 `.mcr` 파일로 저장합니다. |
| **코드 영역** (오른쪽) | 줄 번호 여백, 자동 들여쓰기, 구문 도움말 팝업을 갖춘 Python 코드 편집기. |
| **내장 함수 표** (아래쪽) | ReciPro의 내장 함수/속성으로, 각각에 대한 Help 설명이 있습니다. |
| **상태 표시줄** (맨 아래) | 현재 캐럿 위치를 `Line N, Col M`으로 표시합니다. |
| **디버그 패널** (Step 실행 중에 표시됨) | 현재 줄의 지역 변수를 나열합니다. |

저장되지 않은 편집이 있는 동안 제목 표시줄에는 **`Macro*`**(별표 포함)가 표시됩니다.

### 샘플 매크로

**예제 표시**(왼쪽 위)를 켜면 매크로 목록이 일시적으로 내장 샘플 매크로(루프와 조건문, 회전과 방위, 결정 목록 순회, 회절/이미지 시뮬레이션, 기울기/에너지 시리즈 등)로 대체됩니다. 끄면 자신의 매크로가 복원됩니다. 샘플은 읽기 전용이지만 복사할 수 있습니다.

---

## 편집 기능

- **자동 들여쓰기**: <kbd>ENTER</kbd>를 누르면 다음 줄이 현재 줄의 들여쓰기로 시작합니다. `:`로 끝나는 줄(`def`/`if`/`for`/등) 다음에는 한 수준(공백 4칸)이 더해집니다.
- **스마트 백스페이스**: 선행 공백 내부에서 <kbd>BACKSPACE</kbd>는 전체 들여쓰기 수준(공백 4칸)을 제거합니다.
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: 캐럿 위치 또는 선택된 모든 줄에서 한 들여쓰기 수준을 삽입 / 제거합니다.
- **자동 완성**: 입력하는 동안 일치하는 함수 이름과 언어 키워드를 팝업이 나열하고, 강조된 항목의 설명을 툴팁으로 표시합니다. 화살표 키로 탐색하고, <kbd>ENTER</kbd> 또는 <kbd>TAB</kbd>으로 확정하며, <kbd>ESC</kbd>로 취소합니다.

---

## 매크로 실행

- **Run macro**: 코드를 끝까지 실행합니다. 도중에 중단할 수 없습니다.
- **Step by step**: 각 줄 앞에서 일시 정지하고 디버그 패널에 지역 변수를 표시합니다. 진행하려면 <kbd>F10</kbd> 또는 **Next step (F10)** 버튼을, 중단하려면 **Stop**을 사용하세요.

---

## Python 언어 지원

매크로는 **IronPython 3.4**에서 실행되므로 모든 Python 기능을 사용할 수 있는 것은 아닙니다.

### 사전 임포트됨

- **`math`**: `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)` 등을 `import` 없이 사용합니다.

### 사용 가능

- 제어 흐름: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- 리터럴: `True`, `False`, `None`
- 내장 함수: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- `math` 이외의 표준 라이브러리 모듈의 사용 가능 여부는 실행 환경에 따라 다릅니다.

### 출력과 파일

- **`print()`** : 매크로 편집기에는 출력이 표시되지 않습니다. 값은 **Step by step**으로 실행하면서 디버그 패널에서 확인하세요. 명령줄 옵션 `/o`, [명명된 파이프](3-external-control.md) 또는 [AI 어시스턴트](4-ai-mcp.md#own-macros)를 통해 실행하면 출력을 받을 수 있습니다.
- **파일 입출력** (`open`, `with open`) : 대신 `ReciPro.File.*` 함수를 사용하세요.

### 사용 불가

- **`input()`** : 표준 입력이 없습니다.
- **C 확장 패키지**: `numpy`, `scipy`, `pandas`, `matplotlib` — IronPython과 호환되지 않습니다.

---

## API 접근

매크로 API의 내장 클래스는 **`ReciPro`**의 필드입니다:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # 현재 결정: 읽기·생성·편집
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): 스폿 검출과 방위 동정
ReciPro.StructureViewer.*  # 이미지 및 3D 모델 내보내기 (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: 측정한 패턴에서 방위 구하기, 패턴 계산
ReciPro.ApiVersion     # 매크로 API 버전 (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

자동 완성 팝업은 전체 `ReciPro.Class.Member` 형태를 삽입하므로, 접두사를 손으로 입력할 일은 거의 없습니다.

전체 API 참조는 [20.1. 내장 함수](1-built-in-functions.md)를 참조하세요.

---

## 오류 메시지

매크로가 실패하면 대화 상자에 Python 트레이스백이 표시됩니다:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

편집기는 트레이스백에 보고된 줄(가장 안쪽 프레임)을 자동으로 선택합니다. 구문 오류는 실행이 시작되기 전에 줄 번호와 함께 보고됩니다.

---

## 함께 보기

- [20.1. 내장 함수](1-built-in-functions.md)
- [20.2. 예제](2-examples.md)
- [20.3. 외부 제어 (명령줄 및 명명된 파이프)](3-external-control.md)
- [20.4. AI 어시스턴트로 ReciPro 사용하기 (MCP)](4-ai-mcp.md)
