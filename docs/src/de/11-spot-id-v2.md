# Spot ID v2

**Spot ID v2** erkennt, fittet und indiziert Beugungsreflexe auf einem experimentellen Beugungsbild. [Spot ID v1](10-spot-id.md) (das frühere TEM ID) nimmt die Reflexgeometrie dagegen als numerische Eingabe entgegen.

![Spot ID v2](../assets/cap-de-auto/FormSpotIDV2.png)

---

## Tastatur- & Maus-Kurzbefehle

Die Reflexliste erstellen Sie direkt auf dem geladenen Bild. Der Bildbereich nutzt die standardmäßige [Bildansicht-Navigation](21-shortcuts.md) von ReciPro zum Verschieben/Zoomen; für die Reflexbearbeitung kommen die folgenden Kombinationen hinzu.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linker Doppelklick auf das Bild | Einen Reflex an diesem Punkt hinzufügen (Peak-gefittet) |
| <kbd>CTRL</kbd> + linker Doppelklick | Einen Reflex hinzufügen und als direkten (000) Strahl markieren |
| Linksklick auf einen Reflex | Den nächstgelegenen Reflex auswählen |
| <kbd>CTRL</kbd> + Rechtsklick auf einen Reflex | Den nächstgelegenen Reflex löschen |
| <kbd>CTRL</kbd> + Pfeiltasten | Den ausgewählten Reflex um ein Bildschirmpixel verschieben |
| <kbd>SHIFT</kbd> gedrückt halten und nacheinander drei Reflexe links anklicken | Den Winkel im Bild messen: Ende → Scheitel → Ende (z. B. ∠6–0–8). Linien, ein Bogen und der Wert werden ins Bild gezeichnet, und der Wert (∠6–0–8 = 89.73°) erscheint in der Statusleiste. Mit <kbd>SHIFT</kbd> + Linksklick auf einen weiteren Reflex beginnt eine neue Messung. Mit <kbd>SHIFT</kbd> + Linksklick abseits aller Reflexe oder mit <kbd>ESC</kbd> löschen Sie die Messung |
| Linksziehen / Mittelziehen (leerer Bereich) | Das Bild verschieben |
| Mausrad | Am Cursor hinein-/herauszoomen |
| Rechtsziehen eines Rahmens | In den ausgewählten Bereich hineinzoomen |
| Rechtsklick / Doppelklick mit der rechten Maustaste | Herauszoomen (×1/1,2 pro Klick). Ein Doppelklick zählt zweimal |
| Doppelklick auf den Zeilenkopf eines Reflexes (Tabelle) | Auf diesen Reflex zoomen (×2) |

Diese Kombinationen finden Sie auch im Menü **Tastenkürzel-Hinweise**.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Menü „Datei“

Öffnen Sie ein Beugungsbild. **Speichern** schreibt das angezeigte Bild als PNG oder Enhanced Metafile (EMF) in eine Datei. **Kopieren** legt es als Bitmap oder Enhanced Metafile in der Zwischenablage ab. Sie können Bilder auch per Drag & Drop laden. TIFF-Dateien dürfen unkomprimiert oder mit LZW, Deflate (ZIP) oder PackBits komprimiert sein. Bei einer in nm⁻¹ kalibrierten Gatan-DM3/DM4-Datei wird die Strahlung auf Elektronen gesetzt, und Beschleunigungsspannung sowie Pixelgröße (nm⁻¹) werden aus der Datei gelesen (die Kameralänge wird in diesem Fall nicht benötigt).

**Speichern ▸ Candidate list (CSV)...** exportiert die durch die Indizierung gefundenen Orientierungskandidaten, **Kopieren ▸ Candidate list (TSV)** legt dieselbe Tabelle in die Zwischenablage: eine Zeile je Kandidat × Korn mit Rang, Kornindex, Kristallname, ZXZ-Eulerwinkeln (°), den neun Elementen der Rotationsmatrix, dem mittleren quadratischen Residuum (nm⁻²), der Zahl der zugeordneten Reflexe und den Zuordnungen Reflex → (hkl). Die CSV-Datei verwendet stets den Punkt als Dezimaltrennzeichen; die TSV-Fassung lässt sich direkt in eine Tabellenkalkulation einfügen.

---

## Optik

![Optik](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Strahlungsquelle

Wählen Sie den Strahlungstyp (Röntgen / Elektron / Neutron) und stellen Sie die Energie oder Wellenlänge ein.

### Kameralänge / Pixelgröße

Die Kameralänge (mm) und die Detektor-Pixelgröße (mm oder nm⁻¹). Wird eine in nm⁻¹ kalibrierte Gatan-DM-Datei geladen, wird die Pixelgröße (nm⁻¹) aus dem Dateikopf gelesen, und die Kameralänge wird nicht verwendet (das Feld für die Kameralänge ist gesperrt, solange die Einheit nm⁻¹ ist). Eine Änderung der Wellenlänge, der Kameralänge oder der Einheit der Pixelgröße behält die Reflexpositionen (Pixel) bei und berechnet ihre *d*-Werte mit der neuen Kalibrierung neu.

Die Fensterposition und die Kalibrierung (Strahlungsquelle, Energie, Kameralänge sowie Einheit und Wert der Pixelgröße) bleiben für den nächsten Start erhalten; das Öffnen einer Bilddatei, die eine Kalibrierung enthält, überschreibt sie. <!-- 261105Cl 監査: NumericBoxPixelSize_ValueChanged (8860d40)、FormMain.cs の保存・復元 (dc42de3) -->

**Debye-Ringe anzeigen** (standardmäßig aus) zeichnet die Debye-Ringe aller im Hauptfenster ausgewählten Kristalle — bei mehreren ausgewählten Kristallen jeden in seiner eigenen Farbe —, zentriert auf den Primärstrahlreflex und mit der aktuellen Kalibrierung (Wellenlänge, Kameralänge, Pixelgröße); Ringe von Reflexen, die nach den Auslöschungsregeln verboten sind, werden nicht gezeichnet. **Hilfskreise anzeigen** (standardmäßig an) zeichnet Hilfskreise in das Muster. <!-- 261106Cl 作者の決定 I10 -->

---

## Reflexinformation

![Reflexinformation](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Reflexe finden & anpassen** sucht an negativen lokalen Minima des mit dem Laplace-Operator gefilterten Bildes nach möglichen Reflexen und passt anschließend jeden Peak einzeln an.
- **Anzahl**: Die maximale Anzahl der zu erkennenden Reflexe.
- **Nächster Nachbar  >** legt den Grenzabstand in Pixeln fest. Bei der Erkennung werden Kandidaten mit einem Abstand kleiner oder gleich diesem Wert verworfen. Nach der Anpassung werden doppelt erfasste Reflexe entfernt, wenn ihr Abstand kleiner als der Grenzwert ist.
- **Anpassungsradius**: Der Radius (px) des kreisförmigen Bereichs, der zum Fitten des Peaks jedes Reflexes verwendet wird. Pixel innerhalb dieses Kreises werden mit einer Pseudo-Voigt-Funktion gefittet.
- **Auf alle anwenden**: Setzt den Fit-Radius jedes Reflexes auf den aktuellen Wert von **Anpassungsradius**.
- **Löschen / Alle leeren**: Den ausgewählten Reflex oder alle erkannten Reflexe entfernen.
- **Speichern** / **Kopieren**: Die Reflextabelle in eine CSV-Datei speichern bzw. als tabulatorgetrennten Text in die Zwischenablage kopieren. Beides funktioniert auch mit einem einzigen Reflex. Die CSV-Datei verwendet stets einen Punkt als Dezimaltrennzeichen und kann mit **Datei ▸ Laden** wieder eingelesen werden (zuvor muss ein Bild geladen sein; die Reflexe werden zu den bereits aufgelisteten hinzugefügt). Ab v.4.955 beginnt die erste Zeile der CSV mit `Direct_v2` (`Direct_v2_mixed`, wenn die Tabelle Reflexe aus einer älteren Datei enthält); ältere ReciPro-Versionen können diese Dateien nicht lesen. CSV-Dateien älterer Versionen (erste Zeile `Direct,`) lassen sich weiterhin laden, ihre A und η behalten aber die alte Definition (sie werden nicht umgerechnet; passen Sie die Reflexe neu an, um Intensitäten zu vergleichen). <!-- 261126Cl 作者の決定 11-26 (CSV の識別子) --> <!-- 261105Cl 監査: GetSpotListText / readCSV (7f65908) -->
- **Alle anpassen**: Positionen und Intensitäten aller erkannten Reflexe neu fitten.
- **Symbole** / **Nummern**: Markierungssymbole / Nummern auf den beobachteten Reflexen anzeigen (beide standardmäßig an).
- **Globale Anp.** passt mit dem direkten Strahl (000) als Bezug ein Untergrundmodell an das gesamte Bild an und berechnet nach Abzug des Untergrunds die integrierten Reflexintensitäten neu. Der direkte Strahl muss zugewiesen sein. Positionen und Formen der Reflexe bleiben erhalten (experimentell).
- **Donut**: Wendet einen donutförmigen Untergrundabzug an (experimentell); das Feld daneben legt die Breite (px) des Rings um jeden Reflex fest, dessen Mittelwert als lokaler Untergrund abgezogen wird.
- **Reflex-Details**: Wenn aktiviert, öffnet sich ein Fenster mit detaillierten Informationen zum aktuell ausgewählten Reflex.
- **Funktions-Details** (beim Öffnen des Fensters aus): Zeigt eine Abbildung der zweidimensionalen Pseudo-Voigt-Funktion und ihrer in der Reflextabelle verwendeten Parameter (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). Bei einem angepassten Peak ist A das Integral der Pseudo-Voigt-Funktion nach Untergrundabzug über die gesamte Ebene. **Globale Anp.** und **Donut** ersetzen A durch die Summe der untergrundkorrigierten Pixelintensitäten in einem Kreis. Für die angepasste Funktion ist A die gesamte integrierte Intensität und η der Flächenanteil der Lorentz-Komponente (0–1). Diese Normierung gilt ab v.4.955 (frühere Versionen verwendeten für A und η eine andere Skala). <!-- 261126Cl 作者の決定 11-26 (2D 擬 Voigt の正規化) -->

![Details of the spot](../assets/cap-de-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-de-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Reflexe identifizieren**: Führt den Indizierungsalgorithmus aus, um den am besten passenden Kristall und die Zonenachse zu finden. Während der Suche tritt eine Schaltfläche **Stopp** an ihre Stelle, mit der die Suche abgebrochen wird. Erforderlich sind ein geladenes Bild, mindestens zwei Reflexe und mindestens ein in der Kristallliste des Hauptfensters ausgewählter Kristall; andernfalls meldet eine Nachricht, was fehlt. Solange Spot ID v2 geöffnet ist, erlaubt die Kristallliste des Hauptfensters Mehrfachauswahl. Der im Hauptfenster gewählte Kristall wird mit den dort gerade bearbeiteten Werten verwendet (wie im Beugungssimulator). <!-- 261105Cl 監査: buttonIdentifySpots_Click (494ef52)、FormMain.cs の複数選択 (4020433) -->
- **Zulässiger Fehler**: Relative Toleranz des Netzebenenabstands in % (0,1–10, Standard 2). Bei einer Eingabe von *p* % beträgt die Winkeltoleranz zwischen Reflexen ½ arcsin(*p*/100) rad (beim Standardwert von 2 % etwa 0,573°).
- **Verbotene Reflexe ignorieren** (standardmäßig aus; nur Elektronenbeugung): Wenn aktiviert, werden alle systematisch ausgelöschten Reflexe, einschließlich der durch Schraubenachsen und Gleitspiegelebenen verbotenen, von den Kandidatenreflexen ausgeschlossen. Wenn deaktiviert, werden nur die Auslöschungen aufgrund der Gitterzentrierung (I, F, A, B, C, R) ausgeschlossen, sodass durch Schrauben-/Gleitspiegelsymmetrie verbotene Reflexe, die durch Mehrfachbeugung erscheinen können, Kandidaten bleiben. Für Röntgenstrahlen und Neutronen werden stets alle ausgelöschten Reflexe ausgeschlossen (kinematische Behandlung); das Kontrollkästchen wird dann aktiviert und ausgegraut angezeigt und kehrt in seinen vorherigen Zustand zurück, wenn die Quelle wieder auf Elektronen gestellt wird. <!-- 261106Cl 作者の決定 I4 -->
- **Einzelkorn / Mehrere Körner**: Suche nach einer einzelnen Orientierung (Einkristall) oder nach mehreren Orientierungen (ein polykristalliner / Mehrkorn-Bereich). Für mehrere Körner legt **Max. Anzahl Körner** die Obergrenze für die Anzahl der zu suchenden Körner fest.
- **Zonenachse anzeigen** / **Symbol anzeigen** / **Beschriftung anzeigen**: Die Zonenachse sowie die Symbole / Indexbeschriftungen der berechneten Reflexe einblenden.
- **Dicke & Richtung verfeinern (nur für SAED)** ist nur mit **Elektron** als Quelle möglich. Andernfalls erscheint ein Hinweis in der Statusleiste und die Berechnung entfällt. <!-- 261105Cl 監査: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted (ed018ca) --> ReciPro verfeinert die Probendicke (nm) und die Strahlrichtung für das ausgewählte Korn durch Abgleich der gemessenen Reflexintensitäten mit dynamischen Berechnungen nach der Bloch-Wellen-Methode. **Gebeugte Wellen** (1–2048, Standard 400) gibt die gewünschte Strahlzahl an, **Suchwinkelbereich** (1–10 mrad, Standard 2) den nominellen Winkelradius der Suche. Die Verfeinerung lässt sich nicht abbrechen. **Stopp** gilt nur für **Reflexe identifizieren**. Bis zum Abschluss bleibt das Fenster gesperrt. ReciPro prüft Dicken von 50–549 nm in Schritten von 1 nm. Die Einfallsrichtungen liegen auf einem quadratischen Raster innerhalb eines Kreises um die aktuelle Kornorientierung (Schrittweite = 1/15 des Suchbereichs). Gewählt wird das Wertepaar, das Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² minimiert. In die Summe gehen nur indizierte Reflexe ein, die sich jeweils genau einem berechneten Reflex zuordnen lassen. Dabei ist a der optimale Skalierungsfaktor. Zu Beginn muss das ausgewählte Korn zum Kristall im Hauptfenster gehören. Das Korn wird in die beste Strahlrichtung gekippt. Die Drehung in der Bildebene bleibt erhalten. Ist bei Abschluss noch derselbe Kristall ausgewählt, wird seine Orientierung im Hauptfenster aktualisiert und die Dicke an den Beugungssimulator übergeben. Änderungen der Kristallstruktur oder der Absorptionsoption während der Berechnung machen das Ergebnis ungültig. Die Statusleiste zeigt Dicke, Kippwinkel in mrad, Residuum und bei Übernahme ins Hauptfenster auch die Zonenachse an. Erreicht oder überschreitet der beste Kippwinkel den eingestellten Winkel, erscheint ein Hinweis in der Statusleiste. Das Optimum könnte außerhalb des Suchbereichs liegen. Klicken Sie erneut auf die Schaltfläche, um die Suche um die verfeinerte Orientierung zu zentrieren, oder vergrößern Sie den Suchbereich. <!-- 261105Cl 方位の精密化の実装に合わせて追記 (根拠: FormSpotIDV2.cs: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted) -->
- **Results**: Die besten Übereinstimmungen werden mit Kristallname, Zonenachse [uvw] und den einzelnen Reflexindizes (hkl) angezeigt. Die Auswahl einer Zeile eines einzelnen Korns wählt auch dessen Kristall im Hauptfenster aus und stellt diese Orientierung ein. Solange das Hauptfenster Änderungen enthält, die nicht in der Liste registriert sind, wird der Kristall nicht gewechselt, und die Orientierung wird nur gesetzt, wenn der Kristall im Hauptfenster mit dem identifizierten übereinstimmt. <!-- 261105Cl 監査: bindingSourceGrains_CurrentChanged (I11) -->

---

## Siehe auch

- [Spot ID v1](10-spot-id.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Hauptfenster](0-main-window.md)
- [Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)
