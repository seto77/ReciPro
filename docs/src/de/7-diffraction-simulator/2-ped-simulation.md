# Simulation der Präzessions-Elektronenbeugung (PED)

Die Simulation der **PED (Precession Electron Diffraction)** berechnet Elektronenbeugungsbilder, die durch Präzession des einfallenden Strahls auf einem Kegel um die optische Achse erhalten werden.

> Diese Seite listet alle Einstellungen auf, die auf der rechten Seite erscheinen, wenn Sie **Wellenquelle = Elektron, Optik = Präzession (Elektron), Intensitätsberechnung = Dynamische Theorie (automatisch)** auswählen. Beachten Sie, dass **die Auswahl von Präzession (Elektron) unter Optik die Intensitätsberechnung automatisch auf Dynamische Theorie umschaltet**. Fensterweite Operationen wie Zeichnen und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: **Wellenquelle = Elektron, Optik = Präzession (Elektron), Intensitätsberechnung = Dynamische Theorie (automatisch)**

![Beugungssimulator im PED-Modus](../../assets/cap-de-auto/FormDiffractionSimulator-ped.png)

---

## Übersicht

Bei der PED wird der Elektronenstrahl auf einem Kegel um die optische Achse in Präzession versetzt, und die Beugungsintensitäten werden über die Strahlrichtungen auf diesem Kegel gemittelt. Im Vergleich zur konventionellen SAED bietet dies die folgenden Vorteile:

- Die Mittelung über die Strahlrichtungen kann dynamische Effekte verringern. Die Intensitäten hängen weiterhin von der Dicke ab und sind keine kinematischen Intensitäten
- Reflexe höherer Laue-Zonen (HOLZ) können deutlicher sichtbar werden
- Die Intensitäten eignen sich oft besser für die Strukturanalyse als SAED-Intensitäten

---

## Wellenquelle {#wavelength-setup}

![Wellenquelle](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Da es sich bei PED um Elektronenbeugung handelt, wählen Sie **Elektron** als **Wellenquelle**. Geben Sie die Elektronenenergie (keV) oder die Wellenlänge (Å oder nm, Standard Å) ein. ReciPro berechnet die jeweils andere Größe aus der relativistischen Energie-Wellenlängen-Beziehung.

---

## Optik {#incident-beam}

![Optik](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Wählen Sie unter **Optik** (der Geometrie des einfallenden Strahls) **Präzession (Elektron)** (nur verfügbar, wenn **Elektron** ausgewählt ist).

> **Hinweis** : Die Auswahl von **Präzession (Elektron)** **schaltet die Intensitätsberechnung automatisch auf Dynamische Theorie um**, und das Einstellungsfeld der Bloch-Wellen-Methode sowie das Einstellungsfeld der Präzession erscheinen. **Nur Anregungsfehler** / **Kinematisch & Anr.-Fehler** können nicht mehr ausgewählt werden.

---

## Präzessions-Einstellungen

![Präzessionsparameter](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelPED.png)

Legen Sie die Form und die Abtastung des Präzessionskegels fest.

| Parameter | Beschreibung | Empfohlen |
|-----------|-------------|-------------|
| **Präz.-Winkel** | Präzessionswinkel, d. h. der halbe Öffnungswinkel des Präzessionskegels (mrad; 0,1–500, Standard 50) <!-- 261106Cl 仕上げ R3 D1: 欄名 Halbwinkel → Präz.-Winkel -->. Der Standardwert von 50 mrad liegt über dem empfohlenen Bereich; gib den Winkel deines Experiments ein | 10–40 mrad |
| **Schritt** | Anzahl der auf dem Präzessionskegel abgetasteten Parallelstrahl-Richtungen (2–1080, Standard 36). Größere Werte ergeben eine glattere Integration, erhöhen aber die Rechenzeit linear. Dicke Proben brauchen mehr Richtungen: In Tests an Si und GaAs bei 200 kV und 17,5 mrad mit 64 und 128 Wellen änderte der Übergang von 32 auf 64 Richtungen den Satz der Intensitäten bei 20 nm um weniger als 0,05 %, bei 100 nm aber um 7–8 % (relative L2-Differenz einschließlich des Direktstrahls) | 36–72 |

---

## Intensitätsberechnung und Bloch-Wellen-Einstellungen

Sobald **Präzession (Elektron)** ausgewählt ist, wird **Intensitätsberechnung** fest auf **Dynamische Theorie** (automatisch) eingestellt. Für den Parallelstrahl in jeder Präzessionsrichtung wird die Beugungsintensität mit der Bloch-Wellen-Methode (dynamische Berechnung) berechnet. Für das PED-Bild wird die Intensität jedes Reflexes über alle Präzessionsschritte gemittelt.

![Bloch-Wellen-Parameter](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

| Parameter | Beschreibung | Empfohlen |
|-----------|-------------|-------------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen je Einfallsrichtung (8–1000, Standard 240). Bei Gleichstand an der Auswahlgrenze können mehr Strahlen einbezogen werden. Der Aufwand der Eigenwertberechnung wächst mit $O(N^3)$ | Mit dem Standardwert beginnen und durch Erhöhen prüfen |
| **Dicke** | In der dynamischen Berechnung verwendete Probendicke (nm; 0,01–10000, Standard 50) | — |

Der Rechenaufwand entspricht ungefähr „Anzahl der Schritte × Bloch-Wellen-Berechnung pro Richtung“. Einzelheiten zur dynamischen Berechnung finden Sie unter [Dynamische Berechnung (Bloch-Wellen-Methode)](../appendix/a3-bloch-wave/calculation.md).

---

## Darstellung der Reflexe

![Darstellung](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Steuert, wie jeder Beugungsreflex gezeichnet wird.

- **Vollkugel / Gauß** – Bei PED zeichnet **Vollkugel** eine Scheibe, deren Fläche proportional zur über die Orientierungen gemittelten Beugungsintensität ist. **Gauß** zeichnet eine zweidimensionale Gaußfunktion mit $\sigma = R$.
- **Deckkraft** (0–100 %) – Bei **Vollkugel** bedeutet 0 % vollständig transparent und 100 % vollständig deckend. Bei **Gauß** skaliert der Regler die intensitätsabhängige Deckkraft nur für die Farbskala **Gray**.
- **Reflexradius (R)** : Radius der reziproken Gitterpunkte. Bei linearer Intensitätsskala gilt für das Gauß-Integral $=$ Helligkeit $\times I_\text{dyn}$, und Vollkugel verwendet den Radius $R \times I_\text{dyn}^{1/2}$ (sodass die Fläche proportional zur dynamischen Intensität ist).
- **Helligkeit**, **Farbskala**, **Log-Skala** : nur im Modus **Gauß** angezeigt. **Helligkeit** skaliert die integrierte Intensität der gezeichneten Gauß-Funktion; **Farbskala** ist **Gray** (Reflexe in den unten festgelegten Reflexfarben), **Cold-warm**, **Spectrum** oder **Fire**; **Log-Skala** zeigt die Intensität auf einer logarithmischen Skala an.
- **Reflexfarbe** : angezeigt, solange die **Farbskala** **Gray** ist (die Anfangseinstellung): **Allgemeine Reflexe** / **Ausgelöscht (Schraube/Gleit.)** / **Ausgelöscht (Zentrierung)**.
- **Farbe je Kristall** : Zeichnet die Reflexe in der jedem Kristall zugewiesenen Farbe.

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
