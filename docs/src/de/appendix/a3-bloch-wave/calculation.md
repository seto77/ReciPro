# Dynamische Berechnung (gemeinsamer Kern)

ReciPros Beugungs- und Abbildungssimulatoren teilen sich einen gemeinsamen **dynamischen Bloch-Wellen-(Bethe-)Streukern**, der auf dieser Seite beschrieben wird (Kristallpotential, Debye–Waller- und Absorptionsterme, das Eigenwertproblem, die Transmissionskoeffizienten und die Intensitäten). Die methodenspezifischen Protokolle bauen auf diesem Kern auf:

- [Parallelstrahl-SAED](#parallel-beam-saed)
- [HRTEM-Bildentstehung](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Zur zugrunde liegenden Theorie (Schrödinger-Gleichung, Blochsches Theorem, Bethes dynamische Gleichung, das Eigenwertproblem und die Ewald-Kugel-Definitionen) siehe [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md).

---

## Konstanten

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : relativistischer Korrekturfaktor; $E$ : Beschleunigungsspannung; $m_0$, $m$ : Ruhe- und relativistische Elektronenmasse.
- $\Omega$ : Elementarzellenvolumen.
- $k_{vac}$ : Wellenzahl des Elektrons im Vakuum.

---

## Kristallpotential für die elastische Streuung

Wir verwenden die Phasenkonvention aus Anhang A2. Für die Zeile $\mathbf g$ und die Spalte $\mathbf h$ steht in den folgenden Ausdrücken $\mathbf g-\mathbf h$. Die Implementierung übergibt die umgekehrte Differenz $\mathbf h-\mathbf g$ und verwendet im Exponenten ein positives Vorzeichen. Mit dem Besetzungsgrad $o_k$ des Atoms $k$ an der Position $\mathbf r_k$ lautet der Fourier-Koeffizient des elastischen Kristallpotentials

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

Für den **atomaren Streufaktor** neutraler Atome verwendet ReciPro standardmäßig das Kirkland-Modell. Mit $q_K=|\mathbf g|=2s$ und den elementspezifischen Koeffizienten $a_i,b_i,c_i,d_i$ gilt

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

Die Kirkland-Koeffizienten setzen $q_K$ in Å⁻¹ voraus und liefern $f_k$ in Å. Für die Berechnung rechnet ReciPro Längen in nm um. Die Näherung nach Peng mit fünf Gaußfunktionen (bei Ionen der endliche Anteil) lautet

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
    Die in der Tabelle **Reflexdetails** des Beugungssimulators angezeigten $U_{\mathbf g}$-Werte sind die Rohwerte *vor* Anwendung des relativistischen Faktors $\gamma$.

---

## Absorptionspotential (thermisch diffuse Streuung)

Das imaginäre (Absorptions-)Potential, das die thermisch diffuse Streuung (TDS) berücksichtigt, lautet

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

mit dem **Absorptions-Streufaktor** — einem Integral, das den elastischen Streufaktor $f_e$ über die Ewald-Kugel faltet:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Dabei ist $\mathbf K$ der *gestreute* Wellenvektor, der über die Kugel $|\mathbf K| = k_{vac}$ mit dem Raumwinkelelement $\mathrm d\Omega$ läuft; $\mathbf K-\mathbf k_{vac}$ ist daher der Streuvektor dieser Richtung. Gleichwertig lauten die beiden Argumente $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ und $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$; in dieser Form wertet ReciPro sie aus. ReciPro wertet dieses Integral numerisch per Gauß-Legendre-Quadratur aus (der Integrand hat einen scharfen Vorwärtspeak, daher wird der Polarwinkel in geometrische Intervalle des Streuvektorbetrags unterteilt). Für die TDS eines ringförmigen STEM-Detektors oder die rückgestreute TDS bei EBSD wird **derselbe Integrand** stattdessen über den Winkelbereich des Detektors (Ring oder rückwärtige Halbkugel) integriert.

!!! note "Atome mit anisotropen Auslenkungsparametern"
    Die Absorption im Eigenwertproblem verwendet die lokale Form des obigen Integrals, in der $\mathbf g$ und $\mathbf h$ durch $\pm\mathbf G/2$ mit $\mathbf G=\mathbf g-\mathbf h$ ersetzt sind, sodass sie nur von $\mathbf G$ abhängt; $M_k$ ist darin ein Skalar. Für Atome mit einem anisotropen Auslenkungstensor $\mathbf U_k$ verwenden die Rechnungen mit parallelem Strahl (SAED), HRTEM, Präzession (PED), CBED und STEM stattdessen den Tensor für jeden Streuvektor. Der Beitrag des Atoms $k$ einschließlich seines Debye-Waller-Faktors ist

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    Der Wert hängt außer von $\mathbf G$ auch von der Strahlrichtung ab. Bei PED wird er für jede Strahlrichtung berechnet; das für die gemittelten Reflexe angezeigte $U'_g$ ist der Wert an der Präzessionsachse. Bei CBED ändert sich die Strahlrichtung innerhalb der Scheibe: Der Wert wird an Knoten im Abstand von 8 mrad um die innere Strahlrichtung der Scheibenmitte berechnet und bilinear auf jede Richtung interpoliert (in Tests bei 20 und 200 keV mit halben Öffnungswinkeln bis 30 mrad lag die relative RMS-Abweichung der Reflexintensitäten von einer Rechnung für jede Richtung unter 0,001 %). Richtungen mehr als 60° von der Scheibenmitte und, wenn die Knotentabelle 1 GiB überschreiten würde, alle Richtungen werden direkt berechnet. Das $U'_g$ in den **Reflexdetails** für CBED ist der Wert in der Scheibenmitte. Die Strahlauswahl mit dressed tail bei CBED behält die frühere Absorption. Bei der STEM-Methode **Je Richtung** liefern dieselben Knoten um die innere Strahlrichtung der Sondenmitte die Absorption für die Ausbreitung jeder Richtung des konvergenten Strahls (in einem Test mit Quarz [123] bei 20 keV und 15 mrad halbem Öffnungswinkel wichen die Bilder um weniger als 0,0001 % von einer Rechnung für jede Richtung ab). Die STEM-Methode **Gemeinsame Matrix** verwendet dieses Absorptionspotential nicht (siehe [STEM-Berechnung](stem.md#shared-matrix)). Der Detektorkern des ringförmigen TDS-Signals verwendet ebenfalls den Tensor für jeden Streuvektor (bis v.4.957 den Skalar $M_k$ in Richtung von $\mathbf G$). Im EDX-Ionisationskern gehen die Auslenkungen nur über den Debye-Waller-Faktor von $\mathbf G$ ein, sodass der Skalar in Richtung von $\mathbf G$ dort exakt ist. Ist **Optionen ▸ Vollen Auslenkungstensor für die Absorption verwenden** aus, wird wie bei der Absorption bis v.4.954 (CBED und STEM: bis v.4.955) im ganzen Integral der Skalar $M_k$ in Richtung von $\mathbf G$ verwendet; bei der STEM-Methode **Je Richtung** hat dann auch der Detektorkern die Form bis v.4.957. Diese Form ist nicht die Varianz eines thermisch ausgelenkten Potentials, sodass die Absorptionsmatrix bei stark anisotropen Atomen unphysikalische negative Eigenwerte haben kann. Die Option wirkt nicht auf die anderen Rechnungen (EBSD, ALCHEMI, Kikuchi-Linien, der EDX-Ionisationskern bei STEM sowie die STEM-Methode **Gemeinsame Matrix**, die immer die Auslenkungstensoren verwendet) und nicht auf das $U'_g$ in den kinematischen **Reflexdetails**; die dynamische Verfeinerung von Spot ID verwendet die CBED-Rechnung und folgt der Option. Kristalle, in denen die Auslenkungsparameter aller Lagen isotrop sind, liefern in beiden Fällen dieselben Werte.

Der elastische Faktor $f_{e,k}$ im Integranden stammt aus zwei Quellen. Für **neutrale Atome mit $Z = 1\text{–}86$** ist er für $0 \le s \le 6$ Å⁻¹ das aus ersten Prinzipien berechnete $f_e$ von **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); siehe die [Streufaktor-Seite](../a2-beam-interaction/scattering-factor.md)) und jenseits von $s = 6$ Å⁻¹ die **Mott-Bethe-Beziehung**, direkt mit dem Waasmaier-Kirfel-Röntgenfaktor $f_0(s)$ ausgewertet; **der Teil jenseits von 6 Å⁻¹ ist kein Temari-Wert**. Beide werden bei $s = 6$ Å⁻¹ ohne Angleichung aneinandergesetzt (der Sprung dort beträgt für Si, Fe und Au 0,005–0,041 %). Für $Z = 87\text{–}98$, die dataset-factors v2.0.0 nicht abdeckt, dient bei kleinem $s$ die **Peng-5-Gauß-Anpassung**, die zwischen $1{,}5$ und $2{,}5$ Å⁻¹ glatt in denselben Mott-Bethe-Ausläufer übergeht. Auch Atome, denen ein Ion zugewiesen ist, verwenden hier den Faktor des neutralen Atoms, selbst wenn im Hauptfenster **Optionen ▸ Ionische Streufaktoren verwenden** eingeschaltet ist: Diese Option ändert nur die elastischen Koeffizienten $U_g$. Ein Ausläufer ist überhaupt nötig, weil eine Gauß-Summe jenseits von $s \gtrsim 2$ Å⁻¹ viel zu schnell abfällt (Gauß-Ausläufer verschwinden exponentiell, der wahre $f_e$ hat aber einen $1/s^2$-Ausläufer), was die Rückstreuung bei $s$ in der Größenordnung von $k_{vac}$ (etwa 40 Å⁻¹ bei 200 kV) um viele Größenordnungen unterschätzen würde. $f_0(s)$ wird auf $[0, Z]$ begrenzt, weil manche angepassten Formen außerhalb ihres Anpassungsbereichs divergieren.

!!! note "Wie viel der Mott-Bethe-Ausläufer ausmacht"
    Der Teil jenseits von $s = 6$ Å⁻¹ trägt 1,5–4,7 % zu $f'(0)$ bei (80–300 kV, $B = 0{,}3\text{–}1{,}0$ Å², Si/Fe/Au, $|\mathbf g|/2 \le 25$ nm⁻¹; bei 20 kV 1,3–3,7 %). Ein anderes Ausläufer-Modell ändert $f'$ nur um 0,04–0,43 % von $f'(0)$. Temari unterhalb von 6 Å⁻¹ statt der Peng-Anpassung, die bei 1,5–2,5 Å⁻¹ glatt in den Mott-Bethe-Ausläufer übergeht, ändert $f'$ um 0,06–0,27 % von $f'(0)$ und die simulierten Messgrößen (CBED, STEM, HRTEM) um höchstens 0,45 % (relative L2-Norm; Si, Au, Quarz, Graphit und Fe₃O₄; 80–300 kV; $B = 0{,}3\text{–}1{,}0$ Å²; STEM und HRTEM bei 10 und 20 nm, CBED bei 20–100 nm). Die Temari-Tabellen sind berechnete Werte, die ohne zertifizierte Fehlerschranke veröffentlicht sind (`certification_status = not_certified`).

!!! note
    Wenn $f_e$ eine reine Gauß-Summe ist, besitzt dieses Integral eine geschlossene Lösung als doppelte Gauß-Summe, die frühere Versionen von ReciPro als absorptiven Streufaktor verwendeten. Auf das heutige $f_e$ mit seinem Ausläufer bei hohen $s$ ist diese Gaußformel nicht anwendbar. ReciPro verwendet daher numerische Quadratur. Das Verfahren wurde für eine reine Gaußsumme anhand des analytischen Ergebnisses überprüft.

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

Gewöhnliche SAED (Feinbereichs-Elektronenbeugung) wird als **Parallelstrahlbeugung** mit einer einzigen Einfallsrichtung behandelt. Anders als CBED tastet sie nicht viele $\mathbf K$-Punkte innerhalb einer konvergenten Apertur ab. Die aktuelle Kristallorientierung und die Beschleunigungsspannung definieren einen einfallenden Wellenvektor $\mathbf k_0$, und ReciPro berechnet für diese Bedingung Position und Intensität jedes Reflexes $\mathbf g$.

Die Berechnung lässt sich wie folgt gliedern.

1. Verwenden Sie Kristallorientierung, Beschleunigungsspannung, Wellenlänge, Kameralänge und Detektorgeometrie, um den einfallenden Vakuum-Wellenvektor $\mathbf k_{vac}$ und die Detektorebene zu definieren.
2. Wenden Sie die Brechungskorrektur aus dem mittleren inneren Potential $U_0$ an und erhalten Sie den Kristall-Referenzwellenvektor $\mathbf k_0$.
3. Zählen Sie die in Frage kommenden reziproken Gittervektoren $\mathbf g$ auf und bewerten Sie ihren Abstand von der Ewald-Kugel über Größen wie $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ und den Anregungsfehler $S_g$.
4. Berechnen Sie die Intensität jedes Reflexes mit dem gewählten Intensitätsmodus.
5. Projizieren Sie die Richtung von $\mathbf k_0+\mathbf g$ auf die Detektorebene und zeichnen Sie sie als Beugungsreflex.

ReciPros SAED-Modus bietet hauptsächlich die folgenden Intensitätsmodelle.

| Modus | Berechnung | Typische Verwendung |
|------|-------------|-------------|
| Nur Anregungsfehler | Schätzt die Intensität nur daraus, wie nah der Reflex an der Ewald-Kugel liegt. Strukturfaktoren werden nicht verwendet. | Schnelle Prüfung von Reflexpositionen und Zonenachsengeometrie. |
| Kinematisch + Anregungsfehler | Verwendet $\lvert F_{\mathbf g}\rvert^2$ zusammen mit der Dämpfung durch den Anregungsfehler. Mehrfachstreuung ist nicht enthalten. | Dünne Proben, schwache Beugung und Prüfung von Auslöschungsregeln. |
| Dynamische Theorie | Verwendet den Bloch-Wellen-Kern dieser Seite, um $T_{\mathbf g}(t)$ zu erhalten, und setzt $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$. | Dickenabhängigkeit, Mehrfachstreuung und starke Elektronenbeugungsreflexe. |

Die Anzeigemodi für die reziproken Gitterpunkte, etwa Vollkugel-Querschnitte und Gauß-Punkte, steuern hauptsächlich das Zeichenprofil. Im Modus der dynamischen Theorie wird die physikalische Reflexintensität durch den Bloch-Wellen-Wert $|T_{\mathbf g}|^2$ bestimmt, und diese Intensität wird anschließend dem gewählten Anzeigeprofil zugewiesen.

PED kann als Integration dieser Parallelstrahl-SAED-Berechnung über die Präzessionsrichtungen betrachtet werden, während CBED als Anordnung vieler Einfallsrichtungen innerhalb von Beugungsscheiben aufgefasst werden kann.

---

## Mittleres inneres Potential und Brechung

Wenn das Elektron aus dem Vakuum in den Kristall eintritt, verändert das mittlere innere Potential $U_0$ den Referenzwellenvektor im Kristall geringfügig. Die zur Oberfläche parallele Komponente ist durch die Randbedingung festgelegt, sodass sich der Vakuum-Wellenvektor $\mathbf k_{vac}$ und der Kristall-Referenzwellenvektor $\mathbf k_0$ schreiben lassen als

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

wobei $x$ die Korrektur entlang der Oberflächennormalen ist. Sie ergibt sich aus

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Dieser gebrochene $\mathbf k_0$ wird bei der Auswertung von $P_g$, $Q_g$, den Anregungsfehlern und der Strukturmatrix $\mathbf A$ auf der [Übersichtsseite](index.md) verwendet. Das Absorptionspotential besitzt außerdem eine $\mathbf g=\mathbf 0$-Komponente, $U'_0$, die als gemeinsame mittlere Abschwächung für die durch den Kristall laufenden Wellen wirkt.

---

## Strahlauswahl

Die Bloch-Wellen-Berechnung kann nicht unendlich viele reziproke Gittervektoren enthalten, daher wählt ReciPro eine endliche Strahlmenge $\{\mathbf g\}$ aus. Die Reihungsgröße ist

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

und Strahlen mit kleinerem $R_{\mathbf g}$ werden zuerst aufgenommen. Dies bevorzugt Strahlen mit kurzen reziproken Gittervektoren, die zugleich nahe an der Ewald-Kugel liegen.

Für die Rangfolge berücksichtigt ReciPro höchstens etwa $8N$ Reflexe. Es sucht vom Ursprung aus nach außen und wählt nur Reflexe aus, die ein Kriterium für die Nähe zur Ewald-Kugel erfüllen. Die $N$ Strahlen schließen den einfallenden Strahl ein. Standardmäßig werden an der Auswahlgrenze alle Strahlen gemeinsam aufgenommen, deren Bewertungen innerhalb einer Toleranz übereinstimmen. Daher kann die Zahl der Strahlen $N$ überschreiten. Ein größeres $N$ erhöht die Obergrenze für die Kandidatenzahl, lockert aber nicht das Kriterium für die Nähe zur Ewald-Kugel. Der Einfluss dieses Kriteriums lässt sich daher durch einen Vergleich verschiedener $N$ nicht erkennen. Wird derselbe Kristall mit einer anderen Zelle beschrieben (zum Beispiel eine F-Zelle als P1), ändern sich sowohl die Bedingung als auch die Suche, und die Basis kann sich ändern. STEM verwendet eine andere Regel; siehe [9.2. STEM-Simulation](../../9-hrtem-stem-simulator/2-stem-simulation.md).

In praktischen Berechnungen ist es wichtig zu prüfen, wie stark sich die Intensität oder das Bild ändert, wenn die angeforderte Zahl der Bloch-Wellen erhöht wird. Starke Zonenachsenbedingungen und CBED-Muster mit HOLZ-Linien-Details können mehrere hundert Strahlen erfordern, während Bedingungen abseits der Zonenachse bereits mit weniger Strahlen konvergieren können.

---

## Wahl des Lösers

Nachdem die endliche Strahlmenge gewählt wurde, verwendet ReciPro hauptsächlich zwei gleichwertige Wege, um die Transmissionskoeffizienten zu erhalten.

| Methode | Merkmal | Verwendung |
|--------|---------|-------------|
| Eigenwertmethode | Diagonalisiert die Strukturmatrix $\mathbf A$ und erhält die Eigenwerte $\lambda^{(j)}$ und Eigenvektoren $C_{\mathbf g}^{(j)}$. Die Dickenabhängigkeit wird anschließend über $e^{2\pi i\lambda^{(j)}t}$ ausgewertet. | SAED, PED, HRTEM, ALCHEMI und EBSD; STEM mit **Je Richtung**; CBED mit der Einstellung **Eigenproblem** unter **Löser** |
| Matrix-Exponential-Methode | Wertet direkt die Streumatrix $\exp(2\pi i\mathbf A t)$ aus, ohne explizit eine Eigenzerlegung zu verwenden. | CBED mit der Einstellung **Auto** (Standard) oder **Matrix exponential** unter **Löser** |

Beide Methoden lösen dieselbe Bethe-Gleichung. Welche verwendet wird, hängt von der Art der Berechnung ab; nur bei CBED lässt sie sich unter **Löser** wählen. Die native Bibliothek wird verwendet, wenn sie verfügbar ist, andernfalls verwaltete .NET-Routinen; in diesem Fall verwendet **Auto** bei CBED die Eigenwertmethode. STEM mit **Gemeinsame Matrix** (Standard) verwendet keine der beiden Methoden: Die Wellen durchlaufen die Atomschichten nacheinander (siehe [Berechnungsmethoden](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Konvergenzprüfungen

Bei dynamischen Berechnungen ist die Prüfung, ob die Basis groß genug ist, ebenso wichtig wie die Formel selbst. Ein nützliches Diagnosemaß ist die relative Änderung, wenn die Strahlzahl von $N-\Delta N$ auf $N$ erhöht wird:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Prüfen Sie dies bei STEM zusammen mit der Detektorwinkel-Einstellung. Inspizieren Sie bei CBED das Innere der Scheiben und die HOLZ-Linien. Vergleichen Sie bei EBSD zusätzlich die Kikuchi-Band-Breiten und den Untergrund im Master-Pattern. Dies verknüpft die numerische Konvergenz mit den im simulierten Ergebnis sichtbaren physikalischen Merkmalen.

---

## Siehe auch

- [Anhang A3. Dynamische Beugung mit der Bloch-Wellen-Methode](index.md)
- [7.1. SAED-Simulation](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED-Simulation](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Beugungssimulator](../../7-diffraction-simulator/index.md)
