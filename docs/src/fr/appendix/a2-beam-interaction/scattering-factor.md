# Facteurs de diffusion atomique

Le **facteur de diffusion atomique** (ou *facteur de forme*) mesure l'intensité avec laquelle un atome isolé diffuse le faisceau incident en fonction de la variable de diffusion $s=\sin\theta/\lambda$. Les trois rayonnements interagissent avec des parties complètement différentes de l'atome, de sorte que leurs facteurs de diffusion ont des ordres de grandeur, des unités et des dépendances angulaires différents.

=== "X-ray"
    ![Facteurs de diffusion — rayons X](../../../assets/cap-fr-auto/FormBeamInteraction-xray-scattering.png)

=== "Electron"
    ![Facteurs de diffusion — électron](../../../assets/cap-fr-auto/FormBeamInteraction-electron-scattering.png)

=== "Neutron"
    ![Facteurs de diffusion — neutron](../../../assets/cap-fr-auto/FormBeamInteraction-neutron-scattering.png)

---

## Rayons X — diffusion par le nuage électronique

Les rayons X sont diffusés par les **électrons** de l'atome. Un électron libre isolé diffuse avec la section efficace différentielle classique de **Thomson**, fixée par le rayon classique de l'électron $r_e = e^2/(4\pi\varepsilon_0 m_e c^2) \approx 2.82\times10^{-5}\ \text{Å}$ :

$$\left(\frac{d\sigma}{d\Omega}\right)_e = r_e^2\,\frac{1+\cos^2 2\theta}{2}.$$

Les électrons de l'atome sont répartis dans l'espace avec une densité numérique $\rho_e(\mathbf r)$, et le facteur de diffusion atomique est la **transformée de Fourier** de cette densité. La section efficace atomique est alors la section efficace d'un seul électron multipliée par $|f_0|^2$ :

$$f_0(\mathbf Q) = \int \rho_e(\mathbf r)\, e^{\,i\mathbf Q\cdot\mathbf r}\, d^3r ,
\qquad
\left(\frac{d\sigma}{d\Omega}\right)_\text{atom} = r_e^2\,\frac{1+\cos^2 2\theta}{2}\,|f_0(s)|^2 .$$

- Dans la direction vers l'avant ($s\to 0$), tous les électrons diffusent en phase, de sorte que $f_0(0) = Z$, le numéro atomique. Le facteur est exprimé en **unités électroniques** (multiples de l'amplitude de Thomson).
- À mesure que $s$ augmente, la diffusion provenant des différentes parties du nuage se déphase et $f_0(s)$ décroît. La contribution des électrons externes et de valence, diffus, chute rapidement ; les électrons de cœur fortement liés continuent de contribuer jusqu'à des $s$ élevés.

En pratique, $f_0(s)$ est approché par une somme de gaussiennes (la forme analytique de **Waasmaier–Kirfel** qu'utilise ReciPro),

$$f_0(s) = \sum_{i} a_i\, e^{-b_i s^2} + c ,$$

où les coefficients sont tabulés pour $s$ en Å⁻¹, de sorte que chaque $b_i$ a des unités de Å².

### Dispersion anomale (résonante)

L'image de la transformée de Fourier suppose que les électrons diffusent comme s'ils étaient libres. Lorsque l'énergie du photon s'approche d'un **seuil d'absorption**, les électrons liés réagissent de manière résonante et deux termes de correction dépendant de l'énergie apparaissent :

$$f(s,E) = f_0(s) + f'(E) + i\,f''(E) \qquad \text{(textbook, } e^{+i\phi}\ \text{convention).}$$

- $f'(E)$ : correction de dispersion réelle (réduit le nombre effectif d'électrons près d'un seuil).
- $f''(E)$ : partie imaginaire, maximale juste au-dessus d'un seuil.

Les deux sont liés par la causalité (les relations de **Kramers–Kronig**), et le **théorème optique** lie $f''$ à la section efficace de photoabsorption :

$$f'(E) = \frac{2}{\pi}\,\mathcal{P}\!\!\int_0^\infty \frac{E'\,f''(E')}{E^2 - E'^2}\,dE',
\qquad
f''(E) = \frac{\sigma_\text{abs}(E)}{2\,r_e\,\lambda}.$$

Ici, $\sigma_\text{abs}$ est essentiellement la partie **photoabsorption** de l'atténuation, sans les termes de Rayleigh/Compton (voir [Atténuation & transport](attenuation-transport.md)).

ReciPro évalue $f'$ et $f''$ à l'énergie courante à l'aide de la bibliothèque **xraylib** intégrée et les liste dans le tableau avec $f'' > 0$. Sous la convention de phase $\exp(-2\pi i\,\mathbf g\cdot\mathbf r)$ de ReciPro, le facteur complexe qui entre dans le facteur de structure est $f_0 + f' - i f''$ (le $+i f''$ écrit ci-dessus appartient à la convention opposée, $e^{+2\pi i}$). Voir [Facteur de structure](structure-factor.md).

---

## Électrons — diffusion par le potentiel électrostatique

Un électron rapide est diffusé par le **potentiel électrostatique** $V(\mathbf r)$ de l'atome — la combinaison du noyau positif et du nuage électronique négatif. Le facteur de diffusion électronique $f_e$ est la transformée de Fourier de ce potentiel, que l'équation de Poisson relie au facteur de rayons X. Le résultat est la **relation de Mott–Bethe** :

$$f_e(s) = C_\text{MB}\,\frac{Z - f_0(s)}{s^2} \;\;\propto\; \frac{Z - f_X(Q)}{Q^2}.$$

Le préfacteur $C_\text{MB}$ dépend du système d'unités ainsi que de l'emploi de $s$ ou de $Q$. Pour $s$ en Å⁻¹ et $f_e$ en Å,

$$f_e(s)\,[\text{Å}] = \frac{m_e e^2}{8\pi\varepsilon_0 h^2}\,\frac{Z - f_0(s)}{s^2} \simeq 0.023934\,\frac{Z - f_0(s)}{s^2},$$

avec un $\times 0.1$ supplémentaire lorsque ReciPro rapporte $f_e$ en nm, et un facteur relativiste $\gamma$ additionnel (ci-dessous) dans le potentiel dynamique. Pour la diffusion élastique, ReciPro n'évalue pas directement cette relation ; il utilise les formes ajustées de Peng / Kirkland / 8 gaussiennes ci-dessous. Le potentiel d'absorption (TDS) utilise directement la relation à haut $s$ (voir le [potentiel d'absorption dans l'Annexe A3](../a3-bloch-wave/calculation.md)).

Le numérateur $Z - f_0$ est la **différence** entre la charge nucléaire $Z$ et le nuage électronique d'écrantage $f_0$.

- **Ordre de grandeur.** En raison du facteur $1/s^2$, $f_e$ est bien plus dirigé vers l'avant que le $f_0$ des rayons X. C'est pourquoi la diffraction électronique est dominée par les réflexions d'ordre bas et pourquoi la diffusion dynamique (multiple) est importante — voir [Annexe A3](../a3-bloch-wave/index.md).
- **Limite aux petits angles.** Pour un atome *neutre*, à la fois $Z-f_0\to 0$ et $s^2\to 0$, de sorte que $f_e(0)$ est fini. Pour un **ion**, la queue coulombienne à longue portée fait diverger $f_e$ lorsque $s\to 0$ ; traitez avec précaution les valeurs aux plus petits angles.
- **Correction relativiste.** La longueur d'onde utilise la forme relativiste $\lambda = h/\sqrt{2 m_0 e U\,(1 + e U/2 m_0 c^2)}$, et le potentiel d'interaction porte le facteur relativiste $\gamma = 1 + eU/m_0c^2$. ReciPro applique cette correction lors de la formation du potentiel dynamique.

ReciPro propose quatre sources pour $f_e(s)$ :

- **Peng** : un ajustement à cinq gaussiennes, $f_e(s)=\sum_i a_i e^{-b_i s^2}$, pour les atomes neutres et les ions courants. ReciPro utilise les coefficients pour $s \le 2$ Å⁻¹ (Peng et al. 1996 ; pour les atomes neutres, ITC Vol. C, Table 4.3.2.2), nettement inférieurs au vrai $f_e$ au-delà de $s \approx 2{,}5$ Å⁻¹.
- **Kirkland** : un ajustement mixte lorentzien + gaussien, $f_e(q)=\sum_i \dfrac{a_i}{q^2+b_i} + \sum_i c_i\,e^{-d_i q^2}$. **Sa variable indépendante est $q = 2s = 1/d$, et non $s$** ($q$ en Å⁻¹). Le terme de cœur lorentzien l'étend à des $s$ plus élevés, ce qui convient au HRTEM/STEM.
- **Temari** : pas un ajustement, mais une table calculée à partir des premiers principes (calcul de champ auto-cohérent de Dirac complet avec l'approximation KLI de l'échange exact ; Temari dataset-factors v2.0.0, CC-BY-4.0). Une somme de gaussiennes décroît plus vite que le vrai $f_e \propto s^{-2}$ à haut $s$, si bien que son erreur peut devenir grande au-delà de $s \approx 3$ Å⁻¹. La table n'a pas cette erreur et peut servir de référence pour vérifier un ajustement. **Atomes neutres Z = 1–86 uniquement** ; elle ne porte pas le $\gamma$ relativiste.
- **8-Gaussians** : un ajustement à huit termes, adapté aux réflexions atteignant des $s$ très élevés.

Les trois ajustements concordent étroitement à bas $s$ ; les différences apparaissent pour les éléments lourds à grand angle.

!!! note "Ce qu'utilise ReciPro"
    Pour la diffusion élastique des atomes neutres, les calculs électroniques cinématiques comme dynamiques utilisent **Kirkland** par défaut. Les facteurs de diffusion ioniques utilisent **Peng**. Par défaut, les calculs dynamiques traitent les atomes comme neutres même si des charges ioniques leur ont été attribuées.

---

## Neutrons — diffusion par le noyau

Les neutrons thermiques sont non chargés et interagissent avec la matière principalement par l'**interaction nucléaire forte**. Sa portée (femtomètres) est négligeable devant la longueur d'onde du neutron (ångströms), de sorte que l'interaction est représentée par le **pseudopotentiel de Fermi**, une source ponctuelle dont l'intensité est la longueur de diffusion $b$ :

$$V(\mathbf r) = \frac{2\pi\hbar^2}{m_n}\,b\,\delta(\mathbf r)
\qquad\Longrightarrow\qquad
\frac{d\sigma}{d\Omega} = |b|^2 .$$

Comme le diffuseur est ponctuel, $b$ est **indépendant de $s$**. L'onglet **Facteurs de diffusion** ne trace donc aucune courbe pour les neutrons et affiche à la place un tableau de longueurs de diffusion.

- $b$ est une propriété du **nucléide**, et non de la configuration électronique. Elle varie de façon irrégulière d'un élément à l'autre (et entre isotopes) et peut être **négative** (par ex. ¹H, Ti, Mn). C'est la base du contraste neutronique (atomes légers près d'atomes lourds, marquage isotopique).
- **Cohérent vs incohérent.** Un élément réel est un mélange d'isotopes et d'états de spin nucléaire avec des $b$ différents. La décomposition $b = \langle b\rangle + \delta b$ donne une partie cohérente (provenant de la moyenne) et une partie incohérente (provenant de la dispersion) :

$$\sigma_\text{coh} = 4\pi\,|\langle b\rangle|^2, \qquad \sigma_\text{inc} = 4\pi\big(\langle |b|^2\rangle - |\langle b\rangle|^2\big), \qquad \sigma_s = \sigma_\text{coh} + \sigma_\text{inc}.$$

  La partie cohérente produit la diffraction de Bragg et entre dans le facteur de structure ; la partie incohérente est un fond presque isotrope (élevé pour ¹H, la raison de la deutération).

!!! note "Valeurs tabulées"
    Les valeurs de $b_\text{coh}$ et des sections efficaces de diffusion cohérente et incohérente de cet onglet sont des valeurs tabulées pour les éléments de composition isotopique naturelle. Pour les absorbeurs résonnants, $\sigma_\text{coh}$ peut différer de l'estimation simple $4\pi|b_\text{coh}|^2$. La diffusion magnétique des neutrons n'est pas modélisée ici.

---

## Voir aussi

- [Index — géométrie et la variable $s$](index.md)
- [Facteur de structure](structure-factor.md) — comment ces facteurs se combinent sur une maille.
- [3. Interaction du faisceau → onglet Facteurs de diffusion](../../3-beam-interaction.md#scattering-factors-tab)
