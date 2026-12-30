# Stereonetz

Das **Stereonetz** stellt Kristallebenen und Achsenrichtungen mithilfe der stereografischen Projektion dar.

![Stereonetz](../assets/cap-de-auto/FormStereonet.png)

---

## Tastatur- & Maus-Kurzbefehle

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linksziehen nahe der Mitte | Den Kristall kippen |
| Linksziehen im äußeren Bereich | Den Kristall um die Blickachse drehen |
| Linksdoppelklick | Zwischen der Projektion **Ebenen** und **Achsen** umschalten |
| Mausrad auf / ab | Hineinzoomen (×2) / Herauszoomen (×1/2) am Cursor |
| Rechtsklick | Herauszoomen (×1/1,2) |
| Rechtsziehen eines Rahmens | In den ausgewählten Bereich hineinzoomen |
| Mittelziehen | Verschieben |
| Maus bewegen (ohne Taste) | Die (hkl)/[uvw] unter dem Cursor ablesen — nützlich zum Indizieren eines gemessenen Reflexes (auch auf der unteren Halbkugel) |

Linksziehen auf dem 2D-Netz dreht den **Kristall**; der Rotationszustand wird über alle Fenster hinweg geteilt. Auch <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + Pfeiltasten drehen den Kristall (siehe [Hauptfenster](0-main-window.md#keyboard-mouse-shortcuts)).

Die mit **3D-Ansicht** angezeigte Kugel verwendet ReciPros Standard-[OpenGL-Ansichtsnavigation](21-shortcuts.md), die nur den Blickpunkt ändert, nicht die Kristallorientierung.

Das Menü **Tastenkürzel-Hinweise** des Fensters führt diese Operationen ebenfalls auf.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Hauptbereich

Hier wird die Stereonetz-Projektion der Kristallebenen, Richtungsindizes und Kikuchi-Linien des ausgewählten Kristalls angezeigt.

---

## Datei-Menü

Speichert, kopiert oder druckt das Stereonetz. Eine eingefügte Metadatei (Vektorformat) erlaubt das Bearbeiten von Schriftarten und Linienstärken in PowerPoint oder anderen Vektoreditoren.

| Menüeintrag | Beschreibung |
|-------------|--------------|
| Bild speichern ▸ Als Bild (PNG-Format) / Als Metadatei (EMF/SVG/PDF) | Als Rasterbild (PNG) oder als Vektordatei (EMF, SVG oder PDF, gewählt über den Dateityp im Speichern-Dialog) speichern |
| In Zwischenablage kopieren ▸ Als Bild / als Metadatei (EMF) | Das Stereonetz kopieren |
| Video speichern ▸ Stereonetz / 3D | Ein Rotationsvideo (MP4) des Stereonetzes oder der 3-D-Ansicht speichern, mit demselben Dialog zur Filmeinstellung wie in der [Strukturansicht](5-structure-viewer.md#menü-datei) (nur Rotation) |
| Seite einrichten / Druckvorschau / Drucken | Das Stereonetz drucken |

---

## Mode

![Modus](../assets/cap-de-auto/FormStereonet.panel3.groupBoxMode.png)

### Projektionsziel

Wählen Sie aus, was auf das Netz projiziert werden soll.

- **Achsen** — projiziert die Richtungsindizes \([uvw]\).
- **Ebenen** — projiziert die Kristallebenennormalen \((hkl)\).
- **Kikuchi-Linienpaare** — projiziert Kikuchi-Linienpaare.

### Projektionsmethode

| Methode | Beschreibung |
|--------|-------------|
| **Winkeltreu** (Wulff / stereografisch) | Erhält die lokalen Winkel an den Schnittpunkten projizierter Kurven. Raumwinkel bleiben nicht erhalten. Dient zum Ablesen von Winkeln zwischen Achsen oder Ebenen: Den Winkel zwischen zwei Polen liest man auf dem Wulff-Netz entlang des Großkreises ab, der durch beide Pole verläuft. |
| **Flächentreu** (Schmidt / flächentreu / Lambert) | Erhält den Raumwinkel (die Fläche) jeder Region, verzerrt aber die Winkel. Bevorzugt für statistische Polfiguren, bei denen die relative Dichte von Bedeutung ist. |

### Hemisphäre

Wählen Sie mit **Obere** oder **Untere** die Hemisphäre, deren Richtungen projiziert werden. Obere ist die $+Z$-Seite (zum Betrachter hin, siehe [Anhang A1.1](appendix/a1-coordinate-system/1-orientation.md)). Bei **Untere** wird die $Z$-Komponente jeder Richtung vor der Projektion umgekehrt, und die Punkte werden als **offene Kreise** statt als gefüllte gezeichnet.

### Anzeigeoptionen

- **Indexbeschriftung**: Indexbeschriftungen ein-/ausblenden.
- **Strukturfaktoren auf Intensität anwenden**: Wenn **Ebenen** oder **Kikuchi-Linienpaare** ausgewählt ist, wird jedes Element mit seinem Strukturfaktor gewichtet (Wellenquelle und Wellenlänge im [Wave-Tab](#wave) festlegen). Das Gewicht ist $I_{\mathrm{rel}} = |F_{hkl}|^2 / \max|F|^2$ über die angezeigte Menge: Im Modus **Ebenen** wird der Punktradius mit $\sqrt{I_{\mathrm{rel}}}$ multipliziert (d. h. $\propto |F_{hkl}|$); im Modus **Kikuchi-Linienpaare** ist die Deckkraft der Linien $I_{\mathrm{rel}}$.
- **Anomale Dispersion**: bezieht die Terme $f'$, $f''$ der anomalen Röntgendispersion in die Strukturfaktoren ein. Nur für Röntgenstrahlen und im Modus **Ebenen** / **Kikuchi-Linienpaare** verfügbar.

> Für hexagonale Kristalle und trigonale Kristalle in hexagonaler Aufstellung kann die Miller-Bravais-Notation (4-Index) über **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** im Hauptfenster aktiviert werden.

---

## Indices

![Indizes](../assets/cap-de-auto/FormStereonet.panel3.groupBoxIndices.png)

Legt fest, welche Kristallebenen / Achsen gezeichnet werden.

### Bereichsmodus

Geben Sie den Bereich jedes Index von \([uvw]\) oder \((hkl)\) als ±-Wert an; 2 umfasst zum Beispiel −2 bis 2. Projiziert werden nur Indizes, deren größter gemeinsamer Teiler 1 ist, gruppiert in Sätze kristallographisch äquivalenter Indizes.

### Strukturfaktor-Modus

Nur für **Ebenen** und **Kikuchi-Linienpaare** verfügbar. Projiziert die Ebenen mit dem größten $|F_{hkl}|^2$ für die aktuelle Wellenquelle. **Max.** gibt die angestrebte Anzahl an. Äquivalente Ebenen zählen einzeln, werden aber stets als vollständige Gruppe hinzugefügt. Dadurch kann die tatsächliche Anzahl höher ausfallen. Im Modus **Ebenen** wird nur der stärkste der Reflexe in derselben Richtung angezeigt (z. B. wird 222 übersprungen, wenn 111 stärker ist).

### Spezifizierter Modus

Legt bestimmte Achsen oder Ebenen einzeln fest. Geben Sie einen Index ein und drücken Sie **Hinzufügen**, um ihn zu registrieren, oder **Entfernen**, um ihn zu löschen. Wenn **Äquivalente Indizes einschließen** aktiviert ist, werden auch alle kristallographisch äquivalenten Indizes gezeichnet.

### Colour / Size

Legen Sie **Farbe** und **Größe** der eingezeichneten Punkte fest. Aktivieren Sie **Farbe rotieren**, um jeden Satz äquivalenter Achsen/Ebenen unterschiedlich farblich zu codieren.

---

## 3D Options

![3D Options](../assets/cap-de-auto/FormStereonet.panel3.panel3DOptions.png)

Wird angezeigt, wenn **3D-Ansicht** aktiviert ist; die 3-D-Kugel erscheint rechts neben dem Netz.

- **Startansicht**: setzt die 3-D-Ansicht auf die Standardrichtung und den Standardzoom zurück.
- **Beschriftung**: zeichnet Indexbeschriftungen in 3-D. Richtungen werden als [uvw] beschriftet; die Vier-Index-Form (bei aktiviertem **Miller-Bravais-Index (hkil) verwenden**) wird nur für Ebenen und Kikuchi-Linien verwendet.
- **Halbkugel**: zeichnet nur die Pole auf der oberen ($Z>0$) Halbkugel.
- **Stereonetz**: zeichnet die Projektionsebene (das Netz) in 3-D, mit den projizierten Punkten der Pole der oberen Halbkugel.
- **Kugel-Umriss**: zeichnet das Breiten-/Längengradgitter der Kugel.
- **Projektionslinien** (bei aktiviertem **Stereonetz**): zeichnet die Hilfsprojektionslinien jedes Pols der oberen Halbkugel — eine Gerade vom Südpol $(0,0,-1)$ zum Pol bei Wulff, einen Bogen bei Schmidt.
- **Tiefenabblendung**: Stärke der Tiefenabblendung der 3-D-Ansicht.

---

## Tab-Menü

### Appearance

![Registerkarte Darstellung](../assets/cap-de-auto/FormStereonet.tabControl.tabPage1.png)

#### Outline

Darstellung des Begrenzungskreises und des Gitters aus Längen- und Breitenkreisen. Wählen Sie **Äquator** oder **Pol**. Sie können die **1°-Linien** ein- oder ausblenden, die Farbe für **Hintergrund** und die Gitterfarben **90° / 10° / 1°** wählen und mit dem Schieberegler die **Linienbreite** einstellen.

#### Index labels

- **Größe** : Größe der Indexbeschriftungen.
- **Farbe** : verwendet eine einzige feste Farbe für alle Indexbeschriftungen anstelle der punktbezogenen Farbe.
- **Trenner** : Zeichen, das zwischen den Indizes jeder Beschriftung gesetzt wird: **Kein** (z. B. 100), **Leer** (1 0 0) oder **Komma** (1,0,0).

#### Kikuchi line mode

- **Punktgröße** — Größe der eingezeichneten Punkte.
- **Punkt** / **Beschriftung** — Farben der Punkte und ihrer Beschriftungen.

### Großkreis

![Registerkarte Großkreis](../assets/cap-de-auto/FormStereonet.tabControl.tabPage2.png)

Zeichnen Sie Großkreise (Kleinkreise werden nicht unterstützt). Ein Großkreis ist der geometrische Ort der Normalen der Ebenen einer Zone. Geben Sie ihn über den **Zonenachsenindex** \([uvw]\) oder über **Zone aus zwei Ebenen** an (das Kreuzprodukt der beiden Tripel von Miller-Indizes ergibt die Indizes der Zonenachse). Verwenden Sie **Hinzufügen** / **Entfernen**, um die Liste zu bearbeiten; das Abwählen eines Eintrags blendet diesen Kreis aus. Farbe und Linienstärke sind ebenfalls konfigurierbar. Projektionsmethode und Halbkugel folgen [Mode](#mode).

### Wave {#wave}

![Registerkarte Welle](../assets/cap-de-auto/FormStereonet.tabControl.tabPage4.png)

Legt die Wellenquelle (X-ray / electron / neutron) sowie die Wellenlänge oder Energie fest, mit denen die Kristallstrukturfaktoren berechnet werden (**Strukturfaktoren auf Intensität anwenden** in [Mode](#mode)). Wird nur verwendet, wenn **Ebenen** oder **Kikuchi-Linienpaare** das Projektionsziel ist. Im Modus **Kikuchi-Linienpaare** legt die Wellenlänge außerdem den Bragg-Winkel fest, d. h. den Abstand jedes Linienpaars.

---

## Siehe auch

- [Hauptfenster](0-main-window.md)
- [Rotationsgeometrie](4-rotation-geometry.md)
- [Strukturansicht](5-structure-viewer.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Grundlegendes Koordinatensystem & Kristallorientierung](appendix/a1-coordinate-system/1-orientation.md)
