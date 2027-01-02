# 매크로 예제

매크로 API는 `ReciPro.ClassName.Member` 형식으로 호출합니다. 편집기에 대해서는 [20. 매크로](index.md)를 참조하세요.

---

## 초보자 예제

### A. 기본 루프

**Step by step**으로 한 줄씩 실행하면서 디버그 패널에서 `i`와 `sq`의 변화를 확인하세요 (매크로 편집기에는 `print()` 출력이 표시되지 않습니다).

```python
# Loop 10 times and compute the squares.
for i in range(10):
    sq = i * i
```

### B. math 모듈 사용하기

`math` 모듈은 `import` 없이 사용할 수 있습니다.

```python
r = 5.0
area = math.pi * r * r
circumference = 2 * math.pi * r
# Run in Step mode to see 'area' and 'circumference' in the debug panel.
```

### C. 현재 결정 회전하기

```python
# Rotate the current crystal by 30 degrees around its a-axis [100].
ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 30)
```

### D. 정대축에 정렬하기

```python
# Align so that the [001] zone axis is normal to the screen.
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
```

### E. 처음 몇 개 결정을 순회하기

이 예제를 실행하려면 결정 목록에 항목이 5개 이상 있어야 합니다.

```python
# Collect the names of the first 5 crystals in the list.
names = []
for i in range(5):
    ReciPro.CrystalList.SelectedIndex = i
    names.append(ReciPro.Crystal.Name)
# Run in Step mode to see 'names' grow line by line.
```

### F. 회절 패턴 열기

```python
# Open the diffraction simulator and display the [001] pattern
# of the first crystal in the list with 200 keV electrons.
ReciPro.CrystalList.SelectedIndex = 0
ReciPro.DifSim.Open()
ReciPro.DifSim.Source_Electron()
ReciPro.DifSim.Energy = 200
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
```

---

## 일괄 처리 예제

### 1. 모든 결정의 회절 패턴 저장하기

```python
folder = ReciPro.File.GetDirectoryPath()

ReciPro.DifSim.Open()
ReciPro.DifSim.Source_Electron()
ReciPro.DifSim.Energy = 200  # 200 keV
ReciPro.DifSim.Calc_Kinematical()

for i in range(ReciPro.CrystalList.Count):  # 목록의 모든 결정
    ReciPro.CrystalList.SelectedIndex = i
    name = ReciPro.Crystal.Name
    ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
    ReciPro.DifSim.SaveAsPng(folder + name + "_001.png")
    ReciPro.Dir.ProjectAlongAxis(1, 1, 0)
    ReciPro.DifSim.SaveAsPng(folder + name + "_110.png")
```

### 2. 회전하며 스냅샷 캡처하기

```python
folder = ReciPro.File.GetDirectoryPath()
ReciPro.DifSim.Open()
ReciPro.DifSim.Source_Electron()
ReciPro.DifSim.Energy = 200

ReciPro.Dir.ProjectAlongAxis(0, 0, 1)

for i in range(90):
    ReciPro.DifSim.SaveAsPng(folder + "rot_%03d.png" % i)
    ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 1)
```

### 3. 오일러 각 설정하기

```python
# Euler angles in degrees
ReciPro.Dir.EulerInDeg(45, 30, 60)

# Same thing in radians (math is pre-imported)
ReciPro.Dir.Euler(math.pi/4, math.pi/6, math.pi/3)
```

### 4. 면과 축을 따라 투영하기

```python
ReciPro.Dir.ProjectAlongPlane(1, 1, 1)  # (111) normal → screen
ReciPro.Dir.ProjectAlongAxis(1, 1, 0)   # [110] → screen
```

### 5. CIF 파일 일괄 가져오기

```python
files = ReciPro.File.GetFileNames()
for f in files:
    ReciPro.File.ReadCrystal(f)
    ReciPro.CrystalList.Add()
```

### 6. 반사 정보 내보내기

```python
ReciPro.DifSim.Open()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
info = ReciPro.DifSim.SpotInfo()
ReciPro.File.SaveText(info, "spot_info.csv")
```

---

## 팁

- **일괄 처리 가속**: `ReciPro.DifSim.SkipRendering = True`는 **동역학** 모드에서만 화면에 반사점 그리기를 건너뜁니다. 계산은 그대로 실행되므로 `SpotInfo()` 일괄 처리에 적합합니다 (저장한 이미지에는 반사점이 나타납니다). 이후에 `False`로 되돌리세요.
- **렌더링 대기**: GUI가 따라잡아야 할 때는 `ReciPro.Sleep(ms)`를 호출하세요.

---

## 참고

- [20. 매크로](index.md)
- [20.1. 내장 함수](1-built-in-functions.md)
