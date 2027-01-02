# Exemplos de macro

A API de macro é chamada como `ReciPro.ClassName.Member`. Para o editor, consulte [20. Macro](index.md).

---

## Exemplos para iniciantes

### A. Laço básico

Execute este exemplo com **Step by step** e acompanhe os valores de `i` e `sq` no painel de depuração (o editor de macros não exibe a saída de `print()`).

```python
# Loop 10 times and compute the squares.
for i in range(10):
    sq = i * i
```

### B. Usando o módulo math

O módulo `math` está disponível sem `import`.

```python
r = 5.0
area = math.pi * r * r
circumference = 2 * math.pi * r
# Run in Step mode to see 'area' and 'circumference' in the debug panel.
```

### C. Girar o cristal atual

```python
# Rotate the current crystal by 30 degrees around its a-axis [100].
ReciPro.Dir.RotateAroundAxisInDeg(1, 0, 0, 30)
```

### D. Alinhar a um eixo de zona

```python
# Align so that the [001] zone axis is normal to the screen.
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
```

### E. Iterar pelos primeiros cristais

Este exemplo requer pelo menos cinco entradas na lista de cristais.

```python
# Collect the names of the first 5 crystals in the list.
names = []
for i in range(5):
    ReciPro.CrystalList.SelectedIndex = i
    names.append(ReciPro.Crystal.Name)
# Run in Step mode to see 'names' grow line by line.
```

### F. Abrir um padrão de difração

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

## Exemplos em lote

### 1. Salvar padrões de difração de todos os cristais

```python
folder = ReciPro.File.GetDirectoryPath()

ReciPro.DifSim.Open()
ReciPro.DifSim.Source_Electron()
ReciPro.DifSim.Energy = 200  # 200 keV
ReciPro.DifSim.Calc_Kinematical()

for i in range(ReciPro.CrystalList.Count):  # todos os cristais da lista
    ReciPro.CrystalList.SelectedIndex = i
    name = ReciPro.Crystal.Name
    ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
    ReciPro.DifSim.SaveAsPng(folder + name + "_001.png")
    ReciPro.Dir.ProjectAlongAxis(1, 1, 0)
    ReciPro.DifSim.SaveAsPng(folder + name + "_110.png")
```

### 2. Girar e capturar instantâneos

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

### 3. Definir ângulos de Euler

```python
# Euler angles in degrees
ReciPro.Dir.EulerInDeg(45, 30, 60)

# Same thing in radians (math is pre-imported)
ReciPro.Dir.Euler(math.pi/4, math.pi/6, math.pi/3)
```

### 4. Projetar ao longo de planos e eixos

```python
ReciPro.Dir.ProjectAlongPlane(1, 1, 1)  # (111) normal → screen
ReciPro.Dir.ProjectAlongAxis(1, 1, 0)   # [110] → screen
```

### 5. Importar arquivos CIF em lote

```python
files = ReciPro.File.GetFileNames()
for f in files:
    ReciPro.File.ReadCrystal(f)
    ReciPro.CrystalList.Add()
```

### 6. Exportar informações de reflexão

```python
ReciPro.DifSim.Open()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
info = ReciPro.DifSim.SpotInfo()
ReciPro.File.SaveText(info, "spot_info.csv")
```

---

## Dicas

- **Aceleração em lote**: `ReciPro.DifSim.SkipRendering = True` omite o desenho dos spots na tela apenas no modo **dinâmico**. O cálculo continua sendo executado, o que o torna adequado para lotes de `SpotInfo()` (as imagens salvas ainda contêm os spots). Redefina-o para `False` em seguida.
- **Aguardar a renderização**: chame `ReciPro.Sleep(ms)` quando for necessário que a GUI acompanhe.

---

## Veja também

- [20. Macro](index.md)
- [20.1. Funções integradas](1-built-in-functions.md)
