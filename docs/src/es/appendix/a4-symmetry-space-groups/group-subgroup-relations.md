# A4.2. Relaciones grupo-subgrupo

**Relaciones de grupo…** es un explorador de las relaciones de subgrupos maximales / supergrupos minimales de los 230 tipos de grupos espaciales, que se abre desde el panel **Opciones** de [Información de simetría](../../2-symmetry-information.md). Cada relación se calcula directamente a partir de las propias operaciones de simetría del grupo espacial actual (véase [A4.1](symbols-and-diagrams.md#operaciones-de-simetría-pestaña-operaciones)), por lo que el explorador también sirve para comprobar las entradas de las *International Tables*, Vol. A1.

---

## El teorema de Hermann: subgrupos *t*, *k* e isomorfos

Un subgrupo $H<G$ es **maximal** si ningún subgrupo de $G$ se sitúa estrictamente entre $H$ y $G$. Un teorema debido a Carl Hermann (1929) dice que, para los grupos espaciales tridimensionales aquí tabulados, todo subgrupo maximal de un grupo espacial $G$ es de uno de dos tipos:

- **subgrupo translationengleiche (*t*-)** — «de iguales traslaciones»: $H$ conserva *todas* las traslaciones de $G$ (la misma red, la misma celda), pero un grupo puntual menor. El índice $[G:H]$ es igual al índice de grupos puntuales $[P_G:P_H]$.
- **subgrupo klassengleiche (*k*-)** — «de igual clase»: $H$ conserva la *misma clase cristalina geométrica* (tipo de grupo puntual) que $G$, pero solo una subred de las traslaciones de $G$ — una celda convencional mayor y/o menos vectores de centrado. El índice es igual al índice de redes de traslación $[T_G:T_H]$, que es el cociente entre el volumen de la celda primitiva del subgrupo y el de la celda primitiva del grupo padre.

Los **subgrupos isomorfos** son subgrupos *k* del *mismo tipo afín de grupo espacial* que $G$ (incluida su pareja enantiomorfa, si la tiene); el árbol los muestra en una rama propia por comodidad. Entre los subgrupos maximales de $G$ solo hay un número finito de subgrupos *t* y de subgrupos *k* no isomorfos, pero los subgrupos isomorfos forman series infinitas. El índice de un subgrupo isomorfo *maximal* es siempre una potencia de primo ($p$, y en tres dimensiones ocasionalmente $p^2$ o $p^3$). La transformación a la subred puede llevar consigo nuevas direcciones de los vectores de la base y un desplazamiento del origen.

Todo subgrupo de índice finito puede alcanzarse como una cadena de pasos maximales, por lo que las ITA Vol. A1 y este explorador enumeran solo los subgrupos maximales y, en la otra dirección, los supergrupos minimales.

### El índice, como recuento de clases laterales

El índice es **el número de clases laterales de $H$ en $G$**. Los grupos espaciales son infinitos, así que no puede obtenerse como el cociente de órdenes $|G|/|H|$. El árbol muestra el índice entre corchetes, por ejemplo `[2]`; la pestaña **Matriz** lo muestra junto con el tipo, por ejemplo `kind = t` e `index = 2`.

### Subgrupos conjugados y clase de conjugación

Los subgrupos del mismo tipo pueden diferir en la posición o la orientación de sus elementos de simetría en $G$. Dos de esos subgrupos $H$ y $H'$ son conjugados **dentro de $G$** si $H' = gHg^{-1}$ para algún $g\in G$. El explorador agrupa los subgrupos conjugados en una sola entrada (una *clase de conjugación*) e indica cuántos hay. Los subgrupos del mismo tipo e índice pueden repartirse aun así en varias clases de conjugación. La clasificación bajo el normalizador euclidiano o afín de $G$, que las ITA emplean a veces, es más gruesa y puede fusionar esas clases.

---

## Navegación por el explorador

![Explorador de relaciones de grupo](../../../assets/cap-es-auto/FormGroupRelations.png)

- El **árbol** (panel izquierdo) tiene dos raíces, **Subgrupos maximales** y **Supergrupos minimales**, cada una dividida en una rama **`t — translationengleiche`**, una rama **`k — klassengleiche`** y una rama **`isomorfos (serie)`**. Las clases de conjugación que tienen la misma etiqueta se distinguen por el sufijo `· clase n`. En la rama **isomorfos** de Subgrupos maximales, las clases equivalentes bajo el *normalizador afín* de $G$ se agrupan en una sola fila (*"… — m clases (equivalentes por normalizador)"*), la misma granularidad que las entradas IIc de las ITA Vol. A1. El límite del índice se fija con **Subgrupos isomorfos:  índice ≤** en la barra de herramientas (de 2 a 27, 4 por defecto).
- La pestaña **Diagrama** es un árbol de Bärnighausen simplificado: el grupo actual en el centro (resaltado), sus supergrupos minimales encima y sus subgrupos maximales debajo.
    - Cada arista lleva como etiqueta su tipo y su índice (`t2`, `k3`, `i3`) y se colorea en azul para *t*, verde azulado para *k* y naranja para las isomorfas.
    - Las clases que comparten el mismo tipo de destino, el mismo tipo de relación y el mismo índice se fusionan en un único nodo, con el recuento de clases en la etiqueta de la arista (p. ej. `k2 ·2 cl.`). Las relaciones que no caben en la fila se recogen en un nodo discontinuo `+N` (no clicable). Use el árbol para inspeccionarlas individualmente.
    - Las aristas isomorfas se limitan al índice 4 (la nota de la esquina dice `i: solo índice ≤ 4`).
    - Cuando desciende por los subgrupos con dobles clics sucesivos, los grupos que ha atravesado se dibujan como una columna morada encima del grupo actual (p. ej. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Al ascender o al pulsar **Atrás**, la columna se acorta; a partir de tres grupos, el resto se abrevia como `⋮ +N`.
- **Un clic** en un nodo del árbol o de la pestaña **Diagrama** selecciona una relación y muestra los detalles en las pestañas de la derecha. El **doble clic** lleva al grupo espacial seleccionado si se ha identificado su configuración y esta difiere de la actual.
- **Atrás / Adelante / Inicio** recorren su historial de navegación; **Inicio** vuelve al grupo espacial del cristal seleccionado en ese momento.
- La **ruta de navegación** (arriba) muestra el grupo espacial visualizado (`símbolo HM (No. n)`). El **rótulo de contexto** situado debajo aparece en verde ("Mostrando el grupo espacial del cristal actual.") cuando el grupo espacial y la configuración coinciden con los de su cristal, y en ámbar ("Mostrando … — no es el cristal actual (…).") en los demás casos. La exploración *no* cambia su cristal.

![Pestaña Diagrama](../../../assets/cap-es-auto/FormGroupRelations-tabDiagram.png)

---

## Pestaña Matriz

Muestra el cambio de base y el desplazamiento del origen entre la configuración del padre y la de la hija, con la convención de las ITA: los nuevos vectores de la base son $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, y las coordenadas de un punto en la configuración del padre son $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. La matriz $3\times3$ $P$ y el desplazamiento del origen $\mathbf p$ se imprimen como fracciones.

- Para una relación elegida desde **Subgrupos maximales**, $P$ y $\mathbf p$ (padre → hija) se muestran con la leyenda *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"*.
- Para una relación elegida desde **Supergrupos minimales**, la transformación inversa, $P^{-1}$ y $-P^{-1}p$, se muestra con la leyenda *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*. Se refiere a los ejes de la configuración que se está explorando (por ejemplo $P2_1/n$), no a una configuración estándar.
- El **número de subgrupos conjugados** $n$ se indica en el árbol como `×n` a continuación del índice cuando $n>1$.
- Una tabla de generadores enumera todos los representantes de las clases laterales, etiquetados como **conservado** (sigue presente en $H$) o **perdido** (presente en $G$ pero no en $H$), con su símbolo de Seitz y su tipo geométrico (véase [A4.1](symbols-and-diagrams.md#operaciones-de-simetría-pestaña-operaciones)).
- Si el tipo de grupo espacial de una relación no pudo identificarse, la pestaña lo indica y muestra solo el símbolo del grupo puntual.

---

## Pestaña División de órbita

Muestra cómo se divide cada posición de Wyckoff del grupo *padre* cuando la simetría desciende a $H$: una fila por posición del padre, con la multiplicidad/letra/simetría de sitio del padre, el número de piezas, las multiplicidades/letras hijas (unidas con `+` si hay más de una) y las distintas simetrías de sitio hijas.

La división se obtiene aplicando las operaciones de ambos grupos a **un punto de muestra fijo y genérico** de cada posición. A diferencia de un análisis simbólico de la división de Wyckoff (como el de WYCKSPLIT), no detecta las coincidencias que ocurren solo para valores especiales de $x,y,z$.

Para una relación ***k* o isomorfa**, la pestaña muestra cómo se divide cada órbita del grupo padre al perderse traslaciones de red. Las multiplicidades hijas se cuentan **por celda convencional del subgrupo**: si el volumen de esta es $n$ veces el de la celda convencional del padre, las multiplicidades de las piezas suman $n$ veces la multiplicidad del padre. La pérdida de las traslaciones de centrado por sí sola no implica necesariamente que aumente la celda convencional.

![Pestaña División de órbita](../../../assets/cap-es-auto/FormGroupRelations-tabOrbit.png)

---

## Pestaña Dominios y maclas

Cuando un cristal se transforma de $G$ a un subgrupo $H$, cada una de las $[G:H]$ clases laterales de $H$ en $G$ corresponde a un posible **estado de dominio**. La clase lateral de la identidad es el estado de referencia; cada una de las demás, representada por una operación «perdida» de la pestaña Matriz, es el estado de dominio relacionado con el de referencia por esa operación.

Para un **subgrupo *t***, la red de traslaciones no cambia ($T_G=T_H$), por lo que no hay **dominios de antifase (de traslación)**. Los $[G:H]$ estados de dominio son todos **dominios de orientación**, y la pestaña informa siempre `antifase = 1` y `orientación = total`.

Para una transición ***k* o isomorfa**, el grupo puntual no cambia, así que hay un solo **estado de orientación**, y las traslaciones de red perdidas generan **dominios de antifase (de traslación)**. La pestaña informa `orientación = 1` y `antifase = total`, y enumera cada traslación perdida como un símbolo de Seitz, con el vector de antifase en la celda del subgrupo. Las reflexiones fundamentales de los dominios de antifase coinciden exactamente; solo las reflexiones de superestructura (véase la pestaña **Nuevas reflexiones**) llevan una diferencia de fase a través de una frontera de antifase.

La **ley de macla** para una pareja de dominios de orientación es la parte matricial de la operación perdida. Aplicada a la red directa o a la recíproca, lleva la orientación de la red de un dominio sobre la del otro. Para una transición a un subgrupo *t*, esta operación es una simetría de la red del grupo *padre* $G$. Si la métrica de la estructura de baja simetría aún conserva esa simetría, las redes recíprocas de los dos dominios coinciden y sus puntos de difracción se superponen, aunque sus intensidades pueden diferir (macla *merohédrica*). En una transición real, una pequeña deformación espontánea suele hacer que el solapamiento sea solo aproximado (macla *pseudomerohédrica*). La pestaña muestra la ley de macla deducida de la teoría de grupos, suponiendo que se conserva la simetría de la red del padre.

Si no hay más representante de clase lateral que el de referencia, la pestaña muestra `(dominio único)`.

![Pestaña Dominios y maclas](../../../assets/cap-es-auto/FormGroupRelations-tabDomains.png)

---

## Pestaña Nuevas reflexiones

Para una transición a un subgrupo *t*, enumera las reflexiones que estaban sistemáticamente ausentes en $G$ (véase la pestaña [Condiciones](../../2-symmetry-information.md)) pero están permitidas en $H$. El selector **Ventana de búsqueda** fija el límite de $|h|,|k|,|l|$ (de 2 a 8, 4 por defecto).

Como un subgrupo *t* nunca amplía la celda elemental, estas **no** son reflexiones de superestructura ni de índice fraccionario. Tienen índices $(h,k,l)$ enteros en la celda del padre y pasan a estar permitidas porque se pierde un plano de deslizamiento o un eje helicoidal. Una reflexión que aparece aquí está solo *permitida* por la simetría; que se observe depende del factor de estructura de la estructura real de menor simetría.

Para una relación ***k* o isomorfa**, la pestaña enumera las nuevas reflexiones **indexadas en la celda del subgrupo** y clasifica cada una en la última columna:

- las **reflexiones de superestructura** aparecen porque la celda se amplió. Corresponden a índices *fraccionarios* del padre, mostrados entre paréntesis (p. ej. `(1/2 0 1)`);
- las **reflexiones liberadas** son enteras en la celda del padre, pero estaban prohibidas en ella. Se muestra la regla del padre levantada (incluida la pérdida de traslaciones de centrado, p. ej. la condición de $h+k+l$ par de un padre centrado $I$).

Las reflexiones permitidas tanto en el padre como en la hija (reflexiones fundamentales) no se enumeran. Si el tipo de grupo espacial de la hija no pudo identificarse, la pestaña indica que la predicción no es posible.

---

## Pestaña Grupos puntuales

Esta pestaña muestra el **diagrama de Hasse de los 32 tipos de grupos puntuales cristalográficos** (las clases cristalinas geométricas): qué tipo aparece como subgrupo de cuál. Cada nodo es un tipo de grupo puntual; el eje vertical es el orden del grupo (1 abajo, 48 arriba, en escala logarítmica), con los grupos puntuales trigonales y hexagonales a la izquierda y los cúbicos, tetragonales y ortorrómbicos a la derecha. Las 80 aristas son relaciones de subgrupo *maximal*, sin ningún tercer tipo entre ambos.

- El grupo puntual del grupo espacial que está explorando lleva un halo azul pálido y es el tipo *enfocado* por defecto.
- **Haga clic** en un nodo para enfocarlo: sus **tipos de subgrupos se resaltan en azul**, sus **tipos de supergrupos en naranja**, y los números sobre sus propias aristas son el **índice** (cociente de órdenes). Los tipos sin relación permanecen en gris. Hacer clic en el espacio vacío devuelve el foco al grupo puntual actual. Los clics no cambian el grupo espacial que está explorando.
- El rótulo de la parte superior muestra los símbolos de Hermann–Mauguin y Schoenflies del tipo enfocado, el orden del grupo $|G|$, cuántos de los 230 tipos de grupos espaciales le pertenecen y el número de sus tipos de subgrupos y supergrupos.

Un paso de subgrupo *t* en el árbol desciende aquí exactamente una arista, y su índice de grupos espaciales es igual al índice de la arista. Los pasos *k* e isomorfos permanecen en el mismo nodo.

![Pestaña Grupos puntuales](../../../assets/cap-es-auto/FormGroupRelations-tabPointGroups.png)

---

## Pestaña Elementos y posiciones

Esta pestaña muestra las operaciones conservadas y perdidas de la pestaña **Matriz** en dos figuras: a la izquierda, el [diagrama de elementos de simetría](symbols-and-diagrams.md#symmetry-element-diagram) del padre (ejes, planos y centros de inversión); a la derecha, el **diagrama de posiciones generales** del padre. En ambas, **lo que sobrevive en $H$ es negro, lo que se pierde es amarillo**, y la celda elemental es azul. La dirección de proyección (⟂ *a*, *b* o *c*) se elige automáticamente según el sistema cristalino del padre, y el encabezado indica la relación, su tipo y su índice, y la proyección.

**Izquierda — elementos de simetría.**

- Los elementos del padre que se pierden se dibujan en amarillo, y encima se dibujan en negro los elementos de simetría deducidos de las propias operaciones de $H$.
- Donde sobrevive un elemento de simetría de orden menor, solo se muestra su símbolo: si un eje de orden 4 conserva únicamente su eje de orden 2, aparece solo el **símbolo negro de orden 2**. Un elemento perdido se muestra en amarillo únicamente donde nada sobrevive en su posición.

Lo que se dibuja depende de cómo se relacione la celda del subgrupo con la del padre:

- **Misma celda convencional** : subgrupos *t*, y subgrupos *k* que solo eliminan vectores de centrado ($\det$ de la base de la subred $= 1$). La superposición es un único diagrama de la celda del padre. (En una relación de centrado en $I$ o $F$ $\to$ primitivo, los ejes helicoidales y los planos de deslizamiento generados por el centrado se vuelven amarillos.)
- **Ampliación de celda en el plano** : relaciones *k* o isomorfas cuya ampliación se sitúa en el plano *a*–*b* ($a'=n_a a$, $b'=n_b b$, con *c* inalterado) en un padre ortorrómbico, tetragonal o cúbico. La celda ampliada se dibuja (proyectada ⟂ *c*) como una cuadrícula $n_a\times n_b$ de teselas de la celda del padre, y **cada tesela se colorea de forma independiente**. Cuando la celda se duplica a lo largo de un eje, por ejemplo, una de cada dos copias de un elemento de simetría puede volverse amarilla.
- **En caso contrario** (ampliación a lo largo de $c$, cambios de celda oblicuos/no ortogonales, padres hexagonales/trigonales/monoclínicos) la simetría perdida no puede dibujarse sin ambigüedad en una proyección 2-D, por lo que la pestaña muestra una nota que remite a las pestañas **Dominios y maclas** y **Nuevas reflexiones**.

**Derecha — posiciones generales.** Los puntos, que en $G$ forman una sola órbita, se dividen en $H$ en $[G:H]$ subórbitas (véase la pestaña **División de órbita**). La subórbita que contiene el punto representativo se dibuja en **negro**; los puntos que dejan de ser equivalentes a él aparecen en **amarillo**. Si un círculo dividido (véase [A4.1](symbols-and-diagrams.md#diagrama-de-posiciones-generales)) contiene alguna posición perdida, **la línea divisoria y las etiquetas de altura correspondientes aparecen en amarillo**, y la coma toma el color del lado de la imagen especular. El coloreado solo se muestra cuando la celda convencional no cambia; en las relaciones que amplían la celda, el panel derecho muestra una nota.

Para los grupos espaciales R en la configuración de ejes romboédricos (Rho), ninguna de las dos figuras puede dibujarse y la pestaña muestra una nota en su lugar. Ambas están disponibles en la configuración de ejes hexagonales (Hex) del mismo grupo espacial R.

![Pestaña Elementos y posiciones](../../../assets/cap-es-auto/FormGroupRelations-tabElements.png)

---

## Limitaciones actuales

- **Los subgrupos isomorfos se enumeran hasta el límite del índice fijado en la barra de herramientas.** La serie continúa indefinidamente, así que una nota atenuada en gris de la rama indica el límite vigente. No está demostrado que la agrupación por el normalizador afín sea completa para todos los grupos: una órbita podría mostrarse dividida en varias filas, pero nunca se fusionan órbitas distintas.
- **Los supergrupos *k*** se calculan en segundo plano la primera vez que se usan. Hasta que están listos, el árbol muestra un nodo atenuado *"calculando…"* y el Diagrama una nota *"k: calculando…"*.

---

## Véase también

- [2. Información de simetría](../../2-symmetry-information.md) — la guía de la GUI que este apéndice explica.
- [A4.1. Símbolos de grupos espaciales y diagramas de simetría](symbols-and-diagrams.md) — el vocabulario de símbolos de Seitz y tipos geométricos usado en las pestañas Matriz y Dominios y maclas.
- [Apéndice A4. Simetría y grupos espaciales](index.md)
