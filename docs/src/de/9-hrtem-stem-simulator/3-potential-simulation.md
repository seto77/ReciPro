# Potentialsimulation

Die **Potentialsimulation** berechnet und zeigt die 2D-Verteilung des projizierten Kristallpotentials.

![Potential mode of the simulator](../../assets/cap-de-auto/FormImageSimulator-potential.png)

> Für die Steuerelemente links (Ergebnisanzeige und Helligkeit) siehe die [Übersichtsseite](index.md#display-settings).

---

## Übersicht

Da dieser Modus weder Linsenfehler noch Detektoreffekte noch dickenabhängige dynamische Effekte enthält, eignet er sich gut zur Untersuchung der Kristallstruktur selbst.

> Im Potentialmodus werden die Panels für Probendicke, Intensitätsnormierung und **Einzel-/Serienmodus** nicht angezeigt.

---

## TEM-Bedingungen

![TEM-Bedingungen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxOpticalProperty.groupBoxTEMConditions.png)

- **Beschl.-Spannung** — Beschleunigungsspannung (kV). Sie legt die Elektronenwellenlänge fest und wird zur Berechnung der Fourier-Koeffizienten $U_g$ des Potentials verwendet.

> **Defokus, Cs, Cc, β, ΔV und die CTF sind im Potentialmodus inaktiv** und erscheinen ausgegraut.

---

## Potential-Optionen

![Potential-Optionen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.groupBoxPotentialOption.png)

Wählt, welches Potential angezeigt wird und wie es dargestellt wird.

### Zielpotential

| Typ | Beschreibung |
|------|-------------|
| **$U_g$ — Potential der elastischen Streuung** | Das (elektrostatische) Kristallpotential, das für die elastische Streuung verantwortlich ist. Stellt die Streustärke dar |
| **$U'_g$ — Absorptionspotential** | Das imaginäre (Absorptions-)Potential, das aus der thermisch diffusen Streuung (TDS) entsteht. Stellt den Verlust aus dem elastischen Kanal dar |

$U_g$ und $U'_g$ können gleichzeitig angezeigt werden (für jedes angekreuzte wird ein Bereich hinzugefügt).

### Darstellungsmethode

| Modus | Optionen |
|------|---------|
| **Betrag und Phase** | **Beide** / **Nur Betrag** / **Nur Phase** (die Phase wird mit einem Farbkreis dargestellt, und darunter wird eine Phasenskala gezeigt) |
| **Real- und Imaginärteil** | **Beide** / **Nur Realteil** / **Nur Imaginärteil** |

---

## Bildeigenschaft

![Bildeigenschaften](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxImageProperty.png)

- **Größe (B×H)** — Pixelabmessungen des erzeugten Bildes (Standard 512×512).
- **Auflösung** — Abtastauflösung (pm/px).

---

## Wellen

![Wellen](../../assets/cap-de-auto/FormImageSimulator.splitContainer1.groupBoxSimulation.panelModeOptions.panelImageProperties.groupBoxDiffractedWaves.png)

- Zahl der gebeugten Strahlen, die in der Fourier-Synthese des Potentials verwendet werden (Standard 80). Größere Werte beziehen höhere Raumfrequenzen ein und geben feinere Details des Potentials wieder.

---

## Bildanpassung (linke Seite)

Helligkeit (Min / Max), Farbskala und das Elementarzellen-Gitter-Overlay werden auf der linken Seite unter **Anpassen** und **Anzeige** eingestellt (siehe die [Übersichtsseite](index.md#display-settings)).

---

## Siehe auch

- [HRTEM/STEM-Simulator (Übersicht)](index.md)
- [HRTEM-Simulation](1-hrtem-simulation.md)
- [STEM-Simulation](2-stem-simulation.md)
