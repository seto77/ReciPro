# Rotationsgeometrie

Das Fenster **Rotationsgeometrie** stellt den Rotationszustand eines Kristalls als 3×3-Matrix dar und rechnet zwischen Eulerwinkeln um, die für verschiedene Sätze von Drehachsen definiert sind.

![Rotationsgeometrie](../assets/cap-de-auto/FormRotationMatrix.png)

ReciPro verwendet drei Eulerwinkel — **Ψ**, **Θ** und **Φ** — die in der Reihenfolge **Z–X–Z** angewendet werden; die Achsen Ihres Goniometers können jedoch abweichen. Wählen Sie die Drehachsen passend zum Goniometer, und dieses Fenster gibt die Goniometerwinkel an, die der Kristallorientierung in ReciPro entsprechen.

---

## Tastatur- & Maus-Kurzbefehle

Das ReciPro- und das experimentelle Koordinatensystem haben jeweils drei 3D-Ansichten (Goniometer, Achsen und Objekte). Sie verwenden die Standard-[OpenGL-Ansichtsnavigation](21-shortcuts.md) von ReciPro.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Linksziehen in einer Ansicht | Blickpunkt drehen (alle sechs Ansichten drehen sich gemeinsam; die Kristallorientierung ändert sich nicht) |
| Mausrad oder Rechtsziehen nach oben/unten | Zoomen (die großen Goniometeransichten) |
| <kbd>CTRL</kbd> + Rechtsziehen nach oben/unten | Kameraabstand ändern (nur im perspektivischen Modus) |
| <kbd>CTRL</kbd> + Rechtsdoppelklick | Zwischen orthografischer und perspektivischer Projektion umschalten |

In den kleinen Ansichten *Axes* und *Objects* sind Zoomen und Verschieben deaktiviert.

---

## ReciPro-Koordinatensystem (ZXZ)

Die linke Hälfte des Fensters („ReciPro-Koordinatensystem“) zeigt die Eulerwinkel der aktuellen Orientierung (dieselben wie im Hauptfenster) und die Rotationsmatrix. Beide sind **schreibgeschützt**. Um die Orientierung zu ändern, drehen Sie den Kristall im Hauptfenster, verwenden Sie **Aus Excel einfügen** oder bearbeiten Sie (bei aktiviertem **Verknüpfen**) die Winkel der experimentellen Achsen auf der rechten Seite. Jede Änderung wird an das Hauptfenster und alle verknüpften Simulatoren weitergegeben.

### Φ, Θ, Ψ (Z–X–Z-Eulerwinkel)

Die Kristallorientierung wird durch drei Rotationen parametrisiert. Im **körperfesten (intrinsischen)** Bezugssystem beschrieben, werden sie in dieser Reihenfolge angewendet:

1. **Φ** — erste Rotation um die **Z**-Achse.
2. **Θ** — Rotation um die **X**-Achse des einmal gedrehten Bezugssystems.
3. **Ψ** — zweite Rotation um die **Z**-Achse des zweimal gedrehten Bezugssystems.

Dieselbe Rotation, im **raumfesten Labor**-Bezugssystem betrachtet, ist die umgekehrte Abfolge (Ψ um $Z$, dann Θ um $X$, dann Φ um $Z$); diese Beschreibung wird in [Anhang A1.1](appendix/a1-coordinate-system/1-orientation.md) verwendet. Beide ergeben die identische Matrix $R$ unten.

### Rotationsmatrix

Die 3 × 3-Matrix, die aus dem aktuellen (Φ, Θ, Ψ) erzeugt wird.

Die Matrix folgt überall in ReciPro ein und derselben Konvention:

$$
\mathbf{v}_{\mathrm{rot}} = R\,\mathbf{v}_{0}
$$

- \(R\) ist die **aktive** Rotation des Kristalls, ausgedrückt im monitorfesten Laborsystem (\(X\) nach rechts, \(Y\) nach oben, \(Z\) zum Betrachter — siehe [Anhang A1.1](appendix/a1-coordinate-system/1-orientation.md)).
- \(\mathbf{v}_{0}\) : kartesische Koordinaten (Spaltenvektor) einer kristallfesten Richtung in der **Ausgangsorientierung** (\(c \parallel Z\), \(b\) in der \(YZ\)-Ebene).
- \(\mathbf{v}_{\mathrm{rot}}\) : Koordinaten derselben Richtung nach der Rotation, weiterhin im Laborsystem.
- Bei \(\Phi=\Theta=\Psi=0\) ist \(R\) die Einheitsmatrix. \(R\) ist orthonormal mit Determinante +1, die Umkehrtransformation ist daher einfach die Transponierte: \(R^{-1}=R^{\mathsf T}\).

In den Eulerwinkeln gilt \(R = R_Z(\Phi)\,R_X(\Theta)\,R_Z(\Psi)\) (rechtshändige Rotationen um die festen Achsen; \(\Psi\) wirkt zuerst auf den Vektor):

$$
R=\begin{pmatrix}
\cos\Phi\cos\Psi-\cos\Theta\,\sin\Phi\sin\Psi & -\cos\Phi\sin\Psi-\cos\Theta\,\sin\Phi\cos\Psi & \sin\Theta\,\sin\Phi\\
\sin\Phi\cos\Psi+\cos\Theta\,\cos\Phi\sin\Psi & -\sin\Phi\sin\Psi+\cos\Theta\,\cos\Phi\cos\Psi & -\sin\Theta\,\cos\Phi\\
\sin\Theta\,\sin\Psi & \sin\Theta\,\cos\Psi & \cos\Theta
\end{pmatrix}
$$

Für kristallographische Indizes rechnen Sie diese zuerst in kartesische Koordinaten der Ausgangsorientierung um: eine Richtung \([uvw]\) wird zu \(\mathbf{v}_0 = u\mathbf{a}+v\mathbf{b}+w\mathbf{c}\), eine Ebenennormale \((hkl)\) zu \(\mathbf{v}_0 = h\mathbf{a}^{*}+k\mathbf{b}^{*}+l\mathbf{c}^{*}\) (reziproke Achsen).

Dieselbe Matrix (\(R_{ij}\) = Zeile \(i\), Spalte \(j\)) erscheint als:

- **Kopieren** / **Aus Excel einfügen** in diesem Fenster (3 × 3, tabulatorgetrennt, Zeilen von oben nach unten);
- `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` in der [Makro-API](20-macro/1-built-in-functions.md) (neun Elemente in Zeilenreihenfolge \(R_{11}, R_{12}, R_{13}, R_{21}, \ldots, R_{33}\)) sowie `Dir.GetEuler()` (liefert die drei Winkel \([\phi, \theta, \psi]\) im Bogenmaß);
- die Spalten **R11**–**R33** der Kandidatenliste, die [Spot ID v2](11-spot-id-v2.md) speichert.

### OpenGL-Fenster

Drei farbige Tori zeigen Richtung und Drehwinkel jeder Goniometerachse:

| Farbe | Eulerwinkel | Goniometerebene |
|--------|------------|-----------------|
| **Gelb** | Φ | 1. (äußerste) Achse |
| **Hellblau** | Θ | 2. (mittlere) Achse |
| **Rosa** | Ψ | 3. (innerste) Achse |

Die Pfeile in **Rot**, **Grün** und **Blau** stellen die X-, Y- und Z-Achse in kartesischen Realraumkoordinaten dar, *nicht* die im Hauptfenster gezeigten Kristallachsen.

Die graue Kugel im Zentrum stellt die Probe dar. Die kleinen roten / grünen / blauen Kugeln (beschriftet mit **+a/−a**, **+b/−b**, **+c/−c**) markieren die Richtungen der normierten Kristallachsen *a*, *b*, *c* nach der Rotation (größere Kugel = +-Ende). Bei Φ = Θ = Ψ = 0 zeigen sie die Ausgangsorientierung des Kristalls (*c* ∥ +Z, *b* in der YZ-Ebene), sodass *a* und *b* nur bei orthogonalen Zellen mit +X und +Y zusammenfallen.

### Schaltflächen

| Schaltfläche | Aktion |
|--------|--------|
| Kopieren | Die 3×3-Rotationsmatrix als tabulatorgetrennten Text kopieren, eine Zeile pro Matrixzeile |
| Aus Excel einfügen | Die Rotationsmatrix aus der Zwischenablage setzen (3×3, tabulatorgetrennt). Kleine Abweichungen wie Rundungen der Tabellenkalkulation (bis 10⁻³) werden zur nächstgelegenen Rotationsmatrix korrigiert; andere Werte, die keine Rotationsmatrix sind (orthonormale Zeilen und Spalten, Determinante +1), werden mit einer Meldung abgewiesen |
| Ansicht entlang Strahl | An die Projektion des Hauptfensters anpassen (Z-Achse senkrecht zum Bildschirm) |
| Isometrische Ansicht | Zur isometrischen Projektion wechseln |

---

## Experimentelles Koordinatensystem

Wählen Sie in der rechten Hälfte die Drehachsen des Goniometers und lesen oder setzen Sie den Winkel jeder Achse.

### 1., 2., 3. Achse

Wählen Sie die Rotationsachse jeder Goniometerebene (1. = äußerste, 2. = Mitte, 3. = innerste) aus **X**, **Y** oder **Z** (nur die positiven Richtungen des Laborsystems). Die 2. Achse darf nicht gleich der 1. sein und die 3. nicht gleich der 2. Standard ist **X – Z – Y**.

Der Winkel jeder Achse wird im zugehörigen farbigen Feld (gelb, hellblau, rosa) angezeigt und kann direkt eingegeben werden (in Grad; Werte außerhalb von −180…180° werden umgebrochen). Wie im ReciPro-Koordinatensystem werden die Rotationen mit der 1. Achse als äußerster zusammengesetzt:

$$
R_{\mathrm{exp}} = R_{\mathbf{e}_1}(\omega_1)\,R_{\mathbf{e}_2}(\omega_2)\,R_{\mathbf{e}_3}(\omega_3)
$$

(rechtshändige Rotationen um die festen Laborachsen $\mathbf{e}_i$).

| Bedienelement | Aktion |
|---------|--------|
| **2. Achse** / **3. Achse** | Diese Ebene aktivieren oder deaktivieren (ein Goniometer mit nur einer oder zwei Achsen). Beim Deaktivieren wird ihr Winkel auf 0 gesetzt. Das Deaktivieren der 2. Achse deaktiviert auch die 3. |
| **Fest** | Diesen Winkel auf seinem aktuellen Wert halten, während Verknüpfen eine neue Orientierung in Goniometerwinkel zerlegt (siehe unten). |
| **Winkel zurücksetzen** | Alle drei experimentellen Winkel auf 0 setzen. |

---

## Verknüpfen

Wenn **Verknüpfen** aktiviert ist, sind die Kristallorientierung (ReciPro-Koordinatensystem) und die Goniometerwinkel (experimentelles Koordinatensystem) gekoppelt. Der Versatz $R_{\mathrm{base}} = R_{\mathrm{exp}}^{-1} R$ zwischen beiden Systemen in diesem Moment wird gespeichert, und von da an gilt $R = R_{\mathrm{exp}}\,R_{\mathrm{base}}$. Solange verknüpft ist:

- dreht die Bearbeitung eines experimentellen Winkels den Kristall in jedem Fenster;
- wird eine inkrementelle Rotation (Pfeilschaltflächen, CTRL+SHIFT+Pfeiltasten oder Ziehen im Hauptfenster bzw. in anderen Fenstern) in die aktivierten, nicht mit **Fest** fixierten Goniometerwinkel umgerechnet, und der Kristall wird auf die **nächstgelegene Orientierung gesetzt, die das Goniometer erreichen kann** — bei fixierten oder deaktivierten Achsen folgt der Kristall der Maus daher nicht exakt;
- erfolgt die inkrementelle Rotation, wenn im Hauptfenster eine Zonenachse oder Ebenennormale mit **Fest** fixiert ist, um diese Richtung, bevor sie umgerechnet wird;
- wird eine absolute Orientierung exakt übernommen und **Verknüpfen ausgeschaltet** (die Statusleiste des Hauptfensters meldet dies). Das betrifft: die Eingabe in die Felder **Euler-Winkel** des Hauptfensters, **Rotation rücksetzen**, **Blick entlang** ▸ **Achse** / **Ebene**, **Aus Excel einfügen** in diesem Fenster, die Auswahl eines Kristalls mit anderer Orientierung, die Übernahme eines Indizierungsergebnisses aus einem anderen Fenster und das Setzen der Orientierung aus einem Makro. Die Goniometerwinkel, die **Fest**-Einstellungen und die aktivierten Achsen bleiben erhalten. Aktivieren Sie **Verknüpfen** erneut, um bei der neuen Orientierung zu verknüpfen.

Wird der Kristall gedreht, während dieses Fenster bei aktiviertem **Verknüpfen** geschlossen ist, setzt auch das erneute Öffnen die Verknüpfung auf die aktuelle Orientierung neu auf.

### Beispiel-Arbeitsablauf

1. Stellen Sie im Labor ein Goniometer so ein, dass die *a*-Achse eines Kristalls mit der Einfallsrichtung der Röntgenstrahlung ausgerichtet ist und die *b*-Achse horizontal liegt.
2. Geben Sie die Winkel des Labor-Goniometers im experimentellen Koordinatensystem ein.
3. Drehen Sie den Kristall im Hauptfenster so, dass die *a*-Achse zur Bildschirmnormalen und die *b*-Achse horizontal weist.
4. Aktivieren Sie **Verknüpfen**. Wenn Sie den Kristall im Hauptfenster drehen, erscheinen automatisch die erforderlichen Goniometerwinkel.

---

## Siehe auch

- [Hauptfenster](0-main-window.md)
- [Stereonetz](6-stereonet.md)
- [Grundlegendes Koordinatensystem & Kristallorientierung](appendix/a1-coordinate-system/1-orientation.md)
- [Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)
