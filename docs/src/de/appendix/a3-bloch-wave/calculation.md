# Dynamische Berechnung (gemeinsamer Kern)

Diese Seite beschreibt den gemeinsamen **dynamischen Bloch-Wellen-(Bethe-)Streukern** von ReciPros Beugungs- und Abbildungssimulatoren. Die methodenspezifischen Protokolle sind hier beschrieben:

- [Parallelstrahl-SAED](#parallel-beam-saed)
- [HRTEM-Bildentstehung](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Zur zugrunde liegenden Theorie siehe [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md).

---

## Konstanten

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : relativistischer Korrekturfaktor; $E$ : Beschleunigungsspannung; $m_0$, $m$ : Ruhe- und relativistische Elektronenmasse.
- $\Omega$ : Elementarzellenvolumen.
- $k_{vac}$ : Wellenzahl des Elektrons im Vakuum.

---

## Kristallpotential für die elastische Streuung

Wir verwenden die Phasenkonvention aus Anhang A2. Für die Zeile $\mathbf g$ und die Spalte $\mathbf h$ steht in den folgenden Ausdrücken $\mathbf g-\mathbf h$. Mit dem Besetzungsgrad $o_k$ des Atoms $k$ an der Position $\mathbf r_k$ lautet der Fourier-Koeffizient des elastischen Kristallpotentials

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

Für den **atomaren Streufaktor** neutraler Atome verwendet ReciPro standardmäßig das Kirkland-Modell. Mit $q_K=|\mathbf g|=2s$ und den elementspezifischen Koeffizienten $a_i,b_i,c_i,d_i$ gilt

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Die Kirkland-Koeffizienten setzen $q_K$ in Å⁻¹ voraus und liefern $f_k$ in Å. Die Näherung nach Peng mit fünf Gaußfunktionen (bei Ionen der endliche Anteil) lautet

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

$T_k$ ist der **Debye-Waller-Faktor (Temperaturfaktor)**. Für einen isotropen Temperaturfaktor $M_k$ gilt

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

und für einen anisotropen atomaren Auslenkungstensor $\mathbf U$

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

mit der quadratischen Form

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

Die kartesischen Komponenten von $\mathbf g$ ergeben sich aus den reziproken Basisvektoren und den Miller-Indizes:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    Die in der Tabelle **Reflexdetails** des Beugungssimulators angezeigten Werte von $U_{\mathbf g}$ und $V_{\mathbf g}$ sind die Rohwerte *vor* Anwendung des relativistischen Faktors $\gamma$.

---

## Absorptionspotential (thermisch diffuse Streuung)

Das imaginäre (Absorptions-)Potential, das die thermisch diffuse Streuung (TDS) berücksichtigt, lautet

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

mit dem **Absorptions-Streufaktor** — einem Integral, das den elastischen Streufaktor $f_e$ über die Ewald-Kugel faltet:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Dabei ist $\mathbf K$ der *gestreute* Wellenvektor, der über die Kugel $|\mathbf K| = k_{vac}$ mit dem Raumwinkelelement $\mathrm d\Omega$ läuft. Mit dem Streuvektor $\mathbf K-\mathbf k_{vac}$ lauten die beiden Argumente $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ und $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$. ReciPro wertet das Integral numerisch per Gauß-Legendre-Quadratur aus. Für die TDS eines ringförmigen STEM-Detektors oder die rückgestreute TDS bei EBSD wird **derselbe Integrand** stattdessen über den Winkelbereich des Detektors (Ring oder rückwärtige Halbkugel) integriert.

!!! note "Atome mit anisotropen Auslenkungsparametern"
    Die Absorption im Eigenwertproblem verwendet die lokale Form des obigen Integrals, in der $\mathbf g$ und $\mathbf h$ durch $\pm\mathbf G/2$ mit $\mathbf G=\mathbf g-\mathbf h$ ersetzt sind, sodass sie nur von $\mathbf G$ abhängt. Für Atome mit einem anisotropen Auslenkungstensor $\mathbf U_k$ verwenden die Rechnungen mit parallelem Strahl (SAED), HRTEM, Präzession (PED), CBED und STEM anstelle des Skalars $M_k$ den Tensor für jeden Streuvektor. Der Beitrag des Atoms $k$ einschließlich seines Debye-Waller-Faktors ist

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    Der Wert hängt außer von $\mathbf G$ auch von der Strahlrichtung ab.

    - **PED** : wird für jede Strahlrichtung berechnet. Das für die gemittelten Reflexe angezeigte $U'_g$ ist der Wert an der Präzessionsachse.
    - **CBED** und die STEM-Methode **Je Richtung** : wird für Strahlrichtungen im Abstand von 8 mrad berechnet und dazwischen interpoliert. In Tests lag die Abweichung von einer Rechnung für jede Richtung bei den CBED-Reflexintensitäten unter 0,001 % (relativer RMS-Wert) und bei STEM-Bildern unter 0,0001 %. Das $U'_g$ in den **Reflexdetails** für CBED ist der Wert in der Scheibenmitte.
    - Detektorkerne der STEM-Methode **Je Richtung** : Der Kern des ringförmigen TDS-Signals verwendet ebenfalls den Tensor. Im EDX-Ionisationskern gehen die Auslenkungen nur über den Debye-Waller-Faktor von $\mathbf G$ ein, sodass der Skalar in Richtung von $\mathbf G$ dort exakt ist.
    - Die STEM-Methode **Gemeinsame Matrix** : verwendet dieses Absorptionspotential nicht und arbeitet immer mit den Auslenkungstensoren (siehe [STEM-Berechnung](stem.md#shared-matrix)).

    Ist **Optionen ▸ Vollen Auslenkungstensor für die Absorption verwenden** aus, wird im ganzen Integral (und im Detektorkern der STEM-Methode **Je Richtung**) der Skalar $M_k$ in Richtung von $\mathbf G$ verwendet. Diese Form ist nicht die Varianz eines thermisch ausgelenkten Potentials, sodass die Absorptionsmatrix bei stark anisotropen Atomen unphysikalische negative Eigenwerte haben kann. Die Option ändert EBSD, ALCHEMI und Kikuchi-Linien, die STEM-Methode **Gemeinsame Matrix**, den EDX-Ionisationskern und das $U'_g$ in den kinematischen **Reflexdetails** nicht. Die EDX-Karten von **Je Richtung** ändern sich dagegen über die Ausbreitung der Sonde.

Der elastische Faktor $f_{e,k}$ im Integranden ist:

- **Neutrale Atome mit $Z = 1\text{–}86$** : für $0 \le s \le 6$ Å⁻¹ das aus ersten Prinzipien berechnete $f_e$ von **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); siehe die [Streufaktor-Seite](../a2-beam-interaction/scattering-factor.md)); jenseits von $s = 6$ Å⁻¹ die **Mott-Bethe-Beziehung**, direkt mit dem Waasmaier-Kirfel-Röntgenfaktor $f_0(s)$ ausgewertet. Der Sprung an der Grenze beträgt für Si, Fe und Au 0,005–0,041 %.
- **$Z = 87\text{–}98$** : bei kleinem $s$ die **Peng-5-Gauß-Anpassung**, die zwischen $1{,}5$ und $2{,}5$ Å⁻¹ glatt in die Mott-Bethe-Beziehung übergeht.
- **Atome, denen ein Ion zugewiesen ist** : der Faktor des neutralen Atoms, selbst wenn im Hauptfenster **Optionen ▸ Ionische Streufaktoren verwenden** eingeschaltet ist. Diese Option ändert nur die elastischen Koeffizienten $U_g$. Die großen Winkel, die das Integral bestimmen, spüren die Kernladung, nicht die Ionenladung.

Die Mott-Bethe-Beziehung wird bei großem $s$ verwendet, weil eine Gauß-Summe jenseits von $s \gtrsim 2$ Å⁻¹ viel schneller abfällt als das wahre $f_e$ (das wie $1/s^2$ abnimmt). Bei der Rückstreuung liegt $s$ in der Größenordnung von $k_{vac}$ (etwa 40 Å⁻¹ bei 200 kV), und eine Gauß-Summe allein würde den Streufaktor um viele Größenordnungen unterschätzen.

!!! note "Wie viel der Mott-Bethe-Ausläufer ausmacht"
    Der Teil jenseits von $s = 6$ Å⁻¹ trägt 1,3–4,7 % zu $f'(0)$ bei (Si, Fe und Au; 20 kV und 80–300 kV). Ein anderes Modell des Streufaktors in diesem Bereich ändert $f'$ nur um 0,04–0,43 % von $f'(0)$. Die Temari-Tabellen sind berechnete Werte, die ohne zertifizierte Fehlerschranke veröffentlicht sind.

Die Koeffizienten $U^{C}$ und $U'$ sind die Einträge der Strukturmatrix $\mathbf A$ in [Anhang A3](index.md).

---

## Von der Eigenlösung zur gebeugten Intensität

Die Diagonalisierung der Strukturmatrix (siehe [Anhang A3](index.md)) liefert die Eigenwerte $\lambda^{(j)}$ und die Bloch-Wellen-Amplituden $C_{\mathbf g}^{(j)}$. Die Wellenamplituden an der Austrittsfläche — die **Transmissionskoeffizienten** $T_{\mathbf g}$ — bei der Probendicke $t$ lauten

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

oder, komponentenweise,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : die Gewichtungs-(Anregungs-)Koeffizienten jeder Bloch-Welle, festgelegt durch die Randbedingung an der Eintrittsfläche.
- $t$ : Probendicke.

Die gebeugte Intensität des Strahls $\mathbf g$ ist dann

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Parallelstrahl-SAED-Berechnung { #parallel-beam-saed }

Gewöhnliche SAED (Feinbereichs-Elektronenbeugung) wird als **Parallelstrahlbeugung** mit einer einzigen Einfallsrichtung behandelt und wie folgt berechnet.

1. Verwenden Sie Kristallorientierung, Beschleunigungsspannung, Wellenlänge, Kameralänge und Detektorgeometrie, um den einfallenden Vakuum-Wellenvektor $\mathbf k_{vac}$ und die Detektorebene zu definieren.
2. Wenden Sie die Brechungskorrektur aus dem mittleren inneren Potential $U_0$ an und erhalten Sie den Kristall-Referenzwellenvektor $\mathbf k_0$.
3. Zählen Sie die in Frage kommenden reziproken Gittervektoren $\mathbf g$ auf und bewerten Sie ihren Abstand von der Ewald-Kugel über Größen wie $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ und den Anregungsfehler $S_g$.
4. Berechnen Sie die Intensität jedes Reflexes mit dem gewählten Intensitätsmodus (siehe [7.1. SAED-Simulation](../../7-diffraction-simulator/1-saed-simulation.md#intensitätsberechnung)). Die **Dynamische Theorie** verwendet $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ aus dem Bloch-Wellen-Kern dieser Seite.
5. Projizieren Sie die Richtung von $\mathbf k_0+\mathbf g$ auf die Detektorebene und zeichnen Sie sie als Beugungsreflex.

Bei PED wird diese Berechnung für jede Strahlrichtung der Präzession wiederholt, und die Intensitäten werden integriert.

---

## Mittleres inneres Potential und Brechung

Wenn das Elektron aus dem Vakuum in den Kristall eintritt, verändert das mittlere innere Potential $U_0$ seine Wellenzahl geringfügig. Die zur Oberfläche parallele Komponente ist durch die Randbedingung festgelegt, sodass sich der Vakuum-Wellenvektor $\mathbf k_{vac}$ und der Kristall-Referenzwellenvektor $\mathbf k_0$ schreiben lassen als

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

wobei $x$ die Korrektur entlang der Oberflächennormalen ist. Sie ergibt sich aus

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Dieses $\mathbf k_0$ wird für $P_g$, $Q_g$, die Anregungsfehler und die Strukturmatrix $\mathbf A$ auf der [Übersichtsseite](index.md) verwendet. Das Absorptionspotential besitzt außerdem eine $\mathbf g=\mathbf 0$-Komponente, $U'_0$, die als gemeinsame mittlere Abschwächung für die durch den Kristall laufenden Wellen wirkt.

---

## Strahlauswahl

Die endliche Strahlmenge $\{\mathbf g\}$ der Bloch-Wellen-Berechnung wird in aufsteigender Reihenfolge ausgewählt nach

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

was Strahlen mit kurzen reziproken Gittervektoren bevorzugt, die zugleich nahe an der Ewald-Kugel liegen. Bei STEM-Simulationen werden die Strahlen anders ausgewählt ([9.2. STEM-Simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

Kandidaten sind höchstens etwa $8N$ Reflexe, die ein Kriterium für die Nähe zur Ewald-Kugel erfüllen und vom Ursprung aus nach außen gesammelt werden. $N$ ist die angeforderte Zahl der Strahlen einschließlich des einfallenden Strahls. Standardmäßig werden an der Auswahlgrenze alle Strahlen gemeinsam aufgenommen, deren Bewertungen innerhalb einer Toleranz übereinstimmen. Daher kann die Zahl der Strahlen $N$ überschreiten. Ein größeres $N$ lockert das Kriterium für die Nähe zur Ewald-Kugel nicht; der Einfluss dieses Kriteriums lässt sich daher durch einen Vergleich verschiedener $N$ nicht erkennen. Wird derselbe Kristall mit einer anderen Zelle beschrieben (zum Beispiel eine F-Zelle als P1), kann sich die Strahlmenge ändern. STEM verwendet eine andere Regel; siehe [9.2. STEM-Simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Starke Zonenachsenbedingungen und CBED-Muster mit HOLZ-Linien-Details können mehrere hundert Strahlen erfordern, während Bedingungen abseits der Zonenachse bereits mit weniger Strahlen konvergieren können.

---

## Wahl des Lösers

Die Transmissionskoeffizienten werden mit einer von zwei Methoden berechnet, die dieselbe Bethe-Gleichung lösen.

| Methode | Merkmal | Verwendung |
|--------|---------|-------------|
| Eigenwertmethode | Diagonalisiert die Strukturmatrix $\mathbf A$ und erhält die Eigenwerte $\lambda^{(j)}$ und Eigenvektoren $C_{\mathbf g}^{(j)}$. Die Dickenabhängigkeit wird anschließend über $e^{2\pi i\lambda^{(j)}t}$ ausgewertet. | SAED, PED, HRTEM, ALCHEMI und EBSD; STEM mit **Je Richtung**; CBED mit der Einstellung **Eigenproblem** unter **Löser** |
| Matrix-Exponential-Methode | Wertet direkt die Streumatrix $\exp(2\pi i\mathbf A t)$ aus. | CBED mit der Einstellung **Auto** (Standard) oder **Matrix exponential** unter **Löser** |

**Auto** bei CBED wechselt unter bestimmten Bedingungen zur Eigenwertmethode (siehe [7.3. CBED-Simulation](../../7-diffraction-simulator/3-cbed-simulation.md)). STEM mit **Gemeinsame Matrix** (Standard) verwendet keine der beiden Methoden: Die Wellen durchlaufen die Atomschichten nacheinander (siehe [Berechnungsmethoden](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Konvergenzprüfungen

Um zu prüfen, ob die Strahlmenge groß genug ist, betrachten Sie die relative Änderung, wenn die Strahlzahl von $N-\Delta N$ auf $N$ erhöht wird:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Vergleichen Sie bei STEM die Bildintensität für jeden Detektorwinkelbereich, bei CBED das Innere der Scheiben und die HOLZ-Linien und bei EBSD die Kikuchi-Band-Breiten und den Untergrund im Master-Pattern.

---

## Siehe auch

- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [7.1. SAED-Simulation](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED-Simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Beugungssimulator](../../7-diffraction-simulator/index.md)
