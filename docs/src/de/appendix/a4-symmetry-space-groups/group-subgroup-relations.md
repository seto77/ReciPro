# A4.2. Gruppe-Untergruppe-Beziehungen

**Gruppenrelationen...** ist ein Browser für die Beziehungen der 230 Raumgruppentypen zu ihren maximalen Untergruppen / minimalen Obergruppen, geöffnet aus dem Bereich **Optionen** von [Symmetrieinformationen](../../2-symmetry-information.md). Jede Beziehung wird direkt aus den Symmetrieoperationen der aktuellen Raumgruppe selbst berechnet (siehe [A4.1](symbols-and-diagrams.md#symmetrieoperationen-registerkarte-operationen)), sodass sich mit dem Browser auch die Einträge der *International Tables*, Vol. A1, überprüfen lassen.

---

## Der Satz von Hermann: *t*-, *k*- und isomorphe Untergruppen

Eine Untergruppe $H<G$ ist **maximal**, wenn keine Untergruppe von $G$ strikt zwischen $H$ und $G$ liegt. Ein Satz von Carl Hermann (1929) besagt, dass für die hier tabellierten dreidimensionalen Raumgruppen jede maximale Untergruppe einer Raumgruppe $G$ zu einer von zwei Arten gehört.

- **translationengleiche (*t*-) Untergruppe** — $H$ behält *alle* Translationen von $G$ (dasselbe Gitter, dieselbe Zelle), aber eine kleinere Punktgruppe. Der Index $[G:H]$ ist gleich dem Punktgruppenindex $[P_G:P_H]$.
- **klassengleiche (*k*-) Untergruppe** — $H$ behält dieselbe *geometrische Kristallklasse* (denselben Punktgruppentyp) wie $G$, aber nur ein Untergitter der Translationen von $G$ — eine größere konventionelle Zelle und/oder weniger Zentrierungsvektoren. Der Index ist gleich dem Index des Translationsgitters $[T_G:T_H]$. Er entspricht dem Verhältnis der Volumina der primitiven Zellen von Untergruppe und Ausgangsgruppe.

**Isomorphe Untergruppen** sind *k*-Untergruppen vom *selben affinen Raumgruppentyp* wie $G$ (einschließlich seines enantiomorphen Partners, sofern vorhanden); der Baum zeigt sie der Übersichtlichkeit halber in einem eigenen Zweig. Unter den maximalen Untergruppen von $G$ gibt es nur endlich viele *t*-Untergruppen und nichtisomorphe *k*-Untergruppen, isomorphe Untergruppen bilden jedoch unendliche Reihen. Der Index einer *maximalen* isomorphen Untergruppe ist stets eine Primzahlpotenz ($p$, in drei Dimensionen gelegentlich $p^2$ oder $p^3$). Die Transformation zum Untergitter kann neue Richtungen der Basisvektoren und eine Ursprungsverschiebung mit sich bringen.

Jede Untergruppe von endlichem Index ist über eine Kette maximaler Schritte erreichbar; daher führen die ITA Vol. A1 und dieser Browser nur maximale Untergruppen und in der Gegenrichtung minimale Obergruppen auf.

### Der Index als Nebenklassenzahl

Der Index ist **die Zahl der Nebenklassen von $H$ in $G$**. Raumgruppen sind unendlich, daher lässt er sich nicht als Ordnungsverhältnis $|G|/|H|$ berechnen. Der Baum zeigt den Index in eckigen Klammern an, etwa `[2]`; auf der Registerkarte **Matrix** steht er zusammen mit der Art, beispielsweise `kind = t` und `index = 2`.

### Konjugierte Untergruppen und Konjugationsklasse

Untergruppen desselben Typs können sich in der Lage oder Orientierung ihrer Symmetrieelemente in $G$ unterscheiden. Zwei solche Untergruppen $H$ und $H'$ sind **innerhalb von $G$** konjugiert, wenn $H' = gHg^{-1}$ für ein $g\in G$ gilt. Der Browser fasst konjugierte Untergruppen zu einem einzigen Eintrag (einer *Konjugationsklasse*) zusammen und gibt ihre Anzahl an. Untergruppen mit demselben Typ und Index können dennoch in mehrere Konjugationsklassen zerfallen. Die Klassifikation nach dem euklidischen oder affinen Normalisator von $G$, die die ITA manchmal verwendet, ist gröber und kann solche Klassen zusammenfassen.

---

## Navigation im Browser

![Gruppenrelationen-Browser](../../../assets/cap-de-auto/FormGroupRelations.png)

- Der **Baum** (linker Bereich) hat zwei Wurzeln, **Maximale Untergruppen** und **Minimale Obergruppen**, jeweils gegliedert in einen Zweig **`t — translationengleiche`**, einen Zweig **`k — klassengleiche`** und einen Zweig **`isomorph (Serie)`**. Konjugationsklassen mit gleicher Beschriftung im selben Zweig unterscheidet der Zusatz `· Klasse n`. Im Zweig **isomorph** der Maximalen Untergruppen werden Klassen, die unter dem *affinen Normalisator* von $G$ äquivalent sind, in einer Zeile gruppiert (*„… — m Klassen (Normalisator-äquivalent)“*), mit derselben Granularität wie die IIc-Einträge der ITA Vol. A1. Die Indexgrenze wird mit **Isomorphe Untergruppen:  Index ≤** in der Symbolleiste eingestellt (2–27, standardmäßig 4).
- Die Registerkarte **Diagramm** zeigt einen vereinfachten Bärnighausen-Stammbaum: die aktuelle Gruppe in der Mitte (hervorgehoben), ihre minimalen Obergruppen darüber und ihre maximalen Untergruppen darunter.
    - Jede Kante trägt Art und Index als Beschriftung (`t2`, `k3`, `i3`) und ist Blau für *t*, Blaugrün für *k* und Orange für isomorph eingefärbt.
    - Klassen mit demselben Zieltyp, derselben Art und demselben Index werden zu einem Knoten verschmolzen, mit der Klassenzahl an der Kantenbeschriftung (z. B. `k2 ·2 Kl.`). Beziehungen, die nicht in die Zeile passen, werden in einem gestrichelten `+N`-Knoten gesammelt (nicht anklickbar). Einzeln lassen sie sich im Baum ansehen.
    - Isomorphe Kanten sind auf Index 4 begrenzt (der Eckhinweis lautet `i: nur Index ≤ 4`).
    - Wenn Sie sich per Doppelklick durch die Untergruppen hinabbewegen, werden die durchlaufenen Gruppen als violette Säule über der aktuellen Gruppe gezeichnet (z. B. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Aufsteigen oder Drücken von **Zurück** verkürzt sie; ab mehr als drei Gruppen wird der Rest mit `⋮ +N` abgekürzt.
- **Ein Klick** auf einen Knoten im Baum oder im Diagramm wählt eine Beziehung aus und zeigt die Einzelheiten auf den Registerkarten rechts an. **Ein Doppelklick** wechselt zur gewählten Raumgruppe, sofern ihre Aufstellung bestimmt werden konnte und sich von der aktuellen unterscheidet.
- **Zurück / Vor / Start** durchlaufen Ihren Navigationsverlauf; **Start** führt zur Raumgruppe des aktuell ausgewählten Kristalls zurück.
- Die **Pfadleiste** (oben) zeigt die aktuell dargestellte Raumgruppe (`HM-Symbol (No. n)`). Das **Kontextbanner** darunter ist grün („Zeigt die Raumgruppe des aktuellen Kristalls.“), wenn Raumgruppe und Aufstellung mit denen Ihres Kristalls übereinstimmen, und sonst bernsteinfarben („Zeige … — nicht der aktuelle Kristall (…).“). Das Durchstöbern ändert Ihren Kristall *nicht*.

![Registerkarte Diagramm](../../../assets/cap-de-auto/FormGroupRelations-tabDiagram.png)

---

## Registerkarte Matrix

Zeigt den Basiswechsel und die Ursprungsverschiebung zwischen der Elternaufstellung und der Kindaufstellung nach der ITA-Konvention: Die neuen Basisvektoren sind $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, und die Koordinaten eines Punktes in der Elternaufstellung sind $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. Die $3\times3$-Matrix $P$ und die Ursprungsverschiebung $\mathbf p$ werden als Brüche ausgegeben.

- Bei einer über **Maximale Untergruppen** gewählten Beziehung werden $P$ und $\mathbf p$ (Eltern → Kind) unter der Beschriftung *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"* gezeigt.
- Bei einer über **Minimale Obergruppen** gewählten Beziehung wird die inverse Transformation, $P^{-1}$ und $-P^{-1}p$, unter der Beschriftung *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"* gezeigt. Sie bezieht sich auf die Achsen der gerade betrachteten Aufstellung (z. B. $P2_1/n$), nicht auf eine Standardaufstellung.
- Die **Anzahl konjugierter Untergruppen** $n$ steht im Baum als `×n` hinter dem Index, wenn $n>1$.
- Eine Generatorentabelle listet jeden Nebenklassenvertreter, markiert als **erhalten** (in $H$ noch vorhanden) oder **verloren** (in $G$ vorhanden, aber nicht in $H$), jeweils mit seinem Seitz-Symbol und dem geometrischen Typ (siehe [A4.1](symbols-and-diagrams.md#symmetrieoperationen-registerkarte-operationen)).
- Konnte der Raumgruppentyp einer Beziehung nicht identifiziert werden, sagt die Registerkarte das und zeigt nur das Punktgruppensymbol.

---

## Registerkarte Bahnaufspaltung

Zeigt, wie sich jede Wyckoff-Lage der *Eltern*gruppe aufspaltet, wenn die Symmetrie auf $H$ erniedrigt wird: eine Zeile pro Elternlage, mit Multiplizität/Buchstabe/Lagesymmetrie der Elterngruppe, der Zahl der Teile, den Kind-Multiplizitäten/-Buchstaben (mit `+` verbunden, wenn es mehr als einen Teil gibt) und den verschiedenen Kind-Lagesymmetrien.

Die Aufspaltung wird bestimmt, indem die Operationen beider Gruppen auf **einen festen, generischen Probenpunkt** jeder Lage angewandt werden. Anders als eine symbolische Wyckoff-Aufspaltungsanalyse (wie in WYCKSPLIT) erkennt sie kein Zusammenfallen, das nur für spezielle Werte von $x,y,z$ eintritt.

Bei einer ***k*- oder isomorphen Beziehung** zeigt die Registerkarte, wie die Bahnen der Ausgangsgruppe beim Wegfall von Gittertranslationen aufspalten. Die Multiplizitäten der Teilbahnen gelten **je konventioneller Zelle der Untergruppe**: Ist deren Volumen $n$-mal so groß wie das der konventionellen Zelle der Ausgangsgruppe, summieren sich die Multiplizitäten der Teilbahnen zum $n$-Fachen der ursprünglichen Multiplizität. Durch den Wegfall von Zentrierungstranslationen allein muss sich die konventionelle Zelle nicht vergrößern.

![Registerkarte Bahnaufspaltung](../../../assets/cap-de-auto/FormGroupRelations-tabOrbit.png)

---

## Registerkarte Domänen & Zwillinge

Wenn ein Kristall von $G$ in eine Untergruppe $H$ übergeht, entspricht jede der $[G:H]$ Nebenklassen von $H$ in $G$ einem möglichen **Domänenzustand**. Die Identitätsnebenklasse ist der Referenzzustand; jede weitere Nebenklasse, vertreten durch je eine „verlorene“ Operation von der Registerkarte Matrix, ist der Domänenzustand, der mit dem Referenzzustand durch diese Operation verknüpft ist.

Bei einer ***t*-Untergruppe** bleibt das Translationsgitter unverändert ($T_G=T_H$), sodass es keine **Antiphasen- (Translations-)Domänen** gibt. Alle $[G:H]$ Domänenzustände sind **Orientierungsdomänen**, und die Registerkarte meldet stets `Antiphase = 1` und `Orientierung = Gesamt`.

Bei einem ***k*- oder isomorphen** Übergang bleibt die Punktgruppe unverändert; es gibt also nur **einen Orientierungszustand**, und die verlorenen Gittertranslationen erzeugen **Antiphasen- (Translations-)Domänen**. Die Registerkarte meldet `Orientierung = 1` und `Antiphase = Gesamt` und listet jede verlorene Translation als Seitz-Symbol mit dem Antiphasenvektor in der Untergruppenzelle auf. Die Grundreflexe der Antiphasendomänen fallen exakt zusammen; nur die Überstrukturreflexe (siehe die Registerkarte **Neue Reflexe**) tragen über eine Antiphasengrenze hinweg einen Phasenunterschied.

Das **Zwillingsgesetz** für ein Paar von Orientierungsdomänen ist der Matrixteil der verlorenen Operation. Auf das direkte oder reziproke Gitter angewandt, bildet er die Gitterorientierung der einen Domäne auf die der anderen ab. Bei einem Übergang in eine *t*-Untergruppe ist diese Operation eine Symmetrieoperation des Gitters der *Eltern*gruppe $G$. Behält die Metrik der niedersymmetrischen Struktur diese Symmetrie bei, fallen die beiden reziproken Gitter zusammen und die Beugungsreflexe überlappen, auch wenn ihre Intensitäten verschieden sein können (*meroedrische* Verzwillingung). Bei einem realen Übergang gilt die Überlappung wegen einer kleinen spontanen Verzerrung oft nur näherungsweise (*pseudomeroedrische* Verzwillingung). Die Registerkarte gibt das gruppentheoretische Zwillingsgesetz unter der Annahme an, dass die Gittersymmetrie der Elterngruppe erhalten bleibt.

Gibt es außer dem Referenzzustand keinen Nebenklassenvertreter, zeigt die Registerkarte `(Einzeldomäne)`.

![Registerkarte Domänen & Zwillinge](../../../assets/cap-de-auto/FormGroupRelations-tabDomains.png)

---

## Registerkarte Neue Reflexe

Listet für einen Übergang in eine *t*-Untergruppe die Reflexe, die in $G$ systematisch ausgelöscht waren (siehe die Registerkarte [Bedingungen](../../2-symmetry-information.md)), in $H$ aber erlaubt sind. Das Drehfeld **Suchfenster** legt die Grenze von $|h|,|k|,|l|$ fest (2 bis 8, standardmäßig 4).

Weil eine *t*-Untergruppe die Elementarzelle nie vergrößert, sind dies **keine** Überstruktur-/Bruchindex-Reflexe. Sie haben ganzzahlige $(h,k,l)$ in der Elternzelle und werden erlaubt, weil eine Gleitspiegelebene oder Schraubenachse verloren geht. Ein hier erscheinender Reflex ist nur symmetrie*erlaubt*; ob er beobachtet wird, hängt vom Strukturfaktor der realen, niedersymmetrischen Struktur ab.

Für eine ***k*- oder isomorphe Beziehung** listet die Registerkarte die neuen Reflexe **indiziert auf die Untergruppenzelle** und klassifiziert jeden in der letzten Spalte:

- **Überstrukturreflexe** erscheinen, weil die Zelle vergrößert wurde. Sie entsprechen *gebrochenen* Elternindizes, die in Klammern gezeigt werden (z. B. `(1/2 0 1)`);
- **freigegebene Reflexe** sind in der Elternzelle ganzzahlig, waren dort aber verboten. Gezeigt wird die aufgehobene Elternregel (auch beim Verlust von Zentrierungstranslationen, z. B. die Bedingung „$h+k+l$ gerade“ einer $I$-zentrierten Elterngruppe).

Reflexe, die in Eltern- und Kindgruppe gleichermaßen erlaubt sind (Grundreflexe), werden nicht aufgeführt. Konnte der Raumgruppentyp des Kindes nicht identifiziert werden, teilt die Registerkarte mit, dass die Vorhersage nicht möglich ist.

---

## Registerkarte Punktgruppen

Diese Registerkarte zeigt das **Hasse-Diagramm der 32 kristallographischen Punktgruppentypen** (geometrische Kristallklassen): welcher Typ als Untergruppe welches anderen auftritt. Jeder Knoten ist ein Punktgruppentyp; die vertikale Achse ist die Gruppenordnung (1 unten, 48 oben, auf logarithmischer Skala), wobei die trigonalen und hexagonalen Punktgruppen links und die kubischen, tetragonalen und orthorhombischen rechts stehen. Die 80 Kanten sind *maximale* Untergruppenbeziehungen, zwischen denen kein dritter Typ liegt.

- Die Punktgruppe der gerade durchstöberten Raumgruppe trägt einen blassblauen Halo und ist standardmäßig der *fokussierte* Typ.
- **Klicken** Sie auf einen Knoten, um ihn zu fokussieren: Seine **Untergruppentypen werden blau hervorgehoben**, seine **Obergruppentypen orange**, und die Zahlen an seinen eigenen Kanten sind der **Index** (das Ordnungsverhältnis). Typen ohne Beziehung bleiben grau. Ein Klick auf leere Fläche setzt den Fokus auf die aktuelle Punktgruppe zurück. Ein Klick ändert die gerade durchstöberte Raumgruppe nicht.
- Die Beschriftung oben zeigt das Hermann–Mauguin- und das Schoenflies-Symbol des fokussierten Typs, die Gruppenordnung $|G|$, wie viele der 230 Raumgruppentypen zu ihm gehören, und die Zahl seiner Untergruppen- und Obergruppentypen.

Ein *t*-Untergruppenschritt im Baum steigt hier genau eine Kante hinab, und sein Raumgruppenindex ist gleich dem Index an der Kante. *k*- und isomorphe Schritte bleiben auf demselben Knoten.

![Registerkarte Punktgruppen](../../../assets/cap-de-auto/FormGroupRelations-tabPointGroups.png)

---

## Registerkarte Elemente & Lagen

Diese Registerkarte zeigt die erhaltenen und verlorenen Operationen der Registerkarte **Matrix** in zwei Abbildungen: links das [Symmetrieelement-Diagramm](symbols-and-diagrams.md#symmetry-element-diagram) der Elterngruppe (Achsen, Ebenen und Inversionszentren), rechts ihr **Allgemeinlage-Diagramm**. In beiden gilt: **Was in $H$ erhalten bleibt, ist schwarz; was verloren geht, ist gelb**, und die Elementarzelle ist blau. Die Projektionsrichtung (⟂ *a*, *b* oder *c*) wird für das Kristallsystem der Elterngruppe automatisch gewählt, und die Kopfzeile nennt die Beziehung, ihre Art und ihren Index sowie die Projektion.

**Links — Symmetrieelemente.**

- Die verloren gehenden Elemente der Elterngruppe werden gelb gezeichnet und die aus den eigenen Operationen von $H$ abgeleiteten Symmetrieelemente schwarz darüber.
- Bleibt ein niedrigeres Symmetrieelement übrig, wird nur dessen Symbol gezeigt: Behält eine 4-zählige Achse nur ihre 2-Zähligkeit, erscheint nur das **schwarze 2-zählige Symbol**. Ein verlorenes Element wird nur dort gelb gezeigt, wo an seiner Position nichts überlebt.

Was gezeichnet wird, hängt davon ab, wie die Zelle der Untergruppe mit der der Elterngruppe zusammenhängt:

- **Gleiche konventionelle Zelle** — *t*-Untergruppen sowie *k*-Untergruppen, die nur Zentrierungsvektoren entfernen ($\det$ der Untergitter-Basis $= 1$). Die Überlagerung ist ein einzelnes Elternzell-Diagramm. (Bei einer Beziehung $I$- oder $F$-zentriert $\to$ primitiv werden die von der Zentrierung erzeugten Schraubenachsen und Gleitspiegelebenen gelb.)
- **Zellvergrößerung in der Ebene** — *k*- oder isomorphe Beziehungen, deren Vergrößerung in der *a*–*b*-Ebene liegt ($a'=n_a a$, $b'=n_b b$, bei unverändertem *c*) in einer orthorhombischen, tetragonalen oder kubischen Elterngruppe. Die vergrößerte Zelle wird (⟂ *c* projiziert) als $n_a\times n_b$-Gitter aus Zellkacheln der Elterngruppe gezeichnet, und **jede Kachel wird unabhängig eingefärbt**. Bei einer Zellverdopplung entlang einer Achse kann zum Beispiel jede zweite Kopie eines Symmetrieelements gelb werden.
- **Andernfalls** (Vergrößerung entlang $c$, schiefwinklige/nicht orthogonale Zelländerungen, hexagonale/trigonale/monokline Elterngruppen) lässt sich die verlorene Symmetrie in einer 2-D-Projektion nicht eindeutig zeichnen, sodass die Registerkarte einen Hinweis auf die Registerkarten **Domänen & Zwillinge** und **Neue Reflexe** zeigt.

**Rechts — Allgemeine Lagen.** Die Punkte, unter $G$ eine einzige Bahn, spalten sich unter $H$ in $[G:H]$ Teilbahnen auf (vergleiche die Registerkarte **Bahnaufspaltung**). Die Teilbahn, die den repräsentativen Punkt enthält, ist **schwarz** gezeichnet; die nicht mehr zu ihm äquivalenten Punkte sind **gelb**. Enthält ein geteilter Kreis (siehe [A4.1](symbols-and-diagrams.md#diagramm-der-allgemeinen-lagen)) verlorene Positionen, sind **die Trennlinie und die zugehörigen Höhenangaben gelb**, und das Komma hat die Farbe der spiegelbildlichen Seite. Die farbliche Kennzeichnung erscheint nur, wenn die konventionelle Zelle unverändert ist; bei einer Zellvergrößerung zeigt das rechte Feld stattdessen einen Hinweis.

Für R-Raumgruppen in der rhomboedrischen Achsenaufstellung (Rho) kann keine der beiden Abbildungen gezeichnet werden, und die Registerkarte zeigt stattdessen einen Hinweis. Beide sind in der hexagonalen Achsenaufstellung (Hex) derselben R-Raumgruppe verfügbar.

![Registerkarte Elemente & Lagen](../../../assets/cap-de-auto/FormGroupRelations-tabElements.png)

---

## Aktuelle Einschränkungen

- **Isomorphe Untergruppen werden bis zu der in der Symbolleiste eingestellten Indexgrenze aufgezählt.** Die Serie setzt sich unbegrenzt fort, daher nennt ein ausgegrauter Hinweis am Zweig die aktuelle Grenze. Für die Gruppierung nach dem affinen Normalisator ist die Vollständigkeit nicht für jede Gruppe bewiesen: Eine Bahn könnte auf mehrere Zeilen aufgeteilt angezeigt werden, verschiedene Bahnen werden aber nie zusammengelegt.
- ***k*-Obergruppen** werden bei der ersten Verwendung im Hintergrund berechnet. Bis sie bereitstehen, zeigt der Baum einen ausgegrauten Knoten *„wird berechnet…“* und das Diagramm den Hinweis *„k: wird berechnet…“*.

---

## Siehe auch

- [2. Symmetrieinformationen](../../2-symmetry-information.md) — der GUI-Leitfaden, den dieser Anhang erläutert.
- [A4.1. Raumgruppensymbole und Symmetriediagramme](symbols-and-diagrams.md) — das Vokabular aus Seitz-Symbolen und geometrischen Typen, das in den Registerkarten Matrix und Domänen & Zwillinge durchgehend verwendet wird.
- [Anhang A4. Symmetrie und Raumgruppen](index.md)
