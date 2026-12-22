# Calcolo STEM

Il calcolo dell'immagine STEM parte dalla stessa rappresentazione della sonda convergente di [CBED](cbed.md). La differenza sta nell'osservabile: CBED mostra l'intensità del disco nel piano di diffrazione, mentre STEM scandisce la posizione della sonda e a ogni posizione integra l'intensità che entra nel rivelatore selezionato.

---

## Osservabile

Sia $\mathbf R_0$ la posizione della sonda, $\mathbf Q$ la coordinata del piano di diffrazione e $t$ lo spessore del campione. Se la funzione del rivelatore $D(\mathbf Q)$ vale 1 all'interno dell'intervallo angolare del rivelatore e 0 al di fuori di esso, l'intensità STEM elastica è

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF, ABF, LAADF e HAADF corrispondono a scelte diverse degli angoli interno ed esterno in $D(\mathbf Q)$. Cambiare l'angolo del rivelatore STEM modifica quindi la grandezza fisica integrata; non si tratta soltanto di un'impostazione di visualizzazione.

---

## Accelerazione tramite coefficienti di Fourier

Un'implementazione diretta risolverebbe nuovamente il problema dinamico per ogni posizione di sonda scandita $\mathbf R_0$. L'espressione della sonda convergente ha una struttura utile: la dipendenza da $\mathbf R_0$ compare come fattore di fase

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

Ciò consente a ReciPro di calcolare prima i coefficienti di Fourier bidimensionali dell'immagine, anziché calcolare $I_{\mathrm{STEM}}(\mathbf R_0)$ punto per punto. Concettualmente,

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

cosicché, una volta noti i coefficienti $F_{\mathbf g,\mathbf h}(t)$, l'intera immagine di scansione può essere ricostruita in modo efficiente tramite una trasformata di Fourier inversa.

Questo è il principale vantaggio dello STEM a onde di Bloch per cristalli perfetti con celle elementari piccole. Può essere molto più veloce della ripetizione di un calcolo multislice a ogni posizione della sonda.

---

## Ricostruzione di un'immagine reale {#real-image-reconstruction}

L'immagine si ricava dai coefficienti tramite

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

Poiché $I(\mathbf r)$ è un'intensità reale, i suoi coefficienti devono soddisfare esattamente la simmetria hermitiana,

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

e l'insieme dei $\mathbf q$ generati da tutte le coppie di fasci è chiuso rispetto a $\mathbf q\rightarrow-\mathbf q$. La somma è quindi reale per costruzione, e **qualsiasi parte immaginaria residua è errore numerico, non fisica**.

In pratica una piccola parte immaginaria sopravvive, perché l'ampiezza in $\mathbf k+\mathbf q$ è ottenuta per interpolazione bilineare sulla griglia quadrata finita delle direzioni di incidenza (vedi [Campionamento angolare della sonda](#angular-sampling)). Ciò fa sì che $I(-\mathbf q)$ e $I(\mathbf q)^{*}$ differiscano di una quantità dell'ordine di $h^{2}$, dove $h$ è il passo angolare. La griglia allineata con il reticolo reciproco (**Matrice comune**, e **Per direzione** quando tutte le riflessioni usate cadono su di essa) non richiede interpolazione e non ha questa fonte di errore.

Scrivendo un pixel sommato come $a+ib$, il modo corretto di ridurlo a un'immagine reale è prendere la **parte reale** $a$. Questa è la proiezione ortogonale sull'asse reale ed è identica al simmetrizzare prima i coefficienti,

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

e poi sommare. Usare il modulo $\sqrt{a^{2}+b^{2}}$ presenta quattro inconvenienti. Per $a>0$ e $|b|\ll a$ il modulo vale circa $a+b^{2}/(2a)$.

- La differenza $\sqrt{a^2+b^2}-a$ è sempre non negativa. Gli errori non possono quindi compensarsi e si introduce uno scostamento sistematico.
- A parità di $|b|$ l'errore relativo cresce al diminuire di $a$ positivo. I pixel **scuri** sono particolarmente sensibili e ne risente soprattutto il contrasto dell'immagine.
- Si perde la linearità. L'immagine combinata può differire dalla somma delle immagini elastica e TDS perché in generale $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$.
- Il modulo nasconde i pixel negativi, che possono derivare dal troncamento numerico o dall'approssimazione locale del nucleo del rivelatore per il TDS e che devono restare visibili come avvertimento.

ReciPro ricostruisce perciò le immagini elastica, TDS e STEM-EDX dalla parte reale e taglia a zero solo dopo la sfocatura dovuta alla dimensione della sorgente, così che un pixel realmente negativo resti rilevabile fino a quel punto.

!!! note
    Fino alla versione 4.944 le immagini elastica e TDS venivano sommate in modulo. Sulla griglia angolare predefinita la differenza è molto al di sotto di qualsiasi soglia percepibile (vedi la tabella sotto); diventa misurabile solo su una griglia volutamente grossolana, e sempre come un lieve schiarimento dei pixel scuri.

---

## Una matrice per molte direzioni di incidenza {#shared-matrix}

**Matrice comune**, nelle opzioni STEM, risolve molte direzioni di incidenza con una sola matrice. Si consideri dapprima il potenziale proiettato. Siano $\mathbf g$ i vettori del reticolo reciproco perpendicolari al fascio e $\boldsymbol\kappa$ un punto della prima zona di Brillouin. Le onde con vettori d'onda trasversali $\boldsymbol\kappa+\mathbf g$ si accoppiano solo tra loro. Con la matrice di struttura $\mathsf A$ di questo insieme e i suoi autovalori $\gamma_j$, la matrice di diffusione per lo spessore $t$ è

$$\mathsf S(t)=\exp(2\pi i\,\mathsf A\,t)=\mathsf C\,\mathrm{diag}\!\left(e^{2\pi i\gamma_j t}\right)\mathsf C^{-1}$$

La soluzione per l'onda incidente $\boldsymbol\kappa+\mathbf g_0$ è la colonna $\mathbf g_0$ di $\mathsf S$. Una sola matrice di diffusione dà quindi le soluzioni per tutte le direzioni di incidenza che differiscono di un vettore del reticolo reciproco. Per l'intera sonda, la matrice di struttura e la matrice di diffusione sono diagonali a blocchi, con un blocco per ogni $\boldsymbol\kappa$. Le rotazioni e gli specchi dell'asse di zona mettono in relazione alcuni dei blocchi e riducono ulteriormente il numero da risolvere.

Sia $T_{\mathbf p,\mathbf K}(t)$ l'ampiezza con vettore d'onda trasversale $\mathbf p$ alla superficie di uscita per l'onda incidente $\mathbf K$. I coefficienti di Fourier dell'immagine elastica, senza dispersione del fuoco, sono

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

dove $L$ è il fattore di fase della lente. Ogni direzione di incidenza $\mathbf K$ della griglia rappresenta la regione a essa più vicina (la sua cella di Wigner-Seitz, di seguito cella). Il peso $w_{\mathbf K,\mathbf q}(\mathbf p)$ è la frazione di questa cella in cui $\mathbf K$ e $\mathbf K+\mathbf q$ cadono dentro il diaframma e $\mathbf p$ dentro il rivelatore, quando i tre sono spostati insieme. $w_{\mathbf K}$ è la frazione della cella dentro il diaframma. Lontano dai bordi i pesi valgono 0 o 1. Per TDS ed EDX, nel peso entra solo il diaframma. Se le direzioni di incidenza stanno su una griglia i cui passi dividono i vettori del reticolo reciproco, sia $\mathbf K$ sia $\mathbf K+\mathbf q$ sono sulla griglia e non c'è nulla da interpolare. Tutte le matrici contengono le onde dentro uno stesso cerchio attorno all'asse di zona (**Limite diffusione elastica**).

Con le zone di Laue di ordine superiore, ogni onda incidente è posta nella zona di ordine zero della sua matrice, e le ampiezze che raggiungono lo stesso $\mathbf p$ sono sommate con le loro fasi lungo il fascio. Possono allora interferire anche onde calcolate con matrici diverse, e l'espressione qui sopra include questa interferenza. La griglia deve inoltre contenere le componenti trasversali delle riflessioni di queste zone, perciò ReciPro la infittisce quando è necessario. Per gli assi di zona in cui ciò richiederebbe troppe direzioni è disponibile solo il potenziale proiettato (0 strati HOLZ).

In questo metodo ReciPro non diagonalizza $\mathsf A$. Gli elementi diagonali, che descrivono la propagazione libera, moltiplicano direttamente l'ampiezza di ciascuna onda. L'accoppiamento dovuto al potenziale del cristallo dipende solo dalla differenza tra due vettori del reticolo reciproco; è quindi una convoluzione, che le trasformate di Fourier veloci (FFT) calcolano rapidamente. Con zone di Laue di ordine superiore si esegue una convoluzione per ogni coppia di zone accoppiate. La funzione esponenziale è sviluppata in polinomi di Chebyshev (Tal-Ezer e Kosloff, 1984) e solo le onde incidenti necessarie sono propagate attraverso lo spessore; la matrice $\mathsf A$ completa non viene quindi mai costruita. Nei casi provati, la differenza massima rispetto all'immagine ottenuta con la decomposizione agli autovalori era inferiore a $10^{-7}$ volte l'intensità massima di quell'immagine.

La parte TDS usa le stesse onde propagate. Per ogni coppia di onde che interferiscono, il nucleo del rivelatore è valutato con entrambi i vettori d'onda trasversali, per atomi che vibrano in modo indipendente (modello di Einstein), e i contributi sono integrati sulla profondità con la quadratura di Gauss–Legendre. Vedere [più sotto](#local-nonlocal) la differenza rispetto all'approssimazione locale.

Lavori precedenti hanno usato la simmetria di traslazione dei cristalli perfetti con la stessa idea. Findlay et al. (2003) descrivono la diagonalizzazione a blocchi della matrice di struttura per una sonda convergente. Watanabe et al. (2004) limitano le onde incidenti di un calcolo STEM alla prima zona di Brillouin e usano anche il gruppo puntuale bidimensionale. Sinkler e Marks (2010) usano le colonne non centrali della matrice di diffusione per la diffrazione elettronica in precessione.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- H. Tal-Ezer, R. Kosloff, *J. Chem. Phys.* **81** (1984) 3967–3971. [doi:10.1063/1.448136](https://doi.org/10.1063/1.448136)

---

## Campionamento angolare della sonda {#angular-sampling}

Questa sezione descrive la griglia quadrata, che **Per direzione** usa quando il fascio non è lungo un asse di zona normale alla superficie del campione, o quando alcune delle riflessioni HOLZ usate non cadono sulla griglia allineata. **Matrice comune**, e anche **Per direzione** negli altri casi, usano una griglia allineata con il reticolo reciproco. Non interpolano e includono i bordi del diaframma e del rivelatore in base all'area (vedere [sopra](#shared-matrix)); anche lì il passo determina quanto finemente è campionata la sonda. La tabella seguente è stata calcolata sulla griglia quadrata con una versione precedente.

Il cono incidente è campionato su una griglia quadrata di direzioni con passo $\Delta\alpha$ (**Risoluzione angolare** nelle opzioni STEM), che copre il semiangolo di convergenza $\alpha$ con un piccolo margine. Il numero di suddivisioni lungo un asse è

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

cosicché il numero di direzioni, e quindi di problemi agli autovalori da risolvere, cresce come $N^{2}$. Questa griglia non ha nulla a che vedere con il numero di punti di scansione: discretizza le *direzioni all'interno della sonda*, non le *posizioni della sonda*.

L'interpolazione su questa griglia è la principale sorgente del residuo hermitiano descritto sopra; quel residuo è quindi un comodo indicatore del campionamento angolare. I valori seguenti sono stati ottenuti da simulazioni numeriche di SrTiO₃ [001] a 200 kV con $\alpha=25$ mrad, 128 fasci e 32×32 punti di scansione (con un precedente metodo di selezione dei fasci). Il «residuo» è $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ rapportato a $I(\mathbf 0)$, e le ultime due colonne stimano lo scostamento sistematico relativo introdotto dall'uso del modulo. Riportano $\sqrt{1+r^2}-1$, dove $r=\max|b|/\max|a|$. I due massimi sono calcolati indipendentemente.

| $N$ | Punti della griglia | Residuo elastico | Residuo TDS | Bias di modulo, elastico | Bias di modulo, TDS |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

In questo esempio, la risoluzione angolare predefinita di 0,4 mrad ($N=132$) dà un residuo piccolo. Il residuo è un massimo su tutti i $\mathbf q$, quindi non diminuisce in modo perfettamente regolare. Un residuo piccolo non dimostra da solo che la base di fasci, il campionamento dei bordi del rivelatore o il modello TDS siano adeguati; verificarli separatamente.

---

## TDS e assorbimento selezionato dal rivelatore

Nello STEM-HAADF, la componente anelastica derivante dalla diffusione termica diffusa (TDS) è spesso la principale sorgente di contrasto dell'immagine. ReciPro tratta la TDS come la quantità di intensità rimossa dal canale elastico verso un intervallo angolare selezionato, rappresentata da un potenziale di assorbimento.

Per un intervallo angolare del rivelatore $\theta_1\leq\theta\leq\theta_2$, il fattore di diffusione di assorbimento selezionato dal rivelatore può essere scritto concettualmente come

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

Qui $F_{\kappa}$ è l'integrando del fattore di diffusione di assorbimento dell'[Appendice A3.1](calculation.md). L'espressione dipende solo dal vettore differenza $\mathbf g$ ed è quindi l'approssimazione locale. Scegliendo questo intervallo in modo da corrispondere a un rivelatore BF, ADF o HAADF, si valuta il contributo TDS che entra in quel rivelatore.

L'intensità TDS dello STEM è l'integrale sullo spessore dell'assorbimento selezionato dal rivelatore:

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

dove $\widehat W_{\mathrm{det}}$ rappresenta la TDS selezionata dal rivelatore. Una volta noti gli autovalori e gli autovettori delle onde di Bloch, questo integrale in $z$ può essere trattato analiticamente. È possibile anche un'integrazione numerica per fette, e ReciPro utilizza l'approccio appropriato in base alla modalità di calcolo. Il metodo a matrice condivisa sceglie automaticamente i punti di integrazione in profondità.

---

## Assorbimento locale e non locale {#local-nonlocal}

Il potenziale di assorbimento può essere trattato in due modi principali.

| Forma | Significato | Caratteristica |
|------|---------|---------|
| Approssimazione locale | Utilizza un potenziale di assorbimento $U'(\mathbf r)$ che dipende solo dalla posizione. | Di solito efficace e veloce per rivelatori ADF / HAADF ampi. |
| Forma non locale | Utilizza $U'(\mathbf r,\mathbf r')$ o elementi di matrice $U'_{\mathbf g,\mathbf h}$ che dipendono da coppie di onde entranti e uscenti. | Più accurata per rivelatori stretti, elementi pesanti o basse tensioni di accelerazione, ma molto più onerosa. |

Nell'approssimazione locale, gli elementi di matrice possono essere valutati a partire da differenze di vettori reciproci come $U'_{\mathbf g-\mathbf h}$. Nella forma non locale, ogni coppia $(\mathbf g,\mathbf h)$ richiede una propria integrazione angolare, per cui il costo cresce rapidamente con il numero di fasci.

Il potenziale di assorbimento descrive l'attenuazione dell'onda elastica, e il nucleo del rivelatore quanta intensità diffusa entra in un dato rivelatore. Matrice comune usa un potenziale di assorbimento locale per l'onda elastica e, per impostazione predefinita, un nucleo del rivelatore che conserva gli impulsi individuali delle due onde che interferiscono. Per direzione usa per impostazione predefinita l'approssimazione locale per entrambi. Nessuno dei due metodi calcola la diffrazione degli elettroni dopo la diffusione diffusa; vedere il [confronto con i fononi congelati](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Ambito di applicazione dello STEM a onde di Bloch

Lo STEM a onde di Bloch è veloce per cristalli perfetti e altamente periodici ed è ben adatto a confronti sistematici di spessore, defocalizzazione e angoli del rivelatore. Per difetti, supercelle grandi o strutture non periodiche, metodi come il multislice a fononi congelati (frozen-phonon) possono essere più appropriati, poiché non si basano sulla stessa ipotesi di cella periodica piccola.

In ReciPro, il modo più semplice per comprendere lo STEM è il seguente: si parte dalla stessa onda convergente del CBED e si sostituisce poi l'osservabile del disco di diffrazione con un'integrazione del rivelatore sul piano di diffrazione.

---

## Parametri pratici

- **Angolo del rivelatore**: BF / ABF / ADF / HAADF sono definizioni di $D(\mathbf Q)$ e $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- **Numero di fasci**. Le componenti dell'immagine ad alta frequenza e il channeling sono sensibili al numero di fasci inclusi. Con **Per direzione** si regola **Onde**, con **Matrice comune** si regolano **Limite diffusione elastica** e **Strati HOLZ**.
- **Passo di spessore** — Nel metodo per direzione dimezza lo spessore delle sezioni e confronta i risultati. Il metodo a matrice condivisa sceglie automaticamente i punti di integrazione in profondità.
- **Risoluzione angolare**: imposta, in entrambi i metodi, il passo fra le direzioni di incidenza (vedi [Campionamento angolare della sonda](#angular-sampling)). Il numero di direzioni cresce con l'inverso del quadrato del passo, per cui in modalità **Per direzione** è la leva principale sul tempo di calcolo.
- **Modello TDS**: Per il contrasto $Z$ in HAADF, il termine TDS è importante quanto il termine elastico.

## Vedi anche

- [Calcolo dinamico (nucleo comune)](calculation.md)
- [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md)
- [9.2. Simulazione STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)
