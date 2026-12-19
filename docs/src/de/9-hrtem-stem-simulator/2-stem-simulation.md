# STEM-Simulation

Die **STEM-Simulation (Scanning Transmission Electron Microscopy)** berechnet Bilder der Raster-Transmissionselektronenmikroskopie mit der Bloch-Wellen-Methode.

![Simulator im STEM-Modus](../../assets/cap-de-auto/FormImageSimulator-stem.png)

> Diese Seite listet alle Einstellungen auf, die rechts erscheinen, wenn **Bildmodus = STEM** gewählt ist. Für die Steuerelemente links zur Ergebnisanzeige, Helligkeit und Normierung siehe die [Übersichtsseite](index.md). Nur das STEM-spezifische **Anzeigeziel** wird unten wiederholt.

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

> **Typische Detektoreinstellungen** (jeweils mit einem Klick aus dem Rechtsklick-Menü der STEM-Optionen verfügbar, alle mit Konvergenzwinkel α = 25 mrad):
> BF (0–5 mrad) / ABF (12–24 mrad) / LAADF (26–60 mrad) / HAADF (80–250 mrad)

---

## Probenparameter

![Probenparameter](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.flowLayoutPanelModeSelection.groupBoxSampleProperty.png)

- **Thickness** : Probendicke (nm). Dieser Wert wird im Modus **Serial image** ignoriert.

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

Lege die Geometrie der konvergenten Sonde und des Ringdetektors fest. Jeder Winkel wird rechts auch als Radius im reziproken Raum $\sin\theta/\lambda$ (nm⁻¹) umgerechnet angezeigt.

| Parameter | Beschreibung | Standard / typisch |
|-----------|-------------|-------------------|
| **Konv.-Halbwinkel α** | Halbwinkel der konvergenten Sonde (mrad). Größere Werte ergeben eine feinere Sonde und verändern den Beugungskontrast | 25 mrad (Standard); 15–25 mrad |
| **Ringdetektor — Innen** | Innerer Erfassungs-Halbwinkel des Ringdetektors (mrad). Signal innerhalb dieses Winkels wird ausgeschlossen | 0 (Standard); BF: 0, HAADF: 80 |
| **Ringdetektor — Außen** | Äußerer Erfassungs-Halbwinkel des Ringdetektors (mrad). Signal außerhalb dieses Winkels wird ausgeschlossen | 20 (Standard); BF: 5, HAADF: 250 |
| **Effektive Quellgröße (FWHM)** <!-- 261105Cl 監査: 見出しを numericBoxSTEM_EffectiveSourceSize.HeaderText に合わせた --> | Effektive Größe der Elektronenquelle (pm). Wird nach der Berechnung als Gauß-Faltung auf jedes Elast.-/TDS-/EDX-Bild angewendet. Größere Werte verschmieren das Bild und verringern den Kontrast feiner Details | 20 pm (Standard) |

Die Detektorwinkel gelten nur für das STEM-Referenzbild (Elast. / TDS / Elast. & TDS); STEM-EDX-Karten verwenden sie nicht. Die Standardwerte gelten nur beim ersten Start; danach werden die zuletzt verwendeten Werte wiederhergestellt.

---

## STEM-Optionen (Simulation)

![STEM-Optionen (Simulation)](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSTEMoption2.png)

- **Methode** : wie das Bild berechnet wird: **Auto** (Standard), **Gemeinsame Matrix** oder **Je Richtung**. Siehe [Berechnungsmethoden](#calculation-methods). Die Zeile, die mit „→“ beginnt, zeigt die Methode für die aktuellen Bedingungen: bei Gemeinsame Matrix die Anzahl der Matrizen (bevor die Kristallsymmetrie sie verringert) und ihre Dimension (die Anzahl der Strahlen in einer Matrix), bei Je Richtung gegebenenfalls den Grund, warum Gemeinsame Matrix nicht verwendet werden kann. Felder, die die Methode nicht verwendet, sind ausgeblendet; Einstellungen, deren Änderung Gemeinsame Matrix ermöglichen könnte, bleiben sichtbar.
- **HOLZ-Schichten** (nur Gemeinsame Matrix) : Anzahl der Laue-Zonen höherer Ordnung, die auf jeder Seite der nullten Zone einbezogen werden, **Auto** (Standard) oder 0 bis 3. Siehe [HOLZ-Schichten](#holz-layers).
- **Grenze elast. Streuung** (nur Gemeinsame Matrix) : größter elastischer Streuwinkel in der Rechnung (mrad). Sie tritt an die Stelle von **Wellen**: Eine größere Grenze bringt mehr Strahlen in jede Matrix und verlängert die Rechnung. Sie ist unabhängig vom äußeren Winkel des Detektors. **Auto** schließt transversale Wellenvektoren bis zum Rand der Sonde, $\sin\alpha/\lambda$, plus 20 nm⁻¹ ein, mindestens aber bis 30 nm⁻¹; bei 200 kV und α = 25 mrad sind das etwa 75 mrad. Wenn der Ring der Laue-Zone erster Ordnung einbezogen werden muss, erweitert Auto die Grenze, soweit möglich. Elastische Streuung jenseits der Grenze ist nicht im Bild enthalten: Bei einer Grenze von 75 mrad enthält das Bild eines Detektors von 80–250 mrad nur TDS und ist für ein statisches Gitter null. Der TDS wird über den gesamten Detektor berechnet.
- **Winkelauflösung** : Schrittweite zwischen den Einfallsrichtungen der Sonde (mrad, Standard 0,4). Kleinere Werte tasten die Sonde feiner ab, sind aber langsamer. Gemeinsame Matrix teilt die reziproken Gittervektoren in gleiche Schritte, die höchstens so groß wie dieser Wert sind; die Zeile unter dem Feld zeigt das Ergebnis (zum Beispiel `13,053 Einfallsrichtungen, Schritt 0.388 mrad`). Je Richtung verwendet ein quadratisches $N\times N$-Gitter mit $N=\lceil 2\times1.05\,\alpha/\Delta\alpha\rceil$, von dem nur die Richtungen in einer Scheibe berechnet werden, die etwa 5 % größer als der Konvergenzwinkel ist (Rand für die Interpolation); die Zeile zeigt das Gitter (zum Beispiel `Gitter: 132²`). Bei beiden wächst die Anzahl der Richtungen mit dem Quadrat von $\alpha/\Delta\alpha$. Gemessene Konvergenz: [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling).
- **Schichtdicke (TDS)** (nur Je Richtung) : Schichtdicke der Probe (nm, Standard 1, Bereich 0,1–10), die bei der Berechnung der TDS-Intensität (thermisch-diffus, inelastisch) verwendet wird. Kleinere Werte sind genauer, aber langsamer.
- **Verwendet** (bei Je Richtung **Verwendete Basis**) : Die Zeilen unten im Feld beschreiben die Rechnung des angezeigten Bildes. Bei Gemeinsame Matrix nennen sie die Anzahl der gelösten Matrizen, ihre größte Dimension, die HOLZ-Schichten und die Grenze der elastischen Streuung. Eine orangefarbene Zeile bedeutet, dass der Ring der Laue-Zone erster Ordnung ganz oder teilweise fehlt, obwohl seine geschätzte thermische Dämpfung schwach ist; Hellfeldintensitäten dicker Proben können dann um mehrere Prozent zu hoch sein. Für Je Richtung siehe [Strahlen bei Je Richtung](#per-direction-basis). Einzelheiten erscheinen, wenn du auf die Statusleiste zeigst, oder mit dem Makro `STEM.BasisSummary()`.

---

## Berechnungsmethoden {#calculation-methods}

!!! tip "Für die erste Rechnung"
    Lass **Methode**, **HOLZ-Schichten** und **Grenze elast. Streuung** auf **Auto**. Die Zeile mit „→“ zeigt die Methode vor der Rechnung, und die Zeilen unten im Feld zeigen, was für das angezeigte Bild verwendet wurde. Prüfe die Konvergenz wie unter [Genauigkeit und Grenzen](#method-accuracy) beschrieben, bevor du Intensitäten quantitativ vergleichst.

| | Gemeinsame Matrix | Je Richtung |
|---|---|---|
| Zu lösende Matrizen | Viele Einfallsrichtungen teilen sich eine Matrix | Eine Matrix für jede Einfallsrichtung |
| Gitter der Einfallsrichtungen | Am reziproken Gitter ausgerichtet | Quadratisch |
| Zwischen den Richtungen | Keine Interpolation | Amplituden werden interpoliert |
| Strahlen in einer Matrix | Alle Strahlen innerhalb von **Grenze elast. Streuung** in den durch **HOLZ-Schichten** gewählten Laue-Zonen | Etwa die unter **Wellen** angeforderte Anzahl |
| TDS (Standard) | Verwendet die einzelnen Impulse der beiden interferierenden Wellen; numerische Integration über die Tiefe (Gauß-Legendre) | Lokale Näherung des Detektorkerns; Integration über Schichten |
| Anwendbar auf | Strahl entlang einer niedrig indizierten Zonenachse und senkrecht zur Probenoberfläche; isotrope Auslenkungsparameter oder statisches Gitter | Jede Orientierung, anisotrope Auslenkungsparameter, STEM-EDX |

**Auto** verwendet Gemeinsame Matrix, wenn das möglich ist, sonst Je Richtung. Zusätzlich zu den Bedingungen in der Tabelle verlangt Auto genügend Speicher und eine geschätzte Matrixdimension von höchstens 20 000 (mit TDS außerdem geschätzt höchstens 5000 transversale Wellenvektoren an der Austrittsfläche). Stehen auch die **HOLZ-Schichten** auf Auto, wird die Laue-Zone erster Ordnung nur einbezogen, wenn ihr Ring voraussichtlich sichtbar ist. Werden die Matrizen dadurch zu groß, kehrt ReciPro zuerst zur üblichen Grenze des elastischen Streuwinkels zurück und versucht es dann mit 0 Schichten. Wählst du Gemeinsame Matrix selbst und sie kann nicht verwendet werden, zeigt ReciPro den Grund an und rechnet nicht. Das Makro `STEM.RunInfo()` gibt an, welche Methode für das angezeigte Bild verwendet wurde.

**Warum sich viele Richtungen eine Matrix teilen können.** In einem perfekten Kristall mischen sich einfallende Wellen, deren transversale Wellenvektoren sich um einen reziproken Gittervektor senkrecht zum Strahl unterscheiden, mit demselben Satz gebeugter Wellen. Ihre Lösungen sind verschiedene Spalten einer einzigen Streumatrix und lassen sich gemeinsam berechnen. Dies ist als Blockdiagonalisierung des Problems durch die Translationssymmetrie bekannt. ReciPro bestimmt nur die benötigten Spalten der Streumatrix, indem es die Wellen mit schnellen Fourier-Transformationen (FFT) durch den Kristall propagieren lässt. Die vollständige Strukturmatrix wird weder aufgestellt noch diagonalisiert. Ist das Gitter der Einfallsrichtungen am reziproken Gitter ausgerichtet, wird jede Amplitude, die das Bild benötigt, direkt und ohne Interpolation berechnet. Theorie und Literatur stehen im [Anhang A3.4](../appendix/a3-bloch-wave/stem.md#shared-matrix).

**Beispiel.** Spinell (MgAl₂O₄) entlang [001] bei 200 kV mit α = 25 mrad und einer Winkelauflösung von 0,4 mrad: Die Schrittweite wird 0,388 mrad, und die Sonde enthält 13.053 Einfallsrichtungen. Mit 0 HOLZ-Schichten teilen sie sich 256 Matrizen, etwa 51 Richtungen je Matrix, und durch die Symmetrie des Kristalls bleiben 45 Matrizen zu lösen. Jede Matrix enthält etwa 460 Strahlen; das ist ihre Dimension.

Mit der automatischen Grenze ist jede Matrix größer als die 80 Strahlen von Je Richtung, aber es sind viel weniger Matrizen, und sie müssen nicht diagonalisiert werden. Für dieses Beispiel mit $B$ = 0,5 Å², 20 nm Dicke und einem Hellfeldbild mit 512 × 512 Pixeln brauchte Gemeinsame Matrix auf einem PC mit 16-Kern-Prozessor (AMD Ryzen 9 9950X) 2 s, Je Richtung 2 s mit 80 Strahlen und 22 s mit 300 Strahlen. Das Verhältnis hängt vom Kristall und von den Bedingungen ab; auch die Genauigkeit der Bilder hängt von der Methode und der Zahl der Strahlen ab.

### Genauigkeit und Grenzen {#method-accuracy}

- Je Richtung interpoliert die Amplituden zwischen den Einfallsrichtungen. Das kann lokale Intensitäten und den Kontrast verändern, vor allem bei dicken Proben. Gemeinsame Matrix hat diesen Fehler nicht.
- Bei beiden Methoden gibt eine grobe **Winkelauflösung** die Ränder der Blende und des Detektors schlecht wieder. Das wirkt sich am stärksten bei engen Hellfelddetektoren und großen Aberrationen aus.
- Um ein Ergebnis zu prüfen, verkleinere die **Winkelauflösung** und vergleiche sowohl den Mittelwert als auch den Kontrast des Bildes. Ändere danach **Grenze elast. Streuung** und **HOLZ-Schichten** (Gemeinsame Matrix) oder **Wellen** (Je Richtung).
- Keine der beiden Methoden berechnet die Beugung der Elektronen nach der diffusen Streuung; die Verteilung des TDS über den Streuwinkel ist daher fehlerbehaftet. Die Tabelle vergleicht Gemeinsame Matrix mit einer Frozen-Phonon-Multislice-Rechnung (abTEM) für Si [001] bei 200 kV, α = 25 mrad, $B$ = 0,5 Å² und 40 nm, gemittelt über 16 Sondenpositionen. Der elastische Anteil stimmte vom Hellfeld- bis zum Kleinwinkel-Dunkelfelddetektor auf 1 % überein. Im engen Hellfeld (0–5 mrad) beträgt der berechnete TDS nur 39 % der diffusen Intensität der Referenz; der diffuse Anteil macht dort etwa 2 % der Gesamtintensität aus.

    | Detektor (mrad) | 0–5 | 12–24 | 26–60 | 65–90 | 90–120 |
    |---|---|---|---|---|---|
    | TDS ÷ diffuse Intensität mit Frozen Phonons | 0.39 | 0.92 | 1.07 | 1.08 | 1.00 |

### HOLZ-Schichten {#holz-layers}

Mit 0 wird das Kristallpotential entlang des Strahls projiziert und nur die Laue-Zone nullter Ordnung berechnet. Mit 1 wird die Laue-Zone erster Ordnung auf beiden Seiten einbezogen; bei gleicher Grenze der elastischen Streuung wird die Dimension der Matrizen etwa dreimal so groß, und in unseren Tests dauerte die Rechnung 2–11-mal so lange. Die Tabelle gibt das Verhältnis des Bildmittelwerts mit 0 zu dem mit 1 für acht Kristalle entlang [001] an (Si, SrTiO₃, Al₂O₃, Fe₂O₃, FeS, Au, Quarz und Spinell; 200 kV, α = 25 mrad, $B$ = 0,5 Å², 10–40 nm, beide mit Strahlen bis 30 nm⁻¹). Sie zeigt die Wirkung der Schichten, nicht den Fehler gegenüber einem Experiment.

| Detektor (mrad) | 0–5 | 12–24 | 26–60 | 80–250 |
|---|---|---|---|---|
| Bildmittelwert, 0 ÷ 1 | 0.998–1.006 | 0.994–1.003 | 0.996–1.010 | 1.001–1.047 |

Bei schwachen thermischen Schwingungen werden mehr Elektronen in den HOLZ-Ring gestreut und gehen dem Hellfeld verloren. Für Al₂O₃ mit $B$ = 0,2 Å² war der Hellfeldmittelwert mit 0 höher als mit 1; der Unterschied wuchs mit der Dicke und betrug 1,7 % bei 40 nm.

**Auto** verwendet normalerweise 0. Es schätzt mit $\exp(-B p^2/2)$ ab, wie viel vom Ring erster Ordnung nach der thermischen Dämpfung übrig bleibt; $p$ ist der Radius des Rings für einen Strahl entlang der Zonenachse (nm⁻¹) und $B$ der kleinste Auslenkungsparameter der Atome (nm²; 1 Å² = 0,01 nm²). Beträgt dieser Wert 0,2 oder mehr, wird 1 versucht und, wenn auch die Grenze der elastischen Streuung automatisch ist, die Grenze nach Möglichkeit über den Ring hinaus erweitert. Würden die Matrizen zu groß oder lässt die Zonenachse es nicht zu, wird 0 verwendet. Für absolute Intensitäten bei großen Winkeln vergleiche mit 1 und einer höheren Grenze der elastischen Streuung.

### Strahlen bei Je Richtung {#per-direction-basis}

<!-- 261210Cl 追加 (作者の判断 (1)): 使った基底の 2 行 (根拠: FormImageSimulator.cs:RenewStemBasisLabels、IonizationChannel.cs:StemBasisSummary) -->
<!-- 261211Cl 追加 (作者の判断 12-11「開示を先に」、codex2 の査読 12-11): 3 行目 = 検出器に届く最も低い HOLZ の環 (出口の角の範囲) と、その帯が基底に入る数 (根拠: IonizationChannel.cs:StemBasisSummary.HolzRing・FindHolzRing、閾 0.5 と目安の数は results_261209.md (ar) の較正) -->
- **Verwendete Basis** / **Elastische Strahlen im Ring** : zwei Zeilen unten im Feld, die die Strahlbasis des angezeigten STEM-Bildes beschreiben; bis zur ersten Berechnung zeigen sie „—“. Die erste Zeile gibt die Anzahl der Strahlen an und, in Zonenachse, die Anzahl je Laue-Zonen-Schicht *l*: `l=0` ist die Laue-Zone nullter Ordnung, positives *l* die Seite der Ewald-Kugel, auf der der HOLZ-Ring erscheint (z. B. `Verwendete Basis: 305 Strahlen (l=-1/0/1: 92/121/92)`); abseits einer Zonenachse steht stattdessen „abseits der Zonenachse“. Die zweite Zeile zählt die elastischen Strahlen, deren Mitte im Detektorring liegt, und wie viele davon HOLZ-Strahlen sind. Auf einer Zonenachse nennt eine dritte Zeile darunter den niedrigsten HOLZ-Ring, dessen Strahlen den Detektor erreichen können, und wie viele Strahlen seines Bandes in der Basis sind (zum Beispiel `HOLZ-Ring 111–114 mrad (l=1): 44 von 228 Bandstrahlen`). Das Band sind die Strahlen dieser Schicht, die eine Einfallsrichtung im Sondenkegel exakt anregt ($|Q| \le 2|g_{xy}|\,k\sin\alpha$, eine paraxiale Abschätzung); sie treten zwischen den beiden angegebenen Winkeln aus (von der Mitte bis zum Rand des Kegels, für die exakte Zonenachse), sodass die elastische Intensität des Rings nur über sie ins Bild gelangt. Eine Schicht, deren Reflexe alle den Strukturfaktor null haben (etwa *l* = 2 entlang Si [111]), wird übersprungen, obwohl Mehrfachstreuung ihr noch etwas Intensität geben kann; bei großen Elementarzellen wird das Band aus einer Stichprobe geschätzt und mit „~“ markiert. Solange weniger als die Hälfte des Bandes enthalten ist, sind die zweite und dritte Zeile orange. Orange ist eine Erinnerung, das Ergebnis mit mehr Strahlen zu prüfen, und bedeutet nicht, dass das Ergebnis falsch ist. Die Standardbasis nimmt zuerst die Strahlen mit der größten geschätzten Bedeutung auf, und in Tests bei 200 kV (25 mrad Konvergenz, Detektor 80–200 mrad, Dicke 20–80 nm) war die Abweichung des Bildmittelwerts von einer Referenzrechnung schon klein, bevor die Hälfte des Bandes enthalten war. Si [001] (Ring bei 96–99 mrad, 352 Bandstrahlen): 1,5 % bei 300 Strahlen mit 68 davon, 1,0 % bei 600 mit 128. Au [001] (111–114 mrad, 228 Bandstrahlen): 2,9 % bei 300 mit 44, 1,1 % bei 600 mit 108. Si [111] (*l* = 3, 126–129 mrad): 1,6 % bei 300 ohne einen einzigen. HOLZ-Strahlen (*l* ≠ 0) werden ebenfalls paarweise (g, −g) gewählt und kommen nur hinzu, wenn das Paar bedeutend genug ist: Bei 200 kV und 80 Strahlen nimmt Si [001] 24 und Si [111] 36 auf, Au [001] und SrTiO₃ [001] dagegen keinen. Die Basis enthält beide Seiten der nullten Schicht: Die Kandidatenstrahlen werden unter g → −g abgeschlossen, sodass Schicht −l ebenso viele Strahlen hat wie Schicht +l. Jedes Paar wird nach der Summe seiner Bedeutung in erster Ordnung eingestuft, $\min(1, |U_g/Q_g|)$ gemittelt über den Konvergenzkreis, wobei $Q_g$ die Änderung mit der Einfallsrichtung enthält. Diese Rangfolge legt die Anzahl der Strahlen in jeder Laue-Schicht fest. Die nullte Schicht wird dann nach steigendem $|g|$ in ganzen Schalen gefüllt, einschließlich verbotener Reflexe, die durch Mehrfachstreuung innerhalb der nullten Schicht angeregt werden können; die Gesamtzahl kann daher etwas von der angeforderten abweichen. Die Makro-Eigenschaft `STEM.HolzBothSides = false` kehrt zur einseitigen Basis zurück (vorwiegend die Seite der Ewald-Kugel; in Tests ergab sie auch mit vielen Strahlen einen um einige Prozent zu niedrigen TDS), und das experimentelle `STEM.TdsKernel` wählt den Detektorkern der TDS-Berechnung. Sind diese Optionen gesetzt, nennt die erste Zeile sie. Nach der Berechnung zeigt das Zeigen auf die Statusleiste den Bereich jeder Schicht in der Ebene; die Makrofunktion `STEM.BasisSummary()` liefert dieselbe Aufschlüsselung.

---

## Einzel-/Serienmodus

<!-- 261105Cl 監査: 見出しを画面 (groupBoxSerialImage.Text) と HRTEM のページに合わせた -->
![Einzel-/Serienmodus](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxSerialImage.png)

- **Einzelbild** : berechnet ein STEM-Bild bei der aktuellen Dicke.
- **Serienbild** : erzeugt eine Bildserie mit schrittweise variierter Dicke / Defokus (festgelegt über **Start / Schritt / Anz**; die Liste darunter kann auch direkt bearbeitet werden).

---

## Bildeigenschaften

![Bildeigenschaften](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Größe (B×H)** : Anzahl der Pixel im gerasterten Bild (Standard 512×512). Die Eigenlösung und die Berechnung von $I(Q)$ (Stufen 1–4 in der Statusleiste) hängen nicht davon ab; sie geht nur in die abschließende Synthese des Realraumbildes aus den $I(Q)$-Koeffizienten ein, deren Aufwand proportional zu Pixelzahl × Anzahl der $Q$-Vektoren ist.
- **Auflösung** : Abtastauflösung (pm/px).

---

## Wellen

![Wellen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- **Wird nur von Je Richtung verwendet**; das Feld ist ausgeblendet, wenn Gemeinsame Matrix gilt. Anzahl der für die Bethe-Methode angeforderten Bloch-Wellen (Standard 80). Der Aufwand des Eigenwertproblems wächst mit der dritten Potenz dieser Zahl. **Der Standardwert dient einem schnellen Überblick; prüfe ein Ergebnis, indem du die Anzahl erhöhst.** Die Tabelle zeigt die Abweichung des Bildmittelwerts (TDS und Gesamtintensität, größter Wert über 20–80 nm) von einer Referenzrechnung mit 600–2000 Strahlen, bei 200 kV, 25 mrad Konvergenz-Halbwinkel, einem Detektor von 80–200 mrad und $B$ = 0,5 Å². Einzelne Pixel können stärker abweichen (33 % des Bildmaximums für SrTiO₃ mit 80 Strahlen). Die Referenz selbst ist bei Fe₃O₄ auf etwa 1 % unsicher. Die Abweichungen nehmen nicht immer stetig ab; vergleiche daher mehr als zwei Anzahlen. Kristalle mit großen Elementarzellen (z. B. Orthopyroxen) können 1000 oder mehr benötigen. Bei BF- und ABF-Bildern (0–10 und 11–22 mrad) ergaben 300 Strahlen größte Pixelfehler von 1–2 % für Si und 6–11 % für SrTiO₃, 600 Strahlen 1 % und 2–4 %. Bei EDX-Karten von SrTiO₃ (bis 39 nm Dicke) waren es 3–6 % mit 128 Strahlen und etwa 1 % mit 300. <!-- 261212Cl 変更: 12-12 に替わった既定の基底 (両側・重要度の順) で測り直した値にした。旧い値 (261111Cl) は |g| の順のビームの測定。200 kV・収束半角 25 mrad・80–200 mrad・B 0.5 Å²・20〜80 nm・16×16 画素・方向 64²、参照 N1000〜2000 (Si [111] は旧い規則の N600) -->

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
| **Elastisch** | Bild nur aus elastischer Streuung |
| **TDS** | Bild nur aus thermisch-diffuser Streuung |
| **Elastisch & TDS** | Summe aus elastisch + TDS |
| **EDX** | Karte der charakteristischen Röntgenstrahlung. Die anzuzeigende Linie (z. B. `O-K`) wird in der Combobox darunter gewählt; **EDX gemeinsam** in *Normierung* legt die Kanäle derselben Größe (Schalenkanäle: Vakanzen; Linienserien: Röntgenphotonen) auf einen gemeinsamen Anzeigebereich, sodass das Bild beim Wechsel zwischen ihnen nicht neu skaliert wird |

!!! note
    Alle drei Bilder werden aus dem Realteil der Fourier-Summe rekonstruiert, sodass **Elastisch & TDS** exakt die Summe der beiden anderen ist. Bis Version 4.944 wurde stattdessen der Betrag genommen, was diese Identität zerstörte und die dunklen Pixel leicht aufhellte. Siehe [Rekonstruktion eines reellen Bildes](../appendix/a3-bloch-wave/stem.md#real-image-reconstruction).

!!! note "Pixelwerte"
    **Elastisch**, **TDS** und **Elastisch & TDS** geben den Anteil der einfallenden Elektronen an, der den Detektor erreicht; ein Detektor, der alle Winkel abdeckt, ergibt bei der Dicke 0 den Wert 1. Diese Werte werden in TIFF geschrieben, wenn **Min** / **Max** unter *Normierung* deaktiviert sind, und von der Makrofunktion `STEM.GetImageValues()` zurückgegeben. Bis Version 4.956 wurde durch (div/2)² geteilt (div ist die Zahl der Sondenrichtungen entlang einer Seite des Gitters, `Grid: div²` unter **Winkelauflösung**) statt durch die Zahl der Einfallsrichtungen; die Werte waren daher etwa 2,7-mal größer, mit einem leicht von div abhängigen Faktor. Die angezeigten Bilder ändern sich nicht. Der Detektorbereich schließt seinen inneren Winkel ein und seinen äußeren aus, sodass benachbarte Ringdetektoren einen elastischen Strahl auf ihrer Grenze nicht doppelt zählen.

---

## STEM-EDX-Elementverteilungen {#stem-edx}

![STEM-EDX-Elementverteilungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxSTEMoption1.groupBoxSTEMoption4.png)

Aktiviere **EDX-Karten berechnen**, um Karten der charakteristischen Röntgenstrahlung zusätzlich zum ADF-artigen Bild zu berechnen. Dies ist kein eigener Modus: Die elastischen, TDS- und EDX-Signale entstammen demselben STEM-Lauf, und zwischen ihnen wird anschließend im [STEM-Anzeigeziel](#stem-display-target) ohne Neuberechnung umgeschaltet.

Es gibt keine Elementauswahl. Ist das Kontrollkästchen aktiviert, wird **jeder Element-/Schalen-Kanal berechnet, der für diesen Kristall bei dieser Beschleunigungsspannung berechenbar ist**, und die Zeile unter dem Kontrollkästchen listet sie auf (z. B. `3 Karte(n): O-K, Mg-K, Al-K`). Ein Kanal ist verfügbar, wenn die Beschleunigungsspannung im Bereich 30–400 kV liegt (dem Bereich der mitgelieferten Tabelle), die Ionisationskante darunter liegt und die Schale von den mitgelieferten Daten abgedeckt wird — K: C–Sn (Z = 6–50), L1–L3: Ca–Rn (Z = 20–86), M1–M3: Zn–Rn (Z = 30–86), M4–M5: As–Rn (Z = 33–86); die L- und M-Kanäle summieren die jeweils vorhandenen Unterschalen. Die mitgelieferte Tabelle enthält für jeden Kanal voll relativistische Ionisations-Formfaktoren bis zu einem Streuvektor von 16 Å⁻¹, bei niedriger Beschleunigungsspannung auch weniger weit. Es wird nichts extrapoliert: Wo die Rechnung einen größeren Streuvektor braucht, als eine Tabellenzeile abdeckt, wird der Formfaktor auf null gesetzt und der Kanal in der EDX-Combobox mit ⚠ markiert. Ist kein Kanal verfügbar, wird der Lauf mit einer erklärenden Meldung abgelehnt, statt eine leere Karte zu erzeugen.

Das Richtungsgitter der Sonde wird unter **Winkelauflösung** in *STEM-Optionen (Simulation)* angegeben; solange **EDX-Karten berechnen** aktiviert ist, kommt die empfohlene Unterteilung hinzu, z. B. `Gitter: 132² (empfohlen: ≥48²)`. Dieses Gitter wird durch **Winkelauflösung** und den Konvergenzwinkel festgelegt; siehe [Winkelabtastung der Sonde](../appendix/a3-bloch-wave/stem.md#angular-sampling). Unterhalb der empfohlenen Unterteilung kann das hermitesche ±q-Residuum die Toleranz überschreiten und den Lauf abbrechen; der Wert wird daher orange dargestellt, und vor Beginn der Berechnung erscheint ein Bestätigungsdialog.

!!! warning "Was die Werte bedeuten"
    Für einen Schalenkanal (K, L, M) zeigt die Karte die **Zahl der pro einfallendem Elektron erzeugten Innerschalen-Vakanzen**; eine Fluoreszenzausbeute wird nicht angewandt. Für eine Linienserie (Kα, Kβ, Lα, Lβ, Mα), die berechnet wird, wenn **Linienserien (Kα, Lα…)** aktiviert ist, zeigt sie die **Zahl der pro einfallendem Elektron erzeugten Röntgenphotonen**, in alle Richtungen und vor der Detektion: Fluoreszenzausbeute, Coster-Kronig- und Strahlungskaskaden sowie Linienverzweigung (xraylib 4.2.1) sind berücksichtigt, die Auger-Kaskade nicht. Beides sind Modellgrößen, keine vorhergesagten Röntgenzählraten: Selbstabsorption in der Probe, Raumwinkel des Detektors und Detektoreffizienz werden **nicht** berücksichtigt. Verwende die Karten für die räumliche Verteilung und zum Vergleich von Dicke oder Orientierung, nicht zur absoluten Quantifizierung.

### Detektorparameter (reserviert)

**Selbstabsorption**, **Take-off-Winkel** und **Detektor** sind bereits angelegt, aber deaktiviert: Sie gehören zu dem Detektormodell, das noch nicht implementiert ist. Sie werden angezeigt, damit sich das Panel nicht verschiebt, wenn das Modell hinzukommt. Ihre spätere Wirkung unterscheidet sich grundsätzlich:

| Faktor | Pixel-zu-Pixel-Kontrast innerhalb einer Karte | Verhältnis zwischen Elementkarten |
|---|---|---|
| Selbstabsorption (Take-off-Winkel) | **ändert ihn** | **ändert es** |
| Detektorfenster / Totschicht / Effizienz | kein Einfluss | **ändert es stark** |
| Raumwinkel des Detektors, Strahlstrom, Verweilzeit | kein Einfluss | kein Einfluss |

Die letzte Zeile ist der Grund, warum ReciPro Strahlstrom und Verweilzeit gar nicht erst anbietet: Sie multiplizieren jedes Pixel jeder Karte mit derselben Zahl, kürzen sich in jedem Verhältnis heraus und sind nach der Anzeigenormierung unsichtbar.

### Genauigkeit und Aufwand

STEM-EDX verwendet [Je Richtung](#calculation-methods) und setzt keine zusätzliche Grenze für die Anzahl der Strahlen oder die Schichtdicke. Steht **Methode** auf Auto, wechselt mit **EDX-Karten berechnen** daher auch das STEM-Bild derselben Rechnung zu Je Richtung. Verwende dieselbe Methode und dieselbe Anzahl **Wellen**, um Bilder mit und ohne EDX zu vergleichen.

Die Genauigkeit bleibt dir überlassen, genau wie bei der Wellenanzahl oder der Winkelauflösung. Zur Orientierung: Der Fehler der Tiefenintegration wächst etwa proportional zur **Schichtdicke (TDS)** — rund 2–3 % bei 1 nm, 4–8 % bei 2 nm und 12–23 % bei 4 nm (relativ zum Maximum, SrTiO₃ bei 39 nm). Eine Halbierung der Schichtdicke halbiert den Fehler ungefähr und verdoppelt ungefähr den Aufwand der Tiefenintegration.

Sind Aberrationen gesetzt (z. B. Cs = 1 mm mit Scherzer-Defokus bei α = 25 mrad), oszilliert die Aberrationsphase schnell über das Richtungsgitter der Sonde, und STEM-EDX kann die Ausführung selbst bei feinem Gitter mit einem *non-Hermitian residual*-Fehler verweigern — diese Verweigerung schützt die Karte vor Gitterartefakten von einigen Prozent. Verringere Cs und Defokus (der Rastermittelwert einer EDX-Karte hängt überhaupt nicht von den Aberrationen ab) oder mache die **Winkelauflösung** deutlich feiner und nimm die längere Rechenzeit in Kauf.

---

## Rechenaufwand

Die STEM-Simulation ist rechenaufwendig, daher sollten die folgenden Parameter angemessen gewählt werden.

| Faktor | Auswirkung |
|--------|--------|
| **Konvergenzwinkel** | Größer → mehr Überlappung der CBED-Scheiben → höherer Aufwand |
| **Bloch-Wellen** (Je Richtung) | Aufwand des Eigenwertproblems skaliert mit N³ |
| **Grenze elast. Streuung** (Gemeinsame Matrix) | Die Matrixdimension wächst mit ihrem Quadrat; auch Rechenzeit und Speicherbedarf nehmen zu |
| **HOLZ-Schichten** (Gemeinsame Matrix) | In unseren Tests dauerte 1 2–11-mal so lange wie 0 |
| **Dicke** (Gemeinsame Matrix) | Dicker → die Wellen werden über eine längere Strecke propagiert → längere Rechenzeit |
| **Winkelauflösung** | Feiner → genauer, aber Aufwand skaliert mit N² |
| **Bildpixel (Größe)** | Nur die abschließende Realraumsynthese (Pixel × Anzahl der $Q$-Vektoren); die Stufen 1–4 hängen nicht davon ab |

---

## Bedeutung des Temperaturfaktors

Für die HAADF-STEM-Simulation müssen die Atome einen von null verschiedenen isotropen Temperaturfaktor (Debye-Waller-Faktor) besitzen. Verwende bekannte Werte, etwa aus der Literatur. Ist der Wert unbekannt, kann für eine Proberechnung $B \approx 0.5\ \text{Å}^2$ verwendet werden. Bei einem Temperaturfaktor von null ist die TDS-Intensität null und das HAADF-Bild wird nicht korrekt berechnet.

Wie das TDS-Signal berechnet wird, hängt von der [Methode](#calculation-methods) ab: Standardmäßig verwendet Gemeinsame Matrix die einzelnen Impulse der beiden interferierenden Wellen und Je Richtung eine lokale Näherung des Detektorkerns, die bei engen Detektoren, schweren Elementen und niedrigen Beschleunigungsspannungen weniger genau ist. Keine der beiden Methoden berechnet die Beugung nach der diffusen Streuung. Lies [Genauigkeit und Grenzen](#method-accuracy), bevor du absolute Intensitäten verwendest.

| Detektor | Bereich | Hauptbeitrag |
|----------|-------|-------------------|
| BF, ABF | Innerhalb des Konvergenzwinkels | Elastisch |
| LAADF, HAADF | Außerhalb des Konvergenzwinkels | Inelastisch (TDS) |

---

## Vergleich mit Dr. Probe

Es wurde bestätigt, dass die STEM-Simulationen von ReciPro eng mit der weit verbreiteten Dr.-Probe-GUI (v1.10) übereinstimmen. Die folgende Abbildung vergleicht die beiden für BF-, ABF-, LAADF- und HAADF-Detektoren über eine Dickenserie (2.96–60.05 nm), sowohl aberrationsfrei (links) als auch mit Cs = 0.2 mm, Defokus = −25.9 nm (rechts). Die beiden Programme stimmen über alle Detektortypen und Dicken hinweg überein. Der Vergleich wurde mit ReciPro v4.854 durchgeführt, vor späteren Änderungen an der Strahlbasis und der Normierung.

![STEM-Simulationsvergleich: Dr. Probe vs ReciPro](../../assets/references/STEM_DrProbe_comparison.png)

Ein ausführlicherer Bericht ist als PDF verfügbar: [Vergleich von STEM-Simulationen durch Dr.-Probe-GUI (v1.10) und ReciPro (v4.854)](https://github.com/seto77/ReciPro/files/10976084/ComparisonSTEMsimulations.pdf).

---

## Vergleich mit py_multislice

Die STEM-EDX-Karten von ReciPro wurden außerdem gegen [py_multislice](https://github.com/HamishGBrown/py_multislice) geprüft, einen unabhängigen Multislice-/Frozen-Phonon-Code. Die Abbildung vergleicht O-K-, Ti-K- und Sr-L-Karten von SrTiO₃ [001] bei 200 kV über eine Dickenserie (3,91–62,48 nm), aberrationsfrei (links) und mit Cs = 0,2 mm, Defokus = −25,9 nm (rechts).

![STEM-EDX-Simulationsvergleich: py_multislice vs. ReciPro](../../assets/references/STEM_EDX_pyms_comparison.png)

Die normierten Kartenformen stimmen im dünnen Grenzfall für Ti-K und Sr-L auf 1–2 % überein. Die **Summen** unterscheiden sich um ±10–17 %, weil beide Codes ihre Ionisationsquerschnitte aus verschiedenen Quellen beziehen (Bote–Salvat in ReciPro, Allen-Gruppen-Tabellen in py_multislice). Das Verhältnis ReciPro / py_multislice fällt zudem mit der Dicke, da ReciPros absorptives Modell thermisch gestreute Elektronen entfernt, während sie im Frozen-Phonon-Modell weiter ionisieren — das quantifiziert den praktischen Fehler der absorptiven Näherung für EDX.

Der vollständige Bericht mit den quantitativen Kurven und der Ortsfrequenzanalyse steht als PDF bereit: [Vergleich von STEM-EDX-Simulationen mit py_multislice und ReciPro (v4.945, Ionisationsdatensatz v3.0.0)](../../assets/references/STEM_EDX_pyms_comparison.pdf).

---

## Siehe auch

- [HRTEM/STEM-Simulator (Übersicht)](index.md)
- [HRTEM-Simulation](1-hrtem-simulation.md)
- [Potential-Simulation](3-potential-simulation.md)
- [Anhang A3.4 — STEM-Berechnung](../appendix/a3-bloch-wave/stem.md)
