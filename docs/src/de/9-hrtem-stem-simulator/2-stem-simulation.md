# STEM-Simulation

Die **STEM-Simulation (Scanning Transmission Electron Microscopy)** berechnet Bilder der Raster-Transmissionselektronenmikroskopie.

![Simulator im STEM-Modus](../../assets/cap-de-auto/FormImageSimulator-stem.png)

> Diese Seite listet alle Einstellungen auf, die rechts erscheinen, wenn **Bildmodus = STEM** gewählt ist. Für die Steuerelemente links zur Ergebnisanzeige, Helligkeit und Normierung siehe die [Übersichtsseite](index.md). Nur das STEM-spezifische **Anzeigeziel** wird unten wiederholt.

!!! tip "Für die erste Rechnung"
    1. Wählen Sie im Hauptfenster Kristall und Einstrahlrichtung und wechseln Sie zu **STEM**.
    2. Legen Sie Beschleunigungsspannung, Konvergenzhalbwinkel, inneren und äußeren Detektorwinkel sowie Probendicke fest.
    3. Belassen Sie **Methode** und **Winkelauflösung** auf **Auto**. Für EDX aktivieren Sie **EDX-Karten berechnen**.
    4. Prüfen Sie die geplante Methode in der Zeile unter den Einstellungen zur Methode und klicken Sie auf **Simulieren**.
    5. Prüfen Sie unter den Eingabefeldern die verwendeten Einstellungen und in der Statusleiste die Hinweise. Prüfen Sie vor einem Intensitätsvergleich die Konvergenz wie unter [Genauigkeit und Grenzen](#method-accuracy) beschrieben.

---

## Übersicht

Ein konvergenter Elektronenstrahl wird über die Probe gerastert, und die transmittierten und gestreuten Elektronen werden an jeder Rasterposition von Ringdetektoren erfasst. ReciPro simuliert das STEM-Bild mit einer dynamischen Beugungsrechnung.

### Berechnungsablauf

1. Berechne mit der dynamischen Beugungstheorie, wie sich die Elektronenwellen für die Einfallsrichtungen der konvergenten Sonde durch den Kristall ausbreiten. Es gibt zwei [Berechnungsmethoden](#calculation-methods). Die Standardmethode **Gemeinsame Matrix** behandelt viele Einfallsrichtungen zusammen.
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
> Diese Voreinstellungen setzen nur die Detektorwinkel; α bleibt unverändert. ABF (12–24 mrad) liegt nur dann innerhalb der Hellfeldscheibe, wenn α 24 mrad oder mehr beträgt, wie bei einer aberrationskorrigierten Sonde (Cs ≈ 0). Wird α beim Standardwert Cs = 1 mm vergrößert, wird die Sonde auch im Experiment breit; siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha).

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

- Unter diesen Bedingungen verhindert auch bei „Je Richtung“ die automatische **Winkelauflösung** (0,4 mrad) bis zu einer Dicke von etwa 200 nm oder mehr, dass sich die wiederholten Sonden überlappen (siehe [Genauigkeit und Grenzen](#method-accuracy)). Der Standarddefokus −57,8 nm ist der HRTEM-Scherzer-Defokus für 200 kV und Cs = 1 mm und liegt nahe an Δf_opt.
- Bei größerem α ist die Sonde auch im Experiment breiter, und die Rechnung braucht eine feinere Winkelauflösung. Bei „Gemeinsame Matrix“ mit **Winkelauflösung** auf **Auto** wird die Schrittweite mit der Verbreiterung der Sonde feiner.
- Mit Aberrationskorrektor (Cs von wenigen µm oder weniger) ergibt die Formel 50 mrad oder mehr; in der Praxis begrenzen jedoch höhere Aberrationen (etwa C5), die ReciPro nicht berücksichtigt, α auf etwa 20–30 mrad. Bei Cs ≈ 0 weitet sich die Sonde vor allem über die Dicke auf ($R \approx t\alpha$); bei 200 kV und α = 25 mrad genügen auch die 0,4 mrad von „Je Richtung“ bis etwa 120 nm.
- Das beste α im Experiment hängt auch von der Quellengröße, der chromatischen Aberration und dem Zweck ab; für ABF muss α zum Beispiel mindestens so groß wie der äußere Detektorwinkel sein.

---

## STEM-Optionen (Simulation)

![STEM-Optionen (Simulation)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Methode** legt fest, wie das Bild berechnet wird. Zur Wahl stehen **Auto** (Standard), **Gemeinsame Matrix** und **Je Richtung**. **Auto** verwendet „Gemeinsame Matrix“, außer wenn ein Makro eine Option gesetzt hat, die es nur bei „Je Richtung“ gibt (etwa `STEM.HolzBothSides` oder `STEM.TdsKernel`). Die Zeile darunter zeigt die Methode für die aktuellen Bedingungen. Felder, die diese Methode nicht verwendet, werden ausgeblendet. „Gemeinsame Matrix“ verwendet **Wellen** und **Schichtdicke (TDS)** nicht. Siehe [Berechnungsmethoden](#calculation-methods).
- **Winkelauflösung** : Schrittweite zwischen den Einfallsrichtungen der Sonde (mrad). Wählen Sie **Auto** (Standard) oder geben Sie einen Wert ein.
    - **Auto** : „Gemeinsame Matrix“ bestimmt die Schrittweiten aus den Linsenaberrationen, der Probendicke und dem Kristall. Die Wellen im Kristall werden nur für Einfallsrichtungen mit grober Schrittweite berechnet und dazwischen interpoliert (wo die Interpolation keine Zeit spart, werden alle Richtungen berechnet). Linsenaberrationen und Blende gehen mit feiner Schrittweite ein. Die Schrittweiten werden erst während der Berechnung bestimmt; das Feld zeigt deshalb „—“. Nach der Berechnung steht die grobe Schrittweite in der Zeile **Berechnet**. „Je Richtung“ verwendet 0,4 mrad oder bei kleinem Konvergenzhalbwinkel eine feinere Schrittweite.
    - **Fester Wert** : Deaktivieren Sie **Auto**, um die Schrittweite einzugeben. Kleinere Werte tasten die Sonde feiner ab, die Berechnung dauert aber länger; die Anzahl der Richtungen wächst mit dem Quadrat von $\alpha/\Delta\alpha$. „Gemeinsame Matrix“ unterteilt die reziproken Gittervektoren in gleich große Schritte, die diesen Wert nicht überschreiten, und berechnet alle Richtungen ohne Interpolation. Die Zeile unter dem Feld zeigt die Anzahl der Richtungen und die Schrittweite (zum Beispiel `12,597 Einfallsrichtungen, Schritt 0.399 mrad`). Damit lässt sich das Ergebnis von **Auto** prüfen.
    - Entlang einer Zonenachse senkrecht zur Probenoberfläche verwendet auch „Je Richtung“ ein am reziproken Gitter ausgerichtetes Gitter, sofern alle verwendeten Reflexe einschließlich der HOLZ-Reflexe darauf liegen, sonst ein quadratisches $N\times N$-Gitter mit $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$. Auf dem quadratischen Gitter werden nur die Richtungen innerhalb einer Kreisscheibe berechnet, deren Winkelradius wegen der Interpolation etwa 5 % größer ist als der Konvergenzhalbwinkel. Die Zeile unter dem Feld zeigt dann die Unterteilung des quadratischen Gitters (zum Beispiel `Gitter: 132²`). Gemessene Konvergenz auf dem quadratischen Gitter: [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Schichtdicke (TDS)** (nur „Je Richtung“) : Schichtdicke der Probe (nm, Standard 1, Bereich 0,1–10), die bei der Berechnung der TDS-Intensität (thermisch-diffus, inelastisch) verwendet wird. Kleinere Werte verfeinern die Integration über die Tiefe und verlängern die Rechenzeit.
- **Berechnet** (bei „Je Richtung“ **Verwendete Basis**) : die Bedingungen, mit denen das angezeigte Bild berechnet wurde. Bei „Gemeinsame Matrix“ mit automatischer Winkelauflösung nennt diese Zeile, für wie viele Einfallsrichtungen die Wellen im Kristall tatsächlich berechnet wurden, und deren Abstand, zum Beispiel `Berechnet: 517 Richtungen, Abstand 2.19 mrad`. Eine orangefarbene Zeile `Schwingung auf B = 20 Å² begrenzt` nennt Atome mit zu großen Auslenkungsparametern, die in der Berechnung auf diesen Wert begrenzt werden (siehe [Genauigkeit und Grenzen](#method-accuracy)). Für „Je Richtung“ siehe [Strahlauswahl bei „Je Richtung“](#per-direction-basis). Einzelheiten erhalten Sie, wenn Sie mit der Maus auf die Statusleiste zeigen oder `STEM.BasisSummary()` aufrufen.

---

## Berechnungsmethoden {#calculation-methods}

| | Gemeinsame Matrix | Je Richtung |
|---|---|---|
| Lösungsweg | Der Kristall wird in Atomschichten zerlegt, die die Wellen nacheinander durchlaufen. Viele Einfallsrichtungen teilen sich eine Streumatrix | Für jede Einfallsrichtung wird das Eigenwertproblem der Bloch-Wellen gelöst |
| Berücksichtigte Wellen | Automatisch nach Detektor und Kristall gewählt, einschließlich der Streuung in Laue-Zonen höherer Ordnung (HOLZ) und der elastischen Streuung zu großen Winkeln | Etwa die unter **Wellen** angeforderte Anzahl |
| Thermisch diffuse Streuung (TDS) | Die gestreuten Elektronen werden bis zur Austrittsfläche verfolgt, einschließlich ihrer späteren Beugung und weiterer thermisch diffuser Streuung | Nur die erste thermisch diffuse Streuung, mit lokaler Näherung des Detektorkerns. Die spätere Beugung ist nicht enthalten |
| EDX | Die Ionisation durch thermisch gestreute Elektronen ist enthalten, auch deren Sammlung entlang der Atomsäulen | Thermisch gestreute Elektronen gelten als gleichmäßig über die Elementarzelle verteilt |
| Gitter der Einfallsrichtungen | Am reziproken Gitter ausgerichtet. Bei automatischer Winkelauflösung mit grober Schrittweite berechnet und interpoliert | Am reziproken Gitter ausgerichtet bei Einfall entlang einer Zonenachse senkrecht zur Oberfläche, sofern alle verwendeten Reflexe darauf liegen, sonst quadratisch mit Interpolation |
| Kristallorientierung | Beliebig | Beliebig |
| Atomare Auslenkungen | Isotrop, anisotrop oder keine (statisches Gitter) | Isotrop, anisotrop oder keine (statisches Gitter) |

Belassen Sie **Methode** normalerweise auf **Auto**; ReciPro rechnet dann mit „Gemeinsame Matrix“. Verwenden Sie „Je Richtung“, um mit Ergebnissen früherer Versionen zu vergleichen oder um die gebeugten Wellen auszuwählen und ihren Beitrag zum Bild zu untersuchen. Auch das Makro `STEM.RunInfo()` gibt die Methode für das angezeigte Bild an.

**Warum viele Richtungen eine Streumatrix teilen können.** In einem perfekten Kristall koppeln einfallende Wellen, deren transversale Wellenvektoren sich um einen reziproken Gittervektor unterscheiden, an denselben Satz gebeugter Wellen. Ihre Lösungen sind verschiedene Spalten derselben Streumatrix und lassen sich deshalb gemeinsam berechnen. ReciPro zerlegt den Kristall in Atomschichten und berechnet nacheinander die Streuung in jeder Schicht und die Ausbreitung bis zur nächsten. Die Höhen der Atome bleiben erhalten; die Streuung in Laue-Zonen höherer Ordnung ist daher enthalten, ohne dass deren Zahl gewählt werden muss. Theorie und Literatur: [Anhang A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Durch thermische Schwingungen gestreute Elektronen.** „Gemeinsame Matrix“ verfolgt die thermisch gestreuten Elektronen von jedem Atom bis zur Austrittsfläche. Das schließt ihre Sammlung entlang der Atomsäulen und weitere thermische Streuung ein. Das physikalische Modell ist das der Frozen-Phonon-Methode: Die Atome schwingen unabhängig voneinander. Es werden keine Zufallszahlen verwendet; das statistische Rauschen der Frozen-Phonon-Methode tritt daher nicht auf.

**Probenoberflächen.** „Gemeinsame Matrix“ nimmt an, dass beide Probenoberflächen senkrecht zum Strahl stehen. In welcher Höhe die Oberfläche die einzelnen Atomsäulen schneidet, ist bei einer realen Probe nicht bekannt. Deshalb wird über Bilder für verschiedene Schnitthöhen gemittelt. Säulen, die sich nur in dieser Höhe unterscheiden (die also durch eine Gittertranslation oder durch eine Schraubenachse oder Gleitspiegelebene parallel zum Strahl auseinander hervorgehen), sind gleich hell. In einer realen dünnen Probe können gleichartige Säulen verschieden hell sein, weil die Oberfläche sie in verschiedenen Höhen schneidet. Bei Ägirin (NaFeSi₂O₆) entlang [011] zum Beispiel (200 kV, α = 20 mrad, Detektor 80–250 mrad) kann die Helligkeit der Fe-Säulen bei 5 nm Dicke zwischen 83 und 107 % des Mittelwerts liegen, bei 20 nm zwischen 95 und 105 %. Die Wirkung einer bekannten Oberflächenstruktur einer dünnen Probe oder der Form eines Nanopartikels lässt sich nicht berechnen.

**Beispiele für die Rechenzeit.** HAADF-Bilder wurden mit 8 Threads auf einem PC mit 16 Kernen (AMD Ryzen 9 9950X) berechnet: entlang [001] (GaAs und Si: [110]), 200 kV, α = 10 mrad, Detektor 80–250 mrad, Dicke 20 nm, 64 × 64 Pixel, automatische Winkelauflösung. SrTiO₃, Au, GaAs, Si und Quarz brauchten 2–4 s, Olivin 5 s, Albit 6 s, Pyrop 9–10 s und Enstatit 15–16 s. Große Elementarzellen niedriger Symmetrie, hoch indizierte Zonenachsen, große Konvergenzhalbwinkel und EDX-Karten brauchen länger.

### Genauigkeit und Grenzen {#method-accuracy}

!!! warning "Vor dem Vergleich von Intensitäten mit einem Experiment"
    Die hier genannten Genauigkeiten stammen aus Vergleichen mit strengeren Rechnungen, die dasselbe Atommodell verwenden. Abweichungen vom Experiment enthalten auch Einflüsse außerhalb dieser Rechnung, etwa Fehler der atomaren Auslenkungsparameter und der Probendicke, die Empfindlichkeit des Detektors, amorphe Oberflächenschichten und die Streuung durch Plasmonenanregung.

**Gemeinsame Matrix**

- **Vergleich mit der Frozen-Phonon-Methode.** Die Bilder wurden mit Multislice-Rechnungen eines anderen Programms verglichen, die die Frozen-Phonon-Methode verwenden. An 81 Punkten unter 24 Bedingungen, darunter SrTiO₃, Au, WC und Mischkristalle (30–1000 kV, Dicke 0,8–41 nm, Detektor 80–250 mrad), betrug die mittlere quadratische Abweichung (RMS) der mittleren Intensität 0,5 %. Die größte Abweichung war 2,6 % (Au bei 1000 kV).
- **Automatische Winkelauflösung.** Die Bilder wurden unter 27 Bedingungen, darunter hoch indizierte Zonenachsen, Detektoren bei kleinen Winkeln und große Konvergenzhalbwinkel, mit Rechnungen für alle Richtungen mit feiner Schrittweite verglichen. Die Bildmittelwerte wichen um weniger als 0,3 % ab, einzelne Pixel um weniger als etwa 1 % des Bildmittelwerts.
- **Bedingungen mit größeren Fehlern.** Bei dicken Proben mit schweren Elementen (etwa 60 nm PbTe oder Pt) ist die Intensität bei großen Winkeln etwa 1 % zu niedrig. Bei Detektoren mit einem schmalen Winkelbereich von etwa 10 mrad können Fehler von 1–2 % auftreten, bei schweren Elementen mit 1000 kV Fehler von 1–3 %. In Strukturen, in denen sich ein schweres Atom mit einer Besetzung unter 1 auf zwei 0,03–0,1 nm voneinander entfernte Lagen verteilt, kann die Intensität bei großen Winkeln um mehrere Prozent falsch sein.
- **Große thermische Schwingungen.** Atome, deren Auslenkung einem isotropen $B$ über 20 Å² entspricht, werden mit 20 Å² berechnet. Die orangefarbene Zeile in den *Simulationseinstellungen* unter *STEM-Optionen* und der Tooltip der Statusleiste nennen diese Atome und ihre ursprünglichen Werte. Prüfen Sie, ob die Werte stimmen.
- Um ein Ergebnis zu prüfen, deaktivieren Sie **Auto** bei **Winkelauflösung** und vergleichen Sie mit Bildern, für die alle Richtungen mit immer kleinerer Schrittweite berechnet wurden.

**Je Richtung**

- **Behandlung der thermisch diffusen Streuung.** Die spätere Beugung und weitere thermisch diffuse Streuung der gestreuten Elektronen werden nicht berechnet, und für den Detektorkern gilt eine lokale Näherung. Auch die Zahl der gebeugten Wellen ist begrenzt. Die Intensitäten von Dunkelfeldbildern können deshalb um einige zehn Prozent von denen der Methode „Gemeinsame Matrix“ abweichen, und mehr gebeugte Wellen beseitigen die Abweichung nicht. Die Tabelle zeigt den Bereich der relativen Abweichung des Bildmittelwerts von „Gemeinsame Matrix“ (entlang [001], 200 kV, α = 10 mrad, $B$ = 0,5 Å² (Au: 0,6 Å²), 10–40 nm, 80–400 gebeugte Wellen). Vergleichen Sie keine absoluten Intensitäten zwischen Bildern, die mit verschiedenen Methoden berechnet wurden.

    <!-- 261226Cl 測り直し: 新しい行列共有を基準にした、入射方向別 ÷ 行列共有 − 1 の範囲 (cmp3/man1.txt) -->

    | Detektor (mrad) | Si | SrTiO₃ | TiO₂ (Rutil) | Au |
    |---|---|---|---|---|
    | HAADF (80–250) | −5 – −1 % | −37 – −8 % | −33 – −4 % | −44 – −20 % |
    | LAADF (26–60) | +7 – +12 % | −7 – +18 % | −23 – +15 % | +26 – +75 % |

- **Zahl der gebeugten Wellen.** Erhöhen Sie **Wellen** schrittweise, bis sich weder die Intensitäten an den interessierenden Stellen noch der Bildmittelwert ändern.
- **Quadratisches Gitter.** Auf dem quadratischen Gitter werden die Amplituden zwischen den Einfallsrichtungen interpoliert, und eine grobe Schrittweite gibt die Ränder von Blende und Detektor nur ungenau wieder. Bei dicken Proben, schmalen Hellfelddetektoren und großen Aberrationen können sich lokale Intensitäten und Kontrast ändern; prüfen Sie dies mit einem kleineren Wert für **Winkelauflösung**. Auf dem am reziproken Gitter ausgerichteten Gitter wird nichts interpoliert, und die Ränder von Blende und Detektor gehen nach ihrer Fläche ein. Für Au [001] (200 kV, α = 20 mrad, 10 nm, Detektor 30–100 mrad, Cs = 0) betrug der Kontrastfehler bei gleicher **Winkelauflösung** weniger als ein Fünftel des Fehlers auf dem quadratischen Gitter.
- **Negative Intensitäten.** Die genäherte Erfassung der TDS kann negative Intensitäten ergeben, die physikalisch unmöglich sind.

**Beide Methoden**

- **Wiederholte Sonden.** Werden die Einfallsrichtungen mit der Schrittweite Δθ abgetastet, wiederholt sich die berechnete Sonde mit der Periode λ/Δθ (6,3 nm bei 0,4 mrad und 200 kV), so wie sie sich in einer Multislice-Rechnung mit der Größe der periodischen Zelle (Überzelle) wiederholt. Verbreitern sphärische Aberration, Defokus und Probendicke die Sonde auf einen Radius $R$, der größer ist als die Hälfte dieser Periode, überlappen und interferieren die wiederholten Sonden, und der Kontrast kann um einige zehn Prozent falsch sein. Bei „Gemeinsame Matrix“ mit **Winkelauflösung** auf **Auto** wird die Schrittweite so gewählt, dass sie sich nicht überlappen; dieses Problem tritt dann normalerweise nicht auf. Bei fester Schrittweite und bei „Je Richtung“ schätzt ReciPro $R = \max |C_s\theta^3 + (\Delta f + z)\theta|$ für Winkel θ bis α und Tiefen z bis zur Probendicke ab (Δf < 0: Unterfokus). Ist die Schrittweite zu grob, zeigt die Statusleiste eine Warnung, und der Tooltip nennt $R$ und die nötige Schrittweite $\lambda/(2R)$. Das Bild selbst wird nicht verändert. Bei 200 kV, Cs = 1 mm, Scherzer-Defokus und α = 25 mrad zum Beispiel ist $R$ etwa 14 nm, und die Schrittweite muss feiner als etwa 0,09 mrad sein. Bei α = 10 mrad (Standard) ist $R$ etwa 1 nm, und 0,4 mrad genügen. Was Sie ändern sollten, hängt davon ab, was sich ändern lässt:

    - Die **Winkelauflösung** ist eine reine Recheneinstellung. Ein Wert von höchstens $\lambda/(2R)$ beseitigt die Überlappung bei beiden Methoden, ohne die Bedingungen zu ändern. Bei „Gemeinsame Matrix“ genügt auch **Auto**.
    - Der Konvergenzhalbwinkel α lässt sich im Experiment ändern. Ist α größer als der Winkel, der bei diesem Cs die feinste Sonde ergibt (siehe [Empfohlener Konvergenzhalbwinkel](#recommended-alpha)), ist die Sonde auch im Experiment breit, und der Tooltip weist darauf hin. Prüfen Sie, ob α dem Experiment entspricht.
    - Cs und das Verhältnis von Innen- zu Außenwinkel des Detektors sind durch das Gerät festgelegt. Geben Sie die Werte des Geräts ein, statt sie zu ändern, um die Warnung zu vermeiden.
- **Pixelgröße.** Wählen Sie eine Pixelgröße (**Auflösung**) kleiner als $\lambda/(4\sin\alpha)$: 25 pm bei 200 kV und α = 25 mrad, 6,3 pm bei α = 100 mrad. Größere Pixel können die feinsten Einzelheiten, die die Sonde erzeugen kann, nicht zeigen, und auch der Bildmittelwert kann abweichen.
- **Korrektur negativer Pixel.** Nach der Unschärfe durch die Quellgröße setzt ReciPro negative Pixel des elastischen Bilds und des TDS-Bilds getrennt auf 0 und addiert dann beide Bilder. Für jedes Teilbild warnt die Statusleiste, wenn das Minimum vor der Korrektur unter −10⁻⁸ liegt und entweder sein Betrag 5 % des Maximums vor der Korrektur oder die Zunahme des Mittelwerts 1 % des korrigierten Mittelwerts übersteigt. Der Tooltip nennt die Werte. Bei „Gemeinsame Matrix“ war unter den Bedingungen, mit denen die Genauigkeit geprüft wurde, vor dieser Korrektur kein Pixel negativ.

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

Bei „Gemeinsame Matrix“ müssen Sie sich um die Unterteilung des Gitters nicht kümmern. Bei „Je Richtung“ finden Sie in den *Simulationseinstellungen* unter *STEM-Optionen* unterhalb von **Winkelauflösung** die Anzahl der Einfallsrichtungen und ihre Schrittweite, wenn alle Reflexe einschließlich der HOLZ-Reflexe auf dem ausgerichteten Gitter liegen können. Andernfalls steht dort die Unterteilung des quadratischen Gitters und, wenn **EDX-Karten berechnen** aktiviert ist, zusätzlich die empfohlene Unterteilung, zum Beispiel `Gitter: 132² (empfohlen: ≥48²)`. **Winkelauflösung** und Konvergenzwinkel bestimmen das Gitter (siehe [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling)). Bei gröberer Unterteilung kann die Abweichung von der hermiteschen Symmetrie bei ±q die Toleranz überschreiten und zum Abbruch der Berechnung führen. Deshalb erscheint der Wert dann in Orange und ReciPro bittet vor dem Start um Bestätigung.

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

ReciPro berechnet die EDX-Karten im selben Durchlauf und mit derselben [Methode](#calculation-methods) wie das STEM-Bild. Beide Methoden summieren über die Probendicke die Ionisation innerer Schalen, die die Elektronen in der Probe verursachen.

**Gemeinsame Matrix**

- Die Ionisation durch die elastisch gestreuten Wellen und durch die thermisch gestreuten Elektronen wird aus der Elektronenintensität an den Atomen berechnet. Das schließt die Sammlung gestreuter Elektronen nahe den Atomsäulen ein. Die Höhen der Atome bleiben erhalten; auch Kristalle mit langer Periode in Strahlrichtung lassen sich daher berechnen.
- Gegenüber der Frozen-Phonon-Methode wichen die mittleren Intensitäten bei den K-Linien von SrTiO₃ und Forsterit und bei der Sr-L₃-Linie von SrTiO₃ (200 kV, α = 10 mrad, 5–40 nm) um weniger als 0,6 % ab, bei den Au-Linien L₃ und M₅ um weniger als 0,9 %.
- Das schwache Signal eines leichten Elements auf einer benachbarten schweren Säule kann einen Fehler von mehreren Prozent haben. In Kristallen mit Pb war die O-K-Intensität auf den Pb-Säulen (1/7 bis 1/35 der Intensität auf den O-Positionen) um 1–7 % zu hoch.
- Mit $B$ = 0 können auch die EDX-Intensitäten stark von der Wirklichkeit abweichen. Setzen Sie für die Atome geeignete Werte von $B$.

**Je Richtung**

- Die Ionisation durch thermisch diffus gestreute Elektronen wird als $\mu_{00}\left[t-\int_0^t C(\mathbf R,z)\,dz\right]$ addiert. Dabei ist $C(\mathbf R,z)$ der Anteil der Elektronen, die bei der Sondenposition $\mathbf R$ bis zur Tiefe $z$ nicht thermisch diffus gestreut wurden, und $\mu_{00}$ die über die Elementarzelle gemittelte Ionisation pro Tiefeneinheit. Dabei wird angenommen, dass sich die gestreuten Elektronen gleichmäßig über die Elementarzelle verteilen. Tatsächlich bleibt ein Teil von ihnen in der Nähe der Atomsäulen, sodass die Intensitäten bei dicken Proben mit schweren Elementen zu niedrig sind.
- Ist die unter **Wellen** eingestellte Zahl zu klein, kann die Rechnung die Ionisation innerer Schalen in Kernnähe unterschätzen. EDX-Karten erfordern mehr gebeugte Wellen als das STEM-Bild. Für SrTiO₃ [001] mit $B$ = 0,5 Å² (200 kV, α = 25 mrad, 5 nm) lag die mittlere Ti-K-Intensität bei 80 Strahlen um etwa 21 % und bei 160 Strahlen um etwa 12 % unter dem Wert für „Gemeinsame Matrix“. Für O-K lag sie um etwa 6 % bzw. 1 % darunter. Die Abweichung hängt vom Element, von der Schale und der Probendicke ab. Verwenden Sie diese Werte daher nicht als Korrekturfaktoren. Erhöhen Sie die Zahl der gebeugten Wellen, bis sich die Intensitäten nicht mehr ändern.
- **Schichtdicke (TDS)** gibt die Schrittweite für die Integration über die Tiefe vor. Der Integrationsfehler wächst ungefähr proportional zur **Schichtdicke (TDS)**. Bei 1 nm betrug er etwa 2–3 %, bei 2 nm 4–8 % und bei 4 nm 12–23 % (bezogen auf das Intensitätsmaximum, SrTiO₃ bei 39 nm Probendicke). Bei halber Schichtdicke ist der Fehler etwa halb so groß und der Rechenaufwand für die Tiefenintegration etwa doppelt so hoch.

Bei „Je Richtung“ auf dem quadratischen Gitter kann die Aberrationsphase über das Richtungsgitter der Sonde rasch oszillieren, etwa bei Cs = 1 mm mit Scherzer-Defokus und α = 25 mrad. Selbst bei einem feinen Gitter kann ReciPro die STEM-EDX-Berechnung dann mit der Fehlermeldung *non-Hermitian residual* abbrechen. Das verhindert Abtastartefakte von einigen Prozent in der Karte. Verkleinern Sie den Wert für **Winkelauflösung** deutlich und nehmen Sie die längere Rechenzeit in Kauf. Der Mittelwert einer EDX-Karte über eine vollständige Gitterperiode ist theoretisch unabhängig von den Aberrationen. Die Intensitäten einzelner Atomsäulen und der Mittelwert über ein begrenztes Bildfeld hängen dagegen von den Aberrationen ab. Auf dem am reziproken Gitter ausgerichteten Gitter (siehe **Winkelauflösung**) wird nicht interpoliert, daher tritt dieser Fehler dort normalerweise nicht auf. Ist die Schrittweite für die Sonde zu grob, ist die Karte dennoch falsch (siehe die wiederholte Sonde unter [Genauigkeit und Grenzen](#method-accuracy)). Prüfen Sie deshalb, ob ein kleinerer Wert für **Winkelauflösung** dasselbe Ergebnis liefert.

Bei beiden Methoden setzt ReciPro negative Pixelwerte der EDX-Karte auf 0. In der Statusleiste erscheint eine Warnung, wenn der Betrag des kleinsten negativen Pixelwerts 5 % der maximalen Intensität übersteigt oder wenn die Korrektur die mittlere Intensität um mehr als 1 % des korrigierten Mittelwerts erhöht. Der Tooltip zeigt die Einzelheiten für jeden betroffenen Kanal.

---

## Rechenaufwand

Die STEM-Simulation ist rechenaufwendig, daher sollten die folgenden Parameter angemessen gewählt werden.

| Faktor | Auswirkung |
|--------|--------|
| **Konvergenzwinkel** | Größer → mehr Überlappung der CBED-Scheiben → höherer Aufwand |
| **Wellen** („Je Richtung“) | Der Aufwand für die Lösung des Eigenwertproblems wächst mit der dritten Potenz der Strahlzahl (N³) |
| **Kristall und Strahlrichtung** („Gemeinsame Matrix“) | Je größer die Elementarzelle, je niedriger die Symmetrie und je höher die Indizes der Zonenachse, desto mehr Rechenzeit und Speicher sind nötig. |
| **Atomare Auslenkungsparameter** („Gemeinsame Matrix“) | Fehlen sie oder sind sie sehr klein, werden viel mehr Einfallsrichtungen benötigt, und die Rechnung dauert deutlich länger, besonders bei EDX-Karten. |
| **Dicke** („Gemeinsame Matrix“) | Mit der Probendicke nehmen die Strecke, über die sich die Wellen ausbreiten, und die Rechenzeit zu. |
| **EDX-Karten** | Je mehr Kanäle (Element und Schale), desto mehr Rechenzeit und Speicher sind nötig. |
| **Winkelauflösung** | Bei „Gemeinsame Matrix“ ist **Auto** meist am schnellsten. Bei fester Schrittweite wächst die Zahl der Einfallsrichtungen mit dem Kehrwert des Quadrats der Schrittweite. |
| **Größe (B×H)** (Bildpixel) | Bei **Je Richtung** hängt nur die abschließende Realraumsynthese (Pixel × Anzahl der $Q$-Vektoren) davon ab. Die Stufen 1–4 sind unabhängig von der Pixelzahl. |

---

## Bedeutung des Temperaturfaktors

Geben Sie für die thermisch diffuse Streuung in HAADF-STEM für jede Atomlage geeignete Auslenkungsparameter an (isotropes B oder anisotrope Parameter). Sie bestimmen den Debye-Waller-Faktor. Verwenden Sie bekannte Werte, etwa aus der Literatur. Ist der Wert unbekannt, eignet sich $B \approx 0.5\ \text{Å}^2$ für eine Proberechnung. Lagen mit einer Auslenkung von null tragen nicht zur TDS bei. Gilt das für alle Lagen, ist die TDS-Intensität null und das HAADF-Bild wird nicht korrekt berechnet. Dann erscheint in den STEM-Optionen die orangefarbene Meldung **Keine wirksamen atomaren Auslenkungsparameter: Rechnung ohne thermische Schwingung (TDS = 0). Dunkelfeldbilder können stark vom Experiment abweichen.** Die Berechnung ist weiterhin möglich. Die Meldung verschwindet bereits, sobald mindestens eine Lage mit einem Besetzungsgrad ungleich null einen wirksamen positiven Auslenkungsparameter hat. Prüfen Sie daher alle Lagen selbst.

Wie das TDS-Signal berechnet wird, hängt von der [Methode](#calculation-methods) ab. „Gemeinsame Matrix“ verfolgt die thermisch gestreuten Elektronen bis zur Austrittsfläche. „Je Richtung“ verwendet eine lokale Näherung für den Detektorkern und berechnet die Beugung nach der diffusen Streuung nicht. Die lokale Näherung ist bei engen Detektorwinkelbereichen, schweren Elementen und niedrigen Beschleunigungsspannungen weniger genau. Lesen Sie vor der Auswertung absoluter Intensitäten den Abschnitt [Genauigkeit und Grenzen](#method-accuracy).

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

Die normierten Kartenformen stimmen im dünnen Grenzfall für Ti-K und Sr-L auf 1–2 % überein. Die **Summen** unterscheiden sich um ±10–17 %, weil beide Codes ihre Ionisationsquerschnitte aus verschiedenen Quellen beziehen (Bote–Salvat in ReciPro, Allen-Gruppen-Tabellen in py_multislice). In dieser Abbildung (v4.945) fällt das Verhältnis ReciPro / py_multislice zudem mit der Dicke, weil diese Version die Ionisation durch thermisch gestreute Elektronen nicht berücksichtigte. Spätere Versionen berücksichtigen sie. Ohne Aberrationen und mit „Gemeinsame Matrix“ beträgt das Verhältnis der Summen zwischen 3,91 und 62,48 nm 1,10–1,09 für O-K, 0,97–0,94 für Ti-K und 1,00–0,99 für Sr-L (ohne diese Ionisation 1,09–0,90, 0,94–0,71 und 0,93–0,69). Das Verhältnis Ti-K / O-K ist bei 62,48 nm das 0,86-Fache des Verhältnisses von py_multislice. Für Au [001] bei 20 nm (200 kV, 15 mrad, $B$ = 0,6 Å²) erreicht Au-L das 1,02-Fache einer Frozen-Phonon-Rechnung. <!-- 261226Cl 測り直し: 新しい行列共有 -->

Der vollständige Bericht mit den quantitativen Kurven und der Ortsfrequenzanalyse steht als PDF bereit: [Vergleich von STEM-EDX-Simulationen mit py_multislice und ReciPro (v4.945, Ionisationsdatensatz v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Siehe auch

- [HRTEM/STEM-Simulator (Übersicht)](index.md)
- [HRTEM-Simulation](1-hrtem-simulation.md)
- [Potential-Simulation](3-potential-simulation.md)
- [Anhang A3.4 — STEM-Berechnung](../appendix/a3-bloch-wave/stem.md)
