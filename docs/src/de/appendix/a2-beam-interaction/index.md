# Anhang A2. Strahl-Wechselwirkung (festkörperphysikalischer Hintergrund)

Dieser Anhang erklärt die **Festkörper- und Streuphysik** hinter den Zahlen, die in [3. Strahl-Wechselwirkung](../../3-beam-interaction.md) angezeigt werden. Zur Bedienung des Fensters siehe dieses Kapitel.

![Beam Interaction window](../../../assets/cap-de-auto/FormBeamInteraction.png)

Die Theorie hinter den vier Registerkarten des Fensters wird in dieser Reihenfolge behandelt:

1. **[Atomare Streufaktoren](scattering-factor.md)** — wie ein *einzelnes Atom* jede Art von Strahl streut.
2. **[Strukturfaktor](structure-factor.md)** — wie die Atome in einer *Elementarzelle* interferieren, einschließlich des Debye–Waller-Faktors und der Auslöschungsregeln.
3. **[Abschwächung & Transport](attenuation-transport.md)** — wie der Strahl beim Durchlaufen des Materials *entfernt und verlangsamt* wird.
4. **[Fluoreszenz](fluorescence.md)** — die charakteristische Röntgenemission, die der Ionisation einer inneren Schale folgt.

---

## Streugeometrie und die Variable $s$

Schreibt man $\mathbf k_i$ und $\mathbf k_s$ für die einfallenden und gestreuten Wellenvektoren (elastisch, also $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), so sind der **Streuvektor** und sein Betrag

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : der Bragg-Winkel — die *Hälfte* des gesamten Streuwinkels. Die Reflextabelle führt den vollen Winkel $2\theta$ auf.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : die horizontale Achse der Registerkarte **Streufaktoren**.
- $d$ : der Netzebenenabstand. Bei der Bragg-Bedingung $\lambda = 2d\sin\theta$ gilt $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$, wobei $\mathbf g$ der reziproke Gittervektor mit $|\mathbf g| = 1/d$ ist.

Die im Fenster gezeigten Größen hängen wie folgt zusammen:

| Im Fenster | Symbol | Beziehung |
|---|---|---|
| Reflextabelle | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| Reflextabelle | $2\theta$ | voller Streuwinkel, $\sin\theta = \lambda s$ |
| Registerkarte Streufaktoren | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| Beugungspeak-Diagramm | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "Einheiten"
    Die Variable des Elektronenmodells **Kirkland** ist $q_K = 2s = 1/d$, nicht $s$; siehe [Atomare Streufaktoren](scattering-factor.md). Dieses $q_K$ ist **nicht** das $q = 2\pi/d$ der obigen Reflextabelle: Die beiden unterscheiden sich um einen Faktor $2\pi$.

### Bragg, Laue und die Ewald-Kugel

Konstruktive Interferenz (die **Laue-Bedingung**) verlangt, dass die Differenz der Wellenvektoren $\mathbf k_s-\mathbf k_i$ gleich einem reziproken Gittervektor ist,

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

was sich mit $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$ reduziert auf

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

d. h. das **Bragg'sche Gesetz** $\lambda = 2d\sin\theta$. Geometrisch ist dies die **Ewald-Kugel**-Konstruktion: ein Reflex wird angeregt, wenn sein reziproker Gitterpunkt auf der Kugel mit Radius $1/\lambda$ liegt. (Hier ist $\mathbf g$ in Einheiten von $1/d$, also $\mathbf Q = 2\pi\mathbf g$.)

---

## Phasenkonvention {#phase-convention}

ReciPro bildet Strukturfaktoren mit der kristallographischen Phasenkonvention

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

d. h. einem **Minus**-Zeichen im Exponenten. Diese Wahl legt das Vorzeichen des Imaginärteils des Strukturfaktors (`F_inv` in der Reflextabelle) fest sowie die Beziehung zwischen Friedel-Paaren, sobald die anomale Dispersion eingeschaltet ist (siehe [Strukturfaktor](structure-factor.md)).

---

## Kinematische vs. dynamische Streuung

Dieser Anhang behandelt **Einfach- (kinematische) Streuung**: der einfallende Strahl wird einmal gestreut, und die gebeugte Amplitude ist proportional zum Strukturfaktor. Das gilt, wenn die Mehrfachstreuung schwach ist — Röntgenstrahlen und Neutronen in Pulvern, gestörten Kristallen und dünnen Proben, und Elektronen in *sehr dünnen* Präparaten. (Selbst Röntgenstrahlen verhalten sich in einem großen, nahezu perfekten Kristall dynamisch; dort schwächt die Primärextinktion die stärksten Reflexe.)

Elektronen werden in allen außer den dünnsten Kristallen vielfach gestreut, bevor sie austreten. Die Intensität wird unter den Reflexen umverteilt, $\lvert F\rvert^2$ liefert nicht mehr die gemessene Intensität, und die **dynamische** Theorie aus [Anhang A3](../a3-bloch-wave/index.md) ist nötig. Die hier beschriebenen Streufaktoren und Strukturfaktoren werden in beiden Fällen verwendet.

Selbst im kinematischen Grenzfall ist die gebeugte Amplitude nicht allein der Strukturfaktor: das Aufsummieren der gestreuten Welle durch eine Platte der Dicke $t$ ergibt

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

wobei $S_{\mathbf g}$ der **Anregungsfehler** ist — der Abstand des reziproken Gitterpunkts von der Ewald-Kugel. Bei fester Dicke erreicht die Intensität ihr Maximum bei $S_{\mathbf g}=0$. Bei einem Anregungsfehler ungleich null oszilliert sie mit der Dicke; dadurch entstehen Dickenstreifen.

---

## Die drei Sonden im Überblick

| | Röntgen | Elektron | Neutron |
|---|---|---|---|
| Wechselwirkt mit | Elektronendichte $\rho_e$ | elektrostatischem Potential $V$ | Kernen (und ungepaarten Spins) |
| Wechselwirkungsstärke | schwach | stark | sehr schwach |
| Typische Eindringtiefe | µm – mm | nm – µm | mm – cm |
| Einfachstreuung gültig? | fast immer | nur dünne Folien | fast immer |
| Empfindlichkeit für leichte Atome | gering ($\propto Z$) | mäßig | oft ausgezeichnet |

---

## Siehe auch

- [3. Strahl-Wechselwirkung](../../3-beam-interaction.md) — die GUI, die dieser Anhang erklärt.
- [Atomare Streufaktoren](scattering-factor.md) · [Strukturfaktor](structure-factor.md) · [Abschwächung & Transport](attenuation-transport.md) · [Fluoreszenz](fluorescence.md)
- [Anhang A1. Koordinatensysteme](../a1-coordinate-system/1-orientation.md)
- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](../a3-bloch-wave/index.md) — die Mehrfachstreutheorie, die diese Streufaktoren verwendet.
