# Interazione del fascio

L'**Interazione del fascio** calcola come il cristallo selezionato interagisce con un fascio incidente di **raggi X, elettroni o neutroni**: le riflessioni permesse e i loro fattori di struttura, l'attenuazione e il trasporto del fascio, i fattori di diffusione atomici di ciascun elemento e (per i raggi X) le righe di fluorescenza caratteristiche.

![Interazione del fascio](../assets/cap-it-auto/FormBeamInteraction.png)

Seleziona il fascio incidente in cima alla finestra e leggi i risultati nelle schede **Riflessioni**, **Attenuazioni & trasporto**, **Fattori di diffusione** e **Fluorescenza**. Usa le schede **X-ray / Electron / Neutron** delle figure seguenti per vedere la finestra con ciascun fascio.

!!! tip "Background di fisica dello stato solido (Appendice A2)"
    Il significato delle grandezze di ciascuna scheda e il modo in cui sono calcolate sono spiegati nell'**[Appendice A2. Interazione del fascio (background di fisica dello stato solido)](appendix/a2-beam-interaction/index.md)**.

!!! note "Dati sui raggi X e libreria xraylib inclusa"
    La dispersione anomala $f'/f''$, i salti dei bordi di assorbimento, le rese di fluorescenza, $F(q)+S(q)$ e la scomposizione foto / Rayleigh / Compton dell'attenuazione massica sono valutati con la libreria inclusa **[xraylib](https://github.com/tschoonj/xraylib)**. Se xraylib non è disponibile, ReciPro usa le sue tabelle interne (attenuazione dovuta al solo fotoassorbimento, solo energie delle righe caratteristiche). I valori non disponibili mostrano **N/A** o restano vuoti, e la riga **fonte** di ogni tabella indica quali dati sono stati utilizzati.

---

## Scorciatoie da tastiera e mouse

Questa finestra non ha combinazioni di tasti speciali. <kbd>F1</kbd> apre questa pagina del manuale.

→ Vedi **[21. Scorciatoie da tastiera e mouse](21-shortcuts.md)** per tutte le finestre a colpo d'occhio.

---

## Fascio e lunghezza d'onda

![Wave Length Control](../assets/cap-it-auto/FormBeamInteraction.waveLengthControl.png)

- **Raggi X / Elettroni / Neutroni** : il tipo di fascio incidente.
- Per i **Raggi X**, la scelta dell'**Elemento** (materiale dell'anodo) e della riga caratteristica (Kα, ecc.) imposta la lunghezza d'onda di quella riga.
- **Energia** (keV per raggi X ed elettroni, meV per neutroni) e **Lungh. d'onda** (Å o nm) sono collegate; modificando l'una si aggiorna l'altra.
- **Unit (Å / nm)** cambia l'unità di lunghezza usata per le distanze interplanari e per grandezze simili.
- Cambiando il fascio si ripristinano le impostazioni usate l'ultima volta con quel fascio. Le impostazioni iniziali sono Cu Kα per i raggi X, 200 keV per gli elettroni e 25,3 meV (neutroni termici). Non vengono mantenute dopo la chiusura di ReciPro.

Le schede disponibili e il loro contenuto dipendono dal fascio:

| Fascio | Riflessioni | Attenuazioni & trasporto | Fattori di diffusione | Fluorescenza |
|------|------|------|------|------|
| **Raggi X** | fattori di struttura incl. dispersione anomala | µ/ρ, µ, trasmissione + bordi di assorbimento (vs energia) | $f(s)$ (Waasmaier–Kirfel o Temari) o $F(q)+S(q)$ | righe caratteristiche + barre EDX |
| **Elettroni** | fattori di struttura elettronici | σ, MFP, \|dE/ds\|, IMFP, range (vs energia) | Peng / Kirkland / 8-Gaussians / Temari | — (nascosta) |
| **Neutroni** | fattori di struttura nucleari | lunghezze di diffusione e sezioni d'urto (nessuna curva in energia) | lunghezze di diffusione (nessuna dipendenza da *s*) | — (nascosta) |

---

## Scheda Riflessioni {#reflections-tab}

Elenca le riflessioni del cristallo con il **fattore di struttura** e l'intensità di diffrazione di ciascuna. Per i raggi X il fattore di struttura include i termini di **dispersione anomala** $f'/f''$ all'energia corrente. Anche in assenza di dispersione anomala, le differenze di fase dovute alle posizioni atomiche possono dare una parte immaginaria (`F_inv`) diversa da zero.

=== "X-ray"
    ![Riflessioni — X-ray](../assets/cap-it-auto/FormBeamInteraction-xray-reflections.png)

=== "Electron"
    ![Riflessioni — electron](../assets/cap-it-auto/FormBeamInteraction-electron-reflections.png)

=== "Neutron"
    ![Riflessioni — neutron](../assets/cap-it-auto/FormBeamInteraction-neutron-reflections.png)

**Opzioni**

- **Intensità di diffrazione da polveri (ottica Bragg-Brentano)** : calcola l'intensità relativa come intensità di diffrazione da polveri (Bragg–Brentano), $I \propto m\,\lvert F\rvert^2 / V^2 \times L$, dove $m$ è la molteplicità, $V$ il volume della cella e $L = (1+\cos^2 2\theta)/(\sin 2\theta\,\sin\theta)$ (fattore di Lorentz–polarizzazione) per i raggi X oppure $L = 1/(\sin 2\theta\,\sin\theta)$ (solo fattore di Lorentz) per elettroni e neutroni. Le riflessioni che il fascio non può raggiungere (d < λ/2, 2θ mostrato come ∞) hanno intensità 0. Attivandola si attivano e si bloccano anche le due opzioni seguenti. Quando è disattivata, viene mostrato $\lvert F\rvert^2$.
- **Nascondi piani equivalenti** (attiva per impostazione predefinita) : raggruppa i piani cristallograficamente equivalenti in un'unica voce. La colonna **Molt.** è mostrata solo mentre questa opzione è attiva.
- **Nascondi piani proibiti** (attiva per impostazione predefinita) : esclude i piani sistematicamente estinti per le regole di estinzione.
- **Soglia distanza interplanare >** (predefinito 1 Å) : esclude le riflessioni con una distanza interplanare minore (l'unità di lunghezza segue la selezione di **Unit**). Il valore minimo accettato è (a + b + c)/20 della cella corrente.

| Colonna | Significato |
|------|------|
| **h, k, l** | indici di Miller |
| **Molt.** | molteplicità (numero di piani simmetricamente equivalenti) |
| **d (Å)** | distanza interplanare |
| **q (2π/d)** | modulo del vettore di diffusione |
| **2θ (°)** | angolo di diffrazione per la lunghezza d'onda selezionata |
| **F_real** | parte reale del fattore di struttura |
| **F_inv** | parte immaginaria del fattore di struttura |
| **\|F\|** | ampiezza del fattore di struttura ($= \sqrt{F_\text{real}^2 + F_\text{inv}^2}$) |
| **F^2** | intensità del fattore di struttura ($\lvert F\rvert^2$) |
| **Int. rel. (%)** | intensità relativa, con la riflessione più forte posta a 100 |
| **Condizione** | condizioni di riflessione non soddisfatte dalla riflessione considerata (mostrata solo quando *Nascondi piani proibiti* è disattivata) |
| **i** | l'indice di Miller–Bravais ridondante $i=-(h+k)$ (mostrato solo quando nella finestra principale è attiva **Opzioni ▸ Usa indici di Miller-Bravais (hkil)** e il cristallo è esagonale, oppure trigonale in assi esagonali) |

**Grafico dei picchi di diffrazione.** Sotto la tabella le stesse riflessioni sono disegnate come pattern a barre, con i picchi più forti etichettati dai loro *hkl*.

- L'asse orizzontale può essere **2θ** (angolo di diffusione in gradi), **d** (distanza tra i piani reticolari) o **Q** ($= 4\pi\sin\theta/\lambda$, il modulo del vettore di diffusione).
- **Log I** commuta l'asse delle intensità tra lineare e logaritmico; la scala logaritmica rivela i picchi deboli.
- I campi **Intervallo** impostano l'intervallo orizzontale e di intensità rappresentato.

---

## Scheda Attenuazioni & trasporto

Quanto a fondo il fascio penetra nel materiale e come perde energia. Per le definizioni e le formule, vedi [Appendice A2. Attenuazione e trasporto](appendix/a2-beam-interaction/attenuation-transport.md).

=== "X-ray"
    ![Attenuazioni & trasporto — X-ray](../assets/cap-it-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Attenuazioni & trasporto — electron](../assets/cap-it-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Attenuazioni & trasporto — neutron](../assets/cap-it-auto/FormBeamInteraction-neutron-attenuations.png)

### X-ray

I pulsanti di opzione scelgono la grandezza rappresentata in funzione dell'energia dei fotoni (1–60 keV). La linea verticale indica l'energia corrente; se è fuori da questo intervallo, il titolo del grafico lo indica, ad es. *(0,5 keV attuali fuori intervallo)*.

- **µ/ρ** : il coefficiente di attenuazione **massico** (cm²/g), mostrato come valore **total** insieme alle sue componenti **photo**, **Rayleigh** e **Compton**.
- **µ** : il coefficiente di attenuazione **lineare** $\mu = (\mu/\rho)\cdot\rho$ (cm⁻¹). L'intensità trasmessa segue $I = I_0\,e^{-\mu t}$.
- **T %** : la **trasmissione** $T = e^{-\mu t}$ in percentuale per lo spessore del campione **t** impostato nel campo **Spessore t** (µm, predefinito 100 µm); usala per valutare uno spessore di campione sensato.

La tabella scalare a sinistra elenca, all'energia corrente: **µ/ρ (totale)**, **µ (lineare)**, **Lunghezza di attenuazione** ($1/\mu$), **HVL** (strato di dimezzamento, $\ln 2/\mu$), **Trasmissione** allo spessore *t*, **µ_en/ρ** (coefficiente di assorbimento di energia massico), **δ** e **β** dell'indice di rifrazione complesso ($n = 1-\delta+i\beta$), l'angolo **θc (critico)** per la riflessione esterna totale e la **SLD raggi X (Re)** (densità di lunghezza di diffusione). La tabella inferiore elenca le energie dei **bordi** di assorbimento **K** e **L3** e i loro rapporti di **Salto** per ciascun elemento.

### Electron

I pulsanti di opzione scelgono la grandezza rappresentata in funzione dell'energia del fascio (1–50 keV; la vista iniziale mostra 0–20 keV). Un'energia fuori da questo intervallo è segnalata nel titolo del grafico, ad es. *(200 keV attuali fuori intervallo)*.

- **Tutti (normalizzati)** : sovrappone la sezione d'urto elastica, il libero cammino medio elastico e il potere frenante, ciascuno riscalato al proprio massimo.
- **σ elastica (nm²)** : sezione d'urto di diffusione elastica — quanto è probabile che un singolo atomo diffonda elasticamente l'elettrone.
- **MFP elastico (nm)** : libero cammino medio elastico — la distanza media tra eventi di diffusione elastica.
- **|dE/ds| (keV/nm)** : modulo del potere frenante — l'energia persa per nanometro di percorso.
- **IMFP (nm)** : libero cammino medio anelastico — la distanza media tra eventi di diffusione anelastica.
- **Percorso CSDA (µm)** : lunghezza del cammino fino a 0,2 keV nell'approssimazione del rallentamento continuo.

La tabella scalare elenca questi valori all'energia corrente, insieme alla lunghezza d'onda **λ (elettrone)**, all'energia di plasma **E di plasma** e all'energia media di eccitazione **J**, al valore medio di **Z, A** e al **percorso** di Kanaya–Okayama (una stima della profondità di penetrazione). La tabella per elemento fornisce per ciascun elemento la frazione atomica e la sezione d'urto elastica σ. Le sezioni d'urto elastiche usano i dati **NIST Mott** (50 eV–36 keV) e ricorrono a **screened Rutherford** sopra i 36 keV.

### Neutron

Per i neutroni questa scheda mostra solo tabelle. La tabella scalare elenca la lunghezza di diffusione coerente media **b̄ (coerente)**, la **SLD coerente**, le sezioni d'urto medie coerente / incoerente / di assorbimento / totale (**σ̄_coh**, **σ̄_incoh**, **σ̄_abs**, **σ̄_total**), la sezione d'urto totale macroscopica **Σ_total (macro)** e la corrispondente **Lungh. di attenuazione (1/Σ)**. La sezione d'urto di assorbimento è valutata con la legge 1/v alla lunghezza d'onda corrente. Un asterisco la contrassegna se il campione contiene Cd, Sm, Eu o Gd, per i quali l'assorbimento risonante può rendere poco affidabile questa approssimazione. La tabella per elemento elenca **b_coh**, **σ_coh** e la frazione atomica.

---

## Scheda Fattori di diffusione {#scattering-factors-tab}

Il fattore di diffusione atomico di ciascun elemento costituente, rappresentato in funzione di $s = \sin\theta/\lambda$ (Å⁻¹) con il proprio colore. Trascina la **linea verticale del cursore** per leggere nella tabella a sinistra i valori di ogni elemento in quella posizione.

=== "X-ray"
    ![Fattori di diffusione — X-ray](../assets/cap-it-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Fattori di diffusione — electron](../assets/cap-it-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Fattori di diffusione — neutron](../assets/cap-it-auto/FormBeamInteraction-neutron-scattering.png)

- La modalità **Raggi X** offre due modalità di **Modello**: **f(s)**, il fattore di diffusione atomico convenzionale per raggi X (in unità elettroniche), e **F(q)+S(q)**, il fattore di forma **coerente** di Rayleigh $F(q)$ insieme alla funzione di diffusione **incoerente** di Compton $S(q)$ (da xraylib). Per **f(s)** la sorgente può essere **Waasmaier–Kirfel** (predefinita; atomi neutri Z = 1–98 e alcuni ioni) oppure **Temari**. La tabella elenca inoltre la sorgente di f(s) (colonna **modello**) e i termini di dispersione anomala **f'(E)** e **f''(E)** all'energia corrente.
- La modalità **Elettroni** offre quattro sorgenti: **Peng**, **Kirkland**, **8-Gaussians** e **Temari**. La tabella mostra $f_e(s)$ (nm) e quale **modello** lo ha prodotto. Solo **Peng** ha parametri per gli ioni. Per le differenze tra i modelli, vedi [Appendice A2. Fattori di diffusione atomici](appendix/a2-beam-interaction/scattering-factor.md).
- In modalità **Neutroni** le lunghezze di diffusione non dipendono da $s$, quindi non viene disegnata alcuna curva; la tabella elenca per ciascun elemento la lunghezza di diffusione coerente **b_coh** e le sue sezioni d'urto coerente / incoerente.
- **Temari** è una tabella calcolata con un campo autoconsistente di Dirac completo (Temari dataset-factors v2.0.0, CC-BY-4.0). Copre **solo atomi neutri Z = 1–86**.
- Se la sorgente scelta non ha dati per un elemento o uno ione, la curva è omessa e la cella della tabella resta vuota.
- **Spostamento (B)** moltiplica ciascun fattore per lo smorzamento termico $e^{-B s^2}$ usando il parametro di spostamento isotropo di ciascun atomo.

---

## Scheda Fluorescenza {#fluorescence-tab}

L'emissione di **fluorescenza** caratteristica del campione (solo per un fascio di raggi X).

![Fluorescenza (X-ray)](../assets/cap-it-auto/FormBeamInteraction-xray-fluorescence.png)

Il grafico **Righe di emissione EDX (elenco di riferimento; eccitazione non considerata)** disegna le righe caratteristiche (Kα1, Kα2, Kβ1, Lα1, Lα2, Lβ1) di ogni elemento come barre alle loro energie fotoniche, con l'altezza proporzionale a frazione atomica × rapporto di diramazione radiativa × resa di fluorescenza. La sezione d'urto di eccitazione e l'efficienza del rivelatore non sono modellate, quindi la riga più intensa nel grafico può non esserlo nello spettro misurato.

La tabella inferiore elenca, per riga, l'elemento, il nome della riga, l'energia **E keV**, l'intensità relativa **I rel.** (la quota di questa riga tra le transizioni radiative che riempiono una lacuna nel suo guscio, %) e la resa di fluorescenza **ω**. La tabella scalare riporta la resa di fluorescenza **ω_K** del guscio K di ciascun elemento, la **riga più intensa (eccit. ignorata)** e la **fonte** dei valori: *xraylib (E, I, ω)* quando provengono tutti da xraylib, oppure *internal (E only)* per le energie delle righe della tabella interna.

---

## Copia negli appunti

Nella scheda **Riflessioni** usa **Copia**. Nelle altre schede fai clic con il pulsante destro sulla tabella e scegli **Copia tabella**. La tabella viene copiata come testo da incollare in un foglio di calcolo.

---

## Vedi anche

- [Database dei cristalli](1-crystal-database.md)
- [Simulatore di diffrazione](7-diffraction-simulator/index.md)
- [Appendice A2. Interazione del fascio (background di fisica dello stato solido)](appendix/a2-beam-interaction/index.md)
