# A4.2. Relazioni gruppo–sottogruppo

**Relazioni di gruppo…** è un browser per le relazioni sottogruppo massimale / supergruppo minimale dei 230 tipi di gruppi spaziali, che si apre dal pannello **Opzioni** di [Informazioni di simmetria](../../2-symmetry-information.md). A differenza di una tabella statica, ogni relazione mostrata viene calcolata al momento dell'esecuzione, direttamente dalle operazioni di simmetria del gruppo spaziale corrente (vedi [A4.1](symbols-and-diagrams.md#operazioni-di-simmetria-scheda-operazioni)); può quindi essere controllata operazione per operazione, anziché essere accettata sulla fiducia come trascrizione delle *International Tables*, Vol. A1.

Questa pagina spiega prima il vocabolario di teoria dei gruppi usato dal browser, e passa poi in rassegna ciascuna delle sue schede.

---

## Il teorema di Hermann: sottogruppi *t*-, *k*- e isomorfi

Un sottogruppo $H<G$ è **massimale** se nessun sottogruppo di $G$ si colloca strettamente fra $H$ e $G$. Un teorema dovuto a Carl Hermann (1929) afferma che, per i gruppi spaziali tridimensionali qui tabulati, ogni sottogruppo massimale di un gruppo spaziale $G$ appartiene a uno dei due tipi seguenti.

- **sottogruppo *translationengleiche* (*t*-)** — "a traslazioni uguali": $H$ conserva *tutte* le traslazioni di $G$ (lo stesso reticolo, la stessa cella), ma ha un gruppo puntuale più piccolo. L'indice $[G:H]$ (il numero di classi laterali di $H$ in $G$) è uguale all'indice dei gruppi puntuali $[P_G:P_H]$.
- **sottogruppo *klassengleiche* (*k*-)** — "a classe uguale": $H$ conserva la *stessa classe cristallina geometrica* (lo stesso tipo di gruppo puntuale) di $G$, ma solo un sottoreticolo delle traslazioni di $G$ — una cella convenzionale più grande e/o meno vettori di centratura. L'indice è uguale all'indice dei reticoli di traslazione $[T_G:T_H]$, ossia al rapporto fra il volume della cella primitiva del sottogruppo e quello della cella primitiva del gruppo di partenza.

I **sottogruppi isomorfi** sono sottogruppi di tipo *k* dello *stesso tipo affine di gruppo spaziale* di $G$. Questo comprende sia il tipo di gruppo spaziale di partenza sia il suo eventuale enantiomorfo. I sottogruppi isomorfi formano serie infinite. Fra i sottogruppi massimali di $G$, quelli di tipo *t* e quelli di tipo *k* non isomorfi sono invece in numero finito. Per un sottogruppo isomorfo *massimale* l'indice è sempre una potenza di un numero primo ($p$, e in tre dimensioni occasionalmente $p^2$ o $p^3$); quale potenza si presenti dipende da come il reticolo quoziente finito si decompone come modulo sotto l'azione del gruppo puntuale. Si noti inoltre che il cambiamento di base verso un sottoreticolo può comportare un autentico cambiamento dei vettori di base e uno spostamento dell'origine, non soltanto un ingrandimento uniforme della cella lungo un asse.

Poiché ogni relazione di sottogruppo di indice finito (massimale o no) può essere raggiunta come catena di passi massimali, elencare i soli sottogruppi massimali (e, nella direzione opposta, i supergruppi minimali) basta a descrivere l'intera rete delle relazioni di sottogruppo di indice finito — ed è esattamente per questo che le ITA Vol. A1, e questo browser, tabulano soltanto le relazioni massimali/minimali.

!!! note "Solo due tipi — l'isomorfo è una sottoclasse, non un terzo tipo"
    Si parla spesso di «sottogruppi di tipo *t*, di tipo *k* e isomorfi» come di tre categorie distinte. Per comodità anche l'albero è organizzato in tre rami. Formalmente il teorema di Hermann distingue **due** casi (*t* e *k*). I sottogruppi isomorfi sono i sottogruppi di tipo *k* dello stesso tipo affine di gruppo spaziale di $G$.

### L'indice come conteggio di classi laterali

Poiché i gruppi spaziali sono infiniti (contengono le traslazioni), qui "indice" significa sempre **il numero di classi laterali di $H$ in $G$**, non un rapporto di ordini $|G|/|H|$ (entrambi gli ordini sono infiniti) — per i gruppi finiti le due nozioni coincidono, ma per i gruppi spaziali solo la definizione per conteggio di classi laterali ha senso. L'albero raggruppa le relazioni per tipo e mostra l'indice fra parentesi quadre, per esempio `[2]`. La scheda **Matrice** mostra separatamente tipo e indice, per esempio `kind = t` e `index = 2`.

### Sottogruppi coniugati e classe di coniugio

Una data relazione astratta di sottogruppo può spesso realizzarsi dentro $G$ in più modi geometricamente distinti — legati fra loro per orientazione o posizione, non per tipo — ad esempio l'immagine speculare di un piano di riflessione, o un asse elicoidale lungo una direzione orientata diversamente ma equivalente per simmetria. Due realizzazioni siffatte $H$ e $H'$ sono coniugate **entro $G$** se $H' = gHg^{-1}$ per qualche $g\in G$; il browser raggruppa tutte le copie $G$-coniugate di una relazione in un'unica voce e riporta quante sono come dimensione della *classe di coniugio*. Si tratta di una nozione strettamente più fine del raggruppare i sottogruppi secondo l'equivalenza (più grossolana) sotto il normalizzatore euclideo o affine di $G$ — una classificazione che le ITA stesse talvolta usano in alternativa — perciò sottogruppi che condividono lo stesso tipo e lo stesso indice non appartengono automaticamente a una sola classe di coniugio: possono dividersi in più classi.

---

## Navigare nel browser

![Browser Relazioni di gruppo](../../../assets/cap-it-auto/FormGroupRelations.png)

- L'**albero** (riquadro di sinistra) ha due radici, **Sottogruppi massimali** e **Supergruppi minimali**, ognuna suddivisa in un ramo **`t — translationengleiche`**, un ramo **`k — klassengleiche`** e un ramo **`isomorfi (serie)`**. Le classi di coniugio che nello stesso ramo avrebbero etichette identiche si distinguono per il suffisso `· classe n`. Nel ramo **isomorfi** dei Sottogruppi massimali, le classi di coniugio equivalenti sotto il *normalizzatore affine* di $G$ vengono inoltre raggruppate sotto un'unica riga di orbita (*"… — m classi (equivalenti per normalizzatore)"*) — la stessa granularità delle voci IIc delle ITA Vol. A1 — e il limite dell'enumerazione si imposta con il selettore **Sottogruppi isomorfi:  indice ≤** della barra degli strumenti (2–27, valore predefinito 4; i limiti più alti vengono calcolati in background).
- La scheda **Diagramma** disegna uno scheletro semplificato in stile Bärnighausen: il gruppo corrente al centro (evidenziato), i suoi supergruppi minimali sopra e i suoi sottogruppi massimali sotto — **le relazioni *t*-, *k*- e isomorfe allo stesso modo**, dato che ognuna è un singolo "passo massimale". Ogni arco è etichettato con il suo tipo e il suo indice (`t2`, `k3`, `i3`), con codifica a colori: blu per *t*, verde acqua per *k* e arancione per gli isomorfi. I simboli dei nodi sono composti come autentici simboli cristallografici — pedici per gli assi elicoidali, sopralineature per le rotoinversioni. Le classi non coniugate che condividono lo stesso tipo di destinazione, lo stesso tipo di relazione e lo stesso indice vengono fuse in un unico nodo la cui etichetta d'arco riporta il numero di classi (es. `k2 ·2 cl.`) — l'albero resta il posto dove ispezionare ogni classe singolarmente. Quando una riga contiene più relazioni di quante ne entrino nella larghezza della finestra, i nodi si riducono di un passo e l'eccedenza viene raccolta in un nodo tratteggiato `+N` (non cliccabile — per l'elenco completo usa l'albero); un piccolo promemoria `i: solo indice ≤ 4` compare nell'angolo ogni volta che sono visualizzati archi isomorfi, e `k: calcolo in corso…` finché la ricerca inversa dei supergruppi *k*- è ancora in costruzione. Quando scendi di sottogruppo in sottogruppo a colpi di doppio clic, la catena dei gruppi che hai attraversato (il tuo *ramo selezionato*) viene disegnata come una colonna verticale viola sopra il gruppo corrente — un albero di Bärnighausen multilivello del tuo percorso di transizione (es. $Pm\bar3m \rightarrow P4/mmm \rightarrow Pmmm \rightarrow \ldots$), ogni arco etichettato con la relazione che hai seguito; risalire o premere **Indietro** pota il ramo di conseguenza, e le catene più lunghe di tre antenati vengono abbreviate con un `⋮ +N` attenuato. Questo mostra soltanto lo scheletro secondo la teoria dei gruppi — un albero di Bärnighausen completo, nel senso delle relazioni strutturali, riporta a ogni arco anche le trasformazioni di cella, la suddivisione delle posizioni di Wyckoff e le correlazioni fra le coordinate atomiche, che vivono nelle altre schede descritte più avanti anziché sul diagramma stesso.
- Un **clic singolo** su un nodo dell'albero o del **Diagramma** seleziona una relazione e ne mostra i dettagli nelle schede a destra. Un **doppio clic** passa al gruppo spaziale selezionato se ne è stata identificata l'impostazione e questa è diversa da quella corrente. Si può così procedere da un gruppo a un suo sottogruppo e poi a un sottogruppo di quest'ultimo.
- **Indietro / Avanti / Home** scorrono la cronologia di navigazione; **Home** riporta al gruppo spaziale del cristallo attualmente selezionato, anche se hai cambiato cristallo dopo aver aperto il browser.
- Il **percorso di navigazione** (in alto) mostra il gruppo spaziale attualmente visualizzato (`simbolo HM (No. n)`); il **barra di contesto** sotto di esso diventa verde ("Visualizzazione del gruppo spaziale del cristallo attuale.") quando il gruppo spaziale e l'impostazione coincidono con quelli del cristallo corrente, o ambrato ("Visualizzazione di … — non il cristallo attuale (…).") quando hai navigato altrove — un promemoria che sfogliare un sottogruppo *non* modifica il tuo cristallo.

![Scheda Diagramma](../../../assets/cap-it-auto/FormGroupRelations-tabDiagram.png)

---

## Scheda Matrice

Mostra il cambiamento di base e lo spostamento dell'origine fra il setting del genitore e quello del figlio, secondo la convenzione ITA: i nuovi vettori di base sono $(\mathbf a',\mathbf b',\mathbf c')=(\mathbf a,\mathbf b,\mathbf c)\cdot P$, e le coordinate di un punto nel setting del genitore sono $\mathbf x_{\text{parent}} = P\,\mathbf x_{\text{child}} + \mathbf p$. La matrice $3\times3$ $P$ e lo spostamento dell'origine $\mathbf p$ sono stampati come frazioni.

- Quando la relazione è stata raggiunta da **Sottogruppi massimali**, $P$ e $\mathbf p$ sono mostrati direttamente (verso genitore → figlio), sotto la didascalia *"Transformation to subgroup basis (a',b',c')=(a,b,c)P"* e con le intestazioni $P=$ e $p=$.
- Quando invece è stata raggiunta da **Supergruppi minimali**, la scheda mostra la trasformazione inversa: la didascalia è *"Transformation to supergroup basis (a',b',c')=(a,b,c)P⁻¹"*, e la matrice e lo spostamento hanno le intestazioni $P^{-1}=$ e $-P^{-1}p=$, riferite agli assi del setting che si sta esplorando (ad esempio $P2_1/n$) anziché a un setting standard <!-- 261106Cl 作者の決定 B14 --> <!-- 261105Cl 監査: FormGroupRelations.cs BuildTransformationLatex / BuildMatrixLatex(inverse) --> — il browser memorizza sempre la relazione dal punto di vista del gruppo più grande e la inverte su richiesta, anziché mantenerne due copie indipendenti.
- L'albero indica il **numero di sottogruppi coniugati**. Quando una classe di coniugio contiene $n$ sottogruppi con $n>1$, dopo l'indice compare `×n`.
- Una tabella dei generatori elenca ogni rappresentante di classe laterale, contrassegnato come **mantenuto** (ancora presente in $H$) o **perso** (presente in $G$ ma non in $H$ — esattamente le operazioni responsabili della rottura di simmetria), ciascuno con il suo simbolo di Seitz e la descrizione del tipo geometrico di [A4.1](symbols-and-diagrams.md#operazioni-di-simmetria-scheda-operazioni).
- Se il tipo di gruppo spaziale di destinazione di una relazione candidata non è stato identificato nel catalogo di ReciPro, la scheda lo dice apertamente invece di tirare a indovinare, e mostra solo il simbolo del gruppo puntuale.

---

## Scheda Suddivisione orbita

Mostra come ciascuna posizione di Wyckoff del gruppo *genitore* si suddivide quando la simmetria si abbassa a $H$: una riga per ogni posizione del genitore, con la molteplicità/lettera/simmetria del sito del genitore, le molteplicità/lettere risultanti del figlio (unite con `+` se l'orbita si suddivide in più di una), in quante parti si è suddivisa e le simmetrie di sito distinte del figlio.

Il calcolo avviene sostituendo effettivamente **un punto campione fisso e generico** nelle operazioni di entrambi i gruppi e confrontando le orbite risultanti — una suddivisione *campionata* numericamente, non il formalismo pienamente simbolico della suddivisione di Wyckoff (come quello usato da strumenti quali WYCKSPLIT); per questo motivo la scheda si chiama deliberatamente "Suddivisione orbita" e non "Suddivisione di Wyckoff" — un trattamento pienamente simbolico potrebbe in linea di principio tracciare ogni coincidenza a parametri speciali, mentre questo approccio campionato riporta soltanto la suddivisione osservata in un punto generico e non segnalerebbe da sé una coincidenza che si verifica solo per valori speciali di $x,y,z$.

Per una **relazione di tipo *k* o isomorfa** si applica lo stesso metodo di campionamento al reticolo di traslazione più rado. La scheda mostra come si suddivide ogni orbita del gruppo di partenza quando si perdono traslazioni reticolari. Le molteplicità si contano **per cella convenzionale del sottogruppo**. Se il volume di questa cella è $n$ volte quello della cella convenzionale di partenza, la somma delle molteplicità delle parti è $n$ volte la molteplicità iniziale. La sola perdita delle traslazioni di centratura non comporta necessariamente un aumento di volume della cella convenzionale.

![Scheda Suddivisione orbita](../../../assets/cap-it-auto/FormGroupRelations-tabOrbit.png)

---

## Scheda Domini e geminazioni

Quando un cristallo si trasforma da $G$ a un sottogruppo $H$, ciascuna delle $[G:H]$ classi laterali di $H$ in $G$ corrisponde a un possibile **stato di dominio**: lo stato di riferimento è la classe laterale dell'identità, e ogni altra classe laterale — rappresentata da un'operazione "persa" della scheda Matrice — genera un ulteriore stato di dominio, legato al riferimento da quell'operazione.

Per un **sottogruppo *t*-**, in particolare, il reticolo di traslazione è invariato ($T_G=T_H$): dal punto di vista della teoria dei gruppi, quindi, qui non esiste alcun **dominio di antifase (di traslazione)** — ogni stato di dominio differisce dal riferimento per un'autentica operazione del gruppo puntuale, mai per una semplice traslazione. La scheda riporta perciò sempre `antifase = 1` e `orientazione = totale`, cioè tutti i $[G:H]$ stati di dominio sono **domini di orientazione**.

Per una transizione ***k*- o isomorfa** la situazione è esattamente rovesciata: il gruppo puntuale è invariato, quindi c'è **un solo stato di orientazione**, e le traslazioni reticolari perdute generano **domini di antifase (di traslazione)** — la scheda riporta `orientazione = 1` e `antifase = totale`. Ogni traslazione perduta è elencata come simbolo di Seitz di pura traslazione, insieme al corrispondente vettore di antifase espresso nella cella del sottogruppo. Poiché tutti i domini di antifase condividono la stessa orientazione, le loro riflessioni fondamentali coincidono esattamente; solo le riflessioni di superstruttura (vedi la scheda **Nuove riflessioni**) portano una differenza di fase attraverso un confine di antifase.

La **legge di geminazione** per una coppia di domini di orientazione è la parte matriciale dell'operazione persa — una rotazione o una riflessione, espressa come agente sul reticolo diretto o su quello reciproco — che porta l'orientazione del reticolo di un dominio su quella dell'altro. Per una transizione a sottogruppo *t*-, questa operazione è per costruzione una simmetria del reticolo del gruppo *genitore* $G$: se dunque la metrica effettiva della struttura a bassa simmetria conserva ancora quella simmetria reticolare, i reticoli reciproci dei due domini coincidono esattamente dopo l'operazione di geminazione e gli spot di diffrazione coincidono in posizione, anche se le intensità possono differire — il caso idealizzato di geminazione *meroedrica* che questa scheda descrive. In una transizione reale la fase a bassa simmetria sviluppa tipicamente una piccola deformazione spontanea che conserva la metrica del genitore solo in modo approssimato, quindi in pratica la sovrapposizione è spesso solo approssimata (geminazione *pseudo-meroedrica*); questa scheda riporta la legge di geminazione dedotta dalla teoria dei gruppi, a metrica esatta, non una misura di quanto un particolare cristallo reale vi si avvicini.

Un caso degenere con l'elenco delle classi laterali vuoto viene riportato come `(dominio singolo)` (l'indice 1 non è mai mostrato come relazione).

![Scheda Domini e geminazioni](../../../assets/cap-it-auto/FormGroupRelations-tabDomains.png)

---

## Scheda Nuove riflessioni

Per una transizione a sottogruppo *t*-, elenca le riflessioni che diventano permesse dalla simmetria in $H$ pur essendo sistematicamente assenti in $G$ — cioè le riflessioni che le condizioni di riflessione del genitore (dalla scheda [Condizioni](../../2-symmetry-information.md)) vietano, ma quelle di $H$ no. La finestra di ricerca si imposta con il selettore **Finestra di ricerca** della scheda: $|h|,|k|,|l|\le4$ per impostazione predefinita, regolabile da 2 a 8 (limiti maggiori possono elencare molte più riflessioni).

Poiché un sottogruppo *t*- non ingrandisce mai la cella elementare, queste **non** sono riflessioni di superstruttura/a indici frazionari — restano $(h,k,l)$ interi della cella del genitore, e diventano *permesse* soltanto perché un piano di slittamento o un asse elicoidale che le obbligava ad annullarsi non è più presente. (Autentiche riflessioni di superstruttura a indici frazionari del genitore diventano possibili solo quando la cella stessa si ingrandisce, il che accade per un sottogruppo *k*-, non per un sottogruppo *t*-.) Una riflessione che compare qui è soltanto *permessa* dalla simmetria; che sia effettivamente osservata dipende comunque dal fattore di struttura della struttura reale a simmetria più bassa.

Per una **relazione *k*- o isomorfa** la scheda elenca le nuove riflessioni **indicizzate sulla cella del sottogruppo** (di nuovo entro la finestra di ricerca) e classifica ciascuna nell'ultima colonna:

- le **riflessioni di superstruttura** corrispondono a indici *frazionari* del genitore, mostrati tra parentesi (es. `(1/2 0 1)`) — compaiono unicamente perché la cella si è ingrandita;
- le **riflessioni liberate** sono intere nella cella del genitore, ma erano vietate da una condizione di riflessione del genitore che il sottogruppo rimuove — al loro posto è mostrata la regola del genitore rimossa (rientra qui anche la perdita di traslazioni di centratura, es. un genitore centrato $I$ che perde la sua condizione $h+k+l$ pari).

Le riflessioni permesse sia nel genitore sia nel figlio (riflessioni fondamentali) non sono elencate. Se il tipo di gruppo spaziale del figlio non è stato identificato, le condizioni di riflessione del figlio sono ignote e la scheda dichiara che la previsione non è possibile.

---

## Scheda Gruppi puntuali

La scheda mostra il **diagramma di Hasse dei 32 tipi di gruppi puntuali cristallografici** (le classi cristalline geometriche), ordinati secondo le relazioni di sottogruppo. Ogni nodo rappresenta un tipo di gruppo puntuale. L'asse verticale indica l'ordine del gruppo in scala logaritmica, da 1 in basso a 48 in alto. A sinistra si trovano i gruppi puntuali trigonali ed esagonali, a destra quelli cubici, tetragonali e ortorombici. Un arco indica una relazione di sottogruppo *massimale* (relazione di copertura), senza tipi intermedi. Fra i 32 tipi ci sono esattamente 80 archi. L'insieme parzialmente ordinato *non* è un reticolo in senso matematico, perché ha due elementi massimali non confrontabili, $m\bar3m$ e $6/mmm$.

- Il gruppo puntuale del gruppo spaziale che stai sfogliando porta un alone azzurro tenue (come il nodo corrente della scheda Diagramma) ed è, per impostazione predefinita, il tipo *messo a fuoco*.
- **Fai clic** su un nodo qualsiasi per mettere a fuoco quello: i suoi **tipi di sottogruppi si evidenziano in blu**, i suoi **tipi di supergruppi in arancione**, e i numeri sugli archi del nodo messo a fuoco sono l'**indice** (rapporto fra gli ordini) di quel passo massimale. I tipi non legati al fuoco restano grigi. Un clic sullo spazio vuoto riporta il fuoco al gruppo puntuale corrente. (Il clic non naviga mai da nessuna parte — un tipo di gruppo puntuale corrisponde a molti gruppi spaziali, non a uno solo.)
- La didascalia in alto riassume il tipo messo a fuoco: i simboli di Hermann–Mauguin e di Schoenflies, l'ordine del gruppo $|G|$, quanti dei 230 tipi di gruppi spaziali gli appartengono e le dimensioni dei suoi insiemi di sottogruppi/supergruppi.

Questo diagramma è l'ombra, a livello di gruppi puntuali, del teorema di Hermann: un passo di sottogruppo *t*- nell'albero scende qui esattamente di un arco (l'indice fra i gruppi spaziali di un passo *t*- è uguale all'indice dei gruppi puntuali sull'arco), mentre i passi *k*- e isomorfi restano sullo stesso nodo.

![Scheda Gruppi puntuali](../../../assets/cap-it-auto/FormGroupRelations-tabPointGroups.png)

---

## Scheda Elementi e posizioni

Laddove la scheda **Matrice** elenca le operazioni mantenute e perse sotto forma di tabella, questa scheda mostra la stessa informazione in modo *geometrico*, nelle due figure che i cristallografi già leggono affiancate nel Vol. A delle ITA: a sinistra, il [diagramma degli elementi di simmetria](symbols-and-diagrams.md#symmetry-element-diagram) del genitore (assi, piani e centri di inversione); a destra, il **diagramma delle posizioni generali** del genitore. Entrambe seguono un'unica regola di colore — **ciò che sopravvive in $H$ è nero, ciò che va perduto è giallo**, con la cella elementare disegnata in blu al di sotto — cosicché la scheda risponde a colpo d'occhio: quali elementi di simmetria si rompono, e come si suddivide l'orbita della posizione generale, quando il cristallo si trasforma da $G$ al sottogruppo $H$. La direzione di proiezione (⟂ *a*, *b* o *c*) è scelta automaticamente per il sistema cristallino del genitore, e l'intestazione indica la relazione, il suo tipo e indice, e la proiezione.

**Sinistra — elementi di simmetria.**

- La sovrapposizione disegna in nero gli elementi di simmetria ricostruiti direttamente dall'insieme di operazioni di $H$ stesso, sopra gli elementi del genitore andati perduti, in giallo — così gli elementi mantenuti sono esattamente quelli che ricompaiono in $H$, senza doverli indovinare simbolo per simbolo.
- Un elemento di simmetria che degrada a uno di ordine inferiore è mostrato con il solo simbolo superstite: dove un asse di ordine 4 conserva soltanto il suo asse di ordine 2, compare unicamente il **simbolo nero di ordine 2**. Un elemento perso è stampato in giallo solo dove nulla sopravvive nel suo luogo geometrico, così la simmetria superstite resta leggibile.

La figura di sinistra tratta tre situazioni, a seconda di come la cella del sottogruppo si rapporta a quella del genitore:

- **Stessa cella convenzionale** — sottogruppi *translationengleiche* (*t*-) e sottogruppi *klassengleiche* (*k*-) che rimuovono soltanto vettori di centratura ($\det$ della base del sottoreticolo $= 1$). Qui gli elementi di $H$ vivono nella cella del genitore, cosicché la sovrapposizione è una figura di una sola cella del genitore. (Una relazione *k*- che rimuove la centratura, ad es. centrato $I$ o $F$ $\to$ primitivo, fa diventare gialli gli assi elicoidali e i piani di slittamento generati dalla centratura.)
- **Ingrandimento di cella nel piano** — relazioni *k*- o isomorfe il cui ingrandimento giace nel piano *a*–*b* ($a'=n_a a$, $b'=n_b b$, con *c* invariato) in un genitore ortorombico, tetragonale o cubico. La cella ingrandita è disegnata (proiettata ⟂ *c*) come una griglia $n_a\times n_b$ di tessere della cella del genitore, e **ogni tessera è colorata in modo indipendente**: un elemento di simmetria mantenuto in $H$ appare in nero nelle tessere in cui quella copia sopravvive, e in giallo dove l'ingrandimento della cella l'ha rimosso — così un raddoppio di cella si vede direttamente come una copia su due che diventa gialla.
- **Altrimenti** (ingrandimento lungo l'asse di vista $c$, cambi di cella obliqui/non ortogonali, genitori esagonali/trigonali/monoclini) la simmetria perduta non può essere disegnata senza ambiguità in una proiezione 2-D, cosicché la scheda mostra una breve nota che rimanda alle schede **Domini e geminazioni** e **Nuove riflessioni**, che già contengono l'informazione sulla simmetria reticolare perduta per quei casi.

**Destra — posizioni generali.** Sotto $G$ tutti i punti disegnati formano un'unica orbita (una sola posizione generale); sotto $H$ quell'orbita si suddivide in $[G:H]$ sotto-orbite (confronta la scheda **Suddivisione orbita**). La sotto-orbita che contiene il punto rappresentativo — l'insieme che resta un'unica posizione generale di $H$ — è disegnata in **nero**; i punti delle altre sotto-orbite, non più equivalenti ad essa una volta abbassata la simmetria, sono **gialli**. Quando i punti generati da operazioni proprie e improprie coincidono in proiezione si usa il *cerchio diviso* standard delle ITA: un cerchio suddiviso da una linea verticale, con una virgola che contrassegna la metà speculare e un'etichetta di altezza (`+`, `½−`, …) accanto a ciascuna metà. **Se un cerchio diviso comprende posizioni perdute, la linea di divisione e le etichette delle altezze corrispondenti sono gialle.** La virgola indica la metà speculare e ne assume il colore. La colorazione dell'orbita è mostrata per le relazioni a cella invariata (*t*- e *k*- che rimuovono la centratura); per le relazioni con ingrandimento di cella il pannello destro mostra invece una breve nota.

Per i gruppi spaziali R mostrati nell'impostazione ad assi romboedrici (Rho), nessuna delle due figure può essere disegnata in questa proiezione; la scheda mostra invece una nota, ed entrambi i diagrammi sono disponibili nell'impostazione ad assi esagonali (Hex) dello stesso gruppo spaziale R.

![Scheda Elementi e posizioni](../../../assets/cap-it-auto/FormGroupRelations-tabElements.png)

---

## Limitazioni attuali

I motori del browser per i sottogruppi *t*- e *k*-, le ricerche inverse dei supergruppi *t*- e *k*- e la classificazione isomorfa (IIc) sono pienamente implementati e verificati in modo indipendente rispetto alle tabelle delle operazioni dei gruppi spaziali, e le schede **Suddivisione orbita**, **Domini e geminazioni** e **Nuove riflessioni** sono operative per ogni tipo di relazione. Le limitazioni residue sono mostrate come tali, anziché omesse in silenzio:

- **I sottogruppi isomorfi sono enumerati fino al limite del selettore (per impostazione predefinita indice ≤ 4, al massimo 27).** Una serie isomorfa continua indefinitamente verso indici più alti, quindi la nota in grigio sul ramo indica sempre il limite corrente, invece di fingere che l'elenco sia completo. Il raggruppamento in orbite del normalizzatore si basa su una ricerca limitata dei generatori del normalizzatore; è verificato rispetto alle ITA A1 per i casi testati, ma una dimostrazione formale di completezza per ogni gruppo resta un lavoro futuro — nel peggiore dei casi un'orbita potrebbe apparire suddivisa in più righe, mai fusa erroneamente.
- I **supergruppi *k*-** vengono calcolati in background al primo utilizzo (la ricerca inversa richiede le tabelle dei sottogruppi *k*- di ogni tipo della stessa classe cristallina); l'albero mostra per breve tempo un nodo in grigio *"calcolo in corso…"* (e il Diagramma una nota d'angolo *"k: calcolo in corso…"*) finché non è pronta.

---

## Glossario

| Termine | Significato |
|---|---|
| Sottogruppo massimale / supergruppo minimale | Un sottogruppo (supergruppo) senza nessun'altra relazione di sottogruppo strettamente compresa fra esso e $G$ |
| Indice $[G:H]$ | Il numero di classi laterali di $H$ in $G$ |
| *translationengleiche* (*t*-) | Stesso reticolo di traslazioni, gruppo puntuale più piccolo; indice = indice dei gruppi puntuali |
| *klassengleiche* (*k*-) | Stesso tipo di gruppo puntuale, sottoreticolo proprio delle traslazioni (cella primitiva più grande). Indice = indice dei reticoli |
| Sottogruppo isomorfo | Un sottogruppo di tipo *k* dello stesso tipo affine di gruppo spaziale di $G$ |
| Classe di coniugio (entro $G$) | L'insieme delle realizzazioni $G$-coniugate ($gHg^{-1}$) di una stessa relazione di sottogruppo |
| Dominio di orientazione | Uno stato di dominio legato al riferimento da un'operazione del gruppo puntuale |
| Dominio di antifase (di traslazione) | Uno stato di dominio legato al riferimento soltanto da una traslazione perduta (possibile per le transizioni *k*-, non per le *t*-) |
| Legge di geminazione | La parte matriciale di un'operazione persa, che porta il reticolo di un dominio di orientazione su quello di un altro |

---

## Vedi anche

- [2. Informazioni di simmetria](../../2-symmetry-information.md) — la guida alla GUI che questa appendice spiega.
- [A4.1. Simboli dei gruppi spaziali e diagrammi di simmetria](symbols-and-diagrams.md) — il vocabolario dei simboli di Seitz e dei tipi geometrici usato in tutte le schede Matrice e Domini e geminazioni.
- [Appendice A4. Simmetria e gruppi spaziali](index.md)
