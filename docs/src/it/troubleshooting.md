# Risoluzione dei problemi

Problemi comuni e soluzioni. Molte delle voci provengono da domande e segnalazioni di bug sul [tracker delle issue di GitHub](https://github.com/seto77/ReciPro/issues).

> **La maggior parte dei problemi si risolve semplicemente aggiornando alla [versione più recente](https://github.com/seto77/ReciPro/releases/latest).**

---

## Avvio e lancio

### Sintomo: il processo è in esecuzione ma non compare alcuna finestra

**Causa**: la finestra si è aperta fuori dallo schermo, tipicamente dopo aver cambiato monitor o la scalatura dello schermo. (Issue [#50](https://github.com/seto77/ReciPro/issues/50), [#53](https://github.com/seto77/ReciPro/issues/53), [#55](https://github.com/seto77/ReciPro/issues/55))

**Soluzione**:

1. Aprire **Gestione attività**.
2. Trovare **ReciPro** nell'elenco dei processi.
3. Fare clic destro su di esso e scegliere **Ingrandisci**.

La finestra verrà riportata sullo schermo principale. **Passa a**, **Porta in primo piano** e **Riduci a icona** *non* aiutano.

### Sintomo: ReciPro non si avvia, si blocca o si arresta in modo anomalo all'avvio

**Causa**: nella maggior parte dei casi l'inizializzazione di OpenGL fallisce, oppure un valore delle impostazioni è danneggiato.

**Soluzione** (provare in ordine):

1. **Disabilitare OpenGL**: tenere premuto il tasto **Ctrl** durante l'avvio di ReciPro.
2. **Reimpostare le impostazioni**: se ReciPro si avvia, scegliere **Opzioni ▸ Reimposta le impostazioni del registro all'uscita (attivo dopo il riavvio)** e riavviare; le macro registrate vengono mantenute. Se non si avvia, eliminare la chiave `HKEY_CURRENT_USER\Software\Crystallography\ReciPro` nell'editor del registro. **In questo modo si eliminano anche le macro registrate.**
3. **Reinstallazione pulita**: disinstallare ReciPro, eliminare le cartelle seguenti se presenti (`<user>` è il nome del proprio account), poi reinstallare:
    - `C:\Users\<user>\AppData\Local\Crystallography Software\ReciPro`
    - `C:\Users\<user>\AppData\Roaming\ReciPro\ReciPro`
4. **Aggiornare** alla versione più recente.

Se nessuno di questi rimedi aiuta, si prega di [aprire una issue](https://github.com/seto77/ReciPro/issues) indicando i dettagli del proprio PC (CPU, GPU, versione di Windows).

---

## Problemi con OpenGL

### Sintomo: schermo nero o arresto anomalo all'avvio

**Causa**: GPU incompatibile o ambiente di desktop remoto.

**Soluzione**:

- Per disattivare OpenGL solo per questo avvio, tenere premuto **Ctrl** all'avvio di ReciPro.
- Per disattivarlo in modo permanente, selezionare **Opzioni ▸ Disabilita tutto il rendering OpenGL (richiede il riavvio)** e riavviare ReciPro.

Finché OpenGL è disattivato, i pulsanti **Visualizzatore struttura** e **Geometria di rotazione** non sono disponibili, e gli assi 3D della finestra principale e le viste 3D delle altre finestre non sono mostrati.

### Sintomo: una GPU integrata o più vecchia (Intel/AMD) non riesce a eseguire il rendering

**Soluzione**: aggiornare ReciPro e i driver della GPU alle versioni più recenti. (Issue [#2](https://github.com/seto77/ReciPro/issues/2))

### Sintomo: qualità di rendering scadente

**Soluzione**: aggiornare i driver della GPU. Il requisito minimo è OpenGL 1.3; si raccomanda una GPU dedicata con supporto OpenGL 4.3 (vedere [Requisiti di sistema](index.md)).

---

## .NET Runtime

### Sintomo: l'applicazione non si avvia

**Causa**: il **.NET Desktop Runtime 11.0** richiesto non è installato (quando ReciPro è stato installato con l'MSI). (Issue [#43](https://github.com/seto77/ReciPro/issues/43), [#49](https://github.com/seto77/ReciPro/issues/49))

**Soluzione**: scaricarlo e installarlo da <https://dotnet.microsoft.com/download/dotnet/11.0> (scegliere il **Desktop Runtime**, x64 per la maggior parte dei PC).

---

## Installazione

### Sintomo: installazione o disinstallazione senza diritti di amministratore

**Nota**: i diritti di amministratore non sono richiesti. I collegamenti e i file specifici dell'utente vengono collocati nelle proprie cartelle utente (ad es. `%AppData%\Microsoft\Windows\Start Menu\Programs\Crystallography Software\` e il Desktop). (Issue [#38](https://github.com/seto77/ReciPro/issues/38))

---

## Visualizzazione e layout

### Sintomo: pulsanti o pannelli sono tagliati / nascosti, oppure il layout appare rovinato

**Soluzione**: aggiornare alla versione più recente. (Issue [#56](https://github.com/seto77/ReciPro/issues/56), [#59](https://github.com/seto77/ReciPro/issues/59))

Se una finestra appare ancora rovinata, i rimedi seguenti possono far comparire i controlli nascosti. Segnalare il problema nelle [Issues](https://github.com/seto77/ReciPro/issues), indicando il nome della finestra e la scalatura dello schermo.

- Impostare la **scalatura dello schermo di Windows al 100%**.
- **Ridimensionare la finestra** (ad es. restringendola verticalmente).

---

## Calcoli dinamici

### Sintomo: molto lento o memoria esaurita

**Causa**: troppe onde di Bloch o un'immagine troppo grande.

**Soluzione**:

- Per lo STEM con **Matrice comune**, impostare **Risoluzione angolare** su **Auto** e deselezionare **Calcola le mappe EDX** se le mappe non servono. Controllare inoltre che il semiangolo di convergenza, l'angolo esterno del rivelatore e lo spessore del campione non siano maggiori del necessario
- Per lo STEM con **Per direzione** o per l'HRTEM, ridurre **Onde** (iniziare con pochi fasci e usare il numero oltre il quale l'immagine o le intensità non cambiano più; per lo STEM possono servire più di 1000 fasci)
- Per le simulazioni STEM ridurre il numero di pixel in **Dimensione (L×A)**.
- Chiudere altre applicazioni che consumano molta memoria

### Sintomo: l'immagine HAADF-STEM è nera

**Causa**: i fattori di temperatura atomici (B) sono impostati a zero.

**Soluzione**: l'intensità TDS richiede fattori di temperatura non nulli. Inserire valori noti (ad es. dalla letteratura). Se i valori non sono noti, per un calcolo di prova si può usare B ≈ 0.5 Å².

---

## Simulatore di diffrazione {#diffraction-simulator}

### Sintomo: la figura di diffrazione è vuota / non viene disegnato nulla

**Causa**: di solito la vista è ingrandita troppo, oppure l'energia dell'onda incidente è fuori intervallo. (Issue [#3](https://github.com/seto77/ReciPro/issues/3))

**Soluzione**:

- **Fare clic con il pulsante destro** nell'area di disegno principale, oppure ruotare la rotellina del mouse verso di sé, per ridurre lo zoom (vedere [21. Scorciatoie da tastiera e mouse](21-shortcuts.md)).
- Controllare l'energia dell'onda incidente nel pannello **Sorgente d'onda** a destra: raggi X ≈ 1–100 keV, elettroni ≈ 10–1000 keV sono valori appropriati.

---

## Input/output di file

### Sintomo: il file CIF non si carica

**Soluzione**:

- Verificare che il file CIF sia ben formato (alcune estensioni CIF non standard potrebbero non essere supportate)
- Provare a trascinare e rilasciare il file sull'area **Informazioni sul cristallo**

### Sintomo: il file dm3/dm4 non si carica, oppure "unable to cast … 'System.Single' to 'System.Double'"

**Soluzione**: aggiornare alla versione più recente. Se un file continua a non caricarsi, si prega di [inviarlo](https://github.com/seto77/ReciPro/issues) in modo che il supporto possa essere aggiunto. (Issue [#15](https://github.com/seto77/ReciPro/issues/15))

### Sintomo: il file dm3/dm4 mostra una scala errata

**Soluzione**: ReciPro legge la calibrazione dai metadati incorporati. Verificarla in Digital Micrograph; se è errata, impostare manualmente nel pannello Ottica la dimensione dei pixel e, se necessario, la lunghezza di camera.

---

## Domande frequenti

### Esiste una versione per Mac (o Linux)? {#mac-linux}

Non esiste una versione ufficiale per Mac o Linux. ReciPro dipende dal **.NET Desktop Runtime**, che attualmente gira solo su Windows. (Issue [#12](https://github.com/seto77/ReciPro/issues/12))

Come percorso non ufficiale, è stato segnalato che lo ZIP **win-x64 portable** ([pagina dei rilasci](https://github.com/seto77/ReciPro/releases/latest)) gira su macOS (Apple Silicon) utilizzando il wrapper Wine **Sikarugir** combinato con il driver OpenGL **Mesa3D** — senza necessità di licenza Windows o macchina virtuale. Una guida pubblicata da un utente è disponibile all'indirizzo <https://github.com/Ryo-fkushima/ReciPro_macOS_memo>. Questa configurazione non è ufficialmente supportata né completamente verificata.

**Correzione dei simboli corrotti (Å, apici, frecce):** i font Windows che ReciPro normalmente utilizza mancano nell'ambiente Wine. Una volta installati i font seguenti, ReciPro li usa automaticamente.

1. Scaricare **DejaVu Sans** / **DejaVu Serif** e, per l'interfaccia giapponese, **Noto Sans CJK JP** (oppure **Noto Sans JP**).
2. Copiare i file `.ttf`/`.otf` nella cartella dei font del prefix di Wine (`…/drive_c/windows/Fonts/` all'interno del wrapper Sikarugir), poi riavviare ReciPro. (Anche `winetricks` può installarne alcuni.)

**Limitazioni e prospettive:**

- Lo ZIP **win-arm64** **non** gira sui Mac, nemmeno su Apple Silicon: le build Wine per macOS odierne eseguono i binari Windows x86_64 tramite Rosetta 2.
- Apple sta eliminando gradualmente Rosetta 2. macOS 27 (autunno 2026) è annunciato come l'ultima versione con pieno supporto a Rosetta 2, quindi si prevede che questo percorso smetterà di funzionare a partire da macOS 28 (autunno 2027).

### ReciPro gira su Windows on ARM (ARM64)? {#windows-on-arm}

Sì — ci sono due percorsi:

- **Pacchetto ARM64 nativo (sperimentale, consigliato)**: il pacchetto portable `ReciPro-v.X_arm64.zip` è pubblicato nella [pagina dei rilasci](https://github.com/seto77/ReciPro/releases/latest). Estrarlo in una cartella scrivibile dall'utente ed eseguire `ReciPro.exe` (il .NET Runtime è incluso). Se Windows blocca lo ZIP scaricato, fare clic destro su di esso → **Proprietà** → selezionare **Sblocca** → **OK** *prima* di estrarre (oppure eseguire `Unblock-File .\ReciPro-*arm64.zip` in PowerShell). I dettagli sono nel file `README-PORTABLE.txt` incluso.
- **Pacchetto x64 in emulazione**: girano anche il normale programma di installazione MSI (richiede il .NET Desktop Runtime x64) e lo ZIP portable win-x64 (runtime incluso). I calcoli pesanti sono più lenti rispetto alla build nativa. (Issue [#47](https://github.com/seto77/ReciPro/issues/47))

Note sul pacchetto ARM64 nativo:

- In casi di validazione rappresentativi i calcoli dinamici hanno coinciso con la build x64 entro la tolleranza in virgola mobile.
- Le viste 3D sono notevolmente più lente rispetto a un PC con un driver OpenGL nativo, perché Windows on ARM fornisce OpenGL solo tramite un livello di traduzione Direct3D 12. Nel Visualizzatore struttura, lasciare **Modalità trasparenza** sull'opzione predefinita **Approssimata (Z depth sorting, OpenGL 4.1+)**; **Alta qualità (per-pixel linked list, OpenGL 4.3+)** è particolarmente lenta.
- Se le viste 3D non si avviano, installare "OpenCL, OpenGL, and Vulkan Compatibility Pack" dal Microsoft Store.

---

## Segnalazione di bug

Segnalare i problemi su <https://github.com/seto77/ReciPro/issues>, indicando il numero di versione di ReciPro, i passaggi per riprodurre il problema ed eventuali messaggi di errore o screenshot.
