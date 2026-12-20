---
title: Macro
---

# Macro

ReciPro incluye un sistema de macros basado en **IronPython** para automatizar operaciones con cristales, simulaciones de difracción y simulaciones de imágenes mediante scripts.

![Editor de macros](../../assets/cap-es-auto/FormMacro.png)

En la captura de pantalla anterior, **Mostrar ejemplos** está activado, por lo que se muestran las macros de ejemplo integradas. La lista de macros está a la izquierda, el editor de código a la derecha y una tabla de ayuda de las funciones integradas en la parte inferior.

---

## Atajos de teclado y ratón

| Atajo | Acción |
|----------|--------|
| <kbd>F1</kbd> | Abrir esta página del manual en línea |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Guardar el texto del editor en la macro seleccionada si el campo de nombre coincide con el nombre de esa macro |
| <kbd>F10</kbd> | Avanzar un paso (durante la ejecución paso a paso) |
| Doble clic en una fila de la lista de ayuda de funciones | Insertar la firma de esa función en el cursor |
| Soltar un archivo `.mcr` sobre la ventana | Cargarlo en el editor y añadirlo a la lista de macros (el nombre del archivo pasa a ser el nombre de la macro) |

Los botones **Run macro**, **Step by step** y **Stop** no tienen atajo de teclado. Tras iniciar la ejecución con **Step by step**, avance con **Next step (<kbd>F10</kbd>)**.

→ Consulte **[21. Atajos de teclado y ratón](../21-shortcuts.md)** para ver todas las ventanas de un vistazo.

---

## Resumen

Las macros se escriben con sintaxis de Python. Utilizando las clases y funciones integradas de ReciPro, puede realizar mediante programación las mismas operaciones disponibles a través de la GUI.

- **Lenguaje**: Python 3 (IronPython 3.4)
- **Almacenamiento**: Binario comprimido en el Registro de Windows (persiste entre sesiones)
- **Acceso**: **Macro > Editor** en el menú de la ventana principal abre el editor de macros. Cada macro de la lista se añade también como elemento del menú **Macro**; al elegirla, esa macro se ejecuta directamente

---

## Ventana del editor

El editor de macros consta de las siguientes áreas:

| Área | Propósito |
|------|---------|
| **Lista de macros** (izquierda) | Macros almacenadas. `Add` añade una nueva macro, `Replace` sobrescribe la seleccionada, `Delete` la elimina. Los botones ↑ y ↓ cambian el orden de las macros. |
| **Campo de nombre** (arriba) | Identificador de la macro que se está editando. |
| **Menú File** | **Load file...** lee un archivo `.mcr` (UTF-8) y lo añade a la lista; **Save file...** escribe el texto del editor en un archivo `.mcr`. |
| **Área de código** (derecha) | Editor de código Python con margen de números de línea, sangría automática y ventana emergente de ayuda de sintaxis. |
| **Tabla de funciones integradas** (abajo) | Lista de las funciones/propiedades integradas que proporciona ReciPro, cada una con una descripción de ayuda. Una referencia mientras se escribe código. |
| **Barra de estado** (parte inferior) | Muestra la posición actual del cursor como `Line N, Col M`. |
| **Panel de depuración** (visible durante la ejecución paso a paso) | Lista las variables locales en la línea actual. |

La barra de título muestra **`Macro*`** (con un asterisco) mientras haya cambios sin guardar, y vuelve a **`Macro`** tras Add / Replace / <kbd>CTRL</kbd>+<kbd>S</kbd>.

### Macros de ejemplo

Al activar **Mostrar ejemplos** (arriba a la izquierda), su lista de macros se reemplaza temporalmente por las macros de ejemplo integradas (bucles y condicionales básicos, funciones matemáticas, rotación/alineación, recorrido de la lista de cristales, simulación de difracción/imagen, series de inclinación/energía, información de reflexiones y más). Los ejemplos son de solo lectura y se muestran en el idioma actual de la interfaz; utilícelos para aprender o como punto de partida para copiar. Al desactivarlo se restauran sus propias macros.

---

## Funciones de edición

- **Sangría automática**: Cuando pulsa <kbd>ENTER</kbd>, la siguiente línea hereda los espacios iniciales de la línea actual. Si la línea termina con `:` (tras `def`/`if`/`for`/etc.), se añade automáticamente un nivel de sangría adicional (4 espacios).
- **Retroceso inteligente**: Dentro de los espacios iniciales, <kbd>BACKSPACE</kbd> elimina un nivel de sangría completo (4 espacios) en lugar de un solo carácter.
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**:
  - Sin selección: insertar / quitar un nivel de sangría en el cursor.
  - Selección de varias líneas: sangrar / quitar sangría de todas las líneas seleccionadas a la vez.
- **Autocompletado**: A medida que escribe, una ventana emergente lista los nombres de funciones y las palabras clave del lenguaje que coinciden. Las teclas de flecha navegan, <kbd>ENTER</kbd> o <kbd>TAB</kbd> acepta, <kbd>ESC</kbd> cancela.
- **Ayuda mediante tooltip**: Al pasar el ratón sobre una entrada de autocompletado seleccionada se muestra su documentación.

### Atajos de teclado

| Atajo | Acción |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Sobrescribir la macro seleccionada si el campo de nombre coincide con su nombre |
| <kbd>F10</kbd> | Avanzar a la siguiente línea (durante la ejecución paso a paso) |
| <kbd>ENTER</kbd> | Insertar salto de línea con sangría automática |
| <kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd> | Sangrar / quitar sangría |
| <kbd>BACKSPACE</kbd> | Eliminar un nivel de sangría si está dentro de los espacios iniciales |
| <kbd>CTRL</kbd>+<kbd>↑</kbd> / <kbd>CTRL</kbd>+<kbd>↓</kbd> | No disponible — use los botones ↑ y ↓ para reordenar las macros |

---

## Ejecución de macros

Dos modos de ejecución:

- **Run macro** ejecuta el código hasta el final. Si se produce un error, aparece un cuadro con la traza de Python y se resalta en el editor la línea que lo provocó.
- **Step by step** interrumpe la ejecución antes de cada línea. El panel de depuración muestra las variables locales. Pulse <kbd>F10</kbd> o el botón **Next step (F10)** para avanzar, o **Stop** para detener la ejecución.

**Stop** solo funciona en el modo **Step by step**. No se puede interrumpir una macro iniciada con **Run macro** porque IronPython no atiende a `CancellationToken` y todo el código se ejecuta en el hilo de la interfaz.

---

## Compatibilidad con el lenguaje Python

Este entorno de macros es **IronPython 3.4**. No todas las características de Python tienen sentido aquí.

### Importado previamente

- **`math`** se importa al inicio. Use `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. directamente.

### Utilizable

- Control de flujo: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literales: `True`, `False`, `None`
- Funciones integradas: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- El módulo `math` ya está importado. La disponibilidad de otros módulos de la biblioteca estándar depende del entorno de ejecución.

Estos elementos básicos están registrados previamente en la ventana emergente de autocompletado, por lo que puede descubrirlos escribiendo las primeras letras.

### Salida y archivos

- **`print()`** : el editor de macros no muestra la salida. Consulte los valores con **Step by step** en el panel de depuración. Si ejecuta la macro desde fuera del editor, puede capturar la salida con la opción `/o` de la línea de comandos, a través de la [canalización con nombre](3-external-control.md) o mediante un [asistente de IA](4-ai-mcp.md#own-macros).
- **Archivos** : use `ReciPro.File.*` para leer y escribir cristales y texto. Si utiliza `open()` de Python, hágalo en un bloque `with open(...)` para que el archivo se cierre.

### Funciones no disponibles

- **`input()`** : no hay entrada estándar.
- **Paquetes de extensión en C**: `numpy`, `scipy`, `pandas`, `matplotlib` — no compatibles con IronPython.

---

## Acceso a la API

La API de macros de ReciPro se expone bajo el nombre de nivel superior **`ReciPro`**. Cada clase integrada es un campo de `ReciPro`:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Cristal actual: leer, crear, editar
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): detección de puntos y búsqueda de orientación
ReciPro.StructureViewer.*  # Visor de estructura: exportación de imagen y modelo 3D
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.ApiVersion     # Versión de la API de macros (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

La ventana emergente de autocompletado siempre muestra la forma completa `ReciPro.Class.Member` y la inserta literalmente, por lo que rara vez necesita escribir el prefijo a mano.

Consulte [20.1. Funciones integradas](1-built-in-functions.md) para la referencia completa de la API.

---

## Mensajes de error

Cuando una macro falla, un cuadro de diálogo muestra el traceback de Python en el formato estándar:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

El editor selecciona automáticamente la línea indicada en el traceback (el marco más interno), de modo que puede corregir el problema de inmediato. Los errores de sintaxis también se notifican con números de línea, antes de que comience la ejecución.

---

## Véase también

- [20.1. Funciones integradas](1-built-in-functions.md)
- [20.2. Ejemplos](2-examples.md)
- [20.3. Control externo (línea de comandos y canalización con nombre)](3-external-control.md)
- [20.4. Uso de ReciPro con asistentes de IA (MCP)](4-ai-mcp.md)
