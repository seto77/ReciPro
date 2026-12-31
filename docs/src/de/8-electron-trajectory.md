# Elektronenbahnen

Der **Trajektorien-Simulator (Monte-Carlo-Methode)** berechnet die Bahnen von Elektronen, die in einer Probe elastisch und inelastisch gestreut werden, mit der **Monte-Carlo-Methode**. Für die rückgestreuten Elektronen (BSE) liefert er die Verteilungen von Richtung, Energie beim Austritt, Eindringtiefe und lateraler Ausbreitung.

Die [12. EBSD-Simulation](12-ebsd-simulation.md) verwendet dieselbe Monte-Carlo-Engine, führt sie aber mit eigenen Einstellungen aus; die Ergebnisse dieses Fensters werden nicht an sie übergeben.

![Electron Trajectory](../assets/cap-de-auto/FormTrajectory.png)

Das Fenster besteht aus drei Spalten: links die **3-D-Trajektorienansicht**, in der Mitte die **Statistik** und das Stereonetz der **BSE-Richtungsverteilung**, rechts drei **Histogramme**. Zusammensetzung und Dichte der Probe stammen von dem im Hauptfenster ausgewählten Kristall.

---

## Tastatur- & Maus-Kurzbefehle

Die 3-D-Ansicht verwendet die Standard-[Ansichtsnavigation](21-shortcuts.md) von ReciPro, aber **das Verschieben ist deaktiviert**.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linksziehen | Modell drehen |
| Rechtsziehen nach oben/unten oder Mausrad | Zoomen |
| <kbd>CTRL</kbd> + Rechtsdoppelklick | Zwischen orthografischer / perspektivischer Projektion umschalten |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für eine Übersicht aller Fenster.

---

## Berechnungsbedingungen

- **Trajektorien simulieren** : startet den Monte-Carlo-Lauf. Die Statusleiste meldet die verstrichenen Zeiten für die Trajektorienberechnung, das Zeichnen der Diagramme und das 3-D-Rendering.
- **Anzahl der Trajektorien** (100–1.000.000, Standard 100.000) : wie viele einfallende Elektronen verfolgt werden. Mehr Elektronen verringern das statistische Rauschen der Verteilungen; die Laufzeit wächst dabei linear.
- **Probenkippung** (°, −90 bis 0, Standard 0) : Kippung der Probenoberfläche um die *X*-Achse. Für senkrechten Einfall bei 0 belassen; mit **−70°** lässt sich die Geometrie des [EBSD-Simulators](12-ebsd-simulation.md) nachbilden, bei der die starke Kippung die Rückstreuausbeute erhöht.
- **Energie** (keV) / **Wellenlänge** / **Unit** : kinetische Energie der einfallenden Elektronen und zugehörige relativistische Wellenlänge; eine Änderung der einen aktualisiert die andere. Bei der Bahnverfolgung werden die Parameter der elastischen und inelastischen Streuung für die jeweils aktuelle Elektronenenergie bestimmt.

Eine Änderung von **Probenkippung** oder **Energie** nach einem Lauf ändert das angezeigte Ergebnis erst, wenn **Trajektorien simulieren** erneut gedrückt wird.

Ein Elektron wird verfolgt, bis es die Probe verlässt oder seine Energie auf **2 keV** fällt (fester Schwellenwert). Elektronen, die mit mehr als 2 keV austreten, werden als rückgestreute Elektronen gezählt; die mittlere BSE-Energie, das Stereonetz und die Histogramme werden nur aus diesen Elektronen berechnet.

Die Streumodelle sind nicht wählbar: Die elastischen Wirkungsquerschnitte stammen aus der NIST-Mott-Tabelle (außerhalb ihres Bereichs abgeschirmte Rutherford-Formel), das Bremsvermögen aus der relativistischen Bethe-Formel mit der Joy–Luo-Korrektur. Die Formeln und ihre Gültigkeitsbereiche finden Sie unter [Abschwächung & Transport](appendix/a2-beam-interaction/attenuation-transport.md).

### 3-D-Trajektorienansicht

Trajektorien rückgestreuter Elektronen werden **rot** gezeichnet, **blau** die Bahnen, deren Verfolgung in der Probe endet; die Farbe verblasst in 16 Stufen zu Weiß/transparent, während das Elektron Energie verliert. Der Weg nach dem Austritt ist ein kurzes **orangefarbenes** Segment, dessen Länge proportional zur Austrittsenergie ist. Die konzentrischen Hilfskreise sind in nm (bzw. µm) beschriftet, und **+X**, **+Y**, **+Z (=beam)** kennzeichnen die Achsen.

- **Von der Z-Achse (=Strahlrichtung)** / **Von der X-Achse (Rotationsachse)** / **Flächennormale** : richten die Ansicht auf die Standardrichtungen aus.
- **Anzahl der zu zeichnenden Trajektorien** (1–100.000, Standard 500) : die maximale Anzahl der angezeigten Trajektorien. Große Anzahlen sind langsam und unübersichtlich. Die Auswahl folgt der Berechnungsreihenfolge. Sind die in der Probe endenden Bahnen ausgeblendet, werden nur rückgestreute Elektronen gezählt.
- **Achsen zeichnen** / **Hilfskreise zeichnen** : die Achsenpfeile und der Entfernungsmaßstab.
- **Bahnen zeigen, die in der Probe enden** : zeichnet auch die Elektronen, deren Energie in der Probe auf 2 keV oder darunter sinkt.
- **Pfad nach dem Austritt zeichnen** : den Weg eines rückgestreuten Elektrons auch nach dem Verlassen der Oberfläche weiterzeichnen.

---

## Statistik

![Statistik](../assets/cap-de-auto/FormTrajectory.panel2.groupBoxStatistics.png)

Wirkungsquerschnitt, mittlere freie Weglänge für elastische Streuung und Bremsvermögen sind Modellwerte bei der Einfallsenergie der letzten Berechnung. Beim Wirkungsquerschnitt und beim Bremsvermögen ist das verwendete Modell in Klammern angegeben.

- **Elastischer Streuquerschnitt (σ_E)** (nm²) : gesamter elastischer Wirkungsquerschnitt pro Atom.
- **Elastische mittlere freie Weglänge (λ)** (nm) : mittlere Strecke zwischen elastischen Streuereignissen.
- **Bremsvermögen (dE/ds)** (eV/nm, negativ) : Änderung der Elektronenenergie pro Weglängeneinheit.
- **Rückstreukoeffizient, η** (%) : der Anteil der einfallenden Elektronen, die die Probe mit einer Energie über 2 keV durch die Eintrittsfläche verlassen. Auf dieser Größe beruht der BSE-Bildkontrast.
- **Mittlere BSE-Energie** (keV) : mittlere Energie der rückgestreuten Elektronen im Moment ihres Austritts. Wird als „-“ angezeigt, wenn kein Elektron rückgestreut wird.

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

Drei Verteilungen der rückgestreuten Elektronen. Jede Klasse enthält den Anteil aller rückgestreuten Elektronen, die in sie fallen (die Werte summieren sich zu 1; sie werden nicht durch die Klassenbreite geteilt).

### BSE-Energieverteilung beim Austritt

Histogramm der **Energie, die die rückgestreuten Elektronen beim Verlassen der Probe noch besitzen** (keV) — nicht ihres Energieverlusts.

### Maximale oberflächenparallele BSE-Distanz

Histogramm des größten **lateralen** Abstands (nm) jedes rückgestreuten Elektrons von seinem Eintrittspunkt, gemessen entlang der Probenoberfläche. Es zeigt die laterale Ausbreitung der Elektronen, die die Ortsauflösung bei der BSE-Bildgebung und bei EBSD beeinflusst.

### Maximale BSE-Eindringtiefe

Histogramm der größten Tiefe **senkrecht zur Oberfläche** (nm), die jedes rückgestreute Elektron vor dem Austritt erreicht hat.

---

## Siehe auch

- [EBSD-Simulation](12-ebsd-simulation.md)
- [EBSD-Berechnung](appendix/a3-bloch-wave/ebsd.md)
- [Abschwächung & Transport](appendix/a2-beam-interaction/attenuation-transport.md)
- [Dynamische Beugung (Bloch-Welle)](appendix/a3-bloch-wave/index.md)
- [HRTEM/STEM-Simulator](9-hrtem-stem-simulator/index.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
