# 巨集範例

巨集 API 以 `ReciPro.ClassName.Member` 的形式呼叫。編輯器請參閱 [20. 巨集](index.md)。

---

## 初學者範例

### A. 基本迴圈

請用 **Step by step** 執行下列程式碼，在除錯面板中觀察 `i` 和 `sq` 的變化（巨集編輯器不會顯示 `print()` 的輸出）。

```python
# Loop 10 times and compute the squares.
for i in range(10):
    sq = i * i
```

### B. 使用 math 模組

`math` 模組無需 `import` 即可使用。

```python
r = 5.0
area = math.pi * r * r
circumference = 2 * math.pi * r
# Run in Step mode to see 'area' and 'circumference' in the debug panel.
```

### C. 旋轉目前的晶體

```python
# Rotate the current crystal by 30 degrees around its a-axis [100].
ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 30)
```

### D. 對齊到晶帶軸

```python
# Align so that the [001] zone axis is normal to the screen.
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
```

### E. 遍歷前幾個晶體

這個範例需要晶體清單中至少有 5 筆資料。

```python
# Collect the names of the first 5 crystals in the list.
names = []
for i in range(5):
    ReciPro.CrystalList.SelectedIndex = i
    names.append(ReciPro.Crystal.Name)
# Run in Step mode to see 'names' grow line by line.
```

### F. 開啟繞射圖樣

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

## 批次處理範例

### 1. 為所有晶體儲存繞射圖樣

```python
folder = ReciPro.File.GetDirectoryPath()

ReciPro.DifSim.Open()
ReciPro.DifSim.Source_Electron()
ReciPro.DifSim.Energy = 200  # 200 keV
ReciPro.DifSim.Calc_Kinematical()

for i in range(ReciPro.CrystalList.Count):  # 清單中的所有晶體
    ReciPro.CrystalList.SelectedIndex = i
    name = ReciPro.Crystal.Name
    ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
    ReciPro.DifSim.SaveAsPng(folder + name + "_001.png")
    ReciPro.Dir.ProjectAlongAxis(1, 1, 0)
    ReciPro.DifSim.SaveAsPng(folder + name + "_110.png")
```

### 2. 旋轉並擷取快照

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

### 3. 設定歐拉角

```python
# Euler angles in degrees
ReciPro.Dir.EulerInDeg(45, 30, 60)

# Same thing in radians (math is pre-imported)
ReciPro.Dir.Euler(math.pi/4, math.pi/6, math.pi/3)
```

### 4. 沿晶面與晶軸投影

```python
ReciPro.Dir.ProjectAlongPlane(1, 1, 1)  # (111) normal → screen
ReciPro.Dir.ProjectAlongAxis(1, 1, 0)   # [110] → screen
```

### 5. 批次匯入 CIF 檔案

```python
files = ReciPro.File.GetFileNames()
for f in files:
    ReciPro.File.ReadCrystal(f)
    ReciPro.CrystalList.Add()
```

### 6. 匯出繞射點資訊

```python
ReciPro.DifSim.Open()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
info = ReciPro.DifSim.SpotInfo()
ReciPro.File.SaveText(info, "spot_info.csv")
```

---

## 提示

- **批次處理加速**：`ReciPro.DifSim.SkipRendering = True` 僅在**動力學**模式下跳過螢幕上繞射點的繪製。計算本身照常執行，因此適合 `SpotInfo()` 的批次處理（儲存的影像仍含繞射點）。之後請將其重設為 `False`。
- **等待算繪**：當需要讓 GUI 跟上時，呼叫 `ReciPro.Sleep(ms)`。

---

## 另請參閱

- [20. 巨集](index.md)
- [20.1. 內建函式](1-built-in-functions.md)
