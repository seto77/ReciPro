# Calcolo dinamico (nucleo comune)

Questa pagina descrive il **nucleo di diffusione dinamica a onde di Bloch (Bethe)** condiviso dai simulatori di diffrazione e di imaging di ReciPro. I protocolli specifici di ciascun metodo sono descritti qui:

- [SAED a fascio parallelo](#parallel-beam-saed)
- [Formazione dell'immagine HRTEM](hrtem.md)
- [CBED](cbed.md)
- [STEM](stem.md)
- [EBSD](ebsd.md)

Per la teoria sottostante, vedere [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md).

---

## Costanti

$$\gamma = \frac{m}{m_0} = 1 + \frac{e_0 E}{m_0 c^2}, \qquad \beta = \frac{v}{c} = \sqrt{1 - \left(\frac{m_0}{m}\right)^2} = \sqrt{1 - \gamma^{-2}}$$

- $\gamma$ : fattore di correzione relativistico; $E$ : tensione di accelerazione; $m_0$, $m$ : massa dell'elettrone a riposo e relativistica.
- $\Omega$ : volume della cella elementare.
- $k_{vac}$ : numero d'onda dell'elettrone nel vuoto.

---

## Potenziale cristallino per la diffusione elastica

Si adotta la convenzione di fase dell'appendice A2. Per la riga $\mathbf g$ e la colonna $\mathbf h$ le espressioni seguenti usano $\mathbf g-\mathbf h$. Indicando con $o_k$ l'occupazione dell'atomo $k$ nella posizione $\mathbf r_k$, il coefficiente di Fourier del potenziale cristallino elastico è

$$U_{\mathbf g}^{C} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f_k(\mathbf g)\,\exp\!\left[-2\pi i\,\mathbf g\cdot\mathbf r_k\right]T_k(\mathbf g, M_k)$$

dove il modello predefinito per il **fattore di diffusione atomico** degli atomi neutri è quello di Kirkland. Con $q_K=|\mathbf g|=2s$ e i coefficienti $a_i,b_i,c_i,d_i$ caratteristici dell'elemento, si ha

$$f_k(\mathbf g)=\sum_{i=1}^{3}\left[\frac{a_i}{q_K^2+b_i}+c_i\exp(-d_i q_K^2)\right]$$

I coefficienti di Kirkland richiedono $q_K$ in Å⁻¹ e forniscono $f_k$ in Å. L'approssimazione di Peng a cinque gaussiane (la parte finita nel caso degli ioni) è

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
    I valori $U_{\mathbf g}$ e $V_{\mathbf g}$ mostrati nella tabella **Dettagli riflessi** del simulatore di diffrazione sono i valori grezzi *prima* dell'applicazione del fattore relativistico $\gamma$.

---

## Potenziale di assorbimento (diffusione termica diffusa)

Il potenziale immaginario (di assorbimento) che tiene conto della diffusione termica diffusa (TDS) è

$$U'_{g,h} = \gamma\,\frac{1}{\pi\Omega}\sum_k o_k f'_k(\mathbf g,\mathbf h)\,\exp\!\left[-2\pi i(\mathbf g-\mathbf h)\cdot\mathbf r_k\right]T_k(\mathbf g-\mathbf h, M_k)$$

con il **fattore di diffusione di assorbimento** — un integrale che convolve il fattore di diffusione elastico $f_e$ sulla sfera di Ewald:

$$f'_k(\mathbf g,\mathbf h) = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}(s_-)\,f_{e,k}(s_+)\left[1-\exp\!\left\{M_k\left(\frac{|\mathbf g-\mathbf h|^2}{4}-s_-^2-s_+^2\right)\right\}\right]\mathrm d\Omega,
\qquad s_\mp=\frac{1}{2}\left|\mathbf q\mp\frac{\mathbf g-\mathbf h}{2}\right|,\qquad \mathbf q=\mathbf K-\mathbf k_{vac}-\frac{\mathbf g+\mathbf h}{2}$$

Qui $\mathbf K$ è il vettore d'onda *diffuso*, che percorre la sfera $|\mathbf K| = k_{vac}$ con elemento di angolo solido $\mathrm d\Omega$. In termini del vettore di diffusione $\mathbf K-\mathbf k_{vac}$, i due argomenti sono $s_- = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf g\rvert/2$ e $s_+ = \lvert(\mathbf K-\mathbf k_{vac})-\mathbf h\rvert/2$. ReciPro valuta l'integrale numericamente con la quadratura di Gauss–Legendre. Per la TDS raccolta da un rivelatore anulare STEM, o la TDS retrodiffusa in EBSD, **lo stesso integrando** viene integrato sull'intervallo angolare del rivelatore (un anello o l'emisfero posteriore).

!!! note "Atomi con parametri di spostamento anisotropi"
    L'assorbimento nel problema agli autovalori usa la forma locale dell'integrale precedente, in cui $\mathbf g$ e $\mathbf h$ sono sostituiti da $\pm\mathbf G/2$ con $\mathbf G=\mathbf g-\mathbf h$, così che dipende solo da $\mathbf G$. Per gli atomi con un tensore di spostamento anisotropo $\mathbf U_k$, i calcoli a fascio parallelo (SAED), HRTEM, a precessione (PED), CBED e STEM usano il tensore per ogni vettore di diffusione, invece dello scalare $M_k$. Il contributo dell'atomo $k$, incluso il suo fattore di Debye–Waller, è

    $$f'_k\,T_k = \frac{\gamma\,k_{vac}}{2}\oint_{|\mathbf K|=k_{vac}} f_{e,k}\!\left(\tfrac{|\mathbf q_-|}{2}\right) f_{e,k}\!\left(\tfrac{|\mathbf q_+|}{2}\right)\left[e^{-W_k(\mathbf G)}-e^{-W_k(\mathbf q_-)-W_k(\mathbf q_+)}\right]\mathrm d\Omega,\qquad \mathbf q_\mp=\mathbf K-\mathbf k_{vac}\mp\frac{\mathbf G}{2},\qquad W_k(\mathbf q)=2\pi^2\,\mathbf q^{t}\mathbf U_k\,\mathbf q$$

    Il valore dipende dalla direzione del fascio oltre che da $\mathbf G$.

    - **PED** : calcolato per ogni direzione del fascio. Lo $U'_g$ mostrato per le riflessioni mediate è il valore sull'asse di precessione.
    - **CBED** e il metodo STEM **Per direzione** : calcolato per direzioni del fascio distanti 8 mrad e interpolato fra di esse. Nelle prove, la differenza da un calcolo direzione per direzione era inferiore allo 0,001 % per le intensità delle riflessioni CBED (RMS relativo) e allo 0,0001 % per le immagini STEM. Lo $U'_g$ dei **Dettagli riflessi** in CBED è il valore al centro del disco.
    - Nuclei del rivelatore del metodo STEM **Per direzione** : anche il nucleo del segnale TDS anulare usa il tensore. Nel nucleo di ionizzazione EDX gli spostamenti entrano solo attraverso il fattore di Debye–Waller di $\mathbf G$, quindi lo scalare lungo $\mathbf G$ è esatto.
    - Il metodo STEM **Matrice comune** : non usa questo potenziale di assorbimento e usa sempre i tensori di spostamento (vedere [Calcolo STEM](stem.md#shared-matrix)).

    Quando **Opzioni ▸ Usa il tensore di spostamento completo per l'assorbimento** è disattivato, nell'intero integrale (e nel nucleo del rivelatore del metodo STEM **Per direzione**) si usa lo scalare $M_k$ lungo $\mathbf G$. Quella forma non è la varianza di un potenziale spostato termicamente, quindi la matrice di assorbimento può avere autovalori negativi non fisici per atomi fortemente anisotropi. L'opzione non cambia EBSD, ALCHEMI e linee di Kikuchi, il metodo STEM **Matrice comune**, il nucleo di ionizzazione EDX, né lo $U'_g$ dei **Dettagli riflessi** cinematici. Le mappe EDX di **Per direzione** invece cambiano, attraverso la propagazione della sonda.

Il fattore elastico $f_{e,k}$ nell'integrando è:

- **Atomi neutri con $Z = 1\text{–}86$** : per $0 \le s \le 6$ Å⁻¹, l'$f_e$ da primi principi di **Temari** dataset-factors v2.0.0 ([DOI 10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415); vedi la [pagina dei fattori di diffusione](../a2-beam-interaction/scattering-factor.md)); oltre $s = 6$ Å⁻¹, la **relazione di Mott–Bethe** valutata direttamente con il fattore a raggi X di Waasmaier–Kirfel $f_0(s)$. Il salto al confine è dello 0,005–0,041 % per Si, Fe e Au.
- **$Z = 87\text{–}98$** : a basso $s$, l'**adattamento a 5 gaussiane di Peng**, raccordato in modo liscio alla relazione di Mott–Bethe tra $1{,}5$ e $2{,}5$ Å⁻¹.
- **Atomi a cui è assegnato uno ione** : il fattore dell'atomo neutro, anche quando **Opzioni ▸ Usa fattori di diffusione ionici** è attivo nella finestra principale. Quell'opzione cambia solo i coefficienti elastici $U_g$. I grandi angoli che dominano l'integrale risentono della carica nucleare, non della carica ionica.

Ad alto $s$ si usa la relazione di Mott–Bethe perché oltre $s \gtrsim 2$ Å⁻¹ una somma gaussiana decade molto più rapidamente del vero $f_e$ (che cala come $1/s^2$). Nella retrodiffusione $s$ è dell'ordine di $k_{vac}$ (circa 40 Å⁻¹ a 200 kV), e una sola somma gaussiana sottostimerebbe il fattore di diffusione di molti ordini di grandezza.

!!! note "Quanto pesa la coda di Mott–Bethe"
    La parte oltre $s = 6$ Å⁻¹ contribuisce per l'1,3–4,7 % a $f'(0)$ (Si, Fe e Au; 20 kV e 80–300 kV). Cambiare il modello del fattore di diffusione in quella parte modifica $f'$ solo dello 0,04–0,43 % di $f'(0)$. Le tabelle di Temari sono valori calcolati pubblicati senza un limite d'errore certificato.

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

La SAED ordinaria (diffrazione elettronica ad area selezionata) è trattata come **diffrazione a fascio parallelo** con una singola direzione di incidenza e si calcola come segue.

1. Usare l'orientazione del cristallo, la tensione di accelerazione, la lunghezza d'onda, la lunghezza della camera e la geometria del rivelatore per definire il vettore d'onda incidente nel vuoto $\mathbf k_{vac}$ e il piano del rivelatore.
2. Applicare la correzione di rifrazione dovuta al potenziale interno medio $U_0$ e ottenere il vettore d'onda di riferimento nel cristallo $\mathbf k_0$.
3. Enumerare i vettori del reticolo reciproco candidati $\mathbf g$ e valutarne la distanza dalla sfera di Ewald tramite quantità come $Q_g=|\mathbf k_0|^2-|\mathbf k_0+\mathbf g|^2$ e l'errore di eccitazione $S_g$.
4. Calcolare l'intensità di ciascuna riflessione utilizzando la modalità di intensità selezionata (vedere [7.1. Simulazione SAED](../../7-diffraction-simulator/1-saed-simulation.md#intensity-calculation)). **Teoria dinamica** usa $I_{\mathbf g}=\lvert T_{\mathbf g}\rvert^2$ dal nucleo a onde di Bloch di questa pagina.
5. Proiettare la direzione di $\mathbf k_0+\mathbf g$ sul piano del rivelatore e disegnarla come spot di diffrazione.

Per il PED, questo calcolo viene ripetuto per ogni direzione del fascio in precessione e le intensità vengono integrate.

---

## Potenziale interno medio e rifrazione

Quando l'elettrone entra nel cristallo dal vuoto, il potenziale interno medio $U_0$ ne modifica leggermente il numero d'onda. La componente parallela alla superficie è fissata dalla condizione al contorno, per cui il vettore d'onda nel vuoto $\mathbf k_{vac}$ e il vettore d'onda di riferimento nel cristallo $\mathbf k_0$ possono essere scritti come

$$|\mathbf k_0|^2 = k_{vac}^2 + U_0, \qquad \mathbf k_0 = \mathbf k_{vac} + x\,\hat{\mathbf n}$$

dove $x$ è la correzione lungo la normale alla superficie. Essa si ottiene da

$$x^2 + 2(\hat{\mathbf n}\cdot\mathbf k_{vac})x - U_0 = 0$$

Questo $\mathbf k_0$ viene utilizzato per $P_g$, $Q_g$, gli errori di eccitazione e la matrice di struttura $\mathbf A$ nella [pagina panoramica](index.md). Il potenziale di assorbimento possiede inoltre una componente $\mathbf g=\mathbf 0$, $U'_0$, che agisce come un'attenuazione media comune per le onde che si propagano attraverso il cristallo.

---

## Selezione dei fasci

L'insieme finito di fasci $\{\mathbf g\}$ del calcolo a onde di Bloch è scelto in ordine crescente di

$$R_{\mathbf g}=|\mathbf g|\,Q_{\mathbf g}^{\,2}$$

che favorisce i vettori del reticolo reciproco corti che siano anche vicini alla sfera di Ewald. Le simulazioni STEM selezionano i fasci in modo diverso ([9.2. Simulazione STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)).

I candidati sono al massimo circa $8N$ riflessioni che soddisfano un criterio di vicinanza alla sfera di Ewald, raccolte a partire dall'origine verso l'esterno. $N$ è il numero di fasci richiesto, compreso il fascio incidente. Per impostazione predefinita i fasci con punteggi uguali entro una certa tolleranza alla soglia di selezione vengono inclusi insieme, quindi il numero effettivo può superare $N$. Aumentare $N$ non allenta il criterio di vicinanza, per cui il confronto tra diversi $N$ non mostra l'effetto di tale criterio. Descrivere lo stesso cristallo con un'altra cella (ad esempio una cella F come P1) può cambiare l'insieme di fasci. STEM usa una regola diversa; vedere [9.2. Simulazione STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md).

Condizioni di asse di zona intense e pattern CBED con dettaglio delle linee HOLZ possono richiedere diverse centinaia di fasci, mentre le condizioni fuori asse di zona possono convergere con un numero inferiore di fasci.

---

## Scelta del solutore

I coefficienti di trasmissione si ottengono con uno di due metodi, che risolvono la stessa equazione di Bethe.

| Metodo | Caratteristica | Usato per |
|--------|---------|-------------|
| Metodo agli autovalori | Diagonalizza la matrice di struttura $\mathbf A$ e ottiene gli autovalori $\lambda^{(j)}$ e gli autovettori $C_{\mathbf g}^{(j)}$. La dipendenza dallo spessore viene poi valutata tramite $e^{2\pi i\lambda^{(j)}t}$. | SAED, PED, HRTEM, ALCHEMI ed EBSD; STEM con **Per direzione**; CBED con **Risolutore** impostato su **Eigenproblem** |
| Metodo dell'esponenziale di matrice | Valuta direttamente la matrice di diffusione $\exp(2\pi i\mathbf A t)$. | CBED con **Risolutore** impostato su **Auto** (predefinito) o **Matrix exponential** |

Nella CBED, **Auto** passa al metodo agli autovalori in alcune condizioni (vedere [7.3. Simulazione CBED](../../7-diffraction-simulator/3-cbed-simulation.md)). STEM con **Matrice comune** (predefinito) non usa nessuno dei due metodi: le onde attraversano gli strati di atomi uno dopo l'altro (vedere [Metodi di calcolo](../../9-hrtem-stem-simulator/2-stem-simulation.md#calculation-methods)).

---

## Verifiche di convergenza

Per verificare che l'insieme di fasci sia sufficientemente grande, osservare la variazione relativa quando il numero di fasci viene aumentato da $N-\Delta N$ a $N$:

$$\Delta I_N=\frac{|I_N-I_{N-\Delta N}|}{I_N}$$

Per lo STEM, confrontare l'intensità dell'immagine per ciascun intervallo angolare del rivelatore; per il CBED, l'interno dei dischi e le linee HOLZ; per l'EBSD, le larghezze delle bande di Kikuchi e il fondo nel master pattern.

---

## Vedere anche

- [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md)
- [7.1. Simulazione SAED](../../7-diffraction-simulator/1-saed-simulation.md)
- [7.3. Simulazione CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
- [7. Simulatore di diffrazione](../../7-diffraction-simulator/index.md)
