# Fattori di diffusione atomici

Il **fattore di diffusione atomico** (o *fattore di forma*) misura quanto fortemente un singolo atomo diffonde il fascio incidente in funzione della variabile di diffusione $s=\sin\theta/\lambda$. Le tre radiazioni interagiscono con parti completamente diverse dell'atomo, perciò i loro fattori di diffusione hanno grandezze, unità e dipendenza angolare differenti.

=== "X-ray"
    ![Fattori di diffusione — raggi X](../../../assets/cap-it-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Fattori di diffusione — elettrone](../../../assets/cap-it-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Fattori di diffusione — neutrone](../../../assets/cap-it-auto/FormBeamInteraction-neutron-scattering.png)

---

## Raggi X — diffusione da parte della nuvola elettronica

I raggi X sono diffusi dagli **elettroni** dell'atomo. Un singolo elettrone libero diffonde con la sezione d'urto differenziale classica di **Thomson**, fissata dal raggio classico dell'elettrone $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$:

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

Gli elettroni dell'atomo sono distribuiti nello spazio con densità numerica $\rho_e(\mathbf r)$, e il fattore di diffusione atomico è la **trasformata di Fourier** di quella densità. La sezione d'urto atomica è allora la sezione d'urto del singolo elettrone scalata di $|f_0|^2$:

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- Nella direzione in avanti ($s\to 0$) ogni elettrone diffonde in fase, quindi $f_0(0) = Z$, il numero atomico. Il fattore è espresso in **unità elettroniche** (multipli dell'ampiezza di Thomson).
- All'aumentare di $s$, la diffusione da parti diverse della nuvola va fuori fase e $f_0(s)$ decresce. Il contributo degli elettroni esterni e di valenza, più diffusi, cala rapidamente; gli elettroni di core fortemente legati continuano a contribuire fino a valori elevati di $s$.

In pratica $f_0(s)$ è approssimato da una somma di gaussiane (la forma analitica di **Waasmaier–Kirfel** che ReciPro utilizza),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

dove i coefficienti sono tabulati per $s$ in Å⁻¹, perciò ciascun $b_i$ ha unità di Å².

### Dispersione anomala (risonante)

L'immagine della trasformata di Fourier presuppone che gli elettroni diffondano come se fossero liberi. Quando l'energia del fotone si avvicina a una **soglia di assorbimento**, gli elettroni legati rispondono in modo risonante e compaiono due termini di correzione dipendenti dall'energia:

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : correzione reale di dispersione (riduce il numero effettivo di elettroni in prossimità di una soglia).
- $f''(E)$ : parte immaginaria, massima appena sopra una soglia.

I due sono legati dalla causalità (relazioni di **Kramers–Kronig**), e il **teorema ottico** lega $f''$ alla sezione d'urto di fotoassorbimento:

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Qui $\sigma_\text{abs}$ è essenzialmente la parte di **fotoassorbimento** dell'attenuazione, senza i termini di Rayleigh/Compton (vedi [Attenuazione e trasporto](attenuation-transport.md)).

ReciPro valuta $f'$ e $f''$ all'energia corrente con la libreria **xraylib** inclusa e li elenca nella tabella con $f'' > 0$. Con la convenzione di fase $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ di ReciPro, il fattore complesso che entra nel fattore di struttura è $f_0 + f' - i f''$ (il $+i f''$ scritto sopra appartiene alla convenzione opposta, $e^{+2\pi i}$). Vedi [Fattore di struttura](structure-factor.md).

---

## Elettroni — diffusione da parte del potenziale elettrostatico

Un elettrone veloce è diffuso dal **potenziale elettrostatico** $V(\mathbf r)$ dell'atomo — la combinazione del nucleo positivo e della nuvola elettronica negativa. Il fattore di diffusione elettronico $f_e$ è la trasformata di Fourier di questo potenziale, che l'equazione di Poisson collega al fattore per raggi X. Il risultato è la **relazione di Mott–Bethe**:

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

Il prefattore $C_\text{MB}$ dipende dal sistema di unità e dal fatto che si usi $s$ o $Q$. Per $s$ in Å⁻¹ e $f_e$ in Å,

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

con un ulteriore $\times 0.1$ quando ReciPro riporta $f_e$ in nm, e un ulteriore fattore relativistico $\gamma$ (sotto) nel potenziale dinamico. Per la diffusione elastica ReciPro non valuta direttamente questa relazione, ma utilizza le forme adattate di Peng / Kirkland / 8 gaussiane riportate sotto. Il potenziale di assorbimento (TDS) usa direttamente la relazione ad alto $s$ (vedi il [potenziale di assorbimento nell'Appendice A3](../a3-bloch-wave/calculation.md)).

Il numeratore $Z - f_0$ è la **differenza** tra la carica nucleare $Z$ e la nuvola elettronica di schermatura $f_0$.

- **Grandezza.** A causa del fattore $1/s^2$, $f_e$ è molto più orientato in avanti rispetto all'$f_0$ dei raggi X. Per questo la diffrazione elettronica è dominata dalle riflessioni di ordine basso e per questo la diffusione dinamica (multipla) è rilevante — vedi [Appendice A3](../a3-bloch-wave/index.md).
- **Limite a piccoli angoli.** Per un atomo *neutro* sia $Z-f_0\to 0$ sia $s^2\to 0$, perciò $f_e(0)$ è finito. Per uno **ione** la coda coulombiana a lungo raggio fa divergere $f_e$ per $s\to 0$; i valori agli angoli più piccoli vanno trattati con cautela.
- **Correzione relativistica.** La lunghezza d'onda usa la forma relativistica $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, e il potenziale di interazione porta il fattore relativistico $\gamma = 1 + eU/m_0c^2$. ReciPro applica questa correzione nel formare il potenziale dinamico.

ReciPro offre quattro sorgenti per $f_e(s)$:

- **Peng** : un fit a cinque gaussiane, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, per atomi neutri e ioni comuni. ReciPro usa i coefficienti per $s \le 2$ Å⁻¹ (Peng et al. 1996; per gli atomi neutri, ITC Vol. C, Table 4.3.2.2), che oltre $s \approx 2{,}5$ Å⁻¹ restano molto sotto il vero $f_e$.
- **Kirkland** : un fit misto Lorentziana + gaussiana, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **La sua variabile indipendente è $q = 2s = 1/d$, non $s$** ($q$ in Å⁻¹). Il termine di core Lorentziano lo estende a $s$ più elevati, il che lo rende adatto a HRTEM/STEM.
- **Temari** : non è un fit, ma una tabella calcolata da principi primi (calcolo di campo autoconsistente di Dirac completo con l'approssimazione KLI dello scambio esatto; Temari dataset-factors v2.0.0, CC-BY-4.0). Ad alto $s$ una somma di gaussiane decade più rapidamente del vero $f_e \propto s^{-2}$, perciò il suo errore può diventare grande oltre $s \approx 3$ Å⁻¹. La tabella non ha questo errore e può servire da riferimento per verificare un fit. **Solo atomi neutri Z = 1–86**; non include il $\gamma$ relativistico.
- **8-Gaussians** : un fit a otto termini, adatto a riflessioni che raggiungono $s$ molto elevati.

I tre fit concordano strettamente a piccolo $s$; le differenze emergono per gli elementi pesanti ad angolo elevato.

!!! note "Che cosa usa ReciPro"
    Per la diffusione elastica degli atomi neutri, sia i calcoli elettronici cinematici sia quelli dinamici usano **Kirkland** come predefinito. I fattori di diffusione ionici usano **Peng**. Per impostazione predefinita, nei calcoli dinamici gli atomi sono trattati come neutri anche se sono state assegnate cariche ioniche.

---

## Neutroni — diffusione da parte del nucleo

I neutroni termici sono privi di carica e interagiscono con la materia principalmente tramite la **forza nucleare forte**. Il suo raggio d'azione (femtometri) è trascurabile rispetto alla lunghezza d'onda del neutrone (ångström), perciò l'interazione è rappresentata dallo **pseudopotenziale di Fermi**, una sorgente puntiforme la cui intensità è la lunghezza di diffusione $b$:

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Poiché il diffusore è puntiforme, $b$ è **indipendente da $s$**. La scheda **Fattori di diffusione** non traccia quindi alcuna curva per i neutroni e mostra invece una tabella delle lunghezze di diffusione.

- $b$ è una proprietà del **nuclide**, non della configurazione elettronica. Varia in modo irregolare da elemento a elemento (e tra gli isotopi) e può essere **negativa** (ad es. ¹H, Ti, Mn). Questa è la base del contrasto neutronico (atomi leggeri vicino a quelli pesanti, marcatura isotopica).
- **Coerente vs incoerente.** Un elemento reale è una miscela di isotopi e stati di spin nucleare con $b$ differente. La separazione $b = \langle b\rangle + \delta b$ dà una parte coerente (dalla media) e una parte incoerente (dalla dispersione):

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  La parte coerente produce diffrazione di Bragg ed entra nel fattore di struttura; la parte incoerente è un fondo quasi isotropo (grande per ¹H, la ragione della deuterazione).

!!! note "Valori tabulati"
    I valori di $b_\text{coh}$ e delle sezioni d'urto di diffusione coerente e incoerente in questa scheda sono valori tabulati per elementi con composizione isotopica naturale. Per gli assorbitori risonanti $\sigma_\text{coh}$ può differire dalla semplice stima $4\pi|b_\text{coh}|^2$. La diffusione magnetica dei neutroni non è modellata qui.

---

## Vedi anche

- [Indice — geometria e la variabile $s$](index.md)
- [Fattore di struttura](structure-factor.md) — come questi fattori si combinano su una cella elementare.
- [3. Interazione del fascio → scheda Fattori di diffusione](../../3-beam-interaction.md#scattering-factors-tab)
