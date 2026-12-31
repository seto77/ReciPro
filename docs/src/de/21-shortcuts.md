# Tastatur- & Maus-Kurzbefehle

Funktionen, die **Tastenkombinationen** und **Maustasten in Verbindung mit Modifikatortasten** zugeordnet und auf keiner Schaltfläche und in keinem Menü sichtbar sind. <kbd>F1</kbd> funktioniert in **jedem** Fenster und öffnet die zugehörige Seite dieses Online-Handbuchs.

---

## Programmstart, Kristalldrehung und Screenshots der Benutzeroberfläche

Die Tastenkürzel zum Drehen des Kristalls funktionieren in allen Fenstern außer im Makro-Editor und in Dialogen.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + Pfeiltasten | Den Kristall einen Schritt in diese Richtung drehen (zwei Pfeile gleichzeitig für eine Diagonale) |
| <kbd>CTRL</kbd> beim Start von ReciPro gedrückt halten | Mit deaktiviertem OpenGL starten (Wiederherstellung bei Grafikproblemen; nur für diesen Start, wird nicht gespeichert) |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> (beliebiges Fenster) | Das (experimentelle) GUI-Erfassungswerkzeug für das aktive Fenster öffnen |

### Numerische Eingabefelder

Gilt für die meisten Fenster.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>↑</kbd> / <kbd>↓</kbd> (Feld fokussiert, Drehschaltflächen sichtbar) | Den Wert schrittweise erhöhen / verringern, genau wie mit den Drehschaltflächen |
| <kbd>ENTER</kbd> | Den eingegebenen Wert übernehmen |
| <kbd>SHIFT</kbd>+<kbd>ENTER</kbd> oder <kbd>CTRL</kbd>+<kbd>ENTER</kbd> | Den eingegebenen Rechenausdruck auswerten und durch das Ergebnis ersetzen |

### Berechnung starten und stoppen

In [HRTEM/STEM](9-hrtem-stem-simulator/index.md), [Spot ID v1](10-spot-id.md), [Spot ID v2](11-spot-id-v2.md), [EBSD](12-ebsd-simulation.md) und [Elektronenbahnen](8-electron-trajectory.md). Entspricht dem Klick auf die Schaltfläche im Fenster.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F5</kbd> | Die Berechnung starten (Spot ID: Zonenachsen suchen oder Reflexe identifizieren; EBSD: Master-Pattern erstellen) |
| <kbd>SHIFT</kbd>+<kbd>F5</kbd> | Die Berechnung stoppen (HRTEM/STEM, Spot ID v2, EBSD) |

---

## Gemeinsame Interaktionsmodelle

Fast jede interaktive Ansicht in ReciPro gehört zu einer von drei Familien mit jeweils denselben Zieh- und Zoom-Operationen.

### 3-D-OpenGL-Ansichten { #3d }

Verwendet von der [Strukturansicht](5-structure-viewer.md), der [Rotationsgeometrie](4-rotation-geometry.md), der 3-D-Kugel des [Stereonetzes](6-stereonet.md), den [Elektronenbahnen](8-electron-trajectory.md) und den Geometrie-/Master-Pattern-Ansichten von [EBSD](12-ebsd-simulation.md).

| Aktion | Ergebnis |
|--------|--------|
| Linksziehen | Drehen — Trackball nahe der Mitte, in-plane-Rollen nahe dem Rand |
| Rechtsziehen auf/ab oder Mausrad | Zoomen |
| Mittelziehen | Verschieben (nur wo aktiviert) |
| <kbd>CTRL</kbd> + Rechtsziehen auf/ab | Kameradistanz ändern (nur im Perspektivmodus) |
| <kbd>CTRL</kbd> + Rechts-Doppelklick | Zwischen orthografischer / perspektivischer Projektion umschalten |

Einzelne Fenster können Verschieben oder Zoomen abschalten (zum Beispiel ist bei den Elektronenbahnen und den EBSD-3-D-Ansichten das Verschieben deaktiviert).

### Beugungsmuster-Ansichten { #pattern }

Verwendet vom Muster des [Beugungssimulators](7-diffraction-simulator/index.md), dem Kikuchi-Muster von [EBSD](12-ebsd-simulation.md) und dem 2-D-[Stereonetz](6-stereonet.md). **Beim Ziehen drehen Sie den Kristall**. Alle verknüpften Fenster werden gleichzeitig aktualisiert. Auch in der 3D-Hauptansicht der Strukturansicht ändert das Ziehen mit der linken Maustaste die Kristallorientierung.

| Aktion | Ergebnis |
|--------|--------|
| Linksziehen nahe der Mitte | Den Kristall kippen |
| Linksziehen im äußeren Bereich | Den Kristall um die Blick-/Strahlachse drehen |
| Mausrad auf / ab | Hineinzoomen (×2) / Herauszoomen (×1/2) am Cursor |
| Rechtsklick | Herauszoomen (×1/1,2) |
| Rechtsziehen eines Rahmens | In den gewählten Bereich hineinzoomen |
| Mittelziehen | Verschieben |

Im Beugungssimulator bleibt das Zentrum beim Zoomen erhalten, wenn **Fest** aktiviert ist.

### Bildansichten { #image }

Verwendet von den Ergebnisbereichen von [HRTEM/STEM](9-hrtem-stem-simulator/index.md), dem Bild von [Spot ID v2](11-spot-id-v2.md) und dem 2-D-Master-Pattern von [EBSD](12-ebsd-simulation.md).

| Aktion | Ergebnis |
|--------|--------|
| Linksziehen / Mittelziehen | Verschieben |
| Mausrad auf / ab | Hineinzoomen (×2) / Herauszoomen (×1/2) am Cursor |
| Rechtsziehen eines Rahmens | In den gewählten Bereich hineinzoomen |
| Rechtsklick / Doppelklick mit der rechten Maustaste | Herauszoomen (×1/1,2 pro Klick). Ein Doppelklick zählt zweimal |

---

## Referenz je Fenster

### 0. Hauptfenster
[Seite öffnen →](0-main-window.md) · Siehe auch die obigen Tastenkürzel für Programmstart, Kristalldrehung und Screenshots der Benutzeroberfläche.

| Kurzbefehl | Aktion |
|----------|--------|
| Linksziehen des Orientierungs-Widgets (unten links) | Den Kristall drehen |
| Rechts-Doppelklick auf das Orientierungs-Widget | Das Widget-Bild in die Zwischenablage kopieren |
| Einfachklick / Doppelklick auf eine Funktionsschaltfläche | Dieses Fenster ein-/ausschalten / in den Vordergrund zwingen |
| Rechtsklick auf einen Kristall in der Liste | Kontextmenü (Umbenennen / Als CIF exportieren / Duplizieren / Löschen) |
| Doppelklick auf die Beschriftung des Zonenachsenindex (`[u v w]`) | Das Max-UVW-Feld ein-/ausblenden |
| Eine Datei ablegen | Eine Kristallliste (`.xml`, `.out`) oder einen Kristall (`.cif`, `.amc`) laden |

### 1. Kristalldatenbank
[Seite öffnen →](1-crystal-database.md)

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>ENTER</kbd> in einem Suchfeld | Die Suche ausführen |
| Klick auf eine Ergebniszeile | Diesen Kristall laden |
| Klick auf ein Element im Popup **Periodensystem** | Seinen Filter durchschalten: *kann enthalten oder nicht* → *muss enthalten* → *muss ausschließen* |

### 2. Symmetrieinformationen · 3. Strahl-Wechselwirkung
Symmetrieinformationen haben keine besonderen Tasten-/Mauskombinationen. In der Strahl-Wechselwirkung lässt sich der vertikale Cursor im Diagramm **Streufaktoren** ziehen, um den Wert jedes Elements abzulesen.
[Symmetrie →](2-symmetry-information.md) · [Strahl-Wechselwirkung →](3-beam-interaction.md)

### 4. Rotationsgeometrie
[Seite öffnen →](4-rotation-geometry.md) — sechs **verknüpfte** [3-D-Ansichten](#3d); das Drehen einer beliebigen dreht alle sechs zugleich. Bei den kleinen *Axes*-/*Objects*-Ansichten sind Zoom und Verschieben deaktiviert.

### 5. Strukturansicht
[Seite öffnen →](5-structure-viewer.md) — die Hauptansicht ist eine [3-D-Ansicht](#3d).

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Das gerenderte Bild in die Zwischenablage kopieren |
| Links-Doppelklick auf ein Atom | Koordinaten, Abstände zu benachbarten Atomen und Bindungswinkel anzeigen |
| Linksziehen des Kristallachsen-Gizmos | Das Modell drehen (kein in-plane-Drehen) |
| Linksziehen des Licht-Gizmos | Die Beleuchtungsrichtung ändern |

### 6. Stereonetz
[Seite öffnen →](6-stereonet.md) — das 2-D-Netz ist eine [Beugungsmuster-Ansicht](#pattern); die optionale 3-D-Kugel ist eine [3-D-Ansicht](#3d).

| Kurzbefehl | Aktion |
|----------|--------|
| Links-Doppelklick auf das Netz | Zwischen der Projektion **Ebenen** und **Achsen** umschalten |
| Maus über das Netz bewegen | Die (hkl)/[uvw] unter dem Cursor ablesen |

### 7. Beugungssimulator
[Seite öffnen →](7-diffraction-simulator/index.md) — das Muster ist eine [Beugungsmuster-Ansicht](#pattern).

| Kurzbefehl | Aktion |
|----------|--------|
| Links-Doppelklick auf einen Reflex | Reflexdetails anzeigen (Index, *d*, Strukturfaktor, Anregungsfehler) |
| <kbd>CTRL</kbd> + Mittelziehen | Das Detektorzentrum verschieben (wenn der Detektorbereich angezeigt wird) |
| Rechts-Doppelklick auf die Statusleiste | Eine Textzusammenfassung der aktuellen Einstellungen kopieren |
| Rechts-Doppelklick auf eine aktive Ebenen-Schaltfläche (Spots / Kikuchi / Debye / Scale) | Diese Ebene blinken lassen |
| Links-Doppelklick auf das Stereonetz — Fenster **TEM-Halter** | Die Halterkippung auf diesen Punkt setzen |
| Pfeiltasten — Fenster **TEM-Halter** | Die Halterkippung schrittweise ändern (zuvor **Pfeiltasten aktivieren** anhaken; nur solange das Halterfenster aktiv ist) |
| `.prm`/Bild ablegen — **Detektorgeometrie**, oder `.txt` — **Dynamische Kompression** | Diese Daten laden |

### 8. Elektronenbahnen
[Seite öffnen →](8-electron-trajectory.md) — eine [3-D-Ansicht](#3d) mit deaktiviertem Verschieben.

### 9. HRTEM-/STEM-Simulator
[Seite öffnen →](9-hrtem-stem-simulator/index.md) — die Ergebnisbereiche sind [Bildansichten](#image) und verschieben/zoomen gemeinsam.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>C</kbd> (Bildraster fokussiert) | Das/die Bild(er) als Metadatei in die Zwischenablage kopieren |
| <kbd>CTRL</kbd> + Rechtsziehen eines Rahmens | Einen rechteckigen Bereich auswählen |
| Links-Doppelklick auf einen Bereich | Diesen Bereich maximieren / das Raster wiederherstellen (Mehrbereich-Layouts) |

### 10. Spot ID v1
[Seite öffnen →](10-spot-id.md) — es gibt keine Bildansicht (die Reflexgeometrie wird als Zahlen eingegeben).

| Kurzbefehl | Aktion |
|----------|--------|
| Doppelklick auf eine Zeile in der Ergebnisliste | Diesen Kristall auswählen und in die passende Zonenachse drehen |

### 11. Spot ID v2
[Seite öffnen →](11-spot-id-v2.md) — das Bild ist eine [Bildansicht](#image) mit darüberliegender Reflexbearbeitung.

| Kurzbefehl | Aktion |
|----------|--------|
| Links-Doppelklick auf das Bild | Einen Reflex hinzufügen (Peak-angepasst) |
| <kbd>CTRL</kbd> + Links-Doppelklick | Einen Reflex hinzufügen und als direkten (000) Strahl markieren |
| Linksklick auf einen Reflex | Den nächstgelegenen Reflex auswählen |
| <kbd>CTRL</kbd> + Rechtsklick auf einen Reflex | Den nächstgelegenen Reflex löschen |
| <kbd>CTRL</kbd> + Pfeiltasten | Den gewählten Reflex um ein Bildschirmpixel verschieben |
| <kbd>SHIFT</kbd> gedrückt halten und nacheinander drei Reflexe links anklicken | Den Winkel im Bild messen (Ende → Scheitel → Ende). Mit <kbd>SHIFT</kbd> + Klick abseits der Reflexe oder mit <kbd>ESC</kbd> löschen Sie die Messung |
| Doppelklick auf die Nummer eines Reflexes in der Tabelle | Zu diesem Reflex zoomen (×2) |

### 12. EBSD-Simulation
[Seite öffnen →](12-ebsd-simulation.md) — das Kikuchi-Muster ist eine [Beugungsmuster-Ansicht](#pattern); die 3-D-Ansichten sind [3-D-Ansichten](#3d) (Verschieben aus); das 2-D-Master-Pattern ist eine [Bildansicht](#image).

| Kurzbefehl | Aktion |
|----------|--------|
| Doppelklick auf das Kikuchi-Muster | Die Detektor-Teilzelle unter dem Cursor auswählen und ihre Statistik anzeigen |
| Bei eingeschalteter Auswahl **Zonenachse**: linker Doppelklick / Linksklick / <kbd>CTRL</kbd> + Rechtsklick auf das Muster | Einen Zonenachsenpunkt hinzufügen / auswählen / den Punkt im Umkreis von 5 Bildschirmpixeln entfernen |

### 20. Makro
[Seite öffnen →](20-macro/index.md)

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Den Editortext im ausgewählten Makro speichern, sofern der Name im Namensfeld mit dem Namen des Makros übereinstimmt |
| <kbd>F10</kbd> | Einen Schritt weiter (während der schrittweisen Ausführung) |
| Doppelklick auf eine Zeile in der Funktionshilfe-Liste | Die Signatur dieser Funktion an der Einfügemarke einfügen |
| Eine `.mcr`-Datei auf das Fenster ziehen | Sie in den Editor laden und zur Makroliste hinzufügen (der Dateiname wird zum Makronamen) |
