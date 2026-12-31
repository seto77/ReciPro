# CBED-Simulation

Die **CBED-Simulation (Convergent-Beam Electron Diffraction)** berechnet und zeigt Beugungsbilder mit konvergenter Beleuchtung mithilfe der Bloch-Wellen-Methode (Bethe) an. CBED-Bilder zeigen Beugungsscheiben statt Reflexpunkten und enthalten reichhaltige Informationen über Kristallsymmetrie, Dicke und Struktur.

> Dieses Einstellungsfenster öffnet sich, wenn Sie im [Beugungssimulator](index.md) **Optik** = **Konvergenz (Elektron)** auswählen. Wird es mit seiner Schaltfläche × geschlossen, wird **Optik** auf **Paralleler Strahl** zurückgestellt. Die berechneten Scheiben lassen sich über **Datei > CBED-Scheiben speichern** / **CBED-Scheiben kopieren** des Hauptfensters speichern oder kopieren.

GUI-Bedingungen: Wellenquelle = Elektron · Optik = Konvergenz (Elektron) · Intensitätsberechnung = Dynamische Theorie (automatisch)

![CBED Simulation](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.png)

---

## Eingabeparameter

![Eingabeparameter](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Solange dieses Fenster geöffnet ist, sind die Bereiche **Bloch-Wellen-Einstellungen** und **Darstellung** des Hauptfensters deaktiviert; Wellenanzahl und Dicken werden von hier übernommen.

| Parameter | Beschreibung | Standard / Typisch |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: Standardbild, bei dem jede Scheibe einem Reflex entspricht, mit der durchgehenden Scheibe (000) im Zentrum. **LACBED** (Large-Angle CBED): Hellfeld-LACBED, das nur die durchgehende Scheibe (000) zeigt. Die Nachbarscheiben werden nicht addiert, sodass ein Halbwinkel größer als die Bragg-Winkel verwendet werden kann (der Modus ändert den Halbwinkel selbst nicht). Nützlich zur Beobachtung von HOLZ-Linien (higher-order Laue zone) und Symmetrie | CBED |
| **Konv.-Halbwinkel α (mrad)** | Halbwinkel des Konvergenzkegels des Strahls (0–2000 mrad). Bestimmt die Größe jeder Beugungsscheibe (ihr Winkeldurchmesser beträgt $2\alpha$, ihr Durchmesser im reziproken Raum $2\sin\alpha/\lambda$) | Standard 6 mrad; typisch 5–30 mrad |
| **Scheibenauflösung (mrad/px)** | Winkelschritt innerhalb jeder Scheibe. Die Scheibe wird auf einem $N\times N$-Raster mit $N = \lceil 2\alpha / \text{resolution} \rceil$ ($N \ge 2$) abgetastet, und jeder Punkt innerhalb des Kreises (Einfallsrichtung) erfordert eine Bloch-Wellen-Rechnung. Ihre Anzahl wird als **Pixel gesamt** angezeigt. Eine Halbierung des Schritts dauert etwa viermal so lange | Standard 0,1 mrad/px |
| **Gebeugte Wellen** | Angeforderte Anzahl der Strahlen, die in die Bloch-Wellen-Berechnung bei jeder einfallenden Strahlrichtung einbezogen werden (1–2048). Mehr Strahlen können die Genauigkeit erhöhen, aber der Aufwand des Eigenwertproblems wächst mit $O(N^3)$ | Standard 64; typisch 100–500 |
| **Korrektur schwacher Strahlen** | Berücksichtigt den Einfluss der schwachen gebeugten Strahlen, die die herkömmliche Rechnung weglässt, und der HOLZ-Reflexe bis 60 nm⁻¹ (für die Forschung). **Gebeugte Wellen** ist dann die Basiszahl der Strahlen (Standard 300). Für Si bei 100 und 200 kV sank der größte Fehler der Scheibenintensitäten (einfallende Intensität = 1) von 0,05–0,15 mit 64 herkömmlichen Strahlen auf etwa 0,0003, bei 4,5- bis etwa 40-facher Rechenzeit. Bei nicht-lokaler Absorption oder zu wenig Speicher wird herkömmlich gerechnet und dies in der Statusleiste angezeigt | aus |
| **Dicke von / bis / Schrittweite** | Start-, End- und Schrittwerte der Probendicke (nm, jeweils 1–1000). Mehrere Dicken werden zusammen berechnet | Standard 20 bis 200 nm, Schrittweite 20 nm |
| **Löser** | Rechenmaschine: **Auto**, **Eigenproblem** (Diagonalisierung) oder **Matrix exponential**. **Auto** verwendet die Matrixexponential-Methode, wenn die native Bibliothek verfügbar ist, andernfalls das Eigenwertproblem. Auch bei nicht äquidistanten Dicken wird auf das Eigenwertproblem umgeschaltet. **Eigenproblem** und **Matrix exponential** sind ausgeblendet, wenn die native Bibliothek nicht verfügbar ist | Auto |
| **Threads** | Anzahl der parallelen Threads (1–128). Bei **Auto** deaktiviert; die Auswahl eines Lösers setzt sie auf die Anzahl der logischen Prozessoren | — |
| **Hilfskreise zeichnen** | Wenn aktiviert, werden gelbe Kreise gezeichnet, die die Grenze jeder Beugungsscheibe im Hauptmuster anzeigen (bei LACBED ein Kreis für 000 und Kreuze für die übrigen Reflexe) | an |

---

## Run / Stop

- **Simulieren** : startet die CBED-Simulation mit den aktuellen Eingabeparametern.
- **Stopp** : bricht die laufende Berechnung ab. Das Ergebnis der letzten abgeschlossenen Berechnung bleibt angezeigt (auch wenn eine Berechnung fehlschlägt).

---

## Ausgabeparameter

![Ausgabeparameter](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Sobald die Berechnung abgeschlossen ist, werden die Ausgabeparameter verfügbar. Alle ändern nur die Anzeige, ohne neu zu rechnen.

| Parameter | Beschreibung |
|-----------|-------------|
| **Dicke** | Wählt mit einem Schieberegler die anzuzeigende Probendicke unter den Dicken der letzten abgeschlossenen Berechnung aus. Änderungen der Eingabefelder für die Dicke wirken sich erst nach einer Neuberechnung aus |
| **Helligkeit anpassen** | **für alle Scheiben**: eine gemeinsame Helligkeitsskala, normiert auf das Maximum über alle Scheiben. **für einzelne Scheiben**: jede Scheibe wird auf ihr eigenes Maximum normiert (γ wird auf 0 zurückgesetzt und deaktiviert) |
| **Helligkeit (Max / Min)** | Obere und untere Grenze der angezeigten Intensität als Bruchteile des Maximums (die Schiebereglerposition geht in der 4. Potenz ein). Anpassen, wenn Sie schwache Merkmale hervorheben möchten |
| **Gamma (äußere Scheiben verstärken)** | Multipliziert jedes Pixel mit $\exp(\gamma\,r)$, wobei $r$ sein Abstand vom Musterzentrum ist, um die dunklen äußeren Scheiben bei großen Winkeln im Vergleich zur zentralen durchgehenden Scheibe besser sichtbar zu machen. Nur bei **für alle Scheiben** aktiv |
| **Gradient** | Wählt die Intensitätsabstufung zwischen **Positive** / **Negative** (schwarz-weiß invertiert) aus |
| **Farbe** | Für die Anzeige verwendete Farbkarte: **Gray**, **Cold-warm**, **Spectrum** oder **Fire** |

---

## Physikalischer Hintergrund

Bei CBED wird der konvergente Strahl als viele ebene Wellen mit unterschiedlichen Richtungen behandelt. Für jede Richtung werden die Beugungsintensitäten mit der Bloch-Wellen-Methode berechnet und an der entsprechenden Stelle in den Scheiben eingetragen. HOLZ-Linien (higher-order Laue zone) erscheinen als feine dunkle/helle Linien innerhalb der Scheiben. Bei Einfall entlang einer Zonenachse reagieren sie empfindlich auf die Periodizität des Kristalls in Strahlrichtung und sind nützlich für die dreidimensionale Strukturanalyse.

Wo sich Scheiben überlappen, werden ihre Intensitäten inkohärent addiert; die Interferenz zwischen ihnen wird nicht berechnet.

Für die theoretischen Einzelheiten siehe [CBED-Berechnung](../appendix/a3-bloch-wave/cbed.md).

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [SAED-Simulation](1-saed-simulation.md)
- [PED-Simulation](2-ped-simulation.md)
- [CBED-Berechnung](../appendix/a3-bloch-wave/cbed.md)
