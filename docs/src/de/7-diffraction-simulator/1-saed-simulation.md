# SAED-Simulation (Selected Area Electron Diffraction)

Die **SAED-Simulation (Selected Area Electron Diffraction)** berechnet Einkristall-Elektronenbeugungsmuster, die durch einen parallelen Elektronenstrahl erzeugt werden. Dies ist der Standardmodus des [Beugungssimulators](index.md).

> Diese Seite listet jede Einstellung auf, die im Bereich **Simulationseinstellungen** rechts erscheint, wenn Sie **Wellenquelle** = **Elektron** und **Optik** = **Paralleler Strahl** wählen. Fensterweite Operationen wie Zeichnen und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: Wellenquelle = Elektron, Optik = Paralleler Strahl, Intensitätsberechnung = Nur Anregungsfehler / Kinematisch & Anr.-Fehler / Dynamische Theorie.

![Beugungssimulator im SAED-Modus](../../assets/cap-de-auto/FormDiffractionSimulator-saed.png)

---

## Überblick

Simuliert das Beugungsmuster, das entsteht, wenn ein paralleler Elektronenstrahl eine dünne Probe durchläuft. Die Spotpositionen werden durch die geometrische Beziehung zwischen der Ewald-Kugel und den reziproken Gitterpunkten festgelegt, und die Helligkeit jedes Spots wird gemäß dem gewählten Intensitätsberechnungsmodus berechnet.

---

## Wellenquelle {#wave-length}

![Wellenquelle](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelWaveLength.png)

Stellen Sie die Strahlungsquelle auf **Elektron**. Geben Sie die Energie (keV) oder die Wellenlänge (Å oder nm, umschaltbar; Standard Å) ein. ReciPro berechnet die jeweils andere Größe aus der relativistischen Energie-Wellenlängen-Beziehung. Der Anfangswert ist 200 keV; das Menü **Voreinstellungen** setzt 300 / 200 / 120 kV mit einem Klick. Für Röntgen- und Neutronenquellen siehe [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md).

---

## Optik {#incident-beam-mode}

![Optik](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBeamMode.png)

Stellen Sie **Optik** (die Geometrie des einfallenden Strahls) auf **Paralleler Strahl**. Dies ist die übliche ebene-Wellen-Geometrie, die für SAED und Röntgenbeugung verwendet wird.

> **Hinweis**: Für Elektronen können Sie **Paralleler Strahl** / **Präzession (Elektron)** / **Konvergenz (Elektron)** wählen. Die Wahl von **Präzession (Elektron)** ergibt eine [PED-Simulation](2-ped-simulation.md), und die Wahl von **Konvergenz (Elektron)** ergibt eine [CBED-Simulation](3-cbed-simulation.md); in beiden Fällen wechselt die Intensitätsberechnung automatisch zu **Dynamische Theorie**.

---

## Intensitätsberechnung

![Intensity calculation](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Legt fest, wie die Spotintensitäten berechnet werden.

### Nur Anregungsfehler

Mit zunehmendem radialem Abstand des reziproken Gitterpunkts von der Ewald-Kugel nehmen Größe oder Helligkeit des Reflexes in der Regel ab. Bei **Vollkugel** entfällt der Reflex ab einem Abstand von einem **Reflexradius**, bei **Gauß** ab dem Dreifachen des **Reflexradius**. Da der Strukturfaktor unberücksichtigt bleibt, ist dies der schnellste Modus. Er eignet sich besonders zur Kontrolle der Reflexpositionen.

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

Die Bloch-Wellen-Methode (Bethe-Methode) berücksichtigt Mehrfachstreuung und die Abhängigkeit der Intensität von der Probendicke. Sie eignet sich besonders für dicke Proben oder stark angeregte Reflexe. Nur verfügbar, wenn **Elektron** gewählt ist. Zur Theorie siehe [Anhang A3. Bloch-Wellen-Methode](../appendix/a3-bloch-wave/calculation.md).

> **Hinweis**: Wenn **Dynamische Theorie** gewählt ist, erscheint unten ein Bereich **Bloch-Wellen-Einstellungen**.

---

## Bloch-Wellen-Einstellungen (dynamische Theorie)

![Bloch wave parameters](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelBethe.png)

Nur aktiv, wenn **Intensitätsberechnung** = **Dynamische Theorie**.

| Parameter | Beschreibung |
|-----------|-------------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen (8–1000, Standard 240). Bei Gleichstand an der Auswahlgrenze können mehr Strahlen einbezogen werden. Erhöhen Sie die Zahl, um die Konvergenz zu prüfen. Der Aufwand der Eigenwertberechnung wächst mit $O(N^3)$. |
| **Dicke** | Probendicke (nm), die in der dynamischen Berechnung verwendet wird (0,01–10000 nm, Standard 50 nm) |

---

## Darstellung der Spots

![Appearance](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Steuert, wie jeder Beugungsspot dargestellt wird.

- **Vollkugel / Gauß** : das geometrische Modell des reziproken Gitterpunkts (Standard **Vollkugel**). **Vollkugel** zeichnet den Querschnitt (einen Kreis) zwischen einer Kugel und der Ewald-Kugel: Der Kugelradius ist $R\,I^{1/3}$ bei **Kinematisch & Anr.-Fehler** (Kugelvolumen ∝ Intensität) und $R$ bei **Nur Anregungsfehler**; bei **Dynamische Theorie** wird eine Scheibe mit Radius $R\,I_\text{dyn}^{1/2}$ (Fläche ∝ Intensität) ohne den Schnitt mit der Ewald-Kugel gezeichnet. **Gauß** zeichnet eine zweidimensionale Gaußfunktion mit $\sigma = R$. Bei **Nur Anregungsfehler** und **Kinematisch & Anr.-Fehler** entspricht sie einem Schnitt durch eine dreidimensionale Gaußfunktion. Bei **Dynamische Theorie** ist ihr Integral bei linearer Skalierung proportional zur Beugungsintensität.
- **Deckkraft** (0–100 %) – Bei **Vollkugel** bedeutet 0 % vollständig transparent und 100 % vollständig deckend. Bei **Gauß** skaliert der Regler die intensitätsabhängige Deckkraft nur für die Farbskala **Gray**.
- **Reflexradius (R)** : virtueller Radius des reziproken Gitterpunkts (nm⁻¹; 0,01–1, Standard 0,2). Die Spotgröße wird durch die Kombination aus dem Modus **Darstellung** und der **Intensitätsberechnung** festgelegt (siehe oben).
- **Helligkeit**, **Farbskala**, **Log-Skala** : nur im Modus **Gauß** angezeigt. **Helligkeit** skaliert die integrierte Intensität der gezeichneten Gaußfunktion; **Farbskala** ist **Gray** (Spots in den unten festgelegten Reflexfarben), **Cold-warm**, **Spectrum** oder **Fire**; **Log-Skala** zeigt die Intensitäten in logarithmischer Skala an (nützlich für Muster mit großem Intensitätskontrast).
- **Reflexfarbe** : angezeigt, solange die **Farbskala** **Gray** ist (die Anfangseinstellung). **Allgemeine Reflexe**, **Ausgelöscht (Schraube/Gleit.)** und **Ausgelöscht (Zentrierung)** legen die Farben der erlaubten und der verbotenen Reflexe fest.
- **Farbe je Kristall** : wenn aktiviert, werden die Spots in der jedem Kristall zugewiesenen Farbe gezeichnet (auch bei einem einzelnen Kristall).

---

## Reflex-Beschriftungen

Die über den Spots eingeblendeten Beschriftungen werden in der [Symbolleiste](index.md#toolbar) ausgewählt.

| Label | Inhalt |
|-------|---------|
| **Index** | Miller-Indizes $(hkl)$; vier Indizes $(hkil)$, wenn im Hauptfenster **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist und der Kristall hexagonale Achsen verwendet (die Beschriftungen der Kikuchi-Linien, der Debye-Ringe und der 3-D-Ansicht folgen derselben Einstellung) <!-- 261105Cl 監査: C23 --> |
| **d** | Netzebenenabstand $d$, in Å oder nm entsprechend der Längeneinheit des Hauptfensters <!-- 261106Cl 作者の決定 C20 --> |
| **1/d** | Kehrwert des Netzebenenabstands $1/d$, in nm⁻¹ oder Å⁻¹ entsprechend der Längeneinheit des Hauptfensters <!-- 261106Cl 作者の決定 C2 --> |
| **Abstand** | Abstand auf dem Detektor vom Spot zum durchgehenden (Primärstrahl-)Reflex (mm), gemessen zwischen den gezeichneten Positionen; er gilt daher auch für einen gekippten Detektor, die Röntgen-Präzessionskamera und Rück-Laue (gemessen vom Strahlloch); nicht angezeigt, wenn der durchgehende Strahl den Detektor verfehlt <!-- 261105Cl 監査: DrawDiffractionSpotsLabel (C15)。L2 tan2θ は傾けない平板の検出器だけ --> |
| **2θ** | Streuwinkel $2\theta$ (gleiche Definition wie die konzentrischen 2θ-Skalenkreise) |
| **χ** | Azimutwinkel $\chi$, von der 12-Uhr-Richtung aus gemessen, positiv im Uhrzeigersinn (gleiche Definition wie die radialen Azimut-Skalenlinien) |
| **Anr.-Fehler** | Bei dynamischer Berechnung der Anregungsfehler $S_g$, in den anderen Modi die radiale Abweichung von der Ewald-Kugel mit Vorzeichen, jeweils in nm⁻¹ oder Å⁻¹ entsprechend der Längeneinheit des Hauptfensters |
| **Intensität** | relative Intensität (%) im Modus **Kinematisch & Anr.-Fehler**; im Modus **Dynamische Theorie** die relative Intensität (% des stärksten gebeugten Strahls, ohne 000) und die komplexe Amplitude an der Austrittsfläche. Bei **Nur Anregungsfehler** wird nichts angezeigt |

---

## Gemeinsame Operationen

Detektorinformationen, Spiegeln, Anzeige des reziproken Raums, Kikuchi-Linien, Debye-Ringe, Skalenlinien, Farbeinstellungen, Speichern und dergleichen sind allen Modi gemeinsam. Siehe die [Übersichtsseite](index.md). Die aus der dynamischen Berechnung gewonnenen Details pro Reflex können in den [Beugungsspot-Informationen](index.md#diffraction-spot-information) durchsucht werden.

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [SAED-Berechnung mit parallelem Strahl](../appendix/a3-bloch-wave/calculation.md#parallel-beam-saed)
- [Röntgenbeugungssimulation](5-x-ray-neutron-diffraction.md)
- [Simulation der Präzessions-Elektronenbeugung (PED)](2-ped-simulation.md)
- [Definition des Koordinatensystems](../appendix/a1-coordinate-system/1-orientation.md)
