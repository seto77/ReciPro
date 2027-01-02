---
title: Makro
---

# Makro

ReciPro enthält ein **IronPython**-basiertes Makrosystem, um Kristalloperationen, Beugungssimulationen und Bildsimulationen über Skripte zu automatisieren.

![Makro-Editor](../../assets/cap-de-auto/FormMacro.png)

Im obigen Screenshot ist **Beispiele anzeigen** aktiviert, sodass die integrierten Beispielmakros angezeigt werden.

---

## Tastatur- & Maus-Kurzbefehle

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Den Editortext im ausgewählten Listeneintrag speichern, sofern der Name im Namensfeld mit dem des Eintrags übereinstimmt |
| <kbd>F10</kbd> | Einen Schritt weiter (während der schrittweisen Ausführung) |
| Doppelklick auf eine Zeile in der Funktionshilfe-Liste | Die Signatur dieser Funktion an der Einfügemarke einfügen |
| Eine `.mcr`-Datei auf das Fenster ziehen | In den Editor laden und zur Makroliste hinzufügen (der Dateiname wird zum Makronamen) |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](../21-shortcuts.md)** für alle Fenster auf einen Blick.

---

## Überblick

- **Sprache**: Python 3 (IronPython 3.4)
- **Speicherung**: Windows-Registry (bleibt über Sitzungen hinweg erhalten)
- **Zugriff**: **Makro > Editor** im Menü des Hauptfensters öffnet den Makro-Editor. Jedes Makro der Liste ist außerdem ein Eintrag des Menüs **Makro**; seine Auswahl führt das Makro direkt aus

---

## Editorfenster

| Bereich | Zweck |
|------|---------|
| **Makroliste** (links) | Gespeicherte Makros. `Add` fügt ein neues Makro hinzu, `Replace` überschreibt das ausgewählte, `Delete` entfernt es. Mit den Schaltflächen ↑ und ↓ ändern Sie die Reihenfolge. |
| **Namensfeld** (oben) | Bezeichner des gerade bearbeiteten Makros. |
| Menü **File** | **Load file...** liest eine `.mcr`-Datei (UTF-8) und fügt sie der Liste hinzu. **Save file...** schreibt den Text aus dem Editor in eine `.mcr`-Datei. |
| **Codebereich** (rechts) | Python-Code-Editor mit Zeilennummern-Leiste, automatischer Einrückung und Syntax-Hilfe-Popup. |
| **Tabelle der integrierten Funktionen** (unten) | Die integrierten Funktionen/Eigenschaften von ReciPro, jeweils mit einer Hilfe-Beschreibung. |
| **Statusleiste** (ganz unten) | Zeigt die aktuelle Position der Einfügemarke als `Line N, Col M` an. |
| **Debug-Panel** (während der schrittweisen Ausführung sichtbar) | Listet die lokalen Variablen in der aktuellen Zeile auf. |

Die Titelleiste zeigt **`Macro*`** (mit Sternchen), solange es ungespeicherte Änderungen gibt.

### Beispielmakros

Wenn Sie **Beispiele anzeigen** (oben links) aktivieren, wird Ihre Makroliste vorübergehend durch die integrierten Beispielmakros ersetzt (Schleifen und Bedingungen, Rotation und Orientierung, Durchlaufen der Kristallliste, Beugungs-/Bildsimulation, Kipp-/Energieserien und mehr); beim Deaktivieren erscheinen wieder Ihre eigenen. Die Beispiele sind schreibgeschützt, lassen sich aber kopieren.

---

## Bearbeitungsfunktionen

- **Automatische Einrückung**: <kbd>ENTER</kbd> beginnt die nächste Zeile mit der Einrückung der aktuellen Zeile. Nach einer Zeile, die mit `:` endet (`def`/`if`/`for`/usw.), wird eine weitere Ebene (4 Leerzeichen) hinzugefügt.
- **Intelligente Rücktaste**: Innerhalb der führenden Leerzeichen entfernt <kbd>BACKSPACE</kbd> eine vollständige Einrückungsebene (4 Leerzeichen).
- **<kbd>TAB</kbd> / <kbd>SHIFT</kbd>+<kbd>TAB</kbd>**: Eine Einrückungsebene an der Einfügemarke oder in jeder ausgewählten Zeile einfügen / entfernen.
- **Autovervollständigung**: Während der Eingabe listet ein Popup passende Funktionsnamen und Sprach-Schlüsselwörter auf, mit einem Tooltip, der den hervorgehobenen Eintrag beschreibt. Pfeiltasten navigieren, <kbd>ENTER</kbd> oder <kbd>TAB</kbd> übernimmt, <kbd>ESC</kbd> bricht ab.

---

## Makros ausführen

- **Run macro**: Führt den Code bis zum Ende aus. Die Ausführung kann nicht unterbrochen werden.
- **Step by step**: Pausiert vor jeder Zeile und zeigt die lokalen Variablen im Debug-Panel. Verwenden Sie <kbd>F10</kbd> oder die Schaltfläche **Next step (F10)**, um fortzufahren, oder **Stop**, um abzubrechen.

---

## Python-Sprachunterstützung

Makros laufen auf **IronPython 3.4**, daher sind nicht alle Python-Funktionen verfügbar.

### Vorab importiert

- **`math`** : Verwenden Sie `math.sqrt(x)`, `math.sin(x)`, `math.pi`, `math.radians(deg)` usw. ohne `import`.

### Verwendbar

- Kontrollfluss: `if`/`elif`/`else`, `for`, `while`, `def`, `class`, `return`, `try`/`except`/`finally`, `pass`, `break`, `continue`, `lambda`
- Literale: `True`, `False`, `None`
- Integrierte Funktionen: `len`, `range`, `abs`, `min`, `max`, `sum`, `sorted`, `enumerate`, `zip`, `int`, `float`, `str`, `list`, `dict`, `tuple`, `type`, `isinstance`
- Welche Module der Standardbibliothek außer `math` verfügbar sind, hängt von der Ausführungsumgebung ab.

### Ausgabe und Dateien

- **`print()`** – Der Makro-Editor zeigt die Ausgabe nicht an. Prüfen Sie Werte mit **Step by step** im Debug-Panel. Erfassen lässt sich die Ausgabe, wenn das Makro mit der Befehlszeilenoption `/o`, über die [Named Pipe](3-external-control.md) oder durch einen [KI-Assistenten](4-ai-mcp.md#own-macros) ausgeführt wird.
- **Datei-Ein-/Ausgabe** (`open`, `with open`) – Verwenden Sie stattdessen die Funktionen `ReciPro.File.*`.

### Nicht verfügbar

- **`input()`** – Es gibt keine Standardeingabe.
- **C-Erweiterungspakete**: `numpy`, `scipy`, `pandas`, `matplotlib` — nicht mit IronPython kompatibel.

---

## API-Zugriff

Die integrierten Klassen der Makro-API sind Felder von **`ReciPro`**:

```python
ReciPro.File.*         # File I/O helpers
ReciPro.Crystal.*      # Aktueller Kristall: lesen, erzeugen, bearbeiten
ReciPro.CrystalList.*  # Manage the crystal list
ReciPro.Dir.*          # Crystal orientation (Euler, zone-axis, rotation)
ReciPro.DifSim.*       # Diffraction simulator (SetHolderTilts, SetCBED, SimulateCBED, TIFF, EMF)
ReciPro.SpotID.*       # Spot ID (v2): Reflexdetektion und Orientierungssuche
ReciPro.StructureViewer.*  # Bild- und 3D-Modellexport (3MF, STL, GLB)
ReciPro.HRTEM.*        # HRTEM simulation
ReciPro.STEM.*         # STEM simulation
ReciPro.Potential.*    # Potential simulation
ReciPro.EBSD.*         # EBSD: Orientierung aus einem gemessenen Muster, berechnete Muster
ReciPro.ApiVersion     # Version der Makro-API (int)
ReciPro.Sleep(ms)      # Pause execution (milliseconds)
```

Das Autovervollständigungs-Popup fügt die vollständige Form `ReciPro.Class.Member` ein, sodass Sie das Präfix selten von Hand eintippen müssen.

Siehe [20.1. Integrierte Funktionen](1-built-in-functions.md) für die vollständige API-Referenz.

---

## Fehlermeldungen

Wenn ein Makro fehlschlägt, zeigt ein Dialog den Python-Traceback:

```
Traceback (most recent call last):
  File "<string>", line 5, in <module>
NameError: name 'abc' is not defined
```

Der Editor wählt automatisch die im Traceback gemeldete Zeile aus (den innersten Frame). Syntaxfehler werden mit Zeilennummern gemeldet, bevor die Ausführung beginnt.

---

## Siehe auch

- [20.1. Integrierte Funktionen](1-built-in-functions.md)
- [20.2. Beispiele](2-examples.md)
- [20.3. Externe Steuerung (Kommandozeile & Named Pipe)](3-external-control.md)
- [20.4. ReciPro mit KI-Assistenten nutzen (MCP)](4-ai-mcp.md)
