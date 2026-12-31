# Abschwächung & Transport

Auf dieser Seite geht es darum, was mit dem Strahl **als Ganzes** geschieht, während er den Festkörper durchläuft – wie schnell er abgeschwächt wird, wie tief er eindringt und (bei Elektronen) wie er abgebremst wird.

=== "X-ray"
    ![Schwächung & Transport — X-ray](../../../assets/cap-de-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Schwächung & Transport — electron](../../../assets/cap-de-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Schwächung & Transport — neutron](../../../assets/cap-de-auto/FormBeamInteraction-neutron-attenuations.png)

---

## Röntgenstrahlen — Absorption und Brechung

### Beer–Lambert-Abschwächung

Ein monochromatischer Röntgenstrahl wird mit der Weglänge exponentiell entfernt:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : der **Massenabschwächungskoeffizient** (cm²/g) — die tabellierte, dichteunabhängige Größe.
- $\mu$ : der **lineare Abschwächungskoeffizient** (cm⁻¹) bei der tatsächlichen Dichte $\rho$ des Materials.
- $1/\mu$ : die **Abschwächungslänge** (Intensität fällt auf $1/e$).
- $\text{HVL} = \ln 2/\mu$ : die **Halbwertsschicht**.
- $T = e^{-\mu t}$ : die Transmission für eine Probe der Dicke $t$.

### Woraus sich $\mu/\rho$ zusammensetzt

Die gesamte Massenabschwächung ist die Summe dreier Prozesse, die in der Registerkarte getrennt dargestellt werden:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

Bei einer Verbindung ist der Massenschwächungskoeffizient die mit den Massenanteilen gewichtete Summe der Elementwerte. Der lineare Schwächungskoeffizient ergibt sich als Summe der mit den jeweiligen Teilchendichten gewichteten atomaren Wirkungsquerschnitte.

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

mit $w_i$ den Massenanteilen und $n_i$ den Teilchendichten. Die drei Komponenten sind:

- **Photoabsorption** $\tau$ — ein Photon wird absorbiert und schlägt ein gebundenes Elektron heraus. Sie dominiert bei niedriger Energie und fällt zwischen den Kanten ungefähr wie $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ ab. Wird ein Elektron einer inneren Schale herausgeschlagen, kann [Fluoreszenz](fluorescence.md) entstehen.
- **Rayleigh-Streuung (kohärent)** : elastische Streuung an gebundenen Elektronen, verknüpft mit dem kohärenten Formfaktor $F(q)$.
- **Compton-Streuung (inkohärent)** : inelastische Streuung an schwach gebundenen Elektronen, verknüpft mit der inkohärenten Funktion $S(q)$; ihr Anteil an der Schwächung wächst mit der Photonenenergie. Das gestreute Photon wird in der Wellenlänge verschoben um

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

Die **Absorptionskanten** sind die steilen Anstiege von $\tau$, wenn die Photonenenergie die Bindungsenergie einer Schale ($K$, $L_3$, …) überschreitet. Das **Sprungverhältnis** ist der Faktor, um den $\mu/\rho$ über die Kante hinweg ansteigt. Der **Massenenergie-Absorptionskoeffizient** $\mu_\text{en}/\rho$ ist der Teil von $\mu/\rho$, der Energie lokal deponiert (unter Ausschluss der von gestreuten und fluoreszenten Photonen weggetragenen Energie).

### Brechung, kritischer Winkel und SLD

Der Röntgenbrechungsindex eines Festkörpers ist **etwas kleiner als 1** und wird geschrieben als

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

wobei $n_i$ die Teilchendichte des Elements $i$ und $r_e$ der klassische Elektronenradius ist. $\mu_\text{abs}$ ist der absorptive Anteil der Abschwächung (an $f''$ gekoppelt); er muss nicht gleich dem gesamten $\mu$ oben sein, das auch Rayleigh- und Compton-Streuung enthält. Für $\delta>0$ tritt bei streifendem Einfall unterhalb des kleinen **Grenzwinkels** $\alpha_c$ **äußere Totalreflexion** der Röntgenstrahlung auf.

$$\alpha_c \simeq \sqrt{2\delta}.$$

Absorption senkt die Reflektivität unter 1. Knapp oberhalb einer Absorptionskante kann $\delta$ negativ werden; dann gibt es keinen Grenzwinkel, und ReciPro gibt auch keinen aus. Der Realteil der **Streulängendichte**, $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$, legt $\delta$ fest und ist das Röntgenanalogon der in der Reflektometrie verwendeten Neutronen-SLD. Der Grenzwinkel $\alpha_c$ ist in der Tabelle der Registerkarte als **θc (kritisch)** aufgeführt.

---

## Elektronen — Streuung, Abbremsung und Reichweite

Ein schnelles Elektron in einem Festkörper **streut** (ändert die Richtung) und **verliert** zugleich kontinuierlich Energie.

### Elastische Streuung und mittlere freie Weglänge

Der elastische Wirkungsquerschnitt $\sigma_\text{el}$ misst, wie leicht ein einzelnes Atom das Elektron elastisch streut. ReciPro verwendet für **50 eV – 36,4 keV** eine Tabelle der **NIST-Mott**-Wirkungsquerschnitte (eine Partialwellenlösung der relativistischen Dirac-Gleichung im abgeschirmten atomaren Potential). Außerhalb dieses Bereichs oder für nicht in der Tabelle enthaltene Elemente greift es auf die **abgeschirmte Rutherford**-Näherung zurück. Die beiden müssen an der Grenze nicht perfekt glatt aneinander anschließen. Der totale Wirkungsquerschnitt ist das Winkelintegral des differentiellen,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

wobei der Abschirmparameter $\eta$ die Vorwärtsdivergenz des reinen Rutherford-Wirkungsquerschnitts verhindert. Beide Methoden behandeln das Elektron relativistisch. Aus dem Wirkungsquerschnitt ergeben

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

den makroskopischen Streukoeffizienten und die **elastische mittlere freie Weglänge** — die mittlere Distanz zwischen elastischen Ereignissen.

### Bremsvermögen und inelastische Verluste

Energie geht hauptsächlich durch elektronische Anregungen (Ionisation, Plasmonen) verloren. Das **Bremsvermögen** ist als positive Größe definiert,

$$S(E) = -\frac{dE}{ds} > 0,$$

wobei $s$ die **Weglänge** entlang der Trajektorie ist, nicht die Streuvariable $\sin\theta/\lambda$. Das Diagramm des Bremsvermögens zeigt dieses $S$. Im keV-Bereich folgt das Bremsvermögen ungefähr der **Bethe**-Formel

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

mit $J$ der **mittleren Anregungsenergie** des Festkörpers. ReciPro berechnet das Stoßbremsvermögen für Elektronen mit der **relativistischen Bethe-Formel** und ersetzt dabei $J$ nach **Joy–Luo (1989)** durch $J' = J/(1 + kJ/E)$ ($k = 0.0299\ln Z + 0.7307$, $E$ und $J$ in keV). Die **inelastische mittlere freie Weglänge** (IMFP) ist der mittlere Abstand zwischen inelastischen Stößen; ReciPro berechnet sie aus der **TPP-2M**-Vorhersageformel,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

mit $E$ in eV, $\lambda_\text{in}$ in Å, der **Plasmonenenergie** $E_p$ und den aus $E_p$, der Dichte, der Bandlücke und der Valenzelektronenzahl aufgebauten Parametern $\beta_\text{T},\gamma_\text{T},C,D$.

### Zwei Arten von Reichweite

- **CSDA-Reichweite** : die gesamte Weglänge, die das Elektron während der Abbremsung zurücklegt, berechnet durch Integration des Kehrwerts des Bremsvermögens über die Energie (Näherung kontinuierlicher Abbremsung, continuous slowing down approximation):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(Unterhalb der niederenergetischen Abschneideenergie $E_\text{cut}$ gilt die obige Bethe-Formel nicht mehr.)

- **Kanaya–Okayama-Reichweite** : eine empirische Abschätzung der **Eindringtiefe** (nicht der Weglänge), die die Richtungsänderungen durch Streuung berücksichtigt:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## Neutronen — makroskopischer Wirkungsquerschnitt und das 1/v-Gesetz

Für Neutronen berechnet ReciPro die Schwächung aus den **Kernwirkungsquerschnitten** der Elemente mit natürlicher Isotopenzusammensetzung und stellt sie nicht in Abhängigkeit von der Energie dar. Der Strahl wird durch den makroskopischen totalen Wirkungsquerschnitt abgeschwächt, die Summe aus kohärenten, inkohärenten und absorptiven Anteilen:

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

mit der Abschwächungslänge $1/\Sigma_\text{total}$. Für die meisten Nuklide ist der Absorptionsquerschnitt umgekehrt proportional zur Neutronengeschwindigkeit $v$ (das **1/v-Gesetz**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

Einige starke Absorber (Cd, Sm, Eu, Gd) besitzen niederenergetische **Resonanzen**, die das 1/v-Gesetz verletzen. Ist eines dieser Elemente enthalten, kennzeichnet ReciPro den mittleren Absorptionsquerschnitt mit einem Sternchen. Die kohärente **Streulängendichte**, $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$, ist das Neutronenanalogon der obigen Röntgen-SLD.

---

## Eindringtiefe auf einen Blick

Die drei Strahlungsarten sondieren ganz unterschiedliche Tiefen:

| Strahl | Typische Probe | Typische Schwächungslänge oder geeignete Probendicke | Maßgebliche Größen |
|---|---|---|---|
| Röntgen (≈8 keV) | Pulver / Einkristall | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| Elektron (≈200 keV) | TEM-Folie | 10–100 nm (Beispiel für eine geeignete TEM-Foliendicke) | elastische MFP + inelastischer Verlust |
| Neutron (thermisch) | Volumen, cm-groß | 1–10 cm | $\Sigma_\text{total}$ |

---

## Siehe auch

- [Atomare Streufaktoren](scattering-factor.md) — die $F(q)$/$S(q)$-Aufteilung hinter Rayleigh/Compton sowie die Mott–Bethe-Beziehung (ein anderes Modell als die oben verwendeten NIST-Mott-Wirkungsquerschnitte).
- [Fluoreszenz](fluorescence.md) — die Relaxation, die auf die Röntgen-Photoabsorption folgt.
- [3. Strahl-Wechselwirkung](../../3-beam-interaction.md) — die Registerkarte *Schwächung & Transport*.
- [8. Elektronenbahnen](../../8-electron-trajectory.md) · [12. EBSD-Simulation](../../12-ebsd-simulation.md) — wo die Elektronenreichweiten verwendet werden.
