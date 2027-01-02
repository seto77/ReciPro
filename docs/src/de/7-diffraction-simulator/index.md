---
title: Diffraction Simulator
---

# Beugungssimulator

Der **Beugungssimulator** simuliert Einkristall-Röntgen-, Neutronen- und Elektronenbeugungsmuster.

![Beugungssimulator](../../assets/cap-de-auto/FormDiffractionSimulator.png)

Der Zeichenbereich für das Beugungsmuster befindet sich links, der Bereich **Simulationseinstellungen** rechts. Die Kombination aus Wellenquelle und Optik bestimmt den Modus (Röntgenbeugung, Neutronenbeugung, SAED, PED, CBED), und die rechten Bereiche ändern sich entsprechend.

---

## Wie sich diese Seite und die Modus-Seiten die Arbeit aufteilen

Diese Seite behandelt die allen Modi gemeinsamen Operationen. Die Einträge unter **Simulationseinstellungen** finden Sie auf der Seite des jeweiligen Modus in der [Modus-Schnellübersicht](#modus-schnellübersicht).

Der **ALCHEMI-Simulator** ist kein Modus, sondern ein Unterfenster, das über das Menü **Optionen** geöffnet wird ([ALCHEMI-Simulation](4-alchemi-simulation.md)).

Wird der Beugungssimulator ausgeblendet, werden auch alle seine Unterfenster ausgeblendet. Wird er wieder angezeigt, öffnet sich nur das CBED-Fenster (im Konvergenzmodus) von selbst wieder.

---

## Modus-Schnellübersicht

| Wellenquelle | Optik | Modus | Seite |
|------------|--------------------|------|------|
| Elektron | Paralleler Strahl | SAED (Feinbereichsbeugung, selected-area electron diffraction) | [SAED-Simulation](1-saed-simulation.md) |
| Elektron | Präzession (Elektron) | PED (Präzessions-Elektronenbeugung) | [PED-Simulation](2-ped-simulation.md) |
| Elektron | Konvergenz (Elektron) | CBED (konvergente Elektronenbeugung) | [CBED-Simulation](3-cbed-simulation.md) |
| Röntgen | Paralleler Strahl | Röntgenbeugung | [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md) |
| Röntgen | Präzession (Röntgen, ZOLZ) | Präzessions-Röntgen (Präzessionskamera) | [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md) |
| Röntgen | Rück-Laue (Röntgen) | Rückstrahl-Laue | [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md) |
| Neutron | Paralleler Strahl | Neutronenbeugung | [Neutronen-Abschnitt der Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md) |

> **Hinweis**: Ein Wechsel der Wellenquelle setzt die Optik stets auf **Paralleler Strahl** zurück. Die Auswahl von **Präzession (Elektron)** oder **Konvergenz (Elektron)** schaltet die Intensitätsberechnung automatisch auf **Dynamische Theorie** um. **Dynamische Theorie** wird nur für Elektronen angeboten (bei Auswahl von Röntgenstrahlen oder Neutronen wird auf **Kinematisch & Anr.-Fehler** zurückgeschaltet).

---

## Tastatur- & Maus-Kurzbefehle

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linksziehen nahe der Mitte | Den Kristall kippen |
| Linksziehen im äußeren Bereich | Den Kristall um die Strahlachse drehen |
| Linksdoppelklick auf einen Reflex | Reflexdetails anzeigen (Index, *d*, Strukturfaktor, Anregungsfehler) |
| Mittelziehen | Das Muster verschieben |
| <kbd>CTRL</kbd> + Mittelziehen | Das Detektorzentrum verschieben (wenn der Detektorbereich angezeigt wird) |
| Mausrad | Pro Raststufe um ×2 hinein-/herauszoomen; der Punkt unter dem Cursor wird in die Mitte der Ansicht gebracht (bei angehaktem **Fest** bleibt das feste Zentrum erhalten) |
| Rechtsklick | Herauszoomen (×1/1,2) |
| Rechtsziehen eines Rahmens | In den ausgewählten Bereich hineinzoomen |
| Rechtsdoppelklick auf die Statusleiste | Eine Textzusammenfassung der aktuellen Einstellungen kopieren (Kristall und Euler-Winkel, Quelle, Optik, Intensitätsberechnung, Detektorgeometrie usw.) |
| Doppelklick mit der rechten Maustaste auf eine aktive Schaltfläche (**Reflexe** / **Kikuchi-Linien** / **Debye-Ringe** / **Maßstab**) | Die zugehörige Ebene blinken lassen |

Diese Liste finden Sie auch im Menü **Tastenkürzel-Hinweise** des Fensters. Die Tastenkürzel des Hauptfensters zum Drehen des Kristalls (<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + Pfeiltasten) funktionieren auch hier.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](../21-shortcuts.md)** für alle Fenster einschließlich der Unterfenster.

---

## Hauptbereich

### Mausposition

Die Zeile **Mausposition:** über dem Muster zeigt für die Cursorposition *d* und *d*⁻¹ (in nm und nm⁻¹ bzw. Å und Å⁻¹, entsprechend der Längeneinheit des Hauptfensters) und 2θ (in Grad und in rad bzw. unter 0,1 rad in mrad). Das Anhaken von **Details** fügt die Detektorkoordinaten (mm, Ursprung = Lotfußpunkt von der Probe), die Realraumkoordinaten (mm, Ursprung = Kristall) und die Reziprokraumkoordinaten (nm⁻¹) hinzu. Im Rück-Laue-Modus werden *d* und die Reziprokraumwerte als „-“ angezeigt, und 2θ ist der Streuwinkel (180° am Strahlloch in der Mitte, nach außen abnehmend).

---

## Menü „Datei“

![Datei-Menü](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.fileToolStripMenuItem.png)

| Menüpunkt | Beschreibung |
|-----------|-------------|
| **Bild speichern** | Das angezeigte Beugungsmuster mit **Als Bild (PNG-Format)...** oder **Als Metadatei (EMF/SVG/PDF)...** speichern. Der Dateityp im Speicherdialog bestimmt das Format der Metadatei. Reflexe, Indizes und Beschriftungen bleiben als Vektoren erhalten; bei PDF kann ein Teil des Textes in Konturen umgewandelt werden. PNG-Dateien enthalten außerdem die Berechnungsbedingungen als englischen Text (*Description*). |
| **Detektorbereich speichern** | Nur den Detektorbereich speichern (PNG / EMF / SVG / PDF), auf dem Pixelraster des Detektors. Wird nur angezeigt, solange der Detektorbereich dargestellt ist. Ist ein überlagertes Bild geladen, wird gefragt, ob es einbezogen werden soll. |
| **CBED-Scheiben speichern** | Nur im CBED-Modus verfügbar. Wählen Sie **Als Einzelbilder (PNG-Format)...**, **Als Einzelbilder (TIFF-Format)...**, **als Sammelbild (PNG-Format)** oder **als Sammelbild (TIFF-Format)**. Gespeichert werden stets die berechneten CBED-Scheiben, auch wenn der Detektorbereich angezeigt wird. TIFF enthält die berechnete Intensität (einfallender Strahl = 1), unabhängig von Helligkeit und γ; PNG enthält die angezeigten Farben. Beide enthalten die Berechnungsbedingungen als englischen Text. |
| **Kopieren** | Das angezeigte Bild in die Zwischenablage kopieren (**als Bild** / **als Metadatei (EMF)**). |
| **Detektorbereich kopieren** | Denselben Bereich wie bei **Detektorbereich speichern** in die Zwischenablage kopieren. |
| **CBED-Scheiben kopieren** | Nur im CBED-Modus: die Scheiben **als Sammelbild** kopieren. |
| **Video speichern** | Ein Video des **Beugungsmuster**s oder der Ansicht **Reziproker Raum** aufzeichnen. |
| **Seite einrichten / Druckvorschau / Drucken** | Das angezeigte Muster drucken. |

### Voreinstellungen

![Voreinstellungen-Menü](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.menuStrip1.presetToolStripMenuItem.png)

Setzt nur die Strahlung und ihre Energie: **Elektron 300 kV**, **Elektron 200 kV**, **Elektron 120 kV**, **Röntgen 30 keV**, **Röntgen 20 keV**, **Röntgen 17.48 keV (MoKα₁)** und **Röntgen 8.048 keV (CuKα₁)** (die letzten beiden wählen die Kα₁-Linie von Mo bzw. Cu).

### Menüs Optionen und Hilfe

| Menüpunkt | Beschreibung |
|-----------|-------------|
| **Optionen > Dynamische Kompression** | Öffnet das Fenster [Dynamische Kompression](#dynamische-kompression) (zusammen mit dem Fenster der Detektorgeometrie). |
| **Optionen > ALCHEMI-Simulator...** | Öffnet den [ALCHEMI-Simulator](4-alchemi-simulation.md). |
| **Hilfe > Grundkonzept der Bethe-Methode** | Öffnet den [Anhang zur Bloch-Wellen-Methode](../appendix/a3-bloch-wave/index.md) des Online-Handbuchs im Browser. |

---

## Symbolleiste {#toolbar}

![Symbolleiste](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.toolStrip3.png)

| Schaltfläche | Beschreibung |
|--------|-------------|
| Reflexe / Kikuchi-Linien / Debye-Ringe / Maßstab | Die jeweilige Ebene ein-/ausblenden |
| Index / d / 1/d / Abstand / 2θ / χ / Anr.-Fehler / Intensität | Beschriftung für die einzelnen Reflexe auswählen |

---

## Schirm- und Detektorinformationen

### Schirm

![Anzeigeeinstellungen](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.groupBoxMonitor.png)

| Element | Beschreibung |
|------|-------------|
| **Auflösung** | Die Größe eines Bildschirmpixels, in **mm/px** (auf der Detektorebene) oder **nm⁻¹/px** (wählbar; Standard 0,08 mm/px). Sie ist ein Anzeigemaßstab, muss also nicht der tatsächlichen Detektor-Pixelgröße entsprechen, und ändert sich, wenn Sie mit der Maus zoomen. |
| **Größe (B×H)** | Pixelbreite und -höhe des Zeichenbereichs. Die Obergrenze hängt von Ihrer Bildschirmauflösung ab. |
| **Zentrum setzen auf / Fest** | Legt die Mitte des Zeichenbereichs auf den **Lotfußpunkt**, den Primärstrahlreflex (**direkter Reflex**) oder das Zentrum des Detektors (**Detektor**; nur wenn ein Detektorbereich definiert ist). Bei angehaktem **Fest** (Standard) bleibt das Zentrum dort, und das Verschieben mit der Maus ist deaktiviert. |
| **Horizontal spiegeln / Vertikal spiegeln / Negativbild** | Horizontale und vertikale Spiegelung sowie Farbumkehr, um die Orientierung oder den Kontrast an ein experimentelles Bild anzupassen. **Negativbild** invertiert weder die Kristallfarben noch die Farbskalen der Gauß-Darstellung, die 3D-Ansicht oder ein überlagertes Bild. |
| **Reziproker Raum** | Öffnet neben dem Muster eine 3D-Ansicht der Ewald-Kugel und der reziproken Gitterpunkte und zeigt, welche Reflexe angeregt sind. Ihr Feld **Optionen** legt die Farben (Reflexe nahe der / fern der Ewald-Kugel, Ewald-Kugel, Ursprung, Richtungshilfe), den 3D-Reflexradius (nm⁻¹), den Schwellenwert der relativen Intensität (%), die Transparenz der Reflexe fern der Ewald-Kugel, die Beschriftungen und die Blickrichtung fest (Pfeilschaltflächen mit einem Winkel-**Schritt**, **Startansicht**). |

### Detektor (Kameralänge)

![Detektorgeometrie & Überlagerungsbild](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxDetectorGeometry.png)

- **Kameralänge 2** : Abstand (mm) von der Probe zum Fußpunkt des auf die Detektorebene gefällten Lots (Standard 1000 mm). Er entspricht der üblichen Kameralänge, wenn der Detektor nicht gekippt ist (τ = 0).
- **Details** : Öffnet das Fenster der Einstellungen zur [Detektorgeometrie](#detector-geometry).

### Sonstiges {#misc}

![Sonstiges](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.flowLayoutPanel6.panelDetectorAndMisc.groupBoxMisc.png)

- **Rotationssensitivität** legt fest, um welchen Winkel sich der Kristall beim Ziehen mit der Maus pro Pixel dreht.
- **TEM-Halter-Simulation** : Öffnet das im nächsten Abschnitt beschriebene Fenster.

---

## TEM-Halter-Simulation

![TEM-Halter-Simulation](../../assets/cap-de-auto/FormDiffractionSimulatorHolder.png)

Das Festlegen der Kippwinkel eines Doppelkipp-**TEM-Halters** (**Kippung X** = Primär-, **Kippung Y** = Sekundärrotation) aktualisiert das Beugungsmuster und die Kristallorientierung. Die erreichbaren Orientierungen können auf einem Stereonetz angezeigt werden.

- **Mit aktueller Richtung verknüpfen** : übernimmt die aktuelle Kristallorientierung als Referenz des Halters bei den angegebenen Werten Kippung X / Kippung Y.
- **TEM-Einstellungen** : die Richtung auf dem Stereonetz, in die eine positive Kippung X die Haltermarkierung bewegt (Standard −29°; die Drehachse von Kippung X liegt 90° dazu), und die Polarität von Kippung Y (+: eine positive Kippung Y bewegt die Markierung 90° gegen den Uhrzeigersinn von dieser Richtung).
- **↻ 180° drehen** : dreht den Kristall um 180° um den Strahl, auch wenn im Hauptfenster eine Achse oder Ebene fixiert ist.
- **Linksdoppelklick auf das Stereonetz** : setzt die Halterkippung auf diesen Punkt.
- **Pfeiltasten aktivieren** : Falls angehakt, ändern ←/→ die Kippung X und ↑/↓ die Kippung Y schrittweise, solange dieses Fenster aktiv ist (Schritt 0,1–2°, Standard 0,2°).

Wurden der Kristall oder seine Orientierung in einem anderen Fenster geändert, so werden die dann vorliegende Orientierung und Kippung zur neuen Referenz, wenn dieses Fenster wieder angezeigt oder Kippung X / Kippung Y geändert wird.

---

## Registerkarten für die Überlagerungen {#drawing-overlay-tabs}

Die Registerkarten für Kikuchi-Linien, Debye-Ringe und Maßstab sind aktiv, wenn die jeweilige Ebene in der Symbolleiste eingeschaltet ist.

### Allgemein

![Registerkarte Allgemein](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageGeneral.png)

Legt die **Textgröße** der Beschriftungen fest sowie die Farben der Beschriftung (**Text**), der Markierung **Lotfußpunkt von der Probe**, der Markierung **Direkte Position** und des **Hintergrund**s (die beiden Markierungen lassen sich abschalten). Reflexfarben werden unter **Darstellung** des jeweiligen Modus festgelegt.

### Kikuchi

![Registerkarte Kikuchi](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi.png)

![Kikuchi-Registerkarte (Modus Dynamisch)](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageKikuchi-dynamical.png)

- **Auswahl der Reflexe** : Wählt aus, welche Reflexe die Kikuchi-Linien erzeugen. Entweder **Strukturfaktor** (die *N* stärksten Reflexe nach $\lvert F_{hkl}\rvert$, einschließlich unmittelbar folgender symmetrieäquivalenter Reflexe an der Auswahlgrenze, Feld **Max.** von 1–1000, Standard 100) oder **1/d-Grenzwert** (alle Reflexe, deren 1/d unterhalb des Schwellenwerts liegt; 0–100 nm⁻¹, Standard 10).
- **Modus** : Wie die Kikuchi-Linien gezeichnet werden (Standard **Kinematisch**).
    - **Geometrisch** : alle gewählten Linien in einer festen Farbe.
    - **Kinematisch** : Die Liniendunkelheit folgt der kinematischen relativen Intensität jedes Reflexes.
    - **Dynamisch** : Zweistrahl-dynamische Bandprofile mit thermisch-diffuser Streuung als Quelle. Helle Überschuss-Linien erscheinen auf der Hochwinkelseite, dunkle Defizit-Linien zum Direktstrahl hin. Die Probendicke wird mit den Intensitätseinstellungen geteilt. Aussagekräftig sind nur die relativen Profilformen; die Überschuss-/Defizit-Asymmetrie schwacher Bänder ist nur ein Anhaltspunkt. Während der Berechnung sowie bei Röntgenstrahlen und Neutronen werden geometrische Linien gezeichnet (der Hinweis lautet dann *Nur Elektronen: als Linien*).
- **Einstellungen für Geometrisch / Kinematisch** : **Kikuchi-Linienfarbe** und **Linienbreite**.
- **Einstellungen für Dynamisch** :
    - **Überschuss** / **Defizit** : Farben der hellen (positiver Kontrast) und dunklen (negativer Kontrast) Bandseite.
    - **Bänder** : Anzahl der gezeichneten Bänder (die besten *N* nach dynamischem Kontrast; 1–50, Standard 30).
    - **Qualität** : Abtastpunkte quer über jedes Band (Schnell 65 / Standard 129 / Hoch 257; Standard: Standard).
    - **Kontrast** : Anzeigeverstärkung des Bandkontrasts vor der Kompression.
    - **Skala** : Helligkeitskompressionskurve (Linear / Log / Tanh; Standard Tanh). Eine Darstellungstransformation, keine physikalische Kameraantwort.
    - **Helligkeit fix** : Friert die Helligkeitsnormierung ein, z. B. zum Vergleich verschiedener Orientierungen oder Dicken.
    - Die graue Zeile zeigt Hinweise und die Zahl der gezeichneten Bänder. *source-loss unbalanced* bedeutet, dass die Entstehung der diffusen Streuung und die Absorption der Elektronenwelle mit unterschiedlichen Modellen berechnet werden. *B→0.5 Å²* bedeutet, dass für Atome, deren *B* nicht gesetzt oder praktisch null ist, *B* = 0,5 Å² verwendet wird (die Kristalldaten bleiben unverändert).

### Debye

![Registerkarte Debye](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageDebye.png)

- **Beugungsintensität ignorieren** : Zeichnet alle Debye-Ringe mit derselben Farbe und Intensität, unter Vernachlässigung des Strukturfaktors des Kristalls. Verwenden Sie dies für einen rein geometrischen Vergleich.
- **Index-Beschriftungen anzeigen** : Zeigt die Indizes {*hkl*} in der Nähe jedes Rings an (vier Indizes {*hkil*}, wenn im Hauptfenster **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist und der Kristall hexagonale Achsen verwendet).

### Maßstab

![Registerkarte Maßstab](../../assets/cap-de-auto/FormDiffractionSimulator.toolStripContainer1.panelMain.tabControl.tabPageScale.png)

- **2θ-Maßstabslinie** / **Azimut-Maßstabslinie** : **2θ** steht für konstanten Streuwinkel (konzentrische Kreise; das Zentrum entspricht im Rück-Laue-Modus 180°), **Azimut** für konstanten Azimutwinkel (radiale Linien vom Zentrum aus). Die Farben sind getrennt einstellbar.
- **Linienbreite** : Dicke der Skalenlinien.
- **Teilung** : Dichte der Skalenlinien, **Fein** / **Mittel** (Standard) / **Grob**.
- **Maßstabsbeschriftungen anzeigen** : Ob numerische Beschriftungen auf die Skalenlinien gezeichnet werden.

---

## Beugungsreflex-Informationen {#diffraction-spot-information}

Listet die berechneten Größen für jeden Reflex auf. Öffnen Sie das Fenster mit der Schaltfläche **Reflexdetails** im Bereich **Intensitätsberechnung**. Die Spalten für Φ, Intensität und kumulierte Intensität sind bei dynamischer SAED und PED aussagekräftig. Amplituden und Intensitäten innerhalb der CBED-Scheiben sind nicht aufgeführt. Für Röntgenstrahlung und Neutronen werden $S_g$, $P_g$ und $Q_g$ mit der tatsächlichen Wellenlänge (ohne Brechungskorrektur) berechnet, und die Potentialspalten werden ausgeblendet.

![Beugungsreflex-Informationen](../../assets/cap-de-auto/FormDiffractionSpotInfo.png)

### Schema und Definitionen

Das Schema (oben links) zeigt die Vektoren auf der Ewald-Kugel und definiert die in der Tabelle verwendeten Größen ($\hat{\mathbf{n}}$ ist der Einheitsvektor senkrecht zur Probenoberfläche, $\mathbf{k}$ ist der einfallende Wellenvektor, $\mathbf{g}$ ist der reziproke Gittervektor).

- $P_g = 2\,\hat{\mathbf{n}} \cdot (\mathbf{k} + \mathbf{g})$
- $Q_g = |\mathbf{k}|^2 - |\mathbf{k} + \mathbf{g}|^2 = -\mathbf{g} \cdot (2\mathbf{k} + \mathbf{g})$
- **Anregungsfehler:** $S_g = \dfrac{\sqrt{P_g^2 + 4 Q_g} - P_g}{2}$
- **Bewertungsfunktion:** $R = |\mathbf{g}|\, Q_g^2$ — Reflexe mit kleineren Werten werden in der dynamischen Berechnung zuerst einbezogen. Für den durchgehenden Strahl $g=0$ gilt $R=0$. Bei dynamischer SAED und PED sind die Reflexe in der Regel nach aufsteigendem $R$ geordnet.

### Tabellenspalten

| Spalte | Bedeutung |
|--------|---------|
| **R** | Bewertungsfunktion (oben) |
| **h, k, (i,) l** | Miller-Indizes (*i* wird nur bei Kristallen mit hexagonalen Achsen angezeigt, wenn die Miller-Bravais-Indizes eingeschaltet sind) |
| **d** | Netzebenenabstand (nm) |
| **gX, gY, gZ** | Komponenten des reziproken Gittervektors *g* (1/nm) |
| **\|g\|** | Betrag von *g* (1/nm) |
| **Vg re / Vg im** | Fourier-Koeffizient des Kristallpotentials für elastische Streuung, $V_g$ (real / imaginär) |
| **V'g re / V'g im** | imaginäres (Absorptions-)Potential für thermisch diffuse Streuung (TDS), $V'_g$ (real / imaginär) |
| **Sg** | Anregungsfehler (oben; 1/nm) |
| **Pg, Qg** | Hilfsgrößen (oben) |
| **Φ re / Φ im** | Real- und Imaginärteil der komplexen Amplitude $\Phi$ an der Austrittsfläche bei dynamischer SAED. Bei PED ist der Realteil die Wurzel aus der über die Orientierungen gemittelten Intensität und der Imaginärteil null. Die Phaseninformation geht verloren. |
| **\|Φ\|^2** | gebeugte Intensität $\lvert\Phi\rvert^2$ dieses Reflexes |
| **Σ\|Φ\|^2** | Summe von $\lvert\Phi\rvert^2$ bis einschließlich der aktuellen Zeile. Bei vernachlässigbarer Absorption und nahezu parallelen Strahlen lässt sich mit der Endsumme die Intensitätserhaltung näherungsweise prüfen. |

### Potentialeinheiten und weitere Steuerelemente

- **Einheit des Potentials:** Schaltet das angezeigte Potential zwischen **Vg [eV]** (potentielle Energie des Elektrons, eV) und **Ug [nm⁻²]** um (die skalierte Größe $U_g = (2 m_0/h^2)\, V_g$, die in die Bloch-Wellen-Gleichungen eingeht). Die Spaltenüberschriften wechseln entsprechend zwischen *Vg / V'g* und *Ug / U'g*. Nur für Elektronen angezeigt.
- Über der Tabelle werden die Beschleunigungsspannung, die Wellenlänge ($\lambda = 1/k_\text{vac}$), das relativistische Massenverhältnis $m/m_0$, das Geschwindigkeitsverhältnis $v/c$, das Gittervolumen, die Probendicke (dynamische Berechnung; bei CBED die im CBED-Fenster gewählte Dicke) und der Konvergenz-Halbwinkel α (CBED) angezeigt. Bei nicht zutreffenden Einträgen steht „-“.
- **Anmerkung 1:** Die Längeneinheit ist **nm**, nicht Å. **Anmerkung 2:** Die Wellenzahleinheit ist **1/nm**, nicht 2π/nm.
- **Effektive Stelle** : Anzahl der in der Tabelle angezeigten signifikanten Stellen (1–16, Standard 4). **Spaltenbreite automatisch anpassen** : passt die Spaltenbreiten an den Inhalt an.
- **In Zwischenablage kopieren** / **Als CSV speichern** : exportiert die sichtbaren Spalten als Text, der in eine Tabellenkalkulation eingefügt werden kann, bzw. als CSV-Datei. Beide beginnen mit Zeilen `# key: value`, die die Berechnungsbedingungen angeben. Das Dezimaltrennzeichen in der CSV-Datei ist stets ein Punkt. Beim Kopieren stehen die Indizes in einer Zelle; CSV verwendet getrennte Spalten.

---

## Detektorgeometrie {#detector-geometry}

Ein Fenster für die Einstellung der Detektorgeometrie (Kameralänge, Kippung) und die Überlagerung eines experimentellen Bildes. Öffnen Sie es über **Details** im Bereich **Detektorgeometrie & Überlagerungsbild**. Die Definitionen des Koordinatensystems finden Sie unter [Detektor-Koordinatensystem](../appendix/a1-coordinate-system/2-diffraction.md).

![Detektorgeometrie](../../assets/cap-de-auto/FormDiffractionSimulatorGeometry.png)

### Detektorgeometrie-Einstellungen

![Detektorgeometrie-Einstellungen](../../assets/cap-de-auto/FormDiffractionSimulatorGeometry.panelDetectorGeometry.png)

Geben Sie **Kameralänge 2** (mm, 1–10000, Standard 1000) und die Detektorkippung **τ** (−200 bis 200°) um eine in der Detektorebene liegende Achse beim Azimut **φ** an. Für [Rück-Laue](5-x-ray-neutron-diffraction.md#back-laue-back-reflection-laue) wird nur **Kameralänge 2** verwendet.

Das Ablegen einer `.prm`-Datei lädt die darin gespeicherten Einträge (Quelle und Wellenlänge, Kameralänge 2, τ, φ, Fußpunktposition, Pixelgröße und Detektorgröße) und schaltet den Detektorbereich ein. Nicht in der Datei enthaltene Einträge bleiben unverändert.

### Detektorbereich und überlagertes Bild

![Detektorbereich und überlagertes Bild](../../assets/cap-de-auto/FormDiffractionSimulatorGeometry.panelDetectorAreaAndOverlappedImage.png)

Haken Sie **Detektorbereich & überlagertes Bild festlegen.** an, um die Detektorgröße in Pixeln (Standard 1024 × 1024), die **Pixelgröße** (mm, Standard 0,1) und die Position des Fußpunkts **Lotfuß: fx, fy** (px, Standard 512, 512) festzulegen. Gemeint ist der Fußpunkt des Lots von der Probe auf die Detektorebene; er fällt nur bei ungekipptem Detektor (τ = 0) mit der Position des Primärstrahls zusammen.

Laden Sie ein experimentelles Bild (**Laden** oder Ablegen) und passen Sie die Detektorgeometrie an, bis seine Reflexe mit der Simulation zusammenfallen. Die Überlagerung wird mit **Deckkraft**, **Gradient** (Positiv-/Negativfilm), **Maßstab 1** (log/linear), **Maßstab 2** (Gray / Cold-warm / Spectrum / Fire), **Max. Int.**/**Min. Int.**, **90° drehen** und **Leeren** gesteuert. Das Laden eines `.ipa`-Bildes setzt τ = 0 (die Datei enthält keine Kippung), legt den Fußpunkt in die Bildmitte und setzt Kameralänge 2 auf den Filmabstand. **Schemazeichnung** zeigt eine Skizze der Geometrie.

---

## Dynamische Kompression

![Dynamische Kompression](../../assets/cap-de-auto/FormDiffractionSimulatorDynamicCompression.png)

Ein Fenster zur Simulation der Beugung an einer stoßkomprimierten Probe (dynamische Kompression).

1. Legen Sie eine tabulatorgetrennte `.txt`-Datei mit drei Spalten (Tiefe in µm, Zeit in ns, Druck in MBar) ab. Der Schieberegler **Zeit** (ns) wählt das im Diagramm gezeigte Profil (horizontale Achse: Tiefe).
2. Ziehen Sie die beiden senkrechten Linien im Diagramm (**Vorne** / **Hinten**), um Vorder- und Rückseite der Kompression festzulegen.
3. Stellen Sie das Kompressionsmodell (**2018 model** oder **2019 model**), die Geschwindigkeit **Us** der Stoßwelle und **Ur** der Entlastungswelle (km/s), die **EOS** (K0, K'0), **Stoßwellenebene** / **Gleitebene**, die Rotationsverteilungen des komprimierten und des freigegebenen Bereichs und den Massenabsorptionskoeffizienten ein. Ist die Breite σ der Rotationsverteilung (oder **Winkelteilungen**) 0, wird für diese Drehachse nur ein Drehwinkel berechnet.
4. Stellen Sie bei Bedarf die Ω-Schrittweite und **Speichern** (`#.tif`) ein und drücken Sie dann **Simulieren**. Kristall und Orientierung werden anschließend wiederhergestellt.

---

## ALCHEMI-Simulator

Ein Unterfenster, das **platzaufgelöste Ionisations-Rocking-Kurven** berechnet. Öffnen Sie es über das Menü **Optionen**. Die Einstellungen und den Geltungsbereich finden Sie unter **[ALCHEMI-Simulation](4-alchemi-simulation.md)**.

---

## Verwandte Themen

- [Dynamische Berechnung (gemeinsamer Kern)](../appendix/a3-bloch-wave/calculation.md)
- [Detektor-Koordinatensystem](../appendix/a1-coordinate-system/2-diffraction.md)
