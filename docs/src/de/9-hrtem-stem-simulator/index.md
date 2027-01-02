---
title: HRTEM / STEM Simulator
---

# HRTEM / STEM Simulator

Der **HRTEM/STEM-Simulator** simuliert TEM-Gitterstreifenbilder (HRTEM), STEM-Bilder und projizierte Kristallpotentiale für den ausgewählten Kristall und seine Orientierung. Klicken Sie auf **Simulieren**, um die Berechnung zu starten.

![HRTEM/STEM-Simulator](../../assets/cap-de-auto/FormImageSimulator.png)

Das Fenster ist in zwei Hälften geteilt. Die **linke Seite** zeigt das Simulationsergebnis und steuert dessen Darstellung (Bildbereiche, Helligkeit, Farbe, Maßstabsbalken usw.); die **rechte Seite** enthält die Berechnungsbedingungen (**Optische Eigenschaften** und **Simulationseinstellungen**).

---

## Diese Seite und die Modusseiten

Diese Seite behandelt die Bedienvorgänge, die allen Modi gemeinsam sind, und die **Steuerelemente zur Anzeige und Anpassung des Ergebnisses auf der linken Seite**. Die Einstellungen auf der **rechten Seite** finden Sie auf der Seite des jeweiligen Modus.

| Modus | Inhalt | Seite |
|------|----------|------|
| **HRTEM** | Hochauflösende TEM-Gitterstreifenbilder | [HRTEM-Simulation](1-hrtem-simulation.md) |
| **STEM** | Bilder der Raster-Transmissionselektronenmikroskopie (BF / ABF / LAADF / HAADF) | [STEM-Simulation](2-stem-simulation.md) |
| **Potential** | Projiziertes Kristallpotential ($U_g$ / $U'_g$) | [Potential-Simulation](3-potential-simulation.md) |

---

## Tastatur- & Maus-Kurzbefehle

Die Ergebnisse werden als ein oder mehrere Bildbereiche angezeigt, die gemeinsam verschoben und gezoomt werden.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| <kbd>CTRL</kbd>+<kbd>C</kbd> (Bildraster fokussiert) | Das/die Bild(er) als Metafile in die Zwischenablage kopieren |
| Linke Maustaste ziehen / mittlere Maustaste ziehen | Bild verschieben (alle Bereiche bewegen sich gemeinsam) |
| Mausrad nach oben / unten | Hinein- (×2) / Herauszoomen (×1/2) an der Cursorposition |
| Mit rechter Maustaste ein Rechteck ziehen | In den ausgewählten Bereich hineinzoomen |
| Rechtsklick / Doppelklick mit der rechten Maustaste | Herauszoomen (×1/1,2 pro Klick). Ein Doppelklick zählt zweimal |
| <kbd>CTRL</kbd> + mit rechter Maustaste ein Rechteck ziehen | Einen rechteckigen Bereich auswählen |
| Linker Doppelklick auf einen Bereich | Diesen Bereich maximieren / das Raster wiederherstellen (Mehrbereich-Layouts) |
| Maus bewegen (ohne Taste) | Position (pm) und Pixelwert an der Cursorposition ablesen |

Diese Kombinationen finden Sie auch im Menü **Tastenkürzel-Hinweise**.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](../21-shortcuts.md)** für einen Überblick über jedes Fenster.

---

## Schnellwege nach Ziel

| Ziel | Ausgangspunkt | Referenz |
|------|------------|-----------|
| Ein HRTEM-Bild berechnen | **Bildmodus** auf **HRTEM** setzen, dann Beschleunigungsspannung und Defokus in **TEM-Bedingungen** einstellen | [HRTEM-Simulation](1-hrtem-simulation.md), [HRTEM-Bildentstehung](../appendix/a3-bloch-wave/hrtem.md) |
| Ein STEM-Bild berechnen | **Bildmodus** auf **STEM** setzen, dann Konvergenzwinkel und Detektor in **STEM-Optionen** einstellen | [STEM-Simulation](2-stem-simulation.md), [STEM-Berechnung](../appendix/a3-bloch-wave/stem.md) |
| Projiziertes Potential ansehen | **Bildmodus** auf **Potential** setzen | [Potential-Simulation](3-potential-simulation.md) |
| Eine Dicken-/Defokus-Serie erzeugen | Im HRTEM-Modus den **Einzel-/Serienmodus** und die Bildbedingungen konfigurieren | [HRTEM-Simulation](1-hrtem-simulation.md) |
| HAADF-STEM mit TDS verwenden | Atomare Temperaturfaktoren ungleich null setzen und den STEM-Detektor auf LAADF / HAADF stellen | [STEM-Berechnung](../appendix/a3-bloch-wave/stem.md) |

---

## Grundlegender Arbeitsablauf

1. Wählen Sie Kristall und Orientierung im Hauptfenster aus und öffnen Sie dann dieses Fenster.
2. Wählen Sie HRTEM, STEM oder Potential im **Bildmodus**.
3. Stellen Sie Beschleunigungsspannung, Defokus, Aberrationen, Blende, STEM-Konvergenzwinkel usw. in **Optische Eigenschaften** ein (siehe die Modusseiten).
4. Stellen Sie Dicke, Bildgröße, Auflösung, Bloch-Wellen-Anzahl, Teilkohärenzmodell usw. in **Simulationseinstellungen** ein (siehe die Modusseiten).
5. Klicken Sie auf **Simulieren** und passen Sie die Darstellung bei Bedarf links mit **Anpassen**, **Normierung** und **Anzeige** an.

---

## Auswahl des Bildmodus

![Bildmodus](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxImageMode.png){ align=left }

Der **Bildmodus** oben rechts wählt die Art der Berechnung. Die Bereiche auf der rechten Seite (**Optische Eigenschaften** und **Simulationseinstellungen**) passen sich dem gewählten Modus an.<div style="clear: both;"></div>

---

## Bildbereich (linke Seite)

Die linke Hälfte des Fensters zeigt das simulierte Bild. Die Statusleiste am oberen Rand meldet die Cursorposition (**X:**, **Y:**) und den Bildwert **Wert:** (Intensität) unter dem Cursor, neben einer Intensitätsskala **Niedrig → Hoch**, die die aktuelle Farbskala und den Helligkeitsbereich widerspiegelt.

Werden mehrere Bilder erzeugt (ein Serienbild oder Betrag/Phase eines Potentials), werden sie in einem Raster angeordnet.

---

## Anzeige und Anpassung der Ergebnisse (linker Bereich) {#display-settings}

Der Bereich unten links passt die Darstellung des Ergebnisses an. Die Einstellungen gelten für alle Modi und wirken ohne Neuberechnung.

### Anpassen

![Anpassen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxAdjust.png)

- **Min** / **Max** : unteres (schwarzes) und oberes (weißes) Ende des angezeigten Intensitätsbereichs. Mit den Schiebereglern wird der Kontrast eingestellt.
- **Farbe** : Farbskala des Bildes — **Gray scale** (Graustufen) oder **Cold-warm** (blau bis rot).
- **Gauß-Unschärfe (FWHM)** : wenn aktiviert, wird eine Gaußsche Unschärfe mit der rechts angegebenen Halbwertsbreite (pm) angewendet, die eine endliche Auflösung (Punktspreizfunktion) nachbildet. Auch neu berechnete Bilder werden verwischt. Die Halbwertsbreite wird mit der **Auflösung** (pm/px), mit der das jeweilige Bild berechnet wurde, in Pixel umgerechnet.

### Normierung

![Normierung](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxNormalization.png)

- **Für jedes Bild** : wenn aktiviert, wird jedes Bild einzeln normiert (wenn deaktiviert, teilt sich die gesamte Serie eine gemeinsame Skala).
- **Min** / **Max** : legt das untere / obere Ende der Normierung auf den rechts angegebenen Wert fest, statt auf das Minimum / Maximum des Bildes.
- **EDX gemeinsam** : nur sichtbar, solange eine [EDX-Karte](2-stem-simulation.md#stem-edx) angezeigt wird und der Lauf mehr als einen Kanal erzeugt hat. Legt die Kanäle derselben Größe (Innerschalen-Vakanzen oder Röntgenphotonen) auf einen gemeinsamen Anzeigebereich. Das untere Ende des Anzeigebereichs von EDX-Karten ist immer 0, und das obere Ende folgt **Für jedes Bild** / **EDX gemeinsam** (**Min** / **Max** gelten nicht).
- Diese Gruppe ist im Potential-Modus ausgeblendet.

### STEM-Bild

![STEM-Bild](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Nur im STEM-Modus sichtbar. Wählt, welche Streukomponente des berechneten STEM-Bildes angezeigt wird (**Elast.**, **TDS** oder **Elast. &TDS** sowie **EDX**, wenn im selben Lauf auch [STEM-EDX-Elementverteilungen](2-stem-simulation.md#stem-edx) berechnet wurden). Einzelheiten siehe [STEM-Simulation](2-stem-simulation.md#stem-display-target).

### Anzeige

![Anzeige](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxDisplay.png)

Legt fest, welche Elemente über das Bild gelegt werden.

- **Zelle** : blendet den Umriss der projizierten Elementarzelle in der Bildmitte ein. Die Kanten parallel zu **a**, **b** und **c** werden rot, grün und blau gezeichnet.
- **Text** : blendet die Beschriftung jedes Bildfelds ein — Dicke `t=` und Defokus `f=` (nm) bei HRTEM / STEM bzw. den Namen des Bildfelds (z. B. *Ug magnitude*) im Potential-Modus. **Größe** (Schriftgröße) und **Farbe** lassen sich festlegen.
- **Maßstab** : blendet einen Maßstabsbalken ein. **Länge** (nm) und **Farbe** lassen sich festlegen.

---

## Ausführen der Simulation

![Simulationsaktionen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelSimulationActions.png)

- **Simulieren** : führt die Berechnung mit dem aktuellen Kristall, den Mikroskopbedingungen, der Dicke, dem Defokus und den Anzeigeeinstellungen aus.
- **Stopp** : bricht die laufende Berechnung ab (nur während der Berechnung sichtbar).
- **Echtzeit-Simulation** : wenn aktiviert, wird beim Drehen des Kristalls sofort neu berechnet (im STEM-Modus ausgeblendet).
- **Voreinstellungen** : blendet das Fenster [Voreinstellungsliste](#preset-list) ein oder aus.

### Voreinstellungsliste {#preset-list}

Dieses Fenster bewahrt benannte Momentaufnahmen der Simulatoreinstellungen auf. Die Liste wird mit den Einstellungen von ReciPro gespeichert und bleibt über einen Neustart hinweg erhalten. Eine Momentaufnahme speichert:

- Bildmodus, Beschleunigungsspannung, Cs, Cc, ΔV, Defokus, β, Objektivblende (Größe und Versatz), HRTEM-Teilkohärenzmodell, Dicke, Bildgröße, Auflösung und Anzahl der Bloch-Wellen
- den Einzel-/Serienmodus, die von einer Serie variierten Größen (Dicke / Defokus), deren Werte **Start / Schritt / Anz** und die Wertelisten
- für Potentialbilder die Anzeigeoptionen (**Ug** / **U′g**, Betrag und Phase oder Real- und Imaginärteil sowie welche davon angezeigt werden)
- für STEM Konvergenzwinkel, Detektorwinkel, Quellgröße, Schichtdicke, Winkelauflösung (**Auto** oder ein Wert), Berechnungsmethode, **EDX-Karten berechnen** und **Linienserien (Kα, Lα…)**

Beim Laden von Voreinstellungen oder `.rpis`-Dateien aus v.4.957 oder älter wird die STEM-Winkelauflösung auf **Auto** gesetzt; Dateien aus v.4.956 oder älter lassen außerdem die aktuelle STEM-Methode unverändert. Prüfen Sie diese beiden Einstellungen vor einem Vergleich. Dateien aus v.4.957 oder älter lassen auch die Anzeigeoptionen des Potentials unverändert. Voreinstellungen ohne die Einzel-/Serien-Einstellungen lassen die aktuellen unverändert. Für andere fehlende Einträge gelten die Anfangswerte des Fensters.

- Ein Klick auf einen Eintrag wendet ihn sofort an.
- **OK** schließt das Fenster und behält die aktuellen Einstellungen; **Abbrechen** (oder <kbd>Esc</kbd>) schließt es und stellt die Einstellungen wieder her, die beim Öffnen des Fensters galten.
- **Voreinstellungsliste verwalten** : wenn aktiviert, wählt ein Klick einen Eintrag nur aus (er wird nicht angewendet), und das Feld **Name** mit **Hinzufügen** / **Ersetzen** / **Umbenennen** / **Löschen** erscheint. **Hinzufügen** hängt die aktuellen Einstellungen unter dem angegebenen Namen an, **Ersetzen** überschreibt den ausgewählten Eintrag mit den aktuellen Einstellungen und dem Namen im Feld **Name**, und **Umbenennen** ändert nur seinen Namen.

Die Mikroskop-Voreinstellungen (ARM300F, 2100F, …) befinden sich im Rechtsklickmenü von **TEM-Bedingungen** (siehe [HRTEM-Simulation](1-hrtem-simulation.md#tem-conditions)).

---

## Menü Datei

![Menü Datei](../../assets/cap-de-auto/FormImageSimulator.menuStrip1.fileToolStripMenuItem.png)

- **Bild speichern** : wählen Sie **Als Bild (PNG-Format)...**, **Als Bild (TIFF-Format)...** oder **Als Metadatei (EMF/SVG/PDF)...**. **Einzeln speichern im Serienbildmodus** (standardmäßig an) schreibt jedes Bildfeld in eine eigene Datei statt in ein gekacheltes Gesamtbild.
    - PNG und die Metadatei (EMF, SVG oder PDF, gewählt über den Dateityp im Speichern-Dialog) speichern das Angezeigte (Anzeigebereich und Farbskala).
    - TIFF schreibt stets eine Gleitkommadatei pro Bildfeld. Die Pixelwerte enthalten **Normierung** (nur HRTEM und STEM) und **Gauß-Unschärfe (FWHM)** (außer bei Phasenbildern), nicht aber den Anzeigebereich von **Anpassen**; mit den Standardwerten (**Min** 0, **Max** 1, **Für jedes Bild**) werden alle Bilder außer EDX-Karten auf 0–1 skaliert. Deaktivieren Sie **Min**, **Max** und **Gauß-Unschärfe (FWHM)**, um die ursprünglichen Rechenwerte zu exportieren.
    - Das TIFF-Tag *ImageDescription* gibt an, was die Pixelwerte bedeuten (Größe, ob für die Anzeige skaliert, Unschärfe), sowie Dicke, Defokus und Pixelgröße. Es enthält außerdem die Bedingungen der Berechnung und die ReciPro-Version. In PNG-Dateien steht derselbe Text in *Description*. Die Makrofunktionen `STEM.RunInfo()` und `HRTEM.RunInfo()` geben diese Bedingungen als Text zurück.
- **Bild kopieren** : kopiert in die Zwischenablage **als Bild** oder **als Metadatei (EMF)**.
- **Symbole überdrucken** (standardmäßig an) : Fügt Zellrahmen, Beschriftungen und Maßstab in PNG-, EMF-, SVG- und PDF-Dateien sowie in Bilder für die Zwischenablage ein. TIFF enthält die Zahlenwerte ohne Einblendungen.
- **TEM-Parameter laden...** / **TEM-Parameter speichern...** : lesen oder schreiben dieselben Einträge wie eine [Voreinstellung](#preset-list) als XML-Datei (`*.rpis`), sodass Bedingungen aufbewahrt oder zwischen Rechnern ausgetauscht werden können. Unbekannte Einträge werden ignoriert. Das Laden berechnet das Bild nicht neu.

## Menü Hilfe

![Menü Hilfe](../../assets/cap-de-auto/FormImageSimulator.menuStrip1.helpToolStripMenuItem.png)

- **Grundkonzept der HRTEM-Simulation** : öffnet die Erläuterung der HRTEM-Bildentstehung ([Anhang A3.2](../appendix/a3-bloch-wave/hrtem.md)).

Die HRTEM-Bildsynthese verwendet automatisch die native Bibliothek (C++/Eigen), sofern sie verfügbar ist. Um sie nicht zu verwenden, aktivieren Sie im [Hauptfenster](../0-main-window.md) **Optionen ▸ Crystallography.Native-Bibliothek deaktivieren (Neustart erforderlich)**.

---

## Siehe auch

- [HRTEM-Simulation](1-hrtem-simulation.md)
- [STEM-Simulation](2-stem-simulation.md)
- [Potential-Simulation](3-potential-simulation.md)
- [Dynamische Beugung (Bloch-Welle)](../appendix/a3-bloch-wave/index.md)
- [Beugungssimulator](../7-diffraction-simulator/index.md)
- [Elektronenbahnen](../8-electron-trajectory.md)
