# A4.1. Símbolos de grupos espaciales y diagramas de simetría

Esta página explica cómo leer el panel de identidad del grupo espacial, las pestañas **Operaciones**/**Propiedades**/**Configuraciones** y los dos diagramas de la parte inferior de [Información de simetría](../../2-symmetry-information.md). Toda la notación sigue las *International Tables for Crystallography* (ITA), Vol. A.

---

## Símbolos de Hermann–Mauguin (HM)

El **símbolo del grupo puntual** (recuadro superior, *Grupo puntual*) describe la simetría macroscópica del cristal; el **símbolo del grupo espacial** (recuadro inferior, *Grupo espacial*) añade el centrado de la red y las posibles componentes helicoidales o de deslizamiento.

### Letra de red

El símbolo del grupo espacial comienza con una de las siete letras de red estándar:

| Letra | Significado |
|---|---|
| `P` | Primitiva |
| `A`, `B`, `C` | Centrada en una cara (centrado en la cara *bc*, *ac* o *ab*, respectivamente) |
| `I` | Centrada en el cuerpo |
| `F` | Centrada en todas las caras |
| `R` | Romboédrica (una red trigonal propia; a menudo se describe en *ejes hexagonales*, en cuyo caso la celda contiene tres puntos de red) |

### Direcciones de simetría

Tras la letra de red, cada posición del símbolo representa una **dirección de simetría**, fijada por el sistema cristalino: la dirección de un eje de rotación o helicoidal, o la normal de un plano de espejo o de deslizamiento.

| Sistema cristalino | 1.ª posición | 2.ª posición | 3.ª posición |
|---|---|---|---|
| Triclínico | *(ninguna — solo `1` o `-1`)* | | |
| Monoclínico | $[010]$ (eje único $b$, convención de ReciPro) | | |
| Ortorrómbico | $[100]$ | $[010]$ | $[001]$ |
| Tetragonal | $[001]$ | $[100],[010]$ | $[110],[1\bar 10]$ |
| Trigonal / Hexagonal | $[001]$ | $[100],[010],[\bar 1\bar 1 0]$ | $[1\bar 10],[120],[\bar 2\bar 1 0]$ |
| Cúbico | $[100],[010],[001]$ | $[111]$ *(y las otras 3 diagonales del cuerpo)* | $[1\bar 10],[110]$ *(y las otras 4 diagonales de las caras)* |

Cada posición se rellena según estas reglas:

- Un número solo $n$ ($n=1,2,3,4,6$) : un eje de **rotación** de orden $n$ a lo largo de esa dirección.
- Un eje helicoidal $n_p$ (p. ej. $2_1$, $4_2$, $6_3$) : una rotación de $360°/n$ *combinada con* una traslación de $p/n$ del período de red a lo largo del eje. Por ejemplo, $6_3$ significa rotar $60°$ y desplazarse media arista de la celda a lo largo de $c$.
- Una letra sola ($m,a,b,c,n,d,e$) sin número de rotación delante : un **plano de espejo o de deslizamiento** perpendicular a esa dirección (el significado de cada letra es el mismo que para los diagramas, más abajo).
- $n/m$ o $n_p/m$ : un eje de rotación o helicoidal **con** un espejo perpendicular a él.
- $-n$ (p. ej. $-1,-3,-4,-6$) : un eje de **rotoinversión** (rotar $360°/n$ y después invertir a través de un punto del eje). $-1$ por sí solo denota un centro de inversión puro. Una rotoinversión binaria ($-2$) equivale a una reflexión especular y se escribe $m$ en la notación de Hermann–Mauguin.

### Símbolo corto frente a símbolo completo

El símbolo **corto** (el que se cita habitualmente) omite los elementos de simetría implícitos en los demás; el símbolo **completo** explicita todas las direcciones (campos *Símbolo HM (corto)* y *Símbolo HM (completo)*). Por ejemplo, el grupo espacial No. 62 es $Pnma$ en forma corta y $P\,2_1/n\,2_1/m\,2_1/a$ en forma completa: los tres ejes helicoidales $2_1$ están implícitos en los tres planos de deslizamiento/espejo y en el grupo puntual $mmm$, así que el símbolo corto los omite. En la mayoría de los grupos espaciales ambos coinciden.

### Símbolos de Schoenflies (SF) y de Hall

El **símbolo de Schoenflies** de un grupo espacial (p. ej. $D_{2h}^{16}$) es el símbolo del grupo puntual ($D_{2h}$) con un superíndice que es solo un número de serie dentro de ese grupo puntual; no tiene significado geométrico.

El **símbolo de Hall** es una notación diseñada para ordenadores: indica el tipo de red, las operaciones generadoras y, si hace falta, un desplazamiento del origen. El símbolo por sí solo define el conjunto exacto de operaciones, sin consultar una tabla de configuraciones y elecciones de origen. Distintas elecciones de generadores dan símbolos de Hall diferentes e igualmente válidos para el mismo grupo.

---

## Operaciones de simetría (pestaña Operaciones)

La pestaña **Operaciones** enumera cada operación de simetría de la posición general para la configuración actual (incluidas las generadas por las traslaciones de centrado de la red), en tres notaciones:

| Columna | Ejemplo | Significado |
|---|---|---|
| Coordenadas | `-y, x-y, z+1/3` | El triplete de coordenadas $(x,y,z)\mapsto(x',y',z')$, es decir, la aplicación afín $x'=Rx+t$ escrita algebraicamente (convención ITA/CIF). |
| Seitz | `3+ [111]` | Un símbolo compacto: orden y sentido de la rotación o del helicoide (`3+`), dirección del eje (`[111]`) y — si existe — la traslación de la operación, p. ej. `2₁ [001] 0,0,1/2`. Un espejo puro es `m`, la identidad es `1`, la inversión es `-1`. |
| Tipo | `3-fold rotation (3+) [111]` | Una clasificación de la operación en lenguaje llano: `Identity`, `Inversion centre at …`, una rotación de orden `n` (`n-fold rotation`), un eje helicoidal (`nₚ screw axis`), un plano de espejo (`Mirror plane m`), un plano de deslizamiento `a/b/c/n/d` (`glide plane`) o una rotoinversión de orden `n` (`rotoinversion`), cada una con su dirección (y, para el centro de inversión, su posición). |

---

## Clasificación según la teoría de grupos (pestaña Propiedades)

La pestaña **Propiedades** presenta clasificaciones estándar del grupo espacial actual. Ninguna requiere una métrica (forma de la celda elemental): dependen únicamente de la simetría del tipo de grupo espacial.

**Centrosimétrico** — el grupo contiene una operación de la forma $\{-I \mid t\}$ (una inversión a través del punto $t/2$, que no tiene por qué ser el origen). Un centro de inversión invierte todas las direcciones, por lo que un grupo centrosimétrico nunca puede ser polar, y $-I$ tiene determinante $-1$, por lo que tampoco puede ser de Sohncke.

**Grupo de Sohncke (conserva la orientación)** — la parte matricial $R$ de *todas* las operaciones tiene $\det R=+1$: el grupo contiene solo la identidad, traslaciones, rotaciones propias y rotaciones helicoidales, nunca un espejo, un deslizamiento, una inversión o una rotoinversión. 65 de los 230 tipos de grupos espaciales son grupos de Sohncke. Un cristal de un solo enantiómero, o una estructura cristalina quiral como la del cuarzo, debe tener un grupo de Sohncke.

**Pareja enantiomorfa** — entre los 65 tipos de Sohncke, 11 parejas (22 tipos) están relacionadas entre sí *únicamente* por una transformación que invierte la orientación: un espejo convierte un miembro de la pareja en el otro, y ningún reetiquetado de ejes que conserve el sistema dextrógiro lo devuelve al original. Las 11 parejas están construidas sobre ejes helicoidales de quiralidad opuesta:

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

Los $65-22=43$ tipos de Sohncke restantes son su propia imagen especular (aquirales *como tipos de grupo espacial*, aunque cada estructura individual en ellos siga teniendo quiralidad).

**Simórfico** — con un origen común adecuado, los representantes de todas las operaciones módulo las traslaciones de la red (incluidas las de centrado) pueden tener parte de traslación nula. 73 de los 230 tipos de grupos espaciales son simórficos. De forma equivalente, algún punto de la celda tiene un grupo de simetría de sitio isomorfo al grupo puntual completo. El símbolo HM estándar no contiene letras de ejes helicoidales ni de planos de deslizamiento. Un cambio de origen puede introducir partes de traslación en las coordenadas, y las combinaciones con traslaciones de red pueden dar operaciones helicoidales o de deslizamiento, pero la clasificación no cambia.

**Polar** — si alguna dirección $v$ cumple $Rv=v$ para la parte matricial de *todas* las operaciones (una dirección que se invierte a $-v$ no cuenta). El resultado es **ninguna** (no existe tal dirección), un único eje $[uvw]$, cualquier dirección de un plano dado o **cualquier** dirección (solo para el grupo puntual $1$). Un eje polar es la dirección a lo largo de la cual la simetría permite una polarización eléctrica espontánea.

**Familia cristalina, sistema reticular, tipo de Bravais** — la IUCr clasifica las simetrías y las redes en 6 **familias cristalinas**, 7 **sistemas cristalinos**, 7 **sistemas reticulares** y 14 **tipos de redes de Bravais**. La sutileza está en la **familia cristalina hexagonal**: como **sistemas cristalinos** se divide en *trigonal* y *hexagonal*, pero como **sistemas reticulares** se divide en *hexagonal* y *romboédrico*. Un grupo espacial trigonal pertenece al sistema reticular hexagonal si su red es de tipo $P$, o al sistema reticular romboédrico si tiene centrado $R$. Todos los grupos espaciales del sistema cristalino hexagonal pertenecen al sistema reticular hexagonal. Cuando el símbolo de red de la configuración difiere del tipo de Bravais estándar, se muestran ambos, p. ej. `oS (oA)`, `mS (mI)`, `aP (aC)`.

**Clase cristalina aritmética** — el emparejamiento de un símbolo de grupo puntual, orientado respecto a la red, con una letra de red de Bravais, p. ej. `4mmP`; hay 73 en total. `3m1` y `31m` son las dos maneras no equivalentes en que un grupo puntual $3m$ puede situarse respecto a una red hexagonal.

**Simetría de Patterson** — el tipo de red junto con la *clase de Laue* (el grupo puntual centrosimétrico que se obtiene añadiendo $-1$ al grupo puntual del propio grupo espacial), sin ninguna traslación helicoidal/de deslizamiento; p. ej. `Pmmm` para los 30 grupos espaciales ortorrómbicos de red $P$. Esta es la simetría de la función de Patterson calculada a partir de las *intensidades* de difracción $|F|^2$ en la aproximación cinemática: una traslación de deslizamiento o helicoidal cambia la fase del factor de estructura, pero no $|F|^2$ (las ausencias sistemáticas y los picos de Harker del mapa de Patterson aún pueden delatarla). En la difracción de electrones dinámica esto no se cumple exactamente; véase el [Apéndice A3](../a3-bloch-wave/index.md).

### Propiedades físicas permitidas por la simetría

Las últimas filas de la pestaña Propiedades indican si una propiedad física macroscópica está **permitida por la simetría** para el grupo puntual actual (según Nye, "Physical Properties of Crystals"). Es solo una condición necesaria: que un cristal real muestre el efecto (por ejemplo, una polarización conmutable, es decir, una ferroelectricidad verdadera), y con qué magnitud, depende de su química y su estructura.

| Propiedad | Condición de simetría | Grupos puntuales |
|---|---|---|
| Piroeléctrico / ferroeléctrico | Polar (se permite un vector polar de rango 1 — la polarización espontánea) | los 10 grupos puntuales polares |
| Piezoeléctrico | No centrosimétrico **y** grupo puntual $\ne 432$ | 20 de los 21 grupos puntuales no centrosimétricos |
| Generación de segundo armónico ($\chi^{(2)}$ dipolar eléctrico de volumen) | La misma condición que la piezoelectricidad (un tensor polar de rango 3) | los mismos 20 grupos puntuales |
| Actividad óptica (girotropía natural) | Los 11 grupos puntuales que contienen solo rotaciones propias, más otros cuatro que permiten actividad óptica pese a contener reflexiones o rotoinversiones | $1,2,3,4,6,222,32,422,622,23,432$ y $m,mm2,\bar4,\bar42m$ — 15 grupos puntuales en total |

$432$ es el único grupo puntual no centrosimétrico que prohíbe tanto la piezoelectricidad como la generación de segundo armónico (SHG): su simetría de rotación obliga a que se anulen los tensores polares de tercer rango correspondientes.

### Pestaña Configuraciones

Enumera todas las elecciones tabuladas de origen/configuración de ejes que comparten el número IT del grupo espacial actual (p. ej. las dos elecciones de origen de $Fd\bar 3m$, o las distintas elecciones de celda de un grupo monoclínico), cada una con su símbolo HM y de Hall.

---

## Diagrama de elementos de simetría {#symmetry-element-diagram}

![Diagramas de elementos de simetría y de posiciones generales](../../../assets/cap-es-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

El diagrama de la izquierda es el diagrama de simetría al estilo de las ITA Vol. A para la configuración actual, proyectado a lo largo del eje elegido con el control **Dirección** (`a`/`b`/`c`).

**Los ejes perpendiculares a la página** se dibujan como símbolos puntuales rellenos cuya forma indica el orden de rotación. El número y la disposición de las pequeñas colas («aletas») de un eje helicoidal indican su traslación y su quiralidad; $3_1$ y $3_2$, por ejemplo, son imágenes especulares una de otra.

| Símbolo | Elemento |
|---|---|
| Lente rellena (óvalo apuntado) | Eje de rotación de orden 2 |
| Lente rellena con una aleta | Eje helicoidal $2_1$ |
| Triángulo relleno | Eje de rotación de orden 3 |
| Triángulo relleno con colas | Eje helicoidal $3_1$ / $3_2$ |
| Cuadrado relleno | Eje de rotación de orden 4 |
| Cuadrado relleno con colas | Eje helicoidal $4_1$ / $4_2$ / $4_3$ |
| Hexágono relleno | Eje de rotación de orden 6 |
| Hexágono relleno con colas | Eje helicoidal $6_1 \ldots 6_5$ |
| Círculo pequeño vacío | Centro de inversión ($-1$) |
| Símbolo combinado vacío/relleno | Eje de rotoinversión ($-3,-4,-6$) |

Las flechas y sus símbolos indican la dirección y el tipo de los ejes inclinados respecto al plano de la página o contenidos en él. En el sistema cúbico son ejemplos de ello los ejes a lo largo de las diagonales del cuerpo $\langle 111\rangle$ y de las caras $\langle 110\rangle$.

Los **planos perpendiculares a la página** se representan con los tipos de línea de la tabla siguiente; los planos paralelos a la página se indican con símbolos en las esquinas. La letra de un plano de deslizamiento da la dirección y la longitud del vector de deslizamiento. Que ese vector esté contenido en la página depende del eje de proyección.

| Estilo de línea | Plano |
|---|---|
| Línea continua | Plano de espejo $m$ |
| Trazos largos | Deslizamiento axial con traslación en el plano de la página ($a$ o $b$ en la proyección a lo largo de $c$) |
| Línea de puntos | Deslizamiento axial con traslación a lo largo del eje de proyección ($c$ en la proyección a lo largo de $c$) |
| Línea de trazo y punto | Deslizamiento diagonal $n$ |
| Línea de trazo y punto con flecha | Deslizamiento de diamante $d$ (una traslación de un cuarto de celda; solo aparece en celdas centradas) |
| Trazo y dos puntos | Deslizamiento doble $e$: dos vectores de deslizamiento axiales perpendiculares entre sí en un mismo plano (solo se da en celdas centradas) |

Una etiqueta de altura fraccionaria (p. ej. `1/4`) junto a un símbolo da su coordenada a lo largo del eje de proyección siempre que el elemento no esté contenido en el plano de altura 0.

!!! note "Grupos cúbicos de red F: solo se dibuja una parte de la celda"
    Para los grupos espaciales cúbicos centrados $F$ se dibuja solo el cuarto superior izquierdo de la celda proyectada, porque de lo contrario el diagrama sería demasiado denso para leerse. El resto se deduce de las traslaciones de centrado y de los elementos de simetría dibujados.

---

## Diagrama de posiciones generales

El diagrama de la derecha representa las posiciones equivalentes generales, es decir, la órbita de un punto genérico $(x,y,z)$ bajo todas las operaciones del grupo espacial, al estilo de las ITA:

- Cada **círculo** señala la posición proyectada de uno o varios puntos equivalentes por simetría.
- Una **coma** dentro del círculo indica una copia generada por una operación *de segunda especie* (reflexión, reflexión con deslizamiento, inversión o rotoinversión); su quiralidad es opuesta a la del punto original.
- Un **círculo dividido** (una mitad sin coma y la otra con coma) indica que una imagen generada por una operación propia y otra generada por una operación impropia se proyectan sobre el mismo punto.
- La etiqueta de altura de un círculo (`+`, `−`, `½+`, …) da la coordenada fraccionaria a lo largo del eje de proyección. Por ejemplo, en la proyección a lo largo de $c$, `+` indica $z$, `−` indica $-z$ y `½+` indica $z+\tfrac12$.
- Solo en los grupos espaciales cúbicos, unas líneas auxiliares finas unen los tres círculos relacionados por un eje ternario a lo largo de una diagonal del cuerpo $\langle111\rangle$.
- Cuando varios puntos equivalentes de la misma quiralidad coinciden en proyección, un círculo o la mitad de un círculo dividido lleva varias etiquetas de altura. En las redes cúbicas centradas en las caras solo se muestra el cuadrante superior izquierdo de la celda proyectada. Por ello, el número de círculos por sí solo no da la **multiplicidad** de la posición general; consúltela en la pestaña [Posiciones de Wyckoff](../../2-symmetry-information.md).

Si los círculos se solapan y el diagrama es difícil de leer, cambie las coordenadas fraccionarias del punto $(x,y,z)$ en las casillas **a** / **b** / **c** situadas junto al botón **Copiar** de las posiciones generales.

---

## Véase también

- [2. Información de simetría](../../2-symmetry-information.md) — la guía de la GUI que este apéndice explica.
- [A4.2. Relaciones grupo-subgrupo](group-subgroup-relations.md) — reutiliza el vocabulario de símbolos de Seitz y tipos geométricos introducido aquí.
- [Apéndice A4. Simetría y grupos espaciales](index.md)
