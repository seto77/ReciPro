---
title: Macro
---

# Macro

ReciPro includes an **IronPython**-based macro system for automating crystal operations, diffraction simulations, and image simulations through scripting.

![Macro editor](../../assets/cap-en-auto/FormMacro.png)

The screenshot above has **Show samples** turned on, displaying the built-in sample macros.

---

## Keyboard & mouse shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Save the editor text to the selected entry if the name field matches that entry's name |
| <kbd>F10</kbd> | Advance one step (during step-by-step execution) |
| Double-click a row in the function-help list | Insert that function's signature at the caret |
| Drop a `.mcr` file on the window | Load it into the editor and add it to the macro list (the file name becomes the macro name) |

→ See **[21. Keyboard & mouse shortcuts](../21-shortcuts.md)** for every window at a glance.

---

## Overview

- **Language**: Python 3 (IronPython 3.4)
- **Storage**: Windows Registry (persists across sessions)
- **Access**: **Macro > Editor** in the main-window menu opens the macro editor. Every macro in the list is also an item of the **Macro** menu; choosing it runs that macro directly

---

## Editor window

| Area | Purpose |
|------|---------|
| **Macro list** (left) | Stored macros. `Add` appends a new macro, `Replace` overwrites the selected one, `Delete` removes it. The ↑ and ↓ buttons reorder the list. |
| **Name field** (top) | Identifier of the macro being edited. |
| **File menu** | **Load file** reads a `.mcr` file (UTF-8) and adds it to the list; **Save file** writes the editor text to a `.mcr` file. |
| **Code area** (right) | Python code editor with line-number gutter, auto-indent, syntax help popup. |
| **Built-in function table** (bottom) | The built-in functions/properties of ReciPro, with a Help description for each. |
| **Status bar** (very bottom) | Shows the current caret position as `Line N, Col M`. |
| **Debug panel** (visible during Step execution) | Lists local variables at the current line. |

The title bar shows **`Macro*`** (with an asterisk) while there are unsaved edits.

### Sample macros

Turning on **Show samples** (top-left) temporarily replaces your macro list with the built-in sample macros (loops and conditionals, rotation and orientation, scanning the crystal list, diffraction/image simulation, tilt/energy series, and more); turning it off restores your own. The samples are read-only, but you can copy them.

---

## Editing features

- **Auto-indent**: <kbd>ENTER</kbd> starts the next line with the indent of the current line. After a line that ends with `:` (`def`/`if`/`for`/etc.), one more level (4 spaces) is added.
- **Smart Backspace**: Inside leading whitespace, <kbd>BACKSPACE</kbd> removes a full indent level (4 spaces).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: Insert / remove one indent level at the caret, or on every selected line.
- **Autocomplete**: As you type, a popup lists matching function names and language keywords, with a tooltip that describes the highlighted entry. Arrow keys navigate, <kbd>ENTER</kbd> or <kbd>TAB</kbd> accepts, <kbd>ESC</kbd> cancels.

---

## Running macros

- **Run macro**: Execute the code to the end. It cannot be interrupted.
- **Step by step**: Pause before each line, with the local variables in the debug panel. Use <kbd>F10</kbd> or the **Next step (F10)** button to advance, or **Stop** to abort.

---

## Python language support

Macros run on **IronPython 3.4**, so not all Python features are available.

### Pre-imported

- **`math`** : use `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. without `import`.

### Usable

- Control flow: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literals: `True`, `False`, `None`
- Built-in functions: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- The availability of standard library modules other than `math` depends on the execution environment.

### Output and files

- **`print()`** : the macro editor does not display the output. To inspect values, use **Step by step** and the debug panel. The output can be captured when the macro is run with the command-line option `/o`, through the [named pipe](3-external-control.md) or by an [AI assistant](4-ai-mcp.md#own-macros).
- **File I/O** (`open`, `with open`) : use the `ReciPro.File.*` functions instead.

### NOT usable

- **`input()`** : there is no standard input.
- **C-extension packages**: `numpy`, `scipy`, `pandas`, `matplotlib` — not compatible with IronPython.

---

## API access

The built-in classes of the macro API are fields of **`ReciPro`**:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Current crystal: read, create, edit
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): spot detection and orientation search
ReciPro.StructureViewer.*  # Image and 3D model export (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: orientation from a measured pattern, calculated patterns
ReciPro.ApiVersion     # Macro API revision (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

The autocomplete popup inserts the full `ReciPro.Class.Member` form, so you rarely need to type the prefix by hand.

See [20.1. Built-in functions](1-built-in-functions.md) for the complete API reference.

---

## Error messages

When a macro fails, a dialog shows the Python traceback:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

The editor automatically selects the line reported in the traceback (the innermost frame). Syntax errors are reported with line numbers before execution starts.

---

## See also

- [20.1. Built-in functions](1-built-in-functions.md)
- [20.2. Examples](2-examples.md)
- [20.3. External control (command line & named pipe)](3-external-control.md)
- [20.4. Using ReciPro with AI assistants (MCP)](4-ai-mcp.md)
