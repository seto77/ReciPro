# CBED-Berechnung

CBED (konvergente Elektronenbeugung) behandelt jeden Punkt innerhalb der sondenformenden (Kondensor-)Blende als **partielle einfallende ebene Welle**, führt die [dynamische Berechnung](calculation.md) für jede Einfallsrichtung durch und ordnet die resultierenden Intensitäten an den entsprechenden Positionen in den Beugungsscheiben an.

---

## Darstellung des konvergenten Strahls

An der Eintrittsfläche lässt sich die konvergente Sonde als Summe ebener Wellen schreiben, unter Verwendung der Sondenposition $\mathbf R_0$, der Linsenphase $\chi(\mathbf K)$ und der Blendenfunktion $A(\mathbf K)$:

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

Dabei ist $\mathbf K$ die zur Probenoberfläche parallele Komponente des einfallenden Wellenvektors. Für eine ideale kreisförmige sondenformende Blende mit Konvergenz-Halbwinkel $\alpha$ und Elektronenwellenlänge $\lambda$ gilt

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

Eine repräsentative Linsenphase, mit Defokus $\Delta f$ und sphärischer Aberration $C_s$, lautet

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

Davon verwendet die CBED-Simulation von ReciPro nur den halben Konvergenzwinkel; Aberrationen sind nicht enthalten.

---

## Dynamische Berechnung für jede Richtung

Jedes $\mathbf K$ innerhalb der Blende wird als ein paralleler einfallender Strahl behandelt:

1. Bestimmen Sie den gebrochenen Referenzwellenvektor $\mathbf k_0(\mathbf K)$ aus $\mathbf K$ und der Probenoberflächennormalen.
2. Wählen Sie die reflektierten Strahlen mit der Reihungsgröße $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$ aus.
3. Bauen Sie die Strukturmatrix $\mathbf A$ auf und berechnen Sie die Transmissionskoeffizienten $T_{\mathbf g}(t;\mathbf K)$ bei der Dicke $t$.

---

## Zusammensetzen der Beugungsscheiben

Setzt man die Austrittswellen aller $\mathbf K$-Richtungen in die Beugungsebene ein, ergibt sich die Intensität innerhalb der durchgehenden Scheibe und der gebeugten Scheiben. Ist $\mathbf Q$ die Koordinate der Beugungsebene, so lassen sich positionsgemitteltes CBED oder Bedingungen geringer Kohärenz als inkohärente Intensitätssumme annähern:

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

ReciPro addiert auch dort Intensitäten, wo sich Scheiben überlappen; die Interferenz zwischen Scheiben wird nicht berechnet. Im LACBED-Modus gibt ReciPro nur die Scheibe des durchgehenden Strahls (000) aus und lässt Beiträge überlappender Nachbarscheiben weg.

---

## Was CBED zeigt

- Eine Änderung der Dicke verändert die Oszillationen im Scheibeninneren, die HOLZ-Linien und die Kossel–Möllenstedt-Streifen.
- Eine Änderung der Einfallsorientierung verändert, welche Reflexe stark angeregt werden.
- Eine Vergrößerung des Konvergenzwinkels verbreitert die Scheiben und kann Überlappungen sowie Informationen aus Laue-Zonen höherer Ordnung sichtbar machen.

---

## Praktische Parameter

- **Strahlzahl**: Starke Zonenachsenbedingungen und HOLZ-Linien-Details erfordern viele reflektierte Strahlen. Prüfen Sie, wie sich das Scheibeninnere ändert, wenn die maximale Bloch-Wellen-Zahl erhöht wird.
- **Winkelabtastung**: Ist die $\mathbf K$-Abtastung innerhalb der Blende zu grob, wird die Scheibenintensität körnig. Größere Konvergenzwinkel erfordern eine feinere Abtastung.

## Siehe auch

- [Dynamische Berechnung (gemeinsamer Kern)](calculation.md)
- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [7.3. CBED-Simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
