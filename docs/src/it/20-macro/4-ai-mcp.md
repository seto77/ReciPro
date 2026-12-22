---
title: Usare ReciPro con gli assistenti IA (MCP)
---

<!-- 261211Cl 追加: MCP サーバー (ReciPro.exe --mcp) の説明 (設計 ReciPro_AI連携_MCP設計_261211 §9)。実装した道具だけを載せる -->


# Usare ReciPro con gli assistenti IA (MCP) — Anteprima

Se registri ReciPro in un **assistente IA** come Claude o ChatGPT, puoi cercare cristalli e simulare figure di diffrazione e immagini al microscopio elettronico direttamente dalla chat. Non occorre imparare comandi o macro. Ecco un esempio.

> Usa ReciPro per calcolare con la teoria dinamica il pattern SAED del quarzo lungo [0001] a 200 kV, per spessori da 10 a 200 nm a passi di 10 nm. Mostrami il pattern a 200 nm e l’andamento delle intensità in funzione dello spessore.

![Pattern SAED del quarzo lungo [0001] per uno spessore di 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensità diffratte dal quarzo in funzione dello spessore](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

Per prima cosa, [registra ReciPro](#register) nell’assistente IA che vuoi usare. Da quel momento l’assistente avvia ReciPro in background e puoi tenere chiusa la finestra del programma. L’assistente non eredita il cristallo e l’orientazione da una finestra di ReciPro già aperta. Specifica quindi nella chat il cristallo e le condizioni di calcolo.

!!! warning "Se lavori con dati inediti"
    I calcoli si svolgono sul tuo PC, ma di solito sia quello che scrivi nella chat sia le risposte di ReciPro all’assistente IA vengono inviati al cloud. Per impostazione predefinita ReciPro non trasmette all’assistente le coordinate atomiche, le figure o le intensità ricavate dai tuoi file CIF. L’assistente può comunque ottenerle leggendo direttamente i file o tramite l’output di una macro che hai autorizzato. Vedi [Usare i propri cristalli](#own-crystals).

!!! note "Che cos’è MCP?"
    Il Model Context Protocol (MCP) è uno standard aperto che permette agli assistenti IA di usare le funzioni di altri programmi. Il supporto di MCP in ReciPro è in anteprima. Le funzioni e le modalità d’uso possono cambiare.

---

## Assistenti IA supportati

Puoi usare le seguenti applicazioni se sono installate sullo stesso PC Windows di ReciPro.

| Nome in ReciPro | Applicazioni |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop e Claude Code (da terminale e come estensione di VS Code). Se ReciPro li trova entrambi, li registra insieme. |
| **ChatGPT/Codex** | L’app desktop di ChatGPT e Codex (da terminale e come estensione per l’IDE). Nell’app desktop di ChatGPT seleziona **Codex** e scegli **This computer** in **Work in**. Una normale chat potrebbe non riuscire a richiamare ReciPro. |
| **Google Antigravity** | L’app, l’IDE e la versione da terminale di Antigravity. |

Gli assistenti IA in un browser o su smartphone non possono usare ReciPro in questo modo. Con altri assistenti in grado di avviare un server MCP sul PC puoi [registrare ReciPro a mano](#manual).

---

## Registrazione da ReciPro {#register}

1. In ReciPro apri **Opzioni → Integrazione IA (MCP)…**.
2. Chiudi l’assistente IA che vuoi usare.
3. Premi **Registra** accanto al nome dell’assistente. ReciPro aggiorna subito il file di configurazione. Nel riquadro **Modifiche** puoi vedere quali file e quali righe sono stati modificati. ReciPro salva una copia di sicurezza dei file di configurazione esistenti nella stessa cartella.
4. Riavvia l’assistente IA.

![Finestra Integrazione IA](../../assets/mcp/setup-it.png){ width="530" }

### Verifica della registrazione

Fai questa richiesta all’assistente IA. Se chiede il permesso di usare uno strumento, verifica che sia di ReciPro e autorizzalo.

> Usa ReciPro per dirmi la distanza interplanare dei piani (101) del quarzo e il numero AMCSD del cristallo che hai usato.

Per il quarzo standard la distanza attesa è di circa 3,34 Å e il numero AMCSD è 0006362. Se la chat mostra le chiamate agli strumenti, controlla che `resolve_crystal` e `crystal_geometry` di ReciPro siano stati eseguiti con successo. L’assistente potrebbe conoscere entrambi i valori anche senza consultare ReciPro.

??? info "Aggiornamento, rimozione e messaggi della finestra"

    - **Dopo un aggiornamento di ReciPro**, se `ReciPro.exe` è rimasto nella stessa posizione, la registrazione resta valida. Se hai spostato la cartella della versione portatile (ZIP) o estratto una nuova versione in un’altra cartella, apri questa finestra dalla copia di ReciPro che vuoi usare. Chiudi l’assistente IA, premi **Aggiorna** e riavvia l’assistente.
    - **Per rimuovere la registrazione**, chiudi l’assistente IA e premi **Rimuovi**. I risultati, i cristalli importati e le autorizzazioni delle macro vengono conservati.
    - **Impostazioni non trovate** indica che occorre avviare almeno una volta l’assistente IA e poi riaprire questa finestra.
    - **Registrato in parte** indica che ReciPro è registrato solo in una delle due applicazioni Claude Desktop e Claude Code. Il riquadro **Modifiche** mostra lo stato di ciascuna.
    - **Nome già in uso** indica che nelle impostazioni dell’assistente IA esiste un’altra registrazione di nome `recipro`. Controlla la voce esistente. ReciPro la lascia invariata.
    - **Più file di configurazione** indica che ReciPro ha trovato più file di configurazione di Claude Desktop. Apri quello effettivamente usato da Claude Desktop e [registra ReciPro a mano](#manual).
    - **Modifica non sicura** richiede di verificare la posizione, il formato e i permessi del file di configurazione. In questo caso ReciPro lascia invariate le impostazioni.

---

## Che cosa puoi fare e come chiederlo

| Obiettivo | Esempio |
|------|----------|
| Cercare un cristallo | Trova una struttura della forsterite determinata a temperatura e pressione ambiente. Sono riportati i parametri di spostamento atomico? |
| | Quante schede dell’AMCSD contengono gruppi CO₃? |
| Distanze interplanari, angoli e fattori di struttura | Quali sono le distanze interplanari dei piani (111) e (220) del silicio e l’angolo fra le loro normali? |
| | Confronta i fattori di struttura per gli elettroni delle riflessioni 111, 220 e 222 del silicio. |
| Indicizzare un pattern di diffrazione sperimentale | In un pattern di diffrazione elettronica del silicio vedo due spot con distanze interplanari di 3,14 Å e 1,92 Å. Le congiungenti con lo spot diretto formano un angolo di 90°. Quali sono i possibili assi di zona e indici? |
| Inclinare il portacampioni | Simula prima un pattern SAED del silicio [001]. Usa questa orientazione iniziale con entrambe le inclinazioni a 0°. Come regolo il portacampioni a doppia inclinazione per allineare [103] al fascio? |
| Picchi di diffrazione da polveri | Elenca i picchi di diffrazione dei raggi X da polvere di quarzo (Cu Kα1) per 2θ da 20 a 60°. |
| Tracciare uno stereogramma | Disegna uno stereogramma del silicio centrato su [001] con i poli dei piani {111} e {110}. |
| Tracciare una mappa di Kikuchi | Disegna una mappa di Kikuchi intorno a [110] del silicio a 200 kV e segna gli assi di zona vicini. |
| Pattern di diffrazione elettronica (SAED, CBED) | Calcola il pattern CBED del silicio [110] a 200 kV con semiangolo di convergenza di 3 mrad e spessore di 100 nm. |
| Immagini STEM | Calcola le immagini HAADF e BF del silicio [110] a 200 kV con semiangolo di convergenza di 25 mrad per spessori da 10 a 40 nm a passi di 10 nm. |
| Immagini HRTEM | Mostrami le immagini HRTEM del silicio [110] di spessore 20 nm a 200 kV per valori di defocus da −80 a −40 nm a passi di 10 nm. |
| Pattern EBSD | Calcola il pattern EBSD del silicio a 20 kV con il campione inclinato di 70° verso il rivelatore, il piano (001) parallelo alla superficie e [100] lungo la direzione di massima pendenza verso il basso. |
| Penetrazione degli elettroni al SEM | A che profondità arrivano gli elettroni di un fascio a 15 kV che incide perpendicolarmente sulla superficie del quarzo? |
| Proseguire nelle finestre di ReciPro | Apri il simulatore STEM di ReciPro con le impostazioni usate per quell’immagine STEM. |

Puoi anche usare [i tuoi file CIF](#own-crystals) e [le tue macro](#own-macros).

### Condizioni di calcolo

- Conviene specificare fin dall’inizio le condizioni importanti (tensione di accelerazione, spessore, semiangolo di convergenza ecc.). Per quelle omesse valgono i valori predefiniti di ReciPro o quelli scelti dall’assistente IA.
- ReciPro restituisce un riepilogo delle condizioni di calcolo e alcune **note** sui valori predefiniti e sui limiti del calcolo. Quando l’assistente cerca il cristallo, puoi anche controllarne la scheda. Se la chat non riporta questi dettagli, chiedi «Mostrami le impostazioni, la scheda del cristallo e le note relative a questo calcolo».
- Sono disponibili i cristalli standard (quarzo e silicio), circa 22 000 schede della banca dati di strutture cristalline **AMCSD** inclusa in ReciPro e i tuoi file CIF. Se cerchi una struttura specifica, indica il numero AMCSD, il gruppo spaziale, la temperatura o la pressione.

??? info "Scelta della scheda e parametri di spostamento atomico"

    - Per ordinare le schede di una stessa fase, ReciPro considera se la struttura è sperimentale o ricavata da un modello, quanto la temperatura e la pressione si avvicinano ai valori richiesti e se sono disponibili i parametri di spostamento. Per impostazione predefinita cerca strutture a condizioni ambiente. Ai fini dell’ordinamento sostituisce i valori mancanti con 298 K e 0 GPa. Di norma propone fino a cinque candidati. Un cristallo standard richiesto per nome ha la precedenza.
    - «Quartz» indica il quarzo destro (AMCSD 0006362). Per la forma enantiomorfa chiedi «left-handed quartz». Il cristallo standard «silicon» combina la struttura AMCSD 0012843 con il parametro di spostamento isotropo B = 0,4691 Å² a 293 K di Flensburg e Stewart (1999). Se richiedi direttamente la scheda AMCSD 0012843, ReciPro non aggiunge questo valore di B.
    - I parametri di spostamento servono a calcolare l’attenuazione delle intensità diffratte dovuta alle vibrazioni termiche e la diffusione termica diffusa (TDS). Per i siti privi di dati ReciPro usa B = 0 (0,5 Å² per l’EBSD) e lo segnala in una nota. Se nessun sito occupato ha un parametro di spostamento positivo, il calcolo delle immagini STEM non è disponibile per rivelatori con semiangolo interno maggiore o uguale al semiangolo di convergenza, come in HAADF. Per angoli interni minori ReciPro calcola l’immagine per un reticolo statico, senza TDS.

### Calcoli lunghi

I calcoli STEM, CBED ed EBSD possono richiedere diversi minuti o più, a seconda delle condizioni. Il `job_id` che ricevi all’inizio identifica il calcolo richiesto. Se il risultato non compare, chiedi «Aspetta che il calcolo finisca e mostrami i risultati e le note». Puoi usare l’ID per recuperare i risultati in seguito. Il calcolo prosegue anche se chiudi la chat. Puoi quindi chiedere più tardi «Elenca i calcoli eseguiti oggi da ReciPro» o «Annulla quel calcolo». Il riavvio del PC interrompe i calcoli in corso.

### Uso quantitativo dei risultati {#quantitative}

- I livelli di grigio e le dimensioni degli spot sono regolati per facilitare la lettura delle figure. Per confrontare le intensità usa i dati numerici (file CSV e array NumPy) nella [cartella dei risultati](#files).
- Varia un solo parametro alla volta e verifica che le intensità di interesse varino entro la tolleranza richiesta. Per lo STEM mantieni fisso il metodo e riduci il passo angolare. Poi varia il limite di diffusione elastica e il numero di strati HOLZ se usi Matrice comune, oppure il numero di onde diffratte se usi Per direzione (vedi [accuratezza e limiti del calcolo STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Verifica che la struttura cristallina e i parametri di spostamento siano adatti al campione.

??? info "Definizione delle intensità"

    | Calcolo | Intensità |
    |------|------|
    | SAED (dinamica) | Intensità \|ψ~g~\|² di ciascuna onda diffratta alla superficie di uscita, per un’onda incidente di ampiezza 1. Non si rinormalizza a ogni spessore. |
    | SAED (cinematica) | Quadrato del modulo del fattore di struttura per gli elettroni, \|F~g~\|², e intensità relativa alla riflessione più intensa nell’intero intervallo di calcolo, anche se richiedi solo alcune riflessioni. La tabella riporta l’errore di eccitazione. Né l’errore di eccitazione né lo spessore entrano nella ponderazione delle intensità. |
    | CBED | Intensità diffratta per ciascuna direzione di incidenza, per un’onda incidente di ampiezza 1. Dove i dischi si sovrappongono, la figura mostra la somma delle intensità. Non si calcola l’interferenza. |
    | STEM | Stima della frazione di elettroni incidenti che raggiunge il rivelatore per diffusione elastica e diffusione termica diffusa (TDS). Se il limite di diffusione elastica di Matrice comune è inferiore all’angolo interno del rivelatore, l’immagine contiene solo la TDS prevista dal modello. Il segnale misurato può includere anche un contributo elastico. |
    | HRTEM | Intensità relativa a quella incidente in assenza del campione e del diaframma dell’obiettivo. |
    | EBSD | Unità arbitrarie. |

---

## Usare i propri cristalli (CIF) {#own-crystals}

Indica il percorso completo di un file CIF sul PC (in Esplora file fai clic con il pulsante destro sul file e scegli **Copia come percorso**). Se i dati sono inediti, evita di allegare il file CIF alla chat. Chiedi all’assistente di usare lo strumento `import_input` di ReciPro senza leggere direttamente il contenuto del file.

> Usa ReciPro per leggere C:\Users\me\Desktop\sample.cif e calcolare il pattern SAED lungo [110] a 200 kV per uno spessore di 50 nm.

Per impostazione predefinita l’assistente IA riceve la formula chimica, il gruppo spaziale, i parametri di cella e dati simili, **ma non le coordinate atomiche, le figure o le intensità**. Per vedere le figure salvate, chiedi «Dov’è la cartella dei risultati?» e aprila direttamente. Per SAED, CBED, STEM e HRTEM puoi anche chiedere «Apri il risultato in ReciPro» per trasferire al simulatore tutte o parte delle impostazioni e ripetere il calcolo.

ReciPro conserva una copia della struttura sul PC, disponibile anche nelle chat successive. Puoi chiedere «Elenca i cristalli importati» o «Elimina la copia di questo cristallo». Se elimini la copia, il file CIF originale e le cartelle dei risultati restano al loro posto. Queste cartelle possono contenere il percorso del file originale e un file `show_*.cif` creato per aprire il calcolo in ReciPro. L’ID del cristallo perde validità. Per usare `show_result` con un calcolo precedente su quel cristallo, importa di nuovo lo stesso blocco di dati dallo stesso file CIF.

??? info "File CIF leggibili"

    - Sono esclusi i file in rete e i file di dimensioni superiori a 8 MiB.
    - Se più blocchi di dati contengono sia i parametri di cella sia i siti atomici, specifica il numero del blocco (`block_index`, 1–1000). Conta dal primo blocco del file, compresi quelli senza struttura.
    - Il file deve contenere un simbolo di gruppo spaziale riconosciuto o l’elenco completo delle operazioni di simmetria. Il solo numero del gruppo spaziale non basta.
    - ReciPro segnala le eventuali correzioni dei parametri di cella imposte dal gruppo spaziale e le medie dei parametri di spostamento anisotropi richieste dalla simmetria del sito.
    - Per tutti gli atomi si usano i fattori di diffusione degli atomi neutri, anche per ioni come Fe³⁺.

### Scegliere quali dati inviare all’assistente IA

Se vuoi vedere le figure nella chat o limitare i dati trasmessi, crea un file di configurazione. Di norma non occorre.

| Impostazione | Dati che l’assistente IA riceve sui tuoi cristalli |
|------|--------------|
| `by_origin` (predefinita) | Formula chimica, gruppo spaziale, parametri di cella, numero di siti atomici, tipi di parametri di spostamento e numero di siti con valori mancanti, alcune condizioni di calcolo e grandezze geometriche come distanze interplanari, angoli e posizioni dei picchi di diffrazione da polveri. Il calcolo delle traiettorie elettroniche restituisce anche proprietà del materiale, come densità e numero atomico medio, e statistiche della simulazione. Sono esclusi coordinate atomiche, fattori di struttura, figure e intensità. |
| `strict` | ID del cristallo, date e ore di importazione, numero di siti atomici, presenza di parametri di spostamento, ID e tipo di calcolo, ora della richiesta, stato, tempo trascorso, codici di errore e note (per quelle che potrebbero rivelare informazioni sulla struttura, solo un’indicazione della loro presenza). Per i tuoi cristalli non puoi usare strumenti come il calcolo delle distanze interplanari, l’indicizzazione, la diffrazione da polveri, lo stereogramma e le traiettorie elettroniche. |
| `all` | Ogni strumento può restituire la risposta completa, incluse, ove pertinenti, le coordinate atomiche, i fattori di struttura, le figure, le intensità e il percorso del file CIF originale. Per gli array NumPy e `manifest.json`, `job_result` fornisce solo i percorsi dei file. |

!!! warning "`all` vale anche per i risultati precedenti"
    L’impostazione vale per tutti gli assistenti IA e le chat che condividono la configurazione MCP di ReciPro dello stesso utente Windows. Si applica anche ai cristalli già importati e ai risultati precedenti. I risultati dei cristalli standard e delle schede AMCSD incluse restano disponibili anche con `strict`. Ripristinare l’impostazione precedente non consente di ritirare i dati già inviati.

??? info "Come creare il file di configurazione"

    Crea il file indicato qui sotto con un editor di testo come Blocco note. Se esiste già, conserva le altre righe e modifica solo il valore di `return_policy`. L’esempio limita al minimo i dati trasmessi. Per consentire le figure nella chat, sostituisci `"strict"` con `"all"`. Per ripristinare l’impostazione predefinita usa `"by_origin"`. Controlla che il nome del file non termini con `.txt`. La modifica ha effetto dalla chiamata successiva a uno strumento di ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro usa `by_origin` se il file manca o contiene solo `{}`. Se il file è illeggibile, il nome della chiave `return_policy` è scritto male o il valore non è valido, per precauzione ReciPro usa `strict`.

L’impostazione regola solo le risposte di ReciPro. Un assistente IA che può aprire i file sul PC può anche leggere direttamente il file CIF e i risultati. I percorsi che scrivi nella chat arrivano all’assistente per intero. Verifica che non contengano nomi di utenti o di campioni che vuoi tenere riservati.

---

## File dei risultati {#files}

I risultati dei calcoli SAED, CBED, STEM, HRTEM ed EBSD e delle macro sono salvati sul PC. Ogni calcolo ha una sottocartella con il nome del suo `job_id` nel percorso seguente. Incollalo nella barra degli indirizzi di Esplora file oppure chiedi «Dov’è la cartella dei risultati?».

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

ReciPro non salva su file gli stereogrammi, le mappe di Kikuchi o i grafici delle traiettorie elettroniche. Se usi i tuoi file CIF con `by_origin`, queste figure non compaiono neppure nella chat. Per vederle sul PC usa il simulatore corrispondente in ReciPro.

??? info "File nella cartella"

    | File | Contenuto |
    |----------|------|
    | `pattern.png` | Pattern di diffrazione SAED o CBED. Per una serie di spessori mostra l’ultimo |
    | `thickness_curves.png` | Intensità SAED dinamiche in funzione dello spessore, se sono presenti più spessori e almeno un fascio diffratto oltre a quello trasmesso. Mostra fino a cinque gruppi di curve ordinati per intensità massima nell’intera serie. Le riflessioni con andamento quasi identico condividono una curva e la legenda ne indica il numero (per esempio ×6) |
    | `reflections.csv` | Indici, distanza interplanare (nm), posizione nello spazio reciproco (nm⁻¹) e intensità delle riflessioni SAED. Nel calcolo dinamico riporta l’intensità a ogni spessore |
    | `bright_field.png` | Disco trasmesso CBED (000, campo chiaro) a ogni spessore |
    | `disks.csv`, `disks.npy` | Tabella delle intensità medie e massime di ciascun disco CBED e intensità di tutti i pixel dei dischi (array NumPy [spessore, disco, riga, colonna]). Per scegliere un disco usa `disk_index` nel CSV, contando da zero. I pixel esterni al disco valgono `NaN`. I dischi sovrapposti sono memorizzati separatamente |
    | `haadf.png` (`bf.png`, `abf.png`, `laadf.png` oppure `stem.png` se gli angoli del rivelatore sono personalizzati o se il semiangolo di convergenza cambia la classificazione della configurazione predefinita da campo chiaro a campo scuro o viceversa) | Immagini STEM per ogni spessore e defocus, con un’unica scala di grigi per tutta la figura |
    | `components.png` | Immagini STEM del segnale totale, della componente elastica e della diffusione termica diffusa (TDS) all’ultimo spessore e al defocus più vicino a 0. Ogni immagine ha una propria scala di grigi |
    | `haadf.npy` (il nome dipende dal rivelatore), `series.csv` | Valori numerici delle immagini STEM (array NumPy [spessore, defocus, componente, riga, colonna], con le componenti totale, elastica e TDS) e statistiche delle immagini, fra cui media, minimo e massimo. `rms_contrast` è il rapporto fra deviazione standard e media dell’intensità totale. `tds_fraction` è il rapporto fra intensità TDS media e intensità totale media. Se l’intensità totale media è zero, entrambi i campi restano vuoti |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | Immagini HRTEM con una scala di grigi per ciascun riquadro. Se variano sia lo spessore sia il defocus, le righe corrispondono allo spessore e le colonne al defocus. Altrimenti si procede da sinistra a destra e dall’alto in basso. L’array NumPy ha dimensioni [spessore, defocus, riga, colonna]. Il CSV riporta media, minimo, massimo e contrasto, definito come (max − min)/(max + min) oppure zero se il denominatore è nullo o negativo |
    | `pattern.png`, `pattern_flattened.png` (per più orientazioni, `pattern_1.png`, `pattern_1_flattened.png` ecc., oltre a `overview.png` e `overview_flattened.png`. In questo caso per impostazione predefinita si ricevono solo le viste d’insieme. Per richiedere i singoli pattern indica il numero dell’orientazione) | Pattern EBSD calcolato e versione con correzione del fondo |
    | `patterns.npy`, `zone_axes.csv` | Intensità EBSD prima della correzione del fondo (array NumPy [orientazione, riga, colonna]) e posizioni degli assi di zona in ciascun pattern |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro eseguita, argomenti, output di `print()`, messaggi di errore e file salvati dalla macro |
    | `show_*.cif`, `show_*.mcr` | Cristallo e macro usati per aprire il risultato in ReciPro |
    | `manifest.json` | Resoconto del calcolo con versione di ReciPro, condizioni richieste ed effettive, definizioni delle grandezze come l’intensità e hash dei file |
    | `error.json` | Descrizione dell’errore in caso di calcolo non riuscito |

---

## Risoluzione dei problemi

| Problema | Verifiche |
|------|----------|
| L’assistente IA non usa ReciPro | Scrivi «Usa ReciPro» nella richiesta. Se non basta, verifica che nella [finestra di integrazione IA](#register) compaia **Registrato**, poi chiudi e riavvia l’assistente. |
| ReciPro è registrato ma non esegue i calcoli | Verifica se `ReciPro.exe` è stato spostato. In tal caso chiudi l’assistente IA e premi **Aggiorna**. |
| Non compare nessuna finestra di ReciPro | È normale, i calcoli si svolgono in background. Per SAED, CBED, STEM e HRTEM puoi chiedere «Apri il risultato in ReciPro» per riutilizzare le impostazioni. Per vedere le figure salvate apri la [cartella dei risultati](#files). |
| Le figure del mio cristallo non compaiono nella chat | Per impostazione predefinita ReciPro non le invia all’assistente IA. Vedi [Usare i propri cristalli](#own-crystals). |
| Non riesco a calcolare immagini HAADF-STEM | Verifica che almeno un sito occupato abbia un parametro di spostamento efficace positivo. In caso contrario cerca una scheda adatta oppure aggiungi valori documentati, adeguati al campione e alla temperatura, e importa di nuovo il file CIF. |
| Il calcolo non parte | Controlla lo stato del calcolo. Se è `queued`, potrebbe essere in attesa che finisca un altro calcolo dello stesso gruppo (vedi [Elenco degli strumenti](#tools)). Puoi chiedere «Elenca i calcoli in attesa» e «Annulla quel calcolo». |
| La prima ricerca è lenta o non riesce | Se la versione portatile si trova in OneDrive (per esempio sul desktop), fai clic con il pulsante destro sulla sua cartella e scegli **Conserva sempre su questo dispositivo**. |
| Il pulsante **Registra** è disabilitato (versione portatile) | Estrai tutto il contenuto dello ZIP in una cartella permanente e avvia ReciPro da lì. |
| Non riesco ad aggiornare ReciPro perché un file è in uso | Attendi la fine dei calcoli, chiudi l’assistente IA e procedi all’aggiornamento. |
| La causa non è chiara | Se presente, il file `error.json` nella cartella dei risultati descrive l’errore. Anche il registro MCP dell’assistente IA contiene i messaggi di ReciPro. |

---

## Autorizzare l’assistente IA a eseguire le tue macro {#own-macros}

L’assistente IA può eseguire anche le macro che hai salvato nell’[editor di macro](index.md). È utile per lavorare con il tuo elenco di cristalli e per le operazioni ripetitive. Devi autorizzare ogni macro prima che l’assistente possa eseguirla.

!!! warning "Prima di autorizzare una macro"
    - La macro viene eseguita con i tuoi permessi e può leggere, modificare ed eliminare file. Autorizza solo macro di cui comprendi il funzionamento e che siano sicure per qualunque argomento fornito dall’assistente.
    - Anche con `strict` l’assistente IA può ottenere nomi e descrizioni delle macro autorizzate e nomi, tipi, valori predefiniti e descrizioni dei loro argomenti. Una macro che contiene `# mcp-return: output` può anche trasmettere l’output di `print()` se è attiva l’impostazione `by_origin` o `all`. L’output può includere dati dei tuoi cristalli. Evita di inserire informazioni riservate in questi campi e nell’output.

1. In ReciPro apri l’editor con **Macro → Editor**. All’inizio della macro scrivi una descrizione e, se necessario, gli argomenti, come nell’esempio qui sotto. Inserisci un nome univoco di non più di 200 caratteri e premi **Add** (oppure **Replace** per modificare una macro già in elenco).
2. Apri **Opzioni → Integrazione IA (MCP)…** e premi **Macro…**.
3. Seleziona una macro nell’elenco, leggine il contenuto e spunta la relativa casella. Attiva quindi **Consenti all’IA di eseguire le macro spuntate qui sotto**. La scelta viene salvata subito e non occorre riavviare l’assistente IA.

L’autorizzazione vale per tutti gli assistenti IA registrati. Se cambi il nome o il contenuto della macro, autorizzala di nuovo. Per revocare il permesso togli il segno di spunta. Una macro già in esecuzione prosegue. Se occorre, chiedi separatamente all’assistente di interromperla.

??? example "Esempio di ricerca per distanza interplanare nell’elenco dei cristalli"

    Per ogni cristallo la macro confronta i piani con indici compresi tra −3 e 3 e cerca quello con distanza interplanare più vicina al valore indicato. Tralascia le riflessioni vietate dal gruppo spaziale e non calcola le intensità. **Con `by_origin` o `all`, l’assistente IA riceve i nomi dei cristalli, gli indici dei piani e gli scarti rispetto alla distanza interplanare richiesta.**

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

    Una volta autorizzata la macro, puoi fare questa richiesta.

    > Usa la mia macro di ReciPro per dirmi quali cristalli del mio elenco hanno un piano con distanza interplanare di 2,355 ± 0,005 Å.

??? info "Righe iniziali di una macro"

    Le righe che iniziano con `# mcp` vanno in testa alla macro, prima di qualsiasi istruzione.

    | Riga | Significato |
    |----|------|
    | `# mcp: description` | Descrive la funzione della macro. Questa riga è obbligatoria. Per continuare la descrizione puoi aggiungere altre righe `# mcp:`. |
    | `# mcp-arg: name type default description` | Una riga per argomento. Nella macro leggi il valore con `mcp_args["name"]`. Il nome ammette fino a 40 caratteri fra lettere ASCII, cifre e trattini bassi e deve iniziare con una lettera ASCII o un trattino basso. Sono ammessi fino a 32 argomenti. La descrizione è facoltativa. |
    | `# mcp-return: output` | Consente all’assistente IA di ricevere l’output di `print()`. Senza questa riga, o con `strict`, l’output resta sul PC. L’assistente può comunque verificare lo stato del calcolo e l’esito della macro. |

    La tabella mostra i tipi di argomento e come scriverne i valori predefiniti.

    | Tipo | Contenuto | Esempio di valore predefinito |
    |----|------|------|
    | `number` | Numero | `3.34` |
    | `integer` | Intero | `5` |
    | `boolean` | Vero o falso | `true` |
    | `string` | Testo | `"Quartz"` |

??? info "Esecuzione della macro e dati trasmessi"

    - **Elenco dei cristalli e impostazioni**. La macro viene eseguita in una nuova istanza di ReciPro con l’elenco dei cristalli e le impostazioni dell’ultima chiusura del programma. Le modifiche che vi apporta la macro non vengono salvate.
    - **Prova della macro**. Puoi provarla prima nell’editor. In tal caso gli argomenti assumono i valori predefiniti e l’output di `print()` non viene visualizzato.
    - **Lunghezza dell’output**. ReciPro salva sul PC al massimo i primi 1 000 000 di caratteri dell’output di `print()`. Restituisce al massimo i primi 20 000 caratteri se la macro è terminata con successo, contiene `# mcp-return: output` ed è ancora autorizzata con lo stesso nome e lo stesso contenuto al momento del recupero del risultato. Con `strict` l’output non viene trasmesso. Le impostazioni in vigore al momento del recupero valgono anche per le esecuzioni precedenti.
    - **Errori**. Se la macro si arresta per un errore, il messaggio viene salvato sul PC e non viene inviato all’assistente IA.
    - **Salvataggio dei file**. I file salvati senza percorso completo finiscono in `work` nella cartella dei risultati. Specifica sempre il nome del file, come in `ReciPro.File.SaveText(text, "result.txt")`. Se si apre una finestra di scelta del file, la macro resta in attesa di una risposta che non arriverà.
    - **Limite di tempo**. Il limite predefinito è di 10 minuti dall’avvio del processo di ReciPro che esegue la macro. Al momento della richiesta l’assistente può impostare `timeout_minutes` su un valore fra 0,1 e 60. Il limite non può essere prorogato durante l’esecuzione. Una macro interrotta può avere già modificato dei file.
    - **Revoca del permesso**. I nomi delle macro già eseguite restano nei resoconti dei calcoli.

---

## Registrazione manuale {#manual}

Di norma conviene [procedere da ReciPro](#register). Per usare un altro assistente IA o gestire direttamente la configurazione, inserisci i valori seguenti.

| Voce | Valore |
|------|----------|
| Trasporto | stdio |
| Comando | Percorso completo di `ReciPro.exe`. Se hai usato il programma di installazione, è `%LOCALAPPDATA%\Crystallography Software\ReciPro\ReciPro.exe`. Per la versione portatile indica il percorso di `ReciPro.exe` nella cartella in cui hai estratto lo ZIP |
| Argomento | `--mcp` |

??? info "Esempi per i singoli assistenti IA"

    **Claude Code** (richiede la versione da terminale, da eseguire in PowerShell)

    ```powershell
    claude mcp add --transport stdio --scope user recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Codex e app desktop di ChatGPT** (occorre la versione da terminale di Codex, da eseguire in PowerShell)

    ```powershell
    codex mcp add recipro -- "$env:LOCALAPPDATA\Crystallography Software\ReciPro\ReciPro.exe" --mcp
    ```

    **Claude Desktop e Google Antigravity** (modifica del file di configurazione)

    Per Claude Desktop modifica `claude_desktop_config.json`, che si apre da **Settings → Developer → Edit Config**. Per Antigravity modifica `%USERPROFILE%\.gemini\config\mcp_config.json`. L’esempio è per un file nuovo. Se `mcpServers` esiste già, conserva le altre registrazioni e aggiungi al suo interno la voce `recipro`. Sostituisci `<you>` con il tuo nome utente. In JSON scrivi due volte ciascun `\`.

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

    Salva il file e riavvia l’assistente IA.

---

## Elenco degli strumenti {#tools}

L’assistente IA usa gli strumenti di ReciPro elencati qui sotto. Di norma non serve conoscerne i nomi. Consulta le tabelle per verificare i valori predefiniti e gli intervalli ammessi.

??? info "Ricerca, analisi e rappresentazione dei cristalli"

    | Strumento | Funzione |
    |------|----------|
    | `resolve_crystal` | Cerca un cristallo per nome, formula chimica o numero AMCSD (per esempio "amcsd:0000501") e restituisce il `crystal_id` usato dagli altri strumenti. Per alcuni cristalli, come quarzo e silicio, riconosce anche i nomi giapponesi. Se alla stessa formula corrispondono più fasi (come per SiO₂), propone candidati per ciascuna fase. |
    | `search_crystals` | Filtra le schede AMCSD per nome del minerale, elementi, gruppo spaziale, parametri di cella, densità, temperatura e pressione, riferimento bibliografico, distanze interplanari ecc. Restituisce il numero totale di corrispondenze e l’elenco delle schede. Ogni pagina contiene di norma 50 schede, fino a un massimo di 500. Imposta `limit` a 0 per ottenere solo il conteggio. Permette anche di selezionare i cristalli in base alla presenza di gruppi come CO₃ o tetraedri SiO₄ e alla classe dei silicati, che deduce dalle coordinate atomiche. |
    | `import_input` | Legge un file CIF dal PC e restituisce un `crystal_id`. |
    | `list_imported_crystals` | Elenca i cristalli importati. |
    | `forget_imported_crystal` | Elimina la copia importata e i file scritti da `crystal_structure`, tranne quelli modificati o in uso. I file nelle cartelle dei calcoli, compresi i file `show_*.cif`, restano sul PC. |
    | `crystal_structure` | Esamina la cella elementare, il gruppo spaziale e i siti atomici (coordinate, occupazione, lettera di Wyckoff, simmetria del sito e parametri di spostamento). Salva `structure.cif` e `atoms.csv` in una cartella specifica del cristallo sotto `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. Per i tuoi cristalli l’assistente riceve la tabella degli atomi solo con `all`. |
    | `crystal_geometry` | Per i piani (hkl) restituisce distanza interplanare, angolo di Bragg, regola di estinzione, piani equivalenti e fattori di struttura per elettroni e raggi X. Per le direzioni [uvw] restituisce periodo e direzioni equivalenti. Calcola anche gli angoli fra piani e direzioni e gli assi di zona. |
    | `index_spot_pattern` | Propone assi di zona e indici per un massimo di otto cristalli candidati. Indica le distanze interplanari (Å) di due spot nella stessa zona di Laue di ordine zero e l’angolo fra gli spot (in gradi) con vertice sul fascio diretto. Se indichi più cristalli, li ordina per accordo con le misure. |
    | `holder_tilt` | Restituisce i valori di Inclinazione X e Inclinazione Y che allineano al fascio l’asse di zona scelto con un portacampioni a doppia inclinazione. Specifica l’orientazione attuale tramite un pattern calcolato oppure indica le direzioni di due spot di indici noti (0° verso destra sullo schermo, angoli crescenti in senso antiorario) e le inclinazioni attuali. Il calcolo è lo stesso della [simulazione del portacampioni TEM](../7-diffraction-simulator/index.md). Di norma i candidati includono gli assi equivalenti per simmetria di Laue, compresa la direzione opposta. Imposta `include_equivalent` su `false` per considerare solo la direzione indicata. L’angolo `tilt_x_direction_deg` descrive la direzione in cui si sposta il fascio sul cristallo all’aumentare di Inclinazione X. Forma un angolo di 90° con l’asse di rotazione. Prima di usare il risultato, verifica i limiti e i versi di inclinazione del portacampioni e le eventuali rotazioni o inversioni del pattern. |
    | `powder_pattern` | Restituisce posizioni, distanze interplanari, intensità relative e molteplicità dei picchi di diffrazione da polveri (raggi X, neutroni, elettroni). Calcola le intensità in approssimazione cinematica. Per i raggi X include il fattore di Lorentz-polarizzazione e, di norma, la dispersione anomala. Se la libreria necessaria non è disponibile, omette la dispersione anomala e lo segnala in una nota. Per i tuoi cristalli `by_origin` esclude le intensità. |
    | `stereonet` | Traccia lo stereogramma dei poli dei piani e delle direzioni (reticolo di Wulff equiangolo o di Schmidt equivalente). Puoi anche specificare il centro e la direzione verso l’alto e aggiungere i piani equivalenti e i cerchi di zona. |
    | `kikuchi_map` | Mostra le bande di Kikuchi intorno a un asse di zona e le posizioni degli assi di zona vicini. Il grado di annerimento delle linee dipende dai fattori di struttura. Il contrasto reale delle bande non viene calcolato. Dopo il confronto con il pattern sperimentale puoi passare l’orientazione così determinata a `holder_tilt`. |
    | `electron_trajectory` | Simula le traiettorie elettroniche in un campione al SEM (metodo Monte Carlo, 5–30 kV). Restituisce il 50°, il 90° e il 95° percentile delle distribuzioni della profondità massima di penetrazione, della profondità e dell’estensione laterale delle perdite di energia e della profondità raggiunta dagli elettroni retrodiffusi. Fornisce anche il coefficiente di retrodiffusione e un grafico delle traiettorie. Assume un campione piano, omogeneo e spesso, senza incanalamento. Il tracciamento termina a 2 keV. L’energia residua è esclusa dalle distribuzioni delle perdite di energia. La profondità massima raggiunta dagli elettroni retrodiffusi è diversa dalla profondità di informazione EBSD. L’uso di numeri casuali comporta piccole variazioni tra una simulazione e l’altra. |

??? info "Calcoli in background"

    Indica spessore e defocus in nm, come valore singolo o come serie con valore iniziale, valore finale e passo positivo. Gli estremi sono inclusi e la loro differenza deve essere un multiplo intero del passo. Un defocus negativo indica sottofuoco. Le immagini STEM e HRTEM sono quadrate, con 8–512 pixel per lato e un massimo di 4 194 304 pixel per l’intera serie. La memoria e le altre risorse disponibili possono imporre calcoli di dimensioni inferiori.

    | Strumento | Calcolo | Principali valori predefiniti e intervalli |
    |------|----------|----------|
    | `simulate_saed` | Pattern SAED e intensità in funzione dello spessore (metodo delle onde di Bloch). Con `kinematical` calcola un pattern cinematico dai fattori di struttura della zona di Laue di ordine zero | 200 kV. Il calcolo dinamico usa 240 fasci (`beams` 8–1000) e uno spessore di 50 nm. Ammette fino a 1001 spessori. Il modello cinematico ignora numero di fasci e spessore e usa come lunghezza massima dei vettori reciproci 10 nm⁻¹ (`g_max_nm_inv` 1–50) salvo diversa indicazione. Con `reflections` puoi scegliere fino a 64 riflessioni per la tabella e le curve senza modificare il pattern completo |
    | `simulate_cbed` | Pattern CBED e intensità di ogni disco (metodo delle onde di Bloch) | 200 kV, semiangolo di convergenza 6 mrad, risoluzione dei dischi 0,1 mrad/px, 64 fasci (8–1000), spessore 50 nm. Fino a 41 spessori, 2–600 pixel sul diametro del disco e al massimo 2 GiB stimati per l’array delle ampiezze. Verifica in `direction_spacing_mrad` il passo effettivo fra le direzioni di incidenza |
    | `simulate_stem` | Immagini STEM (diffusione elastica e TDS) per un rivelatore alla volta | 200 kV, HAADF, semiangolo di convergenza 25 mrad, risoluzione angolare 0,4 mrad, nessuna aberrazione, spessore 20 nm, campo 2 nm, pixel di 0,01 nm. Puoi scegliere BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad), HAADF (80–250 mrad) o angoli personalizzati con `detector_mrad` (0 ≤ angolo interno < angolo esterno ≤ 1000 mrad). Specifica uno solo fra `detector` e `detector_mrad`. `method` imposta il [metodo di calcolo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) (valore predefinito `auto`). Con `shared_matrix` usa `holz_layers` (0–8) ed `elastic_limit_mrad` (dal semiangolo di convergenza a 250 mrad). Per la scelta automatica ometti il parametro corrispondente. Con `per_direction` usa `beams` (valore predefinito 80, intervallo 8–1000). Fino a 21 spessori e 21 valori di defocus, per un massimo di 64 immagini in totale. Per le mappe EDX usa la finestra STEM o una macro. |
    | `simulate_hrtem` | Immagini HRTEM, risoluzione puntuale e limite di informazione | 200 kV, Cs 1 mm, Cc 1,4 mm, dispersione di energia 0,8 eV, diaframma dell’obiettivo 12 mrad, defocus di Scherzer, 80 fasci (8–1000), spessore 20 nm, campo visivo 2 nm, pixel di 0,01 nm. Il modello predefinito è quello lineare (`coherence_model` può valere `linear` o `tcc`). Fino a 21 spessori e 21 valori di defocus, per un massimo di 64 immagini in totale |
    | `simulate_ebsd` | Pattern EBSD con lo stesso metodo del [simulatore EBSD](../12-ebsd-simulation.md). Per ogni orientazione indica il piano parallelo alla superficie del campione e la direzione di massima pendenza verso il basso | 20 kV, inclinazione del campione −70° (stesso segno del simulatore EBSD, equivalente a +70° in `electron_trajectory`), 32 fasci per direzione nel master pattern (16–128), master pattern di 256 × 256 punti (128, 256, 384 o 512; 384 nel simulatore EBSD), rivelatore da 400 × 400 pixel, 2 milioni di elettroni incidenti. Fino a 12 orientazioni alla volta |
    | `run_saved_macro` | Esegue una [macro autorizzata](#own-macros) fra quelle elencate da `list_saved_macros` | Limite predefinito di 10 minuti, regolabile fra 0,1 e 60 minuti all’invio della richiesta |

    I tre gruppi di calcolo comprendono rispettivamente (1) SAED e HRTEM, (2) CBED, STEM ed EBSD e (3) le macro. I calcoli dello stesso gruppo vengono eseguiti uno alla volta, quelli di gruppi diversi in parallelo. Possono esserci al massimo 32 calcoli fra quelli in attesa e quelli in esecuzione. Le simulazioni hanno priorità bassa. Il processo di ReciPro che esegue una macro ha priorità normale.

??? info "Gestione dei calcoli"

    | Strumento | Funzione |
    |------|----------|
    | `job_status` | Indica lo stato di avanzamento di un calcolo. Di norma attende fino a 10 secondi che il calcolo finisca. Puoi impostare `wait_s` fra 0 e 50 secondi. Il valore 0 dà una risposta immediata. |
    | `job_result` | Restituisce il riepilogo, le figure e la tabella di un calcolo terminato, se disponibili. Le tabelle sono suddivise in pagine di 200 righe per impostazione predefinita, con un massimo di 1000 righe per chiamata. Usa `offset` per le pagine successive e `artifact_id` per richiedere una figura specifica. La risposta dipende dal valore di `return_policy` al momento della richiesta. |
    | `job_list` | Elenca i calcoli salvati sul PC dal più recente (20 per impostazione predefinita, fino a 100 per chiamata). Imposta `state` su `active` per vedere solo i calcoli in coda, in esecuzione o in fase di annullamento. |
    | `job_cancel` | Richiede l’annullamento. Lo stato `cancelling` indica che la richiesta è stata accettata. Lo stato `cancelled` conferma che il calcolo si è arrestato. |
    | `show_result` | Apre un simulatore di ReciPro con il cristallo e le condizioni di un calcolo terminato (SAED, CBED, STEM, HRTEM). Il simulatore ripete il calcolo, quindi i risultati possono differire dalle figure salvate. Per la SAED dinamica usa l’ultimo spessore della serie. Il calcolo HRTEM parte automaticamente se le impostazioni si possono trasferire fedelmente. Per lo STEM premi **Simula**. Per la CBED si trasferiscono solo il cristallo, l’orientazione e la tensione di accelerazione. Il simulatore si apre in modalità a fascio parallelo. Passa al fascio convergente e inserisci di nuovo le impostazioni CBED. Alla chiusura questa istanza di ReciPro non salva le impostazioni e l’elenco dei cristalli. Le macro modificate vengono salvate. |

Per SAED, CBED, STEM e HRTEM il valore predefinito di `zone` è [001]. L’asse di zona specificato punta verso l’osservatore (+Z) e gli elettroni viaggiano lungo −Z. Per i cristalli descritti in assi esagonali (a = b, α = β = 90°, γ = 120°) puoi anche indicare l’asse di zona con quattro indici [UVTW], dove U + V + T = 0, per esempio [0001]. Usa tre indici per `up_hkl` e per `reflections` della SAED.

---

## Vedi anche

- [20. Macro](index.md)
- [20.3. Controllo esterno (riga di comando e named pipe)](3-external-control.md)
- [7.1. Simulazione SAED](../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulazione CBED](../7-diffraction-simulator/3-cbed-simulation.md)
- [9.1. Simulazione HRTEM](../9-hrtem-stem-simulator/1-hrtem-simulation.md)
- [9.2. Simulazione STEM](../9-hrtem-stem-simulator/2-stem-simulation.md)
- [12. Simulazione EBSD](../12-ebsd-simulation.md)
- [Appendice A3.1. Calcolo dinamico](../appendix/a3-bloch-wave/calculation.md)
