# Appendice A2. Interazione del fascio (contesto di fisica dello stato solido)

Questa appendice spiega la **fisica dello stato solido e della diffusione** alla base dei numeri mostrati in [3. Interazione del fascio](../../3-beam-interaction.md). Per l'uso della finestra, vedi quel capitolo.

![Beam Interaction window](../../../assets/cap-it-auto/FormBeamInteraction.png)

La teoria alla base delle quattro schede della finestra è trattata in quest'ordine:

1. **[Fattori di diffusione atomici](scattering-factor.md)** — come un *singolo atomo* diffonde ciascun tipo di fascio.
2. **[Fattore di struttura](structure-factor.md)** — come gli atomi in una *cella elementare* interferiscono, incluso il fattore di Debye–Waller e le regole di estinzione.
3. **[Attenuazione e trasporto](attenuation-transport.md)** — come il fascio viene *rimosso e rallentato* mentre attraversa il materiale.
4. **[Fluorescenza](fluorescence.md)** — l'emissione caratteristica di raggi X che segue la ionizzazione di una shell interna.

---

## Geometria di diffusione e la variabile $s$

Scrivendo $\mathbf k_i$ e $\mathbf k_s$ per i vettori d'onda incidente e diffuso (elastico, quindi $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), il **vettore di diffusione** e il suo modulo sono

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : l'angolo di Bragg — la *metà* dell'angolo di diffusione totale. La tabella delle riflessioni riporta l'angolo completo $2\theta$.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : l'asse orizzontale della scheda **Fattori di diffusione**.
- $d$ : la distanza interplanare. Alla condizione di Bragg $\lambda = 2d\sin\theta$, quindi $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$, dove $\mathbf g$ è il vettore del reticolo reciproco con $|\mathbf g| = 1/d$.

Le grandezze mostrate nella finestra sono legate come segue:

| Nella finestra | Simbolo | Relazione |
|---|---|---|
| Tabella delle riflessioni | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| Tabella delle riflessioni | $2\theta$ | angolo di diffusione completo, $\sin\theta = \lambda s$ |
| Scheda Fattori di diffusione | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| Diagramma del picco di diffrazione | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "Unità"
    La variabile del modello **Kirkland** per gli elettroni è $q_K = 2s = 1/d$, non $s$; vedi [Fattori di diffusione atomici](scattering-factor.md). Questo $q_K$ **non** è il $q = 2\pi/d$ della tabella delle riflessioni riportata sopra: i due differiscono per un fattore $2\pi$.

### Bragg, Laue e la sfera di Ewald

Per avere interferenza costruttiva (**condizione di Laue**), la differenza fra i vettori d'onda $\mathbf k_s-\mathbf k_i$ deve coincidere con un vettore del reticolo reciproco,

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

che, con $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$, si riduce a

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

cioè la **legge di Bragg** $\lambda = 2d\sin\theta$. Geometricamente questa è la costruzione della **sfera di Ewald**: una riflessione è eccitata quando il suo punto del reticolo reciproco giace sulla sfera di raggio $1/\lambda$. (Qui $\mathbf g$ è in unità di $1/d$, quindi $\mathbf Q = 2\pi\mathbf g$.)

---

## Convenzione di fase {#phase-convention}

ReciPro costruisce i fattori di struttura con la convenzione di fase cristallografica

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

cioè con un segno **meno** nell'esponente. Questa scelta fissa il segno della parte immaginaria del fattore di struttura (`F_inv` nella tabella delle riflessioni) e la relazione tra le coppie di Friedel una volta attivata la dispersione anomala (vedi [Fattore di struttura](structure-factor.md)).

---

## Diffusione cinematica vs dinamica

Questa appendice tratta la **diffusione singola (cinematica)**: il fascio incidente viene diffuso una sola volta, e l'ampiezza diffratta è proporzionale al fattore di struttura. Questo vale quando la diffusione multipla è debole — raggi X e neutroni in polveri, cristalli imperfetti e campioni sottili, ed elettroni in campioni *molto sottili*. (Anche i raggi X diventano dinamici in un cristallo grande e quasi perfetto, dove l'estinzione primaria indebolisce le riflessioni più intense.)

Gli elettroni, in tutti i cristalli tranne i più sottili, vengono diffusi molte volte prima di uscire. L'intensità viene ridistribuita tra le riflessioni, $\lvert F\rvert^2$ non fornisce più l'intensità misurata, ed è necessaria la teoria **dinamica** dell'[Appendice A3](../a3-bloch-wave/index.md). I fattori di diffusione e i fattori di struttura descritti qui si usano in entrambi i casi.

Anche nel limite cinematico l'ampiezza diffratta non è il solo fattore di struttura: sommando l'onda diffusa attraverso una lastra di spessore $t$ si ottiene

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

dove $S_{\mathbf g}$ è l'**errore di eccitazione** — la distanza del punto del reticolo reciproco dalla sfera di Ewald. A spessore fissato l'intensità è massima per $S_{\mathbf g}=0$. Per un errore di eccitazione non nullo oscilla al variare dello spessore, dando origine alle frange di spessore.

---

## Le tre sonde a colpo d'occhio

| | Raggi X | Elettrone | Neutrone |
|---|---|---|---|
| Interagisce con | densità elettronica $\rho_e$ | potenziale elettrostatico $V$ | nuclei (e spin spaiati) |
| Intensità dell'interazione | debole | forte | molto debole |
| Penetrazione tipica | µm – mm | nm – µm | mm – cm |
| Diffusione singola valida? | quasi sempre | solo film sottili | quasi sempre |
| Sensibilità agli atomi leggeri | scarsa ($\propto Z$) | moderata | spesso eccellente |

---

## Vedi anche

- [3. Interazione del fascio](../../3-beam-interaction.md) — la GUI che questa appendice spiega.
- [Fattori di diffusione atomici](scattering-factor.md) · [Fattore di struttura](structure-factor.md) · [Attenuazione e trasporto](attenuation-transport.md) · [Fluorescenza](fluorescence.md)
- [Appendice A1. Sistemi di coordinate](../a1-coordinate-system/1-orientation.md)
- [Appendice A3. Diffrazione dinamica (metodo delle onde di Bloch)](../a3-bloch-wave/index.md) — la teoria della diffusione multipla che usa questi fattori di diffusione.
