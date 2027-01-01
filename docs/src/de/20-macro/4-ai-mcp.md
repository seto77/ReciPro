---
title: ReciPro mit KI-Assistenten nutzen (MCP)
---

# ReciPro mit KI-Assistenten nutzen (MCP) — Vorschau

Wenn Sie ReciPro bei einem **KI-Assistenten** wie Claude oder ChatGPT [registrieren](#register), können Sie im Chat nach Kristallen suchen und Beugungsmuster oder elektronenmikroskopische Bilder berechnen lassen. Zum Beispiel:

> Berechne mit ReciPro das dynamische SAED-Muster von Quarz entlang [0001] bei 200 kV für Probendicken von 10 bis 200 nm in Schritten von 10 nm. Zeige mir das Muster bei 200 nm und den Verlauf der Intensitäten in Abhängigkeit von der Dicke.

![SAED-Muster von Quarz entlang [0001] bei 200 nm Probendicke](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Reflexintensitäten von Quarz in Abhängigkeit von der Probendicke](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

Der KI-Assistent startet ReciPro im Hintergrund; Sie müssen ReciPro also nicht geöffnet lassen. Da der Assistent den Kristall und die Orientierung aus einem geöffneten ReciPro-Fenster nicht übernimmt, geben Sie den Kristall und die Bedingungen im Chat an.

!!! warning "Wenn Sie mit unveröffentlichten Daten arbeiten"
    Die Berechnungen laufen auf Ihrem PC. Ihre Chatnachrichten und die Antworten, die ReciPro dem KI-Assistenten liefert, werden jedoch in der Regel an einen Cloud-Dienst übermittelt. Standardmäßig gibt ReciPro bei eigenen CIF-Dateien weder Atomkoordinaten noch Abbildungen oder Intensitäten weiter. Der Assistent kann die Daten dennoch erhalten, wenn er Ihre Dateien selbst liest oder ein von Ihnen freigegebenes Makro die Daten ausgibt ([Eigene Kristalle verwenden](#own-crystals)).

!!! note "Was ist MCP?"
    Das Model Context Protocol (MCP) ist ein offener Standard, über den KI-Assistenten Funktionen anderer Programme nutzen können. Die Unterstützung in ReciPro ist eine Vorschau. Funktionsumfang und Bedienung können sich noch ändern.

---

## Unterstützte KI-Assistenten

Sie können die folgenden Anwendungen nutzen, wenn sie auf demselben Windows-PC wie ReciPro installiert sind.

| Bezeichnung in ReciPro | Anwendungen |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop und Claude Code (Terminal und VS-Code-Erweiterung); werden beide gefunden, registriert sich ReciPro bei beiden zugleich. |
| **ChatGPT/Codex** | Die Desktop-App von ChatGPT und Codex (Terminal und IDE-Erweiterung). Wählen Sie in der ChatGPT-Desktop-App **Codex** und unter **Work in** die Option **This computer**. In einem gewöhnlichen Chat lässt sich ReciPro unter Umständen nicht aufrufen. |
| **Google Antigravity** | App, IDE und Terminalversion von Antigravity. |

KI-Assistenten im Webbrowser oder auf dem Smartphone können ReciPro nicht nutzen. Bei anderen, die einen MCP-Server auf Ihrem PC starten können, lässt sich ReciPro [manuell registrieren](#manual).

---

## Registrierung in ReciPro {#register}

1. Öffnen Sie in ReciPro **Optionen → KI-Anbindung (MCP)…**.
2. Beenden Sie den KI-Assistenten, den Sie verwenden möchten.
3. Klicken Sie in der Zeile dieses KI-Assistenten auf **Registrieren**. ReciPro aktualisiert die Konfigurationsdatei sofort. Im Feld **Änderungen** sehen Sie, welche Dateien und Zeilen geändert wurden. ReciPro legt von jeder vorhandenen Konfigurationsdatei eine Sicherungskopie im selben Ordner an.
4. Starten Sie den KI-Assistenten neu.

![Fenster „KI-Anbindung (MCP)“](../../assets/mcp/setup-de.png){ width="530" }

### Registrierung prüfen

Probieren Sie die folgende Anfrage aus. Werden Sie gefragt, ob ein Werkzeug verwendet werden darf, prüfen Sie, ob es zu ReciPro gehört, und erlauben Sie es.

> Ermittle mit ReciPro den Netzebenenabstand von (101) in Quarz. Wie lautet die AMCSD-Nummer des verwendeten Kristalls?

Der Netzebenenabstand beträgt etwa 3,34 Å, die AMCSD-Nummer lautet 0006362. Der KI-Assistent kennt möglicherweise beide Werte auch ohne ReciPro. Wenn der Chat Werkzeugaufrufe anzeigt, prüfen Sie daher, ob `resolve_crystal` und `crystal_geometry` ausgeführt wurden.

??? info "Registrierung aktualisieren oder entfernen und Statusanzeigen verstehen"

    - **Nach einem Update von ReciPro** ist keine erneute Registrierung nötig, solange `ReciPro.exe` am selben Ort liegt. Haben Sie den Ordner der portablen Version (ZIP) verschoben oder sie in einen anderen Ordner entpackt, beenden Sie den KI-Assistenten, öffnen Sie dieses Fenster in der gewünschten Version von ReciPro, klicken Sie auf **Aktualisieren** und starten Sie den Assistenten wieder.
    - **Zum Aufheben der Registrierung** beenden Sie den KI-Assistenten und klicken Sie auf **Entfernen**. Ergebnisse, importierte Kristalle und Makrofreigaben bleiben erhalten.
    - **Keine Einstellungen** – Starten Sie den KI-Assistenten einmal und öffnen Sie dieses Fenster erneut.
    - **Teilweise registriert** – ReciPro ist nur bei einer der beiden Anwendungen Claude Desktop und Claude Code registriert (siehe das Feld **Änderungen**).
    - **Name bereits vergeben** – Es gibt bereits eine andere Registrierung namens `recipro`. ReciPro überschreibt sie nicht: Prüfen Sie die Einstellungen des KI-Assistenten.
    - **Mehrere Einstellungsdateien** – ReciPro hat mehrere Konfigurationsdateien für Claude Desktop gefunden. [Registrieren Sie ReciPro manuell](#manual) in der tatsächlich verwendeten Datei.
    - **Keine sichere Änderung möglich** – Prüfen Sie Speicherort, Format und Zugriffsrechte der Konfigurationsdatei. ReciPro lässt die Einstellungen unverändert.

---

## Beispiele für Anfragen

| Aufgabe | Beispiel |
|------|----------|
| Kristalle suchen oder zählen | Suche eine Forsteritstruktur, die bei Raumtemperatur und Normaldruck bestimmt wurde. / Wie viele AMCSD-Datensätze enthalten CO₃-Gruppen? |
| Netzebenenabstände, Winkel und Strukturfaktoren bestimmen | Wie groß sind die Netzebenenabstände und Elektronenstrukturfaktoren von (111) und (220) in Silicium und der Winkel zwischen den Ebenennormalen? |
| Gemessenes Beugungsmuster indizieren | In einem Elektronenbeugungsmuster von Silicium haben zwei Reflexe Netzebenenabstände von 3,14 Å und 1,92 Å. Vom direkten Strahl aus gesehen schließen sie einen Winkel von 90° ein. Welche Zonenachsen und Indizes kommen infrage? |
| Probenhalter kippen | Simuliere ein SAED-Muster von Silicium [001]. Wenn beide Kippwinkel in dieser Orientierung 0° sind, welche Kippwinkel des Doppelkipp-Probenhalters richten dann [103] an der Strahlachse aus? |
| Pulverreflexe auflisten | Liste für Quarz die Reflexe der Röntgenpulverbeugung (Cu Kα1) im Bereich 2θ von 20 bis 60° auf. |
| Stereonetz zeichnen | Zeichne für Silicium ein Stereonetz mit [001] im Zentrum und den Flächenpolen von {111} und {110}. |
| Kikuchi-Karte zeichnen | Zeichne für Silicium bei 200 kV eine Kikuchi-Karte um [110] und markiere die benachbarten Zonenachsen. |
| Elektronenbeugungsmuster berechnen (SAED, CBED) | Berechne das CBED-Muster von Silicium entlang [110] bei 200 kV, einem Konvergenzhalbwinkel von 3 mrad und einer Probendicke von 100 nm. |
| STEM-Bilder berechnen | Berechne HAADF- und BF-Bilder von Silicium entlang [110] bei 200 kV und einem Konvergenzhalbwinkel von 25 mrad für Dicken von 10 bis 40 nm in Schritten von 10 nm. |
| HRTEM-Bilder berechnen | Zeige HRTEM-Bilder einer 20 nm dicken Siliciumprobe entlang [110] bei 200 kV. Variiere den Defokus von −80 bis −40 nm in Schritten von 10 nm. |
| EBSD-Muster berechnen | Berechne das EBSD-Muster von Silicium bei 20 kV. Die Probe ist um 70° zum Detektor gekippt. Die Oberfläche ist (001), und [100] zeigt in Richtung des Gefälles. |
| Orientierung aus einem gemessenen EBSD-Muster bestimmen | Bestimme die Orientierung von Silicium im EBSD-Muster C:\Users\me\Desktop\si.tif. 20 kV, Probenkippung 70°, 0,05 mm pro Pixel, Musterzentrum 50 % von links und 30 % von oben, Detektorabstand 15 mm. ([Details](#ebsd-image)) |
| Eindringtiefe von Elektronen im REM bestimmen | Wie tief dringen Elektronen bei 15 kV und senkrechtem Einfall in Quarz ein? |
| In ReciPro weiterarbeiten | Öffne den STEM-Simulator von ReciPro mit den Einstellungen, die du für dieses STEM-Bild verwendet hast. |

Sie können auch [eigene CIF-Dateien](#own-crystals) und [eigene Makros](#own-macros) verwenden.

### Einstellungen für die Berechnung

- Geben Sie wichtige Bedingungen (Beschleunigungsspannung, Probendicke, Konvergenzhalbwinkel usw.) gleich an. Für die übrigen gelten die Standardwerte von ReciPro oder vom KI-Assistenten gewählte Werte.
- ReciPro liefert auch die verwendeten Einstellungen und **Hinweise** zu Standardwerten und Einschränkungen. Fehlen sie im Chat, schreiben Sie „Zeige mir die Einstellungen und Hinweise zu dieser Berechnung.“
- Zur Verfügung stehen die Standardkristalle Quarz und Silicium, rund 22 000 Datensätze der mitgelieferten Kristallstrukturdatenbank **AMCSD** und Ihre eigenen CIF-Dateien. Wenn Sie eine bestimmte Struktur benötigen, geben Sie die AMCSD-Nummer, die Raumgruppe, die Temperatur oder den Druck an.

??? info "Auswahl des Datensatzes und Auslenkungsparameter"

    - Datensätze derselben Phase werden danach geordnet, ob die Struktur gemessen oder modelliert wurde, wie nahe Temperatur und Druck den gewünschten Werten kommen (ohne Angabe: Umgebungsbedingungen) und ob Auslenkungsparameter vorliegen. Fehlende Werte gelten als 298 K und 0 GPa. Standardmäßig werden bis zu fünf Kandidaten geliefert. Ein namentlich angeforderter Standardkristall hat Vorrang.
    - „Quarz“ bezeichnet rechtsgängigen Quarz (AMCSD 0006362). Für die andere Form fragen Sie nach „linksgängigem Quarz“. Der Standardkristall „Silicium“ kombiniert die Struktur aus AMCSD 0012843 mit dem isotropen Auslenkungsparameter B = 0,4691 Å² bei 293 K nach Flensburg und Stewart (1999). Wenn Sie direkt nach AMCSD 0012843 fragen, wird dieser B-Wert nicht ergänzt.
    - Atomlagen ohne Auslenkungsparameter werden mit B = 0 berechnet (bei EBSD 0,5 Å²); ein Hinweis gibt dies an. Hat keine besetzte Lage einen positiven Auslenkungsparameter, lassen sich für Detektoren mit einem inneren Halbwinkel ab dem Konvergenzhalbwinkel (z. B. HAADF) keine STEM-Bilder berechnen. Bei kleineren Innenwinkeln berechnet ReciPro das Bild für ein statisches Gitter ohne thermisch diffuse Streuung.

### Längere Berechnungen

STEM-, CBED- und EBSD-Berechnungen können je nach Bedingungen mehrere Minuten oder länger dauern. Bleibt das Ergebnis aus, schreiben Sie „Warte, bis die Berechnung abgeschlossen ist, und zeige mir die Ergebnisse und Hinweise.“ Die Berechnung läuft auch nach dem Schließen des Chats weiter, und Sie können später etwa „Liste die heutigen Berechnungen von ReciPro auf“ oder „Brich diese Berechnung ab“ schreiben. Mit der `job_id`, die Sie zu Beginn erhalten, lassen sich die Ergebnisse ebenfalls abrufen. Ein Neustart des PCs unterbricht nicht abgeschlossene Berechnungen.

### Quantitative Auswertung {#quantitative}

- Grauwerte und Reflexgrößen sind für eine gute Erkennbarkeit angepasst. Vergleichen Sie Intensitäten anhand der Zahlenwerte in den CSV-Dateien und NumPy-Arrays im [Ergebnisordner](#files).
- Ändern Sie jeweils nur eine Einstellung und prüfen Sie, ob sich die für Sie wichtigen Intensitäten hinreichend wenig ändern. Behalten Sie bei STEM die Methode bei und variieren Sie Einstellungen wie die Winkelauflösung ([Genauigkeit und Grenzen der STEM-Berechnung](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Prüfen Sie, ob Kristallstruktur und Auslenkungsparameter zu Ihrer Probe passen.

??? info "Definition der Intensitäten"

    | Berechnung | Intensität |
    |------|------|
    | SAED (dynamisch) | Intensität \|ψ~g~\|² jeder gebeugten Welle an der Austrittsfläche bei einer einfallenden Welle der Amplitude 1. Die Intensitäten werden nicht für jede Dicke einzeln normiert. |
    | SAED (kinematisch) | Betragsquadrat des Elektronenstrukturfaktors \|F~g~\|² und Intensität relativ zum stärksten Reflex im gesamten Rechenbereich. Nicht nach Anregungsfehler oder Probendicke gewichtet. |
    | CBED | Beugungsintensität für jede Einfallsrichtung bei einer einfallenden Welle der Amplitude 1. In der Abbildung werden überlappende Scheiben addiert (Interferenz wird nicht berechnet). |
    | STEM | Berechneter Anteil der einfallenden Elektronen, die den Detektor erreichen (Summe aus elastischer und thermisch diffuser Streuung). Der elastische und der thermisch diffuse Anteil werden auch getrennt zurückgegeben. |
    | HRTEM | Intensität bezogen auf die einfallende Intensität ohne Probe und ohne Objektivblende. |
    | EBSD | Willkürliche Einheiten. |

---

## Eigene Kristalle verwenden (CIF) {#own-crystals}

Geben Sie den vollständigen Pfad einer CIF-Datei auf Ihrem PC an. Klicken Sie dazu im Explorer mit der rechten Maustaste auf die Datei und wählen Sie **Als Pfad kopieren**. Hängen Sie eine CIF-Datei mit unveröffentlichten Daten möglichst nicht an die Chatnachricht an. Bitten Sie den Assistenten, das ReciPro-Werkzeug `import_input` zu verwenden und die Datei nicht selbst zu lesen.

> Lies mit ReciPro die Datei C:\Users\me\Desktop\sample.cif ein und berechne das SAED-Muster entlang [110] bei 200 kV und einer Probendicke von 50 nm.

In der Standardeinstellung erhält der KI-Assistent unter anderem Summenformel, Raumgruppe und Gitterparameter, **aber keine Atomkoordinaten, Abbildungen oder Intensitäten**. Um die gespeicherten Abbildungen anzusehen, öffnen Sie selbst den [Ergebnisordner](#files). Bei SAED, CBED, STEM und HRTEM können Sie auch „Öffne das Ergebnis in ReciPro“ schreiben. Der Simulator übernimmt dann je nach Verfahren alle oder einen Teil der Einstellungen, und Sie können die Berechnung wiederholen.

ReciPro speichert eine Kopie der Struktur auf Ihrem PC, die Sie auch im nächsten Chat verwenden können. Sie können den Assistenten bitten, die importierten Kristalle aufzulisten oder die Kopie eines Kristalls zu löschen. Beim Löschen bleiben die ursprüngliche CIF-Datei und die Ergebnisordner (die den ursprünglichen Dateipfad und `show_*.cif` enthalten können) erhalten. Um eine frühere Berechnung mit diesem Kristall mit `show_result` zu öffnen, importieren Sie denselben Datenblock derselben CIF-Datei erneut.

??? info "Anforderungen an CIF-Dateien"

    - Dateien auf Netzlaufwerken und Dateien über 8 MiB lassen sich nicht einlesen.
    - Enthalten mehrere Datenblöcke sowohl Gitterparameter als auch Atomlagen, geben Sie die Nummer des Datenblocks an (`block_index`, 1–1000). Zählen Sie ab dem ersten Datenblock der Datei und zählen Sie auch Blöcke ohne Struktur mit.
    - Die Datei muss ein erkennbares Raumgruppensymbol oder eine vollständige Liste der Symmetrieoperationen enthalten. Die Raumgruppennummer allein genügt nicht.
    - ReciPro meldet, wenn es die Gitterparameter an die Raumgruppe anpassen oder anisotrope Auslenkungsparameter gemäß der Lagesymmetrie mitteln muss.
    - Für alle Atome verwendet ReciPro die Streufaktoren neutraler Atome. Ladungsangaben wie bei Fe³⁺ bleiben unberücksichtigt.

### Festlegen, welche Daten der KI-Assistent erhält

Wenn Sie Abbildungen im Chat sehen oder die weitergegebenen Daten stärker einschränken möchten, legen Sie eine Konfigurationsdatei an.

| Einstellung | Angaben zu eigenen Kristallen, die der KI-Assistent erhält |
|------|--------------|
| `by_origin` (Standard) | Summenformel, Raumgruppe, Gitterparameter, Anzahl der Atomlagen, Art der Auslenkungsparameter, Anzahl der Lagen mit fehlenden Werten, ausgewählte Recheneinstellungen und geometrische Größen wie Netzebenenabstände, Winkel und Positionen von Pulverreflexen. Bei Elektronenbahnen kommen Materialeigenschaften wie Dichte und mittlere Ordnungszahl sowie die Simulationsstatistik hinzu. Atomkoordinaten, Strukturfaktoren, Abbildungen und Intensitäten werden nicht übermittelt. |
| `strict` | Kristall-ID, Importzeitpunkte, Anzahl der Atomlagen, Angabe, ob Auslenkungsparameter vorliegen, Auftrags-ID, Art der Berechnung, Zeitpunkt der Auftragserteilung, Status, verstrichene Zeit, Fehlercodes und Hinweise. Bei Hinweisen, die Rückschlüsse auf die Struktur erlauben, wird nur gemeldet, dass ein Hinweis vorliegt. Werkzeuge etwa für Netzebenenabstände, Indizierung, Pulverbeugung, Stereonetze und Elektronenbahnen stehen für eigene Kristalle nicht zur Verfügung. |
| `all` | Jedes Werkzeug kann seine vollständige Antwort liefern, gegebenenfalls mit Atomkoordinaten, Strukturfaktoren, Abbildungen, Intensitäten und dem ursprünglichen Pfad der CIF-Datei. Für NumPy-Arrays und `manifest.json` liefert `job_result` nur die Dateipfade. |

!!! warning "`all` gilt auch für frühere Ergebnisse"
    Die Einstellung gilt für alle KI-Assistenten und Chats desselben Windows-Benutzers, auch für früher importierte Kristalle und ältere Ergebnisse. Ergebnisse für Standardkristalle und die mitgelieferten AMCSD-Datensätze bleiben selbst unter `strict` verfügbar, ausgenommen [Orientierungen aus gemessenen EBSD-Mustern](#ebsd-image). Bereits übermittelte Daten lassen sich durch Zurücksetzen der Einstellung nicht zurückholen.

??? info "Konfigurationsdatei anlegen"

    Legen Sie die folgende Datei mit einem Texteditor wie dem Windows-Editor an (achten Sie darauf, dass der Dateiname nicht auf `.txt` endet). Ist sie bereits vorhanden, ändern Sie nur den Wert von `return_policy`. Wählen Sie einen der drei Werte aus der Tabelle oben (das Beispiel unten verwendet `strict`, womit die wenigsten Informationen weitergegeben werden). Die Einstellung gilt ab dem nächsten Aufruf eines ReciPro-Werkzeugs.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    Fehlt die Datei oder enthält sie nur `{}`, verwendet ReciPro `by_origin`. Ist die Datei unlesbar oder `return_policy` falsch geschrieben oder sein Wert ungültig, verwendet ReciPro vorsichtshalber `strict`.

Diese Einstellung regelt nur die Datenweitergabe durch ReciPro. Ein KI-Assistent mit Zugriff auf Dateien auf Ihrem PC kann die CIF-Datei und die Ergebnisse auch direkt lesen. Im Chat angegebene Dateipfade werden unverändert übermittelt: Prüfen Sie, dass sie keine vertraulichen Angaben wie einen Benutzer- oder Probennamen enthalten.

---

## Orientierung aus einem gemessenen EBSD-Muster {#ebsd-image}

ReciPro vergleicht ein gemessenes EBSD-Muster mit berechneten Mustern und bestimmt die Kristallorientierung mit der besten Übereinstimmung. Geben Sie den vollständigen Pfad des Bildes und die Messbedingungen an:

- Kristallphase, Beschleunigungsspannung und Probenkippung
- Größe eines Pixels auf dem Detektor (Detektorbreite ÷ Bildbreite)
- Musterzentrum (vom linken und oberen Bildrand aus) und Abstand zwischen Probe und Detektor. EBSD-Programme definieren diese Werte unterschiedlich, nennen Sie daher auch das Programm
- Detektorneigung, falls der Schirm nicht senkrecht steht (von der Waagerechten aus gemessen: 90° = senkrecht, unter 90°, wenn der Schirm leicht nach oben zeigt)
- ob das Bild gegenüber der Ansicht vom Detektor zur Probe seitenverkehrt ist

Verwenden Sie ein Graustufenbild eines einzelnen Korns als TIFF (8, 16 oder 32 Bit), PNG, BMP oder JPEG (8 Bit) mit 64–2048 Pixeln je Seite und höchstens 32 MB. Der Untergrund muss nicht entfernt werden. Die Detektorposition wird zusammen mit der Orientierung angepasst, und zwar seitlich und im Abstand um bis zu 4 mm, in der Höhe um bis zu 13 mm.

| Ergebnis | Bedeutung |
|------|----------|
| `found` | Eine Orientierung passt deutlich besser als die anderen. |
| `ambiguous` | Die Orientierung ist nicht gesichert. Eine andere passt fast ebenso gut (vergleichen Sie `comparison.png`, `comparison_2.png` usw.), die Detektorposition hat die Grenze ihres Bereichs erreicht (prüfen Sie Musterzentrum, Abstand und Pixelgröße), oder die Übereinstimmung ist nicht deutlich genug, etwa wegen Rauschens, zu weniger Bänder oder einer falschen Phase (verwenden Sie einen größeren Bildausschnitt, vergleichen Sie mit anderen möglichen Phasen, oder prüfen Sie in `indexed.png`, ob die Zonenachsen auf den Kreuzungen der Bänder liegen). |
| `not_found` | Keine Orientierung passt eindeutig. Prüfen Sie Phase, Messbedingungen und Bildqualität. Wird nur ein kleiner Teil des Bildes verwendet, vergrößern Sie ihn. |

!!! warning "Auch falsche Bedingungen können `found` ergeben"
    Eine falsche Phase (vor allem eine mit ähnlicher Struktur), eine falsche Kippung oder ein seitenverkehrtes Bild lassen sich an einem einzelnen Muster nicht immer erkennen. Prüfen Sie diese Angaben gesondert. Wenn die Phase nicht sicher ist, lassen Sie die Orientierung für jede infrage kommende Phase am selben Bild bestimmen und vergleichen Sie die Abweichung (RMSE): Sie ist normalerweise bei der richtigen Phase am kleinsten, auch wenn der Unterschied gering sein kann.

In der Standardeinstellung erhält der KI-Assistent nur das obige Ergebnis, die beste Orientierung mit Abweichung (RMSE) und Detektorposition, die Bildgröße in Pixeln und die Anzahl der verwendeten Pixel sowie die Berechnungseinstellungen und Hinweise, mit `strict` auch diese Angaben nicht. Das gilt auch für Standardkristalle und AMCSD-Datensätze, denn das Bild stammt von Ihnen. Zum Vergleich der Bilder öffnen Sie `comparison.png` und `indexed.png` im [Ergebnisordner](#files). Dort bleiben auch die Pixelwerte Ihres Bildes gespeichert.

---

## Ergebnisdateien {#files}

Die Ergebnisse von SAED, CBED, STEM, HRTEM, EBSD und Makros werden in nach der `job_id` benannten Unterordnern des folgenden Ordners gespeichert (kopieren Sie den Pfad in die Adressleiste des Explorers). Sie können auch „Wo ist der Ergebnisordner?“ fragen.

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

Stereonetze, Kikuchi-Karten und Diagramme der Elektronenbahnen werden nicht als Dateien gespeichert. Bei eigenen CIF-Dateien erscheinen sie unter `by_origin` auch nicht im Chat: Verwenden Sie den jeweiligen Simulator in ReciPro.

??? info "Dateien im Ergebnisordner"

    | Datei | Inhalt |
    |----------|------|
    | `pattern.png` | SAED und CBED – Beugungsmuster, bei einer Dickenserie das Muster für die letzte Dicke |
    | `thickness_curves.png` | SAED (dynamisch): Intensität in Abhängigkeit von der Dicke, bei mehreren Dicken. Bis zu fünf Kurvengruppen, geordnet nach der höchsten Intensität innerhalb der Serie. Reflexe mit nahezu gleichem Verlauf teilen sich eine Kurve. Die Legende gibt ihre Anzahl an (z. B. ×6) |
    | `reflections.csv` | SAED – Indizes, Netzebenenabstand (nm), Position im reziproken Raum (nm⁻¹) und Intensität der Reflexe (bei dynamischer Berechnung für jede Dicke) |
    | `bright_field.png` | CBED – Scheibe des durchgehenden Strahls (000, Hellfeld) für jede Dicke |
    | `disks.csv`, `disks.npy` | CBED: Tabelle mit mittlerer und maximaler Intensität jeder Scheibe sowie Intensitäten aller Scheibenpixel (NumPy-Array [Dicke, Scheibe, Zeile, Spalte]; wählen Sie die Scheibe über den bei null beginnenden `disk_index` der CSV-Datei aus; Pixel außerhalb der Scheibe sind `NaN`) |
    | `haadf.png` (je nach Detektor `bf.png`, `abf.png` oder `laadf.png`; `stem.png` zum Beispiel bei eigenen Detektorwinkeln) | STEM: Bilder für jede Dicke und jeden Defokus (mit gemeinsamer Grauskala innerhalb dieser Abbildung) |
    | `components.png` | STEM: Gesamtbild, elastischer Anteil und thermisch diffuser Anteil (TDS) bei der letzten Dicke und dem Defokus, der 0 am nächsten liegt (mit unabhängigen Grauskalen) |
    | `haadf.npy` (nach dem Detektor benannt), `series.csv` | STEM: Bilder als Zahlen (NumPy-Array [Dicke, Defokus, Komponente, Zeile, Spalte]; die Komponenten sind Gesamtintensität, elastische Streuung und TDS) sowie Bildstatistik mit Mittelwert, Minimum und Maximum. `rms_contrast` ist die Standardabweichung der Gesamtintensität geteilt durch ihren Mittelwert. `tds_fraction` ist die mittlere TDS-Intensität geteilt durch die mittlere Gesamtintensität |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: Bilder mit unabhängigen Grauskalen (variieren Dicke und Defokus, entsprechen die Zeilen den Dicken und die Spalten den Defokuswerten; andernfalls von links nach rechts und von oben nach unten), Bilder als Zahlen (NumPy-Array [Dicke, Defokus, Zeile, Spalte]) sowie Mittelwert, Minimum, Maximum und Kontrast (max − min)/(max + min) jedes Bildes |
    | `pattern.png`, `pattern_flattened.png` (bei mehreren Orientierungen `pattern_1.png`, `pattern_1_flattened.png` usw. sowie `overview.png` und `overview_flattened.png`. Standardmäßig werden nur die Übersichten geliefert; fordern Sie einzelne Muster über die Nummer der Orientierung an) | EBSD: berechnetes Muster und Muster mit Untergrundkorrektur |
    | `patterns.npy`, `zone_axes.csv` | EBSD – Intensitäten vor der Untergrundkorrektur (NumPy-Array [Orientierung, Zeile, Spalte]) und Positionen der Zonenachsen in jedem Muster |
    | `comparison.png`, `indexed.png` (weitere Kandidaten als `comparison_2.png` usw.) | Orientierung aus einem EBSD-Muster – gemessenes und angepasstes Bild im Vergleich sowie gemessenes Bild mit den Zonenachsen |
    | `candidates.csv`, `measured.npy`, `fitted.npy`, `mask.npy` | Orientierung aus einem EBSD-Muster – Tabelle der Kandidaten, gemessenes Bild, angepasste Bilder (NumPy-Array [Kandidat, Zeile, Spalte]) und verwendete Pixel (1) |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Makro – ausgeführtes Makro, Argumente, Ausgabe von `print()`, Fehlermeldungen und vom Makro gespeicherte Dateien |
    | `show_*.cif`, `show_*.mcr` | Kristall und Makro zum Öffnen des Ergebnisses in ReciPro |
    | `manifest.json` | Protokoll der Berechnung mit ReciPro-Version, angeforderten und tatsächlich verwendeten Bedingungen, Definitionen von Größen wie der Intensität und Hashwerten der Dateien |
    | `error.json` | Fehlerbeschreibung bei fehlgeschlagener Berechnung |

---

## Fehlerbehebung

| Problem | Abhilfe |
|------|----------|
| Der KI-Assistent verwendet ReciPro nicht | Ergänzen Sie Ihre Anfrage um „Verwende ReciPro“. Hilft das nicht, prüfen Sie im Fenster [KI-Anbindung (MCP)](#register), ob der Status **Registriert** lautet. Starten Sie dann den KI-Assistenten neu. |
| ReciPro ist registriert, führt aber keine Berechnungen aus | Wurde `ReciPro.exe` verschoben, beenden Sie den KI-Assistenten und klicken Sie auf **Aktualisieren**. |
| Es öffnet sich kein ReciPro-Fenster | Das ist normal: Die Berechnungen laufen im Hintergrund. Bei SAED, CBED, STEM und HRTEM öffnen Sie mit „Öffne das Ergebnis in ReciPro“ den Simulator. |
| Abbildungen meines Kristalls fehlen im Chat | In der Standardeinstellung erhält der KI-Assistent keine Abbildungen ([Eigene Kristalle verwenden](#own-crystals)). |
| HAADF-STEM-Bilder lassen sich nicht berechnen | Mindestens eine besetzte Atomlage braucht einen positiven Auslenkungsparameter. Suchen Sie einen anderen Datensatz, der zu Ihren Bedingungen passt, oder ergänzen Sie in der CIF-Datei belegte Werte und importieren Sie sie erneut. |
| Eine Berechnung startet nicht | Möglicherweise wartet sie (`queued`) auf das Ende einer anderen Berechnung derselben Gruppe ([Werkzeugliste](#tools)). Sie können den Assistenten bitten, die wartenden Berechnungen aufzulisten oder eine bestimmte Berechnung abzubrechen. |
| Die erste Suche dauert lange oder schlägt fehl | Liegt die portable Version in OneDrive (z. B. auf dem Desktop), klicken Sie mit der rechten Maustaste auf ihren Ordner und wählen Sie **Immer auf diesem Gerät beibehalten**. |
| **Registrieren** lässt sich nicht anklicken (portable Version) | Entpacken Sie die gesamte ZIP-Datei in einen dauerhaften Ordner und starten Sie ReciPro von dort. |
| ReciPro lässt sich nicht aktualisieren (Datei in Gebrauch) | Warten Sie, bis die Berechnungen abgeschlossen sind. Beenden Sie dann den KI-Assistenten und aktualisieren Sie ReciPro. |
| Die Ursache ist unklar | Siehe `error.json` im Ergebnisordner, falls vorhanden, und das MCP-Protokoll des KI-Assistenten. |

---

## Eigene Makros vom KI-Assistenten ausführen lassen {#own-macros}

Der KI-Assistent kann auch Makros ausführen, die Sie im [Makro-Editor](index.md) gespeichert haben. Ein Makro lässt sich erst ausführen, wenn Sie es freigegeben haben.

!!! warning "Vor der Freigabe eines Makros"
    - Ein Makro läuft mit Ihren Zugriffsrechten und kann Dateien lesen, ändern und löschen. Geben Sie nur Makros frei, deren Funktionsweise Sie verstehen und die mit beliebigen Argumenten des KI-Assistenten sicher sind.
    - Auch unter `strict` kann der KI-Assistent Namen und Beschreibungen der freigegebenen Makros sowie Namen, Typen, Standardwerte und Beschreibungen ihrer Argumente abrufen. Ein Makro mit `# mcp-return: output` übermittelt unter `by_origin` oder `all` auch die Ausgabe von `print()`, einschließlich Angaben zu Ihren eigenen Kristallen. Halten Sie beides frei von vertraulichen Daten.

1. Öffnen Sie in ReciPro über **Makro → Editor** den Makro-Editor. Schreiben Sie wie im Beispiel unten eine Beschreibung und bei Bedarf die Argumente an den Anfang des Makros. Geben Sie einen eindeutigen Namen mit höchstens 200 Zeichen ein. Klicken Sie auf **Add** oder zum Ändern eines vorhandenen Listeneintrags auf **Replace**.
2. Öffnen Sie **Optionen → KI-Anbindung (MCP)…** und klicken Sie auf **Makros…**.
3. Wählen Sie ein Makro aus der Liste, lesen Sie den Inhalt und kreuzen Sie das Makro an. Aktivieren Sie dann **KI darf die unten angekreuzten Makros ausführen**. Der KI-Assistent muss nicht neu gestartet werden.

Die Freigabe gilt für alle KI-Assistenten, bei denen Sie ReciPro registriert haben. Wenn Sie den Namen oder den Inhalt eines Makros ändern, müssen Sie es erneut freigeben. Entfernen Sie das Häkchen, um die Freigabe zu widerrufen (ein bereits laufendes Makro läuft weiter; bitten Sie den Assistenten gesondert, es abzubrechen).

??? example "Beispiel für die Suche nach Kristallen mit einem bestimmten Netzebenenabstand in der Kristallliste"

    Für jeden Kristall sucht das Makro die Ebene (Indizes zwischen −3 und 3), deren Netzebenenabstand dem vorgegebenen Wert am nächsten kommt. Es überspringt Reflexe, die aufgrund der Raumgruppe verboten sind, und berechnet keine Intensitäten. **Unter `by_origin` oder `all` erhält der KI-Assistent die Kristallnamen, die Ebenenindizes und die Abweichungen vom vorgegebenen Netzebenenabstand.**

    ```python
    # mcp: Finds the crystals in my crystal list that have a plane (indices between -3 and 3) with a given d-spacing
    # mcp-arg: d number 3.34 d-spacing in angstroms
    # mcp-arg: tolerance number 0.02 largest allowed difference in angstroms
    # mcp-return: output

    d = mcp_args["d"]
    tolerance = mcp_args["tolerance"]
    order = [0, 1, -1, 2, -2, 3, -3]
    for i in range(ReciPro.CrystalList.Count):
        ReciPro.CrystalList.SelectedIndex = i
        best = None
        for h in range(4):
            for k in order:
                for l in order:
                    if h == k == l == 0 or ReciPro.Crystal.GetExtinctionRule(h, k, l) != "":
                        continue
                    difference = abs(ReciPro.Crystal.GetDSpacingInAng(h, k, l) - d)
                    if best is None or difference < best[0] - 1e-9:
                        best = (difference, h, k, l)
        if best is not None and best[0] <= tolerance:
            print("%s: (%d %d %d) differs by %.3f" % ((ReciPro.Crystal.Name,) + best[1:] + best[:1]))
    ```

    Nach der Freigabe können Sie beispielsweise folgende Frage stellen.

    > Welche Kristalle in meiner Liste haben eine Ebene mit einem Netzebenenabstand von 2,355 ± 0,005 Å? Verwende dafür mein ReciPro-Makro.

??? info "Angaben am Anfang eines Makros"

    Die Zeilen, die mit `# mcp` beginnen, müssen vor jeder anderen Anweisung stehen.

    | Zeile | Bedeutung |
    |----|------|
    | `# mcp: description` | Was das Makro tut (erforderlich). Weitere Zeilen mit `# mcp:` setzen die Beschreibung fort. |
    | `# mcp-arg: name type default description` | Eine Zeile je Argument. Im Makro lesen Sie den Wert mit `mcp_args["name"]` aus. Namen bestehen aus bis zu 40 ASCII-Buchstaben, Ziffern oder Unterstrichen und beginnen nicht mit einer Ziffer. Bis zu 32 Argumente. Die Beschreibung ist optional. |
    | `# mcp-return: output` | Erlaubt die Übermittlung der Ausgabe von `print()` an den KI-Assistenten. Fehlt diese Zeile oder gilt `strict`, erfährt der Assistent nur den Auftragsstatus und ob das Makro erfolgreich war. |

    Argumenttypen mit je einem Beispiel für einen Standardwert: `number` `3.34`, `integer` `5`, `boolean` `true`, `string` (Text) `"Quartz"`

??? info "Ausführung eines Makros und Weitergabe von Daten"

    - **Kristallliste und Einstellungen** – Das Makro läuft in einer neuen Instanz von ReciPro. Diese übernimmt die Kristallliste und die Einstellungen vom letzten Beenden des Programms. Änderungen, die das Makro daran vornimmt, werden nicht gespeichert.
    - **Probelauf** – Sie können das Makro zunächst im Makro-Editor ausführen (die Argumente haben dabei ihre Standardwerte, und die Ausgabe von `print()` wird nicht angezeigt).
    - **Umfang der Ausgabe** – Die ersten 1 000 000 Zeichen der Ausgabe von `print()` werden auf Ihrem PC gespeichert. Endet ein Makro mit `# mcp-return: output` erfolgreich, erhält der KI-Assistent höchstens die ersten 20 000 Zeichen. Ob sie übermittelt werden, hängt, auch bei früheren Ausführungen, von der Freigabe des Makros und von `return_policy` zum Zeitpunkt des Abrufs ab.
    - **Fehler** – Fehlermeldungen werden auf Ihrem PC gespeichert und dem KI-Assistenten nicht übermittelt.
    - **Dateien speichern** – Dateien ohne vollständigen Pfad landen im Unterordner `work` des Ergebnisordners. Geben Sie immer einen Dateinamen an, etwa in `ReciPro.File.SaveText(text, "result.txt")`. Öffnet sich ein Dialog zur Dateiauswahl, wartet das Makro vergeblich auf eine Eingabe.
    - **Zeitlimit** – Das Makro wird standardmäßig 10 Minuten nach dem Start des ausführenden ReciPro abgebrochen. Bei der Auftragserteilung kann der Assistent `timeout_minutes` auf 0,1 bis 60 setzen, die Frist während der Ausführung aber nicht verlängern. Ein abgebrochenes Makro kann bereits Dateien geändert haben.
    - **Nach dem Widerruf einer Freigabe** bleiben die Namen bereits ausgeführter Makros in den Berechnungsprotokollen erhalten.

---

## Manuelle Registrierung {#manual}

In der Regel genügt die [Registrierung in ReciPro](#register). Wenn Sie einen anderen KI-Assistenten verwenden oder die Einstellungen selbst verwalten möchten, tragen Sie die folgenden Werte ein.

| Eintrag | Wert |
|------|----------|
| Transport | stdio |
| Befehl | Vollständiger Pfad zu `ReciPro.exe`. Nach der Installation ist dies `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`, bei der portablen Version der Pfad zu `ReciPro.exe` im entpackten Ordner. |
| Argument | `--mcp` |

??? info "Beispiele für die einzelnen KI-Assistenten"

    **Claude Code** (Terminalversion erforderlich, Befehl in PowerShell ausführen)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex und die ChatGPT-Desktop-App** (Terminalversion von Codex erforderlich, Befehl in PowerShell ausführen)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop und Google Antigravity** (Konfigurationsdatei bearbeiten)

    Öffnen Sie für Claude Desktop über **Settings → Developer → Edit Config** die Datei `claude_desktop_config.json`, für Antigravity die Datei `%USERPROFILE%\.gemini\config\mcp_config.json`. Das Beispiel unten gilt für eine neue Datei. Gibt es bereits einen Abschnitt `mcpServers`, ergänzen Sie darin den Eintrag `recipro`. Ersetzen Sie `<you>` durch Ihren Benutzernamen. Schreiben Sie `\` in JSON doppelt.

    ```json
    {
      "mcpServers": {
        "recipro": {
          "command": "C:\\Users\\<you>\\AppData\\Local\\Crystallography Software\\ReciPro\\ReciPro.exe",
          "args": ["--mcp"]
        }
      }
    }
    ```

    Speichern Sie die Datei und starten Sie den KI-Assistenten neu.

---

## Werkzeugliste {#tools}

Die ReciPro-Werkzeuge, die der KI-Assistent verwendet, mit ihren Standardwerten und Bereichen. Ihre Namen brauchen Sie in der Regel nicht zu kennen.

??? info "Kristallsuche, Analyse und grafische Darstellung"

    | Werkzeug | Funktion |
    |------|----------|
    | `resolve_crystal` | Sucht einen Kristall anhand von Name, Summenformel oder AMCSD-Nummer (z. B. „amcsd:0000501“) und liefert die `crystal_id` für die übrigen Werkzeuge. Für einige Kristalle wie Quarz und Silicium sind auch japanische Namen möglich. Gibt es zu einer Formel mehrere Phasen (z. B. SiO₂), liefert das Werkzeug Kandidaten für jede Phase. |
    | `search_crystals` | Filtert AMCSD-Datensätze nach Mineralname, Elementen, Raumgruppe, Gitterparametern, Dichte, Temperatur und Druck, Literaturangabe, Netzebenenabständen und der aus den Atomkoordinaten ermittelten Struktur (Gruppen wie CO₃ oder SiO₄-Tetraeder, Silikatklasse) und liefert die Zahl der Treffer und eine Liste. Die Liste hat standardmäßig 50, höchstens 500 Datensätze (`limit` 0, um nur die Anzahl abzufragen). |
    | `import_input` | Liest eine CIF-Datei auf Ihrem PC ein und liefert eine `crystal_id`. `list_imported_crystals` listet die importierten Kristalle auf. |
    | `forget_imported_crystal` | Löscht die importierte Kopie und die von `crystal_structure` erzeugten Dateien mit Ausnahme bearbeiteter oder gerade verwendeter Dateien. |
    | `crystal_structure` | Liefert Elementarzelle, Raumgruppe und Atomlagen (Koordinaten, Besetzungsgrad, Wyckoff-Buchstabe, Lagesymmetrie und Auslenkungsparameter) und speichert `structure.cif` und `atoms.csv` unter `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. |
    | `crystal_geometry` | Netzebenenabstand, Bragg-Winkel, Auslöschungsregel, äquivalente Ebenen und Strukturfaktoren (Elektronen und Röntgenstrahlung) von Ebenen (hkl), Periode und äquivalente Richtungen von [uvw], Winkel zwischen Ebenen und Richtungen sowie Zonenachsen. |
    | `index_spot_pattern` | Liefert mögliche Zonenachsen und Indizes für die von Ihnen angegebenen Kristalle (bis zu acht) aus den Netzebenenabständen (Å) zweier Reflexe derselben Laue-Zone nullter Ordnung und dem am direkten Strahl gemessenen Winkel (Grad) zwischen ihnen. Mehrere Kristalle werden nach der Übereinstimmung mit der Messung geordnet. |
    | `holder_tilt` | Berechnet Kippung X und Kippung Y für die Ausrichtung einer gewünschten Zonenachse entlang des Strahls mit einem Doppelkipphalter. Geben Sie die aktuelle Orientierung über ein berechnetes Muster oder über die Richtungen zweier indizierter Reflexe (0° nach rechts auf dem Bildschirm, gegen den Uhrzeigersinn) und die aktuellen Kippwinkel an. Die Berechnung entspricht der [TEM-Halter-Simulation](../7-diffraction-simulator/index.md). Die Kandidaten umfassen auch Laue-äquivalente Achsen und die Gegenrichtung (setzen Sie `include_equivalent` auf `false`, um nur die angegebene Richtung zu berücksichtigen). `tilt_x_direction_deg` ist die Richtung, in die sich der Strahl bei zunehmender Kippung X über den Kristall bewegt, im Winkel von 90° zur Drehachse. Prüfen Sie vor der Anwendung den Kippbereich und die Kipprichtungen Ihres Halters sowie eine mögliche Drehung oder Spiegelung des Musters. |
    | `powder_pattern` | Positionen, Netzebenenabstände, relative Intensitäten und Multiplizitäten der Pulverreflexe (Röntgenstrahlung, Neutronen, Elektronen). Die Intensitäten sind kinematisch. Bei Röntgenstrahlung enthalten sie den Lorentz-Polarisationsfaktor und standardmäßig die anomale Dispersion (lässt sie sich nicht berechnen, entfällt sie, und ein Hinweis gibt dies an). |
    | `stereonet` | Zeichnet Flächenpole und Richtungen in ein Stereonetz (winkeltreues Wulff-Netz oder flächentreues Schmidt-Netz). Sie können das Zentrum und die Richtung nach oben vorgeben sowie äquivalente Ebenen und Zonenkreise hinzufügen. |
    | `kikuchi_map` | Zeigt die Kikuchi-Bänder um eine Zonenachse und die Lage benachbarter Zonenachsen. Die Schwärzung der Linien richtet sich nach den Strukturfaktoren, nicht nach dem Kontrast tatsächlicher Bänder. Nach dem Abgleich mit einem gemessenen Muster lässt sich die Orientierung an `holder_tilt` übergeben. |
    | `electron_trajectory` | Simuliert Elektronenbahnen in einer REM-Probe (Monte-Carlo-Verfahren, 5–30 kV). Liefert das 50., 90. und 95. Perzentil der maximalen Eindringtiefe, der Tiefe und lateralen Ausdehnung des Energieverlusts sowie der von rückgestreuten Elektronen erreichten Tiefe. Hinzu kommen der Rückstreukoeffizient und eine Abbildung der Bahnen. Vorausgesetzt wird eine ebene, homogene, dicke Probe ohne Channeling. Die Bahnverfolgung endet bei 2 keV, und die Restenergie geht nicht in die Verteilungen des Energieverlusts ein. Die maximale Tiefe rückgestreuter Elektronen unterscheidet sich von der EBSD-Informationstiefe. Die Werte schwanken von Lauf zu Lauf leicht. |

??? info "Berechnungen im Hintergrund"

    Geben Sie Dicke und Defokus (nm; negativer Defokus bedeutet Unterfokus) als Einzelwert oder mit Anfangswert, Endwert und positiver Schrittweite an. Beide Grenzwerte sind eingeschlossen, und ihre Differenz muss ein ganzzahliges Vielfaches der Schrittweite sein. STEM- und HRTEM-Bilder sind quadratisch mit 8–512 Pixeln je Seite und höchstens 4 194 304 Pixeln in der gesamten Serie.

    | Werkzeug | Berechnung | Wichtige Standardwerte und Grenzen |
    |------|----------|----------|
    | `simulate_saed` | SAED-Muster und Intensitäten in Abhängigkeit von der Dicke (Bloch-Wellen-Methode). Mit `kinematical` entsteht ein kinematisches Muster aus den Strukturfaktoren der Laue-Zone nullter Ordnung. | 200 kV. Dynamisch 240 Strahlen (`beams` 8–1000), Dicke 50 nm, bis zu 1001 Dicken. Das kinematische Modell ignoriert Strahlzahl und Dicke. Die maximale Länge reziproker Gittervektoren beträgt standardmäßig 10 nm⁻¹ (`g_max_nm_inv` 1–50). Mit `reflections` wählen Sie bis zu 64 Reflexe für Tabelle und Kurven aus |
    | `simulate_cbed` | CBED-Muster und Intensität jeder Scheibe (Bloch-Wellen-Methode) | 200 kV, Konvergenzhalbwinkel 6 mrad, Scheibenauflösung 0,1 mrad/px, 64 Strahlen (8–1000), Dicke 50 nm. Bis zu 41 Dicken, 2–600 Pixel je Scheibendurchmesser und höchstens 2 GiB geschätzter Speicherbedarf für das Amplitudenarray. Den tatsächlichen Abstand zwischen den Einfallsrichtungen gibt `direction_spacing_mrad` an. |
    | `simulate_stem` | STEM-Bilder (elastische und thermisch diffuse Streuung) für jeweils einen Detektor | 200 kV, HAADF, Konvergenzhalbwinkel 25 mrad, automatische Winkelauflösung, keine Aberrationen, Dicke 20 nm, Bildfeld 2 nm, Pixelgröße 0,01 nm. Geben Sie entweder `detector` mit BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) oder HAADF (80–250 mrad) an oder `detector_mrad` mit eigenen Winkeln (0 ≤ Innenwinkel < Außenwinkel ≤ 1000 mrad). `method` legt die [Berechnungsmethode](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) fest (Standard `auto`). `per_direction` akzeptiert auch `beams` (Standard 80, Bereich 8–1000). Bis zu 21 Dicken und 21 Defokuswerte, insgesamt höchstens 64 Bilder. Für EDX-Karten das STEM-Fenster oder ein Makro verwenden. |
    | `simulate_hrtem` | HRTEM-Bilder, zusätzlich Punktauflösung und Informationsgrenze | 200 kV, Cs 1 mm, Cc 1,4 mm, Energiebreite 0,8 eV, Objektivblende 12 mrad, Scherzer-Defokus, 80 Strahlen (8–1000), Dicke 20 nm, Bildfeld 2 nm, Pixelgröße 0,01 nm. Standard ist das lineare Abbildungsmodell (`coherence_model` kann `linear` oder `tcc` sein). Bis zu 21 Dicken und 21 Defokuswerte, insgesamt höchstens 64 Bilder. |
    | `simulate_ebsd` | EBSD-Muster mit demselben Verfahren wie im [EBSD-Simulator](../12-ebsd-simulation.md). Geben Sie für jede Orientierung die zur Probenoberfläche parallele Ebene und die Richtung des Gefälles an. | 20 kV, Probenkippung −70° (Vorzeichen wie im EBSD-Simulator, entspricht +70° in `electron_trajectory`), 32 Strahlen je Richtung im Master-Pattern (16–128), Master-Pattern mit 256 × 256 Punkten (128, 256, 384 oder 512; im EBSD-Simulator 384), Detektor mit 400 × 400 Pixeln, 2 Millionen einfallende Elektronen. Bis zu 12 Orientierungen je Aufruf. |
    | `fit_ebsd_orientation` | [Kristallorientierung aus einem gemessenen EBSD-Muster](#ebsd-image). | 20 kV, Probenkippung −70°, Detektorneigung 90° (senkrechter Schirm), Anpassung der Detektorposition (`refine_detector`), 32 Strahlen je Richtung im Master-Pattern (16–128), Master-Pattern mit 384 × 384 Punkten (128, 256, 384 oder 512), 2 Millionen einfallende Elektronen. `mask_circle` beschränkt die Anpassung auf einen Kreis im Bild. |
    | `run_saved_macro` | Führt ein [freigegebenes Makro](#own-macros) aus (Liste über `list_saved_macros`) | Zeitlimit 10 Minuten (`timeout_minutes` 0,1–60) |

    Die Berechnungen laufen in jeder von drei Gruppen nacheinander – (1) SAED und HRTEM, (2) CBED, STEM und EBSD sowie (3) Makros. Die Gruppen laufen parallel. Insgesamt können bis zu 32 Berechnungen warten oder laufen.

??? info "Berechnungen verwalten"

    | Werkzeug | Funktion |
    |------|----------|
    | `job_status` | Fortschritt einer Berechnung. Standardmäßig wartet das Werkzeug bis zu 10 Sekunden auf den Abschluss (`wait_s` 0–50 Sekunden). |
    | `job_result` | Zusammenfassung, Abbildungen und Tabelle einer abgeschlossenen Berechnung. Tabellen haben standardmäßig 200, höchstens 1000 Zeilen pro Aufruf (`offset` für die weiteren). Mit `artifact_id` fordern Sie eine bestimmte Abbildung an. |
    | `job_list` | Auf diesem PC gespeicherte Berechnungen, die neuesten zuerst (standardmäßig 20, höchstens 100). Setzen Sie `state` auf `active`, um nur nicht abgeschlossene anzuzeigen. |
    | `job_cancel` | Bricht eine Berechnung ab. `cancelling` bedeutet, dass die Anforderung angenommen wurde, `cancelled`, dass der Auftrag beendet ist. |
    | `show_result` | Öffnet den jeweiligen ReciPro-Simulator mit dem Kristall und den Bedingungen einer abgeschlossenen Berechnung (SAED, CBED, STEM, HRTEM). Die Berechnung wird wiederholt, sodass die Ergebnisse von den gespeicherten abweichen können. Für dynamische SAED gilt die letzte Dicke der Serie. HRTEM startet automatisch, wenn sich die Einstellungen genau übertragen lassen. Klicken Sie bei STEM auf **Simulieren**. Bei CBED werden nur Kristall, Orientierung und Beschleunigungsspannung übernommen: Schalten Sie auf konvergente Beleuchtung um und geben Sie die Einstellungen erneut ein. Diese ReciPro-Instanz speichert beim Schließen weder Einstellungen noch Kristallliste (bearbeitete Makros werden gespeichert). |
    | `check_for_updates` | Prüft, ob eine neuere Version von ReciPro erschienen ist. Sie wird weder heruntergeladen noch installiert. |

Für SAED, CBED, STEM und HRTEM ist [001] die Voreinstellung für `zone`. Die Zonenachse zeigt zum Betrachter (+Z), die Elektronen bewegen sich in Richtung −Z. Bei Kristallen in hexagonaler Aufstellung (a = b, α = β = 90°, γ = 120°) können Sie auch vier Indizes [UVTW] verwenden, wobei U + V + T = 0 gilt, etwa [0001]. Verwenden Sie für `up_hkl` und bei SAED für `reflections` drei Indizes.

---

## Siehe auch

- [20. Makro](index.md)
- [20.3. Externe Steuerung (Befehlszeile und Named Pipe)](3-external-control.md)
- [7.1. SAED-Simulation](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED-Simulation](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. HRTEM-Simulation](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. STEM-Simulation](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. EBSD-Simulation](../12-ebsd-simulation.md)
- [Anhang A3.1. Dynamische Berechnung](../appendix/a3-bloch-wave/calculation.md)
