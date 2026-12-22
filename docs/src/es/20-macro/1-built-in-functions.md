# Funciones integradas

Referencia completa de las clases y funciones disponibles en las macros de ReciPro.

---

## Clase File

| Función | Descripción |
|----------|-------------|
| `File.GetDirectoryPath(filename)` | Mostrar el diálogo de selección de carpeta y devolver la ruta elegida; pasa `filename` para obtener en su lugar la carpeta que lo contiene |
| `File.GetFileName()` | Mostrar el diálogo de selección de archivo y devolver la ruta elegida |
| `File.GetFileNames()` | Mostrar el diálogo de selección de múltiples archivos y devolver la lista de rutas |
| `File.ReadCrystalList(filename)` | Cargar un archivo de lista de cristales (*.xml); omite `filename` para abrir un diálogo |
| `File.ReadCrystal(filename)` | Cargar un archivo de cristal CIF/AMC; omite `filename` para abrir un diálogo. Si el archivo indicado no se puede leer, la macro se detiene con un error y el cristal actual no cambia |
| `File.ExportAsCIF(filename)` | Exportar el cristal actual como CIF; omite `filename` para abrir un diálogo |
| `File.ReadText(filename)` | Leer un archivo de texto como UTF-8 y devolverlo como cadena; omite `filename` para abrir un diálogo. Se combina con `Crystal.LoadCifText()` / `SaveText()` |
| `File.SaveText(textData, filename)` | Guardar datos de texto en un archivo; escribe `textData` en UTF-8 y, si se omite `filename`, abre un diálogo de guardado |

---

## Clase Crystal

Lee el cristal seleccionado y, mediante un borrador pendiente, crea y edita cristales.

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
| `Crystal.FindZoneAxes(d1, d2, angle, dTolPercent, angleTolDeg, maxResults, d3, includeForbidden)` | Indexa un patrón de puntos medido: a partir de las distancias interplanares (Å) de dos puntos y el ángulo (grados) entre ellos, con el haz directo como vértice, devuelve los ejes de zona candidatos, el mejor primero, como filas `[u, v, w, h1, k1, l1, h2, k2, l2, d1, d2, angle, score]` (valores calculados). Cada candidato tiene todos los errores dentro de las tolerancias; `score` los ordena. Por defecto: 2 %, 2°, 10 resultados; `d3` (la distancia entre los puntos como distancia interplanar) es una comprobación opcional; los puntos prohibidos se excluyen salvo con `includeForbidden` |
| `Crystal.GetPowderPeaks(radiation, wavelengthInAng, twoThetaMaxDeg, dMinInAng, anomalousDispersion)` | Picos de difracción de polvo del cristal actual, una fila por reflexión: `[peak, h, k, l, multiplicity, d, twoTheta, peakIntensity, reflectionIntensity]` (d en Å, 2θ en grados, intensidades relativas con el pico más intenso = 100), en orden de d decreciente; las reflexiones con el mismo d comparten el número de pico. `radiation` es `'xray'` (por defecto), `'neutron'` o `'electron'`; `wavelengthInAng` 0 significa Cu Kα1 para rayos X y 200 kV para electrones (obligatorio para neutrones); el intervalo es 2θ ≤ `twoThetaMaxDeg` (por defecto 120°) y d ≥ `dMinInAng` (0,8 Å por defecto para electrones). Intensidades cinemáticas con el factor de Lorentz-polarización para rayos X; se omiten las reflexiones prohibidas por el grupo espacial |
| `Crystal.ElectronTrajectoryStatistics(voltageKv, tiltDeg, electrons)` | Trayectorias de electrones por Monte Carlo (el modelo de la ventana de trayectorias de electrones) en una muestra plana y gruesa con la composición y densidad del cristal actual, a `voltageKv` (5 a 30 kV, por defecto 20), inclinación `tiltDeg` (0 a 80°, por defecto 0) y `electrons` electrones (100 a 20000, por defecto 5000). Devuelve `[profundidad de penetración p50, p90, p95, profundidad de pérdida p50, p90, p95, radio de pérdida p50, p90, p95, coeficiente de retrodispersión, su intervalo del 95 % inferior, superior, energía media de los retrodispersados (keV), alcance de Kanaya–Okayama]`, longitudes en nm. La profundidad de penetración es el punto más profundo de cada electrón; el p90 de la pérdida es la profundidad (o distancia al punto de entrada) dentro de la cual está el 90 % de la energía depositada. Muestreo aleatorio: los valores varían ligeramente. El mismo cálculo que la herramienta MCP `electron_trajectory` |

### Creación y edición (borrador → Commit)

Un cristal se construye en un **borrador pendiente**: se inicia, se rellena con los setters y `Commit()` lo valida todo, construye el cristal y lo aplica como cristal actual en un solo paso (la GUI y todos los simuladores abiertos se actualizan, como al cargar un archivo CIF). Un `Commit()` fallido informa de todos los errores de validación juntos, no cambia nada y conserva el borrador, de modo que puede corregirse y volver a hacer Commit.

| Función | Descripción |
|---|---|
| `Crystal.BeginCreate(name)` | Iniciar un borrador para un cristal nuevo |
| `Crystal.BeginEdit()` | Iniciar un borrador desde el cristal actual (se conservan celda, grupo espacial, átomos y orientación) |
| `Crystal.LoadCifText(cifText)` | Iniciar un borrador desde texto CIF (el contenido de un archivo .cif, no una ruta) |
| `Crystal.SetName(name)` | Renombrar el borrador |
| `Crystal.SetCellInAng(a, b, c, alpha, beta, gamma)` | Constantes de celda en **Å y grados**. Cada llamada reemplaza la celda completa; los argumentos omitidos se derivan de las restricciones del grupo espacial (para un cristal cúbico basta `a`), y los valores explícitos que las contradicen provocan un error |
| `Crystal.SetSpaceGroup(symbol)` | Grupo espacial por símbolo (HM corto/completo o Hall; espacios y `_` se ignoran). Añade la configuración (`'Fd-3m:2'`, `'R-3c:H'`, `'P21/c:b1'`) cuando el grupo tiene varias — los símbolos ambiguos provocan un error que lista los candidatos |
| `Crystal.SetSpaceGroupByNumber(itNumber, setting)` | Grupo espacial por número IT (1–230); `setting` (`'1'`, `'2'`, `'H'`, `'R'`, `'b1'`, …) elige entre varias configuraciones |
| `Crystal.AddAtom(label, element, x, y, z, occ, bIso)` | Añadir un átomo de la unidad asimétrica: símbolo del elemento, coordenadas fraccionarias, ocupación (0 < occ ≤ 1, por defecto 1) y B isotrópico en Å² (por defecto 0). Las posiciones equivalentes, letras de Wyckoff y multiplicidades se derivan automáticamente |
| `Crystal.ClearAtoms()` | Eliminar todos los átomos del borrador |
| `Crystal.Commit()` | Validar, construir y aplicar el borrador |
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

Tras un `Commit()` con éxito, el siguiente `BeginEdit()` parte del cristal **actualizado**, así que los cambios se acumulan — para barridos absolutos, lee los valores base antes del bucle, como arriba. Para registrar el cristal en la lista de cristales, llama a `CrystalList.Add()`.

---

## Clase CrystalList

| Función / Propiedad | Descripción |
|---------------------|-------------|
| `CrystalList.SelectedIndex` | Obtener/establecer el índice del cristal seleccionado |
| `CrystalList.SelectByName(name)` | Selecciona solo la primera coincidencia exacta, distinguiendo mayúsculas y minúsculas, y devuelve True. Si el nombre está en blanco o no se encuentra, devuelve False sin cambiar la selección. |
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
| `Dir.Euler(phi, theta, psi)` | Establecer la orientación mediante ángulos de Euler (radianes) |
| `Dir.EulerInDegree(phi, theta, psi)` | Establecer la orientación mediante ángulos de Euler (grados) |
| `Dir.EulerInDeg(phi, theta, psi)` | Alias de `EulerInDegree` |
| `Dir.Rotate(ax, ay, az, angle)` | Rotar alrededor de un eje arbitrario (radianes) |
| `Dir.RotateInDeg(ax, ay, az, angle)` | Rotar alrededor de un eje arbitrario (grados) |
| `Dir.RotateAroundAxis(u, v, w, angle)` | Rotar alrededor del eje de zona [uvw] (radianes) |
| `Dir.RotateAroundAxisInDeg(u, v, w, angle)` | Rotar alrededor del eje de zona [uvw] (grados) |
| `Dir.RotateAroundPlane(h, k, l, angle)` | Rotar alrededor de la normal del plano (hkl) (radianes) |
| `Dir.RotateAroundPlaneInDeg(h, k, l, angle)` | Rotar alrededor de la normal del plano (hkl) (grados) |
| `Dir.ProjectAlongPlane(h, k, l)` | Situar la normal del plano perpendicular a la pantalla |
| `Dir.ProjectAlongAxis(u, v, w)` | Situar el eje de zona perpendicular a la pantalla |
| `Dir.GetEuler()` | Obtener la orientación actual como ángulos de Euler Z-X-Z `[phi, theta, psi]` (radianes) |
| `Dir.GetEulerInDeg()` | Obtener la orientación actual como ángulos de Euler Z-X-Z `[phi, theta, psi]` (grados) |
| `Dir.GetRotationMatrix()` | Obtener la matriz de rotación actual como un array de nueve elementos `[R11, R12, R13, R21, R22, R23, R31, R32, R33]`, la misma convención que `SpotID.CandidateList()` |
| `Dir.SetRotationMatrix(r11, r12, r13, r21, r22, r23, r31, r32, r33)` | Establecer la orientación a partir de nueve elementos de la matriz de rotación (validados y reortonormalizados antes de aplicarse) |
| `Dir.HolderTilts(u, v, w, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, includeEquivalent)` | Guía del portamuestras de doble inclinación: tomando la orientación actual como la correspondiente a las inclinaciones `tiltX`, `tiltY` (grados), devuelve el Tilt X y el Tilt Y que llevan el eje de zona [uvw] (y, con `includeEquivalent`, sus ejes equivalentes, inversión incluida) a lo largo del haz, como filas `[u, v, w, tiltX, tiltY, angle, reachable]` (ángulos en grados, `reachable` 1 o 0), primero los alcanzables y los más cercanos. Los ajustes son los de la ventana Simulación del portamuestras TEM: `tiltXDirection` es la dirección de la pantalla hacia la que una Inclinación X positiva mueve el haz sobre el cristal (por defecto −29°; el eje de giro está a 90° de ella), `tiltYPlus` la polaridad de Tilt Y, y los límites son ±30° por defecto (un valor orientativo) |
| `Dir.ReachableZoneAxes(maxIndex, tiltX, tiltY, tiltXDirection, tiltYPlus, limitX, limitY, maxResults)` | Los ejes de zona con índices hasta `maxIndex` (1–6) alcanzables dentro de los límites de inclinación, el más cercano primero, en las mismas filas que `HolderTilts` (por defecto 20 resultados) |
| `Dir.StereonetPosition(i1, i2, i3, isPlane, centerU, centerV, centerW, schmidt)` | Posición del polo del plano (i1 i2 i3) (`isPlane` True, por defecto) o de la dirección [i1 i2 i3] del cristal actual en una proyección estereográfica centrada en la dirección [`centerU` `centerV` `centerW`] (por defecto [001]), como `[x, y, ángulo desde el centro, azimut, superior]`. x e y están en el círculo unidad de la proyección (derecha y arriba positivos), ángulos en grados, azimut antihorario desde la derecha (NaN en el centro), superior 1 (lado del observador) o 0 (lado opuesto, en la posición especular). Wulff (conforme) por defecto, Schmidt (equiárea) si `schmidt` es True. Arriba es el eje c proyectado en la figura (el eje b si el centro está a lo largo de c), independiente de la orientación de la ventana principal. El mismo cálculo que la herramienta MCP `stereonet` |

Los ángulos de Euler no son únicos en las posiciones de bloqueo de cardán (θ = 0 o 180°): `GetEuler()` tras `Euler()` reproduce la misma orientación, pero no necesariamente los mismos números. Para guardar y restaurar la orientación con exactitud, use `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()`. La convención completa se describe en [4. Geometría de rotación](../4-rotation-geometry.md).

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
| `CameraLength2` | double | Longitud de cámara (mm) |
| `ExcitationError` | double | Radio de las reflexiones (nm⁻¹): en modo cinemático/de error de excitación, `SpotInfo()` exporta las reflexiones con \|Sg\| dentro de este valor |
| `SkipRendering` | bool | Solo tiene efecto en el modo dinámico (`Calc_Dynamical()`): el cálculo de ondas de Bloch se sigue ejecutando (por lo que `SpotInfo()` es válido), pero no se dibuja ninguna reflexión; las imágenes guardadas mientras tanto no contienen reflexiones. No tiene efecto en el modo cinemático/de error de excitación |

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
| `Foot(x, y)` | Posición (mm) del pie de la perpendicular trazada desde la muestra al detector, medida desde el centro de la imagen; el propio centro de la imagen está en las coordenadas del detector (−x, −y). `Foot(0, 0)` sitúa el pie en el centro de la imagen |

### Inclinación del portamuestras y CBED

| Función | Descripción |
|----------|-------------|
| `SetHolderTiltsInDeg(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | Fija las inclinaciones absolutas X e Y en grados y devuelve el par aplicado. Dirección y polaridad como en Dir.HolderTilts. Con `linkOnly=True` se asigna la orientación actual a esas lecturas sin girar el cristal. `tiltXDirection=-29`, `tiltYPlus=True`, `linkOnly=False` |
| `SetHolderTilts(tiltX, tiltY, tiltXDirection, tiltYPlus, linkOnly)` | La misma operación con todos los ángulos en radianes. `tiltXDirection=-29*math.pi/180` |
| `SetCBED(convergenceMrad, angularStepMrad, thicknessNm, beams, endNm, stepNm, threads, lacbed, guideCircles)` | Fija el semiángulo de convergencia y el paso (mrad), el espesor inicial (nm) y el número de haces. Sin endNm se usa un solo espesor. En una serie, stepNm debe dividir el intervalo exactamente. `beams=64`, `stepNm=1`, `threads=1`, `lacbed=False`, `guideCircles=False` |
| `SimulateCBED()` | Abre la ventana de difracción de electrones y espera al cálculo CBED. Devuelve el número de espesores y muestra el primero. |
| `SelectCBEDThickness(index)` | Muestra el espesor del índice indicado (desde 0) y devuelve su valor en nm. |

CBED · `0 < convergenceMrad ≤ 100` · `0.001 ≤ angularStepMrad ≤ 100` · Píxeles en el diámetro del disco 2–600 · `thicknessNm`, `endNm`, `stepNm` 1–1000 nm · `beams` 1–2048 · `threads` 1–128

### Salida

| Función | Descripción |
|----------|-------------|
| `SaveAsTif(filename)` | TIFF. Guarda el patrón con las superposiciones y los colores de pantalla. Sin nombre de archivo se abre un diálogo. |
| `SaveAsEmf(filename)` | EMF. Guarda el patrón con las superposiciones y los colores de pantalla. Si el nombre de archivo termina en `.svg` o `.pdf`, guarda en SVG o PDF. Sin nombre de archivo se abre un diálogo. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) --> |
| `SaveAsPng(filename)` | Guardar el patrón actual como PNG; omite `filename` para abrir un diálogo |
| `SpotInfo()` | Obtener los datos de reflexiones como cadena CSV. En SAED dinámica, φ es la amplitud compleja en la superficie de salida. En PED, `φ_re` es la raíz cuadrada de la intensidad promediada sobre las orientaciones y `φ_im` es cero. |

Este ejemplo guarda una imagen TIFF del cristal actual para cada espesor de 10, 20 y 30 nm.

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

Controla [Spot ID v2](../11-spot-id-v2.md) desde una macro: cargar una imagen o una lista de puntos, detectar los puntos, buscar orientaciones y recuperar los candidatos, sin tocar la ventana. `FindSpots()` e `Identify()` solo regresan cuando el trabajo ha terminado, así que pueden encadenarse directamente.

### Control de la ventana

`SpotID.Open()` / `SpotID.Close()`

### Fuente de onda

`SpotID.Source_Xray()` / `SpotID.Source_Electron()` / `SpotID.Source_Neutron()`

### Flujo de trabajo

| Función | Descripción |
|---------|-------------|
| `SpotID.LoadFile(filename)` | Cargar un archivo igual que **Archivo > Cargar**: `.csv` se lee como lista de puntos (antes debe haberse cargado una imagen) y cualquier otra extensión como imagen de patrón de difracción (dm3, dm4, mrc, ipa, tif y otros formatos admitidos). Omite `filename` para abrir un diálogo de archivo |
| `SpotID.FindSpots()` | Detectar los puntos de la imagen cargada y ajustarlos, como hace el botón **Detectar & ajustar puntos** <!-- 261105Cl 監査: ボタン名を FormSpotIDV2.resx に合わせた --> |
| `SpotID.Identify()` | Buscar orientaciones que expliquen los puntos detectados, como hace el botón **Identificar reflexiones**, y devolver el número de candidatos. Se prueban los cristales seleccionados en la lista de cristales de la ventana principal. Devuelve 0 sin buscar cuando no hay ninguna imagen cargada, hay menos de dos puntos registrados o no hay ningún cristal seleccionado |
| `SpotID.CandidateList()` | Devolver la lista de orientaciones candidatas como texto CSV |
| `SpotID.SpotList()` | Devolver los puntos observados como texto CSV, con las mismas columnas que el botón **Guardar** de **Información del punto**. Combínalo con `File.SaveText()` para escribir un archivo que `LoadFile()` pueda volver a leer |

`CandidateList()` da, por cada candidato: nombre del cristal, los ángulos de Euler Z-X-Z (grados), los nueve elementos R11–R33 de la matriz de rotación (del sistema del cristal al del laboratorio, aplicada a vectores columna), el residuo cuadrático medio (nm⁻²) y la asignación de los puntos observados a índices *hkl*. Los candidatos vienen ordenados por número de puntos asignados (descendente) y luego por el residuo (ascendente). Los números se escriben en la cultura invariante, así que el separador decimal es siempre un punto.

### Propiedades

| Propiedad | Tipo | Descripción |
|-----------|------|-------------|
| `Energy` | double | Energía del haz (keV para rayos X y electrones, meV para neutrones) |
| `CameraLength` | double | Longitud de cámara (mm) |
| `PixelSizeInMM` | double | Tamaño de píxel (mm). Escribirlo cambia la unidad del tamaño de píxel a mm; leerlo devuelve el valor convertido a mm sin cambiar la unidad <!-- 261105Cl 監査: Macro.cs の Help 文 (I6) --> |
| `PixelSizeInNMinv` | double | Tamaño de píxel (nm⁻¹). Escribirlo cambia la unidad a nm⁻¹; leerlo devuelve el valor convertido a nm⁻¹ sin cambiar la unidad |
| `MaxNumberOfSpots` | int | Número máximo de puntos que `FindSpots()` puede detectar |
| `NearestNeighbor` | int | Separación mínima permitida entre puntos detectados (píxeles) |
| `FittingRange` | double | Radio de la región alrededor de cada punto empleada en el ajuste del pico (píxeles) |
| `AcceptableError` | double | Tolerancia de la diferencia relativa de espaciado *d* al emparejar puntos con reflexiones (%) |
| `IgnoreProhibitedReflections` | bool | Ignorar las reflexiones prohibidas cinemáticamente, que aun así pueden aparecer por difracción múltiple. Siempre `true` para rayos X y neutrones; un valor asignado entonces surte efecto cuando la fuente vuelve a ser de electrones <!-- 261106Cl 作者の決定 I4 --> |
| `MultiGrain` | bool | Buscar varios granos; `False` significa un solo grano |
| `MaxNumberOfGrains` | int | Número máximo de orientaciones de grano buscadas cuando `MultiGrain` es `True` |
| `NumberOfDetectedSpots` | int | Número de puntos detectados (solo lectura) |
| `NumberOfCandidates` | int | Número de candidatos hallados por el último `Identify()` (solo lectura) |

---

## Clase StructureViewer

Controla el visor de estructura desde una macro. `SaveImage()` y `Export3DModel()` abren antes la ventana si es necesario, porque el modelo 3D se construye al mostrarla.

| Función | Descripción |
|---|---|
| `StructureViewer.Open()` | Abrir la ventana del visor de estructura |
| `StructureViewer.Close()` | Cerrar la ventana del visor de estructura |
| `StructureViewer.SaveImage(filename)` | Guardar la vista principal renderizada como PNG, con el tamaño en píxeles del cuadro **Tamaño (An×Al)**; omite `filename` para abrir un diálogo |
| `StructureViewer.Export3DModel(filename, maxSizeInMM, fixedScaleInMMperNm, includeAtoms, includeBonds, includePolyhedra, polyhedraAsEdges, polyEdgeDiaInMM, includeCellEdges, cellEdgeDiaInMM, thickenBondsToMM)` | Exportar la estructura mostrada como modelo 3D, como **Export 3D model (3MF/STL/GLB)...** del menú **Archivo**. La extensión decide el formato (`.stl` monocolor / `.3mf` en color por elemento / `.glb` para visualización en pantalla). GLB conserva la orientación actual e ignora el engrosamiento de los enlaces. Solo `filename` es obligatorio. `maxSizeInMM=80, cellEdgeDiaInMM=2.4, polyEdgeDiaInMM=2.0, thickenBondsToMM=1.2`. La macro usa los valores de impresión. Para igualar el diálogo GLB, indique `cellEdgeDiaInMM=0.6, polyEdgeDiaInMM=0.6`. Con `fixedScaleInMMperNm` > 0 se construyen varios modelos a la misma escala. `filename` debe terminar en `.stl`, `.3mf` o `.glb` (no se abre ningún diálogo). Devuelve una cadena con el número de triángulos y las dimensiones del modelo exportado |

```python
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_60mm.stl', maxSizeInMM=60)
ReciPro.StructureViewer.Export3DModel('D:/print/NaCl_edges.stl', maxSizeInMM=60, polyhedraAsEdges=True)
```

---

## Clases HRTEM / STEM / Potential

Estas tres clases de simulación de imágenes comparten muchos miembros. Para evitar repeticiones, las tablas siguientes utilizan marcadores de posición:

- **`#`** : común a **HRTEM**, **STEM** y **Potential**. Reemplace `#` por `HRTEM`, `STEM` o `Potential` (p. ej. `STEM.Simulate()`, `Potential.AccVol`).
- **`$`** : común únicamente a **HRTEM** y **STEM**. Reemplace `$` por `HRTEM` o `STEM`.
- Los miembros escritos con un nombre de clase explícito (`STEM.…` / `HRTEM.…`) pertenecen solo a esa clase. La clase **Potential** no añade miembros propios; utiliza únicamente los miembros `#`.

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
| `#.NumberOfDiffractedWaves` | Número solicitado de ondas difractadas (de Bloch) |
| `#.ImageWidth` / `#.ImageHeight` | Tamaño de imagen (píxeles) |
| `#.ImageSize(width, height)` | Establecer el tamaño de imagen (píxeles) |
| `#.ImageResolution` | Resolución de imagen (nm/píxel) |
| `STEM.AngularResolution` | Resolución angular del haz convergente (mrad). El valor debe ser positivo y menor que `STEM.ConvergenceAngle`. |
| `STEM.SliceThickness` | Espesor de capa para el cálculo de TDS (nm); solo lo usa el método Por dirección |
| `STEM.Method` | Método de cálculo: `"auto"` (por defecto; `"shared_matrix"` cuando es posible y, si no, `"per_direction"`), `"shared_matrix"` (Matriz común) o `"per_direction"` (Por dirección). Véase [Métodos de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods). Defínalo primero: devuelve `TdsKernel` y `HolzBothSides` a sus valores por defecto cuando el método no puede usarlos (siempre con `"auto"`) |
| `STEM.HolzLayers` | En **Matriz común**, número de zonas de Laue de orden superior incluidas a cada lado de la zona de orden cero, 0–8. Con −1 (valor predeterminado) se elige automáticamente |
| `STEM.ElasticLimit` | En **Matriz común**, ángulo máximo de dispersión elástica (mrad), desde el semiángulo de convergencia hasta 523. Con 0 (valor predeterminado), el límite se elige automáticamente y es mayor si se calculan mapas EDX |
| `STEM.HolzBothSides` | Solo para el método Por dirección. Incluye en la base de haces las zonas de Laue de orden superior a ambos lados de la capa cero (true/false; por defecto true). Los haces candidatos se cierran bajo g → −g y cada par (g, −g) se ordena por la suma de la importancia estimada de sus dos haces; esta ordenación fija el número de haces de cada capa de Laue, hasta aproximadamente el número pedido. Con el mismo número de haces, el cálculo puede tardar más que con la base de un solo lado. false = base de un solo lado (sobre todo el lado de la esfera de Ewald), que en las pruebas dio un TDS demasiado bajo en un pequeño porcentaje incluso con muchos haces. No se guarda |
| `STEM.TdsKernel` | Núcleo de detector del cálculo de TDS: `"default"` (`"momentum"` con Matriz común, `"local"` con Por dirección), `"momentum"` (solo Matriz común; usa los momentos individuales de las dos ondas que interfieren), `"local"` (aproximación local; puede dar una intensidad difusa negativa en un detector de campo claro estrecho) o `"midpoint"` (solo Por dirección, experimental; el anillo del detector se desplaza según el momento medio de cada par de haces). Con parámetros de desplazamiento anisótropos, `"momentum"` usa siempre los tensores de desplazamiento, `"local"` sigue la opción **Usar el tensor de desplazamiento completo en la absorción** y `"midpoint"` usa el valor B en la dirección de cada reflexión. No se guarda |
| `STEM.Threads` | Número máximo de hilos del cálculo STEM (con 0, el valor predeterminado, el límite es el número de procesadores lógicos disponibles). Un valor positivo limita el trabajo en paralelo, por ejemplo cuando otros programas pesados se ejecutan a la vez. El cálculo tarda más, pero la imagen no cambia (salvo errores de redondeo). No se guarda |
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
| `STEM.EdxEnabled` | Activa los mapas EDX de vacantes generadas en cada capa interna. Para obtener también mapas de fotones de rayos X característicos, marque **Series de líneas (Kα, Lα…)** en la ventana STEM. |
| `STEM.GetImageValues(thicknessIndex, defocusIndex)` | Devuelve los valores brutos de la señal STEM mostrada (Elástico &TDS, Elástico, TDS o el mapa EDX seleccionado) del último cálculo en un vector `double[]` ordenado por filas (ancho × alto elementos, con la fila 0 arriba), antes de la normalización y el desenfoque de la visualización. En Elástico &TDS, Elástico y TDS, los valores representan la fracción de electrones incidentes que llega al detector. `thicknessIndex` y `defocusIndex` (desde 0) siguen el orden de las imágenes en serie. Omítalos para una sola imagen |
| `STEM.BasisSummary()` | Devuelve un resumen de la base de haces del último cálculo STEM (la imagen que lee `STEM.GetImageValues`): número de haces (y número solicitado), eje de zona y su desviación respecto del haz incidente, haces de cada capa l de zona de Laue con su rango en el plano, haces elásticos centrados en el anillo del detector, anillo HOLZ más bajo dentro del detector con el número de haces de su banda en la base, y opciones usadas. Para Matriz común: el número de direcciones de incidencia, el número y la dimensión de las matrices resueltas, el límite de dispersión elástica, las zonas de Laue, el anillo de la primera zona de Laue y el núcleo de TDS |
| `HRTEM.GetImageValues(thicknessIndex, defocusIndex)` | Devuelve los valores brutos de la última imagen HRTEM en un vector `double[]` ordenado por filas (ancho × alto elementos, con la fila 0 arriba), antes de la normalización de la visualización y el desenfoque. La intensidad del haz incidente se toma como 1. `thicknessIndex` y `defocusIndex` (desde 0) siguen el orden de la serie de imágenes. Omítalos para una sola imagen. La llamada falla si el último cálculo del simulador de imágenes no era de HRTEM o no terminó |
| `STEM.RunInfo()`, `HRTEM.RunInfo()` | Devuelve como texto en inglés las condiciones del último cálculo STEM o HRTEM: cristal (con un identificador de su estructura), tensión, número de haces solicitado y real (para Matriz común, el mayor número de haces en una matriz), óptica, espesores y valores de desenfoque, orientación del cristal, modelos de factores de dispersión y de absorción, método de resolución y los ajustes del modelo distintos del valor por defecto. Son las condiciones usadas en ese cálculo, no las actuales; la llamada falla si el último cálculo fue del otro tipo o no terminó. |

### Guardar imagen

| Propiedad / Función | Descripción |
|---------------------|-------------|
| `#.SaveImageAsPng(filename)` | Guardar como PNG (diálogo si se omite filename) |
| `#.SaveImageAsTif(filename)` | Guardar como TIFF (diálogo si se omite filename) |
| `#.SaveImageAsEmf(filename)` | Con un nombre de archivo se guarda en EMF. Se añade `.emf` si falta, incluso detrás de `.svg` o `.pdf`. Omita el nombre para elegir EMF, SVG o PDF en el diálogo. |
| `#.SaveIndividually` | En modo serie, guardar cada imagen por separado (true/false) |
| `#.OverprintSymbols` | Sobreimprimir celda elemental / etiquetas / barra de escala en las imágenes guardadas (true/false) |

---

## Funciones globales

| Función | Descripción |
|----------|-------------|
| `ReciPro.ApiVersion` | Versión de la API de macros (int). `ReciPro.ApiVersion >= 1` → `CrystalList.SelectByName`. `ReciPro.ApiVersion >= 2` → `DifSim.SimulateCBED`, TIFF, EMF. `ReciPro.ApiVersion >= 3` → `Dir.StereonetPosition`, `Crystal.ElectronTrajectoryStatistics` |
| `ReciPro.Sleep(ms)` | Esperar el número de milisegundos especificado. Se llama como `ReciPro.Sleep(ms)` <!-- 261105Cl 監査: エディタの関数表にも出るようになった (41cb5a7b) --> |

---

## Véase también

- [20. Macro](index.md)
- [20.2. Ejemplos](2-examples.md)
