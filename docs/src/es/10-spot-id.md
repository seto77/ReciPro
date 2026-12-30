# Spot ID v1

**Spot ID v1** (el antiguo **TEM ID**) busca ejes de zona candidatos a partir de las distancias y los ángulos entre reflexiones de uno a tres patrones de difracción, introducidos como números. La detección, el ajuste y la indexación de reflexiones sobre una imagen se realizan en [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-es-auto/FormSpotIDv1.png)

---

## Atajos de teclado y ratón

<kbd>F1</kbd> abre esta página. Haga doble clic en una fila de la lista de resultados para seleccionar ese cristal y rotarlo al eje de zona correspondiente.

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver de un vistazo todas las ventanas.

---

## Búsqueda de eje de zona a partir de la geometría de reflexiones (antiguo TEM ID)

Introduzca las condiciones de observación TEM y la geometría de las reflexiones, y luego pulse **Buscar eje de zona** de una foto, o **Buscar ejes de zona a partir de dos/tres patrones** para usar varias fotos a la vez.

### Condición TEM

Introduzca **Volt. acel.** (kV, por defecto 200) y **Longitud de cámara** (mm, por defecto 1000). La **Longitud de onda** (nm) se calcula a partir del voltaje y se muestra como solo lectura.

### Foto 1, 2, 3

Especifique de una de estas dos maneras el triángulo formado por el direct spot (000) y dos reflexiones de difracción.

- **Modo Tres lados** : introduzca las longitudes de los tres lados. El ángulo θ se calcula.
- **Modo Dos lados y un ángulo** : introduzca las distancias del direct spot a las dos reflexiones de difracción y el ángulo entre ellas. El tercer lado l3 se calcula.

Introduzca una longitud en la casilla **mm** (distancia entre reflexiones en el detector), en la casilla **Å** (espaciado interplanar *d*) o en la casilla **nm⁻¹** (longitud recíproca 1/*d*), por ejemplo, *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹.

- Tolerancias (las casillas **±**) : en % para cada longitud (0–50, por defecto 5) y en grados para θ (0–30, por defecto 3).
- **Condiciones del portamuestras** : **Tilt 1** / **Tilt 2** (°) del portamuestras goniométrico con los que se tomó la foto, cada uno con una tolerancia (0–10°, por defecto 3°). Se calculan y muestran los ángulos entre los ajustes del portamuestras de las distintas fotos.
- **Foto 2** / **Foto 3** : habilitan la segunda y la tercera foto. Las casillas entre fotos copian la longitud de l1 (o l2) de la foto anterior a la siguiente y bloquean el campo correspondiente. La búsqueda no exige que coincidan los índices de las dos reflexiones.
- **Buscar eje de zona** usa solo los valores de una foto. **Buscar ejes de zona a partir de dos patrones** / **Buscar ejes de zona a partir de tres patrones** buscan combinaciones coherentes con las fotos y con los ángulos de inclinación del portamuestras entre ellas. La foto 3 solo se usa cuando **Foto 3** está marcada y todos sus valores están introducidos.
- La búsqueda recorre todos los cristales seleccionados en la lista de la ventana principal (la selección múltiple está habilitada mientras Spot ID v1 está abierto). Si se encuentran más de 1000 candidatos, no se muestra la lista y se pide que se restrinjan los criterios de búsqueda.
- El signo de cada eje de zona sigue **g**₁ × **g**₂.

---

## Véase también

- [Spot ID v2](11-spot-id-v2.md)
- [Simulador de difracción](7-diffraction-simulator/index.md)
- [Ventana principal](0-main-window.md)
- [Base de datos de cristales](1-crystal-database.md)
- [Simulación EBSD](12-ebsd-simulation.md)
