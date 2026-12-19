---
title: Cálculos desde asistentes de IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Cálculos desde asistentes de IA (MCP) — Vista previa

`ReciPro.exe --mcp` inicia ReciPro como **servidor MCP** (Model Context Protocol, el estándar abierto con el que los asistentes de IA llaman a herramientas externas). Una vez registrado, un asistente como **Claude Code**, **Claude Desktop** o **Codex** puede ejecutar los cálculos de ReciPro por usted y mostrar los resultados en el chat.

- No es necesario tener abierta la ventana de ReciPro. El asistente inicia su propio proceso de ReciPro (sin ventana) y lo cierra al terminar la sesión.
- Es una **vista previa**. Abarca estructuras cristalinas y su geometría, la indexación de patrones de puntos, los ángulos de un portamuestras de doble inclinación, la difracción de polvo y los cálculos de **SAED, CBED, STEM (BF, ABF, ADF) y HRTEM** (método de ondas de Bloch), para los cristales de la base de datos **AMCSD** incluida (unos 22 000 registros) y para **sus propios archivos CIF**. Las herramientas figuran en la tabla de abajo.

---

## Ejemplo

Pida al asistente con palabras normales, por ejemplo:

> Muestra el patrón SAED dinámico del cuarzo a lo largo de [0001] a 200 kV y cómo cambian las intensidades con el espesor de 10 a 200 nm.

El asistente busca el cristal, inicia el cálculo, espera a que termine y muestra dos figuras y un resumen. El cálculo en sí tarda alrededor de un segundo.

![Patrón SAED del cuarzo a lo largo de [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensidades frente al espesor](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Las reflexiones cuyas intensidades coinciden en todos los espesores (equivalentes por simetría) se dibujan como una sola curva; la etiqueta indica cuántas la comparten (p. ej. ×6).
- La intensidad es |ψg|² en la cara de salida para una onda incidente de amplitud unidad. No está normalizada por espesor.
- El asistente también transmite **notas (notes)**: qué registro y condiciones se usaron y qué valores por defecto se completaron. Para el cuarzo, por ejemplo, se usa la forma dextrógira salvo que pida cuarzo levógiro.

---

## Registrar ReciPro en un asistente

### Registro desde la ventana

Cierre el asistente. En ReciPro, abra **Opciones → Integración con IA (MCP)…** o ejecute `ReciPro.exe --mcp-setup`. Elija **Registrar**, compruebe las rutas y pulse **Aplicar**. Reinicie el asistente. Si mueve ReciPro, elija **Actualizar**. Para eliminar un registro sin ajustes adicionales, elija **Quitar**.

### Registro manual

Registre una vez la ruta de `ReciPro.exe` con el argumento `--mcp`. Con el instalador (MSI) la ruta es

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Con el ZIP portátil, use la carpeta donde lo extrajo. Si esa carpeta está en OneDrive (por ejemplo, en el Escritorio), haga clic con el botón derecho en ella y elija **Mantenerlo siempre en este dispositivo**. De lo contrario, la base de datos de cristales incluida puede quedar solo en línea, y la primera búsqueda de un cristal puede esperar la descarga o fallar.

### Claude Code

En PowerShell:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

En PowerShell:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Abra **Settings → Developer → Edit Config** y añada ReciPro en `mcpServers` de `claude_desktop_config.json` (sustituya `<you>` por su nombre de usuario; en JSON las barras invertidas se duplican). Reinicie Claude Desktop.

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

Otros clientes MCP funcionan igual: el comando es `ReciPro.exe` y el único argumento es `--mcp` (transporte stdio).

---

## Qué puede llamar el asistente

| Herramienta | Qué hace |
|-------------|----------|
| `resolve_crystal` | Busca un cristal y devuelve un `crystal_id`: los cristales estándar por nombre (inglés o japonés, p. ej. "quartz", "石英") y toda la base de datos AMCSD incluida (unos 22 000 registros) por nombre de mineral en inglés ("corundum"), fórmula química ("Mg2SiO4") o número de registro ("amcsd:0000501"). |
| `search_crystals` | Cuenta y enumera los registros de la base de datos AMCSD incluida que cumplen las condiciones dadas: elementos de la fórmula química (todos, al menos uno, ninguno, solo estos), parte del nombre del mineral, grupo espacial o sistema cristalino, temperatura y presión del estudio, y un grupo determinado a partir de las coordenadas atómicas (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄, o un átomo central con un número dado de vecinos dentro de una distancia). Para un grupo predefinido también puede pedir si está aislado o comparte oxígeno con otros (p. ej. PO₄ frente a P₂O₇) y, para SiO₄, la clase de silicato (nesosilicato, sorosilicato, ciclosilicato, inosilicato, filosilicato, tectosilicato) según la topología de la red de Si y Al tetraédrico (o solo de Si); esta clase geométrica puede diferir de las clasificaciones habituales, como la de Strunz. También puede filtrar por palabras de la referencia (autores, revista, título), el año de publicación, el número de elementos, los parámetros de celda (con una tolerancia, opcionalmente en cualquier orden de ejes) y la densidad, y por espaciados d comparados con las líneas fuertes almacenadas (primero las mejores coincidencias); `one_per_name` deja un registro por nombre. Devuelve el número de registros y de nombres distintos (no el número de especies minerales), p. ej. para «¿cuántos carbonatos hay en la base de datos?»; con `limit` = 0 solo da los recuentos. Para calcular, pase un registro a `resolve_crystal`. Responde en la misma llamada; la primera búsqueda con un grupo tarda unos segundos. |
| `import_input` | Lee una estructura cristalina de un archivo CIF de su ordenador (ruta completa) y devuelve un `crystal_id` para las demás herramientas. Lo que devuelve sobre el cristal depende del ajuste de privacidad de abajo. |
| `list_imported_crystals` | Enumera los cristales leídos de sus propios archivos, también en sesiones anteriores, con sus `crystal_id` (lo que muestra sigue el ajuste de privacidad de abajo). |
| `forget_imported_crystal` | Borra la copia de uno de esos cristales que ReciPro guarda para sesiones posteriores. Los resultados ya calculados se conservan. |
| `crystal_structure` | Devuelve la celda unidad, el grupo espacial y las posiciones atómicas (coordenadas, ocupación, letra de Wyckoff, simetría del sitio, parámetros de desplazamiento), y guarda la estructura en un archivo CIF. |
| `crystal_geometry` | Para planos (hkl) y direcciones [uvw]: distancias interplanares, ángulos de Bragg, reflexiones prohibidas, planos y direcciones equivalentes, factores de estructura (electrones y rayos X), los ángulos entre ellos y ejes de zona. Los cristales descritos con ejes hexagonales (a = b, γ = 120°) también aceptan cuatro índices. Responde al instante. |
| `index_spot_pattern` | Indexa un patrón de puntos medido y ordena las fases candidatas: a partir de las distancias interplanares de dos puntos y el ángulo entre ellos, devuelve para cada cristal los ejes de zona e índices candidatos con una puntuación, y ordena los cristales por ajuste geométrico. Responde al instante. |
| `holder_tilt` | Guía del portamuestras de doble inclinación: a partir de dos reflexiones del patrón actual con índices conocidos y sus direcciones en la pantalla (o la matriz de rotación de `simulate_saed`) y las inclinaciones actuales, devuelve el Tilt X y el Tilt Y que llevan un eje de zona objetivo (y sus ejes equivalentes) a lo largo del haz, cada uno con hasta dos reflexiones de control y dónde deben aparecer, para confirmar la llegada; sin objetivos, los ejes de zona de índices bajos alcanzables, el más cercano primero. Los ajustes siguen la ventana Simulación del portamuestras TEM. Responde al instante. |
| `powder_pattern` | Picos de difracción de polvo (policristal) para rayos X (una línea característica como CuKa1, una energía o una longitud de onda), neutrones o electrones: espaciado d, 2θ, intensidad relativa, multiplicidad y las reflexiones de cada pico, en un intervalo de 2θ o de d. Intensidades cinemáticas con el factor de Lorentz-polarización y la dispersión anómala para rayos X. Para cristales de archivos del usuario, solo posiciones, índices y multiplicidades salvo que se permita todo. Responde al instante. |
| `stereonet` | Proyección estereográfica (red estereográfica). Proyecta los polos de planos (hkl) y las direcciones [uvw] en una red de Wulff (conforme, por defecto) o de Schmidt (equiárea) y devuelve la figura y las coordenadas. Se eligen el centro (una dirección o una normal de plano; por defecto [001]) y qué queda arriba (por defecto, el eje c proyectado en la figura, o el eje b si el centro está a lo largo de c). Puede añadir los planos y direcciones equivalentes, dibujar todos los planos (o direcciones) hasta un límite de índice como proyección estándar, dibujar círculos de zona (en ellos están los planos de la zona) y trazas de planos, y mostrar los polos del hemisferio opuesto (símbolos huecos). Devuelve también los ángulos entre los polos pedidos. Los cristales hexagonales usan y muestran la notación de cuatro índices. Responde al instante. |
| `kikuchi_map` | Mapa de Kikuchi alrededor de un eje de zona. Dibuja las bandas de Kikuchi (pares de líneas ±g, de ancho 2θ_B) y los ejes de zona cercanos en una vista gnomónica (las trazas de los planos son rectas y los bordes de las bandas, curvos) de hasta 40° del centro al punto medio de cada lado, y devuelve la figura, la geometría de bandas y ejes de zona, y la matriz de rotación que acepta `holder_tilt`. Para cada eje de zona da el ángulo y la dirección desde el centro y, si comparte un plano con el centro, la banda a lo largo de la cual inclinar. Las bandas se eligen por el factor de estructura cinemático (o solo por la red y el grupo espacial); el contraste claro y oscuro de las bandas reales (dinámico) no se calcula. Los cristales hexagonales usan la notación de cuatro índices. Responde al instante. |
| `electron_trajectory` | Trayectorias de electrones en un SEM (Monte Carlo, el mismo modelo que la ventana de trayectorias de electrones). Envía electrones (por defecto 5.000) a una muestra plana y gruesa con la composición y densidad del cristal, a 5–30 kV (por defecto 20) y con una inclinación de 0–80° (por defecto 0), y devuelve la profundidad de penetración (punto más profundo de cada electrón), la profundidad y extensión lateral de la pérdida de energía (el volumen de interacción) y los electrones retrodispersados (coeficiente con intervalo del 95 %, energías, profundidad alcanzada), cada uno en los puntos del 50, 90 y 95 %, con una figura de las trayectorias y el alcance de Kanaya–Okayama para comparar. Muestreo aleatorio: los valores cambian ligeramente entre ejecuciones. Responde al instante (alrededor de un segundo). |
| `simulate_saed` | Inicia un cálculo SAED dinámico: eje de zona (tres o cuatro índices, p. ej. [0001]), tensión de aceleración (por defecto 200 kV), número de haces (por defecto 240) y un espesor o una serie (inicio, fin, paso; hasta 1001 puntos). Con `model` = `kinematical`, da en su lugar el cuadrado de los factores de estructura de las reflexiones de la zona de Laue de orden cero (sin dependencia del espesor). |
| `simulate_cbed` | Inicia un cálculo CBED dinámico (método de ondas de Bloch, una solución por dirección incidente): eje de zona, tensión de aceleración, semiángulo de convergencia (por defecto 6 mrad), paso angular de los píxeles del disco (por defecto 0,1 mrad), número de haces (por defecto 64) y un espesor o una serie (hasta 41 puntos). Devuelve el patrón, el disco 000 en cada espesor y todos los discos como números. |
| `simulate_stem` | Inicia un cálculo de imagen STEM (método de ondas de Bloch, dispersión elástica más dispersión difusa térmica) con un detector BF, ABF, LAADF o HAADF (`detector`: 0–5, 12–24, 26–60, 80–250 mrad) o con ángulos cualesquiera (`detector_mrad`). El espesor y el desenfoque pueden ser cada uno una serie, de modo que un mapa espesor–desenfoque es un solo cálculo; se pueden indicar Cs, Cc con la dispersión de energía y el tamaño de la fuente. Los valores por defecto forman un preajuste con nombre (stem-261219): HAADF, convergencia 25 mrad, una sonda corregida ideal, 20 nm y un campo de 2 nm a 0,01 nm por píxel. La intensidad es la fracción de electrones incidentes que llega al detector; para BF y ABF también se da el valor sin muestra (vacío). Los registros sin parámetros de desplazamiento se rechazan cuando todo el detector queda fuera del cono de la sonda (LAADF y HAADF con la convergencia por defecto); en los demás casos se calculan como red estática, con una nota. `method` elige el [método de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods): `auto` (por defecto), `shared_matrix` (con `elastic_limit_mrad`, hasta 250, y `holz_layers`) o `per_direction` (con `beams`, 80 por defecto). |
| `simulate_hrtem` | Inicia un cálculo de imagen HRTEM (onda de salida por el método de ondas de Bloch y luego la lente objetivo: aberración esférica, desenfoque, apertura objetivo y coherencia parcial; el mismo cálculo que la ventana HRTEM). Los valores por defecto forman un preset con nombre (hrtem-261211, basado en los valores ópticos por defecto de la ventana): Cs 1 mm, Cc 1,4 mm, dispersión de energía 0,8 eV, apertura objetivo 12 mrad, desenfoque de Scherzer, 80 haces, 20 nm y un campo de 2 nm con 0,01 nm por píxel. El espesor y el desenfoque son cada uno un valor o una serie, de modo que un mapa espesor-desenfoque (hasta 64 imágenes) es una sola llamada. También devuelve el desenfoque de Scherzer, la resolución puntual y el límite de información. La intensidad es relativa al haz incidente (1). |
| `job_status` | Informa del progreso de un cálculo. |
| `job_list` | Enumera los cálculos guardados en este equipo, del más reciente al más antiguo, incluidos los de sesiones anteriores, o solo los que están en cola o en curso. Para ver la página siguiente, indique en `offset` el número de cálculos ya mostrados. |
| `job_cancel` | Cancela un cálculo. |
| `job_result` | Devuelve las figuras, el resumen y la tabla de un cálculo terminado. |
| `show_result` | Abre un cálculo terminado (SAED, CBED, STEM, HRTEM) en una ventana de ReciPro con su cristal, orientación y condiciones, para que pueda verlo y seguir allí. El HRTEM se calcula de inmediato; el STEM espera a que pulse Simulate; en el CBED solo se transfieren el cristal y la orientación. Los ajustes que el cálculo no fija conservan sus últimos valores; si la ventana no puede tomar un valor exactamente, lo avisa. |

Conserve el `job_id`. Los cálculos en cola y en curso continúan en un proceso independiente tras una desconexión normal. Al volver a conectarse con la misma carpeta de resultados, use ese ID con `job_status`, `job_cancel` o `job_result`. Se aplica la `return_policy` vigente en cada consulta. Si el cliente también termina el proceso de cálculo o se reinicia el equipo, repita el cálculo. Si ya no tiene el ID, pida al asistente la lista de cálculos (`job_list`). SAED y HRTEM se ejecutan en una cola y CBED y STEM en otra, con un solo cálculo a la vez en cada una, de modo que un cálculo STEM largo no retrasa un patrón SAED. Un cálculo en cola indica a cuál está esperando, y usted puede cancelar ese cálculo.

**Cristales**: los cristales estándar cuarzo (dextrógiro por defecto; levógiro a petición) y silicio, y cada registro de la base de datos AMCSD incluida. Cuando una fase tiene muchos registros, ReciPro recomienda uno (una estructura medida cerca de las condiciones ambiente, o de la temperatura o presión indicadas, con parámetros de desplazamiento) y enumera los demás; una fórmula con varias fases, como SiO2, da un candidato por fase para elegir. Cada respuesta incluye el registro (número AMCSD), la referencia bibliográfica y las condiciones. Si un registro no tiene parámetros de desplazamiento (factores de Debye–Waller), se indica que se usa B = 0. Los cristales propios se leen de archivos CIF con `import_input` (véase abajo).

Una entrada errónea no se adivina: un eje de zona no válido, un plano «hacia arriba» fuera de la zona o una serie de espesores cuyo paso no divide el intervalo vuelve como un error con el campo y una sugerencia, y el asistente puede corregirlo.

---

## Cristales propios (CIF) y privacidad

Indique al asistente la ruta completa de un archivo CIF, por ejemplo:

> Lee C:\Users\me\Desktop\sample.cif y muestra su patrón SAED a lo largo de [110].

`import_input` lee el archivo y devuelve un `crystal_id` que aceptan todos los cálculos. No se leen rutas de red. Si el archivo tiene varios bloques de datos, se usa el que tiene la celda y los sitios atómicos, o usted indica cuál. Las cargas de los tipos atómicos (como Fe3+) no se usan: todos los átomos se calculan como neutros.

ReciPro guarda una copia del bloque de datos leído en `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`, de modo que el `crystal_id` también funciona en sesiones posteriores, aunque el archivo se haya movido. Pida al asistente que los enumere (`list_imported_crystals`) o que olvide uno (`forget_imported_crystal`); al borrar la carpeta se olvidan todos.

Los resultados calculados a partir de sus propios archivos son **privados**: ReciPro los guarda en su ordenador y devuelve al asistente solo lo que permite el ajuste. El ajuste es `return_policy` en `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (cree el archivo si no existe). El asistente no puede cambiarlo.

| `return_policy` | Lo que recibe el asistente sobre sus propios cristales |
|------|--------------|
| `by_origin` (por defecto) | Fórmula, grupo espacial y celda, y las condiciones y tamaños de los cálculos. No las coordenadas atómicas, figuras, tablas ni intensidades. También se devuelve la geometría que fijan la celda y el grupo espacial (`crystal_geometry` sin factores de estructura, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` sin figura ni intensidades, `powder_pattern` sin intensidades). También se devuelven los valores de `electron_trajectory`, que dependen solo de la composición y la densidad. |
| `strict` | Solo el `crystal_id`, el número de sitios atómicos, si hay parámetros de desplazamiento y los códigos de las notas. |
| `all` | Todo, como para los cristales públicos. |

```json
{ "return_policy": "strict" }
```

Con cualquier ajuste, los archivos de cada cálculo se guardan en la carpeta de resultados de abajo, para que pueda abrirlos usted mismo.

Si falla un cálculo de su propio archivo, el asistente recibe solo el código del error (salvo con el ajuste `all`); el mensaje completo está en `error.json`, en la carpeta del trabajo. Si `settings.json` no se puede leer o tiene un valor desconocido, se usa `strict`.

---

## Dónde se guardan los resultados

Cada cálculo se guarda en su ordenador en

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| Archivo | Contenido |
|---------|-----------|
| `pattern.png` | Patrón de difracción en el último espesor de la serie |
| `thickness_curves.png` | Intensidades frente al espesor |
| `reflections.csv` | Cada reflexión en cada espesor: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, espesor, intensidad |
| `bright_field.png` | CBED: el disco 000 (campo claro) en cada espesor |
| `disks.csv`, `disks.npy` | CBED: intensidades promediadas en cada disco, para todos los discos y espesores; todos los píxeles de los discos como matriz NumPy |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png`; `stem.png` para otros ángulos), `components.png` | STEM: la imagen en cada espesor y desenfoque, con una escala de intensidad común; partes total, elástica y TDS |
| `haadf.npy` (con el mismo criterio), `series.csv` | STEM: las imágenes como matriz NumPy; media, mínimo, máximo, contraste y fracción TDS en cada espesor y desenfoque |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: las imágenes (si varían el espesor y el desenfoque: filas espesores, columnas desenfoques); las imágenes como matriz NumPy [espesor, desenfoque, fila, columna]; media, mínimo, máximo y contraste de cada imagen |
| `show_*.cif`, `show_*.mcr` | Escritos por `show_result`: el cristal y la macro que prepara la ventana de ReciPro |
| `manifest.json` | Registro del cálculo: versión de ReciPro, biblioteca nativa, condiciones solicitadas y utilizadas, definiciones de las magnitudes y los hash de los archivos |

---

## Notas

- **Qué se envía a la IA**: las figuras, resúmenes y tablas que devuelve ReciPro pasan al modelo del asistente, que normalmente funciona en la nube. Para los resultados calculados a partir de sus propios archivos, lo que se devuelve depende del ajuste de privacidad (véase arriba).
- **Actualizaciones**: el asistente siempre inicia el `ReciPro.exe` de la ruta registrada; tras actualizar ReciPro, la siguiente sesión usa la nueva versión. Cierre la sesión del asistente antes de actualizar, ya que el archivo puede estar en uso. Si mueve la carpeta portátil, registre la nueva ruta.
- Los cálculos se ejecutan de uno en uno con una prioridad de proceso inferior a la normal, para que el ordenador siga respondiendo.
- Para comprobar el registro, pida al asistente que liste las herramientas de `recipro`. Si no consigue iniciar ReciPro, compruebe primero la ruta; los mensajes de ReciPro aparecen en el registro MCP del cliente (stderr).

---

## Véase también

- [20. Macro](index.md)
- [20.3. Control externo (línea de comandos y canalización con nombre)](3-external-control.md)
- [7.1. Simulación SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulación CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. Simulación STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Apéndice A3.1. Cálculo dinámico](../appendix/a3-bloch-wave/calculation.md)
