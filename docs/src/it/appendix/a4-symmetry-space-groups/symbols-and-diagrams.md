# A4.1. Simboli dei gruppi spaziali e diagrammi di simmetria

Questa pagina spiega tutto ciò che compare nella metà superiore di [Informazioni di simmetria](../../2-symmetry-information.md) (il pannello di identità del gruppo spaziale e le schede **Operazioni**/**Proprietà**/**Impostazioni**) e i due diagrammi schematici nella parte bassa della finestra. Tutta la notazione segue le *International Tables for Crystallography* (ITA), Vol. A.

---

## Simboli di Hermann–Mauguin (HM)

Un simbolo di Hermann–Mauguin ha due livelli: il **simbolo del gruppo puntuale** (riquadro superiore, *Gruppo puntuale*) descrive la sola simmetria macroscopica del cristallo, mentre il **simbolo del gruppo spaziale** (riquadro inferiore, *Gruppo spaziale*) vi aggiunge la centratura del reticolo e le eventuali componenti elicoidali/di slittamento.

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

Dopo la lettera del reticolo, ogni posizione rimanente del simbolo rappresenta una **direzione di simmetria** — una direzione del cristallo lungo la quale giace un asse di rotazione/elicoidale, e/o perpendicolarmente alla quale giace un piano di riflessione/slittamento. Quali direzioni fisiche queste posizioni indichino, e in quale ordine, è fissato dal sistema cristallino:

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
- Un asse elicoidale $n_p$ (es. $2_1$, $4_2$, $6_3$) : una rotazione di $360°/n$ *combinata con* una traslazione di $p/n$ del periodo reticolare lungo l'asse. Ad esempio $2_1$ (una "vite binaria") significa ruotare di $180°$ **e** traslare di metà dello spigolo di cella lungo l'asse; $6_3$ significa ruotare di $60°$ e traslare di metà dello spigolo di cella lungo $c$.
- Una lettera semplice ($m,a,b,c,n,d,e$) senza numero di rotazione davanti : un **piano di riflessione o di slittamento** perpendicolare a quella direzione (il significato della lettera è lo stesso dei diagrammi, più avanti).
- $n/m$ oppure $n_p/m$ : un asse di rotazione/elicoidale **con** un piano di riflessione a esso perpendicolare (i due elementi condividono la stessa direzione, uno lungo l'asse e uno di traverso).
- $-n$ (es. $-1,-3,-4,-6$) : un asse di **rotoinversione** (ruotare di $360°/n$, poi invertire rispetto a un punto sull'asse). $-1$ da solo denota un puro centro di inversione. Una rotoinversione binaria ($-2$) equivale a una riflessione e nella notazione di Hermann–Mauguin si indica con $m$.

### Simbolo corto e simbolo completo

Il simbolo HM **corto** (quello citato di solito) omette gli elementi di simmetria già implicati da quelli scritti; il simbolo **completo** esplicita ogni direzione. Ad esempio, il gruppo spaziale No. 62 è $Pnma$ in forma corta e $P\,2_1/n\,2_1/m\,2_1/a$ in forma completa — i tre assi elicoidali $2_1$ sono implicati dai tre piani di slittamento/riflessione insieme al gruppo puntuale $mmm$ del gruppo spaziale, quindi il simbolo corto li omette. I campi *Simbolo HM (corto)* e *Simbolo HM (completo)* di ReciPro li mostrano entrambi; per la maggior parte dei gruppi spaziali coincidono.

### Simboli di Schoenflies (SF) e di Hall

Il **simbolo di Schoenflies** (es. $D_{2h}^{16}$) nomina il tipo di gruppo puntuale ($D_{2h}$) e aggiunge un apice che si limita a enumerare *quale* gruppo spaziale di quella famiglia di gruppo puntuale sia questo — a differenza del simbolo HM, l'apice da solo non porta alcun significato geometrico diretto; bisogna cercarlo in tabella. ReciPro mostra il simbolo di Schoenflies sia per il gruppo puntuale sia per il gruppo spaziale.

Il **simbolo di Hall** è una notazione diversa, basata sui generatori e progettata per un'elaborazione informatica non ambigua: elenca un insieme minimo di operazioni generatrici insieme a un'origine esplicita, cosicché un programma può ricostruire l'esatto insieme di coordinate senza consultare una tabella di corrispondenza per sapere "quale setting/scelta di origine questo simbolo HM implichi". Un simbolo di Hall non è l'*unico* modo possibile di codificare un dato insieme di operazioni (scelte diverse dei generatori danno stringhe di Hall diverse, ugualmente valide, per lo stesso gruppo), ma ognuna è pienamente esplicita e reversibile di per sé. ReciPro mostra un simbolo di Hall generato sistematicamente per il setting corrente; la scheda **Impostazioni** (più avanti) elenca tutte le scelte tabulate di origine/setting che condividono il numero del gruppo spaziale corrente, ciascuna con il proprio simbolo HM e Hall.

---

## Operazioni di simmetria (scheda Operazioni)

La scheda **Operazioni** elenca ogni operazione di simmetria della posizione generale per il setting corrente (con le traslazioni di centratura del reticolo già espanse), in tre notazioni parallele:

| Colonna | Esempio | Significato |
|---|---|---|
| Coordinate | `-y, x-y, z+1/3` | La tripletta di coordinate $(x,y,z)\mapsto(x',y',z')$, cioè la mappa affine $x'=Rx+t$ scritta in forma algebrica (convenzione ITA/CIF). |
| Seitz | `3+ [111]` | Un simbolo compatto: ordine e verso della rotazione/elicogira (`3+`), direzione dell'asse (`[111]`) e — se presente — la traslazione dell'operazione, es. `2₁ [001] 0,0,1/2`. Una riflessione pura è `m`, l'identità è `1`, l'inversione è `-1`. |
| Tipo | `3-fold rotation (3+) [111]` | Una classificazione dell'operazione in linguaggio corrente: `Identity`, `Inversion centre at …`, `n-fold rotation`, `nₚ screw axis`, `Mirror plane m`, un `a/b/c/n/d`-`glide plane`, oppure una `n`-fold `rotoinversion`, ciascuna con la propria direzione (e, per il centro di inversione, la posizione). |

Il pulsante **Copia (CIF)** colloca l'elenco completo delle operazioni negli appunti come loop CIF `_space_group_symop_operation_xyz`. Questo vocabolario — simbolo di Seitz e tipo geometrico — ricompare in tutta la pagina [A4.2](group-subgroup-relations.md), dove ogni generatore mantenuto/perso di una relazione di sottogruppo è descritto nello stesso modo.

---

## Classificazione secondo la teoria dei gruppi (scheda Proprietà)

La scheda **Proprietà** riporta un insieme di classificazioni standard del gruppo spaziale corrente. Alcune di esse — centrosimmetrico, Sohncke e polare (e, da queste, le proprietà fisiche permesse elencate più avanti) — discendono direttamente dalla **parte matriciale** $R$ di ciascuna operazione (la parte lineare, di rotazione o di riflessione). Per la centrosimmetria occorre un'operazione con $R=-I$. La sua parte traslazionale determina la posizione del centro di inversione. Le altre — simmorfico, coppia enantiomorfa, famiglia cristallina/sistema reticolare/tipo di Bravais, classe cristallina aritmetica e simmetria di Patterson — sono proprietà del *tipo* di gruppo spaziale nel suo complesso (il suo numero IT, il tipo di reticolo e la classe di Laue), più che di una singola operazione. Nulla di tutto ciò richiede una metrica (la forma della cella elementare) — dipende soltanto dal contenuto astratto di simmetria e dalla classificazione del tipo di gruppo spaziale.

**Centrosimmetrico** — l'insieme delle operazioni contiene qualche operazione della forma $\{-I \mid t\}$ (un'inversione rispetto al punto $t/2$, che non deve necessariamente essere l'origine). Le proprietà di Sohncke e polare (più avanti) sono mutuamente esclusive con questa: un centro di inversione inverte ogni direzione, quindi un gruppo centrosimmetrico non può mai essere polare, e $-I$ ha determinante $-1$, quindi un gruppo centrosimmetrico non può mai essere di Sohncke.

**Gruppo di Sohncke (che conserva l'orientazione)** — la parte matriciale di *ogni* operazione ha $\det R=+1$: il gruppo contiene solo l'identità, traslazioni, rotazioni proprie e rotazioni elicoidali, mai una riflessione, uno slittamento, un'inversione o una rotoinversione. 65 dei 230 tipi di gruppi spaziali sono gruppi di Sohncke. Essere un gruppo di Sohncke è la condizione di simmetria perché una struttura sia compatibile con oggetti di chiralità definita (molecole chirali, proteine, quarzo, …) senza contenere anche le loro immagini speculari. È una nozione più ampia dell'appartenere a una *coppia* di tipi di gruppi spaziali genuinamente distinti e speculari — vedi **Coppia enantiomorfa**, subito sotto.

**Coppia enantiomorfa** — fra i 65 tipi di Sohncke, 11 coppie (22 tipi) sono legate l'una all'altra *soltanto* da una trasformazione che inverte l'orientazione, e da nessuna trasformazione propria (che la conserva): applicare una riflessione a un cristallo in uno di questi gruppi spaziali lo trasforma nell'altro membro della coppia, mai in sé stesso sotto alcuna rietichettatura degli assi. Le 11 coppie sono quelle costruite su assi elicoidali di verso opposto:

$$P4_1 / P4_3,\ \ P4_122 / P4_322,\ \ P4_12_12 / P4_32_12,\ \ P3_1/P3_2,\ \ P3_112/P3_212,\ \ P3_121/P3_221,$$
$$P6_1/P6_5,\ \ P6_2/P6_4,\ \ P6_122/P6_522,\ \ P6_222/P6_422,\ \ P4_332/P4_132.$$

I restanti $65-22=43$ tipi di Sohncke sono la propria immagine speculare (achirali *in quanto tipi di gruppo spaziale*, anche se ogni singola struttura che vi appartiene resta comunque chirale).

**Simmorfico** — uno dei 73 tipi di gruppi spaziali per i quali è possibile scegliere un'origine comune e un rappresentante per ciascuna classe laterale modulo le traslazioni reticolari in modo che tutti i rappresentanti scelti abbiano parte traslazionale nulla. In modo equivalente, nella cella esiste un punto il cui gruppo di simmetria del sito è isomorfo all'intero gruppo puntuale. Le eventuali traslazioni di centratura restano. La simmorficità riguarda le parti traslazionali associate alle operazioni del gruppo puntuale. Con questa scelta dell'origine, il gruppo puntuale e le traslazioni reticolari bastano a generare il gruppo spaziale, senza dover introdurre assi elicoidali o piani di slittamento. Le ITA adottano proprio questa origine per i tipi simmorfici. I simboli standard, breve e completo, non richiedono quindi simboli di assi elicoidali o piani di slittamento. Uno spostamento dell'origine può cambiare le coordinate della parte traslazionale di un'operazione, ma lascia invariata la componente intrinseca di traslazione elicoidale o di slittamento. Anche in un gruppo simmorfico, combinando le operazioni con traslazioni reticolari si possono ottenere rotazioni elicoidali o riflessioni con slittamento.

**Polare** — se esiste una direzione lasciata invariante, $Rv=v$, dalla parte matriciale di *ogni* operazione (non $\pm v$: una vera direzione polare deve essere preservata esattamente, non semplicemente invertita o lasciata come asse binario). I casi possibili sono: **nessuna** (nessuna direzione siffatta) &nbsp;/&nbsp; un singolo asse $[uvw]$ &nbsp;/&nbsp; un intero piano (ogni direzione in esso) &nbsp;/&nbsp; **qualsiasi** direzione (solo per il gruppo puntuale $1$). Un asse polare è la direzione lungo la quale una polarizzazione elettrica spontanea è permessa dalla simmetria (vedi la tabella delle proprietà fisiche più avanti).

**Famiglia cristallina, sistema reticolare, tipo di Bravais** — le classificazioni IUCr della simmetria cristallina e dei reticoli comprendono 6 **famiglie cristalline**, 7 **sistemi cristallini**, 7 **sistemi reticolari** e 14 **tipi di reticoli di Bravais**. La sottigliezza è la **famiglia cristallina esagonale**: come **sistemi cristallini** si divide in *trigonale* ed *esagonale*, ma come **sistemi reticolari** si divide in modo diverso, in *esagonale* e *romboedrico* — un gruppo spaziale trigonale ricade nel sistema reticolare esagonale se il suo reticolo è di tipo $P$, o nel sistema reticolare romboedrico se è centrato $R$. Tutti i gruppi spaziali del sistema cristallino esagonale appartengono al sistema reticolare esagonale. Quando il simbolo di reticolo del setting differisce dal tipo di Bravais standard, vengono mostrati entrambi, ad es. `oS (oA)`, `mS (mI)`, `aP (aC)`. <!-- 261106Cl 作者の決定 B8 -->

**Classe cristallina aritmetica** — l'abbinamento di un simbolo di gruppo puntuale (eventualmente risolto per direzioni) con una lettera di reticolo di Bravais, es. `4mmP`; in totale esistono 73 classi cristalline aritmetiche. Poiché alcuni simboli di gruppo puntuale (`3m1` vs. `31m`, per i due modi non equivalenti in cui un gruppo puntuale $3m$ può disporsi rispetto a un reticolo esagonale) codificano già la propria orientazione rispetto al reticolo, citare il simbolo di gruppo puntuale orientato insieme alla lettera di reticolo basta a nominare la classe senza ambiguità.

**Simmetria di Patterson** — il tipo di reticolo insieme alla *classe di Laue* (il gruppo puntuale centrosimmetrico ottenuto aggiungendo $-1$ al gruppo puntuale proprio del gruppo spaziale), con tutta l'informazione elicoidale/di slittamento eliminata: es. `Pmmm` per uno qualsiasi dei 30 gruppi spaziali ortorombici a reticolo $P$, indipendentemente da quali di essi abbiano piani di slittamento. È la simmetria della funzione di Patterson calcolata dalle *intensità* di diffrazione $|F|^2$ nell'approssimazione cinematica, perché $|F|^2$ è insensibile allo sfasamento introdotto da una traslazione di slittamento/elicoidale (anche se le assenze sistematiche che essa causa, e i picchi di Harker nella mappa di Patterson, possono comunque tradirne indirettamente la presenza). Per la diffrazione elettronica dinamica questo quadro cinematico non vale esattamente; vedi l'[Appendice A3](../a3-bloch-wave/index.md).

### Proprietà fisiche permesse dalla simmetria

Le ultime righe della scheda Proprietà riportano se una data proprietà fisica macroscopica è **permessa dalla simmetria** per il gruppo puntuale corrente — una condizione necessaria, non una garanzia che l'effetto sia grande o anche solo presente in un cristallo reale (la convenzione del Nye, "Physical Properties of Crystals"):

| Proprietà | Condizione di simmetria | Gruppi puntuali |
|---|---|---|
| Piroelettrico / ferroelettrico | Polare (è permesso un vettore polare di rango 1 — la polarizzazione spontanea) | i 10 gruppi puntuali polari |
| Piezoelettrico | Non centrosimmetrico **e** gruppo puntuale $\ne 432$ | 20 dei 21 gruppi puntuali non centrosimmetrici |
| Generazione di seconda armonica ($\chi^{(2)}$ di dipolo elettrico di volume) | Stessa condizione della piezoelettricità (un tensore polare di rango 3) | gli stessi 20 gruppi puntuali |
| Attività ottica (girotropia naturale) | Gli 11 gruppi puntuali contenenti solo rotazioni proprie, più altri quattro che ammettono l'attività ottica pur contenendo riflessioni o rotoinversioni | $1,2,3,4,6,222,32,422,622,23,432$ e $m,mm2,\bar4,\bar42m$ — 15 gruppi puntuali in totale |

$432$ è l'unico gruppo puntuale non centrosimmetrico che vieta sia la piezoelettricità sia la generazione di seconda armonica (SHG) di dipolo elettrico nel volume del cristallo. La sua simmetria rotazionale impone che i corrispondenti tensori polari di rango tre, simmetrici negli ultimi due indici, siano nulli.

!!! note "Permesso dalla simmetria, non necessariamente osservato"
    Queste righe dicono che cosa il gruppo puntuale *permette*. Che un cristallo reale commuti davvero la propria polarizzazione (vera ferroelettricità), o mostri una risposta piezoelettrica o SHG di utilità pratica, dipende dalla chimica e dai dettagli strutturali, al di là della sola simmetria.

### Scheda Impostazioni

Elenca tutte le scelte tabulate di origine e di setting degli assi che condividono il numero IT del gruppo spaziale corrente (ad es. le due scelte di origine di $Fd\bar 3m$, o le diverse scelte di cella di un gruppo monoclino), ciascuna con il proprio simbolo HM e Hall; la riga del setting attualmente visualizzato è contrassegnata. Questa scheda serve solo a consultare le alternative — selezionare una riga non modifica il cristallo.

---

## Diagramma degli elementi di simmetria {#symmetry-element-diagram}

![Diagrammi degli elementi di simmetria e delle posizioni generali](../../../assets/cap-it-auto/FormSymmetryInformation.splitContainer1.tableLayoutPanel1.png)

Il diagramma di sinistra riproduce il diagramma schematico di simmetria in stile ITA Vol. A per il setting corrente, proiettato lungo l'asse scelto con il controllo **Direzione** (`a`/`b`/`c`).

**Gli assi perpendicolari alla pagina** sono disegnati come simboli puntuali pieni la cui forma codifica l'ordine di rotazione, con piccole code ("alette") aggiunte per gli assi elicoidali (il loro numero e la loro disposizione codificano sia la traslazione assiale ($p/n$ del periodo reticolare per $n_p$) sia la sua chiralità, cosicché ad es. $3_1$ e $3_2$ — viti dello stesso ordine ma di verso opposto — sono disegnate con motivi di code speculari, non semplicemente con un numero diverso di code):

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

Per i **piani perpendicolari alla pagina** si usano i tipi di linea della tabella seguente. I piani paralleli alla pagina sono indicati da simboli agli angoli. Per i piani di slittamento la lettera indica la direzione reticolare del vettore di slittamento o specifica uno slittamento diagonale o di un quarto di cella. Dall'asse di proiezione scelto dipende se la traslazione giace nel piano della pagina o ne esce.

| Stile di linea | Piano |
|---|---|
| Linea continua | Piano di riflessione $m$ |
| Tratteggio lungo | Slittamento assiale con traslazione nel piano della pagina ($a$ o $b$ per la proiezione lungo $c$) |
| Linea punteggiata | Slittamento assiale con traslazione lungo l'asse di proiezione ($c$ per la proiezione lungo $c$) |
| Linea tratto-punto | Slittamento diagonale $n$ |
| Linea tratto-punto con freccia | Slittamento a diamante $d$ (una traslazione di un quarto di cella; si presenta solo nelle celle centrate) |
| Linea a tratto e due punti | Doppio slittamento $e$ — due vettori di slittamento assiali perpendicolari fra loro giacciono nello stesso piano. Si ha solo nelle celle centrate, dove uno slittamento e quello che si ottiene componendolo con una traslazione di centratura hanno lo stesso piano |

Un'etichetta di altezza frazionaria (es. `1/4`) accanto a un simbolo ne dà la coordinata lungo l'asse di proiezione ogniqualvolta l'elemento non giace nel piano ad altezza 0.

!!! note "Gruppi cubici a reticolo F: viene disegnata solo una parte della cella"
    Per i gruppi spaziali cubici a centratura $F$, ReciPro disegna solo il quarto in alto a sinistra della cella proiettata (altrimenti il diagramma sarebbe troppo denso per essere leggibile); il resto della cella lo ripete tramite le traslazioni di centratura e tramite gli stessi elementi di simmetria disegnati. Gli stessi elementi di simmetria possono anche essere sovrapposti direttamente al modello 3D nel [Visualizzatore struttura](../../5-structure-viewer.md).

---

## Diagramma delle posizioni generali

Il diagramma di destra traccia le posizioni equivalenti generali — l'orbita di un punto generico $(x,y,z)$ sotto ogni operazione del gruppo spaziale — di nuovo in stile ITA:

- Ogni **cerchio** indica la posizione proiettata di uno o più punti equivalenti per simmetria.
- Una **virgola** dentro un cerchio contrassegna una copia generata da un'operazione *di seconda specie* (una riflessione, uno slittamento, un'inversione o una rotoinversione) — ha la chiralità opposta a quella di un oggetto di prova chirale collocato nel punto originale, esattamente come le coppie di mani semplici e speculari usate nelle ITA stesse.
- Un **cerchio diviso** (metà semplice, metà con virgola) contrassegna una posizione in cui una copia da operazione propria e una copia da operazione impropria si proiettano sullo stesso punto.
- L'etichetta di altezza accanto a un cerchio (`+`, `−`, `½+`, …) esprime la coordinata frazionaria lungo l'asse di proiezione in funzione delle coordinate del punto iniziale. Per esempio, in proiezione lungo $c$, `+` indica $z$, `−` indica $-z$ e `½+` indica $z+\tfrac12$.
- (Solo per i gruppi spaziali cubici) sottili linee ausiliarie collegano tre cerchi legati da un asse ternario lungo una diagonale di corpo $\langle111\rangle$.
- Quando più punti equivalenti della stessa chiralità coincidono in proiezione, un cerchio o la metà di un cerchio diviso può riportare più etichette di altezza. Per i reticoli cubici a facce centrate si mostra solo il quarto superiore sinistro della cella proiettata. Il conteggio dei cerchi da solo non dà la **molteplicità** della posizione generale. Verificarla nella scheda [Posizioni di Wyckoff](../../2-symmetry-information.md).

Le tre caselle etichettate **a** / **b** / **c** accanto al pulsante **Copia** delle posizioni generali (coordinate frazionarie $x$, $y$, $z$; intervallo da −1 a 1) permettono di spostare il punto di prova $(x,y,z)$ dalla posizione predefinita che il gruppo spaziale assegna per quel gruppo puntuale, il che è talvolta utile per sfoltire un diagramma in cui più cerchi coinciderebbero.

---

## Vedi anche

- [2. Informazioni di simmetria](../../2-symmetry-information.md) — la guida alla GUI che questa appendice spiega.
- [A4.2. Relazioni gruppo–sottogruppo](group-subgroup-relations.md) — riutilizza il vocabolario dei simboli di Seitz e dei tipi geometrici introdotto qui.
- [Appendice A4. Simmetria e gruppi spaziali](index.md)
