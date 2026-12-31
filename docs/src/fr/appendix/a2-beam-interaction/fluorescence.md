# Fluorescence

Lorsque la **photoabsorption** des rayons X éjecte un électron d'une couche interne (voir [atténuation & transport](attenuation-transport.md)), elle laisse une lacune. Lorsqu'un électron externe la comble, l'atome émet soit un **photon X caractéristique** (fluorescence), soit un second électron (le processus **Auger**). L'onglet **Fluorescence** affiche les énergies et les intensités relatives approximatives des rayons X caractéristiques (faisceau de rayons X uniquement).

![Fluorescence (X-ray)](../../../assets/cap-fr-auto/FormBeamInteraction-xray-fluorescence.png)

---

## Raies caractéristiques

L'énergie du photon émis est la **différence de deux énergies de liaison**,

$$E_\gamma = E_B(\text{inner shell}) - E_B(\text{outer shell}),$$

et elle est donc caractéristique de l'élément :

- **Raies K** : lacune dans la couche $K$ comblée depuis $L$ ($K\alpha$) ou $M$ ($K\beta$).
- **Raies L** : lacune dans la couche $L$ comblée depuis $M$/$N$ ($L\alpha$, $L\beta$, …).

Les règles de sélection déterminent quelles transitions sont permises dans l'approximation dipolaire électrique (des raies interdites, multipolaires et satellites plus faibles existent néanmoins). Les énergies des raies suivent la **loi de Moseley** ; dans l'approximation hydrogénoïde écrantée,

$$E_{n_2\to n_1} \approx R_\infty hc\,(Z-\sigma)^2\left(\frac{1}{n_1^2} - \frac{1}{n_2^2}\right), \qquad \text{so}\qquad \sqrt{E} \propto (Z-\sigma),$$

avec $\sigma$ une constante d'écran. Pour $K\alpha$ ($n_2{=}2\to n_1{=}1$, $\sigma\approx1$) ceci se réduit à $E_{K\alpha}\approx R_\infty hc\,(Z-1)^2\left(1-\tfrac14\right)$. L'énergie croît avec $Z$ et ne dépend que faiblement de l'état chimique, ce qui en fait la base de l'identification élémentaire (EDX/WDX).

---

## Rendement de fluorescence

La compétition entre la relaxation radiative et la relaxation Auger est décrite par le **rendement de fluorescence**

$$\omega = \frac{\Gamma_r}{\Gamma_r + \Gamma_a},$$

la probabilité qu'une lacune se désexcite en émettant un rayon X caractéristique ($\Gamma_r$, $\Gamma_a$ sont respectivement le taux radiatif et le taux Auger).

- Pour les **éléments légers**, le canal Auger domine, de sorte que $\omega_K$ est petit (bien en dessous de 1 % pour C, N, O), ce qui les rend difficiles à détecter par EDX.
- Pour les **éléments lourds**, le canal radiatif domine et $\omega_K$ s'approche de 1.

Le reste est le **rendement Auger** $a = 1-\omega$, la probabilité d'émettre un électron Auger. Au sein du canal radiatif, la part d'une raie particulière $\ell$ (par exemple $K\alpha_1$ ou $K\beta_1$) est son **rapport de branchement**

$$p_{\ell\mid X} = \frac{\Gamma_\ell}{\sum_{\ell'\in X}\Gamma_{\ell'}}.$$

ReciPro indique $\omega_K$ pour chaque élément ainsi que la raie la plus intense. La liste ne tient pas compte de la section efficace d'ionisation de chaque couche ; cette raie n'est donc pas forcément la plus forte d'un spectre mesuré.

---

## Ce que l'aperçu modélise et ne modélise pas

Le tracé des **raies d'émission EDX** dessine chaque raie caractéristique comme un bâton à son énergie de photon, avec une hauteur proportionnelle à

$$\text{(atomic fraction)} \times \text{(radiative rate)} \times \omega.$$

Cet aperçu **qualitatif** sert à identifier les raies et à comparer les positions des pics, et non à déterminer quantitativement la composition. Il omet les facteurs qu'exige la quantification :

- si l'énergie incidente est réellement **au-dessus du seuil d'absorption** nécessaire pour créer la lacune — une raie est tracée même si elle ne peut pas être excitée à l'énergie courante ;
- la **section efficace d'excitation** (l'efficacité avec laquelle le faisceau incident crée la lacune à l'énergie choisie) ;
- l'**auto-absorption** des photons émis au sein de l'échantillon (effets de matrice) ;
- l'**efficacité du détecteur** et sa résolution.

---

## De l'aperçu à la quantification

L'analyse quantitative en EDX et en fluorescence X (XRF) requiert les sections efficaces d'excitation, la réponse du détecteur et des corrections de l'absorption et de la fluorescence secondaire dans l'échantillon. En EDX sous excitation électronique, la **correction ZAF** tient compte des effets du numéro atomique ($Z$), de l'absorption ($A$) et de la **fluorescence** secondaire ($F$). Les principaux facteurs qui déterminent l'intensité mesurée de la raie $\ell$ de l'élément $i$ interviennent comme suit.

$$I_\ell \;\propto\; C_i\,\Phi_0\,\sigma_{\text{ion},X,i}(E_0)\,\omega_{X,i}\,p_{\ell\mid X}\,\epsilon(E_\ell)\,A_\text{matrix}(E_0,E_\ell),$$

avec $C_i$ la concentration, $\Phi_0$ le flux incident, $\sigma_\text{ion}$ la section efficace d'ionisation, $\omega$ le rendement de fluorescence, $p_{\ell\mid X}$ le rapport de branchement, $\epsilon$ l'efficacité du détecteur et $A_\text{matrix}$ la correction d'absorption / de fluorescence secondaire. L'aperçu de ReciPro n'utilise que la partie $C_i\,p_{\ell\mid X}\,\omega$.

---

## Voir aussi

- [Atténuation & transport](attenuation-transport.md) — la photoabsorption, le seuil qui crée la lacune.
- [Facteurs de diffusion atomique](scattering-factor.md) — les mêmes électrons liés, vus dans la diffusion.
- [3. Interaction du faisceau → onglet Fluorescence](../../3-beam-interaction.md#fluorescence-tab)
