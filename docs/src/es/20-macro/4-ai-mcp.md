---
title: Uso de ReciPro con asistentes de IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Uso de ReciPro con asistentes de IA (MCP) — Versión preliminar

Si registra ReciPro en un **asistente de IA** como Claude o ChatGPT, podrá buscar cristales y calcular patrones de difracción e imágenes de microscopía electrónica con solo pedirlo en el chat. No hace falta aprender comandos ni macros. Pruebe con esta petición.

> Usa ReciPro para calcular por teoría dinámica el patrón SAED del cuarzo a lo largo de [0001] a 200 kV para espesores de 10 a 200 nm en pasos de 10 nm. Muéstrame el patrón a 200 nm y cómo varían las intensidades con el espesor.

![Patrón SAED del cuarzo a lo largo de [0001] para un espesor de 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensidades difractadas del cuarzo en función del espesor](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

Primero, [registre ReciPro](#register) en el asistente de IA que vaya a utilizar. A partir de ese momento, el asistente iniciará ReciPro en segundo plano y ya no tendrá que mantenerlo abierto. Indique el cristal y las condiciones en el chat, ya que el asistente no hereda el cristal ni la orientación de las ventanas de ReciPro que ya estén abiertas.

!!! warning "Si trabaja con datos inéditos"
    Los cálculos se ejecutan en su equipo, pero tanto lo que escribe en el chat como lo que ReciPro devuelve al asistente de IA suelen enviarse a la nube. Por defecto, ReciPro no envía al asistente las coordenadas atómicas, las figuras ni las intensidades obtenidas de sus propios archivos CIF. Aun así, el asistente puede acceder a esos datos si lee los archivos directamente o a través de la salida de una macro que usted haya autorizado. Véase [Uso de cristales propios](#own-crystals).

!!! note "¿Qué es MCP?"
    El Model Context Protocol (MCP) es un estándar abierto que permite a los asistentes de IA utilizar funciones de otros programas. La integración de MCP en ReciPro está en fase preliminar. Tanto las funciones disponibles como la forma de usarlas pueden cambiar.

---

## Asistentes de IA compatibles

Puede utilizar las siguientes aplicaciones si están instaladas en el mismo equipo Windows que ReciPro.

| Nombre en ReciPro | Aplicaciones |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop y Claude Code (versión para terminal y extensión de VS Code). Si se detectan ambos, se registran a la vez. |
| **ChatGPT/Codex** | La aplicación de escritorio de ChatGPT y Codex (versión para terminal y extensión para el IDE). En la aplicación de escritorio de ChatGPT, seleccione **Codex** y elija **This computer** en **Work in**. Es posible que un chat normal no pueda llamar a ReciPro. |
| **Google Antigravity** | La aplicación, el IDE y la versión para terminal de Antigravity. |

Los asistentes que se ejecutan en un navegador web o en un teléfono móvil no pueden usar ReciPro de esta forma. Si utiliza otro asistente capaz de iniciar un servidor MCP en su equipo, puede [registrar ReciPro a mano](#manual).

---

## Registro desde ReciPro {#register}

1. En ReciPro, abra **Opciones → Integración con IA (MCP)…**.
2. Cierre el asistente de IA que desee utilizar.
3. Pulse **Registrar** junto al nombre de ese asistente. ReciPro actualiza de inmediato el archivo de configuración. En **Cambios** puede ver qué archivos y qué líneas se han modificado. ReciPro guarda una copia de seguridad de cada archivo de configuración existente en su misma carpeta.
4. Vuelva a abrir el asistente de IA.

![Ventana de integración con IA](../../assets/mcp/setup-es.png){ width="530" }

### Cómo comprobar el registro

Haga la siguiente pregunta al asistente. Si le pide permiso para usar una herramienta, compruebe que pertenece a ReciPro y autorice su uso.

> Usa ReciPro para decirme cuál es la distancia interplanar de (101) en el cuarzo y cuál es el número AMCSD del cristal que has usado.

Para el cuarzo de referencia se espera una distancia interplanar de unos 3,34 Å y el número AMCSD 0006362. Si el chat muestra las llamadas a herramientas, compruebe que `resolve_crystal` y `crystal_geometry` de ReciPro se ejecutaron correctamente. El asistente podría conocer ambos valores sin consultar ReciPro.

??? info "Cómo actualizar o quitar el registro e interpretar los estados de la ventana"

    - **Tras actualizar ReciPro**, si `ReciPro.exe` sigue en la misma ruta, no es necesario repetir el registro. Si movió la carpeta de la versión portátil (ZIP) o extrajo una versión nueva en otra carpeta, abra esta ventana desde la copia de ReciPro que quiera usar. Cierre el asistente de IA, pulse **Actualizar** y vuelva a iniciarlo.
    - **Para quitar el registro**, cierre el asistente de IA y pulse **Quitar**. Se conservan los resultados, los cristales importados y los permisos de las macros.
    - **Sin configuración**. Inicie el asistente de IA una vez y vuelva a abrir esta ventana.
    - **Registrado en parte**. ReciPro solo está registrado en una de las dos aplicaciones, Claude Desktop o Claude Code. En **Cambios** puede consultar el estado de cada una.
    - **Nombre en uso**. En la configuración del asistente ya existe otro registro llamado `recipro`. Revise esa entrada. ReciPro la deja intacta.
    - **Varios archivos de configuración**. ReciPro ha encontrado varios archivos de configuración de Claude Desktop. Abra el que utiliza realmente Claude Desktop y [registre ReciPro a mano](#manual).
    - **No se puede editar con seguridad**. Compruebe la ubicación, el formato y los permisos del archivo de configuración. En este estado, ReciPro no modifica la configuración.

---

## Qué puede hacer y cómo pedirlo

| Tarea | Ejemplo de petición |
|------|----------|
| Buscar un cristal | Busca una estructura de forsterita medida a temperatura y presión ambientes. ¿Incluye parámetros de desplazamiento? |
| | ¿Cuántos registros de la AMCSD contienen grupos CO₃? |
| Distancias interplanares, ángulos y factores de estructura | ¿Cuáles son las distancias interplanares de (111) y (220) en el silicio y el ángulo entre las normales a esos planos? |
| | Compara los factores de estructura para electrones de las reflexiones 111, 220 y 222 del silicio. |
| Indexar un patrón de difracción experimental | En un patrón de difracción de electrones de silicio hay dos puntos con distancias interplanares de 3,14 Å y 1,92 Å que forman un ángulo de 90° con vértice en el haz directo. ¿Qué ejes de zona e índices son posibles? |
| Inclinar el portamuestras | Primero simula un patrón SAED de silicio [001]. Toma esa orientación como actual con ambas inclinaciones a 0°. ¿Cómo ajusto el portamuestras de doble inclinación para alinear [103] con el haz? |
| Picos de difracción de polvo | Enumera los picos de difracción de rayos X de polvo de cuarzo (Cu Kα1) para 2θ entre 20 y 60°. |
| Dibujar un estereograma | Dibuja un estereograma del silicio centrado en [001] con los polos de {111} y {110}. |
| Dibujar un mapa de Kikuchi | Dibuja un mapa de Kikuchi en torno a [110] del silicio a 200 kV y marca los ejes de zona cercanos. |
| Patrones de difracción de electrones (SAED, CBED) | Calcula el patrón CBED del silicio [110] a 200 kV, con un semiángulo de convergencia de 3 mrad y un espesor de 100 nm. |
| Imágenes STEM | Calcula imágenes HAADF y BF del silicio [110] a 200 kV, con un semiángulo de convergencia de 25 mrad y espesores de 10 a 40 nm en pasos de 10 nm. |
| Imágenes HRTEM | Muéstrame imágenes HRTEM del silicio [110] de 20 nm de espesor a 200 kV para desenfoques de −80 a −40 nm en pasos de 10 nm. |
| Patrones EBSD | Calcula el patrón EBSD del silicio a 20 kV con la muestra inclinada 70° hacia el detector, (001) como superficie y [100] apuntando pendiente abajo. |
| Penetración de los electrones en un SEM | ¿Hasta qué profundidad penetran los electrones de un haz de 15 kV que incide perpendicularmente sobre la superficie del cuarzo? |
| Continuar en las ventanas de ReciPro | Abre el simulador STEM de ReciPro con los ajustes usados para esa imagen STEM. |

También puede utilizar [sus propios archivos CIF](#own-crystals) y [sus propias macros](#own-macros).

### Condiciones de cálculo

- Conviene indicar desde el principio las condiciones importantes, como el voltaje de aceleración, el espesor y el semiángulo de convergencia. Si omite alguna, se usará el valor predeterminado de ReciPro o el que elija el asistente.
- ReciPro devuelve un resumen de las condiciones de cálculo y **notas** sobre los valores predeterminados y las limitaciones. Cuando el asistente busca el cristal, también puede consultar su ficha. Si faltan estos datos en el chat, pida «Muéstrame las condiciones, la ficha del cristal y las notas de este cálculo».
- Puede usar los cristales de referencia (cuarzo y silicio), unos 22 000 registros de la base de datos de estructuras cristalinas **AMCSD** incluida en ReciPro y sus propios archivos CIF. Si necesita una estructura concreta, indique su número AMCSD, grupo espacial, temperatura o presión.

??? info "Selección de registros y parámetros de desplazamiento"

    - Al comparar registros de una misma fase, ReciPro tiene en cuenta si la estructura se midió o se obtuvo mediante un modelo, la proximidad de la temperatura y la presión a las solicitadas y la disponibilidad de parámetros de desplazamiento. Por defecto busca condiciones ambientales. Para ordenar los registros, sustituye los valores que falten por 298 K y 0 GPa. Por defecto devuelve hasta cinco candidatos. Si pide un cristal de referencia por su nombre, este tiene prioridad.
    - «Quartz» corresponde al cuarzo dextrógiro (AMCSD 0006362). Para la forma levógira, pida «left-handed quartz». El cristal de referencia «silicon» combina la estructura de la ficha AMCSD 0012843 con el parámetro de desplazamiento isótropo B = 0,4691 Å² a 293 K de Flensburg y Stewart (1999). Si solicita directamente AMCSD 0012843, no se añade este valor de B.
    - Los parámetros de desplazamiento se usan para calcular la atenuación de las intensidades difractadas por vibración térmica y la dispersión térmica difusa. En los sitios sin datos, ReciPro usa B = 0 (0,5 Å² en EBSD) y lo indica en una nota. Si ningún sitio ocupado tiene un parámetro de desplazamiento positivo, no se pueden calcular imágenes STEM para detectores cuyo semiángulo interior sea igual o superior al semiángulo de convergencia, como los HAADF. Para ángulos interiores menores, ReciPro calcula una imagen de red estática sin dispersión térmica difusa.

### Cálculos largos

Según las condiciones, los cálculos STEM, CBED y EBSD pueden tardar varios minutos o más. El `job_id` que recibe al principio identifica el cálculo solicitado. Si no aparece el resultado, pida «Espera a que termine este cálculo y muéstrame los resultados y las notas». El identificador le permite recuperar los resultados más adelante. El cálculo continúa aunque cierre el chat. Después puede pedir «Enumera los cálculos que ha hecho ReciPro hoy» o «Cancela ese cálculo». Al reiniciar el equipo se interrumpen los cálculos pendientes de finalizar.

### Uso cuantitativo de los resultados {#quantitative}

- Los niveles de gris y los tamaños de los puntos se ajustan para facilitar la lectura de las figuras. Para comparar intensidades, use los datos numéricos (archivos CSV y matrices de NumPy) de la [carpeta de resultados](#files).
- Varíe un ajuste cada vez y compruebe si los cambios en las intensidades de interés son suficientemente pequeños para su aplicación. En STEM, mantenga fijo el método y reduzca el paso angular. Después varíe el límite de dispersión elástica y el número de capas HOLZ si usa **Matriz común**, o el número de haces difractados si usa **Por dirección** (véase [Precisión y límites de STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Compruebe que la estructura cristalina y los parámetros de desplazamiento sean adecuados para su muestra.

??? info "Definición de las intensidades"

    | Cálculo | Intensidad |
    |------|------|
    | SAED (dinámica) | Intensidad \|ψ~g~\|² de cada onda difractada en la superficie de salida para una onda incidente de amplitud 1. No se normaliza por separado para cada espesor. |
    | SAED (cinemática) | Cuadrado del módulo del factor de estructura para electrones, \|F~g~\|², e intensidad relativa a la reflexión más intensa de todo el intervalo de cálculo, aunque solo se solicite un subconjunto de reflexiones. La tabla indica el error de excitación. Las intensidades se calculan sin ponderarlas por el error de excitación ni por el espesor. |
    | CBED | Intensidad difractada en cada dirección de incidencia para una onda incidente de amplitud 1. Donde se solapan los discos, la figura muestra la suma de las intensidades. No se calcula la interferencia. |
    | STEM | Fracción estimada de electrones incidentes que llegan al detector, incluidas la dispersión elástica y la térmica difusa. Si el límite de dispersión elástica de **Matriz común** es inferior al ángulo interior del detector, la imagen solo contiene la dispersión térmica difusa del modelo. La señal real del detector también puede incluir dispersión elástica. |
    | HRTEM | Intensidad relativa a la intensidad incidente sin muestra ni diafragma de objetivo. |
    | EBSD | Unidades arbitrarias. |

---

## Uso de cristales propios (CIF) {#own-crystals}

Indique la ruta completa de un archivo CIF de su equipo. En el Explorador de archivos, haga clic con el botón derecho en el archivo y elija **Copiar como ruta de acceso**. Si los datos son inéditos, evite adjuntar el CIF al chat. Pida al asistente que use la herramienta `import_input` de ReciPro sin leer él mismo el contenido del archivo.

> Usa ReciPro para leer C:\Users\me\Desktop\sample.cif y calcular el patrón SAED a lo largo de [110] a 200 kV para un espesor de 50 nm.

Con la configuración predeterminada, el asistente recibe la fórmula química, el grupo espacial, los parámetros de celda y otros datos similares, pero **no recibe las coordenadas atómicas, las figuras ni las intensidades**. Para ver las figuras guardadas, pregunte «¿Dónde está la carpeta de resultados?» y ábrala en su equipo. Para SAED, CBED, STEM y HRTEM, también puede pedir «Ábrelo en ReciPro» para transferir al simulador todos o parte de los ajustes y repetir el cálculo.

ReciPro guarda una copia de la estructura en su equipo para que pueda volver a usarla en otro chat. Puede pedir «Enumera los cristales importados» o «Elimina la copia de este cristal». Al eliminar la copia se conservan el CIF original y las carpetas de resultados. Estas pueden contener la ruta del archivo original y un archivo `show_*.cif` creado para abrir el cálculo en ReciPro. El identificador del cristal deja de ser válido. Para usar `show_result` con un cálculo anterior de ese cristal, vuelva a importar el mismo bloque de datos del mismo archivo CIF.

??? info "Requisitos de los archivos CIF"

    - No se pueden leer archivos en red ni archivos de más de 8 MiB.
    - Si varios bloques de datos contienen tanto parámetros de celda como sitios atómicos, indique el número del bloque (`block_index`, 1–1000). Cuente desde el primer bloque de datos del archivo, incluidos los que no contienen ninguna estructura.
    - El archivo debe contener un símbolo de grupo espacial reconocido o la lista completa de operaciones de simetría. El número de grupo espacial por sí solo no basta.
    - ReciPro informa de los ajustes de los parámetros de celda que exige el grupo espacial y de los promedios de los parámetros de desplazamiento anisótropos que exige la simetría de sitio.
    - No se tienen en cuenta los estados iónicos como Fe³⁺. Para todos los átomos se usan los factores de dispersión de los átomos neutros.

### Cómo cambiar la información que recibe el asistente de IA

Si quiere ver las figuras en el chat o restringir más la información que se envía, cree un archivo de configuración. Por lo general, no hace falta crearlo.

| Ajuste | Información que recibe el asistente sobre sus cristales |
|------|--------------|
| `by_origin` (predeterminado) | Fórmula química, grupo espacial, parámetros de celda, número de sitios atómicos, tipos de parámetros de desplazamiento y recuentos de sitios sin datos, ajustes de cálculo seleccionados y magnitudes geométricas como distancias interplanares, ángulos y posiciones de los picos de difracción de polvo. Los cálculos de trayectorias electrónicas también devuelven propiedades del material, como la densidad y el número atómico medio, y estadísticas de la simulación. Se excluyen las coordenadas atómicas, los factores de estructura, las figuras y las intensidades. |
| `strict` | Identificador del cristal, fechas y horas de importación, número de sitios atómicos, presencia de parámetros de desplazamiento, identificador del trabajo, tipo de cálculo, momento de la solicitud, estado, tiempo transcurrido, códigos de error y notas. Si una nota pudiera revelar datos de la estructura, solo se indica que existe. Con sus propios cristales no podrá usar herramientas como las de distancias interplanares, indexación, difracción de polvo, estereogramas o trayectorias electrónicas. |
| `all` | Cada herramienta puede devolver la respuesta completa, incluidas las coordenadas atómicas, los factores de estructura, las figuras, las intensidades y la ruta del CIF original, según corresponda. Para las matrices de NumPy y `manifest.json`, `job_result` solo proporciona las rutas de los archivos. |

!!! warning "El ajuste `all` también se aplica a los resultados anteriores"
    El ajuste afecta a todos los asistentes de IA y chats que comparten la configuración MCP de ReciPro del mismo usuario de Windows. También abarca los cristales importados y los resultados obtenidos anteriormente. Los resultados de los cristales de referencia y de los registros de la AMCSD incluida en ReciPro siguen disponibles incluso con `strict`. Restablecer el ajuste anterior no permite retirar la información ya enviada.

??? info "Cómo crear el archivo de configuración"

    Cree el siguiente archivo con un editor de texto como el Bloc de notas. Si ya existe, conserve las demás líneas y cambie solo el valor de `return_policy`. El ejemplo limita al mínimo la información que se comparte. Para permitir que se muestren figuras en el chat, sustituya `"strict"` por `"all"`. Para restablecer la configuración predeterminada, use `"by_origin"`. Compruebe que el nombre del archivo no termine en `.txt`. El cambio se aplica a partir de la siguiente llamada a una herramienta de ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro usa `by_origin` si el archivo no existe o solo contiene `{}`. Por precaución, aplica `strict` si no puede leer el archivo, si `return_policy` está mal escrito o si su valor no es válido.

El ajuste solo controla lo que devuelve ReciPro. Un asistente de IA con acceso a los archivos del equipo también puede leer directamente el CIF y los resultados. La ruta que escriba en el chat llegará al asistente tal cual. Compruebe que no incluya nombres de usuario o de muestra que quiera mantener en privado.

---

## Archivos de resultados {#files}

Los resultados de SAED, CBED, STEM, HRTEM, EBSD y de las macros se guardan en el equipo, en subcarpetas independientes cuyo nombre es el `job_id` de cada cálculo. Para localizarlas, pegue la siguiente ruta en la barra de direcciones del Explorador de archivos. También puede preguntar «¿Dónde está la carpeta de resultados?».

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

ReciPro no guarda en archivos los estereogramas, los mapas de Kikuchi ni las gráficas de trayectorias electrónicas. Si usa sus propios archivos CIF con `by_origin`, estas figuras tampoco aparecen en el chat. Para verlas en el equipo, use el simulador correspondiente de ReciPro.

??? info "Archivos de la carpeta"

    | Archivo | Contenido |
    |----------|------|
    | `pattern.png` | Patrón de difracción SAED o CBED. Si hay varios espesores, corresponde al último. |
    | `thickness_curves.png` | Intensidad en función del espesor en SAED dinámica, si hay más de un espesor y al menos un haz difractado distinto del transmitido. Se muestran hasta cinco grupos de curvas, ordenados por su intensidad máxima en la serie. Las reflexiones que varían de forma casi idéntica comparten una curva. La leyenda indica cuántas son (por ejemplo, ×6). |
    | `reflections.csv` | Índices, distancia interplanar (nm), posición en el espacio recíproco (nm⁻¹) e intensidad de las reflexiones de SAED. En el cálculo dinámico se indica la intensidad para cada espesor. |
    | `bright_field.png` | Disco transmitido de CBED (000, campo claro) para cada espesor. |
    | `disks.csv`, `disks.npy` | Tabla de intensidades media y máxima de cada disco de CBED e intensidades de todos sus píxeles (matriz de NumPy [espesor, disco, fila, columna]). Para seleccionar un disco, use el `disk_index` del CSV, que empieza en 0. Los píxeles fuera del disco valen `NaN`. Los discos solapados se almacenan por separado. |
    | `haadf.png` (`bf.png`, `abf.png`, `laadf.png` o `stem.png` si se personalizan los ángulos del detector o si el semiángulo de convergencia cambia la clasificación del preajuste como campo claro u oscuro) | Imágenes STEM para cada espesor y desenfoque, con una escala de grises común para toda la figura. |
    | `components.png` | Imágenes STEM total, elástica y de dispersión térmica difusa (TDS) para el último espesor y el desenfoque más próximo a 0. Cada imagen tiene su propia escala de grises. |
    | `haadf.npy` (el nombre depende del detector), `series.csv` | Valores numéricos de las imágenes STEM en una matriz de NumPy [espesor, desenfoque, componente, fila, columna]. Las componentes son total, elástica y TDS. Las estadísticas incluyen la media, el mínimo y el máximo. `rms_contrast` es la desviación estándar de la intensidad total dividida por su media. `tds_fraction` es la intensidad media de la TDS dividida por la intensidad media total. Si la intensidad media total es cero, ambos campos quedan en blanco. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | Imágenes HRTEM con una escala de grises independiente por panel. Si varían tanto el espesor como el desenfoque, las filas corresponden al espesor y las columnas al desenfoque. En los demás casos, lea de izquierda a derecha y de arriba abajo. Las dimensiones de la matriz de NumPy son [espesor, desenfoque, fila, columna]. El CSV indica la media, el mínimo, el máximo y el contraste, definido como (máx − mín)/(máx + mín), o cero si el denominador es nulo o negativo. |
    | `pattern.png`, `pattern_flattened.png` (con varias orientaciones, `pattern_1.png`, `pattern_1_flattened.png`, etc., además de `overview.png` y `overview_flattened.png`. Por defecto, si hay varias orientaciones solo se devuelven las vistas de conjunto. Para solicitar un patrón individual, indique el número de orientación) | Patrón EBSD calculado y patrón con el fondo corregido. |
    | `patterns.npy`, `zone_axes.csv` | Intensidades EBSD antes de corregir el fondo (matriz de NumPy [orientación, fila, columna]) y posiciones de los ejes de zona en cada patrón. |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro ejecutada, argumentos, salida de `print()`, mensajes de error y archivos guardados por la macro. |
    | `show_*.cif`, `show_*.mcr` | Cristal y macro utilizados para abrir el resultado en ReciPro. |
    | `manifest.json` | Registro del cálculo con la versión de ReciPro, las condiciones solicitadas y las utilizadas, las definiciones de magnitudes como la intensidad y los valores hash de los archivos. |
    | `error.json` | Descripción del error si falló el cálculo. |

---

## Solución de problemas

| Síntoma | Qué comprobar |
|------|----------|
| El asistente de IA no usa ReciPro | Incluya «Usa ReciPro» en su petición. Si no funciona, compruebe que en la [ventana de integración con IA](#register) aparezca el estado **Registrado**. Cierre el asistente y vuelva a abrirlo. |
| ReciPro está registrado, pero no se puede calcular nada | Compruebe si se ha movido `ReciPro.exe`. En ese caso, cierre el asistente de IA y pulse **Actualizar**. |
| No aparece ninguna ventana de ReciPro | Es normal. Los cálculos se ejecutan en segundo plano. Para reutilizar los ajustes de simulación de SAED, CBED, STEM o HRTEM, pida «Ábrelo en ReciPro». Para ver las figuras guardadas, abra la [carpeta de resultados](#files). |
| Las figuras de un cristal propio no aparecen en el chat | Con la configuración predeterminada, las figuras no se envían al asistente. Véase [Uso de cristales propios](#own-crystals). |
| No se pueden calcular imágenes HAADF-STEM | Compruebe si algún sitio ocupado tiene un parámetro de desplazamiento efectivo positivo. Si ninguno lo tiene, busque una ficha adecuada o añada valores documentados apropiados para la muestra y su temperatura y vuelva a importar el CIF. |
| El cálculo no empieza | Consulte el estado del trabajo. Si figura como `queued`, puede estar esperando a que termine otro cálculo del mismo grupo (véase [Lista de herramientas](#tools)). Puede pedir «Enumera los cálculos en espera» o «Cancela ese cálculo». |
| La primera búsqueda tarda mucho o falla | Si la versión portátil está en OneDrive (por ejemplo, en el Escritorio), haga clic con el botón derecho en su carpeta y elija **Mantenerlo siempre en este dispositivo**. |
| No se puede pulsar **Registrar** en la versión portátil | Extraiga todo el ZIP en una carpeta que no sea temporal e inicie ReciPro desde allí. |
| No se puede actualizar ReciPro porque hay un archivo en uso | Espere a que terminen los cálculos, cierre el asistente y actualice ReciPro. |
| No está claro qué ha fallado | Si hay un archivo `error.json` en la carpeta de resultados, consulte la descripción del error. El registro MCP del asistente también contiene los mensajes de ReciPro. |

---

## Cómo permitir que el asistente de IA ejecute sus macros {#own-macros}

El asistente de IA también puede ejecutar las macros que haya guardado en el [editor de macros](index.md). Resulta útil para trabajar con su propia lista de cristales y para repetir operaciones habituales. El asistente solo puede ejecutar las macros que usted autorice.

!!! warning "Antes de autorizar una macro"
    - Una macro se ejecuta con sus permisos y puede leer, modificar y eliminar archivos. Autorice solo macros cuyo funcionamiento conozca y que sean seguras con cualquier argumento que pueda proporcionar el asistente.
    - Incluso con `strict`, el asistente puede consultar los nombres y las descripciones de las macros autorizadas, así como los nombres, tipos, valores predeterminados y descripciones de sus argumentos. Con `by_origin` o `all`, una macro que incluya `# mcp-return: output` también puede devolver la salida de `print()`, incluidos datos de sus propios cristales. Evite incluir información confidencial en esos campos y en la salida.

1. Abra **Macro → Editor** en ReciPro. Al principio de la macro, escriba una descripción y, si hacen falta, los argumentos, como en el ejemplo siguiente. Asigne a la macro un nombre único de hasta 200 caracteres y pulse **Add** o, si va a modificar una macro de la lista, **Replace**.
2. Abra **Opciones → Integración con IA (MCP)…** y pulse **Macros…**.
3. Seleccione una macro de la lista, lea su contenido y márquela. A continuación, active **Permitir que la IA ejecute las macros marcadas abajo**. La selección se guarda de inmediato, sin necesidad de reiniciar el asistente.

El permiso se aplica a todos los asistentes que haya registrado. Si cambia el nombre o el contenido de la macro, vuelva a autorizarla. Para revocar el permiso, desmarque la casilla. Si la macro ya está en ejecución, seguirá ejecutándose. Si es necesario, pida al asistente que la cancele por separado.

??? example "Ejemplo de búsqueda de cristales con una distancia interplanar dada en la lista de cristales"

    Para cada cristal, la macro busca el plano cuya distancia interplanar más se aproxima al valor indicado entre los planos con índices comprendidos entre −3 y 3. Se omiten las reflexiones prohibidas por el grupo espacial y no se calculan intensidades. **Con `by_origin` o `all`, el asistente de IA recibe los nombres de los cristales, los índices de los planos y las diferencias respecto a la distancia interplanar solicitada.**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    Una vez autorizada la macro, puede hacer la siguiente consulta.

    > Usa mi macro de ReciPro para averiguar qué cristales de mi lista tienen algún plano con una distancia interplanar de 2,355 ± 0,005 Å.

??? info "Líneas al principio de una macro"

    Las líneas que empiezan por `# mcp` deben ir al principio de la macro, antes de cualquier otra instrucción.

    | Línea | Significado |
    |----|------|
    | `# mcp: description` | Describe lo que hace la macro. Esta línea es obligatoria. Puede continuar la descripción en otras líneas que empiecen por `# mcp:`. |
    | `# mcp-arg: name type default description` | Escriba una línea por argumento. En la macro, lea el valor con `mcp_args["name"]`. El nombre del argumento admite hasta 40 caracteres ASCII entre letras, dígitos y guiones bajos. Debe empezar por una letra ASCII o un guion bajo. Se admiten hasta 32 argumentos. La descripción es opcional. |
    | `# mcp-return: output` | Permite que el asistente reciba la salida de `print()`. Sin esta línea, o con `strict`, la salida se queda en su equipo. El asistente puede consultar el estado del trabajo y comprobar si la macro terminó correctamente. |

    La tabla muestra los tipos de argumentos y cómo escribir sus valores predeterminados.

    | Tipo | Contenido | Ejemplo de valor predeterminado |
    |----|------|------|
    | `number` | Número | `3.34` |
    | `integer` | Entero | `5` |
    | `boolean` | Verdadero o falso | `true` |
    | `string` | Texto | `"Quartz"` |

??? info "Cómo se ejecuta la macro y qué información se transmite"

    - **Lista de cristales y configuración**. La macro se ejecuta en una nueva instancia de ReciPro con la lista de cristales y la configuración del último cierre del programa. Los cambios que haga la macro en ellas no se guardan.
    - **Prueba de la macro**. Puede ejecutarla primero en el editor de macros. En ese caso, los argumentos toman sus valores predeterminados y la salida de `print()` no se muestra.
    - **Longitud de la salida**. ReciPro guarda en el equipo la salida de `print()` desde el principio hasta un máximo de 1 000 000 de caracteres. Devuelve como máximo los primeros 20 000 caracteres si la macro terminó correctamente, incluía `# mcp-return: output` y sigue autorizada con el mismo nombre y contenido al recuperar el resultado. Con `strict` se omite la salida. La configuración vigente al recuperar los resultados también se aplica a ejecuciones anteriores.
    - **Errores**. Si la macro se detiene por un error, el mensaje se guarda en el equipo y no se envía al asistente.
    - **Archivos**. Los archivos que se guardan sin una ruta completa van a la subcarpeta `work` de la carpeta de resultados. Indique siempre un nombre de archivo, como en `ReciPro.File.SaveText(text, "result.txt")`. Si se abre un cuadro de selección de archivos, la macro queda a la espera de una respuesta que nunca llega.
    - **Tiempo límite**. Por defecto es de 10 minutos a partir del inicio del proceso de ReciPro que ejecuta la macro. Al enviar el trabajo, el asistente puede fijar `timeout_minutes` entre 0,1 y 60. No se puede ampliar el plazo durante la ejecución. Una macro interrumpida puede haber modificado ya algunos archivos.
    - **Tras revocar un permiso**, los nombres de las macros ejecutadas permanecen en los registros de los cálculos.

---

## Registro manual {#manual}

Lo habitual es [registrar el programa desde ReciPro](#register). Si usa otro asistente de IA o prefiere gestionar la configuración por su cuenta, registre los siguientes valores.

| Parámetro | Valor |
|------|----------|
| Transporte | stdio |
| Comando | Ruta completa de `ReciPro.exe`. Si usó el instalador, la ruta es `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`. Para la versión portátil, use `ReciPro.exe` en la carpeta donde extrajo el ZIP. |
| Argumento | `--mcp` |

??? info "Ejemplos para cada asistente de IA"

    **Claude Code** (requiere la versión para terminal, se ejecuta en PowerShell)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex y la aplicación de escritorio de ChatGPT** (requiere la versión de Codex para terminal, se ejecuta en PowerShell)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop y Google Antigravity** (edite el archivo de configuración)

    Para Claude Desktop, edite `claude_desktop_config.json`, que se abre desde **Settings → Developer → Edit Config**. Para Antigravity, edite `%USERPROFILE%\.gemini\config\mcp_config.json`. El ejemplo siguiente corresponde a un archivo nuevo. Si el archivo ya contiene `mcpServers`, conserve los demás registros y añada la entrada `recipro` dentro de ese objeto. Sustituya `<you>` por su nombre de usuario. En JSON, escriba dos veces cada barra inversa (`\`).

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

    Guarde el archivo y vuelva a iniciar el asistente de IA.

---

## Lista de herramientas {#tools}

Estas son las herramientas de ReciPro que utiliza el asistente de IA. Por lo general no hace falta conocer sus nombres. Consulte la lista para comprobar los valores predeterminados y los intervalos admitidos.

??? info "Búsqueda, análisis y representación de cristales"

    | Herramienta | Función |
    |------|----------|
    | `resolve_crystal` | Busca un cristal por nombre, fórmula química o número AMCSD (por ejemplo, "amcsd:0000501") y devuelve el `crystal_id` que utilizan las demás herramientas. Para algunos cristales, como el cuarzo y el silicio, admite nombres en japonés. Si una fórmula corresponde a varias fases (como SiO₂), devuelve candidatos para cada fase. |
    | `search_crystals` | Filtra los registros de la AMCSD por nombre del mineral, elementos, grupo espacial, parámetros de celda, densidad, temperatura y presión, referencia bibliográfica, distancias interplanares y otros criterios. Devuelve el número total de coincidencias y una lista de registros, por defecto 50 por página y como máximo 500. Para obtener solo el recuento, fije `limit` en 0. También permite filtrar por la presencia de grupos como CO₃ o tetraedros SiO₄ y por la clase de silicato. Ambos criterios se evalúan a partir de las coordenadas atómicas. |
    | `import_input` | Lee un archivo CIF del equipo y devuelve un `crystal_id`. |
    | `list_imported_crystals` | Devuelve la lista de cristales importados. |
    | `forget_imported_crystal` | Elimina la copia importada y los archivos escritos por `crystal_structure`, salvo los que se hayan editado o estén en uso. Los archivos de las carpetas de los trabajos, incluidos los `show_*.cif`, se conservan en su equipo. |
    | `crystal_structure` | Examina la celda unidad, el grupo espacial y los sitios atómicos (coordenadas, ocupación, letra de Wyckoff, simetría de sitio y parámetros de desplazamiento). Guarda `structure.cif` y `atoms.csv` en una carpeta propia de cada cristal dentro de `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. Para los cristales propios, el asistente solo recibe la tabla de átomos con `all`. |
    | `crystal_geometry` | Para planos (hkl), devuelve la distancia interplanar, el ángulo de Bragg, la regla de extinción, los planos equivalentes y los factores de estructura para electrones y rayos X. Para direcciones [uvw], devuelve el periodo y las direcciones equivalentes. También calcula ángulos entre planos y direcciones y determina ejes de zona. |
    | `index_spot_pattern` | Devuelve posibles ejes de zona e índices para un máximo de ocho cristales candidatos. Indique las distancias interplanares (Å) de dos puntos de la misma zona de Laue de orden cero y el ángulo entre ellos (en grados), medido con el haz directo como vértice. Si indica varios cristales, se ordenan según su concordancia con la medida. |
    | `holder_tilt` | Devuelve los valores de Inclinación X y Inclinación Y que alinean un eje de zona con el haz en un portamuestras de doble inclinación. Indique la orientación actual mediante un patrón calculado o mediante las direcciones de dos puntos de índices conocidos (0° hacia la derecha de la pantalla, sentido antihorario) y las inclinaciones actuales. El cálculo es el mismo que en la [simulación del portamuestras TEM](../7-diffraction-simulator/index.md). Por defecto se incluyen los ejes equivalentes por simetría de Laue, incluida la dirección opuesta. Para buscar solo la dirección especificada, fije `include_equivalent` en `false`. El ángulo `tilt_x_direction_deg` indica en qué dirección se desplaza el haz sobre el cristal al aumentar Inclinación X. Dista 90° del eje de rotación. Antes de utilizar el resultado, compruebe los límites y los sentidos de inclinación del portamuestras y si el patrón presenta alguna rotación o inversión. |
    | `powder_pattern` | Devuelve las posiciones, distancias interplanares, intensidades relativas y multiplicidades de los picos de difracción de polvo (rayos X, neutrones o electrones). Las intensidades son cinemáticas. Para rayos X, ReciPro incluye el factor de Lorentz y polarización y, por defecto, la dispersión anómala. Si la biblioteca necesaria no está disponible, omite la dispersión anómala y lo indica en una nota. Para los cristales propios, `by_origin` omite las intensidades. |
    | `stereonet` | Representa polos de planos y direcciones en un estereograma (red de Wulff, equiangular, o de Schmidt, equiárea). También puede especificar el centro y la dirección que apunta hacia arriba y añadir planos equivalentes y círculos de zona. |
    | `kikuchi_map` | Muestra las bandas de Kikuchi alrededor de un eje de zona y las posiciones de los ejes próximos. La oscuridad de las líneas depende de los factores de estructura. No se calcula el contraste real de las bandas. Una vez ajustada la orientación a un patrón experimental, puede pasarla a `holder_tilt`. |
    | `electron_trajectory` | Simula las trayectorias de los electrones en una muestra de SEM por el método de Monte Carlo (5–30 kV). Devuelve los percentiles 50, 90 y 95 de la profundidad máxima de penetración, de la profundidad y extensión lateral de la pérdida de energía y de la profundidad alcanzada por los electrones retrodispersados, junto con el coeficiente de retrodispersión y una imagen de las trayectorias. Supone una muestra plana, homogénea y gruesa, sin canalización. El seguimiento termina a 2 keV. La energía restante se excluye de las distribuciones de pérdida de energía. La profundidad máxima que alcanzan los electrones retrodispersados difiere de la profundidad de información de la EBSD. El uso de números aleatorios hace que los valores varíen ligeramente entre ejecuciones. |

??? info "Cálculos en segundo plano"

    Indique el espesor y el desenfoque en nm, como un valor único o como una serie con valor inicial, valor final y paso positivo. Se incluyen ambos extremos. La diferencia entre el valor final y el inicial debe ser un múltiplo entero del paso. Un desenfoque negativo indica subenfoque. Las imágenes STEM y HRTEM son cuadradas, con 8–512 píxeles por lado y un máximo de 4 194 304 píxeles en toda la serie. La memoria y otros recursos disponibles pueden obligar a reducir el tamaño del cálculo.

    | Herramienta | Cálculo | Principales valores predeterminados e intervalos |
    |------|----------|----------|
    | `simulate_saed` | Patrón SAED e intensidades en función del espesor (método de las ondas de Bloch). Con `kinematical`, patrón cinemático a partir de los factores de estructura de la zona de Laue de orden cero. | 200 kV. El cálculo dinámico usa 240 haces (`beams` de 8 a 1000) y un espesor de 50 nm. Admite hasta 1001 espesores. El modelo cinemático ignora el número de haces y el espesor. La longitud máxima predeterminada del vector de la red recíproca es de 10 nm⁻¹ (`g_max_nm_inv` de 1 a 50). Con `reflections` puede seleccionar hasta 64 reflexiones para la tabla y las curvas sin modificar el patrón completo. |
    | `simulate_cbed` | Patrón CBED e intensidad de cada disco (método de las ondas de Bloch). | 200 kV, semiángulo de convergencia de 6 mrad, resolución del disco de 0,1 mrad/px, 64 haces (8–1000) y espesor de 50 nm. Hasta 41 espesores, de 2 a 600 píxeles de diámetro por disco y un tamaño estimado de la matriz de amplitudes de 2 GiB como máximo. Consulte `direction_spacing_mrad` para saber la separación real entre las direcciones de incidencia. |
    | `simulate_stem` | Imágenes STEM (dispersión elástica y térmica difusa) para un detector por cálculo. | 200 kV, HAADF, semiángulo de convergencia de 25 mrad, resolución angular de 0,4 mrad, sin aberraciones, espesor de 20 nm, campo de visión de 2 nm y píxeles de 0,01 nm. Puede elegir BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad), HAADF (80–250 mrad) o definir los ángulos con `detector_mrad` (0 ≤ interior < exterior ≤ 1000 mrad). Especifique solo uno de los dos parámetros, `detector` o `detector_mrad`. El parámetro `method` selecciona el [método de cálculo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) (por defecto `auto`). En `shared_matrix` (**Matriz común**), use `holz_layers` (0–8) y `elastic_limit_mrad` (desde el semiángulo de convergencia hasta 250 mrad). Los valores que omita se eligen automáticamente. En `per_direction` (**Por dirección**), use `beams` (por defecto 80, de 8 a 1000). Se admiten hasta 21 espesores y 21 desenfoques, con un máximo de 64 imágenes en total. Para los mapas EDX, utilice la ventana STEM o una macro. |
    | `simulate_hrtem` | Imágenes HRTEM. También devuelve la resolución puntual y el límite de información. | 200 kV, Cs de 1 mm, Cc de 1,4 mm, dispersión de energía de 0,8 eV, diafragma de objetivo de 12 mrad, desenfoque de Scherzer, 80 haces (8–1000), espesor de 20 nm, campo de visión de 2 nm y píxeles de 0,01 nm. El modelo predeterminado es el de imagen lineal (`coherence_model` admite `linear` o `tcc`). Se admiten hasta 21 espesores y 21 desenfoques, con un máximo de 64 imágenes en total. |
    | `simulate_ebsd` | Patrones EBSD con el mismo método que el [simulador EBSD](../12-ebsd-simulation.md). Especifique cada orientación mediante el plano paralelo a la superficie de la muestra y la dirección que apunta pendiente abajo. | 20 kV, inclinación de la muestra de −70° (mismo signo que en el simulador EBSD, equivalente a +70° en `electron_trajectory`), 32 haces por dirección en el patrón maestro (16–128), patrón maestro de 256 × 256 puntos (128, 256, 384 o 512; 384 en el simulador EBSD), detector de 400 × 400 píxeles y 2 millones de electrones incidentes. Hasta 12 orientaciones por cálculo. |
    | `run_saved_macro` | Ejecuta una [macro autorizada](#own-macros) de la lista que devuelve `list_saved_macros`. | Tiempo límite predeterminado de 10 minutos, configurable entre 0,1 y 60 minutos al enviar el trabajo. |

    Los cálculos se dividen en tres grupos. El grupo (1) incluye SAED y HRTEM, el (2) incluye CBED, STEM y EBSD y el (3) corresponde a las macros. Los cálculos de un mismo grupo se ejecutan de uno en uno y los de grupos distintos, en paralelo. Puede haber hasta 32 cálculos entre los que están en espera y los que están en ejecución. Las simulaciones se ejecutan con prioridad baja. El proceso de ReciPro que ejecuta una macro tiene prioridad normal.

??? info "Gestión de los cálculos"

    | Herramienta | Función |
    |------|----------|
    | `job_status` | Informa del progreso de un cálculo. Por defecto espera hasta 10 segundos a que termine. Puede fijar `wait_s` entre 0 y 50 segundos. Para obtener una respuesta inmediata, use 0. |
    | `job_result` | Devuelve el resumen, las figuras y la tabla de un cálculo terminado, si están disponibles. Las tablas se devuelven en páginas de 200 filas por defecto, con un máximo de 1000 filas por llamada. Use `offset` para las páginas siguientes y `artifact_id` para solicitar una figura concreta. El contenido de la respuesta depende del valor de `return_policy` en ese momento. |
    | `job_list` | Enumera los cálculos guardados en este equipo, del más reciente al más antiguo (20 por defecto, hasta 100 por llamada). Fije `state` en `active` para ver solo los trabajos en cola, en ejecución o en proceso de cancelación. |
    | `job_cancel` | Solicita la cancelación. El estado `cancelling` indica que se ha aceptado la solicitud. El estado `cancelled` confirma que el trabajo se ha detenido. |
    | `show_result` | Abre un simulador de ReciPro con el cristal y las condiciones de un cálculo terminado (SAED, CBED, STEM o HRTEM). El simulador repite el cálculo, por lo que los resultados pueden diferir de las figuras guardadas. En SAED dinámica se usa el último espesor de la serie. En HRTEM el cálculo se inicia automáticamente si los ajustes se pueden transferir con precisión. En STEM, pulse **Simular**. En CBED solo se transfieren el cristal, la orientación y el voltaje de aceleración. El simulador se abre en el modo de haz paralelo. Cambie a iluminación convergente y vuelva a introducir los ajustes de CBED. Al cerrar esta instancia de ReciPro no se guardan la configuración ni la lista de cristales. Las macros que edite sí se guardan. |

Para SAED, CBED, STEM y HRTEM, el valor predeterminado de `zone` es [001]. El eje de zona indicado apunta hacia el observador (+Z) y los electrones se desplazan en la dirección −Z. Para los cristales descritos en ejes hexagonales (a = b, α = β = 90°, γ = 120°), también puede especificar un eje de zona con cuatro índices [UVTW], donde U + V + T = 0, por ejemplo [0001]. Use tres índices para `up_hkl` y para `reflections` en SAED.

---

## Véase también

- [20. Macros](index.md)
- [20.3. Control externo (línea de comandos y canalización con nombre)](3-external-control.md)
- [7.1. Simulación SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulación CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. Simulación HRTEM](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. Simulación STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. Simulación EBSD](../12-ebsd-simulation.md)
- [Apéndice A3.1. Cálculo dinámico](../appendix/a3-bloch-wave/calculation.md)
