# Simulation der Röntgen-/Neutronenbeugung

Die **Simulation der Röntgen-/Neutronenbeugung** berechnet Einkristall-Beugungsmuster für Röntgenstrahlung und Neutronen. Sie ist einer der Hauptmodi des [Beugungssimulators](index.md).

> Die allen Modi gemeinsamen Vorgänge wie Zeichnen und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: Wellenquelle = Röntgen / Neutron · Optik = Paralleler Strahl / Präzession (Röntgen, ZOLZ) / Rück-Laue (Röntgen) · Intensitätsberechnung = Nur Anregungsfehler / Kinematisch & Anr.-Fehler

![Beugungssimulator im Röntgen-/Neutronenmodus](../../assets/cap-de-auto/FormDiffractionSimulator-xray.png)

---

## Übersicht

Die in der Beugung üblichen Röntgenwellenlängen sind größer als die Elektronenwellenlängen in einem typischen Transmissionselektronenmikroskop. Die Ewald-Kugel ist daher stärker gekrümmt. Im Allgemeinen erfüllen weniger reziproke Gitterpunkte gleichzeitig die Beugungsbedingung. Bei schwacher Mehrfachstreuung lassen sich die Intensitäten mit der kinematischen Theorie annähern. ReciPro unterstützt dynamische Beugungsrechnungen nur für Elektronen.

---

## Wellenquelle {#wave-length}

![Wellenquelle](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Wählen Sie **Röntgen** als **Wellenquelle**. Röntgenstrahlen können auf zwei Arten angegeben werden: charakteristische Röntgenstrahlung und Synchrotronstrahlung.

### Charakteristische Röntgenstrahlung

Die Wahl eines **Elements** und eines **Übergangs** legt die charakteristische Röntgenwellenlänge fest. Der Übergang wird in Siegbahn-Notation angegeben (Kα₁ / Kα₂ / Kβ usw.). Kα₁-Wellenlängen repräsentativer Elemente:

| Element | Linie | Wellenlänge (Å) | Energie (keV) |
|---------|------|-----------------|--------------|
| Cu | Kα₁ | 1.5406 | 8.048 |
| Mo | Kα₁ | 0.7093 | 17.479 |
| Co | Kα₁ | 1.7890 | 6.930 |
| Cr | Kα₁ | 2.2897 | 5.415 |

### Synchrotronstrahlung

Setzen Sie **Element** auf **0:  Custom** und geben Sie die Energie (keV) oder Wellenlänge (Å) direkt ein. Es kann jede beliebige Wellenlänge verwendet werden.

---

## Optik {#incident-beam-mode}

![Optik](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Für Röntgenstrahlen sind drei Modi verfügbar.

### Paralleler Strahl {#parallel}

Eine ebene Welle fällt auf den Kristall ein.

### Präzession (Röntgen, ZOLZ) — Präzessionskamera {#precession-x-ray--precession-camera}

Simuliert eine Röntgen-Präzessionsaufnahme, die nur die Schicht der Laue-Zone nullter Ordnung (ZOLZ) des reziproken Gitters erfasst. Debye-Ringe werden als Kreise mit dem Radius $2L_2\sin\theta$ gezeichnet ($L_2$ = Kameralänge 2), wie die 2θ-Skalenkreise.

### Rück-Laue (Röntgen) — Rückstrahl-Laue {#back-laue-back-reflection-laue}

Simuliert ein Rückstrahl-Laue-Muster mit weißer (polychromatischer) Röntgenstrahlung. Die Energie-/Wellenlängenfelder und die Elementauswahl des Steuerelements **Wellenquelle** werden ausgeblendet, und stattdessen wird **Flat white** angezeigt. Die Reflexe werden auf einen ebenen Detektor **senkrecht zum Strahl** im Abstand der Kameralänge auf der Quellenseite projiziert. Die Detektorkippung **Tau / Phi** der [Detektorgeometrie](index.md#detector-geometry) wird nicht verwendet.

- Das weiße Spektrum wird bei **50 keV** abgeschnitten: Reflexe werden bis $d = \lambda(50\ \text{keV})/2$ gesammelt, und es wird keine spektrale Gewichtung angewendet.
- Harmonische $n\mathbf{g}$, die auf derselben Geraden durch den Ursprung liegen, fallen auf denselben Spot; ihre $\lvert F\rvert^2$ werden summiert und auf den stärksten Spot normiert.
- **Anomale Dispersion (f', f'')** ist deaktiviert (die Energie ist nicht eindeutig), und **Reflexradius** hat in diesem Modus keine Einheit.
- 2θ (Mausposition, Reflexbeschriftungen und 2θ-Skala) ist der Streuwinkel: 180° am Strahlloch in der Mitte, nach außen abnehmend.
- Bei mehr als einem Kristall (oder mit aktivierter **Farbe je Kristall**) erhalten die Reflexe jedes Kristalls dessen Farbe.

---

## Intensitätsberechnung

![Intensity](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Die folgenden Beschreibungen gelten für Röntgenbeugung mit parallelem Strahl und für Präzessionsaufnahmen. Bei **Rück-Laue (Röntgen)** verwenden beide Einstellungen das Betragsquadrat des Strukturfaktors und summieren die Intensitäten überlagerter Beugungsordnungen.

### Nur Anregungsfehler

Bei parallelem Strahl hängt die Größe oder Helligkeit des Reflexes vom radialen Abstand des reziproken Gitterpunkts von der Ewald-Kugel ab, bei Präzession vom Abstand zur Ebene der Laue-Zone nullter Ordnung. Der Grenzabstand und die nur in diesem Modus erscheinenden Optionen (verbotene Reflexe usw.) sind dieselben wie bei [SAED](1-saed-simulation.md#nur-anregungsfehler).

### Kinematisch & Anr.-Fehler

Zusätzlich zum Anregungsfehler wird das Betragsquadrat des Strukturfaktors $\lvert F_{hkl} \rvert^2$ in die Intensität einbezogen. Der Lorentz- und der Polarisationsfaktor werden nicht berücksichtigt.

- **Anomale Dispersion (f', f'')** (nur für Röntgenstrahlung, standardmäßig aktiviert) addiert bei der aktuellen Röntgenenergie die Korrekturen f′ und f″ zu den atomaren Streufaktoren, auch für die Debye-Ringe. In einem nichtzentrosymmetrischen Kristall kann dies das Friedelsche Gesetz verletzen. Die Reflexe $hkl$ und $\bar h\bar k\bar l$ (Bijvoet-Paar) können dann unterschiedliche Intensitäten haben. Siehe [Strukturfaktor](../appendix/a2-beam-interaction/structure-factor.md).

---

## Darstellung der Spots

![Appearance](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Die Einträge sind dieselben wie unter [Darstellung der Spots bei SAED](1-saed-simulation.md#darstellung-der-spots).

---

## Debye-Ringe (polykristallin)

Aktivieren Sie **Debye-Ringe** in der Symbolleiste, um die Debye-Ringe einer polykristallinen Probe anzuzeigen. Die Einstellungen finden Sie auf der Registerkarte **Debye** unter [Registerkarten für die Überlagerungen](index.md#drawing-overlay-tabs).

---

## Neutronenbeugung

Wählen Sie unter **Wellenquelle** die Option **Neutron**, um ein Neutronenbeugungsmuster zu berechnen.
Geben Sie die Energie (meV) oder die Wellenlänge (Å oder nm, umschaltbar; Standard Å) ein. Unter **Optik** steht nur **Paralleler Strahl** zur Verfügung, und für die Intensitätsberechnung **Nur Anregungsfehler** oder **Kinematisch & Anr.-Fehler**. In die kinematische Intensität geht anstelle des atomaren Streufaktors die Neutronenstreulänge ein.

---

## Unterschiede zwischen Röntgen- und Elektronenbeugung

| Merkmal | Röntgenbeugung | Elektronenbeugung |
|---------|-------------------|----------------------|
| Wellenlänge | Lang (0.5–2.5 Å) | Kurz (0.02–0.04 Å) |
| Krümmung der Ewald-Kugel | Groß | Klein (nahezu flach) |
| Gleichzeitige Reflexe | Wenige | Viele |
| Streufaktor | Atomformfaktor $f(s)$ | Elektronenstreufaktor $f_e(s)$ |
| Dynamische Effekte | Meist klein | Groß |
| Auslöschungsregeln | Gelten in der kinematischen Berechnung. Im Experiment können durch Mehrfachbeugung verbotene Reflexe auftreten. | Können durch Mehrfachstreuung verletzt werden |

---

## Allgemeine Vorgänge

Die Detektorgeometrie wird im unten gezeigten Fenster eingestellt (siehe [Detektorgeometrie](index.md#detector-geometry)).

![Einstellungen der Detektorgeometrie](../../assets/cap-de-auto/FormDiffractionSimulatorGeometry.png)

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [SAED-Simulation](1-saed-simulation.md)
- [Präzessions-Elektronenbeugung (PED) — Simulation](2-ped-simulation.md)
- [Konvergente Elektronenbeugung (CBED) — Simulation](3-cbed-simulation.md)
- [Koordinatensystem — Kristallorientierung](../appendix/a1-coordinate-system/1-orientation.md)
