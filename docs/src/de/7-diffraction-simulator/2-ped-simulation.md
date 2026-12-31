# Simulation der Präzessions-Elektronenbeugung (PED)

Die Simulation der **PED (Precession Electron Diffraction)** berechnet Elektronenbeugungsbilder, die durch Präzession des einfallenden Strahls auf einem Kegel um die optische Achse erhalten werden.

> Die allen Modi gemeinsamen Operationen wie Zeichnen und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: **Wellenquelle = Elektron, Optik = Präzession (Elektron), Intensitätsberechnung = Dynamische Theorie (automatisch)**

![Beugungssimulator im PED-Modus](../../assets/cap-de-auto/FormDiffractionSimulator-ped.png)

---

## Übersicht

Bei der PED wird der Elektronenstrahl auf einem Kegel um die optische Achse in Präzession versetzt, und die Beugungsintensitäten werden über die Strahlrichtungen auf diesem Kegel gemittelt. Die Mittelung kann dynamische Effekte verringern, beseitigt sie aber nicht: Die Intensitäten hängen weiterhin von der Dicke ab und sind keine kinematischen Intensitäten.

---

## Wellenquelle {#wavelength-setup}

![Wellenquelle](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Wählen Sie **Elektron** als **Wellenquelle** und geben Sie die Energie oder die Wellenlänge ein (wie bei [SAED](1-saed-simulation.md#wave-length)).

---

## Optik {#incident-beam}

![Optik](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Wählen Sie unter **Optik** (der Geometrie des einfallenden Strahls) **Präzession (Elektron)**. **Intensitätsberechnung** ist dann fest auf **Dynamische Theorie** eingestellt, und das Einstellungsfeld der Bloch-Wellen-Methode sowie das Einstellungsfeld der Präzession erscheinen.

---

## Präzessions-Einstellungen

![Präzessionsparameter](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

| Parameter | Beschreibung | Empfohlen |
|-----------|-------------|-------------|
| **Präz.-Winkel** | Halber Öffnungswinkel des Präzessionskegels (mrad; 0,1–500, Standard 50). Der Standardwert von 50 mrad liegt über dem empfohlenen Bereich; geben Sie den Winkel Ihres Experiments ein | 10–40 mrad |
| **Schritt** | Anzahl der Parallelstrahl-Richtungen, die in gleichen Abständen auf dem Präzessionskegel berechnet werden (2–1080). Die Rechenzeit ist proportional dazu | **Auto** |
| **Auto** | Legt **Schritt** aus Präzessionswinkel und Dicke fest (standardmäßig ein). Zum Eingeben einer eigenen Zahl ausschalten | Ein |
| **Schritte vergleichen** | Öffnet ein Fenster, das die mit verschiedenen Schrittzahlen berechneten Intensitäten vergleicht ([siehe unten](#compare-steps)) | — |

### Anzahl der Schritte {#precession-steps}

Je größer der Präzessionswinkel und je dicker die Probe, desto stärker ändert sich die Intensität entlang des Kegels und desto mehr Richtungen sind nötig. **Auto** verwendet 0,16 × Präzessionswinkel (mrad) × Dicke (nm), aufgerundet auf ein Vielfaches von 36, mindestens 36 und höchstens 1080. Während der Kristall gedreht wird (durch Ziehen oder durch die automatische Drehung im Hauptfenster), wird das Bild mit 36 Schritten gezeichnet; nach dem Ende der Drehung wird es mit der automatischen Anzahl neu gezeichnet.

Die Tabelle zeigt, wie stark die Intensitäten von einer Rechnung mit mindestens viermal so vielen Schritten wie **Auto** abweichen: die Summe der absoluten Differenzen über alle Reflexe außer 000, geteilt durch die Gesamtintensität (Si und GaAs, 200 kV, 240 gebeugte Wellen, 0,5° von [001]).

| Präzessionswinkel | Dicke | 36 Schritte | 72 Schritte | Auto |
|---|---|---:|---:|---:|
| 17,5 mrad | 20 nm | 0,05–0,13 % | 0,01–0,04 % | 0,01–0,04 % (72) |
| 17,5 mrad | 50 nm | 6,9–11,0 % | 0,30–0,68 % | 0,02–0,05 % (144) |
| 17,5 mrad | 100 nm | 20–26 % | 8,4–11,5 % | 0,04–0,08 % (288) |
| 25 mrad | 50 nm | 24–28 % | 2,6–5,7 % | 0,03–0,05 % (216) |
| 50 mrad | 50 nm | 70–74 % | 32–42 % | 0,04–0,09 % (432) |

Diese Abweichung stammt nur von der Anzahl der Schritte. Schwache Reflexe und Reflexe höherer Laue-Zonen können stärker abweichen; prüfen Sie daher die verwendeten Reflexe mit **Schritte vergleichen**.

### Vergleich der Präzessionsschritte {#compare-steps}

Das Fenster rechnet einmal mit der Zahl in **Max. Schrittzahl** und listet für jeden Reflex die Intensität mit 1/4, 1/2 und allen Schritten sowie die Abweichungen vom Maximum (ΔI, %) auf. **Gesamtabweichung** ist die oben definierte Größe. Auch wenn die Abweichung bei 1/2 klein ist, erhöhen Sie **Max. Schrittzahl** noch einmal und prüfen Sie, dass sich die verwendeten Reflexe nicht ändern. Kristall, Orientierung, Präzessionswinkel, Dicke und Zahl der gebeugten Wellen werden aus dem Beugungssimulator übernommen, dessen Bild sich nicht ändert. Die Tabelle lässt sich als CSV-Datei speichern oder in die Zwischenablage kopieren.

---

## Intensitätsberechnung und Bloch-Wellen-Einstellungen

Die Beugungsintensitäten für jede Strahlrichtung werden mit der Bloch-Wellen-Methode berechnet, und die Mittelung der Intensitäten jedes Reflexes über alle Richtungen ergibt das PED-Bild.

![Bloch-Wellen-Parameter](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parameter | Beschreibung | Empfohlen |
|-----------|-------------|-------------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen je Einfallsrichtung (8–1000, Standard 240). Bei Gleichstand an der Auswahlgrenze können mehr Strahlen einbezogen werden. Der Aufwand der Eigenwertberechnung wächst mit $O(N^3)$ | Mit dem Standardwert beginnen und durch Erhöhen prüfen |
| **Dicke** | In der dynamischen Berechnung verwendete Probendicke (nm; 0,01–10000, Standard 50) | — |

Einzelheiten zur dynamischen Berechnung finden Sie unter [Dynamische Berechnung (Bloch-Wellen-Methode)](../appendix/a3-bloch-wave/calculation.md).

---

## Darstellung der Reflexe

![Darstellung](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Die Einträge sind dieselben wie unter [Darstellung der Spots bei SAED](1-saed-simulation.md#darstellung-der-spots) für **Dynamische Theorie**, wobei die Intensitäten über alle Strahlrichtungen gemittelt sind.

---

## Vergleich mit SAED

| Merkmal | SAED | PED |
|---------|------|-----|
| Strahl | Parallel, fest | Präzedierend (Kegelabtastung) |
| Dynamische Effekte | Können stark sein | Können durch Mittelung über die Orientierungen abnehmen |
| HOLZ-Reflexe | Mitunter schwer zu erkennen | Können deutlicher sichtbar sein |
| Zuverlässigkeit der Intensität | Für die Strukturanalyse möglicherweise unzureichend | Oft besser für die Strukturanalyse geeignet als SAED |
| Rechenzeit | Kurz | Lang |

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md)
- [SAED-Simulation](1-saed-simulation.md)
- [Dynamische Berechnung (Bloch-Wellen-Methode)](../appendix/a3-bloch-wave/calculation.md)
