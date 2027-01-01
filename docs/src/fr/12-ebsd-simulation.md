# Simulation EBSD

Le **Simulateur EBSD** simule les figures de diffraction d'électrons rétrodiffusés (EBSD) — figures de Kikuchi — obtenues dans un microscope électronique à balayage (MEB). Il calcule la distribution angulaire/en énergie/en profondeur des électrons rétrodiffusés (BSE) au moyen d'une simulation Monte-Carlo, construit un **master pattern** dynamique (ondes de Bloch) du cristal et le projette sur le détecteur pour l'orientation actuelle du cristal. Une image EBSD expérimentale peut également être chargée et **indexée** : l'orientation qui l'explique le mieux est recherchée automatiquement ([Image expérimentale](#image-expérimentale)).

![Simulateur EBSD](../assets/cap-fr-auto/FormEBSD.png)

La fenêtre comporte trois colonnes.

- **À gauche** : conditions de simulation. Les onglets sélectionnent **Géométrie** (géométrie échantillon/détecteur et une vue 3D), **Distribution BSE** (distributions des électrons rétrodiffusés) et **Superpositions** (lignes de Kikuchi et autres annotations).
- **Au centre** : la figure EBSD (de Kikuchi) pour l'orientation actuelle du cristal. En dessous, les onglets sélectionnent **Image simulée** et **Image expérimentale**.
- **À droite** : le master pattern indépendant de l'orientation, dans les onglets **2D** et **3D**.

La barre d'état en bas affiche l'avancement du calcul et un résumé de son résultat. Survolez un message tronqué avec la souris pour l'afficher en entier.

---

## Menu Fichier

![Menu Fichier](../assets/cap-en-auto/FormEBSD.menuStripEBSD.fileToolStripMenuItem.png)

| Commande | Action |
|------|--------|
| **Charger une image expérimentale...** (<kbd>CTRL</kbd>+<kbd>O</kbd>) | Charger un fichier TIFF, PNG, BMP ou JPEG comme image EBSD expérimentale. Vous pouvez aussi le déposer sur la fenêtre (voir [Image expérimentale](#image-expérimentale)). |
| **Charger le master pattern...** / **Enregistrer le master pattern...** | Même effet que **Charger** / **Enregistrer** sous le master pattern (voir [Master pattern](#master-pattern)) |
| **Enregistrer la vidéo du master pattern...** | Même effet que **Enregistrer la vidéo** dans l'onglet **3D** du master pattern |
| **Enregistrer le motif EBSD...** (<kbd>CTRL</kbd>+<kbd>S</kbd>) / **Copier le motif EBSD** | Même effet que **Enregistrer** / **Copier** au-dessus de la figure EBSD |
| **Fermer** | Fermer la fenêtre |

---

## Raccourcis clavier et souris

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser-gauche la figure près du centre | Incliner le cristal |
| Glisser-gauche dans la zone extérieure de la figure | Faire tourner le cristal |
| Molette vers le haut / bas sur la figure | Zoomer (×2) / dézoomer (×1/2) au niveau du curseur |
| Clic droit / glisser un rectangle avec le bouton droit sur la figure | Dézoomer (×1/1.2) / zoomer sur le rectangle |
| Double-clic sur la figure | Sélectionner la sous-cellule du détecteur sous le curseur et afficher ses statistiques (hors du détecteur : annuler la sélection ; tant que la sélection **Axe de zone** est activée : ajouter un axe de zone ; voir [Sélection des axes de zone](#zone-axis-picking)) |
| Déposer une image sur la fenêtre ou <kbd>CTRL</kbd>+<kbd>O</kbd> | Charger l'image EBSD expérimentale |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Enregistrer la figure EBSD (même effet que **Enregistrer** au-dessus de la figure) |
| Glisser-gauche dans une vue 3D (géométrie / sphère du master) | La faire pivoter |
| Glisser-droit, ou molette de la souris, sur une vue 3D | Zoomer |
| <kbd>CTRL</kbd> + double-clic droit sur une vue 3D | Basculer entre orthographique / perspective |
| Glisser / molette sur le master pattern 2D | Déplacer / zoomer l'image |

Le menu **Aide raccourcis clavier** de la fenêtre affiche la même liste. Les vues 3D utilisent la [navigation de vue](21-shortcuts.md) standard de ReciPro (déplacement désactivé).

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Déroulement

Appuyer sur **Créer le master pattern** exécute les étapes suivantes dans l'ordre.

1. **Simulation Monte-Carlo des BSE**. À partir de la composition et de la masse volumique du cristal, de la tension d'accélération et de l'inclinaison de l'échantillon, la simulation suit 5 millions d'électrons incidents dans l'échantillon. Elle utilise les sections efficaces de Mott (NIST) pour la diffusion élastique et un modèle de réponse diélectrique pour la diffusion inélastique. On obtient la distribution conjointe *profondeur de la source de rétrodiffusion × direction de sortie × énergie de sortie* des électrons rétrodiffusés.
2. **Sélection automatique des plages**. Cette distribution détermine les plages d'énergie et de profondeur du calcul dynamique. La borne supérieure en énergie est l'énergie incidente. La borne inférieure s'obtient en retranchant de celle-ci environ le 95e centile des pertes d'énergie. La profondeur est la longueur du trajet de la source à la surface, mesurée dans la direction de sortie (profondeur de la source ÷ cos χ, où χ est l'angle entre cette direction et la normale à la surface de l'échantillon). La plage s'étend jusqu'au 99,9e centile des longueurs de trajet des électrons qui atteignent le détecteur, arrondi par excès à deux chiffres significatifs. Elle se divise en 40 pas inégaux, plus fins près de la surface.
3. **Construction du master pattern**. Pour chaque énergie et chaque profondeur, la méthode des ondes de Bloch donne l'intensité diffractée des électrons rétrodiffusés dans chaque direction, enregistrée sur une grille à mailles d'égale aire (Roşca–Lambert).
4. **Projection sur le détecteur et pondération**. Pour l'orientation actuelle du cristal, le logiciel lit dans le master pattern l'intensité dans la direction de chaque pixel du détecteur. Si la pondération par les BSE est activée, il combine les contributions selon la distribution des directions de sortie, des énergies et des profondeurs de source.

Voir [Calcul EBSD](appendix/a3-bloch-wave/ebsd.md) pour la théorie. Les plages d'énergie et de profondeur peuvent aussi être saisies à la main (**Plages d'énergie et de profondeur automatiques (MC)** dans [Paramètres de simulation dynamique](#paramètres-de-simulation-dynamique)).

---

## Géométrie

### Conditions SEM & échantillon

![Conditions SEM & échantillon](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Énergie** : énergie des électrons incidents (keV). La valeur est conservée pour le prochain démarrage.
- **Long. d'onde** : longueur d'onde des électrons, liée à **Énergie**. **Unit** sélectionne Å ou nm.
- **Inclinaison de l'échantillon** : angle d'inclinaison de l'échantillon (typiquement −70°). La forte inclinaison augmente le rendement en électrons rétrodiffusés. Sa modification efface les résultats Monte-Carlo (les distributions BSE et leurs poids ; relancez **Simuler**) ; le master pattern ne dépend pas de l'inclinaison et est conservé.

### Géométrie EBSD

![Géométrie EBSD](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Le détecteur (écran luminescent) est un rectangle défini par un nombre de pixels et une taille de pixel.

- **Taille et inclinaison** : **Inclinaison** est l'inclinaison de l'écran du détecteur (°), mesurée depuis le plan horizontal (perpendiculaire au faisceau) : 0° = écran horizontal, 90° = écran vertical (valeur par défaut). **Largeur** et **Hauteur** sont le nombre de pixels.
- **Résolution** : la taille physique d'un pixel du détecteur (mm/px).
- **Coordonnées du centre détecteur** : position **X**, **Y**, **Z** du centre du détecteur par rapport au point d'impact du faisceau (mm), dans le repère du microscope (laboratoire). **Y** est le décalage horizontal perpendiculaire à la fois au faisceau (Z) et à l'axe d'inclinaison de l'échantillon (X), et non une direction dans la surface inclinée de l'échantillon. Y et Z, avec l'inclinaison, déterminent la longueur de caméra ; X est le décalage gauche-droite.

![Géométrie 3D](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La vue 3D montre cette géométrie. La plaque grise est l'échantillon, la plaque rectangulaire verte est le détecteur, et le **+Z (=beam)** violet est le faisceau incident. Les axes cristallins **a / b / c** (fixés à l'échantillon) sont également affichés. Les boutons **Vue à vol d'oiseau**, **Normale à la surface**, **Axe X (axe de rotation)** et **Axe Z (faisceau)** alignent la vue sur des directions standard. Voir [Annexe A1. Systèmes de coordonnées](appendix/a1-coordinate-system/2-diffraction.md) pour les définitions des systèmes de coordonnées.

---

## Distribution BSE

![Distribution BSE](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

Les distributions des électrons rétrodiffusés issues du Monte-Carlo. **Simuler** les recalcule. Pendant qu'un Monte-Carlo tourne (y compris la première étape de **Créer le master pattern**), un autre ne peut pas être lancé ; attendez ou appuyez sur **Arrêter**.

- Le **stéréonet** montre la distribution angulaire des électrons rétrodiffusés sous forme d'histogramme des directions de sortie. Son centre correspond à la normale à la surface. Le contour jaune délimite la région couverte par le détecteur. **Tracer les axes** superpose les axes du cristal. **Résolution** règle la résolution angulaire nominale de l’histogramme. Le rayon de la projection équivalente est divisé en parts égales. La largeur angulaire des classes varie donc selon la position. **Min**, **Max** et **Couleur** règlent l'échelle de couleurs.
- **ΔE (keV)** : distribution de la perte d'énergie des électrons rétrodiffusés.
- **Profondeur (nm)** : distribution de la profondeur de source des électrons rétrodiffusés détectés, telle que définie par **Profondeur de la source (MC)** (par défaut : le dernier événement de diffusion inélastique). La même définition pondère le master pattern.

Ces distributions sont calculées par le même moteur Monte-Carlo que [Trajectoires électroniques](8-electron-trajectory.md) et servent à pondérer le master pattern. Changer de cristal ou de tension d'accélération les efface ainsi que le master pattern (un changement effectué pendant que la fenêtre est fermée prend effet à sa réouverture). Double-cliquez sur le graphe **ΔE** ou **Profondeur** pour copier ses valeurs dans le presse-papiers sous forme de texte (x et y, séparés par des tabulations).

---

## Superpositions

![Superpositions](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

Règle les annotations dessinées sur la figure EBSD.

- **Couleur de fond** : couleur de fond.
- **Contour du détecteur** : le contour du détecteur. **Afficher le cadre** (le rectangle jaune au bord du détecteur) / **Afficher le maillage** (grille de division).
- **Afficher les lignes de Kikuchi** : dessiner les lignes de Kikuchi. **Largeur de ligne** / **Couleur**, et **Appliquer les facteurs de structure à l'intensité des lignes de Kikuchi** (plus la réflexion est faible, plus la couleur de la ligne se rapproche de celle du fond).
- **Critères des lignes de Kikuchi** détermine les lignes à tracer. **Facteur de structure** retient les *N* premières réflexions par module décroissant du facteur de structure (champ **Max.**), ainsi que les réflexions équivalentes par symétrie qui suivent immédiatement la dernière retenue. **Seuil 1/d** retient celles dont 1/d est inférieur au seuil (nm⁻¹).
- **Afficher les indices des lignes de Kikuchi** : afficher les indices des lignes de Kikuchi (bandes).
- **Afficher les indices d'axes de zone** : afficher les indices des axes de zone.
- **Paramètres de texte** : **Taille du texte** / **Couleur** des étiquettes d'indices.

---

## Master pattern

![Master pattern](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Le master pattern est l'intensité de diffraction rétrodiffusée sur toutes les directions, calculée à l'avance avec **Créer le master pattern** (**Arrêter** interrompt le calcul et conserve le master pattern précédent, sauf si la mémoire ne suffit pas pour les deux).

Si un site atomique n'a pas de paramètre de déplacement atomique (B non défini ou pratiquement nul), le calcul Monte-Carlo et le master pattern utilisent pour ce site un B isotrope de 0,5 Å² (les sites dotés de paramètres anisotropes (Bij) restent inchangés). Avec B = 0, ces sites ne produiraient aucune absorption due à la diffusion thermique diffuse, et si tous les sites avaient B = 0, le master pattern avec **Source non locale** serait vide. Le cristal lui-même n'est pas modifié. La barre d'état affiche une note telle que *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, et les noms des sites sont conservés dans le fichier de master pattern enregistré. Si vous connaissez les valeurs réelles, saisissez-les dans la fenêtre principale.

**Compléter B** écrit B = 0,5 Å² dans le cristal lui-même, afin que les autres calculs l'utilisent aussi (affiché seulement si de tels sites existent). Ce n'est pas nécessaire pour l'EBSD seule. Confirmer par **OK** efface le master pattern actuel et les résultats Monte-Carlo ; **enregistrez donc d'abord le master pattern si vous voulez le conserver.**

**Enregistrer** écrit le master pattern actuel dans un fichier (`*.rpmp`, ReciPro master pattern), et **Charger** lit ce fichier sans reconstruire le master pattern. Le fichier contient aussi le cristal et, s'ils sont disponibles, les électrons de la simulation Monte-Carlo (environ 0,6 à 0,8 Go avec une grille de 512). Il doit avoir été créé pour le même cristal (maille, atomes et B) et la même tension d'accélération. En cas d'écart, le logiciel en indique la cause, et vous pouvez choisir d'ajouter le cristal du fichier à la liste des cristaux, de régler la tension d'accélération et de charger le fichier. Si l'inclinaison de l'échantillon, le seuil d'énergie, les conditions du transport des électrons et le nombre d'électrons incidents sont aussi identiques, le résultat Monte-Carlo est réutilisé.

Les fichiers enregistrés avec des versions antérieures restent lisibles, avec les limites suivantes. Le cristal d'un fichier enregistré avec la v.4.954 ou une version antérieure ne peut pas être restauré ; sélectionnez le même cristal avant le chargement. Pour les fichiers enregistrés avec la v.4.957 ou une version antérieure, la simulation Monte-Carlo est relancée. Un fichier calculé avec une ancienne version du modèle physique conserve ses valeurs (par exemple, les fichiers antérieurs à la v.4.955 utilisent les facteurs de diffusion élastique de Peng au lieu de ceux de Kirkland), et la barre d'état affiche un avertissement ; reconstruisez le master pattern pour utiliser le modèle actuel.

- Onglet **2D** : projection équiaire (de Lambert) d'un hémisphère. **Hémisphère** sélectionne l'hémisphère projeté (+Z / −Z).
- Onglet **3D** : une sphère sur laquelle l'intensité est mappée. Elle peut être pivotée à la souris, et un encart en haut à gauche montre les axes cristallins synchronisés (a/b/c). **Étiquettes d'axes** / **Flèches d'axes** activent/désactivent les étiquettes/flèches, et **Vue selon** regarde le long de l'axe de zone [u v w] saisi à côté.
- Curseurs **Énergie** / **Profondeur** : sélectionnent la tranche d'énergie/de profondeur à prévisualiser.
- L'une ou l'autre vue peut être envoyée dans le presse-papiers avec **Copier**.
- **Enregistrer la vidéo** (onglet **3D**) : enregistre une vidéo (MP4) du master pattern sphérique en rotation. La direction de rotation, la vitesse, la durée, etc. se règlent dans la même boîte de dialogue « Movie setting » que dans le [Visualiseur de structure](5-structure-viewer.md#menu-fichier). L'orientation du cristal n'est pas modifiée.

![Master pattern, onglet 3D](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Paramètres de simulation dynamique

![Paramètres de simulation dynamique](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Nombre d'ondes diffractées** : nombre de faisceaux diffractés demandé pour le calcul par ondes de Bloch (32 par défaut). Les positions et les largeurs des bandes découlent de la géométrie et se voient déjà avec peu d'ondes. Les intensités des bandes en demandent bien davantage : dans un essai sur Si à 20 keV, 32 ondes s'écartaient jusqu'à 27 % de la **Correction des faisceaux faibles** détaillée, et 64 ondes encore jusqu'à 26 %. Pour comparer des intensités, augmentez le nombre jusqu'à plusieurs centaines et vérifiez que le résultat ne change plus.
- **Grille** : résolution de la grille du master pattern (pixels par côté, 64–8192 ; par défaut 384). Une grille plus fine montre des lignes plus fines et des bords de bande plus nets, mais le temps de calcul et la mémoire du master pattern croissent comme le carré de cette valeur. Pour les cristaux de basse symétrie ou lorsque la mémoire est limitée, utilisez 256, qui demande environ la moitié du temps de 384. Avec les 16 énergies × 40 profondeurs par défaut, la mémoire nécessaire est d'environ 31 Go à 2048, 118 Go à 4096 et 466 Go à 8192 ; réduisez le nombre de pas en énergie et en profondeur pour de telles grilles. Si la mémoire est insuffisante, la barre d'état affiche « MasterPattern failed ».
- **Plages d'énergie et de profondeur automatiques (MC)** (activé par défaut) : tant que la case est cochée, le Monte-Carlo fixe les deux plages ci-dessous (voir [Déroulement](#déroulement)) et leurs champs sont en lecture seule. Décochée, le master pattern est construit avec les plages saisies dans les champs. Les plages inutilisables sont refusées, et un message indique le motif et les valeurs : borne inférieure qui atteint ou dépasse la borne supérieure, énergie supérieure à l'énergie incidente, borne supérieure en énergie inférieure à la borne inférieure automatique, ou borne inférieure en profondeur qui atteint ou dépasse la borne supérieure automatique. Le réglage et les plages saisies sont conservés pour le prochain démarrage.
- **Énergie … à … pas …** : plage d'énergie et pas intégrés (keV).
- **Profondeur … à … pas …** : plage de profondeur et pas intégrés (nm), la profondeur étant mesurée le long du trajet de sortie. En mode automatique, les profondeurs ne sont pas équidistantes ; les champs indiquent à titre de repère la première profondeur, la borne supérieure et le premier intervalle. Les plages saisies donnent des profondeurs régulièrement espacées du pas choisi.
- **Absorption non locale** : calcule séparément pour chaque direction l'affaiblissement des ondes électroniques dans le cristal par la diffusion thermique diffuse. L'intensité du master pattern ne change généralement pas de plus de 0,5 %, mais le calcul est beaucoup plus long (voir [Modèles de source de rétrodiffusion et d'absorption](appendix/a3-bloch-wave/ebsd.md#modèles-de-source-de-rétrodiffusion-et-dabsorption)).
- **Source non locale** (active par défaut) : remplace la source de rétrodiffusion localisée aux sites atomiques par la forme non locale du potentiel absorbant (U'_back intégré sur l'hémisphère arrière). Les deux utilisent la même section efficace physique ; aucun fond n'est ajouté.
- **Correction des faisceaux faibles** (pour la recherche ; **Aucune** par défaut) : prend en compte les faisceaux diffractés faibles que le calcul classique néglige. Le tableau donne l'erreur maximale de l'intensité et le temps par rapport à **Aucune** avec 32 ondes (Si, 20 keV).

    | Réglage | Nombre d'ondes de base | Erreur | Temps |
    |---|---|---|---|
    | Aucune | 32 | 27 % | 1 |
    | Légère | 32 (fixe) | 3 % | environ 25× |
    | Détaillée | 300 (modifiable avec **Nombre d'ondes diffractées**) | 0,3 % | environ 400× |

    - Les cristaux très diffusants demandent plus d'ondes. Pour MnAl à 14 keV, l'erreur dans certaines directions atteignait 13 % avec 300 ondes et 1 % avec 600.
    - L'ensemble du cliché devient environ 12 % plus clair pour Si ; le contraste des bandes de Kikuchi ne change presque pas.
    - Indisponible si **Absorption non locale** est activée ou si **Source non locale** est désactivée. Si la mémoire ne suffit pas pour une grande maille, le calcul classique est utilisé et la barre d'état l'indique. Le fichier du master pattern enregistre la méthode utilisée.
    - Les résultats diffèrent d'au plus 0,07 % selon le type de processeur.
- **Profondeur de la source (MC)** : quel événement Monte-Carlo définit la profondeur de la source cohérente de rétrodiffusion utilisée pour la pondération (énergie × profondeur) : le dernier événement inélastique (défaut), le dernier événement de transport de tout type, ou la dernière décohérence. Dans ce dernier cas, un événement ne réinitialise la source que s'il est assez localisé pour laisser dans l'échantillon l'information « quel atome » : les élastiques avec la probabilité thermique diffuse 1 − exp(−2B s²) du facteur de Debye–Waller (la diffusion de Bragg cohérente, déjà comprise dans les ondes de Bloch, non), les inélastiques toujours pour les excitations de cœur ou à forte perte et, pour les excitations de valence, seulement avec la fraction dont le transfert d'impulsion dépasse la coupure plasmon q_c = ω_p/v_F. Une source plus superficielle porte une modulation de Kikuchi plus faible : cette option fixe donc le fond diffus par le seul transport, sans paramètre libre.
- **Le contraste décroît avec la perte d'énergie** (activé par défaut) : les électrons qui ont perdu beaucoup d'énergie contribuent peu au contraste des bandes de Kikuchi nettes. Pour le représenter, le contraste de Kikuchi de chaque tranche d'énergie est multiplié par $A(E) = \exp[-(E_0 - E)/E_c]$, où $E_0$ est l'énergie du faisceau et $E$ l'énergie de sortie, et la part perdue est reportée sur un fond uniforme, ce qui préserve l'intensité moyennée sur les directions. Lors d'un essai sur Si004 à 20 kV sans cette correction, les bandes étaient environ 12 % plus larges qu'avec des électrons monochromatiques d'énergie $E_0$.
    - $E_c$ est un paramètre effectif, pas une constante du matériau ; plus il est faible, plus l'atténuation est forte. La valeur par défaut est de 0,8 keV avec la distribution gaussienne des énergies et de 0,9 keV (provisoire) avec l'histogramme, toutes deux fondées sur les largeurs de bande d'une figure de Si mesurée à 20 kV (Si004).
    - Les valeurs étalonnées dépendent du matériau et des réflexions retenues (environ 0,43–0,71 keV pour la botallackite). Pour comparer quantitativement des largeurs de bande, réétalonnez $E_c$ à chaque changement de grille en énergie ou en profondeur, de méthode de synthèse ou de critère d'évaluation.
    - L'état de la case est conservé pour le prochain démarrage, mais pas $E_c$.
- **Couche amorphe de surface** : épaisseur (nm ; 0 désactive l'option) d'une couche superficielle non cristalline (oxyde natif, contamination, dommages dus au polissage ou à l'amincissement ionique). Les électrons dont la source se situe dans cette couche sont supposés ne former aucune bande de Kikuchi et ajouter un fond uniforme. Sous la couche, les profondeurs de source sont mesurées à partir de l'interface entre le cristal et la couche. Le modèle de transport à travers la couche utilise par approximation la composition et la masse volumique du cristal.
- **Pondérer par la réponse du luminophore** (activé par défaut, E_dead = 2 keV) pondère chaque électron simulé par le rendement lumineux du luminophore, φ(E) = max(0, E − E_dead). Sans pondération, chaque électron compte pour une unité. Les électrons les plus énergétiques quittent l'échantillon incliné de préférence vers l'avant. La pondération réduit donc le gradient d'intensité de haut en bas du cliché (pour Si à 20 kV, le rapport passe d'environ 2,5 à 1,7) et réduit légèrement la luminosité des axes de zone. Désactivez cette option pour un détecteur direct à comptage d'électrons. E_dead est le seuil en énergie dû à la couche morte du luminophore. Il est généralement compris entre 0 et 3 keV pour un écran P43 aluminisé.
- **Filtre en énergie  E >** (keV, 0 par défaut = désactivé) : filtre passe-haut idéal en énergie devant le détecteur. Les électrons dont l'énergie de sortie est inférieure ou égale au seuil sont exclus. Un seuil supérieur ou égal à l'énergie incidente désactive le filtre.
- **Distribution d'énergie par histogramme MC** (désactivé par défaut) : utilise l'histogramme Monte-Carlo brut de l'énergie de sortie dans chaque classe de direction. Décochée, une gaussienne asymétrique est utilisée à la place ; elle peut sous-estimer le pic près de l'énergie du faisceau d'un facteur 2 à 3 et faire paraître les bandes plus larges. Cochée, le facteur A(E) de **Le contraste décroît avec la perte d'énergie** est aussi évalué à l'énergie de sortie de chaque électron, et E_c passe à 0,9 keV sauf si vous l'avez modifié.

Les six réglages de **Profondeur de la source (MC)** à **Distribution d'énergie par histogramme MC** peuvent être modifiés sans relancer la simulation Monte-Carlo ni reconstruire le master pattern.

---

## Figure EBSD

![Motif EBSD](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

La figure EBSD (à bandes de Kikuchi) pour l'orientation actuelle du cristal. La barre au-dessus contrôle ce qui est dessiné et la manière dont la figure est copiée.

- **EBSD dynamique** : projette le master pattern construit sur le détecteur ; décoché, seul le fond subsiste.
- **Superpositions** : dessine les lignes de Kikuchi, les indices et le contour du détecteur configurés dans l'onglet **Superpositions**.
- **Image expérimentale** : superpose l'image expérimentale chargée (voir ci-dessous).
- **Inverser G-D** : effectue une symétrie gauche-droite de la figure et de toutes ses superpositions. Décoché (par défaut), il s'agit de la vue depuis le détecteur vers l'échantillon ; ne le cochez que si votre image expérimentale a la chiralité opposée.
- **Résolution** (mm/px) et **Taille (L×H)** (px) : résolution et taille de la vue affichée.
- **Enregistrer** : enregistre la figure dans un fichier, selon la plage et la résolution sélectionnées à côté. Le format (PNG / TIFF / EMF / SVG / PDF) se choisit dans la boîte de dialogue d'enregistrement. EMF, SVG et PDF conservent les lignes de Kikuchi et les étiquettes d'indices sous forme vectorielle.
    - **Pattern values (\*.csv)** écrit les intensités brutes sur la grille de pixels du détecteur. Ses lignes d'en-tête `#` consignent les conditions (cristal, trame et taille de pixel du détecteur, tension, inclinaisons du détecteur et de l'échantillon en degrés, X/Y/Z du détecteur, …) ainsi que le minimum et le maximum.
    - Un TIFF est écrit en niveaux de gris 16 bits lorsque la plage est **Détecteur**, que **EBSD dynamique** est affiché et qu'aucune image expérimentale n'est superposée. La figure est ramenée linéairement de son propre minimum–maximum à 0–65535 (la barre d'état indique les deux valeurs), et les **Superpositions** sont omises. Utilisez l'export csv si des valeurs absolues sont nécessaires.
- **Copier** : copie la figure dans le presse-papiers, selon la plage et le format sélectionnés à côté.
    - **Vue actuelle** copie la zone actuellement affichée (avec son déplacement et son zoom) ; **Détecteur** copie uniquement la zone du détecteur, sans le cadre jaune.
    - **emf** conserve les lignes de Kikuchi et les étiquettes d'indices sous forme vectorielle ; **bmp** rastérise l'ensemble.
    - **Adapter à la résolution du détecteur** copie un pixel d'image par pixel du détecteur. Si la case est décochée, la copie se fait à la résolution de l'écran. Dans les deux cas, si le grand côté dépasse 4096 px, l'image est réduite à cette limite.

### Image simulée

Tant que le premier master pattern n'est pas construit, la pondération BSE, la sélection de l'énergie et de la profondeur ainsi que les réglages de luminosité, de contraste et de couleur sont désactivés.

- **Avec les distributions angulaires/énergétiques BSE** (activé par défaut) : compose la figure par pondération avec la distribution des BSE (énergie, profondeur, direction) au lieu d'afficher une seule tranche.
- **Énergie** / **Profondeur** : lorsque l'option ci-dessus est désactivée, sélectionne la tranche d'énergie/de profondeur à afficher.
- **Luminosité** (**Min** / **Max**), **Contraste**, **Polarité**, **Couleur** : la luminosité fixe les points noir et blanc en pourcentage de la plage d'affichage. Le contraste fixe la largeur de cette plage, le centre restant fixe : 0 correspond à la plage d'intensité de la figure elle-même, −1 est dix fois plus large et +1 un dixième. La polarité et l'échelle de couleurs sont aussi réglables.
- **Aplanir le fond** (**FWHM**, px ; inactif par défaut, 100 px) : soustrait à la figure une copie d'elle-même floutée par une gaussienne, retirant le fond lentement variable pour comparer bandes et axes de zone à un cliché expérimental corrigé du fond. La largeur à mi-hauteur est donnée en pixels du détecteur et ne dépend pas du zoom. Agit sur l'image affichée et l'export PNG/TIFF ; l'export CSV garde les valeurs brutes.

### Image expérimentale

![Image expérimentale](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Déposez un fichier image EBSD (TIFF, PNG, BMP ou JPEG ; les TIFF 16 bits sont lus en pleine profondeur) n'importe où sur la fenêtre pour le charger comme figure expérimentale. Elle est dessinée sur la zone du détecteur, au-dessus de la figure simulée et sous les lignes de Kikuchi. **Largeur** et **Hauteur** du détecteur prennent la taille de l'image, de sorte qu'un pixel du détecteur correspond à un pixel de l'image (**Résolution** reste inchangée).

- **Luminosité** (**Min** / **Max**), **Contraste** : mêmes réglages que pour l'[image simulée](#image-simulée), n'agissant que sur l'image expérimentale.
- **Aplanir le fond** (**FWHM**, px ; désactivé par défaut, 100 px) : même correction du fond que pour la figure simulée, appliquée à l'image expérimentale. Les curseurs de luminosité agissent alors sur les valeurs aplanies.
- **Ajuster à l'image** règle **Min**, **Max** et **Contraste** de la figure simulée pour afficher les 2e et 98e centiles de sa distribution d'intensité aux mêmes niveaux de gris que ceux de l'image expérimentale. Les orientations n'ont pas besoin de coïncider, et quelques pixels brillants sur les axes de zone ou des valeurs aberrantes ont peu d'effet. **Polarité**, **Couleur** et les deux réglages **Aplanir le fond** restent inchangés. Avant de cliquer, activez donc l'aplanissement pour les deux images ou désactivez-le pour les deux.
- **Opacité** : opacité de l'image superposée, de 0 (invisible) à 100 % (opaque).

L'orientation peut être recherchée par l'un des deux moteurs.

- **Recherche Radon** : compare des modèles cinématiques de bandes de Kikuchi à la carte de Radon (détection de droites) de l'image expérimentale. Elle fonctionne sans master pattern ; s'il en existe un, le classement des candidats combine le score de Radon et la ZNCC robuste (corrélation croisée normalisée à moyenne nulle) avec la figure simulée.
- **Recherche par dictionnaire** génère, à partir du master pattern, des figures pour une grille d'orientations, les compare à l'image expérimentale par ZNCC robuste et classe les candidats d'après le score de Radon et la ZNCC. Un master pattern est indispensable.

**Rechercher les orientations candidates** lance la méthode choisie et affiche jusqu'à 10 candidats, le meilleur en tête. Si un master pattern est disponible, l'orientation du premier candidat est ensuite affinée par corrélation d'images. L'image n'a pas besoin de correction du fond : avant la recherche et avant **Calibrer la géométrie**, elle est divisée par son fond lisse. Le réglage **Aplanir le fond** n'influe pas sur le résultat.

Avec **+ géométrie**, la recherche porte aussi sur la position du détecteur : X à ±3 mm et Z à ±12 mm près, Y étant ajusté pour les meilleurs candidats. À utiliser si la position du détecteur peut être fausse de quelques mm. Un master pattern est indispensable et la recherche dure beaucoup plus longtemps. La sélection d'un candidat applique alors aussi sa position du détecteur.

| Colonne | Signification |
|---------|---------------|
| **#** | Rang (0 = le meilleur) |
| **Score** | Valeur *z* de l'évidence de bandes Radon |
| **Bands** | Bandes appariées / bandes prédites dans le champ de vision (recherche Radon uniquement, 0/0 pour la recherche par dictionnaire) |
| **ZNCC** | Corrélation avec la figure simulée |
| **Strong bands (hkl)** | Indices des bandes appariées (recherche Radon uniquement) |

**Un clic sur une ligne applique l'orientation à l'ensemble du programme**, y compris à la figure simulée et à toutes les autres fenêtres.

### Sélection des axes de zone {#zone-axis-picking}

L'orientation peut aussi être trouvée à partir d'intersections de bandes (axes de zone) pointées à la main sur l'image expérimentale.

- **Axe de zone** : active la sélection. Un double-clic gauche sur la figure ajoute un point. Un clic gauche sélectionne, et <kbd>CTRL</kbd> + clic droit supprime, le point situé à moins de 5 pixels écran. Le point sélectionné est en jaune, les autres sont en cyan, et tous sont numérotés.
- **[u v w]** : l'indice d'axe de zone du point sélectionné. Laissez 0 0 0 pour que la recherche l'attribue ; saisir un indice contraint la recherche (utile pour les cristaux de basse symétrie et les axes d'indices élevés).
- **+ géométrie** : optimise le centre du détecteur (X, Y, Z, mm) en même temps que l'orientation, en minimisant le résidu en pixels entre les positions prédites et pointées des axes de zone. Il faut au moins 4 points attribués ; la sélection d'un candidat applique alors aussi le centre du détecteur.
- **Rechercher** : recherche les orientations qui expliquent les axes de zone pointés. Il faut au moins 2 points, mais deux peuvent laisser plusieurs candidats ; trois suffisent généralement. La tolérance angulaire est de 2°, puis de 5° si rien n'est trouvé. Jusqu'à 10 candidats sont écrits dans le même tableau de candidats.
- **Effacer** : supprime tous les points pointés, les indices saisis et les candidats de la dernière recherche par axes de zone (sans annulation). Le chargement d'une nouvelle image expérimentale a le même effet.

**Calibrer la géométrie** affine la géométrie du détecteur — centre de la figure (PC) et distance du détecteur (DD) — en alternance avec l'orientation, en maximisant la ZNCC entre les figures simulée et expérimentale. Cette fonction exige le master pattern. L'inclinaison et le côté (+Y ou −Y) du détecteur sont conservés, et le résultat est écrit dans les champs **Coordonnées du centre détecteur** X/Y/Z. Si le déplacement du centre de la figure reste assez faible pendant le balayage du faisceau du MEB, l'étalonnage effectué au début de l'expérience peut servir pour toute une série d'images.

---

## Voir aussi

- [Trajectoires électroniques](8-electron-trajectory.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Annexe A1. Systèmes de coordonnées](appendix/a1-coordinate-system/2-diffraction.md)
