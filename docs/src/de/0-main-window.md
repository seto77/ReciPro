# Hauptfenster

Dieses Fenster öffnet sich beim Start von ReciPro. Hier wählen Sie den Kristall, steuern seine Rotation und öffnen die übrigen Funktionen.

![Hauptfenster](../assets/cap-de-auto/FormMain.png)

| Bereich | Position | Beschreibung |
|------|----------|-------------|
| **Dateimenü** | Oben | Dateioperationen, Optionen, Hilfe |
| **Rotationssteuerung** | Links | Kristallorientierung ansehen/festlegen |
| **Kristallliste** | Oben Mitte | Kristalle auswählen und verwalten |
| **Kristallinformation** | Unten Mitte | Gitterparameter, Symmetrie, Atome bearbeiten |
| **Funktionen** | Rechts | Simulations-/Analysefenster starten |

---

## Tastatur- & Maus-Kurzbefehle {#keyboard-mouse-shortcuts}

Die Tastenkürzel zum Drehen des Kristalls funktionieren auch in der Strukturansicht, im Stereonetz, im Beugungssimulator und in Spot ID v1.

| Kurzbefehl | Aktion |
|----------|--------|
| <kbd>F1</kbd> | Diese Seite des Online-Handbuchs öffnen |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + Pfeiltasten | Den Kristall einen Schritt in diese Richtung drehen (zwei Pfeile gleichzeitig für diagonal) |
| <kbd>CTRL</kbd> beim Start von ReciPro halten | Mit deaktiviertem OpenGL starten (Wiederherstellung bei Grafikproblemen; nur für diesen Start, wird nicht gespeichert) |
| Rechts-Doppelklick auf das Orientierungs-Widget (unten links, unter *Orientierung*) | Das Widget-Bild in die Zwischenablage kopieren |
| Einfachklick auf eine Funktionsschaltfläche | Das betreffende Fenster öffnen / schließen (ein minimiertes Fenster wird stattdessen wiederhergestellt, nicht geschlossen) |
| Doppelklick auf eine Funktionsschaltfläche | Das Fenster sichtbar erzwingen und in den Vordergrund holen |
| Eine Datei auf das Fenster ablegen | Eine Kristallliste (`.xml`, `.out`; es wird gefragt, ob die Liste ersetzt oder ergänzt werden soll) oder einen Kristall (`.cif`, `.amc`) laden |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Das (experimentelle) GUI-Erfassungswerkzeug für das aktive Fenster öffnen |

→ Siehe **[21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)** für jedes Fenster auf einen Blick.

---

## Grundlegender Arbeitsablauf

1. Wählen Sie den gewünschten Kristall in der **Kristallliste**. Um eine CIF/AMC-Datei zu verwenden, ziehen Sie sie per Drag & Drop in die **Kristallinformation**.
2. Wenn Sie Gitterparameter oder Atompositionen bearbeiten, drücken Sie **↑ Hinzufügen ↑** oder **↑ Ersetzen ↑**, damit die Änderungen in die Kristallliste zurückgeschrieben werden.
3. Stellen Sie die Kristallorientierung in der **Rotationssteuerung** über eine Zonenachse, eine Kristallebene, Euler-Winkel oder durch Ziehen mit der Maus ein.
4. Öffnen Sie das gewünschte Werkzeug aus den **Funktionen**. Die Rechenfenster verwenden den aktuell ausgewählten Kristall und dessen Orientierung.

---

## Dateimenü

### Datei

| Menüpunkt | Beschreibung |
|-----------|-------------|
| Kristallliste laden (aktuelle Liste ersetzen) | Eine Kristalllisten-Datei (`*.xml`, `*.out`) laden und die aktuelle Liste ersetzen; in einem Dialog wählen Sie, welche Kristalle geladen werden |
| Kristallliste laden (zur aktuellen Liste hinzufügen) | Eine Kristalllisten-Datei laden und an die aktuelle Liste anhängen (mit demselben Auswahldialog) |
| Auf anfängliche Kristallliste zurücksetzen | Die mit ReciPro ausgelieferte Kristallliste neu laden |
| Kristall aus CIF- oder AMC-Datei importieren | Einen einzelnen Kristall aus einer CIF- / AMC-Datei laden |
| Kristallliste speichern | Die aktuelle Kristallliste speichern (in einem Dialog wählen Sie, welche Kristalle geschrieben werden) |
| Ausgewählten Kristall als CIF-Datei exportieren | Den ausgewählten Kristall im CIF-Format speichern |
| Alle Kristalle leeren | Alle Kristalle aus der Liste entfernen |
| Beenden | Die Anwendung schließen |

### Optionen

| Menüpunkt | Beschreibung |
|-----------|-------------|
| Tooltips anzeigen | Die Tooltips in allen Fenstern ein- oder ausblenden; die Einstellung bleibt für den nächsten Start erhalten |
| Dunkler Modus | Zwischen hellem und dunklem Farbdesign umschalten. Speichern Sie Ihre Arbeit, bevor Sie den erforderlichen Neustart bestätigen. |
| Miller-Bravais-Index (hkil) verwenden | In der gesamten Anwendung die Vierindexschreibweise für hexagonale Kristalle und für trigonale Kristalle in hexagonaler Aufstellung verwenden |
| Ionische Streufaktoren verwenden | In den dynamischen Elektronenrechnungen (Bloch-Wellen-Methode), einschließlich der Kikuchi-Profile, die ionischen Elektronen-Streufaktoren (Peng) der den Atomen zugeordneten Ionen verwenden. Ohne Häkchen werden Streufaktoren neutraler Atome verwendet. Nur die elastischen Koeffizienten $U_g$ ändern sich: Die TDS-Absorption und die TDS-Quellen der Kikuchi- und EBSD-Rechnungen verwenden immer Streufaktoren neutraler Atome. Ist die Elementarzelle nicht ladungsneutral ($\Sigma q \neq 0$), entfällt der Monopolterm für $g \neq 0$ und nur der endliche Anteil (abgeschirmtes Ion) wird verwendet (beim Einschalten der Option erscheint ein Hinweis) |
| Vollen Auslenkungstensor für die Absorption verwenden (SAED, HRTEM, PED, CBED, STEM) | Für Atome mit anisotropen Auslenkungsparametern die Absorption durch thermisch diffuse Streuung aus dem vollen Auslenkungstensor berechnen (standardmäßig an). LACBED und die dynamische Verfeinerung von Spot ID sind eingeschlossen. Ohne Häkchen wird der B-Wert in Richtung jedes Reflexes verwendet, und die Absorptionsmatrix kann unphysikalische negative Eigenwerte haben. EBSD-Simulationen sowie Kristalle mit ausschließlich isotropen Auslenkungsparametern ändern sich nicht. HRTEM-, CBED-, STEM- und Potentialbilder nach dem Umschalten neu berechnen. Zu den Formeln und zur Wirkung auf STEM und EDX siehe [Dynamische Berechnung](appendix/a3-bloch-wave/calculation.md) |
| Externe Makrobefehle annehmen (Named Pipe) | Auf der Named Pipe `ReciPro.Macro.v1` lauschen und von externen Programmen gesendete Makros ausführen — siehe [Externe Steuerung](20-macro/3-external-control.md) |
| KI-Anbindung (MCP)… | [KI-Assistenten einrichten](20-macro/4-ai-mcp.md) |
| Registrierungseinstellungen beim Beenden zurücksetzen (wirksam nach Neustart) | Einstellungen beim nächsten Neustart zurücksetzen (registrierte Makros bleiben erhalten) |
| Crystallography.Native-Bibliothek deaktivieren (Neustart erforderlich) | Auf verwalteten Code zurückfallen, falls die native (C++) Bibliothek nicht geladen werden kann |
| Gesamtes OpenGL-Rendering deaktivieren (Neustart erforderlich) | Für ältere GPUs / Remotedesktop |
| OpenGL-Textrendering deaktivieren (Neustart erforderlich) | Behelfslösung für Textdarstellungsprobleme auf manchen GPUs |
| (experimentell) GUI-Komponenten erfassen... | Entwicklerwerkzeug zum Speichern von GUI-Screenshots |

### Hilfe

| Menüpunkt | Beschreibung |
|-----------|-------------|
| Auf Updates prüfen | Nach Bestätigung startet die installierte Version das Update. Die portable Version öffnet die Downloadseite. |
| Hinweise | Bedienungshinweise anzeigen |
| Versionsverlauf | Den Versionsverlauf-Dialog öffnen |
| Lizenz | Die MIT-Lizenz anzeigen |
| GitHub-Repository | Das ReciPro-Repository im Browser öffnen |
| Fehler, Wünsche oder Kommentare melden | Die GitHub-Issues-Seite öffnen |
| Hilfe (Web) | Das Online-Handbuch auf GitHub Pages öffnen |

### Sprache

Die UI-Sprache auswählen: English, 日本語 (Japanisch), Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 oder 한국어. Die Änderung wird nach einem Neustart von ReciPro wirksam. Das mit <kbd>F1</kbd> oder **Hilfe ▸ Hilfe (Web)** geöffnete Online-Handbuch folgt derselben Einstellung.

### Makro

**Editor** öffnet das [Makro](20-macro/index.md)-Fenster, um ReciPro-Operationen mit Python-ähnlichen Skripten zu automatisieren ([integrierte Funktionen](20-macro/1-built-in-functions.md), [Beispiele](20-macro/2-examples.md)). Die registrierten Makros werden außerdem unterhalb von **Editor** aufgelistet; die Auswahl eines Eintrags führt das Makro direkt aus.

---

## Kristallorientierungssteuerung

Die Kristallorientierung wird von allen Fenstern gemeinsam genutzt, auch von den Beugungs-, HRTEM/STEM- und EBSD-Rechnungen, und legt die Richtung des Kristalls relativ zum einfallenden Strahl fest. Ein kurzes Video-Tutorial finden Sie auf der Seite [Bedienung](appendix/a0-how-to-use.md).

### Aktuelle Orientierung

![Aktuelle Orientierung](../assets/cap-de-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Zeigt die Kristallorientierung. Zum Drehen des Kristalls mit der linken Maustaste ziehen. Achsen: rot = *a*, grün = *b*, blau = *c*.

### Rotation rücksetzen
Stellt die Ausgangsorientierung wieder her. Die *c*-Achse steht senkrecht zum Bildschirm und zeigt zum Betrachter, die Projektion der *b*-Achse auf den Bildschirm zeigt nach oben.

### Zonenachse
Zeigt die zur Bildschirmnormalen nächstgelegene Zonenachse [*uvw*] an. Kandidaten sind die teilerfremden Indizes (ggT = 1) mit $|u|+|v|+|w|$ bis zur Grenze im max-UVW-Feld (1–100, Standard 30); ein Doppelklick auf die Indexbeschriftung (`[u v w]`) blendet dieses Feld ein bzw. aus.

### Euler-Winkel (Z-X-Z)
Stellen Sie die Kristallorientierung mit **Z–X–Z**-Euler-Winkeln ein. Die Drehungen erfolgen um laborfeste Achsen in der Reihenfolge \(\Psi\) (Z-Achse) → \(\Theta\) (X-Achse) → \(\Phi\) (Z-Achse). Siehe [Rotationsgeometrie](4-rotation-geometry.md) und [Anhang A1. Koordinatensystem](appendix/a1-coordinate-system/1-orientation.md) für Details.

### Pfeile

![Pfeile](../assets/cap-de-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

Dreht um den Winkel Schritt (Standard 10°). ↺ / ↻ drehen um die Bildschirmnormale. Aktivieren Sie Animation für kontinuierliche Drehung; Schritt ist dann eine Rate in °/s.

### Blick entlang

![Blick entlang](../assets/cap-de-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Richtet eine Zonenachse \([uvw]\) oder die Normale einer Kristallebene \((hkl)\) in Blickrichtung aus (die Ebene liegt dann parallel zum Bildschirm).

- **Fest**: Wenn aktiviert, werden alle nachfolgenden Drehungen (Pfeile, Ziehen mit der Maus) um die angegebene Zonenachse bzw. Ebenennormale ausgeführt. Nur eines der beiden **Fest**-Kästchen kann aktiv sein, und es lässt sich nicht aktivieren, solange der Index 0 0 0 ist.
- **Achse** / **Ebene**: Stellt die eingegebene Zonenachse bzw. Ebenennormale senkrecht zum Bildschirm, sodass sie zum Betrachter zeigt. Wenn beide gesetzt sind und die Achse in der Ebene liegt ($uh+vk+wl=0$), zeigt die jeweils andere auf dem Bildschirm nach oben; andernfalls wird eine Aufwärtsrichtung automatisch gewählt.

---

## Kristallliste

![Kristallliste](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

Die geladenen Kristalle (66 in der Standardinstallation). Wählen Sie einen aus, um seine Details anzuzeigen und ihn für Berechnungen zu verwenden. **Rechtsklick auf einen Kristall** für ein Kontextmenü: *Umbenennen*, *Als CIF exportieren*, *Duplizieren*, *Löschen*.

![Kristall-Bearbeitungsschaltflächen](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Schaltfläche | Aktion |
|--------|--------|
| Auf / Ab | Reihenfolge ändern |
| Duplizieren | Den ausgewählten Kristall kopieren |
| Löschen / Alle Kristalle leeren | Den ausgewählten Kristall / alle Kristalle entfernen |
| ↑ Hinzufügen ↑ / ↑ Ersetzen ↑ | Zur Liste hinzufügen oder den ausgewählten Eintrag ersetzen |

---

## Kristallinformation

Bearbeiten Sie Gitterparameter, Symmetrie und Atome; ziehen Sie CIF/AMC-Dateien per Drag & Drop hinein, um eine Struktur zu laden.

> **Wichtig**: Drücken Sie **↑ Hinzufügen ↑** oder **↑ Ersetzen ↑**, um Änderungen zu speichern. Sonst gehen sie verloren, sobald Sie einen anderen Kristall auswählen.

![Crystal Control](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

Der obere Bereich des Panels zeigt stets **Name** (Kristallname), **Summenformel** (chemische Formel, aus der Atomliste berechnet), **Z** (Anzahl der Formeleinheiten pro Elementarzelle) und **Farbe** (die Anzeigefarbe in der 3D-Strukturansicht und für die Kurven von Beugungsprofilen). Die Schaltflächen **Symmetrieinfo** und **Strahlwechselwirkung** öffnen die Fenster [Symmetrieinformationen](2-symmetry-information.md) und [Strahl-Wechselwirkung](3-beam-interaction.md).

### Registerkarte Basisinfo {#basic-info-tab}

![Basisinfo](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

| Element | Beschreibung |
|------|------|
| Gitterkonstanten | a, b, c (**Einheit**: Å = 10⁻¹⁰ m oder nm; bleibt für den nächsten Start erhalten) und α, β, γ. Die Wahl einer Symmetrie schränkt sie automatisch ein (z. B. a=b=c, α=β=γ=90° für kubisch). |
| Symmetrie | Wählen Sie **Kristallsystem**, **Punktgruppe** und **Raumgruppe**. Geben Sie in das Feld **Suchen** ein, um passende Kandidaten aufzulisten (Groß-/Kleinschreibung beachten). |
| Zellvolumen / Zellmasse | Das Volumen wird entsprechend der **Einheit**-Auswahl in Å³ / nm³ angezeigt; die Masse in 10⁻²⁴ g. |
| Molvolumen / Molmasse / Dichte | Molvolumen (cm³/mol, pro Formeleinheit), molare Masse (g/mol) und Dichte (g/cm³). Wird **nur angezeigt, wenn Atome eingegeben wurden**. |
| Mittleres Z (Anzahl) / Mittleres Z (Masse) / Mittleres A | Nach Atomzahl bzw. Masse gemittelte Ordnungszahl und mittlere molare Masse bezogen auf ein Mol Atome (g/mol). Die Besetzungsgrade gehen in die Mittelwerte ein. |
| Fehler anzeigen | Die Fehlerfelder (±) der Gitterkonstanten anzeigen. |
| Change axes/origin setting | Wie der Kontextmenüpunkt **Achsen-/Ursprungseinstellung ändern**. |
| Atomdichte / Elektronendichte | Anzahl der Atome bzw. Elektronen pro Zellvolumen, angezeigt in Å⁻³ / nm⁻³ entsprechend der **Einheit**-Auswahl. |

### Registerkarte Atominfo {#atom-tab}

![Atominfo](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

Legen Sie Spezies, Position, Temperaturfaktor und Streufaktor jedes Atoms fest. Bearbeiten Sie die Atomliste mit **Hinzufügen**, **Ersetzen** (die ausgewählte Zeile ersetzen), **Hoch/Runter** (Reihenfolge ändern) und **Löschen**. Die Liste zeigt außerdem für jede Lage die Multiplizität (**Mult.**), den Wyckoff-Buchstaben (**Wyck.-Buchst.**) und die Lagesymmetrie (**Lagesym.**).

| Element | Beschreibung |
|------|------|
| Label | Atomkennung (beliebiger Bezeichner). |
| Element | Element (einschließlich Ionenwertigkeit). |
| X, Y, Z | Fraktionelle Koordinaten (0–1). Brüche wie 1/2 oder 2/3 können eingegeben werden. |
| Occ | Besetzung (0–1). |

**Koordinaten nahe einer speziellen Lage**: Koordinaten aus einer Datenbank, einer CIF-Datei oder einer gespeicherten Kristallliste können durch Rundung knapp neben einer speziellen Lage liegen (zum Beispiel x, 2x, z als .098, .197, .238). ReciPro verschiebt das Atom beim Einlesen des Kristalls dann auf die spezielle Lage, damit dasselbe Atom nicht zwei- oder dreimal gezählt wird. Das geschieht auch, wenn sich äquivalente Atome mit einer Gesamtbesetzung über 1 überlappen würden und die Verschiebung höchstens 0,05 Å beträgt. Aufgespaltene Lagen (Gesamtbesetzung bis 1) und von Hand eingegebene Koordinaten bleiben unverändert.

**Überlappende Atome**: Einige Datenbankeinträge enthalten zwei voll besetzte Elemente auf derselben Lage. Liegen Atome weniger als 0,5 Å voneinander entfernt und ist die Summe ihrer Besetzungen größer als 1,1, listet ReciPro sie auf und fragt vor dem Start einer Berechnung für HRTEM, STEM, Potential, CBED, ALCHEMI oder ein EBSD-Master-Pattern, ob Sie fortfahren möchten. Bei dynamisch berechneten SAED- und PED-Mustern erscheint eine Warnung in der Statusleiste. Wasserstoffatome werden nicht mitgezählt, weil viele Einträge das H von Wasser oder OH an der Position des O angeben.

Klicken Sie mit der rechten Maustaste auf eine Atomzeile und wählen Sie **Äquivalente Atompositionen anzeigen**, um alle durch die Symmetrieoperationen der Raumgruppe erzeugten Positionen aufzulisten; die Schaltfläche **Kopieren** kopiert die Liste als tabulatorgetrennten Text.

Mit **Ursprungsverschiebung** addieren Sie denselben Verschiebungsvektor zu den fraktionellen Koordinaten aller Atome. Für einen voreingestellten Vektor wählen Sie das Vorzeichen mit **+** oder **-** und klicken dann auf die entsprechende Schaltfläche, z. B. (⅛ ⅛ ⅛) oder (¼ ¼ ¼). Für andere Verschiebungen geben Sie die Komponenten mit Vorzeichen ein und klicken auf **Benutzerdefinierte Verschiebung anwenden**. Die Auswahl **+** oder **-** hat darauf keinen Einfluss.

**Auslenkung (B)** (Debye–Waller- / Temperaturfaktor):

| Element | Beschreibung |
|------|------|
| Notation | Die U- oder B-Notation verwenden. Beim Umschalten werden die angezeigten Werte umgerechnet ($B = 8\pi^2 U$). |
| Modell | **Isotrop** oder **Anisotrop**. Liegen für ein Atom nur anisotrope Auslenkungsparameter vor, trägt ReciPro beim Wechsel zu **Isotrop** automatisch den äquivalenten isotropen Wert ein. |
| U##, β## | Für den anisotropen Fall jede Komponente eingeben: $U_{ij}$ in Å² oder in der B-Notation die dimensionslosen $\beta_{ij} = 2\pi^2 a^*_i a^*_j U_{ij}$ (wie B(i,j) in AMCSD-Dateien). |

**Streufaktor**: Wählen Sie den für jedes Atom verwendeten Streufaktor.

| Strahlung | Quelle / Einstellung |
|-----------|------|
| X-ray | Streufaktoren einschließlich Ionenwertigkeit (International Tables for Crystallography, Vol. C). |
| Electron | Neutrale Atome verwenden die Parameter von Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C, Ionen die von Peng (1998), *Acta Cryst.* **A54**, 481–485. In dynamischen Rechnungen werden Atome mit zugewiesenem Ionenladungszustand als neutral behandelt, solange **Ionische Streufaktoren verwenden** nicht aktiviert ist. |
| Neutron | Neutronen-Streulängen. Wählen Sie **Natural isotope abundance** oder **Custom isotope abundance** (eine beliebige Isotopenzusammensetzung). |

### Registerkarte Lit. {#reference-tab}

![Lit.](../assets/cap-de-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Erfassen Sie die Quelle der Struktur: **Note**, **Autoren**, **Zeitschrift** und **Titel**.

### Kontextmenü (Rechtsklick)

Die wichtigsten Punkte, die ein Rechtsklick auf einen leeren Bereich des Steuerelements anzeigt:

| Menüpunkt | Aktion |
|-----------|------|
| Details der chemischen Zusammensetzung | Öffnet das Fenster [Details der chemischen Zusammensetzung](#chemical-composition) (Gew.-%, Atom-%, normierte Atomanzahl, Umrechnung in Oxide). |
| Strahlwechselwirkung | Öffnet das Fenster [Strahl-Wechselwirkung](3-beam-interaction.md). |
| Symmetrieinformation | Öffnet das Fenster [Symmetrieinformationen](2-symmetry-information.md). |
| Aus CIF oder AMC importieren... | Lädt einen Kristall aus einer CIF-/AMC-Datei. |
| Als CIF exportieren | Exportiert den aktuellen Kristall als CIF. |
| Gitterkonstanten zurücksetzen | Stellt die Zellkonstanten auf die zuerst geladenen Werte zurück. |
| In Raumgruppe P1 umwandeln | Erweitert die Struktur auf die Raumgruppe P1. |
| In eine Überstruktur umwandeln | Konvertiert in eine Überstruktur mit ganzzahligen Vielfachen von a, b, c (Größendialog). |
| Achsen-/Ursprungseinstellung ändern | Konvertiert in eine andere Achsen-/Ursprungsaufstellung derselben Raumgruppe. |

#### Details der chemischen Zusammensetzung {#chemical-composition}

![Details der chemischen Zusammensetzung](../assets/cap-de-auto/FormChemicalComposition.png)

Zeigt die Zusammensetzung des im Hauptfenster gewählten Kristalls, berechnet aus der Atomliste (die Atomanzahl jedes Elements ist die Summe von Multiplizität × Besetzung über seine Lagen).

- Die rechte Tabelle zeigt **Gew.-%**, **Atom-%** und **Atome (normiert)** für jedes Element; die linke Tabelle zeigt die Atome pro Zelle. Klicken Sie in der linken Tabelle auf ein Feld der normierten Spalte und geben Sie eine Atomanzahl ein, um dieses Element zum Bezug zu machen (z. B. O = 24). Standardmäßig ist O (sonst das erste Element) der Bezug, und die Spalte zeigt die chemische Formel.
- **Oxide**, **Halogenide** und **Sulfide** (nur die zutreffenden werden angezeigt) rechnen die Zusammensetzung in solche Komponenten um, mit der **Valenz** jedes Elements. Die Valenzen sind editierbar (Brüche wie 8/3 sind erlaubt). Ohne Eingabe gilt für Fe 2, für andere Elemente die Valenz des für den Röntgen-Streufaktor gewählten Ions, sonst eine übliche Oxidationsstufe. **Σ=0** setzt die Valenz, mit der die Gesamtladung null wird, und **Zurücksetzen** löscht die eingegebenen Valenzen. Eingegebene Valenzen bleiben beim Kristall und werden in XML-Kristalllisten gespeichert.
- **Eingabereihenfolge** / **Ordnungszahl** schalten die Reihenfolge der Elemente um.

---

## Funktionen-Panel {#functions}

Die Schaltflächen rechts öffnen die unten aufgeführten Fenster.

![Funktionen-Panel](../assets/cap-de-auto/FormMain.toolStripContainer1.toolStrip1.png)

| Schaltfläche | Beschreibung | Details |
|--------|-------------|---------|
| Kristalldatenbank | Kristalle in der mitgelieferten AMCSD und der lokal gespeicherten, zuvor heruntergeladenen COD suchen und importieren | [1. Kristalldatenbank](1-crystal-database.md) |
| Symmetrie-Information | Raumgruppeninformationen und Symmetriediagramme aus *International Tables* Vol. A | [2. Symmetrieinformationen](2-symmetry-information.md) |
| Strahl-Wechselwirkung | Strahl-Kristall-Wechselwirkung: Reflexe, Abschwächung, Streufaktoren, Fluoreszenz | [3. Strahl-Wechselwirkung](3-beam-interaction.md) |
| Rotations-Geometrie | 3D-Rotationsmatrix / Goniometerwinkel | [4. Rotationsgeometrie](4-rotation-geometry.md) |
| Struktur-Ansicht | 3D-Kristallstruktur | [5. Strukturansicht](5-structure-viewer.md) |
| Stereonetz | Stereografische Projektion | [6. Stereonetz](6-stereonet.md) |
| Beugungs-Simulator | Einkristall-Röntgen-/Elektronenbeugung | [7. Beugungssimulator](7-diffraction-simulator/index.md) |
| Bahn-Simulator | Monte-Carlo-Simulation von Elektronenbahnen | [8. Elektronenbahnen](8-electron-trajectory.md) |
| HRTEM/STEM-Simulator | HRTEM-/STEM-Bildsimulation | [9. HRTEM/STEM-Simulator](9-hrtem-stem-simulator/index.md) |
| Spot ID v1 | SAED-Musterindizierung (früher „TEM ID") | [10. Spot ID v1](10-spot-id.md) |
| Spot ID v2 | Reflexerkennung & Indizierung | [11. Spot ID v2](11-spot-id-v2.md) |
| EBSD-Simulator | EBSD-Mustersimulation | [12. EBSD-Simulation](12-ebsd-simulation.md) |
