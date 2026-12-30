# ALCHEMI-Simulation

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** bestimmt, **welchen Platz ein Dotierungsatom besetzt**, indem die Ausbeute charakteristischer Röntgenstrahlung gemessen wird, während der Kristall entlang einer systematischen Reihe verkippt wird, und indem die Orientierungsabhängigkeit ausgewertet wird. Der ALCHEMI-Simulator von ReciPro berechnet aus einer Kristallstruktur und einem Satz von Platzhypothesen die **Rocking-Kurve (Ionisationsausbeute in Abhängigkeit von der Orientierung) in Vorwärtsrichtung**.

> **Diese Funktion liegt als Vorschau vor.** v1 führt **ausschließlich eindimensionale Vorwärtsrechnungen** durch; die Anpassung an experimentelle Daten und die 2D-Karte (2D-HARECXS) sind nicht implementiert. **Nach bestem Wissen der Autoren existiert kein anderer öffentlich verfügbarer ALCHEMI-Vorwärtssimulator.** Lesen Sie [Geltungsbereich und bekannte Grenzen](#geltungsbereich-und-bekannte-grenzen), bevor Sie die Ergebnisse quantitativ verwenden.

Öffnen über das Menü **Optionen** des [Beugungssimulators](index.md) → **ALCHEMI-Simulator...**

GUI-Bedingungen: Wellenquelle = Elektron (Kristall, Beschleunigungsspannung und Orientierung werden vom übergeordneten Beugungssimulator übernommen). Andere Quellen können nicht berechnet werden; es erscheint der Hinweis *ALCHEMI ist nur für Elektronen. Stellen Sie die Strahlungsquelle des Beugungssimulators auf Elektronen.*

![ALCHEMI-Simulator](../../assets/cap-de-auto/FormALCHEMI.png)

---

## Was berechnet wird

Für jede Einfallsrichtung berechnet ReciPro das Wellenfeld im Kristall mit der Bloch-Wellen-Methode. Für jede Kombination aus Platz und Ionisationskanal wird die Ionisationsausbeute pro einfallendem Elektron bis zur Dicke $t$ bestimmt. Die Ausbeute setzt sich aus zwei Anteilen zusammen. Die Formeln, Definitionen und Daten stehen in [A3.6. ALCHEMI-Berechnung](../appendix/a3-bloch-wave/alchemi.md).

- Der **Channelling-Anteil** entsteht durch die Ionisation, die das kohärente Bloch-Feld an den Atomen des jeweiligen Platzes bewirkt, in der **lokalen Formfaktor-Näherung** von ICSC (Oxley & Allen 2003).
- Der **Dechannelling-Anteil** ist die Ionisation, die Elektronen in der verbleibenden Probendicke bewirken, nachdem thermisch-diffuse Streuung sie dem kohärenten Feld entzogen hat. Es wird angenommen, dass sie sich in zufälligen Richtungen bewegen.

### Dechannelling-Anteil

Das Abwählen von **Dechannelling-Anteil einbeziehen** im Feld **Berechnung** lässt diesen Term entfallen. Je nach Probendicke kann er mehrere zehn Prozent der Gesamtausbeute ausmachen; ohne ihn kann der Kontrast zwischen den Atomlagen nach der Normierung daher zu groß erscheinen.

### Ausgabegröße {#output-quantity}

Die Ausgabegröße hängt von der Art des unter **Ionisationskanäle** gewählten Kanals ab.

- **Schale** : die **Anzahl der pro einfallendem Elektron erzeugten Innerschalen-Löcher**.
- **Röntgen-Linienserie** (Kα, Kβ, Lα, Lβ, Mα; standardmäßig nicht angehakt) : die **Anzahl der pro einfallendem Elektron erzeugten Röntgenphotonen** (in alle Richtungen). Fluoreszenzausbeuten, Coster-Kronig- und Strahlungskaskaden und Linienverzweigung aus xraylib 4.2.1 sind berücksichtigt. Die Auger-Kaskade ist nicht enthalten.

⚠ **Beides sind keine Zählraten.** Drei Stufen liegen zwischen ihnen und einer gemessenen EDX-Intensität. Für eine Schale wird keine dieser Stufen berechnet; für eine Linienserie fehlen die Stufen 2 und 3 sowie die Auger-Kaskade von Stufe 1. Berücksichtigen Sie diese getrennt, wenn Sie mit gemessenen Intensitäten, k-Faktoren oder Zusammensetzungen vergleichen.

1. **Loch → Photon** : Fluoreszenzausbeute und Linienverzweigung der Schale
2. **Photon → Photon, das die Probe verlässt** : Röntgen-Selbstabsorption. Sie hängt von der **Tiefe, in der das Photon entstanden ist**, und vom Abnahmewinkel ab; die Multiplikation der fertigen Kurve mit einem einzigen Absorptionsfaktor korrigiert sie daher nicht
3. **Photon → Zählrate** : Detektoreffizienz, Raumwinkel und die Verarbeitung des Spektrums

Bei der ICP-Normierung wird jede Kurve durch ihren Mittelwert über den Scan geteilt. **Orientierungsunabhängige multiplikative Faktoren** kürzen sich dann heraus, auch bei Linien mit sehr unterschiedlichen Energien. Additiver Untergrund und überlagerte Peaks können dagegen erhalten bleiben. **Die Selbstabsorption fällt im Allgemeinen nicht heraus**: Durch Channeling ändert sich die Tiefenverteilung, in der die Löcher entstehen, sodass der absorbierte Anteil selbst über den Scan variiert. Die Wahl von Linien ähnlicher Energie kann den Unterschied in diesem Effekt verringern.

---

## Linker Bereich: Einstellungen

### Rocking-Scan

| Eintrag | Beschreibung | Standard |
|---------|--------------|----------|
| **Reihe g = ( h k l )** | Die abzutastende systematische Reihe, angegeben als Reflexindizes $(h\,k\,l)$ ihres reziproken Gittervektors $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (keine Richtung $[u\,v\,w]$). Der Kristall wird um die Achse senkrecht zum Strahl und zu $\mathbf{g}$ gekippt, sodass der Scan diese Reihe durch ihre Bragg-Bedingungen führt | (1 0 0) |
| **Bereich  ±** | Halbe Breite des Kippscans (mrad). Prüfen Sie bei einer vollen Scanbreite von mehr als 10 mrad die Konvergenz mit expanded-basis in der [Basisdiagnose](#basisdiagnose). Über einer vollen Breite von 30 mrad liegt der Scan außerhalb der von v1 garantierten Genauigkeit | 8 mrad |
| **Punkte** | Anzahl der Scanpunkte (3–1001) | 101 |

Die Zeile darunter zeigt den Bragg-Winkel $\theta_B$ der gewählten Reihe, die halbe Scanbreite in Einheiten von $\theta_B$ und die Kippschrittweite.

⚠ **Der Vorgabewert ±8 mrad ist ein bequemer Startwert, kein Optimum.** Wählen Sie die Spanne in Einheiten von $\theta_B$ so, dass die Merkmale, die Sie vergleichen wollen, innerhalb des Scans liegen. Die Aussage von Jones (2002), dass die Beleuchtung bis **etwa zum Bragg-Winkel** geöffnet werden darf, betrifft den **Konvergenzhalbwinkel des einfallenden Strahlenkegels**. Sie ist **keine** Empfehlung für die halbe Breite des Kippscans.

### Dicke

Geben Sie Anfang, Ende und Schritt (nm) an. **Alle Dicken werden in einem Lauf gemeinsam berechnet.** Das Feld **Dicke** unter der Kurve wählt die angezeigte Dicke.

Der Platzkontrast ändert sich zwischen dünnen und dicken Proben stark und kann sogar das Vorzeichen wechseln. Prüfen Sie daher mehrere Dicken, bevor Sie Schlüsse ziehen.

### Berechnung

| Eintrag | Beschreibung | Standard |
|---------|--------------|----------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen je Orientierung (1–1600). Bei Gleichstand an der Auswahlgrenze werden alle betroffenen Strahlen einbezogen. Die Berechnung verwendet die Vereinigungsmenge der für alle Orientierungen des Scans ausgewählten Reflexe | 120 |
| **Löser** | Rechenkern für das Eigenwertproblem: **Nativ** (Eigen C++) oder **Verwaltet** (.NET). Wo der native Löser nicht verfügbar ist, wird die Auswahl auf Verwaltet festgelegt | Nativ |
| **Dechannelling-Anteil einbeziehen** | Ob der [Dechannelling-Anteil](#dechannelling-anteil) addiert wird | ein |
| **Winkelverbreiterung** | Faltet die Kurve entlang der Kippachse mit der Winkelverbreiterung des einfallenden Strahls: **Keine** oder **Gaussian** mit einer Halbwertsbreite in mrad. Wird **vor** der Anzeigenormierung angewendet | Keine |

Die Ionisationsformfaktoren sind für $s \le 16\ \text{Å}^{-1}$ tabelliert. Die für die ausgewählten Reflexe geschätzte obere Schranke von $s$ steht in der ersten Zeile der [Basisdiagnose](#basisdiagnose).

### Ionisationskanäle

Die Liste zeigt die Schalen und charakteristischen Röntgenserien der Elemente des aktuellen Kristalls in der Form `Element (Z) Schale   Kantenenergie   U = Überspannung`, mit einer Kennzeichnung in Klammern, wo Vorsicht geboten ist.

- Kanäle, die **nicht angeregt werden können** (die Primärenergie liegt unter der Absorptionskante) oder die **außerhalb des tabellierten Bereichs der Einfallsenergie** liegen, lassen sich nicht anwählen
- Kanäle mit einer Überspannung $U = E_0/E_\text{Kante}$ unter 1,2 tragen einen Warnhinweis, weil der Querschnitt dort weniger zuverlässig ist

### Platzhypothesen

Die Liste der Atomplätze, deren Ausbeute getrennt berechnet wird, dargestellt als `Bezeichnung Element (x, y, z) ×Multiplizität Occ Besetzung`.

⚠ **Im Tracer-Bild darf ein Kanal mit jedem beliebigen Platz kombiniert werden.** Um anzunehmen, dass ein Dotierungsatom einen Wirtsplatz besetzt, kombinieren Sie den Ionisationskanal des Dotierungsatoms mit der Geometrie dieses Platzes (Position, ADP, Besetzung). Die Elemente von Kanal und Platz müssen nicht übereinstimmen. Es werden **alle Kombinationen** der angehakten Kanäle und Plätze berechnet.

### Simulieren / Stopp

**Simulieren** startet den Scan, und **Stopp** bricht ihn ab. Der Fortschritt wird in der Statusleiste angezeigt. Ist die Reihe **g** parallel zum Strahl, ist die Kippachse nicht definiert, und der Scan kann nicht berechnet werden.

---

## Rechter Bereich: Registerkarte Kurve

Pro Paar aus Platz × Kanal wird eine Kurve gezeichnet. Die Legende lautet `Platzbezeichnung / Kanal`. Werden danach der Kristall oder die Beschleunigungsspannung geändert, werden die Kurven und die Diagnose gelöscht.

| Eintrag | Beschreibung |
|---------|--------------|
| **Dicke** | Wählt die angezeigte Dicke unter den berechneten aus. Die Drehknöpfe schalten durch diese Dicken, ein eingetippter Wert springt auf die nächstgelegene. Deaktiviert, wenn nur eine Dicke berechnet wurde |
| **Normierung** | **Scan-Mittel (ICP)** = durch das Mittel über den gesamten Scan teilen (die in ALCHEMI übliche Größe) / **Maximum = 1** / **Roh (pro Elektron)** |
| **X-Achse** | Schaltet zwischen **mrad** und **θ_B** (in Einheiten des Bragg-Winkels der abgetasteten Reihe) um |
| **Bragg-Bedingungen** | Zeichnet senkrechte Linien bei $\theta = n\,\theta_B$ |
| **CSV exportieren** | Schreibt die rohen Kurven für jede Orientierung, Dicke, jeden Platz und Kanal in eine CSV-Datei ([unten](#csv-export)) |

⚠ **Die Normierung ist nur eine Anzeigetransformation.** Die CSV-Datei speichert die Werte pro einfallendem Elektron ([Ausgabegröße](#output-quantity)). Um den ICP zu erhalten, teilen Sie jede Kurve durch ihren Mittelwert über den gesamten Scan. **Maximum = 1 dient nur der Anzeige.**

### Kontrast und Korrelation

Die letzten Zeilen des Diagnosefelds unter der Kurve nennen je Serie den **Kontrast** $(\max-\min)/\text{Mittel}$ und den **Korrelationskoeffizienten** $r$ gegenüber der ersten Serie. Sie zeigen, ob sich die Plätze anhand der Rocking-Kurven unterscheiden lassen: Zwei Serien mit $r$ nahe $+1$ hängen ähnlich von der Orientierung ab, sodass sich ihre Beiträge anhand dieser Daten allein nur schwer unterscheiden lassen.

### Basisdiagnose

Die ersten Zeilen des Diagnosefelds melden den Zustand der Basis.

```text
basis 347 (184 + 163)   s ≤ 6,20 Å⁻¹   expanded-basis 6,7e-003
⚠ Fit-Tauglichkeit NICHT bewertet (v1 zertifiziert keine quantitativen Besetzungsfits)
⚠ Experimental: nur gegen einen Multislice-Code geprüft (beta-AlCo [001], 250 keV)
```

- **basis N (nur Zentrum + durch Vereinigung ergänzt)** : Zahl der in der Berechnung verwendeten Reflexe (die im Scanzentrum ausgewählten plus die durch die anderen Orientierungen ergänzten)
- **s ≤ … Å⁻¹** : obere Schranke für das Argument $s$ des Formfaktors, geschätzt aus den ausgewählten Reflexen
- **expanded-basis** : Differenz, wenn die Ausbeuten am mittleren Scanpunkt und an beiden Enden mit dem 1,25-Fachen der gewünschten Strahlzahl neu berechnet werden (größte absolute Differenz geteilt durch den größten Betrag der neu berechneten Ausbeuten). Sie dient als **Schätzwert für den Konvergenzfehler**; kleiner ist besser. Sie verwendet unnormierte Ausbeuten, sodass die Änderungen im ICP größer oder kleiner ausfallen können
- **Fit-Tauglichkeit** : meldet stets **NICHT bewertet**. **v1 bestätigt keine Eignung zur quantitativen Verfeinerung von Besetzungsgraden.** Der Wert von expanded-basis kann relative Änderungen schwacher Signale übersehen, und er kann keine Differenz zeigen, weil die ausgewählte Basis gar nicht größer wurde; er eignet sich daher nicht als Nachweis der Fit-Tauglichkeit
- **Experimental** : jeder Lauf trägt diese Kennzeichnung, da nur β-AlCo quantitativ geprüft ist

In den folgenden Situationen werden Warnzeilen mit vorangestelltem ⚠ ergänzt.

- **Beschleunigungsspannung ab 30 kV und unter 80 kV** : Die Formfaktortabelle kann $s$ nicht bis $16\ \text{Å}^{-1}$ garantieren. Solange das benötigte $s$ im abgesicherten Bereich bleibt, hat dies keine Auswirkung, und **die Berechnung läuft weiter**
- **Abschneiden des Formfaktors** : Wo $F(s)$ jenseits des zertifizierten Bereichs auf null gesetzt wurde, **wird die resultierende Fehlerschranke $|F| \le \varepsilon$ numerisch angezeigt**

---

## CSV-Export {#csv-export}

**CSV exportieren** schreibt einen Kopf im Format `# key: value` (unten gekürzt), gefolgt von einer Tabelle mit einer Zeile je Kombination aus Orientierung, Dicke, Platz und Kanal. Der Kopf enthält alle Bedingungen, die zur Reproduktion der Berechnung nötig sind.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (Channelling-Anteil) / `dechannelled` (Dechannelling-Anteil) / `total` sind Werte pro einfallendem Elektron vor der Anzeigenormierung. Die Spalten `*_conv` erscheinen nur bei aktivierter Winkelverbreiterung und enthalten die gefalteten Werte. Das Dezimaltrennzeichen ist immer ein Punkt.

---

## Geltungsbereich und bekannte Grenzen

### Keine pauschale ±%-Genauigkeit — drei zu trennende Dinge

ReciPro nennt **keine** allgemeine Genauigkeit wie „Platzbesetzungen auf ±N %“. Veröffentlichte Besetzungsfehler gehören zu einem System, gemessen mit einem Verfahren; sie sind kein Maß für die Genauigkeit von ALCHEMI im Allgemeinen oder dieses Simulators. Halten Sie bei der Bewertung eines Ergebnisses drei Dinge auseinander.

- **Präzision** : wie reproduzierbar die Zahl ist, wenn Messung und Auswertung wiederholt werden. Ein kleines Anpassungsresiduum oder ein Korrelationskoeffizient nahe 1 belegt für sich genommen nicht, dass das Modell richtig ist.
- **Modellverzerrung** : der systematische Fehler durch die Annahmen und Näherungen des Modells (siehe unten). Er wird nicht kleiner, wenn Sie mehr Zählereignisse sammeln oder mehr Scanpunkte verwenden. Mehr Reflexe verringern nur den *numerischen* Abbruchfehler, den die [Basisdiagnose](#basisdiagnose) ausweist.
- **Unabhängige Prüfungen** : Der Vergleich mit einer unabhängig formulierten Berechnung prüft Formulierung und Programmierung; der Vergleich mit dem Experiment prüft die Physik. Hier wurde nur der erstere durchgeführt, für einen Kristall.

### Quantitativ verifizierter Bereich

Nur **β-AlCo [001] bei 250 keV mit den Kanälen Al-K / Co-K / Co-L**. Die Tabelle zeigt den ersten Vergleich (Formfaktordaten v3) mit einer Multislice-Rechnung mit eingefrorenen Phononen (py_multislice). Jeder Wert ist das RMS-Residuum des ICP geteilt durch die Differenz zwischen Maximum und Minimum des mit py_multislice berechneten ICP (%).

| Kanal | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (Al-Platz, leichte Säule) | 3,24 | 1,60 | 0,40 | 0,37 | 0,55 |
| Co-K (Co-Platz, schwere Säule) | 3,30 | 1,09 | 6,18 | 9,08 | 8,43 |
| Co-L (Co-Platz, schwere Säule) | 4,07 | 2,14 | 16,52 | 11,16 | 4,70 |

Für andere Systeme, Elemente, Schalen und Spannungen fehlen vergleichbare quantitative Prüfungen. **Ein Vergleich mit experimentellen Daten wurde nicht durchgeführt.**

### Bekannter systematischer Fehler — der Dechannelling-Term hat keine Platzkorrelation

In v1 fehlt dem Dechannelling-Anteil eine Korrelation mit den Atomlagen. In Wirklichkeit ist zu erwarten, dass ein Teil der thermisch gestreuten Elektronen **bevorzugt wieder in schwere Atomsäulen** eingekoppelt wird. Dies ist eine mögliche Ursache für die größeren Residuen von Co-K und Co-L ab 10 nm im Vergleich. Bei Co-K lag der aus einer Anpassung mit konstantem Untergrund abgeleitete Untergrundanteil bei 10, 20 und 30 nm um **etwa 10–19 Prozentpunkte** über dem berechneten Dechannelling-Anteil. Diese Zahl dient nur der Diagnose; der Simulator wendet sie nicht als Korrektur an.

### Nicht im Vorwärtsmodell enthalten

Nichts vom Folgenden ist enthalten. Die Faltung mit der **Winkelverbreiterung** im Feld **Berechnung** (Winkelverbreiterung des einfallenden Strahls durch Konvergenzhalbwinkel oder Drift) gleicht dies nicht aus.

- **Dickenverteilung** und **Verbiegung** der Probe
- Röntgen-**Selbstabsorption**
- **Detektoreffizienz und Raumwinkel**
- **Untergrund** (Bremsstrahlung, überlappende Linien)

### Niederenergetische Linien — wo die lokale Näherung am schwächsten ist {#local-approximation}

Die Ionisationsmatrix von v1 ist eine Funktion des einzelnen Vektors $G = \mathbf{g}_h - \mathbf{g}_g$ (lokale Formfaktor-Näherung). Eine endliche Wechselwirkungsreichweite **bleibt** erhalten, nicht aber die getrennte Abhängigkeit von den beiden Impulsüberträgen. Im Allgemeinen nimmt die Delokalisierung der Innerschalenionisation mit abnehmendem Energieverlust zu, und der Fehler dieser Näherung wächst tendenziell.

ICSC gibt an, dass die Näherung für fest gebundene innere Schalen sinnvoll ist, deren charakteristische Emission **oberhalb von etwa 3–4 keV** liegt (Oxley & Allen 2003, S. 941). Dies ist ein empirischer, modellabhängiger Anhaltspunkt; die Genauigkeit hängt auch von der räumlichen Ausdehnung der Schale, der Orientierung, der Dicke und den einbezogenen reziproken Vektoren ab. Linien darunter werden ganz normal gerechnet (Al-K mit 1,49 keV und Co-L mit 0,79 keV gehören beide zum obigen Vergleich), erfordern aber besondere Vorsicht.

Wo Sie die Wahl haben, kann der Vergleich von Linien **ähnlicher Energie** den Unterschied in der Delokalisierungsverzerrung verringern. Jones (2002) empfiehlt dies und außerdem eine systematische Reihe, also die von v1 berechnete Geometrie, statt einer Zonenachse, die eine größere Delokalisierungskorrektur benötigt.

⚠ Linien niedriger Energie leiden zudem stark unter der **Röntgen-Selbstabsorption**. Das ist eine **eigenständige** Fehlerquelle, die nicht modelliert ist (siehe [Ausgabegröße](#output-quantity)).

### Modellannahmen

- **Nur Tracer-Näherung** : Die lineare Überlagerung von Platzantworten gilt nur im verdünnten Grenzfall, in dem das Dotierungsatom das elastische Wellenfeld nicht stört. VCA bei endlicher Konzentration wird nicht unterstützt
- **Lokale Formfaktor-Näherung** : Die Zwei-Impuls-MDFF wird nicht verwendet. Die Näherung ist bei K-Schalen leichter Elemente und niederenergetischen Kanten am schwächsten — siehe [oben](#local-approximation)
- **Beschleunigungsspannung** : Der gesamte Bereich der Formfaktortabelle bis $s = 16\ \text{Å}^{-1}$ ist für **80–400 kV** garantiert. Von 30 kV bis unter 80 kV ist die Berechnung ebenfalls möglich

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [CBED-Simulation](3-cbed-simulation.md)
- [Dynamische Berechnung (gemeinsamer Kern)](../appendix/a3-bloch-wave/calculation.md)
- [STEM-Simulation](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, das dieselbe Ionisationsdatenbasis verwendet
- [Strahl-Wechselwirkung](../3-beam-interaction.md) — Daten zu Querschnitten und Absorptionskanten
