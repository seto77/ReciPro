# Simulazione ALCHEMI

**ALCHEMI (Atom Location by CHannelling-Enhanced MIcroanalysis)** determina **quale sito occupa un drogante** misurando le rese di raggi X caratteristici mentre il cristallo viene inclinato lungo una fila sistematica, e leggendo la dipendenza dall'orientazione. Il simulatore ALCHEMI di ReciPro calcola la **curva di rocking (resa di ionizzazione in funzione dell'orientazione)** a partire da una struttura cristallina e da un insieme di ipotesi di sito.

> **Questa funzione è in anteprima.** La v1 esegue **solo il calcolo diretto unidimensionale**; l'adattamento ai dati sperimentali e la mappa 2D (2D-HARECXS) non sono implementati. **Per quanto ne sanno gli autori, non esiste alcun altro simulatore diretto ALCHEMI disponibile pubblicamente.** Leggere [Ambito di validità e limiti noti](#ambito-di-validità-e-limiti-noti) prima di usare i risultati in modo quantitativo.

Si apre dal menu **Opzioni** del [Simulatore di diffrazione](index.md) → **Simulatore ALCHEMI...**

Condizioni GUI: Sorgente d'onda = Elettroni (cristallo, tensione di accelerazione e orientazione provengono dal simulatore di diffrazione padre). Con altre sorgenti il calcolo non è possibile e compare l'avviso *ALCHEMI è solo per elettroni. Impostare la sorgente del simulatore di diffrazione su Elettroni.*

![Simulatore ALCHEMI](../../assets/cap-it-auto/FormALCHEMI.png)

---

## Che cosa viene calcolato

Per ogni direzione di incidenza, ReciPro calcola il campo d'onda nel cristallo con il metodo delle onde di Bloch. Per ogni coppia di sito e canale di ionizzazione, ricava la resa di ionizzazione per elettrone incidente fino allo spessore $t$. La resa è la somma di due componenti. Le formule, le definizioni e i dati sono riportati in [A3.6. Calcolo ALCHEMI](../appendix/a3-bloch-wave/alchemi.md).

- La **resa da canalizzazione** deriva dall'ionizzazione che il campo di Bloch coerente produce negli atomi di ciascun sito, nell'**approssimazione del fattore di forma locale** di ICSC (Oxley & Allen 2003).
- La **componente decanalizzata** è l'ionizzazione prodotta lungo lo spessore rimanente dagli elettroni che la diffusione termica diffusa ha sottratto al campo coerente. Si assume che questi elettroni proseguano in direzioni casuali.

### Componente decanalizzata

Deselezionando **Includi la componente decanalizzata** nel riquadro **Calcolo** si esclude questo termine. A seconda dello spessore, può costituire decine di percento della resa totale, quindi ometterlo può far sovrastimare il contrasto fra siti dopo la normalizzazione.

### Grandezza in uscita {#output-quantity}

La grandezza in uscita dipende dal tipo di canale selezionato in **Canali di ionizzazione**.

- **Guscio** : il **numero di lacune di guscio interno generate per elettrone incidente**.
- **Serie di righe X** (Kα, Kβ, Lα, Lβ, Mα; non spuntata per impostazione predefinita) : il **numero di fotoni X generati per elettrone incidente** (in tutte le direzioni). Sono applicate le rese di fluorescenza, le cascate Coster–Kronig e radiative e la ramificazione delle righe di xraylib 4.2.1. La cascata Auger non è inclusa.

⚠ **Nessuna delle due è un conteggio.** Tre stadi le separano da un'intensità EDX misurata. Per un guscio non ne viene calcolato nessuno; per una serie di righe non vengono calcolati gli stadi 2 e 3 e la cascata Auger dello stadio 1. Tenerne conto separatamente nel confronto con intensità misurate, fattori k o composizioni.

1. **lacuna → fotone** : resa di fluorescenza e ramificazione delle righe del guscio
2. **fotone → fotone che esce dal campione** : autoassorbimento dei raggi X. Dipende dalla **profondità a cui il fotone è stato creato** e dall'angolo di uscita, quindi non si corregge moltiplicando la curva finita per un unico fattore di assorbimento
3. **fotone → conteggio** : efficienza del rivelatore, angolo solido ed elaborazione dello spettro

La normalizzazione ICP divide ogni curva per la sua media sulla scansione. I **fattori moltiplicativi indipendenti dall'orientazione** si eliminano quindi anche per righe di energia molto diversa. Un fondo additivo o picchi sovrapposti possono invece influire sulla curva normalizzata. **L'autoassorbimento in genere non si elimina**: la canalizzazione modifica la distribuzione in profondità delle lacune prodotte, quindi la frazione assorbita varia lungo la scansione. Scegliere righe di energia simile può ridurre la differenza di questo effetto.

---

## Riquadro sinistro: impostazioni

### Scansione di rocking

| Voce | Descrizione | Predefinito |
|------|-------------|-------------|
| **Fila g = ( h k l )** | Fila sistematica da percorrere, indicata con gli indici di riflesso $(h\,k\,l)$ del suo vettore del reticolo reciproco $\mathbf{g} = h\mathbf{a}^* + k\mathbf{b}^* + l\mathbf{c}^*$ (non una direzione $[u\,v\,w]$). Il cristallo viene inclinato attorno all'asse perpendicolare sia al fascio sia a $\mathbf{g}$, così la scansione attraversa le condizioni di Bragg di questa fila | (1 0 0) |
| **Intervallo  ±** | Semiampiezza della scansione in inclinazione (mrad). Se l'ampiezza totale supera 10 mrad, verificare la convergenza con expanded-basis nella [diagnostica della base](#diagnostica-della-base). Oltre un'ampiezza totale di 30 mrad si esce dall'intervallo di accuratezza garantito dalla v1 | 8 mrad |
| **Punti** | Numero di punti della scansione (3–1001) | 101 |

La riga sottostante indica l'angolo di Bragg $\theta_B$ della fila selezionata, la semiampiezza della scansione in unità di $\theta_B$ e il passo di inclinazione.

⚠ **Il valore predefinito di ±8 mrad è un comodo punto di partenza, non un valore ottimale.** Scegliete l'ampiezza in unità di $\theta_B$ in modo che le caratteristiche che intendete confrontare cadano dentro la scansione. L'indicazione di Jones (2002) secondo cui l'illuminazione può essere aperta fino a **circa l'angolo di Bragg** riguarda il **semiangolo di convergenza del cono incidente**. **Non** è una semiampiezza consigliata per la scansione di rocking.

### Spessore

Indicare inizio, fine e passo (nm). **Tutti gli spessori vengono calcolati insieme in una sola esecuzione.** La casella **Spessore** sotto la curva seleziona quello visualizzato.

Il contrasto di sito cambia molto — e può perfino invertire segno — tra campioni sottili e spessi, quindi verificare più spessori prima di trarre conclusioni.

### Calcolo

| Voce | Descrizione | Predefinito |
|------|-------------|-------------|
| **Onde diffr. max.** | Numero richiesto di fasci diffratti per orientazione (1–1600). Le riflessioni a pari merito alla soglia di selezione vengono incluse. Il calcolo usa l'unione delle riflessioni selezionate lungo l'intera scansione | 120 |
| **Risolutore** | Motore di calcolo del problema agli autovalori: **Nativo** (Eigen C++) o **Gestito** (.NET). Dove il risolutore nativo non è disponibile, la scelta è fissata su Gestito | Nativo |
| **Includi la componente decanalizzata** | Se aggiungere la [componente decanalizzata](#componente-decanalizzata) | attivo |
| **Allargamento angolare** | Convolve la curva con l'allargamento angolare del fascio incidente lungo l'asse di inclinazione: **Nessuno** o **Gaussian** con una larghezza a metà altezza in mrad. Applicato **prima** della normalizzazione di visualizzazione | Nessuno |

I fattori di forma di ionizzazione sono tabulati per $s \le 16\ \text{Å}^{-1}$. La prima riga della [diagnostica della base](#diagnostica-della-base) riporta il limite superiore di $s$ stimato per le riflessioni selezionate.

### Canali di ionizzazione

L'elenco mostra i gusci e le serie di righe X caratteristiche degli elementi del cristallo corrente nel formato `elemento (Z) guscio   energia di soglia   U = sovratensione`, con una nota tra parentesi nei casi che richiedono cautela.

- I canali che **non possono essere eccitati** (l'energia incidente è sotto la soglia di assorbimento) o che cadono **fuori dall'intervallo tabulato di energia incidente** non possono essere selezionati
- I canali la cui sovratensione $U = E_0/E_\text{soglia}$ è inferiore a 1,2 portano un avviso, perché lì la sezione d'urto è meno affidabile

### Ipotesi di sito

Elenco dei siti atomici la cui resa è calcolata separatamente, mostrati come `etichetta elemento (x, y, z) ×molteplicità Occ occupazione`.

⚠ **Nell'approssimazione a tracciante un canale può essere abbinato a qualsiasi sito.** Per ipotizzare che un drogante occupi un sito ospite, abbinare il canale di ionizzazione del drogante alla geometria di quel sito (posizione, ADP, occupazione). Gli elementi del canale e del sito non devono necessariamente coincidere. Vengono calcolate **tutte le combinazioni** dei canali e dei siti selezionati.

### Simula / Ferma

**Simula** avvia la scansione e **Ferma** la interrompe. L'avanzamento è riportato nella barra di stato. Se la fila **g** è parallela al fascio, l'asse di inclinazione non è definito e la scansione non può essere calcolata.

---

## Riquadro destro: scheda Curva

Viene tracciata una curva per ogni coppia sito × canale. La legenda si legge `etichetta di sito / canale`. Se in seguito si cambia il cristallo o la tensione di accelerazione, le curve e la diagnostica vengono cancellate.

| Voce | Descrizione |
|------|-------------|
| **Spessore** | Seleziona lo spessore visualizzato fra quelli calcolati. I pulsanti di scorrimento li passano in rassegna e un valore digitato viene portato al più vicino. Disabilitata quando è stato calcolato un solo spessore |
| **Normalizzazione** | **Media della scansione (ICP)** = dividere per la media su tutta la scansione (la grandezza normalmente usata in ALCHEMI) / **Massimo = 1** / **Grezzo (per elettrone)** |
| **Asse X** | Commuta tra **mrad** e **θ_B** (in unità dell'angolo di Bragg della fila percorsa) |
| **Condizioni di Bragg** | Traccia linee verticali a $\theta = n\,\theta_B$ |
| **Esporta CSV** | Scrive le curve grezze per ogni orientazione, spessore, sito e canale in un file CSV ([sotto](#esportazione-csv)) |

⚠ **La normalizzazione è solo una trasformazione di visualizzazione.** Il file CSV contiene i valori per elettrone incidente ([Grandezza in uscita](#output-quantity)). Per ottenere l'ICP, dividere ogni curva per la sua media sull'intera scansione. **Massimo = 1 serve solo per la visualizzazione.**

### Contrasto e correlazione

Le ultime righe della casella di diagnostica sotto la curva riportano, per ogni serie, il **contrasto** $(\max-\min)/\text{media}$ e il **coefficiente di correlazione** $r$ rispetto alla prima serie. Indicano se i siti si possono distinguere dalle curve di rocking: due serie con $r$ vicino a $+1$ hanno una dipendenza dall'orientazione simile, il che rende difficile distinguere i contributi dei due siti sulla sola base di questi dati.

### Diagnostica della base

Le prime righe della casella di diagnostica riportano lo stato della base.

```text
basis 347 (184 + 163)   s ≤ 6.20 Å⁻¹   expanded-basis 6.7e-003
⚠ idoneità al fit NON valutata (la v1 non certifica fit quantitativi di occupazione)
⚠ Experimental: confrontato solo con un codice multislice (beta-AlCo [001], 250 keV)
```

- **basis N (solo centro + aggiunti dall'unione)** : numero di riflessioni usate nel calcolo (quelle selezionate al centro della scansione più quelle aggiunte dalle altre orientazioni)
- **s ≤ … Å⁻¹** : limite superiore per l'argomento $s$ del fattore di forma, stimato dalle riflessioni selezionate
- **expanded-basis** : differenza che si ottiene ricalcolando le rese al punto centrale e ai due estremi della scansione con 1,25 volte il numero richiesto di fasci (massima differenza in valore assoluto divisa per il massimo valore assoluto delle rese ricalcolate). È un **indicatore indiretto dell'errore di convergenza**; valori più piccoli sono preferibili. Usa le rese non normalizzate, quindi le variazioni dell'ICP possono essere maggiori o minori
- **idoneità al fit** : risulta sempre **NON valutata**. **La v1 non certifica l'idoneità al fit quantitativo delle occupazioni.** Il valore di expanded-basis può non rivelare le variazioni relative dei segnali deboli e può essere nullo perché la base selezionata non si è effettivamente ampliata, quindi non può servire a certificare l'idoneità di un risultato
- **Experimental** : ogni esecuzione porta questa etichetta, perché solo β-AlCo è stato controllato quantitativamente

Nelle situazioni seguenti vengono aggiunte righe di avviso precedute da ⚠.

- **Tensione di accelerazione da 30 kV a meno di 80 kV** : la tabella dei fattori di forma non garantisce $s$ fino a $16\ \text{Å}^{-1}$. Ciò non ha effetto finché il valore di $s$ richiesto rimane nell'intervallo certificato, e **il calcolo prosegue**
- **Troncamento del fattore di forma** : dove $F(s)$ oltre l'intervallo certificato è stato troncato a zero, **il limite di errore risultante $|F| \le \varepsilon$ è mostrato numericamente**

---

## Esportazione CSV {#esportazione-csv}

**Esporta CSV** scrive un'intestazione nel formato `# key: value` (qui abbreviata) seguita da una tabella con una riga per ogni combinazione di orientazione, spessore, sito e canale. L'intestazione contiene tutte le condizioni necessarie a riprodurre il calcolo.

```text
# generator: ReciPro ALCHEMI, ver 4.947 (2026-08-09)
# quantity: IonizationVacanciesGenerated (PerIncidentElectron)
# crystal: MgAl2O4 (spinel) / F d -3 m
# accelerating_voltage_kV: 200.000
# scan_origin_rotation_matrix: 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 0.000000000 0.000000000 0.000000000 1.000000000 (row-major; the crystal orientation of the parent diffraction simulator at the run, mapping the crystal's Cartesian frame to the laboratory frame, in which the beam travels along -z)
# scan_row_hkl: 1 0 0
# theta_B_mrad: 1.552030
# thicknesses_nm: 10.0000 20.0000 ... 100.0000
# angular_spread: Gaussian1D FWHM 1.0000 mrad (kernel renormalized at the scan ends)
# expanded_basis_max_rel_diff: 9.500e-004
# channel[Al-K]: edge 1.5596 keV, sigma 1.95e-007 nm2, sigma_source ... , F(s)_source ... (tabulated to s = 16.0 A^-1), not truncated
# conventions: tilt is the signed rotation about the axis perpendicular to both the beam and g(scan_row_hkl), positive toward +g; angles in mrad; lengths in nm; ...
tilt_mrad,thickness_nm,site,channel,dynamic,dechannelled,total,dynamic_conv,dechannelled_conv,total_conv
```

`dynamic` (resa da canalizzazione) / `dechannelled` (componente decanalizzata) / `total` sono valori per elettrone incidente prima della normalizzazione di visualizzazione. Le colonne `*_conv` compaiono solo con l'allargamento angolare attivo e contengono i valori convoluti. Il separatore decimale è sempre il punto.

---

## Ambito di validità e limiti noti

### Nessuna accuratezza ±% generale — tre cose da tenere distinte

ReciPro **non** dichiara un'accuratezza generale del tipo «occupazioni di sito a ±N %». Gli errori di occupazione pubblicati appartengono a un sistema misurato con una procedura; non sono una misura dell'accuratezza dell'ALCHEMI in generale né di questo simulatore. Nel giudicare un risultato, tenete distinte tre cose.

- **Precisione** : quanto è riproducibile il numero quando si ripetono la misura e l'analisi. Un residuo di fit piccolo, o un coefficiente di correlazione vicino a 1, non stabilisce di per sé che il modello sia giusto.
- **Distorsione del modello** : l'errore sistematico dovuto alle ipotesi e alle approssimazioni del modello (vedere più sotto). Non si riduce raccogliendo più conteggi o aggiungendo punti di scansione. Includere più riflessioni riduce solo l'errore *numerico* di troncamento, riportato dalla [diagnostica della base](#diagnostica-della-base).
- **Verifiche indipendenti** : il confronto con un calcolo formulato in modo indipendente mette alla prova la formulazione e la programmazione; il confronto con l'esperimento mette alla prova la fisica. Qui è stato fatto solo il primo, per un cristallo.

### Ambito verificato quantitativamente

Solo **β-AlCo [001] a 250 keV, canali Al-K / Co-K / Co-L**. La tabella mostra il confronto iniziale (versione v3 dei dati dei fattori di forma) con un calcolo multislice con fononi congelati (py_multislice). Ciascun valore è il residuo RMS dell'ICP diviso per l'escursione picco-picco dell'ICP di py_multislice (%).

| Canale | 2 nm | 4 nm | 10 nm | 20 nm | 30 nm |
|------|------|------|------|------|------|
| Al-K (sito Al, colonna leggera) | 3,24 | 1,60 | 0,40 | 0,37 | 0,55 |
| Co-K (sito Co, colonna pesante) | 3,30 | 1,09 | 6,18 | 9,08 | 8,43 |
| Co-L (sito Co, colonna pesante) | 4,07 | 2,14 | 16,52 | 11,16 | 4,70 |

Gli altri sistemi, elementi, gusci e valori di tensione non sono stati sottoposti alle stesse verifiche quantitative. **Non è stato effettuato alcun confronto con dati sperimentali.**

### Errore sistematico noto: il termine decanalizzato non ha correlazione di sito

Nella v1 la componente decanalizzata è priva di correlazione con il sito. In realtà ci si aspetta che alcuni elettroni diffusi termicamente si reincanalino **di preferenza nelle colonne pesanti**. È una possibile causa dei residui più grandi di Co-K e Co-L a 10 nm e oltre nel confronto. Per Co-K a 10, 20 e 30 nm la frazione di fondo dedotta da un fit con fondo costante superava di **circa 10–19 punti percentuali** la frazione decanalizzata calcolata. Questo valore è una grandezza diagnostica; il simulatore non lo applica come correzione.

### Non incluso nel modello diretto

Nessuno dei seguenti effetti è incluso. Una convoluzione con l'**Allargamento angolare** del riquadro **Calcolo** (allargamento angolare del fascio incidente dovuto al semiangolo di convergenza o alla deriva) non li sostituisce.

- **Distribuzione dello spessore** e **flessione** del campione
- **Autoassorbimento** dei raggi X
- **Efficienza e angolo solido del rivelatore**
- **Fondo** (bremsstrahlung, righe sovrapposte)

### Righe di bassa energia — dove l'approssimazione locale è più debole {#local-approximation}

La matrice di ionizzazione della v1 è funzione del solo vettore $G = \mathbf{g}_h - \mathbf{g}_g$ (approssimazione del fattore di forma locale). L'approssimazione **conserva** un raggio d'interazione finito, ma non la dipendenza distinta dai due trasferimenti di quantità di moto. In generale, al diminuire della perdita di energia, la ionizzazione dei gusci interni diventa più delocalizzata e l'errore di questa approssimazione tende a crescere.

ICSC afferma che l'approssimazione è ragionevole per gusci interni fortemente legati la cui emissione caratteristica sta **sopra circa 3–4 keV** (Oxley & Allen 2003, p. 941). È una guida empirica e dipendente dal modello; l'accuratezza dipende anche dall'estensione spaziale del guscio, dall'orientazione, dallo spessore e dai vettori reciproci inclusi. Le righe al di sotto vengono calcolate normalmente (Al-K, 1,49 keV, e Co-L, 0,79 keV, sono entrambe nel confronto più sopra), ma richiedono particolare cautela.

Dove potete scegliere, confrontare righe di **energia simile** può ridurre la differenza nella distorsione da delocalizzazione. Jones (2002) lo raccomanda, e raccomanda anche di preferire una fila sistematica, la geometria che la v1 calcola, a un asse di zona, che richiede una correzione di delocalizzazione maggiore.

⚠ Le righe di bassa energia risentono fortemente anche dell'**autoassorbimento dei raggi X**. È una sorgente d'errore **distinta** e non è modellata (vedere [Grandezza in uscita](#output-quantity)).

### Ipotesi del modello

- **Solo approssimazione a tracciante** : la sovrapposizione lineare delle risposte di sito vale solo nel limite diluito in cui il drogante non perturba il campo d'onda elastico. La VCA a concentrazione finita non è supportata
- **Approssimazione del fattore di forma locale** : la MDFF a due impulsi non viene usata. L'approssimazione è più debole per i gusci K degli elementi leggeri e per le soglie di bassa energia — vedere [sopra](#local-approximation)
- **Tensione di accelerazione** : l'intero intervallo della tabella dei fattori di forma fino a $s = 16\ \text{Å}^{-1}$ è garantito per **80–400 kV**. Il calcolo è possibile anche da 30 kV a meno di 80 kV

---

## Vedere anche

- [Simulatore di diffrazione (panoramica)](index.md)
- [Simulazione CBED](3-cbed-simulation.md)
- [Calcolo dinamico (nucleo comune)](../appendix/a3-bloch-wave/calculation.md)
- [Simulazione STEM](../9-hrtem-stem-simulator/2-stem-simulation.md) — STEM-EDX, che usa la stessa base dati di ionizzazione
- [Interazione del fascio](../3-beam-interaction.md) — dati di sezioni d'urto e soglie di assorbimento
