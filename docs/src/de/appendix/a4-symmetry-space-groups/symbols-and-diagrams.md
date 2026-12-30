# A4.1. Raumgruppensymbole und Symmetriediagramme

Diese Seite erklärt, wie der Bereich zur Raumgruppen-Identität, die Registerkarten **Operationen**/**Eigenschaften**/**Aufstellungen** und die beiden Diagramme am unteren Rand von [Symmetrieinformationen](../../2-symmetry-information.md) zu lesen sind. Die gesamte Notation folgt den *International Tables for Crystallography* (ITA), Vol. A.

---

## Hermann–Mauguin-Symbole (HM)

Das **Punktgruppensymbol** (oberes Feld, *Punktgruppe*) beschreibt allein die makroskopische Symmetrie des Kristalls; das **Raumgruppensymbol** (unteres Feld, *Raumgruppe*) fügt die Gitterzentrierung und etwaige Schrauben-/Gleitkomponenten hinzu.

### Gitterbuchstabe

Das Raumgruppensymbol beginnt mit einem der sieben Standard-Gitterbuchstaben:

| Buchstabe | Bedeutung |
|---|---|
| `P` | Primitiv |
| `A`, `B`, `C` | Einseitig flächenzentriert (Zentrierung auf der *bc*-, *ac*- bzw. *ab*-Fläche) |
| `I` | Innenzentriert |
| `F` | Allseitig flächenzentriert |
| `R` | Rhomboedrisch (ein eigenes trigonales Gitter; oft in *hexagonalen Achsen* beschrieben, wobei die Zelle dann drei Gitterpunkte enthält) |

### Symmetrierichtungen

Nach dem Gitterbuchstaben steht jede Position im Symbol für eine **Symmetrierichtung**, die durch das Kristallsystem festgelegt ist: die Richtung einer Dreh-/Schraubenachse oder die Normale einer Spiegel-/Gleitspiegelebene.

| Kristallsystem | 1. Position | 2. Position | 3. Position |
|---|---|---|---|
| Triklin | *(keine — nur `1` oder `-1`)* | | |
| Monoklin | $[010]$ (eindeutige Achse $b$, ReciPros Konvention) | | |
| Orthorhombisch | $[100]$ | $[010]$ | $[001]$ |
| Tetragonal | $[001]$ | $[100],[010]$ | $[110],[1\bar 10]$ |
| Trigonal / Hexagonal | $[001]$ | $[100],[010],[\bar 1\bar 1 0]$ | $[1\bar 10],[120],[\bar 2\bar 1 0]$ |
| Kubisch | $[100],[010],[001]$ | $[111]$ *(und die anderen 3 Raumdiagonalen)* | $[1\bar 10],[110]$ *(und die anderen 4 Flächendiagonalen)* |

Eine einzelne Position wird nach folgenden Regeln gefüllt:

- Eine bloße Zahl $n$ ($n=1,2,3,4,6$) : eine $n$-zählige **Drehachse** entlang dieser Richtung.
- Eine Schraubenachse $n_p$ (z. B. $2_1$, $4_2$, $6_3$) : eine Drehung um $360°/n$, *kombiniert mit* einer Translation um $p/n$ der Gitterperiode entlang der Achse. So bedeutet $6_3$ Drehen um $60°$ und Verschieben um die halbe Zellkante entlang $c$.
- Ein bloßer Buchstabe ($m,a,b,c,n,d,e$) ohne vorangestellte Drehordnung : eine **Spiegel- oder Gleitspiegelebene** senkrecht zu dieser Richtung (die Bedeutung des Buchstabens ist dieselbe wie bei den Diagrammen weiter unten).
- $n/m$ oder $n_p/m$ : eine Dreh-/Schraubenachse **mit** einer dazu senkrechten Spiegelebene.
- $-n$ (z. B. $-1,-3,-4,-6$) : eine **Drehinversionsachse** (Drehen um $360°/n$, dann Invertieren durch einen Punkt auf der Achse). $-1$ allein bezeichnet ein reines Inversionszentrum. Die zweizählige Drehinversion ($-2$) ist einer Spiegelung äquivalent und wird in der Hermann-Mauguin-Notation als $m$ geschrieben.

### Kurz- vs. Vollsymbol

Das **Kurzsymbol** (das üblicherweise zitierte) lässt Symmetrieelemente weg, die durch andere impliziert sind; das **Vollsymbol** schreibt jede Richtung aus (die Felder *HM-Symbol (kurz)* und *HM-Symbol (voll)*). Zum Beispiel lautet die Raumgruppe No. 62 in Kurzform $Pnma$ und in Vollform $P\,2_1/n\,2_1/m\,2_1/a$: Die drei $2_1$-Schraubenachsen sind durch die drei Gleitspiegel-/Spiegelebenen und die Punktgruppe $mmm$ impliziert, weshalb das Kurzsymbol sie weglässt. Für die meisten Raumgruppen stimmen beide überein.

### Schoenflies- (SF) und Hall-Symbole

Das **Schoenflies-Symbol** einer Raumgruppe (z. B. $D_{2h}^{16}$) ist das Punktgruppensymbol ($D_{2h}$) mit einem Hochindex, der nur eine laufende Nummer innerhalb dieser Punktgruppe ist; er hat keine geometrische Bedeutung.

Das **Hall-Symbol** ist eine für Computer entworfene Notation: Es gibt den Gittertyp, die erzeugenden Operationen und bei Bedarf eine Ursprungsverschiebung an. Das Symbol allein definiert den exakten Operationssatz, ohne Nachschlagetabelle für Aufstellungen und Ursprungswahlen. Verschiedene Generatorwahlen ergeben verschiedene, gleichermaßen gültige Hall-Symbole für dieselbe Gruppe.

---

## Symmetrieoperationen (Registerkarte Operationen)

Die Registerkarte **Operationen** listet jede Symmetrieoperation der allgemeinen Lage für die aktuelle Aufstellung (einschließlich der durch Gitterzentrierungstranslationen erzeugten) in drei Notationen:

| Spalte | Beispiel | Bedeutung |
|---|---|---|
| Koordinaten | `-y, x-y, z+1/3` | Das Koordinatentripel $(x,y,z)\mapsto(x',y',z')$, d. h. die affine Abbildung $x'=Rx+t$ algebraisch ausgeschrieben (ITA-/CIF-Konvention). |
| Seitz | `3+ [111]` | Ein kompaktes Symbol: Ordnung und Drehsinn der Dreh-/Schraubenoperation (`3+`), Achsenrichtung (`[111]`) und — falls vorhanden — die Translation der Operation, z. B. `2₁ [001] 0,0,1/2`. Eine reine Spiegelung ist `m`, die Identität `1`, die Inversion `-1`. |
| Typ | `3-fold rotation (3+) [111]` | Eine Klartext-Klassifikation der Operation: `Identity`, `Inversion centre at …`, eine `n-fold rotation`, eine `nₚ screw axis`, eine `Mirror plane m`, eine `a/b/c/n/d`-`glide plane` oder eine `n`-zählige `rotoinversion`, jeweils mit ihrer Richtung (und, beim Inversionszentrum, mit ihrer Lage). |

---

## Gruppentheoretische Klassifikation (Registerkarte Eigenschaften)

Die Registerkarte **Eigenschaften** gibt Standardklassifikationen der aktuellen Raumgruppe an. Keine davon benötigt eine Metrik (Zellform); sie hängen allein von der Symmetrie des Raumgruppentyps ab.

**Zentrosymmetrisch** — die Gruppe enthält eine Operation der Form $\{-I \mid t\}$ (eine Inversion durch den Punkt $t/2$, der nicht der Ursprung sein muss). Ein Inversionszentrum kehrt jede Richtung um, sodass eine zentrosymmetrische Gruppe nie polar sein kann, und $-I$ hat die Determinante $-1$, sodass sie nie eine Sohncke-Gruppe sein kann.

**Sohncke-Gruppe (orientierungserhaltend)** — der Matrixteil $R$ *jeder* Operation hat $\det R=+1$: Die Gruppe enthält nur die Identität, Translationen, eigentliche Drehungen und Schraubendrehungen, nie eine Spiegelung, Gleitspiegelung, Inversion oder Drehinversion. 65 der 230 Raumgruppentypen sind Sohncke-Gruppen. Ein Kristall aus einem einzigen Enantiomer oder eine chirale Kristallstruktur wie Quarz muss eine Sohncke-Gruppe haben.

**Enantiomorpher Partner** — unter den 65 Sohncke-Typen sind 11 Paare (22 Typen) *nur* durch eine orientierungsumkehrende Transformation aufeinander bezogen: Eine Spiegelung überführt ein Mitglied des Paares in das andere, und keine Umbenennung rechtshändiger Achsen macht dies rückgängig. Die 11 Paare sind auf gegenläufigen Schraubenachsen aufgebaut:

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

Die übrigen $65-22=43$ Sohncke-Typen sind ihr eigenes Spiegelbild (achiral *als Raumgruppentypen*, auch wenn jede einzelne Struktur in ihnen weiterhin händig ist).

**Symmorph** — bei geeigneter Wahl eines gemeinsamen Ursprungs können die Vertreter aller Operationen modulo Gittertranslationen (einschließlich Zentrierungstranslationen) den Translationsanteil null haben. 73 der 230 Raumgruppentypen sind symmorph. Gleichbedeutend damit ist, dass es in der Zelle einen Punkt gibt, dessen Lagesymmetriegruppe zur vollen Punktgruppe isomorph ist. Das standardisierte HM-Symbol enthält keine Schrauben- oder Gleitspiegelsymbole. Eine Ursprungsverschiebung kann in den Koordinaten Translationsanteile einführen, und durch Kombination mit Gittertranslationen können Schraubungen oder Gleitspiegelungen entstehen, aber die Klassifikation ändert sich dadurch nicht.

**Polar** — ob eine Richtung $v$ für den Matrixteil *jeder* Operation $Rv=v$ erfüllt (eine nach $-v$ umgekehrte Richtung zählt nicht). Das Ergebnis ist **keine** (keine solche Richtung), eine einzelne Achse $[uvw]$, jede Richtung in einer bestimmten Ebene oder **jede** beliebige Richtung (nur bei Punktgruppe $1$). Eine polare Achse ist die Richtung, entlang derer eine spontane elektrische Polarisation symmetrieerlaubt ist.

**Kristallfamilie, Gittersystem, Bravais-Typ** — Die IUCr unterscheidet bei der Klassifikation von Kristallsymmetrien und Gittern insgesamt 6 **Kristallfamilien**, 7 **Kristallsysteme**, 7 **Gittersysteme** und 14 **Bravais-Gittertypen**. Die Feinheit steckt in der **hexagonalen Kristallfamilie**: Als **Kristallsysteme** spaltet sie sich in *trigonal* und *hexagonal*, als **Gittersysteme** jedoch in *hexagonal* und *rhomboedrisch*. Eine trigonale Raumgruppe gehört zum hexagonalen Gittersystem, wenn ihr Gitter $P$-Typ ist, oder zum rhomboedrischen Gittersystem, wenn es $R$-zentriert ist. Alle Raumgruppen des hexagonalen Kristallsystems gehören zum hexagonalen Gittersystem. Weicht das Gittersymbol der Aufstellung vom Standard-Bravais-Typ ab, werden beide angezeigt, z. B. `oS (oA)`, `mS (mI)`, `aP (aC)`.

**Arithmetische Kristallklasse** — die Paarung eines relativ zum Gitter orientierten Punktgruppensymbols mit einem Bravais-Gitterbuchstaben, z. B. `4mmP`; insgesamt gibt es 73. `3m1` und `31m` sind die beiden inäquivalenten Arten, wie eine $3m$-Punktgruppe relativ zu einem hexagonalen Gitter liegen kann.

**Patterson-Symmetrie** — der Gittertyp zusammen mit der *Laue-Klasse* (der zentrosymmetrischen Punktgruppe, die man durch Hinzufügen von $-1$ zur Punktgruppe der Raumgruppe erhält), ohne Schrauben-/Gleittranslationen, z. B. `Pmmm` für alle 30 orthorhombischen $P$-Gitter-Raumgruppen. Das ist die Symmetrie der aus den Beugungs*intensitäten* $|F|^2$ berechneten Patterson-Funktion in kinematischer Näherung: Eine Gleit-/Schraubentranslation ändert die Phase des Strukturfaktors, nicht aber $|F|^2$ (systematische Auslöschungen und Harker-Peaks in der Patterson-Karte können dennoch auf sie hinweisen). Für die dynamische Elektronenbeugung gilt dies nicht exakt; siehe [Anhang A3](../a3-bloch-wave/index.md).

### Zulässigkeit physikalischer Eigenschaften

Die letzten Zeilen der Registerkarte Eigenschaften geben an, ob eine makroskopische physikalische Eigenschaft für die aktuelle Punktgruppe **symmetrieerlaubt** ist (nach Nye, „Physical Properties of Crystals“). Das ist nur eine notwendige Bedingung: Ob ein realer Kristall den Effekt zeigt (zum Beispiel eine umschaltbare Polarisation, d. h. echte Ferroelektrizität) und wie groß er ist, hängt von seiner Chemie und Struktur ab.

| Eigenschaft | Symmetriebedingung | Punktgruppen |
|---|---|---|
| Pyroelektrisch / ferroelektrisch | Polar (ein polarer Vektor 1. Stufe — die spontane Polarisation — ist erlaubt) | die 10 polaren Punktgruppen |
| Piezoelektrisch | Nicht zentrosymmetrisch **und** Punktgruppe $\ne 432$ | 20 der 21 nicht zentrosymmetrischen Punktgruppen |
| Frequenzverdopplung (SHG; elektrisch-dipolares Volumen-$\chi^{(2)}$) | Dieselbe Bedingung wie die Piezoelektrizität (ein polarer Tensor 3. Stufe) | dieselben 20 Punktgruppen |
| Optische Aktivität (natürliche Gyrotropie) | Die 11 Punktgruppen mit ausschließlich eigentlichen Drehungen, sowie vier weitere, die trotz Spiegelungen oder Drehinversionen optische Aktivität zulassen | $1,2,3,4,6,222,32,422,622,23,432$ und $m,mm2,\bar4,\bar42m$ — insgesamt 15 Punktgruppen |

$432$ ist die einzige nichtzentrosymmetrische Punktgruppe, die sowohl Piezoelektrizität als auch SHG verbietet: Ihre Drehsymmetrie erzwingt das Verschwinden der zugehörigen polaren Tensoren dritter Stufe.

### Registerkarte Aufstellungen

Listet jede tabellierte Ursprungs-/Achsenaufstellung, die die IT-Nummer der aktuellen Raumgruppe teilt (z. B. die zwei Ursprungswahlen von $Fd\bar 3m$ oder die verschiedenen Zellwahlen einer monoklinen Gruppe), jeweils mit ihrem HM- und Hall-Symbol.

---

## Symmetrieelement-Diagramm {#symmetry-element-diagram}

![Diagramme der Symmetrieelemente & der allgemeinen Lagen](../../../assets/cap-de-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

Das linke Diagramm ist das Symmetriediagramm im Stil der ITA Vol. A für die aktuelle Aufstellung, projiziert entlang der mit **Richtung** (`a`/`b`/`c`) gewählten Achse.

**Achsen senkrecht zur Zeichenebene** werden als gefüllte Punktsymbole gezeichnet, deren Form die Drehordnung zeigt. Anzahl und Anordnung der kleinen Fortsätze („Flügel“) an einer Schraubenachse zeigen ihre Translation und Händigkeit; $3_1$ und $3_2$ sind zum Beispiel spiegelbildlich zueinander.

| Symbol | Element |
|---|---|
| Gefüllte Linse (spitzes Oval) | Zweizählige Drehachse |
| Gefüllte Linse mit Flügel | $2_1$-Schraubenachse |
| Gefülltes Dreieck | Dreizählige Drehachse |
| Gefülltes Dreieck mit Flügeln | $3_1$-/$3_2$-Schraubenachse |
| Gefülltes Quadrat | Vierzählige Drehachse |
| Gefülltes Quadrat mit Flügeln | $4_1$-/$4_2$-/$4_3$-Schraubenachse |
| Gefülltes Sechseck | Sechszählige Drehachse |
| Gefülltes Sechseck mit Flügeln | $6_1 \ldots 6_5$-Schraubenachse |
| Kleiner offener Kreis | Inversionszentrum ($-1$) |
| Kombiniertes offen-gefülltes Symbol | Drehinversionsachse ($-3,-4,-6$) |

Pfeile und zugehörige Symbole geben Richtung und Art der Achsen an, die schräg zur Zeichenebene oder in ihr verlaufen. Im kubischen System gehören dazu beispielsweise die Achsen entlang der Raumdiagonalen $\langle 111\rangle$ und der Flächendiagonalen $\langle 110\rangle$.

Für **Ebenen senkrecht zur Zeichenebene** gelten die Linienarten der folgenden Tabelle; parallele Ebenen sind durch Eckensymbole gekennzeichnet. Der Buchstabe einer Gleitspiegelebene gibt Richtung und Länge des Gleitvektors an. Ob dieser Vektor in der Zeichenebene liegt, hängt von der Projektionsachse ab.

| Linienstil | Ebene |
|---|---|
| Durchgezogene Linie | Spiegelebene $m$ |
| Lange Striche | Axiale Gleitspiegelebene mit Translation in der Zeichenebene ($a$ oder $b$ bei Projektion entlang $c$) |
| Punktierte Linie | Axiale Gleitspiegelebene mit Translation entlang der Projektionsachse ($c$ bei Projektion entlang $c$) |
| Strichpunktlinie | Diagonale Gleitspiegelebene $n$ |
| Strichpunktlinie mit Pfeil | Diamantgleitspiegelebene $d$ (eine Viertelzellen-Translation; kommt nur in zentrierten Zellen vor) |
| Strich-Punkt-Punkt-Linie | Doppelgleitspiegelebene $e$ — zwei zueinander senkrechte axiale Gleitvektoren in derselben Ebene (nur in zentrierten Zellen) |

Ein gebrochenes Höhenlabel (z. B. `1/4`) neben einem Symbol gibt dessen Koordinate entlang der Projektionsachse an, wann immer das Element nicht in der Ebene bei Höhe 0 liegt.

!!! note "Kubische F-Gitter-Gruppen: nur ein Teil der Zelle wird gezeichnet"
    Für die $F$-zentrierten kubischen Raumgruppen wird nur das obere linke Viertel der projizierten Zelle gezeichnet, weil das Diagramm sonst zu dicht wäre, um lesbar zu sein. Der Rest folgt aus den Zentrierungstranslationen und den gezeichneten Symmetrieelementen.

---

## Diagramm der allgemeinen Lagen

Das rechte Diagramm trägt die allgemeinen äquivalenten Lagen auf, d. h. die Bahn eines generischen Punktes $(x,y,z)$ unter allen Operationen der Raumgruppe, im ITA-Stil:

- Jeder **Kreis** markiert den projizierten Ort eines oder mehrerer symmetrieäquivalenter Punkte.
- Ein **Komma** in einem Kreis markiert eine Kopie, die von einer Operation *zweiter Art* (Spiegelung, Gleitspiegelung, Inversion oder Drehinversion) erzeugt wurde; ihre Händigkeit ist der des ursprünglichen Punktes entgegengesetzt.
- Ein **geteilter Kreis** (halb leer, halb mit Komma) markiert eine Lage, auf die eine Kopie aus einer eigentlichen und eine Kopie aus einer uneigentlichen Operation auf denselben Punkt projiziert werden.
- Die Höhenangabe neben einem Kreis (`+`, `−`, `½+`, …) gibt die fraktionelle Koordinate entlang der Projektionsachse an. Bei Projektion entlang $c$ steht beispielsweise `+` für $z$, `−` für $-z$ und `½+` für $z+\tfrac12$.
- (Nur bei kubischen Raumgruppen) verbinden dünne Hilfslinien drei Kreise, die durch eine dreizählige Achse entlang der Raumdiagonale $\langle111\rangle$ verknüpft sind.
- Fallen mehrere äquivalente Punkte gleicher Händigkeit in der Projektion zusammen, trägt ein Kreis oder eine Kreishälfte mehrere Höhenangaben. Bei kubisch flächenzentrierten Gittern wird nur das linke obere Viertel der projizierten Zelle gezeigt. Aus der Zahl der Kreise allein lässt sich die **Multiplizität** der allgemeinen Lage daher nicht ablesen; prüfen Sie sie auf der Registerkarte [Wyckoff-Lagen](../../2-symmetry-information.md).

Wenn sich Kreise überlappen und das Diagramm schwer lesbar ist, ändern Sie die fraktionellen Koordinaten des Punktes $(x,y,z)$ in den Feldern **a** / **b** / **c** neben der Schaltfläche **Kopieren** der allgemeinen Lage.

---

## Siehe auch

- [2. Symmetrieinformationen](../../2-symmetry-information.md) — der GUI-Leitfaden, den dieser Anhang erläutert.
- [A4.2. Gruppe-Untergruppe-Beziehungen](group-subgroup-relations.md) — verwendet das hier eingeführte Vokabular aus Seitz-Symbolen und geometrischen Typen weiter.
- [Anhang A4. Symmetrie und Raumgruppen](index.md)
