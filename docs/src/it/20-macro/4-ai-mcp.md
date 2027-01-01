---
title: Usare ReciPro con gli assistenti IA (MCP)
---


# Usare ReciPro con gli assistenti IA (MCP) — Anteprima

Se [registri](#register) ReciPro in un **assistente IA** come Claude o ChatGPT, puoi cercare cristalli e simulare figure di diffrazione e immagini al microscopio elettronico direttamente dalla chat. Ecco un esempio.

> Usa ReciPro per calcolare con la teoria dinamica il pattern SAED del quarzo lungo [0001] a 200 kV, per spessori da 10 a 200 nm a passi di 10 nm. Mostrami il pattern a 200 nm e l’andamento delle intensità in funzione dello spessore.

![Pattern SAED del quarzo lungo [0001] per uno spessore di 200 nm](../../assets/mcp/quartz-0001-pattern.png){ width="420" }
![Intensità diffratte dal quarzo in funzione dello spessore](../../assets/mcp/quartz-0001-thickness-curves.png){ width="420" }

L’assistente IA avvia ReciPro in background, quindi non occorre tenere aperto ReciPro. Il cristallo e l’orientazione di una finestra di ReciPro aperta non vengono ereditati: specifica nella chat il cristallo e le condizioni.

!!! warning "Se lavori con dati inediti"
    I calcoli si svolgono sul tuo PC, ma di solito sia quello che scrivi nella chat sia le risposte di ReciPro all’assistente IA vengono inviati al cloud. Per impostazione predefinita ReciPro non trasmette le coordinate atomiche, le figure o le intensità dei tuoi file CIF. L’assistente può comunque ottenerle leggendo direttamente i file o tramite l’output di una macro che hai autorizzato ([Usare i propri cristalli](#own-crystals)).

!!! note "Che cos’è MCP?"
    Il Model Context Protocol (MCP) è uno standard aperto che permette agli assistenti IA di usare le funzioni di altri programmi. Il supporto in ReciPro è in anteprima; le funzioni e le modalità d’uso possono cambiare.

---

## Assistenti IA supportati

Puoi usare le seguenti applicazioni se sono installate sullo stesso PC Windows di ReciPro.

| Nome in ReciPro | Applicazioni |
|------|----------|
| **Claude Desktop/Code** | Claude Desktop e Claude Code (da terminale e come estensione di VS Code), registrati insieme se ReciPro li trova entrambi. |
| **ChatGPT/Codex** | L’app desktop di ChatGPT e Codex (da terminale e come estensione per l’IDE). Nell’app desktop di ChatGPT seleziona **Codex** e scegli **This computer** in **Work in**. Una normale chat potrebbe non riuscire a richiamare ReciPro. |
| **Google Antigravity** | L’app, l’IDE e la versione da terminale di Antigravity. |

Gli assistenti IA in un browser o su smartphone non possono usare ReciPro. In altri assistenti in grado di avviare un server MCP sul PC puoi [registrare ReciPro a mano](#manual).

---

## Registrazione da ReciPro {#register}

1. In ReciPro apri **Opzioni → Integrazione IA (MCP)…**.
2. Chiudi l’assistente IA che vuoi usare.
3. Premi **Registra** accanto al nome dell’assistente. ReciPro aggiorna subito il file di configurazione. Nel riquadro **Modifiche** puoi vedere quali file e quali righe sono stati modificati. ReciPro salva una copia di sicurezza dei file di configurazione esistenti nella stessa cartella.
4. Riavvia l’assistente IA.

![Finestra Integrazione IA](../../assets/mcp/setup-it.png){ width="530" }

### Verifica della registrazione

Prova la richiesta seguente. Se ti viene chiesto il permesso di usare uno strumento, verifica che sia di ReciPro e autorizzalo.

> Usa ReciPro per dirmi la distanza interplanare dei piani (101) del quarzo e il numero AMCSD del cristallo che hai usato.

La distanza è di circa 3,34 Å e il numero AMCSD è 0006362. L’assistente IA potrebbe conoscere entrambi anche senza consultare ReciPro: se la chat mostra le chiamate agli strumenti, controlla che `resolve_crystal` e `crystal_geometry` siano stati eseguiti.

??? info "Aggiornamento, rimozione e messaggi della finestra"

    - **Dopo un aggiornamento di ReciPro**, se `ReciPro.exe` è rimasto nella stessa posizione, non occorre ripetere la registrazione. Se hai spostato la cartella della versione portatile (ZIP) o l’hai estratta in un’altra cartella, chiudi l’assistente IA, apri questa finestra dalla copia di ReciPro che vuoi usare, premi **Aggiorna** e riavvia l’assistente.
    - **Per rimuovere la registrazione**, chiudi l’assistente IA e premi **Rimuovi**. I risultati, i cristalli importati e le autorizzazioni delle macro vengono conservati.
    - **Impostazioni non trovate** indica che occorre avviare almeno una volta l’assistente IA e poi riaprire questa finestra.
    - **Registrato in parte** indica che ReciPro è registrato solo in uno fra Claude Desktop e Claude Code (vedi il riquadro **Modifiche**).
    - **Nome già in uso** indica che esiste un’altra registrazione di nome `recipro`. ReciPro non la sovrascrive: controlla le impostazioni dell’assistente IA.
    - **Più file di configurazione** indica che ReciPro ha trovato più file di configurazione di Claude Desktop. [Registra ReciPro a mano](#manual) in quello effettivamente usato.
    - **Modifica non sicura** richiede di verificare la posizione, il formato e i permessi del file di configurazione. ReciPro lascia invariate le impostazioni.

---

## Che cosa puoi fare e come chiederlo

| Obiettivo | Esempio |
|------|----------|
| Cercare o contare cristalli | Trova una struttura della forsterite determinata a temperatura e pressione ambiente. / Quante schede dell’AMCSD contengono gruppi CO₃? |
| Distanze interplanari, angoli e fattori di struttura | Quali sono le distanze interplanari e i fattori di struttura per gli elettroni dei piani (111) e (220) del silicio, e l’angolo fra le loro normali? |
| Indicizzare un pattern di diffrazione sperimentale | In un pattern di diffrazione elettronica del silicio vedo due spot con distanze interplanari di 3,14 Å e 1,92 Å. Le congiungenti con lo spot diretto formano un angolo di 90°. Quali sono i possibili assi di zona e indici? |
| Inclinare il portacampioni | Simula un pattern SAED del silicio [001]. Se in questa orientazione entrambe le inclinazioni sono a 0°, quali inclinazioni del portacampioni a doppia inclinazione allineano [103] al fascio? |
| Picchi di diffrazione da polveri | Elenca i picchi di diffrazione dei raggi X da polvere di quarzo (Cu Kα1) per 2θ da 20 a 60°. |
| Tracciare uno stereogramma | Disegna uno stereogramma del silicio centrato su [001] con i poli dei piani {111} e {110}. |
| Tracciare una mappa di Kikuchi | Disegna una mappa di Kikuchi intorno a [110] del silicio a 200 kV e segna gli assi di zona vicini. |
| Pattern di diffrazione elettronica (SAED, CBED) | Calcola il pattern CBED del silicio [110] a 200 kV con semiangolo di convergenza di 3 mrad e spessore di 100 nm. |
| Immagini STEM | Calcola le immagini HAADF e BF del silicio [110] a 200 kV con semiangolo di convergenza di 25 mrad per spessori da 10 a 40 nm a passi di 10 nm. |
| Immagini HRTEM | Mostrami le immagini HRTEM del silicio [110] di spessore 20 nm a 200 kV per valori di defocus da −80 a −40 nm a passi di 10 nm. |
| Pattern EBSD | Calcola il pattern EBSD del silicio a 20 kV con il campione inclinato di 70° verso il rivelatore, il piano (001) parallelo alla superficie e [100] lungo la direzione di massima pendenza verso il basso. |
| Orientazione da un pattern EBSD misurato | Trova l’orientazione del silicio nel pattern EBSD C:\Users\me\Desktop\si.tif. 20 kV, campione inclinato di 70°, 0,05 mm per pixel, centro del pattern al 50% da sinistra e al 30% dall’alto, distanza dal rivelatore 15 mm. ([Dettagli](#ebsd-image)) |
| Penetrazione degli elettroni al SEM | A che profondità arrivano gli elettroni di un fascio a 15 kV che incide perpendicolarmente sulla superficie del quarzo? |
| Proseguire nelle finestre di ReciPro | Apri il simulatore STEM di ReciPro con le impostazioni usate per quell’immagine STEM. |

Puoi anche usare [i tuoi file CIF](#own-crystals) e [le tue macro](#own-macros).

### Condizioni di calcolo

- Specifica fin dall’inizio le condizioni importanti (tensione di accelerazione, spessore, semiangolo di convergenza ecc.). Per le altre valgono i valori predefiniti di ReciPro o quelli scelti dall’assistente IA.
- ReciPro restituisce anche le impostazioni usate e alcune **note** sui valori predefiniti e sui limiti del calcolo. Se la chat non le riporta, chiedi «Mostrami le impostazioni e le note di questo calcolo».
- Sono disponibili i cristalli standard (quarzo e silicio), circa 22 000 schede della banca dati di strutture cristalline **AMCSD** inclusa in ReciPro e i tuoi file CIF. Se cerchi una struttura specifica, indica il numero AMCSD, il gruppo spaziale, la temperatura o la pressione.

??? info "Scelta della scheda e parametri di spostamento atomico"

    - Le schede di una stessa fase sono ordinate in base a se la struttura è sperimentale o ricavata da un modello, a quanto la temperatura e la pressione si avvicinano ai valori richiesti (condizioni ambiente se non indicati) e alla disponibilità dei parametri di spostamento. I valori mancanti sono trattati come 298 K e 0 GPa. Di norma vengono proposti fino a cinque candidati. Un cristallo standard richiesto per nome ha la precedenza.
    - «Quartz» indica il quarzo destro (AMCSD 0006362). Per la forma enantiomorfa chiedi «left-handed quartz». Il cristallo standard «silicon» combina la struttura AMCSD 0012843 con il parametro di spostamento isotropo B = 0,4691 Å² a 293 K di Flensburg e Stewart (1999). Se richiedi direttamente la scheda AMCSD 0012843, ReciPro non aggiunge questo valore di B.
    - I siti privi di parametri di spostamento vengono calcolati con B = 0 (0,5 Å² per l’EBSD) e una nota lo segnala. Se nessun sito occupato ha un parametro di spostamento positivo, il calcolo delle immagini STEM non è disponibile per rivelatori con semiangolo interno maggiore o uguale al semiangolo di convergenza, come in HAADF. Per angoli interni minori ReciPro calcola l’immagine per un reticolo statico, senza diffusione termica diffusa (TDS).

### Calcoli lunghi

I calcoli STEM, CBED ed EBSD possono richiedere diversi minuti o più, a seconda delle condizioni. Se il risultato non compare, chiedi «Aspetta che il calcolo finisca e mostrami i risultati e le note». Il calcolo prosegue anche se chiudi la chat, e puoi chiedere più tardi «Elenca i calcoli eseguiti oggi da ReciPro» o «Annulla quel calcolo». Puoi anche recuperare i risultati con il `job_id` che ricevi all’inizio. Il riavvio del PC interrompe i calcoli in corso.

### Uso quantitativo dei risultati {#quantitative}

- I livelli di grigio e le dimensioni degli spot sono regolati per facilitare la lettura delle figure. Per confrontare le intensità usa i dati numerici (file CSV e array NumPy) nella [cartella dei risultati](#files).
- Varia un solo parametro alla volta e verifica che le intensità di interesse varino entro la tolleranza richiesta. Per lo STEM mantieni fisso il metodo e varia impostazioni come la risoluzione angolare ([accuratezza e limiti del calcolo STEM](../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy)).
- Verifica che la struttura cristallina e i parametri di spostamento siano adatti al campione.

??? info "Definizione delle intensità"

    | Calcolo | Intensità |
    |------|------|
    | SAED (dinamica) | Intensità \|ψ~g~\|² di ciascuna onda diffratta alla superficie di uscita, per un’onda incidente di ampiezza 1. Non si rinormalizza a ogni spessore. |
    | SAED (cinematica) | Quadrato del modulo del fattore di struttura per gli elettroni, \|F~g~\|², e intensità relativa alla riflessione più intensa nell’intero intervallo di calcolo. Senza ponderazione per errore di eccitazione o spessore. |
    | CBED | Intensità diffratta per ciascuna direzione di incidenza, per un’onda incidente di ampiezza 1. Nella figura i dischi sovrapposti vengono sommati (non si calcola l’interferenza). |
    | STEM | Frazione calcolata degli elettroni incidenti che raggiunge il rivelatore (somma della diffusione elastica e della diffusione termica diffusa). La parte elastica e quella termica diffusa sono restituite anche separatamente. |
    | HRTEM | Intensità relativa a quella incidente in assenza del campione e del diaframma dell’obiettivo. |
    | EBSD | Unità arbitrarie. |

---

## Usare i propri cristalli (CIF) {#own-crystals}

Indica il percorso completo di un file CIF sul PC (in Esplora file fai clic con il pulsante destro sul file e scegli **Copia come percorso**). Se i dati sono inediti, evita di allegare il file CIF alla chat. Chiedi all’assistente di usare lo strumento `import_input` di ReciPro senza leggere direttamente il contenuto del file.

> Usa ReciPro per leggere C:\Users\me\Desktop\sample.cif e calcolare il pattern SAED lungo [110] a 200 kV per uno spessore di 50 nm.

Per impostazione predefinita l’assistente IA riceve la formula chimica, il gruppo spaziale, i parametri di cella e dati simili, **ma non le coordinate atomiche, le figure o le intensità**. Per vedere le figure salvate, apri direttamente la [cartella dei risultati](#files). Per SAED, CBED, STEM e HRTEM puoi anche chiedere «Apri il risultato in ReciPro» per trasferire al simulatore tutte o parte delle impostazioni e ripetere il calcolo.

ReciPro conserva una copia della struttura sul PC, disponibile anche nelle chat successive. Puoi chiedere «Elenca i cristalli importati» o «Elimina la copia di questo cristallo». Se elimini la copia, il file CIF originale e le cartelle dei risultati (che possono contenere il percorso del file originale e `show_*.cif`) restano al loro posto. Per aprire con `show_result` un calcolo precedente su quel cristallo, importa di nuovo lo stesso blocco di dati dallo stesso file CIF.

??? info "File CIF leggibili"

    - Sono esclusi i file in rete e i file di dimensioni superiori a 8 MiB.
    - Se più blocchi di dati contengono sia i parametri di cella sia i siti atomici, specifica il numero del blocco (`block_index`, 1–1000). Conta dal primo blocco del file, compresi quelli senza struttura.
    - Il file deve contenere un simbolo di gruppo spaziale riconosciuto o l’elenco completo delle operazioni di simmetria. Il solo numero del gruppo spaziale non basta.
    - ReciPro segnala le eventuali correzioni dei parametri di cella imposte dal gruppo spaziale e le medie dei parametri di spostamento anisotropi richieste dalla simmetria del sito.
    - Per tutti gli atomi si usano i fattori di diffusione degli atomi neutri, anche per ioni come Fe³⁺.

### Scegliere quali dati inviare all’assistente IA

Se vuoi vedere le figure nella chat o limitare i dati trasmessi, crea un file di configurazione.

| Impostazione | Dati che l’assistente IA riceve sui tuoi cristalli |
|------|--------------|
| `by_origin` (predefinita) | Formula chimica, gruppo spaziale, parametri di cella, numero di siti atomici, tipi di parametri di spostamento e numero di siti con valori mancanti, alcune condizioni di calcolo e grandezze geometriche come distanze interplanari, angoli e posizioni dei picchi di diffrazione da polveri. Il calcolo delle traiettorie elettroniche restituisce anche proprietà del materiale, come densità e numero atomico medio, e statistiche della simulazione. Sono esclusi coordinate atomiche, fattori di struttura, figure e intensità. |
| `strict` | ID del cristallo, date e ore di importazione, numero di siti atomici, presenza di parametri di spostamento, ID e tipo di calcolo, ora della richiesta, stato, tempo trascorso, codici di errore e note (per quelle che potrebbero rivelare informazioni sulla struttura, solo un’indicazione della loro presenza). Per i tuoi cristalli non puoi usare strumenti come il calcolo delle distanze interplanari, l’indicizzazione, la diffrazione da polveri, lo stereogramma e le traiettorie elettroniche. |
| `all` | Ogni strumento può restituire la risposta completa, incluse, ove pertinenti, le coordinate atomiche, i fattori di struttura, le figure, le intensità e il percorso del file CIF originale. Per gli array NumPy e `manifest.json`, `job_result` fornisce solo i percorsi dei file. |

!!! warning "`all` vale anche per i risultati precedenti"
    L’impostazione vale per tutti gli assistenti IA e le chat dello stesso utente Windows, compresi i cristalli già importati e i risultati precedenti. I risultati dei cristalli standard e delle schede AMCSD incluse restano disponibili anche con `strict`, tranne le [orientazioni ricavate da pattern EBSD misurati](#ebsd-image). Ripristinare l’impostazione precedente non consente di ritirare i dati già inviati.

??? info "Come creare il file di configurazione"

    Crea il file indicato qui sotto con un editor di testo come Blocco note (controlla che il nome del file non termini con `.txt`). Se esiste già, modifica solo il valore di `return_policy`. Scegli uno dei tre valori della tabella precedente (l’esempio usa `strict`, che trasmette il minimo di informazioni). La modifica ha effetto dalla chiamata successiva a uno strumento di ReciPro.

    ```
    %LOCALAPPDATA%\ReciPro\Mcp\settings.json
    ```

    ```json
    { "return_policy": "strict" }
    ```

    ReciPro usa `by_origin` se il file manca o contiene solo `{}`. Se il file è illeggibile, o se `return_policy` è scritto male o il suo valore non è valido, per precauzione ReciPro usa `strict`.

L’impostazione regola solo le risposte di ReciPro. Un assistente IA che può aprire i file sul PC può anche leggere direttamente il file CIF e i risultati. I percorsi che scrivi nella chat vengono inviati così come sono: verifica che non contengano nomi di utenti o di campioni che vuoi tenere riservati.

---

## Orientazione da un pattern EBSD misurato {#ebsd-image}

ReciPro confronta un pattern EBSD misurato con pattern calcolati e trova l’orientazione cristallina che si adatta meglio. Indica il percorso completo dell’immagine e le condizioni di misura:

- fase cristallina, tensione di accelerazione e inclinazione del campione
- dimensione di un pixel sul rivelatore (larghezza del rivelatore ÷ larghezza dell’immagine)
- centro del pattern (dai bordi sinistro e superiore dell’immagine) e distanza tra campione e rivelatore. I programmi EBSD definiscono questi valori in modi diversi, quindi indica anche il nome del programma
- inclinazione del rivelatore, se lo schermo non è verticale (misurata dall’orizzontale: 90° = verticale, meno di 90° se lo schermo è rivolto leggermente verso l’alto)
- eventuale inversione destra-sinistra dell’immagine rispetto alla vista dal rivelatore verso il campione

Usa un’immagine in scala di grigi di un solo grano in formato TIFF (8, 16 o 32 bit), PNG, BMP o JPEG (8 bit), con 64–2048 pixel per lato e al massimo 32 MB. Non serve rimuovere il fondo. La posizione del rivelatore viene affinata insieme all’orientazione, fino a 4 mm lateralmente e in distanza e fino a 13 mm in verticale.

| Risultato | Significato |
|------|----------|
| `found` | Un’orientazione si adatta nettamente meglio delle altre. |
| `ambiguous` | L’orientazione non è accertata. Un’altra si adatta quasi altrettanto bene (confronta `comparison.png`, `comparison_2.png` ecc.), la posizione del rivelatore ha raggiunto il limite dell’intervallo (controlla il centro del pattern, la distanza e la dimensione del pixel) oppure l’adattamento non è abbastanza netto, per esempio per il rumore, per le troppo poche bande o per una fase sbagliata (usa una parte più ampia dell’immagine, confronta con altre fasi possibili o controlla in `indexed.png` che gli assi di zona cadano sugli incroci delle bande). |
| `not_found` | Nessuna orientazione si adatta in modo netto. Controlla la fase, le condizioni e la qualità dell’immagine. Se usi solo una piccola parte dell’immagine, ampliala. |

!!! warning "Anche condizioni errate possono dare `found`"
    Un solo pattern non permette sempre di riconoscere una fase sbagliata (soprattutto se di struttura simile), un’inclinazione errata o un’inversione destra-sinistra dell’immagine. Verifica questi dati separatamente. Se non sei sicuro della fase, chiedi l’orientazione con ciascuna fase possibile sulla stessa immagine e confronta lo scarto (RMSE): di norma è più basso con la fase corretta, anche se la differenza può essere piccola.

Con l’impostazione predefinita l’assistente IA riceve solo l’esito della tabella precedente, l’orientazione migliore con il suo scarto (RMSE) e la posizione del rivelatore, le dimensioni dell’immagine in pixel e il numero di pixel usati, e le impostazioni e le note del calcolo; con `strict` nemmeno questi dati. Lo stesso vale per i cristalli standard e le schede AMCSD, perché l’immagine è tua. Per confrontare le immagini apri `comparison.png` e `indexed.png` nella [cartella dei risultati](#files). La cartella conserva anche i valori dei pixel della tua immagine.

---

## File dei risultati {#files}

I risultati dei calcoli SAED, CBED, STEM, HRTEM ed EBSD e delle macro sono salvati in sottocartelle con il nome del `job_id` nella cartella seguente (incollala nella barra degli indirizzi di Esplora file). Puoi anche chiedere «Dov’è la cartella dei risultati?».

```
%LOCALAPPDATA%\ReciPro\Mcp\jobs\
```

Gli stereogrammi, le mappe di Kikuchi e i grafici delle traiettorie elettroniche non vengono salvati su file. Per i tuoi file CIF con `by_origin` non compaiono neppure nella chat: usa il simulatore corrispondente in ReciPro.

??? info "File nella cartella"

    | File | Contenuto |
    |----------|------|
    | `pattern.png` | Pattern di diffrazione SAED o CBED. Per una serie di spessori mostra l’ultimo |
    | `thickness_curves.png` | SAED (dinamica): intensità in funzione dello spessore, con più spessori. Mostra fino a cinque gruppi di curve ordinati per intensità massima nell’intera serie. Le riflessioni con andamento quasi identico condividono una curva e la legenda ne indica il numero (per esempio ×6) |
    | `reflections.csv` | Indici, distanza interplanare (nm), posizione nello spazio reciproco (nm⁻¹) e intensità delle riflessioni SAED. Nel calcolo dinamico riporta l’intensità a ogni spessore |
    | `bright_field.png` | Disco trasmesso CBED (000, campo chiaro) a ogni spessore |
    | `disks.csv`, `disks.npy` | Tabella delle intensità medie e massime di ciascun disco CBED e intensità di tutti i pixel dei dischi (array NumPy [spessore, disco, riga, colonna]). Per scegliere un disco usa `disk_index` nel CSV, contando da zero. I pixel esterni al disco valgono `NaN` |
    | `haadf.png` (`bf.png`, `abf.png` o `laadf.png` secondo il rivelatore; `stem.png`, per esempio, con angoli del rivelatore personalizzati) | Immagini STEM per ogni spessore e defocus, con un’unica scala di grigi per tutta la figura |
    | `components.png` | Immagini STEM del segnale totale, della componente elastica e della diffusione termica diffusa (TDS) all’ultimo spessore e al defocus più vicino a 0 (scale di grigi indipendenti) |
    | `haadf.npy` (il nome dipende dal rivelatore), `series.csv` | Valori numerici delle immagini STEM (array NumPy [spessore, defocus, componente, riga, colonna], con le componenti totale, elastica e TDS) e statistiche delle immagini, fra cui media, minimo e massimo. `rms_contrast` è il rapporto fra deviazione standard e media dell’intensità totale. `tds_fraction` è il rapporto fra intensità TDS media e intensità totale media |
    | `hrtem.png`, `hrtem.npy`, `images.csv` | HRTEM: le immagini con scale di grigi indipendenti (se variano sia lo spessore sia il defocus, le righe corrispondono allo spessore e le colonne al defocus; altrimenti da sinistra a destra e dall’alto in basso), i valori numerici delle immagini (array NumPy [spessore, defocus, riga, colonna]) e media, minimo, massimo e contrasto (max − min)/(max + min) di ciascuna immagine |
    | `pattern.png`, `pattern_flattened.png` (per più orientazioni, `pattern_1.png`, `pattern_1_flattened.png` ecc., oltre a `overview.png` e `overview_flattened.png`. Per impostazione predefinita si ricevono solo le viste d’insieme; per i singoli pattern indica il numero dell’orientazione) | Pattern EBSD calcolato e versione con correzione del fondo |
    | `patterns.npy`, `zone_axes.csv` | Intensità EBSD prima della correzione del fondo (array NumPy [orientazione, riga, colonna]) e posizioni degli assi di zona in ciascun pattern |
    | `comparison.png`, `indexed.png` (`comparison_2.png` ecc. per gli altri candidati) | Orientazione da un pattern EBSD, con l’immagine misurata accanto a quella adattata e l’immagine misurata con gli assi di zona |
    | `candidates.csv`, `measured.npy`, `fitted.npy`, `mask.npy` | Orientazione da un pattern EBSD, con la tabella dei candidati, l’immagine misurata, le immagini adattate (array NumPy [candidato, riga, colonna]) e i pixel usati (1) |
    | `macro.mcr`, `macro_request.json`, `output.txt`, `stderr.txt`, `macro_error.txt`, `work\` | Macro eseguita, argomenti, output di `print()`, messaggi di errore e file salvati dalla macro |
    | `show_*.cif`, `show_*.mcr` | Cristallo e macro usati per aprire il risultato in ReciPro |
    | `manifest.json` | Resoconto del calcolo con versione di ReciPro, condizioni richieste ed effettive, definizioni delle grandezze come l’intensità e hash dei file |
    | `error.json` | Descrizione dell’errore in caso di calcolo non riuscito |

---

## Risoluzione dei problemi

| Problema | Verifiche |
|------|----------|
| L’assistente IA non usa ReciPro | Scrivi «Usa ReciPro» nella richiesta. Se non basta, verifica che nella [finestra di integrazione IA](#register) compaia **Registrato**, poi riavvia l’assistente. |
| ReciPro è registrato ma non esegue i calcoli | Se `ReciPro.exe` è stato spostato, chiudi l’assistente IA e premi **Aggiorna**. |
| Non compare nessuna finestra di ReciPro | È normale, i calcoli si svolgono in background. Per SAED, CBED, STEM e HRTEM puoi chiedere «Apri il risultato in ReciPro» per aprire il simulatore. |
| Le figure del mio cristallo non compaiono nella chat | Per impostazione predefinita ReciPro non le invia all’assistente IA ([Usare i propri cristalli](#own-crystals)). |
| Non riesco a calcolare immagini HAADF-STEM | Almeno un sito occupato deve avere un parametro di spostamento positivo. Cerca un’altra scheda adatta alle tue condizioni, oppure aggiungi valori documentati al file CIF e importalo di nuovo. |
| Il calcolo non parte | Potrebbe essere in attesa (`queued`) che finisca un altro calcolo dello stesso gruppo ([Elenco degli strumenti](#tools)). Puoi chiedere «Elenca i calcoli in attesa» e «Annulla quel calcolo». |
| La prima ricerca è lenta o non riesce | Se la versione portatile si trova in OneDrive (per esempio sul desktop), fai clic con il pulsante destro sulla sua cartella e scegli **Conserva sempre su questo dispositivo**. |
| Il pulsante **Registra** è disabilitato (versione portatile) | Estrai tutto il contenuto dello ZIP in una cartella permanente e avvia ReciPro da lì. |
| Non riesco ad aggiornare ReciPro perché un file è in uso | Attendi la fine dei calcoli, chiudi l’assistente IA e procedi all’aggiornamento. |
| La causa non è chiara | Consulta `error.json` nella cartella dei risultati, se presente, e il registro MCP dell’assistente IA. |

---

## Autorizzare l’assistente IA a eseguire le tue macro {#own-macros}

L’assistente IA può eseguire anche le macro che hai salvato nell’[editor di macro](index.md). Una macro non può essere eseguita finché non la autorizzi.

!!! warning "Prima di autorizzare una macro"
    - La macro viene eseguita con i tuoi permessi e può leggere, modificare ed eliminare file. Autorizza solo macro di cui comprendi il funzionamento e che siano sicure per qualunque argomento fornito dall’assistente.
    - Anche con `strict` l’assistente IA può ottenere nomi e descrizioni delle macro autorizzate e nomi, tipi, valori predefiniti e descrizioni dei loro argomenti. Una macro che contiene `# mcp-return: output` trasmette anche l’output di `print()` con `by_origin` o `all`, compresi i dati dei tuoi cristalli. Evita di inserire informazioni riservate in entrambi.

1. In ReciPro apri l’editor con **Macro → Editor**. All’inizio della macro scrivi una descrizione e, se necessario, gli argomenti, come nell’esempio qui sotto. Inserisci un nome univoco di non più di 200 caratteri e premi **Add** (oppure **Replace** per modificare una macro già in elenco).
2. Apri **Opzioni → Integrazione IA (MCP)…** e premi **Macro…**.
3. Seleziona una macro nell’elenco, leggine il contenuto e spunta la relativa casella. Attiva quindi **Consenti all’IA di eseguire le macro spuntate qui sotto**. Non occorre riavviare l’assistente IA.

L’autorizzazione vale per tutti gli assistenti IA registrati. Se cambi il nome o il contenuto della macro, autorizzala di nuovo. Per revocare il permesso togli il segno di spunta (una macro già in esecuzione prosegue; chiedi separatamente all’assistente di interromperla).

??? example "Esempio di ricerca per distanza interplanare nell’elenco dei cristalli"

    Per ogni cristallo la macro cerca il piano (indici compresi tra −3 e 3) con distanza interplanare più vicina al valore indicato. Tralascia le riflessioni vietate dal gruppo spaziale e non calcola le intensità. **Con `by_origin` o `all`, l’assistente IA riceve i nomi dei cristalli, gli indici dei piani e gli scarti rispetto alla distanza interplanare richiesta.**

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

    Le righe che iniziano con `# mcp` vanno prima di qualsiasi altra istruzione.

    | Riga | Significato |
    |----|------|
    | `# mcp: description` | Descrive la funzione della macro (obbligatoria). Altre righe `# mcp:` continuano la descrizione. |
    | `# mcp-arg: name type default description` | Una riga per argomento. Nella macro leggi il valore con `mcp_args["name"]`. Il nome ammette fino a 40 caratteri fra lettere ASCII, cifre e trattini bassi e non inizia con una cifra. Fino a 32 argomenti. La descrizione è facoltativa. |
    | `# mcp-return: output` | Consente all’assistente IA di ricevere l’output di `print()`. Senza questa riga, o con `strict`, l’assistente conosce solo lo stato del calcolo e l’esito della macro. |

    Tipi di argomento, con un esempio di valore predefinito: `number` `3.34`, `integer` `5`, `boolean` `true`, `string` (testo) `"Quartz"`

??? info "Esecuzione della macro e dati trasmessi"

    - **Elenco dei cristalli e impostazioni**. La macro viene eseguita in una nuova istanza di ReciPro con l’elenco dei cristalli e le impostazioni dell’ultima chiusura del programma. Le modifiche che vi apporta la macro non vengono salvate.
    - **Prova della macro**: puoi eseguirla prima nell’editor (gli argomenti assumono i valori predefiniti e l’output di `print()` non viene visualizzato).
    - **Lunghezza dell’output**: sul PC vengono salvati al massimo i primi 1 000 000 di caratteri dell’output di `print()`. Se una macro con `# mcp-return: output` termina con successo, all’assistente IA vengono trasmessi al massimo i primi 20 000 caratteri. La trasmissione dipende, anche per le esecuzioni precedenti, dall’autorizzazione della macro e da `return_policy` al momento del recupero del risultato.
    - **Errori**: i messaggi di errore vengono salvati sul PC e non vengono inviati all’assistente IA.
    - **Salvataggio dei file**. I file salvati senza percorso completo finiscono in `work` nella cartella dei risultati. Specifica sempre il nome del file, come in `ReciPro.File.SaveText(text, "result.txt")`. Se si apre una finestra di scelta del file, la macro resta in attesa di una risposta che non arriverà.
    - **Limite di tempo**: la macro viene interrotta 10 minuti (valore predefinito) dopo l’avvio del ReciPro che la esegue. Al momento della richiesta l’assistente può impostare `timeout_minutes` fra 0,1 e 60, ma non può prorogarlo durante l’esecuzione. Una macro interrotta può avere già modificato dei file.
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

    Per Claude Desktop modifica `claude_desktop_config.json`, che si apre da **Settings → Developer → Edit Config**. Per Antigravity modifica `%USERPROFILE%\.gemini\config\mcp_config.json`. L’esempio è per un file nuovo. Se `mcpServers` esiste già, aggiungi al suo interno la voce `recipro`. Sostituisci `<you>` con il tuo nome utente. In JSON scrivi due volte ciascun `\`.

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

Gli strumenti di ReciPro usati dall’assistente IA, con i valori predefiniti e gli intervalli ammessi. Di norma non serve conoscerne i nomi.

??? info "Ricerca, analisi e rappresentazione dei cristalli"

    | Strumento | Funzione |
    |------|----------|
    | `resolve_crystal` | Cerca un cristallo per nome, formula chimica o numero AMCSD (per esempio "amcsd:0000501") e restituisce il `crystal_id` usato dagli altri strumenti. Per alcuni cristalli, come quarzo e silicio, riconosce anche i nomi giapponesi. Se alla stessa formula corrispondono più fasi (come per SiO₂), propone candidati per ciascuna fase. |
    | `search_crystals` | Filtra le schede AMCSD per nome del minerale, elementi, gruppo spaziale, parametri di cella, densità, temperatura e pressione, riferimento bibliografico, distanze interplanari e struttura dedotta dalle coordinate atomiche (gruppi come CO₃ o tetraedri SiO₄, classe dei silicati), e restituisce il numero di corrispondenze e un elenco. L’elenco contiene di norma 50 schede, fino a 500 (`limit` 0 per il solo conteggio). |
    | `import_input` | Legge un file CIF dal PC e restituisce un `crystal_id`. `list_imported_crystals` elenca i cristalli importati. |
    | `forget_imported_crystal` | Elimina la copia importata e i file scritti da `crystal_structure`, tranne quelli modificati o in uso. |
    | `crystal_structure` | Restituisce la cella elementare, il gruppo spaziale e i siti atomici (coordinate, occupazione, lettera di Wyckoff, simmetria del sito e parametri di spostamento) e salva `structure.cif` e `atoms.csv` sotto `%LOCALAPPDATA%\ReciPro\Mcp\structures\`. |
    | `crystal_geometry` | Distanza interplanare, angolo di Bragg, regola di estinzione, piani equivalenti e fattori di struttura (elettroni e raggi X) dei piani (hkl), periodo e direzioni equivalenti di [uvw], angoli fra piani e direzioni e assi di zona. |
    | `index_spot_pattern` | Propone assi di zona e indici per i cristalli indicati (fino a otto), a partire dalle distanze interplanari (Å) di due spot nella stessa zona di Laue di ordine zero e dall’angolo fra gli spot (in gradi) con vertice sul fascio diretto. Più cristalli vengono ordinati per accordo con le misure. |
    | `holder_tilt` | Restituisce i valori di Inclinazione X e Inclinazione Y che allineano al fascio l’asse di zona scelto con un portacampioni a doppia inclinazione. Specifica l’orientazione attuale tramite un pattern calcolato oppure indica le direzioni di due spot di indici noti (0° verso destra sullo schermo, angoli crescenti in senso antiorario) e le inclinazioni attuali. Il calcolo è lo stesso della [simulazione del portacampioni TEM](../7-diffraction-simulator/index.md). I candidati includono gli assi equivalenti per simmetria di Laue e la direzione opposta (imposta `include_equivalent` su `false` per la sola direzione indicata). `tilt_x_direction_deg` è la direzione in cui si sposta il fascio sul cristallo all’aumentare di Inclinazione X, a 90° dall’asse di rotazione. Prima di usare il risultato, verifica i limiti e i versi di inclinazione del portacampioni e le eventuali rotazioni o inversioni del pattern. |
    | `powder_pattern` | Posizioni, distanze interplanari, intensità relative e molteplicità dei picchi di diffrazione da polveri (raggi X, neutroni, elettroni). Le intensità sono cinematiche. Per i raggi X includono il fattore di Lorentz-polarizzazione e, di norma, la dispersione anomala (se non si può calcolare, viene omessa e una nota lo segnala). |
    | `stereonet` | Traccia lo stereogramma dei poli dei piani e delle direzioni (reticolo di Wulff equiangolo o di Schmidt equivalente). Puoi anche specificare il centro e la direzione verso l’alto e aggiungere i piani equivalenti e i cerchi di zona. |
    | `kikuchi_map` | Mostra le bande di Kikuchi intorno a un asse di zona e le posizioni degli assi di zona vicini. Il grado di annerimento delle linee dipende dai fattori di struttura, non dal contrasto reale delle bande. Dopo il confronto con il pattern sperimentale puoi passare l’orientazione così determinata a `holder_tilt`. |
    | `electron_trajectory` | Simula le traiettorie elettroniche in un campione al SEM (metodo Monte Carlo, 5–30 kV). Restituisce il 50°, il 90° e il 95° percentile delle distribuzioni della profondità massima di penetrazione, della profondità e dell’estensione laterale delle perdite di energia e della profondità raggiunta dagli elettroni retrodiffusi. Fornisce anche il coefficiente di retrodiffusione e un grafico delle traiettorie. Assume un campione piano, omogeneo e spesso, senza incanalamento. Il tracciamento termina a 2 keV e l’energia residua è esclusa dalle distribuzioni delle perdite di energia. La profondità massima raggiunta dagli elettroni retrodiffusi è diversa dalla profondità di informazione EBSD. I valori variano leggermente da una simulazione all’altra. |

??? info "Calcoli in background"

    Indica spessore e defocus (nm; un defocus negativo indica sottofuoco) come valore singolo o come valore iniziale, valore finale e passo positivo. Gli estremi sono inclusi e la loro differenza deve essere un multiplo intero del passo. Le immagini STEM e HRTEM sono quadrate, con 8–512 pixel per lato e un massimo di 4 194 304 pixel per l’intera serie.

    | Strumento | Calcolo | Principali valori predefiniti e intervalli |
    |------|----------|----------|
    | `simulate_saed` | Pattern SAED e intensità in funzione dello spessore (metodo delle onde di Bloch). Con `kinematical` calcola un pattern cinematico dai fattori di struttura della zona di Laue di ordine zero | 200 kV. Il calcolo dinamico usa 240 fasci (`beams` 8–1000) e uno spessore di 50 nm. Ammette fino a 1001 spessori. Il modello cinematico ignora numero di fasci e spessore e usa come lunghezza massima dei vettori reciproci 10 nm⁻¹ (`g_max_nm_inv` 1–50) salvo diversa indicazione. Con `reflections` puoi scegliere fino a 64 riflessioni per la tabella e le curve |
    | `simulate_cbed` | Pattern CBED e intensità di ogni disco (metodo delle onde di Bloch) | 200 kV, semiangolo di convergenza 6 mrad, risoluzione dei dischi 0,1 mrad/px, 64 fasci (8–1000), spessore 50 nm. Fino a 41 spessori, 2–600 pixel sul diametro del disco e al massimo 2 GiB stimati per l’array delle ampiezze. Verifica in `direction_spacing_mrad` il passo effettivo fra le direzioni di incidenza |
    | `simulate_stem` | Immagini STEM (diffusione elastica e TDS) per un rivelatore alla volta | 200 kV, HAADF, semiangolo di convergenza 25 mrad, risoluzione angolare automatica, nessuna aberrazione, spessore 20 nm, campo 2 nm, pixel di 0,01 nm. Specifica `detector`, BF (0–5 mrad), ABF (12–24 mrad), LAADF (26–60 mrad) o HAADF (80–250 mrad), oppure `detector_mrad` con angoli personalizzati (0 ≤ angolo interno < angolo esterno ≤ 1000 mrad). `method` imposta il [metodo di calcolo](../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods) (valore predefinito `auto`). `per_direction` accetta anche `beams` (valore predefinito 80, intervallo 8–1000). Fino a 21 spessori e 21 valori di defocus, per un massimo di 64 immagini in totale. Per le mappe EDX usa la finestra STEM o una macro. |
    | `simulate_hrtem` | Immagini HRTEM, risoluzione puntuale e limite di informazione | 200 kV, Cs 1 mm, Cc 1,4 mm, dispersione di energia 0,8 eV, diaframma dell’obiettivo 12 mrad, defocus di Scherzer, 80 fasci (8–1000), spessore 20 nm, campo visivo 2 nm, pixel di 0,01 nm. Il modello predefinito è quello lineare (`coherence_model` può valere `linear` o `tcc`). Fino a 21 spessori e 21 valori di defocus, per un massimo di 64 immagini in totale |
    | `simulate_ebsd` | Pattern EBSD con lo stesso metodo del [simulatore EBSD](../12-ebsd-simulation.md). Per ogni orientazione indica il piano parallelo alla superficie del campione e la direzione di massima pendenza verso il basso | 20 kV, inclinazione del campione −70° (stesso segno del simulatore EBSD, equivalente a +70° in `electron_trajectory`), 32 fasci per direzione nel master pattern (16–128), master pattern di 256 × 256 punti (128, 256, 384 o 512; 384 nel simulatore EBSD), rivelatore da 400 × 400 pixel, 2 milioni di elettroni incidenti. Fino a 12 orientazioni alla volta |
    | `fit_ebsd_orientation` | [Orientazione cristallina da un pattern EBSD misurato](#ebsd-image) | 20 kV, inclinazione del campione −70°, inclinazione del rivelatore 90° (schermo verticale), affinamento della posizione del rivelatore (`refine_detector`), 32 fasci per direzione nel master pattern (16–128), master pattern di 384 × 384 punti (128, 256, 384 o 512), 2 milioni di elettroni incidenti. `mask_circle` limita il confronto a un cerchio dell’immagine |
    | `run_saved_macro` | Esegue una [macro autorizzata](#own-macros) fra quelle elencate da `list_saved_macros` | Limite di tempo di 10 minuti (`timeout_minutes` 0,1–60) |

    I calcoli vengono eseguiti uno alla volta in ciascuno di tre gruppi: (1) SAED e HRTEM, (2) CBED, STEM ed EBSD e (3) le macro. I gruppi procedono in parallelo. Possono esserci al massimo 32 calcoli fra quelli in attesa e quelli in esecuzione.

??? info "Gestione dei calcoli"

    | Strumento | Funzione |
    |------|----------|
    | `job_status` | Stato di avanzamento di un calcolo. Di norma attende fino a 10 secondi che il calcolo finisca (`wait_s` 0–50 secondi). |
    | `job_result` | Riepilogo, figure e tabella di un calcolo terminato. Le tabelle hanno di norma 200 righe, fino a 1000 per chiamata (`offset` per le successive). Usa `artifact_id` per richiedere una figura specifica. |
    | `job_list` | Calcoli salvati sul PC, dal più recente (20 per impostazione predefinita, fino a 100). Imposta `state` su `active` per vedere solo quelli non terminati. |
    | `job_cancel` | Annulla un calcolo. `cancelling` indica che la richiesta è stata accettata, `cancelled` che il calcolo si è arrestato. |
    | `show_result` | Apre un simulatore di ReciPro con il cristallo e le condizioni di un calcolo terminato (SAED, CBED, STEM, HRTEM). Il calcolo viene ripetuto, quindi i risultati possono differire da quelli salvati. Per la SAED dinamica usa l’ultimo spessore della serie. Il calcolo HRTEM parte automaticamente se le impostazioni si possono trasferire fedelmente. Per lo STEM premi **Simula**. Per la CBED si trasferiscono solo il cristallo, l’orientazione e la tensione di accelerazione: passa al fascio convergente e inserisci di nuovo le impostazioni. Alla chiusura questa istanza di ReciPro non salva le impostazioni e l’elenco dei cristalli. Le macro modificate vengono salvate. |
    | `check_for_updates` | Indica se è disponibile una versione più recente di ReciPro. Non la scarica e non la installa. |

Per SAED, CBED, STEM e HRTEM il valore predefinito di `zone` è [001]. L’asse di zona punta verso l’osservatore (+Z) e gli elettroni viaggiano lungo −Z. Per i cristalli in assi esagonali (a = b, α = β = 90°, γ = 120°) puoi anche usare quattro indici [UVTW], dove U + V + T = 0, per esempio [0001]. Usa tre indici per `up_hkl` e per `reflections` della SAED.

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
