# Kristalldatenbank

Die **Kristalldatenbank** sucht und importiert Kristallstrukturen aus zwei Quellen, die über die Kontrollkästchen **AMCSD** und **COD** (auch gemeinsam) ausgewählt werden:

- **AMCSD** : die mitgelieferte [American Mineralogist Crystal Structure Database](https://www.rruff.net/) (mehr als 20.000 Strukturen).
- **COD** : die [Crystallography Open Database](https://www.crystallography.net/cod/). Sie wird nicht mit dem Installationsprogramm mitgeliefert; die Datei wird bei der ersten Verwendung automatisch heruntergeladen und danach erneut, sobald die Datei auf dem Server neuer ist.

Bitte zitieren Sie bei der Verwendung die folgenden Referenzen.

Bei Verwendung von **AMCSD**:

> Downs, R.T. and Hall-Wallace, M. (2003) The American Mineralogist Crystal Structure Database. *American Mineralogist* **88**, 247-250.

Bei Verwendung von **COD**:

> Gražulis, S. et al. (2009) Crystallography Open Database – an open-access collection of crystal structures. *Journal of Applied Crystallography* **42**, 726-729.
>
> Gražulis, S. et al. (2012) Crystallography Open Database (COD): an open-access collection of crystal structures and platform for world-wide collaboration. *Nucleic Acids Research* **40**, D420-D427.

![Kristalldatenbank](../assets/cap-de-auto/FormCrystalDatabase.png)

---

## Tastatur- & Maus-Kurzbefehle

<kbd>F1</kbd> öffnet diese Seite. <kbd>ENTER</kbd> in einem beliebigen Suchfeld führt die Suche aus, wie die Schaltfläche **Suchen**.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für einen Überblick über jedes Fenster.

---

## Tabelle

![Kristalldatenbank-Tabelle](../assets/cap-de-auto/FormCrystalDatabase.crystalDatabaseControl.png)

Die Liste zeigt die Kristalle, die den Suchkriterien entsprechen. Klicken Sie auf eine Zeile, um den Kristall in die **Kristallinformation** im Hauptfenster zu laden. Mit **↑ Hinzufügen ↑** hängen Sie ihn dort an die **Kristallliste** an, mit **↑ Ersetzen ↑** überschreiben Sie den ausgewählten Eintrag.

---

## Suchoptionen

![Suchoptionen](../assets/cap-de-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.png)

Geben Sie die Kriterien ein und drücken Sie die Schaltfläche **Suchen** oder die Taste <kbd>ENTER</kbd>. Aufgelistet werden nur Kristalle, die alle aktivierten Kriterien erfüllen.

### Name

Freitext-Abgleich gegen den Kristallnamen (Teilübereinstimmung, ohne Unterscheidung von Groß- und Kleinschreibung).

### Elemente {#element}

Drücken Sie die Schaltfläche **Periodensystem**, um die Elementauswahl zu öffnen. Jeder Klick auf eine Element-Schaltfläche wechselt zum nächsten Zustand:

- **kann enthalten oder nicht** (Standard – gelb)
- **muss enthalten** (blau)
- **muss ausschließen** (rot)

Ein Kristall muss jedes Element mit *muss enthalten* und keines der Elemente mit *muss ausschließen* enthalten; Einträge ohne Atomdaten werden ausgeschlossen, solange das Kriterium **Elemente** aktiv ist. Die drei Schaltflächen oben setzen mit einem Klick alle Elemente auf denselben Zustand.

### Literatur

Freitext-Abgleich (Teilübereinstimmung, ohne Beachtung der Groß-/Kleinschreibung) gegen die Publikationsmetadaten: Titel der Arbeit, Name der Zeitschrift und Autorenliste.

### Kristallsystem

Beschränkt die Suche auf ein bestimmtes Kristallsystem (cubic, tetragonal, orthorhombic, hexagonal, trigonal, monoclinic, triclinic). Der erste Eintrag, *Unknown*, bewirkt keine Einschränkung.

### Suche nach Zellparametern

![Suche nach Zellparametern](../assets/cap-de-auto/FormCrystalDatabase.panelSearch.searchCrystalControl.flowLayoutPanel1.groupBoxCellParameter.png)

Geben Sie die gewünschten Gitterkonstanten *a*, *b*, *c* (Å) und *α*, *β*, *γ* (°) sowie die zulässigen Fehler ein: eine relative Toleranz (±%), gemeinsam für *a*, *b*, *c*, und eine absolute Toleranz (±°), gemeinsam für die Winkel. Der Wert 0 bedeutet, dass dieser Parameter ignoriert wird.

### d-spacing

Geben Sie bis zu drei *d*-Werte ein (Å; aktivieren Sie jeden, der verwendet werden soll), jeweils mit einer relativen Toleranz (±%). Ein Kristall passt, wenn jeder eingegebene Wert mit einem seiner stärksten Reflexe übereinstimmt (bis zu 16, geordnet nach der Röntgen-Pulverintensität bei λ = 1,54 Å). Ist **Streufaktor ignorieren** aktiviert, werden die Werte stattdessen mit allen geometrisch möglichen *d*-Werten der Elementarzelle verglichen (einschließlich systematisch ausgelöschter Reflexe); das ist nützlich, wenn nur die Peakpositionen bekannt sind.

### Dichte

Filtern nach Massendichte (g/cm³) innerhalb einer relativen Toleranz (±%).

---

## Siehe auch

- [Hauptfenster](0-main-window.md)
- [Symmetrieinformationen](2-symmetry-information.md)
- [Strahl-Wechselwirkung](3-beam-interaction.md)
- [Strukturansicht](5-structure-viewer.md)
