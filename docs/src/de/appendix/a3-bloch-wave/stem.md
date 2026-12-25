# STEM-Berechnung

Die STEM-Bildberechnung geht von derselben Darstellung der konvergenten Sonde aus wie [CBED](cbed.md). Der Unterschied liegt in der Observablen: CBED zeigt die Scheibenintensität in der Beugungsebene, während STEM die Sondenposition abtastet und an jeder Position die Intensität integriert, die in den gewählten Detektor gelangt.

---

## Observable

Sei $\mathbf R_0$ die Sondenposition, $\mathbf Q$ die Koordinate der Beugungsebene und $t$ die Probendicke. Ist die Detektorfunktion $D(\mathbf Q)$ innerhalb des Detektor-Winkelbereichs gleich 1 und außerhalb gleich 0, so lautet die elastische STEM-Intensität

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF, ABF, LAADF und HAADF entsprechen unterschiedlichen Wahlen der inneren und äußeren Winkel in $D(\mathbf Q)$. Eine Änderung des STEM-Detektorwinkels ändert daher die integrierte physikalische Größe; es ist nicht nur eine Anzeigeeinstellung.

---

## Beschleunigung über Fourier-Koeffizienten

Eine direkte Implementierung würde das dynamische Problem für jede abgetastete Sondenposition $\mathbf R_0$ erneut lösen. Der Ausdruck für die konvergente Sonde hat eine nützliche Struktur: die Abhängigkeit von $\mathbf R_0$ tritt als Phasenfaktor auf

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

Dies erlaubt es ReciPro, zuerst die zweidimensionalen Fourier-Koeffizienten des Bildes zu berechnen, anstatt $I_{\mathrm{STEM}}(\mathbf R_0)$ Punkt für Punkt zu berechnen. Konzeptionell gilt

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

sodass sich nach Kenntnis der Koeffizienten $F_{\mathbf g,\mathbf h}(t)$ das vollständige Rasterbild effizient durch eine inverse Fourier-Transformation rekonstruieren lässt.

Dies ist der Hauptvorteil von Bloch-Wellen-STEM für perfekte Kristalle mit kleinen Elementarzellen. Es kann viel schneller sein als die Wiederholung einer Multislice-Berechnung an jeder Sondenposition.

---

## Rekonstruktion eines reellen Bildes {#real-image-reconstruction}

Das Bild wird aus den Koeffizienten zurückgewonnen durch

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

Da $I(\mathbf r)$ eine reelle Intensität ist, müssen ihre Koeffizienten die hermitesche Symmetrie exakt erfüllen,

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

und die Menge der von allen Strahlpaaren erzeugten $\mathbf q$ ist unter $\mathbf q\rightarrow-\mathbf q$ abgeschlossen. Die Summe ist daher konstruktionsbedingt reell, und **jeder verbleibende Imaginärteil ist numerischer Fehler, keine Physik**.

In der Praxis bleibt ein kleiner Imaginärteil übrig, weil die Amplitude bei $\mathbf k+\mathbf q$ durch bilineare Interpolation auf dem endlichen quadratischen Gitter der Einfallsrichtungen gewonnen wird (siehe [Winkelabtastung der Sonde](#angular-sampling)). Dadurch unterscheiden sich $I(-\mathbf q)$ und $I(\mathbf q)^{*}$ um einen Betrag der Ordnung $h^{2}$, wobei $h$ der Winkelschritt ist. Auf dem am reziproken Gitter ausgerichteten Raster (**Gemeinsame Matrix** sowie **Je Richtung**, wenn alle verwendeten Reflexe darauf liegen) sind sowohl $\mathbf k$ als auch $\mathbf k+\mathbf q$ Rasterpunkte, sodass dieser Fehler nicht auftritt.

Schreibt man ein summiertes Pixel als $a+ib$, so besteht der korrekte Weg zum reellen Bild darin, den **Realteil** $a$ zu nehmen. Das ist die orthogonale Projektion auf die reelle Achse und identisch damit, zuerst die Koeffizienten zu symmetrisieren,

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

und erst danach zu summieren. Die Verwendung des Betrags $\sqrt{a^{2}+b^{2}}$ hat vier Nachteile. Für $a>0$ und $|b|\ll a$ beträgt er näherungsweise $a+b^{2}/(2a)$.

- Die Differenz $\sqrt{a^2+b^2}-a$ ist immer größer oder gleich null. Die Fehler können sich daher nicht durch entgegengesetzte Vorzeichen aufheben. Es entsteht eine systematische Abweichung.
- Bei festem $|b|$ wächst der relative Fehler mit abnehmendem positivem $a$. Besonders empfindlich sind **dunkle** Pixel. Der Fehler wirkt sich daher vor allem auf den Bildkontrast und weniger auf das Gesamtniveau aus.
- Die Betragsbildung hebt die Linearität auf. Das Gesamtbild kann von der Summe des elastischen Bildes und des TDS-Bildes abweichen, da im Allgemeinen $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$ gilt.
- Die Betragsbildung verdeckt negative Pixelwerte, die durch numerische Abschneidefehler oder durch die lokale Näherung des TDS-Detektorkerns entstehen können und als Warnung sichtbar bleiben sollten.

ReciPro rekonstruiert daher die elastischen, TDS- und STEM-EDX-Bilder aus dem Realteil und begrenzt erst nach der Unschärfe durch die Quellgröße auf null, sodass ein tatsächlich negatives Pixel bis dahin nachweisbar bleibt.

!!! note
    Bis Version 4.944 wurden die elastischen und TDS-Bilder über den Betrag summiert. Auf dem voreingestellten Winkelgitter liegt der Unterschied weit unterhalb jeder wahrnehmbaren Schwelle (siehe Tabelle unten); messbar wird er nur auf einem bewusst groben Gitter, und stets als geringfügige Aufhellung der dunklen Pixel.

---

## Eine Streumatrix für mehrere Einfallsrichtungen {#shared-matrix}

Bei der STEM-Methode **Gemeinsame Matrix** wird der Kristall in Atomschichten parallel zu einer Netzebene zerlegt. Dieser Abschnitt beschreibt nacheinander die elastisch gestreuten Wellen, die thermisch diffuse Streuung (TDS) und die Interpolation zwischen den Einfallsrichtungen.

**Elastisch gestreute Wellen.** Es seien $\mathbf g$ die reziproken Gittervektoren des zweidimensionalen Gitters der Schichten und $\boldsymbol\kappa$ ein Punkt in der ersten Brillouin-Zone. Die Wellen mit den transversalen Wellenvektoren $\boldsymbol\kappa+\mathbf g$ koppeln nur mit Wellen desselben $\boldsymbol\kappa$. Ist $\mathsf T_n$ die Streuung an der Schicht $n$ und $\mathsf P_n$ die freie Ausbreitung bis zur nächsten Schicht, so ist die Streumatrix für die Dicke $t$ deren Produkt in der Reihenfolge der Schichten:

$$\mathsf S(t)=\mathsf P_N\mathsf T_N\cdots\mathsf P_2\mathsf T_2\,\mathsf P_1\mathsf T_1$$

$\mathsf T_n$ ist die über die thermischen Schwingungen gemittelte Phasenänderung durch das projizierte Potential der Atome in der Schicht. Die Amplituden der austretenden Wellen für die einfallende Welle $\boldsymbol\kappa+\mathbf g_0$ bilden die Spalte $\mathbf g_0$ von $\mathsf S$. Eine Streumatrix liefert daher die austretenden Wellen für alle Einfallsrichtungen, deren transversale Wellenvektoren sich um einen reziproken Gittervektor unterscheiden. Für die gesamte Sonde ist die Streumatrix blockdiagonal mit einem Block für jedes $\boldsymbol\kappa$. Die Symmetrie des Kristalls verknüpft einige der Blöcke miteinander und verringert die Zahl der zu berechnenden Blöcke weiter.

Die vollständige Matrix $\mathsf S$ wird nicht benötigt. Nur die erforderlichen einfallenden Wellen werden mit schnellen Fourier-Transformationen (FFT) nacheinander durch die Schichten geführt. Die Eigenzustände des Produkts über eine Periode sind die Bloch-Wellen, die auch in der Tiefe periodisch sind. Die Höhen der Atome bleiben erhalten; die Streuung in Laue-Zonen höherer Ordnung ist daher enthalten, ohne dass deren Zahl gewählt werden muss.

Es sei $T_{\mathbf p,\mathbf K}(t)$ die Amplitude mit dem transversalen Wellenvektor $\mathbf p$ an der Austrittsfläche für die einfallende Welle $\mathbf K$. Die Fourier-Koeffizienten des elastischen Bildes ohne Fokusstreuung lauten

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

Dabei ist $L$ der Phasenfaktor der Linse. Jede Einfallsrichtung $\mathbf K$ des Gitters steht für den Bereich, der ihr am nächsten liegt (ihre Wigner-Seitz-Zelle, im Folgenden Zelle). Das Gewicht $w_{\mathbf K,\mathbf q}(\mathbf p)$ ist der Anteil dieser Zelle, in dem $\mathbf K$ und $\mathbf K+\mathbf q$ innerhalb der Blende und $\mathbf p$ innerhalb des Detektors liegen, wenn alle drei gemeinsam verschoben werden. $w_{\mathbf K}$ ist der Anteil der Zelle innerhalb der Blende. Abseits der Ränder sind die Gewichte 0 oder 1. Bei TDS und EDX geht nur die Blende in das Gewicht ein. Liegen die Einfallsrichtungen auf einem Gitter, dessen Schritte die reziproken Gittervektoren teilen, so liegen sowohl $\mathbf K$ als auch $\mathbf K+\mathbf q$ auf dem Gitter.

**Thermisch diffuse Streuung.** Es wird angenommen, dass die Atome unabhängig voneinander schwingen (Einstein-Modell). Der Anteil der am Atom $n$ thermisch gestreuten Elektronen, der schließlich in den Detektor gelangt, wird durch eine Matrix $\mathsf W_n(\tau)$ ausgedrückt, die von der Restdicke $\tau$ abhängt. Mit der auf das Atom $n$ einfallenden elastisch gestreuten Welle $\psi_n$ und der Tiefe $z_n$ des Atoms ist die TDS-Intensität

$$\begin{gathered}
I_{\mathrm{TDS}}(t)=\sum_n\langle\psi_n|\,\mathsf W_n(t-z_n)\,|\psi_n\rangle\\
\mathsf W_n(\tau)=\mathsf D_n(\tau)+\sum_{m}\mathsf G_{mn}^{\dagger}\,\mathsf W_m\!\left(\tau-(z_m-z_n)\right)\mathsf G_{mn}
\end{gathered}$$

$\mathsf D_n$ ist der Anteil, der ohne weitere thermische Streuung in den Detektor gelangt. $\mathsf G_{mn}$ beschreibt, wie sich die am Atom $n$ gestreute Welle bis zum Atom $m$ ausbreitet, an dem sie das nächste Mal thermisch gestreut wird. Die Summe über $m$ läuft über die Atome, die tiefer als $n$ liegen. $\mathsf D_n$ und $\mathsf G_{mn}$ verwenden dieselben periodischen Streumatrizen wie die elastisch gestreuten Wellen; die Beugung nach der thermischen Streuung ist daher enthalten. Rechnet man von kleiner zu großer Restdicke, werden alle Wege aufsummiert, ohne die Zahl der thermischen Streuereignisse zu begrenzen. In der Dichtematrixtheorie heißt dies Leiternäherung (ladder approximation; Dudarev et al., 1993). Bei EDX tritt an die Stelle des Anteils, der in den Detektor gelangt, die Zahl der Ionisationen innerer Schalen durch die gestreuten Elektronen.

**Interpolation zwischen den Einfallsrichtungen.** Die Antwort des Kristalls ändert sich meist langsam mit der Einfallsrichtung. Steht **Winkelauflösung** auf **Auto**, wird der Kristall nur für Einfallsrichtungen mit grober Schrittweite berechnet und dazwischen interpoliert. Die Phase der Linse und die Blende werden getrennt davon mit feiner Schrittweite integriert. Die grobe Schrittweite richtet sich nach der Probendicke, dem Konvergenzhalbwinkel, den Detektorwinkeln und den Reflexen der Laue-Zonen höherer Ordnung. Darin, dass die Antwort des Kristalls aus wenigen Einfallsrichtungen interpoliert wird, ähnelt das Verfahren dem PRISM-Algorithmus für Multislice-Rechnungen (Ophus, 2017).

**Probenoberflächen.** Beide Oberflächen werden als senkrecht zum Strahl angenommen. Steht die Netzebene parallel zu den Schichten nicht senkrecht zum Strahl, liegt das erste Atom in Atomsäulen, die durch eine Gittertranslation auseinander hervorgehen, verschieden tief unter der Oberfläche. ReciPro summiert nur die Fourier-Koeffizienten, die allen diesen Säulen gemeinsam sind. Das Bild ist dann ein Mittel über diese Tiefen und hängt kaum davon ab, welche Netzebene parallel zu den Schichten gewählt wird.

Schon frühere Arbeiten haben die Translationssymmetrie perfekter Kristalle in diesem Sinn genutzt. Findlay et al. (2003) beschreiben die Blockdiagonalisierung der Strukturmatrix für eine konvergente Sonde. Watanabe et al. (2004) beschränken die einfallenden Wellen einer STEM-Rechnung auf die erste Brillouin-Zone und nutzen außerdem die zweidimensionale Punktgruppe. Sinkler und Marks (2010) verwenden die nicht zentralen Spalten der Streumatrix für die Präzessions-Elektronenbeugung.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- S. L. Dudarev, L.-M. Peng, M. J. Whelan, *Phys. Rev. B* **48** (1993) 13408–13429. [doi:10.1103/PhysRevB.48.13408](https://doi.org/10.1103/PhysRevB.48.13408)
- C. Ophus, *Adv. Struct. Chem. Imaging* **3** (2017) 13. [doi:10.1186/s40679-017-0046-1](https://doi.org/10.1186/s40679-017-0046-1)

---

## Winkelabtastung der Sonde {#angular-sampling}

Dieser Abschnitt beschreibt das quadratische Raster, das **Je Richtung** verwendet, wenn der Strahl nicht entlang einer Zonenachse senkrecht zur Probenoberfläche einfällt oder wenn einige der verwendeten HOLZ-Reflexe nicht auf dem ausgerichteten Raster liegen. **Gemeinsame Matrix** und in allen anderen Fällen auch **Je Richtung** verwenden ein am reziproken Gitter ausgerichtetes Raster, bei dem die Ränder der Blende und des Detektors nach ihrer Fläche eingehen (siehe [oben](#shared-matrix)). Auch dort bestimmt eine feste Schrittweite, wie fein die Einfallsrichtungen der konvergenten Sonde abgetastet werden. Die Tabelle unten wurde mit einer früheren Version auf dem quadratischen Raster berechnet.

Der einfallende Kegel wird auf einem quadratischen Richtungsgitter mit Schrittweite $\Delta\alpha$ (**Winkelauflösung** in den STEM-Optionen) abgetastet und überdeckt den Konvergenz-Halbwinkel $\alpha$ mit einem kleinen Rand. Die Zahl der Unterteilungen entlang einer Achse ist

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

sodass die Zahl der Richtungen — und damit der zu lösenden Eigenwertprobleme — wie $N^{2}$ wächst. Dieses Gitter hat nichts mit der Zahl der Rasterpunkte zu tun: es diskretisiert die *Richtungen innerhalb der Sonde*, nicht die *Positionen der Sonde*.

Die Interpolation auf diesem Gitter ist die Hauptquelle des oben beschriebenen hermiteschen Residuums. Das Residuum eignet sich daher als Indikator für die Winkelabtastung. Die folgenden Werte stammen aus numerischen Simulationen für SrTiO₃ [001] bei 200 kV mit $\alpha=25$ mrad, 128 Strahlen und 32×32 Rasterpunkten nach einem früheren Verfahren zur Strahlauswahl. „Residuum“ bezeichnet $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ bezogen auf $I(\mathbf 0)$. Die letzten beiden Spalten schätzen die relative systematische Abweichung durch die Betragsbildung ab. Angegeben ist $\sqrt{1+r^2}-1$ mit $r=\max|b|/\max|a|$. Die beiden Maxima werden unabhängig voneinander bestimmt.

| $N$ | Gitterpunkte | Elastisches Residuum | TDS-Residuum | Betragsfehler, elastisch | Betragsfehler, TDS |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

In diesem Beispiel ergibt die automatische Winkelauflösung von „Je Richtung“, 0,4 mrad ($N=132$), ein kleines Residuum. Das Residuum ist ein Maximum über alle $\mathbf q$ und fällt daher nicht völlig glatt ab. Ein kleines Residuum allein zeigt nicht, dass die Strahlbasis, die Abtastung der Detektorränder oder das TDS-Modell ausreicht; prüfe diese getrennt.

---

## TDS und detektorselektierte Absorption

Bei HAADF-STEM ist die inelastische Komponente aus der thermisch diffusen Streuung (TDS) oft die Hauptquelle des Bildkontrasts. **Je Richtung** behandelt TDS als die Menge an Intensität, die aus dem elastischen Kanal in einen gewählten Winkelbereich entfernt wird, dargestellt durch ein Absorptionspotential. Die Gleichungen dieses und des nächsten Abschnitts gelten für „Je Richtung“. Zu „Gemeinsame Matrix“ siehe [oben](#shared-matrix).

Für einen Detektor-Winkelbereich $\theta_1\leq\theta\leq\theta_2$ lässt sich der detektorselektierte Absorptions-Streufaktor konzeptionell schreiben als

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

Hier ist $F_{\kappa}$ der Integrand des absorptiven Streufaktors in [Anhang A3.1](calculation.md). Der Ausdruck hängt nur vom Differenzvektor $\mathbf g$ ab und ist daher die lokale Näherung. Wählt man diesen Bereich passend zu einem BF-, ADF- oder HAADF-Detektor, so wird der TDS-Beitrag ausgewertet, der in diesen Detektor gelangt.

Die STEM-TDS-Intensität ist das Dickenintegral der detektorselektierten Absorption:

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

wobei $\widehat W_{\mathrm{det}}$ die detektorselektierte TDS darstellt. Sind die Bloch-Wellen-Eigenwerte und -Eigenvektoren bekannt, lässt sich dieses $z$-Integral analytisch behandeln. Auch eine numerische Schichtintegration ist möglich, und ReciPro verwendet je nach Berechnungsmodus den geeigneten Ansatz.

---

## Lokale und nichtlokale Absorption {#local-nonlocal}

Das Absorptionspotential kann auf zwei Hauptarten behandelt werden.

| Form | Bedeutung | Merkmal |
|------|---------|---------|
| Lokale Näherung | Verwendet ein Absorptionspotential $U'(\mathbf r)$, das nur von der Position abhängt. | Meist wirksam und schnell für breite ADF-/HAADF-Detektoren. |
| Nichtlokale Form | Verwendet $U'(\mathbf r,\mathbf r')$ oder Matrixelemente $U'_{\mathbf g,\mathbf h}$, die von Paaren ein- und auslaufender Wellen abhängen. | Genauer für schmale Detektoren, schwere Elemente oder niedrige Beschleunigungsspannungen, aber deutlich aufwendiger. |

In der lokalen Näherung lassen sich die Matrixelemente aus Differenzen reziproker Vektoren wie $U'_{\mathbf g-\mathbf h}$ auswerten. In der nichtlokalen Form erfordert jedes Paar $(\mathbf g,\mathbf h)$ eine eigene Winkelintegration, sodass der Aufwand mit der Strahlzahl rasch wächst.

Das Absorptionspotential beschreibt die Schwächung der elastischen Welle, der Detektorkern, wie viel diffuse Intensität in einen bestimmten Detektor gelangt. „Je Richtung“ verwendet standardmäßig für beides die lokale Näherung und berechnet die Beugung der Elektronen nach der diffusen Streuung nicht. „Gemeinsame Matrix“ verwendet dieses Absorptionspotential nicht: Der Verlust der elastisch gestreuten Wellen durch thermische Streuung steckt in der thermischen Mittelung der Streuung $\mathsf T_n$ jeder Schicht. Zu den Intensitätsunterschieden zwischen den beiden Methoden siehe [Genauigkeit und Grenzen](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Geltungsbereich von Bloch-Wellen-STEM

Bloch-Wellen-STEM ist schnell für hochperiodische, perfekte Kristalle und eignet sich gut für systematische Vergleiche von Dicke, Defokus und Detektorwinkeln. Für Defekte, große Superzellen oder nichtperiodische Strukturen können Methoden wie Frozen-Phonon-Multislice geeigneter sein, da sie nicht auf derselben Annahme einer kleinen periodischen Zelle beruhen.

In ReciPro versteht man STEM am einfachsten wie folgt: man beginnt mit derselben konvergenten Welle wie bei CBED und ersetzt dann die Beugungsscheiben-Observable durch eine Detektorintegration über die Beugungsebene.

---

## Praktische Parameter

- **Detektorwinkel**: BF / ABF / ADF / HAADF sind Definitionen von $D(\mathbf Q)$ und $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- **Strahlzahl**: Bei „Je Richtung“ reagieren hochfrequente Bildanteile und Channeling empfindlich auf **Wellen**. „Gemeinsame Matrix“ wählt den Bereich der Wellen automatisch.
- **Dickenschritt** — Bei „Je Richtung“ die Schichtdicke halbieren und die Ergebnisse vergleichen. „Gemeinsame Matrix“ wählt die Tiefenschritte automatisch.
- **Winkelauflösung**: Normalerweise **Auto** verwenden. Ein fester Wert legt die Schrittweite zwischen den Einfallsrichtungen fest (siehe [Winkelabtastung der Sonde](#angular-sampling)). Die Anzahl der Richtungen wächst umgekehrt proportional zum Quadrat der Schrittweite; bei **Je Richtung** hat diese Einstellung daher den größten Einfluss auf die Rechenzeit.
- **TDS-Modell**: Für HAADF-$Z$-Kontrast ist der TDS-Term ebenso wichtig wie der elastische Term.

## Siehe auch

- [Dynamische Berechnung (gemeinsamer Kern)](calculation.md)
- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [9.2. STEM-Simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md)
