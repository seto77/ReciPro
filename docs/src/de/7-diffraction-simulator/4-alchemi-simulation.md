# ALCHEMI-Simulation

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** bestimmt, **welchen Platz ein Dotierungsatom besetzt**, indem die Ausbeute charakteristischer Röntgenstrahlung gemessen wird, während der Kristall entlang einer systematischen Reihe verkippt wird, und indem die Orientierungsabhängigkeit ausgewertet wird. Der ALCHEMI-Simulator von ReciPro berechnet aus einer Kristallstruktur und einem Satz von Platzhypothesen die **Rocking-Kurve (Ionisationsausbeute in Abhängigkeit von der Orientierung) in Vorwärtsrichtung**.

> **Diese Funktion liegt als Vorschau vor.** v1 führt **ausschließlich eindimensionale Vorwärtsrechnungen** durch; die Anpassung an experimentelle Daten und die 2D-Karte (2D-HARECXS) sind nicht implementiert (diese Registerkarten sind ausgeblendet). **Nach bestem Wissen der Autoren existiert kein anderer öffentlich verfügbarer ALCHEMI-Vorwärtssimulator.** Lesen Sie [Geltungsbereich und bekannte Grenzen](#geltungsbereich-und-bekannte-grenzen), bevor Sie die Ergebnisse quantitativ verwenden.

Öffnen über das Menü **Optionen** des [Beugungssimulators](index.md) → **ALCHEMI-Simulator...**

GUI-Bedingungen: Wellenquelle = Elektron (Kristall, Beschleunigungsspannung und Orientierung werden vom übergeordneten Beugungssimulator übernommen). Bei einer anderen Quelle öffnet sich das Fenster zwar, aber die Anzeige θ_B und **Simulieren** zeigen nur den Hinweis *ALCHEMI ist nur für Elektronen. Stellen Sie die Strahlungsquelle des Beugungssimulators auf Elektronen.* <!-- 261105Cl 監査: FormALCHEMI.cs NotElectronNotice (6ae7a85) -->

![ALCHEMI-Simulator](../../assets/cap-de-auto/FormALCHEMI.png)

Das Fenster hat **links die Einstellungen** (Scan, Dicke, Berechnung, Ionisationskanäle, Platzhypothesen) und **rechts das Ergebnis** (Registerkarte Kurve).

---

## Was berechnet wird

Für jede Einfallsrichtung berechnet ReciPro das Wellenfeld im Kristall mit der Bloch-Wellen-Methode. Für jede Kombination aus Platz und Ionisationskanal wird die Ionisationsausbeute pro einfallendem Elektron bis zur Dicke $t$ analytisch integriert. Die Ausbeute setzt sich aus zwei Anteilen zusammen.

- Der **Channelling-Anteil** entsteht durch die Ionisation, die das kohärente Bloch-Feld an den Atomen des jeweiligen Platzes bewirkt. Die Rechnung verwendet totale Ionisationsquerschnitte aus dem **Bote–Salvat**-Modell, normierte Ionisationsformfaktoren aus den von **Temari** erzeugten DHFS-Tabellen (wie bei [STEM-EDX](../9-hrtem-stem-simulator/2-stem-simulation.md)) und Debye-Waller-Faktoren, die auch anisotrope Atomauslenkungen berücksichtigen. Dies entspricht der **lokalen Formfaktor-Näherung** von ICSC (Oxley & Allen 2003).
- Zum **Dechannelling-Anteil** tragen Elektronen bei, die dem kohärenten Feld durch thermisch-diffuse Absorption entzogen wurden. Sie bewegen sich in zufälligen Richtungen weiter und ionisieren Atome auf ihrem Weg durch die verbleibende Probendicke.

Die Formeln und die Definitionen der Symbole stehen in [A3.6. ALCHEMI-Berechnung](../appendix/a3-bloch-wave/alchemi.md).

### Dechannelling-Anteil

Das Abwählen von **Dechannelling-Anteil einbeziehen** im Feld **Berechnung** lässt diesen Term entfallen. Je nach Probendicke kann er mehrere zehn Prozent der Gesamtausbeute ausmachen. Ohne diesen Anteil kann der Kontrast zwischen den Atomlagen nach der Normierung zu groß erscheinen.

### Ausgabegröße {#output-quantity}

Für einen Schalenkanal ist die primäre Größe die **Anzahl der pro einfallendem Elektron erzeugten Innerschalen-Löcher**; die Umrechnung in Röntgenphotonen (Fluoreszenzausbeute und Linienverzweigung) wird nicht angewandt. Für eine Röntgen-Linienserie (Kα, Kβ, Lα, Lβ, Mα), die unter **Ionisationskanäle** nach den Schalen aufgeführt und standardmäßig nicht angehakt ist, ist es die **Anzahl der pro einfallendem Elektron erzeugten Röntgenphotonen** (in alle Richtungen): Fluoreszenzausbeuten, Coster-Kronig- und Strahlungskaskaden und Linienverzweigung aus xraylib 4.2.1 sind berücksichtigt, die Auger-Kaskade ist nicht enthalten. **Die Röntgen-Selbstabsorption in der Probe sowie Detektoreffizienz und Raumwinkel sind in KEINEM der beiden Fälle berücksichtigt.**

⚠ **Löcher und erzeugte Photonen sind keine Zählraten.** Zwischen den Löchern und einer gemessenen EDX-Intensität liegen drei weitere Stufen — atomar, probenseitig und gerätebedingt. ReciPro führt für einen Schalenkanal keine davon aus und für eine Linienserie nur Stufe 1 (ohne die Auger-Kaskade).

1. **Loch → Photon** : Fluoreszenzausbeute und Linienverzweigung der Schale
2. **Photon → Photon, das die Probe verlässt** : Röntgen-Selbstabsorption; sie hängt von der **Tiefe, in der das Photon entstanden ist**, und vom Abnahmewinkel ab
3. **Photon → Zählrate** : Detektoreffizienz, Raumwinkel und die Verarbeitung des Spektrums

Insbesondere Stufe 2 lässt sich nicht nachträglich zurückgewinnen, indem man die fertige Kurve mit einem einzigen Absorptionsfaktor multipliziert — die Ausbeute müsste zuvor tiefenaufgelöst vorliegen. Ein Vergleich dieser Kurven mit gemessenen Intensitäten, k-Faktoren oder Zusammensetzungen erfordert daher, die Stufen, die ReciPro nicht ausführt, außerhalb von ReciPro auszuführen: für einen Schalenkanal alle drei, für eine Linienserie die Stufen 2 und 3 sowie die Auger-Kaskade von Stufe 1.

Bei der ICP-Normierung wird jede Kurve durch ihren Mittelwert über den Scan geteilt. Beiträge der Stufen 1 und 3 sowie der Absorption kürzen sich heraus, soweit sie als **orientierungsunabhängige multiplikative Faktoren** eingehen. Das gilt auch für zwei Linien mit sehr unterschiedlichen Energien. Additiver Untergrund und überlagerte Peaks können dagegen erhalten bleiben. **Auch die Selbstabsorption fällt im Allgemeinen nicht heraus.** Durch Channeling ändert sich die Tiefenverteilung der erzeugten Leerstellen. Der absorbierte Anteil variiert daher über den Scan und wirkt sich auch nach der Normierung aus. Die Wahl von Linien ähnlicher Energie verringert diesen Resteffekt.

---

## Linker Bereich: Einstellungen

### Rocking-Scan

| Eintrag | Beschreibung | Standard |
|---------|--------------|----------|
| **Reihe g = ( h k l )** | Die abzutastende systematische Reihe, angegeben als Reflexindizes $(h\,k\,l)$ ihres reziproken Gittervektors $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ — keine Richtung $[u\,v\,w]$. Die Kippachse steht senkrecht sowohl auf dem Strahl als auch auf diesem $\mathbf{g}$, sodass der Scan diese Reihe durch ihre Bragg-Bedingungen führt | (1 0 0) |
| **Bereich  ±** | Halbe Breite des Kippscans (mrad). Die Warnungen beziehen sich auf die volle Scanbreite. Prüfen Sie bei mehr als 10 mrad die Konvergenz mit erweiterter Basis. Über 30 mrad liegt der Scan außerhalb des Bereichs, für den v1 eine feste Basis garantiert. Schon die Voreinstellung ±8 mrad überschreitet die erste Schwelle. | 8 mrad |
| **Punkte** | Anzahl der Scanpunkte (3–1001) | 101 |

Die Zeile darunter zeigt den Bragg-Winkel $\theta_B$ der gewählten Reihe, die halbe Scanbreite in Einheiten von $\theta_B$ und die Kippschrittweite — so sehen Sie schon vor dem Start, wie weit der Scan tatsächlich reicht.

⚠ **Der Vorgabewert ±8 mrad ist ein bequemer Startwert, kein Literaturoptimum.** Die Übersichtsarbeit von Jones (2002) gibt keine zahlenmäßige Rocking-Scan-Breite in mrad vor, und die in der Tabelle oben genannten Obergrenzen sind Grenzen der v1-Numerik, keine Empfehlungen. Beurteilen Sie die Spanne stattdessen in Einheiten von $\theta_B$ (das gibt die Zeile unter der Tabelle an) und wählen Sie sie so, dass die dynamischen Merkmale, die Sie vergleichen wollen, innerhalb des Scans liegen.

⚠ Jones gibt für die optimierte Anregung einer systematischen Reflexreihe an, dass die Beleuchtung bis **etwa zum Bragg-Winkel** geöffnet werden darf. Gemeint ist der **Konvergenzhalbwinkel des einfallenden Strahlenkegels**. Unter **Winkelverbreiterung** im Feld **Berechnung** geben Sie die volle Halbwertsbreite einer Gaußverteilung ein. Aus der Angabe von Jones lässt sich **keine** Empfehlung für die halbe Breite des Kippscans ableiten. Halten Sie diese Winkelgrößen auseinander.

### Dicke

Geben Sie Anfang, Ende und Schritt (nm) an. **Alle Dicken werden in einem Lauf gemeinsam berechnet**; das Ergebnis wird mit dem Feld **Dicke** unter der Kurve umgeschaltet (die Drehknöpfe schalten durch die berechneten Dicken; ein eingetippter Wert springt auf die nächstgelegene). Ergeben Anfang und Ende nur eine einzige Dicke, gibt es nichts umzuschalten und das Feld ist deaktiviert.

Der Platzkontrast ändert sich zwischen dünnen und dicken Proben stark und kann sogar das Vorzeichen wechseln. Prüfen Sie daher mehrere Dicken, bevor Sie Schlüsse ziehen. Deshalb sitzt der Dickenwähler direkt unter der Kurve.

### Berechnung

| Eintrag | Beschreibung | Standard |
|---------|--------------|----------|
| **Gebeugte Wellen** | Gewünschte Zahl gebeugter Strahlen je Orientierung (1–1600). Bei Gleichstand an der Auswahlgrenze können es mehr sein. Die Berechnung verwendet die Vereinigungsmenge der für alle Orientierungen des Scans ausgewählten Reflexe. | 120 |
| **Löser** | Rechenkern für das Eigenwertproblem: **Nativ** (Eigen C++) oder **Verwaltet** (.NET). Wo der native Löser nicht verfügbar ist, wird die Auswahl auf Verwaltet festgelegt | Nativ |
| **Dechannelling-Anteil einbeziehen** | Ob der Dechannelling-Anteil ($Y_\text{dech}$ in [A3.6](../appendix/a3-bloch-wave/alchemi.md)) addiert wird | ein |
| **Winkelverbreiterung** | Faltet die Kurve mit der Winkelverbreiterung des einfallenden Strahls: **Keine** oder **Gaussian** mit einer Halbwertsbreite in mrad. Ein Nachbearbeitungsschritt auf der Orientierungsachse, angewendet **vor** der Anzeigenormierung | Keine |

Die Eingabegrenze von 1600 Strahlen wurde mit Blick auf den tabellierten Bereich $s \le 16\ \text{Å}^{-1}$ gewählt. In einem Test mit β-AlCo ergab sich für 1600 angeforderte Strahlen eine obere Schranke von etwa 10,5 Å⁻¹. Unter anderen Bedingungen kann der tabellierte Bereich überschritten werden. Die geschätzte obere Schranke für die gewählte Basis steht in der ersten Zeile der [Basisdiagnose](#basisdiagnose) unter dem Diagramm.

### Ionisationskanäle

Die Liste zeigt für die Elemente des aktuellen Kristalls die unterstützten Schalen und charakteristischen Röntgenserien. Jede Zeile lautet `Element (Z) Schale   Kantenenergie   U = Überspannung`, mit einer Kennzeichnung in Klammern, wo Vorsicht geboten ist.

- Kanäle, die **nicht angeregt werden können** (die Primärenergie liegt unter der Absorptionskante) oder die **außerhalb des tabellierten Bereichs der Einfallsenergie** liegen, werden mit Begründung aufgeführt und lassen sich nicht anwählen
- Kanäle mit einer Überspannung $U = E_0/E_\text{Kante}$ unter 1,2 tragen einen Warnhinweis, weil der Querschnitt dort weniger zuverlässig ist

### Platzhypothesen

Die Liste der Atomplätze, deren Ausbeute getrennt berechnet wird, dargestellt als `Bezeichnung Element (x, y, z) ×Multiplizität Occ Besetzung`.

⚠ **Im Tracer-Bild darf ein Kanal mit jedem beliebigen Platz kombiniert werden.** Der Ionisationskanal eines Dotierungsatoms mit der Geometrie eines Wirtsplatzes (Position, ADP, Besetzung) zu paaren, ist die vorgesehene Verwendung; eine Beschränkung auf übereinstimmende Elemente wäre falsch. Es werden **alle Kombinationen** der angehakten Kanäle und Plätze berechnet.

### Simulieren / Stopp

**Simulieren** startet den Scan. Der Fortschritt wird in der Statusleiste in fünf Stufen gemeldet (Ionisationsdaten werden aufgelöst → Vereinigungsbasis wird aufgebaut → Ionisationsmatrizen werden aufgebaut → Orientierungen werden gelöst → erweiterte Basis wird geprüft); **Stopp** bricht jederzeit ab. Ist die Reihe **g** parallel zum Strahl, kann der Scan sie nicht durch ihre Bragg-Bedingungen kippen; **Simulieren** meldet dann nur diesen Grund in der Statusleiste. <!-- 261105Cl 監査: FormALCHEMI.cs BuildRequest (732813e) -->

---

## Rechter Bereich: Registerkarte Kurve

Nach Abschluss der Rechnung wird pro Paar aus Platz × Kanal eine Kurve gezeichnet. Die Legende lautet `Platzbezeichnung / Kanal`. Werden danach der Kristall oder die Beschleunigungsspannung geändert (auch bei geschlossenem Fenster), werden die Kurven, die Diagnose und die Dickenauswahl gelöscht, und die Statuszeile nennt den Grund. <!-- 261106Cl 作者の決定 ALCHEMI -->

| Eintrag | Beschreibung |
|---------|--------------|
| **Dicke** | Wählt die angezeigte Dicke; die Drehknöpfe schalten durch die berechneten Dicken, ein eingetippter Wert springt auf die nächstgelegene (es wird nichts neu berechnet) |
| **Normierung** | **Scan-Mittel (ICP)** = durch das Mittel über den gesamten Scan teilen (die in ALCHEMI übliche Größe) / **Maximum = 1** / **Roh (pro Elektron)** |
| **X-Achse** | Schaltet zwischen **mrad** und **θ_B** (in Einheiten des Bragg-Winkels der abgetasteten Reihe) um |
| **Bragg-Bedingungen** | Zeichnet senkrechte Linien bei $\theta = n\,\theta_B$ |
| **CSV exportieren** | Schreibt die rohen Kurven für jede Orientierung, Dicke, jeden Platz und Kanal in eine CSV-Datei ([unten](#csv-export)) |

⚠ **Die Normierung ist nur eine Anzeigetransformation.** Die gespeicherte Größe sind für einen Schalenkanal die pro einfallendem Elektron erzeugten Löcher und für eine Linienserie die pro einfallendem Elektron erzeugten Röntgenphotonen, und **Maximum = 1 dient nur der Anzeige** — es darf nicht als ICP-Bezug verwendet werden.

### Kontrast und Korrelation

Die letzten Zeilen des schreibgeschützten Diagnosefelds unter der Kurve (für den Rest scrollen; der Text lässt sich markieren und kopieren) nennen je Serie den **Kontrast** $(\max-\min)/\text{Mittel}$ und den **Korrelationskoeffizienten** $r$ gegenüber der ersten Serie. So lassen sich die Beiträge der Atomlagen rasch einschätzen. Zwei Serien mit $r$ nahe $+1$ hängen ähnlich von der Orientierung ab. Anhand dieser Daten allein lassen sich die Beiträge der beiden Lagen dann unter Umständen nur schwer unterscheiden.

### Basisdiagnose

Die ersten Zeilen des Diagnosefelds melden den Zustand der Basis.

```text
basis 347 (184 + 163)   s ≤ 6,20 Å⁻¹   expanded-basis 6,7e-003
⚠ Fit-Tauglichkeit NICHT bewertet (v1 zertifiziert keine quantitativen Besetzungsfits)
⚠ Experimental: nur gegen einen Multislice-Code geprüft (beta-AlCo [001], 250 keV)
```

- **basis N (nur Zentrum + durch Vereinigung ergänzt)** : Größe der echten Vereinigung der Reflexe über alle Orientierungen des Scans
- **s ≤ … Å⁻¹** – obere Schranke für das Argument $s$ des Formfaktors, geschätzt aus der Länge des größten reziproken Gittervektors in der Basis
- **expanded-basis** – ReciPro multipliziert die gewünschte Strahlzahl je Orientierung mit 1,25 und bildet die Vereinigungsbasis neu. Es berechnet die Ausbeuten am mittleren Scanpunkt und an beiden Enden erneut. Der Diagnosewert ist die größte absolute Differenz geteilt durch den größten Betrag der neu berechneten Ausbeuten über alle Vergleiche. Er dient als **Schätzwert für den Konvergenzfehler**.
- **Fit-Tauglichkeit** – v1 meldet stets **NICHT bewertet**. Der Diagnosewert hat drei Einschränkungen. Im Nenner steht der
  größte Betrag der neu berechneten Ausbeuten über alle Vergleiche. Die Ausbeuten sind unnormiert. Die Differenz kann null sein,
  wenn die ausgewählte Basis gar nicht größer wird. Eine Freigabe für quantitative Anpassungen wäre daher riskant.
- **Experimental** : jeder Lauf trägt diese Kennzeichnung samt verifiziertem Bereich, da nur β-AlCo quantitativ geprüft ist

⚠ **v1 bestätigt keine Eignung zur quantitativen Verfeinerung von Besetzungsgraden.** Je kleiner der angezeigte Diagnosewert, desto besser. Er dient nur zur Orientierung und hat keinen festen Grenzwert für die Eignung. Die Diagnose verwendet **unnormierte Ausbeuten**. Nach Division durch den Scanmittelwert können die Änderungen im ICP größer oder kleiner ausfallen.

In den folgenden Situationen werden weitere Warnungen als eigene Zeilen (jeweils mit ⚠) im Diagnosefeld ergänzt.

- **Beschleunigungsspannung ab 30 kV und unter 80 kV** – In diesem Bereich sind die Werte der Formfaktortabelle für $s$ bis $16\ \text{Å}^{-1}$ nicht durchgehend abgesichert. Solange das für die Basis benötigte $s$ im abgesicherten Bereich bleibt, hat diese Einschränkung keine Auswirkung. ReciPro gibt einen **Hinweis** aus und lässt die Berechnung zu.
- **Abschneiden des Formfaktors** : Wo $F(s)$ jenseits des zertifizierten Bereichs auf null gesetzt wurde, **wird die resultierende Fehlerschranke $|F| \le \varepsilon$ numerisch angezeigt**. Es wird nichts stillschweigend extrapoliert

---

## CSV-Export {#csv-export}

**CSV exportieren** schreibt eine Tabelle im Long-Format, der ein Kopf im Format `# key: value` vorangestellt ist (unten gekürzt). Der Kopf ist so gestaltet, dass die Datei allein die zur Reproduktion nötigen Bedingungen nennt; `scan_origin_rotation_matrix` hält die Kristallorientierung am Scan-Ursprung (Kippung 0) als zeilenweise geschriebene Rotationsmatrix fest. <!-- 261105Cl 監査: FormALCHEMI.cs buttonExport_Click の Key("scan_origin_rotation_matrix", ...) -->

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# model: LocalFormFactor (local form-factor approximation; NOT the two-momentum MDFF)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# cell_nm: a 0.808000 b 0.808000 c 0.808000 alpha 90.0000 beta 90.0000 gamma 90.0000 deg
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# processing_order: forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)
# basis: 202 beams (120 centre-only + 82 added by the union), hash 1F3A...
# expanded_basis_max_rel_diff: 9.500e-004
# fit_eligibility: NotEvaluated (v1 does not certify quantitative occupancy fits; raw diagnostic AcceptedForFit=True at tolerance 3e-3)
# occupancy_coupling: Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented
# verification: Experimental. Quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L). ...
# not_modelled: X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, background, specimen thickness distribution, specimen bending
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# site[AlM]: atom indices 0, occupancy from the crystal
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` / `dechannelled` / `total` werden getrennt gespeichert, sodass **der Beitrag des Dechannelling-Anteils nachträglich beurteilt werden kann**. Die Spalten `*_conv` erscheinen nur bei aktivierter Winkelverbreiterung und enthalten die gefalteten Kurven — die Datei trägt also sowohl das reproduzierbare Rohergebnis als auch das für den Vergleich mit einem Experiment. Die Werte sind roh (pro einfallendem Elektron) und durchlaufen nicht die Anzeigenormierung; das Dezimaltrennzeichen ist immer ein Punkt.

---

## Geltungsbereich und bekannte Grenzen

„Berechenbar" und „quantitativ verifiziert" sind zweierlei. Dieser Abschnitt benennt Letzteres.

### Keine pauschale ±%-Genauigkeit — drei zu trennende Dinge

ReciPro nennt **bewusst** keine allgemeine Genauigkeit wie „Platzbesetzungen auf ±N %". Auch die Übersichtsarbeit von Jones (2002) berichtet keinen universellen Besetzungsfehler, und veröffentlichte Zahlen dieser Art gehören zu einem System, gemessen mit einem Verfahren — sie sind keine Eigenschaft der Methode und erst recht nicht dieses Simulators.

Halten Sie bei der Bewertung eines Ergebnisses drei verschiedene Dinge auseinander.

**Präzision** : wie reproduzierbar die Zahl ist — Zählstatistik, die von einer Regression zurückgegebene Fehlerschranke, die Streuung zwischen Wiederholungen. Ein kleines Anpassungsresiduum oder ein Korrelationskoeffizient nahe 1 belegt für sich genommen nicht, dass das Modell richtig ist. In dem von Jones diskutierten Fall verbesserte eine zusätzliche freie Konstante die Präzision der Anpassung, ohne eine bessere Richtigkeit zu belegen.

**Modellverzerrung** : der systematische Fehler der Vorwärtsrechnung selbst — die fehlende Platzkorrelation des Dechannelling-Terms, die lokale Formfaktor-Näherung, die nicht enthaltene Dickenverteilung und Verbiegung (alle weiter unten). Fehlende Physik dieser Art verschwindet nicht, wenn Sie mehr Zählereignisse sammeln oder mehr Scanpunkte verwenden. (Ein größeres Basissystem ist etwas anderes: Es verringert den **numerischen** Abbruchfehler, den die [Basisdiagnose](#basisdiagnose) getrennt ausweist.)

**Unabhängige Prüfungen** : Übereinstimmung mit etwas, das dieselben Annahmen nicht teilt — und davon gibt es zwei Stufen. Der Vergleich mit einer unabhängig formulierten **Implementierung** (Code gegen Code) prüft Formulierung und Programmierung; das ist es, was hier für ein System getan wurde. Der Vergleich mit dem **Experiment**, der die Physik an der Wirklichkeit prüft, steht aus.

### Quantitativ verifizierter Bereich

Der erste Vergleich beschränkte sich auf **β-AlCo [001] bei 250 keV mit den Kanälen Al-K, Co-K und Co-L**. Verwendet wurden die Formfaktordaten v3 und eine unabhängige Multislice-Rechnung mit eingefrorenen Phononen (py_multislice). Die folgenden Werte gelten der Reihe nach für 2, 4, 10, 20 und 30 nm. Jeder Wert ist das RMS-Residuum geteilt durch die Differenz zwischen Maximum und Minimum des mit py_multislice berechneten ICP.

- **Al-Platz (leichte Säule)** – Al-K mit 3,24, 1,60, 0,40, 0,37 und 0,55 %
- **Co-Platz (schwere Säule)** – Co-K mit 3,30, 1,09, 6,18, 9,08 und 8,43 %. Co-L mit 4,07, 2,14, 16,52, 11,16 und 4,70 %

Für andere unterstützte Systeme, Elemente, Schalen und Spannungen fehlen vergleichbare quantitative Prüfungen.

**Ein Vergleich mit experimentellen Daten wurde nicht durchgeführt.** Verglichen wurden die Ergebnisse zweier Programme für $t$ = 2–30 nm. Die im nächsten Abschnitt genannte Differenz von 10–19 Prozentpunkten dient allein dazu, die Ursache der Abweichung einzugrenzen. Der Simulator nimmt keine solche Korrektur vor. Die nach einer Korrektur erzielte Übereinstimmung gilt daher nicht als Verifikation.

### Bekannter systematischer Fehler — der Dechannelling-Term hat keine Platzkorrelation

In v1 hängt die Ausbeute des Dechannelling-Anteils vom Verlust an kohärentem Elektronenfluss bei der jeweiligen Orientierung ab. Eine Korrelation mit den Atomlagen fehlt. Dieser Anteil kann die ICP-Modulation abschwächen. Eine mögliche Erklärung für die Abweichung ist, dass ein Teil der thermisch gestreuten Elektronen bevorzugt wieder in schwere Atomsäulen eingekoppelt wird. Bei Co-K lag der aus einer Anpassung mit konstantem Untergrund abgeleitete effektive Untergrundanteil bei 10, 20 und 30 nm um **etwa 10–19 Prozentpunkte** über dem berechneten Dechannelling-Anteil.

→ **In diesem Vergleich waren die relativen Residuen für Co-K und Co-L bei 10, 20 und 30 nm größer als bei 2 und 4 nm. Bei Al-K lag das relative Residuum bei 10, 20 und 30 nm unter 0,6 %.** Ein Modell für die erneute Einkopplung mit Korrelation zu den Atomlagen ist für v1.1 oder später vorgesehen.

### Nicht im Vorwärtsmodell enthalten

**Eine Faltung mit der Winkelverbreiterung allein reproduziert kein Experiment.** Nichts davon ist enthalten:

- **Dickenverteilung** und **Verbiegung** der Probe
- Röntgen-**Selbstabsorption**
- **Detektoreffizienz und Raumwinkel**
- **Untergrund** (Bremsstrahlung, überlappende Linien)

Die **Winkelverbreiterung des einfallenden Strahls** (Konvergenzhalbwinkel, Drift) *wird* modelliert — siehe **Winkelverbreiterung** im Feld Berechnung — doch die Faltung damit ersetzt keinen der obigen Punkte.

### Niederenergetische Linien — wo die lokale Näherung am schwächsten ist {#local-approximation}

Die Ionisationsmatrix von v1 ist eine Funktion des einzelnen Vektors $G = \mathbf{g}_h - \mathbf{g}_g$ (lokale Formfaktor-Näherung). ICSC gibt an, dass dies für fest gebundene innere Schalen sinnvoll ist, deren charakteristische Emission **oberhalb von etwa 3–4 keV** liegt (Oxley & Allen 2003, S. 941).

⚠ **Dieser Wert ist ein empirischer, modellabhängiger Anhaltspunkt, kein harter Grenzwert — und ReciPro lehnt damit nichts ab.** Linien darunter werden ganz normal gerechnet, und oft sind gerade sie von Interesse: Al-K liegt bei 1,49 keV und Co-L bei 0,79 keV, und beide gehören zum β-AlCo-Satz, der für den Codevergleich weiter oben verwendet wurde.

Der Wert gibt an, ab wann die Reduktion auf einen **einzigen** Vektor $G$ voraussichtlich nicht mehr ausreicht. Im Allgemeinen nimmt die räumliche Delokalisierung der Ionisation innerer Schalen durch den Elektronenstrahl mit abnehmendem Energieverlust zu. Beachten Sie, was die Näherung behält und was nicht — $F_c(|G|/2)$ ist impulsabhängig, eine endliche Wechselwirkungsreichweite bleibt also **erhalten**; fallen gelassen wird die getrennte Abhängigkeit von den beiden Impulsüberträgen, d. h. die nichtlokale Struktur der vollständigen MDFF. Mit wachsender Delokalisierung beginnt genau diese weggelassene Struktur ins Gewicht zu fallen.

Die Energie der Linie allein kann ein Ergebnis nicht absichern: Die räumliche Ausdehnung der Schale, die Orientierung, die Dicke und die vom Basissystem tatsächlich benötigten reziproken Vektoren gehen alle ein. Behandeln Sie 3–4 keV als Hinweis auf genaueres Hinsehen, nicht als Bestehensmarke. Wo Sie die Wahl haben, macht der Vergleich von Linien **ähnlicher Energie** die Delokalisierungsverzerrung beider eher vergleichbar; Jones (2002) empfiehlt genau das als ersten praktischen Schritt und als zweiten, eine systematische Reihe einer Zonenachse vorzuziehen — die systematische Reihe ist die Geometrie, die v1 rechnet (eine Zonenachse kanalisiert stärker, benötigt aber eine größere Delokalisierungskorrektur).

⚠ Niedrige Emissionsenergien leiden zudem am stärksten unter der **Röntgen-Selbstabsorption** — wie stark, hängt allerdings von der Zusammensetzung der Probe und ihren Absorptionskanten, der Weglänge und dem Abnahmewinkel ab, nicht allein von der Emissionsenergie. Das ist eine **eigenständige** Fehlerquelle, die überhaupt nicht modelliert ist (siehe [Ausgabegröße](#output-quantity) oben), und sie verfälscht den Vergleich mit einem Experiment unabhängig von allem, was die lokale Näherung tut.

### Modellannahmen

- **Nur Tracer-Näherung** : Die lineare Überlagerung von Platzantworten gilt nur im verdünnten Grenzfall, in dem das Dotierungsatom das elastische Wellenfeld nicht stört. VCA bei endlicher Konzentration liegt außerhalb des Umfangs von v1
- **Lokale Formfaktor-Näherung** : Die Ionisationsmatrix $\mu$ ([A3.6](../appendix/a3-bloch-wave/alchemi.md)) ist allein eine Funktion von $G = \mathbf{g}_h - \mathbf{g}_g$, nicht die Zwei-Impuls-MDFF (Modell A von OAR 1999). Die Näherung ist bei K-Schalen leichter Elemente und niederenergetischen Kanten am schwächsten — siehe [oben](#local-approximation)
- **Löcher für Schalenkanäle, erzeugte Röntgenphotonen für Linienserien** : Fluoreszenzausbeute und Linienverzweigung werden nur bei den Linienserien angewendet, ohne die Auger-Kaskade
- **Unterstützt werden Beschleunigungsspannungen von 30–400 kV.** Von 80 bis 400 kV ist der gesamte Bereich bis $s = 16\ \text{Å}^{-1}$ garantiert. Bei niedrigeren unterstützten Spannungen kann der abgesicherte Bereich von $s$ kleiner sein.

---

## Siehe auch

- [Beugungssimulator (Übersicht)](index.md)
- [CBED-Simulation](3-cbed-simulation.md)
- [Dynamische Berechnung (gemeinsamer Kern)](../appendix/a3-bloch-wave/calculation.md)
- [STEM-Simulation](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, das dieselbe Ionisationsdatenbasis verwendet
- [Strahl-Wechselwirkung](../3-beam-interaction.md) — Daten zu Querschnitten und Absorptionskanten
