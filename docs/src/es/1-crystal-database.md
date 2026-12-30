# Base de datos de cristales

La **Base de datos de cristales** busca e importa estructuras cristalinas de dos fuentes, seleccionables (también a la vez) mediante las casillas **AMCSD** y **COD**:

- **AMCSD** : la [American Mineralogist Crystal Structure Database](https://www.rruff.net/) incluida (más de 20.000 estructuras).
- **COD** : la [Crystallography Open Database](https://www.crystallography.net/cod/). No se incluye con el instalador; el archivo se descarga automáticamente en el primer uso, y de nuevo cada vez que el del servidor sea más reciente.

Cite las siguientes referencias cuando las utilice.

Al utilizar **AMCSD**:

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

Al utilizar **COD**:

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Base de datos de cristales](../assets/cap-es-auto/FormCrystalDatabase.png)

---

## Atajos de teclado y ratón

<kbd>F1</kbd> abre esta página. <kbd>ENTER</kbd> en cualquier campo de búsqueda ejecuta la búsqueda, igual que el botón **Buscar**.

→ Consulte **[21. Atajos de teclado y ratón](21-shortcuts.md)** para ver de un vistazo todas las ventanas.

---

## Tabla

![Tabla de la base de datos de cristales](../assets/cap-es-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Muestra los cristales que cumplen los criterios de búsqueda. Haga clic en una fila para cargar el cristal en **Información del cristal** de la ventana principal. Allí, pulse **↑ Añadir ↑** para agregarlo al final de la **Lista de cristales** o **↑ Reemplazar ↑** para sobrescribir la entrada seleccionada.

---

## Opciones de búsqueda

![Opciones de búsqueda](../assets/cap-es-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Introduzca los criterios y pulse el botón **Buscar** o la tecla <kbd>ENTER</kbd>. Solo se muestran los cristales que cumplen todos los criterios marcados.

### Name

Coincidencia de texto libre con el nombre del cristal (parcial, sin distinguir entre mayúsculas y minúsculas).

### Elementos {#element}

Pulse el botón **Tabla periódica** para abrir el selector de elementos. Cada clic en un botón de elemento lo pasa al estado siguiente:

- **puede incluir o no** (predeterminado: amarillo)
- **debe incluir** (azul)
- **debe excluir** (rojo)

Un cristal debe contener todos los elementos marcados como *debe incluir* y ninguno de los marcados como *debe excluir*; mientras el criterio **Elementos** está activo, se excluyen las entradas sin datos atómicos. Los tres botones de la parte superior ponen todos los elementos en el mismo estado con un solo clic.

### Referencia

Coincidencia de texto libre (parcial, sin distinguir mayúsculas y minúsculas) con los metadatos de la publicación: título del artículo, nombre de la revista y lista de autores.

### Sistema cristalino

Restringe la búsqueda a un sistema cristalino específico (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). El primer elemento, *Unknown*, no aplica ninguna restricción.

### Búsqueda por parámetros de celda

![Búsqueda por parámetros de celda](../assets/cap-es-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Introduzca las constantes reticulares objetivo *a*, *b*, *c* (Å) y *α*, *β*, *γ* (°) y los errores admisibles: una tolerancia relativa (±%) común a *a*, *b*, *c* y una tolerancia absoluta (±°) común a los ángulos. Un valor de 0 significa que ese parámetro se ignora.

### Dist. interpl.

Introduzca hasta tres distancias interplanares *d* (Å; marque cada una para usarla), cada una con una tolerancia relativa (±%). Un cristal coincide cuando cada valor introducido concuerda con una de sus reflexiones más intensas (hasta 16, ordenadas por intensidad de difracción de polvo de rayos X a λ = 1.54 Å). Con **Ignorar factor de dispersión** marcado, los valores se comparan en cambio con todas las distancias *d* geométricamente posibles de la celda elemental (incluidas las reflexiones sistemáticamente ausentes); es útil cuando solo se conocen las posiciones de los picos.

### Densidad

Filtra por densidad de masa (g/cm³) dentro de una tolerancia relativa (±%).

---

## Véase también

- [Ventana principal](0-main-window.md)
- [Información de simetría](2-symmetry-information.md)
- [Interacción del haz](3-beam-interaction.md)
- [Visor de estructura](5-structure-viewer.md)
