# HRTEM-Bildentstehung

Das HRTEM-Bild entsteht aus der Wellenfunktion an der Austrittsfläche — den Transmissionskoeffizienten $T_{\mathbf g}$ aus dem [dynamischen Kern](calculation.md) —, indem diese durch die Objektivlinse geführt wird. ReciPro bietet zwei Modelle: die schnelle **quasi-kohärente** Näherung und das Modell des **Transmissions-Kreuzkoeffizienten (TCC)**, das die Interferenz zwischen allen Strahlenpaaren beibehält. Zu den Einstellungen siehe die Seite [HRTEM-Simulator](../../9-hrtem-stem-simulator/1-hrtem-simulation.md).

---

## Symbole

| Symbol | Bedeutung |
|--------|---------|
| $\mathbf R$ | X–Y-Komponente im Realraum (Bildebene) |
| $\mathbf K$ | X–Y-Komponente des einfallenden Wellenvektors |
| $\mathbf G, \mathbf H$ | X–Y-Komponenten reziproker Gittervektoren |
| $\mathbf u$ | Ortsfrequenz (z. B. $\mathbf K+\mathbf G$) |
| $\chi(\mathbf u)$ | Linsenaberrationsfunktion |
| $A(\mathbf u)$ | Objektivblendenfunktion |
| $\Delta f$ | Defokuswert |
| $C_s$ | Koeffizient der sphärischen Aberration |
| $C_c$ | Koeffizient der chromatischen Aberration |
| $\beta$ | Beleuchtungs-Halbwinkel (endliche Quellgröße) |
| $\Delta E$ | **Standardabweichung** (rms) der Energiefluktuation des Elektrons. Das GUI-Feld **ΔV** erwartet die Halbwertsbreite (FWHM), daher gilt $\Delta E = \mathrm{FWHM}/(2\sqrt{2\ln 2})$ |
| $\Delta_0$ | Standardabweichung der (gaußförmigen) Defokus-Streuung, $\Delta_0 = C_c\,\Delta E / E$ |

---

## Linsenaberrationsfunktion und Blende

$$\chi(\mathbf u) = \pi\lambda\Delta f\, u^2 + \tfrac{1}{2}\pi\lambda^3 C_s\, u^4 = \pi\lambda u^2\!\left(\Delta f + \tfrac{1}{2}\lambda^2 C_s u^2\right)$$

$$A(\mathbf u) = \begin{cases} 1 & (\mathbf u\ \text{inside the objective aperture})\\[2pt] 0 & (\mathbf u\ \text{outside the objective aperture})\end{cases}$$

---

## Quasi-kohärentes Modell

Jeder gebeugte Strahl wird durch die Linsenübertragung moduliert und durch Kohärenz-Einhüllende gedämpft, dann kohärent aufsummiert.

$$I(\mathbf R) = |\psi(\mathbf R)|^2$$

$$\psi(\mathbf R) = \sum_{\mathbf g} T_{\mathbf g}\,\exp\!\left[2\pi i(\mathbf K+\mathbf G)\cdot\mathbf R\right]\exp\!\left[-i\chi(\mathbf K+\mathbf G)\right]A(\mathbf K+\mathbf G)\,E_c(\mathbf K+\mathbf G)\,E_s(\mathbf K+\mathbf G)$$

mit den **zeitlichen** und **räumlichen Kohärenz-Einhüllenden**

$$E_c(\mathbf u) = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\, u^2\right)^2\right], \qquad E_s(\mathbf u) = \exp\!\left[-\pi^2\beta^2 u^2\!\left(\Delta f + \lambda^2 C_s u^2\right)^2\right]$$

---

## Modell des Transmissions-Kreuzkoeffizienten (TCC)

Dieses Modell behandelt die partielle Kohärenz jedes Strahlenpaars $(\mathbf g, \mathbf h)$, das über den Transmissions-Kreuzkoeffizienten interferiert. Die beiden Einhüllenden werden multipliziert; die Kopplung zwischen Fokusstreuung und Beleuchtungswinkelstreuung wird daher vernachlässigt, ebenso die Wirkung der Beleuchtungswinkelstreuung am Rand der Objektivblende.

$$I(\mathbf R) = \sum_{\mathbf g}\sum_{\mathbf h} T_{\mathbf g}\,T_{\mathbf h}^{*}\,\exp\!\left[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R\right]\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)$$

$$\mathrm{TCC}(\mathbf u, \mathbf u') = A(\mathbf u)\,A(\mathbf u')\,\exp\!\left[-i\{\chi(\mathbf u)-\chi(\mathbf u')\}\right]E_c(\mathbf u, \mathbf u')\,E_s(\mathbf u, \mathbf u')$$

mit den **gemischten** Kohärenz-Einhüllenden

$$E_c(\mathbf u, \mathbf u') = \exp\!\left[-\tfrac{1}{2}\left(\pi\lambda\Delta_0\right)^2\!\left(u^2 - u'^2\right)^2\right]$$

$$E_s(\mathbf u, \mathbf u') = \exp\!\left[-\pi^2\beta^2\left\{\Delta f(\mathbf u-\mathbf u') + \lambda^2 C_s\!\left(u^2\mathbf u - u'^2\mathbf u'\right)\right\}^2\right]$$

Setzt man $\mathbf u' = \mathbf 0$ — Interferenz des Strahls $\mathbf u$ mit dem transmittierten Strahl —, erhält man die Einhüllenden $E_c(\mathbf u)$ und $E_s(\mathbf u)$ des quasi-kohärenten Modells zurück.

---

## Senkung des Rechenaufwands des TCC-Modells

Strahlen außerhalb der Objektivblende ($A=0$) tragen nicht bei, sodass die Summe **nur über die Strahlen innerhalb der Blende ($A=1$)** läuft. Außerdem ist der TCC hermitesch,

$$\mathrm{TCC}(\mathbf u', \mathbf u) = \mathrm{TCC}(\mathbf u, \mathbf u')^{*}$$

sodass die Terme $(\mathbf g,\mathbf h)$ und $(\mathbf h,\mathbf g)$ zueinander komplex konjugiert sind und ihre Summe dem Doppelten des Realteils entspricht. Sobald den Strahlen eine beliebige Ordnung zugewiesen ist, reduziert sich die Doppelsumme auf die Diagonalterme ($\mathrm{TCC}(\mathbf u,\mathbf u)=A(\mathbf u)^2$) plus das obere Dreieck, was die Zahl der $\mathrm{TCC}$-Auswertungen etwa halbiert:

$$I(\mathbf R) = \sum_{\mathbf g} |T_{\mathbf g}|^2\,A(\mathbf K+\mathbf G)^2 \;+\; 2\sum_{\mathbf g}\sum_{\mathbf h > \mathbf g} \mathrm{Re}\!\left\{ T_{\mathbf g}T_{\mathbf h}^{*}\,\exp[2\pi i(\mathbf G-\mathbf H)\cdot\mathbf R]\,\mathrm{TCC}(\mathbf K+\mathbf G,\ \mathbf K+\mathbf H)\right\}$$

---

## Siehe auch

- [Dynamische Berechnung (gemeinsamer Kern)](calculation.md) — der gemeinsame Bloch-Wellen-Kern und die Transmissionskoeffizienten $T_{\mathbf g}$
- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [9.1. HRTEM-Simulation](../../9-hrtem-stem-simulator/1-hrtem-simulation.md)
