# Spot ID v1

**Spot ID v1** (das frühere **TEM ID**) sucht Kandidaten-Zonenachsen anhand der als Zahlen eingegebenen Reflexabstände und Winkel von einem bis drei Beugungsmustern. Reflexerkennung, Fit und Indizierung an einem Bild erfolgen in [Spot ID v2](11-spot-id-v2.md).

![Spot ID v1](../assets/cap-de-auto/FormSpotIDv1.png)

---

## Tastatur- & Maus-Kurzbefehle

<kbd>F1</kbd> öffnet diese Seite. Ein Doppelklick auf eine Zeile in der Ergebnisliste wählt diesen Kristall aus und dreht ihn in die zugehörige Zonenachse.

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für einen Überblick über alle Fenster.

---

## Zonenachsensuche aus der Reflexgeometrie (früher TEM ID)

Geben Sie die TEM-Beobachtungsbedingungen und die Reflexgeometrie ein und drücken Sie dann **Zonenachse suchen** eines Fotos, oder **Zonenachsen aus zwei Mustern suchen** / **Zonenachsen aus drei Mustern suchen**, um mehrere Fotos gemeinsam zu verwenden.

### TEM-Bedingung

Geben Sie **Beschl.-Spannung** (kV, Standard 200) und **Kameralänge** (mm, Standard 1000) ein. Die **Wellenlänge** (nm) wird aus der Spannung berechnet und schreibgeschützt angezeigt.

### Foto 1, 2, 3

Legen Sie das Dreieck aus dem Primärstrahlreflex (000) und zwei Beugungsreflexen auf eine von zwei Arten fest.

- **Drei Seiten** : Geben Sie die Längen der drei Seiten ein. Der Winkel θ wird berechnet.
- **Zwei Seiten und ein Winkel** : Geben Sie die Abstände vom Primärstrahlreflex zu den beiden Beugungsreflexen sowie den Winkel zwischen ihnen ein. Die dritte Seite l3 wird berechnet.

Geben Sie eine Länge in das Feld **mm** (Abstand zwischen zwei Reflexen auf dem Detektor), das Feld **Å** (Netzebenenabstand *d*) oder das Feld **nm⁻¹** (reziproke Länge 1/*d*) ein, z. B. *d* = 2,0 Å ↔ 1/*d* = 5,0 nm⁻¹.

- Toleranzen (die **±**-Felder) : % für jede Länge (0–50, Standard 5) und Grad für θ (0–30, Standard 3).
- **Halterbedingungen** : **Tilt 1** / **Tilt 2** (°) des Goniometerhalters, bei denen das Foto aufgenommen wurde, jeweils mit einer Toleranz (0–10°, Standard 3°). Die Winkel zwischen den Haltereinstellungen der Fotos werden berechnet und angezeigt.
- **Foto 2** und **Foto 3** aktivieren die zweite und dritte Aufnahme. Die Kontrollkästchen zwischen den Aufnahmen übernehmen die Länge l1 bzw. l2 aus der vorigen Aufnahme und sperren das entsprechende Eingabefeld der nächsten. Die beiden Reflexe dürfen bei der Suche unterschiedliche Indizes haben.
- **Zonenachse suchen** verwendet nur die Werte eines Fotos. Mit **Zonenachsen aus zwei Mustern suchen** bzw. **Zonenachsen aus drei Mustern suchen** finden Sie Kombinationen, die zu den Aufnahmen und den Kippwinkeln des Halters zwischen den Aufnahmen passen. Das dritte Foto wird nur berücksichtigt, wenn **Foto 3** aktiviert ist und alle zugehörigen Werte eingegeben sind.
- Die Suche umfasst alle in der Liste des Hauptfensters ausgewählten Kristalle (solange Spot ID v1 geöffnet ist, können Sie mehrere Kristalle auswählen). Werden mehr als 1000 Kandidaten gefunden, wird nichts aufgelistet und Sie werden gebeten, die Suchbedingungen einzugrenzen.
- Das Vorzeichen jeder Zonenachse folgt **g**₁ × **g**₂.

---

## Siehe auch

- [Spot ID v2](11-spot-id-v2.md)
- [Beugungssimulator](7-diffraction-simulator/index.md)
- [Hauptfenster](0-main-window.md)
- [Kristalldatenbank](1-crystal-database.md)
- [EBSD-Simulation](12-ebsd-simulation.md)
