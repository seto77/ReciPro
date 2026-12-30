# STEM-Simulation

Die **STEM-Simulation (Scanning Transmission Electron Microscopy)** berechnet Bilder der Raster-Transmissionselektronenmikroskopie.

![Simulator im STEM-Modus](../../assets/cap-de-auto/FormImageSimulator-stem.png)

> Für die Steuerelemente links (Ergebnisanzeige, Helligkeit und Normierung) siehe die [Übersichtsseite](index.md#display-settings).

!!! tip "Für die erste Rechnung"
    1. Wählen Sie im Hauptfenster Kristall und Einstrahlrichtung und wechseln Sie zu **STEM**.
    2. Legen Sie Beschleunigungsspannung, Konvergenzhalbwinkel, inneren und äußeren Detektorwinkel sowie Probendicke fest.
    3. Belassen Sie **Methode** und **Winkelauflösung** auf **Auto**. Für EDX aktivieren Sie **EDX-Karten berechnen**.
    4. Prüfen Sie die geplante Methode in der Zeile unter den Einstellungen zur Methode und klicken Sie auf **Simulieren**.
    5. Prüfen Sie unter den Eingabefeldern die verwendeten Einstellungen und in der Statusleiste die Hinweise. Prüfen Sie vor einem Intensitätsvergleich die Konvergenz wie unter [Genauigkeit und Grenzen](#method-accuracy) beschrieben.

---

## Übersicht

Ein konvergenter Elektronenstrahl wird über die Probe gerastert, und die transmittierten und gestreuten Elektronen werden an jeder Rasterposition von Ringdetektoren erfasst.

### Berechnungsablauf

1. Mit der dynamischen Beugungstheorie wird berechnet, wie sich die Elektronenwellen für die Einfallsrichtungen der konvergenten Sonde durch den Kristall ausbreiten ([Berechnungsmethoden](#calculation-methods)).
2. Die gestreute Intensität wird über den Winkelbereich des Detektors integriert.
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

> **Typische Detektoreinstellungen** (aus dem Rechtsklick-Menü der STEM-Optionen verfügbar; die Werte gelten für einen Konvergenzhalbwinkel α von etwa 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)
>
> Diese Voreinstellungen setzen nur die Detektorwinkel, nicht α. ABF (12–24 mrad) liegt nur dann innerhalb der Hellfeldscheibe, wenn α 24 mrad oder mehr beträgt, wie bei einer aberrationskorrigierten Sonde (Cs ≈ 0). Wird α beim Standardwert Cs = 1 mm vergrößert, wird die Sonde auch im Experiment breit; siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha).

---

## Probenparameter

![Probenparameter](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Dicke** – Probendicke (nm). Dieser Wert bleibt nur dann unberücksichtigt, wenn im Modus **Serienbild** die Option **Dicke (nm)** aktiviert ist.

---

## TEM-Bedingungen

![TEM-Bedingungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

| Parameter | Beschreibung | Standard / typisch |
|-----------|-------------|-------------------|
| **Beschl.-Spannung** | Beschleunigungsspannung (kV). Die relativistisch korrigierte Elektronenwellenlänge wird daneben angezeigt | 200 kV |
| **Defokus Δf** | Defokus der Objektivlinse (sondenformenden Linse) (nm) | −57.8 nm |
| **Cs** | Sphärischer Aberrationskoeffizient (mm). Beeinflusst die Sondengröße | 0.5–1.0 mm |
| **Cc** | Chromatischer Aberrationskoeffizient (mm) | 1.0–2.0 mm |
| **ΔV** | Halbwertsbreite der Energiebreite der Elektronen (eV) | 0.5–2.0 eV |

> **β (Beleuchtungs-Halbwinkel) ist im STEM-Modus deaktiviert**, weil der Konvergenzwinkel α seine Rolle übernimmt. Die Aberrationsfunktion $\chi$, das Vorzeichen von Δf (negativ = Unterfokus) und das Rechtsklickmenü von **TEM-Bedingungen** (Aberrationen auf null, Scherzer-Defokus, Mikroskop-Voreinstellungen) sind dieselben wie bei der [HRTEM-Simulation](1-hrtem-simulation.md#tem-conditions).

---

## STEM-Optionen (optisch)

![STEM-Optionen (optisch)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.png)

Legen Sie die Geometrie der konvergenten Sonde und des Ringdetektors fest. Jeder Winkel wird rechts auch als Radius im reziproken Raum $\sin\theta/\lambda$ (nm⁻¹) umgerechnet angezeigt.

| Parameter | Beschreibung | Standard / typisch |
|-----------|-------------|-------------------|
| **Konv.-Halbwinkel α** | Halbwinkel der konvergenten Sonde (mrad). Bei kleinen Aberrationen ergibt ein größerer Winkel eine feinere Sonde. Eine Winkeländerung verändert auch den Beugungskontrast. Siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha) | 10 mrad (Standard); etwa 10 mrad ohne Aberrationskorrektor (Cs ≈ 1 mm), 20–30 mrad mit Korrektor |
| **Ringdetektor — Innen** | Innerer Erfassungs-Halbwinkel des Ringdetektors (mrad). Signal innerhalb dieses Winkels wird ausgeschlossen | 80 (Standard, HAADF); BF: 0 |
| **Ringdetektor — Außen** | Äußerer Erfassungshalbwinkel des Ringdetektors (mrad). Signale bei diesem und bei größeren Winkeln bleiben unberücksichtigt | 250 (Standard, HAADF); BF: 5 |
| **Effektive Quellgröße (FWHM)** | Effektive Größe der Elektronenquelle (pm). Jedes Bild der elastischen Streuung, der TDS und der EDX-Verteilung wird mit einer Gaußfunktion dieser Halbwertsbreite gefaltet, auch wenn diese kleiner als ein Pixel ist. Größere Werte machen das Bild unschärfer und verringern den Kontrast feiner Details | 20 pm (Standard) |

Die Detektorwinkel gelten nur für die Bilder Elast. / TDS / Elast. &TDS, nicht für STEM-EDX-Karten. Die Standardwerte gelten nur beim ersten Start; danach werden die zuletzt verwendeten Werte wiederhergestellt. Am Mikroskop ändern sich Innen- und Außenwinkel eines Ringdetektors beide mit der Kameralänge, und ihr Verhältnis ist durch den Detektor festgelegt. Geben Sie das Winkelpaar für die im Experiment verwendete Kameralänge ein.

### Empfohlener Konvergenzhalbwinkel {#recommended-alpha}

Cs ist eine Eigenschaft der Objektivlinse und lässt sich im Experiment nicht ändern, der Konvergenzhalbwinkel α dagegen lässt sich wählen (mit der Kondensorblende und den Linseneinstellungen). Ab einem bestimmten α weitet die sphärische Aberration die Sonde auf. Üblich ist die STEM-Scherzer-Bedingung (Kirkland), die für gegebenes Cs und gegebene Wellenlänge λ die feinste Sonde ergibt:

$$\alpha_\mathrm{opt} = \left(\frac{4\lambda}{C_s}\right)^{1/4},\qquad \Delta f_\mathrm{opt} = -\sqrt{1.5\,C_s\lambda}$$

| Cs (mm) | 80 kV | 120 kV | 200 kV | 300 kV |
|---|---|---|---|---|
| 0,5 | 13,5 / −56 | 12,8 / −50 | 11,9 / −43 | 11,2 / −38 |
| 1,0 | 11,4 / −79 | 10,8 / −71 | 10,0 / −61 | 9,4 / −54 |
| 1,2 | 10,9 / −87 | 10,3 / −78 | 9,6 / −67 | 9,0 / −60 |
| 2,0 | 9,6 / −112 | 9,0 / −100 | 8,4 / −87 | 7,9 / −77 |

Jede Zelle nennt α_opt (mrad) / Δf_opt (nm; negativ: Unterfokus).

- Unter diesen Bedingungen verhindert auch bei „Je Richtung“ die automatische **Winkelauflösung** (0,4 mrad) bis zu einer Dicke von etwa 200 nm oder mehr, dass sich die wiederholten Sonden überlappen (siehe [Genauigkeit und Grenzen](#method-accuracy)). Der Standarddefokus −57,8 nm ist der HRTEM-Scherzer-Defokus (200 kV, Cs = 1 mm) und liegt nahe an Δf_opt.
- Ein größeres α braucht eine feinere Winkelauflösung. Bei **Auto** in „Gemeinsame Matrix“ wird die Schrittweite mit der Verbreiterung der Sonde feiner.
- Mit Aberrationskorrektor (Cs von wenigen µm oder weniger) ergibt die Formel 50 mrad oder mehr; in der Praxis begrenzen jedoch höhere Aberrationen (etwa C5), die ReciPro nicht berücksichtigt, α auf etwa 20–30 mrad. Bei Cs ≈ 0 weitet sich die Sonde vor allem über die Dicke auf ($R \approx t\alpha$); bei 200 kV und α = 25 mrad genügen auch die 0,4 mrad von „Je Richtung“ bis etwa 120 nm.
- Das beste α hängt auch von der Quellengröße, der chromatischen Aberration und dem Zweck ab; für ABF muss α zum Beispiel mindestens so groß wie der äußere Detektorwinkel sein.

---

## STEM-Optionen (Simulation)

![STEM-Optionen (Simulation)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Methode** : **Auto** (Standard), **Gemeinsame Matrix** oder **Je Richtung** (siehe [Berechnungsmethoden](#calculation-methods)). **Auto** verwendet „Gemeinsame Matrix“, außer wenn ein Makro eine Option gesetzt hat, die es nur bei „Je Richtung“ gibt (etwa `STEM.HolzBothSides` oder `STEM.TdsKernel`). Die Zeile darunter zeigt die Methode für die aktuellen Bedingungen. Felder, die diese Methode nicht verwendet, werden ausgeblendet.
- **Winkelauflösung** : Schrittweite zwischen den Einfallsrichtungen der Sonde (mrad). Wählen Sie **Auto** (Standard) oder geben Sie einen Wert ein.
    - **Auto** : „Gemeinsame Matrix“ bestimmt die Schrittweiten aus den Linsenaberrationen, der Probendicke und dem Kristall. Das Feld zeigt „—“; nach der Berechnung steht in der Zeile **Berechnet** die grobe Schrittweite, mit der die Wellen im Kristall berechnet wurden (zur groben Schrittweite und zur Interpolation siehe [Anhang A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix)). „Je Richtung“ verwendet 0,4 mrad oder bei kleinem Konvergenzhalbwinkel eine feinere Schrittweite.
    - **Fester Wert** : Deaktivieren Sie **Auto**, um die Schrittweite einzugeben. Kleinere Werte tasten die Sonde feiner ab, die Berechnung dauert aber länger. „Gemeinsame Matrix“ unterteilt die reziproken Gittervektoren in gleich große Schritte, die diesen Wert nicht überschreiten, und berechnet alle Richtungen ohne Interpolation. Die Zeile unter dem Feld zeigt die Anzahl der Richtungen und die Schrittweite (zum Beispiel `12,597 Einfallsrichtungen, Schritt 0.399 mrad`).
    - Verwendet „Je Richtung“ das quadratische Gitter (siehe die Tabelle unter [Berechnungsmethoden](#calculation-methods)), zeigt die Zeile unter dem Feld dessen Unterteilung (zum Beispiel `Gitter: 132²`). Die Formel und die gemessene Konvergenz finden Sie unter [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Schichtdicke (TDS)** (nur „Je Richtung“) : Schichtdicke der Probe (nm, Standard 1, Bereich 0,1–10), die bei der Berechnung der TDS-Intensität (thermisch-diffus, inelastisch) verwendet wird. Kleinere Werte verfeinern die Integration über die Tiefe, brauchen aber länger.
- **Berechnet** (bei „Je Richtung“ **Verwendete Basis**) : die Bedingungen, mit denen das angezeigte Bild berechnet wurde. Bei „Gemeinsame Matrix“ mit automatischer Winkelauflösung nennt diese Zeile, für wie viele Einfallsrichtungen die Wellen im Kristall tatsächlich berechnet wurden, und deren Abstand, zum Beispiel `Berechnet: 517 Richtungen, Abstand 2.19 mrad`. Eine orangefarbene Zeile `Schwingung auf B = 20 Å² begrenzt` nennt Atome mit zu großen Auslenkungsparametern (siehe [Genauigkeit und Grenzen](#method-accuracy)). Für „Je Richtung“ siehe [Strahlauswahl bei „Je Richtung“](#per-direction-basis). Einzelheiten erhalten Sie, wenn Sie mit der Maus auf die Statusleiste zeigen oder `STEM.BasisSummary()` aufrufen.

---

## Berechnungsmethoden {#calculation-methods}

| | Gemeinsame Matrix | Je Richtung |
|---|---|---|
| Lösungsweg | Der Kristall wird in Atomschichten zerlegt, die die Wellen nacheinander durchlaufen. Viele Einfallsrichtungen teilen sich eine Streumatrix | Für jede Einfallsrichtung wird das Eigenwertproblem der Bloch-Wellen gelöst |
| Berücksichtigte Wellen | Automatisch nach Detektor und Kristall gewählt, einschließlich der Streuung in Laue-Zonen höherer Ordnung (HOLZ) und der elastischen Streuung zu großen Winkeln | Etwa die unter **Wellen** angeforderte Anzahl |
| Thermisch diffuse Streuung (TDS) | Die gestreuten Elektronen werden bis zur Austrittsfläche verfolgt, einschließlich ihrer späteren Beugung und weiterer thermisch diffuser Streuung | Nur die erste thermisch diffuse Streuung, mit lokaler Näherung des Detektorkerns. Die spätere Beugung ist nicht enthalten |
| EDX | Die Ionisation durch thermisch gestreute Elektronen ist enthalten, auch deren Sammlung entlang der Atomsäulen | Thermisch gestreute Elektronen gelten als gleichmäßig über die Elementarzelle verteilt |
| Gitter der Einfallsrichtungen | Am reziproken Gitter ausgerichtet. Bei automatischer Winkelauflösung mit grober Schrittweite berechnet und interpoliert | Am reziproken Gitter ausgerichtet bei Einfall entlang einer Zonenachse senkrecht zur Oberfläche, sofern alle verwendeten Reflexe darauf liegen, sonst quadratisch mit Interpolation |

Beide Methoden funktionieren für jede Kristallorientierung und für isotrope, anisotrope oder keine atomaren Auslenkungen (statisches Gitter).

Belassen Sie **Methode** normalerweise auf **Auto**; ReciPro rechnet dann mit „Gemeinsame Matrix“. Verwenden Sie „Je Richtung“, um mit Ergebnissen früherer Versionen zu vergleichen oder um die gebeugten Wellen auszuwählen und ihren Beitrag zum Bild zu untersuchen.

**Theorie von „Gemeinsame Matrix“.** Das physikalische Modell ist das der Frozen-Phonon-Methode: Die Atome schwingen unabhängig voneinander. Es werden keine Zufallszahlen verwendet; das statistische Rauschen der Frozen-Phonon-Methode tritt daher nicht auf. Warum viele Richtungen eine Streumatrix teilen können und welche Literatur es dazu gibt, steht in [Anhang A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Probenoberflächen.** „Gemeinsame Matrix“ nimmt an, dass beide Probenoberflächen senkrecht zum Strahl stehen, und mittelt über Bilder für verschiedene Höhen, in denen die Oberfläche die Atomsäulen schneidet. Säulen, die sich nur in dieser Höhe unterscheiden (die also durch eine Gittertranslation oder durch eine Schraubenachse oder Gleitspiegelebene parallel zum Strahl auseinander hervorgehen), sind daher gleich hell, obwohl sie sich in einer realen dünnen Probe unterscheiden können. Bei Ägirin (NaFeSi₂O₆) entlang [011] zum Beispiel (200 kV, α = 20 mrad, Detektor 80–250 mrad) kann die Helligkeit der Fe-Säulen bei 5 nm Dicke zwischen 83 und 107 % des Mittelwerts liegen, bei 20 nm zwischen 95 und 105 %. Die Wirkung einer bekannten Oberflächenstruktur einer dünnen Probe oder der Form eines Nanopartikels lässt sich nicht berechnen.

**Beispiele für die Rechenzeit.** Mit 8 Threads auf einem AMD Ryzen 9 9950X brauchten HAADF-Bilder entlang [001] (GaAs und Si: [110]) bei 200 kV (α = 10 mrad, Detektor 80–250 mrad, Dicke 20 nm, 64 × 64 Pixel, automatische Winkelauflösung) 2–4 s für SrTiO₃, Au, GaAs, Si und Quarz, 5–6 s für Olivin und Albit, 9–10 s für Pyrop und 15–16 s für Enstatit.

### Genauigkeit und Grenzen {#method-accuracy}

!!! warning "Vor dem Vergleich von Intensitäten mit einem Experiment"
    Die hier genannten Genauigkeiten stammen aus Vergleichen mit strengeren Rechnungen, die dasselbe Atommodell verwenden. Abweichungen vom Experiment enthalten auch andere Einflüsse, etwa Fehler der atomaren Auslenkungsparameter und der Probendicke, die Empfindlichkeit des Detektors, amorphe Oberflächenschichten und die Streuung durch Plasmonenanregung.

**Gemeinsame Matrix**

- **Vergleich mit der Frozen-Phonon-Methode.** Im Vergleich mit Frozen-Phonon-Multislice-Rechnungen eines anderen Programms unter 24 Bedingungen, darunter SrTiO₃, Au, WC und Mischkristalle (30–1000 kV, Dicke 0,8–41 nm, Detektor 80–250 mrad), betrug die mittlere quadratische Abweichung (RMS) der mittleren Intensität 0,5 %. Die größte Abweichung war 2,6 % (Au bei 1000 kV).
- **Automatische Winkelauflösung.** Im Vergleich mit Rechnungen für alle Richtungen mit feiner Schrittweite unter 27 Bedingungen, darunter hoch indizierte Zonenachsen, Detektoren bei kleinen Winkeln und große Konvergenzhalbwinkel, wichen die Bildmittelwerte um weniger als 0,3 % ab, einzelne Pixel um weniger als etwa 1 % des Bildmittelwerts.
- **Bedingungen mit größeren Fehlern.** Bei dicken Proben mit schweren Elementen (etwa 60 nm PbTe oder Pt) ist die Intensität bei großen Winkeln etwa 1 % zu niedrig. Bei Detektoren mit einem schmalen Winkelbereich von etwa 10 mrad können Fehler von 1–2 % auftreten, bei schweren Elementen mit 1000 kV Fehler von 1–3 %. In Strukturen, in denen sich ein schweres Atom mit einer Besetzung unter 1 auf zwei 0,03–0,1 nm voneinander entfernte Lagen verteilt, kann die Intensität bei großen Winkeln um mehrere Prozent falsch sein.
- **Große thermische Schwingungen.** Atome, deren Auslenkung einem isotropen $B$ über 20 Å² entspricht, werden mit 20 Å² berechnet. Die orangefarbene Zeile in den *Simulationseinstellungen* unter *STEM-Optionen* und der Tooltip der Statusleiste nennen diese Atome und ihre ursprünglichen Werte; prüfen Sie, ob die Werte stimmen.
- Um ein Ergebnis zu prüfen, deaktivieren Sie **Auto** bei **Winkelauflösung** und vergleichen Sie mit Bildern, für die alle Richtungen mit immer kleinerer Schrittweite berechnet wurden.

**Je Richtung**

- **Behandlung der thermisch diffusen Streuung.** Die spätere Beugung und weitere thermisch diffuse Streuung der gestreuten Elektronen werden nicht berechnet. Für den Detektorkern gilt eine lokale Näherung, die bei schmalen Detektoren, schweren Elementen und niedrigen Beschleunigungsspannungen weniger genau ist. Die Intensitäten von Dunkelfeldbildern können deshalb um einige zehn Prozent von denen der Methode „Gemeinsame Matrix“ abweichen, und mehr gebeugte Wellen beseitigen die Abweichung nicht. Vergleichen Sie keine absoluten Intensitäten zwischen Bildern, die mit verschiedenen Methoden berechnet wurden. Die Tabelle zeigt den Bereich der relativen Abweichung des Bildmittelwerts von „Gemeinsame Matrix“ (entlang [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (Au: 0,6 Å²), 10–40 nm, 80–400 gebeugte Wellen).

    | Detektor (mrad) | Si | SrTiO₃ | TiO₂ (Rutil) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Zahl der gebeugten Wellen.** Erhöhen Sie **Wellen** schrittweise, bis sich weder die Intensitäten an den interessierenden Stellen noch der Bildmittelwert ändern.
- **Quadratisches Gitter.** Auf dem quadratischen Gitter werden die Amplituden zwischen den Einfallsrichtungen interpoliert, und eine grobe Schrittweite gibt die Ränder von Blende und Detektor nur ungenau wieder. Bei dicken Proben, schmalen Hellfelddetektoren und großen Aberrationen können sich lokale Intensitäten und Kontrast ändern; prüfen Sie dies mit einem kleineren Wert für **Winkelauflösung**.

**Beide Methoden**

- **Wiederholte Sonden.** Werden die Einfallsrichtungen mit der Schrittweite Δθ abgetastet, wiederholt sich die berechnete Sonde mit der Periode λ/Δθ (6,3 nm bei 0,4 mrad und 200 kV). Verbreitern sphärische Aberration, Defokus und Probendicke die Sonde auf einen Radius $R$, der größer ist als die Hälfte dieser Periode, überlappen und interferieren die wiederholten Sonden, und der Kontrast kann um einige zehn Prozent falsch sein. Bei „Gemeinsame Matrix“ mit **Winkelauflösung** auf **Auto** wird die Schrittweite so gewählt, dass sie sich nicht überlappen. Bei fester Schrittweite und bei „Je Richtung“ schätzt ReciPro $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ für Winkel θ bis α und Tiefen z bis zur Probendicke ab (Δf < 0: Unterfokus). Ist die Schrittweite zu grob, zeigt die Statusleiste eine Warnung (das Bild wird nicht verändert), und der Tooltip nennt $R$ und die nötige Schrittweite $\lambda/(2R)$. Bei 200 kV, Cs = 1 mm, Scherzer-Defokus und α = 25 mrad zum Beispiel ist $R$ etwa 14 nm, und die Schrittweite muss feiner als etwa 0,09 mrad sein. Bei α = 10 mrad (Standard) ist $R$ etwa 1 nm, und 0,4 mrad genügen. Wenn die Warnung erscheint:

    - Stellen Sie die **Winkelauflösung** auf höchstens $\lambda/(2R)$ ein, oder verwenden Sie bei „Gemeinsame Matrix“ **Auto**. Dies ist eine reine Recheneinstellung und beseitigt die Überlappung daher, ohne die Bedingungen zu ändern.
    - Prüfen Sie, ob der Konvergenzhalbwinkel α dem Experiment entspricht. Ist α größer als der Winkel, der bei diesem Cs die feinste Sonde ergibt (siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha)), ist die Sonde auch im Experiment breit, und der Tooltip weist darauf hin.
    - Cs und das Verhältnis von Innen- zu Außenwinkel des Detektors sind durch das Gerät festgelegt. Geben Sie die Werte des Geräts ein, statt sie zu ändern, um die Warnung zu vermeiden.
- **Pixelgröße.** Wählen Sie eine Pixelgröße (**Auflösung**) kleiner als $\lambda/(4\sin\alpha)$: 25 pm bei 200 kV und α = 25 mrad, 6,3 pm bei α = 100 mrad. Größere Pixel können die feinsten Einzelheiten, die die Sonde erzeugen kann, nicht zeigen, und auch der Bildmittelwert kann abweichen.
- **Korrektur negativer Pixel.** Bei „Je Richtung“ kann die genäherte Erfassung der TDS negative Intensitäten ergeben, die physikalisch unmöglich sind. Nach der Unschärfe durch die Quellgröße setzt ReciPro negative Pixel des elastischen Bilds und des TDS-Bilds getrennt auf 0 und addiert dann beide Bilder. Die Statusleiste warnt, wenn der Betrag des Minimums vor der Korrektur 5 % des Maximums übersteigt oder wenn die Korrektur den Mittelwert um mehr als 1 % des korrigierten Mittelwerts erhöht. Der Tooltip nennt die Werte.

### Strahlauswahl bei „Je Richtung“ {#per-direction-basis}

- **Verwendete Basis** / **Elastische Strahlen im Ring** : beschreiben die Strahlen, mit denen das angezeigte STEM-Bild berechnet wurde (bis zur ersten Berechnung „—“). Die erste Zeile gibt die Anzahl der Strahlen an und, bei Einfall entlang einer Zonenachse, die Anzahl je Laue-Zone mit dem Index *l*: `l=0` ist die Laue-Zone nullter Ordnung, positives *l* die Seite der Ewald-Kugel, auf der der HOLZ-Ring erscheint (z. B. `Verwendete Basis: 305 Strahlen (l=-1/0/1: 92/121/92)`); abseits einer Zonenachse steht stattdessen „abseits der Zonenachse“. Die zweite Zeile gibt an, bei wie vielen elastisch gebeugten Strahlen der Mittelpunkt der Beugungsscheibe im Detektorring liegt und wie viele davon HOLZ-Strahlen sind.

- **HOLZ-Ring** : Verläuft der Strahl entlang einer Zonenachse und überschneidet sich ein HOLZ-Ring mit dem Winkelbereich des Detektors, nennt eine dritte Zeile die Winkel des Rings niedrigster Ordnung, die Anzahl der Strahlen in seinem Band und wie viele davon in der Basis enthalten sind (zum Beispiel `HOLZ-Ring 111–114 mrad (l=1): 44 von 228 Strahlen`).
    - Zum Band gehören die Strahlen dieser Schicht mit nicht vernachlässigbarem elastischem Strukturfaktor, die für mindestens eine Einfallsrichtung im Konvergenzkegel die Bragg-Bedingung erfüllen können ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, eine paraxiale Abschätzung). Die elastische Intensität des Rings gelangt nur über die in der Basis enthaltenen Strahlen des Bandes ins Bild. Eine Schicht, deren Reflexe alle den Strukturfaktor null haben (etwa *l* = 2 entlang Si [111]), wird übersprungen, obwohl Mehrfachstreuung ihr noch etwas Intensität geben kann. Bei großen Elementarzellen ist das Band eine Schätzung und mit „~“ markiert.
    - Die zweite und dritte Zeile werden orange, wenn die Basis weniger als die Hälfte der Strahlen des Bandes enthält. Wiederholen Sie dann die Berechnung mit mehr Strahlen; aus der Farbe allein lässt sich weder die Genauigkeit noch die Konvergenz beurteilen. Auch mit weniger als der Hälfte kann der Fehler der mittleren Intensität klein sein (siehe die Tabelle unter *Wellen* weiter unten).

**Auswahl der Strahlen**

HOLZ-Strahlen (*l* ≠ 0) werden paarweise (g, −g) gewählt, sodass die Schichten −l und +l gleich viele Strahlen haben. Die Paare werden nach der Summe ihrer Bedeutung eingestuft, $\min(1, |U_g/Q_g|)$ gemittelt über den Konvergenzkreis ($Q_g$ enthält die Änderung mit der Einfallsrichtung), und diese Rangfolge legt die Anzahl der Strahlen in jeder Laue-Schicht fest. Ein Paar kommt nur hinzu, wenn es bedeutend genug ist; die Basis kann daher auch gar keine HOLZ-Strahlen enthalten (zum Beispiel Au [001] bei 200 kV mit 80 Strahlen). Die nullte Schicht wird nach steigendem $|g|$ in ganzen Schalen gefüllt, einschließlich verbotener Reflexe, die durch Mehrfachstreuung innerhalb der nullten Schicht angeregt werden können; die Gesamtzahl kann daher etwas von der angeforderten abweichen.

Die Makro-Eigenschaft `STEM.HolzBothSides` kann die einseitige Basis wählen, und das experimentelle `STEM.TdsKernel` wählt den Detektorkern der TDS-Berechnung (siehe [Integrierte Funktionen](../20-macro/1-built-in-functions.md)). Sind diese Optionen gesetzt, nennt die erste Zeile sie.

---

## Einzel-/Serienmodus

![Einzel-/Serienmodus](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Einzelbild** : berechnet ein STEM-Bild bei der aktuellen Dicke.
- **Serienbild** : erzeugt eine Bildserie, bei der die Probendicke oder der Defokus schrittweise variiert wird. Legen Sie die Werte über **Start** / **Schritt** / **Anz** fest oder bearbeiten Sie die Liste darunter direkt.

---

## Bildeigenschaften

![Bildeigenschaften](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Größe (B×H)** : Anzahl der Pixel im gerasterten Bild (Standard 512×512).
- **Auflösung** : Abtastauflösung (pm/px).

---

## Wellen

![Wellen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Nur bei „Je Richtung“** legen Sie die gewünschte Anzahl der gebeugten Wellen für die Bethe-Methode fest (Standard 80). Bei „Gemeinsame Matrix“ ist das Feld ausgeblendet. Der Aufwand des Eigenwertproblems wächst mit der dritten Potenz dieser Zahl. **Der Standardwert dient einem schnellen Überblick. Prüfen Sie das Ergebnis durch Erhöhen der Strahlzahl.** Die Abweichungen nehmen nicht immer stetig ab. Vergleichen Sie daher mehr als zwei Strahlzahlen. Kristalle mit großen Elementarzellen (z. B. Orthopyroxen) können 1000 oder mehr benötigen.

    Die Tabelle zeigt die Abweichung des Bildmittelwerts (TDS und Gesamtintensität, größter Wert über 20–80 nm) von einer Referenzrechnung mit 600–2000 Strahlen, bei 200 kV, 25 mrad Konvergenzhalbwinkel, einem Detektor von 80–200 mrad und $B$ = 0,5 Å². Einzelne Pixel können stärker abweichen (33 % des Bildmaximums für SrTiO₃ mit 80 Strahlen).

    | Kristall und Richtung | 80 | 200 | 300 | 600 |
    |---|---|---|---|---|
    | Si [001] | 4 % | 3 % | 2 % | 1 % |
    | Si [111] | 1 % | — | 2 % | 0,3 % |
    | Au [001] | 2 % | 4 % | 3 % | 1 % |
    | GaAs [001] | 7 % | 4 % | 4 % | 3 % |
    | CeO₂ [001] | 8 % | 6 % | 6 % | 2 % |
    | SrTiO₃ [001] | 22 % | 9 % | 4 % | 1 % |
    | Fe₃O₄ [001] (60–200 mrad) | 14 % | — | 4 % | 5 % (1000: 2 %) |

    Bei BF- und ABF-Bildern (0–10 und 11–22 mrad) ergaben 300 Strahlen maximale Pixelfehler von 1–2 % für Si und 6–11 % für SrTiO₃, 600 Strahlen 1 % und 2–4 %. Bei EDX-Karten von SrTiO₃ (bis 39 nm Dicke) waren es 3–6 % mit 128 Strahlen und etwa 1 % mit 300.

---

## Kontrastübertragungsfunktion (STEM) {#ctf-stem}

Das Kontrollkästchen **Kontrastübertragungsfunktion (CTF)** unter **TEM-Bedingungen** öffnet dasselbe CTF-Fenster wie im HRTEM-Modus. Im STEM-Modus bietet es zwei Optionen:

- **Kohärente Abbildung** : stellt $\sin\chi$, $\cos\chi$, $E_\text{s}$, $E_\text{c}$, PCTF und ACTF wie bei HRTEM dar, jedoch wird $E_\text{s}(u)=\exp(-2\pi^2\sigma_s^2u^2)$ aus der effektiven Quellgröße gebildet ($\sigma_s$ = FWHM / $2\sqrt{2\ln2}$), und PCTF / ACTF werden beim Konvergenzwinkel abgeschnitten.
- **Inkohärente Abbildung** : stellt die inkohärente Übertragungsfunktion dar, berechnet durch Integration der Linsenfunktion über den Überlapp zweier sondenformender Blenden und Multiplikation mit $\exp(-2\pi^2\sigma_s^2u^2)$.

---

## STEM-Anzeigeziel (Ergebnisseite) {#stem-display-target}

![STEM-Bild](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.panelDisplaySettings.groupBoxSTEMoption3.png)

Der Schalter unten links im Fenster wählt ohne Neuberechnung aus, welche Streukomponente des bereits berechneten STEM-Bildes angezeigt wird.

| Anzeigeziel | Beschreibung |
|----------------|-------------|
| **Elast.** | Bild nur aus elastischer Streuung |
| **TDS** | Bild nur aus thermisch-diffuser Streuung |
| **Elast. &TDS** | Summe aus elastisch + TDS (exakt die Summe der beiden obigen Bilder, da alle [aus dem Realteil rekonstruiert](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction) werden) |
| **EDX** | Karte der charakteristischen Röntgenstrahlung. Der anzuzeigende Kanal (z. B. `O-K`) wird in der Combobox darunter gewählt. Um Kanäle auf einen gemeinsamen Anzeigebereich zu legen, schalten Sie **EDX gemeinsam** in *Normierung* ein (siehe [Übersichtsseite](index.md#display-settings)) |

!!! note "Pixelwerte"
    **Elast.**, **TDS** und **Elast. &TDS** geben den berechneten Anteil der einfallenden Elektronen an, der den Detektor erreicht. Für einen Detektor, der alle Winkel erfasst, ist der Grenzwert bei Dicke null für **Elast.** und **Elast. &TDS** gleich 1, für **TDS** gleich 0. Benachbarte Ringdetektoren zählen einen elastischen Strahl auf ihrer gemeinsamen Grenze nicht doppelt. Diese Werte werden in die TIFF-Datei geschrieben, wenn **Min** / **Max** unter *Normierung* sowie **Gauß-Unschärfe (FWHM)** unter *Anpassen* deaktiviert sind. Die Makrofunktion `STEM.GetImageValues()` liefert dieselben Werte. Mit v.4.956 oder älter gespeicherte Werte sind etwa 2,7-mal größer, wobei der Faktor geringfügig von der Unterteilung des Gitters abhängt.

---

## STEM-EDX-Elementverteilungen {#stem-edx}

![STEM-EDX-Elementverteilungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Aktivieren Sie **EDX-Karten berechnen**, um zusätzlich zum STEM-Bild Verteilungskarten der charakteristischen Röntgenstrahlung zu berechnen. Unter [STEM-Bild](#stem-display-target) können Sie anschließend ohne Neuberechnung zwischen ihnen wechseln.

**Jeder Element-/Schalen-Kanal, der für diesen Kristall bei dieser Beschleunigungsspannung berechenbar ist**, wird berechnet, und die Zeile unter dem Kontrollkästchen listet sie auf (z. B. `3 Karte(n): O-K, Mg-K, Al-K`). Ein Kanal ist verfügbar, wenn die Beschleunigungsspannung im Bereich 30–400 kV liegt, die Ionisationskante darunter liegt und die Schale von den mitgelieferten Daten abgedeckt wird — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86). Die L- und M-Kanäle summieren die jeweils vorhandenen Unterschalen. Die voll relativistischen Ionisations-Formfaktoren reichen bis zu einem Streuvektor von 16 Å⁻¹, bei niedriger Beschleunigungsspannung auch weniger weit. Wo die Rechnung einen größeren Streuvektor braucht, wird der Formfaktor auf null gesetzt und der Kanal in der EDX-Combobox mit ⚠ markiert. Ist kein Kanal verfügbar, wird der Lauf mit einer erklärenden Meldung abgelehnt.

Verwendet „Je Richtung“ das quadratische Gitter, zeigt die Zeile unter **Winkelauflösung** in den *Simulationseinstellungen* unter *STEM-Optionen* dessen Unterteilung und die empfohlene Unterteilung, zum Beispiel `Gitter: 132² (empfohlen: ≥48²)`. **Winkelauflösung** und Konvergenzwinkel bestimmen die Unterteilung (siehe [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Unterhalb des empfohlenen Werts wird die Zeile orange, und vor dem Start der Berechnung erscheint ein Bestätigungsdialog, weil die Abweichung von der hermiteschen Symmetrie bei ±q die Toleranz überschreiten und zum Abbruch der Berechnung führen kann.

!!! warning "Was die Werte bedeuten"
    Für einen Schalenkanal (K, L, M) zeigt die Karte die **Zahl der pro einfallendem Elektron erzeugten Innerschalen-Vakanzen**; eine Fluoreszenzausbeute wird nicht angewandt. Für eine Linienserie (Kα, Kβ, Lα, Lβ, Mα), die berechnet wird, wenn **Linienserien (Kα, Lα…)** aktiviert ist, zeigt sie die **Zahl der pro einfallendem Elektron erzeugten Röntgenphotonen**, in alle Richtungen und vor der Detektion: Fluoreszenzausbeute, Coster-Kronig- und Strahlungskaskaden sowie Linienverzweigung (xraylib 4.2.1) sind berücksichtigt, die Auger-Kaskade nicht. In beiden Fällen werden Selbstabsorption in der Probe, Raumwinkel des Detektors und Detektoreffizienz **nicht** berücksichtigt. Verwenden Sie die Karten für die räumliche Verteilung und zum Vergleich von Dicke oder Orientierung, nicht zur absoluten Quantifizierung.

### Detektorparameter (reserviert)

**Selbstabsorption**, **Take-off-Winkel** und **Detektor** werden angezeigt, sind aber deaktiviert, weil das Detektormodell noch nicht implementiert ist. Die Tabelle zeigt, wie sich die einzelnen Faktoren auf die Intensitätsverhältnisse innerhalb einer Karte und zwischen Elementen auswirken.

| Faktor | Pixel-zu-Pixel-Kontrast innerhalb einer Karte | Verhältnis zwischen Elementkarten |
|---|---|---|
| Selbstabsorption (Take-off-Winkel) | **ändert ihn** | **ändert es** |
| Detektorfenster / Totschicht / Effizienz | kein Einfluss | **ändert es stark** |
| Raumwinkel des Detektors, Strahlstrom, Verweilzeit | kein Einfluss | kein Einfluss |

### Genauigkeit und Aufwand {#edx-accuracy}

ReciPro berechnet die EDX-Karten mit derselben [Methode](#calculation-methods) wie das STEM-Bild, indem es die Ionisation innerer Schalen, die die Elektronen in der Probe verursachen, über die Probendicke summiert.

**Gemeinsame Matrix**

- Gegenüber der Frozen-Phonon-Methode wichen die mittleren Intensitäten bei den K-Linien von SrTiO₃ und Forsterit und bei der Sr-L₃-Linie von SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm) um weniger als 0,6 % ab, bei den Au-Linien L₃ und M₅ um weniger als 0,9 %.
- Das schwache Signal eines leichten Elements auf einer benachbarten schweren Säule kann einen Fehler von mehreren Prozent haben. In Kristallen mit Pb war die O-K-Intensität auf den Pb-Säulen (1/7 bis 1/35 der Intensität auf den O-Positionen) um 1–7 % zu hoch.
- Mit $B$ = 0 können auch die EDX-Intensitäten stark von der Wirklichkeit abweichen.

**Je Richtung**

- Die Ionisation durch thermisch diffus gestreute Elektronen wird als $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$ addiert. Dabei ist $C(\mathbf R,z)$ der Anteil der Elektronen, die bei der Sondenposition $\mathbf R$ bis zur Tiefe $z$ nicht thermisch diffus gestreut wurden, und $\mu_{00}$ die über die Elementarzelle gemittelte Ionisation pro Tiefeneinheit. Dabei wird angenommen, dass sich die gestreuten Elektronen gleichmäßig über die Elementarzelle verteilen, sodass die Intensitäten bei dicken Proben mit schweren Elementen zu niedrig sind.
- Ist die unter **Wellen** eingestellte Zahl zu klein, kann die Rechnung die Ionisation innerer Schalen in Kernnähe unterschätzen; EDX-Karten erfordern mehr gebeugte Wellen als das STEM-Bild. Für SrTiO₃ [001] mit $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm) lag die mittlere Ti-K-Intensität bei 80 Strahlen um etwa 21 % und bei 160 Strahlen um etwa 12 % unter dem Wert für „Gemeinsame Matrix“. Für O-K lag sie um etwa 6 % bzw. 1 % darunter. Die Abweichung hängt vom Element, von der Schale und der Probendicke ab. Verwenden Sie diese Werte daher nicht als Korrekturfaktoren. Erhöhen Sie die Zahl der gebeugten Wellen, bis sich die Intensitäten nicht mehr ändern.
- Der Fehler der Tiefenintegration wächst ungefähr proportional zur **Schichtdicke (TDS)** — etwa 2–3 % bei 1 nm, 4–8 % bei 2 nm und 12–23 % bei 4 nm (bezogen auf das Intensitätsmaximum, SrTiO₃ bei 39 nm).
- Auf dem quadratischen Gitter mit eingestellten Aberrationen (zum Beispiel Cs = 1 mm mit Scherzer-Defokus bei α = 25 mrad) kann der Lauf selbst bei feinem Gitter mit der Fehlermeldung *non-Hermitian residual* abgelehnt werden. Das schützt die Karte vor Artefakten von einigen Prozent durch eine zu grobe Winkelabtastung. Stellen Sie die **Winkelauflösung** deutlich feiner ein. Auf dem am reziproken Gitter ausgerichteten Gitter tritt dieser Fehler normalerweise nicht auf, die Karte ist aber dennoch falsch, wenn die Schrittweite für die Sonde zu grob ist (siehe die wiederholten Sonden unter [Genauigkeit und Grenzen](#method-accuracy)). Prüfen Sie, ob eine feinere **Winkelauflösung** dasselbe Ergebnis liefert.

Der Mittelwert einer EDX-Karte über eine vollständige Gitterperiode ist theoretisch unabhängig von den Aberrationen. Die Intensitäten einzelner Atomsäulen und der Mittelwert über ein begrenztes Bildfeld hängen dagegen von den Aberrationen ab.

Bei beiden Methoden werden negative Pixel einer EDX-Karte auf 0 gesetzt und in der Statusleiste nach denselben Kriterien wie beim STEM-Bild gemeldet (siehe [Genauigkeit und Grenzen](#method-accuracy)). Der Tooltip zeigt die Einzelheiten für jeden betroffenen Kanal.

---

## Rechenaufwand

| Faktor | Auswirkung |
|--------|--------|
| **Konvergenzwinkel** | Größer → mehr Überlappung der CBED-Scheiben → höherer Aufwand |
| **Wellen** („Je Richtung“) | Der Aufwand für die Lösung des Eigenwertproblems wächst mit der dritten Potenz der Strahlzahl (N³) |
| **Kristall und Strahlrichtung** („Gemeinsame Matrix“) | Je größer die Elementarzelle, je niedriger die Symmetrie und je höher die Indizes der Zonenachse, desto mehr Rechenzeit und Speicher sind nötig. |
| **Atomare Auslenkungsparameter** („Gemeinsame Matrix“) | Fehlen sie oder sind sie sehr klein, werden viel mehr Einfallsrichtungen benötigt, und die Rechnung dauert deutlich länger, besonders bei EDX-Karten. |
| **Dicke** („Gemeinsame Matrix“) | Mit der Probendicke nehmen die Strecke, über die sich die Wellen ausbreiten, und die Rechenzeit zu. |
| **EDX-Karten** | Je mehr Kanäle (Element und Schale), desto mehr Rechenzeit und Speicher sind nötig. |
| **Winkelauflösung** | Bei „Gemeinsame Matrix“ ist **Auto** meist am schnellsten. Bei fester Schrittweite wächst die Zahl der Einfallsrichtungen mit dem Kehrwert des Quadrats der Schrittweite. |
| **Größe (B×H)** (Bildpixel) | Bei **Je Richtung** hängt nur die abschließende Realraumsynthese davon ab (Pixel × Anzahl der $Q$-Vektoren) |

---

## Bedeutung des Temperaturfaktors

Geben Sie für die thermisch diffuse Streuung in HAADF-STEM für jede Atomlage geeignete Auslenkungsparameter an (isotropes B oder anisotrope Parameter). Verwenden Sie bekannte Werte, etwa aus der Literatur. Ist der Wert unbekannt, eignet sich $B \approx 0.5\ \text{Å}^2$ für eine Proberechnung.

Lagen mit einer Auslenkung von null tragen nicht zur TDS bei. Haben alle Lagen eine Auslenkung von null, ist die TDS-Intensität null, und Dunkelfeldbilder können stark vom Experiment abweichen. Dann erscheint in den STEM-Optionen die orangefarbene Meldung **Keine wirksamen atomaren Auslenkungsparameter: Rechnung ohne thermische Schwingung (TDS = 0).** Sie verschwindet, sobald mindestens eine Lage mit einem Besetzungsgrad ungleich null einen wirksamen positiven Auslenkungsparameter hat. Prüfen Sie daher alle Lagen selbst.

---

## Vergleich mit Dr. Probe

Die Abbildung vergleicht ReciPro mit der verbreiteten Dr. Probe GUI (v1.10) für BF-, ABF-, LAADF- und HAADF-Detektoren über eine Dickenserie (2,96–60,05 nm), aberrationsfrei (links) und mit Cs = 0,2 mm, Defokus = −25,9 nm (rechts). Die beiden Programme stimmen für alle Detektoren und Dicken gut überein. Das hier verwendete ReciPro v4.854 stammt aus der Zeit vor der Methode **Gemeinsame Matrix**, und seine Strahlbasis und Normierung unterscheiden sich von den heutigen. Einen Vergleich von „Gemeinsame Matrix“ mit einem anderen Programm finden Sie unter [Genauigkeit und Grenzen](#method-accuracy).

![STEM-Simulationsvergleich: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Ein ausführlicherer Bericht ist als PDF verfügbar: [Vergleich von STEM-Simulationen durch Dr.-Probe-GUI (v1.10) und ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Vergleich mit py_multislice {#py-multislice}

Die STEM-EDX-Karten von ReciPro wurden außerdem mit [py_multislice](https://github.com/HamishGBrown/py_multislice) verglichen, einem unabhängigen Multislice-/Frozen-Phonon-Code. Die Abbildung zeigt O-K-, Ti-K- und Sr-L-Karten von SrTiO₃ [001] bei 200 kV über eine Dickenserie (3,91–62,48 nm), aberrationsfrei (links) und mit Cs = 0,2 mm, Defokus = −25,9 nm (rechts). Die ReciPro-Karten wurden mit der Methode „Je Richtung“ in Version 4.945 berechnet.

![STEM-EDX-Simulationsvergleich: py_multislice vs. ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Die normierten Kartenformen stimmen im dünnen Grenzfall für Ti-K und Sr-L auf 1–2 % überein. Die **Summen** unterscheiden sich um ±10–17 %, weil beide Codes ihre Ionisationsquerschnitte aus verschiedenen Quellen beziehen (Bote–Salvat in ReciPro, Allen-Gruppen-Tabellen in py_multislice). In der Abbildung fällt das Verhältnis der Summen ReciPro / py_multislice zudem mit der Dicke, weil v4.945 die Ionisation durch thermisch gestreute Elektronen nicht berücksichtigte. Mit der heutigen Methode **Gemeinsame Matrix**, die sie berücksichtigt, beträgt das Verhältnis zwischen 3,91 und 62,48 nm (ohne Aberrationen) 1,10–1,09 für O-K, 0,97–0,94 für Ti-K und 1,00–0,99 für Sr-L.

Der vollständige Bericht mit den quantitativen Kurven und der Ortsfrequenzanalyse steht als PDF bereit: [Vergleich von STEM-EDX-Simulationen mit py_multislice und ReciPro (v4.945, Ionisationsdatensatz v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Siehe auch

- [HRTEM/STEM-Simulator (Übersicht)](index.md)
- [HRTEM-Simulation](1-hrtem-simulation.md)
- [Potential-Simulation](3-potential-simulation.md)
- [Anhang A3.4 — STEM-Berechnung](../appendix/a3-bloch-wave/stem.md)
