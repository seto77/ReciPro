# Calcolo EBSD

EBSD (diffrazione di elettroni retrodiffusi) utilizza lo stesso nucleo Bethe/onde di Bloch di CBED e STEM, ma il problema è posto in modo diverso. CBED e STEM sono **problemi a fascio incidente**: un'onda elettronica entra dall'esterno del campione e si calcola l'onda uscente. EBSD è un **problema di direzione di uscita**: gli elettroni diffusi all'interno del campione escono dalla sua superficie, e il calcolo chiede quanta intensità retrodiffusa esce in ciascuna direzione.

ReciPro converte questo problema di direzione di uscita in un problema a fascio incidente mediante il teorema di reciprocità. Calcola dapprima un **master pattern** nello spazio delle direzioni, poi lo pesa con le distribuzioni Monte Carlo di profondità / energia / direzione e lo proietta secondo la geometria del rivelatore per formare il pattern del rivelatore.

---

## Riformulazione con il teorema di reciprocità

Calcolare direttamente l'ampiezza da un punto sorgente interno $\mathbf r_n$ verso una direzione esterna $\widehat{\mathbf s}$ richiederebbe un problema di diffusione separato per ogni punto sorgente, il che non è praticabile.

Per il teorema di reciprocità, questa ampiezza è uguale all'ampiezza, in $\mathbf r_n$, di un'onda reciproca incidente dalla direzione esterna $-\widehat{\mathbf s}$, che è un'ordinaria soluzione di Bethe/onde di Bloch. Scrivendo l'onda reciproca come $\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r)$, per sorgenti locali mutuamente incoerenti l'intensità EBSD nella direzione $\widehat{\mathbf s}$ può essere scritta come

$$I_{\mathrm{EBSD}}(\widehat{\mathbf s};E,z)\propto
\sum_n \sigma_n(E,z)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,z)\right|^2$$

dove $\sigma_n(E,z)$ è il peso per la diffusione anelastica in prossimità della posizione atomica $\mathbf r_n$ nel canale di retrodiffusione all'energia $E$ e alla profondità $z$. I termini sorgente vengono sommati come intensità perché si assume che la diffusione anelastica distrugga la relazione di fase tra diverse posizioni sorgente.

---

## Master Pattern

Il master pattern EBSD memorizza la parte di diffrazione dinamica specifica del cristallo dell'espressione precedente su una griglia di direzioni. Per sorgenti locali di retrodiffusione, l'intensità cumulativa fino a un cammino $t$ lungo la direzione di uscita è

$$M(\widehat{\mathbf s};E,t)=\int_0^t
\sum_n w_n(E)\,
\left|\psi_{\widehat{\mathbf s}}^{\mathrm{rec}}(\mathbf r_n;E,u)\right|^2\,\mathrm du$$

dove $u$ è la distanza dalla superficie misurata lungo la direzione di uscita. Alla sorgente locale di retrodiffusione nella posizione atomica $\mathbf r_n$ si assegna il peso

$$w_n(E)=\frac{2\pi}{k_{vac}}\frac{\gamma_{\mathrm{rel}}}{\pi\Omega}\,\mathrm{occ}_n\,f'_{n,\mathrm{back}}(\mathbf 0)$$

dove $k_{vac}$ è il numero d'onda dell'elettrone nel vuoto, $\gamma_{\mathrm{rel}}$ il fattore di correzione relativistica, $\Omega$ il volume della cella elementare e $\mathrm{occ}_n$ l'occupazione del sito. Il fattore di diffusione per assorbimento $f'_{n,\mathrm{back}}(\mathbf 0)$ si valuta per $\mathbf g=\mathbf h=\mathbf 0$ integrando la diffusione termica diffusa (TDS) sull'emisfero posteriore. Il peso $w_n$ si esprime in nm⁻¹ ed è distinto dalla distribuzione delle profondità e delle energie ottenuta con il metodo Monte Carlo.

Nell'implementazione, l'onda di Bloch reciproca viene valutata in ciascuna posizione atomica:

$$\beta_n^{(j)}=
\alpha^{(j)}
\sum_{\mathbf g}C_{\mathbf g}^{(j)}
\exp\!\left[2\pi i\,\mathbf g\cdot\mathbf r_n\right]$$

Il codice forma poi la matrice di coppie di onde di Bloch

$$S_{jj'}=\sum_n w_n\,\beta_n^{(j)}\,\overline{\beta_n^{(j')}}$$

e l'integrale analitico sullo spessore

$$\mathcal F_{jj'}(t)=
\frac{\exp\!\left[2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})t\right]-1}
{2\pi i(\gamma^{(j)}-\overline{\gamma^{(j')}})}$$

così che il master pattern viene valutato come

$$M(\widehat{\mathbf s};E,t)=
\mathrm{Re}\left\{\sum_{j,j'}S_{jj'}(E)\,\mathcal F_{jj'}(t)\right\}$$

Nel limite degenere in cui il denominatore è prossimo a zero, $\mathcal F_{jj'}(t)\to t$.

---

## Campionamento nello spazio delle direzioni

ReciPro campiona lo spazio delle direzioni solidale con il cristallo con una proiezione equiareale di Roşca–Lambert e memorizza gli emisferi $+Z$ e $-Z$ come array piani separati. Il campionamento equiareale riduce la distorsione di densità tra i poli e l'equatore.

Il master pattern dipende dalla struttura cristallina, dalla tensione di accelerazione, dalla lunghezza del cammino, dall'energia, dal modello della sorgente di retrodiffusione e dal modello di assorbimento. La geometria del rivelatore, come il centro del pattern e la posizione dello schermo, non è ancora stata applicata.

---

## Pesi Monte Carlo e pattern del rivelatore

Il pattern EBSD sul rivelatore è il master pattern pesato con la distribuzione di profondità, energia e direzione di uscita degli elettroni retrodiffusi. Indicando il peso per l'intervallo di cammino $(t_{j-1},t_j]$ con

$$W_j(E;\widehat{\mathbf s})$$

e usando $\widehat{\mathbf s}(\mathbf p)$ per la direzione solidale con il cristallo corrispondente al pixel del rivelatore $\mathbf p$, il modello predefinito di combinazione dà, prima di ulteriori correzioni, l'intensità

$$P(\mathbf p)=
\sum_{i,j}
W_j(E_i;\widehat{\mathbf s}(\mathbf p))\,
\overline R_j(\widehat{\mathbf s}(\mathbf p);E_i)$$

come somma discreta sulle energie e sugli intervalli di cammino. Omettendo la dipendenza dalla direzione e dall'energia, la media su ciascun intervallo è

$$\overline R_j=\frac{\max\!\left(0,M(t_j)-M(t_{j-1})\right)}{t_j-t_{j-1}},\qquad t_0=0,\quad M(0)=0$$

La simulazione Monte Carlo segue la diffusione elastica e anelastica, la perdita di energia e l'uscita dalla superficie del campione. Per gli elettroni retrodiffusi fornisce le distribuzioni di profondità, energia e direzione di uscita. **Profondità della sorgente (MC)** nel simulatore EBSD seleziona la definizione della profondità della sorgente (vedere [Parametri di simulazione dinamica](../../12-ebsd-simulation.md#parametri-di-simulazione-dinamica)). Se l'evento scelto è assente, si usa l'ultimo evento di trasporto. L'energia è sempre quella di uscita.

### Profondità della sorgente e lunghezza del percorso

Il master pattern per una direzione $\widehat{\mathbf s}$ viene risolto come un'onda piana che entra lungo $-\widehat{\mathbf s}$, prendendo la superficie del cristallo perpendicolare a $\widehat{\mathbf s}$ per ciascuna direzione; la sua coordinata di spessore $t$ è quindi misurata lungo la direzione di uscita. La profondità della sorgente $z$ fornita dal Monte Carlo è invece misurata lungo la normale alla superficie inclinata del campione. Con $\mu=\cos\chi$, dove $\chi$ è l'angolo tra la direzione di uscita e la normale alla superficie, la lunghezza del cammino da una sorgente a profondità $z$ alla superficie, lungo la direzione di uscita, è

$$t=\frac{z}{\mu}$$

Per ogni intervallo di direzioni di uscita e per ogni energia, ReciPro approssima la distribuzione delle profondità con un'esponenziale $\propto e^{-z/\lambda_z(E)}$ e, per ogni pixel del rivelatore, la converte con il corrispondente $\mu$ nella distribuzione delle lunghezze di cammino ($\lambda_t=\lambda_z/\mu$). Questa distribuzione viene normalizzata nell'intervallo delle profondità tabulate e integrata su ciascun intervallo di spessore del master pattern. Nella somma precedente $W_j$ combina il peso di questo intervallo con la distribuzione delle energie e delle direzioni di uscita. Per angoli di uscita radenti ($\mu$ piccolo), a parità di profondità della sorgente, l'elettrone percorre un cammino più lungo. Aumenta quindi il peso degli spessori maggiori.

Per l'intervallo automatico della lunghezza del cammino, vedere [Flusso di lavoro](../../12-ebsd-simulation.md#flusso-di-lavoro).

---

## Modelli della sorgente di retrodiffusione e dell'assorbimento

Attivando **Sorgente non locale** nel simulatore EBSD, si sostituisce la sorgente locale descritta sopra con una sorgente non locale. Per ogni coppia di fasci ReciPro integra il contributo TDS sull'emisfero posteriore,

$$\pi/2\leq\theta\leq\pi$$

per costruire la matrice $U'_{\mathrm{back}}$. Se $\boldsymbol\psi$ è il vettore delle ampiezze dei fasci dell'onda reciproca, l'intensità per unità di cammino è $(2\pi/k_{vac})\,\boldsymbol\psi^\dagger U'_{\mathrm{back}}\boldsymbol\psi$. Integrando questa intensità lungo il cammino si ottiene il master pattern.

Quando **Assorbimento non locale** è attivo, il potenziale assorbente non viene trattato semplicemente come $U'_{\mathbf g-\mathbf h}$, ma come una forma non locale che dipende dalla direzione e dalle coppie di fasci. L'intensità del master pattern differisce di solito al massimo dello 0,5 % da quella ottenuta con la forma locale. Poiché la matrice di assorbimento viene ricostruita per ogni direzione, il calcolo richiede molto più tempo.

---

## Parametri pratici

- **Numero di fasci**: Un numero troppo ridotto di fasci fa perdere i dettagli delle bande di Kikuchi e la struttura delle bande HOLZ. Gli assi di zona a basso indice possono richiedere diverse centinaia di fasci.
- **Griglie di profondità ed energia**. Se il passo delle griglie è troppo grande rispetto alla scala di variazione del peso Monte Carlo $W_j(E;\widehat{\mathbf s})$, la media attenua gli effetti della dipendenza della larghezza delle bande dall'energia e della variazione della canalizzazione con la profondità.
- **Geometria del rivelatore**: Il centro del pattern, la distanza dello schermo e l'inclinazione del campione determinano la mappatura $\widehat{\mathbf s}(\mathbf p)$, quindi il pattern del rivelatore può cambiare anche quando il master pattern rimane invariato.

## Vedi anche

- [Calcolo dinamico (nucleo comune)](calculation.md)
- [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md)
- [12. Simulazione EBSD](../../12-ebsd-simulation.md)
