# Strahl-Wechselwirkung

Die **Strahl-Wechselwirkung** berechnet, wie der ausgewählte Kristall mit einem einfallenden Strahl aus **Röntgenstrahlen, Elektronen oder Neutronen** wechselwirkt: die erlaubten Reflexe und deren Strukturfaktoren, die Abschwächung und den Transport des Strahls, die Atomformfaktoren jedes Elements sowie (bei Röntgenstrahlen) die charakteristischen Fluoreszenzlinien.

![Strahl-Wechselwirkung](../assets/cap-de-auto/FormBeamInteraction.png)

Wählen Sie den einfallenden Strahl am oberen Rand des Fensters und lesen Sie die Ergebnisse auf den Registerkarten **Reflexe**, **Schwächung & Transport**, **Streufaktoren** und **Fluoreszenz** ab. Mit den Registerkarten **Röntgen / Elektron / Neutron** in den Abbildungen unten sehen Sie das Fenster für jeden Strahl.

!!! tip "Festkörperphysikalischer Hintergrund (Anhang A2)"
    Die Bedeutung der Größen auf den Registerkarten und ihre Berechnung werden in **[Anhang A2. Strahl-Wechselwirkung (festkörperphysikalischer Hintergrund)](appendix/a2-beam-interaction/index.md)** erläutert.

!!! note "Röntgendaten und die mitgelieferte xraylib-Bibliothek"
    Die anomale Dispersion $f'/f''$, die Absorptionskanten-Sprünge, die Fluoreszenzausbeuten, $F(q)+S(q)$ und die Photo- / Rayleigh- / Compton-Aufschlüsselung der Massenschwächung werden mit der mitgelieferten Bibliothek **[xraylib](https://github.com/tschoonj/xraylib)** ausgewertet. Ist xraylib nicht verfügbar, verwendet ReciPro seine internen Tabellen (nur Photoabsorptions-Schwächung, nur charakteristische Linienenergien). Nicht verfügbare Werte zeigen **N/A** oder bleiben leer, und die Zeile **Quelle** jeder Tabelle gibt an, welche Daten verwendet wurden.

---

## Tastatur- & Maus-Kurzbefehle

Dieses Fenster hat keine speziellen Tastenkombinationen. <kbd>F1</kbd> öffnet diese Handbuchseite.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Strahl und Wellenlänge

![Wave Length Control](../assets/cap-de-auto/FormBeamInteraction.waveLengthControl.png)

- **Röntgen / Elektron / Neutron** : der Typ des einfallenden Strahls.
- Bei **Röntgen** legt die Wahl des **Element** (Anodenmaterial) und der charakteristischen Linie (Kα usw.) die Wellenlänge dieser Linie fest.
- **Energie** (keV für Röntgenstrahlung und Elektronen, meV für Neutronen) und **Wellenlänge** (Å oder nm) sind gekoppelt; ändern Sie einen Wert, wird der andere aktualisiert.
- **Unit (Å / nm)** schaltet die Längeneinheit um, die für d-Abstände und ähnliche Größen verwendet wird.
- Beim Umschalten des Strahls werden die zuletzt mit ihm verwendeten Einstellungen wiederhergestellt. Die Anfangseinstellungen sind Cu Kα für Röntgenstrahlen, 200 keV für Elektronen und 25,3 meV (thermische Neutronen). Sie werden nach dem Beenden von ReciPro nicht beibehalten.

Die verfügbaren Registerkarten und ihr Inhalt hängen vom Strahl ab:

| Strahl | Reflexe | Schwächung & Transport | Streufaktoren | Fluoreszenz |
|------|------|------|------|------|
| **Röntgen** | Strukturfaktoren inkl. anomaler Dispersion | µ/ρ, µ, Transmission + Absorptionskanten (gegen Energie) | $f(s)$ (Waasmaier–Kirfel oder Temari) oder $F(q)+S(q)$ | charakteristische Linien + EDX-Striche |
| **Elektron** | Elektronen-Strukturfaktoren | σ, MFP, \|dE/ds\|, IMFP, Reichweite (gegen Energie) | Peng / Kirkland / 8-Gaussians / Temari | — (ausgeblendet) |
| **Neutron** | nukleare Strukturfaktoren | Streulängen & Wirkungsquerschnitte (keine Energiekurve) | Streulängen (keine *s*-Abhängigkeit) | — (ausgeblendet) |

---

## Registerkarte Reflexe {#reflections-tab}

Listet die Reflexe des Kristalls mit **Strukturfaktor** und Beugungsintensität auf. Bei Röntgenstrahlung gehen die Terme der **anomalen Dispersion** $f'/f''$ bei der aktuellen Energie in den Strukturfaktor ein. Auch ohne anomale Dispersion können die Phasenunterschiede aufgrund der Atompositionen zu einem Imaginärteil (`F_inv`) ungleich null führen.

=== "X-ray"
    ![Reflexe — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflexe — electron](../assets/cap-de-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflexe — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-reflections.png)

**Optionen**

- **Pulverbeugungsintensitäten (Bragg-Brentano-Optik)** : berechnet die relative Intensität als Pulverbeugungs-Intensität (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, wobei $m$ die Multiplizität, $V$ das Zellvolumen und $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (Lorentz–Polarisations-Faktor) für Röntgenstrahlen bzw. $L = 1/(\sin 2\theta\,\sin\theta)$ (nur Lorentz-Faktor) für Elektronen und Neutronen ist. Reflexe, die der Strahl nicht erreichen kann (d < λ/2, 2θ als ∞ angezeigt), erhalten die Intensität 0. Das Aktivieren schaltet außerdem die nächsten beiden Optionen ein und sperrt sie. Wenn deaktiviert, wird $\lvert F\rvert^2$ angezeigt.
- **Äquivalente Ebenen ausblenden** (standardmäßig an) : fasst kristallographisch äquivalente Ebenen zu einem einzelnen Eintrag zusammen. Die Spalte **Mult.** wird nur angezeigt, solange diese Option aktiv ist.
- **Verbotene Ebenen ausblenden** (standardmäßig an) : schließt Ebenen aus, die nach den Auslöschungsregeln systematisch ausgelöscht sind.
- **d-Wert-Untergrenze >** (Standard 1 Å) : schließt Reflexe mit kleinerem d-Abstand aus (die Längeneinheit folgt der Auswahl unter **Unit**). Der kleinste zulässige Wert ist (a + b + c)/20 der aktuellen Zelle.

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
| **i** | der redundante Miller-Bravais-Index $i=-(h+k)$ (nur angezeigt, wenn im Hauptfenster **Optionen ▸ Miller-Bravais-Index (hkil) verwenden** aktiv ist und der Kristall hexagonal oder trigonal in hexagonalen Achsen ist) |

**Beugungspeak-Diagramm.** Unter der Tabelle werden dieselben Reflexe als Strichmuster gezeichnet, wobei die stärksten Peaks durch ihr *hkl* beschriftet sind.

- Als horizontale Achse stehen **2θ** (Streuwinkel in Grad), **d** (Netzebenenabstand) oder **Q** ($= 4\pi\sin\theta/\lambda$, Betrag des Streuvektors) zur Wahl.
- **Log I** schaltet die Intensitätsachse zwischen linear und logarithmisch um; die logarithmische Skala macht schwache Peaks sichtbar.
- Die **Bereich**-Felder legen den dargestellten horizontalen Bereich und Intensitätsbereich fest.

---

## Registerkarte Schwächung & Transport

Wie tief der Strahl in das Material eindringt und wie er Energie verliert. Zu den Definitionen und Formeln siehe [Anhang A2. Schwächung und Transport](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Schwächung & Transport — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Schwächung & Transport — electron](../assets/cap-de-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Schwächung & Transport — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

Die Optionsfelder wählen die gegen die Photonenenergie (1–60 keV) dargestellte Größe. Die vertikale Linie markiert die aktuelle Energie; liegt diese außerhalb des Bereichs, vermerkt dies der Diagrammtitel, z. B. *(aktuelle 0.5 keV außerhalb des Bereichs)*.

- **µ/ρ** : der **Massenschwächungskoeffizient** (cm²/g), dargestellt als **total** zusammen mit seinen Komponenten **photo**, **Rayleigh** und **Compton**.
- **µ** : der **lineare** Schwächungskoeffizient $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). Die transmittierte Intensität folgt $I = I_0\,e^{-\mu t}$.
- **T %** : die **Transmission** $T = e^{-\mu t}$ in Prozent für die Probendicke **t**, die im Feld **Dicke t** (µm, Standard 100 µm) eingestellt ist; verwenden Sie dies, um eine sinnvolle Probendicke zu beurteilen.

Die Skalartabelle links listet bei der aktuellen Energie auf: **µ/ρ (gesamt)**, **µ (linear)**, **Schwächungslänge** ($1/\mu$), **HVL** (Halbwertsschichtdicke, $\ln 2/\mu$), **Transmission** bei Dicke *t*, **µ_en/ρ** (Massen-Energieabsorptionskoeffizient), **δ** und **β** des komplexen Brechungsindex ($n = 1-\delta+i\beta$), den Grenzwinkel **θc (kritisch)** für Totalreflexion an der Außenfläche sowie den Realteil der Streulängendichte **Röntgen-SLD (Re)**. Die untere Tabelle listet für jedes Element die Energien der Absorptionskanten (**Kante**) **K** und **L3** sowie deren Sprungverhältnisse (**Sprung**) auf.

### Electron

Die Optionsfelder wählen die gegen die Strahlenergie dargestellte Größe (1–50 keV; die Anfangsansicht zeigt 0–20 keV). Eine Energie außerhalb dieses Bereichs wird im Diagrammtitel vermerkt, z. B. *(aktuelle 200 keV außerhalb des Bereichs)*.

- **Alle (normiert)** : überlagert den elastischen Streuquerschnitt, die elastische mittlere freie Weglänge und das Bremsvermögen, jeweils auf ihr eigenes Maximum skaliert.
- **σ elastisch (nm²)** : elastischer Streuquerschnitt — wie wahrscheinlich ein einzelnes Atom das Elektron elastisch streut.
- **Elastische MFP (nm)** : elastische mittlere freie Weglänge — die durchschnittliche Strecke zwischen elastischen Streuereignissen.
- **|dE/ds| (keV/nm)** : Betrag des Bremsvermögens — der Energieverlust pro Nanometer Weg.
- **IMFP (nm)** : inelastische mittlere freie Weglänge — die durchschnittliche Strecke zwischen inelastischen Streuereignissen.
- **Reichweite CSDA (µm)** – die Weglänge bis hinab zu 0,2 keV in der Näherung kontinuierlicher Abbremsung.

Die Skalartabelle listet diese Werte bei der aktuellen Energie auf, zusammen mit der Wellenlänge **λ (Elektron)**, der Plasmaenergie **Plasma-E** und der mittleren Anregungsenergie **J**, dem mittleren **Z, A** und der Kanaya–Okayama-**Reichweite** (einer Schätzung der Eindringtiefe). Die Tabelle pro Element gibt für jedes Element den Atomanteil und den elastischen Streuquerschnitt σ an. Die elastischen Streuquerschnitte verwenden die **NIST Mott**-Daten (50 eV–36 keV) und greifen oberhalb von 36 keV auf **screened Rutherford** zurück.

### Neutron

Für Neutronen zeigt diese Registerkarte nur Tabellen. Die Skalartabelle listet die mittlere kohärente Streulänge **b̄ (kohärent)**, die **Kohärente SLD**, die mittleren Wirkungsquerschnitte für kohärente und inkohärente Streuung sowie für Absorption und den mittleren Gesamtwirkungsquerschnitt (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), den makroskopischen Gesamtwirkungsquerschnitt **Σ_total (makroskopisch)** und die zugehörige **Schwächungslänge (1/Σ)** auf. Der Absorptionsquerschnitt wird mit dem 1/v-Gesetz bei der aktuellen Wellenlänge abgeschätzt. Enthält die Probe Cd, Sm, Eu oder Gd, kennzeichnet ihn ein Sternchen. Bei diesen Elementen kann Resonanzabsorption die Näherung unzuverlässig machen. Die Tabelle pro Element listet **b_coh**, **σ_coh** und den Atomanteil auf.

---

## Registerkarte Streufaktoren {#scattering-factors-tab}

Der Atomformfaktor jedes beteiligten Elements, dargestellt gegen $s = \sin\theta/\lambda$ (Å⁻¹) in einer eigenen Farbe. Ziehen Sie die **vertikale Cursorlinie**, um die Werte jedes Elements an dieser Position in der Tabelle links abzulesen.

=== "X-ray"
    ![Streufaktoren — X-ray](../assets/cap-de-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Streufaktoren — electron](../assets/cap-de-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Streufaktoren — neutron](../assets/cap-de-auto/FormBeamInteraction-neutron-scattering.png)

- **Röntgen** bietet zwei **Modell**-Modi: **f(s)**, den konventionellen Röntgen-Atomformfaktor (in Elektroneneinheiten), und **F(q)+S(q)**, den Rayleigh-**kohärenten** Formfaktor $F(q)$ zusammen mit der Compton-**inkohärenten** Streufunktion $S(q)$ (aus xraylib). Für **f(s)** kann die Quelle **Waasmaier–Kirfel** (Standard; neutrale Atome Z = 1–98 und einige Ionen) oder **Temari** sein. Die Tabelle listet außerdem die Quelle von f(s) (Spalte **Modell**) und die anomalen Dispersionsterme **f'(E)** und **f''(E)** bei der aktuellen Energie auf.
- **Elektron** bietet vier Quellen: **Peng**, **Kirkland**, **8-Gaussians** und **Temari**. Die Tabelle zeigt $f_e(s)$ (nm) und welches **Modell** ihn erzeugt hat. Nur **Peng** hat Parameter für Ionen. Zu den Unterschieden zwischen den Modellen siehe [Anhang A2. Atomformfaktoren](appendix/a2-beam-interaction/scattering-factor.md).
- **Neutron**-Streulängen hängen nicht von $s$ ab, daher wird keine Kurve gezeichnet; die Tabelle listet für jedes Element die kohärente Streulänge **b_coh** und dessen kohärente / inkohärente Wirkungsquerschnitte auf.
- **Temari** ist eine mit einer vollständigen Dirac-SCF-Rechnung berechnete Tabelle (Temari dataset-factors v2.0.0, CC-BY-4.0). Sie deckt **nur neutrale Atome Z = 1–86** ab.
- Hat die gewählte Quelle für ein Element oder Ion keine Daten, entfällt die Kurve, und die Tabellenzelle bleibt leer.
- **Auslenkung (B)** multipliziert jeden Faktor mit der thermischen Dämpfung $e^{-B s^2}$ unter Verwendung des isotropen Auslenkungsparameters jedes Atoms.

---

## Registerkarte Fluoreszenz {#fluorescence-tab}

Die charakteristische **Fluoreszenz**-Emission der Probe (nur bei Röntgenstrahl).

![Fluoreszenz (X-ray)](../assets/cap-de-auto/FormBeamInteraction-xray-fluorescence.png)

Das Diagramm **EDX-Emissionslinien (Referenzliste; Anregung nicht berücksichtigt)** zeichnet die charakteristischen Linien (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) jedes Elements als Striche bei ihren Photonenenergien, wobei die Höhe proportional zu Atomanteil × Verzweigungsverhältnis der Strahlungsübergänge × Fluoreszenzausbeute ist. Anregungsquerschnitt und Detektoreffizienz werden nicht modelliert, daher muss die „stärkste Linie“ in einem gemessenen Spektrum nicht die stärkste sein.

Die untere Tabelle listet pro Linie das Element, den Liniennamen, die Energie **E keV**, die relative Intensität **Rel.I** (der Anteil dieser Linie an den Strahlungsübergängen, die eine Leerstelle in ihrer Schale füllen, in %) und die Fluoreszenzausbeute **ω** auf. Die Skalartabelle gibt die K-Schalen-Ausbeute **ω_K** jedes Elements, die **stärkste Linie (Anregung ignoriert)** und die **Quelle** der Werte an: *xraylib (E, I, ω)*, wenn alle aus xraylib stammen, oder *internal (E only)* bei Linienenergien aus der internen Tabelle.

---

## In die Zwischenablage kopieren

Auf der Registerkarte **Reflexe** klicken Sie auf **Kopieren**. Auf den anderen Registerkarten klicken Sie mit der rechten Maustaste auf die Tabelle und wählen **Tabelle kopieren**. Die Tabelle wird als Text kopiert und lässt sich in eine Tabellenkalkulation einfügen.

---

## Siehe auch

- [Kristalldatenbank](1-crystal-database.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Anhang A2. Strahl-Wechselwirkung (festkörperphysikalischer Hintergrund)](appendix/a2-beam-interaction/index.md)
