---
title: Berechnungen aus KI-Assistenten (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Berechnungen aus KI-Assistenten (MCP) — Vorschau

`ReciPro.exe --mcp` startet ReciPro als **MCP-Server** (Model Context Protocol, der offene Standard, über den KI-Assistenten externe Werkzeuge aufrufen). Nach der Registrierung kann ein Assistent wie **Claude Code**, **Claude Desktop** oder **Codex** Berechnungen von ReciPro für Sie ausführen und die Ergebnisse im Chat zeigen.

- Das ReciPro-Fenster muss nicht geöffnet sein. Der Assistent startet einen eigenen ReciPro-Prozess (ohne Fenster) und beendet ihn am Ende der Sitzung.
- Dies ist eine **Vorschau**. Sie umfasst Kristallstrukturen und ihre Geometrie, die Indizierung von Punktmustern, die Winkel eines Doppelkipphalters, Pulverbeugung sowie **SAED-, CBED-, STEM (BF, ABF, ADF)- und HRTEM-Berechnungen** (Bloch-Wellen-Methode), für die Kristalle der mitgelieferten **AMCSD-Datenbank** (etwa 22 000 Datensätze) und für **Ihre eigenen CIF-Dateien**. Die Werkzeuge sind unten in der Tabelle aufgeführt.

---

## Beispiel

Bitten Sie den Assistenten in gewöhnlichen Worten, zum Beispiel:

> Zeige das dynamische SAED-Muster von Quarz entlang [0001] bei 200 kV und wie sich die Intensitäten mit der Dicke von 10 bis 200 nm ändern.

Der Assistent sucht den Kristall, startet die Berechnung, wartet auf ihr Ende und zeigt zwei Abbildungen und eine Zusammenfassung. Die Berechnung selbst dauert etwa eine Sekunde.

![SAED-Muster von Quarz entlang [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensitäten gegen die Dicke](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Reflexe, deren Intensitäten bei jeder Dicke übereinstimmen (symmetrisch äquivalente Reflexe), werden als eine Kurve gezeichnet; die Beschriftung zeigt, wie viele sie teilen (z. B. ×6).
- Die Intensität ist |ψg|² an der Austrittsfläche für eine einfallende Welle der Amplitude 1. Sie ist nicht pro Dicke normiert.
- Der Assistent gibt auch **Hinweise (notes)** weiter: welcher Datensatz und welche Bedingungen verwendet und welche Standardwerte ergänzt wurden. Bei Quarz wird zum Beispiel die rechtshändige Form verwendet, sofern Sie nicht nach linkshändigem Quarz fragen.

---

## ReciPro bei einem Assistenten registrieren

### Im Fenster registrieren

Beenden Sie den Assistenten. Öffnen Sie in ReciPro **Optionen → KI-Anbindung (MCP)…** oder starten Sie `ReciPro.exe --mcp-setup`. Wählen Sie **Registrieren**, prüfen Sie die Pfade und klicken Sie auf **Anwenden**. Starten Sie den Assistenten neu. Nach einem Ordnerwechsel wählen Sie **Aktualisieren**, zum Aufheben einer Registrierung ohne zusätzliche Einstellungen **Entfernen**.

### Manuelle Einrichtung

Sie registrieren einmal den Pfad von `ReciPro.exe` mit dem Argument `--mcp`. Bei Installation mit dem Installer (MSI) lautet der Pfad

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Beim portablen ZIP verwenden Sie den Ordner, in den Sie es entpackt haben. Liegt dieser Ordner in OneDrive (zum Beispiel auf dem Desktop), klicken Sie ihn mit der rechten Maustaste an und wählen Sie **Immer auf diesem Gerät beibehalten**. Sonst wird die mitgelieferte Kristalldatenbank womöglich nur online vorgehalten, und die erste Kristallsuche wartet auf den Download oder schlägt fehl.

### Claude Code

In PowerShell:

```powershell
claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Codex

In PowerShell:

```powershell
codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
```

### Claude Desktop

Öffnen Sie **Settings → Developer → Edit Config** und fügen Sie ReciPro unter `mcpServers` in `claude_desktop_config.json` hinzu (ersetzen Sie `<you>` durch Ihren Benutzernamen; in JSON werden Backslashes verdoppelt). Starten Sie Claude Desktop neu.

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

Andere MCP-Clients funktionieren genauso: Der Befehl ist `ReciPro.exe`, das einzige Argument ist `--mcp` (stdio-Transport).

---

## Was der Assistent aufrufen kann

| Werkzeug | Funktion |
|----------|----------|
| `resolve_crystal` | Sucht einen Kristall und gibt eine `crystal_id` zurück: die Standardkristalle nach Name (Englisch oder Japanisch, z. B. "quartz", "石英") und die gesamte mitgelieferte AMCSD-Datenbank (etwa 22 000 Datensätze) nach englischem Mineralnamen ("corundum"), chemischer Formel ("Mg2SiO4") oder Datensatznummer ("amcsd:0000501"). |
| `search_crystals` | Zählt und listet die Einträge der mitgelieferten AMCSD-Datenbank, die die angegebenen Bedingungen erfüllen: Elemente der chemischen Formel (alle, mindestens eines davon, keines, nur diese), Teil des Mineralnamens, Raumgruppe oder Kristallsystem, Temperatur und Druck der Untersuchung sowie eine aus den Atomkoordinaten bestimmte Gruppe (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄ oder ein Zentralatom mit einer gegebenen Zahl von Nachbarn innerhalb eines Abstands). Für eine benannte Gruppe lässt sich auch fragen, ob sie isoliert ist oder Sauerstoff mit anderen teilt (z. B. PO₄ gegenüber P₂O₇), und für SiO₄ die Silikatklasse (Insel-, Gruppen-, Ring-, Ketten-, Schicht-, Gerüstsilikat) aus der Topologie des Netzes von Si und tetraedrischem Al (oder nur von Si); diese geometrische Klasse kann von üblichen Einteilungen wie der nach Strunz abweichen. Außerdem lässt sich nach Wörtern in der Literaturangabe (Autoren, Zeitschrift, Titel), dem Erscheinungsjahr, der Zahl der Elemente, den Gitterparametern (mit Toleranz, wahlweise in beliebiger Achsenfolge) und der Dichte filtern sowie nach Netzebenenabständen (d-Werten), die mit den gespeicherten starken Linien verglichen werden (beste Übereinstimmung zuerst); `one_per_name` behält einen Eintrag pro Name. Gibt die Zahl der Einträge und der verschiedenen Namen zurück (nicht die Zahl der Mineralarten), z. B. für „Wie viele Karbonate enthält die Datenbank?“; `limit` = 0 liefert nur die Zahlen. Für Rechnungen einen Eintrag an `resolve_crystal` übergeben. Antwortet im selben Aufruf; die erste Suche mit einer Gruppe dauert einige Sekunden. |
| `import_input` | Liest eine Kristallstruktur aus einer CIF-Datei auf Ihrem Computer (vollständiger Pfad) und gibt eine `crystal_id` für die anderen Werkzeuge zurück. Was es über den Kristall zurückgibt, hängt von der Datenschutzeinstellung unten ab. |
| `list_imported_crystals` | Listet die aus Ihren eigenen Dateien gelesenen Kristalle (auch aus früheren Sitzungen) mit ihren `crystal_id`s auf (was angezeigt wird, richtet sich nach der Datenschutzeinstellung unten). |
| `forget_imported_crystal` | Löscht die Kopie eines solchen Kristalls, die ReciPro für spätere Sitzungen aufbewahrt. Bereits berechnete Ergebnisse bleiben erhalten. |
| `crystal_structure` | Gibt Elementarzelle, Raumgruppe und Atomlagen (Koordinaten, Besetzung, Wyckoff-Buchstabe, Lagesymmetrie, Auslenkungsparameter) zurück und speichert die Struktur als CIF-Datei. |
| `crystal_geometry` | Für Ebenen (hkl) und Richtungen [uvw]: Netzebenenabstände, Bragg-Winkel, verbotene Reflexe, äquivalente Ebenen und Richtungen, Strukturfaktoren (Elektronen und Röntgen), die Winkel zwischen ihnen und Zonenachsen. Kristalle mit hexagonalen Achsen (a = b, γ = 120°) akzeptieren auch vier Indizes. Antwortet sofort. |
| `index_spot_pattern` | Indiziert ein gemessenes Reflexmuster und ordnet mögliche Phasen: Aus den Netzebenenabständen zweier Reflexe und dem Winkel zwischen ihnen liefert es für jeden Kristall mögliche Zonenachsen und Reflexindizes mit einer Bewertung und ordnet die Kristalle nach der geometrischen Übereinstimmung. Antwortet sofort. |
| `holder_tilt` | Leitfaden für den Doppelkipphalter: Aus zwei Reflexen des aktuellen Musters mit bekannten Indizes und ihren Richtungen auf dem Bildschirm (oder der Rotationsmatrix von `simulate_saed`) und den aktuellen Kippungen liefert es Tilt X und Tilt Y, die eine Ziel-Zonenachse (und ihre äquivalenten Achsen) in Strahlrichtung bringen, jeweils mit bis zu zwei Prüfreflexen und ihrer erwarteten Lage zur Bestätigung; ohne Ziele die erreichbaren niedrig indizierten Zonenachsen, die nächste zuerst. Die Haltereinstellungen folgen dem Fenster TEM-Halter-Simulation. Antwortet sofort. |
| `powder_pattern` | Pulverbeugungspeaks (Polykristall) für Röntgenstrahlen (eine charakteristische Linie wie CuKa1, eine Energie oder eine Wellenlänge), Neutronen oder Elektronen: Netzebenenabstand, 2θ, relative Intensität, Multiplizität und die Reflexe jedes Peaks, in einem 2θ- oder d-Bereich. Kinematische Intensitäten mit dem Lorentz-Polarisationsfaktor und der anomalen Dispersion für Röntgenstrahlen. Für Kristalle aus Dateien des Benutzers nur Lagen, Indizes und Multiplizitäten, sofern nicht alles erlaubt ist. Antwortet sofort. |
| `stereonet` | Stereographische Projektion (Stereonetz). Projiziert die Pole von Ebenen (hkl) und die Richtungen [uvw] in ein Wulff-Netz (winkeltreu, Standard) oder ein Schmidt-Netz (flächentreu) und gibt Bild und Koordinaten zurück. Wählbar sind das Zentrum (eine Richtung oder eine Ebenennormale; Standard [001]) und die Richtung nach oben (Standard: die auf das Bild projizierte c-Achse, oder die b-Achse, wenn das Zentrum entlang c liegt). Äquivalente Ebenen und Richtungen, alle Ebenen (oder Richtungen) bis zu einer Indexgrenze als Standardprojektion, Zonenkreise (auf denen die Ebenen der Zone liegen) und Ebenenspuren sowie die Pole der abgewandten Halbkugel (offene Symbole) sind möglich. Gibt auch die Winkel zwischen den angefragten Polen zurück. Hexagonale Kristalle verwenden und zeigen die Vier-Index-Schreibweise. Antwortet sofort. |
| `kikuchi_map` | Kikuchi-Karte um eine Zonenachse. Zeichnet die Kikuchi-Bänder (Linienpaare ±g, Breite 2θ_B) und die nahen Zonenachsen in gnomonischer Darstellung (Ebenenspuren sind gerade, Bandränder gekrümmt) bis zu 40° vom Zentrum zur Mitte jeder Seite und gibt das Bild, die Geometrie der Bänder und Zonenachsen sowie die Rotationsmatrix zurück, die `holder_tilt` annimmt. Für jede Zonenachse nennt es Winkel und Richtung vom Zentrum und, wenn sie eine Ebene mit dem Zentrum teilt, das Band, entlang dessen gekippt wird. Die Bänder werden nach dem kinematischen Strukturfaktor gewählt (oder nur nach Gitter und Raumgruppe); der Hell-Dunkel-Kontrast realer Bänder (dynamisch) wird nicht berechnet. Hexagonale Kristalle verwenden die Vier-Index-Schreibweise. Antwortet sofort. |
| `electron_trajectory` | Elektronenbahnen im REM (Monte Carlo, dasselbe Modell wie im Fenster für Elektronenbahnen). Schickt Elektronen (Standard 5.000) bei 5 bis 30 kV (Standard 20) und einer Kippung von 0 bis 80° (Standard 0) in eine ebene, dicke Probe mit der Zusammensetzung und Dichte des Kristalls und gibt die Eindringtiefe (tiefster Punkt jedes Elektrons), Tiefe und seitliche Ausdehnung des Energieverlusts (das Wechselwirkungsvolumen) und die Rückstreuelektronen (Koeffizient mit 95-%-Intervall, Energien, erreichte Tiefe) jeweils als 50-, 90- und 95-%-Punkte zurück, dazu ein Bild der Bahnen und die Kanaya–Okayama-Reichweite zum Vergleich. Zufallsstichprobe: Die Werte schwanken von Lauf zu Lauf leicht. Antwortet sofort (etwa eine Sekunde). |
| `simulate_saed` | Startet eine dynamische SAED-Berechnung: Zonenachse (drei oder vier Indizes, z. B. [0001]), Beschleunigungsspannung (Standard 200 kV), Anzahl der Strahlen (Standard 240) und eine Dicke oder eine Reihe (Anfang, Ende, Schritt; bis zu 1001 Punkte). Mit `model` = `kinematical` liefert es stattdessen die quadrierten Strukturfaktoren der Reflexe der nullten Laue-Zone (unabhängig von der Dicke). |
| `simulate_cbed` | Startet eine dynamische CBED-Berechnung (Bloch-Wellen-Methode, eine Lösung je Einfallsrichtung): Zonenachse, Beschleunigungsspannung, Konvergenzhalbwinkel (Standard 6 mrad), Winkelschritt der Scheibenpixel (Standard 0,1 mrad), Anzahl der Strahlen (Standard 64) und eine Dicke oder eine Reihe (bis zu 41 Punkte). Liefert das Muster, die 000-Scheibe bei jeder Dicke und alle Scheiben als Zahlen. |
| `simulate_stem` | Startet eine STEM-Bildberechnung (Bloch-Wellen-Methode, elastische plus thermisch diffuse Streuung) mit einem BF-, ABF-, LAADF- oder HAADF-Detektor (`detector`: 0–5, 12–24, 26–60, 80–250 mrad) oder beliebigen Winkeln (`detector_mrad`). Dicke und Defokus können jeweils eine Serie sein, sodass eine Dicke-Defokus-Karte eine einzige Berechnung ist; Cs, Cc mit der Energiebreite und die Quellgröße können angegeben werden. Die Standardwerte bilden ein benanntes Preset (stem-261219): HAADF, Konvergenz 25 mrad, eine ideale korrigierte Sonde, 20 nm und ein Bildfeld von 2 nm mit 0,01 nm pro Pixel. Die Intensität ist der Anteil der einfallenden Elektronen, der den Detektor erreicht; für BF und ABF wird auch der Wert ohne Probe (Vakuum) angegeben. Datensätze ohne Auslenkungsparameter werden abgelehnt, wenn der ganze Detektor außerhalb des Sondenkegels liegt (LAADF und HAADF mit der Standardkonvergenz); sonst werden sie als statisches Gitter berechnet, mit einem Hinweis. `method` wählt die [Berechnungsmethode](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods): `auto` (Standard), `shared_matrix` (mit `elastic_limit_mrad`, bis 250, und `holz_layers`) oder `per_direction` (mit `beams`, Standard 80). |
| `simulate_hrtem` | Startet eine HRTEM-Bildberechnung (Austrittswelle nach der Bloch-Wellen-Methode, dann die Objektivlinse: sphärische Aberration, Defokus, Objektivblende und partielle Kohärenz; dieselbe Berechnung wie im HRTEM-Fenster). Die Standardwerte bilden ein benanntes Preset (hrtem-261211, auf Grundlage der optischen Standardwerte des Fensters): Cs 1 mm, Cc 1,4 mm, Energiebreite 0,8 eV, Objektivblende 12 mrad, Scherzer-Defokus, 80 Strahlen, 20 nm und ein Bildfeld von 2 nm mit 0,01 nm pro Pixel. Dicke und Defokus sind jeweils ein Wert oder eine Serie, sodass eine Dicke-Defokus-Karte (bis zu 64 Bilder) ein Aufruf ist. Gibt auch Scherzer-Defokus, Punktauflösung und Informationslimit zurück. Die Intensität ist relativ zum einfallenden Strahl (1). |
| `job_status` | Meldet den Fortschritt einer Berechnung. |
| `job_list` | Listet die auf diesem Computer gespeicherten Berechnungen auf, die neuesten zuerst, auch die früherer Sitzungen, oder nur die wartenden und laufenden. Für die nächste Seite setzen Sie `offset` auf die Zahl der bereits angezeigten Berechnungen. |
| `job_cancel` | Bricht eine Berechnung ab. |
| `job_result` | Gibt die Abbildungen, die Zusammenfassung und die Tabelle einer abgeschlossenen Berechnung zurück. |
| `show_result` | Öffnet eine abgeschlossene Berechnung (SAED, CBED, STEM, HRTEM) mit Kristall, Orientierung und Bedingungen in einem Fenster von ReciPro, damit Sie sie ansehen und dort weiterarbeiten können. HRTEM wird sofort berechnet; STEM wartet, bis Sie auf Simulate klicken; bei CBED werden nur Kristall und Orientierung übernommen. Einstellungen, die die Berechnung nicht festlegt, behalten Ihre letzten Werte; kann das Fenster einen Wert nicht genau übernehmen, weist es darauf hin. |

Bewahren Sie die `job_id` auf. Wartende und laufende Berechnungen werden nach dem regulären Trennen der Verbindung in einem eigenen Prozess fortgesetzt. Verwenden Sie nach dem erneuten Verbinden mit demselben Ergebnisordner die ID für `job_status`, `job_cancel` oder `job_result`. Es gilt jeweils die aktuelle `return_policy`. Wenn der Client auch den Rechenprozess beendet oder der Computer neu startet, starten Sie die Berechnung erneut. Wenn Sie die ID nicht mehr haben, lassen Sie sich die Berechnungen auflisten (`job_list`). SAED und HRTEM laufen in einer Warteschlange, CBED und STEM in einer anderen, jeweils eine Berechnung nach der anderen; eine lange STEM-Berechnung hält daher kein SAED-Muster auf. Eine wartende Berechnung zeigt an, auf welche sie wartet, und Sie können diese abbrechen.

**Kristalle**: die Standardkristalle Quarz (standardmäßig rechtshändig; linkshändig auf Wunsch) und Silizium sowie jeder Datensatz der mitgelieferten AMCSD-Datenbank. Hat eine Phase viele Datensätze, empfiehlt ReciPro einen (eine gemessene Struktur nahe Raumbedingungen oder nahe einer angegebenen Temperatur bzw. einem angegebenen Druck, mit Auslenkungsparametern) und listet die übrigen auf; eine Formel mit mehreren Phasen wie SiO2 liefert je Phase einen Kandidaten zur Auswahl. Jede Antwort enthält den Datensatz (AMCSD-Nummer), die Literaturangabe und die Bedingungen. Hat ein Datensatz keine Auslenkungsparameter (Debye-Waller-Faktoren), wird mitgeteilt, dass B = 0 verwendet wird. Eigene Kristalle werden mit `import_input` aus CIF-Dateien gelesen (siehe unten).

Falsche Eingaben werden nicht erraten: Eine ungültige Zonenachse, eine „obere“ Ebene, die nicht in der Zone liegt, oder eine Dickenreihe, deren Schritt den Bereich nicht teilt, kommt als Fehler mit dem betroffenen Feld und einem Vorschlag zurück, und der Assistent kann sie korrigieren.

---

## Eigene Kristalle (CIF) und Datenschutz

Nennen Sie dem Assistenten den vollständigen Pfad einer CIF-Datei, zum Beispiel:

> Lies C:\Users\me\Desktop\sample.cif und zeige das SAED-Muster entlang [110].

`import_input` liest die Datei und gibt eine `crystal_id` zurück, die jede Berechnung akzeptiert. Netzwerkpfade werden nicht gelesen. Hat die Datei mehrere Datenblöcke, wird der Block mit Zelle und Atomlagen verwendet, oder Sie geben an, welcher. Ladungen in den Atomtypen (etwa Fe3+) werden nicht verwendet: Jedes Atom wird als neutral gerechnet.

ReciPro bewahrt eine Kopie des gelesenen Datenblocks in `%LOCALAPPDATA%\ReciPro\Mcp\crystals\` auf, sodass die `crystal_id` auch in späteren Sitzungen funktioniert, selbst wenn die Datei verschoben wurde. Bitten Sie den Assistenten, sie aufzulisten (`list_imported_crystals`) oder einen Kristall zu vergessen (`forget_imported_crystal`); wenn Sie den Ordner löschen, werden alle vergessen.

Ergebnisse aus Ihren eigenen Dateien sind **privat**: ReciPro speichert sie auf Ihrem Computer und gibt dem Assistenten nur zurück, was die Einstellung erlaubt. Die Einstellung ist `return_policy` in `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (legen Sie die Datei an, falls sie fehlt). Der Assistent kann sie nicht ändern.

| `return_policy` | Was der Assistent über Ihre eigenen Kristalle erhält |
|------|--------------|
| `by_origin` (Standard) | Formel, Raumgruppe und Zelle sowie die Bedingungen und Größen der Berechnungen. Keine Atomkoordinaten, Abbildungen, Tabellen oder Intensitäten. Geometrie, die allein durch Zelle und Raumgruppe bestimmt ist (`crystal_geometry` ohne Strukturfaktoren, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` ohne Bild und Intensitäten, `powder_pattern` ohne Intensitäten), wird ebenfalls zurückgegeben. Die Werte von `electron_trajectory`, die nur von Zusammensetzung und Dichte abhängen, werden ebenfalls zurückgegeben. |
| `strict` | Nur die `crystal_id`, die Zahl der Atomlagen, ob Auslenkungsparameter vorhanden sind, und die Codes der Hinweise. |
| `all` | Alles, wie bei den öffentlichen Kristallen. |

```json
{ "return_policy": "strict" }
```

Unabhängig von der Einstellung werden die Dateien jeder Berechnung im unten genannten Ergebnisordner gespeichert, sodass Sie sie selbst öffnen können.

Schlägt eine Berechnung aus Ihrer eigenen Datei fehl, erhält der Assistent nur den Fehlercode (außer bei der Einstellung `all`); die vollständige Meldung steht in `error.json` im Ordner des Auftrags. Kann `settings.json` nicht gelesen werden oder enthält sie einen unbekannten Wert, gilt `strict`.

---

## Wo die Ergebnisse gespeichert werden

Jede Berechnung wird auf Ihrem Rechner gespeichert unter

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| Datei | Inhalt |
|-------|--------|
| `pattern.png` | Beugungsmuster bei der letzten Dicke der Reihe |
| `thickness_curves.png` | Intensitäten gegen die Dicke |
| `reflections.csv` | Jeder Reflex bei jeder Dicke: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, Dicke, Intensität |
| `bright_field.png` | CBED: die 000-Scheibe (Hellfeld) bei jeder Dicke |
| `disks.csv`, `disks.npy` | CBED: über die Scheibe gemittelte Intensitäten aller Scheiben bei allen Dicken; alle Scheibenpixel als NumPy-Array |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png`; `stem.png` für andere Winkel), `components.png` | STEM: das Bild bei jeder Dicke und jedem Defokus, mit einer gemeinsamen Intensitätsskala; Gesamt-, elastischer und TDS-Anteil |
| `haadf.npy` (entsprechend benannt), `series.csv` | STEM: die Bilder als NumPy-Array; Mittelwert, Minimum, Maximum, Kontrast und TDS-Anteil bei jeder Dicke und jedem Defokus |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: die Bilder (wenn Dicke und Defokus variieren: Zeilen Dicken, Spalten Defokuswerte); die Bilder als NumPy-Array [Dicke, Defokus, Zeile, Spalte]; Mittelwert, Minimum, Maximum und Kontrast jedes Bildes |
| `show_*.cif`, `show_*.mcr` | Von `show_result` geschrieben: der Kristall und das Makro, das das Fenster von ReciPro einrichtet |
| `manifest.json` | Protokoll der Berechnung: ReciPro-Version, native Bibliothek, angeforderte und verwendete Bedingungen, Definitionen der Größen und die Hashes der Dateien |

---

## Hinweise

- **Was an die KI gesendet wird**: Die Abbildungen, Zusammenfassungen und Tabellen, die ReciPro zurückgibt, werden an das Modell des Assistenten übergeben, das meist in der Cloud läuft. Was von Ergebnissen aus Ihren eigenen Dateien zurückgegeben wird, hängt von der Datenschutzeinstellung ab (siehe oben).
- **Aktualisierungen**: Der Assistent startet immer die `ReciPro.exe` am registrierten Pfad; nach einer Aktualisierung von ReciPro verwendet die nächste Sitzung die neue Version. Schließen Sie die Sitzung des Assistenten vor der Aktualisierung, da die Datei in Gebrauch sein kann. Wenn Sie den portablen Ordner verschieben, registrieren Sie den neuen Pfad.
- Berechnungen laufen nacheinander mit niedrigerer Prozesspriorität als normal, sodass der Rechner bedienbar bleibt.
- Um die Registrierung zu prüfen, bitten Sie den Assistenten, die Werkzeuge von `recipro` aufzulisten. Wenn er ReciPro nicht starten kann, prüfen Sie zuerst den Pfad; Meldungen von ReciPro erscheinen im MCP-Protokoll des Clients (stderr).

---

## Siehe auch

- [20. Makro](index.md)
- [20.3. Externe Steuerung (Kommandozeile & Named Pipe)](3-external-control.md)
- [7.1. SAED-Simulation](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. CBED-Simulation](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. STEM-Simulation](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Anhang A3.1. Dynamische Berechnung](../appendix/a3-bloch-wave/calculation.md)
