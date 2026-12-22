# STEM-Simulation

Die **STEM-Simulation (Scanning Transmission Electron Microscopy)** berechnet Bilder der Raster-Transmissionselektronenmikroskopie mit der Bloch-Wellen-Methode.

![Simulator im STEM-Modus](../../assets/cap-de-auto/FormImageSimulator-stem.png)

> Diese Seite listet alle Einstellungen auf, die rechts erscheinen, wenn **Bildmodus = STEM** gewählt ist. Für die Steuerelemente links zur Ergebnisanzeige, Helligkeit und Normierung siehe die [Übersichtsseite](index.md). Nur das STEM-spezifische **Anzeigeziel** wird unten wiederholt.

!!! tip "Für die erste Rechnung"
    1. Wählen Sie im Hauptfenster Kristall und Einstrahlrichtung und wechseln Sie zu **STEM**.
    2. Legen Sie Beschleunigungsspannung, Konvergenzhalbwinkel, inneren und äußeren Detektorwinkel sowie Probendicke fest.
    3. Belassen Sie Methode, HOLZ-Schichten und elastische Streugrenze auf **Auto**. Für EDX aktivieren Sie **EDX-Karten berechnen**.
    4. Prüfen Sie die geplante Methode in der Zeile unter den Einstellungen zur Methode und klicken Sie auf **Simulieren**.
    5. Prüfen Sie unter den Eingabefeldern die verwendeten Einstellungen und in der Statusleiste die Hinweise. Prüfen Sie vor einem Intensitätsvergleich die Konvergenz wie unter [Genauigkeit und Grenzen](#method-accuracy) beschrieben.

---

## Übersicht

Ein konvergenter Elektronenstrahl wird über die Probe gerastert, und die transmittierten und gestreuten Elektronen werden an jeder Rasterposition von Ringdetektoren erfasst. ReciPro berechnet das STEM-Bild mit der Bloch-Wellen-Methode (dynamische Berechnung).

### Berechnungsablauf

1. Löse die dynamische Beugung für die Einfallsrichtungen der konvergenten Sonde mit einer von zwei [Berechnungsmethoden](#calculation-methods).
2. Integriere die gestreute Intensität über den Winkelbereich des Detektors.
3. Sowohl elastische als auch thermisch-diffuse Streubeiträge (TDS) können berechnet werden.

Siehe [Anhang A3.4 — STEM-Berechnung](../appendix/a3-bloch-wave/stem.md) für die Theorie.

---

## Detektortypen

| Detektor | Winkelbereich | Hauptbeitrag | Kontrast |
|----------|-------------|-------------------|----------|
| **BF** (Hellfeld) | 0 – Konvergenzwinkel | Elastisch | Phasenkontrast |
| **ABF** (ringförmiges Hellfeld) | Innerer Teil des Konvergenzwinkels | Elastisch | Empfindlich für leichte Elemente |
| **LAADF** (ringförmiges Dunkelfeld bei kleinem Winkel) | Knapp außerhalb des Konvergenzwinkels | Elastisch + TDS | Empfindlich für Verzerrungen |
| **HAADF** (ringförmiges Dunkelfeld bei großem Winkel) | Deutlich außerhalb des Konvergenzwinkels | TDS (inelastisch) | Z-Kontrast ($\propto Z^2$) |

> **Typische Detektoreinstellungen** (jeweils mit einem Klick aus dem Rechtsklick-Menü der STEM-Optionen verfügbar; die Werte gelten für einen Konvergenzhalbwinkel α von etwa 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Diese Voreinstellungen setzen nur die Detektorwinkel; α bleibt unverändert. ABF (12–24 mrad) liegt nur dann innerhalb der Hellfeldscheibe, wenn α 24 mrad oder mehr beträgt, wie bei einer aberrationskorrigierten Sonde (Cs ≈ 0). Wird α beim Standardwert Cs = 1 mm vergrößert, kann die Statusleiste warnen, dass die **Winkelauflösung** zu grob ist; siehe [Genauigkeit und Grenzen](#method-accuracy).

---

## Probenparameter

![Probenparameter](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Dicke** – Probendicke (nm). Dieser Wert bleibt nur dann unberücksichtigt, wenn im Modus **Serienbild** die Option **Dicke (nm)** aktiviert ist.

---

## TEM-Bedingungen

![TEM-Bedingungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parameter | Beschreibung | Standard / typisch |
|-----------|-------------|-------------------|
| **Beschl.-Spannung** <!-- 261105Cl 監査: 見出しから (kV) を外した (numericBoxAccVol.HeaderText)。単位は欄の右に出る --> | Beschleunigungsspannung (kV). Die relativistisch korrigierte Elektronenwellenlänge wird daneben angezeigt | 200 kV |
| **Defokus Δf** | Defokus der Objektivlinse (sondenformenden Linse) (nm) | −57.8 nm |
| **Cs** | Sphärischer Aberrationskoeffizient (mm). Beeinflusst die Sondengröße | 0.5–1.0 mm |
| **Cc** | Chromatischer Aberrationskoeffizient (mm) | 1.0–2.0 mm |
| **ΔV** | Halbwertsbreite der Energiebreite der Elektronen (eV) | 0.5–2.0 eV |

> **β (Beleuchtungs-Halbwinkel) ist im STEM-Modus deaktiviert**, weil der Konvergenzwinkel α seine Rolle übernimmt. Defokus und Cs gehen über dieselbe Aberrationsfunktion $\chi$ wie bei HRTEM in die Sonde ein (negatives Δf = Unterfokus; siehe [HRTEM-Simulation](1-hrtem-simulation.md#tem-conditions)). Das Rechtsklickmenü von **TEM-Bedingungen** (Aberrationen auf null, Scherzer-Defokus, Mikroskop-Voreinstellungen) funktioniert auch hier.

---

## STEM-Optionen (optisch)

![STEM-Optionen (optisch)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Legen Sie die Geometrie der konvergenten Sonde und des Ringdetektors fest. Jeder Winkel wird rechts auch als Radius im reziproken Raum $\sin\theta/\lambda$ (nm⁻¹) umgerechnet angezeigt.

| Parameter | Beschreibung | Standard / typisch |
|-----------|-------------|-------------------|
| **Konv.-Halbwinkel α** | Halbwinkel der konvergenten Sonde (mrad). Bei kleinen Aberrationen ergibt ein größerer Winkel eine feinere Sonde. Eine Winkeländerung verändert auch den Beugungskontrast. Siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha) | 10 mrad (Standard); etwa 10 mrad ohne Aberrationskorrektor (Cs ≈ 1 mm), 20–30 mrad mit Korrektor |
| **Ringdetektor — Innen** | Innerer Erfassungs-Halbwinkel des Ringdetektors (mrad). Signal innerhalb dieses Winkels wird ausgeschlossen | 80 (Standard, HAADF); BF: 0 |
| **Ringdetektor — Außen** | Äußerer Erfassungshalbwinkel des Ringdetektors (mrad). Signale bei diesem und bei größeren Winkeln bleiben unberücksichtigt | 250 (Standard, HAADF); BF: 5 |
| **Effektive Quellgröße (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Effektive Größe der Elektronenquelle (pm). Jedes Bild der elastischen Streuung, der TDS und der EDX-Verteilung wird mit einer Gaußfunktion dieser Halbwertsbreite gefaltet, auch wenn sie kleiner als ein Pixel ist. Größere Werte machen das Bild unschärfer und verringern den Kontrast feiner Details | 20 pm (Standard) |

Die Detektorwinkel gelten nur für das STEM-Referenzbild (Elast. / TDS / Elast. &TDS); STEM-EDX-Karten verwenden sie nicht. Die Standardwerte gelten nur beim ersten Start; danach werden die zuletzt verwendeten Werte wiederhergestellt. Am Mikroskop lassen sich Innen- und Außenwinkel eines Ringdetektors nicht unabhängig ändern: Beide ändern sich mit der Kameralänge, und ihr Verhältnis ist durch den Detektor festgelegt. Geben Sie das Winkelpaar für die im Experiment verwendete Kameralänge ein.

### Empfohlener Konvergenzhalbwinkel {#recommended-alpha}

Cs ist eine Eigenschaft der Objektivlinse und lässt sich im Experiment nicht ändern; den Konvergenzhalbwinkel α wählt dagegen der Experimentator (mit der Kondensorblende und den Linseneinstellungen). Ein größeres α ergibt nicht immer eine feinere Sonde: Ab einem bestimmten Winkel weitet die sphärische Aberration die Sonde auf. Üblich ist die STEM-Scherzer-Bedingung (Kirkland), die für gegebenes Cs und gegebene Wellenlänge λ die feinste Sonde ergibt:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Jede Zelle nennt α_opt (mrad) / Δf_opt (nm; negativ: Unterfokus).

- Mit diesen Einstellungen verhindert die Standard-**Winkelauflösung** von 0,4 mrad bis zu einer Dicke von etwa 200 nm oder mehr, dass sich die wiederholten Sonden überlappen (siehe [Genauigkeit und Grenzen](#method-accuracy)). Der Standarddefokus −57,8 nm ist der HRTEM-Scherzer-Defokus für 200 kV und Cs = 1 mm und liegt nahe an Δf_opt.
- Bei größerem α ist die Sonde auch im Experiment breiter, und die Rechnung braucht eine feinere Winkelauflösung.
- Mit Aberrationskorrektor (Cs von wenigen µm oder weniger) ergibt die Formel 50 mrad oder mehr; in der Praxis begrenzen jedoch höhere Aberrationen (etwa C5), die ReciPro nicht berücksichtigt, α auf etwa 20–30 mrad. Bei Cs ≈ 0 weitet sich die Sonde vor allem über die Dicke auf ($R \approx t\alpha$); bei 200 kV und α = 25 mrad genügen 0,4 mrad bis etwa 120 nm.
- Das beste α im Experiment hängt auch von der Quellengröße, der chromatischen Aberration und dem Zweck ab; für ABF muss α zum Beispiel mindestens so groß wie der äußere Detektorwinkel sein.

---

## STEM-Optionen (Simulation)

![STEM-Optionen (Simulation)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Methode** legt fest, wie das Bild berechnet wird. Zur Wahl stehen **Auto** (Standard), **Gemeinsame Matrix** und **Je Richtung**. Siehe [Berechnungsmethoden](#calculation-methods). Die Zeile unter den Einstellungen zur Methode zeigt die Methode für die aktuellen Bedingungen. Bei „Gemeinsame Matrix“ nennt sie die Anzahl der Matrizen vor Berücksichtigung der Kristallsymmetrie und ihre Dimension (Strahlzahl je Matrix). Bei „Je Richtung“ nennt sie gegebenenfalls den Grund, weshalb „Gemeinsame Matrix“ nicht möglich ist. Unbenutzte Felder werden ausgeblendet. Einstellungen, deren Änderung „Gemeinsame Matrix“ ermöglichen könnte, bleiben sichtbar.
- **HOLZ-Schichten** (nur „Gemeinsame Matrix“) legt fest, wie viele Laue-Zonen höherer Ordnung auf jeder Seite der nullten Zone berücksichtigt werden. Wählen Sie **Auto** (Standard) oder einen Wert von 0 bis 8. Siehe [HOLZ-Schichten](#holz-layers).
- **Grenze elast. Streuung** (nur „Gemeinsame Matrix“) gibt den größten berücksichtigten elastischen Streuwinkel in mrad an. Diese Einstellung ersetzt **Wellen**. Mit zunehmendem Winkel steigt die Zahl der Strahlen je Matrix und damit die Rechenzeit. Die Grenze ist unabhängig vom Außenwinkel des Detektors. **Auto** schließt transversale Wellenvektoren bis zum Rand der Sonde, $\sin\alpha/\lambda$, plus 20 nm⁻¹ ein, mindestens aber bis 30 nm⁻¹. Bei 200 kV und α = 25 mrad sind das etwa 75 mrad. Werden auch EDX-Karten berechnet, erhöht ReciPro die Grenze je nach Stärke der thermischen Schwingungen der Atome um 10–30 nm⁻¹, in diesem Beispiel auf etwa 100–150 mrad (siehe [Genauigkeit und Aufwand](#edx-accuracy)). Bei knappem Arbeitsspeicher kann die tatsächliche Grenze niedriger liegen. Muss der Ring einer Laue-Zone höherer Ordnung einbezogen werden, erweitert **Auto** die Grenze nach Möglichkeit (siehe [HOLZ-Schichten](#holz-layers)). Elastische Streuung jenseits der Grenze ist nicht im Bild enthalten: Bei einer Grenze von 75 mrad enthält das Bild eines Detektors von 80–250 mrad nur TDS und ist für ein statisches Gitter null. Die TDS wird über den gesamten Detektor berechnet.
- **Winkelauflösung** : Schrittweite zwischen den Einfallsrichtungen der Sonde (mrad, Standard 0,4). Je kleiner der Wert ist, desto feiner wird die Sonde abgetastet und desto länger dauert die Berechnung. Bei „Gemeinsame Matrix“ unterteilt ReciPro die reziproken Gittervektoren in gleich große Schritte, die den eingestellten Wert nicht überschreiten. Die Zeile unter dem Feld zeigt das Ergebnis (bei deutschem Zahlenformat beispielsweise `13.289 Einfallsrichtungen, Schritt 0,388 mrad`). Bei „Je Richtung“ verwendet ReciPro entlang einer Zonenachse senkrecht zur Probenoberfläche ebenfalls ein am reziproken Gitter ausgerichtetes Gitter, sofern alle verwendeten Reflexe einschließlich der HOLZ-Reflexe darauf liegen, sonst ein quadratisches $N\times N$-Gitter mit $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$. Auf dem quadratischen Gitter werden nur die Richtungen innerhalb einer Kreisscheibe, deren Winkelradius wegen der Interpolation etwa 5 % größer ist als der Konvergenzhalbwinkel, berechnet. Die Zeile zeigt dann die Unterteilung des quadratischen Gitters (zum Beispiel `Gitter: 132²`). Bei beiden Methoden wächst die Anzahl der Richtungen mit dem Quadrat von $\alpha/\Delta\alpha$. Gemessene Konvergenz: [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Schichtdicke (TDS)** (nur „Je Richtung“) : Schichtdicke der Probe (nm, Standard 1, Bereich 0,1–10), die bei der Berechnung der TDS-Intensität (thermisch-diffus, inelastisch) verwendet wird. Kleinere Werte verfeinern die Integration über die Tiefe und verlängern die Rechenzeit.
- **Verwendet** (bei „Je Richtung“ **Verwendete Basis**) – Die Zeilen am unteren Rand des Felds beziehen sich auf das angezeigte Bild. Bei „Gemeinsame Matrix“ nennen sie die Zahl der verwendeten Matrizen, die größte Matrixdimension, die HOLZ-Schichten und die Grenze der elastischen Streuung. Eine orangefarbene Zeile weist darauf hin, dass der Ring einer von der automatischen Auswahl als wesentlich eingestuften Laue-Zone (meist erster Ordnung) ganz oder teilweise fehlt, obwohl seine geschätzte thermische Dämpfung gering ist. Die Hellfeldintensitäten dicker Proben können dann um mehrere Prozent zu hoch sein. Für „Je Richtung“ siehe [Strahlauswahl bei „Je Richtung“](#per-direction-basis). Einzelheiten erhalten Sie, wenn Sie mit der Maus auf die Statusleiste zeigen oder `STEM.BasisSummary()` aufrufen.

---

## Berechnungsmethoden {#calculation-methods}

| | Gemeinsame Matrix | Je Richtung |
|---|---|---|
| Zu lösende Matrizen | Viele Einfallsrichtungen teilen sich eine Matrix | Eine Matrix für jede Einfallsrichtung |
| Gitter der Einfallsrichtungen | Am reziproken Gitter ausgerichtet | Am reziproken Gitter ausgerichtet bei Einfall entlang einer Zonenachse senkrecht zur Oberfläche, sofern alle verwendeten Reflexe darauf liegen, sonst quadratisch |
| Zwischen den Richtungen | Keine Interpolation | Keine Interpolation auf dem ausgerichteten Gitter; auf dem quadratischen Gitter werden die Amplituden interpoliert |
| Strahlen in einer Matrix | Alle Strahlen innerhalb von **Grenze elast. Streuung** in den durch **HOLZ-Schichten** gewählten Laue-Zonen | Etwa die unter **Wellen** angeforderte Anzahl |
| TDS (Standard) | Verwendet die einzelnen Impulse der beiden interferierenden Wellen; numerische Integration über die Tiefe (Gauß-Legendre) | Lokale Näherung des Detektorkerns; Integration über Schichten |
| Anwendbar auf | Strahl entlang einer niedrig indizierten Zonenachse und senkrecht zur Probenoberfläche. Erfordert die native Rechenbibliothek von ReciPro. | Beliebige Orientierung |
| Atomare Auslenkungen | Isotrop, anisotrop (vollständige Tensoren ohne negative Hauptwerte) oder keine (statisches Gitter) | Isotrop, anisotrop oder keine (statisches Gitter) |

**Auto** wählt „Gemeinsame Matrix“, wenn die folgenden Voraussetzungen erfüllt sind, andernfalls „Je Richtung“. Zusätzlich zu den Bedingungen in der Tabelle muss genügend Arbeitsspeicher verfügbar sein. Die geschätzte Matrixdimension darf 20 000 nicht überschreiten. Mit TDS oder EDX dürfen an der Austrittsfläche schätzungsweise höchstens 5000 transversale Wellenvektoren auftreten. Steht auch **HOLZ-Schichten** auf **Auto**, werden höhere Laue-Zonen nur einbezogen, wenn ihr Ring voraussichtlich sichtbar ist. Werden die Matrizen dadurch zu groß, nimmt ReciPro zunächst eine etwaige automatische Erweiterung der Grenze der elastischen Streuung für den Ring zurück. Falls nötig, versucht es die Berechnung anschließend mit 0 Schichten. Eine manuell gesetzte Grenze bleibt erhalten. Haben Sie „Gemeinsame Matrix“ selbst gewählt und ist die Methode nicht anwendbar, zeigt ReciPro den Grund an und führt keine Berechnung aus. `STEM.RunInfo()` gibt die Methode für das angezeigte Bild an.

**Warum sich viele Richtungen eine Matrix teilen können.** In einem perfekten Kristall mischen sich einfallende Wellen, deren transversale Wellenvektoren sich um einen reziproken Gittervektor senkrecht zum Strahl unterscheiden, mit demselben Satz gebeugter Wellen. Ihre Lösungen sind verschiedene Spalten einer einzigen Streumatrix und lassen sich gemeinsam berechnen. Dies ist als Blockdiagonalisierung des Problems durch die Translationssymmetrie bekannt. ReciPro bestimmt nur die benötigten Spalten der Streumatrix, indem es die Wellen mit schnellen Fourier-Transformationen (FFT) durch den Kristall propagieren lässt. Die vollständige Strukturmatrix wird weder aufgestellt noch diagonalisiert. Ist das Gitter der Einfallsrichtungen am reziproken Gitter ausgerichtet, wird jede Amplitude, die das Bild benötigt, direkt und ohne Interpolation berechnet. Theorie und Literatur stehen im [Anhang A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Beispiel.** Spinell (MgAl₂O₄) entlang [001] bei 200 kV mit α = 25 mrad und einer Winkelauflösung von 0,4 mrad: Die Schrittweite wird 0,388 mrad, und die Sonde enthält 13.289 Einfallsrichtungen, einschließlich der Richtungen am Rand, deren Gitterzelle nur teilweise innerhalb der Blende liegt. Mit 0 HOLZ-Schichten teilen sie sich 256 Matrizen, etwa 52 Richtungen je Matrix, und durch die Symmetrie des Kristalls bleiben 45 Matrizen zu lösen. Jede Matrix enthält etwa 460 Strahlen; das ist ihre Dimension.

Im Spinellbeispiel ergibt die automatische Grenze der elastischen Streuung mehr als die bei „Je Richtung“ voreingestellten 80 Strahlen je Matrix. „Gemeinsame Matrix“ benötigt viel weniger Matrizen und kommt ohne Diagonalisierung aus. Für dieses Beispiel mit $B$ = 0,5 Å², 20 nm Dicke und einem Hellfeldbild mit 512 × 512 Pixeln benötigte „Gemeinsame Matrix“ auf einem PC mit 16-Kern-Prozessor (AMD Ryzen 9 9950X) 2 s, „Je Richtung“ 2 s mit 80 Strahlen und 22 s mit 300 Strahlen. Das Verhältnis hängt vom Kristall und von den Bedingungen ab; auch die Genauigkeit der Bilder hängt von der Methode und der Zahl der Strahlen ab.

### Genauigkeit und Grenzen {#method-accuracy}

!!! warning "Vor dem quantitativen Vergleich von Intensitäten"
    **Auto** wählt die Einstellungen anhand von Schätzwerten für Matrixgröße, Speicherbedarf und thermische Dämpfung der Streuung in Laue-Zonen niedriger Ordnung. Ob das Bild bei der angegebenen Dicke konvergiert ist, wird dabei nicht geprüft. Kontrollieren Sie sowohl den Bildmittelwert als auch die lokalen Intensitäten, besonders bei dicken Proben, großen Konvergenzhalbwinkeln, kleinen atomaren Auslenkungen und langen Gitterperioden in Strahlrichtung.

- Auf dem quadratischen Gitter werden die Amplituden zwischen den Einfallsrichtungen interpoliert. Das kann lokale Intensitäten und den Kontrast verändern, vor allem bei dicken Proben. Auf dem am reziproken Gitter ausgerichteten Gitter entfällt die Interpolation, und die Ränder der Blende und des Detektors gehen nach ihrer Fläche ein: Jedes Paar von Einfallsrichtungen wird mit dem Anteil seiner Gitterzelle gewichtet, in dem beide Richtungen innerhalb der Blende liegen und beim elastischen Bild auch die Austrittsrichtung innerhalb des Detektors liegt. Für Au [001] mit „Je Richtung“ (200 kV, α = 20 mrad, 10 nm, Detektor 30–100 mrad, Cs = 0) war der Kontrastfehler bei gleicher **Winkelauflösung** kleiner als ein Fünftel dessen auf dem quadratischen Gitter. Für Si [001] mit „Gemeinsame Matrix“ (200 kV, α = 10 mrad, 10 nm, Cs = 0, Schrittweite 0,9 mrad) verringerten diese Gewichte den Kontrastfehler des HAADF-Bildes von 3 % auf 0,1 % und den Fehler des ABF-Mittelwerts (5–10 mrad) von 0,8 % auf 0,01 %.
- Auf dem quadratischen Gitter gibt eine grobe **Winkelauflösung** die Ränder der Blende und des Detektors schlecht wieder. Auf dem ausgerichteten Gitter gehen die Ränder nach ihrer Fläche ein, aber innerhalb einer Gitterzelle gelten die Amplituden weiterhin als konstant. In beiden Fällen wirkt sich eine grobe Schrittweite am stärksten bei engen Hellfelddetektoren, dicken Proben und großen Aberrationen aus.
- Werden die Einfallsrichtungen mit der Schrittweite Δθ abgetastet, wiederholt sich die berechnete Sonde mit der Periode λ/Δθ (6,3 nm bei 0,4 mrad und 200 kV), so wie sich die Sonde in einer Multislice-Rechnung mit der Größe der periodischen Zelle (Superzelle) wiederholt. Weiten sphärische Aberration, Defokus und Probendicke die Sonde auf einen Radius $R$ auf, der größer ist als die halbe Periode, überlappen und interferieren die wiederholten Sonden. Bei beiden Methoden kann der Kontrast dann um einige zehn Prozent falsch sein. ReciPro schätzt $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ für Winkel θ bis α und Tiefen z bis zur Probendicke (Δf < 0: Unterfokus). Ist die Schrittweite zu grob, zeigt die Statusleiste eine Warnung; der Tooltip nennt $R$ und die nötige Schrittweite $\lambda/(2R)$. Das Bild selbst wird nicht verändert. Beispiel: Bei 200 kV mit Cs = 1 mm, Scherzer-Defokus und α = 25 mrad ist $R$ etwa 14 nm, und die Schrittweite muss feiner als etwa 0,09 mrad sein. Bei α = 10 mrad (Standard) ist $R$ etwa 1 nm, und 0,4 mrad genügen. Was zu ändern ist, hängt davon ab, was sich ändern lässt:

    - Die **Winkelauflösung** ist nur eine Rechengröße. Ein Wert von $\lambda/(2R)$ oder kleiner beseitigt die Überlappung, ohne die Bedingungen zu ändern; nur die Rechnung dauert länger.
    - Der Konvergenzhalbwinkel α lässt sich im Experiment ändern. Ist α größer als der Winkel, der bei diesem Cs die feinste Sonde ergibt (siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha)), ist die Sonde auch im Experiment breit, und der Tooltip weist darauf hin. Prüfen Sie, ob α dem Experiment entspricht.
    - Cs und das Verhältnis von Innen- zu Außenwinkel des Detektors sind durch das Gerät festgelegt. Geben Sie die Werte des Geräts ein, statt sie zu ändern, um die Warnung zu vermeiden.
- Behalten Sie die Berechnungsmethode bei, verkleinern Sie den Wert für **Winkelauflösung** und vergleichen Sie mittlere und lokale Intensitäten sowie den Kontrast. Variieren Sie bei „Gemeinsame Matrix“ **Grenze elast. Streuung** und **HOLZ-Schichten** einzeln. Halten Sie die Grenze der elastischen Streuung beim Vergleich verschiedener Schichtzahlen fest. Erhöhen Sie bei „Je Richtung“ den Wert für **Wellen** schrittweise. Vergleichen Sie jeweils den Bildmittelwert und die Intensitäten an den interessierenden Positionen. Bei einer Überzelle kann die erste merklich streuende Laue-Zone die zweite oder eine höhere sein. Prüfen Sie deshalb auch 2 und 3 HOLZ-Schichten.
- Achten Sie bei „Gemeinsame Matrix“ und Großwinkeldetektoren auf **Grenze elast. Streuung**. Elastische Streuung oberhalb dieser Grenze fehlt im Bild. Liegt die Grenze unter dem Innenwinkel des Detektors, enthält das berechnete Bild nur TDS. Ein TDS-Anteil von 100 % belegt in diesem Fall nicht, dass die elastische Streuung in der tatsächlichen Probe vernachlässigbar ist.
- Wählen Sie als Richtwert eine Pixelgröße (**Auflösung**) unter $\lambda/(4\sin\alpha)$. Die Grenze liegt bei 200 kV und α = 25 mrad bei 25 pm, bei α = 100 mrad bei 6,3 pm. Größere Pixel geben die feinsten mit der Sonde auflösbaren Details nicht wieder. Auch der Bildmittelwert kann dann fehlerhaft sein.
- Die Beschränkung der HOLZ-Schichten oder Näherungen bei der Detektion der TDS können zu physikalisch unmöglichen negativen Intensitäten führen. Nach der Faltung mit dem Quellprofil setzt ReciPro negative Pixel im elastischen Bild und im TDS-Bild getrennt auf 0 und addiert erst dann die Bilder. Für jedes Teilbild erscheint eine Warnung in der Statusleiste, wenn das Minimum vor der Korrektur unter −10⁻⁸ liegt und mindestens eine der folgenden Bedingungen erfüllt ist. Der Betrag des Minimums übersteigt 5 % des Maximums vor der Korrektur oder der Mittelwert steigt um mehr als 1 % des korrigierten Mittelwerts. Der Tooltip nennt die Werte. Auch an einer Stelle, an der die TDS auf 0 gesetzt wurde, kann diffuse Streuung auftreten.
- Bei „Gemeinsame Matrix“ kann die begrenzte Zahl der HOLZ-Schichten auch die elastische Gesamtintensität verfälschen. Für ein statisches Gitter prüft ReciPro die absolute Abweichung von der einfallenden Intensität, bei thermischen Schwingungen nur die Überschreitung. Eine Warnung erscheint, sobald die Abweichung für eine Kombination aus Einfallsrichtung und Dicke mehr als 0,5 % beträgt. Daraus lässt sich der Fehler der Detektorintensität nicht abschätzen. Auch ohne Warnung ist die Konvergenz nicht gesichert. Falls der Tooltip der Statusleiste eine solche Abweichung meldet, variieren Sie die Zahl der HOLZ-Schichten und die Grenze der elastischen Streuung und prüfen Sie die Konvergenz der Detektorintensität.
- Keine der beiden Methoden berechnet die Beugung der Elektronen nach der diffusen Streuung. Das kann die Winkelverteilung der TDS beeinflussen. Dieser Modellfehler bleibt auch bei mehr Strahlen, mehr HOLZ-Schichten oder feinerer Winkelabtastung bestehen. Die Tabelle vergleicht „Gemeinsame Matrix“ mit einer Frozen-Phonon-Multislice-Rechnung (abTEM) für Si [001] bei 200 kV, α = 25 mrad, $B$ = 0,5 Å² und 40 nm Dicke, gemittelt über 16 Sondenpositionen. Unter diesen Bedingungen stimmten die mittleren elastischen Intensitäten für Hellfeld- und Kleinwinkeldetektoren auf 1 % überein. An einzelnen Sondenpositionen sowie bei anderen Proben und Dicken kann die Übereinstimmung anders ausfallen. Im engen Hellfeld (0–5 mrad) betrug die berechnete TDS 39 % der diffusen Intensität der Frozen-Phonon-Rechnung. In dieser Referenzrechnung entfielen etwa 2 % der gesamten Hellfeldintensität auf den diffusen Anteil.

    | Detektor (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ diffuse Intensität mit Frozen Phonons | 0,39 | 0,92 | 1,07 | 1,08 | 1,00 |

- Mit „Je Richtung“ können die Intensitäten von Dunkelfeldbildern um einige zehn Prozent von denen der Methode „Gemeinsame Matrix“ abweichen. Ursachen sind die lokale Näherung des Detektorkerns und die begrenzte Zahl gebeugter Wellen. Mehr Wellen verringern bei HAADF nur einen Teil der Abweichung. Bei LAADF verringern sie sie nicht immer und können sie sogar vergrößern. Die Tabelle zeigt den Bereich der relativen Abweichung des Bildmittelwerts von „Gemeinsame Matrix“ (entlang [001], 200 kV, α = 10 mrad, $B$ = 0,4–0,7 Å², 10–40 nm, 80–400 gebeugte Wellen). Vergleichen Sie keine absoluten Intensitäten zwischen Bildern, die mit verschiedenen Methoden berechnet wurden.

    <!-- 261222Cl 追加: 4 結晶・厚さ 10〜40 nm・回折波 80〜400 で測った、入射方向別 ÷ 行列共有 − 1 の範囲 -->

    | Detektor (mrad) | Si | SrTiO₃ | TiO₂ (Rutil) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −3 % | −32 – −15 % | −32 – −11 % | −28 – −22 % |
    | LAADF (26–60) | +3 – +4 % | −13 – +12 % | −29 – +9 % | +20 – +40 % |

### HOLZ-Schichten {#holz-layers}

Mit 0 wird das Kristallpotential entlang des Strahls projiziert und nur die Laue-Zone nullter Ordnung berechnet. Mit 1 wird die Laue-Zone erster Ordnung auf beiden Seiten einbezogen. „Gemeinsame Matrix“ zählt die Schichten nach dem kleinsten durch die Gitterzentrierung erlaubten Abstand. So entspricht bei flächenzentriertem Si entlang [110] je eine Schicht auf beiden Seiten der Anzeige `l=±2` bei „Je Richtung“. Bei gleicher Grenze der elastischen Streuung wird die Dimension der Matrizen etwa dreimal so groß, und in unseren Tests dauerte die Rechnung 2–11-mal so lange. Die Tabelle gibt das Verhältnis des Bildmittelwerts mit 0 zu dem mit 1 für acht Kristalle entlang [001] an (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, Quarz und Spinell; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, beide mit Strahlen bis 30 nm⁻¹). Die Verhältnisse zeigen, wie empfindlich die Bildmittelwerte auf die Schichtzahl reagieren. Sie geben keine Auskunft über die Übereinstimmung mit dem Experiment. Die Grenze der elastischen Streuung lag hier bei etwa 75 mrad. Die Spalte 80–250 mrad vergleicht daher für 0 und 1 Schicht ausschließlich die TDS. Daraus lässt sich nicht ableiten, wie sich zusätzliche Schichten auf HAADF-Bilder mit elastischer Großwinkelstreuung auswirken.

| Detektor (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Bildmittelwert, 0 ÷ 1 | 0,998–1,006 | 0,994–1,003 | 0,996–1,010 | 1,001–1,047 |

Bei kleinen atomaren Auslenkungen kann das Weglassen der Streuung in höhere Laue-Zonen zu einer Überschätzung der Hellfeldintensität führen. Für Al₂O₃ mit $B$ = 0,2 Å² war die mittlere Hellfeldintensität bei 40 nm Dicke mit 0 Schichten um 1,7 % höher als mit 1 Schicht.

Bei schwachen thermischen Schwingungen und schweren Atomen reicht eine Schicht nicht immer aus. Für statische Gitter entlang [001] bei 200 kV (α = 10 mrad, 0–5 mrad, 10–100 nm) änderte sich der Bildmittelwert beim Übergang von 1 auf 3 Schichten bei Si um bis zu 0,3 %, bei GaAs um bis zu 1 %, bei SrTiO₃ um bis zu 4 % und bei Au um bis zu 7 %.

**Auto** schätzt für jede Laue-Zone sowohl die Streustärke als auch die thermische Dämpfung der Streuung in ihren Ring ab. Als Maß für die Streustärke dient die Summe der Betragsquadrate der Fourier-Koeffizienten des elastischen Streupotentials für Reflexe nahe dem Ursprung des reziproken Raums. Meist ist die Zone erster Ordnung maßgeblich. Wiederholt sich dieselbe Struktur innerhalb der Elementarzelle in Strahlrichtung exakt oder annähernd, etwa in einer Überzelle oder einer geordneten Struktur, streuen die niedrigsten Zonen nur schwach. **Auto** geht dann bis zu der Zone, die den Hauptbeitrag liefert.

ReciPro schätzt für jede Zone den Anteil der Streuung in den Ring, der nach thermischer Dämpfung verbleibt. Dazu mittelt es $\exp(-B G^2/2)$ über den Ring. $G$ ist der Betrag des Streuvektors vom einfallenden Strahl zum Ring (nm⁻¹), $B$ der kleinste isotrope Auslenkungsparameter der besetzten Atomlagen (nm², 1 Å² = 0,01 nm²). ReciPro bildet den Mittelwert für Einfall entlang der Zonenachse und für Einfall am Rand des Konvergenzkegels und verwendet den größeren der beiden Werte. Bei Atomlagen mit anisotropen Auslenkungsparametern tritt $\mathbf G^{\mathsf T}\mathbf B\,\mathbf G$ mit dem Auslenkungstensor $\mathbf B = 8\pi^2\mathbf U$ der Lage an die Stelle von $B G^2$; verwendet wird der größte Mittelwert aller Lagen.

Ein verbleibender Anteil von mindestens 0,2 allein garantiert noch keine Aufnahme in die Basis. Für schwach streuende Zonen setzt ReciPro den Schätzwert herab und berücksichtigt nur Zonen mit einem korrigierten Wert von mindestens 0,2. Trägt eine höhere Zone wesentlich mehr bei als alle vorherigen zusammen, kann ReciPro versuchen, die Schichten bis zu dieser Ordnung einzubeziehen. Erfüllt keine Zone die Kriterien, werden 0 Schichten verwendet. Bei automatischer Wahl erweitert ReciPro die Grenze der elastischen Streuung nach Möglichkeit so weit, dass der Ring enthalten ist. Wäre die Berechnung zu umfangreich oder gibt es für die Zonenachse kein geeignetes Raster der Einfallsrichtungen, greift ReciPro auf 0 Schichten zurück. Für viele Kristalle ergibt sich bei Raumtemperatur 0. Die Auswahl ist empirisch. Variieren Sie für quantitative Vergleiche sowohl die Schichtzahl als auch die Grenze der elastischen Streuung.

### Strahlauswahl bei „Je Richtung“ {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Verwendete Basis** / **Elastische Strahlen im Ring** : Diese Zeilen beschreiben die Strahlbasis des angezeigten STEM-Bildes. Bis zur ersten Berechnung zeigen sie „—“. Die erste Zeile gibt die Anzahl der Strahlen an und, bei Einfall entlang einer Zonenachse, die Anzahl je Laue-Zone mit dem Index *l*: `l=0` ist die Laue-Zone nullter Ordnung, positives *l* die Seite der Ewald-Kugel, auf der der HOLZ-Ring erscheint (z. B. `Verwendete Basis: 305 Strahlen (l=-1/0/1: 92/121/92)`); abseits einer Zonenachse steht stattdessen „abseits der Zonenachse“. Die zweite Zeile gibt an, bei wie vielen elastisch gebeugten Strahlen der Mittelpunkt der Beugungsscheibe im Detektorring liegt und wie viele davon HOLZ-Strahlen sind.

- **HOLZ-Ring** erscheint in einer dritten Zeile, wenn der Strahl entlang einer Zonenachse verläuft und sich ein HOLZ-Ring mit dem Winkelbereich des Detektors überschneidet. Die Zeile nennt den Ring niedrigster Ordnung, der diese Bedingung erfüllt, und die Anzahl seiner in die Berechnung einbezogenen Kandidatenstrahlen (zum Beispiel `HOLZ-Ring 111–114 mrad (l=1): 44 von 228 Strahlen`). Zum Band gehören die Strahlen dieser Schicht mit nicht vernachlässigbarem elastischem Strukturfaktor, die für mindestens eine Einfallsrichtung im Konvergenzkegel die Bragg-Bedingung erfüllen können ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, eine paraxiale Abschätzung); sie treten zwischen den beiden angegebenen Winkeln aus (von der Mitte bis zum Rand des Kegels, für die exakte Zonenachse), sodass die elastische Intensität des Rings nur über sie ins Bild gelangt. Eine Schicht, deren Reflexe alle den Strukturfaktor null haben (etwa *l* = 2 entlang Si [111]), wird übersprungen, obwohl Mehrfachstreuung ihr noch etwas Intensität geben kann; bei großen Elementarzellen wird das Band aus einer Stichprobe geschätzt und mit „~“ markiert. Solange weniger als die Hälfte des Bandes enthalten ist, sind die zweite und dritte Zeile orange. Wiederholen Sie dann die Berechnung mit mehr Strahlen. Aus der Farbe allein lässt sich weder die Genauigkeit noch die Konvergenz beurteilen.

**Strahlzahl und mittlere Intensität**

Beim Standardverfahren bestimmt die geschätzte Bedeutung der Strahlen, wie viele Strahlen aus jeder Laue-Zone einbezogen werden. In Tests bei 200 kV (25 mrad Konvergenz, Detektor 80–200 mrad, Dicke 20–80 nm) war die Abweichung des Bildmittelwerts von einer Referenzrechnung schon klein, bevor die Hälfte des Bandes enthalten war. Für Si [001] (Ring bei 96–99 mrad, 352 Strahlen im Band) betrug die Abweichung 1,5 % bei 300 Strahlen (davon 68 im Band) und 1,0 % bei 600 Strahlen (davon 128 im Band). Für Au [001] (111–114 mrad, 228 Strahlen im Band) waren es 2,9 % bei 300 Strahlen (davon 44 im Band) und 1,1 % bei 600 Strahlen (davon 108 im Band). Für Si [111] (*l* = 3, 126–129 mrad) lag die Abweichung bei 300 Strahlen bei 1,6 %, obwohl kein einziger Strahl aus dem Band enthalten war.

**Auswahl der Strahlen**

HOLZ-Strahlen (*l* ≠ 0) werden paarweise (g, −g) gewählt und kommen nur hinzu, wenn das Paar bedeutend genug ist: Bei 200 kV und 80 Strahlen nimmt Si [001] 24 und Si [111] 36 auf, Au [001] und SrTiO₃ [001] dagegen keinen. Die Basis enthält beide Seiten der nullten Schicht: Die Kandidatenstrahlen werden unter g → −g abgeschlossen, sodass Schicht −l ebenso viele Strahlen hat wie Schicht +l. Jedes Paar wird nach der Summe seiner Bedeutung in erster Ordnung eingestuft, $\min(1, |U_g/Q_g|)$ gemittelt über den Konvergenzkreis, wobei $Q_g$ die Änderung mit der Einfallsrichtung enthält. Diese Rangfolge legt die Anzahl der Strahlen in jeder Laue-Schicht fest. Die nullte Schicht wird dann nach steigendem $|g|$ in ganzen Schalen gefüllt, einschließlich verbotener Reflexe, die durch Mehrfachstreuung innerhalb der nullten Schicht angeregt werden können; die Gesamtzahl kann daher etwas von der angeforderten abweichen. Die Makro-Eigenschaft `STEM.HolzBothSides = false` kehrt zur einseitigen Basis zurück (vorwiegend die Seite der Ewald-Kugel; in Tests ergab sie auch mit vielen Strahlen einen um einige Prozent zu niedrigen TDS), und das experimentelle `STEM.TdsKernel` wählt den Detektorkern der TDS-Berechnung. Sind diese Optionen gesetzt, nennt die erste Zeile sie. Zeigen Sie nach der Berechnung auf die Statusleiste, um den Bereich jeder Schicht in der Ebene abzulesen. Die Makrofunktion `STEM.BasisSummary()` liefert dieselbe Aufschlüsselung.

---

## Einzel-/Serienmodus

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Einzel-/Serienmodus](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Einzelbild** : berechnet ein STEM-Bild bei der aktuellen Dicke.
- **Serienbild** : erzeugt eine Bildserie, bei der die Probendicke oder der Defokus schrittweise variiert wird. Legen Sie die Werte über **Start** / **Schritt** / **Anz** fest oder bearbeiten Sie die Liste darunter direkt.

---

## Bildeigenschaften

![Bildeigenschaften](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Größe (B×H)** : Anzahl der Pixel im gerasterten Bild (Standard 512×512). Bei **Je Richtung** hängen die Lösung des Eigenwertproblems und die Berechnung von $I(Q)$ (Stufen 1–4 in der Statusleiste) nicht davon ab. Die Pixelzahl geht nur in die abschließende Synthese des Realraumbildes aus den $I(Q)$-Koeffizienten ein, deren Aufwand proportional zu Pixelzahl × Anzahl der $Q$-Vektoren ist.
- **Auflösung** : Abtastauflösung (pm/px).

---

## Wellen

![Wellen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Nur bei „Je Richtung“** legen Sie die gewünschte Anzahl der Bloch-Wellen für die Bethe-Methode fest (Standard 80). Bei „Gemeinsame Matrix“ ist das Feld ausgeblendet. Der Aufwand des Eigenwertproblems wächst mit der dritten Potenz dieser Zahl. **Der Standardwert dient einem schnellen Überblick. Prüfen Sie das Ergebnis durch Erhöhen der Strahlzahl.** Die Tabelle zeigt die Abweichung des Bildmittelwerts (TDS und Gesamtintensität, größter Wert über 20–80 nm) von einer Referenzrechnung mit 600–2000 Strahlen, bei 200 kV, 25 mrad Konvergenzhalbwinkel, einem Detektor von 80–200 mrad und $B$ = 0,5 Å². Einzelne Pixel können stärker abweichen (33 % des Bildmaximums für SrTiO₃ mit 80 Strahlen). Die Referenz selbst ist bei Fe₃O₄ auf etwa 1 % unsicher. Die Abweichungen nehmen nicht immer stetig ab. Vergleichen Sie daher mehr als zwei Strahlzahlen. Kristalle mit großen Elementarzellen (z. B. Orthopyroxen) können 1000 oder mehr benötigen. Bei BF- und ABF-Bildern (0–10 und 11–22 mrad) ergaben 300 Strahlen maximale Pixelfehler von 1–2 % für Si und 6–11 % für SrTiO₃, 600 Strahlen 1 % und 2–4 %. Bei EDX-Karten von SrTiO₃ (bis 39 nm Dicke) waren es 3–6 % mit 128 Strahlen und etwa 1 % mit 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

    | Kristall und Richtung | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

---

## Kontrastübertragungsfunktion (STEM) {#ctf-stem}

Das Kontrollkästchen **Kontrastübertragungsfunktion (CTF)** unter **TEM-Bedingungen** öffnet dasselbe CTF-Fenster wie im HRTEM-Modus. Im STEM-Modus bietet es zwei Optionen:

- **Kohärente Abbildung** : stellt $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF und ACTF wie bei HRTEM dar, jedoch wird $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ aus der effektiven Quellgröße gebildet ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), und PCTF / ACTF werden beim Konvergenzwinkel abgeschnitten.
- **Inkohärente Abbildung** : stellt die inkohärente Übertragungsfunktion dar, berechnet durch Integration der Linsenfunktion über den Überlapp zweier sondenformender Blenden (192 × 192 Abtastpunkte der Blende) und Multiplikation mit $\exp(-2\pi^2\sigma_s^2u^2)$.

<!-- screenshot: FormCTF in STEM mode, Incoherent imaging selected -->

---

## STEM-Anzeigeziel (Ergebnisseite) {#stem-display-target}

![STEM-Bild](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Der Anzeigeschalter unten links im Fenster wählt aus, welche Streukomponente des bereits berechneten STEM-Bildes angezeigt wird (umschaltbar ohne Neuberechnung).

| Anzeigeziel | Beschreibung |
|----------------|-------------|
| **Elast.** | Bild nur aus elastischer Streuung |
| **TDS** | Bild nur aus thermisch-diffuser Streuung |
| **Elast. &TDS** | Summe aus elastisch + TDS |
| **EDX** | Karte der charakteristischen Röntgenstrahlung. Die anzuzeigende Linie (z. B. `O-K`) wird in der Combobox darunter gewählt; **EDX gemeinsam** in *Normierung* legt die Kanäle derselben Größe (Schalenkanäle: Vakanzen; Linienserien: Röntgenphotonen) auf einen gemeinsamen Anzeigebereich, sodass das Bild beim Wechsel zwischen ihnen nicht neu skaliert wird |

!!! note
    Alle drei Bilder werden aus dem Realteil der Fourier-Summe rekonstruiert, sodass **Elast. &TDS** exakt die Summe der beiden anderen ist. Bis Version 4.944 wurde stattdessen der Betrag genommen, was diese Identität zerstörte und die dunklen Pixel leicht aufhellte. Siehe [Rekonstruktion eines reellen Bildes](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Pixelwerte"
    **Elast.**, **TDS** und **Elast. &TDS** geben den berechneten Anteil der einfallenden Elektronen an, der den Detektor erreicht. Für einen Detektor, der alle Winkel erfasst, ist der Grenzwert bei Dicke null für **Elast.** und **Elast. &TDS** gleich 1, für **TDS** gleich 0. Negative Werte werden auf 0 gesetzt (siehe [Genauigkeit und Grenzen](#method-accuracy)). Diese Werte werden in die TIFF-Datei geschrieben, wenn **Min** und **Max** unter *Normierung* sowie **Gauß-Unschärfe (FWHM)** unter *Anpassen* deaktiviert sind. Die Makrofunktion `STEM.GetImageValues()` liefert dieselben Werte. Bis einschließlich Version 4.956 wurde durch (div/2)² statt durch die Zahl der Einfallsrichtungen (auf dem ausgerichteten Gitter: die Summe ihrer Gewichte) geteilt. Dabei ist div die Zahl der Sondenrichtungen entlang einer Gitterseite (`Gitter: div²` unter **Winkelauflösung**). Die Werte waren dadurch etwa 2,7-mal größer, wobei der Faktor geringfügig von div abhing. Die angezeigten Bilder bleiben unverändert. Auf dem quadratischen Gitter schließt der Detektorbereich den Innenwinkel ein und den Außenwinkel aus, auf dem ausgerichteten Gitter zählen Strahlen am Rand nach ihrer Fläche. In beiden Fällen zählen benachbarte Ringdetektoren einen elastischen Strahl auf ihrer gemeinsamen Grenze nur einmal.

---

## STEM-EDX-Elementverteilungen {#stem-edx}

![STEM-EDX-Elementverteilungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Aktivieren Sie **EDX-Karten berechnen**, um zusätzlich zum STEM-Bild Verteilungskarten der charakteristischen Röntgenstrahlung zu berechnen. Die Signale der elastischen Streuung, der TDS und der EDX stammen aus demselben STEM-Lauf. Unter [STEM-Bild](#stem-display-target) können Sie anschließend ohne Neuberechnung zwischen ihnen wechseln.

Es gibt keine Elementauswahl. Ist das Kontrollkästchen aktiviert, wird **jeder Element-/Schalen-Kanal berechnet, der für diesen Kristall bei dieser Beschleunigungsspannung berechenbar ist**, und die Zeile unter dem Kontrollkästchen listet sie auf (z. B. `3 Karte(n): O-K, Mg-K, Al-K`). Ein Kanal ist verfügbar, wenn die Beschleunigungsspannung im Bereich 30–400 kV liegt (dem Bereich der mitgelieferten Tabelle), die Ionisationskante darunter liegt und die Schale von den mitgelieferten Daten abgedeckt wird — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); die L- und M-Kanäle summieren die jeweils vorhandenen Unterschalen. Die mitgelieferte Tabelle enthält für jeden Kanal voll relativistische Ionisations-Formfaktoren bis zu einem Streuvektor von 16 Å⁻¹, bei niedriger Beschleunigungsspannung auch weniger weit. Es wird nichts extrapoliert: Wo die Rechnung einen größeren Streuvektor braucht, als eine Tabellenzeile abdeckt, wird der Formfaktor auf null gesetzt und der Kanal in der EDX-Combobox mit ⚠ markiert. Ist kein Kanal verfügbar, wird der Lauf mit einer erklärenden Meldung abgelehnt, statt eine leere Karte zu erzeugen.

Bei „Gemeinsame Matrix“ finden Sie in den *Simulationseinstellungen* unter *STEM-Optionen* die Anzahl der Einfallsrichtungen der Sonde und ihren Winkelabstand. Unter **Winkelauflösung** steht dann zum Beispiel `13.289 Einfallsrichtungen, Schritt 0,388 mrad`.

Bei „Je Richtung“ stehen an derselben Stelle die Anzahl der Einfallsrichtungen und ihre Schrittweite, wenn alle Reflexe einschließlich der HOLZ-Reflexe auf dem ausgerichteten Gitter liegen können. Andernfalls steht dort die Unterteilung des quadratischen Gitters und, wenn **EDX-Karten berechnen** aktiviert ist, zusätzlich die empfohlene Unterteilung, zum Beispiel `Gitter: 132² (empfohlen: ≥48²)`. **Winkelauflösung** und Konvergenzwinkel bestimmen das Gitter (siehe [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Bei gröberer Unterteilung kann die Abweichung von der hermiteschen Symmetrie bei ±q die Toleranz überschreiten und zum Abbruch der Berechnung führen. Deshalb erscheint der Wert dann in Orange und ReciPro bittet vor dem Start um Bestätigung.

!!! warning "Was die Werte bedeuten"
    Für einen Schalenkanal (K, L, M) zeigt die Karte die **Zahl der pro einfallendem Elektron erzeugten Innerschalen-Vakanzen**; eine Fluoreszenzausbeute wird nicht angewandt. Für eine Linienserie (Kα, Kβ, Lα, Lβ, Mα), die berechnet wird, wenn **Linienserien (Kα, Lα…)** aktiviert ist, zeigt sie die **Zahl der pro einfallendem Elektron erzeugten Röntgenphotonen**, in alle Richtungen und vor der Detektion: Fluoreszenzausbeute, Coster-Kronig- und Strahlungskaskaden sowie Linienverzweigung (xraylib 4.2.1) sind berücksichtigt, die Auger-Kaskade nicht. Beides sind Modellgrößen, keine vorhergesagten Röntgenzählraten: Selbstabsorption in der Probe, Raumwinkel des Detektors und Detektoreffizienz werden **nicht** berücksichtigt. Verwenden Sie die Karten für die räumliche Verteilung und zum Vergleich von Dicke oder Orientierung, nicht zur absoluten Quantifizierung.

### Detektorparameter (reserviert)

**Selbstabsorption**, **Take-off-Winkel** und **Detektor** sind bereits angelegt, aber deaktiviert: Sie gehören zu dem Detektormodell, das noch nicht implementiert ist. Sie werden angezeigt, damit sich das Panel nicht verschiebt, wenn das Modell hinzukommt. Ihre spätere Wirkung unterscheidet sich grundsätzlich:

| Faktor | Pixel-zu-Pixel-Kontrast innerhalb einer Karte | Verhältnis zwischen Elementkarten |
|---|---|---|
| Selbstabsorption (Take-off-Winkel) | **ändert ihn** | **ändert es** |
| Detektorfenster / Totschicht / Effizienz | kein Einfluss | **ändert es stark** |
| Raumwinkel des Detektors, Strahlstrom, Verweilzeit | kein Einfluss | kein Einfluss |

Die letzte Zeile ist der Grund, warum ReciPro Strahlstrom und Verweilzeit gar nicht erst anbietet: Sie multiplizieren jedes Pixel jeder Karte mit derselben Zahl, kürzen sich in jedem Verhältnis heraus und sind nach der Anzeigenormierung unsichtbar.

### Genauigkeit und Aufwand {#edx-accuracy}

ReciPro berechnet die EDX-Karten im selben Durchlauf und mit derselben [Methode](#calculation-methods) wie das STEM-Bild. Beide Methoden bestimmen für jede Tiefe, wie stark die elastisch gestreuten Wellen die inneren Schalen ionisieren, und integrieren diesen Beitrag über die Probendicke. Die Ionisation durch thermisch diffus gestreute Elektronen wird als $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$ addiert. Dabei ist $C(\mathbf R,z)$ der Anteil der Elektronen, die bei der Sondenposition $\mathbf R$ bis zur Tiefe $z$ nicht thermisch diffus gestreut wurden, und $\mu_{00}$ die über die Elementarzelle gemittelte Ionisation pro Tiefeneinheit. Dabei wird angenommen, dass sich die gestreuten Elektronen gleichmäßig über die Elementarzelle verteilen. Tatsächlich bleibt ein Teil von ihnen in der Nähe der Atomsäulen, sodass die Intensitäten bei dicken Proben mit schweren Elementen weiterhin zu niedrig sind (siehe [Vergleich mit py_multislice](#py-multislice)). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

**Gemeinsame Matrix**

- Die Ionisation innerer Schalen findet vor allem in unmittelbarer Nähe der Atomkerne statt. Daher beeinflussen auch unter großen Winkeln gestreute Wellen die EDX-Intensität. Je schwächer die thermischen Schwingungen, desto stärker ist dieser Einfluss. Steht **Grenze elast. Streuung** auf **Auto**, erhöht ReciPro deshalb den üblichen Grenzwert. Maßgeblich ist der kleinste $B$-Wert der besetzten Atomlagen (bei anisotropen Auslenkungen der kleinste Hauptwert in der Ebene senkrecht zum Strahl). Die letzte Spalte zeigt Beispiele für die Abweichung der mittleren Intensität von einer Rechnung mit noch höherer Grenze (Einstrahlung entlang [001], 200 kV, α = 25 mrad, 5–30 nm, **HOLZ-Schichten** fest auf 0). Die Abweichung hängt vom Element, von der Schale, der Probendicke und den Beleuchtungsbedingungen ab. Bei einzelnen Pixeln kann sie größer sein als beim Mittelwert.

    | Kleinstes $B$ | Erhöhung für EDX | Typische Grenze bei 200 kV und α = 25 mrad | Abweichung der mittleren Intensität (Signal, Referenzradius) |
    |---|---|---|---|
    | mindestens 0,3 Å² | 10 nm⁻¹ | etwa 100 mrad (40 nm⁻¹) | Bei $B$ = 0,5 Å² beträgt sie 0,2 % (SrTiO₃, Sr-K, 50 nm⁻¹) und 0,7 % (Au-L, 65 nm⁻¹) |
    | größer als 0 und kleiner als 0,3 Å² | 20 nm⁻¹ | etwa 126 mrad (50 nm⁻¹) | Bei $B$ = 0,2 Å² beträgt sie 0,3 % (SrTiO₃, Sr-K, 80 nm⁻¹) und 0,8 % (Au-L, 80 nm⁻¹) |
    | 0 (keine thermischen Schwingungen) | 30 nm⁻¹ | etwa 151 mrad (60 nm⁻¹) | 2,4 % (SrTiO₃, Sr-K, 90 nm⁻¹) |

- Bei $B$ = 0 konvergieren die EDX-Intensitäten langsam. Für Au [001] bei 200 kV und α = 25 mrad wählte **Auto** 1 HOLZ-Schicht und eine Grenze von etwa 151 mrad (60 nm⁻¹). Wir verglichen die Au-L- und Au-M-Karten für 5 und 20 nm Probendicke mit Referenzkarten für 3 HOLZ-Schichten und etwa 228 mrad (90 nm⁻¹). Mit **Auto** waren die mittleren Intensitäten um 9,1–24,5 % höher. Die größte absolute Differenz zwischen entsprechenden Pixeln betrug je nach Karte 29,1–64,4 % der maximalen Intensität der jeweiligen Referenzkarte. Geben Sie vor der Berechnung von EDX-Karten realistische $B$-Werte für die Atome ein.
- Auch HOLZ-Reflexe beeinflussen die EDX-Intensität, besonders bei schwachen thermischen Schwingungen. Für SrTiO₃ [001] mit $B$ = 0 bei 20 nm Dicke (200 kV, α = 25 mrad, Grenze etwa 151 mrad) war die mittlere Sr-K-Intensität mit 0 Schichten um etwa 35 % höher als mit 1 Schicht. Lassen Sie **HOLZ-Schichten** für Routineberechnungen auf **Auto**. Prüfen Sie für quantitative EDX-Analysen die automatisch gewählten Einstellungen. Variieren Sie die Zahl der HOLZ-Schichten und die Grenze der elastischen Streuung getrennt, um die Konvergenz zu prüfen.
- Reicht der Arbeitsspeicher nicht aus oder würden die Matrizen zu groß, prüft ReciPro bei automatischer Auswahl schrittweise kleinere Grenzwerte in Abständen von 10 nm⁻¹. Der Tooltip der Statusleiste nennt die Gründe. Im Berechnungsprotokoll (Makro `STEM.RunInfo()`, gespeicherte TIFF-Dateien) steht, welcher Grenzwert verwendet wurde und warum der nächsthöhere nicht infrage kam. Bei der für Rechnungen ohne EDX üblichen Grenze kann der Fehler der mittleren EDX-Intensität bei manchen Kristallen mehr als 10 % betragen.
- Dieselbe Grenze gilt auch für das gleichzeitig berechnete STEM-Bild. Bei einer Grenze von etwa 75 mrad enthält das Bild eines Detektors mit einem Winkelbereich von 80–250 mrad nur TDS. Steigt die Grenze durch die Berechnung der EDX-Karten auf etwa 100 mrad, kommt die elastische Streuung zwischen 80 und 100 mrad hinzu. Wenn Sie STEM-Bilder mit und ohne EDX vergleichen, wählen Sie für **Methode**, **HOLZ-Schichten**, **Grenze elast. Streuung** und **Winkelauflösung** jeweils dieselben festen Einstellungen. Mit EDX kann **Auto** andere Einstellungen wählen.
- ReciPro mittelt die Verteilung der Ionisationswahrscheinlichkeit in Strahlrichtung über eine Gitterperiode. Damit wird der Zusammenhang zwischen der Lage eines Atoms in Strahlrichtung und der Stärke der Elektronenwelle in dieser Tiefe nur teilweise erfasst. Zum Vergleich wurde die Verteilung in Strahlrichtung mit mehr Fourier-Komponenten beschrieben. Gegenüber dieser Rechnung wichen die mittleren Intensitäten für Sr-K in SrTiO₃ [001] um etwa 1–2 % ab, für Sr-L in Sr₂TiO₄ [001] mit einer Periode von 1,26 nm um höchstens etwa 1 %. Ist die Periode lang und liegen die schweren Atome nur in einem Teil davon, fällt die Abweichung größer aus. Bei einer Teststruktur mit nur einer Pb-Schicht pro Periode von 1,56 nm betrug sie für Pb-L etwa 8–12 %. Jeder Wert ist ein Mittelwert über vier Bilder. Die Probendicke nahm dabei ausgehend von 5 oder 30 nm von Bild zu Bild um eine Viertelperiode zu. Bei einer einzelnen Dicke oder an einer einzelnen Atomsäule kann die Abweichung größer sein. Ist die Wiederholungsperiode der Elementarzelle in Strahlrichtung länger als 1 nm, erscheint im Tooltip der Statusleiste ein Hinweis.

**Je Richtung**

- Ist die unter **Wellen** eingestellte Zahl zu klein, kann die Rechnung die Ionisation innerer Schalen in Kernnähe unterschätzen. EDX-Karten erfordern mehr gebeugte Wellen als das STEM-Bild. Für SrTiO₃ [001] mit $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm) lag die mittlere Ti-K-Intensität bei 80 Strahlen um etwa 20 % und bei 160 Strahlen um etwa 10 % unter dem Wert für „Gemeinsame Matrix“. Für O-K lag sie um etwa 6 % bzw. 2 % darunter. Die Abweichung hängt vom Element, von der Schale und der Probendicke ab. Verwenden Sie diese Werte daher nicht als Korrekturfaktoren. Erhöhen Sie die Zahl der gebeugten Wellen, bis sich die Intensitäten nicht mehr ändern.
- **Schichtdicke (TDS)** gibt die Schrittweite für die Integration über die Tiefe vor. Der Integrationsfehler wächst ungefähr proportional zur **Schichtdicke (TDS)**. Bei 1 nm betrug er etwa 2–3 %, bei 2 nm 4–8 % und bei 4 nm 12–23 % (bezogen auf das Intensitätsmaximum, SrTiO₃ bei 39 nm Probendicke). Bei halber Schichtdicke ist der Fehler etwa halb so groß und der Rechenaufwand für die Tiefenintegration etwa doppelt so hoch. Bei „Gemeinsame Matrix“ wählt ReciPro die Schrittweite selbst.

Bei „Je Richtung“ auf dem quadratischen Gitter kann die Aberrationsphase über das Richtungsgitter der Sonde rasch oszillieren, etwa bei Cs = 1 mm mit Scherzer-Defokus und α = 25 mrad. Selbst bei einem feinen Gitter kann ReciPro die STEM-EDX-Berechnung dann mit der Fehlermeldung *non-Hermitian residual* abbrechen. Das verhindert Abtastartefakte von einigen Prozent in der Karte. Verkleinern Sie den Wert für **Winkelauflösung** deutlich und nehmen Sie die längere Rechenzeit in Kauf. Der Mittelwert einer EDX-Karte über eine vollständige Gitterperiode ist theoretisch unabhängig von den Aberrationen. Die Intensitäten einzelner Atomsäulen und der Mittelwert über ein begrenztes Bildfeld hängen dagegen von den Aberrationen ab. Auf dem am reziproken Gitter ausgerichteten Gitter (siehe **Winkelauflösung**) wird nicht interpoliert, daher tritt dieser Fehler dort normalerweise nicht auf. Ist die Schrittweite für die Sonde zu grob, ist die Karte dennoch falsch (siehe die wiederholte Sonde unter [Genauigkeit und Grenzen](#method-accuracy)). Prüfen Sie deshalb, ob ein kleinerer Wert für **Winkelauflösung** dasselbe Ergebnis liefert.

Bei beiden Methoden setzt ReciPro negative Pixelwerte der EDX-Karte auf 0. In der Statusleiste erscheint eine Warnung, wenn der Betrag des kleinsten negativen Pixelwerts 5 % der maximalen Intensität übersteigt oder wenn die Korrektur die mittlere Intensität um mehr als 1 % des korrigierten Mittelwerts erhöht. Der Tooltip zeigt die Einzelheiten für jeden betroffenen Kanal.

---

## Rechenaufwand

Die STEM-Simulation ist rechenaufwendig, daher sollten die folgenden Parameter angemessen gewählt werden.

| Faktor | Auswirkung |
|--------|--------|
| **Konvergenzwinkel** | Größer → mehr Überlappung der CBED-Scheiben → höherer Aufwand |
| **Wellen** („Je Richtung“) | Der Aufwand für die Lösung des Eigenwertproblems wächst mit der dritten Potenz der Strahlzahl (N³) |
| **Grenze elast. Streuung** („Gemeinsame Matrix“) | Die Matrixdimension wächst quadratisch mit dem Grenzwinkel. Rechenzeit und Speicherbedarf nehmen ebenfalls zu. |
| **HOLZ-Schichten** („Gemeinsame Matrix“) | Mit 1 Schicht dauerte die Berechnung in unseren Tests 2–11-mal so lange wie mit 0 Schichten. |
| **Dicke** („Gemeinsame Matrix“) | Mit der Probendicke nehmen die Strecke, über die sich die Wellen ausbreiten, und die Rechenzeit zu. |
| **Winkelauflösung** | Bei kleinerer Winkelschrittweite wächst die Zahl der Einfallsrichtungen näherungsweise mit dem Kehrwert des Quadrats der Schrittweite. Die Auswirkung auf die Rechenzeit hängt von der Methode ab. |
| **Größe (B×H)** (Bildpixel) | Bei **Je Richtung** hängt nur die abschließende Realraumsynthese (Pixel × Anzahl der $Q$-Vektoren) davon ab. Die Stufen 1–4 sind unabhängig von der Pixelzahl. |

---

## Bedeutung des Temperaturfaktors

Geben Sie für die thermisch diffuse Streuung in HAADF-STEM für jede Atomlage geeignete Auslenkungsparameter an (isotropes B oder anisotrope Parameter). Sie bestimmen den Debye-Waller-Faktor. Verwenden Sie bekannte Werte, etwa aus der Literatur. Ist der Wert unbekannt, eignet sich $B \approx 0.5\ \text{Å}^2$ für eine Proberechnung. Lagen mit einer Auslenkung von null tragen nicht zur TDS bei. Gilt das für alle Lagen, ist die TDS-Intensität null und das HAADF-Bild wird nicht korrekt berechnet. Dann erscheint in den STEM-Optionen die orangefarbene Meldung **Keine wirksamen atomaren Auslenkungsparameter: Rechnung ohne thermische Schwingung (TDS = 0). Dunkelfeldbilder können viel schwächer sein als im Experiment.** Die Berechnung ist weiterhin möglich. Die Meldung verschwindet bereits, sobald mindestens eine Lage mit einem Besetzungsgrad ungleich null einen wirksamen positiven Auslenkungsparameter hat. Prüfen Sie daher alle Lagen selbst.

Wie das TDS-Signal berechnet wird, hängt von der [Methode](#calculation-methods) ab. Bei „Gemeinsame Matrix“ gehen standardmäßig die Impulse der beiden interferierenden Wellen einzeln in die Berechnung ein. „Je Richtung“ verwendet standardmäßig eine lokale Näherung für den Detektorkern. Sie ist bei engen Detektorwinkelbereichen, schweren Elementen und niedrigen Beschleunigungsspannungen weniger genau. Keine der beiden Methoden berechnet die Beugung nach der diffusen Streuung. Lesen Sie vor der Auswertung absoluter Intensitäten den Abschnitt [Genauigkeit und Grenzen](#method-accuracy).

| Detektor | Bereich | Hauptbeitrag |
|----------|-------|-------------------|
| BF, ABF | Innerhalb des Konvergenzwinkels | Elastisch |
| LAADF, HAADF | Außerhalb des Konvergenzwinkels | Inelastisch (TDS) |

---

## Vergleich mit Dr. Probe

Die STEM-Simulationen von ReciPro stimmten im Vergleich mit der verbreiteten Dr. Probe GUI (v1.10) gut überein. Die folgende Abbildung vergleicht die beiden für BF-, ABF-, LAADF- und HAADF-Detektoren über eine Dickenserie (2,96–60,05 nm), sowohl aberrationsfrei (links) als auch mit Cs = 0,2 mm, Defokus = −25,9 nm (rechts). Die beiden Programme stimmen über alle Detektortypen und Dicken hinweg überein. Der Vergleich wurde mit ReciPro v4.854 durchgeführt, vor späteren Änderungen an der Strahlbasis und der Normierung sowie vor Einführung der Methode **Gemeinsame Matrix**. Einen Vergleich dieser Methode mit einem anderen Programm finden Sie unter [Genauigkeit und Grenzen](#method-accuracy).

![STEM-Simulationsvergleich: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Ein ausführlicherer Bericht ist als PDF verfügbar: [Vergleich von STEM-Simulationen durch Dr.-Probe-GUI (v1.10) und ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Vergleich mit py_multislice {#py-multislice}

Die STEM-EDX-Karten von ReciPro wurden außerdem gegen [py_multislice](https://github.com/HamishGBrown/py_multislice) geprüft, einen unabhängigen Multislice-/Frozen-Phonon-Code. Die Abbildung vergleicht O-K-, Ti-K- und Sr-L-Karten von SrTiO₃ [001] bei 200 kV über eine Dickenserie (3,91–62,48 nm), aberrationsfrei (links) und mit Cs = 0,2 mm, Defokus = −25,9 nm (rechts). Die ReciPro-Karten wurden mit der Methode „Je Richtung“ in Version 4.945 berechnet.

![STEM-EDX-Simulationsvergleich: py_multislice vs. ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Die normierten Kartenformen stimmen im dünnen Grenzfall für Ti-K und Sr-L auf 1–2 % überein. Die **Summen** unterscheiden sich um ±10–17 %, weil beide Codes ihre Ionisationsquerschnitte aus verschiedenen Quellen beziehen (Bote–Salvat in ReciPro, Allen-Gruppen-Tabellen in py_multislice). In diesen Abbildungen (v4.945) fällt das Verhältnis ReciPro / py_multislice zudem mit der Dicke, weil diese Version die Ionisation durch thermisch gestreute Elektronen nicht berücksichtigte. Versionen nach v4.957 addieren sie als gleichmäßigen Beitrag. Ohne Aberrationen und mit „Gemeinsame Matrix“ ändert sich das Verhältnis der Summen zwischen 3,91 und 62,48 nm dadurch von 1,09–0,90 auf 1,10–1,06 für O-K, von 0,94–0,71 auf 0,95–0,80 für Ti-K und von 0,93–0,69 auf 0,94–0,82 für Sr-L. Die Übereinstimmung des Verhältnisses Ti-K / O-K wird etwas schlechter (bei 62,48 nm das 0,75-Fache statt des 0,78-Fachen des Verhältnisses von py_multislice), weil die Elektronen, die in der Nähe der Ti-Säulen bleiben, nicht beschrieben werden. Für Au [001] bei 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²) erreicht Au-L das 0,71-Fache einer Frozen-Phonon-Rechnung (0,51 ohne diesen Beitrag). <!-- 261222Cl 変更: 熱散漫散乱を受けた電子による一様な寄与を足した -->

Der vollständige Bericht mit den quantitativen Kurven und der Ortsfrequenzanalyse steht als PDF bereit: [Vergleich von STEM-EDX-Simulationen mit py_multislice und ReciPro (v4.945, Ionisationsdatensatz v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Siehe auch

- [HRTEM/STEM-Simulator (Übersicht)](index.md)
- [HRTEM-Simulation](1-hrtem-simulation.md)
- [Potential-Simulation](3-potential-simulation.md)
- [Anhang A3.4 — STEM-Berechnung](../appendix/a3-bloch-wave/stem.md)
