# Géométrie de rotation

La fenêtre **Géométrie de rotation** représente l'état de rotation d'un cristal sous la forme d'une matrice 3×3 et effectue la conversion entre des angles d'Euler définis pour différents jeux d'axes de rotation.

![Géométrie de rotation](../assets/cap-fr-auto/FormRotationMatrix.png)

ReciPro utilise trois angles d'Euler — **Ψ**, **Θ** et **Φ** — appliqués dans l'ordre **Z–X–Z**, mais les axes de votre goniomètre peuvent être différents. Choisissez les axes de rotation correspondant au goniomètre, et cette fenêtre donne les angles du goniomètre qui correspondent à l'orientation du cristal dans ReciPro.

---

## Raccourcis clavier et souris

Les systèmes de coordonnées ReciPro et expérimental ont chacun trois vues 3D (goniomètre, axes et objets). Elles utilisent la [navigation de vue OpenGL](21-shortcuts.md) standard de ReciPro.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser-gauche dans une vue | Faire pivoter le point de vue (les six vues pivotent ensemble ; l'orientation du cristal ne change pas) |
| Molette de la souris, ou glisser-droit vers le haut/bas | Zoomer (les grandes vues du goniomètre) |
| <kbd>CTRL</kbd> + glisser-droit vers le haut/bas | Modifier la distance de la caméra (mode perspective uniquement) |
| <kbd>CTRL</kbd> + double-clic droit | Basculer entre projection orthographique et perspective |

Dans les petites vues *Axes* et *Objects*, le zoom et le déplacement sont désactivés.

---

## Système de coordonnées ReciPro (ZXZ)

La moitié gauche de la fenêtre (**Système de coordonnées ReciPro (ZXZ)**) affiche les angles d'Euler de l'orientation actuelle (les mêmes que dans la Fenêtre principale) et la matrice de rotation. Les deux sont en **lecture seule**. Pour modifier l'orientation, faites pivoter le cristal dans la Fenêtre principale, utilisez **Coller depuis Excel**, ou (avec **Lier** activé) modifiez les angles des axes expérimentaux à droite ; chaque modification est propagée à la Fenêtre principale et à tous les simulateurs liés.

### Φ, Θ, Ψ (angles d'Euler Z–X–Z)

L'orientation du cristal est paramétrée par trois rotations. Décrites dans le repère **lié au corps (intrinsèque)**, elles sont appliquées dans cet ordre :

1. **Φ** — première rotation autour de l'axe **Z**.
2. **Θ** — rotation autour de l'axe **X** du repère tourné une fois.
3. **Ψ** — seconde rotation autour de l'axe **Z** du repère tourné deux fois.

La même rotation vue dans le repère **fixe du laboratoire** correspond à la séquence inverse — Ψ autour de $Z$, puis Θ autour de $X$, puis Φ autour de $Z$ — qui est la description utilisée dans l'[Annexe A1.1](appendix/a1-coordinate-system/1-orientation.md). Les deux donnent la même matrice $R$ ci-dessous.

### Rotation matrix

La matrice 3 × 3 produite à partir des (Φ, Θ, Ψ) actuels.

La matrice suit une seule et même convention partout où elle apparaît dans ReciPro :

$$
\mathbf{v}_{\mathrm{rot}} = R\,\mathbf{v}_{0}
$$

- \(R\) est la rotation **active** du cristal, exprimée dans le repère de laboratoire fixé au moniteur (\(X\) vers la droite, \(Y\) vers le haut, \(Z\) vers l'observateur — voir l'[Annexe A1.1](appendix/a1-coordinate-system/1-orientation.md)).
- \(\mathbf{v}_{0}\) : coordonnées cartésiennes (vecteur colonne) d'une direction liée au cristal dans l'**orientation initiale** (\(c \parallel Z\), \(b\) dans le plan \(YZ\)).
- \(\mathbf{v}_{\mathrm{rot}}\) : coordonnées de la même direction après la rotation, toujours dans le repère du laboratoire.
- À \(\Phi=\Theta=\Psi=0\), \(R\) est la matrice identité. \(R\) est orthonormée de déterminant +1 ; la transformation inverse est donc simplement la transposée : \(R^{-1}=R^{\mathsf T}\).

En termes des angles d'Euler, \(R = R_Z(\Phi)\,R_X(\Theta)\,R_Z(\Psi)\) (rotations directes autour des axes fixes ; \(\Psi\) agit en premier sur le vecteur) :

$$
R=\begin{pmatrix}
\cos\Phi\cos\Psi-\cos\Theta\,\sin\Phi\sin\Psi & -\cos\Phi\sin\Psi-\cos\Theta\,\sin\Phi\cos\Psi & \sin\Theta\,\sin\Phi\\
\sin\Phi\cos\Psi+\cos\Theta\,\cos\Phi\sin\Psi & -\sin\Phi\sin\Psi+\cos\Theta\,\cos\Phi\cos\Psi & -\sin\Theta\,\cos\Phi\\
\sin\Theta\,\sin\Psi & \sin\Theta\,\cos\Psi & \cos\Theta
\end{pmatrix}
$$

Pour l'appliquer à des indices cristallographiques, convertissez-les d'abord en coordonnées cartésiennes de l'orientation initiale : une direction \([uvw]\) devient \(\mathbf{v}_0 = u\mathbf{a}+v\mathbf{b}+w\mathbf{c}\), et une normale de plan \((hkl)\) devient \(\mathbf{v}_0 = h\mathbf{a}^{*}+k\mathbf{b}^{*}+l\mathbf{c}^{*}\) (axes réciproques).

La même matrice (\(R_{ij}\) = ligne \(i\), colonne \(j\)) apparaît dans :

- **Copier vers Excel** / **Coller depuis Excel** dans cette fenêtre (3 × 3, séparée par tabulations, lignes de haut en bas) ;
- `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` dans l'[API de macros](20-macro/1-built-in-functions.md) (neuf éléments dans l'ordre des lignes \(R_{11}, R_{12}, R_{13}, R_{21}, \ldots, R_{33}\)) et `Dir.GetEuler()` (renvoie les trois angles \([\phi, \theta, \psi]\) en radians) ;
- les colonnes **R11**–**R33** de la liste de candidats enregistrée par [Spot ID v2](11-spot-id-v2.md).

### Fenêtres OpenGL

Trois tores colorés montrent la direction et l'angle de rotation de chaque axe du goniomètre :

| Couleur | Angle d'Euler | Niveau du goniomètre |
|--------|------------|-----------------|
| **Jaune** | Φ | 1er axe (le plus externe) |
| **Bleu clair** | Θ | 2e axe (médian) |
| **Rose** | Ψ | 3e axe (le plus interne) |

Les flèches **rouge**, **verte** et **bleue** représentent les axes X, Y, Z en coordonnées cartésiennes de l'espace réel, et *non* les axes cristallins affichés dans la Fenêtre principale.

La sphère grise au centre représente l'échantillon. Les petites sphères rouge / verte / bleue (étiquetées **+a/−a**, **+b/−b**, **+c/−c**) marquent les directions des axes *a*, *b*, *c* normalisés du cristal après la rotation (la plus grande sphère = extrémité +). À Φ = Θ = Ψ = 0, elles montrent l'orientation initiale du cristal (*c* ∥ +Z, *b* dans le plan YZ) ; *a* et *b* ne coïncident donc avec +X et +Y que pour les mailles orthogonales.

### Boutons

| Bouton | Action |
|--------|--------|
| Copier vers Excel | Copier la matrice de rotation 3×3 sous forme de texte séparé par des tabulations, une ligne par rangée |
| Coller depuis Excel | Définir la matrice de rotation à partir du presse-papiers (3×3, séparée par des tabulations). Les petits écarts tels que les arrondis d'un tableur (jusqu'à 10⁻³) sont corrigés vers la matrice de rotation la plus proche ; les autres valeurs qui ne forment pas une matrice de rotation (lignes et colonnes orthonormées, déterminant +1) sont refusées avec un message |
| Vue selon le faisceau | Faire correspondre à la projection de la Fenêtre principale (axe Z perpendiculaire à l'écran) |
| Vue isométrique | Basculer vers la projection isométrique |

---

## Système de coordonnées expérimental

Dans la moitié droite, choisissez les axes de rotation du goniomètre, et lisez ou réglez l'angle de chaque axe.

### 1er, 2e, 3e axes

Sélectionnez l'axe de rotation de chaque niveau du goniomètre (1er = le plus externe, 2e = médian, 3e = le plus interne) parmi **X**, **Y** ou **Z** (directions positives du repère du laboratoire uniquement). Le 2e axe ne peut pas être identique au 1er, ni le 3e identique au 2e. La valeur par défaut est **X – Z – Y**.

L'angle de chaque axe est affiché dans le champ coloré correspondant (jaune, bleu clair, rose) et peut être saisi directement (en degrés ; les valeurs hors de −180…180° sont ramenées dans cet intervalle). Comme dans le système de coordonnées ReciPro, les rotations sont composées avec le 1er axe le plus externe :

$$
R_{\mathrm{exp}} = R_{\mathbf{e}_1}(\omega_1)\,R_{\mathbf{e}_2}(\omega_2)\,R_{\mathbf{e}_3}(\omega_3)
$$

(rotations directes autour des axes fixes du laboratoire $\mathbf{e}_i$).

| Commande | Action |
|---------|--------|
| **2e axe** / **3e axe** | Activer ou désactiver ce niveau (goniomètre à un ou deux axes seulement). La désactivation met son angle à 0. Désactiver le 2e axe désactive aussi le 3e. |
| **Fixer** | Maintenir cet angle à sa valeur actuelle pendant que Lier décompose une nouvelle orientation en angles du goniomètre (voir ci-dessous). |
| **Réinit. angles** | Mettre les trois angles expérimentaux à 0. |

---

## Lier {#link}

Lorsque **Lier** est coché, l'orientation du cristal (système de coordonnées ReciPro) et les angles du goniomètre (système de coordonnées expérimental) sont couplés. Le décalage $R_{\mathrm{base}} = R_{\mathrm{exp}}^{-1} R$ entre les deux systèmes à ce moment est mémorisé, et dès lors $R = R_{\mathrm{exp}}\,R_{\mathrm{base}}$. Tant que la liaison est active :

- modifier un angle expérimental fait pivoter le cristal dans toutes les fenêtres ;
- une rotation incrémentale (boutons fléchés, CTRL+SHIFT+flèches, ou glisser dans la Fenêtre principale ou d'autres fenêtres) est convertie en angles des axes du goniomètre activés dont la case **Fixer** n'est pas cochée, et le cristal est placé dans l'**orientation la plus proche que le goniomètre peut atteindre** — avec des axes fixés ou désactivés, le cristal ne suit donc pas exactement la souris ;
- si un axe de zone ou une normale au plan est fixé (**Fixer**) dans la Fenêtre principale, la rotation incrémentale est effectuée autour de cette direction avant d'être convertie ;
- définir une orientation absolue l'applique exactement et **désactive Lier** (la barre d'état de la Fenêtre principale l'indique). Ces opérations sont : la saisie dans les champs **Angles d'Euler** de la Fenêtre principale, **Réinit. la rotation**, **Vue selon** ▸ **Axe** / **Plan**, **Coller depuis Excel** dans cette fenêtre, la sélection d'un cristal ayant une autre orientation, l'application d'un résultat d'indexation depuis une autre fenêtre et la définition de l'orientation depuis une macro. Les angles du goniomètre, les réglages **Fixer** et les axes activés sont conservés. Cochez de nouveau **Lier** pour lier à la nouvelle orientation.

Si le cristal est tourné pendant que cette fenêtre est fermée avec **Lier** coché, la réouverture de la fenêtre recale aussi la liaison sur l'orientation actuelle.

### Exemple de procédure

1. En laboratoire, réglez un goniomètre de sorte que l'axe *a* d'un cristal soit aligné avec la direction d'incidence des rayons X et que l'axe *b* soit horizontal.
2. Saisissez les angles du goniomètre de laboratoire dans le système de coordonnées expérimental.
3. Dans la Fenêtre principale, faites pivoter le cristal de sorte que l'axe *a* pointe vers la normale à l'écran et que l'axe *b* soit horizontal.
4. Cochez **Lier**. Lorsque vous faites pivoter le cristal dans la fenêtre principale, les angles requis du goniomètre s'affichent automatiquement.

---

## Voir aussi

- [Fenêtre principale](0-main-window.md)
- [Stéréonet](6-stereonet.md)
- [Système de coordonnées de base et orientation du cristal](appendix/a1-coordinate-system/1-orientation.md)
- [Raccourcis clavier et souris](21-shortcuts.md)
