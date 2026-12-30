# Strukturfaktor

Der **Strukturfaktor** ist die Summe der von allen Atomen der Elementarzelle gestreuten Wellen unter Berücksichtigung ihrer Phasen. Die Registerkarte **Reflexe** listet seinen Real- und Imaginärteil, seinen Betrag und sein Betragsquadrat auf (`F_real`, `F_inv`, $\lvert F\rvert$, $F^2$).

=== "X-ray"
    ![Reflexe — X-ray](../../../assets/cap-de-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Reflexe — electron](../../../assets/cap-de-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Reflexe — neutron](../../../assets/cap-de-auto/FormBeamInteraction-neutron-reflections.png)

---

## Interferenz über die Elementarzelle

Der Strukturfaktor des Reflexes $\mathbf g = (hkl)$ ist die kohärente Summe der Atomformfaktoren, jeweils gewichtet mit der Phase aus der fraktionellen Position $\mathbf r_j = (x_j,y_j,z_j)$ des Atoms:

$$F_{\mathbf g} = \sum_{j} o_j\, f_j(s,E)\, T_j(\mathbf g)\, \exp\!\left(-2\pi i\,(h x_j + k y_j + l z_j)\right).$$

- $o_j$ : Besetzung des Platzes (**occupancy**, fraktionell, für teilweise oder gemischte Besetzung).
- $f_j(s,E)$ : der Atomformfaktor des Atoms $j$ für den aktuellen Strahl — $f_0+f'-if''$ für Röntgenstrahlen in ReciPros [Phasenkonvention](index.md#phase-convention), $f_e$ für Elektronen, $b$ für Neutronen.
- $T_j(\mathbf g)$ : der Debye-Waller-Faktor (siehe unten).

Die kinematische Intensität ist proportional zum Betragsquadrat:

$$I_{\mathbf g} \;\propto\; \lvert F_{\mathbf g}\rvert^2 = F_\text{real}^2 + F_\text{inv}^2 .$$

Selbst bei rein reellen Atomformfaktoren ist $F_{\mathbf g}$ für eine nicht-zentrosymmetrische Struktur (oder einen verschobenen Ursprung) im Allgemeinen komplex; die anomale Dispersion bei Röntgenstrahlen (komplexes $f$) und komplexe Neutronenstreulängen fügen einen weiteren imaginären Beitrag hinzu. `F_inv` verschwindet für *jeden* Reflex nur dann, wenn die Struktur zentrosymmetrisch mit dem Ursprung in einem Symmetriezentrum ist und alle Faktoren reell sind.

---

## Der Debye-Waller-Faktor

Atome schwingen um ihre Gleichgewichtslagen, wodurch die Streudichte verschmiert und die Faktoren bei hohen Winkeln verringert werden. Für isotrope Bewegung gilt

$$T_j = \exp\!\left(-B_j\, s^2\right), \qquad B_j = 8\pi^2\langle u_j^2\rangle,$$

wobei $\langle u_j^2\rangle$ die mittlere quadratische Auslenkung entlang der Streurichtung ist und $B_j$ der isotrope Auslenkungsparameter (Å²) ist. Anisotrope Bewegung verallgemeinert dies zu

$$T_j = \exp\!\left(-2\pi^2\,\mathbf g^{\mathsf T}\!\mathbf U_j\,\mathbf g\right),$$

mit $\mathbf U_j$ als Auslenkungstensor und $\mathbf g$ als reziprokem Gittervektor ($|\mathbf g|=1/d$, nicht $Q=2\pi\lvert\mathbf g\rvert$). Für einen Debye-Festkörper ist die mittlere quadratische Auslenkung selbst eine Funktion der Temperatur $T$, der Atommasse $M$ und der Debye-Temperatur $\Theta_D$,

$$\langle u^2\rangle = \frac{3\hbar^2}{M k_B \Theta_D}\left[\frac14 + \left(\frac{T}{\Theta_D}\right)^2\!\int_0^{\Theta_D/T}\frac{x}{e^x-1}\,dx\right],$$

sodass $B$ mit der Temperatur ansteigt und für schwere Atome abnimmt. ReciPro berechnet $B_j$ nicht aus dieser Formel, sondern verwendet die tabellierten oder eingegebenen Werte. Ein negatives $B_j$ oder $U_\mathrm{iso}$ wird als 0 behandelt. Bei einem anisotropen Tensor wird nur ein negativer Wert entlang des Streuvektors als 0 behandelt, für jede äquivalente Lage getrennt. $T_j$ wird daher nie größer als 1. Die thermische Schwingung überführt einen Teil der Bragg-Intensität in thermisch diffuse Streuung; die dynamische Theorie beschreibt diesen Verlust durch das absorptive Potential ([Anhang A3](../a3-bloch-wave/index.md)).

---

## Auslöschungen: systematisch vs. zufällig

Ein Reflex kann aus zwei verschiedenen Gründen **fehlen**:

- **Systematische (raumgruppenbedingte) Auslöschungen.** Gitterzentrierung und Symmetrieelemente mit einer translatorischen Komponente (Schraubenachsen, Gleitspiegelebenen) lassen ganze Klassen von Reflexen *exakt* verschwinden, unabhängig von Art und Position der Atome. Dies sind die Regeln hinter **Verbotene Ebenen ausblenden**.
- **Zufällige Beinahe-Auslöschungen.** Die atomaren Beiträge heben sich für eine bestimmte Struktur zufällig auf. Die Intensität ist klein, aber nicht symmetrieverboten; sie kann daher wieder auftauchen, wenn sich die Zusammensetzung oder die Positionen ändern, und wird von den Auslöschungsregeln *nicht* entfernt.

Eine systematische Auslöschung entsteht, wenn sich die von symmetrieverwandten Atomen gestreuten Wellen gegenseitig aufheben. Für Zentrierungstranslationen $\mathbf t_\alpha$ trägt der Strukturfaktor einen gemeinsamen Faktor

$$F_{\mathbf g} \propto \sum_\alpha e^{-2\pi i\,\mathbf g\cdot\mathbf t_\alpha},$$

der für bestimmte $hkl$ null ist. Für die Innenzentrierung ($\mathbf t = \tfrac12,\tfrac12,\tfrac12$),

$$1 + e^{-\pi i (h+k+l)} = 0 \quad\Longleftrightarrow\quad h+k+l \ \text{odd}.$$

Die häufigsten systematischen Auslöschungen sind:

| Symmetrieelement | Bedingung für Auslöschung | Betroffene Reflexe |
|---|---|---|
| $I$ (innenzentriert) | $h+k+l$ ungerade | alle $hkl$ |
| $F$ (flächenzentriert) | $h,k,l$ gemischte Parität | alle $hkl$ |
| $C$ (C-zentriert) | $h+k$ ungerade | alle $hkl$ |
| $2_1$ Schraubenachse $\parallel b$ | $k$ ungerade | $0k0$ |
| $a$-Gleitspiegelebene $\perp b$ | $h$ ungerade | $h0l$ |
| $c$-Gleitspiegelebene $\perp b$ | $l$ ungerade | $h0l$ |

Zentrierungsbedingungen gelten für jeden Reflex; Schrauben- und Gleitspiegelbedingungen gelten nur für die entsprechende Axialreihe oder Zone, was sie zu Diagnosemerkmalen der Raumgruppe macht.

---

## Friedelsches Gesetz und sein Zusammenbruch

Für eine Struktur mit reellen (nicht-resonanten) Streufaktoren zeigt das Konjugieren der Summe und das Umkehren des Vorzeichens von $\mathbf g$ direkt, dass (wobei die reellen Gewichte $o_j T_j$ zur besseren Übersicht unterdrückt werden)

$$F_{-\mathbf g} = \sum_j f_j\, e^{+2\pi i\,\mathbf g\cdot\mathbf r_j} = \left(\sum_j f_j\, e^{-2\pi i\,\mathbf g\cdot\mathbf r_j}\right)^{*} = F_{\mathbf g}^{*}, \qquad\text{hence}\qquad \lvert F_{hkl}\rvert = \lvert F_{\bar h\bar k\bar l}\rvert \quad\text{(Friedel's law).}$$

Die Beugung erscheint dann auch bei einem nichtzentrosymmetrischen Kristall zentrosymmetrisch. **Anomale Dispersion kann diese Symmetrie aufheben.** Bezeichnen $A_{\mathbf g}$ und $B_{\mathbf g}$ die Beiträge von $f_0+f'$ bzw. $f''$, so gelten nach der in ReciPro verwendeten Konvention $f = f_0 + f' - i f''$ die Beziehungen $F_{\mathbf g} = A_{\mathbf g} - i B_{\mathbf g}$ und $F_{-\mathbf g} = A_{\mathbf g}^{*} - i B_{\mathbf g}^{*}$. Damit ergibt sich die **Bijvoet-Differenz**

$$\lvert F_{\mathbf g}\rvert^2 - \lvert F_{-\mathbf g}\rvert^2 = -4\,\operatorname{Im}\!\left(A_{\mathbf g}\, B_{\mathbf g}^{*}\right),$$

Sie ist genau dann ungleich null, wenn $A_{\mathbf g}$ und $B_{\mathbf g}$ beide ungleich null sind und ihre Phasendifferenz kein ganzzahliges Vielfaches von $\pi$ ist. Die Differenz verschwindet bei zentrosymmetrischen Strukturen oder wenn alle atomaren Streufaktoren reelle Vielfache derselben komplexen Zahl sind. Mit Bijvoet-Differenzen lässt sich die absolute Struktur eines nichtzentrosymmetrischen Kristalls bestimmen. Aus einem Wert von `F_inv` ungleich null allein folgt noch keine Bijvoet-Differenz.

---

## Vom Strukturfaktor zur Pulverintensität

**Pulverbeugungsintensitäten (Bragg-Brentano-Optik)** wandelt $\lvert F\rvert^2$ in eine relative Pulverintensität um, wobei ein regellos orientierter Polykristall angenommen wird:

$$I_{hkl} \;\propto\; m_{hkl}\, \lvert F_{hkl}\rvert^2\, L p(\theta),$$

- $m_{hkl}$ : **Multiplizität** — die Anzahl der symmetrieäquivalenten Ebenen, die bei demselben $2\theta$ überlappen (die Spalte *Multi.* der Tabelle).
- $Lp(\theta)$ : der **Lorentz-Polarisations**-Faktor für die Bragg-Brentano-Optik, $Lp = \dfrac{1+\cos^2 2\theta}{\sin^2\theta\,\cos\theta}$ (Röntgenstrahlung; bei Elektronen und Neutronen nur der Lorentz-Faktor mit 1 im Zähler), der die Peaks bei kleinen Winkeln stark verstärkt.

---

## Siehe auch

- [Atomare Streufaktoren](scattering-factor.md) — die $f_j$, die in die Summe eingehen.
- [Abschwächung & Transport](attenuation-transport.md) — was mit dem Strahl zwischen den Streuereignissen geschieht.
- [3. Strahl-Wechselwirkung → Registerkarte Reflexe](../../3-beam-interaction.md#reflections-tab)
- [Anhang A3. Dynamische Beugung](../a3-bloch-wave/index.md) — wenn $\lvert F\rvert^2$ (kinematisch) nicht mehr ausreicht.
