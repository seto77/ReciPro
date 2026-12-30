# EBSD-Berechnung

EBSD (Elektronenrückstreubeugung) verwendet denselben Bethe-/Bloch-Wellen-Kern wie CBED und STEM, aber das Problem ist anders gestellt. CBED und STEM sind **Einfallsstrahl-Probleme**: eine Elektronenwelle tritt von außen in die Probe ein, und die Austrittswelle wird berechnet. EBSD ist ein **Austrittsrichtungs-Problem**: Elektronen, die im Inneren der Probe inelastisch gestreut wurden, treten als rückgestreute Elektronen aus, und die Berechnung fragt, wie viel Intensität in jede äußere Richtung austritt.

ReciPro überführt dieses Austrittsrichtungs-Problem mit dem Reziprozitätstheorem in ein gewöhnliches Einfallsstrahl-Problem. Es berechnet zunächst ein **Master-Pattern** im Richtungsraum und kombiniert dieses Master-Pattern dann mit Monte-Carlo-Gewichten für Tiefe / Energie / Richtung sowie der Detektorgeometrie zum Detektorpattern.

---

## Umformulierung mit dem Reziprozitätstheorem

Würde man die Amplitude von einem inneren Quellpunkt $\mathbf r_n$ in eine äußere Richtung $\widehat{\mathbf s}$ direkt berechnen, wäre für jeden Quellpunkt ein separates Streuproblem nötig. Das ist nicht praktikabel.

Das Reziprozitätstheorem schreibt das Problem wie folgt um: die Amplitude dafür, dass ein bei $\mathbf r_n$ startendes Elektron in der Fernfeldrichtung $\widehat{\mathbf s}$ erscheint, ist gleich der Amplitude — bei $\mathbf r_n$ — einer reziproken Welle, die aus der äußeren Richtung $-\widehat{\mathbf s}$ einfällt. Diese reziproke Welle ist eine gewöhnliche Bethe-/Bloch-Wellen-Lösung. Schreibt man sie als $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, so lässt sich für untereinander inkohärente lokale Quellen die EBSD-Intensität in Richtung $\widehat{\mathbf s}$ schreiben als

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

wobei $\sigma_n(E,z)$ das Gewicht für die inelastische Streuung in der Nähe der Atomposition $\mathbf r_n$ in den Rückstreukanal bei Energie $E$ und Tiefe $z$ ist. Die Quellterme werden als Intensitäten addiert, nicht als kohärente Amplitudensumme, da angenommen wird, dass die inelastische Streuung die Phasenbeziehung zwischen verschiedenen Quellpositionen zerstört.

---

## Master-Pattern

Das EBSD-Master-Pattern speichert den kristallspezifischen Anteil der dynamischen Beugung aus dem obigen Ausdruck auf einem Richtungsgitter. Für lokale Rückstreuquellen ergibt sich die bis zur Weglänge $t$ in Austrittsrichtung aufsummierte Intensität zu

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

Dabei ist $u$ der in Austrittsrichtung gemessene Abstand von der Oberfläche. Die lokale Rückstreuquelle an der Atomposition $\mathbf r_n$ hat das Gewicht

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

Hier bezeichnet $k_{vac}$ die Wellenzahl der Elektronen im Vakuum, $\gamma_{\mathrm{rel}}$ den relativistischen Korrekturfaktor, $\Omega$ das Volumen der Elementarzelle und $\mathrm{occ}_n$ den Besetzungsgrad. Für den absorptiven Streufaktor $f'_{n,\mathrm{back}}(\mathbf 0)$ bei $\mathbf g=\mathbf h=\mathbf 0$ wird die thermisch diffuse Streuung (TDS) über die rückwärtige Halbkugel integriert. Das Gewicht $w_n$ hat die Einheit nm⁻¹ und wird getrennt von der Tiefen- und Energieverteilung der Monte-Carlo-Simulation bestimmt.

In der Implementierung wird die reziproke Bloch-Welle an jeder Atomposition ausgewertet:

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

Der Code bildet dann die Bloch-Wellen-Paar-Matrix

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

und das analytische Dickenintegral

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

sodass das Master-Pattern ausgewertet wird als

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

Im entarteten Grenzfall, in dem der Nenner nahe null liegt, gilt $\mathcal F_{jj'}(t)\to t$.

---

## Abtastung des Richtungsraums

Das Master-Pattern ist nicht das Detektorbild selbst; es ist eine Intensitätsverteilung im kristallfesten Richtungsraum. ReciPro tastet diesen Richtungsraum mit einer flächentreuen Roşca–Lambert-Projektion ab und speichert die $+Z$- und $-Z$-Hemisphären als getrennte ebene Felder. Die flächentreue Abtastung verringert die Dichteverzerrung zwischen den Polen und dem Äquator.

In diesem Stadium hängt das Master-Pattern von der Kristallstruktur, der Beschleunigungsspannung, der Weglänge, der Energie sowie den Modellen für Rückstreuquelle und Absorption ab. Die Detektorgeometrie mit Musterzentrum und Schirmposition geht erst später ein.

---

## Monte-Carlo-Gewichte und Detektormuster

Um das gemessene EBSD-Muster nachzubilden, gewichtet ReciPro das Master-Pattern danach, wie viele rückgestreute Elektronen aus welcher Tiefe mit welcher Energie und in welcher Richtung austreten. Bezeichnet man das Transportgewicht für das Weglängenintervall $(t_{j-1},t_j]$ mit

$$W_j(E;\widehat{\mathbf s})$$

und die dem Detektorpixel $\mathbf p$ zugeordnete kristallfeste Richtung mit $\widehat{\mathbf s}(\mathbf p)$, so ergibt das Standardmodell für die Kombination der Beiträge vor weiteren Korrekturen die Intensität

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

als diskrete Summe über Energien und Weglängenintervalle. Lässt man die Argumente für Richtung und Energie weg, lautet der Intervallmittelwert

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

Die Monte-Carlo-Simulation verfolgt elastische und inelastische Streuung, Energieverlust und Austritt durch die Probenoberfläche. Für rückgestreute Elektronen ermittelt sie die Verteilungen von Tiefe, Energie und Austrittsrichtung. Als Quelltiefe kann die Tiefe des letzten inelastischen Ereignisses (Standard), des letzten Transportereignisses oder des letzten Dekohärenzereignisses dienen. Fehlt das gewählte Ereignis, wird das letzte Transportereignis herangezogen. Alle drei Modi verwenden die Austrittsenergie.

### Quelltiefe und Weglänge

Nach dem Reziprozitätstheorem wird das Master-Pattern für eine Richtung $\widehat{\mathbf s}$ als ebene Welle gelöst, die entlang $-\widehat{\mathbf s}$ einfällt, wobei die Kristalloberfläche für jede Richtung senkrecht zu $\widehat{\mathbf s}$ angenommen wird; seine Dickenkoordinate $t$ wird daher entlang der Austrittsrichtung gemessen. Die Monte-Carlo-Quelltiefe $z$ wird dagegen entlang der Normalen der gekippten Probenoberfläche gemessen. Mit $\mu=\cos\chi$, wobei $\chi$ der Winkel zwischen Austrittsrichtung und Oberflächennormale ist, liegt eine Quelle in der Tiefe $z$ entlang der Austrittsrichtung auf der Weglänge

$$t=\frac{z}{\mu}$$

von der Oberfläche entfernt. ReciPro passt die Tiefenverteilung für jedes Austrittsrichtungs-Bin und jede Energie mit einer Exponentialfunktion $\propto e^{-z/\lambda_z(E)}$ an, rechnet sie an jedem Detektorpixel mit dessen $\mu$ in $\lambda_t=\lambda_z/\mu$ um und integriert die innerhalb des Tiefenfelds normierte Verteilung über jedes Dickenintervall des Master-Patterns. In der obigen Summe verbindet $W_j$ das Gewicht dieses Weglängenintervalls mit der Verteilung von Energie und Austrittsrichtung. Das Gewicht jedes Pixels hängt sowohl von seinem $\mu$ als auch von $\widehat{\mathbf s}$ ab. Bei streifendem Austritt (kleines $\mu$) legen Elektronen aus derselben Quelltiefe einen längeren Weg zurück, sodass sich das Gewicht zu dickeren Schichten verschiebt.

Das automatisch gewählte Tiefenfeld endet beim 99,9. Perzentil der Weglänge $z/\mu$ der Elektronen, die den Detektor erreichen (auf zwei signifikante Stellen aufgerundet), und hat 40 Punkte, die zur Oberfläche hin dichter liegen.

---

## Modelle für Rückstreuquelle und Absorption

Mit **Nichtlokale Quelle** im EBSD-Simulator ersetzen Sie die oben beschriebene lokale Quelle durch eine nichtlokale. ReciPro integriert für jedes Strahlpaar den TDS-Beitrag über die rückwärtige Halbkugel

$$\pi/2\leq\theta\leq\pi$$

und erhält so die Matrix $U'_{\mathrm{back}}$. Ist $\boldsymbol\psi$ der Vektor der Strahlamplituden der reziproken Welle, so beträgt die Intensität je Weglängeneinheit $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. Die Integration dieser Intensität über die Weglänge ergibt das Master-Pattern.

Wenn **Nicht-lokale Absorption** im EBSD-Simulator aktiviert ist, wird das Absorptionspotential nicht nur als $U'_{\mathbf g-\mathbf h}$, sondern als nichtlokale Form behandelt, die von Richtung und Strahlpaaren abhängt. Dies kann die Genauigkeit verbessern, erfordert aber auch den Neuaufbau der Absorptionsmatrix für die Richtungen im Master-Pattern-Gitter und kann daher die Rechenzeit erheblich erhöhen.

---

## Praktische Parameter

- **Strahlzahl**: Zu wenige Strahlen lassen Kikuchi-Band-Details und die HOLZ-Band-Struktur verlieren. Niedrig indizierte Zonenachsen können mehrere hundert Strahlen erfordern.
- **Tiefen- und Energiefelder**: Sind diese gröber als die Variationsskala des Monte-Carlo-Gewichts $W_j(E;\widehat{\mathbf s})$, werden energieabhängige Bandbreiten und Channeling-Tiefen-Effekte herausgemittelt.
- **Detektorgeometrie**: Pattern-Zentrum, Schirmabstand und Probenkippung bestimmen die Abbildung $\widehat{\mathbf s}(\mathbf p)$, sodass sich das Detektorpattern ändern kann, selbst wenn das Master-Pattern unverändert bleibt.
- **Reziprozitäts-Interpretation**: Das Master-Pattern ist nicht das Detektorbild. Es wird erst nach der Monte-Carlo-Gewichtung und der Detektorprojektion zu einem Detektorpattern.
- Bei aktivierter Option **Nichtlokale Quelle** (Standard) gilt das nichtlokale Modell, bei deaktivierter Option das lokale. Beide Modelle berücksichtigen die Rückstreuung durch TDS.

## Siehe auch

- [Dynamische Berechnung (gemeinsamer Kern)](calculation.md)
- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [12. EBSD-Simulation](../../12-ebsd-simulation.md)
