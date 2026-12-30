# Strukturansicht

Die **Strukturansicht** zeichnet die Struktur des ausgewählten Kristalls als dreidimensionales Bild mit OpenGL.

![Strukturansicht](../assets/cap-de-auto/FormStructureViewer.png)

---

## Tastatur- & Maus-Kurzbefehle

Die große 3-D-Ansicht verwendet ReciPros standardmäßige [OpenGL-Ansichtsnavigation](21-shortcuts.md). Auf den beiden kleinen Gizmos, der **Kristallachsen**-Box (unten links) und der **Lichtrichtungs**-Box (oben links), wirkt ein Linksziehen anders.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Das gerenderte Bild in die Zwischenablage kopieren |
| Linksziehen in der Hauptansicht | Das Modell drehen |
| Linker Doppelklick auf ein Atom | Die Koordinaten des angeklickten Atoms sowie die Abstände und Bindungswinkel der Nachbarn um es herum anzeigen (nur dargestellte Atome lassen sich auswählen) |
| Rechtsziehen nach oben/unten oder Mausrad | Zoomen |
| Mittelziehen | Verschieben |
| <kbd>CTRL</kbd> + Rechtsziehen nach oben/unten | Den Kameraabstand ändern (nur im Perspektivmodus) |
| <kbd>CTRL</kbd> + rechter Doppelklick | Zwischen orthografischer und perspektivischer Projektion umschalten |
| Linksziehen am **Kristallachsen**-Gizmo | Das Modell drehen (keine Drehung in der Ebene) |
| Linksziehen am **Licht**-Gizmo | Die Beleuchtungsrichtung ändern |

<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + Pfeiltasten drehen ebenfalls den Kristall (siehe [Hauptfenster](0-main-window.md#keyboard-mouse-shortcuts)).

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für eine Übersicht über alle Fenster.

---

## Hauptbereich

Die 3D-Kristallstruktur, dargestellt zusammen mit dem Lichtrichtungs-Gizmo (oben links), dem Kristallachsen-Gizmo (unten links) und der Atomlegende (rechts).

- **Größe (B×H)** (oben rechts im Fenster): die Pixelgröße der 3D-Ansicht. Das Fenster wird entsprechend angepasst, und gespeicherte und kopierte Bilder haben diese Größe.
- **ProjWidth**: die Breite der projizierten Ansicht in nm. Ein kleinerer Wert zoomt hinein; er bleibt mit dem Zoomen per Rechtsziehen / Mausrad synchronisiert.

---

## Menüleiste

![Menüleiste](../assets/cap-de-auto/FormStructureViewer.panelTop.menuStrip1.png)

### Menü „Datei“

| Menüeintrag | Beschreibung |
|-------------|--------------|
| Bild speichern ▸ Hauptbild / Legende / Kristallachsen / Lichtrichtung | Die Hauptansicht, die Atomlegende oder eines der Gizmos als PNG speichern |
| Bild in Zwischenablage kopieren ▸ Hauptbild / Legende / Kristallachsen / Lichtrichtung | Das Bild kopieren (Ctrl+Shift+C kopiert die Hauptansicht) |
| Video speichern ▸ Hauptbild / Kristallachsen | Ein Rotations-/Translationsvideo der Hauptansicht oder des Kristallachsen-Gizmos als MP4 speichern (Geschwindigkeit, Dauer, fps, Qualität usw.) |
| 3D-Modell exportieren (3MF/STL/GLB)... | Die dargestellte Struktur für den 3D-Druck oder die Bildschirmdarstellung exportieren |

Menü **Werkzeuge**: **Ich mag VESTA** (wie die Symbolleisten-Schaltfläche *Wie Vesta*) und **Enable DDP** (blendet den Eintrag *Dual Depth Peeling* im [Transparenzmodus](#transparenzmodus) ein bzw. aus).

Menü **Tastenkürzel-Hinweise**: eine Liste der Tastatur- und Maus-Kurzbefehle.

**Video speichern** öffnet den unten gezeigten Dialog zur Filmeinstellung. Ein Film kann die Ansicht drehen, das Projektionszentrum verschieben oder beides gleichzeitig tun — aktivieren Sie **Rotation** und/oder **Translation**:

- **Rotation**: dreht die Ansicht mit **Geschwindigkeit** (°/s; negative Werte kehren die Richtung um) um **Aktuelle Projektion** (Kipprichtung, mit den Pfeil-Schaltflächen gewählt), einen **Richtungsindex** [uvw] oder die Normale einer **Gitterebene** (hkl). Die Achse wird aus der Kristallorientierung zum Zeitpunkt des Drückens von **OK** bestimmt. Bei eingeschalteten Miller-Bravais-Indizes werden vier Indizes nur für **Gitterebene** verwendet.
- **Translation**: verschiebt das Projektionszentrum entlang des **Richtungsindex** [uvw] mit **Geschwindigkeit** (Gitterperioden pro Sekunde). Sie erscheint nur, wenn der Dialog aus der Strukturansicht geöffnet wurde, und solange sie aktiviert ist, ist **Richtungsindex** der einzige Richtungsmodus.

Legen Sie die Filmlänge (**Dauer**), die Bildrate (**FPS**, 1–120) und die Encoder-Qualität (**Qualität**, 1–100; höhere Werte ergeben eine größere Datei) sowie den Codec (**H264** / **H265**) fest und drücken Sie **OK**, um eine MP4-Datei zu erzeugen. **Endbild einschließen** hängt einen zusätzlichen Frame bei t = Dauer an. Die Liste der Encodiergeschwindigkeit hat derzeit keinen Einfluss auf die Encodierung.

![Dialog zur Filmeinstellung](../assets/cap-de-auto/FormMovie.png)

#### 3D-Modell exportieren (3MF/STL/GLB)...

Exportiert die dargestellte Struktur für den 3D-Druck (3MF oder STL) oder die Bildschirmdarstellung (GLB). Exportiert werden nur geschlossene Körper: Atome (Kugeln und Ellipsoide), Bindungen (Zylinder) und Koordinationspolyeder, nicht aber Atombeschriftungen, Begrenzungsebenen, Gitterebenen und die Symbole der Symmetrieelemente. Der Rahmen der Elementarzelle wird nur dann als Zylinder (mit Kugeln an den Ecken) exportiert, wenn Sie die Option unten aktivieren. **Objekte an Begrenzungsebenen abschneiden** wird nicht angewandt: Objekte, die die Begrenzungsebenen schneiden, werden vollständig exportiert.

![Dialog „3D-Modell exportieren“](../assets/cap-de-auto/FormExport3DModel.png)

Oben im Dialog stehen die Anzahl der Objekte und Dreiecke sowie die reale Größe des Modells (**Modellgröße**, nm).

**Maßstab** : wie die Ausgabegröße bestimmt wird

- **Größte Abmessung** : skaliert das Modell automatisch so, dass seine längste Kante (einschließlich der Zylinder des Zellrahmens und der Kantengerüste der Polyeder) die angegebene Länge erreicht (5–500 mm, standardmäßig 80 mm).
- **Fester Maßstab** : den Maßstab (mm/nm) direkt angeben. Damit lassen sich mehrere Kristalle im selben Maßstab bauen und nebeneinanderstellen.
- Die Zeile darunter zeigt den resultierenden Maßstab und die Abmessungen der Ausgabe (**Ausgabegröße**, mm).

**Einschließen** legt fest, welche Elemente in das exportierte Modell eingehen.

- **Atome** / **Bindungen** / **Polyeder** : auswählbar sind nur die gerade dargestellten Arten; eine Art ohne Haken wird nicht exportiert, bleibt aber auf dem Bildschirm.
- **Polyeder: Flächen** / **Kanten, Ø** : Koordinationspolyeder werden entweder als massive Körper mit Flächen oder als Kantengerüst (Zylinder plus Kugeln an den Ecken, standardmäßig 2,0 mm (3MF/STL)) ausgegeben, bei dem die Atome im Inneren sichtbar bleiben.
- **Gitternetz: Steg-Ø / Teilung** : das Kantengerüst plus ein Gitter aus dünnen Stegen auf jeder Fläche (Stegdurchmesser 0,8–5,0 mm, standardmäßig 1,2 mm; Teilung 1,5–20 mm, standardmäßig 5,0 mm).
- **Zellkanten als Zylinder, Ø** : bindet den Rahmen der Elementarzelle ein, ersetzt durch Zylinder des angegebenen Durchmessers (standardmäßig 2,4 mm (3MF/STL)). Dieses Kästchen ist standardmäßig aktiviert, sobald der Zellrahmen angezeigt wird.

**Druckbarkeit** : Drucktauglichkeit

- **Bindungen verdicken unter** : Bindungen, die in der Ausgabe dünner als der angegebene Durchmesser wären (standardmäßig 1,2 mm), werden auf diesen verdickt, damit sie nicht abbrechen. Ist die Option aus und eine Bindung zu dünn, erscheint eine Warnung in Rot.

**Format** : Dateiformat

- **STL (einfarbig)** : eine einfarbige binäre STL-Datei.
- **3MF (nach Element gefärbt)** : 3MF mit nach Element eingefärbten Teilen; die Farbnamen tragen die Elementnamen.
- **GLB (glTF: Farben, Transparenz; PowerPoint, Web, AR)** exportiert ein glTF-Modell mit Farben und Transparenz in der aktuellen Orientierung für PowerPoint, das Web oder AR. Die Einstellungen unter **Druckbarkeit** sind deaktiviert. Die Wahl von GLB setzt die Standarddurchmesser der Zell- und Polyederkanten auf jeweils 0,6 mm; eingegebene Werte bleiben erhalten.

**Speichern...** fragt nach dem Dateinamen. Nach dem Export werden Dreieckszahl, Ausgabeabmessungen und Maßstab im Informationsfeld unten links protokolliert.

---

## Tab-Menü

### Durch Zelle definierte Grenzen

Legt den Zeichenbereich des Kristalls fest. Die Optionsfelder oben schalten zwischen zwei Modi um.

![Tab „Grenzen“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

Der Zeichenbereich wird in fraktionellen Koordinaten entlang *a*, *b* und *c* angegeben (1 = eine Elementarzelle).

- **Zentrum**: Versatz des Zentrums des Zeichenbereichs gegenüber dem [Projektionszentrum](#projektionszentrum) (positive Werte verschieben ihn in Richtung +*a*, +*b*, +*c*). Der gezeichnete Bereich ist (Projektionszentrum + Zentrum) ± Bereich.
- **Bereich (±)**: die halbe Breite des Zeichenbereichs. 0,5 zeichnet zum Beispiel entlang der betreffenden Achse eine Elementarzelle.
- **Voreinstellungs-Schaltflächen** rechts liefern häufig verwendete Werte (z. B. 1×1×1-Zelle, 2×2×2-Zelle).

### Durch Kristallebenen definierte Grenzen

![Grenzen durch Kristallebenen](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

Der Zeichenbereich wird durch eine Reihe von Kristallebenen begrenzt. Wenn die Ebenen keinen abgeschlossenen Bereich definieren, fügt ReciPro ein nahezu kugelförmiges Polyeder um das [Projektionszentrum](#projektionszentrum) hinzu, um ihn abzuschließen.

#### Grenzenliste

Alle für den aktuellen Kristall registrierten Begrenzungsebenen. Verwenden Sie **Hinzufügen / Ersetzen / Löschen**, um die Liste zu bearbeiten; das Kontrollkästchen ganz links deaktiviert eine Ebene vorübergehend.

> Um die Änderungen in der Kristallliste zu speichern, müssen Sie außerdem im **Hauptfenster** **↑ Hinzufügen ↑** oder **↑ Ersetzen ↑** drücken. Andernfalls gehen sie verloren, sobald Sie im Hauptfenster erneut einen Kristall auswählen. Dies gilt auch für Änderungen an Atomen und Bindungen.

#### H-k-l-Indizes

Legt die Begrenzungsebene über ihren Miller-Index fest. Das Kontrollkästchen schließt kristallografisch äquivalente Ebenen ein, die aus dem ausgewählten (*hkl*) erzeugt werden.

#### Abstand vom Proj.-Zentrum

Der Abstand vom [Projektionszentrum](#projektionszentrum) (nicht vom Ursprung der Zelle) zur Begrenzungsebene, eingegeben entweder als Vielfaches des *d*-Werts (Netzebenenabstand) des ausgewählten (*hkl*) (Feld **d×**) oder in Å (das Feld in Klammern); die beiden Felder sind gekoppelt. Jede Ebene liegt auf der +**g**-Seite des Projektionszentrums (in Richtung ihrer (*hkl*)-Normalen), und gezeichnet wird die Seite, die das Zentrum enthält.

- **Verschiebung** (Å): verschiebt den gesamten von den Ebenen begrenzten Bereich um diesen Betrag entlang der Normalen des angegebenen (*hkl*) (positive Werte in Richtung +**g**). Dies funktioniert auch mit einer einzelnen Ebene.
- **Max. Abst. (Proj.-Zentr.)** (Å): Radius des Polyeders, das hinzugefügt wird, wenn die Ebenen keinen Bereich einschließen (siehe oben).
- **Sofort aktualisieren**: Änderungen an der ausgewählten Ebene übernehmen, ohne **Ersetzen** zu drücken.

#### Ebenen anzeigen / Deckkraft

Blendet die Begrenzungsebenen selbst ein oder aus und legt ihre **Deckkraft** von 0 (transparent) bis 1 (undurchsichtig) fest.

#### Objekte an Begrenzungsebenen abschneiden

Wenn aktiviert, wird nur der Bereich innerhalb der Grenzen gerendert; Atome, Bindungen und Polyeder, die die Grenzen schneiden, werden abgeschnitten.

#### Atome ausblenden

Schalten Sie die Symbolleisten-Schaltfläche **Atome** aus. Auch Bindungen und Polyeder verschwinden dann, was nützlich ist, wenn nur die Zelle oder die Netzebenen dargestellt werden sollen.

### Atome

![Tab „Atome“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Legt die Atome und ihre Darstellung fest.

#### Atomliste

Die Liste der Atome im Kristall. Verwenden Sie **Hinzufügen / Ersetzen / Löschen**, um die Liste zu bearbeiten; das Kontrollkästchen ganz links blendet ein Atom vorübergehend aus. Speichern Sie die Änderungen wie unter [Grenzenliste](#grenzenliste) beschrieben.

#### Element und Position

- **Beschriftung**: Freitext-Beschriftung für das Atom (wird in Legenden und Tooltips verwendet).
- **Element**: chemisches Element / Ionisierungszustand.
- **X, Y, Z**: fraktionelle Koordinaten. Reelle Zahlen von 0–1 oder Brüche wie `1/2` oder `2/3`.
- **Occ**: Besetzung, eine reelle Zahl von 0–1.

#### Ursprungsverschiebung

![Ursprungsverschiebung](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Verschiebt jedes Atom um denselben fraktionellen Versatz. Drücken Sie eine Voreinstellungs-Schaltfläche (zum Beispiel, um zwischen Ursprungswahl 1 / 2 für dieselbe Raumgruppe zu wechseln) oder geben Sie (Δx, Δy, Δz) ein und drücken Sie **Benutzerdefinierte Verschiebung anwenden**.

#### Darstellung

![Erscheinungsbild](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Radius, Farbe und Material pro Atom.

- **Radius**: gezeichneter Atomradius.
- **Farbe**: Oberflächenfarbe.
- **Material**: Textur- / Materialeigenschaften, die vom OpenGL-Shader verwendet werden.
- **Auf gleiches Element anwenden** überträgt Radius, Farbe, Material und Sichtbarkeit der Beschriftung auf alle Atome desselben Elements.

### Bindungen & Polyeder

![Tab „Bindungen & Polyeder“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Legt die Bindungen und Koordinationspolyeder fest.

#### Bindungsliste

Alle für den Kristall registrierten Bindungs-/Polyederregeln. Verwenden Sie **Hinzufügen / Ersetzen / Löschen**; das Kontrollkästchen ganz links deaktiviert einen Eintrag vorübergehend. Speichern Sie die Änderungen wie unter [Grenzenliste](#grenzenliste) beschrieben.

#### Bindungseigenschaft

- **Bindungen anzeigen**: die Bindungen dieser Regel zeichnen (das Kontrollkästchen über den Bindungseinstellungen).
- **Bindungsatome** **(Zentrum)** - **(Ecke)**: Elementarten an den beiden Enden der Bindung; bei einem Polyeder das Zentralatom und die Eckatome.
- **Länge zwischen** … **-** … (Å): untere und obere Grenze der Bindungslänge.
- **Radius** (Å): gezeichnete Bindungsdicke (Zylinderradius).
- **Deckkraft**: Deckkraft der Bindung (0 = transparent, 1 = undurchsichtig).

#### Polyedereigenschaft

- **Polyeder anzeigen**: wenn aktiviert, wird das durch die aktuelle Bindung definierte Polyeder gezeichnet (nur wenn der Zentrum/Eckpunkt-Satz geometrisch gültig ist).
- **Innere Bindungen anzeigen**: zeichnet bei aktiviertem **Polyeder anzeigen** die Bindungen vom Zentrum zu den Ecken (dafür ist auch **Bindungen anzeigen** nötig).
- **Zentralatom anzeigen**: blendet das Zentralatom ein/aus.
- **Eckatome anzeigen**: blendet die Eckatome ein/aus. Ein ausgeblendetes Zentral- oder Eckatom wird dennoch gezeichnet, wenn ein anderes angezeigtes Polyeder es zeigt oder wenn es eine Bindung einer Definition ohne Polyeder abschließt.
- **Deckkraft**: Deckkraft der Flächen (0 = transparent, 1 = undurchsichtig).
- **Kanten anzeigen**: zeichnet die Kanten, die die Eckpunkte verbinden.
- **Breite**: Linienbreite der Kanten in Pixeln (1–5). Von älteren Versionen gespeicherte Werte unter 1 werden als 1 px gezeichnet.
- Bindungen erhalten die Farben der Atome an ihren beiden Enden und Polyeder die Farbe ihres Zentralatoms (die Atomfarben werden im Tab [Atome](#atome) eingestellt).

### Elementarzelle

![Tab „Elementarzelle“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Translation

Verschiebt den Ursprung der gezeichneten Elementarzelle gegenüber dem Kristallursprung in fraktionellen Koordinaten; positive Werte verschieben ihn in Richtung +*a*, +*b*, +*c*. Wird das [Projektionszentrum](#projektionszentrum) auf $(x, y, z)$ gesetzt, wird die Translation auf $(x-0.5,\ y-0.5,\ z-0.5)$ gesetzt.

#### Zellebene anzeigen

Zeichnet die sechs Begrenzungsflächen der Elementarzelle.

#### Zellkante anzeigen

Zeichnet die Kanten der Elementarzelle.

**Elementarzelle anzeigen** (= die Symbolleisten-Schaltfläche *Elementarzelle*) schaltet die gesamte Zelle ein/aus. Flächen- und Kantenfarben lassen sich für **Alle Ebenen** / **Alle Kanten** auf einmal oder für **Jede Ebene** / **Jede Kante** (*a*, *b*, *c* getrennt) festlegen. Mit **Kantenbreite** stellen Sie die Linienbreite ein, mit **Deckkraft** bestimmen Sie, wie durchsichtig die Flächen sind.

#### Subzelle anzeigen

Zeichnet Gitterlinien, die die Zelle in die in den Feldern **a**, **b**, **c** angegebene Anzahl von Teilen teilen (jeweils 1–10), auf den Flächen und im Inneren der Zelle. Die Linien übernehmen die Kantenfarbe, die halbe Kantenbreite (mindestens 1 px) und die Deckkraft 0,5 und werden unabhängig von **Zellkante anzeigen** dargestellt. Sie werden beim Export des 3D-Modells nicht berücksichtigt.

### Gitterebenen

![Tab „Gitterebenen“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Zeichnet Gitterebenen, die über ihren Miller-Index angegeben werden.

#### H-k-l-Indizes

Legt die Netzebene über ihren Miller-Index fest. Das Kontrollkästchen schließt die kristallografisch äquivalenten Ebenen ein.

#### Verschiebung

Verschiebt die gezeichneten Netzebenen entlang ihrer Normalen um einen Bruchteil des *d*-Werts (**× d**, −0,5 bis 0,5); positive Werte verschieben sie entlang der Einheitsnormalen +**g** (die Ebenen liegen bei **g**·**r** = (*m* + T)*d*). Von früheren Versionen in Kristalllisten gespeicherte Werte werden auf der Gegenseite gezeichnet (0 und ±0,5 sehen gleich aus). Innerhalb des Zeichenbereichs wird pro *d* eine Ebene gezeichnet. Die Ebenen sind fest mit dem Kristallgitter verbunden: Bei 0 gehen sie durch die Gitterpunkte, und sie bewegen sich mit der Struktur, wenn sich das [Projektionszentrum](#projektionszentrum) ändert.

### Koordination

![Tab „Koordination“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Zeigt die Atome, die ein ausgewähltes Atom koordinieren.

#### Tabelle (linke Seite)

Spezies und Abstände der Atome um das Zielatom, das aus dem Dropdown-Menü oberhalb der Tabelle ausgewählt wird.

#### Graph (rechte Seite)

Histogramm der Daten in der Tabelle. Passen Sie **Halbbreite** an (die halbe Breite *w* jedes Balkens, der *d* ± *w* abdeckt), bis sich die Balken in die Koordinationsschalen trennen; dies liefert eine visuelle Abschätzung der Koordinationszahl.

### Information

![Tab „Information“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Rendering-Protokoll (Bildzeit, GPU-Informationen) und grundlegende Informationen über das ausgewählte Atom.

### Projektion

![Tab „Projektion“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Projektion

- **Orthographic**: Parallelprojektion (Betrachtungspunkt im Unendlichen).
- **Perspective**: Der Betrachtungsabstand wird mit dem Schieberegler eingestellt.

#### Tiefenausblendung

Blendet entfernte Objekte zur **Hintergrundfarbe** hin aus (**Tiefenabblendung**). Objekte näher als **Nah** behalten ihre eigene Farbe, Objekte weiter als **Fern** nehmen die Hintergrundfarbe an, und dazwischenliegende Objekte werden linear interpoliert (die Deckkraft wird nicht verändert). **Nah** und **Fern** werden in Å angegeben.

#### Projektionszentrum

Setzt das Zentrum der Projektion auf die angegebenen Koordinaten. Aktivieren Sie **Benutzerdefiniert**, um beliebige Koordinaten (−1 bis 1) einzugeben. Ein **Translation**-Film (siehe [Menü „Datei“](#menü-datei)) steuert diese Werte automatisch an und faltet dabei jede Koordinate in den Bereich −0,5 bis +0,5 zurück.

#### Renderqualität

Mesh-Unterteilung und Kantenglättung. Höhere Qualität ist langsamer.

#### Transparenzmodus

Algorithmus für durchscheinende Atome und Polyeder.

- **Approximate (Z depth sorting, OpenGL 4.1+)**: schnell, kann aber ungenau sein, wenn sich viele durchscheinende Objekte überlappen.
- **High quality (dual depth peeling, OpenGL 4.1+)**: reihenfolgeunabhängige Transparenz. Wird nur angezeigt, wenn **Werkzeuge ▸ Enable DDP** aktiviert ist (standardmäßig an, wenn PPLL nicht verfügbar ist). Die Anzahl der Peeling-Durchgänge folgt der Einstellung [Renderqualität](#renderqualität).
- **High quality (per-pixel linked list, OpenGL 4.3+)**: exakte reihenfolgeunabhängige Transparenz, für jedes Pixel berechnet. Wird nur angezeigt, wenn die GPU OpenGL 4.3 unterstützt. Langsam; eine dedizierte GPU wird empfohlen.

### Symmetrieelemente

Zeichnet die Symmetrieelemente der Raumgruppe auf das 3D-Modell. Jede Klasse kann unabhängig ein-/ausgeblendet werden:

- **Symmetrieachsen**: **Drehungen**, **Schraubungen**, **Drehinversionen**
- **Ebenen**: **Spiegelungen**, **Gleitspiegelungen**
- **Inversionszentren**

**Symmetrieelemente anzeigen** (= die Symbolleisten-Schaltfläche **Sym.-Elem.**) schaltet alle ein/aus. Für jede Gruppe können Sie die Symbolgröße (%) und die Farbe anpassen, bei Achsen und Ebenen zusätzlich die Linienbreite.

### Sonstiges

![Tab „Sonstiges“](../assets/cap-de-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Zusatzelemente**: die Anzeigegrößen von Lichtkugel, Achsen und Legende. **Nach Element gruppieren** schaltet die Legendenanzeige um.
- **Gebundene Atome**: **Gebundene Atome anzeigen, auch wenn sie außerhalb der Grenzen liegen** zeichnet auch Atome außerhalb des Zeichenbereichs, wenn sie an Atome innerhalb davon gebunden sind.
- **Beschriftung**: Einstellungen der Atombeschriftungen in der 3-D-Ansicht — **Beschriftung anzeigen**, **Schriftgröße**, **Weißer Rand** und die Beschriftungsfarbe (**Materialfarbe verwenden** oder **Feste Farbe verwenden**). Ein Klick auf einen Eintrag der Atomlegende schaltet die Beschriftungen dieses Atoms (bzw. mit **Nach Element gruppieren** dieses Elements) einzeln um.

---

## Symbolleiste

![Symbolleiste](../assets/cap-de-auto/FormStructureViewer.toolStrip1.png)

| Schaltfläche | Beschreibung |
|--------|-------------|
| Achsen | Achsenorientierung anzeigen (Größe = Gitterkonstante) |
| Licht | Lichtrichtung einstellen |
| Legende | Atomlegende |
| Atome | Die Atome ein-/ausblenden; beim Ausblenden verschwinden auch Bindungen, Polyeder und Beschriftungen |
| Beschriftungen | Atombeschriftungen umschalten |
| Elementarzelle | Die gesamte Elementarzelle einschließlich Flächen, Kanten und Subzellen ein- oder ausblenden |
| Sym.-Elem. | Symmetrieelemente umschalten |
| Rotation zurücksetzen | Zur Ausgangsorientierung zurückkehren |
| Wie Vesta | Zu einem Erscheinungsbild im VESTA-Stil wechseln: Atomfarben und -radien werden zurückgesetzt, und die Bindungsliste wird durch die Standardbindungen **ersetzt** |

---

## Siehe auch

- [Hauptfenster](0-main-window.md)
- [Kristalldatenbank](1-crystal-database.md)
- [Symmetrieinformationen](2-symmetry-information.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)
