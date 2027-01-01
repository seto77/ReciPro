# EBSD-Simulation

Der **EBSD-Simulator** simuliert die mittels Elektronenrückstreubeugung (EBSD) in einem Rasterelektronenmikroskop (REM) erhaltenen Beugungsmuster (Kikuchi-Muster). Er berechnet die Winkel-/Energie-/Tiefenverteilung der rückgestreuten Elektronen (BSE) mittels einer Monte-Carlo-Simulation, erstellt ein dynamisches (Bloch-Wellen-)**Master-Pattern** des Kristalls und projiziert es für die aktuelle Kristallorientierung auf den Detektor. Ein experimentelles EBSD-Bild kann ebenfalls geladen und **indiziert** werden: Die Orientierung, die es am besten erklärt, wird automatisch gesucht ([Experimentelles Bild](#experimentelles-bild)).

![EBSD-Simulator](../assets/cap-de-auto/FormEBSD.png)

Das Fenster besitzt drei Spalten.

- **Links** : Simulationsbedingungen. Die Registerkarten wählen **Geometrie** (Proben-/Detektorgeometrie und eine 3D-Ansicht), **BSE-Verteilung** (Verteilungen der rückgestreuten Elektronen) und **Overlays** (Kikuchi-Linien und weitere Beschriftungen).
- **Mitte** : das EBSD-(Kikuchi-)Muster für die aktuelle Kristallorientierung. Darunter wählen die Registerkarten **Simuliertes Bild** und **Experimentelles Bild**.
- **Rechts** : das orientierungsunabhängige Master-Pattern in den Registerkarten **2D** und **3D**.

Die Statusleiste am unteren Rand zeigt den Fortschritt der Berechnung und eine Zusammenfassung ihres Ergebnisses. Ist eine Meldung abgeschnitten, bewegen Sie den Mauszeiger darauf, um sie ganz zu sehen.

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

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Muster nahe der Mitte links ziehen | Kristall kippen |
| Im äußeren Bereich des Musters links ziehen | Kristall drehen |
| Mausrad auf / ab auf dem Muster | Hineinzoomen (×2) / Herauszoomen (×1/2) am Cursor |
| Rechtsklick / Rechtsziehen eines Rahmens auf dem Muster | Herauszoomen (×1/1,2) / in den Rahmen hineinzoomen |
| Doppelklick auf das Muster | Die Detektor-Teilzelle unter dem Cursor auswählen und ihre Statistik anzeigen (außerhalb des Detektors: Auswahl aufheben; bei eingeschalteter Auswahl **Zonenachse**: eine Zonenachse hinzufügen; siehe [Zonenachsen-Auswahl](#zone-axis-picking)) |
| Bilddatei auf das Fenster ziehen oder <kbd>CTRL</kbd>+<kbd>O</kbd> | Datei als experimentelles EBSD-Bild laden |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | EBSD-Muster speichern (wie **Speichern** über dem Muster) |
| In einer 3D-Ansicht (Geometrie / Master-Kugel) links ziehen | Drehen |
| Rechts ziehen oder Mausrad in einer 3D-Ansicht | Zoomen |
| <kbd>CTRL</kbd> + Rechtsdoppelklick in einer 3D-Ansicht | Orthografisch / perspektivisch umschalten |
| Ziehen / Mausrad auf dem 2D-Master-Pattern | Bild verschieben / zoomen |

Das Menü **Tastenkürzel-Hinweise** des Fensters zeigt dieselbe Liste. Die 3D-Ansichten verwenden die standardmäßige [Ansichtsnavigation](21-shortcuts.md) von ReciPro (Verschieben deaktiviert).

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für einen Überblick über alle Fenster.

---

## Arbeitsablauf

Das Drücken von **Master-Pattern erstellen** führt die folgenden Schritte der Reihe nach aus.

1. **Monte-Carlo-BSE-Simulation** : Anhand der aktuellen Kristallzusammensetzung, Dichte, Beschleunigungsspannung und Probenkippung werden 5 Millionen einfallende Elektronen innerhalb der Probe verfolgt (elastische Streuung: Mott/NIST-Wirkungsquerschnitte; inelastische Streuung: Modell der dielektrischen Antwort). Dies liefert die gemeinsame Verteilung von *Tiefe der Rückstreuquelle × Austrittsrichtung × Austrittsenergie* der rückgestreuten Elektronen.
2. **Automatische Bereichswahl** : Aus dieser Verteilung werden der Energie- und der Tiefenbereich der dynamischen Berechnung festgelegt. Der Energiebereich reicht von der Einfallsenergie abwärts bis etwa zur Einfallsenergie abzüglich des 95. Perzentils des Energieverlusts. Die Tiefe ist die entlang der Austrittsrichtung gemessene Weglänge von der Quelle bis zur Oberfläche (Quelltiefe ÷ cos χ, wobei χ der Winkel zwischen Austrittsrichtung und Normale der Probenoberfläche ist). Sie reicht bis zum 99,9. Perzentil dieser Weglänge für die Elektronen, die den Detektor erreichen (auf zwei signifikante Stellen aufgerundet), und ist in 40 ungleiche, zur Oberfläche hin feinere Schritte geteilt.
3. **Master-Pattern erstellen** : Für jede Kombination aus Energie und Tiefe berechnet ReciPro mit der Bloch-Wellen-Methode die Rückstreubeugungsintensität in jeder Richtung und speichert sie auf einem flächentreuen Roşca–Lambert-Gitter.
4. **Projektion auf den Detektor und Gewichtung** : Für die aktuelle Kristallorientierung liest ReciPro für jedes Detektorpixel die Intensität der zugehörigen Richtung aus dem Master-Pattern ab. Bei aktivierter BSE-Gewichtung werden die Beiträge entsprechend der Verteilung von Austrittsrichtung, Energie und Quelltiefe kombiniert.

Zur Theorie siehe [EBSD-Berechnung](appendix/a3-bloch-wave/ebsd.md). Der Energie- und der Tiefenbereich lassen sich auch von Hand eingeben (**Energie- und Tiefenbereich automatisch aus MC** unter [Dynamische Simulationsparameter](#dynamische-simulationsparameter)).

---

## Geometrie

### SEM & Probenbedingungen

![SEM & Probenbedingungen](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Energie** : Energie der einfallenden Elektronen (keV). Der Wert wird beim nächsten Start wiederhergestellt.
- **Wellenlänge** : Elektronenwellenlänge, gekoppelt an **Energie**. **Unit** wählt Å oder nm.
- **Probenkippung** : Probenkippwinkel (typisch −70°). Die starke Kippung erhöht die Ausbeute an rückgestreuten Elektronen. Eine Änderung verwirft die Monte-Carlo-Ergebnisse (die BSE-Verteilungen und ihre Gewichte; führen Sie **Simulieren** erneut aus); das Master-Pattern hängt nicht von der Kippung ab und bleibt erhalten.

### EBSD-Geometrie

![EBSD-Geometrie](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Der Detektor (Leuchtschirm) ist ein Rechteck, das durch eine Pixelzahl und eine Pixelgröße definiert ist.

- **Größe und Neigung** : **Neigung** ist die Neigung des Detektorschirms (°), gemessen von der horizontalen Ebene (senkrecht zum Strahl): 0° = waagerechter Schirm, 90° = senkrechter Schirm (Standard). **Breite** und **Höhe** sind die Anzahl der Pixel.
- **Auflösung** : die physikalische Größe eines Detektorpixels (mm/px).
- **Koordinaten des Detektorzentrums** : Position **X**, **Y**, **Z** der Detektormitte relativ zum Strahlauftreffpunkt (mm), im Bezugssystem des Mikroskops (Laborsystem). **Y** ist der horizontale Versatz senkrecht sowohl zum Strahl (Z) als auch zur Kippachse der Probe (X), keine Richtung innerhalb der gekippten Probenoberfläche. Y und Z bestimmen zusammen mit der Neigung die Kameralänge; X ist der Links-rechts-Versatz.

![3D-Geometrie](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

Die 3D-Ansicht zeigt diese Geometrie. Die graue Platte ist die Probe, die grüne rechteckige Platte ist der Detektor, und das violette **+Z (=beam)** ist der einfallende Strahl. Die Kristallachsen **a / b / c** (fest mit der Probe verbunden) werden ebenfalls angezeigt. Die Schaltflächen **Vogelperspektive**, **Flächennormale**, **X-Achse (Drehachse)** und **Z-Achse (Strahlrichtung)** richten die Ansicht an Standardrichtungen aus. Siehe [Anhang A1. Koordinatensysteme](appendix/a1-coordinate-system/2-diffraction.md) für die Definitionen der Koordinatensysteme.

---

## BSE-Verteilung

![BSE-Verteilung](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

Die Verteilungen der rückgestreuten Elektronen aus der Monte-Carlo-Simulation. **Simulieren** berechnet sie neu. Solange eine Monte-Carlo-Rechnung läuft (auch als erster Schritt von **Master-Pattern erstellen**), lässt sich keine weitere starten; warten Sie oder drücken Sie **Stopp**.

- Das **Stereonetz** zeigt die Winkelverteilung der rückgestreuten Elektronen als Histogramm der Austrittsrichtungen. Die Mitte entspricht der Oberflächennormalen. Die gelbe Umrandung kennzeichnet den Bereich, den der Detektor erfasst. Mit **Achsen zeichnen** blenden Sie die Kristallachsen ein. Mit **Min**, **Max** und **Farbe** stellen Sie die Farbskala ein, mit **Auflösung** die nominelle Winkelauflösung des Histogramms. Der Radius der flächentreuen Projektion wird gleichmäßig unterteilt. Die Winkelbreite hängt daher von der Lage ab.
- **ΔE (keV)** : Energieverlustverteilung der rückgestreuten Elektronen.
- **Tiefe (nm)** : Verteilung der Quelltiefe der nachgewiesenen rückgestreuten Elektronen, wie sie durch **Quelltiefe (MC)** definiert ist (Standard: das letzte inelastische Streuereignis). Dieselbe Definition gewichtet das Master-Pattern.

Diese Verteilungen werden von derselben Monte-Carlo-Engine wie bei [Elektronenbahnen](8-electron-trajectory.md) berechnet und dienen der Gewichtung des Master-Patterns. Ein Wechsel des Kristalls oder der Beschleunigungsspannung verwirft sie zusammen mit dem Master-Pattern (eine Änderung bei geschlossenem Fenster wird beim erneuten Öffnen wirksam). Ein Doppelklick auf das Diagramm **ΔE** oder **Tiefe** kopiert seine Werte als Text (x und y, tabulatorgetrennt) in die Zwischenablage.

---

## Overlays

![Overlays](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Legt die auf dem EBSD-Muster gezeichneten Beschriftungen fest.

- **Hintergrundfarbe** : Hintergrundfarbe.
- **Detektorumriss** : die Detektorumrandung. **Rahmen anzeigen** (das gelbe Rechteck am Detektorrand) / **Raster anzeigen** (Teilungsgitter).
- **Kikuchi-Linien anzeigen** : Kikuchi-Linien zeichnen. **Linienbreite** / **Farbe** sowie **Strukturfaktoren auf Kikuchi-Linien-Intensität anwenden** (je schwächer der Reflex, desto näher liegt die Linienfarbe an der Hintergrundfarbe).
- **Kikuchi-Linien-Kriterien** bestimmen, welche Linien erscheinen. Bei **Strukturfaktor** werden die Reflexe nach abnehmendem Betrag des Strukturfaktors ausgewählt. Die Anzahl geben Sie unter **Max.** an. Unmittelbar folgende symmetrieäquivalente Reflexe werden an der Auswahlgrenze ebenfalls einbezogen. **1/d-Grenzwert** wählt Reflexe mit 1/d unterhalb des Grenzwerts (nm⁻¹) aus.
- **Kikuchi-Linien-Indizes anzeigen** : Indizes der Kikuchi-Linien (Bänder) anzeigen.
- **Zonenachsen-Indizes anzeigen** : Zonenachsenindizes anzeigen.
- **Texteinstellungen** : **Textgröße** / **Farbe** der Indexbeschriftungen.

---

## Master-Pattern

![Master-Pattern](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Das Master-Pattern ist die Rückstreubeugungsintensität über alle Richtungen, im Voraus mit **Master-Pattern erstellen** berechnet (**Stopp** bricht die Berechnung ab; das bisherige Master-Pattern bleibt erhalten, sofern der Speicher für beide ausreicht).

Hat ein Atomplatz keinen Auslenkungsparameter (B nicht gesetzt oder praktisch null), verwenden die Monte-Carlo-Rechnung und das Master-Pattern für diesen Platz ein isotropes B = 0,5 Å² (Plätze mit anisotropen Parametern (Bij) bleiben unverändert). Mit B = 0 würden diese Plätze nicht zur Absorption durch thermisch diffuse Streuung beitragen, und hätten alle Plätze B = 0, wäre das Master-Pattern mit **Nichtlokale Quelle** leer. Der Kristall selbst bleibt unverändert. Die Statusleiste zeigt einen Hinweis wie *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, und die Namen der Plätze werden in der gespeicherten Master-Pattern-Datei festgehalten. Sind die tatsächlichen Werte bekannt, geben Sie sie im Hauptfenster ein.

**B ergänzen** schreibt B = 0,5 Å² in den Kristall selbst, damit auch die anderen Berechnungen diesen Wert verwenden (nur sichtbar, wenn es solche Plätze gibt). Für EBSD allein ist das nicht nötig. Die Bestätigung mit **OK** löscht das aktuelle Master-Pattern und die Monte-Carlo-Ergebnisse; **speichern Sie daher bei Bedarf zuerst das Master-Pattern.**

Mit **Speichern** sichern Sie das aktuelle Master-Pattern in einer Datei (`*.rpmp`, ReciPro Master Pattern); mit **Laden** lesen Sie sie ein, statt das Master-Pattern neu zu berechnen. Die Datei enthält auch den Kristall und, falls vorhanden, die Monte-Carlo-Elektronen (etwa 0,6–0,8 GB bei einer Gittergröße von 512). Kristall (Elementarzelle, Atome und B) und Beschleunigungsspannung müssen übereinstimmen. Bei Abweichungen zeigt ReciPro den Grund an, und Sie können den Kristall aus der Datei in die Kristallliste übernehmen, die Beschleunigungsspannung einstellen lassen und die Datei laden. Stimmen auch Probenkippung, Energieschwelle, die Einstellungen des Elektronentransports und die Zahl der einfallenden Elektronen überein, wird das Monte-Carlo-Ergebnis wiederverwendet.

Dateien älterer Versionen lassen sich weiterhin laden, mit folgenden Einschränkungen. Aus Dateien von v.4.954 oder früher lässt sich der Kristall nicht wiederherstellen; wählen Sie vor dem Laden denselben Kristall aus. Bei Dateien von v.4.957 oder früher wird die Monte-Carlo-Simulation erneut ausgeführt. Eine mit einem älteren physikalischen Modell berechnete Datei behält ihre Werte (z. B. verwenden vor v.4.955 gespeicherte Dateien die elastischen Streufaktoren nach Peng statt nach Kirkland), und die Statusleiste zeigt eine Warnung; um das aktuelle Modell zu verwenden, berechnen Sie das Master-Pattern neu.

- Registerkarte **2D** : flächentreue (Lambert-)Projektion einer Halbkugel. **Halbkugel** wählt die projizierte Halbkugel (+Z / −Z).
- Registerkarte **3D** : eine Kugel mit darauf abgebildeter Intensität. Sie kann mit der Maus gedreht werden, und ein Einschub oben links zeigt die synchronisierten Kristallachsen (a/b/c). Mit **Achsenbeschriftungen** und **Achsenpfeile** blenden Sie Beschriftungen und Pfeile ein oder aus. **Blick entlang** richtet die Ansicht entlang der daneben eingegebenen Zonenachse [u v w] aus.
- **Energie** / **Tiefe**-Schieberegler : wählen die als Vorschau angezeigte Energie-/Tiefenscheibe.
- Jede Ansicht kann mit **Kopieren** in die Zwischenablage übertragen werden.
- **Video speichern** (Registerkarte **3D**) : speichert ein Video (MP4) des rotierenden sphärischen Master-Patterns. Drehrichtung, Geschwindigkeit, Dauer usw. werden im selben Dialog „Movie setting“ wie in der [Strukturansicht](5-structure-viewer.md#menü-datei) eingestellt. Die Kristallorientierung bleibt unverändert.

![Master-Pattern, Registerkarte 3D](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Dynamische Simulationsparameter

![Dynamische Simulationsparameter](../assets/cap-de-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Anzahl gebeugter Wellen** : Gewünschte Anzahl gebeugter Strahlen für die Bloch-Wellen-Berechnung (Standard 32). Lage und Breite der Bänder folgen aus der Geometrie und sind schon mit wenigen Wellen erkennbar. Für Bandintensitäten sind wesentlich mehr Wellen nötig: In einem Test an Si bei 20 keV wichen 32 Wellen um bis zu 27 % und 64 Wellen immer noch um bis zu 26 % von der detaillierten **Korrektur schwacher Strahlen** ab. Um Intensitäten zu vergleichen, erhöhen Sie die Anzahl auf mehrere Hundert und prüfen Sie, ob sich das Ergebnis noch ändert.
- **Raster** : Auflösung des Master-Pattern-Gitters (Pixel pro Seite, 64–8192; Standard 384). Ein feineres Raster zeigt dünnere Linien und schärfere Bandkanten, aber Rechenzeit und Speicherbedarf des Master-Patterns wachsen mit dem Quadrat dieses Werts. Bei Kristallen niedriger Symmetrie oder knappem Speicher verwenden Sie 256; das benötigt etwa die halbe Zeit von 384. Bei den voreingestellten 16 Energien × 40 Tiefen beträgt der Speicherbedarf etwa 31 GB bei 2048, 118 GB bei 4096 und 466 GB bei 8192; verringern Sie bei solchen Rastern die Anzahl der Energie- und Tiefenschritte. Reicht der Speicher nicht aus, zeigt die Statusleiste „MasterPattern failed“.
- **Energie- und Tiefenbereich automatisch aus MC** (standardmäßig aktiviert) : legt die beiden folgenden Bereiche anhand der Monte-Carlo-Simulation fest (siehe [Arbeitsablauf](#arbeitsablauf)); ihre Felder sind dann schreibgeschützt. Ist die Option deaktiviert, wird das Master-Pattern mit den in die Felder eingegebenen Bereichen erstellt. Mit unzulässigen Bereichen wird nicht gerechnet, und eine Meldung nennt den Grund und die Werte: eine Untergrenze, die nicht kleiner als die Obergrenze ist, eine Energie über der Einfallsenergie, eine Energieobergrenze unterhalb der automatischen Untergrenze oder eine Tiefenuntergrenze auf oder über der automatischen Obergrenze. Die Einstellung und die eingegebenen Bereiche bleiben für den nächsten Start erhalten.
- **Energie** … **bis** … **Schritt** … : integrierter Energiebereich und Schrittweite (keV).
- **Tiefe** … **bis** … **Schritt** … : integrierter Tiefenbereich und Schrittweite (nm), gemessen als Weglänge entlang der Austrittsrichtung. Die automatisch gesetzten Tiefen sind ungleichmäßig verteilt; die Felder zeigen daher den flachsten Punkt, das obere Ende und das erste Intervall als Richtwerte. Bei eingegebenen Bereichen werden die Tiefen gleichmäßig mit der angegebenen Schrittweite verteilt.
- **Nicht-lokale Absorption** : berechnet für jede Richtung einzeln, wie die thermisch diffuse Streuung die Elektronenwellen im Kristall abschwächt. Die Intensität des Master-Patterns ändert sich meist um höchstens 0,5 %, die Berechnung dauert aber deutlich länger (siehe [Modelle für Rückstreuquelle und Absorption](appendix/a3-bloch-wave/ebsd.md#modelle-für-rückstreuquelle-und-absorption)).
- **Nichtlokale Quelle** (Standard an) : ersetzt die am Atomort lokalisierte Rückstreuquelle durch die nichtlokale Form des absorptiven Potentials (U'_back, über die rückwärtige Hemisphäre integriert). Beide verwenden denselben physikalischen Wirkungsquerschnitt; es wird kein Untergrund addiert.
- **Korrektur schwacher Strahlen** (für die Forschung; Standard **Keine**) : berücksichtigt den Einfluss der schwachen gebeugten Strahlen, die die herkömmliche Rechnung weglässt. Die Tabelle gibt den größten Fehler der Intensität und die Rechenzeit im Verhältnis zu **Keine** mit 32 Wellen an (Si, 20 keV).

    | Einstellung | Basiszahl der Wellen | Fehler | Zeit |
    |---|---|---|---|
    | Keine | 32 | 27 % | 1 |
    | Leicht | 32 (fest) | 3 % | etwa 25× |
    | Detailliert | 300 (änderbar mit **Anzahl gebeugter Wellen**) | 0,3 % | etwa 400× |

    - Stark streuende Kristalle brauchen mehr Wellen. Für MnAl bei 14 keV betrug der Fehler in einigen Richtungen bis zu 13 % mit 300 Wellen und 1 % mit 600.
    - Das gesamte Pattern wird für Si etwa 12 % heller; der Kontrast der Kikuchi-Bänder ändert sich kaum.
    - Nicht verfügbar, solange **Nicht-lokale Absorption** ein- oder **Nichtlokale Quelle** ausgeschaltet ist. Reicht der Speicher für eine große Elementarzelle nicht aus, wird herkömmlich gerechnet und dies in der Statusleiste angezeigt. Die Master-Pattern-Datei enthält die verwendete Methode.
    - Je nach CPU-Typ unterscheiden sich die Ergebnisse um bis zu 0,07 %.
- **Quelltiefe (MC)** : welches Monte-Carlo-Ereignis die Tiefe der kohärenten Rückstreuquelle für die (Energie × Tiefe)-Gewichtung festlegt: das letzte inelastische Ereignis (Standard), das letzte Transportereignis beliebiger Art oder der letzte Kohärenzverlust. Im letzten Fall setzt ein Ereignis die Quelle nur zurück, wenn es lokalisiert genug ist, um Welches-Atom-Information in der Probe zu hinterlassen: elastische Ereignisse mit der thermisch-diffusen Wahrscheinlichkeit 1 − exp(−2B s²) aus dem Debye-Waller-Faktor (die in den Bloch-Wellen bereits enthaltene kohärente Bragg-Streuung nicht), inelastische Ereignisse bei Rumpf-/Hochverlust-Anregungen immer und bei Valenzanregungen nur mit dem Anteil, dessen Impulsübertrag den Plasmon-Cutoff q_c = ω_p/v_F übersteigt. Flachere Quellen tragen schwächere Kikuchi-Modulation, sodass diese Option den diffusen Untergrund allein aus dem Transport festlegt, ohne freien Parameter.
- **Kontrast fällt mit Energieverlust** (Standard an) : Elektronen mit großem Energieverlust tragen kaum zum scharfen Kikuchi-Kontrast bei. Um dies darzustellen, wird der Kikuchi-Kontrast jeder Energiescheibe mit $A(E) = \exp[-(E_0 - E)/E_c]$ skaliert, wobei $E_0$ die Strahlenergie und $E$ die Austrittsenergie ist, und der verlorene Anteil in einen flachen Sockel verschoben, sodass die über die Richtungen gemittelte Intensität unverändert bleibt. In einem Test mit Si004 bei 20 kV ohne diese Korrektur waren die Bänder etwa 12 % breiter als bei monochromatischen Elektronen mit $E_0$.
    - $E_c$ ist ein effektiver Parameter und keine Materialkonstante; kleinere Werte bedeuten stärkere Dämpfung. Der Standardwert ist 0,8 keV mit der gaußförmigen Energieverteilung und 0,9 keV (vorläufig) mit dem Histogramm; beide beruhen auf den Bandbreiten eines gemessenen Si-Musters bei 20 kV (Si004).
    - Kalibrierte Werte hängen vom Material und von den verwendeten Reflexen ab (etwa 0,43–0,71 keV für Botallackit). Für quantitative Vergleiche der Bandbreiten kalibrieren Sie $E_c$ neu, wenn sich das Energie-/Tiefengitter, das Syntheseverfahren oder das Bewertungsmaß ändert.
    - Das Kontrollkästchen bleibt für den nächsten Start erhalten, $E_c$ jedoch nicht.
- **Amorphe Oberflächenschicht** : Dicke (nm; 0 schaltet sie aus) einer nichtkristallinen Oberflächenschicht (natives Oxid, Kontamination, Polier- oder Ionenätzschäden). Für Elektronen, deren Quelle in der Schicht liegt, wird angenommen, dass sie keine Kikuchi-Bänder bilden und einen gleichförmigen Untergrund beitragen. Unter der Schicht wird die Quelltiefe ab der Grenzfläche zwischen Kristall und Schicht gemessen. Für den Elektronentransport durch die Schicht werden näherungsweise Zusammensetzung und Dichte des Kristalls angenommen.
- **Nach Phosphorantwort gewichten** (Standard ein, E_dead = 2 keV) : gewichtet jedes Monte-Carlo-Elektron mit der Lichtausbeute eines Leuchtschirms, φ(E) = max(0, E − E_dead), statt jedes Elektron einmal zu zählen. Elektronen höherer Energie verlassen die gekippte Probe stärker nach vorn; die Gewichtung macht daher den Intensitätsgradienten von oben nach unten flacher (Si, 20 kV: von etwa 2,5 auf 1,7 über den Detektor) und die Zonenachsen etwas dunkler. Für einen direkt zählenden Elektronendetektor ausschalten. E_dead ist die Totschicht- (Schwellen-) Energie des Leuchtstoffs; typisch 0–3 keV für einen P43-Schirm mit Aluminiumbeschichtung.
- **Energiefilter  E >** (keV, Standard 0 = aus) wirkt als idealer Hochpass vor dem Detektor. Elektronen mit einer Austrittsenergie kleiner oder gleich dem Schwellenwert werden ausgeschlossen. Ab der Einfallsenergie ist der Filter ausgeschaltet.
- **Energieverteilung aus MC-Histogramm** (Standard aus) : verwendet das rohe Monte-Carlo-Histogramm der Austrittsenergie in jedem Richtungs-Bin. Ist die Option aus, wird stattdessen eine asymmetrische Gaußfunktion verwendet; sie kann den Peak nahe der Strahlenergie um den Faktor 2–3 unterschätzen und die Bänder dadurch breiter erscheinen lassen. Ist sie an, wird auch das A(E) von **Kontrast fällt mit Energieverlust** bei der Austrittsenergie jedes Elektrons ausgewertet, und E_c wechselt auf 0,9 keV, sofern Sie es nicht bearbeitet haben.

Die sechs Einstellungen von **Quelltiefe (MC)** bis **Energieverteilung aus MC-Histogramm** lassen sich ändern, ohne die Monte-Carlo-Simulation zu wiederholen oder das Master-Pattern neu zu erstellen.

---

## EBSD-Muster

![EBSD-Muster](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

Das EBSD-(Kikuchi-Band-)Muster für die aktuelle Kristallorientierung. Die Leiste darüber steuert, was gezeichnet und wie kopiert wird.

- **Dynamisches EBSD** : projiziert das erstellte Master-Pattern auf den Detektor; deaktiviert bleibt nur der Hintergrund.
- **Overlays** : zeichnet die auf der Registerkarte **Overlays** konfigurierten Kikuchi-Linien, Indizes und den Detektorumriss.
- **Experimentelles Bild** : überlagert das geladene experimentelle Bild (siehe unten).
- **L-R spiegeln** : spiegelt das Muster und alle Overlays links-rechts. Deaktiviert (Standard) ist die Ansicht vom Detektor zur Probe; aktivieren Sie es nur, wenn Ihr experimentelles Bild die entgegengesetzte Händigkeit besitzt.
- **Auflösung** (mm/px) und **Größe (B×H)** (px) : Auflösung und Größe der angezeigten Ansicht.
- **Speichern** : speichert das Muster mit dem daneben gewählten Bereich und der gewählten Auflösung in eine Datei. Das Format (PNG / TIFF / EMF / SVG / PDF) wird im Speichern-Dialog gewählt. EMF, SVG und PDF behalten Kikuchi-Linien und Indexbeschriftungen als Vektoren.
    - **Pattern values (\*.csv)** schreibt die rohen Intensitäten auf dem Pixelraster des Detektors. Ihre `#`-Kopfzeilen halten die Bedingungen fest (Kristall, Detektorraster und Pixelgröße, Spannung, Detektor- und Probenkippung in Grad, Detektor-X/Y/Z, …) sowie Minimum und Maximum.
    - Ein TIFF wird als 16-Bit-Graustufenbild geschrieben, wenn der Bereich **Detektor** ist, **Dynamisches EBSD** angezeigt wird und kein experimentelles Bild überlagert ist. Das Muster wird linear von seinem eigenen Minimum–Maximum auf 0–65535 abgebildet (die Statusleiste zeigt die beiden Werte), und die **Overlays** werden weggelassen. Für absolute Werte den csv-Export verwenden.
- **Kopieren** : kopiert das Muster mit dem daneben gewählten Bereich und Format in die Zwischenablage.
    - **Aktuelle Ansicht** kopiert den derzeit angezeigten Bereich (mit Verschiebung und Zoom); **Detektor** kopiert nur den Detektorbereich ohne den gelben Rahmen.
    - **emf** behält Kikuchi-Linien und Indexbeschriftungen als Vektoren bei; **bmp** rastert alles.
    - **An Detektorauflösung anpassen** kopiert das Bild mit einem Bildpixel je Detektorpixel. Bei deaktivierter Option gilt die Bildschirmauflösung. In beiden Fällen wird das Bild bei Bedarf verkleinert, sodass die längere Seite höchstens 4096 px misst.

### Simuliertes Bild

Bis das erste Master-Pattern erstellt ist, sind die BSE-Gewichtung, die Auswahl von Energie und Tiefe sowie die Einstellungen für Helligkeit, Kontrast und Farbe gesperrt.

- **Mit BSE-Winkel-/Energieverteilungen** (Standard an) : setzt das Muster durch Gewichtung mit der BSE-Verteilung (Energie, Tiefe, Richtung) zusammen, statt eine einzelne Scheibe zu zeigen.
- **Energie** / **Tiefe** : ist das Obige deaktiviert, wählt dies die anzuzeigende Energie-/Tiefenscheibe.
- **Helligkeit** (**Min** / **Max**), **Kontrast**, **Polarität**, **Farbe** : Die Helligkeit legt Schwarz- und Weißpunkt in Prozent des Anzeigebereichs fest. Der Kontrast legt die Breite dieses Bereichs bei festgehaltener Mitte fest: 0 ist der Intensitätsbereich des Musters selbst, −1 das Zehnfache und +1 ein Zehntel davon. Polarität und Farbskala lassen sich ebenfalls wählen.
- **Untergrund glätten** (**FWHM**, px; Standard aus, 100 px) : zieht vom Muster eine mit einem Gaußfilter geglättete Kopie ab und entfernt so den langsam veränderlichen Untergrund, damit Bänder und Zonenachsen mit einem untergrundkorrigierten Messmuster verglichen werden können. Die Halbwertsbreite ist in Detektorpixeln angegeben und hängt nicht vom Zoom ab. Wirkt auf die Anzeige und den PNG/TIFF-Export; der CSV-Export behält die Rohwerte.

### Experimentelles Bild

![Experimentelles Bild](../assets/cap-de-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Ziehen Sie eine EBSD-Bilddatei (TIFF, PNG, BMP oder JPEG; 16-Bit-TIFF wird mit voller Tiefe gelesen) an eine beliebige Stelle des Fensters, um sie als experimentelles Muster zu laden. Sie wird über dem Detektorbereich gezeichnet, über dem simulierten Muster und unter den Kikuchi-Linien. **Breite** und **Höhe** des Detektors werden auf die Bildgröße gesetzt, sodass ein Detektorpixel einem Bildpixel entspricht (die **Auflösung** bleibt unverändert).

- **Helligkeit** (**Min** / **Max**), **Kontrast** : dieselben Einstellungen wie beim [simulierten Muster](#simuliertes-bild); sie wirken nur auf das experimentelle Bild.
- **Untergrund glätten** (**FWHM**, px; Standard aus, 100 px) : dieselbe Untergrundkorrektur wie beim simulierten Muster, angewendet auf das experimentelle Bild. Die Helligkeitsregler wirken dann auf die untergrundkorrigierten Werte.
- **An Bild anpassen** : setzt **Min**, **Max** und **Kontrast** des simulierten Musters so, dass das 2. und das 98. Perzentil seiner Intensitätsverteilung in denselben Grautönen erscheinen wie die des experimentellen Bildes. Die Orientierung muss nicht übereinstimmen, und einige helle Zonenachsen-Pixel oder Ausreißer haben kaum Einfluss. Polarität, Farbe und beide Einstellungen **Untergrund glätten** bleiben unverändert. Glätten Sie daher vor dem Klick den Untergrund in beiden Bildern oder in keinem.
- **Deckkraft** : Deckkraft des überlagerten Bildes, von 0 (unsichtbar) bis 100 % (undurchsichtig).

Für die Suche nach der Orientierung stehen zwei Verfahren zur Verfügung.

- **Radon-Suche** : gleicht kinematische Kikuchi-Band-Vorlagen mit der Radon-Karte (Liniendetektion) des experimentellen Bildes ab. Sie funktioniert auch ohne Master-Pattern. Liegt eines vor, wird die Rangfolge der Kandidaten anhand des Radon-Werts und der robusten ZNCC (mittelwertfreie normierte Kreuzkorrelation) mit dem simulierten Muster bestimmt.
- **Wörterbuchsuche** erzeugt aus dem Master-Pattern Muster für ein Raster von Orientierungen und vergleicht sie mittels robuster ZNCC mit dem experimentellen Bild. Radon-Wert und ZNCC bestimmen gemeinsam die Rangfolge. Ein Master-Pattern ist erforderlich.

**Orientierungskandidaten suchen** führt das gewählte Verfahren aus und listet bis zu 10 Kandidaten auf, den besten zuerst. Liegt ein Master-Pattern vor, wird die Orientierung des besten Kandidaten durch Bildkorrelation weiter verfeinert. Das Bild braucht keine Untergrundkorrektur: Vor der Suche und vor **Geometrie kalibrieren** wird es durch seinen glatten Untergrund geteilt. Die Einstellung **Untergrund glätten** beeinflusst das Ergebnis nicht.

Mit **+ Geometrie** wird auch die Detektorposition gesucht: X innerhalb ±3 mm und Z innerhalb ±12 mm; Y wird für die besten Kandidaten angepasst. Sinnvoll ist das, wenn die Detektorposition um einige mm abweichen kann. Ein Master-Pattern ist erforderlich, und die Suche dauert deutlich länger. Die Auswahl eines Kandidaten übernimmt neben der Orientierung auch dessen Detektorposition.

| Spalte | Bedeutung |
|--------|-----------|
| **#** | Rang (0 = bester) |
| **Score** | *z*-Wert für die Übereinstimmung der vorhergesagten Kikuchi-Bänder mit der Radon-Transformation des Messbildes |
| **Bands** | Übereinstimmende Bänder / vorhergesagte Bänder im Sichtfeld (nur bei der Radon-Suche, bei der Wörterbuchsuche steht hier 0/0) |
| **ZNCC** | Korrelation mit dem simulierten Muster |
| **Strong bands (hkl)** | Indizes der übereinstimmenden Bänder (nur Radon-Suche) |

**Ein Klick auf eine Zeile wendet diese Orientierung auf das gesamte Programm an**, einschließlich des simulierten Musters und aller anderen Fenster.

### Zonenachsen-Auswahl {#zone-axis-picking}

<!-- screenshot: FormEBSD, measured-pattern tab: the zone-axis picking controls (Zone axis / [u v w] / + geometry / Find / Clear) and the picked points -->

Die Orientierung lässt sich auch aus Bandschnittpunkten (Zonenachsen) bestimmen, die Sie von Hand auf dem experimentellen Bild auswählen.

- **Zonenachse** : schaltet die Auswahl ein. Ein linker Doppelklick auf das Muster fügt einen Punkt hinzu. Ein Linksklick wählt den Punkt im Umkreis von 5 Bildschirmpixeln aus, <kbd>CTRL</kbd> + Rechtsklick entfernt ihn. Der ausgewählte Punkt ist gelb, die übrigen sind cyan, und alle sind nummeriert.
- **[u v w]** : der Zonenachsenindex des ausgewählten Punktes. Lassen Sie 0 0 0 stehen, damit die Suche ihn zuordnet; ein eingegebener Index schränkt die Suche ein (nützlich bei Kristallen niedriger Symmetrie und hochindizierten Achsen).
- **+ Geometrie** : optimiert zusammen mit der Orientierung das Detektorzentrum (X, Y, Z, mm), indem das Pixelresiduum zwischen vorhergesagten und ausgewählten Zonenachsenpositionen minimiert wird. Dafür sind mindestens 4 zugeordnete Punkte nötig; die Auswahl eines Kandidaten übernimmt dann auch das Detektorzentrum.
- **Suchen** : sucht die Orientierungen, die die ausgewählten Zonenachsen erklären. Mindestens 2 Punkte sind nötig, wobei zwei mehrere Kandidaten übrig lassen können; drei genügen meist. Die Winkeltoleranz beträgt 2°; wird nichts gefunden, wird mit 5° erneut gesucht. Bis zu 10 Kandidaten werden in dieselbe Kandidatentabelle geschrieben.
- **Leeren** : entfernt alle ausgewählten Punkte, die eingegebenen Indizes und die Kandidaten der letzten Zonenachsensuche (kein Rückgängigmachen). Das Laden eines neuen experimentellen Bildes bewirkt dasselbe.

**Geometrie kalibrieren** verfeinert die Detektorgeometrie — Musterzentrum (PC) und Detektorabstand (DD) — abwechselnd mit der Orientierung, indem die ZNCC zwischen simuliertem und experimentellem Muster maximiert wird. Es erfordert das Master-Pattern. Die Neigung und die Seite (+Y oder −Y) des Detektors bleiben erhalten, und das Ergebnis wird in die Felder **Koordinaten des Detektorzentrums** X/Y/Z geschrieben. Verschiebt sich das Musterzentrum beim Abrastern der Probe im REM nur hinreichend wenig, können Sie die Kalibrierung vom Beginn des Experiments für die gesamte Bildserie verwenden.

---

## Siehe auch

- [Elektronenbahnen](8-electron-trajectory.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Anhang A1. Koordinatensysteme](appendix/a1-coordinate-system/2-diffraction.md)
