---
title: ReciPro mit KI-Assistenten nutzen (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# ReciPro mit KI-Assistenten nutzen (MCP) — Vorschau

Wenn Sie ReciPro bei einem **KI-Assistenten** wie Claude oder ChatGPT registrieren, können Sie im Chat nach Kristallen suchen und Beugungsmuster oder elektronenmikroskopische Bilder berechnen lassen. Sie brauchen dafür weder Befehle noch Makros zu lernen. Probieren Sie es zum Beispiel mit dieser Anfrage.

> Berechne mit ReciPro das dynamische SAED-Muster von Quarz entlang [0001] bei 200 kV für Probendicken von 10 bis 200 nm in Schritten von 10 nm. Zeige mir das Muster bei 200 nm und den Verlauf der Intensitäten in Abhängigkeit von der Dicke.

![SAED-Muster von Quarz entlang [0001] bei 200 nm Probendicke](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Reflexintensitäten von Quarz in Abhängigkeit von der Probendicke](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

[Registrieren](#register) Sie ReciPro zunächst bei Ihrem KI-Assistenten. Danach startet der Assistent ReciPro bei Bedarf im Hintergrund. Sie können ReciPro also schließen. Da der Assistent den Kristall und die Orientierung aus einem bereits geöffneten ReciPro-Fenster nicht übernimmt, geben Sie den Kristall und die Bedingungen im Chat an.

!!! warning "Wenn Sie mit unveröffentlichten Daten arbeiten"
    Die Berechnungen laufen auf Ihrem PC. Ihre Chatnachrichten und die Antworten, die ReciPro dem KI-Assistenten liefert, werden jedoch in der Regel an einen Cloud-Dienst übermittelt. Standardmäßig gibt ReciPro bei eigenen CIF-Dateien weder Atomkoordinaten noch Abbildungen oder Intensitäten an den Assistenten weiter. Dieser kann die Daten dennoch erhalten, wenn er Ihre Dateien selbst liest oder ein von Ihnen freigegebenes Makro die Daten ausgibt. Siehe [Eigene Kristalle verwenden](#own-crystals).

!!! note "Was ist MCP?"
    Das Model Context Protocol (MCP) ist ein offener Standard, über den KI-Assistenten Funktionen anderer Programme nutzen können. Die MCP-Unterstützung in ReciPro ist eine Vorschau. Funktionsumfang und Bedienung können sich noch ändern.

---

## Unterstützte KI-Assistenten

Sie können die folgenden Anwendungen nutzen, wenn sie auf demselben Windows-PC wie ReciPro installiert sind.

| Bezeichnung in ReciPro | Anwendungen |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop und Claude Code (Terminal und VS-Code-Erweiterung). Erkennt ReciPro beide Anwendungen, registriert es sich bei beiden zugleich. |
| **ChatGPT/Codex** | Die Desktop-App von ChatGPT und Codex (Terminal und IDE-Erweiterung). Wählen Sie in der ChatGPT-Desktop-App **Codex** und unter **Work in** die Option **This computer**. In einem gewöhnlichen Chat lässt sich ReciPro unter Umständen nicht aufrufen. |
| **Google Antigravity** | App, IDE und Terminalversion von Antigravity. |

Im Webbrowser oder auf dem Smartphone können KI-Assistenten ReciPro auf diesem Weg nicht nutzen. Bei anderen KI-Assistenten, die einen MCP-Server auf Ihrem PC starten können, lässt sich ReciPro [manuell registrieren](#manual).

---

## Registrierung in ReciPro {#register}

1. Öffnen Sie in ReciPro **Optionen → KI-Anbindung (MCP)…**.
2. Klicken Sie in der Zeile des gewünschten KI-Assistenten auf **Registrieren**. ReciPro zeigt die betroffene Konfigurationsdatei und die vorgesehenen Änderungen an.
3. Beenden Sie den KI-Assistenten und klicken Sie auf **Anwenden**. ReciPro legt von jeder vorhandenen Konfigurationsdatei eine Sicherungskopie im selben Ordner an. Wiederholen Sie **Registrieren** und **Anwenden** für jede weitere gewünschte Zeile.
4. Starten Sie den KI-Assistenten neu.

![Fenster „KI-Anbindung (MCP)“](../../assets/mcp/setup-de.png){ width="530" }

### Registrierung prüfen

Stellen Sie dem KI-Assistenten die folgende Frage. Falls er um Erlaubnis bittet, ein Werkzeug zu verwenden, prüfen Sie, ob es zu ReciPro gehört, und erlauben Sie dann den Aufruf.

> Ermittle mit ReciPro den Netzebenenabstand von (101) in Quarz. Wie lautet die AMCSD-Nummer des verwendeten Kristalls?

Für den Standardkristall Quarz beträgt der Netzebenenabstand etwa 3,34 Å. Die AMCSD-Nummer lautet 0006362. Wenn der Chat Werkzeugaufrufe anzeigt, prüfen Sie, ob die ReciPro-Werkzeuge `resolve_crystal` und `crystal_geometry` erfolgreich ausgeführt wurden. Der Assistent kennt möglicherweise beide Werte auch ohne ReciPro.

??? info "Registrierung aktualisieren oder entfernen und Statusanzeigen verstehen"

    - **Nach einem Update von ReciPro** ist keine erneute Registrierung nötig, solange `ReciPro.exe` am selben Ort liegt. Haben Sie den Ordner der portablen Version (ZIP) verschoben oder eine neue Version in einen anderen Ordner entpackt, öffnen Sie dieses Fenster in der gewünschten Version von ReciPro und klicken Sie auf **Aktualisieren**. Beenden Sie den KI-Assistenten, klicken Sie auf **Anwenden** und starten Sie den Assistenten neu.
    - **Zum Aufheben der Registrierung** klicken Sie auf **Entfernen**, beenden den KI-Assistenten und klicken auf **Anwenden**. Ergebnisse, importierte Kristalle und Makrofreigaben bleiben erhalten.
    - **Keine Einstellungen** – Starten Sie den KI-Assistenten einmal und öffnen Sie dieses Fenster erneut.
    - **Teilweise registriert** – ReciPro ist nur bei einer der beiden Anwendungen Claude Desktop und Claude Code registriert. Im Feld **Änderungen** sehen Sie den Status für beide Anwendungen.
    - **Name bereits vergeben** – In der Konfiguration des KI-Assistenten gibt es bereits einen anderen Eintrag namens `recipro`. Prüfen Sie diesen Eintrag. ReciPro lässt ihn unverändert.
    - **Mehrere Einstellungsdateien** – ReciPro hat mehrere Konfigurationsdateien für Claude Desktop gefunden. Öffnen Sie die Datei, die Claude Desktop tatsächlich verwendet, und [registrieren Sie ReciPro manuell](#manual).
    - **Keine sichere Änderung möglich** – Prüfen Sie Speicherort, Format und Zugriffsrechte der Konfigurationsdatei. ReciPro lässt die Einstellungen in diesem Fall unverändert.

---

## Beispiele für Anfragen

| Aufgabe | Beispiel |
|------|----------|
| Kristall suchen | Suche eine Forsteritstruktur, die bei Raumtemperatur und Normaldruck bestimmt wurde. Sind Auslenkungsparameter angegeben? |
| | Wie viele AMCSD-Datensätze enthalten CO₃-Gruppen? |
| Netzebenenabstände, Winkel und Strukturfaktoren bestimmen | Wie groß sind die Netzebenenabstände von (111) und (220) in Silicium und der Winkel zwischen den Ebenennormalen? |
| | Vergleiche die Elektronenstrukturfaktoren der Reflexe 111, 220 und 222 von Silicium. |
| Gemessenes Beugungsmuster indizieren | In einem Elektronenbeugungsmuster von Silicium haben zwei Reflexe Netzebenenabstände von 3,14 Å und 1,92 Å. Vom direkten Strahl aus gesehen schließen sie einen Winkel von 90° ein. Welche Zonenachsen und Indizes kommen infrage? |
| Probenhalter kippen | Simuliere zuerst ein SAED-Muster von Silizium [001]. Nimm diese Orientierung bei beiden Kippwinkeln 0° als Ausgangspunkt. Wie stelle ich den Doppelkipp-Probenhalter ein, um [103] an der Strahlachse auszurichten? |
| Pulverreflexe auflisten | Liste für Quarz die Reflexe der Röntgenpulverbeugung (Cu Kα1) im Bereich 2θ von 20 bis 60° auf. |
| Stereonetz zeichnen | Zeichne für Silicium ein Stereonetz mit [001] im Zentrum und den Flächenpolen von {111} und {110}. |
| Kikuchi-Karte zeichnen | Zeichne für Silicium bei 200 kV eine Kikuchi-Karte um [110] und markiere die benachbarten Zonenachsen. |
| Elektronenbeugungsmuster berechnen (SAED, CBED) | Berechne das CBED-Muster von Silicium entlang [110] bei 200 kV, einem Konvergenzhalbwinkel von 3 mrad und einer Probendicke von 100 nm. |
| STEM-Bilder berechnen | Berechne HAADF- und BF-Bilder von Silicium entlang [110] bei 200 kV und einem Konvergenzhalbwinkel von 25 mrad für Dicken von 10 bis 40 nm in Schritten von 10 nm. |
| HRTEM-Bilder berechnen | Zeige HRTEM-Bilder einer 20 nm dicken Siliciumprobe entlang [110] bei 200 kV. Variiere den Defokus von −80 bis −40 nm in Schritten von 10 nm. |
| EBSD-Muster berechnen | Berechne das EBSD-Muster von Silicium bei 20 kV. Die Probe ist um 70° zum Detektor gekippt. Die Oberfläche ist (001), und [100] zeigt in Richtung des Gefälles. |
| Eindringtiefe von Elektronen im REM bestimmen | Wie tief dringen Elektronen bei 15 kV und senkrechtem Einfall in Quarz ein? |
| In ReciPro weiterarbeiten | Öffne den STEM-Simulator von ReciPro mit den Einstellungen, die du für dieses STEM-Bild verwendet hast. |

Sie können auch [eigene CIF-Dateien](#own-crystals) und [eigene Makros](#own-macros) verwenden.

### Einstellungen für die Berechnung

- Geben Sie wichtige Bedingungen wie Beschleunigungsspannung, Probendicke und Konvergenzhalbwinkel am besten gleich an. Für fehlende Angaben verwendet ReciPro seine Standardwerte oder der KI-Assistent wählt die Werte aus.
- ReciPro liefert eine Zusammenfassung der Einstellungen und **Hinweise** zu Standardwerten und Einschränkungen. Bei der Kristallsuche können Sie auch den verwendeten Datensatz prüfen. Fehlen diese Angaben im Chat, fragen Sie danach, etwa mit „Zeige mir die Einstellungen, den Kristalldatensatz und die Hinweise zu dieser Berechnung.“
- Zur Verfügung stehen die Standardkristalle Quarz und Silicium, rund 22 000 Datensätze der mitgelieferten Kristallstrukturdatenbank **AMCSD** und Ihre eigenen CIF-Dateien. Wenn Sie eine bestimmte Struktur benötigen, geben Sie die AMCSD-Nummer, die Raumgruppe, die Temperatur oder den Druck an.

??? info "Auswahl des Datensatzes und Auslenkungsparameter"

    - Bei mehreren Datensätzen für dieselbe Phase berücksichtigt ReciPro, ob die Struktur gemessen oder modelliert wurde, wie gut Temperatur und Druck mit den gewünschten Werten übereinstimmen und ob Auslenkungsparameter vorliegen. Ohne weitere Angaben geht ReciPro von Umgebungsbedingungen aus. Für die Rangfolge setzt es bei fehlenden Angaben 298 K und 0 GPa an. Standardmäßig liefert es bis zu fünf Kandidaten. Ein namentlich angeforderter Standardkristall hat Vorrang.
    - „Quarz“ bezeichnet rechtsgängigen Quarz (AMCSD 0006362). Für die andere Form fragen Sie nach „linksgängigem Quarz“. Der Standardkristall „Silicium“ kombiniert die Struktur aus AMCSD 0012843 mit dem isotropen Auslenkungsparameter B = 0,4691 Å² bei 293 K nach Flensburg und Stewart (1999). Wenn Sie direkt nach AMCSD 0012843 fragen, wird dieser B-Wert nicht ergänzt.
    - Die Auslenkungsparameter gehen in die Dämpfung der Reflexintensitäten durch thermische Schwingungen und in die thermisch diffuse Streuung ein. Bei fehlenden Werten setzt ReciPro für die betreffenden Atomlagen B = 0 an (bei EBSD 0,5 Å²) und weist darauf hin. Hat keine besetzte Lage einen positiven Auslenkungsparameter, lassen sich für Detektoren mit einem inneren Halbwinkel ab dem Konvergenzhalbwinkel (z. B. HAADF) keine STEM-Bilder berechnen. Bei kleineren Innenwinkeln berechnet ReciPro das Bild für ein statisches Gitter ohne thermisch diffuse Streuung.

### Längere Berechnungen

STEM-, CBED- und EBSD-Berechnungen können je nach Bedingungen mehrere Minuten oder länger dauern. Die zunächst zurückgegebene `job_id` kennzeichnet den Auftrag. Bleibt das Ergebnis aus, schreiben Sie „Warte, bis die Berechnung abgeschlossen ist, und zeige mir die Ergebnisse und Hinweise.“ Mit der ID können Sie die Ergebnisse später abrufen. Die Berechnung läuft auch nach dem Schließen des Chats weiter. Sie können später etwa „Liste die heutigen Berechnungen von ReciPro auf“ oder „Brich diese Berechnung ab“ schreiben. Ein Neustart des PCs unterbricht laufende Berechnungen.

### Quantitative Auswertung {#quantitative}

- Grauwerte und Reflexgrößen sind für eine gute Erkennbarkeit angepasst. Vergleichen Sie Intensitäten anhand der Zahlenwerte in den CSV-Dateien und NumPy-Arrays im [Ergebnisordner](#files).
- Ändern Sie jeweils nur eine Einstellung und prüfen Sie, ob sich die für Sie wichtigen Intensitäten hinreichend wenig ändern. Behalten Sie bei STEM die Methode bei und verkleinern Sie zunächst die Winkelschrittweite. Variieren Sie dann bei „Gemeinsame Matrix“ die Grenze der elastischen Streuung und die Zahl der HOLZ-Schichten, bei „Je Richtung“ die Zahl der gebeugten Wellen (siehe [Genauigkeit und Grenzen der STEM-Berechnung](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Prüfen Sie, ob Kristallstruktur und Auslenkungsparameter zu Ihrer Probe passen.

??? info "Definition der Intensitäten"

    | Berechnung | Intensität |
    |------|------|
    | SAED (dynamisch) | Intensität \|ψ~g~\|² jeder gebeugten Welle an der Austrittsfläche bei einer einfallenden Welle der Amplitude 1. Die Intensitäten werden nicht für jede Dicke einzeln normiert. |
    | SAED (kinematisch) | Betragsquadrat des Elektronenstrukturfaktors \|F~g~\|² und Intensität relativ zum stärksten Reflex im gesamten Rechenbereich, auch wenn Sie nur einzelne Reflexe anfordern. Der Anregungsfehler steht in der Tabelle. Weder Anregungsfehler noch Probendicke gehen in die Gewichtung der Intensitäten ein. |
    | CBED | Beugungsintensität für jede Einfallsrichtung bei einer einfallenden Welle der Amplitude 1. Wo sich Scheiben überlappen, zeigt die Abbildung die Summe der Intensitäten. Interferenz wird nicht berechnet. |
    | STEM | Geschätzter Anteil der einfallenden Elektronen, die den Detektor erreichen, einschließlich elastischer und thermisch diffuser Streuung. Liegt bei „Gemeinsame Matrix“ die Grenze der elastischen Streuung unter dem Innenwinkel des Detektors, enthält das Bild nur die modellierte thermisch diffuse Streuung. Zum tatsächlichen Detektorsignal kann auch elastische Streuung beitragen. |
    | HRTEM | Intensität bezogen auf die einfallende Intensität ohne Probe und ohne Objektivblende. |
    | EBSD | Willkürliche Einheiten. |

---

## Eigene Kristalle verwenden (CIF) {#own-crystals}

Geben Sie den vollständigen Pfad einer CIF-Datei auf Ihrem PC an. Klicken Sie dazu im Explorer mit der rechten Maustaste auf die Datei und wählen Sie **Als Pfad kopieren**. Hängen Sie eine CIF-Datei mit unveröffentlichten Daten möglichst nicht an die Chatnachricht an. Bitten Sie den Assistenten, das ReciPro-Werkzeug `import_input` zu verwenden und die Datei nicht selbst zu lesen.

> Lies mit ReciPro die Datei C:\Users\me\Desktop\sample.cif ein und berechne das SAED-Muster entlang [110] bei 200 kV und einer Probendicke von 50 nm.

In der Standardeinstellung erhält der KI-Assistent unter anderem Summenformel, Raumgruppe und Gitterparameter, **aber keine Atomkoordinaten, Abbildungen oder Intensitäten**. Um die gespeicherten Abbildungen anzusehen, fragen Sie „Wo ist der Ergebnisordner?“ und öffnen Sie ihn selbst. Bei SAED, CBED, STEM und HRTEM können Sie auch „Öffne das Ergebnis in ReciPro“ schreiben. Der Simulator übernimmt dann je nach Verfahren alle oder einen Teil der Einstellungen, und Sie können die Berechnung wiederholen.

ReciPro speichert eine Kopie der Struktur auf Ihrem PC, die Sie auch im nächsten Chat verwenden können. Sie können den Assistenten bitten, die importierten Kristalle aufzulisten oder die Kopie eines Kristalls zu löschen. Beim Löschen bleiben die ursprüngliche CIF-Datei und die Ergebnisordner erhalten. Diese Ordner können den ursprünglichen Dateipfad und eine zum Öffnen der Berechnung in ReciPro erzeugte Datei `show_*.cif` enthalten. Die Kristall-ID wird ungültig. Um `show_result` für eine frühere Berechnung mit diesem Kristall zu verwenden, importieren Sie denselben Datenblock aus derselben CIF-Datei erneut.

??? info "Anforderungen an CIF-Dateien"

    - Dateien auf Netzlaufwerken und Dateien über 8 MiB lassen sich nicht einlesen.
    - Enthalten mehrere Datenblöcke sowohl Gitterparameter als auch Atomlagen, geben Sie die Nummer des Datenblocks an (`block_index`, 1–1000). Zählen Sie ab dem ersten Datenblock der Datei und zählen Sie auch Blöcke ohne Struktur mit.
    - Die Datei muss ein erkennbares Raumgruppensymbol oder eine vollständige Liste der Symmetrieoperationen enthalten. Die Raumgruppennummer allein genügt nicht.
    - ReciPro meldet, wenn es die Gitterparameter an die Raumgruppe anpassen oder anisotrope Auslenkungsparameter gemäß der Lagesymmetrie mitteln muss.
    - Für alle Atome verwendet ReciPro die Streufaktoren neutraler Atome. Ladungsangaben wie bei Fe³⁺ bleiben unberücksichtigt.

### Festlegen, welche Daten der KI-Assistent erhält

Wenn Sie Abbildungen im Chat sehen oder die weitergegebenen Daten stärker einschränken möchten, legen Sie eine Konfigurationsdatei an. Im Normalfall ist das nicht nötig.

| Einstellung | Angaben zu eigenen Kristallen, die der KI-Assistent erhält |
|------|--------------|
| `by_origin` (Standard) | Summenformel, Raumgruppe, Gitterparameter, Anzahl der Atomlagen, Art der Auslenkungsparameter, Anzahl der Lagen mit fehlenden Werten, ausgewählte Recheneinstellungen und geometrische Größen wie Netzebenenabstände, Winkel und Positionen von Pulverreflexen. Bei Elektronenbahnen kommen Materialeigenschaften wie Dichte und mittlere Ordnungszahl sowie die Simulationsstatistik hinzu. Atomkoordinaten, Strukturfaktoren, Abbildungen und Intensitäten werden nicht übermittelt. |
| `strict` | Kristall-ID, Importzeitpunkte, Anzahl der Atomlagen, Angabe, ob Auslenkungsparameter vorliegen, Auftrags-ID, Art der Berechnung, Zeitpunkt der Auftragserteilung, Status, verstrichene Zeit, Fehlercodes und Hinweise. Bei Hinweisen, die Rückschlüsse auf die Struktur erlauben, wird nur gemeldet, dass ein Hinweis vorliegt. Werkzeuge etwa für Netzebenenabstände, Indizierung, Pulverbeugung, Stereonetze und Elektronenbahnen stehen für eigene Kristalle nicht zur Verfügung. |
| `all` | Jedes Werkzeug kann seine vollständige Antwort liefern, gegebenenfalls mit Atomkoordinaten, Strukturfaktoren, Abbildungen, Intensitäten und dem ursprünglichen Pfad der CIF-Datei. Für NumPy-Arrays und `manifest.json` liefert `job_result` nur die Dateipfade. |

!!! warning "`all` gilt auch für frühere Ergebnisse"
    Die Einstellung gilt für alle KI-Assistenten und Chats, die unter demselben Windows-Benutzerkonto dieselben MCP-Einstellungen von ReciPro verwenden. Sie umfasst auch früher importierte Kristalle und ältere Ergebnisse. Ergebnisse für Standardkristalle und die mitgelieferten AMCSD-Datensätze bleiben selbst unter `strict` verfügbar. Bereits übermittelte Daten lassen sich durch Zurücksetzen der Einstellung nicht zurückholen.

??? info "Konfigurationsdatei anlegen"

    Legen Sie die folgende Datei mit einem Texteditor wie dem Windows-Editor an. Ist sie bereits vorhanden, ändern Sie nur den Wert von `return_policy` und lassen Sie die übrigen Zeilen unverändert. Das Beispiel beschränkt die Weitergabe auf ein Minimum. Für Abbildungen im Chat ersetzen Sie `"strict"` durch `"all"`. Mit `"by_origin"` stellen Sie den Standard wieder her. Achten Sie darauf, dass der Dateiname nicht auf `.txt` endet. Die Einstellung gilt ab dem nächsten Aufruf eines ReciPro-Werkzeugs.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    Fehlt die Datei oder enthält sie nur `{}`, verwendet ReciPro `by_origin`. Ist die Datei unlesbar, der Schlüssel `return_policy` falsch geschrieben oder sein Wert ungültig, verwendet ReciPro vorsichtshalber `strict`.

Diese Einstellung regelt nur die Datenweitergabe durch ReciPro. Ein KI-Assistent mit Zugriff auf Dateien auf Ihrem PC kann die CIF-Datei und die Ergebnisse auch direkt lesen. Ein im Chat angegebener Dateipfad erreicht den Assistenten im Wortlaut. Prüfen Sie, ob er vertrauliche Angaben wie einen Benutzer- oder Probennamen enthält.

---

## Ergebnisdateien {#files}

ReciPro speichert die Ergebnisse von SAED, CBED, STEM, HRTEM, EBSD und Makros auf Ihrem PC. Jede Berechnung erhält einen nach ihrer `job_id` benannten Unterordner. Kopieren Sie den folgenden Pfad in die Adressleiste des Explorers oder fragen Sie „Wo ist der Ergebnisordner?“

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

Stereonetze, Kikuchi-Karten und Diagramme der Elektronenbahnen speichert ReciPro nicht als Dateien. Bei eigenen CIF-Dateien erscheinen diese Abbildungen unter `by_origin` auch nicht im Chat. Verwenden Sie den jeweiligen Simulator in ReciPro, um sie auf Ihrem PC anzusehen.

??? info "Dateien im Ergebnisordner"

    | Datei | Inhalt |
    |----------|------|
    | `pattern.png` | SAED und CBED – Beugungsmuster, bei einer Dickenserie das Muster für die letzte Dicke |
    | `thickness_curves.png` | Dynamische SAED – Intensität in Abhängigkeit von der Dicke, sofern es mehrere Dicken und neben dem durchgehenden Strahl mindestens einen gebeugten Strahl gibt. Bis zu fünf Kurvengruppen, geordnet nach der höchsten Intensität innerhalb der Serie. Reflexe mit nahezu gleichem Verlauf teilen sich eine Kurve. Die Legende gibt ihre Anzahl an (z. B. ×6). |
    | `reflections.csv` | SAED – Indizes, Netzebenenabstand (nm), Position im reziproken Raum (nm⁻¹) und Intensität der Reflexe (bei dynamischer Berechnung für jede Dicke) |
    | `bright_field.png` | CBED – Scheibe des durchgehenden Strahls (000, Hellfeld) für jede Dicke |
    | `disks.csv`, `disks.npy` | CBED – Tabelle mit mittlerer und maximaler Intensität jeder Scheibe sowie Intensitäten aller Scheibenpixel (NumPy-Array [Dicke, Scheibe, Zeile, Spalte]). Wählen Sie die Scheibe über den bei null beginnenden `disk_index` der CSV-Datei aus. Pixel außerhalb der Scheibe haben den Wert `NaN`. Überlappende Scheiben werden getrennt gespeichert. |
    | `haadf.png` (`bf.png`, `abf.png`, `laadf.png`, bei eigenen Detektorwinkeln oder wenn sich durch den Konvergenzhalbwinkel die Zuordnung der Voreinstellung zum Hell- oder Dunkelfeld ändert, `stem.png`) | STEM – Bilder für jede Dicke und jeden Defokus mit gemeinsamer Grauskala innerhalb dieser Abbildung |
    | `components.png` | STEM – Gesamtbild, elastischer Anteil und thermisch diffuser Anteil (TDS) bei der letzten Dicke und dem Defokus, der 0 am nächsten liegt. Jedes Bild hat eine eigene Grauskala. |
    | `haadf.npy` (nach dem Detektor benannt), `series.csv` | STEM – Bilddaten als NumPy-Array [Dicke, Defokus, Komponente, Zeile, Spalte] mit den Komponenten Gesamtintensität, elastische Streuung und TDS sowie Bildstatistik mit Mittelwert, Minimum und Maximum. `rms_contrast` ist die Standardabweichung der Gesamtintensität geteilt durch ihren Mittelwert. `tds_fraction` ist die mittlere TDS-Intensität geteilt durch die mittlere Gesamtintensität. Ist die mittlere Gesamtintensität null, bleiben beide Felder leer. |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM – Bilder mit eigener Grauskala je Teilbild. Variieren Dicke und Defokus, entsprechen die Zeilen den Dicken und die Spalten den Defokuswerten. Andernfalls lesen Sie von links nach rechts und von oben nach unten. Das NumPy-Array hat die Dimensionen [Dicke, Defokus, Zeile, Spalte]. Die CSV-Datei enthält Mittelwert, Minimum, Maximum und Kontrast. Der Kontrast ist (max − min)/(max + min), bei einem Nenner kleiner oder gleich null ist er null. |
    | `pattern.png`, `pattern_flattened.png` (bei mehreren Orientierungen `pattern_1.png`, `pattern_1_flattened.png` usw. sowie `overview.png` und `overview_flattened.png`. Bei mehreren Orientierungen erhält der Assistent standardmäßig nur die Übersichten. Fordern Sie einzelne Muster über die Nummer der Orientierung an.) | EBSD – berechnetes Muster vor und nach der Untergrundkorrektur |
    | `patterns.npy`, `zone_axes.csv` | EBSD – Intensitäten vor der Untergrundkorrektur (NumPy-Array [Orientierung, Zeile, Spalte]) und Positionen der Zonenachsen in jedem Muster |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Makro – ausgeführtes Makro, Argumente, Ausgabe von `print()`, Fehlermeldungen und vom Makro gespeicherte Dateien |
    | `show_*.cif`, `show_*.mcr` | Kristall und Makro zum Öffnen des Ergebnisses in ReciPro |
    | `manifest.json` | Protokoll der Berechnung mit ReciPro-Version, angeforderten und tatsächlich verwendeten Bedingungen, Definitionen von Größen wie der Intensität und Hashwerten der Dateien |
    | `error.json` | Fehlerbeschreibung bei fehlgeschlagener Berechnung |

---

## Fehlerbehebung

| Problem | Abhilfe |
|------|----------|
| Der KI-Assistent verwendet ReciPro nicht | Ergänzen Sie Ihre Anfrage um „Verwende ReciPro“. Hilft das nicht, prüfen Sie im Fenster [KI-Anbindung (MCP)](#register), ob der Status **Registriert** lautet. Beenden Sie dann den KI-Assistenten und starten Sie ihn neu. |
| ReciPro ist registriert, führt aber keine Berechnungen aus | Prüfen Sie, ob `ReciPro.exe` verschoben wurde. Klicken Sie in diesem Fall auf **Aktualisieren** und dann auf **Anwenden**. |
| Es öffnet sich kein ReciPro-Fenster | Die Berechnungen laufen im Hintergrund. Bei SAED, CBED, STEM und HRTEM können Sie mit „Öffne das Ergebnis in ReciPro“ die Simulationseinstellungen übernehmen. Die gespeicherten Abbildungen finden Sie im [Ergebnisordner](#files). |
| Abbildungen meines Kristalls fehlen im Chat | Standardmäßig erhält der KI-Assistent bei eigenen Kristallen keine Abbildungen. Siehe [Eigene Kristalle verwenden](#own-crystals). |
| HAADF-STEM-Bilder lassen sich nicht berechnen | Prüfen Sie, ob mindestens eine besetzte Atomlage einen positiven effektiven Auslenkungsparameter hat. Falls nicht, suchen Sie einen geeigneten Datensatz oder ergänzen Sie belegte Werte für Ihre Probe und Temperatur und importieren Sie die CIF-Datei erneut. |
| Eine Berechnung startet nicht | Prüfen Sie den Auftragsstatus. Ein Auftrag mit dem Status `queued` wartet möglicherweise auf das Ende einer anderen Berechnung derselben Gruppe (siehe [Werkzeugliste](#tools)). Sie können den Assistenten bitten, die wartenden Berechnungen aufzulisten oder eine bestimmte Berechnung abzubrechen. |
| Die erste Suche dauert lange oder schlägt fehl | Liegt die portable Version in OneDrive (z. B. auf dem Desktop), klicken Sie mit der rechten Maustaste auf ihren Ordner und wählen Sie **Immer auf diesem Gerät beibehalten**. |
| **Registrieren** lässt sich nicht anklicken (portable Version) | Entpacken Sie die gesamte ZIP-Datei in einen dauerhaften Ordner und starten Sie ReciPro von dort. |
| ReciPro lässt sich nicht aktualisieren (Datei in Gebrauch) | Warten Sie, bis die Berechnungen abgeschlossen sind. Beenden Sie dann den KI-Assistenten und aktualisieren Sie ReciPro. |
| Die Ursache ist unklar | Falls im Ergebnisordner eine Datei `error.json` vorliegt, finden Sie dort die Fehlerbeschreibung. Die Meldungen von ReciPro stehen auch im MCP-Protokoll des KI-Assistenten. |

---

## Eigene Makros vom KI-Assistenten ausführen lassen {#own-macros}

Der KI-Assistent kann auch Makros ausführen, die Sie im [Makro-Editor](index.md) gespeichert haben. Das ist besonders praktisch für die Arbeit mit Ihrer Kristallliste und für wiederkehrende Aufgaben. Der Assistent kann ein Makro erst ausführen, wenn Sie es freigegeben haben.

!!! warning "Vor der Freigabe eines Makros"
    - Ein Makro läuft mit Ihren Zugriffsrechten und kann Dateien lesen, ändern und löschen. Geben Sie nur Makros frei, deren Funktionsweise Sie verstehen und die mit beliebigen Argumenten des KI-Assistenten sicher sind.
    - Auch unter `strict` kann der KI-Assistent Namen und Beschreibungen der freigegebenen Makros sowie Namen, Typen, Standardwerte und Beschreibungen ihrer Argumente abrufen. Ein Makro mit `# mcp-return: output` kann unter `by_origin` oder `all` auch die Ausgabe von `print()` übermitteln, einschließlich Angaben zu Ihren eigenen Kristallen. Halten Sie diese Felder und Ausgaben frei von vertraulichen Daten.

1. Öffnen Sie in ReciPro über **Makro → Editor** den Makro-Editor. Schreiben Sie wie im Beispiel unten eine Beschreibung und bei Bedarf die Argumente an den Anfang des Makros. Geben Sie einen eindeutigen Namen mit höchstens 200 Zeichen ein. Klicken Sie auf **Add** oder zum Ändern eines vorhandenen Listeneintrags auf **Replace**.
2. Öffnen Sie **Optionen → KI-Anbindung (MCP)…** und klicken Sie auf **Makros…**.
3. Wählen Sie ein Makro aus der Liste, lesen Sie den Inhalt und kreuzen Sie das Makro an. Aktivieren Sie dann **KI darf die unten angekreuzten Makros ausführen**. Die Auswahl wird sofort gespeichert. Der KI-Assistent muss nicht neu gestartet werden.

Die Freigabe gilt für alle KI-Assistenten, bei denen Sie ReciPro registriert haben. Wenn Sie den Namen oder den Inhalt eines Makros ändern, müssen Sie es erneut freigeben. Entfernen Sie das Häkchen, um die Freigabe zu widerrufen. Ein bereits laufendes Makro läuft weiter. Bitten Sie den Assistenten bei Bedarf gesondert, es abzubrechen.

??? example "Beispiel für die Suche nach Kristallen mit einem bestimmten Netzebenenabstand in der Kristallliste"

    Für jeden Kristall sucht das Makro unter den Ebenen mit Indizes zwischen −3 und 3 diejenige, deren Netzebenenabstand dem vorgegebenen Wert am nächsten kommt. Es überspringt Reflexe, die aufgrund der Raumgruppe verboten sind, und berechnet keine Intensitäten. **Unter `by_origin` oder `all` erhält der KI-Assistent die Kristallnamen, die Ebenenindizes und die Abweichungen vom vorgegebenen Netzebenenabstand.**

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

    Alle Zeilen, die mit `# mcp` beginnen, müssen vor der ersten Anweisung am Anfang des Makros stehen.

    | Zeile | Bedeutung |
    |----|------|
    | `# mcp: description` | Beschreibt die Aufgabe des Makros. Diese Zeile ist erforderlich. Weitere Zeilen mit `# mcp:` setzen die Beschreibung fort. |
    | `# mcp-arg: name type default description` | Eine Zeile je Argument. Im Makro lesen Sie den Wert mit `mcp_args["name"]` aus. Argumentnamen dürfen aus bis zu 40 ASCII-Buchstaben, Ziffern und Unterstrichen bestehen und müssen mit einem ASCII-Buchstaben oder Unterstrich beginnen. Bis zu 32 Argumente sind möglich. Die Beschreibung ist optional. |
    | `# mcp-return: output` | Erlaubt die Übermittlung der Ausgabe von `print()` an den KI-Assistenten. Fehlt diese Zeile oder gilt `strict`, bleibt die Ausgabe auf Ihrem PC. Der Assistent kann weiterhin den Auftragsstatus abfragen und feststellen, ob das Makro erfolgreich war. |

    Die Tabelle zeigt die Argumenttypen und die Schreibweise der Standardwerte.

    | Typ | Inhalt | Beispiel für einen Standardwert |
    |----|------|------|
    | `number` | Zahl | `3.34` |
    | `integer` | Ganze Zahl | `5` |
    | `boolean` | Wahr oder falsch | `true` |
    | `string` | Text | `"Quartz"` |

??? info "Ausführung eines Makros und Weitergabe von Daten"

    - **Kristallliste und Einstellungen** – Das Makro läuft in einer neuen Instanz von ReciPro. Diese übernimmt die Kristallliste und die Einstellungen vom letzten Beenden des Programms. Änderungen, die das Makro daran vornimmt, werden nicht gespeichert.
    - **Probelauf** – Sie können das Makro zunächst im Makro-Editor ausführen. Dabei haben die Argumente ihre Standardwerte, und die Ausgabe von `print()` wird nicht angezeigt.
    - **Umfang der Ausgabe** – ReciPro speichert die ersten 1 000 000 Zeichen der Ausgabe von `print()` lokal. Der Assistent erhält höchstens die ersten 20 000 Zeichen, sofern das Makro erfolgreich war, `# mcp-return: output` enthält und beim Abruf noch unter demselben Namen mit demselben Inhalt freigegeben ist. Unter `strict` wird keine Ausgabe übermittelt. Die Einstellungen beim Abruf gelten auch für frühere Ausführungen.
    - **Fehler** – Bricht das Makro mit einem Fehler ab, wird die Meldung auf Ihrem PC gespeichert und dem Assistenten nicht übermittelt.
    - **Dateien speichern** – Dateien ohne vollständigen Pfad landen im Unterordner `work` des Ergebnisordners. Geben Sie immer einen Dateinamen an, etwa in `ReciPro.File.SaveText(text, "result.txt")`. Öffnet sich ein Dialog zur Dateiauswahl, wartet das Makro vergeblich auf eine Eingabe.
    - **Zeitlimit** – Standardmäßig hat das Makro ab dem Start des ausführenden ReciPro-Prozesses 10 Minuten Zeit. Bei der Auftragserteilung kann der Assistent `timeout_minutes` auf einen Wert zwischen 0,1 und 60 setzen. Während der Ausführung lässt sich die Frist nicht verlängern. Ein abgebrochenes Makro kann bereits Dateien geändert haben.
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

    Öffnen Sie für Claude Desktop über **Settings → Developer → Edit Config** die Datei `claude_desktop_config.json`, für Antigravity die Datei `%USERPROFILE%\.gemini\config\mcp_config.json`. Das Beispiel unten gilt für eine neue Datei. Gibt es bereits einen Abschnitt `mcpServers`, behalten Sie die anderen Registrierungen bei und ergänzen Sie darin den Eintrag `recipro`. Ersetzen Sie `<you>` durch Ihren Benutzernamen. Schreiben Sie `\` in JSON doppelt.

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

Die folgenden ReciPro-Werkzeuge stehen dem KI-Assistenten zur Verfügung. Ihre Namen brauchen Sie in der Regel nicht zu kennen. In den Tabellen können Sie Standardwerte und zulässige Bereiche nachschlagen.

??? info "Kristallsuche, Analyse und grafische Darstellung"

    | Werkzeug | Funktion |
    |------|----------|
    | `resolve_crystal` | Sucht einen Kristall anhand von Name, Summenformel oder AMCSD-Nummer (z. B. „amcsd:0000501“) und liefert die `crystal_id` für die übrigen Werkzeuge. Für einige Kristalle wie Quarz und Silicium sind auch japanische Namen möglich. Gibt es zu einer Formel mehrere Phasen (z. B. SiO₂), liefert das Werkzeug Kandidaten für jede Phase. |
    | `search_crystals` | Filtert AMCSD-Datensätze unter anderem nach Mineralname, Elementen, Raumgruppe, Gitterparametern, Dichte, Temperatur, Druck, Literaturangabe und Netzebenenabständen. Liefert die Gesamtzahl der Treffer und eine Liste der Datensätze mit standardmäßig 50, höchstens 500 Einträgen je Seite. Setzen Sie `limit` auf 0, um nur die Anzahl abzufragen. Auch eine Auswahl nach Strukturgruppen wie CO₃-Gruppen oder SiO₄-Tetraedern und nach Silikatklasse ist möglich. Beides ermittelt ReciPro aus den Atomkoordinaten. |
    | `import_input` | Liest eine CIF-Datei auf Ihrem PC ein und liefert eine `crystal_id`. |
    | `list_imported_crystals` | Listet die importierten Kristalle auf. |
    | `forget_imported_crystal` | Löscht die importierte Kopie und die von `crystal_structure` erzeugten Dateien mit Ausnahme bearbeiteter oder gerade verwendeter Dateien. Dateien in den Auftragsordnern, darunter `show_*.cif`, bleiben auf Ihrem PC. |
    | `crystal_structure` | Untersucht Elementarzelle, Raumgruppe und Atomlagen (Koordinaten, Besetzungsgrad, Wyckoff-Buchstabe, Lagesymmetrie und Auslenkungsparameter). Speichert `structure.cif` und `atoms.csv` in einem eigenen Ordner für den Kristall unter `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. Bei eigenen Kristallen erhält der Assistent die Atomtabelle nur unter `all`. |
    | `crystal_geometry` | Liefert für Ebenen (hkl) Netzebenenabstände, Bragg-Winkel, Auslöschungsregeln, äquivalente Ebenen und Strukturfaktoren für Elektronen und Röntgenstrahlung, für Richtungen [uvw] die Identitätsperiode und äquivalente Richtungen. Bestimmt außerdem Winkel zwischen Ebenen und Richtungen sowie Zonenachsen. |
    | `index_spot_pattern` | Liefert mögliche Zonenachsen und Indizes für bis zu acht Kristalle. Geben Sie die Netzebenenabstände (Å) zweier Reflexe derselben Laue-Zone nullter Ordnung und den am direkten Strahl gemessenen Winkel (Grad) zwischen ihnen an. Bei mehreren Kristallen richtet sich die Reihenfolge nach der Übereinstimmung mit der Messung. |
    | `holder_tilt` | Berechnet Kippung X und Kippung Y für die Ausrichtung einer gewünschten Zonenachse entlang des Strahls mit einem Doppelkipphalter. Geben Sie die aktuelle Orientierung über ein berechnetes Muster oder über die Richtungen zweier indizierter Reflexe (0° nach rechts auf dem Bildschirm, gegen den Uhrzeigersinn) und die aktuellen Kippwinkel an. Die Berechnung entspricht der [TEM-Halter-Simulation](../7-diffraction-simulator/index.md). Standardmäßig berücksichtigt die Suche auch Laue-äquivalente Achsen einschließlich der Gegenrichtung. Setzen Sie `include_equivalent` auf `false`, um nur die angegebene Richtung zu berücksichtigen. Der Winkel `tilt_x_direction_deg` gibt an, in welche Richtung sich der Strahl bei zunehmender Kippung X über den Kristall bewegt. Diese Richtung steht im Winkel von 90° zur Drehachse. Prüfen Sie vor der Anwendung den Kippbereich und die Kipprichtungen Ihres Halters sowie eine mögliche Drehung oder Spiegelung des Musters. |
    | `powder_pattern` | Liefert Positionen, Netzebenenabstände, relative Intensitäten und Multiplizitäten der Pulverreflexe für Röntgenstrahlung, Neutronen oder Elektronen. Die Intensitäten werden kinematisch berechnet. Bei Röntgenstrahlung berücksichtigt ReciPro den Lorentz-Polarisationsfaktor und standardmäßig die anomale Dispersion. Fehlt die erforderliche Bibliothek, entfällt die anomale Dispersion und ReciPro weist darauf hin. Bei eigenen Kristallen entfallen unter `by_origin` die Intensitätsangaben. |
    | `stereonet` | Zeichnet Flächenpole und Richtungen in ein Stereonetz (winkeltreues Wulff-Netz oder flächentreues Schmidt-Netz). Sie können das Zentrum und die Richtung nach oben vorgeben sowie äquivalente Ebenen und Zonenkreise hinzufügen. |
    | `kikuchi_map` | Zeigt die Kikuchi-Bänder um eine Zonenachse und die Lage benachbarter Zonenachsen. Die Schwärzung der Linien richtet sich nach den Strukturfaktoren. Der tatsächliche Bandkontrast wird nicht berechnet. Nach dem Abgleich mit einem gemessenen Muster lässt sich die Orientierung an `holder_tilt` übergeben. |
    | `electron_trajectory` | Simuliert Elektronenbahnen in einer REM-Probe (Monte-Carlo-Verfahren, 5–30 kV). Liefert das 50., 90. und 95. Perzentil der maximalen Eindringtiefe, der Tiefe und lateralen Ausdehnung des Energieverlusts sowie der von rückgestreuten Elektronen erreichten Tiefe. Hinzu kommen der Rückstreukoeffizient und eine Abbildung der Bahnen. Vorausgesetzt wird eine ebene, homogene, dicke Probe ohne Channeling. Die Bahnverfolgung endet bei 2 keV. Die Restenergie geht nicht in die Verteilungen des Energieverlusts ein. Die maximale Tiefe rückgestreuter Elektronen unterscheidet sich von der EBSD-Informationstiefe. Durch die Verwendung von Zufallszahlen schwanken die Werte von Lauf zu Lauf leicht. |

??? info "Berechnungen im Hintergrund"

    Geben Sie Dicke und Defokus in nm an, entweder als Einzelwert oder als Serie mit Anfangswert, Endwert und positiver Schrittweite. Beide Grenzwerte sind eingeschlossen. Die Differenz zwischen End- und Anfangswert muss ein ganzzahliges Vielfaches der Schrittweite sein. Negativer Defokus bedeutet Unterfokus. STEM- und HRTEM-Bilder sind quadratisch mit 8–512 Pixeln je Seite. Die gesamte Serie darf höchstens 4 194 304 Pixel umfassen. Je nach verfügbarem Speicher und weiteren Ressourcen können kleinere Berechnungen nötig sein.

    | Werkzeug | Berechnung | Wichtige Standardwerte und Grenzen |
    |------|----------|----------|
    | `simulate_saed` | SAED-Muster und Intensitäten in Abhängigkeit von der Dicke (Bloch-Wellen-Methode). Mit `kinematical` entsteht ein kinematisches Muster aus den Strukturfaktoren der Laue-Zone nullter Ordnung. | 200 kV. Dynamisch 240 Strahlen (`beams` 8–1000), Dicke 50 nm, bis zu 1001 Dicken. Das kinematische Modell ignoriert Strahlzahl und Dicke. Die maximale Länge reziproker Gittervektoren beträgt standardmäßig 10 nm⁻¹ (`g_max_nm_inv` 1–50). Mit `reflections` wählen Sie bis zu 64 Reflexe für Tabelle und Kurven aus. Das vollständige Muster bleibt unverändert. |
    | `simulate_cbed` | CBED-Muster und Intensität jeder Scheibe (Bloch-Wellen-Methode) | 200 kV, Konvergenzhalbwinkel 6 mrad, Scheibenauflösung 0,1 mrad/px, 64 Strahlen (8–1000), Dicke 50 nm. Bis zu 41 Dicken, 2–600 Pixel je Scheibendurchmesser und höchstens 2 GiB geschätzter Speicherbedarf für das Amplitudenarray. Den tatsächlichen Abstand zwischen den Einfallsrichtungen gibt `direction_spacing_mrad` an. |
    | `simulate_stem` | STEM-Bilder (elastische und thermisch diffuse Streuung) für jeweils einen Detektor | 200 kV, HAADF, Konvergenzhalbwinkel 25 mrad, Winkelauflösung 0,4 mrad, keine Aberrationen, Dicke 20 nm, Bildfeld 2 nm, Pixelgröße 0,01 nm. Zur Wahl stehen BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad), HAADF (80–250 mrad) oder eigene Winkel über `detector_mrad` (0 ≤ Innenwinkel < Außenwinkel ≤ 1000 mrad). Geben Sie entweder `detector` oder `detector_mrad` an. `method` legt die [Berechnungsmethode](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) fest (Standard `auto`). Für `shared_matrix` gibt es `holz_layers` (0–8) und `elastic_limit_mrad` (vom Konvergenzhalbwinkel bis 250 mrad). Lassen Sie den jeweiligen Parameter für die automatische Wahl weg. Für `per_direction` verwenden Sie `beams` (Standard 80, Bereich 8–1000). Bis zu 21 Dicken und 21 Defokuswerte, insgesamt höchstens 64 Bilder. Für EDX-Karten das STEM-Fenster oder ein Makro verwenden. |
    | `simulate_hrtem` | HRTEM-Bilder, zusätzlich Punktauflösung und Informationsgrenze | 200 kV, Cs 1 mm, Cc 1,4 mm, Energiebreite 0,8 eV, Objektivblende 12 mrad, Scherzer-Defokus, 80 Strahlen (8–1000), Dicke 20 nm, Bildfeld 2 nm, Pixelgröße 0,01 nm. Standard ist das lineare Abbildungsmodell (`coherence_model` kann `linear` oder `tcc` sein). Bis zu 21 Dicken und 21 Defokuswerte, insgesamt höchstens 64 Bilder. |
    | `simulate_ebsd` | EBSD-Muster mit demselben Verfahren wie im [EBSD-Simulator](../12-ebsd-simulation.md). Geben Sie für jede Orientierung die zur Probenoberfläche parallele Ebene und die Richtung des Gefälles an. | 20 kV, Probenkippung −70° (Vorzeichen wie im EBSD-Simulator, entspricht +70° in `electron_trajectory`), 32 Strahlen je Richtung im Master-Pattern (16–128), Detektor mit 400 × 400 Pixeln, 2 Millionen einfallende Elektronen. Bis zu 12 Orientierungen je Aufruf. |
    | `run_saved_macro` | Führt ein [freigegebenes Makro](#own-macros) aus (Liste über `list_saved_macros`). | Zeitlimit standardmäßig 10 Minuten, bei der Auftragserteilung von 0,1 bis 60 Minuten einstellbar. |

    ReciPro teilt die Berechnungen in drei Gruppen ein – (1) SAED und HRTEM, (2) CBED, STEM und EBSD sowie (3) Makros. Innerhalb jeder Gruppe laufen die Berechnungen nacheinander, in verschiedenen Gruppen parallel. Insgesamt können bis zu 32 Aufträge warten oder laufen. Simulationen laufen mit niedriger Priorität, der ReciPro-Prozess für Makros mit normaler Priorität.

??? info "Berechnungen verwalten"

    | Werkzeug | Funktion |
    |------|----------|
    | `job_status` | Meldet den Fortschritt einer Berechnung. Standardmäßig wartet das Werkzeug bis zu 10 Sekunden auf den Abschluss. Mit `wait_s` lässt sich die Wartezeit auf 0 bis 50 Sekunden einstellen. Bei 0 erhalten Sie sofort eine Antwort. |
    | `job_result` | Liefert für eine abgeschlossene Berechnung die Zusammenfassung, Abbildungen und Tabelle, soweit vorhanden. Tabellen werden seitenweise mit standardmäßig 200 und höchstens 1000 Zeilen pro Aufruf übermittelt. Verwenden Sie `offset` für Folgeseiten und `artifact_id` für eine bestimmte Abbildung. Maßgeblich ist die beim Abruf geltende Einstellung `return_policy`. |
    | `job_list` | Listet die auf diesem PC gespeicherten Berechnungen auf, die neuesten zuerst (standardmäßig 20, höchstens 100 pro Aufruf). Setzen Sie `state` auf `active`, um nur wartende, laufende und im Abbruch befindliche Aufträge anzuzeigen. |
    | `job_cancel` | Fordert den Abbruch an. Der Status `cancelling` bestätigt den Eingang der Anforderung. Erst `cancelled` bestätigt, dass der Auftrag beendet ist. |
    | `show_result` | Öffnet den jeweiligen ReciPro-Simulator mit dem Kristall und den Bedingungen einer abgeschlossenen Berechnung (SAED, CBED, STEM, HRTEM). Der Simulator wiederholt die Berechnung. Die Ergebnisse können daher von den gespeicherten Abbildungen abweichen. Für dynamische SAED gilt die letzte Dicke der Serie. HRTEM startet automatisch, wenn sich die Einstellungen genau übertragen lassen. Klicken Sie bei STEM auf **Simulieren**. Bei CBED werden nur Kristall, Orientierung und Beschleunigungsspannung übernommen. Der Simulator öffnet sich im Parallelstrahlmodus. Schalten Sie auf konvergente Beleuchtung um und geben Sie die CBED-Einstellungen erneut ein. Diese ReciPro-Instanz speichert beim Schließen weder Einstellungen noch Kristallliste. Bearbeitete Makros werden gespeichert. |

Für SAED, CBED, STEM und HRTEM ist [001] die Voreinstellung für `zone`. Die angegebene Zonenachse zeigt zum Betrachter (+Z), die Elektronen bewegen sich in Richtung −Z. Bei Kristallen in hexagonaler Aufstellung (a = b, α = β = 90°, γ = 120°) können Sie die Zonenachse auch mit vier Indizes [UVTW] angeben, wobei U + V + T = 0 gilt, etwa [0001]. Verwenden Sie für `up_hkl` und bei SAED für `reflections` drei Indizes.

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
