# Spot ID v1

**Spot ID v1** (el antiguo **TEM ID**) busca ejes de zona candidatos a partir de la geometría de reflexiones, introducida numéricamente, de uno a tres patrones de difracción. La detección, el ajuste y la indexación de reflexiones sobre una imagen se realizan en [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-es-auto/FormSpotIDv1.png)

---

## Atajos de teclado y ratón

En Spot ID v1 se introduce la geometría de las reflexiones mediante **valores numéricos**, como en el antiguo *TEM ID*. Para cargar una imagen, ampliarla con el ratón, detectar reflexiones o seleccionarlas a mano, use [Spot ID v2](11-spot-id-v2.md). Spot ID v1 carece de visor de imágenes. F1 abre la ayuda tanto en la ventana de entrada de datos como en la de resultados. En esta última también se puede hacer doble clic como se indica a continuación.

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| Doble clic en una fila de la lista de resultados | Seleccionar ese cristal y rotarlo al eje de zona correspondiente |

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver de un vistazo todas las ventanas.

---

## Búsqueda de eje de zona a partir de la geometría de reflexiones (antiguo TEM ID)

Cuando no dispone de una imagen para cargar, todavía puede buscar ejes de zona candidatos introduciendo a mano la geometría de un patrón de difracción de electrones de área seleccionada (SAED). Introduzca las condiciones de observación TEM y la geometría de las reflexiones, y luego pulse **Buscar eje de zona** de una foto (o **Buscar ejes de zona a partir de dos/tres patrones** para usar varias fotos a la vez) para encontrar orientaciones cristalinas candidatas.

### Condición TEM

Introduzca **Volt. acel.** (kV, por defecto 200) y **Longitud de cámara** (mm, por defecto 1000). La **Longitud de onda** (nm) se calcula a partir del voltaje y se muestra como solo lectura.

### Foto 1, 2, 3

Introduzca la geometría de las reflexiones de difracción.

- Para introducir la distancia entre reflexiones en el detector, use la casilla **mm**.
- Introduzca el espaciado interplanar *d* en la casilla **Å**, o la longitud del vector de la red recíproca 1/*d* en la casilla **nm⁻¹** (por ejemplo, *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹).

**Modo Tres lados** : Introduzca las longitudes de los tres lados de un triángulo cuyo vértice es el direct spot.

**Modo Dos lados y un ángulo** : Introduzca las longitudes de dos lados (incluyendo el direct spot) y el ángulo entre ellos.

- Tolerancias (las casillas **±**) : cada longitud tiene una tolerancia en % (0–50, por defecto 5) y θ, en grados (0–30, por defecto 3). El valor que no se introduce (θ en el modo de tres lados, l3 en el modo de dos lados) se calcula y se muestra, y junto a las entradas se dibuja un esquema del patrón resultante.
- **Condiciones del portamuestras** : **Tilt 1** / **Tilt 2** (°) del portamuestras goniométrico con los que se tomó la foto, cada uno con una tolerancia (0–10°, por defecto 3°). Se calculan y muestran los ángulos entre los ajustes del portamuestras de las distintas fotos.
- **Foto 2** / **Foto 3** : habilitan la segunda y la tercera foto. Las casillas entre fotos copian la longitud de l1 (o l2) de la foto anterior a la siguiente y bloquean el campo correspondiente. La búsqueda no exige que coincidan los índices de las reflexiones.
- **Buscar eje de zona** busca en una sola foto. **Buscar ejes de zona a partir de dos patrones** / **Buscar ejes de zona a partir de tres patrones** buscan combinaciones coherentes con las fotos y con los ángulos de inclinación del portamuestras entre ellas. La foto 3 solo se usa cuando **Foto 3** está marcada y todos sus valores están introducidos, y en caso contrario se usan dos fotos. En la tabla de resultados de una sola foto (**Buscar eje de zona**) se muestran siempre g1, d1, g2 y d2, más g3 y d3 en el modo de tres lados o θ en el modo de dos lados y un ángulo. <!-- 261105Cl 監査: buttonSearchAll_Click (afd65e0)、FormSpotIDv1Results.SetDataSet (46d91db) --> La búsqueda recorre todos los cristales seleccionados en la lista de la ventana principal (la selección múltiple está habilitada mientras Spot ID v1 está abierto). Si se encuentran más de 1000 candidatos, no se muestra la lista y se pide que se restrinjan los criterios de búsqueda. Si hay entre 1 y 1000 candidatos, se abre la ventana de resultados. Si no hay ninguno, aparece un mensaje. Haga doble clic en una fila para seleccionar el cristal y rotarlo a esa orientación. El signo de cada eje de zona candidato sigue la convención de los libros de texto **g**₁ × **g**₂, por lo que está invertido respecto a las versiones anteriores a 2026-11 (la orientación es la misma). <!-- 261106Cl 作者の決定 B16 -->

---

## Véase también

- [Spot ID v2](11-spot-id-v2.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Ventana principal](0-main-window.md)
- [Base de datos de cristales](1-crystal-database.md)
- [Simulación EBSD](12-ebsd-simulation.md)
