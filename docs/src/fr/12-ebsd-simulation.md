# Simulation EBSD

Le **Simulateur EBSD** simule les figures de diffraction d'électrons rétrodiffusés (EBSD) — figures de Kikuchi — obtenues dans un microscope électronique à balayage (MEB), à l'aide de calculs de théorie dynamique. Il calcule la distribution angulaire/en énergie/en profondeur des électrons rétrodiffusés (BSE) au moyen d'une simulation Monte-Carlo, construit un **master pattern** dynamique (ondes de Bloch) du cristal et le projette sur le détecteur pour l'orientation actuelle du cristal. Une image EBSD expérimentale peut également être chargée et **indexée** : l'orientation qui l'explique le mieux est recherchée automatiquement ([Image expérimentale](#image-expérimentale)).

![Simulateur EBSD](../assets/cap-fr-auto/FormEBSD.png)

La fenêtre comporte trois colonnes.

- **À gauche** : conditions de simulation. Les onglets sélectionnent **Géométrie** (géométrie échantillon/détecteur et une vue 3D), **Distribution BSE** (distributions des électrons rétrodiffusés) et **Superpositions** (lignes de Kikuchi et autres annotations).
- **Au centre** : la figure EBSD (de Kikuchi) pour l'orientation actuelle du cristal. En dessous, les onglets sélectionnent **Image simulée** et **Image expérimentale**.
- **À droite** : le master pattern indépendant de l'orientation, dans les onglets **2D** et **3D**.

La barre d'état en bas affiche l'avancement du calcul en cours et un résumé de son résultat. Si la fenêtre est étroite, un long message est tronqué au bord droit ; survolez-le avec la souris pour afficher le message complet.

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

La vue centrale de la figure EBSD (de Kikuchi) et les vues du master pattern situées à droite réagissent à différentes actions de la souris.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| Glisser-gauche la figure près du centre | Incliner le cristal |
| Glisser-gauche dans la zone extérieure de la figure | Faire tourner le cristal |
| Molette vers le haut / bas sur la figure | Zoomer (×2) / dézoomer (×1/2) au niveau du curseur |
| Clic droit / glisser un rectangle avec le bouton droit sur la figure | Dézoomer (×1/1.2) / zoomer sur le rectangle |
| Double-clic sur la figure | Sélectionner la sous-cellule du détecteur sous le curseur et afficher ses statistiques (tant que la sélection **Zone axis** est activée : ajouter un axe de zone ; voir [Sélection des axes de zone](#zone-axis-picking)) |
| Déposer une image sur la fenêtre ou <kbd>CTRL</kbd>+<kbd>O</kbd> | Charger l'image EBSD expérimentale |
| <kbd>CTRL</kbd>+<kbd>S</kbd> | Enregistrer la figure EBSD (même effet que **Enregistrer** au-dessus de la figure) |
| Glisser-gauche dans une vue 3D (géométrie / sphère du master) | La faire pivoter |
| Glisser-droit, ou molette de la souris, sur une vue 3D | Zoomer |
| <kbd>CTRL</kbd> + double-clic droit sur une vue 3D | Basculer entre orthographique / perspective |
| Glisser / molette sur le master pattern 2D | Déplacer / zoomer l'image |

Le menu **Aide raccourcis clavier** de la fenêtre répertorie aussi ces combinaisons.

Les vues 3D utilisent la [navigation de vue](21-shortcuts.md) standard de ReciPro (déplacement désactivé).

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour un aperçu de chaque fenêtre.

---

## Déroulement

Appuyer sur **Créer le master pattern** exécute les étapes suivantes dans l'ordre.

1. **Simulation Monte-Carlo des BSE**. À partir de la composition et de la masse volumique du cristal, de la tension d'accélération et de l'inclinaison de l'échantillon, la simulation suit 5 millions d'électrons incidents dans l'échantillon. Elle utilise les sections efficaces de Mott (NIST) pour la diffusion élastique et un modèle de réponse diélectrique pour la diffusion inélastique. On obtient la distribution conjointe *profondeur de la source de rétrodiffusion × direction de sortie × énergie de sortie* des électrons rétrodiffusés. Si aucune condition agissant sur le transport des électrons n'a changé depuis le dernier calcul, son résultat est réutilisé.
2. **Sélection automatique des plages**. Cette distribution détermine les plages d'énergie et de profondeur du calcul dynamique. La borne supérieure en énergie est l'énergie incidente. La borne inférieure s'obtient en retranchant de celle-ci environ le 95e centile des pertes d'énergie. La profondeur désigne ici l'épaisseur du master pattern, soit la longueur du trajet dans la direction de sortie (profondeur de la source ÷ cos χ, où χ est l'angle entre cette direction et la normale à la surface de l'échantillon). La plage s'étend jusqu'au 99,9e centile des longueurs de trajet des électrons qui atteignent le détecteur, arrondi par excès à deux chiffres significatifs. Elle se divise en 40 pas inégaux, plus fins près de la surface.
3. **Construction du master pattern**. Pour chaque énergie et chaque profondeur, la méthode des ondes de Bloch donne l'intensité diffractée des électrons rétrodiffusés dans chaque direction. Le résultat est enregistré sur une grille à mailles d'égale aire (Roşca–Lambert).
4. **Projection sur le détecteur et pondération**. Pour l'orientation actuelle du cristal, le logiciel lit dans le master pattern, à chaque énergie et profondeur, l'intensité dans la direction correspondant à chaque pixel du détecteur. Si la pondération par les BSE est activée, il combine ces contributions selon la distribution des directions de sortie, des énergies et des profondeurs de source pour former la figure de Kikuchi.

Lorsque la case **Plages d'énergie et de profondeur automatiques (MC)** est cochée (par défaut), les étapes 1 et 2 fixent les plages d'énergie et de profondeur. Les champs sont alors en lecture seule. Décochez la case pour définir vous-même les plages de calcul. La simulation Monte-Carlo laisse alors vos valeurs intactes. Elles sont enregistrées et rétablies au prochain démarrage. <!-- 261106Cl 作者の決定 C11 --> La construction est refusée si une borne inférieure atteint ou dépasse la borne supérieure, si une énergie dépasse l'énergie incidente des électrons (vérification avant la simulation Monte-Carlo), si la borne supérieure en énergie est inférieure à la borne inférieure automatique ou si la borne inférieure en profondeur atteint ou dépasse la borne supérieure automatique. Un message indique le motif du refus et les valeurs en cause. <!-- 261106Cl 作者の決定 F5/F15 -->

---

## Géométrie

### Conditions SEM & échantillon

![Conditions SEM & échantillon](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxSampleCondition.png)

- **Énergie** : énergie des électrons incidents (keV). La valeur est restaurée au prochain démarrage, avec les plages d'énergie et de profondeur saisies à la main. <!-- 261106Cl 仕上げ R3 D4: FormEBSD.AcceleratingVoltageKV をレジストリに保存 -->
- **Long. d'onde** : longueur d'onde des électrons, liée à **Énergie**. **Unit** sélectionne Å ou nm.
- **Inclinaison de l'échantillon** : angle d'inclinaison de l'échantillon (typiquement −70°). La forte inclinaison en EBSD augmente le rendement en électrons rétrodiffusés. Sa modification efface les résultats Monte-Carlo (les distributions BSE et leurs poids ; relancez **Simuler**) ; le master pattern ne dépend pas de l'inclinaison et est conservé. <!-- 261106Cl 作者の決定 F17 -->

### Géométrie EBSD

![Géométrie EBSD](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.groupBoxEBSDGeometry.png)

Le détecteur (écran luminescent) est un rectangle défini par un nombre de pixels et une taille de pixel.

- **Taille et inclinaison** : **Inclinaison** est l'inclinaison de l'écran du détecteur (°), mesurée depuis le plan horizontal (perpendiculaire au faisceau) : 0° = écran horizontal, 90° = écran vertical (valeur par défaut). **Largeur** et **Hauteur** sont le nombre de pixels du détecteur. <!-- 261105Cl 監査: numericBoxDetTilt.ToolTip (EbsdDetectorGeometry の法線 (0, sin d, −cos d)) -->
- **Résolution** : la taille physique d'un pixel du détecteur (mm/px). La taille physique du détecteur vaut donc Largeur × Résolution par Hauteur × Résolution.
- **Coordonnées du centre du détecteur** : position **X**, **Y**, **Z** du centre du détecteur par rapport au point d'impact du faisceau (mm), dans le repère du microscope (laboratoire). **Y** est le décalage horizontal perpendiculaire à la fois au faisceau (Z) et à l'axe d'inclinaison de l'échantillon (X), et non une direction dans la surface inclinée de l'échantillon. <!-- 261105Cl 監査: numericBoxDetY.ToolTip --> Y et Z, avec l'inclinaison, déterminent la longueur de caméra ; X est le décalage gauche-droite.

Le chargement d'une image expérimentale met **Largeur** et **Hauteur** à la taille de l'image, de sorte qu'un pixel du détecteur corresponde à un pixel de l'image (la **Résolution** reste inchangée).

La géométrie peut être inspectée dans la vue 3D de l'onglet **Géométrie**.

![Géométrie 3D](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageGeometry.panelGeometry.png)

La plaque grise est l'échantillon, la plaque rectangulaire verte est le détecteur, et le **+Z (=beam)** violet est le faisceau incident. Les axes cristallins **a / b / c** (fixés à l'échantillon) sont également affichés. Les boutons **Vue à vol d'oiseau**, **Normale à la surface**, **Axe X (axe de rotation)** et **Axe Z (faisceau)** alignent la vue sur des directions standard. Voir [Annexe A1. Systèmes de coordonnées](appendix/a1-coordinate-system/2-diffraction.md) pour les définitions des systèmes de coordonnées.

---

## Distribution BSE

![Distribution BSE](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageBseDistribution.png)

L'onglet **Distribution BSE** affiche les distributions Monte-Carlo des électrons rétrodiffusés. Utilisez **Simuler** pour les recalculer. Un seul Monte-Carlo tourne à la fois : pendant qu'il tourne (lancé par **Simuler** ou par la première étape de **Créer le master pattern**), **Simuler** n'en lance pas un autre, et la barre d'état vous demande d'attendre ou d'appuyer sur **Arrêter**. <!-- 261105Cl 監査: FormEBSD.cs buttonBSE_Click (monteCarloCts) -->

- Le **stéréonet** montre la distribution angulaire des électrons rétrodiffusés sous forme d'histogramme des directions de sortie. Son centre correspond à la normale à la surface. Le contour jaune délimite la région rectangulaire couverte par le détecteur. **Tracer les axes** superpose les axes du cristal. **Résolution** règle la résolution angulaire nominale de l’histogramme. Le rayon de la projection équivalente est divisé en parts égales. La largeur angulaire des classes varie donc selon la position. **Min**, **Max** et **Couleur** règlent l'échelle de couleurs.
- **ΔE (keV)** : distribution de la perte d'énergie des électrons rétrodiffusés.
- **Profondeur (nm)** : distribution de la profondeur de source des électrons rétrodiffusés détectés, telle que définie par **Profondeur de la source (MC)** (par défaut : le dernier événement de diffusion inélastique) — la même définition de profondeur que celle qui pondère le master pattern.

Ces distributions sont calculées par le même moteur Monte-Carlo que [Trajectoires électroniques](8-electron-trajectory.md) et servent à pondérer le master pattern. Changer de cristal ou de tension d'accélération efface ces résultats ainsi que le master pattern (un changement effectué pendant que la fenêtre est fermée prend effet à sa réouverture) ; la barre d'état indique ce qui a été effacé. Double-cliquez sur le graphe **ΔE** ou **Profondeur** pour copier ses valeurs dans le presse-papiers sous forme de texte (x et y, séparés par des tabulations). <!-- 261106Cl 作者の決定 F23 --> <!-- 261105Cl 監査: FormEBSD.cs SetCrystal / 電圧の変更 / 開き直し (4bc81f06) -->

---

## Superpositions

![Superpositions](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.tabControlSettings.tabPageOverlays.png)

L'onglet **Superpositions** configure les annotations dessinées sur la figure EBSD.

- **Couleur de fond** : couleur de fond.
- **Contour du détecteur** : le contour du détecteur. **Afficher le cadre** (le rectangle jaune au bord du détecteur) / **Afficher le maillage** (grille de division).
- **Afficher les lignes de Kikuchi** : dessiner les lignes de Kikuchi. **Largeur de ligne** / **Couleur**, et **Appliquer les facteurs de structure à l'intensité des lignes de Kikuchi** (plus la réflexion est faible, plus la couleur de la ligne se rapproche de celle du fond).
- **Critères des lignes de Kikuchi** détermine les lignes à tracer. **Facteur de structure** retient les *N* premières réflexions par module décroissant du facteur de structure (champ **Max.**), ainsi que les réflexions équivalentes par symétrie qui suivent immédiatement la dernière retenue. **Seuil 1/d** retient celles dont 1/d est inférieur au seuil (nm⁻¹). Les lignes sont retracées dès le changement de critère. <!-- 261105Cl 監査: 1/d Cutoff 側にもハンドラを配線 (d88da429) -->
- **Afficher les indices des lignes de Kikuchi** : afficher les indices des lignes de Kikuchi (bandes).
- **Afficher les indices d'axes de zone** : afficher les indices des axes de zone.
- **Paramètres de texte** : **Taille du texte** / **Couleur** des étiquettes d'indices.

---

## Master pattern

![Master pattern](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.png)

Le master pattern est l'intensité de diffraction rétrodiffusée sur toutes les directions, calculée à l'avance par la théorie dynamique avec **Créer le master pattern** (**Arrêter** interrompt le calcul en cours).

Si un site atomique n'a pas de paramètre de déplacement atomique (B non défini ou pratiquement nul), le calcul Monte-Carlo et le master pattern utilisent pour ce site un B isotrope de 0,5 Å². Aucune boîte de dialogue ne s'affiche et le cristal lui-même n'est pas modifié. La barre d'état affiche une note telle que *B = 0.5 Å² assumed at 2 of 3 atom sites (B not set)*, et les noms des sites sont conservés dans le fichier de master pattern enregistré (`*.rpmp`). Avec B = 0, ces sites ne produiraient aucune absorption due à la diffusion thermique diffuse, et si tous les sites avaient B = 0, le master pattern avec **Source non locale** serait vide. Les sites dotés de paramètres anisotropes (Bij) restent inchangés. Si vous connaissez les valeurs réelles, saisissez-les dans la fenêtre principale. Pour écrire B = 0,5 Å² dans le cristal lui-même, afin que les autres calculs l'utilisent aussi, cliquez sur **Compléter B** (affiché seulement si de tels sites existent).

Pour l’EBSD seule, il est inutile de modifier le cristal. **Enregistrez d’abord le diagramme maître si vous voulez le conserver.** Confirmer **Compléter B** par **OK** modifie le cristal et efface le diagramme maître actuel et les résultats de Monte-Carlo.

**Enregistrer** écrit le master pattern actuel dans un fichier (`*.rpmp`, ReciPro master pattern) avec les électrons de la simulation Monte-Carlo, s'ils sont disponibles. **Charger** lit ce fichier sans reconstruire le master pattern. Le cristal (maille, atomes et B) et la tension d'accélération doivent être les mêmes. En cas d'écart, le logiciel en indique la cause. Les fichiers enregistrés avec cette version contiennent aussi le cristal. Vous pouvez choisir de l'ajouter à la liste des cristaux, de régler la tension d'accélération et de charger le fichier. Pour un fichier enregistré avec la v.4.954, la restauration du cristal est impossible. Sélectionnez le même cristal avant le chargement. Si le fichier contient les électrons de la simulation Monte-Carlo et que l'inclinaison de l'échantillon et le seuil d'énergie sont inchangés, la simulation n'est pas relancée et chaque chargement donne exactement le même résultat. Pour que les électrons enregistrés soient réutilisés, les conditions du transport des électrons et le nombre d'électrons incidents doivent aussi être identiques. Les fichiers enregistrés avec la v.4.957 ou une version antérieure ne contiennent pas les conditions du transport ; la simulation Monte-Carlo est alors relancée. Si le fichier a été calculé avec une ancienne version du modèle physique, il est chargé avec un avertissement dans la barre d'état. Reconstruisez le master pattern pour utiliser le modèle actuel. Avec une grille de 512, le fichier occupe environ 0,6 à 0,8 Go et se charge en une seconde environ. Les fichiers antérieurs à la v.4.954 (environ 1,3 Go) restent lisibles. Par exemple, depuis la v.4.955, les facteurs de diffusion élastique des atomes neutres sont ceux de Kirkland. Un fichier plus ancien conserve les valeurs de Peng, sans recalcul au chargement.

- Onglet **2D** : projection équiaire (de Lambert) d'un hémisphère. **Hémisphère** sélectionne l'hémisphère projeté (+Z / −Z).
- Onglet **3D** : une sphère sur laquelle l'intensité est mappée. Elle peut être pivotée à la souris, et un encart en haut à gauche montre les axes cristallins synchronisés (a/b/c). **Étiquettes d'axes** / **Flèches d'axes** activent/désactivent les étiquettes/flèches, et **Vue selon** regarde le long de l'axe de zone [u v w] saisi à côté.
- Curseurs **Énergie** / **Profondeur** : sélectionnent la tranche d'énergie/de profondeur à prévisualiser.
- L'une ou l'autre vue peut être envoyée dans le presse-papiers avec **Copier**.
- **Enregistrer la vidéo** (onglet **3D**) : enregistre une vidéo (MP4) du master pattern sphérique en rotation. La direction de rotation, la vitesse, la durée, les fps et la qualité se règlent dans la même boîte de dialogue « Movie setting » que dans le [Visualiseur de structure](5-structure-viewer.md). Seule cette vue 3D tourne ; l'orientation du cristal (les angles d'Euler de la fenêtre principale) n'est pas modifiée.

![Master pattern, onglet 3D](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.tabControlMasterPattern.tabPageMasterPattern3D.png)

### Paramètres de simulation dynamique

![Paramètres de simulation dynamique](../assets/cap-fr-auto/FormEBSD.splitContainer1.groupBoxMasterPattern.groupBoxSimulationParameters.png)

- **Nombre d'ondes diffractées** : nombre de faisceaux diffractés demandé pour le calcul par ondes de Bloch. L'augmenter peut améliorer la précision et accroît le coût du calcul. La valeur par défaut est 32. Les positions et les largeurs des bandes découlent de la géométrie et se voient déjà avec peu d'ondes. Les intensités des bandes en demandent bien davantage : dans un essai sur Si à 20 keV (une seule énergie, rendement pondéré en profondeur), 32 ondes s'écartaient jusqu'à 27 % d'un calcul à 300 ondes par la méthode plus précise dite *dressed-tail*, et 64 ondes encore jusqu'à 26 %. Pour comparer des intensités, augmentez le nombre jusqu'à plusieurs centaines et vérifiez que le résultat ne change plus.
- **Grille** : résolution de la grille du master pattern (pixels par côté, 64–8192 ; par défaut 384). Une grille plus fine montre des lignes plus fines et des bords de bande plus nets, mais le temps de calcul et la mémoire du master pattern croissent comme le carré de cette valeur : le master pattern de 256 demande environ la moitié du temps de celui de 384 et convient aux cristaux de basse symétrie ou lorsque la mémoire est limitée. Les grilles très fines exigent une quantité de mémoire énorme (avec les 16 énergies × 40 profondeurs par défaut, environ 31 Go à 2048, 118 Go à 4096 et 466 Go à 8192, dont environ 70 % pour le master pattern terminé lui-même) ; il faut donc réduire fortement le nombre de pas en énergie et en profondeur pour qu'elles deviennent utilisables. Si la mémoire est insuffisante, la barre d'état affiche « MasterPattern failed » et conseille une grille plus petite.
- **Plages d'énergie et de profondeur automatiques (MC)** (activé par défaut) : tant qu'elle est cochée, le Monte-Carlo fixe les deux plages ci-dessous et leurs champs sont en lecture seule ; décochée, le master pattern est construit avec les plages saisies dans les champs (voir [Déroulement](#déroulement)), et ces plages sont conservées pour le prochain démarrage. Le réglage est conservé pour le prochain démarrage. <!-- 261106Cl 作者の決定 F5/F15 -->
- **Énergie … à … pas …** : plage d'énergie et pas intégrés (keV) ; déterminés automatiquement à partir du résultat Monte-Carlo tant que la case ci-dessus est cochée.
- **Profondeur … à … pas …** fixe la plage et le pas d'intégration en profondeur (nm), la profondeur étant mesurée le long du trajet de sortie. En mode automatique, les profondeurs ne sont pas équidistantes. Les champs indiquent à titre de repère la première profondeur, la borne supérieure et le premier intervalle. Pour obtenir des profondeurs régulièrement espacées du pas choisi, décochez la sélection automatique des plages et saisissez les valeurs.
- **Absorption non locale** : calcule séparément pour chaque direction l'affaiblissement des ondes électroniques dans le cristal par la diffusion thermique diffuse. Le résultat peut être plus précis, mais le calcul du master pattern est beaucoup plus long.
- **Source non locale** (active par défaut) : remplace la source de rétrodiffusion localisée aux sites atomiques par la forme non locale du potentiel absorbant (U'_back intégré sur l'hémisphère arrière). Les deux utilisent la même section efficace physique : c'est un changement de modèle, pas un fond additif.
- **Profondeur de la source (MC)** : quel événement Monte-Carlo définit la profondeur de la source cohérente de rétrodiffusion utilisée pour la pondération (énergie × profondeur) : le dernier événement inélastique (défaut), le dernier événement de transport de tout type, ou la dernière décohérence. Dans ce dernier cas, un événement ne réinitialise la source que s'il est assez localisé pour laisser dans l'échantillon l'information « quel atome » : les élastiques avec la probabilité thermique diffuse 1 − exp(−2B s²) du facteur de Debye–Waller (la diffusion de Bragg cohérente non), les inélastiques toujours pour les excitations de cœur ou à forte perte et, pour les excitations de valence, seulement avec la fraction dont le transfert d'impulsion dépasse la coupure plasmon q_c = ω_p/v_F (plasmons et paires électron–trou délocalisées conservent l'état de Bloch). Une source plus superficielle porte une modulation de Kikuchi plus faible : la dernière option fixe le fond diffus par le seul transport, sans paramètre libre. Le changement ne fait que re-classer les électrons enregistrés, sans relancer le Monte-Carlo.
- **Le contraste décroît avec la perte d'énergie** est activé par défaut. L'état de la case est conservé au prochain démarrage, mais pas $E_c$ (0,8 keV avec la gaussienne asymétrique, 0,9 keV avec l'histogramme et A par électron). Le contraste de Kikuchi de chaque tranche d'énergie est multiplié par $A(E) = \exp[-(E_0 - E)/E_c]$, où $E_0$ est l'énergie du faisceau et $E$ l'énergie de sortie. La part perdue est reportée sur un fond uniforme, moyenné sur les directions, ce qui préserve la luminosité hors contraste des bandes. Les électrons qui ont perdu beaucoup d'énergie contribuent peu au contraste des bandes de Kikuchi nettes. Sans cette correction, chaque tranche conserve tout son contraste. Lors d'un essai sur Si004 à 20 kV avec une distribution gaussienne des énergies et des poids moyennés sur le détecteur, la médiane, sur les réflexions, du rapport des largeurs de bande à celles obtenues avec des électrons monochromatiques d'énergie $E_0$ valait environ 1,12. $E_c$ est un paramètre effectif qui ne constitue pas une constante du matériau. Plus il est faible, plus l'atténuation est forte. La valeur par défaut de 0,8 keV pour la gaussienne asymétrique provient d'un étalonnage réalisé avec les réglages de calcul d'origine sur les largeurs de bande d'une figure de Si mesurée à 20 kV (jeu de données Si004, rapport des longueurs d'onde effectives α ≈ 1,017). Les valeurs obtenues dépendent du matériau et des réflexions retenues. Pour la botallackite, elles vont d'environ 0,43 à 0,71 keV selon les réflexions. Pour comparer quantitativement des largeurs de bande, réétalonnez $E_c$ à chaque changement de grille en énergie ou en profondeur, de méthode de synthèse ou de critère d'évaluation. Modifier $E_c$ change uniquement les poids des tranches existantes, sans recalcul du master pattern ni de la simulation Monte-Carlo.
- **Couche amorphe de surface** fixe l'épaisseur (nm) d'une couche superficielle non cristalline (oxyde natif, contamination, dommages dus au polissage ou à l'amincissement ionique). Les électrons dont la source de rétrodiffusion cohérente se situe dans cette couche ne présentent aucune modulation de Kikuchi. Ils apportent une contribution uniforme, moyennée sur les directions et soumise à la pondération en énergie choisie. Sous la couche, les profondeurs de source sont mesurées à partir de l'interface entre le cristal et la couche. Le modèle de transport à travers la couche utilise par approximation la composition et la masse volumique du cristal. La valeur 0 désactive cette option. Une modification répartit à nouveau les électrons enregistrés par classes sans relancer la simulation Monte-Carlo.
- **Pondérer par la réponse du luminophore** (activé par défaut, E_dead = 2 keV) pondère chaque électron simulé par le rendement lumineux du luminophore, φ(E) = max(0, E − E_dead). Sans pondération, chaque électron compte pour une unité. Les électrons les plus énergétiques quittent l'échantillon incliné de préférence vers l'avant. La pondération réduit donc le gradient d'intensité de haut en bas du cliché (pour Si à 20 kV, le rapport passe d'environ 2,5 à 1,7) et réduit légèrement la luminosité des axes de zone. Elle s'applique à la répartition des électrons sur le détecteur et au spectre d'énergie dans chaque case. Tout changement entraîne un nouveau classement des électrons en mémoire, sans relancer la simulation Monte-Carlo. Désactivez cette option pour un détecteur direct à comptage d'électrons. E_dead est le seuil en énergie dû à la couche morte du luminophore. Il est généralement compris entre 0 et 3 keV pour un écran P43 aluminisé.
- **Energy filter  E >** (keV, 0 par défaut) simule un filtre passe-haut idéal en énergie devant le détecteur. Si le seuil est strictement positif et inférieur à l'énergie incidente, les électrons dont l'énergie de sortie est inférieure ou égale au seuil sont exclus. À 0 ou à partir de l'énergie incidente, le filtre est désactivé. Un changement de seuil répartit à nouveau les électrons enregistrés par classes sans relancer la simulation Monte-Carlo ni reconstruire le master pattern.
- **Distribution d'énergie par histogramme MC** (désactivé par défaut) : construit la distribution d'énergie de sortie de chaque classe de direction à partir de l'histogramme Monte-Carlo brut (pondéré par φ, réparti linéairement entre les deux tranches d'énergie voisines du master pattern) au lieu d'une gaussienne asymétrique ajustée à la moyenne et aux dispersions de chaque côté. L'approximation gaussienne peut sous-estimer le pic près de l'énergie du faisceau d'un facteur 2 à 3 et faire paraître les bandes plus larges. Si la case est cochée, le facteur A(E) de **Le contraste décroît avec la perte d'énergie** est lui aussi appliqué à chaque électron à sa propre énergie de sortie avant sa répartition entre les tranches d'énergie, au lieu d'être évalué aux énergies des tranches. En mode histogramme + A par électron, tant que E_c n'est pas modifié, il passe à la valeur provisoire de 0,9 keV issue de la médiane des largeurs de 18 bandes fixes de Si004 à 20 kV ; d'autres mesures (par exemple la corrélation de l'image entière) donnent d'autres valeurs. Après modification de E_c, la valeur saisie est conservée lors du changement de distribution. Un changement regroupe les électrons stockés sans relancer le Monte-Carlo.

---

## Figure EBSD

![Motif EBSD](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.png)

Le panneau central affiche la figure EBSD (à bandes de Kikuchi) pour l'orientation actuelle du cristal. La barre au-dessus de la figure contrôle ce qui est dessiné et la manière dont la figure est copiée.

- **EBSD dynamique** : projette le master pattern construit sur le détecteur ; décoché, seul le fond subsiste.
- **Superpositions** : dessine les lignes de Kikuchi, les indices et le contour du détecteur configurés dans l'onglet **Superpositions**.
- **Image expérimentale** : superpose l'image expérimentale chargée (voir ci-dessous).
- **Inverser G-D** : effectue une symétrie gauche-droite de la figure et de toutes ses superpositions. Décoché (par défaut), il s'agit de la vue depuis le détecteur vers l'échantillon, c'est-à-dire la figure telle qu'une caméra EBSD l'enregistre ; ne le cochez que si votre image expérimentale a la chiralité opposée.
- **Résolution** (mm/px) et **Taille (L×H)** (px) : résolution et taille de la vue affichée.
- **Enregistrer** : enregistre la figure dans un fichier, selon la plage et la résolution sélectionnées à côté. Le format (PNG / TIFF / EMF / SVG / PDF) se choisit dans la boîte de dialogue d'enregistrement. EMF, SVG et PDF conservent les lignes de Kikuchi et les étiquettes d'indices sous forme vectorielle. <!-- 261219Cl SVG・PDF の保存 (4aef2b1a・88bb3ba1) -->
  - **Pattern values (\*.csv)** écrit, au lieu d'une image, les intensités brutes sur la grille de pixels du détecteur. Ses lignes d'en-tête `#` consignent les conditions (cristal, trame et taille de pixel du détecteur, tension, inclinaisons du détecteur et de l'échantillon en degrés, X/Y/Z du détecteur, …) ainsi que le minimum et le maximum. <!-- 261105Cl 監査: 傾斜角は度で書く (FormEBSD.cs, 5f7484d1) -->
  - Un TIFF est écrit en niveaux de gris 16 bits (sans quantification sur 256 niveaux) lorsque la plage est **Détecteur**, que **EBSD dynamique** est affiché et qu'aucune image expérimentale n'est superposée (aucune n'est chargée, ou **Image expérimentale** est décochée). <!-- 261105Cl 監査: 16 bit の条件 (FormEBSD.cs, 5f7484d1) --> Dans ce cas, les **Superpositions** sont omises quelle que soit leur case à cocher, et les valeurs des pixels correspondent à la figure ramenée linéairement de son propre minimum–maximum à 0–65535 (le minimum et le maximum utilisés sont indiqués dans la barre d'état ; utilisez l'export csv si des valeurs absolues sont nécessaires).
- **Copier** : copie la figure dans le presse-papiers, selon la plage et le format sélectionnés à côté.
  - **Vue actuelle** copie la zone actuellement affichée (avec son déplacement et son zoom) ; **Détecteur** copie uniquement la zone du détecteur, auquel cas le cadre jaune est omis afin que l'image s'arrête exactement au bord du détecteur.
  - **emf** copie un métafichier amélioré (Enhanced Metafile) en conservant les lignes de Kikuchi et les étiquettes d'indices sous forme vectorielle ; **bmp** rastérise l'ensemble.
  - **Adapter à la résolution du détecteur** copie normalement un pixel d'image par pixel du détecteur. Si la case est décochée, la copie se fait à la résolution de l'écran. Dans les deux cas, si le grand côté dépasse 4096 px, l'image est réduite à cette limite en conservant ses proportions.

### Image simulée

Avant la construction du premier master pattern, seules les lignes d'affichage ci-dessous (distributions et tranche BSE, luminosité et contraste, couleur) sont désactivées ; les réglages Monte-Carlo (**Profondeur de la source (MC)**, **Le contraste décroît avec la perte d'énergie**, **Couche amorphe de surface**, **Pondérer par la réponse du luminophore**, **Energy filter  E >**, **Distribution d'énergie par histogramme MC**) peuvent être modifiés dès le début. <!-- 261106Cl 作者の決定 F16 -->

- **Avec les distributions angulaires/énergétiques BSE** (activé par défaut) : lorsque cette option est cochée, la figure est composée par pondération avec la distribution des BSE (énergie, profondeur, direction) plutôt qu'avec une seule tranche.
- **Énergie** / **Profondeur** : lorsque l'option ci-dessus est désactivée, sélectionne la tranche d'énergie/de profondeur à afficher.
- **Luminosité** (**Min** / **Max**), **Contraste**, **Polarité**, **Couleur** : points noir et blanc de la figure simulée, exprimés en pourcentage de la plage d'affichage (curseurs linéaires), largeur de cette plage, sa polarité et l'échelle de couleurs. Un contraste de 0 fait coïncider la plage d'affichage avec la plage d'intensité de la figure elle-même ; −1 l'élargit dix fois (contraste dix fois plus faible) et +1 la réduit au dixième, le centre restant fixe.
- **Aplanir le fond** (**FWHM**, px ; inactif par défaut, 100 px) : soustrait au cliché simulé une copie floutée par une gaussienne, retirant la distribution de luminosité lentement variable pour comparer bandes et axes de zone à un cliché expérimental corrigé du fond. La largeur à mi-hauteur est donnée en pixels du détecteur et ne dépend pas du zoom. Agit sur l'image affichée et l'export PNG/TIFF ; l'export CSV garde les valeurs brutes.

### Image expérimentale

![Image expérimentale](../assets/cap-fr-auto/FormEBSD.splitContainer1.splitContainer2.groupBoxEBSDPattern.tabControlPatternSettings.tabPageExperimentalImage.png)

Déposez un fichier image EBSD (TIFF, PNG, BMP ou JPEG ; les TIFF 16 bits sont lus en pleine profondeur) n'importe où sur la fenêtre pour le charger comme figure expérimentale. Il est dessiné sur la zone du détecteur — au-dessus de la figure simulée et sous les superpositions de lignes de Kikuchi — de sorte que la simulation peut être comparée directement à la mesure. Le chargement met aussi **Largeur** et **Hauteur** du détecteur à la taille de l'image.

- **Luminosité** (**Min** / **Max**), **Contraste** : points noir et blanc de l'image superposée, exprimés en pourcentage de sa plage d'affichage, et largeur de cette plage (curseurs linéaires, même convention que pour la figure simulée). Ils n'agissent que sur l'image expérimentale.
- **Aplanir le fond** (**FWHM**, px ; désactivé par défaut, 100 px) : soustrait de l'image expérimentale une copie d'elle-même floutée par un filtre gaussien, ce qui supprime sa distribution de luminosité lentement variable. Les curseurs d'intensité agissent alors sur les valeurs aplanies.
- **Ajuster à l'image** règle **Min**, **Max** et **Contraste** de la figure simulée pour afficher les 2e et 98e centiles de sa distribution d'intensité aux mêmes niveaux de gris que les centiles correspondants de l'image expérimentale. L'emploi des centiles rend l'ajustement indépendant de l'orientation trouvée et insensible à un fond uniforme ou à quelques pixels brillants sur les axes de zone. **Polarité**, **Couleur** et les deux réglages **Aplanir le fond** restent inchangés. Avant de cliquer, activez donc l'aplanissement pour les deux images ou désactivez-le pour les deux.
- **Opacité** : opacité de l'image superposée, de 0 (invisible) à 100 % (opaque). Réduisez-la pour voir la figure simulée en dessous.

L'orientation qui explique l'image est ensuite recherchée par l'un des deux moteurs.

- **Recherche Radon** : compare des modèles cinématiques de bandes de Kikuchi à la carte de Radon (détection de droites) de l'image expérimentale. Elle fonctionne sans master pattern ; s'il en existe un, le reclassement des candidats combine le score de Radon et la ZNCC robuste (corrélation croisée normalisée à moyenne nulle) avec la figure simulée.
- **Recherche par dictionnaire** génère, à partir du master pattern dynamique, des figures pour une grille d'orientations et les compare à l'image expérimentale par ZNCC robuste. Le classement combine le score de Radon et la ZNCC. Un master pattern est indispensable. La durée dépend des réglages et de l'ordinateur.

**Rechercher les orientations candidates** lance la méthode choisie et affiche jusqu'à 10 candidats, le meilleur en tête. Si un master pattern est disponible, l'orientation du premier candidat est ensuite affinée par corrélation d'images. Le tableau comporte les colonnes suivantes.

| Colonne | Signification |
|---------|---------------|
| **#** | Rang (0 = le meilleur) |
| **Score** | Valeur *z* de l'évidence de bandes Radon |
| **Bands** | Bandes appariées / bandes prédites dans le champ de vision (recherche Radon uniquement, 0/0 pour la recherche par dictionnaire) |
| **ZNCC** | Corrélation avec la figure simulée |
| **Strong bands (hkl)** | Indices des bandes appariées (recherche Radon uniquement) |

**Un clic sur une ligne applique l'orientation à l'ensemble du programme.** La figure simulée est redessinée sous l'image expérimentale et l'orientation du cristal est actualisée dans toutes les autres fenêtres.

### Sélection des axes de zone {#zone-axis-picking}

Au lieu d'apparier l'image entière, l'orientation peut aussi être trouvée à partir d'intersections de bandes (axes de zone) pointées à la main sur l'image expérimentale.

- **Zone axis** : active la sélection. Tant qu'elle est active, un double-clic gauche sur la figure ajoute un point, <kbd>CTRL</kbd> + clic droit supprime le point situé à moins de 5 pixels écran, et un clic gauche sélectionne le point situé à moins de 5 pixels écran (dessiné en jaune ; les autres sont en cyan, numérotés). Lorsqu'elle est désactivée, le double-clic sélectionne une cellule du détecteur comme d'habitude.
- **[u v w]** : l'indice d'axe de zone du point sélectionné. Laissez 0 0 0 pour que la recherche l'attribue ; saisir un indice contraint la recherche (utile pour les cristaux de basse symétrie et les axes d'indices élevés).
- **+ geometry** : optimise aussi le centre du détecteur (X, Y, Z, mm) en même temps que l'orientation, en minimisant le résidu en pixels entre les positions prédites et pointées des axes de zone. Il faut au moins 4 points attribués ; la sélection d'un candidat applique alors aussi la géométrie affinée.
- **Find** : recherche les orientations qui expliquent les axes de zone pointés (au moins 2 points ; trois suffisent généralement, deux sont ambigus). La tolérance angulaire est de 2°, puis de 5° si rien n'est trouvé. Jusqu'à 10 candidats sont écrits dans le même tableau de candidats, et cliquer sur une ligne les applique comme ci-dessus.
- **Clear** : supprime tous les points pointés, les indices saisis et les candidats de la dernière recherche par axes de zone (sans annulation). Le chargement d'une nouvelle image expérimentale a le même effet.

**Calibrer la géométrie** affine la géométrie du détecteur — centre de la figure (PC) et distance du détecteur (DD) — en alternance avec l'orientation, en maximisant la ZNCC entre les figures simulée et expérimentale. Cette fonction exige le master pattern, maintient l'inclinaison du détecteur fixe et réécrit le résultat dans les champs **Coordonnées du centre détecteur** X/Y/Z, en gardant le détecteur du côté (+Y ou −Y) où il a été placé. <!-- 261105Cl 監査: +Y 側の検出器も側を保つ (e1d645d5) --> Si le déplacement du centre de la figure reste assez faible pendant le balayage du faisceau du MEB, l'étalonnage effectué au début de l'expérience peut servir pour toute une série d'images.

---

## Voir aussi

- [Trajectoires électroniques](8-electron-trajectory.md) — simulation Monte-Carlo de trajectoires électroniques / BSE utilisée pour la pondération angulaire/en énergie/en profondeur.
- [Simulateur de diffraction](7-diffraction-simulator/index.md) — diffraction électronique dynamique (ondes de Bloch).
- [Annexe A1. Systèmes de coordonnées](appendix/a1-coordinate-system/2-diffraction.md) — définitions des systèmes de coordonnées échantillon/détecteur.
