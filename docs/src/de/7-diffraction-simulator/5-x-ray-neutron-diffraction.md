# Simulation der Röntgen-/Neutronenbeugung

Die **Simulation der Röntgen-/Neutronenbeugung** berechnet Einkristall-Beugungsmuster für Röntgenstrahlung und Neutronen. Sie ist einer der Hauptmodi des [Beugungssimulators](index.md).

> Diese Seite listet jede Einstellung auf, die auf der rechten Seite erscheint, wenn Sie **Wellenquelle** = **Röntgen** (oder **Neutron**) wählen. Fensterweite Vorgänge wie Zeichnen und Speichern finden Sie auf der [Übersichtsseite](index.md).

GUI-Bedingungen: Wellenquelle = Röntgen / Neutron · Optik = Paralleler Strahl / Präzession (Röntgen, ZOLZ) / Rück-Laue (Röntgen) · Intensitätsberechnung = Nur Anregungsfehler / Kinematisch & Anr.-Fehler

![Beugungssimulator im Röntgen-/Neutronenmodus](../../assets/cap-de-auto/FormDiffractionSimulator-xray.png)

---

## Übersicht

Die in der Beugung üblichen Röntgenwellenlängen (Cu Kα₁, 0,15406 nm = 1,5406 Å) sind größer als die Elektronenwellenlängen in einem typischen Transmissionselektronenmikroskop. Die Ewald-Kugel ist daher stärker gekrümmt. Im Allgemeinen erfüllen weniger reziproke Gitterpunkte gleichzeitig die Beugungsbedingung. Bei schwacher Mehrfachstreuung lassen sich die Intensitäten mit der kinematischen Theorie annähern. ReciPro unterstützt dynamische Beugungsrechnungen nur für Elektronen.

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

Wählt die Geometrie des einfallenden Strahls. Für Röntgenstrahlen sind drei Modi verfügbar.

### Paralleler Strahl {#parallel}

Die normale ebene Welle. Ein paralleler einfallender Strahl, der für SAED und Einkristall-Röntgenbeugung verwendet wird.

### Präzession (Röntgen, ZOLZ) — Präzessionskamera {#precession-x-ray--precession-camera}

Simuliert eine Röntgen-Präzessionskamera. Dies ist eine Präzessionsaufnahme, die eine einzelne Schicht des reziproken Gitters erfasst. Debye-Ringe werden als Kreise mit dem Radius $2L_2\sin\theta$ gezeichnet ($L_2$ = Kameralänge 2), wie die 2θ-Skalenkreise. <!-- 261105Cl 監査: DrawDebyeRing (C6) -->

### Rück-Laue (Röntgen) — Rückstrahl-Laue {#back-laue-back-reflection-laue}

Simuliert ein Rückstrahl-Laue-Muster mit weißer (polychromatischer) Röntgenstrahlung. In dieser Rückstrahlgeometrie wird der Detektor auf der Quellenseite platziert; die Energie-/Wellenlängenfelder und die Elementauswahl des Steuerelements **Wellenquelle** werden ausgeblendet, und stattdessen wird **Flat white** angezeigt. Die Reflexe werden auf einen ebenen Detektor **senkrecht zum Strahl** im Abstand der Kameralänge auf der Quellenseite projiziert; die Detektorkippung **Tau / Phi** der [Detektorgeometrie](index.md#detector-geometry) wird bei dieser Projektion nicht verwendet.

- Das weiße Spektrum wird bei **50 keV** abgeschnitten: Reflexe werden bis $d = \lambda(50\ \text{keV})/2$ gesammelt, und es wird keine spektrale Gewichtung angewendet.
- Harmonische $n\mathbf{g}$, die auf derselben Geraden durch den Ursprung liegen, fallen auf denselben Spot; ihre $\lvert F\rvert^2$ werden auf den Reflex niedrigster Ordnung aufsummiert, und die Spot-Intensitäten werden auf den stärksten Spot normiert.
- **Anomale Dispersion (f', f'')** ist deaktiviert (die Energie ist nicht eindeutig), und **Reflexradius** hat in diesem Modus keine Einheit.
- 2θ (Mausposition, Reflexbeschriftungen und 2θ-Skala) ist der Streuwinkel: 180° am Strahlloch in der Mitte, nach außen abnehmend. <!-- 261105Cl 監査: Back Laue の 2θ (C13) -->
- Jeder ausgewählte Kristall wird gezeichnet; bei mehr als einem Kristall (oder mit aktivierter **Farbe je Kristall**) erhalten die Reflexe jedes Kristalls dessen Farbe. <!-- 261105Cl 監査: Back Laue の複数結晶 -->

> **Hinweis**: Die Optionen unter **Optik** richten sich nach der Wellenquelle. **Präzession (Elektron)** und **Konvergenz (Elektron)** erscheinen nur, wenn **Elektron** gewählt ist, während die obigen Optionen **Präzession (Röntgen, ZOLZ)** und **Rück-Laue (Röntgen)** nur erscheinen, wenn **Röntgen** gewählt ist. Für Neutronen ist nur **Paralleler Strahl** verfügbar. Je nach Zustand zum Zeitpunkt der Aufnahme zeigt der Screenshot die röntgenspezifischen Optionen möglicherweise nicht.

---

## Intensitätsberechnung

![Intensity](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelIntensity.png)

Hier wählen Sie das Verfahren zur Berechnung der Reflexintensitäten. Die folgenden Beschreibungen gelten für Röntgenbeugung mit parallelem Strahl und für Präzessionsaufnahmen. Bei **Rück-Laue (Röntgen)** verwenden beide Einstellungen das Betragsquadrat des Strukturfaktors und summieren die Intensitäten überlagerter Beugungsordnungen.

### Nur Anregungsfehler

Bei parallelem Strahl hängen Größe oder Helligkeit des Reflexes vom radialen Abstand des reziproken Gitterpunkts von der Ewald-Kugel ab, bei Präzession vom Abstand zur Ebene der Laue-Zone nullter Ordnung. Bei **Vollkugel** entfällt der Reflex ab einem Abstand von einem **Reflexradius**, bei **Gauß** ab dem Dreifachen des **Reflexradius**. Der Strukturfaktor bleibt unberücksichtigt.

Nur in diesem Modus erscheinen die folgenden Optionen:

- **Alle verbotenen Reflexe ausschließen** / **Durch Gitterzentrierung verbotene Reflexe ausschließen** (Standard: nur Gitterzentrierung) : blendet durch die Raumgruppe verbotene Reflexe aus. Nicht ausgeblendete Reflexe werden in den getrennten Farben gezeichnet, die unter **Reflexfarbe** festgelegt sind (durch Schrauben-/Gleitspiegelsymmetrie verboten bzw. durch die Gitterzentrierung verboten).
- **Alle Reflexe mit gleichem Radius zeichnen** zeichnet jeden berücksichtigten Reflex in der Größe und Helligkeit, die er bei erfüllter Beugungsbedingung hätte. Der Grenzabstand bleibt unverändert.

### Kinematisch & Anr.-Fehler

Zusätzlich zum Anregungsfehler wird das Betragsquadrat des Strukturfaktors $\lvert F_{hkl} \rvert^2$ in die Intensität einbezogen. Diese kinematische Berechnung berücksichtigt systematische Auslöschungen. Der Lorentz- und der Polarisationsfaktor werden nicht berücksichtigt (dies ist eine Simulation des geometrischen Musters).

- **Anomale Dispersion (f', f'')** (nur für Röntgenstrahlung, standardmäßig aktiviert) addiert bei der aktuellen Röntgenenergie die Korrekturen f′ und f″ zu den atomaren Streufaktoren, auch für die Debye-Ringe. In einem nichtzentrosymmetrischen Kristall kann anomale Streuung das Friedelsche Gesetz verletzen. Die Reflexe $hkl$ und $\bar h\bar k\bar l$ (Bijvoet-Paar) können dann unterschiedliche Intensitäten haben. Der Unterschied hängt von Struktur, Reflex und Röntgenenergie ab. Bei **Rück-Laue (Röntgen)** ist die Option deaktiviert. Siehe [Strukturfaktor](../appendix/a2-beam-interaction/structure-factor.md).

> **Hinweis**: Die **dynamische Theorie** ist für Röntgenstrahlen deaktiviert (nur verfügbar, wenn Elektronenstrahlung gewählt ist).

---

## Darstellung der Spots

![Appearance](../../assets/cap-de-auto/FormDiffractionSimulator.groupBoxSpotProperty.panelSimulationOptions.flowLayoutPanelAppearance.png)

Steuert, wie jeder Beugungsspot gerendert wird.

- **Vollkugel / Gauß** : Die folgende Beschreibung des geometrischen Modells der reziproken Gitterpunkte gilt für parallele Strahlen. **Vollkugel** zeichnet den Querschnitt zwischen einer Kugel und der Ewald-Kugel; bei **Kinematisch & Anr.-Fehler** ist der Kugelradius $R \times I_\text{rel}^{1/3}$ (sodass das *Volumen* der Kugel proportional zur relativen Intensität ist), bei **Nur Anregungsfehler** ist er *R* selbst. **Gauß** verwendet den Querschnitt zwischen einer 3D-Gauß-Funktion mit σ = *R* und der Ewald-Kugel. Reflexe, deren reziproke Gitterpunkte einen radialen Abstand von mindestens $3R$ von der Ewald-Kugel haben, entfallen.
- **Deckkraft** (0–100 %) – Bei **Vollkugel** bedeutet 0 % vollständig transparent und 100 % vollständig deckend. Bei **Gauß** skaliert der Regler die intensitätsabhängige Deckkraft nur für die Farbskala **Gray**.
- **Reflexradius (R)** : Radius des Punktes im reziproken Gitter. Die gerenderte Spot-Größe wird durch die Kombination aus **Darstellung** und **Intensitätsberechnung** bestimmt.
- **Helligkeit** : nur im Modus **Gauß** aktiv. Legt die integrierte Intensität der gerenderten Gauß-Funktion fest.
- **Farbskala** (nur Gauß) : **Gray**, **Cold-warm**, **Spectrum** oder **Fire**.
- **Log-Skala** (nur Gauß) : Intensitäten auf einer logarithmischen Skala anzeigen.
- **Reflexfarbe** : Spot-Farben, die mit der Farbskala **Gray** verwendet werden (bei den anderen Farbskalen ist diese Gruppe ausgeblendet).
- **Farbe je Kristall** : zeichnet die Spots in der dem jeweiligen Kristall zugewiesenen Farbe, wenn aktiviert.

---

## Debye-Ringe (polykristallin)

Debye-Ringe einer polykristallinen Probe können angezeigt werden. Aktivieren Sie **Debye-Ringe** in der Symbolleiste (siehe [Symbolleiste](index.md#toolbar)).

- **Beugungsintensität ignorieren** : zeichnet alle Ringe in derselben Farbe und Intensität (verwendet für einen rein geometrischen Vergleich, der den Strukturfaktor ignoriert).
- **Index-Beschriftungen anzeigen** : zeigt die Indizes {*hkl*} neben jedem Ring an (vier Indizes {*hkil*}, wenn **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist, bei hexagonalen Achsen). <!-- 261105Cl 監査: DrawDebyeRing (C23) -->

Die einzelnen Einstellungen finden Sie auf der Registerkarte **Debye** im [Registerkartenmenü](index.md#drawing-overlay-tabs).

---

## Neutronenbeugung

Wählen Sie unter **Wellenquelle** die Option **Neutron**, um ein Neutronenbeugungsmuster zu berechnen.
Geben Sie die Energie (meV) oder die Wellenlänge (Å oder nm, standardmäßig Å) ein. Unter **Optik** steht nur **Paralleler Strahl** zur Verfügung. Für die Intensitätsberechnung können Sie zwischen **Nur Anregungsfehler** und **Kinematisch & Anr.-Fehler** wählen. **Dynamische Theorie** ist nicht verfügbar. In die kinematische Intensität geht anstelle des atomaren Streufaktors die Neutronenstreulänge ein.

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

Fensterweite Vorgänge wie Kameralänge, Detektorgeometrie, Speichern von Mustern und Farbeinstellungen finden Sie auf der [Übersichtsseite](index.md). Die detaillierte Detektorgeometrie wird im unten gezeigten Geometriefenster konfiguriert.

![Einstellungen der Detektorgeometrie](../../assets/cap-de-auto/FormDiffractionSimulatorGeometry.png)

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [SAED-Simulation](1-saed-simulation.md)
- [Präzessions-Elektronenbeugung (PED) — Simulation](2-ped-simulation.md)
- [Konvergente Elektronenbeugung (CBED) — Simulation](3-cbed-simulation.md)
- [Koordinatensystem — Kristallorientierung](../appendix/a1-coordinate-system/1-orientation.md)
