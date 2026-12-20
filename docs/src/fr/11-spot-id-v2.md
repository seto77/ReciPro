# Spot ID v2

**Spot ID v2** détecte, ajuste et indexe les taches de diffraction sur une image de diffraction expérimentale. [Spot ID v1](10-spot-id.md) (l'ancien TEM ID) prend au contraire la géométrie des taches en saisie numérique.

![Spot ID v2](../assets/cap-fr-auto/FormSpotIDV2.png)

---

## Raccourcis clavier et souris

Vous construisez la liste des taches directement sur l'image chargée. Le volet d'image utilise la [navigation standard de la vue d'image](21-shortcuts.md) de ReciPro pour le déplacement/zoom ; l'édition des taches ajoute les combinaisons ci-dessous.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Double-clic gauche sur l'image | Ajouter une tache à cet endroit après ajustement du pic |
| <kbd>CTRL</kbd> + double-clic gauche | Ajouter une tache et la marquer comme faisceau direct (000) |
| Clic gauche sur une tache | Sélectionner la tache la plus proche |
| <kbd>CTRL</kbd> + clic droit sur une tache | Supprimer la tache la plus proche |
| <kbd>CTRL</kbd> + touches fléchées | Déplacer la tache sélectionnée d'un pixel à l'écran |
| <kbd>SHIFT</kbd> + clic gauche sur trois taches successives | Mesurer un angle sur l'image (extrémité → sommet → extrémité, par exemple ∠6–0–8). Les segments, l'arc et la valeur de l'angle s'affichent sur l'image, et la valeur (∠6–0–8 = 89,73°) dans la barre d'état. Pour commencer une nouvelle mesure, faites <kbd>SHIFT</kbd> + clic gauche sur une autre tache. Pour effacer la mesure, faites <kbd>SHIFT</kbd> + clic gauche en dehors des taches ou appuyez sur <kbd>ESC</kbd>. |
| Glisser gauche / Glisser milieu (zone vide) | Déplacer l'image |
| Molette de la souris | Zoomer / dézoomer au curseur |
| Glisser droit d'un cadre | Zoomer sur la région sélectionnée |
| Clic droit / double-clic droit | Dézoomer (×1/1.2, le double-clic compte deux fois) |
| Double-clic sur l'en-tête de ligne d'une tache (tableau) | Zoomer sur cette tache (×2) |

Le menu **Aide raccourcis clavier** de la fenêtre répertorie aussi ces combinaisons.

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Menu Fichier

Ouvrez une image de diffraction. **Enregistrer** sauvegarde l'image affichée au format PNG ou EMF (métafichier amélioré). **Copier** la place dans le presse-papiers sous forme de bitmap ou de métafichier amélioré. Vous pouvez aussi charger une image par glisser-déposer. Les fichiers TIFF peuvent être non compressés ou compressés par LZW, Deflate (zip) ou PackBits. Pour un fichier Gatan DM3/DM4 étalonné en nm⁻¹, le logiciel sélectionne les électrons comme rayonnement et lit dans le fichier la tension d'accélération et la taille de pixel (nm⁻¹). La longueur de caméra est alors inutile.

**Enregistrer ▸ Candidate list (CSV)...** exporte les orientations candidates trouvées par l'indexation, et **Copier ▸ Candidate list (TSV)** place le même tableau dans le presse-papiers : une ligne par candidat × grain, avec le rang, l'indice de grain, le nom du cristal, les angles d'Euler ZXZ (°), les neuf éléments de la matrice de rotation, le résidu quadratique moyen (nm⁻²), le nombre de taches attribuées et les attributions tache → (hkl). Le CSV utilise toujours le point comme séparateur décimal ; le TSV se colle directement dans un tableur.

---

## Optique

![Optique](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.panel1.groupBoxOptics.png)

### Source incidente

Sélectionnez le type de rayonnement (rayons X / électron / neutron) et réglez l'énergie ou la longueur d'onde.

### Longueur de caméra / Taille de pixel

La longueur de caméra (mm) et la taille de pixel du détecteur (mm ou nm⁻¹). Lorsqu'un fichier Gatan DM étalonné en nm⁻¹ est chargé, la taille de pixel (nm⁻¹) est lue dans l'en-tête du fichier et la longueur de caméra n'est pas utilisée (le champ de longueur de caméra est désactivé tant que l'unité est nm⁻¹). Changer la longueur d'onde, la longueur de caméra ou l'unité de la taille de pixel conserve les positions des taches (pixels) et recalcule leurs distances *d* avec le nouvel étalonnage.

La position de la fenêtre et l'étalonnage (source, énergie, longueur de caméra, ainsi que l'unité et la valeur de la taille de pixel) sont conservés pour le prochain démarrage ; l'ouverture d'un fichier image qui contient un étalonnage les remplace. <!-- 261105Cl 監査: NumericBoxPixelSize_ValueChanged (8860d40)、FormMain.cs の保存・復元 (dc42de3) -->

**Afficher les anneaux de Debye** (désactivé par défaut) dessine les anneaux de Debye de chaque cristal sélectionné dans la fenêtre principale — chaque cristal dans sa propre couleur lorsque plusieurs sont sélectionnés —, centrés sur la tache directe et avec l'étalonnage actuel (longueur d'onde, longueur de caméra, taille de pixel) ; les anneaux des réflexions interdites par les règles d'extinction ne sont pas dessinés. **Afficher les cercles de guidage** (activé par défaut) dessine des cercles de guidage sur le cliché. <!-- 261106Cl 作者の決定 I10 -->

---

## Informations sur la tache

![Informations sur la tache](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.groupBoxSpot.png)

- **Détecter & ajuster les taches** repère les taches candidates aux minima locaux négatifs du laplacien de l'image, puis ajuste chaque pic.
- **Nombre** : Le nombre maximal de taches à détecter.
- **Plus proche voisin  >** fixe la distance seuil en pixels pour éliminer les doublons. Lors de la détection, les candidats situés à une distance inférieure ou égale au seuil sont rejetés. Après ajustement, les doublons à une distance strictement inférieure au seuil sont supprimés.
- **Rayon d'ajust.** : Le rayon (px) de la région circulaire utilisée pour ajuster le pic de chaque tache. Les pixels à l'intérieur de ce cercle sont ajustés par une fonction pseudo-Voigt.
- **Appliquer à tous** : Fixe le rayon d'ajustement de chaque tache à la valeur actuelle de **Rayon d'ajust.**.
- **Supprimer / Tout effacer** : Supprimer la tache sélectionnée, ou toutes les taches détectées.
- **Enregistrer** / **Copier** : Enregistrer le tableau des taches dans un fichier CSV, ou le copier dans le presse-papiers sous forme de texte séparé par des tabulations. Les deux fonctionnent même avec une seule tache. Le CSV utilise toujours le point comme séparateur décimal et peut être relu avec **Fichier ▸ Charger** (une image doit d'abord être chargée ; les taches s'ajoutent à celles déjà listées). Depuis la v.4.955, la première ligne du CSV commence par `Direct_v2` (`Direct_v2_mixed` si le tableau contient des taches lues dans un fichier plus ancien) ; les versions antérieures de ReciPro ne peuvent pas lire ces fichiers. Les CSV des versions antérieures (première ligne `Direct,`) restent lisibles, mais leurs A et η gardent l'ancienne définition (ils ne sont pas convertis ; réajustez les taches pour comparer les intensités). <!-- 261126Cl 作者の決定 11-26 (CSV の識別子) --> <!-- 261105Cl 監査: GetSpotListText / readCSV (7f65908) -->
- **Tout réajuster** : Réajuster les positions et les intensités de toutes les taches détectées.
- **Symboles** / **Numéros** : Afficher des symboles / des numéros sur les taches observées (tous deux activés par défaut).
- **Ajust. global** ajuste un modèle du fond sur toute l'image en prenant pour référence la tache du faisceau direct (000), à désigner au préalable. Le logiciel soustrait ensuite le fond et recalcule les intensités intégrées des taches sans modifier leur position ni leur forme (fonction expérimentale).
- **Donut** : Appliquer une soustraction de fond en forme d'anneau (expérimental) ; la case adjacente fixe la largeur (px) de l'anneau entourant chaque tache, dont la moyenne est soustraite comme fond local.
- **Détails tache** : Lorsque cette option est cochée, une fenêtre s'ouvre affichant des informations détaillées sur la tache actuellement sélectionnée.
- **Détails fonction** (désactivé à l'ouverture de la fenêtre) affiche un schéma de la fonction pseudo-Voigt bidimensionnelle et les paramètres utilisés dans le tableau des taches (x_0, y_0, H1, H2, θ, η, A, B_0, B_x, B_y). Pour un pic ajusté, A est l'intégrale sur tout le plan de la fonction pseudo-Voigt après soustraction du fond. **Ajust. global** et **Donut** remplacent A par la somme des intensités des pixels d'une région circulaire après soustraction du fond. Dans la fonction ajustée, A représente l'intensité intégrée totale et η la fraction de l'aire attribuable à la composante lorentzienne (0–1). Cette normalisation date de la v.4.955 (les versions antérieures utilisaient une autre échelle pour A et η). <!-- 261126Cl 作者の決定 11-26 (2D 擬 Voigt の正規化) -->

![Détails tache](../assets/cap-fr-auto/FormSpotIDv2Details.png)

---

## Index

![Index](../assets/cap-fr-auto/FormSpotIDV2.splitContainer1.groupBoxIndex.png)

- **Identifier les taches** : Exécute l'algorithme d'indexation pour trouver le cristal et l'axe de zone qui correspondent le mieux. Pendant l'exécution, un bouton **Arrêter** prend sa place et interrompt la recherche. Il faut une image chargée, au moins deux taches et au moins un cristal sélectionné dans la liste des cristaux de la fenêtre principale ; sinon, un message indique ce qui manque. Tant que Spot ID v2 est ouvert, la liste des cristaux de la fenêtre principale permet la sélection multiple. Le cristal sélectionné dans la fenêtre principale est utilisé avec les valeurs en cours d'édition (comme dans le simulateur de diffraction). <!-- 261105Cl 監査: buttonIdentifySpots_Click (494ef52)、FormMain.cs の複数選択 (4020433) -->
- **Erreur acceptable** : Tolérance relative sur la distance interréticulaire en % (0.1–10, 2 par défaut). Pour une valeur saisie de *p* %, la tolérance angulaire entre taches vaut ½ arcsin(*p*/100) rad (environ 0,573° pour la valeur par défaut de 2 %).
- **Ignorer les réflexions interdites** (désactivé par défaut ; diffraction électronique uniquement) : Lorsque cette option est cochée, toutes les réflexions systématiquement éteintes, y compris celles interdites par les axes hélicoïdaux et les plans de glissement, sont exclues des réflexions candidates. Lorsqu'elle est décochée, seules les extinctions dues au centrage du réseau (I, F, A, B, C, R) sont exclues, de sorte que les réflexions interdites par hélice/glissement qui peuvent apparaître par diffraction multiple restent candidates. Pour les rayons X et les neutrons, toutes les réflexions éteintes sont toujours exclues (traitement cinématique) ; la case est alors affichée cochée et grisée, et revient à son état précédent lorsque la source repasse aux électrons. <!-- 261106Cl 作者の決定 I4 -->
- **Grain unique / Grains multiples** : Recherche d'une orientation unique (monocristal), ou de plusieurs orientations (une région polycristalline / à grains multiples). Pour plusieurs grains, **Nb max. de grains** définit la limite supérieure du nombre de grains à rechercher.
- **Afficher l'axe de zone** / **Afficher le symbole** / **Afficher l'étiquette** : Superposer l'axe de zone ainsi que les symboles / étiquettes d'indices des taches calculées.
- **Affiner épaisseur & direction (SAED uniquement)** exige la source **Électrons**. Sinon, la barre d'état le signale et aucun calcul n'est lancé. <!-- 261105Cl 監査: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted (ed018ca) --> L'affinement compare les intensités observées des taches aux intensités calculées en théorie dynamique (ondes de Bloch) pour déterminer l'épaisseur de l'échantillon (nm) et la direction du faisceau pour le grain sélectionné. **Ondes diffractées** (1–2048, 400 par défaut) fixe le nombre de faisceaux demandé et **Plage angulaire de recherche** (mrad, 1–10, 2 par défaut) le rayon angulaire nominal de la recherche. L'affinement ne peut pas être interrompu. La fenêtre reste désactivée jusqu'à la fin du calcul et **Arrêter** ne s'applique qu'à **Identifier les taches**. Le logiciel explore les épaisseurs de 50 à 549 nm par pas de 1 nm et les directions incidentes dans un disque sur une grille carrée centrée sur l'orientation actuelle du grain (pas de 1/15 de la plage de recherche). Il retient le couple qui minimise Σ (I<sub>obs</sub> − a·I<sub>calc</sub>)² sur les taches indexées qui correspondent chacune à une seule réflexion calculée (a est le facteur d'échelle optimal). Au départ, le grain sélectionné doit correspondre au cristal de la fenêtre principale. Le grain est incliné pour aligner la direction optimale sur le faisceau, en conservant la rotation dans le plan. Si le même cristal est toujours sélectionné à la fin du calcul, son orientation est mise à jour dans la fenêtre principale et l'épaisseur est transmise au simulateur de diffraction. Toute modification de la structure cristalline ou de l'option d'absorption en cours de calcul invalide le résultat. La barre d'état indique l'épaisseur, l'inclinaison en mrad, le résidu et, si le résultat est appliqué à la fenêtre principale, l'axe de zone. Elle signale aussi si l'inclinaison retenue atteint ou dépasse l'angle spécifié, car l'optimum peut se trouver hors de la plage. Dans ce cas, relancez l'affinement (la recherche est alors centrée sur l'orientation affinée) ou élargissez la plage. <!-- 261105Cl 方位の精密化の実装に合わせて追記 (根拠: FormSpotIDV2.cs: ButtonRefineThicknessAndDirection_Click / Bethe_CbedCompleted) -->
- **Résultats** : Les meilleures correspondances sont affichées avec le nom du cristal, l'axe de zone [uvw] et les indices individuels des taches (hkl). La sélection d'une seule ligne de grain sélectionne aussi son cristal dans la fenêtre principale et y applique cette orientation. Le cristal n'est pas changé tant que la fenêtre principale contient des modifications non enregistrées dans la liste, et l'orientation n'est appliquée que si le cristal de la fenêtre principale est le même que celui identifié. <!-- 261105Cl 監査: bindingSourceGrains_CurrentChanged (I11) -->

---

## Voir aussi

- [Spot ID v1](10-spot-id.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Fenêtre principale](0-main-window.md)
- [Raccourcis clavier et souris](21-shortcuts.md)
