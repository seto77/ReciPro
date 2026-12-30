# A4.1. Simboli dei gruppi spaziali e diagrammi di simmetria

Questa pagina spiega come leggere il pannello di identità del gruppo spaziale, le schede **Operazioni**/**Proprietà**/**Impostazioni** e i due diagrammi nella parte bassa di [Informazioni di simmetria](../../2-symmetry-information.md). Tutta la notazione segue le *International Tables for Crystallography* (ITA), Vol. A.

---

## Simboli di Hermann–Mauguin (HM)

Il **simbolo del gruppo puntuale** (riquadro superiore, *Gruppo puntuale*) descrive la sola simmetria macroscopica del cristallo; il **simbolo del gruppo spaziale** (riquadro inferiore, *Gruppo spaziale*) vi aggiunge la centratura del reticolo e le eventuali componenti elicoidali/di slittamento.

### Lettera del reticolo

Il simbolo del gruppo spaziale inizia con una delle sette lettere di reticolo standard:

| Lettera | Significato |
|---|---|
| `P` | Primitivo |
| `A`, `B`, `C` | A base centrata (centratura rispettivamente sulla faccia *bc*, *ac* o *ab*) |
| `I` | A corpo centrato |
| `F` | A facce centrate |
| `R` | Romboedrico (un reticolo trigonale a sé stante; spesso descritto in *assi esagonali*, nel qual caso la cella contiene tre punti reticolari) |

### Direzioni di simmetria

Dopo la lettera del reticolo, ogni posizione del simbolo rappresenta una **direzione di simmetria**, fissata dal sistema cristallino: la direzione di un asse di rotazione/elicoidale, o la normale di un piano di riflessione/slittamento.

| Sistema cristallino | 1ª posizione | 2ª posizione | 3ª posizione |
|---|---|---|---|
| Triclino | *(nessuna — solo `1` o `-1`)* | | |
| Monoclino | $[010]$ (asse unico $b$, convenzione di ReciPro) | | |
| Ortorombico | $[100]$ | $[010]$ | $[001]$ |
| Tetragonale | $[001]$ | $[100],[010]$ | $[110],[1\bar 10]$ |
| Trigonale / Esagonale | $[001]$ | $[100],[010],[\bar 1\bar 1 0]$ | $[1\bar 10],[120],[\bar 2\bar 1 0]$ |
| Cubico | $[100],[010],[001]$ | $[111]$ *(e le altre 3 diagonali di corpo)* | $[1\bar 10],[110]$ *(e le altre 4 diagonali di faccia)* |

Una singola posizione viene riempita secondo queste regole:

- Un numero semplice $n$ ($n=1,2,3,4,6$) : un asse di **rotazione** di ordine $n$ lungo quella direzione.
- Un asse elicoidale $n_p$ (es. $2_1$, $4_2$, $6_3$) : una rotazione di $360°/n$ *combinata con* una traslazione di $p/n$ del periodo reticolare lungo l'asse. Ad esempio, $6_3$ significa ruotare di $60°$ e traslare di metà dello spigolo di cella lungo $c$.
- Una lettera semplice ($m,a,b,c,n,d,e$) senza numero di rotazione davanti : un **piano di riflessione o di slittamento** perpendicolare a quella direzione (il significato della lettera è lo stesso dei diagrammi, più avanti).
- $n/m$ oppure $n_p/m$ : un asse di rotazione/elicoidale **con** un piano di riflessione a esso perpendicolare.
- $-n$ (es. $-1,-3,-4,-6$) : un asse di **rotoinversione** (ruotare di $360°/n$, poi invertire rispetto a un punto sull'asse). $-1$ da solo denota un puro centro di inversione. Una rotoinversione binaria ($-2$) equivale a una riflessione e nella notazione di Hermann–Mauguin si indica con $m$.

### Simbolo corto e simbolo completo

Il simbolo **corto** (quello citato di solito) omette gli elementi di simmetria implicati dagli altri; il simbolo **completo** esplicita ogni direzione (campi *Simbolo HM (corto)* e *Simbolo HM (completo)*). Ad esempio, il gruppo spaziale No. 62 è $Pnma$ in forma corta e $P\,2_1/n\,2_1/m\,2_1/a$ in forma completa: i tre assi elicoidali $2_1$ sono implicati dai tre piani di slittamento/riflessione e dal gruppo puntuale $mmm$, quindi il simbolo corto li omette. Per la maggior parte dei gruppi spaziali i due coincidono.

### Simboli di Schoenflies (SF) e di Hall

Il **simbolo di Schoenflies** di un gruppo spaziale (es. $D_{2h}^{16}$) è il simbolo del gruppo puntuale ($D_{2h}$) con un apice che è solo un numero progressivo all'interno di quel gruppo puntuale; non ha significato geometrico.

Il **simbolo di Hall** è una notazione progettata per i computer: indica il tipo di reticolo, le operazioni generatrici e, se necessario, uno spostamento dell'origine. Il simbolo da solo definisce l'esatto insieme di operazioni, senza una tabella di corrispondenza dei setting e delle scelte di origine. Scelte diverse dei generatori danno simboli di Hall diversi, ugualmente validi, per lo stesso gruppo.

---

## Operazioni di simmetria (scheda Operazioni)

La scheda **Operazioni** elenca ogni operazione di simmetria della posizione generale per il setting corrente (comprese quelle generate dalle traslazioni di centratura del reticolo) in tre notazioni:

| Colonna | Esempio | Significato |
|---|---|---|
| Coordinate | `-y, x-y, z+1/3` | La tripletta di coordinate $(x,y,z)\mapsto(x',y',z')$, cioè la mappa affine $x'=Rx+t$ scritta in forma algebrica (convenzione ITA/CIF). |
| Seitz | `3+ [111]` | Un simbolo compatto: ordine e verso della rotazione propria o elicoidale (`3+`), direzione dell'asse (`[111]`) e — se presente — la traslazione dell'operazione, es. `2₁ [001] 0,0,1/2`. Una riflessione pura è `m`, l'identità è `1`, l'inversione è `-1`. |
| Tipo | `3-fold rotation (3+) [111]` | Una classificazione dell'operazione in linguaggio corrente: `Identity`, `Inversion centre at …`, `n-fold rotation`, `nₚ screw axis`, `Mirror plane m`, un `a/b/c/n/d`-`glide plane`, oppure una `n`-fold `rotoinversion`, ciascuna con la propria direzione (e, per il centro di inversione, la posizione). |

---

## Classificazione secondo la teoria dei gruppi (scheda Proprietà)

La scheda **Proprietà** riporta le classificazioni standard del gruppo spaziale corrente. Nessuna di esse richiede una metrica (la forma della cella elementare); dipendono soltanto dalla simmetria del tipo di gruppo spaziale.

**Centrosimmetrico** — il gruppo contiene un'operazione della forma $\{-I \mid t\}$ (un'inversione rispetto al punto $t/2$, che non deve necessariamente essere l'origine). Un centro di inversione inverte ogni direzione, quindi un gruppo centrosimmetrico non può mai essere polare, e $-I$ ha determinante $-1$, quindi non può mai essere di Sohncke.

**Gruppo di Sohncke (che conserva l'orientazione)** — la parte matriciale $R$ di *ogni* operazione ha $\det R=+1$: il gruppo contiene solo l'identità, traslazioni, rotazioni proprie e rotazioni elicoidali, mai una riflessione, uno slittamento, un'inversione o una rotoinversione. 65 dei 230 tipi di gruppi spaziali sono gruppi di Sohncke. Un cristallo di un solo enantiomero, o una struttura cristallina chirale come il quarzo, deve avere un gruppo di Sohncke.

**Coppia enantiomorfa** — fra i 65 tipi di Sohncke, 11 coppie (22 tipi) sono legate l'una all'altra *soltanto* da una trasformazione che inverte l'orientazione: una riflessione trasforma un membro della coppia nell'altro, e nessuna rietichettatura di assi destrorsi lo riporta indietro. Le 11 coppie sono costruite su assi elicoidali di verso opposto:

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

I restanti $65-22=43$ tipi di Sohncke sono la propria immagine speculare (achirali *in quanto tipi di gruppo spaziale*, anche se ogni singola struttura che vi appartiene resta comunque chirale).

**Simmorfico** — con un'opportuna origine comune, i rappresentanti di tutte le operazioni modulo le traslazioni reticolari (comprese quelle di centratura) possono avere parte traslazionale nulla. 73 dei 230 tipi di gruppi spaziali sono simmorfici. In modo equivalente, nella cella esiste un punto il cui gruppo di simmetria del sito è isomorfo all'intero gruppo puntuale. Il simbolo HM standard non contiene simboli di assi elicoidali o piani di slittamento. Uno spostamento dell'origine può introdurre parti traslazionali nelle coordinate, e la combinazione con traslazioni reticolari può produrre rotazioni elicoidali o riflessioni con slittamento, ma la classificazione non cambia.

**Polare** — se esiste una direzione $v$ che soddisfa $Rv=v$ per la parte matriciale di *ogni* operazione (una direzione invertita in $-v$ non conta). Il risultato è **nessuna** (nessuna direzione siffatta), un singolo asse $[uvw]$, ogni direzione di un dato piano, oppure **qualsiasi** direzione (solo per il gruppo puntuale $1$). Un asse polare è la direzione lungo la quale una polarizzazione elettrica spontanea è permessa dalla simmetria.

**Famiglia cristallina, sistema reticolare, tipo di Bravais** — le classificazioni IUCr della simmetria cristallina e dei reticoli comprendono 6 **famiglie cristalline**, 7 **sistemi cristallini**, 7 **sistemi reticolari** e 14 **tipi di reticoli di Bravais**. La sottigliezza è la **famiglia cristallina esagonale**: come **sistemi cristallini** si divide in *trigonale* ed *esagonale*, ma come **sistemi reticolari** in *esagonale* e *romboedrico*. Un gruppo spaziale trigonale appartiene al sistema reticolare esagonale se il suo reticolo è di tipo $P$, o al sistema reticolare romboedrico se è centrato $R$. Tutti i gruppi spaziali del sistema cristallino esagonale appartengono al sistema reticolare esagonale. Quando il simbolo di reticolo del setting differisce dal tipo di Bravais standard, vengono mostrati entrambi, ad es. `oS (oA)`, `mS (mI)`, `aP (aC)`.

**Classe cristallina aritmetica** — l'abbinamento di un simbolo di gruppo puntuale, orientato rispetto al reticolo, con una lettera di reticolo di Bravais, es. `4mmP`; in totale ne esistono 73. `3m1` e `31m` sono i due modi non equivalenti in cui un gruppo puntuale $3m$ può disporsi rispetto a un reticolo esagonale.

**Simmetria di Patterson** — il tipo di reticolo insieme alla *classe di Laue* (il gruppo puntuale centrosimmetrico ottenuto aggiungendo $-1$ al gruppo puntuale proprio del gruppo spaziale), senza traslazioni elicoidali/di slittamento: es. `Pmmm` per tutti i 30 gruppi spaziali ortorombici a reticolo $P$. È la simmetria della funzione di Patterson calcolata dalle *intensità* di diffrazione $|F|^2$ nell'approssimazione cinematica: una traslazione di slittamento/elicoidale cambia la fase del fattore di struttura ma non $|F|^2$ (le assenze sistematiche e i picchi di Harker nella mappa di Patterson possono comunque darne indizio). Per la diffrazione elettronica dinamica ciò non vale esattamente; vedi l'[Appendice A3](../a3-bloch-wave/index.md).

### Proprietà fisiche permesse dalla simmetria

Le ultime righe della scheda Proprietà riportano se una proprietà fisica macroscopica è **permessa dalla simmetria** per il gruppo puntuale corrente (secondo Nye, "Physical Properties of Crystals"). È solo una condizione necessaria: se un cristallo reale mostri l'effetto (ad esempio una polarizzazione commutabile, cioè vera ferroelettricità), e quanto sia grande, dipende dalla sua chimica e dalla sua struttura.

| Proprietà | Condizione di simmetria | Gruppi puntuali |
|---|---|---|
| Piroelettrico / ferroelettrico | Polare (è permesso un vettore polare di rango 1 — la polarizzazione spontanea) | i 10 gruppi puntuali polari |
| Piezoelettrico | Non centrosimmetrico **e** gruppo puntuale $\ne 432$ | 20 dei 21 gruppi puntuali non centrosimmetrici |
| Generazione di seconda armonica ($\chi^{(2)}$ di dipolo elettrico di volume) | Stessa condizione della piezoelettricità (un tensore polare di rango 3) | gli stessi 20 gruppi puntuali |
| Attività ottica (girotropia naturale) | Gli 11 gruppi puntuali contenenti solo rotazioni proprie, più altri quattro che ammettono l'attività ottica pur contenendo riflessioni o rotoinversioni | $1,2,3,4,6,222,32,422,622,23,432$ e $m,mm2,\bar4,\bar42m$ — 15 gruppi puntuali in totale |

$432$ è l'unico gruppo puntuale non centrosimmetrico che vieta sia la piezoelettricità sia la SHG: la sua simmetria rotazionale impone che i corrispondenti tensori polari di rango tre siano nulli.

### Scheda Impostazioni

Elenca tutte le scelte tabulate di origine e di setting degli assi che condividono il numero IT del gruppo spaziale corrente (ad es. le due scelte di origine di $Fd\bar 3m$, o le diverse scelte di cella di un gruppo monoclino), ciascuna con il proprio simbolo HM e Hall.

---

## Diagramma degli elementi di simmetria {#symmetry-element-diagram}

![Diagrammi degli elementi di simmetria e delle posizioni generali](../../../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

Il diagramma di sinistra è il diagramma di simmetria in stile ITA Vol. A per il setting corrente, proiettato lungo l'asse scelto con il controllo **Direzione** (`a`/`b`/`c`).

**Gli assi perpendicolari alla pagina** sono disegnati come simboli puntuali pieni la cui forma indica l'ordine di rotazione. Il numero e la disposizione delle piccole code ("alette") di un asse elicoidale ne indicano la traslazione e la chiralità; $3_1$ e $3_2$, ad esempio, sono l'uno l'immagine speculare dell'altro.

| Simbolo | Elemento |
|---|---|
| Lente piena (ovale appuntito) | Asse di rotazione binario |
| Lente piena con un'aletta | Asse elicoidale $2_1$ |
| Triangolo pieno | Asse di rotazione ternario |
| Triangolo pieno con code | Asse elicoidale $3_1$ / $3_2$ |
| Quadrato pieno | Asse di rotazione quaternario |
| Quadrato pieno con code | Asse elicoidale $4_1$ / $4_2$ / $4_3$ |
| Esagono pieno | Asse di rotazione senario |
| Esagono pieno con code | Asse elicoidale $6_1 \ldots 6_5$ |
| Piccolo cerchio vuoto | Centro di inversione ($-1$) |
| Simbolo combinato vuoto/pieno | Asse di rotoinversione ($-3,-4,-6$) |

Le frecce e i simboli associati indicano la direzione e il tipo degli assi inclinati rispetto al piano della pagina o contenuti in esso. Nel sistema cubico ne sono esempi gli assi lungo le diagonali del cubo $\langle 111\rangle$ e delle facce $\langle 110\rangle$.

Per i **piani perpendicolari alla pagina** si usano i tipi di linea della tabella seguente; i piani paralleli alla pagina sono indicati da simboli agli angoli. La lettera di un piano di slittamento dà la direzione e la lunghezza del vettore di slittamento. Dall'asse di proiezione dipende se tale vettore giace nel piano della pagina.

| Stile di linea | Piano |
|---|---|
| Linea continua | Piano di riflessione $m$ |
| Tratteggio lungo | Slittamento assiale con traslazione nel piano della pagina ($a$ o $b$ per la proiezione lungo $c$) |
| Linea punteggiata | Slittamento assiale con traslazione lungo l'asse di proiezione ($c$ per la proiezione lungo $c$) |
| Linea tratto-punto | Slittamento diagonale $n$ |
| Linea tratto-punto con freccia | Slittamento a diamante $d$ (una traslazione di un quarto di cella; si presenta solo nelle celle centrate) |
| Linea a tratto e due punti | Doppio slittamento $e$ — due vettori di slittamento assiali perpendicolari fra loro nello stesso piano (solo nelle celle centrate) |

Un'etichetta di altezza frazionaria (es. `1/4`) accanto a un simbolo ne dà la coordinata lungo l'asse di proiezione ogniqualvolta l'elemento non giace nel piano ad altezza 0.

!!! note "Gruppi cubici a reticolo F: viene disegnata solo una parte della cella"
    Per i gruppi spaziali cubici a centratura $F$ è disegnato solo il quarto in alto a sinistra della cella proiettata, perché altrimenti il diagramma sarebbe troppo denso per essere leggibile. Il resto si ricava dalle traslazioni di centratura e dagli elementi di simmetria disegnati.

---

## Diagramma delle posizioni generali

Il diagramma di destra traccia le posizioni equivalenti generali, cioè l'orbita di un punto generico $(x,y,z)$ sotto ogni operazione del gruppo spaziale, in stile ITA:

- Ogni **cerchio** indica la posizione proiettata di uno o più punti equivalenti per simmetria.
- Una **virgola** dentro un cerchio contrassegna una copia generata da un'operazione *di seconda specie* (una riflessione, uno slittamento, un'inversione o una rotoinversione); la sua chiralità è opposta a quella del punto originale.
- Un **cerchio diviso** (metà semplice, metà con virgola) contrassegna una posizione in cui una copia da operazione propria e una copia da operazione impropria si proiettano sullo stesso punto.
- L'etichetta di altezza accanto a un cerchio (`+`, `−`, `½+`, …) dà la coordinata frazionaria lungo l'asse di proiezione. Per esempio, in proiezione lungo $c$, `+` indica $z$, `−` indica $-z$ e `½+` indica $z+\tfrac12$.
- (Solo per i gruppi spaziali cubici) sottili linee ausiliarie collegano tre cerchi legati da un asse ternario lungo una diagonale di corpo $\langle111\rangle$.
- Quando più punti equivalenti della stessa chiralità coincidono in proiezione, un cerchio o la metà di un cerchio diviso riporta più etichette di altezza. Per i reticoli cubici a facce centrate si mostra solo il quarto superiore sinistro della cella proiettata. Il conteggio dei cerchi da solo non dà quindi la **molteplicità** della posizione generale; verificarla nella scheda [Posizioni di Wyckoff](../../2-symmetry-information.md).

Se i cerchi si sovrappongono e il diagramma è difficile da leggere, cambiare le coordinate frazionarie del punto $(x,y,z)$ nelle caselle **a** / **b** / **c** accanto al pulsante **Copia** delle posizioni generali.

---

## Vedi anche

- [2. Informazioni di simmetria](../../2-symmetry-information.md) — la guida alla GUI che questa appendice spiega.
- [A4.2. Relazioni gruppo–sottogruppo](group-subgroup-relations.md) — riutilizza il vocabolario dei simboli di Seitz e dei tipi geometrici introdotto qui.
- [Appendice A4. Simmetria e gruppi spaziali](index.md)
