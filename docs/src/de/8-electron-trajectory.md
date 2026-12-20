# Elektronenbahnen

Der **Trajektorien-Simulator (Monte-Carlo-Methode)** berechnet die Elektronenbahnen innerhalb einer Probe mit der **Monte-Carlo-Methode**: Die einfallenden Elektronen erfahren elastische und inelastische Streuung, und die daraus resultierenden Verteilungen der rückgestreuten Elektronen (BSE) — Richtung, Energie beim Austritt, Eindringtiefe und laterale Ausbreitung — werden akkumuliert.
Die [12. EBSD-Simulation](12-ebsd-simulation.md) verwendet für ihre Winkel-/Energie-/Tiefen-Gewichtung dieselbe Monte-Carlo-Engine, führt sie aber intern mit eigenen Einstellungen aus; die Ergebnisse dieses Fensters werden nicht an sie übergeben.

![Electron Trajectory](../assets/cap-de-auto/FormTrajectory.png)

Das Fenster besteht aus drei Spalten: links die **3-D-Trajektorienansicht**, in der Mitte die **Statistik** und das Stereonetz der **BSE-Richtungsverteilung**, rechts drei **Histogramme**. Zusammensetzung und Dichte der Probe stammen von dem im Hauptfenster ausgewählten Kristall; hier werden nur die Strahlenergie, die Probenkippung und die Anzahl der Trajektorien eingestellt.

---

## Tastatur- & Maus-Kurzbefehle

Die Trajektorien werden in einer 3-D-OpenGL-Ansicht dargestellt. Sie verwendet die Standard-[Ansichtsnavigation](21-shortcuts.md) von ReciPro, aber **das Verschieben ist deaktiviert** — verwenden Sie die Ansichts-Voreinstellungstasten, um zu den Standardorientierungen zu springen.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linksziehen | Modell drehen |
| Rechtsziehen nach oben/unten oder Mausrad | Zoomen |
| <kbd>CTRL</kbd> + Rechtsdoppelklick | Zwischen orthografischer / perspektivischer Projektion umschalten |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für eine Übersicht aller Fenster.

---

## Berechnungsbedingungen

Die Bedienelemente am oberen Fensterrand legen den Lauf fest:

- **Trajektorien simulieren** : startet den Monte-Carlo-Lauf. Die Statusleiste am unteren Rand meldet die verstrichene Zeit für die Trajektorienberechnung, das Zeichnen der Diagramme und das 3-D-Rendering getrennt.
- **Number of trajectories** (100–1.000.000, Standard 100.000) : wie viele einfallende Elektronen verfolgt werden. Mehr Elektronen verringern das statistische Rauschen aller unten beschriebenen Verteilungen; die Laufzeit wächst dabei linear.
- **Probenkippung** (°, −90 bis 0, Standard 0) : Kippung der Probenoberfläche um die *X*-Achse. Für senkrechten Einfall bei 0 belassen; mit **−70°** lässt sich die Geometrie des [EBSD-Simulators](12-ebsd-simulation.md) nachbilden, bei der die starke Kippung die Rückstreuausbeute erhöht.
- **Energie** (keV) / **Wellenlänge** / **Unit** – kinetische Energie der einfallenden Elektronen und zugehörige relativistische Wellenlänge. Bei der Bahnverfolgung werden die Parameter der elastischen und inelastischen Streuung für die jeweils aktuelle Elektronenenergie bestimmt.

Eine Änderung von **Probenkippung** oder **Energie** nach einem Lauf ändert das angezeigte Ergebnis nicht: Bis **Trajektorien simulieren** erneut gedrückt wird, verwendet jedes Neuzeichnen (3-D-Ansicht, Stereonetz, Histogramme) die Kippung und Energie, mit denen die Trajektorien berechnet wurden. <!-- 261105Cl 監査: FormTrajectory.cs calcTilt/calcEnergy (9890ced0) -->

Ein Elektron wird verfolgt, bis es die Probe verlässt oder seine Energie auf **2 keV** fällt (fester Schwellenwert). Elektronen, die mit mehr als 2 keV austreten, werden als rückgestreute Elektronen gezählt; η (ihr Anteil an allen einfallenden Elektronen), die mittlere BSE-Energie, das Stereonetz und die Histogramme unten werden aus diesen Elektronen berechnet. Wirkungsquerschnitt, mittlere freie Weglänge und Bremsvermögen in der **Statistik** sind Modellwerte bei der Strahlenergie.

Die Streumodelle selbst sind nicht wählbar: Die elastischen Wirkungsquerschnitte stammen aus der mitgelieferten NIST-Mott-Tabelle (außerhalb ihres Gültigkeitsbereichs wird auf die abgeschirmte Rutherford-Formel zurückgegriffen), das Bremsvermögen aus der relativistischen Bethe-Formel mit der Joy–Luo-Korrektur. Das tatsächlich verwendete Modell wird in der **Statistik** neben dem Wirkungsquerschnitt und dem Bremsvermögen angegeben. Was diese Modelle sind, erläutert [Abschwächung & Transport](appendix/a2-beam-interaction/attenuation-transport.md).

### 3-D-Trajektorienansicht

Trajektorien rückgestreuter Elektronen werden **rot** gezeichnet, **blau** die Bahnen, deren Verfolgung in der Probe bei einer Energie von 2 keV oder weniger endet. Entlang jedes Weges verblasst die Farbe in 16 Stufen zu Weiß/transparent, während das Elektron Energie verliert. Der Weg nach dem Austritt (siehe unten) wird als kurzes **orangefarbenes** Segment gezeichnet, dessen Länge proportional zur Austrittsenergie ist. Die konzentrischen Hilfskreise sind in nm (bzw. µm) beschriftet, und **+X**, **+Y**, **+Z (=beam)** kennzeichnen die Achsen.

- **Von der Z-Achse (=Strahlrichtung)** / **Von der X-Achse (Rotationsachse)** / **Flächennormale** : richten die Ansicht auf die Standardrichtungen aus.
- **Anzahl der zu zeichnenden Trajektorien** (1–100.000, Standard 500) : wie viele der berechneten Trajektorien dargestellt werden (alle 100.000 zu zeichnen wäre unübersichtlich und langsam). Die Auswahl folgt der Berechnungsreihenfolge. Sind die in der Probe endenden Bahnen ausgeblendet, werden nur rückgestreute Elektronen gezählt.
- **Achsen zeichnen** / **Hilfskreise zeichnen** : die Achsenpfeile und der Entfernungsmaßstab.
- **In der Probe endende Trajektorien zeichnen** : auch Bahnen anzeigen, deren Verfolgung endet, sobald die Elektronenenergie in der Probe auf 2 keV oder darunter sinkt.
- **Pfad nach dem Austritt zeichnen** : den Weg eines rückgestreuten Elektrons auch nach dem Verlassen der Oberfläche weiterzeichnen.

---

## Statistik

![Statistik](../assets/cap-de-auto/FormTrajectory.panel2.groupBoxStatistics.png)

Wirkungsquerschnitt, mittlere freie Weglänge für elastische Streuung und Bremsvermögen beziehen sich auf die Einfallsenergie der letzten Berechnung. Rückstreukoeffizient und mittlere Austrittsenergie ergeben sich aus den Elektronenbahnen. Beim Wirkungsquerschnitt und beim Bremsvermögen ist das Modell, das den Wert geliefert hat, in Klammern angegeben.

- **Elastischer Streuquerschnitt (σ_E)** (nm²) — gesamter elastischer Wirkungsquerschnitt pro Atom.
- **Elastische mittlere freie Weglänge (λ)** (nm) — mittlere Strecke zwischen elastischen Streuereignissen.
- **Bremsvermögen (dE/ds)** (eV/nm, negativ) — Änderung der Elektronenenergie pro Weglängeneinheit mit Vorzeichen.
- **Rückstreukoeffizient, η** (%) — der Anteil der einfallenden Elektronen, die die Probe mit einer Energie über 2 keV durch die Eintrittsfläche verlassen. Auf dieser Größe beruht der BSE-Bildkontrast.
- **Mittlere BSE-Energie** (keV) — mittlere Energie der rückgestreuten Elektronen im Moment ihres Austritts. Wird als „-“ angezeigt, wenn kein Elektron rückgestreut wird (die Histogramme sind dann leer). <!-- 261105Cl 監査: FormTrajectory.cs DrawStatistics (count == 0) -->

---

## BSE-Richtungsverteilung

![BSE-Richtungsverteilung](../assets/cap-de-auto/FormTrajectory.panel2.groupBoxDirectionDistribution.png)

Winkelverteilung der rückgestreuten Elektronen, dargestellt in einem Stereonetz, dessen Zentrum der Richtung der Oberflächennormalen entspricht.

- **Häufigkeit** / **Mittlere Energie** / **Energie-Standardabweichung** : die farbkodierte Größe — Anzahl der Elektronen je Richtungsklasse geteilt durch deren projizierte Fläche, mittlere Energie der Elektronen oder Standardabweichung ihrer Energie.
- **Achsen zeichnen** : blendet die Richtungen +X / ±Y / ±Z ein.
- Mit **Min** und **Max** legen Sie die Grenzen der Farbskala fest, mit **Auflösung** die Winkelauflösung der Projektion in Grad und mit **Farbe** die Farbpalette.

---

## Histogramme

![Histogramme](../assets/cap-de-auto/FormTrajectory.flowLayoutPanelProfiles.png)

Drei Verteilungen der rückgestreuten Elektronen. Jede Klasse enthält den Anteil aller rückgestreuten Elektronen, die in sie fallen (die Klassenwerte summieren sich zu 1; sie werden nicht durch die Klassenbreite geteilt).

### BSE-Energieverteilung beim Austritt

Histogramm der **Energie, die die rückgestreuten Elektronen beim Verlassen der Probe noch besitzen** (keV) — nicht ihres Energieverlusts. Der EBSD-Simulator gewichtet die Energieintegration des Master-Musters mit einer solchen Verteilung, die er aus seinem eigenen Monte-Carlo-Lauf gewinnt.

### Maximale oberflächenparallele BSE-Distanz

Das Histogramm zeigt für jedes rückgestreute Elektron den größten **lateralen** Abstand (nm) vom Eintrittspunkt. Dazu wird die Bahn auf die Probenoberfläche projiziert. An der Verteilung lässt sich abschätzen, wie weit sich die rückgestreuten Elektronen seitlich ausbreiten und wie sich das auf die Ortsauflösung bei der BSE-Bildgebung und bei EBSD auswirkt.

### Maximale BSE-Eindringtiefe

Histogramm der größten Tiefe **senkrecht zur Oberfläche** (nm), die jedes rückgestreute Elektron vor dem Austritt erreicht hat.

---

## Siehe auch

- [EBSD-Simulation](12-ebsd-simulation.md)
- [EBSD-Berechnung](appendix/a3-bloch-wave/ebsd.md)
- [Abschwächung & Transport](appendix/a2-beam-interaction/attenuation-transport.md) — die hier verwendeten elastischen Wirkungsquerschnitte, das Bremsvermögen und die Reichweiten.
- [Dynamische Beugung (Bloch-Welle)](appendix/a3-bloch-wave/index.md)
- [HRTEM/STEM-Simulator](9-hrtem-stem-simulator/index.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
