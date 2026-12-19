---
title: Calcoli da assistenti IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->

# Calcoli da assistenti IA (MCP) — Anteprima

`ReciPro.exe --mcp` avvia ReciPro come **server MCP** (Model Context Protocol, lo standard aperto con cui gli assistenti IA richiamano strumenti esterni). Una volta registrato, un assistente come **Claude Code**, **Claude Desktop** o **Codex** può eseguire i calcoli di ReciPro al posto tuo e mostrare i risultati nella chat.

- Non serve tenere aperta la finestra di ReciPro. L'assistente avvia un proprio processo ReciPro (senza finestra) e lo chiude a fine sessione.
- Questa è un'**anteprima**. Comprende le strutture cristalline e la loro geometria, l'indicizzazione di figure a spot, gli angoli di un portacampioni a doppia inclinazione, la diffrazione da polveri e i calcoli **SAED, CBED, STEM (BF, ABF, ADF) e HRTEM** (metodo delle onde di Bloch), per i cristalli del database **AMCSD** incluso (circa 22 000 record) e per **i vostri file CIF**. Gli strumenti sono elencati nella tabella qui sotto.

---

## Esempio

Chiedi all'assistente con parole normali, per esempio:

> Mostra la figura SAED dinamica del quarzo lungo [0001] a 200 kV e come cambiano le intensità con lo spessore da 10 a 200 nm.

L'assistente trova il cristallo, avvia il calcolo, ne attende la fine e mostra due figure e un riepilogo. Il calcolo in sé dura circa un secondo.

![Figura SAED del quarzo lungo [0001]](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensità in funzione dello spessore](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

- Le riflessioni le cui intensità coincidono a ogni spessore (equivalenti per simmetria) sono disegnate come un'unica curva; l'etichetta indica quante la condividono (ad es. ×6).
- L'intensità è |ψg|² sulla faccia d'uscita per un'onda incidente di ampiezza unitaria. Non è normalizzata per spessore.
- L'assistente riferisce anche le **note (notes)**: quale record e quali condizioni sono stati usati e quali valori predefiniti sono stati completati. Per il quarzo, ad esempio, si usa la forma destrorsa a meno che tu non chieda il quarzo sinistrorso.

---

## Registrare ReciPro presso un assistente

### Registrazione dalla finestra

Chiudi l’assistente. In ReciPro apri **Opzioni → Integrazione IA (MCP)…** oppure esegui `ReciPro.exe --mcp-setup`. Scegli **Registra**, verifica i percorsi e fai clic su **Applica**. Riavvia l’assistente. Se sposti ReciPro, scegli **Aggiorna**. Per annullare una registrazione senza impostazioni aggiuntive, scegli **Rimuovi**.

### Registrazione manuale

Registra una volta il percorso di `ReciPro.exe` con l'argomento `--mcp`. Con il programma di installazione (MSI) il percorso è

```
%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe
```

Con lo ZIP portatile, usa la cartella in cui l'hai estratto. Se la cartella si trova in OneDrive (ad esempio sul Desktop), fai clic destro su di essa e scegli **Conserva sempre su questo dispositivo**. Altrimenti il database dei cristalli incluso può restare solo online e la prima ricerca di un cristallo può attendere il download o non riuscire.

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

Apri **Settings → Developer → Edit Config** e aggiungi ReciPro in `mcpServers` di `claude_desktop_config.json` (sostituisci `<you>` con il tuo nome utente; in JSON le barre rovesciate vanno raddoppiate). Riavvia Claude Desktop.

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

Gli altri client MCP funzionano allo stesso modo: il comando è `ReciPro.exe` e l'unico argomento è `--mcp` (trasporto stdio).

---

## Che cosa può richiamare l'assistente

| Strumento | Che cosa fa |
|-----------|-------------|
| `resolve_crystal` | Trova un cristallo e restituisce un `crystal_id`: i cristalli standard per nome (inglese o giapponese, ad es. "quartz", "石英") e l'intero database AMCSD incluso (circa 22 000 record) per nome inglese del minerale ("corundum"), formula chimica ("Mg2SiO4") o numero di record ("amcsd:0000501"). |
| `search_crystals` | Conta ed elenca i record del database AMCSD incluso che soddisfano le condizioni date: elementi della formula chimica (tutti, almeno uno, nessuno, solo questi), parte del nome del minerale, gruppo spaziale o sistema cristallino, temperatura e pressione dello studio, e un gruppo determinato dalle coordinate atomiche (CO₃, NO₃, BO₃, BO₄, SiO₄, GeO₄, PO₄, AsO₄, VO₄, SO₄, SeO₄, CrO₄, MoO₄, WO₄, oppure un atomo centrale con un dato numero di vicini entro una distanza). Per un gruppo predefinito si può anche chiedere se è isolato o condivide ossigeno con altri (ad es. PO₄ rispetto a P₂O₇) e, per SiO₄, la classe del silicato (nesosilicato, sorosilicato, ciclosilicato, inosilicato, fillosilicato, tettosilicato) dalla topologia della rete di Si e Al tetraedrico (o di solo Si); questa classe geometrica può differire dalle classificazioni consuete come quella di Strunz. Si può anche filtrare per parole del riferimento (autori, rivista, titolo), anno di pubblicazione, numero di elementi, parametri di cella (con una tolleranza, eventualmente in qualsiasi ordine degli assi) e densità, e per distanze interplanari (valori d) confrontate con le righe forti memorizzate (prima le corrispondenze migliori); `one_per_name` tiene un record per nome. Restituisce il numero di record e di nomi distinti (non il numero di specie minerali), ad es. per «quanti carbonati ci sono nel database?»; con `limit` = 0 solo i conteggi. Per i calcoli passare un record a `resolve_crystal`. Risponde nella stessa chiamata; la prima ricerca con un gruppo richiede alcuni secondi. |
| `import_input` | Legge una struttura cristallina da un file CIF sul computer (percorso completo) e restituisce un `crystal_id` per gli altri strumenti. Ciò che restituisce sul cristallo dipende dall'impostazione di riservatezza qui sotto. |
| `list_imported_crystals` | Elenca i cristalli letti dai propri file, anche in sessioni precedenti, con i loro `crystal_id` (ciò che mostra segue l'impostazione di riservatezza qui sotto). |
| `forget_imported_crystal` | Cancella la copia di uno di questi cristalli che ReciPro conserva per le sessioni successive. I risultati già calcolati restano. |
| `crystal_structure` | Restituisce la cella elementare, il gruppo spaziale e i siti atomici (coordinate, occupazione, lettera di Wyckoff, simmetria di sito, parametri di spostamento) e salva la struttura in un file CIF. |
| `crystal_geometry` | Per piani (hkl) e direzioni [uvw]: distanze interplanari, angoli di Bragg, riflessi proibiti, piani e direzioni equivalenti, fattori di struttura (elettroni e raggi X), gli angoli tra loro e gli assi di zona. I cristalli descritti in assi esagonali (a = b, γ = 120°) accettano anche quattro indici. Risponde subito. |
| `index_spot_pattern` | Indicizza un pattern di spot misurato e ordina le fasi candidate: dalle distanze interplanari di due spot e dall'angolo tra loro, restituisce per ogni cristallo gli assi di zona e gli indici candidati con un punteggio, e ordina i cristalli per accordo geometrico. Risponde subito. |
| `holder_tilt` | Guida per il portacampioni a doppia inclinazione: da due spot del pattern attuale con indici noti e le loro direzioni sullo schermo (o dalla matrice di rotazione di `simulate_saed`) e dalle inclinazioni attuali, restituisce i Tilt X e Tilt Y che portano un asse di zona obiettivo (e i suoi assi equivalenti) lungo il fascio, ciascuno con fino a due riflessi di controllo e la posizione attesa, per confermare l'arrivo; senza obiettivi, gli assi di zona a basso indice raggiungibili, il più vicino per primo. Le impostazioni seguono la finestra Simulazione del portacampioni TEM. Risponde subito. |
| `powder_pattern` | Picchi di diffrazione da polveri (policristallo) per raggi X (una riga caratteristica come CuKa1, un'energia o una lunghezza d'onda), neutroni o elettroni: distanza interplanare, 2θ, intensità relativa, molteplicità e i riflessi di ciascun picco, in un intervallo di 2θ o di d. Intensità cinematiche con il fattore di Lorentz-polarizzazione e la dispersione anomala per i raggi X. Per i cristalli da file dell'utente, solo posizioni, indici e molteplicità, a meno che non sia permesso tutto. Risponde subito. |
| `stereonet` | Proiezione stereografica (reticolo stereografico). Proietta i poli dei piani (hkl) e le direzioni [uvw] su un reticolo di Wulff (conforme, predefinito) o di Schmidt (equivalente) e restituisce figura e coordinate. Si scelgono il centro (una direzione o una normale di piano; predefinito [001]) e l'alto (predefinito: l'asse c proiettato sulla figura, o l'asse b se il centro è lungo c). Può aggiungere piani e direzioni equivalenti, disegnare tutti i piani (o le direzioni) fino a un limite di indice come proiezione standard, disegnare cerchi di zona (su cui giacciono i piani della zona) e tracce di piani, e mostrare i poli dell'emisfero opposto (simboli vuoti). Restituisce anche gli angoli tra i poli richiesti. I cristalli esagonali usano e mostrano la notazione a quattro indici. Risponde subito. |
| `kikuchi_map` | Mappa di Kikuchi attorno a un asse di zona. Disegna le bande di Kikuchi (coppie di linee ±g, larghe 2θ_B) e gli assi di zona vicini in vista gnomonica (le tracce dei piani sono rette, i bordi delle bande curvi) fino a 40° dal centro al punto medio di ogni lato, e restituisce la figura, la geometria di bande e assi di zona e la matrice di rotazione accettata da `holder_tilt`. Per ogni asse di zona dà l'angolo e la direzione dal centro e, se condivide un piano con il centro, la banda lungo cui inclinare. Le bande sono scelte con il fattore di struttura cinematico (o solo con reticolo e gruppo spaziale); il contrasto chiaro-scuro delle bande reali (dinamico) non è calcolato. I cristalli esagonali usano la notazione a quattro indici. Risponde subito. |
| `electron_trajectory` | Traiettorie degli elettroni in un SEM (Monte Carlo, lo stesso modello della finestra delle traiettorie degli elettroni). Invia elettroni (predefinito 5.000) in un campione piano e spesso con la composizione e la densità del cristallo, a 5–30 kV (predefinito 20) e con un'inclinazione di 0–80° (predefinito 0), e restituisce la profondità di penetrazione (punto più profondo di ogni elettrone), la profondità e l'estensione laterale della perdita di energia (il volume di interazione) e gli elettroni retrodiffusi (coefficiente con intervallo al 95 %, energie, profondità raggiunta), ciascuno ai punti del 50, 90 e 95 %, con una figura delle traiettorie e la portata di Kanaya–Okayama per confronto. Campionamento casuale: i valori variano leggermente da un'esecuzione all'altra. Risponde subito (circa un secondo). |
| `simulate_saed` | Avvia un calcolo SAED dinamico: asse di zona (tre o quattro indici, ad es. [0001]), tensione di accelerazione (predefinita 200 kV), numero di fasci (predefinito 240) e uno spessore o una serie (inizio, fine, passo; fino a 1001 punti). Con `model` = `kinematical` fornisce invece il quadrato dei fattori di struttura delle riflessioni della zona di Laue di ordine zero (senza dipendenza dallo spessore). |
| `simulate_cbed` | Avvia un calcolo CBED dinamico (metodo delle onde di Bloch, una soluzione per direzione incidente): asse di zona, tensione di accelerazione, semiangolo di convergenza (predefinito 6 mrad), passo angolare dei pixel del disco (predefinito 0,1 mrad), numero di fasci (predefinito 64) e uno spessore o una serie (fino a 41 punti). Restituisce la figura, il disco 000 a ogni spessore e tutti i dischi in forma numerica. |
| `simulate_stem` | Avvia un calcolo di immagine STEM (metodo delle onde di Bloch, diffusione elastica più diffusione diffusa termica) con un rivelatore BF, ABF, LAADF o HAADF (`detector`: 0–5, 12–24, 26–60, 80–250 mrad) o con angoli qualsiasi (`detector_mrad`). Spessore e defocus possono essere ciascuno una serie, così una mappa spessore–defocus è un solo calcolo; si possono indicare Cs, Cc con la dispersione di energia e la dimensione della sorgente. I valori predefiniti formano un preset con nome (stem-261219): HAADF, convergenza 25 mrad, sonda corretta ideale, 20 nm e un campo di 2 nm a 0,01 nm per pixel. L'intensità è la frazione di elettroni incidenti che raggiunge il rivelatore; per BF e ABF è dato anche il valore senza campione (vuoto). I record senza parametri di spostamento sono rifiutati quando tutto il rivelatore è fuori dal cono della sonda (LAADF e HAADF con la convergenza predefinita); altrimenti sono calcolati come reticolo statico, con una nota. `method` sceglie il [metodo di calcolo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods): `auto` (predefinito), `shared_matrix` (con `elastic_limit_mrad`, fino a 250, e `holz_layers`) o `per_direction` (con `beams`, predefinito 80). |
| `simulate_hrtem` | Avvia un calcolo di immagine HRTEM (onda d'uscita con il metodo delle onde di Bloch, poi la lente obiettivo: aberrazione sferica, defocalizzazione, diaframma obiettivo e coerenza parziale; lo stesso calcolo della finestra HRTEM). I valori predefiniti formano un preset con nome (hrtem-261211, basato sui valori ottici predefiniti della finestra): Cs 1 mm, Cc 1,4 mm, dispersione in energia 0,8 eV, diaframma obiettivo 12 mrad, defocalizzazione di Scherzer, 80 fasci, 20 nm e un campo di 2 nm a 0,01 nm per pixel. Spessore e defocalizzazione sono ciascuno un valore o una serie, quindi una mappa spessore-defocalizzazione (fino a 64 immagini) è una sola chiamata. Restituisce anche la defocalizzazione di Scherzer, la risoluzione puntuale e il limite di informazione. L'intensità è relativa al fascio incidente (1). |
| `job_status` | Riporta l'avanzamento di un calcolo. |
| `job_list` | Elenca i calcoli conservati su questo computer, dal più recente, compresi quelli delle sessioni precedenti, oppure solo quelli in coda o in corso. Per la pagina successiva, imposta `offset` sul numero di calcoli già visualizzati. |
| `job_cancel` | Annulla un calcolo. |
| `job_result` | Restituisce le figure, il riepilogo e la tabella di un calcolo concluso. |
| `show_result` | Apre un calcolo terminato (SAED, CBED, STEM, HRTEM) in una finestra di ReciPro con il suo cristallo, orientamento e condizioni, per esaminarlo e continuare lì. L'HRTEM viene calcolato subito; l'STEM attende che si prema Simulate; per il CBED vengono riportati solo il cristallo e l'orientamento. Le impostazioni che il calcolo non fissa mantengono gli ultimi valori usati; se la finestra non può accettare esattamente un valore, lo segnala. |

Conservare il `job_id`. I calcoli in coda e in corso proseguono in un processo separato dopo una normale disconnessione. Alla riconnessione con la stessa cartella dei risultati, usare lo stesso ID con `job_status`, `job_cancel` o `job_result`. A ogni richiesta si applica la `return_policy` corrente. Se il client termina anche il processo di calcolo o il computer si riavvia, ripetere il calcolo. Se non si ha più l'ID, chiedere all'assistente l'elenco dei calcoli (`job_list`). SAED e HRTEM vengono eseguiti in una coda, CBED e STEM in un'altra, un calcolo alla volta in ciascuna: un lungo calcolo STEM non ritarda quindi un pattern SAED. Un calcolo in coda indica quale calcolo sta aspettando, e quest'ultimo può essere annullato.

**Cristalli**: i cristalli standard quarzo (destrorso per impostazione predefinita; sinistrorso su richiesta) e silicio, e ogni record del database AMCSD incluso. Quando una fase ha molti record, ReciPro ne consiglia uno (una struttura misurata vicina alle condizioni ambiente, o alla temperatura o pressione indicate, con parametri di spostamento) ed elenca gli altri; una formula con più fasi, come SiO2, fornisce un candidato per fase tra cui scegliere. Ogni risposta riporta il record (numero AMCSD), il riferimento bibliografico e le condizioni. Se un record non ha parametri di spostamento (fattori di Debye–Waller), viene segnalato che si usa B = 0. I cristalli propri si leggono da file CIF con `import_input` (vedi sotto).

Un input errato non viene indovinato: un asse di zona non valido, un piano «verso l'alto» non appartenente alla zona o una serie di spessori il cui passo non divide l'intervallo tornano come errore con il campo e un suggerimento, e l'assistente può correggerli.

---

## Cristalli propri (CIF) e riservatezza

Indicate all'assistente il percorso completo di un file CIF, per esempio:

> Leggi C:\Users\me\Desktop\sample.cif e mostra la sua figura SAED lungo [110].

`import_input` legge il file e restituisce un `crystal_id` accettato da ogni calcolo. I percorsi di rete non vengono letti. Se il file ha più blocchi di dati, si usa quello con la cella e i siti atomici, oppure indicate quale. Le cariche dei tipi atomici (come Fe3+) non vengono usate: ogni atomo è calcolato come neutro.

ReciPro conserva una copia del blocco di dati letto in `%LOCALAPPDATA%\ReciPro\Mcp\crystals\`, così il `crystal_id` funziona anche nelle sessioni successive, anche dopo lo spostamento del file. Chiedete all'assistente di elencarli (`list_imported_crystals`) o di dimenticarne uno (`forget_imported_crystal`); cancellando la cartella si dimenticano tutti.

I risultati calcolati dai propri file sono **privati**: ReciPro li salva sul computer e restituisce all'assistente solo ciò che l'impostazione consente. L'impostazione è `return_policy` in `%LOCALAPPDATA%\ReciPro\Mcp\settings.json` (create il file se non esiste). L'assistente non può modificarla.

| `return_policy` | Che cosa riceve l'assistente sui vostri cristalli |
|------|--------------|
| `by_origin` (predefinito) | Formula, gruppo spaziale e cella, e le condizioni e dimensioni dei calcoli. Non le coordinate atomiche, le figure, le tabelle o le intensità. Viene restituita anche la geometria fissata da cella e gruppo spaziale (`crystal_geometry` senza fattori di struttura, `index_spot_pattern`, `holder_tilt`, `stereonet`, `kikuchi_map` senza figura né intensità, `powder_pattern` senza intensità). Vengono restituiti anche i valori di `electron_trajectory`, che dipendono solo da composizione e densità. |
| `strict` | Solo il `crystal_id`, il numero di siti atomici, la presenza di parametri di spostamento e i codici delle note. |
| `all` | Tutto, come per i cristalli pubblici. |

```json
{ "return_policy": "strict" }
```

Con qualsiasi impostazione, i file di ogni calcolo sono salvati nella cartella dei risultati qui sotto, così potete aprirli voi stessi.

Se un calcolo dal vostro file non riesce, l'assistente riceve solo il codice dell'errore (salvo con l'impostazione `all`); il messaggio completo è in `error.json`, nella cartella del lavoro. Se `settings.json` non si può leggere o contiene un valore sconosciuto, si usa `strict`.

---

## Dove vengono salvati i risultati

Ogni calcolo viene salvato sul tuo computer in

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\<job_id>\
```

| File | Contenuto |
|------|-----------|
| `pattern.png` | Figura di diffrazione all'ultimo spessore della serie |
| `thickness_curves.png` | Intensità in funzione dello spessore |
| `reflections.csv` | Ogni riflessione a ogni spessore: h, k, l, d, g<sub>x</sub>, g<sub>y</sub>, spessore, intensità |
| `bright_field.png` | CBED: il disco 000 (campo chiaro) a ogni spessore |
| `disks.csv`, `disks.npy` | CBED: intensità mediate su ciascun disco, per tutti i dischi e gli spessori; tutti i pixel dei dischi come array NumPy |
| `haadf.png` (`bf.png`, `abf.png`, `laadf.png`; `stem.png` per altri angoli), `components.png` | STEM: l'immagine a ogni spessore e defocus, su una scala di intensità comune; parti totale, elastica e TDS |
| `haadf.npy` (nominato allo stesso modo), `series.csv` | STEM: le immagini come array NumPy; media, minimo, massimo, contrasto e quota TDS a ogni spessore e defocus |
| `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: le immagini (se variano spessore e defocalizzazione: righe spessori, colonne defocalizzazioni); le immagini come array NumPy [spessore, defocalizzazione, riga, colonna]; media, minimo, massimo e contrasto di ogni immagine |
| `show_*.cif`, `show_*.mcr` | Scritti da `show_result`: il cristallo e la macro che prepara la finestra di ReciPro |
| `manifest.json` | Registro del calcolo: versione di ReciPro, libreria nativa, condizioni richieste e usate, definizioni delle grandezze e hash dei file |

---

## Note

- **Che cosa viene inviato all'IA**: le figure, i riepiloghi e le tabelle restituiti da ReciPro passano al modello dell'assistente, che di solito funziona nel cloud. Per i risultati calcolati dai propri file, ciò che viene restituito dipende dall'impostazione di riservatezza (vedi sopra).
- **Aggiornamenti**: l'assistente avvia sempre il `ReciPro.exe` del percorso registrato; dopo aver aggiornato ReciPro, la sessione successiva usa la nuova versione. Chiudi la sessione dell'assistente prima di aggiornare, perché il file potrebbe essere in uso. Se sposti la cartella portatile, registra il nuovo percorso.
- I calcoli vengono eseguiti uno alla volta con priorità di processo inferiore al normale, così il computer resta reattivo.
- Per verificare la registrazione, chiedi all'assistente di elencare gli strumenti di `recipro`. Se non riesce ad avviare ReciPro, controlla prima il percorso; i messaggi di ReciPro compaiono nel log MCP del client (stderr).

---

## Vedi anche

- [20. Macro](index.md)
- [20.3. Controllo esterno (riga di comando e named pipe)](3-external-control.md)
- [7.1. Simulazione SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulazione CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.2. Simulazione STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [Appendice A3.1. Calcolo dinamico](../appendix/a3-bloch-wave/calculation.md)
