---
title: Macro
---

# Macro

ReciPro includes an **IronPython**-based macro system for automating crystal operations, diffraction simulations, and image simulations through scripting.

![Macro editor](../../assets/cap-en-auto/FormMacro.png)

The screenshot above has **Show samples** turned on, displaying the built-in sample macros. The macro list is on the left, the code editor on the right, and a built-in-function help table at the bottom.

---

## Keyboard & mouse shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Save the editor text to the selected entry if the name field matches that entry's name |
| <kbd>F10</kbd> | Advance one step (during step-by-step execution) |
| Double-click a row in the function-help list | Insert that function's signature at the caret |
| Drop a `.mcr` file on the window | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMacro.cs:ReadMacroFile) --> Load it into the editor and add it to the macro list (the file name becomes the macro name) |

**Run macro**, **Step by step**, and **Stop** are buttons (no key accelerator). After starting **Step by step**, advance with **Next step** (<kbd>F10</kbd>).

→ See **[21. Keyboard & mouse shortcuts](../21-shortcuts.md)** for every window at a glance.

---

## Overview

Macros are written in Python syntax. Using ReciPro's built-in classes and functions, you can programmatically perform the same operations available through the GUI.

- **Language**: Python 3 (IronPython 3.4)
- **Storage**: Compressed binary in Windows Registry (persists across sessions)
- **Access**: **Macro > Editor** in the main-window menu opens the macro editor. Every macro in the list is also added as an item of the **Macro** menu; choosing it runs that macro directly <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMain.cs:editorToolStripMenuItem_Click/SetMacroToMenu) -->

---

## Editor window

The macro editor is made up of the following areas:

| Area | Purpose |
|------|---------|
| **Macro list** (left) | Stored macros. `Add` appends a new macro, `Replace` overwrites the selected one, `Delete` removes it. The ↑ and ↓ buttons reorder the list. |
| **Name field** (top) | Identifier of the macro being edited. |
| **File menu** | <!-- 261105Cl コードから起こした修正。別担当がコードと再照合済み (誤りは訂正) (根拠: FormMacro.cs:loadToolStripMenuItem_Click/saveToolStripMenuItem_Click) --> **Load file** reads a `.mcr` file (UTF-8) and adds it to the list; **Save file** writes the editor text to a `.mcr` file. |
| **Code area** (right) | Python code editor with line-number gutter, auto-indent, syntax help popup. |
| **Built-in function table** (bottom) | List of the built-in functions/properties provided by ReciPro, with a Help description for each. A reference while writing code. |
| **Status bar** (very bottom) | Shows the current caret position as `Line N, Col M`. |
| **Debug panel** (visible during Step execution) | Lists local variables at the current line. |

The title bar shows **`Macro*`** (with an asterisk) while there are unsaved edits, and reverts to **`Macro`** after Add / Replace / <kbd>CTRL</kbd>+<kbd>S</kbd>.

### Sample macros

Turning on **Show samples** (top-left) temporarily replaces your macro list with the built-in sample macros (basic loop and conditionals, math functions, rotation/alignment, scanning the crystal list, diffraction/image simulation, tilt/energy series, spot info, and more). The samples are read-only and shown in the current UI language; use them for learning or as a starting point to copy. Turning it off restores your own macros.

---

## Editing features

- **Auto-indent**: When you press <kbd>ENTER</kbd>, the next line inherits the current line's leading whitespace. If the line ends with `:` (after `def`/`if`/`for`/etc.), one extra indent level (4 spaces) is added automatically.
- **Smart Backspace**: Inside leading whitespace, <kbd>BACKSPACE</kbd> removes a full indent level (4 spaces) instead of a single character.
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**:
  - No selection: insert / remove one indent level at the caret.
  - Multi-line selection: indent / outdent every selected line at once.
- **Autocomplete**: As you type, a popup lists matching function names and language keywords. Arrow keys navigate, <kbd>ENTER</kbd> or <kbd>TAB</kbd> accepts, <kbd>ESC</kbd> cancels.
- **Tooltip help**: Hovering a selected autocomplete entry shows its documentation.

### Keyboard shortcuts

| Shortcut | Action |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Overwrite the selected macro if the name field matches the selected macro's name |
| <kbd>F10</kbd> | Step to the next line (during Step execution) |
| <kbd>ENTER</kbd> | Insert newline with auto-indent |
| <kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd> | Indent / outdent |
| <kbd>BACKSPACE</kbd> | Delete one indent level if inside leading whitespace |
| <kbd>CTRL</kbd>+<kbd>↑</kbd> / <kbd>CTRL</kbd>+<kbd>↓</kbd> | N/A — use the ↑ and ↓ buttons to reorder macros |

---

## Running macros

Two run modes:

- **Run macro**: Execute the code to the end. Errors pop up a dialog showing the Python traceback and highlight the offending line in the editor.
- **Step by step**: Pause before each line. The debug panel shows local variables. Use <kbd>F10</kbd> (or the **Next step (F10)** button) to advance, or **Stop** to abort.

**Stop** only works during Step mode (standard Run macro execution cannot be interrupted because IronPython does not honour `CancellationToken` and everything runs on the UI thread).

---

## Python language support

This macro environment is **IronPython 3.4**. Not all Python features are meaningful here.

### Pre-imported

- **`math`** is imported at startup. Use `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)`, etc. directly.

### Usable

- Control flow: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literals: `True`, `False`, `None`
- Built-in functions: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- `math` is already imported. The availability of other standard library modules depends on the execution environment.

These basics are pre-registered in the autocomplete popup, so you can discover them by typing the first few letters.

### Output and files

- **`print()`** : the macro editor does not display the output. To inspect values, use **Step by step** and the debug panel. The output can be captured when the macro is run from outside: with the command-line option `/o`, through the [named pipe](3-external-control.md) or by an [AI assistant](4-ai-mcp.md#own-macros).
- **Files** : use `ReciPro.File.*` to read and write crystals and text. If you use Python's `open()`, use a `with open(...)` block so that the file is closed.

### NOT usable

- **`input()`** : there is no standard input.
- **C-extension packages**: `numpy`, `scipy`, `pandas`, `matplotlib` — not compatible with IronPython.

---

## API access

The ReciPro macro API is exposed under the top-level name **`ReciPro`**. Every built-in class is a field of `ReciPro`:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Current crystal: read, create, edit
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): spot detection and orientation search
ReciPro.StructureViewer.*  # Structure Viewer: image and 3D-print model export
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.ApiVersion     # Macro API revision (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

The autocomplete popup always shows the full `ReciPro.Class.Member` form and inserts it verbatim, so you rarely need to type the prefix by hand.

See [20.1. Built-in functions](1-built-in-functions.md) for the complete API reference.

---

## Error messages

When a macro fails, a dialog shows the Python traceback in the standard format:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

The editor automatically selects the line reported in the traceback (the innermost frame), so you can fix the problem immediately. Syntax errors are reported with line numbers as well, before execution starts.

---

## See also

- [20.1. Built-in functions](1-built-in-functions.md)
- [20.2. Examples](2-examples.md)
- [20.3. External control (command line & named pipe)](3-external-control.md)
- [20.4. Using ReciPro with AI assistants (MCP)](4-ai-mcp.md)
