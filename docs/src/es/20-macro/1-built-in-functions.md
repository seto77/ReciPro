# Funciones integradas

Referencia completa de las clases y funciones disponibles en las macros de ReciPro.

---

## Clase File

Si se omite `filename`, se abre un diálogo.

| Función | Descripción |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Mostrar el diálogo de selección de carpeta y devolver la ruta elegida; pasa `filename` para obtener en su lugar la carpeta que lo contiene |
| `File.GetFileName()` | Mostrar el diálogo de selección de archivo y devolver la ruta elegida |
| `File.GetFileNames()` | Mostrar el diálogo de selección de múltiples archivos y devolver la lista de rutas |
| `File.ReadCrystalList(filename)` | Cargar un archivo de lista de cristales (*.xml) |
| `File.ReadCrystal(filename)` | Cargar un archivo de cristal CIF/AMC. Si el archivo indicado no se puede leer, la macro se detiene con un error |
| `File.ExportAsCIF(filename)` | Exportar el cristal actual como CIF |
| `File.ReadText(filename)` | Leer un archivo de texto (UTF-8) y devolverlo como cadena |
| `File.SaveText(textData, filename)` | Guardar `textData` en un archivo (UTF-8) |

---

## Clase Crystal

Lee el cristal seleccionado, y crea y edita cristales.

### Lectura

| Propiedad / Función | Descripción |
|---|---|
| `Crystal.Name` | Nombre del cristal |
| `Crystal.ChemicalFormula` | Fórmula química |
| `Crystal.Density` | Densidad (g/cm³) |
| `Crystal.GetCellInAng()` | Constantes de celda como `[a, b, c, alpha, beta, gamma]` (Å, grados) |
| `Crystal.SpaceGroupName` | Símbolo Hermann–Mauguin del grupo espacial, con el sufijo de configuración (`:2`, `:H`, …) cuando corresponde |
| `Crystal.SpaceGroupNumber` | Número del grupo espacial de las International Tables (1–230) |
| `Crystal.HasPending` | Si hay un borrador abierto |
| `Crystal.GetDSpacingInAng(h, k, l)` | Distancia interplanar de (hkl) en Å |
| `Crystal.GetAngleBetweenPlanes(h1, k1, l1, h2, k2, l2)` | Ángulo entre las normales de dos planos (grados; 180 = antiparalelas) |
| `Crystal.GetAngleBetweenAxes(u1, v1, w1, u2, v2, w2)` | Ángulo entre dos direcciones (grados) |
| `Crystal.GetAngleBetweenPlaneAndAxis(h, k, l, u, v, w)` | Ángulo entre la normal de un plano y una dirección (grados; 90 = la dirección está en el plano) |
| `Crystal.GetZoneAxis(h1, k1, l1, h2, k2, l2)` | Eje de zona `[u, v, w]` de dos planos (enteros mínimos; `[0, 0, 0]` si son paralelos) |
| `Crystal.GetPlaneOfAxes(u1, v1, w1, u2, v2, w2)` | Plano `[h, k, l]` que contiene dos direcciones |
| `Crystal.GetEquivalentPlanes(h, k, l)` / `Crystal.GetEquivalentAxes(u, v, w)` | Planos / direcciones equivalentes según la clase de Laue; su número es la multiplicidad |
| `Crystal.GetExtinctionRule(h, k, l)` | La regla de extinción que prohíbe (hkl), o `''` si está permitida |
| `Crystal.GetStructureFactor(h, k, l, source)` | Factor de estructura cinemático `[amplitud, fase (grados)]` con parámetros de desplazamiento; `source` = `'electron'` (Å, por defecto) o `'xray'` (electrones) |
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexa un patrón de puntos medido: a partir de las distancias interplanares (Å) de dos puntos y el ángulo (grados) entre ellos, con el haz directo como vértice, devuelve los ejes de zona candidatos dentro de las tolerancias, primero el de mejor `score`, como filas `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valores calculados). Por defecto: 2 %, 2°, 10 resultados; `d3` (la distancia entre los puntos como distancia interplanar) es una comprobación opcional; los puntos prohibidos se excluyen salvo con `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picos de difracción de polvo, una fila por reflexión: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d en Å, 2θ en grados, pico más intenso = 100), en orden de d decreciente; las reflexiones con el mismo d comparten el número de pico. `radiation` es `'xray'` (por defecto), `'neutron'` o `'electron'`; `wavelengthInAng` 0 significa Cu Kα1 para rayos X y 200 kV para electrones (obligatorio para neutrones); el intervalo es 2θ ≤ `twoThetaMaxDeg` (por defecto 120°) y d ≥ `dMinInAng` (0,8 Å por defecto para electrones). Intensidades cinemáticas; para rayos X, con el factor de Lorentz-polarización y, si `anomalousDispersion` es `True` (por defecto), con f′ y f″; se omiten las reflexiones prohibidas por el grupo espacial |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trayectorias de electrones por Monte Carlo (el modelo de la ventana de trayectorias de electrones) en una muestra plana y gruesa con la composición y densidad del cristal actual, a `voltageKv` (5 a 30 kV, por defecto 20), inclinación `tiltDeg` (0 a 80°, por defecto 0) y `electrons` electrones (100 a 20000, por defecto 5000). Devuelve `[profundidad de penetración p50, p90, p95, profundidad de pérdida p50, p90, p95, radio de pérdida p50, p90, p95, coeficiente de retrodispersión, su intervalo del 95 % inferior, superior, energía media de los retrodispersados (keV), alcance de Kanaya–Okayama]` (longitudes en nm; p50, etc. son percentiles). La profundidad de penetración es el punto más profundo de cada electrón; el p90 de la pérdida es la profundidad (o distancia al punto de entrada) dentro de la cual está el 90 % de la energía depositada. Los valores varían ligeramente de una ejecución a otra |
| `Crystal.GetAtoms()` | Átomos del cristal actual como array de objetos en el orden de la lista de átomos, con `Label`, `Element`, `X`, `Y`, `Z` (coordenadas fraccionarias), `Occ` (ocupación), `BIso` (B en Å²; el valor equivalente para un átomo anisótropo; 0 = no indicado), `UAniso` (`[U11, U22, U33, U12, U13, U23]` en Å²; `None` para un átomo isótropo), `WyckoffLetter`, `Multiplicity`, `SiteSymmetry` y `EquivalentPositions` (todas las posiciones equivalentes `[x, y, z]` de la celda elemental). B = 8π²U. Si no se indica B, los cálculos de EBSD y de líneas de Kikuchi dinámicas usan 0,5 Å² y los demás, 0 |

### Creación y edición (borrador → Commit)

Inicie un **borrador pendiente**, rellénelo con los setters y llame a `Commit()`: lo valida todo y aplica el borrador como cristal actual (la ventana principal y todos los simuladores abiertos se actualizan). Un `Commit()` fallido informa de todos los errores de validación juntos, no cambia nada y conserva el borrador, de modo que puede corregirse y volver a hacer Commit.

| Función | Descripción |
|---|---|
| `Crystal.BeginCreate(name)` | Iniciar un borrador para un cristal nuevo |
| `Crystal.BeginEdit()` | Iniciar un borrador desde el cristal actual (se conservan celda, grupo espacial, átomos y orientación) |
| `Crystal.LoadCifText(cifText)` | Iniciar un borrador desde texto CIF (el contenido de un archivo .cif, no una ruta) |
| `Crystal.SetName(name)` | Renombrar el borrador |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de celda en **Å y grados**. Los argumentos omitidos no conservan sus valores anteriores, sino que se derivan de las restricciones del grupo espacial (para un cristal cúbico basta `a`); los valores explícitos que las contradicen provocan un error |
| `Crystal.SetSpaceGroup(symbol)` | Grupo espacial por símbolo (HM corto/completo o Hall; espacios y `_` se ignoran). Añade la configuración (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) cuando el grupo tiene varias — los símbolos ambiguos provocan un error que lista los candidatos |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Grupo espacial por número IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) elige entre varias configuraciones |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Añadir un átomo de la unidad asimétrica: símbolo del elemento, coordenadas fraccionarias, ocupación (0 < occ ≤ 1, por defecto 1) y B isotrópico en Å² (por defecto 0). Las posiciones equivalentes, letras de Wyckoff y multiplicidades se derivan automáticamente |
| `Crystal.UpdateAtom(index, x, y, z, occ, bIso)` | Cambiar un átomo del borrador. `index` es su número (desde 0) en `GetAtoms()` justo después de `BeginEdit()`; los átomos añadidos con `AddAtom` van a continuación. Solo cambian los argumentos que se indican; sus unidades e intervalos son los de `AddAtom`. Con `bIso`, el átomo pasa a ser isótropo. Los demás átomos del mismo sitio no cambian: modifíquelos también para que la suma de las ocupaciones no supere 1. Con un borrador de `LoadCifText`, llame antes a `Commit()` y `BeginEdit()` |
| `Crystal.ClearAtoms()` | Eliminar todos los átomos del borrador |
| `Crystal.Commit()` | Validar el borrador y aplicarlo como cristal actual |
| `Crystal.Cancel()` | Descartar el borrador |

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

El siguiente `BeginEdit()` parte del cristal **actualizado**, así que los cambios se acumulan — para barridos absolutos, lee los valores base antes del bucle, como arriba. Para registrar el cristal en la lista de cristales, llama a `CrystalList.Add()`. Al volver a fijar `CrystalList.SelectedIndex` se recupera el cristal de la lista.

---

## Clase CrystalList

| Función / Propiedad | Descripción |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obtener/establecer el índice del cristal seleccionado |
| `CrystalList.SelectByName(name)` | Seleccionar la primera coincidencia exacta (distingue mayúsculas y minúsculas; los espacios al principio y al final se ignoran) y devolver True. Si el nombre está en blanco o no se encuentra, devuelve False sin cambiar la selección |
| `CrystalList.Count` | Número de cristales que hay en la lista |
| `CrystalList.Add()` | Añadir el cristal actual a la lista |
| `CrystalList.Replace()` | Reemplazar el cristal seleccionado |
| `CrystalList.Delete()` | Eliminar el cristal seleccionado |
| `CrystalList.ClearAll()` | Vaciar todos los cristales |
| `CrystalList.MoveUp()` | Mover el cristal seleccionado hacia arriba |
| `CrystalList.MoveDown()` | Mover el cristal seleccionado hacia abajo |

---

## Clase Dir

| Función | Descripción |
|----------|-------------|
| `Dir.Euler(phi, theta, psi)` / `Dir.EulerInDeg(phi, theta, psi)` | Establecer la orientación mediante ángulos de Euler (radianes / grados). `Dir.EulerInDegree` equivale a `EulerInDeg` |
| `Dir.Rotate(ax, ay, az, angle)` / `Dir.RotateInDeg(ax, ay, az, angle)` | Rotar alrededor de un eje arbitrario (radianes / grados) |
| `Dir.RotateAroundAxis(u, v, w, angle)` / `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Rotar alrededor del eje de zona [uvw] (radianes / grados) |
| `Dir.RotateAroundPlane(h, k, l, angle)` / `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Rotar alrededor de la normal del plano (hkl) (radianes / grados) |
| `Dir.ProjectAlongPlane(h, k, l, upAxis)` | Situar la normal del plano perpendicular a la pantalla, dirigida hacia usted. `upAxis`: la dirección `[u, v, w]` de este plano que apunta hacia la parte superior de la pantalla. Si se omite, se usa el eje mostrado en la ventana principal cuando está en el plano; si no, se elige automáticamente. Para una muestra EBSD, indique la superficie como plano y la dirección que apunta pendiente abajo como `upAxis` |
| `Dir.ProjectAlongAxis(u, v, w, upPlaneNormal)` | Situar el eje de zona perpendicular a la pantalla. `upPlaneNormal`: el plano `[h, k, l]` cuya normal apunta hacia la parte superior de la pantalla. Si se omite, se usa el plano mostrado en la ventana principal cuando contiene el eje; si no, se elige automáticamente |
| `Dir.GetEuler()` / `Dir.GetEulerInDeg()` | Obtener la orientación actual como ángulos de Euler Z-X-Z `[phi, theta, psi]` (radianes / grados) |
| `Dir.GetRotationMatrix()` | Obtener la matriz de rotación actual como un array de nueve elementos `[R11, R12, R13, R21, R22, R23, R31, R32, R33]`, la misma convención que `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Establecer la orientación a partir de nueve elementos de la matriz de rotación (validados y reortonormalizados antes de aplicarse) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Tomando la orientación actual como la correspondiente a las inclinaciones `tiltX`, `tiltY` (grados) de un portamuestras de doble inclinación, devuelve el Tilt X y el Tilt Y que llevan el eje de zona [uvw] (y, con `includeEquivalent`, sus ejes equivalentes, inversión incluida) a lo largo del haz, como filas `[u, v, w, tiltX, tiltY, angle, reachable]` (ángulos en grados, `reachable` 1 o 0), primero los alcanzables y los más cercanos. Los ajustes son los de la ventana Simulación del portamuestras TEM: `tiltXDirection` es la dirección de la pantalla hacia la que una Inclinación X positiva mueve el haz sobre el cristal (por defecto −29°; el eje de giro está a 90° de ella), `tiltYPlus` la polaridad de Tilt Y, y los límites son ±30° por defecto (un valor orientativo) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Los ejes de zona con índices hasta `maxIndex` (1–6) alcanzables dentro de los límites de inclinación, el más cercano primero, en las mismas filas que `HolderTilts` (por defecto 20 resultados) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posición del polo del plano (i1 i2 i3) (`isPlane` True, por defecto) o de la dirección [i1 i2 i3] del cristal actual en una proyección estereográfica centrada en la dirección [`centerU` `centerV` `centerW`] (por defecto [001]), como `[x, y, ángulo desde el centro, azimut, superior]`. x e y están en el círculo unidad de la proyección (derecha y arriba positivos), ángulos en grados, azimut antihorario desde la derecha (NaN en el centro), superior 1 (lado del observador) o 0 (lado opuesto, en la posición especular). Wulff (conforme) por defecto, Schmidt (equiárea) si `schmidt` es True. Arriba es el eje c proyectado en la figura (el eje b si el centro está a lo largo de c), independiente de la orientación de la ventana principal |

Los ángulos de Euler no son únicos en θ = 0 o 180°: `GetEuler()` puede devolver números distintos de los dados a `Euler()` para la misma orientación. Para guardar y restaurar la orientación con exactitud, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convención completa se describe en [4. Geometría de rotación](../4-rotation-geometry.md).

---

## Clase DifSim

### Control de ventana

`DifSim.Open()` / `DifSim.Close()`

### Fuente de ondas

`DifSim.Source_Xray()` / `DifSim.Source_Electron()` / `DifSim.Source_Neutron()`

### Propiedades

| Propiedad | Tipo | Descripción |
|----------|------|-------------|
| `Energy` | double | Energía (keV para rayos X y electrones, meV para neutrones) |
| `Wavelength` | double | Longitud de onda (nm) |
| `Thickness` | double | Espesor de la muestra (nm) |
| `NumberOfDiffractedWaves` | int | Número de ondas de Bloch |
| `PrecessionAngle` | double | Semiángulo del vértice del cono de precesión en el modo de precesión (electrones) (mrad) |
| `PrecessionSteps` | int | Número de direcciones del haz sobre el cono de precesión. 0 = automático (por defecto), según el ángulo de precesión y el espesor |
| `CameraLength2` | double | Longitud de cámara (mm) |
| `ExcitationError` | double | Radio de las reflexiones (nm⁻¹): en modo cinemático/de error de excitación, `SpotInfo()` exporta las reflexiones con \|Sg\| dentro de este valor |
| `SkipRendering` | bool | Solo tiene efecto en el modo dinámico (`Calc_Dynamical()`): el cálculo se sigue ejecutando (`SpotInfo()` es válido), pero las reflexiones no se dibujan en la pantalla. Las imágenes guardadas sí las contienen |

### Modo de haz

`Beam_Parallel()` / `Beam_PrecessionXray()` / `Beam_PrecessionElectron()` / `Beam_Convergence()`

### Modo de cálculo

`Calc_Excitation()` / `Calc_Kinematical()` / `Calc_Dynamical()`

### Ajustes de imagen

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `ImageResolutionInMM` | Resolución (mm/píxel) |
| `ImageResolutionInNMinv` | Resolución (nm⁻¹/píxel) |
| `ImageWidth` / `ImageHeight` | Tamaño de imagen (píxeles) |
| `ImageSize(w, h)` | Establecer el tamaño de imagen |

### Detector

| Propiedad | Descripción |
|----------|-------------|
| `Tau` / `TauInDeg` | Ángulo de inclinación del detector τ (rad / grados) |
| `Phi` / `PhiInDeg` | Eje de rotación del detector φ (rad / grados) |
| `Foot(x, y)` | Posición (mm) del pie de la perpendicular trazada desde la muestra al detector, medida desde el centro de la imagen; el propio centro de la imagen está en las coordenadas del detector (−x, −y). Desactiva **Fijar** |

### Inclinación del portamuestras y CBED

| Función | Descripción |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Fija las inclinaciones absolutas X e Y en grados y devuelve el par aplicado. Dirección y polaridad como en Dir.HolderTilts. Con `linkOnly=True` se asigna la orientación actual a esas lecturas sin girar el cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Lo mismo, con todos los ángulos en radianes. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Fija el semiángulo de convergencia y el paso (mrad), el espesor inicial (nm) y el número de haces. Sin endNm se usa un solo espesor. En una serie, stepNm debe dividir el intervalo exactamente. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Abre la ventana de difracción de electrones y espera al cálculo CBED. Devuelve el número de espesores y muestra el primero |
| `SelectCBEDThickness(index)` | Muestra el espesor del índice indicado (desde 0) y devuelve su valor en nm |
| `CBEDDiskInfo()` | Devuelve la intensidad media y máxima de cada disco en cada espesor como texto CSV, con los índices, `d(nm)` (`Infinity` para el haz directo) y las componentes de **g**. `ThicknessIndex` es el número que se pasa a `GetCBEDDiskValues` |
| `CBEDDiskWidth` | Número n de píxeles en el diámetro de un disco (2 × `convergenceMrad` / `angularStepMrad`, redondeado hacia arriba) |
| `GetCBEDDiskValues(h, k, l, thicknessIndex)` | Devuelve las intensidades de un disco como array de n × n valores, fila a fila desde arriba y de izquierda a derecha: `values[row * n + column]`. Los píxeles fuera del círculo son NaN. En sen θ, la separación entre píxeles es 2 sen α/(n − 1) (α: semiángulo de convergencia) y el centro está en (n − 1)/2, por lo que los píxeles más externos superan ligeramente α. `thicknessIndex=0` |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Píxeles en el diámetro del disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

Las tres últimas devuelven los resultados de `SimulateCBED()`; llámelas mientras la ventana CBED esté abierta. Las intensidades corresponden a una onda incidente de intensidad 1 en cada dirección, antes de sumar los discos que se superponen. Con LACBED solo está disponible el disco 000. Llame a `Source_Electron()` antes de fijar `Energy`. El ajuste **Corrección de haces débiles** de la ventana CBED también se aplica a las macros.

La siguiente macro sustituye parte del Mg del sitio M1 de la forsterita por Fe y guarda las intensidades de los discos para cada composición.

```python
if not ReciPro.CrystalList.SelectByName("Mg2SiO4 (forsterite)"):
    raise ValueError("forsterite is not in the crystal list")
c, d = ReciPro.Crystal, ReciPro.DifSim
atoms = c.GetAtoms()
m1 = [a.Label for a in atoms].index("Mg1")
c.BeginEdit()
c.UpdateAtom(m1, occ=0.999)
c.AddAtom("Fe1", "Fe", atoms[m1].X, atoms[m1].Y, atoms[m1].Z, 0.001, atoms[m1].BIso)
c.Commit()
ReciPro.Dir.ProjectAlongAxis(0, 0, 1)
d.Source_Electron()
d.Energy = 200
d.SetCBED(3, 0.5, 50, 64)
text = ""
for x in [0.1, 0.2, 0.3]:
    c.BeginEdit()
    c.UpdateAtom(m1, occ=1 - x)
    c.UpdateAtom(len(atoms), occ=x)
    c.Commit()
    d.SimulateCBED()
    text += "# Fe on M1 = %g\n" % x + d.CBEDDiskInfo()
ReciPro.File.SaveText(text)
```

### Salida

Si se omite `filename`, se abre un diálogo.

| Función | Descripción |
|----------|-------------|
| `SaveAsTif(filename)` | Guardar como imagen TIFF el patrón con las superposiciones y los colores de pantalla |
| `SaveAsEmf(filename)` | Guardar el patrón con las superposiciones como metarchivo mejorado (SVG o PDF si el nombre de archivo termina en `.svg` o `.pdf`) |
| `SaveAsPng(filename)` | Guardar el patrón actual como PNG |
| `RunInfo()` | Devuelve como texto en inglés las condiciones del patrón actual: cristal, tensión o longitud de onda, espesor, número de haces, orientación del cristal, modelos y geometría del detector. `SaveAsPng` y `SaveAsTif` guardan las mismas condiciones en el archivo. En el modo CBED, son las condiciones de los discos calculados |
| `SpotInfo()` | Obtener los datos de reflexiones como cadena CSV. En SAED dinámica, φ es la amplitud compleja en la superficie de salida. En PED, `φ_re` es la raíz cuadrada de la intensidad promediada sobre las orientaciones y `φ_im` es cero |

Ejemplo: guardar imágenes TIFF del cristal actual para espesores de 10, 20 y 30 nm.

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

## Clase SpotID

Controla [Spot ID v2](../11-spot-id-v2.md) desde una macro, sin tocar la ventana. `FindSpots()` e `Identify()` solo regresan cuando el trabajo ha terminado.

### Control de la ventana

`SpotID.Open()` / `SpotID.Close()`

### Fuente de onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Flujo de trabajo

| Función | Descripción |
|---------|-------------|
| `SpotID.LoadFile(filename)` | Cargar un archivo igual que **Archivo > Cargar**: `.csv` se lee como lista de puntos (antes debe haberse cargado una imagen) y cualquier otra extensión como imagen de patrón de difracción (dm3, dm4, mrc, ipa, tif y otros formatos admitidos). Omite `filename` para abrir un diálogo de archivo |
| `SpotID.FindSpots()` | Detectar los puntos de la imagen cargada y ajustarlos, como hace el botón **Detectar & ajustar puntos** |
| `SpotID.Identify()` | Buscar orientaciones que expliquen los puntos detectados, como hace el botón **Identificar reflexiones**, y devolver el número de candidatos. Se prueban los cristales seleccionados en la lista de cristales de la ventana principal. Devuelve 0 sin buscar cuando no hay ninguna imagen cargada, hay menos de dos puntos registrados o no hay ningún cristal seleccionado |
| `SpotID.CandidateList()` | Devolver la lista de orientaciones candidatas como texto CSV |
| `SpotID.SpotList()` | Devolver los puntos observados como texto CSV, con las mismas columnas que el botón **Guardar** de **Información del punto**. Combínalo con `File.SaveText()` para escribir un archivo que `LoadFile()` pueda volver a leer |

`CandidateList()` da, por cada candidato: nombre del cristal, los ángulos de Euler Z-X-Z (grados), los nueve elementos R11–R33 de la matriz de rotación (del sistema del cristal al del laboratorio, aplicada a vectores columna), el residuo cuadrático medio (nm⁻²) y la asignación de los puntos observados a índices *hkl*. Los candidatos vienen ordenados por número de puntos asignados (descendente) y luego por el residuo (ascendente). El separador decimal es siempre un punto.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `Energy` | double | Energía del haz (keV para rayos X y electrones, meV para neutrones) |
| `CameraLength` | double | Longitud de cámara (mm) |
| `PixelSizeInMM` | double | Tamaño de píxel (mm). Escribirlo cambia la unidad del tamaño de píxel a mm; leerlo no la cambia |
| `PixelSizeInNMinv` | double | Tamaño de píxel (nm⁻¹). Escribirlo cambia la unidad a nm⁻¹; leerlo no la cambia |
| `MaxNumberOfSpots` | int | Número máximo de puntos que `FindSpots()` puede detectar |
| `NearestNeighbor` | int | Separación mínima permitida entre puntos detectados (píxeles) |
| `FittingRange` | double | Radio de la región alrededor de cada punto empleada en el ajuste del pico (píxeles) |
| `AcceptableError` | double | Tolerancia de la diferencia relativa de espaciado *d* al emparejar puntos con reflexiones (%) |
| `IgnoreProhibitedReflections` | bool | Ignorar las reflexiones prohibidas cinemáticamente, que aun así pueden aparecer por difracción múltiple. Siempre `true` para rayos X y neutrones; un valor asignado entonces surte efecto cuando la fuente vuelve a ser de electrones |
| `MultiGrain` | bool | Buscar varios granos; `False` significa un solo grano |
| `MaxNumberOfGrains` | int | Número máximo de orientaciones de grano buscadas cuando `MultiGrain` es `True` |
| `NumberOfDetectedSpots` | int | Número de puntos detectados (solo lectura) |
| `NumberOfCandidates` | int | Número de candidatos hallados por el último `Identify()` (solo lectura) |
| `SearchIncomplete` | bool | Indica si el último `Identify()` examinó solo una parte de las orientaciones compatibles por ser demasiadas (celdas grandes o un `AcceptableError` amplio), de modo que otras pueden ajustarse igual de bien (solo lectura) |

---

## Clase StructureViewer

`SaveImage()` y `Export3DModel()` abren antes la ventana si es necesario.

| Función | Descripción |
|---|---|
| `StructureViewer.Open()` | Abrir la ventana del visor de estructura |
| `StructureViewer.Close()` | Cerrar la ventana del visor de estructura |
| `StructureViewer.SaveImage(filename)` | Guardar la vista principal renderizada como PNG, con el tamaño en píxeles del cuadro **Tamaño (An×Al)**; omite `filename` para abrir un diálogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exportar la estructura mostrada como modelo 3D, como **Exportar modelo 3D (3MF/STL/GLB)...** del menú **Archivo**. Solo `filename` es obligatorio; su extensión decide el formato (`.stl` monocolor / `.3mf` en color por elemento / `.glb` para visualización en pantalla; no se abre ningún diálogo). GLB conserva la orientación actual e ignora el engrosamiento de los enlaces. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2` (en todos los formatos; para igualar el diálogo GLB, indique `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`). Con `fixedScaleInMMperNm` > 0 se construyen varios modelos a la misma escala. Devuelve una cadena con el número de triángulos y las dimensiones del modelo exportado |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Clases HRTEM / STEM / Potential

Estas clases comparten muchos miembros, por lo que las tablas siguientes utilizan marcadores de posición:

- **`#`** : común a **HRTEM**, **STEM** y **Potential**. Reemplace `#` por el nombre de la clase (p. ej. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : común únicamente a **HRTEM** y **STEM**.
- Los miembros escritos con un nombre de clase explícito (`STEM.…` / `HRTEM.…`) pertenecen solo a esa clase. **Potential** no tiene miembros propios.

### Control de ventana

| Función | Descripción |
|----------|-------------|
| `#.Open()` | Abrir la ventana del Simulador de imágenes |
| `#.Close()` | Cerrar la ventana del Simulador de imágenes |
| `#.Simulate()` | Ejecutar la simulación con los ajustes actuales; genera un error mientras haya un cálculo STEM en curso |

### Microscopio / óptica

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `#.AccVol` | Voltaje de aceleración (kV) |
| `$.Thickness` | Espesor de la muestra (nm) |
| `$.Defocus` | Desenfoque (nm) |
| `$.Cs` | Aberración esférica Cs (mm) |
| `$.Cc` | Aberración cromática Cc (mm) |
| `$.DeltaV` | Dispersión de energía ΔV, FWHM (eV) |
| `$.Scherzer` | Desenfoque de Scherzer (nm, solo lectura) |
| `STEM.ConvergenceAngle` | Semiángulo de convergencia (mrad) |
| `STEM.DetectorInnerAngle` / `STEM.DetectorOuterAngle` | Semiángulo interior/exterior del detector anular (mrad) |
| `STEM.EffectiveSourceSize` | Tamaño efectivo de la fuente, FWHM (pm) |
| `HRTEM.Beta` | Semiángulo de iluminación β (radianes) |
| `HRTEM.ApertureSemiangle` | Semiángulo del diafragma objetivo (radianes) |
| `HRTEM.ApertureShiftX` / `HRTEM.ApertureShiftY` | Desplazamiento del diafragma objetivo (radianes) |
| `HRTEM.OpenAperture` | Diafragma objetivo abierto (true/false) |
| `HRTEM.PointResolution` | Resolución puntual 0,66 \|Cs\|<sup>1/4</sup> λ<sup>3/4</sup> (nm, solo lectura; NaN si Cs = 0) |
| `HRTEM.InformationLimit` | Límite de información √(πλΔ/2), donde la envolvente de coherencia temporal cae a e<sup>−2</sup> (nm, solo lectura; Δ es la dispersión de foco a partir de Cc y ΔV; NaN si alguno es 0) |

### Propiedades de simulación

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `#.NumberOfDiffractedWaves` | Número solicitado de ondas difractadas (de Bloch) (no lo usa `"shared_matrix"` de STEM) |
| `#.ImageWidth` / `#.ImageHeight` | Tamaño de imagen (píxeles) |
| `#.ImageSize(width, height)` | Establecer el tamaño de imagen (píxeles) |
| `#.ImageResolution` | Resolución de imagen (nm/píxel) |
| `STEM.AngularResolution` | Resolución angular del haz convergente (mrad). 0 (por defecto) es automático; un valor indicado debe estar entre 0,001 y 1 y ser menor que `STEM.ConvergenceAngle`. Para el efecto de cada opción, véase **Resolución angular** en [Simulación STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) |
| `STEM.SliceThickness` | Espesor de capa para el cálculo de TDS (nm); solo lo usa el método Por dirección |
| `STEM.Method` | Método de cálculo: `"auto"` (por defecto; usa `"shared_matrix"`, o `"per_direction"` si se ha fijado una opción que solo tiene `"per_direction"`), `"shared_matrix"` (Matriz común) o `"per_direction"` (Por dirección). Véase [Métodos de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Defínalo primero: devuelve `TdsKernel` y `HolzBothSides` a sus valores por defecto cuando el método no puede usarlos (siempre con `"auto"`) |
| `STEM.HolzBothSides` | Solo para el método Por dirección. Incluye en la base de haces las zonas de Laue de orden superior a ambos lados de la capa cero (true/false; por defecto true). Véase [Selección de haces en el modo Por dirección](../9-hrtem-stem-simulator/2-stem-simulation.md#per-direction-basis). false = sobre todo el lado de la esfera de Ewald, que en las pruebas dio un TDS demasiado bajo en un pequeño porcentaje incluso con muchos haces. No se guarda |
| `STEM.TdsKernel` | Solo para el método Por dirección. Núcleo de detector del cálculo de TDS: `"default"` (igual que `"local"`), `"local"` (aproximación local; puede dar una intensidad difusa negativa en un detector de campo claro estrecho) o `"midpoint"` (experimental; el anillo del detector se desplaza según el momento medio de cada par de haces). Con parámetros de desplazamiento anisótropos, `"local"` sigue la opción **Usar el tensor de desplazamiento completo en la absorción** y `"midpoint"` usa el valor B en la dirección de cada reflexión. No se guarda |
| `STEM.Threads` | Número máximo de hilos del cálculo STEM (0, por defecto = número de procesadores lógicos disponibles). Use un valor positivo, por ejemplo, cuando otros programas pesados se ejecutan a la vez; la imagen no cambia (salvo errores de redondeo). No se guarda |
| `HRTEM.Mode_LinearImage()` | Usar el modelo de imagen lineal (cuasi-coherente) |
| `HRTEM.Mode_TCC()` | Usar el modelo TCC (coeficiente cruzado de transmisión) |

### Modo de imagen única / en serie

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `$.SingleImageMode()` | Cambiar al modo de imagen única |
| `$.SerialImageMode(withThickness, withDefocus)` | Cambiar al modo de imagen en serie |
| `$.SerialImageThicknessStart` / `Step` / `Num` | Espesor en serie: inicio (nm) / paso (nm) / cantidad |
| `$.SerialImageDefocusStart` / `Step` / `Num` | Desenfoque en serie: inicio (nm) / paso (nm) / cantidad |

### Propiedades de imagen

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `#.UnitCellVisible` | Mostrar la celda elemental (true/false) |
| `#.LabelVisible` | Mostrar la etiqueta de la imagen (true/false) |
| `#.LabelSize` | Tamaño de fuente de la etiqueta |
| `#.ScaleBarVisible` | Mostrar la barra de escala (true/false) |
| `#.ScaleBarLength` | Longitud de la barra de escala (nm) |
| `#.GaussianBlurEnabled` | Aplicar desenfoque gaussiano (true/false) |
| `#.GaussianBlurFWHM` | FWHM del desenfoque gaussiano (pm) |
| `STEM.DisplayBoth()` | Mostrar las componentes elástica y de TDS |
| `STEM.DisplayElastic()` | Mostrar solo la componente elástica |
| `STEM.DisplayTDS()` | Mostrar solo la componente de TDS (inelástica) |
| `STEM.EdxEnabled` | Calcula mapas EDX (vacantes generadas en cada capa interna). Para calcular también mapas de fotones de rayos X característicos, marque **Series de líneas (Kα, Lα…)** en la ventana STEM |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Devuelve los valores de la señal STEM mostrada (Elástico &TDS, Elástico, TDS o el mapa EDX seleccionado) del último cálculo en un vector unidimensional ordenado por filas (ancho × alto elementos, con la fila 0 arriba), antes de la normalización y el desenfoque de la visualización. En Elástico &TDS, Elástico y TDS, los valores representan la fracción de electrones incidentes que llega al detector. `thicknessIndex` y `defocusIndex` (desde 0) siguen el orden de las imágenes en serie. Omítalos para una sola imagen |
| `STEM.BasisSummary()` | Devuelve un resumen de la base de haces del último cálculo STEM. Por dirección: número de haces (solicitado y real), eje de zona y su desviación respecto del haz incidente, haces de cada capa l de zona de Laue con su rango en el plano, haces elásticos centrados en el anillo del detector, anillo HOLZ más bajo dentro del detector con el número de sus haces en la base, y opciones usadas. Matriz común: el número y el periodo de las capas de átomos, el número y el paso de las direcciones de incidencia para las que se calcularon las ondas en el cristal, y los átomos cuya vibración térmica se limitó |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Devuelve los valores de la última imagen HRTEM (intensidad con el haz incidente = 1) en la misma forma que `STEM.GetImageValues`. La llamada falla si el último cálculo no era de HRTEM o no terminó |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Devuelve como texto las condiciones usadas en el último cálculo STEM o HRTEM (no los ajustes actuales): cristal (con un identificador de su estructura), tensión, número de haces solicitado y real (no para Matriz común), óptica, espesores y valores de desenfoque, orientación del cristal, modelos de factores de dispersión y de absorción, método de resolución y los ajustes del modelo distintos del valor por defecto. La llamada falla si el último cálculo fue del otro tipo o no terminó |

### Guardar imagen

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Guardar como PNG (diálogo si se omite filename) |
| `#.SaveImageAsTif(filename)` | Guardar como TIFF (diálogo si se omite filename) |
| `#.SaveImageAsEmf(filename)` | Con un nombre de archivo se guarda siempre en EMF; se añade `.emf` si falta, incluso detrás de `.svg` o `.pdf`. Omita el nombre para elegir EMF, SVG o PDF en el diálogo |
| `#.SaveIndividually` | En modo serie, guardar cada imagen por separado (true/false) |
| `#.OverprintSymbols` | Sobreimprimir celda elemental / etiquetas / barra de escala en las imágenes guardadas (true/false) |

---

## Clase EBSD

Busca la orientación del cristal actual que mejor explica un patrón EBSD medido y calcula el patrón de la orientación actual. La orientación se busca del mismo modo que en [Orientación a partir de un patrón EBSD medido](4-ai-mcp.md#ebsd-image). Consulte allí qué imágenes se pueden usar, el significado de los resultados y los errores que un solo patrón no siempre permite detectar (fase, inclinaciones, imagen reflejada).

| Función | Descripción |
|----------|-------------|
| `EBSD.FitOrientation(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight, refineDetector, maskRadius, maskColumn, maskRow, figureFilename)` | Devuelve las orientaciones que se ajustan al patrón. Los argumentos a partir de `voltageKv` se pueden omitir. Si el cristal, la tensión o la inclinación de la muestra difieren de la llamada anterior, primero se calcula el patrón maestro (uno o dos minutos); por eso, para comparar varias fases en muchas imágenes, ponga el bucle de las fases por fuera |
| `EBSD.SimulatePattern(filename, pixelSizeInMM, patternCenterX, patternCenterY, distanceInMM, width, height, voltageKv, sampleTiltDeg, detectorTiltDeg, flipLeftRight)` | Calcula el patrón del cristal actual en su orientación actual y lo guarda como `.tif` (valores de 32 bits), `.csv` (valores) o `.png` (para verlo; se resta el fondo suave y la escala de grises se ajusta en cada imagen). La orientación es la del cristal respecto a la muestra, así que no le añada la inclinación de la muestra. `width` y `height` son los números de píxeles del detector (32 a 2048). Los valores incluyen el fondo suave y están en unidades arbitrarias: compárelos solo entre orientaciones del mismo cristal calculadas con los mismos argumentos. Los píxeles a los que no llega ningún electrón son 0. Los demás argumentos y el tiempo del patrón maestro son los de `FitOrientation` |

| Argumento | Descripción |
|----------|-------------|
| `filename` | Archivo de imagen del patrón |
| `pixelSizeInMM` | Tamaño de un píxel en el detector (mm): anchura del detector ÷ anchura de la imagen. Es mayor en una imagen con binning |
| `patternCenterX`, `patternCenterY` | Centro del patrón desde los bordes izquierdo y **superior**, como fracción de la anchura y la altura de la imagen. Si su programa de EBSD cuenta desde abajo, indique 1 − y |
| `distanceInMM` | Distancia de la muestra al detector (mm) |
| `voltageKv` | Tensión de aceleración (kV, por defecto 20) |
| `sampleTiltDeg` | Inclinación de la muestra (grados, por defecto −70). La inclinación habitual de 70° hacia el detector es −70 |
| `detectorTiltDeg` | Inclinación del detector desde la horizontal (grados, por defecto 90 = vertical) |
| `flipLeftRight` | `True` si la imagen está reflejada de izquierda a derecha respecto a la vista desde el detector hacia la muestra (por defecto `False`) |
| `refineDetector` | Ajustar también la posición del detector (por defecto `True`). Tarda unas diez veces más: si hay varias imágenes con la misma geometría, ajuste la posición con una y use los valores obtenidos en las demás con `False` |
| `maskRadius`, `maskColumn`, `maskRow` | Para usar solo el interior de un círculo: su radio y su centro (píxeles; el píxel superior izquierdo es 0, 0). Con radio 0 (por defecto) se usa toda la imagen. Si se omite el centro, es el de la imagen |
| `figureFilename` | Archivo PNG para una figura con el patrón medido y el ajustado, uno junto al otro. A partir de la segunda candidata se añade `_2`, `_3`, … antes de la extensión; los archivos de una llamada anterior no se borran, así que consulte `FigurePaths`. Si se omite, no se guarda ninguna figura |

| Resultado | Descripción |
|----------|-------------|
| `Status` | Resultado: `"found"`, `"ambiguous"` o `"not_found"` |
| `Warning` | Códigos de advertencia en una sola cadena, separados por `"; "` (vacía si no hay ninguno): `"EBSD_ORIENTATION_AMBIGUOUS"` = otra orientación se ajusta casi igual de bien, `"EBSD_FIT_NOT_CLEAR"` = el ajuste no es lo bastante claro, `"EBSD_DETECTOR_AT_LIMIT"` = la posición del detector ha llegado al límite de su intervalo, `"IMAGE_SATURATED"` = la imagen puede estar saturada |
| `PatternWidth`, `PatternHeight` | Anchura y altura de la imagen (píxeles) |
| `FigurePaths` | Archivos de las figuras guardadas, en el orden de `Candidates` |
| `Candidates` | Array con las orientaciones candidatas, la mejor primero (vacío con `"not_found"`). Cada candidata tiene los valores siguientes |
| `Rotation` | Nueve elementos de la matriz de rotación (del sistema del cristal al de la muestra). Si los pasa a `Dir.SetRotationMatrix()`, el simulador EBSD dibuja el patrón de esa orientación, siempre que tenga calculado un patrón maestro del cristal; ponga allí la misma inclinación de la muestra y las mismas condiciones del detector. En la ventana principal, la normal a la superficie de la muestra apunta entonces hacia el observador |
| `Rmse`, `Correlation` | Error de ajuste entre el patrón medido y el calculado (en niveles de gris de la imagen) y su coeficiente de correlación |
| `PatternCenterX`, `PatternCenterY`, `DistanceInMM` | Centro del patrón y distancia tras el ajuste, en la misma forma que los argumentos |
| `DetectorX`, `DetectorY`, `DetectorZ` | Posición del centro del detector tras el ajuste (mm): X, Y y Z del simulador EBSD |

La siguiente macro ajusta el cristal actual a las imágenes seleccionadas y guarda los resultados y el patrón calculado después de cada imagen.

```python
files = [f for f in ReciPro.File.GetFileNames() if not f.endswith("_calc.tif")]
csv = "file,status,warning,rmse,R11,R12,R13,R21,R22,R23,R31,R32,R33\n"
for f in files:
    r = ReciPro.EBSD.FitOrientation(f, pixelSizeInMM=0.05, patternCenterX=0.5, patternCenterY=0.3, distanceInMM=15)
    row = ['"%s"' % f, r.Status, r.Warning] + [""] * 10
    if len(r.Candidates) > 0:
        c = r.Candidates[0]
        ReciPro.Dir.SetRotationMatrix(*c.Rotation)
        ReciPro.EBSD.SimulatePattern(f + "_calc.tif", 0.05, c.PatternCenterX, c.PatternCenterY, c.DistanceInMM, r.PatternWidth, r.PatternHeight)
        row[3:] = [c.Rmse] + list(c.Rotation)
    csv += ",".join(str(v) for v in row) + "\n"
    ReciPro.File.SaveText(csv, files[0] + ".csv")
```

---

## Funciones globales

| Función | Descripción |
|----------|-------------|
| `ReciPro.ApiVersion` | Versión de la API de macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics`. `ReciPro.ApiVersion >= 4` → se eliminaron `STEM.HolzLayers`, `STEM.ElasticLimit` y la opción `"momentum"` de `STEM.TdsKernel`; se añadieron `SpotID.SearchIncomplete`, `DifSim.PrecessionAngle`, `DifSim.PrecessionSteps`, `Crystal.GetAtoms`, `Crystal.UpdateAtom`, `DifSim.CBEDDiskInfo`, `DifSim.CBEDDiskWidth`, `DifSim.GetCBEDDiskValues`, `upAxis`, `upPlaneNormal`, `EBSD.SimulatePattern` y `EBSD.FitOrientation` |
| `ReciPro.Sleep(ms)` | Esperar el número de milisegundos especificado |

---

## Véase también

- [20. Macro](index.md)
- [20.2. Ejemplos](2-examples.md)
