# Fluorescenza

Quando il **fotoassorbimento** dei raggi X espelle un elettrone di una shell interna (vedi [attenuazione & trasporto](attenuation-transport.md)), lascia una lacuna. Quando un elettrone esterno la riempie, viene emesso un **fotone X caratteristico** (fluorescenza) oppure un secondo elettrone (il processo **Auger**). La scheda **Fluorescenza** mostra le energie e le intensità relative approssimative dei raggi X caratteristici (solo per il fascio di raggi X).

![Fluorescenza (X-ray)](../../../assets/cap-it-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Linee caratteristiche

L'energia del fotone emesso è la **differenza di due energie di legame**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

ed è quindi caratteristica dell'elemento:

- **Linee K** — lacuna nella shell $K$ riempita da $L$ ($K\alpha$) o $M$ ($K\beta$).
- **Linee L** — lacuna nella shell $L$ riempita da $M$/$N$ ($L\alpha$, $L\beta$, …).

Le regole di selezione stabiliscono quali transizioni sono consentite per dipolo elettrico (esistono comunque linee proibite, multipolari e satelliti più deboli). Le energie delle linee seguono la **legge di Moseley**; nell'approssimazione idrogenoide schermata,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

con $\sigma$ costante di schermatura. Per $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$) questo si riduce a $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. L'energia aumenta con $Z$ e dipende solo debolmente dallo stato chimico, il che la rende la base dell'identificazione elementare (EDX/WDX).

---

## Resa di fluorescenza

La competizione tra rilassamento radiativo e Auger è descritta dalla **resa di fluorescenza**

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

la probabilità che una lacuna decada emettendo un raggio X caratteristico ($\Gamma_r$, $\Gamma_a$ sono rispettivamente la velocità radiativa e quella Auger).

- Per gli **elementi leggeri** il canale Auger domina, quindi $\omega_K$ è piccola (ben al di sotto dell'1% per C, N, O), il che li rende difficili da rilevare con EDX.
- Per gli **elementi pesanti** domina il canale radiativo e $\omega_K$ si avvicina a 1.

Il resto è la **resa Auger** $a = 1-\omega$, la probabilità di emettere un elettrone Auger. All'interno del canale radiativo, la quota di una particolare linea $\ell$ (ad es. $K\alpha_1$ o $K\beta_1$) è il suo **rapporto di diramazione**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro elenca $\omega_K$ per ciascun elemento e la linea più intensa. L'elenco non considera la sezione d'urto di ionizzazione di ciascuna shell, quindi quella linea non è necessariamente la più intensa in uno spettro misurato.

---

## Cosa l'anteprima modella e cosa no

Il grafico delle **linee di emissione EDX** disegna ogni linea caratteristica come uno stelo alla sua energia del fotone, con altezza proporzionale a

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

Questa anteprima **qualitativa** serve a identificare le linee e a confrontare le posizioni dei picchi, non a determinare la composizione quantitativa. Tralascia i fattori che la quantificazione richiede:

- se l'energia incidente sia effettivamente **al di sopra del bordo di assorbimento** necessario per creare la lacuna — una linea viene disegnata anche se non può essere eccitata all'energia attuale;
- la **sezione d'urto di eccitazione** (con quale efficienza il fascio incidente crea la lacuna all'energia scelta);
- l'**autoassorbimento** dei fotoni emessi all'interno del campione (effetti di matrice);
- l'**efficienza** e la risoluzione del rivelatore.

---

## Dall'anteprima alla quantificazione

Le analisi quantitative EDX e XRF richiedono le sezioni d'urto di eccitazione, la risposta del rivelatore e le correzioni per l'assorbimento e la fluorescenza secondaria nel campione. Nell'EDX con eccitazione elettronica, la **correzione ZAF** tiene conto degli effetti del numero atomico ($Z$), dell'assorbimento ($A$) e della **fluorescenza** secondaria ($F$). I fattori principali che determinano l'intensità misurata della riga $\ell$ dell'elemento $i$ sono

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

con $C_i$ la concentrazione, $\Phi_0$ il flusso incidente, $\sigma_\text{ion}$ la sezione d'urto di ionizzazione, $\omega$ la resa di fluorescenza, $p_{\ell\mid X}$ il rapporto di diramazione, $\epsilon$ l'efficienza del rivelatore e $A_\text{matrix}$ la correzione di assorbimento / fluorescenza secondaria. L'anteprima di ReciPro usa solo la parte $C_i\,p_{\ell\mid X}\,\omega$.

---

## Vedi anche

- [Attenuazione & trasporto](attenuation-transport.md) — fotoassorbimento, il bordo che crea la lacuna.
- [Fattori di diffusione atomica](scattering-factor.md) — gli stessi elettroni legati, visti nella diffusione.
- [3. Interazione del fascio → scheda Fluorescenza](../../3-beam-interaction.md#fluorescence-tab)
