# Fluoreszenz

Wenn die **Photoabsorption** von Röntgenstrahlung ein Elektron einer inneren Schale herausschlägt (siehe [Abschwächung & Transport](attenuation-transport.md)), hinterlässt sie eine Leerstelle. Wird diese von einem äußeren Elektron aufgefüllt, wird entweder ein **charakteristisches Röntgenphoton** (Fluoreszenz) oder ein zweites Elektron (der **Auger**-Prozess) emittiert. Die Registerkarte **Fluoreszenz** zeigt die Energien und die ungefähren relativen Intensitäten der charakteristischen Röntgenstrahlung (nur für Röntgenstrahlung).

![Fluoreszenz (X-ray)](../../../assets/cap-de-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Charakteristische Linien

Die Energie des emittierten Photons ist die **Differenz zweier Bindungsenergien**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

und somit charakteristisch für das Element:

- **K-Linien** : Leerstelle in der $K$-Schale, aufgefüllt aus $L$ ($K\alpha$) oder $M$ ($K\beta$).
- **L-Linien** : Leerstelle in der $L$-Schale, aufgefüllt aus $M$/$N$ ($L\alpha$, $L\beta$, …).

Die Auswahlregeln bestimmen, welche Übergänge als elektrische Dipolübergänge erlaubt sind (daneben gibt es schwächere verbotene Linien, Multipol- und Satellitenlinien). Die Linienenergien folgen dem **Moseley-Gesetz**; in der abgeschirmt-wasserstoffartigen Näherung,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

mit $\sigma$ als Abschirmkonstante. Für $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$) reduziert sich dies auf $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. Die Energie steigt mit $Z$ und hängt nur schwach vom chemischen Zustand ab; das macht sie zur Grundlage der Elementidentifikation (EDX/WDX).

---

## Fluoreszenzausbeute

Der Wettbewerb zwischen radiativer und Auger-Relaxation wird durch die **Fluoreszenzausbeute** erfasst

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

die Wahrscheinlichkeit, dass eine Leerstelle durch die Emission charakteristischer Röntgenstrahlung zerfällt ($\Gamma_r$, $\Gamma_a$ sind die radiative bzw. die Auger-Rate).

- Für **leichte Elemente** dominiert der Auger-Kanal, sodass $\omega_K$ klein ist (deutlich unter 1 % für C, N, O); mit EDX sind sie daher schwer nachzuweisen.
- Für **schwere Elemente** dominiert der radiative Kanal, und $\omega_K$ nähert sich 1.

Der Rest ist die **Auger-Ausbeute** $a = 1-\omega$, die Wahrscheinlichkeit für die Emission eines Auger-Elektrons. Innerhalb des radiativen Kanals ist der Anteil einer bestimmten Linie $\ell$ (z. B. $K\alpha_1$ oder $K\beta_1$) ihr **Verzweigungsverhältnis**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro listet $\omega_K$ für jedes Element und die stärkste Linie auf. Die Liste berücksichtigt den Ionisationsquerschnitt der einzelnen Schalen nicht; diese Linie muss daher in einem gemessenen Spektrum nicht die stärkste sein.

---

## Was die Vorschau modelliert und was nicht

Das Diagramm der **EDX-Emissionslinien** zeichnet jede charakteristische Linie als Strich bei ihrer Photonenenergie, mit einer Höhe proportional zu

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

Diese **qualitative** Vorschau dient dazu, Linien zu identifizieren und Peakpositionen zu vergleichen, nicht der quantitativen Bestimmung der Zusammensetzung. Sie lässt die Faktoren weg, die für die Quantifizierung nötig sind:

- ob die einfallende Energie tatsächlich **oberhalb der Absorptionskante** liegt, die zur Erzeugung der Leerstelle nötig ist — eine Linie wird auch dann gezeichnet, wenn sie bei der aktuellen Energie nicht angeregt werden kann;
- der **Anregungswirkungsquerschnitt** (wie effizient der einfallende Strahl die Leerstelle bei der gewählten Energie erzeugt);
- die **Selbstabsorption** der emittierten Photonen innerhalb der Probe (Matrixeffekte);
- die **Detektoreffizienz** und -auflösung.

---

## Von der Vorschau zur Quantifizierung

Für die quantitative EDX- und Röntgenfluoreszenzanalyse (XRF) benötigt man Anregungsquerschnitte, Detektorantwort sowie Korrekturen für Absorption und sekundäre Fluoreszenz in der Probe. Bei elektronenangeregter EDX berücksichtigt die **ZAF-Korrektur** Ordnungszahleffekte ($Z$), Absorption ($A$) und sekundäre **Fluoreszenz** ($F$). Die wichtigsten Einflussgrößen auf die gemessene Intensität der Linie $\ell$ des Elements $i$ sind

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

mit $C_i$ als Konzentration, $\Phi_0$ als einfallendem Fluss, $\sigma_\text{ion}$ als Ionisationswirkungsquerschnitt, $\omega$ als Fluoreszenzausbeute, $p_{\ell\mid X}$ als Verzweigungsverhältnis, $\epsilon$ als Detektoreffizienz und $A_\text{matrix}$ als Absorptions-/Sekundärfluoreszenz-Korrektur. Die Vorschau von ReciPro verwendet nur den Anteil $C_i\,p_{\ell\mid X}\,\omega$.

---

## Siehe auch

- [Abschwächung & Transport](attenuation-transport.md) — Photoabsorption, die Kante, die die Leerstelle erzeugt.
- [Atomare Streufaktoren](scattering-factor.md) — dieselben gebundenen Elektronen, gesehen in der Streuung.
- [3. Strahl-Wechselwirkung → Registerkarte Fluoreszenz](../../3-beam-interaction.md#fluorescence-tab)
