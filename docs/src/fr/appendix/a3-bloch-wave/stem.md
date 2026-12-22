# Calcul STEM

Le calcul d'image STEM part de la même représentation de sonde convergente que [CBED](cbed.md). La différence réside dans l'observable : le CBED affiche l'intensité du disque dans le plan de diffraction, tandis que le STEM balaie la position de la sonde et intègre, à chaque position, l'intensité qui entre dans le détecteur sélectionné.

---

## Observable

Soit $\mathbf R_0$ la position de la sonde, $\mathbf Q$ la coordonnée du plan de diffraction et $t$ l'épaisseur de l'échantillon. Si la fonction de détecteur $D(\mathbf Q)$ vaut 1 à l'intérieur de la plage angulaire du détecteur et 0 à l'extérieur, l'intensité STEM élastique s'écrit

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf R_0)=
\int D(\mathbf Q)\,
\left|\psi(\mathbf Q,t;\mathbf R_0)\right|^2\,d\mathbf Q$$

BF, ABF, LAADF et HAADF correspondent à différents choix des angles interne et externe dans $D(\mathbf Q)$. Modifier l'angle du détecteur STEM change donc la grandeur physique intégrée ; il ne s'agit pas seulement d'un réglage d'affichage.

---

## Accélération par coefficients de Fourier

Une implémentation directe résoudrait à nouveau le problème dynamique pour chaque position de sonde balayée $\mathbf R_0$. L'expression de la sonde convergente possède une structure utile : la dépendance en $\mathbf R_0$ apparaît comme facteur de phase

$$\exp(-2\pi i\,\mathbf K\cdot\mathbf R_0)$$

Cela permet à ReciPro de calculer d'abord les coefficients de Fourier bidimensionnels de l'image, plutôt que de calculer $I_{\mathrm{STEM}}(\mathbf R_0)$ point par point. Conceptuellement,

$$I_{\mathrm{STEM}}^{\mathrm{ela}}(\mathbf q)=
\sum_{\mathbf g,\mathbf h}
F_{\mathbf g,\mathbf h}(t)\,
\delta(\mathbf q-\mathbf g+\mathbf h)$$

de sorte qu'une fois les coefficients $F_{\mathbf g,\mathbf h}(t)$ connus, l'image de balayage complète peut être reconstruite efficacement par une transformée de Fourier inverse.

C'est le principal avantage du STEM par ondes de Bloch pour les cristaux parfaits à petites mailles élémentaires. Cela peut être bien plus rapide que de répéter un calcul multislice à chaque position de sonde.

---

## Reconstruction d'une image réelle {#real-image-reconstruction}

L'image est reconstruite à partir des coefficients par

$$I(\mathbf r)=\sum_{\mathbf q}I(\mathbf q)\,\exp(2\pi i\,\mathbf q\cdot\mathbf r),
\qquad \mathbf q=\mathbf g-\mathbf h$$

Comme $I(\mathbf r)$ est une intensité réelle, ses coefficients doivent vérifier exactement la symétrie hermitienne,

$$I(-\mathbf q)=I(\mathbf q)^{*}$$

et l'ensemble des $\mathbf q$ engendrés par toutes les paires de faisceaux est stable par $\mathbf q\rightarrow-\mathbf q$. La somme est donc réelle par construction, et **toute partie imaginaire subsistante est une erreur numérique, non de la physique**.

En pratique, une petite partie imaginaire subsiste, car l'amplitude en $\mathbf k+\mathbf q$ est obtenue par interpolation bilinéaire sur la grille carrée finie des directions d'incidence (voir [Échantillonnage angulaire de la sonde](#angular-sampling)). $I(-\mathbf q)$ et $I(\mathbf q)^{*}$ diffèrent alors d'une quantité d'ordre $h^{2}$, où $h$ est le pas angulaire. La grille alignée sur le réseau réciproque (**Matrice commune**, et **Par direction** si toutes les réflexions utilisées tombent sur cette grille) ne demande pas d'interpolation et n'a pas cette source d'erreur.

En écrivant un pixel sommé sous la forme $a+ib$, la manière correcte de le ramener à une image réelle est de prendre la **partie réelle** $a$. C'est la projection orthogonale sur l'axe réel, et elle est identique à une symétrisation préalable des coefficients,

$$I_{\mathrm{sym}}(\mathbf q)=\tfrac12\left[I(\mathbf q)+I(-\mathbf q)^{*}\right]$$

suivie de la sommation. Prendre le module $\sqrt{a^{2}+b^{2}}$ présente quatre inconvénients. Pour $a>0$ et $|b|\ll a$, ce module vaut approximativement $a+b^{2}/(2a)$.

- La différence $\sqrt{a^2+b^2}-a$ est toujours positive ou nulle. Les erreurs ne peuvent donc pas se compenser, ce qui introduit un biais.
- À $|b|$ fixé, l'erreur relative augmente lorsque $a$ décroît en restant positif. Les pixels **sombres** y sont particulièrement sensibles, ce qui affecte surtout le contraste de l'image.
- La linéarité est perdue. L'image combinée peut différer de la somme des images élastique et TDS, car en général $\lvert z_1+z_2\rvert\neq\lvert z_1\rvert+\lvert z_2\rvert$.
- Le module masque les pixels négatifs, qui peuvent provenir de la troncature numérique ou de l'approximation locale du noyau du détecteur pour la TDS et qui doivent rester visibles comme avertissement.

ReciPro reconstruit donc les images élastique, TDS et STEM-EDX à partir de la partie réelle, et n'écrête à zéro qu'après le flou dû à la taille de source, de sorte qu'un pixel réellement négatif reste détectable jusqu'à ce point.

!!! note
    Jusqu'à la version 4.944, les images élastique et TDS étaient sommées en module. Sur la grille angulaire par défaut, l'écart est très inférieur à tout seuil perceptible (voir le tableau ci-dessous) ; il ne devient mesurable que sur une grille volontairement grossière, et toujours sous la forme d'un léger éclaircissement des pixels sombres.

---

## Une matrice pour de nombreuses directions d'incidence {#shared-matrix}

**Matrice commune**, dans les options STEM, résout de nombreuses directions d'incidence avec une seule matrice. Considérons d'abord le potentiel projeté. Soient $\mathbf g$ les vecteurs du réseau réciproque perpendiculaires au faisceau et $\boldsymbol\kappa$ un point de la première zone de Brillouin. Les ondes de vecteurs d'onde transverses $\boldsymbol\kappa+\mathbf g$ ne se couplent qu'entre elles. Avec la matrice de structure $\mathsf A$ de cet ensemble et ses valeurs propres $\gamma_j$, la matrice de diffusion pour l'épaisseur $t$ est

$$\mathsf S(t)=\exp(2\pi i\,\mathsf A\,t)=\mathsf C\,\mathrm{diag}\!\left(e^{2\pi i\gamma_j t}\right)\mathsf C^{-1}$$

La solution pour l'onde incidente $\boldsymbol\kappa+\mathbf g_0$ est la colonne $\mathbf g_0$ de $\mathsf S$. Une seule matrice de diffusion donne donc les solutions pour toutes les directions d'incidence qui diffèrent d'un vecteur du réseau réciproque. Pour la sonde entière, la matrice de structure et la matrice de diffusion sont diagonales par blocs, avec un bloc pour chaque $\boldsymbol\kappa$. Les rotations et les miroirs de l'axe de zone relient certains de ces blocs entre eux et réduisent encore le nombre de blocs à résoudre.

Soit $T_{\mathbf p,\mathbf K}(t)$ l'amplitude de vecteur d'onde transverse $\mathbf p$ à la face de sortie pour l'onde incidente $\mathbf K$. Les coefficients de Fourier de l'image élastique, sans étalement du foyer, sont

$$I_{\mathrm{ela}}(\mathbf q,t)=\frac{1}{W}\sum_{\mathbf K}L(\mathbf K)\,L^{*}(\mathbf K+\mathbf q)\sum_{\mathbf p}w_{\mathbf K,\mathbf q}(\mathbf p)\,T_{\mathbf p,\mathbf K}(t)\,T^{*}_{\mathbf p,\mathbf K+\mathbf q}(t),\qquad W=\sum_{\mathbf K}w_{\mathbf K}$$

où $L$ est le facteur de phase de la lentille. Chaque direction d'incidence $\mathbf K$ de la grille représente la région la plus proche d'elle (sa cellule de Wigner-Seitz, appelée cellule ci-après). Le poids $w_{\mathbf K,\mathbf q}(\mathbf p)$ est la fraction de cette cellule où $\mathbf K$ et $\mathbf K+\mathbf q$ sont dans le diaphragme et $\mathbf p$ dans le détecteur, lorsque les trois sont déplacés ensemble. $w_{\mathbf K}$ est la fraction de la cellule située dans le diaphragme. Loin des bords, les poids valent 0 ou 1. Pour la TDS et l'EDX, seul le diaphragme entre dans le poids. Si les directions d'incidence se trouvent sur une grille dont les pas divisent les vecteurs du réseau réciproque, $\mathbf K$ et $\mathbf K+\mathbf q$ sont tous deux sur la grille et rien n'est à interpoler. Toutes les matrices contiennent les ondes situées dans un même cercle autour de l'axe de zone (**Limite de diffusion élastique**).

Avec les zones de Laue d'ordre supérieur, chaque onde incidente est placée dans la zone d'ordre zéro de sa matrice, et les amplitudes qui atteignent le même $\mathbf p$ sont additionnées avec leurs phases suivant le faisceau. Des ondes calculées avec des matrices différentes peuvent alors aussi interférer, et l'expression ci-dessus inclut cette interférence. La grille doit en outre contenir les composantes transverses des réflexions de ces zones ; ReciPro l'affine donc si nécessaire. Pour les axes de zone où cela demanderait trop de directions, seul le potentiel projeté (0 couche HOLZ) est disponible.

Pour cette méthode, ReciPro ne diagonalise pas $\mathsf A$. Les éléments diagonaux, qui décrivent la propagation libre, multiplient directement l'amplitude de chaque onde. Le couplage dû au potentiel cristallin ne dépend que de la différence de deux vecteurs du réseau réciproque ; c'est donc une convolution, que les transformées de Fourier rapides (FFT) calculent rapidement. Avec des zones de Laue d'ordre supérieur, une convolution est effectuée pour chaque paire de zones couplées. L'exponentielle est développée en polynômes de Tchebychev (Tal-Ezer et Kosloff, 1984) et seules les ondes incidentes nécessaires sont propagées à travers l'épaisseur ; la matrice $\mathsf A$ complète n'est donc jamais construite. Dans les cas testés, le plus grand écart avec l'image obtenue par décomposition en valeurs propres était inférieur à $10^{-7}$ fois l'intensité maximale de cette image.

La partie TDS utilise les mêmes ondes propagées. Pour chaque paire d'ondes qui interfèrent, le noyau du détecteur est évalué avec les deux vecteurs d'onde transverses, pour des atomes vibrant indépendamment (modèle d'Einstein), et les contributions sont intégrées sur la profondeur par la quadrature de Gauss–Legendre. Voir [plus bas](#local-nonlocal) la différence avec l'approximation locale.

Des travaux antérieurs ont utilisé dans le même esprit la symétrie de translation des cristaux parfaits. Findlay et al. (2003) décrivent la diagonalisation par blocs de la matrice de structure pour une sonde convergente. Watanabe et al. (2004) limitent les ondes incidentes d'un calcul STEM à la première zone de Brillouin et utilisent aussi le groupe ponctuel bidimensionnel. Sinkler et Marks (2010) utilisent les colonnes non centrales de la matrice de diffusion pour la diffraction électronique en précession.

- S. D. Findlay, L. J. Allen, M. P. Oxley, C. J. Rossouw, *Ultramicroscopy* **96** (2003) 65–81. [doi:10.1016/S0304-3991(02)00381-9](https://doi.org/10.1016/S0304-3991(02)00381-9)
- K. Watanabe, E. Asano, T. Yamazaki, Y. Kikuchi, I. Hashimoto, *Ultramicroscopy* **102** (2004) 13–21. [doi:10.1016/j.ultramic.2004.08.001](https://doi.org/10.1016/j.ultramic.2004.08.001)
- W. Sinkler, L. D. Marks, *Z. Kristallogr.* **225** (2010) 47–55. [doi:10.1524/zkri.2010.1199](https://doi.org/10.1524/zkri.2010.1199)
- H. Tal-Ezer, R. Kosloff, *J. Chem. Phys.* **81** (1984) 3967–3971. [doi:10.1063/1.448136](https://doi.org/10.1063/1.448136)

---

## Échantillonnage angulaire de la sonde {#angular-sampling}

Cette section décrit la grille carrée que **Par direction** utilise lorsque le faisceau n'est pas parallèle à un axe de zone perpendiculaire à la surface de l'échantillon, ou lorsque certaines des réflexions HOLZ utilisées ne tombent pas sur la grille alignée. **Matrice commune**, ainsi que **Par direction** dans les autres cas, utilisent une grille alignée sur le réseau réciproque. Elles n'interpolent pas et prennent en compte les bords du diaphragme et du détecteur par leur aire (voir [plus haut](#shared-matrix)) ; là aussi, le pas détermine la finesse de l'échantillonnage de la sonde. Le tableau ci-dessous a été calculé sur la grille carrée avec une version antérieure.

Le cône incident est échantillonné sur une grille carrée de directions de pas $\Delta\alpha$ (**Résolution angulaire** dans les options STEM), couvrant le demi-angle de convergence $\alpha$ avec une petite marge. Le nombre de divisions le long d'un axe vaut

$$N=\left\lceil\frac{2\alpha\times1.05}{\Delta\alpha}\right\rceil$$

de sorte que le nombre de directions, et donc de problèmes aux valeurs propres à résoudre, croît comme $N^{2}$. Cette grille est sans rapport avec le nombre de points de balayage : elle discrétise les *directions à l'intérieur de la sonde*, et non les *positions de la sonde*.

L'interpolation sur cette grille est la principale source du résidu hermitien décrit plus haut ; ce résidu est donc un indicateur commode de l'échantillonnage angulaire. Les valeurs suivantes proviennent de simulations numériques de SrTiO₃ [001] à 200 kV avec $\alpha=25$ mrad, 128 faisceaux et 32×32 points de balayage (avec une ancienne méthode de sélection des faisceaux). Le « résidu » est $\max_{\mathbf q}\lvert I(\mathbf q)-I(-\mathbf q)^{*}\rvert$ rapporté à $I(\mathbf 0)$, et les deux dernières colonnes estiment le biais relatif lié au calcul du module. Elles donnent $\sqrt{1+r^2}-1$, où $r=\max|b|/\max|a|$. Les deux maxima sont déterminés indépendamment.

| $N$ | Points de grille | Résidu élastique | Résidu TDS | Biais de module, élastique | Biais de module, TDS |
|----:|-----------:|-----------------:|-------------:|------------------------:|--------------------:|
| 16  | 256    | 1.2×10⁻³ | 6.1×10⁻³ | 2.4×10⁻⁵ | 1.1×10⁻⁴ |
| 32  | 1024   | 4.1×10⁻⁴ | 2.6×10⁻³ | 1.1×10⁻⁶ | 1.3×10⁻⁵ |
| 64  | 4096   | 5.6×10⁻⁵ | 7.2×10⁻⁴ | 5.8×10⁻⁸ | 4.3×10⁻⁷ |
| 132 | 17424  | 3.8×10⁻⁵ | 1.1×10⁻⁴ | 4.2×10⁻⁸ | 3.6×10⁻⁸ |

Dans cet exemple, la résolution angulaire par défaut de 0,4 mrad ($N=132$) donne un petit résidu. Le résidu est un maximum sur tous les $\mathbf q$ ; il ne décroît donc pas de façon parfaitement régulière. Un petit résidu ne montre pas à lui seul que la base de faisceaux, l'échantillonnage des bords du détecteur ou le modèle TDS conviennent ; vérifiez-les séparément.

---

## TDS et absorption sélectionnée par le détecteur

En HAADF-STEM, la composante inélastique issue de la diffusion thermique diffuse (TDS) est souvent la principale source de contraste de l'image. ReciPro traite la TDS comme la quantité d'intensité retirée du canal élastique vers une plage angulaire sélectionnée, représentée par un potentiel d'absorption.

Pour une plage angulaire de détecteur $\theta_1\leq\theta\leq\theta_2$, le facteur de diffusion absorptif sélectionné par le détecteur peut s'écrire conceptuellement

$$f'_{\kappa}(\mathbf g;\theta_1,\theta_2)=
\int_{\theta_1}^{\theta_2}\sin\theta\,d\theta
\int_0^{2\pi}
F_{\kappa}(\mathbf g,\theta,\phi)\,d\phi$$

Ici, $F_{\kappa}$ est l'intégrande du facteur de diffusion d'absorption de l'[annexe A3.1](calculation.md). L'expression ne dépend que du vecteur différence $\mathbf g$ ; c'est donc l'approximation locale. Choisir cette plage de manière à correspondre à un détecteur BF, ADF ou HAADF évalue la contribution TDS qui entre dans ce détecteur.

L'intensité TDS du STEM est l'intégrale sur l'épaisseur de l'absorption sélectionnée par le détecteur :

$$I_{\mathrm{STEM}}^{\mathrm{TDS}}(\mathbf R_0)=
\int_0^t
\langle\psi(z;\mathbf R_0)|\widehat W_{\mathrm{det}}|\psi(z;\mathbf R_0)\rangle\,dz$$

où $\widehat W_{\mathrm{det}}$ représente la TDS sélectionnée par le détecteur. Une fois connues les valeurs propres et les vecteurs propres des ondes de Bloch, cette intégrale en $z$ peut être traitée analytiquement. Une intégration numérique par tranches est également possible, et ReciPro utilise l'approche appropriée selon le mode de calcul. La méthode à matrice partagée choisit automatiquement les points d’intégration en profondeur.

---

## Absorption locale et non locale {#local-nonlocal}

Le potentiel d'absorption peut être traité de deux manières principales.

| Forme | Signification | Caractéristique |
|------|---------|---------|
| Approximation locale | Utilise un potentiel d'absorption $U'(\mathbf r)$ qui ne dépend que de la position. | Généralement efficace et rapide pour les détecteurs ADF / HAADF larges. |
| Forme non locale | Utilise $U'(\mathbf r,\mathbf r')$ ou des éléments de matrice $U'_{\mathbf g,\mathbf h}$ qui dépendent de paires d'ondes entrantes et sortantes. | Plus précise pour les détecteurs étroits, les éléments lourds ou les faibles tensions d'accélération, mais nettement plus coûteuse. |

Dans l'approximation locale, les éléments de matrice peuvent être évalués à partir de différences de vecteurs réciproques telles que $U'_{\mathbf g-\mathbf h}$. Dans la forme non locale, chaque paire $(\mathbf g,\mathbf h)$ requiert sa propre intégration angulaire, de sorte que le coût croît rapidement avec le nombre de faisceaux.

Le potentiel d'absorption décrit l'atténuation de l'onde élastique, et le noyau du détecteur la part d'intensité diffuse qui entre dans un détecteur donné. Matrice commune utilise un potentiel d'absorption local pour l'onde élastique et, par défaut, un noyau de détecteur qui conserve les impulsions individuelles des deux ondes qui interfèrent. Par direction utilise par défaut l'approximation locale pour les deux. Aucune des deux méthodes ne calcule la diffraction des électrons après la diffusion diffuse ; voir la [comparaison avec les phonons gelés](../../9-hrtem-stem-simulator/2-stem-simulation.md#method-accuracy).

---

## Domaine d'application du STEM par ondes de Bloch

Le STEM par ondes de Bloch est rapide pour les cristaux parfaits hautement périodiques et se prête bien aux comparaisons systématiques de l'épaisseur, de la défocalisation et des angles de détecteur. Pour les défauts, les grandes supermailles ou les structures non périodiques, des méthodes telles que le multislice à phonons gelés (frozen-phonon) peuvent être plus appropriées, car elles ne reposent pas sur la même hypothèse de petite maille périodique.

Dans ReciPro, le STEM se comprend le plus simplement ainsi : on part de la même onde convergente que pour le CBED, puis on remplace l'observable du disque de diffraction par une intégration sur le détecteur dans le plan de diffraction.

---

## Paramètres pratiques

- **Angle du détecteur** : BF / ABF / ADF / HAADF sont des définitions de $D(\mathbf Q)$ et $f'_{\kappa}(\mathbf g;\theta_1,\theta_2)$.
- **Nombre de faisceaux** : Les composantes haute fréquence de l'image et la canalisation (channeling) sont sensibles au nombre de faisceaux inclus (**Ondes** pour Par direction, **Limite de diffusion élastique** et **Couches HOLZ** pour Matrice commune).
- **Pas d'épaisseur** — Pour le calcul par direction, divisez par deux l’épaisseur des tranches et comparez les résultats. La méthode à matrice partagée choisit automatiquement les points d’intégration en profondeur.
- **Résolution angulaire** : fixe, pour les deux méthodes, le pas entre les directions d'incidence (voir [Échantillonnage angulaire de la sonde](#angular-sampling)). Le nombre de directions croît comme l'inverse du carré du pas, ce qui en fait, en mode **Par direction**, le principal levier sur le temps de calcul.
- **Modèle TDS** : Pour le contraste en $Z$ HAADF, le terme TDS est aussi important que le terme élastique.

## Voir aussi

- [Calcul dynamique (cœur commun)](calculation.md)
- [Annexe A3. Diffraction dynamique par la méthode des ondes de Bloch](index.md)
- [9.2. Simulation STEM](../../9-hrtem-stem-simulator/2-stem-simulation.md)
