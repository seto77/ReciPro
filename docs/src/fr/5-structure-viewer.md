# Visualiseur de structure

Le **Visualiseur de structure** dessine la structure du cristal sélectionné sous forme d'image tridimensionnelle à l'aide d'OpenGL.

![Visualiseur de structure](../assets/cap-fr-auto/FormStructureViewer.png)

---

## Raccourcis clavier et souris

La vue 3D principale utilise la [navigation de vue OpenGL](21-shortcuts.md) standard de ReciPro. Un glisser avec le bouton gauche agit différemment sur les deux petits gizmos : la boîte des **axes cristallins** (en bas à gauche) et la boîte de **direction de la lumière** (en haut à gauche).

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>C</kbd> | Copier l'image rendue dans le presse-papiers |
| Glisser-gauche dans la vue principale | Faire pivoter le modèle |
| Double-clic gauche sur un atome | Afficher les coordonnées de l'atome cliqué ainsi que les distances et les angles de liaison des voisins qui l'entourent (seuls les atomes affichés peuvent être sélectionnés) |
| Glisser-droite vers le haut/bas, ou molette de la souris | Zoomer |
| Glisser-milieu | Déplacer |
| <kbd>CTRL</kbd> + glisser-droite vers le haut/bas | Modifier la distance de la caméra (mode perspective uniquement) |
| <kbd>CTRL</kbd> + double-clic droit | Basculer entre la projection orthographique et perspective |
| Glisser-gauche sur le gizmo des **axes cristallins** | Faire pivoter le modèle (sans rotation dans le plan) |
| Glisser-gauche sur le gizmo de **lumière** | Modifier la direction de l'éclairage |

<kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + touches fléchées fait aussi pivoter le cristal (voir la [fenêtre principale](0-main-window.md#keyboard-mouse-shortcuts)).

→ Consultez **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de toutes les fenêtres.

---

## Zone principale

La structure cristalline en 3D, dessinée avec le gizmo de direction de la lumière (en haut à gauche), le gizmo des axes cristallins (en bas à gauche) et la légende des atomes (à droite).

- **Taille (L×H)** (en haut à droite de la fenêtre) : la taille en pixels de la vue 3D. La fenêtre est redimensionnée en conséquence, et les images enregistrées et copiées ont cette taille.
- **ProjWidth** : la largeur de la vue projetée en nm. Une valeur plus petite agrandit la vue ; elle reste synchronisée avec le zoom par glisser-droite / molette.

---

## Barre de menus

![Barre de menus](../assets/cap-fr-auto/FormStructureViewer.panelTop.menuStrip1.png)

### Menu Fichier

| Élément de menu | Description |
|-----------------|-------------|
| Enregistrer l'image ▸ Image principale / Légende / Axes cristallins / Direction de la lumière | Enregistrer la vue principale, la légende des atomes ou l'un des gizmos en PNG |
| Copier l'image dans le presse-papiers ▸ Image principale / Légende / Axes cristallins / Direction de la lumière | Copier l'image (Ctrl+Shift+C copie la vue principale) |
| Enregistrer la vidéo ▸ Image principale / Axes cristallins | Enregistrer en MP4 une vidéo de rotation/translation de la vue principale ou du gizmo des axes cristallins (vitesse, durée, fps, qualité, etc.) |
| Exporter le modèle 3D (3MF/STL/GLB)... | Exporter la structure affichée pour l'impression 3D ou la visualisation à l'écran |

Menu **Outils** : **J'aime VESTA** (identique au bouton *Comme Vesta* de la barre d'outils) et **Enable DDP** (affiche/masque l'entrée *Dual Depth Peeling* du [Mode de transparence](#mode-de-transparence)).

Menu **Aide raccourcis clavier** : liste des raccourcis clavier et souris.

**Enregistrer la vidéo** ouvre la boîte de dialogue de réglage du film ci-dessous. Un film peut faire pivoter la vue, translater le centre de projection, ou faire les deux à la fois — cochez **Rotation** et/ou **Translation** :

- **Rotation** : fait pivoter la vue à la vitesse **Vitesse** (°/s ; les valeurs négatives inversent le sens) autour de la **Projection actuelle** (direction d'inclinaison choisie avec les boutons fléchés), d'un **Indice de direction** [uvw] ou de la normale d'un **Plan réticulaire** (hkl). L'axe est déterminé à partir de l'orientation du cristal au moment où l'on appuie sur **OK**. Avec les indices de Miller–Bravais activés, quatre indices ne sont utilisés que pour **Plan réticulaire**.
- **Translation** : déplace le centre de projection le long de l'**Indice de direction** [uvw] à la vitesse **Vitesse** (périodes du réseau par seconde). Elle n'apparaît que lorsque la boîte de dialogue est ouverte depuis le Visualiseur de structure, et tant qu'elle est activée, **Indice de direction** est le seul mode de direction disponible.

Réglez la longueur du film (**Durée**), la fréquence d'images (**FPS**, 1–120), la qualité d'encodage (**Qualité**, 1–100 ; des valeurs plus élevées donnent un fichier plus volumineux) et le codec (**H264** / **H265**), puis appuyez sur **OK** pour générer un fichier MP4. **Inclure l'image finale** ajoute une image supplémentaire à t = **Durée**. La liste de vitesse d'encodage n'a actuellement aucun effet sur l'encodage.

![Boîte de dialogue de réglage du film](../assets/cap-fr-auto/FormMovie.png)

#### Exporter le modèle 3D (3MF/STL/GLB)

Exporte la structure affichée pour l'impression 3D (3MF ou STL) ou la visualisation à l'écran (GLB). Seuls les solides fermés sont exportés : atomes (sphères et ellipsoïdes), liaisons (cylindres) et polyèdres de coordination. Les étiquettes d'atomes, les plans limites, les plans réticulaires et les symboles des éléments de symétrie ne le sont pas. Le cadre de la maille n'est exporté sous forme de cylindres (avec des sphères aux sommets) que si vous cochez l'option ci-dessous. **Découper les objets aux plans limites** n'est pas appliqué : les objets qui traversent les plans limites sont exportés entiers.

![Boîte de dialogue Exporter le modèle 3D](../assets/cap-fr-auto/FormExport3DModel.png)

Le haut de la boîte de dialogue indique le nombre d'objets et de triangles ainsi que la taille réelle du modèle (**Taille du modèle**, nm).

**Échelle** : comment la taille de sortie est déterminée

- **Plus grande dim.** : met le modèle à l'échelle automatiquement pour que sa plus grande arête (cylindres du cadre de la maille et des armatures d'arêtes des polyèdres compris) atteigne la longueur indiquée (5–500 mm, 80 mm par défaut).
- **Échelle fixe** : donne l'échelle (mm/nm) directement. Utile pour construire plusieurs cristaux à la même échelle et les placer côte à côte.
- La ligne du dessous affiche l'échelle obtenue et les dimensions du modèle exporté (**Taille de sortie**, mm).

**Inclure** permet de choisir les éléments à exporter.

- **Atomes** / **Liaisons** / **Polyèdres** : seuls les types actuellement affichés peuvent être sélectionnés ; un type décoché est exclu de l'export mais reste à l'écran.
- **Polyèdres : faces** / **arêtes, Ø** : exporte les polyèdres de coordination soit comme des corps pleins avec faces, soit comme une armature d'arêtes (cylindres plus sphères aux sommets, 2.0 mm (3MF/STL) par défaut) qui laisse voir les atomes à l'intérieur.
- **grille ajourée : Ø barreau / pas** : l'armature d'arêtes plus une grille de barreaux fins sur chaque face (diamètre des barreaux 0.8–5.0 mm, 1.2 mm par défaut ; pas 1.5–20 mm, 5.0 mm par défaut).
- **Arêtes de maille (cyl.), Ø** : inclut le cadre de la maille, remplacé par des cylindres du diamètre indiqué (2.4 mm (3MF/STL) par défaut). Cette case est cochée par défaut dès que le cadre de la maille est affiché.

**Imprimabilité** : aptitude à l'impression

- **Épaissir liaisons sous** : les liaisons plus fines que le diamètre indiqué (1.2 mm par défaut) dans le modèle exporté sont épaissies jusqu'à ce diamètre pour éviter qu'elles ne cassent. Si l'option est désactivée alors qu'une liaison est trop fine, un avertissement s'affiche en rouge.

**Format** : format de fichier

- **STL (monocouleur)** : un STL binaire monochrome.
- **3MF (coloré par élément)** : 3MF dont les pièces sont colorées par élément ; les noms de couleur reprennent les noms des éléments.
- **GLB** : modèle glTF en couleurs avec transparence, exporté dans l'orientation actuelle pour PowerPoint, le Web ou la réalité augmentée. Les réglages d'**Imprimabilité** sont désactivés. Le choix de GLB fait passer les diamètres par défaut des arêtes de la maille et des polyèdres à 0,6 mm chacun ; les valeurs que vous avez saisies sont conservées.

**Enregistrer...** demande le nom du fichier. Après l'export, le nombre de triangles, les dimensions du modèle exporté et l'échelle sont consignés dans la zone d'informations en bas à gauche.

---

## Menu des onglets

### Limites définies par la maille

Spécifie la plage de dessin du cristal. Les boutons radio en haut permettent de choisir entre deux modes.

![Onglet Limites](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.png)

La plage de dessin est donnée en coordonnées fractionnaires suivant *a*, *b* et *c* (1 = une maille).

- **Centre** : décalage du centre de la plage de dessin par rapport au [Centre de projection](#centre-de-projection) (les valeurs positives le déplacent vers +*a*, +*b*, +*c*). La plage dessinée est (centre de projection + Centre) ± Plage.
- **Plage (±)** : demi-largeur de la plage de dessin. Par exemple, 0.5 dessine une maille suivant cet axe.
- Les **boutons prédéfinis** à droite fournissent des valeurs fréquemment utilisées (par exemple, maille 1×1×1, maille 2×2×2).

### Limites définies par les plans cristallins

![Limites par plans cristallins](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBounds.tabControlBoundOption.tabPageBoundPlane.png)

La zone de dessin est délimitée par un ensemble de plans cristallins. Si les plans ne définissent pas une région fermée, ReciPro ajoute, pour la fermer, un polyèdre quasi sphérique centré sur le [centre de projection](#centre-de-projection).

#### Liste des limites

Tous les plans limites enregistrés pour le cristal actuel. Utilisez **Ajouter / Remplacer / Supprimer** pour manipuler la liste ; la case à cocher la plus à gauche désactive temporairement un plan.

> Pour enregistrer les modifications dans la liste des cristaux, vous devez également appuyer sur **Ajouter** ou **Remplacer** dans la **Fenêtre principale**. Sinon, elles sont perdues lorsque vous sélectionnez de nouveau un cristal dans la fenêtre principale. Cela vaut aussi pour les modifications des atomes et des liaisons.

#### Indices H k l

Définit le plan limite par son indice de Miller. La case à cocher inclut les plans cristallographiquement équivalents générés à partir du (*hkl*) sélectionné.

#### Distance au centre de proj.

La distance du [centre de projection](#centre-de-projection) (et non de l'origine de la maille) au plan limite, saisie soit comme multiple de la distance interréticulaire *d* du (*hkl*) sélectionné (champ **d×**), soit en Å (le champ entre parenthèses) ; les deux champs sont liés. Chaque plan est placé du côté +**g** du centre de projection (dans le sens de sa normale (*hkl*)), et c'est le côté contenant le centre qui est dessiné.

- **Translation** (Å) : déplace toute la région délimitée par les plans de cette valeur le long de la normale du (*hkl*) spécifié (valeurs positives vers +**g**). Fonctionne aussi avec un seul plan.
- **Dist. max (centre proj.)** (Å) : rayon du polyèdre ajouté lorsque les plans n'enferment pas de région (voir ci-dessus).
- **Mise à jour immédiate** : applique les modifications du plan sélectionné sans appuyer sur **Remplacer**.

#### Afficher les plans / Opacité

Affiche ou masque les plans limites eux-mêmes et règle leur **Opacité** de 0 (transparent) à 1 (opaque).

#### Découper les objets aux plans limites

Si cette option est cochée, seul l'intérieur des limites est rendu ; les atomes, liaisons et polyèdres qui coupent les limites sont découpés.

#### Masquage des atomes

Désactivez le bouton **Atomes** de la barre d'outils. Les liaisons et les polyèdres disparaissent également, ce qui est utile lorsque seuls la maille ou les plans réticulaires doivent être montrés.

### Atomes

![Onglet Atomes](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.png)

Définit les atomes et la manière dont ils sont dessinés.

#### Liste des atomes

La liste des atomes du cristal. Utilisez **Ajouter / Remplacer / Supprimer** pour manipuler la liste ; la case à cocher la plus à gauche masque temporairement un atome. Enregistrez les modifications comme indiqué dans [Liste des limites](#liste-des-limites).

#### Élément et position

- **Étiquette** : étiquette en texte libre pour l'atome (utilisée dans les légendes et les info-bulles).
- **Élément** : élément chimique / état d'ionisation.
- **X, Y, Z** : coordonnées fractionnaires. Nombres réels entre 0 et 1, ou fractions telles que `1/2` ou `2/3`.
- **Occ** : taux d'occupation, un nombre réel entre 0 et 1.

#### Décalage d'origine

![Décalage d'origine](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageOriginShift.png)

Décale chaque atome du même décalage fractionnaire. Appuyez sur un bouton prédéfini (par exemple, pour échanger le choix d'origine 1 / 2 pour le même groupe d'espace), ou saisissez (Δx, Δy, Δz) et appuyez sur **Appliquer un décalage personnalisé**.

#### Apparence

![Apparence](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageAtom.atomControl.tabControl.tabPageAppearance.png)

Rayon, couleur et matériau par atome.

- **Rayon** : rayon atomique dessiné.
- **Couleur** définit la couleur de la surface.
- **Material** : propriétés de texture / matériau utilisées par le shader OpenGL.
- **Appliquer au même élément** copie le rayon, la couleur, le matériau et l'état d'affichage de l'étiquette de l'atome sélectionné sur tous les atomes du même élément.

### Liaisons et polyèdres

![Onglet Liaisons & Polyèdres](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageBond.png)

Définit les liaisons et les polyèdres de coordination.

#### Liste des liaisons

Toutes les règles de liaison/polyèdre enregistrées pour le cristal. Utilisez **Ajouter / Remplacer / Supprimer** ; la case à cocher la plus à gauche désactive temporairement une entrée. Enregistrez les modifications comme indiqué dans [Liste des limites](#liste-des-limites).

#### Propriété de liaison

- **Afficher les liaisons** : dessine les liaisons de cette règle (la case au-dessus des réglages de liaison).
- **Atomes liés** **(centre)** - **(sommet)** : espèces d'éléments aux deux extrémités de la liaison ; pour un polyèdre, l'atome central et les atomes des sommets.
- **Longueur entre** … **-** … (Å) : limites inférieure et supérieure de la longueur de liaison.
- **Rayon** (Å) : épaisseur de liaison dessinée (rayon du cylindre).
- **Opacité** : opacité de la liaison (0 = transparent, 1 = opaque).

#### Propriété de polyèdre

- **Afficher le polyèdre** : lorsqu'elle est cochée, le polyèdre défini par la liaison actuelle est dessiné (uniquement si l'ensemble centre/sommet est géométriquement valide).
- **Afficher les liaisons internes** : avec **Afficher le polyèdre** activé, dessine les liaisons du centre vers les sommets (il faut aussi **Afficher les liaisons**).
- **Afficher l'atome central** : affiche/masque l'atome central.
- **Afficher les atomes des sommets** : affiche/masque les atomes sommets. Un atome central ou sommet masqué est tout de même dessiné lorsqu'un autre polyèdre affiché le montre, ou lorsqu'il termine une liaison d'une définition sans polyèdre.
- **Opacité** : opacité des faces (0 = transparent, 1 = opaque).
- **Afficher les arêtes** : dessine les arêtes reliant les sommets.
- **Largeur** : épaisseur de ligne des arêtes en pixels (1–5). Les valeurs inférieures à 1 enregistrées par des versions antérieures sont dessinées à 1 px.
- Les liaisons prennent les couleurs des atomes à leurs deux extrémités, et les polyèdres la couleur de leur atome central (les couleurs des atomes se règlent dans l'onglet [Atomes](#atomes)).

### Maille

![Onglet Maille élémentaire](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageUnitCell.png)

#### Translation

Décale l'origine de la maille dessinée par rapport à celle du cristal, en coordonnées fractionnaires ; les valeurs positives la déplacent vers +*a*, +*b*, +*c*. Régler le [Centre de projection](#centre-de-projection) sur $(x, y, z)$ règle la translation sur $(x-0.5,\ y-0.5,\ z-0.5)$.

#### Afficher le plan de maille

Dessine les six faces qui délimitent la maille.

#### Afficher l'arête de maille

Dessine les arêtes de la maille.

**Afficher la maille élémentaire** (= le bouton *Maille élémentaire* de la barre d'outils) active/désactive toute la maille. Les couleurs des faces et des arêtes se règlent soit pour **Tous les plans** / **Toutes les arêtes** à la fois, soit pour **Chaque plan** / **Chaque arête** (*a*, *b*, *c* séparément) ; **Largeur d'arête** définit l'épaisseur de ligne et **Opacité** l'opacité des faces.

#### Afficher la sous-maille

Dessine des lignes de grille qui divisent la maille en autant de parties que l'indiquent les champs **a**, **b**, **c** (1–10 chacun), sur les faces et à l'intérieur de la maille. Les lignes prennent la couleur des arêtes, la moitié de la largeur d'arête (au moins 1 px) et une opacité de 0.5, et s'affichent indépendamment de **Afficher l'arête de maille**. Elles ne sont pas incluses dans l'export du modèle 3D.

### Plans réticulaires

![Onglet Plans réticulaires](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageLatticePlane.png)

Dessine des plans réticulaires donnés par leur indice de Miller.

#### Indices H k l

Spécifie le plan réticulaire par son indice de Miller. La case à cocher inclut les plans cristallographiquement équivalents.

#### Translation

Décale les plans réticulaires dessinés le long de leur normale d'une fraction de la distance interréticulaire *d* (**× d**, −0.5 à 0.5) ; les valeurs positives les déplacent dans le sens de la normale unitaire **g** (les plans se trouvent en **g**·**r** = (*m* + T)*d*). Les valeurs enregistrées dans les listes de cristaux par des versions antérieures sont dessinées du côté opposé (0 et ±0.5 donnent le même résultat). Un plan est dessiné par *d* dans la plage de dessin. Les plans sont fixés au réseau cristallin : à 0, ils passent par les nœuds du réseau, et ils se déplacent avec la structure lorsque le [Centre de projection](#centre-de-projection) change.

### Coordination

![Onglet Coordonnées](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageCoordinateInformation.png)

Montre les atomes qui coordonnent un atome choisi.

#### Tableau (côté gauche)

Les espèces et les distances des atomes autour de l'atome cible, sélectionné dans la liste déroulante au-dessus du tableau.

#### Graphe (côté droit)

Histogramme des données du tableau. Ajustez **Demi-largeur** (la demi-largeur *w* de chaque barre, qui couvre *d* ± *w*) jusqu'à ce que les barres séparent les sphères de coordination ; cela donne une estimation visuelle du nombre de coordination.

### Informations

![Onglet Information](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageInformation.png)

Journal de rendu (temps d'image, informations GPU) et informations de base sur l'atome sélectionné.

### Projection

![Onglet Projection](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageProjection.png)

#### Projection

- **Orthographic** : projection parallèle (point de vue à l'infini).
- **Perspective** : la distance du point de vue est définie par le curseur.

#### Atténuation en profondeur

Atténue les objets éloignés vers la **couleur de fond** (**Fondu en profondeur**). Les objets plus proches que **Près** gardent leur propre couleur, les objets plus éloignés que **Loin** prennent la couleur de fond, et les objets intermédiaires sont interpolés linéairement (l'opacité n'est pas modifiée). **Près** et **Loin** sont exprimés en Å.

#### Centre de projection

Définit le centre de projection sur les coordonnées spécifiées. Activez **Personnalisé** pour saisir des coordonnées arbitraires (−1 à 1). Un film **Translation** (voir le [menu Fichier](#menu-fichier)) pilote ces valeurs automatiquement et replie chaque coordonnée dans l'intervalle −0.5 à +0.5.

#### Qualité de rendu

Subdivision du maillage et anticrénelage. Une qualité supérieure est plus lente.

#### Mode de transparence

Algorithme utilisé pour les atomes et polyèdres translucides.

- **Approximatif (Z depth sorting, OpenGL 4.1+)** : rapide mais peut être imprécis lorsque de nombreux objets translucides se chevauchent.
- **Haute qualité (dual depth peeling, OpenGL 4.1+)** : transparence indépendante de l'ordre. Affiché seulement lorsque **Outils ▸ Enable DDP** est activé (activé par défaut lorsque PPLL n'est pas disponible). Le nombre de passes de pelage suit le réglage [Qualité de rendu](#qualité-de-rendu).
- **Haute qualité (per-pixel linked list, OpenGL 4.3+)** : transparence exacte indépendante de l'ordre, calculée pour chaque pixel. Affiché seulement lorsque le GPU prend en charge OpenGL 4.3. Lent ; un GPU dédié est recommandé.

### Éléments de symétrie

Dessine les éléments de symétrie du groupe d'espace sur le modèle 3D. Chaque classe peut être affichée/masquée indépendamment :

- **Axes de symétrie** : **Rotations**, **Hélices**, **Rotoinversions**
- **Plans** : **Miroirs**, **Glissements**
- **Centres d'inversion**

**Afficher les éléments de symétrie** (= le bouton **Élém. sym.** de la barre d'outils) les active/désactive tous. Pour chaque groupe, vous pouvez ajuster la taille du symbole (%) et la couleur, et pour les axes et les plans également l'épaisseur de ligne.

### Divers

![Onglet Divers](../assets/cap-fr-auto/FormStructureViewer.splitContainer1.tabControl.tabPageMisc.png)

- **Éléments accessoires** : tailles d'affichage de la boule de lumière, des axes et de la légende. **Grouper par élément** active/désactive l'affichage de la légende.
- **Atomes liés** : **Afficher les atomes liés même s'ils sont en dehors des limites** dessine aussi les atomes situés en dehors de la plage de dessin lorsqu'ils sont liés à des atomes situés à l'intérieur.
- **Étiquette** : réglages des étiquettes d'atomes dans la vue 3D — **Afficher l'étiquette**, **Taille de police**, **Bord blanc** et la couleur des étiquettes (**Utiliser la couleur du matériau** ou **Utiliser une couleur fixe**). Cliquer sur une entrée de la légende des atomes active/désactive individuellement les étiquettes de cet atome (ou de cet élément, avec **Grouper par élément**).

---

## Barre d'outils

![Barre d'outils](../assets/cap-fr-auto/FormStructureViewer.toolStrip1.png)

| Bouton | Description |
|--------|-------------|
| Axes | Afficher l'orientation des axes (taille = constante de réseau) |
| Lumière | Régler la direction de la lumière |
| Légende | Légende des atomes |
| Atomes | Afficher/masquer les atomes ; les masquer masque aussi les liaisons, les polyèdres et les étiquettes |
| Étiquettes | Basculer les étiquettes des atomes |
| Maille élémentaire | Afficher ou masquer la maille entière, y compris les faces, les arêtes et les sous-mailles |
| Élém. sym. | Afficher/masquer les éléments de symétrie |
| Réinitialiser la rotation | Revenir à l'orientation initiale |
| Comme Vesta | Passer à une apparence de style VESTA : les couleurs et rayons des atomes sont réinitialisés, et la liste des liaisons est **remplacée** par les liaisons par défaut |

---

## Voir aussi

- [Fenêtre principale](0-main-window.md)
- [Base de données de cristaux](1-crystal-database.md)
- [Informations de symétrie](2-symmetry-information.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Raccourcis clavier et souris](21-shortcuts.md)
