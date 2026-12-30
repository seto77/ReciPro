# Attenuazione e trasporto

Questa pagina riguarda ciò che accade al fascio **nel suo insieme** mentre attraversa il solido — quanto rapidamente viene attenuato, quanto in profondità penetra e (per gli elettroni) come viene rallentato.

=== "X-ray"
    ![Attenuazioni & trasporto — X-ray](../../../assets/cap-it-auto/FormBeamInteraction-xray-attenuations.png)

=== "Electron"
    ![Attenuazioni & trasporto — electron](../../../assets/cap-it-auto/FormBeamInteraction-electron-attenuations.png)

=== "Neutron"
    ![Attenuazioni & trasporto — neutron](../../../assets/cap-it-auto/FormBeamInteraction-neutron-attenuations.png)

---

## Raggi X — assorbimento e rifrazione

### Attenuazione di Beer–Lambert

Un fascio di raggi X monocromatico viene rimosso esponenzialmente con la lunghezza del cammino:

$$I(t) = I_0\, e^{-\mu t}, \qquad \mu = \rho\,(\mu/\rho).$$

- $\mu/\rho$ : il **coefficiente di attenuazione di massa** (cm²/g) — la grandezza tabulata, indipendente dalla densità.
- $\mu$ : il **coefficiente di attenuazione lineare** (cm⁻¹) alla densità effettiva $\rho$ del materiale.
- $1/\mu$ : la **lunghezza di attenuazione** (l'intensità scende a $1/e$).
- $\text{HVL} = \ln 2/\mu$ : lo **spessore emivalente**.
- $T = e^{-\mu t}$ : la trasmissione per un campione di spessore $t$.

### Da cosa è composto $\mu/\rho$

L'attenuazione di massa totale è la somma di tre processi, rappresentati separatamente nella scheda:

$$\left(\frac{\mu}{\rho}\right)_\text{total} = \left(\frac{\tau}{\rho}\right)_\text{photo} + \left(\frac{\mu}{\rho}\right)_\text{Rayleigh} + \left(\frac{\mu}{\rho}\right)_\text{Compton}.$$

Per un composto il coefficiente di attenuazione massico è la somma dei valori dei singoli elementi ponderati per le rispettive frazioni in massa. Il coefficiente di attenuazione lineare è la somma delle sezioni d'urto atomiche ponderate per le corrispondenti densità numeriche.

$$\left(\frac{\mu}{\rho}\right)_\text{mix} = \sum_i w_i\left(\frac{\mu}{\rho}\right)_i, \qquad \mu = \sum_i n_i\,\sigma_i,$$

con $w_i$ le frazioni in massa e $n_i$ le densità numeriche. Le tre componenti sono:

- **Fotoassorbimento** $\tau$ — un fotone viene assorbito ed espelle un elettrone legato. Domina alle basse energie, decrescendo all'incirca come $\tau/\rho \propto Z^{3\!-\!4}/E^{3}$ tra le soglie. L'espulsione di un elettrone di guscio interno può dare origine alla [fluorescenza](fluorescence.md).
- **Diffusione Rayleigh (coerente)** — diffusione elastica sugli elettroni legati, legata al fattore di forma coerente $F(q)$.
- **Diffusione Compton (incoerente)** — diffusione anelastica sugli elettroni debolmente legati, legata alla funzione incoerente $S(q)$; la sua quota dell'attenuazione cresce con l'energia dei fotoni. Il fotone diffuso subisce uno spostamento in lunghezza d'onda pari a

$$\Delta\lambda = \lambda' - \lambda = \frac{h}{m_e c}\,(1-\cos\varphi).$$

Le **soglie di assorbimento** sono i ripidi aumenti di $\tau$ quando l'energia del fotone supera l'energia di legame di un guscio ($K$, $L_3$, …). Il **rapporto di salto** è il fattore di cui $\mu/\rho$ aumenta attraverso la soglia. Il **coefficiente di assorbimento di energia di massa** $\mu_\text{en}/\rho$ è la parte di $\mu/\rho$ che deposita energia localmente (escludendo l'energia trasportata via dai fotoni diffusi e di fluorescenza).

### Rifrazione, angolo critico e SLD

L'indice di rifrazione dei raggi X di un solido è **leggermente minore di 1**, scritto come

$$n = 1 - \delta + i\beta, \qquad \beta = \frac{\mu_\text{abs}\lambda}{4\pi} = \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,f''_i, \qquad \delta \simeq \frac{r_e\lambda^2}{2\pi}\sum_i n_i\,(Z_i+f'_i),$$

dove $n_i$ è la densità numerica dell'elemento $i$ e $r_e$ il raggio classico dell'elettrone. $\mu_\text{abs}$ è la parte assorbitiva dell'attenuazione (legata a $f''$); non deve necessariamente essere uguale al $\mu$ totale visto sopra, che contiene anche la diffusione Rayleigh e Compton. Per $\delta>0$ i raggi X subiscono una **riflessione esterna totale** al di sotto di un piccolo **angolo critico** radente $\alpha_c$:

$$\alpha_c \simeq \sqrt{2\delta}.$$

L'assorbimento riduce la riflettività al di sotto di 1. Appena sopra una soglia di assorbimento $\delta$ può diventare negativo; in tal caso non esiste un angolo critico e ReciPro non ne riporta alcuno. La parte reale della **densità di lunghezza di diffusione**, $\text{SLD} = r_e\sum_i n_i (Z_i + f'_i)$, determina $\delta$ ed è l'analogo per i raggi X della SLD neutronica usata in riflettometria. L'angolo critico $\alpha_c$ è indicato come **θc (critico)** nella tabella della scheda.

---

## Elettroni — diffusione, rallentamento e portata

Un elettrone veloce in un solido sia **diffonde** (cambiando direzione) sia **perde** energia con continuità.

### Diffusione elastica e libero cammino medio

La sezione d'urto elastica $\sigma_\text{el}$ misura quanto facilmente un singolo atomo diffonde elasticamente l'elettrone. ReciPro usa una tabella di sezioni d'urto **NIST Mott** (una soluzione a onde parziali dell'equazione relativistica di Dirac nel potenziale atomico schermato) per **50 eV – 36.4 keV**. Al di fuori di tale intervallo, o per elementi non presenti in tabella, ripiega sull'approssimazione di **Rutherford schermata**. Le due non si raccordano necessariamente in modo perfettamente liscio al confine. La sezione d'urto totale è l'integrale angolare di quella differenziale,

$$\sigma_\text{el} = 2\pi\int_0^\pi \frac{d\sigma}{d\Omega}\,\sin\Theta\,d\Theta, \qquad \frac{d\sigma}{d\Omega} \propto \frac{Z^2}{E^2}\,\frac{1}{\big[\sin^2(\Theta/2)+\eta\big]^2},$$

dove il parametro di schermatura $\eta$ impedisce la divergenza in avanti della sezione d'urto di Rutherford non schermata. Entrambi i metodi trattano l'elettrone in modo relativistico. Dalla sezione d'urto si ricava

$$\Sigma_\text{el} = \sum_i n_i\,\sigma_{\text{el},i}, \qquad \lambda_\text{el} = \frac{1}{\Sigma_\text{el}},$$

forniscono il coefficiente di diffusione macroscopico e il **libero cammino medio elastico** — la distanza media tra gli eventi elastici.

### Potere frenante e perdite anelastiche

L'energia viene persa principalmente per eccitazioni elettroniche (ionizzazione, plasmoni). Il **potere frenante** è definito come grandezza positiva,

$$S(E) = -\frac{dE}{ds} > 0,$$

dove $s$ è la **lunghezza del cammino** lungo la traiettoria, non la variabile di diffusione $\sin\theta/\lambda$. Il grafico del potere frenante riporta questo $S$. Per energie dell'ordine dei keV segue all'incirca la formula di **Bethe**

$$S(E) \;\propto\; \frac{Z\rho}{A}\,\frac{1}{E}\,\ln\!\frac{E}{J},$$

con $J$ l'**energia media di eccitazione** del solido. ReciPro calcola il potere frenante per collisioni degli elettroni con la **formula relativistica di Bethe**, sostituendo $J$ con $J' = J/(1 + kJ/E)$ secondo **Joy–Luo (1989)** ($k = 0.0299\ln Z + 0.7307$, con $E$ e $J$ in keV). Il **libero cammino medio anelastico** (IMFP) è la distanza media tra le collisioni anelastiche; ReciPro lo calcola con la formula predittiva **TPP-2M**,

$$\lambda_\text{in}(E) = \frac{E}{E_p^2\left[\beta_\text{T}\ln(\gamma_\text{T} E) - C/E + D/E^2\right]},$$

con $E$ in eV, $\lambda_\text{in}$ in Å, $E_p$ l'**energia del plasmone** e i parametri $\beta_\text{T},\gamma_\text{T},C,D$ costruiti a partire da $E_p$, dalla densità, dal gap di banda e dal numero di elettroni di valenza.

### Due tipi di portata

- **Percorso CSDA** — la lunghezza totale del cammino percorso dall'elettrone durante il rallentamento, ottenuta integrando il reciproco del potere frenante rispetto all'energia (approssimazione del rallentamento continuo):

$$R_\text{CSDA} = \int_{E_\text{cut}}^{E_0} \frac{dE}{S(E)}.$$

(Al di sotto del valore di taglio a bassa energia $E_\text{cut}$, la formula di Bethe riportata sopra non vale più.)

- **Portata di Kanaya–Okayama** — una stima empirica della **profondità di penetrazione** (non della lunghezza del cammino) che tiene conto dei cambi di direzione dovuti alla diffusione:

$$R_\text{KO}\,[\mu\text{m}] = 0.0276\,\frac{A\,E_0^{1.67}}{\rho\,Z^{0.89}}, \qquad (E_0\ \text{in keV}).$$

---

## Neutroni — sezione d'urto macroscopica e la legge 1/v

Per i neutroni ReciPro calcola l'attenuazione dalle **sezioni d'urto nucleari** degli elementi con composizione isotopica naturale e non la traccia in funzione dell'energia. L'attenuazione del fascio dipende dalla sezione d'urto macroscopica totale, somma dei contributi coerente, incoerente e di assorbimento:

$$\Sigma_\text{total} = \sum_i n_i\,\sigma_{\text{total},i}, \qquad \sigma_\text{total} = \sigma_\text{coh} + \sigma_\text{inc} + \sigma_\text{abs}(\lambda), \qquad T = e^{-\Sigma_\text{total} t},$$

con lunghezza di attenuazione $1/\Sigma_\text{total}$. Per la maggior parte dei nuclidi la sezione d'urto di assorbimento è inversamente proporzionale alla velocità del neutrone $v$ (**legge 1/v**):

$$\sigma_\text{abs}(\lambda) = \sigma_\text{abs}(\lambda_0)\,\frac{\lambda}{\lambda_0}, \qquad \lambda_0 = 1.798\ \text{Å}\ (\text{thermal}, 2200\ \text{m/s}).$$

Alcuni forti assorbitori (Cd, Sm, Eu, Gd) presentano **risonanze** a bassa energia che non seguono la legge 1/v. Se è presente almeno uno di questi elementi, ReciPro contrassegna con un asterisco la sezione d'urto media di assorbimento. La **densità di lunghezza di diffusione** coerente, $\text{SLD} = \sum_i n_i\, b_{\text{coh},i}$, è l'analogo neutronico della SLD dei raggi X vista sopra.

---

## La penetrazione a colpo d'occhio

I tre fasci sondano profondità enormemente diverse:

| Fascio | Campione tipico | Lunghezza di attenuazione tipica o spessore utile del campione | Grandezze rilevanti |
|---|---|---|---|
| Raggi X (≈8 keV) | polvere / monocristallo | 10–100 µm | $\mu = \rho(\mu/\rho)$ |
| Elettrone (≈200 keV) | lamina TEM | 10–100 nm (esempio di spessore adatto per una lamina TEM) | MFP elastico + perdita anelastica |
| Neutrone (termico) | volume, dimensione cm | 1–10 cm | $\Sigma_\text{total}$ |

---

## Vedi anche

- [Fattori di diffusione atomici](scattering-factor.md) — la separazione $F(q)$/$S(q)$ dietro Rayleigh/Compton, e la relazione di Mott–Bethe (un modello diverso dalle sezioni d'urto NIST Mott usate sopra).
- [Fluorescenza](fluorescence.md) — la rilassazione che segue il fotoassorbimento dei raggi X.
- [3. Interazione del fascio](../../3-beam-interaction.md) — la scheda *Attenuazioni & trasporto*.
- [8. Traiettorie elettroniche](../../8-electron-trajectory.md) · [12. Simulazione EBSD](../../12-ebsd-simulation.md) — dove si usano le portate degli elettroni.
