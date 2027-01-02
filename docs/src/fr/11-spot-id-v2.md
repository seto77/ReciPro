# Spot ID v2

**Spot ID v2** détecte, ajuste et indexe les taches de diffraction sur une image de diffraction expérimentale. Pour rechercher des axes de zone à partir de distances et d'angles entre taches saisis en valeurs numériques, utilisez [Spot ID v1](10-spot-id.md).

![Spot ID v2](../assets/cap-fr-auto/FormSpotIDV2.png)

---

## Raccourcis clavier et souris

Le déplacement et le zoom suivent la [navigation standard de la vue d'image](21-shortcuts.md#image) de ReciPro. Les opérations ci-dessous s'y ajoutent ; elles sont aussi répertoriées dans le menu **Aide raccourcis clavier** de la fenêtre.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Double-clic gauche sur l'image | Ajouter une tache à cet endroit après ajustement du pic |
| <kbd>CTRL</kbd> + double-clic gauche | Ajouter une tache et la marquer comme faisceau direct (000) |
| Clic gauche sur une tache | Sélectionner la tache la plus proche |
| <kbd>CTRL</kbd> + clic droit sur une tache | Supprimer la tache la plus proche |
| <kbd>CTRL</kbd> + touches fléchées | Déplacer la tache sélectionnée d'un pixel à l'écran |
| <kbd>SHIFT</kbd> + clic gauche sur trois taches successives | Mesurer un angle sur l'image : extrémité → sommet → extrémité (par exemple ∠6–0–8 = 89,73°). La valeur s'affiche sur l'image et dans la barre d'état. <kbd>SHIFT</kbd> + clic gauche en dehors des taches, ou <kbd>ESC</kbd>, efface la mesure. |
| Double-clic sur le numéro d'une tache dans le tableau | Zoomer sur cette tache (×2) |

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Menu Fichier

Ouvre une image de diffraction (le glisser-déposer fonctionne aussi). Les fichiers TIFF peuvent être non compressés ou compressés par LZW, Deflate (zip) ou PackBits. Pour un fichier Gatan DM3/DM4 étalonné en nm⁻¹, le logiciel sélectionne les électrons comme rayonnement et lit dans le fichier la tension d'accélération et la taille de pixel (nm⁻¹).

**Enregistrer** sauvegarde l'image affichée au format PNG ou EMF (métafichier amélioré) ; **Copier** la place dans le presse-papiers sous forme de bitmap ou de métafichier amélioré.

**Enregistrer ▸ Liste des candidats (CSV)...** exporte les orientations candidates trouvées par l'indexation, et **Copier ▸ Liste des candidats (TSV)** place le même tableau dans le presse-papiers : une ligne par candidat × grain, avec le rang, l'indice de grain, le nom du cristal, les angles d'Euler ZXZ (°), les neuf éléments de la matrice de rotation, le résidu quadratique moyen (nm⁻²), le nombre de taches attribuées et les attributions tache → (hkl). Le CSV utilise toujours le point comme séparateur décimal.

---

## Optique

![Optique](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Source incidente

Sélectionnez le type de rayonnement (rayons X / électron / neutron) et réglez l'énergie ou la longueur d'onde.

### Longueur de caméra / Taille de pixel

La longueur de caméra (mm) et la taille de pixel du détecteur (mm ou nm⁻¹). Avec l'unité nm⁻¹, la longueur de caméra n'est pas utilisée et son champ est désactivé. Changer la longueur d'onde, la longueur de caméra ou la taille de pixel conserve les positions des taches (pixels) et recalcule leurs distances *d*.

La position de la fenêtre et l'étalonnage (source, énergie, longueur de caméra, ainsi que l'unité et la valeur de la taille de pixel) sont conservés pour le prochain démarrage ; l'ouverture d'un fichier image qui contient un étalonnage les remplace.

**Afficher les anneaux de Debye** (désactivé par défaut) dessine les anneaux de Debye des cristaux sélectionnés dans la fenêtre principale (plusieurs cristaux en couleurs différentes), centrés sur la tache directe et avec l'étalonnage actuel ; les anneaux des réflexions interdites par les règles d'extinction ne sont pas dessinés. **Afficher les cercles de guidage** (activé par défaut) dessine des cercles de guidage sur le cliché.

---

## Informations sur la tache

![Informations sur la tache](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Détecter & ajuster les taches** repère les taches candidates aux minima locaux négatifs du laplacien de l'image, puis ajuste chaque pic.
- **Nombre** : Le nombre maximal de taches à détecter.
- **Plus proche voisin  >** : les taches plus proches que cette distance (px) sont rejetées comme doublons.
- **Rayon d'ajust.** : Le rayon (px) de la région circulaire utilisée pour ajuster le pic de chaque tache. Les pixels à l'intérieur de ce cercle sont ajustés par une fonction pseudo-Voigt.
- **Appliquer à tous** : Fixe le rayon d'ajustement de chaque tache à la valeur actuelle de **Rayon d'ajust.**.
- **Supprimer / Tout effacer** : Supprimer la tache sélectionnée, ou toutes les taches détectées.
- **Enregistrer** / **Copier** : Enregistrer le tableau des taches dans un fichier CSV (toujours avec le point comme séparateur décimal), ou le copier dans le presse-papiers sous forme de texte séparé par des tabulations. Pour relire un CSV, chargez d'abord une image, puis utilisez **Fichier ▸ Charger** ; les taches s'ajoutent à celles déjà listées. La première ligne du CSV commence par `Direct_v2` (`Direct_v2_mixed` si le tableau contient des taches lues dans un fichier plus ancien). Les CSV antérieurs à la v.4.955 (première ligne `Direct,`) restent lisibles, mais leurs A et η gardent l'ancienne définition ; réajustez les taches pour comparer les intensités.
- **Tout réajuster** : Réajuster les positions et les intensités de toutes les taches détectées.
- **Symboles** / **Numéros** : Afficher des symboles / des numéros sur les taches observées (tous deux activés par défaut).
- **Ajust. global** ajuste le fond de toute l'image, le soustrait et recalcule les intensités intégrées des taches. La tache du faisceau direct (000) doit être désignée. Les positions et les formes des taches sont conservées (fonction expérimentale).
- **Donut** : Soustraire comme fond local la moyenne d'un anneau entourant chaque tache et recalculer les intensités intégrées (expérimental) ; la case adjacente fixe la largeur (px) de l'anneau.
- **Détails tache** : Ouvre une fenêtre avec les détails de la tache actuellement sélectionnée.
- **Détails fonction** (désactivé à l'ouverture de la fenêtre) affiche un schéma de la fonction pseudo-Voigt bidimensionnelle et les paramètres utilisés dans le tableau des taches (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). A est l'intégrale sur tout le plan de la fonction pseudo-Voigt après soustraction du fond ; **Ajust. global** et **Donut** la remplacent par la somme des intensités des pixels de la région circulaire après soustraction du fond. η est la fraction de la composante lorentzienne dans l'intensité intégrée (0–1).

![Détails tache](../assets/cap-fr-auto/FormSpotIDv2Details.png)

---

## Indexation

![Index](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identifier les taches** : Trouver le cristal et l'axe de zone qui correspondent le mieux. Pendant la recherche, un bouton **Arrêter** prend sa place. Il faut une image chargée, au moins deux taches et au moins un cristal sélectionné dans la liste des cristaux de la fenêtre principale (la sélection multiple est possible tant que Spot ID v2 est ouvert). Le cristal sélectionné dans la fenêtre principale est utilisé avec les valeurs en cours d'édition.
- **Erreur acceptable** : Tolérance relative sur la distance interréticulaire en % (0.1–10, 2 par défaut). Pour une valeur saisie de *p* %, la tolérance angulaire entre taches vaut ½ arcsin(*p*/100) rad (environ 0,573° pour la valeur par défaut de 2 %).
- **Ignorer les réflexions interdites** (désactivé par défaut ; diffraction électronique uniquement) : Lorsque cette option est cochée, toutes les réflexions interdites par le centrage du réseau, les axes hélicoïdaux et les plans de glissement sont exclues des candidates. Lorsqu'elle est décochée, seules les extinctions dues au centrage du réseau (I, F, A, B, C, R) sont exclues, de sorte que les réflexions interdites par hélice/glissement qui peuvent apparaître par diffraction multiple restent candidates. Pour les rayons X et les neutrons, toutes les réflexions éteintes sont toujours exclues et la case ne peut pas être modifiée.
- **Grain unique / Grains multiples** : Recherche d'une orientation unique (monocristal), ou de plusieurs orientations (une région polycristalline / à grains multiples). Pour plusieurs grains, **Nb max. de grains** définit la limite supérieure du nombre de grains à rechercher.
- **Afficher l'axe de zone** / **Afficher le symbole** / **Afficher l'étiquette** : Superposer l'axe de zone ainsi que les symboles / étiquettes d'indices des taches calculées.
- **Affiner épaisseur & direction (SAED uniquement)** : Affiner l'épaisseur de l'échantillon (nm) et la direction du faisceau pour le grain sélectionné en comparant les intensités observées des taches aux calculs dynamiques (ondes de Bloch). La source doit être **Électrons** et le grain sélectionné doit correspondre au cristal de la fenêtre principale. L'affinement ne peut pas être interrompu, et la fenêtre reste désactivée jusqu'à la fin du calcul.
    - **Ondes diffractées** (1–2048, 400 par défaut) : le nombre de faisceaux demandé.
    - **Plage angulaire de recherche** (mrad, 1–10, 2 par défaut) : le rayon angulaire nominal de la recherche autour de l'orientation actuelle. Le pas est de 1/15 de cette valeur.
    - Les épaisseurs de 50 à 549 nm sont essayées par pas de 1 nm. Le couple qui minimise Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² (a : facteur d'échelle optimal) sur les taches qui correspondent chacune à une seule réflexion calculée est retenu.
    - Le grain est incliné pour aligner la direction optimale sur le faisceau, en conservant la rotation dans le plan. Si le même cristal est toujours sélectionné à la fin du calcul, son orientation est mise à jour dans la fenêtre principale et l'épaisseur est transmise au simulateur de diffraction. Toute modification de la structure cristalline ou des options de facteurs de diffusion et d'absorption en cours de calcul invalide le résultat.
    - La barre d'état indique l'épaisseur, l'inclinaison en mrad, le résidu et, si le résultat est appliqué à la fenêtre principale, l'axe de zone. Elle signale aussi si l'inclinaison retenue atteint ou dépasse l'angle spécifié, car l'optimum peut se trouver hors de la plage : relancez alors l'affinement (centré sur l'orientation affinée) ou élargissez la plage.
- **Résultats** : Les meilleures correspondances sont affichées avec le nom du cristal, l'axe de zone [uvw] et les indices individuels des taches (hkl). La sélection d'une seule ligne de grain applique aussi son cristal et son orientation à la fenêtre principale. Tant que la fenêtre principale contient des modifications non enregistrées dans la liste, le cristal n'est pas changé, et l'orientation n'est appliquée que si ce cristal est le même que celui identifié. Si toutes les taches appartiennent à une même zone, l'orientation tournée de 180° autour de l'axe de zone (indices de signe opposé) correspond tout aussi bien ; les deux sont affichées, sauf si elles sont équivalentes par symétrie.

---

## Voir aussi

- [Spot ID v1](10-spot-id.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Fenêtre principale](0-main-window.md)
- [Raccourcis clavier et souris](21-shortcuts.md)
