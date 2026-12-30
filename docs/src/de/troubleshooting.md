# Fehlerbehebung

Häufige Probleme und Lösungen. Viele Einträge stammen aus Fragen und Fehlerberichten im [GitHub-Issue-Tracker](https://github.com/seto77/ReciPro/issues).

> **Die meisten Probleme lassen sich einfach durch ein Update auf die [neueste Version](https://github.com/seto77/ReciPro/releases/latest) beheben.**

---

## Start und Programmstart

### Symptom: Der Prozess läuft, aber es erscheint kein Fenster

**Ursache**: Das Fenster hat sich außerhalb des Bildschirms geöffnet, typischerweise nach einem Monitorwechsel oder einer Änderung der Anzeigeskalierung. (Issues [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Lösung**:

1. Öffnen Sie den **Task-Manager**.
2. Suchen Sie **ReciPro** in der Prozessliste.
3. Klicken Sie mit der rechten Maustaste darauf und wählen Sie **Maximieren**.

Das Fenster wird auf Ihren Hauptbildschirm geholt. **Wechseln zu**, **In den Vordergrund** und **Minimieren** helfen *nicht*.

### Symptom: ReciPro startet nicht, stürzt ab oder hängt beim Start

**Ursache**: Meist schlägt die OpenGL-Initialisierung fehl, oder ein Einstellungswert ist beschädigt.

**Lösung** (in dieser Reihenfolge versuchen):

1. **OpenGL deaktivieren**: Halten Sie die **Ctrl**-Taste beim Start von ReciPro gedrückt.
2. **Einstellungen zurücksetzen**: Wenn ReciPro startet, wählen Sie **Optionen ▸ Registrierungseinstellungen beim Beenden zurücksetzen (wirksam nach Neustart)** und starten Sie neu; die registrierten Makros bleiben erhalten. Wenn es nicht startet, löschen Sie im Registrierungs-Editor den Schlüssel `HKEY_CURRENT_USER\Software\Crystallography\ReciPro`. **Dabei werden auch die registrierten Makros gelöscht.**
3. **Saubere Neuinstallation**: Deinstallieren Sie ReciPro, löschen Sie die folgenden Ordner, falls vorhanden (`<user>` ist Ihr Kontoname), und installieren Sie dann neu:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Aktualisieren** Sie auf die neueste Version.

Wenn nichts davon hilft, [öffnen Sie bitte ein Issue](https://github.com/seto77/ReciPro/issues) mit Ihren PC-Details (CPU, GPU, Windows-Version).

---

## OpenGL-Probleme

### Symptom: Schwarzer Bildschirm oder Absturz beim Start

**Ursache**: Inkompatible GPU oder Remotedesktop-Umgebung.

**Lösung**:

- Um OpenGL nur für diesen Start zu deaktivieren, halten Sie beim Start von ReciPro **Ctrl** gedrückt.
- Um es dauerhaft zu deaktivieren, aktivieren Sie **Optionen ▸ Gesamtes OpenGL-Rendering deaktivieren (Neustart erforderlich)** und starten ReciPro neu.

Solange OpenGL deaktiviert ist, sind die Schaltflächen **Struktur-Ansicht** und **Rotations-Geometrie** nicht verfügbar, und die 3D-Achsen des Hauptfensters sowie die 3D-Ansichten der anderen Fenster werden nicht angezeigt.

### Symptom: Integrierte oder ältere GPU (Intel/AMD) rendert nicht

**Lösung**: Aktualisieren Sie ReciPro und Ihre GPU-Treiber auf die neuesten Versionen. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### Symptom: Schlechte Renderqualität

**Lösung**: Aktualisieren Sie Ihre GPU-Treiber. OpenGL 1.3 ist das Minimum; empfohlen wird eine dedizierte GPU mit OpenGL-4.3-Unterstützung (siehe [Systemanforderungen](index.md)).

---

## .NET-Runtime

### Symptom: Anwendung startet nicht

**Ursache**: Die erforderliche **.NET Desktop Runtime 11.0** ist nicht installiert (wenn ReciPro mit dem MSI-Paket installiert wurde). (Issues [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Lösung**: Laden Sie sie herunter und installieren Sie sie von <https://dotnet.microsoft.com/download/dotnet/11.0> (wählen Sie die **Desktop Runtime**, x64 für die meisten PCs).

---

## Installation

### Symptom: Installieren oder Deinstallieren ohne Administratorrechte

**Hinweis**: Administratorrechte sind nicht erforderlich. Verknüpfungen und benutzerspezifische Dateien werden in Ihren eigenen Benutzerordnern abgelegt (z. B. `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` und dem Desktop). (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Anzeige und Layout

### Symptom: Schaltflächen oder Bereiche sind abgeschnitten / verdeckt, oder das Layout wirkt zerstört

**Lösung**: Aktualisieren Sie auf die neueste Version. (Issues [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

Wird ein Fenster auch dort noch fehlerhaft angezeigt, können die folgenden Maßnahmen die verdeckten Steuerelemente sichtbar machen. Melden Sie es bitte unter [Issues](https://github.com/seto77/ReciPro/issues) und geben Sie dabei den Namen des Fensters und Ihre Anzeigeskalierung an.

- Stellen Sie die Windows-**Anzeigeskalierung auf 100 %**.
- **Ändern Sie die Fenstergröße** (z. B. verkleinern Sie das Fenster vertikal).

---

## Dynamische Berechnungen

### Symptom: Sehr langsam oder kein Speicher mehr

**Ursache**: Zu viele Bloch-Wellen oder ein zu großes Bild.

**Lösung**:

- Stellen Sie bei STEM mit **Gemeinsame Matrix** die **Winkelauflösung** auf **Auto** und deaktivieren Sie **EDX-Karten berechnen**, wenn Sie die Karten nicht benötigen. Prüfen Sie außerdem, ob Konvergenzhalbwinkel, Außenwinkel des Detektors und Probendicke nicht größer als nötig sind
- Verringern Sie bei STEM mit **Je Richtung** oder bei HRTEM die Strahlzahl unter **Wellen** (beginnen Sie mit wenigen Strahlen und verwenden Sie die Zahl, ab der sich Bild oder Intensitäten nicht mehr ändern; bei STEM können mehr als 1000 Strahlen erforderlich sein)
- Verringern Sie bei STEM-Simulationen die Pixelzahlen unter **Größe (B×H)**.
- Schließen Sie andere speicherintensive Anwendungen

### Symptom: HAADF-STEM-Bild ist schwarz

**Ursache**: Die atomaren Temperaturfaktoren (B) sind auf null gesetzt.

**Lösung**: Die TDS-Intensität erfordert von null verschiedene Temperaturfaktoren. Geben Sie bekannte Werte ein (z. B. aus der Literatur). Sind die Werte unbekannt, kann für eine Testrechnung B ≈ 0,5 Å² verwendet werden.

---

## Beugungssimulator {#diffraction-simulator}

### Symptom: Das Beugungsmuster ist leer / es wird nichts gezeichnet

**Ursache**: Meist ist die Ansicht zu weit hineingezoomt, oder die Energie der einfallenden Welle liegt außerhalb des Bereichs. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**Lösung**:

- **Klicken Sie mit der rechten Maustaste** in den Hauptzeichenbereich oder drehen Sie das Mausrad zu sich hin, um herauszuzoomen (siehe [21. Tastatur- & Maus-Kurzbefehle](21-shortcuts.md)).
- Prüfen Sie die Energie der einfallenden Welle im Bereich **Wellenquelle** rechts: Röntgen ≈ 1–100 keV, Elektron ≈ 10–1000 keV sind angemessen.

---

## Datei-Ein-/Ausgabe

### Symptom: CIF-Datei lädt nicht

**Lösung**:

- Prüfen Sie, ob die CIF-Datei wohlgeformt ist (einige nicht standardmäßige CIF-Erweiterungen werden möglicherweise nicht unterstützt)
- Versuchen Sie, die Datei per Drag & Drop auf den Bereich **Kristallinformation** zu ziehen

### Symptom: dm3/dm4-Datei lädt nicht, oder "unable to cast … 'System.Single' to 'System.Double'"

**Lösung**: Aktualisieren Sie auf die neueste Version. Lässt sich eine Datei weiterhin nicht laden, [senden Sie sie bitte ein](https://github.com/seto77/ReciPro/issues), damit Unterstützung dafür ergänzt werden kann. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### Symptom: dm3/dm4-Datei zeigt falschen Maßstab

**Lösung**: ReciPro liest die Kalibrierung aus den eingebetteten Metadaten. Überprüfen Sie sie in Digital Micrograph; ist sie falsch, setzen Sie die Pixelgröße und bei Bedarf die Kameralänge im Optik-Bereich manuell.

---

## Häufig gestellte Fragen

### Gibt es eine Mac- (oder Linux-)Version? {#mac-linux}

Es gibt keine offizielle Mac- oder Linux-Version. ReciPro hängt von der **.NET Desktop Runtime** ab, die derzeit nur unter Windows läuft. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

Als inoffizieller Weg wurde gemeldet, dass das **win-x64 Portable ZIP** ([Releases-Seite](https://github.com/seto77/ReciPro/releases/latest)) unter macOS (Apple Silicon) mit dem Wine-Wrapper **Sikarugir** in Kombination mit dem OpenGL-Treiber **Mesa3D** läuft – ohne Windows-Lizenz oder virtuelle Maschine. Eine von einem Nutzer veröffentlichte Anleitung ist unter <https://github.com/Ryo-fkushima/ReciPro_macOS_memo> verfügbar. Diese Konfiguration ist nicht offiziell unterstützt oder vollständig verifiziert.

**Behebung der fehlerhaften Zeichen (Å, hochgestellte Zeichen, Pfeile):** Die Windows-Schriftarten, die ReciPro normalerweise verwendet, fehlen in der Wine-Umgebung. Sobald die folgenden Schriftarten installiert sind, verwendet ReciPro sie automatisch.

1. Laden Sie **DejaVu Sans** / **DejaVu Serif** und, für die japanische Oberfläche, **Noto Sans CJK JP** (oder **Noto Sans JP**) herunter.
2. Kopieren Sie die `.ttf`/`.otf`-Dateien in den Schriftartenordner des Wine-Prefix (`…/drive_c/windows/Fonts/` innerhalb des Sikarugir-Wrappers) und starten Sie ReciPro dann neu. (`winetricks` kann einige davon ebenfalls installieren.)

**Einschränkungen und Ausblick:**

- Das **win-arm64**-ZIP läuft auf Macs **nicht**, auch nicht auf Apple Silicon: Die heutigen macOS-Wine-Builds führen x86_64-Windows-Binärdateien über Rosetta 2 aus.
- Apple stellt Rosetta 2 schrittweise ein. macOS 27 (Herbst 2026) ist als letzte Version mit voller Rosetta-2-Unterstützung angekündigt, sodass dieser Weg voraussichtlich ab macOS 28 (Herbst 2027) nicht mehr funktioniert.

### Läuft ReciPro unter Windows on ARM (ARM64)? {#windows-on-arm}

Ja – es gibt zwei Wege:

- **Natives ARM64-Paket (experimentell, empfohlen)**: Das Portable-Paket `ReciPro-v.X_arm64.zip` wird auf der [Releases-Seite](https://github.com/seto77/ReciPro/releases/latest) veröffentlicht. Entpacken Sie es in einen für den Benutzer beschreibbaren Ordner und führen Sie `ReciPro.exe` aus (die .NET-Runtime ist enthalten). Wenn Windows das heruntergeladene ZIP blockiert, klicken Sie mit der rechten Maustaste darauf → **Eigenschaften** → setzen Sie das Häkchen bei **Zulassen** → **OK**, *bevor* Sie entpacken (oder führen Sie `Unblock-File .\ReciPro-*arm64.zip` in PowerShell aus). Details stehen in der mitgelieferten `README-PORTABLE.txt`.
- **x64-Paket unter Emulation**: Das reguläre MSI-Paket (erfordert die .NET Desktop Runtime für x64) und das win-x64 Portable ZIP (Runtime enthalten) laufen ebenfalls. Aufwendige Berechnungen laufen langsamer als mit dem nativen Build. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

Hinweise zum nativen ARM64-Paket:

- In repräsentativen Validierungsfällen stimmten die dynamischen Berechnungen innerhalb der Gleitkomma-Toleranz mit dem x64-Build überein.
- 3D-Ansichten sind merklich langsamer als auf einem PC mit nativem OpenGL-Treiber, weil Windows on ARM OpenGL nur über eine Direct3D-12-Übersetzungsschicht bereitstellt. Belassen Sie in der Strukturansicht den **Transparenzmodus** auf der Standardeinstellung **Approximate (Z depth sorting, OpenGL 4.1+)**; **High quality (per-pixel linked list, OpenGL 4.3+)** ist besonders langsam.
- Falls 3D-Ansichten nicht starten, installieren Sie das "OpenCL, OpenGL, and Vulkan Compatibility Pack" aus dem Microsoft Store.

---

## Fehler melden

Bitte melden Sie Probleme unter <https://github.com/seto77/ReciPro/issues> mit der ReciPro-Versionsnummer, den Schritten zur Reproduktion des Problems sowie etwaigen Fehlermeldungen oder Screenshots.
