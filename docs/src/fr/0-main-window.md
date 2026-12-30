# Fenêtre principale

Au démarrage de ReciPro, la fenêtre principale apparaît. Depuis cette fenêtre, vous sélectionnez le cristal, contrôlez sa rotation et lancez diverses fonctions.

![Fenêtre principale](../assets/cap-fr-auto/FormMain.png)

| Zone | Emplacement | Description |
|------|----------|-------------|
| **Menu Fichier** | En haut | Opérations sur les fichiers, options, aide |
| **Contrôle de rotation** | À gauche | Afficher/définir l'orientation du cristal |
| **Liste des cristaux** | Centre supérieur | Sélectionner et gérer les cristaux |
| **Informations sur le cristal** | Centre inférieur | Modifier les paramètres de maille, la symétrie, les atomes |
| **Fonctions** | À droite | Lancer les fenêtres de simulation/analyse |

---

## Raccourcis clavier et souris {#keyboard-mouse-shortcuts}

Les raccourcis de rotation du cristal fonctionnent dans la fenêtre principale, le Visualiseur de structure, le Stéréonet, le Simulateur de diffraction et Spot ID v1. Le raccourci de capture de l'interface fonctionne dans toutes les fenêtres.

| Raccourci | Action |
|----------|--------|
| <kbd>F1</kbd> | Ouvrir cette page du manuel en ligne |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd> + touches fléchées | Faire pivoter le cristal d'un pas dans cette direction (maintenez deux flèches pour une diagonale) |
| Maintenir <kbd>CTRL</kbd> au démarrage de ReciPro | Démarrer avec OpenGL désactivé (récupération en cas de problèmes graphiques ; pour ce lancement uniquement, non enregistré) |
| Glisser avec le bouton gauche le widget d'orientation (en bas à gauche, sous *Orientation actuelle*) | Faire pivoter le cristal |
| Double-clic droit sur le widget d'orientation | Copier l'image du widget dans le presse-papiers |
| Simple clic sur un bouton de fonction | Ouvrir / fermer cette fenêtre (une fenêtre réduite est restaurée au lieu d'être fermée) |
| Double-clic sur un bouton de fonction | Forcer l'affichage de la fenêtre et la mettre au premier plan |
| Clic droit sur un cristal dans la liste | Menu contextuel (Renommer / Exporter en CIF / Dupliquer / Supprimer) |
| Double-clic sur l'étiquette d'indice d'axe de zone (`[u v w]`, sous *Orientation actuelle*) | Afficher / masquer la zone max-UVW |
| Déposer un fichier sur la fenêtre | Charger une liste de cristaux (`.xml`, `.out` ; une question demande s'il faut remplacer la liste ou y ajouter) ou un cristal (`.cif`, `.amc`) <!-- 261105Cl 監査: .cdb2 はドロップで読めないので外した (FormMain.cs:FormMain_DragDrop) --> |
| <kbd>CTRL</kbd>+<kbd>SHIFT</kbd>+<kbd>ALT</kbd>+<kbd>C</kbd> | Ouvrir l'outil (expérimental) de capture de l'interface pour la fenêtre active |

→ Voir **[21. Raccourcis clavier et souris](21-shortcuts.md)** pour chaque fenêtre en un coup d'œil.

---

## Flux de travail de base

Si vous débutez avec ReciPro, suivez les étapes ci-dessous :

1. Sélectionnez le cristal cible dans la **Liste des cristaux**. Pour utiliser un fichier CIF/AMC, glissez-déposez-le dans les **Informations sur le cristal**.
2. Si vous modifiez les paramètres de maille ou les positions des atomes, appuyez sur **Ajouter** ou **Remplacer** afin que les changements soient réécrits dans la liste des cristaux.
3. Définissez l'orientation du cristal dans le **Contrôle de rotation** à l'aide d'un axe de zone, d'un plan cristallin, d'angles d'Euler ou en faisant glisser la souris.
4. Ouvrez l'outil souhaité depuis les **Fonctions**. Les fenêtres de calcul Diffraction, HRTEM/STEM, EBSD et autres utilisent le cristal et l'orientation actuellement sélectionnés.

---

## Menu Fichier

### Fichier {#file}


| Élément de menu | Description |
|-----------|-------------|
| Charger la liste des cristaux (remplacer la liste actuelle) | Charger un fichier de liste de cristaux (`*.xml`, `*.out`) en remplaçant la liste actuelle ; une boîte de dialogue permet de choisir les cristaux à charger |
| Charger la liste des cristaux (ajouter à la liste actuelle) | Charger un fichier de liste de cristaux et l'ajouter à la liste actuelle (avec la même boîte de dialogue de sélection) |
| Réinitialiser à la liste de cristaux initiale | Recharger la liste de cristaux fournie avec ReciPro |
| Importer un cristal depuis un fichier CIF ou AMC | Charger un seul cristal depuis un fichier CIF / AMC |
| Enregistrer la liste des cristaux | Enregistrer la liste de cristaux actuelle (une boîte de dialogue permet de choisir les cristaux à écrire) |
| Exporter le cristal sélectionné en fichier CIF | Enregistrer le cristal sélectionné au format CIF |
| Effacer tous les cristaux | Supprimer tous les cristaux de la liste |
| Quitter | Fermer l'application |

### Options


| Élément de menu | Description |
|-----------|-------------|
| Afficher les info-bulles | Afficher ou masquer les info-bulles dans toutes les fenêtres — celles des contrôles, des éléments de barre d'outils et de menu, des cellules de tableau et des onglets ; le réglage est conservé pour le prochain démarrage <!-- 261106Cl 作者の決定 C9 --> <!-- 261106Cl 作者の決定 A20 --> |
| Mode sombre | Passer du thème clair au thème sombre ou inversement. Enregistrez votre travail avant de confirmer le redémarrage nécessaire. |
| Utiliser l'indice de Miller-Bravais (hkil) | Utiliser dans toute l'application la notation à 4 indices pour les cristaux hexagonaux et les cristaux trigonaux décrits en axes hexagonaux |
| Utiliser les facteurs de diffusion ioniques | Utiliser les facteurs de diffusion électronique ioniques (Peng) des ions attribués aux atomes dans les calculs électroniques dynamiques (ondes de Bloch), y compris les profils de Kikuchi ; le terme monopolaire à $g \neq 0$ n'est ajouté qu'aux coefficients élastiques $U_g$ (l'absorption TDS et les sources TDS des calculs de Kikuchi et EBSD utilisent toujours les facteurs des atomes neutres). Option décochée, les facteurs des atomes neutres sont utilisés. Si la maille n'est pas électriquement neutre ($\Sigma q \neq 0$), le terme monopolaire est abandonné et seule la partie finie (ion écranté) est utilisée ; un avertissement s'affiche à l'activation de l'option |
| Utiliser le tenseur de déplacement complet pour l'absorption (SAED, HRTEM, PED, CBED, STEM) | Pour les atomes à paramètres de déplacement anisotropes, l'absorption par diffusion thermique diffuse dans les simulations en faisceau parallèle (SAED), HRTEM, en précession (PED), CBED (y compris LACBED et l'affinement dynamique de Spot ID) et STEM est calculée avec le tenseur de déplacement complet (activé par défaut). Option décochée, la méthode d'absorption des versions v.4.954 et antérieures (CBED et STEM : v.4.955 et antérieures) est utilisée (valeur B dans la direction de chaque réflexion) ; la matrice d'absorption peut alors avoir des valeurs propres négatives non physiques. En STEM, l'option agit sur la propagation de la sonde et, avec la méthode **Par direction**, sur le noyau du détecteur du signal TDS annulaire. Le noyau d'ionisation EDX n'en dépend pas, mais les cartes EDX reflètent la propagation modifiée. Les simulations EBSD et les cristaux à paramètres tous isotropes ne changent pas. Recalculez les images HRTEM, CBED, STEM et de potentiel après le changement. Voir [Calcul dynamique](appendix/a3-bloch-wave/calculation.md) |
| Accepter les commandes de macro externes (canal nommé) | Écouter sur le canal nommé `ReciPro.Macro.v1` et exécuter les macros envoyées par des programmes externes — voir [Contrôle externe](20-macro/3-external-control.md) |
| Intégration de l’IA (MCP)… | Configurer l'[intégration d'un assistant IA](20-macro/4-ai-mcp.md) |
| Réinitialiser les réglages du registre à la fermeture (effectif après redémarrage) | Réinitialiser les paramètres au prochain redémarrage (les macros enregistrées sont conservées) |
| Désactiver la bibliothèque Crystallography.Native (redémarrage requis) | Revenir au code managé si la bibliothèque native (C++) ne peut pas être chargée |
| Désactiver tout le rendu OpenGL (redémarrage requis) | Pour les GPU plus anciens / le bureau à distance |
| Désactiver le rendu de texte OpenGL (redémarrage requis) | Solution de contournement pour les problèmes de rendu de texte sur certains GPU |
| (expérimental) Capturer les composants de l'interface... | Outil de développeur pour enregistrer des captures d'écran de l'interface |

### Aide {#help}

| Élément de menu | Description |
|-----------|-------------|
| Rechercher des mises à jour | Recherche les mises à jour. Après confirmation, la version installée lance la mise à jour et la version portable ouvre la page de téléchargement. |
| Astuces | Afficher les conseils d'utilisation (obsolète) |
| Historique des versions | Ouvrir la boîte de dialogue de l'historique des versions |
| Licence | Afficher la licence MIT |
| Dépôt GitHub | Ouvrir le dépôt ReciPro dans un navigateur |
| Signaler des bogues, demandes ou commentaires | Ouvrir la page GitHub Issues |
| Aide (Web) | Ouvrir le manuel en ligne sur GitHub Pages, dans la page correspondant à la langue de l'interface |

La langue de l'interface se change depuis le menu **Langue** distinct (nécessite un redémarrage).

### Langue {#language}

Changer la langue de l'interface. Onze langues sont disponibles — English, 日本語 (japonais), Deutsch, Français, Español, Português, Italiano, Русский, 简体中文, 繁體中文 et 한국어 — et le menu affiche chacune d'elles dans sa propre écriture. Le changement prend effet après le redémarrage de ReciPro. Le manuel en ligne suit le même réglage : <kbd>F1</kbd> et **Aide ▸ Aide (Web)** ouvrent la page dans la langue que vous avez choisie.

### Macro

**Editor** ouvre la fenêtre [Macro](20-macro/index.md) pour automatiser les opérations de ReciPro avec des scripts de style Python. Les macros enregistrées dans cette fenêtre sont aussi listées sous **Editor** ; en choisir une l'exécute directement. Pour les flux de travail répétitifs, voir les [fonctions intégrées](20-macro/1-built-in-functions.md) et les [exemples de macros](20-macro/2-examples.md).


---

## Contrôle de l'orientation du cristal

L'état de rotation du cristal est partagé par le simulateur de diffraction, le Visualiseur de structure, le Stéréonet, le Simulateur HRTEM/STEM, le Simulateur EBSD et d'autres fenêtres. Ce n'est pas seulement un réglage d'affichage — il définit la direction du faisceau incident et la relation avec le système de coordonnées du cristal utilisée par les simulations. Un court tutoriel vidéo est disponible sur la page [Mode d'emploi](appendix/a0-how-to-use.md).

### Orientation actuelle

![Orientation actuelle](../assets/cap-fr-auto/FormMain.toolStripContainer1.panel1.groupBoxCurrentDirection.png)

Affiche l'orientation du cristal. Faites glisser pour pivoter. Axes : rouge = *a*, vert = *b*, bleu = *c*.

### Réinit. la rotation
Rétablit l'orientation initiale. L'axe *c* est perpendiculaire à l'écran et la projection de l'axe *b* sur l'écran pointe vers le haut.

### Axe de zone
Affiche l'axe de zone [*uvw*] le plus proche de la normale à l'écran. Les candidats sont les indices irréductibles (pgcd = 1) vérifiant $|u|+|v|+|w| \le$ la limite de la case max-UVW (1–100, 30 par défaut) ; double-cliquez sur l'étiquette d'indice pour afficher ou masquer cette case.

### Angles d'Euler (Z-X-Z)
Définissez l'orientation du cristal avec les angles d'Euler **Z–X–Z** :

- \(\Phi\): rotation autour de l'axe Z
- \(\Theta\): rotation autour de l'axe X
- \(\Psi\): rotation autour de l'axe Z

Les rotations sont appliquées dans l'ordre \(\Psi \to \Theta \to \Phi\). Voir [Géométrie de rotation](4-rotation-geometry.md) et [Annexe A1. Système de coordonnées](appendix/a1-coordinate-system/1-orientation.md) pour les détails.

### Flèches

![Flèches](../assets/cap-fr-auto/FormMain.toolStripContainer1.panel1.groupBoxArrows.png)

Pivote de l'angle **Pas** (10° par défaut). ↺ / ↻ pivotent autour de la normale à l'écran. Cochez **Animation** pour une rotation continue ; **Pas** est alors une vitesse en °/s.

### Vue selon

![Vue selon](../assets/cap-fr-auto/FormMain.toolStripContainer1.panel1.groupBoxProjectAlong.png)

Aligne un axe de zone [*uvw*] ou la normale à un plan cristallin (*hkl*) sur la direction d'observation. Dans le second cas, le plan est parallèle à l'écran.

- **Fixer** : lorsqu'elle est cochée, toutes les rotations suivantes (flèches, glisser à la souris) s'effectuent autour de l'axe de zone ou de la normale au plan spécifiés, de sorte que cette direction reste fixe. Une seule des deux cases **Fixer** peut être cochée, et elle ne peut pas l'être tant que l'indice vaut 0 0 0.
- **Axe** : place l'axe de zone saisi \([uvw]\) perpendiculairement à l'écran. Si **Plan** est également défini et que l'axe appartient à ce plan ($uh+vk+wl=0$), la normale au plan est orientée vers le haut de l'écran ; sinon, une direction vers le haut est choisie automatiquement.
- **Plan** : place la normale du plan cristallin saisi \((hkl)\) perpendiculairement à l'écran. Si **Axe** est également défini et appartient au plan ($uh+vk+wl=0$), cet axe est orienté vers le haut de l'écran ; sinon, une direction vers le haut est choisie automatiquement.

### Méthodes de base pour définir l'orientation

| Méthode | À utiliser quand | Où |
|--------|----------|-------|
| Glisser avec la souris | Vous voulez pivoter librement tout en observant les axes du cristal. | Panneau **Orientation actuelle** |
| Boutons fléchés | Vous voulez de petites rotations reproductibles. | Panneau **Flèches** |
| Axe de zone | Vous connaissez la direction de visée, telle que \([001]\) ou \([110]\). | **Vue selon** / saisie de l'axe de zone |
| Normale au plan | Vous souhaitez aligner la normale à un plan cristallin \((hkl)\) sur la direction d'observation. Le plan est alors parallèle à l'écran. | **Vue selon** / saisie du plan |
| Angles d'Euler | Vous avez besoin d'une orientation numérique reproductible. | **Angles d'Euler (Z-X-Z)** |

Voir [Géométrie de rotation](4-rotation-geometry.md) et [Annexe A1. Systèmes de coordonnées](appendix/a1-coordinate-system/1-orientation.md) pour les matrices de rotation et les conventions de coordonnées.

---

## Liste des cristaux

![Liste des cristaux](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalList.png)

66 cristaux dans l'installation par défaut. Sélectionnez-en un pour afficher les détails et le définir pour les calculs. **Clic droit sur un cristal** dans la Liste des cristaux pour un menu contextuel : *Renommer*, *Exporter en CIF*, *Dupliquer*, *Supprimer*.

![Boutons d'édition des cristaux](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.flowLayoutPanelCrystalEdit.png)

| Bouton | Action |
|--------|--------|
| Monter / Descendre | Réordonner |
| Dupliquer | Copier le cristal sélectionné |
| Supprimer / Effacer tous les cristaux | Supprimer le cristal sélectionné / tous les cristaux |
| Ajouter / Remplacer | Ajouter à la liste ou remplacer l'entrée sélectionnée |

---

## Informations sur le cristal

Modifiez les paramètres de maille, la symétrie et les atomes ; glissez-déposez des fichiers CIF/AMC pour charger une structure. Ce contrôle est partagé par ReciPro, PDIndexer et CSManager, mais les onglets et fonctionnalités affichés diffèrent selon l'application. ReciPro affiche les onglets **Infos de base**, **Infos atome** et **Réf.** (les onglets EOS, Élasticité et autres sont destinés aux autres applications et ne sont pas affichés dans ReciPro).

> **Important** : Appuyez sur **Ajouter** ou **Remplacer** pour enregistrer les modifications.

![Crystal Control](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.png)

Le haut du panneau affiche toujours **Name** (nom du cristal), **Formule chimique** (calculée à partir de la liste des atomes), **Z** (nombre d'unités formulaires par maille) et **Couleur** (couleur d'affichage du cristal, utilisée dans la vue 3D de la structure et pour les courbes de profils de diffraction). Les boutons **Infos de symétrie** et **Interaction du faisceau** ouvrent les fenêtres [Informations de symétrie](2-symmetry-information.md) et [Interaction du faisceau](3-beam-interaction.md). Pour le % massique, le % atomique et la conversion en oxydes, faites un clic droit et choisissez [Détails de la composition chimique](#chemical-composition).

### Onglet Infos de base {#basic-info-tab}

![Infos de base](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageBasicInfo.png)

Paramètres de maille, symétrie et grandeurs qui en découlent.

| Élément | Description |
|------|------|
| Constantes de maille | Paramètres de maille a, b, c (**Unité** : Å = 10⁻¹⁰ m ou nm ; l'unité est conservée pour le prochain démarrage) et α, β, γ. Le choix d'une symétrie les contraint automatiquement (p. ex. a=b=c, α=β=γ=90° pour le système cubique). |
| Symétrie | Choisissez le **Système cristallin**, le **Groupe ponctuel** et le **Groupe d'espace**. Saisissez du texte dans le champ **Rechercher** pour lister les candidats correspondants (sensible à la casse). |
| Volume de maille / Masse de maille | Volume et masse de la maille. Le volume est affiché en Å³ / nm³ selon la sélection **Unité** ; la masse est en 10⁻²⁴ g. |
| Volume molaire / Masse molaire / Densité | Volume molaire (cm³/mol, par unité formulaire), masse molaire (g/mol) et densité (g/cm³). Affichés **uniquement lorsque des atomes ont été saisis**. |
| Z moyen (nombre) / Z moyen (masse) / A moyen | Numéro atomique moyen pondéré par le nombre ou par la masse, et masse molaire moyenne par mole d'atomes (g/mol). Les taux d'occupation sont pris en compte. |
| Afficher les erreurs | Afficher les champs d'erreur (±) des constantes de maille. |
| Change axes/origin setting | Identique à l'élément **Modifier le réglage des axes/de l'origine** du menu contextuel : convertit vers un autre réglage d'axes/d'origine du même groupe d'espace. |
| Densité atomique / Densité électronique | Nombre d'atomes et d'électrons par volume de maille, affichés en Å⁻³ / nm⁻³ selon la sélection **Unité**. |

### Onglet Infos atome {#atom-tab}

![Infos atome](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageAtom.png)

Définissez l'espèce, la position, le facteur de température et le facteur de diffusion de chaque atome. Modifiez la liste des atomes avec **Ajouter**, **Remplacer** (remplacer la ligne sélectionnée), **Monter**/**Descendre** (réordonner) et **Supprimer**. La liste des atomes indique aussi, pour chaque site, sa multiplicité (**Mult.**), sa lettre de Wyckoff (**Lett. Wyck.**) et sa symétrie de site (**Sym. site**). Chaque atome possède :

| Élément | Description |
|------|------|
| Étiquette | Étiquette de l'atome (identifiant quelconque). |
| Element | Élément (y compris la valence ionique). |
| X, Y, Z | Coordonnées fractionnaires (0–1). Des fractions telles que 1/2 ou 2/3 peuvent être saisies. |
| Occ | Taux d'occupation (0–1). |

<!-- 261226Cl 追加: 英語版 (261225Cl) の訳 (根拠: WyckoffPosition.SnapToSpecialPosition, Crystal2.ToCrystal, Crystal.GetOverfilledSites, OverfilledSites.cs) -->
**Coordonnées proches d'une position spéciale** : à cause des arrondis, les coordonnées d'une base de données, d'un fichier CIF ou d'une liste enregistrée peuvent s'écarter légèrement d'une position spéciale (par exemple x, 2x, z écrit .098, .197, .238). À la lecture du cristal, ReciPro ramène alors l'atome sur la position spéciale, afin de ne pas compter le même atome deux ou trois fois. Il le fait aussi lorsque des atomes équivalents se superposeraient avec une occupation totale supérieure à 1 et que le déplacement ne dépasse pas 0,05 Å. Les sites dédoublés (occupation totale inférieure ou égale à 1) et les coordonnées que vous saisissez ne sont pas modifiés.

**Atomes superposés** : certaines entrées des bases de données placent deux éléments d'occupation 1 sur le même site. Lorsque des atomes sont à moins de 0,5 Å les uns des autres et que la somme de leurs occupations dépasse 1,1 (un peu plus que 1, pour tenir compte des arrondis), ReciPro en affiche la liste et demande s'il faut continuer avant de lancer un calcul HRTEM, STEM, de potentiel, CBED, ALCHEMI ou de master pattern EBSD. Pour les diagrammes SAED et PED dynamiques, un avertissement s'affiche à la place dans la barre d'état. Les atomes d'hydrogène ne sont pas comptés, car de nombreuses entrées placent le H de l'eau ou de OH à la position de l'O.

Faites un clic droit sur une ligne d'atome et choisissez **Afficher les positions atomiques équivalentes** pour ouvrir une petite fenêtre listant toutes les positions générées par les opérations de symétrie du groupe d'espace ; son bouton **Copier** copie la liste sous forme de texte séparé par des tabulations (p. ex. pour un collage dans un tableur).

**Décalage d'origine** ajoute le même vecteur aux coordonnées fractionnaires de tous les atomes. Choisissez le signe avec **+** ou **-**, puis cliquez sur le vecteur prédéfini voulu parmi (⅛ ⅛ ⅛), (¼ ¼ ¼), (0 ¼ ⅛), (¼ 0 ¼), (0 ¼ ¼), (¼ ¼ 0), (¼ -¼ 0), (¼ -¼ ¼) et (0 ¼ -⅛). Pour tout autre décalage, saisissez les composantes avec leur signe, puis cliquez sur **Appliquer un décalage personnalisé**. Le choix **+** ou **-** est alors sans effet.

**Déplacement (B)** (facteur de Debye–Waller / de température) :

| Élément | Description |
|------|------|
| Notation | Utiliser la notation U ou B. Changer de notation convertit les valeurs affichées ($B = 8\pi^2 U$). |
| Modèle | Isotrope ou anisotrope. Si un atome ne possède que des paramètres anisotropes, ReciPro renseigne automatiquement la valeur isotrope équivalente lorsque vous passez au modèle isotrope. |
| U##, β## | Pour le cas anisotrope, saisir chaque composante : $U_{ij}$ en Å², ou en notation B les $\beta_{ij} = 2\pi^2 a^*_i a^*_j U_{ij}$ sans dimension (identiques aux B(i,j) des fichiers AMCSD). |

**Facteur de diffusion** : choisissez le facteur de diffusion utilisé pour chaque atome.

| Rayonnement | Source / réglage |
|-----------|------|
| Rayons X | Facteurs de diffusion incluant la valence ionique (International Tables for Crystallography, Vol. C). |
| Électrons | Facteurs de diffusion électronique — atomes neutres d'après Kirkland (2010), *Advanced Computing in Electron Microscopy*, 2nd ed. (Springer), Appendix C (par défaut depuis v.4.955 ; auparavant Peng, Ren, Dudarev & Whelan (1996), *Acta Cryst.* **A52**, 257–276, l'ajustement pour s ≤ 2 Å⁻¹) ; ions d'après Peng (1998), *Acta Cryst.* **A54**, 481–485. Dans les calculs dynamiques, les atomes auxquels un état de charge ionique est attribué sont traités comme neutres tant que **Utiliser les facteurs de diffusion ioniques** n'est pas activé. <!-- 261129Cl Kirkland の既定化 (物理の版 261128) に合わせた --> |
| Neutrons | Longueurs de diffusion des neutrons. Choisissez **Natural isotope abundance** ou **Custom isotope abundance** (une composition isotopique arbitraire). |

### Onglet Réf. {#reference-tab}

![Réf.](../assets/cap-fr-auto/FormMain.toolStripContainer1.splitContainer.groupBoxCrystalInformation.crystalControl.tabControl.tabPageReference.png)

Enregistrez la source de la structure : **Note**, **Auteurs**, **Revue** et **Titre**.

### Menu contextuel (clic droit)

Cliquez avec le bouton droit sur une zone vide du contrôle pour ces actions principales :

| Élément de menu | Action |
|-----------|------|
| Détails de la composition chimique | Ouvre la fenêtre [Détails de la composition chimique](#chemical-composition) (% massique, % atomique, nombre d'atomes normalisé, conversion en oxydes). |
| Interaction du faisceau | Ouvre la fenêtre [Interaction du faisceau](3-beam-interaction.md). |
| Informations de symétrie | Ouvre la fenêtre [Informations de symétrie](2-symmetry-information.md). |
| Importer depuis CIF ou AMC... | Charge un cristal depuis un fichier CIF / AMC. |
| Exporter en CIF | Exporte le cristal actuel au format CIF. |
| Rétablir les paramètres de maille | Restaure les constantes de maille aux valeurs chargées initialement. |
| Convertir en groupe d'espace P1 | Développe la structure dans le groupe d'espace P1. |
| Convertir en surstructure | Convertit en une surstructure avec des multiples entiers de a, b, c (boîte de dialogue de taille). |
| Modifier le réglage des axes/de l'origine | Convertit en un groupe d'espace équivalent (un autre choix d'axes). |

#### Détails de la composition chimique {#chemical-composition}

![Détails de la composition chimique](../assets/cap-fr-auto/FormChemicalComposition.png)

Affiche la composition du cristal courant, calculée à partir de la liste des atomes (le nombre d'atomes de chaque élément est la somme de multiplicité × occupation sur ses sites). La fenêtre suit le cristal sélectionné dans la fenêtre principale.

- Le tableau de droite donne, pour chaque élément, **% mass.**, **% at.** et **Atomes (normalisés)** ; le tableau de gauche donne les atomes par maille. Cliquez sur une case de la colonne normalisée du tableau de gauche pour prendre cet élément comme référence, puis saisissez son nombre d'atomes (par ex. O = 24). Par défaut, la référence est O (ou le premier élément) et la colonne normalisée donne la formule chimique.
- **Oxydes**, **Halogénures** et **Sulfures** (seuls ceux qui s'appliquent au cristal sont affichés) convertissent formellement la composition en composants à l'aide de la **Valence** de chaque élément. Les valences sont modifiables (les fractions comme 8/3 sont acceptées). Sans saisie, Fe vaut 2, les autres éléments prennent la valence de l'ion choisi pour le facteur de diffusion des rayons X, sinon un degré d'oxydation courant. **Σ=0** donne la valence qui annule la charge totale, et **Réinitialiser** efface les valences saisies. Les valences saisies restent attachées au cristal et sont enregistrées dans les listes de cristaux XML.
- **Ordre de saisie** / **Numéro atomique** changent l'ordre des éléments.

---

## Panneau Fonctions {#functions}

La barre verticale de boutons à droite lance les fenêtres d'analyse et de simulation listées ci-dessous.

![Panneau Fonctions](../assets/cap-fr-auto/FormMain.toolStripContainer1.toolStrip1.png)

| Bouton | Description | Détails |
|--------|-------------|---------|
| Base de données | Rechercher et importer des cristaux depuis la base AMCSD fournie et la base COD téléchargée sur l'ordinateur | [1. Base de données de cristaux](1-crystal-database.md) |
| Informations de symétrie | Informations sur le groupe d'espace et diagrammes de symétrie des *International Tables* Vol. A | [2. Informations de symétrie](2-symmetry-information.md) |
| Interaction du faisceau | Interaction faisceau–cristal : réflexions, atténuation, facteurs de diffusion, fluorescence | [3. Interaction du faisceau](3-beam-interaction.md) |
| Géométrie de rotation | Matrice de rotation 3D / angles du goniomètre | [4. Géométrie de rotation](4-rotation-geometry.md) |
| Visualiseur de structure | Structure cristalline 3D | [5. Visualiseur de structure](5-structure-viewer.md) |
| Stéréonet | Projection stéréographique | [6. Stéréonet](6-stereonet.md) |
| Simulateur de diffraction | Diffraction des rayons X / des électrons sur monocristal | [7. Simulateur de diffraction](7-diffraction-simulator/index.md) |
| Simulateur de trajectoire | Simulation Monte-Carlo de trajectoires électroniques | [8. Trajectoires électroniques](8-electron-trajectory.md) |
| Simulateur HRTEM/STEM | Simulation d'images HRTEM / STEM | [9. Simulateur HRTEM/STEM](9-hrtem-stem-simulator/index.md) |
| Spot ID v1 | Indexation de clichés SAED (anciennement « TEM ID ») | [10. Spot ID v1](10-spot-id.md) |
| Spot ID v2 | Détection et indexation des taches | [11. Spot ID v2](11-spot-id-v2.md) |
| Simulateur EBSD | Simulation de clichés EBSD | [12. Simulation EBSD](12-ebsd-simulation.md) |

---

## Voir aussi

- [Base de données de cristaux](1-crystal-database.md)
- [Géométrie de rotation](4-rotation-geometry.md)
- [Visualiseur de structure](5-structure-viewer.md)
- [Simulateur de diffraction](7-diffraction-simulator/index.md)
- [Raccourcis clavier et souris](21-shortcuts.md)
- [Système de coordonnées de base et orientation du cristal](appendix/a1-coordinate-system/1-orientation.md)
