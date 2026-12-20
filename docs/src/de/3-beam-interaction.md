# Strahl-Wechselwirkung

Die **Strahl-Wechselwirkung** beschreibt, wie der ausgewählte Kristall mit einem einfallenden Strahl aus **Röntgenstrahlen, Elektronen oder Neutronen** wechselwirkt. Für eine gewählte Strahlung berechnet sie die erlaubten Reflexe und deren Strukturfaktoren, die Abschwächung und den Transport des Strahls durch das Material, die Atomformfaktoren jedes Elements sowie (bei Röntgenstrahlen) die charakteristischen Fluoreszenzlinien. Ein Umschalten des Strahlungstyps oben berechnet alles neu, sodass derselbe Kristall über Beugungs- und Spektroskopietechniken hinweg verglichen werden kann.

![Strahl-Wechselwirkung](../assets/cap-de-auto/FormBeamInteraction.png)

Der einfallende Strahl wird im Band am oberen Rand des Fensters ausgewählt; die vier Registerkarten darunter — **Reflexe**, **Schwächung & Transport**, **Streufaktoren** und **Fluoreszenz** — zeigen die verschiedenen Aspekte der Wechselwirkung. Jeder Registerkarten-Abschnitt unten zeigt die Registerkarte unter den Strahlen **Röntgen / Elektron / Neutron** (verwenden Sie die Registerkarten in jeder Abbildung); der Inhalt ändert sich deutlich mit dem Strahl.

!!! tip "Festkörperphysikalischer Hintergrund (Anhang A2)"
    Die Streuung und Festkörperphysik hinter diesen vier Registerkarten — Atomformfaktoren, der Strukturfaktor, die Strahlabschwächung und der Transport sowie die Fluoreszenz — werden in **[Anhang A2. Strahl-Wechselwirkung (festkörperphysikalischer Hintergrund)](appendix/a2-beam-interaction/index.md)** erläutert.

!!! note "Röntgendaten und die mitgelieferte xraylib-Bibliothek"
    Viele der Röntgengrößen (anomale Dispersion $f'/f''$, die $F(q)+S(q)$-Streuaufteilung, die Photo- / Rayleigh- / Compton-Aufschlüsselung der Massenschwächung, Absorptionskanten-Sprünge und Fluoreszenzausbeuten) werden mit der mitgelieferten Bibliothek **[xraylib](https://github.com/tschoonj/xraylib)** ausgewertet. Ist xraylib nicht verfügbar, greift ReciPro auf seine internen Tabellen zurück (nur Photoabsorptions-Schwächung, nur charakteristische Linienenergien), und die betroffenen Zellen zeigen **N/A** oder bleiben leer. Die Zeile **Quelle** jeder Tabelle gibt an, welcher Datensatz verwendet wurde.

---

## Tastatur- & Maus-Kurzbefehle

Dieses Fenster hat keine speziellen Tastenkombinationen. <kbd>F1</kbd> öffnet diese Handbuchseite. Auf der Registerkarte **Streufaktoren** kann die vertikale Cursorlinie **gezogen** werden, um den Streufaktor jedes Elements an dieser Position abzulesen. Zum Kopieren einer Tabelle klicken Sie auf der Registerkarte **Reflexe** auf **Kopieren**. Auf den anderen Registerkarten klicken Sie mit der rechten Maustaste auf die Tabelle und wählen **Tabelle kopieren**.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Strahl und Wellenlänge

Das obere Band ist ein **Wave Length Control**, das mit den anderen Simulatoren geteilt wird.

![Wave Length Control](../assets/cap-de-auto/FormBeamInteraction.waveLengthControl.png)

- **Röntgen / Elektron / Neutron** : Die Atomformfaktoren und die Wechselwirkungsphysik unterscheiden sich je nach Typ des einfallenden Strahls, daher werden sie hier umgeschaltet.
- Bei **Röntgen** legt die Wahl des **Element** (Anodenmaterial) und der charakteristischen Linie (Kα usw.) automatisch die Wellenlänge dieser charakteristischen Röntgenstrahlung fest.
- **Energie** (keV für Röntgenstrahlung und Elektronen, meV für Neutronen) und **Wellenlänge** (Å oder nm) sind gekoppelt. Ändern Sie einen Wert, wird der andere aktualisiert. Die Wahl einer charakteristischen Röntgenlinie legt beide Werte fest. In der Tabelle **Reflexe** wird 2θ aus der Wellenlänge berechnet.
- **Unit (Å / nm)** schaltet die Längeneinheit um, die für d-Abstände und ähnliche Größen verwendet wird.
- Beim Umschalten der Quelle wird die zuletzt mit dieser Quelle verwendete Energie wiederhergestellt (bei Röntgenstrahlen auch Element und Linie). Eine noch nicht verwendete Quelle beginnt bei Cu Kα für Röntgenstrahlen, 200 keV für Elektronen und 25,3 meV (thermische Neutronen). Diese Werte werden nach dem Beenden von ReciPro nicht beibehalten. <!-- 261106Cl 作者の決定 J18 -->

Der gewählte Strahl entscheidet auch, welche Registerkarten und Kurven sinnvoll sind:

| Strahl | Reflexe | Schwächung & Transport | Streufaktoren | Fluoreszenz |
|------|------|------|------|------|
| **Röntgen** | Strukturfaktoren inkl. anomaler Dispersion | µ/ρ, µ, Transmission + Absorptionskanten (gegen Energie) | $f(s)$ (Waasmaier–Kirfel oder Temari) oder $F(q)+S(q)$ | charakteristische Linien + EDX-Striche |
| **Elektron** | Elektronen-Strukturfaktoren | σ, MFP, \|dE/ds\|, IMFP, Reichweite (gegen Energie) | Peng / Kirkland / 8-Gaussians / Temari | — (ausgeblendet) |
| **Neutron** | nukleare Strukturfaktoren | Streulängen & Wirkungsquerschnitte (keine Energiekurve) | Streulängen (keine *s*-Abhängigkeit) | — (ausgeblendet) |

Die Registerkarte **Fluoreszenz** gilt nur für Röntgenstrahlen und verschwindet bei Elektronen- und Neutronenstrahlen. Bei Neutronen werden die energieabhängigen Diagramme in **Schwächung & Transport** und **Streufaktoren** durch Elementtabellen ersetzt. Der Absorptionsquerschnitt wird für die gewählte Wellenlänge abgeschätzt.

---

## Registerkarte Reflexe {#reflections-tab}

Listet die erlaubten Reflexe des Kristalls mit **Strukturfaktor** und Beugungsintensität auf. Bei Röntgenstrahlung gehen die Terme der **anomalen Dispersion** $f'/f''$ bei der aktuellen Energie in den Strukturfaktor ein. Auch ohne anomale Dispersion können die Phasenunterschiede aufgrund der Atompositionen zu einem Imaginärteil (`F_inv`) ungleich null führen. Ein Wechsel der Strahlungsart kann Strukturfaktoren, Intensitäten, relative Intensitäten und 2θ-Werte ändern.

=== "X-ray"
    ![Reflexe — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflexe — electron](../assets/cap-de-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflexe — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-reflections.png)

**Optionen**

- **Pulverbeugungsintensitäten (Bragg-Brentano-Optik)** : berechnet die relative Intensität als Pulverbeugungs-Intensität (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, wobei $m$ die Multiplizität, $V$ das Zellvolumen und $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (Lorentz–Polarisations-Faktor) für Röntgenstrahlen bzw. $L = 1/(\sin 2\theta\,\sin\theta)$ (nur Lorentz-Faktor, ohne Polarisationsterm) für Elektronen und Neutronen ist. Reflexe, die der Strahl nicht erreichen kann (d < λ/2, 2θ als ∞ angezeigt), erhalten die Intensität 0. <!-- 261105Cl 監査: J25 届かない反射の BB 強度は 0 --> Wenn deaktiviert, wird die Strukturfaktor-Intensität $\lvert F\rvert^2$ angezeigt. Das Aktivieren erzwingt zudem *Äquivalente Ebenen ausblenden* und *Verbotene Ebenen ausblenden* und graut beide aus.
- **Äquivalente Ebenen ausblenden** (standardmäßig an) : fasst kristallographisch äquivalente Ebenen zu einem einzelnen Eintrag zusammen. Die Spalte **Mult.** wird nur angezeigt, solange diese Option aktiv ist.
- **Verbotene Ebenen ausblenden** (standardmäßig an) : schließt Ebenen aus, die nach den Auslöschungsregeln systematisch ausgelöscht sind. Ist die Option deaktiviert, zeigt eine Spalte **Bedingung** die Reflexionsbedingung(en), die die jeweilige ausgelöschte Ebene verbieten.
- **d-Wert-Untergrenze >** (Standard 1 Å) : schließt Reflexe mit einem d-Abstand kleiner als dieser Wert aus (die Längeneinheit folgt der Auswahl unter **Unit**). Der kleinste zulässige Wert ist (a + b + c)/20 der aktuellen Zelle, in derselben Einheit. <!-- 261105Cl 監査: J8 numericBoxCutoffD.Minimum を表示単位に合わせた -->

Jede Zeile ist ein Reflex (oder eine Gruppe symmetrieäquivalenter Ebenen):

| Spalte | Bedeutung |
|------|------|
| **h, k, l** | Miller-Indizes |
| **Mult.** | Multiplizität (Anzahl symmetrieäquivalenter Ebenen) |
| **d (Å)** | Netzebenenabstand |
| **q (2π/d)** | Betrag des Streuvektors |
| **2θ (°)** | Beugungswinkel für die gewählte Wellenlänge |
| **F_real** | Realteil des Strukturfaktors |
| **F_inv** | Imaginärteil des Strukturfaktors |
| **\|F\|** | Strukturfaktor-Amplitude ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | Strukturfaktor-Intensität ($\lvert F\rvert^2$) |
| **Rel. Int. (%)** | relative Intensität, wobei der stärkste Reflex auf 100 gesetzt ist |
| **Bedingung** | Reflexionsbedingungen, die der Reflex nicht erfüllt (nur angezeigt, wenn *Verbotene Ebenen ausblenden* deaktiviert ist) |
| **i** | der redundante Miller-Bravais-Index $i=-(h+k)$ (nur angezeigt, wenn im Hauptfenster **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist und der Kristall hexagonale Achsen verwendet — hexagonal oder trigonal, nicht in rhomboedrischer Achsenaufstellung); **Kopieren** schreibt ihn so, wie er angezeigt wird <!-- 261105Cl 監査: J9 i 列は表示している値をコピー --> |

**Beugungspeak-Diagramm.** Unter der Tabelle werden dieselben Reflexe als Strichmuster gezeichnet, wobei die stärksten Peaks durch ihr *hkl* beschriftet sind.

- Die Auswahl der horizontalen Achse wählt zwischen **2θ** (Streuwinkel in Grad), **d** (Netzebenenabstand) und **Q** ($= 4\pi\sin\theta/\lambda$, Betrag des Streuvektors, entsprechend einem Impulsübertrag vom Betrag ℏQ). Die drei Optionen beschreiben dieselben Reflexe; nur die horizontale Skala ändert sich.
- **Log I** schaltet die Intensitätsachse zwischen linear und logarithmisch um. Beugungsintensitäten erstrecken sich über viele Größenordnungen, daher dehnt eine logarithmische Skala den unteren Bereich, um die schwachen Peaks sichtbar zu machen, die eine lineare Skala gegen die Grundlinie abflacht.
- Die **Bereich**-Felder legen den dargestellten horizontalen Bereich und Intensitätsbereich fest.

---

## Registerkarte Schwächung & Transport

Wie tief der Strahl in das Material eindringt und wie er Energie verliert. Der Inhalt hängt vom Strahl ab.

=== "X-ray"
    ![Schwächung & Transport — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Schwächung & Transport — electron](../assets/cap-de-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Schwächung & Transport — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Die Optionsfelder wählen den dargestellten Koeffizienten gegen die Photonenenergie (berechnet über 1–60 keV auf einer linearen Energieachse; die vertikale Achse ist für µ/ρ und µ logarithmisch und für T % linear; liegt die aktuelle Energie außerhalb dieses Bereichs, vermerkt dies der Diagrammtitel, z. B. *(aktuelle 0.5 keV außerhalb des Bereichs)*): <!-- 261106Cl 作者の決定 J5 -->

- **µ/ρ** — der **Massenschwächungskoeffizient** (cm²/g) ist der lineare Schwächungskoeffizient geteilt durch die Dichte. Diesen Wert finden Sie in Referenztabellen. Das Diagramm zeigt den **total**-Wert zusammen mit seinen Komponenten **photo**, **Rayleigh** und **Compton**.
- **µ** — der **lineare** Schwächungskoeffizient $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹) beschreibt die exponentielle Abschwächung mit der im Material zurückgelegten Strecke. Die transmittierte Intensität folgt $I = I_0\,e^{-\mu t}$, und $1/\mu$ ist die Strecke, über die die Intensität auf etwa 37 % (1/e) abfällt.
- **T %** — die **Transmission** $T = e^{-\mu t}$ in Prozent für die Probendicke **t**, die im Feld **Dicke t** (µm, Standard 100 µm) eingestellt ist. 100 % = durchlässig, 0 % = vollständig blockiert; verwenden Sie dies, um eine sinnvolle Probendicke bei der aktuellen Energie zu beurteilen.

Die vertikale Linie markiert die aktuelle Energie. Die Skalartabelle links listet bei der aktuellen Energie auf: **µ/ρ (gesamt)**, **µ (linear)**, **Schwächungslänge** ($1/\mu$), **HVL** (Halbwertsschichtdicke, $\ln 2/\mu$), **Transmission** bei Dicke *t*, **µ_en/ρ** (Massen-Energieabsorptionskoeffizient), die Abweichung **δ** des Realteils des Röntgenbrechungsindex von eins und seinen Imaginärteil **β** ($n = 1-\delta+i\beta$), den Grenzwinkel **θc (kritisch)** für Totalreflexion an der Außenfläche sowie den Realteil der Streulängendichte **Röntgen-SLD (Re)**. Die untere Tabelle listet für jedes Element die Energien der Absorptionskanten (**Kante**) **K** und **L3** sowie deren Sprungverhältnisse (**Sprung**) auf.

### Electron

Die Größenauswahl bestimmt, was gegen die Strahlenergie dargestellt wird (berechnet über 1–50 keV; die Anfangsansicht zeigt 0–20 keV; eine Energie außerhalb dieses Bereichs wird im Diagrammtitel vermerkt, z. B. *(aktuelle 200 keV außerhalb des Bereichs)*): <!-- 261106Cl 作者の決定 J5 -->

- **Alle (normiert)** — überlagert die drei untenstehenden Kurven, jeweils auf ihr eigenes Maximum neu skaliert, sodass die Formen in einem Diagramm verglichen werden können (Absolutwerte aus der Tabelle ablesen).
- **σ elastisch (nm²)** — elastischer Streuquerschnitt: wie wahrscheinlich ein einzelnes Atom das Elektron ablenkt.
- **Elastische MFP (nm)** — mittlere freie Weglänge: die durchschnittliche Strecke, die das Elektron zwischen elastischen Streuereignissen zurücklegt.
- **|dE/ds| (keV/nm)** — Betrag des Bremsvermögens: die Energie, die das Elektron pro Nanometer Weg verliert.
- **IMFP (nm)** — inelastische mittlere freie Weglänge: die durchschnittliche Strecke zwischen energieverlierenden Stößen.
- **Reichweite CSDA (µm)** – geschätzte Weglänge in der Näherung kontinuierlicher Abbremsung. ReciPro integriert bis zu einer Restenergie von 0,2 keV.

Die Skalartabelle listet die Elektronenwellenlänge **λ (Elektron)**, **σ elastisch**, **Elastische MFP**, **|dE/ds| (Verlust)**, **IMFP**, die Plasmaenergie **Plasma-E** und die mittlere Anregungsenergie **J**, zwei **Reichweiten** der Elektronen (die Kanaya–Okayama-Eindringtiefe-Schätzung und die CSDA-integrierte Weglänge) sowie das mittlere **Z, A** auf. Die Tabelle pro Element gibt für jedes Element den Atomanteil und den elastischen Streuquerschnitt σ an. Die elastischen Streuquerschnitte verwenden die **NIST Mott**-Daten (50 eV–36 keV) und greifen oberhalb von 36 keV auf **screened Rutherford** zurück.

### Neutron

Für Neutronen zeigt diese Registerkarte nur Tabellen. Die Skalartabelle listet die mittlere kohärente Streulänge **b̄ (kohärent)**, die **Kohärente SLD**, die mittleren Wirkungsquerschnitte für kohärente und inkohärente Streuung sowie für Absorption und den mittleren Gesamtwirkungsquerschnitt (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), den makroskopischen Gesamtwirkungsquerschnitt **Σ_total (makroskopisch)** und die zugehörige **Schwächungslänge (1/Σ)** auf. Der Absorptionsquerschnitt wird mit dem 1/v-Gesetz bei der aktuellen Wellenlänge abgeschätzt. Enthält die Probe Cd, Sm, Eu oder Gd, kennzeichnet ein Sternchen den mittleren Absorptionsquerschnitt. Bei diesen Elementen kann Resonanzabsorption die Näherung unzuverlässig machen. Die Tabelle pro Element listet **b_coh**, **σ_coh** und den Atomanteil auf.

---

## Registerkarte Streufaktoren {#scattering-factors-tab}

Der Atomformfaktor jedes beteiligten Elements, dargestellt gegen $s = \sin\theta/\lambda$ (Å⁻¹). Jedes Element wird in seiner eigenen Farbe gezeichnet, und die **vertikale Cursorlinie** kann gezogen werden, um den Streufaktor jedes Elements an dieser Position in die Tabelle links abzulesen.

=== "X-ray"
    ![Streufaktoren — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Streufaktoren — electron](../assets/cap-de-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Streufaktoren — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-scattering.png)

- **Röntgen** bietet zwei **Modell**-Modi: **f(s)** stellt den konventionellen Röntgen-Atomformfaktor dar (in Elektroneneinheiten); **F(q)+S(q)** stellt den Rayleigh-**kohärenten** Formfaktor $F(q)$ zusammen mit der Compton-**inkohärenten** Streufunktion $S(q)$ dar (aus xraylib). Die Tabelle listet außerdem die anomalen Dispersionsterme **f'(E)** und **f''(E)** bei der aktuellen Energie auf sowie eine Spalte **Modell**, die angibt, aus welcher Quelle die Spalte f(s) stammt. Ist **f(s)** gewählt, erscheint eine zweite Reihe von Optionsfeldern, die bestimmt, **woher die Kurve stammt** — **Waasmaier–Kirfel** (die voreingestellte Anpassung, die auch Ionen über Z = 1–98 abdeckt) oder **Temari**. Während **F(q)+S(q)** angezeigt wird, ist sie ausgegraut, da diese beiden Kurven aus xraylib stammen und keine Quellenwahl haben.
- **Elektron** bietet vier Quellen für den Elektronen-Streufaktor: **Peng**, **Kirkland**, **8-Gaussians** und **Temari**. Die Tabelle zeigt $f_e(s)$ (nm) und welches **Modell** ihn erzeugt hat. **Kirkland** und **8-Gaussians** haben keine Parameter für Ionen; für Ionen entfallen daher ihre Kurven, und ihre Tabellenzellen bleiben leer (**Peng** liefert Werte für Ionen). <!-- 261106Cl 作者の決定 J12 -->
- **Neutron**-Streulängen hängen nicht von $s$ ab, daher wird keine Kurve gezeichnet; die Tabelle listet für jedes Element die kohärente Streulänge **b_coh** und dessen kohärente / inkohärente Wirkungsquerschnitte auf.
- **Temari** ist keine Anpassung, sondern eine berechnete Tabelle (Temari dataset-factors v2.0.0, CC-BY-4.0, aus einer vollständigen Dirac-SCF-Rechnung). Sie deckt **nur neutrale Atome Z = 1–86** ab: Ionen und Z = 87–98 haben keinen Eintrag, ihre Kurven entfallen und ihre Tabellenzellen bleiben leer, statt mit Werten neutraler Atome gefüllt zu werden.
- **Auslenkung (B)** multipliziert jeden Faktor mit der thermischen Dämpfung $e^{-B s^2}$ unter Verwendung des isotropen Auslenkungsparameters jedes Atoms.

---

## Registerkarte Fluoreszenz {#fluorescence-tab}

Für einen Röntgenstrahl die charakteristische **Fluoreszenz**-Emission der Probe. (Diese Registerkarte ist bei Elektronen- und Neutronenstrahlen ausgeblendet.)

![Fluoreszenz (X-ray)](../assets/cap-de-auto/FormBeamInteraction-xray-fluorescence.png)

Das Diagramm **EDX-Emissionslinien (Referenzliste; Anregung nicht berücksichtigt)** zeichnet die charakteristischen Linien (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) jedes Elements als Striche bei ihren Photonenenergien, wobei die Höhe proportional zu Atomanteil × Verzweigungsverhältnis der Strahlungsübergänge × Fluoreszenzausbeute ist (eine qualitative Vorschau im EDX-Stil und eine Referenzliste: Anregungsquerschnitt und Detektoreffizienz werden nicht modelliert, daher muss die „stärkste Linie“ in einem gemessenen Spektrum nicht die stärkste sein). <!-- 261106Cl 作者の決定 J6 --> Die untere Tabelle listet pro Linie das Element, den Liniennamen, die Energie **E keV**, die relative Intensität **Rel.I** (der Anteil dieser Linie an den Strahlungsübergängen, die eine Leerstelle in ihrer Schale füllen, in %) und die Fluoreszenzausbeute **ω** auf. Die Skalartabelle gibt die K-Schalen-Ausbeute **ω_K** jedes Elements, die **stärkste Linie (Anregung ignoriert)** im Spektrum und die **Quelle** der Werte an: *xraylib (E, I, ω)*, wenn xraylib verfügbar ist (Linienenergien, relative Intensitäten und Ausbeuten stammen dann alle aus xraylib), andernfalls *internal (E only)*. <!-- 261105Cl 監査: FormBeamInteraction.cs (Rel.I = LineRadRate × 100、出典の行, Controls c6d62ed) -->

---

## In die Zwischenablage kopieren

Auf der Registerkarte **Reflexe** klicken Sie auf **Kopieren**. Auf den anderen Registerkarten klicken Sie mit der rechten Maustaste auf die Tabelle und wählen **Tabelle kopieren**. In beiden Fällen gelangt die Tabelle als Text in die Zwischenablage und lässt sich in eine Tabellenkalkulation wie Excel einfügen.

---

## Siehe auch

- [Kristalldatenbank](1-crystal-database.md) — Definition des Kristalls, dessen Wechselwirkung berechnet wird.
- [Beugungssimulator](7-diffraction-simulator/index.md) — Simulation von Beugungsmustern anhand der Strukturfaktoren.
- [Anhang A2. Strahl-Wechselwirkung (festkörperphysikalischer Hintergrund)](appendix/a2-beam-interaction/index.md) — die Streuung und Festkörperphysik hinter jeder Registerkarte.
