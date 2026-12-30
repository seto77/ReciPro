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
| **Schritt** | Anzahl der auf dem Präzessionskegel abgetasteten Parallelstrahl-Richtungen (2–1080, Standard 36). Die Rechenzeit wächst linear damit. Dicke Proben brauchen mehr Richtungen: In Tests an Si und GaAs (200 kV, Präzessionswinkel 17,5 mrad) änderte der Übergang von 32 auf 64 Richtungen die Intensitäten bei 20 nm um weniger als 0,05 %, bei 100 nm aber um 7–8 % (relative L2-Differenz) | 36–72 |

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
