# Spot ID v1

**Spot ID v1** (das frühere **TEM ID**) sucht Kandidaten-Zonenachsen anhand einer numerisch eingegebenen Reflexgeometrie von einem bis drei Beugungsmustern. Reflexerkennung, Fit und Indizierung an einem Bild erfolgen in [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-de-auto/FormSpotIDv1.png)

---

## Tastatur- & Maus-Kurzbefehle

Spot ID v1 erfasst die Reflexgeometrie als **Zahlenwerte** (früher *TEM ID*). Eine Bildansicht gibt es hier nicht. Bilder laden, mit der Maus zoomen sowie Reflexe erkennen und manuell auswählen können Sie in [Spot ID v2](11-spot-id-v2.md). F1 öffnet im Eingabe- und im Ergebnisfenster die Hilfe. Im Ergebnisfenster ist außerdem der unten beschriebene Doppelklick möglich.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| Doppelklick auf eine Zeile in der Ergebnisliste | Diesen Kristall auswählen und in die zugehörige Zonenachse drehen |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für einen Überblick über alle Fenster.

---

## Zonenachsensuche aus der Reflexgeometrie (früher TEM ID)

Wenn Sie kein Bild zum Laden haben, können Sie dennoch nach Kandidaten-Zonenachsen suchen, indem Sie die Geometrie eines Feinbereichs-Elektronenbeugungsmusters (SAED) von Hand eingeben. Geben Sie die TEM-Beobachtungsbedingungen und die Reflexgeometrie ein und drücken Sie dann **Zonenachse suchen** eines Fotos (oder **Zonenachsen aus zwei Mustern suchen** / **Zonenachsen aus drei Mustern suchen**, um mehrere Fotos gemeinsam zu verwenden), um Kandidaten für die Kristallorientierung zu finden.

### TEM-Bedingung

Geben Sie **Beschl.-Spannung** (kV, Standard 200) und **Kameralänge** (mm, Standard 1000) ein. Die **Wellenlänge** (nm) wird aus der Spannung berechnet und schreibgeschützt angezeigt.

### Foto 1, 2, 3

Geben Sie die Geometrie der Beugungsreflexe ein.

- Um den Abstand zwischen zwei Reflexen auf dem Detektor einzugeben, verwenden Sie das Feld **mm**.
- Geben Sie den Netzebenenabstand *d* in das Feld **Å** oder die Länge des reziproken Gittervektors 1/*d* in das Feld **nm⁻¹** ein (z. B. *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹).

**Drei Seiten** : Geben Sie die Längen der drei Seiten eines Dreiecks ein, dessen einer Eckpunkt der Primärstrahlreflex ist.

**Zwei Seiten und ein Winkel** : Geben Sie die Längen zweier Seiten ein (einschließlich des Primärstrahlreflexes) sowie den Winkel zwischen ihnen.

- Toleranzen (die **±**-Felder) : Jede Länge hat eine Toleranz in % (0–50, Standard 5), θ eine in Grad (0–30, Standard 3). Der nicht eingegebene Wert (θ im Modus „Drei Seiten“, l3 im Modus „Zwei Seiten und ein Winkel“) wird berechnet und angezeigt, und neben den Eingaben wird eine Skizze des resultierenden Musters gezeichnet.
- **Halterbedingungen** : **Tilt 1** / **Tilt 2** (°) des Goniometerhalters, bei denen das Foto aufgenommen wurde, jeweils mit einer Toleranz (0–10°, Standard 3°). Die Winkel zwischen den Haltereinstellungen der Fotos werden berechnet und angezeigt.
- **Foto 2** und **Foto 3** aktivieren die zweite und dritte Aufnahme. Die Kontrollkästchen zwischen den Aufnahmen übernehmen die Länge l1 bzw. l2 aus der vorigen Aufnahme und sperren das entsprechende Eingabefeld der nächsten. Die Reflexe dürfen bei der Suche unterschiedliche Indizes haben.
- Mit **Zonenachse suchen** werten Sie ein einzelnes Foto aus. Mit **Zonenachsen aus zwei Mustern suchen** bzw. **Zonenachsen aus drei Mustern suchen** finden Sie Kombinationen, die zu den Aufnahmen und den Kippwinkeln des Halters zwischen den Aufnahmen passen. Das dritte Foto wird nur berücksichtigt, wenn **Foto 3** aktiviert ist und alle zugehörigen Werte eingegeben sind. Andernfalls werden zwei Fotos ausgewertet. In der Ergebnistabelle eines einzelnen Fotos (**Zonenachse suchen**) werden g1, d1, g2 und d2 immer angezeigt, dazu g3 und d3 im Modus „Drei Seiten“ bzw. θ im Modus „Zwei Seiten und ein Winkel“. <!-- 261105Cl 監査: buttonSearchAll_Click (afd65e0)、FormSpotIDv1Results.SetDataSet (46d91db) --> Die Suche umfasst alle in der Liste des Hauptfensters ausgewählten Kristalle. Solange Spot ID v1 geöffnet ist, können Sie mehrere Kristalle auswählen. Werden mehr als 1000 Kandidaten gefunden, wird nichts aufgelistet und Sie werden gebeten, die Suchbedingungen einzugrenzen. Bei 1–1000 Kandidaten öffnet sich das Ergebnisfenster. Gibt es keinen Treffer, erscheint eine Meldung. Doppelklicken Sie auf eine Zeile, um den Kristall auszuwählen und in diese Orientierung zu drehen. Das Vorzeichen jeder Kandidaten-Zonenachse folgt der Lehrbuchkonvention **g**₁ × **g**₂ und ist daher gegenüber Versionen vor 2026-11 umgekehrt (die Orientierung ist dieselbe). <!-- 261106Cl 作者の決定 B16 -->

---

## Siehe auch

- [Spot ID v2](11-spot-id-v2.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Hauptfenster](0-main-window.md)
- [Kristalldatenbank](1-crystal-database.md)
- [EBSD-Simulation](12-ebsd-simulation.md)
