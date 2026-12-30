# Calcolo dinamico (nucleo comune)

I simulatori di diffrazione e di imaging di ReciPro condividono un comune **nucleo di diffusione dinamica a onde di Bloch (Bethe)**, descritto in questa pagina (potenziale cristallino, termini di Debye–Waller e di assorbimento, il problema agli autovalori, i coefficienti di trasmissione e le intensità). I protocolli specifici di ciascun metodo si basano su questo nucleo:

- [SAED a fascio parallelo](#parallel-beam-saed)
- [Formazione dell'immagine HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Per la teoria sottostante (equazione di Schrödinger, teorema di Bloch, equazione dinamica di Bethe, il problema agli autovalori e le definizioni della sfera di Ewald), vedere [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md).

---

## Costanti

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : fattore di correzione relativistico; $E$ : tensione di accelerazione; $m_0$, $m$ : massa dell'elettrone a riposo e relativistica.
- $\Omega$ : volume della cella elementare.
- $k_{vac}$ : numero d'onda dell'elettrone nel vuoto.

---

## Potenziale cristallino per la diffusione elastica

Si adotta la convenzione di fase dell'appendice A2. Per la riga $\mathbf g$ e la colonna $\mathbf h$ le espressioni seguenti usano $\mathbf g-\mathbf h$. Il codice passa la differenza opposta $\mathbf h-\mathbf g$ e usa il segno positivo nell'esponente. Indicando con $o_k$ l'occupazione dell'atomo $k$ nella posizione $\mathbf r_k$, il coefficiente di Fourier del potenziale cristallino elastico è

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

dove il modello predefinito per il **fattore di diffusione atomico** degli atomi neutri è quello di Kirkland. Con $q_K=|\mathbf g|=2s$ e i coefficienti $a_i,b_i,c_i,d_i$ caratteristici dell'elemento, si ha

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

I coefficienti di Kirkland richiedono $q_K$ in Å⁻¹ e forniscono $f_k$ in Å. Per il calcolo ReciPro converte le lunghezze in nm. L'approssimazione di Peng a cinque gaussiane (la parte finita nel caso degli ioni) è

$$f_k(\mathbf g) = \sum_i a_i\exp\!\left[-b_i\,\frac{|\mathbf g|^2}{4}\right]$$

e $T_k$ è il **fattore di Debye–Waller (temperatura)**. Per un fattore di temperatura isotropo $M_k$,

$$T_k(\mathbf g, M_k) = \exp\!\left[-M_k\,\frac{|\mathbf g|^2}{4}\right]$$

e per un tensore di spostamento atomico anisotropo $\mathbf U$,

$$T_k(\mathbf g) = \exp\!\left[-2\pi^2\,\mathbf g^{t}\mathbf U\,\mathbf g\right]$$

con la forma quadratica

$$\mathbf g^{t}\mathbf U\,\mathbf g = \begin{pmatrix} g_x & g_y & g_z\end{pmatrix}\begin{pmatrix} U_{11} & U_{12} & U_{13}\\ U_{12} & U_{22} & U_{23}\\ U_{13} & U_{23} & U_{33}\end{pmatrix}\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = g_x^2 U_{11} + g_y^2 U_{22} + g_z^2 U_{33} + 2\!\left(g_x g_y U_{12} + g_y g_z U_{23} + g_x g_z U_{13}\right)$$

Le componenti cartesiane di $\mathbf g$ si ottengono dai vettori di base reciproci e dagli indici di Miller:

$$\begin{pmatrix} g_x\\ g_y\\ g_z\end{pmatrix} = \begin{pmatrix} a_x^{*} & b_x^{*} & c_x^{*}\\ a_y^{*} & b_y^{*} & c_y^{*}\\ a_z^{*} & b_z^{*} & c_z^{*}\end{pmatrix}\begin{pmatrix} h\\ k\\ l\end{pmatrix} = \begin{pmatrix} h\,a_x^{*} + k\,b_x^{*} + l\,c_x^{*}\\ h\,a_y^{*} + k\,b_y^{*} + l\,c_y^{*}\\ h\,a_z^{*} + k\,b_z^{*} + l\,c_z^{*}\end{pmatrix}$$

!!! note
    I valori $U_{\mathbf g}$ mostrati nella tabella **Dettagli riflessi** del simulatore di diffrazione sono i valori grezzi *prima* dell'applicazione del fattore relativistico $\gamma$.

---

## Potenziale di assorbimento (diffusione termica diffusa)

Il potenziale immaginario (di assorbimento) che tiene conto della diffusione termica diffusa (TDS) è

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

con il **fattore di diffusione di assorbimento** — un integrale che convolve il fattore di diffusione elastico $f_e$ sulla sfera di Ewald:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Qui $\mathbf K$ è il vettore d'onda *diffuso*, che percorre la sfera $|\mathbf K| = k_{vac}$ con elemento di angolo solido $\mathrm d\Omega$, e $\mathbf K-\mathbf k_{vac}$ è quindi il vettore di diffusione di quella direzione. In modo equivalente, i due argomenti sono $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ e $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$, che è la forma valutata da ReciPro. ReciPro valuta questo integrale numericamente con la quadratura di Gauss–Legendre (l'integrando ha un picco acuto in avanti, quindi l'angolo polare viene suddiviso in intervalli geometrici del modulo del vettore di diffusione per risolverlo). Per la TDS raccolta da un rivelatore anulare STEM, o la TDS retrodiffusa in EBSD, **lo stesso integrando** viene integrato sull'intervallo angolare del rivelatore (un anello o l'emisfero posteriore).

!!! note "Atomi con parametri di spostamento anisotropi"
    L'assorbimento nel problema agli autovalori usa la forma locale dell'integrale precedente, in cui $\mathbf g$ e $\mathbf h$ sono sostituiti da $\pm\mathbf G/2$ con $\mathbf G=\mathbf g-\mathbf h$, così che dipende solo da $\mathbf G$; in essa $M_k$ è uno scalare. Per gli atomi con un tensore di spostamento anisotropo $\mathbf U_k$, i calcoli a fascio parallelo (SAED), HRTEM, a precessione (PED), CBED e STEM usano invece il tensore per ogni vettore di diffusione. Il contributo dell'atomo $k$, incluso il suo fattore di Debye–Waller, è

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    Il valore dipende dalla direzione del fascio oltre che da $\mathbf G$. In PED è calcolato per ogni direzione del fascio; lo $U'_g$ mostrato per le riflessioni mediate è il valore sull'asse di precessione. In CBED la direzione del fascio cambia all'interno del disco: il valore è calcolato in nodi distanti 8 mrad attorno alla direzione interna del fascio al centro del disco e interpolato bilinearmente per ogni direzione (in prove a 20 e 200 keV con semiangoli fino a 30 mrad, la differenza RMS relativa delle intensità delle riflessioni rispetto a un calcolo direzione per direzione era inferiore allo 0,001 %). Le direzioni a più di 60° dal centro del disco, e tutte le direzioni quando la tabella dei nodi supererebbe 1 GiB, sono calcolate direttamente. Lo $U'_g$ dei **Dettagli riflessi** in CBED è il valore al centro del disco. La selezione dei fasci con dressed tail in CBED mantiene l'assorbimento precedente. Con il metodo STEM **Per direzione** gli stessi nodi attorno alla direzione interna del fascio al centro della sonda danno l'assorbimento per la propagazione di ogni direzione del fascio convergente (in una prova con quarzo [123] a 20 keV e semiangolo di 15 mrad, le immagini differivano meno dello 0,0001 % da un calcolo direzione per direzione). Il metodo STEM **Matrice comune** non usa questo potenziale di assorbimento (vedere [Calcolo STEM](stem.md#shared-matrix)). Anche il nucleo del rivelatore del segnale TDS anulare usa il tensore per ogni vettore di diffusione (fino alla v.4.957 usava lo scalare $M_k$ lungo $\mathbf G$). Nel nucleo di ionizzazione EDX gli spostamenti entrano solo attraverso il fattore di Debye–Waller di $\mathbf G$, quindi lo scalare lungo $\mathbf G$ è esatto. Quando **Opzioni ▸ Usa il tensore di spostamento completo per l'assorbimento** è disattivato, nell'intero integrale si usa lo scalare $M_k$ lungo $\mathbf G$, come nell'assorbimento della v.4.954 e precedenti (CBED e STEM: v.4.955 e precedenti); con il metodo STEM **Per direzione** anche il nucleo del rivelatore ha allora la forma della v.4.957 e precedenti. Quella forma non è la varianza di un potenziale spostato termicamente, quindi la matrice di assorbimento può avere autovalori negativi non fisici per atomi fortemente anisotropi. L'opzione non agisce sugli altri calcoli (EBSD, ALCHEMI, linee di Kikuchi, il nucleo di ionizzazione EDX in STEM e il metodo STEM **Matrice comune**, che usa sempre i tensori di spostamento) né sullo $U'_g$ dei **Dettagli riflessi** cinematici; il raffinamento dinamico di Spot ID usa il calcolo CBED e segue l'opzione. I cristalli in cui i parametri di spostamento di tutti i siti sono isotropi danno gli stessi valori in entrambi i casi.

Il fattore elastico $f_{e,k}$ nell'integrando proviene da due fonti. Per gli **atomi neutri con $Z = 1\text{–}86$** è, per $0 \le s \le 6$ Å⁻¹, l'$f_e$ da primi principi di **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); vedi la [pagina dei fattori di diffusione](../a2-beam-interaction/scattering-factor.md)), e oltre $s = 6$ Å⁻¹ la **relazione di Mott–Bethe** valutata direttamente con il fattore a raggi X di Waasmaier–Kirfel $f_0(s)$; **la parte oltre 6 Å⁻¹ non è un valore di Temari**. Le due parti sono unite in $s = 6$ Å⁻¹ senza raccordarne i valori (il salto è dello 0,005–0,041 % per Si, Fe e Au). Per $Z = 87\text{–}98$, che dataset-factors v2.0.0 non copre, la parte a basso $s$ è l'**adattamento a 5 gaussiane di Peng**, raccordato in modo liscio alla stessa coda di Mott–Bethe tra $1{,}5$ e $2{,}5$ Å⁻¹. Anche gli atomi a cui è assegnato uno ione usano qui il fattore dell'atomo neutro, perfino quando **Opzioni ▸ Usa fattori di diffusione ionici** è attivo nella finestra principale: quell'opzione cambia solo i coefficienti elastici $U_g$. Una coda serve perché una somma gaussiana decade troppo rapidamente oltre $s \gtrsim 2$ Å⁻¹ (le code gaussiane svaniscono esponenzialmente, mentre il vero $f_e$ ha una coda $1/s^2$), il che sottostimerebbe la retrodiffusione di molti ordini di grandezza a $s$ dell'ordine di $k_{vac}$ (circa 40 Å⁻¹ a 200 kV). $f_0(s)$ è limitato a $[0, Z]$, perché alcune forme adattate divergono fuori dal loro intervallo di adattamento.

!!! note "Quanto pesa la coda di Mott–Bethe"
    La parte oltre $s = 6$ Å⁻¹ contribuisce per l'1,5–4,7 % a $f'(0)$ (80–300 kV, $B = 0{,}3\text{–}1{,}0$ Å², Si/Fe/Au, $|\mathbf g|/2 \le 25$ nm⁻¹; 1,3–3,7 % a 20 kV). Cambiare il modello della coda modifica $f'$ solo dello 0,04–0,43 % di $f'(0)$. Usare Temari sotto 6 Å⁻¹ al posto dell'adattamento di Peng raccordato in modo liscio alla coda di Mott–Bethe tra 1,5 e 2,5 Å⁻¹ modifica $f'$ dello 0,06–0,27 % di $f'(0)$, e le osservabili simulate (CBED, STEM, HRTEM) al massimo dello 0,45 % (norma L2 relativa; Si, Au, quarzo, grafite e Fe₃O₄; 80–300 kV; $B = 0{,}3\text{–}1{,}0$ Å²; STEM e HRTEM a 10 e 20 nm, CBED a 20–100 nm). Le tabelle di Temari sono valori calcolati pubblicati senza un limite d'errore certificato (`certification_status = not_certified`).

!!! note
    Quando $f_e$ è una somma gaussiana pura, questo integrale ammette una soluzione in forma chiusa come doppia somma gaussiana, che le versioni precedenti di ReciPro usavano come fattore di diffusione di assorbimento. La precedente formula gaussiana non si applica alla funzione $f_e$ attuale con la sua coda ad alto $s$. ReciPro usa quindi una quadratura numerica, verificata per confronto con il risultato analitico per una somma di sole gaussiane.

I coefficienti $U^{C}$ e $U'$ sono gli elementi della matrice di struttura $\mathbf A$ nell'[Appendice A3](index.md).

---

## Dalla soluzione agli autovalori all'intensità diffratta

La diagonalizzazione della matrice di struttura (vedere [Appendice A3](index.md)) fornisce gli autovalori $\lambda^{(j)}$ e le ampiezze delle onde di Bloch $C_{\mathbf g}^{(j)}$. Le ampiezze d'onda sulla superficie di uscita — i **coefficienti di trasmissione** $T_{\mathbf g}$ — allo spessore del campione $t$ sono

$$\begin{pmatrix} T_0\\ T_g\\ T_h\\ \vdots\end{pmatrix}
= e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}
\begin{pmatrix} e^{\pi i P_0 t} & 0 & 0 & \cdots\\ 0 & e^{\pi i P_g t} & 0 & \cdots\\ 0 & 0 & e^{\pi i P_h t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} C_0^{(1)} & C_0^{(2)} & C_0^{(3)} & \cdots\\ C_g^{(1)} & C_g^{(2)} & C_g^{(3)} & \cdots\\ C_h^{(1)} & C_h^{(2)} & C_h^{(3)} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} e^{2\pi i\lambda^{(1)} t} & 0 & 0 & \cdots\\ 0 & e^{2\pi i\lambda^{(2)} t} & 0 & \cdots\\ 0 & 0 & e^{2\pi i\lambda^{(3)} t} & \cdots\\ \vdots & \vdots & \vdots & \ddots\end{pmatrix}
\begin{pmatrix} \alpha^{(1)}\\ \alpha^{(2)}\\ \alpha^{(3)}\\ \vdots\end{pmatrix}$$

oppure, componente per componente,

$$T_{\mathbf g} = e^{-2\pi i(\mathbf k_{vac}\cdot\mathbf n)\,t}\; e^{\pi i P_g t}\sum_j C_{\mathbf g}^{(j)}\,e^{2\pi i\lambda^{(j)} t}\,\alpha^{(j)}$$

- $\alpha^{(j)}$ : i coefficienti di ponderazione (eccitazione) di ciascuna onda di Bloch, fissati dalla condizione al contorno sulla superficie di ingresso.
- $t$ : spessore del campione.

L'intensità diffratta del fascio $\mathbf g$ è quindi

$$I_{\mathbf g} = \left|T_{\mathbf g}\right|^2$$

---

## Calcolo SAED a fascio parallelo { #parallel-beam-saed }

La SAED ordinaria (diffrazione elettronica ad area selezionata) è trattata come **diffrazione a fascio parallelo** con una singola direzione di incidenza. A differenza del CBED, non esegue la scansione di molti punti $\mathbf K$ all'interno di un'apertura convergente. L'orientazione del cristallo attuale e la tensione di accelerazione definiscono un singolo vettore d'onda incidente $\mathbf k_0$, e ReciPro valuta la posizione e l'intensità di ciascuna riflessione $\mathbf g$ per tale condizione.

Il calcolo può essere organizzato come segue.

1. Usare l'orientazione del cristallo, la tensione di accelerazione, la lunghezza d'onda, la lunghezza della camera e la geometria del rivelatore per definire il vettore d'onda incidente nel vuoto $\mathbf k_{vac}$ e il piano del rivelatore.
2. Applicare la correzione di rifrazione dovuta al potenziale interno medio $U_0$ e ottenere il vettore d'onda di riferimento nel cristallo $\mathbf k_0$.
3. Enumerare i vettori del reticolo reciproco candidati $\mathbf g$ e valutarne la distanza dalla sfera di Ewald tramite quantità come $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ e l'errore di eccitazione $S_g$.
4. Calcolare l'intensità di ciascuna riflessione utilizzando la modalità di intensità selezionata.
5. Proiettare la direzione di $\mathbf k_0+\mathbf g$ sul piano del rivelatore e disegnarla come spot di diffrazione.

La modalità SAED di ReciPro offre principalmente i seguenti modelli di intensità.

| Modalità | Calcolo | Uso tipico |
|------|-------------|-------------|
| Solo errore di eccitazione | Stima l'intensità unicamente in base a quanto la riflessione è vicina alla sfera di Ewald. I fattori di struttura non vengono utilizzati. | Verifiche rapide delle posizioni degli spot e della geometria dell'asse di zona. |
| Cinematica + errore di eccitazione | Usa $\lvert F_{\mathbf g}\rvert^2$ insieme allo smorzamento dovuto all'errore di eccitazione. La diffusione multipla non è inclusa. | Campioni sottili, diffrazione debole e verifiche delle regole di estinzione. |
| Teoria dinamica | Usa il nucleo a onde di Bloch di questa pagina per ottenere $T_{\mathbf g}(t)$ e pone $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$. | Dipendenza dallo spessore, diffusione multipla e riflessioni intense della diffrazione elettronica. |

Le modalità di visualizzazione dei punti del reticolo reciproco, come le sezioni a sfera piena e gli spot gaussiani, controllano principalmente il profilo di disegno. Nella modalità a teoria dinamica, l'intensità fisica della riflessione è determinata dal valore a onde di Bloch $|T_{\mathbf g}|^2$, e tale intensità viene poi assegnata al profilo di visualizzazione scelto.

Il PED può essere visto come l'integrazione di questo calcolo SAED a fascio parallelo sulle direzioni di precessione, mentre il CBED può essere visto come la disposizione di molte direzioni di incidenza all'interno dei dischi di diffrazione.

---

## Potenziale interno medio e rifrazione

Quando l'elettrone entra nel cristallo dal vuoto, il potenziale interno medio $U_0$ modifica leggermente il vettore d'onda di riferimento all'interno del cristallo. La componente parallela alla superficie è fissata dalla condizione al contorno, per cui il vettore d'onda nel vuoto $\mathbf k_{vac}$ e il vettore d'onda di riferimento nel cristallo $\mathbf k_0$ possono essere scritti come

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

dove $x$ è la correzione lungo la normale alla superficie. Essa si ottiene da

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Questo $\mathbf k_0$ rifratto viene utilizzato nella valutazione di $P_g$, $Q_g$, degli errori di eccitazione e della matrice di struttura $\mathbf A$ nella [pagina panoramica](index.md). Il potenziale di assorbimento possiede inoltre una componente $\mathbf g=\mathbf 0$, $U'_0$, che agisce come un'attenuazione media comune per le onde che si propagano attraverso il cristallo.

---

## Selezione dei fasci

Il calcolo a onde di Bloch non può includere infiniti vettori del reticolo reciproco, perciò ReciPro seleziona un insieme finito di fasci $\{\mathbf g\}$. La grandezza di ordinamento è

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

e i fasci con $R_{\mathbf g}$ minore vengono inclusi per primi. Ciò favorisce i fasci con vettori del reticolo reciproco corti che siano anche vicini alla sfera di Ewald.

L'ordinamento si applica a un insieme limitato di candidati: al massimo circa $8N$ riflessioni che soddisfano un criterio di vicinanza alla sfera di Ewald, raccolte a partire dall'origine verso l'esterno. Gli $N$ fasci comprendono il fascio incidente, e per impostazione predefinita i fasci con punteggi uguali entro una certa tolleranza alla soglia di selezione vengono inclusi insieme. Il numero effettivo può quindi superare $N$. Aumentare $N$ alza il limite del numero di candidati ma non allenta il criterio di vicinanza, per cui il confronto tra diversi $N$ non mostra l'effetto di tale criterio. Descrivere lo stesso cristallo con un'altra cella (ad esempio una cella F come P1) cambia sia il criterio sia la ricerca, e può cambiare la base. STEM usa una regola diversa; vedere [9.2. Simulazione STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Nei calcoli pratici, è importante verificare quanto cambia l'intensità o l'immagine al crescere del numero richiesto di onde di Bloch. Condizioni di asse di zona intense e pattern CBED con dettaglio delle linee HOLZ possono richiedere diverse centinaia di fasci, mentre le condizioni fuori asse di zona possono convergere con un numero inferiore di fasci.

---

## Scelta del solutore

Dopo aver scelto l'insieme finito di fasci, ReciPro utilizza principalmente due modi equivalenti per ottenere i coefficienti di trasmissione.

| Metodo | Caratteristica | Usato per |
|--------|---------|-------------|
| Metodo agli autovalori | Diagonalizza la matrice di struttura $\mathbf A$ e ottiene gli autovalori $\lambda^{(j)}$ e gli autovettori $C_{\mathbf g}^{(j)}$. La dipendenza dallo spessore viene poi valutata tramite $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI ed EBSD; STEM con **Per direzione**; CBED con **Risolutore** impostato su **Eigenproblem** |
| Metodo dell'esponenziale di matrice | Valuta direttamente la matrice di diffusione $\exp(2\pi i\mathbf A t)$ senza usare esplicitamente una decomposizione agli autovalori. | CBED con **Risolutore** impostato su **Auto** (predefinito) o **Matrix exponential** |

Entrambi i metodi risolvono la stessa equazione di Bethe. Il metodo usato dipende dal tipo di calcolo; solo per la CBED lo si può scegliere con **Risolutore**. Si usa la libreria nativa quando è disponibile, altrimenti le routine gestite .NET; in quest'ultimo caso **Auto** usa per la CBED il metodo agli autovalori. STEM con **Matrice comune** (predefinito) non usa nessuno dei due metodi: le onde attraversano gli strati di atomi uno dopo l'altro (vedere [Metodi di calcolo](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Verifiche di convergenza

Per i calcoli dinamici, verificare che la base sia sufficientemente grande è importante quanto la formula stessa. Una diagnostica utile è la variazione relativa quando il numero di fasci viene aumentato da $N-\Delta N$ a $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Per lo STEM, controllare questo insieme all'impostazione dell'angolo del rivelatore. Per il CBED, ispezionare l'interno dei dischi e le linee HOLZ. Per l'EBSD, confrontare inoltre le larghezze delle bande di Kikuchi e il fondo nel master pattern. Questo collega la convergenza numerica con le caratteristiche fisiche visibili nel risultato simulato.

---

## Vedere anche

- [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md)
- [7.1. Simulazione SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulazione CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulatore di diffrazione](../../7-diffraction-simulator/index.md)
