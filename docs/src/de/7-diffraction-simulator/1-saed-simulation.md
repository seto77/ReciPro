# SAED-Simulation (Selected Area Electron Diffraction)

Die **SAED-Simulation (Selected Area Electron Diffraction)** berechnet Einkristall-Elektronenbeugungsmuster, die durch einen parallelen Elektronenstrahl erzeugt werden. Dies ist der Standardmodus des [Beugungssimulators](index.md).

> Die allen Modi gemeinsamen Operationen wie Menüs, Detektorinformationen, Anzeige des reziproken Raums, Kikuchi-Linien und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: Wellenquelle = Elektron, Optik = Paralleler Strahl, Intensitätsberechnung = Nur Anregungsfehler / Kinematisch & Anr.-Fehler / Dynamische Theorie.

![Beugungssimulator im SAED-Modus](../../assets/cap-de-auto/FormDiffractionSimulator-saed.png)

---

## Überblick

Die Spotpositionen ergeben sich aus der geometrischen Beziehung zwischen der Ewald-Kugel und den reziproken Gitterpunkten, und die Helligkeit wird gemäß dem gewählten Intensitätsberechnungsmodus berechnet.

---

## Wellenquelle {#wave-length}

![Wellenquelle](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Stellen Sie die Strahlungsquelle auf **Elektron**. Geben Sie die Energie (keV) oder die Wellenlänge (Å oder nm, umschaltbar; Standard Å) ein. ReciPro berechnet die jeweils andere Größe aus der relativistischen Energie-Wellenlängen-Beziehung. Der Anfangswert ist 200 keV.

---

## Optik {#incident-beam-mode}

![Optik](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Stellen Sie **Optik** (die Geometrie des einfallenden Strahls) auf **Paralleler Strahl**. Die übrigen Auswahlmöglichkeiten finden Sie in der [Modus-Schnellübersicht](index.md#modus-schnellübersicht).

---

## Intensitätsberechnung

![Intensity calculation](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Legt fest, wie die Spotintensitäten berechnet werden.

### Nur Anregungsfehler

Größe oder Helligkeit des Reflexes hängt vom radialen Abstand des reziproken Gitterpunkts von der Ewald-Kugel ab. Bei **Vollkugel** entfällt der Reflex ab einem Abstand von einem **Reflexradius**, bei **Gauß** ab dem Dreifachen des **Reflexradius**. Der Strukturfaktor bleibt unberücksichtigt. Dies ist der schnellste Modus. Er eignet sich besonders zur Kontrolle der Reflexpositionen.

Nur in diesem Modus erscheinen die folgenden Optionen:

| Option | Beschreibung |
|--------|-------------|
| **Alle verbotenen Reflexe ausschließen** | Blendet jeden durch die Raumgruppe verbotenen Reflex aus (Gitterzentrierung, Schraubenachsen und Gleitspiegelebenen). Das Anhaken aktiviert und sperrt zugleich die nächste Option. |
| **Durch Gitterzentrierung verbotene Reflexe ausschließen** | Blendet nur Reflexe aus, die durch die Gitterzentrierung verboten sind (standardmäßig an). |
| **Alle Reflexe mit gleichem Radius zeichnen** | Zeichnet jeden berücksichtigten Reflex in der Größe und Helligkeit, die er auf der Ewald-Kugel hätte. Der Grenzabstand bleibt unverändert. |

Verbotene Reflexe, die sichtbar bleiben, werden in den Farben **Ausgelöscht** gezeichnet (siehe [Darstellung der Spots](#darstellung-der-spots)).

### Kinematisch

Zusätzlich zum Anregungsfehler wird das Betragsquadrat des Strukturfaktors $\lvert F_{hkl} \rvert^2$ in die Intensität einbezogen. Auslöschungsregeln werden korrekt wiedergegeben, wodurch sich dieser Modus für dünne Proben oder schwache Beugung eignet.

### Dynamisch (Bloch-Wellen-Methode, nur Elektron)

Die Bloch-Wellen-Methode (Bethe-Methode) berücksichtigt Mehrfachstreuung. Sie eignet sich besonders für dicke Proben oder stark angeregte Reflexe. Zur Theorie siehe [Anhang A3. Bloch-Wellen-Methode](../appendix/a3-bloch-wave/calculation.md).

---

## Bloch-Wellen-Einstellungen (dynamische Theorie)

![Bloch wave parameters](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Wird nur angezeigt, wenn **Intensitätsberechnung** = **Dynamische Theorie**.

| Parameter | Beschreibung |
|-----------|-------------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen (8–1000, Standard 240). Bei Gleichstand an der Auswahlgrenze können mehr Strahlen einbezogen werden. Erhöhen Sie die Zahl, um die Konvergenz zu prüfen. Der Aufwand der Eigenwertberechnung wächst mit $O(N^3)$. |
| **Dicke** | Probendicke (nm), die in der dynamischen Berechnung verwendet wird (0,01–10000 nm, Standard 50 nm) |

---

## Darstellung der Spots

![Appearance](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

- **Vollkugel / Gauß** : das geometrische Modell des reziproken Gitterpunkts (Standard **Vollkugel**).
    - **Vollkugel** : zeichnet den Querschnitt (einen Kreis) zwischen einer Kugel und der Ewald-Kugel. Der Kugelradius ist $R\,I^{1/3}$ bei **Kinematisch & Anr.-Fehler** (Kugelvolumen ∝ Intensität) und $R$ bei **Nur Anregungsfehler**. Bei **Dynamische Theorie** wird eine Scheibe mit Radius $R\,I_\text{dyn}^{1/2}$ (Fläche ∝ Intensität) ohne den Schnitt mit der Ewald-Kugel gezeichnet.
    - **Gauß** : zeichnet eine zweidimensionale Gaußfunktion mit $\sigma = R$. Bei **Nur Anregungsfehler** und **Kinematisch & Anr.-Fehler** ist sie ein Schnitt durch eine dreidimensionale Gaußfunktion. Bei **Dynamische Theorie** ist ihr Integral bei linearer Skalierung proportional zur Beugungsintensität.
- **Deckkraft** : Deckkraft der Reflexe (0–100 %; 100 % ist vollständig deckend). Bei **Gauß** skaliert der Regler die intensitätsabhängige Deckkraft nur für die Farbskala **Gray**.
- **Reflexradius (R)** : virtueller Radius des reziproken Gitterpunkts (nm⁻¹; 0,01–1, Standard 0,2).
- **Helligkeit**, **Farbskala**, **Log-Skala** : nur im Modus **Gauß** angezeigt. **Helligkeit** skaliert die integrierte Intensität der gezeichneten Gaußfunktion; **Farbskala** ist **Gray** (Spots in den unten festgelegten Reflexfarben), **Cold-warm**, **Spectrum** oder **Fire**; **Log-Skala** zeigt die Intensitäten in logarithmischer Skala an (nützlich für Muster mit großem Intensitätskontrast).
- **Reflexfarbe** : angezeigt, solange die **Farbskala** **Gray** ist (die Anfangseinstellung). **Allgemeine Reflexe**, **Ausgelöscht (Schraube/Gleit.)** und **Ausgelöscht (Zentrierung)** legen die Farben der erlaubten und der verbotenen Reflexe fest.
- **Farbe je Kristall** : wenn aktiviert, werden die Spots in der jedem Kristall zugewiesenen Farbe gezeichnet (auch bei einem einzelnen Kristall).

---

## Reflex-Beschriftungen

Die über den Spots eingeblendeten Beschriftungen werden in der [Symbolleiste](index.md#toolbar) ausgewählt. Die Einheiten von $d$, $1/d$ und des Anregungsfehlers folgen der Längeneinheit des Hauptfensters (Å oder nm).

| Label | Inhalt |
|-------|---------|
| **Indizes** | Miller-Indizes $(hkl)$; vier Indizes $(hkil)$, wenn im Hauptfenster **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist und der Kristall hexagonale Achsen verwendet (die Beschriftungen der Kikuchi-Linien, der Debye-Ringe und der 3-D-Ansicht folgen derselben Einstellung) |
| **d** | Netzebenenabstand $d$ |
| **1/d** | Kehrwert des Netzebenenabstands $1/d$ |
| **Abstand** | Abstand auf dem Detektor vom Spot zum durchgehenden (Primärstrahl-)Reflex (mm). Er gilt auch für einen gekippten Detektor und die Röntgen-Präzessionskamera. Bei Rück-Laue wird er vom Strahlloch aus gemessen. Nicht angezeigt, wenn der durchgehende Strahl den Detektor verfehlt |
| **2θ** | Streuwinkel $2\theta$ |
| **χ** | Azimutwinkel $\chi$, von der 12-Uhr-Richtung aus gemessen, positiv im Uhrzeigersinn |
| **Anr.-Fehler** | Bei dynamischer Berechnung der Anregungsfehler $S_g$, in den anderen Modi die radiale Abweichung von der Ewald-Kugel mit Vorzeichen |
| **Intensität** | relative Intensität (%) im Modus **Kinematisch & Anr.-Fehler**; im Modus **Dynamische Theorie** die relative Intensität (% des stärksten gebeugten Strahls, ohne 000) und die komplexe Amplitude an der Austrittsfläche. Bei **Nur Anregungsfehler** wird nichts angezeigt |

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [Beugungsreflex-Informationen](index.md#diffraction-spot-information) — Liste der Werte der einzelnen Reflexe aus der dynamischen Berechnung
- [SAED-Berechnung mit parallelem Strahl](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md)
- [Simulation der Präzessions-Elektronenbeugung (PED)](2-ped-simulation.md)
- [Definition des Koordinatensystems](../appendix/a1-coordinate-system/1-orientation.md)
