# Calcolo CBED

La CBED (diffrazione elettronica a fascio convergente) tratta ogni punto all'interno dell'apertura di formazione della sonda (del condensatore) come un'**onda piana incidente parziale**, esegue il [calcolo dinamico](calculation.md) per ciascuna direzione di incidenza e dispone le intensità ottenute nelle posizioni corrispondenti dei dischi di diffrazione.

---

## Rappresentazione del fascio convergente

Sulla superficie di ingresso, la sonda convergente può essere scritta come somma di onde piane utilizzando la posizione della sonda $\mathbf R_0$, la fase della lente $\chi(\mathbf K)$ e la funzione di apertura $A(\mathbf K)$:

$$\psi_{\mathrm{in}}(\mathbf R,0)=\sum_{\mathbf K\in\mathrm{aperture}} A(\mathbf K)\,
\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)\,
\exp[-i\chi(\mathbf K)]\,
\exp(2\pi i\,\mathbf K\cdot\mathbf R)$$

Qui $\mathbf K$ è la componente del vettore d'onda incidente parallela alla superficie del campione. Per un'apertura di formazione della sonda circolare ideale con semiangolo di convergenza $\alpha$ e lunghezza d'onda dell'elettrone $\lambda$,

$$A(\mathbf K)=
\begin{cases}
1 & (|\mathbf K|\leq \sin\alpha/\lambda)\\
0 & (|\mathbf K|> \sin\alpha/\lambda)
\end{cases}$$

Una fase della lente rappresentativa, con defocalizzazione $\Delta f$ e aberrazione sferica $C_s$, è

$$\chi(\mathbf K)=\pi\lambda|\mathbf K|^2\Delta f+\frac{\pi}{2}C_s\lambda^3|\mathbf K|^4+\cdots$$

Di queste, la simulazione CBED di ReciPro usa solo il semiangolo di convergenza; le aberrazioni non sono incluse.

---

## Calcolo dinamico per ciascuna direzione

Ogni $\mathbf K$ all'interno dell'apertura viene trattato come un fascio incidente parallelo:

1. Determinare il vettore d'onda di riferimento rifratto $\mathbf k_0(\mathbf K)$ a partire da $\mathbf K$ e dalla normale alla superficie del campione.
2. Selezionare i fasci riflessi mediante la grandezza di ordinamento $R_{\mathbf g}=|\mathbf g|Q_{\mathbf g}^2$.
3. Costruire la matrice di struttura $\mathbf A$ e calcolare i coefficienti di trasmissione $T_{\mathbf g}(t;\mathbf K)$ allo spessore $t$.

---

## Composizione dei dischi di diffrazione

Inserendo le onde in uscita di tutte le direzioni $\mathbf K$ nel piano di diffrazione si ottiene l'intensità all'interno del disco trasmesso e dei dischi diffratti. Se $\mathbf Q$ è la coordinata del piano di diffrazione, la CBED mediata sulla posizione o le condizioni di bassa coerenza possono essere approssimate come somma di intensità incoerente:

$$I_{\mathrm{CBED}}(\mathbf Q)=
\sum_{\mathbf K\in\mathrm{aperture}}
\left|\psi_{\mathbf K}(\mathbf Q,t)\right|^2$$

Anche ReciPro somma le intensità dove i dischi si sovrappongono; l'interferenza tra i dischi non viene calcolata. In modalità LACBED restituisce solo il disco trasmesso (000) ed esclude i contributi dei dischi vicini che vi si sovrappongono.

---

## Che cosa mostra la CBED

- Una variazione dello spessore modifica le oscillazioni interne ai dischi, le linee HOLZ e le frange di Kossel–Möllenstedt.
- Una variazione dell'orientazione di incidenza modifica quali riflessioni vengono fortemente eccitate.
- Un aumento dell'angolo di convergenza allarga i dischi e può rivelare sovrapposizioni e informazioni provenienti dalle zone di Laue di ordine superiore.

---

## Parametri pratici

- **Numero di fasci**: Condizioni di forte asse di zona e i dettagli delle linee HOLZ richiedono molti fasci riflessi. Verificare come cambia l'interno dei dischi all'aumentare del numero massimo di onde di Bloch.
- **Campionamento angolare**: Se il campionamento di $\mathbf K$ all'interno dell'apertura è troppo grossolano, l'intensità dei dischi diventa granulosa. Angoli di convergenza maggiori richiedono un campionamento più fine.

## Vedi anche

- [Calcolo dinamico (nucleo comune)](calculation.md)
- [Appendice A3. Diffrazione dinamica con il metodo delle onde di Bloch](index.md)
- [7.3. Simulazione CBED](../../7-diffraction-simulator/3-cbed-simulation.md)
