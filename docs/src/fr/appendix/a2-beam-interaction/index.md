# Annexe A2. Interaction du faisceau (contexte de physique du solide)

Cette annexe explique la **physique du solide et de la diffusion** derrière les valeurs affichées dans [3. Interaction du faisceau](../../3-beam-interaction.md). Pour l'utilisation de la fenêtre, voir ce chapitre.

![Fenêtre Interaction du faisceau](../../../assets/cap-fr-auto/FormBeamInteraction.png)

La théorie des quatre onglets de la fenêtre est présentée dans cet ordre :

1. **[Facteurs de diffusion atomique](scattering-factor.md)** — comment un *atome isolé* diffuse chaque type de faisceau.
2. **[Facteur de structure](structure-factor.md)** — comment les atomes d'une *maille* interfèrent, y compris le facteur de Debye–Waller et les règles d'extinction.
3. **[Atténuation & transport](attenuation-transport.md)** — comment le faisceau est *éliminé et ralenti* lorsqu'il traverse le matériau.
4. **[Fluorescence](fluorescence.md)** — l'émission de rayons X caractéristiques qui suit l'ionisation d'une couche interne.

---

## Géométrie de diffusion et la variable $s$

En notant $\mathbf k_i$ et $\mathbf k_s$ les vecteurs d'onde incident et diffusé (élastiques, donc $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$), le **vecteur de diffusion** et son module sont

$$\mathbf Q = 2\pi(\mathbf k_s - \mathbf k_i), \qquad Q = |\mathbf Q| = \frac{4\pi\sin\theta}{\lambda} = 4\pi s .$$

- $\theta$ : l'angle de Bragg — la *moitié* de l'angle de diffusion total. La table des réflexions indique l'angle complet $2\theta$.
- $s = \dfrac{\sin\theta}{\lambda}$ (Å⁻¹) : l'axe horizontal de l'onglet **Facteurs de diffusion**.
- $d$ : la distance interréticulaire. À la condition de Bragg $\lambda = 2d\sin\theta$, on a donc $s = \dfrac{1}{2d} = \dfrac{|\mathbf g|}{2}$, où $\mathbf g$ est le vecteur du réseau réciproque avec $|\mathbf g| = 1/d$.

Les grandeurs affichées dans la fenêtre sont reliées comme suit :

| Dans la fenêtre | Symbole | Relation |
|---|---|---|
| Table des réflexions | $q = 2\pi/d$ | $q = 2\pi\lvert\mathbf g\rvert = Q = 4\pi s$ |
| Table des réflexions | $2\theta$ | angle de diffusion complet, $\sin\theta = \lambda s$ |
| Onglet Facteurs de diffusion | $s = \sin\theta/\lambda$ | $s = q/4\pi = 1/(2d)$ |
| Tracé du pic de diffraction | $Q = 4\pi\sin\theta/\lambda$ | $Q = q = 4\pi s$ |

!!! note "Unités"
    La variable du modèle électronique de **Kirkland** est $q_K = 2s = 1/d$, et non $s$ ; voir [Facteurs de diffusion atomique](scattering-factor.md). Ce $q_K$ n'est **pas** le $q = 2\pi/d$ du tableau des réflexions ci-dessus : les deux diffèrent d'un facteur $2\pi$.

### Bragg, Laue et la sphère d'Ewald

L'interférence constructive (la **condition de Laue**) exige que la différence des vecteurs d'onde $\mathbf k_s-\mathbf k_i$ soit égale à un vecteur du réseau réciproque,

$$\mathbf k_s = \mathbf k_i + \mathbf g, \qquad |\mathbf k_i + \mathbf g|^2 = |\mathbf k_i|^2 ,$$

ce qui, avec $|\mathbf k_i|=|\mathbf k_s|=1/\lambda$, se réduit à

$$2\,\mathbf k_i\cdot\mathbf g + |\mathbf g|^2 = 0 \qquad\Longleftrightarrow\qquad |\mathbf g| = \frac{1}{d} = \frac{2\sin\theta}{\lambda},$$

c'est-à-dire la **loi de Bragg** $\lambda = 2d\sin\theta$. Géométriquement, c'est la construction de la **sphère d'Ewald** : une réflexion est excitée lorsque son point du réseau réciproque se trouve sur la sphère de rayon $1/\lambda$. (Ici $\mathbf g$ est en unités de $1/d$, donc $\mathbf Q = 2\pi\mathbf g$.)

---

## Convention de phase {#phase-convention}

ReciPro construit les facteurs de structure avec la convention de phase cristallographique

$$F_{\mathbf g} = \sum_j \dots \exp\!\left(-2\pi i\,\mathbf g\cdot\mathbf r_j\right),$$

c'est-à-dire un signe **moins** dans l'exposant. Ce choix fixe le signe de la partie imaginaire du facteur de structure (`F_inv` dans la table des réflexions) ainsi que la relation entre les paires de Friedel une fois la dispersion anomale activée (voir [Facteur de structure](structure-factor.md)).

---

## Diffusion cinématique vs dynamique

Cette annexe traite la **diffusion simple (cinématique)** : le faisceau incident est diffusé une seule fois, et l'amplitude diffractée est proportionnelle au facteur de structure. Cette approximation convient lorsque la diffusion multiple est faible — les rayons X et les neutrons dans les poudres, les cristaux imparfaits et les échantillons minces, et les électrons dans des spécimens *très minces*. (Même les rayons X deviennent dynamiques dans un grand cristal presque parfait, où l'extinction primaire affaiblit les réflexions les plus intenses.)

Dans tous les cristaux sauf les plus minces, les électrons sont diffusés de multiples fois avant de sortir. L'intensité est redistribuée entre les réflexions, $\lvert F\rvert^2$ ne donne plus l'intensité mesurée, et la théorie **dynamique** de l'[annexe A3](../a3-bloch-wave/index.md) est nécessaire. Les facteurs de diffusion et les facteurs de structure décrits ici servent dans les deux cas.

Même dans la limite cinématique, l'amplitude diffractée n'est pas seulement le facteur de structure : sommer l'onde diffusée à travers une lame d'épaisseur $t$ donne

$$A_{\mathbf g}(t) \;\propto\; F_{\mathbf g}\int_0^t e^{\,2\pi i S_{\mathbf g} z}\,dz = F_{\mathbf g}\, t\, e^{\,\pi i S_{\mathbf g} t}\,\operatorname{sinc}(\pi S_{\mathbf g} t),$$

où $S_{\mathbf g}$ est l'**erreur d'excitation**, l'écart entre le nœud du réseau réciproque et la sphère d'Ewald. À épaisseur fixée, l'intensité est maximale pour $S_{\mathbf g}=0$. Pour une erreur d'excitation non nulle, elle oscille avec l'épaisseur, ce qui donne lieu à des franges d'épaisseur.

---

## Les trois sondes en un coup d'œil

| | Rayon X | Électron | Neutron |
|---|---|---|---|
| Interagit avec | densité électronique $\rho_e$ | potentiel électrostatique $V$ | noyaux (et spins non appariés) |
| Force d'interaction | faible | forte | très faible |
| Pénétration typique | µm – mm | nm – µm | mm – cm |
| Diffusion simple valable ? | presque toujours | lames minces seulement | presque toujours |
| Sensibilité aux atomes légers | faible ($\propto Z$) | modérée | souvent excellente |

---

## Voir aussi

- [3. Interaction du faisceau](../../3-beam-interaction.md) — la GUI que cette annexe explique.
- [Facteurs de diffusion atomique](scattering-factor.md) · [Facteur de structure](structure-factor.md) · [Atténuation & transport](attenuation-transport.md) · [Fluorescence](fluorescence.md)
- [Annexe A1. Systèmes de coordonnées](../a1-coordinate-system/1-orientation.md)
- [Annexe A3. Diffraction dynamique (méthode des ondes de Bloch)](../a3-bloch-wave/index.md) — la théorie de la diffusion multiple qui utilise ces facteurs de diffusion.
