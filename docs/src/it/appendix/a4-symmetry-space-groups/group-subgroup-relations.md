# A4.2. Relazioni gruppo–sottogruppo

**Relazioni di gruppo…** è un browser per le relazioni sottogruppo massimale / supergruppo minimale dei 230 tipi di gruppi spaziali, che si apre dal pannello **Opzioni** di [Informazioni di simmetria](../../2-symmetry-information.md). Ogni relazione viene calcolata direttamente dalle operazioni di simmetria del gruppo spaziale corrente (vedi [A4.1](symbols-and-diagrams.md#operazioni-di-simmetria-scheda-operazioni)), quindi il browser può servire anche a controllare le voci delle *International Tables*, Vol. A1.

---

## Il teorema di Hermann: sottogruppi *t*-, *k*- e isomorfi

Un sottogruppo $H<G$ è **massimale** se nessun sottogruppo di $G$ si colloca strettamente fra $H$ e $G$. Un teorema dovuto a Carl Hermann (1929) afferma che, per i gruppi spaziali tridimensionali qui tabulati, ogni sottogruppo massimale di un gruppo spaziale $G$ appartiene a uno dei due tipi seguenti.

- **sottogruppo *translationengleiche* (*t*-)** — "a traslazioni uguali": $H$ conserva *tutte* le traslazioni di $G$ (lo stesso reticolo, la stessa cella), ma ha un gruppo puntuale più piccolo. L'indice $[G:H]$ è uguale all'indice dei gruppi puntuali $[P_G:P_H]$.
- **sottogruppo *klassengleiche* (*k*-)** — "a classe uguale": $H$ conserva la *stessa classe cristallina geometrica* (lo stesso tipo di gruppo puntuale) di $G$, ma solo un sottoreticolo delle traslazioni di $G$ — una cella convenzionale più grande e/o meno vettori di centratura. L'indice è uguale all'indice dei reticoli di traslazione $[T_G:T_H]$, ossia al rapporto fra il volume della cella primitiva del sottogruppo e quello della cella primitiva del gruppo di partenza.

I **sottogruppi isomorfi** sono sottogruppi di tipo *k* dello *stesso tipo affine di gruppo spaziale* di $G$ (compreso il suo eventuale enantiomorfo); per comodità l'albero li mostra in un ramo a parte. Fra i sottogruppi massimali di $G$, quelli di tipo *t* e quelli di tipo *k* non isomorfi sono in numero finito, mentre i sottogruppi isomorfi formano serie infinite. L'indice di un sottogruppo isomorfo *massimale* è sempre una potenza di un numero primo ($p$, e in tre dimensioni occasionalmente $p^2$ o $p^3$). La trasformazione verso il sottoreticolo può comportare nuove direzioni dei vettori di base e uno spostamento dell'origine.

Ogni sottogruppo di indice finito può essere raggiunto come catena di passi massimali, perciò le ITA Vol. A1 e questo browser elencano soltanto i sottogruppi massimali e, nella direzione opposta, i supergruppi minimali.

### L'indice come conteggio di classi laterali

L'indice è **il numero di classi laterali di $H$ in $G$**. I gruppi spaziali sono infiniti, quindi non lo si può ricavare come rapporto di ordini $|G|/|H|$. L'albero mostra l'indice fra parentesi quadre, per esempio `[2]`; la scheda **Matrice** lo mostra insieme al tipo, per esempio `kind = t` e `index = 2`.

### Sottogruppi coniugati e classe di coniugio

Sottogruppi dello stesso tipo possono differire per la posizione o l'orientazione dei loro elementi di simmetria in $G$. Due sottogruppi siffatti $H$ e $H'$ sono coniugati **entro $G$** se $H' = gHg^{-1}$ per qualche $g\in G$. Il browser raggruppa i sottogruppi coniugati in un'unica voce (una *classe di coniugio*) e riporta quanti sono. Sottogruppi dello stesso tipo e dello stesso indice possono comunque dividersi in più classi di coniugio. La classificazione secondo il normalizzatore euclideo o affine di $G$, che le ITA talvolta usano, è più grossolana e può fondere tali classi.

---

## Navigare nel browser

![Browser Relazioni di gruppo](../../../assets/cap-it-auto/FormGroupRelations.png)

- L'**albero** (riquadro di sinistra) ha due radici, **Sottogruppi massimali** e **Supergruppi minimali**, ognuna suddivisa in un ramo **`t — translationengleiche`**, un ramo **`k — klassengleiche`** e un ramo **`isomorfi (serie)`**. Le classi di coniugio con etichette identiche si distinguono per il suffisso `· classe n`. Nel ramo **isomorfi** dei Sottogruppi massimali, le classi equivalenti sotto il *normalizzatore affine* di $G$ sono raggruppate in un'unica riga (*"… — m classi (equivalenti per normalizzatore)"*), con la stessa granularità delle voci IIc delle ITA Vol. A1. Il limite dell'indice si imposta con **Sottogruppi isomorfi:  indice ≤** nella barra degli strumenti (2–27, valore predefinito 4).
- La scheda **Diagramma** è un albero di Bärnighausen semplificato: il gruppo corrente al centro (evidenziato), i suoi supergruppi minimali sopra e i suoi sottogruppi massimali sotto.
    - Ogni arco è etichettato con il suo tipo e il suo indice (`t2`, `k3`, `i3`) ed è colorato in blu per *t*, in verde acqua per *k* e in arancione per gli isomorfi.
    - Le classi che condividono lo stesso tipo di destinazione, lo stesso tipo di relazione e lo stesso indice sono fuse in un unico nodo, con il numero di classi nell'etichetta dell'arco (es. `k2 ·2 cl.`). Le relazioni che non entrano nella riga sono raccolte in un nodo tratteggiato `+N` (non cliccabile). Per esaminarle singolarmente usa l'albero.
    - Gli archi isomorfi sono limitati all'indice 4 (la nota nell'angolo riporta `i: solo indice ≤ 4`).
    - Quando scendi di sottogruppo in sottogruppo con un doppio clic, i gruppi che hai attraversato sono disegnati come una colonna viola sopra il gruppo corrente (es. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$). Risalire o premere **Indietro** la accorcia; oltre i tre gruppi, il resto è abbreviato con `⋮ +N`.
- Un **clic singolo** su un nodo dell'albero o del **Diagramma** seleziona una relazione e ne mostra i dettagli nelle schede a destra. Un **doppio clic** passa al gruppo spaziale selezionato se ne è stata identificata l'impostazione e questa è diversa da quella corrente.
- **Indietro / Avanti / Home** scorrono la cronologia di navigazione; **Home** riporta al gruppo spaziale del cristallo attualmente selezionato.
- Il **percorso di navigazione** (in alto) mostra il gruppo spaziale che stai sfogliando (`simbolo HM (No. n)`). La **barra di contesto** sotto di esso è verde ("Visualizzazione del gruppo spaziale del cristallo attuale.") quando il gruppo spaziale e l'impostazione coincidono con quelli del tuo cristallo, e ambra ("Visualizzazione di … — non il cristallo attuale (…).") negli altri casi. La navigazione *non* modifica il tuo cristallo.

![Scheda Diagramma](../../../assets/cap-it-auto/FormGroupRelations-tabDiagram.png)

---

## Scheda Matrice

Mostra il cambiamento di base e lo spostamento dell'origine fra il setting del genitore e quello del figlio, secondo la convenzione ITA: i nuovi vettori di base sono $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, e le coordinate di un punto nel setting del genitore sono $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. La matrice $3\times3$ $P$ e lo spostamento dell'origine $\mathbf p$ sono stampati come frazioni.

- Per una relazione scelta da **Sottogruppi massimali**, $P$ e $\mathbf p$ (genitore → figlio) sono mostrati sotto la didascalia *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"*.
- Per una relazione scelta da **Supergruppi minimali**, la trasformazione inversa, $P^{-1}$ e $-P^{-1}p$, è mostrata sotto la didascalia *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*. È riferita agli assi del setting che si sta esplorando (ad esempio $P2_1/n$), non a un setting standard.
- L'albero mostra il **numero di sottogruppi coniugati** $n$ come `×n` dopo l'indice quando $n>1$.
- Una tabella dei generatori elenca ogni rappresentante di classe laterale, contrassegnato come **mantenuto** (ancora presente in $H$) o **perso** (presente in $G$ ma non in $H$), con il suo simbolo di Seitz e il tipo geometrico (vedi [A4.1](symbols-and-diagrams.md#operazioni-di-simmetria-scheda-operazioni)).
- Se il tipo di gruppo spaziale di una relazione non è stato identificato, la scheda lo segnala e mostra solo il simbolo del gruppo puntuale.

---

## Scheda Suddivisione orbita

Mostra come ciascuna posizione di Wyckoff del gruppo *genitore* si suddivide quando la simmetria si abbassa a $H$: una riga per ogni posizione del genitore, con la molteplicità/lettera/simmetria del sito del genitore, il numero di parti, le molteplicità/lettere del figlio (unite con `+` se sono più di una) e le simmetrie di sito distinte del figlio.

La suddivisione si ottiene applicando le operazioni di entrambi i gruppi a **un punto campione fisso e generico** di ciascuna posizione. A differenza di un'analisi simbolica della suddivisione di Wyckoff (come in WYCKSPLIT), non rileva le coincidenze che si verificano solo per valori speciali di $x,y,z$.

Per una **relazione di tipo *k* o isomorfa**, la scheda mostra come si suddivide ogni orbita del gruppo di partenza quando si perdono traslazioni reticolari. Le molteplicità del figlio si contano **per cella convenzionale del sottogruppo**: se il volume di questa cella è $n$ volte quello della cella convenzionale di partenza, la somma delle molteplicità delle parti è $n$ volte la molteplicità iniziale. La sola perdita delle traslazioni di centratura non comporta necessariamente un aumento di volume della cella convenzionale.

![Scheda Suddivisione orbita](../../../assets/cap-it-auto/FormGroupRelations-tabOrbit.png)

---

## Scheda Domini e geminazioni

Quando un cristallo si trasforma da $G$ a un sottogruppo $H$, ciascuna delle $[G:H]$ classi laterali di $H$ in $G$ corrisponde a un possibile **stato di dominio**. La classe laterale dell'identità è lo stato di riferimento; ogni altra classe laterale, rappresentata da un'operazione "persa" della scheda Matrice, è lo stato di dominio legato al riferimento da quell'operazione.

Per un **sottogruppo *t*-**, il reticolo di traslazione è invariato ($T_G=T_H$), quindi non esistono **domini di antifase (di traslazione)**. Tutti i $[G:H]$ stati di dominio sono **domini di orientazione**, e la scheda riporta sempre `antifase = 1` e `orientazione = totale`.

Per una transizione ***k*- o isomorfa** il gruppo puntuale è invariato, quindi c'è **un solo stato di orientazione**, e le traslazioni reticolari perdute generano **domini di antifase (di traslazione)**. La scheda riporta `orientazione = 1` e `antifase = totale`, ed elenca ogni traslazione perduta come simbolo di Seitz con il vettore di antifase nella cella del sottogruppo. Le riflessioni fondamentali dei domini di antifase coincidono esattamente; solo le riflessioni di superstruttura (vedi la scheda **Nuove riflessioni**) portano una differenza di fase attraverso un confine di antifase.

La **legge di geminazione** per una coppia di domini di orientazione è la parte matriciale dell'operazione persa. Applicata al reticolo diretto o a quello reciproco, porta l'orientazione del reticolo di un dominio su quella dell'altro. Per una transizione a sottogruppo *t*-, questa operazione è una simmetria del reticolo del gruppo *genitore* $G$. Se la metrica della struttura a bassa simmetria conserva ancora quella simmetria, i due reticoli reciproci coincidono e gli spot di diffrazione si sovrappongono, anche se le loro intensità possono differire (geminazione *meroedrica*). In una transizione reale una piccola deformazione spontanea rende spesso la sovrapposizione solo approssimata (geminazione *pseudo-meroedrica*). La scheda riporta la legge di geminazione dedotta dalla teoria dei gruppi, supponendo che la simmetria reticolare del genitore sia conservata.

Se non c'è alcun rappresentante di classe laterale oltre al riferimento, la scheda mostra `(dominio singolo)`.

![Scheda Domini e geminazioni](../../../assets/cap-it-auto/FormGroupRelations-tabDomains.png)

---

## Scheda Nuove riflessioni

Per una transizione a sottogruppo *t*-, elenca le riflessioni sistematicamente assenti in $G$ (vedi la scheda [Condizioni](../../2-symmetry-information.md)) ma permesse in $H$. Il selettore **Finestra di ricerca** imposta il limite di $|h|,|k|,|l|$ (da 2 a 8, valore predefinito 4).

Poiché un sottogruppo *t*- non ingrandisce mai la cella elementare, queste **non** sono riflessioni di superstruttura/a indici frazionari. Hanno $(h,k,l)$ interi nella cella del genitore e diventano permesse perché un piano di slittamento o un asse elicoidale va perduto. Una riflessione che compare qui è soltanto *permessa* dalla simmetria; che sia osservata dipende dal fattore di struttura della struttura reale a simmetria più bassa.

Per una **relazione *k*- o isomorfa** la scheda elenca le nuove riflessioni **indicizzate sulla cella del sottogruppo** e classifica ciascuna nell'ultima colonna:

- le **riflessioni di superstruttura** compaiono perché la cella si è ingrandita. Corrispondono a indici *frazionari* del genitore, mostrati tra parentesi (es. `(1/2 0 1)`);
- le **riflessioni liberate** sono intere nella cella del genitore, ma lì erano vietate. È mostrata la regola del genitore rimossa (rientra qui anche la perdita di traslazioni di centratura, es. la condizione $h+k+l$ pari di un genitore centrato $I$).

Le riflessioni permesse sia nel genitore sia nel figlio (riflessioni fondamentali) non sono elencate. Se il tipo di gruppo spaziale del figlio non è stato identificato, la scheda segnala che la previsione non è possibile.

---

## Scheda Gruppi puntuali

La scheda mostra il **diagramma di Hasse dei 32 tipi di gruppi puntuali cristallografici** (le classi cristalline geometriche), cioè quale tipo compare come sottogruppo di quale altro. Ogni nodo rappresenta un tipo di gruppo puntuale; l'asse verticale indica l'ordine del gruppo (1 in basso, 48 in alto, in scala logaritmica), con i gruppi puntuali trigonali ed esagonali a sinistra e quelli cubici, tetragonali e ortorombici a destra. Gli 80 archi sono relazioni di sottogruppo *massimale*, senza tipi intermedi.

- Il gruppo puntuale del gruppo spaziale che stai sfogliando porta un alone azzurro tenue ed è, per impostazione predefinita, il tipo *messo a fuoco*.
- **Fai clic** su un nodo per metterlo a fuoco: i suoi **tipi di sottogruppi si evidenziano in blu**, i suoi **tipi di supergruppi in arancione**, e i numeri sui suoi archi sono l'**indice** (rapporto fra gli ordini). I tipi non correlati restano grigi. Un clic sullo spazio vuoto riporta il fuoco al gruppo puntuale corrente. Il clic non cambia il gruppo spaziale che stai sfogliando.
- La didascalia in alto mostra i simboli di Hermann–Mauguin e di Schoenflies del tipo messo a fuoco, l'ordine del gruppo $|G|$, quanti dei 230 tipi di gruppi spaziali gli appartengono e il numero dei suoi tipi di sottogruppi e di supergruppi.

Un passo di sottogruppo *t*- nell'albero scende qui esattamente di un arco, e il suo indice fra i gruppi spaziali è uguale all'indice sull'arco. I passi *k*- e isomorfi restano sullo stesso nodo.

![Scheda Gruppi puntuali](../../../assets/cap-it-auto/FormGroupRelations-tabPointGroups.png)

---

## Scheda Elementi e posizioni

Questa scheda mostra le operazioni mantenute e perse della scheda **Matrice** in due figure: a sinistra, il [diagramma degli elementi di simmetria](symbols-and-diagrams.md#symmetry-element-diagram) del genitore (assi, piani e centri di inversione); a destra, il **diagramma delle posizioni generali** del genitore. In entrambe, **ciò che sopravvive in $H$ è nero, ciò che va perduto è giallo**, e la cella elementare è blu. La direzione di proiezione (⟂ *a*, *b* o *c*) è scelta automaticamente per il sistema cristallino del genitore, e l'intestazione indica la relazione, il suo tipo e indice, e la proiezione.

**Sinistra — elementi di simmetria.**

- Gli elementi del genitore andati perduti sono disegnati in giallo, e sopra di essi, in nero, gli elementi di simmetria derivati dalle operazioni di $H$.
- Dove sopravvive un elemento di simmetria inferiore è mostrato solo il suo simbolo: se un asse di ordine 4 conserva soltanto il suo asse di ordine 2, compare unicamente il **simbolo nero di ordine 2**. Un elemento perso è mostrato in giallo solo dove nulla sopravvive nella sua posizione.

Ciò che viene disegnato dipende da come la cella del sottogruppo si rapporta a quella del genitore:

- **Stessa cella convenzionale** — sottogruppi *t*- e sottogruppi *k*- che rimuovono soltanto vettori di centratura ($\det$ della base del sottoreticolo $= 1$). La sovrapposizione è una figura di una sola cella del genitore. (Per una relazione centrato $I$ o $F$ $\to$ primitivo, gli assi elicoidali e i piani di slittamento generati dalla centratura diventano gialli.)
- **Ingrandimento di cella nel piano** — relazioni *k*- o isomorfe il cui ingrandimento giace nel piano *a*–*b* ($a'=n_a a$, $b'=n_b b$, con *c* invariato) in un genitore ortorombico, tetragonale o cubico. La cella ingrandita è disegnata (proiettata ⟂ *c*) come una griglia $n_a\times n_b$ di tessere della cella del genitore, e **ogni tessera è colorata in modo indipendente**. Quando la cella raddoppia lungo un asse, ad esempio, può diventare gialla una copia su due di un elemento di simmetria.
- **Altrimenti** (ingrandimento lungo $c$, cambi di cella obliqui/non ortogonali, genitori esagonali/trigonali/monoclini) la simmetria perduta non può essere disegnata senza ambiguità in una proiezione 2-D, cosicché la scheda mostra una nota che rimanda alle schede **Domini e geminazioni** e **Nuove riflessioni**.

**Destra — posizioni generali.** I punti, che sotto $G$ formano un'unica orbita, si suddividono in $[G:H]$ sotto-orbite sotto $H$ (confronta la scheda **Suddivisione orbita**). La sotto-orbita che contiene il punto rappresentativo è disegnata in **nero**; i punti non più equivalenti ad esso sono **gialli**. Se un cerchio diviso (vedi [A4.1](symbols-and-diagrams.md#diagramma-delle-posizioni-generali)) comprende posizioni perdute, **la linea di divisione e le etichette delle altezze corrispondenti sono gialle**, e la virgola assume il colore della metà speculare. La colorazione è mostrata solo quando la cella convenzionale è invariata; per le relazioni con ingrandimento di cella il pannello destro mostra invece una nota.

Per i gruppi spaziali R nell'impostazione ad assi romboedrici (Rho), nessuna delle due figure può essere disegnata e la scheda mostra invece una nota. Entrambe sono disponibili nell'impostazione ad assi esagonali (Hex) dello stesso gruppo spaziale R.

![Scheda Elementi e posizioni](../../../assets/cap-it-auto/FormGroupRelations-tabElements.png)

---

## Limitazioni attuali

- **I sottogruppi isomorfi sono enumerati fino al limite dell'indice impostato nella barra degli strumenti.** La serie continua indefinitamente, quindi una nota in grigio sul ramo indica il limite corrente. Non è dimostrato che il raggruppamento secondo il normalizzatore affine sia completo per ogni gruppo: un'orbita potrebbe apparire suddivisa in più righe, ma orbite diverse non vengono mai fuse.
- I **supergruppi *k*-** vengono calcolati in background al primo utilizzo. Finché non sono pronti, l'albero mostra un nodo in grigio *"calcolo in corso…"* e il Diagramma una nota *"k: calcolo in corso…"*.

---

## Vedi anche

- [2. Informazioni di simmetria](../../2-symmetry-information.md) — la guida alla GUI che questa appendice spiega.
- [A4.1. Simboli dei gruppi spaziali e diagrammi di simmetria](symbols-and-diagrams.md) — il vocabolario dei simboli di Seitz e dei tipi geometrici usato in tutte le schede Matrice e Domini e geminazioni.
- [Appendice A4. Simmetria e gruppi spaziali](index.md)
