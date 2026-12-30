# Stéréonet

Le **Stéréonet** affiche les plans cristallins et les directions des axes à l'aide de la projection stéréographique.

![Stéréonet](../assets/cap-fr-auto/FormStereonet.png)

---

## Raccourcis clavier et souris

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser-gauche près du centre | Incliner le cristal |
| Glisser-gauche dans la zone extérieure | Faire tourner le cristal autour de l'axe de visée |
| Double-clic gauche | Basculer entre la projection **Plans** et **Axes** |
| Molette de la souris vers le haut / bas | Zoomer (×2) / dézoomer (×1/2) au niveau du curseur |
| Clic droit | Dézoomer (×1/1.2) |
| Glisser-droit d'un cadre | Zoomer sur la région sélectionnée |
| Glisser-milieu | Déplacer |
| Déplacer la souris (sans bouton) | Lire les (hkl)/[uvw] sous le curseur — utile pour indexer une tache mesurée (aussi dans l'hémisphère inférieur) |

Un glisser avec le bouton gauche sur le canevas 2D fait pivoter le **cristal** ; l'état de rotation est partagé par toutes les fenêtres. <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + touches fléchées fait aussi pivoter le cristal (voir la [fenêtre principale](0-main-window.md#keyboard-mouse-shortcuts)).

La sphère affichée par **Vue 3D** utilise la [navigation de vue OpenGL](21-shortcuts.md) standard de ReciPro, qui ne change que le point de vue, pas l'orientation du cristal.

Le menu **Aide raccourcis clavier** de la fenêtre répertorie aussi ces opérations.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Zone principale

La projection stéréonet des plans cristallins, des indices de direction et des lignes de Kikuchi du cristal sélectionné est affichée.

---

## Menu Fichier

Enregistre, copie ou imprime le stéréonet. Un métafichier collé (format vectoriel) permet d'éditer les polices et l'épaisseur des traits dans PowerPoint ou d'autres éditeurs vectoriels.

| Élément de menu | Description |
|-----------------|-------------|
| Enregistrer l'image ▸ Comme image (format PNG) / Comme métafichier (EMF/SVG/PDF) | Enregistrer en image matricielle (PNG) ou en fichier vectoriel (EMF, SVG ou PDF, selon le type de fichier choisi dans la boîte de dialogue d'enregistrement) |
| Copier dans le presse-papiers ▸ Comme image / comme métafichier (EMF) | Copier le stéréonet |
| Enregistrer la vidéo ▸ Stéréonet / 3D | Enregistrer une vidéo de rotation (MP4) du stéréonet ou de la vue 3-D, avec la même boîte de dialogue de réglage du film que le [Visualiseur de structure](5-structure-viewer.md#menu-fichier) (rotation uniquement) |
| Mise en page / Aperçu avant impression / Imprimer | Imprimer le stéréonet |

---

## Mode

![Mode](../assets/cap-fr-auto/FormStereonet.panel3.groupBoxMode.png)

### Cible de projection

Sélectionnez ce qui doit être projeté sur le net.

- **Axes** — projette les indices de direction \([uvw]\).
- **Plans** — projette les normales aux plans cristallins \((hkl)\).
- **Paires de Kikuchi** — projette les paires de lignes de Kikuchi.

### Méthode de projection

| Méthode | Description |
|--------|-------------|
| **Équiangle** (Wulff / stéréographique) | Conserve les angles locaux aux intersections des courbes projetées, mais pas l'angle solide. Sert à lire les angles entre axes ou entre plans : l'angle entre deux pôles se lit sur le canevas de Wulff, le long du grand cercle qui passe par ces deux pôles. |
| **Équiaire** (Schmidt / à aires égales / Lambert) | Conserve l'angle solide (l'aire) de chaque région, mais déforme les angles. Préférée pour les figures de pôles statistiques où la densité relative importe. |

### Hémisphère

Choisissez si les directions de l'hémisphère **Supérieure** ou **Inférieure** sont projetées. Supérieure est le côté $+Z$ (vers l'observateur, voir l'[Annexe A1.1](appendix/a1-coordinate-system/1-orientation.md)). Avec **Inférieure**, la composante $Z$ de chaque direction est inversée avant la projection, et les points sont dessinés en **cercles vides** au lieu de cercles pleins.

### Options d'affichage

- **Étiquettes d'indices** : afficher/masquer les étiquettes d'indices.
- **Facteurs de structure sur l’intensité** : lorsque **Plans** ou **Paires de Kikuchi** est sélectionné, pondérer chaque élément par son facteur de structure (définir la source d'onde et la longueur d'onde dans l'[onglet Onde](#wave)). Le poids est $I_{\mathrm{rel}} = |F_{hkl}|^2 / \max|F|^2$ sur l'ensemble affiché : en mode **Plans**, le rayon des points est multiplié par $\sqrt{I_{\mathrm{rel}}}$ (c.-à-d. $\propto |F_{hkl}|$) ; en mode **Paires de Kikuchi**, l'opacité des lignes vaut $I_{\mathrm{rel}}$.
- **Dispersion anomale** : inclure les termes de dispersion anomale des rayons X $f'$, $f''$ dans les facteurs de structure. Disponible uniquement pour les rayons X et en mode **Plans** / **Paires de Kikuchi**.

> Pour les cristaux hexagonaux et les cristaux trigonaux décrits en axes hexagonaux, la notation Miller–Bravais (4 indices) peut être activée via **Options ▸ Utiliser l'indice de Miller-Bravais (hkil)** dans la fenêtre principale.

---

## Indices

![Indices](../assets/cap-fr-auto/FormStereonet.panel3.groupBoxIndices.png)

Définit quels plans cristallins / axes sont tracés.

### Mode plage

Spécifiez la plage de chaque indice de \([uvw]\) ou \((hkl)\) par une valeur ± ; par exemple, 2 couvre −2 à 2. Seuls les indices dont le plus grand commun diviseur est 1 sont projetés, regroupés en ensembles d'indices cristallographiquement équivalents.

### Mode facteur de structure

Disponible uniquement pour **Plans** et **Paires de Kikuchi**. Projette les plans ayant les plus grands $|F_{hkl}|^2$ pour la source d'onde actuelle. **Max.** fixe le nombre de plans visé. Les plans équivalents sont comptés individuellement mais ajoutés par groupes entiers. Le total peut donc dépasser le nombre demandé. En mode **Plans**, seule la plus forte des réflexions de même direction est affichée (p. ex. 222 est ignorée lorsque 111 est plus forte).

### Mode spécifié

Spécifie individuellement des axes ou des plans particuliers. Saisissez un indice et appuyez sur **Ajouter** pour l'enregistrer, ou sur **Supprimer** pour le supprimer. Lorsque **Inclure les indices équivalents** est coché, tous les indices cristallographiquement équivalents sont également tracés.

### Couleur / Taille

Définissez la **Couleur** et la **Taille** des points tracés. Cochez **Rotation des couleurs** pour coder par couleur différemment chaque ensemble d'axes/plans équivalents.

---

## Options 3D {#3d-options}

![Options 3D](../assets/cap-fr-auto/FormStereonet.panel3.panel3DOptions.png)

Affichées lorsque **Vue 3D** est coché ; la sphère 3-D apparaît à droite du canevas.

- **Réinit. la vue** : ramène la vue 3-D à la direction et au zoom par défaut.
- **Étiquette** : dessine les étiquettes d'indices en 3-D. Les directions sont étiquetées [uvw] ; la forme à quatre indices (avec **Utiliser l'indice de Miller-Bravais (hkil)** activé) n'est utilisée que pour les plans et les lignes de Kikuchi.
- **Hémisphère** : ne dessine que les pôles de l'hémisphère supérieur ($Z>0$).
- **Stéréonet** : dessine le plan de projection (le net) en 3-D, avec les points projetés des pôles de l'hémisphère supérieur.
- **Contour de la sphère** : dessine la grille de latitude/longitude de la sphère.
- **Lignes de projection** (avec **Stéréonet** activé) : dessine les lignes de projection auxiliaires de chaque pôle de l'hémisphère supérieur — une droite du pôle sud $(0,0,-1)$ au pôle pour Wulff, un arc pour Schmidt.
- **Fondu en profondeur** : intensité de l'atténuation en profondeur de la vue 3-D.

---

## Menu des onglets

### Apparence

![Onglet Apparence](../assets/cap-fr-auto/FormStereonet.tabControl.tabPage1.png)

#### Contour

Manière dont le cercle extérieur et la grille de latitude et de longitude sont dessinés. Choisissez **Équateur** ou **Pôle**, activez ou désactivez **Lignes à 1°**, choisissez la couleur du **Fond** et celles de la grille **90° / 10° / 1°**, puis réglez la **Largeur de ligne** avec le curseur.

#### Étiquettes d'indices

- **Taille** — taille des étiquettes d'indices.
- **Couleur** (case à cocher) — utilise une seule couleur fixe pour toutes les étiquettes d'indices au lieu de la couleur propre à chaque point.
- **Sépar.** — caractère placé entre les indices de chaque étiquette : **Aucun** (p. ex. 100), **Espace** (1 0 0) ou **Virgule** (1,0,0).

#### Mode lignes de Kikuchi

- **Taille des points** — taille des points tracés.
- **Point** / **Étiquette** — couleurs des points et de leurs étiquettes.

### Grand cercle

![Onglet Grand cercle](../assets/cap-fr-auto/FormStereonet.tabControl.tabPage2.png)

Tracez des grands cercles (les petits cercles ne sont pas pris en charge). Un grand cercle est le lieu des normales aux plans d'une zone. Spécifiez-le par **Indice d'axe de zone** \([uvw]\) ou par **Zone définie par deux plans** (le produit vectoriel des deux triplets d'indices de Miller donne les indices de l'axe de zone). Utilisez **Ajouter** / **Supprimer** pour modifier la liste ; décocher une entrée masque ce cercle. La couleur et l'épaisseur des traits sont également configurables. La méthode de projection et l'hémisphère suivent [Mode](#mode).

### Onde {#wave}

![Onglet Onde](../assets/cap-fr-auto/FormStereonet.tabControl.tabPage4.png)

Définit la source d'onde (rayons X / électrons / neutrons) ainsi que la longueur d'onde ou l'énergie utilisées pour calculer les facteurs de structure cristalline (**Facteurs de structure sur l’intensité** dans [Mode](#mode)). Utilisé uniquement lorsque **Plans** ou **Paires de Kikuchi** est la cible de projection. En mode **Paires de Kikuchi**, la longueur d'onde fixe aussi l'angle de Bragg, c.-à-d. l'écartement de chaque paire de lignes.

---

## Voir aussi

- [Fenêtre principale](0-main-window.md)
- [Géométrie de rotation](4-rotation-geometry.md)
- [Visualiseur de structure](5-structure-viewer.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Système de coordonnées de base et orientation du cristal](appendix/a1-coordinate-system/1-orientation.md)
