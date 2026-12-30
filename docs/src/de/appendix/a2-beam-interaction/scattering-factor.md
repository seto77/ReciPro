# Atomformfaktoren

Der **Atomformfaktor** (oder *Streufaktor*) misst, wie stark ein einzelnes Atom den einfallenden Strahl als Funktion der Streuvariablen $s=\sin\theta/\lambda$ streut. Die drei Strahlungsarten wechselwirken mit völlig unterschiedlichen Teilen des Atoms, sodass ihre Streufaktoren unterschiedliche Größenordnungen, Einheiten und Winkelabhängigkeiten aufweisen.

=== "X-ray"
    ![Streufaktoren — Röntgen](../../../assets/cap-de-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Streufaktoren — Elektron](../../../assets/cap-de-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Streufaktoren — Neutron](../../../assets/cap-de-auto/FormBeamInteraction-neutron-scattering.png)

---

## Röntgenstrahlen — Streuung an der Elektronenhülle

Röntgenstrahlen werden an den **Elektronen** des Atoms gestreut. Ein einzelnes freies Elektron streut mit dem klassischen differentiellen **Thomson**-Wirkungsquerschnitt, der durch den klassischen Elektronenradius $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$ bestimmt ist:

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

Die Elektronen des Atoms sind im Raum mit der Anzahldichte $\rho_e(\mathbf r)$ verteilt, und der Atomformfaktor ist die **Fourier-Transformierte** dieser Dichte. Der atomare Wirkungsquerschnitt ist dann der Einelektron-Wirkungsquerschnitt, skaliert mit $|f_0|^2$:

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- In Vorwärtsrichtung ($s\to 0$) streut jedes Elektron in Phase, sodass $f_0(0) = Z$, die Ordnungszahl. Der Faktor wird in **Elektroneneinheiten** ausgedrückt (Vielfache der Thomson-Amplitude).
- Mit zunehmendem $s$ geraten die Streuanteile verschiedener Teile der Hülle außer Phase und $f_0(s)$ fällt ab. Der Beitrag der diffusen äußeren Elektronen und Valenzelektronen fällt schnell ab; fest gebundene Rumpfelektronen tragen bis zu hohen $s$ bei.

In der Praxis wird $f_0(s)$ durch eine Summe von Gaußfunktionen angenähert (die analytische **Waasmaier–Kirfel**-Form, die ReciPro verwendet),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

wobei die Koeffizienten für $s$ in Å⁻¹ tabelliert sind, sodass jedes $b_i$ Einheiten von Å² hat.

### Anomale (resonante) Dispersion

Das Bild der Fourier-Transformation setzt voraus, dass die Elektronen wie frei streuen. Wenn sich die Photonenenergie einer **Absorptionskante** nähert, reagieren die gebundenen Elektronen resonant und es treten zwei energieabhängige Korrekturterme auf:

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : reelle Dispersionskorrektur (verringert die effektive Elektronenzahl nahe einer Kante).
- $f''(E)$ : Imaginärteil, am größten direkt oberhalb einer Kante.

Die beiden sind durch die Kausalität (die **Kramers–Kronig**-Relationen) verknüpft, und das **optische Theorem** koppelt $f''$ an den Photoabsorptions-Wirkungsquerschnitt:

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Hier ist $\sigma_\text{abs}$ im Wesentlichen der **Photoabsorptions**-Anteil der Abschwächung ohne die Rayleigh-/Compton-Terme (siehe [Abschwächung & Transport](attenuation-transport.md)).

ReciPro wertet $f'$ und $f''$ bei der aktuellen Energie mit der mitgelieferten **xraylib**-Bibliothek aus und listet sie in der Tabelle mit $f'' > 0$ auf. Unter ReciPros Phasenkonvention $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ ist der komplexe Faktor, der in den Strukturfaktor eingeht, $f_0 + f' - i f''$ (das oben geschriebene $+i f''$ gehört zur entgegengesetzten Konvention $e^{+2\pi i}$). Siehe [Strukturfaktor](structure-factor.md).

---

## Elektronen — Streuung am elektrostatischen Potential

Ein schnelles Elektron wird am **elektrostatischen Potential** $V(\mathbf r)$ des Atoms gestreut — der Kombination aus dem positiven Kern und der negativen Elektronenhülle. Der Elektronenstreufaktor $f_e$ ist die Fourier-Transformierte dieses Potentials, das über die Poisson-Gleichung mit dem Röntgenfaktor verknüpft ist. Das Ergebnis ist die **Mott–Bethe-Relation**:

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

Der Vorfaktor $C_\text{MB}$ hängt vom Einheitensystem sowie davon ab, ob $s$ oder $Q$ verwendet wird. Für $s$ in Å⁻¹ und $f_e$ in Å gilt

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

mit einem zusätzlichen $\times 0.1$, wenn ReciPro $f_e$ in nm angibt, und einem zusätzlichen relativistischen $\gamma$-Faktor (unten) im dynamischen Potential. Für die elastische Streuung wertet ReciPro diese Relation nicht direkt aus, sondern verwendet die unten angegebenen angepassten Peng-/Kirkland-/8-Gauß-Formen. Das absorptive (TDS-)Potential verwendet die Relation bei großem $s$ direkt (siehe das [Absorptionspotential in Anhang A3](../a3-bloch-wave/calculation.md)).

Der Zähler $Z - f_0$ ist die **Differenz** zwischen der Kernladung $Z$ und der abschirmenden Elektronenhülle $f_0$.

- **Größenordnung.** Aufgrund des Faktors $1/s^2$ ist $f_e$ viel stärker vorwärtsgerichtet als das $f_0$ der Röntgenstrahlung. Deshalb wird die Elektronenbeugung von niedrig indizierten Reflexen dominiert und deshalb ist die dynamische (Mehrfach-)Streuung relevant — siehe [Anhang A3](../a3-bloch-wave/index.md).
- **Kleinwinkel-Grenzfall.** Für ein *neutrales* Atom gehen sowohl $Z-f_0\to 0$ als auch $s^2\to 0$, sodass $f_e(0)$ endlich ist. Für ein **Ion** lässt der langreichweitige Coulomb-Ausläufer $f_e$ für $s\to 0$ divergieren; behandeln Sie die Werte bei den kleinsten Winkeln mit Vorsicht.
- **Relativistische Korrektur.** Die Wellenlänge verwendet die relativistische Form $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, und das Wechselwirkungspotential trägt den relativistischen Faktor $\gamma = 1 + eU/m_0c^2$. ReciPro wendet diese Korrektur beim Bilden des dynamischen Potentials an.

ReciPro bietet vier Quellen für $f_e(s)$:

- **Peng** : eine Fünf-Gauß-Anpassung, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, für neutrale Atome und gängige Ionen. ReciPro verwendet die Koeffizienten für $s \le 2$ Å⁻¹ (Peng et al. 1996; für neutrale Atome ITC Vol. C, Table 4.3.2.2), die jenseits von $s \approx 2{,}5$ Å⁻¹ deutlich unter dem wahren $f_e$ liegen.
- **Kirkland** : eine gemischte Lorentz- + Gauß-Anpassung, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **Ihre unabhängige Variable ist $q = 2s = 1/d$, nicht $s$** ($q$ in Å⁻¹). Der Lorentz-Rumpfterm erweitert sie zu höheren $s$, was für HRTEM/STEM geeignet ist.
- **Temari** : keine Anpassung, sondern eine aus ersten Prinzipien berechnete Tabelle (vollständige Dirac-SCF-Rechnung mit der KLI-Näherung für den exakten Austausch; Temari dataset-factors v2.0.0, CC-BY-4.0). Eine Summe von Gaußfunktionen fällt bei großem $s$ schneller ab als das wahre $f_e \propto s^{-2}$, sodass ihr Fehler jenseits von $s \approx 3$ Å⁻¹ groß werden kann. Die Tabelle hat keinen solchen Fehler und kann als Referenz zur Prüfung einer Anpassung dienen. **Nur neutrale Atome Z = 1–86**; sie enthält kein relativistisches $\gamma$.
- **8-Gaussians** : eine Anpassung mit acht Termen, geeignet für Reflexe, die sehr hohe $s$ erreichen.

Die drei Anpassungen stimmen bei niedrigem $s$ eng überein; die Unterschiede treten bei schweren Elementen bei großem Winkel auf.

!!! note "Was ReciPro verwendet"
    Für die elastische Streuung neutraler Atome verwenden kinematische wie dynamische Elektronenrechnungen standardmäßig **Kirkland**. Für ionische Streufaktoren verwendet ReciPro **Peng**. Bei dynamischen Berechnungen behandelt es Atome standardmäßig auch dann als neutral, wenn ihnen Ionenladungen zugewiesen wurden.

---

## Neutronen — Streuung am Kern

Thermische Neutronen sind ungeladen und wechselwirken mit Materie hauptsächlich über die **starke Kernkraft**, deren Reichweite (Femtometer) gegenüber der Neutronenwellenlänge (Ångström) vernachlässigbar ist. Die Wechselwirkung wird daher durch das **Fermi-Pseudopotential** dargestellt, eine Punktquelle, deren Stärke die Streulänge $b$ ist:

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Da der Streuer punktförmig ist, ist $b$ **unabhängig von $s$**. Die Registerkarte **Streufaktoren** zeichnet für Neutronen daher keine Kurve und zeigt stattdessen eine Tabelle der Streulängen.

- $b$ ist eine Eigenschaft des **Nuklids**, nicht der Elektronenkonfiguration. Sie variiert unregelmäßig von Element zu Element (und zwischen Isotopen) und kann **negativ** sein (z. B. ¹H, Ti, Mn). Dies ist die Grundlage des Neutronenkontrasts (leichte Atome nahe schweren, Isotopenmarkierung).
- **Kohärent vs. inkohärent.** Ein reales Element ist eine Mischung aus Isotopen und Kernspinzuständen mit unterschiedlichem $b$. Die Aufspaltung $b = \langle b\rangle + \delta b$ ergibt einen kohärenten Anteil (aus dem Mittelwert) und einen inkohärenten Anteil (aus der Streuung):

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  Der kohärente Anteil erzeugt Bragg-Beugung und geht in den Strukturfaktor ein; der inkohärente Anteil ist ein nahezu isotroper Untergrund (groß für ¹H, der Grund für die Deuterierung).

!!! note "Tabellierte Werte"
    Die Werte für $b_\text{coh}$ sowie die kohärenten und inkohärenten Streuquerschnitte in dieser Registerkarte sind tabellierte Werte für Elemente mit natürlicher Isotopenzusammensetzung. Bei resonanten Absorbern kann $\sigma_\text{coh}$ von der einfachen Abschätzung $4\pi|b_\text{coh}|^2$ abweichen. Magnetische Neutronenstreuung wird hier nicht modelliert.

---

## Siehe auch

- [Index — Geometrie und die Variable $s$](index.md)
- [Strukturfaktor](structure-factor.md) — wie sich diese Faktoren über eine Elementarzelle kombinieren.
- [3. Strahl-Wechselwirkung → Registerkarte Streufaktoren](../../3-beam-interaction.md#scattering-factors-tab)
