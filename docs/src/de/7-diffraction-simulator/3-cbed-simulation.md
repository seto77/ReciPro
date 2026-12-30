# CBED-Simulation

Die **CBED-Simulation (Convergent-Beam Electron Diffraction)** berechnet und zeigt Beugungsbilder mit konvergenter Beleuchtung mithilfe der Bloch-Wellen-Methode (Bethe) an. CBED-Bilder zeigen Beugungsscheiben statt Reflexpunkten und enthalten reichhaltige Informationen über Kristallsymmetrie, Dicke und Struktur.

> Diese Seite listet alle Einstellungen des speziellen Fensters auf, das sich öffnet, wenn Sie im [Beugungssimulator](index.md) **Wellenquelle** = **Elektron** und **Optik** = **Konvergenz (Elektron)** auswählen. Die Auswahl von **Konvergenz (Elektron)** setzt **Intensitätsberechnung** automatisch auf **Dynamische Theorie**, und dieses CBED-Einstellungsfenster öffnet sich. Wird dieses Fenster mit seiner Schaltfläche × geschlossen, wird **Optik** auf **Paralleler Strahl** zurückgestellt. <!-- 261105Cl 監査: FormDiffractionSimulatorMultislice_FormClosing (UserClosing) --> Die berechneten Scheiben lassen sich über **Datei > CBED-Scheiben speichern** / **CBED-Scheiben kopieren** des Hauptfensters sichern. Zum Zeichnen und Speichern von Beugungsbildern sowie zu weiteren Vorgängen, die für den Beugungssimulator gemeinsam gelten, siehe die [Übersichtsseite](index.md).

GUI-Bedingungen: Wellenquelle = Elektron · Optik = Konvergenz (Elektron) · Intensitätsberechnung = Dynamische Theorie (automatisch)

![CBED Simulation](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.png)

---

## Eingabeparameter

![Eingabeparameter](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.groupBoxInputParameters.png)

Solange dieses Fenster geöffnet ist, sind die Bereiche **Bloch-Wellen-Einstellungen** und **Darstellung** des Hauptfensters deaktiviert; Wellenanzahl und Dicken werden von hier übernommen.

| Parameter | Beschreibung | Standard / Typisch |
|-----------|-------------|-------------------|
| **CBED** / **LACBED** | **CBED**: Standardbild mit konvergenter Beleuchtung, bei dem jede Scheibe einem Reflex entspricht, mit der durchgehenden Scheibe (000) im Zentrum. **LACBED** (Large-Angle CBED): Nur die durchgehende Scheibe (000) wird berechnet und gezeichnet, ohne die überlappenden Nachbarscheiben hinzuzufügen, sodass ein Halbwinkel größer als die Bragg-Winkel verwendet werden kann (Hellfeld-LACBED; der Modus vergrößert den Halbwinkel nicht selbst). <!-- 261105Cl 監査: BetheMethod.cs cbed_DoWork (LACBED は 000 だけ)、radioButtonLACBED.ToolTip。「ディスクが重なる」は誤り --> Nützlich zur Beobachtung von HOLZ-Linien (higher-order Laue zone) und Symmetrie | CBED |
| **Konv.-Halbwinkel α (mrad)** | Halbwinkel des Konvergenzkegels des Strahls (0–2000 mrad). Bestimmt die Größe jeder Beugungsscheibe (ihr Winkeldurchmesser beträgt $2\alpha$, ihr Durchmesser im reziproken Raum $2\sin\alpha/\lambda$) | Standard 6 mrad; typisch 5–30 mrad |
| **Scheibenauflösung (mrad/px)** | Winkelauflösung innerhalb jeder Scheibe. Die Scheibe wird auf einem $N\times N$-Raster mit $N = \lceil 2\alpha / \text{resolution} \rceil$ abgetastet, und nur die Punkte innerhalb des Kreises werden berechnet. Die Berechnung setzt $N \ge 2$ voraus. Kleinere Werte ergeben eine höhere Auflösung, aber die Anzahl der Strahlrichtungen wächst quadratisch, sodass auch die Rechenzeit quadratisch zunimmt. Die resultierende Anzahl — die Zahl der Pixel in jeder Scheibe, d. h. der Einfallsrichtungen innerhalb des Konvergenzkreises, die jeweils eine Bloch-Wellen-Rechnung erfordern — wird als **Pixel gesamt** angezeigt <!-- 261105Cl 監査: label2/labelDivisionNumber.ToolTip --> | Standard 0,1 mrad/px |
| **Gebeugte Wellen** | Angeforderte Anzahl der Strahlen, die in die Bloch-Wellen-Berechnung bei jeder einfallenden Strahlrichtung einbezogen werden (1–2048). Mehr Strahlen können die Genauigkeit erhöhen, aber der Aufwand des Eigenwertproblems wächst mit $O(N^3)$ | Standard 64; typisch 100–500 |
| **Dicke von / bis / Schrittweite** | Start-, End- und Schrittwerte der Probendicke (nm, jeweils 1–1000). Mehrere Dicken werden zusammen berechnet und mit dem Dicken-Schieberegler auf der Ausgabeseite umgeschaltet | Standard 20 bis 200 nm, Schrittweite 20 nm |
| **Löser** | Rechenmaschine. **Auto**; **Eigenproblem** (Diagonalisierung); **Matrix exponential** (Matrixexponential-Methode, v4.794). **Auto** verwendet die Matrixexponential-Methode mit allen logischen Prozessoren, wenn die native Bibliothek verfügbar ist, andernfalls das Eigenwertproblem in verwaltetem Code (Math.NET). Der Matrixexponential-Weg erfordert äquidistante Dicken und fällt sonst auf das Eigenwertproblem zurück. **Eigenproblem** und **Matrix exponential** sind ausgeblendet, wenn die native Bibliothek nicht verfügbar ist | Auto |
| **Threads** | Anzahl der parallelen Threads (1–128). Bei **Auto** deaktiviert; die Auswahl eines Lösers setzt sie auf die Anzahl der logischen Prozessoren | — |
| **Hilfskreise zeichnen** | Wenn aktiviert, werden gelbe Kreise gezeichnet, die die Grenze jeder Beugungsscheibe im Hauptmuster anzeigen (bei LACBED ein Kreis für 000 und Kreuze für die übrigen Reflexe) | an |

---

## Run / Stop

- **Simulieren** : startet die CBED-Simulation mit den aktuellen Eingabeparametern.
- **Stopp** : bricht die laufende Berechnung ab. Das Ergebnis der letzten abgeschlossenen Berechnung bleibt angezeigt (auch wenn eine Berechnung fehlschlägt). <!-- 261105Cl 監査: Bethe_CbedCompleted (completedDisks ほか) -->

---

## Ausgabeparameter

![Ausgabeparameter](../../assets/cap-de-auto/FormDiffractionSimulatorCBED.groupBoxOutput.png)

Sobald die Berechnung abgeschlossen ist, werden die Ausgabeparameter verfügbar. Alle ändern nur die Anzeige, ohne neu zu rechnen.

| Parameter | Beschreibung |
|-----------|-------------|
| **Dicke** | Wählt mit einem Schieberegler die anzuzeigende Probendicke unter den Dicken der letzten abgeschlossenen Berechnung aus. Spätere Änderungen der Eingabefelder für die Dicke haben darauf keinen Einfluss. Das Fenster [Beugungsreflex-Informationen](index.md#diffraction-spot-information) zeigt die gewählte Dicke über der Tabelle an. Die Tabelle enthält keine Amplituden oder Intensitäten innerhalb der Scheiben. <!-- 261105Cl 監査: CompletedThicknesses (最後に完了した計算の厚み) --> |
| **Helligkeit anpassen** | **für alle Scheiben**: eine gemeinsame Helligkeitsskala, normiert auf das Maximum über alle Scheiben. **für einzelne Scheiben**: jede Scheibe wird auf ihr eigenes Maximum normiert (γ wird auf 0 zurückgesetzt und deaktiviert) |
| **Helligkeit (Max / Min)** | Obere und untere Grenze der angezeigten Intensität als Bruchteile des Maximums (die Schiebereglerposition geht in der 4. Potenz ein). Anpassen, wenn Sie schwache Merkmale hervorheben möchten |
| **Gamma (äußere Scheiben verstärken)** | Multipliziert jedes Pixel mit $\exp(\gamma\,r)$, wobei $r$ sein Abstand vom Musterzentrum ist, um die dunklen äußeren Scheiben bei großen Winkeln im Vergleich zur zentralen durchgehenden Scheibe besser sichtbar zu machen. Nur bei **für alle Scheiben** aktiv |
| **Gradient** | Wählt die Intensitätsabstufung zwischen **Positive** / **Negative** (schwarz-weiß invertiert) aus |
| **Farbe** | Für die Anzeige verwendete Farbkarte: **Gray**, **Cold-warm**, **Spectrum** oder **Fire** |

---

## Physikalischer Hintergrund

Bei CBED wird der einfallende Strahl als ein Kegel ebener Wellen mit unterschiedlichen Richtungen betrachtet. Für jede Richtung (jeden Punkt innerhalb der Konvergenzblende = eine partielle einfallende ebene Welle) löst die Bloch-Wellen-Methode die Elektronen-Schrödinger-Gleichung im Inneren des Kristalls, und die Ergebnisse werden als Beugungsscheiben angeordnet. HOLZ-Linien (higher-order Laue zone) erscheinen als feine dunkle/helle Linien innerhalb der Scheiben und entstehen durch Reflexe in höheren Laue-Zonen. Bei Einfall entlang einer Zonenachse reagieren sie empfindlich auf die Periodizität des Kristalls in Strahlrichtung und nützlich für die dreidimensionale Strukturanalyse.

Wo sich Scheiben überlappen, werden die Intensitäten der überlappenden Scheiben addiert; die Interferenz zwischen ihnen wird nicht berechnet (die Summe der Intensitäten entspricht einer inkohärenten Sonde). Bei LACBED wird nur die 000-Scheibe berechnet.

Für die theoretischen Einzelheiten siehe [CBED-Berechnung](../appendix/a3-bloch-wave/cbed.md).

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [SAED-Simulation](1-saed-simulation.md)
- [PED-Simulation](2-ped-simulation.md)
- [CBED-Berechnung](../appendix/a3-bloch-wave/cbed.md)
