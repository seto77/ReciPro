# Spot ID v2

**Spot ID v2** erkennt, fittet und indiziert Beugungsreflexe auf einem experimentellen Beugungsbild. Um Zonenachsen aus als Zahlen eingegebenen Reflexabständen und Winkeln zu suchen, verwenden Sie [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-de-auto/FormSpotIDV2.png)

---

## Tastatur- & Maus-Kurzbefehle

Verschieben und Zoomen folgen der standardmäßigen [Bildansicht-Navigation](21-shortcuts.md#image) von ReciPro. Die folgenden Operationen kommen hinzu; sie sind auch im Menü **Tastenkürzel-Hinweise** des Fensters aufgeführt.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linker Doppelklick auf das Bild | Einen Reflex an diesem Punkt hinzufügen (Peak-gefittet) |
| <kbd>CTRL</kbd> + linker Doppelklick | Einen Reflex hinzufügen und als direkten (000) Strahl markieren |
| Linksklick auf einen Reflex | Den nächstgelegenen Reflex auswählen |
| <kbd>CTRL</kbd> + Rechtsklick auf einen Reflex | Den nächstgelegenen Reflex löschen |
| <kbd>CTRL</kbd> + Pfeiltasten | Den ausgewählten Reflex um ein Bildschirmpixel verschieben |
| <kbd>SHIFT</kbd> gedrückt halten und nacheinander drei Reflexe links anklicken | Den Winkel im Bild messen: Ende → Scheitel → Ende (z. B. ∠6–0–8 = 89.73°). Der Wert erscheint im Bild und in der Statusleiste. Mit <kbd>SHIFT</kbd> + Linksklick abseits aller Reflexe oder mit <kbd>ESC</kbd> löschen Sie ihn |
| Doppelklick auf die Nummer eines Reflexes in der Tabelle | Auf diesen Reflex zoomen (×2) |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Menü „Datei“

Öffnet ein Beugungsbild (auch per Drag & Drop). TIFF-Dateien dürfen unkomprimiert oder mit LZW, Deflate (ZIP) oder PackBits komprimiert sein. Bei einer in nm⁻¹ kalibrierten Gatan-DM3/DM4-Datei wird die Strahlung auf Elektronen gesetzt, und Beschleunigungsspannung sowie Pixelgröße (nm⁻¹) werden aus der Datei gelesen.

**Speichern** schreibt das angezeigte Bild als PNG oder Enhanced Metafile (EMF) in eine Datei; **Kopieren** legt es als Bitmap oder Enhanced Metafile in der Zwischenablage ab.

**Speichern ▸ Kandidatenliste (CSV)...** exportiert die durch die Indizierung gefundenen Orientierungskandidaten, **Kopieren ▸ Kandidatenliste (TSV)** legt dieselbe Tabelle in die Zwischenablage: eine Zeile je Kandidat × Korn mit Rang, Kornindex, Kristallname, ZXZ-Eulerwinkeln (°), den neun Elementen der Rotationsmatrix, dem mittleren quadratischen Residuum (nm⁻²), der Zahl der zugeordneten Reflexe und den Zuordnungen Reflex → (hkl). Die CSV-Datei verwendet stets den Punkt als Dezimaltrennzeichen.

---

## Optik

![Optik](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Strahlungsquelle

Wählen Sie den Strahlungstyp (Röntgen / Elektron / Neutron) und stellen Sie die Energie oder Wellenlänge ein.

### Kameralänge / Pixelgröße

Die Kameralänge (mm) und die Detektor-Pixelgröße (mm oder nm⁻¹). Bei der Einheit nm⁻¹ wird die Kameralänge nicht verwendet, und ihr Feld ist gesperrt. Eine Änderung der Wellenlänge, der Kameralänge oder der Pixelgröße behält die Reflexpositionen (Pixel) bei und berechnet ihre *d*-Werte neu.

Die Fensterposition und die Kalibrierung (Strahlungsquelle, Energie, Kameralänge sowie Einheit und Wert der Pixelgröße) bleiben für den nächsten Start erhalten; das Öffnen einer Bilddatei, die eine Kalibrierung enthält, überschreibt sie.

**Debye-Ringe anzeigen** (standardmäßig aus) zeichnet die Debye-Ringe der im Hauptfenster ausgewählten Kristalle (mehrere Kristalle in verschiedenen Farben), zentriert auf den Primärstrahlreflex und mit der aktuellen Kalibrierung; Ringe von Reflexen, die nach den Auslöschungsregeln verboten sind, werden nicht gezeichnet. **Hilfskreise anzeigen** (standardmäßig an) zeichnet Hilfskreise in das Muster.

---

## Reflexinformation

![Reflexinformation](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Reflexe finden & anpassen** sucht an negativen lokalen Minima des mit dem Laplace-Operator gefilterten Bildes nach möglichen Reflexen und passt anschließend jeden Peak einzeln an.
- **Anzahl**: Die maximale Anzahl der zu erkennenden Reflexe.
- **Nächster Nachbar  >**: Reflexe mit einem kleineren Abstand als diesem (px) werden als doppelt verworfen.
- **Anpassungsradius**: Der Radius (px) des kreisförmigen Bereichs, der zum Fitten des Peaks jedes Reflexes verwendet wird. Pixel innerhalb dieses Kreises werden mit einer Pseudo-Voigt-Funktion gefittet.
- **Auf alle anwenden**: Setzt den Fit-Radius jedes Reflexes auf den aktuellen Wert von **Anpassungsradius**.
- **Löschen / Alle leeren**: Den ausgewählten Reflex oder alle erkannten Reflexe entfernen.
- **Speichern** / **Kopieren**: Die Reflextabelle in eine CSV-Datei speichern (stets mit einem Punkt als Dezimaltrennzeichen) bzw. als tabulatorgetrennten Text in die Zwischenablage kopieren. Um eine CSV-Datei wieder einzulesen, laden Sie zuerst ein Bild und verwenden dann **Datei ▸ Laden**; die Reflexe werden zu den bereits aufgelisteten hinzugefügt. Die erste Zeile der CSV beginnt mit `Direct_v2` (`Direct_v2_mixed`, wenn die Tabelle Reflexe aus einer älteren Datei enthält). Ältere CSV-Dateien von vor v.4.955 (erste Zeile `Direct,`) lassen sich weiterhin laden, ihre A und η behalten aber die alte Definition; passen Sie die Reflexe neu an, um Intensitäten zu vergleichen.
- **Alle anpassen**: Positionen und Intensitäten aller erkannten Reflexe neu fitten.
- **Symbole** / **Nummern**: Markierungssymbole / Nummern auf den beobachteten Reflexen anzeigen (beide standardmäßig an).
- **Globale Anp.** passt den Untergrund des gesamten Bildes an, zieht ihn ab und berechnet die integrierten Reflexintensitäten neu. Der direkte Strahl (000) muss zugewiesen sein. Positionen und Formen der Reflexe bleiben erhalten (experimentell).
- **Donut**: Zieht den Mittelwert eines Rings um jeden Reflex als lokalen Untergrund ab und berechnet die integrierten Intensitäten neu (experimentell); das Feld daneben legt die Breite (px) des Rings fest.
- **Reflex-Details**: Öffnet ein Fenster mit Details zum aktuell ausgewählten Reflex.
- **Funktions-Details** (beim Öffnen des Fensters aus): Zeigt eine Abbildung der zweidimensionalen Pseudo-Voigt-Funktion und ihrer in der Reflextabelle verwendeten Parameter (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). A ist das Integral der Pseudo-Voigt-Funktion nach Untergrundabzug über die gesamte Ebene; **Globale Anp.** und **Donut** ersetzen es durch die Summe der untergrundkorrigierten Pixelintensitäten im Kreisbereich. η ist der Anteil der Lorentz-Komponente an der integrierten Intensität (0–1).

![Details of the spot](../assets/cap-de-auto/FormSpotIDv2Details.png)

---

## Indizierung

![Index](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Reflexe identifizieren**: Findet den am besten passenden Kristall und die Zonenachse. Während der Suche tritt eine Schaltfläche **Stopp** an ihre Stelle. Erforderlich sind ein geladenes Bild, mindestens zwei Reflexe und mindestens ein in der Kristallliste des Hauptfensters ausgewählter Kristall (solange Spot ID v2 geöffnet ist, ist Mehrfachauswahl möglich). Der im Hauptfenster gewählte Kristall wird mit den dort gerade bearbeiteten Werten verwendet.
- **Zulässiger Fehler**: Relative Toleranz des Netzebenenabstands in % (0,1–10, Standard 2). Bei einer Eingabe von *p* % beträgt die Winkeltoleranz zwischen Reflexen ½ arcsin(*p*/100) rad (beim Standardwert von 2 % etwa 0,573°).
- **Verbotene Reflexe ignorieren** (standardmäßig aus; nur Elektronenbeugung): Wenn aktiviert, werden alle durch Gitterzentrierung, Schraubenachsen und Gleitspiegelebenen verbotenen Reflexe von den Kandidaten ausgeschlossen. Wenn deaktiviert, werden nur die Auslöschungen aufgrund der Gitterzentrierung (I, F, A, B, C, R) ausgeschlossen, sodass durch Schrauben-/Gleitspiegelsymmetrie verbotene Reflexe, die durch Mehrfachbeugung erscheinen können, Kandidaten bleiben. Für Röntgenstrahlen und Neutronen werden stets alle ausgelöschten Reflexe ausgeschlossen, und das Kontrollkästchen lässt sich nicht ändern.
- **Einzelkorn / Mehrere Körner**: Suche nach einer einzelnen Orientierung (Einkristall) oder nach mehreren Orientierungen (ein polykristalliner / Mehrkorn-Bereich). Für mehrere Körner legt **Max. Anzahl Körner** die Obergrenze für die Anzahl der zu suchenden Körner fest.
- **Zonenachse anzeigen** / **Symbol anzeigen** / **Beschriftung anzeigen**: Die Zonenachse sowie die Symbole / Indexbeschriftungen der berechneten Reflexe einblenden.
- **Dicke & Richtung verfeinern (nur für SAED)**: Verfeinert die Probendicke (nm) und die Strahlrichtung für das ausgewählte Korn durch Abgleich der gemessenen Reflexintensitäten mit dynamischen Berechnungen nach der Bloch-Wellen-Methode. Als Quelle ist **Elektron** erforderlich, und das ausgewählte Korn muss zum Kristall im Hauptfenster gehören. Die Verfeinerung lässt sich nicht abbrechen, und das Fenster bleibt bis zum Abschluss gesperrt.
    - **Gebeugte Wellen** (1–2048, Standard 400): die gewünschte Strahlzahl.
    - **Suchwinkelbereich** (mrad, 1–10, Standard 2): der nominelle Winkelradius der Suche um die aktuelle Orientierung. Die Schrittweite ist 1/15 dieses Werts.
    - Geprüft werden Dicken von 50–549 nm in Schritten von 1 nm. Gewählt wird das Wertepaar, das Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a: optimaler Skalierungsfaktor) über die Reflexe minimiert, die sich genau einem berechneten Reflex zuordnen lassen.
    - Das Korn wird in die beste Strahlrichtung gekippt; die Drehung in der Bildebene bleibt erhalten. Ist bei Abschluss noch derselbe Kristall ausgewählt, wird seine Orientierung im Hauptfenster aktualisiert und die Dicke an den Beugungssimulator übergeben. Änderungen der Kristallstruktur oder der Optionen für Streufaktoren und Absorption während der Berechnung machen das Ergebnis ungültig.
    - Die Statusleiste zeigt Dicke, Kippwinkel in mrad, Residuum und bei Übernahme ins Hauptfenster auch die Zonenachse an. Sie weist auch darauf hin, wenn der beste Kippwinkel den eingestellten Winkel erreicht oder überschreitet, weil das Optimum dann außerhalb liegen könnte: Führen Sie die Verfeinerung erneut aus (um die verfeinerte Orientierung zentriert) oder vergrößern Sie den Bereich.
- **Results**: Die besten Übereinstimmungen werden mit Kristallname, Zonenachse [uvw] und den einzelnen Reflexindizes (hkl) angezeigt. Die Auswahl einer Zeile eines einzelnen Korns stellt auch dessen Kristall und Orientierung im Hauptfenster ein. Solange das Hauptfenster Änderungen enthält, die nicht in der Liste registriert sind, wird der Kristall nicht gewechselt, und die Orientierung wird nur gesetzt, wenn der Kristall dort mit dem identifizierten übereinstimmt. Gehören alle Reflexe zu einer Zone, passt die um 180° um die Zonenachse gedrehte Orientierung (Indizes mit umgekehrtem Vorzeichen) ebenso gut; beide werden aufgeführt, sofern sie nicht symmetrieäquivalent sind.

---

## Siehe auch

- [Spot ID v1](10-spot-id.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Hauptfenster](0-main-window.md)
- [Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)
