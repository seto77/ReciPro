---
title: Macro
---

# Macro

ReciPro incluye un sistema de macros basado en **IronPython** para automatizar operaciones con cristales, simulaciones de difracción y simulaciones de imágenes mediante scripts.

![Editor de macros](../../assets/cap-es-auto/FormMacro.png)

En la captura de pantalla anterior, **Mostrar ejemplos** está activado, por lo que se muestran las macros de ejemplo integradas.

---

## Atajos de teclado y ratón

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Guardar el texto del editor en la macro seleccionada si el campo de nombre coincide con el nombre de esa macro |
| <kbd>F10</kbd> | Avanzar un paso (durante la ejecución paso a paso) |
| Doble clic en una fila de la lista de ayuda de funciones | Insertar la firma de esa función en el cursor |
| Soltar un archivo `.mcr` sobre la ventana | Cargarlo en el editor y añadirlo a la lista de macros (el nombre del archivo pasa a ser el nombre de la macro) |

→ Consulte **[21. Atajos de teclado y ratón](../21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Resumen

- **Lenguaje**: Python 3 (IronPython 3.4)
- **Almacenamiento**: Registro de Windows (persiste entre sesiones)
- **Acceso**: **Macro > Editor** en el menú de la ventana principal abre el editor de macros. Cada macro de la lista es también un elemento del menú **Macro**; al elegirla, esa macro se ejecuta directamente

---

## Ventana del editor

| Área | Propósito |
|------|---------|
| **Lista de macros** (izquierda) | Macros almacenadas. `Add` añade una nueva macro, `Replace` sobrescribe la seleccionada, `Delete` la elimina. Los botones ↑ y ↓ cambian el orden de las macros. |
| **Campo de nombre** (arriba) | Identificador de la macro que se está editando. |
| **Menú File** | **Load file...** lee un archivo `.mcr` (UTF-8) y lo añade a la lista; **Save file...** escribe el texto del editor en un archivo `.mcr`. |
| **Área de código** (derecha) | Editor de código Python con margen de números de línea, sangría automática y ventana emergente de ayuda de sintaxis. |
| **Tabla de funciones integradas** (abajo) | Las funciones/propiedades integradas de ReciPro, cada una con una descripción de ayuda. |
| **Barra de estado** (parte inferior) | Muestra la posición actual del cursor como `Line N, Col M`. |
| **Panel de depuración** (visible durante la ejecución paso a paso) | Lista las variables locales en la línea actual. |

La barra de título muestra **`Macro*`** (con un asterisco) mientras haya cambios sin guardar.

### Macros de ejemplo

Al activar **Mostrar ejemplos** (arriba a la izquierda), su lista de macros se reemplaza temporalmente por las macros de ejemplo integradas (bucles y condicionales, rotación y orientación, recorrido de la lista de cristales, simulación de difracción/imagen, series de inclinación/energía y más); al desactivarlo se restauran las suyas. Los ejemplos son de solo lectura, pero se pueden copiar.

---

## Funciones de edición

- **Sangría automática**: <kbd>ENTER</kbd> inicia la siguiente línea con la sangría de la línea actual. Tras una línea que termina con `:` (`def`/`if`/`for`/etc.), se añade un nivel más (4 espacios).
- **Retroceso inteligente**: Dentro de los espacios iniciales, <kbd>BACKSPACE</kbd> elimina un nivel de sangría completo (4 espacios).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: Insertar / quitar un nivel de sangría en el cursor, o en todas las líneas seleccionadas.
- **Autocompletado**: A medida que escribe, una ventana emergente lista los nombres de funciones y las palabras clave del lenguaje que coinciden, con una descripción emergente de la entrada resaltada. Las teclas de flecha navegan, <kbd>ENTER</kbd> o <kbd>TAB</kbd> acepta, <kbd>ESC</kbd> cancela.

---

## Ejecución de macros

- **Run macro** ejecuta el código hasta el final. No se puede interrumpir.
- **Step by step** interrumpe la ejecución antes de cada línea y muestra las variables locales en el panel de depuración. Pulse <kbd>F10</kbd> o el botón **Next step (F10)** para avanzar, o **Stop** para detener la ejecución.

---

## Compatibilidad con el lenguaje Python

Las macros se ejecutan en **IronPython 3.4**, por lo que no todas las características de Python están disponibles.

### Importado previamente

- **`math`** : use `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. sin `import`.

### Utilizable

- Control de flujo: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literales: `True`, `False`, `None`
- Funciones integradas: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- La disponibilidad de los módulos de la biblioteca estándar distintos de `math` depende del entorno de ejecución.

### Salida y archivos

- **`print()`** : el editor de macros no muestra la salida. Consulte los valores con **Step by step** en el panel de depuración. La salida se puede capturar al ejecutar la macro con la opción `/o` de la línea de comandos, a través de la [canalización con nombre](3-external-control.md) o mediante un [asistente de IA](4-ai-mcp.md#own-macros).
- **E/S de archivos** (`open`, `with open`) : use en su lugar las funciones `ReciPro.File.*`.

### Funciones no disponibles

- **`input()`** : no hay entrada estándar.
- **Paquetes de extensión en C**: `numpy`, `scipy`, `pandas`, `matplotlib` — no compatibles con IronPython.

---

## Acceso a la API

Las clases integradas de la API de macros son campos de **`ReciPro`**:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristal actual: leer, crear, editar
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): detección de puntos y búsqueda de orientación
ReciPro.StructureViewer.*  # Exportación de imágenes y modelos 3D (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: orientación a partir de un patrón medido, patrones calculados
ReciPro.ApiVersion     # Versión de la API de macros (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

La ventana emergente de autocompletado inserta la forma completa `ReciPro.Class.Member`, por lo que rara vez necesita escribir el prefijo a mano.

Consulte [20.1. Funciones integradas](1-built-in-functions.md) para la referencia completa de la API.

---

## Mensajes de error

Cuando una macro falla, un cuadro de diálogo muestra el traceback de Python:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

El editor selecciona automáticamente la línea indicada en el traceback (el marco más interno). Los errores de sintaxis se notifican con números de línea antes de que comience la ejecución.

---

## Véase también

- [20.1. Funciones integradas](1-built-in-functions.md)
- [20.2. Ejemplos](2-examples.md)
- [20.3. Control externo (línea de comandos y canalización con nombre)](3-external-control.md)
- [20.4. Uso de ReciPro con asistentes de IA (MCP)](4-ai-mcp.md)
