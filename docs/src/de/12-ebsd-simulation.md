# EBSD-Simulation

Der **EBSD-Simulator** simuliert die mittels Elektronenrückstreubeugung (EBSD) in einem Rasterelektronenmikroskop (REM) erhaltenen Beugungsmuster — Kikuchi-Muster — anhand dynamisch-theoretischer Berechnungen. Er berechnet die Winkel-/Energie-/Tiefenverteilung der rückgestreuten Elektronen (BSE) mittels einer Monte-Carlo-Simulation, erstellt ein dynamisches (Bloch-Wellen-)**Master-Pattern** des Kristalls und projiziert es für die aktuelle Kristallorientierung auf den Detektor. Ein experimentelles EBSD-Bild kann ebenfalls geladen und **indiziert** werden: Die Orientierung, die es am besten erklärt, wird automatisch gesucht ([Experimentelles Bild](#experimentelles-bild)).

![EBSD-Simulator](../assets/cap-de-auto/FormEBSD.png)

Das Fenster besitzt drei Spalten.

- **Links** : Simulationsbedingungen. Die Registerkarten wählen **Geometrie** (Proben-/Detektorgeometrie und eine 3D-Ansicht), **BSE-Verteilung** (Verteilungen der rückgestreuten Elektronen) und **Overlays** (Kikuchi-Linien und weitere Beschriftungen).
- **Mitte** : das EBSD-(Kikuchi-)Muster für die aktuelle Kristallorientierung. Darunter wählen die Registerkarten **Simuliertes Bild** und **Experimentelles Bild**.
- **Rechts** : das orientierungsunabhängige Master-Pattern in den Registerkarten **2D** und **3D**.

Die Statusleiste am unteren Rand zeigt den Fortschritt der laufenden Berechnung und eine Zusammenfassung ihres Ergebnisses. Ist das Fenster schmal, wird eine lange Meldung am rechten Rand abgeschnitten; wenn Sie den Mauszeiger darauf bewegen, erscheint die ganze Meldung.

---

## Menü „Datei“

![Menü „Datei“ (englische Oberfläche)](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Menüpunkt | Funktion |
|------|--------|
| **Experimentelles Bild laden...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Eine TIFF-, PNG-, BMP- oder JPEG-Datei als experimentelles EBSD-Bild laden. Sie können die Datei auch auf das Fenster ziehen (siehe [Experimentelles Bild](#experimentelles-bild)) |
| **Master-Pattern laden...** / **Master-Pattern speichern...** | Wie **Laden** / **Speichern** unter dem Master-Pattern (siehe [Master-Pattern](#master-pattern)) |
| **Video des Master-Patterns speichern...** | Wie **Video speichern** auf der Registerkarte **3D** des Master-Patterns |
| **EBSD-Muster speichern...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **EBSD-Muster kopieren** | Wie **Speichern** / **Kopieren** über dem EBSD-Muster |
| **Schließen** | Fenster schließen |

---

## Tastatur- & Maus-Kurzbefehle

Für das EBSD-Muster (Kikuchi-Muster) in der Mitte und die Ansichten des Master-Patterns rechts gelten unterschiedliche Mausfunktionen.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Muster nahe der Mitte links ziehen | Kristall kippen |
| Im äußeren Bereich des Musters links ziehen | Kristall drehen |
| Mausrad auf / ab auf dem Muster | Hineinzoomen (×2) / Herauszoomen (×1/2) am Cursor |
| Rechtsklick / Rechtsziehen eines Rahmens auf dem Muster | Herauszoomen (×1/1,2) / in den Rahmen hineinzoomen |
| Doppelklick auf das Muster | Die Detektor-Teilzelle unter dem Cursor auswählen und ihre Statistik anzeigen (bei eingeschalteter Auswahl **Zone axis**: eine Zonenachse hinzufügen; siehe [Zonenachsen-Auswahl](#zone-axis-picking)) |
| Bilddatei auf das Fenster ziehen oder <kbd>CTRL</kbd>+<kbd>O</kbd> | Datei als experimentelles EBSD-Bild laden |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | EBSD-Muster speichern (wie **Speichern** über dem Muster) |
| In einer 3D-Ansicht (Geometrie / Master-Kugel) links ziehen | Drehen |
| Rechts ziehen oder Mausrad in einer 3D-Ansicht | Zoomen |
| <kbd>CTRL</kbd> + Rechtsdoppelklick in einer 3D-Ansicht | Orthografisch / perspektivisch umschalten |
| Ziehen / Mausrad auf dem 2D-Master-Pattern | Bild verschieben / zoomen |

Diese Kombinationen finden Sie auch im Menü **Tastenkürzel-Hinweise**.

Die 3D-Ansichten verwenden die standardmäßige [Ansichtsnavigation](21-shortcuts.md) von ReciPro (Verschieben deaktiviert).

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für einen Überblick über alle Fenster.

---

## Arbeitsablauf

Das Drücken von **Master-Pattern erstellen** führt die folgenden Schritte der Reihe nach aus.

1. **Monte-Carlo-BSE-Simulation** : Anhand der aktuellen Kristallzusammensetzung, Dichte, Beschleunigungsspannung und Probenkippung werden 5 Millionen einfallende Elektronen innerhalb der Probe verfolgt (elastische Streuung: Mott/NIST-Wirkungsquerschnitte; inelastische Streuung: Modell der dielektrischen Antwort). Dies liefert die gemeinsame Verteilung von *Tiefe der Rückstreuquelle × Austrittsrichtung × Austrittsenergie* der rückgestreuten Elektronen. Haben sich die für den Elektronentransport maßgeblichen Bedingungen seit der letzten Rechnung nicht geändert, wird deren Ergebnis wiederverwendet.
2. **Automatische Bereichswahl** : Aus dieser Verteilung werden der Energiebereich (von der Einfallsenergie abwärts bis etwa zur Einfallsenergie abzüglich des 95. Perzentils des Energieverlusts) und der Tiefenbereich, die in der dynamischen Berechnung verwendet werden, automatisch festgelegt. Die Tiefe ist hier die im Master-Pattern verwendete Dicke, also die entlang der Austrittsrichtung gemessene Weglänge (Quelltiefe ÷ cos χ, wobei χ der Winkel zwischen Austrittsrichtung und Normale der Probenoberfläche ist). Der Tiefenbereich reicht bis zum 99,9. Perzentil dieser Weglänge für die Elektronen, die den Detektor erreichen (auf zwei signifikante Stellen aufgerundet), und ist in 40 ungleiche, zur Oberfläche hin feinere Schritte geteilt.
3. **Master-Pattern erstellen** – Für jede Kombination aus Energie und Tiefe berechnet ReciPro mit der Bloch-Wellen-Methode die Rückstreubeugungsintensität in jeder Richtung. Das Ergebnis wird auf einem flächentreuen Roşca–Lambert-Gitter gespeichert.
4. **Projektion auf den Detektor und Gewichtung** – Für die aktuelle Kristallorientierung liest ReciPro bei jeder Energie und Tiefe für jedes Detektorpixel die Intensität der zugehörigen Richtung aus dem Master-Pattern ab. Bei aktivierter BSE-Gewichtung werden diese Beiträge entsprechend der Verteilung von Austrittsrichtung, Energie und Quelltiefe zum Kikuchi-Muster kombiniert.

Solange **Energie- und Tiefenbereich automatisch aus MC** aktiviert ist (Standard), werden die Bereiche in den Schritten 1–2 automatisch bestimmt. Die Felder sind dann schreibgeschützt. Deaktivieren Sie die Option, um eigene Bereiche vorzugeben. Die Monte-Carlo-Simulation lässt Ihre Eingaben dann unverändert. Sie werden gespeichert und beim nächsten Start wiederhergestellt. <!-- 261106Cl 作者の決定 C11 --> ReciPro lehnt Bereiche ab, wenn die Untergrenze nicht kleiner als die Obergrenze ist oder eine Energie die Einfallsenergie der Elektronen übersteigt. Letzteres wird vor dem Start der Monte-Carlo-Simulation geprüft. Auch eine Energieobergrenze unterhalb der automatischen Untergrenze oder eine Tiefenuntergrenze auf oder über der automatischen Obergrenze ist unzulässig. Eine Meldung nennt den Grund und die betreffenden Werte. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Geometrie

### SEM & Probenbedingungen

![SEM & Probenbedingungen](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energie** : Energie der einfallenden Elektronen (keV). Der Wert wird beim nächsten Start wiederhergestellt, zusammen mit von Hand eingegebenen Energie- und Tiefenbereichen. <!-- 261106Cl 仕上げ R3 D4: FormEBSD.AcceleratingVoltageKV をレジストリに保存 -->
- **Wellenlänge** : Elektronenwellenlänge, gekoppelt an **Energie**. **Unit** wählt Å oder nm.
- **Probenkippung** : Probenkippwinkel (typisch −70°). Die starke Kippung bei EBSD erhöht die Ausbeute an rückgestreuten Elektronen. Eine Änderung verwirft die Monte-Carlo-Ergebnisse (die BSE-Verteilungen und ihre Gewichte; führen Sie **Simulieren** erneut aus); das Master-Pattern hängt nicht von der Kippung ab und bleibt erhalten. <!-- 261106Cl 作者の決定 F17 -->

### EBSD-Geometrie

![EBSD-Geometrie](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Der Detektor (Leuchtschirm) ist ein Rechteck, das durch eine Pixelzahl und eine Pixelgröße definiert ist.

- **Größe und Neigung** : **Neigung** ist die Neigung des Detektorschirms (°), gemessen von der horizontalen Ebene (senkrecht zum Strahl): 0° = waagerechter Schirm, 90° = senkrechter Schirm (Standard). **Breite** und **Höhe** sind die Anzahl der Detektorpixel. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Auflösung** : die physikalische Größe eines Detektorpixels (mm/px). Die physikalische Detektorgröße beträgt somit Breite × Auflösung mal Höhe × Auflösung.
- **Koordinaten des Detektorzentrums** : Position **X**, **Y**, **Z** der Detektormitte relativ zum Strahlauftreffpunkt (mm), im Bezugssystem des Mikroskops (Laborsystem). **Y** ist der horizontale Versatz senkrecht sowohl zum Strahl (Z) als auch zur Kippachse der Probe (X), keine Richtung innerhalb der gekippten Probenoberfläche. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y und Z bestimmen zusammen mit der Neigung die Kameralänge; X ist der Links-rechts-Versatz.

Beim Laden eines experimentellen Bildes werden **Breite** und **Höhe** auf die Bildgröße gesetzt, sodass ein Detektorpixel einem Bildpixel entspricht (**Auflösung** bleibt unverändert).

Die Geometrie lässt sich in der 3D-Ansicht auf der Registerkarte **Geometrie** inspizieren.

![3D-Geometrie](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

Die graue Platte ist die Probe, die grüne rechteckige Platte ist der Detektor, und das violette **+Z (=beam)** ist der einfallende Strahl. Die Kristallachsen **a / b / c** (fest mit der Probe verbunden) werden ebenfalls angezeigt. Die Schaltflächen **Vogelperspektive**, **Flächennormale**, **X-Achse (Drehachse)** und **Z-Achse (Strahlrichtung)** richten die Ansicht an Standardrichtungen aus. Siehe [Anhang A1. Koordinatensysteme](appendix/a1-coordinate-system/2-diffraction.md) für die Definitionen der Koordinatensysteme.

---

## BSE-Verteilung

![BSE-Verteilung](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

Die Registerkarte **BSE-Verteilung** zeigt die Monte-Carlo-Verteilungen der rückgestreuten Elektronen. Verwenden Sie **Simulieren**, um sie neu zu berechnen. Es läuft immer nur eine Monte-Carlo-Rechnung: Solange eine läuft (gestartet mit **Simulieren** oder durch den ersten Schritt von **Master-Pattern erstellen**), startet **Simulieren** keine weitere, und die Statusleiste bittet Sie zu warten oder **Stopp** zu drücken. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- Das **Stereonetz** zeigt die Winkelverteilung der rückgestreuten Elektronen als Histogramm der Austrittsrichtungen. Die Mitte entspricht der Oberflächennormalen. Die gelbe Umrandung kennzeichnet den rechteckigen Bereich, den der Detektor erfasst. Mit **Achsen zeichnen** blenden Sie die Kristallachsen ein. Mit **Min**, **Max** und **Farbe** stellen Sie die Farbskala ein, mit **Auflösung** die nominelle Winkelauflösung des Histogramms. Der Radius der flächentreuen Projektion wird gleichmäßig unterteilt. Die Winkelbreite hängt daher von der Lage ab.
- **ΔE (keV)** : Energieverlustverteilung der rückgestreuten Elektronen.
- **Tiefe (nm)** : Verteilung der Quelltiefe der nachgewiesenen rückgestreuten Elektronen, wie sie durch **Quelltiefe (MC)** definiert ist (Standard: das letzte inelastische Streuereignis) — dieselbe Tiefendefinition, die das Master-Pattern gewichtet.

Diese Verteilungen werden von derselben Monte-Carlo-Engine wie bei [Elektronenbahnen](8-electron-trajectory.md) berechnet und dienen der Gewichtung des Master-Patterns. Ein Wechsel des Kristalls oder der Beschleunigungsspannung verwirft diese Ergebnisse zusammen mit dem Master-Pattern (eine Änderung bei geschlossenem Fenster wird beim erneuten Öffnen wirksam); die Statusleiste meldet, was verworfen wurde. Ein Doppelklick auf das Diagramm **ΔE** oder **Tiefe** kopiert seine Werte als Text (x und y, tabulatorgetrennt) in die Zwischenablage. <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Overlays

![Overlays](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Die Registerkarte **Overlays** konfiguriert die auf dem EBSD-Muster gezeichneten Beschriftungen.

- **Hintergrundfarbe** : Hintergrundfarbe.
- **Detektorumriss** : die Detektorumrandung. **Rahmen anzeigen** (das gelbe Rechteck am Detektorrand) / **Raster anzeigen** (Teilungsgitter).
- **Kikuchi-Linien anzeigen** : Kikuchi-Linien zeichnen. **Linienbreite** / **Farbe** sowie **Strukturfaktoren auf Kikuchi-Linien-Intensität anwenden** (je schwächer der Reflex, desto näher liegt die Linienfarbe an der Hintergrundfarbe).
- **Kikuchi-Linien-Kriterien** bestimmen, welche Linien erscheinen. Bei **Strukturfaktor** werden die Reflexe nach abnehmendem Betrag des Strukturfaktors ausgewählt. Die Anzahl geben Sie unter **Max.** an. Unmittelbar folgende symmetrieäquivalente Reflexe werden an der Auswahlgrenze ebenfalls einbezogen. **1/d-Grenzwert** wählt Reflexe mit 1/d unterhalb des Grenzwerts (nm⁻¹) aus. Beim Umschalten werden die Linien sofort neu gezeichnet. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Kikuchi-Linien-Indizes anzeigen** : Indizes der Kikuchi-Linien (Bänder) anzeigen.
- **Zonenachsen-Indizes anzeigen** : Zonenachsenindizes anzeigen.
- **Texteinstellungen** : **Textgröße** / **Farbe** der Indexbeschriftungen.

---

## Master-Pattern

![Master-Pattern](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Das Master-Pattern ist die Rückstreubeugungsintensität über alle Richtungen, im Voraus durch die dynamische Theorie mit **Master-Pattern erstellen** berechnet (**Stopp** bricht die laufende Berechnung ab).

Hat ein Atomplatz keinen Auslenkungsparameter (B nicht gesetzt oder praktisch null), verwenden die Monte-Carlo-Rechnung und das Master-Pattern für diesen Platz ein isotropes B = 0,5 Å². Es erscheint kein Dialog, und der Kristall selbst bleibt unverändert. Die Statusleiste zeigt einen Hinweis wie *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, und die Namen der Plätze werden in der gespeicherten Master-Pattern-Datei (`*.rpmp`) festgehalten. Mit B = 0 würden diese Plätze nicht zur Absorption durch thermisch diffuse Streuung beitragen, und hätten alle Plätze B = 0, wäre das Master-Pattern mit **Nichtlokale Quelle** leer. Plätze mit anisotropen Parametern (Bij) bleiben unverändert. Sind die tatsächlichen Werte bekannt, geben Sie sie im Hauptfenster ein. Um B = 0,5 Å² in den Kristall selbst zu schreiben, damit auch die anderen Berechnungen diesen Wert verwenden, klicken Sie auf **B ergänzen** (nur sichtbar, wenn es solche Plätze gibt).

Für EBSD allein ist keine Änderung am Kristall nötig. **Speichern Sie bei Bedarf zuerst das Masterpattern.** Wenn Sie **B ergänzen** mit **OK** bestätigen, wird der Kristall geändert und das aktuelle Masterpattern samt Monte-Carlo-Ergebnissen gelöscht.

Mit **Speichern** sichern Sie das aktuelle Master-Pattern in einer Datei (`*.rpmp`, ReciPro Master Pattern). Falls die Daten der Monte-Carlo-Elektronen vorliegen, werden sie mitgespeichert. Mit **Laden** lesen Sie die Datei ein und ersparen sich die Neuberechnung. Kristall (Elementarzelle, Atome und B) und Beschleunigungsspannung müssen übereinstimmen. Bei Abweichungen zeigt ReciPro den Grund an. Dateien aus der aktuellen Version enthalten auch den Kristall. Sie können ihn in die Kristallliste übernehmen, die Beschleunigungsspannung einstellen lassen und die Datei laden. Aus Dateien der Version 4.954 lässt sich der Kristall nicht wiederherstellen. Wählen Sie in diesem Fall vor dem Laden denselben Kristall aus. Enthält die Datei die Monte-Carlo-Elektronen und stimmen Probenneigung und Energieschwelle mit den aktuellen Werten überein, entfällt die erneute Monte-Carlo-Simulation. Dafür müssen auch die Einstellungen des Elektronentransports und die Zahl der einfallenden Elektronen gleich sein. Das Ergebnis ist dann bei jedem Laden exakt gleich. Dateien, die mit v.4.957 oder früher gespeichert wurden, enthalten die Einstellungen des Elektronentransports nicht; für sie wird die Monte-Carlo-Simulation erneut ausgeführt. Auch Dateien, die mit einem älteren physikalischen Modell berechnet wurden, werden geladen. In diesem Fall erscheint eine Warnung in der Statusleiste. Um das aktuelle Modell zu verwenden, berechnen Sie das Master-Pattern neu. Bei einer Gittergröße von 512 ist die Datei etwa 0,6–0,8 GB groß und lässt sich in etwa einer Sekunde laden. Dateien aus Versionen vor 4.954 sind etwa 1,3 GB groß und bleiben lesbar. Seit Version 4.955 verwendet ReciPro beispielsweise für neutrale Atome die elastischen Streufaktoren nach Kirkland anstelle der Werte nach Peng. Beim Laden älterer Dateien bleiben die Werte nach Peng erhalten. Sie werden nicht neu berechnet.

- Registerkarte **2D** : flächentreue (Lambert-)Projektion einer Halbkugel. **Halbkugel** wählt die projizierte Halbkugel (+Z / −Z).
- Registerkarte **3D** : eine Kugel mit darauf abgebildeter Intensität. Sie kann mit der Maus gedreht werden, und ein Einschub oben links zeigt die synchronisierten Kristallachsen (a/b/c). Mit **Achsenbeschriftungen** und **Achsenpfeile** blenden Sie Beschriftungen und Pfeile ein oder aus. **Blick entlang** richtet die Ansicht entlang der daneben eingegebenen Zonenachse [u v w] aus.
- **Energie** / **Tiefe**-Schieberegler : wählen die als Vorschau angezeigte Energie-/Tiefenscheibe.
- Jede Ansicht kann mit **Kopieren** in die Zwischenablage übertragen werden.
- **Video speichern** (Registerkarte **3D**) : speichert ein Video (MP4) des rotierenden sphärischen Master-Patterns. Drehrichtung, Geschwindigkeit, Dauer, fps und Qualität werden im selben Dialog „Movie setting“ wie in der [Strukturansicht](5-structure-viewer.md) eingestellt. Es dreht sich nur diese 3D-Ansicht; die Kristallorientierung (die Euler-Winkel im Hauptfenster) bleibt unverändert.

![Master-Pattern, Registerkarte 3D](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Dynamische Simulationsparameter

![Dynamische Simulationsparameter](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Anzahl gebeugter Wellen** : Gewünschte Anzahl gebeugter Strahlen für die Bloch-Wellen-Berechnung. Eine höhere Zahl kann die Genauigkeit verbessern und erhöht den Rechenaufwand. Standard ist 32. Lage und Breite der Bänder folgen aus der Geometrie und sind schon mit wenigen Wellen erkennbar. Für verlässliche Bandintensitäten sind wesentlich mehr Wellen nötig. In einem Test an Si bei 20 keV (eine Energie, tiefengewichtete Ausbeute) wichen 32 Wellen um bis zu 27 % und 64 Wellen immer noch um bis zu 26 % von einer Rechnung mit 300 Wellen nach der genaueren Dressed-Tail-Methode ab. Um Intensitäten zu vergleichen, erhöhen Sie die Anzahl auf mehrere Hundert und prüfen Sie, ob sich das Ergebnis noch ändert.
- **Raster** : Auflösung des Master-Pattern-Gitters (Pixel pro Seite, 64–8192; Standard 384). Ein feineres Raster zeigt dünnere Linien und schärfere Bandkanten, aber Rechenzeit und Speicherbedarf des Master-Patterns wachsen mit dem Quadrat dieses Werts: Das Master-Pattern mit 256 benötigt etwa die halbe Zeit von 384 und eignet sich für Kristalle niedriger Symmetrie oder bei knappem Speicher. Sehr feine Raster benötigen enorm viel Speicher (bei den voreingestellten 16 Energien × 40 Tiefen etwa 31 GB bei 2048, 118 GB bei 4096 und 466 GB bei 8192; davon entfallen etwa 70 % auf das fertige Master-Pattern selbst), sodass die Anzahl der Energie- und Tiefenschritte drastisch verringert werden muss, bevor sie nutzbar sind. Reicht der Speicher nicht aus, zeigt die Statusleiste „MasterPattern failed“ und empfiehlt ein kleineres Raster.
- **Energie- und Tiefenbereich automatisch aus MC** (standardmäßig aktiviert) legt die beiden folgenden Bereiche anhand der Monte-Carlo-Simulation fest. Die Felder sind dann schreibgeschützt. Wenn Sie die Option deaktivieren, verwendet ReciPro für das Master-Pattern die von Ihnen eingegebenen Bereiche (siehe [Arbeitsablauf](#arbeitsablauf)). Die Einstellung und die manuell festgelegten Bereiche bleiben beim nächsten Start erhalten. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Energie** … **bis** … **Schritt** … : integrierter Energiebereich und Schrittweite (keV); aus dem Monte-Carlo-Ergebnis automatisch festgelegt, solange das obige Kontrollkästchen aktiviert ist.
- **Tiefe** … **bis** … **Schritt** … : integrierter Tiefenbereich und Schrittweite (nm), gemessen als Weglänge entlang der Austrittsrichtung; ebenfalls automatisch festgelegt. Die automatisch gesetzten Tiefen sind ungleichmäßig verteilt; die Felder zeigen daher den flachsten Punkt, das obere Ende und das erste Intervall als Richtwerte. Wenn Sie die automatische Bereichswahl deaktivieren und die Werte eingeben, werden die Tiefen gleichmäßig mit der angegebenen Schrittweite verteilt.
- **Nicht-lokale Absorption** : berechnet für jede Richtung einzeln, wie die thermisch diffuse Streuung die Elektronenwellen im Kristall abschwächt. Das kann genauer sein, die Berechnung des Master-Patterns dauert aber deutlich länger.
- **Nichtlokale Quelle** (Standard an) : ersetzt die am Atomort lokalisierte Rückstreuquelle durch die nichtlokale Form des absorptiven Potentials (U'_back, über die rückwärtige Hemisphäre integriert). Beide verwenden denselben physikalischen Wirkungsquerschnitt; es ist ein Modellwechsel, kein additiver Untergrund.
- **Quelltiefe (MC)** : welches Monte-Carlo-Ereignis die Tiefe der kohärenten Rückstreuquelle für die (Energie × Tiefe)-Gewichtung festlegt: das letzte inelastische Ereignis (Standard), das letzte Transportereignis beliebiger Art oder der letzte Kohärenzverlust. Im letzten Fall setzt ein Ereignis die Quelle nur zurück, wenn es lokalisiert genug ist, um Welches-Atom-Information in der Probe zu hinterlassen: elastische Ereignisse mit der thermisch-diffusen Wahrscheinlichkeit 1 − exp(−2B s²) aus dem Debye-Waller-Faktor (kohärente Bragg-Streuung nicht), inelastische Ereignisse bei Rumpf-/Hochverlust-Anregungen immer und bei Valenzanregungen nur mit dem Anteil, dessen Impulsübertrag den Plasmon-Cutoff q_c = ω_p/v_F übersteigt (Plasmonen und delokalisierte Elektron-Loch-Paare erhalten den Bloch-Zustand). Flachere Quellen tragen schwächere Kikuchi-Modulation, sodass die letzte Option den diffusen Untergrund allein aus dem Transport festlegt, ohne freien Parameter. Bei einem Wechsel ordnet ReciPro die gespeicherten Elektronen neuen Klassen zu, ohne die Monte-Carlo-Simulation zu wiederholen.
- **Kontrast fällt mit Energieverlust** (Standard an; bleibt für den nächsten Start erhalten, $E_c$ nicht; $E_c$ = 0,8 keV mit asymmetrischer Gaußverteilung und 0,9 keV mit Histogramm + A je Elektron) : skaliert den Kikuchi-Kontrast jeder Energiescheibe mit $A(E) = \exp[-(E_0 - E)/E_c]$, wobei $E_0$ die Strahlenergie und $E$ die Austrittsenergie ist, und verschiebt den verlorenen Anteil in einen flachen, richtungsgemittelten Sockel, sodass die Helligkeit ohne Bandkontrast unverändert bleibt. Elektronen mit großem Energieverlust tragen kaum zum scharfen Kikuchi-Kontrast bei. Ohne diese Korrektur behält jede Energiescheibe ihren vollen Kontrast. In einem Test mit Si004 bei 20 kV, gaußförmiger Energieverteilung und über den Detektor gemittelten Gewichten betrug der Median des Bandbreitenverhältnisses über alle Reflexe etwa 1,12 gegenüber monochromatischen Elektronen bei $E_0$. $E_c$ ist ein effektiver Parameter und keine Materialkonstante; kleinere Werte bedeuten stärkere Dämpfung. Der Standardwert 0,8 keV der asymmetrischen Gaußverteilung beruht auf einer Kalibrierung unter den ursprünglichen Rechenbedingungen an die Bandbreiten eines gemessenen Si-Musters bei 20 kV (Datensatz Si004; effektives Wellenlängenverhältnis α ≈ 1,017). Kalibrierte Werte hängen vom Material und von den verwendeten Reflexen ab; für Botallackit ergaben sich je nach Reflexauswahl etwa 0,43–0,71 keV. Für quantitative Vergleiche der Bandbreiten sollte $E_c$ neu kalibriert werden, wenn sich das Energie-/Tiefengitter, das Syntheseverfahren oder das Bewertungsmaß ändert. Eine Änderung gewichtet nur die vorhandenen Scheiben neu, ohne Master-Pattern oder Monte-Carlo-Rechnung zu wiederholen.
- **Amorphe Oberflächenschicht** : Dicke (nm) einer nichtkristallinen Oberflächenschicht (natives Oxid, Kontamination, Polier- oder Ionenätzschäden). Elektronen, deren kohärente Rückstreuquelle in der Schicht liegt, tragen keine Kikuchi-Modulation und werden als richtungsgemittelter, gleichförmiger Beitrag mit der gewählten Energiegewichtung addiert. Unter der Schicht wird die Quelltiefe ab der Grenzfläche zwischen Kristall und Schicht gemessen. Für den Elektronentransport durch die Schicht werden näherungsweise Zusammensetzung und Dichte des Kristalls angenommen. Bei 0 entfällt die Schicht. Eine Änderung ordnet die gespeicherten Elektronen neuen Klassen zu, ohne die Monte-Carlo-Simulation zu wiederholen.
- **Nach Phosphorantwort gewichten** (Standard ein, E_dead = 2 keV) : gewichtet jedes Monte-Carlo-Elektron mit der Lichtausbeute eines Leuchtschirms, φ(E) = max(0, E − E_dead), statt jedes Elektron einmal zu zählen. Elektronen höherer Energie verlassen die gekippte Probe stärker nach vorn; die Gewichtung macht daher den Intensitätsgradienten von oben nach unten flacher (Si, 20 kV: von etwa 2,5 auf 1,7 über den Detektor) und die Zonenachsen etwas dunkler. Sie wirkt auf das Binning in der Detektorebene und auf die Energieverteilung je Bin. Bei einer Änderung ordnet ReciPro die gespeicherten Elektronen neuen Klassen zu, ohne die Monte-Carlo-Simulation zu wiederholen. Für einen direkt zählenden Elektronendetektor ausschalten. E_dead ist die Totschicht- (Schwellen-) Energie des Leuchtstoffs; typisch 0–3 keV für einen P43-Schirm mit Aluminiumbeschichtung.
- **Energy filter  E >** (keV, Standard 0 = aus) wirkt als idealer Hochpass vor dem Detektor. Liegt der Schwellenwert über null und unter der Einfallsenergie, werden Elektronen mit einer Austrittsenergie kleiner oder gleich diesem Wert ausgeschlossen. Ab der Einfallsenergie ist der Filter ausgeschaltet. Bei einer Änderung werden die gespeicherten Elektronen neu in Klassen eingeteilt. Monte-Carlo-Simulation und Master-Pattern werden nicht neu berechnet.
- **Energieverteilung aus MC-Histogramm** (Standard aus) : bildet die Austrittsenergieverteilung jedes Richtungs-Bins aus dem rohen Monte-Carlo-Histogramm (φ-gewichtet, linear auf die zwei benachbarten Energiescheiben des Master-Patterns verteilt) statt aus einer asymmetrischen Gaußfunktion, die an Mittelwert und einseitige Streuungen angepasst ist. Die Gauß-Näherung kann den Peak nahe der Strahlenergie um den Faktor 2–3 unterschätzen und die Bänder dadurch breiter erscheinen lassen. Eingeschaltet wird auch das A(E) von **Kontrast fällt mit Energieverlust** auf jedes Elektron bei seiner eigenen Austrittsenergie angewendet, bevor es auf die Energiescheiben verteilt wird, statt an den Scheibenenergien ausgewertet zu werden. Im Histogramm-Modus + A je Elektron wechselt ein noch nicht bearbeitetes E_c zum vorläufigen Wert von 0,9 keV aus dem Median der Breiten von 18 festen Si004-Bändern bei 20 kV; andere Maße (z. B. die Korrelation des ganzen Bildes) ergeben andere Werte. Nach einer Eingabe bleibt Ihr E_c beim Verteilungswechsel erhalten. Eine Änderung ordnet die gespeicherten Elektronen neuen Klassen zu, ohne die Monte-Carlo-Rechnung zu wiederholen.

---

## EBSD-Muster

![EBSD-Muster](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

Das zentrale Feld zeigt das EBSD-(Kikuchi-Band-)Muster für die aktuelle Kristallorientierung. Die Leiste über dem Muster steuert, was gezeichnet und wie kopiert wird.

- **Dynamisches EBSD** : projiziert das erstellte Master-Pattern auf den Detektor; deaktiviert bleibt nur der Hintergrund.
- **Overlays** : zeichnet die auf der Registerkarte **Overlays** konfigurierten Kikuchi-Linien, Indizes und den Detektorumriss.
- **Experimentelles Bild** : überlagert das geladene experimentelle Bild (siehe unten).
- **L-R spiegeln** : spiegelt das Muster und alle Overlays links-rechts. Deaktiviert (Standard) ist die Ansicht vom Detektor zur Probe, also das Muster so, wie es eine EBSD-Kamera aufzeichnet; aktivieren Sie es nur, wenn Ihr experimentelles Bild die entgegengesetzte Händigkeit besitzt.
- **Auflösung** (mm/px) und **Größe (B×H)** (px) : Auflösung und Größe der angezeigten Ansicht.
- **Speichern** : speichert das Muster mit dem daneben gewählten Bereich und der gewählten Auflösung in eine Datei. Das Format (PNG / TIFF / EMF / SVG / PDF) wird im Speichern-Dialog gewählt. EMF, SVG und PDF behalten Kikuchi-Linien und Indexbeschriftungen als Vektoren. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** schreibt statt eines Bildes die rohen Intensitäten auf dem Pixelraster des Detektors. Ihre `#`-Kopfzeilen halten die Bedingungen fest (Kristall, Detektorraster und Pixelgröße, Spannung, Detektor- und Probenkippung in Grad, Detektor-X/Y/Z, …) sowie Minimum und Maximum. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - Ein TIFF wird als 16-Bit-Graustufenbild geschrieben (nicht auf 256 Stufen quantisiert), wenn der Bereich **Detektor** ist, **Dynamisches EBSD** angezeigt wird und kein experimentelles Bild überlagert ist (keines geladen oder **Experimentelles Bild** deaktiviert). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> In diesem Fall werden die **Overlays** unabhängig von ihrem Kontrollkästchen weggelassen, und die Pixelwerte sind das Muster, linear von seinem eigenen Minimum–Maximum auf 0–65535 abgebildet (das verwendete Minimum und Maximum werden in der Statusleiste angezeigt; für absolute Werte den csv-Export verwenden).
- **Kopieren** : kopiert das Muster mit dem daneben gewählten Bereich und Format in die Zwischenablage.
  - **Aktuelle Ansicht** kopiert den derzeit angezeigten Bereich (mit Verschiebung und Zoom); **Detektor** kopiert nur den Detektorbereich, wobei der gelbe Rahmen entfällt, sodass das Bild genau am Detektorrand endet.
  - **emf** kopiert eine Enhanced Metafile und behält Kikuchi-Linien und Indexbeschriftungen als Vektoren bei; **bmp** rastert alles.
  - **An Detektorauflösung anpassen** kopiert das Bild normalerweise mit einem Bildpixel je Detektorpixel. Bei deaktivierter Option gilt die Bildschirmauflösung. In beiden Fällen wird das Bild bei Bedarf proportional verkleinert, sodass die längere Seite höchstens 4096 px misst.

### Simuliertes Bild

Bevor das erste Master-Pattern erstellt ist, sind nur die folgenden Anzeigezeilen (BSE-Verteilungen und Scheibe, Helligkeit und Kontrast, Farbe) gesperrt; die Monte-Carlo-Einstellungen (**Quelltiefe (MC)**, **Kontrast fällt mit Energieverlust**, **Amorphe Oberflächenschicht**, **Nach Phosphorantwort gewichten**, **Energy filter  E >**, **Energieverteilung aus MC-Histogramm**) lassen sich von Anfang an ändern. <!-- 261106Cl 作者の決定 F16 -->

- **Mit BSE-Winkel-/Energieverteilungen** (Standard an) : ist diese Option aktiviert, wird das Muster durch Gewichtung mit der BSE-Verteilung (Energie, Tiefe, Richtung) statt einer einzelnen Scheibe zusammengesetzt.
- **Energie** / **Tiefe** : ist das Obige deaktiviert, wählt dies die anzuzeigende Energie-/Tiefenscheibe.
- **Helligkeit** (**Min** / **Max**), **Kontrast**, **Polarität**, **Farbe** : Schwarz- und Weißpunkt des simulierten Musters in Prozent des Anzeigebereichs (lineare Schieberegler), die Breite dieses Bereichs, seine Polarität und die Farbskala. Kontrast 0 setzt den Anzeigebereich gleich dem Intensitätsbereich des Musters selbst; -1 verbreitert ihn auf das Zehnfache (zehnmal schwächerer Kontrast) und +1 verengt ihn auf ein Zehntel, jeweils bei festgehaltener Mitte.
- **Untergrund glätten** (**FWHM**, px; Standard aus, 100 px) : zieht vom simulierten Muster eine mit einem Gaußfilter geglättete Kopie ab und entfernt so die langsam veränderliche Helligkeitsverteilung, damit Bänder und Zonenachsen mit einem untergrundkorrigierten Messmuster verglichen werden können. Die Halbwertsbreite ist in Detektorpixeln angegeben und hängt nicht vom Zoom ab. Wirkt auf die Anzeige und den PNG/TIFF-Export; der CSV-Export behält die Rohwerte.

### Experimentelles Bild

![Experimentelles Bild](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Ziehen Sie eine EBSD-Bilddatei (TIFF, PNG, BMP oder JPEG; 16-Bit-TIFF wird mit voller Tiefe gelesen) an eine beliebige Stelle des Fensters, um sie als experimentelles Muster zu laden. Sie wird über dem Detektorbereich gezeichnet — über dem simulierten Muster und unter den Kikuchi-Linien-Overlays — sodass sich Simulation und Messung direkt vergleichen lassen. Beim Laden werden außerdem **Breite** und **Höhe** des Detektors auf die Bildgröße gesetzt.

- **Helligkeit** (**Min** / **Max**), **Kontrast** : Schwarz- und Weißpunkt des überlagerten Bildes in Prozent seines Anzeigebereichs sowie die Breite dieses Bereichs (lineare Schieberegler, gleiche Konvention wie beim simulierten Muster). Sie wirken nur auf das experimentelle Bild.
- **Untergrund glätten** (**FWHM**, px; Standard aus, 100 px) : zieht vom experimentellen Bild eine mit einem Gaußfilter geglättete Kopie ab und entfernt so seine langsam veränderliche Helligkeitsverteilung. Die Intensitätsregler wirken dann auf die untergrundkorrigierten Werte.
- **An Bild anpassen** : setzt **Min**, **Max** und **Kontrast** des simulierten Musters so, dass das 2. und das 98. Perzentil seiner Intensitätsverteilung jeweils im gleichen Grauton erscheinen wie die entsprechenden Perzentile des experimentellen Bildes. Der Abgleich verwendet Perzentile, hängt daher nicht von der Orientierungslösung ab und ist unempfindlich gegenüber einem Sockel oder einigen wenigen hellen Zonenachsen-Pixeln. Polarität, Farbe und beide Einstellungen **Untergrund glätten** bleiben unverändert. Glätten Sie daher vor dem Klick den Untergrund in beiden Bildern oder in keinem.
- **Deckkraft** : Deckkraft des überlagerten Bildes, von 0 (unsichtbar) bis 100 % (undurchsichtig). Verringern Sie sie, um das darunterliegende simulierte Muster zu sehen.

Für die Suche nach der Orientierung, die das Bild erklärt, stehen zwei Verfahren zur Verfügung.

- **Radon-Suche** : gleicht kinematische Kikuchi-Band-Vorlagen mit der Radon-Karte (Liniendetektion) des experimentellen Bildes ab. Sie funktioniert auch ohne Master-Pattern. Liegt eines vor, wird die Rangfolge der Kandidaten anhand des Radon-Werts und der robusten ZNCC (mittelwertfreie normierte Kreuzkorrelation) mit dem simulierten Muster neu bestimmt.
- **Wörterbuchsuche** erzeugt aus dem dynamischen Master-Pattern Muster für ein Raster von Orientierungen und vergleicht sie mittels robuster ZNCC mit dem experimentellen Bild. Radon-Wert und ZNCC bestimmen gemeinsam die Rangfolge. Ein Master-Pattern ist erforderlich. Die Suchdauer hängt von den Einstellungen und vom Rechner ab.

**Orientierungskandidaten suchen** führt das gewählte Verfahren aus und listet bis zu 10 Kandidaten auf, den besten zuerst. Liegt ein Master-Pattern vor, wird die beste Orientierung durch Bildkorrelation weiter verfeinert. Die Tabelle enthält folgende Spalten.

| Spalte | Bedeutung |
|--------|-----------|
| **#** | Rang (0 = bester) |
| **Score** | *z*-Wert für die Übereinstimmung der vorhergesagten Kikuchi-Bänder mit der Radon-Transformation des Messbildes |
| **Bands** | Übereinstimmende Bänder / vorhergesagte Bänder im Sichtfeld (nur bei der Radon-Suche, bei der Wörterbuchsuche steht hier 0/0) |
| **ZNCC** | Korrelation mit dem simulierten Muster |
| **Strong bands (hkl)** | Indizes der übereinstimmenden Bänder (nur Radon-Suche) |

**Ein Klick auf eine Zeile wendet diese Orientierung auf das gesamte Programm an**, sodass das simulierte Muster unter dem experimentellen Bild neu gezeichnet wird und die Kristallorientierung aller anderen Fenster folgt.

### Zonenachsen-Auswahl {#zone-axis-picking}

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

Statt das ganze Bild abzugleichen, lässt sich die Orientierung auch aus Bandschnittpunkten (Zonenachsen) bestimmen, die von Hand auf dem experimentellen Bild ausgewählt werden.

- **Zone axis** : schaltet die Auswahl ein. Solange sie eingeschaltet ist, fügt ein linker Doppelklick auf das Muster einen Punkt hinzu, <kbd>CTRL</kbd> + Rechtsklick entfernt den Punkt im Umkreis von 5 Bildschirmpixeln, und ein Linksklick wählt den Punkt im Umkreis von 5 Bildschirmpixeln aus (gelb gezeichnet; die übrigen sind cyan und nummeriert). Ist sie ausgeschaltet, wählt ein Doppelklick wie gewohnt eine Detektorzelle aus.
- **[u v w]** : der Zonenachsenindex des ausgewählten Punktes. Lassen Sie 0 0 0 stehen, damit die Suche ihn zuordnet; ein eingegebener Index schränkt die Suche ein (nützlich bei Kristallen niedriger Symmetrie und hochindizierten Achsen).
- **+ geometry** : optimiert zusammen mit der Orientierung auch das Detektorzentrum (X, Y, Z, mm), indem das Pixelresiduum zwischen vorhergesagten und ausgewählten Zonenachsenpositionen minimiert wird. Dafür sind mindestens 4 zugeordnete Punkte nötig; die Auswahl eines Kandidaten übernimmt dann auch die verfeinerte Geometrie.
- **Find** : sucht die Orientierungen, die die ausgewählten Zonenachsen erklären (mindestens 2 Punkte; drei genügen meist, zwei sind mehrdeutig). Die Winkeltoleranz beträgt 2°; wird nichts gefunden, wird mit 5° erneut gesucht. Bis zu 10 Kandidaten werden in dieselbe Kandidatentabelle geschrieben, und ein Klick auf eine Zeile wendet sie wie oben an.
- **Clear** : entfernt alle ausgewählten Punkte, die eingegebenen Indizes und die Kandidaten der letzten Zonenachsensuche (kein Rückgängigmachen). Das Laden eines neuen experimentellen Bildes bewirkt dasselbe.

**Geometrie kalibrieren** verfeinert die Detektorgeometrie — Musterzentrum (PC) und Detektorabstand (DD) — abwechselnd mit der Orientierung, indem die ZNCC zwischen simuliertem und experimentellem Muster maximiert wird. Es erfordert das Master-Pattern, hält die Detektorneigung fest und schreibt das Ergebnis in die Felder **Koordinaten des Detektorzentrums** X/Y/Z zurück, wobei der Detektor auf der Seite (+Y oder −Y) bleibt, auf der er platziert war. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> Verschiebt sich das Musterzentrum beim Abrastern der Probe im REM nur hinreichend wenig, können Sie die Kalibrierung vom Beginn des Experiments für die gesamte Bildserie verwenden.

---

## Siehe auch

- [Elektronenbahnen](8-electron-trajectory.md) — Monte-Carlo-Elektronenbahn- / BSE-Simulation, die zur Winkel-/Energie-/Tiefengewichtung verwendet wird.
- [Beugungssimulator](7-diffraction-simulator/index.md) — dynamische (Bloch-Wellen-)Elektronenbeugung.
- [Anhang A1. Koordinatensysteme](appendix/a1-coordinate-system/2-diffraction.md) — Definitionen der Proben-/Detektorkoordinatensysteme.
