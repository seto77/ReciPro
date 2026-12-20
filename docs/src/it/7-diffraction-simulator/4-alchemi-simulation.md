# Simulazione ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **quale sito occupa un drogante** misurando le rese di raggi X caratteristici mentre il cristallo viene inclinato lungo una fila sistematica, e leggendo la dipendenza dall'orientazione. Il simulatore ALCHEMI di ReciPro calcola la **curva di rocking (resa di ionizzazione in funzione dell'orientazione)** a partire da una struttura cristallina e da un insieme di ipotesi di sito.

> **Questa funzione è in anteprima.** La v1 esegue **solo il calcolo diretto unidimensionale**; l'adattamento ai dati sperimentali e la mappa 2D (2D-HARECXS) non sono implementati (quelle schede sono nascoste). **Per quanto ne sanno gli autori, non esiste alcun altro simulatore diretto ALCHEMI disponibile pubblicamente.** Leggere [Ambito di validità e limiti noti](#ambito-di-validità-e-limiti-noti) prima di usare i risultati in modo quantitativo.

Si apre dal menu **Opzioni** del [Simulatore di diffrazione](index.md) → **Simulatore ALCHEMI...**

Condizioni GUI: Sorgente d'onda = Elettroni (cristallo, tensione di accelerazione e orientazione provengono dal simulatore di diffrazione padre). Con un'altra sorgente la finestra si apre comunque, ma la lettura di θ_B e **Simula** mostrano solo l'avviso *ALCHEMI è solo per elettroni. Impostare la sorgente del simulatore di diffrazione su Elettroni.* <!-- 261105Cl 監査: FormALCHEMI.cs NotElectronNotice (6ae7a85) -->

![Simulatore ALCHEMI](../../assets/cap-it-auto/FormALCHEMI.png)

La finestra ha **le impostazioni a sinistra** (scansione, spessore, calcolo, canali di ionizzazione, ipotesi di sito) e **il risultato a destra** (scheda Curva).

---

## Che cosa viene calcolato

Per ogni direzione di incidenza, ReciPro calcola il campo d'onda nel cristallo con il metodo delle onde di Bloch. Per ogni coppia di sito e canale di ionizzazione, integra analiticamente la resa di ionizzazione per elettrone incidente fino allo spessore $t$. La resa è la somma di due componenti.

- La **resa da canalizzazione** deriva dall'ionizzazione che il campo di Bloch coerente produce negli atomi di ciascun sito. Il calcolo usa le sezioni d'urto totali di ionizzazione del modello **Bote–Salvat**, i fattori di forma di ionizzazione normalizzati delle tabelle DHFS generate da **Temari** (le stesse di [STEM-EDX](../9-hrtem-stem-simulator/2-stem-simulation.md)) e i fattori di Debye-Waller, che tengono conto anche degli spostamenti atomici anisotropi. Ciò corrisponde all'**approssimazione del fattore di forma locale** di ICSC (Oxley & Allen 2003).
- La **componente decanalizzata** è prodotta dagli elettroni sottratti al campo coerente dall'assorbimento termico diffuso. Questi elettroni proseguono in direzioni casuali e ionizzano gli atomi lungo lo spessore rimanente.

Le formule e le definizioni dei simboli sono riportate in [A3.6. Calcolo ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

### Componente decanalizzata

Deselezionando **Includi la componente decanalizzata** nel riquadro **Calcolo** si esclude questo termine. A seconda dello spessore, il suo contributo alla resa totale può raggiungere diverse decine di punti percentuali. Ometterlo può far sovrastimare il contrasto fra siti dopo la normalizzazione.

### Grandezza in uscita {#output-quantity}

Per un canale di guscio la grandezza primaria è il **numero di lacune di guscio interno generate per elettrone incidente**; la conversione in fotoni X (resa di fluorescenza e ramificazione delle righe) non è applicata. Per una serie di righe X (Kα, Kβ, Lα, Lβ, Mα), elencata dopo i gusci in **Canali di ionizzazione** e non spuntata per impostazione predefinita, è il **numero di fotoni X generati per elettrone incidente** (in tutte le direzioni): le rese di fluorescenza, le cascate Coster–Kronig e radiative e la ramificazione delle righe di xraylib 4.2.1 sono applicate, e la cascata Auger non è inclusa. **L'autoassorbimento dei raggi X nel campione e l'efficienza e l'angolo solido del rivelatore NON sono applicati in NESSUNO dei due casi.**

⚠ **Né le lacune né i fotoni generati sono conteggi.** Tra le lacune e un'intensità EDX misurata restano altri tre stadi — atomico, del campione e strumentale. Per un canale di guscio ReciPro non ne esegue nessuno, per una serie di righe solo lo stadio 1 (senza la cascata Auger).

1. **lacuna → fotone** : resa di fluorescenza e ramificazione delle righe del guscio
2. **fotone → fotone che esce dal campione** : autoassorbimento dei raggi X, che dipende dalla **profondità a cui il fotone è stato creato** e dall'angolo di uscita
3. **fotone → conteggio** : efficienza del rivelatore, angolo solido ed elaborazione dello spettro

In particolare lo stadio 2 non si recupera a posteriori moltiplicando la curva finita per un unico fattore di assorbimento: occorrerebbe prima risolvere la resa in profondità. Confrontare queste curve con intensità misurate, fattori k o composizioni richiede quindi di eseguire fuori da ReciPro gli stadi che ReciPro non esegue: tutti e tre per un canale di guscio e, per una serie di righe, gli stadi 2 e 3 e la cascata Auger dello stadio 1.

La normalizzazione ICP divide ogni curva per la sua media sulla scansione. Gli effetti degli stadi 1 e 3 e dell'assorbimento si eliminano quando agiscono come **fattori moltiplicativi indipendenti dall'orientazione**, anche per righe di energia molto diversa. Un fondo additivo o picchi sovrapposti possono invece influire sulla curva normalizzata. **L'autoassorbimento in genere non si elimina**. La canalizzazione modifica la distribuzione in profondità delle lacune prodotte, quindi la frazione assorbita varia lungo la scansione anche dopo la normalizzazione. Scegliere righe di energia simile aiuta a ridurre questo effetto residuo.

---

## Riquadro sinistro: impostazioni

### Scansione di rocking

| Voce | Descrizione | Predefinito |
|------|-------------|-------------|
| **Fila g = ( h k l )** | Fila sistematica da percorrere, indicata con gli indici di riflesso $(h\,k\,l)$ del suo vettore del reticolo reciproco $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ — non una direzione $[u\,v\,w]$. L'asse di inclinazione è preso perpendicolare sia al fascio sia a questo $\mathbf{g}$, così la scansione attraversa le condizioni di Bragg di questa fila | (1 0 0) |
| **Intervallo  ±** | Semiampiezza della scansione in inclinazione (mrad). Gli avvisi si riferiscono all'ampiezza totale. Oltre 10 mrad verificare la convergenza con la base ampliata. Oltre 30 mrad si esce dall'intervallo garantito dalla v1 per la base fissa. Il valore predefinito di ±8 mrad supera già la prima soglia | 8 mrad |
| **Punti** | Numero di punti della scansione (3–1001) | 101 |

La riga sottostante indica l'angolo di Bragg $\theta_B$ della fila selezionata, la semiampiezza della scansione in unità di $\theta_B$ e il passo di inclinazione. Permette quindi di valutare l'estensione della scansione prima di avviarla.

⚠ **Il valore predefinito di ±8 mrad è un comodo punto di partenza, non un ottimo di letteratura.** La rassegna di Jones (2002) non prescrive alcuna ampiezza numerica di scansione in mrad, e i limiti superiori citati nella tabella qui sopra sono limiti della numerica della v1, non raccomandazioni. Valutate l'ampiezza in unità di $\theta_B$ (è quanto riporta la riga sotto la tabella) e sceglietela in modo che le caratteristiche dinamiche che intendete confrontare cadano dentro la scansione.

⚠ Per la condizione ottimale di fila sistematica, Jones indica che il **semiangolo di convergenza del cono incidente** può arrivare a **circa l'angolo di Bragg**. Il campo **Allargamento angolare** nel riquadro **Calcolo** richiede la larghezza a metà altezza di una gaussiana. L'indicazione di Jones **non** prescrive una semiampiezza per la scansione di rocking. Si tratta di grandezze distinte.

### Spessore

Indicare inizio, fine e passo (nm). **Tutti gli spessori vengono calcolati insieme in una sola esecuzione**, e il risultato si commuta con la casella **Spessore** sotto la curva (i pulsanti di scorrimento passano in rassegna gli spessori calcolati; un valore digitato viene portato al più vicino). Se inizio e fine danno un solo spessore non c'è nulla da commutare e la casella è disabilitata.

Il contrasto di sito cambia molto — e può perfino invertire segno — tra campioni sottili e spessi, quindi verificare più spessori prima di trarre conclusioni. Per questo il selettore di spessore sta direttamente sotto la curva.

### Calcolo

| Voce | Descrizione | Predefinito |
|------|-------------|-------------|
| **Onde diffr. max.** | Numero richiesto di fasci diffratti per orientazione (1–1600). In caso di parità alla soglia di selezione, il numero effettivo può essere maggiore. Il calcolo usa l'unione delle riflessioni selezionate lungo l'intera scansione | 120 |
| **Risolutore** | Motore di calcolo del problema agli autovalori: **Nativo** (Eigen C++) o **Gestito** (.NET). Dove il risolutore nativo non è disponibile, la scelta è fissata su Gestito | Nativo |
| **Includi la componente decanalizzata** | Se aggiungere la componente decanalizzata ($Y_\text{dech}$ in [A3.6](../appendix/a3-bloch-wave/alchemi.md)) | attivo |
| **Allargamento angolare** | Convolve la curva con l'allargamento angolare del fascio incidente: **Nessuno** o **Gaussian** con una larghezza a metà altezza in mrad. È una post-elaborazione sull'asse delle orientazioni, applicata **prima** della normalizzazione di visualizzazione | Nessuno |

Il limite di 1600 fasci in ingresso è stato scelto tenendo conto dell'intervallo tabulato $s \le 16\ \text{Å}^{-1}$. In una prova su β-AlCo, richiedendo 1600 fasci si è ottenuto un limite superiore di circa 10,5 Å⁻¹. In altre condizioni si può superare l'intervallo tabulato. La prima riga del riquadro di [diagnostica della base](#diagnostica-della-base) sotto il grafico riporta il limite superiore stimato per la base selezionata.

### Canali di ionizzazione

L'elenco mostra i gusci e le serie di righe X caratteristiche disponibili per gli elementi del cristallo corrente. Ogni riga si legge `elemento (Z) guscio   energia di soglia   U = sovratensione`, con una nota tra parentesi nei casi che richiedono cautela.

- I canali che **non possono essere eccitati** (l'energia incidente è sotto la soglia di assorbimento) o che cadono **fuori dall'intervallo tabulato di energia incidente** sono elencati con la motivazione e non possono essere selezionati
- I canali la cui sovratensione $U = E_0/E_\text{soglia}$ è inferiore a 1,2 portano un avviso, perché lì la sezione d'urto è meno affidabile

### Ipotesi di sito

Elenco dei siti atomici la cui resa è calcolata separatamente, mostrati come `etichetta elemento (x, y, z) ×molteplicità Occ occupazione`.

⚠ **Nell'approssimazione a tracciante un canale può essere abbinato a qualsiasi sito.** Abbinare il canale di ionizzazione di un drogante alla geometria di un sito ospite (posizione, ADP, occupazione) è l'uso previsto; limitare l'abbinamento agli elementi coincidenti sarebbe sbagliato. Vengono calcolate **tutte le combinazioni** dei canali e dei siti selezionati.

### Simula / Ferma

**Simula** avvia la scansione. L'avanzamento è riportato nella barra di stato in cinque fasi (risoluzione dei dati di ionizzazione → costruzione della base unione → costruzione delle matrici di ionizzazione → risoluzione delle orientazioni → verifica della base ampliata), e **Ferma** interrompe in qualsiasi momento. Se la fila **g** è parallela al fascio, la scansione non può inclinarla attraverso le sue condizioni di Bragg; **Simula** allora riporta solo questo motivo nella barra di stato. <!-- 261105Cl 監査: FormALCHEMI.cs BuildRequest (732813e) -->

---

## Riquadro destro: scheda Curva

Al termine del calcolo viene tracciata una curva per ogni coppia sito × canale. La legenda si legge `etichetta di sito / canale`. Se in seguito si cambia il cristallo o la tensione di accelerazione (anche a finestra chiusa), le curve, la diagnostica e la scelta dello spessore vengono cancellate e la riga di stato ne indica il motivo. <!-- 261106Cl 作者の決定 ALCHEMI -->

| Voce | Descrizione |
|------|-------------|
| **Spessore** | Seleziona lo spessore visualizzato; i pulsanti di scorrimento passano in rassegna gli spessori calcolati e un valore digitato viene portato al più vicino (non viene ricalcolato nulla) |
| **Normalizzazione** | **Media della scansione (ICP)** = dividere per la media su tutta la scansione (la grandezza normalmente usata in ALCHEMI) / **Massimo = 1** / **Grezzo (per elettrone)** |
| **Asse X** | Commuta tra **mrad** e **θ_B** (in unità dell'angolo di Bragg della fila percorsa) |
| **Condizioni di Bragg** | Traccia linee verticali a $\theta = n\,\theta_B$ |
| **Esporta CSV** | Scrive le curve grezze per ogni orientazione, spessore, sito e canale in un file CSV ([sotto](#esportazione-csv)) |

⚠ **La normalizzazione è solo una trasformazione di visualizzazione.** La grandezza memorizzata è il numero di lacune generate per elettrone incidente per un canale di guscio e il numero di fotoni X generati per elettrone incidente per una serie di righe, e **Massimo = 1 serve solo per la visualizzazione**: non va usato come riferimento ICP.

### Contrasto e correlazione

Le ultime righe della casella di diagnostica in sola lettura sotto la curva (scorrere per leggere il resto del testo, che si può selezionare e copiare) riportano, per ogni serie, il **contrasto** $(\max-\min)/\text{media}$ e il **coefficiente di correlazione** $r$ rispetto alla prima serie. Se due serie hanno $r$ vicino a $+1$, la dipendenza dall'orientazione è simile. Può quindi essere difficile distinguere i contributi dei due siti sulla sola base di questi dati.

### Diagnostica della base

Le prime righe della casella di diagnostica riportano lo stato della base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ idoneità al fit NON valutata (la v1 non certifica fit quantitativi di occupazione)
⚠ Experimental: confrontato solo con un codice multislice (beta-AlCo [001], 250 keV)
```

- **basis N (solo centro + aggiunti dall'unione)** : dimensione dell'unione vera dei riflessi su tutte le orientazioni della scansione
- **s ≤ … Å⁻¹** indica un limite superiore per l'argomento $s$ del fattore di forma, stimato dalla lunghezza del vettore più lungo del reticolo reciproco incluso nella base.
- **expanded-basis** è un **indicatore indiretto dell'errore di convergenza**. Il numero richiesto di fasci per orientazione viene moltiplicato per 1,25 e si ricostruisce l'unione delle basi. Si ricalcolano le rese al punto centrale e ai due estremi della scansione. L'indicatore è il rapporto fra la massima differenza in valore assoluto e il massimo valore assoluto delle rese ricalcolate, considerando tutti i confronti.
- **idoneità al fit** risulta sempre **NON valutata** nella v1. L'indicatore presenta tre limiti. Il denominatore è il massimo
  valore assoluto della resa ricalcolata fra tutti i confronti, le rese non sono normalizzate e la differenza può risultare nulla se la base selezionata
  non si amplia effettivamente. Dichiarare il risultato idoneo al fit rischierebbe quindi di dare una falsa sicurezza.
- **Experimental** : ogni esecuzione porta questa etichetta insieme all'ambito verificato, perché solo β-AlCo è stato controllato quantitativamente

⚠ **La v1 non certifica l'idoneità al fit quantitativo delle occupazioni.** Valori più piccoli dell'indicatore sono preferibili, ma il valore mostrato non è un criterio di accettazione. L'indicatore usa le **rese non normalizzate**. Dopo la divisione per la media sulla scansione, le variazioni dell'ICP possono essere maggiori o minori.

Nelle situazioni seguenti vengono aggiunti ulteriori avvisi come righe separate (ciascuna preceduta da ⚠) nella casella di diagnostica.

- **Tensione di accelerazione da 30 kV a meno di 80 kV**. In questo intervallo la tabella dei fattori di forma non garantisce $s$ fino a $16\ \text{Å}^{-1}$. Questa limitazione non ha effetto finché il valore di $s$ richiesto dalla base rimane nell'intervallo certificato, quindi è un **avviso, non un rifiuto**
- **Troncamento del fattore di forma** : dove $F(s)$ oltre l'intervallo certificato è stato troncato a zero, **il limite di errore risultante $|F| \le \varepsilon$ è mostrato numericamente**. Nulla viene estrapolato in silenzio

---

## Esportazione CSV {#esportazione-csv}

**Esporta CSV** scrive una tabella in formato lungo preceduta da un'intestazione nel formato `# key: value` (qui abbreviata). L'intestazione è pensata perché il solo file dichiari le condizioni necessarie a riprodurlo; `scan_origin_rotation_matrix` registra l'orientazione del cristallo all'origine della scansione (inclinazione 0) come matrice di rotazione per righe (row-major). <!-- 261105Cl 監査: FormALCHEMI.cs buttonExport_Click の Key("scan_origin_rotation_matrix", ...) -->

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# model: LocalFormFactor (local form-factor approximation; NOT the two-momentum MDFF)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# cell_nm: a 0.808000 b 0.808000 c 0.808000 alpha 90.0000 beta 90.0000 gamma 90.0000 deg
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# processing_order: forward yield -> angular spread convolution -> (display normalization, NOT applied to these columns)
# basis: 202 beams (120 centre-only + 82 added by the union), hash 1F3A...
# expanded_basis_max_rel_diff: 9.500e-004
# fit_eligibility: NotEvaluated (v1 does not certify quantitative occupancy fits; raw diagnostic AcceptedForFit=True at tolerance 3e-3)
# occupancy_coupling: Tracer (dilute limit; site responses may be combined linearly). VCA is not implemented
# verification: Experimental. Quantitatively verified only for beta-AlCo [001] at 250 keV (Al-K / Co-K / Co-L). ...
# not_modelled: X-ray self-absorption, detector efficiency and solid angle, fluorescence yield and line branching, background, specimen thickness distribution, specimen bending
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# site[AlM]: atom indices 0, occupancy from the crystal
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` / `dechannelled` / `total` sono memorizzati separatamente, così **il contributo della componente decanalizzata può essere valutato a posteriori**. Le colonne `*_conv` compaiono solo con l'allargamento angolare attivo e contengono le curve convolute: il file porta quindi sia il risultato grezzo riproducibile sia quello da confrontare con un esperimento. I valori sono grezzi (per elettrone incidente) e non passano per la normalizzazione di visualizzazione; il separatore decimale è sempre il punto.

---

## Ambito di validità e limiti noti

«Calcolabile» e «verificato quantitativamente» sono due cose diverse. Questa sezione riguarda la seconda.

### Nessuna accuratezza ±% generale — tre cose da tenere distinte

ReciPro **non** dichiara deliberatamente un'accuratezza generale del tipo «occupazioni di sito a ±N %». Nemmeno la rassegna di Jones (2002) riporta un errore di occupazione universale, e i numeri pubblicati di quella forma appartengono a un sistema misurato con una procedura: non sono una proprietà del metodo, tanto meno di questo simulatore.

Nel giudicare un risultato, tenete distinte tre cose diverse.

**Precisione** : quanto è riproducibile il numero — statistica di conteggio, la barra d'errore restituita da una regressione, la dispersione tra ripetizioni. Un residuo di fit piccolo, o un coefficiente di correlazione vicino a 1, non stabilisce di per sé che il modello sia giusto. Nel caso discusso da Jones, aggiungere una costante libera al fit ne ha migliorato la precisione senza dimostrare una migliore accuratezza.

**Distorsione del modello** : l'errore sistematico del calcolo diretto stesso — la mancata correlazione di sito del termine decanalizzato, l'approssimazione del fattore di forma locale, l'assenza di distribuzione di spessore e di curvatura (tutto più sotto). La fisica mancante di questo tipo non si riduce raccogliendo più conteggi o aggiungendo punti di scansione. (Allargare la base è un'altra cosa: riduce l'errore **numerico** di troncamento, che la [diagnostica della base](#diagnostica-della-base) riporta separatamente.)

**Verifiche indipendenti** : l'accordo con qualcosa che non condivide le stesse ipotesi — e ce ne sono due livelli. Il confronto con un'**implementazione** formulata in modo indipendente (codice contro codice) mette alla prova la formulazione e la programmazione; è ciò che è stato fatto qui, per un sistema. Il confronto con l'**esperimento**, che è quello che mette la fisica alla prova della realtà, non è stato fatto.

### Ambito verificato quantitativamente

Solo **β-AlCo [001] a 250 keV, canali Al-K / Co-K / Co-L**. Il confronto iniziale ha usato la versione v3 dei dati dei fattori di forma e un calcolo multislice indipendente con fononi congelati (py_multislice). I valori seguenti si riferiscono, nell'ordine, a spessori di 2, 4, 10, 20 e 30 nm. Ciascun valore è il residuo RMS diviso per l'escursione picco-picco dell'ICP di py_multislice.

- **Sito Al (colonna leggera)** — Al-K, 3,24, 1,60, 0,40, 0,37 e 0,55 %.
- **Sito Co (colonna pesante)** — Co-K, 3,30, 1,09, 6,18, 9,08 e 8,43 %. Co-L, 4,07, 2,14, 16,52, 11,16 e 4,70 %.

Gli altri sistemi, elementi, gusci e valori di tensione supportati non sono stati sottoposti alle stesse verifiche quantitative.

**Non è stato effettuato alcun confronto con dati sperimentali.** Il confronto sopra riportato è tra codici, nell'intervallo $t$ = 2–30 nm. Il valore di 10–19 punti citato nella sezione successiva è una grandezza *diagnostica* per isolare la causa della discrepanza: non è una correzione applicata dal simulatore, e l'accordo ottenuto dopo averla applicata non viene rivendicato come verifica.

### Errore sistematico noto: il termine decanalizzato non ha correlazione di sito

Nella v1 la resa della componente decanalizzata dipende dal flusso coerente perso a ogni orientazione, ma è priva di correlazione con il sito. Può ridurre la modulazione dell'ICP. Una possibile spiegazione della discrepanza è che alcuni elettroni diffusi termicamente si reincanalino di preferenza nelle colonne pesanti. Per Co-K a 10, 20 e 30 nm la frazione efficace di fondo dedotta da un fit con fondo costante superava di **circa 10–19 punti percentuali** la frazione decanalizzata calcolata.

→ **In questo confronto i residui relativi di Co-K e Co-L erano maggiori a 10, 20 e 30 nm che a 2 e 4 nm. Per Al-K il residuo relativo era inferiore allo 0,6 % a 10, 20 e 30 nm.** Un modello di reiniezione con correlazione di sito è rimandato alla v1.1 o a una versione successiva.

### Non incluso nel modello diretto

**Una convoluzione con l'allargamento angolare da sola non riprodurrà un esperimento.** Nessuno dei seguenti effetti è incluso.

- **Distribuzione dello spessore** e **flessione** del campione
- **Autoassorbimento** dei raggi X
- **Efficienza e angolo solido del rivelatore**
- **Fondo** (bremsstrahlung, righe sovrapposte)

L'**allargamento angolare del fascio incidente** (semiangolo di convergenza, deriva) *è* modellato — vedere **Allargamento angolare** nel riquadro Calcolo — ma convolvere con esso non sostituisce nessuno dei punti precedenti.

### Righe di bassa energia — dove l'approssimazione locale è più debole {#local-approximation}

La matrice di ionizzazione della v1 è funzione del solo vettore $G = \mathbf{g}_h - \mathbf{g}_g$ (approssimazione del fattore di forma locale). ICSC afferma che ciò è ragionevole per gusci interni fortemente legati la cui emissione caratteristica sta **sopra circa 3–4 keV** (Oxley & Allen 2003, p. 941).

⚠ **Quel valore è una guida empirica e dipendente dal modello, non una soglia netta — e ReciPro non lo usa per rifiutare nulla.** Le righe al di sotto vengono calcolate normalmente, e spesso sono proprio quelle di interesse: Al-K è a 1,49 keV e Co-L a 0,79 keV, ed entrambe appartengono all'insieme β-AlCo usato per il confronto tra codici più sopra.

Il valore indica quando la riduzione a un **unico** vettore $G$ rischia di diventare insufficiente. In generale, al diminuire della perdita di energia, la ionizzazione dei gusci interni da parte del fascio elettronico diventa più delocalizzata nello spazio. Poiché $F_c(|G|/2)$ dipende dalla quantità di moto, l'approssimazione **conserva** un raggio d'interazione finito. Trascura però la dipendenza distinta dai due trasferimenti di quantità di moto, cioè la struttura non locale della MDFF completa, che diventa importante al crescere della delocalizzazione.

L'energia della riga da sola non può certificare un risultato: entrano l'estensione spaziale del guscio, l'orientazione, lo spessore e i vettori reciproci effettivamente richiesti dalla base. Trattate 3–4 keV come un invito a guardare più da vicino, non come un esito di prova. Dove potete scegliere, confrontare righe di **energia simile** tende a rendere più confrontabile la distorsione da delocalizzazione delle due; Jones (2002) raccomanda esattamente questo come primo passo pratico e, come secondo, di preferire una fila sistematica a un asse di zona — la geometria che la v1 calcola (un asse di zona canalizza più fortemente, ma richiede una correzione di delocalizzazione maggiore).

⚠ Le basse energie di emissione risentono anche di più dell'**autoassorbimento dei raggi X**, benché quanto dipenda dalla composizione del campione e dalle sue soglie di assorbimento, dal cammino e dall'angolo di uscita, non dalla sola energia emessa. È una sorgente d'errore **distinta**, per nulla modellata (vedere [Grandezza in uscita](#output-quantity) sopra), e falsa il confronto con un esperimento indipendentemente da quanto fa l'approssimazione locale.

### Ipotesi del modello

- **Solo approssimazione a tracciante** : la sovrapposizione lineare delle risposte di sito vale solo nel limite diluito in cui il drogante non perturba il campo d'onda elastico. La VCA a concentrazione finita è fuori dall'ambito della v1
- **Approssimazione del fattore di forma locale** : la matrice di ionizzazione $\mu$ ([A3.6](../appendix/a3-bloch-wave/alchemi.md)) è funzione del solo $G = \mathbf{g}_h - \mathbf{g}_g$, non della MDFF a due impulsi (Modello A di OAR 1999). L'approssimazione è più debole per i gusci K degli elementi leggeri e per le soglie di bassa energia — vedere [sopra](#local-approximation)
- **Lacune per i canali di guscio, fotoni X generati per le serie di righe** : la resa di fluorescenza e la ramificazione delle righe sono applicate solo alle serie di righe, senza la cascata Auger
- **Le tensioni di accelerazione ammesse vanno da 30 a 400 kV.** L'intero intervallo fino a $s = 16\ \text{Å}^{-1}$ è garantito da 80 a 400 kV. Per le tensioni ammesse inferiori a 80 kV l'intervallo certificato di $s$ può essere più ristretto.

---

## Vedere anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Simulazione CBED](3-cbed-simulation.md)
- [Calcolo dinamico (nucleo comune)](../appendix/a3-bloch-wave/calculation.md)
- [Simulazione STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, che usa la stessa base dati di ionizzazione
- [Interazione del fascio](../3-beam-interaction.md) — dati di sezioni d'urto e soglie di assorbimento
